.. include:: ../../header.rst

===================================================
Open a PDF and read identity, encryption, and flags
===================================================

Open ``basic.pdf``, see whether it still needs a password, authenticate with user password ``user``, then read identity, document flags, and permissions.

GitHub: `01-OpenDocument <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/01-OpenDocument>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

.. _see-whether-the-pdf-is-encrypted-or-still-needs-a-password:

See whether the PDF is encrypted or still needs a password
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

``basic.pdf`` is AES-256 encrypted. The sample calls this method before ``doc.Authenticate("user")``. After a successful authenticate, :attr:`Document.IsEncrypted` becomes ``false``; :attr:`Document.NeedsPass` stays ``true``.

.. code-block:: cs

    /// <summary>See whether the PDF is encrypted or still needs a password</summary>
    static void Encryption(Document doc)
    {
        Console.WriteLine($"doc.IsEncrypted = {doc.IsEncrypted}");
        Console.WriteLine($"doc.NeedsPass = {doc.NeedsPass}");
    }

API: :attr:`Document.IsEncrypted`, :attr:`Document.NeedsPass`.

Result:

.. literalinclude:: document-info.txt
   :language: text
   :lines: 1-2

.. _open-a-pdf-and-read-its-page-count-and-kind:

Open a PDF and read its page count and kind
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Open a PDF and read its page count, kind, and file name</summary>
    static void DocumentIdentity(Document doc)
    {
        Console.WriteLine($"doc.PageCount = {doc.PageCount}");
        Console.WriteLine($"doc.IsPdf = {doc.IsPdf}");
        Console.WriteLine($"doc.Name = {Path.GetFileName(doc.Name)}");
    }

API: :attr:`Document.PageCount`, :attr:`Document.IsPdf`, :attr:`Document.Name`.

Result:

.. literalinclude:: document-info.txt
   :language: text
   :lines: 3-5

.. _read-document-state-flags:

Read document state flags
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Read document state flags</summary>
    static void DocumentFlags(Document doc)
    {
        Console.WriteLine($"doc.IsReflowable = {doc.IsReflowable}");
        Console.WriteLine($"doc.IsDirty = {doc.IsDirty}");
        Console.WriteLine($"doc.IsFormPdf = {doc.IsFormPdf}");
        Console.WriteLine($"doc.IsRepaired = {doc.IsRepaired}");
        Console.WriteLine($"doc.IsFastWebaccess = {doc.IsFastWebaccess}");
        Console.WriteLine($"doc.IsClosed = {doc.IsClosed}");
        Console.WriteLine($"doc.CanSaveIncrementally() = {doc.CanSaveIncrementally()}");
        Console.WriteLine($"doc.JournalIsEnabled = {doc.JournalIsEnabled}");
    }

API: :attr:`Document.IsReflowable`, :attr:`Document.IsDirty`, :attr:`Document.IsFormPdf`, :attr:`Document.IsRepaired`, :attr:`Document.IsFastWebaccess`, :attr:`Document.IsClosed`, :meth:`Document.CanSaveIncrementally`, :meth:`Document.IsEnabledJournal` (also JournalIsEnabled).

Result:

.. literalinclude:: document-info.txt
   :language: text
   :lines: 6-13

.. _read-the-permission-bitmask:

Read the permission bitmask
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Read the permission bitmask</summary>
    static void Permissions(Document doc)
    {
        int perm = doc.Permissions;
        Console.WriteLine($"doc.Permissions = {perm}");
        Console.WriteLine($"Constants.PDF_PERM_PRINT = {(perm & Constants.PDF_PERM_PRINT) != 0}");
        Console.WriteLine($"Constants.PDF_PERM_MODIFY = {(perm & Constants.PDF_PERM_MODIFY) != 0}");
        Console.WriteLine($"Constants.PDF_PERM_COPY = {(perm & Constants.PDF_PERM_COPY) != 0}");
        Console.WriteLine($"Constants.PDF_PERM_ANNOTATE = {(perm & Constants.PDF_PERM_ANNOTATE) != 0}");
        Console.WriteLine($"Constants.PDF_PERM_FORM = {(perm & Constants.PDF_PERM_FORM) != 0}");
        Console.WriteLine($"Constants.PDF_PERM_ACCESSIBILITY = {(perm & Constants.PDF_PERM_ACCESSIBILITY) != 0}");
        Console.WriteLine($"Constants.PDF_PERM_ASSEMBLE = {(perm & Constants.PDF_PERM_ASSEMBLE) != 0}");
        Console.WriteLine($"Constants.PDF_PERM_PRINT_HQ = {(perm & Constants.PDF_PERM_PRINT_HQ) != 0}");
    }

API: :attr:`Document.Permissions`, :ref:`PermissionCodes`.

Result:

.. literalinclude:: document-info.txt
   :language: text
   :lines: 14-23

.. include:: ../../footer.rst
