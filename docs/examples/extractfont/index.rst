.. include:: ../../header.rst

================================
Extract an embedded font by xref
================================

List fonts on each page with :meth:`Document.GetPageFonts` and write the embedded binaries with :meth:`Document.ExtractFont`.

GitHub: `51-ExtractFont <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/51-ExtractFont>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

``unicode.pdf`` embeds four Type0 fonts (Droid Sans Fallback, Noto Serif, Tahoma, Nirmala UI). :meth:`ExtractFont` returns ``(name, ext, type, content)``. Base-14 and Type 3 fonts have ``ext`` of ``n/a`` and an empty buffer — those are counted as ``skippedBase14``.

To **extract images** instead, see :doc:`Extract embedded images to files </examples/extract/index>`.

.. _write-each-embedded-font-to-a-file:

Write each embedded font to a file
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Extract an embedded font by xref</summary>
    static void ExtractAnEmbeddedFont(string inputPath, string outputDir)
    {
        using (var doc = Document.Open(inputPath))
        {
            var seen = new HashSet<int>();
            int skipped = 0;
            int extracted = 0;

            for (int i = 0; i < doc.PageCount; i++)
            {
                foreach (var font in doc.GetPageFonts(i))
                {
                    if (!seen.Add(font.xref))
                        continue;

                    var (name, ext, type, content) = doc.ExtractFont(font.xref);
                    if (string.Equals(ext, "n/a", StringComparison.OrdinalIgnoreCase)
                        || content == null
                        || content.Length == 0)
                    {
                        skipped++;
                        continue;
                    }

                    string safeExt = string.IsNullOrWhiteSpace(ext) ? "bin" : ext;
                    string fileName = $"font-{extracted:D2}-xref{font.xref}.{safeExt}";
                    File.WriteAllBytes(Path.Combine(outputDir, fileName), content);
                    string sha = Convert.ToHexString(SHA256.HashData(content)).ToLowerInvariant();
                    Console.WriteLine($"file={fileName} xref={font.xref} name={name} ext={ext} type={type} bytes={content.Length} sha={sha}");
                    extracted++;
                }
            }

            Console.WriteLine($"extracted={extracted} skippedBase14={skipped}");
        }
    }

API: :meth:`Document.ExtractFont`, :meth:`Document.GetPageFonts`.

Result:

.. literalinclude:: extract-font.txt
   :language: text

Result of ``page.png`` (``unicode.pdf`` page 1 at 2×):

.. image:: ../../images/examples-extractfont.png
   :alt: unicode.pdf page with the four embedded Type0 fonts
   :width: 420


.. include:: ../../footer.rst
