.. include:: ../header.rst

.. _FormFields:

================
FormFields
================

|pdf_only_class|

This class is an integrated synopsis of all form fields and widgets in a Form PDF. Create it with :meth:`Document.GetFormFields`.

============================================= =========================================================
**Method / Attribute**                        **Short Description**
============================================= =========================================================
:meth:`FormFields.FieldInfo`                  Detailed information about a form field
:meth:`FormFields.FieldNames`                 Sorted list of all field node names
:meth:`FormFields.ListValidTerminalFields`    Valid terminal fields whose values can be changed
:meth:`FormFields.SetValue`                   Set the value of a form field
:meth:`FormFields.RecalculateForm`            Recalculate fields with /AA/C JavaScript
:meth:`FormFields.ToCsv`                      Export form fields to CSV
:meth:`FormFields.FromCsv`                    Import form field values from a CSV file
:meth:`FormFields.ToDicts`                    Export form fields to a list of dictionaries
:meth:`FormFields.FromDicts`                  Import form field values from dictionaries
:meth:`FormFields.ToJson`                     Export form fields to JSON
:meth:`FormFields.FromJson`                   Import form field values from JSON
:meth:`FormFields.RepairFieldWidget`          Convert a field-widget to parent-child format
:meth:`FormFields.RepairFlatRbg`              Convert a flat radio group to parent-child format
:meth:`FormFields.RepairFlatField`            Convert a flat form field to parent-child format
:meth:`FormFields.Refresh`                    Rebuild the synopsis from the PDF
:attr:`FormFields.Doc`                        Owning document
:attr:`FormFields.Fields`                     Dictionary of all form fields
:attr:`FormFields.CountFieldWidgets`          Number of field-widgets
:attr:`FormFields.CountFlatRbgs`              Number of flat radio-button groups
:attr:`FormFields.CountFlatFields`            Number of flat form fields
============================================= =========================================================


**Class API**

