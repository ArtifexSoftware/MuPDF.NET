.. include:: ../../header.rst

======================================
Add folders and files to an Archive
======================================

Mount bytes, a file, and a folder in an :ref:`Archive`, look up names with :meth:`Archive.HasEntry` and :meth:`Archive.ReadEntry`, walk :attr:`Archive.EntryList`, then pass the archive to :meth:`Page.InsertHtmlBox` so HTML can load ``logo.png``.

GitHub: `30-Archive <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/30-Archive>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

``note.txt`` is a 42-byte payload. ``logo.png`` is the image used later in HTML. Consecutive :meth:`Archive.Add` calls of binary / file content with the same mount path merge into one ``tree`` sub-archive, so ``EntryCount`` is ``2`` (tree + folder), not ``3``.

.. _add-bytes-a-file-and-a-folder:

Add bytes, a file, and a folder
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

``new Archive()`` starts empty. ``Add(bytes, "note.txt")`` stores in-memory content under that name. ``Add(logoPath, "logo.png")`` reads a file; the second argument is the member name. ``Add(folderPath, "files")`` mounts a directory so its files are found under the ``files/`` prefix.

.. code-block:: cs

    /// <summary>Create an Archive and add bytes, a file, and a folder</summary>
    static Archive AddBytesFileAndFolder(string notePath, string logoPath, string folderPath)
    {
        var arch = new Archive();
        arch.Add(File.ReadAllBytes(notePath), "note.txt");
        arch.Add(logoPath, "logo.png");
        arch.Add(folderPath, "files");
        Console.WriteLine($"entryCount={arch.EntryCount}");
        return arch;
    }

API: :meth:`Archive.Archive`, :meth:`Archive.Add`.

Result:

.. literalinclude:: archive.txt
   :language: text
   :lines: 1

.. _check-a-name-then-read-the-bytes:

Check a name, then read the bytes
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

:meth:`Archive.HasEntry` takes the fully qualified name, including any mount prefix. The folder member is ``files/note.txt``. :meth:`Archive.ReadEntry` returns the uncompressed bytes; a missing name raises.

.. code-block:: cs

    /// <summary>Check whether a name exists, then read the bytes</summary>
    static void CheckHasEntryAndRead(Archive arch)
    {
        Console.WriteLine($"hasNote={arch.HasEntry("note.txt")}");
        Console.WriteLine($"hasLogo={arch.HasEntry("logo.png")}");
        Console.WriteLine($"hasFolderNote={arch.HasEntry("files/note.txt")}");
        Console.WriteLine($"hasMissing={arch.HasEntry("no-such.txt")}");

        byte[] note = arch.ReadEntry("note.txt");
        Console.WriteLine($"noteBytes={note.Length}");
        Console.WriteLine($"noteText={Encoding.UTF8.GetString(note).TrimEnd()}");

        byte[] logo = arch.ReadEntry("logo.png");
        Console.WriteLine($"logoBytes={logo.Length}");
        Console.WriteLine($"logoSha={Convert.ToHexString(SHA256.HashData(logo)).ToLowerInvariant()}");
    }

API: :meth:`Archive.HasEntry`, :meth:`Archive.ReadEntry`.

Result:

.. literalinclude:: archive.txt
   :language: text
   :lines: 2-9

.. _walk-the-sub-archives-in-entrylist:

Walk the sub-archives in EntryList
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

:attr:`Archive.EntryList` is one ``SubArchive`` per mount. ``fmt`` is ``tree`` for bytes and files, ``dir`` for a folder. ``path`` is the mount prefix (empty for the tree items). ``entries`` are the top-level names in that sub-archive.

.. code-block:: cs

    /// <summary>Walk the sub-archives in EntryList</summary>
    static void WalkEntryList(Archive arch)
    {
        foreach (SubArchive sa in arch.EntryList)
        {
            string entries = string.Join(",", sa.Entries.OrderBy(n => n, StringComparer.Ordinal));
            Console.WriteLine($"fmt={sa.Fmt}\tpath={sa.Path ?? ""}\tentries={entries}");
        }
    }

API: :attr:`Archive.EntryList`.

Result:

.. literalinclude:: archive.txt
   :language: text
   :lines: 10-11

.. _use-the-archive-with-inserthtmlbox:

Use the archive with InsertHtmlBox
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

``<img src="logo.png">`` is resolved from the archive. Without ``archive: arch``, the Story engine would not find the image.

.. code-block:: cs

    /// <summary>Look up an image from the Archive in InsertHtmlBox</summary>
    static void UseArchiveWithInsertHtmlBox(Archive arch, string outputPath)
    {
        const string html = """
        <html><body style="font-family:sans-serif;font-size:12pt;color:#111;">
        <p>Image from Archive:</p>
        <img src="logo.png" width="160"/>
        </body></html>
        """;

        using (var doc = Document.Open())
        {
            using Page page = doc.NewPage(width: 300, height: 280);
            var rect = new Rect(24, 24, 276, 256);
            (float spare, float scale) = page.InsertHtmlBox(rect, html, archive: arch, scaleLow: 0f);
            Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"spare={spare:0.##}"));
            Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"scale={scale:0.##}"));
            doc.Save(outputPath);
        }
    }

API: :meth:`Document.Open`, :meth:`Document.NewPage`, :meth:`Page.InsertHtmlBox`, :meth:`Document.Save`.

Result of ``InsertHtmlBox`` (remaining height below the content, and the chosen scale):

.. literalinclude:: archive.txt
   :language: text
   :lines: 12-13

Result of ``archive.pdf`` (clipped page rendered at 2×):

.. image:: ../../images/examples-archive.png
   :alt: HTML image loaded from an Archive via InsertHtmlBox
   :width: 280


.. include:: ../../footer.rst
