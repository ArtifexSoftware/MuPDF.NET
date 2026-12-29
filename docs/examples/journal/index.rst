.. include:: ../../header.rst

=========================================
Undo and redo with a Document journal
=========================================

Enable a PDF undo stack with :meth:`Document.JournalEnable`, group updates in a named operation, then :meth:`Document.JournalUndo` / :meth:`Document.JournalRedo`.

GitHub: `47-Journal <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/47-Journal>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

The page is 300×120 with ``Hello`` at (72, 72). After undo the document has no pages; redo puts the insert back. :meth:`JournalOpName` uses a 0-based step (the first operation is ``0``). :meth:`JournalSave` writes the log beside the PDF.

.. _enable-the-journal-and-log-an-insert:

Enable the journal and log an insert
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

Updates fail if journalling is on but no operation has been started. :meth:`JournalStartOp` / :meth:`JournalStopOp` wrap the new page and the text as one step.

.. code-block:: cs

    /// <summary>Enable the journal and log an insert</summary>
    static void EnableAndLogInsert(Document doc, string journalPath)
    {
        doc.JournalEnable();
        Console.WriteLine($"enabled={doc.JournalIsEnabled}");

        doc.JournalStartOp("insert-hello");
        using (Page page = doc.NewPage(width: 300, height: 120))
            page.InsertText(new Point(72, 72), "Hello");
        doc.JournalStopOp();

        DumpJournal(doc, "afterInsert");
        Console.WriteLine($"opName={doc.JournalOpName(0)}");

        doc.JournalSave(journalPath);
        Console.WriteLine($"journalBytes={new System.IO.FileInfo(journalPath).Length}");
    }

API: :meth:`Document.JournalEnable`, :meth:`Document.IsEnabledJournal`, :meth:`Document.JournalStartOp`, :meth:`Document.JournalStopOp`, :meth:`Document.JournalPosition`, :meth:`Document.JournalOpName`, :meth:`Document.JournalSave`.

Result:

.. literalinclude:: journal.txt
   :language: text
   :lines: 1-4

.. _undo-then-redo:

Undo, then redo
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

:meth:`JournalUndo` moves toward the top of the stack (here: empty document). :meth:`JournalRedo` reapplies the same operation.

.. code-block:: cs

    /// <summary>Undo, then redo</summary>
    static void UndoThenRedo(Document doc)
    {
        doc.JournalUndo();
        DumpJournal(doc, "afterUndo");
        doc.JournalRedo();
        DumpJournal(doc, "afterRedo");
    }

API: :meth:`Document.JournalUndo`, :meth:`Document.JournalRedo`, :meth:`Document.JournalCanDo`, :meth:`Document.JournalPosition`.

Result:

.. literalinclude:: journal.txt
   :language: text
   :lines: 5-6

Result of ``page.png`` (after redo, at 2×):

.. image:: ../../images/examples-journal.png
   :alt: Journal redo of Hello page rendered at 2×
   :width: 300


.. include:: ../../footer.rst
