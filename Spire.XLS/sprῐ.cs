using System;
using System.Collections.Generic;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Interfaces;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Charts;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.XmlReaders;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x02000584 RID: 1412
internal class sprῐ
{
	// Token: 0x06005567 RID: 21863 RVA: 0x00367EE4 File Offset: 0x00366EE4
	internal sprῐ()
	{
		int num = 16;
		base..ctor();
		if (sprῐ.ᜂ.Count == 0)
		{
			sprῐ.ᜂ.Add(RecordTableEnumerator.b("⹅ⅇⵉ\u244b", num), TickLabelPositionType.TickLabelPositionHigh);
			sprῐ.ᜂ.Add(RecordTableEnumerator.b("⩅❇㵉", num), TickLabelPositionType.TickLabelPositionLow);
			sprῐ.ᜂ.Add(RecordTableEnumerator.b("⡅ⵇ㉉㡋ᩍ㽏", num), TickLabelPositionType.TickLabelPositionNextToAxis);
			sprῐ.ᜂ.Add(RecordTableEnumerator.b("⡅❇⑉⥋", num), TickLabelPositionType.TickLabelPositionNone);
			sprῐ.ᜃ.Add(RecordTableEnumerator.b("⡅❇⑉⥋", num), TickMarkType.TickMarkNone);
			sprῐ.ᜃ.Add(RecordTableEnumerator.b("⽅♇", num), TickMarkType.TickMarkInside);
			sprῐ.ᜃ.Add(RecordTableEnumerator.b("⥅㵇㹉", num), TickMarkType.TickMarkOutside);
			sprῐ.ᜃ.Add(RecordTableEnumerator.b("╅㩇╉㽋㵍", num), TickMarkType.TickMarkCross);
		}
	}

	// Token: 0x06005568 RID: 21864 RVA: 0x00367FDC File Offset: 0x00366FDC
	internal sprῐ(XlsWorkbook A_0)
		: this()
	{
		this.ᜄ = A_0;
		spr\u1AA0.ᜀ(A_0);
	}

