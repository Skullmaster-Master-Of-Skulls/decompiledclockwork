using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.PivotTables;
using Spire.Xls.Core.Spreadsheet.XmlReaders.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x02000499 RID: 1177
internal class spr\u2171
{
	// Token: 0x06004862 RID: 18530 RVA: 0x002BAB5C File Offset: 0x002B9B5C
	public static void ᜀ(XmlWriter A_0, XlsPivotCache A_1, IWorkbook A_2, string A_3, RelationsCollection A_4)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			XlsWorkbook xlsWorkbook;
			for (;;)
			{
				xlsWorkbook = A_2 as XlsWorkbook;
				int num2 = 3;
				for (;;)
				{
					spr\u20A6 spr_u20A;
					switch (num2)
					{
					case 0:
						A_0.WriteAttributeString(RecordTableEnumerator.b("儷帹", num), RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹፻\u187d\ue67f\ueb81\ue783\ue385첇\ue589\uef8bﮍﶏ\uf791望\ue295랗ꢙ겛꺝隟趡횣쎥쒧쮩\ud8ab잭\udfaf\udcb1잳\udeb5톷쪹쾻", num), A_3);
						num2 = 7;
						continue;
					case 1:
						spr\u2171.ᜀ(A_2 as XlsWorkbook, spr_u20A);
						num2 = 4;
						continue;
					case 2:
						goto IL_0098;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02FC;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							if (xlsWorkbook.PreservesPivotCache.Count > 0)
							{
								num2 = 2;
								continue;
							}
							A_0.WriteStartElement(RecordTableEnumerator.b("䠷匹䨻儽㐿Ł╃╅⁇⽉ࡋ⭍㙏㭑㩓㽕ⱗ㍙㍛そ", num), RecordTableEnumerator.b("倷丹䠻丽稿流歃㕅⭇≉⥋⍍ㅏ⅑穓㥕⡗㽙㉛♝ൟ\u0e61ɣ॥\u1a67ݩ൫\u1a6d\u036f山\u1b73ѵί啹\u0f7b\u0e7d\uf27f\ue781\ue583\ue285ﮇ\ue289\ue98b\ueb8d\ue48fﾑ\uf893릕ꪗꪙ겛ꢝ辟쾡얣쾥욧", num));
							num2 = 6;
							continue;
						}
						break;
					case 4:
						return;
					case 5:
						if (spr_u20A != null)
						{
							num2 = 1;
							continue;
						}
						return;
					case 6:
						if (A_3 != null)
						{
							num2 = 0;
							continue;
						}
						goto IL_009D;
					case 7:
						goto IL_02FC;
					}
					break;
					IL_009D:
					A_0.WriteAttributeString(RecordTableEnumerator.b("䨷弹娻䰽┿ㅁⱃ⍅ⱇࡉ㕋", num), A_2.Author);
					double num3 = A_1.RefreshDate.ToOADate();
					A_0.WriteAttributeString(RecordTableEnumerator.b("䨷弹娻䰽┿ㅁⱃ⍅ⱇ\u0e49ⵋ㩍㕏", num), XmlConvert.ToString(num3));
					A_0.WriteAttributeString(RecordTableEnumerator.b("嬷䠹夻弽㐿❁⁃၅ⵇ㡉㽋❍㽏㱑", num), 3.ToString());
					A_0.WriteAttributeString(RecordTableEnumerator.b("䨷弹娻䰽┿ㅁⱃ⍅ⱇ᱉⥋㱍⍏㭑㭓㡕", num), 3.ToString());
					A_0.WriteAttributeString(RecordTableEnumerator.b("唷匹刻氽┿⑁㙃⍅㭇≉ⵋⱍ㱏㝑ɓ㍕⩗⥙㕛ㅝ\u0e5f", num), 3.ToString());
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("娷嬹弻唽✿ぁ⭃㍅♇⹉ᵋ㭍㕏⁑ⵓ", num), A_1.IsBackgroundQuery, false);
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("崷吹崻尽ⰿ❁ᙃ⍅⹇㡉⥋㵍㡏", num), A_1.EnableRefresh, false);
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䨷弹娻䰽┿ㅁⱃ\u0945♇ى⍋⽍㑏", num), A_1.IsRefreshOnLoad, false);
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("儷吹䨻弽ⰿ⭁⁃", num), A_1.IsInvalidData, false);
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("圷䨹䠻圽ⴿ⭁㹃⍅Շ⽉⅋⅍≏⭑", num), A_1.IsOptimizedCache, false);
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䴷䨹嬻䰽ℿ♁⅃\u0945♇ᡉ⥋⡍≏㝑❓㹕", num), A_1.IsUpgradeOnRefresh, false);
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䬷伹䰻丽⼿ぁぃ\u0745ⱇ㱉ⵋ⁍㍏㝑こቕ⩗㍙せ㉝", num), A_1.SupportAdvancedDrill, false);
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䬷伹䰻丽⼿ぁぃᕅ㵇⡉㵋㭍㕏⁑ⵓ", num), A_1.IsSupportSubQuery, false);
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䬷嬹䨻嬽п⍁ぃ❅", num), A_1.IsSaveData, true);
					A_0.WriteAttributeString(RecordTableEnumerator.b("䨷弹弻儽㈿♁\u0743⥅㵇⑉㡋", num), A_1.RecordCount.ToString());
					spr\u2171.ᜁ(A_0, A_1, A_4);
					spr\u2171.ᜀ(A_0, A_1.CacheFields, A_1.HasNamedRange);
					spr\u2171.ᜀ(A_0, A_1.CacheFields);
					spr\u2171.ᜄ(A_0, A_1);
					spr\u2171.ᜃ(A_0, A_1);
					spr\u2171.ᜂ(A_0, A_1);
					spr\u2171.ᜁ(A_0, A_1);
					spr\u2171.ᜀ(A_0, A_1);
					A_0.WriteEndElement();
					spr_u20A = A_1.SourceRange as spr\u20A6;
					num2 = 5;
					continue;
					IL_02FC:
					goto IL_009D;
				}
			}
			IL_0098:
			Stream stream = xlsWorkbook.PreservesPivotCache[0];
			stream.Position = 0L;
			ShapeParser.WriteNodeFromStream(A_0, stream);
			xlsWorkbook.PreservesPivotCache.RemoveAt(0);
			return;
		}
		}
	}

	// Token: 0x06004863 RID: 18531 RVA: 0x002BAEF4 File Offset: 0x002B9EF4
	private static void ᜀ(XlsWorkbook A_0, spr\u20A6 A_1)
	{
		for (;;)
		{
			A_1.ᝈ();
			int num = A_1.\u1754();
			int num2 = 8;
			for (;;)
			{
				int num3;
				IXLSRange ixlsrange;
				switch (num2)
				{
				case 0:
					goto IL_006A;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0080;
					default:
						if (false)
						{
						}
						num++;
						num2 = 10;
						continue;
					}
					break;
				case 2:
					return;
				case 3:
					if (num3 > A_1.\u171E())
					{
						num2 = 1;
						continue;
					}
					goto IL_0080;
				case 4:
					goto IL_004C;
				case 5:
					if (ixlsrange.HasString)
					{
						num2 = 9;
						continue;
					}
					goto IL_006A;
				case 6:
					goto IL_004C;
				case 7:
					if (num > A_1.ᝉ())
					{
						num2 = 2;
						continue;
					}
					num3 = A_1.ᝎ();
					num2 = 6;
					continue;
				case 8:
					goto IL_00A9;
				case 9:
					A_0.InnerSST.AddIncrease(ixlsrange.Text, true);
					num2 = 0;
					continue;
				case 10:
					goto IL_00A9;
				}
				break;
				IL_004C:
				num2 = 3;
				continue;
				IL_006A:
				num3++;
				if (true)
				{
				}
				num2 = 4;
				continue;
				IL_0080:
				ixlsrange = A_1.ᜀ(num, num3);
				num2 = 5;
				continue;
				IL_00A9:
				num2 = 7;
			}
		}
	}

	// Token: 0x06004864 RID: 18532 RVA: 0x002BB03C File Offset: 0x002BA03C
	private static void ᜀ(XmlWriter A_0, sprᾷ A_1, bool A_2)
	{
		int num = 11;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0063;
			case 1:
				goto IL_00EA;
			case 2:
				goto IL_00AB;
			case 3:
				goto IL_00CF;
			case 4:
			{
				int num3;
				int count;
				if (num3 >= count)
				{
					num2 = 3;
					continue;
				}
				XlsPivotCacheField xlsPivotCacheField = A_1.ᜀ(num3);
				spr\u2171.ᜁ(A_0, xlsPivotCacheField, A_2);
				num3++;
				num2 = 5;
				continue;
			}
			case 5:
				goto IL_00AB;
			case 7:
			{
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				int count = A_1.Count;
				A_0.WriteStartElement(RecordTableEnumerator.b("≀≂♄⽆ⱈ\u0d4a\u244c⩎㵐㝒♔", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("≀ⱂい⥆㵈", num), count.ToString());
				int num3 = 0;
				num2 = 2;
				continue;
			}
			}
			if (A_0 != null)
			{
				num2 = 7;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00CF;
			default:
				if (false)
				{
				}
				num2 = 0;
				continue;
			}
			IL_00AB:
			num2 = 4;
		}
		IL_0063:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙀ㅂⱄ㍆ⱈ㥊", num));
		IL_00CF:
		A_0.WriteEndElement();
		return;
		IL_00EA:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("❀⩂⁄⭆ⵈ㡊\u0e4c⁎㵐㽒ご㑖ⵘ㉚㉜ㅞ", num));
	}

	// Token: 0x06004865 RID: 18533 RVA: 0x002BB18C File Offset: 0x002BA18C
	private static void ᜁ(XmlWriter A_0, XlsPivotCacheField A_1, bool A_2)
	{
		int num = 1;
		int num2 = 25;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_024F;
			case 1:
				A_0.WriteAttributeString(RecordTableEnumerator.b("弶倸帺似帾㍀⁂ⵄ㹆", num), A_1.Hierarchy.ToString());
				num2 = 18;
				continue;
			case 2:
				goto IL_03CC;
			case 3:
				if (A_1.Caption != null)
				{
					num2 = 13;
					continue;
				}
				goto IL_03CC;
			case 4:
				spr\u2171.ᜀ(A_0, A_1, A_1.ParentFeildGroupIndex);
				num2 = 14;
				continue;
			case 5:
				goto IL_026B;
			case 6:
				goto IL_0176;
			case 7:
				if (true)
				{
				}
				goto IL_0176;
			case 8:
				if (A_1.Level > 0)
				{
					num2 = 26;
					continue;
				}
				goto IL_028D;
			case 9:
				A_0.WriteAttributeString(RecordTableEnumerator.b("儶嘸䤺值䨾ⵀ≂", num), A_1.Formula);
				num2 = 24;
				continue;
			case 10:
				goto IL_00A5;
			case 11:
				goto IL_00AA;
			case 12:
				goto IL_01AD;
			case 13:
				A_0.WriteAttributeString(RecordTableEnumerator.b("吶堸䬺䤼嘾⹀ⵂ", num), A_1.Caption);
				num2 = 2;
				continue;
			case 14:
				goto IL_0288;
			case 15:
				if (A_1.Hierarchy > 0)
				{
					num2 = 1;
					continue;
				}
				goto IL_02E0;
			case 16:
				if (A_1.IsFieldGroup)
				{
					num2 = 0;
					continue;
				}
				num2 = 19;
				continue;
			case 17:
				if (A_1 == null)
				{
					num2 = 23;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("吶堸堺唼娾\u0740⩂⁄⭆ⵈ", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("夶堸嘺堼", num), A_1.Name);
				A_0.WriteAttributeString(RecordTableEnumerator.b("夶䰸嘺笼刾㕀\u0a42⅄", num), A_1.NumFormatIndex.ToString());
				num2 = 15;
				continue;
			case 18:
				goto IL_02E0;
			case 19:
				if (A_1.ParentFeildGroupIndex != -1)
				{
					num2 = 4;
					continue;
				}
				goto IL_03EF;
			case 20:
				goto IL_028D;
			case 21:
				if (!A_1.FieldGroup.ᜊ())
				{
					num2 = 12;
					continue;
				}
				goto IL_00AA;
			case 22:
				if (A_1.IsFormulaField)
				{
					num2 = 11;
					continue;
				}
				spr\u2171.ᜀ(A_0, A_1, A_2);
				num2 = 7;
				continue;
			case 23:
				goto IL_0320;
			case 24:
				goto IL_01F7;
			case 26:
				A_0.WriteAttributeString(RecordTableEnumerator.b("嬶尸䴺堼匾", num), A_1.Level.ToString());
				num2 = 20;
				continue;
			case 27:
				if (A_1.IsFieldGroup)
				{
					num2 = 29;
					continue;
				}
				goto IL_01AD;
			case 28:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_024F;
				default:
					if (false)
					{
					}
					if (A_1.IsFormulaField)
					{
						num2 = 9;
						continue;
					}
					goto IL_01F7;
				}
				break;
			case 29:
				num2 = 21;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 10;
				continue;
			}
			num2 = 17;
			continue;
			IL_00AA:
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("匶堸伺尼崾\u2040あ⁄ņ⁈⹊⅌⭎", num), A_1.IsDataBaseField, true);
			num2 = 6;
			continue;
			IL_0176:
			num2 = 16;
			continue;
			IL_01AD:
			num2 = 22;
			continue;
			IL_01F7:
			num2 = 3;
			continue;
			IL_024F:
			spr\u2171.ᜀ(A_0, A_1);
			num2 = 5;
			continue;
			IL_028D:
			num2 = 28;
			continue;
			IL_02E0:
			num2 = 8;
			continue;
			IL_03CC:
			num2 = 27;
		}
		IL_00A5:
		throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
		IL_026B:
		IL_0288:
		goto IL_03EF;
		IL_0320:
		throw new ArgumentNullException(RecordTableEnumerator.b("儶倸帺儼嬾", num));
		IL_03EF:
		A_0.WriteEndElement();
	}

	// Token: 0x06004866 RID: 18534 RVA: 0x002BB590 File Offset: 0x002BA590
	private static void ᜀ(XmlWriter A_0, XlsPivotCacheField A_1, bool A_2)
	{
		int num = 1;
		switch (0)
		{
		default:
			for (;;)
			{
				IList<object> list = A_1.Items;
				A_0.WriteStartElement(RecordTableEnumerator.b("䐶儸娺似娾╀\u0a42ㅄ≆⑈㡊", num));
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("吶嘸为匼䬾", num), A_1.ItemCount, 0);
				PivotDataType dataType = A_1.DataType;
				bool flag = (dataType & PivotDataType.String) != (PivotDataType)0;
				int num2 = 19;
				for (;;)
				{
					bool flag2;
					bool flag3;
					bool flag4;
					bool flag5;
					bool flag6;
					bool flag7;
					bool flag8;
					bool flag10;
					bool flag11;
					bool? flag12;
					int num3;
					int count;
					List<int> list2;
					switch (num2)
					{
					case 0:
						goto IL_045D;
					case 1:
						spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("嬶嘸唺娼款⑀㭂ㅄ", num), flag2, false);
						flag3 = true;
						num2 = 44;
						continue;
					case 2:
						if (!flag4)
						{
							num2 = 53;
							continue;
						}
						goto IL_045D;
					case 3:
						goto IL_0882;
					case 4:
						goto IL_0367;
					case 5:
						goto IL_0866;
					case 6:
						if (true)
						{
						}
						num2 = 63;
						continue;
					case 7:
						goto IL_03A4;
					case 8:
						flag5 = false;
						goto IL_0380;
					case 9:
						spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("吶嘸唺䤼帾⡀ⵂ㙄\u0a46⁈㍊⡌⭎Ր⩒╔㉖⩘", num), flag4, false);
						num2 = 16;
						continue;
					case 10:
						goto IL_0882;
					case 11:
						num2 = 22;
						continue;
					case 12:
						goto IL_03A4;
					case 13:
						if (!flag3)
						{
							num2 = 5;
							continue;
						}
						goto IL_08A6;
					case 14:
						if ((dataType & (PivotDataType.Number | PivotDataType.Date)) != (PivotDataType)0)
						{
							num2 = 35;
							continue;
						}
						spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("吶嘸唺䤼帾⡀ⵂ㙄Ն╈⩊⍌\u244e", num), flag6, false);
						num2 = 60;
						continue;
					case 15:
						if (!flag)
						{
							num2 = 23;
							continue;
						}
						goto IL_0493;
					case 16:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_05B2;
						default:
							if (false)
							{
							}
							if (!flag4)
							{
								num2 = 26;
								continue;
							}
							flag3 = false;
							num2 = 12;
							continue;
						}
						break;
					case 17:
						num2 = 50;
						continue;
					case 18:
						flag7 = true;
						goto IL_0635;
					case 19:
						if ((dataType & PivotDataType.Integer) != (PivotDataType)0)
						{
							num2 = 31;
							continue;
						}
						num2 = 39;
						continue;
					case 20:
						if (!flag8)
						{
							num2 = 9;
							continue;
						}
						num2 = 40;
						continue;
					case 21:
					{
						bool? flag9 = A_1.IsParsed;
						num2 = 55;
						continue;
					}
					case 22:
						flag7 = flag;
						goto IL_0635;
					case 23:
						goto IL_0241;
					case 24:
						if (flag10)
						{
							num2 = 30;
							continue;
						}
						goto IL_0241;
					case 25:
						if (!flag6)
						{
							num2 = 17;
							continue;
						}
						goto IL_045D;
					case 26:
						spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("吶嘸唺䤼帾⡀ⵂ㙄ᑆ㵈㥊\u244cⅎ㙐", num), flag, !flag);
						num2 = 7;
						continue;
					case 27:
						goto IL_06FB;
					case 28:
						if (flag6)
						{
							num2 = 38;
							continue;
						}
						goto IL_04DF;
					case 29:
						goto IL_04DF;
					case 30:
						num2 = 15;
						continue;
					case 31:
						num2 = 41;
						continue;
					case 32:
						if (flag)
						{
							num2 = 48;
							continue;
						}
						goto IL_02AE;
					case 33:
						goto IL_0346;
					case 34:
					{
						bool? flag9;
						flag5 = flag9 != null;
						goto IL_0380;
					}
					case 35:
						num2 = 25;
						continue;
					case 36:
						goto IL_071C;
					case 37:
						if (flag2)
						{
							num2 = 1;
							continue;
						}
						goto IL_074E;
					case 38:
						flag3 = false;
						num2 = 29;
						continue;
					case 39:
						flag11 = false;
						goto IL_0813;
					case 40:
						if (flag8)
						{
							num2 = 54;
							continue;
						}
						goto IL_02AE;
					case 41:
						flag11 = (dataType & PivotDataType.Float) == (PivotDataType)0;
						goto IL_0813;
					case 42:
						num2 = 43;
						continue;
					case 43:
						if (!flag8)
						{
							num2 = 27;
							continue;
						}
						goto IL_0493;
					case 44:
						goto IL_074E;
					case 45:
						num2 = 62;
						continue;
					case 46:
						if (flag12 != null)
						{
							num2 = 21;
							continue;
						}
						goto IL_071C;
					case 47:
					{
						if (num3 >= count)
						{
							num2 = 4;
							continue;
						}
						bool flag13 = list.Contains(num3);
						object obj = list[num3];
						spr\u2171.ᜀ(A_0, obj, flag13);
						num3++;
						num2 = 61;
						continue;
					}
					case 48:
						spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("吶嘸唺䤼帾⡀ⵂ㙄\u0346⡈㽊⡌", num), flag8, !flag8);
						spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("吶嘸唺䤼帾⡀ⵂ㙄\u0a46⁈㍊⡌⭎Ր⩒╔㉖⩘", num), flag4, false);
						spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("吶嘸唺䤼帾⡀ⵂ㙄Ն╈⩊⍌\u244e", num), flag6, false);
						flag3 = false;
						num2 = 3;
						continue;
					case 49:
						if (dataType != (PivotDataType.Number | PivotDataType.Integer | PivotDataType.Blank))
						{
							num2 = 6;
							continue;
						}
						goto IL_045D;
					case 50:
						if (dataType != (PivotDataType.Blank | PivotDataType.Date))
						{
							num2 = 45;
							continue;
						}
						goto IL_045D;
					case 51:
						num2 = 49;
						continue;
					case 52:
						goto IL_0882;
					case 53:
						A_0.WriteAttributeString(RecordTableEnumerator.b("吶嘸唺䤼帾⡀ⵂ㙄ᑆⱈ♊\u244cɎ㡐⭒ご㍖൘≚ⵜ㩞በ", num), RecordTableEnumerator.b("\u0736", num));
						flag3 = false;
						num2 = 0;
						continue;
					case 54:
						num2 = 32;
						continue;
					case 55:
					{
						bool? flag9;
						if (flag9.GetValueOrDefault())
						{
							goto IL_05B2;
						}
						num2 = 8;
						continue;
					}
					case 56:
						flag3 = false;
						num2 = 36;
						continue;
					case 57:
						flag7 = false;
						goto IL_0635;
					case 58:
						num2 = 34;
						continue;
					case 59:
						if (list2.Count <= 0)
						{
							num2 = 66;
							continue;
						}
						goto IL_0866;
					case 60:
						goto IL_0882;
					case 61:
						goto IL_0346;
					case 62:
						if (dataType != (PivotDataType.Number | PivotDataType.Blank))
						{
							num2 = 51;
							continue;
						}
						goto IL_045D;
					case 63:
						if (dataType != (PivotDataType.Number | PivotDataType.Integer | PivotDataType.Blank | PivotDataType.Float))
						{
							num2 = 67;
							continue;
						}
						goto IL_045D;
					case 64:
						if (flag8)
						{
							num2 = 11;
							continue;
						}
						num2 = 57;
						continue;
					case 65:
						if (flag10)
						{
							num2 = 42;
							continue;
						}
						goto IL_06FB;
					case 66:
						num2 = 13;
						continue;
					case 67:
						num2 = 2;
						continue;
					case 68:
						goto IL_071C;
					}
					break;
					IL_0241:
					num2 = 65;
					continue;
					IL_02AE:
					bool flag14;
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("吶嘸唺䤼帾⡀ⵂ㙄\u0946♈╊\u094c⹎═㙒", num), flag14, !flag14);
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("吶嘸唺䤼帾⡀ⵂ㙄\u0346⡈㽊⡌", num), flag8, !flag8);
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("吶嘸唺䤼帾⡀ⵂ㙄ᑆ㵈㥊\u244cⅎ㙐", num), flag, !flag);
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("吶嘸唺䤼帾⡀ⵂ㙄Ն╈⩊⍌\u244e", num), flag6, false);
					flag3 = false;
					num2 = 10;
					continue;
					IL_0346:
					num2 = 47;
					continue;
					IL_0380:
					if (flag5)
					{
						num2 = 56;
						continue;
					}
					flag3 = true;
					num2 = 68;
					continue;
					IL_03A4:
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("吶嘸唺䤼帾⡀ⵂ㙄Ն╈⩊⍌\u244e", num), flag6, false);
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("吶嘸唺䤼帾⡀ⵂ㙄\u0946㱈♊⽌⩎⍐", num), flag10, !flag10);
					bool flag15;
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("吶嘸唺䤼帾⡀ⵂ㙄ๆ❈㽊⡌⡎㑐⅒", num), flag15, !flag15);
					num2 = 52;
					continue;
					IL_045D:
					num2 = 20;
					continue;
					IL_0493:
					num2 = 18;
					continue;
					IL_04DF:
					num2 = 37;
					continue;
					IL_05B2:
					num2 = 58;
					continue;
					IL_0635:
					flag4 = flag7;
					flag3 = false;
					flag2 = (dataType & PivotDataType.LongText) != (PivotDataType)0;
					num2 = 14;
					continue;
					IL_06FB:
					num2 = 64;
					continue;
					IL_071C:
					list2 = spr\u2171.ᜀ(A_1);
					num2 = 59;
					continue;
					IL_074E:
					flag12 = A_1.IsParsed;
					num2 = 46;
					continue;
					IL_0813:
					flag15 = flag11;
					flag10 = (dataType & PivotDataType.Number) != (PivotDataType)0;
					flag8 = (dataType & PivotDataType.Date) != (PivotDataType)0;
					flag14 = (dataType & ~(PivotDataType.Blank | PivotDataType.Date)) != (PivotDataType)0;
					flag6 = (dataType & PivotDataType.Blank) != (PivotDataType)0;
					num2 = 24;
					continue;
					IL_0866:
					num3 = 0;
					count = list.Count;
					num2 = 33;
					continue;
					IL_0882:
					num2 = 28;
				}
			}
			IL_0367:
			IL_08A6:
			A_0.WriteEndElement();
			return;
		}
	}

	// Token: 0x06004867 RID: 18535 RVA: 0x002BBE4C File Offset: 0x002BAE4C
	private static void ᜁ(XmlWriter A_0, XlsPivotCache A_1, RelationsCollection A_2)
	{
		int num = 2;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				if (true)
				{
				}
				if (A_1 == null)
				{
					num2 = 7;
					continue;
				}
				DataSourceType sourceType = A_1.SourceType;
				num2 = 5;
				continue;
			}
			case 1:
				goto IL_00B6;
			case 2:
				return;
			case 3:
			{
				DataSourceType sourceType;
				if (sourceType != DataSourceType.ScenarioPivotTable)
				{
					num2 = 2;
					continue;
				}
				goto IL_007F;
			}
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_012C;
				default:
				{
					if (false)
					{
					}
					DataSourceType sourceType;
					switch (sourceType)
					{
					case DataSourceType.Worksheet:
						goto IL_009B;
					case DataSourceType.ExternalData:
						spr\u2171.ᜅ(A_0, A_1);
						num2 = 1;
						continue;
					case (DataSourceType)3:
						return;
					case DataSourceType.Consolidation:
						goto IL_004A;
					default:
						num2 = 8;
						continue;
					}
					break;
				}
				}
				break;
			case 6:
				goto IL_0048;
			case 7:
				goto IL_007A;
			case 8:
				goto IL_012C;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 0;
			continue;
			IL_012C:
			num2 = 3;
		}
		IL_0048:
		throw new ArgumentNullException(RecordTableEnumerator.b("伷䠹唻䨽┿ぁ", num));
		IL_004A:
		throw new NotImplementedException(RecordTableEnumerator.b("笷唹刻䴽⼿⹁ⵃ≅⥇㹉╋⅍㹏牑ѓ㽕⹗㕙⡛繝\u035f\u0361ݣ\u0e65൧", num));
		IL_007A:
		throw new ArgumentNullException(RecordTableEnumerator.b("嬷嬹弻嘽┿", num));
		IL_007F:
		spr\u2171.ᜆ(A_0, A_1);
		return;
		IL_009B:
		spr\u2171.ᜀ(A_0, A_1, A_2);
		return;
		IL_00B6:;
	}

	// Token: 0x06004868 RID: 18536 RVA: 0x002BBFA8 File Offset: 0x002BAFA8
	private static void ᜆ(XmlWriter A_0, XlsPivotCache A_1)
	{
		int num = 15;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0058;
			case 1:
				goto IL_0080;
			case 3:
				goto IL_008B;
			}
			if (A_0 != null)
			{
				num2 = 1;
				continue;
			}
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
				num2 = 0;
				continue;
			}
			IL_0080:
			if (A_1 != null)
			{
				goto IL_00A1;
			}
			num2 = 3;
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("㉄㕆⁈㽊⡌㵎", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("♄♆⩈⍊⡌", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("♄♆⩈⍊⡌ᱎ㹐♒❔㑖㱘", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("ㅄ㹆㥈⹊", num), RecordTableEnumerator.b("㙄⑆ⱈ╊ⱌ㵎㡐㱒", num));
		A_0.WriteEndElement();
	}

	// Token: 0x06004869 RID: 18537 RVA: 0x002BC094 File Offset: 0x002BB094
	private static void ᜀ(XmlWriter A_0, XlsPivotCache A_1, RelationsCollection A_2)
	{
		int num = 13;
		switch (0)
		{
		default:
			for (;;)
			{
				A_0.WriteStartElement(RecordTableEnumerator.b("⁂⑄⑆ⅈ⹊Ṍ⁎\u2450⅒㙔㉖", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("㝂㱄㝆ⱈ", num), RecordTableEnumerator.b("㑂⩄㕆≈㡊╌⩎㑐❒", num));
				int num2 = 11;
				for (;;)
				{
					string text;
					spr\u20A6 spr_u20A;
					IXLSRange sourceRange;
					switch (num2)
					{
					case 0:
						goto IL_022E;
					case 1:
						A_0.WriteAttributeString(RecordTableEnumerator.b("⩂⅄", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue886\uef88\ued8a\ue48c\uec8e\uf490힒杖\uf496\uec98\uf69a\uf89c\uf19e햠貢鞤鞦馨鶪芬\uddae풰\udfb2풴쎶킸풺펼첾\ua9c0ꫂ뗄듆", num), text);
						num2 = 12;
						continue;
					case 2:
						goto IL_00C3;
					case 3:
						goto IL_00C3;
					case 4:
						goto IL_0230;
					case 5:
						if (spr_u20A != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_0230;
					case 6:
						A_0.WriteAttributeString(RecordTableEnumerator.b("ⵂ⑄⩆ⱈ", num), A_1.RangeName);
						num2 = 2;
						continue;
					case 7:
						if (!A_1.HasNamedRange)
						{
							if (true)
							{
							}
							A_0.WriteAttributeString(RecordTableEnumerator.b("ㅂ⁄ⅆ", num), sourceRange.RangeAddressLocal);
							A_0.WriteAttributeString(RecordTableEnumerator.b("あⵄ≆ⱈ㽊", num), (sourceRange as ICombinedRange).WorksheetName);
							num2 = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_010B;
						default:
							if (false)
							{
							}
							num2 = 6;
							continue;
						}
						break;
					case 8:
						text = spr\u2171.ᜀ(spr_u20A, A_2);
						num2 = 4;
						continue;
					case 9:
					{
						Stream stream = A_1.PreservedElements[RecordTableEnumerator.b("㑂⩄㕆≈㡊╌⩎㑐❒\u0654㡖ⱘ⥚㹜㩞", num)];
						stream.Position = 0L;
						ShapeParser.WriteNodeFromStream(A_0, stream);
						num2 = 13;
						continue;
					}
					case 10:
						if (text != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_021C;
					case 11:
						if (A_1.PreservedElements.ContainsKey(RecordTableEnumerator.b("㑂⩄㕆≈㡊╌⩎㑐❒\u0654㡖ⱘ⥚㹜㩞", num)))
						{
							num2 = 9;
							continue;
						}
						goto IL_010B;
					case 12:
						goto IL_021C;
					case 13:
						goto IL_01C5;
					}
					break;
					IL_00C3:
					num2 = 10;
					continue;
					IL_010B:
					A_0.WriteStartElement(RecordTableEnumerator.b("㑂⩄㕆≈㡊╌⩎㑐❒\u0654㡖ⱘ⥚㹜㩞", num));
					sourceRange = A_1.SourceRange;
					spr_u20A = sourceRange as spr\u20A6;
					text = null;
					num2 = 5;
					continue;
					IL_021C:
					A_0.WriteEndElement();
					num2 = 0;
					continue;
					IL_0230:
					num2 = 7;
				}
			}
			IL_01C5:
			IL_022E:
			A_0.WriteEndElement();
			return;
		}
	}

	// Token: 0x0600486A RID: 18538 RVA: 0x002BC330 File Offset: 0x002BB330
	private static string ᜀ(spr\u20A6 A_0, RelationsCollection A_1)
	{
		int num = 6;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		string text = A_1.GenerateRelationId();
		string fileName = Path.GetFileName(A_0.ᝡ().Workbook.URL);
		A_1[text] = new sprᦨ(fileName, RecordTableEnumerator.b("吻䨽㐿㉁繃楅杇㥉⽋♍㕏㽑㕓╕癗㕙ⱛ㭝\u0e5f\u1a61\u0963\u0a65\u0e67թṫ\u036dᅯٱݳ塵\u1777ࡹ᭻兽\uef7f\ue481\ue283\uef85\ueb87\uef89좋\ue18d\uf38f\ue791煉\uf395\uf697\uee99뎛겝邟銡銣覥\udaa7쾩삫쾭쒯\udbb1\udbb3\ud8b5쮷특햻캽뎿\uedc1ꇃ뻅볇꿉뻋ꃍ뇏뻑飓뿕뛗뇙賛뿝铟諡", num), true);
		return text;
	}

	// Token: 0x0600486B RID: 18539 RVA: 0x002BC3B0 File Offset: 0x002BB3B0
	public static void ᜅ(XmlWriter A_0, XlsPivotCache A_1)
	{
		int num = 14;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 1;
				continue;
			case 1:
				if (A_1.PreservedElements.ContainsKey(RecordTableEnumerator.b("⅃㹅㱇⽉㹋⁍ㅏ㹑", num)))
				{
					num2 = 5;
					continue;
				}
				return;
			case 2:
				goto IL_004D;
			case 4:
				goto IL_00DB;
			case 5:
			{
				Stream stream = A_1.PreservedElements[RecordTableEnumerator.b("⅃㹅㱇⽉㹋⁍ㅏ㹑", num)];
				stream.Position = 0L;
				ShapeParser.WriteNodeFromStream(A_0, stream);
				num2 = 4;
				continue;
			}
			case 6:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_0117;
				}
				break;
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
		IL_004D:
		throw new ArgumentNullException(RecordTableEnumerator.b("㍃㑅ⅇ㹉⥋㱍", num));
		IL_00DB:
		return;
		IL_0117:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("❃❅⭇≉⥋", num));
	}

	// Token: 0x0600486C RID: 18540 RVA: 0x002BC4E0 File Offset: 0x002BB4E0
	public static void ᜀ(XmlWriter A_0, XlsPivotCache A_1, MemoryStream A_2)
	{
		int num = 1;
		for (;;)
		{
			IL_0009:
			switch (0)
			{
			default:
			{
				int num2 = 2;
				for (;;)
				{
					if (true)
					{
					}
					int num5;
					switch (num2)
					{
					case 0:
						goto IL_012A;
					case 1:
						goto IL_016A;
					case 3:
					{
						int num3;
						int num4;
						if (num3 >= num4)
						{
							num2 = 14;
							continue;
						}
						object obj = A_1.ᜀ(num3, num5);
						spr\u2171.ᜀ(A_0, obj, false);
						num3++;
						num2 = 4;
						continue;
					}
					case 4:
						goto IL_01C3;
					case 5:
						goto IL_0125;
					case 6:
						A_2.SetLength(2000L);
						num2 = 0;
						continue;
					case 7:
						if (A_2.Length >= (long)(A_2.Capacity - 2000))
						{
							num2 = 6;
							continue;
						}
						goto IL_012A;
					case 8:
						goto IL_01C3;
					case 9:
						goto IL_0083;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0009;
						default:
						{
							if (false)
							{
							}
							if (A_1 == null)
							{
								num2 = 5;
								continue;
							}
							A_0.WriteStartElement(RecordTableEnumerator.b("䜶倸䴺刼䬾ɀ≂♄⽆ⱈ᥊⡌ⱎ㹐⅒ㅔ\u2456", num), RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㩔❖㱘㕚╜㉞ൠբ\u0a64ᕦѨ੪ᥬᱮ彰ᱲݴၶ噸ࡺർൾ\ue480\ue282\ue184\uf486\ue188\uee8a\ue88cﮎﲐﾒ몔ꖖꦘꮚꮜ낞철슢첤즦", num));
							A_1.CacheFields;
							int num4 = A_1.CacheFields.ᜀ();
							num5 = 0;
							int recordCount = A_1.RecordCount;
							num2 = 13;
							continue;
						}
						}
						break;
					case 11:
					{
						int recordCount;
						if (num5 >= recordCount)
						{
							num2 = 12;
							continue;
						}
						A_0.WriteStartElement(RecordTableEnumerator.b("䔶", num));
						int num3 = 0;
						num2 = 8;
						continue;
					}
					case 12:
						goto IL_0186;
					case 13:
						goto IL_016A;
					case 14:
						A_0.WriteEndElement();
						A_0.Flush();
						num2 = 7;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 9;
						continue;
					}
					num2 = 10;
					continue;
					IL_012A:
					num5++;
					num2 = 1;
					continue;
					IL_016A:
					num2 = 11;
					continue;
					IL_01C3:
					num2 = 3;
				}
				break;
			}
			}
		}
		IL_0083:
		throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
		IL_0125:
		throw new ArgumentNullException(RecordTableEnumerator.b("吶堸堺唼娾", num));
		IL_0186:
		A_0.WriteEndElement();
	}

	// Token: 0x0600486D RID: 18541 RVA: 0x002BC72C File Offset: 0x002BB72C
	private static void ᜀ(XmlWriter A_0, object A_1, bool A_2)
	{
		int num = 8;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				for (;;)
				{
					string text = null;
					string text2 = null;
					int num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							text = RecordTableEnumerator.b("嬽", num);
							ushort num3 = (ushort)A_1;
							text2 = spr\u2171.ᜀ(num3);
							num2 = 17;
							continue;
						}
						case 1:
							if (A_1 is bool)
							{
								num2 = 2;
								continue;
							}
							num2 = 6;
							continue;
						case 2:
							text = RecordTableEnumerator.b("尽", num);
							text2 = XmlConvert.ToString((bool)A_1);
							num2 = 19;
							continue;
						case 3:
							goto IL_023F;
						case 4:
							if (A_1 is double)
							{
								num2 = 14;
								continue;
							}
							num2 = 21;
							continue;
						case 5:
							if (text2 != null)
							{
								num2 = 18;
								continue;
							}
							goto IL_0212;
						case 6:
							if (A_1 is ushort)
							{
								num2 = 0;
								continue;
							}
							num2 = 13;
							continue;
						case 7:
							text2 = (string)A_1;
							text = RecordTableEnumerator.b("䴽", num);
							num2 = 3;
							continue;
						case 8:
							goto IL_023F;
						case 9:
							goto IL_023F;
						case 10:
							text2 = null;
							text = RecordTableEnumerator.b("匽", num);
							num2 = 23;
							continue;
						case 11:
							if (A_2)
							{
								num2 = 12;
								continue;
							}
							goto IL_0343;
						case 12:
							A_0.WriteAttributeString(RecordTableEnumerator.b("堽", num), RecordTableEnumerator.b("༽", num));
							num2 = 15;
							continue;
						case 13:
							if (A_1 == null)
							{
								num2 = 10;
								continue;
							}
							goto IL_00C5;
						case 14:
							text = RecordTableEnumerator.b("倽", num);
							text2 = XmlConvert.ToString((double)A_1);
							num2 = 8;
							continue;
						case 15:
							goto IL_01C1;
						case 16:
							if (A_1 is DateTime)
							{
								num2 = 22;
								continue;
							}
							num2 = 1;
							continue;
						case 17:
							goto IL_023F;
						case 18:
							A_0.WriteAttributeString(RecordTableEnumerator.b("䠽", num), text2);
							num2 = 20;
							continue;
						case 19:
							goto IL_023F;
						case 20:
							if (true)
							{
							}
							goto IL_0212;
						case 21:
							if (A_1 is string)
							{
								num2 = 7;
								continue;
							}
							num2 = 16;
							continue;
						case 22:
							text = RecordTableEnumerator.b("娽", num);
							text2 = ((DateTime)A_1).ToString(RecordTableEnumerator.b("䜽㤿㭁㵃歅Շ\u0749態⩍㑏๑Sṕ\u1057恙ㅛ㍝婟ᅡᝣ", num));
							num2 = 9;
							continue;
						case 23:
							goto IL_023F;
						}
						break;
						IL_0212:
						num2 = 11;
						continue;
						IL_023F:
						A_0.WriteStartElement(text);
						num2 = 5;
					}
				}
				IL_00C5:
				throw new NotImplementedException();
				IL_01C1:
				break;
			}
			break;
		}
		IL_0343:
		A_0.WriteEndElement();
	}

	// Token: 0x0600486E RID: 18542 RVA: 0x002BCA84 File Offset: 0x002BBA84
	private static void ᜀ(XmlWriter A_0, sprᾷ A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					try
					{
						num2 = 8;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								XlsPivotCacheField xlsPivotCacheField;
								if (xlsPivotCacheField.CalculatedItems != null)
								{
									num2 = 4;
									continue;
								}
								goto IL_020A;
							}
							case 1:
								num2 = 5;
								continue;
							case 2:
							{
								XlsPivotCacheField xlsPivotCacheField;
								List<spr\u23FD> list;
								list.Add(xlsPivotCacheField.CalculatedItems);
								num2 = 6;
								continue;
							}
							case 3:
							{
								IEnumerator<XlsPivotCacheField> enumerator;
								if (!enumerator.MoveNext())
								{
									num2 = 1;
									continue;
								}
								XlsPivotCacheField xlsPivotCacheField = enumerator.Current;
								num2 = 0;
								continue;
							}
							case 4:
								num2 = 7;
								continue;
							case 5:
								goto IL_0238;
							case 6:
								goto IL_020A;
							case 7:
							{
								XlsPivotCacheField xlsPivotCacheField;
								if (xlsPivotCacheField.CalculatedItems.Count > 0)
								{
									goto IL_01E2;
								}
								goto IL_020A;
							}
							}
							goto IL_018A;
							IL_01E2:
							num2 = 2;
							continue;
							IL_018A:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01E2;
							default:
								if (false)
								{
								}
								break;
							}
							IL_020A:
							num2 = 3;
						}
						IL_0238:
						goto IL_028C;
					}
					finally
					{
						num2 = 1;
						for (;;)
						{
							IEnumerator<XlsPivotCacheField> enumerator;
							switch (num2)
							{
							case 0:
								enumerator.Dispose();
								num2 = 2;
								continue;
							case 2:
								goto IL_0275;
							}
							if (enumerator == null)
							{
								break;
							}
							num2 = 0;
						}
						IL_0275:;
					}
					goto IL_0278;
					IL_028C:
					num2 = 3;
					continue;
				case 1:
					goto IL_014F;
				case 2:
				{
					if (A_1 == null)
					{
						num2 = 8;
						continue;
					}
					List<spr\u23FD> list = new List<spr\u23FD>();
					IEnumerator<XlsPivotCacheField> enumerator = A_1.GetEnumerator();
					num2 = 0;
					continue;
				}
				case 3:
				{
					List<spr\u23FD> list;
					if (list.Count > 0)
					{
						num2 = 4;
						continue;
					}
					return;
				}
				case 4:
				{
					if (true)
					{
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("╅⥇♉⽋㭍㱏㍑⁓㍕㱗ፙ⡛㭝ൟᅡ", num));
					List<spr\u23FD> list;
					List<spr\u23FD>.Enumerator enumerator2 = list.GetEnumerator();
					num2 = 7;
					continue;
				}
				case 6:
					goto IL_0059;
				case 7:
					try
					{
						num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_012D;
							case 3:
								num2 = 0;
								continue;
							case 4:
							{
								List<spr\u23FD>.Enumerator enumerator2;
								if (!enumerator2.MoveNext())
								{
									num2 = 3;
									continue;
								}
								spr\u23FD spr_u23FD = enumerator2.Current;
								spr\u2171.ᜀ(A_0, spr_u23FD);
								num2 = 1;
								continue;
							}
							}
							IL_0107:
							num2 = 4;
							continue;
							goto IL_0107;
						}
						IL_012D:;
					}
					finally
					{
						List<spr\u23FD>.Enumerator enumerator2;
						((IDisposable)enumerator2).Dispose();
					}
					A_0.WriteEndElement();
					num2 = 1;
					continue;
				case 8:
					goto IL_00A2;
				}
				if (A_0 == null)
				{
					num2 = 6;
				}
				else
				{
					num2 = 2;
				}
			}
			IL_0059:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
			IL_00A2:
			goto IL_0278;
			IL_014F:
			return;
			IL_0278:
			throw new ArgumentNullException(RecordTableEnumerator.b("⁅ⅇ⽉⁋⩍⍏", num));
		}
		}
	}

	// Token: 0x0600486F RID: 18543 RVA: 0x002BCD80 File Offset: 0x002BBD80
	private static void ᜀ(XmlWriter A_0, spr\u23FD A_1)
	{
		int num = 16;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				if (A_1.Count == 0)
				{
					num2 = 5;
					continue;
				}
				List<sprỺ>.Enumerator enumerator = A_1.GetEnumerator();
				if (true)
				{
				}
				num2 = 2;
				continue;
			}
			case 1:
				goto IL_0072;
			case 2:
				try
				{
					num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 3;
							continue;
						case 2:
						{
							List<sprỺ>.Enumerator enumerator;
							if (!enumerator.MoveNext())
							{
								num2 = 0;
								continue;
							}
							sprỺ sprỺ = enumerator.Current;
							spr\u2171.ᜀ(A_0, sprỺ);
							num2 = 1;
							continue;
						}
						case 3:
							goto IL_00ED;
						}
						IL_00CA:
						num2 = 2;
						continue;
						goto IL_00CA;
					}
					IL_00ED:
					goto IL_0141;
				}
				finally
				{
					List<sprỺ>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				goto IL_00FD;
				IL_0141:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00FD;
				default:
					goto IL_0157;
				}
				break;
			case 3:
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_00FD;
			case 5:
				return;
			case 6:
				goto IL_0040;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 3;
			continue;
			IL_00FD:
			num2 = 0;
		}
		IL_0040:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
		IL_0072:
		throw new ArgumentNullException(RecordTableEnumerator.b("╅⥇⥉\u244b⭍", num));
		IL_0157:
		if (false)
		{
		}
	}

	// Token: 0x06004870 RID: 18544 RVA: 0x002BCEFC File Offset: 0x002BBEFC
	private static void ᜀ(XmlWriter A_0, sprỺ A_1)
	{
		int num = 13;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		A_0.WriteStartElement(RecordTableEnumerator.b("⁂⑄⭆⩈㹊⅌⹎═㙒ㅔṖⵘ㹚ぜ", num));
		spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("╂ⱄ≆╈⽊", num), A_1.ᜁ(), -1);
		spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("╂⩄㕆⑈㹊⅌⹎", num), A_1.ᜂ(), null);
		spr\u2171.ᜀ(A_0, A_1.ᜀ());
		A_0.WriteEndElement();
	}

	// Token: 0x06004871 RID: 18545 RVA: 0x002BCF9C File Offset: 0x002BBF9C
	private static void ᜀ(XmlWriter A_0, spr\u25B2 A_1)
	{
		int num = 6;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		A_0.WriteStartElement(RecordTableEnumerator.b("䰻圽㘿ⵁぃ\u0745㩇⽉ⵋ", num));
		spr\u2171.ᜀ(A_0, RecordTableEnumerator.b("崻䘽⤿ㅁ", num), A_1.ᜈ(), AxisTypes.None);
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("弻弽⌿⩁⅃ཅ♇⹉⥋㙍", num), A_1.ᜍ(), false);
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("堻弽㐿⍁\u0b43⡅⑇㍉", num), A_1.ᜂ(), false);
		spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("娻圽┿⹁⁃", num), A_1.ᜀ(), -1);
		spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("娻圽┿⹁⁃ᙅ❇㥉╋㩍㥏㵑㩓", num), A_1.ᜆ(), -1);
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("弻儽ⰿՁ㙃❅♇⹉ᡋ⅍\u244f㍑㡓╕", num), A_1.ᜊ(), false);
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("嬻䰽ℿⱁ⁃ᑅ❇㵉", num), A_1.ᜇ(), false);
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("倻弽∿❁⡃\u0945♇♉㕋", num), A_1.ᜉ(), false);
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("医䬽㐿⹁ⵃ⡅ⵇ", num), A_1.ᜃ(), true);
		spr\u2171.ᜀ(A_0, RecordTableEnumerator.b("崻䰽┿⍁၃㽅㡇⽉", num), A_1.ᜌ(), PivotAreaType.None);
		spr\u2171.ᜀ(A_0, A_1.ᜁ());
		A_0.WriteEndElement();
	}

	// Token: 0x06004872 RID: 18546 RVA: 0x002BD128 File Offset: 0x002BC128
	private static void ᜀ(XmlWriter A_0, sprἔ A_1)
	{
		int num = 6;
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
			A_0.WriteStartElement(RecordTableEnumerator.b("主嬽☿❁㙃⍅♇⥉⥋㵍", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("弻儽㔿ⱁぃ", num), A_1.Count.ToString());
			List<sprᲹ>.Enumerator enumerator = A_1.GetEnumerator();
			try
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 2:
						num2 = 3;
						continue;
					case 3:
						goto IL_00D0;
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 2;
							continue;
						}
						sprᲹ sprᲹ = enumerator.Current;
						spr\u2171.ᜀ(A_0, sprᲹ);
						num2 = 0;
						continue;
					}
					}
					IL_00AD:
					num2 = 4;
					continue;
					goto IL_00AD;
				}
				IL_00D0:;
			}
			finally
			{
				if (true)
				{
				}
				((IDisposable)enumerator).Dispose();
			}
			break;
		}
		}
		A_0.WriteEndElement();
	}

	// Token: 0x06004873 RID: 18547 RVA: 0x002BD234 File Offset: 0x002BC234
	private static void ᜀ(XmlWriter A_0, sprᲹ A_1)
	{
		int num = 17;
		for (;;)
		{
			A_0.WriteStartElement(RecordTableEnumerator.b("㕆ⱈⵊ⡌㵎㑐㵒㙔㉖", num));
			spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("ⅆ⁈⹊⅌⭎", num), A_1.ᜂ(), -1);
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					try
					{
						num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								num2 = 4;
								continue;
							case 1:
							{
								List<int>.Enumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num2 = 0;
									continue;
								}
								int num3 = enumerator.Current;
								A_0.WriteStartElement(RecordTableEnumerator.b("㽆", num));
								A_0.WriteAttributeString(RecordTableEnumerator.b("ㅆ", num), num3.ToString());
								A_0.WriteEndElement();
								num2 = 3;
								continue;
							}
							case 4:
								goto IL_0103;
							}
							IL_00DD:
							num2 = 1;
							continue;
							goto IL_00DD;
						}
						IL_0103:
						goto IL_01C5;
					}
					finally
					{
						List<int>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					goto IL_0116;
				case 1:
					IL_0058:
					if (A_1.ᜄ() != SubtotalTypes.None)
					{
						num2 = 2;
						continue;
					}
					goto IL_0116;
				case 2:
					spr\u2514.ᜂ(A_0, A_1.ᜄ());
					num2 = 3;
					continue;
				case 3:
					goto IL_0116;
				}
				break;
				IL_0116:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0058;
				default:
				{
					if (false)
					{
					}
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("╆えᭊ≌㱎㡐❒㱔㡖㝘", num), A_1.ᜀ(), false);
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("㕆ⱈ❊ⱌ㭎㡐╒ご", num), A_1.ᜆ(), false);
					spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("㑆ⱈ❊⡌ⱎ═㙒ㅔ", num), A_1.ᜅ(), false);
					List<int>.Enumerator enumerator = A_1.ᜃ().GetEnumerator();
					num2 = 0;
					break;
				}
				}
			}
		}
		IL_01C5:
		if (true)
		{
		}
		A_0.WriteEndElement();
	}

	// Token: 0x06004874 RID: 18548 RVA: 0x002BD424 File Offset: 0x002BC424
	private static void ᜀ(XmlWriter A_0, XlsPivotCacheField A_1, int A_2)
	{
		int num = 12;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		A_0.WriteStartElement(RecordTableEnumerator.b("⑁ⵃ⍅⑇⹉\u0b4b㱍㽏❑\u2453", num));
		spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("㉁╃㑅", num), A_2, -1);
		A_0.WriteEndElement();
	}

	// Token: 0x06004875 RID: 18549 RVA: 0x002BD498 File Offset: 0x002BC498
	private static void ᜀ(XmlWriter A_0, XlsPivotCacheField A_1)
	{
		int num = 16;
		for (;;)
		{
			spr\u1920 spr_u = A_1.FieldGroup;
			A_0.WriteStartElement(RecordTableEnumerator.b("⁅ⅇ⽉⁋⩍ᝏ⁑㭓⍕⡗", num));
			spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("㙅⥇㡉", num), spr_u.ᜑ(), -1);
			spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("⑅⥇㥉⥋", num), spr_u.ᜈ(), -1);
			int num2 = 1;
			for (;;)
			{
				IL_000B:
				switch (num2)
				{
				case 0:
					goto IL_00F8;
				case 1:
					while (!spr_u.ᜊ())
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
							spr\u2171.ᜁ(A_0, spr_u);
							spr\u2171.ᜀ(A_0, spr_u.ᜎ());
							num2 = 3;
							goto IL_000B;
						}
					}
					num2 = 2;
					continue;
				case 2:
					spr\u2171.ᜀ(A_0, spr_u);
					spr\u2171.ᜀ(A_0, spr_u.ᜉ());
					num2 = 0;
					continue;
				case 3:
					goto IL_00D8;
				}
				break;
			}
		}
		IL_00D8:
		IL_00F8:
		A_0.WriteEndElement();
	}

	// Token: 0x06004876 RID: 18550 RVA: 0x002BD5A8 File Offset: 0x002BC5A8
	private static void ᜀ(XmlWriter A_0, List<string> A_1)
	{
		int num = 1;
		int num2 = 0;
		for (;;)
		{
			List<string>.Enumerator enumerator;
			switch (num2)
			{
			case 1:
				try
				{
					num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 3;
								continue;
							}
							string text = enumerator.Current;
							A_0.WriteStartElement(RecordTableEnumerator.b("䐶", num));
							A_0.WriteAttributeString(RecordTableEnumerator.b("䄶", num), text);
							A_0.WriteEndElement();
							num2 = 2;
							continue;
						}
						case 3:
							num2 = 4;
							continue;
						case 4:
							goto IL_00D1;
						}
						IL_00AE:
						num2 = 0;
						continue;
						goto IL_00AE;
					}
					IL_00D1:
					goto IL_010D;
				}
				finally
				{
					((IDisposable)enumerator).Dispose();
				}
				goto IL_00E1;
			case 2:
				return;
			}
			if (A_1.Count == 0)
			{
				num2 = 2;
				continue;
			}
			IL_00E1:
			A_0.WriteStartElement(RecordTableEnumerator.b("倶䬸吺䠼伾ࡀ㝂⁄⩆㩈", num));
			enumerator = A_1.GetEnumerator();
			num2 = 1;
		}
		return;
		IL_010D:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			A_0.WriteEndElement();
			return;
		}
	}

	// Token: 0x06004877 RID: 18551 RVA: 0x002BD6FC File Offset: 0x002BC6FC
	private static void ᜁ(XmlWriter A_0, spr\u1920 A_1)
	{
		int num = 7;
		switch (0)
		{
		default:
			if (true)
			{
			}
			for (;;)
			{
				A_0.WriteStartElement(RecordTableEnumerator.b("似帾⽀⑂⁄ᝆ㭈", num));
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0173;
					case 1:
						if (A_1.ᜍ())
						{
							num2 = 5;
							continue;
						}
						A_0.WriteAttributeString(RecordTableEnumerator.b("尼䨾㕀ⱂD⥆ⵈ", num), A_1.ᜆ().ToString());
						A_0.WriteAttributeString(RecordTableEnumerator.b("尼䨾㕀ⱂᙄ㍆⡈㥊㥌", num), A_1.ᜐ().ToString());
						num2 = 2;
						continue;
					case 2:
						goto IL_01C7;
					case 3:
						goto IL_00ED;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0112;
						default:
							if (false)
							{
							}
							if (A_1.ᜏ())
							{
								num2 = 6;
								continue;
							}
							num2 = 1;
							continue;
						}
						break;
					case 5:
						goto IL_0112;
					case 6:
						A_0.WriteAttributeString(RecordTableEnumerator.b("堼儾╀\u0742⑄㍆ⱈ", num), A_1.ᜀ().ToString());
						A_0.WriteAttributeString(RecordTableEnumerator.b("丼䬾\u2040ㅂㅄ\u0346⡈㽊⡌", num), A_1.ᜇ().ToString());
						num2 = 0;
						continue;
					}
					break;
					IL_0112:
					A_0.WriteAttributeString(RecordTableEnumerator.b("堼儾╀\u0d42い⩆", num), A_1.ᜁ().ToString());
					A_0.WriteAttributeString(RecordTableEnumerator.b("丼䬾\u2040ㅂㅄ\u0946㱈♊", num), A_1.ᜄ().ToString());
					num2 = 3;
				}
			}
			IL_00ED:
			IL_0173:
			IL_01C7:
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("娼䴾⹀㙂㕄Նえ", num), A_1.ᜅ(), PivotFieldGroupType.None);
			spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("娼䴾⹀㙂㕄ๆ❈㽊⡌㵎❐㉒㥔", num), A_1.ᜌ(), -1.0);
			A_0.WriteEndElement();
			return;
		}
	}

	// Token: 0x06004878 RID: 18552 RVA: 0x002BD920 File Offset: 0x002BC920
	private static void ᜀ(XmlWriter A_0, spr\u1920 A_1)
	{
		int num = 0;
		int num2 = 0;
		switch (num2)
		{
		default:
			for (;;)
			{
				byte[] array2;
				int num3;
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
					A_0.WriteStartElement(RecordTableEnumerator.b("刵儷䤹弻䰽┿㙁⅃ᙅ㩇", num));
					byte[] array = A_1.ᜂ();
					array2 = array;
					num3 = 0;
					num2 = 2;
					break;
				}
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (num3 >= array2.Length)
						{
							num2 = 1;
							continue;
						}
						if (true)
						{
						}
						byte b = array2[num3];
						A_0.WriteStartElement(RecordTableEnumerator.b("丵", num));
						A_0.WriteAttributeString(RecordTableEnumerator.b("䀵", num), b.ToString());
						A_0.WriteEndElement();
						num3++;
						num2 = 3;
						continue;
					}
					case 1:
						goto IL_0098;
					case 2:
						goto IL_0080;
					case 3:
						goto IL_0080;
					}
					break;
					IL_0080:
					num2 = 0;
				}
			}
			IL_0098:
			A_0.WriteEndElement();
			return;
		}
	}

	// Token: 0x06004879 RID: 18553 RVA: 0x002BDA20 File Offset: 0x002BCA20
	private static void ᜄ(XmlWriter A_0, XlsPivotCache A_1)
	{
		int num = 10;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				if (A_1.PreservedElements.ContainsKey(RecordTableEnumerator.b("⌿⍁❃⹅ⵇɉ╋⭍≏㍑♓㕕し㍙㥛ⵝ", num)))
				{
					num2 = 6;
					continue;
				}
				goto IL_010D;
			case 2:
				goto IL_010B;
			case 3:
				goto IL_00ED;
			case 4:
				goto IL_0043;
			case 5:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 1;
				continue;
			case 6:
			{
				Stream stream = A_1.PreservedElements[RecordTableEnumerator.b("⌿⍁❃⹅ⵇɉ╋⭍≏㍑♓㕕し㍙㥛ⵝ", num)];
				stream.Position = 0L;
				ShapeParser.WriteNodeFromStream(A_0, stream);
				num2 = 3;
				continue;
			}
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
		IL_0043:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_010D:
			if (true)
			{
			}
			return;
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㜿ぁⵃ㉅ⵇ㡉", num));
		}
		IL_00ED:
		goto IL_010D;
		IL_010B:
		throw new ArgumentNullException(RecordTableEnumerator.b("⌿⍁❃⹅ⵇ", num));
	}

	// Token: 0x0600487A RID: 18554 RVA: 0x002BDB4C File Offset: 0x002BCB4C
	private static void ᜃ(XmlWriter A_0, XlsPivotCache A_1)
	{
		int num = 13;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0113;
			case 1:
				goto IL_00ED;
			case 2:
				if (A_1.PreservedElements.ContainsKey(RecordTableEnumerator.b("⡂㕄⹆㩈", num)))
				{
					num2 = 6;
					continue;
				}
				return;
			case 4:
				goto IL_0043;
			case 5:
				if (true)
				{
				}
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 2;
				continue;
			case 6:
			{
				Stream stream = A_1.PreservedElements[RecordTableEnumerator.b("⡂㕄⹆㩈", num)];
				stream.Position = 0L;
				ShapeParser.WriteNodeFromStream(A_0, stream);
				num2 = 1;
				continue;
			}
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
		IL_0043:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㑂㝄⹆㵈⹊㽌", num));
		}
		IL_00ED:
		return;
		IL_0113:
		throw new ArgumentNullException(RecordTableEnumerator.b("⁂⑄⑆ⅈ⹊", num));
	}

	// Token: 0x0600487B RID: 18555 RVA: 0x002BDC7C File Offset: 0x002BCC7C
	private static void ᜂ(XmlWriter A_0, XlsPivotCache A_1)
	{
		int num = 18;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
			{
				Stream stream = A_1.PreservedElements[RecordTableEnumerator.b("ⱇ⍉⅋⭍㹏⅑㵓㥕㙗⥙", num)];
				stream.Position = 0L;
				ShapeParser.WriteNodeFromStream(A_0, stream);
				num2 = 4;
				continue;
			}
			case 2:
				goto IL_0116;
			case 3:
				if (A_1.PreservedElements.ContainsKey(RecordTableEnumerator.b("ⱇ⍉⅋⭍㹏⅑㵓㥕㙗⥙", num)))
				{
					num2 = 1;
					continue;
				}
				return;
			case 4:
				goto IL_00F8;
			case 5:
				goto IL_0043;
			case 6:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 3;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 5;
			}
			else
			{
				num2 = 6;
			}
		}
		IL_0043:
		if (true)
		{
		}
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㽇㡉╋㩍㕏⁑", num));
		}
		IL_00F8:
		return;
		IL_0116:
		throw new ArgumentNullException(RecordTableEnumerator.b("⭇⭉⽋♍㕏", num));
	}

	// Token: 0x0600487C RID: 18556 RVA: 0x002BDDB0 File Offset: 0x002BCDB0
	private static void ᜁ(XmlWriter A_0, XlsPivotCache A_1)
	{
		int num = 4;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				Stream stream = A_1.PreservedElements[RecordTableEnumerator.b("圹夻弽㌿㝁㙃⍅ཇ㡉⍋㭍⁏⅑", num)];
				stream.Position = 0L;
				ShapeParser.WriteNodeFromStream(A_0, stream);
				if (true)
				{
				}
				num2 = 6;
				continue;
			}
			case 1:
				goto IL_0043;
			case 3:
				if (A_1.PreservedElements.ContainsKey(RecordTableEnumerator.b("圹夻弽㌿㝁㙃⍅ཇ㡉⍋㭍⁏⅑", num)))
				{
					num2 = 0;
					continue;
				}
				return;
			case 4:
				if (A_1 == null)
				{
					num2 = 5;
					continue;
				}
				num2 = 3;
				continue;
			case 5:
				goto IL_0113;
			case 6:
				goto IL_00F5;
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
		IL_0043:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䴹主圽㐿❁㙃", num));
		}
		IL_00F5:
		return;
		IL_0113:
		throw new ArgumentNullException(RecordTableEnumerator.b("夹崻崽⠿❁", num));
	}

	// Token: 0x0600487D RID: 18557 RVA: 0x002BDEE0 File Offset: 0x002BCEE0
	private static void ᜀ(XmlWriter A_0, XlsPivotCache A_1)
	{
		int num = 5;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0113;
			case 1:
				goto IL_0043;
			case 3:
				goto IL_00ED;
			case 4:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 6;
				continue;
			case 5:
			{
				Stream stream = A_1.PreservedElements[RecordTableEnumerator.b("嘺尼伾㉀", num)];
				stream.Position = 0L;
				ShapeParser.WriteNodeFromStream(A_0, stream);
				num2 = 3;
				continue;
			}
			case 6:
				if (A_1.PreservedElements.ContainsKey(RecordTableEnumerator.b("嘺尼伾㉀", num)))
				{
					num2 = 5;
					continue;
				}
				return;
			}
			if (A_0 == null)
			{
				num2 = 1;
			}
			else
			{
				if (true)
				{
				}
				num2 = 4;
			}
		}
		IL_0043:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䰺似嘾㕀♂㝄", num));
		}
		IL_00ED:
		return;
		IL_0113:
		throw new ArgumentNullException(RecordTableEnumerator.b("堺尼尾⥀♂", num));
	}

	// Token: 0x0600487E RID: 18558 RVA: 0x002BE010 File Offset: 0x002BD010
	private static List<int> ᜀ(XlsPivotCacheField A_0)
	{
		for (;;)
		{
			switch (0)
			{
			default:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				goto Block_0;
			}
		}
		Block_0:
		if (false)
		{
		}
		spr\u23FD spr_u23FD = A_0.CalculatedItems;
		List<int> list = new List<int>();
		using (List<sprỺ>.Enumerator enumerator = spr_u23FD.GetEnumerator())
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_00D5;
				case 2:
				{
					if (!enumerator.MoveNext())
					{
						num = 4;
						continue;
					}
					sprỺ sprỺ = enumerator.Current;
					list.Add(sprỺ.ᜀ().ᜁ()[0].ᜃ()[0]);
					num = 0;
					continue;
				}
				case 4:
					num = 1;
					continue;
				}
				IL_00AF:
				num = 2;
				continue;
				goto IL_00AF;
			}
			IL_00D5:;
		}
		return list;
	}

	// Token: 0x0600487F RID: 18559 RVA: 0x002BE114 File Offset: 0x002BD114
	internal static void ᜀ(XmlWriter A_0, string A_1, Enum A_2, Enum A_3)
	{
		if (true)
		{
		}
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					A_0.WriteAttributeString(A_1, spr\u1B7A.ᜄ(A_2.ToString()));
					num = 0;
					continue;
				}
				break;
			}
			if (A_2.CompareTo(A_3) == 0)
			{
				break;
			}
			num = 1;
		}
	}

	// Token: 0x06004880 RID: 18560 RVA: 0x002BE19C File Offset: 0x002BD19C
	private static string ᜀ(ushort A_0)
	{
		int num = 5;
		string text = RecordTableEnumerator.b("ᠺ猼\u103e@", num);
		if (A_0 == 1)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_003E;
				}
			}
			IL_003E:
			if (true)
			{
			}
			if (false)
			{
			}
			return text;
		}
		throw new NotImplementedException(RecordTableEnumerator.b("欺吼䤾⹀㝂敄Ɇ㭈㥊≌㵎煐R⅔╖じ㕚㩜", num));
	}

	// Token: 0x040020E4 RID: 8420
	private const int ᜀ = 3;
}
