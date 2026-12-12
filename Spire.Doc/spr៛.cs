using System;
using System.Collections;
using System.Collections.Generic;
using Spire.CompoundFile.Doc;
using Spire.Doc.Fields.Shape;

// Token: 0x020001E7 RID: 487
internal class spr\u17DB
{
	// Token: 0x06001531 RID: 5425 RVA: 0x001597BC File Offset: 0x001587BC
	private spr\u17DB()
	{
	}

	// Token: 0x06001532 RID: 5426 RVA: 0x001597D0 File Offset: 0x001587D0
	internal static MailMergeMainDocumentType ᜄ(string A_0)
	{
		int num = 2;
		int num2 = 9;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				goto IL_005B;
			case 1:
				spr᧓.ᜥ = new Dictionary<string, int>(8)
				{
					{
						ClipboardData.b("୧୩ᡫ\u0f6dᱯᵱ፳", num),
						0
					},
					{
						ClipboardData.b("൧ݩ൫ݭᱯ", num),
						1
					},
					{
						ClipboardData.b("൧ѩ\u1a6b୭ᱯᵱѳ፵୷", num),
						2
					},
					{
						ClipboardData.b("\u0e67୩ᑫ", num),
						3
					},
					{
						ClipboardData.b("\u0e67թṫ\u036d㱯\u1771sɵᵷࡹ\u0f7b", num),
						4
					},
					{
						ClipboardData.b("\u0e67թṫ\u036d嵯ṱᅳɵ౷ό\u0e7bൽ", num),
						5
					},
					{
						ClipboardData.b("է୩իɭ\u196fᱱ፳㩵\u1977\u1879\u197bች\uf37f", num),
						6
					},
					{
						ClipboardData.b("է୩իɭ\u196fᱱ፳孵ᑷ᭹ṻ᭽\uec7f\uf181", num),
						7
					}
				};
				num2 = 0;
				continue;
			case 2:
				num2 = 4;
				continue;
			case 3:
				goto IL_0063;
			case 4:
				return MailMergeMainDocumentType.FormLetters;
			case 5:
				num2 = 6;
				continue;
			case 6:
				if (spr᧓.ᜥ == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_005B;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0063;
				default:
					if (false)
					{
					}
					num2 = 8;
					continue;
				}
				break;
			case 8:
				switch (num3)
				{
				case 0:
					return MailMergeMainDocumentType.Catalog;
				case 1:
					return MailMergeMainDocumentType.Email;
				case 2:
					return MailMergeMainDocumentType.Envelopes;
				case 3:
					return MailMergeMainDocumentType.Fax;
				case 4:
					return MailMergeMainDocumentType.FormLetters;
				case 5:
					return MailMergeMainDocumentType.FormLetters;
				case 6:
					return MailMergeMainDocumentType.MailingLabels;
				case 7:
					return MailMergeMainDocumentType.MailingLabels;
				default:
					num2 = 2;
					continue;
				}
				break;
			}
			if (A_0 != null)
			{
				num2 = 5;
				continue;
			}
			return MailMergeMainDocumentType.FormLetters;
			IL_005B:
			num2 = 3;
			continue;
			IL_0063:
			if (true)
			{
			}
			if (!spr᧓.ᜥ.TryGetValue(A_0, out num3))
			{
				return MailMergeMainDocumentType.FormLetters;
			}
			num2 = 7;
		}
		return MailMergeMainDocumentType.FormLetters;
	}

	// Token: 0x06001533 RID: 5427 RVA: 0x001599D4 File Offset: 0x001589D4
	internal static string ᜀ(MailMergeMainDocumentType A_0, bool A_1)
	{
		int num = 16;
		for (;;)
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_01CA;
				case 1:
					if (A_0 <= MailMergeMainDocumentType.Catalog)
					{
						num2 = 12;
						continue;
					}
					num2 = 13;
					continue;
				case 2:
					num2 = 0;
					continue;
				case 3:
					goto IL_015C;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01CA;
					default:
						goto IL_00EE;
					}
					break;
				case 5:
					if (A_0 != MailMergeMainDocumentType.Catalog)
					{
						num2 = 11;
						continue;
					}
					goto IL_01DC;
				case 6:
					num2 = 5;
					continue;
				case 7:
					goto IL_012E;
				case 8:
					if (!A_1)
					{
						num2 = 7;
						continue;
					}
					goto IL_0170;
				case 9:
					if (true)
					{
					}
					if (!A_1)
					{
						num2 = 4;
						continue;
					}
					goto IL_0133;
				case 10:
					switch (A_0)
					{
					case MailMergeMainDocumentType.FormLetters:
						num2 = 8;
						continue;
					case MailMergeMainDocumentType.MailingLabels:
						num2 = 9;
						continue;
					case (MailMergeMainDocumentType)3:
						goto IL_01FA;
					case MailMergeMainDocumentType.Envelopes:
						goto IL_007B;
					default:
						num2 = 6;
						continue;
					}
					break;
				case 11:
					num2 = 3;
					continue;
				case 12:
					num2 = 10;
					continue;
				case 13:
					if (A_0 != MailMergeMainDocumentType.Email)
					{
						num2 = 2;
						continue;
					}
					goto IL_0142;
				case 14:
					num2 = 15;
					continue;
				case 15:
					goto IL_018A;
				}
				break;
				IL_01CA:
				if (A_0 == MailMergeMainDocumentType.Fax)
				{
					goto IL_01EB;
				}
				num2 = 14;
			}
		}
		IL_007B:
		return ClipboardData.b("፵ᙷ౹\u197bች\uef7f\uf281\ue183\uf585", num);
		IL_00EE:
		if (false)
		{
		}
		return ClipboardData.b("᭵\u1977፹ၻ\u177d\uee7f\ue581\ua983\uea85\ue987\ue889\ue98b\ue28d\ue38f", num);
		IL_012E:
		return ClipboardData.b("ၵ\u1777ࡹᅻ卽\uec7f\ue781\uf083\uf285\ued87\uf889ﾋ", num);
		IL_0133:
		return ClipboardData.b("᭵\u1977፹ၻ\u177d\uee7f\ue581좃\ue785\uea87\uef89\ue08bﶍ", num);
		IL_0142:
		return ClipboardData.b("፵ᕷ᭹ᕻች", num);
		IL_015C:
		goto IL_01FA;
		IL_0170:
		return ClipboardData.b("ၵ\u1777ࡹᅻ㉽\ue57f\uf681\uf083\ue385慎黎", num);
		IL_018A:
		goto IL_01FA;
		IL_01DC:
		return ClipboardData.b("ᕵ\u1977\u0e79ᵻች\uef7f\ue581", num);
		IL_01EB:
		return ClipboardData.b("ၵ\u1977ɹ", num);
		IL_01FA:
		throw new InvalidOperationException(ClipboardData.b("⍵ᙷᅹቻᅽ\uf77f\uec81ꒃ\ueb85\ue987\ue389\ue08b꺍ﶏ\uf791\ue693\uf195ﶗ몙\uf19bﾝ즟첡蒣슥잧즩\ud9ab쎭햯\udcb1삳隵첷쎹첻\udbbd\ueebf", num));
	}

	// Token: 0x06001534 RID: 5428 RVA: 0x00159BF0 File Offset: 0x00158BF0
	internal static MailMergeDestination ᜃ(string A_0)
	{
		int num = 15;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!(A_0 == ClipboardData.b("\u1074\u1a76ᡸቺᅼ", num)))
				{
					num2 = 3;
					continue;
				}
				return MailMergeDestination.Email;
			case 1:
				goto IL_0076;
			case 3:
				num2 = 8;
				continue;
			case 4:
				goto IL_0069;
			case 5:
				num2 = 7;
				continue;
			case 6:
				num2 = 12;
				continue;
			case 7:
				if (!(A_0 == ClipboardData.b("մնၸᕺॼ\u1a7e\uf380", num)))
				{
					num2 = 10;
					continue;
				}
				return MailMergeDestination.Printer;
			case 8:
				if (!(A_0 == ClipboardData.b("፴ᙶŸ", num)))
				{
					num2 = 9;
					continue;
				}
				return MailMergeDestination.Fax;
			case 9:
				num2 = 4;
				continue;
			case 10:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0076;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			case 11:
				num2 = 1;
				continue;
			case 12:
				if (!(A_0 == ClipboardData.b("᭴ቶ\u0e78㽺ቼ᱾\uf480\uee82\ue084\ue986ﶈ", num)))
				{
					num2 = 11;
					continue;
				}
				return MailMergeDestination.NewDocument;
			}
			if (A_0 != null)
			{
				num2 = 6;
				continue;
			}
			return MailMergeDestination.NewDocument;
			IL_0076:
			if (A_0 == ClipboardData.b("᭴ቶ\u0e78噺\u197cၾ\ue280\uf682\ue884\ue286\ue788ﾊ", num))
			{
				break;
			}
			num2 = 5;
		}
		return MailMergeDestination.NewDocument;
		IL_0069:
		return MailMergeDestination.NewDocument;
	}

	// Token: 0x06001535 RID: 5429 RVA: 0x00159D90 File Offset: 0x00158D90
	internal static string ᜀ(MailMergeDestination A_0, bool A_1)
	{
		int num = 17;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_010B;
			case 1:
				if (!A_1)
				{
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				goto IL_00CC;
			case 2:
				switch (A_0)
				{
				case MailMergeDestination.NewDocument:
					num2 = 1;
					continue;
				case MailMergeDestination.Printer:
					goto IL_004C;
				case MailMergeDestination.Email:
					goto IL_00B7;
				case (MailMergeDestination)3:
					goto IL_011D;
				case MailMergeDestination.Fax:
					goto IL_00DB;
				default:
					num2 = 3;
					continue;
				}
				break;
			case 3:
				num2 = 4;
				continue;
			case 4:
				goto IL_011B;
			case 6:
				goto IL_004A;
			}
			if (A_0 == MailMergeDestination.NewDocument)
			{
				num2 = 6;
			}
			else
			{
				num2 = 2;
			}
		}
		IL_004A:
		return "";
		IL_004C:
		return ClipboardData.b("ݶ\u0b78ቺ፼\u0b7e\ue480\uf182", num);
		IL_00B7:
		return ClipboardData.b("ቶᑸ\u1a7aᑼ\u137e", num);
		IL_00CC:
		return ClipboardData.b("\u1976ᱸ౺㥼ၾ\ue280\uf682\ue884\ue286\ue788ﾊ", num);
		IL_00DB:
		return ClipboardData.b("ᅶᡸͺ", num);
		IL_010B:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_00CC;
		default:
			if (false)
			{
			}
			return ClipboardData.b("\u1976ᱸ౺偼᭾\uee80\ue082\uf084\uea86\uec88\ue58a歷", num);
		}
		IL_011B:
		IL_011D:
		return "";
	}

	// Token: 0x06001536 RID: 5430 RVA: 0x00159EC0 File Offset: 0x00158EC0
	internal static MailMergeDataType ᜂ(string A_0)
	{
		int num = 18;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 5;
				continue;
			case 1:
			{
				int num3;
				if (spr᧓.ᜦ.TryGetValue(A_0, out num3))
				{
					num2 = 7;
					continue;
				}
				return MailMergeDataType.None;
			}
			case 2:
				spr᧓.ᜦ = new Dictionary<string, int>(12)
				{
					{
						ClipboardData.b("ᱷ᭹ࡻώ\ue27f\ue381\uf783\ue385", num),
						0
					},
					{
						ClipboardData.b("㥷\u1979ύ᭽\uf37f\uf181", num),
						1
					},
					{
						ClipboardData.b("ᙷ᭹ࡻ\u177d\uf67f\ue781", num),
						2
					},
					{
						ClipboardData.b("㝷㹹⽻ㅽ", num),
						3
					},
					{
						ClipboardData.b("\u1777ṹṻᵽ", num),
						4
					},
					{
						ClipboardData.b("㝷㹹㹻㵽", num),
						5
					},
					{
						ClipboardData.b("ॷ\u0f79\u197b౽勵", num),
						6
					},
					{
						ClipboardData.b("⥷\u2e79", num),
						7
					},
					{
						ClipboardData.b("୷\u0a79\u0e7b᭽\ue17f\ue681\uf783\uee85\ued87\uef89\uf88b", num),
						8
					},
					{
						ClipboardData.b("㵷ɹύ᭽\uec7f", num),
						9
					},
					{
						ClipboardData.b("౷όѻ\u0a7d왿\ueb81\ue883\ue385", num),
						10
					},
					{
						ClipboardData.b("ṷ፹ၻ᭽", num),
						11
					}
				};
				num2 = 8;
				continue;
			case 3:
			{
				int num3;
				switch (num3)
				{
				case 0:
					goto IL_0201;
				case 1:
					return MailMergeDataType.Database;
				case 2:
					return MailMergeDataType.Native;
				case 3:
					return MailMergeDataType.Native;
				case 4:
					return MailMergeDataType.Odbc;
				case 5:
					return MailMergeDataType.Odbc;
				case 6:
					return MailMergeDataType.Query;
				case 7:
					return MailMergeDataType.Query;
				case 8:
					return MailMergeDataType.Spreadsheet;
				case 9:
					goto IL_00A8;
				case 10:
					return MailMergeDataType.TextFile;
				case 11:
					return MailMergeDataType.TextFile;
				default:
					num2 = 0;
					continue;
				}
				break;
			}
			case 5:
				goto IL_01FB;
			case 6:
				num2 = 9;
				continue;
			case 7:
				num2 = 3;
				continue;
			case 8:
				goto IL_0232;
			case 9:
				if (spr᧓.ᜦ == null)
				{
					num2 = 2;
					continue;
				}
				goto IL_0232;
			}
			if (A_0 != null)
			{
				num2 = 6;
				continue;
			}
			return MailMergeDataType.None;
			IL_0232:
			num2 = 1;
		}
		return MailMergeDataType.Query;
		IL_00A8:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return MailMergeDataType.Query;
		default:
			if (false)
			{
			}
			return MailMergeDataType.Spreadsheet;
		}
		return MailMergeDataType.TextFile;
		IL_01FB:
		return MailMergeDataType.None;
		IL_0201:
		if (true)
		{
		}
		return MailMergeDataType.Database;
	}

	// Token: 0x06001537 RID: 5431 RVA: 0x0015A134 File Offset: 0x00159134
	internal static string ᜀ(MailMergeDataType A_0, bool A_1)
	{
		int num = 4;
		for (;;)
		{
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_01C8;
				case 1:
					goto IL_0152;
				case 2:
					if (!A_1)
					{
						num2 = 1;
						continue;
					}
					goto IL_017E;
				case 3:
					switch (A_0)
					{
					case MailMergeDataType.TextFile:
						num2 = 11;
						continue;
					case MailMergeDataType.Database:
						num2 = 10;
						continue;
					case MailMergeDataType.Spreadsheet:
						num2 = 14;
						continue;
					case MailMergeDataType.Query:
						num2 = 5;
						continue;
					case MailMergeDataType.Odbc:
						num2 = 12;
						continue;
					case MailMergeDataType.Native:
						num2 = 2;
						continue;
					}
					goto IL_0075;
				case 4:
					goto IL_016D;
				case 5:
					if (!A_1)
					{
						num2 = 9;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0075;
					default:
						goto IL_0106;
					}
					break;
				case 6:
					goto IL_0098;
				case 7:
					goto IL_01F3;
				case 8:
					num2 = 13;
					continue;
				case 9:
					goto IL_00B6;
				case 10:
					if (!A_1)
					{
						num2 = 0;
						continue;
					}
					goto IL_00BB;
				case 11:
					if (!A_1)
					{
						num2 = 4;
						continue;
					}
					goto IL_016F;
				case 12:
					if (!A_1)
					{
						num2 = 7;
						continue;
					}
					goto IL_012A;
				case 13:
					goto IL_0198;
				case 14:
					if (!A_1)
					{
						num2 = 6;
						continue;
					}
					goto IL_00D2;
				}
				break;
				IL_0075:
				num2 = 8;
			}
		}
		IL_0098:
		return ClipboardData.b("⽩ᑫ൭ᕯṱ", num);
		IL_00B6:
		return ClipboardData.b("㭩㡫", num);
		IL_00BB:
		if (true)
		{
		}
		return ClipboardData.b("\u0e69൫\u1a6dᅯ\u1071ᕳյᵷ", num);
		IL_00D2:
		return ClipboardData.b("ᥩᱫᱭᕯ፱\u1073յၷό\u197b\u0a7d", num);
		IL_0106:
		if (false)
		{
		}
		return ClipboardData.b("᭩ᥫ୭ɯୱ", num);
		IL_012A:
		return ClipboardData.b("թ\u086b౭፯", num);
		IL_0152:
		return ClipboardData.b("╩⡫㵭㽯", num);
		IL_016D:
		return ClipboardData.b("౩իɭᕯ", num);
		IL_016F:
		return ClipboardData.b("ṩ५᙭ѯ㑱ᵳ\u1a75ᵷ", num);
		IL_017E:
		return ClipboardData.b("ѩ൫\u1a6d\u196fѱᅳ", num);
		IL_0198:
		throw new InvalidOperationException(ClipboardData.b("㽩ɫխṯᵱͳᡵ塷\u1779ᵻ\u177d\uec7fꊁ\ue983\ue385慎\ued89\ue98b꺍\uf48f\uf391\ue093\uf795뢗\ue999\uf39b\ueb9d튟송솣蚥\udca7펩\udcab쮭麯", num));
		IL_01C8:
		return ClipboardData.b("⭩ཫ൭ᕯűݳ", num);
		IL_01F3:
		return ClipboardData.b("╩⡫Ɑ㍯", num);
	}

	// Token: 0x06001538 RID: 5432 RVA: 0x0015A378 File Offset: 0x00159378
	internal static OdsoDataSourceType ᜀ(string A_0, bool A_1)
	{
		int num = 0;
		int num2 = 8;
		for (;;)
		{
			int num4;
			switch (num2)
			{
			case 0:
				goto IL_01B3;
			case 1:
				if (true)
				{
				}
				num2 = 4;
				continue;
			case 2:
				goto IL_01DF;
			case 3:
				spr᧓.ᜧ = new Dictionary<string, int>(9)
				{
					{
						ClipboardData.b("ݥ౧\u0e69ṫ୭\u036fű㙳\u1975\u1777ᅹ", num),
						0
					},
					{
						ClipboardData.b("ɥ१ṩ൫౭ᅯűᅳ", num),
						1
					},
					{
						ClipboardData.b("ɥݧ३ᥫ\u036dᕯᱱs䝵", num),
						2
					},
					{
						ClipboardData.b("ɥݧ३ᥫ\u036dᕯᱱs䑵", num),
						3
					},
					{
						ClipboardData.b("\u0365է୩իɭ", num),
						4
					},
					{
						ClipboardData.b("\u0a65൧൩൫൭९", num),
						5
					},
					{
						ClipboardData.b("\u0b65१ᥩᡫ୭ɯ", num),
						6
					},
					{
						ClipboardData.b("ࡥ१ṩիᡭᕯ", num),
						7
					},
					{
						ClipboardData.b("ብ൧ቩᡫ", num),
						8
					}
				};
				num2 = 0;
				continue;
			case 4:
			{
				int num3;
				switch (num3)
				{
				case 0:
					return OdsoDataSourceType.AddressBook;
				case 1:
					return OdsoDataSourceType.Database;
				case 2:
					return OdsoDataSourceType.Document1;
				case 3:
					return OdsoDataSourceType.Document2;
				case 4:
					return OdsoDataSourceType.Email;
				case 5:
					return OdsoDataSourceType.Legacy;
				case 6:
					return OdsoDataSourceType.Master;
				case 7:
					return OdsoDataSourceType.Native;
				case 8:
					return OdsoDataSourceType.Text;
				default:
					num2 = 6;
					continue;
				}
				break;
			}
			case 5:
			{
				int num3;
				if (spr᧓.ᜧ.TryGetValue(A_0, out num3))
				{
					num2 = 1;
					continue;
				}
				goto IL_01DF;
			}
			case 6:
				num2 = 2;
				continue;
			case 7:
				if (num4 != -2147483648)
				{
					num2 = 10;
					continue;
				}
				return OdsoDataSourceType.None;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return OdsoDataSourceType.Text;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 9:
				if (spr᧓.ᜧ == null)
				{
					num2 = 3;
					continue;
				}
				goto IL_01B3;
			case 10:
				return (OdsoDataSourceType)num4;
			case 11:
				num2 = 9;
				continue;
			}
			if (A_0 != null)
			{
				num2 = 11;
				continue;
			}
			goto IL_01DF;
			IL_01B3:
			num2 = 5;
			continue;
			IL_01DF:
			num4 = sprᜌ.ᜊ(A_0);
			num2 = 7;
		}
		return OdsoDataSourceType.Master;
	}

	// Token: 0x06001539 RID: 5433 RVA: 0x0015A5C8 File Offset: 0x001595C8
	internal static string ᜀ(OdsoDataSourceType A_0, bool A_1)
	{
		int num = 16;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch (A_0)
				{
				case OdsoDataSourceType.Text:
					goto IL_0138;
				case OdsoDataSourceType.Database:
					goto IL_016B;
				case OdsoDataSourceType.AddressBook:
					goto IL_0156;
				case OdsoDataSourceType.Document1:
					goto IL_0100;
				case OdsoDataSourceType.Document2:
					goto IL_0058;
				case OdsoDataSourceType.Native:
					goto IL_00B6;
				case OdsoDataSourceType.Email:
					goto IL_0147;
				case OdsoDataSourceType.None:
					goto IL_00F2;
				case OdsoDataSourceType.Legacy:
					goto IL_0049;
				case OdsoDataSourceType.Master:
					goto IL_00E3;
				default:
					num2 = 4;
					continue;
				}
				break;
			case 1:
				goto IL_011A;
			case 2:
				if (A_1)
				{
					num2 = 5;
					continue;
				}
				goto IL_017A;
			case 4:
				num2 = 1;
				continue;
			case 5:
				num2 = 0;
				continue;
			case 6:
				goto IL_0044;
			}
			if (A_0 == OdsoDataSourceType.None)
			{
				num2 = 6;
			}
			else
			{
				num2 = 2;
			}
		}
		IL_0044:
		return "";
		IL_0049:
		return ClipboardData.b("\u1a75ᵷᵹᵻᵽ勵", num);
		IL_0058:
		return ClipboardData.b("ት\u1777\u1979ॻ\u137d\ue57f\uec81\uf083뒅", num);
		IL_00B6:
		return ClipboardData.b("ᡵ\u1977\u0e79ᕻࡽ\ue57f", num);
		IL_00E3:
		return ClipboardData.b("᭵\u1977ॹࡻ᭽\uf27f", num);
		IL_00F2:
		if (true)
		{
		}
		return "";
		IL_0100:
		return ClipboardData.b("ት\u1777\u1979ॻ\u137d\ue57f\uec81\uf083랅", num);
		IL_011A:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0100;
		default:
			if (false)
			{
			}
			goto IL_00F2;
		}
		IL_0138:
		return ClipboardData.b("ɵᵷɹࡻ", num);
		IL_0147:
		return ClipboardData.b("፵ᕷ᭹ᕻች", num);
		IL_0156:
		return ClipboardData.b("\u1775ᱷṹ\u0e7b᭽\uf37f\uf181욃\ue985\ue787\ue189", num);
		IL_016B:
		return ClipboardData.b("ት\u1977\u0e79ᵻᱽ\ue17f\uf181\ue183", num);
		IL_017A:
		int num3 = (int)A_0;
		return num3.ToString();
	}

	// Token: 0x0600153A RID: 5434 RVA: 0x0015A758 File Offset: 0x00159758
	internal static OdsoFieldMappingType ᜁ(string A_0)
	{
		int num = 7;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 2;
				continue;
			case 2:
				goto IL_0084;
			case 3:
			{
				int num3;
				switch (num3)
				{
				case 0:
					return OdsoFieldMappingType.Column;
				case 1:
					return OdsoFieldMappingType.Column;
				case 2:
					return OdsoFieldMappingType.Null;
				case 3:
				case 4:
				case 5:
				case 6:
					return OdsoFieldMappingType.Null;
				default:
					num2 = 0;
					continue;
				}
				break;
			}
			case 4:
				num2 = 3;
				continue;
			case 5:
				goto IL_0089;
			case 6:
				if (spr᧓.ᜨ == null)
				{
					num2 = 5;
					continue;
				}
				goto IL_01A7;
			case 7:
			{
				int num3;
				if (spr᧓.ᜨ.TryGetValue(A_0, out num3))
				{
					num2 = 4;
					continue;
				}
				return OdsoFieldMappingType.Null;
			}
			case 8:
				num2 = 6;
				continue;
			case 9:
				goto IL_01A7;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0089:
				spr᧓.ᜨ = new Dictionary<string, int>(7)
				{
					{
						ClipboardData.b("६൮㉰ᱲᥴɶᑸᕺ", num),
						0
					},
					{
						ClipboardData.b("६൮屰\u1072\u1a74᭶౸ᙺ፼", num),
						1
					},
					{
						ClipboardData.b("\u036c\u1a6eᵰὲ", num),
						2
					},
					{
						ClipboardData.b("౬୮ᕰŲ\u1074Ѷ\u0a78噺ὼ\u137e\uee80\ue082\uee84", num),
						3
					},
					{
						ClipboardData.b("Ṭ\u0e6eᵰٲŴᙶ൸ቺቼᅾ", num),
						4
					},
					{
						ClipboardData.b("l\u0e6eŰͲ\u1074፶", num),
						5
					},
					{
						ClipboardData.b("ཬ\u0e6eͰ\u1072\u1a74፶ᱸ", num),
						6
					}
				};
				num2 = 9;
				continue;
			default:
				if (false)
				{
				}
				if (A_0 != null)
				{
					if (true)
					{
					}
					num2 = 8;
					continue;
				}
				return OdsoFieldMappingType.Null;
			}
			IL_01A7:
			num2 = 7;
		}
		return OdsoFieldMappingType.Column;
		IL_0084:
		return OdsoFieldMappingType.Null;
	}

	// Token: 0x0600153B RID: 5435 RVA: 0x0015A938 File Offset: 0x00159938
	internal static string ᜀ(OdsoFieldMappingType A_0, bool A_1)
	{
		int num = 14;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch (A_0)
				{
				case OdsoFieldMappingType.Column:
					num2 = 6;
					continue;
				case OdsoFieldMappingType.Null:
					goto IL_00B5;
				default:
					num2 = 3;
					continue;
				}
				break;
			case 1:
				goto IL_008B;
			case 2:
				goto IL_00EC;
			case 3:
				num2 = 2;
				continue;
			case 4:
				goto IL_0041;
			case 6:
				if (!A_1)
				{
					num2 = 1;
					continue;
				}
				goto IL_00D2;
			}
			if (A_0 == OdsoFieldMappingType.Null)
			{
				num2 = 4;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_0041:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_005F:
			return ClipboardData.b("\u1073ᑵ啷\u1979፻ች\uf57f\uef81\uea83", num);
		default:
			if (false)
			{
			}
			if (true)
			{
			}
			return "";
		}
		IL_008B:
		goto IL_005F;
		IL_00B5:
		return ClipboardData.b("\u1a73\u0375ᑷᙹ", num);
		IL_00D2:
		return ClipboardData.b("\u1073ᑵ㭷ᕹၻ\u0b7d\ued7f\uec81", num);
		IL_00EC:
		return "";
	}

	// Token: 0x0600153C RID: 5436 RVA: 0x0015AA38 File Offset: 0x00159A38
	internal static PredefinedMergeFieldName ᜀ(string A_0)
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
		return (PredefinedMergeFieldName)spr\u19FA.ᜀ(spr\u17DB.ᜀ, A_0, PredefinedMergeFieldName.Invalid);
	}

	// Token: 0x0600153D RID: 5437 RVA: 0x0015AA8C File Offset: 0x00159A8C
	internal static string ᜀ(PredefinedMergeFieldName A_0)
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
		return (string)spr\u19FA.ᜀ(spr\u17DB.ᜁ, A_0, "");
	}

	// Token: 0x0600153E RID: 5438 RVA: 0x0015AAE4 File Offset: 0x00159AE4
	static spr\u17DB()
	{
		int num = 9;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u17DB.ᜀ = new Hashtable();
		spr\u17DB.ᜁ = new Hashtable();
		spr\u19FA.ᜁ(new object[]
		{
			ClipboardData.b("㩮ὰ\u1a72Ѵɶᱸ孺㑼᭾\ue480\ued82\uf184\uee86\uef88\ue28a\ue88cﶎ", num),
			PredefinedMergeFieldName.UniqueIdentifier,
			ClipboardData.b("ⱮṰٲݴͶᱸࡺѼ彾햀\uea82\uf184\ueb86\uec88", num),
			PredefinedMergeFieldName.CourtesyTitle,
			ClipboardData.b("⥮ᡰŲٴͶ奸㕺ᱼቾ\ue480", num),
			PredefinedMergeFieldName.FirstName,
			ClipboardData.b("≮ᡰ\u1772ᅴ᭶ᱸ孺㍼Ṿ\uec80\ue682", num),
			PredefinedMergeFieldName.MiddleName,
			ClipboardData.b("⍮ၰrŴ坶㝸\u1a7aၼ\u1a7e", num),
			PredefinedMergeFieldName.LastName,
			ClipboardData.b("㱮Ѱᕲ፴ṶŸ", num),
			PredefinedMergeFieldName.Suffix,
			ClipboardData.b("Ⅾᡰ\u1072Ṵ\u1976ᡸᙺ\u187c", num),
			PredefinedMergeFieldName.Nickname,
			ClipboardData.b("╮Ṱᅲ啴⍶ၸ\u0f7aᅼ\u1a7e", num),
			PredefinedMergeFieldName.JobTitle,
			ClipboardData.b("ⱮṰṲմᙶ\u1778ɺ", num),
			PredefinedMergeFieldName.Company,
			ClipboardData.b("\u2e6eᕰ\u1772ݴቶ\u0a78ࡺ嵼乾", num),
			PredefinedMergeFieldName.Address1,
			ClipboardData.b("\u2e6eᕰ\u1772ݴቶ\u0a78ࡺ嵼䵾", num),
			PredefinedMergeFieldName.Address2,
			ClipboardData.b("Ɱᡰݲ\u0c74", num),
			PredefinedMergeFieldName.City,
			ClipboardData.b("㱮հቲŴቶ", num),
			PredefinedMergeFieldName.State,
			ClipboardData.b("㽮ṰrŴᙶᕸ孺㹼ၾ\ue580\ue682", num),
			PredefinedMergeFieldName.PostalCode,
			ClipboardData.b("ⱮṰٲ᭴Ͷ\u0b78ɺ嵼ၾ\uf380ꎂ힄\ue286\uee88\ue28a\ue28c\ue18e", num),
			PredefinedMergeFieldName.CountryOrRegion,
			ClipboardData.b("\u2d6eѰrᱴ\u1976ᱸࡺ\u0e7c彾톀\ueb82\uea84\ue986\uec88", num),
			PredefinedMergeFieldName.BusinessPhone,
			ClipboardData.b("\u2d6eѰrᱴ\u1976ᱸࡺ\u0e7c彾잀\ue282ﶄ", num),
			PredefinedMergeFieldName.BusinessFax,
			ClipboardData.b("❮ṰṲ\u1074坶⥸፺ቼᅾ\ue480", num),
			PredefinedMergeFieldName.HomePhone,
			ClipboardData.b("❮ṰṲ\u1074坶㽸\u1a7aռ", num),
			PredefinedMergeFieldName.HomeFax,
			ClipboardData.b("⩮屰ṲᑴṶᕸ孺㱼᭾\ue580\uf182\ue084\uf486愈", num),
			PredefinedMergeFieldName.EmailAddress,
			ClipboardData.b("㡮ᑰᅲ啴❶ᡸᱺ\u187c", num),
			PredefinedMergeFieldName.WebPage,
			ClipboardData.b("㱮ŰᱲtѶᱸ孺㹼ၾ\uf480\uf182\uf184\ue286愈\uf28a권\udb8e\uf890\ue792璉\uf296", num),
			PredefinedMergeFieldName.SpouseCourtesyTitle,
			ClipboardData.b("㱮ŰᱲtѶᱸ孺㭼ᙾ\uf380\uf082\uf184Ꞇ있\uea8a\ue08c\uea8e", num),
			PredefinedMergeFieldName.SpouseFirstName,
			ClipboardData.b("㱮ŰᱲtѶᱸ孺ぼᙾ\ue580\ue782\ue984\ue286ꦈ얊\uec8c\ue28e\uf490", num),
			PredefinedMergeFieldName.SpouseMiddleName,
			ClipboardData.b("㱮ŰᱲtѶᱸ孺ㅼṾ\uf280\uf782ꖄ즆\ue888\ue68a\ue88c", num),
			PredefinedMergeFieldName.SpouseLastName,
			ClipboardData.b("㱮ŰᱲtѶᱸ孺㍼ᙾ\ue280\ue882\ueb84\ue686\ue488\uee8a", num),
			PredefinedMergeFieldName.SpouseNickname,
			ClipboardData.b("㽮ᥰᱲ᭴ቶ൸ቺṼ彾욀\uf682\uec84\ue386\uec88ꮊ\ueb8c\ue08e\ue390뎒펔ﺖ\ueb98\ue89a\ue99c뾞\uefa0슢좤슦", num),
			PredefinedMergeFieldName.PhoneticGuideForFirstName,
			ClipboardData.b("㽮ᥰᱲ᭴ቶ൸ቺṼ彾욀\uf682\uec84\ue386\uec88ꮊ\ueb8c\ue08e\ue390뎒\ud994\uf696\uea98\uef9a붜톞삠캢삤", num),
			PredefinedMergeFieldName.PhoneticGuideForLastName,
			ClipboardData.b("\u2e6eᕰ\u1772ݴቶ\u0a78ࡺ嵼䱾", num),
			PredefinedMergeFieldName.Address3,
			ClipboardData.b("⭮ᑰͲᑴն൸ᙺ\u187cᅾ\uf580", num),
			PredefinedMergeFieldName.Department
		}, spr\u17DB.ᜀ, spr\u17DB.ᜁ);
	}

	// Token: 0x040019B2 RID: 6578
	private static readonly Hashtable ᜀ;

	// Token: 0x040019B3 RID: 6579
	private static readonly Hashtable ᜁ;
}
