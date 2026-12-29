.. include:: ../../header.rst

====================================================
Cache a page as a DisplayList and replay it
====================================================

Build a :ref:`DisplayList` with :meth:`Page.GetDisplayList`, read :attr:`DisplayList.Rect`, then replay it with :meth:`DisplayList.GetPixmap` and :meth:`DisplayList.GetTextPage` without parsing the page again.

GitHub: `45-DisplayList <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/45-DisplayList>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

``bulletin.pdf`` is the same one-page North Pier bulletin as :doc:`Convert a PDF to Markdown </examples/markdown/index>` (500×460). The list's mediabox matches ``page.Rect``. ``Matrix(2, 2)`` doubles pixels (1000×920 RGB, ``n=3``).

To **render a page directly** without a display list, see :doc:`Render a page to a PNG pixmap </examples/render/index>`. To **extract text from the page**, see :doc:`Extract page text and search for a string </examples/text/index>`.

.. _get-a-display-list-and-read-rect:

Get a display list and read Rect
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

:meth:`Page.GetDisplayList` runs the page through a list device. :attr:`DisplayList.Rect` is that page's mediabox.

.. code-block:: cs

    /// <summary>Cache the page as a DisplayList and read Rect</summary>
    static DisplayList GetListAndReadRect(Page page)
    {
        DisplayList dl = page.GetDisplayList();
        Console.WriteLine($"pageRect={Fmt(page.Rect)}");
        Console.WriteLine($"listRect={Fmt(dl.Rect)}");
        return dl;
    }

API: :meth:`Page.GetDisplayList`, :attr:`DisplayList.Rect`.

Result:

.. literalinclude:: displaylist.txt
   :language: text
   :lines: 1-2

.. _render-a-pixmap-from-the-list:

Render a pixmap from the list
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

:meth:`DisplayList.GetPixmap` replays the cached drawing commands through a draw device. The page file is not parsed again.

.. code-block:: cs

    /// <summary>Replay the list to a pixmap at 2× zoom</summary>
    static void RenderPixmapFromList(DisplayList dl, string outputPath)
    {
        using Pixmap pix = dl.GetPixmap(matrix: new Matrix(2, 2));
        Console.WriteLine($"width={pix.Width}");
        Console.WriteLine($"height={pix.Height}");
        Console.WriteLine($"n={pix.N}");
        pix.Save(outputPath);
    }

API: :meth:`DisplayList.GetPixmap`, :meth:`Pixmap.Save`.

Result:

.. literalinclude:: displaylist.txt
   :language: text
   :lines: 3-5

Result of ``page.png`` (bulletin rendered at 2× from the display list):

.. image:: ../../images/examples-displaylist.png
   :alt: North Pier bulletin rendered from a DisplayList at 2× zoom
   :width: 360

.. _extract-text-with-gettextpage:

Extract text with GetTextPage
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

:meth:`DisplayList.GetTextPage` replays the list through a text device. :meth:`TextPage.ExtractText` returns UTF-8 in document order. Default flags are ``3`` (preserve ligatures and whitespace).

.. code-block:: cs

    /// <summary>Replay the list through a text device</summary>
    static void ExtractTextFromList(DisplayList dl)
    {
        using TextPage tp = dl.GetTextPage();
        string text = tp.ExtractText() ?? "";
        string[] lines = text.Replace("\r\n", "\n").Split('\n');
        int nonempty = lines.Count(l => l.Length > 0);
        string first = lines.FirstOrDefault(l => l.Trim().Length > 0) ?? "";
        Console.WriteLine($"chars={text.Length}");
        Console.WriteLine($"lines={nonempty}");
        Console.WriteLine($"first={first}");
    }

API: :meth:`DisplayList.GetTextPage`, :meth:`TextPage.ExtractText`.

Result:

.. literalinclude:: displaylist.txt
   :language: text
   :lines: 6-8


.. include:: ../../footer.rst
