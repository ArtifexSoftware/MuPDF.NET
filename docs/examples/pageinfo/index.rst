.. include:: ../../header.rst

====================================================
Read page boxes, fonts, images, and annotation xrefs
====================================================

Walk each page of ``basic.pdf`` and print boxes, fonts, images, XObjects, and annotation xrefs.

GitHub: `01-PageInfo <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/01-PageInfo>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

.. _read-each-page-s-boxes-fonts-images-xobjects-and-annotation-xrefs:

Read each page's boxes, fonts, images, XObjects, and annotation xrefs
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Read each page's boxes, fonts, images, XObjects, and annotation xrefs</summary>
    static void PageProperties(Document doc)
    {
        for (int i = 0; i < doc.PageCount; i++)
        {
            using Page page = doc[i];
            Console.WriteLine($"doc[{i}].GetLabel() = {page.GetLabel()}");
            Console.WriteLine($"doc[{i}].Xref = {page.Xref}");
            Console.WriteLine($"doc[{i}].Rotation = {page.Rotation}");
            Console.WriteLine($"doc[{i}].Width = {page.Width}");
            Console.WriteLine($"doc[{i}].Height = {page.Height}");
            Console.WriteLine($"doc[{i}].Rect = {page.Rect}");
            Console.WriteLine($"doc[{i}].MediaBox = {page.MediaBox}");
            Console.WriteLine($"doc[{i}].CropBox = {page.CropBox}");
            Console.WriteLine($"doc[{i}].BleedBox = {page.BleedBox}");
            Console.WriteLine($"doc[{i}].TrimBox = {page.TrimBox}");
            Console.WriteLine($"doc[{i}].ArtBox = {page.ArtBox}");

            List<(int xref, string ext, string type, string baseName, string name, string encoding, int? referencer)> fonts =
                doc.GetPageFonts(i);
            Console.WriteLine($"doc.GetPageFonts({i}).Count = {fonts.Count}");
            foreach (var font in fonts)
                Console.WriteLine($"  xref={font.xref} ext={font.ext} type={font.type} baseName={font.baseName} name={font.name} encoding={font.encoding}");

            List<Entry> images = doc.GetPageImages(i);
            Console.WriteLine($"doc.GetPageImages({i}).Count = {images.Count}");
            foreach (Entry img in images)
                Console.WriteLine($"  xref={img.Xref} name={img.Name} width={img.Width} height={img.Height} bpc={img.Bpc} cs={img.CsName}");

            List<Dictionary<string, object>> xobjects = doc.GetPageXobjects(i);
            Console.WriteLine($"doc.GetPageXobjects({i}).Count = {xobjects.Count}");
            foreach (Dictionary<string, object> xo in xobjects)
            {
                foreach (var kv in xo)
                    Console.WriteLine($"  {kv.Key} = {kv.Value}");
            }

            List<(int xref, AnnotationType type, string id)> annots = doc.GetPageAnnotXrefs(i);
            Console.WriteLine($"doc.GetPageAnnotXrefs({i}).Count = {annots.Count}");
            foreach (var annot in annots)
                Console.WriteLine($"  xref={annot.xref} type={annot.type} id={annot.id}");
        }
    }

API: :meth:`Document.LoadPage`, :meth:`Page.GetLabel`, :attr:`Page.Xref`, :attr:`Page.Rotation`, :attr:`Page.Rect`, :attr:`Page.MediaBox`, :attr:`Page.CropBox`, :attr:`Page.BleedBox`, :attr:`Page.TrimBox`, :attr:`Page.ArtBox`, :meth:`Document.GetPageFonts`, :meth:`Document.GetPageImages`, :meth:`Document.GetPageXobjects`, :meth:`Page.GetAnnotXrefs`.

Result:

.. raw:: html

   <details class="example-result">
   <summary>Show result</summary>

.. literalinclude:: document-info.txt
   :language: text

.. raw:: html

   </details>

.. include:: ../../footer.rst
