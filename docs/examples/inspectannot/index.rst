.. include:: ../../header.rst

======================================
Read type, Rect, Bounds; walk the list
======================================

Read an annotation's type, ``Rect`` vs ``Bounds`` (including StrikeOut fallback), and walk ``FirstAnnot`` / ``Next``.

GitHub: `07-InspectAnnot <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/07-InspectAnnot>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

.. _read-annotation-type-rect-and-visual-bounds:

What type it is, and Rect versus Bounds
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

``AddCircleAnnot`` returns an :ref:`Annot`. ``Type.Name`` is the PDF type string (``Circle``).

An annotation has **two rectangles**:

* :attr:`Annot.Rect` is the box stored in the PDF (``/Rect``). It is the rectangle you passed in, and the rectangle :meth:`Annot.SetRect` writes.
* :attr:`Annot.Bounds` is the box MuPDF computes for the ink you actually see. A border makes it a little larger than ``Rect``.

Here ``Rect`` is exactly ``72,72,160,160``. ``Bounds`` is ``71,71,161,161`` — one point out on each side.

.. code-block:: cs

    /// <summary>Read the type name and the two rectangles</summary>
    static void InspectTypeRectBounds(Page page)
    {
        Annot circle = page.AddCircleAnnot(new Rect(72, 72, 160, 160));
        circle.Update();
        Console.WriteLine($"type={circle.Type.Name}");
        Console.WriteLine($"rect={Fmt(circle.Rect)}");
        Console.WriteLine($"bounds={Fmt(circle.Bounds)}");
        Console.WriteLine($"xref={circle.Xref}");
        Console.WriteLine($"parentPage={circle.Parent.Number}");
    }

API: :meth:`Page.AddCircleAnnot`, :attr:`Annot.Type`, :attr:`Annot.Rect`, :attr:`Annot.Bounds`, :attr:`Annot.Xref`, :attr:`Annot.Parent`, :meth:`Annot.Update`.

Result:

.. image:: ../../images/examples-annot-circle.png
   :alt: Circle annotation
   :width: 160

.. literalinclude:: annot.txt
   :language: text
   :lines: 1-5

.. _strikeout-has-no-rect-rect-falls-back-to-bounds:

Strike-through: Rect falls back to Bounds
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

``SearchFor("NORTH PIER")`` finds the text. ``AddStrikeoutAnnot`` draws a strike-through over that hit.

A strike-through is stored as **quads** (the four corners of each struck word), not as a ``/Rect``. Reading :attr:`Annot.Rect` would fail if the library insisted on ``/Rect``.

:attr:`Annot.RectFallback` is ``true`` by default: when ``/Rect`` is missing, ``Rect`` returns :attr:`Annot.Bounds` instead. That is why ``strikeRect`` and ``strikeBounds`` print the **same** numbers. Set ``Annot.RectFallback = false`` if you would rather get an exception.

.. code-block:: cs

    /// <summary>StrikeOut has no /Rect; Rect falls back to Bounds</summary>
    static void StrikeOutRectVsBounds(Page page)
    {
        var hits = page.SearchFor("NORTH PIER");
        Annot strike = page.AddStrikeoutAnnot(hits[0].Rect);
        strike.Update();
        Console.WriteLine($"rectFallback={Annot.RectFallback}");
        Console.WriteLine($"strikeRect={Fmt(strike.Rect)}");
        Console.WriteLine($"strikeBounds={Fmt(strike.Bounds)}");
    }

API: :meth:`Page.SearchFor`, :meth:`Page.AddStrikeoutAnnot`, :attr:`Annot.RectFallback`, :attr:`Annot.Rect`, :attr:`Annot.Bounds`.

Result:

.. image:: ../../images/examples-annot-strikeout.png
   :alt: NORTH PIER with a red strike-through
   :width: 240

.. literalinclude:: annot.txt
   :language: text
   :lines: 6-8

.. _walk-annotations-with-firstannot-and-next:

Walk every annotation on the page
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

:attr:`Page.FirstAnnot` is the first annotation on the page. :attr:`Annot.Next` is the next one. This loop lists them in the order they were added. The reply from the earlier step is gone, so you get ten types:

``Circle``, ``Square``, ``Stamp``, ``Line``, ``StrikeOut``, ``Text`` (Berth 4), ``Text`` (Inspect the crane rail), ``FreeText``, ``Polygon``, ``FileAttachment``.

``Page.Annots()`` returns the same list if you prefer ``foreach``.

.. code-block:: cs

    /// <summary>Walk annotations with FirstAnnot and Next</summary>
    static void WalkAnnots(Page page)
    {
        var names = new List<string>();
        for (Annot a = page.FirstAnnot; a != null; a = a.Next)
            names.Add(a.Type.Name);
        Console.WriteLine($"annots={string.Join(",", names)}");
        Console.WriteLine($"annotCount={names.Count}");
    }

API: :attr:`Page.FirstAnnot`, :attr:`Annot.Next`, :attr:`Annot.Type`.

Result:

.. image:: ../../images/examples-annot.png
   :alt: Finished page with every remaining annotation
   :width: 360

.. literalinclude:: annot.txt
   :language: text
   :lines: 9-10

.. include:: ../../footer.rst
