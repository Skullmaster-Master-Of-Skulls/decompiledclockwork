using System;
using System.Collections;
using System.Collections.Generic;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x0200022D RID: 557
	public class TableManager
	{
		// Token: 0x06000ECC RID: 3788 RVA: 0x000D9E40 File Offset: 0x000D8E40
		public TableManager(OpenTypeFile file)
		{
			this.ᜁ = file;
			this.ᜀ = new ArrayList();
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x000D9E68 File Offset: 0x000D8E68
		protected virtual OpenTypeTable CreateTableObject(OTTag tag, MBOBuffer buf)
		{
			int num = 7;
			int num2 = 4;
			for (;;)
			{
				string unaliasedTableName;
				switch (num2)
				{
				case 0:
					goto IL_0084;
				case 1:
					goto IL_021A;
				case 2:
				{
					int num3;
					if (spr᱅.ឞ.TryGetValue(unaliasedTableName, out num3))
					{
						num2 = 6;
						continue;
					}
					goto IL_0560;
				}
				case 3:
					num2 = 8;
					continue;
				case 5:
					spr᱅.ឞ = new Dictionary<string, int>(32)
					{
						{
							PdfNamedAction.b("임욆\uda88캊", num),
							0
						},
						{
							PdfNamedAction.b("욄솆쾈ꮊ", num),
							1
						},
						{
							PdfNamedAction.b("\ue684\uea86\ue888ﮊ", num),
							2
						},
						{
							PdfNamedAction.b("\ue684\uf186ﶈꮊ", num),
							3
						},
						{
							PdfNamedAction.b("솄풆삈첊", num),
							4
						},
						{
							PdfNamedAction.b("삄얆춈\udf8a", num),
							5
						},
						{
							PdfNamedAction.b("삄얆얈좊", num),
							6
						},
						{
							PdfNamedAction.b("삄얆\uda88좊", num),
							7
						},
						{
							PdfNamedAction.b("\ue384\uf786\uee88\ue68a", num),
							8
						},
						{
							PdfNamedAction.b("\ue284\ue686愈ﮊ", num),
							9
						},
						{
							PdfNamedAction.b("슄쎆첈춊", num),
							10
						},
						{
							PdfNamedAction.b("\ue284\ueb86\uf088\ued8a", num),
							11
						},
						{
							PdfNamedAction.b("슄힆욈\ud88a", num),
							12
						},
						{
							PdfNamedAction.b("슄풆\udc88즊", num),
							13
						},
						{
							PdfNamedAction.b("\ued84\ue386\ue488\uf38a", num),
							14
						},
						{
							PdfNamedAction.b("\ued84\ue286\ue888\uef8a", num),
							15
						},
						{
							PdfNamedAction.b("\ued84\uef86\uec88\uea8a", num),
							16
						},
						{
							PdfNamedAction.b("\ued84\uea86ﶈ\uf38a", num),
							17
						},
						{
							PdfNamedAction.b("쾄풆\udd88춊", num),
							18
						},
						{
							PdfNamedAction.b("\uee84\ue286ﮈ\ue58a", num),
							19
						},
						{
							PdfNamedAction.b("\ue984\ue886\uea88\uea8a", num),
							20
						},
						{
							PdfNamedAction.b("즄펆\uda88쎊", num),
							21
						},
						{
							PdfNamedAction.b("\ue884\ue686\uf188ﮊ", num),
							22
						},
						{
							PdfNamedAction.b("\ueb84\ue686\ue488\uee8a", num),
							23
						},
						{
							PdfNamedAction.b("쪄풆Ꚉ릊", num),
							24
						},
						{
							PdfNamedAction.b("햄쒆얈\udf8a", num),
							25
						},
						{
							PdfNamedAction.b("\uf584\ue886愈ﾊ", num),
							26
						},
						{
							PdfNamedAction.b("\uf584\uf586\uec88ﮊ", num),
							27
						},
						{
							PdfNamedAction.b("펄쎆쒈펊", num),
							28
						},
						{
							PdfNamedAction.b("\uf384\uef86\uec88\uea8a", num),
							29
						},
						{
							PdfNamedAction.b("\uf384\uea86ﶈ\uf38a", num),
							30
						},
						{
							PdfNamedAction.b("펄좆\udb88첊", num),
							31
						}
					};
					num2 = 9;
					continue;
				case 6:
					num2 = 7;
					continue;
				case 7:
				{
					int num3;
					switch (num3)
					{
					case 0:
						goto IL_011E;
					case 1:
						goto IL_0116;
					case 2:
						goto IL_006C;
					case 3:
						goto IL_00C5;
					case 4:
						goto IL_015E;
					case 5:
						goto IL_0126;
					case 6:
						goto IL_0156;
					case 7:
						goto IL_016E;
					case 8:
						goto IL_0176;
					case 9:
						goto IL_00DD;
					case 10:
						goto IL_013E;
					case 11:
						goto IL_0146;
					case 12:
						goto IL_0511;
					case 13:
						goto IL_0501;
					case 14:
						goto IL_00BD;
					case 15:
						goto IL_0064;
					case 16:
						goto IL_04F9;
					case 17:
						goto IL_021F;
					case 18:
						goto IL_014E;
					case 19:
						goto IL_0550;
					case 20:
						goto IL_005C;
					case 21:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_021A;
						default:
							goto IL_009F;
						}
						break;
					case 22:
						goto IL_0558;
					case 23:
						goto IL_0136;
					case 24:
						goto IL_0166;
					case 25:
						goto IL_0074;
					case 26:
						goto IL_012E;
					case 27:
						goto IL_00CD;
					case 28:
						goto IL_0509;
					case 29:
						goto IL_00AD;
					case 30:
						goto IL_0519;
					case 31:
						goto IL_00D5;
					default:
						num2 = 1;
						continue;
					}
					break;
				}
				case 8:
					if (spr᱅.ឞ == null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0521;
				case 9:
					goto IL_0521;
				}
				if ((unaliasedTableName = this.GetUnaliasedTableName(tag)) != null)
				{
					num2 = 3;
					continue;
				}
				goto IL_0560;
				IL_021A:
				num2 = 0;
				continue;
				IL_0521:
				num2 = 2;
			}
			IL_005C:
			return new Table_loca(tag, buf);
			IL_0064:
			return new Table_head(tag, buf);
			IL_006C:
			return new Table_cmap(tag, buf);
			IL_0074:
			return new Table_PCLT(tag, buf);
			IL_0084:
			goto IL_0560;
			IL_009F:
			if (false)
			{
			}
			return new Table_LTSH(tag, buf);
			IL_00AD:
			if (true)
			{
			}
			return new Table_vhea(tag, buf);
			IL_00BD:
			return new Table_hdmx(tag, buf);
			IL_00C5:
			return new Table_cvt(tag, buf);
			IL_00CD:
			return new Table_prep(tag, buf);
			IL_00D5:
			return new Table_VORG(tag, buf);
			IL_00DD:
			return new Table_gasp(tag, buf);
			IL_0116:
			return new Table_CFF(tag, buf);
			IL_011E:
			return new Table_BASE(tag, buf);
			IL_0126:
			return new Table_EBDT(tag, buf);
			IL_012E:
			return new Table_post(tag, buf);
			IL_0136:
			return new Table_name(tag, buf);
			IL_013E:
			return new Table_GDEF(tag, buf);
			IL_0146:
			return new Table_glyf(tag, buf);
			IL_014E:
			return new Table_JSTF(tag, buf);
			IL_0156:
			return new Table_EBLC(tag, buf);
			IL_015E:
			return new Table_DSIG(tag, buf);
			IL_0166:
			return new Table_OS2(tag, buf);
			IL_016E:
			return new Table_EBSC(tag, buf);
			IL_0176:
			return new Table_fpgm(tag, buf);
			IL_021F:
			return new Table_hmtx(tag, buf);
			IL_04F9:
			return new Table_hhea(tag, buf);
			IL_0501:
			return new Table_GSUB(tag, buf);
			IL_0509:
			return new Table_VDMX(tag, buf);
			IL_0511:
			return new Table_GPOS(tag, buf);
			IL_0519:
			return new Table_vmtx(tag, buf);
			IL_0550:
			return new Table_kern(tag, buf);
			IL_0558:
			return new Table_maxp(tag, buf);
			IL_0560:
			return new Table__Unknown(tag, buf);
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x000DA3DC File Offset: 0x000D93DC
		public static string[] GetKnownOTTableTypes()
		{
			int num = 14;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return new string[]
			{
				PdfNamedAction.b("캋쾍쎏힑", num),
				PdfNamedAction.b("쾋좍횏늑", num),
				PdfNamedAction.b("\uef8b\ue38d\uf18f\ue291", num),
				PdfNamedAction.b("\uef8b\uf88d\ue48f늑", num),
				PdfNamedAction.b("좋\udd8d\ud98f햑", num),
				PdfNamedAction.b("즋첍풏욑", num),
				PdfNamedAction.b("즋첍\udc8f톑", num),
				PdfNamedAction.b("즋첍쎏톑", num),
				PdfNamedAction.b("\uea8bﺍ\uf78fﾑ", num),
				PdfNamedAction.b("\ueb8b\uef8d\ue38f\ue291", num),
				PdfNamedAction.b("쮋쪍햏풑", num),
				PdfNamedAction.b("\ueb8b\ue28d\ue98f\uf491", num),
				PdfNamedAction.b("쮋\ude8d\udf8f솑", num),
				PdfNamedAction.b("쮋\udd8d얏킑", num),
				PdfNamedAction.b("\ue48b\uea8dﶏ\uea91", num),
				PdfNamedAction.b("\ue48b\ueb8d\uf18f\uf691", num),
				PdfNamedAction.b("\ue48b\ue68d\uf58f\uf391", num),
				PdfNamedAction.b("\ue48b\ue38d\ue48f\uea91", num),
				PdfNamedAction.b("욋\udd8d쒏풑", num),
				PdfNamedAction.b("\ue78b\ueb8d\ue28fﲑ", num),
				PdfNamedAction.b("\ue08b\ue18d\uf38f\uf391", num),
				PdfNamedAction.b("삋\uda8d쎏\uda91", num),
				PdfNamedAction.b("\ue18b\uef8d\ue88f\ue291", num),
				PdfNamedAction.b("\ue28b\uef8dﶏ\uf791", num),
				PdfNamedAction.b("쎋\udd8d뾏ꂑ", num),
				PdfNamedAction.b("\udc8b춍\udc8f욑", num),
				PdfNamedAction.b("ﲋ\ue18d\ue38f\ue691", num),
				PdfNamedAction.b("ﲋﲍ\uf58f\ue291", num),
				PdfNamedAction.b("\uda8b쪍\udd8f쪑", num),
				PdfNamedAction.b("懲\ue68d\uf58f\uf391", num),
				PdfNamedAction.b("懲\ue38d\ue48f\uea91", num),
				PdfNamedAction.b("\uda8b속슏햑", num)
			};
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x000DA660 File Offset: 0x000D9660
		public OpenTypeTable GetTable(OTFont fontOwner, DirectoryEntry de)
		{
			OpenTypeTable openTypeTable;
			for (;;)
			{
				openTypeTable = this.GetTableFromCache(de);
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 10;
						continue;
					case 1:
						num = 8;
						continue;
					case 2:
						if (openTypeTable == null)
						{
							num = 1;
							continue;
						}
						return openTypeTable;
					case 3:
						return openTypeTable;
					case 4:
					{
						MBOBuffer mbobuffer = this.ᜁ.ReadPaddedBuffer(de.offset, de.length);
						num = 7;
						continue;
					}
					case 5:
					{
						MBOBuffer mbobuffer;
						openTypeTable = this.CreateTableObject(de.tag, mbobuffer);
						this.ᜀ.Add(openTypeTable);
						num = 3;
						continue;
					}
					case 6:
						num = 11;
						continue;
					case 7:
					{
						MBOBuffer mbobuffer;
						if (mbobuffer != null)
						{
							num = 5;
							continue;
						}
						return openTypeTable;
					}
					case 8:
						if (de.length != 0U)
						{
							num = 0;
							continue;
						}
						return openTypeTable;
					case 9:
						num = 12;
						continue;
					case 10:
						if (de.offset == 0U)
						{
							return openTypeTable;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0183;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num = 9;
							continue;
						}
						break;
					case 11:
						if ((ulong)(de.offset + de.length) <= (ulong)this.ᜁ.GetFileLength())
						{
							goto IL_0183;
						}
						return openTypeTable;
					case 12:
						if ((ulong)de.offset < (ulong)this.ᜁ.GetFileLength())
						{
							num = 6;
							continue;
						}
						return openTypeTable;
					}
					break;
					IL_0183:
					num = 4;
				}
			}
			return openTypeTable;
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x000DA804 File Offset: 0x000D9804
		protected OpenTypeTable GetTableFromCache(DirectoryEntry de)
		{
			int num;
			OpenTypeTable openTypeTable;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0058:
				openTypeTable = (OpenTypeTable)this.ᜀ[num];
				num2 = 1;
				break;
			default:
				if (false)
				{
				}
				goto IL_003C;
			}
			for (;;)
			{
				IL_001E:
				switch (num2)
				{
				case 0:
					goto IL_009A;
				case 1:
					if (openTypeTable.MatchFileOffsetLength(de.offset, de.length))
					{
						num2 = 2;
						continue;
					}
					num++;
					num2 = 0;
					continue;
				case 2:
					return openTypeTable;
				case 3:
					goto IL_009A;
				case 4:
					goto IL_00C6;
				case 5:
					if (true)
					{
					}
					if (num >= this.ᜀ.Count)
					{
						num2 = 4;
						continue;
					}
					goto IL_0058;
				}
				goto IL_003C;
				IL_009A:
				num2 = 5;
			}
			return openTypeTable;
			IL_00C6:
			return null;
			IL_003C:
			num = 0;
			num2 = 3;
			goto IL_001E;
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x000DA8DC File Offset: 0x000D98DC
		public string GetUnaliasedTableName(OTTag tag)
		{
			int num = 9;
			for (;;)
			{
				string text = tag;
				int num2 = 2;
				for (;;)
				{
					string text2;
					switch (num2)
					{
					case 0:
						if (!(text2 == PdfNamedAction.b("\ue586\ue588\ue48a\uee8c", num)))
						{
							num2 = 5;
							continue;
						}
						goto IL_0052;
					case 1:
						return text;
					case 2:
						goto IL_0040;
					case 3:
						num2 = 1;
						continue;
					case 4:
						return text;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0040;
						default:
							if (false)
							{
							}
							num2 = 6;
							continue;
						}
						break;
					case 6:
						if (!(text2 == PdfNamedAction.b("\ue586\ued88\uea8a歷", num)))
						{
							num2 = 3;
							continue;
						}
						if (true)
						{
						}
						text = PdfNamedAction.b("슆쮈쾊\ud98c", num);
						num2 = 4;
						continue;
					case 7:
						num2 = 0;
						continue;
					}
					break;
					IL_0040:
					if ((text2 = text) == null)
					{
						return text;
					}
					num2 = 7;
				}
			}
			IL_0052:
			return PdfNamedAction.b("슆쮈잊캌", num);
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x000DAA00 File Offset: 0x000D9A00
		public static bool IsKnownOTTableType(OTTag tag)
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
				for (;;)
				{
					string[] knownOTTableTypes = TableManager.GetKnownOTTableTypes();
					uint num = 0U;
					if (true)
					{
					}
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return false;
						case 1:
							if ((ulong)num >= (ulong)((long)knownOTTableTypes.Length))
							{
								num2 = 0;
								continue;
							}
							num2 = 5;
							continue;
						case 2:
							goto IL_0093;
						case 3:
							goto IL_0093;
						case 4:
							goto IL_0091;
						case 5:
							if (knownOTTableTypes[(int)((UIntPtr)num)] == tag)
							{
								num2 = 4;
								continue;
							}
							num += 1U;
							num2 = 2;
							continue;
						}
						break;
						IL_0093:
						num2 = 1;
					}
				}
				IL_0091:
				break;
			}
			return true;
		}

		// Token: 0x04000F77 RID: 3959
		private byte \u25D9\u009D\u0094\u00A2;

		// Token: 0x04000F78 RID: 3960
		private ArrayList ᜀ;

		// Token: 0x04000F79 RID: 3961
		private byte[] \u2460\u0086\u0099\u00A4;

		// Token: 0x04000F7A RID: 3962
		private float[] \u2593\u00A0\u009A\u009F;

		// Token: 0x04000F7B RID: 3963
		private byte \u2460\u0088\u00B0\u0090;

		// Token: 0x04000F7C RID: 3964
		private OpenTypeFile ᜁ;
	}
}
