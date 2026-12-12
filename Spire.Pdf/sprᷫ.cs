using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.JBIG2;

// Token: 0x020006C0 RID: 1728
internal class spr\u1DEB : JBIG2BaseFlags
{
	// Token: 0x06003312 RID: 13074 RVA: 0x002A34E0 File Offset: 0x002A24E0
	public virtual void ᜀ(int A_0)
	{
		int num = 17;
		int num2;
		int num3;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_018F:
			num2 |= -16;
			num3 = 1;
			break;
		default:
			if (false)
			{
			}
			goto IL_0041;
		}
		for (;;)
		{
			IL_0027:
			if (true)
			{
			}
			switch (num3)
			{
			case 0:
				if ((num2 & 16) != 0)
				{
					num3 = 2;
					continue;
				}
				goto IL_01A1;
			case 1:
				goto IL_019F;
			case 2:
				goto IL_018D;
			}
			goto IL_0041;
		}
		IL_018D:
		goto IL_018F;
		IL_019F:
		IL_01A1:
		this.flags.Add(PdfNamedAction.b("\udc8e펐첒톔쒖욘풚\udb9c\ud99e\uf2a0\ue6a2\uf1a4", num), new int?(num2));
		this.flags.Add(PdfNamedAction.b("\udc8e펐첒잔좖춘\ude9a킜쾞\ueda0\ue2a2\uf1a4\ue2a6", num), new int?((A_0 >> 15) & 1));
		return;
		IL_0041:
		this.flagsAsInt = A_0;
		this.flags.Add(PdfNamedAction.b("\udc8e펐첒\udd94슖\udf98\udd9a", num), new int?(A_0 & 1));
		this.flags.Add(PdfNamedAction.b("\udc8e펐첒잔튖\udf98튚펜\uda9e", num), new int?((A_0 >> 1) & 1));
		this.flags.Add(PdfNamedAction.b("쎎\ude90풒쪔쒖\udb98쒚캜쮞\uf3a0\ueaa2\uf5a4\ue2a6直", num), new int?((A_0 >> 2) & 3));
		this.flags.Add(PdfNamedAction.b("\udd8e풐햒쪔풖횘즚펜\uda9e\uf3a0", num), new int?((A_0 >> 4) & 3));
		this.flags.Add(PdfNamedAction.b("\udb8e쎐튒\udb94쒖즘풚캜\uda9e\ue5a0", num), new int?((A_0 >> 6) & 1));
		this.flags.Add(PdfNamedAction.b("\udc8e펐첒횔\ud896풘\ud99a슜킞\uf1a0", num), new int?((A_0 >> 7) & 3));
		this.flags.Add(PdfNamedAction.b("\udc8e펐첒톔튖\udf98쒚출횞裂\ue6a2\ue9a4", num), new int?((A_0 >> 9) & 1));
		num2 = (A_0 >> 10) & 31;
		num3 = 0;
		goto IL_0027;
	}

	// Token: 0x04002820 RID: 10272
	public const string ᜀ = "SB_HUFF";

	// Token: 0x04002821 RID: 10273
	public const string ᜁ = "SB_REFINE";

	// Token: 0x04002822 RID: 10274
	public const string ᜂ = "LOG_SB_STRIPES";

	// Token: 0x04002823 RID: 10275
	public const string ᜃ = "REF_CORNER";

	// Token: 0x04002824 RID: 10276
	public const string ᜄ = "TRANSPOSED";

	// Token: 0x04002825 RID: 10277
	public const string ᜅ = "SB_COMB_OP";

	// Token: 0x04002826 RID: 10278
	public const string ᜆ = "SB_DEF_PIXEL";

	// Token: 0x04002827 RID: 10279
	public const string ᜇ = "SB_DS_OFFSET";

	// Token: 0x04002828 RID: 10280
	public const string ᜈ = "SB_R_TEMPLATE";
}
