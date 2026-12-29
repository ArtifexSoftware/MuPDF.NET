.. include:: ../../header.rst

==============================
List AcroForm fields
==============================

List document-wide AcroForm fields on ``widgets.pdf`` (``GetFormFields``): counts, names/types/values, terminal fields, and repair. To **flatten fields into page content**, see :doc:`Bake annotations and form fields into the page </examples/bake/index>`.

GitHub: `43-ListFormFields <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/43-ListFormFields>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

``widgets.pdf`` (page 1 at 2×):

.. image:: ../../images/examples-formfields.png
   :alt: widgets.pdf page 1 with AcroForm fields
   :width: 420

.. _read-formfields-counts-and-the-owning-document:

Read FormFields counts and the owning document
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Read FormFields counts and the owning document</summary>
    static void FieldCounts(FormFields fields)
    {
        Console.WriteLine($"fields.Doc.PageCount = {fields.Doc.PageCount}");
        Console.WriteLine($"fields.Fields.Count = {fields.Fields.Count}");
        Console.WriteLine($"fields.CountFlatRbgs = {fields.CountFlatRbgs}");
        Console.WriteLine($"fields.CountFlatFields = {fields.CountFlatFields}");
        Console.WriteLine($"fields.CountFieldWidgets = {fields.CountFieldWidgets}");
    }

API: :attr:`FormFields.Doc`, :attr:`FormFields.Fields`, :attr:`FormFields.CountFlatRbgs`, :attr:`FormFields.CountFlatFields`, :attr:`FormFields.CountFieldWidgets`.

Result:

.. literalinclude:: formfields.txt
   :language: text
   :lines: 1-5

.. _list-every-acroform-field-name-type-and-value:

List every AcroForm field name, type, and value
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>List every AcroForm field name, type, and value</summary>
    static void ListFields(FormFields fields)
    {
        foreach (string name in fields.FieldNames())
        {
            var info = fields.FieldInfo(name);
            Console.WriteLine($"{name} {info["type"]} {info["value"]}");
        }
    }

API: :meth:`FormFields.FieldNames`, :meth:`FormFields.FieldInfo`.

Result:

.. literalinclude:: formfields.txt
   :language: text
   :lines: 6-12

.. _list-terminal-fields-whose-values-can-be-changed:

List terminal fields whose values can be changed
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>List terminal fields whose values can be changed</summary>
    static void ListTerminalFields(FormFields fields)
    {
        var terminal = fields.ListValidTerminalFields();
        Console.WriteLine($"terminalCount={terminal.Count}");
        foreach (var item in terminal.OrderBy(t => Convert.ToString(t["name"]), StringComparer.Ordinal))
            Console.WriteLine($"{item["name"]} {item["type"]} {item["value"]}");
    }

API: :meth:`FormFields.ListValidTerminalFields`.

Result:

.. literalinclude:: formfields.txt
   :language: text
   :lines: 13-20

.. _repair-flat-field-structure-then-rebuild-the-synopsis:

Repair flat field structure, then rebuild the synopsis
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

This form is already parent-child, so the repair methods return ``false``.

.. code-block:: cs

    /// <summary>Repair flat field structure, then rebuild the synopsis</summary>
    static void RepairFields(FormFields fields)
    {
        // widgets.pdf is already a parent-child form; these return false.
        Console.WriteLine($"repairFieldWidget={fields.RepairFieldWidget("fullName")}");
        Console.WriteLine($"repairFlatRbg={fields.RepairFlatRbg("plan")}");
        Console.WriteLine($"repairFlatField={fields.RepairFlatField("country")}");
        fields.Refresh();
        Console.WriteLine($"fields.CountFieldWidgets = {fields.CountFieldWidgets}");
    }

API: :meth:`FormFields.RepairFieldWidget`, :meth:`FormFields.RepairFlatRbg`, :meth:`FormFields.RepairFlatField`, :meth:`FormFields.Refresh`.

Result:

.. literalinclude:: formfields.txt
   :language: text
   :lines: 21-24

.. include:: ../../footer.rst
