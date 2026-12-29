.. include:: ../../header.rst

========================================
Hide an annotation with optional content
========================================

Attach an optional-content group so a viewer can hide the annotation.

GitHub: `07-AnnotOC <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/07-AnnotOC>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

.. _attach-an-optional-content-group-so-a-viewer-can-hide-the-annotation:

Optional content (hide in a viewer)
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

:meth:`Document.AddOcg` creates an optional-content group. :meth:`Annot.SetOC` attaches it to the circle. A supporting viewer can then hide that group. :meth:`Annot.GetOC` returns the xref (``39`` here). This does not need :meth:`Annot.Update`.

.. code-block:: cs

    /// <summary>Attach an optional-content group so a viewer can hide the annotation</summary>
    static void OptionalContent(Document doc, Page page)
    {
        int ocg = doc.AddOcg("harbor");
        Annot circle = page.AddCircleAnnot(new Rect(72, 72, 160, 160));
        circle.Update();
        circle.SetOC(ocg);
        Console.WriteLine($"ocg={ocg}");
        Console.WriteLine($"getOC={circle.GetOC()}");
    }

API: :meth:`Document.AddOcg`, :meth:`Annot.SetOC`, :meth:`Annot.GetOC`, :meth:`Document.SetLayerUIConfig`.

Result:

``ocg=39`` is the group xref; ``getOC=39`` confirms the circle is in it. :meth:`Document.SetLayerUIConfig` with ``PDF_OC_OFF`` hides that group — the circle disappears, the rest of the page stays.

.. list-table::
   :header-rows: 1
   :widths: 50 50

   * - OCG on
     - OCG off
   * - .. image:: ../../images/examples-annot-oc-on.png
          :alt: Circle visible while optional content is on
          :width: 160
     - .. image:: ../../images/examples-annot-oc-off.png
          :alt: Circle hidden after turning the harbor OCG off
          :width: 160

.. literalinclude:: annot.txt
   :language: text

.. include:: ../../footer.rst