	// Token: 0x06005569 RID: 21865 RVA: 0x00367FFC File Offset: 0x00366FFC
	public void ᜁ(XmlReader A_0, XlsChartCategoryAxis A_1, RelationsCollection A_2, ExcelChartType A_3, spr\u2306 A_4)
	{
		int num = 8;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_003F;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00D1;
				default:
					goto IL_00B7;
				}
				break;
			case 3:
				if (A_0.LocalName != RecordTableEnumerator.b("娽ℿ㙁⅃\u0745ぇ", num))
				{
					num2 = 2;
					continue;
				}
				goto IL_00EF;
			case 4:
				goto IL_00ED;
			case 5:
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 3;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			IL_00D1:
			num2 = 5;
		}
		IL_003F:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
		IL_00B7:
		if (false)
		{
		}
		throw new XmlException(RecordTableEnumerator.b("欽⸿❁㱃㙅ⵇ⥉㡋⭍㑏牑ⱓ㭕㑗穙⡛㽝ݟ䱡", num));
		IL_00ED:
		throw new ArgumentNullException(RecordTableEnumerator.b("弽㠿⭁㝃", num));
		IL_00EF:
		A_0.Read();
		A_1.CategoryType = CategoryType.Time;
		this.ᜀ(A_0, A_1, A_2, A_3, A_4, new sprῐ.ᜀ(this.ᜂ));
		A_0.Read();
	}

	// Token: 0x0600556A RID: 21866 RVA: 0x00368130 File Offset: 0x00367130
	public void ᜀ(XmlReader A_0, XlsChartCategoryAxis A_1, RelationsCollection A_2, ExcelChartType A_3, spr\u2306 A_4)
	{
		int num = 13;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00D1;
				default:
					goto IL_00B7;
				}
				break;
			case 2:
				goto IL_003F;
			case 3:
				if (A_1 == null)
				{
					num2 = 5;
					continue;
				}
				if (true)
				{
				}
				num2 = 4;
				continue;
			case 4:
				if (A_0.LocalName != RecordTableEnumerator.b("⁂⑄㍆ࡈ㍊", num))
				{
					num2 = 1;
					continue;
				}
				goto IL_00EF;
			case 5:
				goto IL_00ED;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			IL_00D1:
			num2 = 3;
		}
		IL_003F:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⁄♆ⵈ⹊㽌", num));
		IL_00B7:
		if (false)
		{
		}
		throw new XmlException(RecordTableEnumerator.b("ㅂ⁄♆ⵈ⹊㽌", num));
		IL_00ED:
		throw new ArgumentNullException(RecordTableEnumerator.b("≂㵄⹆㩈", num));
		IL_00EF:
		A_0.Read();
		A_1.IsAutoMajor = true;
		A_1.IsAutoMinor = true;
		A_1.CategoryType = CategoryType.Category;
		this.ᜀ(A_0, A_1, A_2, A_3, A_4, new sprῐ.ᜀ(this.ᜃ));
		A_0.Read();
	}

	// Token: 0x0600556B RID: 21867 RVA: 0x00368274 File Offset: 0x00367274
	public void ᜀ(XmlReader A_0, XlsChartValueAxis A_1, RelationsCollection A_2, ExcelChartType A_3, spr\u2306 A_4)
	{
		int num = 14;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0092;
			case 2:
				if (true)
				{
				}
				if (A_1 == null)
				{
					goto IL_00E9;
				}
				num2 = 3;
				continue;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E9;
				default:
					if (false)
					{
					}
					if (A_0.LocalName != RecordTableEnumerator.b("㉃❅⑇\u0b49㑋", num))
					{
						num2 = 0;
						continue;
					}
					goto IL_00F6;
				}
				break;
			case 4:
				goto IL_003F;
			case 5:
				goto IL_00F4;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 2;
			continue;
			IL_00E9:
			num2 = 5;
		}
		IL_003F:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
		IL_0092:
		throw new XmlException(RecordTableEnumerator.b("ᅃ⡅ⵇ㉉㱋⭍㍏♑ㅓ㉕硗≙ㅛ㉝䁟ᙡգť䙧", num));
		IL_00F4:
		throw new ArgumentNullException(RecordTableEnumerator.b("㉃❅⑇㽉⥋ཌྷ⡏㭑❓", num));
		IL_00F6:
		A_0.Read();
		this.ᜀ(A_0, A_1, A_2, A_3, A_4, new sprῐ.ᜀ(this.ᜁ));
		A_0.Read();
	}

	// Token: 0x0600556C RID: 21868 RVA: 0x003683A0 File Offset: 0x003673A0
	public void ᜀ(XmlReader A_0, XlsChartSeriesAxis A_1, RelationsCollection A_2, ExcelChartType A_3, spr\u2306 A_4)
	{
		int num = 8;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				if (A_1 == null)
				{
					goto IL_00E9;
				}
				num2 = 4;
				continue;
			case 1:
				goto IL_00F4;
			case 2:
				goto IL_0092;
			case 3:
				goto IL_003F;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E9;
				default:
					if (false)
					{
					}
					if (A_0.LocalName != RecordTableEnumerator.b("䴽┿ぁՃ㹅", num))
					{
						num2 = 2;
						continue;
					}
					goto IL_00F6;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num2 = 0;
			continue;
			IL_00E9:
			num2 = 1;
		}
		IL_003F:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
		IL_0092:
		throw new XmlException(RecordTableEnumerator.b("欽⸿❁㱃㙅ⵇ⥉㡋⭍㑏牑ⱓ㭕㑗穙⡛㽝ݟ䱡", num));
		IL_00F4:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴽┿ぁⵃ⍅㭇\u0b49㑋❍⍏", num));
		IL_00F6:
		A_0.Read();
		A_1.AutoTickLabelSpacing = true;
		A_1.AutoTickMarkSpacing = true;
		this.ᜀ(A_0, A_1, A_2, A_3, A_4, new sprῐ.ᜀ(this.ᜀ));
		A_0.Read();
	}

	// Token: 0x0600556D RID: 21869 RVA: 0x003684D8 File Offset: 0x003674D8
	private void ᜀ(XmlReader A_0, XlsChartAxis A_1, RelationsCollection A_2, ExcelChartType A_3, spr\u2306 A_4, sprῐ.ᜀ A_5)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 11;
			for (;;)
			{
				IChartCategoryAxis chartCategoryAxis;
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_02AE;
				case 1:
					goto IL_02AE;
				case 2:
					goto IL_02AE;
				case 3:
					num2 = 46;
					continue;
				case 4:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 32;
						continue;
					}
					goto IL_01E9;
				}
				case 5:
					num2 = 51;
					continue;
				case 6:
				{
					spr\u20A3 spr_u20A;
					if (spr_u20A != null)
					{
						num2 = 27;
						continue;
					}
					return;
				}
				case 7:
					goto IL_0244;
				case 8:
					goto IL_032F;
				case 9:
					num2 = 12;
					continue;
				case 10:
					goto IL_02AE;
				case 12:
					goto IL_01E9;
				case 13:
					chartCategoryAxis = A_1.ParentXlsChart.SecondaryCategoryAxis;
					goto IL_07CB;
				case 14:
					num2 = 42;
					continue;
				case 15:
					goto IL_02AE;
				case 16:
				{
					if (A_1 == null)
					{
						num2 = 40;
						continue;
					}
					XlsChart xlsChart = A_1.ParentXlsChart;
					sprᡟ sprᡟ = xlsChart.DataHolder;
					sprវ sprវ = sprᡟ.ᜋ();
					RelationsCollection relationsCollection = xlsChart.Relations;
					bool flag = true;
					spr\u20A3 spr_u20A = null;
					A_1.Visible = true;
					num3 = -1;
					bool? flag2 = null;
					A_1.Visible = true;
					A_1.Font.FontName = RecordTableEnumerator.b("ɀ≂⥄⹆⭈㥊\u244c", num);
					A_1.Font.Size = 10.0;
					num2 = 34;
					continue;
				}
				case 17:
					goto IL_02AE;
				case 18:
					goto IL_02AE;
				case 19:
				{
					bool? flag2;
					A_1.Deleted = !flag2.Value;
					num2 = 22;
					continue;
				}
				case 20:
					if (A_3 != ExcelChartType.ScatterMarkers)
					{
						num2 = 5;
						continue;
					}
					goto IL_08BC;
				case 21:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num2 = 3;
						continue;
					}
					goto IL_0244;
				case 22:
					goto IL_0898;
				case 23:
					goto IL_02AE;
				case 24:
					goto IL_0132;
				case 25:
					goto IL_02FF;
				case 26:
				{
					int num4;
					switch (num4)
					{
					case 0:
						num3 = spr\u1AA0.ᜂ(A_0);
						num2 = 23;
						continue;
					case 1:
					{
						spr\u20A3 spr_u20A = this.ᜀ(A_0);
						num2 = 52;
						continue;
					}
					case 2:
					{
						bool? flag2 = new bool?(!spr\u1AA0.ᜃ(A_0));
						num2 = 1;
						continue;
					}
					case 3:
					{
						string text = this.ᜀ(A_0, A_1);
						A_1.AxisPosition = new ChartAxisPos?((ChartAxisPos)Enum.Parse(typeof(ChartAxisPos), text, false));
						num2 = 20;
						continue;
					}
					case 4:
					{
						A_1.HasMajorGridLines = true;
						sprវ sprវ;
						this.ᜀ(A_0, A_1.MajorGridLines, sprវ, A_2);
						num2 = 53;
						continue;
					}
					case 5:
					{
						if (true)
						{
						}
						A_1.HasMinorGridLines = true;
						sprវ sprវ;
						this.ᜀ(A_0, A_1.MinorGridLines, sprវ, A_2);
						num2 = 17;
						continue;
					}
					case 6:
					{
						sprᮟ sprᮟ = A_1.TitleArea as sprᮟ;
						sprវ sprវ;
						RelationsCollection relationsCollection;
						spr\u1AA0.ᜀ(A_0, sprᮟ, sprវ, relationsCollection);
						num2 = 59;
						continue;
					}
					case 7:
						this.ᜁ(A_0, A_1);
						num2 = 28;
						continue;
					case 8:
						A_1.MajorTickMark = this.ᜁ(A_0);
						num2 = 58;
						continue;
					case 9:
						A_1.MinorTickMark = this.ᜁ(A_0);
						num2 = 37;
						continue;
					case 10:
						this.ᜂ(A_0, A_1);
						num2 = 10;
						continue;
					case 11:
						this.ᜃ(A_0, A_1);
						num2 = 15;
						continue;
					case 12:
						this.ᜄ(A_0, A_1);
						num2 = 36;
						continue;
					case 13:
					{
						XlsChartValueAxis xlsChartValueAxis = spr\u2433.ᜀ(A_1) as XlsChartValueAxis;
						num2 = 43;
						continue;
					}
					case 14:
					{
						XlsChartInterior xlsChartInterior = A_1.FrameFormat.Interior as XlsChartInterior;
						xlsChartInterior.UseDefaultFormat = false;
						spr\u2436 spr_u = A_1.FrameFormat.Fill as spr\u2436;
						spr\u1772 spr_u2 = new spr\u1A7B(A_1.FrameFormat.Border as XlsChartBorder, xlsChartInterior, spr_u, A_1.ShadowProperties as ChartShadow, A_1.FrameFormat.Format3D);
						sprវ sprវ;
						spr\u1AA0.ᜀ(A_0, spr_u2, sprវ, A_2);
						num2 = 44;
						continue;
					}
					case 15:
						A_1.ParagraphType = ChartParagraphType.Default;
						this.ᜁ(A_0, A_1, A_4);
						num2 = 18;
						continue;
					case 16:
						A_1.\u1714 = spr\u1AA0.ᜄ(A_0);
						num2 = 2;
						continue;
					default:
						num2 = 9;
						continue;
					}
					break;
				}
				case 27:
				{
					spr\u20A3 spr_u20A;
					spr_u20A.ᜀ(A_1 as sprᦳ);
					num2 = 54;
					continue;
				}
				case 28:
					goto IL_02AE;
				case 29:
					goto IL_02AE;
				case 30:
					num2 = 4;
					continue;
				case 31:
					goto IL_02AE;
				case 32:
					num2 = 39;
					continue;
				case 33:
				{
					XlsChartValueAxis xlsChartValueAxis;
					xlsChartValueAxis.CrossesAt = spr\u1AA0.ᜁ(A_0);
					num2 = 50;
					continue;
				}
				case 34:
					goto IL_02AE;
				case 35:
					num2 = 26;
					continue;
				case 36:
					goto IL_02AE;
				case 37:
					goto IL_02AE;
				case 38:
					goto IL_02AE;
				case 39:
					if (spr\u22D2.ឨ == null)
					{
						num2 = 60;
						continue;
					}
					goto IL_032F;
				case 40:
					goto IL_075C;
				case 41:
					goto IL_02F3;
				case 42:
				{
					string text;
					if (text == RecordTableEnumerator.b("㕀", num))
					{
						num2 = 41;
						continue;
					}
					goto IL_02AE;
				}
				case 43:
				{
					XlsChartValueAxis xlsChartValueAxis;
					if (xlsChartValueAxis != null)
					{
						num2 = 33;
						continue;
					}
					(A_1 as XlsChartSeriesAxis).CrossesAt = spr\u1AA0.ᜂ(A_0);
					num2 = 38;
					continue;
				}
				case 44:
					goto IL_02AE;
				case 45:
				{
					string localName;
					int num4;
					if (spr\u22D2.ឨ.TryGetValue(localName, out num4))
					{
						num2 = 35;
						continue;
					}
					goto IL_01E9;
				}
				case 46:
				{
					bool flag;
					if (!flag)
					{
						num2 = 7;
						continue;
					}
					num2 = 57;
					continue;
				}
				case 47:
					goto IL_08BC;
				case 48:
				{
					string text;
					if (!(text == RecordTableEnumerator.b("⍀", num)))
					{
						num2 = 14;
						continue;
					}
					goto IL_02F3;
				}
				case 49:
					num2 = 13;
					continue;
				case 50:
					goto IL_02AE;
				case 51:
					if (A_3 == ExcelChartType.Bubble)
					{
						num2 = 47;
						continue;
					}
					goto IL_02AE;
				case 52:
					goto IL_02AE;
				case 53:
					goto IL_02AE;
				case 54:
					goto IL_02EE;
				case 55:
					chartCategoryAxis = A_1.ParentXlsChart.PrimaryCategoryAxis;
					goto IL_07CB;
				case 56:
				{
					bool? flag2;
					if (flag2 != null)
					{
						num2 = 19;
						continue;
					}
					goto IL_0898;
				}
				case 57:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 30;
						continue;
					}
					A_0.Skip();
					num2 = 31;
					continue;
				case 58:
					goto IL_02AE;
				case 59:
					goto IL_02AE;
				case 60:
					spr\u22D2.ឨ = new Dictionary<string, int>(17)
					{
						{
							RecordTableEnumerator.b("\u2040㭂\u0c44⍆", num),
							0
						},
						{
							RecordTableEnumerator.b("㉀⁂⑄⭆⁈╊⩌", num),
							1
						},
						{
							RecordTableEnumerator.b("╀♂⥄≆㵈⹊", num),
							2
						},
						{
							RecordTableEnumerator.b("\u2040㭂ᕄ⡆㩈", num),
							3
						},
						{
							RecordTableEnumerator.b("ⱀ≂⽄⡆㭈\u0c4a㽌♎㕐㽒㱔㥖㱘⡚", num),
							4
						},
						{
							RecordTableEnumerator.b("ⱀ⩂⭄⡆㭈\u0c4a㽌♎㕐㽒㱔㥖㱘⡚", num),
							5
						},
						{
							RecordTableEnumerator.b("㕀⩂ㅄ⭆ⱈ", num),
							6
						},
						{
							RecordTableEnumerator.b("⽀㙂⡄ņ⑈㽊", num),
							7
						},
						{
							RecordTableEnumerator.b("ⱀ≂⽄⡆㭈Ὂ\u244cⱎ㩐Ṓ㑔╖㉘", num),
							8
						},
						{
							RecordTableEnumerator.b("ⱀ⩂⭄⡆㭈Ὂ\u244cⱎ㩐Ṓ㑔╖㉘", num),
							9
						},
						{
							RecordTableEnumerator.b("㕀⩂♄ⱆՈ⥊⅌\u1f4e㹐⁒", num),
							10
						},
						{
							RecordTableEnumerator.b("≀ㅂ⩄㑆㩈\u0a4a㕌", num),
							11
						},
						{
							RecordTableEnumerator.b("≀ㅂ⩄㑆㩈⹊㹌", num),
							12
						},
						{
							RecordTableEnumerator.b("≀ㅂ⩄㑆㩈⹊㹌\u0e4e═", num),
							13
						},
						{
							RecordTableEnumerator.b("㉀㍂ᕄ㕆", num),
							14
						},
						{
							RecordTableEnumerator.b("㕀㭂ᕄ㕆", num),
							15
						},
						{
							RecordTableEnumerator.b("ⵀ⅂⥄ن╈ⱊ⍌", num),
							16
						}
					};
					num2 = 8;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 24;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_02FF;
				default:
					if (false)
					{
					}
					num2 = 16;
					continue;
				}
				IL_01E9:
				A_0.Skip();
				num2 = 29;
				continue;
				IL_0244:
				A_1.AxisId = num3;
				num2 = 56;
				continue;
				IL_02AE:
				num2 = 21;
				continue;
				IL_02F3:
				num2 = 25;
				continue;
				IL_02FF:
				if (!A_1.IsPrimary)
				{
					num2 = 49;
					continue;
				}
				num2 = 55;
				continue;
				IL_032F:
				num2 = 45;
				continue;
				IL_07CB:
				A_1 = chartCategoryAxis as XlsChartValueAxis;
				A_1.Visible = true;
				num2 = 0;
				continue;
				IL_0898:
				num2 = 6;
				continue;
				IL_08BC:
				num2 = 48;
			}
			IL_0132:
			throw new ArgumentNullException(RecordTableEnumerator.b("㍀♂⑄⍆ⱈ㥊", num));
			IL_02EE:
			return;
			IL_075C:
			throw new ArgumentNullException(RecordTableEnumerator.b("\u2040㭂ⱄ㑆", num));
		}
		}
	}

	// Token: 0x0600556E RID: 21870 RVA: 0x00368EC0 File Offset: 0x00367EC0
	private void ᜁ(XmlReader A_0, XlsChartAxis A_1, spr\u2306 A_2)
	{
		int num = 14;
		int num2 = 14;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 21;
				continue;
			case 1:
				goto IL_01F3;
			case 2:
				goto IL_01D3;
			case 3:
				if (!A_0.IsEmptyElement)
				{
					num2 = 22;
					continue;
				}
				goto IL_02CA;
			case 4:
				goto IL_01D3;
			case 5:
				num2 = 19;
				continue;
			case 6:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 1;
					continue;
				}
				num2 = 20;
				continue;
			case 7:
				goto IL_0166;
			case 8:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("♃⥅ⱇ㍉\u1c4b㱍", num)))
				{
					num2 = 0;
					continue;
				}
				this.ᜅ(A_0, A_1);
				num2 = 18;
				continue;
			}
			case 9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0158;
				default:
					if (false)
					{
					}
					num2 = 8;
					continue;
				}
				break;
			case 10:
				num2 = 11;
				continue;
			case 11:
				goto IL_0125;
			case 12:
				goto IL_0120;
			case 13:
				goto IL_01D3;
			case 15:
				if (A_0.LocalName != RecordTableEnumerator.b("ぃ㹅ᡇ㡉", num))
				{
					num2 = 12;
					continue;
				}
				A_1.Font.Size = 10.0;
				num2 = 3;
				continue;
			case 16:
				goto IL_01D3;
			case 17:
				goto IL_0158;
			case 18:
				goto IL_01D3;
			case 19:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 9;
					continue;
				}
				goto IL_0125;
			}
			case 20:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 5;
					continue;
				}
				A_0.Skip();
				num2 = 2;
				continue;
			case 21:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("㑃", num)))
				{
					num2 = 10;
					continue;
				}
				this.ᜀ(A_0, A_1, A_2);
				num2 = 13;
				continue;
			}
			case 22:
				A_0.Read();
				num2 = 16;
				continue;
			case 23:
				goto IL_0087;
			}
			if (A_0 == null)
			{
				num2 = 23;
				continue;
			}
			num2 = 17;
			continue;
			IL_0158:
			if (A_1 == null)
			{
				num2 = 7;
				continue;
			}
			num2 = 15;
			continue;
			IL_0125:
			A_0.Skip();
			if (true)
			{
			}
			num2 = 4;
			continue;
			IL_01D3:
			num2 = 6;
		}
		IL_0087:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
		IL_0120:
		throw new XmlException();
		IL_0166:
		throw new ArgumentNullException(RecordTableEnumerator.b("╃㹅ⅇ㥉", num));
		IL_01F3:
		IL_02CA:
		A_0.Read();
	}

	// Token: 0x0600556F RID: 21871 RVA: 0x003691A0 File Offset: 0x003681A0
	private void ᜀ(XmlReader A_0, XlsChartAxis A_1, spr\u2306 A_2)
	{
		int num = 3;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				num2 = 2;
				continue;
			case 2:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 9;
					continue;
				}
				goto IL_00AC;
			case 3:
				if (A_0.LocalName == RecordTableEnumerator.b("崸帺嬼派ᅀㅂ", num))
				{
					num2 = 8;
					continue;
				}
				goto IL_014B;
			case 5:
				IL_0011:
				break;
			case 6:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 7;
					continue;
				}
				goto IL_014B;
			case 7:
				num2 = 3;
				continue;
			case 8:
			{
				if (true)
				{
				}
				TextSettings textSettings = spr\u1AA0.ᜀ(A_0, A_2, new float?(10f));
				spr\u1AA0.ᜀ(A_1.Font as IInternalFont, textSettings);
				num2 = 0;
				continue;
			}
			case 9:
				goto IL_0109;
			case 10:
				if (A_0.LocalName == RecordTableEnumerator.b("䤸", num))
				{
					num2 = 1;
					continue;
				}
				goto IL_00AC;
			}
			IL_0047:
			num2 = 10;
			continue;
			goto IL_0047;
			IL_00AC:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0011;
			default:
				if (false)
				{
				}
				num2 = 6;
				continue;
			}
			IL_014B:
			A_0.Read();
			num2 = 4;
		}
		IL_0109:
		A_0.Read();
	}

	// Token: 0x06005570 RID: 21872 RVA: 0x00369318 File Offset: 0x00368318
	private void ᜅ(XmlReader A_0, XlsChartAxis A_1)
	{
		int num = 6;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00C2;
			case 1:
				goto IL_0093;
			case 2:
				goto IL_007E;
			case 3:
				if (A_0.LocalName != RecordTableEnumerator.b("帻儽\u243f㭁ᑃ㑅", num))
				{
					num2 = 2;
					continue;
				}
				num2 = 4;
				continue;
			case 4:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("主儽㐿", num)))
				{
					num2 = 8;
					continue;
				}
				goto IL_0143;
			case 6:
				goto IL_0088;
			case 7:
				goto IL_0048;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0088;
				default:
					if (false)
					{
					}
					A_1.TextRotationAngle = XmlConvert.ToInt32(A_0.Value) / 60000;
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 7;
				continue;
			}
			num2 = 6;
			continue;
			IL_0088:
			if (A_1 == null)
			{
				num2 = 1;
			}
			else
			{
				num2 = 3;
			}
		}
		IL_0048:
		throw new ArgumentNullException(RecordTableEnumerator.b("主嬽ℿ♁⅃㑅", num));
		IL_007E:
		throw new XmlException();
		IL_0093:
		throw new ArgumentNullException(RecordTableEnumerator.b("崻䘽⤿ㅁ", num));
		IL_00C2:
		IL_0143:
		A_0.MoveToElement();
		A_0.Skip();
	}

	// Token: 0x06005571 RID: 21873 RVA: 0x00369478 File Offset: 0x00368478
	private void ᜄ(XmlReader A_0, XlsChartAxis A_1)
	{
		int num = 2;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				if (A_0.LocalName != RecordTableEnumerator.b("嬷䠹医䴽㌿❁㝃", num))
				{
					num2 = 1;
					continue;
				}
				string text = spr\u1AA0.ᜄ(A_0);
				num2 = 3;
				continue;
			}
			case 1:
				goto IL_0097;
			case 3:
			{
				string text;
				if (text == RecordTableEnumerator.b("唷嬹䐻", num))
				{
					num2 = 7;
					continue;
				}
				goto IL_013B;
			}
			case 4:
				goto IL_0048;
			case 5:
				goto IL_013B;
			case 6:
				if (A_1 == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 0;
				continue;
			case 7:
			{
				IL_0125:
				XlsChartValueAxis xlsChartValueAxis = spr\u2433.ᜀ(A_1) as XlsChartValueAxis;
				xlsChartValueAxis.IsMaxCross = true;
				num2 = 5;
				continue;
			}
			case 8:
				goto IL_00BC;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 6;
			continue;
			IL_013B:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0125;
			default:
				goto IL_0151;
			}
		}
		IL_0048:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
		IL_0097:
		if (true)
		{
		}
		throw new XmlException(RecordTableEnumerator.b("洷吹夻䘽〿❁❃㉅ⵇ⹉汋㙍㵏㹑瑓≕㥗㵙牛", num));
		IL_00BC:
		throw new ArgumentNullException(RecordTableEnumerator.b("夷䈹唻䴽", num));
		IL_0151:
		if (false)
		{
		}
	}

	// Token: 0x06005572 RID: 21874 RVA: 0x003695DC File Offset: 0x003685DC
	private void ᜃ(XmlReader A_0, XlsChartAxis A_1)
	{
		int num = 3;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.LocalName != RecordTableEnumerator.b("娸䤺刼䰾㉀ɂ㵄", num))
				{
					num2 = 2;
					continue;
				}
				goto IL_00F0;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E0;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 2:
				goto IL_008F;
			case 3:
				goto IL_0062;
			case 4:
				goto IL_00EE;
			case 5:
				goto IL_00E0;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			if (true)
			{
			}
			num2 = 5;
			continue;
			IL_00E0:
			if (A_1 == null)
			{
				num2 = 4;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_0062:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
		IL_008F:
		throw new XmlException(RecordTableEnumerator.b("永唺堼䜾ㅀ♂♄㍆ⱈ⽊浌㝎㱐㽒畔⍖㡘㱚獜", num));
		IL_00EE:
		throw new ArgumentNullException(RecordTableEnumerator.b("堸䌺吼䰾", num));
		IL_00F0:
		A_0.Skip();
	}

	// Token: 0x06005573 RID: 21875 RVA: 0x003696E0 File Offset: 0x003686E0
	private TickMarkType ᜁ(XmlReader A_0)
	{
		int num = 3;
		for (;;)
		{
			if (true)
			{
			}
			if (A_0 != null)
			{
				goto IL_0050;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0036;
			}
		}
		IL_0036:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
		IL_0050:
		string text = spr\u1AA0.ᜄ(A_0);
		return sprῐ.ᜃ[text];
	}

	// Token: 0x06005574 RID: 21876 RVA: 0x00369750 File Offset: 0x00368750
	private void ᜂ(XmlReader A_0, XlsChartAxis A_1)
	{
		int num = 6;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00E0;
			case 1:
				if (A_0.LocalName != RecordTableEnumerator.b("䠻圽⌿⥁ࡃ⑅⑇ᩉ⍋㵍", num))
				{
					num2 = 3;
					continue;
				}
				goto IL_00F0;
			case 2:
				goto IL_00EE;
			case 3:
				goto IL_0097;
			case 4:
				goto IL_006A;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E0;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 0;
			continue;
			IL_00E0:
			if (A_1 == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_006A:
		throw new ArgumentNullException(RecordTableEnumerator.b("主嬽ℿ♁⅃㑅", num));
		IL_0097:
		throw new XmlException(RecordTableEnumerator.b("椻倽┿㩁㑃⍅⭇㹉⥋⩍灏⩑㥓㩕硗⹙㵛㥝也", num));
		IL_00EE:
		throw new ArgumentNullException(RecordTableEnumerator.b("崻䘽⤿ㅁ", num));
		IL_00F0:
		string text = spr\u1AA0.ᜄ(A_0);
		A_1.TickLabelPosition = sprῐ.ᜂ[text];
	}

	// Token: 0x06005575 RID: 21877 RVA: 0x00369868 File Offset: 0x00368868
	private void ᜁ(XmlReader A_0, XlsChartAxis A_1)
	{
		int num = 14;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00D2;
			case 1:
				goto IL_0164;
			case 2:
				if (true)
				{
				}
				A_1.NumberFormat = A_0.Value;
				num2 = 0;
				continue;
			case 3:
				goto IL_00CD;
			case 4:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("≃⥅㩇❉ⵋ㩍ፏ㵑こ㍕", num)))
				{
					goto IL_0138;
				}
				goto IL_00D2;
			case 6:
				A_1.IsSourceLinked = XmlConvert.ToBoolean(A_0.Value);
				num2 = 1;
				continue;
			case 7:
				goto IL_0197;
			case 8:
				if (A_0.LocalName != RecordTableEnumerator.b("⩃㍅╇\u0c49⅋㩍", num))
				{
					num2 = 7;
					continue;
				}
				num2 = 4;
				continue;
			case 9:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㝃⥅㵇㡉⽋⭍ᱏ㭑㩓㵕㵗㹙", num)))
				{
					num2 = 6;
					continue;
				}
				goto IL_01B0;
			case 10:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 8;
				continue;
			case 11:
				goto IL_0070;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0138:
				num2 = 2;
				continue;
			default:
				if (false)
				{
				}
				if (A_0 == null)
				{
					num2 = 11;
					continue;
				}
				num2 = 10;
				continue;
			}
			IL_00D2:
			num2 = 9;
		}
		IL_0070:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
		IL_00CD:
		throw new ArgumentNullException(RecordTableEnumerator.b("╃㹅ⅇ㥉", num));
		IL_0164:
		goto IL_01B0;
		IL_0197:
		throw new XmlException(RecordTableEnumerator.b("ᅃ⡅ⵇ㉉㱋⭍㍏♑ㅓ㉕硗≙ㅛ㉝䁟ᙡգť䙧", num));
		IL_01B0:
		A_0.Read();
	}

	// Token: 0x06005576 RID: 21878 RVA: 0x00369A2C File Offset: 0x00368A2C
	private void ᜀ(XmlReader A_0, IChartGridLine A_1, sprវ A_2, RelationsCollection A_3)
	{
		int num = 3;
		int num2 = 2;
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
				goto IL_01D0;
			case 1:
				goto IL_0163;
			case 3:
				goto IL_0163;
			case 4:
			{
				spr\u1A7B spr_u1A7B = new spr\u1A7B(A_1.Border, null, null, A_1.Shadow, A_1.Format3D);
				spr\u1AA0.ᜀ(A_0, spr_u1A7B, A_2, A_3);
				num2 = 13;
				continue;
			}
			case 5:
				goto IL_0186;
			case 6:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 7;
					continue;
				}
				goto IL_00E0;
			case 7:
				if (true)
				{
				}
				num2 = 14;
				continue;
			case 8:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 5;
					continue;
				}
				num2 = 6;
				continue;
			case 9:
				goto IL_0060;
			case 10:
				if (A_1 == null)
				{
					num2 = 11;
					continue;
				}
				num2 = 0;
				continue;
			case 11:
				goto IL_00DB;
			case 12:
				A_0.Read();
				num2 = 3;
				continue;
			case 13:
				goto IL_0163;
			case 14:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01A8;
				default:
					if (false)
					{
					}
					if (A_0.LocalName == RecordTableEnumerator.b("䨸䬺洼䴾", num))
					{
						num2 = 4;
						continue;
					}
					goto IL_00E0;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 9;
				continue;
			}
			num2 = 10;
			continue;
			IL_00E0:
			A_0.Skip();
			num2 = 1;
			continue;
			IL_0163:
			num2 = 8;
		}
		IL_0060:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
		IL_00DB:
		goto IL_01A8;
		IL_0186:
		goto IL_01D0;
		IL_01A8:
		throw new ArgumentNullException(RecordTableEnumerator.b("常䤺吼嬾\u0d40⩂⭄≆㩈", num));
		IL_01D0:
		A_0.Read();
	}

	// Token: 0x06005577 RID: 21879 RVA: 0x00369C10 File Offset: 0x00368C10
	private string ᜀ(XmlReader A_0, XlsChartAxis A_1)
	{
		int num = 14;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_006E:
			num2 = 0;
			break;
		default:
			if (false)
			{
			}
			num2 = 2;
			break;
		}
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
			case 3:
				goto IL_0058;
			}
			if (true)
			{
			}
			if (A_0 != null)
			{
				goto IL_006E;
			}
			num2 = 3;
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㉃❅⑇㽉⥋ཌྷ⡏㭑❓", num));
		IL_00A1:
		return spr\u1AA0.ᜄ(A_0);
	}

	// Token: 0x06005578 RID: 21880 RVA: 0x00369CC8 File Offset: 0x00368CC8
	private spr\u20A3 ᜀ(XmlReader A_0)
	{
		int num = 10;
		int num2 = 27;
		spr\u20A3 spr_u20A;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("⼿ぁⵃ⍅♇㹉ⵋ㩍㥏㵑㩓", num)))
				{
					num2 = 26;
					continue;
				}
				string text = spr\u1AA0.ᜄ(A_0);
				num2 = 2;
				continue;
			}
			case 1:
				goto IL_0207;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E0;
				default:
				{
					if (false)
					{
					}
					string text;
					if (text == RecordTableEnumerator.b("ⴿ⍁㱃\u0b45ⅇ⑉", num))
					{
						num2 = 3;
						continue;
					}
					goto IL_0207;
				}
				}
				break;
			case 3:
				spr_u20A.ᜁ = new bool?(true);
				num2 = 24;
				continue;
			case 4:
				goto IL_02CD;
			case 5:
				goto IL_0207;
			case 6:
				goto IL_0207;
			case 7:
				goto IL_0207;
			case 8:
				num2 = 0;
				continue;
			case 9:
				num2 = 25;
				continue;
			case 10:
				goto IL_0207;
			case 11:
				num2 = 13;
				continue;
			case 12:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("ⰿⵁ⍃х⥇㥉⥋", num)))
				{
					num2 = 8;
					continue;
				}
				A_0.Read();
				spr_u20A.ᜀ = new bool?(true);
				num2 = 15;
				continue;
			}
			case 13:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("ⴿ⭁⩃", num)))
				{
					num2 = 9;
					continue;
				}
				spr_u20A.ᜃ = new double?(spr\u1AA0.ᜁ(A_0));
				num2 = 10;
				continue;
			}
			case 14:
				num2 = 12;
				continue;
			case 15:
				goto IL_0207;
			case 16:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("ⴿ⍁㱃", num)))
				{
					num2 = 11;
					continue;
				}
				spr_u20A.ᜂ = new double?(spr\u1AA0.ᜁ(A_0));
				num2 = 5;
				continue;
			}
			case 17:
				if (A_0.LocalName != RecordTableEnumerator.b("㌿⅁╃⩅ⅇ⑉⭋", num))
				{
					num2 = 4;
					continue;
				}
				A_0.Read();
				spr_u20A = new spr\u20A3();
				goto IL_00E0;
			case 18:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 14;
					continue;
				}
				goto IL_01F4;
			}
			case 19:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 20;
					continue;
				}
				num2 = 22;
				continue;
			case 20:
				goto IL_022A;
			case 21:
				goto IL_00A2;
			case 22:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 23;
					continue;
				}
				A_0.Skip();
				num2 = 1;
				continue;
			case 23:
				num2 = 18;
				continue;
			case 24:
				goto IL_0207;
			case 25:
				goto IL_01F4;
			case 26:
				num2 = 16;
				continue;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 21;
				continue;
			}
			num2 = 17;
			continue;
			IL_00E0:
			num2 = 6;
			continue;
			IL_01F4:
			A_0.Skip();
			num2 = 7;
			continue;
			IL_0207:
			num2 = 19;
		}
		IL_00A2:
		throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
		IL_022A:
		A_0.Read();
		return spr_u20A;
		IL_02CD:
		throw new XmlException(RecordTableEnumerator.b("ᔿⱁ⅃㹅㡇⽉⽋㩍㕏㙑瑓⹕㕗㙙籛⩝şա䩣", num));
	}

	// Token: 0x06005579 RID: 21881 RVA: 0x0036A058 File Offset: 0x00369058
	private void ᜀ(XmlReader A_0, XlsChartValueAxis A_1, RelationsCollection A_2)
	{
		int num = 7;
		int num2 = 20;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0087;
			case 1:
				if (A_0.LocalName != RecordTableEnumerator.b("夼嘾㉀㍂၄⥆⁈㽊㹌", num))
				{
					num2 = 19;
					continue;
				}
				num2 = 4;
				continue;
			case 2:
				num2 = 15;
				continue;
			case 3:
				num2 = 16;
				continue;
			case 4:
				if (!A_0.IsEmptyElement)
				{
					num2 = 11;
					continue;
				}
				goto IL_02D7;
			case 5:
				goto IL_0106;
			case 6:
				goto IL_01D0;
			case 7:
				num2 = 5;
				continue;
			case 8:
				goto IL_01F0;
			case 9:
				goto IL_01D0;
			case 10:
				goto IL_0135;
			case 11:
				if (true)
				{
				}
				A_0.Read();
				num2 = 13;
				continue;
			case 12:
				if (A_1 == null)
				{
					num2 = 10;
					continue;
				}
				num2 = 1;
				continue;
			case 13:
				goto IL_01D0;
			case 14:
				goto IL_01D0;
			case 15:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("夼嘾㉀㍂၄⥆⁈㽊㹌\u034e㍐㽒", num)))
				{
					num2 = 7;
					continue;
				}
				A_1.HasDisplayUnitLabel = true;
				sprᮟ sprᮟ = A_1.DisplayUnitLabel as sprᮟ;
				sprវ sprវ = A_1.ParentXlsChart.ParentWorkbook.DataHolder;
				spr\u1AA0.ᜀ(A_0, sprᮟ, sprវ, A_2);
				num2 = 14;
				continue;
			}
			case 16:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 23;
					continue;
				}
				goto IL_0106;
			}
			case 17:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 3;
					continue;
				}
				A_0.Skip();
				num2 = 22;
				continue;
			case 18:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 8;
					continue;
				}
				num2 = 17;
				continue;
			case 19:
				goto IL_0101;
			case 21:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("弼䨾⡀⽂ㅄๆ❈Ṋ⍌♎═", num)))
				{
					num2 = 2;
					continue;
				}
				this.ᜀ(A_0, A_1);
				num2 = 6;
				continue;
			}
			case 22:
				goto IL_01D0;
			case 23:
				num2 = 21;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num2 = 12;
			continue;
			IL_0106:
			A_0.Skip();
			num2 = 9;
			continue;
			IL_01D0:
			num2 = 18;
		}
		IL_0087:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_01F0:
			goto IL_02D7;
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("似娾\u2040❂⁄㕆", num));
		}
		IL_0101:
		throw new XmlException();
		IL_0135:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬼帾ⵀ㙂⁄نㅈ≊㹌", num));
		IL_02D7:
		A_0.Read();
	}

	// Token: 0x0600557A RID: 21882 RVA: 0x0036A344 File Offset: 0x00369344
	private void ᜀ(XmlReader A_0, XlsChartValueAxis A_1)
	{
		int num = 19;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_006E:
			num2 = 1;
			break;
		default:
			if (false)
			{
			}
			num2 = 3;
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0058;
			case 1:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				goto IL_00A1;
			case 2:
				goto IL_008B;
			}
			if (true)
			{
			}
			if (A_0 != null)
			{
				goto IL_006E;
			}
			num2 = 0;
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊ⱌ⭎㑐⅒", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㽈⩊⅌㩎㑐ቒⵔ㹖⩘", num));
		IL_00A1:
		string text = spr\u1AA0.ᜄ(A_0);
		Excel2007ChartDisplayUnit excel2007ChartDisplayUnit = (Excel2007ChartDisplayUnit)Enum.Parse(typeof(Excel2007ChartDisplayUnit), text, false);
		A_1.DisplayUnit = (ChartDisplayUnitType)excel2007ChartDisplayUnit;
	}

	// Token: 0x0600557B RID: 21883 RVA: 0x0036A418 File Offset: 0x00369418
	private void ᜃ(XmlReader A_0, XlsChartAxis A_1, RelationsCollection A_2)
	{
		int num = 17;
		int num2 = 1;
		XlsChartCategoryAxis xlsChartCategoryAxis;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				string localName;
				int num3;
				if (spr\u22D2.ឩ.TryGetValue(localName, out num3))
				{
					num2 = 6;
					continue;
				}
				goto IL_0158;
			}
			case 2:
				if (spr\u22D2.ឩ == null)
				{
					num2 = 7;
					continue;
				}
				goto IL_0122;
			case 3:
			{
				int num3;
				switch (num3)
				{
				case 0:
					goto IL_014B;
				case 1:
					goto IL_009F;
				case 2:
					xlsChartCategoryAxis.TickMarkSpacing = spr\u1AA0.ᜂ(A_0);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num2 = 10;
						continue;
					}
					break;
				case 3:
					num2 = 13;
					continue;
				case 4:
					xlsChartCategoryAxis.MajorUnit = spr\u1AA0.ᜁ(A_0);
					num2 = 5;
					continue;
				case 5:
					goto IL_00E6;
				}
				num2 = 11;
				continue;
			}
			case 4:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 9;
					continue;
				}
				goto IL_0158;
			}
			case 5:
				return;
			case 6:
				num2 = 3;
				continue;
			case 7:
				spr\u22D2.ឩ = new Dictionary<string, int>(6)
				{
					{
						RecordTableEnumerator.b("⭆⭈❊Ɍ⥎㝐⁒ご⍖", num),
						0
					},
					{
						RecordTableEnumerator.b("㍆⁈⡊♌\u034e㍐㽒\u0654㱖じ⭚", num),
						1
					},
					{
						RecordTableEnumerator.b("㍆⁈⡊♌Ɏぐ⅒㹔і㉘㉚ⵜ", num),
						2
					},
					{
						RecordTableEnumerator.b("♆㱈㽊≌", num),
						3
					},
					{
						RecordTableEnumerator.b("⩆⡈⅊≌㵎ѐ㵒㱔⍖", num),
						4
					},
					{
						RecordTableEnumerator.b("⩆⁈╊≌㵎ѐ㵒㱔⍖", num),
						5
					}
				};
				num2 = 14;
				continue;
			case 8:
				xlsChartCategoryAxis = A_1 as XlsChartCategoryAxis;
				num2 = 4;
				continue;
			case 9:
				num2 = 2;
				continue;
			case 10:
				return;
			case 11:
				num2 = 12;
				continue;
			case 12:
				goto IL_0275;
			case 13:
				goto IL_0076;
			case 14:
				goto IL_0122;
			}
			if (A_0.NodeType == XmlNodeType.Element)
			{
				num2 = 8;
				continue;
			}
			goto IL_027A;
			IL_0122:
			num2 = 0;
		}
		IL_0076:
		xlsChartCategoryAxis.CategoryType = (spr\u1AA0.ᜃ(A_0) ? CategoryType.Automatic : CategoryType.Category);
		return;
		IL_009F:
		xlsChartCategoryAxis.TickLabelSpacing = spr\u1AA0.ᜂ(A_0);
		return;
		IL_00E6:
		xlsChartCategoryAxis.MinorUnit = spr\u1AA0.ᜁ(A_0);
		return;
		IL_014B:
		xlsChartCategoryAxis.Offset = spr\u1AA0.ᜂ(A_0);
		return;
		IL_0158:
		A_0.Skip();
		return;
		IL_0275:
		goto IL_0158;
		IL_027A:
		if (true)
		{
		}
		A_0.Skip();
	}

	// Token: 0x0600557C RID: 21884 RVA: 0x0036A6B0 File Offset: 0x003696B0
	private void ᜂ(XmlReader A_0, XlsChartAxis A_1, RelationsCollection A_2)
	{
		int num = 8;
		int num2 = 11;
		XlsChartCategoryAxis xlsChartCategoryAxis;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				xlsChartCategoryAxis = A_1 as XlsChartCategoryAxis;
				num2 = 13;
				continue;
			case 1:
				num2 = 7;
				continue;
			case 2:
				num2 = 6;
				continue;
			case 3:
				goto IL_0151;
			case 4:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("匽⤿ⱁ⭃㑅ᵇ⑉╋㩍", num)))
				{
					num2 = 2;
					continue;
				}
				goto IL_0076;
			}
			case 5:
				num2 = 12;
				continue;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0151;
				default:
				{
					if (false)
					{
					}
					string localName;
					if (!(localName == RecordTableEnumerator.b("匽⤿ⱁ⭃㑅᱇⍉⅋⭍Տ㱑㵓≕", num)))
					{
						num2 = 14;
						continue;
					}
					goto IL_0182;
				}
				}
				break;
			case 7:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("刽∿⹁\u0b43⁅⹇㥉⥋㩍", num)))
				{
					num2 = 5;
					continue;
				}
				goto IL_019C;
			}
			case 8:
				goto IL_008B;
			case 9:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("匽ℿ⡁⭃㑅᱇⍉⅋⭍Տ㱑㵓≕", num)))
				{
					num2 = 10;
					continue;
				}
				goto IL_00C1;
			}
			case 10:
				num2 = 8;
				continue;
			case 12:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("匽ℿ⡁⭃㑅ᵇ⑉╋㩍", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_010C;
			}
			case 13:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 1;
					continue;
				}
				goto IL_0119;
			}
			case 14:
				num2 = 9;
				continue;
			}
			if (A_0.NodeType == XmlNodeType.Element)
			{
				num2 = 0;
				continue;
			}
			goto IL_0232;
			IL_0151:
			num2 = 4;
		}
		IL_0076:
		xlsChartCategoryAxis.MinorUnit = spr\u1AA0.ᜁ(A_0);
		return;
		IL_008B:
		goto IL_0119;
		IL_00C1:
		string text = spr\u1AA0.ᜄ(A_0);
		((XlsChartCategoryAxis)A_1).MajorUnitScale = this.ᜂ(text);
		return;
		IL_010C:
		xlsChartCategoryAxis.MajorUnit = spr\u1AA0.ᜁ(A_0);
		return;
		IL_0119:
		A_0.Skip();
		return;
		IL_0182:
		text = spr\u1AA0.ᜄ(A_0);
		((XlsChartCategoryAxis)A_1).MinorUnitScale = this.ᜂ(text);
		return;
		IL_019C:
		xlsChartCategoryAxis.Offset = spr\u1AA0.ᜂ(A_0);
		return;
		IL_0232:
		A_0.Skip();
	}

	// Token: 0x0600557D RID: 21885 RVA: 0x0036A8F8 File Offset: 0x003698F8
	private void ᜁ(XmlReader A_0, XlsChartAxis A_1, RelationsCollection A_2)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			XlsChartValueAxis xlsChartValueAxis;
			string text;
			XlsChart xlsChart;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					num2 = 15;
					continue;
				case 2:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 9;
						continue;
					}
					goto IL_01AF;
				}
				case 3:
					goto IL_0133;
				case 4:
					num2 = 14;
					continue;
				case 5:
					xlsChartValueAxis = A_1 as XlsChartValueAxis;
					num2 = 2;
					continue;
				case 6:
					num2 = 3;
					continue;
				case 7:
					if (!xlsChartValueAxis.IsPrimary)
					{
						num2 = 4;
						continue;
					}
					num2 = 16;
					continue;
				case 8:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("尷匹伻丽ᔿⱁⵃ㉅㭇", num)))
					{
						num2 = 6;
						continue;
					}
					goto IL_0135;
				}
				case 9:
					num2 = 11;
					continue;
				case 10:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("唷匹刻儽㈿ᝁ⩃⽅㱇", num)))
					{
						num2 = 12;
						continue;
					}
					goto IL_011A;
				}
				case 11:
				{
					if (true)
					{
					}
					string localName;
					if (!(localName == RecordTableEnumerator.b("嬷䠹医䴽㌿A⅃㉅㽇⽉⥋⁍", num)))
					{
						num2 = 1;
						continue;
					}
					text = spr\u1AA0.ᜄ(A_0);
					xlsChart = xlsChartValueAxis.ParentXlsChart;
					num2 = 7;
					continue;
				}
				case 12:
					num2 = 8;
					continue;
				case 13:
					num2 = 10;
					continue;
				case 14:
					goto IL_01C2;
				case 15:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("唷嬹嘻儽㈿ᝁ⩃⽅㱇", num)))
					{
						num2 = 13;
						continue;
					}
					goto IL_0204;
				}
				case 16:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006D;
					}
					goto Block_8;
				}
				IL_006D:
				if (A_0.NodeType != XmlNodeType.Element)
				{
					goto IL_0267;
				}
				num2 = 5;
			}
			IL_011A:
			xlsChartValueAxis.ᜁ(spr\u1AA0.ᜁ(A_0));
			return;
			IL_0133:
			goto IL_01AF;
			IL_0135:
			this.ᜀ(A_0, xlsChartValueAxis, A_2);
			return;
			IL_01AF:
			A_0.Skip();
			return;
			IL_01C2:
			IChartCategoryAxis chartCategoryAxis = xlsChart.SecondaryCategoryAxis;
			goto IL_024B;
			IL_0204:
			xlsChartValueAxis.ᜀ(spr\u1AA0.ᜁ(A_0));
			return;
			Block_8:
			if (false)
			{
			}
			chartCategoryAxis = xlsChart.PrimaryCategoryAxis;
			IL_024B:
			IChartCategoryAxis chartCategoryAxis2 = chartCategoryAxis;
			chartCategoryAxis2.AxisBetweenCategories = text == RecordTableEnumerator.b("娷弹䠻䤽┿❁⩃", num);
			return;
			IL_0267:
			A_0.Skip();
			return;
		}
		}
	}

	// Token: 0x0600557E RID: 21886 RVA: 0x0036AB74 File Offset: 0x00369B74
	private void ᜀ(XmlReader A_0, XlsChartAxis A_1, RelationsCollection A_2)
	{
		int num = 10;
		int num2 = 2;
		XlsChartSeriesAxis xlsChartSeriesAxis;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 7;
					continue;
				}
				goto IL_0092;
			}
			case 1:
				goto IL_0092;
			case 3:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("㐿⭁❃ⵅՇ⭉㹋╍\u034f㥑㵓♕", num)))
				{
					num2 = 5;
					continue;
				}
				goto IL_00E8;
			}
			case 4:
				IL_0090:
				if (true)
				{
				}
				num2 = 3;
				continue;
			case 5:
				num2 = 1;
				continue;
			case 6:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("㐿⭁❃ⵅч⡉⁋ᵍ㭏㭑\u2453", num)))
				{
					num2 = 4;
					continue;
				}
				goto IL_0053;
			}
			case 7:
				num2 = 6;
				continue;
			case 8:
				xlsChartSeriesAxis = A_1 as XlsChartSeriesAxis;
				num2 = 0;
				continue;
			}
			if (A_0.NodeType == XmlNodeType.Element)
			{
				num2 = 8;
				continue;
			}
			goto IL_012E;
			IL_0092:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0090;
			default:
				goto IL_00A8;
			}
		}
		IL_0053:
		xlsChartSeriesAxis.TickLabelSpacing = spr\u1AA0.ᜂ(A_0);
		return;
		IL_00A8:
		if (false)
		{
		}
		A_0.Skip();
		return;
		IL_00E8:
		xlsChartSeriesAxis.TickMarkSpacing = spr\u1AA0.ᜂ(A_0);
		return;
		IL_012E:
		A_0.Skip();
	}

	// Token: 0x0600557F RID: 21887 RVA: 0x0036ACB8 File Offset: 0x00369CB8
	private ChartBaseUnitType ᜂ(string A_0)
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
		A_0 = this.ᜁ(A_0);
		return (ChartBaseUnitType)Enum.Parse(typeof(ChartBaseUnitType), A_0, false);
	}

	// Token: 0x06005580 RID: 21888 RVA: 0x0036AD14 File Offset: 0x00369D14
	private string ᜁ(string A_0)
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
		A_0 = this.ᜀ(A_0);
		char c = A_0[0];
		return char.ToUpper(c) + A_0.Substring(1);
	}

	// Token: 0x06005581 RID: 21889 RVA: 0x0036AD78 File Offset: 0x00369D78
	private string ᜀ(string A_0)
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
		return A_0.Substring(0, A_0.Length - 1);
	}

	// Token: 0x06005582 RID: 21890 RVA: 0x0036ADC4 File Offset: 0x00369DC4
	// Note: this type is marked as 'beforefieldinit'.
	static sprῐ()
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
		sprῐ.ᜂ = new Dictionary<string, TickLabelPositionType>(4);
		sprῐ.ᜃ = new Dictionary<string, TickMarkType>(4);
	}

	// Token: 0x04002909 RID: 10505
	public const string ᜀ = "Calibri";

	// Token: 0x0400290A RID: 10506
	public const float ᜁ = 10f;

	// Token: 0x0400290B RID: 10507
	private static Dictionary<string, TickLabelPositionType> ᜂ;

	// Token: 0x0400290C RID: 10508
	private static Dictionary<string, TickMarkType> ᜃ;

	// Token: 0x0400290D RID: 10509
	private XlsWorkbook ᜄ;

	// Token: 0x02000585 RID: 1413
	// (Invoke) Token: 0x06005584 RID: 21892
	private delegate void ᜀ(XmlReader A_0, XlsChartAxis A_1, RelationsCollection A_2);
}
