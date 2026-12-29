.. include:: ../../header.rst

==================================
OCR mixed native text and an image
==================================

On ``ocr-mixed.pdf``, compare ``useOcr`` / ``forceOcr``: off omits the image lines; ``forceOcr: true`` still reads them.

GitHub: `36-OcrMixed <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/36-OcrMixed>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

Show useOcr and forceOcr on a scan and on native text plus an image
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

Each call opens its own ``Document``, so one pass cannot leave OCR text on the next.

- ``useOcr: false``, ``forceOcr: false`` — never OCR.
- ``useOcr: true``, ``forceOcr: false`` — OCR only when page analysis expects a gain.
- ``useOcr: true``, ``forceOcr: true`` — run that partial pass even when analysis would skip.
- ``useOcr: false``, ``forceOcr: true`` — ``forceOcr: true`` discards ``useOcr``, so this matches ``forceOcr: true``.

``ocr-scan.pdf`` is image-only. The noisy page fails the heuristic (``0`` characters). Both ``forceOcr: true`` calls return the same ``336`` characters.

``ocr-mixed.pdf`` has selectable lines and a clean image. ``useOcr: false`` keeps the native lines only (``149`` characters; the image text is missing). Analysis does expect a gain on this page, so ``useOcr: true`` already includes ``Image only``, ``Unload timber before noon.``, and ``Inspect the crane rail.`` (``211`` characters). ``useOcr: false`` with ``forceOcr: true`` returns that same ``211``: the image lines are read even though ``useOcr`` is false.

``forceOcr`` does not rasterize the page. That is ``full: true`` on :meth:`Page.GetTextPageOcr`, later on this page.

.. code-block:: cs

    /// <summary>Show useOcr and forceOcr on a scan and on native text plus an image</summary>
    static void OcrUseVsForce(
        string scanPath,
        string mixedPath,
        string outputHeuristicPath,
        string outputForcePath,
        string outputForceIgnoresPath,
        string outputMixedOffPath,
        string outputMixedHeuristicPath,
        string outputMixedForcePath,
        string outputMixedForceIgnoresPath)
    {
        // ocr-scan.pdf is image-only. ocr-mixed.pdf has native lines plus a clean image.
        // useOcr false, forceOcr false: never OCR.
        // useOcr true, forceOcr false: OCR only when page analysis expects a gain.
        // useOcr true, forceOcr true: run that partial pass even when analysis would skip.
        // useOcr false, forceOcr true: forceOcr discards useOcr, so this matches forceOcr true.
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
            Console.WriteLine("=== ocr-scan.pdf ===");
            WriteMarkdownCase(scanPath, useOcr: false, forceOcr: false, "scanUseFalseForceFalse", "");
            WriteMarkdownCase(scanPath, useOcr: true, forceOcr: false, "scanUseTrueForceFalse", outputHeuristicPath);
            WriteMarkdownCase(scanPath, useOcr: true, forceOcr: true, "scanUseTrueForceTrue", outputForcePath);
            WriteMarkdownCase(scanPath, useOcr: false, forceOcr: true, "scanUseFalseForceTrue", outputForceIgnoresPath);

            Console.WriteLine("=== ocr-mixed.pdf ===");
            WriteMarkdownCase(mixedPath, useOcr: false, forceOcr: false, "mixedUseFalseForceFalse", outputMixedOffPath);
            WriteMarkdownCase(mixedPath, useOcr: true, forceOcr: false, "mixedUseTrueForceFalse", outputMixedHeuristicPath);
            WriteMarkdownCase(mixedPath, useOcr: true, forceOcr: true, "mixedUseTrueForceTrue", outputMixedForcePath);
            WriteMarkdownCase(mixedPath, useOcr: false, forceOcr: true, "mixedUseFalseForceTrue", outputMixedForceIgnoresPath);
        }
        finally
        {
            MuPDF4LLM.SetLayout(prior);
        }
    }

    static void WriteMarkdownCase(string inputPath, bool useOcr, bool forceOcr, string label, string outputPath)
    {
        using var doc = Document.Open(inputPath);
        string md = doc.ToMarkdown(showProgress: false, useOcr: useOcr, forceOcr: forceOcr) ?? "";
        if (!string.IsNullOrEmpty(outputPath))
            File.WriteAllText(outputPath, md, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        Console.WriteLine($"{label}CharCount={md.Length}");
        Console.WriteLine($"=== {label} useOcr {useOcr} forceOcr {forceOcr} ===");
        Console.WriteLine(md);
    }

API: :meth:`MuPDF4LLM.SetLayout`, :meth:`Document.ToMarkdown`.

.. list-table::
   :header-rows: 1
   :widths: 22 14 16 48

   * - Document
     - ``useOcr``
     - ``forceOcr``
     - Markdown
   * - ``ocr-scan.pdf``
     - false
     - false
     - empty
   * - ``ocr-scan.pdf``
     - true
     - false
     - empty (heuristic skips the noisy scan)
   * - ``ocr-scan.pdf``
     - true
     - true
     - 336 characters
   * - ``ocr-scan.pdf``
     - false
     - true
     - same 336 characters
   * - ``ocr-mixed.pdf``
     - false
     - false
     - 149 characters, native lines only
   * - ``ocr-mixed.pdf``
     - true
     - false
     - 211 characters, image lines included
   * - ``ocr-mixed.pdf``
     - true
     - true
     - same 211 characters
   * - ``ocr-mixed.pdf``
     - false
     - true
     - same 211 characters

``ocr-scan.pdf``:

.. image:: ../../images/examples-ocr-page.png
   :alt: Skewed North Pier copier scan used as OCR input
   :width: 360

``ocr-heuristic.md`` is empty. ``ocr-force-ignores-use.md`` matches ``ocr-force.md`` (``useOcr: false`` did not turn OCR off).

Markdown written to ``ocr-force.md``:

.. literalinclude:: ocr-force.md
   :language: markdown

``ocr-mixed.pdf``:

.. image:: ../../images/examples-ocr-mixed.png
   :alt: Native North Pier text plus a clean image of three lines
   :width: 360

Result:

.. raw:: html

   <details class="example-result">
   <summary>Show result</summary>

.. literalinclude:: ocr.txt
   :language: text

.. raw:: html

   </details>

``ocr-mixed-heuristic.md`` and ``ocr-mixed-force.md`` match ``ocr-mixed-force-ignores-use.md``.

Markdown written to ``ocr-mixed-off.md`` (image lines missing):

.. literalinclude:: ocr-mixed-off.md
   :language: markdown

Markdown written to ``ocr-mixed-force-ignores-use.md`` (``useOcr: false``, ``forceOcr: true``):

.. literalinclude:: ocr-mixed-force-ignores-use.md
   :language: markdown

.. include:: ../../footer.rst
