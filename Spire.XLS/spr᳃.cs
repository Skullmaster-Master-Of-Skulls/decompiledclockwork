using System;
using System.Collections.Generic;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x0200049C RID: 1180
internal class spr\u1CC3 : spr\u1B7A
{
	// Token: 0x060048FD RID: 18685 RVA: 0x002C5984 File Offset: 0x002C4984
	public override ExcelVersion ᜀ()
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
		return ExcelVersion.Version2010;
	}

	// Token: 0x060048FE RID: 18686 RVA: 0x002C59C0 File Offset: 0x002C49C0
	public spr\u1CC3(XlsWorkbook A_0)
		: base(A_0)
	{
	}

	// Token: 0x060048FF RID: 18687 RVA: 0x002C59D4 File Offset: 0x002C49D4
	protected override void ᜁ(XmlWriter A_0, XlsWorksheet A_1)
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
		this.ᜀ(A_0, A_1);
	}

	// Token: 0x06004900 RID: 18688 RVA: 0x002C5A18 File Offset: 0x002C4A18
	public void ᜀ(XmlWriter A_0, XlsWorksheet A_1)
	{
		int num = 17;
		int num2 = 4;
		for (;;)
		{
			List<ISparklineGroup>.Enumerator enumerator;
			switch (num2)
			{
			case 0:
				goto IL_0043;
			case 1:
				goto IL_0168;
			case 2:
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_0204;
			case 3:
				goto IL_020F;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_020F;
				default:
					goto IL_0240;
				}
				break;
			case 6:
				try
				{
					num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 1;
							continue;
						case 1:
							goto IL_01F4;
						case 2:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 0;
								continue;
							}
							SparklineGroup sparklineGroup = (SparklineGroup)enumerator.Current;
							this.ᜀ(A_0, A_1, sparklineGroup);
							num2 = 3;
							continue;
						}
						}
						IL_01D1:
						num2 = 2;
						continue;
						goto IL_01D1;
					}
					IL_01F4:
					goto IL_0267;
				}
				finally
				{
					((IDisposable)enumerator).Dispose();
				}
				goto IL_0204;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num2 = 2;
			continue;
			IL_020F:
			if (A_1.SparklineGroups.Count == 0)
			{
				num2 = 5;
				continue;
			}
			A_0.WriteStartElement(RecordTableEnumerator.b("≆ㅈ㽊Ō㱎═", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\uf88aﶌﶎ\uf490\uf292\uf194\ue496\uf198ﺚ\uf89c\ueb9e철쾢誤閦馨鮪鮬肮\udcb0튲\udcb4\ud9b6", num));
			A_0.WriteStartElement(RecordTableEnumerator.b("≆ㅈ㽊", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\uf88aﶌﶎ\uf490\uf292\uf194\ue496\uf198ﺚ\uf89c\ueb9e철쾢誤閦馨鮪鮬肮\udcb0튲\udcb4\ud9b6", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("㉆㭈≊", num), RecordTableEnumerator.b("㱆祈繊\u0e4c祎慐晒晔扖瑘橚᭜湞坠乢兤Ŧ൨奪䁬\u2d6e䝰䁲䙴婶㽸佺㭼䱾란얂떄얆뾈뾊좌뾎\uec90", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("㽆⑈❊⍌㱎", num), RecordTableEnumerator.b("㽆硈罊", num), null, RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢ࡤ\u0e66੨ᥪɬᱮṰᕲŴ奶\u1a78ᑺၼ偾\uee80\ue582\ue384\uee86\uea88\uee8aꊌﲎ\ue190\ue192\uf094\uf696ﶘ\ue89a\uf59c爵쒠힢좤쮦蚨馪鶬龮袰鲲貴颶풸\udaba풼톾", num));
			A_0.WriteStartElement(RecordTableEnumerator.b("㑆㥈⩊㽌\u244e㵐㩒㭔㉖Ṙ⥚㉜⩞ᅠ\u1062", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢ࡤ\u0e66੨ᥪɬᱮṰᕲŴ奶\u1a78ᑺၼ偾\uee80\ue582\ue384\uee86\uea88\uee8aꊌﲎ\ue190\ue192\uf094\uf696ﶘ\ue89a\uf59c爵쒠힢좤쮦蚨馪鶬龮袰鲲貴颶풸\udaba풼톾", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("㽆⑈❊⍌㱎", num), RecordTableEnumerator.b("㽆⑈", num), null, RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢ࡤ\u0e66੨ᥪɬᱮṰᕲŴ奶\u1a78ᑺၼ偾\uee80\ue582\ue384\uee86\uea88\uee8aꊌ\uea8e\ue990\uf092\uf094ﮖ뚘ꦚ궜꾞鞠貢좤욦삨얪", num));
			enumerator = A_1.SparklineGroups.GetEnumerator();
			num2 = 6;
			continue;
			IL_0204:
			num2 = 3;
		}
		IL_0043:
		throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
		IL_0168:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑆ⅈ⹊⡌㭎", num));
		IL_0240:
		if (true)
		{
		}
		if (false)
		{
		}
		return;
		IL_0267:
		A_0.WriteEndElement();
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x06004901 RID: 18689 RVA: 0x002C5CB0 File Offset: 0x002C4CB0
	private void ᜀ(XmlWriter A_0, XlsWorksheet A_1, SparklineGroup A_2)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 33;
			for (;;)
			{
				List<ISparklines>.Enumerator enumerator;
				OColor ocolor;
				SparklineType sparklineType;
				SparklineEmptyCells emptyCellsType;
				switch (num2)
				{
				case 0:
					goto IL_0472;
				case 1:
					num2 = 7;
					continue;
				case 2:
					goto IL_08F1;
				case 3:
					if (A_2.VerticalAxisMinimum != null)
					{
						num2 = 15;
						continue;
					}
					goto IL_0472;
				case 4:
					A_0.WriteAttributeString(RecordTableEnumerator.b("夼帾㕀♂ф㽆⁈㡊", num), RecordTableEnumerator.b("\u0c3c", num));
					num2 = 54;
					continue;
				case 5:
					goto IL_08F1;
				case 6:
					A_0.WriteStartElement(RecordTableEnumerator.b("嬼", num), RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㙚㑜㱞፠\u0c62ᙤࡦཨὪ䍬౮ṰṲ婴ᡶὸᵺᑼ᱾\ue480겂\ue084ﾆ\uea88\uee8a\ue18cꂎꎐꎒꖔꆖ뚘\uf69aﲜ\uf69e쾠", num));
					A_0.WriteString(A_2.HorizontalDateAxisRange.RangeAddress.Replace(RecordTableEnumerator.b("ᨼ", num), ""));
					A_0.WriteEndElement();
					num2 = 18;
					continue;
				case 7:
					if (A_2.SparklineType == SparklineType.Line)
					{
						num2 = 50;
						continue;
					}
					goto IL_0D84;
				case 8:
					num2 = 69;
					continue;
				case 9:
					if (A_2.ShowLowPoint)
					{
						num2 = 57;
						continue;
					}
					goto IL_0EED;
				case 10:
					if (A_2.VerticalAxisMaximum.ᜁ() == SpartlineVerticalAxisType.Custom)
					{
						num2 = 11;
						continue;
					}
					goto IL_0A01;
				case 11:
					A_0.WriteAttributeString(RecordTableEnumerator.b("值帾⽀㙂⑄⭆ш⩊㕌", num), A_2.VerticalAxisMaximum.ᜀ().ToString());
					num2 = 25;
					continue;
				case 12:
					if (A_2.VerticalAxisMaximum != null)
					{
						num2 = 84;
						continue;
					}
					goto IL_0A01;
				case 13:
					A_0.WriteAttributeString(RecordTableEnumerator.b("嬼嘾㍀あㅄ", num), RecordTableEnumerator.b("\u0c3c", num));
					num2 = 64;
					continue;
				case 14:
					if (A_2.ShowHorizontalAxis)
					{
						num2 = 17;
						continue;
					}
					goto IL_0F84;
				case 15:
					num2 = 76;
					continue;
				case 16:
					goto IL_0D84;
				case 17:
					A_0.WriteAttributeString(RecordTableEnumerator.b("夼嘾㉀㍂⥄♆えፊ\u0c4c㝎㡐⁒", num), RecordTableEnumerator.b("\u0c3c", num));
					num2 = 86;
					continue;
				case 18:
					goto IL_0F48;
				case 19:
					goto IL_0651;
				case 20:
					if (A_2.SparklineType == SparklineType.Line)
					{
						num2 = 63;
						continue;
					}
					goto IL_0B2B;
				case 21:
					goto IL_06DF;
				case 22:
					goto IL_0436;
				case 23:
					A_0.WriteAttributeString(RecordTableEnumerator.b("夼嘾㉀㍂⥄♆え\u034a\u244c⭎㕐㙒㭔", num), RecordTableEnumerator.b("\u0c3c", num));
					num2 = 27;
					continue;
				case 24:
					if (A_2.HorizontalDateAxisRange != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_0F48;
				case 25:
					goto IL_0A01;
				case 26:
					if (A_2.ShowNegativePoint)
					{
						num2 = 75;
						continue;
					}
					goto IL_06DF;
				case 27:
					goto IL_019F;
				case 28:
					if (A_2.HorizontalDateAxisRange != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_09CC;
				case 29:
					num2 = 68;
					continue;
				case 30:
				{
					SpartlineVerticalAxisType spartlineVerticalAxisType;
					switch (spartlineVerticalAxisType)
					{
					case SpartlineVerticalAxisType.Automatic:
						goto IL_0651;
					case SpartlineVerticalAxisType.Same:
						A_0.WriteAttributeString(RecordTableEnumerator.b("值帾㥀ɂ㵄⹆㩈Ὂ㑌㽎㑐", num), RecordTableEnumerator.b("娼䴾⹀㙂㕄", num));
						num2 = 46;
						continue;
					case SpartlineVerticalAxisType.Custom:
						A_0.WriteAttributeString(RecordTableEnumerator.b("值帾㥀ɂ㵄⹆㩈Ὂ㑌㽎㑐", num), RecordTableEnumerator.b("帼䨾㉀㝂⩄⩆", num));
						num2 = 19;
						continue;
					default:
						num2 = 37;
						continue;
					}
					break;
				}
				case 31:
					num2 = 28;
					continue;
				case 32:
					if (A_2 == null)
					{
						num2 = 85;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("丼伾\u2040ㅂ⹄⭆⁈╊⡌ࡎ⍐㱒\u2054❖", num), RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㙚㑜㱞፠\u0c62ᙤࡦཨὪ䍬౮ṰṲ婴ᡶὸᵺᑼ᱾\ue480겂\uf684\uf786ﮈ\uee8a\uec8c\ueb8e\ue290ﮒ\uf094\uf296\ued98\uf69a\uf19c낞鎠鎢閤麦蚨銪芬슮킰\udab2\udbb4", num));
					num2 = 12;
					continue;
				case 34:
					A_0.WriteAttributeString(RecordTableEnumerator.b("儼帾㉀㝂", num), RecordTableEnumerator.b("\u0c3c", num));
					num2 = 36;
					continue;
				case 35:
					A_0.WriteAttributeString(RecordTableEnumerator.b("儼嘾⽀♂ቄ≆⁈ⱊ╌㭎", num), XmlConvert.ToString(A_2.LineWeight));
					num2 = 81;
					continue;
				case 36:
					goto IL_0D5C;
				case 37:
					num2 = 67;
					continue;
				case 38:
					A_0.WriteAttributeString(RecordTableEnumerator.b("夼嘾㉀㍂⥄♆え\u0e4a⁌㽎═⩒ᙔ㉖㕘㝚⹜Ṟበ", num), RecordTableEnumerator.b("丼伾\u2040ⵂ", num));
					num2 = 59;
					continue;
				case 39:
					if (A_2.PlotRightToLeft)
					{
						num2 = 60;
						continue;
					}
					goto IL_04F9;
				case 40:
					if (A_2.IsDisplayHidden)
					{
						num2 = 23;
						continue;
					}
					goto IL_019F;
				case 41:
					if (A_2.VerticalAxisMinimum != null)
					{
						num2 = 53;
						continue;
					}
					goto IL_08F1;
				case 42:
					goto IL_0B2B;
				case 43:
					if (A_2.ShowLastPoint)
					{
						num2 = 34;
						continue;
					}
					goto IL_0D5C;
				case 44:
					A_0.WriteAttributeString(RecordTableEnumerator.b("唼嘾♀⭂", num), RecordTableEnumerator.b("\u0c3c", num));
					num2 = 73;
					continue;
				case 45:
					try
					{
						num2 = 3;
						for (;;)
						{
							switch (num2)
							{
							case 1:
								goto IL_0423;
							case 2:
								num2 = 1;
								continue;
							case 4:
							{
								if (!enumerator.MoveNext())
								{
									num2 = 2;
									continue;
								}
								SparklineCollection sparklineCollection = (SparklineCollection)enumerator.Current;
								this.ᜀ(A_0, A_1, sparklineCollection);
								num2 = 0;
								continue;
							}
							}
							IL_03DC:
							num2 = 4;
							continue;
							goto IL_03DC;
						}
						IL_0423:
						goto IL_0FAC;
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					goto IL_0436;
				case 46:
					goto IL_0651;
				case 47:
					goto IL_07CD;
				case 48:
					if (A_2.IsHorizontalDateAxis)
					{
						num2 = 31;
						continue;
					}
					goto IL_09CC;
				case 49:
					if (A_2.VerticalAxisMaximum != null)
					{
						num2 = 58;
						continue;
					}
					goto IL_0651;
				case 50:
					A_0.WriteAttributeString(RecordTableEnumerator.b("值帾㍀⡂⁄㕆㩈", num), RecordTableEnumerator.b("\u0c3c", num));
					num2 = 16;
					continue;
				case 51:
					goto IL_0965;
				case 52:
					goto IL_04F9;
				case 53:
				{
					SpartlineVerticalAxisType spartlineVerticalAxisType2 = A_2.VerticalAxisMinimum.ᜁ();
					num2 = 61;
					continue;
				}
				case 54:
					goto IL_09CC;
				case 55:
					goto IL_019A;
				case 56:
					if (A_1 == null)
					{
						num2 = 51;
						continue;
					}
					num2 = 32;
					continue;
				case 57:
					A_0.WriteAttributeString(RecordTableEnumerator.b("儼倾㙀", num), RecordTableEnumerator.b("\u0c3c", num));
					num2 = 79;
					continue;
				case 58:
				{
					SpartlineVerticalAxisType spartlineVerticalAxisType = A_2.VerticalAxisMaximum.ᜁ();
					num2 = 30;
					continue;
				}
				case 59:
					goto IL_0436;
				case 60:
					A_0.WriteAttributeString(RecordTableEnumerator.b("似嘾♀⭂ㅄፆ♈\u074a⡌⥎═", num), RecordTableEnumerator.b("\u0c3c", num));
					num2 = 52;
					continue;
				case 61:
				{
					SpartlineVerticalAxisType spartlineVerticalAxisType2;
					switch (spartlineVerticalAxisType2)
					{
					case SpartlineVerticalAxisType.Automatic:
						goto IL_08F1;
					case SpartlineVerticalAxisType.Same:
						A_0.WriteAttributeString(RecordTableEnumerator.b("值嘾⽀ɂ㵄⹆㩈Ὂ㑌㽎㑐", num), RecordTableEnumerator.b("娼䴾⹀㙂㕄", num));
						num2 = 2;
						continue;
					case SpartlineVerticalAxisType.Custom:
						A_0.WriteAttributeString(RecordTableEnumerator.b("值嘾⽀ɂ㵄⹆㩈Ὂ㑌㽎㑐", num), RecordTableEnumerator.b("帼䨾㉀㝂⩄⩆", num));
						num2 = 5;
						continue;
					default:
						num2 = 29;
						continue;
					}
					break;
				}
				case 62:
					goto IL_0436;
				case 63:
					A_0.WriteStartElement(RecordTableEnumerator.b("帼倾ⵀⱂ㝄\u0a46⡈㥊♌⩎⍐⁒", num), RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㙚㑜㱞፠\u0c62ᙤࡦཨὪ䍬౮ṰṲ婴ᡶὸᵺᑼ᱾\ue480겂\uf684\uf786ﮈ\uee8a\uec8c\ueb8e\ue290ﮒ\uf094\uf296\ued98\uf69a\uf19c낞鎠鎢閤麦蚨銪芬슮킰\udab2\udbb4", num));
					ocolor = new OColor(A_2.MarkersColor);
					A_0.WriteAttributeString(RecordTableEnumerator.b("似堾⍀", num), ocolor.Value.ToString(RecordTableEnumerator.b("攼\u093e", num)));
					A_0.WriteEndElement();
					num2 = 42;
					continue;
				case 64:
					goto IL_01C7;
				case 65:
					A_0.WriteAttributeString(RecordTableEnumerator.b("值帾⽀㙂⑄⭆ш≊⍌", num), A_2.VerticalAxisMinimum.ᜀ().ToString());
					num2 = 0;
					continue;
				case 66:
					goto IL_07CD;
				case 67:
					goto IL_0651;
				case 68:
					goto IL_08F1;
				case 69:
					goto IL_0436;
				case 70:
					if (A_2.ShowFirstPoint)
					{
						num2 = 13;
						continue;
					}
					goto IL_01C7;
				case 71:
					switch (sparklineType)
					{
					case SparklineType.Stacked:
						A_0.WriteAttributeString(RecordTableEnumerator.b("䤼䘾ㅀ♂", num), RecordTableEnumerator.b("丼䬾\u2040⁂⹄≆ⵈ", num));
						num2 = 47;
						continue;
					case SparklineType.Column:
						A_0.WriteAttributeString(RecordTableEnumerator.b("䤼䘾ㅀ♂", num), RecordTableEnumerator.b("帼倾ⵀ㙂⡄⥆", num));
						num2 = 66;
						continue;
					case SparklineType.Line:
						goto IL_07CD;
					default:
						num2 = 82;
						continue;
					}
					break;
				case 72:
					switch (emptyCellsType)
					{
					case SparklineEmptyCells.Gaps:
						A_0.WriteAttributeString(RecordTableEnumerator.b("夼嘾㉀㍂⥄♆え\u0e4a⁌㽎═⩒ᙔ㉖㕘㝚⹜Ṟበ", num), RecordTableEnumerator.b("娼帾ㅀ", num));
						num2 = 62;
						continue;
					case SparklineEmptyCells.Zero:
						goto IL_0436;
					case SparklineEmptyCells.Line:
						num2 = 83;
						continue;
					default:
						num2 = 8;
						continue;
					}
					break;
				case 73:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0742;
					default:
						if (false)
						{
						}
						goto IL_0847;
					}
					break;
				case 74:
					if (A_2.SparklineType == SparklineType.Line)
					{
						num2 = 35;
						continue;
					}
					goto IL_073A;
				case 75:
					A_0.WriteAttributeString(RecordTableEnumerator.b("匼娾♀≂ㅄ⹆㽈⹊", num), RecordTableEnumerator.b("\u0c3c", num));
					num2 = 21;
					continue;
				case 76:
					if (A_2.VerticalAxisMinimum.ᜁ() == SpartlineVerticalAxisType.Custom)
					{
						num2 = 65;
						continue;
					}
					goto IL_0472;
				case 77:
					goto IL_07CD;
				case 78:
					if (A_2.ShowMarkers)
					{
						num2 = 1;
						continue;
					}
					goto IL_0D84;
				case 79:
					goto IL_0EED;
				case 80:
					if (A_2.ShowHighPoint)
					{
						num2 = 44;
						continue;
					}
					goto IL_0847;
				case 81:
					goto IL_073A;
				case 82:
					num2 = 77;
					continue;
				case 83:
					if (A_2.SparklineType == SparklineType.Line)
					{
						num2 = 38;
						continue;
					}
					A_0.WriteAttributeString(RecordTableEnumerator.b("夼嘾㉀㍂⥄♆え\u0e4a⁌㽎═⩒ᙔ㉖㕘㝚⹜Ṟበ", num), RecordTableEnumerator.b("䜼娾㍀ⱂ", num));
					num2 = 22;
					continue;
				case 84:
					if (true)
					{
					}
					num2 = 10;
					continue;
				case 85:
					goto IL_0F7F;
				case 86:
					goto IL_0F84;
				}
				if (A_0 == null)
				{
					num2 = 55;
					continue;
				}
				num2 = 56;
				continue;
				IL_019F:
				num2 = 49;
				continue;
				IL_01C7:
				num2 = 43;
				continue;
				IL_0436:
				num2 = 78;
				continue;
				IL_0472:
				num2 = 74;
				continue;
				IL_04F9:
				A_0.WriteStartElement(RecordTableEnumerator.b("帼倾ⵀⱂ㝄ᑆⱈ㥊\u244c⩎≐", num), RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㙚㑜㱞፠\u0c62ᙤࡦཨὪ䍬౮ṰṲ婴ᡶὸᵺᑼ᱾\ue480겂\uf684\uf786ﮈ\uee8a\uec8c\ueb8e\ue290ﮒ\uf094\uf296\ued98\uf69a\uf19c낞鎠鎢閤麦蚨銪芬슮킰\udab2\udbb4", num));
				ocolor = new OColor(A_2.SparklineColor);
				A_0.WriteAttributeString(RecordTableEnumerator.b("似堾⍀", num), ocolor.Value.ToString(RecordTableEnumerator.b("攼\u093e", num)));
				A_0.WriteEndElement();
				A_0.WriteStartElement(RecordTableEnumerator.b("帼倾ⵀⱂ㝄\u0946ⱈⱊⱌ㭎㡐╒ご", num), RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㙚㑜㱞፠\u0c62ᙤࡦཨὪ䍬౮ṰṲ婴ᡶὸᵺᑼ᱾\ue480겂\uf684\uf786ﮈ\uee8a\uec8c\ueb8e\ue290ﮒ\uf094\uf296\ued98\uf69a\uf19c낞鎠鎢閤麦蚨銪芬슮킰\udab2\udbb4", num));
				ocolor = new OColor(A_2.NegativePointColor);
				A_0.WriteAttributeString(RecordTableEnumerator.b("似堾⍀", num), ocolor.Value.ToString(RecordTableEnumerator.b("攼\u093e", num)));
				A_0.WriteEndElement();
				A_0.WriteStartElement(RecordTableEnumerator.b("帼倾ⵀⱂ㝄نㅈ≊㹌", num), RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㙚㑜㱞፠\u0c62ᙤࡦཨὪ䍬౮ṰṲ婴ᡶὸᵺᑼ᱾\ue480겂\uf684\uf786ﮈ\uee8a\uec8c\ueb8e\ue290ﮒ\uf094\uf296\ued98\uf69a\uf19c낞鎠鎢閤麦蚨銪芬슮킰\udab2\udbb4", num));
				ocolor = new OColor(A_2.HorizontalAxisColor);
				A_0.WriteAttributeString(RecordTableEnumerator.b("似堾⍀", num), ocolor.Value.ToString(RecordTableEnumerator.b("攼\u093e", num)));
				A_0.WriteEndElement();
				num2 = 20;
				continue;
				IL_0651:
				num2 = 41;
				continue;
				IL_06DF:
				num2 = 14;
				continue;
				IL_0742:
				num2 = 71;
				continue;
				IL_073A:
				sparklineType = A_2.SparklineType;
				goto IL_0742;
				IL_07CD:
				num2 = 48;
				continue;
				IL_0847:
				num2 = 9;
				continue;
				IL_08F1:
				num2 = 39;
				continue;
				IL_09CC:
				emptyCellsType = A_2.EmptyCellsType;
				num2 = 72;
				continue;
				IL_0A01:
				num2 = 3;
				continue;
				IL_0B2B:
				A_0.WriteStartElement(RecordTableEnumerator.b("帼倾ⵀⱂ㝄ņ⁈㥊㹌㭎", num), RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㙚㑜㱞፠\u0c62ᙤࡦཨὪ䍬౮ṰṲ婴ᡶὸᵺᑼ᱾\ue480겂\uf684\uf786ﮈ\uee8a\uec8c\ueb8e\ue290ﮒ\uf094\uf296\ued98\uf69a\uf19c낞鎠鎢閤麦蚨銪芬슮킰\udab2\udbb4", num));
				ocolor = new OColor(A_2.FirstPointColor);
				A_0.WriteAttributeString(RecordTableEnumerator.b("似堾⍀", num), ocolor.Value.ToString(RecordTableEnumerator.b("攼\u093e", num)));
				A_0.WriteEndElement();
				A_0.WriteStartElement(RecordTableEnumerator.b("帼倾ⵀⱂ㝄\u0b46⡈㡊㥌", num), RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㙚㑜㱞፠\u0c62ᙤࡦཨὪ䍬౮ṰṲ婴ᡶὸᵺᑼ᱾\ue480겂\uf684\uf786ﮈ\uee8a\uec8c\ueb8e\ue290ﮒ\uf094\uf296\ued98\uf69a\uf19c낞鎠鎢閤麦蚨銪芬슮킰\udab2\udbb4", num));
				ocolor = new OColor(A_2.LastPointColor);
				A_0.WriteAttributeString(RecordTableEnumerator.b("似堾⍀", num), ocolor.Value.ToString(RecordTableEnumerator.b("攼\u093e", num)));
				A_0.WriteEndElement();
				A_0.WriteStartElement(RecordTableEnumerator.b("帼倾ⵀⱂ㝄ཆ⁈ⱊ╌", num), RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㙚㑜㱞፠\u0c62ᙤࡦཨὪ䍬౮ṰṲ婴ᡶὸᵺᑼ᱾\ue480겂\uf684\uf786ﮈ\uee8a\uec8c\ueb8e\ue290ﮒ\uf094\uf296\ued98\uf69a\uf19c낞鎠鎢閤麦蚨銪芬슮킰\udab2\udbb4", num));
				ocolor = new OColor(A_2.HighPointColor);
				A_0.WriteAttributeString(RecordTableEnumerator.b("似堾⍀", num), ocolor.Value.ToString(RecordTableEnumerator.b("攼\u093e", num)));
				A_0.WriteEndElement();
				A_0.WriteStartElement(RecordTableEnumerator.b("帼倾ⵀⱂ㝄\u0b46♈㱊", num), RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㙚㑜㱞፠\u0c62ᙤࡦཨὪ䍬౮ṰṲ婴ᡶὸᵺᑼ᱾\ue480겂\uf684\uf786ﮈ\uee8a\uec8c\ueb8e\ue290ﮒ\uf094\uf296\ued98\uf69a\uf19c낞鎠鎢閤麦蚨銪芬슮킰\udab2\udbb4", num));
				ocolor = new OColor(A_2.LastPointColor);
				A_0.WriteAttributeString(RecordTableEnumerator.b("似堾⍀", num), ocolor.Value.ToString(RecordTableEnumerator.b("攼\u093e", num)));
				A_0.WriteEndElement();
				num2 = 24;
				continue;
				IL_0D5C:
				num2 = 26;
				continue;
				IL_0D84:
				num2 = 80;
				continue;
				IL_0EED:
				num2 = 70;
				continue;
				IL_0F48:
				enumerator = A_2.GetEnumerator();
				num2 = 45;
				continue;
				IL_0F84:
				num2 = 40;
			}
			IL_019A:
			throw new ArgumentNullException(RecordTableEnumerator.b("䨼䴾⡀㝂⁄㕆", num));
			IL_0965:
			throw new ArgumentNullException(RecordTableEnumerator.b("丼圾⑀♂ㅄ", num));
			IL_0F7F:
			throw new ArgumentNullException(RecordTableEnumerator.b("渼伾\u2040ㅂ⹄⭆⁈╊⡌ࡎ⍐㱒\u2054❖", num));
			IL_0FAC:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06004902 RID: 18690 RVA: 0x002C6C80 File Offset: 0x002C5C80
	private void ᜀ(XmlWriter A_0, XlsWorksheet A_1, SparklineCollection A_2)
	{
		int num = 0;
		int num2 = 4;
		for (;;)
		{
			List<ISparkline>.Enumerator enumerator;
			switch (num2)
			{
			case 0:
				try
				{
					num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_012E;
						case 1:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 4;
								continue;
							}
							Sparkline sparkline = (Sparkline)enumerator.Current;
							this.ᜀ(A_0, A_1, sparkline);
							num2 = 2;
							continue;
						}
						case 4:
							num2 = 0;
							continue;
						}
						IL_010B:
						num2 = 1;
						continue;
						goto IL_010B;
					}
					IL_012E:
					goto IL_0197;
				}
				finally
				{
					((IDisposable)enumerator).Dispose();
				}
				goto IL_013E;
			case 1:
				goto IL_0040;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0151;
				default:
					goto IL_0178;
				}
				break;
			case 3:
				goto IL_00A2;
			case 5:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				goto IL_013E;
			case 6:
				goto IL_0151;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			num2 = 5;
			continue;
			IL_0151:
			if (A_2 == null)
			{
				num2 = 2;
				continue;
			}
			A_0.WriteStartElement(RecordTableEnumerator.b("䔵䠷嬹主唽ⰿ⭁⩃⍅㭇", num), RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㥓㽕㭗⡙㍛ⵝཟѡ\u1063䡥୧թū䅭Ὧᑱታή᭷ό卻ൽ\uf07f\uf081\ue183\ue785\uec87黎\ue48b\ueb8d\uf58f\ue691煉歹랗ꢙ겛꺝馟趡鶣覥얧쮩얫삭", num));
			enumerator = A_2.GetEnumerator();
			num2 = 0;
			continue;
			IL_013E:
			if (true)
			{
			}
			num2 = 6;
		}
		IL_0040:
		throw new ArgumentNullException(RecordTableEnumerator.b("䄵䨷匹䠻嬽㈿", num));
		IL_00A2:
		throw new ArgumentNullException(RecordTableEnumerator.b("䔵倷弹夻䨽", num));
		IL_0178:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("攵䠷嬹主刽⤿ⱁ⅃㕅", num));
		IL_0197:
		A_0.WriteEndElement();
	}

	// Token: 0x06004903 RID: 18691 RVA: 0x002C6E3C File Offset: 0x002C5E3C
	private void ᜀ(XmlWriter A_0, XlsWorksheet A_1, Sparkline A_2)
	{
		int num = 11;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00D6;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00D6;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 2:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 3;
				continue;
			case 3:
				if (A_2 == null)
				{
					num2 = 4;
					continue;
				}
				goto IL_00D8;
			case 4:
				goto IL_0075;
			case 5:
				goto IL_0060;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 5;
			}
			else
			{
				num2 = 2;
			}
		}
		IL_0060:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙀ㅂⱄ㍆ⱈ㥊", num));
		IL_0075:
		throw new ArgumentNullException(RecordTableEnumerator.b("㉀㍂⑄㕆≈❊\u244cⅎ㑐", num));
		IL_00D6:
		throw new ArgumentNullException(RecordTableEnumerator.b("㉀⭂⁄≆㵈", num));
		IL_00D8:
		A_0.WriteStartElement(RecordTableEnumerator.b("㉀㍂⑄㕆≈❊\u244cⅎ㑐", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜㉞ࡠbᝤࡦ\u1a68Ѫ୬\u1b6e彰\u1072\u1a74\u1a76噸ᑺ᭼\u197e\ue880\ue082\ue084ꢆ愈ﮊﾌ\uea8e\uf090\uf792\ue694ﾖﲘﺚ\ue99c\uf29e춠貢鞤鞦馨銪芬隮麰\udeb2풴\udeb6ힸ", num));
		A_0.WriteStartElement(RecordTableEnumerator.b("❀", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜㉞ࡠbᝤࡦ\u1a68Ѫ୬\u1b6e彰\u1072\u1a74\u1a76噸ᑺ᭼\u197e\ue880\ue082\ue084ꢆ\uec88\uf38a\uee8c\uea8e\ufd90벒ꞔꞖꦘ궚늜\uf29e삠쪢쮤", num));
		A_0.WriteString(A_2.DataRange.RangeGlobalAddress);
		A_0.WriteEndElement();
		A_0.WriteStartElement(RecordTableEnumerator.b("㉀㉂㝄≆⽈", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜㉞ࡠbᝤࡦ\u1a68Ѫ୬\u1b6e彰\u1072\u1a74\u1a76噸ᑺ᭼\u197e\ue880\ue082\ue084ꢆ\uec88\uf38a\uee8c\uea8e\ufd90벒ꞔꞖꦘ궚늜\uf29e삠쪢쮤", num));
		A_0.WriteString(A_2.RefRange.RangeAddressLocal);
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x06004904 RID: 18692 RVA: 0x002C6FBC File Offset: 0x002C5FBC
	protected override void ᜀ(XmlWriter A_0)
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
		spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("瘶䤸䬺欼娾㍀あⱄ⡆❈", num), RecordTableEnumerator.b("ضസᔺ\u0d3c\u0c3e煀獂", num), null);
	}

	// Token: 0x04002124 RID: 8484
	private new const string ᜀ = "14.0300";
}
