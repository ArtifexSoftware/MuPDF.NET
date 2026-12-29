.. include:: ../../header.rst

===================================
Read table bounds, header, and rows
===================================

Print the table bounding box, header names, and each row's box and cells.

GitHub: `11-TableLayout <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/11-TableLayout>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

``tables.pdf``:

.. image:: ../../images/examples-tables.png
   :alt: tables.pdf page 1 with a ruled grid
   :width: 420

.. _read-the-table-bounding-box-and-cell-count:

Read the table bounding box and cell count
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

:attr:`Table.Bbox` and :attr:`Table.Cells` use ``(x0, y0, x1, y1)`` with ``y0`` top and ``y1`` bottom.

.. code-block:: cs

    /// <summary>Read the table bounding box and cell count</summary>
    static void TableBounds(Table table)
    {
        var b = table.Bbox;
        Console.WriteLine($"bbox=({b.x0:0.##},{b.y0:0.##},{b.x1:0.##},{b.y1:0.##})");
        Console.WriteLine($"rowCount={table.RowCount} colCount={table.ColCount} cells={table.Cells.Count}");
    }

API: :attr:`Table.Bbox`, :attr:`Table.RowCount`, :attr:`Table.ColCount`, :attr:`Table.Cells`.

Result:

.. literalinclude:: tables.md
   :language: text
   :lines: 1-2

.. _read-the-detected-header:

Read the detected header
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

``header.external`` is ``false`` when the first table row is the header, ``true`` when the header sits outside the table cells.

.. code-block:: cs

    /// <summary>Read the detected header names and whether it sits outside the grid</summary>
    static void TableHeaderInfo(Table table)
    {
        TableHeader header = table.Header;
        var b = header.Bbox;
        Console.WriteLine($"header.names={string.Join("|", header.Names.Select(n => n ?? ""))}");
        Console.WriteLine($"header.external={header.External}");
        Console.WriteLine($"header.bbox=({b.x0:0.##},{b.y0:0.##},{b.x1:0.##},{b.y1:0.##})");
        Console.WriteLine($"header.cells={header.Cells.Count} spanned={header.Cells.Count(c => c is null)}");
    }

API: :attr:`Table.Header`, :attr:`TableHeader.Names`, :attr:`TableHeader.External`, :attr:`TableHeader.Bbox`, :attr:`TableHeader.Cells`.

Result:

.. literalinclude:: tables.md
   :language: text
   :lines: 3-6

.. _walk-each-row-of-cell-boxes:

Walk each row of cell boxes
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

A ``null`` entry in :attr:`TableRow.Cells` means the cell is spanned by a neighbour. This grid has none.

.. code-block:: cs

    /// <summary>Walk each row's bounding box; a null cell is spanned by a neighbour</summary>
    static void TableRowsInfo(Table table)
    {
        for (int r = 0; r < table.Rows.Count; r++)
        {
            TableRow row = table.Rows[r];
            var b = row.Bbox;
            int spanned = row.Cells.Count(c => c is null);
            Console.WriteLine($"row[{r}] bbox=({b.x0:0.##},{b.y0:0.##},{b.x1:0.##},{b.y1:0.##}) cells={row.Cells.Count} spanned={spanned}");
        }
        TableRow first = table.Rows[0];
        for (int c = 0; c < first.Cells.Count; c++)
        {
            var cell = first.Cells[c];
            Console.WriteLine(cell is null
                ? $"row[0].cell[{c}]=null"
                : $"row[0].cell[{c}]=({cell.Value.x0:0.##},{cell.Value.y0:0.##},{cell.Value.x1:0.##},{cell.Value.y1:0.##})");
        }
    }

API: :attr:`Table.Rows`, :attr:`TableRow.Bbox`, :attr:`TableRow.Cells`.

Result:

.. literalinclude:: tables.md
   :language: text
   :lines: 7-15

.. include:: ../../footer.rst
