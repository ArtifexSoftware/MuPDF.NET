.. include:: ../../header.rst

==============================
Convert a PDF to layout JSON
==============================

Convert a PDF to layout JSON with ``Document.ToJson``.

GitHub: `33-ToJsonLayout <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/33-ToJsonLayout>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

``bulletin.pdf`` is the same one-page North Pier bulletin as :doc:`Convert a PDF to Markdown </examples/markdown/index>` (500×460). ``MuPDF4LLM.SetLayout(true)`` selects the layout path. ``Document.ToJson`` writes ``bulletin.json`` with per-page ``boxes`` (``boxclass``, bbox, text). ``useOcr`` is ``false`` because this PDF is already text. Without a layout worker, the method prints ``LAYOUT_UNAVAILABLE`` plus the ``MuPDFNetSetupLayoutPython`` / ``MuPDFNetVerifyLayoutPython`` msbuild commands, then skips JSON.

To **convert the same PDF to Markdown** with layout off, see :doc:`Convert a PDF to Markdown </examples/markdown/index>`. For **layout plain text**, see :doc:`Convert a PDF to plain text </examples/totext/index>`. For **retrieval chunks**, see :doc:`Split a PDF into retrieval chunks </examples/chunks/index>`.

.. code-block:: cs

    /// <summary>Convert a PDF to layout JSON (requires the optional layout worker)</summary>
    static void ToJsonLayout(string inputPath, string outputPath)
    {
        // Remember prior layout flag so we restore it for other examples in the same process.
        bool prior = MuPDF4LLM.LayoutEnabled;
        try
        {
            // ToJson requires UseLayout=true and a registered layout worker.
            MuPDF4LLM.SetLayout(true);
            if (!MuPDF4LLM.LayoutAvailable)
            {
                Console.WriteLine("LAYOUT_UNAVAILABLE");
                Console.WriteLine("Install: dotnet msbuild -t:MuPDFNetSetupLayoutPython");
                Console.WriteLine("Check:   dotnet msbuild -t:MuPDFNetVerifyLayoutPython");
                return;
            }

            using var doc = Document.Open(inputPath);
            string json = doc.ToJson(showProgress: false, useOcr: false) ?? "";
            File.WriteAllText(outputPath, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            Console.WriteLine($"pageCount={doc.PageCount}");
            Console.WriteLine($"layoutEnabled={MuPDF4LLM.LayoutEnabled}");
            WriteBoxes(json);
        }
        finally
        {
            MuPDF4LLM.SetLayout(prior);
        }
    }

API: :meth:`Document.Open`, :attr:`MuPDF4LLM.LayoutAvailable` (also :attr:`Utils.LayoutAvailable`), :meth:`MuPDF4LLM.SetLayout` (also :meth:`Utils.SetLayout`), :meth:`Document.ToJson`.

``bulletin.pdf``:

.. image:: ../../images/examples-json-page.png
   :alt: North Pier bulletin used as ToJson input
   :width: 360

Layout boxes written to ``bulletin.json``:

.. raw:: html

   <details class="example-result">
   <summary>Show result</summary>

.. literalinclude:: layout.txt
   :language: text

.. raw:: html

   </details>


.. include:: ../../footer.rst
