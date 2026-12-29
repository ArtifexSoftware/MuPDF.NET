.. include:: ../../header.rst

==============================
OCR a multilingual scan
==============================

OCR ``ocr-multilingual.pdf`` (English / German / French) with ``ocrLanguage: "eng+deu"``.

GitHub: `36-OcrMultilingual <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/36-OcrMultilingual>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

OCR an English / German / French scan with ocrLanguage eng+deu
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

- No text layer.
- ``ocrLanguage: "eng+deu"``, ``forceOcr: true``.
- RapidOCR: bundled Latin model (no extra packs). German ``ä`` still reads here.

.. code-block:: cs

    /// <summary>OCR an English / German / French scan with ocrLanguage eng+deu</summary>
    static void OcrMultilingual(string inputPath, string outputPath)
    {
        bool prior = MuPDF4LLM.LayoutEnabled;
        try
        {
            MuPDF4LLM.SetLayout(true);
            if (!MuPDF4LLM.LayoutAvailable)
            {
                Console.WriteLine("LAYOUT_UNAVAILABLE");
                Console.WriteLine("Install: dotnet msbuild -t:MuPDFNetSetupLayoutPython");
                Console.WriteLine("Check:   dotnet msbuild -t:MuPDFNetVerifyLayoutPython");
                return;
            }
            if (!Utils.RapidOcrAvailable && string.IsNullOrEmpty(Utils.TESSDATA_PREFIX))
            {
                Console.WriteLine("OCR_UNAVAILABLE");
                return;
            }
            using var doc = Document.Open(inputPath);
            string md = doc.ToMarkdown(
                showProgress: false,
                useOcr: true,
                forceOcr: true,
                ocrLanguage: "eng+deu") ?? "";
            File.WriteAllText(outputPath, md, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            Console.WriteLine($"ocrLanguage=eng+deu");
            Console.WriteLine($"multiCharCount={md.Length}");
            Console.WriteLine("=== multilingual ===");
            Console.WriteLine(md);
        }
        finally
        {
            MuPDF4LLM.SetLayout(prior);
        }
    }

API: :meth:`Document.ToMarkdown`.

``ocr-multilingual.pdf``:

.. image:: ../../images/examples-ocr-multilingual.png
   :alt: Image-only English, German, and French North Pier scan
   :width: 360

Result:

.. literalinclude:: ocr.txt
   :language: text

Markdown written to ``ocr-multilingual.md``:

.. literalinclude:: ocr-multilingual.md
   :language: markdown

.. include:: ../../footer.rst
