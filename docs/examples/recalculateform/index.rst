.. include:: ../../header.rst

==================================
Recalculate form field appearances
==================================

On ``recalculate-form.pdf``, run ``/AA/C`` JavaScript and rebuild widget appearances so ``Customer.Fullname`` becomes ``John Doe``.

GitHub: `43-RecalculateForm <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/43-RecalculateForm>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

.. _rebuild-widget-appearances-after-javascript-cross-field-calculations:

Rebuild widget appearances after JavaScript cross-field calculations
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

``recalculate-form.pdf`` has first name ``John``, last name ``Doe``, and a read-only ``Customer.Fullname`` that starts empty. Its ``/AA/C`` script concatenates first and last name. :meth:`FormFields.RecalculateForm` fills ``John Doe``. :meth:`Document.RecalculateForm` is the same method on the owning document: it locates fields in the AcroForm ``/CO`` array, runs the calculations, and regenerates widget appearances.

.. code-block:: cs

    /// <summary>Rebuild widget appearances after JavaScript cross-field calculations</summary>
    static void RecalculateForm(string inputPath, string outputPath)
    {
        using (var doc = Document.Open(inputPath))
        using (Page page = doc[0])
        {
            Console.WriteLine("---before---");
            DumpWidgets(page);

            var fields = doc.GetFormFields();
            // RecalculateForm runs /AA/C JavaScript and rebuilds widget appearances.
            // Document.RecalculateForm is the same method on the owning document.
            fields.RecalculateForm();

            Console.WriteLine("---after---");
            DumpWidgets(page);

            doc.Save(outputPath);
        }
    }

API: :meth:`Document.Open`, :meth:`Document.GetFormFields`, :meth:`FormFields.RecalculateForm`, :meth:`Document.Save`.

Page 1 before and after :meth:`FormFields.RecalculateForm`:

.. list-table::
   :header-rows: 1
   :widths: 50 50

   * - Before
     - After
   * - .. image:: ../../images/examples-recalculateform-before.png
          :alt: Customer form with empty Full Name
          :width: 360
     - .. image:: ../../images/examples-recalculateform-after.png
          :alt: Customer form after RecalculateForm fills Full Name with John Doe
          :width: 360


Print each widget name and value
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Print each widget name and value</summary>
    static void DumpWidgets(Page page)
    {
        foreach (Widget w in page.Widgets().OrderBy(w => w.FieldName ?? "", StringComparer.Ordinal))
            Console.WriteLine($"{w.FieldName}={w.FieldValue ?? ""}");
    }

API: :meth:`Page.GetWidgets` (also Widgets), :attr:`Widget.FieldName`, :attr:`Widget.FieldValue`.

``Page.Widgets`` before and after :meth:`FormFields.RecalculateForm`:

.. literalinclude:: formfields.txt
   :language: text
   :start-after: ---before---
   :end-before: ---after---

.. literalinclude:: formfields.txt
   :language: text
   :start-after: ---after---

.. include:: ../../footer.rst
