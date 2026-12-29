.. include:: ../../header.rst

=========================================
Extract page text and search for a string
=========================================

Extract plain text from page 1 and search for a string.

GitHub: `04-TextExtractSearch <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/04-TextExtractSearch>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

``unicode.pdf`` has one page of labeled lines in English, German, French, Spanish, Russian, Greek, Vietnamese, Chinese, Japanese, Arabic, Hebrew, Thai, and Hindi. ``SearchFor`` looks for ``こんにちは``.

To **search with typos** (edit distance), see :doc:`Approximate text search </examples/searchfuzzy/index>`. To **replay cached drawing commands** into a text page, see :doc:`Cache a page as a DisplayList and replay it </examples/displaylist/index>`. To **convert a PDF to Markdown**, see :doc:`Convert a PDF to Markdown </examples/markdown/index>`. For **layout plain text** with ``Document.ToText``, see :doc:`Convert a PDF to plain text </examples/totext/index>`. For **OCR on a scan**, see :doc:`OCR an image-only scan </examples/ocrscan/index>`.

.. code-block:: cs

    /// <summary>Extract plain text from page 1 and search for a string</summary>
    static void TextExtractSearch(string inputPath, string needle)
    {
        using (var doc = Document.Open(inputPath))
        using (Page page = doc[0])
        {
            // "text" = plain text extraction (also: "blocks", "words", "html", "dict", …).
            string text = page.GetText("text") ?? "";
            Console.WriteLine(text);

            // SearchFor returns hit quads on the page.
            var hits = page.SearchFor(needle);
            Console.WriteLine($"hitCount={hits.Count}");
            Console.WriteLine($"needle={needle}");
            foreach (Quad hit in hits)
                Console.WriteLine($"  {hit}");
        }
    }

API: :meth:`Document.Open`, :meth:`Page.GetText`, :meth:`Page.SearchFor`.

Result of ``page.GetText("text")``:

.. literalinclude:: page-1.txt
   :language: text

Result of ``page.SearchFor("こんにちは")``:

.. literalinclude:: search.summary.txt
   :language: text

Result of ``page.png`` (``unicode.pdf`` page 1 at 2×). ``SearchFor`` hits the Japanese line:

.. image:: ../../images/examples-text.png
   :alt: unicode.pdf page 1 with labeled lines in several scripts
   :width: 420


.. include:: ../../footer.rst
