using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.JBIG2;

// Token: 0x020005AA RID: 1450
internal class spr\u2174 : JBIG2BaseFlags
{
	// Token: 0x060029F9 RID: 10745 RVA: 0x002109E4 File Offset: 0x0020F9E4
	public virtual void ᜀ(int A_0)
	{
		int num = 19;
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
		this.flags.Add(PdfNamedAction.b("슐힒쪔\udf96처\udd9a\udb9c", num), new int?(A_0 & 1));
		this.flags.Add(PdfNamedAction.b("슐힒쪔얖\udc98\udd9a슜\ude9e\ue6a0\ue4a2", num), new int?((A_0 >> 1) & 1));
		this.flags.Add(PdfNamedAction.b("슐힒쪔\udf96처\udd9a\udb9c삞\ue5a0\ueba2", num), new int?((A_0 >> 2) & 3));
		this.flags.Add(PdfNamedAction.b("슐힒쪔\udf96처\udd9a\udb9c삞\ue5a0\uf4a2", num), new int?((A_0 >> 4) & 3));
		this.flags.Add(PdfNamedAction.b("슐힒쪔\udf96처\udd9a\udb9c삞\ue3a0\ueea2瘝\uf4a6\ue0a8\uf1aa\ue8ac", num), new int?((A_0 >> 6) & 1));
		this.flags.Add(PdfNamedAction.b("슐힒쪔\udf96처\udd9a\udb9c삞\ue0a0\ue4a2\ue2a4\uf8a6\ue0a8\ue5aaﺬﮮ", num), new int?((A_0 >> 7) & 1));
		this.flags.Add(PdfNamedAction.b("펐\uda92솔\uda96\ud898쮚슜\udc9e\ue2a0ﲢ\uf0a4\uf4a6\ueca8\uefaa", num), new int?((A_0 >> 8) & 1));
		this.flags.Add(PdfNamedAction.b("펐\uda92솔\uda96\ud898쮚슜\udc9e\ue2a0ﲢ\uf7a4\ue2a6ﶨ\ueaaa\ue4ac\ue1ae\uf4b0\uf7b2", num), new int?((A_0 >> 9) & 1));
		this.flags.Add(PdfNamedAction.b("슐힒쪔쎖\udc98횚출펞\ue0a0\uf7a2\ue0a4", num), new int?((A_0 >> 10) & 3));
		this.flags.Add(PdfNamedAction.b("슐힒쪔얖욘쾚\ud89c튞\uf1a0\uefa2\ue4a4\uf3a6\ueca8", num), new int?((A_0 >> 12) & 1));
	}

	// Token: 0x04002159 RID: 8537
	public const string ᜀ = "SD_HUFF";

	// Token: 0x0400215A RID: 8538
	public const string ᜁ = "SD_REF_AGG";

	// Token: 0x0400215B RID: 8539
	public const string ᜂ = "SD_HUFF_DH";

	// Token: 0x0400215C RID: 8540
	public const string ᜃ = "SD_HUFF_DW";

	// Token: 0x0400215D RID: 8541
	public const string ᜄ = "SD_HUFF_BM_SIZE";

	// Token: 0x0400215E RID: 8542
	public const string ᜅ = "SD_HUFF_AGG_INST";

	// Token: 0x0400215F RID: 8543
	public const string ᜆ = "BITMAP_CC_USED";

	// Token: 0x04002160 RID: 8544
	public const string ᜇ = "BITMAP_CC_RETAINED";

	// Token: 0x04002161 RID: 8545
	public const string ᜈ = "SD_TEMPLATE";

	// Token: 0x04002162 RID: 8546
	public const string ᜉ = "SD_R_TEMPLATE";
}
