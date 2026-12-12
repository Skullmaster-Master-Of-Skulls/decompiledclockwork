using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream
{
	// Token: 0x02000ED1 RID: 3793
	public class PrecCoordInfo : CoordInfo
	{
		// Token: 0x06006EC8 RID: 28360 RVA: 0x0059D3A4 File Offset: 0x0059C3A4
		public PrecCoordInfo(int ulx, int uly, int w, int h, int xref, int yref)
			: base(ulx, uly, w, h)
		{
			this.xref = xref;
			this.yref = yref;
		}

		// Token: 0x06006EC9 RID: 28361 RVA: 0x0059D3CC File Offset: 0x0059C3CC
		public PrecCoordInfo()
		{
		}

		// Token: 0x06006ECA RID: 28362 RVA: 0x0059D3E0 File Offset: 0x0059C3E0
		public override string ToString()
		{
			int num = 11;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return string.Concat(new object[]
			{
				base.ToString(),
				PdfNamedAction.b("ꖈꮊ\uf58cﶎ\uf490\uf592ꢔ", num),
				this.xref,
				PdfNamedAction.b("ꖈꮊ\uf48cﶎ\uf490\uf592ꢔ", num),
				this.yref
			});
		}

		// Token: 0x04005CCA RID: 23754
		public int xref;

		// Token: 0x04005CCB RID: 23755
		private long[] \u2460\u00AD\u009C\u0089;

		// Token: 0x04005CCC RID: 23756
		private int[] \u2593\u0086\u008E\u008E;

		// Token: 0x04005CCD RID: 23757
		private int[] \u25D8\u0098\u00A0\u0085;

		// Token: 0x04005CCE RID: 23758
		public int yref;
	}
}
