using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xunit;

namespace MuPDF.NET.Test
{
    [Collection("MuPDF.NET native")]
    public class TestConvertToPdf
    {
        static Document SizedPdf()
        {
            var doc = new Document();
            for (int i = 0; i < 4; i++)
                doc.NewPage(width: 100 * (i + 1), height: 500);
            return doc;
        }

        static float[] Widths(byte[] pdfBytes)
        {
            using var doc = new Document(pdfBytes, "pdf");
            return doc.Select(p => p.Rect.Width).ToArray();
        }

        [Fact]
        public void test_convert_to_pdf_page_subset()
        {
            using var doc = SizedPdf();
            Assert.Equal(new float[] { 100, 200, 300, 400 }, Widths(doc.ConvertToPdf()));
            Assert.Equal(new float[] { 100, 200, 300 }, Widths(doc.ConvertToPdf(fromPage: 0, toPage: 2)));
            Assert.Equal(new float[] { 200 }, Widths(doc.ConvertToPdf(fromPage: 1, toPage: 1)));
            Assert.Equal(new float[] { 300, 400 }, Widths(doc.ConvertToPdf(fromPage: 2, toPage: 3)));
            Assert.Equal(new float[] { 400, 300, 200 }, Widths(doc.ConvertToPdf(fromPage: 3, toPage: 1)));
        }

        [Fact]
        public void test_convert_to_pdf_page_subset_links()
        {
            using var doc = SizedPdf();
            doc[1].InsertLink(new Dictionary<string, object>
            {
                ["kind"] = Constants.LinkGoto,
                ["from"] = new Rect(10, 10, 50, 50),
                ["page"] = 3,
            });
            doc[1].InsertLink(new Dictionary<string, object>
            {
                ["kind"] = Constants.LinkGoto,
                ["from"] = new Rect(10, 60, 50, 100),
                ["page"] = 0,
            });
            doc[2].InsertLink(new Dictionary<string, object>
            {
                ["kind"] = Constants.LinkUri,
                ["from"] = new Rect(10, 10, 50, 50),
                ["uri"] = "https://pymupdf.io/",
            });
            using var src = new Document(doc.ToBytes(), "pdf");
            using var pdf = new Document(src.ConvertToPdf(fromPage: 1, toPage: 3), "pdf");
            var links0 = pdf[0].GetLinks();
            Assert.Equal(new[] { (LinkType)Constants.LinkGoto }, links0.Select(l => l.Kind));
            Assert.Equal(2, links0[0].Page);
            var links1 = pdf[1].GetLinks();
            Assert.Equal(new[] { "https://pymupdf.io/" }, links1.Select(l => l.Uri));
            Assert.Empty(pdf[2].GetLinks());
        }

        /// <summary>Each frame of a multi-frame TIFF can be converted on its own.</summary>
        [Fact]
        public void test_convert_to_pdf_image_frame()
        {
            // Python uses PIL to write a 3-frame TIFF. C# writes the same uncompressed grayscale IFDs.
            int[] widths = { 24, 48, 72 };
            const int height = 30;
            byte[] tiff = UncompressedGrayscaleTiff(widths, height, 90);
            using var img = new Document(tiff, "tiff");
            Assert.Equal(3, img.PageCount);
            for (int pno = 0; pno < img.PageCount; pno++)
            {
                using var pdf = new Document(img.ConvertToPdf(fromPage: pno, toPage: pno), "pdf");
                Assert.Equal(1, pdf.PageCount);
                Assert.Equal(img[pno].Rect, pdf[0].Rect);
            }
        }

        static byte[] UncompressedGrayscaleTiff(int[] widths, int height, byte fill)
        {
            using var ms = new MemoryStream();
            using var bw = new BinaryWriter(ms);
            bw.Write((ushort)0x4949);  // little-endian
            bw.Write((ushort)42);
            bw.Write(0u);  // first IFD offset, patched below

            var stripOffsets = new uint[widths.Length];
            for (int i = 0; i < widths.Length; i++)
            {
                stripOffsets[i] = (uint)ms.Position;
                var data = new byte[widths[i] * height];
                Array.Fill(data, fill);
                bw.Write(data);
            }

            var ifdOffsets = new uint[widths.Length];
            var nextIfdSlots = new long[widths.Length];
            for (int i = 0; i < widths.Length; i++)
            {
                if ((ms.Position & 1) != 0)
                    bw.Write((byte)0);
                ifdOffsets[i] = (uint)ms.Position;
                bw.Write((ushort)9);
                WriteTiffTag(bw, 256, 3, 1, (uint)widths[i]);
                WriteTiffTag(bw, 257, 3, 1, (uint)height);
                WriteTiffTag(bw, 258, 3, 1, 8);
                WriteTiffTag(bw, 259, 3, 1, 1);
                WriteTiffTag(bw, 262, 3, 1, 1);
                WriteTiffTag(bw, 273, 4, 1, stripOffsets[i]);
                WriteTiffTag(bw, 277, 3, 1, 1);
                WriteTiffTag(bw, 278, 3, 1, (uint)height);
                WriteTiffTag(bw, 279, 4, 1, (uint)(widths[i] * height));
                nextIfdSlots[i] = ms.Position;
                bw.Write(0u);
            }

            ms.Position = 4;
            bw.Write(ifdOffsets[0]);
            for (int i = 0; i < widths.Length; i++)
            {
                ms.Position = nextIfdSlots[i];
                bw.Write(i + 1 < widths.Length ? ifdOffsets[i + 1] : 0u);
            }
            return ms.ToArray();
        }

        static void WriteTiffTag(BinaryWriter bw, ushort tag, ushort type, uint count, uint value)
        {
            bw.Write(tag);
            bw.Write(type);
            bw.Write(count);
            bw.Write(value);
        }
    }
}
