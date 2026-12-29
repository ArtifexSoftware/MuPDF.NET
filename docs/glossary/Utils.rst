.. include:: ../header.rst

============
Utils
============

The following are miscellaneous functions and attributes on a fairly low-level technical detail.

Some functions provide detail access to PDF structures. Others are stripped-down, high performance versions of other functions which provide more information.

Yet others are handy, general-purpose utilities.


======================================================= ==============================================================
**Function**                                            **Short Description**
======================================================= ==============================================================
:meth:`Utils.ConversionHeader`                          Return header string for GetText methods
:meth:`Utils.sRGB2Rgb`                                  Convenience function returning a color (red, green, blue) for a given *sRGB* color integer
:meth:`Utils.ConversionTrailer`                         Return trailer string for GetText methods
:meth:`Utils.EMPTY_IRECT`                               Return the (standard) empty / invalid rectangle
:meth:`Utils.EMPTY_QUAD`                                Return the (standard) empty / invalid quad
:meth:`Utils.EMPTY_RECT`                                Return the (standard) empty / invalid rectangle
:meth:`Utils.INFINITE_IRECT`                            Return the (only existing) infinite rectangle
:meth:`Utils.INFINITE_QUAD`                             Return the (only existing) infinite quad
:meth:`Utils.INFINITE_RECT`                             Return the (only existing) infinite rectangle
:meth:`Utils.GetPdfNow`                                 Return the current timestamp in PDF format
:meth:`Utils.GetPdfString`                              Return PDF-compatible string
:meth:`Utils.GetTextLength`                             Return string length for a given font & :data:`fontsize`
:meth:`Utils.GlyphName2Unicode`                         Return unicode from a glyph name
:meth:`Utils.GetImageProfile`                           Return a dictionary of basic image properties
:meth:`Utils.PaperRect`                                 Return rectangle for a known paper format
:meth:`Utils.PaperSize`                                 Return width, height for a known paper format
:attr:`Utils.PaperSizes`                                Dictionary of pre-defined paper formats
:meth:`Utils.PlanishLine`                               Matrix to map a line to the x-axis
:meth:`Utils.RecoverCharQuad`                           Compute the quad of a char ("rawdict")
:meth:`Utils.RecoverLineQuad`                           Compute the quad of a subset of line spans
:meth:`Utils.RecoverQuad`                               Compute the quad of a span ("dict", "rawdict")
:meth:`Utils.RecoverSpanQuad`                           Compute the quad of a subset of span characters
:meth:`Utils.Unicode2GlyphName`                         Return glyph name from a unicode
:meth:`Utils.MakeAnnotDA`                               Passing color, fontname, fontsize into the annotation
:meth:`Utils.AddAnnotId`                                Add a unique /NM key to an annotation or widget
:meth:`Utils.AddOcObject`                               Add OC object reference to a dictionary
:meth:`Utils.ColorCount`                                Return count of each color
:meth:`Utils.BinFromBuffer`                             Turn FzBuffer into a byte[]
:meth:`Utils.BufferFromBytes`                           Make FzBuffer from a byte[] object
:meth:`Utils.CalcImageMatrix`                           Compute image insertion matrix
:meth:`Utils.CompressBuffer`                            Compress FzBuffer into a new buffer
:meth:`Utils.ConstructLabel`                            Construct a label based on style, prefix and page number
:meth:`Utils.DecodeRawUnicodeEscape` Decode raw unicode 
:meth:`Utils.DoLinks`                                   Insert links contained in copied page range into destination PDF
:meth:`Utils.EnsureIdentity`                            Store ID in PDF trailer
:meth:`Utils.ExpandFontName`                            Make /DA string of annotation
:meth:`Utils.GetId`                                     Count numbers and return unique id on one process
:meth:`Utils.GetAllContents`                            All /Contents streams concatenated to one bytes object
:meth:`Utils.GetAnnotByName`                            Retrieve annotation by name (/NM key)
:meth:`Utils.GetArea`                                   Calculate area of rectangle
:meth:`Utils.GetBorderStyle`                            Return `int` meaning ``PdfObj`` "border style" from string type
:meth:`Utils.GetColors`                                 Retrieve the red, green, blue triple of a color name
:meth:`Utils.GetColorHSV`                               Retrieve the hue, saturation, value triple of a color name
:meth:`Utils.GetColorInfoList`                          Returns Tuples containing color name, red, green, blue color values
:meth:`Utils.GetDestString`                             Calculate the PDF action string
:meth:`Utils.GetFieldTypeText`                          Returns field type string from `int` type
:meth:`Utils.GetFontProperties`                         Returns properties of the font having xref in PDF
:meth:`Utils.GetGlyphText`                              Adobe Glyph List function
:meth:`Utils.GetImageExtension`                         Return extension for MuPDF image type
:meth:`Utils.GetLinkText`                               Define skeletons for `/Annots` object texts
:meth:`Utils.GetTextWithLayout`                         Retrieves the text content of a page that retains layout.
:meth:`Utils.GetTables`                                 Return the tables detected from a `Page` instance
:meth:`Utils.GetWidgetProperties`                       Populate a Widget object with the values from a PDF form field
:meth:`Utils.InsertContents`                            Insert a buffer as a new separate `/Contents` object of a page
:meth:`Utils.Integer2Letter`                            Return letter sequence string for integer `i`
:meth:`Utils.Integer2Roman`                             Return roman numeral for integer `i`
:meth:`Utils.MeasureString`                             Calculate the width of the text
:meth:`Utils.MergeRange`                                Copy a range of pages (spage, epage) from a source PDF to a specified location (apage) of the target PDF
:meth:`Utils.NormalizeRotation`                         Return normalized /Rotate value:one of 0, 90, 180, 270
:meth:`Utils.RuleDict`                                  Make a Label from a PDF page label rule
:meth:`Utils.ReadBarcodes`                              Reads barcodes from a `Page` instance
:meth:`Utils.WriteBarcode`                              Writes a barcode to an image file
:meth:`Utils.GetBarcodePixmap`                          Creates a barcode as a `Pixmap` object.
:meth:`Utils.ReplaceBytes`                              Replaces bytes from a source buffer
:meth:`MuPDF4LLM.SetLayout`                             Enable or disable the layout analysis pipeline
:attr:`MuPDF4LLM.LayoutEnabled`                         Whether the layout analysis pipeline is enabled
:attr:`MuPDF4LLM.LayoutAvailable`                       Whether a layout provider is currently registered
:meth:`Utils.SetLayout`                                 Same as :meth:`MuPDF4LLM.SetLayout` (also UseLayout)
:attr:`Utils.LayoutEnabled`                             Same as :attr:`MuPDF4LLM.LayoutEnabled`
:attr:`Utils.LayoutAvailable`                           Same as :attr:`MuPDF4LLM.LayoutAvailable`
:attr:`Utils.RapidOcrAvailable`                         Whether RapidOCR initialized successfully
:meth:`Utils.LlamaMarkdownReader`                       LlamaIndex-compatible PDF markdown reader
:meth:`Utils.GetKeyValues`                              Extract form fields and their values
:meth:`Utils.MarkdownToPdf`                             Render a Markdown file to PDF
:meth:`Utils.ToMarkdown`                                Convert a document or path to Markdown
:meth:`Utils.LoadAiAsync`                               Load, chunk, embed, and index PDFs for AI/RAG
:meth:`Utils.CreateDevelopmentAiOptions`                In-memory AI pipeline options for samples 
:attr:`Utils.TESSDATA_PREFIX`                           Tesseract language-data folder, from the environment
======================================================= ==============================================================


