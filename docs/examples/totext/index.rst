.. include:: ../../header.rst

==============================
Convert a PDF to plain text
==============================

Convert a PDF to plain text with ``Document.ToText``.

GitHub: `34-ToText <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/34-ToText>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

``bulletin.pdf`` is the same one-page North Pier bulletin as :doc:`Convert a PDF to Markdown </examples/markdown/index>` (500×460). ``MuPDF4LLM.SetLayout(true)`` selects the layout path. ``Document.ToText`` writes ``bulletin.txt`` as UTF-8 without a BOM. Tables use the default ``grid`` format. ``useOcr`` is ``false`` because this PDF is already text. Without a layout worker, the method prints ``LAYOUT_UNAVAILABLE`` plus the ``MuPDFNetSetupLayoutPython`` / ``MuPDFNetVerifyLayoutPython`` msbuild commands, then skips text.

To **extract plain text** with :meth:`Page.GetText`, see :doc:`Extract page text and search for a string </examples/text/index>`. To **convert the same PDF to Markdown** with layout off, see :doc:`Convert a PDF to Markdown </examples/markdown/index>`. For **layout JSON**, see :doc:`Convert a PDF to layout JSON </examples/json/index>`. For **retrieval chunks**, see :doc:`Split a PDF into retrieval chunks </examples/chunks/index>`.

.. code-block:: cs

    /// <summary>Convert a PDF to plain text (requires the optional layout worker)</summary>
    static void ToText(string inputPath, string outputPath)
    {
        // Remember prior layout flag so we restore it for other examples in the same process.
        bool prior = MuPDF4LLM.LayoutEnabled;
        try
        {
            // ToText requires UseLayout=true and a registered layout worker.
            MuPDF4LLM.SetLayout(true);
            if (!MuPDF4LLM.LayoutAvailable)
            {
                Console.WriteLine("LAYOUT_UNAVAILABLE");
                Console.WriteLine("Install: dotnet msbuild -t:MuPDFNetSetupLayoutPython");
                Console.WriteLine("Check:   dotnet msbuild -t:MuPDFNetVerifyLayoutPython");
                return;
            }

            using var doc = Document.Open(inputPath);
            string text = doc.ToText(showProgress: false, useOcr: false) ?? "";
            File.WriteAllText(outputPath, text, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            Console.WriteLine($"pageCount={doc.PageCount}");
            Console.WriteLine($"layoutEnabled={MuPDF4LLM.LayoutEnabled}");
            Console.WriteLine($"charCount={text.Length}");
            Console.WriteLine(text);
        }
        finally
        {
            MuPDF4LLM.SetLayout(prior);
        }
    }

API: :meth:`Document.Open`, :attr:`MuPDF4LLM.LayoutAvailable` (also :attr:`Utils.LayoutAvailable`), :meth:`MuPDF4LLM.SetLayout` (also :meth:`Utils.SetLayout`), :meth:`Document.ToText`.

``bulletin.pdf``:

.. image:: ../../images/examples-totext-page.png
   :alt: North Pier bulletin used as ToText input
   :width: 360

Text written to ``bulletin.txt``:

.. raw:: html

   <details class="example-result">
   <summary>Show result</summary>

.. literalinclude:: bulletin.txt
   :language: text

.. raw:: html

   </details>


.. include:: ../../footer.rst
