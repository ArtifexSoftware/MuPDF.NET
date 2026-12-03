.. include:: ../../header.rst

==============================
43-FormFields
==============================

List the PDF AcroForm with ``Document.GetFormFields``, then change values and export CSV / JSON.

GitHub: `43-FormFields <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/43-FormFields>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

``widgets.pdf`` is the same one-page form as :doc:`08-FormWidgets </examples/widgets/index>` (text, checkbox, radio, combo, list). ``GetFormFields`` is document-wide: radio buttons collapse to one ``plan`` field. ``Page.Widgets`` lists each widget instance instead.

Each feature is its own method. ``FormFields()`` opens the PDF and calls them:

.. code-block:: cs

    using MuPDF.NET;

    using (var doc = Document.Open(@"D:\widgets.pdf"))
    {
        var fields = doc.GetFormFields();
        FieldCounts(fields);
        ListFields(fields);
        ListTerminalFields(fields);
        RepairFields(fields);
        SetFieldValue(fields);
        ImportFromDicts(fields);
        ImportFromJson(fields);
        ImportFromCsv(fields, csvPath);
        ExportJson(fields, jsonPath);
        ExportCsv(fields, csvPath);
    }

API: :meth:`Document.Open`, :meth:`Document.GetFormFields`.

To **list each widget on a page**, see :doc:`08-FormWidgets </examples/widgets/index>`. To **extract name → value bags**, see :doc:`39-GetKeyValues </examples/getkeyvalues/index>`.

``widgets.pdf``:

.. image:: ../../images/examples-formfields.png
   :alt: widgets.pdf page 1 with filled AcroForm fields
   :width: 420


Read FormFields counts and the owning document
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Read FormFields counts and the owning document</summary>
    static void FieldCounts(FormFields fields)
    {
        Console.WriteLine($"fields.Doc.PageCount = {fields.Doc.PageCount}");
        Console.WriteLine($"fields.Fields.Count = {fields.Fields.Count}");
        Console.WriteLine($"fields.CountFlatRbgs = {fields.CountFlatRbgs}");
        Console.WriteLine($"fields.CountFlatFields = {fields.CountFlatFields}");
        Console.WriteLine($"fields.CountFieldWidgets = {fields.CountFieldWidgets}");
    }

API: :attr:`FormFields.Doc`, :attr:`FormFields.Fields`, :attr:`FormFields.CountFlatRbgs`, :attr:`FormFields.CountFlatFields`, :attr:`FormFields.CountFieldWidgets`.

Result:

.. literalinclude:: formfields.txt
   :language: text
   :lines: 1-5


List every AcroForm field name, type, and value
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>List every AcroForm field name, type, and value</summary>
    static void ListFields(FormFields fields)
    {
        foreach (string name in fields.FieldNames())
        {
            var info = fields.FieldInfo(name);
            Console.WriteLine($"{name} {info["type"]} {info["value"]}");
        }
    }

API: :meth:`FormFields.FieldNames`, :meth:`FormFields.FieldInfo`.

Result:

.. literalinclude:: formfields.txt
   :language: text
   :lines: 6-12


List terminal fields whose values can be changed
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>List terminal fields whose values can be changed</summary>
    static void ListTerminalFields(FormFields fields)
    {
        var terminal = fields.ListValidTerminalFields();
        Console.WriteLine($"terminalCount={terminal.Count}");
        foreach (var item in terminal.OrderBy(t => Convert.ToString(t["name"]), StringComparer.Ordinal))
            Console.WriteLine($"{item["name"]} {item["type"]} {item["value"]}");
    }

API: :meth:`FormFields.ListValidTerminalFields`.

Result:

.. literalinclude:: formfields.txt
   :language: text
   :lines: 13-20


Repair flat field structure, then rebuild the synopsis
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

This form is already parent-child, so the repair methods return ``false``.

.. code-block:: cs

    /// <summary>Repair flat field structure, then rebuild the synopsis</summary>
    static void RepairFields(FormFields fields)
    {
        // widgets.pdf is already a parent-child form; these return false.
        Console.WriteLine($"repairFieldWidget={fields.RepairFieldWidget("fullName")}");
        Console.WriteLine($"repairFlatRbg={fields.RepairFlatRbg("plan")}");
        Console.WriteLine($"repairFlatField={fields.RepairFlatField("country")}");
        fields.Refresh();
        Console.WriteLine($"fields.CountFieldWidgets = {fields.CountFieldWidgets}");
    }

API: :meth:`FormFields.RepairFieldWidget`, :meth:`FormFields.RepairFlatRbg`, :meth:`FormFields.RepairFlatField`, :meth:`FormFields.Refresh`.

Result:

.. literalinclude:: formfields.txt
   :language: text
   :lines: 21-24


Set one terminal field value
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

Updates are in-memory only; the input PDF is not overwritten.

.. code-block:: cs

    /// <summary>Set one terminal field value</summary>
    static void SetFieldValue(FormFields fields)
    {
        fields.SetValue("fullName", "Ada Byron");
        Console.WriteLine($"fullName={fields.FieldInfo("fullName")["value"]}");
    }

API: :meth:`FormFields.SetValue`, :meth:`FormFields.FieldInfo`.

Result:

.. literalinclude:: formfields.txt
   :language: text
   :lines: 25


Export fields to dictionaries, then import a new value
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Export fields to dictionaries, then import a new value</summary>
    static void ImportFromDicts(FormFields fields)
    {
        Console.WriteLine($"dictCount={fields.ToDicts().Count}");
        fields.FromDicts(new List<Dictionary<string, object>>
        {
            new() { ["field"] = "language", ["new_value"] = "Python" },
        });
        Console.WriteLine($"language={fields.FieldInfo("language")["value"]}");
    }

API: :meth:`FormFields.ToDicts`, :meth:`FormFields.FromDicts`.

Result:

.. literalinclude:: formfields.txt
   :language: text
   :lines: 26-27


Import a field value from JSON
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Import a field value from JSON</summary>
    static void ImportFromJson(FormFields fields)
    {
        fields.FromJson("[{\"field\":\"country\",\"new_value\":\"Japan\"}]");
        Console.WriteLine($"country={fields.FieldInfo("country")["value"]}");
    }

API: :meth:`FormFields.FromJson`.

Result:

.. literalinclude:: formfields.txt
   :language: text
   :lines: 28


Import a field value from a CSV file
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Import a field value from a CSV file produced by ToCsv</summary>
    static void ImportFromCsv(FormFields fields, string csvPath)
    {
        string importCsvPath = Path.Combine(Path.GetDirectoryName(csvPath)!, "fields-import.csv");
        File.WriteAllText(
            importCsvPath,
            "field,type,format,editable,choices,current_value,new_value\nemail,text,string,yes,,ada@example.com,ada@artifex.com\n",
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        fields.FromCsv(importCsvPath);
        Console.WriteLine($"email={fields.FieldInfo("email")["value"]}");
    }

API: :meth:`FormFields.FromCsv`.

Result:

.. literalinclude:: formfields.txt
   :language: text
   :lines: 29


Export editable fields as JSON
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Export editable fields as JSON</summary>
    static void ExportJson(FormFields fields, string jsonPath)
    {
        string json = fields.ToJson();
        fields.ToJson(file: jsonPath);
        Console.WriteLine($"jsonChars={json.Length}");
    }

API: :meth:`FormFields.ToJson`.

Result:

.. literalinclude:: formfields.txt
   :language: text
   :lines: 30


Export editable fields as CSV
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Export editable fields as CSV</summary>
    static void ExportCsv(FormFields fields, string csvPath)
    {
        string csv = fields.ToCsv();
        File.WriteAllText(csvPath, csv, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        Console.WriteLine($"csvChars={csv.Length}");
    }

API: :meth:`FormFields.ToCsv`.

Result:

.. literalinclude:: formfields.txt
   :language: text
   :lines: 31

CSV written to ``fields.csv`` (values after the in-memory updates):

.. literalinclude:: fields.csv
   :language: text


.. include:: ../../footer.rst
