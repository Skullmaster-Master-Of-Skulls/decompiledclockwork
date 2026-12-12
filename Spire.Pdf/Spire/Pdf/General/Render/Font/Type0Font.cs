using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font
{
	// Token: 0x02000E3E RID: 3646
	public class Type0Font : PDFFontViewer
	{
		// Token: 0x06006C6F RID: 27759 RVA: 0x0058521C File Offset: 0x0058421C
		internal Type0Font(string A_0, spr\u23E2 A_1, PDFFontDescriptor A_2)
		{
			int num = 10;
			base..ctor(A_0, A_2);
			spr\u23E2 spr_u23E = PDFFontViewer.ᜁ(A_1, PdfNamedAction.b("첇\uef89ﾋ\ued8d\uf58fﲑ\uf093\uf795\uf697\uee99\uda9b\uf19d캟횡힣", num));
			spr\u2077 spr_u;
			if (spr_u23E is spr\u1736)
			{
				spr_u = (spr_u23E as spr\u1736).ᜅ() as spr\u2077;
			}
			else
			{
				spr_u = spr_u23E as spr\u2077;
			}
			this.ᜀ = new PDFFontViewer[spr_u.ᜈ()];
			for (int i = 0; i < spr_u.ᜈ(); i++)
			{
				this.ᜀ[i] = PDFFontViewer.ᜀ(spr_u.ᜂ(i), null);
			}
		}

		// Token: 0x06006C70 RID: 27760 RVA: 0x005852B4 File Offset: 0x005842B4
		public PDFFontViewer GetDescendantFont(int fontID)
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
			return this.ᜀ[fontID];
		}

		// Token: 0x06006C71 RID: 27761 RVA: 0x005852F8 File Offset: 0x005842F8
		protected internal override PDFGlyph GetGlyph(char src, string name)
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
			return this.GetDescendantFont(0).GetGlyph(src, name);
		}

		// Token: 0x06006C72 RID: 27762 RVA: 0x00585344 File Offset: 0x00584344
		internal override spr\u2392 GetRenderTTFont()
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return this.GetDescendantFont(0).GetRenderTTFont();
		}

		// Token: 0x04005706 RID: 22278
		private bool \u25D9\u00A3\u00A9\u00A1;

		// Token: 0x04005707 RID: 22279
		private int[] \u2609\u0095\u0090\u00A5;

		// Token: 0x04005708 RID: 22280
		private float \u25D9\u00A2\u008D\u00A9;

		// Token: 0x04005709 RID: 22281
		internal new PDFFontViewer[] ᜀ;
	}
}
