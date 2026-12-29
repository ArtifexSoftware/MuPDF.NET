.. include:: ../../header.rst

==============================
Approximate text search
==============================

Fall back from exact ``Page.SearchFor`` to approximate ``Page.SearchForFuzzy``.

GitHub: `42-SearchForFuzzy <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/42-SearchForFuzzy>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

``bulletin.pdf`` is the same one-page North Pier bulletin as :doc:`Convert a PDF to Markdown </examples/markdown/index>` (checklist, berth table, spare list). The sample searches for the misspelled ``standing ordres``. Exact search finds nothing. Fuzzy search with ``maxEdits: 2`` returns ``standing orders``. ``Distance`` is ``2`` because transposing adjacent ``r`` and ``e`` in ``ordres`` / ``orders`` is two substitutions (a transposition costs two edits). ``maxEdits`` must be non-negative and **strictly less than** the normalized query length (here 15 characters, so 0 through 14). ``maxEdits: 1`` would miss this hit; ``maxEdits: 0`` is exact after case folding and whitespace collapse. Negative or ``maxEdits >= 15`` throws.

To **search for an exact string**, see :doc:`Extract page text and search for a string </examples/text/index>`.

.. code-block:: cs

    /// <summary>Fall back from exact SearchFor to approximate SearchForFuzzy</summary>
    static void SearchForFuzzy(string inputPath, string outputPath)
    {
        using (var doc = Document.Open(inputPath))
        using (Page page = doc[0])
        {
            // Typo: "ordres" vs "orders". Adjacent r/e transposition is 2 substitutions,
            // so match.Distance is 2. maxEdits: 1 would miss this hit.
            // maxEdits must be >= 0 and strictly less than the normalized needle length
            // (this query is 15 characters after trim, so 0 through 14). 0 is exact
            // after case folding and whitespace collapse. Negative or >= 15 throws.
            const string quote = "standing ordres";

            // SearchFor is exact. SearchForFuzzy allows insertions, deletions, and substitutions.
            var hits = page.SearchFor(quote);
            Console.WriteLine($"exactCount={hits.Count}");
            if (hits.Count > 0)
                page.AddHighlightAnnot(hits);
            else
            {
                foreach (var match in page.SearchForFuzzy(quote, maxEdits: 2))
                {
                    Console.WriteLine($"{match.Text} {match.Distance}");
                    page.AddHighlightAnnot(match.Quads);
                }
            }

            doc.Save(outputPath);
        }
    }

API: :meth:`Document.Open`, :meth:`Page.SearchFor`, :meth:`Page.SearchForFuzzy`, :attr:`FuzzySearchHit.Text`, :attr:`FuzzySearchHit.Distance`, :attr:`FuzzySearchHit.Quads`, :meth:`Page.AddHighlightAnnot`, :meth:`Document.Save`.

Result of exact vs fuzzy search:

.. literalinclude:: search-fuzzy.txt
   :language: text

Result of ``search-fuzzy.pdf`` (page 1 rendered at 2×, highlight on):

.. image:: ../../images/examples-searchforfuzzy.png
   :alt: bulletin.pdf with a highlighted approximate match
   :width: 420


.. include:: ../../footer.rst
