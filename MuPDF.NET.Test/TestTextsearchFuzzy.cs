using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xunit;

namespace MuPDF.NET.Test
{
    /// <summary>Edit-distance search and the original text/geometry returned to callers.</summary>
    [Collection("MuPDF.NET native")]
    public class TestTextsearchFuzzy
    {
        private const string TestClassName = nameof(TestTextsearchFuzzy);

        private static string Doc(string fileName) => _Path.ForTestClass(fileName, TestClassName);

        private static string Out(string fileName) => _Path.ForOutput(fileName, TestClassName);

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

        static int Distance(string left, string right)
        {
            // Deliberately use a full matrix, independently of the substring matcher.
            var matrix = new int[left.Length + 1, right.Length + 1];
            for (int i = 0; i <= left.Length; i++)
                matrix[i, 0] = i;
            for (int j = 0; j <= right.Length; j++)
                matrix[0, j] = j;
            for (int i = 1; i <= left.Length; i++)
            {
                for (int j = 1; j <= right.Length; j++)
                {
                    int cost = left[i - 1] != right[j - 1] ? 1 : 0;
                    matrix[i, j] = Math.Min(
                        Math.Min(matrix[i - 1, j] + 1, matrix[i, j - 1] + 1),
                        matrix[i - 1, j - 1] + cost);
                }
            }
            return matrix[left.Length, right.Length];
        }

        static IEnumerable<string> Product(string alphabet, int n)
        {
            if (n == 0)
            {
                yield return "";
                yield break;
            }
            foreach (string prefix in Product(alphabet, n - 1))
                foreach (char c in alphabet)
                    yield return prefix + c;
        }

        static void AssertQuadsClose(Quad a, Quad b, float tol)
        {
            for (int i = 0; i < 4; i++)
            {
                Assert.True(Math.Abs(a[i].X - b[i].X) < tol);
                Assert.True(Math.Abs(a[i].Y - b[i].Y) < tol);
            }
        }

        [Fact]
        public void test_candidates_against_exhaustive_substrings()
        {
            var strings = new List<string>();
            for (int n = 0; n < 5; n++)
                strings.AddRange(Product("ab", n));
            var rng = new Random(137);
            var cases = new List<(string text, string needle)>();
            for (int i = 0; i < strings.Count; i++)
                for (int j = 1; j < Math.Min(15, strings.Count); j++)
                    cases.Add((strings[i], strings[j]));
            string AlphabetPick(string alphabet, int k)
            {
                var chars = new char[k];
                for (int i = 0; i < k; i++)
                    chars[i] = alphabet[rng.Next(alphabet.Length)];
                return new string(chars);
            }
            for (int n = 0; n < 100; n++)
                cases.Add((AlphabetPick("ab cß가", 16), AlphabetPick("ab cß가", 6)));
            for (int n = 0; n < 10; n++)
            {
                string needle = AlphabetPick("abcdefghijklmnopqrstuvwxyz", 12);
                cases.Add(("xx" + needle.Substring(0, 5) + "#" + needle.Substring(6) + "yy", needle));
            }
            foreach (var (text, needle) in cases)
            {
                int maxLimit = Math.Min(needle.Length, 3);
                for (int limit = 0; limit < maxLimit; limit++)
                {
                    var expected = new List<(int cost, int start, int end)>();
                    for (int end = 1; end <= text.Length; end++)
                    {
                        int bestCost = int.MaxValue;
                        int bestStart = 0;
                        for (int start = 0; start < end; start++)
                        {
                            int cost = Distance(text.Substring(start, end - start), needle);
                            if (cost < bestCost || (cost == bestCost && start < bestStart))
                            {
                                bestCost = cost;
                                bestStart = start;
                            }
                        }
                        if (bestCost <= limit)
                            expected.Add((bestCost, bestStart, end));
                    }
                    Assert.Equal(expected, TextSearchFuzzy.Candidates(text, needle, limit).ToList());
                }
            }
        }

        [Fact]
        public void test_candidate_windows_preserve_full_scan_results()
        {
            var rng = new Random(148);
            const string alphabet = "abcdefghijklmnopqrstuvwxyz";
            string Pick(int k)
            {
                var chars = new char[k];
                for (int i = 0; i < k; i++)
                    chars[i] = alphabet[rng.Next(alphabet.Length)];
                return new string(chars);
            }
            for (int caseNo = 0; caseNo < 200; caseNo++)
            {
                string needle = Pick(24);
                var changed = needle.ToCharArray().ToList();
                int limit = caseNo % 4 + 1;
                for (int e = 0; e < limit; e++)
                {
                    int index = rng.Next(changed.Count);
                    int edit = rng.Next(3);
                    if (edit == 0)
                        changed.Insert(index, '#');
                    else if (edit == 1)
                        changed.RemoveAt(index);
                    else
                        changed[index] = '#';
                }
                string text = Pick(40) + new string(changed.ToArray());
                text += Pick(40) + needle;
                // Some seed-window edges can fall inside expanded Unicode characters.
                var boundaries = new bool[text.Length + 1];
                boundaries[0] = true;
                for (int i = 1; i < text.Length; i++)
                    boundaries[i] = rng.Next(5) != 0;
                boundaries[text.Length] = true;
                Assert.Equal(
                    TextSearchFuzzy.Levenshtein(text, needle, limit, boundaries).ToList(),
                    TextSearchFuzzy.Candidates(text, needle, limit, boundaries).ToList());
            }
        }

