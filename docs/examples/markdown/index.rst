.. include:: ../../header.rst

==============================
Convert a PDF to Markdown
==============================

Convert a PDF to Markdown with ``Document.ToMarkdown``.

GitHub: `32-ToMarkdown <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/32-ToMarkdown>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

``bulletin.pdf`` is a one-page North Pier bulletin (500×460): two-column copy and a ruled berth table. ``MuPDF4LLM.SetLayout(false)`` selects the classic extract path (no layout worker). The 20 pt title becomes ``#``, 14 pt section heads become ``##``, and the berth grid becomes a Markdown table. ``useOcr`` is ``false`` because this PDF is already text. The ``.md`` file is UTF-8 without a BOM.

To **extract plain text** with :meth:`Page.GetText`, see :doc:`Extract page text and search for a string </examples/text/index>`. To **search with typos** on this PDF, see :doc:`Approximate text search </examples/searchfuzzy/index>`. For a **table as Markdown**, see :doc:`Detect a table and extract Markdown </examples/detecttable/index>`. For **layout JSON** from the same PDF, see :doc:`Convert a PDF to layout JSON </examples/json/index>`. For **layout plain text**, see :doc:`Convert a PDF to plain text </examples/totext/index>`. For **retrieval chunks**, see :doc:`Split a PDF into retrieval chunks </examples/chunks/index>`. For **OCR on a scan**, see :doc:`OCR an image-only scan </examples/ocrscan/index>`. For **one LlamaIndex document per page**, see :doc:`Load LlamaIndex documents (one per page) </examples/llamareader/index>`. To **render Markdown as a PDF**, see :doc:`Render Markdown as a PDF </examples/markdowntopdf/index>`.

.. code-block:: cs

    /// <summary>Convert a PDF to Markdown (classic extract, layout off)</summary>
    static void ToMarkdown(string inputPath, string outputPath)
    {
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

API: :meth:`Document.Open`, :meth:`MuPDF4LLM.SetLayout` (also :meth:`Utils.SetLayout`), :meth:`Document.ToMarkdown`.

``bulletin.pdf``:

.. image:: ../../images/examples-markdown-page.png
   :alt: North Pier bulletin used as ToMarkdown input
   :width: 360

Markdown written to ``to-markdown.md``:

.. raw:: html

   <details class="example-result">
   <summary>Show result</summary>

.. literalinclude:: to-markdown.md
   :language: markdown

.. raw:: html

   </details>


.. include:: ../../footer.rst