**Class API**

.. class:: Utils

   .. method:: PaperSize

      Convenience function to return width and height of a known paper format code. These values are given in pixels for the standard resolution 72 pixels = 1 inch.

      Currently defined formats include **'A0'** through **'A10'**, **'B0'** through **'B10'**, **'C0'** through **'C10'**, **'Card-4x6'**, **'Card-5x7'**, **'Commercial'**, **'Executive'**, **'Invoice'**, **'Ledger'**, **'Legal'**, **'Legal-13'**, **'Letter'**, **'Monarch'** and **'Tabloid-Extra'**, each in either portrait or landscape format.

      A format name must be supplied as a string (case **in** \sensitive), optionally suffixed with "-L" (landscape) or "-P" (portrait). No suffix defaults to portrait.

      :arg s: any format name from above in upper or lower case, like *"A4"* or *"letter-l"*.

      :rtype: Tuple
      :returns: *(width, height)* of the paper format. For an unknown format *(-1, -1)* is returned. Examples: *PaperSize("A4")* returns *(595, 842)* and *PaperSize("letter-l")* delivers *(792, 612)*.

   .. method:: PaperRect

      Convenience function to return a :ref:`Rect` for a known paper format.

      :arg string size: any format name supported by :meth:`PaperSize`.

      :rtype: :ref:`Rect`
      :returns: *Rect(0, 0, width, height)* with *width, height = Utils.PaperSize(size)*.

   .. method:: sRGB2Pdf(int srgb)

      Convenience function returning a PDF color triple (red, green, blue) for a given sRGB color integer as it occurs in :meth:`Page.GetText` dictionaries "dict" and "rawdict".

      :arg int srgb: an integer of format RRGGBB, where each color component is an integer from 0 through 255.

      :returns: a tuple (red, green, blue) with float items in interval *0 <= item <= 1* representing the same color. Example ``sRGB2Pdf(0xff0000)`` is ``(1, 0, 0)`` (red).

   .. method:: sRGB2Rgb(int srgb)

      Convenience function returning a color (red, green, blue) for a given *sRGB* color integer.

      :arg int srgb: an integer of format RRGGBB, where each color component is an integer from 0 through 255.

      :returns: a tuple (red, green, blue) with integer items from 0 through 255 representing the same color. Example ``sRGB2Rgb(0xff0000)`` is ``(255, 0, 0)`` (red).

   .. method:: GlyphName2Unicode(string name)

      Return the unicode number of a glyph name based on the **Adobe Glyph List**.

      :arg string name: the name of some glyph. The function is based on the `Adobe Glyph List <https://github.com/adobe-type-tools/agl-aglfn/blob/master/glyphlist.txt>`_.

      :rtype: `int`
      :returns: the unicode. Invalid *name* entries return `0xfffd (65533)`.

   .. method:: Unicode2GlyphName(int ch)

      Return the glyph name of a unicode number, based on the **Adobe Glyph List**.

      :arg int ch: the unicode given by e.g. ``(int)'ß'``. The function is based on the `Adobe Glyph List <https://github.com/adobe-type-tools/agl-aglfn/blob/master/glyphlist.txt>`_.

      :rtype: `string`
      :returns: the glyph name. E.g. :meth:`Utils.Unicode2GlyphName` with ``(int)'Ä'`` returns ``"Adieresis"``.

   .. method:: PlanishLine(Point p1, Point p2)

      Return a matrix which maps the line from `p1` to `p2` to the x-axis such that `p1` will become (0,0) and `p2` a point with the same distance to (0,0).

      :arg Point p1: starting point of the line.
      :arg Point p2: end point of the line.

      :rtype: :ref:`Matrix`
      :returns: a matrix which combines a rotation and a translation

         .. image:: ../images/img-planish.png
            :scale: 40

   .. attribute:: PaperSizes

      A dictionary of pre-defines paper formats. Used as basis for :meth:`PaperSize`.

   .. attribute:: TESSDATA_PREFIX

      Copy of ``Environment.GetEnvironmentVariable("TESSDATA_PREFIX")`` for convenient checking whether there is integrated Tesseract OCR support.

      If this attribute is ``null``, Tesseract-OCR is either not installed, or the environment variable is not set to point to Tesseract's language support folder. When it is ``null`` but Tesseract is installed, the ``tessdata`` folder may still be locatable; otherwise OCR methods have no language data.

      The folder name can be used as parameter ``tessdata`` in methods :meth:`Page.GetTextPageOcr`, :meth:`Pixmap.SavePdfOCR` and :meth:`Pixmap.PdfOCR2Bytes`. See :doc:`/ocr/index`.

      .. note:: This variable is now checked before OCR functions are tried. This prevents verbose messages from MuPDF.

      Example: :ref:`Print whether RapidOCR, Tesseract tessdata, and the layout worker are available <print-whether-rapidocr-tesseract-tessdata-and-the-layout-worker-are-available>`.

   .. method:: GetPdfNow()

      Convenience function to return the current local timestamp in PDF compatible format, e.g. *D:20170501121525-04'00'* for local datetime May 1, 2017, 12:15:25 in a timezone 4 hours westward of the UTC meridian.

      :rtype: `string`
      :returns: current local PDF timestamp.

   .. method:: GetTextLength(string text, string fontName: "helv", float fontSize: 11, int encoding: 0)

      Calculate the length of text on output with a given **built in** font, :data:`fontSize` and encoding.

      :arg string text: the text string.
      :arg string fontName: the fontName. Must be one of either the :ref:`Base-14 fonts <inbuilt_fonts>` or the CJK fonts, identified by their "reserved" fontnames (see table in :meth:`Page.InsertFont`).
      :arg float fontSize: the :data:`fontSize`.
      :arg int encoding: the encoding to use. Besides 0 = Latin, 1 = Greek and 2 = Cyrillic (Russian) are available. Relevant for Base-14 fonts "Helvetica", "Courier" and "Times" and their variants only. Make sure to use the same value as in the corresponding text insertion.
      :rtype: `float`
      :returns: the length in points the string will have (e.g. when used in :meth:`Page.InsertText`).

      .. note:: This function will only do the calculation -- it won't insert font nor text.

      .. note:: The :ref:`Font` class offers a similar method, :meth:`Font.TextLength`, which supports Base-14 fonts and any font with a character map (CMap, Type 0 fonts).

      .. warning:: If you use this function to determine the required rectangle width for the (:ref:`Page` or :ref:`Shape`) *InsertTextbox* methods, be aware that they calculate on a **by-character level**.

   .. method:: GetPdfString(string text)

      Make a PDF-compatible string: if the text contains code points *Convert.ToInt32(c) > 255*, then it will be converted to UTF-16BE with BOM as a hexadecimal character string enclosed in "<>" brackets like *<feff...>*. Otherwise, it will return the string enclosed in (round) brackets, replacing any characters outside the ASCII range with some special code. Also, every "(", ")" or backslash is escaped with a backslash.

      :arg string text: the object to convert

      :rtype: `string`
      :returns: PDF-compatible string enclosed in either *()* or *<>*.

   .. method:: GetImageProfile(byte[] image, int keepImage: 0)

      Show important properties of an image provided as a memory area. Its main purpose is to avoid using other libraries just to determine them.

      :arg byte[] image: image bytes in memory (any format MuPDF can decode).
      :arg int keepImage: when non-zero, include the native image handle in the result. Default 0.

      :rtype: :class:`ImageInfo`
      :returns:
         No exception is ever raised. In case of an error, ``null`` is returned. Otherwise, there are the following items::

         There is the following relation to **Exif** information encoded in `orientation`, and correspondingly in the `transform` matrix-like (quoted from MuPDF documentation, *ccw* = counter-clockwise):

            0. Undefined
            1. 0 degree ccw rotation. (Exif = 1)
            2. 90 degree ccw rotation. (Exif = 8)
            3. 180 degree ccw rotation. (Exif = 3)
            4. 270 degree ccw rotation. (Exif = 6)
            5. Flip on X. (Exif = 2)
            6. Flip on X, then rotate ccw by 90 degrees. (Exif = 5)
            7. Flip on X, then rotate ccw by 180 degrees. (Exif = 4)
            8. Flip on X, then rotate ccw by 270 degrees. (Exif = 7)

         .. note::

            * For some "exotic" images (FAX encodings, RAW formats and the like), this method will not work. You can however still work with such images in MuPDF.NET, e.g. by using :meth:`Document.ExtractImage` or create pixmaps with ``new Pixmap(doc, xref)``. These methods will automatically convert exotic images to the PNG format before returning results.
            * You can also get the properties of images embedded in a PDF, via their :data:`xref`. In this case make sure to extract the raw stream: :meth:`Utils.GetImageProfile` on :meth:`Document.GetXrefStreamRaw` of that xref.
            * Images as returned by the image blocks of :meth:`Page.GetText` using "dict" or "rawdict" options are also supported.

   .. method:: ConversionHeader(string i: "text", string filename: "UNKNOWN")

      Return the header string required to make a valid document out of page text outputs.

      :arg string i: type of document. Use the same as the output parameter of *GetText()*.

      :arg string filename: optional arbitrary name to use in output types "json" and "xml".

      :rtype: `string`

   .. method:: ConversionTrailer(string i)

      Return the trailer string required to make a valid document out of page text outputs. See :meth:`Page.GetText` for an example.

      :arg string i: type of document. Use the same as the output parameter of *GetText()*.

      :rtype: `string`

   .. method:: RecoverQuad((float, float) lineDir, Span span)

      Compute the quadrilateral of a text span extracted via options "dict" or "rawdict" of :meth:`Page.GetText`.

      :arg (float, float) lineDir: ``(cos, sin)`` direction of the owning line.
      :arg Span span: the span.
      :returns: the :ref:`Quad` of the span, usable for text marker annotations ('Highlight', etc.).

   .. method:: RecoverCharQuad((float, float) lineDir, Span span, Char char)

      Compute the quadrilateral of a text character extracted via option "rawdict" of :meth:`Page.GetText`.

      :arg (float, float) lineDir: ``(cos, sin)`` direction of the owning line.
      :arg Span span: the span.
      :arg Char char: the character.
      :returns: the :ref:`Quad` of the character, usable for text marker annotations ('Highlight', etc.).

   .. method:: RecoverSpanQuad((float cos, float sin) lineDir, Dictionary<string, object> span, List<Dictionary<string, object>> chars: null, bool smallGlyphHeights: false)

      Compute the quadrilateral of a subset of characters of a span extracted via option "rawdict" of :meth:`Page.GetText`.

      :arg lineDir: ``(float cos, float sin)``, from ``line["dir"]`` of the owning line.
      :arg Dictionary<string, object> span: the span dictionary.
      :arg List<Dictionary<string, object>> chars: the characters to consider. ``null`` returns the full span quad. If given, the selected extraction option must be "rawdict".
      :arg bool smallGlyphHeights: use font size only as glyph height.
      :returns: the :ref:`Quad` of the selected characters, usable for text marker annotations ('Highlight', etc.).

   .. method:: RecoverLineQuad(Line line, List<Span> spans: null, bool smallGlyphHeights: false)
               RecoverLineQuad(Dictionary<string, object> line, List<Dictionary<string, object>> spans: null, bool smallGlyphHeights: false)

      Compute the quadrilateral of a subset of spans of a text line extracted via options "dict" or "rawdict" of :meth:`Page.GetText`.

      :arg Line line: the line, or a ``Dictionary<string, object>`` line from text extraction.
      :arg List<Span> spans: a sub-list of ``line.Spans``. ``null`` returns the full line quad.
      :arg bool smallGlyphHeights: use font size only as glyph height.
      :returns: the :ref:`Quad` of the selected line spans, usable for text marker annotations ('Highlight', etc.).

   .. method:: INFINITE_QUAD()

   .. method:: INFINITE_RECT()

   .. method:: INFINITE_IRECT()

      Return the (unique) infinite rectangle `Rect(-2147483648.0, -2147483648.0, 2147483520.0, 2147483520.0)`, resp. the :ref:`IRect` and :ref:`Quad` counterparts. It is the largest possible rectangle: all valid rectangles are contained in it.

   .. method:: EMPTY_QUAD()

   .. method:: EMPTY_RECT()

   .. method:: EMPTY_IRECT()

      Return the "standard" empty and invalid rectangle `Rect(2147483520.0, 2147483520.0, -2147483648.0, -2147483648.0)` resp. quad. Its top-left and bottom-right point values are reversed compared to the infinite rectangle. It will e.g. be used to indicate empty bboxes in :meth:`Page.GetText` ``"dict"`` dictionaries. There are however infinitely many empty or invalid rectangles.

   .. method:: CalcImageMatrix(int width, int height, Rect tr, float rotate, bool keep)

      Compute image insertion matrix

      :arg int width: image width
      :arg int height: image height
      :arg Rect tr: rect of target image
      :arg float rotate: rotate to be set for target image
      :arg bool keep: calc size of target image keeping origin image's ratio

      :returns: `Matrix`

   .. method:: MakeAnnotDA(PdfAnnot annot, int nCol, float[] col, string fontName, float fontSize)

      Write the annotation default appearance (``/DA``) from color, font name, and font size.

      :arg annot: the native ``PdfAnnot``.
      :arg int nCol: number of color components (0, 1, 3, or 4).
      :arg float[] col: the color values.
      :arg string fontName: font name used in the ``/DA`` string.
      :arg float fontSize: font size used in the ``/DA`` string.

   .. method:: AddAnnotId(PdfAnnot annot, string stem)

      Add a unique ``/NM`` key to an annotation or widget.

      :arg annot: the native ``PdfAnnot``.
      :arg string stem: prefix for the generated name.

   .. method:: AddOcObject(PdfDocument pdf, PdfObj reference, int xref)

      Add an optional-content object reference to a dictionary.

      :arg pdf: the native ``PdfDocument``.
      :arg reference: the ``PdfObj`` dictionary to update.
      :arg int xref: xref of the :data:`OCG` / :data:`OCMD`.

   .. method:: BinFromBuffer(FzBuffer buffer)

      Copy an ``FzBuffer`` into a ``byte[]``.

      :arg FzBuffer buffer: source buffer.
      :rtype: ``byte[]``

   .. method:: BufferFromBytes(byte[] data)

      Make an ``FzBuffer`` from a ``byte[]``.

      :arg byte[] data: source bytes.
      :rtype: ``FzBuffer``

   .. method:: CompressBuffer(FzBuffer inbuffer)

      Compress an ``FzBuffer`` into a new buffer.

      :arg FzBuffer inbuffer: source buffer.
      :rtype: ``FzBuffer``

   .. method:: ColorCount(FzPixmap pm, dynamic clip)

      Return count of each color.

      :arg FzPixmap pm: source pixmap
      :arg Rect clip: count colors in clip area of source pixmaps.

      :returns: return count of each color.

   .. method:: ConstructLabel(string style, string prefix, int pno)

      Construct a label based on style, prefix and page number.

      :arg string style: type of style for label. That includes ``D``, ``r``, ``R``, ``a``, ``A``.
      :arg string prefix: added prefix to label
      :arg int pno: translate `pno` to letter according to the style

      :rtype: `string`
      :returns: styled label

   .. method:: DecodeRawUnicodeEscape(FzBuffer s)

   .. method:: DecodeRawUnicodeEscape(string s)

      Decode raw unicode

   .. method:: DoLinks(Document doc1, Document doc2, int fromPage: -1, int toPage: -1, int startAt: -1)

      Insert links contained in copied page range into destination PDF.

   .. method:: EnsureIdentity(Document pdf)

      Store ID in PDF trailer

   .. method:: ExpandFontName(string fontname)

      Make `/DA` string of annotation

      :returns: expand font name. For example, if `fontname` starts with `co` or `Co`, returns `Cour`

   .. method:: GetId()

      Count numbers and return unique id on one process

      :rtype: `int`
      :returns: unique number

   .. method:: GetAllContents(Page page)

      All `/Contents` streams concatenated to one bytes object.

      :arg Page page: Page object to get all streams

      :rtype: `byte[]`

   .. method:: GetAnnotByName(Page page, string name)

      Retrieve annotation by name (/NM key)

      :arg Page page: Page object containing annotations.
      :arg string name: annotation name. Looping annotations in page, that find the annotation which has name as `ID`.

      :rtype: ``PdfAnnot``
      :returns: native ``PdfAnnot`` that has the name.

   .. method:: GetArea(Rect rect, string unit: "px")

      Calculate area of rectangle. Parameter is one of 'px' (default), 'in', 'cm', or 'mm'.

      :arg Rect rect: rectangle calculated area
      :arg string unit: unit used in rect. default is `px`, there are other units like `cm`, `mm`.

      :rtype: `float`
      :returns: area of rectangle

   .. method:: GetBorderStyle(string style)

      Return int meaning ``PdfObj`` "border style" from string type.

      :arg string style: border type in format of style. style can be one of 'B', 'D', 'I', 'U', 'S' or lowercases.
      :returns: return int from border pdfobj.

   .. method:: GetColors(string name)

      Retrieve the red, green, blue triple of a color name.

      :arg string name: color name
      :rtype: float[]
      :returns: return float array equal to color name. If invalid color name, return (1, 1, 1) - `white`.

   .. method:: GetColorHSV(string name)

      Retrieve the hue, saturation, value triple of a color name.

      :returns: a triple (degree, percent, percent). If not found (-1, -1, -1) is returned.

   .. method:: GetColorInfoList()

      Return Tuples containing of color name, red, green, blue color values.

   .. method:: GetDestString(int xref, int dDict)

   .. method:: GetDestString(int xref, float dDict)

   .. method:: GetDestString(int xref, LinkInfo dDict)

      Calculate the PDF action string.

      :arg int xref: the :data:`xref` of the link pdfobj.
      :arg int dDict: one parameter of coordinate positioned in PDF
      :arg float dDict: one parameter of coordinate positioned in PDF
      :arg dDict: a :class:`LinkInfo` with Kind, From, To, Page, Xref, ...

      :returns: string of PDF action

   .. method:: GetFieldTypeText(int wtype)

      Return field type string from int type.

   .. method:: GetFontProperties(Document doc, int xref)

      Return properties of the font having xref in PDF. Properties are 'Name', 'Extension', 'Type', 'Asc', 'Desc'.

      :arg int xref: the :data:`xref` of the font
      :arg Document doc: source PDF that has the font.

      :rtype: Tuple(string, string, string, float, float)
      :returns: properties of the font.

   .. method:: GetGlyphText()

      Adobe Glyph List function

   .. method:: GetImageExtension(int type)

      Return extension for MuPDF image type.

   .. method:: GetLinkText(Page page, LinkInfo link)

      Define skeletons for /Annots object texts. *link* is a :class:`LinkInfo`.

      :returns: annot string.

   .. method:: GetTextWithLayout(Page page, Rect clip: null, int flags: 0, int tolerance: 5)

      Retrieves the text content of a page that retains layout. Positioning of text is adjusted by spaces.

      :arg Page page: The page instance.
      :arg Rect clip: Specify a region to consider within the page rectangle and ignore the rest. Default `null` is the full page.
      :arg int flags: Indicator bits to control whether to include images or how text should be handled with respect to white spaces and ligatures.
      :arg int tolerance: Neighborhood threshold.

      :rtype: string
      :return: a string containing the text with layout applied.

   .. method:: GetTables(Page page, Rect clip: null, string vertical_strategy: "lines", string horizontal_strategy: "lines", List<Edge> vertical_lines: null, List<Edge> horizontal_lines: null, float snap_tolerance: TableFlags.TABLE_DEFAULT_SNAP_TOLERANCE, float snap_x_tolerance: 0.0f, float snap_y_tolerance: 0.0f, float join_tolerance: TableFlags.TABLE_DEFAULT_JOIN_TOLERANCE, float join_x_tolerance: 0.0f, float join_y_tolerance: 0.0f, float edge_min_length: 3.0f, float min_words_vertical: TableFlags.TABLE_DEFAULT_MIN_WORDS_VERTICAL, float min_words_horizontal: TableFlags.TABLE_DEFAULT_MIN_WORDS_HORIZONTAL, float intersection_tolerance: 3.0f, float intersection_x_tolerance: 0.0f, float intersection_y_tolerance: 0.0f, float text_tolerance: 3.0f, float text_x_tolerance: 3.0f, float text_y_tolerance: 3.0f, string strategy: null, List<Line> add_lines: null, bool use_layout: true, bool union: false, bool refine: false)

      Find tables on the page and return a list with related information. Typically, the default values of the many parameters will be sufficient. Adjustments should ever only be needed in corner case situations.

      :arg Page page: The page instance to use for table detection.

      :arg Rect clip: specify a region to consider within the page rectangle and ignore the rest. Default ``null`` is the full page.

      :arg str strategy: Request a **table detection** strategy. Valid values are "lines", "lines_strict" and "text".

         Default is **"lines"** which uses all vector graphics on the page to detect grid lines.

         Strategy **"lines_strict"** ignores borderless rectangle vector graphics. Sometimes single text pieces have background colors which may lead to false columns or lines. This strategy ignores them and can thus increase detection precision.

         If **"text"** is specified, text positions are used to generate "virtual" column and / or row boundaries. Use ``min_words_vertical`` / ``min_words_horizontal`` to request the number of words for considering their coordinates.

         Use parameters ``vertical_strategy`` and ``horizontal_strategy`` **instead** for a more fine-grained treatment of the dimensions.

         Strategy does **not** turn layout analysis off. Line-based detection only is ``use_layout: false``.

      :arg string vertical_strategy: vertical grid detection strategy. Same values as ``strategy``. Default ``"lines"``.
      :arg string horizontal_strategy: horizontal grid detection strategy. Same values as ``strategy``. Default ``"lines"``.
      :arg List<Edge> vertical_lines: explicit vertical edges when the strategy is ``"explicit"``.
      :arg List<Edge> horizontal_lines: explicit horizontal edges when the strategy is ``"explicit"``.
      :arg List<Line> add_lines: additional ``Line`` objects considered during detection.

      :arg float snap_tolerance: Any two horizontal lines whose y-values differ by no more than this value will be **snapped** into one. Accordingly for vertical lines. Default is 3. Separate values can be specified instead for the dimensions, using ``snap_x_tolerance`` and ``snap_y_tolerance``.

      :arg float join_tolerance: Any two lines will be **joined** to one if the end and the start points differ by no more than this value (in points). Default is 3. Instead of this value, separate values can be specified for the dimensions using ``join_x_tolerance`` and ``join_y_tolerance``.

      :arg float edge_min_length: Ignore a line if its length does not exceed this value (points). Default is 3.

      :arg float min_words_vertical: relevant for vertical strategy option "text": at least this many words must coincide to establish a **virtual column** boundary.

      :arg float min_words_horizontal: relevant for horizontal strategy option "text": at least this many words must coincide to establish a **virtual row** boundary.

      :arg float intersection_tolerance: When combining lines into cell borders, orthogonal lines must be within this value (points) to be considered intersecting. Default is 3. Instead of this value, separate values can be specified for the dimensions using ``intersection_x_tolerance`` and ``intersection_y_tolerance``.

      :arg float text_tolerance: Characters will be combined into words only if their distance is no larger than this value (points). Default is 3. Instead of this value, separate values can be specified for the dimensions using ``text_x_tolerance`` and ``text_y_tolerance``.

      :arg bool use_layout: when ``true`` (default), layout analysis gates or completes line-based detection. Pass ``false`` for line-based detection only. ``strategy`` does not change this.
      :arg bool union: when ``true``, fuse layout tables with line-based tables. Off by default. Requires layout analysis.
      :arg bool refine: when ``true``, attach span placements to detected tables. Off by default.

      :rtype: List
      :return: a list of ``Table``

   .. method:: GetWidgetProperties(Annot annot, Widget widget)

      Populate a Widget object with the values from a PDF form field.

      :returns: Widget object.

   .. method:: InsertContents(Page page, byte[] newCont, int overlay: 1)

      Insert a buffer as a new separate /Contents object of a page.

      1. Create a new stream object from buffer 'newcont'
      2. If /Contents already is an array, then just prepend or append this object
      3. Else, create new array and put old content obj and this object into it.
         If the page had no /Contents before, just create a 1-item array.

      :returns: xref of the content.

   .. method:: Integer2Letter(int i)

      Return letter sequence string for integer i.

   .. method:: Integer2Roman(int i)

      Return roman numeral for integer i.

   .. method:: MeasureString(string text, string fontFile, string fontName, float fontSize: 11.0f, int encoding: 0)

      Calculate the width of the text.

      :arg string text: target text.
      :arg string fontFile: must pass font file to calculate the width. MuPDF.NET doesn't support inner font resource, so must specify external font path.
      :arg string fontName: must specify with font file together.
      :arg float fontSize: font size. default is 11.0f.
      :arg int encoding: encoding type.

   .. method:: MergeRange(Document docDes, Document docSrc, int spage, int epage, int apage, int rotate, bool links, bool annots, int showProgress, Graftmap graftmap)

      Copy a range of pages (spage, epage) from a source PDF to a specified location (apage) of the target PDF. If spage > epage, the sequence of source pages is reversed.

   .. method:: NormalizeRotation(int rotate)

      Return normalized /Rotate value:one of 0, 90, 180, 270.

   .. method:: RuleDict((int, string) item)

      Make a Label from a PDF page label rule.

      :arg Tuple(int, string) item: a tuple (pno, rule) with the start page number and the rule string like <</S/D...>>.
      :returns: ``Dictionary<string, object>`` with keys ``startpage``, ``prefix``, ``style``, ``firstpagenum``. See :class:`Label` for the object form.
   .. _Utils_ReadBarcodes:

   .. method:: ReadBarcodes(Page page, Rect clip = null, bool decodeEmbeddedOnly = false, BarcodeFormat type = BarcodeFormat.ALL, bool tryHarder = true, bool tryInverted = false, bool pureBarcode = false, bool multi = true, bool autoRotate = true)

      Read barcodes from page.

      :arg Page page: The page to read barcodes from.
      :arg Rect clip: The area to read from on the page. If `null` read the whole page.
      :arg bool decodeEmbeddedOnly: Decode barcodes only from embedded images in the PDF resources.
      :arg BarcodeFormat type: :ref:`Barcode type <Barcode_BarcodeFormat>` to decode. Default is ``ALL``.
      :arg bool tryHarder: Spend more time to try to find a barcode; optimize for accuracy, not speed.
      :arg bool tryInverted: Try to decode as inverted image.
      :arg bool pureBarcode: Image is a pure monochrome image of a barcode.
      :arg bool multi: Try to read multi barcodes on page.
      :arg bool autoRotate: Indicate whether the image should be automatically rotated. Rotation is supported for 90, 180 and 270 degrees.

      :rtype: `List<Barcode>`
      :returns: a list of :doc:`../classes/Barcode` objects.

   .. method:: ReadBarcodes(string imageFile, Rect clip = null, BarcodeFormat type = BarcodeFormat.ALL, bool tryHarder = true, bool tryInverted = false, bool pureBarcode = false, bool multi = true, bool autoRotate = true)

      Read barcodes from an image file.

      :arg Page page: The page to read barcodes from.
      :arg Rect clip: The area to read from on the page. If `null` read the whole image.
      :arg bool decodeEmbeddedOnly: Decode barcodes only from embedded images in the PDF resources.
      :arg BarcodeFormat type: :ref:`Barcode type <Barcode_BarcodeFormat>` to decode. Default is ``ALL``.
      :arg bool tryHarder: Spend more time to try to find a barcode; optimize for accuracy, not speed.
      :arg bool tryInverted: Try to decode as inverted image.
      :arg bool pureBarcode: Image is a pure monochrome image of a barcode.
      :arg bool multi: Try to read multi barcodes on page.
      :arg bool autoRotate: Indicate whether the image should be automatically rotated. Rotation is supported for 90, 180 and 270 degrees.

      :rtype: `List<Barcode>`
      :returns: a list of :doc:`../classes/Barcode` objects.
   .. _Utils_WriteBarcode:

   .. method:: WriteBarcode(Page page, Rect clip, string text, BarcodeFormat type, string characterSet = null, bool disableEci = false, bool forceFitToRect = false, bool pureBarcode = false, int marginLeft = 0, int marginTop = 0, int marginRight = 0, int marginBottom = 0, int narrowBarWidth = 0)

      Write a barcode to a PDF page.

      Creates a barcode at the supplied rectangle `clip` on the supplied `page`.

      :arg Page page: The page to save the barcode image to.
      :arg Rect clip: The area to create the barcode on the page.
      :arg string text: Contents to write.
      :arg BarcodeFormat type: Format to encode; See: :ref:`BarcodeFormat <Barcode_BarcodeFormat>`.
      :arg string characterSet: Use a specific character set for binary encoding (if supported by the selected barcode format).
      :arg bool disableEci: Don't generate ECI segment if non-default character set is used.
      :arg bool forceFitToRect: Resize output barcode image width/height into `clip` region.
      :arg bool pureBarcode: Don't put the content string into the output image.
      :arg int marginLeft: Specifies margin left in pixels.
      :arg int marginTop: Specifies margin top in pixels.
      :arg int marginRight: Specifies margin right in pixels.
      :arg int marginBottom: Specifies margin bottom in pixels.
      :arg int narrowBarWidth: The width of the narrow bar in pixels.

   .. method:: WriteBarcode(string imageFile, string text, BarcodeFormat type, int width = 300, int height = 300, string characterSet = null, bool disableEci = false, bool forceFitToRect = false, bool pureBarcode = false, int marginLeft = 0, int marginTop = 0, int marginRight = 0, int marginBottom = 0, int narrowBarWidth = 0)

      Write a barcode to an image file.

      :arg string imageFile: The image file to save the barcode image to.
      :arg string text: Contents to write.
      :arg BarcodeFormat type: Format to encode; See: :ref:`BarcodeFormat <Barcode_BarcodeFormat>`.
      :arg int width: Width of image file.
      :arg int height: Height of image file.
      :arg string characterSet: Use a specific character set for binary encoding (if supported by the selected barcode format).
      :arg bool disableEci: Don't generate ECI segment if non-default character set is used.
      :arg bool forceFitToRect: Resize output barcode image using `width`/`height` params.
      :arg bool pureBarcode: Don't put the content string into the output image.
      :arg int marginLeft: Specifies margin left in pixels.
      :arg int marginTop: Specifies margin top in pixels.
      :arg int marginRight: Specifies margin right in pixels.
      :arg int marginBottom: Specifies margin bottom in pixels.
      :arg int narrowBarWidth: The width of the narrow bar in pixels.

   .. method:: GetBarcodePixmap(string text, BarcodeFormat type, int width = 0, string characterSet = null, bool disableEci = false, bool pureBarcode = false, int marginLeft = 0, int marginTop = 0, int marginRight = 0, int marginBottom = 0, int narrowBarWidth = 0)

      Creates a barcode image as a `Pixmap`.

      Note, image height is automatically calculated by maintaining aspect ratio set by the `width` parameter. A width of `0` returns the a full scale representation.

      :arg string text: Contents to write.
      :arg BarcodeFormat type: Format to encode; See: :ref:`BarcodeFormat <Barcode_BarcodeFormat>`.
      :arg int width: Width of image file.
      :arg string characterSet: Use a specific character set for binary encoding (if supported by the selected barcode format).
      :arg bool disableEci: Don't generate ECI segment if non-default character set is used.
      :arg bool pureBarcode: Don't put the content string into the output image.
      :arg int marginLeft: Specifies margin left in pixels.
      :arg int marginTop: Specifies margin top in pixels.
      :arg int marginRight: Specifies margin right in pixels.
      :arg int marginBottom: Specifies margin bottom in pixels.
      :arg int narrowBarWidth: The width of the narrow bar in pixels.

      :returns: `Pixmap`

   .. method:: ReplaceBytes(byte[] src, byte[] search, byte[] replace, int limit=1)

      Replaces bytes in a source buffer against the supplied search and the replacement parameters.

      :arg byte[] src: The source bytes buffer.
      :arg byte[] search: The bytes buffer to search against.
      :arg byte[] replace: The bytes buffer to replace with.
      :arg int limit: The number of matches to make, defaults to 1.

   .. method:: SetLayout(bool useLayout)
              UseLayout(bool yes)

      Same as :meth:`MuPDF4LLM.SetLayout`. See :class:`MuPDF4LLM`. Enable or disable the layout analysis pipeline used by :meth:`Document.ToMarkdown`, :meth:`Document.ToJson`, :meth:`Document.ToText` and :meth:`Document.ToChunks`.

      :arg bool useLayout: `true` turns the pipeline on and registers a layout provider when one is available. `false` turns it off.

              Example: :doc:`Convert a PDF to Markdown </examples/markdown/index>`.

   .. attribute:: LayoutEnabled

      Same as :attr:`MuPDF4LLM.LayoutEnabled`. Whether the layout analysis pipeline is currently enabled.

      :type: bool

   .. attribute:: LayoutAvailable

      Same as :attr:`MuPDF4LLM.LayoutAvailable`. Whether a layout provider is currently registered (the layout worker could be started).

      :type: bool

      Example: :doc:`Convert a PDF to layout JSON </examples/json/index>`.

   .. attribute:: RapidOcrAvailable

      `true` when RapidOCR initialized successfully on this runtime. On .NET 8, RapidOCR comes with the MuPDF.NET package. See :doc:`/ocr/index`.

      :type: bool

      Example: :ref:`Print whether RapidOCR, Tesseract tessdata, and the layout worker are available <print-whether-rapidocr-tesseract-tessdata-and-the-layout-worker-are-available>`.

   .. method:: LlamaMarkdownReader(Func<Dictionary<string, object>, Dictionary<string, object>> metaFilter: null)

      Returns a :class:`PDFMarkdownReader` for LlamaIndex-style page documents.

      :arg metaFilter: optional callback that transforms per-page metadata before documents are returned.

      Example: :doc:`Load LlamaIndex documents (one per page) </examples/llamareader/index>`.

   .. method:: GetKeyValues(Document doc, bool includeXrefs: false)
              GetKeyValues(string path, bool includeXrefs: false)

      Extract form fields and their current values from a PDF. Push buttons are skipped. The path overload opens the file, reads the fields, and closes it.

      :arg Document doc: an open document.
      :arg bool includeXrefs: also return the :data:`xref` of each field.

      :rtype: `Dictionary<string, Dictionary<string, object>>`
      :returns: the same structure as :meth:`Document.GetKeyValues`.

              Example: :doc:`Extract form field names and values </examples/getkeyvalues/index>`.

   .. method:: ToMarkdown(Document doc, bool header: true, bool footer: true, List<int> pages: null, bool writeImages: false, bool embedImages: false, string imagePath: "", string imageFormat: "png", string filename: "", bool forceText: true, bool pageChunks: false, bool pageSeparators: false, int dpi: 150, int ocrDpi: 150, float pageWidth: 612, float? pageHeight: null, bool ignoreCode: false, bool showProgress: false, bool useOcr: true, string ocrLanguage: "eng", bool forceOcr: false, OcrPageFunction ocrFunction: null, string tableOutput: "markdown", float? edgeThreshold: null, string invisibleText: null)
              ToMarkdown(string path, bool header: true, bool footer: true, List<int> pages: null, bool writeImages: false, bool embedImages: false, string imagePath: "", string imageFormat: "png", string filename: "", bool forceText: true, bool pageChunks: false, bool pageSeparators: false, int dpi: 150, int ocrDpi: 150, float pageWidth: 612, float? pageHeight: null, bool ignoreCode: false, bool showProgress: false, bool useOcr: true, string ocrLanguage: "eng", bool forceOcr: false, OcrPageFunction ocrFunction: null, string tableOutput: "markdown", float? edgeThreshold: null, string invisibleText: null)

      Convert a document, or a supported file path, to Markdown. Same options as :meth:`Document.ToMarkdown`.

      :arg Document doc: an open document.
      :arg string path: path of a supported document. The file is opened, converted, and closed.
      :arg bool header: *(layout mode)* include page-header regions in the output.
      :arg bool footer: *(layout mode)* include page-footer regions in the output.
      :arg List<int> pages: 0-based page numbers to process. `null` processes all pages.
      :arg bool writeImages: write images to files in ``imagePath`` and insert Markdown image references.
      :arg bool embedImages: embed images in the Markdown as base64 data. Cannot be combined with ``writeImages``.
      :arg string imagePath: folder for image files written when ``writeImages`` is `true`.
      :arg string imageFormat: image file format, for example `"png"` or `"jpg"`.
      :arg string filename: base file name for written images.
      :arg bool forceText: also extract text that sits on top of image regions.
      :arg bool pageChunks: return a JSON string with one entry per page instead of a single Markdown string.
      :arg bool pageSeparators: insert separator lines between pages.
      :arg int dpi: resolution of extracted images.
      :arg int ocrDpi: *(layout mode)* resolution at which pages are rendered for OCR.
      :arg float pageWidth: *(legacy mode)* page width used to lay out reflowable documents.
      :arg float? pageHeight: *(legacy mode)* page height for reflowable documents.
      :arg bool ignoreCode: do not format monospaced text as code blocks.
      :arg bool showProgress: print a progress indicator while converting.
      :arg bool useOcr: *(layout mode)* run OCR on pages where it is likely to help.
      :arg string ocrLanguage: *(layout mode)* Tesseract language code(s).
      :arg bool forceOcr: *(layout mode)* OCR every page.
      :arg OcrPageFunction ocrFunction: *(layout mode)* custom OCR callback with signature `void(Page page, int ocrDpi, string ocrLanguage, bool keepOcrText)`. `null` uses the built-in OCR engine. ``keepOcrText`` keeps a previous OCR layer (`true`) or replaces it (`false`). See :doc:`/ocr/index`.
      :arg string tableOutput: `"markdown"` (default) or `"html"` table rendering.
      :arg float? edgeThreshold: *(layout mode)* optional edge threshold passed to the layout analysis.
      :arg string invisibleText: how to treat text drawn with fill alpha 0. Same values as :meth:`Document.ToMarkdown`: ``null`` / ``"IGNORE"``, ``"KEEP"``, ``"KEEP_UNLESS_VISIBLE_TEXT_EXISTS"``.

      :rtype: `string`
      :returns: the Markdown text, or a JSON string of page chunks when *pageChunks* is `true`.

   .. method:: MarkdownToPdf(string mdPath, string userCss: null, Rect pageRect: default, float[] margins: null, Archive archive: null, string outputPath: null)

      Render a Markdown file to a PDF using :ref:`Story`.

      :arg string mdPath: path to the Markdown file.
      :arg string userCss: optional CSS applied to the Story.
      :arg Rect pageRect: page size. Default uses the Story default page.
      :arg float[] margins: optional page margins.
      :arg Archive archive: optional archive for fonts and images.
      :arg string outputPath: if set, the PDF is also written to this path.

      :rtype: :class:`Document`
      :returns: the generated PDF as an open document.

      Example: :doc:`Render Markdown as a PDF </examples/markdowntopdf/index>`.

   .. method:: LoadAiAsync(IEnumerable<string> pdfPaths, MicrosoftAIConnectorOptions options: null, CancellationToken cancellationToken: default)

      Load, chunk, embed, and index PDFs for AI / RAG workflows.

      :arg pdfPaths: PDF file paths to index.
      :arg options: pipeline options. Use :meth:`CreateDevelopmentAiOptions` for samples that need no cloud keys.
      :arg cancellationToken: optional cancellation.

      :rtype: :class:`AiDocumentCollection`
      :returns: a collection on which you can call :meth:`AiDocumentCollection.AskAsync`, :meth:`AiDocumentCollection.SummarizeAsync` and :meth:`AiDocumentCollection.SearchAsync`.

      Example: :doc:`Index PDFs then Ask, Search, and Summarize </examples/loadai/index>`.

   .. method:: CreateDevelopmentAiOptions(IChatClient chatClient: null, int embeddingDimensions: 128)

      In-memory AI pipeline options for tests and samples (hash embeddings, no cloud keys).

      :arg chatClient: optional chat client. Samples can pass a local ``IChatClient``.
      :arg int embeddingDimensions: embedding size for the development hasher.

      :returns: options suitable for :meth:`LoadAiAsync`.

      Example: :doc:`Index PDFs then Ask, Search, and Summarize </examples/loadai/index>`.

.. include:: ../footer.rst
