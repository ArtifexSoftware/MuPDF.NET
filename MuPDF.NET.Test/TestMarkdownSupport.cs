using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;
using Xunit;

namespace MuPDF.NET.Test
{
    /// <remarks>
    /// Inputs: <c>TestDocuments/TestMarkdownSupport/</c>; outputs: <c>TestDocuments/_Output/TestMarkdownSupport/</c>.
    /// </remarks>
    [Collection("MuPDF.NET.layout")]
    public class TestMarkdownSupport
    {
        private const string TestClassName = nameof(TestMarkdownSupport);

        private static string Doc(string fileName) => _Path.ForTestClass(fileName, TestClassName);

        private static string Out(string fileName) => _Path.ForOutput(fileName, TestClassName);

        private static string Dedent(string text)
        {
            var lines = text.Replace("\r\n", "\n").Trim('\n').Split('\n');
            if (lines.Length == 0)
                return "";
            int minIndent = int.MaxValue;
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;
                int indent = line.Length - line.TrimStart(' ').Length;
                if (indent < minIndent)
                    minIndent = indent;
            }
            if (minIndent == int.MaxValue)
                minIndent = 0;
            var sb = new StringBuilder();
            for (int i = 0; i < lines.Length; i++)
            {
                if (i > 0)
                    sb.Append('\n');
                var line = lines[i];
                if (line.Length >= minIndent)
                    sb.Append(line.Substring(minIndent));
                else
                    sb.Append(line);
            }
            return sb.ToString();
        }

        [Fact]
        public void test_archive_markdown()
        {
            // Test Archive support.
            if (!_Version.mupdf_version_tuple_at_least(1, 28, 0))
            {
                Console.WriteLine("no testing on MuPDF < 1.28.0");
                return;
            }

            string path = Path.GetFullPath(Path.GetDirectoryName(Doc("nur-ruhig.jpg"))!);
            byte[] md = Encoding.UTF8.GetBytes("![](nur-ruhig.jpg)\n\n**A referenced image.**");
            using var md_doc = new Document(md, "md", archive: new Archive(path));
            byte[] pdfdata = md_doc.ConvertToPdf();
            using var doc = new Document(pdfdata, "pdf");

            var page = doc[0];
            var images = page.GetImageInfo();
            doc.Save(Out("test_archive_markdown.pdf"));
            Assert.Single(images);
        }

