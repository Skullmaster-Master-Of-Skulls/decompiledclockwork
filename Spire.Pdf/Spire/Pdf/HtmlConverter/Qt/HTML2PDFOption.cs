using System;

namespace Spire.Pdf.HtmlConverter.Qt
{
	// Token: 0x02000CE3 RID: 3299
	internal struct HTML2PDFOption
	{
		// Token: 0x04004A75 RID: 19061
		public int Resolution;

		/// Size
		// Token: 0x04004A76 RID: 19062
		public Size InitViewSize;

		/// Size
		// Token: 0x04004A77 RID: 19063
		public Size PageSize;

		/// Margins
		// Token: 0x04004A78 RID: 19064
		public Margins PageMargins;

		/// PdfLayoutType
		// Token: 0x04004A79 RID: 19065
		public PdfLayoutType Layout;

		/// Clip
		// Token: 0x04004A7A RID: 19066
		public Clip FitToPage;

		/// Clip
		// Token: 0x04004A7B RID: 19067
		public Clip FitToHtml;

		/// Clip
		// Token: 0x04004A7C RID: 19068
		public Clip TrimPage;

		// Token: 0x04004A7D RID: 19069
		public bool JavascriptEnabled;

		/// int
		// Token: 0x04004A7E RID: 19070
		public int LoadHtmlTimeout;
	}
}
