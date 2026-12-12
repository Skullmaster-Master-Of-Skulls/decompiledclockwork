using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x02000300 RID: 768
internal class sprᴙ : spr\u1A78
{
	// Token: 0x06002F70 RID: 12144 RVA: 0x001A9A78 File Offset: 0x001A8A78
	public override void ᜀ(XmlWriter A_0, XlsShape A_1, sprᡟ A_2, RelationsCollection A_3)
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
				XlsWorksheet xlsWorksheet;
				XlsTextBoxShape xlsTextBoxShape;
				sprវ sprវ;
				string text2;
				switch (num2)
				{
				case 0:
					A_0.WriteElementString(RecordTableEnumerator.b("╅⑇⍉⥋⁍\u244fᙑ㕓≕㥗", num), text, string.Empty);
					num2 = 5;
					continue;
				case 1:
					goto IL_01F7;
				case 2:
					goto IL_02C6;
				case 3:
					goto IL_00F1;
				case 4:
					if (xlsWorksheet != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_0335;
				case 5:
					goto IL_0252;
				case 6:
					num2 = 16;
					continue;
				case 7:
					goto IL_007C;
				case 8:
					if (xlsTextBoxShape == null)
					{
						num2 = 2;
						continue;
					}
					sprវ = A_2.ᜋ();
					num2 = 12;
					continue;
				case 9:
					text2 = RecordTableEnumerator.b("⹅㱇㹉㱋瑍罏絑❓㕕し㽙ㅛ㽝\u135f䱡\u0b63ᙥ൧ѩᑫ\u036dᱯᑱ\u1b73ѵᕷ᭹ࡻൽ깿\ued81\uf683\ue185ꞇ\uee89ﺋ\uef8d\ue78fﮑ望\uf195\uf597\uf699뎛겝邟銡銣覥\udba7\udaa9\udeab쮭톯횱잳\udeb5\uddb7\udfb9좻諾늿ꏁ돃꿅ꛇ귉", num);
					goto IL_01FC;
				case 10:
					A_0.WriteStartElement(RecordTableEnumerator.b("㉅㽇╉ཋ⭍㱏㹑ᕓ㡕㭗㉙㍛ⱝ", num), text);
					A_0.WriteAttributeString(RecordTableEnumerator.b("⍅ⱇ⍉㡋ཌྷ⍏", num), spr\u1A78.ᜀ(A_1));
					num2 = 3;
					continue;
				case 12:
					if (A_1.ParentShapes.Worksheet == null)
					{
						num2 = 6;
						continue;
					}
					num2 = 9;
					continue;
				case 13:
					if (A_2 == null)
					{
						num2 = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_021B;
					default:
						if (false)
						{
						}
						xlsTextBoxShape = A_1 as XlsTextBoxShape;
						num2 = 8;
						continue;
					}
					break;
				case 14:
					goto IL_00F1;
				case 15:
					if (xlsWorksheet != null)
					{
						goto IL_021B;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("㑅ⵇ♉Ὃ❍⩏㝑ᕓ㡕㭗㉙㍛ⱝ", num), text);
					num2 = 14;
					continue;
				case 16:
					text2 = RecordTableEnumerator.b("⹅㱇㹉㱋瑍罏絑❓㕕し㽙ㅛ㽝\u135f䱡\u0b63ᙥ൧ѩᑫ\u036dᱯᑱ\u1b73ѵᕷ᭹ࡻൽ깿\ued81\uf683\ue185ꞇ\uee89ﺋ\uef8d\ue78fﮑ望\uf195\uf597\uf699뎛겝邟銡銣覥쮧슩춫\udcad쒯\uf6b1욳ힵ쾷펹튻\ud9bd", num);
					goto IL_01FC;
				}
				if (A_0 == null)
				{
					num2 = 7;
					continue;
				}
				num2 = 13;
				continue;
				IL_00F1:
				base.ᜁ(A_0, RecordTableEnumerator.b("⁅㩇╉⅋", num), A_1.LeftColumn, A_1.LeftColumnOffset, A_1.TopRow, A_1.TopRowOffset, xlsWorksheet, text);
				base.ᜁ(A_0, RecordTableEnumerator.b("㉅❇", num), A_1.RightColumn, A_1.RightColumnOffset, A_1.BottomRow, A_1.BottomRowOffset, xlsWorksheet, text);
				A_0.WriteStartElement(RecordTableEnumerator.b("㕅㡇", num), text);
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("⁅ч╉⽋╍⍏\u0651ㅓ⹕ⱗ", num), xlsTextBoxShape.IsTextLocked, true);
				this.ᜀ(A_0, xlsTextBoxShape, A_2, text);
				this.ᜀ(A_0, xlsTextBoxShape, sprវ, A_2.ᜇ(), text);
				sprᴙ.ᜀ(A_0, text, xlsTextBoxShape);
				A_0.WriteEndElement();
				if (true)
				{
				}
				num2 = 4;
				continue;
				IL_01FC:
				text = text2;
				xlsWorksheet = A_1.Worksheet as XlsWorksheet;
				num2 = 15;
				continue;
				IL_021B:
				num2 = 10;
			}
			IL_007C:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅅ㩇⍉㡋⭍≏", num));
			IL_01F7:
			throw new ArgumentNullException(RecordTableEnumerator.b("⹅❇♉⡋⭍≏", num));
			IL_0252:
			goto IL_0335;
			IL_02C6:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㉅ⵇ㉉㡋\u0c4d㽏⩑", num));
			IL_0335:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06002F71 RID: 12145 RVA: 0x001A9DC0 File Offset: 0x001A8DC0
	private new void ᜀ(XmlWriter A_0, XlsTextBoxShape A_1, sprវ A_2, RelationsCollection A_3, string A_4)
	{
		int num = 7;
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
				goto IL_00A1;
			case 2:
				goto IL_008B;
			case 3:
				goto IL_0046;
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
			}
		}
		IL_0046:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨼䴾⡀㝂⁄㕆", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤼娾㥀㝂\u0744⡆ㅈ", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("丼伾ᅀㅂ", num), A_4);
		Rectangle coordinates = A_1.Coordinates2007;
		spr\u1A78.ᜀ(A_0, RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㑚ⵜ㩞འ᭢ࡤ୦ཨѪὬɮၰݲٴ奶ᙸॺ\u1a7c偾\ue580\uf182\ue484\uf086\ue088\ue58a\uea8c\ue28e\ufd90벒ꞔꞖꦘ궚늜\uf29e삠쪢쮤", num), RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㑚ⵜ㩞འ᭢ࡤ୦ཨѪὬɮၰݲٴ奶ᙸॺ\u1a7c偾\ue580\uf182\ue484\uf086\ue088\ue58a\uea8c\ue28e\ufd90벒ꞔꞖꦘ궚늜\uf29e삠쪢쮤", num), coordinates.X, coordinates.Y, coordinates.Width, coordinates.Height, A_1);
		base.ᜀ(A_0);
		base.ᜀ(A_0, A_1, A_2, A_3);
		A_0.WriteEndElement();
	}

	// Token: 0x06002F72 RID: 12146 RVA: 0x001A9EE4 File Offset: 0x001A8EE4
	private new void ᜀ(XmlWriter A_0, XlsTextBoxShape A_1, sprᡟ A_2, string A_3)
	{
		int num = 1;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_003E;
			case 1:
				if (A_1 == null)
				{
					if (true)
					{
					}
					num2 = 3;
					continue;
				}
				goto IL_00A1;
			case 3:
				goto IL_008B;
			}
			if (A_0 == null)
			{
				num2 = 0;
			}
			else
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
					num2 = 1;
					break;
				}
			}
		}
		IL_003E:
		throw new ArgumentNullException(RecordTableEnumerator.b("䀶䬸刺䤼娾㍀", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("䌶尸䌺䤼紾⹀㭂", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("夶伸栺䴼漾㍀", num), A_3);
		base.ᜀ(A_0, A_1, A_2, A_3);
		A_0.WriteStartElement(RecordTableEnumerator.b("吶眸䴺渼伾ᅀㅂ", num), A_3);
		A_0.WriteAttributeString(RecordTableEnumerator.b("䌶䄸示刼䜾", num), RecordTableEnumerator.b("ض", num));
		A_0.WriteEndElement();
		A_0.WriteEndElement();
	}

	// Token: 0x06002F73 RID: 12147 RVA: 0x001A9FF8 File Offset: 0x001A8FF8
	public new static void ᜀ(XmlWriter A_0, string A_1, TextBoxShapeBase A_2)
	{
		int num = 0;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_0083;
			case 2:
				if (A_2 == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_00A1;
			case 3:
				goto IL_003E;
			}
			if (A_0 == null)
			{
				num2 = 3;
			}
			else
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
					num2 = 2;
					break;
				}
			}
		}
		IL_003E:
		throw new ArgumentNullException(RecordTableEnumerator.b("䄵䨷匹䠻嬽㈿", num));
		IL_0083:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䈵崷䈹䠻簽⼿㩁", num));
		IL_00A1:
		RichTextString richTextString = (RichTextString)A_2.RichText;
		A_0.WriteStartElement(RecordTableEnumerator.b("䈵䀷砹医娽㤿", num), A_1);
		sprᴙ.ᜁ(A_0, richTextString, A_2);
		sprᴙ.ᜀ(A_0, richTextString);
		sprᴙ.ᜀ(A_0, richTextString, A_2);
		A_0.WriteEndElement();
	}

	// Token: 0x06002F74 RID: 12148 RVA: 0x001AA0E4 File Offset: 0x001A90E4
	private new static void ᜁ(XmlWriter A_0, RichTextString A_1, TextBoxShapeBase A_2)
	{
		int num = 8;
		int num2 = 4;
		for (;;)
		{
			Dictionary<string, string> unknownBodyProperties;
			switch (num2)
			{
			case 0:
				goto IL_009C;
			case 1:
			{
				Dictionary<string, string>.Enumerator enumerator = unknownBodyProperties.GetEnumerator();
				num2 = 7;
				continue;
			}
			case 2:
				if (unknownBodyProperties.Count > 0)
				{
					num2 = 1;
					continue;
				}
				goto IL_01B6;
			case 3:
				num2 = 2;
				continue;
			case 5:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				goto IL_015B;
			case 6:
				if (unknownBodyProperties != null)
				{
					num2 = 3;
					continue;
				}
				goto IL_01B6;
			case 7:
				try
				{
					num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 1:
							num2 = 2;
							continue;
						case 2:
							goto IL_014B;
						case 4:
						{
							Dictionary<string, string>.Enumerator enumerator;
							if (!enumerator.MoveNext())
							{
								num2 = 1;
								continue;
							}
							if (true)
							{
							}
							KeyValuePair<string, string> keyValuePair = enumerator.Current;
							A_0.WriteAttributeString(keyValuePair.Key, keyValuePair.Value);
							num2 = 3;
							continue;
						}
						}
						IL_0109:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num2 = 4;
							continue;
						}
						goto IL_0109;
					}
					IL_014B:
					goto IL_01B6;
				}
				finally
				{
					Dictionary<string, string>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				goto IL_015B;
			case 8:
				goto IL_0048;
			}
			if (A_0 == null)
			{
				num2 = 8;
				continue;
			}
			num2 = 5;
			continue;
			IL_015B:
			A_0.WriteStartElement(RecordTableEnumerator.b("尽⼿♁㵃ᙅ㩇", num), RecordTableEnumerator.b("嘽㐿㙁㑃籅杇敉㽋ⵍ㡏㝑㥓㝕⭗瑙㍛⹝՟ౡᱣ\u0b65ѧ౩\u036bᱭᵯ፱sյ噷ᕹ\u0e7b\u197d꽿\ue681\uf683\ue785ﾇ\ue389\ue28b\ue98dﶏﺑ뮓꒕ꢗꪙꪛ놝춟쎡춣좥", num));
			unknownBodyProperties = A_2.UnknownBodyProperties;
			num2 = 6;
		}
		IL_0048:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤽㈿⭁ぃ⍅㩇", num));
		IL_009C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨽┿㩁ぃ\u0745㩇⽉ⵋ", num));
		IL_01B6:
		sprᴙ.ᜀ(A_0, A_2);
		sprᴙ.ᜁ(A_0, A_2);
		A_0.WriteEndElement();
	}

	// Token: 0x06002F75 RID: 12149 RVA: 0x001AA2CC File Offset: 0x001A92CC
	private new static void ᜁ(XmlWriter A_0, TextBoxShapeBase A_1)
	{
		int num = 19;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				return;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					A_0.WriteAttributeString(RecordTableEnumerator.b("⡈╊⹌❎㹐⅒", num), ((XLSXCommentVAlign)A_1.VAlignment).ToString());
					num2 = 1;
					continue;
				}
				break;
			}
			if (true)
			{
			}
			if (A_1.VAlignment == CommentVAlignType.Top)
			{
				break;
			}
			num2 = 2;
		}
	}

	// Token: 0x06002F76 RID: 12150 RVA: 0x001AA370 File Offset: 0x001A9370
	private new static void ᜀ(XmlWriter A_0, TextBoxShapeBase A_1)
	{
		int num = 12;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				return;
			case 2:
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
					A_0.WriteAttributeString(RecordTableEnumerator.b("㑁⅃㑅㱇", num), ((XLSXTextRotation)A_1.TextRotation).ToString());
					num2 = 1;
					continue;
				}
				break;
			}
			if (A_1.TextRotation == TextRotationType.LeftToRight)
			{
				break;
			}
			num2 = 2;
		}
	}

	// Token: 0x06002F77 RID: 12151 RVA: 0x001AA410 File Offset: 0x001A9410
	private new static void ᜀ(XmlWriter A_0, RichTextString A_1)
	{
		int num = 6;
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
				goto IL_00A1;
			case 2:
				goto IL_008B;
			case 3:
				goto IL_0046;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 3;
			}
			else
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
					num2 = 0;
					break;
				}
			}
		}
		IL_0046:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬻䰽⤿㙁⅃㑅", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠻嬽㠿㙁Ճ㑅ⵇ⭉", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("倻䴽㐿ᅁぃ㽅⑇⽉", num), RecordTableEnumerator.b("吻䨽㐿㉁繃楅杇㥉⽋♍㕏㽑㕓╕癗㕙ⱛ㭝\u0e5f\u1a61\u0963\u0a65\u0e67թṫ\u036dᅯٱݳ塵\u1777ࡹ᭻兽\ue47f\uf081\ue583\uf185\ue187\ue489\ueb8b\ue38dﲏ붑ꚓꚕꢗ겙뎛\uf39d솟쮡쪣", num));
		A_0.WriteEndElement();
	}

	// Token: 0x06002F78 RID: 12152 RVA: 0x001AA4E8 File Offset: 0x001A94E8
	private new static void ᜀ(XmlWriter A_0, RichTextString A_1, TextBoxShapeBase A_2)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			for (;;)
			{
				IFont font;
				XlsWorkbook xlsWorkbook;
				string text;
				spr\u223A spr_u223A;
				int num3;
				int num4;
				int num5;
				int num7;
				XlsFontsCollection innerFonts;
				int num8;
				switch (num2)
				{
				case 0:
					sprᴙ.ᜀ(A_0, font, RecordTableEnumerator.b("䴾ᅀㅂ", num), xlsWorkbook, text, A_2);
					num2 = 2;
					continue;
				case 1:
					num2 = 4;
					continue;
				case 2:
					goto IL_0386;
				case 3:
					num2 = 23;
					continue;
				case 4:
					if (spr_u223A.ᜄ(0) != 0)
					{
						num2 = 13;
						continue;
					}
					goto IL_02C3;
				case 5:
					if (true)
					{
					}
					if (num3 == num4 - 1)
					{
						num2 = 17;
						continue;
					}
					num2 = 22;
					continue;
				case 6:
					if (num3 >= num4)
					{
						num2 = 15;
						continue;
					}
					num5 = spr_u223A.ᜃ(num3);
					num2 = 5;
					continue;
				case 8:
					goto IL_0260;
				case 9:
					if (num4 == 0)
					{
						num2 = 16;
						continue;
					}
					goto IL_03BC;
				case 10:
					goto IL_0107;
				case 11:
					goto IL_0099;
				case 12:
					goto IL_02C3;
				case 13:
				{
					spr_u223A = spr_u223A.ᜍ();
					int num6 = A_1.DefaultFontIndex;
					num2 = 24;
					continue;
				}
				case 14:
					num7 = text.Length;
					goto IL_0197;
				case 15:
					font = innerFonts[0];
					num2 = 9;
					continue;
				case 16:
					num2 = 20;
					continue;
				case 17:
					num2 = 14;
					continue;
				case 18:
					goto IL_0260;
				case 19:
					if (A_1 == null)
					{
						num2 = 10;
						continue;
					}
					spr_u223A = A_1.TextObject;
					num8 = 0;
					xlsWorkbook = A_1.Workbook;
					innerFonts = xlsWorkbook.InnerFonts;
					num2 = 21;
					continue;
				case 20:
					if (text != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_03BC;
				case 21:
					if (spr_u223A.ᜆ() > 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_02C3;
				case 22:
					num7 = spr_u223A.ᜄ(num3 + 1);
					goto IL_0197;
				case 23:
					if (text.Length <= 0)
					{
						goto IL_03BC;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0386;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				case 24:
				{
					int num6;
					spr_u223A.ᜇ()[0] = ((num6 >= 0) ? num6 : 0);
					num2 = 12;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 11;
					continue;
				}
				num2 = 19;
				continue;
				IL_0197:
				int num9 = num7 - 1;
				font = innerFonts[num5];
				string text2 = text.Substring(num8, num9 - num8 + 1);
				string[] array = text2.Split(new char[] { '\n' });
				sprᴙ.ᜀ(A_0, font, RecordTableEnumerator.b("䴾ᅀㅂ", num), xlsWorkbook, array[0], A_2);
				sprᴙ.ᜀ(A_0, font, RecordTableEnumerator.b("娾⽀❂ᕄ♆㭈⩊Ὄ\u1f4e⍐", num), xlsWorkbook);
				num8 = num9 + 1;
				num3++;
				num2 = 18;
				continue;
				IL_0260:
				num2 = 6;
				continue;
				IL_02C3:
				text = spr_u223A.ᜏ();
				num4 = spr_u223A.ᜆ();
				A_0.WriteStartElement(RecordTableEnumerator.b("伾", num), RecordTableEnumerator.b("圾㕀㝂㕄絆晈摊㹌ⱎ㥐㙒㡔㙖⩘畚㉜⽞Ѡ\u0d62ᵤ੦ը൪ɬᵮᱰቲŴѶ坸ᑺ\u0f7c\u187e꺀\ue782\uf784\ue686ﺈ\ue28a\ue38c\ue88eﲐﾒ몔ꖖꦘꮚꮜ낞철슢첤즦", num));
				sprᴙ.ᜀ(A_0, xlsWorkbook, A_2);
				num3 = 0;
				num2 = 8;
			}
			IL_0099:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠾㍀⩂ㅄ≆㭈", num));
			IL_0107:
			throw new ArgumentNullException(RecordTableEnumerator.b("䬾⑀㭂ㅄن㭈⹊ⱌ", num));
			IL_0386:
			IL_03BC:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x06002F79 RID: 12153 RVA: 0x001AA8B8 File Offset: 0x001A98B8
	private new static void ᜀ(XmlWriter A_0, IWorkbook A_1, TextBoxShapeBase A_2)
	{
		int num = 0;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_2 == null)
				{
					num2 = 5;
					continue;
				}
				goto IL_00D8;
			case 1:
				goto IL_006A;
			case 2:
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 0;
				continue;
			case 3:
				if (true)
				{
				}
				break;
			case 4:
				goto IL_00D6;
			case 5:
				goto IL_007F;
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
				if (A_0 == null)
				{
					num2 = 1;
				}
				else
				{
					num2 = 2;
				}
				break;
			}
		}
		IL_006A:
		throw new ArgumentNullException(RecordTableEnumerator.b("䄵䨷匹䠻嬽㈿", num));
		IL_007F:
		throw new ArgumentNullException(RecordTableEnumerator.b("䈵崷䈹䠻簽⼿㩁", num));
		IL_0081:
		throw new ArgumentNullException(RecordTableEnumerator.b("吵圷唹圻", num));
		IL_00D6:
		goto IL_0081;
		IL_00D8:
		A_0.WriteStartElement(RecordTableEnumerator.b("䘵样䠹", num), RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ṹ\u0e7bώ\uf77f\ueb81\uea83\ue185\ue587\ue689ꎋ벍ꂏꊑꊓ릕\uf597ﮙ\uf59b\uf09d", num));
		XLSXCommentHAlign halignment = (XLSXCommentHAlign)A_2.HAlignment;
		XLSXCommentHAlign xlsxcommentHAlign = XLSXCommentHAlign.l;
		spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("圵吷崹刻", num), halignment.ToString(), xlsxcommentHAlign.ToString());
		A_0.WriteEndElement();
	}

	// Token: 0x06002F7A RID: 12154 RVA: 0x001AA9F8 File Offset: 0x001A99F8
	private new static void ᜀ(XmlWriter A_0, IFont A_1, string A_2, IWorkbook A_3, string A_4, TextBoxShapeBase A_5)
	{
		int num = 11;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				return;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("㍀", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠캢쒤캦잨", num));
					sprᴙ.ᜀ(A_0, A_1, A_2, A_3);
					A_0.WriteStartElement(RecordTableEnumerator.b("㕀", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠캢쒤캦잨", num));
					A_0.WriteString(A_4);
					A_0.WriteEndElement();
					A_0.WriteEndElement();
					num2 = 1;
					continue;
				}
				break;
			}
			if (true)
			{
			}
			if (A_4.Length <= 0)
			{
				break;
			}
			num2 = 2;
		}
	}

	// Token: 0x06002F7B RID: 12155 RVA: 0x001AAAE0 File Offset: 0x001A9AE0
	public new static void ᜀ(XmlWriter A_0, IFont A_1, string A_2, IWorkbook A_3)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 12;
			for (;;)
			{
				string text;
				int num3;
				string text2;
				string text3;
				switch (num2)
				{
				case 0:
					text = RecordTableEnumerator.b("煀", num);
					goto IL_01C3;
				case 1:
					num3 = 30000;
					num2 = 30;
					continue;
				case 2:
					goto IL_039F;
				case 3:
					goto IL_00CA;
				case 4:
					goto IL_03C4;
				case 5:
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					num2 = 33;
					continue;
				case 6:
					A_0.WriteAttributeString(RecordTableEnumerator.b("⍀≂㙄≆╈≊⍌⩎", num), num3.ToString());
					num2 = 22;
					continue;
				case 7:
					num3 = -25000;
					num2 = 18;
					continue;
				case 8:
					if (num3 != 0)
					{
						num2 = 6;
						continue;
					}
					goto IL_04CB;
				case 9:
					goto IL_0141;
				case 10:
					num2 = 21;
					continue;
				case 11:
					goto IL_0332;
				case 13:
					num2 = 20;
					continue;
				case 14:
					if (!A_1.IsBold)
					{
						num2 = 19;
						continue;
					}
					num2 = 31;
					continue;
				case 15:
					num2 = 23;
					continue;
				case 16:
					text2 = RecordTableEnumerator.b("灀", num);
					goto IL_0478;
				case 17:
					num2 = 32;
					continue;
				case 18:
					goto IL_0326;
				case 19:
					num2 = 0;
					continue;
				case 20:
					text2 = RecordTableEnumerator.b("煀", num);
					goto IL_0478;
				case 21:
					text3 = RecordTableEnumerator.b("╀⅂⥄", num);
					goto IL_03EE;
				case 22:
					goto IL_0476;
				case 23:
					if (A_1.Underline != FontUnderlineType.Single)
					{
						num2 = 10;
						continue;
					}
					num2 = 34;
					continue;
				case 24:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0332;
					default:
						if (false)
						{
						}
						if (!A_1.IsItalic)
						{
							num2 = 13;
							continue;
						}
						num2 = 16;
						continue;
					}
					break;
				case 25:
					if (A_1.IsStrikethrough)
					{
						num2 = 28;
						continue;
					}
					goto IL_016C;
				case 26:
					if (A_1.IsSubscript)
					{
						num2 = 7;
						continue;
					}
					goto IL_0326;
				case 27:
					goto IL_016C;
				case 28:
					A_0.WriteAttributeString(RecordTableEnumerator.b("㉀㝂㝄⹆≈⹊", num), RecordTableEnumerator.b("㉀ⵂ≄ᑆ㵈㥊\u244c\u244e㑐", num));
					num2 = 27;
					continue;
				case 29:
					if (A_1.Underline != FontUnderlineType.None)
					{
						if (true)
						{
						}
						num2 = 15;
						continue;
					}
					goto IL_0141;
				case 30:
					goto IL_0269;
				case 31:
					text = RecordTableEnumerator.b("灀", num);
					goto IL_01C3;
				case 32:
					if (A_2.Length == 0)
					{
						num2 = 4;
						continue;
					}
					A_0.WriteStartElement(A_2, RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠캢쒤캦잨", num));
					A_0.WriteAttributeString(RecordTableEnumerator.b("ⵀ≂⭄⁆", num), CultureInfo.CurrentCulture.Name);
					num2 = 14;
					continue;
				case 33:
					if (A_2 != null)
					{
						num2 = 17;
						continue;
					}
					goto IL_03DA;
				case 34:
					text3 = RecordTableEnumerator.b("㉀ⵂ≄", num);
					goto IL_03EE;
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 5;
				continue;
				IL_0141:
				num3 = 0;
				num2 = 26;
				continue;
				IL_016C:
				int num4 = (int)(A_1.Size * 100.0);
				A_0.WriteAttributeString(RecordTableEnumerator.b("㉀㥂", num), num4.ToString());
				num2 = 29;
				continue;
				IL_01C3:
				string text4 = text;
				num2 = 24;
				continue;
				IL_0269:
				num2 = 8;
				continue;
				IL_0332:
				if (A_1.IsSuperscript)
				{
					num2 = 1;
					continue;
				}
				goto IL_0269;
				IL_0326:
				num2 = 11;
				continue;
				IL_03EE:
				string text5 = text3;
				A_0.WriteAttributeString(RecordTableEnumerator.b("㑀", num), text5);
				num2 = 9;
				continue;
				IL_0478:
				string text6 = text2;
				A_0.WriteAttributeString(RecordTableEnumerator.b("⍀", num), text4);
				A_0.WriteAttributeString(RecordTableEnumerator.b("⡀", num), text6);
				num2 = 25;
			}
			IL_00CA:
			throw new ArgumentNullException(RecordTableEnumerator.b("㙀ㅂⱄ㍆ⱈ㥊", num));
			IL_039F:
			throw new ArgumentNullException(RecordTableEnumerator.b("㕀♂㵄㍆ࡈ㥊⡌⹎", num));
			IL_03C4:
			IL_03DA:
			throw new ArgumentException(RecordTableEnumerator.b("ⱀ≂ⱄ⥆ᵈ⩊⩌Ŏぐ㹒ご", num));
			IL_0476:
			IL_04CB:
			A_0.WriteStartElement(RecordTableEnumerator.b("㉀ⱂ⥄⹆ⵈ\u0d4a\u244c⍎㵐", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠캢쒤캦잨", num));
			spr\u1CFF.ᜀ(A_0, A_1.KnownColor, A_3);
			A_0.WriteEndElement();
			A_0.WriteStartElement(RecordTableEnumerator.b("ⵀ≂ㅄ⹆❈", num), RecordTableEnumerator.b("⥀㝂ㅄ㝆獈摊扌㱎㉐㭒ご㩖㡘⡚獜ぞᅠ٢\u0b64ὦѨݪ୬nͰṲᑴͶ\u0a78啺ቼൾ\ue680겂\ue184\uf586\ue888ﲊ\ue48c\ue18e\uf690ﺒ璉뢖ꮘꮚ궜ꦞ躠캢쒤캦잨", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("㕀㩂㕄≆⽈⩊⹌⩎", num), A_1.FontName);
			A_0.WriteEndElement();
			A_0.WriteEndElement();
			return;
		}
		}
	}
}
