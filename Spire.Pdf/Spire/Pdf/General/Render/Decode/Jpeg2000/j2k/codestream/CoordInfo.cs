using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream
{
	// Token: 0x02000ED0 RID: 3792
	public abstract class CoordInfo
	{
		// Token: 0x06006EC5 RID: 28357 RVA: 0x0059D290 File Offset: 0x0059C290
		public CoordInfo(int ulx, int uly, int w, int h)
		{
			this.ulx = ulx;
			this.uly = uly;
			this.w = w;
			this.h = h;
		}

		// Token: 0x06006EC6 RID: 28358 RVA: 0x0059D2C0 File Offset: 0x0059C2C0
		public CoordInfo()
		{
		}

		// Token: 0x06006EC7 RID: 28359 RVA: 0x0059D2D4 File Offset: 0x0059C2D4
		public override string ToString()
		{
			int num = 6;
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
				PdfNamedAction.b("\uf183\uea85\uf087랉", num),
				this.ulx,
				PdfNamedAction.b("ꢃ\uf385\ue487\uf389놋", num),
				this.uly,
				PdfNamedAction.b("ꢃ\uf185떇", num),
				this.w,
				PdfNamedAction.b("ꢃ\uee85떇", num),
				this.h
			});
		}

		// Token: 0x04005CC1 RID: 23745
		public int ulx;

		// Token: 0x04005CC2 RID: 23746
		private long[] \u2593\u00AE\u009E\u00A9;

		// Token: 0x04005CC3 RID: 23747
		private byte \u25D8\u0086\u0082\u009E;

		// Token: 0x04005CC4 RID: 23748
		private byte[] \u2460\u00A6\u00A5\u00A7;

		// Token: 0x04005CC5 RID: 23749
		public int uly;

		// Token: 0x04005CC6 RID: 23750
		public int w;

		// Token: 0x04005CC7 RID: 23751
		private int \u2460\u008A\u0088\u0085;

		// Token: 0x04005CC8 RID: 23752
		private string \u2609\u0099\u0084\u0093;

		// Token: 0x04005CC9 RID: 23753
		public int h;
	}
}
