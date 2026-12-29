.. include:: ../../header.rst

=================================
Insert, copy, and duplicate pages
=================================

Insert pages with :meth:`Document.InsertPage`, copy a shared reference with :meth:`Document.CopyPage`, duplicate into a new object with :meth:`Document.FullCopyPage`, then walk the result with :meth:`Document.Pages` and :meth:`Document.GetPageText`.

GitHub: `46-CopyInsertPages <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/46-CopyInsertPages>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

Each page is 300×120 with one word at (72, 72). :meth:`CopyPage` does **not** create a new page object — the copy keeps the same :data:`xref`. :meth:`FullCopyPage` does.

To **delete, move, and select** pages, see :doc:`Reorder / delete / select pages </examples/pageops/index>`. To **merge two PDFs**, see :doc:`Merge and split PDF pages </examples/pages/index>`.

.. _insert-pages-that-already-contain-a-line-of-text:

Insert pages that already contain a line of text
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

:meth:`Document.InsertPage` is :meth:`Document.NewPage` plus :meth:`Page.InsertText` at (72, 72). ``pno: -1`` appends.

.. code-block:: cs

    /// <summary>Insert pages that already contain a line of text</summary>
    static void InsertPagesWithText(Document doc)
    {
        using (Page a = doc.InsertPage(-1, "Alpha", width: 300, height: 120)) { }
        using (Page b = doc.InsertPage(-1, "Beta", width: 300, height: 120)) { }
        Console.WriteLine($"afterInsert={doc.PageCount}");
    }

API: :meth:`Document.InsertPage`, :meth:`Document.NewPage`.

Result:

.. literalinclude:: copy-insert-pages.txt
   :language: text
   :lines: 1

.. _copy-a-page-reference-same-xref-on-both-pages:

Copy a page reference (same xref on both pages)
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

:meth:`Document.CopyPage` inserts another pointer to page 0. Edits on either page would appear on both.

.. code-block:: cs

    /// <summary>Copy a page reference (same xref on both pages)</summary>
    static void CopyAPageReference(Document doc)
    {
        int xref0;
        using (Page p = doc[0])
            xref0 = p.Xref;
        doc.CopyPage(0);
        int xrefCopy;
        using (Page p = doc[doc.PageCount - 1])
            xrefCopy = p.Xref;
        Console.WriteLine($"copyXrefEqual={xref0 == xrefCopy}");
        Console.WriteLine($"afterCopy={doc.PageCount}");
    }

API: :meth:`Document.CopyPage`.

Result:

.. literalinclude:: copy-insert-pages.txt
   :language: text
   :lines: 2-3

.. _duplicate-a-page-into-a-new-object:

Duplicate a page into a new object
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

:meth:`Document.FullCopyPage` (also ``CopyFullPage``) copies page 1 into a **new** :data:`xref`. The duplicate can be changed independently.

.. code-block:: cs

    /// <summary>Duplicate a page into a new object</summary>
    static void DuplicateAPage(Document doc)
    {
        int xref1;
        using (Page p = doc[1])
            xref1 = p.Xref;
        doc.FullCopyPage(1);
        int xrefFull;
        using (Page p = doc[doc.PageCount - 1])
            xrefFull = p.Xref;
        Console.WriteLine($"fullXrefEqual={xref1 == xrefFull}");
        Console.WriteLine($"afterFullCopy={doc.PageCount}");
    }

API: :meth:`Document.FullCopyPage`.

Result:

.. literalinclude:: copy-insert-pages.txt
   :language: text
   :lines: 4-5

.. _walk-every-page-with-pages-and-read-text-by-number:

Walk every page with Pages() and read text by number
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

:meth:`Document.Pages` yields each :ref:`Page` (here 0, 1, 2, 3). :meth:`Document.GetPageText` is :meth:`Page.GetText` by page number.

.. code-block:: cs

    /// <summary>Walk every page with Pages() and read text by number</summary>
    static void WalkPages(Document doc)
    {
        int i = 0;
        foreach (Page page in doc.Pages())
        {
            using (page)
            {
                string text = (Convert.ToString(doc.GetPageText(i)) ?? "").Replace("\r\n", "\n").Trim();
                string first = text.Split('\n').FirstOrDefault(l => l.Trim().Length > 0) ?? "";
                Console.WriteLine($"{i} xref={page.Xref} text={first}");
            }
            i++;
        }
    }

API: :meth:`Document.Pages`, :meth:`Document.GetPageText`.

Result:

.. literalinclude:: copy-insert-pages.txt
   :language: text
   :lines: 6-9

Result of ``page.png`` (page 0, Alpha, at 2×):

.. image:: ../../images/examples-copypages.png
   :alt: InsertPage Alpha page rendered at 2×
   :width: 300


.. include:: ../../footer.rst
