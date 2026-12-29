.. include:: ../../header.rst

================================
Move, rotate, line ends, polygon
================================

Move and rotate a stamp, set line-end arrows, and read polygon vertices.

GitHub: `07-AnnotGeometry <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/07-AnnotGeometry>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

.. _move-an-annotation-with-setrect-and-rotate-it:

Move a stamp and rotate it
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

``AddStampAnnot`` places a standard stamp icon (``stamp: 0`` is the first built-in stamp, **APPROVED**). :meth:`Annot.SetRect` moves and resizes it. :meth:`Annot.SetRotation` stores 30 degrees on the annotation.

After rotation, the stored ``Rect`` grows. A rotated stamp still needs an axis-aligned rectangle in the PDF, so ``rectAfter`` is taller and a little wider than the box you passed to ``SetRect``.

.. code-block:: cs

    /// <summary>Move an annotation with SetRect and rotate it</summary>
    static void SetRectAndRotation(Page page)
    {
        Annot stamp = page.AddStampAnnot(new Rect(360, 72, 460, 132), stamp: 0);
        stamp.SetRect(new Rect(360, 80, 460, 140));
        stamp.SetRotation(30);
        stamp.Update();
        Console.WriteLine($"rotation={stamp.Rotation}");
        Console.WriteLine($"rectAfter={Fmt(stamp.Rect)}");
    }

API: :meth:`Page.AddStampAnnot`, :meth:`Annot.SetRect`, :meth:`Annot.SetRotation`, :attr:`Annot.Rotation`.

Result:

.. image:: ../../images/examples-annot-stamp.png
   :alt: Red APPROVED stamp
   :width: 220

.. literalinclude:: annot.txt
   :language: text
   :lines: 1-2

.. _set-line-end-symbols-on-a-line-annotation:

Arrows on a line
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

``AddLineAnnot`` draws a line between two points. :meth:`Annot.SetLineEnds` puts a symbol at each end. Here the start is a **closed arrow** (filled triangle) and the end is an **open arrow**.

:attr:`Annot.LineEnds` prints the enum numbers: ``5`` is closed arrow, ``4`` is open arrow. :attr:`Annot.Line` is the two endpoints. :meth:`Annot.SetLine` writes them.

.. code-block:: cs

    /// <summary>Set line-end symbols on a Line annotation</summary>
    static void SetLineEnds(Page page)
    {
        Annot line = page.AddLineAnnot(new Point(72, 200), new Point(280, 200));
        line.SetLineEnds(PdfLineEnding.PDF_ANNOT_LE_CLOSED_ARROW, PdfLineEnding.PDF_ANNOT_LE_OPEN_ARROW);
        line.Update();
        var ends = line.LineEnds;
        var (p1, p2) = line.Line;
        Console.WriteLine($"lineEnds={ends?.start},{ends?.end}");
        Console.WriteLine($"line={Fmt(p1)},{Fmt(p2)}");
    }

API: :meth:`Page.AddLineAnnot`, :meth:`Annot.SetLineEnds`, :attr:`Annot.LineEnds`, :attr:`Annot.Line`, :meth:`Annot.SetLine`.

Result:

.. image:: ../../images/examples-annot-line.png
   :alt: Red line with a closed arrow on the left and an open arrow on the right
   :width: 320

.. literalinclude:: annot.txt
   :language: text
   :lines: 3-4

.. _set-polygon-vertices-and-read-them-back:

Polygon vertices and a name
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

A polygon is defined by its corner points. :attr:`Annot.Vertices` is that list. :meth:`Annot.SetName` stores ``/Name`` (icon name on a sticky note; a label here).

.. code-block:: cs

    /// <summary>Set polygon vertices and read them back</summary>
    static void PolygonVertices(Page page)
    {
        var points = new[]
        {
            new Point(330, 380),
            new Point(460, 380),
            new Point(395, 460),
        };
        Annot poly = page.AddPolygonAnnot(points);
        poly.SetVertices(points);
        poly.SetColors(stroke: new[] { 0.2f, 0.5f, 0.2f }, fill: new[] { 0.85f, 0.95f, 0.85f });
        poly.SetName("harbor-triangle");
        poly.Update();
        Console.WriteLine($"vertexCount={poly.Vertices.Count}");
        Console.WriteLine($"vertex0={Fmt(poly.Vertices[0])}");
        Console.WriteLine($"name={poly.GetName()}");
    }

API: :meth:`Page.AddPolygonAnnot`, :attr:`Annot.Vertices`, :meth:`Annot.SetVertices`, :meth:`Annot.SetName`, :meth:`Annot.GetName`.

Result:

.. image:: ../../images/examples-annot-polygon.png
   :alt: Green filled triangle polygon
   :width: 200

.. literalinclude:: annot.txt
   :language: text
   :lines: 5-7

.. include:: ../../footer.rst
