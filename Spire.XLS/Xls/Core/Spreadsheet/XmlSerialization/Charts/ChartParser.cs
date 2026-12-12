using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Spire.Xls.Charts;
using Spire.Xls.Core.Interfaces;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Parser.Biff_Records.Formula;
using Spire.Xls.Core.Spreadsheet.Charts;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlReaders;
using Spire.Xls.Core.Spreadsheet.XmlReaders.Shapes;

namespace Spire.Xls.Core.Spreadsheet.XmlSerialization.Charts
{
	// Token: 0x02000218 RID: 536
	public class ChartParser
	{
		// Token: 0x06001F02 RID: 7938 RVA: 0x001064E8 File Offset: 0x001054E8
		public ChartParser(XlsWorkbook book)
		{
			this.ᜁ = book;
		}

		// Token: 0x06001F03 RID: 7939 RVA: 0x00106504 File Offset: 0x00105504
		public void ParseChart(XmlReader reader, XlsChart chart, RelationsCollection relations)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				int num2 = 16;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_05AD;
					case 1:
					{
						string localName;
						int num3;
						if (spr\u22D2.\u1736.TryGetValue(localName, out num3))
						{
							num2 = 20;
							continue;
						}
						goto IL_022F;
					}
					case 2:
						goto IL_05AD;
					case 3:
						num2 = 24;
						continue;
					case 4:
						goto IL_05AD;
					case 5:
					{
						int num3;
						switch (num3)
						{
						case 0:
							this.ᜁ(reader, chart, relations);
							num2 = 27;
							continue;
						case 1:
							chart.HasPlotArea = true;
							chart.PlotArea.IsBorderCornersRound = spr\u1AA0.ᜃ(reader);
							num2 = 13;
							continue;
						case 2:
						{
							IChartFrameFormat chartArea;
							spr\u1772 spr_u = new spr\u1A7B(chartArea.Border as XlsChartBorder, chartArea.Interior as XlsChartInterior, chartArea.Fill as spr\u1C26, chartArea.Shadow, chartArea.Format3D);
							spr\u1AA0.ᜀ(reader, spr_u, chart.ParentWorkbook.DataHolder, relations);
							num2 = 15;
							continue;
						}
						case 3:
							chart.Style = spr\u1AA0.ᜂ(reader);
							num2 = 23;
							continue;
						case 4:
							this.ᜂ(reader, chart, relations);
							num2 = 36;
							continue;
						case 5:
							this.ᜄ(reader, chart);
							num2 = 21;
							continue;
						case 6:
							this.ᜃ(reader, chart, relations);
							num2 = 30;
							continue;
						case 7:
							this.ᜇ(reader, chart);
							num2 = 0;
							continue;
						case 8:
							chart.AlternateContent = ShapeParser.ReadNodeAsStream(reader);
							num2 = 17;
							continue;
						case 9:
							this.ᜊ(reader, chart);
							num2 = 2;
							continue;
						default:
							num2 = 3;
							continue;
						}
						break;
					}
					case 6:
						if (!(reader.LocalName != RecordTableEnumerator.b("⅁ⱃ❅㩇㹉Ὃ㹍ㅏㅑㅓ", num)))
						{
							num2 = 31;
							continue;
						}
						num2 = 26;
						continue;
					case 7:
						goto IL_05AD;
					case 8:
						num2 = 25;
						continue;
					case 9:
						spr\u22D2.\u1736 = new Dictionary<string, int>(10)
						{
							{
								RecordTableEnumerator.b("⅁ⱃ❅㩇㹉", num),
								0
							},
							{
								RecordTableEnumerator.b("ぁ⭃㍅♇⹉⥋⩍ፏ㵑♓㡕㵗⡙⽛", num),
								1
							},
							{
								RecordTableEnumerator.b("ㅁ㑃ᙅ㩇", num),
								2
							},
							{
								RecordTableEnumerator.b("ㅁぃ㽅⑇⽉", num),
								3
							},
							{
								RecordTableEnumerator.b("㝁㝃⍅㩇᥉\u244b⽍⁏㝑❓", num),
								4
							},
							{
								RecordTableEnumerator.b("㉁ⵃぅ❇㹉Ὃ⅍╏⁑㝓㍕", num),
								5
							},
							{
								RecordTableEnumerator.b("㉁㙃⽅♇㹉Ὃ⭍\u244f♑㵓㡕㽗⥙", num),
								6
							},
							{
								RecordTableEnumerator.b("❁㱃㉅ч㥉㡋", num),
								7
							},
							{
								RecordTableEnumerator.b("\u0341⡃㉅ⵇ㡉≋⽍\u244f㝑\u1753㥕㙗⹙㥛そᑟ", num),
								8
							},
							{
								RecordTableEnumerator.b("㙁㱃ᙅ㩇", num),
								9
							}
						};
						num2 = 35;
						continue;
					case 10:
						num2 = 19;
						continue;
					case 11:
						goto IL_00D6;
					case 12:
						goto IL_039C;
					case 13:
						goto IL_05AD;
					case 14:
						if (spr\u22D2.\u1736 == null)
						{
							num2 = 9;
							continue;
						}
						goto IL_0423;
					case 15:
						goto IL_05AD;
					case 17:
						goto IL_05AD;
					case 18:
						if (reader.NodeType != XmlNodeType.EndElement)
						{
							num2 = 22;
							continue;
						}
						goto IL_05EE;
					case 19:
					{
						if (reader.LocalName != RecordTableEnumerator.b("⅁ⱃ❅㩇㹉Ὃ㹍ㅏㅑㅓ", num))
						{
							num2 = 32;
							continue;
						}
						reader.Read();
						IChartFrameFormat chartArea = chart.ChartArea;
						chartArea.Interior.UseDefaultFormat = true;
						chartArea.Border.UseDefaultFormat = true;
						num2 = 4;
						continue;
					}
					case 20:
						num2 = 5;
						continue;
					case 21:
						goto IL_05AD;
					case 22:
						num2 = 6;
						continue;
					case 23:
						goto IL_05AD;
					case 24:
						goto IL_022F;
					case 25:
					{
						string localName;
						if ((localName = reader.LocalName) != null)
						{
							num2 = 28;
							continue;
						}
						goto IL_022F;
					}
					case 26:
						if (reader.NodeType == XmlNodeType.Element)
						{
							num2 = 8;
							continue;
						}
						if (true)
						{
						}
						reader.Skip();
						num2 = 7;
						continue;
					case 27:
						goto IL_05AD;
					case 28:
						num2 = 14;
						continue;
					case 29:
						goto IL_05AD;
					case 30:
						goto IL_05AD;
					case 31:
						goto IL_027D;
					case 32:
						goto IL_0153;
					case 33:
						if (reader.NodeType == XmlNodeType.Element)
						{
							num2 = 10;
							continue;
						}
						reader.Read();
						num2 = 12;
						continue;
					case 34:
						goto IL_05A8;
					case 35:
						goto IL_0423;
					case 36:
						goto IL_05AD;
					case 37:
						if (chart == null)
						{
							num2 = 34;
							continue;
						}
						goto IL_039C;
					}
					if (reader == null)
					{
						num2 = 11;
						continue;
					}
					num2 = 37;
					continue;
					IL_022F:
					reader.Read();
					num2 = 29;
					continue;
					IL_039C:
					num2 = 33;
					continue;
					IL_0423:
					num2 = 1;
					continue;
					IL_05AD:
					num2 = 18;
				}
				IL_00D6:
				throw new ArgumentNullException(RecordTableEnumerator.b("ぁ⅃❅ⱇ⽉㹋", num));
				IL_0153:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00D6;
				default:
					if (false)
					{
					}
					throw new XmlException(RecordTableEnumerator.b("ᝁ⩃⍅ぇ㩉⥋ⵍ\u244f㝑こ癕⁗㝙せ繝ᑟ\u0361\u0363䡥", num));
				}
				IL_027D:
				goto IL_05EE;
				IL_05A8:
				throw new ArgumentNullException(RecordTableEnumerator.b("⅁ⱃ❅㩇㹉", num));
				IL_05EE:
				chart.DetectIsInRowOnParsing();
				reader.Read();
				return;
			}
			}
		}

		// Token: 0x06001F04 RID: 7940 RVA: 0x00106B0C File Offset: 0x00105B0C
		private void ᜊ(XmlReader A_0, XlsChart A_1)
		{
			int num = 17;
			int num2 = 0;
			XmlReader xmlReader;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					xmlReader.Read();
					num2 = 24;
					continue;
				case 2:
					goto IL_00E8;
				case 3:
					goto IL_01BA;
				case 4:
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					A_1.DefaultTextProperty = ShapeParser.ReadNodeAsStream(A_0);
					A_1.DefaultTextProperty.Position = 0L;
					xmlReader = UtilityMethods.ᜀ(A_1.DefaultTextProperty);
					goto IL_021E;
				case 5:
				{
					if (true)
					{
					}
					string localName;
					if (!(localName == RecordTableEnumerator.b("㝆", num)))
					{
						num2 = 9;
						continue;
					}
					this.ᜈ(xmlReader, A_1);
					num2 = 6;
					continue;
				}
				case 6:
					goto IL_01BA;
				case 7:
					if (!xmlReader.IsEmptyElement)
					{
						num2 = 1;
						continue;
					}
					goto IL_0326;
				case 8:
					goto IL_01DA;
				case 9:
					num2 = 12;
					continue;
				case 10:
					if (xmlReader.LocalName != RecordTableEnumerator.b("㍆ㅈᭊ㽌", num))
					{
						num2 = 18;
						continue;
					}
					num2 = 7;
					continue;
				case 11:
					goto IL_02A1;
				case 12:
					goto IL_019D;
				case 13:
					if (xmlReader.NodeType == XmlNodeType.Element)
					{
						num2 = 16;
						continue;
					}
					xmlReader.Skip();
					num2 = 3;
					continue;
				case 14:
					num2 = 21;
					continue;
				case 15:
					goto IL_01BA;
				case 16:
					num2 = 20;
					continue;
				case 17:
					goto IL_01BA;
				case 18:
					goto IL_024F;
				case 19:
					num2 = 5;
					continue;
				case 20:
				{
					string localName;
					if ((localName = xmlReader.LocalName) != null)
					{
						num2 = 14;
						continue;
					}
					goto IL_019D;
				}
				case 21:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("╆♈⽊㑌\u1f4e⍐", num)))
					{
						num2 = 19;
						continue;
					}
					this.ᜉ(xmlReader, A_1);
					num2 = 17;
					continue;
				}
				case 22:
					if (!(A_0.LocalName != RecordTableEnumerator.b("㍆ㅈᭊ㽌", num)))
					{
						num2 = 4;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_021E;
					default:
						if (false)
						{
						}
						num2 = 11;
						continue;
					}
					break;
				case 23:
					goto IL_008F;
				case 24:
					goto IL_01BA;
				case 25:
					if (xmlReader.NodeType == XmlNodeType.EndElement)
					{
						num2 = 8;
						continue;
					}
					num2 = 13;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 23;
					continue;
				}
				num2 = 22;
				continue;
				IL_019D:
				xmlReader.Skip();
				num2 = 15;
				continue;
				IL_01BA:
				num2 = 25;
				continue;
				IL_021E:
				num2 = 10;
			}
			IL_008F:
			throw new ArgumentNullException(RecordTableEnumerator.b("㕆ⱈ⩊⥌⩎⍐", num));
			IL_00E8:
			throw new ArgumentNullException(RecordTableEnumerator.b("⑆ⅈ⩊㽌㭎", num));
			IL_01DA:
			goto IL_0326;
			IL_024F:
			throw new XmlException();
			IL_02A1:
			throw new XmlException(RecordTableEnumerator.b("ቆ❈⹊㕌㽎㑐げ⅔㉖㵘筚⥜㹞٠䍢\u0b64٦Ѩ\u0e6a", num));
			IL_0326:
			xmlReader.Read();
		}

		// Token: 0x06001F05 RID: 7941 RVA: 0x00106E48 File Offset: 0x00105E48
		private void ᜉ(XmlReader A_0, XlsChart A_1)
		{
			int num = 7;
			int num2 = 3;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009B;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_0058;
					case 1:
						if (A_0.LocalName != RecordTableEnumerator.b("弼倾╀㩂ᕄ㕆", num))
						{
							num2 = 2;
							continue;
						}
						goto IL_00E2;
					case 2:
						goto IL_0085;
					case 4:
						goto IL_00E0;
					case 5:
						if (true)
						{
						}
						if (A_1 == null)
						{
							num2 = 4;
							continue;
						}
						num2 = 1;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 0;
					}
					else
					{
						num2 = 5;
					}
					break;
				}
			}
			IL_0058:
			goto IL_009B;
			IL_0085:
			throw new XmlException();
			IL_009B:
			throw new ArgumentNullException(RecordTableEnumerator.b("似娾\u2040❂⁄㕆", num));
			IL_00E0:
			throw new ArgumentNullException(RecordTableEnumerator.b("帼圾\u2040ㅂㅄ", num));
			IL_00E2:
			A_0.MoveToElement();
			A_0.Skip();
		}

		// Token: 0x06001F06 RID: 7942 RVA: 0x00106F44 File Offset: 0x00105F44
		private void ᜈ(XmlReader A_0, XlsChart A_1)
		{
			int num = 3;
			for (;;)
			{
				sprᡟ sprᡟ = A_1.DataHolder;
				sprវ sprវ = sprᡟ.ᜋ();
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_00C9;
					case 2:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C9;
						default:
						{
							if (false)
							{
							}
							TextSettings textSettings = spr\u1AA0.ᜃ(A_0, sprវ.\u1718());
							spr\u1AA0.ᜀ(A_1.Font, textSettings);
							this.ᜀ(A_1);
							num2 = 1;
							continue;
						}
						}
						break;
					case 3:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 0;
							continue;
						}
						goto IL_00CB;
					case 4:
						goto IL_0055;
					case 5:
						num2 = 3;
						continue;
					case 6:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 10;
							continue;
						}
						goto IL_0156;
					case 7:
						goto IL_0055;
					case 8:
						if (A_0.LocalName == RecordTableEnumerator.b("䤸", num))
						{
							num2 = 5;
							continue;
						}
						goto IL_00CB;
					case 9:
						if (A_0.LocalName == RecordTableEnumerator.b("崸帺嬼派ᅀㅂ", num))
						{
							num2 = 2;
							continue;
						}
						goto IL_0156;
					case 10:
						num2 = 9;
						continue;
					}
					break;
					IL_0055:
					num2 = 8;
					continue;
					IL_00CB:
					num2 = 6;
					continue;
					IL_0156:
					A_0.Read();
					num2 = 4;
					continue;
					IL_00C9:
					goto IL_0055;
				}
			}
		}

		// Token: 0x06001F07 RID: 7943 RVA: 0x001070C0 File Offset: 0x001060C0
		private void ᜀ(XlsChart A_0)
		{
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
				using (List<XlsChartAxis>.Enumerator enumerator = new List<XlsChartAxis>
				{
					(XlsChartAxis)A_0.PrimaryCategoryAxis,
					(XlsChartAxis)A_0.PrimaryValueAxis,
					(XlsChartAxis)A_0.SecondaryValueAxis,
					(XlsChartAxis)A_0.SecondaryCategoryAxis
				}.GetEnumerator())
				{
					int num = 8;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							XlsChartAxis xlsChartAxis;
							if (xlsChartAxis.IsDefaultTextSettings)
							{
								num = 5;
								continue;
							}
							break;
						}
						case 1:
						{
							if (!enumerator.MoveNext())
							{
								num = 2;
								continue;
							}
							XlsChartAxis xlsChartAxis = enumerator.Current;
							num = 7;
							continue;
						}
						case 2:
							num = 3;
							continue;
						case 3:
							goto IL_0149;
						case 4:
							num = 0;
							continue;
						case 5:
						{
							XlsChartAxis xlsChartAxis;
							xlsChartAxis.IsChartFont = true;
							xlsChartAxis.Font = (IFont)A_0.Font.Clone(A_0);
							xlsChartAxis.IsChartFont = false;
							num = 6;
							continue;
						}
						case 7:
						{
							if (true)
							{
							}
							XlsChartAxis xlsChartAxis;
							if (xlsChartAxis != null)
							{
								num = 4;
								continue;
							}
							break;
						}
						}
						IL_00D4:
						num = 1;
						continue;
						goto IL_00D4;
					}
					IL_0149:;
				}
				break;
			}
			}
		}

		// Token: 0x06001F08 RID: 7944 RVA: 0x00107238 File Offset: 0x00106238
		private void ᜇ(XmlReader A_0, XlsChart A_1)
		{
			int num = 16;
			int num2 = 15;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 == null)
					{
						goto IL_00BC;
					}
					num2 = 4;
					continue;
				case 1:
					num2 = 14;
					continue;
				case 2:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 1;
						continue;
					}
					goto IL_0123;
				case 3:
					goto IL_006E;
				case 4:
					if (A_0.IsEmptyElement)
					{
						num2 = 9;
						continue;
					}
					A_0.Read();
					num2 = 5;
					continue;
				case 5:
					if (true)
					{
					}
					goto IL_0123;
				case 6:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 7;
						continue;
					}
					num2 = 2;
					continue;
				case 7:
					goto IL_0143;
				case 8:
					this.ᜆ(A_0, A_1);
					num2 = 13;
					continue;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BC;
					default:
						goto IL_015E;
					}
					break;
				case 10:
					num2 = 12;
					continue;
				case 11:
					goto IL_00C7;
				case 12:
				{
					string localName;
					if (localName == RecordTableEnumerator.b("⍅ぇ㹉", num))
					{
						num2 = 8;
						continue;
					}
					goto IL_0123;
				}
				case 13:
					goto IL_0123;
				case 14:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_0123;
				}
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 0;
				continue;
				IL_00BC:
				num2 = 11;
				continue;
				IL_0123:
				num2 = 6;
			}
			IL_006E:
			throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⭉⡋⭍≏", num));
			IL_00C7:
			throw new ArgumentNullException(RecordTableEnumerator.b("╅⁇⭉㹋㩍", num));
			IL_0143:
			A_0.Read();
			return;
			IL_015E:
			if (false)
			{
			}
			A_0.Read();
		}

		// Token: 0x06001F09 RID: 7945 RVA: 0x00107414 File Offset: 0x00106414
		private void ᜆ(XmlReader A_0, XlsChart A_1)
		{
			int num = 7;
			int num2 = 2;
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
						goto IL_00EB;
					case 1:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 11;
							continue;
						}
						goto IL_0150;
					case 3:
						if (A_1 == null)
						{
							num2 = 0;
							continue;
						}
						A_0.Read();
						num2 = 10;
						continue;
					case 4:
						goto IL_0078;
					case 5:
						num2 = 7;
						continue;
					case 6:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_0150;
					}
					case 7:
					{
						string localName;
						if (localName == RecordTableEnumerator.b("䴼嘾㝀ⱂㅄࡆ㥈㽊\u244c⁎㽐⁒", num))
						{
							num2 = 12;
							continue;
						}
						goto IL_0150;
					}
					case 8:
						goto IL_0173;
					case 9:
						goto IL_015B;
					case 10:
						goto IL_0150;
					case 11:
						num2 = 6;
						continue;
					case 12:
						this.ᜅ(A_0, A_1);
						num2 = 13;
						continue;
					case 13:
						if (true)
						{
						}
						goto IL_0150;
					}
					if (A_0 == null)
					{
						num2 = 4;
						continue;
					}
					num2 = 3;
					continue;
					IL_0150:
					num2 = 9;
					continue;
				}
				IL_015B:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 8;
				}
				else
				{
					num2 = 1;
				}
			}
			IL_0078:
			throw new ArgumentNullException(RecordTableEnumerator.b("似娾\u2040❂⁄㕆", num));
			IL_00EB:
			throw new ArgumentNullException(RecordTableEnumerator.b("帼圾\u2040ㅂㅄ", num));
			IL_0173:
			A_0.Read();
		}

		// Token: 0x06001F0A RID: 7946 RVA: 0x001075C8 File Offset: 0x001065C8
		private void ᜅ(XmlReader A_0, XlsChart A_1)
		{
			int num = 14;
			int num2 = 37;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0161;
				case 1:
					A_1.DisplayLegendFieldButtons = true;
					num2 = 43;
					continue;
				case 2:
					A_1.ShowReportFilterFieldButtons = true;
					num2 = 21;
					continue;
				case 3:
					num2 = 7;
					continue;
				case 4:
					if (A_0.LocalName == RecordTableEnumerator.b("㑃⽅㹇╉㡋ō⁏♑㵓㥕㙗⥙", num))
					{
						num2 = 42;
						continue;
					}
					return;
				case 5:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 41;
						continue;
					}
					A_0.Read();
					num2 = 25;
					continue;
				case 6:
					goto IL_01BF;
				case 7:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("⁃㑅❇㩉ᙋ⅍㹏㝑ၓ㝕ⱗ㭙", num)))
					{
						goto IL_0319;
					}
					num2 = 17;
					continue;
				}
				case 8:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 31;
						continue;
					}
					goto IL_0161;
				}
				case 9:
					goto IL_01BF;
				case 10:
					goto IL_01BF;
				case 11:
					num2 = 0;
					continue;
				case 12:
					goto IL_01BF;
				case 13:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 19;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0319;
					default:
						if (false)
						{
						}
						num2 = 5;
						continue;
					}
					break;
				case 14:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㉃❅⑇", num)))
					{
						num2 = 2;
						continue;
					}
					goto IL_01BF;
				case 15:
					num2 = 29;
					continue;
				case 16:
					if (A_0.LocalName != RecordTableEnumerator.b("㑃⽅㹇╉㡋ō⁏♑㵓㥕㙗⥙", num))
					{
						num2 = 22;
						continue;
					}
					A_0.Read();
					num2 = 10;
					continue;
				case 17:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㉃❅⑇", num)))
					{
						num2 = 36;
						continue;
					}
					goto IL_01BF;
				case 18:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("⁃㑅❇㩉ᙋ⅍㹏㝑\u1753㝕ⱗ㽙㭛ㅝ\u125fୡţᕥ", num)))
					{
						num2 = 3;
						continue;
					}
					num2 = 23;
					continue;
				}
				case 19:
					num2 = 4;
					continue;
				case 20:
					goto IL_0251;
				case 21:
					goto IL_01BF;
				case 22:
					goto IL_01A6;
				case 23:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㉃❅⑇", num)))
					{
						num2 = 35;
						continue;
					}
					goto IL_01BF;
				case 24:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㉃❅⑇", num)))
					{
						num2 = 40;
						continue;
					}
					goto IL_01BF;
				case 25:
					goto IL_01BF;
				case 26:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㉃❅⑇", num)))
					{
						num2 = 1;
						continue;
					}
					goto IL_01BF;
				case 27:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("⁃㑅❇㩉ᙋ⅍㹏㝑❓Uㅗ⥙㕛㱝\u0c5fݡ", num)))
					{
						num2 = 11;
						continue;
					}
					num2 = 24;
					continue;
				}
				case 28:
					goto IL_04B6;
				case 29:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("⁃㑅❇㩉ᙋ⅍㹏㝑ቓ㽕㑗⹙㥛ⱝ", num)))
					{
						num2 = 38;
						continue;
					}
					num2 = 14;
					continue;
				}
				case 30:
					goto IL_01BF;
				case 31:
					num2 = 18;
					continue;
				case 32:
					goto IL_00DD;
				case 33:
					num2 = 27;
					continue;
				case 34:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("⁃㑅❇㩉ᙋ⅍㹏㝑ݓ㍕⩗㍙㥛ⵝ", num)))
					{
						num2 = 33;
						continue;
					}
					num2 = 26;
					continue;
				}
				case 35:
					A_1.DisplayAxisFieldButtons = true;
					num2 = 9;
					continue;
				case 36:
					A_1.DisplayValueFieldButtons = true;
					num2 = 6;
					continue;
				case 38:
					num2 = 34;
					continue;
				case 39:
					if (A_1 == null)
					{
						num2 = 28;
						continue;
					}
					num2 = 16;
					continue;
				case 40:
					A_1.DisplayEntireFieldButtons = true;
					num2 = 12;
					continue;
				case 41:
					num2 = 8;
					continue;
				case 42:
					A_0.Read();
					num2 = 20;
					continue;
				case 43:
					goto IL_01BF;
				}
				if (A_0 == null)
				{
					num2 = 32;
					continue;
				}
				num2 = 39;
				continue;
				IL_0161:
				A_0.Read();
				num2 = 30;
				continue;
				IL_01BF:
				if (true)
				{
				}
				num2 = 13;
				continue;
				IL_0319:
				num2 = 15;
			}
			IL_00DD:
			throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
			IL_01A6:
			throw new XmlException(RecordTableEnumerator.b("ᅃ⡅ⵇ㉉㱋⭍㍏♑ㅓ㉕硗⹙㵛㥝䁟ౡգ\u0b65൧", num));
			IL_0251:
			return;
			IL_04B6:
			throw new ArgumentNullException(RecordTableEnumerator.b("❃⹅⥇㡉㡋", num));
		}

		// Token: 0x06001F0B RID: 7947 RVA: 0x00107AFC File Offset: 0x00106AFC
		private void ᜃ(XmlReader A_0, XlsChart A_1, RelationsCollection A_2)
		{
			int num = 15;
			int num2 = 6;
			for (;;)
			{
				string localName;
				switch (num2)
				{
				case 0:
					goto IL_0149;
				case 1:
				{
					if (!(localName == RecordTableEnumerator.b("㕄♆⹈⹊L⹎⍐㑒㱔㥖⩘", num)))
					{
						num2 = 8;
						continue;
					}
					IPageSetupBase pageSetup;
					spr\u1A61 spr_u1A;
					spr\u2306.ᜀ(A_0, pageSetup, spr_u1A);
					num2 = 12;
					continue;
				}
				case 2:
					if (A_0.IsEmptyElement)
					{
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DA;
					default:
						if (false)
						{
						}
						num2 = 15;
						continue;
					}
					break;
				case 3:
					goto IL_0149;
				case 4:
					goto IL_0149;
				case 5:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 19;
						continue;
					}
					A_0.Skip();
					num2 = 32;
					continue;
				case 7:
					goto IL_0109;
				case 8:
					num2 = 27;
					continue;
				case 9:
					goto IL_0149;
				case 10:
					num2 = 24;
					continue;
				case 11:
					num2 = 20;
					continue;
				case 12:
					goto IL_0149;
				case 13:
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 25;
						continue;
					}
					goto IL_0109;
				case 14:
					goto IL_02AF;
				case 15:
				{
					A_0.Read();
					IPageSetupBase pageSetup = A_1.PageSetup;
					num2 = 33;
					continue;
				}
				case 16:
					A_0.Read();
					num2 = 21;
					continue;
				case 17:
				{
					if (A_0.LocalName != RecordTableEnumerator.b("㕄㕆⁈╊㥌ᱎ㑐❒⅔㹖㝘㱚⹜", num))
					{
						num2 = 14;
						continue;
					}
					spr\u1A61 spr_u1A = new spr\u1A61();
					num2 = 2;
					continue;
				}
				case 18:
					num2 = 7;
					continue;
				case 19:
					num2 = 13;
					continue;
				case 20:
					goto IL_00DA;
				case 21:
					goto IL_021C;
				case 22:
				{
					if (true)
					{
					}
					if (!(localName == RecordTableEnumerator.b("㕄㕆⁈╊㥌N⅐❒㱔㡖㝘⡚", num)))
					{
						num2 = 29;
						continue;
					}
					IPageSetupBase pageSetup;
					spr\u2306.ᜀ(A_0, pageSetup);
					num2 = 9;
					continue;
				}
				case 23:
					goto IL_039D;
				case 24:
				{
					if (!(localName == RecordTableEnumerator.b("ⵄ≆⡈⽊⡌㵎ᝐ㱒㩔⍖㱘⥚", num)))
					{
						num2 = 11;
						continue;
					}
					IPageSetupBase pageSetup;
					spr\u2306.ᜀ(A_0, (XlsPageSetupBase)pageSetup);
					num2 = 31;
					continue;
				}
				case 25:
					num2 = 22;
					continue;
				case 26:
					goto IL_00B5;
				case 27:
				{
					if (!(localName == RecordTableEnumerator.b("㕄♆⹈⹊Ṍ⩎═♒╔", num)))
					{
						num2 = 10;
						continue;
					}
					IPageSetupBase pageSetup;
					spr\u2306.ᜁ(A_0, (XlsPageSetupBase)pageSetup);
					num2 = 0;
					continue;
				}
				case 28:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 16;
						continue;
					}
					num2 = 5;
					continue;
				case 29:
					num2 = 1;
					continue;
				case 30:
					if (A_1 == null)
					{
						num2 = 23;
						continue;
					}
					num2 = 17;
					continue;
				case 31:
					goto IL_0149;
				case 32:
					goto IL_0149;
				case 33:
					goto IL_0149;
				}
				if (A_0 == null)
				{
					num2 = 26;
					continue;
				}
				num2 = 30;
				continue;
				IL_00DA:
				if (!(localName == RecordTableEnumerator.b("⥄≆⹈⩊⹌㙎ᕐ⅒㑔⁖じ㕚㩜\u175e❠", num)))
				{
					num2 = 18;
					continue;
				}
				spr\u2306.ᜀ(A_0, A_1, A_2);
				num2 = 3;
				continue;
				IL_0109:
				A_0.Skip();
				num2 = 4;
				continue;
				IL_0149:
				num2 = 28;
			}
			IL_00B5:
			throw new ArgumentNullException(RecordTableEnumerator.b("㝄≆⡈⽊⡌㵎", num));
			IL_021C:
			return;
			IL_02AF:
			throw new XmlException();
			IL_039D:
			throw new ArgumentNullException(RecordTableEnumerator.b("♄⽆⡈㥊㥌", num));
		}

		// Token: 0x06001F0C RID: 7948 RVA: 0x00107EFC File Offset: 0x00106EFC
		private void ᜄ(XmlReader A_0, XlsChart A_1)
		{
			int num = 0;
			int num2 = 13;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 6;
						continue;
					}
					num2 = 7;
					continue;
				case 1:
					goto IL_0167;
				case 2:
					if (A_0.LocalName != RecordTableEnumerator.b("䘵儷䰹医䨽ጿⵁㅃ㑅⭇⽉", num))
					{
						num2 = 16;
						continue;
					}
					A_0.Read();
					num2 = 17;
					continue;
				case 3:
					goto IL_007F;
				case 4:
					goto IL_0167;
				case 5:
					if (A_1 == null)
					{
						num2 = 14;
						continue;
					}
					num2 = 2;
					continue;
				case 6:
					goto IL_018A;
				case 7:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 15;
						continue;
					}
					A_0.Skip();
					num2 = 4;
					continue;
				case 8:
					goto IL_0167;
				case 9:
				{
					string text;
					if (text != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_0167;
				}
				case 10:
				{
					string localName;
					if (localName == RecordTableEnumerator.b("堵夷圹夻", num))
					{
						goto IL_0223;
					}
					goto IL_00FC;
				}
				case 11:
					A_1.DisplayEntireFieldButtons = false;
					A_1.DisplayAxisFieldButtons = false;
					A_1.DisplayLegendFieldButtons = false;
					A_1.ShowReportFilterFieldButtons = false;
					A_1.DisplayValueFieldButtons = false;
					num2 = 1;
					continue;
				case 12:
				{
					string text = A_0.ReadElementContentAsString();
					A_1.PivotTable = this.ᜀ(A_1.Workbook, text);
					A_1.PreservedPivotSource = text;
					num2 = 9;
					continue;
				}
				case 14:
					goto IL_012B;
				case 15:
					num2 = 18;
					continue;
				case 16:
					goto IL_01E7;
				case 17:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0223;
					default:
						if (false)
						{
						}
						goto IL_0167;
					}
					break;
				case 18:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 19;
						continue;
					}
					goto IL_00FC;
				}
				case 19:
					num2 = 10;
					continue;
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 5;
				continue;
				IL_00FC:
				A_0.Skip();
				num2 = 8;
				continue;
				IL_0167:
				num2 = 0;
				continue;
				IL_0223:
				num2 = 12;
			}
			IL_007F:
			throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷嬹堻嬽㈿", num));
			IL_012B:
			throw new ArgumentNullException(RecordTableEnumerator.b("唵倷嬹主䨽", num));
			IL_018A:
			A_0.Read();
			return;
			IL_01E7:
			throw new XmlException(RecordTableEnumerator.b("挵嘷弹䐻丽┿⅁ぃ⍅ⱇ橉㑋⍍㱏牑⁓㝕㽗", num));
		}

		// Token: 0x06001F0D RID: 7949 RVA: 0x001081A0 File Offset: 0x001071A0
		private PivotTable ᜀ(IWorkbook A_0, string A_1)
		{
			switch (0)
			{
			default:
			{
				string text;
				int num3;
				for (;;)
				{
					IL_004D:
					if (true)
					{
					}
					int num = A_1.LastIndexOf('!');
					int num2 = 2;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_004D;
						}
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							goto IL_00B1;
						case 1:
							goto IL_0074;
						case 2:
							if (num < 0)
							{
								num2 = 1;
								continue;
							}
							text = A_1.Substring(num + 1);
							A_1 = A_1.Substring(0, num);
							num3 = A_1.IndexOf(']');
							num2 = 3;
							continue;
						case 3:
							if (num3 < 0)
							{
								num2 = 0;
								continue;
							}
							goto IL_00B5;
						}
						break;
					}
				}
				IL_0074:
				return null;
				IL_00B1:
				return null;
				IL_00B5:
				string text2 = A_1.Substring(num3 + 1);
				return (PivotTable)A_0.Worksheets[text2].PivotTables[text];
			}
			}
		}

		// Token: 0x06001F0E RID: 7950 RVA: 0x00108288 File Offset: 0x00107288
		private void ᜂ(XmlReader A_0, XlsChart A_1, RelationsCollection A_2)
		{
			int num = 1;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			A_0.MoveToAttribute(RecordTableEnumerator.b("帶崸", num), RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㩔❖㱘㕚╜㉞ൠբ\u0a64ᕦѨ੪ᥬᱮ彰ᱲݴၶ噸ᑺ᭼\u197e\ue880\ue082\ue084쎆\ue688\ue88a\uf88c\ue28e\uf490ﶒ\ue194뢖ꮘꮚ궜ꦞ躠톢삤쮦좨\udfaa쒬삮\udfb0삲\uddb4\udeb6즸좺", num));
			string value = A_0.Value;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			sprᦨ sprᦨ = A_2[value];
			A_1.DataHolder.ᜀ(A_1, sprᦨ, dictionary);
		}

		// Token: 0x06001F0F RID: 7951 RVA: 0x00108314 File Offset: 0x00107314
		private void ᜁ(XmlReader A_0, XlsChart A_1, RelationsCollection A_2)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				int num2 = 7;
				spr\u2272 spr_u;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_01CA;
					case 1:
						goto IL_01CA;
					case 2:
					{
						if (A_0.LocalName != RecordTableEnumerator.b("⩈⍊ⱌ㵎═", num))
						{
							num2 = 20;
							continue;
						}
						if (true)
						{
						}
						A_0.Read();
						sprᡟ sprᡟ = A_1.DataHolder;
						sprវ sprវ = sprᡟ.ᜋ();
						spr_u = null;
						num2 = 19;
						continue;
					}
					case 3:
						goto IL_00BA;
					case 4:
						num2 = 11;
						continue;
					case 5:
						if (A_1 == null)
						{
							num2 = 21;
							continue;
						}
						num2 = 2;
						continue;
					case 6:
						goto IL_01CA;
					case 8:
						goto IL_01CA;
					case 9:
						goto IL_01EF;
					case 10:
						goto IL_044E;
					case 11:
					{
						string localName;
						if ((localName = A_0.LocalName) == null)
						{
							goto IL_01B6;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_044E;
						default:
							if (false)
							{
							}
							num2 = 17;
							continue;
						}
						break;
					}
					case 12:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 9;
							continue;
						}
						num2 = 14;
						continue;
					case 13:
						goto IL_01B6;
					case 14:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 4;
							continue;
						}
						A_0.Skip();
						num2 = 1;
						continue;
					case 15:
					{
						int num3;
						switch (num3)
						{
						case 0:
							spr_u = this.ᜂ(A_0, A_1);
							num2 = 26;
							continue;
						case 1:
						{
							sprវ sprវ;
							this.ᜂ(A_0, A_1, A_2, sprវ.\u1718());
							num2 = 10;
							continue;
						}
						case 2:
							A_1.HasLegend = true;
							this.ᜀ(A_0, A_1.Legend, A_1, A_2);
							num2 = 8;
							continue;
						case 3:
						{
							sprវ sprវ;
							this.ᜀ(A_0, A_1.Floor, sprវ, A_2);
							num2 = 28;
							continue;
						}
						case 4:
						{
							sprវ sprវ;
							this.ᜀ(A_0, A_1.Walls, sprវ, A_2);
							num2 = 25;
							continue;
						}
						case 5:
						{
							sprវ sprវ;
							this.ᜀ(A_0, A_1.Walls, sprវ, A_2);
							num2 = 23;
							continue;
						}
						case 6:
						{
							sprᮟ sprᮟ = A_1.ChartTitleArea as sprᮟ;
							spr\u1AA0.ᜀ(this.ᜁ);
							sprវ sprវ;
							spr\u1AA0.ᜀ(A_0, sprᮟ, sprវ, A_2, new float?(18f));
							num2 = 0;
							continue;
						}
						case 7:
							this.ᜃ(A_0, A_1);
							num2 = 24;
							continue;
						default:
							num2 = 30;
							continue;
						}
						break;
					}
					case 16:
					{
						string localName;
						int num3;
						if (spr\u22D2.\u1737.TryGetValue(localName, out num3))
						{
							num2 = 18;
							continue;
						}
						goto IL_01B6;
					}
					case 17:
						num2 = 27;
						continue;
					case 18:
						num2 = 15;
						continue;
					case 19:
						goto IL_01CA;
					case 20:
						goto IL_028D;
					case 21:
						goto IL_0471;
					case 22:
						spr\u22D2.\u1737 = new Dictionary<string, int>(8)
						{
							{
								RecordTableEnumerator.b("㽈≊⡌㡎扐\u1752", num),
								0
							},
							{
								RecordTableEnumerator.b("㥈❊≌㭎ၐ⅒ご㙖", num),
								1
							},
							{
								RecordTableEnumerator.b("╈⹊⩌⩎㽐㝒", num),
								2
							},
							{
								RecordTableEnumerator.b("⽈❊≌⁎⍐", num),
								3
							},
							{
								RecordTableEnumerator.b("㩈≊⥌⩎\u0650㉒㥔㭖", num),
								4
							},
							{
								RecordTableEnumerator.b("⭈⩊⹌\u244e\u0650㉒㥔㭖", num),
								5
							},
							{
								RecordTableEnumerator.b("㵈≊㥌⍎㑐", num),
								6
							},
							{
								RecordTableEnumerator.b("㥈≊㭌⁎═ᕒ㡔⍖⩘", num),
								7
							}
						};
						num2 = 29;
						continue;
					case 23:
						goto IL_01CA;
					case 24:
						goto IL_01CA;
					case 25:
						goto IL_01CA;
					case 26:
						goto IL_01CA;
					case 27:
						if (spr\u22D2.\u1737 == null)
						{
							num2 = 22;
							continue;
						}
						goto IL_033B;
					case 28:
						goto IL_01CA;
					case 29:
						goto IL_033B;
					case 30:
						num2 = 13;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 3;
						continue;
					}
					num2 = 5;
					continue;
					IL_01B6:
					A_0.Skip();
					num2 = 6;
					continue;
					IL_01CA:
					num2 = 12;
					continue;
					IL_033B:
					num2 = 16;
					continue;
					IL_044E:
					goto IL_01CA;
				}
				IL_00BA:
				throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊ⱌ⭎㑐⅒", num));
				IL_01EF:
				A_0.Read();
				this.ᜀ(A_1, spr_u);
				return;
				IL_028D:
				throw new XmlException(RecordTableEnumerator.b("᱈╊⡌㝎⅐㙒㙔⍖㱘㽚絜❞ౠར䕤፦ࡨ౪䍬", num));
				IL_0471:
				throw new ArgumentNullException(RecordTableEnumerator.b("⩈⍊ⱌ㵎═", num));
			}
			}
		}

		// Token: 0x06001F10 RID: 7952 RVA: 0x0010880C File Offset: 0x0010780C
		private void ᜃ(XmlReader A_0, XlsChart A_1)
		{
			int num = 12;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0040;
					default:
						if (false)
						{
						}
						if (A_1 == null)
						{
							num2 = 1;
							continue;
						}
						goto IL_00A1;
					}
					break;
				case 1:
					goto IL_008B;
				case 3:
					goto IL_003E;
				}
				if (A_0 == null)
				{
					num2 = 3;
				}
				else
				{
					num2 = 0;
				}
			}
			IL_003E:
			throw new ArgumentNullException(RecordTableEnumerator.b("ぁ⅃❅ⱇ⽉㹋", num));
			IL_0040:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("⅁ⱃ❅㩇㹉", num));
			IL_008B:
			goto IL_0040;
			IL_00A1:
			A_1.PivotFormatsStream = ShapeParser.ReadNodeAsStream(A_0);
		}

		// Token: 0x06001F11 RID: 7953 RVA: 0x001088C8 File Offset: 0x001078C8
		private void ᜀ(XlsChart A_0, spr\u2272 A_1)
		{
			int num = 17;
			int num2 = 4;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_0107;
				case 1:
					A_0.Elevation = (int)A_1.ᜃ();
					num2 = 0;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_011F;
					default:
						if (false)
						{
						}
						if (!A_1.ᜂ())
						{
							num2 = 1;
							continue;
						}
						goto IL_0107;
					}
					break;
				case 3:
					if (!spr\u2272.ᜁ(A_1, null))
					{
						num2 = 11;
						continue;
					}
					return;
				case 5:
					if (A_0.Series.Count == 0)
					{
						num2 = 8;
						continue;
					}
					num2 = 2;
					continue;
				case 6:
					goto IL_00EE;
				case 7:
					if (!A_1.ᜆ())
					{
						num2 = 10;
						continue;
					}
					goto IL_0172;
				case 8:
					goto IL_0170;
				case 9:
					goto IL_005C;
				case 10:
					A_0.Rotation = (int)A_1.ᜌ();
					num2 = 6;
					continue;
				case 11:
					num2 = 5;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 9;
					continue;
				}
				num2 = 3;
				continue;
				IL_011F:
				num2 = 7;
				continue;
				IL_0107:
				A_0.AutoScaling = A_1.ᜉ();
				A_0.HeightPercent = (int)A_1.ᜀ();
				goto IL_011F;
			}
			IL_005C:
			throw new ArgumentNullException(RecordTableEnumerator.b("⑆ⅈ⩊㽌㭎", num));
			IL_00EE:
			goto IL_0172;
			IL_0170:
			return;
			IL_0172:
			A_0.DepthPercent = (int)A_1.ᜈ();
			A_0.RightAngleAxes = A_1.ᜊ();
			A_0.Perspective = (int)A_1.ᜅ();
		}

		// Token: 0x06001F12 RID: 7954 RVA: 0x00108A6C File Offset: 0x00107A6C
		private void ᜀ(XmlReader A_0, IChartLegend A_1, XlsChart A_2, RelationsCollection A_3)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				int num2 = 10;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_023B;
					case 1:
						goto IL_019A;
					case 2:
						goto IL_023B;
					case 3:
						goto IL_00BA;
					case 4:
					{
						if (A_0.LocalName != RecordTableEnumerator.b("唸帺娼娾⽀❂", num))
						{
							num2 = 23;
							continue;
						}
						bool isEmptyElement = A_0.IsEmptyElement;
						A_0.Read();
						spr\u2306 spr_u = A_2.ParentWorkbook.DataHolder.\u1718();
						A_1.TextArea.FontName = RecordTableEnumerator.b("稸娺儼嘾⍀ㅂⱄ", num);
						num2 = 15;
						continue;
					}
					case 5:
						if (true)
						{
						}
						if (spr\u22D2.\u1738 == null)
						{
							num2 = 25;
							continue;
						}
						goto IL_019A;
					case 6:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 30;
							continue;
						}
						A_0.Skip();
						num2 = 28;
						continue;
					case 7:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 12;
							continue;
						}
						goto IL_0227;
					}
					case 8:
					{
						int num3;
						switch (num3)
						{
						case 0:
						{
							string text = spr\u1AA0.ᜄ(A_0);
							A_1.Position = (LegendPositionType)((XLSXLegendPosition)Enum.Parse(typeof(XLSXLegendPosition), text, false));
							num2 = 24;
							continue;
						}
						case 1:
						{
							spr\u2306 spr_u;
							this.ᜀ(A_0, A_1, spr_u);
							num2 = 0;
							continue;
						}
						case 2:
						{
							sprᮟ sprᮟ = A_1.TextArea as sprᮟ;
							spr\u2306 spr_u;
							this.ᜀ(A_0, sprᮟ, spr_u);
							num2 = 27;
							continue;
						}
						case 3:
						{
							IChartFrameFormat frameFormat = (A_1 as XlsChartLegend).FrameFormat;
							spr\u1A7B spr_u1A7B = new spr\u1A7B(frameFormat.Border as XlsChartBorder, frameFormat.Interior as XlsChartInterior, frameFormat.Fill as spr\u1C26, frameFormat.Shadow, frameFormat.Format3D);
							sprវ sprវ = A_2.ParentWorkbook.DataHolder;
							spr\u1AA0.ᜀ(A_0, spr_u1A7B, sprវ, A_3);
							num2 = 17;
							continue;
						}
						case 4:
						{
							Stream stream = ShapeParser.ReadNodeAsStream(A_0);
							(A_1 as XlsChartLegend).LayoutStream = stream;
							num2 = 2;
							continue;
						}
						case 5:
							A_1.IncludeInLayout = !spr\u1AA0.ᜃ(A_0);
							num2 = 9;
							continue;
						default:
							num2 = 19;
							continue;
						}
						break;
					}
					case 9:
						goto IL_023B;
					case 11:
						goto IL_023B;
					case 12:
						num2 = 5;
						continue;
					case 13:
						num2 = 8;
						continue;
					case 14:
						goto IL_0260;
					case 15:
					{
						bool isEmptyElement;
						if (!isEmptyElement)
						{
							num2 = 21;
							continue;
						}
						goto IL_0507;
					}
					case 16:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 14;
							continue;
						}
						num2 = 6;
						continue;
					case 17:
						goto IL_023B;
					case 18:
					{
						string localName;
						int num3;
						if (spr\u22D2.\u1738.TryGetValue(localName, out num3))
						{
							num2 = 13;
							continue;
						}
						goto IL_0227;
					}
					case 19:
						num2 = 29;
						continue;
					case 20:
						goto IL_0492;
					case 21:
						num2 = 26;
						continue;
					case 22:
						if (A_1 == null)
						{
							num2 = 20;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0195;
						default:
							if (false)
							{
							}
							num2 = 4;
							continue;
						}
						break;
					case 23:
						goto IL_0300;
					case 24:
						goto IL_023B;
					case 25:
						spr\u22D2.\u1738 = new Dictionary<string, int>(6)
						{
							{
								RecordTableEnumerator.b("唸帺娼娾⽀❂ᕄ⡆㩈", num),
								0
							},
							{
								RecordTableEnumerator.b("唸帺娼娾⽀❂D⥆㵈㥊㑌", num),
								1
							},
							{
								RecordTableEnumerator.b("䴸䌺洼䴾", num),
								2
							},
							{
								RecordTableEnumerator.b("䨸䬺洼䴾", num),
								3
							},
							{
								RecordTableEnumerator.b("唸娺䐼倾㑀㝂", num),
								4
							},
							{
								RecordTableEnumerator.b("嘸䴺堼䴾ⵀ≂㱄", num),
								5
							}
						};
						num2 = 1;
						continue;
					case 26:
						goto IL_023B;
					case 27:
						goto IL_023B;
					case 28:
						goto IL_0195;
					case 29:
						goto IL_0227;
					case 30:
						num2 = 7;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 3;
						continue;
					}
					num2 = 22;
					continue;
					IL_019A:
					num2 = 18;
					continue;
					IL_0227:
					A_0.Skip();
					num2 = 11;
					continue;
					IL_023B:
					num2 = 16;
					continue;
					IL_0195:
					goto IL_023B;
				}
				IL_00BA:
				throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
				IL_0260:
				goto IL_0507;
				IL_0300:
				throw new XmlException(RecordTableEnumerator.b("永唺堼䜾ㅀ♂♄㍆ⱈ⽊浌㝎㱐㽒畔⍖㡘㱚獜", num));
				IL_0492:
				throw new ArgumentNullException(RecordTableEnumerator.b("唸帺娼娾⽀❂", num));
				IL_0507:
				A_0.Read();
				return;
			}
			}
		}

		// Token: 0x06001F13 RID: 7955 RVA: 0x00108F88 File Offset: 0x00107F88
		private void ᜀ(XmlReader A_0, IChartLegend A_1, spr\u2306 A_2)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num2 = 3;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_0232;
					case 1:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 18;
							continue;
						}
						A_0.Skip();
						num2 = 5;
						continue;
					case 2:
						goto IL_0232;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02EF;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 4:
						if (A_1 == null)
						{
							num2 = 13;
							continue;
						}
						num2 = 21;
						continue;
					case 5:
						goto IL_0232;
					case 6:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 23;
							continue;
						}
						num2 = 1;
						continue;
					case 7:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("\u243f❁⡃⍅㱇⽉", num)))
						{
							num2 = 14;
							continue;
						}
						goto IL_02EF;
					}
					case 8:
						num2 = 17;
						continue;
					case 9:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("㐿㩁ᑃ㑅", num)))
						{
							num2 = 22;
							continue;
						}
						sprᮟ sprᮟ = A_1.LegendEntries[num3].TextArea as sprᮟ;
						this.ᜀ(A_0, sprᮟ, A_2);
						num2 = 0;
						continue;
					}
					case 10:
						goto IL_0232;
					case 11:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_014E;
					}
					case 12:
						goto IL_00B8;
					case 13:
						goto IL_0192;
					case 14:
						num2 = 9;
						continue;
					case 15:
						goto IL_0232;
					case 16:
						num2 = 7;
						continue;
					case 17:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("⤿♁㱃", num)))
						{
							num2 = 16;
							continue;
						}
						string text = spr\u1AA0.ᜄ(A_0);
						num3 = int.Parse(text);
						num2 = 24;
						continue;
					}
					case 18:
						num2 = 11;
						continue;
					case 19:
						goto IL_014E;
					case 20:
						goto IL_0149;
					case 21:
						if (A_0.LocalName != RecordTableEnumerator.b("ⰿ❁⍃⍅♇⹉\u094b⁍\u244f⁑ⵓ", num))
						{
							num2 = 20;
							continue;
						}
						A_0.Read();
						num3 = 0;
						num2 = 10;
						continue;
					case 22:
						num2 = 19;
						continue;
					case 23:
						goto IL_0257;
					case 24:
						goto IL_0232;
					}
					if (A_0 == null)
					{
						num2 = 12;
						continue;
					}
					num2 = 4;
					continue;
					IL_014E:
					A_0.Skip();
					if (true)
					{
					}
					num2 = 15;
					continue;
					IL_0232:
					num2 = 6;
					continue;
					IL_02EF:
					bool flag = spr\u1AA0.ᜃ(A_0);
					A_1.LegendEntries[num3].IsDeleted = flag;
					num2 = 2;
				}
				IL_00B8:
				throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
				IL_0149:
				throw new XmlException(RecordTableEnumerator.b("ᔿⱁ⅃㹅㡇⽉⽋㩍㕏㙑瑓⹕㕗㙙籛⩝şա䩣", num));
				IL_0192:
				throw new ArgumentNullException(RecordTableEnumerator.b("ⰿ❁⍃⍅♇⹉", num));
				IL_0257:
				A_0.Read();
				return;
			}
			}
		}

		// Token: 0x06001F14 RID: 7956 RVA: 0x001092EC File Offset: 0x001082EC
		private spr\u2272 ᜂ(XmlReader A_0, XlsChart A_1)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				int num2 = 21;
				spr\u2272 spr_u;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (A_1 == null)
						{
							num2 = 16;
							continue;
						}
						num2 = 20;
						continue;
					case 1:
						goto IL_01E7;
					case 2:
						goto IL_01E7;
					case 3:
						goto IL_0179;
					case 4:
						goto IL_01E7;
					case 5:
						goto IL_00AF;
					case 6:
						num2 = 28;
						continue;
					case 7:
						goto IL_020C;
					case 8:
						num2 = 15;
						continue;
					case 9:
						goto IL_01E7;
					case 10:
						goto IL_01E7;
					case 11:
						goto IL_01E7;
					case 12:
						num2 = 18;
						continue;
					case 13:
						goto IL_01F3;
					case 14:
					{
						int num3;
						switch (num3)
						{
						case 0:
						{
							string text = spr\u1AA0.ᜄ(A_0);
							spr_u.ᜀ(short.Parse(text));
							num2 = 9;
							continue;
						}
						case 1:
						{
							spr_u.ᜁ(false);
							string text2 = spr\u1AA0.ᜄ(A_0);
							spr_u.ᜃ(ushort.Parse(text2));
							num2 = 27;
							continue;
						}
						case 2:
						{
							string text3 = spr\u1AA0.ᜄ(A_0);
							spr_u.ᜄ(ushort.Parse(text3));
							num2 = 1;
							continue;
						}
						case 3:
						{
							string text4 = spr\u1AA0.ᜄ(A_0);
							spr_u.ᜁ(ushort.Parse(text4));
							num2 = 23;
							continue;
						}
						case 4:
						{
							string text5 = spr\u1AA0.ᜄ(A_0);
							spr_u.ᜀ(XmlConvert.ToBoolean(text5));
							num2 = 11;
							continue;
						}
						case 5:
						{
							string text6 = spr\u1AA0.ᜄ(A_0);
							spr_u.ᜀ((ushort)(int.Parse(text6) / 2));
							num2 = 2;
							continue;
						}
						default:
							num2 = 8;
							continue;
						}
						break;
					}
					case 15:
						goto IL_01D3;
					case 16:
						goto IL_0466;
					case 17:
					{
						int num3;
						string localName;
						if (spr\u22D2.\u1739.TryGetValue(localName, out num3))
						{
							num2 = 25;
							continue;
						}
						goto IL_01D3;
					}
					case 18:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_01D3;
					}
					case 19:
						if (A_0.NodeType != XmlNodeType.Element)
						{
							A_0.Skip();
							num2 = 4;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01F3;
						default:
							if (false)
							{
							}
							num2 = 12;
							continue;
						}
						break;
					case 20:
						if (A_0.LocalName != RecordTableEnumerator.b("伸刺堼䠾牀\u0742", num))
						{
							num2 = 22;
							continue;
						}
						A_0.Read();
						spr_u = (spr\u2272)spr\u175E.ᜀ(TBIFFRecord.Chart3D);
						num2 = 24;
						continue;
					case 22:
						goto IL_028E;
					case 23:
						goto IL_01E7;
					case 24:
						goto IL_01E7;
					case 25:
						num2 = 14;
						continue;
					case 26:
						spr\u22D2.\u1739 = new Dictionary<string, int>(6)
						{
							{
								RecordTableEnumerator.b("䬸吺䤼朾", num),
								0
							},
							{
								RecordTableEnumerator.b("儸欺堼䴾≀♂⭄㍆", num),
								1
							},
							{
								RecordTableEnumerator.b("䬸吺䤼显", num),
								2
							},
							{
								RecordTableEnumerator.b("崸帺䴼䬾⥀ፂ⁄㕆⩈⹊⍌㭎", num),
								3
							},
							{
								RecordTableEnumerator.b("䬸稺匼堾@㭂", num),
								4
							},
							{
								RecordTableEnumerator.b("䤸帺似䰾ㅀ♂♄㍆⁈㵊⡌", num),
								5
							}
						};
						num2 = 3;
						continue;
					case 27:
						goto IL_01E7;
					case 28:
						if (spr\u22D2.\u1739 == null)
						{
							num2 = 26;
							continue;
						}
						goto IL_0179;
					}
					if (A_0 == null)
					{
						num2 = 5;
						continue;
					}
					num2 = 0;
					continue;
					IL_0179:
					num2 = 17;
					continue;
					IL_01D3:
					A_0.Skip();
					num2 = 10;
					continue;
					IL_01E7:
					num2 = 13;
					continue;
					IL_01F3:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 7;
					}
					else
					{
						num2 = 19;
					}
				}
				IL_00AF:
				throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
				IL_020C:
				A_0.Read();
				return spr_u;
				IL_028E:
				throw new XmlException(RecordTableEnumerator.b("永唺堼䜾ㅀ♂♄㍆ⱈ⽊浌㝎㱐㽒畔⍖㡘㱚獜", num));
				IL_0466:
				if (true)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("娸区尼䴾㕀", num));
			}
			}
		}

		// Token: 0x06001F15 RID: 7957 RVA: 0x00109774 File Offset: 0x00108774
		private void ᜆ(XmlReader A_0, XlsChartSerie A_1, RelationsCollection A_2)
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				int num2 = 4;
				IChartErrorBars chartErrorBars;
				for (;;)
				{
					string text2;
					object[] array;
					spr\u237B spr_u237B;
					switch (num2)
					{
					case 0:
						if (!((spr\u237B)chartErrorBars).ᜎ())
						{
							num2 = 39;
							continue;
						}
						goto IL_0182;
					case 1:
						num2 = 5;
						continue;
					case 2:
						spr\u22D2.\u173A = new Dictionary<string, int>(8)
						{
							{
								RecordTableEnumerator.b("帺似䴾Հ⩂㝄", num),
								0
							},
							{
								RecordTableEnumerator.b("帺似䴾\u0340≂㝄ፆえ㭊⡌", num),
								1
							},
							{
								RecordTableEnumerator.b("帺似䴾ᝀ≂⥄ፆえ㭊⡌", num),
								2
							},
							{
								RecordTableEnumerator.b("唺刼稾⽀❂ل♆㥈", num),
								3
							},
							{
								RecordTableEnumerator.b("䬺儼䨾㉀", num),
								4
							},
							{
								RecordTableEnumerator.b("嘺吼儾㑀あ", num),
								5
							},
							{
								RecordTableEnumerator.b("䴺尼匾", num),
								6
							},
							{
								RecordTableEnumerator.b("䠺䴼漾㍀", num),
								7
							}
						};
						num2 = 29;
						continue;
					case 3:
						goto IL_0292;
					case 5:
					{
						int num3;
						switch (num3)
						{
						case 0:
						{
							string text = spr\u1AA0.ᜄ(A_0);
							num2 = 40;
							continue;
						}
						case 1:
							text2 = spr\u1AA0.ᜄ(A_0);
							num2 = 31;
							continue;
						case 2:
						{
							string text3 = spr\u1AA0.ᜄ(A_0);
							XLSXErrorBarType xlsxerrorBarType = (XLSXErrorBarType)Enum.Parse(typeof(XLSXErrorBarType), text3, false);
							chartErrorBars.Type = (ErrorBarType)xlsxerrorBarType;
							num2 = 3;
							continue;
						}
						case 3:
							chartErrorBars.HasCap = !spr\u1AA0.ᜃ(A_0);
							num2 = 10;
							continue;
						case 4:
						{
							XlsWorkbook xlsWorkbook;
							IXLSRange ixlsrange = this.ᜀ(A_0, xlsWorkbook, out array, chartErrorBars);
							num2 = 23;
							continue;
						}
						case 5:
						{
							XlsWorkbook xlsWorkbook;
							IXLSRange ixlsrange2 = this.ᜀ(A_0, xlsWorkbook, out array, chartErrorBars);
							num2 = 0;
							continue;
						}
						case 6:
							chartErrorBars.NumberValue = spr\u1AA0.ᜁ(A_0);
							num2 = 14;
							continue;
						case 7:
						{
							spr\u1A7B spr_u1A7B = new spr\u1A7B(chartErrorBars.Border as XlsChartBorder, null, null, chartErrorBars.Shadow as ChartShadow, chartErrorBars.Chart3DOptions as Format3D);
							sprវ sprវ;
							spr\u1AA0.ᜀ(A_0, spr_u1A7B, sprវ, A_2);
							num2 = 37;
							continue;
						}
						default:
							num2 = 17;
							continue;
						}
						break;
					}
					case 6:
						goto IL_0292;
					case 7:
						goto IL_0608;
					case 8:
						goto IL_00F8;
					case 9:
						num2 = 38;
						continue;
					case 10:
						goto IL_0292;
					case 11:
						goto IL_0210;
					case 12:
						goto IL_0636;
					case 13:
						A_1.HasErrorBarsY = true;
						chartErrorBars = A_1.ErrorBarsY;
						num2 = 7;
						continue;
					case 14:
						goto IL_0292;
					case 15:
						goto IL_02B7;
					case 16:
					{
						IXLSRange ixlsrange;
						chartErrorBars.PlusRange = ixlsrange;
						num2 = 42;
						continue;
					}
					case 17:
						num2 = 11;
						continue;
					case 18:
						if (A_1 == null)
						{
							num2 = 19;
							continue;
						}
						num2 = 21;
						continue;
					case 19:
						goto IL_0606;
					case 20:
						goto IL_0292;
					case 21:
					{
						if (A_0.LocalName != RecordTableEnumerator.b("帺似䴾\u0340≂㝄㑆", num))
						{
							num2 = 27;
							continue;
						}
						A_0.Read();
						chartErrorBars = null;
						XlsWorkbook xlsWorkbook = A_1.ParentBook;
						sprវ sprវ = xlsWorkbook.DataHolder;
						array = null;
						spr_u237B = null;
						num2 = 6;
						continue;
					}
					case 22:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_0210;
					}
					case 23:
						if (!((spr\u237B)chartErrorBars).ᜎ())
						{
							num2 = 16;
							continue;
						}
						goto IL_0472;
					case 24:
						A_1.HasErrorBarsX = true;
						chartErrorBars = A_1.ErrorBarsX;
						num2 = 25;
						continue;
					case 25:
						goto IL_0636;
					case 26:
						goto IL_0182;
					case 27:
						goto IL_01D1;
					case 28:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 33;
							continue;
						}
						A_0.Skip();
						num2 = 20;
						continue;
					case 29:
						goto IL_04F5;
					case 30:
						goto IL_0292;
					case 31:
						if (chartErrorBars == null)
						{
							num2 = 13;
							continue;
						}
						goto IL_0608;
					case 32:
						goto IL_0292;
					case 33:
						num2 = 22;
						continue;
					case 34:
					{
						int num3;
						string localName;
						if (spr\u22D2.\u173A.TryGetValue(localName, out num3))
						{
							num2 = 1;
							continue;
						}
						goto IL_0210;
					}
					case 35:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 15;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0625;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num2 = 28;
							continue;
						}
						break;
					case 36:
						goto IL_0292;
					case 37:
						goto IL_0292;
					case 38:
						if (spr\u22D2.\u173A == null)
						{
							num2 = 2;
							continue;
						}
						goto IL_04F5;
					case 39:
					{
						IXLSRange ixlsrange2;
						chartErrorBars.MinusRange = ixlsrange2;
						num2 = 26;
						continue;
					}
					case 40:
					{
						string text;
						if (text == RecordTableEnumerator.b("䌺", num))
						{
							num2 = 24;
							continue;
						}
						A_1.HasErrorBarsY = true;
						chartErrorBars = A_1.ErrorBarsY;
						num2 = 12;
						continue;
					}
					case 41:
						goto IL_0292;
					case 42:
						goto IL_0472;
					case 43:
						goto IL_0292;
					}
					if (A_0 == null)
					{
						num2 = 8;
						continue;
					}
					num2 = 18;
					continue;
					IL_0182:
					spr_u237B.ᜀ(array);
					num2 = 41;
					continue;
					IL_0210:
					A_0.Skip();
					num2 = 36;
					continue;
					IL_0292:
					num2 = 35;
					continue;
					IL_0472:
					spr_u237B.ᜁ(array);
					num2 = 32;
					continue;
					IL_04F5:
					num2 = 34;
					continue;
					IL_0625:
					num2 = 30;
					continue;
					IL_0608:
					chartErrorBars.Include = (ErrorBarIncludeType)Enum.Parse(typeof(ErrorBarIncludeType), text2, true);
					goto IL_0625;
					IL_0636:
					spr_u237B = chartErrorBars as spr\u237B;
					num2 = 43;
				}
				IL_00F8:
				throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
				IL_01D1:
				throw new XmlException(RecordTableEnumerator.b("渺匼娾㥀㍂⁄⑆㵈⹊⥌潎⥐㹒㥔睖ⵘ㩚㩜煞", num));
				IL_02B7:
				this.ᜀ(chartErrorBars);
				A_0.Read();
				return;
				IL_0606:
				throw new ArgumentNullException(RecordTableEnumerator.b("䠺堼䴾⡀♂㙄", num));
			}
			}
		}

		// Token: 0x06001F16 RID: 7958 RVA: 0x00109E30 File Offset: 0x00108E30
		private void ᜀ(IChartErrorBars A_0)
		{
			int num = 18;
			int num2 = 12;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_01CB;
				case 1:
					if (A_0.PlusRange != null)
					{
						goto IL_0168;
					}
					goto IL_0124;
				case 2:
					goto IL_0148;
				case 3:
					return;
				case 4:
					if (((spr\u237B)A_0).ᜎ())
					{
						num2 = 11;
						continue;
					}
					goto IL_0101;
				case 5:
					A_0.Include = ((A_0.MinusRange == null) ? ErrorBarIncludeType.Plus : ErrorBarIncludeType.Minus);
					num2 = 2;
					continue;
				case 6:
					if (A_0.MinusRange != null)
					{
						num2 = 9;
						continue;
					}
					goto IL_00E4;
				case 7:
					if (A_0.MinusRange != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_00E4;
				case 8:
					num2 = 6;
					continue;
				case 9:
					goto IL_00E2;
				case 10:
					goto IL_0101;
				case 11:
					num2 = 13;
					continue;
				case 13:
					if (!((spr\u237B)A_0).ᜍ())
					{
						num2 = 10;
						continue;
					}
					return;
				case 14:
					num2 = 1;
					continue;
				case 15:
					num2 = 7;
					continue;
				case 16:
					if (A_0.MinusRange == null)
					{
						num2 = 14;
						continue;
					}
					goto IL_01CB;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0168:
					num2 = 0;
					continue;
				}
				if (false)
				{
				}
				if (A_0.Type != ErrorBarType.Custom)
				{
					num2 = 3;
					continue;
				}
				num2 = 4;
				continue;
				IL_00E4:
				num2 = 5;
				continue;
				IL_0101:
				num2 = 16;
				continue;
				IL_01CB:
				((spr\u237B)A_0).ᜋ();
				num2 = 15;
			}
			return;
			IL_00E2:
			A_0.Include = ErrorBarIncludeType.Both;
			return;
			IL_0124:
			throw new NotSupportedException(RecordTableEnumerator.b("\u0b47㽉㽋㩍㽏㽑瑓⁕㥗㙙⥛㭝䁟šգࡥ䡧ࡩ५乭\u036f\u1771s噵\u1777ᑹၻݽꁿ\ueb81\ue283ꚅ\ue587\ue389\ue28bﮍ\ue38f늑\ue693\uf795\uf697ﶙ鍊뺝쾟킡蒣횥쒧\udfa9\udfab躭슯펱\udab3통\uddb7骹햻춽\ue0bf뇁ꇃ닅\ue6c7", num));
			IL_0148:
			if (true)
			{
			}
		}

		// Token: 0x06001F17 RID: 7959 RVA: 0x0010A024 File Offset: 0x00109024
		private IXLSRange ᜀ(XmlReader A_0, IWorkbook A_1, out object[] A_2, IChartErrorBars A_3)
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				int num2 = 4;
				string text;
				for (;;)
				{
					bool flag;
					switch (num2)
					{
					case 0:
						goto IL_00E3;
					case 1:
						if (A_0.LocalName == RecordTableEnumerator.b("唺䠼刾ፀ♂⍄", num))
						{
							num2 = 2;
							continue;
						}
						goto IL_02C4;
					case 2:
						text = this.ᜀ(A_0, out A_2);
						num2 = 14;
						continue;
					case 3:
						if (flag)
						{
							num2 = 13;
							continue;
						}
						((spr\u237B)A_3).ᜂ(true);
						num2 = 19;
						continue;
					case 5:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 8;
							continue;
						}
						goto IL_02C4;
					case 6:
						A_0.Read();
						num2 = 21;
						continue;
					case 7:
						goto IL_021E;
					case 8:
						if (true)
						{
						}
						num2 = 1;
						continue;
					case 9:
						if (A_0.LocalName == RecordTableEnumerator.b("唺䠼刾\u0d40⩂ㅄ", num))
						{
							num2 = 20;
							continue;
						}
						goto IL_00E3;
					case 10:
						if (A_0.LocalName == RecordTableEnumerator.b("䬺儼䨾㉀", num))
						{
							num2 = 18;
							continue;
						}
						goto IL_01DC;
					case 11:
						goto IL_0090;
					case 12:
						goto IL_0223;
					case 13:
						((spr\u237B)A_3).ᜄ(true);
						num2 = 12;
						continue;
					case 14:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0145;
						default:
							if (false)
							{
							}
							goto IL_00E3;
						}
						break;
					case 15:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 6;
							continue;
						}
						num2 = 5;
						continue;
					case 16:
						goto IL_00E3;
					case 17:
						goto IL_01DC;
					case 18:
						goto IL_0145;
					case 19:
						goto IL_0223;
					case 20:
						num2 = 3;
						continue;
					case 21:
						if (text != null)
						{
							num2 = 7;
							continue;
						}
						goto IL_02FF;
					}
					if (A_0 == null)
					{
						num2 = 11;
						continue;
					}
					flag = false;
					num2 = 10;
					continue;
					IL_00E3:
					num2 = 15;
					continue;
					IL_0145:
					flag = true;
					num2 = 17;
					continue;
					IL_01DC:
					A_0.Read();
					text = null;
					A_2 = null;
					num2 = 0;
					continue;
					IL_0223:
					string empty = string.Empty;
					A_2 = this.ᜁ(A_0);
					num2 = 16;
					continue;
					IL_02C4:
					num2 = 9;
				}
				IL_0090:
				throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
				IL_021E:
				XlsWorkbook xlsWorkbook = A_1 as XlsWorkbook;
				FormulaUtil formulaUtil = xlsWorkbook.DataHolder.\u1718().ᜀ();
				Ptg[] array = formulaUtil.ᜃ(text);
				sprỜ sprỜ = array[0] as sprỜ;
				return sprỜ.ᜀ(A_1, A_1.Worksheets[0]);
				IL_02FF:
				return null;
			}
			}
		}

		// Token: 0x06001F18 RID: 7960 RVA: 0x0010A334 File Offset: 0x00109334
		private void ᜅ(XmlReader A_0, XlsChartSerie A_1, RelationsCollection A_2)
		{
			int num = 10;
			int num2 = 7;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					if (A_1 == null)
					{
						num2 = 5;
						continue;
					}
					goto IL_00AF;
				case 1:
					goto IL_00AF;
				case 2:
					return;
				case 3:
					goto IL_0061;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0069;
					}
					if (false)
					{
					}
					if (!(A_0.LocalName == RecordTableEnumerator.b("㐿ぁ⅃⡅ⱇ♉╋⁍㕏", num)))
					{
						num2 = 2;
						continue;
					}
					this.ᜄ(A_0, A_1, A_2);
					num2 = 3;
					continue;
				case 5:
					goto IL_00AA;
				case 6:
					goto IL_0061;
				case 8:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 1;
						continue;
					}
					A_0.Read();
					num2 = 6;
					continue;
				case 9:
					goto IL_005C;
				case 10:
					goto IL_0069;
				case 11:
					num2 = 8;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 9;
					continue;
				}
				num2 = 0;
				continue;
				IL_0061:
				num2 = 10;
				continue;
				IL_0069:
				if (A_0.NodeType != XmlNodeType.EndElement)
				{
					num2 = 11;
					continue;
				}
				IL_00AF:
				num2 = 4;
			}
			IL_005C:
			throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
			IL_00AA:
			throw new ArgumentNullException(RecordTableEnumerator.b("㌿❁㙃⽅ⵇ㥉", num));
		}

		// Token: 0x06001F19 RID: 7961 RVA: 0x0010A4B4 File Offset: 0x001094B4
		private void ᜄ(XmlReader A_0, XlsChartSerie A_1, RelationsCollection A_2)
		{
			int num = 6;
			for (;;)
			{
				IL_0009:
				switch (0)
				{
				default:
				{
					int num2 = 14;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							string localName;
							if ((localName = A_0.LocalName) != null)
							{
								num2 = 19;
								continue;
							}
							goto IL_0545;
						}
						case 1:
						{
							int num3;
							switch (num3)
							{
							case 0:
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
									sprᴌ sprᴌ;
									sprᴌ.ᜀ(A_0.ReadElementContentAsString());
									num2 = 3;
									continue;
								}
								}
								break;
							case 1:
							{
								sprᴌ sprᴌ;
								spr\u1A7B spr_u1A7B = new spr\u1A7B(sprᴌ.ᜄ() as XlsChartBorder, null, null, sprᴌ.\u1713() as ChartShadow, sprᴌ.ᜋ() as Format3D);
								sprវ sprវ;
								spr\u1AA0.ᜀ(A_0, spr_u1A7B, sprវ, A_2);
								num2 = 13;
								continue;
							}
							case 2:
							{
								string text = spr\u1AA0.ᜄ(A_0);
								XLSXTrendlineType xlsxtrendlineType = (XLSXTrendlineType)Enum.Parse(typeof(XLSXTrendlineType), text, false);
								sprᴌ sprᴌ;
								sprᴌ.ᜁ((TrendLineType)xlsxtrendlineType);
								num2 = 16;
								continue;
							}
							case 3:
							case 4:
							{
								sprᴌ sprᴌ;
								sprᴌ.ᜂ(spr\u1AA0.ᜂ(A_0));
								num2 = 12;
								continue;
							}
							case 5:
							{
								sprᴌ sprᴌ;
								sprᴌ.ᜂ(spr\u1AA0.ᜁ(A_0));
								num2 = 11;
								continue;
							}
							case 6:
							{
								sprᴌ sprᴌ;
								sprᴌ.ᜁ(spr\u1AA0.ᜁ(A_0));
								num2 = 10;
								continue;
							}
							case 7:
							{
								sprᴌ sprᴌ;
								sprᴌ.ᜃ(spr\u1AA0.ᜁ(A_0));
								num2 = 32;
								continue;
							}
							case 8:
							{
								sprᴌ sprᴌ;
								sprᴌ.ᜁ(spr\u1AA0.ᜃ(A_0));
								num2 = 22;
								continue;
							}
							case 9:
							{
								sprᴌ sprᴌ;
								sprᴌ.ᜅ(spr\u1AA0.ᜃ(A_0));
								num2 = 26;
								continue;
							}
							case 10:
							{
								sprᴌ sprᴌ;
								this.ᜀ(A_0, sprᴌ);
								num2 = 24;
								continue;
							}
							default:
								num2 = 6;
								continue;
							}
							break;
						}
						case 2:
							if (A_1 == null)
							{
								num2 = 20;
								continue;
							}
							num2 = 8;
							continue;
						case 3:
							goto IL_0240;
						case 4:
							goto IL_0240;
						case 5:
							num2 = 0;
							continue;
						case 6:
							num2 = 30;
							continue;
						case 7:
							goto IL_00C2;
						case 8:
						{
							if (A_0.LocalName != RecordTableEnumerator.b("䠻䰽┿ⱁ⁃⩅ⅇ⑉⥋", num))
							{
								num2 = 17;
								continue;
							}
							A_0.Read();
							sprᴌ sprᴌ = A_1.TrendLines.Add() as sprᴌ;
							sprវ sprវ = A_1.ParentBook.DataHolder;
							num2 = 27;
							continue;
						}
						case 9:
							goto IL_0265;
						case 10:
							goto IL_0240;
						case 11:
							goto IL_0240;
						case 12:
							goto IL_0240;
						case 13:
							goto IL_0240;
						case 15:
							if (spr\u22D2.\u173B == null)
							{
								num2 = 28;
								continue;
							}
							goto IL_0485;
						case 16:
							goto IL_0240;
						case 17:
							goto IL_03D0;
						case 18:
							if (A_0.NodeType == XmlNodeType.Element)
							{
								num2 = 5;
								continue;
							}
							A_0.Skip();
							num2 = 21;
							continue;
						case 19:
							num2 = 15;
							continue;
						case 20:
							goto IL_0540;
						case 21:
							goto IL_0240;
						case 22:
							goto IL_0240;
						case 23:
							if (A_0.NodeType == XmlNodeType.EndElement)
							{
								num2 = 9;
								continue;
							}
							num2 = 18;
							continue;
						case 24:
							goto IL_0240;
						case 25:
						{
							string localName;
							int num3;
							if (spr\u22D2.\u173B.TryGetValue(localName, out num3))
							{
								num2 = 29;
								continue;
							}
							goto IL_0545;
						}
						case 26:
							goto IL_0240;
						case 27:
							goto IL_0240;
						case 28:
							spr\u22D2.\u173B = new Dictionary<string, int>(11)
							{
								{
									RecordTableEnumerator.b("刻弽ⴿ❁", num),
									0
								},
								{
									RecordTableEnumerator.b("伻丽ဿぁ", num),
									1
								},
								{
									RecordTableEnumerator.b("䠻䰽┿ⱁ⁃⩅ⅇ⑉⥋ᩍ⥏≑ㅓ", num),
									2
								},
								{
									RecordTableEnumerator.b("医䰽\u243f❁㙃", num),
									3
								},
								{
									RecordTableEnumerator.b("䰻嬽㈿⭁⭃≅", num),
									4
								},
								{
									RecordTableEnumerator.b("娻儽㈿㕁╃㑅ⱇ", num),
									5
								},
								{
									RecordTableEnumerator.b("帻弽⌿⥁㍃❅㩇⹉", num),
									6
								},
								{
									RecordTableEnumerator.b("唻倽㐿❁㙃╅ⵇ㩉㡋", num),
									7
								},
								{
									RecordTableEnumerator.b("堻圽㌿㉁ᙃᕅ㥇㡉", num),
									8
								},
								{
									RecordTableEnumerator.b("堻圽㌿㉁Ń㝅", num),
									9
								},
								{
									RecordTableEnumerator.b("䠻䰽┿ⱁ⁃⩅ⅇ⑉⥋ɍ㉏㹑", num),
									10
								}
							};
							num2 = 31;
							continue;
						case 29:
							if (true)
							{
							}
							num2 = 1;
							continue;
						case 30:
							goto IL_0545;
						case 31:
							goto IL_0485;
						case 32:
							goto IL_0240;
						}
						if (A_0 == null)
						{
							num2 = 7;
							continue;
						}
						num2 = 2;
						continue;
						IL_0240:
						num2 = 23;
						continue;
						IL_0485:
						num2 = 25;
						continue;
						IL_0545:
						A_0.Skip();
						num2 = 4;
					}
					break;
				}
				}
			}
			IL_00C2:
			throw new ArgumentNullException(RecordTableEnumerator.b("主嬽ℿ♁⅃㑅", num));
			IL_0265:
			A_0.Read();
			return;
			IL_03D0:
			throw new XmlException(RecordTableEnumerator.b("椻倽┿㩁㑃⍅⭇㹉⥋⩍灏⩑㥓㩕硗⹙㵛㥝也", num));
			IL_0540:
			throw new ArgumentNullException(RecordTableEnumerator.b("伻嬽㈿⭁⅃㕅", num));
		}

		// Token: 0x06001F1A RID: 7962 RVA: 0x0010AA54 File Offset: 0x00109A54
		private void ᜀ(XmlReader A_0, IChartTrendLine A_1)
		{
			int num = 3;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0110;
				case 1:
					if (A_0.LocalName != RecordTableEnumerator.b("䴸䤺堼儾╀⽂ⱄ⥆ⱈ\u074a⽌⍎", num))
					{
						num2 = 2;
						continue;
					}
					A_0.Read();
					num2 = 9;
					continue;
				case 2:
					goto IL_0166;
				case 4:
					if (A_1 == null)
					{
						num2 = 6;
						continue;
					}
					num2 = 1;
					continue;
				case 5:
					goto IL_0130;
				case 6:
					goto IL_009A;
				case 7:
					goto IL_0110;
				case 8:
					A_0.Skip();
					num2 = 0;
					continue;
				case 9:
					goto IL_0110;
				case 10:
					goto IL_0058;
				case 11:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 8;
						continue;
					}
					A_0.Skip();
					num2 = 7;
					continue;
				case 12:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 5;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0081;
					default:
						if (false)
						{
						}
						num2 = 11;
						continue;
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 10;
					continue;
				}
				IL_0081:
				num2 = 4;
				continue;
				IL_0110:
				num2 = 12;
			}
			IL_0058:
			throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
			IL_009A:
			throw new ArgumentNullException(RecordTableEnumerator.b("䴸䤺堼儾╀⽂ⱄ⥆ⱈ", num));
			IL_0130:
			A_0.Read();
			return;
			IL_0166:
			if (true)
			{
			}
			throw new XmlException(RecordTableEnumerator.b("永唺堼䜾ㅀ♂♄㍆ⱈ⽊浌㝎㱐㽒畔⍖㡘㱚獜", num));
		}

		// Token: 0x06001F1B RID: 7963 RVA: 0x0010AC00 File Offset: 0x00109C00
		private void ᜀ(XmlReader A_0, IChartWallOrFloor A_1, sprវ A_2, RelationsCollection A_3)
		{
			int num = 16;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!A_0.IsEmptyElement)
					{
						num2 = 6;
						continue;
					}
					goto IL_02C6;
				case 1:
					num2 = 3;
					continue;
				case 2:
					goto IL_0162;
				case 3:
					goto IL_0127;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02C1;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 7;
							continue;
						}
						A_0.Skip();
						num2 = 20;
						continue;
					}
					break;
				case 6:
					A_0.Read();
					num2 = 9;
					continue;
				case 7:
					num2 = 19;
					continue;
				case 8:
					goto IL_0153;
				case 9:
					goto IL_0162;
				case 10:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("㉅⁇⍉⽋╍㹏㝑❓╕", num)))
					{
						num2 = 1;
						continue;
					}
					string text = spr\u1AA0.ᜄ(A_0);
					((XlsChartWallOrFloor)A_1).Thickness = int.Parse(text);
					num2 = 12;
					continue;
				}
				case 11:
					goto IL_0162;
				case 12:
					goto IL_0162;
				case 13:
					goto IL_007F;
				case 14:
					goto IL_0185;
				case 15:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 14;
						continue;
					}
					num2 = 4;
					continue;
				case 16:
					num2 = 18;
					continue;
				case 17:
					if (A_1 == null)
					{
						num2 = 8;
						continue;
					}
					((XlsChartWallOrFloor)A_1).HasShapeProperties = false;
					num2 = 0;
					continue;
				case 18:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("㕅㡇ᩉ㹋", num)))
					{
						num2 = 21;
						continue;
					}
					((XlsChartWallOrFloor)A_1).HasShapeProperties = true;
					spr\u1772 spr_u = new spr\u1A7B(A_1.LineProperties, A_1.Interior as XlsChartInterior, A_1.Fill as spr\u1C26, A_1.Shadow, A_1.Format3D);
					spr\u1AA0.ᜀ(A_0, spr_u, A_2, A_3);
					num2 = 11;
					continue;
				}
				case 19:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 16;
						continue;
					}
					goto IL_0127;
				}
				case 20:
					goto IL_0162;
				case 21:
					goto IL_02C1;
				}
				if (A_0 == null)
				{
					num2 = 13;
					continue;
				}
				num2 = 17;
				continue;
				IL_0127:
				A_0.Skip();
				num2 = 2;
				continue;
				IL_0162:
				num2 = 15;
				continue;
				IL_02C1:
				num2 = 10;
			}
			IL_007F:
			throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⭉⡋⭍≏", num));
			IL_0153:
			throw new ArgumentNullException(RecordTableEnumerator.b("㕅㵇㡉⩋⽍㍏㝑", num));
			IL_0185:
			IL_02C6:
			A_0.Read();
		}

		// Token: 0x06001F1C RID: 7964 RVA: 0x0010AEDC File Offset: 0x00109EDC
		private void ᜂ(XmlReader A_0, XlsChart A_1, RelationsCollection A_2, spr\u2306 A_3)
		{
			int num = 5;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_006A;
				case 1:
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					num2 = 0;
					continue;
				case 2:
					goto IL_00F1;
				case 4:
					goto IL_008D;
				case 5:
					goto IL_0060;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_006A:
					if (!(A_0.LocalName != RecordTableEnumerator.b("䬺儼倾㕀ɂ㝄≆⡈", num)))
					{
						goto IL_00F3;
					}
					num2 = 4;
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					if (A_0 == null)
					{
						num2 = 5;
					}
					else
					{
						num2 = 1;
					}
					break;
				}
			}
			IL_0060:
			throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
			IL_008D:
			throw new XmlException(RecordTableEnumerator.b("渺匼娾㥀㍂⁄⑆㵈⹊⥌潎⥐㹒㥔睖ⵘ㩚㩜", num));
			IL_00F1:
			throw new ArgumentNullException(RecordTableEnumerator.b("堺唼帾㍀㝂", num));
			IL_00F3:
			Stream stream = ShapeParser.ReadNodeAsStream(A_0);
			stream.Position = 0L;
			A_0 = UtilityMethods.ᜀ(stream);
			A_0.Read();
			this.ᜀ(A_0, A_1, A_2, A_3);
			stream.Position = 0L;
			A_0 = UtilityMethods.ᜀ(stream);
			A_0.Read();
			this.ᜁ(A_0, A_1, A_2, A_3);
		}

		// Token: 0x06001F1D RID: 7965 RVA: 0x0010B028 File Offset: 0x0010A028
		private void ᜁ(XmlReader A_0, XlsChart A_1, RelationsCollection A_2, spr\u2306 A_3)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				Dictionary<int, int> dictionary;
				for (;;)
				{
					IChartFrameFormat chartFrameFormat = A_1.PlotArea;
					sprវ sprវ = A_1.DataHolder.ᜋ();
					dictionary = new Dictionary<int, int>();
					int num2 = 21;
					for (;;)
					{
						bool flag;
						bool flag2;
						switch (num2)
						{
						case 0:
							num2 = 24;
							continue;
						case 1:
							goto IL_0716;
						case 2:
							goto IL_0716;
						case 3:
							num2 = 39;
							continue;
						case 4:
							num2 = 8;
							continue;
						case 5:
							num2 = 41;
							continue;
						case 6:
							spr\u22D2.\u173C = new Dictionary<string, int>(20)
							{
								{
									RecordTableEnumerator.b("唸娺䐼倾㑀㝂", num),
									0
								},
								{
									RecordTableEnumerator.b("崸漺尼崾ⵀ♂", num),
									1
								},
								{
									RecordTableEnumerator.b("䨸䬺洼䴾", num),
									2
								},
								{
									RecordTableEnumerator.b("嬸娺似簾⥀≂㝄㍆", num),
									3
								},
								{
									RecordTableEnumerator.b("嬸娺似\u0c3eՀBⵄ♆㭈㽊", num),
									4
								},
								{
									RecordTableEnumerator.b("堸䤺堼帾ɀ⭂⑄㕆㵈", num),
									5
								},
								{
									RecordTableEnumerator.b("堸䤺堼帾牀\u0742ل⽆⡈㥊㥌", num),
									6
								},
								{
									RecordTableEnumerator.b("唸刺匼娾ɀ⭂⑄㕆㵈", num),
									7
								},
								{
									RecordTableEnumerator.b("唸刺匼娾牀\u0742ل⽆⡈㥊㥌", num),
									8
								},
								{
									RecordTableEnumerator.b("嬸为弼崾ⵀ♂ل⽆⡈㥊㥌", num),
									9
								},
								{
									RecordTableEnumerator.b("嬸为弼崾ⵀ♂癄\u0346", num),
									10
								},
								{
									RecordTableEnumerator.b("䨸为似夾\u2040⁂⁄цⅈ⩊㽌㭎", num),
									11
								},
								{
									RecordTableEnumerator.b("䨸为似夾\u2040⁂⁄瑆\u0d48ࡊ╌⹎⍐❒", num),
									12
								},
								{
									RecordTableEnumerator.b("䬸娺夼帾㍀Bⵄ♆㭈㽊", num),
									13
								},
								{
									RecordTableEnumerator.b("䨸堺尼䬾㕀♂㝄цⅈ⩊㽌㭎", num),
									14
								},
								{
									RecordTableEnumerator.b("䤸刺堼簾⥀≂㝄㍆", num),
									15
								},
								{
									RecordTableEnumerator.b("䤸刺堼\u0c3eՀBⵄ♆㭈㽊", num),
									16
								},
								{
									RecordTableEnumerator.b("崸吺䠼堾⥀ⵂい㍆\u0a48⍊ⱌ㵎═", num),
									17
								},
								{
									RecordTableEnumerator.b("嘸崺洼嘾⑀Bⵄ♆㭈㽊", num),
									18
								},
								{
									RecordTableEnumerator.b("䨸伺刼尾⩀Bⵄ♆㭈㽊", num),
									19
								}
							};
							num2 = 20;
							continue;
						case 7:
							num2 = 22;
							continue;
						case 8:
							if (spr\u22D2.\u173C == null)
							{
								num2 = 6;
								continue;
							}
							goto IL_04D4;
						case 9:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0462;
							default:
								if (false)
								{
								}
								num2 = 29;
								continue;
							}
							break;
						case 10:
							if (A_0.NodeType == XmlNodeType.Element)
							{
								num2 = 3;
								continue;
							}
							A_0.Skip();
							num2 = 23;
							continue;
						case 11:
							goto IL_0716;
						case 12:
							goto IL_0716;
						case 13:
							goto IL_0716;
						case 14:
							goto IL_0716;
						case 15:
							goto IL_0716;
						case 16:
							goto IL_0716;
						case 17:
							goto IL_045D;
						case 18:
							if (A_0.NodeType != XmlNodeType.EndElement)
							{
								num2 = 7;
								continue;
							}
							goto IL_0755;
						case 19:
							goto IL_0716;
						case 20:
							goto IL_04D4;
						case 21:
							if (A_1.PlotArea == null)
							{
								num2 = 9;
								continue;
							}
							num2 = 27;
							continue;
						case 22:
							if (A_0.NodeType == XmlNodeType.None)
							{
								num2 = 17;
								continue;
							}
							num2 = 10;
							continue;
						case 23:
							goto IL_0716;
						case 24:
						{
							int num3;
							switch (num3)
							{
							case 0:
								A_1.InnerPlotArea.LayoutStream = ShapeParser.ReadNodeAsStream(A_0);
								num2 = 19;
								continue;
							case 1:
								this.ᜀ(A_0, A_1);
								num2 = 33;
								continue;
							case 2:
							{
								A_1.HasPlotArea = true;
								chartFrameFormat = A_1.PlotArea;
								A_1.PlotArea.IsBorderCornersRound = flag;
								spr\u1A7B spr_u1A7B = new spr\u1A7B(chartFrameFormat.Border as XlsChartBorder, chartFrameFormat.Interior as XlsChartInterior, chartFrameFormat.Fill as spr\u1C26, chartFrameFormat.Shadow, chartFrameFormat.Format3D);
								spr\u1AA0.ᜀ(A_0, spr_u1A7B, sprវ, A_2);
								num2 = 12;
								continue;
							}
							case 3:
								goto IL_0462;
							case 4:
								this.ᜈ(A_0, A_1, A_2, dictionary);
								num2 = 14;
								continue;
							case 5:
								this.ᜆ(A_0, A_1, A_2, dictionary);
								num2 = 11;
								continue;
							case 6:
								this.ᜇ(A_0, A_1, A_2, dictionary);
								num2 = 35;
								continue;
							case 7:
								this.ᜃ(A_0, A_1, A_2, dictionary, A_3);
								num2 = 34;
								continue;
							case 8:
								this.ᜄ(A_0, A_1, A_2, dictionary, A_3);
								num2 = 16;
								continue;
							case 9:
							case 10:
								this.ᜅ(A_0, A_1, A_2, dictionary);
								num2 = 1;
								continue;
							case 11:
								this.ᜄ(A_0, A_1, A_2, dictionary);
								num2 = 28;
								continue;
							case 12:
								this.ᜄ(A_0, A_1, A_2, dictionary);
								num2 = 32;
								continue;
							case 13:
								this.ᜂ(A_0, A_1, A_2, dictionary, A_3);
								num2 = 31;
								continue;
							case 14:
								this.ᜁ(A_0, A_1, A_2, dictionary, A_3);
								num2 = 15;
								continue;
							case 15:
								this.ᜃ(A_0, A_1, A_2, dictionary);
								num2 = 25;
								continue;
							case 16:
								this.ᜂ(A_0, A_1, A_2, dictionary);
								num2 = 30;
								continue;
							case 17:
								if (true)
								{
								}
								this.ᜀ(A_0, A_1, A_2, dictionary);
								num2 = 38;
								continue;
							case 18:
								this.ᜁ(A_0, A_1, A_2, dictionary);
								num2 = 37;
								continue;
							case 19:
								this.ᜀ(A_0, A_1, A_2, dictionary, A_3);
								num2 = 2;
								continue;
							default:
								num2 = 5;
								continue;
							}
							break;
						}
						case 25:
							goto IL_0716;
						case 26:
							goto IL_0716;
						case 27:
							flag2 = A_1.PlotArea.IsBorderCornersRound;
							goto IL_0696;
						case 28:
							goto IL_0716;
						case 29:
							flag2 = false;
							goto IL_0696;
						case 30:
							goto IL_0716;
						case 31:
							goto IL_0716;
						case 32:
							goto IL_0716;
						case 33:
							goto IL_0716;
						case 34:
							goto IL_0716;
						case 35:
							goto IL_0716;
						case 36:
							goto IL_0716;
						case 37:
							goto IL_0716;
						case 38:
							goto IL_0716;
						case 39:
						{
							string localName;
							if ((localName = A_0.LocalName) != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0517;
						}
						case 40:
						{
							int num3;
							string localName;
							if (spr\u22D2.\u173C.TryGetValue(localName, out num3))
							{
								num2 = 0;
								continue;
							}
							goto IL_0517;
						}
						case 41:
							goto IL_0517;
						}
						break;
						IL_0462:
						this.ᜉ(A_0, A_1, A_2, dictionary);
						num2 = 36;
						continue;
						IL_04D4:
						num2 = 40;
						continue;
						IL_0517:
						A_0.Skip();
						num2 = 26;
						continue;
						IL_0696:
						flag = flag2;
						A_1.HasPlotArea = false;
						num2 = 13;
						continue;
						IL_0716:
						num2 = 18;
					}
				}
				IL_045D:
				IL_0755:
				XlsChartSeries xlsChartSeries = A_1.Series;
				xlsChartSeries.ᜀ(dictionary);
				return;
			}
			}
		}

		// Token: 0x06001F1E RID: 7966 RVA: 0x0010B79C File Offset: 0x0010A79C
		private void ᜀ(XmlReader A_0, XlsChart A_1, RelationsCollection A_2, spr\u2306 A_3)
		{
			int num = 6;
			switch (0)
			{
			default:
				for (;;)
				{
					sprῐ sprῐ = new sprῐ(this.ᜁ);
					IChartFrameFormat plotArea = A_1.PlotArea;
					A_1.DataHolder.ᜋ();
					new Dictionary<int, int>();
					int num2 = 0;
					ExcelChartType excelChartType = A_1.ChartType;
					int num3 = 21;
					for (;;)
					{
						XlsChartSeriesAxis xlsChartSeriesAxis;
						IChartCategoryAxis chartCategoryAxis;
						IChartValueAxis chartValueAxis;
						IChartCategoryAxis chartCategoryAxis2;
						switch (num3)
						{
						case 0:
							if (xlsChartSeriesAxis == null)
							{
								num3 = 26;
								continue;
							}
							goto IL_00FA;
						case 1:
							return;
						case 2:
							goto IL_042C;
						case 3:
							goto IL_00FA;
						case 4:
							if (A_0.NodeType == XmlNodeType.Element)
							{
								num3 = 8;
								continue;
							}
							A_0.Skip();
							num3 = 9;
							continue;
						case 5:
							num3 = 13;
							continue;
						case 6:
							num3 = 10;
							continue;
						case 7:
							chartCategoryAxis = A_1.SecondaryCategoryAxis;
							goto IL_0295;
						case 8:
							num3 = 27;
							continue;
						case 9:
							goto IL_042C;
						case 10:
							chartValueAxis = A_1.SecondaryValueAxis;
							goto IL_035A;
						case 11:
							num3 = 7;
							continue;
						case 12:
							if (true)
							{
							}
							goto IL_03EA;
						case 13:
							chartCategoryAxis2 = A_1.SecondaryCategoryAxis;
							goto IL_0513;
						case 14:
							goto IL_042C;
						case 15:
							if (A_0.NodeType != XmlNodeType.EndElement)
							{
								num3 = 4;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0372;
							default:
								if (false)
								{
								}
								num3 = 1;
								continue;
							}
							break;
						case 16:
							num3 = 19;
							continue;
						case 17:
							spr\u22D2.\u173D = new Dictionary<string, int>(6)
							{
								{
									RecordTableEnumerator.b("䨻弽ⰿ\u0341㱃", num),
									0
								},
								{
									RecordTableEnumerator.b("伻嬽㈿\u0341㱃", num),
									1
								},
								{
									RecordTableEnumerator.b("弻弽㐿\u0341㱃", num),
									2
								},
								{
									RecordTableEnumerator.b("堻弽㐿❁Ճ㹅", num),
									3
								},
								{
									RecordTableEnumerator.b("帻䬽∿⁁⡃⍅\u0b47≉ⵋ㱍\u244f", num),
									4
								},
								{
									RecordTableEnumerator.b("伻崽ℿ㙁ぃ⍅㩇\u0949\u244b⽍≏♑", num),
									5
								}
							};
							num3 = 37;
							continue;
						case 18:
						{
							int num4;
							switch (num4)
							{
							case 0:
							{
								bool flag = num2 <= 1;
								A_1.CreateNecessaryAxes(flag);
								num3 = 30;
								continue;
							}
							case 1:
								A_1.CreateNecessaryAxes(true);
								xlsChartSeriesAxis = (XlsChartSeriesAxis)A_1.PrimarySerieAxis;
								num3 = 0;
								continue;
							case 2:
							{
								bool flag = num2 <= 1;
								A_1.CreateNecessaryAxes(flag);
								num3 = 28;
								continue;
							}
							case 3:
							{
								bool flag = num2 <= 1;
								A_1.CreateNecessaryAxes(flag);
								num3 = 22;
								continue;
							}
							case 4:
								excelChartType = ExcelChartType.Bubble;
								A_0.Skip();
								num3 = 34;
								continue;
							case 5:
								excelChartType = ExcelChartType.ScatterMarkers;
								A_0.Skip();
								num3 = 20;
								continue;
							default:
								num3 = 32;
								continue;
							}
							break;
						}
						case 19:
							if (spr\u22D2.\u173D == null)
							{
								num3 = 17;
								continue;
							}
							goto IL_01B6;
						case 20:
							goto IL_042C;
						case 21:
							goto IL_042C;
						case 22:
						{
							bool flag;
							if (!flag)
							{
								num3 = 11;
								continue;
							}
							num3 = 29;
							continue;
						}
						case 23:
							goto IL_042C;
						case 24:
							goto IL_042C;
						case 25:
						{
							int num4;
							string localName;
							if (spr\u22D2.\u173D.TryGetValue(localName, out num4))
							{
								num3 = 36;
								continue;
							}
							goto IL_03EA;
						}
						case 26:
							xlsChartSeriesAxis = A_1.ᜦ();
							num3 = 3;
							continue;
						case 27:
						{
							string localName;
							if ((localName = A_0.LocalName) != null)
							{
								num3 = 16;
								continue;
							}
							goto IL_03EA;
						}
						case 28:
							if (num2 > 1)
							{
								num3 = 5;
								continue;
							}
							num3 = 35;
							continue;
						case 29:
							chartCategoryAxis = A_1.PrimaryCategoryAxis;
							goto IL_0295;
						case 30:
						{
							bool flag;
							if (!flag)
							{
								num3 = 6;
								continue;
							}
							num3 = 31;
							continue;
						}
						case 31:
							chartValueAxis = A_1.PrimaryValueAxis;
							goto IL_035A;
						case 32:
							num3 = 12;
							continue;
						case 33:
							goto IL_042C;
						case 34:
							goto IL_042C;
						case 35:
							chartCategoryAxis2 = A_1.PrimaryCategoryAxis;
							goto IL_0513;
						case 36:
							num3 = 18;
							continue;
						case 37:
							goto IL_01B6;
						}
						break;
						IL_00FA:
						sprῐ.ᜀ(A_0, xlsChartSeriesAxis, A_2, excelChartType, A_3);
						num3 = 33;
						continue;
						IL_01B6:
						num3 = 25;
						continue;
						IL_0295:
						XlsChartCategoryAxis xlsChartCategoryAxis = (XlsChartCategoryAxis)chartCategoryAxis;
						sprῐ.ᜁ(A_0, xlsChartCategoryAxis, A_2, excelChartType, A_3);
						num2++;
						num3 = 2;
						continue;
						IL_0372:
						num3 = 14;
						continue;
						IL_035A:
						XlsChartValueAxis xlsChartValueAxis = (XlsChartValueAxis)chartValueAxis;
						sprῐ.ᜀ(A_0, xlsChartValueAxis, A_2, excelChartType, A_3);
						num2++;
						goto IL_0372;
						IL_03EA:
						A_0.Skip();
						num3 = 23;
						continue;
						IL_042C:
						num3 = 15;
						continue;
						IL_0513:
						XlsChartCategoryAxis xlsChartCategoryAxis2 = (XlsChartCategoryAxis)chartCategoryAxis2;
						sprῐ.ᜀ(A_0, xlsChartCategoryAxis2, A_2, excelChartType, A_3);
						num2++;
						num3 = 24;
					}
				}
				return;
			}
		}

		// Token: 0x06001F1F RID: 7967 RVA: 0x0010BCE8 File Offset: 0x0010ACE8
		private void ᜉ(XmlReader A_0, XlsChart A_1, RelationsCollection A_2, Dictionary<int, int> A_3)
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				int num2 = 14;
				for (;;)
				{
					bool flag;
					IChartFormat chartFormat;
					IChartFormat chartFormat2;
					switch (num2)
					{
					case 0:
					{
						int? num3;
						if (num3.GetValueOrDefault() == 100)
						{
							num2 = 34;
							continue;
						}
						num2 = 35;
						continue;
					}
					case 1:
					{
						IChartSerie chartSerie;
						if (chartSerie != null)
						{
							num2 = 39;
							continue;
						}
						goto IL_00EB;
					}
					case 2:
					{
						if (A_0.LocalName != RecordTableEnumerator.b("❄♆㭈ࡊ╌⹎⍐❒", num))
						{
							num2 = 30;
							continue;
						}
						A_0.Read();
						List<XlsChartSerie> list = new List<XlsChartSerie>();
						string text = null;
						IChartSerie chartSerie = this.ᜀ(A_0, A_1, A_2, false, list, out text);
						int? num4 = null;
						int? num5 = null;
						num2 = 27;
						continue;
					}
					case 3:
						num2 = 11;
						continue;
					case 4:
						goto IL_0344;
					case 5:
						num2 = 1;
						continue;
					case 6:
					{
						int? num3;
						flag = num3 != null;
						goto IL_04F3;
					}
					case 7:
					{
						int? num5 = new int?(-65436);
						num2 = 12;
						continue;
					}
					case 8:
						goto IL_0248;
					case 9:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("⑄㽆H⽊", num)))
						{
							num2 = 32;
							continue;
						}
						List<XlsChartSerie> list;
						this.ᜀ(A_0, list, A_3);
						num2 = 10;
						continue;
					}
					case 10:
						goto IL_0344;
					case 11:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("≄♆㥈\u1c4a\u244c⭎═㭒", num)))
						{
							num2 = 15;
							continue;
						}
						string text2 = spr\u1AA0.ᜄ(A_0);
						int? num4 = new int?(int.Parse(text2));
						num2 = 21;
						continue;
					}
					case 12:
						goto IL_0344;
					case 13:
						goto IL_04D2;
					case 15:
						num2 = 33;
						continue;
					case 16:
						chartFormat = null;
						goto IL_0203;
					case 17:
					{
						IChartSerie chartSerie;
						if (chartSerie == null)
						{
							num2 = 19;
							continue;
						}
						num2 = 40;
						continue;
					}
					case 18:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 28;
							continue;
						}
						num2 = 25;
						continue;
					case 19:
						if (true)
						{
						}
						num2 = 16;
						continue;
					case 20:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_04AF;
						default:
						{
							if (false)
							{
							}
							string localName;
							if ((localName = A_0.LocalName) != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_0192;
						}
						}
						break;
					case 21:
						goto IL_0344;
					case 22:
					{
						int? num5;
						chartFormat2.Overlap = num5.Value;
						num2 = 8;
						continue;
					}
					case 23:
						if (A_1 == null)
						{
							num2 = 13;
							continue;
						}
						num2 = 2;
						continue;
					case 24:
					{
						int? num4;
						chartFormat2.GapWidth = num4.Value;
						num2 = 37;
						continue;
					}
					case 25:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 5;
							continue;
						}
						goto IL_00EB;
					case 26:
						goto IL_00E6;
					case 27:
						goto IL_0344;
					case 28:
						num2 = 17;
						continue;
					case 29:
					{
						int? num5;
						if (num5 != null)
						{
							num2 = 22;
							continue;
						}
						goto IL_052F;
					}
					case 30:
						goto IL_018D;
					case 31:
					{
						int? num4;
						if (num4 != null)
						{
							num2 = 24;
							continue;
						}
						goto IL_0509;
					}
					case 32:
						num2 = 36;
						continue;
					case 33:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("⩄ㅆⱈ㥊⅌⹎⅐", num)))
						{
							num2 = 38;
							continue;
						}
						string text3 = spr\u1AA0.ᜄ(A_0);
						int? num5 = new int?(int.Parse(text3));
						int? num3 = num5;
						num2 = 0;
						continue;
					}
					case 34:
						goto IL_04AF;
					case 35:
						flag = false;
						goto IL_04F3;
					case 36:
						goto IL_0192;
					case 37:
						goto IL_0509;
					case 38:
						num2 = 9;
						continue;
					case 39:
						num2 = 20;
						continue;
					case 40:
					{
						IChartSerie chartSerie;
						chartFormat = chartSerie.Format.Options;
						goto IL_0203;
					}
					case 41:
						goto IL_0344;
					}
					if (A_0 == null)
					{
						num2 = 26;
						continue;
					}
					num2 = 23;
					continue;
					IL_00EB:
					A_0.Skip();
					num2 = 4;
					continue;
					IL_0192:
					A_0.Skip();
					num2 = 41;
					continue;
					IL_0203:
					chartFormat2 = chartFormat;
					num2 = 31;
					continue;
					IL_0344:
					num2 = 18;
					continue;
					IL_04F3:
					if (flag)
					{
						num2 = 7;
						continue;
					}
					goto IL_0344;
					IL_04AF:
					num2 = 6;
					continue;
					IL_0509:
					num2 = 29;
				}
				IL_00E6:
				throw new ArgumentNullException(RecordTableEnumerator.b("㝄≆⡈⽊⡌㵎", num));
				IL_018D:
				throw new XmlException(RecordTableEnumerator.b("၄⥆ⱈ㍊㵌⩎㉐❒ご㍖祘⍚ぜ㍞䅠ᝢѤf䝨", num));
				IL_0248:
				goto IL_052F;
				IL_04D2:
				throw new ArgumentNullException(RecordTableEnumerator.b("♄⽆⡈㥊㥌", num));
				IL_052F:
				A_0.Read();
				return;
			}
			}
		}

		// Token: 0x06001F20 RID: 7968 RVA: 0x0010C22C File Offset: 0x0010B22C
		private bool ᜀ(XmlReader A_0, List<XlsChartSerie> A_1, Dictionary<int, int> A_2)
		{
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				int num;
				int num2;
				int num3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_008E:
					XlsChartSerie xlsChartSerie = A_1[num];
					int index = xlsChartSerie.Index;
					A_2[index] = num2;
					num++;
					num3 = 9;
					break;
				}
				default:
					if (false)
					{
					}
					goto IL_0063;
				}
				int count;
				bool flag2;
				for (;;)
				{
					IL_0034:
					bool flag;
					switch (num3)
					{
					case 0:
						num3 = 3;
						continue;
					case 1:
					{
						int axisId;
						if (num2 != axisId)
						{
							num3 = 0;
							continue;
						}
						num3 = 4;
						continue;
					}
					case 2:
						if (count > 0)
						{
							num3 = 6;
							continue;
						}
						goto IL_0179;
					case 3:
					{
						int axisId2;
						flag = num2 != axisId2;
						goto IL_0167;
					}
					case 4:
						flag = false;
						goto IL_0167;
					case 5:
						goto IL_014F;
					case 6:
					{
						XlsChartSerie xlsChartSerie2 = A_1[0];
						XlsChart parentChart = xlsChartSerie2.ParentChart;
						int axisId = (parentChart.PrimaryValueAxis as XlsChartAxis).AxisId;
						int axisId2 = (parentChart.PrimaryCategoryAxis as XlsChartAxis).AxisId;
						num3 = 1;
						continue;
					}
					case 7:
						goto IL_012F;
					case 8:
						if (num >= count)
						{
							num3 = 5;
							continue;
						}
						goto IL_008E;
					case 9:
						goto IL_012F;
					}
					goto IL_0063;
					IL_012F:
					num3 = 8;
					continue;
					IL_0167:
					flag2 = flag;
					num = 0;
					num3 = 7;
				}
				IL_014F:
				IL_0179:
				A_1.Clear();
				return flag2;
				IL_0063:
				num2 = spr\u1AA0.ᜂ(A_0);
				count = A_1.Count;
				flag2 = false;
				num3 = 2;
				goto IL_0034;
			}
			}
		}

		// Token: 0x06001F21 RID: 7969 RVA: 0x0010C3BC File Offset: 0x0010B3BC
		private void ᜈ(XmlReader A_0, XlsChart A_1, RelationsCollection A_2, Dictionary<int, int> A_3)
		{
			int num = 6;
			switch (0)
			{
			default:
			{
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("嬻弽〿ف⅃㙅㱇≉", num)))
						{
							num2 = 24;
							continue;
						}
						A_1.GapDepth = spr\u1AA0.ᜂ(A_0);
						num2 = 32;
						continue;
					}
					case 1:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("嬻弽〿ᕁⵃ≅㱇≉", num)))
						{
							num2 = 25;
							continue;
						}
						string text = spr\u1AA0.ᜄ(A_0);
						int? num3 = new int?(int.Parse(text));
						num2 = 10;
						continue;
					}
					case 2:
					{
						int? num3;
						if (num3 != null)
						{
							num2 = 34;
							continue;
						}
						goto IL_0479;
					}
					case 3:
						if (A_1 == null)
						{
							num2 = 28;
							continue;
						}
						num2 = 13;
						continue;
					case 5:
						goto IL_0332;
					case 6:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("伻嘽ℿ㉁⅃", num)))
						{
							num2 = 22;
							continue;
						}
						XlsChartSerie xlsChartSerie;
						this.ᜄ(A_0, xlsChartSerie);
						num2 = 29;
						continue;
					}
					case 7:
						goto IL_0220;
					case 8:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 9;
							continue;
						}
						goto IL_0137;
					case 9:
						if (true)
						{
						}
						num2 = 23;
						continue;
					case 10:
						goto IL_0220;
					case 11:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("崻䘽\u093f♁", num)))
						{
							num2 = 33;
							continue;
						}
						List<XlsChartSerie> list;
						this.ᜀ(A_0, list, A_3);
						num2 = 30;
						continue;
					}
					case 12:
						num2 = 2;
						continue;
					case 13:
					{
						if (A_0.LocalName != RecordTableEnumerator.b("帻弽㈿煁CՅ⁇⭉㹋㩍", num))
						{
							num2 = 26;
							continue;
						}
						A_0.Read();
						List<XlsChartSerie> list = new List<XlsChartSerie>();
						string text2 = null;
						XlsChartSerie xlsChartSerie = this.ᜀ(A_0, A_1, A_2, true, list, out text2);
						int? num3 = null;
						num2 = 15;
						continue;
					}
					case 14:
						num2 = 1;
						continue;
					case 15:
					{
						string text2;
						if (text2 != null)
						{
							num2 = 19;
							continue;
						}
						goto IL_0220;
					}
					case 16:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 14;
							continue;
						}
						goto IL_0332;
					}
					case 17:
						num2 = 16;
						continue;
					case 18:
						goto IL_0271;
					case 19:
					{
						XlsChartSerie xlsChartSerie;
						string text2;
						this.ᜀ(text2, xlsChartSerie);
						num2 = 20;
						continue;
					}
					case 20:
						goto IL_0220;
					case 21:
						goto IL_0220;
					case 22:
						num2 = 11;
						continue;
					case 23:
					{
						XlsChartSerie xlsChartSerie;
						if (xlsChartSerie != null)
						{
							num2 = 17;
							continue;
						}
						goto IL_0137;
					}
					case 24:
						num2 = 6;
						continue;
					case 25:
						num2 = 0;
						continue;
					case 26:
						goto IL_02FC;
					case 27:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 12;
							continue;
						}
						num2 = 8;
						continue;
					case 28:
						goto IL_0405;
					case 29:
						goto IL_0220;
					case 30:
						goto IL_0220;
					case 31:
						goto IL_00CA;
					case 32:
						goto IL_0220;
					case 33:
						num2 = 5;
						continue;
					case 34:
					{
						XlsChartSerie xlsChartSerie;
						IChartFormat options = xlsChartSerie.Format.Options;
						int? num3;
						options.GapWidth = num3.Value;
						num2 = 18;
						continue;
					}
					}
					if (A_0 == null)
					{
						num2 = 31;
						continue;
					}
					num2 = 3;
					continue;
					IL_0137:
					A_0.Skip();
					num2 = 21;
					continue;
					IL_0220:
					num2 = 27;
					continue;
					IL_0332:
					A_0.Skip();
					num2 = 7;
				}
				IL_00CA:
				throw new ArgumentNullException(RecordTableEnumerator.b("主嬽ℿ♁⅃㑅", num));
				IL_0123:
				throw new XmlException(RecordTableEnumerator.b("椻倽┿㩁㑃⍅⭇㹉⥋⩍灏⩑㥓㩕硗⹙㵛㥝也", num));
				IL_0271:
				goto IL_0479;
				IL_02FC:
				goto IL_0123;
				IL_0405:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0123;
				default:
					if (false)
					{
					}
					throw new ArgumentNullException(RecordTableEnumerator.b("弻嘽ℿぁぃ", num));
				}
				IL_0479:
				A_0.Read();
				return;
			}
			}
		}

		// Token: 0x06001F22 RID: 7970 RVA: 0x0010C84C File Offset: 0x0010B84C
		private void ᜄ(XmlReader A_0, XlsChartSerie A_1)
		{
			int num = 2;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					goto IL_00A1;
				case 1:
					goto IL_008B;
				case 2:
					goto IL_0062;
				}
				if (true)
				{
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
						num2 = 0;
					}
					break;
				}
			}
			IL_0062:
			throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
			IL_008B:
			throw new ArgumentNullException(RecordTableEnumerator.b("帷匹主䴽㐿ᅁ⅃㑅ⅇ⽉㽋", num));
			IL_00A1:
			string text = spr\u1AA0.ᜄ(A_0);
			this.ᜀ(text, A_1);
		}

		// Token: 0x06001F23 RID: 7971 RVA: 0x0010C90C File Offset: 0x0010B90C
		private void ᜀ(string A_0, XlsChartSerie A_1)
		{
			int num = 3;
			int num2 = 9;
			IChartSerieDataFormat format;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00BC;
				case 1:
					num2 = 13;
					continue;
				case 2:
				{
					int num3;
					switch (num3)
					{
					case 0:
						goto IL_00BE;
					case 1:
						goto IL_0061;
					case 2:
						goto IL_016C;
					case 3:
						goto IL_0091;
					case 4:
						goto IL_015D;
					case 5:
						goto IL_00CD;
					default:
						num2 = 1;
						continue;
					}
					break;
				}
				case 3:
					if (A_0 != null)
					{
						num2 = 7;
						continue;
					}
					goto IL_027E;
				case 4:
					goto IL_00DC;
				case 5:
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					A_1.GetCommonSerieFormat();
					format = A_1.Format;
					num2 = 3;
					continue;
				case 6:
				{
					int num3;
					if (!spr\u22D2.\u173E.TryGetValue(A_0, out num3))
					{
						goto IL_027E;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DC;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 11;
						continue;
					}
					break;
				}
				case 7:
					num2 = 10;
					continue;
				case 8:
					spr\u22D2.\u173E = new Dictionary<string, int>(6)
					{
						{
							RecordTableEnumerator.b("娸吺匼娾", num),
							0
						},
						{
							RecordTableEnumerator.b("䤸䈺似帾ⱀ⩂⅄", num),
							1
						},
						{
							RecordTableEnumerator.b("娸吺匼娾ᕀⱂࡄ♆ㅈ", num),
							2
						},
						{
							RecordTableEnumerator.b("䤸䈺似帾ⱀ⩂⅄ፆ♈يⱌ㝎", num),
							3
						},
						{
							RecordTableEnumerator.b("娸䈺儼嘾⽀❂⁄㕆", num),
							4
						},
						{
							RecordTableEnumerator.b("嬸吺䔼", num),
							5
						}
					};
					num2 = 4;
					continue;
				case 10:
					if (spr\u22D2.\u173E == null)
					{
						num2 = 8;
						continue;
					}
					goto IL_00DC;
				case 11:
					num2 = 2;
					continue;
				case 12:
					return;
				case 13:
					goto IL_0078;
				}
				if (A_0 == null)
				{
					num2 = 12;
					continue;
				}
				num2 = 5;
				continue;
				IL_00DC:
				num2 = 6;
			}
			return;
			IL_0061:
			format.BarTopType = TopFormatType.Sharp;
			format.BarType = BaseFormatType.Rectangle;
			return;
			IL_0078:
			goto IL_027E;
			IL_0091:
			format.BarTopType = TopFormatType.Trunc;
			format.BarType = BaseFormatType.Rectangle;
			return;
			IL_00BC:
			throw new ArgumentNullException(RecordTableEnumerator.b("弸刺似䰾㕀၂⁄㕆⁈⹊㹌", num));
			IL_00BE:
			format.BarTopType = TopFormatType.Sharp;
			format.BarType = BaseFormatType.Circle;
			return;
			IL_00CD:
			format.BarTopType = TopFormatType.Straight;
			format.BarType = BaseFormatType.Rectangle;
			return;
			IL_015D:
			format.BarTopType = TopFormatType.Straight;
			format.BarType = BaseFormatType.Circle;
			return;
			IL_016C:
			format.BarTopType = TopFormatType.Trunc;
			format.BarType = BaseFormatType.Circle;
			return;
			IL_027E:
			throw new XmlException();
		}

		// Token: 0x06001F24 RID: 7972 RVA: 0x0010CB9C File Offset: 0x0010BB9C
		private XlsChartSerie ᜀ(XmlReader A_0, XlsChart A_1, RelationsCollection A_2, bool A_3, List<XlsChartSerie> A_4, out string A_5)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				int num2 = 6;
				XlsChartSerie xlsChartSerie;
				for (;;)
				{
					XmlReader xmlReader;
					XmlWriter xmlWriter;
					bool flag;
					switch (num2)
					{
					case 0:
						goto IL_03A8;
					case 1:
						goto IL_03A8;
					case 2:
					{
						string text;
						string text2;
						A_1.PivotChartType = this.ᜀ(text, text2, A_5, A_3);
						num2 = 9;
						continue;
					}
					case 3:
						goto IL_018C;
					case 4:
					{
						string localName;
						int num3;
						if (spr\u22D2.\u173F.TryGetValue(localName, out num3))
						{
							num2 = 10;
							continue;
						}
						goto IL_0179;
					}
					case 5:
					{
						xmlReader.Read();
						string text;
						string text2;
						this.ᜀ(xmlReader, text, text2, A_5, A_3, A_4, A_1, A_2, ref xlsChartSerie);
						num2 = 3;
						continue;
					}
					case 7:
						num2 = 12;
						continue;
					case 8:
						goto IL_03A8;
					case 9:
						goto IL_024F;
					case 10:
						num2 = 30;
						continue;
					case 11:
						goto IL_046E;
					case 12:
						goto IL_0179;
					case 13:
						if (A_1.HasPivotTable)
						{
							num2 = 2;
							continue;
						}
						return xlsChartSerie;
					case 14:
						if (true)
						{
						}
						num2 = 23;
						continue;
					case 15:
						goto IL_03A8;
					case 16:
					{
						xmlWriter.WriteEndElement();
						xmlWriter.Flush();
						MemoryStream memoryStream;
						memoryStream.Position = 0L;
						xmlReader = UtilityMethods.ᜀ(memoryStream);
						num2 = 29;
						continue;
					}
					case 17:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							goto IL_01F1;
						}
						goto IL_0179;
					}
					case 18:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 24;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01F1;
						default:
							if (false)
							{
							}
							A_0.Skip();
							num2 = 22;
							continue;
						}
						break;
					case 19:
						spr\u22D2.\u173F = new Dictionary<string, int>(6)
						{
							{
								RecordTableEnumerator.b("娷嬹主稽⤿ぁ", num),
								0
							},
							{
								RecordTableEnumerator.b("強䠹医䬽〿⭁⩃ⅅ", num),
								1
							},
							{
								RecordTableEnumerator.b("丷嬹主䜽\u033fⵁ⡃⥅㩇㥉", num),
								2
							},
							{
								RecordTableEnumerator.b("䬷刹崻丽┿", num),
								3
							},
							{
								RecordTableEnumerator.b("䬷弹主", num),
								4
							},
							{
								RecordTableEnumerator.b("尷瘹帻刽㌿", num),
								5
							}
						};
						num2 = 28;
						continue;
					case 20:
						goto IL_03A8;
					case 21:
						goto IL_03A8;
					case 22:
						goto IL_03A8;
					case 23:
						if (spr\u22D2.\u173F == null)
						{
							num2 = 19;
							continue;
						}
						goto IL_0254;
					case 24:
						num2 = 17;
						continue;
					case 25:
						if (!flag)
						{
							num2 = 16;
							continue;
						}
						num2 = 18;
						continue;
					case 26:
						goto IL_03A8;
					case 27:
					{
						if (A_1 == null)
						{
							num2 = 11;
							continue;
						}
						flag = true;
						xlsChartSerie = null;
						string text = null;
						string text2 = null;
						A_5 = null;
						MemoryStream memoryStream = new MemoryStream();
						xmlWriter = UtilityMethods.ᜀ(memoryStream, Encoding.UTF8);
						xmlWriter.WriteStartElement(RecordTableEnumerator.b("䨷唹医䨽", num));
						num2 = 1;
						continue;
					}
					case 28:
						goto IL_0254;
					case 29:
						if (!xmlReader.IsEmptyElement)
						{
							num2 = 5;
							continue;
						}
						goto IL_018C;
					case 30:
					{
						int num3;
						switch (num3)
						{
						case 0:
						{
							string text = spr\u1AA0.ᜄ(A_0);
							num2 = 26;
							continue;
						}
						case 1:
						{
							string text2 = spr\u1AA0.ᜄ(A_0);
							num2 = 21;
							continue;
						}
						case 2:
							spr\u1AA0.ᜃ(A_0);
							num2 = 20;
							continue;
						case 3:
							A_5 = spr\u1AA0.ᜄ(A_0);
							num2 = 8;
							continue;
						case 4:
							xmlWriter.WriteNode(A_0, false);
							num2 = 0;
							continue;
						case 5:
							A_0.Skip();
							num2 = 32;
							continue;
						default:
							num2 = 7;
							continue;
						}
						break;
					}
					case 31:
						goto IL_00C2;
					case 32:
						goto IL_03A8;
					}
					if (A_0 == null)
					{
						num2 = 31;
						continue;
					}
					num2 = 27;
					continue;
					IL_0179:
					flag = false;
					num2 = 15;
					continue;
					IL_018C:
					xmlReader.Close();
					xmlWriter.Close();
					num2 = 13;
					continue;
					IL_01F1:
					num2 = 14;
					continue;
					IL_0254:
					num2 = 4;
					continue;
					IL_03A8:
					num2 = 25;
				}
				IL_00C2:
				throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
				IL_024F:
				return xlsChartSerie;
				IL_046E:
				throw new ArgumentNullException(RecordTableEnumerator.b("嬷刹崻䰽㐿", num));
			}
			}
		}

		// Token: 0x06001F25 RID: 7973 RVA: 0x0010D068 File Offset: 0x0010C068
		private void ᜀ(XmlReader A_0, string A_1, string A_2, string A_3, bool A_4, List<XlsChartSerie> A_5, XlsChart A_6, RelationsCollection A_7, ref XlsChartSerie A_8)
		{
			int num = 3;
			int num2 = 3;
			for (;;)
			{
				XlsChartSerie xlsChartSerie;
				switch (num2)
				{
				case 0:
					if (A_8 == null)
					{
						num2 = 11;
						continue;
					}
					goto IL_0055;
				case 1:
					goto IL_0055;
				case 5:
					if (A_0.LocalName == RecordTableEnumerator.b("䨸帺似", num))
					{
						num2 = 9;
						continue;
					}
					goto IL_0112;
				case 6:
					goto IL_00F9;
				case 7:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 10;
						continue;
					}
					num2 = 6;
					continue;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F9;
					default:
						if (false)
						{
						}
						num2 = 5;
						continue;
					}
					break;
				case 9:
				{
					ExcelChartType excelChartType = this.ᜀ(A_1, A_2, A_3, A_4);
					xlsChartSerie = this.ᜂ(A_0, A_6, excelChartType, A_7);
					num2 = 0;
					continue;
				}
				case 10:
					return;
				case 11:
					A_8 = xlsChartSerie;
					num2 = 1;
					continue;
				}
				goto IL_0053;
				IL_0055:
				A_5.Add(xlsChartSerie);
				if (true)
				{
				}
				num2 = 2;
				continue;
				IL_00CC:
				num2 = 7;
				continue;
				IL_0053:
				goto IL_00CC;
				IL_00F9:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 8;
					continue;
				}
				IL_0112:
				A_0.Read();
				num2 = 4;
			}
		}

		// Token: 0x06001F26 RID: 7974 RVA: 0x0010D1D8 File Offset: 0x0010C1D8
		private ExcelChartType ᜀ(string A_0, string A_1, bool A_2, string A_3)
		{
			int num = 2;
			string text;
			for (;;)
			{
				text = null;
				int num2 = 11;
				for (;;)
				{
					string text2;
					string text3;
					switch (num2)
					{
					case 0:
						goto IL_014B;
					case 1:
						num2 = 2;
						continue;
					case 2:
						if (!(A_1 == RecordTableEnumerator.b("䠷弹主崽┿ⱁぃᕅ㱇⭉⽋╍㕏㙑", num)))
						{
							num2 = 6;
							continue;
						}
						text += RecordTableEnumerator.b("षਹ\u0c3b渽┿ぁ❃⍅♇㹉Ὃ㩍ㅏㅑ㽓㍕㱗", num);
						num2 = 9;
						continue;
					case 3:
						goto IL_01D4;
					case 4:
						if (!(A_0 == RecordTableEnumerator.b("娷嬹主", num)))
						{
							num2 = 13;
							continue;
						}
						num2 = 16;
						continue;
					case 5:
						if (!(A_3 == RecordTableEnumerator.b("娷唹䐻", num)))
						{
							num2 = 10;
							continue;
						}
						num2 = 22;
						continue;
					case 6:
						num2 = 20;
						continue;
					case 7:
						text2 = RecordTableEnumerator.b("笷唹刻嬽", num);
						goto IL_0248;
					case 8:
						goto IL_027A;
					case 9:
						goto IL_0193;
					case 10:
						num2 = 7;
						continue;
					case 11:
						if (!A_2)
						{
							num2 = 23;
							continue;
						}
						num2 = 5;
						continue;
					case 12:
						text3 = RecordTableEnumerator.b("笷唹倻䬽ⴿⱁ", num);
						goto IL_01FE;
					case 13:
						num2 = 12;
						continue;
					case 14:
						num2 = 0;
						continue;
					case 15:
						if (A_1 != null)
						{
							num2 = 28;
							continue;
						}
						goto IL_014B;
					case 16:
						text3 = RecordTableEnumerator.b("稷嬹主", num);
						goto IL_01FE;
					case 17:
						goto IL_027A;
					case 18:
						goto IL_01F9;
					case 19:
						if (A_0 == RecordTableEnumerator.b("娷嬹主", num))
						{
							num2 = 21;
							continue;
						}
						goto IL_027A;
					case 20:
						if (!(A_1 == RecordTableEnumerator.b("䬷丹崻崽⬿❁⁃", num)))
						{
							num2 = 14;
							continue;
						}
						text += RecordTableEnumerator.b("欷丹崻崽⬿❁⁃", num);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01EE;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 21:
						text += RecordTableEnumerator.b("稷嬹主", num);
						num2 = 17;
						continue;
					case 22:
						text2 = RecordTableEnumerator.b("笷唹倻䬽ⴿⱁ", num);
						goto IL_0248;
					case 23:
						num2 = 4;
						continue;
					case 24:
						goto IL_02DB;
					case 25:
						goto IL_0387;
					case 26:
						text += RecordTableEnumerator.b("ଷ縹缻刽㔿ㅁぃ⍅㩇⽉⡋", num);
						goto IL_01EE;
					case 27:
						if (A_2)
						{
							num2 = 26;
							continue;
						}
						text += RecordTableEnumerator.b("笷嘹䤻䴽㐿❁㙃⍅ⱇ", num);
						num2 = 25;
						continue;
					case 28:
						num2 = 29;
						continue;
					case 29:
						if (!(A_1 == RecordTableEnumerator.b("嬷嘹䤻䴽㐿❁㙃⍅ⱇ", num)))
						{
							num2 = 1;
							continue;
						}
						text += RecordTableEnumerator.b("笷嘹䤻䴽㐿❁㙃⍅ⱇ", num);
						num2 = 24;
						continue;
					}
					break;
					IL_014B:
					num2 = 27;
					continue;
					IL_01EE:
					num2 = 18;
					continue;
					IL_01FE:
					text = text3;
					if (true)
					{
					}
					num2 = 8;
					continue;
					IL_0248:
					text = text2;
					num2 = 19;
					continue;
					IL_027A:
					num2 = 15;
				}
			}
			IL_0193:
			IL_01D4:
			IL_01F9:
			IL_02DB:
			IL_0387:
			return (ExcelChartType)Enum.Parse(typeof(ExcelChartType), text, false);
		}

		// Token: 0x06001F27 RID: 7975 RVA: 0x0010D5BC File Offset: 0x0010C5BC
		private ExcelChartType ᜀ(string A_0, string A_1, string A_2, bool A_3)
		{
			int num = 7;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_03CE:
				if (A_2 == null)
				{
					num2 = 40;
				}
				else
				{
					num2 = 2;
				}
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				switch (0)
				{
				default:
					goto IL_015B;
				}
				break;
			}
			string[] array;
			string text2;
			for (;;)
			{
				IL_0040:
				string text;
				string text3;
				switch (num2)
				{
				case 0:
					goto IL_0566;
				case 1:
					if (A_1 != null)
					{
						num2 = 44;
						continue;
					}
					goto IL_06C4;
				case 2:
					text = A_2;
					goto IL_0518;
				case 3:
					text = A_2 + RecordTableEnumerator.b("戼紾\u2040ㅂ", num);
					goto IL_0518;
				case 4:
					if (!(A_0 == RecordTableEnumerator.b("弼帾㍀", num)))
					{
						num2 = 65;
						continue;
					}
					num2 = 39;
					continue;
				case 5:
					goto IL_0458;
				case 6:
					goto IL_0201;
				case 7:
					if (!(A_1 == RecordTableEnumerator.b("帼匾㑀あㅄ≆㭈⹊⥌", num)))
					{
						num2 = 58;
						continue;
					}
					num2 = 16;
					continue;
				case 8:
					num2 = 14;
					continue;
				case 9:
					if (!(A_1 == RecordTableEnumerator.b("䴼娾㍀⁂⁄⥆㵈ᡊ㥌⹎㉐㡒ご㍖", num)))
					{
						num2 = 24;
						continue;
					}
					num2 = 48;
					continue;
				case 10:
					if (A_2 != null)
					{
						num2 = 46;
						continue;
					}
					num2 = 15;
					continue;
				case 11:
					goto IL_0566;
				case 12:
					num2 = 51;
					continue;
				case 13:
					if (A_3)
					{
						num2 = 57;
						continue;
					}
					goto IL_02A2;
				case 14:
					if (Array.IndexOf<string>(array, A_2) == -1)
					{
						num2 = 60;
						continue;
					}
					goto IL_0540;
				case 15:
					if (!(A_0 == RecordTableEnumerator.b("弼帾㍀", num)))
					{
						num2 = 31;
						continue;
					}
					num2 = 50;
					continue;
				case 16:
					if (A_3)
					{
						num2 = 67;
						continue;
					}
					goto IL_01E0;
				case 17:
					goto IL_06AE;
				case 18:
					num2 = 26;
					continue;
				case 19:
					if (A_3)
					{
						num2 = 43;
						continue;
					}
					goto IL_027C;
				case 20:
					if (A_2 != null)
					{
						num2 = 55;
						continue;
					}
					goto IL_02C8;
				case 21:
					goto IL_07C2;
				case 22:
					text2 += RecordTableEnumerator.b("\u0e3c笾ɀ⽂い㑆㵈⹊㽌⩎㕐", num);
					num2 = 42;
					continue;
				case 23:
					text3 = RecordTableEnumerator.b("縼倾ⵀ㙂⡄⥆", num);
					goto IL_0766;
				case 24:
					num2 = 25;
					continue;
				case 25:
					if (!(A_1 == RecordTableEnumerator.b("丼䬾\u2040⁂⹄≆ⵈ", num)))
					{
						num2 = 18;
						continue;
					}
					num2 = 13;
					continue;
				case 26:
					goto IL_06C4;
				case 27:
					if (Array.IndexOf<string>(array, A_2) == -1)
					{
						num2 = 34;
						continue;
					}
					goto IL_02A2;
				case 28:
					goto IL_0561;
				case 29:
					if (A_2 != null)
					{
						num2 = 35;
						continue;
					}
					goto IL_0437;
				case 30:
					text = RecordTableEnumerator.b("缼帾㍀", num);
					goto IL_0518;
				case 31:
					num2 = 59;
					continue;
				case 32:
					if (Array.IndexOf<string>(array, A_2) == -1)
					{
						num2 = 21;
						continue;
					}
					goto IL_027C;
				case 33:
					if (Array.IndexOf<string>(array, A_2) == -1)
					{
						num2 = 56;
						continue;
					}
					goto IL_0566;
				case 34:
					goto IL_0437;
				case 35:
					num2 = 27;
					continue;
				case 36:
					if (Array.IndexOf<string>(array, A_2) == -1)
					{
						num2 = 66;
						continue;
					}
					goto IL_01E0;
				case 37:
					if (A_2 != null)
					{
						num2 = 52;
						continue;
					}
					goto IL_07C2;
				case 38:
					goto IL_07E3;
				case 39:
					text3 = RecordTableEnumerator.b("缼帾㍀", num);
					goto IL_0766;
				case 40:
					goto IL_0206;
				case 41:
					if (!(A_1 == RecordTableEnumerator.b("丼䬾\u2040ⵂ⅄♆㭈⽊", num)))
					{
						num2 = 47;
						continue;
					}
					num2 = 19;
					continue;
				case 42:
					goto IL_073E;
				case 43:
					num2 = 37;
					continue;
				case 44:
					num2 = 7;
					continue;
				case 45:
					num2 = 3;
					continue;
				case 46:
					num2 = 33;
					continue;
				case 47:
					num2 = 9;
					continue;
				case 48:
					if (A_3)
					{
						num2 = 12;
						continue;
					}
					goto IL_0540;
				case 49:
					if (A_3)
					{
						num2 = 22;
						continue;
					}
					text2 += RecordTableEnumerator.b("縼匾㑀あㅄ≆㭈⹊⥌", num);
					num2 = 61;
					continue;
				case 50:
					if (A_2 != null)
					{
						num2 = 45;
						continue;
					}
					num2 = 30;
					continue;
				case 51:
					if (A_2 != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_068D;
				case 52:
					num2 = 32;
					continue;
				case 53:
					text = RecordTableEnumerator.b("縼倾ⵀ㙂⡄⥆", num);
					goto IL_0518;
				case 54:
					num2 = 62;
					continue;
				case 55:
					num2 = 36;
					continue;
				case 56:
					num2 = 4;
					continue;
				case 57:
					num2 = 29;
					continue;
				case 58:
					num2 = 41;
					continue;
				case 59:
					if (A_0 == RecordTableEnumerator.b("帼倾ⵀ", num))
					{
						num2 = 54;
						continue;
					}
					goto IL_0206;
				case 60:
					goto IL_068D;
				case 61:
					goto IL_035C;
				case 62:
					goto IL_03CE;
				case 63:
					goto IL_02C3;
				case 64:
					goto IL_02E9;
				case 65:
					num2 = 23;
					continue;
				case 66:
					goto IL_02C8;
				case 67:
					num2 = 20;
					continue;
				case 68:
					goto IL_029D;
				}
				goto IL_015B;
				IL_01E0:
				text2 += RecordTableEnumerator.b("縼匾㑀あㅄ≆㭈⹊⥌", num);
				num2 = 6;
				continue;
				IL_0206:
				num2 = 53;
				continue;
				IL_027C:
				text2 += RecordTableEnumerator.b("\u0e3c笾ɀ⽂い㑆㵈⹊㽌⩎㕐", num);
				num2 = 68;
				continue;
				IL_02A2:
				text2 += RecordTableEnumerator.b("渼䬾\u2040⁂⹄≆ⵈ", num);
				num2 = 63;
				continue;
				IL_02C8:
				text2 += RecordTableEnumerator.b("\u0e3c笾ɀ⽂い㑆㵈⹊㽌⩎㕐", num);
				num2 = 64;
				continue;
				IL_0437:
				text2 += RecordTableEnumerator.b("\u0e3c笾ቀ㝂⑄⑆≈⹊⥌", num);
				num2 = 5;
				continue;
				IL_0518:
				text2 = text;
				num2 = 11;
				continue;
				IL_0540:
				text2 += RecordTableEnumerator.b("\u0c3c\u0f3e煀ፂ⁄㕆⩈⹊⍌㭎ɐ❒㑔㑖㉘㹚㥜", num);
				num2 = 28;
				continue;
				IL_0566:
				num2 = 1;
				continue;
				IL_068D:
				text2 += RecordTableEnumerator.b("\u0e3c笾灀獂畄ᝆⱈ㥊⹌⩎㽐❒\u0654⍖㡘㡚㙜㩞ՠ", num);
				num2 = 17;
				continue;
				IL_06C4:
				num2 = 49;
				continue;
				IL_0766:
				text2 = text3;
				num2 = 0;
				continue;
				IL_07C2:
				text2 += RecordTableEnumerator.b("\u0e3c笾", num);
				num2 = 38;
			}
			IL_0201:
			IL_029D:
			IL_02C3:
			IL_02E9:
			IL_035C:
			IL_0458:
			IL_0561:
			IL_06AE:
			IL_073E:
			IL_07E3:
			return (ExcelChartType)Enum.Parse(typeof(ExcelChartType), text2, true);
			IL_015B:
			text2 = null;
			array = new string[]
			{
				RecordTableEnumerator.b("縼倾⽀♂", num),
				RecordTableEnumerator.b("縼䘾ⵀ⩂⭄⍆ⱈ㥊", num),
				RecordTableEnumerator.b("洼䘾㍀≂⡄⹆ⵈ", num)
			};
			num2 = 10;
			goto IL_0040;
		}

		// Token: 0x06001F28 RID: 7976 RVA: 0x0010DDEC File Offset: 0x0010CDEC
		private ExcelChartType ᜁ(string A_0, bool A_1)
		{
			int num = 11;
			string text;
			for (;;)
			{
				text = RecordTableEnumerator.b("@ㅂ⁄♆", num);
				int num2 = 8;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0082;
					case 1:
						text += RecordTableEnumerator.b("牀\u0742", num);
						num2 = 7;
						continue;
					case 2:
						goto IL_0154;
					case 3:
						if (!(A_0 == RecordTableEnumerator.b("≀⽂い㑆㵈⹊㽌⩎㕐", num)))
						{
							num2 = 6;
							continue;
						}
						goto IL_01C4;
					case 4:
						goto IL_0100;
					case 5:
						num2 = 3;
						continue;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0154;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case 7:
						goto IL_00BD;
					case 8:
						if (A_1)
						{
							num2 = 1;
							continue;
						}
						goto IL_00BD;
					case 9:
						goto IL_0147;
					case 10:
						if (A_0 != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_01C4;
					case 11:
						if (true)
						{
						}
						num2 = 0;
						continue;
					case 12:
						if (!(A_0 == RecordTableEnumerator.b("㉀㝂⑄⑆≈⹊⥌", num)))
						{
							num2 = 11;
							continue;
						}
						text += RecordTableEnumerator.b("ቀ㝂⑄⑆≈⹊⥌", num);
						num2 = 4;
						continue;
					case 13:
						num2 = 12;
						continue;
					}
					break;
					IL_00BD:
					num2 = 10;
					continue;
					IL_0154:
					if (!(A_0 == RecordTableEnumerator.b("ㅀ♂㝄⑆ⱈ╊㥌ᱎ═㉒㙔㱖㱘㽚", num)))
					{
						num2 = 13;
					}
					else
					{
						text += RecordTableEnumerator.b("灀獂畄ᝆⱈ㥊⹌⩎㽐❒\u0654⍖㡘㡚㙜㩞ՠ", num);
						num2 = 9;
					}
				}
			}
			IL_0082:
			IL_0100:
			IL_0147:
			IL_01C4:
			return (ExcelChartType)Enum.Parse(typeof(ExcelChartType), text, false);
		}

		// Token: 0x06001F29 RID: 7977 RVA: 0x0010DFD8 File Offset: 0x0010CFD8
		private ExcelChartType ᜀ(string A_0, bool A_1)
		{
			int num = 13;
			ExcelChartType excelChartType;
			for (;;)
			{
				string text = RecordTableEnumerator.b("གⱄ⥆ⱈ", num);
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0176:
					if (true)
					{
					}
					if (!(A_0 == RecordTableEnumerator.b("あㅄ♆⩈⁊⡌⭎", num)))
					{
						num2 = 9;
					}
					else
					{
						text += RecordTableEnumerator.b("၂ㅄ♆⩈⁊⡌⭎", num);
						num2 = 5;
					}
					break;
				default:
					if (false)
					{
					}
					num2 = 7;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_013A;
					case 1:
						num2 = 11;
						continue;
					case 2:
						goto IL_0176;
					case 3:
						num2 = 10;
						continue;
					case 4:
						num2 = 2;
						continue;
					case 5:
						goto IL_013A;
					case 6:
						goto IL_013A;
					case 7:
						if (!A_1)
						{
							num2 = 3;
							continue;
						}
						excelChartType = ExcelChartType.Line3D;
						num2 = 12;
						continue;
					case 8:
						return excelChartType;
					case 9:
						num2 = 6;
						continue;
					case 10:
						if (A_0 != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_013A;
					case 11:
						if (!(A_0 == RecordTableEnumerator.b("㍂⁄㕆⩈⹊⍌㭎ɐ❒㑔㑖㉘㹚㥜", num)))
						{
							num2 = 4;
							continue;
						}
						text += RecordTableEnumerator.b("牂畄睆᥈⹊㽌ⱎ㑐㵒⅔іⵘ㩚㹜㑞Ѡݢ", num);
						num2 = 0;
						continue;
					case 12:
						return excelChartType;
					}
					break;
					IL_013A:
					excelChartType = (ExcelChartType)Enum.Parse(typeof(ExcelChartType), text, false);
					num2 = 8;
				}
			}
			return excelChartType;
		}

		// Token: 0x06001F2A RID: 7978 RVA: 0x0010E18C File Offset: 0x0010D18C
		private void ᜇ(XmlReader A_0, XlsChart A_1, RelationsCollection A_2, Dictionary<int, int> A_3)
		{
			int num = 14;
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_013F;
				case 1:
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
					num2 = 14;
					continue;
				case 2:
					goto IL_0162;
				case 3:
					goto IL_0109;
				case 4:
				{
					if (true)
					{
					}
					List<XlsChartSerie> list;
					this.ᜀ(A_0, list, A_3);
					num2 = 0;
					continue;
				}
				case 5:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_01C0;
				}
				case 6:
					goto IL_013F;
				case 7:
					if (A_1 == null)
					{
						num2 = 3;
						continue;
					}
					num2 = 9;
					continue;
				case 9:
				{
					if (A_0.LocalName != RecordTableEnumerator.b("╃㑅ⵇ⭉罋\u0a4dፏ㩑㕓\u2455ⱗ", num))
					{
						num2 = 10;
						continue;
					}
					A_0.Read();
					List<XlsChartSerie> list = new List<XlsChartSerie>();
					this.ᜀ(A_0, A_1, true, A_2, list, true);
					num2 = 16;
					continue;
				}
				case 10:
					goto IL_01BE;
				case 11:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 2;
						continue;
					}
					num2 = 13;
					continue;
				case 12:
					goto IL_013F;
				case 13:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 17;
						continue;
					}
					A_0.Read();
					num2 = 6;
					continue;
				case 14:
				{
					string localName;
					if (localName == RecordTableEnumerator.b("╃㹅Ň⹉", num))
					{
						num2 = 4;
						continue;
					}
					goto IL_01C0;
				}
				case 15:
					goto IL_006F;
				case 16:
					goto IL_013F;
				case 17:
					num2 = 5;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 15;
					continue;
				}
				num2 = 7;
				continue;
				IL_013F:
				num2 = 11;
				continue;
				IL_01C0:
				A_0.Skip();
				num2 = 12;
			}
			IL_006F:
			throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
			IL_0109:
			throw new ArgumentNullException(RecordTableEnumerator.b("❃⹅⥇㡉㡋", num));
			IL_0162:
			A_0.Read();
			return;
			IL_01BE:
			throw new XmlException(RecordTableEnumerator.b("ᅃ⡅ⵇ㉉㱋⭍㍏♑ㅓ㉕硗≙ㅛ㉝䁟ᙡգť䙧", num));
		}

		// Token: 0x06001F2B RID: 7979 RVA: 0x0010E3E0 File Offset: 0x0010D3E0
		private void ᜆ(XmlReader A_0, XlsChart A_1, RelationsCollection A_2, Dictionary<int, int> A_3)
		{
			int num = 5;
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_013B;
				case 1:
					goto IL_0191;
				case 2:
					goto IL_013B;
				case 3:
				{
					List<XlsChartSerie> list;
					bool flag = this.ᜀ(A_0, list, A_3);
					num2 = 7;
					continue;
				}
				case 4:
					if (A_1 == null)
					{
						num2 = 5;
						continue;
					}
					num2 = 6;
					continue;
				case 5:
					goto IL_00D1;
				case 6:
				{
					if (A_0.LocalName != RecordTableEnumerator.b("娺似娾\u2040Bⵄ♆㭈㽊", num))
					{
						num2 = 1;
						continue;
					}
					A_0.Read();
					List<XlsChartSerie> list = new List<XlsChartSerie>();
					bool flag = this.ᜀ(A_1, ref A_0);
					this.ᜀ(A_0, A_1, false, A_2, list, !flag);
					num2 = 2;
					continue;
				}
				case 7:
					goto IL_013B;
				case 9:
					return;
				case 10:
					if (A_0.LocalName == RecordTableEnumerator.b("娺䔼瘾╀", num))
					{
						num2 = 3;
						continue;
					}
					A_0.Skip();
					num2 = 0;
					continue;
				case 11:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 9;
						continue;
					}
					if (true)
					{
					}
					num2 = 10;
					continue;
				case 12:
					goto IL_0058;
				}
				if (A_0 == null)
				{
					num2 = 12;
					continue;
				}
				num2 = 4;
				continue;
				IL_013B:
				num2 = 11;
			}
			IL_0058:
			throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
			IL_00D1:
			throw new ArgumentNullException(RecordTableEnumerator.b("堺唼帾㍀㝂", num));
			IL_0191:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
				if (false)
				{
				}
				throw new XmlException(RecordTableEnumerator.b("渺匼娾㥀㍂⁄⑆㵈⹊⥌潎⥐㹒㥔睖ⵘ㩚㩜煞", num));
			}
		}

		// Token: 0x06001F2C RID: 7980 RVA: 0x0010E5C4 File Offset: 0x0010D5C4
		private bool ᜀ(XlsChart A_0, ref XmlReader A_1)
		{
			int num = 16;
			switch (0)
			{
			default:
			{
				MemoryStream memoryStream;
				XmlWriter xmlWriter;
				bool flag;
				for (;;)
				{
					memoryStream = new MemoryStream();
					xmlWriter = UtilityMethods.ᜀ(memoryStream, Encoding.UTF8);
					xmlWriter.WriteStartElement(RecordTableEnumerator.b("㑅❇╉㡋", num));
					flag = false;
					int num2 = 10;
					for (;;)
					{
						int num3;
						bool flag2;
						string localName;
						switch (num2)
						{
						case 0:
							goto IL_00A3;
						case 1:
							if (A_1.LocalName == RecordTableEnumerator.b("❅ぇ\u0349⡋", num))
							{
								num2 = 13;
								continue;
							}
							num2 = 5;
							continue;
						case 2:
							goto IL_00A3;
						case 3:
						{
							int axisId;
							if (num3 != axisId)
							{
								num2 = 9;
								continue;
							}
							num2 = 12;
							continue;
						}
						case 4:
							goto IL_00C9;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0215;
							default:
								if (false)
								{
								}
								if (A_1.NodeType == XmlNodeType.Element)
								{
									num2 = 6;
									continue;
								}
								A_1.Skip();
								num2 = 2;
								continue;
							}
							break;
						case 6:
							goto IL_0215;
						case 7:
						{
							int axisId2;
							flag2 = num3 != axisId2;
							goto IL_0190;
						}
						case 8:
							goto IL_00A3;
						case 9:
							if (true)
							{
							}
							num2 = 7;
							continue;
						case 10:
							goto IL_00A3;
						case 11:
							if (A_1.NodeType == XmlNodeType.EndElement)
							{
								num2 = 4;
								continue;
							}
							num2 = 1;
							continue;
						case 12:
							flag2 = false;
							goto IL_0190;
						case 13:
						{
							localName = A_1.LocalName;
							num3 = spr\u1AA0.ᜂ(A_1);
							int axisId = (A_0.PrimaryValueAxis as XlsChartAxis).AxisId;
							int axisId2 = (A_0.PrimaryCategoryAxis as XlsChartAxis).AxisId;
							num2 = 3;
							continue;
						}
						}
						break;
						IL_00A3:
						num2 = 11;
						continue;
						IL_0190:
						flag = flag2;
						spr\u1CFF.ᜀ(xmlWriter, localName, num3.ToString());
						num2 = 0;
						continue;
						IL_0215:
						xmlWriter.WriteNode(A_1, false);
						num2 = 8;
					}
				}
				IL_00C9:
				xmlWriter.WriteEndElement();
				xmlWriter.Flush();
				A_1.Read();
				memoryStream.Position = 0L;
				A_1 = UtilityMethods.ᜀ(memoryStream);
				A_1.Read();
				return flag;
			}
			}
		}

		// Token: 0x06001F2D RID: 7981 RVA: 0x0010E818 File Offset: 0x0010D818
		private void ᜀ(XmlReader A_0, XlsChart A_1, bool A_2, RelationsCollection A_3, List<XlsChartSerie> A_4, bool A_5)
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				int num2 = 13;
				for (;;)
				{
					bool flag;
					switch (num2)
					{
					case 0:
						num2 = 7;
						continue;
					case 1:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 5;
							continue;
						}
						goto IL_0119;
					case 2:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("ㅆ⡈㥊㑌\u0c4e㹐㽒㩔╖⩘", num)))
						{
							num2 = 24;
							continue;
						}
						spr\u1AA0.ᜃ(A_0);
						num2 = 18;
						continue;
					}
					case 3:
						if (A_0.NodeType != XmlNodeType.EndElement)
						{
							num2 = 14;
							continue;
						}
						goto IL_0181;
					case 4:
						goto IL_0181;
					case 5:
						num2 = 32;
						continue;
					case 6:
						goto IL_03EB;
					case 7:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("⁆㭈⑊㡌㽎㡐㵒㉔", num)))
						{
							num2 = 11;
							continue;
						}
						string text = spr\u1AA0.ᜄ(A_0);
						num2 = 16;
						continue;
					}
					case 8:
						goto IL_0119;
					case 9:
						goto IL_0119;
					case 10:
					{
						string text;
						A_1.PivotChartType = this.ᜁ(text, A_2);
						num2 = 20;
						continue;
					}
					case 11:
						num2 = 2;
						continue;
					case 12:
						goto IL_0119;
					case 14:
						num2 = 15;
						continue;
					case 15:
						if (!flag)
						{
							num2 = 4;
							continue;
						}
						num2 = 1;
						continue;
					case 16:
						goto IL_0119;
					case 17:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("⍆Ո⥊⅌㱎", num)))
						{
							num2 = 28;
							continue;
						}
						A_0.Skip();
						num2 = 12;
						continue;
					}
					case 18:
						goto IL_0119;
					case 19:
						goto IL_0119;
					case 20:
						goto IL_0252;
					case 21:
						goto IL_0119;
					case 22:
						goto IL_00C2;
					case 23:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("⍆㭈⑊㵌\u034e㡐㵒ご\u2456", num)))
						{
							num2 = 30;
							continue;
						}
						A_0.Skip();
						num2 = 21;
						continue;
					}
					case 24:
						num2 = 31;
						continue;
					case 25:
					{
						if (A_1 == null)
						{
							num2 = 6;
							continue;
						}
						flag = true;
						string text = null;
						num2 = 19;
						continue;
					}
					case 26:
						if (A_1.HasPivotTable)
						{
							num2 = 10;
							continue;
						}
						return;
					case 27:
						goto IL_0346;
					case 28:
						num2 = 23;
						continue;
					case 29:
						num2 = 17;
						continue;
					case 30:
						num2 = 27;
						continue;
					case 31:
					{
						string localName;
						if (localName == RecordTableEnumerator.b("㑆ⱈ㥊", num))
						{
							string text;
							ExcelChartType excelChartType = this.ᜁ(text, A_2);
							XlsChartSerie xlsChartSerie = this.ᜀ(A_0, A_1, excelChartType, A_3, A_5);
							A_4.Add(xlsChartSerie);
							num2 = 9;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01FA;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num2 = 29;
							continue;
						}
						break;
					}
					case 32:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							goto IL_01FA;
						}
						goto IL_0346;
					}
					}
					if (A_0 == null)
					{
						num2 = 22;
						continue;
					}
					num2 = 25;
					continue;
					IL_0119:
					num2 = 3;
					continue;
					IL_0181:
					num2 = 26;
					continue;
					IL_01FA:
					num2 = 0;
					continue;
					IL_0346:
					flag = false;
					num2 = 8;
				}
				IL_00C2:
				throw new ArgumentNullException(RecordTableEnumerator.b("㕆ⱈ⩊⥌⩎⍐", num));
				IL_0252:
				return;
				IL_03EB:
				throw new ArgumentNullException(RecordTableEnumerator.b("⑆ⅈ⩊㽌㭎", num));
			}
			}
		}

		// Token: 0x06001F2E RID: 7982 RVA: 0x0010EC18 File Offset: 0x0010DC18
		private XlsChartSerie ᜀ(XmlReader A_0, XlsChart A_1, bool A_2, RelationsCollection A_3, List<XlsChartSerie> A_4, spr\u2306 A_5)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				int num2 = 25;
				XlsChartSerie xlsChartSerie;
				for (;;)
				{
					bool flag;
					switch (num2)
					{
					case 0:
						if (A_0.NodeType != XmlNodeType.EndElement)
						{
							num2 = 7;
							continue;
						}
						goto IL_0189;
					case 1:
						goto IL_03F6;
					case 2:
						num2 = 11;
						continue;
					case 3:
					{
						XlsChartSerie xlsChartSerie2;
						xlsChartSerie = xlsChartSerie2;
						num2 = 16;
						continue;
					}
					case 4:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("䬷弹主", num)))
						{
							num2 = 6;
							continue;
						}
						string text;
						ExcelChartType excelChartType = this.ᜀ(text, A_2);
						XlsChartSerie xlsChartSerie2 = this.ᜂ(A_0, A_1, excelChartType, A_3, A_5);
						A_4.Add(xlsChartSerie2);
						num2 = 19;
						continue;
					}
					case 5:
						goto IL_022F;
					case 6:
						num2 = 27;
						continue;
					case 7:
						num2 = 12;
						continue;
					case 8:
						goto IL_0301;
					case 9:
					{
						string text;
						A_1.PivotChartType = this.ᜀ(text, A_2);
						if (true)
						{
						}
						num2 = 5;
						continue;
					}
					case 10:
						num2 = 15;
						continue;
					case 11:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("丷嬹主䜽\u033fⵁ⡃⥅㩇㥉", num)))
						{
							num2 = 26;
							continue;
						}
						spr\u1AA0.ᜃ(A_0);
						num2 = 30;
						continue;
					}
					case 12:
						if (!flag)
						{
							num2 = 34;
							continue;
						}
						num2 = 14;
						continue;
					case 13:
						goto IL_0121;
					case 14:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 17;
							continue;
						}
						goto IL_0121;
					case 15:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("尷䠹医丽\u0c3f⭁⩃⍅㭇", num)))
						{
							num2 = 23;
							continue;
						}
						A_1.DropLinesStream = ShapeParser.ReadNodeAsStream(A_0, true);
						num2 = 33;
						continue;
					}
					case 16:
						goto IL_0121;
					case 17:
						num2 = 20;
						continue;
					case 18:
						goto IL_0121;
					case 19:
						if (xlsChartSerie == null)
						{
							num2 = 3;
							continue;
						}
						goto IL_0121;
					case 20:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 22;
							continue;
						}
						goto IL_0301;
					}
					case 21:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("強䠹医䬽〿⭁⩃ⅅ", num)))
						{
							num2 = 2;
							continue;
						}
						string text = spr\u1AA0.ᜄ(A_0);
						num2 = 32;
						continue;
					}
					case 22:
						num2 = 21;
						continue;
					case 23:
						num2 = 8;
						continue;
					case 24:
					{
						if (A_1 == null)
						{
							num2 = 1;
							continue;
						}
						flag = true;
						string text = null;
						xlsChartSerie = null;
						num2 = 28;
						continue;
					}
					case 26:
						num2 = 4;
						continue;
					case 27:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("尷瘹帻刽㌿", num)))
						{
							num2 = 10;
							continue;
						}
						A_0.Skip();
						num2 = 18;
						continue;
					}
					case 28:
						goto IL_0121;
					case 29:
						goto IL_00CA;
					case 30:
						goto IL_0121;
					case 31:
						if (A_1.HasPivotTable)
						{
							num2 = 9;
							continue;
						}
						return xlsChartSerie;
					case 32:
						goto IL_0121;
					case 33:
						goto IL_0121;
					case 34:
						goto IL_0189;
					}
					if (A_0 == null)
					{
						num2 = 29;
						continue;
					}
					num2 = 24;
					continue;
					IL_0121:
					num2 = 0;
					continue;
					IL_0189:
					num2 = 31;
					continue;
					IL_0301:
					flag = false;
					num2 = 13;
				}
				IL_00CA:
				throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
				IL_022F:
				return xlsChartSerie;
				IL_03F6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					throw new ArgumentNullException(RecordTableEnumerator.b("嬷刹崻䰽㐿", num));
				}
				return xlsChartSerie;
			}
			}
		}

		// Token: 0x06001F2F RID: 7983 RVA: 0x0010F04C File Offset: 0x0010E04C
		private void ᜄ(XmlReader A_0, XlsChart A_1, RelationsCollection A_2, Dictionary<int, int> A_3, spr\u2306 A_4)
		{
			int num = 5;
			int num2 = 5;
			for (;;)
			{
				List<XlsChartSerie> list;
				switch (num2)
				{
				case 0:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 6;
						continue;
					}
					num2 = 1;
					continue;
				case 1:
					if (A_0.LocalName == RecordTableEnumerator.b("娺䔼瘾╀", num))
					{
						num2 = 12;
						continue;
					}
					A_0.Skip();
					num2 = 10;
					continue;
				case 2:
					if (A_1 == null)
					{
						if (true)
						{
						}
						num2 = 11;
						continue;
					}
					num2 = 7;
					continue;
				case 3:
					goto IL_0186;
				case 4:
					goto IL_0130;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_015D;
					default:
						goto IL_01C6;
					}
					break;
				case 7:
					goto IL_015D;
				case 8:
					goto IL_0058;
				case 9:
					goto IL_0130;
				case 10:
					goto IL_0130;
				case 11:
					goto IL_00CE;
				case 12:
					this.ᜀ(A_0, list, A_3);
					num2 = 9;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 2;
				continue;
				IL_015D:
				if (A_0.LocalName != RecordTableEnumerator.b("场吼儾⑀灂ńцⅈ⩊㽌㭎", num))
				{
					num2 = 3;
					continue;
				}
				A_0.Read();
				list = new List<XlsChartSerie>();
				this.ᜀ(A_0, A_1, true, A_2, list, A_4);
				num2 = 4;
				continue;
				IL_0130:
				num2 = 0;
			}
			IL_0058:
			throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
			IL_00CE:
			throw new ArgumentNullException(RecordTableEnumerator.b("堺唼帾㍀㝂", num));
			IL_0186:
			throw new XmlException(RecordTableEnumerator.b("渺匼娾㥀㍂⁄⑆㵈⹊⥌潎⥐㹒㥔睖ⵘ㩚㩜煞", num));
			IL_01C6:
			if (false)
			{
			}
			A_0.Read();
		}

		// Token: 0x06001F30 RID: 7984 RVA: 0x0010F22C File Offset: 0x0010E22C
		private void ᜃ(XmlReader A_0, XlsChart A_1, RelationsCollection A_2, Dictionary<int, int> A_3, spr\u2306 A_4)
		{
			int num = 18;
			switch (0)
			{
			default:
			{
				int num2 = 18;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 9;
						continue;
					case 1:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("⁇⍉K⅍❏ṑ㵓㡕㵗⥙", num)))
						{
							num2 = 12;
							continue;
						}
						XlsChartSerie xlsChartSerie;
						this.ᜃ(A_0, xlsChartSerie);
						num2 = 7;
						continue;
					}
					case 2:
						num2 = 19;
						continue;
					case 3:
						goto IL_0247;
					case 4:
						goto IL_026C;
					case 5:
						num2 = 11;
						continue;
					case 6:
						goto IL_0247;
					case 7:
						goto IL_0247;
					case 8:
					{
						bool flag;
						if (flag)
						{
							num2 = 25;
							continue;
						}
						goto IL_0247;
					}
					case 9:
					{
						XlsChartSerie xlsChartSerie;
						if (xlsChartSerie != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_01B7;
					}
					case 10:
						goto IL_0247;
					case 11:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("╇⭉㹋╍㕏⁑", num)))
						{
							num2 = 28;
							continue;
						}
						bool flag = spr\u1AA0.ᜃ(A_0);
						num2 = 8;
						continue;
					}
					case 12:
						num2 = 29;
						continue;
					case 13:
						num2 = 22;
						continue;
					case 14:
						num2 = 17;
						continue;
					case 15:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 0;
							continue;
						}
						goto IL_01B7;
					case 16:
						goto IL_0304;
					case 17:
						goto IL_0233;
					case 19:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 13;
							continue;
						}
						goto IL_0233;
					}
					case 20:
						goto IL_0247;
					case 21:
						goto IL_00B6;
					case 22:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("㵇㩉ࡋ⅍❏㱑ᙓ㝕⩗⥙", num)))
						{
							num2 = 5;
							continue;
						}
						XlsChartSerie xlsChartSerie;
						this.ᜁ(A_0, xlsChartSerie, A_2);
						num2 = 6;
						continue;
					}
					case 23:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 4;
							continue;
						}
						num2 = 15;
						continue;
					case 24:
						goto IL_0247;
					case 25:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0102;
						default:
						{
							if (false)
							{
							}
							XlsChartSerie xlsChartSerie;
							XlsChartSerieDataFormat xlsChartSerieDataFormat = (XlsChartSerieDataFormat)xlsChartSerie.Format;
							xlsChartSerieDataFormat.MarkerFormat;
							num2 = 20;
							continue;
						}
						}
						break;
					case 26:
						goto IL_0247;
					case 27:
					{
						if (A_1 == null)
						{
							num2 = 16;
							continue;
						}
						A_0.Read();
						List<XlsChartSerie> list = new List<XlsChartSerie>();
						XlsChartSerie xlsChartSerie = this.ᜀ(A_0, A_1, false, A_2, list, A_4);
						bool flag = false;
						num2 = 24;
						continue;
					}
					case 28:
						num2 = 1;
						continue;
					case 29:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("⥇㉉Ջ⩍", num)))
						{
							goto IL_0102;
						}
						List<XlsChartSerie> list;
						this.ᜀ(A_0, list, A_3);
						num2 = 3;
						continue;
					}
					}
					if (A_0 == null)
					{
						num2 = 21;
						continue;
					}
					num2 = 27;
					continue;
					IL_0102:
					num2 = 14;
					continue;
					IL_01B7:
					if (true)
					{
					}
					A_0.Skip();
					num2 = 10;
					continue;
					IL_0233:
					A_0.Skip();
					num2 = 26;
					continue;
					IL_0247:
					num2 = 23;
				}
				IL_00B6:
				throw new ArgumentNullException(RecordTableEnumerator.b("㩇⽉ⵋ⩍㕏⁑", num));
				IL_026C:
				A_0.Read();
				return;
				IL_0304:
				throw new ArgumentNullException(RecordTableEnumerator.b("⭇≉ⵋ㱍\u244f", num));
			}
			}
		}

		// Token: 0x06001F31 RID: 7985 RVA: 0x0010F5F0 File Offset: 0x0010E5F0
		private void ᜅ(XmlReader A_0, XlsChart A_1, RelationsCollection A_2, Dictionary<int, int> A_3)
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				int num2 = 6;
				for (;;)
				{
					List<XlsChartSerie> list;
					switch (num2)
					{
					case 0:
						goto IL_0327;
					case 1:
						num2 = 3;
						continue;
					case 2:
					{
						string localName;
						int num3;
						if (spr\u22D2.ᝀ.TryGetValue(localName, out num3))
						{
							num2 = 22;
							continue;
						}
						goto IL_01B8;
					}
					case 3:
						if (spr\u22D2.ᝀ == null)
						{
							num2 = 9;
							continue;
						}
						goto IL_02F5;
					case 4:
						goto IL_02F5;
					case 5:
						goto IL_034C;
					case 7:
						num2 = 23;
						continue;
					case 8:
						goto IL_0327;
					case 9:
						spr\u22D2.ᝀ = new Dictionary<string, int>(6)
						{
							{
								RecordTableEnumerator.b("䴺尼䴾㡀B⩄⭆♈㥊㹌", num),
								0
							},
							{
								RecordTableEnumerator.b("䠺堼䴾", num),
								1
							},
							{
								RecordTableEnumerator.b("夺䠼崾⍀⽂⁄ᑆ⩈⩊⅌⩎", num),
								2
							},
							{
								RecordTableEnumerator.b("䠺唼倾㙀\u0d42⁄⁆\u0b48㹊⽌ⵎ㵐㙒♔", num),
								3
							},
							{
								RecordTableEnumerator.b("䠺吼䔾⑀ᅂ⁄㝆㭈⹊㹌⩎㽐❒♔", num),
								4
							},
							{
								RecordTableEnumerator.b("娺䔼瘾╀", num),
								5
							}
						};
						num2 = 4;
						continue;
					case 10:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 5;
							continue;
						}
						num2 = 29;
						continue;
					case 11:
						goto IL_0327;
					case 12:
						goto IL_0327;
					case 13:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_01B8;
					}
					case 14:
						goto IL_0327;
					case 15:
						goto IL_0327;
					case 16:
						num2 = 13;
						continue;
					case 17:
						goto IL_0327;
					case 18:
						goto IL_00BA;
					case 19:
						goto IL_02B0;
					case 20:
						goto IL_0327;
					case 21:
						goto IL_0327;
					case 22:
						num2 = 30;
						continue;
					case 23:
						goto IL_01B8;
					case 24:
						goto IL_03D1;
					case 25:
					{
						if (A_0.LocalName != RecordTableEnumerator.b("夺䠼崾⍀⽂⁄цⅈ⩊㽌㭎", num))
						{
							num2 = 24;
							continue;
						}
						A_0.Read();
						XlsChartSerie xlsChartSerie = null;
						list = new List<XlsChartSerie>();
						num2 = 11;
						continue;
					}
					case 26:
						num2 = 19;
						continue;
					case 27:
						if (A_1 == null)
						{
							num2 = 26;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_012A;
						default:
							if (false)
							{
							}
							num2 = 25;
							continue;
						}
						break;
					case 28:
					{
						IChartFormat chartFormat;
						string text;
						chartFormat.SizeRepresents = ((text == RecordTableEnumerator.b("娺似娾\u2040", num)) ? BubbleSizeType.Area : BubbleSizeType.Width);
						num2 = 0;
						continue;
					}
					case 29:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 16;
							continue;
						}
						A_0.Skip();
						num2 = 17;
						continue;
					case 30:
					{
						int num3;
						switch (num3)
						{
						case 0:
							spr\u1AA0.ᜃ(A_0);
							num2 = 12;
							continue;
						case 1:
						{
							XlsChartSerie xlsChartSerie = this.ᜀ(A_0, A_1, A_2);
							list.Add(xlsChartSerie);
							num2 = 14;
							continue;
						}
						case 2:
						{
							int num4 = spr\u1AA0.ᜂ(A_0);
							XlsChartSerie xlsChartSerie;
							IChartFormat chartFormat = xlsChartSerie.Format.Options;
							chartFormat.BubbleScale = num4;
							num2 = 15;
							continue;
						}
						case 3:
						{
							bool flag = spr\u1AA0.ᜃ(A_0);
							XlsChartSerie xlsChartSerie;
							IChartFormat chartFormat = xlsChartSerie.Format.Options;
							chartFormat.ShowNegativeBubbles = flag;
							num2 = 8;
							continue;
						}
						case 4:
						{
							string text = spr\u1AA0.ᜄ(A_0);
							XlsChartSerie xlsChartSerie;
							IChartFormat chartFormat = xlsChartSerie.Format.Options;
							num2 = 28;
							continue;
						}
						case 5:
							goto IL_012A;
						default:
							num2 = 7;
							continue;
						}
						break;
					}
					}
					if (A_0 == null)
					{
						num2 = 18;
						continue;
					}
					num2 = 27;
					continue;
					IL_012A:
					if (true)
					{
					}
					this.ᜀ(A_0, list, A_3);
					num2 = 20;
					continue;
					IL_01B8:
					A_0.Skip();
					num2 = 21;
					continue;
					IL_02F5:
					num2 = 2;
					continue;
					IL_0327:
					num2 = 10;
				}
				IL_00BA:
				throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
				IL_02B0:
				throw new ArgumentNullException(RecordTableEnumerator.b("堺唼帾㍀㝂", num));
				IL_034C:
				A_0.Read();
				return;
				IL_03D1:
				throw new XmlException(RecordTableEnumerator.b("渺匼娾㥀㍂⁄⑆㵈⹊⥌潎⥐㹒㥔睖ⵘ㩚㩜煞", num));
			}
			}
		}

		// Token: 0x06001F32 RID: 7986 RVA: 0x0010FAAC File Offset: 0x0010EAAC
		private void ᜄ(XmlReader A_0, XlsChart A_1, RelationsCollection A_2, Dictionary<int, int> A_3)
		{
			int num = 13;
			int num2 = 0;
			for (;;)
			{
				bool flag;
				switch (num2)
				{
				case 1:
					goto IL_012E;
				case 2:
					if (A_0.LocalName == RecordTableEnumerator.b("≂㵄ๆⵈ", num))
					{
						num2 = 12;
						continue;
					}
					A_0.Skip();
					num2 = 1;
					continue;
				case 3:
					goto IL_0107;
				case 4:
					goto IL_006B;
				case 5:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 13;
						continue;
					}
					num2 = 2;
					continue;
				case 6:
					if (A_0.LocalName == RecordTableEnumerator.b("あい㕆⽈⩊⹌⩎ቐ㭒㑔╖ⵘ", num))
					{
						num2 = 15;
						continue;
					}
					num2 = 11;
					continue;
				case 7:
					goto IL_0109;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009E;
					default:
						if (false)
						{
						}
						flag = true;
						num2 = 10;
						continue;
					}
					break;
				case 9:
					goto IL_012E;
				case 10:
					goto IL_0109;
				case 11:
					if (A_0.LocalName == RecordTableEnumerator.b("あい㕆⽈⩊⹌⩎扐\u1752ᙔ㽖㡘⥚⥜", num))
					{
						num2 = 8;
						continue;
					}
					goto IL_01F6;
				case 12:
					goto IL_009E;
				case 13:
					goto IL_0151;
				case 14:
					goto IL_012E;
				case 15:
					flag = false;
					num2 = 7;
					continue;
				case 16:
					if (true)
					{
					}
					if (A_1 == null)
					{
						num2 = 3;
						continue;
					}
					num2 = 6;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 16;
				continue;
				IL_009E:
				List<XlsChartSerie> list;
				this.ᜀ(A_0, list, A_3);
				num2 = 14;
				continue;
				IL_0109:
				A_0.Read();
				list = new List<XlsChartSerie>();
				this.ᜀ(A_0, A_1, flag, A_2, list);
				num2 = 9;
				continue;
				IL_012E:
				num2 = 5;
			}
			IL_006B:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⁄♆ⵈ⹊㽌", num));
			IL_0107:
			throw new ArgumentNullException(RecordTableEnumerator.b("⁂ⵄ♆㭈㽊", num));
			IL_0151:
			A_0.Skip();
			return;
			IL_01F6:
			throw new XmlException(RecordTableEnumerator.b("ᙂ⭄≆ㅈ㭊⡌ⱎ═㙒ㅔ睖⅘㙚ㅜ罞ᕠɢɤ䥦", num));
		}

		// Token: 0x06001F33 RID: 7987 RVA: 0x0010FCF0 File Offset: 0x0010ECF0
		private void ᜀ(XmlReader A_0, XlsChart A_1, bool A_2, RelationsCollection A_3, List<XlsChartSerie> A_4)
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				int num2 = 13;
				for (;;)
				{
					bool flag;
					bool flag2;
					switch (num2)
					{
					case 0:
						goto IL_015E;
					case 1:
						goto IL_028A;
					case 2:
						if (A_1 == null)
						{
							num2 = 1;
							continue;
						}
						flag = true;
						flag2 = false;
						num2 = 14;
						continue;
					case 3:
						num2 = 20;
						continue;
					case 4:
						A_1.PivotChartType = this.ᜀ(flag2, A_2);
						num2 = 7;
						continue;
					case 5:
						if (A_1.HasPivotTable)
						{
							num2 = 4;
							continue;
						}
						return;
					case 6:
						goto IL_010D;
					case 7:
						goto IL_01F7;
					case 8:
						num2 = 23;
						continue;
					case 9:
						num2 = 25;
						continue;
					case 10:
						goto IL_00B5;
					case 11:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("㉀♂㝄", num)))
						{
							num2 = 3;
							continue;
						}
						ExcelChartType excelChartType = this.ᜀ(flag2, A_2);
						XlsChartSerie xlsChartSerie = this.ᜁ(A_0, A_1, excelChartType, A_3);
						A_4.Add(xlsChartSerie);
						num2 = 15;
						continue;
					}
					case 12:
						num2 = 22;
						continue;
					case 14:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00CA;
						default:
							if (false)
							{
							}
							goto IL_010D;
						}
						break;
					case 15:
						goto IL_010D;
					case 16:
						goto IL_010D;
					case 17:
						goto IL_00BA;
					case 18:
						goto IL_010D;
					case 19:
						goto IL_010D;
					case 20:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("⍀≂⭄⍆\u0f48♊㥌㱎", num)))
						{
							num2 = 26;
							continue;
						}
						this.ᜁ(A_0, A_1);
						num2 = 16;
						continue;
					}
					case 21:
						if (A_0.NodeType != XmlNodeType.EndElement)
						{
							num2 = 9;
							continue;
						}
						goto IL_015E;
					case 22:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_00BA;
					}
					case 23:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("㙀⩂㝄≆⽈㥊ⱌ≎㑐", num)))
						{
							num2 = 24;
							continue;
						}
						goto IL_00CA;
					}
					case 24:
						num2 = 11;
						continue;
					case 25:
						if (!flag)
						{
							num2 = 0;
							continue;
						}
						num2 = 27;
						continue;
					case 26:
						num2 = 17;
						continue;
					case 27:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 12;
							continue;
						}
						A_0.Skip();
						num2 = 19;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 10;
						continue;
					}
					num2 = 2;
					continue;
					IL_00BA:
					flag = false;
					num2 = 18;
					continue;
					IL_00CA:
					flag2 = spr\u1AA0.ᜃ(A_0);
					num2 = 6;
					continue;
					IL_010D:
					num2 = 21;
					continue;
					IL_015E:
					num2 = 5;
				}
				IL_00B5:
				throw new ArgumentNullException(RecordTableEnumerator.b("㍀♂⑄⍆ⱈ㥊", num));
				IL_01F7:
				return;
				IL_028A:
				if (true)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("≀⭂⑄㕆㵈", num));
			}
			}
		}

		// Token: 0x06001F34 RID: 7988 RVA: 0x00110044 File Offset: 0x0010F044
		private void ᜁ(XmlReader A_0, XlsChart A_1)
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
			A_1.PreservedBandFormats = ShapeParser.ReadNodeAsStream(A_0);
		}

		// Token: 0x06001F35 RID: 7989 RVA: 0x0011008C File Offset: 0x0010F08C
		private ExcelChartType ᜀ(bool A_0, bool A_1)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_008A:
				if (true)
				{
				}
				num = 2;
				break;
			default:
				if (false)
				{
				}
				num = 7;
				break;
			}
			ExcelChartType excelChartType3;
			for (;;)
			{
				ExcelChartType excelChartType;
				ExcelChartType excelChartType2;
				switch (num)
				{
				case 0:
					excelChartType = ExcelChartType.Surface3DNoColor;
					goto IL_00D6;
				case 1:
					goto IL_00AA;
				case 2:
					excelChartType = ExcelChartType.SurfaceContourNoColor;
					goto IL_00D6;
				case 3:
					num = 11;
					continue;
				case 4:
					excelChartType2 = ExcelChartType.Surface3D;
					goto IL_009E;
				case 5:
					num = 10;
					continue;
				case 6:
					return excelChartType3;
				case 8:
					goto IL_00C5;
				case 9:
					if (!A_1)
					{
						num = 5;
						continue;
					}
					num = 4;
					continue;
				case 10:
					excelChartType2 = ExcelChartType.SurfaceContour;
					goto IL_009E;
				case 11:
					if (!A_1)
					{
						num = 8;
						continue;
					}
					num = 0;
					continue;
				}
				if (A_0)
				{
					num = 3;
					continue;
				}
				num = 9;
				continue;
				IL_009E:
				excelChartType3 = excelChartType2;
				num = 1;
				continue;
				IL_00D6:
				excelChartType3 = excelChartType;
				num = 6;
			}
			IL_00AA:
			return excelChartType3;
			IL_00C5:
			goto IL_008A;
		}

		// Token: 0x06001F36 RID: 7990 RVA: 0x00110198 File Offset: 0x0010F198
		private void ᜂ(XmlReader A_0, XlsChart A_1, RelationsCollection A_2, Dictionary<int, int> A_3, spr\u2306 A_4)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num2 = 32;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 6;
						continue;
					case 1:
					{
						ExcelChartType excelChartType;
						A_1.PivotChartType = excelChartType;
						num2 = 27;
						continue;
					}
					case 2:
						if (true)
						{
						}
						goto IL_033C;
					case 3:
						num2 = 8;
						continue;
					case 4:
						goto IL_0223;
					case 5:
						num2 = 12;
						continue;
					case 6:
						if (A_1.HasPivotTable)
						{
							num2 = 1;
							continue;
						}
						goto IL_0445;
					case 7:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("㘿⍁㙃㽅\u0b47╉⁋⅍≏⅑", num)))
						{
							num2 = 3;
							continue;
						}
						bool flag = spr\u1AA0.ᜃ(A_0);
						num2 = 10;
						continue;
					}
					case 8:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("㌿❁㙃", num)))
						{
							num2 = 23;
							continue;
						}
						ExcelChartType excelChartType;
						XlsChartSerie xlsChartSerie = this.ᜀ(A_0, A_1, excelChartType, A_2, A_4);
						List<XlsChartSerie> list;
						list.Add(xlsChartSerie);
						num2 = 15;
						continue;
					}
					case 9:
					{
						XlsChartSerie xlsChartSerie;
						xlsChartSerie.Format.Options.IsVaryColor = true;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03CE;
						default:
							if (false)
							{
							}
							num2 = 16;
							continue;
						}
						break;
					}
					case 10:
						goto IL_0223;
					case 11:
						num2 = 7;
						continue;
					case 12:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 31;
							continue;
						}
						goto IL_033C;
					}
					case 13:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 5;
							continue;
						}
						A_0.Skip();
						num2 = 17;
						continue;
					case 14:
						num2 = 2;
						continue;
					case 15:
					{
						bool flag;
						if (flag)
						{
							num2 = 9;
							continue;
						}
						goto IL_0223;
					}
					case 16:
						goto IL_0223;
					case 17:
						goto IL_0223;
					case 18:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("ℿ㩁\u0d43≅", num)))
						{
							num2 = 14;
							continue;
						}
						List<XlsChartSerie> list;
						this.ᜀ(A_0, list, A_3);
						num2 = 28;
						continue;
					}
					case 19:
						goto IL_0223;
					case 20:
						goto IL_00C2;
					case 21:
					{
						if (A_0.LocalName != RecordTableEnumerator.b("㈿⍁⁃❅㩇\u0949\u244b⽍≏♑", num))
						{
							num2 = 24;
							continue;
						}
						A_0.Read();
						ExcelChartType excelChartType = ExcelChartType.Radar;
						bool flag = false;
						List<XlsChartSerie> list = new List<XlsChartSerie>();
						num2 = 19;
						continue;
					}
					case 22:
						goto IL_0223;
					case 23:
						goto IL_03CE;
					case 24:
						goto IL_02E6;
					case 25:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 0;
							continue;
						}
						num2 = 13;
						continue;
					case 26:
						goto IL_0424;
					case 27:
						goto IL_0260;
					case 28:
						goto IL_0223;
					case 29:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("㈿⍁⁃❅㩇᥉㡋㝍㱏㝑", num)))
						{
							num2 = 11;
							continue;
						}
						string text = spr\u1AA0.ᜄ(A_0);
						XLSXRadarStyle xlsxradarStyle = (XLSXRadarStyle)Enum.Parse(typeof(XLSXRadarStyle), text, true);
						ExcelChartType excelChartType = (ExcelChartType)xlsxradarStyle;
						num2 = 22;
						continue;
					}
					case 30:
						if (A_1 == null)
						{
							num2 = 26;
							continue;
						}
						num2 = 21;
						continue;
					case 31:
						num2 = 29;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 20;
						continue;
					}
					num2 = 30;
					continue;
					IL_0223:
					num2 = 25;
					continue;
					IL_033C:
					A_0.Skip();
					num2 = 4;
					continue;
					IL_03CE:
					num2 = 18;
				}
				IL_00C2:
				throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
				IL_0260:
				goto IL_0445;
				IL_02E6:
				throw new XmlException(RecordTableEnumerator.b("ᔿⱁ⅃㹅㡇⽉⽋㩍㕏㙑瑓⹕㕗㙙籛⩝şա䩣", num));
				IL_0424:
				throw new ArgumentNullException(RecordTableEnumerator.b("⌿⩁╃㑅㱇", num));
				IL_0445:
				A_0.Read();
				return;
			}
			}
		}

		// Token: 0x06001F37 RID: 7991 RVA: 0x001105F4 File Offset: 0x0010F5F4
		private void ᜁ(XmlReader A_0, XlsChart A_1, RelationsCollection A_2, Dictionary<int, int> A_3, spr\u2306 A_4)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				int num2 = 14;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (A_0.LocalName != RecordTableEnumerator.b("䨸堺尼䬾㕀♂㝄цⅈ⩊㽌㭎", num))
						{
							num2 = 13;
							continue;
						}
						A_0.Read();
						ExcelChartType excelChartType = ExcelChartType.ScatterMarkers;
						bool flag = false;
						XlsChartSerie xlsChartSerie = null;
						List<XlsChartSerie> list = new List<XlsChartSerie>();
						num2 = 32;
						continue;
					}
					case 1:
						num2 = 3;
						continue;
					case 2:
						goto IL_0238;
					case 3:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 17;
							continue;
						}
						goto IL_0224;
					}
					case 4:
						goto IL_0238;
					case 5:
						num2 = 26;
						continue;
					case 6:
						goto IL_025D;
					case 7:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 1;
							continue;
						}
						A_0.Skip();
						num2 = 29;
						continue;
					case 8:
						num2 = 21;
						continue;
					case 9:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("䰸䬺礼倾㙀ⵂ\u0744♆㭈㡊", num)))
						{
							num2 = 5;
							continue;
						}
						XlsChartSerie xlsChartSerie;
						this.ᜁ(A_0, xlsChartSerie, A_2);
						num2 = 11;
						continue;
					}
					case 10:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("伸娺似䘾ɀⱂ⥄⡆㭈㡊", num)))
						{
							num2 = 8;
							continue;
						}
						bool flag = spr\u1AA0.ᜃ(A_0);
						num2 = 30;
						continue;
					}
					case 11:
						goto IL_0238;
					case 12:
						goto IL_0238;
					case 13:
						goto IL_02E3;
					case 15:
						goto IL_0238;
					case 16:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 6;
							continue;
						}
						num2 = 7;
						continue;
					case 17:
						num2 = 22;
						continue;
					case 18:
						goto IL_0422;
					case 19:
						if (A_1 == null)
						{
							num2 = 18;
							continue;
						}
						num2 = 0;
						continue;
					case 20:
						num2 = 31;
						continue;
					case 21:
					{
						string localName;
						if (localName == RecordTableEnumerator.b("䨸帺似", num))
						{
							ExcelChartType excelChartType;
							XlsChartSerie xlsChartSerie = this.ᜁ(A_0, A_1, excelChartType, A_2, A_4);
							List<XlsChartSerie> list;
							list.Add(xlsChartSerie);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num2 = 28;
								continue;
							}
						}
						num2 = 24;
						continue;
					}
					case 22:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("䨸堺尼䬾㕀♂㝄ᑆ㵈㉊⅌⩎", num)))
						{
							num2 = 27;
							continue;
						}
						string text = spr\u1AA0.ᜄ(A_0);
						XLSXScatterStyle xlsxscatterStyle = (XLSXScatterStyle)Enum.Parse(typeof(XLSXScatterStyle), text, false);
						ExcelChartType excelChartType = (ExcelChartType)xlsxscatterStyle;
						num2 = 12;
						continue;
					}
					case 23:
						goto IL_00C2;
					case 24:
						num2 = 9;
						continue;
					case 25:
					{
						XlsChartSerie xlsChartSerie;
						xlsChartSerie.Format.Options.IsVaryColor = true;
						num2 = 15;
						continue;
					}
					case 26:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("堸䌺琼嬾", num)))
						{
							num2 = 20;
							continue;
						}
						List<XlsChartSerie> list;
						this.ᜀ(A_0, list, A_3);
						num2 = 4;
						continue;
					}
					case 27:
						num2 = 10;
						continue;
					case 28:
					{
						bool flag;
						if (flag)
						{
							num2 = 25;
							continue;
						}
						goto IL_0238;
					}
					case 29:
						goto IL_0238;
					case 30:
						goto IL_0238;
					case 31:
						goto IL_0224;
					case 32:
						goto IL_0238;
					}
					if (A_0 == null)
					{
						num2 = 23;
						continue;
					}
					num2 = 19;
					continue;
					IL_0224:
					A_0.Skip();
					num2 = 2;
					continue;
					IL_0238:
					num2 = 16;
				}
				IL_00C2:
				throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
				IL_025D:
				if (true)
				{
				}
				A_0.Read();
				return;
				IL_02E3:
				throw new XmlException(RecordTableEnumerator.b("永唺堼䜾ㅀ♂♄㍆ⱈ⽊浌㝎㱐㽒畔⍖㡘㱚獜", num));
				IL_0422:
				throw new ArgumentNullException(RecordTableEnumerator.b("娸区尼䴾㕀", num));
			}
			}
		}

		// Token: 0x06001F38 RID: 7992 RVA: 0x00110A5C File Offset: 0x0010FA5C
		private void ᜃ(XmlReader A_0, XlsChart A_1, RelationsCollection A_2, Dictionary<int, int> A_3)
		{
			int num = 2;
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
						switch (num2)
						{
						case 0:
						{
							string localName;
							if (!(localName == RecordTableEnumerator.b("帷匹主䴽㐿ᅁ⡃⽅⭇⽉\u0d4b⁍㝏", num)))
							{
								num2 = 16;
								continue;
							}
							XlsChartSerie xlsChartSerie;
							IChartFormat options = xlsChartSerie.Format.Options;
							options.FirstSliceAngle = spr\u1AA0.ᜂ(A_0);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0009;
							default:
								if (false)
								{
								}
								num2 = 5;
								continue;
							}
							break;
						}
						case 1:
						{
							if (A_0.LocalName != RecordTableEnumerator.b("䠷匹夻紽⠿⍁㙃㉅", num))
							{
								num2 = 12;
								continue;
							}
							A_0.Read();
							List<XlsChartSerie> list = new List<XlsChartSerie>();
							XlsChartSerie xlsChartSerie = this.ᜀ(A_0, A_1, ExcelChartType.Pie, A_2, list);
							num2 = 18;
							continue;
						}
						case 3:
						{
							string localName;
							if (!(localName == RecordTableEnumerator.b("夷䈹画娽", num)))
							{
								num2 = 10;
								continue;
							}
							List<XlsChartSerie> list;
							this.ᜀ(A_0, list, A_3);
							num2 = 7;
							continue;
						}
						case 4:
							num2 = 0;
							continue;
						case 5:
							goto IL_0160;
						case 6:
							goto IL_01EE;
						case 7:
							goto IL_0160;
						case 8:
							goto IL_008B;
						case 9:
							goto IL_011C;
						case 10:
							num2 = 6;
							continue;
						case 11:
							goto IL_0160;
						case 12:
							goto IL_01EC;
						case 13:
							if (A_1 == null)
							{
								num2 = 9;
								continue;
							}
							num2 = 1;
							continue;
						case 14:
							if (A_0.NodeType == XmlNodeType.EndElement)
							{
								num2 = 15;
								continue;
							}
							num2 = 17;
							continue;
						case 15:
							goto IL_0182;
						case 16:
							num2 = 3;
							continue;
						case 17:
						{
							if (true)
							{
							}
							string localName;
							if ((localName = A_0.LocalName) != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_01EE;
						}
						case 18:
							goto IL_0160;
						}
						if (A_0 == null)
						{
							num2 = 8;
							continue;
						}
						num2 = 13;
						continue;
						IL_0160:
						num2 = 14;
						continue;
						IL_01EE:
						A_0.Skip();
						num2 = 11;
					}
					break;
				}
				}
			}
			IL_008B:
			throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
			IL_011C:
			throw new ArgumentNullException(RecordTableEnumerator.b("嬷刹崻䰽㐿", num));
			IL_0182:
			A_0.Read();
			return;
			IL_01EC:
			throw new XmlException(RecordTableEnumerator.b("洷吹夻䘽〿❁❃㉅ⵇ⹉汋㙍㵏㹑瑓≕㥗㵙牛", num));
		}

		// Token: 0x06001F39 RID: 7993 RVA: 0x00110D00 File Offset: 0x0010FD00
		private void ᜂ(XmlReader A_0, XlsChart A_1, RelationsCollection A_2, Dictionary<int, int> A_3)
		{
			int num = 18;
			int num2 = 11;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0125;
				case 1:
					goto IL_0125;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0050;
					default:
						goto IL_015B;
					}
					break;
				case 3:
					if (A_0.LocalName == RecordTableEnumerator.b("⥇㉉Ջ⩍", num))
					{
						num2 = 10;
						continue;
					}
					A_0.Skip();
					if (true)
					{
					}
					num2 = 1;
					continue;
				case 4:
				{
					if (A_0.LocalName != RecordTableEnumerator.b("㡇⍉⥋絍ᑏᅑ㱓㝕⩗⹙", num))
					{
						num2 = 9;
						continue;
					}
					A_0.Read();
					List<XlsChartSerie> list = new List<XlsChartSerie>();
					this.ᜀ(A_0, A_1, ExcelChartType.Pie3D, A_2, list);
					num2 = 12;
					continue;
				}
				case 5:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 2;
						continue;
					}
					num2 = 3;
					continue;
				case 6:
					if (A_1 == null)
					{
						num2 = 8;
						continue;
					}
					num2 = 4;
					continue;
				case 7:
					goto IL_0058;
				case 8:
					goto IL_00BB;
				case 9:
					goto IL_0197;
				case 10:
				{
					List<XlsChartSerie> list;
					this.ᜀ(A_0, list, A_3);
					num2 = 0;
					continue;
				}
				case 12:
					goto IL_0125;
				}
				goto IL_004D;
				IL_0050:
				num2 = 7;
				continue;
				IL_004D:
				if (A_0 == null)
				{
					goto IL_0050;
				}
				num2 = 6;
				continue;
				IL_0125:
				num2 = 5;
			}
			IL_0058:
			throw new ArgumentNullException(RecordTableEnumerator.b("㩇⽉ⵋ⩍㕏⁑", num));
			IL_00BB:
			throw new ArgumentNullException(RecordTableEnumerator.b("⭇≉ⵋ㱍\u244f", num));
			IL_015B:
			if (false)
			{
			}
			A_0.Read();
			return;
			IL_0197:
			throw new XmlException(RecordTableEnumerator.b("ᵇ⑉⥋㙍⁏㝑㝓≕㵗㹙籛♝ൟ\u0e61䑣ብ१൩䉫", num));
		}

		// Token: 0x06001F3A RID: 7994 RVA: 0x00110EE0 File Offset: 0x0010FEE0
		private void ᜁ(XmlReader A_0, XlsChart A_1, RelationsCollection A_2, Dictionary<int, int> A_3)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				int num2 = 21;
				for (;;)
				{
					ExcelChartType excelChartType;
					ExcelChartType excelChartType2;
					switch (num2)
					{
					case 0:
						if (A_1.HasPivotTable)
						{
							num2 = 5;
							continue;
						}
						goto IL_0642;
					case 1:
					{
						int? num3;
						if (num3 != null)
						{
							num2 = 15;
							continue;
						}
						goto IL_05CA;
					}
					case 2:
						goto IL_022C;
					case 3:
						goto IL_05FF;
					case 4:
						goto IL_022C;
					case 5:
						A_1.PivotChartType = excelChartType;
						num2 = 3;
						continue;
					case 6:
						num2 = 31;
						continue;
					case 7:
						num2 = 39;
						continue;
					case 8:
					{
						string text;
						if (!(text == RecordTableEnumerator.b("䠷匹夻", num)))
						{
							num2 = 25;
							continue;
						}
						num2 = 10;
						continue;
					}
					case 9:
					{
						if (true)
						{
						}
						XlsChartSerie xlsChartSerie;
						if (xlsChartSerie != null)
						{
							num2 = 36;
							continue;
						}
						goto IL_03A3;
					}
					case 10:
						excelChartType2 = ExcelChartType.PieOfPie;
						goto IL_053F;
					case 11:
						num2 = 1;
						continue;
					case 12:
						excelChartType2 = ExcelChartType.PieBar;
						goto IL_053F;
					case 13:
						if (A_1 == null)
						{
							num2 = 32;
							continue;
						}
						num2 = 28;
						continue;
					case 14:
						goto IL_022C;
					case 15:
					{
						int? num3;
						XlsChartSerie xlsChartSerie;
						xlsChartSerie.Format.Options.GapWidth = num3.Value;
						num2 = 23;
						continue;
					}
					case 16:
						num2 = 9;
						continue;
					case 17:
						goto IL_040C;
					case 18:
						goto IL_022C;
					case 19:
						goto IL_022C;
					case 20:
						goto IL_04F4;
					case 22:
						num2 = 17;
						continue;
					case 23:
						goto IL_05CA;
					case 24:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 11;
							continue;
						}
						num2 = 30;
						continue;
					case 25:
						num2 = 12;
						continue;
					case 26:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0392;
						default:
							if (false)
							{
							}
							goto IL_0371;
						}
						break;
					case 27:
						goto IL_022C;
					case 28:
					{
						if (A_0.LocalName != RecordTableEnumerator.b("圷尹氻圽┿Łⱃ❅㩇㹉", num))
						{
							num2 = 20;
							continue;
						}
						A_0.Read();
						excelChartType = ExcelChartType.PieOfPie;
						XlsChartSerie xlsChartSerie = null;
						List<XlsChartSerie> list = new List<XlsChartSerie>();
						int? num3 = null;
						num2 = 34;
						continue;
					}
					case 29:
						goto IL_022C;
					case 30:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 16;
							continue;
						}
						goto IL_03A3;
					case 31:
						if (spr\u22D2.ᝁ == null)
						{
							num2 = 37;
							continue;
						}
						goto IL_0371;
					case 32:
						goto IL_061F;
					case 33:
						goto IL_022C;
					case 34:
						goto IL_022C;
					case 35:
						goto IL_022C;
					case 36:
						num2 = 41;
						continue;
					case 37:
						spr\u22D2.ᝁ = new Dictionary<string, int>(10)
						{
							{
								RecordTableEnumerator.b("圷尹氻圽┿ᙁ㵃㙅ⵇ", num),
								0
							},
							{
								RecordTableEnumerator.b("丷嬹主䜽\u033fⵁ⡃⥅㩇㥉", num),
								1
							},
							{
								RecordTableEnumerator.b("䬷弹主", num),
								2
							},
							{
								RecordTableEnumerator.b("尷瘹帻刽㌿", num),
								3
							},
							{
								RecordTableEnumerator.b("強嬹䰻椽⤿♁ぃ⹅", num),
								4
							},
							{
								RecordTableEnumerator.b("䬷䨹倻圽㐿ᙁ㵃㙅ⵇ", num),
								5
							},
							{
								RecordTableEnumerator.b("䬷䨹倻圽㐿ቁ⭃㕅", num),
								6
							},
							{
								RecordTableEnumerator.b("䬷弹弻儽⸿♁ᑃ⽅ⵇ᥉╋㑍㕏", num),
								7
							},
							{
								RecordTableEnumerator.b("夷䈹画娽", num),
								8
							},
							{
								RecordTableEnumerator.b("䬷弹主爽⤿ⱁ⅃㕅", num),
								9
							}
						};
						num2 = 26;
						continue;
					case 38:
					{
						string localName;
						int num4;
						if (spr\u22D2.ᝁ.TryGetValue(localName, out num4))
						{
							goto IL_0392;
						}
						goto IL_040C;
					}
					case 39:
					{
						int num4;
						switch (num4)
						{
						case 0:
						{
							string text = spr\u1AA0.ᜄ(A_0);
							num2 = 8;
							continue;
						}
						case 1:
						case 2:
						case 3:
						{
							List<XlsChartSerie> list;
							XlsChartSerie xlsChartSerie = this.ᜀ(A_0, A_1, excelChartType, A_2, list);
							num2 = 18;
							continue;
						}
						case 4:
						{
							int? num3 = new int?(spr\u1AA0.ᜂ(A_0));
							num2 = 19;
							continue;
						}
						case 5:
						{
							string text2 = spr\u1AA0.ᜄ(A_0);
							XLSXSplitType xlsxsplitType = (XLSXSplitType)Enum.Parse(typeof(XLSXSplitType), text2, true);
							XlsChartSerie xlsChartSerie;
							IChartFormat chartFormat = xlsChartSerie.Format.Options;
							chartFormat.SplitType = (SplitType)xlsxsplitType;
							num2 = 4;
							continue;
						}
						case 6:
						{
							XlsChartSerie xlsChartSerie;
							IChartFormat chartFormat = xlsChartSerie.Format.Options;
							chartFormat.SplitValue = spr\u1AA0.ᜂ(A_0);
							num2 = 2;
							continue;
						}
						case 7:
						{
							XlsChartSerie xlsChartSerie;
							IChartFormat chartFormat = xlsChartSerie.Format.Options;
							chartFormat.PieSecondSize = spr\u1AA0.ᜂ(A_0);
							num2 = 14;
							continue;
						}
						case 8:
						{
							List<XlsChartSerie> list;
							this.ᜀ(A_0, list, A_3);
							num2 = 29;
							continue;
						}
						case 9:
							goto IL_040C;
						default:
							num2 = 22;
							continue;
						}
						break;
					}
					case 40:
						goto IL_00F0;
					case 41:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_040C;
					}
					}
					if (A_0 == null)
					{
						num2 = 40;
						continue;
					}
					num2 = 13;
					continue;
					IL_022C:
					num2 = 24;
					continue;
					IL_0371:
					num2 = 38;
					continue;
					IL_0392:
					num2 = 7;
					continue;
					IL_03A3:
					A_0.Skip();
					num2 = 27;
					continue;
					IL_040C:
					A_0.Skip();
					num2 = 33;
					continue;
					IL_053F:
					excelChartType = excelChartType2;
					num2 = 35;
					continue;
					IL_05CA:
					num2 = 0;
				}
				IL_00F0:
				throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
				IL_04F4:
				throw new XmlException(RecordTableEnumerator.b("洷吹夻䘽〿❁❃㉅ⵇ⹉汋㙍㵏㹑瑓≕㥗㵙牛", num));
				IL_05FF:
				goto IL_0642;
				IL_061F:
				throw new ArgumentNullException(RecordTableEnumerator.b("嬷刹崻䰽㐿", num));
				IL_0642:
				A_0.Read();
				return;
			}
			}
		}

		// Token: 0x06001F3B RID: 7995 RVA: 0x00111538 File Offset: 0x00110538
		private void ᜀ(XmlReader A_0, XlsChart A_1, RelationsCollection A_2, Dictionary<int, int> A_3, spr\u2306 A_4)
		{
			int num = 10;
			int num2 = 25;
			for (;;)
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
					switch (num2)
					{
					case 0:
						num2 = 8;
						continue;
					case 1:
						goto IL_02A3;
					case 2:
						goto IL_01F7;
					case 3:
						goto IL_020A;
					case 4:
						goto IL_020A;
					case 5:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("ℿ㩁\u0d43≅", num)))
						{
							num2 = 9;
							continue;
						}
						List<XlsChartSerie> list;
						this.ᜀ(A_0, list, A_3);
						num2 = 12;
						continue;
					}
					case 6:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("㌿❁㙃", num)))
						{
							num2 = 20;
							continue;
						}
						XlsChartSerie xlsChartSerie = this.ᜂ(A_0, A_1, ExcelChartType.Line, A_2, A_4);
						List<XlsChartSerie> list;
						list.Add(xlsChartSerie);
						num2 = 4;
						continue;
					}
					case 7:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 0;
							continue;
						}
						A_0.Skip();
						num2 = 19;
						continue;
					case 8:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 27;
							continue;
						}
						goto IL_01F7;
					}
					case 9:
						num2 = 2;
						continue;
					case 10:
						if (A_1 == null)
						{
							num2 = 1;
							continue;
						}
						num2 = 11;
						continue;
					case 11:
					{
						if (A_0.LocalName != RecordTableEnumerator.b("㌿㙁⭃╅⍇\u0949\u244b⽍≏♑", num))
						{
							num2 = 18;
							continue;
						}
						A_0.Read();
						XlsChartSerie xlsChartSerie = null;
						List<XlsChartSerie> list = new List<XlsChartSerie>();
						num2 = 24;
						continue;
					}
					case 12:
						goto IL_020A;
					case 13:
						goto IL_00C1;
					case 14:
						goto IL_020A;
					case 15:
						num2 = 5;
						continue;
					case 16:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 26;
							continue;
						}
						num2 = 7;
						continue;
					case 17:
						goto IL_020A;
					case 18:
						goto IL_0146;
					case 19:
						goto IL_020A;
					case 20:
						num2 = 23;
						continue;
					case 21:
						num2 = 22;
						continue;
					case 22:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("㔿㉁C⥅㽇⑉\u0e4b⽍≏⅑", num)))
						{
							num2 = 15;
							continue;
						}
						XlsChartSerie xlsChartSerie;
						this.ᜁ(A_0, xlsChartSerie, A_2);
						num2 = 14;
						continue;
					}
					case 23:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("⠿⭁ࡃ⥅㽇ى╋⁍㕏⅑", num)))
						{
							num2 = 21;
							continue;
						}
						XlsChartSerie xlsChartSerie;
						this.ᜃ(A_0, xlsChartSerie);
						num2 = 3;
						continue;
					}
					case 24:
						goto IL_0282;
					case 26:
						goto IL_022D;
					case 27:
						num2 = 6;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 13;
						continue;
					}
					num2 = 10;
					continue;
					IL_01F7:
					A_0.Skip();
					num2 = 17;
					continue;
				}
				IL_020A:
				num2 = 16;
				continue;
				IL_0282:
				goto IL_020A;
			}
			IL_00C1:
			throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
			IL_0146:
			throw new XmlException(RecordTableEnumerator.b("ᔿⱁ⅃㹅㡇⽉⽋㩍㕏㙑瑓⹕㕗㙙籛⩝şա䩣", num));
			IL_022D:
			A_0.Read();
			return;
			IL_02A3:
			throw new ArgumentNullException(RecordTableEnumerator.b("⌿⩁╃㑅㱇", num));
		}

		// Token: 0x06001F3C RID: 7996 RVA: 0x001118B4 File Offset: 0x001108B4
		private void ᜃ(XmlReader A_0, XlsChartSerie A_1)
		{
			int num = 4;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_0083;
				case 2:
					goto IL_0034;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (A_1 == null)
						{
							num2 = 1;
							continue;
						}
						goto IL_00A1;
					}
					break;
				}
				IL_0029:
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 3;
				continue;
				goto IL_0029;
			}
			IL_0034:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻弽\u243f❁㙃", num));
			IL_0083:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䤹夻䰽⤿❁㝃", num));
			IL_00A1:
			XlsChart parentChart = A_1.ParentChart;
			XlsChartFormat xlsChartFormat = parentChart.PrimaryFormats[A_1.ChartGroup];
			xlsChartFormat.LineStyle = DropLineStyleType.HiLow;
			A_0.Skip();
		}

		// Token: 0x06001F3D RID: 7997 RVA: 0x00111988 File Offset: 0x00110988
		private void ᜀ(XmlReader A_0, XlsChart A_1, RelationsCollection A_2, Dictionary<int, int> A_3)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				int num2 = 18;
				for (;;)
				{
					IChartFormat chartFormat;
					IChartFormat chartFormat2;
					switch (num2)
					{
					case 0:
						goto IL_03C6;
					case 1:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("嬼嘾㍀あㅄᑆ╈≊⹌⩎ၐ㵒㉔", num)))
						{
							num2 = 30;
							continue;
						}
						chartFormat.FirstSliceAngle = spr\u1AA0.ᜂ(A_0);
						num2 = 0;
						continue;
					}
					case 2:
						goto IL_0418;
					case 3:
						num2 = 9;
						continue;
					case 4:
						if (A_1 == null)
						{
							num2 = 6;
							continue;
						}
						num2 = 11;
						continue;
					case 5:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("唼倾ⵀ♂ᙄ⹆㍈⹊", num)))
						{
							num2 = 3;
							continue;
						}
						chartFormat.DoughnutHoleSize = spr\u1AA0.ᜂ(A_0);
						if (true)
						{
						}
						num2 = 19;
						continue;
					}
					case 6:
						goto IL_033B;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03C4;
						default:
							if (false)
							{
							}
							goto IL_03C6;
						}
						break;
					case 8:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 14;
							continue;
						}
						num2 = 28;
						continue;
					case 9:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("尼䜾ࡀ❂", num)))
						{
							num2 = 13;
							continue;
						}
						List<XlsChartSerie> list;
						this.ᜀ(A_0, list, A_3);
						num2 = 33;
						continue;
					}
					case 10:
						goto IL_00D8;
					case 11:
					{
						if (A_0.LocalName != RecordTableEnumerator.b("夼倾㑀⑂ⵄ⥆㱈㽊\u0e4c❎ぐ⅒⅔", num))
						{
							num2 = 24;
							continue;
						}
						A_0.Read();
						List<XlsChartSerie> list = new List<XlsChartSerie>();
						chartFormat = null;
						XlsChartSerie xlsChartSerie = this.ᜀ(A_0, A_1, ExcelChartType.Doughnut, A_2, list);
						num2 = 27;
						continue;
					}
					case 12:
						if (A_1.HasPivotTable)
						{
							num2 = 15;
							continue;
						}
						goto IL_0441;
					case 13:
						num2 = 21;
						continue;
					case 14:
						num2 = 32;
						continue;
					case 15:
						A_1.PivotChartType = ExcelChartType.Doughnut;
						num2 = 2;
						continue;
					case 16:
						num2 = 35;
						continue;
					case 17:
						num2 = 12;
						continue;
					case 19:
						goto IL_03C4;
					case 20:
						num2 = 34;
						continue;
					case 21:
						goto IL_03F0;
					case 22:
						goto IL_03C6;
					case 23:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 17;
							continue;
						}
						num2 = 26;
						continue;
					case 24:
						goto IL_0158;
					case 25:
						num2 = 8;
						continue;
					case 26:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 16;
							continue;
						}
						goto IL_02C5;
					case 27:
					{
						XlsChartSerie xlsChartSerie;
						if (xlsChartSerie != null)
						{
							num2 = 25;
							continue;
						}
						goto IL_03C6;
					}
					case 28:
					{
						XlsChartSerie xlsChartSerie;
						chartFormat2 = xlsChartSerie.Format.Options;
						goto IL_01AC;
					}
					case 29:
						num2 = 1;
						continue;
					case 30:
						num2 = 5;
						continue;
					case 31:
						goto IL_03C6;
					case 32:
						chartFormat2 = null;
						goto IL_01AC;
					case 33:
						goto IL_03C6;
					case 34:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 29;
							continue;
						}
						goto IL_03F0;
					}
					case 35:
					{
						XlsChartSerie xlsChartSerie;
						if (xlsChartSerie != null)
						{
							num2 = 20;
							continue;
						}
						goto IL_02C5;
					}
					}
					if (A_0 == null)
					{
						num2 = 10;
						continue;
					}
					num2 = 4;
					continue;
					IL_01AC:
					chartFormat = chartFormat2;
					num2 = 31;
					continue;
					IL_02C5:
					A_0.Skip();
					num2 = 7;
					continue;
					IL_03C6:
					num2 = 23;
					continue;
					IL_03C4:
					goto IL_03C6;
					IL_03F0:
					A_0.Skip();
					num2 = 22;
				}
				IL_00D8:
				throw new ArgumentNullException(RecordTableEnumerator.b("似娾\u2040❂⁄㕆", num));
				IL_0158:
				throw new XmlException(RecordTableEnumerator.b("格儾⑀㭂㕄≆⩈㽊⡌⭎煐⭒㡔㭖祘⽚㱜㡞你", num));
				IL_033B:
				throw new ArgumentNullException(RecordTableEnumerator.b("帼圾\u2040ㅂㅄ", num));
				IL_0418:
				IL_0441:
				A_0.Read();
				return;
			}
			}
		}

		// Token: 0x06001F3E RID: 7998 RVA: 0x00111DE0 File Offset: 0x00110DE0
		private XlsChartSerie ᜀ(XmlReader A_0, XlsChart A_1, ExcelChartType A_2, RelationsCollection A_3, List<XlsChartSerie> A_4)
		{
			int num = 18;
			switch (0)
			{
			default:
			{
				int num2 = 18;
				XlsChartSerie xlsChartSerie;
				for (;;)
				{
					bool flag2;
					switch (num2)
					{
					case 0:
						goto IL_01F3;
					case 1:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 22;
							continue;
						}
						A_0.Skip();
						num2 = 4;
						continue;
					case 2:
						goto IL_0110;
					case 3:
						goto IL_00CF;
					case 4:
						goto IL_0110;
					case 5:
						goto IL_0284;
					case 6:
						goto IL_0110;
					case 7:
						goto IL_0110;
					case 8:
						if (A_0.NodeType != XmlNodeType.EndElement)
						{
							num2 = 27;
							continue;
						}
						goto IL_0161;
					case 9:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("㭇⽉㹋", num)))
						{
							num2 = 10;
							continue;
						}
						xlsChartSerie = this.ᜀ(A_0, A_1, A_2, A_3);
						bool flag;
						xlsChartSerie.Format.Options.IsVaryColor = flag;
						A_4.Add(xlsChartSerie);
						num2 = 14;
						continue;
					}
					case 10:
						num2 = 19;
						continue;
					case 11:
					{
						if (A_1 == null)
						{
							num2 = 5;
							continue;
						}
						flag2 = true;
						xlsChartSerie = null;
						bool flag = false;
						num2 = 2;
						continue;
					}
					case 12:
						if (A_1.HasPivotTable)
						{
							num2 = 17;
							continue;
						}
						return xlsChartSerie;
					case 13:
						num2 = 24;
						continue;
					case 14:
						goto IL_0110;
					case 15:
						if (!flag2)
						{
							num2 = 23;
							continue;
						}
						num2 = 1;
						continue;
					case 16:
						num2 = 9;
						continue;
					case 17:
						A_1.PivotChartType = A_2;
						num2 = 0;
						continue;
					case 18:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_023F;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							break;
						}
						break;
					case 19:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("ⱇى⹋≍⍏", num)))
						{
							num2 = 13;
							continue;
						}
						this.ᜂ(A_0, xlsChartSerie);
						num2 = 7;
						continue;
					}
					case 20:
						num2 = 25;
						continue;
					case 21:
						goto IL_0110;
					case 22:
						goto IL_023F;
					case 23:
						goto IL_0161;
					case 24:
						goto IL_00D4;
					case 25:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("㹇⭉㹋㝍ፏ㵑㡓㥕⩗⥙", num)))
						{
							num2 = 16;
							continue;
						}
						bool flag = spr\u1AA0.ᜃ(A_0);
						num2 = 6;
						continue;
					}
					case 26:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 20;
							continue;
						}
						goto IL_00D4;
					}
					case 27:
						num2 = 15;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 3;
						continue;
					}
					num2 = 11;
					continue;
					IL_00D4:
					flag2 = false;
					num2 = 21;
					continue;
					IL_0110:
					num2 = 8;
					continue;
					IL_0161:
					num2 = 12;
					continue;
					IL_023F:
					num2 = 26;
				}
				IL_00CF:
				throw new ArgumentNullException(RecordTableEnumerator.b("㩇⽉ⵋ⩍㕏⁑", num));
				IL_01F3:
				return xlsChartSerie;
				IL_0284:
				throw new ArgumentNullException(RecordTableEnumerator.b("⭇≉ⵋ㱍\u244f", num));
			}
			}
		}

		// Token: 0x06001F3F RID: 7999 RVA: 0x00112134 File Offset: 0x00111134
		private void ᜂ(XmlReader A_0, XlsChartSerie A_1)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				int num2 = 16;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0139;
					case 1:
						if (A_1 == null)
						{
							num2 = 12;
							continue;
						}
						num2 = 14;
						continue;
					case 2:
						goto IL_007D;
					case 3:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 11;
							continue;
						}
						A_0.Skip();
						num2 = 0;
						continue;
					case 4:
						this.ᜁ(A_0, A_1);
						num2 = 9;
						continue;
					case 5:
						num2 = 10;
						continue;
					case 6:
						goto IL_0139;
					case 7:
						goto IL_01B3;
					case 8:
						goto IL_0139;
					case 9:
						goto IL_0139;
					case 10:
					{
						string localName;
						if (localName == RecordTableEnumerator.b("❂\u0944╆╈", num))
						{
							num2 = 4;
							continue;
						}
						goto IL_01B8;
					}
					case 11:
						num2 = 13;
						continue;
					case 12:
						goto IL_0101;
					case 13:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_01B8;
					}
					case 14:
						if (A_0.LocalName != RecordTableEnumerator.b("❂\u0944╆╈㡊", num))
						{
							num2 = 7;
							continue;
						}
						A_0.Read();
						num2 = 8;
						continue;
					case 15:
						goto IL_0166;
					case 17:
						if (true)
						{
						}
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							goto IL_015A;
						}
						num2 = 3;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 2;
						continue;
					}
					num2 = 1;
					continue;
					IL_0139:
					num2 = 17;
					continue;
					IL_015A:
					num2 = 15;
					continue;
					IL_01B8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_015A;
					default:
					{
						if (false)
						{
						}
						IChartDataLabels dataLabels = A_1.DataPoints.DefaultDataPoint.DataLabels;
						sprវ sprវ = A_1.ParentBook.DataHolder;
						spr\u2306 spr_u = sprវ.\u1718();
						this.ᜀ(A_0, dataLabels, spr_u, sprវ);
						num2 = 6;
						break;
					}
					}
				}
				IL_007D:
				throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⁄♆ⵈ⹊㽌", num));
				IL_0101:
				throw new ArgumentNullException(RecordTableEnumerator.b("あ⁄㕆⁈⹊㹌", num));
				IL_0166:
				A_0.Read();
				return;
				IL_01B3:
				throw new XmlException(RecordTableEnumerator.b("ᙂ⭄≆ㅈ㭊⡌ⱎ═㙒ㅔ睖⅘㙚ㅜ罞ᕠɢɤ䥦", num));
			}
			}
		}

		// Token: 0x06001F40 RID: 8000 RVA: 0x001123B4 File Offset: 0x001113B4
		private void ᜁ(XmlReader A_0, XlsChartSerie A_1)
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				int num2 = 2;
				for (;;)
				{
					IChartDataLabels chartDataLabels;
					switch (num2)
					{
					case 0:
						num2 = 15;
						continue;
					case 1:
						num2 = 5;
						continue;
					case 3:
						goto IL_0228;
					case 4:
						goto IL_0228;
					case 5:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("張尷䈹", num)))
						{
							num2 = 24;
							continue;
						}
						int num3 = spr\u1AA0.ᜂ(A_0);
						chartDataLabels = A_1.DataPoints[num3].DataLabels;
						num2 = 3;
						continue;
					}
					case 6:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("娵夷䌹医䬽㐿", num)))
						{
							num2 = 8;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_028C;
						default:
						{
							if (false)
							{
							}
							Stream stream = ShapeParser.ReadNodeAsStream(A_0);
							(chartDataLabels as XlsChartDataLabels).LayoutStream = stream;
							num2 = 7;
							continue;
						}
						}
						break;
					}
					case 7:
						goto IL_0228;
					case 8:
						num2 = 18;
						continue;
					case 9:
						goto IL_013D;
					case 10:
						goto IL_0138;
					case 11:
						goto IL_0228;
					case 12:
						goto IL_0228;
					case 13:
						if (A_1 == null)
						{
							num2 = 19;
							continue;
						}
						num2 = 14;
						continue;
					case 14:
						if (A_0.LocalName != RecordTableEnumerator.b("刵琷堹倻", num))
						{
							num2 = 10;
							continue;
						}
						A_0.Read();
						chartDataLabels = null;
						num2 = 11;
						continue;
					case 15:
					{
						if (true)
						{
						}
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_013D;
					}
					case 16:
						goto IL_009C;
					case 17:
						goto IL_0228;
					case 18:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("刵崷嘹夻䨽┿", num)))
						{
							num2 = 23;
							continue;
						}
						bool flag = spr\u1AA0.ᜃ(A_0);
						(chartDataLabels as XlsChartDataLabels).IsDelete = flag;
						num2 = 17;
						continue;
					}
					case 19:
						goto IL_018B;
					case 20:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 21;
							continue;
						}
						num2 = 22;
						continue;
					case 21:
						goto IL_024D;
					case 22:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 0;
							continue;
						}
						A_0.Skip();
						num2 = 12;
						continue;
					case 23:
						num2 = 9;
						continue;
					case 24:
						num2 = 6;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 16;
						continue;
					}
					num2 = 13;
					continue;
					IL_013D:
					sprវ sprវ = A_1.ParentBook.DataHolder;
					spr\u2306 spr_u = sprវ.\u1718();
					this.ᜀ(A_0, chartDataLabels, spr_u, sprវ);
					num2 = 4;
					continue;
					IL_0228:
					num2 = 20;
				}
				IL_009C:
				throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷嬹堻嬽㈿", num));
				IL_0138:
				throw new XmlException(RecordTableEnumerator.b("挵嘷弹䐻丽┿⅁⅃≅桇㉉⅋≍灏♑㕓ㅕ癗", num));
				IL_018B:
				goto IL_028C;
				IL_024D:
				A_0.Read();
				return;
				IL_028C:
				throw new ArgumentNullException(RecordTableEnumerator.b("䔵崷䠹唻嬽㌿", num));
			}
			}
		}

		// Token: 0x06001F41 RID: 8001 RVA: 0x0011272C File Offset: 0x0011172C
		private void ᜀ(XmlReader A_0, IChartDataLabels A_1, spr\u2306 A_2, sprវ A_3)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				int num2 = 57;
				for (;;)
				{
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
						switch (num2)
						{
						case 0:
							goto IL_02A7;
						case 1:
							goto IL_02A7;
						case 2:
							goto IL_02A7;
						case 3:
							num2 = 43;
							continue;
						case 4:
							goto IL_02A7;
						case 5:
							goto IL_02A7;
						case 6:
							goto IL_02A7;
						case 7:
							goto IL_02A7;
						case 8:
						{
							IChartDataPoint chartDataPoint;
							XlsChartTextArea textArea = (chartDataPoint.DataLabels as XlsChartDataLabels).TextArea;
							ChartDataPointsCollection chartDataPointsCollection = (ChartDataPointsCollection)chartDataPoint.Parent;
							IEnumerator enumerator = chartDataPointsCollection.GetEnumerator();
							num2 = 31;
							continue;
						}
						case 9:
							goto IL_02A7;
						case 10:
							num2 = 53;
							continue;
						case 11:
							A_1.HasValue = spr\u1AA0.ᜃ(A_0);
							num2 = 9;
							continue;
						case 12:
							if (true)
							{
							}
							A_1.HasPercentage = spr\u1AA0.ᜃ(A_0);
							num2 = 48;
							continue;
						case 13:
							num2 = 40;
							continue;
						case 14:
							if (!A_1.HasValue)
							{
								num2 = 11;
								continue;
							}
							A_0.Skip();
							num2 = 7;
							continue;
						case 15:
						{
							IChartDataPoint chartDataPoint;
							if ((chartDataPoint.DataLabels as XlsChartDataLabels).TextArea.Text != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_02A7;
						}
						case 16:
						{
							string text;
							if (text != "")
							{
								num2 = 55;
								continue;
							}
							goto IL_02A7;
						}
						case 17:
							A_1.HasCategoryName = spr\u1AA0.ᜃ(A_0);
							num2 = 4;
							continue;
						case 18:
							goto IL_070C;
						case 19:
							spr\u22D2.ᝂ = new Dictionary<string, int>(11)
							{
								{
									RecordTableEnumerator.b("ⵈ\u074a⽌⍎Ő㱒♔", num),
									0
								},
								{
									RecordTableEnumerator.b("㩈⍊≌㡎ᵐ㙒㉔㉖㝘㽚ᙜ㩞ᡠ", num),
									1
								},
								{
									RecordTableEnumerator.b("㩈⍊≌㡎ᵐ㙒㑔㍖㱘⥚ᅜ㙞འ٢ᙤ", num),
									2
								},
								{
									RecordTableEnumerator.b("㩈⍊≌㡎ݐ㉒㥔", num),
									3
								},
								{
									RecordTableEnumerator.b("㩈⍊≌㡎ቐ㉒⅔ᥖ㡘㙚㡜", num),
									4
								},
								{
									RecordTableEnumerator.b("㩈⍊≌㡎Ő㙒❔㑖㱘㕚⥜", num),
									5
								},
								{
									RecordTableEnumerator.b("㩈⍊≌㡎ፐ♒㝔㕖㕘㹚\u0e5c㙞᭠٢", num),
									6
								},
								{
									RecordTableEnumerator.b("㩈⍊≌㡎ɐ㙒❔ᥖ㡘㙚㡜", num),
									7
								},
								{
									RecordTableEnumerator.b("㩈⹊㵌⹎⍐㉒⅔㡖⭘", num),
									8
								},
								{
									RecordTableEnumerator.b("㵈㍊ᵌ㵎", num),
									9
								},
								{
									RecordTableEnumerator.b("❈㹊⁌\u094e㱐❒", num),
									10
								}
							};
							num2 = 32;
							continue;
						case 20:
						{
							bool flag;
							A_1.ShowLeaderLines = flag;
							num2 = 21;
							continue;
						}
						case 21:
							goto IL_02A7;
						case 22:
						{
							if (A_1 == null)
							{
								num2 = 50;
								continue;
							}
							sprᮟ sprᮟ = A_1 as sprᮟ;
							sprᮟ.Size = 10.0;
							num2 = 24;
							continue;
						}
						case 23:
							goto IL_02A7;
						case 24:
							goto IL_02A7;
						case 25:
							if (!A_1.HasPercentage)
							{
								num2 = 12;
								continue;
							}
							A_0.Skip();
							num2 = 2;
							continue;
						case 26:
							A_1.HasLegendKey = spr\u1AA0.ᜃ(A_0);
							num2 = 42;
							continue;
						case 27:
							goto IL_02A7;
						case 28:
							goto IL_02A7;
						case 29:
							goto IL_02A7;
						case 30:
							return;
						case 31:
							try
							{
								num2 = 3;
								for (;;)
								{
									switch (num2)
									{
									case 0:
									{
										IEnumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num2 = 2;
											continue;
										}
										XlsChartDataPoint xlsChartDataPoint = (XlsChartDataPoint)enumerator.Current;
										num2 = 1;
										continue;
									}
									case 1:
									{
										XlsChartDataPoint xlsChartDataPoint;
										if (xlsChartDataPoint.HasDataLabels)
										{
											num2 = 6;
											continue;
										}
										break;
									}
									case 2:
										num2 = 4;
										continue;
									case 4:
										goto IL_08B1;
									case 5:
									{
										XlsChartDataPoint xlsChartDataPoint;
										if ((xlsChartDataPoint.DataLabels as XlsChartDataLabels).ParagraphType != ChartParagraphType.Default)
										{
											num2 = 8;
											continue;
										}
										break;
									}
									case 6:
										num2 = 5;
										continue;
									case 8:
									{
										XlsChartTextArea textArea;
										XlsChartDataPoint xlsChartDataPoint;
										(xlsChartDataPoint.DataLabels as XlsChartDataLabels).TextArea = textArea;
										num2 = 7;
										continue;
									}
									}
									IL_0839:
									num2 = 0;
									continue;
									goto IL_0839;
								}
								IL_08B1:
								goto IL_02A7;
							}
							finally
							{
								for (;;)
								{
									IEnumerator enumerator;
									IDisposable disposable = enumerator as IDisposable;
									num2 = 0;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											if (disposable != null)
											{
												num2 = 2;
												continue;
											}
											goto IL_08FE;
										case 1:
											goto IL_08FC;
										case 2:
											disposable.Dispose();
											num2 = 1;
											continue;
										}
										break;
									}
								}
								IL_08FC:
								IL_08FE:;
							}
							goto IL_08FF;
						case 32:
							goto IL_0189;
						case 33:
							goto IL_0142;
						case 34:
						{
							IChartDataPoint chartDataPoint;
							if (chartDataPoint.IsDefault)
							{
								goto IL_06E4;
							}
							goto IL_02A7;
						}
						case 35:
							if (A_0.NodeType == XmlNodeType.EndElement)
							{
								num2 = 30;
								continue;
							}
							num2 = 49;
							continue;
						case 36:
							if (!A_1.HasBubbleSize)
							{
								num2 = 41;
								continue;
							}
							A_0.Skip();
							num2 = 27;
							continue;
						case 37:
							goto IL_02A7;
						case 38:
							if (!A_1.HasLegendKey)
							{
								num2 = 26;
								continue;
							}
							A_0.Skip();
							num2 = 6;
							continue;
						case 39:
							goto IL_02A7;
						case 40:
						{
							int num3;
							switch (num3)
							{
							case 0:
							{
								string text2 = spr\u1AA0.ᜄ(A_0);
								XLSXDataLabelPos xlsxdataLabelPos = (XLSXDataLabelPos)Enum.Parse(typeof(XLSXDataLabelPos), text2, true);
								A_1.Position = (DataLabelPositionType)xlsxdataLabelPos;
								num2 = 37;
								continue;
							}
							case 1:
								num2 = 38;
								continue;
							case 2:
							{
								bool flag = spr\u1AA0.ᜃ(A_0);
								num2 = 51;
								continue;
							}
							case 3:
								num2 = 14;
								continue;
							case 4:
								num2 = 56;
								continue;
							case 5:
								num2 = 25;
								continue;
							case 6:
								num2 = 36;
								continue;
							case 7:
								num2 = 46;
								continue;
							case 8:
								A_1.Delimiter = A_0.ReadElementContentAsString();
								num2 = 39;
								continue;
							case 9:
							{
								sprᮟ sprᮟ2 = A_1 as sprᮟ;
								this.ᜀ(A_0, sprᮟ2, A_2);
								IChartDataPoint chartDataPoint = (IChartDataPoint)(A_1 as XlsChartDataLabels).Parent;
								num2 = 34;
								continue;
							}
							case 10:
							{
								string text = spr\u1AA0.ᜀ(A_0);
								num2 = 16;
								continue;
							}
							default:
								num2 = 52;
								continue;
							}
							break;
						}
						case 41:
							goto IL_08FF;
						case 42:
							goto IL_02A7;
						case 43:
						{
							string localName;
							if ((localName = A_0.LocalName) != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_070C;
						}
						case 44:
						{
							int num3;
							string localName;
							if (spr\u22D2.ᝂ.TryGetValue(localName, out num3))
							{
								num2 = 13;
								continue;
							}
							goto IL_070C;
						}
						case 45:
							num2 = 15;
							continue;
						case 46:
							if (!A_1.HasSeriesName)
							{
								num2 = 54;
								continue;
							}
							A_0.Skip();
							num2 = 0;
							continue;
						case 47:
							goto IL_02A7;
						case 48:
							goto IL_02A7;
						case 49:
							if (A_0.NodeType == XmlNodeType.Element)
							{
								num2 = 3;
								continue;
							}
							A_0.Skip();
							num2 = 5;
							continue;
						case 50:
							goto IL_0667;
						case 51:
						{
							bool flag;
							if (flag)
							{
								num2 = 20;
								continue;
							}
							goto IL_02A7;
						}
						case 52:
							num2 = 18;
							continue;
						case 53:
							if (spr\u22D2.ᝂ == null)
							{
								num2 = 19;
								continue;
							}
							goto IL_0189;
						case 54:
							A_1.HasSeriesName = spr\u1AA0.ᜃ(A_0);
							num2 = 47;
							continue;
						case 55:
						{
							string text;
							(A_1 as XlsChartDataLabels).NumberFormat = text;
							num2 = 28;
							continue;
						}
						case 56:
							if (!A_1.HasCategoryName)
							{
								num2 = 17;
								continue;
							}
							A_0.Skip();
							num2 = 29;
							continue;
						}
						if (A_0 == null)
						{
							num2 = 33;
							continue;
						}
						num2 = 22;
						continue;
						IL_0189:
						num2 = 44;
						continue;
						IL_02A7:
						num2 = 35;
						continue;
						IL_070C:
						RelationsCollection relationsCollection = new RelationsCollection();
						spr\u1AA0.ᜀ(A_0, A_1 as sprᮟ, relationsCollection, A_3, new float?(10f));
						num2 = 23;
						continue;
						IL_08FF:
						A_1.HasBubbleSize = spr\u1AA0.ᜃ(A_0);
						num2 = 1;
						continue;
					}
					}
					IL_06E4:
					num2 = 45;
				}
				IL_0142:
				throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊ⱌ⭎㑐⅒", num));
				IL_0667:
				throw new ArgumentNullException(RecordTableEnumerator.b("ⵈ⩊㥌⹎ᵐ㉒㝔㉖㕘⡚", num));
			}
			}
		}

		// Token: 0x06001F42 RID: 8002 RVA: 0x00113094 File Offset: 0x00112094
		private XlsChartSerie ᜂ(XmlReader A_0, XlsChart A_1, ExcelChartType A_2, RelationsCollection A_3)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				int num2 = 32;
				XlsChartSerie xlsChartSerie;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0203;
					case 1:
						if (spr\u22D2.ᝃ == null)
						{
							num2 = 29;
							continue;
						}
						goto IL_022D;
					case 2:
						goto IL_0203;
					case 3:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_01EF;
					}
					case 4:
						goto IL_0228;
					case 5:
						goto IL_0203;
					case 6:
						goto IL_0203;
					case 7:
						goto IL_0203;
					case 8:
						num2 = 16;
						continue;
					case 9:
						num2 = 1;
						continue;
					case 10:
						goto IL_0203;
					case 11:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 4;
							continue;
						}
						num2 = 25;
						continue;
					case 12:
						goto IL_022D;
					case 13:
					{
						object[] array;
						if (array != null)
						{
							num2 = 22;
							continue;
						}
						goto IL_0203;
					}
					case 14:
					{
						object[] array;
						xlsChartSerie.EnteredDirectlyCategoryLabels = array;
						num2 = 26;
						continue;
					}
					case 15:
						goto IL_0203;
					case 16:
						goto IL_01EF;
					case 17:
					{
						string localName;
						int num3;
						if (spr\u22D2.ᝃ.TryGetValue(localName, out num3))
						{
							num2 = 24;
							continue;
						}
						goto IL_01EF;
					}
					case 18:
						if (A_1 == null)
						{
							num2 = 31;
							continue;
						}
						xlsChartSerie = (XlsChartSerie)A_1.Series.Add(A_2);
						this.ᜃ(A_0, xlsChartSerie, A_3);
						num2 = 0;
						continue;
					case 19:
					{
						object[] array;
						if (array != null)
						{
							num2 = 14;
							continue;
						}
						goto IL_0203;
					}
					case 20:
						goto IL_0203;
					case 21:
						goto IL_00C2;
					case 22:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0228;
						default:
							if (false)
							{
							}
							num2 = 27;
							continue;
						}
						break;
					case 23:
					{
						object[] array;
						xlsChartSerie.EnteredDirectlyValues = array;
						num2 = 10;
						continue;
					}
					case 24:
						num2 = 28;
						continue;
					case 25:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 30;
							continue;
						}
						A_0.Skip();
						num2 = 15;
						continue;
					case 26:
						goto IL_0203;
					case 27:
						if (xlsChartSerie.Values == null)
						{
							num2 = 23;
							continue;
						}
						goto IL_0203;
					case 28:
					{
						int num3;
						switch (num3)
						{
						case 0:
							this.ᜂ(A_0, xlsChartSerie);
							num2 = 6;
							continue;
						case 1:
							this.ᜅ(A_0, xlsChartSerie, A_3);
							num2 = 20;
							continue;
						case 2:
							this.ᜆ(A_0, xlsChartSerie, A_3);
							num2 = 5;
							continue;
						case 3:
						{
							object[] array;
							xlsChartSerie.CategoryLabels = this.ᜀ(A_0, xlsChartSerie, out array);
							if (true)
							{
							}
							num2 = 19;
							continue;
						}
						case 4:
						{
							object[] array;
							xlsChartSerie.Values = this.ᜀ(A_0, xlsChartSerie, out array);
							num2 = 13;
							continue;
						}
						case 5:
							this.ᜂ(A_0, xlsChartSerie, A_3);
							num2 = 7;
							continue;
						default:
							num2 = 8;
							continue;
						}
						break;
					}
					case 29:
						spr\u22D2.ᝃ = new Dictionary<string, int>(6)
						{
							{
								RecordTableEnumerator.b("ⵈ\u074a⽌⍎≐", num),
								0
							},
							{
								RecordTableEnumerator.b("㵈㥊⡌ⅎ㕐㽒㱔㥖㱘", num),
								1
							},
							{
								RecordTableEnumerator.b("ⱈ㥊㽌ൎぐ⅒♔", num),
								2
							},
							{
								RecordTableEnumerator.b("⩈⩊㥌", num),
								3
							},
							{
								RecordTableEnumerator.b("㽈⩊⅌", num),
								4
							},
							{
								RecordTableEnumerator.b("ⵈᭊ㥌", num),
								5
							}
						};
						num2 = 12;
						continue;
					case 30:
						num2 = 3;
						continue;
					case 31:
						goto IL_0440;
					}
					if (A_0 == null)
					{
						num2 = 21;
						continue;
					}
					num2 = 18;
					continue;
					IL_01EF:
					A_0.Skip();
					num2 = 2;
					continue;
					IL_0203:
					num2 = 11;
					continue;
					IL_022D:
					num2 = 17;
				}
				IL_00C2:
				throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊ⱌ⭎㑐⅒", num));
				IL_0228:
				A_0.Read();
				return xlsChartSerie;
				IL_0440:
				throw new ArgumentNullException(RecordTableEnumerator.b("⩈⍊ⱌ㵎═", num));
			}
			}
		}

		// Token: 0x06001F43 RID: 8003 RVA: 0x00113518 File Offset: 0x00112518
		private XlsChartSerie ᜁ(XmlReader A_0, XlsChart A_1, ExcelChartType A_2, RelationsCollection A_3)
		{
			int num = 14;
			int num2 = 8;
			XlsChartSerie xlsChartSerie;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 17;
						continue;
					}
					goto IL_012C;
				}
				case 1:
					goto IL_0223;
				case 2:
					goto IL_0223;
				case 3:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 16;
						continue;
					}
					A_0.Skip();
					num2 = 2;
					continue;
				case 4:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 22;
						continue;
					}
					num2 = 3;
					continue;
				case 5:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("㉃❅⑇", num)))
					{
						num2 = 25;
						continue;
					}
					object[] array;
					xlsChartSerie.Values = this.ᜀ(A_0, xlsChartSerie, out array);
					num2 = 21;
					continue;
				}
				case 6:
				{
					object[] array;
					if (array != null)
					{
						num2 = 23;
						continue;
					}
					goto IL_0223;
				}
				case 7:
					IL_00C0:
					num2 = 13;
					continue;
				case 9:
					goto IL_017F;
				case 10:
				{
					object[] array;
					xlsChartSerie.EnteredDirectlyCategoryLabels = array;
					num2 = 24;
					continue;
				}
				case 11:
					if (A_1 == null)
					{
						if (true)
						{
						}
						num2 = 9;
						continue;
					}
					xlsChartSerie = (XlsChartSerie)A_1.Series.Add(A_2);
					this.ᜃ(A_0, xlsChartSerie, A_3);
					num2 = 1;
					continue;
				case 12:
					goto IL_012C;
				case 13:
					if (xlsChartSerie.Values == null)
					{
						num2 = 10;
						continue;
					}
					goto IL_0223;
				case 14:
					goto IL_008F;
				case 15:
					goto IL_0223;
				case 16:
					num2 = 0;
					continue;
				case 17:
					num2 = 20;
					continue;
				case 18:
					num2 = 5;
					continue;
				case 19:
					goto IL_0223;
				case 20:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("❃❅㱇", num)))
					{
						num2 = 18;
						continue;
					}
					object[] array;
					xlsChartSerie.CategoryLabels = this.ᜀ(A_0, xlsChartSerie, out array);
					num2 = 6;
					continue;
				}
				case 21:
				{
					object[] array;
					if (array != null)
					{
						num2 = 7;
						continue;
					}
					goto IL_0223;
				}
				case 22:
					goto IL_0246;
				case 23:
				{
					object[] array;
					xlsChartSerie.EnteredDirectlyCategoryLabels = array;
					num2 = 15;
					continue;
				}
				case 24:
					goto IL_0223;
				case 25:
					num2 = 12;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 14;
					continue;
				}
				num2 = 11;
				continue;
				IL_012C:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C0;
				default:
					if (false)
					{
					}
					A_0.Skip();
					num2 = 19;
					continue;
				}
				IL_0223:
				num2 = 4;
			}
			IL_008F:
			throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
			IL_017F:
			throw new ArgumentNullException(RecordTableEnumerator.b("❃⹅⥇㡉㡋", num));
			IL_0246:
			A_0.Read();
			return xlsChartSerie;
		}

		// Token: 0x06001F44 RID: 8004 RVA: 0x00113820 File Offset: 0x00112820
		private XlsChartSerie ᜀ(XmlReader A_0, XlsChart A_1, ExcelChartType A_2, RelationsCollection A_3)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				int num2 = 22;
				XlsChartSerie xlsChartSerie;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0223;
					case 1:
					{
						object[] array;
						if (array != null)
						{
							num2 = 20;
							continue;
						}
						goto IL_0223;
					}
					case 2:
					{
						int num3;
						switch (num3)
						{
						case 0:
							xlsChartSerie.Format.Percent = spr\u1AA0.ᜂ(A_0);
							num2 = 27;
							continue;
						case 1:
							this.ᜂ(A_0, xlsChartSerie);
							num2 = 30;
							continue;
						case 2:
							this.ᜅ(A_0, xlsChartSerie, A_3);
							num2 = 7;
							continue;
						case 3:
							this.ᜆ(A_0, xlsChartSerie, A_3);
							num2 = 21;
							continue;
						case 4:
						{
							object[] array;
							xlsChartSerie.CategoryLabels = this.ᜀ(A_0, xlsChartSerie, out array);
							num2 = 1;
							continue;
						}
						case 5:
						{
							object[] array;
							xlsChartSerie.Values = this.ᜀ(A_0, xlsChartSerie, out array);
							num2 = 10;
							continue;
						}
						case 6:
							this.ᜂ(A_0, xlsChartSerie, A_3);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num2 = 32;
								continue;
							}
							break;
						default:
							num2 = 3;
							continue;
						}
						break;
					}
					case 3:
						num2 = 28;
						continue;
					case 4:
						num2 = 29;
						continue;
					case 5:
						goto IL_0223;
					case 6:
						goto IL_024D;
					case 7:
						goto IL_0223;
					case 8:
						num2 = 31;
						continue;
					case 9:
						goto IL_0248;
					case 10:
					{
						object[] array;
						if (array != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_0223;
					}
					case 11:
						if (A_1 == null)
						{
							num2 = 14;
							continue;
						}
						xlsChartSerie = (XlsChartSerie)A_1.Series.Add(A_2);
						this.ᜃ(A_0, xlsChartSerie, A_3);
						num2 = 23;
						continue;
					case 12:
						goto IL_0223;
					case 13:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_0192;
					}
					case 14:
						goto IL_045F;
					case 15:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 9;
							continue;
						}
						num2 = 18;
						continue;
					case 16:
						spr\u22D2.ᝄ = new Dictionary<string, int>(7)
						{
							{
								RecordTableEnumerator.b("崷䈹䰻刽⼿ㅁⵃ⥅♇", num),
								0
							},
							{
								RecordTableEnumerator.b("尷瘹帻刽㌿", num),
								1
							},
							{
								RecordTableEnumerator.b("䰷䠹夻倽\u243f⹁ⵃ⡅ⵇ", num),
								2
							},
							{
								RecordTableEnumerator.b("崷䠹主簽ℿぁ㝃", num),
								3
							},
							{
								RecordTableEnumerator.b("嬷嬹䠻", num),
								4
							},
							{
								RecordTableEnumerator.b("丷嬹倻", num),
								5
							},
							{
								RecordTableEnumerator.b("尷樹䠻", num),
								6
							}
						};
						num2 = 6;
						continue;
					case 17:
					{
						object[] array;
						xlsChartSerie.EnteredDirectlyCategoryLabels = array;
						num2 = 5;
						continue;
					}
					case 18:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 19;
							continue;
						}
						goto IL_0223;
					case 19:
						num2 = 13;
						continue;
					case 20:
					{
						object[] array;
						xlsChartSerie.EnteredDirectlyCategoryLabels = array;
						num2 = 0;
						continue;
					}
					case 21:
						goto IL_0223;
					case 23:
						goto IL_0223;
					case 24:
						num2 = 2;
						continue;
					case 25:
						goto IL_00D4;
					case 26:
					{
						int num3;
						string localName;
						if (spr\u22D2.ᝄ.TryGetValue(localName, out num3))
						{
							num2 = 24;
							continue;
						}
						goto IL_0192;
					}
					case 27:
						goto IL_0223;
					case 28:
						goto IL_0192;
					case 29:
						if (spr\u22D2.ᝄ == null)
						{
							num2 = 16;
							continue;
						}
						goto IL_024D;
					case 30:
						goto IL_0223;
					case 31:
						if (xlsChartSerie.Values == null)
						{
							num2 = 17;
							continue;
						}
						goto IL_0223;
					case 32:
						goto IL_0223;
					}
					if (true)
					{
					}
					if (A_0 == null)
					{
						num2 = 25;
						continue;
					}
					num2 = 11;
					continue;
					IL_0192:
					A_0.Skip();
					num2 = 12;
					continue;
					IL_0223:
					num2 = 15;
					continue;
					IL_024D:
					num2 = 26;
				}
				IL_00D4:
				throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
				IL_0248:
				A_0.Read();
				return xlsChartSerie;
				IL_045F:
				throw new ArgumentNullException(RecordTableEnumerator.b("嬷刹崻䰽㐿", num));
			}
			}
		}

		// Token: 0x06001F45 RID: 8005 RVA: 0x00113CCC File Offset: 0x00112CCC
		private XlsChartSerie ᜂ(XmlReader A_0, XlsChart A_1, ExcelChartType A_2, RelationsCollection A_3, spr\u2306 A_4)
		{
			int num = 18;
			switch (0)
			{
			default:
			{
				int num2 = 30;
				XlsChartSerie xlsChartSerie;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_021A;
					case 1:
						if (spr\u22D2.ᝅ == null)
						{
							num2 = 33;
							continue;
						}
						goto IL_02DB;
					case 2:
						num2 = 15;
						continue;
					case 3:
						goto IL_02DB;
					case 4:
						num2 = 31;
						continue;
					case 5:
					{
						int num3;
						switch (num3)
						{
						case 0:
						{
							spr\u1A7B spr_u1A7B = new spr\u1A7B(xlsChartSerie.Format.LineProperties, null, null, xlsChartSerie.Format.Shadow, xlsChartSerie.Format.Format3D);
							sprវ sprវ;
							spr\u1AA0.ᜀ(A_0, spr_u1A7B, sprវ, A_3);
							num2 = 8;
							continue;
						}
						case 1:
							this.ᜀ(A_0, xlsChartSerie, A_4);
							num2 = 12;
							continue;
						case 2:
							this.ᜂ(A_0, xlsChartSerie);
							num2 = 11;
							continue;
						case 3:
							this.ᜅ(A_0, xlsChartSerie, A_3);
							num2 = 34;
							continue;
						case 4:
							this.ᜆ(A_0, xlsChartSerie, A_3);
							num2 = 28;
							continue;
						case 5:
						{
							object[] array;
							xlsChartSerie.CategoryLabels = this.ᜀ(A_0, xlsChartSerie, out array);
							num2 = 9;
							continue;
						}
						case 6:
						{
							object[] array;
							xlsChartSerie.Values = this.ᜀ(A_0, xlsChartSerie, out array);
							num2 = 21;
							continue;
						}
						case 7:
							this.ᜂ(A_0, xlsChartSerie, A_3);
							num2 = 18;
							continue;
						default:
							num2 = 4;
							continue;
						}
						break;
					}
					case 6:
					{
						object[] array;
						xlsChartSerie.EnteredDirectlyCategoryLabels = array;
						num2 = 10;
						continue;
					}
					case 7:
						goto IL_01F5;
					case 8:
						if (true)
						{
						}
						goto IL_01F5;
					case 9:
					{
						object[] array;
						if (array != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_01F5;
					}
					case 10:
						goto IL_01F5;
					case 11:
						goto IL_01F5;
					case 12:
						goto IL_01F5;
					case 13:
						goto IL_00CA;
					case 14:
						goto IL_04D9;
					case 15:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 32;
							continue;
						}
						goto IL_030D;
					}
					case 16:
					{
						object[] array;
						xlsChartSerie.EnteredDirectlyCategoryLabels = array;
						num2 = 17;
						continue;
					}
					case 17:
						goto IL_01F5;
					case 18:
						goto IL_01F5;
					case 19:
						if (xlsChartSerie.Values == null)
						{
							num2 = 16;
							continue;
						}
						goto IL_01F5;
					case 20:
					{
						if (A_1 == null)
						{
							num2 = 14;
							continue;
						}
						xlsChartSerie = (XlsChartSerie)A_1.Series.Add(A_2);
						this.ᜃ(A_0, xlsChartSerie, A_3);
						sprវ sprវ = xlsChartSerie.ParentBook.DataHolder;
						num2 = 26;
						continue;
					}
					case 21:
					{
						object[] array;
						if (array != null)
						{
							num2 = 22;
							continue;
						}
						goto IL_01F5;
					}
					case 22:
						num2 = 19;
						continue;
					case 23:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 0;
							continue;
						}
						num2 = 25;
						continue;
					case 24:
						goto IL_01F5;
					case 25:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 2;
							continue;
						}
						A_0.Skip();
						num2 = 24;
						continue;
					case 26:
						goto IL_01F5;
					case 27:
					{
						int num3;
						string localName;
						if (spr\u22D2.ᝅ.TryGetValue(localName, out num3))
						{
							num2 = 29;
							continue;
						}
						goto IL_030D;
					}
					case 28:
						goto IL_01F5;
					case 29:
						num2 = 5;
						continue;
					case 31:
						goto IL_030D;
					case 32:
						num2 = 1;
						continue;
					case 33:
						spr\u22D2.ᝅ = new Dictionary<string, int>(8)
						{
							{
								RecordTableEnumerator.b("㭇㩉\u1c4b㱍", num),
								0
							},
							{
								RecordTableEnumerator.b("╇⭉㹋╍㕏⁑", num),
								1
							},
							{
								RecordTableEnumerator.b("ⱇى⹋≍⍏", num),
								2
							},
							{
								RecordTableEnumerator.b("㱇㡉⥋⁍㑏㹑㵓㡕㵗", num),
								3
							},
							{
								RecordTableEnumerator.b("ⵇ㡉㹋\u0c4dㅏ⁑❓", num),
								4
							},
							{
								RecordTableEnumerator.b("⭇⭉㡋", num),
								5
							},
							{
								RecordTableEnumerator.b("㹇⭉⁋", num),
								6
							},
							{
								RecordTableEnumerator.b("ⱇᩉ㡋", num),
								7
							}
						};
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00CA;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 34:
						goto IL_01F5;
					}
					if (A_0 == null)
					{
						num2 = 13;
						continue;
					}
					num2 = 20;
					continue;
					IL_01F5:
					num2 = 23;
					continue;
					IL_02DB:
					num2 = 27;
					continue;
					IL_030D:
					A_0.Skip();
					num2 = 7;
				}
				IL_00CA:
				throw new ArgumentNullException(RecordTableEnumerator.b("㩇⽉ⵋ⩍㕏⁑", num));
				IL_021A:
				A_0.Read();
				return xlsChartSerie;
				IL_04D9:
				throw new ArgumentNullException(RecordTableEnumerator.b("⭇≉ⵋ㱍\u244f", num));
			}
			}
		}

		// Token: 0x06001F46 RID: 8006 RVA: 0x00114204 File Offset: 0x00113204
		private XlsChartSerie ᜁ(XmlReader A_0, XlsChart A_1, ExcelChartType A_2, RelationsCollection A_3, spr\u2306 A_4)
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				int num2 = 32;
				XlsChartSerie xlsChartSerie;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0231;
					case 1:
					{
						object[] array;
						if (array != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_0231;
					}
					case 2:
						num2 = 21;
						continue;
					case 3:
						goto IL_0231;
					case 4:
						goto IL_0231;
					case 5:
						if (A_1 == null)
						{
							num2 = 27;
							continue;
						}
						xlsChartSerie = (XlsChartSerie)A_1.Series.Add(A_2);
						this.ᜃ(A_0, xlsChartSerie, A_3);
						num2 = 29;
						continue;
					case 6:
						goto IL_0231;
					case 7:
						goto IL_00EC;
					case 8:
						goto IL_0231;
					case 9:
					{
						object[] array;
						xlsChartSerie.EnteredDirectlyCategoryLabels = array;
						num2 = 28;
						continue;
					}
					case 10:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 11;
							continue;
						}
						A_0.Skip();
						num2 = 8;
						continue;
					case 11:
						num2 = 33;
						continue;
					case 12:
						goto IL_030F;
					case 13:
						goto IL_0231;
					case 14:
					{
						object[] array;
						if (array != null)
						{
							num2 = 22;
							continue;
						}
						goto IL_0231;
					}
					case 15:
					{
						string localName;
						int num3;
						if (spr\u22D2.ᝆ.TryGetValue(localName, out num3))
						{
							num2 = 2;
							continue;
						}
						goto IL_0341;
					}
					case 16:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 17;
							continue;
						}
						num2 = 10;
						continue;
					case 17:
						goto IL_0256;
					case 18:
						goto IL_0231;
					case 19:
						spr\u22D2.ᝆ = new Dictionary<string, int>(9)
						{
							{
								RecordTableEnumerator.b("㑆㥈ᭊ㽌", num),
								0
							},
							{
								RecordTableEnumerator.b("⩆⡈㥊♌⩎⍐", num),
								1
							},
							{
								RecordTableEnumerator.b("⍆Ո⥊⅌㱎", num),
								2
							},
							{
								RecordTableEnumerator.b("㍆㭈⹊⍌⭎㵐㩒㭔㉖", num),
								3
							},
							{
								RecordTableEnumerator.b("≆㭈㥊ཌ⹎⍐⁒", num),
								4
							},
							{
								RecordTableEnumerator.b("㽆Ὀ⩊⅌", num),
								5
							},
							{
								RecordTableEnumerator.b("㹆Ὀ⩊⅌", num),
								6
							},
							{
								RecordTableEnumerator.b("㑆⑈⑊≌㭎㥐", num),
								7
							},
							{
								RecordTableEnumerator.b("⍆᥈㽊", num),
								8
							}
						};
						num2 = 12;
						continue;
					case 20:
						num2 = 31;
						continue;
					case 21:
					{
						int num3;
						switch (num3)
						{
						case 0:
						{
							XlsChartSerieDataFormat xlsChartSerieDataFormat = (XlsChartSerieDataFormat)xlsChartSerie.Format;
							sprវ sprវ = xlsChartSerie.ParentBook.DataHolder;
							spr\u230D spr_u230D = new spr\u230D(xlsChartSerieDataFormat);
							spr\u1AA0.ᜀ(A_0, spr_u230D, sprវ, A_3);
							num2 = 4;
							continue;
						}
						case 1:
							this.ᜀ(A_0, xlsChartSerie, A_4);
							num2 = 6;
							continue;
						case 2:
							this.ᜂ(A_0, xlsChartSerie);
							num2 = 25;
							continue;
						case 3:
							this.ᜅ(A_0, xlsChartSerie, A_3);
							num2 = 0;
							continue;
						case 4:
							this.ᜆ(A_0, xlsChartSerie, A_3);
							num2 = 30;
							continue;
						case 5:
						{
							object[] array;
							xlsChartSerie.CategoryLabels = this.ᜀ(A_0, xlsChartSerie, out array);
							num2 = 1;
							continue;
						}
						case 6:
						{
							object[] array;
							xlsChartSerie.Values = this.ᜀ(A_0, xlsChartSerie, out array);
							num2 = 14;
							continue;
						}
						case 7:
						{
							bool flag = spr\u1AA0.ᜃ(A_0);
							XlsChartSerieDataFormat xlsChartSerieDataFormat2 = (XlsChartSerieDataFormat)xlsChartSerie.Format;
							xlsChartSerieDataFormat2.IsSmoothedLine = flag;
							num2 = 13;
							continue;
						}
						case 8:
							this.ᜂ(A_0, xlsChartSerie, A_3);
							num2 = 18;
							continue;
						default:
							num2 = 26;
							continue;
						}
						break;
					}
					case 22:
					{
						object[] array;
						xlsChartSerie.EnteredDirectlyValues = array;
						num2 = 24;
						continue;
					}
					case 23:
						goto IL_0341;
					case 24:
						goto IL_0231;
					case 25:
						goto IL_0231;
					case 26:
						if (true)
						{
						}
						num2 = 23;
						continue;
					case 27:
						goto IL_04F5;
					case 28:
						goto IL_0231;
					case 29:
						goto IL_0231;
					case 30:
						goto IL_0231;
					case 31:
						if (spr\u22D2.ᝆ == null)
						{
							num2 = 19;
							continue;
						}
						goto IL_030F;
					case 33:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 20;
							continue;
						}
						goto IL_0341;
					}
					}
					if (A_0 != null)
					{
						num2 = 5;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00EC;
					default:
						if (false)
						{
						}
						num2 = 7;
						continue;
					}
					IL_0231:
					num2 = 16;
					continue;
					IL_030F:
					num2 = 15;
					continue;
					IL_0341:
					A_0.Skip();
					num2 = 3;
				}
				IL_00EC:
				throw new ArgumentNullException(RecordTableEnumerator.b("㕆ⱈ⩊⥌⩎⍐", num));
				IL_0256:
				A_0.Read();
				return xlsChartSerie;
				IL_04F5:
				throw new ArgumentNullException(RecordTableEnumerator.b("⑆ⅈ⩊㽌㭎", num));
			}
			}
		}

		// Token: 0x06001F47 RID: 8007 RVA: 0x00114748 File Offset: 0x00113748
		private XlsChartSerie ᜀ(XmlReader A_0, XlsChart A_1, ExcelChartType A_2, RelationsCollection A_3, spr\u2306 A_4)
		{
			int num = 9;
			int num2 = 22;
			XlsChartSerie xlsChartSerie;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 25;
					continue;
				case 1:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 7;
						continue;
					}
					num2 = 3;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0137;
					default:
						if (false)
						{
						}
						num2 = 23;
						continue;
					}
					break;
				case 3:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 20;
						continue;
					}
					A_0.Skip();
					num2 = 10;
					continue;
				case 4:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("嬾\u0d40⅂⥄㑆", num)))
					{
						num2 = 8;
						continue;
					}
					this.ᜂ(A_0, xlsChartSerie);
					num2 = 5;
					continue;
				}
				case 5:
					goto IL_01DC;
				case 6:
					goto IL_01DC;
				case 7:
					goto IL_01FF;
				case 8:
					num2 = 32;
					continue;
				case 9:
					num2 = 13;
					continue;
				case 10:
					goto IL_01DC;
				case 11:
					goto IL_01DC;
				case 12:
				{
					object[] array;
					if (array != null)
					{
						num2 = 19;
						continue;
					}
					goto IL_01DC;
				}
				case 13:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("嬾ᅀ㝂", num)))
					{
						num2 = 0;
						continue;
					}
					goto IL_0137;
				}
				case 14:
					if (A_1 == null)
					{
						num2 = 30;
						continue;
					}
					xlsChartSerie = (XlsChartSerie)A_1.Series.Add(A_2);
					this.ᜃ(A_0, xlsChartSerie, A_3);
					num2 = 6;
					continue;
				case 15:
					if (xlsChartSerie.Values == null)
					{
						num2 = 31;
						continue;
					}
					goto IL_01DC;
				case 16:
					num2 = 4;
					continue;
				case 17:
					goto IL_01DC;
				case 18:
					num2 = 34;
					continue;
				case 19:
				{
					object[] array;
					xlsChartSerie.EnteredDirectlyCategoryLabels = array;
					if (true)
					{
					}
					num2 = 11;
					continue;
				}
				case 20:
					num2 = 33;
					continue;
				case 21:
					goto IL_00B9;
				case 23:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("䤾\u2040⽂", num)))
					{
						num2 = 9;
						continue;
					}
					object[] array;
					xlsChartSerie.Values = this.ᜀ(A_0, xlsChartSerie, out array);
					num2 = 27;
					continue;
				}
				case 24:
					goto IL_01DC;
				case 25:
					goto IL_01C9;
				case 26:
					num2 = 15;
					continue;
				case 27:
				{
					object[] array;
					if (array != null)
					{
						num2 = 26;
						continue;
					}
					goto IL_01DC;
				}
				case 28:
					goto IL_01DC;
				case 29:
					goto IL_01DC;
				case 30:
					goto IL_03DA;
				case 31:
				{
					object[] array;
					xlsChartSerie.EnteredDirectlyValues = array;
					num2 = 24;
					continue;
				}
				case 32:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("尾\u2040㝂", num)))
					{
						num2 = 2;
						continue;
					}
					object[] array;
					xlsChartSerie.CategoryLabels = this.ᜀ(A_0, xlsChartSerie, out array);
					num2 = 12;
					continue;
				}
				case 33:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 18;
						continue;
					}
					goto IL_01C9;
				}
				case 34:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("刾\u2040ㅂ⹄≆㭈", num)))
					{
						num2 = 16;
						continue;
					}
					this.ᜀ(A_0, xlsChartSerie, A_4);
					num2 = 17;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 21;
					continue;
				}
				num2 = 14;
				continue;
				IL_0137:
				this.ᜂ(A_0, xlsChartSerie, A_3);
				num2 = 28;
				continue;
				IL_01C9:
				A_0.Skip();
				num2 = 29;
				continue;
				IL_01DC:
				num2 = 1;
			}
			IL_00B9:
			throw new ArgumentNullException(RecordTableEnumerator.b("䴾⑀≂⅄≆㭈", num));
			IL_01FF:
			A_0.Read();
			return xlsChartSerie;
			IL_03DA:
			throw new ArgumentNullException(RecordTableEnumerator.b("尾⥀≂㝄㍆", num));
		}

		// Token: 0x06001F48 RID: 8008 RVA: 0x00114B64 File Offset: 0x00113B64
		private XlsChartSerie ᜀ(XmlReader A_0, XlsChart A_1, RelationsCollection A_2)
		{
			int num = 14;
			switch (0)
			{
			default:
			{
				int num2 = 15;
				XlsChartSerie xlsChartSerie;
				for (;;)
				{
					string localName;
					int num3;
					switch (num2)
					{
					case 0:
						if (A_1 == null)
						{
							num2 = 9;
							continue;
						}
						num2 = 17;
						continue;
					case 1:
						goto IL_023E;
					case 2:
						goto IL_023E;
					case 3:
						goto IL_023E;
					case 4:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 30;
							continue;
						}
						A_0.Skip();
						num2 = 1;
						continue;
					case 5:
						goto IL_023E;
					case 6:
						goto IL_0263;
					case 7:
					{
						object[] array;
						if (array != null)
						{
							num2 = 18;
							continue;
						}
						goto IL_023E;
					}
					case 8:
					{
						object[] array;
						xlsChartSerie.EnteredDirectlyCategoryLabels = array;
						num2 = 31;
						continue;
					}
					case 9:
						goto IL_0524;
					case 10:
						goto IL_023E;
					case 11:
						num2 = 37;
						continue;
					case 12:
						goto IL_01D0;
					case 13:
						goto IL_018E;
					case 14:
						goto IL_0268;
					case 16:
					{
						object[] array;
						if (array != null)
						{
							num2 = 20;
							continue;
						}
						goto IL_023E;
					}
					case 17:
						if (A_0.LocalName != RecordTableEnumerator.b("㝃⍅㩇", num))
						{
							num2 = 13;
							continue;
						}
						xlsChartSerie = (XlsChartSerie)A_1.Series.Add(ExcelChartType.Bubble);
						this.ᜃ(A_0, xlsChartSerie, A_2);
						num2 = 3;
						continue;
					case 18:
					{
						object[] array;
						xlsChartSerie.EnteredDirectlyCategoryLabels = array;
						num2 = 10;
						continue;
					}
					case 19:
						goto IL_00DA;
					case 20:
					{
						object[] array;
						xlsChartSerie.EnteredDirectlyCategoryLabels = array;
						num2 = 29;
						continue;
					}
					case 21:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 6;
							continue;
						}
						num2 = 4;
						continue;
					case 22:
						goto IL_023E;
					case 23:
						goto IL_023E;
					case 24:
						num2 = 26;
						continue;
					case 25:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0274;
						default:
							if (false)
							{
							}
							num2 = 12;
							continue;
						}
						break;
					case 26:
						if (spr\u22D2.ᝇ == null)
						{
							num2 = 28;
							continue;
						}
						goto IL_0268;
					case 27:
						goto IL_023E;
					case 28:
						if (true)
						{
						}
						spr\u22D2.ᝇ = new Dictionary<string, int>(8)
						{
							{
								RecordTableEnumerator.b("⁃\u0a45⩇♉㽋", num),
								0
							},
							{
								RecordTableEnumerator.b("ぃ㑅ⵇ⑉⡋≍㥏㱑ㅓ", num),
								1
							},
							{
								RecordTableEnumerator.b("⅃㑅㩇ࡉⵋ㱍⍏", num),
								2
							},
							{
								RecordTableEnumerator.b("㱃၅⥇♉", num),
								3
							},
							{
								RecordTableEnumerator.b("㵃၅⥇♉", num),
								4
							},
							{
								RecordTableEnumerator.b("♃㍅⩇⡉⁋⭍\u034f㭑⹓㍕", num),
								5
							},
							{
								RecordTableEnumerator.b("♃㍅⩇⡉⁋⭍捏ᙑ", num),
								6
							},
							{
								RecordTableEnumerator.b("⁃ᙅ㱇", num),
								7
							}
						};
						num2 = 14;
						continue;
					case 29:
						goto IL_023E;
					case 30:
						num2 = 35;
						continue;
					case 31:
						goto IL_023E;
					case 32:
						xlsChartSerie.Format.Is3DBubbles = true;
						num2 = 33;
						continue;
					case 33:
						goto IL_023E;
					case 34:
						goto IL_0274;
					case 35:
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 24;
							continue;
						}
						goto IL_01D0;
					case 36:
					{
						object[] array;
						if (array != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_023E;
					}
					case 37:
						switch (num3)
						{
						case 0:
							this.ᜂ(A_0, xlsChartSerie);
							num2 = 27;
							continue;
						case 1:
							this.ᜅ(A_0, xlsChartSerie, A_2);
							num2 = 5;
							continue;
						case 2:
							this.ᜆ(A_0, xlsChartSerie, A_2);
							num2 = 2;
							continue;
						case 3:
						{
							object[] array;
							xlsChartSerie.CategoryLabels = this.ᜀ(A_0, xlsChartSerie, out array);
							num2 = 36;
							continue;
						}
						case 4:
						{
							object[] array;
							xlsChartSerie.Values = this.ᜀ(A_0, xlsChartSerie, out array);
							num2 = 16;
							continue;
						}
						case 5:
						{
							object[] array;
							xlsChartSerie.Bubbles = this.ᜀ(A_0, xlsChartSerie, out array);
							num2 = 7;
							continue;
						}
						case 6:
						{
							bool flag = spr\u1AA0.ᜃ(A_0);
							num2 = 38;
							continue;
						}
						case 7:
							this.ᜂ(A_0, xlsChartSerie, A_2);
							num2 = 22;
							continue;
						default:
							num2 = 25;
							continue;
						}
						break;
					case 38:
					{
						bool flag;
						if (flag)
						{
							num2 = 32;
							continue;
						}
						goto IL_023E;
					}
					}
					if (A_0 == null)
					{
						num2 = 19;
						continue;
					}
					num2 = 0;
					continue;
					IL_01D0:
					A_0.Skip();
					num2 = 23;
					continue;
					IL_0274:
					if (spr\u22D2.ᝇ.TryGetValue(localName, out num3))
					{
						num2 = 11;
						continue;
					}
					goto IL_01D0;
					IL_023E:
					num2 = 21;
					continue;
					IL_0268:
					num2 = 34;
				}
				IL_00DA:
				throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
				IL_018E:
				throw new XmlException(RecordTableEnumerator.b("ᅃ⡅ⵇ㉉㱋⭍㍏♑ㅓ㉕硗≙ㅛ㉝䁟ᙡգť䙧", num));
				IL_0263:
				A_0.Read();
				return xlsChartSerie;
				IL_0524:
				throw new ArgumentNullException(RecordTableEnumerator.b("❃⹅⥇㡉㡋", num));
			}
			}
		}

		// Token: 0x06001F49 RID: 8009 RVA: 0x001150EC File Offset: 0x001140EC
		private XlsChartSerie ᜀ(XmlReader A_0, XlsChart A_1, ExcelChartType A_2, RelationsCollection A_3, bool A_4)
		{
			int num = 16;
			switch (0)
			{
			default:
			{
				int num2 = 1;
				XlsChartSerie xlsChartSerie;
				for (;;)
				{
					ExcelChartType excelChartType;
					switch (num2)
					{
					case 0:
					{
						object[] array;
						if (array != null)
						{
							num2 = 19;
							continue;
						}
						goto IL_0279;
					}
					case 2:
						goto IL_02E0;
					case 3:
						num2 = 4;
						continue;
					case 4:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 12;
							continue;
						}
						goto IL_0203;
					}
					case 5:
						goto IL_0279;
					case 6:
						goto IL_0203;
					case 7:
					{
						object[] array;
						xlsChartSerie.EnteredDirectlyCategoryLabels = array;
						num2 = 38;
						continue;
					}
					case 8:
						goto IL_0217;
					case 9:
						num2 = 37;
						continue;
					case 10:
						goto IL_00EE;
					case 11:
						if (excelChartType != A_2)
						{
							num2 = 25;
							continue;
						}
						goto IL_045C;
					case 12:
						num2 = 26;
						continue;
					case 13:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 3;
							continue;
						}
						A_0.Skip();
						num2 = 34;
						continue;
					case 14:
						goto IL_03EC;
					case 15:
						goto IL_0279;
					case 16:
						goto IL_0279;
					case 17:
						if (excelChartType != A_2)
						{
							num2 = 21;
							continue;
						}
						goto IL_02E0;
					case 18:
						if (!A_4)
						{
							num2 = 20;
							continue;
						}
						goto IL_03EC;
					case 19:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0250;
						default:
						{
							if (false)
							{
							}
							object[] array;
							xlsChartSerie.EnteredDirectlyCategoryLabels = array;
							num2 = 42;
							continue;
						}
						}
						break;
					case 20:
						xlsChartSerie.UsePrimaryAxis = A_4;
						goto IL_0250;
					case 21:
						num2 = 27;
						continue;
					case 22:
						num2 = 6;
						continue;
					case 23:
						goto IL_0279;
					case 24:
					{
						object[] array;
						if (array != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_0279;
					}
					case 25:
						xlsChartSerie.SerieType = A_2;
						num2 = 41;
						continue;
					case 26:
						if (spr\u22D2.ᝈ == null)
						{
							num2 = 33;
							continue;
						}
						goto IL_0217;
					case 27:
						if (excelChartType == ExcelChartType.CombinationChart)
						{
							num2 = 2;
							continue;
						}
						goto IL_0162;
					case 28:
						goto IL_029E;
					case 29:
						goto IL_0279;
					case 30:
						goto IL_0162;
					case 31:
						goto IL_0531;
					case 32:
					{
						string localName;
						int num3;
						if (spr\u22D2.ᝈ.TryGetValue(localName, out num3))
						{
							num2 = 36;
							continue;
						}
						goto IL_0203;
					}
					case 33:
						spr\u22D2.ᝈ = new Dictionary<string, int>(6)
						{
							{
								RecordTableEnumerator.b("≅ч⡉⁋㵍", num),
								0
							},
							{
								RecordTableEnumerator.b("㉅㩇⽉≋⩍㱏㭑㩓㍕", num),
								1
							},
							{
								RecordTableEnumerator.b("⍅㩇㡉\u0e4b⽍≏⅑", num),
								2
							},
							{
								RecordTableEnumerator.b("╅⥇㹉", num),
								3
							},
							{
								RecordTableEnumerator.b("ぅ⥇♉", num),
								4
							},
							{
								RecordTableEnumerator.b("≅ᡇ㹉", num),
								5
							}
						};
						num2 = 8;
						continue;
					case 34:
						goto IL_0279;
					case 35:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 28;
							continue;
						}
						num2 = 13;
						continue;
					case 36:
						num2 = 40;
						continue;
					case 37:
						if (xlsChartSerie.Values == null)
						{
							num2 = 7;
							continue;
						}
						goto IL_0279;
					case 38:
						goto IL_0279;
					case 39:
						if (A_1 == null)
						{
							num2 = 31;
							continue;
						}
						excelChartType = A_1.ChartType;
						num2 = 17;
						continue;
					case 40:
					{
						int num3;
						switch (num3)
						{
						case 0:
							this.ᜂ(A_0, xlsChartSerie);
							num2 = 16;
							continue;
						case 1:
							this.ᜅ(A_0, xlsChartSerie, A_3);
							num2 = 5;
							continue;
						case 2:
							this.ᜆ(A_0, xlsChartSerie, A_3);
							num2 = 23;
							continue;
						case 3:
						{
							object[] array;
							xlsChartSerie.CategoryLabels = this.ᜀ(A_0, xlsChartSerie, out array);
							num2 = 0;
							continue;
						}
						case 4:
						{
							object[] array;
							xlsChartSerie.Values = this.ᜀ(A_0, xlsChartSerie, out array);
							if (true)
							{
							}
							num2 = 24;
							continue;
						}
						case 5:
							this.ᜂ(A_0, xlsChartSerie, A_3);
							num2 = 15;
							continue;
						default:
							num2 = 22;
							continue;
						}
						break;
					}
					case 41:
						goto IL_045C;
					case 42:
						goto IL_0279;
					case 43:
						goto IL_0279;
					}
					if (A_0 == null)
					{
						num2 = 10;
						continue;
					}
					num2 = 39;
					continue;
					IL_0162:
					xlsChartSerie = (XlsChartSerie)A_1.Series.Add(excelChartType);
					num2 = 18;
					continue;
					IL_0203:
					A_0.Skip();
					num2 = 43;
					continue;
					IL_0217:
					num2 = 32;
					continue;
					IL_0250:
					num2 = 14;
					continue;
					IL_0279:
					num2 = 35;
					continue;
					IL_02E0:
					excelChartType = A_2;
					num2 = 30;
					continue;
					IL_03EC:
					num2 = 11;
					continue;
					IL_045C:
					this.ᜃ(A_0, xlsChartSerie, A_3);
					num2 = 29;
				}
				IL_00EE:
				throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⭉⡋⭍≏", num));
				IL_029E:
				A_0.Read();
				return xlsChartSerie;
				IL_0531:
				throw new ArgumentNullException(RecordTableEnumerator.b("╅⁇⭉㹋㩍", num));
			}
			}
		}

		// Token: 0x06001F4A RID: 8010 RVA: 0x0011567C File Offset: 0x0011467C
		private void ᜃ(XmlReader A_0, XlsChartSerie A_1, RelationsCollection A_2)
		{
			int num = 19;
			if (true)
			{
			}
			int num2 = 32;
			for (;;)
			{
				bool flag;
				switch (num2)
				{
				case 0:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("⁈⽊㕌", num)))
					{
						num2 = 2;
						continue;
					}
					string text = spr\u1AA0.ᜄ(A_0);
					A_1.Index = int.Parse(text);
					num2 = 11;
					continue;
				}
				case 1:
					goto IL_0151;
				case 2:
					num2 = 30;
					continue;
				case 3:
					num2 = 19;
					continue;
				case 4:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("㵈㍊", num)))
					{
						num2 = 18;
						continue;
					}
					this.ᜀ(A_0, A_1);
					num2 = 1;
					continue;
				}
				case 5:
					goto IL_01AF;
				case 6:
					A_1.InvertNegaColor = new bool?(XmlConvert.ToBoolean(A_0.Value));
					num2 = 26;
					continue;
				case 7:
					num2 = 34;
					continue;
				case 8:
					if (A_1 == null)
					{
						num2 = 14;
						continue;
					}
					num2 = 22;
					continue;
				case 9:
					goto IL_01FF;
				case 10:
					goto IL_00C1;
				case 11:
					goto IL_0151;
				case 12:
					goto IL_02A4;
				case 13:
					num2 = 4;
					continue;
				case 14:
					goto IL_03AC;
				case 15:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 3;
						continue;
					}
					A_0.Skip();
					num2 = 29;
					continue;
				case 16:
					num2 = 0;
					continue;
				case 17:
					goto IL_0151;
				case 18:
					num2 = 20;
					continue;
				case 19:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 16;
						continue;
					}
					goto IL_00FC;
				}
				case 20:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("㩈㭊ᵌ㵎", num)))
					{
						num2 = 25;
						continue;
					}
					this.ᜀ(A_0, A_1, A_2);
					num2 = 28;
					continue;
				}
				case 21:
					goto IL_00FC;
				case 22:
					if (A_0.LocalName != RecordTableEnumerator.b("㩈⹊㽌", num))
					{
						num2 = 12;
						continue;
					}
					A_0.Read();
					flag = true;
					num2 = 17;
					continue;
				case 23:
					goto IL_0151;
				case 24:
					goto IL_0151;
				case 25:
					num2 = 27;
					continue;
				case 26:
					goto IL_0151;
				case 27:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("⁈╊㭌⩎⍐❒᱔ㅖ\u1758㹚㩜㹞ᕠ\u0a62፤ɦ", num)))
					{
						num2 = 5;
						continue;
					}
					num2 = 31;
					continue;
				}
				case 28:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01AF;
					default:
						if (false)
						{
						}
						goto IL_0151;
					}
					break;
				case 29:
					goto IL_0151;
				case 30:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("♈㥊⥌⩎⍐", num)))
					{
						num2 = 13;
						continue;
					}
					spr\u1AA0.ᜄ(A_0);
					num2 = 24;
					continue;
				}
				case 31:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㽈⩊⅌", num)))
					{
						num2 = 6;
						continue;
					}
					goto IL_0151;
				case 33:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num2 = 7;
						continue;
					}
					return;
				case 34:
					if (!flag)
					{
						num2 = 9;
						continue;
					}
					num2 = 15;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 10;
					continue;
				}
				num2 = 8;
				continue;
				IL_00FC:
				flag = false;
				num2 = 23;
				continue;
				IL_0151:
				num2 = 33;
				continue;
				IL_01AF:
				num2 = 21;
			}
			IL_00C1:
			throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊ⱌ⭎㑐⅒", num));
			IL_01FF:
			return;
			IL_02A4:
			throw new XmlException(RecordTableEnumerator.b("᱈╊⡌㝎⅐㙒㙔⍖㱘㽚絜❞ౠར䕤፦ࡨ౪䍬", num));
			IL_03AC:
			throw new ArgumentNullException(RecordTableEnumerator.b("㩈⹊㽌♎㑐⁒", num));
		}

		// Token: 0x06001F4B RID: 8011 RVA: 0x00115AA4 File Offset: 0x00114AA4
		private void ᜀ(XmlReader A_0, XlsChartSerie A_1)
		{
			int num = 9;
			int num2 = 24;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!A_0.IsEmptyElement)
					{
						num2 = 12;
						continue;
					}
					goto IL_0304;
				case 1:
					goto IL_010A;
				case 2:
					num2 = 15;
					continue;
				case 3:
					goto IL_0105;
				case 4:
					goto IL_020D;
				case 5:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 21;
						continue;
					}
					goto IL_010A;
				}
				case 6:
					goto IL_009A;
				case 7:
					if (A_0.LocalName != RecordTableEnumerator.b("䬾㥀", num))
					{
						num2 = 3;
						continue;
					}
					num2 = 0;
					continue;
				case 8:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("䤾", num)))
					{
						num2 = 2;
						continue;
					}
					A_1.Name = A_0.ReadElementContentAsString();
					num2 = 13;
					continue;
				}
				case 9:
					goto IL_020D;
				case 10:
					if (A_1.IsDefaultName)
					{
						num2 = 22;
						continue;
					}
					goto IL_0195;
				case 11:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 16;
						continue;
					}
					goto IL_0195;
				case 12:
					A_0.Read();
					num2 = 4;
					continue;
				case 13:
					goto IL_020D;
				case 14:
					num2 = 1;
					continue;
				case 15:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("䰾㕀ㅂᝄ≆⽈", num)))
					{
						num2 = 14;
						continue;
					}
					A_1.Name = RecordTableEnumerator.b("Ⱦ", num) + this.ᜃ(A_0);
					num2 = 9;
					continue;
				}
				case 16:
					num2 = 5;
					continue;
				case 17:
					goto IL_020D;
				case 18:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 19;
						continue;
					}
					num2 = 10;
					continue;
				case 19:
					goto IL_022D;
				case 20:
					goto IL_0155;
				case 21:
					num2 = 8;
					continue;
				case 22:
					num2 = 11;
					continue;
				case 23:
					goto IL_020D;
				case 25:
					if (A_1 == null)
					{
						num2 = 20;
						continue;
					}
					num2 = 7;
					continue;
				}
				if (A_0 == null)
				{
					if (true)
					{
					}
					num2 = 6;
					continue;
				}
				num2 = 25;
				continue;
				IL_010A:
				A_0.Skip();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_025A;
				default:
					if (false)
					{
					}
					num2 = 23;
					continue;
				}
				IL_0195:
				A_0.Skip();
				num2 = 17;
				continue;
				IL_020D:
				num2 = 18;
			}
			IL_009A:
			throw new ArgumentNullException(RecordTableEnumerator.b("䴾⑀≂⅄≆㭈", num));
			IL_0105:
			throw new XmlException(RecordTableEnumerator.b("樾⽀♂㵄㝆ⱈ⡊㥌⩎㕐獒ⵔ㩖㕘筚⥜㹞٠䵢", num));
			IL_0155:
			goto IL_025A;
			IL_022D:
			goto IL_0304;
			IL_025A:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰾⑀ㅂⱄ≆㩈", num));
			IL_0304:
			A_0.Read();
		}

		// Token: 0x06001F4C RID: 8012 RVA: 0x00115DBC File Offset: 0x00114DBC
		private void ᜂ(XmlReader A_0, XlsChartSerie A_1, RelationsCollection A_2)
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				int num2 = 18;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00AF;
					case 1:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("ⱀ≂㝄ⱆⱈ㥊", num)))
						{
							num2 = 5;
							continue;
						}
						IChartDataPoint chartDataPoint;
						XlsChartSerieDataFormat xlsChartSerieDataFormat = chartDataPoint.DataFormat as XlsChartSerieDataFormat;
						sprវ sprវ;
						this.ᜁ(A_0, xlsChartSerieDataFormat, sprវ.\u1718());
						num2 = 9;
						continue;
					}
					case 2:
						goto IL_0212;
					case 3:
						num2 = 26;
						continue;
					case 4:
						num2 = 1;
						continue;
					case 5:
						num2 = 15;
						continue;
					case 6:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 20;
							continue;
						}
						A_0.Read();
						num2 = 10;
						continue;
					case 7:
						goto IL_01ED;
					case 8:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("㉀㍂ᕄ㕆", num)))
						{
							num2 = 4;
							continue;
						}
						num2 = 23;
						continue;
					}
					case 9:
						goto IL_01ED;
					case 10:
						goto IL_01ED;
					case 11:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 3;
							continue;
						}
						goto IL_01D9;
					}
					case 12:
						goto IL_01ED;
					case 13:
					{
						sprវ sprវ = A_1.ParentChart.ParentWorkbook.DataHolder;
						A_0.Read();
						IChartDataPoint chartDataPoint = null;
						num2 = 12;
						continue;
					}
					case 14:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 2;
							continue;
						}
						num2 = 6;
						continue;
					case 15:
						goto IL_01D9;
					case 16:
						goto IL_01ED;
					case 17:
						goto IL_01ED;
					case 19:
						if (A_0.LocalName != RecordTableEnumerator.b("╀ፂㅄ", num))
						{
							num2 = 24;
							continue;
						}
						num2 = 25;
						continue;
					case 20:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03CA;
						default:
							if (false)
							{
							}
							num2 = 11;
							continue;
						}
						break;
					case 21:
						goto IL_03E8;
					case 22:
						if (A_1 == null)
						{
							num2 = 21;
							continue;
						}
						num2 = 19;
						continue;
					case 23:
					{
						IChartDataPoint chartDataPoint;
						if (chartDataPoint == null)
						{
							num2 = 28;
							continue;
						}
						XlsChartSerieDataFormat xlsChartSerieDataFormat2 = chartDataPoint.DataFormat as XlsChartSerieDataFormat;
						xlsChartSerieDataFormat2.HasLineProperties = true;
						xlsChartSerieDataFormat2.HasInterior = true;
						spr\u1A7B spr_u1A7B = new spr\u1A7B(xlsChartSerieDataFormat2.LineProperties, xlsChartSerieDataFormat2.Interior as XlsChartInterior, xlsChartSerieDataFormat2.Fill as spr\u1C26, xlsChartSerieDataFormat2.Shadow, xlsChartSerieDataFormat2.Format3D);
						sprវ sprវ;
						spr\u1AA0.ᜀ(A_0, spr_u1A7B, sprវ, A_2);
						num2 = 17;
						continue;
					}
					case 24:
						goto IL_0287;
					case 25:
						if (!A_0.IsEmptyElement)
						{
							num2 = 13;
							continue;
						}
						goto IL_03FE;
					case 26:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("⡀❂㵄", num)))
						{
							num2 = 27;
							continue;
						}
						string text = spr\u1AA0.ᜄ(A_0);
						int num3 = int.Parse(text);
						IChartDataPoint chartDataPoint = A_1.DataPoints[num3];
						num2 = 7;
						continue;
					}
					case 27:
						num2 = 8;
						continue;
					case 28:
						goto IL_00D2;
					}
					if (A_0 == null)
					{
						num2 = 0;
						continue;
					}
					goto IL_03CA;
					IL_01D9:
					A_0.Skip();
					num2 = 16;
					continue;
					IL_01ED:
					num2 = 14;
					continue;
					IL_03CA:
					num2 = 22;
				}
				IL_00AF:
				throw new ArgumentNullException(RecordTableEnumerator.b("㍀♂⑄⍆ⱈ㥊", num));
				IL_00D2:
				throw new XmlException();
				IL_0212:
				goto IL_03FE;
				IL_0287:
				throw new XmlException();
				IL_03E8:
				throw new ArgumentNullException(RecordTableEnumerator.b("㉀♂㝄⹆ⱈ㡊", num));
				IL_03FE:
				if (true)
				{
				}
				A_0.Read();
				return;
			}
			}
		}

		// Token: 0x06001F4D RID: 8013 RVA: 0x001161D8 File Offset: 0x001151D8
		private IXLSRange ᜀ(XmlReader A_0, XlsChartSerie A_1, out object[] A_2)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				int num2 = 28;
				IXLSRange ixlsrange;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_04D2;
					case 1:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("ㅁぃ㑅ᩇ⽉⩋", num)))
						{
							num2 = 13;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0578;
						default:
						{
							if (false)
							{
							}
							bool flag = true;
							string text = this.ᜃ(A_0);
							num2 = 40;
							continue;
						}
						}
						break;
					}
					case 2:
						num2 = 42;
						continue;
					case 3:
						goto IL_04D2;
					case 4:
						if (ixlsrange != null)
						{
							num2 = 9;
							continue;
						}
						return ixlsrange;
					case 5:
					{
						string text;
						if (text.StartsWith(RecordTableEnumerator.b("橁", num)))
						{
							num2 = 49;
							continue;
						}
						goto IL_06C4;
					}
					case 6:
						goto IL_06C4;
					case 7:
						goto IL_04D2;
					case 8:
					{
						XlsWorkbook xlsWorkbook = A_1.ParentBook;
						FormulaUtil formulaUtil = xlsWorkbook.DataHolder.\u1718().ᜀ();
						string text;
						Ptg[] array = formulaUtil.ᜃ(text);
						sprỜ sprỜ = array[0] as sprỜ;
						ixlsrange = sprỜ.ᜀ(xlsWorkbook, xlsWorkbook.Worksheets[0]);
						goto IL_0578;
					}
					case 9:
						num2 = 51;
						continue;
					case 10:
						num2 = 5;
						continue;
					case 11:
					{
						string text;
						if (text.Split(new char[] { ',' }).Length > 1)
						{
							num2 = 45;
							continue;
						}
						goto IL_04D2;
					}
					case 12:
					{
						string text;
						A_1.StrRefFormula = text;
						num2 = 3;
						continue;
					}
					case 13:
						num2 = 20;
						continue;
					case 14:
						if (ixlsrange is XlsRange)
						{
							num2 = 35;
							continue;
						}
						num2 = 31;
						continue;
					case 15:
						A_0.Read();
						num2 = 30;
						continue;
					case 16:
						goto IL_04D2;
					case 17:
						goto IL_0634;
					case 18:
						num2 = 32;
						continue;
					case 19:
					{
						string text;
						if (text.EndsWith(RecordTableEnumerator.b("歁", num)))
						{
							num2 = 23;
							continue;
						}
						goto IL_06C4;
					}
					case 20:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("⽁ㅃ⩅㱇⍉K㡍㱏ő⁓\u2455\u0a57㽙㩛", num)))
						{
							num2 = 22;
							continue;
						}
						bool flag2 = true;
						string text = this.ᜂ(A_0);
						num2 = 0;
						continue;
					}
					case 21:
					{
						string text;
						if (text != null)
						{
							num2 = 8;
							continue;
						}
						return ixlsrange;
					}
					case 22:
						num2 = 29;
						continue;
					case 23:
					{
						string text = text.Substring(1, text.Length - 2);
						num2 = 6;
						continue;
					}
					case 24:
						goto IL_04D2;
					case 25:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_0264;
					}
					case 26:
						goto IL_04D2;
					case 27:
					{
						if (A_1 == null)
						{
							num2 = 17;
							continue;
						}
						A_0.Read();
						string text = null;
						A_2 = null;
						bool flag3 = false;
						bool flag = false;
						bool flag2 = false;
						num2 = 43;
						continue;
					}
					case 29:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("ⱁㅃ⭅ч⍉㡋", num)))
						{
							num2 = 18;
							continue;
						}
						A_2 = this.ᜁ(A_0);
						num2 = 24;
						continue;
					}
					case 30:
					{
						string text;
						if (text != null)
						{
							num2 = 10;
							continue;
						}
						goto IL_06C4;
					}
					case 31:
						if (ixlsrange is XlsName)
						{
							num2 = 34;
							continue;
						}
						return ixlsrange;
					case 32:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("ㅁぃ㑅ч⍉㡋", num)))
						{
							num2 = 39;
							continue;
						}
						if (true)
						{
						}
						A_2 = this.ᜁ(A_0);
						num2 = 7;
						continue;
					}
					case 33:
						goto IL_025F;
					case 34:
					{
						bool flag3;
						(ixlsrange as XlsName).IsNumReference = flag3;
						bool flag;
						(ixlsrange as XlsName).IsStringReference = flag;
						bool flag2;
						(ixlsrange as XlsName).IsMultiReference = flag2;
						num2 = 38;
						continue;
					}
					case 35:
					{
						bool flag3;
						(ixlsrange as XlsRange).IsNumReference = flag3;
						bool flag;
						(ixlsrange as XlsRange).IsStringReference = flag;
						bool flag2;
						(ixlsrange as XlsRange).IsMultiReference = flag2;
						num2 = 33;
						continue;
					}
					case 36:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 50;
							continue;
						}
						A_0.Skip();
						num2 = 26;
						continue;
					case 37:
						goto IL_0112;
					case 38:
						goto IL_031D;
					case 39:
						num2 = 46;
						continue;
					case 40:
					{
						string text;
						if (text.Split(new char[] { ',' }).Length > 1)
						{
							num2 = 12;
							continue;
						}
						goto IL_04D2;
					}
					case 41:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 15;
							continue;
						}
						num2 = 36;
						continue;
					case 42:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("ⱁㅃ⭅ᩇ⽉⩋", num)))
						{
							num2 = 48;
							continue;
						}
						bool flag3 = true;
						string text = this.ᜀ(A_0, out A_2);
						num2 = 11;
						continue;
					}
					case 43:
						goto IL_04D2;
					case 44:
						goto IL_02E5;
					case 45:
					{
						string text;
						A_1.NumRefFormula = text;
						num2 = 47;
						continue;
					}
					case 46:
						goto IL_0264;
					case 47:
						goto IL_04D2;
					case 48:
						num2 = 1;
						continue;
					case 49:
						num2 = 19;
						continue;
					case 50:
						num2 = 25;
						continue;
					case 51:
						if (ixlsrange is spr\u20A6)
						{
							num2 = 52;
							continue;
						}
						num2 = 14;
						continue;
					case 52:
					{
						bool flag3;
						(ixlsrange as spr\u20A6).ᜀ(flag3);
						bool flag;
						(ixlsrange as spr\u20A6).ᜁ(flag);
						bool flag2;
						(ixlsrange as spr\u20A6).ᜂ(flag2);
						num2 = 44;
						continue;
					}
					}
					if (A_0 == null)
					{
						num2 = 37;
						continue;
					}
					num2 = 27;
					continue;
					IL_0264:
					A_0.Skip();
					num2 = 16;
					continue;
					IL_04D2:
					num2 = 41;
					continue;
					IL_0578:
					num2 = 4;
					continue;
					IL_06C4:
					IWorksheet worksheet = A_1.ParentBook.Worksheets[0];
					ixlsrange = null;
					num2 = 21;
				}
				IL_0112:
				throw new ArgumentNullException(RecordTableEnumerator.b("ぁ⅃❅ⱇ⽉㹋", num));
				IL_025F:
				IL_02E5:
				IL_031D:
				return ixlsrange;
				IL_0634:
				throw new ArgumentNullException(RecordTableEnumerator.b("ㅁ⅃㑅ⅇ⽉㽋", num));
			}
			}
		}

		// Token: 0x06001F4E RID: 8014 RVA: 0x001168E4 File Offset: 0x001158E4
		private string ᜀ(XmlReader A_0, out object[] A_1)
		{
			int num = 8;
			int num2 = 12;
			string text;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0131;
				case 1:
					goto IL_00D4;
				case 2:
					goto IL_0131;
				case 3:
					goto IL_0131;
				case 4:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("倽㔿⽁\u0743❅⭇≉⥋", num)))
					{
						num2 = 14;
						continue;
					}
					A_1 = this.ᜁ(A_0);
					num2 = 20;
					continue;
				}
				case 5:
					num2 = 4;
					continue;
				case 6:
					num2 = 19;
					continue;
				case 7:
					goto IL_011B;
				case 8:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 9;
						continue;
					}
					num2 = 10;
					continue;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_016A;
					}
					break;
				case 10:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 6;
						continue;
					}
					A_0.Skip();
					num2 = 2;
					continue;
				case 11:
					A_1 = null;
					num2 = 3;
					continue;
				case 13:
					goto IL_007C;
				case 14:
					num2 = 1;
					continue;
				case 15:
					num2 = 21;
					continue;
				case 16:
					if (A_0.LocalName != RecordTableEnumerator.b("倽㔿⽁ᙃ⍅⹇", num))
					{
						num2 = 7;
						continue;
					}
					A_0.Read();
					text = null;
					A_1 = null;
					num2 = 18;
					continue;
				case 17:
					goto IL_0131;
				case 18:
					goto IL_0131;
				case 19:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 15;
						continue;
					}
					goto IL_00D4;
				}
				case 20:
					if (A_1.Length == 0)
					{
						num2 = 11;
						continue;
					}
					goto IL_0131;
				case 21:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("堽", num)))
					{
						num2 = 5;
						continue;
					}
					text = A_0.ReadElementContentAsString();
					num2 = 0;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 13;
					continue;
				}
				num2 = 16;
				continue;
				IL_00D4:
				A_0.Skip();
				num2 = 17;
				continue;
				IL_0131:
				num2 = 8;
			}
			IL_007C:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
			IL_011B:
			if (true)
			{
			}
			throw new XmlException(RecordTableEnumerator.b("欽⸿❁㱃㙅ⵇ⥉㡋⭍㑏牑ⱓ㭕㑗穙⡛㽝ݟ䱡", num));
			IL_016A:
			if (false)
			{
			}
			A_0.Read();
			return text;
		}

		// Token: 0x06001F4F RID: 8015 RVA: 0x00116B80 File Offset: 0x00115B80
		private string ᜃ(XmlReader A_0)
		{
			int num = 12;
			int num2 = 0;
			string text;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					num2 = 11;
					continue;
				case 2:
					goto IL_00D3;
				case 3:
					goto IL_0156;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0069;
					default:
						if (false)
						{
						}
						goto IL_0136;
					}
					break;
				case 5:
					num2 = 8;
					continue;
				case 6:
					goto IL_0064;
				case 7:
					goto IL_0069;
				case 8:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_0107;
				}
				case 9:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 5;
						continue;
					}
					A_0.Skip();
					num2 = 10;
					continue;
				case 10:
					goto IL_0136;
				case 11:
				{
					string localName;
					if (localName == RecordTableEnumerator.b("⑁", num))
					{
						num2 = 7;
						continue;
					}
					goto IL_0107;
				}
				case 12:
					goto IL_0136;
				case 13:
					if (A_0.LocalName != RecordTableEnumerator.b("ㅁぃ㑅ᩇ⽉⩋", num))
					{
						num2 = 2;
						continue;
					}
					A_0.Read();
					text = null;
					num2 = 15;
					continue;
				case 14:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 3;
						continue;
					}
					num2 = 9;
					continue;
				case 15:
					goto IL_0136;
				}
				if (A_0 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 13;
				continue;
				IL_0069:
				text = A_0.ReadElementContentAsString();
				num2 = 12;
				continue;
				IL_0107:
				A_0.Skip();
				num2 = 4;
				continue;
				IL_0136:
				num2 = 14;
			}
			IL_0064:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("ぁ⅃❅ⱇ⽉㹋", num));
			IL_00D3:
			throw new XmlException(RecordTableEnumerator.b("ᝁ⩃⍅ぇ㩉⥋ⵍ\u244f㝑こ癕⁗㝙せ繝ᑟ\u0361\u0363䡥", num));
			IL_0156:
			A_0.Read();
			return text;
		}

		// Token: 0x06001F50 RID: 8016 RVA: 0x00116D84 File Offset: 0x00115D84
		private string ᜂ(XmlReader A_0)
		{
			int num = 3;
			int num2 = 3;
			string text;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0069;
				case 1:
					goto IL_00DB;
				case 2:
					goto IL_0156;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0069;
					default:
						if (false)
						{
						}
						goto IL_0136;
					}
					break;
				case 5:
					if (A_0.LocalName != RecordTableEnumerator.b("吸为儼䬾⡀ག㍄⭆ᩈ㽊㽌ᵎ㑐㕒", num))
					{
						num2 = 1;
						continue;
					}
					A_0.Read();
					text = null;
					num2 = 8;
					continue;
				case 6:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 2;
						continue;
					}
					num2 = 11;
					continue;
				case 7:
					goto IL_0136;
				case 8:
					goto IL_0136;
				case 9:
				{
					string localName;
					if (localName == RecordTableEnumerator.b("弸", num))
					{
						num2 = 0;
						continue;
					}
					goto IL_0107;
				}
				case 10:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						if (true)
						{
						}
						num2 = 15;
						continue;
					}
					goto IL_0107;
				}
				case 11:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 13;
						continue;
					}
					A_0.Skip();
					num2 = 12;
					continue;
				case 12:
					goto IL_0136;
				case 13:
					num2 = 10;
					continue;
				case 14:
					goto IL_0064;
				case 15:
					num2 = 9;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 14;
					continue;
				}
				num2 = 5;
				continue;
				IL_0069:
				text = A_0.ReadElementContentAsString();
				num2 = 7;
				continue;
				IL_0107:
				A_0.Skip();
				num2 = 4;
				continue;
				IL_0136:
				num2 = 6;
			}
			IL_0064:
			throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
			IL_00DB:
			throw new XmlException(RecordTableEnumerator.b("永唺堼䜾ㅀ♂♄㍆ⱈ⽊浌㝎㱐㽒畔⍖㡘㱚獜", num));
			IL_0156:
			A_0.Read();
			return text;
		}

		// Token: 0x06001F51 RID: 8017 RVA: 0x00116F88 File Offset: 0x00115F88
		private void ᜀ(XmlReader A_0, XlsChartSerie A_1, spr\u2306 A_2)
		{
			int num = 17;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_006F;
				case 1:
					if (A_0.LocalName != RecordTableEnumerator.b("⩆⡈㥊♌⩎⍐", num))
					{
						num2 = 0;
						continue;
					}
					goto IL_00F9;
				case 2:
					goto IL_00F7;
				case 4:
					goto IL_003F;
				case 5:
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					num2 = 1;
					continue;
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
			IL_003F:
			goto IL_00A9;
			IL_006F:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00A9:
				throw new ArgumentNullException(RecordTableEnumerator.b("㕆ⱈ⩊⥌⩎⍐", num));
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				throw new XmlException(RecordTableEnumerator.b("ቆ❈⹊㕌㽎㑐げ⅔㉖㵘筚╜㉞ൠ䍢ᅤ٦\u0e68䕪", num));
			}
			IL_00F7:
			throw new ArgumentNullException(RecordTableEnumerator.b("㑆ⱈ㥊\u244c⩎≐", num));
			IL_00F9:
			IChartSerieDataFormat format = A_1.Format;
			this.ᜁ(A_0, format, A_2);
		}

		// Token: 0x06001F52 RID: 8018 RVA: 0x001170A0 File Offset: 0x001160A0
		private void ᜁ(XmlReader A_0, IChartSerieDataFormat A_1, spr\u2306 A_2)
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				bool flag;
				for (;;)
				{
					flag = true;
					int num2 = 13;
					for (;;)
					{
						string localName;
						switch (num2)
						{
						case 0:
							goto IL_019D;
						case 1:
						{
							if (!(localName == RecordTableEnumerator.b("㑆え♊⽌⁎㵐", num)))
							{
								num2 = 2;
								continue;
							}
							string text = spr\u1AA0.ᜄ(A_0);
							XLSXChartMarkerType xlsxchartMarkerType = (XLSXChartMarkerType)Enum.Parse(typeof(XLSXChartMarkerType), text, false);
							A_1.MarkerStyle = (ChartMarkerType)xlsxchartMarkerType;
							num2 = 20;
							continue;
						}
						case 2:
							num2 = 10;
							continue;
						case 3:
							goto IL_0167;
						case 4:
							goto IL_0167;
						case 5:
							if (true)
							{
							}
							num2 = 8;
							continue;
						case 6:
							goto IL_0167;
						case 7:
							goto IL_01F7;
						case 8:
							if ((localName = A_0.LocalName) != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_01F7;
						case 9:
							num2 = 1;
							continue;
						case 10:
							if (!(localName == RecordTableEnumerator.b("㑆⁈ㅊ⡌", num)))
							{
								num2 = 16;
								continue;
							}
							A_1.MarkerSize = spr\u1AA0.ᜂ(A_0);
							num2 = 15;
							continue;
						case 11:
							if (A_0.NodeType == XmlNodeType.Element)
							{
								num2 = 5;
								continue;
							}
							A_0.Skip();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_019D;
							default:
								if (false)
								{
								}
								num2 = 4;
								continue;
							}
							break;
						case 12:
							num2 = 7;
							continue;
						case 13:
							if (!A_0.IsEmptyElement)
							{
								num2 = 17;
								continue;
							}
							goto IL_029E;
						case 14:
							if (A_0.NodeType == XmlNodeType.EndElement)
							{
								num2 = 18;
								continue;
							}
							num2 = 11;
							continue;
						case 15:
							goto IL_0167;
						case 16:
							num2 = 0;
							continue;
						case 17:
							A_0.Read();
							num2 = 3;
							continue;
						case 18:
							goto IL_018C;
						case 19:
							goto IL_0167;
						case 20:
							goto IL_0167;
						}
						break;
						IL_019D:
						if (!(localName == RecordTableEnumerator.b("㑆㥈ᭊ㽌", num)))
						{
							num2 = 12;
							continue;
						}
						flag = false;
						this.ᜀ(A_0, A_1, A_2);
						num2 = 19;
						continue;
						IL_0167:
						num2 = 14;
						continue;
						IL_01F7:
						A_0.Skip();
						num2 = 6;
					}
				}
				IL_018C:
				IL_029E:
				((XlsChartSerieDataFormat)A_1).MarkerFormat.ᜁ(flag);
				A_0.Read();
				return;
			}
			}
		}

		// Token: 0x06001F53 RID: 8019 RVA: 0x00117364 File Offset: 0x00116364
		private void ᜀ(XmlReader A_0, IChartSerieDataFormat A_1, spr\u2306 A_2)
		{
			int num = 0;
			switch (0)
			{
			default:
				for (;;)
				{
					string localName = A_0.LocalName;
					int num2 = 7;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_022F;
						case 1:
							goto IL_022F;
						case 2:
							goto IL_022F;
						case 3:
							num2 = 6;
							continue;
						case 4:
							num2 = 17;
							continue;
						case 5:
						{
							string localName2;
							if (!(localName2 == RecordTableEnumerator.b("儵䨷嬹堻砽⤿⹁⡃", num)))
							{
								num2 = 3;
								continue;
							}
							GradientStops gradientStops = spr\u1AA0.ᜂ(A_0, A_2);
							XlsChartSerieDataFormat xlsChartSerieDataFormat;
							sprᣐ sprᣐ = xlsChartSerieDataFormat.MarkerFormat;
							sprᣐ.ᜁ(false);
							sprᣐ.ᜀ(false);
							sprᣐ.ᜂ(false);
							xlsChartSerieDataFormat.MarkerBackColorObject.ᜀ(gradientStops[0].OColor, true);
							xlsChartSerieDataFormat.MarkerGradient = gradientStops;
							goto IL_036E;
						}
						case 6:
						{
							string localName2;
							if (!(localName2 == RecordTableEnumerator.b("娵嘷", num)))
							{
								num2 = 20;
								continue;
							}
							XlsChartSerieDataFormat xlsChartSerieDataFormat;
							xlsChartSerieDataFormat.MarkerFormat.ᜂ(!this.ᜀ(A_0, xlsChartSerieDataFormat.MarkerForeColorObject, A_2, xlsChartSerieDataFormat));
							num2 = 0;
							continue;
						}
						case 7:
							if (true)
							{
							}
							if (!A_0.IsEmptyElement)
							{
								num2 = 15;
								continue;
							}
							goto IL_037F;
						case 8:
						{
							string localName2;
							if (!(localName2 == RecordTableEnumerator.b("䔵圷嘹唻娽ؿ⭁⡃⩅", num)))
							{
								num2 = 21;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_036E;
							default:
							{
								if (false)
								{
								}
								XlsChartSerieDataFormat xlsChartSerieDataFormat;
								spr\u1AA0.ᜀ(A_0, A_2, xlsChartSerieDataFormat.MarkerBackgroundColor);
								num2 = 23;
								continue;
							}
							}
							break;
						}
						case 9:
							goto IL_022F;
						case 10:
							if (A_0.NodeType == XmlNodeType.Element)
							{
								num2 = 4;
								continue;
							}
							A_0.Skip();
							num2 = 16;
							continue;
						case 11:
							num2 = 8;
							continue;
						case 12:
							goto IL_0259;
						case 13:
							num2 = 22;
							continue;
						case 14:
						{
							string localName2;
							if (!(localName2 == RecordTableEnumerator.b("堵圷簹唻刽ⰿ", num)))
							{
								num2 = 24;
								continue;
							}
							XlsChartSerieDataFormat xlsChartSerieDataFormat;
							xlsChartSerieDataFormat.MarkerFormat.ᜀ(true);
							A_0.Read();
							num2 = 2;
							continue;
						}
						case 15:
						{
							A_0.Read();
							XlsChartSerieDataFormat xlsChartSerieDataFormat = A_1 as XlsChartSerieDataFormat;
							num2 = 1;
							continue;
						}
						case 16:
							goto IL_022F;
						case 17:
						{
							string localName2;
							if ((localName2 = A_0.LocalName) != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_0259;
						}
						case 18:
							if (A_0.NodeType != XmlNodeType.EndElement)
							{
								num2 = 13;
								continue;
							}
							goto IL_037F;
						case 19:
							goto IL_022F;
						case 20:
							num2 = 14;
							continue;
						case 21:
							num2 = 5;
							continue;
						case 22:
							if (!(A_0.LocalName != localName))
							{
								num2 = 25;
								continue;
							}
							num2 = 10;
							continue;
						case 23:
							goto IL_022F;
						case 24:
							num2 = 12;
							continue;
						case 25:
							goto IL_01EE;
						}
						break;
						IL_022F:
						num2 = 18;
						continue;
						IL_0259:
						A_0.Skip();
						num2 = 19;
						continue;
						IL_036E:
						num2 = 9;
					}
				}
				IL_01EE:
				IL_037F:
				A_0.Read();
				return;
			}
		}

		// Token: 0x06001F54 RID: 8020 RVA: 0x001176F8 File Offset: 0x001166F8
		private bool ᜀ(XmlReader A_0, OColor A_1, spr\u2306 A_2, XlsChartSerieDataFormat A_3)
		{
			int num = 9;
			switch (0)
			{
			default:
			{
				bool flag;
				for (;;)
				{
					flag = false;
					int num2 = 100000;
					Stream stream = ShapeParser.ReadNodeAsStream(A_0);
					stream.Position = 0L;
					A_0 = UtilityMethods.ᜀ(stream);
					A_3.MarkerLineStream = stream;
					int num3;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_016B:
						A_0.Skip();
						num3 = 12;
						break;
					default:
						if (false)
						{
						}
						num3 = 13;
						break;
					}
					for (;;)
					{
						switch (num3)
						{
						case 0:
							num3 = 4;
							continue;
						case 1:
							A_0.Read();
							num3 = 3;
							continue;
						case 2:
							goto IL_0151;
						case 3:
							goto IL_012F;
						case 4:
						{
							string localName;
							if ((localName = A_0.LocalName) != null)
							{
								num3 = 6;
								continue;
							}
							goto IL_00C3;
						}
						case 5:
							spr\u1AA0.ᜀ(A_0, A_2, A_1, out num2);
							A_3.MarkerTransparencyValue = (double)((float)num2 / 100000f);
							flag = true;
							num3 = 7;
							continue;
						case 6:
							num3 = 11;
							continue;
						case 7:
							goto IL_012F;
						case 8:
							if (A_0.NodeType == XmlNodeType.Element)
							{
								num3 = 0;
								continue;
							}
							goto IL_016B;
						case 9:
							goto IL_012F;
						case 10:
							if (A_0.NodeType == XmlNodeType.EndElement)
							{
								num3 = 2;
								continue;
							}
							num3 = 8;
							continue;
						case 11:
						{
							string localName;
							if (localName == RecordTableEnumerator.b("䰾⹀⽂ⱄ⍆\u0f48≊⅌⍎", num))
							{
								num3 = 5;
								continue;
							}
							goto IL_00C3;
						}
						case 12:
							goto IL_012F;
						case 13:
							if (!A_0.IsEmptyElement)
							{
								num3 = 1;
								continue;
							}
							goto IL_01E6;
						}
						break;
						IL_00C3:
						A_0.Skip();
						if (true)
						{
						}
						num3 = 9;
						continue;
						IL_012F:
						num3 = 10;
					}
				}
				IL_0151:
				IL_01E6:
				A_0.Read();
				return flag;
			}
			}
		}

		// Token: 0x06001F55 RID: 8021 RVA: 0x001178F4 File Offset: 0x001168F4
		private void ᜁ(XmlReader A_0, XlsChartSerie A_1, RelationsCollection A_2)
		{
			int num = 14;
			switch (0)
			{
			default:
			{
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 3;
						continue;
					case 1:
						goto IL_0212;
					case 2:
						num2 = 15;
						continue;
					case 3:
						goto IL_0133;
					case 4:
						goto IL_0212;
					case 5:
						num2 = 21;
						continue;
					case 6:
						if (true)
						{
						}
						break;
					case 7:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 17;
							continue;
						}
						num2 = 13;
						continue;
					case 8:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 11;
							continue;
						}
						goto IL_0133;
					}
					case 9:
						if (A_1 == null)
						{
							num2 = 10;
							continue;
						}
						num2 = 16;
						continue;
					case 10:
						goto IL_0181;
					case 11:
						num2 = 23;
						continue;
					case 12:
						goto IL_00A4;
					case 13:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 19;
							continue;
						}
						A_0.Skip();
						num2 = 18;
						continue;
					case 14:
						goto IL_012E;
					case 15:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("ㅃ㙅\u0a47⭉㹋㵍", num)))
						{
							num2 = 5;
							continue;
						}
						XlsChartFormat xlsChartFormat;
						IChartDropBar firstDropBar = xlsChartFormat.FirstDropBar;
						sprវ sprវ;
						this.ᜀ(A_0, firstDropBar, sprវ, A_2);
						goto IL_02FB;
					}
					case 16:
					{
						if (A_0.LocalName != RecordTableEnumerator.b("ㅃ㙅\u0c47╉㭋⁍\u124f㍑♓╕", num))
						{
							num2 = 14;
							continue;
						}
						XlsChartFormat xlsChartFormat = (XlsChartFormat)A_1.Format.Options;
						sprវ sprវ = A_1.ParentBook.DataHolder;
						A_0.Read();
						num2 = 24;
						continue;
					}
					case 17:
						goto IL_0237;
					case 18:
						goto IL_0212;
					case 19:
						num2 = 8;
						continue;
					case 20:
						goto IL_0212;
					case 21:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("⁃⥅㽇⑉\u0e4b⽍≏⅑", num)))
						{
							num2 = 0;
							continue;
						}
						XlsChartFormat xlsChartFormat;
						IChartDropBar secondDropBar = xlsChartFormat.SecondDropBar;
						sprវ sprវ;
						this.ᜀ(A_0, secondDropBar, sprវ, A_2);
						num2 = 4;
						continue;
					}
					case 22:
						goto IL_0212;
					case 23:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("⍃❅㡇ᵉ╋⩍\u244f㩑", num)))
						{
							num2 = 2;
							continue;
						}
						spr\u1AA0.ᜂ(A_0);
						num2 = 22;
						continue;
					}
					case 24:
						goto IL_0212;
					}
					if (A_0 == null)
					{
						num2 = 12;
						continue;
					}
					num2 = 9;
					continue;
					IL_0133:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_02FB:
						num2 = 1;
						continue;
					default:
						if (false)
						{
						}
						A_0.Skip();
						num2 = 20;
						continue;
					}
					IL_0212:
					num2 = 7;
				}
				IL_00A4:
				throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
				IL_012E:
				throw new XmlException(RecordTableEnumerator.b("ᅃ⡅ⵇ㉉㱋⭍㍏♑ㅓ㉕硗≙ㅛ㉝䁟ᙡգť䙧", num));
				IL_0181:
				throw new ArgumentNullException(RecordTableEnumerator.b("㝃⍅㩇⍉⥋㵍", num));
				IL_0237:
				A_0.Read();
				return;
			}
			}
		}

		// Token: 0x06001F56 RID: 8022 RVA: 0x00117C58 File Offset: 0x00116C58
		private void ᜀ(XmlReader A_0, IChartDropBar A_1, sprវ A_2, RelationsCollection A_3)
		{
			int num = 1;
			int num2 = 14;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						if (true)
						{
						}
						num2 = 10;
						continue;
					}
					goto IL_0104;
				case 1:
					goto IL_00FF;
				case 2:
					goto IL_017D;
				case 3:
					goto IL_00B5;
				case 4:
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					num2 = 12;
					continue;
				case 5:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 7;
						continue;
					}
					num2 = 0;
					continue;
				case 6:
					A_0.Read();
					num2 = 2;
					continue;
				case 7:
					goto IL_01A0;
				case 8:
					goto IL_017D;
				case 9:
				{
					spr\u1A7B spr_u1A7B = new spr\u1A7B(A_1.LineProperties, A_1.Interior as XlsChartInterior, A_1.Fill as spr\u1C26, A_1.Shadow, A_1.Format3D);
					spr\u1AA0.ᜀ(A_0, spr_u1A7B, A_2, A_3);
					num2 = 3;
					continue;
				}
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B5;
					default:
						if (false)
						{
						}
						num2 = 11;
						continue;
					}
					break;
				case 11:
					if (A_0.LocalName == RecordTableEnumerator.b("䐶䤸欺似", num))
					{
						num2 = 9;
						continue;
					}
					goto IL_0104;
				case 12:
					if (!A_0.IsEmptyElement)
					{
						num2 = 6;
						continue;
					}
					goto IL_01EA;
				case 13:
					goto IL_0063;
				}
				if (A_0 == null)
				{
					num2 = 13;
					continue;
				}
				num2 = 4;
				continue;
				IL_0104:
				A_0.Skip();
				num2 = 8;
				continue;
				IL_017D:
				num2 = 5;
				continue;
				IL_00B5:
				goto IL_017D;
			}
			IL_0063:
			throw new ArgumentNullException(RecordTableEnumerator.b("䔶尸娺夼娾㍀", num));
			IL_00FF:
			throw new ArgumentNullException(RecordTableEnumerator.b("匶䬸吺䴼紾\u2040ㅂ", num));
			IL_01A0:
			IL_01EA:
			A_0.Read();
		}

		// Token: 0x06001F57 RID: 8023 RVA: 0x00117E58 File Offset: 0x00116E58
		private void ᜀ(XmlReader A_0, XlsChart A_1)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				int num2 = 24;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_023D;
					case 1:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("㩈⍊≌㡎ݐ㙒❔⍖᭘㑚⽜㭞Ѡᅢ", num)))
						{
							num2 = 11;
							continue;
						}
						IChartDataTable dataTable;
						dataTable.HasVertBorder = spr\u1AA0.ᜃ(A_0);
						num2 = 17;
						continue;
					}
					case 2:
						if (!A_0.IsEmptyElement)
						{
							num2 = 22;
							continue;
						}
						goto IL_0447;
					case 3:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 18;
							continue;
						}
						num2 = 13;
						continue;
					case 4:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("㩈⍊≌㡎ᩐ㙒ⱔ\u2456", num)))
						{
							num2 = 30;
							continue;
						}
						IChartDataTable dataTable;
						dataTable.ShowSeriesKeys = spr\u1AA0.ᜃ(A_0);
						num2 = 12;
						continue;
					}
					case 5:
						goto IL_0425;
					case 6:
						goto IL_023D;
					case 7:
					{
						if (true)
						{
						}
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 25;
							continue;
						}
						goto IL_0229;
					}
					case 8:
						goto IL_00C2;
					case 9:
						num2 = 7;
						continue;
					case 10:
						goto IL_023D;
					case 11:
						num2 = 20;
						continue;
					case 12:
						goto IL_023D;
					case 13:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 9;
							continue;
						}
						A_0.Skip();
						num2 = 0;
						continue;
					case 14:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("㵈㍊ᵌ㵎", num)))
						{
							num2 = 31;
							continue;
						}
						IChartDataTable dataTable;
						sprᮟ textArea = dataTable.TextArea;
						spr\u2306 spr_u;
						this.ᜀ(A_0, textArea, spr_u);
						num2 = 29;
						continue;
					}
					case 15:
						goto IL_0229;
					case 16:
						num2 = 4;
						continue;
					case 17:
						goto IL_023D;
					case 18:
						goto IL_026C;
					case 19:
						num2 = 1;
						continue;
					case 20:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("㩈⍊≌㡎Ṑ♒⅔㭖じ㕚㡜", num)))
						{
							num2 = 16;
							continue;
						}
						IChartDataTable dataTable;
						dataTable.HasBorders = spr\u1AA0.ᜃ(A_0);
						num2 = 32;
						continue;
					}
					case 21:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("㩈⍊≌㡎ᥐ㱒❔ⵖ᭘㑚⽜㭞Ѡᅢ", num)))
						{
							num2 = 19;
							continue;
						}
						IChartDataTable dataTable;
						dataTable.HasHorzBorder = spr\u1AA0.ᜃ(A_0);
						num2 = 27;
						continue;
					}
					case 22:
					{
						A_0.Read();
						IChartDataTable dataTable = A_1.DataTable;
						num2 = 10;
						continue;
					}
					case 23:
						if (A_0.LocalName != RecordTableEnumerator.b("ⵈὊⱌⵎ㵐㙒", num))
						{
							num2 = 26;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0229;
						default:
						{
							if (false)
							{
							}
							spr\u2306 spr_u = A_1.ParentWorkbook.DataHolder.\u1718();
							A_1.HasDataTable = true;
							num2 = 2;
							continue;
						}
						}
						break;
					case 25:
						num2 = 21;
						continue;
					case 26:
						goto IL_02ED;
					case 27:
						goto IL_023D;
					case 28:
						if (A_1 == null)
						{
							num2 = 5;
							continue;
						}
						num2 = 23;
						continue;
					case 29:
						goto IL_023D;
					case 30:
						num2 = 14;
						continue;
					case 31:
						num2 = 15;
						continue;
					case 32:
						goto IL_023D;
					}
					if (A_0 == null)
					{
						num2 = 8;
						continue;
					}
					num2 = 28;
					continue;
					IL_0229:
					A_0.Skip();
					num2 = 6;
					continue;
					IL_023D:
					num2 = 3;
				}
				IL_00C2:
				throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊ⱌ⭎㑐⅒", num));
				IL_026C:
				goto IL_0447;
				IL_02ED:
				throw new XmlException(RecordTableEnumerator.b("᱈╊⡌㝎⅐㙒㙔⍖㱘㽚絜❞ౠར䕤፦ࡨ౪䍬", num));
				IL_0425:
				throw new ArgumentNullException(RecordTableEnumerator.b("⩈⍊ⱌ㵎═", num));
				IL_0447:
				A_0.Read();
				return;
			}
			}
		}

		// Token: 0x06001F58 RID: 8024 RVA: 0x001182B4 File Offset: 0x001172B4
		private void ᜀ(XmlReader A_0, XlsChartSerie A_1, RelationsCollection A_2)
		{
			int num = 15;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					num2 = 4;
					continue;
				case 2:
					goto IL_00F7;
				case 3:
					goto IL_006F;
				case 4:
					if (A_0.LocalName != RecordTableEnumerator.b("㙄㝆᥈㥊", num))
					{
						num2 = 3;
						continue;
					}
					goto IL_00F9;
				case 5:
					goto IL_003F;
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
			IL_003F:
			goto IL_00A9;
			IL_006F:
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00A9:
				throw new ArgumentNullException(RecordTableEnumerator.b("㝄≆⡈⽊⡌㵎", num));
			default:
				if (false)
				{
				}
				throw new XmlException(RecordTableEnumerator.b("၄⥆ⱈ㍊㵌⩎㉐❒ご㍖祘⍚ぜ㍞䅠ᝢѤf", num));
			}
			IL_00F7:
			throw new ArgumentNullException(RecordTableEnumerator.b("㙄≆㭈≊⡌㱎", num));
			IL_00F9:
			XlsChartSerieDataFormat xlsChartSerieDataFormat = (XlsChartSerieDataFormat)A_1.Format;
			sprវ sprវ = A_1.ParentChart.DataHolder.ᜋ();
			spr\u230D spr_u230D = new spr\u230D(xlsChartSerieDataFormat);
			spr\u1AA0.ᜀ(A_0, spr_u230D, sprវ, A_2);
		}

		// Token: 0x06001F59 RID: 8025 RVA: 0x001183E8 File Offset: 0x001173E8
		private void ᜀ(XmlReader A_0, sprᮟ A_1, spr\u2306 A_2)
		{
			int num = 19;
			int num2 = 14;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 18;
					continue;
				case 1:
					if (A_0.LocalName == RecordTableEnumerator.b("ⵈ⹊⭌ᵎŐ⅒", num))
					{
						num2 = 10;
						continue;
					}
					goto IL_0299;
				case 2:
					goto IL_0077;
				case 3:
					goto IL_0122;
				case 4:
					if (!(A_0.LocalName != RecordTableEnumerator.b("ⵈ⹊⭌ᵎŐ⅒", num)))
					{
						num2 = 13;
						continue;
					}
					A_0.Read();
					num2 = 8;
					continue;
				case 5:
					goto IL_0104;
				case 6:
					goto IL_018B;
				case 7:
					if (A_1 == null)
					{
						num2 = 3;
						continue;
					}
					num2 = 16;
					continue;
				case 8:
					goto IL_00AF;
				case 9:
					goto IL_00AF;
				case 10:
					spr\u1AA0.ᜀ(A_0, A_1, A_2, null);
					num2 = 5;
					continue;
				case 11:
					if (!(A_0.LocalName != RecordTableEnumerator.b("㵈㍊ᵌ㵎", num)))
					{
						num2 = 6;
						continue;
					}
					A_0.Read();
					num2 = 12;
					continue;
				case 12:
					goto IL_015A;
				case 13:
					goto IL_0124;
				case 15:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num2 = 0;
						continue;
					}
					goto IL_0124;
				case 16:
					if (A_0.LocalName != RecordTableEnumerator.b("㵈㍊ᵌ㵎", num))
					{
						num2 = 19;
						continue;
					}
					A_0.Read();
					A_1.ᜀ(ChartParagraphType.Default);
					num2 = 9;
					continue;
				case 17:
					num2 = 4;
					continue;
				case 18:
					if (A_0.LocalName != RecordTableEnumerator.b("㵈㍊ᵌ㵎", num))
					{
						num2 = 17;
						continue;
					}
					goto IL_0124;
				case 19:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0104;
					default:
						goto IL_024D;
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 7;
				continue;
				IL_00AF:
				num2 = 15;
				continue;
				IL_0124:
				num2 = 1;
				continue;
				IL_015A:
				num2 = 11;
				continue;
				IL_0104:
				goto IL_015A;
			}
			IL_0077:
			throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊ⱌ⭎㑐⅒", num));
			IL_0122:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㵈⹊㕌㭎ᝐ㱒❔㩖㡘⽚⥜㙞འѢ", num));
			IL_018B:
			goto IL_0299;
			IL_024D:
			if (false)
			{
			}
			throw new XmlException(RecordTableEnumerator.b("᱈╊⡌㝎⅐㙒㙔⍖㱘㽚絜❞ౠར䕤፦ࡨ౪", num));
			IL_0299:
			A_0.Read();
		}

		// Token: 0x06001F5A RID: 8026 RVA: 0x00118698 File Offset: 0x00117698
		private object[] ᜁ(XmlReader A_0)
		{
			int num = 0;
			int num2 = 9;
			List<object> list;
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
					goto IL_013A;
				case 1:
					this.ᜀ(A_0, list);
					num2 = 4;
					continue;
				case 2:
					goto IL_0060;
				case 3:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 10;
						continue;
					}
					A_0.Skip();
					num2 = 12;
					continue;
				case 4:
					goto IL_013A;
				case 5:
					goto IL_013A;
				case 6:
					goto IL_015A;
				case 7:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_0065;
				}
				case 8:
					goto IL_00F9;
				case 10:
					num2 = 7;
					continue;
				case 11:
					num2 = 14;
					continue;
				case 12:
					goto IL_013A;
				case 13:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 6;
						continue;
					}
					num2 = 3;
					continue;
				case 14:
				{
					string localName;
					if (localName == RecordTableEnumerator.b("䘵䰷", num))
					{
						num2 = 1;
						continue;
					}
					goto IL_0065;
				}
				}
				IL_0055:
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				A_0.Read();
				list = new List<object>();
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
				goto IL_0055;
				IL_0065:
				A_0.Skip();
				num2 = 5;
				continue;
				IL_013A:
				num2 = 13;
			}
			IL_0060:
			throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷嬹堻嬽㈿", num));
			IL_00F9:
			if (true)
			{
			}
			return list.ToArray();
			IL_015A:
			A_0.Read();
			return list.ToArray();
		}

		// Token: 0x06001F5B RID: 8027 RVA: 0x00118868 File Offset: 0x00117868
		private object ᜀ(XmlReader A_0)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				int num2 = 1;
				for (;;)
				{
					string text;
					NumberStyles numberStyles;
					switch (num2)
					{
					case 0:
					{
						double num3;
						if (double.TryParse(text, numberStyles, CultureInfo.InvariantCulture, out num3))
						{
							goto IL_00B2;
						}
						object obj = text;
						num2 = 3;
						continue;
					}
					case 1:
						if (true)
						{
						}
						break;
					case 2:
					{
						object obj;
						return obj;
					}
					case 3:
					{
						object obj;
						return obj;
					}
					case 4:
						goto IL_0055;
					case 5:
					{
						double num3;
						object obj = num3;
						num2 = 2;
						continue;
					}
					}
					if (A_0 == null)
					{
						num2 = 4;
						continue;
					}
					text = A_0.ReadElementContentAsString();
					numberStyles = NumberStyles.Number;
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
					IL_00B2:
					num2 = 5;
				}
				IL_0055:
				throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
			}
			}
		}

		// Token: 0x06001F5C RID: 8028 RVA: 0x0011895C File Offset: 0x0011795C
		private void ᜀ(XmlReader A_0, List<object> A_1)
		{
			int num = 1;
			int num2 = 22;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 == null)
					{
						num2 = 9;
						continue;
					}
					num2 = 1;
					continue;
				case 1:
					if (A_0.LocalName != RecordTableEnumerator.b("䜶䴸", num))
					{
						num2 = 10;
						continue;
					}
					num2 = 8;
					continue;
				case 2:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 7;
						continue;
					}
					goto IL_0110;
				}
				case 3:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 5;
						continue;
					}
					A_0.Skip();
					num2 = 19;
					continue;
				case 4:
					goto IL_017F;
				case 5:
					num2 = 2;
					continue;
				case 6:
					goto IL_01A7;
				case 7:
					num2 = 17;
					continue;
				case 8:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("帶崸䌺", num)))
					{
						num2 = 14;
						continue;
					}
					goto IL_01A7;
				case 9:
					goto IL_0158;
				case 10:
					goto IL_010B;
				case 11:
					A_1.Add(this.ᜀ(A_0));
					num2 = 20;
					continue;
				case 12:
					goto IL_017F;
				case 13:
					A_0.Read();
					goto IL_00BD;
				case 14:
					XmlConvert.ToInt32(A_0.Value);
					num2 = 6;
					continue;
				case 15:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 21;
						continue;
					}
					if (true)
					{
					}
					num2 = 3;
					continue;
				case 16:
					goto IL_0083;
				case 17:
				{
					string localName;
					if (localName == RecordTableEnumerator.b("䄶", num))
					{
						num2 = 11;
						continue;
					}
					goto IL_0110;
				}
				case 18:
					if (!A_0.IsEmptyElement)
					{
						num2 = 13;
						continue;
					}
					goto IL_02A7;
				case 19:
					goto IL_017F;
				case 20:
					goto IL_017F;
				case 21:
					goto IL_01A2;
				}
				if (A_0 == null)
				{
					num2 = 16;
					continue;
				}
				num2 = 0;
				continue;
				IL_00BD:
				num2 = 12;
				continue;
				IL_0110:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BD;
				default:
					if (false)
					{
					}
					A_0.Skip();
					num2 = 4;
					continue;
				}
				IL_017F:
				num2 = 15;
				continue;
				IL_01A7:
				num2 = 18;
			}
			IL_0083:
			throw new ArgumentNullException(RecordTableEnumerator.b("䔶尸娺夼娾㍀", num));
			IL_010B:
			throw new XmlException();
			IL_0158:
			throw new ArgumentNullException(RecordTableEnumerator.b("嬶倸䠺䤼", num));
			IL_01A2:
			IL_02A7:
			A_0.Read();
		}

		// Token: 0x040010E9 RID: 4329
		private string \u25D8\u0082\u00A5\u008C;

		// Token: 0x040010EA RID: 4330
		internal const float ᜀ = 18f;

		// Token: 0x040010EB RID: 4331
		private int[] \u25D9\u00A6\u0088\u009B;

		// Token: 0x040010EC RID: 4332
		private long \u25D9\u00AD\u008C\u0092;

		// Token: 0x040010ED RID: 4333
		private XlsWorkbook ᜁ;
	}
}
