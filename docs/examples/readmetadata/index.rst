.. include:: ../../header.rst

=====================================
Read PDF metadata and viewer settings
=====================================

Read the Info dictionary, XMP stream, and catalog viewer settings from ``basic.pdf``. To **set** metadata, see :doc:`Read and update PDF metadata </examples/metadata/index>`.

GitHub: `01-Metadata <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/01-Metadata>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

Read the standard PDF Info dictionary
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Read the standard PDF Info dictionary</summary>
    static void ReadMetadata(Document doc)
    {
        Dictionary<string, string> meta = doc.Metadata;
        Console.WriteLine($"doc.Metadata.Count = {meta.Count}");
        foreach (var kv in meta)
            Console.WriteLine($"doc.Metadata[\"{kv.Key}\"] = {kv.Value}");
    }

API: :attr:`Document.Metadata`.

Result:

.. literalinclude:: document-info.txt
   :language: text
   :lines: 1-12

.. _read-catalog-viewer-settings:

Read catalog viewer settings
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Read catalog viewer settings</summary>
    static void ViewerSettings(Document doc)
    {
        Console.WriteLine($"doc.Language = {doc.Language}");
        Console.WriteLine($"doc.PageLayout = {doc.PageLayout}");
        Console.WriteLine($"doc.PageMode = {doc.PageMode}");
        Console.WriteLine($"doc.NeedAppearances = {doc.NeedAppearances}");
        Console.WriteLine($"doc.GetSigFlags() = {doc.GetSigFlags()}");
    }

API: :attr:`Document.Language`, :attr:`Document.PageLayout`, :attr:`Document.PageMode`, :attr:`Document.NeedAppearances`, :meth:`Document.GetSigFlags`.

Result:

.. literalinclude:: document-info.txt
   :language: text
   :lines: 29-33

.. _read-the-xmp-metadata-stream:

Read the XMP metadata stream
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

.. code-block:: cs

    /// <summary>Read the XMP metadata stream</summary>
    static void XmlMetadata(Document doc)
    {
        Console.WriteLine($"doc.XrefXmlMetadata = {doc.XrefXmlMetadata}");
        string xml = doc.GetXmlMetadata();
        Console.WriteLine($"doc.GetXmlMetadata() = {xml}");
    }

API: :attr:`Document.XrefXmlMetadata`, :meth:`Document.GetXmlMetadata`.

Result:

.. literalinclude:: document-info.txt
   :language: text
   :lines: 13-28

.. include:: ../../footer.rst
