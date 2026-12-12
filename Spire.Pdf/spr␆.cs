using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.Format;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement;

// Token: 0x0200051B RID: 1307
internal class spr\u2406 : sprត
{
	// Token: 0x06002387 RID: 9095 RVA: 0x001B9D3C File Offset: 0x001B8D3C
	internal spr\u2406(string A_0, SuperscriptStateEnum A_1, spr\u244F A_2, int A_3)
	{
		int num = 15;
		this.ᜃ = PdfNamedAction.b("\ud98c\ue68eﲐ\uf692\ue694랖힘ﺚ\uea9c뾞\uf3a0첢좤욦잨", num);
		this.ᜄ = 12f;
		this.ᜅ = Color.Black;
		this.ᜆ = Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Regular;
		base..ctor(A_2);
		this.ᜀ = A_0;
		this.ᜂ = A_3;
		if (A_2.ᜀ(FormatAttributeEnum.Font))
		{
			this.ᜇ = A_2.ᜂ(FormatAttributeEnum.Font) as sprᝊ;
		}
		else
		{
			if (A_2.ᜀ(FormatAttributeEnum.FontFace))
			{
				this.ᜃ = (string)A_2.ᜂ(FormatAttributeEnum.FontFace);
			}
			if (A_2.ᜀ(FormatAttributeEnum.FontSize))
			{
				this.ᜄ = (float)A_2.ᜂ(FormatAttributeEnum.FontSize);
			}
			if (A_2.ᜀ(FormatAttributeEnum.FontStyle))
			{
				this.ᜆ = (Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle)A_2.ᜂ(FormatAttributeEnum.FontStyle);
			}
		}
		if (A_2.ᜀ(FormatAttributeEnum.Color))
		{
			this.ᜅ = spr\u1777.ᜀ((spr\u2262)A_2.ᜂ(FormatAttributeEnum.Color));
		}
		this.ᜁ = A_1;
	}

	// Token: 0x06002388 RID: 9096 RVA: 0x001B9E48 File Offset: 0x001B8E48
	internal override void ᜀ(sprᢢ A_0)
	{
		int num = 12;
		bool flag;
		bool flag2;
		for (;;)
		{
			flag = this.ᜆ == (this.ᜆ | Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Bold);
			flag2 = this.ᜆ == (this.ᜆ | Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Italic);
			SuperscriptStateEnum superscriptStateEnum = this.ᜁ;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch (superscriptStateEnum)
					{
					case SuperscriptStateEnum.Subscript:
						num2 = 1;
						continue;
					case SuperscriptStateEnum.Superscript:
						num2 = 7;
						continue;
					case SuperscriptStateEnum.Regular:
						num2 = 2;
						continue;
					default:
						num2 = 8;
						continue;
					}
					break;
				case 1:
					if (this.ᜇ != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_0124;
				case 2:
					if (this.ᜇ != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_0198;
				case 3:
					goto IL_00F0;
				case 4:
					goto IL_00AE;
				case 5:
					goto IL_011F;
				case 6:
					goto IL_01FF;
				case 7:
					if (true)
					{
					}
					if (this.ᜇ != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_014B;
				case 8:
					num2 = 5;
					continue;
				}
				break;
			}
		}
		IL_00AE:
		A_0.ᜂ(this.ᜀ, this.ᜇ, this.ᜅ, this.ᜂ);
		return;
		IL_00F0:
		A_0.ᜀ(this.ᜀ, this.ᜇ, this.ᜅ, this.ᜂ);
		return;
		IL_011F:
		throw new InvalidOperationException(PdfNamedAction.b("쎉\ue28b\uf88d\uf18fﺑﶓ\uf295뢗햙\uec9bﮝ튟쎡킣쾥잧쒩芫", num));
		IL_0124:
		A_0.ᜁ(this.ᜀ, this.ᜃ, this.ᜄ, flag, flag2, this.ᜅ, this.ᜂ);
		return;
		IL_014B:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0198:
			A_0.ᜀ(this.ᜀ, this.ᜃ, this.ᜄ, flag, flag2, this.ᜅ, this.ᜂ);
			return;
		default:
			if (false)
			{
			}
			A_0.ᜂ(this.ᜀ, this.ᜃ, this.ᜄ, flag, flag2, this.ᜅ, this.ᜂ);
			return;
		}
		IL_01FF:
		A_0.ᜁ(this.ᜀ, this.ᜇ, this.ᜅ, this.ᜂ);
	}

	// Token: 0x06002389 RID: 9097 RVA: 0x001BA06C File Offset: 0x001B906C
	internal string ᜀ()
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return this.ᜀ;
	}

	// Token: 0x04001DE8 RID: 7656
	private new string ᜀ;

	// Token: 0x04001DE9 RID: 7657
	private SuperscriptStateEnum ᜁ;

	// Token: 0x04001DEA RID: 7658
	private int ᜂ;

	// Token: 0x04001DEB RID: 7659
	private new string ᜃ;

	// Token: 0x04001DEC RID: 7660
	private float ᜄ;

	// Token: 0x04001DED RID: 7661
	private new Color ᜅ;

	// Token: 0x04001DEE RID: 7662
	private Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle ᜆ;

	// Token: 0x04001DEF RID: 7663
	private sprᝊ ᜇ;
}
