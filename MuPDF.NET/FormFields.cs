using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MuPDF.NET
{
    /// <summary>
    /// This class creates a synopsis of the Form Fields in a PDF.
    /// The information is gathered in two ways that complement each other:
    /// * top-down via inspecting the /AcroForm/Fields array, and
    /// * bottom-up via parsing the /Annots arrays of the pages.
    /// </summary>
    public class FormFields
    {
        static readonly Regex GetFieldNameRegex = new Regex(@"getField\(""([^""]+)""\)", RegexOptions.Compiled);
        static readonly Regex NaturalSplitRegex = new Regex(@"(\d+)");

        mupdf.PdfDocument _pdfDoc;
        Dictionary<int, int> _pageXrefs;
        HashSet<int> _templateXrefs;
        List<Widget> _widgets;
        Dictionary<string, Dictionary<string, object>> _top;

        /// <summary>Owning PDF document.</summary>
        public Document Doc { get; set; }

        /// <summary>Whether repair routines should run after the initial scan.</summary>
        public bool Repair { get; set; }

        /// <summary>Whether to print specification issues and repair progress.</summary>
        public bool Verbose { get; set; }

        /// <summary>Unified field model: fully qualified name → field dictionary.</summary>
        public Dictionary<string, Dictionary<string, object>> Fields { get; set; }

        /// <summary>Count of flat (parent-less / multi-parent) non-radio fields.</summary>
        public int CountFlatFields { get; set; }

        /// <summary>Count of flat radio-button groups.</summary>
        public int CountFlatRbgs { get; set; }

        /// <summary>Count of combined field-widget dictionaries.</summary>
        public int CountFieldWidgets { get; set; }

        /// <summary>
        /// Create a form-field synopsis for <paramref name="doc"/>.
        /// </summary>
        /// <param name="doc">PDF document.</param>
        /// <param name="repair">If true, repair flat radio groups, flat fields, and combined field-widgets.</param>
        /// <param name="verbose">If true, print specification issues and repair progress.</param>
        public FormFields(Document doc, bool repair = false, bool verbose = false)
        {
            Doc = doc ?? throw new ValueErrorException("document is None");
            Repair = repair;
            Verbose = verbose;
            Fields = new Dictionary<string, Dictionary<string, object>>();
            if (!Doc.IsPdf)
                return;
            _pdfDoc = Doc.NativePdfDocument;
            Refresh();
            DateTime? t0 = null;
            if (Verbose && (CountFlatFields != 0 || CountFlatRbgs != 0 || CountFieldWidgets != 0))
            {
                Helpers.message("Found PDF specification issues:");
                Helpers.message(
                    $"   flat RBGs: {CountFlatRbgs}\n" +
                    $"   flat fields: {CountFlatFields}\n" +
                    $"   field-widgets: {CountFieldWidgets}");
                if (!Repair)
                    Helpers.message("Repair is recommended.\n");
                else
                {
                    Helpers.message("Repair has been requested ...");
                    t0 = DateTime.UtcNow;
                }
            }

            if (Repair)
            {
                // For each repair action, we start a fresh iteration as previous
                // repairs may have altered the structure of the fields.
                bool refreshNeeded = false;
                if (CountFieldWidgets != 0)
                {
                    foreach (string fieldName in new List<string>(Fields.Keys))
                    {
                        RepairFieldWidget(fieldName);
                        refreshNeeded = true;
                    }
                }
                if (CountFlatRbgs != 0)
                {
                    foreach (string fieldName in new List<string>(Fields.Keys))
                    {
                        RepairFlatRbg(fieldName);
                        refreshNeeded = true;
                    }
                }
                if (CountFlatFields != 0)
                {
                    foreach (string fieldName in new List<string>(Fields.Keys))
                    {
                        RepairFlatField(fieldName);
                        refreshNeeded = true;
                    }
                }

                if (refreshNeeded)
                {
                    Refresh();
                    if (Verbose && t0.HasValue)
                    {
                        double t1 = (DateTime.UtcNow - t0.Value).TotalSeconds;
                        Helpers.message($"Repairs applied in {t1.ToString("0.00", CultureInfo.InvariantCulture)} seconds.");
                    }
                }
            }
        }

        /// <summary>Refresh or build the form fields object.</summary>
        public void Refresh()
        {
            CountFlatFields = 0;
            CountFlatRbgs = 0;
            CountFieldWidgets = 0;
            Fields = new Dictionary<string, Dictionary<string, object>>();
            _pageXrefs = new Dictionary<int, int>();
            _templateXrefs = new HashSet<int>();
            _widgets = new List<Widget>();
            _top = new Dictionary<string, Dictionary<string, object>>();
            if (Doc == null || !Doc.IsPdf)
                return;
            _pdfDoc = Doc.NativePdfDocument;
            _widgets = IterPageWidgets();
            RepairWidgets();
            _top = ExtractFormFieldsWithPages();
            if (_templateXrefs.Count > 0)
                IterTemplateWidgets();
            BuildModel();
            DiagnoseAll();
        }

        /// <summary>
        /// Decode PDF name objects that contain UTF-16BE escape sequences.
        /// Handles mixed content: octal escapes and literal ASCII characters.
        /// </summary>
        string DecodePdfName(string name)
        {
            if (string.IsNullOrEmpty(name))
                return name;

            if (name.StartsWith("/"))
                name = name.Substring(1);
            if (!name.Contains("\\"))
                return name;
            var resultBytes = new List<byte>();
            int i = 0;
            int length = name.Length;

            while (i < length)
            {
                char ch = name[i];

                if (ch == '\\')
                {
                    int j = i + 1;
                    var octDigits = new StringBuilder();

                    while (j < length && octDigits.Length < 3 && name[j] >= '0' && name[j] <= '7')
                    {
                        octDigits.Append(name[j]);
                        j++;
                    }

                    if (octDigits.Length > 0)
                    {
                        resultBytes.Add((byte)Convert.ToInt32(octDigits.ToString(), 8));
                        i = j;
                        continue;
                    }

                    resultBytes.Add((byte)'\\');
                    i++;
                    continue;
                }

                resultBytes.Add((byte)ch);
                i++;
            }

            byte[] raw = resultBytes.ToArray();
            try
            {
                if (raw.Length >= 2 && raw[0] == 0xFE && raw[1] == 0xFF)
                    return Encoding.BigEndianUnicode.GetString(raw, 2, raw.Length - 2);
                if (raw.Length >= 2 && raw[0] == 0xFF && raw[1] == 0xFE)
                    return Encoding.Unicode.GetString(raw, 2, raw.Length - 2);
                return Encoding.Unicode.GetString(raw);
            }
            catch (Exception)
            {
                Helpers.message($"Failed to decode result_bytes={BitConverter.ToString(raw)}, name={name}");
                return name;
            }
        }

        (mupdf.PdfAnnot widget, mupdf.PdfObj wObj) WidgetObjectFromWidget(Widget w, mupdf.PdfPage ppage)
        {
            var widget = mupdf.mupdf.pdf_first_widget(ppage);
            var wObj = mupdf.mupdf.pdf_annot_obj(widget);

            while (wObj.pdf_to_num() != w.Xref && wObj.pdf_is_dict() != 0)
            {
                var next = widget.pdf_next_widget();
                widget.Dispose();
                wObj.Dispose();
                widget = next;
                wObj = mupdf.mupdf.pdf_annot_obj(widget);
            }

            if (wObj.pdf_to_num() != w.Xref)
            {
                wObj.Dispose();
                widget.Dispose();
                throw new ValueErrorException(
                    $"Internal error: Widget {w.Xref} not found on page {w.PageNumber}.");
            }
            return (widget, wObj);
        }

        /// <summary>Check if string is a typical JavaScript RBG script.</summary>
        bool IsJsRbgScript(string js)
        {
            if (string.IsNullOrEmpty(js))
                return false;

            string jsLower = js.ToLowerInvariant();

            string[] patterns =
            {
                "getfield(",
                ".value =",
                "rawvalue",
                "resolvenode(",
                "checkthisbox",
                "off",
            };

            foreach (string p in patterns)
            {
                if (jsLower.Contains(p))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Repair basic widget problems:
        /// - missing /P (page reference) in widget annotation
        /// - missing mention in the /Kids array of /Parent
        /// </summary>
        void RepairWidgets()
        {
            foreach (Widget w in _widgets)
            {
                using var wObj = mupdf.mupdf.pdf_new_indirect(_pdfDoc, w.Xref, 0);
                int pno = w.PageNumber ?? 0;
                using var pageObj = mupdf.mupdf.pdf_lookup_page_obj(_pdfDoc, pno);
                mupdf.PdfObj pageRef = pageObj;
                mupdf.PdfObj ownedRef = null;
                try
                {
                    try
                    {
                        ownedRef = pageObj.pdf_ensure_indirect();
                        pageRef = ownedRef;
                    }
                    catch (Exception)
                    {
                        ownedRef?.Dispose();
                        ownedRef = mupdf.mupdf.pdf_new_indirect(_pdfDoc, pageObj.pdf_to_num(), 0);
                        pageRef = ownedRef;
                    }

                    using var pObj = Helpers.PdfDictGets(wObj, "P");
                    if (pObj.pdf_to_num() != pageRef.pdf_to_num())
                        Helpers.PdfDictPuts(wObj, "P", mupdf.mupdf.pdf_new_indirect(_pdfDoc, pageRef.pdf_to_num(), 0));
                }
                finally
                {
                    ownedRef?.Dispose();
                }

                using var parent = Helpers.PdfDictGets(wObj, "Parent");
                if (PdfIsDict(parent))
                {
                    w.ParentXref = parent.pdf_to_num();
                    var kids = Helpers.PdfDictGets(parent, "Kids");
                    if (!PdfIsArray(kids))
                    {
                        kids.Dispose();
                        kids = Helpers.PdfDictPutArray(parent, "Kids", 1);
                    }
                    bool mentioned = false;
                    int kidsLen = mupdf.mupdf.pdf_array_len(kids);
                    for (int i = 0; i < kidsLen; i++)
                    {
                        using var item = kids.pdf_array_get(i);
                        if (item.pdf_to_num() == w.Xref)
                        {
                            mentioned = true;
                            break;
                        }
                    }
                    if (!mentioned)
                        Helpers.PdfArrayPush(kids, mupdf.mupdf.pdf_new_indirect(_pdfDoc, w.Xref, 0));
                }
                else
                    w.ParentXref = 0;
            }
        }

        /// <summary>
        /// Create Widget objects from the annotation array.
        /// The owner of the array may be a /Page or a /Template. Depending on
        /// this, owner number is either the page number or the template xref.
        /// </summary>
        bool MakeWidgetObject(mupdf.PdfObj annots, List<Widget> widgets, int ownerNumber, string ownerType)
        {
            bool hasWidgets = false;
            if (!PdfIsArray(annots))
                return false;
            int n = mupdf.mupdf.pdf_array_len(annots);
            for (int i = 0; i < n; i++)
            {
                using var annot = annots.pdf_array_get(i);
                using var subtype = Helpers.PdfDictGets(annot, "Subtype");
                if (subtype.pdf_to_name() != "Widget")
                    continue;
                hasWidgets = true;
                using var parent = Helpers.PdfDictGets(annot, "Parent");
                int parentXref = parent.pdf_to_num();
                var widget = new Widget();
                using (var rectKey = mupdf.mupdf.pdf_new_name("Rect"))
                using (var fzRect = annot.pdf_dict_get_rect(rectKey))
                    widget.Rect = new Rect(fzRect);
                widget.FieldName = annot.pdf_load_field_name2() ?? "";
                int ft = annot.pdf_field_type();
                widget.InsertFieldType = (WidgetType)ft;
                widget.Xref = annot.pdf_to_num();
                widget.FieldValue = annot.pdf_field_value() ?? "";
                var choices = new List<string>();
                int choiceCount = annot.pdf_choice_field_option_count();
                for (int j = 0; j < choiceCount; j++)
                {
                    string ch = annot.pdf_choice_field_option(1, j);
                    choices.Add(DecodePdfName(ch));
                }
                widget.ChoiceValues = choices;
                widget.PageNumber = ownerType == "page" ? ownerNumber : (int?)null;
                widget.TemplateXref = ownerType == "template" ? ownerNumber : (int?)null;
                widget.ParentXref = parentXref;
                using (var a = Helpers.PdfDictGets(annot, "A"))
                    widget.Script = Helpers.JmGetScript(a);
                using (var aaK = Helpers.PdfDictGetl(annot, "AA", "K"))
                    widget.ScriptStroke = Helpers.JmGetScript(aaK);
                using (var aaF = Helpers.PdfDictGetl(annot, "AA", "F"))
                    widget.ScriptFormat = Helpers.JmGetScript(aaF);
                using (var aaV = Helpers.PdfDictGetl(annot, "AA", "V"))
                    widget.ScriptChange = Helpers.JmGetScript(aaV);
                using (var aaC = Helpers.PdfDictGetl(annot, "AA", "C"))
                    widget.ScriptCalc = Helpers.JmGetScript(aaC);
                using (var aaBl = Helpers.PdfDictGetl(annot, "AA", "Bl"))
                    widget.ScriptBlur = Helpers.JmGetScript(aaBl);
                using (var aaFo = Helpers.PdfDictGetl(annot, "AA", "Fo"))
                    widget.ScriptFocus = Helpers.JmGetScript(aaFo);

                if ((int)widget.FieldType == (int)WidgetType.RadioButton)
                {
                    if (!IsJsRbgScript(widget.Script))
                    {
                        using var onstate = annot.pdf_button_field_on_state();
                        widget.BtnOnState = DecodePdfName(onstate.pdf_to_name());
                    }
                    else
                        widget.BtnOnState = null;
                }

                if ((int)widget.FieldType == (int)WidgetType.CheckBox)
                {
                    using var onstate = annot.pdf_button_field_on_state();
                    widget.BtnOnState = DecodePdfName(onstate.pdf_to_name());
                }

                widgets.Add(widget);
            }
            return hasWidgets;
        }

        /// <summary>
        /// Return all widget annotations on /Template pages of the document.
        /// </summary>
        void IterTemplateWidgets()
        {
            foreach (int xref in _templateXrefs)
            {
                using var pageObj = mupdf.mupdf.pdf_load_object(_pdfDoc, xref);
                using var annots = Helpers.PdfDictGets(pageObj, "Annots");
                if (!PdfIsArray(annots))
                    continue;
                var widgets = new List<Widget>();
                bool hasAnnots = MakeWidgetObject(annots, widgets, xref, "template");
                if (hasAnnots)
                    _widgets.AddRange(widgets);
            }
        }

        /// <summary>
        /// Return all widget annotations on pages of the document.
        /// Fills page xrefs with xref → page number for pages that contain at least one widget.
        /// </summary>
        List<Widget> IterPageWidgets()
        {
            var pdf = _pdfDoc;
            var widgets = new List<Widget>();
            for (int pno = 0; pno < Doc.PageCount; pno++)
            {
                using var pageObj = mupdf.mupdf.pdf_lookup_page_obj(pdf, pno);
                using var annots = Helpers.PdfDictGets(pageObj, "Annots");
                bool hasWidgets = MakeWidgetObject(annots, widgets, pno, "page");
                if (hasWidgets)
                    _pageXrefs[pageObj.pdf_to_num()] = pno;
            }
            return widgets;
        }

        /// <summary>Build groups of RB widgets referencing each other via JavaScript.</summary>
        List<HashSet<string>> DetectJsRadiogroups()
        {
            var groups = new List<HashSet<string>>();
            var visited = new HashSet<string>();

            var radios = new List<(string name, Dictionary<string, object> entry)>();
            foreach (var kv in Fields)
            {
                if (GetString(kv.Value, "type") == "radio" && GetString(kv.Value, "rbg_type") == "js")
                    radios.Add((kv.Key, kv.Value));
            }

            foreach (var (name, entry) in radios)
            {
                if (visited.Contains(name))
                    continue;

                var widgets = GetWidgetList(entry);
                if (widgets.Count == 0)
                    continue;

                Widget w = widgets[0];
                string script = w.Script ?? "";
                var referenced = new HashSet<string>();
                foreach (Match m in GetFieldNameRegex.Matches(script))
                    referenced.Add(m.Groups[1].Value);

                var groupMembers = new List<string>();
                foreach (var (otherName, _) in radios)
                {
                    if (referenced.Contains(otherName))
                        groupMembers.Add(otherName);
                }

                if (groupMembers.Count > 0)
                {
                    var group = new HashSet<string> { name };
                    group.UnionWith(groupMembers);
                    groups.Add(group);
                    visited.UnionWith(group);
                }
            }

            return groups;
        }

        /// <summary>
        /// Traverse /AcroForm/Fields hierarchy top-down and return a dict:
        /// fully qualified field name → {"field_value": ..., "pages": [...]}.
        /// As a side effect, we ensure that /DA and /DR exist in the AcroForm
        /// when repair is requested.
        /// </summary>
        Dictionary<string, Dictionary<string, object>> ExtractFormFieldsWithPages()
        {
            bool xrefs = true;
            var result = new Dictionary<string, Dictionary<string, object>>();
            if (!Doc.IsFormPdf)
                return result;
            const string defaultDA = "(/Helv 0 Tf 0 g)";
            const string defaultDR =
                "<</Font <</Helv <</Type /Font /Subtype /Type1 /BaseFont /Helvetica>>>>>>";

            int cat = Doc.PdfCatalog;
            using var trailer = mupdf.mupdf.pdf_trailer(_pdfDoc);
            using var acroform = Helpers.PdfDictGetl(trailer, "Root", "AcroForm");
            using var fields = Helpers.PdfDictGets(acroform, "Fields");

            using (var da = Helpers.PdfDictGets(acroform, "DA"))
            using (var dr = Helpers.PdfDictGets(acroform, "DR"))
            {
                if (Repair && da.pdf_is_string() == 0)
                    Doc.XrefSetKey(cat, "AcroForm/DA", defaultDA);
                if (Repair && dr.pdf_is_dict() == 0)
                    Doc.XrefSetKey(cat, "AcroForm/DR", defaultDR);
            }

            void WalkField(mupdf.PdfObj field, string prefix)
            {
                int fieldXref = field.pdf_to_num();
                using var nameX = Helpers.PdfDictGets(field, "T");
                string name = nameX.pdf_to_text_string();
                if (string.IsNullOrEmpty(name))
                    return;
                string fqName = string.IsNullOrEmpty(prefix) ? name : prefix + "." + name;

                if (mupdf.mupdf.pdf_field_type(field) == (int)WidgetType.Button &&
                    (mupdf.mupdf.pdf_field_flags(field) & mupdf.mupdf.PDF_BTN_FIELD_IS_PUSHBUTTON) != 0)
                    return;

                string value;
                using (var valueX = Helpers.PdfDictGets(field, "V"))
                {
                    if (valueX.pdf_is_name() != 0)
                        value = valueX.pdf_to_name();
                    else
                        value = valueX.m_internal != null ? valueX.pdf_to_text_string() ?? "" : "";
                }

                var pages = new HashSet<int>();
                var templates = new HashSet<int>();
                bool terminal = true;
                using var kids = Helpers.PdfDictGets(field, "Kids");
                if (PdfIsArray(kids))
                {
                    int kidsLen = mupdf.mupdf.pdf_array_len(kids);
                    for (int i = 0; i < kidsLen; i++)
                    {
                        using var kid = kids.pdf_array_get(i);
                        using var kidNameX = Helpers.PdfDictGets(kid, "T");
                        string kidName = kidNameX.pdf_to_text_string();
                        if (!string.IsNullOrEmpty(kidName))
                        {
                            terminal = false;
                            WalkField(kid, fqName);
                        }
                        else
                        {
                            using var owner = Helpers.PdfDictGets(kid, "P");
                            int ownerXref = owner.pdf_to_num();
                            using var typeObj = Helpers.PdfDictGets(owner, "Type");
                            string typeName = typeObj.pdf_to_name();
                            if (_pageXrefs.ContainsKey(ownerXref))
                                pages.Add(_pageXrefs[ownerXref]);
                            else if (typeName == "Template")
                                templates.Add(ownerXref);
                        }
                    }
                }

                if (mupdf.mupdf.pdf_array_len(kids) == 0)
                {
                    using var owner = Helpers.PdfDictGets(field, "P");
                    int ownerXref = owner.pdf_to_num();
                    using var typeObj = Helpers.PdfDictGets(owner, "Type");
                    string typeName = typeObj.pdf_to_name();
                    if (_pageXrefs.ContainsKey(ownerXref))
                        pages.Add(_pageXrefs[ownerXref]);
                    else if (typeName == "Template")
                        templates.Add(ownerXref);
                }

                var valueDict = new Dictionary<string, object>
                {
                    ["field_value"] = value,
                    ["pages"] = pages.OrderBy(p => p).ToList(),
                };
                if (templates.Count > 0)
                {
                    valueDict["template_xrefs"] = templates.OrderBy(t => t).ToList();
                    _templateXrefs.UnionWith(templates);
                }
                if (xrefs)
                    valueDict["xref"] = fieldXref;
                valueDict["terminal"] = terminal;

                if (!result.TryGetValue(fqName, out var existing) || existing == null)
                    result[fqName] = valueDict;
                else
                {
                    if (xrefs)
                    {
                        object exXref = existing["xref"];
                        var merged = new List<int>();
                        if (exXref is List<int> exList)
                            merged.AddRange(exList);
                        else if (exXref is int exInt)
                            merged.Add(exInt);
                        merged.Add(fieldXref);
                        existing["xref"] = merged;
                    }
                    var existingPages = GetIntList(existing, "pages");
                    existing["pages"] = existingPages.Concat(pages).Distinct().OrderBy(p => p).ToList();
                    existing["terminal"] = GetBool(existing, "terminal", true) && terminal;
                    object existingVal = existing.TryGetValue("field_value", out var ev) ? ev : null;
                    if (IsEmptyOrOff(existingVal) && !IsEmptyOrOff(value))
                        existing["field_value"] = value;
                }
            }

            if (PdfIsArray(fields))
            {
                int n = mupdf.mupdf.pdf_array_len(fields);
                for (int i = 0; i < n; i++)
                {
                    using var field = fields.pdf_array_get(i);
                    WalkField(field, "");
                }
            }

            return result;
        }

        /// <summary>Sanity checks for a widget.</summary>
        Dictionary<string, object> DiagnoseWidget(Widget w)
        {
            var problems = new List<string>();
            using var wObj = mupdf.mupdf.pdf_load_object(_pdfDoc, w.Xref);

            if (string.IsNullOrEmpty(w.FieldName))
                problems.Add("Field has no field_name.");

            if (w.Rect == null || w.Rect.IsEmpty)
                problems.Add("Widget /Rect is invalid or empty.");

            if ((int)w.FieldType == 0)
                problems.Add("Field has no valid type.");

            if ((int)w.FieldType == (int)WidgetType.CheckBox ||
                (int)w.FieldType == (int)WidgetType.RadioButton)
            {
                using var onstate = wObj.pdf_button_field_on_state();
                if (onstate.pdf_is_name() == 0)
                    problems.Add("Button field has no valid on-state.");
            }

            return new Dictionary<string, object>
            {
                ["widget"] = w,
                ["ok"] = problems.Count == 0,
                ["problems"] = problems,
            };
        }

        Dictionary<string, object> DiagnoseField(string name)
        {
            var entry = Fields[name];
            var widgets = GetWidgetList(entry);

            if (widgets.Count == 0)
            {
                if (!GetBool(entry, "terminal", true))
                {
                    return new Dictionary<string, object>
                    {
                        ["ok"] = true,
                        ["problems"] = new List<string>(),
                        ["widget_reports"] = new List<Dictionary<string, object>>(),
                    };
                }
                return new Dictionary<string, object>
                {
                    ["ok"] = false,
                    ["problems"] = new List<string> { "No widgets found for field." },
                    ["widget_reports"] = new List<Dictionary<string, object>>(),
                };
            }
            var parentXrefs = new HashSet<int>(widgets.Select(w => w.ParentXref));
            if (GetString(entry, "type") != "radio" &&
                widgets.Count > 1 &&
                (parentXrefs.Count > 1 || (parentXrefs.Count == 1 && parentXrefs.Contains(0))))
            {
                entry["invalid_parent_structure"] = true;
                CountFlatFields++;
            }

            var reports = widgets.Select(DiagnoseWidget).ToList();
            var pages = new HashSet<int>(GetIntList(entry, "pages"));
            foreach (Widget w in widgets)
            {
                if (w.PageNumber.HasValue)
                    pages.Add(w.PageNumber.Value);
            }
            entry["pages"] = pages.OrderBy(p => p).ToList();
            var templateXrefs = new HashSet<int>(GetIntList(entry, "template_xrefs"));
            foreach (Widget w in widgets)
            {
                if (w.TemplateXref.HasValue)
                    templateXrefs.Add(w.TemplateXref.Value);
            }
            entry["template_xrefs"] = templateXrefs.OrderBy(t => t).ToList();
            foreach (Widget w in widgets)
            {
                if (string.IsNullOrEmpty(w.FieldName))
                    continue;
                if (w.FieldName != name && GetString(entry, "rbg_type") != "js")
                {
                    reports.Add(new Dictionary<string, object>
                    {
                        ["widget"] = w,
                        ["ok"] = false,
                        ["problems"] = new List<string>
                        {
                            $"Widget field_name '{w.FieldName}' does not match field '{name}'.",
                        },
                    });
                }
            }
            var problems = new List<string>();
            foreach (var rep in reports)
            {
                if (rep["problems"] is List<string> plist)
                    problems.AddRange(plist);
            }

            if (GetString(entry, "type") == "checkbox")
            {
                var cbOnStates = new HashSet<string>(widgets.Select(w => w.BtnOnState));
                if (cbOnStates.Count > 1)
                {
                    var sorted = cbOnStates.Select(s => s ?? "None").OrderBy(s => s, StringComparer.Ordinal).ToList();
                    problems.Add($"Multiple ON-states: [{string.Join(", ", sorted.Select(s => $"'{s}'"))}].");
                }
            }

            if (GetString(entry, "type") == "radio")
            {
                var onStates = new HashSet<string>();
                foreach (Widget w in widgets)
                {
                    if (GetString(entry, "rbg_type") == "js")
                    {
                        onStates.Add(w.FieldName);
                        continue;
                    }
                    using var wObj = mupdf.mupdf.pdf_load_object(_pdfDoc, w.Xref);
                    using var onstate = wObj.pdf_button_field_on_state();
                    string on = onstate.pdf_to_name();
                    onStates.Add(DecodePdfName(on));
                }

                string val = GetString(entry, "value");
                if (!string.IsNullOrEmpty(val) && !onStates.Contains(val))
                {
                    var sorted = onStates.OrderBy(s => s, StringComparer.Ordinal).ToList();
                    problems.Add(
                        $"RadioGroup value '{val}' does not match any widget ON-state [{string.Join(", ", sorted.Select(s => $"'{s}'"))}]");
                }
            }

            // Indicate that the widget is its own field - contrary to:
            // ISO 32000-1:2008, §12.7.3: Historically, a field and its widget
            // annotation could be represented by the same dictionary object.
            // This practice is discouraged in new PDF files.
            object xrefObj = entry.TryGetValue("xref", out var xo) ? xo : null;
            bool isWidget = widgets.Count == 1 && xrefObj is int xrefInt && widgets[0].Xref == xrefInt;
            entry["is_widget"] = isWidget;
            if (isWidget)
                CountFieldWidgets++;
            var rc = new Dictionary<string, object>
            {
                ["ok"] = problems.Count == 0,
                ["problems"] = problems,
                ["widget_reports"] = reports,
            };
            if (GetBool(rc, "ok"))
            {
                rc.Remove("problems");
                rc.Remove("widget_reports");
            }
            return rc;
        }

        /// <summary>
        /// Build unified field model:
        /// - merge top-down field info with bottom-up widget info
        /// - group widgets by fully qualified field name
        /// </summary>
        void BuildModel()
        {
            string ClassifyRbg(List<Widget> widgets)
            {
                if (widgets.Any(w => Doc.XrefGetKeys(w.Xref).Contains("Parent")))
                    return "parent";

                if (widgets.Count > 1 && widgets.Select(w => w.FieldName).Distinct().Count() == 1)
                {
                    CountFlatRbgs++;
                    return "flat";
                }

                return "js";
            }

            foreach (var kv in _top)
            {
                var info = kv.Value;
                Fields[kv.Key] = new Dictionary<string, object>
                {
                    ["name"] = kv.Key,
                    ["value"] = info.TryGetValue("field_value", out var fv) ? fv : null,
                    ["pages"] = info.TryGetValue("pages", out var pg) ? pg : new List<int>(),
                    ["xref"] = info.TryGetValue("xref", out var xr) ? xr : null,
                    ["terminal"] = GetBool(info, "terminal", true),
                    ["widgets"] = new List<Widget>(),
                    ["type"] = null,
                    ["format"] = null,
                    ["choices"] = null,
                    ["diagnosis"] = null,
                };
                if (info.TryGetValue("template_xrefs", out var tx))
                    Fields[kv.Key]["template_xrefs"] = tx;
            }

            foreach (Widget w in _widgets)
            {
                string name = w.FieldName;
                if (string.IsNullOrEmpty(name))
                    continue;

                if (!Fields.ContainsKey(name))
                {
                    Fields[name] = new Dictionary<string, object>
                    {
                        ["name"] = name,
                        ["value"] = w.FieldValue,
                        ["pages"] = w.PageNumber.HasValue ? new List<int> { w.PageNumber.Value } : new List<int>(),
                        ["template_xrefs"] = w.TemplateXref.HasValue ? new List<int> { w.TemplateXref.Value } : new List<int>(),
                        ["xref"] = null,
                        ["terminal"] = true,
                        ["widgets"] = new List<Widget>(),
                        ["type"] = null,
                        ["format"] = null,
                        ["choices"] = null,
                        ["diagnosis"] = null,
                    };
                }

                GetWidgetList(Fields[name]).Add(w);
            }

            foreach (var kv in Fields)
            {
                DetermineFieldType(kv.Value);
                if (GetString(kv.Value, "type") == "radio")
                    kv.Value["rbg_type"] = ClassifyRbg(GetWidgetList(kv.Value));
            }

            var jsGroups = DetectJsRadiogroups();

            foreach (var groupSet in jsGroups)
            {
                var group = groupSet.OrderBy(s => s, Comparer<string>.Create(NaturalCompare)).ToList();
                string main = group[0];

                var mainEntry = Fields[main];

                mainEntry["choices"] = group;
                mainEntry["type"] = "radio";
                mainEntry["format"] = "string";

                for (int i = 1; i < group.Count; i++)
                {
                    string other = group[i];
                    var otherEntry = Fields[other];

                    GetWidgetList(mainEntry).AddRange(GetWidgetList(otherEntry));

                    if (!IsEmptyOrOff(otherEntry.TryGetValue("value", out var ov) ? ov : null))
                        mainEntry["value"] = ov;

                    Fields.Remove(other);
                }
            }

            foreach (var kv in Fields)
            {
                var entry = kv.Value;
                if (GetString(entry, "type") != "radio")
                    continue;

                if (GetString(entry, "rbg_type") == "js")
                {
                    string jsValue = "";
                    foreach (Widget w in GetWidgetList(entry))
                    {
                        if (!IsEmptyOrOff(w.FieldValue))
                        {
                            jsValue = w.FieldName;
                            break;
                        }
                    }
                    entry["value"] = jsValue;
                    continue;
                }

                var onStates = new HashSet<string>();
                foreach (Widget w in GetWidgetList(entry))
                {
                    using var wObj = mupdf.mupdf.pdf_load_object(_pdfDoc, w.Xref);
                    using var onstate = wObj.pdf_button_field_on_state();
                    string on = DecodePdfName(onstate.pdf_to_name());
                    onStates.Add(on);
                    if (w.FieldValue != "Off" &&
                        !Equals(entry.TryGetValue("value", out var ev) ? ev : null, w.FieldValue) &&
                        GetString(entry, "rbg_type") == "flat")
                        entry["value"] = on;
                }

                string val = GetString(entry, "value");
                if (!string.IsNullOrEmpty(val) && !onStates.Contains(val))
                    entry["value"] = "";
            }

            foreach (var kv in Fields)
            {
                var entry = kv.Value;
                if (GetString(entry, "type") != "radio")
                    continue;

                if (entry.TryGetValue("choices", out var ch) && HasItems(ch))
                    continue;

                var onStates = new List<string>();
                foreach (Widget w in GetWidgetList(entry))
                {
                    using var wObj = mupdf.mupdf.pdf_load_object(_pdfDoc, w.Xref);
                    using var onstate = wObj.pdf_button_field_on_state();
                    string on = onstate.pdf_to_name();
                    onStates.Add(DecodePdfName(on));
                }

                entry["choices"] = onStates;
            }

            foreach (var kv in Fields)
            {
                var entry = kv.Value;
                if (GetString(entry, "type") != "radio")
                    continue;
                string rbgType = GetString(entry, "rbg_type");
                var choices = GetStringList(entry, "choices");
                var widgets = GetWidgetList(entry);
                var choiceXrefs = new List<int>();
                foreach (string choice in choices)
                {
                    int choiceXref = 0;
                    if (rbgType == "js")
                    {
                        foreach (Widget w in widgets)
                        {
                            if (w.FieldName == choice)
                            {
                                choiceXref = w.Xref;
                                break;
                            }
                        }
                    }
                    else
                    {
                        foreach (Widget w in widgets)
                        {
                            if (w.BtnOnState == choice)
                            {
                                choiceXref = w.Xref;
                                break;
                            }
                        }
                    }
                    if (choiceXref != 0)
                        choiceXrefs.Add(choiceXref);
                }
                entry["choice_xrefs"] = choiceXrefs;
            }
        }

        /// <summary>Determine type / format of a field based on its first widget.</summary>
        void DetermineFieldType(Dictionary<string, object> entry)
        {
            var widgets = GetWidgetList(entry);
            if (widgets.Count == 0)
                return;

            Widget w = widgets[0];
            string ft = (w.FieldTypeString ?? "").ToLowerInvariant();

            if (!string.IsNullOrEmpty(w.ScriptCalc))
                entry["script_calc"] = true;
            else if (GetBool(entry, "terminal") && entry.TryGetValue("xref", out var xrefObj) && xrefObj != null)
            {
                int xref = 0;
                if (xrefObj is int xi)
                    xref = xi;
                else if (xrefObj is List<int> xrefList && xrefList.Count > 0)
                    xref = xrefList[0];
                else if (xrefObj is IList list && list.Count > 0 && list[0] is int li)
                    xref = li;
                if (xref != 0)
                {
                    using var entryObj = mupdf.mupdf.pdf_load_object(_pdfDoc, xref);
                    using var aac = Helpers.PdfDictGetl(entryObj, "AA", "C");
                    if (PdfIsDict(aac))
                        entry["script_calc"] = true;
                }
            }

            if (ft.Contains("text"))
            {
                entry["type"] = "text";
                entry["format"] = "string";
                return;
            }
            if (ft.Contains("radio"))
            {
                entry["type"] = "radio";
                entry["format"] = "string";
                return;
            }
            if (ft.Contains("checkbox"))
            {
                entry["type"] = "checkbox";
                entry["format"] = "boolean";
                return;
            }
            if (ft.Contains("signature"))
            {
                entry["type"] = "signature";
                entry["format"] = "binary";
                return;
            }
            if (ft.Contains("button"))
            {
                entry["type"] = "button";
                entry["format"] = "string";
                return;
            }

            if (ft.Contains("choice") || ft.Contains("list") || ft.Contains("combo"))
            {
                entry["type"] = "choice";
                entry["format"] = "string";
                entry["choices"] = w.ChoiceValues;
                return;
            }

            entry["type"] = "unknown";
            entry["format"] = "string";
        }

        void DiagnoseAll()
        {
            foreach (string name in new List<string>(Fields.Keys))
                Fields[name]["diagnosis"] = DiagnoseField(name);
        }

        /// <summary>Sorted fully qualified field names.</summary>
        public List<string> FieldNames()
        {
            var names = Fields.Keys.ToList();
            names.Sort(StringComparer.Ordinal);
            return names;
        }

        /// <summary>Return the field dictionary for <paramref name="name"/>, or null.</summary>
        public Dictionary<string, object> FieldInfo(string name)
        {
            if (name != null && Fields.TryGetValue(name, out var entry))
                return entry;
            return null;
        }

        /// <summary>
        /// Return list of all valid terminal fields.
        /// Skip fields / field nodes that are invalid, non-terminal,
        /// or cannot have a value (signatures, pushbuttons).
        /// </summary>
        public List<Dictionary<string, object>> ListValidTerminalFields()
        {
            var result = new List<Dictionary<string, object>>();

            foreach (var kv in Fields)
            {
                string name = kv.Key;
                var entry = kv.Value;
                if (!GetBool(entry, "terminal", true))
                    continue;
                string ftype = GetString(entry, "type");
                if (ftype == "signature" || ftype == "button")
                    continue;
                string currentValue = GetString(entry, "value") ?? "";
                var diag = GetDict(entry, "diagnosis");
                if (GetBool(diag, "ok"))
                {
                    result.Add(new Dictionary<string, object>
                    {
                        ["name"] = name,
                        ["type"] = entry["type"],
                        ["format"] = entry["format"],
                        ["editable"] = HasPages(entry),
                        ["choices"] = entry.TryGetValue("choices", out var ch) ? ch : null,
                        ["value"] = currentValue,
                        ["widgets"] = GetWidgetList(entry).Count,
                        ["is_widget"] = GetBool(entry, "is_widget"),
                    });
                }
            }

            return result;
        }

        /// <summary>Cleans up a flat RBG. Converts a flat RBG into the standard parent-child structure.</summary>
        public bool RepairFlatRbg(string fieldName)
        {
            Document doc = Doc;
            var pdf = _pdfDoc;
            using var trailer = mupdf.mupdf.pdf_trailer(pdf);
            using var acro = Helpers.PdfDictGetl(trailer, "Root", "AcroForm");
            using var fields = Helpers.PdfDictGets(acro, "Fields");

            if (!Fields.TryGetValue(fieldName, out var entry) || entry == null)
                return false;
            var widgets = GetWidgetList(entry);

            if (widgets.Count == 0 || GetString(entry, "rbg_type") != "flat")
                return false;

            object oldXrefObj = entry.TryGetValue("xref", out var ox) ? ox : null;
            int oldXref = oldXrefObj is int oi ? oi : int.MinValue;

            bool foundInFields = false;
            int fieldIdx = -1;
            int fieldsLen = PdfIsArray(fields) ? mupdf.mupdf.pdf_array_len(fields) : 0;
            for (fieldIdx = 0; fieldIdx < fieldsLen; fieldIdx++)
            {
                using var item = fields.pdf_array_get(fieldIdx);
                if (oldXref != int.MinValue && item.pdf_to_num() == oldXref)
                {
                    foundInFields = true;
                    break;
                }
            }
            if (!foundInFields)
                return false;

            var choiceXrefs = GetIntList(entry, "choice_xrefs");
            if (choiceXrefs.Count == 0)
                return false;
            int wxref = choiceXrefs[0];
            using var kidTemplate = mupdf.mupdf.pdf_load_object(pdf, wxref);
            int parentXref = doc.GetNewXref();
            doc.UpdateObject(parentXref, "<<>>");
            using var parent = mupdf.mupdf.pdf_new_indirect(pdf, parentXref, 0);
            foreach (string key in Page.NonWidgetKeys)
            {
                var kidItem = Helpers.PdfDictGets(kidTemplate, key);
                if (!PdfNull(kidItem))
                {
                    Helpers.PdfDictPuts(parent, key, kidItem);
                    Helpers.PdfDictDel(kidTemplate, key);
                }
                else
                    kidItem.Dispose();
            }

            using var kids = Helpers.PdfDictPutArray(parent, "Kids", widgets.Count);

            for (int i = 0; i < choiceXrefs.Count; i++)
            {
                int xref = choiceXrefs[i];
                using var kid = mupdf.mupdf.pdf_new_indirect(pdf, xref, 0);
                Helpers.PdfDictPuts(kid, "Parent", mupdf.mupdf.pdf_new_indirect(pdf, parentXref, 0));
                Helpers.PdfArrayPush(kids, mupdf.mupdf.pdf_new_indirect(pdf, xref, 0));
                if (i == 0)
                    continue;
                foreach (string key in Page.NonWidgetKeys)
                    Helpers.PdfDictDel(kid, key);
            }

            string entryValue = GetString(entry, "value");
            if (!string.IsNullOrEmpty(entryValue))
                Helpers.PdfDictPutName(parent, "V", entryValue);
            else
                Helpers.PdfDictPutName(parent, "V", "Off");

            mupdf.mupdf.pdf_array_put(fields, fieldIdx, parent);

            entry["xref"] = parentXref;
            entry["rbg_type"] = "parent";
            entry["terminal"] = true;
            return true;
        }

        /// <summary>
        /// Repairs a flat field by ensuring it has the correct structure.
        /// A set of widgets with the same field name (and field type) which
        /// either have no parent or different parents are called a "flat" field.
        /// </summary>
        public bool RepairFlatField(string fieldName)
        {
            if (!Fields.TryGetValue(fieldName, out var entry) || entry == null)
                return false;
            if (!GetBool(entry, "invalid_parent_structure"))
                return false;
            var widgets = GetWidgetList(entry);
            Document doc = Doc;
            var pdf = _pdfDoc;
            int parentXref = doc.GetNewXref();
            doc.UpdateObject(parentXref, "<<>>");
            using var parent = mupdf.mupdf.pdf_new_indirect(pdf, parentXref, 0);
            using var kids = Helpers.PdfDictPutArray(parent, "Kids", widgets.Count);
            for (int i = 0; i < widgets.Count; i++)
            {
                Widget widget = widgets[i];
                int kidXref = widget.Xref;
                using var kid = mupdf.mupdf.pdf_new_indirect(pdf, kidXref, 0);
                foreach (string key in Page.NonWidgetKeys)
                {
                    var kidObj = Helpers.PdfDictGets(kid, key);
                    if (!PdfNull(kidObj))
                    {
                        if (i == 0)
                            Helpers.PdfDictPuts(parent, key, kidObj);
                        else
                            kidObj.Dispose();
                        Helpers.PdfDictDel(kid, key);
                    }
                    else
                        kidObj.Dispose();
                }
                Helpers.PdfDictPuts(kid, "Parent", mupdf.mupdf.pdf_new_indirect(pdf, parentXref, 0));
                Helpers.PdfArrayPush(kids, mupdf.mupdf.pdf_new_indirect(pdf, kidXref, 0));
            }
            using var trailer = mupdf.mupdf.pdf_trailer(pdf);
            using var fields = Helpers.PdfDictGetl(trailer, "Root", "AcroForm", "Fields");
            if (PdfIsArray(fields))
            {
                for (int i = mupdf.mupdf.pdf_array_len(fields) - 1; i >= 0; i--)
                {
                    using var f = fields.pdf_array_get(i);
                    using var fname = Helpers.PdfDictGets(f, "T");
                    if (fname.pdf_to_text_string() == fieldName)
                        mupdf.mupdf.pdf_array_delete(fields, i);
                }
                Helpers.PdfArrayPush(fields, mupdf.mupdf.pdf_new_indirect(pdf, parentXref, 0));
            }
            return true;
        }

        /// <summary>
        /// Splits up a combined field-widget.
        /// The results are separate field and widget PDF dictionaries having the
        /// standard /Kids ↔ /Parent relationship.
        /// </summary>
        public bool RepairFieldWidget(string fieldName)
        {
            Document doc = Doc;
            var pdf = _pdfDoc;
            if (!Fields.TryGetValue(fieldName, out var entry) || entry == null)
                return false;
            if (!GetBool(entry, "is_widget"))
                return false;
            using var trailer = mupdf.mupdf.pdf_trailer(pdf);
            using var fields = Helpers.PdfDictGetl(trailer, "Root", "AcroForm", "Fields");
            var widgetList = GetWidgetList(entry);
            if (widgetList.Count == 0)
                return false;
            Widget widget = widgetList[0];
            int wxref = widget.Xref;
            using var widgetObj = mupdf.mupdf.pdf_new_indirect(pdf, wxref, 0);

            mupdf.PdfObj kids;
            bool disposeKids = false;
            if (fieldName.Contains("."))
            {
                using var parent = Helpers.PdfDictGets(widgetObj, "Parent");
                if (!PdfIsDict(parent))
                    return false;
                kids = Helpers.PdfDictGets(parent, "Kids");
                disposeKids = true;
                if (!PdfIsArray(kids))
                {
                    kids.Dispose();
                    return false;
                }
            }
            else
                kids = fields;

            try
            {
                bool foundInKids = false;
                int kidIdx = -1;
                int kidsLen = PdfIsArray(kids) ? mupdf.mupdf.pdf_array_len(kids) : 0;
                for (kidIdx = 0; kidIdx < kidsLen; kidIdx++)
                {
                    using var kid = kids.pdf_array_get(kidIdx);
                    if (kid.pdf_to_num() == wxref)
                    {
                        foundInKids = true;
                        break;
                    }
                }
                if (!foundInKids)
                    return false;
                int fieldXref = doc.GetNewXref();
                doc.UpdateObject(fieldXref, "<<>>");
                using var fieldObj = mupdf.mupdf.pdf_new_indirect(pdf, fieldXref, 0);

                foreach (string key in Page.NonWidgetKeys)
                {
                    var old = Helpers.PdfDictGets(widgetObj, key);
                    if (!PdfNull(old))
                    {
                        Helpers.PdfDictPuts(fieldObj, key, old);
                        Helpers.PdfDictDel(widgetObj, key);
                    }
                    else
                        old.Dispose();
                }

                Helpers.PdfDictPuts(widgetObj, "Parent", mupdf.mupdf.pdf_new_indirect(pdf, fieldXref, 0));

                using var fieldKids = Helpers.PdfDictPutArray(fieldObj, "Kids", 1);
                Helpers.PdfArrayPush(fieldKids, mupdf.mupdf.pdf_new_indirect(pdf, wxref, 0));

                mupdf.mupdf.pdf_array_put(kids, kidIdx, fieldObj);

                entry["is_widget"] = false;
                entry["terminal"] = true;
                Fields[fieldName] = entry;
                return true;
            }
            finally
            {
                if (disposeKids)
                    kids.Dispose();
            }
        }

        /// <summary>
        /// Set the value of a field identified by <paramref name="fieldName"/>.
        /// </summary>
        /// <param name="fieldName">The name of the field to update.</param>
        /// <param name="value">The value to set for the field.</param>
        /// <param name="recalculate">Whether to recalculate all fields.</param>
        public bool SetValue(string fieldName, object value, bool recalculate = false)
        {
            void UpdateWidgetLowlevel(Widget w, object rawValue, List<string> choices, string rbgType)
            {
                var pdf = _pdfDoc;
                if (!w.PageNumber.HasValue)
                    return;
                using var ppage = mupdf.mupdf.pdf_load_page(pdf, w.PageNumber.Value);
                var (annot, wObj) = WidgetObjectFromWidget(w, ppage);
                try
                {
                    mupdf.PdfObj onstate = null;
                    string on = null;
                    string onDecoded = null;
                    if ((int)w.FieldType == (int)WidgetType.CheckBox ||
                        (int)w.FieldType == (int)WidgetType.RadioButton)
                    {
                        onstate = mupdf.mupdf.pdf_button_field_on_state(wObj);
                        on = mupdf.mupdf.pdf_to_name(onstate);
                        onDecoded = $"{DecodePdfName(on)}";
                    }

                    try
                    {
                        if ((int)w.FieldType == (int)WidgetType.CheckBox)
                        {
                            var parent = Helpers.PdfDictGets(wObj, "Parent");
                            if (!PdfIsDict(parent))
                            {
                                parent.Dispose();
                                parent = wObj;
                            }
                            try
                            {
                                if (ValueEquals(rawValue, on) || ValueEquals(rawValue, onDecoded))
                                {
                                    using var asKey = mupdf.mupdf.pdf_new_name("AS");
                                    using var vKey = mupdf.mupdf.pdf_new_name("V");
                                    mupdf.mupdf.pdf_dict_put(wObj, asKey, onstate);
                                    mupdf.mupdf.pdf_dict_put(parent, vKey, onstate);
                                }
                                else
                                {
                                    Helpers.PdfDictPutName(wObj, "AS", "Off");
                                    Helpers.PdfDictPutName(parent, "V", "Off");
                                }
                            }
                            finally
                            {
                                if (!ReferenceEquals(parent, wObj))
                                    parent.Dispose();
                            }
                            mupdf.mupdf.pdf_update_widget(annot);
                            return;
                        }

                        if ((int)w.FieldType == (int)WidgetType.RadioButton)
                        {
                            if (rbgType == "parent")
                            {
                                using var parent = Helpers.PdfDictGets(wObj, "Parent");
                                if (!ValueEquals(rawValue, "Off") && ValueEquals(rawValue, onDecoded))
                                {
                                    using var vKey = mupdf.mupdf.pdf_new_name("V");
                                    using var asKey = mupdf.mupdf.pdf_new_name("AS");
                                    mupdf.mupdf.pdf_dict_put(parent, vKey, onstate);
                                    mupdf.mupdf.pdf_dict_put(wObj, asKey, onstate);
                                }
                                else
                                {
                                    Helpers.PdfDictPutName(wObj, "AS", "Off");
                                    if (ValueEquals(rawValue, "Off"))
                                        Helpers.PdfDictPutName(parent, "V", "Off");
                                }
                            }
                            else if (rbgType == "js")
                            {
                                if (w.FieldName == Convert.ToString(rawValue, CultureInfo.InvariantCulture))
                                    mupdf.mupdf.pdf_set_annot_field_value(pdf, annot, $"{on}", 1);
                                else
                                    mupdf.mupdf.pdf_set_annot_field_value(pdf, annot, "Off", 1);
                            }
                            else if (rbgType == "flat")
                            {
                                if (ValueEquals(rawValue, onDecoded))
                                {
                                    Doc.XrefSetKey(w.Xref, "V", "/" + onDecoded);
                                    Doc.XrefSetKey(w.Xref, "AS", "/" + onDecoded);
                                }
                                else
                                    mupdf.mupdf.pdf_set_annot_field_value(pdf, annot, "Off", 1);
                            }

                            mupdf.mupdf.pdf_update_widget(annot);
                            return;
                        }

                        string textValue = Convert.ToString(rawValue, CultureInfo.InvariantCulture) ?? "";
                        if ((int)w.FieldType == (int)WidgetType.Text)
                        {
                            mupdf.mupdf.pdf_set_annot_field_value(pdf, annot, textValue, 1);
                            mupdf.mupdf.pdf_update_widget(annot);
                            return;
                        }

                        mupdf.mupdf.pdf_set_annot_field_value(pdf, annot, textValue, 1);
                        mupdf.mupdf.pdf_update_widget(annot);
                    }
                    finally
                    {
                        onstate?.Dispose();
                    }
                }
                finally
                {
                    wObj.Dispose();
                    annot.Dispose();
                }
            }

            if (value == null)
                return false;

            if (!Fields.ContainsKey(fieldName))
            {
                Helpers.message($"Unknown field: {fieldName}");
                return false;
            }

            var entry = Fields[fieldName];
            if (!GetBool(entry, "terminal", true))
            {
                Helpers.message($"Non-terminal '{fieldName}' has no value.");
                return false;
            }

            var diag = GetDict(entry, "diagnosis");

            if (diag == null || !GetBool(diag, "ok"))
            {
                Helpers.message($"Cannot set value: '{fieldName}' diagnosis failed.");
                foreach (string p in GetStringList(diag, "problems"))
                    Helpers.message($"  - {p}");
                return false;
            }

            string ftype = GetString(entry, "type");
            var widgets = GetWidgetList(entry).Where(w => w.PageNumber.HasValue).ToList();
            if (widgets.Count == 0)
            {
                Helpers.message(
                    $"Cannot set value: Field '{fieldName}' has no page-bound widgets.");
                return false;
            }
            string rbgType = GetString(entry, "rbg_type");
            var choices = GetStringList(entry, "choices");
            if (IsOffToken(value) && (ftype == "checkbox" || ftype == "radio"))
                value = "Off";

            if (ftype == "text")
                value = Convert.ToString(value, CultureInfo.InvariantCulture);

            else if (ftype == "checkbox")
            {
                if (!ValueEquals(value, "Off"))
                    value = widgets.Count > 0 ? widgets[0].BtnOnState ?? "Yes" : "Yes";
            }

            else if (ftype == "radio")
            {
                if (!ValueEquals(value, "Off") && !choices.Contains(Convert.ToString(value, CultureInfo.InvariantCulture)))
                {
                    Helpers.message($"Warning: '{value}' not in allowed choices {FormatPyList(choices)}");
                    return false;
                }

                foreach (Widget w in widgets)
                    UpdateWidgetLowlevel(w, value, choices, rbgType);

                entry["value"] = value;
                if (recalculate)
                    RecalculateForm();
                return true;
            }

            else if (ftype == "choice")
            {
                string strValue = Convert.ToString(value, CultureInfo.InvariantCulture);
                if (choices.Count > 0 && !choices.Contains(strValue))
                    Helpers.message($"Warning: '{value}' not in allowed choices {FormatPyList(choices)}");
                value = strValue;
            }

            entry["value"] = value;
            rbgType = GetString(entry, "rbg_type");
            foreach (Widget w in widgets)
                UpdateWidgetLowlevel(w, value, choices, rbgType);
            if (recalculate)
                RecalculateForm();
            return true;
        }

        /// <summary>Export editable fields as a list of dictionaries.</summary>
        public List<Dictionary<string, object>> ToDicts()
        {
            var result = new List<Dictionary<string, object>>();

            foreach (var kv in Fields)
            {
                string name = kv.Key;
                var entry = kv.Value;
                var diag = GetDict(entry, "diagnosis");
                string ftype = GetString(entry, "type");
                if (diag == null ||
                    !GetBool(diag, "ok") ||
                    !GetBool(entry, "terminal", true) ||
                    ftype == "signature" ||
                    ftype == "button")
                    continue;

                result.Add(new Dictionary<string, object>
                {
                    ["field"] = name,
                    ["type"] = entry["type"],
                    ["format"] = entry["format"],
                    ["editable"] = HasPages(entry),
                    ["choices"] = GetStringList(entry, "choices"),
                    ["current_value"] = entry.TryGetValue("value", out var cv) ? cv : null,
                    ["new_value"] = null,
                });
            }

            return result;
        }

        /// <summary>Export editable fields as a JSON string, optionally writing <paramref name="file"/>.</summary>
        public string ToJson(string file = null)
        {
            var result = ToDicts();
            string jsonStr = JsonConvert.SerializeObject(result);
            if (!string.IsNullOrEmpty(file))
            {
                File.WriteAllText(file, jsonStr, new UTF8Encoding(false));
                return null;
            }
            return jsonStr;
        }

        /// <summary>Import form field value changes from a list of dictionaries.</summary>
        public void FromDicts(IEnumerable<Dictionary<string, object>> dicts, bool recalculate = true)
        {
            int success = 0;
            if (dicts != null)
            {
                foreach (var item in dicts)
                {
                    if (item == null)
                        continue;
                    string fieldName = item.TryGetValue("field", out var fn) ? Convert.ToString(fn, CultureInfo.InvariantCulture) : null;
                    object newValue = NativeValue(item.TryGetValue("new_value", out var nv) ? nv : null);

                    if (newValue == null || (newValue is string s && s == ""))
                        continue;

                    if (!Fields.ContainsKey(fieldName ?? ""))
                    {
                        Helpers.message($"Warning: unknown field '{fieldName}' in import");
                        continue;
                    }

                    bool ok = SetValue(fieldName, newValue, recalculate: false);
                    if (!ok)
                        Helpers.message($"Failed to set '{fieldName}' = '{newValue}'");
                    else
                        success++;
                }
            }

            if (success == 0)
                throw new ValueErrorException("No fields were updated.");

            if (recalculate)
                RecalculateForm();
            Refresh();
            Helpers.message($"Fields successfully updated: {success}.");
        }

        /// <summary>Import form field value changes from a JSON string.</summary>
        public void FromJson(string jsonStr, bool recalculate = true)
        {
            var raw = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(jsonStr ?? "[]");
            var dicts = new List<Dictionary<string, object>>();
            if (raw != null)
            {
                foreach (var item in raw)
                {
                    var native = new Dictionary<string, object>();
                    if (item != null)
                    {
                        foreach (var kv in item)
                            native[kv.Key] = NativeValue(kv.Value);
                    }
                    dicts.Add(native);
                }
            }
            FromDicts(dicts, recalculate: recalculate);
        }

        /// <summary>Produce a CSV string listing all editable fields with metadata.</summary>
        public string ToCsv(string file = null)
        {
            var sb = new StringBuilder();
            WriteCsvRow(sb, "field", "type", "format", "editable", "choices", "current_value", "new_value");

            foreach (var kv in Fields)
            {
                string name = kv.Key;
                var entry = kv.Value;
                var diag = GetDict(entry, "diagnosis");
                string ftype = GetString(entry, "type");
                if (!GetBool(entry, "terminal") ||
                    ftype == "signature" ||
                    ftype == "button" ||
                    diag == null ||
                    !GetBool(diag, "ok"))
                    continue;

                var choices = GetStringList(entry, "choices");
                string choicesStr = choices.Count > 0 ? string.Join("|", choices) : "";
                string currentValue = GetString(entry, "value") ?? "";
                WriteCsvRow(
                    sb,
                    name,
                    GetString(entry, "type") ?? "",
                    GetString(entry, "format") ?? "",
                    HasPages(entry) ? "yes" : "no",
                    choicesStr,
                    currentValue,
                    "");
            }

            string csvContent = sb.ToString();
            if (!string.IsNullOrEmpty(file))
            {
                File.WriteAllText(file, csvContent, new UTF8Encoding(false));
                return null;
            }
            return csvContent;
        }

        /// <summary>Read a CSV with a 'field' and 'new_value' column and apply updates.</summary>
        internal void ApplyCsvUpdates(string csvStr, bool recalculate = true)
        {
            var rows = ParseCsv(csvStr ?? "");
            int success = 0;
            if (rows.Count == 0)
                throw new ValueErrorException("No fields were updated.");
            var header = rows[0];
            int fieldIdx = IndexOfHeader(header, "field");
            int newValueIdx = IndexOfHeader(header, "new_value");
            for (int r = 1; r < rows.Count; r++)
            {
                var row = rows[r];
                string name = fieldIdx >= 0 && fieldIdx < row.Count ? row[fieldIdx] : null;
                string newValue = newValueIdx >= 0 && newValueIdx < row.Count ? row[newValueIdx] : null;
                if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(newValue))
                {
                    SetValue(name, newValue, recalculate: false);
                    success++;
                }
            }
            if (success == 0)
                throw new ValueErrorException("No fields were updated.");

            if (recalculate)
                RecalculateForm();
            Refresh();
            Helpers.message($"Fields successfully updated: {success}.");
        }

        /// <summary>Import form field value changes from a CSV file.</summary>
        public void FromCsv(string filepath, bool recalculate = true)
        {
            string csvStr = File.ReadAllText(filepath, Encoding.UTF8);
            ApplyCsvUpdates(csvStr, recalculate: recalculate);
            Helpers.message($"from_csv({filepath}) completed.");
        }

        /// <summary>
        /// Recalculate PDF form fields that have /AA/C JavaScripts.
        /// Appearance dictionaries are removed first so they are regenerated.
        /// </summary>
        public void RecalculateForm() => Doc.RecalculateForm();

        static bool PdfNull(mupdf.PdfObj obj)
            => obj == null || obj.m_internal == null || obj.pdf_is_null() != 0;

        static bool PdfIsArray(mupdf.PdfObj obj)
            => obj != null && obj.m_internal != null && mupdf.mupdf.pdf_is_array(obj) != 0;

        static bool PdfIsDict(mupdf.PdfObj obj)
            => obj != null && obj.m_internal != null && mupdf.mupdf.pdf_is_dict(obj) != 0;

        static bool GetBool(Dictionary<string, object> d, string key, bool defaultValue = false)
        {
            if (d == null || !d.TryGetValue(key, out var v) || v == null)
                return defaultValue;
            if (v is bool b)
                return b;
            return defaultValue;
        }

        static string GetString(Dictionary<string, object> d, string key)
        {
            if (d == null || !d.TryGetValue(key, out var v) || v == null)
                return null;
            return Convert.ToString(v, CultureInfo.InvariantCulture);
        }

        static Dictionary<string, object> GetDict(Dictionary<string, object> d, string key)
        {
            if (d != null && d.TryGetValue(key, out var v) && v is Dictionary<string, object> dict)
                return dict;
            return null;
        }

        static List<Widget> GetWidgetList(Dictionary<string, object> d)
        {
            if (d != null && d.TryGetValue("widgets", out var v) && v is List<Widget> list)
                return list;
            var created = new List<Widget>();
            if (d != null)
                d["widgets"] = created;
            return created;
        }

        static List<int> GetIntList(Dictionary<string, object> d, string key)
        {
            if (d == null || !d.TryGetValue(key, out var v) || v == null)
                return new List<int>();
            if (v is List<int> ints)
                return ints;
            var result = new List<int>();
            if (v is IEnumerable enumerable && v is not string)
            {
                foreach (var item in enumerable)
                {
                    if (item is int i)
                        result.Add(i);
                    else if (item != null && int.TryParse(Convert.ToString(item, CultureInfo.InvariantCulture), out int p))
                        result.Add(p);
                }
            }
            return result;
        }

        static List<string> GetStringList(Dictionary<string, object> d, string key)
        {
            if (d == null || !d.TryGetValue(key, out var v) || v == null)
                return new List<string>();
            if (v is List<string> strings)
                return strings;
            var result = new List<string>();
            if (v is IEnumerable enumerable && v is not string)
            {
                foreach (var item in enumerable)
                    result.Add(item == null ? null : Convert.ToString(item, CultureInfo.InvariantCulture));
            }
            return result;
        }

        static bool HasPages(Dictionary<string, object> entry)
        {
            if (entry == null || !entry.TryGetValue("pages", out var p) || p == null)
                return false;
            if (p is ICollection c)
                return c.Count > 0;
            return true;
        }

        static bool HasItems(object value)
        {
            if (value == null)
                return false;
            if (value is string s)
                return s.Length > 0;
            if (value is ICollection c)
                return c.Count > 0;
            return true;
        }

        static bool IsEmptyOrOff(object value)
        {
            if (value == null)
                return true;
            string s = Convert.ToString(value, CultureInfo.InvariantCulture);
            return s == "" || s == "Off";
        }

        static bool IsOffToken(object value)
        {
            if (value is bool b)
                return !b;
            if (value is byte || value is sbyte || value is short || value is ushort ||
                value is int || value is uint || value is long || value is ulong)
                return Convert.ToInt64(value, CultureInfo.InvariantCulture) == 0;
            if (value is string s)
                return s == "off" || s == "Off" || s == "False" || s == "false";
            return false;
        }

        static bool ValueEquals(object value, string expected)
        {
            if (expected == null)
                return value == null;
            return Convert.ToString(value, CultureInfo.InvariantCulture) == expected;
        }

        static string FormatPyList(IEnumerable<string> items)
        {
            if (items == null)
                return "[]";
            return "[" + string.Join(", ", items.Select(s => s == null ? "None" : $"'{s}'")) + "]";
        }

        static int NaturalCompare(string a, string b)
        {
            string[] pa = NaturalSplitRegex.Split(a ?? "");
            string[] pb = NaturalSplitRegex.Split(b ?? "");
            int n = Math.Min(pa.Length, pb.Length);
            for (int i = 0; i < n; i++)
            {
                bool aNum = int.TryParse(pa[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out int na);
                bool bNum = int.TryParse(pb[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out int nb);
                int c = aNum && bNum
                    ? na.CompareTo(nb)
                    : string.CompareOrdinal(pa[i], pb[i]);
                if (c != 0)
                    return c;
            }
            return pa.Length.CompareTo(pb.Length);
        }

        static object NativeValue(object value)
        {
            if (value is JValue jv)
                return jv.Value;
            if (value is JArray ja)
            {
                var list = new List<object>();
                foreach (var t in ja)
                    list.Add(NativeValue(t));
                return list;
            }
            if (value is JObject jo)
            {
                var d = new Dictionary<string, object>();
                foreach (var p in jo.Properties())
                    d[p.Name] = NativeValue(p.Value);
                return d;
            }
            return value;
        }

        static void WriteCsvRow(StringBuilder sb, params string[] fields)
        {
            for (int i = 0; i < fields.Length; i++)
            {
                if (i > 0)
                    sb.Append(',');
                sb.Append(CsvEscape(fields[i] ?? ""));
            }
            sb.Append("\r\n");
        }

        static string CsvEscape(string s)
        {
            if (s.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0)
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            return s;
        }

        static List<List<string>> ParseCsv(string csv)
        {
            var rows = new List<List<string>>();
            var row = new List<string>();
            var sb = new StringBuilder();
            bool inQuotes = false;
            for (int i = 0; i < csv.Length; i++)
            {
                char c = csv[i];
                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < csv.Length && csv[i + 1] == '"')
                        {
                            sb.Append('"');
                            i++;
                        }
                        else
                            inQuotes = false;
                    }
                    else
                        sb.Append(c);
                }
                else if (c == '"')
                    inQuotes = true;
                else if (c == ',')
                {
                    row.Add(sb.ToString());
                    sb.Clear();
                }
                else if (c == '\n')
                {
                    if (sb.Length > 0 && sb[sb.Length - 1] == '\r')
                        sb.Length--;
                    row.Add(sb.ToString());
                    sb.Clear();
                    rows.Add(row);
                    row = new List<string>();
                }
                else
                    sb.Append(c);
            }
            if (inQuotes || sb.Length > 0 || row.Count > 0)
            {
                row.Add(sb.ToString());
                rows.Add(row);
            }
            return rows;
        }

        static int IndexOfHeader(List<string> header, string name)
        {
            for (int i = 0; i < header.Count; i++)
            {
                if (string.Equals(header[i]?.Trim(), name, StringComparison.Ordinal))
                    return i;
            }
            return -1;
        }

        internal List<string> field_names() => FieldNames();
        internal Dictionary<string, object> field_info(string name) => FieldInfo(name);
        internal List<Dictionary<string, object>> list_valid_terminal_fields() => ListValidTerminalFields();
        internal bool set_value(string fieldName, object value, bool recalculate = false) => SetValue(fieldName, value, recalculate);
        internal List<Dictionary<string, object>> to_dicts() => ToDicts();
        internal void from_dicts(IEnumerable<Dictionary<string, object>> dicts, bool recalculate = true) => FromDicts(dicts, recalculate);
        internal string to_json(string file = null) => ToJson(file);
        internal void from_json(string jsonStr, bool recalculate = true) => FromJson(jsonStr, recalculate);
        internal string to_csv(string file = null) => ToCsv(file);
        internal void from_csv(string filepath, bool recalculate = true) => FromCsv(filepath, recalculate);
        internal bool repair_flat_rbg(string fieldName) => RepairFlatRbg(fieldName);
        internal bool repair_flat_field(string fieldName) => RepairFlatField(fieldName);
        internal bool repair_field_widget(string fieldName) => RepairFieldWidget(fieldName);
        internal void refresh() => Refresh();
    }
}
