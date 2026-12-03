using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace MuPDF.NET.Test
{
    /// <summary>
    /// Table.Extract() keeps "0.74" on one line whatever the quad-corrections toggle says.
    ///
    /// Issue #5198: with quad corrections off, which is the state after importing
    /// pymupdf4llm and always the state on the layout path, every character keeps its
    /// exact glyph box. The "." of "0.74" then starts about 7 pt below the digits and
    /// extract_text() grouped it onto a line of its own, so the cell read "0 74\\n.".
    /// Spaces between words were lost the same way when the space character landed in
    /// another line cluster. Cell text is now grouped by the top of the text line
    /// derived from each char's baseline and font metrics, which is the same for every
    /// char on a line in both toggle states.
    /// </summary>
    [Collection("MuPDF.NET native")]
    public class Test5198
    {
        static readonly string[][] Grid =
        {
            new[] { "P for interaction", "Cooking fuel type" },
            new[] { "0.74", "12.5 mg" },
        };

        static void BorderedGrid(Page page, (float x0, float y0, float x1, float y1) bbox, string[][] texts, float fontsize = 11)
        {
            var (x0, y0, x1, y1) = bbox;
            int rows = texts.Length, cols = texts[0].Length;
            float rh = (y1 - y0) / rows, cw = (x1 - x0) / cols;
            for (int r = 0; r <= rows; r++)
                page.DrawLine(new Point(x0, y0 + r * rh), new Point(x1, y0 + r * rh));
            for (int c = 0; c <= cols; c++)
                page.DrawLine(new Point(x0 + c * cw, y0), new Point(x0 + c * cw, y1));
            for (int r = 0; r < texts.Length; r++)
                for (int c = 0; c < texts[r].Length; c++)
                    page.InsertText(
                        new Point(x0 + c * cw + 8, y0 + (r + 1) * rh - 12), texts[r][c], fontSize: fontsize);
        }

        static List<List<string>> Rotated(string[][] expected, int rotation)
        {
            var cur = expected.Select(row => row.ToList()).ToList();
            for (int n = 0; n < rotation / 90; n++)
            {
                int rows = cur.Count, cols = cur[0].Count;
                var next = new List<List<string>>();
                for (int c = 0; c < cols; c++)
                {
                    var row = new List<string>();
                    for (int r = rows - 1; r >= 0; r--)
                        row.Add(cur[r][c]);
                    next.Add(row);
                }
                cur = next;
            }
            return cur;
        }

        sealed class QuadCorrectionsOff : IDisposable
        {
            /// <summary>Set the toggle as an import of pymupdf4llm does, restore afterwards.</summary>
            readonly bool _old;

            public QuadCorrectionsOff(bool off)
            {
                _old = Tools.UnsetQuadCorrections();
                Tools.UnsetQuadCorrections(off);
            }

            public void Dispose() => Tools.UnsetQuadCorrections(_old);
        }

        // --------------------------------------------------------------------------
        // Unit tests on the word extractor with hand-made char dicts (no PDF, no toggle)
        // --------------------------------------------------------------------------
        static Dictionary<string, object> Char(string text, float x0, float top, float bottom, float? lineTop = null, float width = 6)
        {
            var d = new Dictionary<string, object>
            {
                ["text"] = text,
                ["x0"] = x0,
                ["x1"] = x0 + width,
                ["top"] = top,
                ["bottom"] = bottom,
                ["doctop"] = top,
                ["upright"] = true,
                ["matrix"] = new float[] { 1, 0, 0, 1, x0, bottom },
            };
            if (lineTop != null)
                d["line_top"] = lineTop.Value;
            return d;
        }

        /// <summary>
        /// Glyph-tight boxes: the "." starts 6.5 pt below the digits. Grouped by
        /// the shared line top it stays in the number; grouped by the glyph top (the
        /// fallback for chars without line_top) it does not.
        /// </summary>
        [Fact]
        public void test_line_top_groups_a_low_glyph_with_its_line()
        {
            var tops = new Dictionary<char, float> { ['0'] = 100, ['.'] = 106.5f, ['7'] = 100, ['4'] = 100 };
            string number = "0.74";
            var withLineTop = number.Select((t, i) => Char(t.ToString(), 10 + 6 * i, tops[t], 108, lineTop: 100)).ToList();
            Assert.Equal("0.74", TableHelpers.ExtractText(withLineTop));
            var legacy = number.Select((t, i) => Char(t.ToString(), 10 + 6 * i, tops[t], 108)).ToList();
            Assert.Equal("0 74\n.", TableHelpers.ExtractText(legacy));
        }

        /// <summary>
        /// With corrections on every char's line_top equals its box top, and a
        /// word's line top must then equal its bbox top (the smallest char top) so
        /// that line clustering of words is unchanged: a word mixing a tall first
        /// char with lower ones still shares the line of a word at the tall top.
        /// </summary>
        [Fact]
        public void test_word_line_top_is_its_smallest_char_line_top()
        {
            float[] tops = { 100, 102, 104, 104, 104 };
            string letters = "ABCCC";
            var word = letters.Select((t, i) => Char(t.ToString(), 10 + 6 * i, tops[i], tops[i] + 8, lineTop: tops[i])).ToList();
            var other = new List<Dictionary<string, object>> { Char("X", 60, 100, 108, lineTop: 100) };
            var words = TableHelpers.ExtractWords(word.Concat(other).ToList());
            Assert.Equal(new[] { "ABCCC", "X" }, words.Select(w => (string)w["text"]));
            Assert.Equal(100f, Convert.ToSingle(words[0]["line_top"]));
            Assert.Equal(100f, Convert.ToSingle(words[0]["top"]));
            Assert.Equal("ABCCC X", TableHelpers.ExtractText(word.Concat(other).ToList()));
        }

        // --------------------------------------------------------------------------
        // Integration tests through find_tables()
        // --------------------------------------------------------------------------
        [Theory]
        [InlineData(false, 0)]
        [InlineData(false, 90)]
        [InlineData(false, 180)]
        [InlineData(false, 270)]
        [InlineData(true, 0)]
        [InlineData(true, 90)]
        [InlineData(true, 180)]
        [InlineData(true, 270)]
        public void test_decimal_point_line_based(bool quadOff, int rotation)
        {
            using var _ = new QuadCorrectionsOff(quadOff);
            using var doc = new Document();
            var page = doc.NewPage();
            BorderedGrid(page, (72, 72, 472, 152), Grid);
            page.SetRotation(rotation);
            var tables = page.FindTables(useLayout: false).Tables;
            Assert.Single(tables);
            Assert.Equal(Rotated(Grid, rotation), tables[0].Extract());
            // find_tables() leaves the toggle as it found it
            Assert.Equal(quadOff, Tools.UnsetQuadCorrections());
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void test_decimal_point_layout_path(bool quadOff)
        {
            if (!Utils.LayoutAvailable)
                return;  // pymupdf-layout not installed
            using var _ = new QuadCorrectionsOff(quadOff);
            using var doc = new Document();
            var page = doc.NewPage();
            BorderedGrid(page, (72, 72, 472, 152), Grid);
            var tables = page.FindTables().Tables;
            Assert.Single(tables);
            // The layout path may add an empty column (a separate issue); each
            // row's non-empty cells must still read as written.
            var rows = tables[0].Extract()
                .Select(row => row.Where(c => !string.IsNullOrEmpty(c)).ToList())
                .ToList();
            Assert.Equal(Grid.Select(r => r.ToList()).ToList(), rows);
        }

        /// <summary>
        /// A raised, smaller footnote marker belongs to the line it annotates.
        ///
        /// Grouping by the baseline alone would put "a" (raised 3.5 pt) on a line of
        /// its own; the font-metric line top keeps it with "Total", as the corrected
        /// boxes did.
        /// </summary>
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void test_superscript_stays_on_its_line(bool quadOff)
        {
            using var _ = new QuadCorrectionsOff(quadOff);
            using var doc = new Document();
            var page = doc.NewPage();
            float x0 = 72, y0 = 380, x1 = 372, y1 = 420, xm = 222;
            foreach (var (p1, p2) in new (Point, Point)[]
            {
                (new Point(x0, y0), new Point(x1, y0)),
                (new Point(x0, y1), new Point(x1, y1)),
                (new Point(x0, y0), new Point(x0, y1)),
                (new Point(xm, y0), new Point(xm, y1)),
                (new Point(x1, y0), new Point(x1, y1)),
            })
                page.DrawLine(p1, p2);
            page.InsertText(new Point(80, 405), "Total", fontSize: 11);
            page.InsertText(new Point(80 + Utils.GetTextLength("Total", fontSize: 11) + 1, 401.5f), "a", fontSize: 7);
            page.InsertText(new Point(230, 405), "12.5", fontSize: 11);
            page.InsertText(new Point(230 + Utils.GetTextLength("12.5", fontSize: 11) + 1, 401.5f), "*", fontSize: 7);
            var tables = page.FindTables(useLayout: false).Tables;
            Assert.Single(tables);
            Assert.Equal(new List<List<string>> { new() { "Totala", "12.5*" } }, tables[0].Extract());
        }

        /// <summary>
        /// Small text: word gaps are under the 3 pt x tolerance, so the space
        /// characters themselves must stay on the line to separate the words.
        /// </summary>
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void test_spaces_between_words(bool quadOff)
        {
            var texts = new[] { new[] { "Class A/B Overcollateralization", "Event of Default" } };
            using var _ = new QuadCorrectionsOff(quadOff);
            using var doc = new Document();
            var page = doc.NewPage();
            BorderedGrid(page, (72, 72, 472, 100), texts, fontsize: 8);
            var tables = page.FindTables(useLayout: false).Tables;
            Assert.Single(tables);
            Assert.Equal(texts.Select(r => r.ToList()).ToList(), tables[0].Extract());
        }
    }
}
