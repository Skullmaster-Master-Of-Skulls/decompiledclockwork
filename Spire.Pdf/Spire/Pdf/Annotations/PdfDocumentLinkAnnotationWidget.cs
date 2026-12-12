using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.General;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the loaded document link annotation class.
	/// </summary>
	// Token: 0x020000D4 RID: 212
	public class PdfDocumentLinkAnnotationWidget : PdfStyledAnnotationWidget
	{
		/// <summary>
		/// Sets the destination of the annotation.
		/// </summary>
		// Token: 0x17000224 RID: 548
		// (set) Token: 0x0600073C RID: 1852 RVA: 0x000A2008 File Offset: 0x000A1008
		public PdfDestination Destination
		{
			set
			{
				int num = 17;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				base.Dictionary.ᜀ(PdfNamedAction.b("쮎\uf490\ue092\ue194", num), value);
			}
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x000A2068 File Offset: 0x000A1068
		internal PdfDocumentLinkAnnotationWidget(spr\u1C3E A_0, spr\u202B A_1, RectangleF A_2)
			: base(A_0, A_1)
		{
			base.Dictionary = A_0;
			this.ᜀ = A_1;
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x000A208C File Offset: 0x000A108C
		private new PdfDestination ᜀ()
		{
			int num = 6;
			PdfDestination pdfDestination;
			for (;;)
			{
				pdfDestination = null;
				if (true)
				{
				}
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return pdfDestination;
					case 1:
						if (!base.Dictionary.ᜆ(PdfNamedAction.b("삃\ue385ﮇﺉ", num)))
						{
							return pdfDestination;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case 2:
						this.ᜀ.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("삃\ue385ﮇﺉ", num)));
						num2 = 0;
						continue;
					}
					break;
				}
			}
			return pdfDestination;
		}

		// Token: 0x040006DD RID: 1757
		private string \u25D9\u009C\u00A0\u008A;

		// Token: 0x040006DE RID: 1758
		private bool \u2593\u0095\u00B0\u0088;

		// Token: 0x040006DF RID: 1759
		private int \u2609\u0083\u00A8\u00A0;

		// Token: 0x040006E0 RID: 1760
		private byte \u25D9\u008D\u00A0\u00A8;

		// Token: 0x040006E1 RID: 1761
		private new spr\u202B ᜀ;
	}
}