        [Theory]
        [InlineData(" A \t B ", " a b ", "0,1;1,2;2,5;5,6;6,7")]
        [InlineData("a-\nb", "ab", "0,1;3,4")]
        [InlineData("a-\n\nb", "a- b", "0,1;1,2;2,4;4,5")]
        [InlineData("ßﬂ İ", "ssfl i\u0307", "0,1;0,1;1,2;1,2;2,3;3,4;3,4")]
        [InlineData("\u00a0A\u2002", " a ", "0,1;1,2;2,3")]
        public void test_normalized_character_ranges(string text, string normalized, string offsetSpec)
        {
            var expected = offsetSpec.Split(';').Select(p =>
            {
                var parts = p.Split(',');
                return (int.Parse(parts[0]), int.Parse(parts[1]));
            }).ToList();
            var (got, offsets) = TextSearchFuzzy.Normalize(text);
            Assert.Equal(normalized, got);
            Assert.Equal(expected, offsets);
        }

        [Theory]
        [InlineData("target", "tar,get", false)]
        [InlineData("target", "tar,get", true)]
        [InlineData("tar", "tar", false)]
        [InlineData("tar", "tar", true)]
        [InlineData("get", "get", false)]
        [InlineData("get", "get", true)]
        public void test_match_across_span_boundaries(string needle, string fragmentsCsv, bool skipQuadCorrections)
        {
            using var _ = new QuadCorrectionsOff(skipQuadCorrections);
            using var doc = new Document();
            var page = doc.NewPage();
            page.InsertText(new Point(30, 60), "prefix tar", fontSize: 12);
            float x = 30 + Utils.GetTextLength("prefix tar", fontSize: 12);
            page.InsertText(new Point(x, 60), "get suffix", fontName: "hebo", fontSize: 12);
            var hits = page.SearchForFuzzy(needle, maxEdits: 0);
            Assert.Single(hits);
            Assert.Equal(needle, hits[0].Text);
            var fragments = fragmentsCsv.Split(',');
            Assert.Equal(fragments.Length, hits[0].Quads.Count);
            for (int i = 0; i < fragments.Length; i++)
            {
                var expected = page.SearchFor(fragments[i])[0];
                AssertQuadsClose(hits[0].Quads[i], expected, 0.001f);
            }
        }

        [Theory]
        [InlineData("revenue increasd today", "revenue increased today", 1)]  // deletion in query
        [InlineData("revenue increassed today", "revenue increased today", 1)]  // insertion
        [InlineData("revenue increazed today", "revenue increased today", 1)]  // substitution
        [InlineData("revenue incerased today", "revenue increased today", 2)]  // transposition
        [InlineData("the return was -5% today", "the return was 5% today", 1)]
        [InlineData("the rate was 1.2 today", "the rate was 12 today", 1)]
        [InlineData("the fund is not safe", "the fund is now safe", 1)]
        public void test_edits(string needle, string text, int distance)
        {
            using var doc = new Document();
            var page = doc.NewPage();
            page.InsertText(new Point(30, 60), text);
            var hits = page.SearchForFuzzy(needle, maxEdits: distance);
            Assert.Single(hits);
            Assert.Equal(text, hits[0].Text);
            Assert.Equal(distance, hits[0].Distance);
            Assert.Single(hits[0].Quads);
            Assert.Equal(distance, Distance(TextSearchFuzzy.Normalize(text).text, TextSearchFuzzy.Normalize(needle).text));
        }

        [Fact]
        public void test_repeated_and_exact_and_fuzzy()
        {
            using var doc = new Document();
            var page = doc.NewPage();
            page.InsertText(new Point(30, 60), "cot | cat | cot | catcat");
            var hits = page.SearchForFuzzy("cat", maxEdits: 1);
            Assert.Equal(new[] { "cot", "cat", "cot", "cat", "cat" }, hits.Select(h => h.Text));
            Assert.Equal(new[] { 1, 0, 1, 0, 0 }, hits.Select(h => h.Distance));
            Assert.Empty(page.SearchForFuzzy("unrelated", maxEdits: 2));
        }

