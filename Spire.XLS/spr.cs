using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Parser.Biff_Records.Formula;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.PivotTables;
using Spire.Xls.Core.Spreadsheet.XmlReaders.Shapes;

// Token: 0x02000303 RID: 771
internal class spr\u2005
{
	// Token: 0x06002F80 RID: 12160 RVA: 0x001AB128 File Offset: 0x001AA128
	public static void ᜑ(XmlReader A_0, XlsPivotTable A_1)
	{
		int num = 13;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0702:
			goto IL_16CB;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_02D5;
			}
			break;
		}
		int num2;
		spr\u1A79 spr_u1A;
		XlsWorkbook xlsWorkbook;
		for (;;)
		{
			IL_0042:
			PivotReportFilter pivotReportFilter;
			int num3;
			bool? flag2;
			bool? flag3;
			switch (num2)
			{
			case 0:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⁂い㑆㵈⑊⁌\u034e㡐⁒⅔і㙘⥚⥜", num)))
				{
					num2 = 76;
					continue;
				}
				goto IL_06B4;
			case 1:
				goto IL_1573;
			case 2:
				goto IL_0CF3;
			case 3:
				spr_u1A.ᜋ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 144;
				continue;
			case 4:
				spr_u1A.ᜇ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 129;
				continue;
			case 5:
				spr_u1A.ᜂ(!XmlConvert.ToBoolean(A_0.Value));
				num2 = 162;
				continue;
			case 6:
				spr_u1A.ᜅ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 78;
				continue;
			case 7:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("あⵄ⡆㹈ཊⱌ㭎ぐݒ㱔❖⩘", num)))
				{
					num2 = 27;
					continue;
				}
				goto IL_0707;
			case 8:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㍂⑄⁆ⱈъ㭌⩎⍐ݒ㵔㉖㝘\u1f5a㉜⡞འ", num)))
				{
					num2 = 57;
					continue;
				}
				goto IL_12A8;
			case 9:
				goto IL_0707;
			case 10:
				goto IL_0B98;
			case 11:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⹂ⱄ㑆㩈≊⍌⡎ቐ㉒╔⍖じ㑚㍜", num)))
				{
					num2 = 50;
					continue;
				}
				goto IL_1027;
			case 12:
				goto IL_051B;
			case 13:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("≂㕄㝆╈㉊ཌ⁎⍐㝒ご╖\u1f58㑚⽜㉞`ᝢᙤ", num)))
				{
					num2 = 113;
					continue;
				}
				goto IL_0EE0;
			case 14:
			{
				XlsPivotField xlsPivotField;
				if (xlsPivotField.ItemIndex > -1)
				{
					num2 = 47;
					continue;
				}
				pivotReportFilter.IsMultipleSelect = xlsPivotField.IsMultiSelected;
				pivotReportFilter.FieldIndex = xlsPivotField.FieldIndex;
				Dictionary<int, spr\u1B6A>.Enumerator enumerator = xlsPivotField.ItemOptions.GetEnumerator();
				num2 = 34;
				continue;
			}
			case 15:
				goto IL_167A;
			case 16:
				A_1.ErrorString = A_0.Value;
				num2 = 61;
				continue;
			case 17:
				goto IL_152E;
			case 18:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("あⵄ⡆㹈ࡊⱌ⍎㉐Ṓ㝔╖⩘", num)))
				{
					num2 = 107;
					continue;
				}
				goto IL_0346;
			case 19:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("ㅂ⩄うň⹊ⱌ⭎㑐⅒ᙔ㙖⥘⽚㑜ぞའ", num)))
				{
					num2 = 156;
					continue;
				}
				goto IL_0587;
			case 20:
				num2 = 71;
				continue;
			case 21:
				spr_u1A.ᜀ(A_0.Value);
				num2 = 106;
				continue;
			case 22:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("ㅂ⩄う\u0e48㥊ⱌⅎ㕐ݒ㩔⍖㡘㝚⹜", num)))
				{
					num2 = 92;
					continue;
				}
				goto IL_0A49;
			case 23:
				goto IL_03F6;
			case 24:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㍂⑄⁆ⱈ\u1c4a㽌⹎⅐", num)))
				{
					num2 = 124;
					continue;
				}
				goto IL_05BD;
			case 25:
				A_1.Options.RowLayout = PivotTableLayoutType.Compact;
				num2 = 93;
				continue;
			case 26:
				goto IL_0D4B;
			case 27:
				spr_u1A.\u171A(XmlConvert.ToBoolean(A_0.Value));
				num2 = 9;
				continue;
			case 28:
				spr_u1A.\u1714(XmlConvert.ToBoolean(A_0.Value));
				num2 = 38;
				continue;
			case 29:
				goto IL_1322;
			case 30:
				spr_u1A.\u1718(XmlConvert.ToBoolean(A_0.Value));
				num2 = 120;
				continue;
			case 31:
				goto IL_15A9;
			case 32:
				spr_u1A.ᜀ(XmlConvert.ToByte(A_0.Value));
				num2 = 35;
				continue;
			case 33:
				goto IL_05BD;
			case 34:
				try
				{
					num2 = 2;
					for (;;)
					{
						KeyValuePair<int, spr\u1B6A> keyValuePair;
						switch (num2)
						{
						case 0:
							if (keyValuePair.Key > -1)
							{
								num2 = 1;
								continue;
							}
							break;
						case 1:
							num2 = 7;
							continue;
						case 4:
							num2 = 10;
							continue;
						case 5:
							if (!keyValuePair.Value.ᜅ())
							{
								num2 = 9;
								continue;
							}
							break;
						case 6:
						{
							Dictionary<int, spr\u1B6A>.Enumerator enumerator;
							if (!enumerator.MoveNext())
							{
								num2 = 4;
								continue;
							}
							keyValuePair = enumerator.Current;
							num2 = 0;
							continue;
						}
						case 7:
							if (keyValuePair.Value != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_14C5;
						case 8:
							num2 = 5;
							continue;
						case 9:
							goto IL_14C5;
						case 10:
							goto IL_151B;
						}
						IL_1475:
						num2 = 6;
						continue;
						goto IL_1475;
						IL_14C5:
						XlsPivotField xlsPivotField;
						pivotReportFilter.FilterItemStrings.Add(A_1.Cache.CacheFields.ᜀ(xlsPivotField.FieldIndex).Items[keyValuePair.Key].ToString());
						num2 = 3;
					}
					IL_151B:
					goto IL_15DF;
				}
				finally
				{
					Dictionary<int, spr\u1B6A>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				goto IL_152E;
			case 35:
				goto IL_075F;
			case 36:
				goto IL_10B5;
			case 37:
				A_1.EnableDrilldown = XmlConvert.ToBoolean(A_0.Value);
				num2 = 97;
				continue;
			case 38:
				goto IL_0B0A;
			case 39:
				spr_u1A.ᜁ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 1;
				continue;
			case 40:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("♂⅄⹆㵈ཊⱌ㭎ぐ", num)))
				{
					num2 = 94;
					continue;
				}
				goto IL_0F52;
			case 41:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("≂㕄㝆╈㉊\u0b4c⁎㽐❒ፔ㡖⭘㙚㱜⭞በ", num)))
				{
					num2 = 77;
					continue;
				}
				goto IL_0C29;
			case 42:
				goto IL_10B0;
			case 43:
				A_1.ShowDataFieldInRow = XmlConvert.ToBoolean(A_0.Value);
				num2 = 139;
				continue;
			case 44:
				goto IL_031D;
			case 45:
				A_1.RepeatItemsOnEachPrintedPage = XmlConvert.ToBoolean(A_0.Value);
				num2 = 83;
				continue;
			case 46:
				A_1.EnableWizard = XmlConvert.ToBoolean(A_0.Value);
				num2 = 2;
				continue;
			case 47:
			{
				pivotReportFilter.IsMultipleSelect = false;
				XlsPivotField xlsPivotField;
				pivotReportFilter.FieldIndex = xlsPivotField.FieldIndex;
				pivotReportFilter.ItemIndex = xlsPivotField.ItemIndex;
				pivotReportFilter.FilterItemStrings.Add(A_1.Cache.CacheFields.ᜀ(xlsPivotField.FieldIndex).Items[xlsPivotField.ItemIndex].ToString());
				num2 = 146;
				continue;
			}
			case 48:
				goto IL_12A8;
			case 49:
				spr_u1A.ᜀ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 31;
				continue;
			case 50:
				A_1.NullString = A_0.Value;
				num2 = 122;
				continue;
			case 51:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("ⱂい㍆╈≊⍌⩎", num)))
				{
					num2 = 105;
					continue;
				}
				goto IL_03F6;
			case 52:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("ⵂ⑄⩆ⱈ", num)))
				{
					num2 = 160;
					continue;
				}
				goto IL_10B5;
			case 53:
				spr_u1A.\u1717(XmlConvert.ToBoolean(A_0.Value));
				num2 = 143;
				continue;
			case 54:
				A_1.Options.RowLayout = PivotTableLayoutType.Tabular;
				num2 = 133;
				continue;
			case 55:
				spr_u1A.ᜑ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 158;
				continue;
			case 56:
				goto IL_06B4;
			case 57:
			{
				bool flag = XmlConvert.ToBoolean(A_0.Value);
				num2 = 121;
				continue;
			}
			case 58:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("♂㝄㕆♈㥊\u0e4c⹎⅐❒㱔㡖㝘", num)))
				{
					num2 = 16;
					continue;
				}
				goto IL_0820;
			case 59:
				goto IL_0BF3;
			case 60:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㍂㝄≆㩈⹊㽌㥎㑐ᕒ㩔╖㑘㩚⥜⭞ࡠ\u0d62ɤ", num)))
				{
					num2 = 6;
					continue;
				}
				goto IL_05F3;
			case 61:
				goto IL_0820;
			case 62:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("♂⭄♆⭈❊⡌ᡎ㡐⥒㑔╖㵘", num)))
				{
					num2 = 46;
					continue;
				}
				goto IL_0CF3;
			case 63:
				goto IL_0587;
			case 64:
				goto IL_0EE0;
			case 65:
				spr_u1A.ᜑ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 12;
				continue;
			case 66:
				spr_u1A.ᜀ(XmlConvert.ToUInt16(A_0.Value));
				num2 = 96;
				continue;
			case 67:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㙂㙄≆ࡈ㹊㥌⁎ᝐ㱒❔㩖㡘⽚⥜㙞འѢ", num)))
				{
					num2 = 151;
					continue;
				}
				goto IL_105D;
			case 68:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("╂ⱄ≆╈⽊ᵌ㵎㡐㵒⅔\u0356じ⽚ㅜ㩞በ", num)))
				{
					num2 = 28;
					continue;
				}
				goto IL_0B0A;
			case 69:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("≂㕄㝆╈㉊\u034c㩎㱐ㅒご╖\u1f58㑚⽜㉞`ᝢᙤ", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_0EAD;
			case 70:
			{
				if (num3 >= A_1.PageFields.Count)
				{
					num2 = 88;
					continue;
				}
				XlsPivotField xlsPivotField = A_1.PageFields[num3] as PivotField;
				num2 = 14;
				continue;
			}
			case 71:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⁂⑄⑆ⅈ⹊ь⭎", num)))
				{
					num2 = 145;
					continue;
				}
				goto IL_0950;
			case 72:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("❂⑄㍆⡈ᭊ≌㱎㡐❒㱔㡖㝘", num)))
				{
					num2 = 66;
					continue;
				}
				goto IL_08B1;
			case 73:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⁂⑄⑆ⅈ⹊ь⭎", num)))
				{
					num2 = 142;
					continue;
				}
				goto IL_1701;
			case 74:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⑂㝄⹆ⵈཊ㽌⁎⅐\u0952㩔㥖㱘⡚", num)))
				{
					num2 = 53;
					continue;
				}
				goto IL_13B0;
			case 75:
				if (flag2 == null)
				{
					num2 = 25;
					continue;
				}
				A_1.Options.RowLayout = PivotTableLayoutType.Outline;
				num2 = 115;
				continue;
			case 76:
				spr_u1A.ᜉ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 56;
				continue;
			case 77:
				spr_u1A.ᜏ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 87;
				continue;
			case 78:
				goto IL_05F3;
			case 79:
				spr_u1A.ᜁ(XmlConvert.ToByte(A_0.Value));
				num2 = 29;
				continue;
			case 80:
				goto IL_105D;
			case 81:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("♂⭄♆⭈❊⡌\u094e㡐㙒㥔㍖क़⥚㉜⽞Ѡᅢᅤ\u0e66౨ᡪ", num)))
				{
					num2 = 114;
					continue;
				}
				goto IL_0C9E;
			case 82:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⁂㝄≆⡈㽊⡌⭎ݐ㙒❔\u2456じ㑚㍜", num)))
				{
					num2 = 32;
					continue;
				}
				goto IL_075F;
			case 83:
				goto IL_044E;
			case 84:
				spr_u1A.ᜀ(PivotPageAreaFieldsOrderType.OverThenDown);
				num2 = 48;
				continue;
			case 85:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("❂ⱄ㑆⡈⥊⅌⩎ᝐ㩒ご㭖㵘\u175a㑜ⱞᕠ", num)))
				{
					num2 = 5;
					continue;
				}
				goto IL_064B;
			case 86:
				goto IL_0A49;
			case 87:
				goto IL_0C29;
			case 88:
				return;
			case 89:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("❂⑄㍆⡈ࡊⱌ㽎═㩒㩔㥖", num)))
				{
					num2 = 21;
					continue;
				}
				goto IL_1358;
			case 90:
				goto IL_0551;
			case 91:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("≂㙄㍆ⱈ㥊\u244c㱎㩐ݒ㩔⍖㡘㝚⹜", num)))
				{
					num2 = 65;
					continue;
				}
				goto IL_051B;
			case 92:
				A_1.IsRowGrand = XmlConvert.ToBoolean(A_0.Value);
				num2 = 86;
				continue;
			case 93:
				goto IL_0AD4;
			case 94:
				spr_u1A.\u1712(XmlConvert.ToBoolean(A_0.Value));
				num2 = 99;
				continue;
			case 95:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⁂⩄⩆㥈⩊⹌㭎", num)))
				{
					num2 = 17;
					continue;
				}
				goto IL_031D;
			case 96:
				goto IL_08B1;
			case 97:
				goto IL_1644;
			case 98:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⩂ㅄ≆⑈ᭊ㽌♎㽐❒Ŕ㹖ⵘ㝚㡜ⱞ", num)))
				{
					num2 = 45;
					continue;
				}
				goto IL_044E;
			case 99:
				goto IL_0F52;
			case 100:
				spr_u1A.ᜆ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 26;
				continue;
			case 101:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("❂⑄㍆⡈ъ⍌ᵎ㹐\u2452♔", num)))
				{
					num2 = 43;
					continue;
				}
				goto IL_0FF1;
			case 102:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⹂⁄㕆⹈⹊ь㭎㑐㹒", num)))
				{
					num2 = 4;
					continue;
				}
				goto IL_0B40;
			case 103:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("╂ⱄ≆╈⽊Ō♎≐❒\u0654㡖⭘⽚ᱜⱞɠ٢\u0b64\u0366hժ੬", num)))
				{
					num2 = 100;
					continue;
				}
				goto IL_0D4B;
			case 104:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⹂い⭆㵈≊㵌⍎㑐ᕒ㱔㉖㕘㽚᭜㙞ൠᝢdᕦ\u1a68", num)))
				{
					num2 = 39;
					continue;
				}
				goto IL_1573;
			case 105:
				flag3 = new bool?(XmlConvert.ToBoolean(A_0.Value));
				num2 = 23;
				continue;
			case 106:
				goto IL_1358;
			case 107:
				spr_u1A.\u1713(XmlConvert.ToBoolean(A_0.Value));
				num2 = 154;
				continue;
			case 108:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("≂㕄㝆╈㉊\u0c4c⍎㡐㑒㭔㩖㱘㕚⥜ᥞ\u0e60ᅢࡤ٦ᵨᡪ", num)))
				{
					num2 = 119;
					continue;
				}
				goto IL_0551;
			case 109:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("≂㕄㝆╈㉊ᵌ⹎═❒ご╖㝘ᵚ㉜ⵞౠɢᅤᑦ", num)))
				{
					num2 = 137;
					continue;
				}
				goto IL_091D;
			case 110:
				goto IL_07B4;
			case 111:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("あⵄ⡆㹈\u0e4a㽌㵎㹐⅒", num)))
				{
					num2 = 117;
					continue;
				}
				goto IL_07B4;
			case 112:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㙂㕄⍆⡈㽊⡌⭎ݐ㙒❔\u2456じ㑚㍜", num)))
				{
					num2 = 136;
					continue;
				}
				goto IL_0A7F;
			case 113:
				spr_u1A.ᜄ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 64;
				continue;
			case 114:
				spr_u1A.\u1715(XmlConvert.ToBoolean(A_0.Value));
				num2 = 157;
				continue;
			case 115:
				goto IL_0AD4;
			case 116:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("≂㕄㝆╈㉊ᩌ♎㕐❒㵔ὖ㱘㉚㩜㝞ᕠ╢\u0a64ᕦѨ੪ᥬᱮ", num)))
				{
					num2 = 30;
					continue;
				}
				goto IL_0A13;
			case 117:
				A_1.DisplayErrorString = XmlConvert.ToBoolean(A_0.Value);
				num2 = 110;
				continue;
			case 118:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⁂⩄⭆ň⹊ⱌ⭎㑐⅒ᙔ㙖⥘⽚㑜ぞའ", num)))
				{
					num2 = 132;
					continue;
				}
				goto IL_16CB;
			case 119:
				spr_u1A.ᜈ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 90;
				continue;
			case 120:
				goto IL_0A13;
			case 121:
			{
				bool flag;
				if (flag)
				{
					num2 = 84;
					continue;
				}
				goto IL_12A8;
			}
			case 122:
				goto IL_1027;
			case 123:
				goto IL_067E;
			case 124:
				spr_u1A.ᜀ(XmlConvert.ToInt32(A_0.Value));
				num2 = 33;
				continue;
			case 125:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("あⵄ⡆㹈\u034a⡌⹎㕐㙒❔\u2456", num)))
				{
					if (true)
					{
					}
					num2 = 49;
					continue;
				}
				goto IL_15A9;
			case 126:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("♂⭄♆⭈❊⡌\u0b4e⍐㩒㥔㭖", num)))
				{
					num2 = 37;
					continue;
				}
				goto IL_1644;
			case 127:
				if (xlsWorkbook.Options == ExcelParseOptions.DoNotParsePivotTable)
				{
					num2 = 20;
					continue;
				}
				num2 = 52;
				continue;
			case 128:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("≂㙄㍆ⱈ㥊\u244c㱎㩐ݒ㩔⍖㡘㝚⹜", num)))
				{
					num2 = 55;
					continue;
				}
				goto IL_08E7;
			case 129:
				goto IL_0B40;
			case 130:
				goto IL_037C;
			case 131:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⩂⭄⍆ⱈ╊㥌", num)))
				{
					num2 = 134;
					continue;
				}
				goto IL_0B98;
			case 132:
				spr_u1A.ᜂ(A_0.Value);
				num2 = 147;
				continue;
			case 133:
				goto IL_0AD4;
			case 134:
				spr_u1A.ᜀ(XmlConvert.ToUInt32(A_0.Value));
				num2 = 10;
				continue;
			case 135:
				goto IL_167A;
			case 136:
				spr_u1A.ᜂ(XmlConvert.ToByte(A_0.Value));
				num2 = 149;
				continue;
			case 137:
				spr_u1A.ᜃ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 155;
				continue;
			case 138:
				if (flag3 == null)
				{
					num2 = 54;
					continue;
				}
				num2 = 75;
				continue;
			case 139:
				goto IL_0FF1;
			case 140:
				A_1.ShowColumnGrand = XmlConvert.ToBoolean(A_0.Value);
				num2 = 130;
				continue;
			case 141:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⁂⩄⭆\u0e48㥊ⱌⅎ㕐ݒ㩔⍖㡘㝚⹜", num)))
				{
					num2 = 140;
					continue;
				}
				goto IL_037C;
			case 142:
				A_1.CacheIndex = XmlConvert.ToInt32(A_0.Value);
				num2 = 161;
				continue;
			case 143:
				goto IL_13B0;
			case 144:
				goto IL_0EAD;
			case 145:
				A_1.CacheIndex = XmlConvert.ToInt32(A_0.Value);
				num2 = 42;
				continue;
			case 146:
				goto IL_15DF;
			case 147:
				goto IL_0702;
			case 148:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("あⵄ⡆㹈ي\u244c㱎≐㩒㭔ざ祘", num)))
				{
					num2 = 159;
					continue;
				}
				goto IL_0BF3;
			case 149:
				goto IL_0A7F;
			case 150:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⁂⩄⭆\u0e48㥊ⱌⅎ㕐ݒ㩔⍖㡘㝚⹜", num)))
				{
					num2 = 152;
					continue;
				}
				goto IL_067E;
			case 151:
				spr_u1A.\u1719(XmlConvert.ToBoolean(A_0.Value));
				num2 = 80;
				continue;
			case 152:
				A_1.IsColumnGrand = XmlConvert.ToBoolean(A_0.Value);
				num2 = 123;
				continue;
			case 153:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⹂ⱄ⥆ᭈ⹊⭌㵎㑐⁒㵔㙖㭘㝚㡜फ़Ѡᅢᙤ\u0e66٨ժ", num)))
				{
					num2 = 79;
					continue;
				}
				goto IL_1322;
			case 154:
				goto IL_0346;
			case 155:
				goto IL_091D;
			case 156:
				spr_u1A.ᜃ(A_0.Value);
				num2 = 63;
				continue;
			case 157:
				goto IL_0C9E;
			case 158:
				goto IL_08E7;
			case 159:
				A_1.DisplayNullString = XmlConvert.ToBoolean(A_0.Value);
				num2 = 59;
				continue;
			case 160:
				A_1.Name = A_0.Value;
				num2 = 36;
				continue;
			case 161:
				goto IL_1701;
			case 162:
				goto IL_064B;
			}
			goto IL_02D5;
			IL_031D:
			num2 = 138;
			continue;
			IL_0346:
			num2 = 98;
			continue;
			IL_037C:
			num2 = 118;
			continue;
			IL_03F6:
			num2 = 95;
			continue;
			IL_044E:
			num2 = 131;
			continue;
			IL_051B:
			num2 = 141;
			continue;
			IL_0551:
			num2 = 116;
			continue;
			IL_0587:
			num2 = 82;
			continue;
			IL_05BD:
			num2 = 104;
			continue;
			IL_05F3:
			num2 = 67;
			continue;
			IL_064B:
			num2 = 40;
			continue;
			IL_067E:
			num2 = 74;
			continue;
			IL_06B4:
			num2 = 89;
			continue;
			IL_0707:
			num2 = 68;
			continue;
			IL_075F:
			num2 = 112;
			continue;
			IL_07B4:
			num2 = 11;
			continue;
			IL_0820:
			num2 = 125;
			continue;
			IL_08B1:
			num2 = 85;
			continue;
			IL_08E7:
			num2 = 102;
			continue;
			IL_091D:
			num2 = 108;
			continue;
			IL_0A13:
			num2 = 91;
			continue;
			IL_0A49:
			num2 = 150;
			continue;
			IL_0A7F:
			num2 = 153;
			continue;
			IL_0AD4:
			num2 = 8;
			continue;
			IL_0B0A:
			num2 = 128;
			continue;
			IL_0B40:
			num2 = 24;
			continue;
			IL_0B98:
			num2 = 22;
			continue;
			IL_0BF3:
			num2 = 18;
			continue;
			IL_0C29:
			num2 = 109;
			continue;
			IL_0C9E:
			num2 = 62;
			continue;
			IL_0CF3:
			num2 = 58;
			continue;
			IL_0D4B:
			A_0.Read();
			spr\u2005.ᜍ(A_0, A_1);
			spr\u2005.ᜌ(A_0, A_1);
			spr\u2005.ᜋ(A_0, A_1);
			spr\u2005.ᜊ(A_0, A_1);
			spr\u2005.ᜉ(A_0, A_1);
			spr\u2005.ᜈ(A_0, A_1);
			spr\u2005.ᜇ(A_0, A_1);
			spr\u2005.ᜅ(A_0, A_1);
			spr\u2005.ᜏ(A_0, A_1);
			spr\u2005.ᜃ(A_0, A_1);
			spr\u2005.ᜐ(A_0, A_1);
			spr\u2005.ᜂ(A_0, A_1);
			spr\u2005.ᜁ(A_0, A_1);
			spr\u2005.ᜀ(A_0, A_1);
			spr\u2005.ᜎ(A_0, A_1);
			A_1.ReportFilters = new CollectionExtended<PivotReportFilter>();
			pivotReportFilter = new PivotReportFilter();
			num3 = 0;
			num2 = 135;
			continue;
			IL_0EAD:
			num2 = 13;
			continue;
			IL_0EE0:
			num2 = 41;
			continue;
			IL_0F52:
			num2 = 126;
			continue;
			IL_0FF1:
			num2 = 72;
			continue;
			IL_1027:
			num2 = 148;
			continue;
			IL_105D:
			num2 = 7;
			continue;
			IL_10B5:
			num2 = 73;
			continue;
			IL_12A8:
			num2 = 60;
			continue;
			IL_1322:
			num2 = 0;
			continue;
			IL_1358:
			num2 = 101;
			continue;
			IL_13B0:
			flag3 = null;
			flag2 = null;
			num2 = 51;
			continue;
			IL_152E:
			flag2 = new bool?(XmlConvert.ToBoolean(A_0.Value));
			num2 = 44;
			continue;
			IL_1573:
			num2 = 103;
			continue;
			IL_15A9:
			num2 = 111;
			continue;
			IL_15DF:
			A_1.ReportFilters.Add(pivotReportFilter);
			num3++;
			num2 = 15;
			continue;
			IL_1644:
			num2 = 81;
			continue;
			IL_167A:
			num2 = 70;
			continue;
			IL_1701:
			num2 = 69;
		}
		IL_0950:
		A_0.MoveToElement();
		XlsWorksheet worksheet;
		worksheet.PreservePivotTables.Add(ShapeParser.ReadNodeAsStream(A_0));
		return;
		IL_10B0:
		goto IL_0950;
		IL_02D5:
		spr_u1A = A_1.Options as spr\u1A79;
		worksheet = A_1.Worksheet;
		xlsWorkbook = worksheet.Workbook as XlsWorkbook;
		num2 = 127;
		goto IL_0042;
		IL_16CB:
		num2 = 19;
		goto IL_0042;
	}

	// Token: 0x06002F81 RID: 12161 RVA: 0x001AC8C4 File Offset: 0x001AB8C4
	private static void ᜐ(XmlReader A_0, XlsPivotTable A_1)
	{
		int num = 6;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.LocalName != RecordTableEnumerator.b("弻嘽ℿぁぃE❇㡉⅋⽍\u244f⅑", num))
				{
					num2 = 1;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A6;
				default:
					goto IL_00D7;
				}
				break;
			case 1:
				return;
			case 2:
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				if (true)
				{
				}
				num2 = 0;
				continue;
			case 3:
				goto IL_0046;
			case 4:
				goto IL_00BF;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			IL_00A6:
			num2 = 2;
		}
		IL_0046:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬻䰽⤿㙁⅃㑅", num));
		IL_00BF:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰻圽㘿ⵁぃቅ⥇⡉⁋⭍", num));
		IL_00D7:
		if (false)
		{
		}
		Stream stream = ShapeParser.ReadNodeAsStream(A_0);
		A_1.PreservedElements.Add(RecordTableEnumerator.b("弻嘽ℿぁぃE❇㡉⅋⽍\u244f⅑", num), stream);
	}

	// Token: 0x06002F82 RID: 12162 RVA: 0x001AC9D0 File Offset: 0x001AB9D0
	private static void ᜏ(XmlReader A_0, XlsPivotTable A_1)
	{
		int num = 11;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 1:
				if (A_0.LocalName != RecordTableEnumerator.b("❀ⱂ㝄⩆⡈㽊㹌", num))
				{
					num2 = 0;
					continue;
				}
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009E;
				default:
					goto IL_00D7;
				}
				break;
			case 2:
				goto IL_00B7;
			case 3:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 1;
				continue;
			case 4:
				goto IL_0046;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			IL_009E:
			num2 = 3;
		}
		IL_0046:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙀ㅂⱄ㍆ⱈ㥊", num));
		IL_00B7:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅀ⩂㍄⡆㵈Ὂⱌⵎ㵐㙒", num));
		IL_00D7:
		if (false)
		{
		}
		Stream stream = ShapeParser.ReadNodeAsStream(A_0);
		A_1.PreservedElements.Add(RecordTableEnumerator.b("❀ⱂ㝄⩆⡈㽊㹌", num), stream);
	}

	// Token: 0x06002F83 RID: 12163 RVA: 0x001ACADC File Offset: 0x001ABADC
	private static void ᜎ(XmlReader A_0, XlsPivotTable A_1)
	{
		int num = 19;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.LocalName != RecordTableEnumerator.b("⽈≊⅌㭎㑐⅒♔", num))
				{
					num2 = 4;
					continue;
				}
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009E;
				default:
					goto IL_00D7;
				}
				break;
			case 1:
				goto IL_0046;
			case 2:
				goto IL_00B7;
			case 4:
				return;
			case 5:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 0;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			IL_009E:
			num2 = 5;
		}
		IL_0046:
		throw new ArgumentNullException(RecordTableEnumerator.b("㹈㥊\u244c㭎㑐⅒", num));
		IL_00B7:
		throw new ArgumentNullException(RecordTableEnumerator.b("㥈≊㭌⁎═ݒ㑔㕖㕘㹚", num));
		IL_00D7:
		if (false)
		{
		}
		Stream stream = ShapeParser.ReadNodeAsStream(A_0);
		A_1.PreservedElements.Add(RecordTableEnumerator.b("⽈≊⅌㭎㑐⅒♔", num), stream);
	}

	// Token: 0x06002F84 RID: 12164 RVA: 0x001ACBE8 File Offset: 0x001ABBE8
	private static void ᜍ(XmlReader A_0, XlsPivotTable A_1)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				text = null;
				int num2 = 16;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01A1;
						default:
							if (false)
							{
							}
							A_1.RowsPerPage = XmlConvert.ToInt32(A_0.Value);
							num2 = 14;
							continue;
						}
						break;
					case 1:
						goto IL_01A1;
					case 2:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("娻圽㈿ㅁぃๅⵇ⭉⡋⭍≏Q㭓⅕", num)))
						{
							num2 = 10;
							continue;
						}
						goto IL_0249;
					case 3:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("娻圽㈿ㅁぃɅ⥇㹉ⵋ\u0d4d㽏㹑", num)))
						{
							num2 = 12;
							continue;
						}
						goto IL_0349;
					case 4:
						text = A_0.Value;
						num2 = 17;
						continue;
					case 5:
						goto IL_00E2;
					case 6:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("娻圽㈿ㅁぃɅ⥇㹉ⵋᱍ㽏║", num)))
						{
							num2 = 9;
							continue;
						}
						goto IL_01C8;
					case 7:
						if (text == null)
						{
							num2 = 13;
							continue;
						}
						num2 = 22;
						continue;
					case 8:
						goto IL_02A4;
					case 9:
						A_1.FirstDataRow = XmlConvert.ToInt32(A_0.Value);
						num2 = 15;
						continue;
					case 10:
						A_1.FirstHeaderRow = XmlConvert.ToInt32(A_0.Value);
						num2 = 23;
						continue;
					case 11:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("主嬽☿", num)))
						{
							num2 = 4;
							continue;
						}
						goto IL_02A9;
					case 12:
						A_1.FirstDataCol = XmlConvert.ToInt32(A_0.Value);
						num2 = 8;
						continue;
					case 13:
						goto IL_02C7;
					case 14:
						goto IL_00A2;
					case 15:
						goto IL_01C8;
					case 16:
						if (A_0 == null)
						{
							num2 = 19;
							continue;
						}
						num2 = 21;
						continue;
					case 17:
						goto IL_02A9;
					case 18:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("主儽㜿ቁ╃ⅅⵇ\u0949⍋㭍㹏♑", num)))
						{
							num2 = 0;
							continue;
						}
						goto IL_00A2;
					case 19:
						goto IL_009D;
					case 20:
						A_1.ColumnsPerPage = XmlConvert.ToInt32(A_0.Value);
						num2 = 5;
						continue;
					case 21:
						if (A_1 == null)
						{
							num2 = 1;
							continue;
						}
						num2 = 11;
						continue;
					case 22:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("弻儽ⰿቁ╃ⅅⵇ\u0949⍋㭍㹏♑", num)))
						{
							num2 = 20;
							continue;
						}
						goto IL_00E2;
					case 23:
						goto IL_0249;
					}
					break;
					IL_00A2:
					num2 = 2;
					continue;
					IL_00E2:
					num2 = 18;
					continue;
					IL_01C8:
					num2 = 3;
					continue;
					IL_0249:
					if (true)
					{
					}
					num2 = 6;
					continue;
					IL_02A9:
					num2 = 7;
				}
			}
			IL_009D:
			throw new ArgumentNullException(RecordTableEnumerator.b("主嬽ℿ♁⅃㑅", num));
			IL_01A1:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰻圽㘿ⵁぃቅ⥇⡉⁋⭍", num));
			IL_02A4:
			goto IL_0349;
			IL_02C7:
			throw new Exception(RecordTableEnumerator.b("渻嬽☿❁㙃⍅♇⥉⥋", num));
			IL_0349:
			XlsWorkbook workbook = A_1.Workbook;
			FormulaUtil formulaUtil = workbook.DataHolder.\u1718().ᜀ();
			Ptg[] array = formulaUtil.ᜃ(text);
			sprỜ sprỜ = array[0] as sprỜ;
			IWorksheet worksheet = A_1.Worksheet;
			A_1.Location = (CellRange)sprỜ.ᜀ(workbook, worksheet);
			A_0.Read();
			return;
		}
		}
	}

	// Token: 0x06002F85 RID: 12165 RVA: 0x001ACF8C File Offset: 0x001ABF8C
	private static void ᜌ(XmlReader A_0, XlsPivotTable A_1)
	{
		int num = 17;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0086:
			num2 = 7;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				num2 = 0;
				break;
			}
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_0101;
			case 2:
			{
				PivotTableFields pivotTableFields;
				int num3;
				XlsPivotField xlsPivotField = pivotTableFields[num3];
				spr\u2005.ᜀ(A_0, xlsPivotField, A_1);
				num3++;
				num2 = 1;
				continue;
			}
			case 3:
			{
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				PivotTableFields pivotTableFields = A_1.InternalFields;
				XlsPivotCache cache = A_1.Cache;
				cache.CacheFields;
				A_0.Read();
				int num3 = 0;
				num2 = 8;
				continue;
			}
			case 4:
				goto IL_00FF;
			case 5:
				goto IL_0126;
			case 6:
				goto IL_0079;
			case 7:
				if (A_0.LocalName == RecordTableEnumerator.b("㝆⁈㵊≌㭎ᝐ㩒ご㭖㵘", num))
				{
					num2 = 2;
					continue;
				}
				goto IL_0101;
			case 8:
				goto IL_0101;
			case 9:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 5;
					continue;
				}
				goto IL_0086;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 3;
			continue;
			IL_0101:
			num2 = 9;
		}
		IL_0079:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
		IL_00FF:
		throw new ArgumentNullException(RecordTableEnumerator.b("㝆⁈㵊≌㭎Ր㉒㝔㭖㱘", num));
		IL_0126:
		A_0.Read();
	}

	// Token: 0x06002F86 RID: 12166 RVA: 0x001AD11C File Offset: 0x001AC11C
	private static void ᜀ(XmlReader A_0, XlsPivotField A_1, XlsPivotTable A_2)
	{
		int num = 16;
		int num2 = 65;
		for (;;)
		{
			bool flag;
			switch (num2)
			{
			case 0:
				goto IL_08AA;
			case 1:
				A_1.Name = A_0.Value;
				num2 = 9;
				continue;
			case 2:
				goto IL_069E;
			case 3:
				goto IL_05B1;
			case 4:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("⹅㱇㹉㱋瑍罏絑❓㕕し㽙ㅛ㽝\u135f䱡\u0b63ᙥ൧ѩᑫ\u036dᱯᑱ\u1b73ѵᕷ᭹ࡻൽ깿\ued81\uf683\ue185ꞇ黎ﲋﲍ\uf58f\uf391\uf093\ue595\uf097ﾙ鍊\uea9d춟캡讣钥颧骩骫膭\uddaf펱\uddb3\ud8b5", num))
				{
					num2 = 18;
					continue;
				}
				goto IL_07BC;
			case 5:
				goto IL_0392;
			case 6:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㍅♇⍉㵋㭍㕏ὑㅓ㭕㩗㽙⹛\u0e5d\u125fൡᑣ\u0365\u1a67ṩᕫ", num)))
				{
					num2 = 63;
					continue;
				}
				goto IL_0DD0;
			case 7:
				goto IL_02A7;
			case 8:
				goto IL_0E6C;
			case 9:
				goto IL_0876;
			case 10:
				goto IL_0805;
			case 11:
				A_1.ShowPageBreak = XmlConvert.ToBoolean(A_0.Value);
				num2 = 61;
				continue;
			case 12:
				A_1.Compact = XmlConvert.ToBoolean(A_0.Value);
				num2 = 0;
				continue;
			case 13:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("╅❇❉㱋⽍㍏♑", num)))
				{
					num2 = 12;
					continue;
				}
				goto IL_08AA;
			case 14:
				goto IL_0ACD;
			case 15:
				if (A_0.NodeType == XmlNodeType.None)
				{
					num2 = 53;
					continue;
				}
				num2 = 112;
				continue;
			case 16:
				A_1.ShowBlankRow = XmlConvert.ToBoolean(A_0.Value);
				num2 = 74;
				continue;
			case 17:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⹅ⅇ⹉⥋M㕏║ᵓ≕㵗㝙⽛", num)))
				{
					num2 = 98;
					continue;
				}
				goto IL_0E04;
			case 18:
				return;
			case 19:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⽅㱇⽉⅋ṍㅏ㕑ㅓᕕ㝗⽙㉛⩝", num)))
				{
					num2 = 93;
					continue;
				}
				goto IL_0392;
			case 20:
				goto IL_0C5B;
			case 21:
				if (true)
				{
				}
				A_1.IsAllDrilled = XmlConvert.ToBoolean(A_0.Value);
				num2 = 46;
				continue;
			case 22:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⭅ⵇ⭉㽋㭍≏㝑ቓ㽕㑗⹙㥛ⱝ", num)))
				{
					num2 = 90;
					continue;
				}
				goto IL_0B1F;
			case 23:
				A_1.IsShowAllItems = XmlConvert.ToBoolean(A_0.Value);
				num2 = 80;
				continue;
			case 24:
				goto IL_0A78;
			case 25:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 62;
					continue;
				}
				goto IL_037B;
			case 26:
				A_1.IsAutoShow = XmlConvert.ToBoolean(A_0.Value);
				num2 = 7;
				continue;
			case 27:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("≅㩇⭉⭋ᩍ㽏ᅑ㭓㩕", num)))
				{
					num2 = 42;
					continue;
				}
				goto IL_09D4;
			case 28:
				A_1.SubtotalTop = XmlConvert.ToBoolean(A_0.Value);
				num2 = 68;
				continue;
			case 29:
				if (A_2.Options.RowLayout == PivotTableLayoutType.Compact)
				{
					num2 = 52;
					continue;
				}
				goto IL_0E38;
			case 30:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㕅⁇╉㭋ṍ≏㵑\u2453\u1755⭗ᥙ㵛⹝ᑟୡ\u0b63ࡥ", num)))
				{
					num2 = 70;
					continue;
				}
				goto IL_04FC;
			case 31:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㕅⁇╉㭋ṍ≏㵑\u2453ɕㅗ⩙", num)))
				{
					num2 = 104;
					continue;
				}
				goto IL_0C27;
			case 32:
				A_1.CanDragToRow = XmlConvert.ToBoolean(A_0.Value);
				num2 = 3;
				continue;
			case 33:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㕅⁇╉㭋ཌྷ㱏㹑", num)))
				{
					num2 = 23;
					continue;
				}
				goto IL_0A4A;
			case 34:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⽅♇⥉⁋㭍㑏㝑ᩓ㍕⽗ፙ⡛㭝ൟᅡⵣࡥ\u2e67\u0369k\u1a6dᕯq", num)))
				{
					num2 = 55;
					continue;
				}
				goto IL_069E;
			case 35:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㕅❇㡉㡋ᩍ⥏≑ㅓ", num)))
				{
					num2 = 75;
					continue;
				}
				goto IL_0D65;
			case 36:
				goto IL_0842;
			case 37:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㕅㵇⡉㡋⅍\u244f㍑㡓ᕕ㥗⩙⡛㝝ཟౡ", num)))
				{
					num2 = 66;
					continue;
				}
				goto IL_0A78;
			case 38:
				goto IL_0E38;
			case 39:
				goto IL_07B7;
			case 40:
				A_1.CanDragToData = XmlConvert.ToBoolean(A_0.Value);
				num2 = 81;
				continue;
			case 41:
				goto IL_0B1F;
			case 42:
				A_1.CanDragToColumn = XmlConvert.ToBoolean(A_0.Value);
				num2 = 85;
				continue;
			case 43:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⽅♇㥉⥋㱍\u244fၑ㡓㝕㙗ㅙ๛ㅝ\u175f", num)))
				{
					num2 = 16;
					continue;
				}
				goto IL_0703;
			case 44:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_098E;
				default:
					if (false)
					{
					}
					if (A_1 == null)
					{
						num2 = 39;
						continue;
					}
					num2 = 71;
					continue;
				}
				break;
			case 45:
				goto IL_0E6C;
			case 46:
				goto IL_0273;
			case 47:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("≅⥇㹉ⵋࡍ㥏㝑㡓㉕", num)))
				{
					num2 = 89;
					continue;
				}
				goto IL_06CF;
			case 48:
				if (A_2.Options.RowLayout != PivotTableLayoutType.Outline)
				{
					num2 = 67;
					continue;
				}
				goto IL_0634;
			case 49:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⥅㵇㹉⁋❍㹏㝑", num)))
				{
					num2 = 102;
					continue;
				}
				goto IL_0E38;
			case 50:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("≅⥇㹉ⵋᵍ㽏❑♓㕕㵗ख़㍛ⱝᑟ", num)))
				{
					num2 = 105;
					continue;
				}
				goto IL_0C5B;
			case 51:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("≅㩇⭉⭋ᩍ㽏ɑ㕓ㅕ㵗", num)))
				{
					num2 = 72;
					continue;
				}
				goto IL_05E5;
			case 52:
				goto IL_0634;
			case 53:
				return;
			case 54:
				return;
			case 55:
				A_1.ShowNewItemsInFilter = XmlConvert.ToBoolean(A_0.Value);
				num2 = 2;
				continue;
			case 56:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("≅ⵇⱉⵋ㭍㱏♑ᕓ≕ⱗ⡙㕛㱝ᕟᙡţ≥\u1a67\u0369kɭ⍯ٱᕳɵᵷ", num)))
				{
					num2 = 113;
					continue;
				}
				goto IL_0920;
			case 57:
				A_1.NumberFormatIndex = XmlConvert.ToInt32(A_0.Value);
				num2 = 36;
				continue;
			case 58:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("❅ぇ⍉㽋", num)))
				{
					num2 = 100;
					continue;
				}
				goto IL_0805;
			case 59:
				goto IL_0E04;
			case 60:
				num2 = 96;
				continue;
			case 61:
				goto IL_04C8;
			case 62:
				num2 = 84;
				continue;
			case 63:
				A_1.Caption = A_0.Value;
				num2 = 87;
				continue;
			case 64:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("≅㩇⭉⭋ō㙏㑑", num)))
				{
					num2 = 91;
					continue;
				}
				goto IL_0554;
			case 66:
				A_1.SubtotalCaption = A_0.Value;
				num2 = 24;
				continue;
			case 67:
				num2 = 29;
				continue;
			case 68:
				goto IL_021E;
			case 69:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("⹅㱇㹉㱋瑍罏絑❓㕕し㽙ㅛ㽝\u135f䱡\u0b63ᙥ൧ѩᑫ\u036dᱯᑱ\u1b73ѵᕷ᭹ࡻൽ깿\ued81\uf683\ue185ꞇ黎ﲋﲍ\uf58f\uf391\uf093\ue595\uf097ﾙ鍊\uea9d춟캡讣钥颧骩骫膭\uddaf펱\uddb3\ud8b5", num))
				{
					num2 = 54;
					continue;
				}
				goto IL_037B;
			case 70:
				A_1.ShowPropAsCaption = XmlConvert.ToBoolean(A_0.Value);
				num2 = 97;
				continue;
			case 71:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⡅⥇❉⥋", num)))
				{
					num2 = 1;
					continue;
				}
				goto IL_0876;
			case 72:
				A_1.CanDragToPage = XmlConvert.ToBoolean(A_0.Value);
				num2 = 99;
				continue;
			case 73:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("❅⑇♉ࡋ㱍㥏㹑㡓㍕㱗", num)))
				{
					num2 = 21;
					continue;
				}
				goto IL_0273;
			case 74:
				goto IL_0703;
			case 75:
				A_1.SortType = new PivotFieldSortType?((PivotFieldSortType)Enum.Parse(typeof(PivotFieldSortType), A_0.Value, true));
				num2 = 88;
				continue;
			case 76:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("≅㩇⭉⭋ᩍ㽏ᙑ㕓≕㥗", num)))
				{
					num2 = 40;
					continue;
				}
				goto IL_041C;
			case 77:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⡅㵇❉\u0a4b⍍\u244f᭑こ", num)))
				{
					num2 = 57;
					continue;
				}
				goto IL_0842;
			case 78:
				if (flag)
				{
					num2 = 110;
					continue;
				}
				goto IL_0E6C;
			case 79:
				goto IL_0B4D;
			case 80:
				goto IL_0A4A;
			case 81:
				goto IL_041C;
			case 82:
				goto IL_0C27;
			case 83:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㕅⁇╉㭋\u0a4d≏㵑\u2453ቕ㝗ⵙ㉛ⵝ", num)))
				{
					num2 = 111;
					continue;
				}
				goto IL_0ACD;
			case 84:
				if (A_0.LocalName == RecordTableEnumerator.b("㙅ⅇ㱉⍋㩍ᙏ㭑ㅓ㩕㱗⥙", num))
				{
					num2 = 107;
					continue;
				}
				goto IL_037B;
			case 85:
				goto IL_09D4;
			case 86:
				goto IL_06CF;
			case 87:
				goto IL_0DD0;
			case 88:
				goto IL_0D65;
			case 89:
				A_1.DataField = XmlConvert.ToBoolean(A_0.Value);
				num2 = 86;
				continue;
			case 90:
				A_1.IsMeasureField = XmlConvert.ToBoolean(A_0.Value);
				num2 = 41;
				continue;
			case 91:
				A_1.CanDragOff = XmlConvert.ToBoolean(A_0.Value);
				num2 = 101;
				continue;
			case 92:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⽅♇㥉⥋㱍\u244fɑ㕓ㅕ㵗ᡙ⹛㭝şॡ", num)))
				{
					num2 = 11;
					continue;
				}
				goto IL_04C8;
			case 93:
				A_1.ItemsPerPage = XmlConvert.ToInt32(A_0.Value);
				num2 = 5;
				continue;
			case 94:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⭅㵇♉㡋❍⁏㹑ㅓὕⱗ㽙ㅛ൝՟\u0e61ţեᱧ\u0369\u036bmㅯṱᡳ\u1975\u0f77ό\u187b", num)))
				{
					num2 = 114;
					continue;
				}
				goto IL_0B4D;
			case 95:
				goto IL_01FD;
			case 96:
				if (A_0.LocalName == RecordTableEnumerator.b("㙅ⅇ㱉⍋㩍ᙏ㭑ㅓ㩕㱗", num))
				{
					num2 = 115;
					continue;
				}
				goto IL_07BC;
			case 97:
				goto IL_04FC;
			case 98:
				A_1.ShowNewItemsOnRefresh = !XmlConvert.ToBoolean(A_0.Value);
				num2 = 59;
				continue;
			case 99:
				goto IL_05E5;
			case 100:
				A_1.Axis = (AxisTypes)Enum.Parse(typeof(PivotAxisTypes2007), A_0.Value, false);
				num2 = 10;
				continue;
			case 101:
				goto IL_0554;
			case 102:
				A_1.ShowOutline = XmlConvert.ToBoolean(A_0.Value);
				num2 = 48;
				continue;
			case 103:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㕅㵇⡉㡋⅍\u244f㍑㡓ɕ㝗⩙", num)))
				{
					num2 = 28;
					continue;
				}
				goto IL_021E;
			case 104:
				A_1.ShowToolTip = XmlConvert.ToBoolean(A_0.Value);
				num2 = 82;
				continue;
			case 105:
				A_1.IsDataSourceSorted = XmlConvert.ToBoolean(A_0.Value);
				num2 = 20;
				continue;
			case 106:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("❅㵇㹉⍋ᵍ㡏㵑⍓", num)))
				{
					num2 = 26;
					continue;
				}
				goto IL_02A7;
			case 107:
				num2 = 69;
				continue;
			case 108:
				goto IL_0920;
			case 109:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("≅㩇⭉⭋ᩍ㽏Q㭓⅕", num)))
				{
					num2 = 32;
					continue;
				}
				goto IL_05B1;
			case 110:
				A_0.Read();
				num2 = 45;
				continue;
			case 111:
				A_1.ShowDropDown = XmlConvert.ToBoolean(A_0.Value);
				num2 = 14;
				continue;
			case 112:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 60;
					continue;
				}
				goto IL_07BC;
			case 113:
				A_1.IsDefaultDrill = XmlConvert.ToBoolean(A_0.Value);
				goto IL_098E;
			case 114:
				A_1.IsMultiSelected = XmlConvert.ToBoolean(A_0.Value);
				num2 = 79;
				continue;
			case 115:
				num2 = 4;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 95;
				continue;
			}
			num2 = 44;
			continue;
			IL_021E:
			num2 = 33;
			continue;
			IL_0273:
			num2 = 56;
			continue;
			IL_02A7:
			num2 = 58;
			continue;
			IL_037B:
			A_0.Read();
			num2 = 8;
			continue;
			IL_0392:
			num2 = 22;
			continue;
			IL_041C:
			num2 = 51;
			continue;
			IL_04C8:
			num2 = 19;
			continue;
			IL_04FC:
			num2 = 31;
			continue;
			IL_0554:
			num2 = 27;
			continue;
			IL_05B1:
			num2 = 17;
			continue;
			IL_05E5:
			num2 = 109;
			continue;
			IL_0634:
			A_2.Options.RowLayout = PivotTableLayoutType.Tabular;
			num2 = 38;
			continue;
			IL_069E:
			num2 = 43;
			continue;
			IL_06CF:
			num2 = 77;
			continue;
			IL_0703:
			num2 = 92;
			continue;
			IL_07BC:
			num2 = 25;
			continue;
			IL_0805:
			A_1.Subtotals = spr\u2005.ᜀ(A_0);
			num2 = 13;
			continue;
			IL_0842:
			num2 = 50;
			continue;
			IL_0876:
			num2 = 37;
			continue;
			IL_08AA:
			num2 = 64;
			continue;
			IL_0920:
			A_0.Read();
			flag = false;
			flag = spr\u2005.ᜁ(A_0, A_1);
			flag |= spr\u2005.ᜂ(A_0, A_1);
			num2 = 78;
			continue;
			IL_098E:
			num2 = 108;
			continue;
			IL_09D4:
			num2 = 76;
			continue;
			IL_0A4A:
			num2 = 83;
			continue;
			IL_0A78:
			num2 = 106;
			continue;
			IL_0ACD:
			num2 = 30;
			continue;
			IL_0B1F:
			num2 = 94;
			continue;
			IL_0B4D:
			num2 = 49;
			continue;
			IL_0C27:
			num2 = 35;
			continue;
			IL_0C5B:
			num2 = 73;
			continue;
			IL_0D65:
			num2 = 6;
			continue;
			IL_0DD0:
			num2 = 47;
			continue;
			IL_0E04:
			num2 = 34;
			continue;
			IL_0E38:
			num2 = 103;
			continue;
			IL_0E6C:
			num2 = 15;
		}
		IL_01FD:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
		IL_07B7:
		throw new ArgumentException(RecordTableEnumerator.b("㙅ⅇ㱉⍋㩍灏ᑑ㵓㍕㑗㹙", num));
	}

	// Token: 0x06002F87 RID: 12167 RVA: 0x001ADFB8 File Offset: 0x001ACFB8
	private static bool ᜂ(XmlReader A_0, XlsPivotField A_1)
	{
		int num = 6;
		int num2 = 4;
		for (;;)
		{
			IL_001D:
			switch (num2)
			{
			case 0:
				goto IL_005E;
			case 1:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				goto IL_00E7;
			case 2:
				goto IL_0046;
			case 3:
				if (A_0.LocalName != RecordTableEnumerator.b("崻䬽㐿ⵁᝃ⥅㩇㹉Ὃⵍ㽏≑ㅓ", num))
				{
					num2 = 5;
					continue;
				}
				num2 = 1;
				continue;
			case 5:
				return false;
			}
			while (A_0 != null)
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
					num2 = 3;
					goto IL_001D;
				}
			}
			num2 = 2;
		}
		IL_0046:
		throw new ArgumentNullException(RecordTableEnumerator.b("主嬽ℿ♁⅃㑅", num));
		IL_005E:
		if (true)
		{
		}
		throw new ArgumentException(RecordTableEnumerator.b("䰻圽㘿ⵁぃ晅\u0e47⍉⥋≍㑏", num));
		IL_00E7:
		Stream stream = ShapeParser.ReadNodeAsStream(A_0);
		A_1.PreservedAutoSort = stream;
		return true;
	}

	// Token: 0x06002F88 RID: 12168 RVA: 0x001AE0BC File Offset: 0x001AD0BC
	private static bool ᜁ(XmlReader A_0, XlsPivotField A_1)
	{
		int num = 12;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_014D;
			case 1:
				if (A_0.LocalName != RecordTableEnumerator.b("⭁ぃ⍅╇㥉", num))
				{
					num2 = 10;
					continue;
				}
				num2 = 7;
				continue;
			case 2:
				goto IL_00EF;
			case 4:
				goto IL_0058;
			case 5:
				goto IL_016D;
			case 6:
				goto IL_00B1;
			case 7:
				if (A_1 == null)
				{
					num2 = 12;
					continue;
				}
				A_0.Read();
				num2 = 6;
				continue;
			case 8:
				if (A_0.LocalName == RecordTableEnumerator.b("⭁ぃ⍅╇", num))
				{
					num2 = 11;
					continue;
				}
				goto IL_00EF;
			case 9:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 5;
					continue;
				}
				num2 = 8;
				continue;
			case 10:
				return false;
			case 11:
				spr\u2005.ᜀ(A_0, A_1);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B1;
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
				break;
			case 12:
				goto IL_018B;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 1;
			continue;
			IL_00EF:
			A_0.Read();
			num2 = 0;
			continue;
			IL_014D:
			num2 = 9;
			continue;
			IL_00B1:
			goto IL_014D;
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("ぁ⅃❅ⱇ⽉㹋", num));
		IL_016D:
		A_0.Read();
		return true;
		IL_018B:
		throw new ArgumentException(RecordTableEnumerator.b("㉁ⵃぅ❇㹉汋ࡍ㥏㝑㡓㉕", num));
	}

	// Token: 0x06002F89 RID: 12169 RVA: 0x001AE274 File Offset: 0x001AD274
	private static void ᜁ(XmlReader A_0, PivotDataField A_1)
	{
		int num = 1;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_005A;
			case 2:
				return;
			case 3:
				goto IL_00C0;
			case 4:
				A_0.MoveToAttribute(RecordTableEnumerator.b("䜶倸䴺刼䬾ቀ⭂⩄うࡈ㡊", num));
				A_1.ᜀ(A_0.Value);
				A_0.Read();
				num2 = 2;
				continue;
			}
			if (A_0.LocalName != RecordTableEnumerator.b("制䄸伺", num))
			{
				num2 = 1;
				continue;
			}
			A_0.Read();
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				num2 = 3;
				continue;
			}
			IL_00C0:
			if (!A_0.IsEmptyElement)
			{
				return;
			}
			if (true)
			{
			}
			num2 = 4;
		}
		IL_005A:
		throw new ArgumentException(RecordTableEnumerator.b("䔶尸娺夼娾㍀", num));
	}

	// Token: 0x06002F8A RID: 12170 RVA: 0x001AE374 File Offset: 0x001AD374
	private static void ᜀ(XmlReader A_0, PivotDataField A_1)
	{
		int num = 16;
		int num2 = 6;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				num2 = 7;
				continue;
			case 1:
				num2 = 2;
				continue;
			case 2:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 0;
					continue;
				}
				goto IL_00E4;
			}
			case 3:
				goto IL_00E4;
			case 4:
				goto IL_0074;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					spr\u2005.ᜁ(A_0, A_1);
					break;
				}
				num2 = 3;
				continue;
			case 7:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("⍅ぇ㹉", num))
				{
					num2 = 5;
					continue;
				}
				goto IL_00E4;
			}
			case 8:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 1;
					continue;
				}
				goto IL_00E4;
			case 9:
				goto IL_00E4;
			case 10:
				goto IL_0104;
			case 11:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 10;
					continue;
				}
				num2 = 8;
				continue;
			}
			if (A_0.LocalName != RecordTableEnumerator.b("⍅ぇ㹉K㵍\u244f", num))
			{
				num2 = 4;
				continue;
			}
			A_0.Read();
			num2 = 9;
			continue;
			IL_00E4:
			num2 = 11;
		}
		IL_0074:
		throw new ArgumentException(RecordTableEnumerator.b("㑅ⵇ⭉⡋⭍≏", num));
		IL_0104:
		A_0.Read();
	}

	// Token: 0x06002F8B RID: 12171 RVA: 0x001AE4F8 File Offset: 0x001AD4F8
	private static void ᜀ(XmlReader A_0, XlsPivotField A_1)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 26;
			spr\u1B6A spr_u1B6A;
			int num3;
			for (;;)
			{
				string text;
				switch (num2)
				{
				case 0:
					goto IL_05BE;
				case 1:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("♁", num)))
					{
						num2 = 32;
						continue;
					}
					goto IL_0237;
				case 2:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("ㅁ⁃", num)))
					{
						num2 = 40;
						continue;
					}
					goto IL_00FD;
				case 3:
				{
					bool flag = true;
					spr_u1B6A.ᜆ(XmlConvert.ToBoolean(A_0.Value));
					num2 = 4;
					continue;
				}
				case 4:
					goto IL_05E2;
				case 5:
					if (text == RecordTableEnumerator.b("♁⅃⁅⥇㽉⁋㩍", num))
					{
						num2 = 43;
						continue;
					}
					goto IL_036A;
				case 6:
					goto IL_036A;
				case 7:
					goto IL_00F8;
				case 8:
				{
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					num3 = 0;
					bool flag = false;
					spr_u1B6A = new spr\u1B6A();
					num2 = 35;
					continue;
				}
				case 9:
				{
					bool flag = true;
					spr_u1B6A.ᜀ(A_0.Value);
					num2 = 24;
					continue;
				}
				case 10:
					goto IL_0602;
				case 11:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㙁", num)))
					{
						num2 = 36;
						continue;
					}
					goto IL_026D;
				case 12:
				{
					bool flag = true;
					spr_u1B6A.ᜂ(XmlConvert.ToBoolean(A_0.Value));
					num2 = 16;
					continue;
				}
				case 13:
					num3 = XmlConvert.ToInt32(A_0.Value);
					num2 = 30;
					continue;
				case 14:
					return;
				case 15:
					goto IL_03CD;
				case 16:
					goto IL_0403;
				case 17:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⩁", num)))
					{
						num2 = 29;
						continue;
					}
					goto IL_03CD;
				case 18:
					goto IL_052A;
				case 19:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("ㅁ", num)))
					{
						num2 = 3;
						continue;
					}
					goto IL_0436;
				case 20:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⽁", num)))
					{
						num2 = 33;
						continue;
					}
					goto IL_0397;
				case 21:
					goto IL_0334;
				case 22:
				{
					bool flag;
					if (flag)
					{
						num2 = 10;
						continue;
					}
					goto IL_0607;
				}
				case 23:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_05E2;
					default:
						if (false)
						{
						}
						goto IL_0397;
					}
					break;
				case 24:
					goto IL_0133;
				case 25:
					goto IL_026D;
				case 27:
				{
					bool flag = true;
					spr_u1B6A.ᜄ(XmlConvert.ToBoolean(A_0.Value));
					num2 = 21;
					continue;
				}
				case 28:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("ⱁ", num)))
					{
						num2 = 9;
						continue;
					}
					goto IL_0133;
				case 29:
				{
					bool flag = true;
					spr_u1B6A.ᜃ(XmlConvert.ToBoolean(A_0.Value));
					num2 = 15;
					continue;
				}
				case 30:
					goto IL_02E4;
				case 31:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⽁", num)))
					{
						num2 = 37;
						continue;
					}
					goto IL_052A;
				case 32:
				{
					bool flag = true;
					spr_u1B6A.ᜁ(XmlConvert.ToBoolean(A_0.Value));
					num2 = 39;
					continue;
				}
				case 33:
				{
					bool flag = true;
					spr_u1B6A.ᜀ(XmlConvert.ToBoolean(A_0.Value));
					num2 = 23;
					continue;
				}
				case 34:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⑁", num)))
					{
						num2 = 12;
						continue;
					}
					goto IL_0403;
				case 35:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㩁", num)))
					{
						num2 = 13;
						continue;
					}
					goto IL_02E4;
				case 36:
				{
					num3 = -1;
					bool flag = true;
					text = A_0.Value;
					num2 = 5;
					continue;
				}
				case 37:
				{
					bool flag = true;
					spr_u1B6A.ᜀ(XmlConvert.ToBoolean(A_0.Value));
					num2 = 18;
					continue;
				}
				case 38:
					goto IL_00FD;
				case 39:
					goto IL_0237;
				case 40:
				{
					bool flag = true;
					spr_u1B6A.ᜅ(XmlConvert.ToBoolean(A_0.Value));
					num2 = 38;
					continue;
				}
				case 41:
					if (A_1.ItemOptions.ContainsKey(num3))
					{
						num2 = 14;
						continue;
					}
					num2 = 22;
					continue;
				case 42:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("❁", num)))
					{
						num2 = 27;
						continue;
					}
					goto IL_0334;
				case 43:
					text += RecordTableEnumerator.b("ㅁ", num);
					num2 = 6;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 7;
					continue;
				}
				num2 = 8;
				continue;
				IL_00FD:
				num2 = 20;
				continue;
				IL_0133:
				num2 = 19;
				continue;
				IL_0237:
				num2 = 42;
				continue;
				IL_026D:
				if (true)
				{
				}
				num2 = 41;
				continue;
				IL_02E4:
				num2 = 1;
				continue;
				IL_0334:
				num2 = 34;
				continue;
				IL_036A:
				spr_u1B6A.ᜀ((PivotItemType)Enum.Parse(typeof(XLSXPivotItemType), text, false));
				num2 = 25;
				continue;
				IL_0397:
				num2 = 11;
				continue;
				IL_03CD:
				num2 = 31;
				continue;
				IL_0403:
				num2 = 17;
				continue;
				IL_0436:
				num2 = 2;
				continue;
				IL_05E2:
				goto IL_0436;
				IL_052A:
				num2 = 28;
			}
			IL_00F8:
			throw new ArgumentNullException(RecordTableEnumerator.b("㕁㙃⽅㱇⽉㹋", num));
			IL_05BE:
			throw new ArgumentException(RecordTableEnumerator.b("㉁ⵃぅ❇㹉汋ࡍ㥏㝑㡓㉕", num));
			IL_0602:
			A_1.ᜀ(num3, spr_u1B6A);
			return;
			IL_0607:
			A_1.AddItemOption(num3);
			return;
		}
		}
	}

	// Token: 0x06002F8C RID: 12172 RVA: 0x001AEB14 File Offset: 0x001ADB14
	public static SubtotalTypes ᜀ(XmlReader A_0)
	{
		int num = 9;
		int num2 = 25;
		for (;;)
		{
			SubtotalTypes subtotalTypes;
			switch (num2)
			{
			case 0:
				goto IL_00F3;
			case 1:
				subtotalTypes |= spr\u2005.ᜀ(SubtotalTypes.Min, A_0.Value);
				num2 = 14;
				continue;
			case 2:
				goto IL_00F8;
			case 3:
				goto IL_049D;
			case 4:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("刾\u2040㭂ᙄ㉆⭈㽊≌㭎ぐ㽒", num)))
				{
					num2 = 17;
					continue;
				}
				goto IL_04C0;
			case 5:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䰾㕀❂ń≆㽈ᭊṌ㩎㍐❒㩔⍖㡘㝚", num)))
				{
					num2 = 18;
					continue;
				}
				goto IL_0282;
			case 6:
				goto IL_0282;
			case 7:
				goto IL_030C;
			case 8:
				subtotalTypes |= spr\u2005.ᜀ(SubtotalTypes.Counta, A_0.Value);
				num2 = 26;
				continue;
			case 9:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("尾⹀㙂⭄㍆ᩈ㹊⽌㭎㹐❒㑔㭖", num)))
				{
					num2 = 16;
					continue;
				}
				goto IL_00F8;
			case 10:
				subtotalTypes |= spr\u2005.ᜀ(SubtotalTypes.Varp, A_0.Value);
				num2 = 38;
				continue;
			case 11:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("尾⹀㙂⭄㍆ࡈᡊ㡌ⵎ═㱒⅔㙖㕘", num)))
				{
					num2 = 8;
					continue;
				}
				goto IL_034F;
			case 12:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("帾㝀⑂ᙄ㉆⭈㽊≌㭎ぐ㽒", num)))
				{
					num2 = 32;
					continue;
				}
				goto IL_03F7;
			case 13:
				goto IL_024E;
			case 14:
				goto IL_012C;
			case 15:
			{
				bool flag;
				if (!flag)
				{
					num2 = 22;
					continue;
				}
				goto IL_030C;
			}
			case 16:
				subtotalTypes |= spr\u2005.ᜀ(SubtotalTypes.Count, A_0.Value);
				num2 = 2;
				continue;
			case 17:
				subtotalTypes |= spr\u2005.ᜀ(SubtotalTypes.Max, A_0.Value);
				num2 = 30;
				continue;
			case 18:
				subtotalTypes |= spr\u2005.ᜀ(SubtotalTypes.Stdevp, A_0.Value);
				num2 = 6;
				continue;
			case 19:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("伾㍀ⱂ⅄㉆⩈㽊Ṍ㩎㍐❒㩔⍖㡘㝚", num)))
				{
					num2 = 27;
					continue;
				}
				goto IL_04F4;
			case 20:
				goto IL_0383;
			case 21:
				goto IL_03F7;
			case 22:
				if (true)
				{
				}
				subtotalTypes = SubtotalTypes.None;
				num2 = 7;
				continue;
			case 23:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䰾㕀❂ń≆㽈ᡊ㡌ⵎ═㱒⅔㙖㕘", num)))
				{
					num2 = 29;
					continue;
				}
				goto IL_0383;
			case 24:
			{
				bool flag = XmlConvert.ToBoolean(A_0.Value);
				num2 = 15;
				continue;
			}
			case 25:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_049D;
				}
				if (false)
				{
				}
				break;
			case 26:
				goto IL_034F;
			case 27:
				subtotalTypes |= spr\u2005.ᜀ(SubtotalTypes.Product, A_0.Value);
				num2 = 34;
				continue;
			case 28:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("嬾⑀╂⑄㉆╈㽊Ṍ㩎㍐❒㩔⍖㡘㝚", num)))
				{
					num2 = 24;
					continue;
				}
				goto IL_030C;
			case 29:
				subtotalTypes |= spr\u2005.ᜀ(SubtotalTypes.Stdev, A_0.Value);
				num2 = 20;
				continue;
			case 30:
				goto IL_04C0;
			case 31:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䰾㑀⹂ᙄ㉆⭈㽊≌㭎ぐ㽒", num)))
				{
					num2 = 39;
					continue;
				}
				goto IL_024E;
			case 32:
				subtotalTypes |= spr\u2005.ᜀ(SubtotalTypes.Average, A_0.Value);
				num2 = 21;
				continue;
			case 33:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䤾\u2040ㅂᙄ㉆⭈㽊≌㭎ぐ㽒", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_01FA;
			case 34:
				goto IL_04F4;
			case 35:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䤾\u2040ㅂᕄᑆ㱈⥊㥌⁎═㉒㥔", num)))
				{
					num2 = 10;
					continue;
				}
				return subtotalTypes;
			case 36:
				goto IL_01FA;
			case 37:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("刾⡀ⵂᙄ㉆⭈㽊≌㭎ぐ㽒", num)))
				{
					num2 = 1;
					continue;
				}
				goto IL_012C;
			case 38:
				return subtotalTypes;
			case 39:
				subtotalTypes |= spr\u2005.ᜀ(SubtotalTypes.Sum, A_0.Value);
				num2 = 13;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			subtotalTypes = SubtotalTypes.Default;
			num2 = 28;
			continue;
			IL_00F8:
			num2 = 23;
			continue;
			IL_012C:
			num2 = 19;
			continue;
			IL_01FA:
			num2 = 35;
			continue;
			IL_024E:
			num2 = 11;
			continue;
			IL_0282:
			num2 = 33;
			continue;
			IL_030C:
			num2 = 31;
			continue;
			IL_034F:
			num2 = 12;
			continue;
			IL_0383:
			num2 = 5;
			continue;
			IL_03F7:
			num2 = 4;
			continue;
			IL_049D:
			subtotalTypes |= spr\u2005.ᜀ(SubtotalTypes.Var, A_0.Value);
			num2 = 36;
			continue;
			IL_04C0:
			num2 = 37;
			continue;
			IL_04F4:
			num2 = 9;
		}
		IL_00F3:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴾⑀≂⅄≆㭈", num));
	}

	// Token: 0x06002F8D RID: 12173 RVA: 0x001AF04C File Offset: 0x001AE04C
	private static void ᜋ(XmlReader A_0, XlsPivotTable A_1)
	{
		int num = 16;
		int num2 = 18;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				int num3 = XmlConvert.ToInt32(A_0.Value);
				num2 = 7;
				continue;
			}
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_012D;
				default:
					goto IL_024A;
				}
				break;
			case 2:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 1;
					continue;
				}
				num2 = 5;
				continue;
			case 3:
				A_1.ShowDataFieldInRow = true;
				goto IL_012D;
			case 4:
				if (A_1 == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 11;
				continue;
			case 5:
				if (A_0.LocalName == RecordTableEnumerator.b("⁅ⅇ⽉⁋⩍", num))
				{
					num2 = 12;
					continue;
				}
				goto IL_013D;
			case 6:
				goto IL_013D;
			case 7:
				goto IL_0078;
			case 8:
				goto IL_0124;
			case 9:
				goto IL_0073;
			case 10:
				goto IL_01CB;
			case 11:
				if (A_0.LocalName != RecordTableEnumerator.b("㑅❇㵉\u0a4b❍㕏㹑こ╕", num))
				{
					num2 = 14;
					continue;
				}
				A_0.Read();
				num2 = 16;
				continue;
			case 12:
			{
				int num3 = -1;
				num2 = 13;
				continue;
			}
			case 13:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㹅", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_0078;
			case 14:
				return;
			case 15:
			{
				int num3;
				if (num3 == -2)
				{
					num2 = 3;
					continue;
				}
				if (true)
				{
				}
				A_1.PivotRowFields.Add(A_1.PivotFields[num3]);
				num2 = 10;
				continue;
			}
			case 16:
				goto IL_013D;
			case 17:
				goto IL_01CB;
			}
			if (A_0 == null)
			{
				num2 = 9;
				continue;
			}
			num2 = 4;
			continue;
			IL_0078:
			num2 = 15;
			continue;
			IL_012D:
			num2 = 17;
			continue;
			IL_013D:
			num2 = 2;
			continue;
			IL_01CB:
			A_0.Read();
			num2 = 6;
		}
		IL_0073:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⭉⡋⭍≏", num));
		IL_0124:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙅ⅇ㱉⍋㩍я㍑㙓㩕㵗", num));
		IL_024A:
		if (false)
		{
		}
		A_0.Read();
	}

	// Token: 0x06002F8E RID: 12174 RVA: 0x001AF2B0 File Offset: 0x001AE2B0
	private static void ᜊ(XmlReader A_0, XlsPivotTable A_1)
	{
		int num = 15;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 1:
				if (A_0.LocalName != RecordTableEnumerator.b("㝄⡆㹈Ɋ㥌⩎㱐⁒", num))
				{
					num2 = 0;
					continue;
				}
				goto IL_00E0;
			case 2:
				goto IL_0062;
			case 3:
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				if (true)
				{
				}
				num2 = 1;
				continue;
			case 4:
				goto IL_00DE;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0062;
			default:
				if (false)
				{
				}
				if (A_0 == null)
				{
					num2 = 2;
				}
				else
				{
					num2 = 3;
				}
				break;
			}
		}
		IL_0062:
		throw new ArgumentNullException(RecordTableEnumerator.b("㝄≆⡈⽊⡌㵎", num));
		IL_00DE:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕄⹆㽈⑊㥌᭎ぐㅒ㥔㉖", num));
		IL_00E0:
		A_1.RowItemsStream = ShapeParser.ReadNodeAsStream(A_0);
	}

	// Token: 0x06002F8F RID: 12175 RVA: 0x001AF3AC File Offset: 0x001AE3AC
	private static void ᜉ(XmlReader A_0, XlsPivotTable A_1)
	{
		int num = 6;
		int num2 = 8;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				num2 = 2;
				continue;
			case 1:
				goto IL_013B;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0161;
				}
				if (false)
				{
				}
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䐻", num)))
				{
					num2 = 13;
					continue;
				}
				goto IL_00F0;
			case 3:
				goto IL_00EE;
			case 4:
				if (A_0.LocalName == RecordTableEnumerator.b("娻圽┿⹁⁃", num))
				{
					num2 = 0;
					continue;
				}
				goto IL_00F0;
			case 5:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 6;
				continue;
			case 6:
				if (A_0.LocalName != RecordTableEnumerator.b("弻儽ⰿсⵃ⍅⑇⹉㽋", num))
				{
					num2 = 9;
					continue;
				}
				A_0.Read();
				num2 = 1;
				continue;
			case 7:
				goto IL_013B;
			case 9:
				return;
			case 10:
				goto IL_0068;
			case 11:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 12;
					continue;
				}
				num2 = 4;
				continue;
			case 12:
				goto IL_015B;
			case 13:
				A_1.ColFieldsOrder.Add((int)Convert.ToInt16(A_0.Value));
				num2 = 14;
				continue;
			case 14:
				goto IL_00F0;
			}
			if (A_0 == null)
			{
				num2 = 10;
				continue;
			}
			num2 = 5;
			continue;
			IL_00F0:
			A_0.Read();
			num2 = 7;
			continue;
			IL_013B:
			num2 = 11;
		}
		IL_0068:
		throw new ArgumentNullException(RecordTableEnumerator.b("主嬽ℿ♁⅃㑅", num));
		IL_00EE:
		goto IL_0161;
		IL_015B:
		A_0.Read();
		return;
		IL_0161:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰻圽㘿ⵁぃቅ⥇⡉⁋⭍", num));
	}

	// Token: 0x06002F90 RID: 12176 RVA: 0x001AF5A8 File Offset: 0x001AE5A8
	private static void ᜈ(XmlReader A_0, XlsPivotTable A_1)
	{
		int num = 19;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.LocalName != RecordTableEnumerator.b("⩈⑊⅌\u064e═㙒㡔\u2456", num))
				{
					num2 = 4;
					continue;
				}
				goto IL_00DD;
			case 1:
				goto IL_00DB;
			case 2:
				if (true)
				{
				}
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 0;
				continue;
			case 3:
				goto IL_0062;
			case 4:
				return;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0062;
			default:
				if (false)
				{
				}
				if (A_0 == null)
				{
					num2 = 3;
				}
				else
				{
					num2 = 2;
				}
				break;
			}
		}
		IL_0062:
		throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊ⱌ⭎㑐⅒", num));
		IL_00DB:
		throw new ArgumentNullException(RecordTableEnumerator.b("㥈≊㭌⁎═ݒ㑔㕖㕘㹚", num));
		IL_00DD:
		A_1.ColumnItemsStream = ShapeParser.ReadNodeAsStream(A_0);
	}

	// Token: 0x06002F91 RID: 12177 RVA: 0x001AF6A0 File Offset: 0x001AE6A0
	private static void ᜇ(XmlReader A_0, XlsPivotTable A_1)
	{
		int num = 2;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0117;
			case 1:
				spr\u2005.ᜆ(A_0, A_1);
				num2 = 10;
				continue;
			case 2:
			{
				if (A_0.LocalName != RecordTableEnumerator.b("䠷嬹嬻嬽ؿ⭁⅃⩅ⱇ㥉", num))
				{
					num2 = 12;
					continue;
				}
				PivotTableFields pivotFields = A_1.PivotFields;
				A_0.Read();
				num2 = 0;
				continue;
			}
			case 3:
				if (A_0.LocalName == RecordTableEnumerator.b("䠷嬹嬻嬽ؿ⭁⅃⩅ⱇ", num))
				{
					num2 = 1;
					continue;
				}
				goto IL_00B9;
			case 5:
				if (A_1 == null)
				{
					num2 = 7;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B4;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				break;
			case 6:
				goto IL_0117;
			case 7:
				goto IL_00B4;
			case 8:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 11;
					continue;
				}
				num2 = 3;
				continue;
			case 9:
				goto IL_0058;
			case 10:
				goto IL_00B9;
			case 11:
				goto IL_0137;
			case 12:
				return;
			}
			if (A_0 == null)
			{
				num2 = 9;
				continue;
			}
			if (true)
			{
			}
			num2 = 5;
			continue;
			IL_00B9:
			A_0.Read();
			num2 = 6;
			continue;
			IL_0117:
			num2 = 8;
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
		IL_00B4:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠷匹䨻儽㐿ᙁ╃⑅⑇⽉", num));
		IL_0137:
		A_0.Read();
	}

	// Token: 0x06002F92 RID: 12178 RVA: 0x001AF854 File Offset: 0x001AE854
	private static void ᜆ(XmlReader A_0, XlsPivotTable A_1)
	{
		int num = 6;
		int num2 = 13;
		for (;;)
		{
			PivotTableFields pivotFields;
			XlsPivotField xlsPivotField;
			int num3;
			switch (num2)
			{
			case 0:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("吻圽┿ぁ", num)))
				{
					num2 = 2;
					continue;
				}
				goto IL_0265;
			case 1:
				if (A_1 == null)
				{
					num2 = 14;
					continue;
				}
				pivotFields = A_1.PivotFields;
				xlsPivotField = null;
				num3 = 0;
				num2 = 11;
				continue;
			case 2:
				A_1.PivotPageFields.Add(xlsPivotField);
				num2 = 12;
				continue;
			case 3:
				num3 = XmlConvert.ToInt32(A_0.Value);
				num2 = 15;
				continue;
			case 4:
				xlsPivotField.Caption = A_0.Value;
				num2 = 16;
				continue;
			case 5:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("唻䨽┿⽁", num)))
				{
					num2 = 6;
					continue;
				}
				goto IL_00D6;
			case 6:
				xlsPivotField.ItemIndex = XmlConvert.ToInt32(A_0.Value);
				num2 = 10;
				continue;
			case 7:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("弻弽〿", num)))
				{
					num2 = 4;
					continue;
				}
				goto IL_0078;
			case 8:
				goto IL_0073;
			case 9:
				goto IL_01F7;
			case 10:
				goto IL_00D6;
			case 11:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("娻刽\u243f", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_015D;
			case 12:
				goto IL_0265;
			case 14:
				goto IL_0123;
			case 15:
				goto IL_015D;
			case 16:
				IL_013C:
				goto IL_0078;
			case 17:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("刻弽ⴿ❁", num)))
				{
					num2 = 18;
					continue;
				}
				goto IL_01F7;
			case 18:
				xlsPivotField.Name = A_0.Value;
				num2 = 9;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 8;
				continue;
			}
			num2 = 1;
			continue;
			IL_0078:
			num2 = 5;
			continue;
			IL_0265:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_013C;
			default:
				goto IL_027B;
			}
			IL_00D6:
			num2 = 0;
			continue;
			IL_015D:
			xlsPivotField = pivotFields[num3];
			xlsPivotField.FieldIndex = num3;
			num2 = 17;
			continue;
			IL_01F7:
			num2 = 7;
		}
		IL_0073:
		throw new ArgumentNullException(RecordTableEnumerator.b("主嬽ℿ♁⅃㑅", num));
		IL_0123:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰻圽㘿ⵁぃቅ⥇⡉⁋⭍", num));
		IL_027B:
		if (false)
		{
		}
		if (true)
		{
		}
	}

	// Token: 0x06002F93 RID: 12179 RVA: 0x001AFAEC File Offset: 0x001AEAEC
	private static void ᜅ(XmlReader A_0, XlsPivotTable A_1)
	{
		int num = 10;
		int num2 = 10;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				if (A_0.LocalName != RecordTableEnumerator.b("\u243f⍁ぃ❅\u0e47⍉⥋≍㑏⅑", num))
				{
					num2 = 6;
					continue;
				}
				PivotDataFields dataFields = A_1.DataFields;
				A_0.Read();
				num2 = 5;
				continue;
			}
			case 1:
				goto IL_00BF;
			case 2:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 7;
					continue;
				}
				num2 = 3;
				continue;
			case 3:
				if (A_0.LocalName == RecordTableEnumerator.b("\u243f⍁ぃ❅\u0e47⍉⥋≍㑏", num))
				{
					num2 = 9;
					continue;
				}
				goto IL_00C4;
			case 4:
				goto IL_0060;
			case 5:
				goto IL_0122;
			case 6:
				return;
			case 7:
				goto IL_0142;
			case 8:
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BF;
				default:
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			case 9:
			{
				PivotDataField pivotDataField = spr\u2005.ᜄ(A_0, A_1);
				PivotDataFields dataFields;
				dataFields.Add(pivotDataField);
				num2 = 11;
				continue;
			}
			case 11:
				goto IL_00C4;
			case 12:
				goto IL_0122;
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				num2 = 4;
				continue;
			}
			num2 = 8;
			continue;
			IL_00C4:
			A_0.Read();
			num2 = 12;
			continue;
			IL_0122:
			num2 = 2;
		}
		IL_0060:
		throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
		IL_00BF:
		throw new ArgumentNullException(RecordTableEnumerator.b("〿⭁㉃⥅㱇ṉⵋⱍ㱏㝑", num));
		IL_0142:
		A_0.Read();
	}

	// Token: 0x06002F94 RID: 12180 RVA: 0x001AFCAC File Offset: 0x001AECAC
	private static PivotDataField ᜄ(XmlReader A_0, XlsPivotTable A_1)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 12;
			PivotDataField pivotDataField;
			for (;;)
			{
				sprᾷ sprᾷ;
				string text;
				SubtotalTypes subtotalTypes;
				int num3;
				XlsPivotField xlsPivotField;
				switch (num2)
				{
				case 0:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("夶䰸嘺笼刾㕀\u0a42⅄", num)))
					{
						num2 = 37;
						continue;
					}
					goto IL_0262;
				case 1:
				{
					if (A_1 == null)
					{
						num2 = 34;
						continue;
					}
					bool isEmptyElement = A_0.IsEmptyElement;
					sprᾷ = A_1.Cache.CacheFields;
					text = null;
					subtotalTypes = SubtotalTypes.Default;
					num3 = 0;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0123;
					default:
						if (false)
						{
						}
						num2 = 27;
						continue;
					}
					break;
				}
				case 2:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䐶䰸夺䤼倾㕀≂⥄", num)))
					{
						num2 = 25;
						continue;
					}
					goto IL_03EE;
				case 3:
					goto IL_02AC;
				case 4:
					goto IL_025D;
				case 5:
					num2 = 26;
					continue;
				case 6:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("唶堸䠺堼社⡀♂⥄⍆", num)))
					{
						goto IL_0123;
					}
					goto IL_042F;
				case 7:
					goto IL_0262;
				case 8:
					pivotDataField.ShowDataAs = pivotDataField.ᜀ(A_0.Value);
					num2 = 21;
					continue;
				case 9:
					goto IL_03EE;
				case 10:
					A_0.Read();
					num2 = 4;
					continue;
				case 11:
					spr\u2005.ᜀ(A_0, pivotDataField);
					num2 = 35;
					continue;
				case 13:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("唶堸䠺堼瘾㕀♂⡄", num)))
					{
						num2 = 24;
						continue;
					}
					goto IL_00DB;
				case 14:
					num3 = XmlConvert.ToInt32(A_0.Value);
					num2 = 3;
					continue;
				case 15:
				{
					bool isEmptyElement;
					if (!isEmptyElement)
					{
						num2 = 22;
						continue;
					}
					return pivotDataField;
				}
				case 16:
					goto IL_00DB;
				case 17:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_01B0;
				}
				case 18:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䐶儸吺䨼笾\u2040㝂⑄ن㩈", num)))
					{
						num2 = 8;
						continue;
					}
					goto IL_00FE;
				case 19:
					goto IL_00D6;
				case 20:
					goto IL_042F;
				case 21:
					goto IL_00FE;
				case 22:
					A_0.Read();
					num2 = 31;
					continue;
				case 23:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 10;
						continue;
					}
					num2 = 28;
					continue;
				case 24:
					pivotDataField.BaseItem = XmlConvert.ToInt32(A_0.Value);
					num2 = 16;
					continue;
				case 25:
					subtotalTypes = (SubtotalTypes)Enum.Parse(typeof(PivotSubtotalTypes2007), A_0.Value, false);
					num2 = 9;
					continue;
				case 26:
				{
					string localName;
					if (localName == RecordTableEnumerator.b("制䄸伺焼䰾㕀", num))
					{
						num2 = 11;
						continue;
					}
					goto IL_01B0;
				}
				case 27:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("儶唸强", num)))
					{
						num2 = 14;
						continue;
					}
					goto IL_02AC;
				case 28:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 29;
						continue;
					}
					goto IL_01B0;
				case 29:
					num2 = 17;
					continue;
				case 30:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("夶堸嘺堼", num)))
					{
						num2 = 32;
						continue;
					}
					goto IL_0465;
				case 31:
					goto IL_01B0;
				case 32:
					text = A_0.Value;
					num2 = 33;
					continue;
				case 33:
					goto IL_0465;
				case 34:
					goto IL_04B9;
				case 35:
					goto IL_01B0;
				case 36:
					pivotDataField.BaseField = XmlConvert.ToInt32(A_0.Value);
					num2 = 20;
					continue;
				case 37:
					xlsPivotField.NumberFormatIndex = XmlConvert.ToInt32(A_0.Value);
					if (true)
					{
					}
					num2 = 7;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 19;
					continue;
				}
				num2 = 1;
				continue;
				IL_00DB:
				num2 = 15;
				continue;
				IL_00FE:
				num2 = 6;
				continue;
				IL_0123:
				num2 = 36;
				continue;
				IL_01B0:
				num2 = 23;
				continue;
				IL_0262:
				num2 = 2;
				continue;
				IL_02AC:
				xlsPivotField = new XlsPivotField(sprᾷ.ᜀ(num3), A_1);
				num2 = 30;
				continue;
				IL_03EE:
				pivotDataField = new PivotDataField(text, subtotalTypes, xlsPivotField);
				num2 = 18;
				continue;
				IL_042F:
				num2 = 13;
				continue;
				IL_0465:
				num2 = 0;
			}
			IL_00D6:
			throw new ArgumentNullException(RecordTableEnumerator.b("䔶尸娺夼娾㍀", num));
			IL_025D:
			return pivotDataField;
			IL_04B9:
			throw new ArgumentNullException(RecordTableEnumerator.b("䜶倸䴺刼䬾ᕀ≂❄⭆ⱈ", num));
		}
		}
	}

	// Token: 0x06002F95 RID: 12181 RVA: 0x001B01C4 File Offset: 0x001AF1C4
	private static void ᜃ(XmlReader A_0, XlsPivotTable A_1)
	{
		int num = 17;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0046;
			case 2:
				if (true)
				{
				}
				if (A_1 == null)
				{
					num2 = 5;
					continue;
				}
				num2 = 4;
				continue;
			case 3:
				return;
			case 4:
				if (!(A_0.LocalName != RecordTableEnumerator.b("⑆♈╊⥌♎═㩒㩔㥖㡘㝚᭜ぞ፠\u0e62Ѥ፦\u1a68", num)))
				{
					goto IL_00E0;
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
					num2 = 3;
					continue;
				}
				break;
			case 5:
				goto IL_00DE;
			}
			IL_003B:
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num2 = 2;
			continue;
			goto IL_003B;
		}
		IL_0046:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕆ⱈ⩊⥌⩎⍐", num));
		IL_00DE:
		throw new ArgumentNullException(RecordTableEnumerator.b("㝆⁈㵊≌㭎Ր㉒㝔㭖㱘", num));
		IL_00E0:
		Stream stream = ShapeParser.ReadNodeAsStream(A_0);
		A_1.PreservedElements.Add(RecordTableEnumerator.b("⑆♈╊⥌♎═㩒㩔㥖㡘㝚᭜ぞ፠\u0e62Ѥ፦\u1a68", num), stream);
	}

	// Token: 0x06002F96 RID: 12182 RVA: 0x001B02D4 File Offset: 0x001AF2D4
	private static void ᜂ(XmlReader A_0, XlsPivotTable A_1)
	{
		int num = 4;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 1:
				if (true)
				{
				}
				break;
			case 2:
				return;
			case 3:
				goto IL_00A2;
			case 4:
				if (A_1 == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 6;
				continue;
			case 5:
				goto IL_005A;
			case 6:
				if (A_0.LocalName != RecordTableEnumerator.b("䨹唻䠽⼿㙁\u0c43⽅ⵇ㡉ⵋ㱍㍏㩑㵓㍕⭗", num))
				{
					num2 = 2;
					continue;
				}
				num2 = 7;
				continue;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A2;
				default:
					if (false)
					{
					}
					if (A_1.PreservedElements != null)
					{
						num2 = 3;
						continue;
					}
					return;
				}
				break;
			case 8:
				goto IL_009D;
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			num2 = 4;
			continue;
			IL_00A2:
			A_0.MoveToElement();
			Stream stream = ShapeParser.ReadNodeAsStream(A_0);
			A_1.PreservedElements.Add(RecordTableEnumerator.b("䨹唻䠽⼿㙁\u0c43⽅ⵇ㡉ⵋ㱍㍏㩑㵓㍕⭗", num), stream);
			num2 = 0;
		}
		IL_005A:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻弽\u243f❁㙃", num));
		IL_009D:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨹唻䠽⼿㙁၃❅⩇♉⥋", num));
	}

	// Token: 0x06002F97 RID: 12183 RVA: 0x001B0420 File Offset: 0x001AF420
	private static void ᜁ(XmlReader A_0, XlsPivotTable A_1)
	{
		int num = 0;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0116;
			case 2:
				A_1.ShowRowStripes = XmlConvert.ToBoolean(A_0.Value);
				num2 = 21;
				continue;
			case 3:
				if (true)
				{
				}
				A_1.ShowColStripes = XmlConvert.ToBoolean(A_0.Value);
				num2 = 4;
				continue;
			case 4:
				goto IL_01CA;
			case 5:
				A_1.ShowColHeaderStyle = XmlConvert.ToBoolean(A_0.Value);
				num2 = 0;
				continue;
			case 6:
				goto IL_007F;
			case 7:
				goto IL_0114;
			case 8:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䔵倷唹䬻爽ℿㅁぃՅ❇♉㥋⍍㹏", num)))
				{
					num2 = 19;
					continue;
				}
				goto IL_0301;
			case 9:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䔵倷唹䬻紽⼿⹁\u0c43⍅⥇⹉⥋㱍⍏", num)))
				{
					num2 = 5;
					continue;
				}
				goto IL_0116;
			case 10:
				goto IL_0170;
			case 11:
				A_1.ShowRowHeaderStyle = XmlConvert.ToBoolean(A_0.Value);
				num2 = 15;
				continue;
			case 12:
				IL_0225:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䔵倷唹䬻紽⼿⹁ᝃ㉅㩇⍉㱋⭍⍏", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_01CA;
			case 13:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䔵倷唹䬻氽⼿㕁ᝃ㉅㩇⍉㱋⭍⍏", num)))
				{
					num2 = 2;
					continue;
				}
				goto IL_01FE;
			case 14:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䔵倷唹䬻氽⼿㕁\u0c43⍅⥇⹉⥋㱍⍏", num)))
				{
					num2 = 11;
					continue;
				}
				goto IL_02CD;
			case 15:
				goto IL_02CD;
			case 16:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("堵夷圹夻", num)))
				{
					num2 = 18;
					continue;
				}
				goto IL_029C;
			case 17:
				if (A_1 == null)
				{
					num2 = 7;
					continue;
				}
				num2 = 16;
				continue;
			case 18:
			{
				string value = A_0.Value;
				A_1.BuiltInStyle = new PivotBuiltInStyles?((PivotBuiltInStyles)Enum.Parse(typeof(PivotBuiltInStyles), value, false));
				num2 = 20;
				continue;
			}
			case 19:
				A_1.ShowLastCol = XmlConvert.ToBoolean(A_0.Value);
				num2 = 10;
				continue;
			case 20:
				goto IL_029C;
			case 21:
				goto IL_01FE;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 17;
			continue;
			IL_0116:
			num2 = 13;
			continue;
			IL_01CA:
			num2 = 8;
			continue;
			IL_01FE:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0225;
			default:
				if (false)
				{
				}
				num2 = 12;
				continue;
			}
			IL_029C:
			num2 = 14;
			continue;
			IL_02CD:
			num2 = 9;
		}
		IL_007F:
		throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷嬹堻嬽㈿", num));
		IL_0114:
		throw new ArgumentNullException(RecordTableEnumerator.b("䘵儷䰹医䨽ᐿ⍁♃⩅ⵇ", num));
		IL_0170:
		IL_0301:
		A_0.Read();
	}

	// Token: 0x06002F98 RID: 12184 RVA: 0x001B0738 File Offset: 0x001AF738
	private static void ᜀ(XmlReader A_0, XlsPivotTable A_1)
	{
		int num = 9;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_009A;
			case 1:
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 3;
				continue;
			case 3:
				if (A_0.LocalName != RecordTableEnumerator.b("䴾⹀㑂\u0d44⹆ⱈ㥊ⱌ㵎㉐㭒㱔㉖⩘๚⹜㹞٠٢", num))
				{
					num2 = 8;
					continue;
				}
				num2 = 7;
				continue;
			case 4:
				goto IL_0095;
			case 5:
				goto IL_00CD;
			case 6:
				goto IL_0052;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009A;
				default:
					if (false)
					{
					}
					if (A_1.PreservedElements != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_0136;
				}
				break;
			case 8:
				return;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 1;
			continue;
			IL_009A:
			A_0.MoveToElement();
			Stream stream = ShapeParser.ReadNodeAsStream(A_0);
			A_1.PreservedElements.Add(RecordTableEnumerator.b("䴾⹀㑂\u0d44⹆ⱈ㥊ⱌ㵎㉐㭒㱔㉖⩘๚⹜㹞٠٢", num), stream);
			num2 = 5;
		}
		IL_0052:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴾⑀≂⅄≆㭈", num));
		IL_0095:
		throw new ArgumentNullException(RecordTableEnumerator.b("伾⡀㕂⩄㍆ᵈ⩊⽌⍎㑐", num));
		IL_00CD:
		IL_0136:
		if (true)
		{
		}
	}

	// Token: 0x06002F99 RID: 12185 RVA: 0x001B0884 File Offset: 0x001AF884
	public static SubtotalTypes ᜀ(SubtotalTypes A_0, string A_1)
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
			if (XmlConvert.ToBoolean(A_1))
			{
				return A_0;
			}
			break;
		}
		if (true)
		{
		}
		return SubtotalTypes.None;
	}

	// Token: 0x0400154F RID: 5455
	private const int ᜀ = -2;

	// Token: 0x02000304 RID: 772
	private class ᜀ : IComparable
	{
		// Token: 0x06002F9A RID: 12186 RVA: 0x001B08CC File Offset: 0x001AF8CC
		public int ᜀ(object A_0)
		{
			int num;
			for (;;)
			{
				spr\u2005.ᜀ ᜀ = A_0 as spr\u2005.ᜀ;
				num = 1;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						if (ᜀ != null)
						{
							num2 = 1;
							continue;
						}
						return num;
					case 1:
						num = this.ᜂ.Compare(this.ᜀ, ᜀ.ᜀ);
						num2 = 4;
						continue;
					case 2:
						return num;
					case 3:
						num = this.ᜂ.Compare(this.ᜁ, ᜀ.ᜁ);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case 4:
						if (num == 0)
						{
							num2 = 3;
							continue;
						}
						return num;
					}
					break;
				}
			}
			return num;
		}

		// Token: 0x04001550 RID: 5456
		public object ᜀ;

		// Token: 0x04001551 RID: 5457
		public int ᜁ;

		// Token: 0x04001552 RID: 5458
		public IComparer ᜂ = new spr\u2005.ᜀ.ᜀ();

		// Token: 0x02000305 RID: 773
		private class ᜀ : IComparer
		{
			// Token: 0x06002F9C RID: 12188 RVA: 0x001B09CC File Offset: 0x001AF9CC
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

			// Token: 0x04001553 RID: 5459
			private IComparer ᜀ = Comparer<object>.Default;
		}
	}
}