.. class:: FormFields

   .. method:: FormFields(Document doc, bool repair: false, bool verbose: false)

      Create a ``FormFields`` object. Prefer :meth:`Document.GetFormFields`.
      The constructor scans page ``/Annots`` for widgets and the ``/AcroForm`` dictionary for field definitions, then integrates both. Structure problems that often occur in PDF forms are detected and repaired when ``repair`` is ``true``.

   .. attribute:: Doc

      The owning :ref:`Document`.

      Example: :ref:`Read FormFields counts and the owning document <read-formfields-counts-and-the-owning-document>`.

   .. attribute:: Fields

      Dictionary of all form fields. Key is the fully qualified field name. Value is a dictionary of properties, widgets, and diagnosis.

      Example: :ref:`Read FormFields counts and the owning document <read-formfields-counts-and-the-owning-document>`.

   .. attribute:: CountFlatRbgs

      Number of flat radio-button groups found in the PDF.

      Example: :ref:`Read FormFields counts and the owning document <read-formfields-counts-and-the-owning-document>`.

   .. attribute:: CountFlatFields

      Number of flat form fields found in the PDF.

      Example: :ref:`Read FormFields counts and the owning document <read-formfields-counts-and-the-owning-document>`.

   .. attribute:: CountFieldWidgets

      Number of combined field-widgets found in the PDF.

      Example: :ref:`Read FormFields counts and the owning document <read-formfields-counts-and-the-owning-document>`.

   .. method:: FieldNames()

      Return a sorted list of all form field names.

      Example::

        var fields = doc.GetFormFields();
        foreach (string name in fields.FieldNames())
            Console.WriteLine(name);

      Example: :ref:`List every AcroForm field name, type, and value <list-every-acroform-field-name-type-and-value>`.

   .. method:: FieldInfo(string name)

      Return the field dictionary for *name*, or ``null`` if the name is unknown.

      Example::

        var info = fields.FieldInfo("Person.MaritalStatus");
        Console.WriteLine(info["value"]);

      Example: :ref:`List every AcroForm field name, type, and value <list-every-acroform-field-name-type-and-value>`.

   .. method:: ListValidTerminalFields()

      Return terminal fields whose values can be changed (not signatures or push buttons).

      Example: :ref:`List terminal fields whose values can be changed <list-terminal-fields-whose-values-can-be-changed>`.

   .. method:: SetValue(string fieldName, object value, bool recalculate: false)

      Set the value of a terminal field and refresh widgets.

      :arg string fieldName: name of the terminal field.
      :arg object value: new value, compatible with the field type and with its choices when applicable.
      :arg bool recalculate: If `true`, recalculate all form fields after setting the value. Default is `false`. Recalculation is needed only once after all desired changes; pass `true` on the last call, or execute :meth:`FormFields.RecalculateForm` / :meth:`Document.RecalculateForm` afterwards.

      Example::

        var fields = doc.GetFormFields();
        fields.SetValue("Person.MaritalStatus", "single");
        Console.WriteLine(fields.FieldInfo("Person.MaritalStatus")["value"]);

      Example: :ref:`Set one terminal field value <set-one-terminal-field-value>`.

   .. method:: RecalculateForm()

      Recalculate form fields that have ``/AA/C`` JavaScript and rebuild widget appearance streams.

      This method calls :meth:`Document.RecalculateForm` on the owning document. Use either API: they locate widgets of fields in the AcroForm ``/CO`` array, remove existing appearances, run the calculations, and regenerate widget appearance streams.

      Example::

        var fields = doc.GetFormFields();
        fields.RecalculateForm();
        // same as: doc.RecalculateForm();

      Example: :ref:`Rebuild widget appearances after JavaScript cross-field calculations <rebuild-widget-appearances-after-javascript-cross-field-calculations>`.

   .. method:: ToCsv(string file: null)

      Export valid terminal fields as CSV. When *file* is set, write that path and also return the CSV text.

      Example: :ref:`Export editable fields as CSV <export-editable-fields-as-csv>`.

   .. method:: FromCsv(string filepath, bool recalculate: true)

      Import field values from a CSV file produced by :meth:`ToCsv`.

      Example: :ref:`Import a field value from a CSV file <import-a-field-value-from-a-csv-file>`.

   .. method:: ToJson(string file: null)

      Export fields as JSON.

      Example: :ref:`Export editable fields as JSON <export-editable-fields-as-json>`.

   .. method:: FromJson(string jsonStr, bool recalculate: true)

      Import field values from JSON produced by :meth:`ToJson`.

      Example: :ref:`Import a field value from JSON <import-a-field-value-from-json>`.

   .. method:: ToDicts()

      Export valid terminal fields as a list of dictionaries.

      Example: :ref:`Export fields to dictionaries, then import a new value <export-fields-to-dictionaries-then-import-a-new-value>`.

   .. method:: FromDicts(IEnumerable dicts, bool recalculate: true)

      Import field values from dictionaries produced by :meth:`ToDicts`.

      Example: :ref:`Export fields to dictionaries, then import a new value <export-fields-to-dictionaries-then-import-a-new-value>`.

   .. method:: RepairFieldWidget(string fieldName)

      Split a combined field-widget into a parent field dictionary and a child widget. Returns ``true`` if the PDF was changed.

      If this object was created with ``repair: true``, field-widgets are already repaired. Call :meth:`Refresh` afterwards.

      Example: :ref:`Repair flat field structure, then rebuild the synopsis <repair-flat-field-structure-then-rebuild-the-synopsis>`.

   .. method:: RepairFlatRbg(string fieldName)

      Convert a flat radio-button group into the standard parent-child structure. Returns ``true`` if the PDF was changed.

      If this object was created with ``repair: true``, flat radio groups are already repaired. Call :meth:`Refresh` afterwards.

      Example: :ref:`Repair flat field structure, then rebuild the synopsis <repair-flat-field-structure-then-rebuild-the-synopsis>`.

   .. method:: RepairFlatField(string fieldName)

      Convert a flat form field into the standard parent-child structure. Returns ``true`` if the PDF was changed.

      If this object was created with ``repair: true``, flat fields are already repaired. Call :meth:`Refresh` afterwards.

      Example: :ref:`Repair flat field structure, then rebuild the synopsis <repair-flat-field-structure-then-rebuild-the-synopsis>`.

   .. method:: Refresh()

      Rebuild the field model from the current PDF. Call this after :meth:`RepairFieldWidget`, :meth:`RepairFlatRbg`, :meth:`RepairFlatField`, :meth:`SetValue`, or :meth:`RecalculateForm`.

      Example: :ref:`Repair flat field structure, then rebuild the synopsis <repair-flat-field-structure-then-rebuild-the-synopsis>`.

.. include:: ../footer.rst
