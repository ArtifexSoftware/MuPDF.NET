.. include:: ../../header.rst

===============================================
Refine a table (header rows, spans, placements)
===============================================

``FindTables(refine: true)`` attaches header rows, section rows, and span placements.

GitHub: `11-TableRefine <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/11-TableRefine>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

``tables.pdf``:

.. image:: ../../images/examples-tables.png
   :alt: tables.pdf page 1 with a ruled grid
   :width: 420

.. _findtables-with-refine-header-rows-section-rows-and-placements:

FindTables with refine: header rows, section rows, and placements
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

``refine: true`` attaches span placements. :meth:`Table.ToHtml` then honours ``<th>`` / ``<td>``, ``colspan``, and ``rowspan``. On this simple grid each placement is ``1x1``; the header row is tagged ``th``.

.. code-block:: cs

    /// <summary>FindTables with refine attaches header rows, section rows, and span placements</summary>
    static void TableRefine(Page page)
    {
        TableFinder finder = page.FindTables(
            new TableSettings
            {
                VerticalStrategy = "lines_strict",
                HorizontalStrategy = "lines_strict",
            },
            useLayout: false,
            refine: true);

        Table table = finder.Tables[0];
        Console.WriteLine($"headerRows={table.HeaderRows}");
        Console.WriteLine($"sectionRows={string.Join(",", table.SectionRows)}");
        Console.WriteLine($"placements={(table.Placements == null ? "null" : $"{table.Placements.Count}x{table.Placements[0].Count}")}");
        if (table.Placements != null)
        {
            for (int r = 0; r < table.Placements.Count; r++)
            {
                string tags = string.Join(",", table.Placements[r].Select(c =>
                    $"{c.Tag}:{c.Colspan}x{c.Rowspan}:{c.Text}"));
                Console.WriteLine($"placement[{r}]={tags}");
            }
        }
        Console.WriteLine(table.ToHtml());
    }

API: :meth:`Page.FindTables`, :class:`TableSettings`, :attr:`TableFinder.Tables`, :attr:`Table.HeaderRows`, :attr:`Table.SectionRows`, :attr:`Table.Placements`, :meth:`Table.ToHtml`.

Result:

.. literalinclude:: tables.md
   :language: text

.. include:: ../../footer.rst
