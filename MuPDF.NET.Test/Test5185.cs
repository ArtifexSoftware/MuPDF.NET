using System.Collections.Generic;
using Xunit;
using TextChar = MuPDF.NET.Char;

namespace MuPDF.NET.Test
{
    /// <summary>
    /// Regression test for issue #5185: table cell extraction dropped characters with
    /// an empty bbox, e.g. the second character of an expanded ligature when quad
    /// corrections are unset ("fine" became "fne").
    /// </summary>
    [Collection("MuPDF.NET native")]
    public class Test5185
    {
        /// <summary>Minimal stand-in for a TextPage, providing ExtractRAWDict only.</summary>
        static PageInfo RawFromChars(IReadOnlyList<(string c, float x0, float y0, float x1, float y1, float ox, float oy)> chars)
        {
            var bbox = new Rect(0, 0, 500, 30);
            var spanChars = new List<TextChar>();
            foreach (var ch in chars)
            {
                spanChars.Add(new TextChar
                {
                    C = ch.c[0],
                    Bbox = new Rect(ch.x0, ch.y0, ch.x1, ch.y1).ToFzRect(),
                    Origin = new Point(ch.ox, ch.oy).ToFzPoint(),
                });
            }
            var span = new Span
            {
                Bbox = bbox,
                Flags = 0,
                CharFlags = 0,
                Chars = spanChars,
            };
            var line = new Line
            {
                Bbox = bbox,
                Dir = new Point(1, 0),
                Spans = new List<Span> { span },
            };
            return new PageInfo
            {
                Blocks = new List<Block>
                {
                    new Block
                    {
                        Type = 0,
                        Bbox = bbox,
                        Lines = new List<Line> { line },
                    },
                },
            };
        }

        [Fact]
        public void test_5185()
        {
            var cell = (0f, 0f, 100f, 30f);
            var chars = new (string c, float x0, float y0, float x1, float y1, float ox, float oy)[]
            {
                ("f", 10, 10, 15, 20, 10, 18),
                // zero-width bbox of the expanded "fi" ligature, inside the cell
                ("i", 15, 10, 15, 20, 15, 18),
                ("n", 15, 10, 20, 20, 15, 18),
                ("e", 20, 10, 25, 20, 20, 18),
                // zero-width char outside the cell must still be excluded
                ("x", 150, 10, 150, 20, 150, 18),
            };
            using var doc = new Document();
            var page = doc.NewPage();
            using var tp = page.GetTextPage();
            Assert.Equal("fine", TableHelpers.ExtractCells(tp, cell, rawPageInfo: RawFromChars(chars)));
        }
    }
}
