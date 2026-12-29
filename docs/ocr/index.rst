.. include:: ../header.rst

.. _OCR:

==============================
OCR
==============================

Overview
------------------------------

|MuPDF.NET| has two OCR stacks for scans and image-based PDFs.

- **Layout extract** — :meth:`Document.ToMarkdown`, :meth:`Document.ToJson`, :meth:`Document.ToText`, and :meth:`Document.ToChunks` can OCR automatically when the **layout pipeline** is on. On .NET 8 the default engine is **RapidOCR**; otherwise **Tesseract** is used when ``tessdata`` can be found.
- **Tesseract via MuPDF** — :meth:`Page.GetTextPageOcr`, :meth:`Pixmap.SavePdfOCR`, and :meth:`Pixmap.PdfOCR2Bytes` always use Tesseract. They do not need layout or RapidOCR.

**OCR flags on the layout APIs are active only with the layout pipeline.** Call :meth:`MuPDF4LLM.SetLayout` (``true``) and have a layout worker (:attr:`MuPDF4LLM.LayoutAvailable`). The worker is the layout process; RapidOCR or Tesseract does not replace it.

.. list-table::
   :header-rows: 1
   :widths: 26 37 37

   * - API
     - Layout off
     - Layout on
   * - :meth:`Document.ToMarkdown`
     - Still returns Markdown, from the native text layer only. ``useOcr``, ``forceOcr``, ``ocrLanguage``, and ``ocrFunction`` are ignored.
     - Those arguments are honored.
   * - :meth:`Document.ToJson`, :meth:`Document.ToText`, :meth:`Document.ToChunks`
     - Do not run. Layout is required.
     - Same OCR arguments as :meth:`Document.ToMarkdown`.

Off the layout path, extract is classic: it reads existing PDF text and never OCRs. On the layout path, a page is OCR'd only when page analysis expects a gain (``useOcr`` defaults to ``true``). ``forceOcr: true`` OCRs every requested page. ``useOcr: false`` skips OCR. ``ocrFunction`` replaces the built-in engine. :doc:`OCR an image-only scan </examples/ocrscan/index>` runs ``useOcr`` off versus ``forceOcr`` on ``ocr-scan.pdf``.

.. note::

   |MuPDF.NET| does **not** require OpenCV. RapidOCR on .NET uses **RapidOcrNet** (ONNX) and **SkiaSharp**.


OCR engines
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. list-table::
   :header-rows: 1
   :widths: 20 80

   * - Engine
     - Install / probe
   * - **RapidOCR**
     - Ships with ``dotnet add package MuPDF.NET`` on **.NET 8**. PP-OCRv5 ONNX models are copied next to the app as ``models/v5``. Probe :attr:`Utils.RapidOcrAvailable`.
   * - **Tesseract**
     - OS install plus language data. Not in the NuGet package. Probe :attr:`Utils.TESSDATA_PREFIX`, or ``tesseract --list-langs``.

Layout extract selects RapidOCR when :attr:`Utils.RapidOcrAvailable` is ``true``, and Tesseract otherwise. :meth:`Page.GetTextPageOcr` and the pixmap OCR methods call MuPDF's Tesseract path only; they cannot use RapidOCR.


OCR installation
------------------------------

RapidOCR (.NET 8)
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

RapidOCR is not a separate install. The NuGet package includes RapidOcrNet, and the build copies the ONNX models.

1. Target **.NET 8** (or later).
2. Add the package:

   .. code-block:: bash

       dotnet add package MuPDF.NET

3. Build. The MuPDF.NET targets copy RapidOcrNet ``models/v5`` next to the executable.
4. Probe the engine:

   .. code-block:: cs

       using MuPDF.NET;

       Console.WriteLine($"rapidOcrAvailable={Utils.RapidOcrAvailable}");

If the models are not beside the executable, set ``MuPDF4LLM_NET_RAPIDOCR_MODELS`` to a folder that contains the PP-OCRv5 ONNX files.

