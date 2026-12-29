.. include:: ../../header.rst

=======================================
Convert an image (or other file) to PDF
=======================================

Open any supported file as a :ref:`Document` and write PDF bytes with :meth:`Document.ConvertToPdf` (also ``Convert2Pdf``).

GitHub: `50-ConvertToPdf <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/50-ConvertToPdf>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

``image-to-pdf.png`` is the same 480×320 postcard as :doc:`Wrap an image as a one-page PDF </examples/imagetopdf/index>`. :meth:`ConvertToPdf` uses the *mutool convert* path (here 360×240 points). Image **transparency is ignored**. When you need alpha, use :meth:`Page.InsertImage` instead; this method is the faster default for opaque images, XPS, EPUB, and similar.

.. _convert-an-image-to-pdf-with-converttopdf:

Convert an image to PDF with ConvertToPdf
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Convert an image to PDF with ConvertToPdf</summary>
    static void ConvertAnImageToPdf(string imagePath, string outputPath)
    {
        using (var src = Document.Open(imagePath))
        {
            byte[] pdf = src.ConvertToPdf();
            File.WriteAllBytes(outputPath, pdf);

            using (var doc = Document.Open(pdf, "pdf"))
            using (Page page = doc[0])
            {
                Console.WriteLine($"isPdf={doc.IsPdf}");
                Console.WriteLine($"pageCount={doc.PageCount}");
                Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
                    $"width={page.Rect.Width:0.##}"));
                Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
                    $"height={page.Rect.Height:0.##}"));
                Console.WriteLine($"bytes={pdf.Length}");
            }
        }
    }

API: :meth:`Document.ConvertToPdf`.

Result:

.. literalinclude:: convert-to-pdf.txt
   :language: text

Result of ``page.png`` (converted page at 2×):

.. image:: ../../images/examples-converttopdf.png
   :alt: ConvertToPdf page from image-to-pdf.png rendered at 2×
   :width: 360


.. include:: ../../footer.rst