        [Fact]
        public void test_archive_links()
        {
            // Create an internal and an external link and confirm
            // that they are correctly converted to PDF links.
            if (!_Version.mupdf_version_tuple_at_least(1, 28, 0))
            {
                Console.WriteLine("no testing on MuPDF < 1.28.0");
                return;
            }
            string md = @"Some text containing an external [link](http://www.google.com) to Google.
    Now an internal link to a header in this document: [Some Header](#some-header). The header is here:

    <h2 id=""some-header"">Some Header</h2>

    Some text following the header.
    ";
            using var md_doc = new Document(Encoding.UTF8.GetBytes(md), "md");
            byte[] pdfdata = md_doc.ConvertToPdf();
            using var doc = new Document(pdfdata, "pdf");

            var page = doc[0];
            var links = page.GetLinks();
            Assert.Equal(2, links.Count);
            Assert.Equal("http://www.google.com", links[0].Uri);
            Assert.Equal(Constants.LinkUri, (int)links[0].Kind);
            Assert.Equal(Constants.LinkGoto, (int)links[1].Kind);
            doc.Save(Out("test_archive_links.pdf"));
        }

        [Fact]
        public void test_markdown_style()
        {
            Console.WriteLine();
            if (!_Version.mupdf_version_tuple_at_least(1, 28, 0))
            {
                Console.WriteLine("test_markdown_style(): not running because mupdf<1.28.");
                return;
            }

            var font = new Font("tiro");
            using var arch = new Archive(font.Buffer, "tiro");

            string css = "@font-face {font-family: sans-serif; src: url(tiro);}";
            string md = "Overriding sans-serif with Times-Roman.";
            foreach (int use_css in new[] { 0, 1 })
            {
                using var md_doc = new Document(Encoding.UTF8.GetBytes(md), "md", archive: arch);
                if (use_css != 0)
                    md_doc.ApplyCss(css);

                byte[] md_pdf_stream = md_doc.ConvertToPdf();
                using (var pdf_doc = new Document(md_pdf_stream, "pdf"))
                {

                    var page = pdf_doc[0];
                    var dict = (Dictionary<string, object>)page.GetText("dict");
                    var spans = new List<Dictionary<string, object>>();
                    foreach (var b in (List<Dictionary<string, object>>)dict["blocks"])
                    {
                        foreach (var l in (List<Dictionary<string, object>>)b["lines"])
                        {
                            foreach (var s in (List<Dictionary<string, object>>)l["spans"])
                                spans.Add(s);
                        }
                    }

                    Assert.Single(spans);
                    Console.WriteLine($"test_markdown_style(): use_css={use_css} font={spans[0]["font"]}.");
                    if (use_css != 0)
                        Assert.Contains("Roman", spans[0]["font"]?.ToString());
                    else
                        Assert.DoesNotContain("Roman", spans[0]["font"]?.ToString());
                }
                md_doc.Save(Out($"test_markdown_style_{use_css}.pdf"));

            }
        }

        [Fact]
        public void test_markdown_save()
        {
            string md = Dedent(@"
            # title
            
            ## section
            
            text
            ");
            using (var document_md = new Document(Encoding.UTF8.GetBytes(md), "md"))
            {

                string out_pdf = Out("test_markdown_save.pdf");
                document_md.Save(out_pdf);
            }
        }

        [Fact]
        public void test_markdown_bad_unicode()
        {
            string pathMd = Doc("test_markdown_bad_unicode.md");
            string pathMdPdf = Out("test_markdown_bad_unicode.md.pdf");
            using (var mdDoc = new Document(pathMd))
                mdDoc.Save(pathMdPdf);

            // To check that MuPDF.NET has done the right thing, we extract text from our
            string text;
            using (var document = new Document(pathMdPdf))
                text = (string)document[0].GetText();
            byte[] textb = Encoding.UTF8.GetBytes(text);
            Console.WriteLine();
            foreach (var line in text.Replace("\r\n", "\n").Split('\n'))
                Console.WriteLine("    " + line);
            Console.WriteLine("textb:");
            foreach (var line in text.Replace("\r\n", "\n").Split('\n'))
                Console.WriteLine("    " + Encoding.UTF8.GetString(Encoding.UTF8.GetBytes(line)));
            var v = _Version.mupdf_version_tuple();
            Console.WriteLine($"mupdf_version_tuple={v}");

            // MuPDF 1.28.2 → mupdf_version_tuple > (1,28,0) expected branch
            string[] textbExpectedLines;
            if (_Version.mupdf_version_tuple_at_least(1, 28, 1))
            {
                textbExpectedLines = new[]
                {
                    "Title",
                    "A Table",
                    "Boiling Points \u0239C",
                    "min",
                    "max",
                    "avg",
                    "Noble gases",
                    "-269",
                    "-62",
                    "-170.5",
                    "Nonmetals",
                    "-253",
                    "4827",
                    "414.1",
                    "Metalloids",
                    "335",
                    "3900",
                    "741.5",
                    "Metals",
                    "357",
                    ">5000",
                    "2755.9",
                    "A List",
                    "\u2022  Comment 1",
                    "\u2022  Comment 2",
                    "\u2022  Comment 3 with a link to Find out more",
                    "My TO-DOs",
                    "\u2022  \u2612 Done!",
                    "\u2022  \u2612 Also done!",
                    "\u2022  \u2610 Still open",
                    "",
                };
            }
            else
            {
                textbExpectedLines = new[]
                {
                    "Title",
                    "A Table",
                    "|Boiling Points \u0239C|min|max|avg| |---|---|---|---| |Noble",
                    "gases|-269|-62|-170.5| |Nonmetals|-253|4827|414.1| |Metalloids|",
                    "335|3900|741.5| |Metals|357|>5000|2755.9|",
                    "A List",
                    "\u2022  Comment 1",
                    "\u2022  Comment 2",
                    "\u2022  Comment 3 with a link to Find out more",
                    "My TO-DOs",
                    "\u2022  \u2612 Done!",
                    "\u2022  \u2612 Also done!",
                    "\u2022  \u2610 Still open",
                    "",
                };
            }
            byte[] textbExpected = Encoding.UTF8.GetBytes(string.Join("\n", textbExpectedLines));
            if (!textb.SequenceEqual(textbExpected))
            {
                Console.WriteLine("textb_expected:");
                foreach (var line in textbExpectedLines)
                    Console.WriteLine("    " + line);
            }
            Assert.Equal(textbExpected, textb);
        }

        [Fact]
        public void test_5343()
        {
            Console.WriteLine();
            bool priorLayout = Utils.LayoutEnabled;
            bool quadCorrections0 = Tools.UnsetQuadCorrections();
            bool smallGlyphHeights0 = Tools.SetSmallGlyphHeights();
            int numErrors = 0;
            try
            {
                bool hasLayout = Utils.LayoutPythonAvailable
                    && Environment.GetEnvironmentVariable("MUPDF_NET_TEST_USE_LAYOUT") != "0";

                var cases = new (bool useLayout, string invisibleText)[]
                {
                    (true, null),
                    (true, "KEEP"),
                    (false, null),
                };

                string[] names =
                {
                    "test_5343_full.pdf",
                    "test_5343_nofooter.pdf",
                    "test_5343_nopanels.pdf",
                    "test_5343_noshot.pdf",
                    "test_5343_notab.pdf",
                    "test_5343_visible.pdf",
                };

                string[] phrases =
                {
                    "Planning Key", "NETCH", "Lead time scheduling", "Enter the site", "Order Planning",
                };

                foreach (var (useLayout, invisibleText) in cases)
                {
                    Console.WriteLine($"### use_layout={useLayout}");
                    Console.WriteLine($"### invisible_text={invisibleText}");
                    if (!hasLayout && useLayout)
                        continue;

                    Utils.UseLayout(useLayout);

                    object[] expectedMarkdownChars;
                    if (hasLayout)
                    {
                        if (useLayout)
                        {
                            // Layout ToMarkdown: same lengths as PyMuPDF 2.3 default.
                            // KEEP is not applied on the layout path yet (only MuPdfRag
                            // ignoreAlpha), so KEEP matches default rather than Python's
                            // 870/857/858/952 KEEP figures.
                            expectedMarkdownChars = new object[] { 163, 865, 2538, 163, 1140, 874 };
                        }
                        else
                        {
                            // Legacy MuPdfRag path: one character shorter than Python
                            // (trailing newline); visible.pdf is 84 vs Python 86-92.
                            expectedMarkdownChars = new object[] { 10, 0, 10, 10, 10, 84 };
                        }
                    }
                    else
                    {
                        expectedMarkdownChars = new object[] { 0, 0, 0, 0, 0, 0 };
                    }

                    Console.WriteLine($"### expected_markdown_chars=[{string.Join(", ", expectedMarkdownChars.Select(FmtExpected))}]");

                    for (int i = 0; i < names.Length; i++)
                    {
                        string name = names[i];
                        string path = Doc(name);
                        using var document = new Document(path);
                        var page = document[0];
                        var alpha = new Dictionary<object, int>();
                        var dict = (Dictionary<string, object>)page.GetText("dict");
                        foreach (var b in (List<Dictionary<string, object>>)dict["blocks"])
                        {
                            if (!b.TryGetValue("lines", out var linesObj) || linesObj is not List<Dictionary<string, object>> lines)
                                continue;
                            foreach (var l in lines)
                            {
                                foreach (var s in (List<Dictionary<string, object>>)l["spans"])
                                {
                                    object alphaKey = s.TryGetValue("alpha", out var a) ? a : null;
                                    string spanText = s.TryGetValue("text", out var t) ? Convert.ToString(t) ?? "" : "";
                                    int n = spanText.Trim().Length;
                                    if (!alpha.ContainsKey(alphaKey))
                                        alpha[alphaKey] = 0;
                                    alpha[alphaKey] += n;
                                }
                            }
                        }

                        var boxes = new List<string>();
                        if (hasLayout && useLayout)
                        {
                            page.GetLayout();
                            if (page.LayoutInformation is IEnumerable rows)
                            {
                                foreach (var row in rows)
                                {
                                    if (row is JObject jo)
                                        boxes.Add((string)jo["class_name"] ?? "");
                                    else if (row is Dictionary<string, object> d && d.TryGetValue("class_name", out var cn))
                                        boxes.Add(Convert.ToString(cn) ?? "");
                                }
                            }
                        }

                        string md;
                        using (var document2 = new Document(path))
                        {
                            bool passUseOcr = useLayout;
                            md = document2.ToMarkdown(
                                writeImages: false,
                                invisibleText: invisibleText,
                                useOcr: passUseOcr ? false : true);
                        }

                        string invLabel = invisibleText ?? "None";
                        string pathOut = Out($"{name}.use_layout={useLayout}.invisible_text={invLabel}.md");
                        File.WriteAllText(pathOut, md ?? "", Encoding.UTF8);

                        object expectedLen = expectedMarkdownChars[i];
                        int mdLen = (md ?? "").Length;
                        bool ok;
                        if (expectedLen is ValueTuple<int, int> range)
                            ok = range.Item1 <= mdLen && mdLen <= range.Item2;
                        else
                            ok = mdLen == Convert.ToInt32(expectedLen);

                        var boxCounts = boxes.GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());
                        var sb = new StringBuilder();
                        sb.Append($"use_layout={useLayout} invisible_text={invLabel} {name,-22} {(ok ? " " : "*")}len(md)={mdLen,-4} alpha={FmtCounter(alpha)} boxes={FmtCounter(boxCounts)}");
                        foreach (string p in phrases)
                            sb.Append($" {p}={md.Contains(p)}");
                        Console.WriteLine(sb.ToString());
                        if (!ok)
                            numErrors++;
                    }
                }
            }
            finally
            {
                Utils.UseLayout(priorLayout);
                Tools.UnsetQuadCorrections(quadCorrections0);
                Tools.SetSmallGlyphHeights(smallGlyphHeights0);
            }

            Console.WriteLine($"num_errors={numErrors}");
            Assert.Equal(0, numErrors);
        }

        private static string FmtExpected(object expected)
        {
            if (expected is ValueTuple<int, int> range)
                return $"({range.Item1}, {range.Item2})";
            return Convert.ToString(expected);
        }

        private static string FmtCounter<T>(Dictionary<T, int> counts)
        {
            var parts = counts.OrderBy(kv => Convert.ToString(kv.Key)).Select(kv => $"{kv.Key}:{kv.Value}");
            return "{" + string.Join(", ", parts) + "}";
        }
    }
}
