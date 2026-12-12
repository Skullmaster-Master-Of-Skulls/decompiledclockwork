using System;
using System.Drawing.Drawing2D;
using Spire.Pdf.Actions;

// Token: 0x0200096A RID: 2410
internal class spr\u25E2
{
	// Token: 0x060049E0 RID: 18912 RVA: 0x003B5F00 File Offset: 0x003B4F00
	private spr\u25E2()
	{
	}

	// Token: 0x060049E1 RID: 18913 RVA: 0x003B5F14 File Offset: 0x003B4F14
	internal static double ᜀ(double A_0)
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
		return spr\u1AD4.\u1716(A_0 * 96.0);
	}

	// Token: 0x060049E2 RID: 18914 RVA: 0x003B5F60 File Offset: 0x003B4F60
	internal static string ᜀ(LineJoin A_0)
	{
		int num = 11;
		string text;
		for (;;)
		{
			int num2 = 1;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BD;
				}
				if (false)
				{
				}
				switch (num2)
				{
				case 0:
					return text;
				case 1:
					if (true)
					{
					}
					switch (A_0)
					{
					case LineJoin.Miter:
					case LineJoin.MiterClipped:
						text = PdfNamedAction.b("쒈\ue28a歷\uea8e\ue390", num);
						num2 = 5;
						continue;
					case LineJoin.Bevel:
						text = PdfNamedAction.b("쮈\uee8aﮌ\uea8e\ufd90", num);
						num2 = 0;
						continue;
					case LineJoin.Round:
						text = PdfNamedAction.b("\udb88\ue48a\uf88c\ue18e\uf590", num);
						num2 = 3;
						continue;
					default:
						num2 = 6;
						continue;
					}
					break;
				case 2:
					text = PdfNamedAction.b("쮈\uee8aﮌ\uea8e\ufd90", num);
					num2 = 4;
					continue;
				case 3:
					return text;
				case 4:
					return text;
				case 5:
					return text;
				case 6:
					goto IL_00BD;
				}
				break;
				IL_00BD:
				num2 = 2;
			}
		}
		return text;
	}

	// Token: 0x060049E3 RID: 18915 RVA: 0x003B6070 File Offset: 0x003B5070
	internal static string ᜀ(LineCap A_0)
	{
		int num = 1;
		string text;
		for (;;)
		{
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 7;
					continue;
				case 1:
					return text;
				case 2:
					num2 = 6;
					continue;
				case 3:
					if (A_0 <= LineCap.ArrowAnchor)
					{
						num2 = 0;
						continue;
					}
					num2 = 12;
					continue;
				case 4:
					goto IL_008C;
				case 5:
					goto IL_0175;
				case 6:
					if (A_0 == LineCap.Custom)
					{
						num2 = 4;
						continue;
					}
					goto IL_0175;
				case 7:
					switch (A_0)
					{
					case LineCap.Flat:
						goto IL_008C;
					case LineCap.Square:
						goto IL_0070;
					case LineCap.Round:
						goto IL_013D;
					case LineCap.Triangle:
						text = PdfNamedAction.b("⭾\uf380\uea82\ue484\ue986\uee88\ue78a\ue88c", num);
						num2 = 15;
						continue;
					default:
						num2 = 11;
						continue;
					}
					break;
				case 8:
					return text;
				case 9:
					num2 = 5;
					continue;
				case 10:
					return text;
				case 11:
					num2 = 14;
					continue;
				case 12:
					if (A_0 != LineCap.AnchorMask)
					{
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					goto IL_008C;
				case 13:
					return text;
				case 14:
					switch (A_0)
					{
					case LineCap.NoAnchor:
					case LineCap.DiamondAnchor:
					case LineCap.ArrowAnchor:
						goto IL_008C;
					case LineCap.SquareAnchor:
						goto IL_0070;
					case LineCap.RoundAnchor:
						goto IL_013D;
					default:
						num2 = 9;
						continue;
					}
					break;
				case 15:
					return text;
				}
				break;
				IL_0070:
				text = PdfNamedAction.b("Ȿ\uf080\uf682\ue484\uf586\uec88", num);
				num2 = 13;
				continue;
				IL_008C:
				text = PdfNamedAction.b("㥾\ued80\ue282\uf184", num);
				num2 = 8;
				continue;
				IL_013D:
				text = PdfNamedAction.b("\u2d7e\uee80\uf682\ueb84\ue386", num);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return text;
				default:
					if (false)
					{
					}
					num2 = 10;
					continue;
				}
				IL_0175:
				text = PdfNamedAction.b("Ȿ\uf080\uf682\ue484\uf586\uec88", num);
				num2 = 1;
			}
		}
		return text;
	}

	// Token: 0x060049E4 RID: 18916 RVA: 0x003B626C File Offset: 0x003B526C
	internal static string ᜀ(DashCap A_0)
	{
		int num = 13;
		string text;
		for (;;)
		{
			int num2 = 6;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B5;
				}
				if (false)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_00B3;
				case 1:
					goto IL_00C2;
				case 2:
					return text;
				case 3:
					goto IL_0097;
				case 4:
					goto IL_00DC;
				case 5:
					goto IL_00B5;
				case 6:
					switch (A_0)
					{
					case DashCap.Flat:
						text = PdfNamedAction.b("춊\ue18c\uee8e\ue590", num);
						num2 = 2;
						continue;
					case (DashCap)1:
						goto IL_00C2;
					case DashCap.Round:
						text = PdfNamedAction.b("\ud98a\ue28c搜ﾐ\uf792", num);
						num2 = 0;
						continue;
					case DashCap.Triangle:
						text = PdfNamedAction.b("\udf8aﾌ\ue68e\uf090ﶒ\uf294ﮖﲘ", num);
						num2 = 3;
						continue;
					default:
						num2 = 5;
						continue;
					}
					break;
				}
				break;
				IL_00C2:
				text = PdfNamedAction.b("\ud88aﲌ搜\uf090\ue192\uf094", num);
				num2 = 4;
				continue;
				IL_00B5:
				num2 = 1;
			}
		}
		IL_0097:
		IL_00B3:
		return text;
		IL_00DC:
		if (true)
		{
		}
		return text;
	}

	// Token: 0x060049E5 RID: 18917 RVA: 0x003B637C File Offset: 0x003B537C
	internal static string ᜀ(WrapMode A_0)
	{
		int num = 19;
		string text;
		for (;;)
		{
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 6;
					continue;
				case 1:
					goto IL_00A6;
				case 2:
					goto IL_00E1;
				case 3:
					goto IL_00FD;
				case 4:
					switch (A_0)
					{
					case WrapMode.Tile:
						text = PdfNamedAction.b("얐朗璉\uf296", num);
						num2 = 7;
						continue;
					case WrapMode.TileFlipX:
						text = PdfNamedAction.b("힐ﾒﲔ\ue796솘", num);
						num2 = 1;
						continue;
					case WrapMode.TileFlipY:
						text = PdfNamedAction.b("힐ﾒﲔ\ue796삘", num);
						num2 = 8;
						continue;
					case WrapMode.TileFlipXY:
						text = PdfNamedAction.b("힐ﾒﲔ\ue796솘슚", num);
						num2 = 5;
						continue;
					case WrapMode.Clamp:
						text = PdfNamedAction.b("\udf90ﲒﮔ\uf296", num);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00F2;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					default:
						num2 = 0;
						continue;
					}
					break;
				case 5:
					return text;
				case 6:
					text = PdfNamedAction.b("\udf90ﲒﮔ\uf296", num);
					goto IL_00F2;
				case 7:
					return text;
				case 8:
					goto IL_0087;
				}
				break;
				IL_00F2:
				num2 = 3;
			}
		}
		IL_0087:
		IL_00A6:
		IL_00E1:
		return text;
		IL_00FD:
		if (true)
		{
		}
		return text;
	}
}
