.. include:: ../../header.rst

====================================
Extract FreeText and render a pixmap
====================================

Read FreeText from an annotation and render one annotation to a pixmap.

GitHub: `07-AnnotText <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/07-AnnotText>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

.. _extract-freetext-and-render-one-annotation-to-a-pixmap:

Read FreeText, and render one annotation as an image
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

FreeText is **visible text on the page**, not a sticky-note icon. :meth:`Annot.GetText`, :meth:`Annot.GetTextbox`, and :meth:`Annot.GetTextPage` all read that string back. :meth:`Annot.SetLanguage` stores a language tag (here ``en``).

:meth:`Annot.GetPixmap` renders **only that annotation**, not the whole page. The sample takes the circle from earlier and saves it as a PNG (180×180 at 2× zoom).

.. code-block:: cs

    /// <summary>Extract FreeText and render one annotation to a pixmap</summary>
    static void GetTextAndPixmap(Page page, string annotPngPath)
    {
        Annot free = page.AddFreeTextAnnot(
            new Rect(72, 380, 280, 430),
            "Keep this copy with the noon report.",
            fontSize: 11,
            fontName: "Helv");
        free.SetLanguage("en");
        free.Update();
        Console.WriteLine($"freeText={free.GetText()?.Trim()}");
        Console.WriteLine($"textbox={free.GetTextbox(free.Rect)?.Trim()}");
        using (TextPage tp = free.GetTextPage())
            Console.WriteLine($"textPage={tp.ExtractText()?.Trim()}");
        Console.WriteLine($"language={free.Language}");

        Annot circle = page.AddCircleAnnot(new Rect(72, 72, 160, 160));
        circle.Update();
        using Pixmap pix = circle.GetPixmap(matrix: new Matrix(2, 2));
        pix.Save(annotPngPath);
        Console.WriteLine($"annotPixmap={pix.Width}x{pix.Height}");
    }

API: :meth:`Page.AddFreeTextAnnot`, :meth:`Annot.GetText`, :meth:`Annot.GetTextbox`, :meth:`Annot.GetTextPage`, :meth:`Annot.SetLanguage`, :attr:`Annot.Language`, :meth:`Annot.GetPixmap`.

Result:

.. image:: ../../images/examples-annot-freetext.png
   :alt: FreeText Keep this copy with the noon report
   :width: 360

.. image:: ../../images/examples-annot-circle.png
   :alt: Circle annotation rendered with Annot.GetPixmap
   :width: 120

.. literalinclude:: annot.txt
   :language: text

.. include:: ../../footer.rst
