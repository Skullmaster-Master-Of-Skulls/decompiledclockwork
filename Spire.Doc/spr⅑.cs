using System;
using System.Collections.Generic;
using Spire.CompoundFile.Doc;
using Spire.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Fields.Shape;

// Token: 0x02000381 RID: 897
internal class spr\u2151
{
	// Token: 0x0600322F RID: 12847 RVA: 0x002E3DDC File Offset: 0x002E2DDC
	private spr\u2151()
	{
	}

	// Token: 0x06003230 RID: 12848 RVA: 0x002E3DF0 File Offset: 0x002E2DF0
	internal static FootnoteRestartRule ᜉ(string A_0)
	{
		int num = 14;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				if (!(A_0 == ClipboardData.b("ᅳ\u1775᭷ቹ⽻᭽\ue37f\uf681", num)))
				{
					num2 = 10;
					continue;
				}
				return FootnoteRestartRule.RestartSection;
			case 1:
				if (!(A_0 == ClipboardData.b("ᅳ\u1775᭷ቹⱻώ\ue77f\ue781", num)))
				{
					num2 = 11;
					continue;
				}
				return FootnoteRestartRule.RestartPage;
			case 2:
				goto IL_0061;
			case 3:
				if (!(A_0 == ClipboardData.b("\u1773\u1975ᙷ\u0e79ᕻၽ\uf57f\ued81\uf183\uf585", num)))
				{
					num2 = 12;
					continue;
				}
				return FootnoteRestartRule.DoNotRestart;
			case 4:
				if (!(A_0 == ClipboardData.b("ᅳ\u1775᭷ቹ养\u0e7d\ue17f\ue581\ue183", num)))
				{
					num2 = 2;
					continue;
				}
				return FootnoteRestartRule.RestartPage;
			case 5:
				num2 = 3;
				continue;
			case 7:
				if (!(A_0 == ClipboardData.b("ᅳ\u1775᭷ቹ养ൽ\ue57f\ue181\uf083", num)))
				{
					num2 = 8;
					continue;
				}
				return FootnoteRestartRule.RestartSection;
			case 8:
				num2 = 1;
				continue;
			case 9:
				goto IL_0069;
			case 10:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0061;
				default:
					if (false)
					{
					}
					num2 = 7;
					continue;
				}
				break;
			case 11:
				num2 = 4;
				continue;
			case 12:
				num2 = 0;
				continue;
			}
			if (A_0 != null)
			{
				num2 = 5;
				continue;
			}
			return FootnoteRestartRule.DoNotRestart;
			IL_0061:
			num2 = 9;
		}
		return FootnoteRestartRule.RestartSection;
		IL_0069:
		return FootnoteRestartRule.DoNotRestart;
	}

	// Token: 0x06003231 RID: 12849 RVA: 0x002E3F94 File Offset: 0x002E2F94
	internal static string ᜀ(FootnoteRestartRule A_0, bool A_1)
	{
		int num = 15;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0063;
			case 1:
				num2 = 8;
				continue;
			case 2:
				switch (A_0)
				{
				case FootnoteRestartRule.DoNotRestart:
					goto IL_00F7;
				case FootnoteRestartRule.RestartSection:
					num2 = 7;
					continue;
				case FootnoteRestartRule.RestartPage:
					num2 = 5;
					continue;
				default:
					num2 = 1;
					continue;
				}
				break;
			case 3:
				goto IL_0048;
			case 5:
				if (!A_1)
				{
					num2 = 0;
					continue;
				}
				goto IL_00E8;
			case 6:
				goto IL_0136;
			case 7:
				if (!A_1)
				{
					num2 = 6;
					continue;
				}
				goto IL_00D9;
			case 8:
				goto IL_0111;
			}
			if (A_0 == FootnoteRestartRule.DoNotRestart)
			{
				num2 = 3;
			}
			else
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
					break;
				}
				num2 = 2;
			}
		}
		IL_0048:
		return "";
		IL_0063:
		if (true)
		{
		}
		return ClipboardData.b("\u1074ᙶ\u1a78፺偼\u0f7e\ue080\ue482\ue084", num);
		IL_00D9:
		return ClipboardData.b("\u1074ᙶ\u1a78፺\u2e7c\u1a7e\ue280\uf782", num);
		IL_00E8:
		return ClipboardData.b("\u1074ᙶ\u1a78፺\u2d7cṾ\ue680\ue682", num);
		IL_00F7:
		return ClipboardData.b("ᙴᡶ\u1778\u0f7aᑼᅾ\uf480\uec82\uf084\uf486", num);
		IL_0111:
		return "";
		IL_0136:
		return ClipboardData.b("\u1074ᙶ\u1a78፺偼౾\ue480\ue082\uf184", num);
	}

	// Token: 0x06003232 RID: 12850 RVA: 0x002E40E4 File Offset: 0x002E30E4
	internal static GridPitchType ᜈ(string A_0)
	{
		int num = 10;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 9;
				continue;
			case 1:
				if (!(A_0 == ClipboardData.b("ᱯ\u1b71\u1a73፵୷坹ᵻၽ\ue47f꾁\ue783\uee85\ue987\uf889ﾋ", num)))
				{
					num2 = 11;
					continue;
				}
				return GridPitchType.CharsAndLine;
			case 2:
				if (!(A_0 == ClipboardData.b("\u036fᱱᕳٵ啷\u0e79፻卽\ue37f\uea81\ue583\uf485ﮇ", num)))
				{
					num2 = 7;
					continue;
				}
				return GridPitchType.SnapToChars;
			case 3:
				num2 = 1;
				continue;
			case 5:
				if (!(A_0 == ClipboardData.b("ᱯ\u1b71\u1a73፵୷㭹ቻ\u1a7d썿\uea81\ue583\uf485ﮇ", num)))
				{
					num2 = 3;
					continue;
				}
				return GridPitchType.CharsAndLine;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0097;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			case 7:
				goto IL_0097;
			case 8:
				goto IL_0127;
			case 9:
				if (!(A_0 == ClipboardData.b("\u036fᱱᕳٵⱷᕹ㽻ᙽ\ue17f\uf081\uf783", num)))
				{
					if (true)
					{
					}
					num2 = 10;
					continue;
				}
				return GridPitchType.SnapToChars;
			case 10:
				num2 = 2;
				continue;
			case 11:
				num2 = 12;
				continue;
			case 12:
				if (!(A_0 == ClipboardData.b("ᱯ\u1b71\u1a73፵୷", num)))
				{
					num2 = 0;
					continue;
				}
				return GridPitchType.LinesOnly;
			}
			if (A_0 != null)
			{
				num2 = 6;
				continue;
			}
			return GridPitchType.NoGrid;
			IL_0097:
			num2 = 8;
		}
		return GridPitchType.CharsAndLine;
		IL_0127:
		return GridPitchType.NoGrid;
	}

	// Token: 0x06003233 RID: 12851 RVA: 0x002E4288 File Offset: 0x002E3288
	internal static string ᜀ(GridPitchType A_0, bool A_1)
	{
		int num = 0;
		for (;;)
		{
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!A_1)
					{
						num2 = 3;
						continue;
					}
					goto IL_00EA;
				case 1:
					goto IL_00AB;
				case 2:
					switch (A_0)
					{
					case GridPitchType.CharsAndLine:
						num2 = 0;
						continue;
					case GridPitchType.LinesOnly:
						goto IL_006A;
					case GridPitchType.SnapToChars:
						num2 = 4;
						continue;
					default:
						num2 = 6;
						continue;
					}
					break;
				case 3:
					goto IL_008F;
				case 4:
					if (!A_1)
					{
						num2 = 5;
						continue;
					}
					goto IL_0091;
				case 5:
					goto IL_0068;
				case 6:
					num2 = 1;
					continue;
				}
				break;
			}
		}
		IL_0068:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00AB:
			return "";
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			return ClipboardData.b("ᕥ٧୩ᱫ䍭ѯᵱ女ᕵၷ᭹\u0e7bൽ", num);
		}
		IL_006A:
		return ClipboardData.b("\u0a65ŧѩ५ᵭ", num);
		IL_008F:
		return ClipboardData.b("\u0a65ŧѩ५ᵭ嵯፱\u1a73ት啷\u1979ᑻώ\uf27f\uf181", num);
		IL_0091:
		return ClipboardData.b("ᕥ٧୩ᱫ㩭Ὧㅱᱳ\u1775\u0a77ॹ", num);
		IL_00EA:
		return ClipboardData.b("\u0a65ŧѩ५ᵭㅯᱱ\u1073㕵ၷ᭹\u0e7bൽ", num);
	}

	// Token: 0x06003234 RID: 12852 RVA: 0x002E43A4 File Offset: 0x002E33A4
	internal static HeaderFooterType ᜀ(string A_0, bool A_1)
	{
		int num = 4;
		int num2 = 11;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1)
				{
					num2 = 9;
					continue;
				}
				return HeaderFooterType.FooterOdd;
			case 1:
				return HeaderFooterType.HeaderEven;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0113;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 10;
					continue;
				}
				break;
			case 3:
				if (A_1)
				{
					num2 = 1;
					continue;
				}
				return HeaderFooterType.FooterEven;
			case 4:
				num2 = 5;
				continue;
			case 5:
				if (!(A_0 == ClipboardData.b("ཀྵ\u1a6b୭ṯ", num)))
				{
					num2 = 12;
					continue;
				}
				num2 = 3;
				continue;
			case 6:
				return HeaderFooterType.HeaderFirstPage;
			case 7:
				if (A_1)
				{
					num2 = 6;
					continue;
				}
				return HeaderFooterType.FooterFirstPage;
			case 8:
				if (!(A_0 == ClipboardData.b("౩իᱭ\u036fٱ", num)))
				{
					num2 = 2;
					continue;
				}
				num2 = 7;
				continue;
			case 9:
				return HeaderFooterType.HeaderOdd;
			case 10:
				goto IL_0113;
			case 12:
				num2 = 8;
				continue;
			}
			if (A_0 != null)
			{
				num2 = 4;
				continue;
			}
			IL_008B:
			num2 = 0;
			continue;
			IL_0113:
			goto IL_008B;
		}
		return HeaderFooterType.FooterEven;
	}

	// Token: 0x06003235 RID: 12853 RVA: 0x002E4508 File Offset: 0x002E3508
	internal static string ᜀ(HeaderFooterType A_0, bool A_1)
	{
		int num = 14;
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
					case HeaderFooterType.HeaderEven:
					case HeaderFooterType.FooterEven:
						goto IL_00BF;
					case HeaderFooterType.HeaderOdd:
					case HeaderFooterType.FooterOdd:
						num2 = 4;
						continue;
					case HeaderFooterType.HeaderFirstPage:
					case HeaderFooterType.FooterFirstPage:
						goto IL_008A;
					default:
						num2 = 2;
						continue;
					}
					break;
				case 1:
					goto IL_00AE;
				case 2:
					if (true)
					{
					}
					num2 = 1;
					continue;
				case 3:
					goto IL_00E7;
				case 4:
					if (!A_1)
					{
						num2 = 3;
						continue;
					}
					goto IL_00B0;
				}
				break;
			}
		}
		for (;;)
		{
			IL_00E7:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0075;
			}
		}
		IL_0075:
		if (false)
		{
		}
		return ClipboardData.b("\u1b73ትᱷ", num);
		IL_008A:
		return ClipboardData.b("ታή\u0a77ॹࡻ", num);
		IL_00AE:
		throw new InvalidOperationException(ClipboardData.b("ⅳᡵ፷ᑹ፻ॽ\uee7fꊁ\uec83\ue385\ue987\uee89\ue98bﲍ낏\uf491ﮓ秊\uec97ﾙ\uee9b뺝풟\udba1풣쎥蚧", num));
		IL_00B0:
		return ClipboardData.b("\u1073፵ṷ᭹ॻች\uf47f", num);
		IL_00BF:
		return ClipboardData.b("ᅳuᵷᑹ", num);
	}

	// Token: 0x06003236 RID: 12854 RVA: 0x002E4614 File Offset: 0x002E3614
	internal static FootnotePosition ᜇ(string A_0)
	{
		int num = 5;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0060;
			case 1:
			{
				int num3;
				if (spr᧓.\u17BC.TryGetValue(A_0, out num3))
				{
					num2 = 6;
					continue;
				}
				return FootnotePosition.PrintAsEndnotes;
			}
			case 2:
			{
				int num3;
				switch (num3)
				{
				case 0:
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0058;
					default:
						goto IL_0178;
					}
					break;
				case 2:
				case 3:
					return FootnotePosition.PrintAtBottomOfPage;
				case 4:
				case 5:
					return FootnotePosition.PrintImmediatelyBeneathText;
				case 6:
				case 7:
					return FootnotePosition.PrintAsEndOfDocument;
				default:
					num2 = 5;
					continue;
				}
				break;
			}
			case 3:
				spr᧓.\u17BC = new Dictionary<string, int>(8)
				{
					{
						ClipboardData.b("ᡪ\u086c౮հ㙲᭴፶", num),
						0
					},
					{
						ClipboardData.b("ᡪ\u086c౮հ干\u1074\u1976ᵸ", num),
						1
					},
					{
						ClipboardData.b("᭪౬\u086eᑰㅲ\u1a74Ͷ൸ᑺၼ", num),
						2
					},
					{
						ClipboardData.b("᭪౬\u086eᑰ干\u1774ᡶ൸\u0f7aቼቾ", num),
						3
					},
					{
						ClipboardData.b("४\u086cŮᑰቲŴὶ\u2d78Ṻռ\u0b7e", num),
						4
					},
					{
						ClipboardData.b("४\u086cŮᑰቲŴὶ呸\u0f7a\u187cݾ\uf580", num),
						5
					},
					{
						ClipboardData.b("ཪɬ౮㑰ᵲᅴ", num),
						6
					},
					{
						ClipboardData.b("ཪɬ౮屰ᙲ᭴፶", num),
						7
					}
				};
				num2 = 7;
				continue;
			case 5:
				goto IL_0058;
			case 6:
				num2 = 2;
				continue;
			case 7:
				goto IL_01C3;
			case 8:
				num2 = 9;
				continue;
			case 9:
				if (spr᧓.\u17BC == null)
				{
					num2 = 3;
					continue;
				}
				goto IL_01C3;
			}
			if (A_0 != null)
			{
				num2 = 8;
				continue;
			}
			return FootnotePosition.PrintAsEndnotes;
			IL_0058:
			num2 = 0;
			continue;
			IL_01C3:
			num2 = 1;
		}
		return FootnotePosition.PrintAtBottomOfPage;
		IL_0060:
		if (true)
		{
		}
		return FootnotePosition.PrintAsEndnotes;
		IL_0178:
		if (false)
		{
		}
		return FootnotePosition.PrintAsEndnotes;
	}

	// Token: 0x06003237 RID: 12855 RVA: 0x002E4810 File Offset: 0x002E3810
	internal static string ᜀ(FootnotePosition A_0, bool A_1)
	{
		int num = 6;
		for (;;)
		{
			int num2 = 9;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!A_1)
					{
						num2 = 2;
						continue;
					}
					goto IL_0079;
				case 1:
					goto IL_0175;
				case 2:
					goto IL_0193;
				case 3:
					num2 = 1;
					continue;
				case 4:
					goto IL_0154;
				case 5:
					goto IL_00BF;
				case 6:
					goto IL_0120;
				case 7:
					if (!A_1)
					{
						num2 = 5;
						continue;
					}
					goto IL_00F8;
				case 8:
					if (!A_1)
					{
						num2 = 6;
						continue;
					}
					goto IL_00D0;
				case 9:
					switch (A_0)
					{
					case FootnotePosition.PrintAsEndnotes:
						num2 = 7;
						continue;
					case FootnotePosition.PrintAtBottomOfPage:
						num2 = 0;
						continue;
					case FootnotePosition.PrintImmediatelyBeneathText:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0154;
						default:
							if (false)
							{
							}
							num2 = 4;
							continue;
						}
						break;
					case FootnotePosition.PrintAsEndOfDocument:
						num2 = 8;
						continue;
					default:
						num2 = 3;
						continue;
					}
					break;
				case 10:
					goto IL_0165;
				}
				break;
				IL_0154:
				if (A_1)
				{
					goto IL_006A;
				}
				num2 = 10;
			}
		}
		IL_006A:
		return ClipboardData.b("\u0e6b୭ṯ\u1771ᕳɵၷ\u2e79\u197bٽ\uf47f", num);
		IL_0079:
		return ClipboardData.b("ᱫ\u0f6dᝯ\u1771㙳\u1975౷\u0e79፻\u137d", num);
		IL_00BF:
		return ClipboardData.b("Ὣ୭፯ٱ女፵ᙷṹ", num);
		IL_00D0:
		return ClipboardData.b("\u086bŭ፯㝱\u1a73ት", num);
		IL_00F8:
		return ClipboardData.b("Ὣ୭፯ٱㅳᡵᱷ", num);
		IL_0120:
		if (true)
		{
		}
		return ClipboardData.b("\u086bŭ፯影ᅳᡵᱷ", num);
		IL_0165:
		return ClipboardData.b("\u0e6b୭ṯ\u1771ᕳɵၷ坹ࡻ᭽\uf87f\uf681", num);
		IL_0175:
		return "";
		IL_0193:
		return ClipboardData.b("ᱫ\u0f6dᝯ\u1771女ᑵ\u1777\u0e79ࡻᅽ\ued7f", num);
	}

	// Token: 0x06003238 RID: 12856 RVA: 0x002E49BC File Offset: 0x002E39BC
	internal static PageAlignment ᜆ(string A_0)
	{
		int num = 12;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 2;
				continue;
			case 1:
				num2 = 6;
				continue;
			case 2:
				if (!(A_0 == ClipboardData.b("ٱ\u1b73ٵ", num)))
				{
					num2 = 5;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004D;
				default:
					goto IL_00EC;
				}
				break;
			case 4:
				num2 = 7;
				continue;
			case 5:
				num2 = 10;
				continue;
			case 6:
				if (!(A_0 == ClipboardData.b("\u1071\u1b73ɵၷ", num)))
				{
					num2 = 4;
					continue;
				}
				return PageAlignment.Justified;
			case 7:
				if (!(A_0 == ClipboardData.b("\u1071\u1b73ɵ౷ᕹᅻ", num)))
				{
					num2 = 8;
					continue;
				}
				return PageAlignment.Bottom;
			case 8:
				if (true)
				{
				}
				num2 = 9;
				continue;
			case 9:
				goto IL_0073;
			case 10:
				if (!(A_0 == ClipboardData.b("ᅱᅳᡵ౷ό\u0e7b", num)))
				{
					num2 = 1;
					continue;
				}
				return PageAlignment.Middle;
			}
			goto IL_0045;
			IL_004D:
			num2 = 0;
			continue;
			IL_0045:
			if (A_0 != null)
			{
				goto IL_004D;
			}
			return PageAlignment.Top;
		}
		return PageAlignment.Middle;
		IL_0073:
		return PageAlignment.Top;
		IL_00EC:
		if (false)
		{
		}
		return PageAlignment.Top;
	}

	// Token: 0x06003239 RID: 12857 RVA: 0x002E4B24 File Offset: 0x002E3B24
	internal static string ᜀ(PageAlignment A_0)
	{
		int num = 3;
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
					case PageAlignment.Top:
						goto IL_0088;
					case PageAlignment.Middle:
						goto IL_0060;
					case PageAlignment.Justified:
						goto IL_0047;
					case PageAlignment.Bottom:
						goto IL_0079;
					default:
						num2 = 1;
						continue;
					}
					break;
				case 1:
					goto IL_006F;
				case 2:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006F;
					default:
						goto IL_00B5;
					}
					break;
				}
				break;
				IL_006F:
				num2 = 2;
			}
		}
		IL_0047:
		return ClipboardData.b("୨Ѫᥬݮ", num);
		IL_0060:
		return ClipboardData.b("੨\u0e6a\u036c\u1b6eᑰŲ", num);
		IL_0079:
		return ClipboardData.b("୨Ѫᥬ\u1b6eṰṲ", num);
		IL_0088:
		return ClipboardData.b("ᵨѪᵬ", num);
		IL_00B5:
		if (false)
		{
		}
		return "";
	}

	// Token: 0x0600323A RID: 12858 RVA: 0x002E4BF4 File Offset: 0x002E3BF4
	internal static ChapterPageSeparator ᜅ(string A_0)
	{
		int num = 11;
		int num2 = 8;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				goto IL_019C;
			case 1:
			{
				int num3;
				if (spr᧓.\u17BD.TryGetValue(A_0, out num3))
				{
					num2 = 4;
					continue;
				}
				return ChapterPageSeparator.Hyphen;
			}
			case 2:
				num2 = 9;
				continue;
			case 3:
				spr᧓.\u17BD = new Dictionary<string, int>(7)
				{
					{
						ClipboardData.b("ᥰੲմὶᱸᕺ", num),
						0
					},
					{
						ClipboardData.b("ŰᙲݴṶᙸὺ", num),
						1
					},
					{
						ClipboardData.b("ተᱲᥴᡶ\u1778", num),
						2
					},
					{
						ClipboardData.b("ᑰṲㅴᙶ\u0a78፺", num),
						3
					},
					{
						ClipboardData.b("ᑰṲ塴፶ᡸࡺᕼ", num),
						4
					},
					{
						ClipboardData.b("ᑰᵲㅴᙶ\u0a78፺", num),
						5
					},
					{
						ClipboardData.b("ᑰᵲ塴፶ᡸࡺᕼ", num),
						6
					}
				};
				num2 = 0;
				continue;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0051;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			case 5:
			{
				int num3;
				switch (num3)
				{
				case 0:
					return ChapterPageSeparator.Hyphen;
				case 1:
					return ChapterPageSeparator.Period;
				case 2:
					return ChapterPageSeparator.Colon;
				case 3:
				case 4:
					return ChapterPageSeparator.EmDash;
				case 5:
				case 6:
					return ChapterPageSeparator.EnDash;
				default:
					num2 = 2;
					continue;
				}
				break;
			}
			case 6:
				if (spr᧓.\u17BD == null)
				{
					num2 = 3;
					continue;
				}
				goto IL_019C;
			case 7:
				num2 = 6;
				continue;
			case 9:
				return ChapterPageSeparator.Hyphen;
			}
			goto IL_0049;
			IL_0051:
			num2 = 7;
			continue;
			IL_0049:
			if (A_0 != null)
			{
				goto IL_0051;
			}
			return ChapterPageSeparator.Hyphen;
			IL_019C:
			num2 = 1;
		}
		return ChapterPageSeparator.Colon;
	}

	// Token: 0x0600323B RID: 12859 RVA: 0x002E4DD4 File Offset: 0x002E3DD4
	internal static string ᜀ(ChapterPageSeparator A_0, bool A_1)
	{
		int num = 16;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00DB;
			default:
			{
				if (false)
				{
				}
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0130;
					case 1:
						if (!A_1)
						{
							num2 = 0;
							continue;
						}
						goto IL_00DB;
					case 2:
						if (!A_1)
						{
							num2 = 6;
							continue;
						}
						goto IL_00EA;
					case 3:
						num2 = 5;
						continue;
					case 4:
						switch (A_0)
						{
						case ChapterPageSeparator.Hyphen:
							goto IL_00A6;
						case ChapterPageSeparator.Period:
							goto IL_0108;
						case ChapterPageSeparator.Colon:
							goto IL_00F9;
						case ChapterPageSeparator.EmDash:
							num2 = 1;
							continue;
						case ChapterPageSeparator.EnDash:
							num2 = 2;
							continue;
						default:
							if (true)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 5:
						goto IL_00D9;
					case 6:
						goto IL_0095;
					}
					break;
				}
				break;
			}
			}
		}
		IL_0095:
		return ClipboardData.b("፵ᙷ坹\u187bώ\uf37f\uea81", num);
		IL_00A6:
		return ClipboardData.b("ṵŷ\u0a79ᑻ᭽\uee7f", num);
		IL_00D9:
		return "";
		IL_00DB:
		return ClipboardData.b("፵ᕷ㹹ᵻൽ\ue87f", num);
		IL_00EA:
		return ClipboardData.b("፵ᙷ㹹ᵻൽ\ue87f", num);
		IL_00F9:
		return ClipboardData.b("ᕵ\u1777ᙹ፻ၽ", num);
		IL_0108:
		return ClipboardData.b("ٵᵷࡹᕻᅽ\ue47f", num);
		IL_0130:
		return ClipboardData.b("፵ᕷ坹\u187bώ\uf37f\uea81", num);
	}

	// Token: 0x0600323C RID: 12860 RVA: 0x002E4F1C File Offset: 0x002E3F1C
	internal static LineNumberingRestartMode ᜄ(string A_0)
	{
		int num = 7;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 3;
				continue;
			case 1:
				if (!(A_0 == ClipboardData.b("\u036c੮\u0670⍲ᑴၶᱸ", num)))
				{
					num2 = 4;
					continue;
				}
				return LineNumberingRestartMode.RestartPage;
			case 2:
				goto IL_012F;
			case 3:
				if (!(A_0 == ClipboardData.b("\u036c੮\u0670\u2072\u1074ᑶ൸ቺቼᅾ", num)))
				{
					num2 = 8;
					continue;
				}
				return LineNumberingRestartMode.RestartSection;
			case 4:
				num2 = 11;
				continue;
			case 5:
				goto IL_009F;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009F;
				default:
					if (false)
					{
					}
					num2 = 12;
					continue;
				}
				break;
			case 8:
				num2 = 10;
				continue;
			case 9:
				num2 = 1;
				continue;
			case 10:
				if (!(A_0 == ClipboardData.b("\u036c੮\u0670干ٴቶ\u1a78\u0f7aᑼၾ\uef80", num)))
				{
					if (true)
					{
					}
					num2 = 5;
					continue;
				}
				return LineNumberingRestartMode.RestartSection;
			case 11:
				if (!(A_0 == ClipboardData.b("\u036c੮\u0670干մᙶṸṺ", num)))
				{
					num2 = 0;
					continue;
				}
				return LineNumberingRestartMode.RestartPage;
			case 12:
				if (!(A_0 == ClipboardData.b("\u0e6cnὰݲᱴ\u1976౸ᑺࡼ౾", num)))
				{
					num2 = 9;
					continue;
				}
				return LineNumberingRestartMode.Continuous;
			}
			if (A_0 != null)
			{
				num2 = 7;
				continue;
			}
			return LineNumberingRestartMode.RestartPage;
			IL_009F:
			num2 = 2;
		}
		return LineNumberingRestartMode.Continuous;
		IL_012F:
		return LineNumberingRestartMode.RestartPage;
	}

	// Token: 0x0600323D RID: 12861 RVA: 0x002E50C0 File Offset: 0x002E40C0
	internal static string ᜀ(LineNumberingRestartMode A_0, bool A_1)
	{
		int num = 16;
		for (;;)
		{
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!A_1)
					{
						num2 = 1;
						continue;
					}
					goto IL_008E;
				case 1:
					goto IL_006E;
				case 2:
					goto IL_010A;
				case 3:
					switch (A_0)
					{
					case LineNumberingRestartMode.RestartPage:
						goto IL_00C8;
					case LineNumberingRestartMode.RestartSection:
						if (true)
						{
						}
						num2 = 0;
						continue;
					case LineNumberingRestartMode.Continuous:
						goto IL_007F;
					default:
						num2 = 4;
						continue;
					}
					break;
				case 4:
					num2 = 6;
					continue;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C8;
					default:
						if (false)
						{
						}
						if (!A_1)
						{
							num2 = 2;
							continue;
						}
						goto IL_0070;
					}
					break;
				case 6:
					goto IL_00A8;
				}
				break;
				IL_00C8:
				num2 = 5;
			}
		}
		IL_006E:
		return ClipboardData.b("ᡵᵷ൹养ൽ\ue57f\ue181\uf083\uef85\ue787\ue489", num);
		IL_0070:
		return ClipboardData.b("ᡵᵷ൹ⱻώ\ue77f\ue781", num);
		IL_007F:
		return ClipboardData.b("ᕵ\u1777ᑹࡻ\u177d\uee7f\uf781\ueb83\uf385ﮇ", num);
		IL_008E:
		return ClipboardData.b("ᡵᵷ൹⽻᭽\ue37f\uf681\ued83\ue985\ue687", num);
		IL_00A8:
		return "";
		IL_010A:
		return ClipboardData.b("ᡵᵷ൹养\u0e7d\ue17f\ue581\ue183", num);
	}

	// Token: 0x0600323E RID: 12862 RVA: 0x002E51E0 File Offset: 0x002E41E0
	internal static PageBorderOffsetFrom ᜃ(string A_0)
	{
		int num = 1;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!(A_0 == ClipboardData.b("፦౨፪ᥬ", num)))
				{
					num2 = 1;
					continue;
				}
				return PageBorderOffsetFrom.Text;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0088;
				}
				if (false)
				{
				}
				num2 = 3;
				continue;
			case 2:
				goto IL_0088;
			case 3:
				goto IL_0051;
			case 4:
				if (!(A_0 == ClipboardData.b("ᝦࡨ౪\u086c", num)))
				{
					num2 = 2;
					continue;
				}
				return PageBorderOffsetFrom.PageEdge;
			case 5:
				if (true)
				{
				}
				num2 = 4;
				continue;
			}
			if (A_0 != null)
			{
				num2 = 5;
				continue;
			}
			return PageBorderOffsetFrom.PageEdge;
			IL_0088:
			num2 = 0;
		}
		return PageBorderOffsetFrom.PageEdge;
		IL_0051:
		return PageBorderOffsetFrom.PageEdge;
	}

	// Token: 0x0600323F RID: 12863 RVA: 0x002E52CC File Offset: 0x002E42CC
	internal static string ᜀ(PageBorderOffsetFrom A_0)
	{
		int num = 6;
		if (true)
		{
		}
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
					case PageBorderOffsetFrom.Text:
						goto IL_0047;
					case PageBorderOffsetFrom.PageEdge:
						goto IL_0056;
					default:
						num2 = 0;
						continue;
					}
					break;
				case 2:
					goto IL_006D;
				}
				break;
			}
		}
		IL_0047:
		return ClipboardData.b("ᡫ୭\u086fٱ", num);
		IL_0056:
		return ClipboardData.b("ᱫ\u0f6dᝯ\u1771", num);
		IL_006D:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0047;
		default:
			if (false)
			{
			}
			return "";
		}
	}

	// Token: 0x06003240 RID: 12864 RVA: 0x002E5374 File Offset: 0x002E4374
	internal static PageBordersApplyType ᜂ(string A_0)
	{
		int num = 14;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				int num3;
				if (spr᧓.\u17BE.TryGetValue(A_0, out num3))
				{
					num2 = 8;
					continue;
				}
				return PageBordersApplyType.AllPages;
			}
			case 1:
				goto IL_0060;
			case 2:
			{
				int num3;
				switch (num3)
				{
				case 0:
				case 1:
					return PageBordersApplyType.AllPages;
				case 2:
				case 3:
					return PageBordersApplyType.FirstPage;
				case 4:
				case 5:
					return PageBordersApplyType.AllExceptFirstPage;
				default:
					num2 = 4;
					continue;
				}
				break;
			}
			case 4:
				num2 = 1;
				continue;
			case 5:
				goto IL_0168;
			case 6:
				spr᧓.\u17BE = new Dictionary<string, int>(6)
				{
					{
						ClipboardData.b("ᕳ\u1a75ᑷ⩹ᵻ\u197d\ue57f\uf181", num),
						0
					},
					{
						ClipboardData.b("ᕳ\u1a75ᑷ坹౻ώ\ue77f\ue781\uf783", num),
						1
					},
					{
						ClipboardData.b("ታή\u0a77ॹࡻ\u2e7d\ue17f\ue581\ue183", num),
						2
					},
					{
						ClipboardData.b("ታή\u0a77ॹࡻ卽\uf07f\ue381\ue383\ue385", num),
						3
					},
					{
						ClipboardData.b("\u1a73\u1975౷㱹ᕻ౽\uf37f\uf681풃\ue785\uef87\uef89", num),
						4
					},
					{
						ClipboardData.b("\u1a73\u1975౷坹\u1a7b\u177d\uf27f\uf181\uf083ꮅ\uf887\ueb89\ueb8b\ueb8d", num),
						5
					}
				};
				num2 = 5;
				continue;
			case 7:
				num2 = 9;
				continue;
			case 8:
				num2 = 2;
				continue;
			case 9:
				if (spr᧓.\u17BE == null)
				{
					num2 = 6;
					continue;
				}
				goto IL_0168;
			}
			if (A_0 != null)
			{
				num2 = 7;
				continue;
			}
			return PageBordersApplyType.AllPages;
			IL_0168:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return PageBordersApplyType.FirstPage;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				num2 = 0;
				break;
			}
		}
		return PageBordersApplyType.AllPages;
		IL_0060:
		return PageBordersApplyType.AllPages;
	}

	// Token: 0x06003241 RID: 12865 RVA: 0x002E553C File Offset: 0x002E453C
	internal static string ᜀ(PageBordersApplyType A_0, bool A_1)
	{
		int num = 6;
		for (;;)
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00A3;
				case 1:
					switch (A_0)
					{
					case PageBordersApplyType.AllPages:
						num2 = 6;
						continue;
					case PageBordersApplyType.FirstPage:
						num2 = 8;
						continue;
					case PageBordersApplyType.AllExceptFirstPage:
						goto IL_005B;
					default:
						num2 = 4;
						continue;
					}
					break;
				case 2:
					goto IL_00E5;
				case 3:
					goto IL_0071;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005B;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 5:
					if (!A_1)
					{
						num2 = 3;
						continue;
					}
					goto IL_00F6;
				case 6:
					if (!A_1)
					{
						num2 = 0;
						continue;
					}
					goto IL_0105;
				case 7:
					goto IL_013C;
				case 8:
					if (!A_1)
					{
						num2 = 7;
						continue;
					}
					goto IL_00E7;
				}
				break;
				IL_005B:
				num2 = 5;
			}
		}
		IL_0071:
		if (true)
		{
		}
		return ClipboardData.b("ɫŭѯ影ታή\u0a77ॹࡻ卽\uf07f\ue381\ue383\ue385", num);
		IL_00A3:
		return ClipboardData.b("൫ɭᱯ影ѳ\u1775ίό\u0f7b", num);
		IL_00E5:
		return "";
		IL_00E7:
		return ClipboardData.b("੫ݭɯűs♵\u1977ᵹ\u197b", num);
		IL_00F6:
		return ClipboardData.b("ɫŭѯ㑱ᵳѵ୷\u0e79ⱻώ\ue77f\ue781", num);
		IL_0105:
		return ClipboardData.b("൫ɭᱯ≱ᕳᅵᵷॹ", num);
		IL_013C:
		return ClipboardData.b("੫ݭɯűs孵ࡷ᭹᭻᭽", num);
	}

	// Token: 0x06003242 RID: 12866 RVA: 0x002E5690 File Offset: 0x002E4690
	internal static PageOrientation ᜁ(string A_0)
	{
		int num = 0;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 1;
				continue;
			case 1:
				if (!(A_0 == ClipboardData.b("\u0a65१ѩ\u086bᵭ፯፱ѳ፵", num)))
				{
					num2 = 4;
					continue;
				}
				return PageOrientation.Landscape;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0080;
				default:
					if (false)
					{
					}
					num2 = 6;
					continue;
				}
				break;
			case 4:
				goto IL_0080;
			case 5:
				if (!(A_0 == ClipboardData.b("ᙥݧᡩᡫᱭᅯ\u1b71s", num)))
				{
					num2 = 2;
					continue;
				}
				return PageOrientation.Portrait;
			case 6:
				goto IL_0051;
			}
			if (A_0 != null)
			{
				num2 = 0;
				continue;
			}
			goto IL_00D4;
			IL_0080:
			num2 = 5;
		}
		return PageOrientation.Landscape;
		IL_0051:
		IL_00D4:
		if (true)
		{
		}
		return PageOrientation.Portrait;
	}

	// Token: 0x06003243 RID: 12867 RVA: 0x002E577C File Offset: 0x002E477C
	internal static string ᜀ(PageOrientation A_0)
	{
		int num = 8;
		for (;;)
		{
			if (true)
			{
			}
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
					case PageOrientation.Portrait:
						goto IL_004B;
					case (PageOrientation)1:
						goto IL_0099;
					case PageOrientation.Landscape:
						goto IL_005A;
					default:
						num2 = 0;
						continue;
					}
					break;
				case 2:
					goto IL_0071;
				}
				break;
			}
		}
		IL_004B:
		return ClipboardData.b("ṭὯqsѵ\u1977፹ࡻ", num);
		IL_005A:
		return ClipboardData.b("ɭᅯᱱ\u1073յ᭷᭹౻᭽", num);
		IL_0071:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_004B;
		default:
			if (false)
			{
			}
			break;
		}
		IL_0099:
		return "";
	}

	// Token: 0x06003244 RID: 12868 RVA: 0x002E5828 File Offset: 0x002E4828
	internal static SectionBreakType ᜀ(string A_0)
	{
		int num = 3;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
			{
				int num3;
				if (spr᧓.\u17BF.TryGetValue(A_0, out num3))
				{
					num2 = 7;
					continue;
				}
				return SectionBreakType.NewPage;
			}
			case 2:
				if (spr᧓.\u17BF == null)
				{
					num2 = 9;
					continue;
				}
				goto IL_01CF;
			case 3:
			{
				int num3;
				switch (num3)
				{
				case 0:
					return SectionBreakType.NoBreak;
				case 1:
				case 2:
					return SectionBreakType.EvenPage;
				case 3:
				case 4:
					return SectionBreakType.NewColumn;
				case 5:
				case 6:
					return SectionBreakType.NewPage;
				case 7:
				case 8:
					return SectionBreakType.Oddpage;
				default:
					num2 = 5;
					continue;
				}
				break;
			}
			case 4:
				goto IL_01CF;
			case 5:
				num2 = 6;
				continue;
			case 6:
				return SectionBreakType.NewPage;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0053;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 3;
					continue;
				}
				break;
			case 8:
				num2 = 2;
				continue;
			case 9:
				spr᧓.\u17BF = new Dictionary<string, int>(9)
				{
					{
						ClipboardData.b("੨Ѫ\u036c\u1b6eᡰᵲtᡶ౸ࡺ", num),
						0
					},
					{
						ClipboardData.b("౨ᵪ\u086cŮⅰቲቴቶ", num),
						1
					},
					{
						ClipboardData.b("౨ᵪ\u086cŮ屰Ͳᑴၶᱸ", num),
						2
					},
					{
						ClipboardData.b("ݨ\u0e6aᕬ\u1b6e㉰ᱲᥴɶᑸᕺ", num),
						3
					},
					{
						ClipboardData.b("ݨ\u0e6aᕬ\u1b6e屰\u1072\u1a74᭶౸ᙺ፼", num),
						4
					},
					{
						ClipboardData.b("ݨ\u0e6aᕬ\u1b6eⅰቲቴቶ", num),
						5
					},
					{
						ClipboardData.b("ݨ\u0e6aᕬ\u1b6e屰Ͳᑴၶᱸ", num),
						6
					},
					{
						ClipboardData.b("٨ཪ६㽮ၰᑲ\u1074", num),
						7
					},
					{
						ClipboardData.b("٨ཪ६䉮Űቲቴቶ", num),
						8
					}
				};
				num2 = 4;
				continue;
			}
			goto IL_004B;
			IL_0053:
			num2 = 8;
			continue;
			IL_004B:
			if (A_0 != null)
			{
				goto IL_0053;
			}
			return SectionBreakType.NewPage;
			IL_01CF:
			num2 = 1;
		}
		return SectionBreakType.NewColumn;
	}

	// Token: 0x06003245 RID: 12869 RVA: 0x002E5A40 File Offset: 0x002E4A40
	internal static string ᜀ(SectionBreakType A_0, bool A_1)
	{
		int num = 16;
		for (;;)
		{
			IL_003D:
			int num2 = 10;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00DF;
				case 1:
					goto IL_00C4;
				case 2:
					goto IL_01A3;
				case 3:
					goto IL_0154;
				case 4:
					goto IL_017B;
				case 5:
					if (true)
					{
					}
					num2 = 4;
					continue;
				case 6:
					if (!A_1)
					{
						num2 = 3;
						continue;
					}
					goto IL_00F0;
				case 7:
					if (!A_1)
					{
						num2 = 0;
						continue;
					}
					goto IL_00FF;
				case 8:
					if (!A_1)
					{
						num2 = 1;
						continue;
					}
					goto IL_0159;
				case 9:
					if (!A_1)
					{
						num2 = 2;
						continue;
					}
					goto IL_0099;
				case 10:
					switch (A_0)
					{
					case SectionBreakType.NoBreak:
						goto IL_00E1;
					case SectionBreakType.NewColumn:
						num2 = 9;
						continue;
					case SectionBreakType.NewPage:
						num2 = 6;
						continue;
					case SectionBreakType.EvenPage:
						num2 = 8;
						continue;
					case SectionBreakType.Oddpage:
						num2 = 7;
						continue;
					default:
						num2 = 5;
						continue;
					}
					break;
				}
				goto IL_003D;
			}
			IL_0154:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0084;
			}
		}
		IL_0084:
		if (false)
		{
		}
		return ClipboardData.b("ᡵᵷɹࡻ卽\uf07f\ue381\ue383\ue385", num);
		IL_0099:
		return ClipboardData.b("ᡵᵷɹࡻ㵽\uef7f\uee81\uf183\ueb85\ue687", num);
		IL_00C4:
		return ClipboardData.b("፵\u0e77όቻ卽\uf07f\ue381\ue383\ue385", num);
		IL_00DF:
		return ClipboardData.b("\u1975ᱷṹ养\u0e7d\ue17f\ue581\ue183", num);
		IL_00E1:
		return ClipboardData.b("ᕵ\u1777ᑹࡻ\u177d\uee7f\uf781\ueb83\uf385ﮇ", num);
		IL_00F0:
		return ClipboardData.b("ᡵᵷɹࡻ\u2e7d\ue17f\ue581\ue183", num);
		IL_00FF:
		return ClipboardData.b("\u1975ᱷṹⱻώ\ue77f\ue781", num);
		IL_0159:
		return ClipboardData.b("፵\u0e77όቻ\u2e7d\ue17f\ue581\ue183", num);
		IL_017B:
		return "";
		IL_01A3:
		return ClipboardData.b("ᡵᵷɹࡻ卽\ue37f\ued81\ue883\uf385\ue587\ue489", num);
	}
}
