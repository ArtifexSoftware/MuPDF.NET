.. include:: ../../header.rst

==============================
Write a table as HTML
==============================

Export the first table on ``tables.pdf`` as HTML (``Table.ToHtml``).

GitHub: `11-TableHtml <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/11-TableHtml>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

``tables.pdf``:

.. image:: ../../images/examples-tables.png
   :alt: tables.pdf page 1 with a ruled grid
   :width: 420

.. _write-the-table-as-html:

Write the table as HTML
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

Without span placements, :meth:`Table.ToHtml` builds a flat ``<td>`` table from :meth:`Table.Extract`.

.. code-block:: cs

    /// <summary>Write the table as HTML (flat td cells on the default path)</summary>
    static void TableHtml(Table table, string outputPath)
    {
        string html = table.ToHtml();
        File.WriteAllText(outputPath, html, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        Console.WriteLine(html);
    }

API: :meth:`Table.ToHtml`.

HTML written to ``tables.html``:

.. literalinclude:: tables.html
   :language: html

.. include:: ../../footer.rst
