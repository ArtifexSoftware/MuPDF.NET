.. include:: ../../header.rst

=================================
Split a PDF into retrieval chunks
=================================

Split a PDF into retrieval-ready chunks with ``Document.ToChunks``, then use the :ref:`ChunkedDocument` views, :meth:`ChunkedDocument.Get`, :meth:`ChunkedDocument.ReassembleChunks`, and :meth:`ChunkedDocument.ToJson`.

GitHub: `35-ToChunks <https://github.com/ArtifexSoftware/MuPDF.NET.Examples/tree/main/MuPDF.NET/35-ToChunks>`_ in `MuPDF.NET.Examples <https://github.com/ArtifexSoftware/MuPDF.NET.Examples>`_.

``bulletin.pdf`` is the same one-page North Pier bulletin as :doc:`Convert a PDF to Markdown </examples/markdown/index>` (500×460). ``MuPDF4LLM.SetLayout(true)`` selects the layout path. Default ``maxTokens`` is 400 and ``minTokens`` is 120; headings still split because ``respectSectionStarts`` is ``true``. ``useOcr`` is ``false`` because this PDF is already text. Without a layout worker, the method prints ``LAYOUT_UNAVAILABLE`` plus the ``MuPDFNetSetupLayoutPython`` / ``MuPDFNetVerifyLayoutPython`` msbuild commands, then skips chunking. The listing is UTF-8 without a BOM.

To **convert the same PDF to Markdown** with layout off, see :doc:`Convert a PDF to Markdown </examples/markdown/index>`. For **layout JSON**, see :doc:`Convert a PDF to layout JSON </examples/json/index>`. For **layout plain text**, see :doc:`Convert a PDF to plain text </examples/totext/index>`. For **OCR on a scan**, see :doc:`OCR an image-only scan </examples/ocrscan/index>`. For **one LlamaIndex document per page**, see :doc:`Load LlamaIndex documents (one per page) </examples/llamareader/index>`. To **embed chunks and Ask / Search**, see :doc:`Index PDFs then Ask, Search, and Summarize </examples/loadai/index>`.

``bulletin.pdf``:

.. image:: ../../images/examples-chunks-page.png
   :alt: North Pier bulletin used as ToChunks input
   :width: 360

.. _split-into-chunks-and-read-id-text-and-pages:

Split into chunks and read Id, Text, and pages
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

``Document.ToChunks`` returns a :ref:`ChunkedDocument`. Iterate it (or :attr:`ChunkedDocument.Chunks`) to read each :ref:`Chunk <ChunkedDocument_Chunk>`: ``Id`` (``c0``, ``c1``, …), Markdown ``Text``, and ``Metadata`` token count plus 1-based page range.

