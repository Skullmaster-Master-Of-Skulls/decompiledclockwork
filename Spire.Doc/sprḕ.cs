using System;
using System.Collections;
using System.Collections.Generic;
using Spire.CompoundFile.Doc;
using Spire.Doc;
using Spire.Doc.Fields.Shape;

// Token: 0x020003A4 RID: 932
internal class sprḕ
{
	// Token: 0x060034B2 RID: 13490 RVA: 0x00306810 File Offset: 0x00305810
	internal static FramesetBorderType ᜐ(string A_0)
	{
		int num = 6;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			case 1:
				if (!(A_0 == ClipboardData.b("ɫŭ㉯ᵱٳትᵷࡹ", num)))
				{
					num2 = 0;
					continue;
				}
				return FramesetBorderType.None;
			case 2:
				num2 = 1;
				continue;
			case 3:
				if (true)
				{
				}
				num2 = 6;
				continue;
			case 5:
				goto IL_0059;
			case 6:
				if (!(A_0 == ClipboardData.b("੫ɭᅯٱ㙳\u1975\u0a77ṹ\u197b౽\uf37f", num)))
				{
					num2 = 2;
					continue;
				}
				return FramesetBorderType.Simple;
			}
			if (A_0 == null)
			{
				return FramesetBorderType.Raised;
			}
			num2 = 3;
		}
		return FramesetBorderType.Simple;
		IL_0059:
		return FramesetBorderType.Raised;
	}

	// Token: 0x060034B3 RID: 13491 RVA: 0x003068FC File Offset: 0x003058FC
	internal static string ᜀ(FramesetBorderType A_0)
	{
		int num = 9;
		for (;;)
		{
			IL_0039:
			if (true)
			{
			}
			int num2 = 1;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						num2 = 2;
						continue;
					case 1:
						goto IL_004B;
					case 2:
						goto IL_0096;
					}
					goto IL_0039;
				}
				IL_004B:
				switch (A_0)
				{
				case FramesetBorderType.None:
					goto IL_006D;
				case FramesetBorderType.Simple:
					goto IL_007C;
				default:
					num2 = 0;
					break;
				}
			}
		}
		IL_006D:
		return ClipboardData.b("ŮṰㅲ\u1a74նᵸṺ\u0f7c", num);
		IL_007C:
		return ClipboardData.b("८ᵰቲŴ㕶ᙸॺ\u197c\u1a7e\uf380\uf082", num);
		IL_0096:
		return "";
	}

	// Token: 0x060034B4 RID: 13492 RVA: 0x003069A8 File Offset: 0x003059A8
	internal static FrameLayoutType ᜏ(string A_0)
	{
		int num = 9;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 3;
				continue;
			case 2:
				goto IL_0051;
			case 3:
				if (!(A_0 == ClipboardData.b("ᵮṰѲٴ", num)))
				{
					num2 = 5;
					continue;
				}
				return FrameLayoutType.Vertical;
			case 4:
				num2 = 6;
				continue;
			case 5:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				break;
			case 6:
				if (!(A_0 == ClipboardData.b("౮Ṱὲٴ", num)))
				{
					num2 = 0;
					continue;
				}
				return FrameLayoutType.Horizontal;
			}
			if (A_0 == null)
			{
				return FrameLayoutType.None;
			}
			num2 = 4;
		}
		return FrameLayoutType.Horizontal;
		IL_0051:
		return FrameLayoutType.None;
	}

	// Token: 0x060034B5 RID: 13493 RVA: 0x00306A94 File Offset: 0x00305A94
	internal static string ᜀ(FrameLayoutType A_0)
	{
		int num = 16;
		for (;;)
		{
			IL_0039:
			int num2 = 0;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_0043;
					case 1:
						if (true)
						{
						}
						num2 = 2;
						continue;
					case 2:
						goto IL_0096;
					}
					goto IL_0039;
				}
				IL_0043:
				switch (A_0)
				{
				case FrameLayoutType.Vertical:
					goto IL_005B;
				case FrameLayoutType.Horizontal:
					goto IL_0074;
				default:
					num2 = 1;
					break;
				}
			}
		}
		IL_005B:
		return ClipboardData.b("ѵ\u1777൹\u0f7b", num);
		IL_0074:
		return ClipboardData.b("ᕵ\u1777ᙹ\u0f7b", num);
		IL_0096:
		return "";
	}

	// Token: 0x060034B6 RID: 13494 RVA: 0x00306B40 File Offset: 0x00305B40
	internal static TableStyleOverrideType ᜎ(string A_0)
	{
		int num = 9;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				int num3;
				switch (num3)
				{
				case 0:
					return TableStyleOverrideType.Band1Horz;
				case 1:
					return TableStyleOverrideType.Band1Vert;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01FE;
					default:
						goto IL_027B;
					}
					break;
				case 3:
					return TableStyleOverrideType.Band2Vert;
				case 4:
					return TableStyleOverrideType.FirstCol;
				case 5:
					return TableStyleOverrideType.FirstRow;
				case 6:
					return TableStyleOverrideType.LastCol;
				case 7:
					return TableStyleOverrideType.LastRow;
				case 8:
					return TableStyleOverrideType.NECell;
				case 9:
					return TableStyleOverrideType.NWCell;
				case 10:
					return TableStyleOverrideType.SECell;
				case 11:
					return TableStyleOverrideType.SWCell;
				case 12:
					return TableStyleOverrideType.WholeTable;
				default:
					num2 = 2;
					continue;
				}
				break;
			}
			case 1:
				num2 = 0;
				continue;
			case 2:
				num2 = 6;
				continue;
			case 3:
			{
				int num3;
				if (spr᧓.\u17C5.TryGetValue(A_0, out num3))
				{
					num2 = 1;
					continue;
				}
				return TableStyleOverrideType.None;
			}
			case 4:
				if (true)
				{
				}
				spr᧓.\u17C5 = new Dictionary<string, int>(13)
				{
					{
						ClipboardData.b("൮ၰᵲᅴ䙶ㅸᑺ\u0f7cվ", num),
						0
					},
					{
						ClipboardData.b("൮ၰᵲᅴ䙶⽸Ṻ\u0f7c\u0b7e", num),
						1
					},
					{
						ClipboardData.b("൮ၰᵲᅴ䕶ㅸᑺ\u0f7cվ", num),
						2
					},
					{
						ClipboardData.b("൮ၰᵲᅴ䕶⽸Ṻ\u0f7c\u0b7e", num),
						3
					},
					{
						ClipboardData.b("८ᡰŲٴͶ㩸ᑺᅼ", num),
						4
					},
					{
						ClipboardData.b("८ᡰŲٴͶ⭸ᑺ\u0a7c", num),
						5
					},
					{
						ClipboardData.b("\u036eၰrŴ㑶ᙸ\u177a", num),
						6
					},
					{
						ClipboardData.b("\u036eၰrŴ╶ᙸ౺", num),
						7
					},
					{
						ClipboardData.b("Ůᑰひ\u1074᭶ᕸ", num),
						8
					},
					{
						ClipboardData.b("Ů\u0670ひ\u1074᭶ᕸ", num),
						9
					},
					{
						ClipboardData.b("ᱮᑰひ\u1074᭶ᕸ", num),
						10
					},
					{
						ClipboardData.b("ᱮ\u0670ひ\u1074᭶ᕸ", num),
						11
					},
					{
						ClipboardData.b("ᡮᥰᱲᥴቶ\u2d78\u1a7aὼ\u137e\ue480", num),
						12
					}
				};
				num2 = 7;
				continue;
			case 6:
				goto IL_01F1;
			case 7:
				goto IL_0237;
			case 8:
				if (spr᧓.\u17C5 == null)
				{
					num2 = 4;
					continue;
				}
				goto IL_0237;
			case 9:
				goto IL_01FE;
			}
			if (A_0 != null)
			{
				num2 = 9;
				continue;
			}
			return TableStyleOverrideType.None;
			IL_01FE:
			num2 = 8;
			continue;
			IL_0237:
			num2 = 3;
		}
		return TableStyleOverrideType.LastRow;
		IL_01F1:
		return TableStyleOverrideType.None;
		IL_027B:
		if (false)
		{
		}
		return TableStyleOverrideType.Band2Horz;
	}

	// Token: 0x060034B7 RID: 13495 RVA: 0x00306DD8 File Offset: 0x00305DD8
	internal static string ᜀ(TableStyleOverrideType A_0)
	{
		int num = 9;
		for (;;)
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 2;
					continue;
				case 1:
					switch (A_0)
					{
					case TableStyleOverrideType.Band1Horz:
						goto IL_00B4;
					case TableStyleOverrideType.Band1Vert:
						goto IL_0096;
					case TableStyleOverrideType.Band2Horz:
						goto IL_00F0;
					case TableStyleOverrideType.Band2Vert:
						goto IL_0127;
					case TableStyleOverrideType.FirstCol:
						goto IL_015F;
					case TableStyleOverrideType.FirstRow:
						goto IL_00E1;
					case TableStyleOverrideType.LastCol:
						goto IL_0087;
					case TableStyleOverrideType.LastRow:
						goto IL_0118;
					case TableStyleOverrideType.NECell:
						goto IL_0070;
					case TableStyleOverrideType.NWCell:
						goto IL_00C3;
					case TableStyleOverrideType.SECell:
						goto IL_00A5;
					case TableStyleOverrideType.SWCell:
						goto IL_0109;
					case TableStyleOverrideType.WholeTable:
						goto IL_00D2;
					default:
						num2 = 0;
						continue;
					}
					break;
				case 2:
					goto IL_0141;
				}
				break;
			}
		}
		IL_0070:
		if (true)
		{
		}
		return ClipboardData.b("Ůᑰひ\u1074᭶ᕸ", num);
		IL_0087:
		return ClipboardData.b("\u036eၰrŴ㑶ᙸ\u177a", num);
		IL_0096:
		return ClipboardData.b("൮ၰᵲᅴ䙶⽸Ṻ\u0f7c\u0b7e", num);
		IL_00A5:
		return ClipboardData.b("ᱮᑰひ\u1074᭶ᕸ", num);
		IL_00B4:
		return ClipboardData.b("൮ၰᵲᅴ䙶ㅸᑺ\u0f7cվ", num);
		IL_00C3:
		return ClipboardData.b("Ů\u0670ひ\u1074᭶ᕸ", num);
		IL_00D2:
		return ClipboardData.b("ᡮᥰᱲᥴቶ\u2d78\u1a7aὼ\u137e\ue480", num);
		IL_00E1:
		return ClipboardData.b("८ᡰŲٴͶ⭸ᑺ\u0a7c", num);
		IL_00F0:
		return ClipboardData.b("൮ၰᵲᅴ䕶ㅸᑺ\u0f7cվ", num);
		IL_0109:
		return ClipboardData.b("ᱮ\u0670ひ\u1074᭶ᕸ", num);
		IL_0118:
		return ClipboardData.b("\u036eၰrŴ╶ᙸ౺", num);
		IL_0127:
		return ClipboardData.b("൮ၰᵲᅴ䕶⽸Ṻ\u0f7c\u0b7e", num);
		IL_0141:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0109;
		default:
			if (false)
			{
			}
			return ClipboardData.b("ᡮᥰᱲᥴቶ\u2d78\u1a7aὼ\u137e\ue480", num);
		}
		IL_015F:
		return ClipboardData.b("८ᡰŲٴͶ㩸ᑺᅼ", num);
	}

	// Token: 0x060034B8 RID: 13496 RVA: 0x00306F64 File Offset: 0x00305F64
	internal static FontPitch ᜍ(string A_0)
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
		return (FontPitch)spr\u19FA.ᜀ(sprḕ.ᜀ, A_0, FontPitch.Default);
	}

	// Token: 0x060034B9 RID: 13497 RVA: 0x00306FB8 File Offset: 0x00305FB8
	internal static string ᜀ(FontPitch A_0)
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
		return (string)spr\u19FA.ᜀ(sprḕ.ᜁ, A_0, "");
	}

	// Token: 0x060034BA RID: 13498 RVA: 0x00307010 File Offset: 0x00306010
	internal static RelativeHeight ᜌ(string A_0)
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
		return (RelativeHeight)spr\u19FA.ᜀ(sprḕ.ᜂ, A_0, RelativeHeight.Page);
	}

	// Token: 0x060034BB RID: 13499 RVA: 0x00307064 File Offset: 0x00306064
	internal static string ᜀ(RelativeHeight A_0)
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return (string)spr\u19FA.ᜀ(sprḕ.ᜃ, A_0, "");
	}

	// Token: 0x060034BC RID: 13500 RVA: 0x003070BC File Offset: 0x003060BC
	internal static RelativeWidth ᜋ(string A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return (RelativeWidth)spr\u19FA.ᜀ(sprḕ.ᜄ, A_0, RelativeWidth.Page);
	}

	// Token: 0x060034BD RID: 13501 RVA: 0x00307110 File Offset: 0x00306110
	internal static string ᜀ(RelativeWidth A_0)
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
		return (string)spr\u19FA.ᜀ(sprḕ.ᜅ, A_0, "");
	}

	// Token: 0x060034BE RID: 13502 RVA: 0x00307168 File Offset: 0x00306168
	internal static RelativeVerticalPosition ᜊ(string A_0)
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
		return (RelativeVerticalPosition)spr\u19FA.ᜀ(sprḕ.ᜆ, A_0, RelativeVerticalPosition.Margin);
	}

	// Token: 0x060034BF RID: 13503 RVA: 0x003071BC File Offset: 0x003061BC
	internal static RelativeVerticalPosition ᜀ(string A_0, RelativeVerticalPosition A_1)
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
		return (RelativeVerticalPosition)spr\u19FA.ᜀ(sprḕ.ᜆ, A_0, A_1);
	}

	// Token: 0x060034C0 RID: 13504 RVA: 0x00307210 File Offset: 0x00306210
	internal static string ᜀ(RelativeVerticalPosition A_0)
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
		return (string)spr\u19FA.ᜀ(sprḕ.ᜇ, A_0, "");
	}

	// Token: 0x060034C1 RID: 13505 RVA: 0x00307268 File Offset: 0x00306268
	internal static RelativeHorizontalPosition ᜉ(string A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return (RelativeHorizontalPosition)spr\u19FA.ᜀ(sprḕ.ᜈ, A_0, RelativeHorizontalPosition.Column);
	}

	// Token: 0x060034C2 RID: 13506 RVA: 0x003072BC File Offset: 0x003062BC
	internal static string ᜀ(RelativeHorizontalPosition A_0)
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return (string)spr\u19FA.ᜀ(sprḕ.ᜉ, A_0, "");
	}

	// Token: 0x060034C3 RID: 13507 RVA: 0x00307314 File Offset: 0x00306314
	internal static HorizontalPosition ᜈ(string A_0)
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
		return (HorizontalPosition)spr\u19FA.ᜀ(sprḕ.ᜊ, A_0, HorizontalPosition.None);
	}

	// Token: 0x060034C4 RID: 13508 RVA: 0x00307368 File Offset: 0x00306368
	internal static string ᜀ(HorizontalAlignment A_0)
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return (string)spr\u19FA.ᜀ(sprḕ.ᜋ, A_0, "");
	}

	// Token: 0x060034C5 RID: 13509 RVA: 0x003073C0 File Offset: 0x003063C0
	internal static VerticalPosition ᜇ(string A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return (VerticalPosition)spr\u19FA.ᜀ(sprḕ.ᜌ, A_0, VerticalPosition.None);
	}

	// Token: 0x060034C6 RID: 13510 RVA: 0x00307414 File Offset: 0x00306414
	internal static string ᜀ(VerticalAlignment A_0)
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
		return (string)spr\u19FA.ᜀ(sprḕ.ᜍ, A_0, "");
	}

	// Token: 0x060034C7 RID: 13511 RVA: 0x0030746C File Offset: 0x0030646C
	internal static StyleIdentifier ᜆ(string A_0)
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return (StyleIdentifier)spr\u19FA.ᜀ(sprḕ.ᜎ, A_0, StyleIdentifier.User);
	}

	// Token: 0x060034C8 RID: 13512 RVA: 0x003074C4 File Offset: 0x003064C4
	internal static string ᜀ(StyleIdentifier A_0, string A_1)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return (string)spr\u19FA.ᜀ(sprḕ.ᜏ, A_0, A_1);
	}

	// Token: 0x060034C9 RID: 13513 RVA: 0x00307518 File Offset: 0x00306518
	internal static string ᜅ(string A_0)
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return (string)spr\u19FA.ᜀ(sprḕ.ᜐ, A_0, A_0);
	}

	// Token: 0x060034CA RID: 13514 RVA: 0x00307564 File Offset: 0x00306564
	internal static string ᜄ(string A_0)
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return (string)spr\u19FA.ᜀ(sprḕ.ᜑ, A_0, A_0);
	}

	// Token: 0x060034CB RID: 13515 RVA: 0x003075B0 File Offset: 0x003065B0
	internal static ScreenSize ᜃ(string A_0)
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return (ScreenSize)spr\u19FA.ᜀ(sprḕ.\u1712, A_0, ScreenSize.Size800x600);
	}

	// Token: 0x060034CC RID: 13516 RVA: 0x00307604 File Offset: 0x00306604
	internal static string ᜀ(ScreenSize A_0)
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
		return (string)spr\u19FA.ᜀ(sprḕ.\u1713, A_0, "");
	}

	// Token: 0x060034CD RID: 13517 RVA: 0x0030765C File Offset: 0x0030665C
	internal static WidthType ᜂ(string A_0)
	{
		int num = 2;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 4;
				continue;
			case 1:
				if (!(A_0 == ClipboardData.b("ᡧ३ᡫ", num)))
				{
					num2 = 8;
					continue;
				}
				return WidthType.Percentage;
			case 3:
				num2 = 1;
				continue;
			case 4:
				goto IL_0059;
			case 5:
				if (true)
				{
				}
				num2 = 6;
				continue;
			case 6:
				if (!(A_0 == ClipboardData.b("१Ὡᡫŭ", num)))
				{
					num2 = 0;
					continue;
				}
				return WidthType.Auto;
			case 7:
				if (!(A_0 == ClipboardData.b("౧ቩ൫", num)))
				{
					num2 = 5;
					continue;
				}
				return WidthType.Twip;
			case 8:
				num2 = 7;
				continue;
			}
			if (A_0 == null)
			{
				goto IL_00F8;
			}
			num2 = 3;
		}
		return WidthType.Percentage;
		IL_0059:
		IL_00F8:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return WidthType.Twip;
		default:
			if (false)
			{
			}
			return WidthType.Auto;
		}
	}

	// Token: 0x060034CE RID: 13518 RVA: 0x00307780 File Offset: 0x00306780
	internal static string ᜀ(WidthType A_0)
	{
		int num = 18;
		for (;;)
		{
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch (A_0)
					{
					case WidthType.Auto:
						goto IL_009E;
					case WidthType.Percentage:
						goto IL_005E;
					case WidthType.Twip:
						goto IL_0045;
					default:
						num2 = 2;
						continue;
					}
					break;
				case 1:
					goto IL_0094;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0045;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_0045:
		return ClipboardData.b("ᱷɹᵻ", num);
		IL_005E:
		return ClipboardData.b("ࡷ\u1979ࡻ", num);
		IL_0094:
		if (true)
		{
		}
		return "";
		IL_009E:
		return ClipboardData.b("\u1977\u0f79ࡻᅽ", num);
	}

	// Token: 0x060034CF RID: 13519 RVA: 0x00307840 File Offset: 0x00306840
	internal static TextureStyle ᜁ(string A_0)
	{
		int num = 16;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 5;
				continue;
			case 1:
				goto IL_089B;
			case 2:
				goto IL_08DA;
			case 4:
			{
				int num3;
				if (spr᧓.\u17C6.TryGetValue(A_0, out num3))
				{
					num2 = 0;
					continue;
				}
				return TextureStyle.TextureNone;
			}
			case 5:
			{
				int num3;
				switch (num3)
				{
				case 0:
					goto IL_005E;
				case 1:
					return TextureStyle.TextureNil;
				case 2:
					return TextureStyle.TextureSolid;
				case 3:
				case 4:
					return TextureStyle.TextureDarkHorizontal;
				case 5:
				case 6:
					return TextureStyle.TextureDarkVertical;
				case 7:
				case 8:
					return TextureStyle.TextureDarkDiagonalDown;
				case 9:
				case 10:
					return TextureStyle.TextureDarkDiagonalUp;
				case 11:
				case 12:
					return TextureStyle.TextureDarkCross;
				case 13:
				case 14:
					return TextureStyle.TextureDarkDiagonalCross;
				case 15:
				case 16:
					return TextureStyle.TextureHorizontal;
				case 17:
				case 18:
					return TextureStyle.TextureVertical;
				case 19:
				case 20:
					return TextureStyle.TextureDiagonalDown;
				case 21:
				case 22:
					return TextureStyle.TextureDiagonalUp;
				case 23:
				case 24:
					return TextureStyle.TextureCross;
				case 25:
				case 26:
					return TextureStyle.TextureDiagonalCross;
				case 27:
				case 28:
					return TextureStyle.Texture5Percent;
				case 29:
				case 30:
					return TextureStyle.Texture10Percent;
				case 31:
				case 32:
					return TextureStyle.Texture12Pt5Percent;
				case 33:
				case 34:
					return TextureStyle.Texture15Percent;
				case 35:
				case 36:
					return TextureStyle.Texture20Percent;
				case 37:
				case 38:
					return TextureStyle.Texture25Percent;
				case 39:
				case 40:
					return TextureStyle.Texture30Percent;
				case 41:
				case 42:
					return TextureStyle.Texture35Percent;
				case 43:
				case 44:
					return TextureStyle.Texture37Pt5Percent;
				case 45:
				case 46:
					return TextureStyle.Texture40Percent;
				case 47:
				case 48:
					return TextureStyle.Texture45Percent;
				case 49:
				case 50:
					return TextureStyle.Texture50Percent;
				case 51:
				case 52:
					return TextureStyle.Texture55Percent;
				case 53:
				case 54:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007C;
					default:
						goto IL_074A;
					}
					break;
				case 55:
				case 56:
					return TextureStyle.Texture62Pt5Percent;
				case 57:
				case 58:
					return TextureStyle.Texture65Percent;
				case 59:
				case 60:
					return TextureStyle.Texture70Percent;
				case 61:
				case 62:
					return TextureStyle.Texture75Percent;
				case 63:
				case 64:
					return TextureStyle.Texture80Percent;
				case 65:
				case 66:
					return TextureStyle.Texture85Percent;
				case 67:
				case 68:
					return TextureStyle.Texture87Pt5Percent;
				case 69:
				case 70:
					return TextureStyle.Texture90Percent;
				case 71:
				case 72:
					return TextureStyle.Texture95Percent;
				default:
					num2 = 7;
					continue;
				}
				break;
			}
			case 6:
				spr᧓.\u17C6 = new Dictionary<string, int>(73)
				{
					{
						ClipboardData.b("ᕵᑷόᵻ౽", num),
						0
					},
					{
						ClipboardData.b("ᡵᅷᙹ", num),
						1
					},
					{
						ClipboardData.b("յ\u1777ᙹᕻ\u1a7d", num),
						2
					},
					{
						ClipboardData.b("ṵ\u1777ࡹٻ\u2d7d\uf47f\uf081\ued83\uf685\ued87", num),
						3
					},
					{
						ClipboardData.b("ṵ\u1777ࡹٻ卽\uf37f\uf681\uf683\uef85\uf887\uef89", num),
						4
					},
					{
						ClipboardData.b("uᵷࡹࡻ\u2d7d\uf47f\uf081\ued83\uf685\ued87", num),
						5
					},
					{
						ClipboardData.b("uᵷࡹࡻ卽\uf37f\uf681\uf683\uef85\uf887\uef89", num),
						6
					},
					{
						ClipboardData.b("ѵᵷ౹\u197b౽\uf37f\ue781삃\uef85\ue987\ued89\udf8b揄\ue28fﮑ\ue493\uf395", num),
						7
					},
					{
						ClipboardData.b("ѵᵷ౹\u197b౽\uf37f\ue781\ua983\ue285\ue187\ueb89\ueb8bꎍ\ue38f\ue691\ue693ﾕ\ue897ﾙ", num),
						8
					},
					{
						ClipboardData.b("ትᅷ᭹᭻\u2d7d\uf47f\uf081\ued83\uf685\ued87", num),
						9
					},
					{
						ClipboardData.b("ትᅷ᭹᭻卽\uf37f\uf681\uf683\uef85\uf887\uef89", num),
						10
					},
					{
						ClipboardData.b("ṵ\u1777ࡹٻ㵽\uf27f\ued81\uf783\uf585", num),
						11
					},
					{
						ClipboardData.b("ṵ\u1777ࡹٻ卽\ue37f\uf081\ueb83\uf585ﮇ", num),
						12
					},
					{
						ClipboardData.b("ትᅷ᭹᭻㵽\uf27f\ued81\uf783\uf585", num),
						13
					},
					{
						ClipboardData.b("ትᅷ᭹᭻卽\ue37f\uf081\ueb83\uf585ﮇ", num),
						14
					},
					{
						ClipboardData.b("ɵၷ፹ቻ㙽\uef7f\uf081ﺃ햅ﲇ\uf889\ue58bﺍ\uf58f", num),
						15
					},
					{
						ClipboardData.b("ɵၷ፹ቻ卽\ue87f\ued81\uf683ﲅꖇ黎\uf88bﲍ憐\ue291\uf193", num),
						16
					},
					{
						ClipboardData.b("ɵၷ፹ቻ⡽\ue57f\uf081\uf083햅ﲇ\uf889\ue58bﺍ\uf58f", num),
						17
					},
					{
						ClipboardData.b("ɵၷ፹ቻ卽\uf67f\ue781\uf683\uf285ꖇ黎\uf88bﲍ憐\ue291\uf193", num),
						18
					},
					{
						ClipboardData.b("ɵၷ፹ቻⱽ\ue57f\uf481\ue183\uf485ﮇ\uef89좋\ue78d\uf18f\uf591잓\ue295\uea97\uf399\uec9bﮝ", num),
						19
					},
					{
						ClipboardData.b("ɵၷ፹ቻ卽\uf27f\ue781\uf283\ue385慎黎\ue98bꎍ\uf48fﮑ\uf593\uf195떗\ue999\ue89b\uec9d즟튡솣", num),
						20
					},
					{
						ClipboardData.b("ɵၷ፹ቻ㩽\ue97f\ue381\ue383햅ﲇ\uf889\ue58bﺍ\uf58f", num),
						21
					},
					{
						ClipboardData.b("ɵၷ፹ቻ卽\ue47f\ueb81\ue583\ue185ꖇ黎\uf88bﲍ憐\ue291\uf193", num),
						22
					},
					{
						ClipboardData.b("ɵၷ፹ቻ㙽\uef7f\uf081ﺃ얅慎\ue589ﾋﶍ", num),
						23
					},
					{
						ClipboardData.b("ɵၷ፹ቻ卽\ue87f\ued81\uf683ﲅꖇ\ue989ﺋ\ue18d\ue38f\ue191", num),
						24
					},
					{
						ClipboardData.b("ɵၷ፹ቻ㩽\ue97f\ue381\ue383얅慎\ue589ﾋﶍ", num),
						25
					},
					{
						ClipboardData.b("ɵၷ፹ቻ卽\ue47f\ueb81\ue583\ue185ꖇ\ue989ﺋ\ue18d\ue38f\ue191", num),
						26
					},
					{
						ClipboardData.b("ٵ᭷\u0e79䥻", num),
						27
					},
					{
						ClipboardData.b("ٵ᭷\u0e79养䭽", num),
						28
					},
					{
						ClipboardData.b("ٵ᭷\u0e79䵻乽", num),
						29
					},
					{
						ClipboardData.b("ٵ᭷\u0e79养佽끿", num),
						30
					},
					{
						ClipboardData.b("ٵ᭷\u0e79䵻䱽", num),
						31
					},
					{
						ClipboardData.b("ٵ᭷\u0e79养佽뉿", num),
						32
					},
					{
						ClipboardData.b("ٵ᭷\u0e79䵻䭽", num),
						33
					},
					{
						ClipboardData.b("ٵ᭷\u0e79养佽땿", num),
						34
					},
					{
						ClipboardData.b("ٵ᭷\u0e79乻乽", num),
						35
					},
					{
						ClipboardData.b("ٵ᭷\u0e79养䱽끿", num),
						36
					},
					{
						ClipboardData.b("ٵ᭷\u0e79乻䭽", num),
						37
					},
					{
						ClipboardData.b("ٵ᭷\u0e79养䱽땿", num),
						38
					},
					{
						ClipboardData.b("ٵ᭷\u0e79佻乽", num),
						39
					},
					{
						ClipboardData.b("ٵ᭷\u0e79养䵽끿", num),
						40
					},
					{
						ClipboardData.b("ٵ᭷\u0e79佻䭽", num),
						41
					},
					{
						ClipboardData.b("ٵ᭷\u0e79养䵽땿", num),
						42
					},
					{
						ClipboardData.b("ٵ᭷\u0e79佻䥽", num),
						43
					},
					{
						ClipboardData.b("ٵ᭷\u0e79养䵽띿", num),
						44
					},
					{
						ClipboardData.b("ٵ᭷\u0e79䡻乽", num),
						45
					},
					{
						ClipboardData.b("ٵ᭷\u0e79养䩽끿", num),
						46
					},
					{
						ClipboardData.b("ٵ᭷\u0e79䡻䭽", num),
						47
					},
					{
						ClipboardData.b("ٵ᭷\u0e79养䩽땿", num),
						48
					},
					{
						ClipboardData.b("ٵ᭷\u0e79䥻乽", num),
						49
					},
					{
						ClipboardData.b("ٵ᭷\u0e79养䭽끿", num),
						50
					},
					{
						ClipboardData.b("ٵ᭷\u0e79䥻䭽", num),
						51
					},
					{
						ClipboardData.b("ٵ᭷\u0e79养䭽땿", num),
						52
					},
					{
						ClipboardData.b("ٵ᭷\u0e79䩻乽", num),
						53
					},
					{
						ClipboardData.b("ٵ᭷\u0e79养䡽끿", num),
						54
					},
					{
						ClipboardData.b("ٵ᭷\u0e79䩻䱽", num),
						55
					},
					{
						ClipboardData.b("ٵ᭷\u0e79养䡽뉿", num),
						56
					},
					{
						ClipboardData.b("ٵ᭷\u0e79䩻䭽", num),
						57
					},
					{
						ClipboardData.b("ٵ᭷\u0e79养䡽땿", num),
						58
					},
					{
						ClipboardData.b("ٵ᭷\u0e79䭻乽", num),
						59
					},
					{
						ClipboardData.b("ٵ᭷\u0e79养䥽끿", num),
						60
					},
					{
						ClipboardData.b("ٵ᭷\u0e79䭻䭽", num),
						61
					},
					{
						ClipboardData.b("ٵ᭷\u0e79养䥽땿", num),
						62
					},
					{
						ClipboardData.b("ٵ᭷\u0e79䑻乽", num),
						63
					},
					{
						ClipboardData.b("ٵ᭷\u0e79养䙽끿", num),
						64
					},
					{
						ClipboardData.b("ٵ᭷\u0e79䑻䭽", num),
						65
					},
					{
						ClipboardData.b("ٵ᭷\u0e79养䙽땿", num),
						66
					},
					{
						ClipboardData.b("ٵ᭷\u0e79䑻䥽", num),
						67
					},
					{
						ClipboardData.b("ٵ᭷\u0e79养䙽띿", num),
						68
					},
					{
						ClipboardData.b("ٵ᭷\u0e79䕻乽", num),
						69
					},
					{
						ClipboardData.b("ٵ᭷\u0e79养䝽끿", num),
						70
					},
					{
						ClipboardData.b("ٵ᭷\u0e79䕻䭽", num),
						71
					},
					{
						ClipboardData.b("ٵ᭷\u0e79养䝽땿", num),
						72
					}
				};
				num2 = 1;
				continue;
			case 7:
				num2 = 2;
				continue;
			case 8:
				goto IL_007C;
			case 9:
				if (spr᧓.\u17C6 == null)
				{
					num2 = 6;
					continue;
				}
				goto IL_089B;
			}
			if (A_0 != null)
			{
				num2 = 8;
				continue;
			}
			return TextureStyle.TextureNone;
			IL_007C:
			num2 = 9;
			continue;
			IL_089B:
			num2 = 4;
		}
		return TextureStyle.Texture45Percent;
		IL_005E:
		if (true)
		{
		}
		return TextureStyle.TextureNone;
		IL_074A:
		if (false)
		{
		}
		return TextureStyle.Texture60Percent;
		IL_08DA:
		return TextureStyle.TextureNone;
	}

	// Token: 0x060034D0 RID: 13520 RVA: 0x00308138 File Offset: 0x00307138
	internal static string ᜀ(TextureStyle A_0, bool A_1)
	{
		int num = 13;
		for (;;)
		{
			int num2 = 28;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!A_1)
					{
						num2 = 54;
						continue;
					}
					goto IL_0BFF;
				case 1:
					goto IL_0EFD;
				case 2:
					if (!A_1)
					{
						num2 = 92;
						continue;
					}
					goto IL_0920;
				case 3:
					goto IL_048C;
				case 4:
					goto IL_03BF;
				case 5:
					if (!A_1)
					{
						num2 = 86;
						continue;
					}
					goto IL_04DC;
				case 6:
					if (!A_1)
					{
						num2 = 23;
						continue;
					}
					goto IL_08E4;
				case 7:
					if (!A_1)
					{
						num2 = 80;
						continue;
					}
					goto IL_0F63;
				case 8:
					goto IL_091B;
				case 9:
					if (A_0 != TextureStyle.TextureNil)
					{
						num2 = 53;
						continue;
					}
					goto IL_05D8;
				case 10:
					goto IL_0ACA;
				case 11:
					if (!A_1)
					{
						num2 = 30;
						continue;
					}
					goto IL_04BE;
				case 12:
					goto IL_0E46;
				case 13:
					if (!A_1)
					{
						num2 = 69;
						continue;
					}
					goto IL_076D;
				case 14:
					if (!A_1)
					{
						num2 = 3;
						continue;
					}
					goto IL_0E1B;
				case 15:
					goto IL_0A4C;
				case 16:
					goto IL_0BFA;
				case 17:
					goto IL_035F;
				case 18:
					if (!A_1)
					{
						num2 = 29;
						continue;
					}
					goto IL_0EC3;
				case 19:
					goto IL_0708;
				case 20:
					if (!A_1)
					{
						num2 = 4;
						continue;
					}
					goto IL_051B;
				case 21:
					if (!A_1)
					{
						num2 = 93;
						continue;
					}
					goto IL_07B8;
				case 22:
					goto IL_05D3;
				case 23:
					goto IL_0A1C;
				case 24:
					goto IL_0F8E;
				case 25:
					if (!A_1)
					{
						num2 = 76;
						continue;
					}
					goto IL_04CD;
				case 26:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0B19;
					default:
						goto IL_0B60;
					}
					break;
				case 27:
					goto IL_0D56;
				case 28:
					switch (A_0)
					{
					case TextureStyle.TextureNone:
						goto IL_0976;
					case TextureStyle.TextureSolid:
						goto IL_054B;
					case TextureStyle.Texture5Percent:
						num2 = 36;
						continue;
					case TextureStyle.Texture10Percent:
						num2 = 55;
						continue;
					case TextureStyle.Texture20Percent:
						num2 = 78;
						continue;
					case TextureStyle.Texture25Percent:
						num2 = 72;
						continue;
					case TextureStyle.Texture30Percent:
						num2 = 37;
						continue;
					case TextureStyle.Texture40Percent:
						num2 = 79;
						continue;
					case TextureStyle.Texture50Percent:
						num2 = 57;
						continue;
					case TextureStyle.Texture60Percent:
						num2 = 2;
						continue;
					case TextureStyle.Texture70Percent:
						num2 = 13;
						continue;
					case TextureStyle.Texture75Percent:
						num2 = 95;
						continue;
					case TextureStyle.Texture80Percent:
						num2 = 56;
						continue;
					case TextureStyle.Texture90Percent:
						num2 = 6;
						continue;
					case TextureStyle.TextureDarkHorizontal:
						num2 = 52;
						continue;
					case TextureStyle.TextureDarkVertical:
						num2 = 0;
						continue;
					case TextureStyle.TextureDarkDiagonalDown:
						num2 = 70;
						continue;
					case TextureStyle.TextureDarkDiagonalUp:
						num2 = 33;
						continue;
					case TextureStyle.TextureDarkCross:
						num2 = 96;
						continue;
					case TextureStyle.TextureDarkDiagonalCross:
						num2 = 47;
						continue;
					case TextureStyle.TextureHorizontal:
						num2 = 51;
						continue;
					case TextureStyle.TextureVertical:
						num2 = 64;
						continue;
					case TextureStyle.TextureDiagonalDown:
						num2 = 18;
						continue;
					case TextureStyle.TextureDiagonalUp:
						num2 = 25;
						continue;
					case TextureStyle.TextureCross:
						num2 = 71;
						continue;
					case TextureStyle.TextureDiagonalCross:
						num2 = 20;
						continue;
					case (TextureStyle)26:
					case (TextureStyle)27:
					case (TextureStyle)28:
					case (TextureStyle)29:
					case (TextureStyle)30:
					case (TextureStyle)31:
					case (TextureStyle)32:
					case (TextureStyle)33:
					case (TextureStyle)34:
						goto IL_0FDE;
					case TextureStyle.Texture2Pt5Percent:
						num2 = 102;
						continue;
					case TextureStyle.Texture7Pt5Percent:
						num2 = 94;
						continue;
					case TextureStyle.Texture12Pt5Percent:
						num2 = 11;
						continue;
					case TextureStyle.Texture15Percent:
						num2 = 58;
						continue;
					case TextureStyle.Texture17Pt5Percent:
						num2 = 42;
						continue;
					case TextureStyle.Texture22Pt5Percent:
						num2 = 48;
						continue;
					case TextureStyle.Texture27Pt5Percent:
						num2 = 97;
						continue;
					case TextureStyle.Texture32Pt5Percent:
						num2 = 61;
						continue;
					case TextureStyle.Texture35Percent:
						num2 = 14;
						continue;
					case TextureStyle.Texture37Pt5Percent:
						num2 = 35;
						continue;
					case TextureStyle.Texture42Pt5Percent:
						num2 = 5;
						continue;
					case TextureStyle.Texture45Percent:
						num2 = 101;
						continue;
					case TextureStyle.Texture47Pt5Percent:
						num2 = 34;
						continue;
					case TextureStyle.Texture52Pt5Percent:
						num2 = 63;
						continue;
					case TextureStyle.Texture55Percent:
						num2 = 75;
						continue;
					case TextureStyle.Texture57Pt5Percent:
						num2 = 91;
						continue;
					case TextureStyle.Texture62Pt5Percent:
						num2 = 21;
						continue;
					case TextureStyle.Texture65Percent:
						num2 = 7;
						continue;
					case TextureStyle.Texture67Pt5Percent:
						num2 = 104;
						continue;
					case TextureStyle.Texture72Pt5Percent:
						num2 = 68;
						continue;
					case TextureStyle.Texture77Pt5Percent:
						num2 = 87;
						continue;
					case TextureStyle.Texture82Pt5Percent:
						num2 = 32;
						continue;
					case TextureStyle.Texture85Percent:
						num2 = 59;
						continue;
					case TextureStyle.Texture87Pt5Percent:
						num2 = 77;
						continue;
					case TextureStyle.Texture92Pt5Percent:
						num2 = 84;
						continue;
					case TextureStyle.Texture95Percent:
						num2 = 41;
						continue;
					case TextureStyle.Texture97Pt5Percent:
						num2 = 99;
						continue;
					default:
						num2 = 39;
						continue;
					}
					break;
				case 29:
					goto IL_0F22;
				case 30:
					goto IL_0E16;
				case 31:
					goto IL_04B9;
				case 32:
					if (!A_1)
					{
						num2 = 49;
						continue;
					}
					goto IL_0BC0;
				case 33:
					if (!A_1)
					{
						num2 = 44;
						continue;
					}
					goto IL_0EB4;
				case 34:
					if (!A_1)
					{
						num2 = 90;
						continue;
					}
					goto IL_09F1;
				case 35:
					if (!A_1)
					{
						num2 = 16;
						continue;
					}
					goto IL_077C;
				case 36:
					if (!A_1)
					{
						num2 = 40;
						continue;
					}
					goto IL_0BA2;
				case 37:
					if (!A_1)
					{
						num2 = 10;
						continue;
					}
					goto IL_078B;
				case 38:
					goto IL_0CB4;
				case 39:
					num2 = 9;
					continue;
				case 40:
					goto IL_0516;
				case 41:
					if (!A_1)
					{
						num2 = 73;
						continue;
					}
					goto IL_08D5;
				case 42:
					if (!A_1)
					{
						num2 = 65;
						continue;
					}
					goto IL_06B0;
				case 43:
					goto IL_0861;
				case 44:
					goto IL_0882;
				case 45:
					goto IL_0DD4;
				case 46:
					goto IL_0D86;
				case 47:
					if (!A_1)
					{
						num2 = 17;
						continue;
					}
					goto IL_0605;
				case 48:
					if (!A_1)
					{
						num2 = 26;
						continue;
					}
					goto IL_0A90;
				case 49:
					goto IL_0DF5;
				case 50:
					goto IL_0630;
				case 51:
					if (!A_1)
					{
						num2 = 22;
						continue;
					}
					goto IL_0422;
				case 52:
					if (!A_1)
					{
						num2 = 100;
						continue;
					}
					goto IL_0FB1;
				case 53:
					num2 = 74;
					continue;
				case 54:
					goto IL_0B9D;
				case 55:
					if (!A_1)
					{
						num2 = 24;
						continue;
					}
					goto IL_04EB;
				case 56:
					if (!A_1)
					{
						num2 = 19;
						continue;
					}
					goto IL_0F54;
				case 57:
					if (!A_1)
					{
						num2 = 103;
						continue;
					}
					goto IL_0C4A;
				case 58:
					if (!A_1)
					{
						num2 = 15;
						continue;
					}
					goto IL_0F45;
				case 59:
					if (!A_1)
					{
						goto IL_0B19;
					}
					goto IL_0ADE;
				case 60:
					goto IL_07B6;
				case 61:
					if (!A_1)
					{
						num2 = 105;
						continue;
					}
					goto IL_0E4B;
				case 62:
					goto IL_066F;
				case 63:
					if (!A_1)
					{
						num2 = 81;
						continue;
					}
					goto IL_0FA2;
				case 64:
					if (!A_1)
					{
						num2 = 62;
						continue;
					}
					goto IL_06DD;
				case 65:
					goto IL_094B;
				case 66:
					goto IL_038F;
				case 67:
					goto IL_0C93;
				case 68:
					if (!A_1)
					{
						num2 = 66;
						continue;
					}
					goto IL_07C7;
				case 69:
					goto IL_0840;
				case 70:
					if (!A_1)
					{
						num2 = 98;
						continue;
					}
					goto IL_0C68;
				case 71:
					if (!A_1)
					{
						num2 = 43;
						continue;
					}
					goto IL_0683;
				case 72:
					if (!A_1)
					{
						num2 = 8;
						continue;
					}
					goto IL_08C6;
				case 73:
					goto IL_0B45;
				case 74:
					goto IL_040E;
				case 75:
					if (!A_1)
					{
						num2 = 27;
						continue;
					}
					goto IL_0E5A;
				case 76:
					goto IL_0D35;
				case 77:
					if (!A_1)
					{
						num2 = 31;
						continue;
					}
					goto IL_08F3;
				case 78:
					if (!A_1)
					{
						num2 = 82;
						continue;
					}
					goto IL_070D;
				case 79:
					if (!A_1)
					{
						num2 = 60;
						continue;
					}
					goto IL_03F4;
				case 80:
					goto IL_0738;
				case 81:
					goto IL_0A6D;
				case 82:
					goto IL_0585;
				case 83:
					goto IL_0CD5;
				case 84:
					if (!A_1)
					{
						num2 = 45;
						continue;
					}
					goto IL_0F36;
				case 85:
					goto IL_0B24;
				case 86:
					goto IL_0336;
				case 87:
					if (!A_1)
					{
						num2 = 12;
						continue;
					}
					goto IL_0D5B;
				case 88:
					goto IL_09A1;
				case 89:
					goto IL_03E0;
				case 90:
					goto IL_06AE;
				case 91:
					if (!A_1)
					{
						num2 = 89;
						continue;
					}
					goto IL_0E96;
				case 92:
					goto IL_0546;
				case 93:
					goto IL_0D05;
				case 94:
					if (!A_1)
					{
						num2 = 38;
						continue;
					}
					goto IL_0ACF;
				case 95:
					if (!A_1)
					{
						num2 = 88;
						continue;
					}
					goto IL_0806;
				case 96:
					if (!A_1)
					{
						num2 = 67;
						continue;
					}
					goto IL_08B7;
				case 97:
					if (!A_1)
					{
						num2 = 50;
						continue;
					}
					goto IL_0815;
				case 98:
					goto IL_0651;
				case 99:
					if (!A_1)
					{
						num2 = 46;
						continue;
					}
					goto IL_0C3B;
				case 100:
					goto IL_08B2;
				case 101:
					if (!A_1)
					{
						num2 = 1;
						continue;
					}
					goto IL_09A6;
				case 102:
					if (!A_1)
					{
						num2 = 106;
						continue;
					}
					goto IL_0AFC;
				case 103:
					goto IL_07F2;
				case 104:
					if (!A_1)
					{
						num2 = 83;
						continue;
					}
					goto IL_0AED;
				case 105:
					goto IL_046B;
				case 106:
					goto IL_02F7;
				}
				break;
				IL_0B19:
				num2 = 85;
			}
		}
		IL_02F7:
		return ClipboardData.b("ͲᙴͶ呸乺", num);
		IL_0336:
		if (true)
		{
		}
		return ClipboardData.b("ͲᙴͶ呸佺䵼", num);
		IL_035F:
		return ClipboardData.b("\u1772ᱴᙶṸ噺Ṽൾ\uee80\uf082\uf684", num);
		IL_038F:
		return ClipboardData.b("ͲᙴͶ呸䱺䵼", num);
		IL_03BF:
		return ClipboardData.b("ݲᵴṶ\u1778噺\u197cᙾ\ue080\ue482ꢄ\ue486ﮈ\ue48aﺌﲎ", num);
		IL_03E0:
		return ClipboardData.b("ͲᙴͶ呸乺䡼", num);
		IL_03F4:
		return ClipboardData.b("ͲᙴͶ䵸䭺", num);
		IL_040E:
		goto IL_0FDE;
		IL_0422:
		return ClipboardData.b("ݲᵴṶ\u1778㍺ቼൾﮀ킂\uf184\uf586\ue088ﮊ\ue88c", num);
		IL_046B:
		return ClipboardData.b("ͲᙴͶ呸䡺䡼", num);
		IL_048C:
		return ClipboardData.b("ͲᙴͶ呸䡺䡼", num);
		IL_04B9:
		return ClipboardData.b("ͲᙴͶ呸䍺䩼", num);
		IL_04BE:
		return ClipboardData.b("ͲᙴͶ䡸䥺", num);
		IL_04CD:
		return ClipboardData.b("ݲᵴṶ\u1778㽺ᑼṾ\ue680킂\uf184\uf586\ue088ﮊ\ue88c", num);
		IL_04DC:
		return ClipboardData.b("ͲᙴͶ䵸䭺", num);
		IL_04EB:
		return ClipboardData.b("ͲᙴͶ䡸䭺", num);
		IL_0516:
		return ClipboardData.b("ͲᙴͶ呸乺", num);
		IL_051B:
		return ClipboardData.b("ݲᵴṶ\u1778㽺ᑼṾ\ue680삂\uf784\ue886愈\uf88a", num);
		IL_0546:
		return ClipboardData.b("ͲᙴͶ呸䵺䵼", num);
		IL_054B:
		return ClipboardData.b("r\u1a74᭶ၸὺ", num);
		IL_0585:
		return ClipboardData.b("ͲᙴͶ呸䥺䵼", num);
		IL_05D3:
		return ClipboardData.b("ݲᵴṶ\u1778噺ᕼၾ\uf380廬ꢄ\uf486ﶈ力\ue48cﾎ\uf490", num);
		IL_05D8:
		return ClipboardData.b("ᵲᱴ᭶", num);
		IL_0605:
		return ClipboardData.b("\u1772ᱴᙶṸ㡺\u0f7cၾ\uf280\uf082", num);
		IL_0630:
		return ClipboardData.b("ͲᙴͶ呸䡺䵼", num);
		IL_0651:
		return ClipboardData.b("Ų\u1074Ŷᱸॺ\u0e7c\u1a7e검\ue782\uec84\ue686\uee88Ꚋﺌﮎ\ue390朗\ue594\uf296", num);
		IL_066F:
		return ClipboardData.b("ݲᵴṶ\u1778噺\u0b7c\u1a7e\uf380\uf782ꢄ\uf486ﶈ力\ue48cﾎ\uf490", num);
		IL_0683:
		return ClipboardData.b("ݲᵴṶ\u1778㍺ቼൾﮀ삂\uf784\ue886愈\uf88a", num);
		IL_06AE:
		return ClipboardData.b("ͲᙴͶ呸佺䡼", num);
		IL_06B0:
		return ClipboardData.b("ͲᙴͶ䭸䭺", num);
		IL_06DD:
		return ClipboardData.b("ݲᵴṶ\u1778\u2d7a\u187cൾ\uf580킂\uf184\uf586\ue088ﮊ\ue88c", num);
		IL_0708:
		return ClipboardData.b("ͲᙴͶ呸䍺䵼", num);
		IL_070D:
		return ClipboardData.b("ͲᙴͶ䭸䭺", num);
		IL_0738:
		return ClipboardData.b("ͲᙴͶ呸䵺䡼", num);
		IL_076D:
		return ClipboardData.b("ͲᙴͶ乸䭺", num);
		IL_077C:
		return ClipboardData.b("ͲᙴͶ䩸䱺", num);
		IL_078B:
		return ClipboardData.b("ͲᙴͶ䩸䭺", num);
		IL_07B6:
		return ClipboardData.b("ͲᙴͶ呸佺䵼", num);
		IL_07B8:
		return ClipboardData.b("ͲᙴͶ佸䥺", num);
		IL_07C7:
		return ClipboardData.b("ͲᙴͶ乸䭺", num);
		IL_07F2:
		return ClipboardData.b("ͲᙴͶ呸乺䵼", num);
		IL_0806:
		return ClipboardData.b("ͲᙴͶ乸乺", num);
		IL_0815:
		return ClipboardData.b("ͲᙴͶ䩸䭺", num);
		IL_0840:
		return ClipboardData.b("ͲᙴͶ呸䱺䵼", num);
		IL_0861:
		return ClipboardData.b("ݲᵴṶ\u1778噺ᕼၾ\uf380廬ꢄ\ue486ﮈ\ue48aﺌﲎ", num);
		IL_0882:
		return ClipboardData.b("\u1772ᱴᙶṸ噺\u0e7c\u0b7e\uf380\uea82\uf584\ue286", num);
		IL_08B2:
		return ClipboardData.b("\u1b72\u1a74ն\u0378噺\u0e7c\u0b7e\uf380\uea82\uf584\ue286", num);
		IL_08B7:
		return ClipboardData.b("\u1b72\u1a74ն\u0378㡺\u0f7cၾ\uf280\uf082", num);
		IL_08C6:
		return ClipboardData.b("ͲᙴͶ䭸乺", num);
		IL_08D5:
		return ClipboardData.b("ͲᙴͶ䁸乺", num);
		IL_08E4:
		return ClipboardData.b("ͲᙴͶ䁸䭺", num);
		IL_08F3:
		return ClipboardData.b("ͲᙴͶ䅸䱺", num);
		IL_091B:
		return ClipboardData.b("ͲᙴͶ呸䥺䡼", num);
		IL_0920:
		return ClipboardData.b("ͲᙴͶ佸䭺", num);
		IL_094B:
		return ClipboardData.b("ͲᙴͶ呸䥺䵼", num);
		IL_0976:
		return ClipboardData.b("\u1072ᥴቶᡸॺ", num);
		IL_09A1:
		return ClipboardData.b("ͲᙴͶ呸䱺䡼", num);
		IL_09A6:
		return ClipboardData.b("ͲᙴͶ䵸乺", num);
		IL_09F1:
		return ClipboardData.b("ͲᙴͶ䵸乺", num);
		IL_0A1C:
		return ClipboardData.b("ͲᙴͶ呸䉺䵼", num);
		IL_0A4C:
		return ClipboardData.b("ͲᙴͶ呸䩺䡼", num);
		IL_0A6D:
		return ClipboardData.b("ͲᙴͶ呸乺䵼", num);
		IL_0A90:
		return ClipboardData.b("ͲᙴͶ䭸乺", num);
		IL_0ACA:
		return ClipboardData.b("ͲᙴͶ呸䡺䵼", num);
		IL_0ACF:
		return ClipboardData.b("ͲᙴͶ䡸䭺", num);
		IL_0ADE:
		return ClipboardData.b("ͲᙴͶ䅸乺", num);
		IL_0AED:
		return ClipboardData.b("ͲᙴͶ佸乺", num);
		IL_0AFC:
		return ClipboardData.b("ͲᙴͶ䱸", num);
		IL_0B24:
		return ClipboardData.b("ͲᙴͶ呸䍺䡼", num);
		IL_0B45:
		return ClipboardData.b("ͲᙴͶ呸䉺䡼", num);
		IL_0B60:
		if (false)
		{
		}
		return ClipboardData.b("ͲᙴͶ呸䥺䡼", num);
		IL_0B9D:
		return ClipboardData.b("ղ\u1074ն൸噺\u0e7c\u0b7e\uf380\uea82\uf584\ue286", num);
		IL_0BA2:
		return ClipboardData.b("ͲᙴͶ䱸", num);
		IL_0BC0:
		return ClipboardData.b("ͲᙴͶ䅸乺", num);
		IL_0BFA:
		return ClipboardData.b("ͲᙴͶ呸䡺䩼", num);
		IL_0BFF:
		return ClipboardData.b("ղ\u1074ն൸⡺ॼൾ\ue880\uf382\ue084", num);
		IL_0C3B:
		return ClipboardData.b("ͲᙴͶ䁸乺", num);
		IL_0C4A:
		return ClipboardData.b("ͲᙴͶ䱸䭺", num);
		IL_0C68:
		return ClipboardData.b("Ų\u1074Ŷᱸॺ\u0e7c\u1a7e얀\uea82\ue484\ue086\uda88ﾊﾌ\ue68e\ue190\uf692", num);
		IL_0C93:
		return ClipboardData.b("\u1b72\u1a74ն\u0378噺Ṽൾ\uee80\uf082\uf684", num);
		IL_0CB4:
		return ClipboardData.b("ͲᙴͶ呸䩺䵼", num);
		IL_0CD5:
		return ClipboardData.b("ͲᙴͶ呸䵺䡼", num);
		IL_0D05:
		return ClipboardData.b("ͲᙴͶ呸䵺佼", num);
		IL_0D35:
		return ClipboardData.b("ݲᵴṶ\u1778噺\u197cᙾ\ue080\ue482ꢄ\uf486ﶈ力\ue48cﾎ\uf490", num);
		IL_0D56:
		return ClipboardData.b("ͲᙴͶ呸乺䡼", num);
		IL_0D5B:
		return ClipboardData.b("ͲᙴͶ䅸䭺", num);
		IL_0D86:
		return ClipboardData.b("ͲᙴͶ呸䉺䡼", num);
		IL_0DD4:
		return ClipboardData.b("ͲᙴͶ呸䉺䵼", num);
		IL_0DF5:
		return ClipboardData.b("ͲᙴͶ呸䍺䡼", num);
		IL_0E16:
		return ClipboardData.b("ͲᙴͶ呸䩺佼", num);
		IL_0E1B:
		return ClipboardData.b("ͲᙴͶ䩸乺", num);
		IL_0E46:
		return ClipboardData.b("ͲᙴͶ呸䍺䵼", num);
		IL_0E4B:
		return ClipboardData.b("ͲᙴͶ䩸乺", num);
		IL_0E5A:
		return ClipboardData.b("ͲᙴͶ䱸乺", num);
		IL_0E96:
		return ClipboardData.b("ͲᙴͶ䱸乺", num);
		IL_0EB4:
		return ClipboardData.b("\u1772ᱴᙶṸ⡺ॼൾ\ue880\uf382\ue084", num);
		IL_0EC3:
		return ClipboardData.b("ݲᵴṶ\u1778⥺\u187cॾ\ue480\uf182\uf684\ue286춈\ue28a\uec8c\ue88e슐\ue792\ue794ﺖ\ue998ﺚ", num);
		IL_0EFD:
		return ClipboardData.b("ͲᙴͶ呸佺䡼", num);
		IL_0F22:
		return ClipboardData.b("ݲᵴṶ\u1778噺\u0f7c\u1a7e\uf780\ue682\uf784\uf486\uec88Ꚋ\ue98c\ue68e\uf090\uf492뢔\ue496\ued98\ue99a\uf49c\uef9e쒠", num);
		IL_0F36:
		return ClipboardData.b("ͲᙴͶ䁸䭺", num);
		IL_0F45:
		return ClipboardData.b("ͲᙴͶ䡸乺", num);
		IL_0F54:
		return ClipboardData.b("ͲᙴͶ䅸䭺", num);
		IL_0F63:
		return ClipboardData.b("ͲᙴͶ佸乺", num);
		IL_0F8E:
		return ClipboardData.b("ͲᙴͶ呸䩺䵼", num);
		IL_0FA2:
		return ClipboardData.b("ͲᙴͶ䱸䭺", num);
		IL_0FB1:
		return ClipboardData.b("\u1b72\u1a74ն\u0378⡺ॼൾ\ue880\uf382\ue084", num);
		IL_0FDE:
		return ClipboardData.b("ᵲᱴ᭶", num);
	}

	// Token: 0x060034D1 RID: 13521 RVA: 0x00309134 File Offset: 0x00308134
	internal static TextOrientation ᜀ(string A_0)
	{
		int num = 18;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 6;
				continue;
			case 1:
				num2 = 5;
				continue;
			case 2:
				return TextOrientation.Horizontal;
			case 3:
				goto IL_0264;
			case 4:
				num2 = 2;
				continue;
			case 5:
			{
				int num3;
				switch (num3)
				{
				case 0:
				case 1:
				case 2:
					return TextOrientation.Upward;
				case 3:
				case 4:
				case 5:
					return TextOrientation.Horizontal;
				case 6:
				case 7:
				case 8:
					return TextOrientation.HorizontalRotatedFarEast;
				case 9:
				case 10:
				case 11:
					return TextOrientation.VerticalFarEast;
				case 12:
				case 13:
				case 14:
					goto IL_0200;
				default:
					num2 = 4;
					continue;
				}
				break;
			}
			case 6:
				if (spr᧓.\u17C7 == null)
				{
					num2 = 9;
					continue;
				}
				goto IL_0264;
			case 8:
			{
				int num3;
				if (spr᧓.\u17C7.TryGetValue(A_0, out num3))
				{
					num2 = 1;
					continue;
				}
				return TextOrientation.Horizontal;
			}
			case 9:
				spr᧓.\u17C7 = new Dictionary<string, int>(15)
				{
					{
						ClipboardData.b("ᑷࡹ", num),
						0
					},
					{
						ClipboardData.b("\u1a77\u0e79ほ౽", num),
						1
					},
					{
						ClipboardData.b("\u1a77\u0e79养ች\uf27f", num),
						2
					},
					{
						ClipboardData.b("౷\u1879", num),
						3
					},
					{
						ClipboardData.b("ᑷࡹ⡻ᱽ", num),
						4
					},
					{
						ClipboardData.b("ᑷࡹ养\u0a7d\ue27f", num),
						5
					},
					{
						ClipboardData.b("౷\u1879⩻", num),
						6
					},
					{
						ClipboardData.b("ᑷࡹ⡻ᱽ홿", num),
						7
					},
					{
						ClipboardData.b("ᑷࡹ养\u0a7d\ue27f꾁\uf283", num),
						8
					},
					{
						ClipboardData.b("\u0a77ᙹ⩻", num),
						9
					},
					{
						ClipboardData.b("౷\u1879\u2e7bች홿", num),
						10
					},
					{
						ClipboardData.b("౷\u1879养౽\uec7f꾁\uf283", num),
						11
					},
					{
						ClipboardData.b("\u0a77ᙹ", num),
						12
					},
					{
						ClipboardData.b("౷\u1879\u2e7bች", num),
						13
					},
					{
						ClipboardData.b("౷\u1879养౽\uec7f", num),
						14
					}
				};
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0200;
				default:
					if (false)
					{
					}
					num2 = 3;
					continue;
				}
				break;
			}
			if (A_0 != null)
			{
				num2 = 0;
				continue;
			}
			return TextOrientation.Horizontal;
			IL_0264:
			num2 = 8;
		}
		return TextOrientation.HorizontalRotatedFarEast;
		IL_0200:
		if (true)
		{
		}
		return TextOrientation.Downward;
	}

	// Token: 0x060034D2 RID: 13522 RVA: 0x003093EC File Offset: 0x003083EC
	internal static string ᜀ(TextOrientation A_0, bool A_1)
	{
		int num = 17;
		for (;;)
		{
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_012E;
				case 1:
					if (!A_1)
					{
						num2 = 0;
						continue;
					}
					goto IL_01C2;
				case 2:
					goto IL_00E3;
				case 3:
					if (!A_1)
					{
						num2 = 9;
						continue;
					}
					goto IL_01B3;
				case 4:
					goto IL_00FE;
				case 5:
					if (true)
					{
					}
					if (!A_1)
					{
						num2 = 10;
						continue;
					}
					goto IL_0103;
				case 6:
					goto IL_017A;
				case 7:
					switch (A_0)
					{
					case TextOrientation.Horizontal:
						num2 = 3;
						continue;
					case TextOrientation.Downward:
						num2 = 5;
						continue;
					case (TextOrientation)2:
						goto IL_01D1;
					case TextOrientation.Upward:
						num2 = 12;
						continue;
					case TextOrientation.HorizontalRotatedFarEast:
						num2 = 1;
						continue;
					case TextOrientation.VerticalFarEast:
						num2 = 11;
						continue;
					default:
						num2 = 8;
						continue;
					}
					break;
				case 8:
					num2 = 6;
					continue;
				case 9:
					goto IL_0195;
				case 10:
					goto IL_00C8;
				case 11:
					if (!A_1)
					{
						num2 = 4;
						continue;
					}
					goto IL_0151;
				case 12:
					if (!A_1)
					{
						num2 = 2;
						continue;
					}
					goto IL_0098;
				}
				break;
			}
		}
		IL_007A:
		return ClipboardData.b("Ͷ᭸噺\u0f7c\u137e검\uf582", num);
		IL_0098:
		return ClipboardData.b("ᕶ൸㝺\u0f7c", num);
		IL_00C8:
		return ClipboardData.b("Ͷ᭸噺\u0f7c\u137e", num);
		IL_00E3:
		return ClipboardData.b("ᕶ൸噺ᅼൾ", num);
		IL_00FE:
		goto IL_007A;
		IL_0103:
		return ClipboardData.b("Ͷ᭸⥺ᅼ", num);
		IL_012E:
		return ClipboardData.b("᭶\u0b78噺ॼᵾ검\uf582", num);
		IL_0151:
		return ClipboardData.b("Ͷ᭸⥺ᅼ⥾", num);
		IL_017A:
		goto IL_01D1;
		IL_0195:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_007A;
		default:
			if (false)
			{
			}
			return ClipboardData.b("᭶\u0b78噺ॼᵾ", num);
		}
		IL_01B3:
		return ClipboardData.b("᭶\u0b78⽺ὼ", num);
		IL_01C2:
		return ClipboardData.b("᭶\u0b78⽺ὼ⥾", num);
		IL_01D1:
		return "";
	}

	// Token: 0x060034D3 RID: 13523 RVA: 0x003095DC File Offset: 0x003085DC
	internal static StylePaneSortMethod ᜀ(int A_0)
	{
		for (;;)
		{
			IL_0014:
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0056;
				case 1:
					switch (A_0)
					{
					case 0:
						return StylePaneSortMethod.Name;
					case 1:
						goto IL_0044;
					case 2:
						return StylePaneSortMethod.Font;
					case 3:
						return StylePaneSortMethod.BasedOn;
					case 4:
						return StylePaneSortMethod.StyleType;
					default:
						num = 2;
						continue;
					}
					break;
				case 2:
					num = 0;
					continue;
				}
				goto IL_0014;
			}
			IL_0056:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			}
			goto Block_2;
		}
		return StylePaneSortMethod.BasedOn;
		IL_0044:
		if (true)
		{
		}
		return StylePaneSortMethod.Default;
		Block_2:
		if (false)
		{
		}
		return StylePaneSortMethod.Default;
	}

	// Token: 0x060034D4 RID: 13524 RVA: 0x00309670 File Offset: 0x00308670
	internal static int ᜀ(StylePaneSortMethod A_0)
	{
		for (;;)
		{
			IL_0014:
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0058:
				num = 1;
				break;
			default:
				if (false)
				{
				}
				num = 2;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0080;
				case 1:
					if (true)
					{
					}
					num = 0;
					continue;
				case 2:
					goto IL_003A;
				}
				goto IL_0014;
			}
			IL_003A:
			switch (A_0)
			{
			case StylePaneSortMethod.Name:
				return 0;
			case StylePaneSortMethod.Priority:
			case StylePaneSortMethod.Default:
				return 1;
			case StylePaneSortMethod.Font:
				return 2;
			case StylePaneSortMethod.BasedOn:
				return 3;
			case StylePaneSortMethod.StyleType:
				return 4;
			}
			goto IL_0058;
		}
		return 3;
		IL_0080:
		return 1;
	}

	// Token: 0x060034D5 RID: 13525 RVA: 0x00309704 File Offset: 0x00308704
	static sprḕ()
	{
		int num = 0;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		sprḕ.ᜀ = new Hashtable();
		sprḕ.ᜁ = new Hashtable();
		sprḕ.ᜂ = new Hashtable();
		sprḕ.ᜃ = new Hashtable();
		sprḕ.ᜄ = new Hashtable();
		sprḕ.ᜅ = new Hashtable();
		sprḕ.ᜆ = new Hashtable();
		sprḕ.ᜇ = new Hashtable();
		sprḕ.ᜈ = new Hashtable();
		sprḕ.ᜉ = new Hashtable();
		sprḕ.ᜊ = new Hashtable();
		sprḕ.ᜋ = new Hashtable();
		sprḕ.ᜌ = new Hashtable();
		sprḕ.ᜍ = new Hashtable();
		sprḕ.ᜎ = new Hashtable();
		sprḕ.ᜏ = new Hashtable();
		sprḕ.ᜐ = new Hashtable();
		sprḕ.ᜑ = new Hashtable();
		sprḕ.\u1712 = new Hashtable();
		sprḕ.\u1713 = new Hashtable();
		spr\u19FA.ᜁ(new object[]
		{
			ClipboardData.b("ɥ൧౩൫\u1b6dᱯٱ", num),
			FontPitch.Default,
			ClipboardData.b("eŧቩ५੭", num),
			FontPitch.Fixed,
			ClipboardData.b("ၥ१ᡩի\u0f6dቯṱᅳ", num),
			FontPitch.Variable
		}, sprḕ.ᜀ, sprḕ.ᜁ);
		spr\u19FA.ᜁ(new object[]
		{
			ClipboardData.b("\u0b65१ᡩ୫ݭṯ", num),
			RelativeHeight.Margin,
			ClipboardData.b("ᙥ१൩५", num),
			RelativeHeight.Page,
			ClipboardData.b("॥ᵧṩ५ᱭ嵯άᕳѵί፹ቻ卽\ue17f\uf081\ue183\ue785", num),
			RelativeHeight.OutsideMargin,
			ClipboardData.b("ཥ٧ѩ५ᱭ嵯άᕳѵί፹ቻ卽\ue17f\uf081\ue183\ue785", num),
			RelativeHeight.InsideMargin,
			ClipboardData.b("ብݧ\u1a69䅫\u036dᅯq፳ήᙷ坹ᵻ౽\ue57f\ue381", num),
			RelativeHeight.TopMargin,
			ClipboardData.b("ѥݧṩᡫŭᵯ影ᥳ\u1775\u0a77ᵹᕻၽ굿\ue381\uf683\ue385\ue987", num),
			RelativeHeight.BottomMargin
		}, sprḕ.ᜂ, sprḕ.ᜃ);
		spr\u19FA.ᜁ(new object[]
		{
			ClipboardData.b("\u0b65१ᡩ୫ݭṯ", num),
			RelativeWidth.Margin,
			ClipboardData.b("ᙥ१൩५", num),
			RelativeWidth.Page,
			ClipboardData.b("॥ᵧṩ५ᱭ嵯άᕳѵί፹ቻ卽\ue17f\uf081\ue183\ue785", num),
			RelativeWidth.OutsideMargin,
			ClipboardData.b("ཥ٧ѩ५ᱭ嵯άᕳѵί፹ቻ卽\ue17f\uf081\ue183\ue785", num),
			RelativeWidth.InsideMargin,
			ClipboardData.b("\u0a65൧౩ᡫ䍭ᵯ፱ٳᅵᅷᑹ养ώ\uf27f\ue781\ue583", num),
			RelativeWidth.LeftMargin,
			ClipboardData.b("ᑥŧ൩ѫ\u1a6d嵯άᕳѵί፹ቻ卽\ue17f\uf081\ue183\ue785", num),
			RelativeWidth.RightMargin
		}, sprḕ.ᜄ, sprḕ.ᜅ);
		spr\u19FA.ᜁ(new object[]
		{
			ClipboardData.b("\u0b65१ᡩ୫ݭṯ", num),
			RelativeVerticalPosition.Margin,
			ClipboardData.b("ᙥ१൩५", num),
			RelativeVerticalPosition.Page,
			ClipboardData.b("ብ൧ቩᡫ", num),
			RelativeVerticalPosition.Paragraph,
			ClipboardData.b("\u0a65ŧѩ५", num),
			RelativeVerticalPosition.Line,
			ClipboardData.b("॥ᵧṩ५ᱭ嵯άᕳѵί፹ቻ卽\ue17f\uf081\ue183\ue785", num),
			RelativeVerticalPosition.OutsideMargin,
			ClipboardData.b("ཥ٧ѩ५ᱭ嵯άᕳѵί፹ቻ卽\ue17f\uf081\ue183\ue785", num),
			RelativeVerticalPosition.InsideMargin,
			ClipboardData.b("ብݧ\u1a69䅫\u036dᅯq፳ήᙷ坹ᵻ౽\ue57f\ue381", num),
			RelativeVerticalPosition.TopMargin,
			ClipboardData.b("ѥݧṩᡫŭᵯ影ᥳ\u1775\u0a77ᵹᕻၽ굿\ue381\uf683\ue385\ue987", num),
			RelativeVerticalPosition.BottomMargin
		}, sprḕ.ᜆ, sprḕ.ᜇ);
		spr\u19FA.ᜁ(new object[]
		{
			ClipboardData.b("\u0b65१ᡩ୫ݭṯ", num),
			RelativeHorizontalPosition.Margin,
			ClipboardData.b("ᙥ१൩५", num),
			RelativeHorizontalPosition.Page,
			ClipboardData.b("ብ൧ቩᡫ", num),
			RelativeHorizontalPosition.Column,
			ClipboardData.b("եg୩ṫ", num),
			RelativeHorizontalPosition.Character,
			ClipboardData.b("॥ᵧṩ५ᱭ嵯άᕳѵί፹ቻ卽\ue17f\uf081\ue183\ue785", num),
			RelativeHorizontalPosition.OutsideMargin,
			ClipboardData.b("ཥ٧ѩ५ᱭ嵯άᕳѵί፹ቻ卽\ue17f\uf081\ue183\ue785", num),
			RelativeHorizontalPosition.InsideMargin,
			ClipboardData.b("\u0a65൧౩ᡫ䍭ᵯ፱ٳᅵᅷᑹ养ώ\uf27f\ue781\ue583", num),
			RelativeHorizontalPosition.LeftMargin,
			ClipboardData.b("ᑥŧ൩ѫ\u1a6d嵯άᕳѵί፹ቻ卽\ue17f\uf081\ue183\ue785", num),
			RelativeHorizontalPosition.RightMargin
		}, sprḕ.ᜈ, sprḕ.ᜉ);
		spr\u19FA.ᜁ(new object[]
		{
			ClipboardData.b("ݥ੧ᥩ\u036bɭկٱᅳ", num),
			HorizontalPosition.None,
			ClipboardData.b("\u0a65൧౩ᡫ", num),
			HorizontalPosition.Left,
			ClipboardData.b("ե൧ѩᡫ୭ɯ", num),
			HorizontalPosition.Center,
			ClipboardData.b("ᑥŧ൩ѫ\u1a6d", num),
			HorizontalPosition.Right,
			ClipboardData.b("ཥ٧ᥩի੭ᕯ", num),
			HorizontalPosition.Inside,
			ClipboardData.b("॥ᵧṩὫݭᑯ\u1771", num),
			HorizontalPosition.Outside
		}, sprḕ.ᜊ, sprḕ.ᜋ);
		spr\u19FA.ᜁ(new object[]
		{
			ClipboardData.b("ݥ੧ᥩ\u036bɭկٱᅳ", num),
			VerticalPosition.None,
			ClipboardData.b("ብݧ\u1a69", num),
			VerticalPosition.Top,
			ClipboardData.b("ե൧ѩᡫ୭ɯ", num),
			VerticalPosition.Center,
			ClipboardData.b("ѥݧṩᡫŭᵯ", num),
			VerticalPosition.Bottom,
			ClipboardData.b("ཥ٧ᥩի੭ᕯ", num),
			VerticalPosition.Inside,
			ClipboardData.b("॥ᵧṩὫݭᑯ\u1771", num),
			VerticalPosition.Outside
		}, sprḕ.ᜌ, sprḕ.ᜍ);
		spr\u19FA.ᜁ(new object[]
		{
			ClipboardData.b("⑥ݧթݫ乭⑯\u1b71s\u1a75ᵷ", num),
			StyleIdentifier.BookTitle,
			ClipboardData.b("ݥ٧ѩ\u036b\u1a6dᅯٱᵳ\u1975ᙷ婹\u0e7b᭽\ue67f\ue781\uf683\ue385\ue687\ue989\ue98b", num),
			StyleIdentifier.CommentReference,
			ClipboardData.b("≥൧౩൫\u1b6dᱯٱ味♵\u1977ࡹᵻ\u197d\uf27f\ue381\uf483\uee85ꢇ첉\ue38b\ue08d\ue48f", num),
			StyleIdentifier.DefaultParagraphFont,
			ClipboardData.b("⍥է\u1a69ѫ\u0f6d\u036f\u1b71ݳ", num),
			StyleIdentifier.Emphasis,
			ClipboardData.b("\u0365٧\u0e69ɫŭѯ\u1771味ѵᵷᱹ\u197b౽\ue57f\uec81\ue783\ue385", num),
			StyleIdentifier.EndnoteReference,
			ClipboardData.b("\u2065ݧ٩kŭݯ\u1771\u1073㹵ŷ\u0a79\u197b౽\uec7f\ueb81\uea83\ued85", num),
			StyleIdentifier.FollowedHyperlink,
			ClipboardData.b("eݧթᡫmὯٱᅳ噵\u0a77ό\u1a7b᭽\uf27f\ue781\uea83\ue585\ued87", num),
			StyleIdentifier.FootnoteReference,
			ClipboardData.b("\u2e65㱧❩\u206b乭ㅯᅱٳ\u1975ᙷ\u0379ᅻ", num),
			StyleIdentifier.HtmlAcronym,
			ClipboardData.b("\u2e65㱧❩\u206b乭㍯\u1b71s፵", num),
			StyleIdentifier.HtmlCite,
			ClipboardData.b("\u2e65㱧❩\u206b乭㍯ᵱ\u1073፵", num),
			StyleIdentifier.HtmlCode,
			ClipboardData.b("\u2e65㱧❩\u206b乭㑯\u1771ታήᙷ፹ࡻ\u177d\uef7f\uec81", num),
			StyleIdentifier.HtmlDefinition,
			ClipboardData.b("\u2e65㱧❩\u206b乭㭯\u1771൳ᑵ\u1777᭹\u0e7b\u1a7d", num),
			StyleIdentifier.HtmlKeyboard,
			ClipboardData.b("\u2e65㱧❩\u206b乭⍯፱ᥳٵᑷό", num),
			StyleIdentifier.HtmlSample,
			ClipboardData.b("\u2e65㱧❩\u206b乭⑯ୱѳ፵\u0f77ࡹᕻ\u0a7d\ue57f\uf081", num),
			StyleIdentifier.HtmlTypewriter,
			ClipboardData.b("\u2e65㱧❩\u206b乭♯፱ٳή\u1977\u1879ၻ᭽", num),
			StyleIdentifier.HtmlVariable,
			ClipboardData.b("\u2e65ᅧ\u1a69५ᱭᱯ\u1b71\u1a73ᵵ", num),
			StyleIdentifier.Hyperlink,
			ClipboardData.b("⽥٧ṩ५m\u036f\u1771味㍵ᕷ\u0a79ᑻώ\uf37f\ueb81\uf783", num),
			StyleIdentifier.IntenseEmphasis,
			ClipboardData.b("⽥٧ṩ५m\u036f\u1771味⑵ᵷᱹ\u197b౽\ue57f\uec81\ue783\ue385", num),
			StyleIdentifier.IntenseReference,
			ClipboardData.b("\u0a65ŧѩ५乭ṯݱᥳᑵᵷࡹ", num),
			StyleIdentifier.LineNumber,
			ClipboardData.b("ᙥ१൩५乭ṯݱᥳᑵᵷࡹ", num),
			StyleIdentifier.PageNumber,
			ClipboardData.b("㙥ѧ୩ཫ୭ᡯᵱᡳትᵷࡹ屻⩽\ue57f嬨\uf083", num),
			StyleIdentifier.PlaceholderText,
			ClipboardData.b("㕥ᱧᡩ\u036bmᝯ", num),
			StyleIdentifier.Strong,
			ClipboardData.b("㕥ᵧࡩᡫɭᕯ剱ㅳ᭵ࡷቹᵻൽ\ue97f\uf181", num),
			StyleIdentifier.SubtleEmphasis,
			ClipboardData.b("㕥ᵧࡩᡫɭᕯ剱♳፵ṷό\u0e7b᭽\uee7f\ue181\ue183", num),
			StyleIdentifier.SubtleReference,
			ClipboardData.b("⑥१٩kŭὯᱱ味≵ᵷɹࡻ", num),
			StyleIdentifier.BalloonText,
			ClipboardData.b("⑥ݧ\u0e69ᕫ乭⑯\u1771\u0c73ɵ", num),
			StyleIdentifier.BodyText,
			ClipboardData.b("⑥ݧ\u0e69ᕫ乭⑯\u1771\u0c73ɵ塷䡹", num),
			StyleIdentifier.BodyText2,
			ClipboardData.b("⑥ݧ\u0e69ᕫ乭⑯\u1771\u0c73ɵ塷䥹", num),
			StyleIdentifier.BodyText3,
			ClipboardData.b("⑥ݧ\u0e69ᕫ乭⑯\u1771\u0c73ɵ塷㱹ᕻ౽\uf37f\uf681ꒃ쾅\ue687\uee89\ue98b\ue08d\ue48f", num),
			StyleIdentifier.BodyText1I,
			ClipboardData.b("⑥ݧ\u0e69ᕫ乭⑯\u1771\u0c73ɵ塷㱹ᕻ౽\uf37f\uf681ꒃ쾅\ue687\uee89\ue98b\ue08d\ue48f늑ꚓ", num),
			StyleIdentifier.BodyText1I2,
			ClipboardData.b("⑥ݧ\u0e69ᕫ乭⑯\u1771\u0c73ɵ塷㍹ቻ\u1a7d\ue57f\uec81\uf083", num),
			StyleIdentifier.BodyTextInd,
			ClipboardData.b("⑥ݧ\u0e69ᕫ乭⑯\u1771\u0c73ɵ塷㍹ቻ\u1a7d\ue57f\uec81\uf083ꚅ몇", num),
			StyleIdentifier.BodyTextInd2,
			ClipboardData.b("⑥ݧ\u0e69ᕫ乭⑯\u1771\u0c73ɵ塷㍹ቻ\u1a7d\ue57f\uec81\uf083ꚅ뮇", num),
			StyleIdentifier.BodyTextInd3,
			ClipboardData.b("╥ѧթὫݭṯᕱ", num),
			StyleIdentifier.Closing,
			ClipboardData.b("ݥ٧ѩ\u036b\u1a6dᅯٱᵳ\u1975ᙷ婹\u0f7b\u0b7d\ue27f\ue881\ue183\ue585ﲇ", num),
			StyleIdentifier.CommentSubject,
			ClipboardData.b("ݥ٧ѩ\u036b\u1a6dᅯٱᵳ\u1975ᙷ婹ࡻ᭽\uf87f\uf681", num),
			StyleIdentifier.CommentText,
			ClipboardData.b("≥१ṩ५", num),
			StyleIdentifier.Date,
			ClipboardData.b("≥ݧ३ᥫ\u036dᕯᱱs噵㕷᭹౻", num),
			StyleIdentifier.DocumentMap,
			ClipboardData.b("⍥䕧ݩ൫ݭᱯ剱❳ήίᑹᵻ\u0a7d\uf57f\uf081\ue183", num),
			StyleIdentifier.EmailSignature,
			ClipboardData.b("\u0365٧\u0e69ɫŭѯ\u1771味ɵᵷɹࡻ", num),
			StyleIdentifier.EndnoteText,
			ClipboardData.b("eݧթᡫ୭ɯ", num),
			StyleIdentifier.Footer,
			ClipboardData.b("eݧթᡫmὯٱᅳ噵౷όѻ\u0a7d", num),
			StyleIdentifier.FootnoteText,
			ClipboardData.b("\u0e65൧୩\u086b୭ɯ", num),
			StyleIdentifier.Header,
			ClipboardData.b("\u0e65൧୩\u086bݭṯᕱ味䝵", num),
			StyleIdentifier.Heading1,
			ClipboardData.b("\u0e65൧୩\u086bݭṯᕱ味䑵", num),
			StyleIdentifier.Heading2,
			ClipboardData.b("\u0e65൧୩\u086bݭṯᕱ味䕵", num),
			StyleIdentifier.Heading3,
			ClipboardData.b("\u0e65൧୩\u086bݭṯᕱ味䉵", num),
			StyleIdentifier.Heading4,
			ClipboardData.b("\u0e65൧୩\u086bݭṯᕱ味䍵", num),
			StyleIdentifier.Heading5,
			ClipboardData.b("\u0e65൧୩\u086bݭṯᕱ味䁵", num),
			StyleIdentifier.Heading6,
			ClipboardData.b("\u0e65൧୩\u086bݭṯᕱ味䅵", num),
			StyleIdentifier.Heading7,
			ClipboardData.b("\u0e65൧୩\u086bݭṯᕱ味乵", num),
			StyleIdentifier.Heading8,
			ClipboardData.b("\u0e65൧୩\u086bݭṯᕱ味併", num),
			StyleIdentifier.Heading9,
			ClipboardData.b("\u2e65㱧❩\u206b乭ㅯᙱ\u1073ѵᵷॹ\u0f7b", num),
			StyleIdentifier.HtmlAddress,
			ClipboardData.b("\u2e65㱧❩\u206b乭㉯ᵱsɵ\u1777\u1779屻ᅽ\ue67fꊁ슃\ue985慎\ue789", num),
			StyleIdentifier.HtmlBottomOfForm,
			ClipboardData.b("\u2e65㱧❩\u206b乭\u206fqᅳၵ\u1777ࡹᅻώ\uf47f\uf681\ue183\ue285", num),
			StyleIdentifier.HtmlPreformatted,
			ClipboardData.b("\u2e65㱧❩\u206b乭⑯ᵱѳ噵\u1777ᱹ屻㡽\uef7f\uf081\ue983", num),
			StyleIdentifier.HtmlTopOfForm,
			ClipboardData.b("⽥٧ṩ५m\u036f\u1771味❵൷ᕹࡻ᭽", num),
			StyleIdentifier.IntenseQuote,
			ClipboardData.b("\u0b65१३ṫŭ", num),
			StyleIdentifier.Macro,
			ClipboardData.b("⭥൧ᥩὫ\u0f6dᝯ\u1771味㹵ᵷ᭹\u187b᭽\uf27f", num),
			StyleIdentifier.MessageHeader,
			ClipboardData.b("ࡥݧṩ५乭ᡯ\u1771ᕳትᅷᑹ᭻", num),
			StyleIdentifier.NoteHeading,
			ClipboardData.b("㙥ѧ୩իm偯♱ᅳ\u0e75౷", num),
			StyleIdentifier.PlainText,
			ClipboardData.b("㝥ᵧթᡫ୭", num),
			StyleIdentifier.Quote,
			ClipboardData.b("㕥१٩ᥫ\u1a6dᅯٱᵳ\u1975ᙷ", num),
			StyleIdentifier.Salutation,
			ClipboardData.b("㕥ŧ൩ɫ\u0f6dѯݱٳ፵", num),
			StyleIdentifier.Signature,
			ClipboardData.b("㕥ᵧࡩᡫݭѯṱᅳ", num),
			StyleIdentifier.Subtitle,
			ClipboardData.b("㉥ŧṩk୭", num),
			StyleIdentifier.Title,
			ClipboardData.b("⑥ŧࡩkݭὯᕱٳ\u1775ࡷቹջ", num),
			StyleIdentifier.Bibliography,
			ClipboardData.b("⑥ѧթཫխ偯♱ᅳ\u0e75౷", num),
			StyleIdentifier.BlockText,
			ClipboardData.b("ե१\u1a69ᡫݭὯᱱ", num),
			StyleIdentifier.Caption,
			ClipboardData.b("\u0365٧ᱩ५ɭὯɱᅳ噵\u1977ṹ\u187b౽\ue57f\uf181\uf783", num),
			StyleIdentifier.EnvelopeAddress,
			ClipboardData.b("\u0365٧ᱩ५ɭὯɱᅳ噵\u0a77όࡻ\u0b7d\uf27f\uec81", num),
			StyleIdentifier.EnvelopeReturn,
			ClipboardData.b("ཥ٧\u0e69५᙭偯䍱", num),
			StyleIdentifier.Index1,
			ClipboardData.b("ཥ٧\u0e69५᙭偯䁱", num),
			StyleIdentifier.Index2,
			ClipboardData.b("ཥ٧\u0e69५᙭偯䅱", num),
			StyleIdentifier.Index3,
			ClipboardData.b("ཥ٧\u0e69५᙭偯䙱", num),
			StyleIdentifier.Index4,
			ClipboardData.b("ཥ٧\u0e69५᙭偯䝱", num),
			StyleIdentifier.Index5,
			ClipboardData.b("ཥ٧\u0e69५᙭偯䑱", num),
			StyleIdentifier.Index6,
			ClipboardData.b("ཥ٧\u0e69५᙭偯䕱", num),
			StyleIdentifier.Index7,
			ClipboardData.b("ཥ٧\u0e69५᙭偯䩱", num),
			StyleIdentifier.Index8,
			ClipboardData.b("ཥ٧\u0e69५᙭偯䭱", num),
			StyleIdentifier.Index9,
			ClipboardData.b("ཥ٧\u0e69५᙭偯\u1a71ᅳ\u1775ᱷ፹ቻ\u197d", num),
			StyleIdentifier.IndexHeading,
			ClipboardData.b("⩥ŧᥩᡫ", num),
			StyleIdentifier.List,
			ClipboardData.b("⩥ŧᥩᡫ乭䉯", num),
			StyleIdentifier.List2,
			ClipboardData.b("⩥ŧᥩᡫ乭䍯", num),
			StyleIdentifier.List3,
			ClipboardData.b("⩥ŧᥩᡫ乭䑯", num),
			StyleIdentifier.List4,
			ClipboardData.b("⩥ŧᥩᡫ乭䕯", num),
			StyleIdentifier.List5,
			ClipboardData.b("⩥ŧᥩᡫ乭㉯ݱᡳ\u1a75ᵷ\u0e79", num),
			StyleIdentifier.ListBullet,
			ClipboardData.b("⩥ŧᥩᡫ乭㉯ݱᡳ\u1a75ᵷ\u0e79屻䱽", num),
			StyleIdentifier.ListBullet2,
			ClipboardData.b("⩥ŧᥩᡫ乭㉯ݱᡳ\u1a75ᵷ\u0e79屻䵽", num),
			StyleIdentifier.ListBullet3,
			ClipboardData.b("⩥ŧᥩᡫ乭㉯ݱᡳ\u1a75ᵷ\u0e79屻䩽", num),
			StyleIdentifier.ListBullet4,
			ClipboardData.b("⩥ŧᥩᡫ乭㉯ݱᡳ\u1a75ᵷ\u0e79屻䭽", num),
			StyleIdentifier.ListBullet5,
			ClipboardData.b("⩥ŧᥩᡫ乭㍯ᵱ\u1a73ɵᅷᑹॻ᭽", num),
			StyleIdentifier.ListContinue,
			ClipboardData.b("⩥ŧᥩᡫ乭㍯ᵱ\u1a73ɵᅷᑹॻ᭽ꁿ낁", num),
			StyleIdentifier.ListContinue2,
			ClipboardData.b("⩥ŧᥩᡫ乭㍯ᵱ\u1a73ɵᅷᑹॻ᭽ꁿ놁", num),
			StyleIdentifier.ListContinue3,
			ClipboardData.b("⩥ŧᥩᡫ乭㍯ᵱ\u1a73ɵᅷᑹॻ᭽ꁿ뚁", num),
			StyleIdentifier.ListContinue4,
			ClipboardData.b("⩥ŧᥩᡫ乭㍯ᵱ\u1a73ɵᅷᑹॻ᭽ꁿ랁", num),
			StyleIdentifier.ListContinue5,
			ClipboardData.b("⩥ŧᥩᡫ乭㹯ݱᥳᑵᵷࡹ", num),
			StyleIdentifier.ListNumber,
			ClipboardData.b("⩥ŧᥩᡫ乭㹯ݱᥳᑵᵷࡹ屻䱽", num),
			StyleIdentifier.ListNumber2,
			ClipboardData.b("⩥ŧᥩᡫ乭㹯ݱᥳᑵᵷࡹ屻䵽", num),
			StyleIdentifier.ListNumber3,
			ClipboardData.b("⩥ŧᥩᡫ乭㹯ݱᥳᑵᵷࡹ屻䩽", num),
			StyleIdentifier.ListNumber4,
			ClipboardData.b("⩥ŧᥩᡫ乭㹯ݱᥳᑵᵷࡹ屻䭽", num),
			StyleIdentifier.ListNumber5,
			ClipboardData.b("⩥ŧᥩᡫ乭\u206f፱ٳ\u1775ίࡹᵻ\u0e7d\ue87f", num),
			StyleIdentifier.ListParagraph,
			ClipboardData.b("⡥ݧ䩩㽫ṭᅯᅱᵳᡵί", num),
			StyleIdentifier.NoSpacing,
			ClipboardData.b("⡥ݧᡩū\u0f6dᱯ", num),
			StyleIdentifier.Normal,
			ClipboardData.b("⡥ݧᡩū\u0f6dᱯ剱屳ⅵᵷ\u1879啻", num),
			StyleIdentifier.NormalWeb,
			ClipboardData.b("⡥ݧᡩū\u0f6dᱯ剱㵳ᡵᱷόቻ\u0a7d", num),
			StyleIdentifier.NormalIndent,
			ClipboardData.b("㑥൧ᱩիᵭ\u196fᵱ\u1a73", num),
			StyleIdentifier.Revision,
			ClipboardData.b("ብ१ࡩk୭偯ᵱታ噵\u1977\u0f79ࡻᙽ\uef7f\uf081\ued83\uf285\ue187\uef89ﾋ", num),
			StyleIdentifier.TableOfAuthorities,
			ClipboardData.b("ብ१ࡩk୭偯ᵱታ噵ṷ፹᭻\u0b7d\uf27f\ue781\uf783", num),
			StyleIdentifier.TableOfFigures,
			ClipboardData.b("ብݧ୩䱫٭ᕯ፱\u1073ήᙷᵹ", num),
			StyleIdentifier.ToaHeading,
			ClipboardData.b("ብݧ३䱫彭", num),
			StyleIdentifier.Toc1,
			ClipboardData.b("ብݧ३䱫屭", num),
			StyleIdentifier.Toc2,
			ClipboardData.b("ብݧ३䱫嵭", num),
			StyleIdentifier.Toc3,
			ClipboardData.b("ብݧ३䱫婭", num),
			StyleIdentifier.Toc4,
			ClipboardData.b("ብݧ३䱫孭", num),
			StyleIdentifier.Toc5,
			ClipboardData.b("ብݧ३䱫塭", num),
			StyleIdentifier.Toc6,
			ClipboardData.b("ብݧ३䱫奭", num),
			StyleIdentifier.Toc7,
			ClipboardData.b("ብݧ३䱫噭", num),
			StyleIdentifier.Toc8,
			ClipboardData.b("ብݧ३䱫坭", num),
			StyleIdentifier.Toc9,
			ClipboardData.b("㉥❧⥩䱫♭ᕯ፱\u1073ήᙷᵹ", num),
			StyleIdentifier.TocHeading,
			ClipboardData.b("⥥ᵧṩkݭṯ\u1771味㩵ᅷॹࡻ幽녿", num),
			StyleIdentifier.OutlineList1,
			ClipboardData.b("⥥ᵧṩkݭṯ\u1771味㩵ᅷॹࡻ幽뉿", num),
			StyleIdentifier.OutlineList2,
			ClipboardData.b("⥥ᵧṩkݭṯ\u1771味㩵ᅷॹࡻ幽덿", num),
			StyleIdentifier.OutlineList3,
			ClipboardData.b("⡥ݧ䩩\u206bݭ\u036fٱ", num),
			StyleIdentifier.NoList,
			ClipboardData.b("╥ݧ٩\u036bᱭᙯݱᡳ噵㽷ࡹᕻ\u1a7d", num),
			StyleIdentifier.ColorfulGrid,
			ClipboardData.b("╥ݧ٩\u036bᱭᙯݱᡳ噵㽷ࡹᕻ\u1a7dꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꆏ", num),
			StyleIdentifier.ColorfulGridAccent1,
			ClipboardData.b("╥ݧ٩\u036bᱭᙯݱᡳ噵㽷ࡹᕻ\u1a7dꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꊏ", num),
			StyleIdentifier.ColorfulGridAccent2,
			ClipboardData.b("╥ݧ٩\u036bᱭᙯݱᡳ噵㽷ࡹᕻ\u1a7dꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꎏ", num),
			StyleIdentifier.ColorfulGridAccent3,
			ClipboardData.b("╥ݧ٩\u036bᱭᙯݱᡳ噵㽷ࡹᕻ\u1a7dꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍\ua48f", num),
			StyleIdentifier.ColorfulGridAccent4,
			ClipboardData.b("╥ݧ٩\u036bᱭᙯݱᡳ噵㽷ࡹᕻ\u1a7dꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꖏ", num),
			StyleIdentifier.ColorfulGridAccent5,
			ClipboardData.b("╥ݧ٩\u036bᱭᙯݱᡳ噵㽷ࡹᕻ\u1a7dꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꚏ", num),
			StyleIdentifier.ColorfulGridAccent6,
			ClipboardData.b("╥ݧ٩\u036bᱭᙯݱᡳ噵㑷፹\u0f7b\u0a7d", num),
			StyleIdentifier.ColorfulList,
			ClipboardData.b("╥ݧ٩\u036bᱭᙯݱᡳ噵㑷፹\u0f7b\u0a7dꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꆏ", num),
			StyleIdentifier.ColorfulListAccent1,
			ClipboardData.b("╥ݧ٩\u036bᱭᙯݱᡳ噵㑷፹\u0f7b\u0a7dꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꊏ", num),
			StyleIdentifier.ColorfulListAccent2,
			ClipboardData.b("╥ݧ٩\u036bᱭᙯݱᡳ噵㑷፹\u0f7b\u0a7dꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꎏ", num),
			StyleIdentifier.ColorfulListAccent3,
			ClipboardData.b("╥ݧ٩\u036bᱭᙯݱᡳ噵㑷፹\u0f7b\u0a7dꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍\ua48f", num),
			StyleIdentifier.ColorfulListAccent4,
			ClipboardData.b("╥ݧ٩\u036bᱭᙯݱᡳ噵㑷፹\u0f7b\u0a7dꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꖏ", num),
			StyleIdentifier.ColorfulListAccent5,
			ClipboardData.b("╥ݧ٩\u036bᱭᙯݱᡳ噵㑷፹\u0f7b\u0a7dꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꚏ", num),
			StyleIdentifier.ColorfulListAccent6,
			ClipboardData.b("╥ݧ٩\u036bᱭᙯݱᡳ噵⭷ቹᵻ\u1a7d\ue97f\uec81\ue383", num),
			StyleIdentifier.ColorfulShading,
			ClipboardData.b("╥ݧ٩\u036bᱭᙯݱᡳ噵⭷ቹᵻ\u1a7d\ue97f\uec81\ue383ꚅ즇\ue989\uef8b\ueb8dﺏ\ue691뒓ꞕ", num),
			StyleIdentifier.ColorfulShadingAccent1,
			ClipboardData.b("╥ݧ٩\u036bᱭᙯݱᡳ噵⭷ቹᵻ\u1a7d\ue97f\uec81\ue383ꚅ즇\ue989\uef8b\ueb8dﺏ\ue691뒓꒕", num),
			StyleIdentifier.ColorfulShadingAccent2,
			ClipboardData.b("╥ݧ٩\u036bᱭᙯݱᡳ噵⭷ቹᵻ\u1a7d\ue97f\uec81\ue383ꚅ즇\ue989\uef8b\ueb8dﺏ\ue691뒓ꖕ", num),
			StyleIdentifier.ColorfulShadingAccent3,
			ClipboardData.b("╥ݧ٩\u036bᱭᙯݱᡳ噵⭷ቹᵻ\u1a7d\ue97f\uec81\ue383ꚅ즇\ue989\uef8b\ueb8dﺏ\ue691뒓ꊕ", num),
			StyleIdentifier.ColorfulShadingAccent4,
			ClipboardData.b("╥ݧ٩\u036bᱭᙯݱᡳ噵⭷ቹᵻ\u1a7d\ue97f\uec81\ue383ꚅ즇\ue989\uef8b\ueb8dﺏ\ue691뒓ꎕ", num),
			StyleIdentifier.ColorfulShadingAccent5,
			ClipboardData.b("╥ݧ٩\u036bᱭᙯݱᡳ噵⭷ቹᵻ\u1a7d\ue97f\uec81\ue383ꚅ즇\ue989\uef8b\ueb8dﺏ\ue691뒓ꂕ", num),
			StyleIdentifier.ColorfulShadingAccent6,
			ClipboardData.b("≥१ᡩݫ乭㱯\u1b71ݳɵ", num),
			StyleIdentifier.DarkList,
			ClipboardData.b("≥१ᡩݫ乭㱯\u1b71ݳɵ塷㭹ύᵽ\ue57f\uec81\uf083ꚅ릇", num),
			StyleIdentifier.DarkListAccent1,
			ClipboardData.b("≥१ᡩݫ乭㱯\u1b71ݳɵ塷㭹ύᵽ\ue57f\uec81\uf083ꚅ몇", num),
			StyleIdentifier.DarkListAccent2,
			ClipboardData.b("≥१ᡩݫ乭㱯\u1b71ݳɵ塷㭹ύᵽ\ue57f\uec81\uf083ꚅ뮇", num),
			StyleIdentifier.DarkListAccent3,
			ClipboardData.b("≥१ᡩݫ乭㱯\u1b71ݳɵ塷㭹ύᵽ\ue57f\uec81\uf083ꚅ벇", num),
			StyleIdentifier.DarkListAccent4,
			ClipboardData.b("≥१ᡩݫ乭㱯\u1b71ݳɵ塷㭹ύᵽ\ue57f\uec81\uf083ꚅ붇", num),
			StyleIdentifier.DarkListAccent5,
			ClipboardData.b("≥१ᡩݫ乭㱯\u1b71ݳɵ塷㭹ύᵽ\ue57f\uec81\uf083ꚅ뺇", num),
			StyleIdentifier.DarkListAccent6,
			ClipboardData.b("⩥ŧ൩ѫ\u1a6d偯㕱ٳήᱷ", num),
			StyleIdentifier.LightGrid,
			ClipboardData.b("⩥ŧ൩ѫ\u1a6d偯㕱ٳήᱷ婹㵻ᵽ\ue37f\ue781\uea83\uf285ꢇ뮉", num),
			StyleIdentifier.LightGridAccent1,
			ClipboardData.b("⩥ŧ൩ѫ\u1a6d偯㕱ٳήᱷ婹㵻ᵽ\ue37f\ue781\uea83\uf285ꢇ뢉", num),
			StyleIdentifier.LightGridAccent2,
			ClipboardData.b("⩥ŧ൩ѫ\u1a6d偯㕱ٳήᱷ婹㵻ᵽ\ue37f\ue781\uea83\uf285ꢇ릉", num),
			StyleIdentifier.LightGridAccent3,
			ClipboardData.b("⩥ŧ൩ѫ\u1a6d偯㕱ٳήᱷ婹㵻ᵽ\ue37f\ue781\uea83\uf285ꢇ뺉", num),
			StyleIdentifier.LightGridAccent4,
			ClipboardData.b("⩥ŧ൩ѫ\u1a6d偯㕱ٳήᱷ婹㵻ᵽ\ue37f\ue781\uea83\uf285ꢇ뾉", num),
			StyleIdentifier.LightGridAccent5,
			ClipboardData.b("⩥ŧ൩ѫ\u1a6d偯㕱ٳήᱷ婹㵻ᵽ\ue37f\ue781\uea83\uf285ꢇ벉", num),
			StyleIdentifier.LightGridAccent6,
			ClipboardData.b("⩥ŧ൩ѫ\u1a6d偯㹱ᵳյ౷", num),
			StyleIdentifier.LightList,
			ClipboardData.b("⩥ŧ൩ѫ\u1a6d偯㹱ᵳյ౷婹㵻ᵽ\ue37f\ue781\uea83\uf285ꢇ뮉", num),
			StyleIdentifier.LightListAccent1,
			ClipboardData.b("⩥ŧ൩ѫ\u1a6d偯㹱ᵳյ౷婹㵻ᵽ\ue37f\ue781\uea83\uf285ꢇ뢉", num),
			StyleIdentifier.LightListAccent2,
			ClipboardData.b("⩥ŧ൩ѫ\u1a6d偯㹱ᵳյ౷婹㵻ᵽ\ue37f\ue781\uea83\uf285ꢇ릉", num),
			StyleIdentifier.LightListAccent3,
			ClipboardData.b("⩥ŧ൩ѫ\u1a6d偯㹱ᵳյ౷婹㵻ᵽ\ue37f\ue781\uea83\uf285ꢇ뺉", num),
			StyleIdentifier.LightListAccent4,
			ClipboardData.b("⩥ŧ൩ѫ\u1a6d偯㹱ᵳյ౷婹㵻ᵽ\ue37f\ue781\uea83\uf285ꢇ뾉", num),
			StyleIdentifier.LightListAccent5,
			ClipboardData.b("⩥ŧ൩ѫ\u1a6d偯㹱ᵳյ౷婹㵻ᵽ\ue37f\ue781\uea83\uf285ꢇ벉", num),
			StyleIdentifier.LightListAccent6,
			ClipboardData.b("⩥ŧ൩ѫ\u1a6d偯ⅱᱳ\u1775ᱷ፹ቻ\u197d", num),
			StyleIdentifier.LightShading,
			ClipboardData.b("⩥ŧ൩ѫ\u1a6d偯ⅱᱳ\u1775ᱷ፹ቻ\u197dꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꆏ", num),
			StyleIdentifier.LightShadingAccent1,
			ClipboardData.b("⩥ŧ൩ѫ\u1a6d偯ⅱᱳ\u1775ᱷ፹ቻ\u197dꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꊏ", num),
			StyleIdentifier.LightShadingAccent2,
			ClipboardData.b("⩥ŧ൩ѫ\u1a6d偯ⅱᱳ\u1775ᱷ፹ቻ\u197dꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꎏ", num),
			StyleIdentifier.LightShadingAccent3,
			ClipboardData.b("⩥ŧ൩ѫ\u1a6d偯ⅱᱳ\u1775ᱷ፹ቻ\u197dꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍\ua48f", num),
			StyleIdentifier.LightShadingAccent4,
			ClipboardData.b("⩥ŧ൩ѫ\u1a6d偯ⅱᱳ\u1775ᱷ፹ቻ\u197dꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꖏ", num),
			StyleIdentifier.LightShadingAccent5,
			ClipboardData.b("⩥ŧ൩ѫ\u1a6d偯ⅱᱳ\u1775ᱷ፹ቻ\u197dꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꚏ", num),
			StyleIdentifier.LightShadingAccent6,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㍳ѵᅷṹ屻佽", num),
			StyleIdentifier.MediumGrid1,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㍳ѵᅷṹ屻佽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꆏ", num),
			StyleIdentifier.MediumGrid1Accent1,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㍳ѵᅷṹ屻佽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꊏ", num),
			StyleIdentifier.MediumGrid1Accent2,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㍳ѵᅷṹ屻佽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꎏ", num),
			StyleIdentifier.MediumGrid1Accent3,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㍳ѵᅷṹ屻佽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍\ua48f", num),
			StyleIdentifier.MediumGrid1Accent4,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㍳ѵᅷṹ屻佽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꖏ", num),
			StyleIdentifier.MediumGrid1Accent5,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㍳ѵᅷṹ屻佽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꚏ", num),
			StyleIdentifier.MediumGrid1Accent6,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㍳ѵᅷṹ屻䱽", num),
			StyleIdentifier.MediumGrid2,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㍳ѵᅷṹ屻䱽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꆏ", num),
			StyleIdentifier.MediumGrid2Accent1,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㍳ѵᅷṹ屻䱽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꊏ", num),
			StyleIdentifier.MediumGrid2Accent2,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㍳ѵᅷṹ屻䱽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꎏ", num),
			StyleIdentifier.MediumGrid2Accent3,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㍳ѵᅷṹ屻䱽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍\ua48f", num),
			StyleIdentifier.MediumGrid2Accent4,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㍳ѵᅷṹ屻䱽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꖏ", num),
			StyleIdentifier.MediumGrid2Accent5,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㍳ѵᅷṹ屻䱽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꚏ", num),
			StyleIdentifier.MediumGrid2Accent6,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㍳ѵᅷṹ屻䵽", num),
			StyleIdentifier.MediumGrid3,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㍳ѵᅷṹ屻䵽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꆏ", num),
			StyleIdentifier.MediumGrid3Accent1,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㍳ѵᅷṹ屻䵽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꊏ", num),
			StyleIdentifier.MediumGrid3Accent2,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㍳ѵᅷṹ屻䵽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꎏ", num),
			StyleIdentifier.MediumGrid3Accent3,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㍳ѵᅷṹ屻䵽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍\ua48f", num),
			StyleIdentifier.MediumGrid3Accent4,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㍳ѵᅷṹ屻䵽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꖏ", num),
			StyleIdentifier.MediumGrid3Accent5,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㍳ѵᅷṹ屻䵽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꚏ", num),
			StyleIdentifier.MediumGrid3Accent6,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㡳ή୷\u0e79屻佽", num),
			StyleIdentifier.MediumList1,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㡳ή୷\u0e79屻佽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꆏ", num),
			StyleIdentifier.MediumList1Accent1,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㡳ή୷\u0e79屻佽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꊏ", num),
			StyleIdentifier.MediumList1Accent2,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㡳ή୷\u0e79屻佽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꎏ", num),
			StyleIdentifier.MediumList1Accent3,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㡳ή୷\u0e79屻佽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍\ua48f", num),
			StyleIdentifier.MediumList1Accent4,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㡳ή୷\u0e79屻佽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꖏ", num),
			StyleIdentifier.MediumList1Accent5,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㡳ή୷\u0e79屻佽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꚏ", num),
			StyleIdentifier.MediumList1Accent6,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㡳ή୷\u0e79屻䱽", num),
			StyleIdentifier.MediumList2,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㡳ή୷\u0e79屻䱽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꆏ", num),
			StyleIdentifier.MediumList2Accent1,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㡳ή୷\u0e79屻䱽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꊏ", num),
			StyleIdentifier.MediumList2Accent2,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㡳ή୷\u0e79屻䱽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꎏ", num),
			StyleIdentifier.MediumList2Accent3,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㡳ή୷\u0e79屻䱽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍\ua48f", num),
			StyleIdentifier.MediumList2Accent4,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㡳ή୷\u0e79屻䱽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꖏ", num),
			StyleIdentifier.MediumList2Accent5,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱㡳ή୷\u0e79屻䱽ꁿ쎁\ue783\ue585\ued87\ue489\uf88b꺍ꚏ", num),
			StyleIdentifier.MediumList2Accent6,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱❳ṵ\u1977ṹᕻၽ\ue77fꊁ떃", num),
			StyleIdentifier.MediumShading1,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱❳ṵ\u1977ṹᕻၽ\ue77fꊁ떃ꚅ즇\ue989\uef8b\ueb8dﺏ\ue691뒓ꞕ", num),
			StyleIdentifier.MediumShading1Accent1,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱❳ṵ\u1977ṹᕻၽ\ue77fꊁ떃ꚅ즇\ue989\uef8b\ueb8dﺏ\ue691뒓꒕", num),
			StyleIdentifier.MediumShading1Accent2,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱❳ṵ\u1977ṹᕻၽ\ue77fꊁ떃ꚅ즇\ue989\uef8b\ueb8dﺏ\ue691뒓ꖕ", num),
			StyleIdentifier.MediumShading1Accent3,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱❳ṵ\u1977ṹᕻၽ\ue77fꊁ떃ꚅ즇\ue989\uef8b\ueb8dﺏ\ue691뒓ꊕ", num),
			StyleIdentifier.MediumShading1Accent4,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱❳ṵ\u1977ṹᕻၽ\ue77fꊁ떃ꚅ즇\ue989\uef8b\ueb8dﺏ\ue691뒓ꎕ", num),
			StyleIdentifier.MediumShading1Accent5,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱❳ṵ\u1977ṹᕻၽ\ue77fꊁ떃ꚅ즇\ue989\uef8b\ueb8dﺏ\ue691뒓ꂕ", num),
			StyleIdentifier.MediumShading1Accent6,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱❳ṵ\u1977ṹᕻၽ\ue77fꊁ뚃", num),
			StyleIdentifier.MediumShading2,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱❳ṵ\u1977ṹᕻၽ\ue77fꊁ뚃ꚅ즇\ue989\uef8b\ueb8dﺏ\ue691뒓ꞕ", num),
			StyleIdentifier.MediumShading2Accent1,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱❳ṵ\u1977ṹᕻၽ\ue77fꊁ뚃ꚅ즇\ue989\uef8b\ueb8dﺏ\ue691뒓꒕", num),
			StyleIdentifier.MediumShading2Accent2,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱❳ṵ\u1977ṹᕻၽ\ue77fꊁ뚃ꚅ즇\ue989\uef8b\ueb8dﺏ\ue691뒓ꖕ", num),
			StyleIdentifier.MediumShading2Accent3,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱❳ṵ\u1977ṹᕻၽ\ue77fꊁ뚃ꚅ즇\ue989\uef8b\ueb8dﺏ\ue691뒓ꊕ", num),
			StyleIdentifier.MediumShading2Accent4,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱❳ṵ\u1977ṹᕻၽ\ue77fꊁ뚃ꚅ즇\ue989\uef8b\ueb8dﺏ\ue691뒓ꎕ", num),
			StyleIdentifier.MediumShading2Accent5,
			ClipboardData.b("⭥൧\u0e69ի\u1b6dᵯ剱❳ṵ\u1977ṹᕻၽ\ue77fꊁ뚃ꚅ즇\ue989\uef8b\ueb8dﺏ\ue691뒓ꂕ", num),
			StyleIdentifier.MediumShading2Accent6,
			ClipboardData.b("㉥१ࡩk୭偯䅱び噵ᵷᱹ\u1a7b᭽\ue37f\uf681\uf783ꚅ릇", num),
			StyleIdentifier.Table3DEffects1,
			ClipboardData.b("㉥१ࡩk୭偯䅱び噵ᵷᱹ\u1a7b᭽\ue37f\uf681\uf783ꚅ몇", num),
			StyleIdentifier.Table3DEffects2,
			ClipboardData.b("㉥१ࡩk୭偯䅱び噵ᵷᱹ\u1a7b᭽\ue37f\uf681\uf783ꚅ뮇", num),
			StyleIdentifier.Table3DEffects3,
			ClipboardData.b("㉥१ࡩk୭偯ㅱᡳ\u1775୷ॹᕻᵽꁿ뎁", num),
			StyleIdentifier.TableClassic1,
			ClipboardData.b("㉥१ࡩk୭偯ㅱᡳ\u1775୷ॹᕻᵽꁿ낁", num),
			StyleIdentifier.TableClassic2,
			ClipboardData.b("㉥१ࡩk୭偯ㅱᡳ\u1775୷ॹᕻᵽꁿ놁", num),
			StyleIdentifier.TableClassic3,
			ClipboardData.b("㉥१ࡩk୭偯ㅱᡳ\u1775୷ॹᕻᵽꁿ뚁", num),
			StyleIdentifier.TableClassic4,
			ClipboardData.b("㉥१ࡩk୭偯ㅱ\u1b73\u1a75\u1777ࡹ\u1a7b\u0b7d\uec7fꊁ떃", num),
			StyleIdentifier.TableColorful1,
			ClipboardData.b("㉥१ࡩk୭偯ㅱ\u1b73\u1a75\u1777ࡹ\u1a7b\u0b7d\uec7fꊁ뚃", num),
			StyleIdentifier.TableColorful2,
			ClipboardData.b("㉥१ࡩk୭偯ㅱ\u1b73\u1a75\u1777ࡹ\u1a7b\u0b7d\uec7fꊁ랃", num),
			StyleIdentifier.TableColorful3,
			ClipboardData.b("㉥१ࡩk୭偯ㅱ\u1b73\u1a75൷\u1779ቻൽꁿ뎁", num),
			StyleIdentifier.TableColumns1,
			ClipboardData.b("㉥१ࡩk୭偯ㅱ\u1b73\u1a75൷\u1779ቻൽꁿ낁", num),
			StyleIdentifier.TableColumns2,
			ClipboardData.b("㉥१ࡩk୭偯ㅱ\u1b73\u1a75൷\u1779ቻൽꁿ놁", num),
			StyleIdentifier.TableColumns3,
			ClipboardData.b("㉥१ࡩk୭偯ㅱ\u1b73\u1a75൷\u1779ቻൽꁿ뚁", num),
			StyleIdentifier.TableColumns4,
			ClipboardData.b("㉥१ࡩk୭偯ㅱ\u1b73\u1a75൷\u1779ቻൽꁿ랁", num),
			StyleIdentifier.TableColumns5,
			ClipboardData.b("㉥१ࡩk୭偯ㅱ\u1b73ᡵ౷όᅻ\u0e7d\uef7f\uf081\ue583\uf485\uf187", num),
			StyleIdentifier.TableContemporary,
			ClipboardData.b("㉥१ࡩk୭偯㝱ᡳ፵ί᭹ቻ\u0a7d", num),
			StyleIdentifier.TableElegant,
			ClipboardData.b("㉥१ࡩk୭偯㕱ٳήᱷ", num),
			StyleIdentifier.TableGrid,
			ClipboardData.b("㉥१ࡩk୭偯㕱ٳήᱷ婹䵻", num),
			StyleIdentifier.TableGrid1,
			ClipboardData.b("㉥१ࡩk୭偯㕱ٳήᱷ婹乻", num),
			StyleIdentifier.TableGrid2,
			ClipboardData.b("㉥१ࡩk୭偯㕱ٳήᱷ婹佻", num),
			StyleIdentifier.TableGrid3,
			ClipboardData.b("㉥१ࡩk୭偯㕱ٳήᱷ婹䡻", num),
			StyleIdentifier.TableGrid4,
			ClipboardData.b("㉥१ࡩk୭偯㕱ٳήᱷ婹䥻", num),
			StyleIdentifier.TableGrid5,
			ClipboardData.b("㉥१ࡩk୭偯㕱ٳήᱷ婹䩻", num),
			StyleIdentifier.TableGrid6,
			ClipboardData.b("㉥१ࡩk୭偯㕱ٳήᱷ婹䭻", num),
			StyleIdentifier.TableGrid7,
			ClipboardData.b("㉥१ࡩk୭偯㕱ٳήᱷ婹䑻", num),
			StyleIdentifier.TableGrid8,
			ClipboardData.b("㉥१ࡩk୭偯㹱ᵳյ౷婹䵻", num),
			StyleIdentifier.TableList1,
			ClipboardData.b("㉥१ࡩk୭偯㹱ᵳյ౷婹乻", num),
			StyleIdentifier.TableList2,
			ClipboardData.b("㉥१ࡩk୭偯㹱ᵳյ౷婹佻", num),
			StyleIdentifier.TableList3,
			ClipboardData.b("㉥१ࡩk୭偯㹱ᵳյ౷婹䡻", num),
			StyleIdentifier.TableList4,
			ClipboardData.b("㉥१ࡩk୭偯㹱ᵳյ౷婹䥻", num),
			StyleIdentifier.TableList5,
			ClipboardData.b("㉥१ࡩk୭偯㹱ᵳյ౷婹䩻", num),
			StyleIdentifier.TableList6,
			ClipboardData.b("㉥१ࡩk୭偯㹱ᵳյ౷婹䭻", num),
			StyleIdentifier.TableList7,
			ClipboardData.b("㉥१ࡩk୭偯㹱ᵳյ౷婹䑻", num),
			StyleIdentifier.TableList8,
			ClipboardData.b("⡥ݧᡩū\u0f6dᱯ剱\u2073\u1775\u1a77ᙹ\u197b", num),
			StyleIdentifier.TableNormal,
			ClipboardData.b("㉥१ࡩk୭偯≱ٳ\u1975ṷό\u0f7bൽ\ue97f\ued81\uea83\ue785\ue487", num),
			StyleIdentifier.TableProfessional,
			ClipboardData.b("㉥१ࡩk୭偯ⅱᵳ᭵ࡷᙹ\u197b幽녿", num),
			StyleIdentifier.TableSimple1,
			ClipboardData.b("㉥१ࡩk୭偯ⅱᵳ᭵ࡷᙹ\u197b幽뉿", num),
			StyleIdentifier.TableSimple2,
			ClipboardData.b("㉥१ࡩk୭偯ⅱᵳ᭵ࡷᙹ\u197b幽덿", num),
			StyleIdentifier.TableSimple3,
			ClipboardData.b("㉥१ࡩk୭偯ⅱųᑵ౷ᙹ\u197b幽녿", num),
			StyleIdentifier.TableSubtle1,
			ClipboardData.b("㉥१ࡩk୭偯ⅱųᑵ౷ᙹ\u197b幽뉿", num),
			StyleIdentifier.TableSubtle2,
			ClipboardData.b("㉥१ࡩk୭偯♱ᱳ፵ᕷό", num),
			StyleIdentifier.TableTheme,
			ClipboardData.b("㉥१ࡩk୭偯╱ᅳᑵ塷䭹", num),
			StyleIdentifier.TableWeb1,
			ClipboardData.b("㉥१ࡩk୭偯╱ᅳᑵ塷䡹", num),
			StyleIdentifier.TableWeb2,
			ClipboardData.b("㉥१ࡩk୭偯╱ᅳᑵ塷䥹", num),
			StyleIdentifier.TableWeb3
		}, sprḕ.ᜎ, sprḕ.ᜏ);
		spr\u19FA.ᜁ(new object[]
		{
			ClipboardData.b("ݥ٧ѩ\u036b\u1a6dᅯٱᵳ\u1975ᙷ婹\u0e7b᭽\ue67f\ue781\uf683\ue385\ue687\ue989\ue98b", num),
			ClipboardData.b("╥ݧݩū୭ṯٱ味⑵ᵷᱹ\u197b౽\ue57f\uec81\ue783\ue385", num),
			ClipboardData.b("\u0365٧\u0e69ɫŭѯ\u1771味ѵᵷᱹ\u197b౽\ue57f\uec81\ue783\ue385", num),
			ClipboardData.b("⍥٧\u0e69ɫŭѯ\u1771味⑵ᵷᱹ\u197b౽\ue57f\uec81\ue783\ue385", num),
			ClipboardData.b("eݧթᡫmὯٱᅳ噵\u0a77ό\u1a7b᭽\uf27f\ue781\uea83\ue585\ued87", num),
			ClipboardData.b("\u2065ݧթᡫmὯٱᅳ噵⩷ό\u1a7b᭽\uf27f\ue781\uea83\ue585\ued87", num),
			ClipboardData.b("\u0a65ŧѩ५乭ṯݱᥳᑵᵷࡹ", num),
			ClipboardData.b("⩥ŧѩ५乭㹯ݱᥳᑵᵷࡹ", num),
			ClipboardData.b("ᙥ१൩५乭ṯݱᥳᑵᵷࡹ", num),
			ClipboardData.b("㙥१൩५乭㹯ݱᥳᑵᵷࡹ", num),
			ClipboardData.b("ݥ٧ѩ\u036b\u1a6dᅯٱᵳ\u1975ᙷ婹\u0f7b\u0b7d\ue27f\ue881\ue183\ue585ﲇ", num),
			ClipboardData.b("╥ݧݩū୭ṯٱ味╵൷\u1879ᙻ᭽\ue37f\uf681", num),
			ClipboardData.b("ݥ٧ѩ\u036b\u1a6dᅯٱᵳ\u1975ᙷ婹ࡻ᭽\uf87f\uf681", num),
			ClipboardData.b("╥ݧݩū୭ṯٱ味≵ᵷɹࡻ", num),
			ClipboardData.b("ե१\u1a69ᡫݭὯᱱ", num),
			ClipboardData.b("╥१\u1a69ᡫݭὯᱱ", num),
			ClipboardData.b("\u0365٧\u0e69ɫŭѯ\u1771味ɵᵷɹࡻ", num),
			ClipboardData.b("⍥٧\u0e69ɫŭѯ\u1771味≵ᵷɹࡻ", num),
			ClipboardData.b("\u0365٧ᱩ५ɭὯɱᅳ噵\u1977ṹ\u187b౽\ue57f\uf181\uf783", num),
			ClipboardData.b("⍥٧ᱩ५ɭὯɱᅳ噵㥷ṹ\u187b౽\ue57f\uf181\uf783", num),
			ClipboardData.b("\u0365٧ᱩ५ɭὯɱᅳ噵\u0a77όࡻ\u0b7d\uf27f\uec81", num),
			ClipboardData.b("⍥٧ᱩ५ɭὯɱᅳ噵⩷όࡻ\u0b7d\uf27f\uec81", num),
			ClipboardData.b("eݧթᡫ୭ɯ", num),
			ClipboardData.b("\u2065ݧթᡫ୭ɯ", num),
			ClipboardData.b("eݧթᡫmὯٱᅳ噵౷όѻ\u0a7d", num),
			ClipboardData.b("\u2065ݧթᡫmὯٱᅳ噵ⱷόѻ\u0a7d", num),
			ClipboardData.b("\u0e65൧୩\u086b୭ɯ", num),
			ClipboardData.b("\u2e65൧୩\u086b୭ɯ", num),
			ClipboardData.b("\u0e65൧୩\u086bݭṯᕱ味䝵", num),
			ClipboardData.b("\u2e65൧୩\u086bݭṯᕱ味䝵", num),
			ClipboardData.b("\u0e65൧୩\u086bݭṯᕱ味䑵", num),
			ClipboardData.b("\u2e65൧୩\u086bݭṯᕱ味䑵", num),
			ClipboardData.b("\u0e65൧୩\u086bݭṯᕱ味䕵", num),
			ClipboardData.b("\u2e65൧୩\u086bݭṯᕱ味䕵", num),
			ClipboardData.b("\u0e65൧୩\u086bݭṯᕱ味䉵", num),
			ClipboardData.b("\u2e65൧୩\u086bݭṯᕱ味䉵", num),
			ClipboardData.b("\u0e65൧୩\u086bݭṯᕱ味䍵", num),
			ClipboardData.b("\u2e65൧୩\u086bݭṯᕱ味䍵", num),
			ClipboardData.b("\u0e65൧୩\u086bݭṯᕱ味䁵", num),
			ClipboardData.b("\u2e65൧୩\u086bݭṯᕱ味䁵", num),
			ClipboardData.b("\u0e65൧୩\u086bݭṯᕱ味䅵", num),
			ClipboardData.b("\u2e65൧୩\u086bݭṯᕱ味䅵", num),
			ClipboardData.b("\u0e65൧୩\u086bݭṯᕱ味乵", num),
			ClipboardData.b("\u2e65൧୩\u086bݭṯᕱ味乵", num),
			ClipboardData.b("\u0e65൧୩\u086bݭṯᕱ味併", num),
			ClipboardData.b("\u2e65൧୩\u086bݭṯᕱ味併", num),
			ClipboardData.b("ཥ٧\u0e69५᙭偯䍱", num),
			ClipboardData.b("⽥٧\u0e69५᙭偯䍱", num),
			ClipboardData.b("ཥ٧\u0e69५᙭偯䁱", num),
			ClipboardData.b("⽥٧\u0e69५᙭偯䁱", num),
			ClipboardData.b("ཥ٧\u0e69५᙭偯䅱", num),
			ClipboardData.b("⽥٧\u0e69५᙭偯䅱", num),
			ClipboardData.b("ཥ٧\u0e69५᙭偯䙱", num),
			ClipboardData.b("⽥٧\u0e69५᙭偯䙱", num),
			ClipboardData.b("ཥ٧\u0e69५᙭偯䝱", num),
			ClipboardData.b("⽥٧\u0e69५᙭偯䝱", num),
			ClipboardData.b("ཥ٧\u0e69५᙭偯䑱", num),
			ClipboardData.b("⽥٧\u0e69५᙭偯䑱", num),
			ClipboardData.b("ཥ٧\u0e69५᙭偯䕱", num),
			ClipboardData.b("⽥٧\u0e69५᙭偯䕱", num),
			ClipboardData.b("ཥ٧\u0e69५᙭偯䩱", num),
			ClipboardData.b("⽥٧\u0e69५᙭偯䩱", num),
			ClipboardData.b("ཥ٧\u0e69५᙭偯䭱", num),
			ClipboardData.b("⽥٧\u0e69५᙭偯䭱", num),
			ClipboardData.b("ཥ٧\u0e69५᙭偯\u1a71ᅳ\u1775ᱷ፹ቻ\u197d", num),
			ClipboardData.b("⽥٧\u0e69५᙭偯㩱ᅳ\u1775ᱷ፹ቻ\u197d", num),
			ClipboardData.b("\u0b65१३ṫŭ", num),
			ClipboardData.b("⭥१३ṫŭ", num),
			ClipboardData.b("ࡥݧṩ५乭ᡯ\u1771ᕳትᅷᑹ᭻", num),
			ClipboardData.b("⡥ݧṩ५乭㡯\u1771ᕳትᅷᑹ᭻", num),
			ClipboardData.b("ብ१ࡩk୭偯ᵱታ噵\u1977\u0f79ࡻᙽ\uef7f\uf081\ued83\uf285\ue187\uef89ﾋ", num),
			ClipboardData.b("㉥१ࡩk୭偯ᵱታ噵㥷\u0f79ࡻᙽ\uef7f\uf081\ued83\uf285\ue187\uef89ﾋ", num),
			ClipboardData.b("ብ१ࡩk୭偯ᵱታ噵ṷ፹᭻\u0b7d\uf27f\ue781\uf783", num),
			ClipboardData.b("㉥१ࡩk୭偯ᵱታ噵㹷፹᭻\u0b7d\uf27f\ue781\uf783", num),
			ClipboardData.b("ብݧ୩䱫٭ᕯ፱\u1073ήᙷᵹ", num),
			ClipboardData.b("㉥❧⭩䱫♭ᕯ፱\u1073ήᙷᵹ", num),
			ClipboardData.b("ብݧ३䱫彭", num),
			ClipboardData.b("㉥❧⥩䱫彭", num),
			ClipboardData.b("ብݧ३䱫屭", num),
			ClipboardData.b("㉥❧⥩䱫屭", num),
			ClipboardData.b("ብݧ३䱫嵭", num),
			ClipboardData.b("㉥❧⥩䱫嵭", num),
			ClipboardData.b("ብݧ३䱫婭", num),
			ClipboardData.b("㉥❧⥩䱫婭", num),
			ClipboardData.b("ብݧ३䱫孭", num),
			ClipboardData.b("㉥❧⥩䱫孭", num),
			ClipboardData.b("ብݧ३䱫塭", num),
			ClipboardData.b("㉥❧⥩䱫塭", num),
			ClipboardData.b("ብݧ३䱫奭", num),
			ClipboardData.b("㉥❧⥩䱫奭", num),
			ClipboardData.b("ብݧ३䱫噭", num),
			ClipboardData.b("㉥❧⥩䱫噭", num),
			ClipboardData.b("ብݧ३䱫坭", num),
			ClipboardData.b("㉥❧⥩䱫坭", num),
			ClipboardData.b("⥥ᵧṩkݭṯ\u1771味㩵ᅷॹࡻ幽녿", num),
			ClipboardData.b("坥䡧䕩䱫\u0f6d偯嵱味ή", num),
			ClipboardData.b("⥥ᵧṩkݭṯ\u1771味㩵ᅷॹࡻ幽뉿", num),
			ClipboardData.b("坥䡧䕩䱫彭幯䍱味奵塷䭹剻佽깿뎁", num),
			ClipboardData.b("⥥ᵧṩkݭṯ\u1771味㩵ᅷॹࡻ幽덿", num),
			ClipboardData.b("❥\u1a67ṩի൭ᱯ\u1771味奵塷⥹\u197bᵽ\uf47f\ueb81\ueb83\ue885", num),
			ClipboardData.b("⡥ݧᡩū\u0f6dᱯ剱\u2073\u1775\u1a77ᙹ\u197b", num),
			ClipboardData.b("㉥१ࡩk୭偯㱱\u1b73ѵᕷ᭹ၻ", num)
		}, sprḕ.ᜐ, sprḕ.ᜑ);
		spr\u19FA.ᜁ(new object[]
		{
			ClipboardData.b("坥塧塩填᙭䝯䑱䱳", num),
			ScreenSize.Size1024x768,
			ClipboardData.b("坥奧彩幫᙭䡯䩱䙳", num),
			ScreenSize.Size1152x882,
			ClipboardData.b("坥奧彩幫᙭䥯䉱䑳", num),
			ScreenSize.Size1152x900,
			ClipboardData.b("坥婧剩屫᙭䅯䉱䙳䉵", num),
			ScreenSize.Size1280x1024,
			ClipboardData.b("坥幧婩屫᙭䅯䁱䑳䙵", num),
			ScreenSize.Size1600x1200,
			ClipboardData.b("坥偧婩屫᙭䅯䙱䁳䙵", num),
			ScreenSize.Size1800x1440,
			ClipboardData.b("坥內塩屫᙭䅯䁱䑳䙵", num),
			ScreenSize.Size1920x1200,
			ClipboardData.b("卥屧幩ᑫ嵭䝯䑱", num),
			ScreenSize.Size544x376,
			ClipboardData.b("健屧婩ᑫ婭䡯䉱", num),
			ScreenSize.Size640x480,
			ClipboardData.b("入婧婩ᑫ孭䅯䁱", num),
			ScreenSize.Size720x512,
			ClipboardData.b("幥塧婩ᑫ塭䁯䉱", num),
			ScreenSize.Size800x600
		}, sprḕ.\u1712, sprḕ.\u1713);
	}

	// Token: 0x04002862 RID: 10338
	private static readonly Hashtable ᜀ;

	// Token: 0x04002863 RID: 10339
	private static readonly Hashtable ᜁ;

	// Token: 0x04002864 RID: 10340
	private static readonly Hashtable ᜂ;

	// Token: 0x04002865 RID: 10341
	private static readonly Hashtable ᜃ;

	// Token: 0x04002866 RID: 10342
	private static readonly Hashtable ᜄ;

	// Token: 0x04002867 RID: 10343
	private static readonly Hashtable ᜅ;

	// Token: 0x04002868 RID: 10344
	private static readonly Hashtable ᜆ;

	// Token: 0x04002869 RID: 10345
	private static readonly Hashtable ᜇ;

	// Token: 0x0400286A RID: 10346
	private static readonly Hashtable ᜈ;

	// Token: 0x0400286B RID: 10347
	private static readonly Hashtable ᜉ;

	// Token: 0x0400286C RID: 10348
	private static readonly Hashtable ᜊ;

	// Token: 0x0400286D RID: 10349
	private static readonly Hashtable ᜋ;

	// Token: 0x0400286E RID: 10350
	private static readonly Hashtable ᜌ;

	// Token: 0x0400286F RID: 10351
	private static readonly Hashtable ᜍ;

	// Token: 0x04002870 RID: 10352
	private static readonly Hashtable ᜎ;

	// Token: 0x04002871 RID: 10353
	private static readonly Hashtable ᜏ;

	// Token: 0x04002872 RID: 10354
	private static readonly Hashtable ᜐ;

	// Token: 0x04002873 RID: 10355
	private static readonly Hashtable ᜑ;

	// Token: 0x04002874 RID: 10356
	private static readonly Hashtable \u1712;

	// Token: 0x04002875 RID: 10357
	private static readonly Hashtable \u1713;
}