        [Fact]
        public void test_overlapping_occurrences()
        {
            using var doc = new Document();
            var page = doc.NewPage();
            page.InsertText(new Point(30, 60), "bananana");
            var hits = page.SearchForFuzzy("ana", maxEdits: 0);
            Assert.Equal(new[] { "ana", "ana" }, hits.Select(h => h.Text));
            Assert.True(hits[0].Quads[0].Rect.X1 <= hits[1].Quads[0].Rect.X0);
        }

        [Fact]
        public void test_equal_distance_prefers_closest_length()
        {
            using var doc = new Document();
            var page = doc.NewPage();
            page.InsertText(new Point(30, 60), "revenue increased");
            var hits = page.SearchForFuzzy("revenue increasd", maxEdits: 1);
            // Both the whole word and its prefix have distance one. This is a
            // substring API, so it does not add a word-completion heuristic.
            Assert.Equal(new[] { ("revenue increase", 1) }, hits.Select(h => (h.Text, h.Distance)));
        }

        [Fact]
        public void test_casefold_glyph_boundaries()
        {
            using var doc = new Document();
            var page = doc.NewPage();
            page.InsertText(new Point(30, 60), "ß");
            Assert.Empty(page.SearchForFuzzy("s", maxEdits: 0));
            var hits = page.SearchForFuzzy("sa", maxEdits: 1);
            Assert.Equal(new[] { ("ß", 1) }, hits.Select(h => (h.Text, h.Distance)));
        }

        [Fact]
        public void test_dehyphenated_textpage()
        {
            using var doc = new Document();
            var page = doc.NewPage();
            page.InsertText(new Point(30, 60), "meth-\nod");
            using var tp = page.GetTextPage(Constants.TEXTFLAGS_SEARCH);
            var hits = page.SearchForFuzzy("method", maxEdits: 0, textpage: tp);
            Assert.Single(hits);
            Assert.Equal("meth-\nod", hits[0].Text);
            Assert.Equal(2, hits[0].Quads.Count);
        }

        [Theory]
        [InlineData("Net   revenue\nincreased this year", "net revenue increased", "Net   revenue\nincreased")]
        [InlineData("A meth-\nod works", "method", "meth-\nod")]
        [InlineData("Straße", "STRASSE", "Straße")]
        public void test_normalization(string text, string needle, string expected)
        {
            using var doc = new Document();
            var page = doc.NewPage();
            page.InsertText(new Point(30, 60), text);
            var hits = page.SearchForFuzzy(needle, maxEdits: 0);
            Assert.Single(hits);
            Assert.Equal(expected, hits[0].Text);
            Assert.Equal(0, hits[0].Distance);
            Assert.Equal(expected.Contains('\n') ? 2 : 1, hits[0].Quads.Count);
        }

        [Fact]
        public void test_hyphens_at_block_boundaries()
        {
            using var doc = new Document();
            var page = doc.NewPage();
            page.InsertText(new Point(30, 60), "meth-");
            page.InsertText(new Point(30, 200), "od");
            Assert.Empty(page.SearchForFuzzy("method", maxEdits: 0));
            Assert.Equal("-5% 1.2 10-20 well-being", TextSearchFuzzy.Normalize("-5% 1.2 10-20 well-being").text);
        }

        [Fact]
        public void test_cjk()
        {
            const string haystack = "\uB9E4\uCD9C\uC99D\uAC00\uD588\uC2B5\uB2C8\uB2E4";  // 매출증가했습니다
            const string needle = "\uB9E4\uCD9C\uC99D\uAC00\uD588\uC2B4\uB2C8\uB2E4";  // 매출증가했슴니다
            using var doc = new Document();
            var page = doc.NewPage();
            int rc = page.InsertText(new Point(30, 60), haystack, fontName: "korea");
            Assert.True(rc >= 0, $"InsertText korea failed: {rc}");
            Assert.Contains(haystack, (string)page.GetText());
            var hits = page.SearchForFuzzy(needle, maxEdits: 1);
            Assert.Single(hits);
            Assert.Equal(haystack, hits[0].Text);
            Assert.Equal(1, hits[0].Distance);
        }

        [Fact]
        public void test_ligatures()
        {
            using var doc = new Document(Doc("text-find-ligatures.pdf"));
            var hits = doc[0].SearchForFuzzy("flag", maxEdits: 0);
            Assert.Equal(2, hits.Count);
            Assert.All(hits, h => Assert.Equal("flag", TextSearchFuzzy.Normalize(h.Text).text));
        }

        [Theory]
        [InlineData("")]
        [InlineData(" \n\t")]
        public void test_empty_needle(string needle)
        {
            using var doc = new Document();
            var page = doc.NewPage();
            Assert.Empty(page.SearchForFuzzy(needle, maxEdits: 2));
        }