RapidOCR is not wired for .NET Framework or target frameworks below .NET 8. On those runtimes, layout extract falls back to Tesseract when tessdata is available.

Tesseract
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

Install Tesseract OCR and at least one language pack, then make the ``tessdata`` folder visible.

**Windows:** `UB-Mannheim installer <https://github.com/UB-Mannheim/tesseract/wiki>`_.

**Debian / Ubuntu:**

.. code-block:: bash

    sudo apt install tesseract-ocr tesseract-ocr-eng

One of the following is enough:

- ``tesseract`` on ``PATH`` (check with ``tesseract --list-langs``)
- ``TESSDATA_PREFIX`` pointing at the ``tessdata`` folder
- ``tessdata:`` on :meth:`Page.GetTextPageOcr`, :meth:`Pixmap.SavePdfOCR`, or :meth:`Pixmap.PdfOCR2Bytes`

Discovery order: explicit ``tessdata`` argument, then ``TESSDATA_PREFIX``, then ``tesseract --list-langs``, then on Windows the ``tessdata`` folder next to ``tesseract.exe``.

:attr:`Utils.TESSDATA_PREFIX` copies the environment variable only. It can be ``null`` while Tesseract still works, because MuPDF also looks on ``PATH`` and, on Windows, next to ``tesseract.exe``.

.. code-block:: cs

    using MuPDF.NET;

    Console.WriteLine($"TESSDATA_PREFIX={Utils.TESSDATA_PREFIX}");

Layout worker (auto-OCR in Markdown)
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

Layout auto-OCR needs an OCR engine **and** the layout worker. RapidOCR does not replace the worker: the worker decides page structure; OCR only supplies text the text layer does not have.

1. Python 3.11+ on ``PATH``.
2. ``dotnet msbuild -t:MuPDFNetSetupLayoutPython``. That installs **pymupdf 2.3** (the worker; layout is ``pymupdf.layout`` in that package) and the empty stub **pymupdf-layout 2.3**.
3. :meth:`MuPDF4LLM.SetLayout` (``true``).

See :class:`MuPDF4LLM`.

Without a worker, :meth:`Document.ToMarkdown` still runs on the classic path, and ``useOcr`` / ``forceOcr`` have no effect. :meth:`Page.GetTextPageOcr` still works if Tesseract is installed.


Hybrid OCR
------------------------------

Default OCR is partial. Native PDF text is read as-is; only regions without extractable, legible text are OCR'd, and the two are merged.

.. list-table::
   :header-rows: 1
   :widths: 32 68

   * - Mode
     - What is read
   * - Layout default; :meth:`Page.GetTextPageOcr` ``full: false``
     - Native lines kept. Images and unreadable areas OCR'd. One result.
   * - :meth:`Page.GetTextPageOcr` ``full: true``
     - Whole page rasterized and OCR'd. Native text is **not** read, so clean lines can pick up the same errors as a scan.

``forceOcr`` is not this switch. It only decides **whether** layout extract runs OCR on a page the analysis would skip. The pass is still partial: legible native lines stay, and images are OCR'd. ``full`` exists only on :meth:`Page.GetTextPageOcr`. Use ``full: true`` for an image-only page, or when the text layer itself should be discarded. :doc:`OCR an image-only scan </examples/ocrscan/index>` uses ``full: false`` on ``ocr-hybrid.pdf`` (native lines plus the slip) and ``full: true`` on ``ocr-scan.pdf``. ``forceOcr: true`` on that scan only forces the layout pass to run.


Auto-OCR in layout extract
------------------------------

With the layout pipeline on, each page is inspected before extract. An image-only page can be OCR'd automatically. A page that already has selectable text is skipped, because OCR is slower and usually worse than the text layer, unless ``forceOcr`` is ``true``.

.. code-block:: cs

    using MuPDF.NET;

    MuPDF4LLM.SetLayout(true);
    Document doc = Document.Open("scanned-document.pdf");
    string md = doc.ToMarkdown();
    Console.WriteLine(md);

