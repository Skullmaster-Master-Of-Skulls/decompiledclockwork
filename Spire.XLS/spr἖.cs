using System;
using System.Collections.Generic;
using System.Drawing;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;

// Token: 0x0200034C RID: 844
internal class spr\u1F16
{
	// Token: 0x06003358 RID: 13144 RVA: 0x001D8F7C File Offset: 0x001D7F7C
	public static void ᜁ(ITextBox A_0, XmlReader A_1, spr\u2306 A_2)
	{
		int num = 19;
		int num2 = 16;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("㩈㭊ᵌ㵎", num)))
				{
					num2 = 15;
					continue;
				}
				spr\u1F16.ᜀ(A_0, A_1, A_2);
				num2 = 17;
				continue;
			}
			case 1:
				goto IL_016E;
			case 2:
				num2 = 0;
				continue;
			case 3:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("❈㵊Ṍ㽎Ő⅒", num)))
				{
					num2 = 9;
					continue;
				}
				spr\u1F16.ᜀ(A_0 as IShape, A_1, A_2);
				num2 = 1;
				continue;
			}
			case 4:
				if (A_1.NodeType == XmlNodeType.Element)
				{
					num2 = 12;
					continue;
				}
				A_1.Read();
				num2 = 14;
				continue;
			case 5:
				num2 = 7;
				continue;
			case 6:
				goto IL_0083;
			case 7:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("㵈㍊ཌ⁎㕐⩒", num)))
				{
					num2 = 2;
					continue;
				}
				spr\u1F16.ᜀ(A_1, A_2, A_0);
				num2 = 21;
				continue;
			}
			case 8:
				goto IL_016E;
			case 9:
				num2 = 18;
				continue;
			case 10:
				if (A_1.NodeType == XmlNodeType.None)
				{
					num2 = 13;
					continue;
				}
				num2 = 4;
				continue;
			case 11:
				goto IL_016E;
			case 12:
				num2 = 20;
				continue;
			case 13:
				return;
			case 14:
				goto IL_016E;
			case 15:
				num2 = 3;
				continue;
			case 17:
				goto IL_016E;
			case 18:
				goto IL_0107;
			case 19:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00D4;
				default:
					goto IL_0151;
				}
				break;
			case 20:
			{
				string localName;
				if ((localName = A_1.LocalName) != null)
				{
					num2 = 5;
					continue;
				}
				goto IL_0107;
			}
			case 21:
				goto IL_016E;
			case 22:
				if (A_1 == null)
				{
					num2 = 19;
					continue;
				}
				goto IL_00D4;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 22;
			continue;
			IL_00D4:
			A_1.Read();
			XlsShape xlsShape = A_0 as XlsShape;
			xlsShape.HasLineFormat = false;
			xlsShape.HasFill = false;
			num2 = 8;
			continue;
			IL_0107:
			A_1.Skip();
			if (true)
			{
			}
			num2 = 11;
			continue;
			IL_016E:
			num2 = 10;
		}
		IL_0083:
		throw new ArgumentNullException(RecordTableEnumerator.b("㵈⹊㕌㭎ፐ㱒ⵔ", num));
		IL_0151:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊ⱌ⭎㑐⅒", num));
	}

	// Token: 0x06003359 RID: 13145 RVA: 0x001D923C File Offset: 0x001D823C
	private static void ᜀ(IShape A_0, XmlReader A_1, spr\u2306 A_2)
	{
		int num = 17;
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
					goto IL_01A5;
				default:
					if (false)
					{
					}
					num2 = 11;
					continue;
				}
				break;
			case 2:
				goto IL_0135;
			case 3:
				if (A_2 == null)
				{
					num2 = 12;
					continue;
				}
				num2 = 9;
				continue;
			case 4:
				goto IL_0150;
			case 5:
				goto IL_0173;
			case 6:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 3;
				continue;
			case 7:
				if (A_1.NodeType == XmlNodeType.EndElement)
				{
					num2 = 5;
					continue;
				}
				num2 = 15;
				continue;
			case 8:
				if (true)
				{
				}
				num2 = 19;
				continue;
			case 9:
				if (!A_1.IsEmptyElement)
				{
					num2 = 17;
					continue;
				}
				goto IL_0238;
			case 10:
				goto IL_0150;
			case 11:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("⑆\u0748㵊ᵌ㵎", num))
				{
					num2 = 14;
					continue;
				}
				goto IL_0109;
			}
			case 12:
				goto IL_01A5;
			case 13:
				goto IL_0150;
			case 14:
				spr\u2306.ᜀ(A_1, A_0 as XlsShape);
				num2 = 16;
				continue;
			case 15:
				if (A_1.NodeType == XmlNodeType.Element)
				{
					num2 = 8;
					continue;
				}
				A_1.Read();
				num2 = 4;
				continue;
			case 16:
				goto IL_0150;
			case 17:
				A_1.Read();
				num2 = 10;
				continue;
			case 18:
				goto IL_0077;
			case 19:
			{
				string localName;
				if ((localName = A_1.LocalName) != null)
				{
					num2 = 1;
					continue;
				}
				goto IL_0109;
			}
			}
			if (A_0 == null)
			{
				num2 = 18;
				continue;
			}
			num2 = 6;
			continue;
			IL_0109:
			A_1.Skip();
			num2 = 13;
			continue;
			IL_0150:
			num2 = 7;
		}
		IL_0077:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑆ⅈ⩊㵌⩎", num));
		IL_0135:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕆ⱈ⩊⥌⩎⍐", num));
		IL_0173:
		goto IL_0238;
		IL_01A5:
		throw new ArgumentNullException(RecordTableEnumerator.b("㝆⡈㥊㹌⩎⍐", num));
		IL_0238:
		A_1.Read();
	}

	// Token: 0x0600335A RID: 13146 RVA: 0x001D9488 File Offset: 0x001D8488
	private static void ᜀ(ITextBox A_0, XmlReader A_1, spr\u2306 A_2)
	{
		int num = 17;
		switch (0)
		{
		default:
			for (;;)
			{
				A_1.Read();
				XlsTextBoxShape xlsTextBoxShape = (XlsTextBoxShape)A_0;
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 9;
						continue;
					case 1:
						if (A_1.MoveToAttribute(RecordTableEnumerator.b("㕆♈㽊", num)))
						{
							num2 = 5;
							continue;
						}
						goto IL_0212;
					case 2:
						num2 = 4;
						continue;
					case 3:
						if (A_1.NodeType == XmlNodeType.Element)
						{
							num2 = 8;
							continue;
						}
						goto IL_01A4;
					case 4:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("㑆♈❊\u244c⭎ᝐ㩒㥔㭖", num)))
						{
							num2 = 0;
							continue;
						}
						spr\u1C26 spr_u1C = xlsTextBoxShape.Fill as spr\u1C26;
						spr\u1AA0.ᜀ(A_1, A_2, spr_u1C.ᜁ());
						num2 = 10;
						continue;
					}
					case 5:
						xlsTextBoxShape.Rotation = (int)(Convert.ToInt64(A_1.Value) / 60000L);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0212;
						default:
							if (false)
							{
							}
							num2 = 7;
							continue;
						}
						break;
					case 6:
						goto IL_01A4;
					case 7:
						goto IL_0212;
					case 8:
						num2 = 20;
						continue;
					case 9:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("⭆❈", num)))
						{
							num2 = 19;
							continue;
						}
						XlsShapeLineFormat xlsShapeLineFormat = (XlsShapeLineFormat)xlsTextBoxShape.Line;
						spr\u1F16.ᜀ(A_1, xlsShapeLineFormat, false, A_2);
						num2 = 16;
						continue;
					}
					case 10:
						goto IL_01A4;
					case 11:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("㽆⽈㥊⁌", num)))
						{
							num2 = 13;
							continue;
						}
						num2 = 1;
						continue;
					}
					case 12:
						if (A_1.NodeType == XmlNodeType.EndElement)
						{
							num2 = 18;
							continue;
						}
						num2 = 3;
						continue;
					case 13:
						num2 = 15;
						continue;
					case 14:
						goto IL_01A4;
					case 15:
						goto IL_0133;
					case 16:
						if (true)
						{
						}
						goto IL_01A4;
					case 17:
						goto IL_01A4;
					case 18:
						return;
					case 19:
						num2 = 11;
						continue;
					case 20:
					{
						string localName;
						if ((localName = A_1.LocalName) != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_0133;
					}
					}
					break;
					IL_0133:
					A_1.Skip();
					num2 = 14;
					continue;
					IL_01A4:
					num2 = 12;
					continue;
					IL_0212:
					xlsTextBoxShape.Coordinates2007 = spr\u1F16.ᜀ(A_1);
					num2 = 17;
				}
			}
			return;
		}
	}

	// Token: 0x0600335B RID: 13147 RVA: 0x001D975C File Offset: 0x001D875C
	private static Rectangle ᜀ(XmlReader A_0)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			Rectangle empty;
			for (;;)
			{
				empty = Rectangle.Empty;
				int num2 = 18;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 2;
							continue;
						}
						A_0.Skip();
						num2 = 20;
						continue;
					case 1:
					{
						int num3 = XmlConvert.ToInt32(A_0.Value);
						num2 = 3;
						continue;
					}
					case 2:
						num2 = 22;
						continue;
					case 3:
						goto IL_00C2;
					case 4:
						goto IL_01C2;
					case 5:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("ⵇ㉉㡋", num)))
						{
							num2 = 17;
							continue;
						}
						num2 = 9;
						continue;
					}
					case 6:
					{
						int num4 = XmlConvert.ToInt32(A_0.Value);
						num2 = 28;
						continue;
					}
					case 7:
						goto IL_01C2;
					case 8:
						if (true)
						{
						}
						goto IL_0260;
					case 9:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("⭇㉉", num)))
						{
							num2 = 1;
							continue;
						}
						goto IL_00C2;
					case 10:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 12;
							continue;
						}
						num2 = 0;
						continue;
					case 11:
						goto IL_028F;
					case 12:
					{
						int num3;
						int num4;
						int num5;
						int num6;
						empty = new Rectangle(num4, num5, num3, num6);
						num2 = 11;
						continue;
					}
					case 13:
					{
						int num6 = XmlConvert.ToInt32(A_0.Value);
						num2 = 7;
						continue;
					}
					case 14:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("ㅇ", num)))
						{
							num2 = 19;
							continue;
						}
						goto IL_01C2;
					case 15:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("ぇ", num)))
						{
							num2 = 6;
							continue;
						}
						goto IL_01EC;
					case 16:
					{
						A_0.Read();
						int num4 = 0;
						int num5 = 0;
						int num3 = 0;
						int num6 = 0;
						num2 = 25;
						continue;
					}
					case 17:
						num2 = 8;
						continue;
					case 18:
						if (!A_0.IsEmptyElement)
						{
							goto IL_00B1;
						}
						goto IL_039D;
					case 19:
					{
						int num5 = XmlConvert.ToInt32(A_0.Value);
						num2 = 4;
						continue;
					}
					case 20:
						goto IL_01C2;
					case 21:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("⭇㍉", num)))
						{
							num2 = 13;
							continue;
						}
						goto IL_01C2;
					case 22:
					{
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 26;
							continue;
						}
						goto IL_0260;
					}
					case 23:
						goto IL_01C2;
					case 24:
					{
						string localName;
						if (!(localName == RecordTableEnumerator.b("❇ⱉ⩋", num)))
						{
							num2 = 27;
							continue;
						}
						num2 = 15;
						continue;
					}
					case 25:
						goto IL_01C2;
					case 26:
						num2 = 24;
						continue;
					case 27:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B1;
						default:
							if (false)
							{
							}
							num2 = 5;
							continue;
						}
						break;
					case 28:
						goto IL_01EC;
					}
					break;
					IL_00B1:
					num2 = 16;
					continue;
					IL_00C2:
					num2 = 21;
					continue;
					IL_01C2:
					num2 = 10;
					continue;
					IL_01EC:
					num2 = 14;
					continue;
					IL_0260:
					A_0.Skip();
					num2 = 23;
				}
			}
			IL_028F:
			IL_039D:
			A_0.Read();
			return empty;
		}
		}
	}

	// Token: 0x0600335C RID: 13148 RVA: 0x001D9B10 File Offset: 0x001D8B10
	private static void ᜀ(XmlReader A_0, spr\u2306 A_1, ITextBox A_2)
	{
		int num = 13;
		int num2 = 25;
		RichTextString richTextString;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_01FA;
			case 1:
				A_2.IsTextLocked = XmlConvert.ToBoolean(A_0.Value);
				num2 = 16;
				continue;
			case 2:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("㍂", num)))
				{
					num2 = 8;
					continue;
				}
				spr\u1F16.ᜀ(A_0, A_2, A_1);
				num2 = 13;
				continue;
			}
			case 3:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("⽂㙄㍆ᩈ㽊㑌⍎㑐", num)))
				{
					num2 = 24;
					continue;
				}
				spr\u1F16.ᜀ(A_0, richTextString);
				num2 = 0;
				continue;
			}
			case 4:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 10;
					continue;
				}
				goto IL_013C;
			}
			case 5:
				num2 = 4;
				continue;
			case 6:
				num2 = 3;
				continue;
			case 7:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 18;
					continue;
				}
				num2 = 12;
				continue;
			case 8:
				num2 = 14;
				continue;
			case 9:
				goto IL_01FA;
			case 10:
				num2 = 19;
				continue;
			case 11:
				goto IL_01FA;
			case 12:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 5;
					continue;
				}
				A_0.Skip();
				num2 = 15;
				continue;
			case 13:
				goto IL_01FA;
			case 14:
				goto IL_013C;
			case 15:
				goto IL_01FA;
			case 16:
				goto IL_0273;
			case 17:
				goto IL_01FA;
			case 18:
				goto IL_021A;
			case 19:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("⅂⩄⍆えᭊ㽌", num)))
				{
					num2 = 6;
					continue;
				}
				spr\u1F16.ᜀ(A_0, richTextString, A_2);
				num2 = 9;
				continue;
			}
			case 20:
				if (A_2 == null)
				{
					num2 = 22;
					continue;
				}
				richTextString = A_2.RichText as RichTextString;
				num2 = 21;
				continue;
			case 21:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01FA;
				default:
					if (false)
					{
					}
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("╂\u0944⡆⩈⁊㹌᭎㑐⭒⅔", num)))
					{
						num2 = 1;
						continue;
					}
					goto IL_0273;
				}
				break;
			case 22:
				goto IL_016B;
			case 23:
				goto IL_008F;
			case 24:
				num2 = 2;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 23;
				continue;
			}
			num2 = 20;
			continue;
			IL_013C:
			A_0.Skip();
			num2 = 17;
			continue;
			IL_01FA:
			num2 = 7;
			continue;
			IL_0273:
			A_0.Read();
			num2 = 11;
		}
		IL_008F:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⁄♆ⵈ⹊㽌", num));
		IL_016B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㝂⁄㽆㵈\u0a4a㽌⩎ぐ", num));
		IL_021A:
		if (true)
		{
		}
		richTextString.TextObject.ᜈ();
		A_0.Read();
	}

	// Token: 0x0600335D RID: 13149 RVA: 0x001D9E38 File Offset: 0x001D8E38
	private static void ᜀ(XmlReader A_0, RichTextString A_1, ITextBox A_2)
	{
		int num = 2;
		int num2 = 17;
		for (;;)
		{
			Dictionary<string, string> dictionary;
			switch (num2)
			{
			case 0:
				goto IL_0165;
			case 1:
				if (dictionary.ContainsKey(RecordTableEnumerator.b("夷吹弻嘽⼿ぁ", num)))
				{
					num2 = 7;
					continue;
				}
				goto IL_0118;
			case 2:
				goto IL_0118;
			case 3:
				spr\u1F16.ᜁ(dictionary[RecordTableEnumerator.b("丷弹主䨽", num)], A_2);
				dictionary.Remove(RecordTableEnumerator.b("丷弹主䨽", num));
				num2 = 16;
				continue;
			case 4:
				num2 = 1;
				continue;
			case 5:
				if (A_0.HasAttributes)
				{
					num2 = 13;
					continue;
				}
				goto IL_02DF;
			case 6:
			{
				int num3;
				int attributeCount;
				if (num3 >= attributeCount)
				{
					num2 = 4;
					continue;
				}
				dictionary[A_0.LocalName] = A_0.Value;
				A_0.MoveToNextAttribute();
				num3++;
				num2 = 9;
				continue;
			}
			case 7:
				spr\u1F16.ᜀ(dictionary[RecordTableEnumerator.b("夷吹弻嘽⼿ぁ", num)], A_2);
				dictionary.Remove(RecordTableEnumerator.b("夷吹弻嘽⼿ぁ", num));
				num2 = 2;
				continue;
			case 8:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 14;
				continue;
			case 9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006B;
				default:
					if (false)
					{
					}
					goto IL_026F;
				}
				break;
			case 10:
				goto IL_0073;
			case 11:
				goto IL_026F;
			case 12:
				goto IL_01D2;
			case 13:
			{
				dictionary = new Dictionary<string, string>();
				A_0.MoveToFirstAttribute();
				int num3 = 0;
				int attributeCount = A_0.AttributeCount;
				num2 = 11;
				continue;
			}
			case 14:
				if (A_0.LocalName != RecordTableEnumerator.b("娷唹堻䜽ဿぁ", num))
				{
					num2 = 18;
					continue;
				}
				num2 = 5;
				continue;
			case 15:
				if (dictionary.ContainsKey(RecordTableEnumerator.b("丷弹主䨽", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_01A6;
			case 16:
				goto IL_01A6;
			case 18:
				goto IL_022E;
			}
			goto IL_0065;
			IL_006B:
			num2 = 10;
			continue;
			IL_0065:
			if (A_0 == null)
			{
				goto IL_006B;
			}
			num2 = 8;
			continue;
			IL_0118:
			num2 = 15;
			continue;
			IL_01A6:
			dictionary.Remove(RecordTableEnumerator.b("夷", num));
			(A_2 as TextBoxShapeBase).UnknownBodyProperties = dictionary;
			num2 = 12;
			continue;
			IL_026F:
			num2 = 6;
		}
		IL_0073:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
		IL_0165:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䰷弹䐻䨽Ŀぁ⅃❅", num));
		IL_01D2:
		goto IL_02DF;
		IL_022E:
		throw new XmlException(RecordTableEnumerator.b("洷吹夻䘽〿❁❃㉅ⵇ⹉汋㙍㵏㹑瑓≕㥗㵙牛", num));
		IL_02DF:
		A_0.MoveToElement();
		A_0.Skip();
	}

	// Token: 0x0600335E RID: 13150 RVA: 0x001DA134 File Offset: 0x001D9134
	private static void ᜁ(string A_0, ITextBox A_1)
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
		XLSXTextRotation xlsxtextRotation = (XLSXTextRotation)Enum.Parse(typeof(XLSXTextRotation), A_0, false);
		A_1.TextRotation = (TextRotationType)xlsxtextRotation;
	}

	// Token: 0x0600335F RID: 13151 RVA: 0x001DA190 File Offset: 0x001D9190
	private static void ᜀ(string A_0, ITextBox A_1)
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
		XLSXCommentVAlign xlsxcommentVAlign = (XLSXCommentVAlign)Enum.Parse(typeof(XLSXCommentVAlign), A_0, false);
		A_1.VAlignment = (CommentVAlignType)xlsxcommentVAlign;
	}

	// Token: 0x06003360 RID: 13152 RVA: 0x001DA1EC File Offset: 0x001D91EC
	private static void ᜀ(XmlReader A_0, RichTextString A_1)
	{
		int num = 17;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00F7;
			case 1:
				if (A_0.LocalName != RecordTableEnumerator.b("⭆㩈㽊Ṍ㭎⡐㽒ご", num))
				{
					num2 = 2;
					continue;
				}
				goto IL_00F9;
			case 2:
				goto IL_0077;
			case 3:
				goto IL_0047;
			case 5:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 1;
				continue;
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				num2 = 3;
			}
			else
			{
				num2 = 5;
			}
		}
		IL_0047:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0077:
			throw new XmlException(RecordTableEnumerator.b("ቆ❈⹊㕌㽎㑐げ⅔㉖㵘筚╜㉞ൠ䍢ᅤ٦\u0e68䕪", num));
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㕆ⱈ⩊⥌⩎⍐", num));
		}
		IL_00F7:
		throw new ArgumentNullException(RecordTableEnumerator.b("㍆ⱈ㍊㥌\u0e4e⍐㙒㑔", num));
		IL_00F9:
		A_0.Skip();
	}

	// Token: 0x06003361 RID: 13153 RVA: 0x001DA2F8 File Offset: 0x001D92F8
	private static void ᜀ(XmlReader A_0, ITextBox A_1, spr\u2306 A_2)
	{
		int num = 16;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("⍅♇⹉\u1c4b⽍≏㍑\u0653\u0655⩗", num)))
				{
					num2 = 13;
					continue;
				}
				RichTextString richTextString;
				spr\u1F16.ᜂ(A_0, richTextString, A_2);
				num2 = 15;
				continue;
			}
			case 1:
				goto IL_00AD;
			case 2:
				goto IL_03C6;
			case 3:
			{
				if (A_0.LocalName != RecordTableEnumerator.b("㙅", num))
				{
					num2 = 10;
					continue;
				}
				RichTextString richTextString = A_1.RichText as RichTextString;
				string text = richTextString.Text;
				num2 = 29;
				continue;
			}
			case 4:
			{
				string text;
				if (text.Length != 0)
				{
					num2 = 22;
					continue;
				}
				goto IL_0325;
			}
			case 6:
				goto IL_0201;
			case 7:
				goto IL_0221;
			case 8:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("㙅ᡇ㡉", num)))
				{
					num2 = 24;
					continue;
				}
				spr\u1F16.ᜀ(A_0, A_1);
				goto IL_0315;
			}
			case 9:
			{
				RichTextString richTextString;
				string text;
				richTextString.ᜁ(RecordTableEnumerator.b("䱅", num), richTextString.GetFont(text.Length - 1));
				num2 = 16;
				continue;
			}
			case 10:
				goto IL_02A0;
			case 11:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("㑅", num)))
				{
					num2 = 20;
					continue;
				}
				RichTextString richTextString;
				spr\u1F16.ᜁ(A_0, richTextString, A_2);
				num2 = 18;
				continue;
			}
			case 12:
				goto IL_0201;
			case 13:
				num2 = 21;
				continue;
			case 14:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 25;
					continue;
				}
				goto IL_01EE;
			}
			case 15:
				goto IL_0201;
			case 16:
				goto IL_0325;
			case 17:
				num2 = 14;
				continue;
			case 18:
				goto IL_0201;
			case 19:
				num2 = 4;
				continue;
			case 20:
				num2 = 0;
				continue;
			case 21:
				goto IL_01EE;
			case 22:
				num2 = 27;
				continue;
			case 23:
				goto IL_0201;
			case 24:
				num2 = 11;
				continue;
			case 25:
				num2 = 8;
				continue;
			case 26:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 7;
					continue;
				}
				num2 = 30;
				continue;
			case 27:
			{
				string text;
				if (!text.EndsWith(RecordTableEnumerator.b("䱅", num)))
				{
					num2 = 9;
					continue;
				}
				goto IL_0325;
			}
			case 28:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 3;
				continue;
			case 29:
			{
				string text;
				if (text != null)
				{
					num2 = 19;
					continue;
				}
				goto IL_0325;
			}
			case 30:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 17;
					continue;
				}
				A_0.Skip();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0315;
				default:
					if (false)
					{
					}
					num2 = 6;
					continue;
				}
				break;
			case 31:
				goto IL_0201;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			num2 = 28;
			continue;
			IL_01EE:
			A_0.Skip();
			num2 = 31;
			continue;
			IL_0201:
			num2 = 26;
			continue;
			IL_0315:
			num2 = 23;
			continue;
			IL_0325:
			if (true)
			{
			}
			A_0.Read();
			num2 = 12;
		}
		IL_00AD:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⭉⡋⭍≏", num));
		IL_0221:
		A_0.Read();
		return;
		IL_02A0:
		throw new XmlException(RecordTableEnumerator.b("ፅ♇⽉㑋㹍㕏ㅑ⁓㍕㱗穙\u245b㍝\u0c5f䉡\u1063ݥཧ䑩", num));
		IL_03C6:
		throw new ArgumentNullException(RecordTableEnumerator.b("㉅ⵇ㉉㡋ཌྷ≏㝑㕓", num));
	}

	// Token: 0x06003362 RID: 13154 RVA: 0x001DA6D8 File Offset: 0x001D96D8
	private static void ᜂ(XmlReader A_0, RichTextString A_1, spr\u2306 A_2)
	{
		int num = 15;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		IFont font = spr\u1F16.ᜀ(A_0, A_1, A_2);
		A_1.ᜁ(RecordTableEnumerator.b("佄", num), font);
	}

	// Token: 0x06003363 RID: 13155 RVA: 0x001DA73C File Offset: 0x001D973C
	private static void ᜀ(XmlReader A_0, ITextBox A_1)
	{
		int num = 0;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("圵吷崹刻", num)))
				{
					num2 = 2;
					continue;
				}
				goto IL_0117;
			case 1:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 0;
				continue;
			case 2:
				for (;;)
				{
					XLSXCommentHAlign xlsxcommentHAlign = (XLSXCommentHAlign)Enum.Parse(typeof(XLSXCommentHAlign), A_0.Value, false);
					A_1.HAlignment = (CommentHAlignType)xlsxcommentHAlign;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_00D9;
					}
				}
				IL_00D9:
				if (false)
				{
				}
				num2 = 4;
				continue;
			case 3:
				goto IL_0112;
			case 4:
				goto IL_00EA;
			case 6:
				goto IL_0043;
			}
			if (A_0 == null)
			{
				num2 = 6;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_0043:
		throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷嬹堻嬽㈿", num));
		IL_00EA:
		goto IL_0117;
		IL_0112:
		throw new ArgumentNullException(RecordTableEnumerator.b("䈵崷䈹䠻簽⼿㩁", num));
		IL_0117:
		A_0.MoveToElement();
		A_0.Skip();
	}

	// Token: 0x06003364 RID: 13156 RVA: 0x001DA870 File Offset: 0x001D9870
	private static void ᜁ(XmlReader A_0, RichTextString A_1, spr\u2306 A_2)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			string text2;
			IFont font;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 == null)
					{
						num2 = 22;
						continue;
					}
					num2 = 2;
					continue;
				case 1:
					num2 = 14;
					continue;
				case 2:
					if (A_0.LocalName != RecordTableEnumerator.b("主", num))
					{
						num2 = 17;
						continue;
					}
					goto IL_0256;
				case 4:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("䠻", num)))
					{
						num2 = 11;
						continue;
					}
					string text = A_0.ReadElementContentAsString();
					text2 = text;
					num2 = 19;
					continue;
				}
				case 5:
					num2 = 20;
					continue;
				case 6:
					goto IL_00AC;
				case 7:
					goto IL_0109;
				case 8:
					goto IL_0217;
				case 9:
					goto IL_0109;
				case 10:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					num2 = 18;
					continue;
				case 11:
					num2 = 6;
					continue;
				case 12:
					goto IL_01FC;
				case 13:
					goto IL_0109;
				case 14:
					if (text2 != null)
					{
						num2 = 25;
						continue;
					}
					goto IL_01FC;
				case 15:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0256;
					default:
					{
						if (false)
						{
						}
						string localName;
						if (!(localName == RecordTableEnumerator.b("主渽㈿", num)))
						{
							num2 = 21;
							continue;
						}
						font = spr\u1F16.ᜀ(A_0, A_1, A_2);
						num2 = 26;
						continue;
					}
					}
					break;
				case 16:
					num2 = 15;
					continue;
				case 17:
					goto IL_0104;
				case 18:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 5;
						continue;
					}
					A_0.Skip();
					num2 = 9;
					continue;
				case 19:
					goto IL_0109;
				case 20:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 16;
						continue;
					}
					goto IL_00AC;
				}
				case 21:
					num2 = 4;
					continue;
				case 22:
					goto IL_0290;
				case 23:
					goto IL_00A7;
				case 24:
					if (text2.Length == 0)
					{
						num2 = 12;
						continue;
					}
					goto IL_033C;
				case 25:
					num2 = 24;
					continue;
				case 26:
					goto IL_0109;
				}
				if (A_0 == null)
				{
					num2 = 23;
					continue;
				}
				num2 = 0;
				continue;
				IL_00AC:
				A_0.Skip();
				num2 = 7;
				continue;
				IL_0109:
				num2 = 10;
				continue;
				IL_01FC:
				text2 = RecordTableEnumerator.b("㘻", num);
				num2 = 8;
				continue;
				IL_0256:
				A_0.Read();
				text2 = null;
				font = null;
				num2 = 13;
			}
			IL_00A7:
			throw new ArgumentNullException(RecordTableEnumerator.b("主嬽ℿ♁⅃㑅", num));
			IL_0104:
			throw new XmlException(RecordTableEnumerator.b("椻倽┿㩁㑃⍅⭇㹉⥋⩍灏⩑㥓㩕硗⹙㵛㥝也", num));
			IL_0217:
			goto IL_033C;
			IL_0290:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠻嬽㠿㙁Ճ㑅ⵇ⭉", num));
			IL_033C:
			A_1.ᜁ(text2, font);
			A_0.Read();
			return;
		}
		}
	}

	// Token: 0x06003365 RID: 13157 RVA: 0x001DABC8 File Offset: 0x001D9BC8
	private static XlsFont ᜀ(XmlReader A_0, RichTextString A_1, spr\u2306 A_2)
	{
		int num = 11;
		int num2 = 36;
		XlsFont xlsFont;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 30;
				continue;
			case 1:
				goto IL_02BC;
			case 2:
				num2 = 18;
				continue;
			case 3:
				goto IL_037E;
			case 4:
				xlsFont.IsItalic = XmlConvert.ToBoolean(A_0.Value);
				num2 = 19;
				continue;
			case 5:
				goto IL_00E1;
			case 6:
				xlsFont.IsBold = XmlConvert.ToBoolean(A_0.Value);
				num2 = 37;
				continue;
			case 7:
				goto IL_0213;
			case 8:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⡀", num)))
				{
					num2 = 4;
					continue;
				}
				goto IL_0248;
			case 9:
				xlsFont.Underline = FontUnderlineType.Double;
				num2 = 29;
				continue;
			case 10:
				A_0.Read();
				num2 = 1;
				continue;
			case 11:
				xlsFont.IsStrikethrough = A_0.Value != RecordTableEnumerator.b("⽀ⱂᙄ㍆㭈≊♌⩎", num);
				num2 = 3;
				continue;
			case 12:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_0213;
			}
			case 13:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㉀㥂", num)))
				{
					num2 = 34;
					continue;
				}
				goto IL_02E4;
			case 14:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 20;
					continue;
				}
				A_0.Skip();
				num2 = 16;
				continue;
			case 15:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㉀㝂㝄⹆≈⹊", num)))
				{
					num2 = 11;
					continue;
				}
				goto IL_037E;
			case 16:
				goto IL_02BC;
			case 17:
				goto IL_02BC;
			case 18:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("ⵀ≂ㅄ⹆❈", num)))
				{
					num2 = 0;
					continue;
				}
				num2 = 32;
				continue;
			}
			case 19:
				goto IL_0248;
			case 20:
				num2 = 12;
				continue;
			case 21:
				goto IL_02DF;
			case 22:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㑀", num)))
				{
					num2 = 35;
					continue;
				}
				goto IL_011A;
			case 23:
				goto IL_02BC;
			case 24:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 21;
					continue;
				}
				num2 = 14;
				continue;
			case 25:
				goto IL_03B2;
			case 26:
				if (!A_0.IsEmptyElement)
				{
					num2 = 10;
					continue;
				}
				goto IL_059E;
			case 27:
				goto IL_011A;
			case 28:
				goto IL_02BC;
			case 29:
				if (true)
				{
				}
				goto IL_011A;
			case 30:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("㉀ⱂ⥄⹆ⵈ\u0d4a\u244c⍎㵐", num)))
				{
					num2 = 33;
					continue;
				}
				spr\u1AA0.ᜀ(A_0, A_2, xlsFont.OColor);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_049A;
				default:
					if (false)
					{
					}
					num2 = 17;
					continue;
				}
				break;
			}
			case 31:
				if (A_0.Value == RecordTableEnumerator.b("╀⅂⥄", num))
				{
					num2 = 9;
					continue;
				}
				goto IL_011A;
			case 32:
				goto IL_049A;
			case 33:
				num2 = 7;
				continue;
			case 34:
				xlsFont.Size = (double)int.Parse(A_0.Value) / 100.0;
				num2 = 40;
				continue;
			case 35:
				num2 = 43;
				continue;
			case 37:
				goto IL_032C;
			case 38:
				goto IL_0544;
			case 39:
				xlsFont.FontName = A_0.Value;
				A_0.MoveToElement();
				num2 = 25;
				continue;
			case 40:
				goto IL_02E4;
			case 41:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⍀", num)))
				{
					num2 = 6;
					continue;
				}
				goto IL_032C;
			case 42:
			{
				if (A_1 == null)
				{
					num2 = 38;
					continue;
				}
				XlsWorkbook xlsWorkbook = A_1.Workbook;
				xlsFont = (XlsFont)xlsWorkbook.CreateFont(xlsWorkbook.InnerFonts[0], false);
				num2 = 41;
				continue;
			}
			case 43:
				if (A_0.Value == RecordTableEnumerator.b("㉀ⵂ≄", num))
				{
					num2 = 44;
					continue;
				}
				num2 = 31;
				continue;
			case 44:
				xlsFont.Underline = FontUnderlineType.Single;
				num2 = 27;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			num2 = 42;
			continue;
			IL_011A:
			A_0.MoveToElement();
			num2 = 26;
			continue;
			IL_0213:
			A_0.Skip();
			num2 = 23;
			continue;
			IL_0248:
			num2 = 15;
			continue;
			IL_02BC:
			num2 = 24;
			continue;
			IL_02E4:
			num2 = 22;
			continue;
			IL_032C:
			num2 = 8;
			continue;
			IL_037E:
			num2 = 13;
			continue;
			IL_03B2:
			A_0.Skip();
			num2 = 28;
			continue;
			IL_049A:
			if (!A_0.MoveToAttribute(RecordTableEnumerator.b("㕀㩂㕄≆⽈⩊⹌⩎", num)))
			{
				goto IL_03B2;
			}
			num2 = 39;
		}
		IL_00E1:
		throw new ArgumentNullException(RecordTableEnumerator.b("㍀♂⑄⍆ⱈ㥊", num));
		IL_02DF:
		goto IL_059E;
		IL_0544:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕀♂㵄㍆ࡈ㥊⡌⹎", num));
		IL_059E:
		A_0.Skip();
		return xlsFont;
	}

	// Token: 0x06003366 RID: 13158 RVA: 0x001DB17C File Offset: 0x001DA17C
	private static void ᜀ(XmlReader A_0, XlsShapeLineFormat A_1, bool A_2, spr\u2306 A_3)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 19;
			for (;;)
			{
				bool flag;
				switch (num2)
				{
				case 0:
					num2 = 17;
					continue;
				case 1:
					A_1.DashStyle = ShapeDashLineStyleType.Solid;
					num2 = 39;
					continue;
				case 2:
					num2 = 29;
					continue;
				case 3:
					num2 = 21;
					continue;
				case 4:
					if (A_1 == null)
					{
						num2 = 18;
						continue;
					}
					num2 = 40;
					continue;
				case 5:
					num2 = 33;
					continue;
				case 6:
					num2 = 15;
					continue;
				case 7:
					if (flag)
					{
						num2 = 1;
						continue;
					}
					goto IL_05A3;
				case 8:
				{
					int num3 = (int)Math.Round((double)int.Parse(A_0.Value) / 12700.0);
					A_1.Weight = (double)num3;
					num2 = 42;
					continue;
				}
				case 9:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㙀", num)))
					{
						num2 = 8;
						continue;
					}
					goto IL_0277;
				case 10:
					goto IL_00EE;
				case 11:
					goto IL_0393;
				case 12:
					goto IL_0393;
				case 13:
				{
					bool isEmptyElement;
					if (!isEmptyElement)
					{
						num2 = 31;
						continue;
					}
					flag = true;
					goto IL_0213;
				}
				case 14:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("≀⹂㕄⍆", num)))
					{
						num2 = 36;
						continue;
					}
					goto IL_036E;
				case 15:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("ㅀ≂ㅄ㍆\u0f48≊⅌⍎", num)))
					{
						num2 = 38;
						continue;
					}
					A_0.Skip();
					num2 = 26;
					continue;
				}
				case 16:
					goto IL_01EE;
				case 17:
					goto IL_0583;
				case 18:
					goto IL_056D;
				case 20:
					goto IL_0393;
				case 21:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("㍀ⱂい⥆ⵈ", num)))
					{
						num2 = 2;
						continue;
					}
					A_1.IsRound = true;
					A_0.Skip();
					num2 = 20;
					continue;
				}
				case 22:
					goto IL_0393;
				case 23:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 43;
						continue;
					}
					A_0.Skip();
					num2 = 12;
					continue;
				case 24:
					goto IL_036E;
				case 25:
				{
					string localName;
					if (localName == RecordTableEnumerator.b("ㅀㅂ㙄㍆\u0d48⩊㹌❎", num))
					{
						spr\u1AA0.ᜄ(A_0);
						num2 = 28;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0213;
					default:
						if (false)
						{
						}
						num2 = 6;
						continue;
					}
					break;
				}
				case 26:
					goto IL_0393;
				case 27:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 0;
						continue;
					}
					num2 = 23;
					continue;
				case 28:
					goto IL_0393;
				case 29:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("㉀ⱂ⥄⹆ⵈ\u0d4a\u244c⍎㵐", num)))
					{
						num2 = 41;
						continue;
					}
					OColor ocolor = new OColor(ExcelColors.Black);
					spr\u1AA0.ᜀ(A_0, A_3, ocolor);
					A_1.ForeColor = ocolor.ᜁ(A_1.Workbook);
					flag = true;
					num2 = 11;
					continue;
				}
				case 30:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0481;
				}
				case 31:
					A_0.Read();
					num2 = 22;
					continue;
				case 32:
					goto IL_0481;
				case 33:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("⽀ⱂ\u0344⹆╈❊", num)))
					{
						num2 = 3;
						continue;
					}
					A_1.Weight = 0.0;
					A_0.Read();
					num2 = 37;
					continue;
				}
				case 34:
					goto IL_0583;
				case 35:
					goto IL_0393;
				case 36:
				{
					XLSXShapeLineStyle xlsxshapeLineStyle = (XLSXShapeLineStyle)Enum.Parse(typeof(XLSXShapeLineStyle), A_0.Value, false);
					A_1.Style = (ShapeLineStyleType)xlsxshapeLineStyle;
					num2 = 24;
					continue;
				}
				case 37:
					goto IL_0393;
				case 38:
					num2 = 32;
					continue;
				case 39:
					goto IL_02D1;
				case 40:
				{
					if (A_0.LocalName != RecordTableEnumerator.b("ⵀⵂ", num))
					{
						num2 = 16;
						continue;
					}
					bool isEmptyElement = A_0.IsEmptyElement;
					if (true)
					{
					}
					num2 = 9;
					continue;
				}
				case 41:
					num2 = 25;
					continue;
				case 42:
					goto IL_0277;
				case 43:
					num2 = 30;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 10;
					continue;
				}
				num2 = 4;
				continue;
				IL_0213:
				num2 = 34;
				continue;
				IL_0277:
				num2 = 14;
				continue;
				IL_036E:
				flag = false;
				num2 = 13;
				continue;
				IL_0393:
				num2 = 27;
				continue;
				IL_0481:
				A_0.Skip();
				num2 = 35;
				continue;
				IL_0583:
				num2 = 7;
			}
			IL_00EE:
			throw new ArgumentNullException(RecordTableEnumerator.b("㍀♂⑄⍆ⱈ㥊", num));
			IL_01EE:
			throw new XmlException(RecordTableEnumerator.b("ᑀⵂ⁄㽆㥈⹊⹌㭎㑐㝒畔⽖㑘㝚絜⭞`Ѣ", num));
			IL_02D1:
			goto IL_05A3;
			IL_056D:
			throw new ArgumentNullException(RecordTableEnumerator.b("⍀ⱂ㝄⍆ⱈ㥊", num));
			IL_05A3:
			A_0.Read();
			return;
		}
		}
	}
}
