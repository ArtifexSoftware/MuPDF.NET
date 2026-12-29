.. include:: ../../header.rst

====================================
Convert an HWPX document to Markdown
====================================

Unlock Office, then run ``Document.ToMarkdown`` on an HWPX path.

GitHub: `05-ToMarkdown <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET.Office/05-ToMarkdown>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

``pier-notice.hwpx`` is the same one-page Hancom HWPX berth notice as :doc:`Open DOCX and HWPX </examples/office/openhwpx>`. Call :meth:`MuPDFOffice.Unlock` first so the Office document handler is registered. Empty / unset ``MUPDF_OFFICE_KEY`` is restricted mode (first 3 pages). The sample never prints the key. ``fontPathAuto`` is ``true``. ``MuPDF4LLM.SetLayout`` is ``false`` (classic extract, no layout worker). ``useOcr`` is ``false`` because this document is already text. This is :meth:`Document.ToMarkdown` after Unlock, not :meth:`MuPDFOffice.ToMarkdown`. The ``.md`` file is UTF-8 without a BOM.

To **open DOCX and HWPX without converting**, see :doc:`Open DOCX and HWPX </examples/office/openhwpx>`. To **export a DOCX with the Office helpers**, see :doc:`Export an Office document to Markdown and JSON </examples/office/exportmdjson>`. To **convert a PDF to Markdown**, see :doc:`Convert a PDF to Markdown </examples/markdown/index>`.

.. code-block:: cs

    /// <summary>Unlock Office, then run Document.ToMarkdown on an HWPX path</summary>
    static void ToMarkdown(string inputPath, string outputPath)
    {
        // Empty / unset MUPDF_OFFICE_KEY = restricted mode (first 3 pages). Never print the key.
        string? key = Environment.GetEnvironmentVariable("MUPDF_OFFICE_KEY")?.Trim();
        if (string.IsNullOrEmpty(key))
            key = null;
        MuPDFOffice.Unlock(key, fontPathAuto: true);

        // Remember prior layout flag so we restore it for other examples in the same process.
        bool prior = MuPDF4LLM.LayoutEnabled;
        try
        {
            // false = classic extract (no layout worker required).
            MuPDF4LLM.SetLayout(false);

            using var doc = Document.Open(inputPath);
            string markdown = doc.ToMarkdown(showProgress: false, useOcr: false) ?? "";
            File.WriteAllText(outputPath, markdown, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            Console.WriteLine($"pageCount={doc.PageCount}");
            Console.WriteLine($"layoutEnabled={MuPDF4LLM.LayoutEnabled}");
            Console.WriteLine($"charCount={markdown.Length}");
            Console.WriteLine(markdown);
        }
        finally
        {
            MuPDF4LLM.SetLayout(prior);
        }
    }

API: :meth:`MuPDFOffice.Unlock`, :meth:`MuPDF4LLM.SetLayout` (also :meth:`Utils.SetLayout`), :meth:`Document.Open`, :meth:`Document.ToMarkdown`.

``pier-notice.hwpx``:

.. image:: ../../images/examples-tomarkdown-hwpx.png
   :alt: North Pier berth notice opened from pier-notice.hwpx
   :width: 420

Markdown written to ``pier-notice.md``:

.. literalinclude:: pier-notice.md
   :language: markdown


.. include:: ../../footer.rst