``useOcr`` defaults to ``true``. OCR'd pages and native-text pages are one Markdown string. Omit :meth:`MuPDF4LLM.SetLayout` (``true``), or run without a layout worker, and this call still returns Markdown but does not OCR.

How OCR is triggered
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

Layout extract OCRs a page only when **all** of these hold:

1. Layout is on — :meth:`MuPDF4LLM.SetLayout` (``true``) and :attr:`MuPDF4LLM.LayoutAvailable`.
2. ``useOcr`` is ``true`` (the default), or ``forceOcr`` is ``true``.
3. An engine is available — RapidOCR on .NET 8, or Tesseract with tessdata.
4. Page analysis expects a gain, **or** ``forceOcr`` is ``true``.

The analysis looks for no selectable text under images, many character-sized vectors, or too many unreadable characters (``�``). It exists so an ordinary text PDF is not OCR'd. A noisy copier scan can fail that check; use ``forceOcr: true`` then.

If no engine is available, the result is the same as ``useOcr: false``: native text only, image-only pages empty. :doc:`OCR an image-only scan </examples/ocrscan/index>` runs the scan case on ``ocr-scan.pdf``, hybrid OCR on ``ocr-hybrid.pdf``, and ``ocrLanguage: "eng+deu"`` on ``ocr-multilingual.pdf``.


Forcing OCR
------------------------------

``forceOcr: true`` runs the partial OCR pass on every requested page that is not text-only, and ignores the analysis. Legible native lines are kept. It does not rasterize the page; that is ``full: true`` on :meth:`Page.GetTextPageOcr`. Use ``forceOcr`` when a scan fails auto-detect. :doc:`OCR an image-only scan </examples/ocrscan/index>` sets it on ``ocr-scan.pdf`` for that reason.

.. code-block:: cs

    using MuPDF.NET;

    MuPDF4LLM.SetLayout(true);
    Document doc = Document.Open("document.pdf");
    string md = doc.ToMarkdown(forceOcr: true);
    Console.WriteLine(md);

Limit the pages:

.. code-block:: cs

    using MuPDF.NET;

    MuPDF4LLM.SetLayout(true);
    Document doc = Document.Open("document.pdf");
    string md = doc.ToMarkdown(pages: new List<int> { 2, 3, 4 }, forceOcr: true);
    Console.WriteLine(md);

.. warning::

   ``forceOcr: true`` on a clean text PDF is slow and can worsen the output. Use it only when the native text is not trustworthy.


Disabling OCR
------------------------------

.. code-block:: cs

    using MuPDF.NET;

    Document doc = Document.Open("document.pdf");
    string md = doc.ToMarkdown(useOcr: false);
    Console.WriteLine(md);

Nothing is recognized, so an image-only page comes back empty. Use ``useOcr: false`` when the file is already text, or when OCR is a later step of your own. :doc:`OCR an image-only scan </examples/ocrscan/index>` writes that empty result to ``ocr-off.md``.


OCR adaptors
------------------------------

``ocrFunction`` replaces the built-in engine. ``null`` (the default) selects RapidOCR when it is available, otherwise Tesseract. The callback must write text onto the page; layout extract re-reads the page afterwards. It does not take a returned string.

Built-in adaptors
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

The built-in types live in ``MuPDF.NET.PDF4LLM.Ocr``. Wrap ``ExecOcr`` in a lambda that matches ``OcrPageFunction``: ``void(Page page, int ocrDpi, string ocrLanguage, bool keepOcrText)``.

``keepOcrText`` keeps a previous OCR layer: the invisible spans an earlier OCR pass already wrote. It does not mean “keep native PDF text”. Native versus image is ``full: false`` on :meth:`Page.GetTextPageOcr`, or layout ``useOcr`` without ``forceOcr``.

