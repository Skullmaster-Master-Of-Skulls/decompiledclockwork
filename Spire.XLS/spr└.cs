using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.PivotTables;
using Spire.Xls.Core.Spreadsheet.XmlReaders.Shapes;

// Token: 0x020003B1 RID: 945
internal class spr\u2514
{
	// Token: 0x06003965 RID: 14693 RVA: 0x00201DEC File Offset: 0x00200DEC
	public static void ᜍ(XmlWriter A_0, XlsPivotTable A_1)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 22;
			XlsWorksheet worksheet;
			for (;;)
			{
				string text;
				spr\u1A79 spr_u1A;
				switch (num2)
				{
				case 0:
					if (text.Length > 0)
					{
						num2 = 7;
						continue;
					}
					goto IL_081D;
				case 1:
					A_0.WriteAttributeString(RecordTableEnumerator.b("夹医刽\u083f❁╃≅ⵇ㡉ཋ⽍⁏♑㵓㥕㙗", num), spr_u1A.ᜧ());
					num2 = 32;
					continue;
				case 2:
					goto IL_0900;
				case 3:
					if (spr_u1A.ᜤ() == PivotPageAreaFieldsOrderType.OverThenDown)
					{
						num2 = 34;
						continue;
					}
					goto IL_07D7;
				case 4:
				{
					string text2;
					if (text2 != null)
					{
						num2 = 9;
						continue;
					}
					goto IL_0762;
				}
				case 5:
				{
					string text2;
					if (text2.Length > 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_0762;
				}
				case 6:
					if (spr_u1A.ᜁ())
					{
						num2 = 30;
						continue;
					}
					goto IL_0900;
				case 7:
					A_0.WriteAttributeString(RecordTableEnumerator.b("䠹医䤽\u083f❁╃≅ⵇ㡉ཋ⽍⁏♑㵓㥕㙗", num), spr_u1A.\u171E());
					num2 = 39;
					continue;
				case 8:
					goto IL_07D7;
				case 9:
					num2 = 5;
					continue;
				case 10:
					num2 = 0;
					continue;
				case 11:
				{
					if (worksheet.PreservePivotTables.Count > 0)
					{
						num2 = 24;
						continue;
					}
					spr_u1A = A_1.Options as spr\u1A79;
					A_0.WriteStartElement(RecordTableEnumerator.b("䨹唻䠽⼿㙁၃❅⩇♉⥋\u0a4d㕏㑑㵓㡕ㅗ⹙㕛ㅝ\u0e5f", num), RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻ൽ\uf07f\uf081\ue183\ue785\uec87黎\ue48b\ueb8d\uf58f\ue691煉歹랗ꢙ겛꺝隟趡즣장솧쒩", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("吹崻匽┿", num), A_1.Name);
					A_0.WriteAttributeString(RecordTableEnumerator.b("夹崻崽⠿❁\u0d43≅", num), (A_1.CacheIndex + 1).ToString());
					spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("嬹䰻丽ⰿ㭁\u0a43㍅╇⡉⥋㱍ᙏ㵑♓㭕㥗⹙⽛", num), spr_u1A.ᜨ(), true);
					spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("嬹䰻丽ⰿ㭁ك⥅㩇⹉⥋㱍ᙏ㵑♓㭕㥗⹙⽛", num), spr_u1A.ᜣ(), true);
					spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("嬹䰻丽ⰿ㭁Ƀ⥅♇㹉\u0a4b⅍≏㽑㕓≕⭗", num), spr_u1A.ᜢ(), true);
					spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("嬹䰻丽ⰿ㭁ᑃ❅㱇㹉⥋㱍㹏ᑑ㭓\u2455㕗㭙⡛ⵝ", num), spr_u1A.ᜉ(), true);
					spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("嬹䰻丽ⰿ㭁Ճ⩅ⅇⵉ≋⍍㕏㱑⁓ၕ㝗⡙ㅛ㽝ᑟᅡ", num), spr_u1A.\u1717(), true);
					spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("嬹䰻丽ⰿ㭁ፃ⽅ⱇ㹉\u244b\u064d㕏㭑㍓㹕ⱗ᱙㍛ⱝൟ\u0361\u1063ᕥ", num), spr_u1A.\u1719(), false);
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("夹医刽\u073fぁ╃⡅ⱇṉ⍋㩍ㅏ㹑❓", num), A_1.IsColumnGrand, true);
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䠹医䤽\u073fぁ╃⡅ⱇṉ⍋㩍ㅏ㹑❓", num), A_1.IsRowGrand, true);
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("尹唻嬽ⰿ♁ᑃ㑅ⅇ⑉㡋ᩍ㥏♑㡓㍕⭗", num), spr_u1A.ᜊ(), false);
					string text2 = spr_u1A.ᜧ();
					goto IL_02CA;
				}
				case 12:
					if (spr_u1A.ᜦ().Length > 0)
					{
						num2 = 33;
						continue;
					}
					goto IL_078E;
				case 13:
					goto IL_0640;
				case 14:
					spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("帹崻䨽ℿቁ⭃㕅ⅇ㹉╋⅍㹏", num), spr_u1A.\u171A());
					num2 = 35;
					continue;
				case 15:
					if (A_1 == null)
					{
						num2 = 17;
						continue;
					}
					worksheet = A_1.Worksheet;
					num2 = 11;
					continue;
				case 16:
					A_0.WriteAttributeString(RecordTableEnumerator.b("唹䤻䨽ⰿ⭁⩃⍅", num), RecordTableEnumerator.b("ହ", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("唹䤻䨽ⰿ⭁⩃⍅\u0c47⭉㡋⽍", num), RecordTableEnumerator.b("ହ", num));
					num2 = 28;
					continue;
				case 17:
					goto IL_096F;
				case 18:
					A_0.WriteAttributeString(RecordTableEnumerator.b("尹唻嬽ⰿ♁ࡃ⽅㭇㹉Ὃ⅍≏♑ᕓ╕㭗㽙㉛㩝य़ౡ\u0363", num), RecordTableEnumerator.b("ହ", num));
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02CA;
					default:
						if (false)
						{
						}
						num2 = 19;
						continue;
					}
					break;
				case 19:
					goto IL_06CD;
				case 20:
					if (spr_u1A.ᜐ() == PivotTableLayoutType.Outline)
					{
						num2 = 26;
						continue;
					}
					A_0.WriteAttributeString(RecordTableEnumerator.b("夹医匽〿⍁❃㉅", num), RecordTableEnumerator.b("ਹ", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("夹医匽〿⍁❃㉅\u0c47⭉㡋⽍", num), RecordTableEnumerator.b("ਹ", num));
					num2 = 25;
					continue;
				case 21:
					if (spr_u1A.\u171B().Length > 0)
					{
						num2 = 23;
						continue;
					}
					goto IL_0640;
				case 23:
					A_0.WriteAttributeString(RecordTableEnumerator.b("弹主䰽⼿ぁ\u0743❅㡇㹉╋⅍㹏", num), spr_u1A.\u171B());
					num2 = 13;
					continue;
				case 24:
					goto IL_0348;
				case 25:
					goto IL_097E;
				case 26:
					A_0.WriteAttributeString(RecordTableEnumerator.b("夹医匽〿⍁❃㉅", num), RecordTableEnumerator.b("ਹ", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("夹医匽〿⍁❃㉅\u0c47⭉㡋⽍", num), RecordTableEnumerator.b("ਹ", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("唹䤻䨽ⰿ⭁⩃⍅", num), RecordTableEnumerator.b("ହ", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("唹䤻䨽ⰿ⭁⩃⍅\u0c47⭉㡋⽍", num), RecordTableEnumerator.b("ହ", num));
					num2 = 40;
					continue;
				case 27:
					goto IL_00E2;
				case 28:
					goto IL_097E;
				case 29:
					if (spr_u1A.ᜐ() == PivotTableLayoutType.Compact)
					{
						num2 = 16;
						continue;
					}
					num2 = 20;
					continue;
				case 30:
					A_0.WriteAttributeString(RecordTableEnumerator.b("尹唻嬽ⰿ♁ࡃ⽅㭇㹉Ὃ⅍≏♑ᕓ╕㭗㽙㉛㩝य़ౡ\u0363", num), RecordTableEnumerator.b("ହ", num));
					if (true)
					{
					}
					num2 = 2;
					continue;
				case 31:
					if (text != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_081D;
				case 32:
					goto IL_0762;
				case 33:
					A_0.WriteAttributeString(RecordTableEnumerator.b("圹唻䴽㌿⭁⩃ⅅ\u0b47⭉㱋㩍㥏㵑㩓", num), spr_u1A.ᜦ());
					num2 = 37;
					continue;
				case 34:
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䨹崻夽┿\u0d41㉃⍅㩇ṉ\u244b⭍㹏ᙑ㭓⅕㙗", num), true, false);
					num2 = 8;
					continue;
				case 35:
					goto IL_034D;
				case 36:
					if (spr_u1A.\u171A() > 0)
					{
						num2 = 14;
						continue;
					}
					goto IL_034D;
				case 37:
					goto IL_078E;
				case 38:
					if (spr_u1A.ᜁ())
					{
						num2 = 18;
						continue;
					}
					goto IL_0A70;
				case 39:
					goto IL_081D;
				case 40:
					goto IL_097E;
				}
				if (A_0 == null)
				{
					num2 = 27;
					continue;
				}
				num2 = 15;
				continue;
				IL_02CA:
				num2 = 4;
				continue;
				IL_034D:
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("帹唻䴽ℿ⁁⡃⍅\u0e47⍉⥋≍㑏ṑ㵓╕ⱗ", num), !spr_u1A.\u1715(), false);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("弹堻圽㐿ف╃㉅⥇", num), spr_u1A.\u1713(), false);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("弹刻弽∿⹁⅃Ʌ㩇⍉⁋≍", num), A_1.EnableDrilldown, false);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("弹刻弽∿⹁⅃Eⅇ⽉⁋⩍O⁑㭓♕㵗⡙⡛㝝՟ᅡ", num), spr_u1A.\u1714(), false);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("弹刻弽∿⹁⅃ᅅⅇぉⵋ㱍㑏", num), A_1.EnableWizard, false);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("嬹伻䨽┿ぁⵃ㕅⍇ṉ⍋㩍ㅏ㹑❓", num), spr_u1A.\u1718(), false);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("圹夻䰽✿❁\u0d43㉅ⵇ❉", num), spr_u1A.ᜑ(), false);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("䤹吻儽㜿Ł╃⩅⭇\u0749⹋㱍⍏", num), spr_u1A.ᜀ(), false);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䤹吻儽㜿ف㙃⽅⑇♉", num), A_1.ShowDrillIndicators, true);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("伹伻嬽Ŀ㝁ぃ⥅\u0e47╉㹋⍍ㅏ♑⁓㽕㙗㵙", num), spr_u1A.ᜅ(), false);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("䤹吻儽㜿ف╃㉅⥇ṉ╋㹍⍏", num), spr_u1A.\u171D(), true);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("匹䠻嬽ⴿቁ㙃⽅♇㹉ᡋ❍\u244f㹑ㅓ╕", num), A_1.RepeatItemsOnEachPrintedPage, false);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("匹刻娽┿ⱁぃ", num), spr_u1A.ᜍ());
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䤹吻儽㜿\u0a41⅃❅ⱇ⽉㹋㵍", num), A_1.DisplayFieldCaptions, true);
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("䨹崻夽┿ᕁ㙃❅㡇", num), spr_u1A.ᜡ(), 0);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("圹䤻刽㐿⭁㑃⩅ⵇ\u0c49╋⭍㱏㙑ቓ㽕㑗⹙㥛ⱝ\u135f", num), spr_u1A.ᜌ(), true);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("崹主圽\u243fف㙃⥅㡇၉⍋⁍㕏⅑", num), spr_u1A.ᜥ(), false);
				num2 = 3;
				continue;
				IL_0640:
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䨹主嬽㌿❁㙃ぅⵇ\u0c49⍋㱍㵏㍑⁓≕ㅗ㑙㭛", num), spr_u1A.ᜋ(), true);
				num2 = 6;
				continue;
				IL_0762:
				text = spr_u1A.\u171E();
				num2 = 31;
				continue;
				IL_078E:
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("䤹吻儽㜿\u0741㙃㑅❇㡉", num), spr_u1A.ᜈ(), false);
				num2 = 21;
				continue;
				IL_07D7:
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("䤹吻儽㜿ཁⵃ㕅㭇⍉≋⥍灏", num), spr_u1A.ᜆ(), true);
				num2 = 12;
				continue;
				IL_081D:
				num2 = 29;
				continue;
				IL_0900:
				num2 = 38;
				continue;
				IL_097E:
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("夹主嬽ℿ㙁⅃≅ṇ⽉㹋㵍㥏㵑㩓", num), spr_u1A.\u1716());
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("伹䰻娽ℿ㙁⅃≅ṇ⽉㹋㵍㥏㵑㩓", num), spr_u1A.\u171C());
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("圹唻倽ሿ❁≃㑅ⵇ㥉\u244b⽍㉏㹑ㅓU㵗⡙⽛㝝ཟౡ", num), spr_u1A.\u1712());
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("夹䤻䴽㐿ⵁ⥃\u0a45ⅇ㥉㡋ᵍ㽏⁑⁓", num), spr_u1A.ᜇ(), true);
				A_0.WriteAttributeString(RecordTableEnumerator.b("帹崻䨽ℿŁ╃㙅㱇⍉⍋⁍", num), spr_u1A.ᜃ());
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("帹崻䨽ℿ\u0d41⩃ᑅ❇㵉㽋", num), A_1.ShowDataFieldInRow, false);
				num2 = 36;
			}
			IL_00E2:
			throw new ArgumentNullException(RecordTableEnumerator.b("䴹主圽㐿❁㙃", num));
			IL_0348:
			Stream stream = worksheet.PreservePivotTables[0];
			stream.Position = 0L;
			ShapeParser.WriteNodeFromStream(A_0, stream);
			worksheet.PreservePivotTables.RemoveAt(0);
			return;
			IL_06CD:
			goto IL_0A70;
			IL_096F:
			throw new ArgumentNullException(RecordTableEnumerator.b("䨹唻䠽⼿㙁၃❅⩇♉⥋", num));
			IL_0A70:
			spr\u2514.ᜂ(A_0, A_1);
			spr\u2514.ᜃ(A_0, A_1);
			spr\u2514.ᜆ(A_0, A_1);
			spr\u2514.ᜅ(A_0, A_1);
			spr\u2514.ᜈ(A_0, A_1);
			spr\u2514.ᜄ(A_0, A_1);
			spr\u2514.ᜋ(A_0, A_1);
			spr\u2514.ᜉ(A_0, A_1);
			spr\u2514.ᜌ(A_0, A_1);
			spr\u2514.ᜁ(A_0, A_1);
			spr\u2514.ᜇ(A_0, A_1);
			spr\u2514.ᜀ(A_0, A_1);
			spr\u2514.ᜊ(A_0, A_1);
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06003966 RID: 14694 RVA: 0x002028CC File Offset: 0x002018CC
	private static void ᜌ(XmlWriter A_0, XlsPivotTable A_1)
	{
		int num = 13;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00E1;
			case 2:
				goto IL_0063;
			case 3:
				return;
			case 4:
				goto IL_00D3;
			case 5:
				if (!A_1.PreservedElements.ContainsKey(RecordTableEnumerator.b("⁂ⵄ♆㭈㽊\u0b4c⁎⍐㹒㑔⍖⩘", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_00E3;
			}
			if (A_0 != null)
			{
				num2 = 4;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				num2 = 2;
				continue;
			}
			IL_00D3:
			if (A_1 == null)
			{
				num2 = 0;
			}
			else
			{
				num2 = 5;
			}
		}
		IL_0063:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑂㝄⹆㵈⹊㽌", num));
		IL_00E1:
		throw new ArgumentNullException(RecordTableEnumerator.b("㍂ⱄㅆ♈㽊᥌⹎㍐㽒ご", num));
		IL_00E3:
		Stream stream = A_1.PreservedElements[RecordTableEnumerator.b("⁂ⵄ♆㭈㽊\u0b4c⁎⍐㹒㑔⍖⩘", num)];
		stream.Position = 0L;
		ShapeParser.WriteNodeFromStream(A_0, stream);
	}

	// Token: 0x06003967 RID: 14695 RVA: 0x002029E8 File Offset: 0x002019E8
	private static void ᜋ(XmlWriter A_0, XlsPivotTable A_1)
	{
		int num = 18;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_00C8;
			case 2:
				goto IL_00DE;
			case 3:
				if (!A_1.PreservedElements.ContainsKey(RecordTableEnumerator.b("⹇╉㹋⍍ㅏ♑❓", num)))
				{
					num2 = 4;
					continue;
				}
				goto IL_00E0;
			case 4:
				return;
			case 5:
				goto IL_005B;
			}
			if (A_0 != null)
			{
				num2 = 1;
				continue;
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
				num2 = 5;
				continue;
			}
			IL_00C8:
			if (true)
			{
			}
			if (A_1 == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 3;
			}
		}
		IL_005B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㽇㡉╋㩍㕏⁑", num));
		IL_00DE:
		throw new ArgumentNullException(RecordTableEnumerator.b("㡇⍉㩋⅍\u244f\u0651㕓㑕㑗㽙", num));
		IL_00E0:
		Stream stream = A_1.PreservedElements[RecordTableEnumerator.b("⹇╉㹋⍍ㅏ♑❓", num)];
		stream.Position = 0L;
		ShapeParser.WriteNodeFromStream(A_0, stream);
	}

	// Token: 0x06003968 RID: 14696 RVA: 0x00202B00 File Offset: 0x00201B00
	private static void ᜊ(XmlWriter A_0, XlsPivotTable A_1)
	{
		int num = 5;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_00DE;
			case 2:
				goto IL_00C8;
			case 3:
				return;
			case 4:
				if (!A_1.PreservedElements.ContainsKey(RecordTableEnumerator.b("崺吼匾㕀♂㝄㑆", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_00E0;
			case 5:
				goto IL_0065;
			}
			if (A_0 != null)
			{
				num2 = 2;
				continue;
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
				num2 = 5;
				continue;
			}
			IL_00C8:
			if (true)
			{
			}
			if (A_1 == null)
			{
				num2 = 1;
			}
			else
			{
				num2 = 4;
			}
		}
		IL_0065:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰺似嘾㕀♂㝄", num));
		IL_00DE:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬺吼䤾⹀㝂ᅄ♆⭈❊⡌", num));
		IL_00E0:
		Stream stream = A_1.PreservedElements[RecordTableEnumerator.b("崺吼匾㕀♂㝄㑆", num)];
		stream.Position = 0L;
		ShapeParser.WriteNodeFromStream(A_0, stream);
	}

	// Token: 0x06003969 RID: 14697 RVA: 0x00202C18 File Offset: 0x00201C18
	private static void ᜉ(XmlWriter A_0, XlsPivotTable A_1)
	{
		int num = 6;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!A_1.PreservedElements.ContainsKey(RecordTableEnumerator.b("弻儽⸿♁ⵃ㉅ⅇ╉≋⽍㱏ᑑ㭓\u2455㕗㭙⡛ⵝ", num)))
				{
					num2 = 2;
					continue;
				}
				goto IL_00E0;
			case 1:
				goto IL_003F;
			case 2:
				return;
			case 4:
				if (A_1 == null)
				{
					num2 = 5;
					continue;
				}
				num2 = 0;
				continue;
			case 5:
				goto IL_00DE;
			}
			if (A_0 == null)
			{
				num2 = 1;
			}
			else
			{
				num2 = 4;
			}
		}
		IL_003F:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0094:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰻圽㘿ⵁぃቅ⥇⡉⁋⭍", num));
		default:
			if (false)
			{
			}
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䬻䰽⤿㙁⅃㑅", num));
		}
		return;
		IL_00DE:
		goto IL_0094;
		IL_00E0:
		Stream stream = A_1.PreservedElements[RecordTableEnumerator.b("弻儽⸿♁ⵃ㉅ⅇ╉≋⽍㱏ᑑ㭓\u2455㕗㭙⡛ⵝ", num)];
		stream.Position = 0L;
		ShapeParser.WriteNodeFromStream(A_0, stream);
	}

	// Token: 0x0600396A RID: 14698 RVA: 0x00202D30 File Offset: 0x00201D30
	private static void ᜈ(XmlWriter A_0, XlsPivotTable A_1)
	{
		int num = 0;
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = true;
				bool flag2 = false;
				int num2 = A_1.PageFields.Count;
				int num3 = 19;
				for (;;)
				{
					int num4;
					XlsPivotField xlsPivotField;
					XlsPivotField xlsPivotField2;
					int num5;
					switch (num3)
					{
					case 0:
						goto IL_0218;
					case 1:
						A_0.WriteEndElement();
						num3 = 15;
						continue;
					case 2:
						if (!flag)
						{
							num3 = 1;
							continue;
						}
						return;
					case 3:
						flag2 = true;
						num2 = A_1.PivotPageFields.Count;
						num3 = 0;
						continue;
					case 4:
						num3 = 24;
						continue;
					case 5:
						xlsPivotField = A_1.PivotPageFields[num4] as XlsPivotField;
						goto IL_02DF;
					case 6:
						goto IL_00C1;
					case 7:
						A_0.WriteStartElement(RecordTableEnumerator.b("䘵夷崹夻砽⤿❁⡃≅㭇", num));
						flag = false;
						num3 = 8;
						continue;
					case 8:
						goto IL_030B;
					case 9:
						A_0.WriteAttributeString(RecordTableEnumerator.b("張䰷弹儻", num), xlsPivotField2.ItemIndex.ToString());
						num3 = 6;
						continue;
					case 10:
						if (!flag2)
						{
							num3 = 21;
							continue;
						}
						num3 = 5;
						continue;
					case 11:
						num3 = 22;
						continue;
					case 12:
						if (xlsPivotField2.Axis == AxisTypes.Page)
						{
							goto IL_02FA;
						}
						goto IL_0258;
					case 13:
						num3 = 2;
						continue;
					case 14:
						goto IL_0144;
					case 15:
						return;
					case 16:
						if (xlsPivotField2.ItemIndex > -1)
						{
							num3 = 9;
							continue;
						}
						goto IL_00C1;
					case 17:
						goto IL_0144;
					case 18:
						goto IL_0258;
					case 19:
						if (A_1.Workbook.Version != ExcelVersion.Version97to2003)
						{
							num3 = 11;
							continue;
						}
						goto IL_0218;
					case 20:
						xlsPivotField = A_1.PivotFields[num4];
						goto IL_02DF;
					case 21:
						num3 = 20;
						continue;
					case 22:
						if (A_1.ᜀ(AxisTypes.Page).Count == A_1.PivotPageFields.Count)
						{
							num3 = 3;
							continue;
						}
						goto IL_0218;
					case 23:
						if (num4 < num5)
						{
							num3 = 10;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02FA;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num3 = 13;
							continue;
						}
						break;
					case 24:
						if (flag)
						{
							num3 = 7;
							continue;
						}
						goto IL_030B;
					}
					break;
					IL_00C1:
					A_0.WriteAttributeString(RecordTableEnumerator.b("帵儷弹主", num), RecordTableEnumerator.b("\u1b35ष", num));
					A_0.WriteEndElement();
					num3 = 18;
					continue;
					IL_0144:
					num3 = 23;
					continue;
					IL_0218:
					num4 = 0;
					num5 = num2;
					num3 = 17;
					continue;
					IL_0258:
					num4++;
					num3 = 14;
					continue;
					IL_02DF:
					xlsPivotField2 = xlsPivotField;
					num3 = 12;
					continue;
					IL_02FA:
					num3 = 4;
					continue;
					IL_030B:
					A_0.WriteStartElement(RecordTableEnumerator.b("䘵夷崹夻砽⤿❁⡃≅", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("倵吷帹", num), xlsPivotField2.FieldIndex.ToString());
					num3 = 16;
				}
			}
			return;
		}
	}

	// Token: 0x0600396B RID: 14699 RVA: 0x002030AC File Offset: 0x002020AC
	private static void ᜇ(XmlWriter A_0, XlsPivotTable A_1)
	{
		int num = 13;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				if (true)
				{
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("㍂ⱄㅆ♈㽊᥌⹎㍐㽒ごіⵘ≚ㅜ㩞⡠\u0d62\u0364ࡦ", num));
				PivotBuiltInStyles? builtInStyle = A_1.BuiltInStyle;
				num2 = 3;
				continue;
			}
			case 1:
				goto IL_011E;
			case 2:
				goto IL_00E4;
			case 3:
			{
				PivotBuiltInStyles? builtInStyle;
				if (builtInStyle != null)
				{
					num2 = 4;
					continue;
				}
				goto IL_0123;
			}
			case 4:
			{
				PivotBuiltInStyles? builtInStyle;
				A_0.WriteAttributeString(RecordTableEnumerator.b("ⵂ⑄⩆ⱈ", num), builtInStyle.ToString());
				num2 = 2;
				continue;
			}
			case 5:
				goto IL_0043;
			}
			if (A_0 == null)
			{
				num2 = 5;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_0043:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑂㝄⹆㵈⹊㽌", num));
		IL_00E4:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_011E:
			throw new ArgumentNullException(RecordTableEnumerator.b("㍂ⱄㅆ♈㽊᥌⹎㍐㽒ご", num));
		default:
			if (false)
			{
			}
			break;
		}
		IL_0123:
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("あⵄ⡆㹈᥊≌㡎ᥐ㙒㑔㍖㱘⥚⹜", num), A_1.ShowRowHeaderStyle, false);
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("あⵄ⡆㹈ࡊ≌⍎ᥐ㙒㑔㍖㱘⥚⹜", num), A_1.ShowColHeaderStyle, false);
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("あⵄ⡆㹈᥊≌㡎ɐ❒❔㹖⥘㹚⹜", num), A_1.ShowRowStripes, true);
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("あⵄ⡆㹈ࡊ≌⍎ɐ❒❔㹖⥘㹚⹜", num), A_1.ShowColStripes, true);
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("あⵄ⡆㹈\u074aⱌ㱎═ၒ㩔㭖ⱘ㙚㍜", num), A_1.ShowLastCol, false);
		A_0.WriteEndElement();
	}

	// Token: 0x0600396C RID: 14700 RVA: 0x0020326C File Offset: 0x0020226C
	private static void ᜆ(XmlWriter A_0, XlsPivotTable A_1)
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
		spr\u2514.ᜀ(A_0, A_1, AxisTypes.Row, RecordTableEnumerator.b("㭈⑊㩌\u094e㡐㙒㥔㍖⩘", num), RecordTableEnumerator.b("㭈⑊㩌\u064e═㙒㡔\u2456", num), A_1.ShowDataFieldInRow);
	}

	// Token: 0x0600396D RID: 14701 RVA: 0x002032DC File Offset: 0x002022DC
	private static void ᜅ(XmlWriter A_0, XlsPivotTable A_1)
	{
		int num = 11;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u2514.ᜀ(A_0, A_1, AxisTypes.Column, RecordTableEnumerator.b("≀ⱂ⥄ņ⁈⹊⅌⭎≐", num), RecordTableEnumerator.b("≀ⱂ⥄ๆ㵈⹊⁌㱎", num), !A_1.ShowDataFieldInRow);
	}

	// Token: 0x0600396E RID: 14702 RVA: 0x00203350 File Offset: 0x00202350
	private static void ᜀ(XmlWriter A_0, XlsPivotTable A_1, AxisTypes A_2, string A_3, string A_4, bool A_5)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 23;
			for (;;)
			{
				List<int> list2;
				int count2;
				switch (num2)
				{
				case 0:
					goto IL_0159;
				case 1:
				{
					int num3;
					int count;
					if (num3 >= count)
					{
						num2 = 24;
						continue;
					}
					List<XlsPivotField> list;
					PivotField pivotField = (PivotField)list[num3];
					PivotTableFields pivotFields;
					list2.Add(pivotFields.IndexOf(pivotField));
					num3++;
					num2 = 2;
					continue;
				}
				case 2:
					goto IL_01A9;
				case 3:
					num2 = 22;
					continue;
				case 4:
				{
					PivotDataFields dataFields;
					if (dataFields.Count > 1)
					{
						num2 = 7;
						continue;
					}
					goto IL_03D6;
				}
				case 5:
					goto IL_03D6;
				case 6:
					if (count2 > 0)
					{
						num2 = 18;
						continue;
					}
					return;
				case 7:
					list2.Add(-2);
					num2 = 5;
					continue;
				case 8:
				{
					try
					{
						num2 = 4;
						for (;;)
						{
							switch (num2)
							{
							case 1:
								goto IL_03C3;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									continue;
								default:
									if (false)
									{
									}
									num2 = 1;
									continue;
								}
								break;
							case 3:
							{
								List<IPivotField>.Enumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num2 = 2;
									continue;
								}
								XlsPivotField xlsPivotField = (XlsPivotField)enumerator.Current;
								PivotTableFields pivotFields;
								list2.Add(pivotFields.IndexOf(xlsPivotField as PivotField));
								num2 = 0;
								continue;
							}
							}
							IL_037E:
							num2 = 3;
							continue;
							goto IL_037E;
						}
						IL_03C3:
						goto IL_0136;
					}
					finally
					{
						List<IPivotField>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					goto IL_03D6;
					IL_0136:
					int[] array;
					spr\u2514.ᜀ(list2, array);
					num2 = 17;
					continue;
				}
				case 9:
					if (list2.Count > 0)
					{
						num2 = 27;
						continue;
					}
					goto IL_02F5;
				case 10:
					goto IL_01A9;
				case 11:
					goto IL_00AB;
				case 12:
					if (A_3 == RecordTableEnumerator.b("䠹医䤽ؿ⭁⅃⩅ⱇ㥉", num))
					{
						num2 = 3;
						continue;
					}
					goto IL_02F5;
				case 13:
				{
					PivotDataFields dataFields = A_1.DataFields;
					num2 = 4;
					continue;
				}
				case 14:
				{
					if (A_1 == null)
					{
						num2 = 26;
						continue;
					}
					list2 = new List<int>();
					PivotTableFields pivotFields = A_1.PivotFields;
					List<XlsPivotField> list = A_1.ᜀ(A_2);
					int num3 = 0;
					int count = list.Count;
					num2 = 10;
					continue;
				}
				case 15:
					goto IL_0240;
				case 16:
					goto IL_0159;
				case 17:
					goto IL_02F5;
				case 18:
				{
					if (true)
					{
					}
					A_0.WriteStartElement(A_3);
					int num4 = 0;
					num2 = 0;
					continue;
				}
				case 19:
					if (A_5)
					{
						num2 = 13;
						continue;
					}
					goto IL_03D6;
				case 20:
				{
					int num4;
					if (num4 >= count2)
					{
						num2 = 21;
						continue;
					}
					int num5 = list2[num4];
					A_0.WriteStartElement(RecordTableEnumerator.b("尹唻嬽ⰿ♁", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("䈹", num), num5.ToString());
					A_0.WriteEndElement();
					num4++;
					num2 = 16;
					continue;
				}
				case 21:
					A_0.WriteEndElement();
					spr\u2514.ᜀ(A_0, list2, A_4, A_1);
					num2 = 15;
					continue;
				case 22:
					if (A_1.Workbook.Version != ExcelVersion.Version97to2003)
					{
						num2 = 25;
						continue;
					}
					goto IL_02F5;
				case 24:
					num2 = 19;
					continue;
				case 25:
					num2 = 9;
					continue;
				case 26:
					goto IL_042A;
				case 27:
				{
					int[] array = new int[list2.Count];
					list2.CopyTo(array, 0);
					list2.Clear();
					List<IPivotField>.Enumerator enumerator = A_1.PivotRowFields.GetEnumerator();
					num2 = 8;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 11;
					continue;
				}
				num2 = 14;
				continue;
				IL_0159:
				num2 = 20;
				continue;
				IL_01A9:
				num2 = 1;
				continue;
				IL_02F5:
				count2 = list2.Count;
				num2 = 6;
				continue;
				IL_03D6:
				num2 = 12;
			}
			IL_00AB:
			throw new ArgumentNullException(RecordTableEnumerator.b("䴹主圽㐿❁㙃", num));
			IL_0240:
			return;
			IL_042A:
			throw new ArgumentNullException(RecordTableEnumerator.b("䨹唻䠽⼿㙁၃❅⩇♉⥋", num));
		}
		}
	}

	// Token: 0x0600396F RID: 14703 RVA: 0x002037D8 File Offset: 0x002027D8
	private static void ᜀ(List<int> A_0, int[] A_1)
	{
		int num = 2;
		for (;;)
		{
			if (true)
			{
			}
			int num2;
			switch (num)
			{
			case 0:
				goto IL_0100;
			case 1:
				A_0.Add(-2);
				num = 13;
				continue;
			case 3:
				if (A_1[num2] == -2)
				{
					num = 1;
					continue;
				}
				goto IL_00C2;
			case 4:
				return;
			case 5:
				if (A_1.Length != 0)
				{
					num = 7;
					continue;
				}
				goto IL_0093;
			case 6:
				if (num2 >= A_1.Length)
				{
					num = 11;
					continue;
				}
				num = 3;
				continue;
			case 7:
				A_0.AddRange(A_1);
				num = 8;
				continue;
			case 8:
				goto IL_0093;
			case 9:
				if (A_0.Count == 0)
				{
					num = 10;
					continue;
				}
				goto IL_0093;
			case 10:
				num = 5;
				continue;
			case 11:
				return;
			case 12:
				goto IL_0100;
			case 13:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0093;
				default:
					if (false)
					{
					}
					goto IL_00C2;
				}
				break;
			}
			if (A_0.Count == A_1.Length)
			{
				num = 4;
				continue;
			}
			num = 9;
			continue;
			IL_0093:
			num2 = 0;
			num = 12;
			continue;
			IL_00C2:
			num2++;
			num = 0;
			continue;
			IL_0100:
			num = 6;
		}
	}

	// Token: 0x06003970 RID: 14704 RVA: 0x0020393C File Offset: 0x0020293C
	private static void ᜀ(XmlWriter A_0, List<int> A_1, string A_2, XlsPivotTable A_3)
	{
		int num = 3;
		int num2 = 4;
		for (;;)
		{
			int num3;
			int count;
			switch (num2)
			{
			case 0:
				goto IL_0175;
			case 1:
				num2 = 12;
				continue;
			case 2:
				if (num3 >= count)
				{
					num2 = 7;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("倸", num));
				A_0.WriteStartElement(RecordTableEnumerator.b("䄸", num));
				A_0.WriteEndElement();
				A_0.WriteEndElement();
				num3++;
				goto IL_0103;
			case 3:
				goto IL_0170;
			case 5:
				if (A_1 == null)
				{
					num2 = 11;
					continue;
				}
				num2 = 8;
				continue;
			case 6:
				if (A_2 == RecordTableEnumerator.b("䬸吺䨼瘾㕀♂⡄㑆", num))
				{
					num2 = 1;
					continue;
				}
				goto IL_01D8;
			case 7:
				goto IL_019C;
			case 8:
				if (A_2 == RecordTableEnumerator.b("娸吺儼瘾㕀♂⡄㑆", num))
				{
					num2 = 9;
					continue;
				}
				goto IL_0086;
			case 9:
				num2 = 10;
				continue;
			case 10:
				if (A_3.ColumnItemsStream != null)
				{
					num2 = 14;
					continue;
				}
				goto IL_0086;
			case 11:
				goto IL_0134;
			case 12:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0103;
				default:
					if (false)
					{
					}
					if (A_3.RowItemsStream != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_01D8;
				}
				break;
			case 13:
				if (true)
				{
				}
				goto IL_0175;
			case 14:
				goto IL_01C2;
			case 15:
				goto IL_0067;
			}
			if (A_0 == null)
			{
				num2 = 15;
				continue;
			}
			num2 = 5;
			continue;
			IL_0086:
			num2 = 6;
			continue;
			IL_0103:
			num2 = 13;
			continue;
			IL_0175:
			num2 = 2;
			continue;
			IL_01D8:
			A_0.WriteStartElement(A_2);
			num3 = 0;
			count = A_1.Count;
			num2 = 0;
		}
		IL_0067:
		throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
		IL_0134:
		throw new ArgumentNullException(RecordTableEnumerator.b("唸䠺䤼社⡀♂⥄⍆㩈", num));
		IL_0170:
		A_3.RowItemsStream.Position = 0L;
		ShapeParser.WriteNodeFromStream(A_0, A_3.RowItemsStream);
		return;
		IL_019C:
		A_0.WriteEndElement();
		return;
		IL_01C2:
		A_3.ColumnItemsStream.Position = 0L;
		ShapeParser.WriteNodeFromStream(A_0, A_3.ColumnItemsStream);
	}

	// Token: 0x06003971 RID: 14705 RVA: 0x00203B94 File Offset: 0x00202B94
	private static void ᜄ(XmlWriter A_0, XlsPivotTable A_1)
	{
		int num = 10;
		switch (0)
		{
		default:
			for (;;)
			{
				new List<int>();
				List<XlsPivotField> list = new List<XlsPivotField>();
				int num2 = 0;
				int num3 = 36;
				for (;;)
				{
					int num4;
					int num7;
					string text;
					int num8;
					switch (num3)
					{
					case 0:
						if (A_1.DataFields[num4].ShowDataAs != PivotFieldFormatType.Normal)
						{
							num3 = 31;
							continue;
						}
						goto IL_0489;
					case 1:
						goto IL_0592;
					case 2:
					{
						int num5;
						if (num5 > 1)
						{
							num3 = 16;
							continue;
						}
						goto IL_0592;
					}
					case 3:
					{
						if (num2 >= A_1.PivotFields.Count)
						{
							num3 = 8;
							continue;
						}
						int num5 = 0;
						num3 = 29;
						continue;
					}
					case 4:
					{
						XlsPivotField xlsPivotField;
						if (xlsPivotField.Name != A_1.DataFields[num4].Name)
						{
							num3 = 30;
							continue;
						}
						goto IL_00D6;
					}
					case 5:
						A_0.WriteStartElement(RecordTableEnumerator.b("┿㩁ぃ\u0a45㭇㹉", num));
						A_0.WriteStartElement(RecordTableEnumerator.b("┿㩁ぃ", num), RecordTableEnumerator.b("⠿㙁ぃ㙅片敉捋㵍㍏㩑ㅓ㭕㥗⥙牛㍝य़šᙣ॥᭧թ੫\u1a6d幯ᅱ\u1b73᭵坷ᕹ\u1a7b\u187d\ue97f\ue181\ue183ꦅﮇ憎ﺋ\ueb8d\uf18f\uf691\ue793ﺕﶗﾙ\ue89b\uf39d첟趡隣隥颧鎩莫鞭龯\udfb1햳\udfb5횷", num));
						A_0.WriteAttributeString(RecordTableEnumerator.b("㔿ぁⵃ", num), RecordTableEnumerator.b("㬿\u0741畃獅\u0947祉穋\u0b4d恏网浓慕橗扙煛橝՟孡嵣䭥⥧剩啫Ɑ嵯䅱㉳䅵䩷䍹䵻㱽끿쒁솃낅낇\uf789", num));
						A_0.WriteStartElement(RecordTableEnumerator.b("㠿獁灃", num), RecordTableEnumerator.b("\u243f⍁ぃ❅\u0e47⍉⥋≍㑏⅑", num), RecordTableEnumerator.b("⠿㙁ぃ㙅片敉捋㵍㍏㩑ㅓ㭕㥗⥙牛㍝य़šᙣ॥᭧թ੫\u1a6d幯ᅱ\u1b73᭵坷ᕹ\u1a7b\u187d\ue97f\ue181\ue183ꦅﮇ憎ﺋ\ueb8d\uf18f\uf691\ue793ﺕﶗﾙ\ue89b\uf39d첟趡隣隥颧鎩莫鞭龯\udfb1햳\udfb5횷", num));
						A_0.WriteAttributeString(RecordTableEnumerator.b("〿⭁㉃⥅㱇᥉\u244b⅍❏ፑ❓", num), A_1.DataFields[num4].ᜀ(A_1.DataFields[num4].ShowDataAs));
						A_0.WriteEndElement();
						A_0.WriteEndElement();
						A_0.WriteEndElement();
						num3 = 23;
						continue;
					case 6:
						if (!A_1.DataFields[num4].ᜂ())
						{
							num3 = 24;
							continue;
						}
						goto IL_0489;
					case 7:
					{
						int num5;
						int num6;
						if (num6 >= num5)
						{
							num3 = 1;
							continue;
						}
						list.Add(A_1.PivotFields[num2]);
						num6++;
						num3 = 18;
						continue;
					}
					case 8:
					{
						int count = list.Count;
						num3 = 27;
						continue;
					}
					case 9:
						goto IL_01A1;
					case 10:
						num3 = 2;
						continue;
					case 11:
						goto IL_0313;
					case 12:
						if (A_1.DataFields[num4].ᜂ())
						{
							num3 = 5;
							continue;
						}
						goto IL_0391;
					case 13:
						goto IL_0363;
					case 14:
						goto IL_0313;
					case 15:
						list.Add(A_1.PivotFields[num2]);
						num7 = 0;
						num3 = 13;
						continue;
					case 16:
					{
						int num6 = 1;
						num3 = 17;
						continue;
					}
					case 17:
						goto IL_05A7;
					case 18:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_011F;
						default:
							if (false)
							{
							}
							goto IL_05A7;
						}
						break;
					case 19:
						goto IL_0363;
					case 20:
						goto IL_0489;
					case 21:
						if (A_1.DataFields[num7].Field.CacheField.Index == num2)
						{
							num3 = 34;
							continue;
						}
						goto IL_01A1;
					case 22:
					{
						int count;
						if (num4 >= count)
						{
							num3 = 33;
							continue;
						}
						A_0.WriteStartElement(RecordTableEnumerator.b("\u243f⍁ぃ❅\u0e47⍉⥋≍㑏", num));
						XlsPivotField xlsPivotField = list[num4];
						text = xlsPivotField.Name;
						num8 = xlsPivotField.CacheField.Index;
						num3 = 4;
						continue;
					}
					case 23:
						goto IL_0391;
					case 24:
						if (true)
						{
						}
						A_0.WriteAttributeString(RecordTableEnumerator.b("㌿⩁⭃ㅅ\u0c47⭉㡋⽍ᅏ⅑", num), A_1.DataFields[num4].ᜀ(A_1.DataFields[num4].ShowDataAs));
						num3 = 20;
						continue;
					case 25:
						if (num7 >= A_1.DataFields.Count)
						{
							num3 = 10;
							continue;
						}
						num3 = 21;
						continue;
					case 26:
						goto IL_0663;
					case 27:
					{
						int count;
						if (count > 0)
						{
							num3 = 32;
							continue;
						}
						return;
					}
					case 28:
						return;
					case 29:
						if (A_1.PivotFields[num2].DataField)
						{
							num3 = 15;
							continue;
						}
						goto IL_0592;
					case 30:
						text = A_1.DataFields[num4].Name;
						num8 = A_1.DataFields[num4].Field.CacheField.Index;
						num3 = 35;
						continue;
					case 31:
						num3 = 6;
						continue;
					case 32:
					{
						A_0.WriteStartElement(RecordTableEnumerator.b("\u243f⍁ぃ❅\u0e47⍉⥋≍㑏⅑", num));
						int count;
						A_0.WriteAttributeString(RecordTableEnumerator.b("⌿ⵁㅃ⡅㱇", num), count.ToString());
						num4 = 0;
						num3 = 14;
						continue;
					}
					case 33:
						A_0.WriteEndElement();
						num3 = 28;
						continue;
					case 34:
					{
						int num5;
						num5++;
						num3 = 9;
						continue;
					}
					case 35:
						goto IL_00D6;
					case 36:
						goto IL_0663;
					}
					break;
					IL_011F:
					num3 = 0;
					continue;
					IL_00D6:
					A_0.WriteAttributeString(RecordTableEnumerator.b("⸿⍁⥃⍅", num), text);
					A_0.WriteAttributeString(RecordTableEnumerator.b("☿⹁⁃", num), num8.ToString());
					spr\u2514.ᜂ(A_0, A_1.DataFields[num4].Subtotal);
					goto IL_011F;
					IL_01A1:
					num7++;
					num3 = 19;
					continue;
					IL_0313:
					num3 = 22;
					continue;
					IL_0363:
					num3 = 25;
					continue;
					IL_0391:
					A_0.WriteEndElement();
					num4++;
					num3 = 11;
					continue;
					IL_0489:
					A_0.WriteAttributeString(RecordTableEnumerator.b("∿⍁㝃⍅\u0e47⍉⥋≍㑏", num), A_1.DataFields[num4].BaseField.ToString());
					A_0.WriteAttributeString(RecordTableEnumerator.b("∿⍁㝃⍅Ň㹉⥋⍍", num), A_1.DataFields[num4].BaseItem.ToString());
					A_0.WriteAttributeString(RecordTableEnumerator.b("⸿㝁⥃E╇㹉Ջ⩍", num), A_1.DataFields[num4].Field.NumberFormatIndex.ToString());
					num3 = 12;
					continue;
					IL_0592:
					num2++;
					num3 = 26;
					continue;
					IL_05A7:
					num3 = 7;
					continue;
					IL_0663:
					num3 = 3;
				}
			}
			return;
		}
	}

	// Token: 0x06003972 RID: 14706 RVA: 0x0020427C File Offset: 0x0020327C
	internal static void ᜂ(XmlWriter A_0, SubtotalTypes A_1)
	{
		int num = 7;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 3;
				continue;
			case 1:
				A_0.WriteAttributeString(RecordTableEnumerator.b("丼䨾⍀㝂⩄㍆⡈❊", num), ((PivotSubtotalTypes2007)A_1).ToString());
				num2 = 2;
				continue;
			case 2:
				return;
			case 3:
				if (A_1 == SubtotalTypes.None)
				{
					return;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0031;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			}
			goto IL_002D;
			IL_0031:
			if (true)
			{
			}
			num2 = 0;
			continue;
			IL_002D:
			if (A_1 != SubtotalTypes.Default)
			{
				goto IL_0031;
			}
			break;
		}
	}

	// Token: 0x06003973 RID: 14707 RVA: 0x00204338 File Offset: 0x00203338
	private static List<XlsPivotField> ᜃ(XmlWriter A_0, XlsPivotTable A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 9;
			List<XlsPivotField> list;
			for (;;)
			{
				int num3;
				XlsPivotField xlsPivotField;
				switch (num2)
				{
				case 0:
				{
					int count;
					if (num3 >= count)
					{
						num2 = 1;
						continue;
					}
					PivotTableFields pivotFields;
					xlsPivotField = pivotFields[num3];
					num2 = 4;
					continue;
				}
				case 1:
					goto IL_00F1;
				case 2:
					goto IL_00CB;
				case 3:
					goto IL_010A;
				case 4:
					if (xlsPivotField.Axis == AxisTypes.Page)
					{
						num2 = 5;
						continue;
					}
					goto IL_010A;
				case 5:
					list.Add(xlsPivotField);
					num2 = 3;
					continue;
				case 6:
					goto IL_0061;
				case 7:
					if (A_1 == null)
					{
						num2 = 8;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
					{
						if (false)
						{
						}
						A_0.WriteStartElement(RecordTableEnumerator.b("㙅ⅇ㱉⍋㩍ᙏ㭑ㅓ㩕㱗⥙", num));
						PivotTableFields pivotFields = A_1.PivotFields;
						list = new List<XlsPivotField>();
						num3 = 0;
						int count = pivotFields.Count;
						num2 = 2;
						continue;
					}
					}
					break;
				case 8:
					goto IL_00C6;
				case 10:
					goto IL_00CB;
				}
				if (A_0 == null)
				{
					num2 = 6;
					continue;
				}
				if (true)
				{
				}
				num2 = 7;
				continue;
				IL_00CB:
				num2 = 0;
				continue;
				IL_010A:
				spr\u2514.ᜀ(A_0, xlsPivotField, A_1);
				num3++;
				num2 = 10;
			}
			IL_0061:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
			IL_00C6:
			throw new ArgumentNullException(RecordTableEnumerator.b("㙅ⅇ㱉⍋㩍я㍑㙓㩕㵗", num));
			IL_00F1:
			A_0.WriteEndElement();
			return list;
		}
		}
	}

	// Token: 0x06003974 RID: 14708 RVA: 0x002044DC File Offset: 0x002034DC
	private static void ᜀ(XmlWriter A_0, XlsPivotField A_1, XlsPivotTable A_2)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 15;
			for (;;)
			{
				AxisTypes axis;
				string caption;
				PivotTableLayoutType rowLayout;
				PivotFieldSortType? sortType;
				switch (num2)
				{
				case 0:
					if (axis != AxisTypes.Data)
					{
						num2 = 38;
						continue;
					}
					goto IL_0437;
				case 1:
					if (caption != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_0167;
				case 2:
					goto IL_0112;
				case 3:
					spr\u2514.ᜂ(A_0, A_1);
					num2 = 35;
					continue;
				case 4:
					if (A_1 == null)
					{
						num2 = 5;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("䬺吼䤾⹀㝂\u0344⹆ⱈ❊⥌", num));
					num2 = 37;
					continue;
				case 5:
					goto IL_0519;
				case 6:
					goto IL_0112;
				case 7:
					num2 = 0;
					continue;
				case 8:
					num2 = 34;
					continue;
				case 9:
					goto IL_0437;
				case 10:
					goto IL_0572;
				case 11:
					goto IL_0167;
				case 12:
					if (axis != AxisTypes.None)
					{
						num2 = 7;
						continue;
					}
					goto IL_0437;
				case 13:
					A_0.WriteAttributeString(RecordTableEnumerator.b("为匼嘾\u3040㙂⁄\u0a46ⱈ♊⽌⩎⍐\u0352❔㡖⥘㹚⽜⭞ᡠ", num), caption);
					num2 = 11;
					continue;
				case 14:
					A_0.WriteAttributeString(RecordTableEnumerator.b("䠺䠼崾㕀ⱂㅄ♆╈ࡊⱌ㽎═㩒㩔㥖", num), A_1.SubtotalCaption);
					num2 = 32;
					continue;
				case 16:
					goto IL_00EB;
				case 17:
					if (axis != AxisTypes.Data)
					{
						num2 = 26;
						continue;
					}
					goto IL_07A8;
				case 18:
					A_0.WriteAttributeString(RecordTableEnumerator.b("䠺䠼崾㕀ⱂㅄ♆╈Ὂ≌㽎", num), RecordTableEnumerator.b("\u0b3a", num));
					num2 = 10;
					continue;
				case 19:
					goto IL_02D5;
				case 20:
					if (A_1.DataField)
					{
						num2 = 3;
						continue;
					}
					goto IL_051E;
				case 21:
					A_0.WriteAttributeString(RecordTableEnumerator.b("䠺刼䴾㕀ᝂ㱄㝆ⱈ", num), A_1.SortType.ToString().ToLower());
					num2 = 16;
					continue;
				case 22:
					if (!string.IsNullOrEmpty(A_1.SubtotalCaption))
					{
						num2 = 14;
						continue;
					}
					goto IL_04D1;
				case 23:
					if (axis != AxisTypes.None)
					{
						num2 = 31;
						continue;
					}
					goto IL_07A8;
				case 24:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D2;
					default:
						if (false)
						{
						}
						A_0.WriteAttributeString(RecordTableEnumerator.b("堺刼刾ㅀ≂♄㍆", num), RecordTableEnumerator.b("\u0b3a", num));
						num2 = 6;
						continue;
					}
					break;
				case 25:
					A_0.WriteAttributeString(RecordTableEnumerator.b("吺䠼䬾ⵀ⩂⭄≆", num), RecordTableEnumerator.b("\u0b3a", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("堺刼刾ㅀ≂♄㍆", num), RecordTableEnumerator.b("\u0b3a", num));
					num2 = 2;
					continue;
				case 26:
					num2 = 23;
					continue;
				case 27:
					if (rowLayout == PivotTableLayoutType.Outline)
					{
						num2 = 24;
						continue;
					}
					num2 = 30;
					continue;
				case 28:
					goto IL_00E6;
				case 29:
					if (!A_1.SubtotalTop)
					{
						num2 = 18;
						continue;
					}
					goto IL_0572;
				case 30:
					if (rowLayout == PivotTableLayoutType.Tabular)
					{
						num2 = 25;
						continue;
					}
					goto IL_0112;
				case 31:
					spr\u2514.ᜁ(A_0, A_1);
					num2 = 19;
					continue;
				case 32:
					goto IL_04D1;
				case 33:
					A_0.WriteAttributeString(RecordTableEnumerator.b("唺尼刾⑀", num), A_1.Name);
					num2 = 36;
					continue;
				case 34:
					if (caption.Length > 0)
					{
						num2 = 13;
						continue;
					}
					goto IL_0167;
				case 35:
					goto IL_051E;
				case 36:
					goto IL_013A;
				case 37:
					if (A_1.Name != A_1.CacheField.Name)
					{
						num2 = 33;
						continue;
					}
					goto IL_013A;
				case 38:
				{
					PivotAxisTypes2007 pivotAxisTypes = (PivotAxisTypes2007)axis;
					A_0.WriteAttributeString(RecordTableEnumerator.b("娺䔼嘾㉀", num), pivotAxisTypes.ToString());
					num2 = 9;
					continue;
				}
				case 39:
					if (sortType != null)
					{
						num2 = 21;
						continue;
					}
					goto IL_00EB;
				}
				goto IL_00CC;
				IL_00D2:
				if (true)
				{
				}
				num2 = 28;
				continue;
				IL_00CC:
				if (A_0 == null)
				{
					goto IL_00D2;
				}
				num2 = 4;
				continue;
				IL_00EB:
				caption = A_1.Caption;
				num2 = 1;
				continue;
				IL_0112:
				num2 = 29;
				continue;
				IL_013A:
				num2 = 22;
				continue;
				IL_0167:
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("唺䠼刾\u0740⹂ㅄๆⵈ", num), A_1.NumberFormatIndex, 0);
				num2 = 20;
				continue;
				IL_0437:
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("娺䠼䬾⹀၂ⵄ⡆㹈", num), A_1.IsAutoShow, false);
				rowLayout = A_2.Options.RowLayout;
				num2 = 27;
				continue;
				IL_04D1:
				axis = A_1.Axis;
				num2 = 12;
				continue;
				IL_051E:
				spr\u2514.ᜁ(A_0, A_1.Subtotals);
				num2 = 17;
				continue;
				IL_0572:
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("强似帾♀\u0c42⍄ⅆ", num), A_1.CanDragOff, true);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("强似帾♀ᝂ⩄ц♈❊", num), A_1.CanDragToColumn, true);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("强似帾♀ᝂ⩄\u0346⡈㽊ⱌ", num), A_1.CanDragToData, true);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("强似帾♀ᝂ⩄ᝆ⡈ⱊ⡌", num), A_1.CanDragToPage, true);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("强似帾♀ᝂ⩄ᕆ♈㱊", num), A_1.CanDragToRow, true);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("区吼嬾⑀\u0d42⁄うH㽊⡌≎≐", num), !A_1.ShowNewItemsOnRefresh, true);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("刺匼尾ⵀ㙂⅄≆\u0748⹊㩌\u064e═㙒㡔\u2456\u1058㕚᭜㙞ൠᝢdᕦ", num), A_1.ShowNewItemsInFilter, false);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("刺匼䰾⑀ㅂㅄՆ╈⩊⍌\u244e\u0350㱒≔", num), A_1.ShowBlankRow, false);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("刺匼䰾⑀ㅂㅄᝆ⡈ⱊ⡌ൎ⍐㙒㑔㱖", num), A_1.ShowPageBreak, false);
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("刺䤼娾ⱀፂ⑄⁆ⱈࡊ≌㩎㽐❒", num), A_1.ItemsPerPage, 10);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("嘺堼帾㉀㙂㝄≆\u0f48≊⅌㭎㑐⅒", num), A_1.IsMeasureField, false);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("嘺䠼匾㕀⩂㕄⭆ⱈɊ㥌⩎㱐Rご㭖㱘㡚⥜㙞\u0e60\u0d62⑤୦ըѪ\u1a6c੮ᕰ", num), A_1.IsMultiSelected, false);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("䠺唼倾㙀ɂ⥄⭆", num), A_1.IsShowAllItems, true);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("䠺唼倾㙀\u0742㝄⡆㥈ཊ≌㡎㽐⁒", num), A_1.ShowDropDown, false);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("䠺唼倾㙀ፂ㝄⡆㥈\u0a4a㹌\u0c4eぐ⍒⅔㹖㙘㕚", num), A_1.ShowPropAsCaption, false);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("䠺唼倾㙀ፂ㝄⡆㥈Ὂ\u244c㽎", num), A_1.ShowToolTip, false);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("强堼夾\u2040㙂⥄㍆ࡈ㽊㥌㵎㡐ㅒ\u2054⍖㱘\u1f5a⽜㙞ൠར㙤፦ࡨὪ\u086c", num), A_1.IsDefaultDrill, false);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("强尼䬾\u2040၂⩄㉆㭈⡊⡌ᱎ㹐⅒⅔", num), A_1.IsDataSourceSorted, false);
				spr\u2514.ᜀ(A_0, RecordTableEnumerator.b("娺儼匾Հㅂⱄ⭆╈⹊⥌", num), A_1.IsAllDrilled, false);
				sortType = A_1.SortType;
				num2 = 39;
			}
			IL_00E6:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰺似嘾㕀♂㝄", num));
			IL_02D5:
			goto IL_07A8;
			IL_0519:
			throw new ArgumentNullException(RecordTableEnumerator.b("崺吼娾ⵀ❂", num));
			IL_07A8:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06003975 RID: 14709 RVA: 0x00204C98 File Offset: 0x00203C98
	private static void ᜁ(XmlWriter A_0, SubtotalTypes A_1)
	{
		int num = 3;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 != SubtotalTypes.Default)
				{
					num2 = 1;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0046;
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
			case 1:
				goto IL_0046;
			case 3:
				return;
			case 4:
				goto IL_0051;
			case 5:
				goto IL_003C;
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			num2 = 0;
			continue;
			IL_0046:
			if (A_1 != SubtotalTypes.None)
			{
				goto IL_00C6;
			}
			num2 = 4;
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
		IL_0051:
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("崸帺嬼帾㑀⽂ㅄᑆ㱈⥊㥌⁎═㉒㥔", num), false, true);
		return;
		IL_00C6:
		spr\u2514.ᜀ(A_0, A_1, SubtotalTypes.Sum, false, RecordTableEnumerator.b("䨸为值氾㑀⅂ㅄ⡆㵈⩊⅌", num));
		spr\u2514.ᜀ(A_0, A_1, SubtotalTypes.Counta, false, RecordTableEnumerator.b("娸吺䠼儾㕀ɂᙄ㉆⭈㽊≌㭎ぐ㽒", num));
		spr\u2514.ᜀ(A_0, A_1, SubtotalTypes.Average, false, RecordTableEnumerator.b("堸䴺娼氾㑀⅂ㅄ⡆㵈⩊⅌", num));
		spr\u2514.ᜀ(A_0, A_1, SubtotalTypes.Max, false, RecordTableEnumerator.b("吸娺䔼氾㑀⅂ㅄ⡆㵈⩊⅌", num));
		spr\u2514.ᜀ(A_0, A_1, SubtotalTypes.Min, false, RecordTableEnumerator.b("吸刺匼氾㑀⅂ㅄ⡆㵈⩊⅌", num));
		spr\u2514.ᜀ(A_0, A_1, SubtotalTypes.Product, false, RecordTableEnumerator.b("䤸䤺刼嬾㑀⁂ㅄᑆ㱈⥊㥌⁎═㉒㥔", num));
		spr\u2514.ᜀ(A_0, A_1, SubtotalTypes.Count, false, RecordTableEnumerator.b("娸吺䠼儾㕀၂い╆㵈⑊㥌⹎㵐", num));
		spr\u2514.ᜀ(A_0, A_1, SubtotalTypes.Stdev, false, RecordTableEnumerator.b("䨸伺夼笾⑀㕂ᙄ㉆⭈㽊≌㭎ぐ㽒", num));
		spr\u2514.ᜀ(A_0, A_1, SubtotalTypes.Stdevp, false, RecordTableEnumerator.b("䨸伺夼笾⑀㕂ᕄᑆ㱈⥊㥌⁎═㉒㥔", num));
		spr\u2514.ᜀ(A_0, A_1, SubtotalTypes.Var, false, RecordTableEnumerator.b("伸娺似氾㑀⅂ㅄ⡆㵈⩊⅌", num));
		spr\u2514.ᜀ(A_0, A_1, SubtotalTypes.Varp, false, RecordTableEnumerator.b("伸娺似漾ቀ㙂❄㍆♈㽊ⱌ⍎", num));
	}

	// Token: 0x06003976 RID: 14710 RVA: 0x00204E80 File Offset: 0x00203E80
	private static void ᜀ(XmlWriter A_0, SubtotalTypes A_1, SubtotalTypes A_2, bool A_3, string A_4)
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
		bool flag = (A_1 & A_2) != SubtotalTypes.None;
		spr\u1B7A.ᜀ(A_0, A_4, flag, A_3);
	}

	// Token: 0x06003977 RID: 14711 RVA: 0x00204ED0 File Offset: 0x00203ED0
	private static void ᜂ(XmlWriter A_0, XlsPivotField A_1)
	{
		int num = 11;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("╀≂ㅄ♆\u0f48≊⡌⍎㕐", num), A_1.DataField, false);
	}

	// Token: 0x06003978 RID: 14712 RVA: 0x00204F30 File Offset: 0x00203F30
	private static void ᜁ(XmlWriter A_0, XlsPivotField A_1)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_039D:
				try
				{
					num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 1:
						{
							KeyValuePair<int, spr\u1B6A> keyValuePair;
							if (keyValuePair.Value != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_01F8;
						}
						case 2:
						{
							KeyValuePair<int, spr\u1B6A> keyValuePair;
							spr\u2514.ᜀ(A_0, keyValuePair.Key, keyValuePair.Value);
							num2 = 6;
							continue;
						}
						case 4:
						{
							Dictionary<int, spr\u1B6A>.Enumerator enumerator;
							if (!enumerator.MoveNext())
							{
								num2 = 5;
								continue;
							}
							KeyValuePair<int, spr\u1B6A> keyValuePair = enumerator.Current;
							A_0.WriteStartElement(RecordTableEnumerator.b("ⵃ㉅ⵇ❉", num));
							num2 = 7;
							continue;
						}
						case 5:
							num2 = 9;
							continue;
						case 6:
							goto IL_01F8;
						case 7:
						{
							KeyValuePair<int, spr\u1B6A> keyValuePair;
							if (keyValuePair.Key != -1)
							{
								num2 = 10;
								continue;
							}
							goto IL_018D;
						}
						case 8:
							goto IL_018D;
						case 9:
							goto IL_0218;
						case 10:
						{
							KeyValuePair<int, spr\u1B6A> keyValuePair;
							A_0.WriteAttributeString(RecordTableEnumerator.b("㱃", num), keyValuePair.Key.ToString());
							num2 = 8;
							continue;
						}
						}
						goto IL_011B;
						IL_018D:
						num2 = 1;
						continue;
						IL_01D2:
						num2 = 4;
						continue;
						IL_011B:
						goto IL_01D2;
						IL_01F8:
						A_0.WriteEndElement();
						num2 = 3;
					}
					IL_0218:
					goto IL_03CD;
				}
				finally
				{
					Dictionary<int, spr\u1B6A>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				goto IL_022B;
			default:
				if (false)
				{
				}
				goto IL_007C;
			}
			SortedList<spr\u2514.ᜀ, object> sortedList;
			Dictionary<int, spr\u1B6A> dictionary;
			for (;;)
			{
				IL_0035:
				switch (num2)
				{
				case 0:
				{
					spr\u1B6A spr_u1B6A = new spr\u1B6A();
					spr_u1B6A.ᜀ(PivotItemType.Default);
					A_1.ItemOptions.Add(-1, spr_u1B6A);
					num2 = 4;
					continue;
				}
				case 1:
					goto IL_02E6;
				case 2:
					goto IL_02E1;
				case 3:
					goto IL_0307;
				case 4:
					goto IL_030C;
				case 5:
					goto IL_0340;
				case 6:
				{
					A_0.WriteStartElement(RecordTableEnumerator.b("ⵃ㉅ⵇ❉㽋", num));
					int num3 = 0;
					int count = sortedList.Count;
					num2 = 8;
					continue;
				}
				case 7:
					if (dictionary.Count > 0)
					{
						num2 = 14;
						continue;
					}
					num2 = 11;
					continue;
				case 8:
					goto IL_02E6;
				case 9:
				{
					int num3;
					int count;
					if (num3 >= count)
					{
						num2 = 3;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("ⵃ㉅ⵇ❉", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("㱃", num), sortedList.Keys[num3].ᜁ.ToString());
					A_0.WriteEndElement();
					num3++;
					num2 = 1;
					continue;
				}
				case 10:
				{
					int num4;
					if (num4 >= sortedList.Count)
					{
						num2 = 0;
						continue;
					}
					A_1.ItemOptions.Add(sortedList.Keys[num4].ᜁ, null);
					num4++;
					num2 = 2;
					continue;
				}
				case 11:
					if (sortedList.Count > 0)
					{
						num2 = 6;
						continue;
					}
					goto IL_03CD;
				case 12:
					goto IL_039D;
				case 13:
				{
					int num4 = 0;
					num2 = 5;
					continue;
				}
				case 14:
				{
					A_0.WriteStartElement(RecordTableEnumerator.b("ⵃ㉅ⵇ❉㽋", num));
					Dictionary<int, spr\u1B6A>.Enumerator enumerator = dictionary.GetEnumerator();
					num2 = 12;
					continue;
				}
				case 15:
					if (dictionary == null)
					{
						num2 = 13;
						continue;
					}
					goto IL_030C;
				}
				goto IL_007C;
				IL_02E6:
				num2 = 9;
				continue;
				IL_030C:
				num2 = 7;
			}
			IL_02E1:
			goto IL_022B;
			IL_0307:
			goto IL_03CD;
			IL_0340:
			goto IL_022B;
			IL_007C:
			if (true)
			{
			}
			sortedList = spr\u2514.ᜀ(A_1.CacheField);
			dictionary = A_1.ItemOptions;
			num2 = 15;
			goto IL_0035;
			IL_022B:
			num2 = 10;
			goto IL_0035;
			IL_03CD:
			spr\u2514.ᜀ(A_0, A_1.Subtotals);
			spr\u2514.ᜀ(A_0, A_1);
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06003979 RID: 14713 RVA: 0x00205340 File Offset: 0x00204340
	private static void ᜀ(XmlWriter A_0, XlsPivotField A_1)
	{
		int num = 3;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00A3;
			case 1:
				goto IL_0040;
			case 2:
			{
				Stream preservedAutoSort;
				preservedAutoSort.Position = 0L;
				ShapeParser.WriteNodeFromStream(A_0, preservedAutoSort);
				num2 = 0;
				continue;
			}
			case 3:
			{
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				Stream preservedAutoSort = A_1.PreservedAutoSort;
				num2 = 6;
				continue;
			}
			case 4:
				goto IL_00EF;
			case 6:
			{
				Stream preservedAutoSort;
				if (preservedAutoSort != null)
				{
					num2 = 2;
					continue;
				}
				return;
			}
			}
			if (A_0 == null)
			{
				num2 = 1;
			}
			else
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0075;
				}
				if (false)
				{
				}
				num2 = 3;
			}
		}
		IL_0040:
		IL_0075:
		throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
		IL_00A3:
		if (true)
		{
		}
		return;
		IL_00EF:
		throw new ArgumentNullException(RecordTableEnumerator.b("弸刺堼匾╀", num));
	}

	// Token: 0x0600397A RID: 14714 RVA: 0x00205444 File Offset: 0x00204444
	private static void ᜀ(XmlWriter A_0, int A_1, spr\u1B6A A_2)
	{
		int num = 18;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_01E4;
			case 1:
				A_0.WriteAttributeString(RecordTableEnumerator.b("ⵇ", num), RecordTableEnumerator.b("祇", num));
				num2 = 17;
				continue;
			case 2:
				goto IL_00F5;
			case 3:
				goto IL_01BE;
			case 4:
				if (A_2.ᜄ())
				{
					num2 = 24;
					continue;
				}
				goto IL_00F5;
			case 5:
				goto IL_02D7;
			case 6:
				if (A_2.ᜉ() != null)
				{
					num2 = 9;
					continue;
				}
				goto IL_011B;
			case 8:
				A_0.WriteAttributeString(RecordTableEnumerator.b("⹇", num), RecordTableEnumerator.b("祇", num));
				num2 = 0;
				continue;
			case 9:
				A_0.WriteAttributeString(RecordTableEnumerator.b("♇", num), A_2.ᜉ());
				num2 = 13;
				continue;
			case 10:
				goto IL_009B;
			case 11:
				goto IL_0372;
			case 12:
				if (A_2.ᜃ())
				{
					num2 = 19;
					continue;
				}
				goto IL_00A0;
			case 13:
				goto IL_011B;
			case 14:
				A_0.WriteAttributeString(RecordTableEnumerator.b("ⱇ", num), RecordTableEnumerator.b("祇", num));
				num2 = 5;
				continue;
			case 15:
				goto IL_01DF;
			case 16:
				if (A_2.ᜇ())
				{
					num2 = 27;
					continue;
				}
				goto IL_01BE;
			case 17:
				goto IL_031D;
			case 18:
				goto IL_00A0;
			case 19:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0328;
				default:
					if (false)
					{
					}
					A_0.WriteAttributeString(RecordTableEnumerator.b("╇", num), RecordTableEnumerator.b("祇", num));
					num2 = 18;
					continue;
				}
				break;
			case 20:
				if (A_2.ᜈ())
				{
					num2 = 1;
					continue;
				}
				goto IL_031D;
			case 21:
				if (A_2.ᜅ())
				{
					num2 = 26;
					continue;
				}
				goto IL_0372;
			case 22:
				goto IL_0328;
			case 23:
				if (A_2.ᜆ())
				{
					num2 = 14;
					continue;
				}
				goto IL_02D7;
			case 24:
				A_0.WriteAttributeString(RecordTableEnumerator.b("⭇", num), RecordTableEnumerator.b("祇", num));
				num2 = 2;
				continue;
			case 25:
				if (A_2.ᜀ())
				{
					num2 = 15;
					continue;
				}
				goto IL_03CA;
			case 26:
				A_0.WriteAttributeString(RecordTableEnumerator.b("⁇", num), RecordTableEnumerator.b("祇", num));
				num2 = 11;
				continue;
			case 27:
				A_0.WriteAttributeString(RecordTableEnumerator.b("㭇", num), RecordTableEnumerator.b("祇", num));
				num2 = 3;
				continue;
			}
			if (A_1 == -1)
			{
				num2 = 10;
				continue;
			}
			num2 = 4;
			continue;
			IL_00A0:
			num2 = 6;
			continue;
			IL_00F5:
			num2 = 23;
			continue;
			IL_011B:
			num2 = 16;
			continue;
			IL_01BE:
			num2 = 25;
			continue;
			IL_01E4:
			num2 = 21;
			continue;
			IL_0328:
			if (A_2.ᜂ())
			{
				if (true)
				{
				}
				num2 = 8;
				continue;
			}
			goto IL_01E4;
			IL_02D7:
			num2 = 20;
			continue;
			IL_031D:
			num2 = 22;
			continue;
			IL_0372:
			num2 = 12;
		}
		IL_009B:
		spr\u2514.ᜀ(A_0, A_2.ᜁ());
		return;
		IL_01DF:
		A_0.WriteAttributeString(RecordTableEnumerator.b("㭇⹉", num), RecordTableEnumerator.b("祇", num));
		return;
		IL_03CA:
		A_0.WriteAttributeString(RecordTableEnumerator.b("㭇⹉", num), RecordTableEnumerator.b("硇", num));
	}

	// Token: 0x0600397B RID: 14715 RVA: 0x00205840 File Offset: 0x00204840
	private static void ᜀ(XmlWriter A_0, PivotItemType A_1)
	{
		int num = 14;
		if (true)
		{
		}
		PivotSubtotalItems2007[] array = (PivotSubtotalItems2007[])Enum.GetValues(typeof(XLSXPivotItemType));
		if (A_1 == PivotItemType.Default)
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
				A_0.WriteAttributeString(RecordTableEnumerator.b("ぃ", num), RecordTableEnumerator.b("⁃⍅⹇⭉㥋≍\u244f", num));
				return;
			}
		}
		A_0.WriteAttributeString(RecordTableEnumerator.b("ぃ", num), ((XLSXPivotItemType)A_1).ToString());
	}

	// Token: 0x0600397C RID: 14716 RVA: 0x002058E4 File Offset: 0x002048E4
	private static void ᜀ(XmlWriter A_0, SubtotalTypes A_1)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 1:
				{
					A_0.WriteStartElement(RecordTableEnumerator.b("唻䨽┿⽁", num));
					PivotSubtotalItems2007 pivotSubtotalItems;
					A_0.WriteAttributeString(RecordTableEnumerator.b("䠻", num), pivotSubtotalItems.ToString());
					A_0.WriteEndElement();
					num2 = 11;
					continue;
				}
				case 2:
				{
					PivotSubtotalItems2007 pivotSubtotalItems;
					if ((A_1 & (SubtotalTypes)pivotSubtotalItems) != SubtotalTypes.None)
					{
						num2 = 1;
						continue;
					}
					goto IL_017A;
				}
				case 3:
				{
					if (A_1 == SubtotalTypes.Default)
					{
						num2 = 10;
						continue;
					}
					PivotSubtotalItems2007[] array = (PivotSubtotalItems2007[])Enum.GetValues(typeof(PivotSubtotalItems2007));
					num3 = 0;
					int num4 = array.Length;
					num2 = 8;
					continue;
				}
				case 4:
				{
					PivotSubtotalItems2007 pivotSubtotalItems;
					if (pivotSubtotalItems != (PivotSubtotalItems2007)0)
					{
						num2 = 12;
						continue;
					}
					goto IL_017A;
				}
				case 5:
					goto IL_0138;
				case 6:
					goto IL_0154;
				case 7:
					num2 = 3;
					continue;
				case 8:
					goto IL_0138;
				case 9:
				{
					int num4;
					if (num3 >= num4)
					{
						num2 = 6;
						continue;
					}
					if (true)
					{
					}
					PivotSubtotalItems2007[] array;
					PivotSubtotalItems2007 pivotSubtotalItems = array[num3];
					num2 = 4;
					continue;
				}
				case 10:
					goto IL_0175;
				case 11:
					goto IL_017A;
				case 12:
					num2 = 2;
					continue;
				}
				if (A_1 != SubtotalTypes.None)
				{
					num2 = 7;
					continue;
				}
				break;
				IL_0138:
				num2 = 9;
				continue;
				IL_017A:
				num3++;
				num2 = 5;
			}
			IL_0154:
			return;
			IL_0175:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
				if (false)
				{
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("唻䨽┿⽁", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("䠻", num), RecordTableEnumerator.b("堻嬽☿⍁ㅃ⩅㱇", num));
				A_0.WriteEndElement();
				return;
			}
			break;
		}
		}
	}

	// Token: 0x0600397D RID: 14717 RVA: 0x00205AE4 File Offset: 0x00204AE4
	private static SortedList<spr\u2514.ᜀ, object> ᜀ(XlsPivotCacheField A_0)
	{
		switch (0)
		{
		default:
		{
			SortedList<spr\u2514.ᜀ, object> sortedList;
			for (;;)
			{
				sortedList = new SortedList<spr\u2514.ᜀ, object>();
				int num = 0;
				int itemCount = A_0.ItemCount;
				int num2 = 6;
				for (;;)
				{
					IL_0010:
					switch (num2)
					{
					case 0:
					{
						object value;
						while (Convert.ToString(value).Length >= 0)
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
								num2 = 1;
								goto IL_0010;
							}
						}
						goto IL_0050;
					}
					case 1:
					{
						object value;
						sortedList[new spr\u2514.ᜀ
						{
							ᜀ = value,
							ᜁ = num
						}] = null;
						num2 = 5;
						continue;
					}
					case 2:
					{
						if (num >= itemCount)
						{
							num2 = 4;
							continue;
						}
						object value = A_0.GetValue(num);
						num2 = 0;
						continue;
					}
					case 3:
						goto IL_00D6;
					case 4:
						goto IL_00F2;
					case 5:
						goto IL_0050;
					case 6:
						goto IL_00D6;
					}
					break;
					IL_0050:
					num++;
					num2 = 3;
					continue;
					IL_00D6:
					num2 = 2;
				}
			}
			IL_00F2:
			if (true)
			{
			}
			return sortedList;
		}
		}
	}

	// Token: 0x0600397E RID: 14718 RVA: 0x00205BF8 File Offset: 0x00204BF8
	private static void ᜂ(XmlWriter A_0, XlsPivotTable A_1)
	{
		int num = 8;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0079;
			case 1:
				goto IL_0050;
			case 3:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				goto IL_0097;
			}
			if (A_0 == null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0097;
				default:
					if (false)
					{
					}
					num2 = 1;
					break;
				}
			}
			else
			{
				num2 = 3;
			}
		}
		IL_0050:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤽㈿⭁ぃ⍅㩇", num));
		IL_0079:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("丽⤿㑁⭃㉅᱇⭉⹋≍㕏", num));
		IL_0097:
		A_0.WriteStartElement(RecordTableEnumerator.b("刽⼿⅁╃㉅ⅇ╉≋", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("䰽┿⑁", num), A_1.Location.RangeAddressLocal);
		spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("崽⼿⹁ᑃ❅⽇⽉ཋ⅍╏㱑⁓", num), A_1.ColumnsPerPage, 0);
		spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("䰽⼿㕁ᑃ❅⽇⽉ཋ⅍╏㱑⁓", num), A_1.RowsPerPage, 0);
		spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("堽⤿ぁ㝃㉅G⽉ⵋ⩍㕏⁑\u0653㥕⽗", num), A_1.FirstHeaderRow, -1);
		spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("堽⤿ぁ㝃㉅\u0c47⭉㡋⽍ɏ㵑⍓", num), A_1.FirstDataRow, -1);
		spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("堽⤿ぁ㝃㉅\u0c47⭉㡋⽍ፏ㵑㡓", num), A_1.FirstDataCol, -1);
		A_0.WriteEndElement();
	}

	// Token: 0x0600397F RID: 14719 RVA: 0x00205D68 File Offset: 0x00204D68
	private static void ᜁ(XmlWriter A_0, XlsPivotTable A_1)
	{
		int num = 17;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 != null)
				{
					num2 = 4;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0073;
				default:
					if (false)
					{
					}
					num2 = 3;
					continue;
				}
				break;
			case 2:
				goto IL_003C;
			case 3:
				goto IL_00DB;
			case 4:
				if (!A_1.PreservedElements.ContainsKey(RecordTableEnumerator.b("㝆⁈㵊≌㭎ᥐ㩒ご╖㡘⥚㹜㝞ࡠ٢ᙤ", num)))
				{
					num2 = 5;
					continue;
				}
				goto IL_00DD;
			case 5:
				return;
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_003C:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
		IL_0073:
		throw new ArgumentNullException(RecordTableEnumerator.b("㝆⁈㵊≌㭎Ր㉒㝔㭖㱘", num));
		IL_00DB:
		goto IL_0073;
		IL_00DD:
		Stream stream = A_1.PreservedElements[RecordTableEnumerator.b("㝆⁈㵊≌㭎ᥐ㩒ご╖㡘⥚㹜㝞ࡠ٢ᙤ", num)];
		stream.Position = 0L;
		ShapeParser.WriteNodeFromStream(A_0, stream);
	}

	// Token: 0x06003980 RID: 14720 RVA: 0x00205E7C File Offset: 0x00204E7C
	private static void ᜀ(XmlWriter A_0, XlsPivotTable A_1)
	{
		int num = 17;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 1:
				goto IL_003C;
			case 2:
				if (A_1 != null)
				{
					num2 = 3;
					continue;
				}
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006B;
				default:
					if (false)
					{
					}
					num2 = 4;
					continue;
				}
				break;
			case 3:
				if (!A_1.PreservedElements.ContainsKey(RecordTableEnumerator.b("㕆♈㱊Ռ♎㑐⅒㑔╖㩘㍚㑜㩞በ㙢ᙤ٦\u0e68\u0e6a", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_00DD;
			case 4:
				goto IL_00DB;
			}
			if (A_0 == null)
			{
				num2 = 1;
			}
			else
			{
				num2 = 2;
			}
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
		IL_006B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㝆⁈㵊≌㭎Ր㉒㝔㭖㱘", num));
		IL_00DB:
		goto IL_006B;
		IL_00DD:
		Stream stream = A_1.PreservedElements[RecordTableEnumerator.b("㕆♈㱊Ռ♎㑐⅒㑔╖㩘㍚㑜㩞በ㙢ᙤ٦\u0e68\u0e6a", num)];
		stream.Position = 0L;
		ShapeParser.WriteNodeFromStream(A_0, stream);
	}

	// Token: 0x06003981 RID: 14721 RVA: 0x00205F90 File Offset: 0x00204F90
	internal static void ᜀ(XmlWriter A_0, string A_1, bool A_2, bool A_3)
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
		spr\u1B7A.ᜀ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06003982 RID: 14722 RVA: 0x00205FD4 File Offset: 0x00204FD4
	internal static void ᜀ(XmlWriter A_0, string A_1, byte A_2)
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
		A_0.WriteAttributeString(A_1, XmlConvert.ToString(A_2));
	}

	// Token: 0x06003983 RID: 14723 RVA: 0x0020601C File Offset: 0x0020501C
	internal static void ᜀ(XmlWriter A_0, string A_1, ushort A_2)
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
		A_0.WriteAttributeString(A_1, XmlConvert.ToString(A_2));
	}

	// Token: 0x06003984 RID: 14724 RVA: 0x00206064 File Offset: 0x00205064
	internal static void ᜀ(XmlWriter A_0, string A_1, uint A_2)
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
		A_0.WriteAttributeString(A_1, XmlConvert.ToString(A_2));
	}

	// Token: 0x06003985 RID: 14725 RVA: 0x002060AC File Offset: 0x002050AC
	internal static void ᜀ(XmlWriter A_0, string A_1, int A_2)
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
		A_0.WriteAttributeString(A_1, XmlConvert.ToString(A_2));
	}

	// Token: 0x06003986 RID: 14726 RVA: 0x002060F4 File Offset: 0x002050F4
	internal static bool ᜀ(XlsPivotTable A_0)
	{
		for (;;)
		{
			int num;
			int num2;
			int count;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0096:
				num = 5;
				break;
			default:
				if (false)
				{
				}
				num2 = 0;
				count = A_0.PivotFields.Count;
				num = 4;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					if (num2 >= count)
					{
						num = 1;
						continue;
					}
					XlsPivotField xlsPivotField = A_0.PivotFields[num2];
					num = 2;
					continue;
				}
				case 1:
					return false;
				case 2:
				{
					XlsPivotField xlsPivotField;
					if (xlsPivotField.DataField)
					{
						goto IL_0096;
					}
					num2++;
					num = 3;
					continue;
				}
				case 3:
					if (true)
					{
					}
					goto IL_00A3;
				case 4:
					goto IL_00A3;
				case 5:
					return true;
				}
				break;
				IL_00A3:
				num = 0;
			}
		}
		return true;
	}

	// Token: 0x04001927 RID: 6439
	private const int ᜀ = -2;

	// Token: 0x020003B2 RID: 946
	private class ᜀ : IComparable
	{
		// Token: 0x06003988 RID: 14728 RVA: 0x002061D8 File Offset: 0x002051D8
		public int ᜀ(object A_0)
		{
			spr\u2514.ᜀ ᜀ;
			int num;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0066:
				num = this.ᜂ.Compare(this.ᜀ, ᜀ.ᜀ);
				num2 = 4;
				break;
			case 1:
				goto IL_0020;
			default:
				goto IL_0020;
			}
			for (;;)
			{
				IL_0028:
				switch (num2)
				{
				case 0:
					if (ᜀ != null)
					{
						num2 = 1;
						continue;
					}
					return num;
				case 1:
					goto IL_0066;
				case 2:
					num = this.ᜂ.Compare(this.ᜁ, ᜀ.ᜁ);
					num2 = 3;
					continue;
				case 3:
					return num;
				case 4:
					if (num == 0)
					{
						num2 = 2;
						continue;
					}
					return num;
				}
				goto IL_0042;
			}
			return num;
			IL_0020:
			if (false)
			{
			}
			IL_0042:
			if (true)
			{
			}
			ᜀ = A_0 as spr\u2514.ᜀ;
			num = 1;
			num2 = 0;
			goto IL_0028;
		}

		// Token: 0x04001928 RID: 6440
		public object ᜀ;

		// Token: 0x04001929 RID: 6441
		public int ᜁ;

		// Token: 0x0400192A RID: 6442
		public IComparer ᜂ = new spr\u2514.ᜀ.ᜀ();

		// Token: 0x020003B3 RID: 947
		private class ᜀ : IComparer
		{
			// Token: 0x0600398A RID: 14730 RVA: 0x002062D0 File Offset: 0x002052D0
			public int ᜀ(object A_0, object A_1)
			{
				int num;
				try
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
					num = this.ᜀ.Compare(A_0, A_1);
				}
				catch
				{
					num = A_0.GetHashCode() - A_1.GetHashCode();
				}
				return num;
			}

			// Token: 0x0400192B RID: 6443
			private IComparer ᜀ = Comparer<object>.Default;
		}
	}
}
