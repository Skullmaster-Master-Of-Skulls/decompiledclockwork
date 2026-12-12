using System;
using System.Drawing;

namespace Spire.Pdf.Graphics
{
	// Token: 0x02000EEC RID: 3820
	public class PdfLayoutHTMLResult : PdfLayoutResult
	{
		// Token: 0x0600709C RID: 28828 RVA: 0x005B3D40 File Offset: 0x005B2D40
		internal PdfLayoutHTMLResult(PdfPageBase A_0, RectangleF A_1, RectangleF A_2)
			: base(A_0, A_1)
		{
			this.ᜀ = A_2;
		}

		/// <summary>
		/// The actual bounds of the html view. It may larger than Bounds
		/// </summary>
		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x0600709D RID: 28829 RVA: 0x005B3D5C File Offset: 0x005B2D5C
		public RectangleF HTMLViewBounds
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜀ;
			}
		}

		// Token: 0x04005D74 RID: 23924
		private bool \u25D8\u009D\u008F\u00A2;

		// Token: 0x04005D75 RID: 23925
		private byte \u25D9\u00A4\u0087\u008A;

		// Token: 0x04005D76 RID: 23926
		private float \u2593\u00AB\u00A9\u009A;

		// Token: 0x04005D77 RID: 23927
		private RectangleF ᜀ;
	}
}
