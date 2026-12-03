using System.Collections.Generic;

namespace MuPDF.NET
{
    /// <summary>
    /// One approximate text match from <see cref="Page.SearchForFuzzy"/>.
    /// </summary>
    public class FuzzySearchHit
    {
        /// <summary>Matched original text (case, punctuation, extracted line breaks kept).</summary>
        public string Text { get; set; }

        /// <summary>Edit count after normalization (not a confidence score).</summary>
        public int Distance { get; set; }

        /// <summary>Hit quads in unrotated page coordinates, one per matched span fragment.</summary>
        public List<Quad> Quads { get; set; }
    }
}
