using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image
{
	// Token: 0x02000137 RID: 311
	public class Coord
	{
		// Token: 0x060009E0 RID: 2528 RVA: 0x000B3948 File Offset: 0x000B2948
		public Coord()
		{
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x000B395C File Offset: 0x000B295C
		public Coord(int x, int y)
		{
			this.x = x;
			this.y = y;
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x000B3980 File Offset: 0x000B2980
		public Coord(Coord c)
		{
			this.x = c.x;
			this.y = c.y;
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x000B39AC File Offset: 0x000B29AC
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
				PdfNamedAction.b("ꆈ", num),
				this.x,
				PdfNamedAction.b("ꖈ", num),
				this.y,
				PdfNamedAction.b("ꂈ", num)
			});
		}

		// Token: 0x04000932 RID: 2354
		public int x;

		// Token: 0x04000933 RID: 2355
		private long[] \u25D8\u007F\u00AB\u0084;

		// Token: 0x04000934 RID: 2356
		private byte[] \u2609\u00AD\u009D\u0090;

		// Token: 0x04000935 RID: 2357
		private bool \u25D8\u0088\u00A0\u0096;

		// Token: 0x04000936 RID: 2358
		private string[] \u25D8\u008D\u0099\u00A0;

		// Token: 0x04000937 RID: 2359
		public int y;
	}
}
