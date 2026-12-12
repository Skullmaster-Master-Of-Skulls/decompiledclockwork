using System;
using System.Drawing;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlReaders.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x0200055B RID: 1371
internal class spr\u1AA7 : ShapeParser
{
	// Token: 0x060052BD RID: 21181 RVA: 0x0033B134 File Offset: 0x0033A134
	public virtual XlsShape ᜀ(XmlReader A_0, ShapeCollectionBase A_1)
	{
		int num = 1;
		int num2 = 2;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				goto IL_0058;
			case 1:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				goto IL_00A1;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006E;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 3:
				goto IL_0081;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			IL_006E:
			num2 = 1;
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("䔶尸娺夼娾㍀", num));
		IL_0081:
		throw new ArgumentNullException(RecordTableEnumerator.b("䜶堸䤺堼儾㕀", num));
		IL_00A1:
		A_0.Skip();
		return new ExcelPicture((spr\u2158)A_1.AppImplementation, A_1);
	}

	// Token: 0x060052BE RID: 21182 RVA: 0x0033B1FC File Offset: 0x0033A1FC
	public virtual bool ᜀ(XmlReader A_0, XlsShape A_1, RelationsCollection A_2, string A_3)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 13;
			for (;;)
			{
				XlsBitmapShape xlsBitmapShape;
				switch (num2)
				{
				case 0:
				{
					int num3;
					xlsBitmapShape.ShapeId = num3;
					num2 = 23;
					continue;
				}
				case 1:
					num2 = 6;
					continue;
				case 2:
					if (A_1 == null)
					{
						num2 = 9;
						continue;
					}
					num2 = 19;
					continue;
				case 3:
				{
					int num3;
					if (num3 == -1)
					{
						num2 = 34;
						continue;
					}
					goto IL_0373;
				}
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0209;
					default:
						goto IL_0246;
					}
					break;
				case 5:
					goto IL_0326;
				case 6:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 21;
						continue;
					}
					goto IL_0326;
				}
				case 7:
				{
					string text = A_0.Value;
					int num3 = this.ᜀ(text);
					num2 = 17;
					continue;
				}
				case 8:
				{
					int num3;
					if (num3 != -1)
					{
						num2 = 0;
						continue;
					}
					goto IL_020B;
				}
				case 9:
					goto IL_0461;
				case 10:
					num2 = 5;
					continue;
				case 11:
					goto IL_0373;
				case 12:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("礹倻圽┿ⱁぃɅ⥇㹉ⵋ", num)))
					{
						num2 = 10;
						continue;
					}
					this.ᜀ(A_0, xlsBitmapShape);
					num2 = 15;
					continue;
				}
				case 14:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("匹堻", num)))
					{
						num2 = 18;
						continue;
					}
					goto IL_0373;
				case 15:
					goto IL_0209;
				case 16:
					goto IL_02F9;
				case 17:
					goto IL_040D;
				case 18:
				{
					string text = A_0.Value;
					num2 = 3;
					continue;
				}
				case 19:
				{
					if (A_0.LocalName != RecordTableEnumerator.b("䤹吻弽〿❁", num))
					{
						num2 = 16;
						continue;
					}
					string text = null;
					int num3 = -1;
					num2 = 29;
					continue;
				}
				case 20:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 4;
						continue;
					}
					num2 = 28;
					continue;
				case 21:
					num2 = 27;
					continue;
				case 22:
					num2 = 12;
					continue;
				case 23:
					goto IL_020B;
				case 24:
					goto IL_0106;
				case 25:
					goto IL_020B;
				case 26:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䤹䠻䰽⼿⥁⅃≅", num)))
					{
						num2 = 35;
						continue;
					}
					xlsBitmapShape.HasBorder = false;
					if (true)
					{
					}
					num2 = 31;
					continue;
				case 27:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("匹儻弽✿❁⁃❅㱇⭉", num)))
					{
						num2 = 22;
						continue;
					}
					string text;
					this.ᜀ(A_0, text, xlsBitmapShape, A_2, A_3);
					num2 = 32;
					continue;
				}
				case 28:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 1;
						continue;
					}
					A_0.Read();
					num2 = 30;
					continue;
				case 29:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䤹䰻圽\u243f", num), RecordTableEnumerator.b("伹主倽稿ㅁ❃⹅ⵇ❉ⵋ㵍絏㽑㵓㕕⩗㕙⽛ㅝ\u065fᙡ䥣եݧݩ噫ŭᙯᑱᵳᕵᵷ䁹፻\u187d\ue67f\ueb81\ue783\ue385", num)))
					{
						num2 = 7;
						continue;
					}
					goto IL_040D;
				case 30:
					goto IL_020B;
				case 31:
					goto IL_0106;
				case 32:
					goto IL_020B;
				case 33:
					goto IL_00CE;
				case 34:
				{
					string text;
					int num3 = this.ᜀ(text);
					num2 = 11;
					continue;
				}
				case 35:
					xlsBitmapShape.HasBorder = true;
					num2 = 24;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 33;
					continue;
				}
				num2 = 2;
				continue;
				IL_0106:
				A_0.Read();
				num2 = 8;
				continue;
				IL_020B:
				num2 = 20;
				continue;
				IL_0209:
				goto IL_020B;
				IL_0326:
				A_0.Skip();
				num2 = 25;
				continue;
				IL_0373:
				xlsBitmapShape = (XlsBitmapShape)A_1.Clone(A_1.Parent, null, null, false);
				xlsBitmapShape.ᜀ(A_1);
				num2 = 26;
				continue;
				IL_040D:
				num2 = 14;
			}
			IL_00CE:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻弽\u243f❁㙃", num));
			IL_0246:
			if (false)
			{
			}
			A_0.Read();
			return true;
			IL_02F9:
			throw new XmlException(RecordTableEnumerator.b("漹刻嬽㠿㉁⅃╅㱇⽉⡋湍⡏㽑㡓癕ⱗ㭙㭛灝", num));
			IL_0461:
			throw new ArgumentNullException(RecordTableEnumerator.b("帹夻堽ℿ㝁⡃㉅ᭇ≉ⵋ㹍㕏", num));
		}
		}
	}

	// Token: 0x060052BF RID: 21183 RVA: 0x0033B6A0 File Offset: 0x0033A6A0
	private int ᜀ(string A_0)
	{
		int num = 2;
		int num3;
		for (;;)
		{
			IL_0025:
			int num2 = A_0.IndexOf(RecordTableEnumerator.b("朷䤹", num));
			num3 = -1;
			for (;;)
			{
				IL_003C:
				int num4 = 0;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						if (num2 >= 0)
						{
							num4 = 2;
							continue;
						}
						return num3;
					case 1:
						return num3;
					case 2:
					{
						string text = A_0.Substring(num2 + 2);
						num4 = 3;
						continue;
					}
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003C;
						default:
						{
							if (false)
							{
							}
							if (true)
							{
							}
							string text;
							if (int.TryParse(text, out num2))
							{
								num4 = 4;
								continue;
							}
							return num3;
						}
						}
						break;
					case 4:
						num3 = num2;
						num4 = 1;
						continue;
					}
					goto IL_0025;
				}
			}
		}
		return num3;
	}

	// Token: 0x060052C0 RID: 21184 RVA: 0x0033B764 File Offset: 0x0033A764
	private void ᜀ(XmlReader A_0, XlsBitmapShape A_1)
	{
		int num = 1;
		int num2 = 18;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0203;
			case 1:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("搶倸䄺堼栾⡀㝂ⵄцⱈ❊⅌㱎", num)))
				{
					num2 = 16;
					continue;
				}
				A_1.IsSizeWithCell = spr\u2316.ᜀ(A_0, true);
				num2 = 27;
				continue;
			}
			case 2:
				goto IL_0226;
			case 3:
				num2 = 13;
				continue;
			case 4:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 2;
					continue;
				}
				num2 = 14;
				continue;
			case 5:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("琶堸嘺堼䴾\u2040", num)))
				{
					num2 = 3;
					continue;
				}
				A_1.IsCamera = true;
				A_0.Read();
				num2 = 28;
				continue;
			}
			case 6:
				num2 = 26;
				continue;
			case 7:
				goto IL_0203;
			case 8:
				goto IL_0203;
			case 9:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("瘶圸堺唼倾㍀", num)))
				{
					num2 = 23;
					continue;
				}
				base.ParseAnchor(A_0, A_1);
				num2 = 19;
				continue;
			}
			case 10:
				num2 = 25;
				continue;
			case 11:
				goto IL_00B6;
			case 12:
				num2 = 1;
				continue;
			case 13:
				goto IL_01F0;
			case 14:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 10;
					continue;
				}
				A_0.Skip();
				num2 = 22;
				continue;
			case 15:
				num2 = 5;
				continue;
			case 16:
				goto IL_02B9;
			case 17:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("猶紸縺", num)))
				{
					num2 = 15;
					continue;
				}
				A_1.IsDDE = true;
				A_0.Read();
				num2 = 24;
				continue;
			}
			case 19:
				goto IL_0203;
			case 20:
				goto IL_02B4;
			case 21:
				if (A_1 == null)
				{
					num2 = 20;
					continue;
				}
				A_0.Read();
				A_1.IsMoveWithCell = true;
				A_1.IsSizeWithCell = true;
				num2 = 0;
				continue;
			case 22:
				goto IL_0203;
			case 23:
				num2 = 17;
				continue;
			case 24:
				goto IL_0203;
			case 25:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 6;
					continue;
				}
				goto IL_01F0;
			}
			case 26:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("稶嘸䴺堼栾⡀㝂ⵄцⱈ❊⅌㱎", num))
				{
					A_1.IsMoveWithCell = spr\u2316.ᜀ(A_0, true);
					if (true)
					{
					}
					num2 = 7;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_02B9;
				default:
					if (false)
					{
					}
					num2 = 12;
					continue;
				}
				break;
			}
			case 27:
				goto IL_0203;
			case 28:
				goto IL_0203;
			}
			if (A_0.LocalName != RecordTableEnumerator.b("琶唸刺堼儾㕀\u0742⑄㍆⡈", num))
			{
				num2 = 11;
				continue;
			}
			num2 = 21;
			continue;
			IL_01F0:
			A_0.Skip();
			num2 = 8;
			continue;
			IL_0203:
			num2 = 4;
			continue;
			IL_02B9:
			num2 = 9;
		}
		IL_00B6:
		throw new XmlException(RecordTableEnumerator.b("戶圸帺䔼伾⑀⁂ㅄ≆ⵈ歊㕌≎㵐獒⅔㡖㉘㹚㍜", num));
		IL_0226:
		A_0.Read();
		return;
		IL_02B4:
		throw new ArgumentNullException(RecordTableEnumerator.b("䐶儸娺䴼娾", num));
	}

	// Token: 0x060052C1 RID: 21185 RVA: 0x0033BB08 File Offset: 0x0033AB08
	private void ᜀ(XmlReader A_0, string A_1, XlsBitmapShape A_2, RelationsCollection A_3, string A_4)
	{
		int num = 13;
		XlsWorksheetBase worksheet;
		Image image;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0242:
			worksheet.HeaderFooterShapes.SetPicture(A_1, image, -1, false);
			num2 = 20;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				num2 = 0;
				break;
			}
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_0218;
			case 2:
				if (A_1 != null)
				{
					num2 = 13;
					continue;
				}
				goto IL_02BA;
			case 3:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("ㅂ⁄⭆⁈⽊", num), RecordTableEnumerator.b("㙂㝄⥆獈㡊⹌❎㑐㹒㑔\u2456瑘㙚㑜㱞፠\u0c62ᙤࡦཨὪ䁬౮ṰṲ佴ᡶὸᵺᑼ᱾\ue480릂\uea84\ue186\uef88\ue28a\uee8c\uea8e", num)))
				{
					num2 = 14;
					continue;
				}
				goto IL_0264;
			case 4:
				if (A_0.LocalName != RecordTableEnumerator.b("⩂⡄♆⹈⹊⥌⹎═㉒", num))
				{
					num2 = 19;
					continue;
				}
				num2 = 3;
				continue;
			case 5:
				goto IL_00BE;
			case 6:
				goto IL_02A4;
			case 7:
				goto IL_02EC;
			case 8:
				goto IL_0177;
			case 9:
				goto IL_0240;
			case 10:
				if (true)
				{
				}
				if (A_4.Length == 0)
				{
					num2 = 6;
					continue;
				}
				num2 = 17;
				continue;
			case 11:
				num2 = 10;
				continue;
			case 12:
				goto IL_00EE;
			case 13:
				num2 = 15;
				continue;
			case 14:
			{
				string value = A_0.Value;
				sprᦨ sprᦨ = A_3[value];
				num2 = 18;
				continue;
			}
			case 15:
				if (A_1.Length == 0)
				{
					num2 = 9;
					continue;
				}
				num2 = 23;
				continue;
			case 16:
				if (A_2 == null)
				{
					num2 = 7;
					continue;
				}
				num2 = 2;
				continue;
			case 17:
				if (A_3 == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 4;
				continue;
			case 18:
			{
				sprᦨ sprᦨ;
				if (sprᦨ == null)
				{
					num2 = 12;
					continue;
				}
				worksheet = A_2.Worksheet;
				string text = sprវ.ᜀ(A_4, sprᦨ.ᜂ());
				image = worksheet.DataHolder.ᜋ().ᜋ(text);
				num2 = 21;
				continue;
			}
			case 19:
				goto IL_0384;
			case 20:
				goto IL_025F;
			case 21:
				if (A_2.ParentShapes is XlsHeaderFooterShapeCollection)
				{
					num2 = 8;
					continue;
				}
				A_2.Picture = image;
				worksheet.InnerShapes.Add(A_2);
				num2 = 22;
				continue;
			case 22:
				goto IL_01F4;
			case 23:
				if (A_4 != null)
				{
					num2 = 11;
					continue;
				}
				goto IL_02F1;
			}
			if (A_0 == null)
			{
				num2 = 5;
			}
			else
			{
				num2 = 16;
			}
		}
		IL_00BE:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⁄♆ⵈ⹊㽌", num));
		IL_00EE:
		throw new XmlException(RecordTableEnumerator.b("B⑄⥆❈⑊㥌潎㝐㩒㭔㍖祘⥚㡜\u2e5eᑠ\u0a62ᝤɦ൨䭪Ὤ੮ᵰቲŴṶᙸᕺ卼", num));
		IL_0177:
		goto IL_0242;
		IL_01F4:
		goto IL_0386;
		IL_0218:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⁄⭆⡈㽊\u244c⁎㽐⁒", num));
		IL_0240:
		goto IL_02BA;
		IL_025F:
		goto IL_0386;
		IL_0264:
		throw new XmlException(RecordTableEnumerator.b("ᑂ㝄⡆❈ⱊ浌㝎㱐㽒畔ㅖ㙘⥚ぜ㹞ᕠ䵢", num));
		IL_02A4:
		goto IL_02F1;
		IL_02BA:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("あⵄ♆㥈⹊\u034c⹎㱐㙒", num));
		IL_02EC:
		throw new ArgumentNullException(RecordTableEnumerator.b("あⵄ♆㥈⹊", num));
		IL_02F1:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㍂⑄㕆ⱈ╊㥌\u064e═㙒㡔ݖ㡘⽚㕜", num));
		IL_0384:
		throw new XmlException(RecordTableEnumerator.b("ᙂ⭄≆ㅈ㭊⡌ⱎ═㙒ㅔ睖⅘㙚ㅜ罞ᕠɢɤ䥦", num));
		IL_0386:
		A_0.Skip();
	}
}
