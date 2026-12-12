using System;
using System.Collections.Generic;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.XmlReaders.Shapes;

// Token: 0x0200046C RID: 1132
internal class sprᮜ
{
	// Token: 0x06004575 RID: 17781 RVA: 0x002A5604 File Offset: 0x002A4604
	public void ᜀ(XmlReader A_0, IWorksheet A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 15;
			for (;;)
			{
				IListObject listObject;
				IXLSRange ixlsrange;
				spr\u1C4A spr_u1C4A;
				string text;
				switch (num2)
				{
				case 0:
					goto IL_025F;
				case 1:
					goto IL_05A8;
				case 2:
				{
					(listObject as spr\u1C4A).ᜁ(XmlConvert.ToInt32(A_0.Value));
					XlsWorkbook xlsWorkbook = A_1.Workbook as XlsWorkbook;
					int num3 = xlsWorkbook.MaxTableIndex;
					xlsWorkbook.MaxTableIndex = Math.Max(num3, xlsWorkbook.MaxTableIndex);
					num2 = 34;
					continue;
				}
				case 3:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 48;
						continue;
					}
					goto IL_060F;
				}
				case 4:
					goto IL_025F;
				case 5:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⽅♇㥉⥋㱍\u244fQ㭓⅕\u0b57㉙㕛㡝ᑟ", num)))
					{
						num2 = 41;
						continue;
					}
					goto IL_05A8;
				case 6:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⽅ⱇ", num)))
					{
						num2 = 2;
						continue;
					}
					goto IL_0320;
				case 7:
					goto IL_025F;
				case 8:
					listObject.DisplayName = A_0.Value;
					num2 = 17;
					continue;
				case 9:
					goto IL_0531;
				case 10:
					goto IL_025F;
				case 11:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㉅❇㹉ⵋ≍⍏Q㭓⅕\u0b57㉙㍛⥝\u0e5f", num)))
					{
						num2 = 37;
						continue;
					}
					num2 = 50;
					continue;
				case 12:
					goto IL_067A;
				case 13:
					ixlsrange = A_1[A_0.Value];
					num2 = 35;
					continue;
				case 14:
					num2 = 12;
					continue;
				case 16:
					spr_u1C4A.ᜄ(true);
					num2 = 24;
					continue;
				case 17:
					goto IL_04BD;
				case 18:
					goto IL_025F;
				case 19:
					num2 = 29;
					continue;
				case 20:
					num2 = 3;
					continue;
				case 21:
					spr_u1C4A.ᜀ(XmlConvert.ToBoolean(A_0.Value));
					num2 = 52;
					continue;
				case 22:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 20;
						continue;
					}
					A_0.Skip();
					num2 = 4;
					continue;
				case 23:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⡅⥇❉⥋", num)))
					{
						num2 = 25;
						continue;
					}
					goto IL_0159;
				case 24:
					goto IL_0536;
				case 25:
					text = A_0.Value;
					num2 = 43;
					continue;
				case 26:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("❅㵇㹉⍋ࡍ㥏㹑⁓㍕⩗", num)))
					{
						num2 = 44;
						continue;
					}
					this.ᜁ(A_0, listObject);
					num2 = 0;
					continue;
				}
				case 27:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㑅ⵇⱉ", num)))
					{
						num2 = 13;
						continue;
					}
					goto IL_0200;
				case 28:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⹅ⵇ⭉⡋⭍≏Q㭓⅕᭗㕙⥛そᑟ", num)))
					{
						num2 = 21;
						continue;
					}
					goto IL_0291;
				case 29:
					goto IL_060F;
				case 30:
					A_0.Read();
					num2 = 10;
					continue;
				case 31:
					goto IL_025F;
				case 32:
					goto IL_0112;
				case 33:
					if (!A_0.IsEmptyElement)
					{
						num2 = 30;
						continue;
					}
					goto IL_0700;
				case 34:
					goto IL_0320;
				case 35:
					goto IL_0200;
				case 36:
					spr_u1C4A.ᜀ(A_0.MoveToAttribute(RecordTableEnumerator.b("㉅❇㹉ⵋ≍⍏Q㭓⅕᭗㕙⥛そᑟ", num)) ? XmlConvert.ToInt32(A_0.Value) : 0);
					num2 = 11;
					continue;
				case 37:
					spr_u1C4A.ᜄ(XmlConvert.ToInt32(A_0.Value) != 0);
					spr_u1C4A.ᜀ(0);
					num2 = 47;
					continue;
				case 38:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("㉅⥇⡉⁋⭍ፏ㵑㡓⍕㕗㑙⽛", num)))
					{
						num2 = 51;
						continue;
					}
					this.ᜀ(A_0, listObject.Columns);
					num2 = 7;
					continue;
				}
				case 39:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("㉅⥇⡉⁋⭍\u034f♑ⵓ㩕㵗ፙ㉛㡝ཟ", num)))
					{
						num2 = 19;
						continue;
					}
					this.ᜀ(A_0, listObject);
					num2 = 18;
					continue;
				}
				case 40:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("≅ⅇ㥉㱋≍ㅏ⭑ᩓ㝕㕗㽙", num)))
					{
						num2 = 8;
						continue;
					}
					goto IL_04BD;
				case 41:
				{
					string value = A_0.Value;
					spr_u1C4A.ᜂ(XmlConvert.ToInt32(value));
					num2 = 1;
					continue;
				}
				case 42:
					if (A_1 == null)
					{
						num2 = 14;
						continue;
					}
					num2 = 49;
					continue;
				case 43:
					goto IL_0159;
				case 44:
					num2 = 38;
					continue;
				case 45:
					goto IL_028C;
				case 46:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 45;
						continue;
					}
					num2 = 22;
					continue;
				case 47:
					goto IL_0536;
				case 48:
					num2 = 26;
					continue;
				case 49:
					if (A_0.LocalName != RecordTableEnumerator.b("㉅⥇⡉⁋⭍", num))
					{
						num2 = 9;
						continue;
					}
					text = null;
					ixlsrange = null;
					num2 = 23;
					continue;
				case 50:
					if (spr_u1C4A.ᜉ() != 0)
					{
						num2 = 16;
						continue;
					}
					goto IL_0536;
				case 51:
					num2 = 39;
					continue;
				case 52:
					goto IL_0291;
				}
				if (A_0 == null)
				{
					num2 = 32;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_020E;
				default:
					if (false)
					{
					}
					num2 = 42;
					continue;
				}
				IL_0159:
				num2 = 27;
				continue;
				IL_020E:
				num2 = 6;
				continue;
				IL_0200:
				listObject = A_1.ListObjects.Create(text, ixlsrange);
				goto IL_020E;
				IL_025F:
				if (true)
				{
				}
				num2 = 46;
				continue;
				IL_0291:
				num2 = 36;
				continue;
				IL_0320:
				num2 = 40;
				continue;
				IL_04BD:
				spr_u1C4A = listObject as spr\u1C4A;
				num2 = 28;
				continue;
				IL_0536:
				num2 = 5;
				continue;
				IL_05A8:
				A_0.MoveToElement();
				num2 = 33;
				continue;
				IL_060F:
				A_0.Skip();
				num2 = 31;
			}
			IL_0112:
			throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⭉⡋⭍≏", num));
			IL_028C:
			goto IL_0700;
			IL_0531:
			throw new XmlException();
			IL_067A:
			throw new ArgumentNullException(RecordTableEnumerator.b("㕅⁇⽉⥋㩍", num));
			IL_0700:
			A_0.Read();
			return;
		}
		}
	}

	// Token: 0x06004576 RID: 17782 RVA: 0x002A5D18 File Offset: 0x002A4D18
	private void ᜁ(XmlReader A_0, IListObject A_1)
	{
		int num = 10;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00E6;
			case 1:
				goto IL_0049;
			case 2:
				if (A_0.LocalName != RecordTableEnumerator.b("ℿ㝁ぃ⥅\u0e47⍉⁋㩍㕏⁑", num))
				{
					num2 = 4;
					continue;
				}
				goto IL_00E8;
			case 3:
				if (A_1 == null)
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
					goto IL_00B0;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				break;
			case 4:
				goto IL_009A;
			}
			if (A_0 == null)
			{
				num2 = 1;
			}
			else
			{
				num2 = 3;
			}
		}
		IL_0049:
		goto IL_00B0;
		IL_009A:
		throw new XmlException();
		IL_00B0:
		throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
		IL_00E6:
		throw new ArgumentNullException(RecordTableEnumerator.b("㐿⍁♃⩅ⵇ", num));
		IL_00E8:
		spr\u1C4A spr_u1C4A = (spr\u1C4A)A_1;
		spr_u1C4A.ᜌ = ShapeParser.ReadNodeAsStream(A_0);
	}

	// Token: 0x06004577 RID: 17783 RVA: 0x002A5E20 File Offset: 0x002A4E20
	private void ᜀ(XmlReader A_0, IListObject A_1)
	{
		int num = 9;
		int num2 = 7;
		for (;;)
		{
			spr\u1C4A spr_u1C4A;
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0134;
				default:
					if (false)
					{
					}
					A_1.BuiltInTableStyle = (TableBuiltInStyles)Enum.Parse(typeof(TableBuiltInStyles), A_0.Value, false);
					num2 = 12;
					continue;
				}
				break;
			case 1:
				if (A_0.LocalName != RecordTableEnumerator.b("䬾\u2040⅂⥄≆ᩈ㽊㑌⍎㑐ᩒ㭔ㅖ㙘", num))
				{
					num2 = 10;
					continue;
				}
				spr_u1C4A = (spr\u1C4A)A_1;
				num2 = 6;
				continue;
			case 2:
				goto IL_008C;
			case 3:
				spr_u1C4A.ᜆ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 22;
				continue;
			case 4:
				spr_u1C4A.ᜃ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 5;
				continue;
			case 5:
				goto IL_0246;
			case 6:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("儾\u2040⹂⁄", num)))
				{
					num2 = 16;
					continue;
				}
				goto IL_00CA;
			case 8:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䰾⥀ⱂ㉄ᕆ♈㱊Ṍ㭎⍐㩒╔㉖⩘", num)))
				{
					num2 = 14;
					continue;
				}
				goto IL_018E;
			case 9:
				goto IL_018E;
			case 10:
				goto IL_012F;
			case 11:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䰾⥀ⱂ㉄\u0b46⡈㡊㥌\u0c4e㹐㽒\u2054㩖㝘", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_01F6;
			case 12:
				goto IL_0303;
			case 13:
				goto IL_00CA;
			case 14:
				goto IL_0134;
			case 15:
			{
				bool flag;
				if (flag)
				{
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				goto IL_0303;
			}
			case 16:
			{
				bool flag = Enum.IsDefined(typeof(TableBuiltInStyles), A_0.Value);
				num2 = 15;
				continue;
			}
			case 17:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䰾⥀ⱂ㉄ņ⁈㥊㹌㭎ቐ㱒㥔≖㑘㕚", num)))
				{
					num2 = 18;
					continue;
				}
				goto IL_008C;
			case 18:
				spr_u1C4A.ᜁ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 2;
				continue;
			case 19:
				if (A_1 == null)
				{
					num2 = 23;
					continue;
				}
				num2 = 1;
				continue;
			case 20:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䰾⥀ⱂ㉄ц♈❊㡌≎㽐R⅔╖じ⭚㡜ⱞ", num)))
				{
					num2 = 4;
					continue;
				}
				goto IL_0340;
			case 21:
				goto IL_0087;
			case 22:
				goto IL_01F6;
			case 23:
				goto IL_016B;
			}
			if (A_0 == null)
			{
				num2 = 21;
				continue;
			}
			num2 = 19;
			continue;
			IL_008C:
			num2 = 11;
			continue;
			IL_00CA:
			num2 = 17;
			continue;
			IL_0134:
			spr_u1C4A.ᜅ(XmlConvert.ToBoolean(A_0.Value));
			num2 = 9;
			continue;
			IL_018E:
			num2 = 20;
			continue;
			IL_01F6:
			num2 = 8;
			continue;
			IL_0303:
			spr_u1C4A.ᜀ(A_0.Value);
			num2 = 13;
		}
		IL_0087:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴾⑀≂⅄≆㭈", num));
		IL_012F:
		throw new XmlException();
		IL_016B:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬾\u2040⅂⥄≆", num));
		IL_0246:
		IL_0340:
		A_0.MoveToElement();
		A_0.Skip();
	}

	// Token: 0x06004578 RID: 17784 RVA: 0x002A617C File Offset: 0x002A517C
	private void ᜀ(XmlReader A_0, IList<IListObjectColumn> A_1)
	{
		int num = 16;
		int num2;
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
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_0125;
			case 2:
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
			case 3:
			{
				A_0.Read();
				int num3 = 0;
				int count = A_1.Count;
				num2 = 7;
				continue;
			}
			case 4:
				if (A_0.LocalName != RecordTableEnumerator.b("㉅⥇⡉⁋⭍ፏ㵑㡓⍕㕗㑙⽛", num))
				{
					num2 = 6;
					continue;
				}
				num2 = 11;
				continue;
			case 5:
				goto IL_00A8;
			case 6:
				goto IL_0160;
			case 7:
				goto IL_0101;
			case 8:
			{
				int num3;
				int count;
				if (num3 >= count)
				{
					num2 = 1;
					continue;
				}
				this.ᜀ(A_0, A_1, num3);
				num3++;
				num2 = 9;
				continue;
			}
			case 9:
				goto IL_0101;
			case 10:
				goto IL_0070;
			case 11:
				if (!A_0.IsEmptyElement)
				{
					num2 = 3;
					continue;
				}
				goto IL_0179;
			}
			if (A_0 == null)
			{
				num2 = 10;
				continue;
			}
			num2 = 2;
			continue;
			IL_0101:
			num2 = 8;
		}
		IL_0070:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⭉⡋⭍≏", num));
		IL_00A8:
		throw new ArgumentNullException(RecordTableEnumerator.b("╅❇♉㥋⍍㹏⅑", num));
		IL_0125:
		goto IL_0179;
		IL_0160:
		throw new XmlException();
		IL_0179:
		A_0.Read();
	}

	// Token: 0x06004579 RID: 17785 RVA: 0x002A630C File Offset: 0x002A530C
	private void ᜀ(XmlReader A_0, IList<IListObjectColumn> A_1, int A_2)
	{
		int num = 6;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0298;
			case 1:
				goto IL_0228;
			case 2:
				goto IL_0228;
			case 3:
				goto IL_0228;
			case 5:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("刻弽ⴿ❁", num)))
				{
					if (true)
					{
					}
					num2 = 25;
					continue;
				}
				goto IL_0250;
			case 6:
				goto IL_0250;
			case 7:
				goto IL_039C;
			case 8:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 29;
					continue;
				}
				A_0.Skip();
				num2 = 3;
				continue;
			case 9:
				goto IL_00A5;
			case 10:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 17;
					continue;
				}
				num2 = 8;
				continue;
			case 11:
				goto IL_0228;
			case 12:
			{
				IListObjectColumn listObjectColumn;
				listObjectColumn.CalculatedFormula = A_0.ReadElementContentAsString();
				num2 = 1;
				continue;
			}
			case 13:
			{
				IListObjectColumn listObjectColumn;
				listObjectColumn.TotalsCalculation = (ExcelTotalsCalculation)Enum.Parse(typeof(ExcelTotalsCalculation), A_0.Value, true);
				num2 = 7;
				continue;
			}
			case 14:
				num2 = 20;
				continue;
			case 15:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("唻娽", num)))
				{
					num2 = 28;
					continue;
				}
				goto IL_0298;
			case 16:
				A_0.Read();
				num2 = 2;
				continue;
			case 17:
				goto IL_024B;
			case 18:
			{
				if (A_0.LocalName != RecordTableEnumerator.b("䠻弽∿⹁⅃Յ❇♉㥋⍍㹏", num))
				{
					num2 = 26;
					continue;
				}
				IListObjectColumn listObjectColumn = null;
				goto IL_0105;
			}
			case 19:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䠻儽㐿⍁⡃㕅ᩇ╉㭋ɍㅏけㅓ㩕", num)))
				{
					num2 = 21;
					continue;
				}
				goto IL_0195;
			case 20:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("弻弽ⰿ⅁ㅃ⩅⥇㹉⥋⩍ፏ㵑㡓⍕㕗㑙\u1a5bㅝ\u125fཡᅣ\u0a65१", num))
				{
					num2 = 12;
					continue;
				}
				goto IL_0215;
			}
			case 21:
			{
				IListObjectColumn listObjectColumn;
				listObjectColumn.TotalsRowLabel = A_0.Value;
				num2 = 22;
				continue;
			}
			case 22:
				goto IL_0195;
			case 23:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 14;
					continue;
				}
				goto IL_0215;
			}
			case 24:
				if (!A_0.IsEmptyElement)
				{
					num2 = 16;
					continue;
				}
				goto IL_03C3;
			case 25:
			{
				IListObjectColumn listObjectColumn;
				listObjectColumn.Name = sprᝐ.ᜀ(A_0.Value);
				num2 = 6;
				continue;
			}
			case 26:
				goto IL_0305;
			case 27:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䠻儽㐿⍁⡃㕅ᩇ╉㭋ࡍ╏㱑㝓≕ㅗ㕙㉛", num)))
				{
					num2 = 13;
					continue;
				}
				goto IL_039C;
			case 28:
			{
				int num3 = XmlConvert.ToInt32(A_0.Value);
				IListObjectColumn listObjectColumn = A_1[A_2];
				(listObjectColumn as sprΊ).ᜀ(num3);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0105;
				default:
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			}
			case 29:
				num2 = 23;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 9;
				continue;
			}
			num2 = 18;
			continue;
			IL_0105:
			num2 = 15;
			continue;
			IL_0195:
			num2 = 27;
			continue;
			IL_0215:
			A_0.Skip();
			num2 = 11;
			continue;
			IL_0228:
			num2 = 10;
			continue;
			IL_0250:
			num2 = 19;
			continue;
			IL_0298:
			num2 = 5;
			continue;
			IL_039C:
			A_0.MoveToElement();
			num2 = 24;
		}
		IL_00A5:
		throw new ArgumentNullException(RecordTableEnumerator.b("主嬽ℿ♁⅃㑅", num));
		IL_024B:
		goto IL_03C3;
		IL_0305:
		throw new XmlException();
		IL_03C3:
		A_0.Read();
	}
}