        [Fact]
        public void test_invalid_budget()
        {
            using var doc = new Document();
            var page = doc.NewPage();
            // Python also raises TypeError for True / 1.0 / "1"; C# maxEdits is int.
            Assert.Throws<ValueErrorException>(() => page.SearchForFuzzy("cat", maxEdits: -1));
            Assert.Throws<ValueErrorException>(() => page.SearchForFuzzy("cat", maxEdits: 3));
        }

        [Fact]
        public void test_empty_page_and_invalid_needle()
        {
            using var doc = new Document();
            var page = doc.NewPage();
            Assert.Empty(page.SearchForFuzzy("cat", maxEdits: 1));
            Assert.Throws<ArgumentException>(() => page.SearchForFuzzy(null, maxEdits: 1));
            // Python raises TypeError for a missing max_edits; C# requires the argument at compile time.
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void test_clip_and_textpage(bool skipQuadCorrections)
        {
            using var _ = new QuadCorrectionsOff(skipQuadCorrections);
            using var doc = new Document();
            var page = doc.NewPage();
            page.InsertText(new Point(30, 60), "prefix target suffix");
            page.InsertText(new Point(30, 160), "prefix target suffix");
            var clip = new Rect(0, 0, 300, 100);
            var direct = page.SearchForFuzzy("target", maxEdits: 1, clip: clip);
            Assert.Single(direct);
            using var tp = page.GetTextPage(0, clip);
            var reused = page.SearchForFuzzy("target", maxEdits: 1, textpage: tp, clip: new Rect(0, 200, 10, 210));
            Assert.Equal(direct[0].Text, reused[0].Text);
            Assert.Equal(direct[0].Distance, reused[0].Distance);
            Assert.Equal("target", page.GetTextbox(direct[0].Quads[0].Rect));
            using var other = new Document();
            var otherPage = other.NewPage();
            using var otherTp = otherPage.GetTextPage();
            Assert.Throws<ValueErrorException>(() =>
                page.SearchForFuzzy("target", maxEdits: 1, textpage: otherTp));
        }

        [Theory]
        [InlineData(0, 0, false)]
        [InlineData(0, 0, true)]
        [InlineData(0, 90, false)]
        [InlineData(0, 90, true)]
        [InlineData(90, 0, false)]
        [InlineData(90, 0, true)]
        [InlineData(90, 90, false)]
        [InlineData(90, 90, true)]
        [InlineData(180, 0, false)]
        [InlineData(180, 0, true)]
        [InlineData(180, 90, false)]
        [InlineData(180, 90, true)]
        [InlineData(270, 0, false)]
        [InlineData(270, 0, true)]
        [InlineData(270, 90, false)]
        [InlineData(270, 90, true)]
        public void test_geometry_and_annotation(int rotation, int textRotation, bool skipQuadCorrections)
        {
            using var _ = new QuadCorrectionsOff(skipQuadCorrections);
            string path = Out($"highlight_{rotation}_{textRotation}_{skipQuadCorrections}.pdf");
            using (var doc = new Document())
            {
                var page = doc.NewPage(width: 500, height: 500);
                page.InsertText(new Point(180, 280), "prefix target suffix", rotate: textRotation);
                page.SetCropBox(new Rect(30, 40, 470, 480));
                page.SetRotation(rotation);
                var exact = page.SearchFor("target");
                var hits = page.SearchForFuzzy("targat", maxEdits: 1);
                Assert.Single(hits);
                Assert.Equal("target", hits[0].Text);
                Assert.Single(hits[0].Quads);
                AssertQuadsClose(hits[0].Quads[0], exact[0], 0.001f);
                page.AddHighlightAnnot(hits[0].Quads);
                doc.Save(path);
            }
            using (var reopened = new Document(path))
            {
                var page = reopened[0];
                Assert.Single(page.Annots().ToList());
                // Render both paths so a malformed quad/annotation cannot go unnoticed.
                Assert.False(page.GetPixmap(annots: true).Samples.SequenceEqual(page.GetPixmap(annots: false).Samples));
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void test_angled_text(bool skipQuadCorrections)
        {
            using var _ = new QuadCorrectionsOff(skipQuadCorrections);
            string path = _Path.ForTestClass("quad-calc-0.pdf", nameof(TestLinequad));
            using var doc = new Document(path);
            var page = doc[0];
            var exact = page.SearchFor("angle 327");
            var hits = page.SearchForFuzzy("angle 327", maxEdits: 0);
            Assert.Equal(1, exact.Count);
            Assert.Single(hits);
            AssertQuadsClose(hits[0].Quads[0], exact[0], 0.01f);
        }
    }
}
