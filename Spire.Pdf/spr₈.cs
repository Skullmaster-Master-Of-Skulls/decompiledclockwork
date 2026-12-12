using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.JBIG2;

// Token: 0x020006C1 RID: 1729
internal class spr\u2088 : JBIG2BaseFlags
{
	// Token: 0x06003314 RID: 13076 RVA: 0x002A36F0 File Offset: 0x002A26F0
	public virtual void ᜀ(int A_0)
	{
		int num = 15;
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
		this.flags.Add(PdfNamedAction.b("\ude8c춎캐\udb92삔톖\udf98쒚\udb9c첞", num), new int?(A_0 & 3));
		this.flags.Add(PdfNamedAction.b("\ude8c춎캐\udb92삔톖\udf98쒚\ud99c첞", num), new int?((A_0 >> 2) & 3));
		this.flags.Add(PdfNamedAction.b("\ude8c춎캐\udb92삔톖\udf98쒚\ud99c쮞", num), new int?((A_0 >> 4) & 3));
		this.flags.Add(PdfNamedAction.b("\ude8c춎캐\udb92삔톖\udf98쒚쾜\udb9e\uf6a0", num), new int?((A_0 >> 6) & 3));
		this.flags.Add(PdfNamedAction.b("\ude8c춎캐\udb92삔톖\udf98쒚쾜\udb9e\ue9a0", num), new int?((A_0 >> 8) & 3));
		this.flags.Add(PdfNamedAction.b("\ude8c춎캐\udb92삔톖\udf98쒚쾜\udb9e裂", num), new int?((A_0 >> 10) & 3));
		this.flags.Add(PdfNamedAction.b("\ude8c춎캐\udb92삔톖\udf98쒚쾜\udb9e\uf8a0", num), new int?((A_0 >> 12) & 3));
		this.flags.Add(PdfNamedAction.b("\ude8c춎캐\udb92삔톖\udf98쒚쾜첞\ue8a0廉\ue0a4", num), new int?((A_0 >> 14) & 1));
	}

	// Token: 0x04002829 RID: 10281
	public const string ᜀ = "SB_HUFF_FS";

	// Token: 0x0400282A RID: 10282
	public const string ᜁ = "SB_HUFF_DS";

	// Token: 0x0400282B RID: 10283
	public const string ᜂ = "SB_HUFF_DT";

	// Token: 0x0400282C RID: 10284
	public const string ᜃ = "SB_HUFF_RDW";

	// Token: 0x0400282D RID: 10285
	public const string ᜄ = "SB_HUFF_RDH";

	// Token: 0x0400282E RID: 10286
	public const string ᜅ = "SB_HUFF_RDX";

	// Token: 0x0400282F RID: 10287
	public const string ᜆ = "SB_HUFF_RDY";

	// Token: 0x04002830 RID: 10288
	public const string ᜇ = "SB_HUFF_RSIZE";
}
