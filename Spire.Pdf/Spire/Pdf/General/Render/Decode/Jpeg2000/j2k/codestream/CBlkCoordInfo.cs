using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream
{
	// Token: 0x02000ED2 RID: 3794
	public class CBlkCoordInfo : CoordInfo
	{
		// Token: 0x06006ECB RID: 28363 RVA: 0x0059D478 File Offset: 0x0059C478
		public CBlkCoordInfo()
		{
			this.idx = new Coord();
		}

		// Token: 0x06006ECC RID: 28364 RVA: 0x0059D498 File Offset: 0x0059C498
		public CBlkCoordInfo(int m, int n)
		{
			this.idx = new Coord(n, m);
		}

		// Token: 0x06006ECD RID: 28365 RVA: 0x0059D4B8 File Offset: 0x0059C4B8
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
			return base.ToString() + PdfNamedAction.b("ꢃ\uef85\uec87\uf289놋", num) + this.idx;
		}

		// Token: 0x04005CCF RID: 23759
		private int \u2460\u008E\u009E\u008B;

		// Token: 0x04005CD0 RID: 23760
		private string[] \u25D9\u00A2\u0081\u00A1;

		// Token: 0x04005CD1 RID: 23761
		private string[] \u2609\u00A9\u009A\u00A1;

		// Token: 0x04005CD2 RID: 23762
		private bool[] \u2593\u00AE\u008A\u00AE;

		// Token: 0x04005CD3 RID: 23763
		private bool[] \u2609\u009C\u0085\u009A;

		// Token: 0x04005CD4 RID: 23764
		private int \u2460\u0089\u009C\u00A3;

		// Token: 0x04005CD5 RID: 23765
		public Coord idx;
	}
}