.. list-table::
   :header-rows: 1
   :widths: 18 82

   * - ``keepOcrText``
     - Adaptor behaviour
   * - ``true``
     - If the page already has OCR spans, skip. Leave that layer.
   * - ``false``
     - Run OCR. Built-in engines drop the old OCR spans, then write a new layer.

:meth:`Document.ToMarkdown` always calls the adaptor with ``keepOcrText: false``, so a second extract replaces an old OCR layer instead of skipping it. ``ToMarkdown`` has no public ``keepOcrText`` argument. Pass the flag when you call ``ExecOcr`` yourself.

.. list-table::
   :header-rows: 1
   :widths: 40 60

   * - Adaptor
     - Engines
   * - ``RapidOcrApi.ExecOcr``
     - RapidOCR detect + recognize (.NET 8)
   * - ``TesseractApi.ExecOcr``
     - Tesseract
   * - ``RapidTessApi.ExecOcr``
     - RapidOCR detect + Tesseract recognize

.. code-block:: cs

    using MuPDF.NET;
    using MuPDF.NET.PDF4LLM.Ocr;

    MuPDF4LLM.SetLayout(true);
    Document doc = Document.Open("document.pdf");
    string md = doc.ToMarkdown(
        ocrFunction: (page, dpi, language, keepOcrText) =>
            RapidOcrApi.ExecOcr(page, dpi: dpi, language: language, keepOcrText: keepOcrText),
        forceOcr: true);
    Console.WriteLine(md);

``RapidTessApi.ExecOcr`` needs both RapidOCR and Tesseract. It is not chosen automatically: when RapidOCR is available, layout extract uses RapidOCR alone unless you pass this adaptor.

Custom adaptor
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

Write the recognized text onto the page. Layout extract then reads it with the rest of the page.

.. code-block:: cs

    using MuPDF.NET;

    void ExecOcr(Page page, int dpi, string language, bool keepOcrText)
    {
        // If keepOcrText is true and the page already has OCR text, return.
        // Otherwise recognize text and write it onto the page.
    }

    MuPDF4LLM.SetLayout(true);
    Document doc = Document.Open("document.pdf");
    string md = doc.ToMarkdown(ocrFunction: ExecOcr, forceOcr: true);
    Console.WriteLine(md);

:doc:`OCR an image-only scan </examples/ocrscan/index>` does this with ``PseudoOcr``, which inserts known text and does not call RapidOCR or Tesseract. The result prints ``keepOcrText=False``.


OCR language
------------------------------

.. list-table::
   :header-rows: 1
   :widths: 22 78

   * - Engine
     - ``ocrLanguage`` / ``language``
   * - Tesseract
     - Tesseract language codes. Default ``"eng"``. Join packs with ``"+"``, for example ``"eng+deu"``. The packs must be installed.
   * - RapidOCR
     - Bundled Latin PP-OCRv5 ONNX models. The argument is accepted so the signature matches Tesseract; it does not load extra packs. Latin text, including German ``ä``, can still be read.

:doc:`OCR an image-only scan </examples/ocrscan/index>` passes ``ocrLanguage: "eng+deu"`` on ``ocr-multilingual.pdf``.

.. code-block:: cs

    using MuPDF.NET;

    MuPDF4LLM.SetLayout(true);
    Document doc = Document.Open("multilingual.pdf");
    string md = doc.ToMarkdown(ocrLanguage: "eng+deu");
    Console.WriteLine(md);

    TextPage tp = doc[0].GetTextPageOcr(language: "eng+deu");
    Console.WriteLine(tp.ExtractText());

Ubuntu example:

.. code-block:: bash

    sudo apt install tesseract-ocr-deu tesseract-ocr-fra


How to OCR an image
------------------------------

:meth:`Pixmap.SavePdfOCR` and :meth:`Pixmap.PdfOCR2Bytes` write a 1-page PDF that looks like the pixmap and carries a hidden Tesseract text layer. :meth:`Page.GetText` and :meth:`Page.SearchFor` then work as on a text PDF.

