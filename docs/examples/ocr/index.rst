.. include:: ../../header.rst

==============================
36-Ocr
==============================

OCR a scan, a hybrid text+image page, native text plus a clean image, and a multilingual scan. Install and ``ocrFunction``: :doc:`/ocr/index`.

GitHub: `36-Ocr <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/36-Ocr>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

Four fixtures
--------------

``ocr-scan.pdf`` — image-only copier scan (500×360). ``GetText`` is empty.

.. image:: ../../images/examples-ocr-page.png
   :alt: Skewed North Pier copier scan
   :width: 360

``ocr-hybrid.pdf`` — native North Pier text plus a scanned slip. ``GetText`` is native only. :meth:`Page.GetTextPageOcr` (``full: false``) keeps those lines and OCRs the slip.

.. image:: ../../images/examples-ocr-hybrid.png
   :alt: Native North Pier text plus a scanned slip image
   :width: 360

``ocr-mixed.pdf`` — native North Pier lines plus a clean image (``Image only``, ``Unload timber before noon.``, ``Inspect the crane rail.``). ``GetText`` misses the image. Layout OCR reads it, which the distressed slip on ``ocr-hybrid.pdf`` does not.

.. image:: ../../images/examples-ocr-mixed.png
   :alt: Native North Pier text plus a clean image of three lines
   :width: 360

``ocr-multilingual.pdf`` — image-only EN / DE / FR. ``ocrLanguage``: ``eng+deu``. RapidOCR uses its bundled Latin model.

.. image:: ../../images/examples-ocr-multilingual.png
   :alt: Image-only English, German, and French North Pier scan
   :width: 360

Setup
-----

Layout :meth:`Document.ToMarkdown` needs :meth:`MuPDF4LLM.SetLayout` (``true``).

- Image-only scans: ``forceOcr: true`` (a noisy page can fail the heuristic).
- Off vs on: two ``Document`` instances so OCR cannot leak into the off pass.
- Skip markers: ``LAYOUT_UNAVAILABLE``, ``OCR_UNAVAILABLE``, ``TESSERACT_UNAVAILABLE``.
- Custom ``ocrFunction`` still needs layout; RapidOCR / Tesseract are optional.
- OCR can garble words. ``.md`` files are UTF-8 without a BOM.

``Ocr()`` opens the fixtures and calls:

.. code-block:: cs

    using MuPDF.NET;

    ProbeEngines();
    OcrScanOffVsOn(scanPath, outputOffPath, outputOnPath);
    OcrUseVsForce(scanPath, mixedPath, outputHeuristicPath, outputForcePath, outputForceIgnoresPath, outputMixedOffPath, outputMixedHeuristicPath, outputMixedForcePath, outputMixedForceIgnoresPath);
    OcrHybrid(hybridPath);
    OcrHybridTogether(hybridPath, outputTogetherPath);
    OcrMultilingual(multiPath, outputMultiPath);
    OcrAdaptor(scanPath, outputAdaptorPath);
    OcrDocumentPage(scanPath);
    OcrImageToPdf(scanPath, outputOcrPdfPath);

API: :meth:`Document.Open`, :attr:`MuPDF4LLM.LayoutAvailable` (also :attr:`Utils.LayoutAvailable`), :attr:`Utils.RapidOcrAvailable`, :attr:`Utils.TESSDATA_PREFIX`, :meth:`MuPDF4LLM.SetLayout` (also :meth:`Utils.SetLayout`), :meth:`Document.ToMarkdown`, :meth:`Page.GetText`, :meth:`Page.GetTextPageOcr`, :meth:`Pixmap.PdfOCR2Bytes`, ``ocrFunction``.

See also: :doc:`32-ToMarkdown </examples/markdown/index>` (text PDF, OCR off), :doc:`04-TextExtractSearch </examples/text/index>` (``GetText``, no OCR).


Print whether RapidOCR, Tesseract tessdata, and the layout worker are available
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

- ``tessdataSet`` — ``true`` when ``TESSDATA_PREFIX`` is set.
- Tesseract can still be on ``PATH`` when that variable is empty; see :doc:`/ocr/index`.

.. code-block:: cs

    /// <summary>Print whether RapidOCR, Tesseract tessdata, and the layout worker are available</summary>
    static void ProbeEngines()
    {
        Console.WriteLine($"rapidOcrAvailable={Utils.RapidOcrAvailable}");
        Console.WriteLine($"tessdataSet={!string.IsNullOrEmpty(Utils.TESSDATA_PREFIX)}");
        Console.WriteLine($"layoutAvailable={MuPDF4LLM.LayoutAvailable}");
    }

API: :attr:`Utils.RapidOcrAvailable`, :attr:`Utils.TESSDATA_PREFIX`, :attr:`MuPDF4LLM.LayoutAvailable`.

Result:

.. literalinclude:: ocr.txt
   :language: text
   :lines: 1-3


Compare Markdown with OCR off vs on for an image-only scan
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

- ``useOcr: false`` — empty Markdown.
- ``useOcr: true``, ``forceOcr: true`` — OCR even if the heuristic would skip the scan.
- Layout tags the title as ``# NORTH PIER``.

.. code-block:: cs

    /// <summary>Compare Markdown with OCR off vs on for an image-only scan</summary>
    static void OcrScanOffVsOn(string inputPath, string outputOffPath, string outputOnPath)
    {
        bool prior = MuPDF4LLM.LayoutEnabled;
        try
        {
            if (!MuPDF4LLM.LayoutAvailable)
            {
                Console.WriteLine("LAYOUT_UNAVAILABLE");
                return;
            }
            if (!Utils.RapidOcrAvailable && string.IsNullOrEmpty(Utils.TESSDATA_PREFIX))
            {
                Console.WriteLine("OCR_UNAVAILABLE");
                return;
            }

            MuPDF4LLM.SetLayout(true);

            using (var docOff = Document.Open(inputPath))
            {
                string mdOff = docOff.ToMarkdown(showProgress: false, useOcr: false) ?? "";
                File.WriteAllText(outputOffPath, mdOff, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                Console.WriteLine($"pageCount={docOff.PageCount}");
                Console.WriteLine($"layoutEnabled={MuPDF4LLM.LayoutEnabled}");
                Console.WriteLine($"ocrOffCharCount={mdOff.Length}");
                Console.WriteLine("=== useOcr false ===");
                Console.WriteLine(mdOff);
            }

            using (var docOn = Document.Open(inputPath))
            {
                string mdOn = docOn.ToMarkdown(showProgress: false, useOcr: true, forceOcr: true) ?? "";
                File.WriteAllText(outputOnPath, mdOn, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                Console.WriteLine($"ocrOnCharCount={mdOn.Length}");
                Console.WriteLine("=== useOcr true ===");
                Console.WriteLine(mdOn);
            }
        }
        finally
        {
            MuPDF4LLM.SetLayout(prior);
        }
    }

API: :meth:`MuPDF4LLM.SetLayout`, :meth:`Document.ToMarkdown`.

``ocr-scan.pdf``:

.. image:: ../../images/examples-ocr-page.png
   :alt: Skewed North Pier copier scan used as OCR input
   :width: 360

Result:

.. literalinclude:: ocr.txt
   :language: text
   :lines: 4-16

``ocr-off.md`` is empty (``ocrOffCharCount`` is ``0``).

Markdown written to ``ocr-on.md``:

.. literalinclude:: ocr-on.md
   :language: markdown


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
            if (!MuPDF4LLM.LayoutAvailable)
            {
                Console.WriteLine("LAYOUT_UNAVAILABLE");
                return;
            }
            if (!Utils.RapidOcrAvailable && string.IsNullOrEmpty(Utils.TESSDATA_PREFIX))
            {
                Console.WriteLine("OCR_UNAVAILABLE");
                return;
            }

            MuPDF4LLM.SetLayout(true);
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

Result:

.. literalinclude:: ocr.txt
   :language: text
   :lines: 18-41

``ocr-heuristic.md`` is empty. ``ocr-force-ignores-use.md`` matches ``ocr-force.md`` (``useOcr: false`` did not turn OCR off).

Markdown written to ``ocr-force.md``:

.. literalinclude:: ocr-force.md
   :language: markdown

``ocr-mixed.pdf``:

.. image:: ../../images/examples-ocr-mixed.png
   :alt: Native North Pier text plus a clean image of three lines
   :width: 360

Result:

.. literalinclude:: ocr.txt
   :language: text
   :lines: 43-102

``ocr-mixed-heuristic.md`` and ``ocr-mixed-force.md`` match ``ocr-mixed-force-ignores-use.md``.

Markdown written to ``ocr-mixed-off.md`` (image lines missing):

.. literalinclude:: ocr-mixed-off.md
   :language: markdown

Markdown written to ``ocr-mixed-force-ignores-use.md`` (``useOcr: false``, ``forceOcr: true``):

.. literalinclude:: ocr-mixed-force-ignores-use.md
   :language: markdown


Show native PDF text without the scanned image
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

- Native layer: header, berth notice, footer.
- Slip is an image — missing from ``GetText``.

.. code-block:: cs

    /// <summary>Keep native PDF text; the scanned image is missing</summary>
    static void OcrHybrid(string inputPath)
    {
        using var doc = Document.Open(inputPath);
        using Page page = doc[0];
        string native = page.GetText() ?? "";
        Console.WriteLine($"nativeCharCount={native.Length}");
        Console.WriteLine("=== GetText ===");
        Console.WriteLine(native);
    }

API: :meth:`Page.GetText`.

``ocr-hybrid.pdf``:

.. image:: ../../images/examples-ocr-hybrid.png
   :alt: Native North Pier text plus a scanned slip image
   :width: 360

Result:

.. literalinclude:: ocr.txt
   :language: text
   :lines: 104-111


OCR native text and scanned-image text together
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

- ``full: false`` — **read** native lines, OCR the slip, one string.
- ``full: true`` — rasterize the whole page; native lines are re-OCR'd, not read.
- Slip OCR can still garble (speckle). See :doc:`/ocr/index`.

.. code-block:: cs

    /// <summary>OCR native text and scanned-image text together</summary>
    static void OcrHybridTogether(string inputPath, string outputPath)
    {
        using var doc = Document.Open(inputPath);
        using Page page = doc[0];
        TextPage tp;
        try
        {
            tp = page.GetTextPageOcr(language: "eng", dpi: 150, full: false);
        }
        catch (Exception)
        {
            Console.WriteLine("TESSERACT_UNAVAILABLE");
            return;
        }

        string together = page.GetText(textpage: tp) ?? "";
        File.WriteAllText(outputPath, together, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        Console.WriteLine($"togetherCharCount={together.Length}");
        Console.WriteLine("=== GetTextPageOcr full false ===");
        Console.WriteLine(together);
    }

API: :meth:`Page.GetTextPageOcr`, :meth:`Page.GetText`.

``ocr-hybrid.pdf``:

.. image:: ../../images/examples-ocr-hybrid.png
   :alt: Native North Pier text plus a scanned slip image
   :width: 360

Result:

.. literalinclude:: ocr.txt
   :language: text
   :lines: 113-136

Text written to ``ocr-hybrid-together.txt``:

.. literalinclude:: ocr-hybrid-together.txt
   :language: text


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
            if (!MuPDF4LLM.LayoutAvailable)
            {
                Console.WriteLine("LAYOUT_UNAVAILABLE");
                return;
            }
            if (!Utils.RapidOcrAvailable && string.IsNullOrEmpty(Utils.TESSDATA_PREFIX))
            {
                Console.WriteLine("OCR_UNAVAILABLE");
                return;
            }

            MuPDF4LLM.SetLayout(true);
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
   :lines: 138-144

Markdown written to ``ocr-multilingual.md``:

.. literalinclude:: ocr-multilingual.md
   :language: markdown


Pass a custom ocrFunction (pseudo engine) to ToMarkdown
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

- ``ocrFunction`` replaces the built-in engine. ``null`` → RapidOCR, else Tesseract.
- Built-in (``MuPDF.NET.PDF4LLM.Ocr``): ``RapidOcrApi.ExecOcr``, ``TesseractApi.ExecOcr``, ``RapidTessApi.ExecOcr``.
- Signature: ``void(Page page, int ocrDpi, string ocrLanguage, bool keepOcrText)``.
- This sample: ``PseudoOcr`` inserts known text. No RapidOCR / Tesseract. ``forceOcr: true``.
- ``keepOcrText`` — keep a **previous OCR** layer, not native PDF text. ``true``: skip if OCR spans exist. ``false``: replace. :meth:`Document.ToMarkdown` always passes ``false``.
- The pseudo engine ignores the flag so the demo always inserts. See :doc:`/ocr/index`.

.. code-block:: cs

    /// <summary>Pass a custom ocrFunction (pseudo engine) to ToMarkdown</summary>
    static void OcrAdaptor(string inputPath, string outputPath)
    {
        bool prior = MuPDF4LLM.LayoutEnabled;
        try
        {
            if (!MuPDF4LLM.LayoutAvailable)
            {
                Console.WriteLine("LAYOUT_UNAVAILABLE");
                return;
            }

            MuPDF4LLM.SetLayout(true);
            using var doc = Document.Open(inputPath);
            string md = doc.ToMarkdown(
                showProgress: false,
                useOcr: true,
                forceOcr: true,
                ocrFunction: PseudoOcr) ?? "";
            File.WriteAllText(outputPath, md, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            Console.WriteLine($"adaptorCharCount={md.Length}");
            Console.WriteLine("=== ocrFunction PseudoOcr ===");
            Console.WriteLine(md);
        }
        finally
        {
            MuPDF4LLM.SetLayout(prior);
        }
    }

    /// <summary>Stand-in OCR engine: write known text onto the page</summary>
    static void PseudoOcr(Page page, int dpi, string language, bool keepOcrText)
    {
        Console.WriteLine($"pseudoOcr dpi={dpi} language={language} keepOcrText={keepOcrText}");
        page.InsertFont("helv");
        page.InsertText(new Point(18, 56), "PSEUDO OCR NORTH PIER", fontSize: 14, fontName: "helv");
        page.InsertText(new Point(18, 76), "Berth 4 is open. Tide 07:40.", fontSize: 12, fontName: "helv");
    }

API: :meth:`Document.ToMarkdown` (``ocrFunction``), :meth:`Page.InsertText`. See :doc:`/ocr/index`.

``ocr-scan.pdf``:

.. image:: ../../images/examples-ocr-page.png
   :alt: Skewed North Pier copier scan used as OCR input
   :width: 360

Result:

.. literalinclude:: ocr.txt
   :language: text
   :lines: 146-151

Markdown written to ``ocr-adaptor.md``:

.. literalinclude:: ocr-adaptor.md
   :language: markdown


OCR a full scanned page with Tesseract and reuse the TextPage
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

- ``full: true`` — OCR the whole scan. No text layer to read.
- Reuse the :ref:`TextPage` for :meth:`Page.GetText` / :meth:`Page.SearchFor`.
- Mixed page: ``full: false`` to keep native text. See :doc:`/ocr/index`.

.. code-block:: cs

    /// <summary>OCR a full scanned page with Tesseract and reuse the TextPage</summary>
    static void OcrDocumentPage(string inputPath)
    {
        using var doc = Document.Open(inputPath);
        using Page page = doc[0];
        TextPage tp;
        try
        {
            tp = page.GetTextPageOcr(language: "eng", dpi: 150, full: true);
        }
        catch (Exception)
        {
            Console.WriteLine("TESSERACT_UNAVAILABLE");
            return;
        }

        string text = page.GetText(textpage: tp) ?? "";
        Console.WriteLine($"pageOcrCharCount={text.Length}");
        Console.WriteLine("=== GetTextPageOcr full true ===");
        Console.WriteLine(text);
    }

API: :meth:`Page.GetTextPageOcr`, :meth:`Page.GetText`.

``ocr-scan.pdf``:

.. image:: ../../images/examples-ocr-page.png
   :alt: Skewed North Pier copier scan used as OCR input
   :width: 360

Result:

.. literalinclude:: ocr.txt
   :language: text
   :lines: 152-198


OCR a pixmap to a 1-page PDF with a Tesseract text layer
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

- RGB pixmap, no alpha → :meth:`Pixmap.PdfOCR2Bytes`.
- Output looks like the scan, with a hidden Tesseract text layer.

.. code-block:: cs

    /// <summary>OCR a pixmap to a 1-page PDF with a Tesseract text layer</summary>
    static void OcrImageToPdf(string inputPath, string outputPath)
    {
        using var src = Document.Open(inputPath);
        using Page page = src[0];
        using Pixmap pix = page.GetPixmap(alpha: false);
        byte[] pdfBytes;
        try
        {
            pdfBytes = pix.PdfOCR2Bytes();
        }
        catch (Exception)
        {
            Console.WriteLine("TESSERACT_UNAVAILABLE");
            return;
        }

        using var imgPdf = new Document("pdf", pdfBytes);
        using var doc = new Document();
        doc.InsertPdf(imgPdf);
        doc.Save(outputPath);
        Console.WriteLine($"ocrPdfPageCount={doc.PageCount}");
        using Page ocrPage = imgPdf[0];
        Console.WriteLine("=== PdfOCR2Bytes ===");
        Console.WriteLine(ocrPage.GetText() ?? "");
    }

API: :meth:`Page.GetPixmap`, :meth:`Pixmap.PdfOCR2Bytes`, :meth:`Document.InsertPdf`.

``ocr-scan.pdf``:

.. image:: ../../images/examples-ocr-page.png
   :alt: Skewed North Pier copier scan used as OCR input
   :width: 360

Result:

.. literalinclude:: ocr.txt
   :language: text
   :lines: 200-218


.. include:: ../../footer.rst
