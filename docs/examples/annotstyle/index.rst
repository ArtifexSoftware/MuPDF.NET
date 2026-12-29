.. include:: ../../header.rst

=============================================
Set colors, border, opacity; clean appearance
=============================================

Set stroke/fill colors, a dashed border, and opacity, then read and clean the appearance stream.

GitHub: `07-AnnotStyle <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/07-AnnotStyle>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

.. _set-stroke-fill-colors-a-dashed-border-and-opacity:

Colors, a dashed border, and transparency
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

A square annotation. Colors are RGB in the range ``0``–``1`` (not 0–255):

* **Stroke** is the border (blue).
* **Fill** is the interior (pale blue).

``SetBorder`` width ``2``, style ``"D"`` (dashed), dashes ``{ 3, 2 }`` means 3 points on, 2 off. ``SetOpacity(0.7f)`` makes the whole annotation 70% opaque (you can see the page through it). :meth:`Annot.SetBlendMode` stores a PDF blend mode (here ``Normal``). :attr:`Annot.RectDelta` is the ``/RD`` inset; for a straight border it is half the border width.

.. code-block:: cs

    /// <summary>Set stroke/fill colors, a dashed border, and opacity</summary>
    static void SetColorsBorderOpacity(Page page)
    {
        Annot box = page.AddRectAnnot(new Rect(200, 72, 320, 160));
        box.SetColors(stroke: new[] { 0f, 0.4f, 0.8f }, fill: new[] { 0.85f, 0.93f, 1f });
        box.SetBorder(width: 2, style: "D", dashes: new[] { 3, 2 });
        box.SetOpacity(0.7f);
        box.SetBlendMode("Normal");
        box.Update();
        Console.WriteLine($"opacity={box.Opacity.ToString("0.##", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"borderWidth={box.BorderWidth.ToString("0.##", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"borderStyle={box.Border.Style}");
        Console.WriteLine($"rectDelta={box.RectDelta}");
        Console.WriteLine($"colorsStroke={FmtArr(box.Colors.Stroke)}");
        Console.WriteLine($"blendMode={box.BlendMode}");
    }

API: :meth:`Page.AddRectAnnot`, :meth:`Annot.SetColors`, :meth:`Annot.SetBorder`, :meth:`Annot.SetOpacity`, :meth:`Annot.SetBlendMode`, :attr:`Annot.Opacity`, :attr:`Annot.Border`, :attr:`Annot.Colors`, :attr:`Annot.RectDelta`, :attr:`Annot.BlendMode`, :meth:`Annot.Update`.

Result:

.. image:: ../../images/examples-annot-square.png
   :alt: Pale blue rectangle with a dashed blue border
   :width: 240

.. literalinclude:: annot.txt
   :language: text
   :lines: 1-6

.. _read-appearance-bbox-matrix-then-clean-the-appearance-stream:

Appearance stream, then CleanContents
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

:attr:`Annot.ApnBBox` / :attr:`Annot.ApnMatrix` are the normal appearance stream's bbox and matrix. :meth:`Annot.SetApnMatrix` writes the matrix (this sample writes the value it just read). :meth:`Annot.CleanContents` tidies that stream, like :meth:`Page.CleanContents` but only for this annotation. :meth:`Annot.GetAPNormal` is the stream text.

.. code-block:: cs

    /// <summary>Read appearance bbox/matrix, then clean the appearance stream</summary>
    static void AppearanceClean(Page page)
    {
        Annot circle = page.AddCircleAnnot(new Rect(72, 72, 160, 160));
        circle.Update();
        Console.WriteLine($"apnBBox={Fmt(circle.ApnBBox)}");
        Console.WriteLine($"apnMatrix={circle.ApnMatrix}");
        circle.SetApnMatrix(circle.ApnMatrix);
        circle.CleanContents();
        Console.WriteLine($"apNormalChars={circle.GetAPNormal().Length}");
    }

API: :attr:`Annot.ApnBBox`, :attr:`Annot.ApnMatrix`, :meth:`Annot.SetApnBBox`, :meth:`Annot.SetApnMatrix`, :meth:`Annot.CleanContents`, :meth:`Annot.GetAPNormal`.

Result:

.. literalinclude:: annot.txt
   :language: text
   :lines: 7-9

.. include:: ../../footer.rst
