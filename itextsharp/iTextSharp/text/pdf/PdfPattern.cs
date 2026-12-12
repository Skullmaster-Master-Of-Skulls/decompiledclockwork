using System;

namespace iTextSharp.text.pdf
{
	/// A <CODE>PdfPattern</CODE> defines a ColorSpace
	///
	/// @see     PdfStream
	// Token: 0x020005D3 RID: 1491
	public class PdfPattern : PdfStream
	{
		/// Creates a PdfPattern object.
		/// @param   painter a pattern painter instance
		// Token: 0x06003362 RID: 13154 RVA: 0x0013EA4C File Offset: 0x0013DA4C
		internal PdfPattern(PdfPatternPainter painter)
			: this(painter, -1)
		{
		}

		/// Creates a PdfPattern object.
		/// @param   painter a pattern painter instance
		/// @param   compressionLevel the compressionLevel for the stream
		/// @since   2.1.3
		// Token: 0x06003363 RID: 13155 RVA: 0x0013EA58 File Offset: 0x0013DA58
		internal PdfPattern(PdfPatternPainter painter, int compressionLevel)
		{
			PdfNumber pdfNumber = new PdfNumber(1);
			PdfArray matrix = painter.Matrix;
			if (matrix != null)
			{
				base.Put(PdfName.MATRIX, matrix);
			}
			base.Put(PdfName.TYPE, PdfName.PATTERN);
			base.Put(PdfName.BBOX, new PdfRectangle(painter.BoundingBox));
			base.Put(PdfName.RESOURCES, painter.Resources);
			base.Put(PdfName.TILINGTYPE, pdfNumber);
			base.Put(PdfName.PATTERNTYPE, pdfNumber);
			if (painter.IsStencil())
			{
				base.Put(PdfName.PAINTTYPE, new PdfNumber(2));
			}
			else
			{
				base.Put(PdfName.PAINTTYPE, pdfNumber);
			}
			base.Put(PdfName.XSTEP, new PdfNumber(painter.XStep));
			base.Put(PdfName.YSTEP, new PdfNumber(painter.YStep));
			this.bytes = painter.ToPdf(null);
			base.Put(PdfName.LENGTH, new PdfNumber(this.bytes.Length));
			base.FlateCompress(compressionLevel);
		}
	}
}
