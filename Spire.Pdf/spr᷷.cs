using System;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.Format;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement;

// Token: 0x020003F9 RID: 1017
internal class spr\u1DF7 : sprត
{
	// Token: 0x060019BD RID: 6589 RVA: 0x0014A8AC File Offset: 0x001498AC
	internal spr\u1DF7(spr\u244F A_0, spr\u1B6F A_1)
		: base(A_0)
	{
		this.ᜀ = A_1.ᜁ();
	}

	// Token: 0x060019BE RID: 6590 RVA: 0x0014A8CC File Offset: 0x001498CC
	internal override void ᜀ(sprᢢ A_0)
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
		A_0.ᜀ(this.ᜀ, base.ᜇ());
	}

	// Token: 0x060019BF RID: 6591 RVA: 0x0014A91C File Offset: 0x0014991C
	internal bool ᜀ(spr\u244F A_0, bool A_1)
	{
		bool flag;
		for (;;)
		{
			flag = true;
			int num = 28;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 31;
						continue;
					}
					goto IL_033F;
				case 1:
					goto IL_0215;
				case 2:
					if (base.ᜇ().ᜀ(FormatAttributeEnum.ListNumberFormat))
					{
						num = 20;
						continue;
					}
					return flag;
				case 3:
					num = 16;
					continue;
				case 4:
					goto IL_0298;
				case 5:
					flag = spr\u2499.ᜀ((float)base.ᜇ().ᜂ(FormatAttributeEnum.TabPosition), (float)A_0.ᜂ(FormatAttributeEnum.TabPosition));
					num = 18;
					continue;
				case 6:
					num = 12;
					continue;
				case 7:
					num = 32;
					continue;
				case 8:
					if (A_0.ᜀ(FormatAttributeEnum.FontStyle))
					{
						num = 25;
						continue;
					}
					goto IL_0215;
				case 9:
					num = 2;
					continue;
				case 10:
					return flag;
				case 11:
					goto IL_033F;
				case 12:
					if (A_0.ᜀ(FormatAttributeEnum.TabPosition))
					{
						num = 5;
						continue;
					}
					goto IL_0141;
				case 13:
					num = 35;
					continue;
				case 14:
					if (flag)
					{
						num = 3;
						continue;
					}
					goto IL_0392;
				case 15:
					num = 27;
					continue;
				case 16:
					if (base.ᜇ().ᜀ(FormatAttributeEnum.ListTextPosition))
					{
						num = 36;
						continue;
					}
					goto IL_0392;
				case 17:
					if (flag)
					{
						num = 9;
						continue;
					}
					return flag;
				case 18:
					goto IL_0141;
				case 19:
					goto IL_0392;
				case 20:
					num = 23;
					continue;
				case 21:
					if (flag)
					{
						num = 15;
						continue;
					}
					goto IL_0141;
				case 22:
					flag = (string)base.ᜇ().ᜂ(FormatAttributeEnum.ListNumberFormat) == (string)A_0.ᜂ(FormatAttributeEnum.ListNumberFormat);
					num = 10;
					continue;
				case 23:
					if (A_0.ᜀ(FormatAttributeEnum.ListNumberPosition))
					{
						num = 22;
						continue;
					}
					return flag;
				case 24:
					if (base.ᜇ().ᜀ(FormatAttributeEnum.ListNumberPosition))
					{
						num = 13;
						continue;
					}
					goto IL_033F;
				case 25:
					flag = (FontStyle)base.ᜇ().ᜂ(FormatAttributeEnum.FontStyle) == (FontStyle)A_0.ᜂ(FormatAttributeEnum.FontStyle);
					num = 1;
					continue;
				case 26:
					if (A_0.ᜀ(FormatAttributeEnum.ListTextPosition))
					{
						num = 30;
						continue;
					}
					goto IL_0392;
				case 27:
					if (true)
					{
					}
					if (base.ᜇ().ᜀ(FormatAttributeEnum.TabPosition))
					{
						num = 6;
						continue;
					}
					goto IL_0141;
				case 28:
					if (A_1)
					{
						num = 34;
						continue;
					}
					return flag;
				case 29:
					num = 8;
					continue;
				case 30:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0298;
					default:
						if (false)
						{
						}
						flag = spr\u2499.ᜀ((float)base.ᜇ().ᜂ(FormatAttributeEnum.ListTextPosition), (float)A_0.ᜂ(FormatAttributeEnum.ListTextPosition));
						num = 19;
						continue;
					}
					break;
				case 31:
					num = 24;
					continue;
				case 32:
					if (base.ᜇ().ᜀ(FormatAttributeEnum.FontStyle))
					{
						num = 29;
						continue;
					}
					goto IL_0215;
				case 33:
					if (flag)
					{
						num = 7;
						continue;
					}
					goto IL_0215;
				case 34:
					num = 33;
					continue;
				case 35:
					if (A_0.ᜀ(FormatAttributeEnum.ListNumberPosition))
					{
						num = 4;
						continue;
					}
					goto IL_033F;
				case 36:
					num = 26;
					continue;
				}
				break;
				IL_0141:
				num = 17;
				continue;
				IL_0215:
				num = 0;
				continue;
				IL_0298:
				flag = spr\u2499.ᜀ((float)base.ᜇ().ᜂ(FormatAttributeEnum.ListNumberPosition), (float)A_0.ᜂ(FormatAttributeEnum.ListNumberPosition));
				num = 11;
				continue;
				IL_033F:
				num = 14;
				continue;
				IL_0392:
				num = 21;
			}
		}
		return flag;
	}

	// Token: 0x0400188C RID: 6284
	private new readonly int ᜀ;
}
