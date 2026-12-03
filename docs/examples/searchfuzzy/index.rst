.. include:: ../../header.rst

==============================
42-SearchForFuzzy
==============================

Fall back from exact ``Page.SearchFor`` to approximate ``Page.SearchForFuzzy``.

GitHub: `42-SearchForFuzzy <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/42-SearchForFuzzy>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

``bulletin.pdf`` is the same one-page North Pier bulletin as :doc:`32-ToMarkdown </examples/markdown/index>` (checklist, berth table, spare list). The sample searches for the misspelled ``standing ordres``. Exact search finds nothing. Fuzzy search with ``maxEdits: 2`` returns ``standing orders``, the edit count, and highlight quads.

To **search for an exact string**, see :doc:`04-TextExtractSearch </examples/text/index>`.

.. code-block:: cs

    /// <summary>Fall back from exact SearchFor to approximate SearchForFuzzy</summary>
    static void SearchForFuzzy(string inputPath, string outputPath)
    {
        using (var doc = Document.Open(inputPath))
        using (Page page = doc[0])
        {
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
