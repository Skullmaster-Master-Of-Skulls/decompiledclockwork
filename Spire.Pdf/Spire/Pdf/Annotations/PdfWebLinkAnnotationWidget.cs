using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the loaded web link annotation class.
	/// </summary>
	// Token: 0x020000C4 RID: 196
	public class PdfWebLinkAnnotationWidget : PdfUriAnnotationWidget
	{
		// Token: 0x06000712 RID: 1810 RVA: 0x000A0ADC File Offset: 0x0009FADC
		internal PdfWebLinkAnnotationWidget(spr\u1C3E A_0, spr\u202B A_1, RectangleF A_2, string A_3)
		{
			int num = 1;
			base..ctor(A_0, A_1, A_2, A_3);
			if (A_3 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\u0b7e\ue480ﮂ\uf184", num));
			}
			base.Dictionary = A_0;
			this.ᜀ = A_1;
			base.Text = A_3;
		}

		// Token: 0x0400067F RID: 1663
		private string \u2609\u0094\u0097\u00A8;

		// Token: 0x04000680 RID: 1664
		private float \u2593\u0097\u0093\u008E;

		// Token: 0x04000681 RID: 1665
		private float \u25D9\u008F\u008C\u00A1;

		// Token: 0x04000682 RID: 1666
		private string \u2609\u009A\u0090\u0087;

		// Token: 0x04000683 RID: 1667
		private new spr\u202B ᜀ;
	}
}
