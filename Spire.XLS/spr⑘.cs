using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.XmlReaders.Shapes;

// Token: 0x0200043A RID: 1082
internal class spr\u2458
{
	// Token: 0x0600412C RID: 16684 RVA: 0x00247778 File Offset: 0x00246778
	public void ᜂ(XmlWriter A_0, IListObject A_1)
	{
		int num = 17;
		int num2 = 5;
		for (;;)
		{
			spr\u1C4A spr_u1C4A;
			switch (num2)
			{
			case 0:
				goto IL_0053;
			case 1:
				if (!spr_u1C4A.ᜀ())
				{
					num2 = 2;
					continue;
				}
				goto IL_0058;
			case 2:
				A_0.WriteAttributeString(RecordTableEnumerator.b("⽆ⱈ⩊⥌⩎⍐Œ㩔⁖\u1a58㑚⡜ㅞᕠ", num), RecordTableEnumerator.b("睆", num));
				num2 = 9;
				continue;
			case 3:
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("㍆⡈⥊⅌⩎", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\uf88aﶌﶎ\uf490\uf292\uf194\ue496\uf198ﺚ\uf89c\ueb9e철쾢誤閦馨鮪鮬肮\udcb0튲\udcb4\ud9b6", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("⹆ⵈ", num), A_1.Index.ToString());
				A_0.WriteAttributeString(RecordTableEnumerator.b("⥆⡈♊⡌", num), A_1.Name);
				A_0.WriteAttributeString(RecordTableEnumerator.b("⍆⁈㡊㵌⍎ぐ⩒᭔㙖㑘㹚", num), A_1.DisplayName);
				A_0.WriteAttributeString(RecordTableEnumerator.b("㕆ⱈⵊ", num), A_1.Location.RangeAddressLocal);
				spr_u1C4A = A_1 as spr\u1C4A;
				num2 = 1;
				continue;
			case 4:
				goto IL_010D;
			case 6:
				goto IL_017C;
			case 7:
				spr\u1B7A.ᜀ(A_0, RecordTableEnumerator.b("㍆♈㽊ⱌ⍎≐Œ㩔⁖\u0a58㍚㉜⡞འ", num), false, true);
				num2 = 6;
				continue;
			case 8:
				goto IL_0138;
			case 9:
				goto IL_0058;
			case 10:
				if (!(A_1 as spr\u1C4A).ᜂ())
				{
					num2 = 7;
					continue;
				}
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("㍆♈㽊ⱌ⍎≐Œ㩔⁖\u1a58㑚⡜ㅞᕠ", num), A_1.TotalsRowCount, 0);
				num2 = 8;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num2 = 3;
			continue;
			IL_0058:
			spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("⹆❈㡊⡌㵎═Œ㩔⁖\u0a58㍚㑜㥞ᕠ", num), spr_u1C4A.ᜌ(), 0);
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0259;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				num2 = 10;
				break;
			}
		}
		IL_0053:
		throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
		IL_010D:
		throw new ArgumentNullException(RecordTableEnumerator.b("㍆⡈⥊⅌⩎", num));
		IL_0138:
		IL_017C:
		IL_0259:
		this.ᜁ(A_0, A_1);
		this.ᜀ(A_0, A_1.Columns);
		this.ᜀ(A_0, A_1);
		A_0.WriteEndElement();
	}

	// Token: 0x0600412D RID: 16685 RVA: 0x00247A04 File Offset: 0x00246A04
	private void ᜁ(XmlWriter A_0, IListObject A_1)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 8;
			Stream ᜌ;
			IXLSRange ixlsrange;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (!A_1.DisplayHeaderRow)
					{
						num2 = 5;
						continue;
					}
					spr\u1C4A spr_u1C4A = (spr\u1C4A)A_1;
					ᜌ = spr_u1C4A.ᜌ;
					num2 = 3;
					continue;
				}
				case 1:
				{
					int totalsRowCount;
					if (totalsRowCount > 0)
					{
						num2 = 9;
						continue;
					}
					goto IL_01A0;
				}
				case 2:
					goto IL_0162;
				case 3:
				{
					if (ᜌ != null)
					{
						num2 = 6;
						continue;
					}
					int totalsRowCount = A_1.TotalsRowCount;
					ixlsrange = A_1.Location;
					num2 = 1;
					continue;
				}
				case 4:
					goto IL_0061;
				case 5:
					return;
				case 6:
					goto IL_0105;
				case 7:
					goto IL_0094;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01A0;
					default:
					{
						if (false)
						{
						}
						int totalsRowCount;
						ixlsrange = ixlsrange.Worksheet[ixlsrange.Row, ixlsrange.Column, ixlsrange.LastRow - totalsRowCount, ixlsrange.LastColumn];
						num2 = 2;
						continue;
					}
					}
					break;
				case 10:
					if (true)
					{
					}
					if (A_1 == null)
					{
						num2 = 7;
						continue;
					}
					num2 = 0;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 4;
				}
				else
				{
					num2 = 10;
				}
			}
			IL_0061:
			throw new ArgumentNullException(RecordTableEnumerator.b("㕁㙃⽅㱇⽉㹋", num));
			IL_0094:
			throw new ArgumentNullException(RecordTableEnumerator.b("㙁╃⑅⑇⽉", num));
			IL_0105:
			ᜌ.Position = 0L;
			ShapeParser.WriteNodeFromStream(A_0, ᜌ);
			return;
			IL_0162:
			IL_01A0:
			A_0.WriteStartElement(RecordTableEnumerator.b("⍁ㅃ㉅❇\u0c49╋≍\u244f㝑♓", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("ぁ⅃⁅", num), ixlsrange.RangeAddressLocal);
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x0600412E RID: 16686 RVA: 0x00247BE8 File Offset: 0x00246BE8
	private void ᜀ(XmlWriter A_0, IListObject A_1)
	{
		int num = 4;
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u1C4A spr_u1C4A = (spr\u1C4A)A_1;
				TableBuiltInStyles builtInTableStyle = A_1.BuiltInTableStyle;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (spr_u1C4A.ᜅ() == null)
						{
							num2 = 10;
							continue;
						}
						goto IL_00A5;
					case 1:
						A_0.WriteAttributeString(RecordTableEnumerator.b("吹崻匽┿", num), builtInTableStyle.ToString());
						num2 = 6;
						continue;
					case 2:
						goto IL_012B;
					case 3:
						A_0.WriteAttributeString(RecordTableEnumerator.b("䤹吻儽㜿แ╃㕅㱇\u0949⍋≍╏㽑㩓", num), (spr_u1C4A.ᜁ() ? 1 : 0).ToString());
						num2 = 9;
						continue;
					case 4:
						goto IL_00A5;
					case 5:
						goto IL_0091;
					case 6:
						goto IL_012B;
					case 7:
						return;
					case 8:
						A_0.WriteAttributeString(RecordTableEnumerator.b("䤹吻儽㜿Ł⭃⩅㵇❉≋ᵍ\u244f⁑㵓♕㵗⥙", num), (spr_u1C4A.ᜃ() ? 1 : 0).ToString());
						A_0.WriteEndElement();
						num2 = 7;
						continue;
					case 9:
						A_0.WriteAttributeString(RecordTableEnumerator.b("䤹吻儽㜿၁⭃ㅅᭇ㹉㹋❍⁏㝑❓", num), (spr_u1C4A.ᜇ() ? 1 : 0).ToString());
						if (true)
						{
						}
						num2 = 8;
						continue;
					case 10:
						num2 = 5;
						continue;
					case 11:
						if (builtInTableStyle != TableBuiltInStyles.None)
						{
							num2 = 1;
							continue;
						}
						A_0.WriteAttributeString(RecordTableEnumerator.b("吹崻匽┿", num), spr_u1C4A.ᜅ());
						num2 = 2;
						continue;
					case 12:
						A_0.WriteAttributeString(RecordTableEnumerator.b("䤹吻儽㜿сⵃ㑅㭇㹉ཋ⅍㱏❑㥓㡕", num), (spr_u1C4A.ᜏ() ? 1 : 0).ToString());
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0091;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					}
					break;
					IL_0091:
					if (builtInTableStyle != TableBuiltInStyles.None)
					{
						num2 = 4;
						continue;
					}
					return;
					IL_00A5:
					A_0.WriteStartElement(RecordTableEnumerator.b("丹崻尽ⰿ❁ᝃ㉅ㅇ♉⥋ݍ㹏㑑㭓", num));
					num2 = 11;
					continue;
					IL_012B:
					num2 = 12;
				}
			}
			return;
		}
	}

	// Token: 0x0600412F RID: 16687 RVA: 0x00247E3C File Offset: 0x00246E3C
	private void ᜀ(XmlWriter A_0, IList<IListObjectColumn> A_1)
	{
		int num = 3;
		int num2 = 4;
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
					goto IL_00CC;
				case 1:
					goto IL_00E7;
				case 2:
				{
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("䴸娺弼匾⑀B⩄⭆㱈♊⍌㱎", num));
					int num3 = 0;
					int count = A_1.Count;
					num2 = 7;
					continue;
				}
				case 3:
				{
					int num3;
					int count;
					if (num3 >= count)
					{
						goto IL_00C1;
					}
					IListObjectColumn listObjectColumn = A_1[num3];
					this.ᜀ(A_0, listObjectColumn);
					num3++;
					num2 = 5;
					continue;
				}
				case 5:
					goto IL_00B2;
				case 6:
					goto IL_006A;
				case 7:
					goto IL_00B2;
				}
				if (A_0 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 2;
				continue;
				IL_00B2:
				num2 = 3;
				continue;
			}
			IL_00C1:
			num2 = 0;
		}
		IL_006A:
		throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
		IL_00CC:
		A_0.WriteEndElement();
		return;
		IL_00E7:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("娸吺儼䨾ⱀⵂ㙄", num));
	}

	// Token: 0x06004130 RID: 16688 RVA: 0x00247F6C File Offset: 0x00246F6C
	private void ᜀ(XmlWriter A_0, IListObjectColumn A_1)
	{
		int num = 18;
		int num2 = 2;
		for (;;)
		{
			string calculatedFormula;
			switch (num2)
			{
			case 0:
				goto IL_01A1;
			case 1:
				if (calculatedFormula != null)
				{
					num2 = 7;
					continue;
				}
				goto IL_01D7;
			case 3:
			{
				string text = A_1.TotalsCalculation.ToString();
				text = spr\u1B7A.ᜄ(text);
				A_0.WriteAttributeString(RecordTableEnumerator.b("㱇╉㡋⽍㱏⅑\u0653㥕⽗᱙⥛そ\u035fᙡ\u0d63॥٧", num), text);
				goto IL_008B;
			}
			case 4:
				if (A_1 == null)
				{
					num2 = 8;
					continue;
				}
				A_0.WriteStartElement(RecordTableEnumerator.b("㱇⭉⹋≍㕏ᅑ㭓㩕ⵗ㝙㉛", num));
				A_0.WriteAttributeString(RecordTableEnumerator.b("ⅇ⹉", num), A_1.Id.ToString());
				A_0.WriteAttributeString(RecordTableEnumerator.b("♇⭉⅋⭍", num), A_1.Name);
				spr\u1B7A.ᜁ(A_0, RecordTableEnumerator.b("㱇╉㡋⽍㱏⅑\u0653㥕⽗ᙙ㵛㱝՟\u0e61", num), A_1.TotalsRowLabel, null);
				num2 = 5;
				continue;
			case 5:
				if (A_1.TotalsCalculation != ExcelTotalsCalculation.None)
				{
					num2 = 3;
					continue;
				}
				goto IL_01A1;
			case 6:
				goto IL_018B;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008B;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					A_0.WriteElementString(RecordTableEnumerator.b("⭇⭉⁋ⵍ╏㹑㕓≕㵗㹙Ὓㅝ\u0c5fᝡ\u0963ࡥ\u2e67թṫ\u036dկṱᕳ", num), calculatedFormula);
					num2 = 6;
					continue;
				}
				break;
			case 8:
				goto IL_0145;
			case 9:
				goto IL_004F;
			}
			if (A_0 == null)
			{
				num2 = 9;
				continue;
			}
			num2 = 4;
			continue;
			IL_008B:
			num2 = 0;
			continue;
			IL_01A1:
			calculatedFormula = A_1.CalculatedFormula;
			num2 = 1;
		}
		IL_004F:
		throw new ArgumentNullException(RecordTableEnumerator.b("㽇㡉╋㩍㕏⁑", num));
		IL_0145:
		throw new ArgumentNullException(RecordTableEnumerator.b("⭇╉⁋㭍㵏㱑", num));
		IL_018B:
		IL_01D7:
		A_0.WriteEndElement();
	}
}
