using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace MuPDF.NET.Test
{
    /// <summary>Regression tests for source-aware escaping in Table.ToMarkdown(clean: true).</summary>
    [Collection("MuPDF.NET native")]
    public class TestTableMarkdownClean
    {
        /// <summary>Create a small real PDF table; keep its page alive until export finishes.</summary>
        static IDisposable DetectedTable(string value, out Table table, string fontname = "helv", bool merged = false)
        {
            var doc = new Document();
            var page = doc.NewPage(width: 500, height: 320);
            float[] xs = { 40, 250, 460 };
            float[] ys = merged ? new float[] { 60, 124, 188, 252 } : new float[] { 60, 124, 188 };
            page.DrawRect(new Rect(xs[0], ys[0], xs[^1], ys[1]), color: null, fill: new[] { 0.9f, 0.9f, 0.9f });
            foreach (float y in ys)
                page.DrawLine(new Point(xs[0], y), new Point(xs[^1], y));
            foreach (float x in new[] { xs[0], xs[^1] })
                page.DrawLine(new Point(x, ys[0]), new Point(x, ys[^1]));
            if (merged)
            {
                page.DrawLine(new Point(xs[1], ys[0]), new Point(xs[1], ys[1]));
                page.DrawLine(new Point(xs[1], ys[2]), new Point(xs[1], ys[3]));
            }
            else
                page.DrawLine(new Point(xs[1], ys[0]), new Point(xs[1], ys[^1]));
            var rows = new List<List<string?>>
            {
                new() { value, "H2" },
                new() { value, merged ? null : "KEEP" },
            };
            if (merged)
                rows.Add(new List<string?> { "LEFT", "RIGHT" });
            for (int rowNo = 0; rowNo < rows.Count; rowNo++)
            {
                var row = rows[rowNo];
                for (int colNo = 0; colNo < row.Count; colNo++)
                {
                    string cell = row[colNo];
                    if (cell == null)
                        continue;
                    var lines = cell.Split('\n');
                    for (int lineNo = 0; lineNo < lines.Length; lineNo++)
                    {
                        page.InsertText(
                            new Point(xs[colNo] + 8, ys[rowNo] + 20 + lineNo * 16),
                            lines[lineNo],
                            fontName: rowNo == 1 && colNo == 0 ? fontname : "helv",
                            fontSize: 10);
                    }
                }
            }
            var finder = page.FindTables(
                new TableSettings { VerticalStrategy = "lines", HorizontalStrategy = "lines" },
                useLayout: false);
            Assert.Single(finder.Tables);
            table = finder.Tables[0];
            Assert.Equal(rows, table.Extract());
            Assert.False(table.Header.External);
            return doc;
        }

        [Theory]
        [InlineData("First line\nSecond line", "First line<br>Second line")]
        [InlineData("A-B / -12.5", "A-B / -12.5")]
        [InlineData("A--B---C", "A--B---C")]
        [InlineData("A<br>B", "A&lt;br&gt;B")]
        [InlineData("A&#45;B", "A&amp;#45;B")]
        [InlineData("A&amp;B", "A&amp;amp;B")]
        [InlineData("A&lt;br&gt;B", "A&amp;lt;br&amp;gt;B")]
        [InlineData("\"yes\" < >", "&quot;yes&quot; &lt; &gt;")]
        [InlineData("<b>A-B</b>\nA&B", "&lt;b&gt;A-B&lt;/b&gt;<br>A&amp;B")]
        public void test_markdown_clean_escapes_source_not_generated_line_breaks(string value, string expected)
        {
            /// Headers and body cells distinguish literal markup from actual newlines.
            using var _ = DetectedTable(value, out var table);
            var beforeText = table.Extract();
            var beforeNames = table.Header.Names.ToList();
            Assert.Equal(
                $"|{expected}|H2|\n|---|---|\n|{expected}|KEEP|\n\n",
                table.ToMarkdown(clean: true));
            Assert.Equal(beforeText, table.Extract());
            Assert.Equal(beforeNames, table.Header.Names);
        }

        [Theory]
        [InlineData(false, "hebo", "**", "**")]
        [InlineData(true, "hebo", "**", "**")]
        [InlineData(false, "heit", "_", "_")]
        [InlineData(true, "heit", "_", "_")]
        [InlineData(false, "cour", "`", "`")]
        [InlineData(true, "cour", "`", "`")]
        [InlineData(false, "hebi", "**_", "_**")]
        [InlineData(true, "hebi", "**_", "_**")]
        [InlineData(false, "cobo", "**`", "`**")]
        [InlineData(true, "cobo", "**`", "`**")]
        public void test_markdown_clean_keeps_generated_font_styles(bool clean, string fontname, string prefix, string suffix)
        {
            /// Moving escaping must retain generated formatting around each line.
            using var _ = DetectedTable("A-B\nC-D", out var table, fontname: fontname);
            string body = $"{prefix}A-B{suffix}<br>{prefix}C-D{suffix}";
            Assert.Equal(
                $"|A-B<br>C-D|H2|\n|---|---|\n|{body}|KEEP|\n\n",
                table.ToMarkdown(clean: clean));
        }

        [Theory]
        [InlineData("A-B\nC-D")]
        [InlineData("A<br>B")]
        [InlineData("A&#45;B")]
        [InlineData("A&B")]
        public void test_markdown_default_behavior_is_unchanged(string value)
        {
            /// The opt-in fix must not change default or explicitly unclean output.
            using var _ = DetectedTable(value, out var table);
            string cell = value.Replace("\n", "<br>");
            string expected = $"|{cell}|H2|\n|---|---|\n|{cell}|KEEP|\n\n";
            Assert.Equal(expected, table.ToMarkdown());
            Assert.Equal(expected, table.ToMarkdown(clean: false));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void test_markdown_clean_preserves_missing_cell_fill(bool fillEmpty)
        {
            /// An actual merged cell remains subject to the existing fill_empty rule.
            using var _ = DetectedTable("A-B\nC-D", out var table, merged: true);
            const string cell = "A-B<br>C-D";
            string filled = fillEmpty ? cell : "";
            Assert.Equal(
                $"|{cell}|H2|\n|---|---|\n|{cell}|{filled}|\n|LEFT|RIGHT|\n\n",
                table.ToMarkdown(clean: true, fillEmpty: fillEmpty));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void test_markdown_clean_external_header_export(bool external)
        {
            /// Exercise the export contract without changing header detection heuristics.
            using var _ = DetectedTable("BODY", out var table);
            // Export a supplied header; detection itself is tested by the fixture above.
            table.Header = new TableHeader(
                table.Bbox, table.Rows[0].Cells.ToList(), new List<string?> { "A-B\n<br>", "H2" }, external);
            string expected = "|A-B<br>&lt;br&gt;|H2|\n|---|---|\n";
            if (external)
                expected += "|BODY|H2|\n";
            expected += "|BODY|KEEP|\n\n";
            Assert.Equal(expected, table.ToMarkdown(clean: true));
            Assert.Equal(new List<string?> { "A-B\n<br>", "H2" }, table.Header.Names);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void test_markdown_clean_preserves_generated_empty_header_names(string? name)
        {
            using var _ = DetectedTable("BODY", out var table);
            table.Header = new TableHeader(
                table.Bbox, table.Rows[0].Cells.ToList(), new List<string?> { name, "H2" }, false);
            Assert.Equal("|Col1|H2|\n|---|---|\n|BODY|KEEP|\n\n", table.ToMarkdown(clean: true));
            Assert.Equal(new List<string?> { name, "H2" }, table.Header.Names);
        }
    }
}
