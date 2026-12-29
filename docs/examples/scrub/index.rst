.. include:: ../../header.rst

================================
Scrub sensitive data from a PDF
================================

Remove metadata, embedded files, links, and other potentially sensitive data with :meth:`Document.Scrub` (Adobe-style sanitize).

GitHub: `49-Scrub <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/49-Scrub>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

The sample plants a title/author/subject, a ``note.txt`` attachment, and a URI link, then runs :meth:`Scrub` with the defaults. Afterward the Info strings are empty, :meth:`GetEmbeddedFileNames` is empty, and :meth:`HasLinks` is false.

To **set metadata** without sanitizing, see :doc:`Read and update PDF metadata </examples/metadata/index>`. To **attach a file** and keep it, see :doc:`Attach a file to a PDF </examples/embedded/index>`.

.. _scrub-metadata-embedded-files-and-links:

Scrub metadata, embedded files, and links
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Scrub metadata, embedded files, and links</summary>
    static void ScrubMetadataFilesAndLinks(string outputPath)
    {
        using (var doc = Document.Open())
        {
            using (Page page = doc.NewPage(width: 300, height: 200))
            {
                page.InsertText(new Point(72, 72), "Public page");
                page.InsertLink(new Dictionary<string, object>
                {
                    ["kind"] = Constants.LinkUri,
                    ["from"] = new Rect(72, 90, 200, 120),
                    ["uri"] = "https://artifex.com",
                });
            }

            doc.SetMetadata(new Dictionary<string, string>
            {
                ["title"] = "Secret title",
                ["author"] = "Secret author",
                ["subject"] = "Do not keep",
            });
            doc.AddEmbeddedFile(
                name: "note.txt",
                buffer: Encoding.UTF8.GetBytes("private note"),
                filename: "note.txt",
                uFileName: "note.txt",
                desc: "Should be removed");

            DumpSensitive(doc, "before");
            doc.Scrub();
            DumpSensitive(doc, "after");
            doc.Save(outputPath, garbage: 4, deflate: 1);
        }
    }

API: :meth:`Document.Scrub`, :meth:`Document.SetMetadata`, :meth:`Document.AddEmbeddedFile`, :meth:`Document.HasLinks`, :meth:`Page.InsertLink`.

Result:

.. literalinclude:: scrub.txt
   :language: text

Result of ``page.png`` (after scrub, at 2×). The URI is gone; the visible text stays:

.. image:: ../../images/examples-scrub.png
   :alt: Scrubbed page with Public page text and no remaining URI link
   :width: 300


.. include:: ../../footer.rst
