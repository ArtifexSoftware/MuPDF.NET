.. include:: ../../header.rst

===============================
List AcroForm widgets on a page
===============================

List AcroForm widgets on page 1 (field name, type, value).

GitHub: `08-FormWidgets <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/08-FormWidgets>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

``widgets.pdf`` is a one-page form with text, checkbox, radio, combo, and list fields. ``Widgets()`` walks page 0. Rows are ``FieldName``, ``FieldTypeString``, ``FieldValue``, sorted by name.

To **list the AcroForm document-wide** (names, types, CSV) and **recalculate JavaScript form fields**, see :doc:`List AcroForm fields </examples/listformfields/index>`. To **extract field names and values as a dictionary**, see :doc:`Extract form field names and values </examples/getkeyvalues/index>`. To **flatten fields into page content**, see :doc:`Bake annotations and form fields into the page </examples/bake/index>`.

.. code-block:: cs

    /// <summary>List AcroForm widgets on page 1 (name, type, value)</summary>
    static void FormWidgets(string inputPath)
    {
        using (var doc = Document.Open(inputPath))
        using (Page page = doc[0])
        {
            // Widgets() walks the page's form fields.
            var widgets = page.Widgets().ToList();
            Console.WriteLine($"widgetCount={widgets.Count}");

            foreach (Widget w in widgets.OrderBy(w => w.FieldName ?? "", StringComparer.Ordinal))
            {
                // FieldTypeString is human-readable (Text, CheckBox, …).
                Console.WriteLine($"{w.FieldName}\t{w.FieldTypeString}\t{w.FieldValue}");
            }
        }
    }

API: :meth:`Document.Open`, :meth:`Page.GetWidgets` (also Widgets), :attr:`Widget.FieldName`, :attr:`Widget.FieldTypeString`, :attr:`Widget.FieldValue`.

Result of ``page.Widgets()``:

.. literalinclude:: widgets.txt
   :language: text

Result of ``widgets.pdf`` (page 1 rendered at 2×):

.. image:: ../../images/examples-widgets.png
   :alt: widgets.pdf page 1 with filled AcroForm fields
   :width: 420


.. include:: ../../footer.rst
