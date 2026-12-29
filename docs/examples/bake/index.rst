.. include:: ../../header.rst

==============================================
Bake annotations and form fields into the page
==============================================

Convert annotations and widgets into ordinary page content with :meth:`Document.Bake`. The drawing stays; the interactive objects do not.

GitHub: `48-Bake <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/48-Bake>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

Baking **widgets** also means the file is no longer a Form PDF. Underlying annotation data (comments, attached files, popups) is discarded.

To **add** annotations without baking them, see :doc:`Add a note, rectangle, and redaction </examples/addredact/index>`. To **list form fields**, see :doc:`List AcroForm fields </examples/listformfields/index>`.

.. _bake-a-circle-annotation-into-page-content:

Bake a circle annotation into page content
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

A red circle is a real annotation until :meth:`Bake` with ``annots: true``. :meth:`HasAnnots` then returns false, but the circle is still painted as page content.

.. code-block:: cs

    /// <summary>Bake a circle annotation into page content</summary>
    static void BakeACircleAnnot(string outputPath)
    {
        using (var doc = Document.Open())
        {
            using (Page page = doc.NewPage(width: 300, height: 220))
            {
                Annot circle = page.AddCircleAnnot(new Rect(72, 72, 160, 160));
                circle.SetColors(stroke: new[] { 1f, 0f, 0f });
                circle.Update();
            }

            Console.WriteLine($"before hasAnnots={doc.HasAnnots()} annots={AnnotCount(doc)}");
            doc.Bake(annots: true, widgets: false);
            Console.WriteLine($"after hasAnnots={doc.HasAnnots()} annots={AnnotCount(doc)}");
            doc.Save(outputPath);
        }
    }

API: :meth:`Document.Bake`, :meth:`Document.HasAnnots`, :meth:`Page.AddCircleAnnot`.

Result:

.. literalinclude:: bake.txt
   :language: text
   :lines: 1-2

Result of ``baked-annot.png`` (after bake, at 2×):

.. image:: ../../images/examples-bake.png
   :alt: Baked circle annotation rendered at 2×
   :width: 300

.. _bake-form-widgets-so-the-pdf-is-no-longer-a-form:

Bake form widgets so the PDF is no longer a form
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

``widgets.pdf`` is the same AcroForm fixture as the form-field samples. :meth:`Bake` with ``widgets: true`` flattens fields into page content.

.. code-block:: cs

    /// <summary>Bake form widgets so the PDF is no longer a form</summary>
    static void BakeFormWidgets(string inputPath, string outputPath)
    {
        using (var doc = Document.Open(inputPath))
        {
            Console.WriteLine($"before isFormPdf={doc.IsFormPdf} widgets={WidgetCount(doc)}");
            doc.Bake(annots: false, widgets: true);
            Console.WriteLine($"after isFormPdf={doc.IsFormPdf} widgets={WidgetCount(doc)}");
            doc.Save(outputPath);
        }
    }

API: :meth:`Document.Bake`, :attr:`Document.IsFormPdf`, :attr:`Page.FirstWidget`.

Result:

.. literalinclude:: bake.txt
   :language: text
   :lines: 3-4

Result of ``baked-widgets.png`` (after bake, at 2×). Field values remain as page content:

.. image:: ../../images/examples-bake-widgets.png
   :alt: widgets.pdf after Bake flattened the AcroForm fields
   :width: 420


.. include:: ../../footer.rst
