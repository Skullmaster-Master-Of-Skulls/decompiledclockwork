using System;
using System.Collections.Generic;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Charts;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x0200041B RID: 1051
internal class spr\u2433
{
	// Token: 0x06003EAD RID: 16045 RVA: 0x0022BA94 File Offset: 0x0022AA94
	static spr\u2433()
	{
		int num = 12;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u2433.ᜁ = new Dictionary<TickLabelPositionType, string>(4);
		spr\u2433.ᜂ = new Dictionary<TickMarkType, string>(4);
		spr\u2433.ᜁ.Add(TickLabelPositionType.TickLabelPositionHigh, RecordTableEnumerator.b("⩁ⵃⅅ⁇", num));
		spr\u2433.ᜁ.Add(TickLabelPositionType.TickLabelPositionLow, RecordTableEnumerator.b("⹁⭃ㅅ", num));
		spr\u2433.ᜁ.Add(TickLabelPositionType.TickLabelPositionNextToAxis, RecordTableEnumerator.b("ⱁ⅃㹅㱇ṉ⍋", num));
		spr\u2433.ᜁ.Add(TickLabelPositionType.TickLabelPositionNone, RecordTableEnumerator.b("ⱁ⭃⡅ⵇ", num));
		spr\u2433.ᜂ.Add(TickMarkType.TickMarkNone, RecordTableEnumerator.b("ⱁ⭃⡅ⵇ", num));
		spr\u2433.ᜂ.Add(TickMarkType.TickMarkInside, RecordTableEnumerator.b("⭁⩃", num));
		spr\u2433.ᜂ.Add(TickMarkType.TickMarkOutside, RecordTableEnumerator.b("ⵁㅃ㉅", num));
		spr\u2433.ᜂ.Add(TickMarkType.TickMarkCross, RecordTableEnumerator.b("⅁㙃⥅㭇㥉", num));
	}

