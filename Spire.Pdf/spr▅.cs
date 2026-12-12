using System;
using System.Collections.Generic;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Themes;

// Token: 0x020007FD RID: 2045
internal class spr\u2585
{
	// Token: 0x06003E7C RID: 15996 RVA: 0x00329258 File Offset: 0x00328258
	public static ThemeColor ᜀ(string A_0)
	{
		int num = 0;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				int num3;
				if (spr᱅.ᣜ.TryGetValue(A_0, out num3))
				{
					num2 = 3;
					continue;
				}
				return ThemeColor.Dark1;
			}
			case 1:
				spr᱅.ᣜ = new Dictionary<string, int>(16)
				{
					{
						PdfNamedAction.b("ώ\ue37f\ue181\ue183\ue885ﲇ뮉", num),
						0
					},
					{
						PdfNamedAction.b("ώ\ue37f\ue181\ue183\ue885ﲇ뢉", num),
						1
					},
					{
						PdfNamedAction.b("ώ\ue37f\ue181\ue183\ue885ﲇ릉", num),
						2
					},
					{
						PdfNamedAction.b("ώ\ue37f\ue181\ue183\ue885ﲇ뺉", num),
						3
					},
					{
						PdfNamedAction.b("ώ\ue37f\ue181\ue183\ue885ﲇ뾉", num),
						4
					},
					{
						PdfNamedAction.b("ώ\ue37f\ue181\ue183\ue885ﲇ벉", num),
						5
					},
					{
						PdfNamedAction.b("\u1a7d\ueb7f뎁", num),
						6
					},
					{
						PdfNamedAction.b("\u1a7d\ueb7f낁", num),
						7
					},
					{
						PdfNamedAction.b("\u187d\uef7f\uee81첃\uea85\ue187\ue489\ue78b", num),
						8
					},
					{
						PdfNamedAction.b("ᙽ\uec7f\ueb81\uea83\ued85", num),
						9
					},
					{
						PdfNamedAction.b("ች\uf47f뎁", num),
						10
					},
					{
						PdfNamedAction.b("ች\uf47f낁", num),
						11
					},
					{
						PdfNamedAction.b("\u0a7d\uf87f뎁", num),
						12
					},
					{
						PdfNamedAction.b("\u0a7d\uf87f낁", num),
						13
					},
					{
						PdfNamedAction.b("ᱽ\ue77f뎁", num),
						14
					},
					{
						PdfNamedAction.b("ᱽ\ue77f낁", num),
						15
					}
				};
				num2 = 4;
				continue;
			case 2:
				if (spr᱅.ᣜ == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_0068;
			case 3:
				goto IL_0097;
			case 4:
				goto IL_0068;
			case 5:
				num2 = 2;
				continue;
			case 6:
			{
				int num3;
				switch (num3)
				{
				case 0:
					return ThemeColor.Accent1;
				case 1:
					return ThemeColor.Accent2;
				case 2:
					return ThemeColor.Accent3;
				case 3:
					return ThemeColor.Accent4;
				case 4:
					return ThemeColor.Accent5;
				case 5:
					return ThemeColor.Accent6;
				case 6:
					return ThemeColor.Dark1;
				case 7:
					return ThemeColor.Dark2;
				case 8:
					return ThemeColor.FollowedHyperlink;
				case 9:
					return ThemeColor.Hyperlink;
				case 10:
					return ThemeColor.Light1;
				case 11:
					return ThemeColor.Light2;
				case 12:
					return ThemeColor.Text1;
				case 13:
					return ThemeColor.Text2;
				case 14:
					return ThemeColor.Background1;
				case 15:
					return ThemeColor.Background2;
				default:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0097;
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
			}
			case 8:
				goto IL_0060;
			case 9:
				num2 = 8;
				continue;
			}
			if (A_0 != null)
			{
				num2 = 5;
				continue;
			}
			return ThemeColor.Dark1;
			IL_0068:
			if (true)
			{
			}
			num2 = 0;
			continue;
			IL_0097:
			num2 = 6;
		}
		return ThemeColor.Hyperlink;
		IL_0060:
		return ThemeColor.Dark1;
	}

	// Token: 0x06003E7D RID: 15997 RVA: 0x00329544 File Offset: 0x00328544
	public static string ᜀ(ThemeColor A_0)
	{
		int num = 5;
		for (;;)
		{
			IL_0043:
			int num2 = 0;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0141;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						switch (A_0)
						{
						case ThemeColor.Dark1:
							goto IL_0114;
						case ThemeColor.Light1:
							goto IL_00AB;
						case ThemeColor.Dark2:
							goto IL_018A;
						case ThemeColor.Light2:
							goto IL_00F6;
						case ThemeColor.Accent1:
							goto IL_00E7;
						case ThemeColor.Accent2:
							goto IL_016C;
						case ThemeColor.Accent3:
							goto IL_00C9;
						case ThemeColor.Accent4:
							goto IL_0123;
						case ThemeColor.Accent5:
							goto IL_0150;
						case ThemeColor.Accent6:
							goto IL_017B;
						case ThemeColor.Hyperlink:
							goto IL_0199;
						case ThemeColor.FollowedHyperlink:
							goto IL_00BA;
						case ThemeColor.Text1:
							goto IL_0132;
						case ThemeColor.Text2:
							goto IL_00D8;
						case ThemeColor.Background1:
							goto IL_0105;
						case ThemeColor.Background2:
							goto IL_0141;
						default:
							if (true)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 1:
						num2 = 2;
						continue;
					case 2:
						goto IL_016A;
					}
					goto IL_0043;
				}
			}
		}
		IL_00AB:
		return PdfNamedAction.b("\uef82\uf184뚆", num);
		IL_00BA:
		return PdfNamedAction.b("\ue582\uea84\ueb86솈\ue78a\ue48c\ue18e敖", num);
		IL_00C9:
		return PdfNamedAction.b("\ue282\ue684\ue486\uec88\ue58a歷벎", num);
		IL_00D8:
		return PdfNamedAction.b("\uf782ﶄ떆", num);
		IL_00E7:
		return PdfNamedAction.b("\ue282\ue684\ue486\uec88\ue58a歷뺎", num);
		IL_00F6:
		return PdfNamedAction.b("\uef82\uf184떆", num);
		IL_0105:
		return PdfNamedAction.b("\ue182\ue284뚆", num);
		IL_0114:
		return PdfNamedAction.b("\ue782\uee84뚆", num);
		IL_0123:
		return PdfNamedAction.b("\ue282\ue684\ue486\uec88\ue58a歷뮎", num);
		IL_0132:
		return PdfNamedAction.b("\uf782ﶄ뚆", num);
		IL_0141:
		return PdfNamedAction.b("\ue182\ue284떆", num);
		IL_0150:
		return PdfNamedAction.b("\ue282\ue684\ue486\uec88\ue58a歷몎", num);
		IL_016A:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue082\uea84\ueb86\ue688力", num));
		IL_016C:
		return PdfNamedAction.b("\ue282\ue684\ue486\uec88\ue58a歷붎", num);
		IL_017B:
		return PdfNamedAction.b("\ue282\ue684\ue486\uec88\ue58a歷릎", num);
		IL_018A:
		return PdfNamedAction.b("\ue782\uee84떆", num);
		IL_0199:
		return PdfNamedAction.b("\ueb82\ue984\uee86\ue788\ue08a", num);
	}
}
