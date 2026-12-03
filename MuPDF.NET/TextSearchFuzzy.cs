using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace MuPDF.NET
{
    /// <summary>
    /// Approximate substring search (PyMuPDF <c>_textsearch.search_for_fuzzy</c>).
    /// </summary>
    internal static class TextSearchFuzzy
    {
        static readonly Regex TokenRegex = new Regex(@"\s+|\S+", RegexOptions.CultureInvariant);

        static readonly Dictionary<int, string> FullCaseFold = new Dictionary<int, string>
        {
            [0x00DF] = "ss",
            [0x0130] = "i\u0307",
            [0x0149] = "\u02BCn",
            [0x01F0] = "j\u030C",
            [0x0390] = "\u03B9\u0308\u0301",
            [0x03B0] = "\u03C5\u0308\u0301",
            [0x0587] = "\u0565\u0582",
            [0x1E96] = "h\u0331",
            [0x1E97] = "t\u0308",
            [0x1E98] = "w\u030A",
            [0x1E99] = "y\u030A",
            [0x1E9A] = "a\u02BE",
            [0x1E9E] = "ss",
            [0x1F50] = "\u03C5\u0313",
            [0x1F52] = "\u03C5\u0313\u0300",
            [0x1F54] = "\u03C5\u0313\u0301",
            [0x1F56] = "\u03C5\u0313\u0342",
            [0x1F80] = "\u1F00\u03B9",
            [0x1F81] = "\u1F01\u03B9",
            [0x1F82] = "\u1F02\u03B9",
            [0x1F83] = "\u1F03\u03B9",
            [0x1F84] = "\u1F04\u03B9",
            [0x1F85] = "\u1F05\u03B9",
            [0x1F86] = "\u1F06\u03B9",
            [0x1F87] = "\u1F07\u03B9",
            [0x1F88] = "\u1F00\u03B9",
            [0x1F89] = "\u1F01\u03B9",
            [0x1F8A] = "\u1F02\u03B9",
            [0x1F8B] = "\u1F03\u03B9",
            [0x1F8C] = "\u1F04\u03B9",
            [0x1F8D] = "\u1F05\u03B9",
            [0x1F8E] = "\u1F06\u03B9",
            [0x1F8F] = "\u1F07\u03B9",
            [0x1F90] = "\u1F20\u03B9",
            [0x1F91] = "\u1F21\u03B9",
            [0x1F92] = "\u1F22\u03B9",
            [0x1F93] = "\u1F23\u03B9",
            [0x1F94] = "\u1F24\u03B9",
            [0x1F95] = "\u1F25\u03B9",
            [0x1F96] = "\u1F26\u03B9",
            [0x1F97] = "\u1F27\u03B9",
            [0x1F98] = "\u1F20\u03B9",
            [0x1F99] = "\u1F21\u03B9",
            [0x1F9A] = "\u1F22\u03B9",
            [0x1F9B] = "\u1F23\u03B9",
            [0x1F9C] = "\u1F24\u03B9",
            [0x1F9D] = "\u1F25\u03B9",
            [0x1F9E] = "\u1F26\u03B9",
            [0x1F9F] = "\u1F27\u03B9",
            [0x1FA0] = "\u1F60\u03B9",
            [0x1FA1] = "\u1F61\u03B9",
            [0x1FA2] = "\u1F62\u03B9",
            [0x1FA3] = "\u1F63\u03B9",
            [0x1FA4] = "\u1F64\u03B9",
            [0x1FA5] = "\u1F65\u03B9",
            [0x1FA6] = "\u1F66\u03B9",
            [0x1FA7] = "\u1F67\u03B9",
            [0x1FA8] = "\u1F60\u03B9",
            [0x1FA9] = "\u1F61\u03B9",
            [0x1FAA] = "\u1F62\u03B9",
            [0x1FAB] = "\u1F63\u03B9",
            [0x1FAC] = "\u1F64\u03B9",
            [0x1FAD] = "\u1F65\u03B9",
            [0x1FAE] = "\u1F66\u03B9",
            [0x1FAF] = "\u1F67\u03B9",
            [0x1FB2] = "\u1F70\u03B9",
            [0x1FB3] = "\u03B1\u03B9",
            [0x1FB4] = "\u03AC\u03B9",
            [0x1FB6] = "\u03B1\u0342",
            [0x1FB7] = "\u03B1\u0342\u03B9",
            [0x1FBC] = "\u03B1\u03B9",
            [0x1FC2] = "\u1F74\u03B9",
            [0x1FC3] = "\u03B7\u03B9",
            [0x1FC4] = "\u03AE\u03B9",
            [0x1FC6] = "\u03B7\u0342",
            [0x1FC7] = "\u03B7\u0342\u03B9",
            [0x1FCC] = "\u03B7\u03B9",
            [0x1FD2] = "\u03B9\u0308\u0300",
            [0x1FD3] = "\u03B9\u0308\u0301",
            [0x1FD6] = "\u03B9\u0342",
            [0x1FD7] = "\u03B9\u0308\u0342",
            [0x1FE2] = "\u03C5\u0308\u0300",
            [0x1FE3] = "\u03C5\u0308\u0301",
            [0x1FE4] = "\u03C1\u0313",
            [0x1FE6] = "\u03C5\u0342",
            [0x1FE7] = "\u03C5\u0308\u0342",
            [0x1FF2] = "\u1F7C\u03B9",
            [0x1FF3] = "\u03C9\u03B9",
            [0x1FF4] = "\u03CE\u03B9",
            [0x1FF6] = "\u03C9\u0342",
            [0x1FF7] = "\u03C9\u0342\u03B9",
            [0x1FFC] = "\u03C9\u03B9",
            [0xFB00] = "ff",
            [0xFB01] = "fi",
            [0xFB02] = "fl",
            [0xFB03] = "ffi",
            [0xFB04] = "ffl",
            [0xFB05] = "st",
            [0xFB06] = "st",
        };

        internal static string CaseFold(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text ?? "";
            var sb = new StringBuilder(text.Length);
            for (int i = 0; i < text.Length; i++)
            {
                int cp = char.ConvertToUtf32(text, i);
                if (char.IsHighSurrogate(text[i]))
                    i++;
                if (FullCaseFold.TryGetValue(cp, out string mapped))
                    sb.Append(mapped);
                else if (cp <= 0xFFFF)
                    sb.Append(char.ToLowerInvariant((char)cp));
                else
                    sb.Append(char.ConvertFromUtf32(cp).ToLowerInvariant());
            }
            return sb.ToString();
        }

        internal static (string text, List<(int start, int end)> offsets) Normalize(string text)
        {
            var parts = new List<string>();
            var offsets = new List<(int start, int end)>();
            foreach (Match match in TokenRegex.Matches(text ?? ""))
            {
                int start = match.Index;
                int end = match.Index + match.Length;
                string token = match.Value;
                if (token.All(char.IsWhiteSpace))
                {
                    if (token == "\n" && start >= 2 && end < text.Length
                        && text[start - 1] == '-' && char.IsLetter(text[start - 2])
                        && char.IsLetter(text[end]))
                    {
                        string prev = parts[parts.Count - 1];
                        parts[parts.Count - 1] = prev.Substring(0, prev.Length - 1);
                        offsets.RemoveAt(offsets.Count - 1);
                        continue;
                    }
                    parts.Add(" ");
                    offsets.Add((start, end));
                }
                else
                {
                    string folded = CaseFold(token);
                    parts.Add(folded);
                    bool ascii = token.All(c => c <= 0x7F);
                    if (ascii)
                    {
                        for (int i = start; i < end; i++)
                            offsets.Add((i, i + 1));
                    }
                    else
                    {
                        int i = start;
                        while (i < end)
                        {
                            int cp = char.ConvertToUtf32(token, i - start);
                            int width = cp > 0xFFFF ? 2 : 1;
                            string foldedChar = CaseFold(token.Substring(i - start, width));
                            for (int k = 0; k < foldedChar.Length; k++)
                                offsets.Add((i, i + width));
                            i += width;
                        }
                    }
                }
            }
            return (string.Concat(parts), offsets);
        }

        static List<(int start, int end)> Windows(string text, string needle, int maxEdits)
        {
            int size = needle.Length;
            var windows = new List<(int start, int end)>();
            for (int part = 0; part < maxEdits + 1; part++)
            {
                int offset = part * size / (maxEdits + 1);
                string piece = needle.Substring(offset, (part + 1) * size / (maxEdits + 1) - offset);
                int pos = text.IndexOf(piece, StringComparison.Ordinal);
                while (pos >= 0)
                {
                    windows.Add((Math.Max(0, pos - offset - maxEdits),
                        Math.Min(text.Length, pos - offset + size + maxEdits)));
                    if (windows.Count * size >= text.Length)
                        return new List<(int, int)> { (0, text.Length) };
                    pos = text.IndexOf(piece, pos + 1, StringComparison.Ordinal);
                }
            }
            windows.Sort((a, b) => a.start != b.start ? a.start.CompareTo(b.start) : a.end.CompareTo(b.end));
            var merged = new List<(int start, int end)>();
            foreach (var (start, end) in windows)
            {
                if (merged.Count > 0 && start <= merged[merged.Count - 1].end)
                    merged[merged.Count - 1] = (merged[merged.Count - 1].start, Math.Max(merged[merged.Count - 1].end, end));
                else
                    merged.Add((start, end));
            }
            return merged;
        }

        internal static IEnumerable<(int distance, int start, int end)> Candidates(
            string text, string needle, int maxEdits, bool[] boundaries = null)
        {
            int size = needle.Length;
            if (maxEdits == 0)
            {
                int start = text.IndexOf(needle, StringComparison.Ordinal);
                while (start >= 0)
                {
                    int end = start + size;
                    if (boundaries == null || (boundaries[start] && boundaries[end]))
                        yield return (0, start, end);
                    start = text.IndexOf(needle, start + 1, StringComparison.Ordinal);
                }
                yield break;
            }

            foreach (var (first, last) in Windows(text, needle, maxEdits))
            {
                bool[] bounds = null;
                if (boundaries != null)
                {
                    bounds = new bool[last - first + 1];
                    Array.Copy(boundaries, first, bounds, 0, last - first + 1);
                }
                foreach (var (cost, start, end) in Levenshtein(text.Substring(first, last - first), needle, maxEdits, bounds))
                    yield return (cost, first + start, first + end);
            }
        }

        internal static IEnumerable<(int cost, int start, int end)> Levenshtein(
            string text, string needle, int maxEdits, bool[] boundaries)
        {
            int size = needle.Length;
            var previous = Enumerable.Range(0, size + 1).ToArray();
            var active = Enumerable.Range(0, maxEdits + 1).ToList();
            if (boundaries != null && !boundaries[0])
            {
                previous = Enumerable.Repeat(maxEdits + 1, size + 1).ToArray();
                active = new List<int>();
            }
            var starts = new int[size + 1];
            bool dense = false;
            for (int end = 1; end <= text.Length; end++)
            {
                char ch = text[end - 1];
                bool boundary = boundaries == null || boundaries[end];
                var current = Enumerable.Repeat(maxEdits + 1, size + 1).ToArray();
                var currentStarts = Enumerable.Repeat(end, size + 1).ToArray();
                current[0] = boundary ? 0 : maxEdits + 1;
                IEnumerable<(int i, char wanted)> columns;
                if (dense || active.Count > size / 3)
                {
                    dense = true;
                    columns = needle.Select((wanted, idx) => (idx + 1, wanted));
                }
                else
                {
                    var colSet = new SortedSet<int>(active);
                    foreach (int i in active)
                        if (i < size)
                            colSet.Add(i + 1);
                    if (boundary)
                        for (int i = 1; i <= maxEdits; i++)
                            colSet.Add(i);
                    columns = colSet.Where(i => i > 0).Select(i => (i, needle[i - 1]));
                }
                var nextActive = boundary ? new List<int> { 0 } : new List<int>();
                foreach (var (i, wanted) in columns)
                {
                    int cost = previous[i - 1] + (ch != wanted ? 1 : 0);
                    int start = starts[i - 1];
                    int insertion = previous[i] + 1;
                    if (insertion < cost || (insertion == cost && starts[i] < start))
                    {
                        cost = insertion;
                        start = starts[i];
                    }
                    int deletion = current[i - 1] + 1;
                    if (deletion < cost || (deletion == cost && currentStarts[i - 1] < start))
                    {
                        cost = deletion;
                        start = currentStarts[i - 1];
                    }
                    current[i] = cost;
                    currentStarts[i] = start;
                    if (!dense && cost <= maxEdits)
                        nextActive.Add(i);
                }
                if (boundary && current[size] <= maxEdits && currentStarts[size] < end)
                    yield return (current[size], currentStarts[size], end);
                previous = current;
                starts = currentStarts;
                active = nextActive;
            }
        }

        static (string text, List<(int start, int end, float[] dir, Dictionary<string, object> span)> spans) PageText(
            Dictionary<string, object> raw)
        {
            var text = new StringBuilder();
            var spans = new List<(int start, int end, float[] dir, Dictionary<string, object> span)>();
            int offset = 0;
            if (raw == null || raw["blocks"] is not List<Dictionary<string, object>> blocks)
                return ("", spans);
            foreach (var block in blocks)
            {
                if (!block.TryGetValue("type", out var typeObj) || Convert.ToInt32(typeObj, CultureInfo.InvariantCulture) != 0)
                    continue;
                if (text.Length > 0)
                {
                    text.Append('\n');
                    offset += 1;
                }
                if (block["lines"] is not List<Dictionary<string, object>> lines)
                    continue;
                foreach (var line in lines)
                {
                    float[] dir = (line.TryGetValue("dir", out var dirObj) ? dirObj as float[] : null) ?? new float[] { 1, 0 };
                    if (line["spans"] is not List<Dictionary<string, object>> lineSpans)
                    {
                        text.Append('\n');
                        offset += 1;
                        continue;
                    }
                    foreach (var span in lineSpans)
                    {
                        if (span["chars"] is not List<Dictionary<string, object>> chars)
                            continue;
                        var value = new StringBuilder();
                        foreach (var ch in chars)
                            value.Append(ch.TryGetValue("c", out var c) ? c?.ToString() ?? "" : "");
                        string s = value.ToString();
                        text.Append(s);
                        spans.Add((offset, offset + s.Length, dir, span));
                        offset += s.Length;
                    }
                    text.Append('\n');
                    offset += 1;
                }
            }
            return (text.ToString(), spans);
        }

        internal static List<FuzzySearchHit> Search(
            Page page, string needle, int maxEdits, Rect clip = null, TextPage textpage = null)
        {
            page.RequireParent();
            if (needle == null)
                throw new ArgumentException("needle must be a string");
            if (maxEdits < 0)
                throw new ValueErrorException("max_edits must be non-negative");
            needle = Normalize(needle).text.Trim();
            if (needle.Length == 0)
                return new List<FuzzySearchHit>();
            if (maxEdits >= needle.Length)
                throw new ValueErrorException("max_edits must be less than the normalized needle length");

            bool ownPage = textpage == null;
            if (textpage == null)
            {
                int flags = mupdf.mupdf.FZ_STEXT_PRESERVE_WHITESPACE
                    | mupdf.mupdf.FZ_STEXT_PRESERVE_LIGATURES
                    | mupdf.mupdf.FZ_STEXT_MEDIABOX_CLIP;
                textpage = page.GetTextPage(flags, clip);
            }
            else if (textpage.Parent != page)
                throw new ValueErrorException("not a textpage of this page");

            try
            {
                int rawMode = Tools.UnsetQuadCorrections() ? 2 : 1;
                var raw = textpage._textpage_dict(rawMode);
                var (original, spans) = PageText(raw);
                var (text, offsets) = Normalize(original);
                var boundaries = new bool[text.Length + 1];
                boundaries[0] = true;
                boundaries[text.Length] = true;
                for (int i = 0; i < offsets.Count - 1; i++)
                    boundaries[i + 1] = offsets[i].start != offsets[i + 1].start;

                var candidates = Candidates(text, needle, maxEdits, boundaries)
                    .OrderBy(hit => hit.distance)
                    .ThenBy(hit => Math.Abs(hit.end - hit.start - needle.Length))
                    .ThenBy(hit => hit.start)
                    .ThenBy(hit => hit.end)
                    .ToList();

                var occupied = new byte[original.Length];
                var selected = new List<(int first, int last, int distance)>();
                foreach (var (distance, start, end) in candidates)
                {
                    if (end <= start || start >= offsets.Count || end - 1 >= offsets.Count)
                        continue;
                    int first = offsets[start].start;
                    int last = offsets[end - 1].end;
                    bool overlap = false;
                    for (int i = first; i < last && i < occupied.Length; i++)
                    {
                        if (occupied[i] != 0)
                        {
                            overlap = true;
                            break;
                        }
                    }
                    if (overlap)
                        continue;
                    for (int i = first; i < last && i < occupied.Length; i++)
                        occupied[i] = 1;
                    selected.Add((first, last, distance));
                }

                selected.Sort((a, b) => a.first != b.first ? a.first.CompareTo(b.first) : a.last.CompareTo(b.last));
                var results = new List<FuzzySearchHit>();
                foreach (var (first, last, distance) in selected)
                {
                    var quads = new List<Quad>();
                    int index = 0;
                    while (index < spans.Count && spans[index].end <= first)
                        index++;
                    while (index < spans.Count)
                    {
                        var (start, end, direction, span) = spans[index];
                        if (start >= last)
                            break;
                        if (span["chars"] is List<Dictionary<string, object>> chars)
                        {
                            int from = Math.Max(0, first - start);
                            int to = Math.Min(chars.Count, last - start);
                            if (to > from)
                            {
                                var slice = chars.GetRange(from, to - from);
                                if (slice[0].TryGetValue("quad", out var q0Obj) && q0Obj is Quad left
                                    && slice[slice.Count - 1].TryGetValue("quad", out var q1Obj) && q1Obj is Quad right)
                                {
                                    quads.Add(new Quad(left.UL, right.UR, left.LL, right.LR));
                                }
                                else
                                {
                                    var lineDir = (direction != null && direction.Length >= 2)
                                        ? (direction[0], direction[1])
                                        : (1f, 0f);
                                    quads.Add(Utils.RecoverSpanQuad(lineDir, span, slice));
                                }
                            }
                        }
                        index++;
                    }
                    results.Add(new FuzzySearchHit
                    {
                        Text = original.Substring(first, Math.Max(0, last - first)),
                        Distance = distance,
                        Quads = quads,
                    });
                }
                return results;
            }
            finally
            {
                if (ownPage)
                    textpage.Dispose();
            }
        }
    }
}
