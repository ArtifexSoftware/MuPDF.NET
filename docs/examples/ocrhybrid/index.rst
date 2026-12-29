.. include:: ../../header.rst

============================================
OCR native text and a scanned image together
============================================

``GetText`` keeps native lines on ``ocr-hybrid.pdf``. :meth:`Page.GetTextPageOcr` (``full: false``) adds OCR of the scanned slip in one string.

GitHub: `36-OcrHybrid <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/36-OcrHybrid>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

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
   :lines: 1-8

.. _ocr-native-text-and-scanned-image-text-together:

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

.. raw:: html

   <details class="example-result">
   <summary>Show result</summary>

.. literalinclude:: ocr.txt
   :language: text
   :lines: 10-34

.. raw:: html

   </details>

Text written to ``ocr-hybrid-together.txt``:

.. raw:: html

   <details class="example-result">
   <summary>Show result</summary>

.. literalinclude:: ocr-hybrid-together.txt
   :language: text

.. raw:: html

   </details>

.. include:: ../../footer.rst
