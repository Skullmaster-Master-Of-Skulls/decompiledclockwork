using System;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x020004BA RID: 1210
internal class spr\u1979 : spr\u1A65
{
	// Token: 0x06004AB3 RID: 19123 RVA: 0x002D4AD4 File Offset: 0x002D3AD4
	protected override int ᜀ()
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
		return 201;
	}

	// Token: 0x06004AB4 RID: 19124 RVA: 0x002D4B14 File Offset: 0x002D3B14
	protected override string ᜁ()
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
		return RecordTableEnumerator.b("Łⱃ⍅⭇ⅉ⹋⅍⡏", num);
	}

	// Token: 0x06004AB5 RID: 19125 RVA: 0x002D4B68 File Offset: 0x002D3B68
	public override void ᜀ(XmlWriter A_0, XlsShape A_1, sprᡟ A_2, RelationsCollection A_3)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			for (;;)
			{
				string text3;
				switch (num2)
				{
				case 0:
				{
					sprថ sprថ;
					A_0.WriteAttributeString(RecordTableEnumerator.b("ⅇ⹉", num), sprថ.Name);
					string text;
					A_0.WriteAttributeString(RecordTableEnumerator.b("㭇㩉╋⩍", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹፻\u187d\ue67f\ueb81\ue783\ue385늇\ue589\uea8b\ue88d憐\uf191\uf193", num), text);
					num2 = 22;
					continue;
				}
				case 1:
				{
					sprថ sprថ;
					if (sprថ.Line.BackColor != spr\u1D39.ᜂ)
					{
						num2 = 14;
						continue;
					}
					goto IL_00CF;
				}
				case 2:
					goto IL_0295;
				case 4:
					goto IL_00CF;
				case 5:
				{
					sprថ sprថ;
					if (sprថ.Fill.FillType == ShapeFillType.SolidColor)
					{
						num2 = 25;
						continue;
					}
					goto IL_0295;
				}
				case 6:
					goto IL_00CA;
				case 7:
				{
					sprថ sprថ;
					this.ᜂ(A_0, sprថ, A_2.ᜋ(), A_3);
					num2 = 32;
					continue;
				}
				case 8:
					goto IL_0295;
				case 9:
					goto IL_0270;
				case 10:
					goto IL_0190;
				case 11:
					goto IL_0581;
				case 12:
				{
					sprថ sprថ;
					if (!string.IsNullOrEmpty(sprថ.Name))
					{
						goto IL_0437;
					}
					string text;
					A_0.WriteAttributeString(RecordTableEnumerator.b("ⅇ⹉", num), text);
					num2 = 34;
					continue;
				}
				case 13:
					A_0.WriteAttributeString(RecordTableEnumerator.b("⹇⍉⁋≍㕏㙑", num), RecordTableEnumerator.b("⹇", num));
					num2 = 28;
					continue;
				case 14:
				{
					sprថ sprថ;
					string text2 = base.ᜁ(sprថ.Line.BackColor);
					A_0.WriteAttributeString(RecordTableEnumerator.b("㭇㹉㹋⅍㭏㝑㝓㥕㑗㕙⹛", num), text2);
					num2 = 4;
					continue;
				}
				case 15:
					A_0.WriteAttributeString(RecordTableEnumerator.b("㭇㹉㹋⅍㭏㝑こ", num), RecordTableEnumerator.b("⹇", num));
					num2 = 26;
					continue;
				case 16:
					goto IL_05BE;
				case 17:
				{
					sprថ sprថ;
					if (!sprថ.HasLineFormat)
					{
						num2 = 15;
						continue;
					}
					num2 = 1;
					continue;
				}
				case 18:
				{
					sprថ sprថ;
					A_0.WriteAttributeString(RecordTableEnumerator.b("⥇♉㡋", num), sprថ.AlternativeText);
					num2 = 10;
					continue;
				}
				case 19:
				{
					sprថ sprថ;
					if (!sprថ.HasFill)
					{
						num2 = 13;
						continue;
					}
					num2 = 5;
					continue;
				}
				case 20:
				{
					sprថ sprថ;
					if (sprថ.AlternativeText != null)
					{
						num2 = 18;
						continue;
					}
					goto IL_0190;
				}
				case 21:
				{
					sprថ sprថ;
					if (sprថ.HasFill)
					{
						num2 = 30;
						continue;
					}
					goto IL_0270;
				}
				case 22:
					goto IL_0361;
				case 23:
				{
					if (A_1 == null)
					{
						num2 = 11;
						continue;
					}
					sprថ sprថ = A_1 as sprថ;
					A_0.WriteStartElement(RecordTableEnumerator.b("㭇≉ⵋ㹍㕏", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹\u0a7b\u137d\uec7f", num));
					text3 = '#' + string.Format(RecordTableEnumerator.b("ᝇ㉉籋繍恏扑\u0b53≕⍗橙⅛", num), A_1.InnerSpRecord.\u1714());
					string text = string.Format(RecordTableEnumerator.b("ᝇ㉉籋繍恏扑\u0b53╕⍗橙⅛", num), A_1.ShapeId);
					num2 = 12;
					continue;
				}
				case 24:
				{
					if (true)
					{
					}
					sprថ sprថ;
					sprថ.HasFill = false;
					num2 = 2;
					continue;
				}
				case 25:
					num2 = 31;
					continue;
				case 26:
					goto IL_05BE;
				case 27:
				{
					sprថ sprថ;
					if (sprថ.Line.Weight > 0.0)
					{
						num2 = 33;
						continue;
					}
					goto IL_05BE;
				}
				case 28:
					goto IL_0295;
				case 29:
				{
					sprថ sprថ;
					if (sprថ.HasLineFormat)
					{
						num2 = 7;
						continue;
					}
					goto IL_05E6;
				}
				case 30:
				{
					sprថ sprថ;
					this.ᜁ(A_0, sprថ, A_2, A_3);
					num2 = 9;
					continue;
				}
				case 31:
				{
					sprថ sprថ;
					if (spr\u2175.ᜀ(sprថ.Fill.BackColor))
					{
						num2 = 24;
						continue;
					}
					string text4 = base.ᜁ(sprថ.Fill.BackColor);
					A_0.WriteAttributeString(RecordTableEnumerator.b("⹇⍉⁋≍㍏㵑㡓㥕⩗", num), text4);
					num2 = 8;
					continue;
				}
				case 32:
					goto IL_031B;
				case 33:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0437;
					default:
					{
						if (false)
						{
						}
						sprថ sprថ;
						string text5 = sprថ.Line.Weight.ToString() + RecordTableEnumerator.b("㡇㹉", num);
						A_0.WriteAttributeString(RecordTableEnumerator.b("㭇㹉㹋⅍㭏㝑⍓㍕ㅗ㵙㑛⩝", num), text5);
						num2 = 16;
						continue;
					}
					}
					break;
				case 34:
					goto IL_0361;
				}
				if (A_0 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 23;
				continue;
				IL_00CF:
				num2 = 27;
				continue;
				IL_0190:
				this.ᜄ(A_0, A_1);
				A_0.WriteAttributeString(RecordTableEnumerator.b("ⅇ⑉㽋⭍\u244f㽑㭓㉕㵗", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹፻\u187d\ue67f\ueb81\ue783\ue385늇\ue589\uea8b\ue88d憐\uf191\uf193", num), RecordTableEnumerator.b("⥇㽉㡋⅍", num));
				num2 = 21;
				continue;
				IL_0270:
				num2 = 29;
				continue;
				IL_0295:
				num2 = 17;
				continue;
				IL_0361:
				A_0.WriteAttributeString(RecordTableEnumerator.b("㱇㍉㱋⭍", num), text3);
				base.ᜅ(A_0, A_1);
				num2 = 19;
				continue;
				IL_0437:
				num2 = 0;
				continue;
				IL_05BE:
				num2 = 20;
			}
			IL_00CA:
			throw new ArgumentNullException(RecordTableEnumerator.b("㽇㡉╋㩍㕏⁑", num));
			IL_031B:
			goto IL_05E6;
			IL_0581:
			throw new ArgumentNullException(RecordTableEnumerator.b("㭇≉ⵋ㹍㕏", num));
			IL_05E6:
			A_0.WriteStartElement(RecordTableEnumerator.b("㱇⽉㑋㩍㉏㵑ⱓ", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹\u0a7b\u137d\uec7f", num));
			base.ᜆ(A_0, A_1);
			A_0.WriteStartElement(RecordTableEnumerator.b("ⱇ⍉㩋", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("㭇㹉㕋≍㕏", num), RecordTableEnumerator.b("㱇⽉㑋㩍絏㍑㡓㽕㽗㑙晛㉝՟ѡ\u1063", num));
			this.ᜂ(A_0, A_1);
			A_0.WriteEndElement();
			A_0.WriteEndElement();
			base.ᜀ(A_0, A_1, this.ᜁ());
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06004AB6 RID: 19126 RVA: 0x002D51E4 File Offset: 0x002D41E4
	protected override void ᜀ(XmlWriter A_0, XlsShape A_1)
	{
		int num = 7;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0074;
			case 1:
			{
				sprថ sprថ;
				if (sprថ.ᜁ() != null)
				{
					num2 = 6;
					continue;
				}
				return;
			}
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0124;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 3:
			{
				sprថ sprថ;
				if (!sprថ.ᜈ())
				{
					num2 = 4;
					continue;
				}
				goto IL_0101;
			}
			case 4:
				A_0.WriteElementString(RecordTableEnumerator.b("猼倾ᕀ⭂㝄≆ⱈཊ", num), RecordTableEnumerator.b("䠼䴾⽀祂㙄⑆ⅈ⹊⁌⹎≐繒㡔㹖㩘⥚㉜ⱞ\u0e60բᅤ䩦੨Ѫl啮Ṱᕲ፴Ṷ\u1a78Ṻ䝼\u1a7e呂\ue082\ue084\ueb86", num), string.Empty);
				num2 = 10;
				continue;
			case 5:
				return;
			case 6:
			{
				sprថ sprថ;
				string rangeGlobalAddress = sprថ.ᜁ().RangeGlobalAddress;
				A_0.WriteElementString(RecordTableEnumerator.b("笼刾ⵀ≂\u0944⹆❈⁊", num), RecordTableEnumerator.b("䠼䴾⽀祂㙄⑆ⅈ⹊⁌⹎≐繒㡔㹖㩘⥚㉜ⱞ\u0e60բᅤ䩦੨Ѫl啮Ṱᕲ፴Ṷ\u1a78Ṻ䝼\u1a7e呂\ue082\ue084\ueb86", num), rangeGlobalAddress);
				num2 = 5;
				continue;
			}
			case 7:
			{
				int num3;
				if (num3 != 0)
				{
					num2 = 9;
					continue;
				}
				goto IL_0138;
			}
			case 8:
			{
				if (A_1 == null)
				{
					num2 = 11;
					continue;
				}
				if (true)
				{
				}
				sprថ sprថ = A_1 as sprថ;
				A_0.WriteElementString(RecordTableEnumerator.b("簼䨾㕀ⱂ\u0344⹆╈❊", num), RecordTableEnumerator.b("䠼䴾⽀祂㙄⑆ⅈ⹊⁌⹎≐繒㡔㹖㩘⥚㉜ⱞ\u0e60բᅤ䩦੨Ѫl啮Ṱᕲ፴Ṷ\u1a78Ṻ䝼\u1a7e呂\ue082\ue084\ueb86", num), RecordTableEnumerator.b("笼帾ⵀあ⁄", num));
				A_0.WriteElementString(RecordTableEnumerator.b("簼䨾㕀ⱂ\u0944⹆❈⹊", num), RecordTableEnumerator.b("䠼䴾⽀祂㙄⑆ⅈ⹊⁌⹎≐繒㡔㹖㩘⥚㉜ⱞ\u0e60բᅤ䩦੨Ѫl啮Ṱᕲ፴Ṷ\u1a78Ṻ䝼\u1a7e呂\ue082\ue084\ueb86", num), RecordTableEnumerator.b("笼帾ⵀあ⁄", num));
				int num3 = (int)sprថ.ᜂ();
				num2 = 7;
				continue;
			}
			case 9:
			{
				int num3;
				A_0.WriteElementString(RecordTableEnumerator.b("縼圾⑀⁂⹄≆ⵈ", num), RecordTableEnumerator.b("䠼䴾⽀祂㙄⑆ⅈ⹊⁌⹎≐繒㡔㹖㩘⥚㉜ⱞ\u0e60բᅤ䩦੨Ѫl啮Ṱᕲ፴Ṷ\u1a78Ṻ䝼\u1a7e呂\ue082\ue084\ueb86", num), num3.ToString());
				num2 = 12;
				continue;
			}
			case 10:
				goto IL_0101;
			case 11:
				goto IL_00FC;
			case 12:
				goto IL_0138;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num2 = 8;
			continue;
			IL_0101:
			num2 = 1;
			continue;
			IL_0138:
			num2 = 3;
		}
		IL_0074:
		goto IL_0124;
		IL_00FC:
		throw new ArgumentNullException(RecordTableEnumerator.b("丼圾\u2040㍂⁄", num));
		IL_0124:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨼䴾⡀㝂⁄㕆", num));
	}

	// Token: 0x06004AB7 RID: 19127 RVA: 0x002D5440 File Offset: 0x002D4440
	protected override void ᜂ(XmlWriter A_0, XlsShape A_1)
	{
		int num = 8;
		switch (0)
		{
		default:
			for (;;)
			{
				sprថ sprថ = (sprថ)A_1;
				IRichTextString richText = sprថ.RichText;
				string text = richText.Text;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (text.Length > 0)
						{
							num2 = 4;
							continue;
						}
						return;
					case 1:
						goto IL_007D;
					case 2:
						return;
					case 3:
						if (text == null)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_007D;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 4:
					{
						IFont font = sprថ.Workbook.CreateFont();
						font.Size -= 2.0;
						A_0.WriteStartElement(RecordTableEnumerator.b("堽⼿ⱁぃ", num));
						A_0.WriteAttributeString(RecordTableEnumerator.b("堽ℿ⅁⅃", num), font.FontName);
						A_0.WriteAttributeString(RecordTableEnumerator.b("䴽⤿㡁⅃", num), (font.Size * 20.0).ToString());
						A_0.WriteAttributeString(RecordTableEnumerator.b("崽⼿⹁⭃㑅", num), RecordTableEnumerator.b("弽㔿㙁⭃", num));
						A_0.WriteString(text);
						A_0.WriteEndElement();
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					}
					break;
					IL_007D:
					num2 = 0;
				}
			}
			return;
		}
	}

	// Token: 0x06004AB8 RID: 19128 RVA: 0x002D55C4 File Offset: 0x002D45C4
	protected override void ᜀ(XmlWriter A_0)
	{
		int num = 5;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		A_0.WriteStartElement(RecordTableEnumerator.b("䠺䤼䴾⹀⡂⁄", num), RecordTableEnumerator.b("为似儾筀あ♄⽆ⱈ♊ⱌ㱎籐㹒㱔㑖⭘㑚⹜ぞݠᝢ䡤Ѧ٨٪坬\u196eᱰὲ", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("儺刼嘾⽀あㅄ㹆╈⹊", num), RecordTableEnumerator.b("嘺吼䬾⑀ㅂ", num));
		A_0.WriteEndElement();
		A_0.WriteStartElement(RecordTableEnumerator.b("䬺尼䬾⥀", num), RecordTableEnumerator.b("为似儾筀あ♄⽆ⱈ♊ⱌ㱎籐㹒㱔㑖⭘㑚⹜ぞݠᝢ䡤Ѧ٨٪坬\u196eᱰὲ", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("䠺唼帾╀ⱂ㉄⡆≈", num), RecordTableEnumerator.b("崺", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("帺䔼䬾㍀㙂㙄⹆♈╊≌\u244e", num), RecordTableEnumerator.b("为似儾筀あ♄⽆ⱈ♊ⱌ㱎籐㹒㱔㑖⭘㑚⹜ぞݠᝢ䡤Ѧ٨٪坬nᝰᕲᱴᑶᱸ䅺ቼ\u197e\ue780\uea82\ue684\ue286", num), RecordTableEnumerator.b("崺", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("䠺䤼䴾⹀⡂⁄⡆≈", num), RecordTableEnumerator.b("崺", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("崺吼匾ⵀⱂ⹄", num), RecordTableEnumerator.b("崺", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("堺刼儾⽀♂♄㍆㵈㉊㵌⩎", num), RecordTableEnumerator.b("为似儾筀あ♄⽆ⱈ♊ⱌ㱎籐㹒㱔㑖⭘㑚⹜ぞݠᝢ䡤Ѧ٨٪坬nᝰᕲᱴᑶᱸ䅺ቼ\u197e\ue780\uea82\ue684\ue286", num), RecordTableEnumerator.b("䤺堼尾㕀", num));
		A_0.WriteEndElement();
		A_0.WriteStartElement(RecordTableEnumerator.b("场刼尾⩀", num), RecordTableEnumerator.b("为似儾筀あ♄⽆ⱈ♊ⱌ㱎籐㹒㱔㑖⭘㑚⹜ぞݠᝢ䡤Ѧ٨٪坬nᝰᕲᱴᑶᱸ䅺ቼ\u197e\ue780\uea82\ue684\ue286", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("帺䔼䬾", num), RecordTableEnumerator.b("为似儾筀あ♄⽆ⱈ♊ⱌ㱎籐㹒㱔㑖⭘㑚⹜ぞݠᝢ䡤Ѧ٨٪坬\u196eᱰὲ", num), RecordTableEnumerator.b("帺夼嘾㕀", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("䠺唼帾ㅀ♂ㅄ㹆㥈⹊", num), RecordTableEnumerator.b("伺", num));
		A_0.WriteEndElement();
	}
}
