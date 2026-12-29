.. include:: ../../header.rst

=============================================
Read catalog, TOC, layers, and embedded names
=============================================

After unlocking ``basic.pdf``, read PDF structure, trailer, form fonts, embedded names, annots/links, MarkInfo, page labels, TOC, named destinations, and optional content.

GitHub: `01-DocumentInfo <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/01-DocumentInfo>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

.. _read-pdf-structure-chapters-versions-xref-length-and-catalog:

Read PDF structure: chapters, versions, xref length, and catalog
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Read PDF structure: chapters, versions, xref length, and catalog</summary>
    static void PdfStructure(Document doc)
    {
        Console.WriteLine($"doc.ChapterCount = {doc.ChapterCount}");
        for (int c = 0; c < doc.ChapterCount; c++)
            Console.WriteLine($"doc.ChapterPageCount({c}) = {doc.ChapterPageCount(c)}");
        Console.WriteLine($"doc.VersionCount = {doc.VersionCount}");
        Console.WriteLine($"doc.XrefLength = {doc.XrefLength}");
        Console.WriteLine($"doc.PdfCatalog = {doc.PdfCatalog}");
    }

API: :attr:`Document.ChapterCount`, :meth:`Document.GetChapterPageCount` (also ChapterPageCount), :attr:`Document.VersionCount`, :meth:`Document.GetXrefLength` (also XrefLength), :meth:`Document.GetPdfCatalog` (also GetPdfCatelog).

Result:

.. literalinclude:: document-info.txt
   :language: text
   :lines: 1-5

.. _list-acroform-font-names:

List AcroForm font names
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>List AcroForm font names</summary>
    static void FormFonts(Document doc)
    {
        List<string> formFonts = doc.FormFonts;
        Console.WriteLine($"doc.FormFonts = {(formFonts == null ? "(null)" : formFonts.Count + " item(s)")}");
        if (formFonts != null)
        {
            foreach (string name in formFonts)
                Console.WriteLine($"  {name}");
        }
    }

API: :attr:`Document.FormFonts`.

Result:

.. literalinclude:: document-info.txt
   :language: text
   :lines: 34-35

.. _list-embedded-file-names:

List embedded file names
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>List embedded file names</summary>
    static void EmbeddedNames(Document doc)
    {
        Console.WriteLine($"doc.EmbeddedFileCount = {doc.EmbeddedFileCount}");
        foreach (string name in doc.GetEmbeddedFileNames())
            Console.WriteLine($"doc.GetEmbeddedFileNames(): {name}");
    }

API: :meth:`Document.GetEmbfileCount` (also EmbeddedFileCount), :meth:`Document.GetEmbfileNames` (also GetEmbeddedFileNames).

Result:

.. literalinclude:: document-info.txt
   :language: text
   :lines: 36-37

.. _check-whether-the-pdf-has-any-annotations-or-links:

Check whether the PDF has any annotations or links
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Check whether the PDF has any annotations or links</summary>
    static void AnnotsAndLinks(Document doc)
    {
        Console.WriteLine($"doc.HasAnnots() = {doc.HasAnnots()}");
        Console.WriteLine($"doc.HasLinks() = {doc.HasLinks()}");
    }

API: :meth:`Document.HasAnnots`, :meth:`Document.HasLinks`.

Result:

.. literalinclude:: document-info.txt
   :language: text
   :lines: 38-39

.. _read-page-label-rules:

Read page label rules
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Read page label rules</summary>
    static void PageLabels(Document doc)
    {
        List<Dictionary<string, object>> labels = doc.GetPageLabels();
        Console.WriteLine($"doc.GetPageLabels().Count = {labels.Count}");
        foreach (Dictionary<string, object> rule in labels)
        {
            foreach (var kv in rule)
                Console.WriteLine($"  {kv.Key} = {kv.Value}");
        }
    }

API: :meth:`Document.GetPageLabels`.

Result:

.. literalinclude:: document-info.txt
   :language: text
   :lines: 44-56

.. _read-the-table-of-contents:

Read the table of contents
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Read the table of contents</summary>
    static void TableOfContents(Document doc)
    {
        TocResult toc = doc.GetToc(simple: true);
        Console.WriteLine($"doc.GetToc().Count = {toc.Count}");
        foreach (var item in toc)
            Console.WriteLine($"  level={item.level} title={item.title} page={item.page}");
    }

API: :meth:`Document.GetToc`.

Result:

.. literalinclude:: document-info.txt
   :language: text
   :lines: 57-69

.. _resolve-named-destinations:

Resolve named destinations
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Resolve named destinations</summary>
    static void NamedDestinations(Document doc)
    {
        Dictionary<string, Dictionary<string, object>> names = doc.ResolveNames();
        Console.WriteLine($"doc.ResolveNames().Count = {names.Count}");
        foreach (var dest in names)
        {
            Console.WriteLine($"  {dest.Key}");
            foreach (var kv in dest.Value)
                Console.WriteLine($"    {kv.Key} = {kv.Value}");
        }
    }

API: :meth:`Document.ResolveNames`.

Result:

.. literalinclude:: document-info.txt
   :language: text
   :lines: 70-86

.. _read-optional-content-groups-and-layer-ui:

Read optional content groups and layer UI
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Read optional content groups and layer UI</summary>
    static void OptionalContent(Document doc)
    {
        Dictionary<int, Dictionary<string, object>> ocgs = doc.GetOcgs();
        Console.WriteLine($"doc.GetOcgs().Count = {ocgs.Count}");
        foreach (var ocg in ocgs)
        {
            Console.WriteLine($"  xref={ocg.Key}");
            foreach (var kv in ocg.Value)
                Console.WriteLine($"    {kv.Key} = {kv.Value}");
        }
        List<Dictionary<string, object>> layers = doc.GetLayers();
        Console.WriteLine($"doc.GetLayers().Count = {layers.Count}");
        foreach (Dictionary<string, object> layer in layers)
        {
            foreach (var kv in layer)
                Console.WriteLine($"  {kv.Key} = {kv.Value}");
        }
        List<Dictionary<string, object>> layerUi = doc.LayerUiConfigs();
        Console.WriteLine($"doc.LayerUiConfigs().Count = {layerUi.Count}");
        foreach (Dictionary<string, object> ui in layerUi)
        {
            foreach (var kv in ui)
                Console.WriteLine($"  {kv.Key} = {kv.Value}");
        }
    }

API: :meth:`Document.GetOcgs`, :meth:`Document.GetLayers`, :meth:`Document.LayerUiConfigs`.

Result:

.. raw:: html

   <details class="example-result">
   <summary>Show result</summary>

.. literalinclude:: document-info.txt
   :language: text
   :lines: 87-113

.. raw:: html

   </details>

.. _read-the-pdf-trailer-dictionary:

Read the PDF trailer dictionary
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Read the PDF trailer dictionary</summary>
    static void Trailer(Document doc)
    {
        Console.WriteLine($"doc.PdfTrailer() = {doc.PdfTrailer()}");
    }

API: :meth:`Document.GetPdfTrailer` (also PdfTrailer).

Result:

.. raw:: html

   <details class="example-result">
   <summary>Show result</summary>

.. literalinclude:: document-info.txt
   :language: text
   :lines: 6-33

.. raw:: html

   </details>

.. _read-markinfo-flags-from-the-catalog:

Read MarkInfo flags from the catalog
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Read MarkInfo flags from the catalog</summary>
    static void MarkInfo(Document doc)
    {
        Console.WriteLine($"doc.MarkInfo.Count = {doc.MarkInfo.Count}");
        foreach (var kv in doc.MarkInfo)
            Console.WriteLine($"doc.MarkInfo[\"{kv.Key}\"] = {kv.Value}");
    }

API: :attr:`Document.MarkInfo`.

Result:

.. literalinclude:: document-info.txt
   :language: text
   :lines: 40-43

.. include:: ../../footer.rst
