.. include:: ../../header.rst

==============================
Merge and split PDF pages
==============================

Merge a page from one PDF into another, then copy the first page into a new document.

GitHub: `02-PagesMergeSplit <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/02-PagesMergeSplit>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

``pages-a.pdf`` is the destination (3 pages). ``pages-b.pdf`` is the source; only page 0 is inserted at position 1.

To **move, delete, or select pages**, see :doc:`Reorder / delete / select pages </examples/pageops/index>`.

.. code-block:: cs

    /// <summary>Merge pages from two PDFs, then extract the first page</summary>
    static void PagesMergeSplit(string inputPathA, string inputPathB, string mergedPath, string firstPagePath)
    {
        // Open both source PDFs.
        using (var docA = Document.Open(inputPathA))
        using (var docB = Document.Open(inputPathB))
        {
            // Insert page 0 of B into A at position 1 (0-based startAt).
            docA.InsertPdf(docB, fromPage: 0, toPage: 0, startAt: 1);
            docA.Save(mergedPath);
        }

        // Split: copy only the first page of the merged file into a new document.
        using (var src = Document.Open(mergedPath))
        using (var one = new Document())
        {
            one.InsertPdf(src, fromPage: 0, toPage: 0);
            one.Save(firstPagePath);
        }
    }

API: :meth:`Document.Open`, :meth:`Document.InsertPdf`, :meth:`Document.Save`.

Result of ``merged.pdf``:

.. literalinclude:: merged.summary.txt
   :language: text

Result of ``first-page.pdf``:

.. literalinclude:: first-page.summary.txt
   :language: text

Result of ``merged.pdf`` at 2×. Page 0 is the first page of ``pages-a.pdf``; page 1 is the inserted page from ``pages-b.pdf``:

.. list-table::
   :header-rows: 1
   :widths: 50 50

   * - merged page 0
     - merged page 1 (from B)
   * - .. image:: ../../images/examples-pages-merged-0.png
          :alt: merged.pdf page 0
          :width: 220
     - .. image:: ../../images/examples-pages-merged-1.png
          :alt: merged.pdf page 1 inserted from pages-b.pdf
          :width: 220


.. include:: ../../footer.rst
