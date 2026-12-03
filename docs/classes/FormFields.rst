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

   .. attribute:: Fields

      Dictionary of all form fields. Key is the fully qualified field name. Value is a dictionary of properties, widgets, and diagnosis.

   .. attribute:: CountFlatRbgs

      Number of flat radio-button groups found in the PDF.

   .. attribute:: CountFlatFields

      Number of flat form fields found in the PDF.

   .. attribute:: CountFieldWidgets

      Number of combined field-widgets found in the PDF.

   .. method:: FieldNames()

      Return a sorted list of all form field names.

      Example::

        var fields = doc.GetFormFields();
        foreach (string name in fields.FieldNames())
            Console.WriteLine(name);

   .. method:: FieldInfo(string name)

      Return the field dictionary for *name*, or ``null`` if the name is unknown.

      Example::

        var info = fields.FieldInfo("Person.MaritalStatus");
        Console.WriteLine(info["value"]);

   .. method:: ListValidTerminalFields()

      Return terminal fields whose values can be changed (not signatures or push buttons).

   .. method:: SetValue(string fieldName, object value, bool recalculate: false)

      Set the value of a terminal field and refresh widgets.

      Example::

        var fields = doc.GetFormFields();
        fields.SetValue("Person.MaritalStatus", "single");
        Console.WriteLine(fields.FieldInfo("Person.MaritalStatus")["value"]);

   .. method:: ToCsv(string file: null)

      Export valid terminal fields as CSV. When *file* is set, write that path and also return the CSV text.

   .. method:: FromCsv(string filepath, bool recalculate: true)

      Import field values from a CSV file produced by :meth:`ToCsv`.

   .. method:: ToJson(string file: null)

      Export fields as JSON.

   .. method:: FromJson(string jsonStr, bool recalculate: true)

      Import field values from JSON produced by :meth:`ToJson`.

   .. method:: ToDicts()

      Export valid terminal fields as a list of dictionaries.

   .. method:: FromDicts(IEnumerable dicts, bool recalculate: true)

      Import field values from dictionaries produced by :meth:`ToDicts`.

   .. method:: RepairFieldWidget(string fieldName)

      Split a combined field-widget into a parent field dictionary and a child widget. Returns ``true`` if the PDF was changed.

      If this object was created with ``repair: true``, field-widgets are already repaired. Call :meth:`Refresh` afterwards.

   .. method:: RepairFlatRbg(string fieldName)

      Convert a flat radio-button group into the standard parent-child structure. Returns ``true`` if the PDF was changed.

      If this object was created with ``repair: true``, flat radio groups are already repaired. Call :meth:`Refresh` afterwards.

   .. method:: RepairFlatField(string fieldName)

      Convert a flat form field into the standard parent-child structure. Returns ``true`` if the PDF was changed.

      If this object was created with ``repair: true``, flat fields are already repaired. Call :meth:`Refresh` afterwards.

   .. method:: Refresh()

      Rebuild the field model from the current PDF. Call this after :meth:`RepairFieldWidget`, :meth:`RepairFlatRbg`, or :meth:`RepairFlatField`.

.. include:: ../footer.rst
