.. include:: ../../header.rst

================================
Save a copy, EzSave, and bytes
================================

Open ``basic.pdf`` and write it with :meth:`Document.Save`, :meth:`Document.EzSave`, and :meth:`Document.ToBytes`.

GitHub: `01-SaveCopy <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/01-SaveCopy>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

Authenticate with user password ``user`` first. All three outputs have the same page count and text hash. :meth:`EzSave` is ``Save`` with ``garbage: 3``, ``deflate: 1``, ``useObjstms: 1``.

.. _write-a-full-copy-of-the-open-pdf:

Write a full copy of the open PDF
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Write a full copy of the open PDF</summary>
    static void SaveCopy(Document doc, string outputPath)
    {
        doc.Save(outputPath);
        Console.WriteLine($"saveBytes={new System.IO.FileInfo(outputPath).Length}");
    }

API: :meth:`Document.Save`.

Result:

.. literalinclude:: save-copy.txt
   :language: text
   :lines: 1

.. _save-with-the-size-reducing-ezsave-defaults:

Save with the size-reducing EzSave defaults
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Save with the size-reducing EzSave defaults</summary>
    static void EzSaveCopy(Document doc, string outputPath)
    {
        doc.EzSave(outputPath);
        Console.WriteLine($"ezBytes={new System.IO.FileInfo(outputPath).Length}");
    }

API: :meth:`Document.EzSave`.

Result:

.. literalinclude:: save-copy.txt
   :language: text
   :lines: 2

.. _write-the-pdf-to-a-byte-array-instead-of-a-path:

Write the PDF to a byte array instead of a path
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

:meth:`Document.ToBytes` writes the current document to memory. The sample stores those bytes as ``basic-bytes.pdf``.

.. code-block:: cs

    /// <summary>Write the PDF to a byte array instead of a path</summary>
    static void SaveToBytes(Document doc, string outputPath)
    {
        byte[] bytes = doc.ToBytes();
        File.WriteAllBytes(outputPath, bytes);
        Console.WriteLine($"toBytes={bytes.Length}");
    }

API: :meth:`Document.ToBytes`.

Result:

.. literalinclude:: save-copy.txt
   :language: text
   :lines: 3


.. include:: ../../footer.rst