.. code-block:: cs

    /// <summary>Split a PDF into retrieval-ready chunks (requires the optional layout worker)</summary>
    static ChunkedDocument? ToChunks(string inputPath, string outputPath)
    {
        // Remember prior layout flag so we restore it for other examples in the same process.
        bool prior = MuPDF4LLM.LayoutEnabled;
        try
        {
            // ToChunks requires UseLayout=true and a registered layout worker.
            MuPDF4LLM.SetLayout(true);
            if (!MuPDF4LLM.LayoutAvailable)
            {
                Console.WriteLine("LAYOUT_UNAVAILABLE");
                Console.WriteLine("Install: dotnet msbuild -t:MuPDFNetSetupLayoutPython");
                Console.WriteLine("Check:   dotnet msbuild -t:MuPDFNetVerifyLayoutPython");
                return null;
            }

            using var doc = Document.Open(inputPath);
            ChunkedDocument chunks = doc.ToChunks(useOcr: false, maxTokens: 400, minTokens: 120);

            Console.WriteLine($"pageCount={doc.PageCount}");
            Console.WriteLine($"layoutEnabled={MuPDF4LLM.LayoutEnabled}");
            Console.WriteLine($"chunkCount={chunks.Count}");

            var listing = new StringBuilder();
            listing.AppendLine($"pageCount={doc.PageCount}");
            listing.AppendLine($"layoutEnabled={MuPDF4LLM.LayoutEnabled}");
            listing.AppendLine($"chunkCount={chunks.Count}");
            foreach (Chunk c in chunks)
            {
                int tokens = c.Metadata?.TokenCount ?? 0;
                int pageStart = c.Metadata?.PageStart ?? 0;
                int pageEnd = c.Metadata?.PageEnd ?? 0;
                listing.AppendLine();
                listing.AppendLine($"{c.Id} tokens={tokens} pages={pageStart}-{pageEnd}");
                listing.AppendLine(c.Text ?? "");
                Console.WriteLine($"{c.Id} tokens={tokens} pages={pageStart}-{pageEnd}");
            }

            File.WriteAllText(outputPath, listing.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            return chunks;
        }
        finally
        {
            MuPDF4LLM.SetLayout(prior);
        }
    }

API: :meth:`Document.Open`, :attr:`MuPDF4LLM.LayoutAvailable` (also :attr:`Utils.LayoutAvailable`), :meth:`MuPDF4LLM.SetLayout` (also :meth:`Utils.SetLayout`), :meth:`Document.ToChunks`, :attr:`ChunkedDocument.Count`, :attr:`Chunk.Id`, :attr:`Chunk.Text`, :attr:`Chunk.Metadata`.

Console (id, tokens, pages):

.. literalinclude:: to-chunks.txt
   :language: text
   :lines: 1-7

Chunks written to ``bulletin.chunks.txt``:

.. raw:: html

   <details class="example-result">
   <summary>Show result</summary>

.. literalinclude:: bulletin.chunks.txt
   :language: text

.. raw:: html

   </details>

.. _tostring-count-and-diagnostics:

ToString, Count, and Diagnostics
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

:meth:`ChunkedDocument.ToString` is a one-line count of chunks, tables, figures, and sections. :attr:`ChunkedDocument.Count` is the chunk count. :attr:`ChunkedDocument.Diagnostics` and :attr:`ChunkedDocument.Params` hold the run facts and the settings that produced them.

.. code-block:: cs

    /// <summary>Print ToString, Count, and Diagnostics</summary>
    static void PrintSummary(ChunkedDocument chunks)
    {
        Console.WriteLine($"summary={chunks}");
        Console.WriteLine($"count={chunks.Count}");
        Console.WriteLine($"diagChunks={chunks.Diagnostics["chunk_count"]}");
        Console.WriteLine($"maxTokens={chunks.Params["max_tokens"]}");
        Console.WriteLine($"minTokens={chunks.Params["min_tokens"]}");
    }

API: :meth:`ChunkedDocument.ToString`, :attr:`ChunkedDocument.Count`, :attr:`ChunkedDocument.Diagnostics`, :attr:`ChunkedDocument.Params`.

Result:

.. literalinclude:: to-chunks.txt
   :language: text
   :lines: 8-12

.. _tables-figures-sections-and-hierarchy:

Tables, figures, sections, and Hierarchy
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

:attr:`ChunkedDocument.Tables`, :attr:`ChunkedDocument.Figures`, :attr:`ChunkedDocument.Sections`, and :attr:`ChunkedDocument.Elements` are the layout views. :attr:`ChunkedDocument.Hierarchy` is the same headings as a tree (root level 0; children are the top-level sections).

This bulletin has one table (``t0``, the berth schedule), no figures, four sections, and sixteen layout boxes.

.. code-block:: cs

    /// <summary>Walk Tables, Figures, Sections, and Hierarchy</summary>
    static void WalkTablesFiguresSections(ChunkedDocument chunks)
    {
        Console.WriteLine($"tables={chunks.Tables.Count}");
        Console.WriteLine($"figures={chunks.Figures.Count}");
        Console.WriteLine($"sections={chunks.Sections.Count}");
        Console.WriteLine($"elements={chunks.Elements.Count}");

        foreach (TableChunk t in chunks.Tables.OrderBy(x => x.Id, StringComparer.Ordinal))
            Console.WriteLine($"table={t.Id} page={t.Page} tokens={t.TokenCount}");

        foreach (SectionChunk s in chunks.Sections.OrderBy(x => x.Id, StringComparer.Ordinal))
            Console.WriteLine($"section={s.Id} level={s.Level} title={s.Title}");

        foreach (SectionNode n in chunks.Hierarchy.Children)
            PrintHierarchy(n);
    }

    static void PrintHierarchy(SectionNode node)
    {
        Console.WriteLine($"hier={node.SectionId} level={node.Level} title={node.Title}");
        foreach (SectionNode child in node.Children)
            PrintHierarchy(child);
    }

API: :attr:`ChunkedDocument.Tables`, :attr:`ChunkedDocument.Figures`, :attr:`ChunkedDocument.Sections`, :attr:`ChunkedDocument.Elements`, :attr:`ChunkedDocument.Hierarchy`.

Result:

.. literalinclude:: to-chunks.txt
   :language: text
   :lines: 13-25

.. _look-up-a-chunk-or-table-by-get:

Look up a chunk or table by Get
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

:meth:`ChunkedDocument.Get` looks up ``c0`` / ``t0`` / ``f0`` / ``s0`` / ``p1.b3``. ``throwIfMissing: false`` returns ``null`` instead of raising when the ID is absent.

.. code-block:: cs

    /// <summary>Look up a chunk or table by Get</summary>
    static void LookupById(ChunkedDocument chunks)
    {
        var c0 = (Chunk)chunks.Get("c0");
        Console.WriteLine($"getC0={c0.Id}");

        var table = chunks.Get("t0", throwIfMissing: false) as TableChunk;
        Console.WriteLine($"getT0={table?.Id ?? "null"}");

        object missing = chunks.Get("no-such", throwIfMissing: false);
        Console.WriteLine($"getMissing={missing == null}");
    }

API: :meth:`ChunkedDocument.Get`.

Result:

.. literalinclude:: to-chunks.txt
   :language: text
   :lines: 26-28

.. _reassemblechunks-with-a-smaller-token-budget:

ReassembleChunks with a smaller token budget
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

:meth:`ChunkedDocument.ReassembleChunks` builds a new result from the already parsed layout. It does not open the PDF again. :attr:`ChunkedDocument.ReassemblyParams` lists the keys it can change. Here ``maxTokens: 200`` still yields four chunks because ``respectSectionStarts`` keeps a new chunk at each heading.

.. code-block:: cs

    /// <summary>Re-chunk with a smaller token budget</summary>
    static void ReassembleSmaller(ChunkedDocument chunks)
    {
        string names = string.Join(",", ChunkedDocument.ReassemblyParams.OrderBy(n => n, StringComparer.Ordinal));
        Console.WriteLine($"reassemblyParams={names}");

        ChunkedDocument smaller = chunks.ReassembleChunks(maxTokens: 200);
        Console.WriteLine($"reassembledCount={smaller.Count}");
        Console.WriteLine($"reassembled={smaller}");
    }

API: :meth:`ChunkedDocument.ReassembleChunks`, :attr:`ChunkedDocument.ReassemblyParams`.

Result:

.. literalinclude:: to-chunks.txt
   :language: text
   :lines: 29-31

.. _todicts-and-tojson:

ToDicts and ToJson
~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

:meth:`ChunkedDocument.ToDicts` is a list of dictionaries for a vector store (``id``, ``text``, ``content_hash``, ``metadata``). :meth:`ChunkedDocument.ToJson` is the same list as JSON. ``includeTagged: false`` omits :attr:`Chunk.TaggedContent`.

.. code-block:: cs

    /// <summary>Export chunks as dictionaries and JSON</summary>
    static void ExportDictsAndJson(ChunkedDocument chunks)
    {
        var dicts = chunks.ToDicts(includeTagged: false);
        Console.WriteLine($"dictCount={dicts.Count}");
        string keys = string.Join(",", dicts[0].Keys.OrderBy(k => k, StringComparer.Ordinal));
        Console.WriteLine($"dict0Keys={keys}");
        Console.WriteLine($"dict0Id={dicts[0]["id"]}");

        string json = chunks.ToJson(includeTagged: false);
        Console.WriteLine($"jsonHasId={json.Contains("\"id\"")}");
    }

API: :meth:`ChunkedDocument.ToDicts`, :meth:`ChunkedDocument.ToJson`.

Result:

.. literalinclude:: to-chunks.txt
   :language: text
   :lines: 32-35


.. include:: ../../footer.rst
