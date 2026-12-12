using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream.reader
{
	// Token: 0x02000028 RID: 40
	public class PktInfo
	{
		// Token: 0x06000116 RID: 278 RVA: 0x0004DA98 File Offset: 0x0004CA98
		public PktInfo(int lyIdx, int pckIdx)
		{
			this.layerIdx = lyIdx;
			this.packetIdx = pckIdx;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0004DABC File Offset: 0x0004CABC
		public override string ToString()
		{
			int num = 4;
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
				PdfNamedAction.b("\uf281\ue583\ue585\ue387\uef89\uf88b꺍", num),
				this.packetIdx,
				PdfNamedAction.b("ꊁ것\uea85\ue987\uf389뚋", num),
				this.layerIdx,
				PdfNamedAction.b("꺁ꒃ\ue985\uee87\uec89뚋", num),
				this.cbOff,
				PdfNamedAction.b("꺁ꒃ\uea85\ued87\ue489뚋", num),
				this.cbLength,
				PdfNamedAction.b("꺁ꒃ\ue885ﶇ\ue789\ud88bﲍ\ue58fﲑ\uf793욕\uf697\uee99\uef9b꒝", num),
				this.numTruncPnts,
				PdfNamedAction.b("ꮁ躃", num)
			});
		}

		// Token: 0x0400015E RID: 350
		public int packetIdx;

		// Token: 0x0400015F RID: 351
		public int layerIdx;

		// Token: 0x04000160 RID: 352
		public int cbOff;

		// Token: 0x04000161 RID: 353
		private byte[] \u2460\u0091\u0091\u008C;

		// Token: 0x04000162 RID: 354
		private bool \u2609\u0086\u0087\u0088;

		// Token: 0x04000163 RID: 355
		private long[] \u2460\u009D\u0094\u0088;

		// Token: 0x04000164 RID: 356
		public int cbLength;

		// Token: 0x04000165 RID: 357
		private long \u2593\u00A9\u009F\u008F;

		// Token: 0x04000166 RID: 358
		public int[] segLengths;

		// Token: 0x04000167 RID: 359
		private string \u2609\u0084\u0099\u00A0;

		// Token: 0x04000168 RID: 360
		private string \u2609\u008D\u00A1\u0094;

		// Token: 0x04000169 RID: 361
		public int numTruncPnts;
	}
}