Constraints:

- RGB, ``alpha: false``. Convert the pixmap first if it has alpha.
- Text is hidden, font ``GlyphLessFont`` (metrics close to Courier). The page appearance stays the image; the text layer is for extract and search.
- Style is regular black. Bold, italic, and the original font are not recovered.
- Vector drawings are not recognized. Tesseract sees pixels, not paths.

A scanned PDF follows the same path per page: render to a pixmap, OCR to a 1-page PDF, append with :meth:`Document.InsertPdf`. :doc:`OCR an image-only scan </examples/ocrscan/index>` does this with :meth:`Pixmap.PdfOCR2Bytes` on ``ocr-scan.pdf``.

.. code-block:: cs

    using MuPDF.NET;

    Document doc = new Document();
    foreach (string imgfile in Directory.GetFiles("images"))
    {
        Pixmap pix = new Pixmap(imgfile);
        Document imgpdf = new Document("pdf", pix.PdfOCR2Bytes());
        doc.InsertPdf(imgpdf);
        imgpdf.Close();
    }
    doc.Save("ocr-images.pdf");
    Console.WriteLine($"pageCount={doc.PageCount}");


How to OCR a document page
------------------------------

:meth:`Page.GetTextPageOcr` runs Tesseract on a PDF page. It is much slower than :meth:`Page.GetText`, so call it once and keep the :ref:`TextPage`. Later :meth:`Page.GetText` and :meth:`Page.SearchFor` see the OCR text only when you pass that object as ``textpage:``. Without it, they see the original PDF layer.

.. list-table::
   :header-rows: 1
   :widths: 22 78

   * - ``full``
     - Result
   * - ``false`` (default)
     - Native PDF text is read. Images and unreadable areas are OCR'd. Both are in one :ref:`TextPage`.
   * - ``true``
     - The page is rasterized and that picture is OCR'd. The native layer is not read. Every line is Tesseract, including text that was already selectable.

:doc:`OCR an image-only scan </examples/ocrscan/index>` compares both: ``full: false`` on ``ocr-hybrid.pdf``, ``full: true`` on ``ocr-scan.pdf``.

.. code-block:: cs

    using MuPDF.NET;

    Document doc = Document.Open("scanned.pdf");
    Page page = doc[0];
    TextPage tp = page.GetTextPageOcr(language: "eng", dpi: 300, full: true);
    string text = page.GetText(textpage: tp);
    Console.WriteLine(text);

Optional image filters before Tesseract: :class:`ImageFilterPipeline` on :meth:`Page.GetTextPageOcr`. See :ref:`The_Basics_Extracting_Text` and the Image Filters section in :doc:`/the-basics/index`.


Performance tips
------------------------------

OCR dominates runtime. Limit it:

- Pass ``pages`` so the rest of the file is not OCR'd.
- Leave ``forceOcr`` at ``false`` unless the text layer is untrustworthy.
- Cache the Markdown or text after the first run.
- Keep ``ocrDpi`` / ``dpi`` moderate. A very high value is slower and often no more accurate.
- Call :meth:`Page.GetTextPageOcr` once per page and reuse the :ref:`TextPage`.


See also
------------------------------

- :doc:`OCR an image-only scan </examples/ocrscan/index>` — scan, hybrid text+image, multilingual, custom ``ocrFunction``
- :meth:`Page.GetTextPageOcr`, :meth:`Pixmap.SavePdfOCR`, :meth:`Pixmap.PdfOCR2Bytes`
- :meth:`Document.ToMarkdown`, :meth:`Document.ToJson`, :meth:`Document.ToText`, :meth:`Document.ToChunks`
- :attr:`Utils.RapidOcrAvailable`, :attr:`Utils.TESSDATA_PREFIX`
- :meth:`MuPDF4LLM.SetLayout`, :attr:`MuPDF4LLM.LayoutAvailable`


.. include:: ../footer.rst
