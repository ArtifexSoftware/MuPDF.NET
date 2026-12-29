.. include:: ../../header.rst

==============================
Set one form field value
==============================

Set one terminal field value with :meth:`FormFields.SetValue`. The input PDF is not overwritten.

GitHub: `43-SetFormValue <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/43-SetFormValue>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

.. _set-one-terminal-field-value:

Set one terminal field value
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

Updates are in-memory only; the input PDF is not overwritten.

.. code-block:: cs

    /// <summary>Set one terminal field value</summary>
    static void SetFieldValue(FormFields fields)
    {
        fields.SetValue("fullName", "Ada Byron");
        Console.WriteLine($"fullName={fields.FieldInfo("fullName")["value"]}");
    }

API: :meth:`FormFields.SetValue`, :meth:`FormFields.FieldInfo`.

Result:

.. literalinclude:: formfields.txt
   :language: text

``widgets.pdf`` (page 1 at 2×). The sample changes ``fullName`` in memory only:

.. image:: ../../images/examples-formfields.png
   :alt: widgets.pdf page 1 with AcroForm fields
   :width: 420

.. include:: ../../footer.rst
