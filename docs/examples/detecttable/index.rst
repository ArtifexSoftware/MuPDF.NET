.. include:: ../../header.rst

===================================
Detect a table and extract Markdown
===================================

Detect tables on ``tables.pdf`` with ``GetTables`` (``lines_strict``) and print Markdown plus cell text.

GitHub: `11-DetectTable <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/11-DetectTable>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

``tables.pdf``:

.. image:: ../../images/examples-tables.png
   :alt: tables.pdf page 1 with a ruled grid
   :width: 420

.. _detect-tables-on-a-page-and-export-markdown:

Detect tables on a page and export Markdown
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

``ToMarkdown`` writes a GitHub-style markdown table. ``clean`` escapes Markdown-sensitive characters; ``fillEmpty`` copies left/top into null cells to approximate spans.

.. code-block:: cs

    /// <summary>Detect tables on a page and export Markdown</summary>
    static void FindTables(Page page)
    {
        // lines_strict uses stroked vector lines as the table grid.
        List<Table> tables = page.GetTables(
            clip: page.Rect,
            vertical_strategy: "lines_strict",
            horizontal_strategy: "lines_strict");

        Console.WriteLine($"tableCount={tables.Count}");
        for (int i = 0; i < tables.Count; i++)
        {
            Table t = tables[i];
            Console.WriteLine($"table[{i}] rows={t.RowCount} cols={t.ColCount}");
            // ToMarkdown builds a GitHub-style markdown table from cell text.
            // clean escapes Markdown-sensitive characters; fillEmpty copies
            // left/top into null cells to approximate spans.
            Console.WriteLine(t.ToMarkdown());
        }
    }

API: :meth:`Page.GetTables`, :attr:`Table.RowCount`, :attr:`Table.ColCount`, :meth:`Table.ToMarkdown`.

Result:

.. literalinclude:: tables.md
   :language: text
   :lines: 1-8

.. _extract-cell-text-row-by-row:

Extract cell text row by row
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

A spanned cell may be ``null``. This grid has no spans, so every cell is text.

.. code-block:: cs

    /// <summary>Extract cell text row by row</summary>
    static void ExtractTable(Table table)
    {
        List<List<string?>> rows = table.Extract();
        Console.WriteLine($"extractRows={rows.Count}");
        for (int r = 0; r < rows.Count; r++)
            Console.WriteLine($"extract[{r}]={string.Join("|", rows[r].Select(c => c ?? "null"))}");
    }

API: :meth:`Table.Extract`.

Result:

.. literalinclude:: tables.md
   :language: text
   :lines: 11-16

.. include:: ../../footer.rst
