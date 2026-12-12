using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream
{
	// Token: 0x02000ECD RID: 3789
	public class PrecInfo
	{
		// Token: 0x06006EC3 RID: 28355 RVA: 0x0059D0AC File Offset: 0x0059C0AC
		public PrecInfo(int r, int ulx, int uly, int w, int h, int rgulx, int rguly, int rgw, int rgh)
		{
			this.r = r;
			this.ulx = ulx;
			this.uly = uly;
			this.w = w;
			this.h = h;
			this.rgulx = rgulx;
			this.rguly = rguly;
			this.rgw = rgw;
			this.rgh = rgh;
			if (r == 0)
			{
				this.cblk = new CBlkCoordInfo[1][][];
				this.nblk = new int[1];
				return;
			}
			this.cblk = new CBlkCoordInfo[4][][];
			this.nblk = new int[4];
		}

		// Token: 0x06006EC4 RID: 28356 RVA: 0x0059D13C File Offset: 0x0059C13C
		public override string ToString()
		{
			int num = 12;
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
				PdfNamedAction.b("ﾉ\ue08b\uf68d궏", num),
				this.ulx,
				PdfNamedAction.b("ꚉ曆\ue28d\ue98f꾑", num),
				this.uly,
				PdfNamedAction.b("ꚉﮋ뎍", num),
				this.w,
				PdfNamedAction.b("ꚉ\ue48b뎍", num),
				this.h,
				PdfNamedAction.b("ꚉﺋ\ue98d\ue58fﺑ\uec93ꮕ", num),
				this.rgulx,
				PdfNamedAction.b("ꚉﺋ\ue98d\ue58fﺑ\ued93ꮕ", num),
				this.rguly,
				PdfNamedAction.b("ꚉﺋ\ue98d\ue78f꾑", num),
				this.rgw,
				PdfNamedAction.b("ꚉﺋ\ue98d\uf88f꾑", num),
				this.rgh
			});
		}

		// Token: 0x04005C75 RID: 23669
		public int rgulx;

		// Token: 0x04005C76 RID: 23670
		public int rguly;

		// Token: 0x04005C77 RID: 23671
		public int rgw;

		// Token: 0x04005C78 RID: 23672
		private bool[] \u2460\u009B\u008C\u007F;

		// Token: 0x04005C79 RID: 23673
		public int rgh;

		// Token: 0x04005C7A RID: 23674
		public int ulx;

		// Token: 0x04005C7B RID: 23675
		public int uly;

		// Token: 0x04005C7C RID: 23676
		public int w;

		// Token: 0x04005C7D RID: 23677
		private byte[] \u25D8\u0095ª\u0096;

		// Token: 0x04005C7E RID: 23678
		public int h;

		// Token: 0x04005C7F RID: 23679
		private string \u2609\u008D\u00A6\u0098;

		// Token: 0x04005C80 RID: 23680
		private int[] \u2609\u00AC\u0087\u008A;

		// Token: 0x04005C81 RID: 23681
		public int r;

		// Token: 0x04005C82 RID: 23682
		public CBlkCoordInfo[][][] cblk;

		// Token: 0x04005C83 RID: 23683
		private long \u25D9\u0081\u0098\u0090;

		// Token: 0x04005C84 RID: 23684
		public int[] nblk;
	}
}
