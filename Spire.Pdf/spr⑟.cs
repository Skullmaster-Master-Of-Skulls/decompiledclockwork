using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Font.PostScript.Objects;

// Token: 0x02000B28 RID: 2856
internal class spr\u245F : spr\u258B
{
	// Token: 0x06005986 RID: 22918 RVA: 0x00481AAC File Offset: 0x00480AAC
	public spr\u245F(int A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06005987 RID: 22919 RVA: 0x00481AC8 File Offset: 0x00480AC8
	public spr\u245F(sprḑ A_0, int A_1)
		: base(A_0)
	{
		this.ᜀ = A_1;
	}

	// Token: 0x06005988 RID: 22920 RVA: 0x00481AE4 File Offset: 0x00480AE4
	protected override void ᜀ(spr\u22BE A_0)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			spr\u1D3A spr_u1D3A;
			string text;
			for (;;)
			{
				spr_u1D3A = (spr\u1D3A)A_0;
				PSObjectTypeEnum psobjectTypeEnum = spr_u1D3A.ᜁ();
				int num2 = 14;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (!(text == PdfNamedAction.b("\ue48b\ue78dﺏ\ue691煉\uf795\ueb97\uf199", num)))
						{
							num2 = 15;
							continue;
						}
						goto IL_01AD;
					case 1:
						if (this.ᜃ.ᜇ() > 0)
						{
							num2 = 11;
							continue;
						}
						return;
					case 2:
						if (text == null)
						{
							num2 = 6;
							continue;
						}
						base.ᜄ().ᜀ(text);
						num2 = 0;
						continue;
					case 3:
						goto IL_00BC;
					case 4:
					{
						int num3 = 0;
						num2 = 7;
						continue;
					}
					case 5:
					{
						int num3;
						long num4;
						if ((long)num3 >= num4)
						{
							num2 = 13;
							continue;
						}
						spr_u1D3A.ᜇ();
						this.ᜃ.ᜀ((double)spr_u1D3A.ᜂ());
						num3++;
						num2 = 3;
						continue;
					}
					case 6:
						goto IL_015B;
					case 7:
						goto IL_00BC;
					case 8:
						goto IL_01AD;
					case 9:
						return;
					case 10:
					{
						long num4;
						if (num4 != 0L)
						{
							num2 = 4;
							continue;
						}
						goto IL_0221;
					}
					case 11:
					{
						long num4 = (long)base.ᜁ().ᜄ();
						num2 = 10;
						continue;
					}
					case 12:
						if (text == PdfNamedAction.b("\uef8b\ue08d\ue48f\ue091煉\uf795\ueb97\uf199", num))
						{
							num2 = 8;
							continue;
						}
						return;
					case 13:
						goto IL_00DC;
					case 14:
						switch (psobjectTypeEnum)
						{
						case PSObjectTypeEnum.Name:
							text = spr_u1D3A.ᜄ();
							num2 = 2;
							continue;
						case PSObjectTypeEnum.Int:
							goto IL_0123;
						case PSObjectTypeEnum.Real:
							this.ᜃ.ᜀ(spr_u1D3A.ᜀ());
							num2 = 16;
							continue;
						default:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0221;
							default:
								if (false)
								{
								}
								num2 = 9;
								continue;
							}
							break;
						}
						break;
					case 15:
						num2 = 12;
						continue;
					case 16:
						goto IL_01A8;
					}
					break;
					IL_00BC:
					num2 = 5;
					continue;
					IL_01AD:
					num2 = 1;
				}
			}
			return;
			IL_00DC:
			if (true)
			{
			}
			goto IL_0221;
			IL_0123:
			this.ᜃ.ᜀ((double)spr_u1D3A.ᜃ());
			return;
			IL_015B:
			base.ᜀ(text);
			return;
			IL_01A8:
			return;
			IL_0221:
			base.ᜄ().ᜀ(PdfNamedAction.b("ﲋ\ue78d\uf38f撚\ue193\ue695\ue197\uf599\ue99b\uec9d욟킡솣장쎧쎩슫즭\uddaf펱잳\uddb5", num));
			return;
		}
		}
	}

	// Token: 0x06005989 RID: 22921 RVA: 0x00481D74 File Offset: 0x00480D74
	protected override spr\u22BE ᜀ(spr\u19DF A_0)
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
		return new spr\u1D3A(A_0, this.ᜀ);
	}

	// Token: 0x04003EE5 RID: 16101
	private new int ᜀ;
}
