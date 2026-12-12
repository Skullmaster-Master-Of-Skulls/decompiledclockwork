using System;

namespace iTextSharp.text.pdf
{
	/// Implements the PostScript XObject.
	// Token: 0x020005D2 RID: 1490
	public class PdfPSXObject : PdfTemplate
	{
		/// Creates a new instance of PdfPSXObject 
		// Token: 0x0600335E RID: 13150 RVA: 0x0013E9A0 File Offset: 0x0013D9A0
		protected PdfPSXObject()
		{
		}

		/// Constructs a PSXObject
		/// @param wr
		// Token: 0x0600335F RID: 13151 RVA: 0x0013E9A8 File Offset: 0x0013D9A8
		public PdfPSXObject(PdfWriter wr)
			: base(wr)
		{
		}

		/// Gets the stream representing this object.
		///
		/// @param   compressionLevel    the compressionLevel
		/// @return the stream representing this template
		/// @since   2.1.3   (replacing the method without param compressionLevel)
		/// @throws IOException
		// Token: 0x06003360 RID: 13152 RVA: 0x0013E9B4 File Offset: 0x0013D9B4
		internal override PdfStream GetFormXObject(int compressionLevel)
		{
			PdfStream pdfStream = new PdfStream(this.content.ToByteArray());
			pdfStream.Put(PdfName.TYPE, PdfName.XOBJECT);
			pdfStream.Put(PdfName.SUBTYPE, PdfName.PS);
			pdfStream.FlateCompress(compressionLevel);
			return pdfStream;
		}

		/// Gets a duplicate of this <CODE>PdfPSXObject</CODE>. All
		/// the members are copied by reference but the buffer stays different.
		/// @return a copy of this <CODE>PdfPSXObject</CODE>
		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x06003361 RID: 13153 RVA: 0x0013E9FC File Offset: 0x0013D9FC
		public override PdfContentByte Duplicate
		{
			get
			{
				return new PdfPSXObject
				{
					writer = this.writer,
					pdf = this.pdf,
					thisReference = this.thisReference,
					pageResources = this.pageResources,
					separator = this.separator
				};
			}
		}
	}
}
