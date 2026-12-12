using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy
{
	// Token: 0x02000D23 RID: 3363
	public class CodedCBlk
	{
		// Token: 0x060065DF RID: 26079 RVA: 0x00516D78 File Offset: 0x00515D78
		public CodedCBlk()
		{
		}

		// Token: 0x060065E0 RID: 26080 RVA: 0x00516D8C File Offset: 0x00515D8C
		public CodedCBlk(int m, int n, int skipMSBP, byte[] data)
		{
			this.m = m;
			this.n = n;
			this.skipMSBP = skipMSBP;
			this.data = data;
		}

		// Token: 0x060065E1 RID: 26081 RVA: 0x00516DBC File Offset: 0x00515DBC
		public override string ToString()
		{
			int num = 10;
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
				PdfNamedAction.b("\ue587랉", num),
				this.m,
				PdfNamedAction.b("ꒇꪉ\ue28b뎍", num),
				this.n,
				PdfNamedAction.b("ꒇꪉﾋ\ue58d憐\ue291\ud993얕\uda97쪙ꆛ", num),
				this.skipMSBP,
				PdfNamedAction.b("ꒇꪉ\ue88b\uef8d\ue48f\uf391몓歹ﶗ\uf499ﮛ\uea9d좟龡", num),
				(this.data != null) ? string.Concat(this.data.Length) : PdfNamedAction.b("ꂇ\ue489曆\ue28dﲏ뮑", num)
			});
		}

		// Token: 0x04004C22 RID: 19490
		private float \u2609\u00A4\u0082\u0097;

		// Token: 0x04004C23 RID: 19491
		public int n;

		// Token: 0x04004C24 RID: 19492
		private string \u2609\u008D\u0085\u007F;

		// Token: 0x04004C25 RID: 19493
		public int m;

		// Token: 0x04004C26 RID: 19494
		public int skipMSBP;

		// Token: 0x04004C27 RID: 19495
		private long[] \u2460\u009E\u0082\u0099;

		// Token: 0x04004C28 RID: 19496
		public byte[] data;
	}
}
