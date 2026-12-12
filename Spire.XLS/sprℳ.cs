using System;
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
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x0200023F RID: 575
internal class sprℳ
{
	// Token: 0x060022F1 RID: 8945 RVA: 0x00141A58 File Offset: 0x00140A58
	public static void ᜀ(XmlReader A_0, XlsPivotCache A_1, IWorkbook A_2, string A_3, RelationsCollection A_4)
	{
		int num = 0;
		int num2 = 12;
		XlsWorkbook xlsWorkbook;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0083;
			case 1:
				goto IL_031F;
			case 2:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䐵崷尹主嬽㌿⩁⅃≅\u0a47㍉", num)))
				{
					num2 = 6;
					continue;
				}
				goto IL_0180;
			case 3:
			{
				double num3 = XmlConvert.ToDouble(A_0.Value);
				A_1.RefreshDate = DateTime.FromOADate(num3);
				num2 = 1;
				continue;
			}
			case 4:
				IL_0103:
				if (A_2 == null)
				{
					num2 = 11;
					continue;
				}
				num2 = 16;
				continue;
			case 5:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䐵崷尹主嬽㌿⩁⅃≅\u0c47⭉㡋⭍", num)))
				{
					num2 = 15;
					continue;
				}
				goto IL_0212;
			case 6:
				A_1.RefreshedBy = A_0.Value;
				num2 = 17;
				continue;
			case 7:
				goto IL_0088;
			case 8:
				goto IL_01F9;
			case 9:
				goto IL_0212;
			case 10:
				new XmlException(RecordTableEnumerator.b("挵嘷弹䐻丽┿⅁ぃ⍅ⱇ橉㑋⍍㱏牑⁓㝕㽗瑙", num));
				num2 = 22;
				continue;
			case 11:
				goto IL_0114;
			case 13:
			{
				string value = A_0.Value;
				num2 = 7;
				continue;
			}
			case 14:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("張尷", num), RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ᕹ\u1a7b\u187d\ue97f\ue181\ue183슅\ue787\ue989曆\ue38d\uf58fﲑ\ue093릕ꪗꪙ겛ꢝ辟킡솣쪥즧\udea9얫솭\udeaf솱\udcb3\udfb5좷즹", num)))
				{
					num2 = 13;
					continue;
				}
				goto IL_0088;
			case 15:
			{
				double num4 = XmlConvert.ToDouble(A_0.Value);
				A_1.RefreshDate = UtilityMethods.ᜀ(num4);
				num2 = 9;
				continue;
			}
			case 16:
				if (A_0.LocalName != RecordTableEnumerator.b("䘵儷䰹医䨽\u033f⍁❃⹅ⵇ\u0e49⥋⡍㥏㱑㵓≕ㅗ㕙㉛", num))
				{
					num2 = 10;
					continue;
				}
				goto IL_01B4;
			case 17:
				goto IL_0180;
			case 18:
				goto IL_0153;
			case 19:
				if (xlsWorkbook.Options == ExcelParseOptions.DoNotParsePivotTable)
				{
					num2 = 8;
					continue;
				}
				num2 = 14;
				continue;
			case 20:
				if (A_1 == null)
				{
					num2 = 18;
					continue;
				}
				num2 = 4;
				continue;
			case 21:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䐵崷尹主嬽㌿⩁⅃≅\u0c47⭉㡋⭍", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_03D9;
			case 22:
				goto IL_01B4;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num2 = 20;
			continue;
			IL_0088:
			num2 = 5;
			continue;
			IL_01B4:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0103;
			default:
				if (false)
				{
				}
				xlsWorkbook = A_2 as XlsWorkbook;
				num2 = 19;
				continue;
			}
			IL_0180:
			num2 = 21;
			continue;
			IL_0212:
			A_1.IsBackgroundQuery = sprℳ.ᜁ(A_0, RecordTableEnumerator.b("吵夷夹圻夽㈿ⵁㅃ⡅ⱇᭉ㥋⭍≏⭑", num));
			A_1.CreatedVersion = sprℳ.ᜂ(A_0, RecordTableEnumerator.b("唵䨷弹崻䨽┿♁ቃ⍅㩇㥉╋⅍㹏", num));
			A_1.EnableRefresh = sprℳ.ᜁ(A_0, RecordTableEnumerator.b("匵嘷嬹帻刽┿၁⅃⁅㩇⽉㽋♍", num));
			A_1.IsRefreshOnLoad = sprℳ.ᜁ(A_0, RecordTableEnumerator.b("䐵崷尹主嬽㌿⩁\u0b43⡅ч╉ⵋ⩍", num));
			A_1.IsInvalidData = sprℳ.ᜁ(A_0, RecordTableEnumerator.b("張嘷䰹崻刽⤿♁", num));
			A_1.MinRefreshableVersion = sprℳ.ᜂ(A_0, RecordTableEnumerator.b("嬵儷吹渻嬽☿ぁ⅃㕅⁇⭉⹋≍㕏ёㅓ\u2455⭗㍙㍛そ", num));
			A_1.IsOptimizedCache = sprℳ.ᜁ(A_0, RecordTableEnumerator.b("夵䠷丹唻匽⤿㡁⅃\u0b45ⵇ❉⍋㱍⥏", num));
			num2 = 2;
		}
		IL_0083:
		throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷嬹堻嬽㈿", num));
		IL_0114:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䄵圷䠹圻尽⼿ⵁ⽃", num));
		IL_0153:
		throw new ArgumentNullException(RecordTableEnumerator.b("䘵儷䰹医䨽怿⅁╃╅⁇⽉", num));
		IL_01F9:
		xlsWorkbook.PreservesPivotCache.Add(ShapeParser.ReadNodeAsStream(A_0));
		return;
		IL_031F:
		IL_03D9:
		A_1.RefreshedVersion = sprℳ.ᜂ(A_0, RecordTableEnumerator.b("䐵崷尹主嬽㌿⩁⅃≅ṇ⽉㹋㵍㥏㵑㩓", num));
		A_1.IsRefreshOnLoad = sprℳ.ᜁ(A_0, RecordTableEnumerator.b("䐵崷尹主嬽㌿⩁\u0b43⡅ч╉ⵋ⩍", num));
		A_1.IsSaveData = sprℳ.ᜀ(A_0, RecordTableEnumerator.b("䔵夷䰹夻稽ℿ㙁╃", num), true);
		A_1.SupportAdvancedDrill = sprℳ.ᜁ(A_0, RecordTableEnumerator.b("䔵䴷䨹䰻儽㈿㙁Ճ≅㹇⭉≋ⵍ㕏㙑ၓ\u2455ㅗ㙙せ", num));
		A_1.IsSupportSubQuery = sprℳ.ᜁ(A_0, RecordTableEnumerator.b("䔵䴷䨹䰻儽㈿㙁ᝃ㍅⩇㭉㥋⭍≏⭑", num));
		A_1.IsUpgradeOnRefresh = sprℳ.ᜁ(A_0, RecordTableEnumerator.b("䌵䠷崹主弽\u243f❁\u0b43⡅ᩇ⽉⩋㱍㕏⅑㱓", num));
		A_0.Read();
		sprℳ.ᜂ(A_0, A_1, A_2, A_4);
		sprℳ.ᜆ(A_0, A_1);
		sprℳ.ᜀ(A_0, A_1.CacheFields);
		sprℳ.ᜄ(A_0, A_1);
		sprℳ.ᜃ(A_0, A_1);
		sprℳ.ᜂ(A_0, A_1);
		sprℳ.ᜁ(A_0, A_1);
		sprℳ.ᜀ(A_0, A_1);
	}

	// Token: 0x060022F2 RID: 8946 RVA: 0x00141F24 File Offset: 0x00140F24
	private static XmlReader ᜀ(string A_0, string A_1, XlsWorkbook A_2, RelationsCollection A_3, out string A_4)
	{
		int num = 2;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00D6;
			case 1:
				if (A_3 == null)
				{
					num2 = 3;
					continue;
				}
				goto IL_00D8;
			case 2:
				goto IL_006A;
			case 3:
				goto IL_007F;
			case 5:
				if (A_2 == null)
				{
					num2 = 0;
					continue;
				}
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
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				break;
			}
			num2 = 5;
		}
		IL_006A:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹倻弽㐿⭁⭃⡅Ň⹉", num));
		IL_007F:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹倻弽㐿⭁⭃⡅㭇", num));
		IL_00D6:
		throw new ArgumentNullException(RecordTableEnumerator.b("伷唹主唽∿ⵁ⭃ⵅ", num));
		IL_00D8:
		sprᦨ sprᦨ = A_3[A_0];
		sprᦨ.ᜂ();
		return A_2.DataHolder.ᜂ(sprᦨ, A_1, out A_4);
	}

	// Token: 0x060022F3 RID: 8947 RVA: 0x00142028 File Offset: 0x00141028
	private static void ᜂ(XmlReader A_0, XlsPivotCache A_1, IWorkbook A_2, RelationsCollection A_3)
	{
		int num = 2;
		int num2 = 2;
		for (;;)
		{
			DataSourceType sourceType;
			switch (num2)
			{
			case 0:
				goto IL_00EB;
			case 1:
				goto IL_013F;
			case 3:
				A_0.Read();
				num2 = 9;
				continue;
			case 4:
				if (A_2 == null)
				{
					goto IL_00E0;
				}
				num2 = 6;
				continue;
			case 5:
				goto IL_017C;
			case 6:
				if (A_0.LocalName != RecordTableEnumerator.b("嬷嬹弻嘽┿ᅁ⭃㍅㩇⥉⥋", num))
				{
					num2 = 7;
					continue;
				}
				goto IL_017C;
			case 7:
				new XmlException(RecordTableEnumerator.b("洷吹夻䘽〿❁❃㉅ⵇ⹉汋㙍㵏㹑瑓≕㥗㵙牛", num));
				num2 = 5;
				continue;
			case 8:
				if (A_0.LocalName == RecordTableEnumerator.b("嬷嬹弻嘽┿ᅁ⭃㍅㩇⥉⥋", num))
				{
					num2 = 3;
					continue;
				}
				return;
			case 9:
				return;
			case 10:
				switch (sourceType)
				{
				case DataSourceType.Worksheet:
					A_0.Read();
					sprℳ.ᜁ(A_0, A_1, A_2, A_3);
					num2 = 22;
					continue;
				case DataSourceType.ExternalData:
					sprℳ.ᜀ(A_0, A_1, A_2, A_3);
					num2 = 21;
					continue;
				case (DataSourceType)3:
				case DataSourceType.Consolidation:
					goto IL_013F;
				default:
					num2 = 11;
					continue;
				}
				break;
			case 11:
				num2 = 19;
				continue;
			case 12:
				goto IL_0095;
			case 13:
				A_1.SourceType = sprℳ.ᜁ(A_0.Value);
				num2 = 12;
				continue;
			case 14:
				num2 = 1;
				continue;
			case 15:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䰷䌹䰻嬽", num)))
				{
					num2 = 13;
					continue;
				}
				goto IL_0095;
			case 16:
				goto IL_013F;
			case 17:
				goto IL_0083;
			case 18:
				if (A_1 == null)
				{
					num2 = 20;
					continue;
				}
				num2 = 4;
				continue;
			case 19:
				if (sourceType != DataSourceType.ScenarioPivotTable)
				{
					num2 = 14;
					continue;
				}
				A_0.Read();
				num2 = 16;
				continue;
			case 20:
				goto IL_011D;
			case 21:
				goto IL_013F;
			case 22:
				goto IL_013F;
			}
			if (A_0 == null)
			{
				num2 = 17;
				continue;
			}
			num2 = 18;
			continue;
			IL_0095:
			sourceType = A_1.SourceType;
			num2 = 10;
			continue;
			IL_00E0:
			num2 = 0;
			continue;
			IL_017C:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00E0;
			default:
				if (false)
				{
				}
				num2 = 15;
				continue;
			}
			IL_013F:
			A_0.MoveToElement();
			num2 = 8;
		}
		IL_0083:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
		IL_00EB:
		throw new ArgumentNullException(RecordTableEnumerator.b("伷唹主唽∿ⵁ⭃ⵅ", num));
		IL_011D:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䠷匹䨻儽㐿扁❃❅⭇≉⥋", num));
	}

	// Token: 0x060022F4 RID: 8948 RVA: 0x0014231C File Offset: 0x0014131C
	private static void ᜁ(XmlReader A_0, XlsPivotCache A_1, IWorkbook A_2, RelationsCollection A_3)
	{
		int num = 11;
		switch (0)
		{
		default:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (false)
				{
				}
				int num2 = 0;
				for (;;)
				{
					bool flag;
					XlsWorkbook xlsWorkbook;
					string text;
					string text2;
					IXLSRange ixlsrange;
					string text3;
					bool flag2;
					string text4;
					switch (num2)
					{
					case 1:
						goto IL_047C;
					case 2:
					{
						if (flag)
						{
							num2 = 5;
							continue;
						}
						FormulaUtil formulaUtil = xlsWorkbook.DataHolder.\u1718().ᜀ();
						Ptg[] array = formulaUtil.ᜃ(text);
						sprỜ sprỜ = array[0] as sprỜ;
						IWorksheet worksheet = A_2.Worksheets[text2];
						ixlsrange = sprỜ.ᜀ(A_2, worksheet);
						num2 = 19;
						continue;
					}
					case 3:
						if (true)
						{
						}
						text2 = A_0.Value;
						num2 = 15;
						continue;
					case 4:
						goto IL_0408;
					case 5:
					{
						INamedRange namedRange = A_2.Names[text3];
						num2 = 18;
						continue;
					}
					case 6:
						goto IL_01E8;
					case 7:
					{
						if (!flag2)
						{
							num2 = 28;
							continue;
						}
						A_1.RelationId = text4;
						A_1.PreservedExtenalRelation = A_3[text4];
						A_0.MoveToElement();
						Stream stream = ShapeParser.ReadNodeAsStream(A_0);
						A_1.PreservedElements.Add(RecordTableEnumerator.b("㙀ⱂ㝄ⱆ㩈⍊⡌⩎═R㩔≖⭘㡚㡜", num), stream);
						num2 = 6;
						continue;
					}
					case 8:
						new XmlException(RecordTableEnumerator.b("ᑀⵂ⁄㽆㥈⹊⹌㭎㑐㝒畔⽖㑘㝚絜⭞`Ѣ䭤", num));
						num2 = 32;
						continue;
					case 9:
						goto IL_0108;
					case 10:
						text3 = A_0.Value;
						num2 = 9;
						continue;
					case 11:
						goto IL_03A3;
					case 12:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("⽀≂⡄≆", num)))
						{
							num2 = 10;
							continue;
						}
						goto IL_0108;
					case 13:
						A_0.Read();
						num2 = 21;
						continue;
					case 14:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("㉀⭂⁄≆㵈", num)))
						{
							num2 = 3;
							continue;
						}
						goto IL_03BC;
					case 15:
						goto IL_03BC;
					case 16:
						if (A_2 == null)
						{
							num2 = 27;
							continue;
						}
						num2 = 30;
						continue;
					case 17:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("⡀❂", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\uea84\ue186\uef88\ue28a\uee8c\uea8e햐ﲒ\uf694\ue296\uf498ﺚ\uf39c\ueb9e躠醢閤鞦龨蒪\udfac쪮\uddb0튲솴\udeb6횸햺캼ힾ\ua8c0돂뛄", num)))
						{
							num2 = 24;
							continue;
						}
						goto IL_0408;
					case 18:
					{
						INamedRange namedRange;
						if (namedRange != null)
						{
							num2 = 29;
							continue;
						}
						goto IL_03A3;
					}
					case 19:
						goto IL_01E8;
					case 20:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("㍀♂⍄", num)))
						{
							num2 = 23;
							continue;
						}
						goto IL_047C;
					case 21:
						goto IL_02CF;
					case 22:
						goto IL_0477;
					case 23:
						text = A_0.Value;
						num2 = 1;
						continue;
					case 24:
						text4 = A_0.Value;
						num2 = 4;
						continue;
					case 25:
						if (A_0.NodeType != XmlNodeType.EndElement)
						{
							num2 = 13;
							continue;
						}
						return;
					case 26:
						goto IL_01E8;
					case 27:
						goto IL_034A;
					case 28:
						num2 = 2;
						continue;
					case 29:
					{
						INamedRange namedRange;
						ixlsrange = namedRange.RefersToRange;
						num2 = 11;
						continue;
					}
					case 30:
						if (A_0.LocalName != RecordTableEnumerator.b("㙀ⱂ㝄ⱆ㩈⍊⡌⩎═R㩔≖⭘㡚㡜", num))
						{
							num2 = 8;
							continue;
						}
						goto IL_034F;
					case 31:
						goto IL_00E2;
					case 32:
						goto IL_034F;
					case 33:
						if (A_1 == null)
						{
							num2 = 22;
							continue;
						}
						num2 = 16;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 31;
						continue;
					}
					num2 = 33;
					continue;
					IL_0108:
					num2 = 14;
					continue;
					IL_01E8:
					A_1.SourceRange = ixlsrange;
					num2 = 25;
					continue;
					IL_034F:
					xlsWorkbook = A_2 as XlsWorkbook;
					ixlsrange = null;
					text4 = null;
					text = null;
					text3 = null;
					text2 = null;
					num2 = 17;
					continue;
					IL_03A3:
					A_1.RangeName = text3;
					num2 = 26;
					continue;
					IL_03BC:
					flag2 = text4 != null;
					flag = text3 != null;
					num2 = 7;
					continue;
					IL_0408:
					num2 = 20;
					continue;
					IL_047C:
					num2 = 12;
				}
				IL_00E2:
				throw new ArgumentNullException(RecordTableEnumerator.b("㍀♂⑄⍆ⱈ㥊", num));
				IL_02CF:
				return;
				IL_034A:
				break;
				IL_0477:
				throw new ArgumentNullException(RecordTableEnumerator.b("ㅀ⩂㍄⡆㵈歊⹌⹎㉐㭒ご", num));
			}
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㙀ⱂ㝄ⱆ⭈⑊≌\u244e", num));
		}
	}

	// Token: 0x060022F5 RID: 8949 RVA: 0x001427F4 File Offset: 0x001417F4
	private static void ᜀ(XmlReader A_0, XlsPivotCache A_1, IWorkbook A_2, RelationsCollection A_3)
	{
		int num = 2;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0048;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007E;
				default:
				{
					if (false)
					{
					}
					A_0.MoveToElement();
					Stream stream = ShapeParser.ReadNodeAsStream(A_0);
					A_1.PreservedElements.Add(RecordTableEnumerator.b("崷䈹䠻嬽㈿ⱁ╃⩅", num), stream);
					num2 = 3;
					continue;
				}
				}
				break;
			case 2:
				goto IL_0071;
			case 3:
				return;
			case 4:
				if (A_2 == null)
				{
					num2 = 2;
					continue;
				}
				if (true)
				{
				}
				num2 = 8;
				continue;
			case 6:
				goto IL_0086;
			case 7:
				if (A_1 == null)
				{
					goto IL_007E;
				}
				num2 = 4;
				continue;
			case 8:
				if (A_1.PreservedElements != null)
				{
					num2 = 1;
					continue;
				}
				return;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num2 = 7;
			continue;
			IL_007E:
			num2 = 6;
		}
		IL_0048:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
		IL_0071:
		throw new ArgumentNullException(RecordTableEnumerator.b("伷唹主唽∿ⵁ⭃ⵅ", num));
		IL_0086:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠷匹䨻儽㐿扁❃❅⭇≉⥋", num));
	}

	// Token: 0x060022F6 RID: 8950 RVA: 0x0014293C File Offset: 0x0014193C
	private static void ᜆ(XmlReader A_0, XlsPivotCache A_1)
	{
		int num = 17;
		int num2 = 14;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0121;
			case 1:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 10;
					continue;
				}
				goto IL_0194;
			case 2:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 4;
					continue;
				}
				goto IL_0121;
			case 3:
				goto IL_0121;
			case 4:
				num2 = 12;
				continue;
			case 5:
				if (A_1 == null)
				{
					num2 = 9;
					continue;
				}
				num2 = 8;
				continue;
			case 6:
				goto IL_01EF;
			case 7:
			{
				XlsPivotCacheField xlsPivotCacheField = new XlsPivotCacheField();
				sprℳ.ᜁ(A_0, xlsPivotCacheField, A_1);
				sprᾷ sprᾷ;
				sprᾷ.ᜀ(xlsPivotCacheField);
				num2 = 13;
				continue;
			}
			case 8:
			{
				if (A_0.LocalName != RecordTableEnumerator.b("⑆⡈⡊╌⩎ᝐ㩒ご㭖㵘⡚", num))
				{
					num2 = 6;
					continue;
				}
				sprᾷ sprᾷ = A_1.CacheFields;
				A_0.Read();
				num2 = 3;
				continue;
			}
			case 9:
				goto IL_00D1;
			case 10:
				goto IL_015D;
			case 11:
				goto IL_0060;
			case 12:
				if (A_0.LocalName == RecordTableEnumerator.b("⑆⡈⡊╌⩎ᝐ㩒ご㭖㵘", num))
				{
					num2 = 7;
					continue;
				}
				goto IL_00D6;
			case 13:
				goto IL_00D6;
			}
			if (A_0 == null)
			{
				num2 = 11;
				continue;
			}
			if (true)
			{
			}
			num2 = 5;
			continue;
			IL_00D6:
			A_0.Read();
			num2 = 0;
			continue;
			IL_0121:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0194:
				num2 = 2;
				break;
			default:
				if (false)
				{
				}
				num2 = 1;
				break;
			}
		}
		IL_0060:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕆ⱈ⩊⥌⩎⍐", num));
		IL_00D1:
		throw new ArgumentNullException(RecordTableEnumerator.b("㝆⁈㵊≌㭎煐げ㑔㑖ㅘ㹚絜", num));
		IL_015D:
		A_0.Read();
		return;
		IL_01EF:
		throw new XmlException(RecordTableEnumerator.b("ц⡈⡊╌⩎ᝐ㩒ご㭖㵘⡚", num));
	}

	// Token: 0x060022F7 RID: 8951 RVA: 0x00142B44 File Offset: 0x00141B44
	private static void ᜁ(XmlReader A_0, XlsPivotCacheField A_1, XlsPivotCache A_2)
	{
		int num = 4;
		for (;;)
		{
			IL_0009:
			int num2 = 16;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("刹唻嬽㈿⍁㙃╅⁇㍉", num)))
					{
						num2 = 10;
						continue;
					}
					goto IL_0142;
				case 1:
					A_1.Level = sprℳ.ᜂ(A_0, RecordTableEnumerator.b("嘹夻䠽┿⹁", num));
					num2 = 8;
					continue;
				case 2:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("吹䤻匽ؿ⽁ぃཅⱇ", num)))
					{
						num2 = 9;
						continue;
					}
					goto IL_0349;
				case 3:
					goto IL_0142;
				case 4:
					if (A_0.LocalName != RecordTableEnumerator.b("夹崻崽⠿❁Ƀ⽅ⵇ♉⡋", num))
					{
						num2 = 6;
						continue;
					}
					goto IL_0285;
				case 5:
					if (A_1 == null)
					{
						num2 = 11;
						continue;
					}
					num2 = 4;
					continue;
				case 6:
					new XmlException(RecordTableEnumerator.b("漹刻嬽㠿㉁⅃╅㱇⽉⡋湍⡏㽑㡓癕ⱗ㭙㭛灝", num));
					num2 = 13;
					continue;
				case 7:
					goto IL_0098;
				case 8:
					goto IL_01AB;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						A_1.NumFormatIndex = (int)XmlConvert.ToInt16(A_0.Value);
						num2 = 19;
						continue;
					}
					break;
				case 10:
					A_1.Hierarchy = sprℳ.ᜂ(A_0, RecordTableEnumerator.b("刹唻嬽㈿⍁㙃╅⁇㍉", num));
					num2 = 3;
					continue;
				case 11:
					goto IL_02CF;
				case 12:
					goto IL_02D4;
				case 13:
					goto IL_0285;
				case 14:
					return;
				case 15:
					A_1.Name = A_0.Value;
					num2 = 12;
					continue;
				case 17:
					A_1.Formula = A_0.Value;
					num2 = 22;
					continue;
				case 18:
					if (A_0.IsEmptyElement)
					{
						num2 = 14;
						continue;
					}
					goto IL_03A3;
				case 19:
					goto IL_0349;
				case 20:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("嘹夻䠽┿⹁", num)))
					{
						num2 = 1;
						continue;
					}
					goto IL_01AB;
				case 21:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("夹崻丽", num)))
					{
						num2 = 23;
						continue;
					}
					goto IL_0098;
				case 22:
					goto IL_01D8;
				case 23:
					A_1.Caption = A_0.Value;
					num2 = 7;
					continue;
				case 24:
					goto IL_0093;
				case 25:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("尹医䰽ⴿ㝁⡃❅", num)))
					{
						num2 = 17;
						continue;
					}
					goto IL_01D8;
				case 26:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("吹崻匽┿", num)))
					{
						num2 = 15;
						continue;
					}
					goto IL_02D4;
				}
				if (A_0 == null)
				{
					num2 = 24;
					continue;
				}
				num2 = 5;
				continue;
				IL_0098:
				num2 = 0;
				continue;
				IL_0142:
				if (true)
				{
				}
				num2 = 20;
				continue;
				IL_01AB:
				A_0.MoveToElement();
				num2 = 18;
				continue;
				IL_01D8:
				num2 = 2;
				continue;
				IL_0285:
				num2 = 26;
				continue;
				IL_02D4:
				A_1.IsDataBaseField = sprℳ.ᜁ(A_0, RecordTableEnumerator.b("帹崻䨽ℿ⁁╃㕅ⵇ\u0c49╋⭍㱏㙑", num));
				num2 = 25;
				continue;
				IL_0349:
				num2 = 21;
			}
		}
		IL_0093:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻弽\u243f❁㙃", num));
		IL_02CF:
		throw new ArgumentNullException(RecordTableEnumerator.b("尹唻嬽ⰿ♁", num));
		IL_03A3:
		A_0.Read();
		sprℳ.ᜃ(A_0, A_1);
		sprℳ.ᜀ(A_0, A_1, A_2);
	}

	// Token: 0x060022F8 RID: 8952 RVA: 0x00142F0C File Offset: 0x00141F0C
	private static void ᜃ(XmlReader A_0, XlsPivotCacheField A_1)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2 = 55;
			for (;;)
			{
				string text;
				bool flag;
				PivotDataType pivotDataType;
				bool flag2;
				bool flag4;
				bool flag5;
				string text2;
				bool flag6;
				switch (num2)
				{
				case 0:
					if (!(text == RecordTableEnumerator.b("⑈", num)))
					{
						num2 = 43;
						continue;
					}
					A_1.IsParsed = new bool?(true);
					A_1.ᜁ(null);
					num2 = 10;
					continue;
				case 1:
					goto IL_066F;
				case 2:
					goto IL_066F;
				case 3:
					num2 = 56;
					continue;
				case 4:
					goto IL_066F;
				case 5:
					num2 = 49;
					continue;
				case 6:
					if (flag)
					{
						num2 = 9;
						continue;
					}
					goto IL_0569;
				case 7:
					goto IL_0401;
				case 8:
					goto IL_0316;
				case 9:
					pivotDataType |= PivotDataType.LongText;
					num2 = 20;
					continue;
				case 10:
					goto IL_066F;
				case 11:
					goto IL_05E1;
				case 12:
					goto IL_02EC;
				case 13:
					goto IL_0311;
				case 14:
					if (A_1 == null)
					{
						num2 = 11;
						continue;
					}
					num2 = 53;
					continue;
				case 15:
					goto IL_01B8;
				case 16:
					goto IL_02EC;
				case 17:
					if (flag2)
					{
						num2 = 48;
						continue;
					}
					goto IL_038E;
				case 18:
				{
					bool flag3;
					if (flag3)
					{
						num2 = 52;
						continue;
					}
					goto IL_01B8;
				}
				case 19:
					A_0.Read();
					num2 = 47;
					continue;
				case 20:
					goto IL_0569;
				case 21:
					num2 = 16;
					continue;
				case 22:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㽈", num)))
					{
						num2 = 41;
						continue;
					}
					goto IL_059C;
				case 23:
					num2 = 54;
					continue;
				case 24:
					if (A_0.LocalName != RecordTableEnumerator.b("㩈⍊ⱌ㵎㑐㝒᱔⍖㱘㙚⹜", num))
					{
						num2 = 21;
						continue;
					}
					goto IL_0768;
				case 25:
					if (flag4)
					{
						num2 = 28;
						continue;
					}
					goto IL_0316;
				case 26:
					goto IL_059C;
				case 27:
					if (flag5)
					{
						num2 = 40;
						continue;
					}
					goto IL_0519;
				case 28:
					pivotDataType |= PivotDataType.Integer;
					num2 = 8;
					continue;
				case 29:
					if (!A_0.IsEmptyElement)
					{
						num2 = 19;
						continue;
					}
					goto IL_061A;
				case 30:
					num2 = 2;
					continue;
				case 31:
					goto IL_0519;
				case 32:
					goto IL_028C;
				case 33:
					goto IL_066F;
				case 34:
					goto IL_066F;
				case 35:
					goto IL_038E;
				case 36:
				{
					string localName;
					if ((text = localName) != null)
					{
						num2 = 37;
						continue;
					}
					goto IL_066F;
				}
				case 37:
					num2 = 38;
					continue;
				case 38:
				{
					if (!(text == RecordTableEnumerator.b("❈", num)))
					{
						num2 = 23;
						continue;
					}
					double num3 = XmlConvert.ToDouble(text2);
					A_1.ᜁ(num3);
					num2 = 34;
					continue;
				}
				case 39:
					goto IL_066F;
				case 40:
					pivotDataType |= PivotDataType.String;
					num2 = 31;
					continue;
				case 41:
					text2 = A_0.Value;
					A_1.IsParsed = new bool?(true);
					num2 = 26;
					continue;
				case 42:
					if (flag6)
					{
						num2 = 45;
						continue;
					}
					goto IL_028C;
				case 43:
					num2 = 7;
					continue;
				case 44:
					num2 = 0;
					continue;
				case 45:
					pivotDataType |= PivotDataType.Number;
					num2 = 32;
					continue;
				case 46:
					goto IL_013E;
				case 47:
					goto IL_061A;
				case 48:
					pivotDataType |= PivotDataType.Date;
					num2 = 35;
					continue;
				case 49:
				{
					if (!(text == RecordTableEnumerator.b("ⵈ", num)))
					{
						num2 = 3;
						continue;
					}
					DateTime dateTime = XmlConvert.ToDateTime(A_0.Value, XmlDateTimeSerializationMode.Unspecified);
					A_1.ᜁ(dateTime);
					num2 = 33;
					continue;
				}
				case 50:
				{
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 13;
						continue;
					}
					string localName = A_0.LocalName;
					num2 = 22;
					continue;
				}
				case 51:
					return;
				case 52:
					if (true)
					{
					}
					pivotDataType |= PivotDataType.Blank;
					num2 = 15;
					continue;
				case 53:
				{
					if (A_0.LocalName != RecordTableEnumerator.b("㩈⍊ⱌ㵎㑐㝒᱔⍖㱘㙚⹜", num))
					{
						num2 = 51;
						continue;
					}
					pivotDataType = (PivotDataType)0;
					bool flag3 = false;
					flag6 = false;
					flag2 = false;
					flag5 = false;
					flag4 = false;
					flag = false;
					flag3 = sprℳ.ᜁ(A_0, RecordTableEnumerator.b("⩈⑊⍌㭎ぐ㩒㭔\u2456᭘㝚㱜ㅞ\u0a60", num));
					num2 = 18;
					continue;
				}
				case 54:
					if (!(text == RecordTableEnumerator.b("㩈", num)))
					{
						num2 = 5;
						continue;
					}
					A_1.ᜁ(text2);
					num2 = 4;
					continue;
				case 55:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0401;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 56:
				{
					if (!(text == RecordTableEnumerator.b("⭈", num)))
					{
						num2 = 44;
						continue;
					}
					bool flag7 = XmlConvert.ToBoolean(text2);
					A_1.ᜁ(flag7);
					num2 = 39;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 46;
					continue;
				}
				num2 = 14;
				continue;
				IL_01B8:
				flag6 = sprℳ.ᜁ(A_0, RecordTableEnumerator.b("⩈⑊⍌㭎ぐ㩒㭔\u2456\u1758⹚ぜ㵞Ѡᅢ", num));
				num2 = 42;
				continue;
				IL_028C:
				flag2 = sprℳ.ᜁ(A_0, RecordTableEnumerator.b("⩈⑊⍌㭎ぐ㩒㭔\u2456ᵘ㩚⥜㩞", num));
				num2 = 17;
				continue;
				IL_02EC:
				num2 = 50;
				continue;
				IL_0316:
				flag = sprℳ.ᜁ(A_0, RecordTableEnumerator.b("╈⑊⍌⡎Ր㙒ⵔ⍖", num));
				num2 = 6;
				continue;
				IL_038E:
				flag5 = sprℳ.ᜁ(A_0, RecordTableEnumerator.b("⩈⑊⍌㭎ぐ㩒㭔\u2456\u0a58⽚⽜㙞འѢ", num));
				num2 = 27;
				continue;
				IL_0401:
				if (!(text == RecordTableEnumerator.b("ⱈ", num)))
				{
					num2 = 30;
					continue;
				}
				A_1.ᜁ(text2);
				num2 = 1;
				continue;
				IL_0519:
				flag4 = sprℳ.ᜁ(A_0, RecordTableEnumerator.b("⩈⑊⍌㭎ぐ㩒㭔\u2456\u1058㕚⥜㩞٠٢ᝤ", num));
				num2 = 25;
				continue;
				IL_0569:
				A_1.DataType = pivotDataType;
				A_0.MoveToElement();
				num2 = 29;
				continue;
				IL_059C:
				num2 = 36;
				continue;
				IL_061A:
				text2 = null;
				A_1.IsParsed = new bool?(false);
				num2 = 24;
				continue;
				IL_066F:
				A_0.Read();
				num2 = 12;
			}
			IL_013E:
			throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊ⱌ⭎㑐⅒", num));
			IL_0311:
			goto IL_0768;
			IL_05E1:
			throw new ArgumentNullException(RecordTableEnumerator.b("⩈⩊⹌❎㑐獒㍔㹖㱘㝚㥜", num));
			IL_0768:
			A_0.Read();
			return;
		}
		}
	}

	// Token: 0x060022F9 RID: 8953 RVA: 0x00143688 File Offset: 0x00142688
	public static void ᜀ(XmlReader A_0, XlsPivotCacheField A_1, XlsPivotCache A_2)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			int num4;
			for (;;)
			{
				string[] array;
				int[] array2;
				switch (num2)
				{
				case 0:
				{
					int num3;
					if (num3 == -1)
					{
						num2 = 14;
						continue;
					}
					XlsPivotCacheField xlsPivotCacheField;
					A_1.FieldGroup = new spr\u1920(xlsPivotCacheField, num4);
					num2 = 9;
					continue;
				}
				case 1:
					if (array != null)
					{
						num2 = 13;
						continue;
					}
					goto IL_01DB;
				case 2:
					goto IL_00FC;
				case 4:
				{
					int num3 = XmlConvert.ToInt32(A_0.Value);
					num2 = 24;
					continue;
				}
				case 5:
					num4 = XmlConvert.ToInt32(A_0.Value);
					num2 = 8;
					continue;
				case 6:
					goto IL_0349;
				case 7:
				{
					XlsPivotCacheField xlsPivotCacheField = A_1;
					num2 = 6;
					continue;
				}
				case 8:
					goto IL_01F9;
				case 9:
					goto IL_00FC;
				case 10:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("〿⍁㙃", num)))
					{
						num2 = 5;
						continue;
					}
					goto IL_01F9;
				case 11:
					if (A_0.LocalName != RecordTableEnumerator.b("☿⭁⅃⩅ⱇ\u0d49㹋⅍╏≑", num))
					{
						num2 = 26;
						continue;
					}
					num2 = 12;
					continue;
				case 12:
				{
					if (A_2 == null)
					{
						num2 = 18;
						continue;
					}
					XlsPivotCacheField xlsPivotCacheField = null;
					num4 = -1;
					int num3 = -1;
					num2 = 10;
					continue;
				}
				case 13:
					A_1.FieldGroup.ᜀ(array2, array);
					num2 = 19;
					continue;
				case 14:
					goto IL_0168;
				case 15:
					goto IL_00A7;
				case 16:
					goto IL_01F4;
				case 17:
					if (array2 != null)
					{
						num2 = 23;
						continue;
					}
					goto IL_01DB;
				case 18:
					goto IL_00F7;
				case 19:
					goto IL_0187;
				case 20:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("∿⍁㝃⍅", num)))
					{
						num2 = 4;
						continue;
					}
					goto IL_0349;
				case 21:
				{
					XlsPivotCacheField xlsPivotCacheField;
					A_1.FieldGroup = new spr\u1920(xlsPivotCacheField);
					num2 = 2;
					continue;
				}
				case 22:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						if (num4 == -1)
						{
							num2 = 21;
							continue;
						}
						num2 = 0;
						continue;
					}
					break;
				case 23:
					if (true)
					{
					}
					num2 = 1;
					continue;
				case 24:
				{
					int num3;
					if (num3 == A_2.CacheFields.Count)
					{
						num2 = 7;
						continue;
					}
					XlsPivotCacheField xlsPivotCacheField = A_2.CacheFields.ᜀ(num3);
					num2 = 25;
					continue;
				}
				case 25:
					goto IL_0349;
				case 26:
					goto IL_02B2;
				}
				if (A_0 == null)
				{
					num2 = 15;
					continue;
				}
				num2 = 11;
				continue;
				IL_00FC:
				array2 = null;
				array = null;
				A_0.Read();
				array2 = sprℳ.ᜂ(A_0, A_1);
				sprℳ.ᜀ(A_0, A_1);
				array = sprℳ.ᜁ(A_0, A_1);
				num2 = 17;
				continue;
				IL_01DB:
				A_1.FieldGroup.ᜀ(array);
				num2 = 16;
				continue;
				IL_01F9:
				num2 = 20;
				continue;
				IL_0349:
				num2 = 22;
			}
			IL_00A7:
			throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
			IL_00F7:
			throw new ArgumentNullException(RecordTableEnumerator.b("⌿⍁❃⹅ⵇ橉", num));
			IL_0168:
			A_1.ParentFeildGroupIndex = num4;
			A_0.Read();
			return;
			IL_0187:
			IL_01F4:
			goto IL_0386;
			IL_02B2:
			return;
			IL_0386:
			A_0.Read();
			A_0.Read();
			return;
		}
		}
	}

	// Token: 0x060022FA RID: 8954 RVA: 0x00143A2C File Offset: 0x00142A2C
	public static int[] ᜂ(XmlReader A_0, XlsPivotCacheField A_1)
	{
		int num = 17;
		int num2 = 5;
		List<int> list;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00E7;
			case 1:
				goto IL_00E3;
			case 2:
				goto IL_00C3;
			case 3:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("ㅆ", num)))
				{
					num2 = 10;
					continue;
				}
				goto IL_00E7;
			case 4:
				goto IL_0068;
			case 6:
				num2 = 3;
				continue;
			case 7:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					if (A_0.LocalName == RecordTableEnumerator.b("㽆", num))
					{
						num2 = 6;
						continue;
					}
					goto IL_00E7;
				}
				break;
			case 8:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 1;
					continue;
				}
				num2 = 7;
				continue;
			case 9:
				goto IL_00C3;
			case 10:
				list.Add((int)XmlConvert.ToByte(A_0.Value));
				num2 = 0;
				continue;
			}
			if (A_0.LocalName != RecordTableEnumerator.b("⍆⁈㡊⹌㵎㑐❒ごݖ⭘", num))
			{
				num2 = 4;
				continue;
			}
			list = new List<int>();
			num2 = 9;
			continue;
			IL_00C3:
			num2 = 8;
			continue;
			IL_00E7:
			A_0.Read();
			num2 = 2;
		}
		IL_0068:
		return null;
		IL_00E3:
		A_0.Read();
		return list.ToArray();
	}

	// Token: 0x060022FB RID: 8955 RVA: 0x00143BA8 File Offset: 0x00142BA8
	public static string[] ᜁ(XmlReader A_0, XlsPivotCacheField A_1)
	{
		int num = 17;
		int num2 = 7;
		List<string> list;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				goto IL_00F1;
			case 1:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 6;
					continue;
				}
				num2 = 2;
				continue;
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
					if (A_0.LocalName == RecordTableEnumerator.b("㑆", num))
					{
						num2 = 10;
						continue;
					}
					goto IL_00F1;
				}
				break;
			case 3:
				goto IL_00CD;
			case 4:
				list.Add(A_0.Value);
				num2 = 0;
				continue;
			case 5:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("ㅆ", num)))
				{
					num2 = 4;
					continue;
				}
				goto IL_00F1;
			case 6:
				goto IL_00ED;
			case 8:
				goto IL_0070;
			case 9:
				goto IL_00CD;
			case 10:
				num2 = 5;
				continue;
			}
			if (A_0.LocalName != RecordTableEnumerator.b("⁆㭈⑊㡌㽎ᡐ❒ご㩖⩘", num))
			{
				num2 = 8;
				continue;
			}
			A_0.Read();
			list = new List<string>();
			num2 = 9;
			continue;
			IL_00CD:
			num2 = 1;
			continue;
			IL_00F1:
			A_0.Read();
			num2 = 3;
		}
		IL_0070:
		return null;
		IL_00ED:
		return list.ToArray();
	}

	// Token: 0x060022FC RID: 8956 RVA: 0x00143D1C File Offset: 0x00142D1C
	public static void ᜀ(XmlReader A_0, XlsPivotCacheField A_1)
	{
		int num = 1;
		int num2 = 13;
		for (;;)
		{
			spr\u1920 spr_u;
			switch (num2)
			{
			case 0:
				spr_u.ᜂ(XmlConvert.ToDouble(A_0.Value));
				num2 = 19;
				continue;
			case 1:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䐶䴸娺似䬾ཀ㙂⡄", num)))
				{
					num2 = 20;
					continue;
				}
				goto IL_0333;
			case 2:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("倶䬸吺䠼伾\u0340㩂", num)))
				{
					num2 = 10;
					continue;
				}
				goto IL_0184;
			case 3:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("制圸强猼䨾ⱀ", num)))
				{
					num2 = 7;
					continue;
				}
				goto IL_02FF;
			case 4:
				goto IL_01FA;
			case 5:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("倶䬸吺䠼伾ࡀⵂㅄ≆㭈㵊ⱌ⍎", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_027E;
			case 6:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("嘶䰸伺刼稾⽀❂", num)))
				{
					num2 = 12;
					continue;
				}
				goto IL_01FA;
			case 7:
				spr_u.ᜀ(XmlConvert.ToDouble(A_0.Value));
				num2 = 17;
				continue;
			case 8:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䐶䴸娺似䬾Հ≂ㅄ≆", num)))
				{
					num2 = 15;
					continue;
				}
				goto IL_022E;
			case 9:
				spr_u.ᜀ(Convert.ToDateTime(A_0.Value));
				num2 = 14;
				continue;
			case 10:
				spr_u.ᜀ((PivotFieldGroupType)Enum.Parse(typeof(PivotFieldGroupType), A_0.Value, true));
				num2 = 18;
				continue;
			case 11:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("制圸强礼帾㕀♂", num)))
				{
					num2 = 9;
					continue;
				}
				goto IL_02CE;
			case 12:
				spr_u.ᜁ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 4;
				continue;
			case 14:
				goto IL_02CE;
			case 15:
				spr_u.ᜁ(Convert.ToDateTime(A_0.Value));
				num2 = 21;
				continue;
			case 16:
				goto IL_01D4;
			case 17:
				goto IL_02FF;
			case 18:
				goto IL_0184;
			case 19:
				goto IL_027E;
			case 20:
				spr_u.ᜁ(XmlConvert.ToDouble(A_0.Value));
				num2 = 16;
				continue;
			case 21:
				goto IL_022E;
			case 22:
				return;
			}
			if (A_0.LocalName != RecordTableEnumerator.b("䔶堸唺娼娾ᅀㅂ", num))
			{
				num2 = 22;
				continue;
			}
			spr_u = A_1.FieldGroup;
			if (true)
			{
			}
			num2 = 6;
			continue;
			IL_0184:
			num2 = 5;
			continue;
			IL_01FA:
			num2 = 11;
			continue;
			IL_022E:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
				if (false)
				{
				}
				num2 = 1;
				continue;
			}
			IL_027E:
			num2 = 8;
			continue;
			IL_02CE:
			num2 = 3;
			continue;
			IL_02FF:
			num2 = 2;
		}
		return;
		IL_01D4:
		IL_0333:
		A_0.Read();
	}

	// Token: 0x060022FD RID: 8957 RVA: 0x00144064 File Offset: 0x00143064
	public static void ᜅ(XmlReader A_0, XlsPivotCache A_1)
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
		int num = 0;
		sprℳ.ᜀ(A_0, A_1, num);
	}

	// Token: 0x060022FE RID: 8958 RVA: 0x001440AC File Offset: 0x001430AC
	public static void ᜀ(XmlReader A_0, XlsPivotCache A_1, int A_2)
	{
		int num = 10;
		int num2 = 9;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 1:
				if (A_0.LocalName == RecordTableEnumerator.b("㈿", num))
				{
					num2 = 2;
					continue;
				}
				goto IL_00E2;
			case 2:
			{
				int num3;
				sprℳ.ᜀ(A_0, A_1, A_2, num3);
				int num4;
				num4++;
				A_0.Read();
				num2 = 8;
				continue;
			}
			case 3:
				goto IL_00E0;
			case 4:
				goto IL_0068;
			case 5:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 0;
					continue;
				}
				if (true)
				{
				}
				num2 = 1;
				continue;
			case 6:
			{
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				A_0.Read();
				int num4 = 0;
				int num3 = A_1.CacheFields.ᜀ();
				num2 = 7;
				continue;
			}
			case 7:
				goto IL_00E2;
			case 8:
				goto IL_00E2;
			case 9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0111;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 6;
			continue;
			IL_00E2:
			num2 = 5;
		}
		IL_0068:
		goto IL_0111;
		IL_00E0:
		throw new ArgumentNullException(RecordTableEnumerator.b("〿⭁㉃⥅㱇橉⽋⽍㍏㩑ㅓ", num));
		IL_0111:
		throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
	}

	// Token: 0x060022FF RID: 8959 RVA: 0x00144214 File Offset: 0x00143214
	public static byte[] ᜀ(XmlReader A_0, XlsPivotCache A_1, int A_2, int A_3)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 13;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_01B7;
				case 1:
					num2 = 11;
					continue;
				case 2:
					goto IL_00BE;
				case 3:
					goto IL_01B7;
				case 4:
				{
					string text;
					if (!(text == RecordTableEnumerator.b("♁", num)))
					{
						num2 = 5;
						continue;
					}
					DateTime dateTime = XmlConvert.ToDateTime(A_0.Value, XmlDateTimeSerializationMode.Unspecified);
					byte[] array;
					array[num3] = A_1.ᜀ(num3, dateTime);
					goto IL_035F;
				}
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_035F;
					default:
						if (false)
						{
						}
						num2 = 19;
						continue;
					}
					break;
				case 6:
				{
					if (A_1 == null)
					{
						num2 = 31;
						continue;
					}
					num3 = 0;
					string text2 = null;
					byte[] array = new byte[A_3];
					A_0.Read();
					num2 = 14;
					continue;
				}
				case 7:
					goto IL_01B7;
				case 8:
				{
					string text;
					if (!(text == RecordTableEnumerator.b("ⱁ", num)))
					{
						num2 = 22;
						continue;
					}
					string text2;
					double num4 = XmlConvert.ToDouble(text2);
					byte[] array;
					array[num3] = A_1.ᜀ(num3, num4);
					num2 = 3;
					continue;
				}
				case 9:
					num2 = 4;
					continue;
				case 10:
				{
					string text;
					if (!(text == RecordTableEnumerator.b("ㅁ", num)))
					{
						num2 = 9;
						continue;
					}
					byte[] array;
					string text2;
					array[num3] = A_1.ᜀ(num3, text2);
					num2 = 7;
					continue;
				}
				case 11:
				{
					string text;
					if (!(text == RecordTableEnumerator.b("㩁", num)))
					{
						num2 = 28;
						continue;
					}
					string text2;
					uint num5 = XmlConvert.ToUInt32(text2);
					byte[] array;
					array[num3] = (byte)num5;
					num2 = 0;
					continue;
				}
				case 12:
					goto IL_01B7;
				case 14:
					goto IL_0243;
				case 15:
				{
					string text2 = A_0.Value;
					num2 = 23;
					continue;
				}
				case 16:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㑁", num)))
					{
						num2 = 15;
						continue;
					}
					goto IL_02DB;
				case 17:
				{
					string text;
					if (!(text == RecordTableEnumerator.b("⽁", num)))
					{
						num2 = 24;
						continue;
					}
					byte[] array;
					array[num3] = A_1.ᜀ(num3, null);
					num2 = 29;
					continue;
				}
				case 18:
					goto IL_01B7;
				case 19:
				{
					string text;
					if (!(text == RecordTableEnumerator.b("⁁", num)))
					{
						num2 = 30;
						continue;
					}
					string text2;
					bool flag = XmlConvert.ToBoolean(text2);
					byte[] array;
					array[num3] = A_1.ᜀ(num3, flag);
					num2 = 18;
					continue;
				}
				case 20:
				{
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 26;
						continue;
					}
					string localName = A_0.LocalName;
					num2 = 16;
					continue;
				}
				case 21:
					goto IL_0243;
				case 22:
					num2 = 10;
					continue;
				case 23:
					goto IL_02DB;
				case 24:
					num2 = 27;
					continue;
				case 25:
				{
					string text;
					string localName;
					if ((text = localName) != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_01B7;
				}
				case 26:
				{
					byte[] array;
					return array;
				}
				case 27:
					goto IL_01B7;
				case 28:
					num2 = 8;
					continue;
				case 29:
					if (true)
					{
					}
					goto IL_01B7;
				case 30:
					num2 = 17;
					continue;
				case 31:
					goto IL_0442;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 6;
				continue;
				IL_01B7:
				num3++;
				A_0.Read();
				num2 = 21;
				continue;
				IL_0243:
				num2 = 20;
				continue;
				IL_02DB:
				num2 = 25;
				continue;
				IL_035F:
				num2 = 12;
			}
			IL_00BE:
			throw new ArgumentNullException(RecordTableEnumerator.b("ぁ⅃❅ⱇ⽉㹋", num));
			IL_0442:
			throw new ArgumentNullException(RecordTableEnumerator.b("㉁ⵃぅ❇㹉汋ⵍㅏㅑ㱓㍕", num));
		}
		}
	}

	// Token: 0x06002300 RID: 8960 RVA: 0x0014466C File Offset: 0x0014366C
	private static void ᜀ(XmlReader A_0, sprᾷ A_1)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			int num2 = 21;
			for (;;)
			{
				if (true)
				{
				}
				spr\u25B2 spr_u25B;
				XlsPivotCacheField xlsPivotCacheField;
				sprỺ sprỺ;
				switch (num2)
				{
				case 0:
					goto IL_0245;
				case 1:
					if (A_0.LocalName == RecordTableEnumerator.b("⁂⑄⭆⩈㹊⅌⹎═㙒ㅔṖⵘ㹚ぜ", num))
					{
						num2 = 7;
						continue;
					}
					goto IL_01BA;
				case 2:
				{
					string text;
					if (text != null)
					{
						num2 = 16;
						continue;
					}
					goto IL_0245;
				}
				case 3:
				{
					int num3;
					if (num3 == -1)
					{
						num2 = 5;
						continue;
					}
					goto IL_0186;
				}
				case 4:
				{
					int num4 = spr_u25B.ᜁ()[0].ᜂ();
					xlsPivotCacheField = A_1.ᜀ(num4);
					sprỺ.ᜀ(num4);
					num2 = 15;
					continue;
				}
				case 5:
				{
					string text;
					string text2 = sprℳ.ᜀ(text);
					xlsPivotCacheField = A_1.ᜀ(text2);
					int num3 = xlsPivotCacheField.Index;
					num2 = 18;
					continue;
				}
				case 6:
					goto IL_02F0;
				case 7:
				{
					int num3 = sprℳ.ᜀ(A_0, RecordTableEnumerator.b("╂⥄⍆", num), -1);
					num2 = 8;
					continue;
				}
				case 8:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("╂⩄㕆⑈㹊⅌⹎", num)))
					{
						num2 = 20;
						continue;
					}
					goto IL_02F0;
				case 9:
				{
					int num3;
					if (num3 == -1)
					{
						num2 = 4;
						continue;
					}
					goto IL_0220;
				}
				case 10:
					return;
				case 11:
					goto IL_0184;
				case 12:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 10;
						continue;
					}
					num2 = 1;
					continue;
				case 13:
					goto IL_0240;
				case 14:
				{
					if (A_1 == null)
					{
						num2 = 11;
						continue;
					}
					A_0.Read();
					string text = null;
					int num3 = -1;
					xlsPivotCacheField = A_1.ᜀ(0);
					num2 = 19;
					continue;
				}
				case 15:
					goto IL_0220;
				case 16:
				{
					string text;
					sprỺ.ᜀ(text);
					num2 = 0;
					continue;
				}
				case 17:
					return;
				case 18:
					goto IL_0186;
				case 19:
					goto IL_01BA;
				case 20:
				{
					string text = A_0.Value;
					num2 = 6;
					continue;
				}
				}
				if (!(A_0.LocalName != RecordTableEnumerator.b("⁂⑄⭆⩈㹊⅌⹎═㙒ㅔṖⵘ㹚ぜⱞ", num)))
				{
					num2 = 14;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0240;
				default:
					if (false)
					{
					}
					num2 = 17;
					continue;
				}
				IL_0186:
				sprỺ = new sprỺ(xlsPivotCacheField);
				spr_u25B = sprỺ.ᜀ();
				num2 = 2;
				continue;
				IL_01BA:
				num2 = 12;
				continue;
				IL_0240:
				goto IL_01BA;
				IL_0220:
				xlsPivotCacheField.CalculatedItems.ᜀ(sprỺ);
				A_0.Read();
				num2 = 13;
				continue;
				IL_0245:
				sprℳ.ᜁ(A_0, spr_u25B);
				num2 = 9;
				continue;
				IL_02F0:
				num2 = 3;
			}
			return;
			IL_0184:
			throw new ArgumentNullException(RecordTableEnumerator.b("⁂⑄⑆ⅈ⹊\u0b4c♎㑐㽒ㅔ", num));
		}
		}
	}

	// Token: 0x06002301 RID: 8961 RVA: 0x00144990 File Offset: 0x00143990
	private static void ᜁ(XmlReader A_0, spr\u25B2 A_1)
	{
		int num = 2;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				A_1.ᜀ((AxisTypes)Enum.Parse(typeof(PivotAxisTypes2007), A_0.Value, true));
				num2 = 6;
				continue;
			case 1:
				A_1.ᜀ((PivotAreaType)Enum.Parse(typeof(PivotAreaType), A_0.Value, false));
				num2 = 9;
				continue;
			case 3:
				goto IL_00CA;
			case 4:
				if (!A_0.MoveToAttribute(RecordTableEnumerator.b("夷䠹夻弽ᐿ㭁㑃⍅", num)))
				{
					goto IL_025A;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			case 5:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				A_0.Read();
				num2 = 7;
				continue;
			case 6:
				goto IL_0114;
			case 7:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("夷䈹唻䴽", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_0114;
			case 8:
				goto IL_004C;
			case 9:
				goto IL_00FB;
			}
			if (A_0 == null)
			{
				num2 = 8;
				continue;
			}
			num2 = 5;
			continue;
			IL_0114:
			A_1.ᜆ(sprℳ.ᜁ(A_0, RecordTableEnumerator.b("嬷嬹弻嘽┿\u0b41⩃≅ⵇ㉉", num)));
			A_1.ᜅ(sprℳ.ᜁ(A_0, RecordTableEnumerator.b("尷嬹䠻弽\u0f3fⱁ⡃㽅", num)));
			A_1.ᜁ(sprℳ.ᜀ(A_0, RecordTableEnumerator.b("帷匹夻刽\u243f", num), -1));
			A_1.ᜀ(sprℳ.ᜀ(A_0, RecordTableEnumerator.b("帷匹夻刽\u243fቁ⭃㕅ⅇ㹉╋⅍㹏", num), -1));
			A_1.ᜄ(sprℳ.ᜁ(A_0, RecordTableEnumerator.b("嬷唹倻礽㈿⍁⩃≅᱇╉㡋⽍㱏⅑", num)));
			A_1.ᜀ(sprℳ.ᜁ(A_0, RecordTableEnumerator.b("強䠹崻倽\u243f၁⭃ㅅ", num)));
			A_1.ᜂ(sprℳ.ᜁ(A_0, RecordTableEnumerator.b("吷嬹帻嬽ⰿ\u0d41⩃⩅ㅇ", num)));
			A_1.ᜃ(sprℳ.ᜀ(A_0, RecordTableEnumerator.b("圷伹䠻刽⤿ⱁ⅃", num), true));
			num2 = 4;
		}
		IL_004C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
		IL_00CA:
		throw new ArgumentNullException(RecordTableEnumerator.b("样匹䨻儽㐿扁Ճ㑅ⵇ⭉", num));
		IL_00FB:
		IL_025A:
		A_0.Read();
		sprℳ.ᜀ(A_0, A_1);
		A_0.Read();
	}

	// Token: 0x06002302 RID: 8962 RVA: 0x00144C0C File Offset: 0x00143C0C
	private static void ᜀ(XmlReader A_0, spr\u25B2 A_1)
	{
		int num = 4;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 8;
					continue;
				}
				num2 = 5;
				continue;
			case 1:
				if (A_1 == null)
				{
					num2 = 7;
					continue;
				}
				A_0.Read();
				num2 = 2;
				continue;
			case 2:
				goto IL_00D1;
			case 3:
			{
				sprᲹ sprᲹ = new sprᲹ();
				sprℳ.ᜀ(A_0, sprᲹ);
				A_1.ᜁ().Add(sprᲹ);
				A_0.Read();
				num2 = 9;
				continue;
			}
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00FD;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 5:
				if (true)
				{
				}
				if (A_0.LocalName == RecordTableEnumerator.b("䠹夻堽┿ぁ⅃⡅⭇⽉", num))
				{
					num2 = 3;
					continue;
				}
				goto IL_00D1;
			case 6:
				goto IL_0068;
			case 7:
				goto IL_00CF;
			case 8:
				goto IL_00FB;
			case 9:
				goto IL_00D1;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 1;
			continue;
			IL_00D1:
			num2 = 0;
		}
		IL_0068:
		goto IL_00FD;
		IL_00CF:
		throw new ArgumentNullException(RecordTableEnumerator.b("樹唻䠽⼿㙁摃\u0745㩇⽉ⵋ", num));
		IL_00FB:
		A_0.Read();
		return;
		IL_00FD:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻弽\u243f❁㙃", num));
	}

	// Token: 0x06002303 RID: 8963 RVA: 0x00144D74 File Offset: 0x00143D74
	private static void ᜀ(XmlReader A_0, sprᲹ A_1)
	{
		int num = 15;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_00F4;
			case 2:
				goto IL_0174;
			case 3:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				A_1.ᜀ(sprℳ.ᜀ(A_0, RecordTableEnumerator.b("⍄⹆ⱈ❊⥌", num), -1));
				A_1.ᜀ(spr\u2005.ᜀ(A_0));
				A_1.ᜁ(sprℳ.ᜁ(A_0, RecordTableEnumerator.b("❄㹆᥈⑊㹌♎═㩒㩔㥖", num)));
				A_1.ᜂ(sprℳ.ᜁ(A_0, RecordTableEnumerator.b("㝄≆╈⩊㥌♎❐㙒", num)));
				A_1.ᜀ(sprℳ.ᜁ(A_0, RecordTableEnumerator.b("㙄≆╈⹊⹌㭎㑐㝒", num)));
				A_0.Read();
				num2 = 5;
				continue;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0120;
				}
				break;
			case 5:
				if (A_0.LocalName != RecordTableEnumerator.b("㵄", num))
				{
					num2 = 1;
					continue;
				}
				goto IL_0176;
			}
			IL_0031:
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 3;
			continue;
			goto IL_0031;
		}
		IL_00F4:
		throw new XmlException(RecordTableEnumerator.b("い⥆ⱈ㍊㵌⩎㉐❒ご㍖祘Ṛㅜ㩞ౠ٢\u0b64፦䥨Ὢ౬\u086e", num));
		IL_0120:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㝄≆⡈⽊⡌㵎", num));
		IL_0174:
		throw new ArgumentNullException(RecordTableEnumerator.b("㝄≆⽈⹊㽌⩎㽐げご", num));
		IL_0176:
		if (true)
		{
		}
		int num3 = sprℳ.ᜂ(A_0, RecordTableEnumerator.b("㍄", num));
		A_1.ᜃ().Add(num3);
		A_0.Read();
	}

	// Token: 0x06002304 RID: 8964 RVA: 0x00144F28 File Offset: 0x00143F28
	private static void ᜄ(XmlReader A_0, XlsPivotCache A_1)
	{
		int num = 5;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				if (A_0.LocalName != RecordTableEnumerator.b("堺尼尾⥀♂\u0d44⹆ⱈ㥊ⱌ㵎㉐㭒㱔㉖⩘", num))
				{
					num2 = 8;
					continue;
				}
				num2 = 2;
				continue;
			case 2:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 5;
				continue;
			case 3:
				goto IL_0089;
			case 4:
				goto IL_0050;
			case 5:
				if (A_1.PreservedElements != null)
				{
					num2 = 6;
					continue;
				}
				return;
			case 6:
			{
				A_0.MoveToElement();
				Stream stream = ShapeParser.ReadNodeAsStream(A_0);
				A_1.PreservedElements.Add(RecordTableEnumerator.b("堺尼尾⥀♂\u0d44⹆ⱈ㥊ⱌ㵎㉐㭒㱔㉖⩘", num), stream);
				num2 = 7;
				continue;
			}
			case 7:
				return;
			case 8:
				goto IL_00B9;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 4;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_0050:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
		}
		IL_0089:
		throw new ArgumentNullException(RecordTableEnumerator.b("堺尼尾⥀♂", num));
		IL_00B9:;
	}

	// Token: 0x06002305 RID: 8965 RVA: 0x0014507C File Offset: 0x0014407C
	private static void ᜃ(XmlReader A_0, XlsPivotCache A_1)
	{
		int num = 8;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1.PreservedElements != null)
				{
					num2 = 1;
					continue;
				}
				return;
			case 1:
			{
				A_0.MoveToElement();
				Stream stream = ShapeParser.ReadNodeAsStream(A_0);
				A_1.PreservedElements.Add(RecordTableEnumerator.b("唽〿⭁㝃", num), stream);
				num2 = 7;
				continue;
			}
			case 2:
				goto IL_0048;
			case 4:
				if (A_1 == null)
				{
					num2 = 5;
					continue;
				}
				num2 = 0;
				continue;
			case 5:
				goto IL_0081;
			case 6:
				goto IL_00B1;
			case 7:
				goto IL_00E9;
			case 8:
				if (A_0.LocalName != RecordTableEnumerator.b("唽〿⭁㝃", num))
				{
					num2 = 6;
					continue;
				}
				num2 = 4;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 8;
			}
		}
		IL_0048:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
		}
		IL_0081:
		throw new ArgumentNullException(RecordTableEnumerator.b("崽ℿ⅁ⱃ⍅", num));
		IL_00B1:
		return;
		IL_00E9:
		if (true)
		{
		}
	}

	// Token: 0x06002306 RID: 8966 RVA: 0x001451D0 File Offset: 0x001441D0
	private static void ᜂ(XmlReader A_0, XlsPivotCache A_1)
	{
		int num = 19;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				A_0.MoveToElement();
				Stream stream = ShapeParser.ReadNodeAsStream(A_0);
				A_1.PreservedElements.Add(RecordTableEnumerator.b("ⵈ≊⁌⩎㽐⁒㱔㡖㝘⡚", num), stream);
				num2 = 1;
				continue;
			}
			case 1:
				return;
			case 2:
				goto IL_0081;
			case 4:
				goto IL_0048;
			case 5:
				if (A_0.LocalName != RecordTableEnumerator.b("ⵈ≊⁌⩎㽐⁒㱔㡖㝘⡚", num))
				{
					num2 = 6;
					continue;
				}
				num2 = 7;
				continue;
			case 6:
				goto IL_00B1;
			case 7:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 8;
				continue;
			case 8:
				if (true)
				{
				}
				if (A_1.PreservedElements != null)
				{
					num2 = 0;
					continue;
				}
				return;
			}
			if (A_0 == null)
			{
				num2 = 4;
			}
			else
			{
				num2 = 5;
			}
		}
		IL_0048:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊ⱌ⭎㑐⅒", num));
		}
		IL_0081:
		throw new ArgumentNullException(RecordTableEnumerator.b("⩈⩊⹌❎㑐", num));
		IL_00B1:;
	}

	// Token: 0x06002307 RID: 8967 RVA: 0x00145324 File Offset: 0x00144324
	private static void ᜁ(XmlReader A_0, XlsPivotCache A_1)
	{
		int num = 6;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.LocalName != RecordTableEnumerator.b("儻嬽ℿㅁㅃ㑅ⵇ\u0d49㹋⅍╏≑❓", num))
				{
					num2 = 8;
					continue;
				}
				num2 = 7;
				continue;
			case 1:
				if (true)
				{
				}
				break;
			case 2:
				goto IL_0089;
			case 3:
			{
				A_0.MoveToElement();
				Stream stream = ShapeParser.ReadNodeAsStream(A_0);
				A_1.PreservedElements.Add(RecordTableEnumerator.b("儻嬽ℿㅁㅃ㑅ⵇ\u0d49㹋⅍╏≑❓", num), stream);
				num2 = 4;
				continue;
			}
			case 4:
				return;
			case 5:
				goto IL_0050;
			case 6:
				if (A_1.PreservedElements != null)
				{
					num2 = 3;
					continue;
				}
				return;
			case 7:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 6;
				continue;
			case 8:
				goto IL_00B9;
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
		IL_0050:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("主嬽ℿ♁⅃㑅", num));
		}
		IL_0089:
		throw new ArgumentNullException(RecordTableEnumerator.b("弻弽⌿⩁⅃", num));
		IL_00B9:;
	}

	// Token: 0x06002308 RID: 8968 RVA: 0x00145478 File Offset: 0x00144478
	private static void ᜀ(XmlReader A_0, XlsPivotCache A_1)
	{
		int num = 5;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.LocalName != RecordTableEnumerator.b("嘺尼伾㉀", num))
				{
					num2 = 8;
					continue;
				}
				num2 = 4;
				continue;
			case 1:
				goto IL_0048;
			case 2:
			{
				A_0.MoveToElement();
				Stream stream = ShapeParser.ReadNodeAsStream(A_0);
				A_1.PreservedElements.Add(RecordTableEnumerator.b("嘺尼伾㉀", num), stream);
				num2 = 7;
				continue;
			}
			case 3:
				goto IL_0081;
			case 4:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 5;
				continue;
			case 5:
				if (A_1.PreservedElements != null)
				{
					num2 = 2;
					continue;
				}
				return;
			case 7:
				return;
			case 8:
				goto IL_00B1;
			}
			if (A_0 == null)
			{
				num2 = 1;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_0048:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		default:
			if (false)
			{
			}
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
		}
		IL_0081:
		throw new ArgumentNullException(RecordTableEnumerator.b("堺尼尾⥀♂", num));
		IL_00B1:;
	}

	// Token: 0x06002309 RID: 8969 RVA: 0x001455CC File Offset: 0x001445CC
	internal static DataSourceType ᜁ(string A_0)
	{
		int num = 15;
		DataSourceType dataSourceType;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return dataSourceType;
			default:
			{
				if (false)
				{
				}
				dataSourceType = DataSourceType.Worksheet;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return dataSourceType;
					case 1:
						if (A_0 != null)
						{
							num2 = 3;
							continue;
						}
						return dataSourceType;
					case 2:
						return dataSourceType;
					case 3:
						num2 = 10;
						continue;
					case 4:
						if (!(A_0 == RecordTableEnumerator.b("㙄⑆ⱈ╊ⱌ㵎㡐㱒", num)))
						{
							num2 = 7;
							continue;
						}
						dataSourceType = DataSourceType.ScenarioPivotTable;
						num2 = 13;
						continue;
					case 5:
						if (!(A_0 == RecordTableEnumerator.b("♄⡆❈㡊≌⍎㡐㝒㑔⍖じ㑚㍜", num)))
						{
							num2 = 14;
							continue;
						}
						dataSourceType = DataSourceType.Consolidation;
						num2 = 11;
						continue;
					case 6:
						return dataSourceType;
					case 7:
						num2 = 6;
						continue;
					case 8:
						if (true)
						{
						}
						num2 = 4;
						continue;
					case 9:
						if (!(A_0 == RecordTableEnumerator.b("⁄㽆㵈⹊㽌ⅎぐ㽒", num)))
						{
							num2 = 8;
							continue;
						}
						dataSourceType = DataSourceType.ExternalData;
						num2 = 2;
						continue;
					case 10:
						if (!(A_0 == RecordTableEnumerator.b("㉄⡆㭈⁊㹌❎㑐㙒⅔", num)))
						{
							num2 = 12;
							continue;
						}
						dataSourceType = DataSourceType.Worksheet;
						num2 = 0;
						continue;
					case 11:
						return dataSourceType;
					case 12:
						num2 = 5;
						continue;
					case 13:
						return dataSourceType;
					case 14:
						num2 = 9;
						continue;
					}
					break;
				}
				break;
			}
			}
		}
		return dataSourceType;
	}

	// Token: 0x0600230A RID: 8970 RVA: 0x00145788 File Offset: 0x00144788
	private static int ᜂ(XmlReader A_0, string A_1)
	{
		while (!A_0.MoveToAttribute(A_1))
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
				if (true)
				{
				}
				return 0;
			}
		}
		string value = A_0.Value;
		return XmlConvert.ToInt32(value);
	}

	// Token: 0x0600230B RID: 8971 RVA: 0x001457E0 File Offset: 0x001447E0
	private static int ᜀ(XmlReader A_0, string A_1, int A_2)
	{
		while (!A_0.MoveToAttribute(A_1))
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			}
			if (false)
			{
			}
			return A_2;
		}
		if (true)
		{
		}
		string value = A_0.Value;
		return XmlConvert.ToInt32(value);
	}

	// Token: 0x0600230C RID: 8972 RVA: 0x00145838 File Offset: 0x00144838
	private static bool ᜁ(XmlReader A_0, string A_1)
	{
		while (!A_0.MoveToAttribute(A_1))
		{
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
				return false;
			}
		}
		string value = A_0.Value;
		return XmlConvert.ToBoolean(value);
	}

	// Token: 0x0600230D RID: 8973 RVA: 0x00145890 File Offset: 0x00144890
	private static bool ᜀ(XmlReader A_0, string A_1, bool A_2)
	{
		while (!A_0.MoveToAttribute(A_1))
		{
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
				return A_2;
			}
		}
		string value = A_0.Value;
		return XmlConvert.ToBoolean(value);
	}

	// Token: 0x0600230E RID: 8974 RVA: 0x001458E8 File Offset: 0x001448E8
	private static string ᜀ(XmlReader A_0, string A_1)
	{
		while (!A_0.MoveToAttribute(A_1))
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			}
			if (false)
			{
			}
			return null;
		}
		if (true)
		{
		}
		return A_0.Value;
	}

	// Token: 0x0600230F RID: 8975 RVA: 0x00145938 File Offset: 0x00144938
	private static string ᜀ(string A_0)
	{
		int num = 18;
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				char c = '[';
				text = A_0.Split(new char[] { c })[0];
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00A1;
					case 1:
						IL_0055:
						if (text.Contains(RecordTableEnumerator.b("潇", num)))
						{
							num2 = 2;
							continue;
						}
						goto IL_00A1;
					case 2:
						text = text.Split(new char[] { '\'' })[1];
						num2 = 0;
						continue;
					}
					break;
					IL_00A1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0055;
					default:
						goto IL_00B7;
					}
				}
			}
			IL_00B7:
			if (false)
			{
			}
			return text;
		}
		}
	}
}
