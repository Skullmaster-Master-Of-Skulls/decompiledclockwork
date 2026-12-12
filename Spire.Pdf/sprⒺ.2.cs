using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.JBIG2;

// Token: 0x02000B11 RID: 2833
internal class spr\u24BA : JBIG2BaseFlags
{
	// Token: 0x06005896 RID: 22678 RVA: 0x00472DBC File Offset: 0x00471DBC
	public virtual void ᜀ(int A_0)
	{
		int num = 2;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.flagsAsInt = A_0;
		this.flags.Add(PdfNamedAction.b("졿\udd81즃쮅\uda87", num), A_0 & 1);
		this.flags.Add(PdfNamedAction.b("졿\udd81킃쎅얇\uda89삋쾍쒏힑", num), (A_0 >> 1) & 3);
		this.flags.Add(PdfNamedAction.b("졿\udd81솃종즇좉삋쮍쾏솑\udf93\udf95좗", num), (A_0 >> 3) & 1);
		this.flags.Add(PdfNamedAction.b("졿\udd81잃즅얇좉펋속삏", num), (A_0 >> 4) & 7);
		this.flags.Add(PdfNamedAction.b("졿\udd81삃쎅캇행\udc8b잍좏힑\ud893", num), (A_0 >> 7) & 1);
	}

	// Token: 0x04003E6B RID: 15979
	internal const string ᜀ = "H_MMR";

	// Token: 0x04003E6C RID: 15980
	internal const string ᜁ = "H_TEMPLATE";

	// Token: 0x04003E6D RID: 15981
	internal const string ᜂ = "H_ENABLE_SKIP";

	// Token: 0x04003E6E RID: 15982
	internal const string ᜃ = "H_COMB_OP";

	// Token: 0x04003E6F RID: 15983
	internal const string ᜄ = "H_DEF_PIXEL";
}