	// Token: 0x06003EAE RID: 16046 RVA: 0x0022BBB8 File Offset: 0x0022ABB8
	public void ᜀ(XmlWriter A_0, IChartAxis A_1, RelationsCollection A_2)
	{
		int num = 3;
		int num2 = 8;
		XlsChartCategoryAxis xlsChartCategoryAxis;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0144;
				default:
					goto IL_00E7;
				}
				break;
			case 1:
				num2 = 0;
				continue;
			case 2:
			{
				if (A_1 == null)
				{
					num2 = 6;
					continue;
				}
				AxisType axisType = A_1.AxisType;
				num2 = 9;
				continue;
			}
			case 3:
				goto IL_0077;
			case 4:
				if (!xlsChartCategoryAxis.IsChartBubbleOrScatter)
				{
					num2 = 10;
					continue;
				}
				goto IL_0110;
			case 5:
				if (xlsChartCategoryAxis.CategoryType == CategoryType.Time)
				{
					num2 = 3;
					continue;
				}
				goto IL_0055;
			case 6:
				goto IL_00AD;
			case 7:
				goto IL_0050;
			case 9:
			{
				AxisType axisType;
				switch (axisType)
				{
				case AxisType.Category:
					xlsChartCategoryAxis = (XlsChartCategoryAxis)A_1;
					num2 = 4;
					continue;
				case AxisType.Value:
					goto IL_0082;
				case AxisType.Serie:
					goto IL_00B8;
				default:
					num2 = 1;
					continue;
				}
				break;
			}
			case 10:
				goto IL_0144;
			}
			if (A_0 == null)
			{
				num2 = 7;
				continue;
			}
			num2 = 2;
			continue;
			IL_0144:
			num2 = 5;
		}
		IL_0050:
		throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
		IL_0055:
		this.ᜀ(A_0, xlsChartCategoryAxis);
		return;
		IL_0077:
		this.ᜁ(A_0, xlsChartCategoryAxis);
		return;
		IL_0082:
		this.ᜁ(A_0, (XlsChartValueAxis)A_1, A_2);
		return;
		IL_00AD:
		if (true)
		{
		}
		return;
		IL_00B8:
		this.ᜀ(A_0, (XlsChartSeriesAxis)A_1);
		return;
		IL_00E7:
		if (false)
		{
		}
		throw new NotSupportedException();
		IL_0110:
		this.ᜁ(A_0, (XlsChartValueAxis)A_1, A_2);
	}

	// Token: 0x06003EAF RID: 16047 RVA: 0x0022BD48 File Offset: 0x0022AD48
	private void ᜁ(XmlWriter A_0, XlsChartCategoryAxis A_1)
	{
		int num = 4;
		for (;;)
		{
			IL_0009:
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!A_1.BaseUnitIsAuto)
					{
						num2 = 1;
						continue;
					}
					goto IL_010D;
				case 1:
				{
					string text = this.ᜀ(A_1.BaseUnit);
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("堹崻䴽┿ᙁⵃ⭅ⵇὉ≋❍\u244f", num), text);
					num2 = 9;
					continue;
				}
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						if (!A_1.IsAutoMajor)
						{
							num2 = 3;
							continue;
						}
						goto IL_00D6;
					}
					break;
				case 3:
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("圹崻吽⼿ぁᅃ⡅ⅇ㹉", num), XmlConvert.ToString(A_1.MajorUnit));
					num2 = 11;
					continue;
				case 4:
					if (!A_1.IsAutoMinor)
					{
						num2 = 12;
						continue;
					}
					goto IL_0213;
				case 5:
					if (A_1 == null)
					{
						num2 = 7;
						continue;
					}
					if (true)
					{
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("帹崻䨽┿\u0341㱃", num), RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻\u1a7d\uf27f\ue381\uf383\uef85\ue687\ued89\ue18b\ue28d뾏ꂑ꒓ꚕ꺗떙ﾛ\uf69d솟킡킣", num));
					this.ᜇ(A_0, A_1);
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("嘹帻刽\u0f3f⑁≃㕅ⵇ㹉", num), A_1.Offset.ToString());
					num2 = 0;
					continue;
				case 6:
					goto IL_0180;
				case 7:
					goto IL_00D1;
				case 9:
					goto IL_010D;
				case 10:
					goto IL_0058;
				case 11:
					goto IL_00D6;
				case 12:
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("圹唻倽⼿ぁᅃ⡅ⅇ㹉", num), XmlConvert.ToString(A_1.MinorUnit));
					num2 = 6;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 10;
					continue;
				}
				num2 = 5;
				continue;
				IL_00D6:
				num2 = 4;
				continue;
				IL_010D:
				num2 = 2;
			}
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴹主圽㐿❁㙃", num));
		IL_00D1:
		throw new ArgumentNullException(RecordTableEnumerator.b("嬹䐻圽㌿", num));
		IL_0180:
		IL_0213:
		string text2 = this.ᜀ(A_1.MajorUnitScale);
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("圹崻吽⼿ぁ၃⽅╇⽉᥋⁍㥏♑", num), text2);
		text2 = this.ᜀ(A_1.MinorUnitScale);
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("圹唻倽⼿ぁ၃⽅╇⽉᥋⁍㥏♑", num), text2);
		A_0.WriteEndElement();
	}

	// Token: 0x06003EB0 RID: 16048 RVA: 0x0022BFB4 File Offset: 0x0022AFB4
	private string ᜀ(ChartBaseUnitType A_0)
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
		return A_0.ToString().ToLower() + 's';
	}

	// Token: 0x06003EB1 RID: 16049 RVA: 0x0022C00C File Offset: 0x0022B00C
	private void ᜀ(XmlWriter A_0, XlsChartCategoryAxis A_1)
	{
		int num = 1;
		int num2 = 14;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 11;
				continue;
			case 1:
				goto IL_0092;
			case 2:
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䌶倸堺嘼猾⍀⽂ᙄⱆ⁈㭊", num), A_1.TickLabelSpacing.ToString());
				num2 = 12;
				continue;
			case 3:
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("嘶䰸伺刼", num), true);
				num2 = 1;
				continue;
			case 4:
				if (!A_1.IsAutoMajor)
				{
					num2 = 2;
					continue;
				}
				goto IL_0072;
			case 5:
				goto IL_0182;
			case 6:
				if (A_1 == null)
				{
					num2 = 10;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("吶堸伺簼䜾", num), RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㩔❖㱘㕚╜㉞ൠբ\u0a64ᕦѨ੪ᥬᱮ彰ᱲݴၶ噸ὺ\u0f7cṾ\uf680\uea82\ueb84\ue086\ue488\ue78aꊌ붎ꆐꎒꎔ뢖滛\uf39aﲜ\ued9e햠", num));
				this.ᜇ(A_0, A_1);
				num2 = 8;
				continue;
			case 7:
				goto IL_01AF;
			case 8:
				if (A_1.CategoryType == CategoryType.Automatic)
				{
					num2 = 3;
					continue;
				}
				goto IL_0092;
			case 9:
				if (A_1.IsAutoMinor)
				{
					num2 = 0;
					continue;
				}
				goto IL_0182;
			case 10:
				goto IL_010C;
			case 11:
				if (!A_1.AutoTickMarkSpacing)
				{
					num2 = 5;
					continue;
				}
				goto IL_023B;
			case 12:
				if (true)
				{
				}
				goto IL_0072;
			case 13:
				goto IL_006D;
			}
			if (A_0 == null)
			{
				num2 = 13;
				continue;
			}
			num2 = 6;
			continue;
			IL_0072:
			num2 = 9;
			continue;
			IL_0092:
			spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("嬶嬸场爼夾❀あ⁄㍆", num), A_1.Offset.ToString());
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0182:
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䌶倸堺嘼爾\u2040ㅂ⹄ᑆ≈≊㵌", num), A_1.TickMarkSpacing.ToString());
				num2 = 7;
				break;
			default:
				if (false)
				{
				}
				num2 = 4;
				break;
			}
		}
		IL_006D:
		throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
		IL_010C:
		throw new ArgumentNullException(RecordTableEnumerator.b("嘶䄸刺丼", num));
		IL_01AF:
		IL_023B:
		A_0.WriteEndElement();
	}

	// Token: 0x06003EB2 RID: 16050 RVA: 0x0022C25C File Offset: 0x0022B25C
	private void ᜁ(XmlWriter A_0, XlsChartValueAxis A_1, RelationsCollection A_2)
	{
		int num = 5;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0263:
			num2 = 6;
			break;
		default:
			if (false)
			{
			}
			num2 = 13;
			break;
		}
		for (;;)
		{
			IChartCategoryAxis chartCategoryAxis;
			string text;
			IChartCategoryAxis chartCategoryAxis2;
			switch (num2)
			{
			case 0:
				goto IL_00C4;
			case 1:
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("嘺吼儾⹀ㅂ၄⥆⁈㽊", num), XmlConvert.ToString(A_1.MinorUnit));
				num2 = 5;
				continue;
			case 2:
				num2 = 8;
				continue;
			case 3:
				goto IL_0092;
			case 4:
				if (!A_1.IsPrimary)
				{
					num2 = 2;
					continue;
				}
				num2 = 7;
				continue;
			case 5:
				goto IL_021A;
			case 6:
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("嘺尼唾⹀ㅂ၄⥆⁈㽊", num), XmlConvert.ToString(A_1.MajorUnit));
				num2 = 14;
				continue;
			case 7:
			{
				XlsChart xlsChart;
				chartCategoryAxis = xlsChart.PrimaryCategoryAxis;
				goto IL_0133;
			}
			case 8:
			{
				if (true)
				{
				}
				XlsChart xlsChart;
				chartCategoryAxis = xlsChart.SecondaryCategoryAxis;
				goto IL_0133;
			}
			case 9:
				if (!A_1.IsAutoMinor)
				{
					num2 = 1;
					continue;
				}
				goto IL_0273;
			case 10:
				num2 = 11;
				continue;
			case 11:
				text = RecordTableEnumerator.b("嘺吼嬾ɀ≂ㅄ", num);
				goto IL_0237;
			case 12:
			{
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("䴺尼匾@㭂", num), RecordTableEnumerator.b("区䤼䬾ㅀ祂橄框㩈⡊╌⩎㱐㉒♔祖㙘⭚㡜ㅞᥠ\u0e62।Ŧ٨ᥪl\u0e6eհr孴ᡶ\u0b78ᱺ剼᭾\uf380\ue282\uf284\uee86\ue788\uec8a\ue08c\ue38e뺐ꆒꖔꞖ꾘뒚ﺜ\uf79e삠톢톤", num));
				this.ᜇ(A_0, A_1);
				XlsChart xlsChart = A_1.ParentXlsChart;
				num2 = 4;
				continue;
			}
			case 14:
				goto IL_00E1;
			case 15:
				if (!chartCategoryAxis2.AxisBetweenCategories)
				{
					num2 = 10;
					continue;
				}
				num2 = 17;
				continue;
			case 16:
				if (!A_1.IsAutoMajor)
				{
					goto IL_0263;
				}
				goto IL_00E1;
			case 17:
				text = RecordTableEnumerator.b("夺堼䬾㙀♂⁄⥆", num);
				goto IL_0237;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num2 = 12;
			continue;
			IL_00E1:
			num2 = 9;
			continue;
			IL_0133:
			chartCategoryAxis2 = chartCategoryAxis;
			num2 = 15;
			continue;
			IL_0237:
			string text2 = text;
			spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("堺似倾㉀あ\u0744≆㵈㱊⡌⩎㽐", num), text2);
			num2 = 16;
		}
		IL_0092:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰺似嘾㕀♂㝄", num));
		IL_00C4:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴺尼匾㑀♂ф㽆⁈㡊", num));
		IL_021A:
		IL_0273:
		this.ᜀ(A_0, A_1, A_2);
		A_0.WriteEndElement();
	}

	// Token: 0x06003EB3 RID: 16051 RVA: 0x0022C4EC File Offset: 0x0022B4EC
	private void ᜀ(XmlWriter A_0, XlsChartSeriesAxis A_1)
	{
		int num = 17;
		int num2 = 8;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!A_1.AutoTickMarkSpacing)
				{
					num2 = 4;
					continue;
				}
				goto IL_0190;
			case 1:
				if (!A_1.AutoTickLabelSpacing)
				{
					num2 = 9;
					continue;
				}
				goto IL_015C;
			case 2:
				goto IL_0146;
			case 3:
				goto IL_015C;
			case 4:
				goto IL_0119;
			case 5:
				if (A_1 == null)
				{
					num2 = 7;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("㑆ⱈ㥊\u0c4c㝎", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\uef8aﾌ\uee8e\ue690朗ﮔ\uf096\uf498\uf79a늜궞醠鎢鎤袦쪨쎪첬\uddae얰", num));
				this.ᜇ(A_0, A_1);
				num2 = 1;
				continue;
			case 6:
				goto IL_0075;
			case 7:
				goto IL_0117;
			case 9:
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("㍆⁈⡊♌\u034e㍐㽒\u0654㱖じ⭚", num), A_1.TickLabelSpacing.ToString());
				num2 = 3;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0119:
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("㍆⁈⡊♌Ɏぐ⅒㹔і㉘㉚ⵜ", num), A_1.TickMarkSpacing.ToString());
				num2 = 2;
				continue;
			default:
				if (false)
				{
				}
				if (A_0 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 5;
				continue;
			}
			IL_015C:
			num2 = 0;
		}
		IL_0075:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
		IL_0117:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑆ⱈ㥊\u244c⩎≐ቒⵔ㹖⩘", num));
		IL_0146:
		IL_0190:
		A_0.WriteEndElement();
	}

	// Token: 0x06003EB4 RID: 16052 RVA: 0x0022C690 File Offset: 0x0022B690
	private void ᜇ(XmlWriter A_0, XlsChartAxis A_1)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			for (;;)
			{
				XlsChartValueAxis xlsChartValueAxis;
				string text;
				string text2;
				switch (num2)
				{
				case 0:
					if (xlsChartValueAxis.IsMaxCross)
					{
						num2 = 8;
						continue;
					}
					num2 = 12;
					continue;
				case 1:
					goto IL_00E7;
				case 2:
					goto IL_00B9;
				case 3:
					goto IL_00E7;
				case 5:
					if (A_1.ParagraphType == ChartParagraphType.Default)
					{
						num2 = 16;
						continue;
					}
					goto IL_01E3;
				case 6:
					if (true)
					{
					}
					num2 = 15;
					continue;
				case 7:
					spr\u1CFF.ᜀ(A_0, A_1.FrameFormat, A_1.ParentXlsChart, false);
					num2 = 3;
					continue;
				case 8:
					text = RecordTableEnumerator.b("⩆⡈㍊", num);
					num2 = 28;
					continue;
				case 9:
					if (A_1.\u1714 != null)
					{
						num2 = 21;
						continue;
					}
					return;
				case 10:
				{
					XlsChart xlsChart;
					RelationsCollection relationsCollection;
					spr\u1CFF.ᜀ(A_0, A_1.TitleArea, xlsChart.ParentWorkbook, relationsCollection, 10.0);
					num2 = 23;
					continue;
				}
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BE;
					default:
						if (false)
						{
						}
						if (A_1.FrameFormat.HasInterior)
						{
							num2 = 6;
							continue;
						}
						goto IL_049B;
					}
					break;
				case 12:
					if (!xlsChartValueAxis.IsAutoCross)
					{
						num2 = 19;
						continue;
					}
					goto IL_0239;
				case 13:
					goto IL_0338;
				case 14:
					goto IL_01E3;
				case 15:
					if (A_1.FrameFormat.Interior.Pattern != ExcelPatternType.None)
					{
						num2 = 7;
						continue;
					}
					goto IL_049B;
				case 16:
					this.ᜀ(A_0, A_1);
					num2 = 14;
					continue;
				case 17:
				{
					if (A_1 == null)
					{
						num2 = 20;
						continue;
					}
					XlsChart xlsChart = A_1.ParentXlsChart;
					sprᡟ sprᡟ = xlsChart.DataHolder;
					sprវ sprវ = sprᡟ.ᜋ();
					RelationsCollection relationsCollection = xlsChart.Relations;
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("♆ㅈɊ⥌", num), A_1.AxisId.ToString());
					this.ᜁ(A_0, A_1);
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("⍆ⱈ❊⡌㭎㑐", num), A_1.Deleted);
					this.ᜂ(A_0, A_1);
					this.ᜃ(A_0, A_1);
					num2 = 26;
					continue;
				}
				case 18:
					goto IL_0239;
				case 19:
					text = XmlConvert.ToString(xlsChartValueAxis.CrossesAt);
					text2 = RecordTableEnumerator.b("⑆㭈⑊㹌㱎㑐⁒ᑔ⍖", num);
					num2 = 18;
					continue;
				case 20:
					goto IL_0438;
				case 21:
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("⭆⭈❊\u0c4c⍎㙐㵒", num), A_1.\u1714);
					num2 = 13;
					continue;
				case 22:
					if (xlsChartValueAxis != null)
					{
						num2 = 25;
						continue;
					}
					goto IL_0239;
				case 23:
					goto IL_038B;
				case 24:
				{
					A_0.WriteStartElement(RecordTableEnumerator.b("㑆㥈ᭊ㽌", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\uef8aﾌ\uee8e\ue690朗ﮔ\uf096\uf498\uf79a늜궞醠鎢鎤袦쪨쎪첬\uddae얰", num));
					sprវ sprវ;
					spr\u1CFF.ᜀ(A_0, A_1.Border, sprវ.\u171C());
					A_0.WriteEndElement();
					num2 = 1;
					continue;
				}
				case 25:
					goto IL_00BE;
				case 26:
					if (A_1.HasAxisTitle)
					{
						num2 = 10;
						continue;
					}
					goto IL_038B;
				case 27:
					if (A_1.FrameFormat.HasLineProperties)
					{
						num2 = 24;
						continue;
					}
					goto IL_00E7;
				case 28:
					goto IL_0239;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 17;
				continue;
				IL_00BE:
				num2 = 0;
				continue;
				IL_00E7:
				num2 = 5;
				continue;
				IL_01E3:
				this.ᜆ(A_0, A_1);
				text = RecordTableEnumerator.b("♆㱈㽊≌ᕎ㑐⅒㩔", num);
				text2 = RecordTableEnumerator.b("⑆㭈⑊㹌㱎㑐⁒", num);
				xlsChartValueAxis = spr\u2433.ᜀ(A_1) as XlsChartValueAxis;
				num2 = 22;
				continue;
				IL_0239:
				spr\u1CFF.ᜀ(A_0, text2, text);
				num2 = 9;
				continue;
				IL_038B:
				this.ᜄ(A_0, A_1);
				this.ᜀ(A_0, RecordTableEnumerator.b("⩆⡈⅊≌㵎Ր㩒㙔㱖ᑘ㩚⽜㑞", num), A_1.MajorTickMark);
				this.ᜀ(A_0, RecordTableEnumerator.b("⩆⁈╊≌㵎Ր㩒㙔㱖ᑘ㩚⽜㑞", num), A_1.MinorTickMark);
				this.ᜅ(A_0, A_1);
				num2 = 11;
				continue;
				IL_049B:
				num2 = 27;
			}
			IL_00B9:
			throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
			IL_0338:
			return;
			IL_0438:
			throw new ArgumentNullException(RecordTableEnumerator.b("♆ㅈ≊㹌", num));
		}
		}
	}

	// Token: 0x06003EB5 RID: 16053 RVA: 0x0022CB68 File Offset: 0x0022BB68
	public static IChartAxis ᜀ(XlsChartAxis A_0)
	{
		IChartAxis chartAxis;
		for (;;)
		{
			for (;;)
			{
				chartAxis = null;
				int num = 11;
				for (;;)
				{
					IChartAxis chartAxis2;
					IChartAxis chartAxis3;
					switch (num)
					{
					case 0:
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
							XlsChart xlsChart;
							chartAxis2 = xlsChart.PrimaryValueAxis;
							goto IL_0165;
						}
						}
						break;
					case 1:
						num = 6;
						continue;
					case 2:
						num = 9;
						continue;
					case 3:
						if (!A_0.IsPrimary)
						{
							num = 5;
							continue;
						}
						num = 0;
						continue;
					case 4:
						if (!A_0.IsPrimary)
						{
							if (true)
							{
							}
							num = 2;
							continue;
						}
						num = 14;
						continue;
					case 5:
						num = 8;
						continue;
					case 6:
						return chartAxis;
					case 7:
						return chartAxis;
					case 8:
					{
						XlsChart xlsChart;
						chartAxis2 = xlsChart.SecondaryValueAxis;
						goto IL_0165;
					}
					case 9:
					{
						XlsChart xlsChart;
						chartAxis3 = xlsChart.SecondaryCategoryAxis;
						goto IL_0173;
					}
					case 10:
					{
						XlsChart xlsChart = A_0.ParentXlsChart;
						AxisType axisType = A_0.AxisType;
						num = 13;
						continue;
					}
					case 11:
						if (A_0 != null)
						{
							num = 10;
							continue;
						}
						return chartAxis;
					case 12:
						return chartAxis;
					case 13:
					{
						AxisType axisType;
						switch (axisType)
						{
						case AxisType.Category:
							num = 3;
							continue;
						case AxisType.Value:
							num = 4;
							continue;
						default:
							num = 1;
							continue;
						}
						break;
					}
					case 14:
					{
						XlsChart xlsChart;
						chartAxis3 = xlsChart.PrimaryCategoryAxis;
						goto IL_0173;
					}
					}
					break;
					IL_0165:
					chartAxis = chartAxis2;
					num = 7;
					continue;
					IL_0173:
					chartAxis = chartAxis3;
					num = 12;
				}
			}
		}
		return chartAxis;
	}

	// Token: 0x06003EB6 RID: 16054 RVA: 0x0022CCF8 File Offset: 0x0022BCF8
	private void ᜆ(XmlWriter A_0, XlsChartAxis A_1)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			int num2 = 6;
			XlsChartAxis xlsChartAxis;
			for (;;)
			{
				IChartCategoryAxis chartCategoryAxis;
				IChartValueAxis chartValueAxis;
				switch (num2)
				{
				case 0:
				{
					XlsChart xlsChart;
					chartCategoryAxis = xlsChart.PrimaryCategoryAxis;
					goto IL_00F3;
				}
				case 1:
				{
					XlsChart xlsChart;
					chartCategoryAxis = xlsChart.SecondaryCategoryAxis;
					goto IL_00F3;
				}
				case 2:
				{
					AxisType axisType;
					switch (axisType)
					{
					case AxisType.Category:
						num2 = 4;
						continue;
					case AxisType.Value:
						num2 = 11;
						continue;
					case AxisType.Serie:
					{
						XlsChart xlsChart;
						xlsChartAxis = (XlsChartAxis)xlsChart.PrimaryValueAxis;
						num2 = 9;
						continue;
					}
					default:
						num2 = 12;
						continue;
					}
					break;
				}
				case 3:
					goto IL_0105;
				case 4:
				{
					bool isPrimary;
					if (!isPrimary)
					{
						num2 = 8;
						continue;
					}
					num2 = 7;
					continue;
				}
				case 5:
					goto IL_0080;
				case 7:
				{
					if (true)
					{
					}
					XlsChart xlsChart;
					chartValueAxis = xlsChart.PrimaryValueAxis;
					goto IL_0206;
				}
				case 8:
					num2 = 13;
					continue;
				case 9:
					goto IL_0204;
				case 10:
					num2 = 1;
					continue;
				case 11:
				{
					bool isPrimary;
					if (!isPrimary)
					{
						num2 = 10;
						continue;
					}
					num2 = 0;
					continue;
				}
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0071;
					}
					if (false)
					{
					}
					num2 = 15;
					continue;
				case 13:
				{
					XlsChart xlsChart;
					chartValueAxis = xlsChart.SecondaryValueAxis;
					goto IL_0206;
				}
				case 14:
				{
					if (A_1 == null)
					{
						num2 = 17;
						continue;
					}
					XlsChart xlsChart = A_1.ParentXlsChart;
					bool isPrimary = A_1.IsPrimary;
					AxisType axisType = A_1.AxisType;
					num2 = 2;
					continue;
				}
				case 15:
					goto IL_00B7;
				case 16:
					goto IL_0218;
				case 17:
					goto IL_0125;
				}
				IL_0071:
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				num2 = 14;
				continue;
				IL_00F3:
				xlsChartAxis = (XlsChartAxis)chartCategoryAxis;
				num2 = 3;
				continue;
				IL_0206:
				xlsChartAxis = (XlsChartAxis)chartValueAxis;
				num2 = 16;
			}
			IL_0080:
			throw new ArgumentNullException(RecordTableEnumerator.b("伷䠹唻䨽┿ぁ", num));
			IL_00B7:
			throw new InvalidOperationException();
			IL_0105:
			goto IL_0231;
			IL_0125:
			throw new ArgumentNullException(RecordTableEnumerator.b("夷䈹唻䴽", num));
			IL_0204:
			IL_0218:
			IL_0231:
			spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("嬷䠹医䴽㌿\u0341㱃", num), xlsChartAxis.AxisId.ToString());
			return;
		}
		}
	}

	// Token: 0x06003EB7 RID: 16055 RVA: 0x0022CF5C File Offset: 0x0022BF5C
	private void ᜀ(XmlWriter A_0, string A_1, TickMarkType A_2)
	{
		int num = 19;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0089;
			case 1:
				if (A_1.Length == 0)
				{
					num2 = 0;
					continue;
				}
				goto IL_00C3;
			case 2:
				if (A_1 != null)
				{
					num2 = 3;
					continue;
				}
				goto IL_0089;
			case 3:
				num2 = 1;
				continue;
			case 4:
				if (true)
				{
				}
				break;
			case 5:
				goto IL_0044;
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			num2 = 2;
			continue;
			IL_0089:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_009F;
			}
		}
		IL_0044:
		throw new ArgumentNullException(RecordTableEnumerator.b("㹈㥊\u244c㭎㑐⅒", num));
		IL_009F:
		if (false)
		{
		}
		throw new ArgumentException(RecordTableEnumerator.b("㵈⩊⩌Ŏぐ㹒ご", num));
		IL_00C3:
		string text = spr\u2433.ᜂ[A_2];
		spr\u1CFF.ᜀ(A_0, A_1, text);
	}

	// Token: 0x06003EB8 RID: 16056 RVA: 0x0022D040 File Offset: 0x0022C040
	private void ᜅ(XmlWriter A_0, XlsChartAxis A_1)
	{
		int num = 7;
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
					break;
				default:
					goto IL_0054;
				}
				break;
			case 1:
				goto IL_003C;
			case 3:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				goto IL_00A1;
			}
			IL_0029:
			if (A_0 == null)
			{
				if (true)
				{
				}
				num2 = 1;
				continue;
			}
			num2 = 3;
			continue;
			goto IL_0029;
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨼䴾⡀㝂⁄㕆", num));
		IL_0054:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("尼䜾⡀あ", num));
		IL_00A1:
		string text = spr\u2433.ᜁ[A_1.TickLabelPosition];
		spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("䤼嘾≀⡂\u0944╆╈ᭊ≌㱎", num), text);
	}

	// Token: 0x06003EB9 RID: 16057 RVA: 0x0022D114 File Offset: 0x0022C114
	private void ᜄ(XmlWriter A_0, XlsChartAxis A_1)
	{
		int num = 4;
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
					break;
				default:
					goto IL_0054;
				}
				break;
			case 2:
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_00A1;
			case 3:
				goto IL_003C;
			}
			IL_0029:
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num2 = 2;
			continue;
			goto IL_0029;
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴹主圽㐿❁㙃", num));
		IL_0054:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("嬹䐻圽㌿", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("吹䤻匽ؿ⽁ぃ", num), RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻\u1a7d\uf27f\ue381\uf383\uef85\ue687\ued89\ue18b\ue28d뾏ꂑ꒓ꚕ꺗떙ﾛ\uf69d솟킡킣", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("尹医䰽ⴿ⍁ぃՅ❇⹉⥋", num), A_1.NumberFormat);
		bool flag = A_1.IsSourceLinked;
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("䤹医䬽㈿⅁⅃\u0a45ⅇ⑉❋⭍㑏", num), flag, false);
		A_0.WriteEndElement();
	}

	// Token: 0x06003EBA RID: 16058 RVA: 0x0022D224 File Offset: 0x0022C224
	private void ᜃ(XmlWriter A_0, XlsChartAxis A_1)
	{
		int num = 17;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1.HasMinorGridLines)
				{
					num2 = 6;
					continue;
				}
				return;
			case 1:
			{
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				XlsWorkbook parentWorkbook = A_1.ParentXlsChart.ParentWorkbook;
				num2 = 8;
				continue;
			}
			case 2:
				goto IL_00F3;
			case 4:
				return;
			case 5:
				goto IL_0059;
			case 6:
			{
				XlsWorkbook parentWorkbook;
				this.ᜀ(A_0, A_1.MinorGridLines, RecordTableEnumerator.b("⩆⁈╊≌㵎ᙐ⅒㱔㍖㕘㉚㍜㩞በ", num), parentWorkbook);
				num2 = 4;
				continue;
			}
			case 7:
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
					if (true)
					{
					}
					XlsWorkbook parentWorkbook;
					this.ᜀ(A_0, A_1.MajorGridLines, RecordTableEnumerator.b("⩆⡈⅊≌㵎ᙐ⅒㱔㍖㕘㉚㍜㩞በ", num), parentWorkbook);
					num2 = 9;
					continue;
				}
				}
				break;
			case 8:
				if (A_1.HasMajorGridLines)
				{
					num2 = 7;
					continue;
				}
				goto IL_0132;
			case 9:
				goto IL_0132;
			}
			IL_004B:
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			num2 = 1;
			continue;
			goto IL_004B;
			IL_0132:
			num2 = 0;
		}
		IL_0059:
		throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
		IL_00F3:
		throw new ArgumentNullException(RecordTableEnumerator.b("♆ㅈ≊㹌", num));
	}

	// Token: 0x06003EBB RID: 16059 RVA: 0x0022D398 File Offset: 0x0022C398
	private void ᜀ(XmlWriter A_0, IChartGridLine A_1, string A_2, IWorkbook A_3)
	{
		int num = 17;
		int num2 = 9;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 12;
				continue;
			case 1:
			{
				A_0.WriteStartElement(RecordTableEnumerator.b("㑆㥈ᭊ㽌", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\uef8aﾌ\uee8e\ue690朗ﮔ\uf096\uf498\uf79a늜궞醠鎢鎤袦쪨쎪첬\uddae얰", num));
				IChartBorder border;
				spr\u1CFF.ᜀ(A_0, border, A_3);
				A_0.WriteEndElement();
				num2 = 3;
				continue;
			}
			case 2:
				num2 = 8;
				continue;
			case 3:
				goto IL_018A;
			case 4:
				if (A_1 == null)
				{
					num2 = 10;
					continue;
				}
				num2 = 11;
				continue;
			case 5:
			{
				IChartBorder border;
				if (border != null)
				{
					num2 = 0;
					continue;
				}
				goto IL_01BE;
			}
			case 6:
				goto IL_00D6;
			case 7:
				goto IL_005B;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00FE;
				default:
				{
					if (false)
					{
					}
					if (A_2.Length == 0)
					{
						if (true)
						{
						}
						num2 = 6;
						continue;
					}
					A_0.WriteStartElement(A_2, RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\uef8aﾌ\uee8e\ue690朗ﮔ\uf096\uf498\uf79a늜궞醠鎢鎤袦쪨쎪첬\uddae얰", num));
					IChartBorder border = A_1.Border;
					num2 = 5;
					continue;
				}
				}
				break;
			case 10:
				goto IL_00FE;
			case 11:
				if (A_2 != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_013A;
			case 12:
			{
				IChartBorder border;
				if (!border.UseDefaultFormat)
				{
					num2 = 1;
					continue;
				}
				goto IL_01BE;
			}
			}
			if (A_0 == null)
			{
				num2 = 7;
			}
			else
			{
				num2 = 4;
			}
		}
		IL_005B:
		throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
		IL_00D6:
		goto IL_013A;
		IL_00FE:
		throw new ArgumentNullException(RecordTableEnumerator.b("⁆㭈≊⥌\u034e㡐㵒ご\u2456", num));
		IL_013A:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㍆⡈ⱊ\u034c⹎㱐㙒", num));
		IL_018A:
		IL_01BE:
		A_0.WriteEndElement();
	}

	// Token: 0x06003EBC RID: 16060 RVA: 0x0022D56C File Offset: 0x0022C56C
	private void ᜂ(XmlWriter A_0, XlsChartAxis A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 11;
			for (;;)
			{
				string text;
				string text2;
				string text3;
				string text4;
				string text5;
				switch (num2)
				{
				case 0:
				{
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					ChartAxisPos? chartAxisPos = A_1.AxisPosition;
					num2 = 13;
					continue;
				}
				case 1:
					text = RecordTableEnumerator.b("㉅", num);
					goto IL_0183;
				case 2:
					goto IL_00E2;
				case 3:
					num2 = 7;
					continue;
				case 4:
				{
					AxisType axisType = A_1.AxisType;
					num2 = 18;
					continue;
				}
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_030B;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 6:
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("❅ぇᩉ⍋㵍", num), text2);
					num2 = 15;
					continue;
				case 7:
					goto IL_027F;
				case 8:
					if (!A_1.IsPrimary)
					{
						num2 = 25;
						continue;
					}
					num2 = 19;
					continue;
				case 9:
					goto IL_027F;
				case 10:
					if (!A_1.IsPrimary)
					{
						num2 = 5;
						continue;
					}
					num2 = 27;
					continue;
				case 12:
					goto IL_027F;
				case 13:
				{
					ChartAxisPos? chartAxisPos;
					if (chartAxisPos == null)
					{
						num2 = 22;
						continue;
					}
					ChartAxisPos? chartAxisPos2 = A_1.AxisPosition;
					num2 = 14;
					continue;
				}
				case 14:
				{
					ChartAxisPos? chartAxisPos2;
					text3 = chartAxisPos2.ToString();
					goto IL_019F;
				}
				case 15:
					return;
				case 16:
					goto IL_027F;
				case 17:
					if (text2 != null)
					{
						num2 = 6;
						continue;
					}
					return;
				case 18:
				{
					AxisType axisType;
					switch (axisType)
					{
					case AxisType.Category:
						num2 = 28;
						continue;
					case AxisType.Value:
						num2 = 8;
						continue;
					case AxisType.Serie:
						num2 = 10;
						continue;
					}
					goto IL_030B;
				}
				case 19:
					text4 = RecordTableEnumerator.b("⩅", num);
					goto IL_0344;
				case 20:
					text4 = RecordTableEnumerator.b("㑅", num);
					goto IL_0344;
				case 21:
					text5 = RecordTableEnumerator.b("⑅", num);
					goto IL_0356;
				case 22:
					num2 = 30;
					continue;
				case 23:
					text5 = RecordTableEnumerator.b("㉅", num);
					goto IL_0356;
				case 24:
					num2 = 23;
					continue;
				case 25:
					num2 = 20;
					continue;
				case 26:
					if (text2 == null)
					{
						num2 = 4;
						continue;
					}
					goto IL_027F;
				case 27:
					text = RecordTableEnumerator.b("⑅", num);
					goto IL_0183;
				case 28:
					if (!A_1.IsPrimary)
					{
						num2 = 24;
						continue;
					}
					num2 = 21;
					continue;
				case 29:
					goto IL_00BF;
				case 30:
					text3 = null;
					goto IL_019F;
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 29;
					continue;
				}
				num2 = 0;
				continue;
				IL_0183:
				text2 = text;
				num2 = 9;
				continue;
				IL_019F:
				text2 = text3;
				num2 = 26;
				continue;
				IL_027F:
				num2 = 17;
				continue;
				IL_030B:
				num2 = 3;
				continue;
				IL_0344:
				text2 = text4;
				num2 = 12;
				continue;
				IL_0356:
				text2 = text5;
				num2 = 16;
			}
			IL_00BF:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
			IL_00E2:
			throw new ArgumentNullException(RecordTableEnumerator.b("ぅ⥇♉㥋⭍ᅏ⩑㵓╕", num));
		}
		}
	}

	// Token: 0x06003EBD RID: 16061 RVA: 0x0022D928 File Offset: 0x0022C928
	private void ᜁ(XmlWriter A_0, XlsChartAxis A_1)
	{
		int num = 1;
		int num2 = 19;
		for (;;)
		{
			string text;
			switch (num2)
			{
			case 0:
			{
				if (true)
				{
				}
				XlsChartValueAxis xlsChartValueAxis;
				if (!xlsChartValueAxis.IsAutoMax)
				{
					num2 = 1;
					continue;
				}
				goto IL_012E;
			}
			case 1:
			{
				XlsChartValueAxis xlsChartValueAxis;
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("娶堸䌺", num), XmlConvert.ToString(xlsChartValueAxis.MaxValue));
				num2 = 8;
				continue;
			}
			case 2:
				goto IL_0091;
			case 3:
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("嬶嘸尺缼帾㉀♂", num), XmlConvert.ToString(10));
				num2 = 2;
				continue;
			case 4:
				goto IL_007B;
			case 5:
				text = RecordTableEnumerator.b("娶堸䌺瀼嘾⽀", num);
				goto IL_0286;
			case 6:
				goto IL_01AA;
			case 7:
			{
				XlsChartValueAxis xlsChartValueAxis;
				spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("娶倸唺", num), XmlConvert.ToString(xlsChartValueAxis.MinValue));
				num2 = 6;
				continue;
			}
			case 8:
				goto IL_012E;
			case 9:
				num2 = 11;
				continue;
			case 10:
			{
				XlsChartValueAxis xlsChartValueAxis;
				if (xlsChartValueAxis != null)
				{
					num2 = 16;
					continue;
				}
				goto IL_0091;
			}
			case 11:
				text = RecordTableEnumerator.b("娶倸唺瀼帾㥀", num);
				goto IL_0286;
			case 12:
				if (!A_1.IsReversed)
				{
					num2 = 9;
					continue;
				}
				num2 = 5;
				continue;
			case 13:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_02AA;
				default:
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			case 14:
			{
				XlsChartValueAxis xlsChartValueAxis;
				if (xlsChartValueAxis != null)
				{
					goto IL_02AA;
				}
				goto IL_02BA;
			}
			case 15:
				goto IL_017E;
			case 16:
				num2 = 17;
				continue;
			case 17:
			{
				XlsChartValueAxis xlsChartValueAxis;
				if (xlsChartValueAxis.IsLogScale)
				{
					num2 = 3;
					continue;
				}
				goto IL_0091;
			}
			case 18:
			{
				if (A_1 == null)
				{
					num2 = 15;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("䐶娸娺儼嘾⽀⑂", num), RecordTableEnumerator.b("弶䴸伺䴼Ծ湀求㙄⑆ⅈ⹊⁌⹎≐絒㩔❖㱘㕚╜㉞ൠբ\u0a64ᕦѨ੪ᥬᱮ彰ᱲݴၶ噸ὺ\u0f7cṾ\uf680\uea82\ueb84\ue086\ue488\ue78aꊌ붎ꆐꎒꎔ뢖滛\uf39aﲜ\ued9e햠", num));
				XlsChartValueAxis xlsChartValueAxis = A_1 as XlsChartValueAxis;
				num2 = 10;
				continue;
			}
			case 20:
			{
				XlsChartValueAxis xlsChartValueAxis;
				if (!xlsChartValueAxis.IsAutoMin)
				{
					num2 = 7;
					continue;
				}
				goto IL_02BA;
			}
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 18;
			continue;
			IL_0091:
			num2 = 12;
			continue;
			IL_012E:
			num2 = 20;
			continue;
			IL_0286:
			string text2 = text;
			spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("堶䬸刺堼儾㕀≂ㅄ⹆♈╊", num), text2);
			num2 = 14;
			continue;
			IL_02AA:
			num2 = 13;
		}
		IL_007B:
		throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
		IL_017E:
		throw new ArgumentNullException(RecordTableEnumerator.b("嘶䄸刺丼", num));
		IL_01AA:
		IL_02BA:
		A_0.WriteEndElement();
	}

	// Token: 0x06003EBE RID: 16062 RVA: 0x0022DBF8 File Offset: 0x0022CBF8
	private void ᜀ(XmlWriter A_0, XlsChartValueAxis A_1, RelationsCollection A_2)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				ChartDisplayUnitType displayUnit;
				bool hasDisplayUnitLabel;
				switch (num2)
				{
				case 0:
				{
					string text = ((XLSXChartDisplayUnit)displayUnit).ToString();
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("⍀㙂ⱄ⭆㵈Ɋ⍌ᩎ㽐㩒⅔", num), text);
					num2 = 11;
					continue;
				}
				case 1:
					goto IL_0189;
				case 3:
					goto IL_0070;
				case 4:
					goto IL_0195;
				case 5:
					goto IL_01BE;
				case 6:
				{
					XlsChart xlsChart = A_1.ParentXlsChart;
					XlsWorkbook parentWorkbook = xlsChart.ParentWorkbook;
					XlsChartTextArea xlsChartTextArea = A_1.DisplayUnitLabel as XlsChartTextArea;
					XlsChartTextArea xlsChartTextArea2 = xlsChartTextArea;
					A_0.WriteStartElement(RecordTableEnumerator.b("╀⩂㙄㝆᱈╊\u244c㭎≐ὒ㝔㭖", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠삢춤욦\udba8\udfaa", num));
					spr\u1CFF.ᜀ(A_0, xlsChartTextArea.FrameFormat, xlsChart, false);
					num2 = 8;
					continue;
				}
				case 7:
				{
					XlsWorkbook parentWorkbook;
					XlsChartTextArea xlsChartTextArea;
					this.ᜀ(A_0, parentWorkbook, xlsChartTextArea, false, 0);
					num2 = 9;
					continue;
				}
				case 8:
				{
					XlsChartTextArea xlsChartTextArea2;
					if (xlsChartTextArea2.ParagraphType == ChartParagraphType.Default)
					{
						num2 = 7;
						continue;
					}
					goto IL_01AC;
				}
				case 9:
					goto IL_01AC;
				case 10:
					if (displayUnit == ChartDisplayUnitType.None)
					{
						num2 = 12;
						continue;
					}
					hasDisplayUnitLabel = A_1.HasDisplayUnitLabel;
					A_0.WriteStartElement(RecordTableEnumerator.b("╀⩂㙄㝆᱈╊\u244c㭎≐", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠삢춤욦\udba8\udfaa", num));
					num2 = 13;
					continue;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0195;
					default:
						if (false)
						{
						}
						goto IL_0189;
					}
					break;
				case 12:
					return;
				case 13:
				{
					if (displayUnit != ChartDisplayUnitType.Custom)
					{
						num2 = 0;
						continue;
					}
					double displayUnitCustom = A_1.DisplayUnitCustom;
					string text = XmlConvert.ToString(displayUnitCustom);
					spr\u1CFF.ᜀ(A_0, RecordTableEnumerator.b("≀㙂㙄㍆᱈╊\u244c㭎", num), text);
					num2 = 1;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				if (true)
				{
				}
				displayUnit = A_1.DisplayUnit;
				num2 = 10;
				continue;
				IL_0189:
				num2 = 4;
				continue;
				IL_0195:
				if (hasDisplayUnitLabel)
				{
					num2 = 6;
					continue;
				}
				goto IL_0260;
				IL_01AC:
				A_0.WriteEndElement();
				num2 = 5;
			}
			IL_0070:
			throw new ArgumentNullException(RecordTableEnumerator.b("㙀ㅂⱄ㍆ⱈ㥊", num));
			IL_01BE:
			IL_0260:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06003EBF RID: 16063 RVA: 0x0022DE6C File Offset: 0x0022CE6C
	private void ᜀ(XmlWriter A_0, XlsChartAxis A_1)
	{
		int num = 10;
		if (A_1 == null)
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
			throw new ArgumentNullException(RecordTableEnumerator.b("ℿ㩁ⵃ㕅", num));
		}
		if (true)
		{
		}
		this.ᜀ(A_0, A_1.ParentXlsChart.ParentWorkbook, A_1.Font, A_1.IsAutoTextRotation, A_1.TextRotationAngle);
	}

	// Token: 0x06003EC0 RID: 16064 RVA: 0x0022DEF0 File Offset: 0x0022CEF0
	private void ᜀ(XmlWriter A_0, IWorkbook A_1, IFont A_2, bool A_3, int A_4)
	{
		int num = 10;
		int num2 = 2;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				goto IL_0066;
			case 1:
				if (!A_3)
				{
					num2 = 3;
					continue;
				}
				goto IL_0113;
			case 3:
			{
				int num3 = A_4 * 60000;
				A_0.WriteAttributeString(RecordTableEnumerator.b("㈿ⵁぃ", num), num3.ToString());
				goto IL_008F;
			}
			case 4:
				goto IL_009A;
			}
			if (A_0 != null)
			{
				A_0.WriteStartElement(RecordTableEnumerator.b("㐿㩁ᑃ㑅", num), RecordTableEnumerator.b("⠿㙁ぃ㙅片敉捋㵍㍏㩑ㅓ㭕㥗⥙牛ㅝ\u105fݡ\u0a63ṥէ٩੫ŭɯάᕳɵ୷呹፻౽\ue77f궁\ue083\uf485\ue987ﶉ\ue58b\ue08d\uf78fﾑ\uf893릕ꪗꪙ겛ꢝ辟송첣장\udaa7\udea9", num));
				A_0.WriteStartElement(RecordTableEnumerator.b("∿ⵁ⁃㽅ᡇ㡉", num), RecordTableEnumerator.b("⠿㙁ぃ㙅片敉捋㵍㍏㩑ㅓ㭕㥗⥙牛ㅝ\u105fݡ\u0a63ṥէ٩੫ŭɯάᕳɵ୷呹፻౽\ue77f궁\ue083\uf485\ue987ﶉ\ue58b\ue08d\uf78fﾑ\uf893릕ꪗꪙ겛ꢝ辟쾡얣쾥욧", num));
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
				num2 = 0;
				continue;
			}
			IL_008F:
			num2 = 4;
		}
		IL_0066:
		throw new ArgumentNullException(RecordTableEnumerator.b("㜿ぁⵃ㉅ⵇ㡉", num));
		IL_009A:
		IL_0113:
		A_0.WriteEndElement();
		A_0.WriteStartElement(RecordTableEnumerator.b("〿", num), RecordTableEnumerator.b("⠿㙁ぃ㙅片敉捋㵍㍏㩑ㅓ㭕㥗⥙牛ㅝ\u105fݡ\u0a63ṥէ٩੫ŭɯάᕳɵ୷呹፻౽\ue77f궁\ue083\uf485\ue987ﶉ\ue58b\ue08d\uf78fﾑ\uf893릕ꪗꪙ겛ꢝ辟쾡얣쾥욧", num));
		A_0.WriteStartElement(RecordTableEnumerator.b("〿ቁ㙃", num), RecordTableEnumerator.b("⠿㙁ぃ㙅片敉捋㵍㍏㩑ㅓ㭕㥗⥙牛ㅝ\u105fݡ\u0a63ṥէ٩੫ŭɯάᕳɵ୷呹፻౽\ue77f궁\ue083\uf485\ue987ﶉ\ue58b\ue08d\uf78fﾑ\uf893릕ꪗꪙ겛ꢝ辟쾡얣쾥욧", num));
		spr\u1CFF.ᜀ(A_0, A_2, RecordTableEnumerator.b("\u243f❁≃ᑅᡇ㡉", num), A_1, 10.0);
		A_0.WriteEndElement();
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x04001C85 RID: 7301
	internal const int ᜀ = 60000;

	// Token: 0x04001C86 RID: 7302
	private static Dictionary<TickLabelPositionType, string> ᜁ;

	// Token: 0x04001C87 RID: 7303
	private static Dictionary<TickMarkType, string> ᜂ;
}
