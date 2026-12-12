using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Xml;
using Spire.CompoundFile.XLS;
using Spire.Xls;
using Spire.Xls.Collections;
using Spire.Xls.Core;
using Spire.Xls.Core.Interfaces;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Parser.Biff_Records.Formula;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Charts;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlReaders.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;
using Spire.Xls.Core.Spreadsheet.XmlSerialization.Charts;

// Token: 0x02000520 RID: 1312
internal class spr\u2306
{
	// Token: 0x06004F78 RID: 20344 RVA: 0x00301718 File Offset: 0x00300718
	internal FormulaUtil ᜀ()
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
		return this.ᜊ;
	}

	// Token: 0x06004F79 RID: 20345 RVA: 0x0030175C File Offset: 0x0030075C
	internal XlsWorksheet ᜁ()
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
		return this.\u1712;
	}

	// Token: 0x06004F7A RID: 20346 RVA: 0x003017A0 File Offset: 0x003007A0
	public spr\u2306(XlsWorkbook A_0)
	{
		int num = 17;
		this.ᜋ = new Dictionary<int, ShapeParser>();
		this.ᜎ = null;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(RecordTableEnumerator.b("╆♈⑊♌", num));
		}
		this.ᜉ = A_0;
		this.ᜊ = new FormulaUtil(this.ᜉ.AppImplementation, this.ᜉ, NumberFormatInfo.InvariantInfo, ',', ';');
		this.ᜋ.Add(202, new spr\u1BEC());
		this.ᜋ.Add(201, new sprᦞ());
		this.ᜋ.Add(75, new spr\u1AA7());
	}

	// Token: 0x06004F7B RID: 20347 RVA: 0x00301854 File Offset: 0x00300854
	public Color ᜎ(string A_0)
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
		return spr\u2306.ᜀ(A_0, this.ᜍ);
	}

	// Token: 0x06004F7C RID: 20348 RVA: 0x0030189C File Offset: 0x0030089C
	public static Color ᜀ(string A_0, Dictionary<string, Color> A_1)
	{
		int num = 18;
		int num2 = 11;
		Color color;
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
					if (A_0 == RecordTableEnumerator.b("⩇ⵉ繋", num))
					{
						num2 = 3;
						continue;
					}
					return color;
				case 1:
					goto IL_00F7;
				case 2:
					goto IL_00BB;
				case 3:
					A_0 = RecordTableEnumerator.b("⑇㹉繋", num);
					color = spr\u2306.ᜀ(A_0, A_1);
					num2 = 1;
					continue;
				case 4:
					if (A_0 == RecordTableEnumerator.b("⩇ⵉ絋", num))
					{
						num2 = 10;
						continue;
					}
					goto IL_007D;
				case 5:
					goto IL_0124;
				case 6:
					num2 = 8;
					continue;
				case 7:
					goto IL_0126;
				case 8:
				{
					if (A_0.Length == 0)
					{
						num2 = 5;
						continue;
					}
					color = spr\u1D39.ᜂ;
					bool flag = A_1.TryGetValue(A_0, out color);
					num2 = 12;
					continue;
				}
				case 9:
				{
					bool flag;
					if (!flag)
					{
						num2 = 7;
						continue;
					}
					return color;
				}
				case 10:
					if (true)
					{
					}
					A_0 = RecordTableEnumerator.b("⑇㹉絋", num);
					color = spr\u2306.ᜀ(A_0, A_1);
					num2 = 2;
					continue;
				case 12:
				{
					bool flag;
					if (!flag)
					{
						num2 = 13;
						continue;
					}
					goto IL_007D;
				}
				case 13:
					num2 = 4;
					continue;
				}
				if (A_0 != null)
				{
					num2 = 6;
					continue;
				}
				goto IL_00C0;
				IL_007D:
				num2 = 9;
				continue;
			}
			IL_0126:
			num2 = 0;
		}
		IL_00BB:
		return color;
		IL_00C0:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⭇╉⁋⅍≏᱑㕓㭕㵗", num));
		IL_00F7:
		return color;
		IL_0124:
		goto IL_00C0;
	}

	// Token: 0x06004F7D RID: 20349 RVA: 0x00301A68 File Offset: 0x00300A68
	public void ᜀ(XmlReader A_0, IDictionary<string, string> A_1, IDictionary<string, string> A_2)
	{
		int num = 3;
		int num2 = 27;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_025D;
			case 1:
				goto IL_021E;
			case 2:
				if (A_2 == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_018B;
			case 3:
				if (A_0.NamespaceURI == RecordTableEnumerator.b("儸伺䤼伾筀求橄㑆⩈⍊⡌≎ぐ⁒答㡖⥘㹚㍜❞ౠར\u0364ࡦ᭨٪౬\u1b6eɰ嵲\u1a74նṸ呺ർṾ\ue280\ue882\ue484\ue086\uec88ꒊ뾌뾎ꆐꖒ몔\uf496\uf698\uf59a\ue99c爵쾠힢袤펦킨\udbaa좬\udcae", num))
				{
					num2 = 15;
					continue;
				}
				goto IL_0405;
			case 4:
				if (A_0.EOF)
				{
					num2 = 19;
					continue;
				}
				A_0.Read();
				num2 = 29;
				continue;
			case 5:
				goto IL_00B1;
			case 6:
				num2 = 14;
				continue;
			case 7:
				num2 = 31;
				continue;
			case 8:
				if (true)
				{
				}
				if (A_0.LocalName == RecordTableEnumerator.b("洸䈺䴼娾㉀", num))
				{
					num2 = 25;
					continue;
				}
				goto IL_0405;
			case 9:
				num2 = 18;
				continue;
			case 10:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("瘸䴺堼䴾㍀⩂⅄≆", num)))
				{
					num2 = 6;
					continue;
				}
				this.ᜀ(A_0, A_2, RecordTableEnumerator.b("椸娺似䬾ཀ≂⡄≆", num), RecordTableEnumerator.b("稸吺匼䬾⑀ⵂㅄፆえ㭊⡌", num));
				num2 = 32;
				continue;
			}
			case 11:
				goto IL_0152;
			case 12:
				goto IL_0353;
			case 13:
				goto IL_039A;
			case 14:
				goto IL_00C1;
			case 15:
				A_0.Read();
				num2 = 21;
				continue;
			case 16:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 28;
					continue;
				}
				num2 = 22;
				continue;
			case 17:
				num2 = 4;
				continue;
			case 18:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("紸帺嬼帾㑀⽂ㅄ", num)))
				{
					num2 = 12;
					continue;
				}
				this.ᜀ(A_0, A_1, RecordTableEnumerator.b("簸䌺䤼娾⽀あⱄ⡆❈", num), RecordTableEnumerator.b("稸吺匼䬾⑀ⵂㅄፆえ㭊⡌", num));
				num2 = 20;
				continue;
			}
			case 19:
				goto IL_0223;
			case 20:
				goto IL_01B2;
			case 21:
				goto IL_0152;
			case 22:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 7;
					continue;
				}
				A_0.Read();
				num2 = 24;
				continue;
			case 23:
				if (A_1 == null)
				{
					num2 = 13;
					continue;
				}
				num2 = 2;
				continue;
			case 24:
				goto IL_0152;
			case 25:
				num2 = 3;
				continue;
			case 26:
				if (A_0.NodeType != XmlNodeType.Element)
				{
					num2 = 17;
					continue;
				}
				goto IL_0223;
			case 28:
				return;
			case 29:
				goto IL_018B;
			case 30:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0353;
				default:
					if (false)
					{
					}
					if (A_0.EOF)
					{
						num2 = 0;
						continue;
					}
					num2 = 8;
					continue;
				}
				break;
			case 31:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 9;
					continue;
				}
				goto IL_00FE;
			}
			case 32:
				goto IL_01B2;
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			num2 = 23;
			continue;
			IL_0152:
			num2 = 16;
			continue;
			IL_018B:
			num2 = 26;
			continue;
			IL_01B2:
			A_0.Skip();
			num2 = 11;
			continue;
			IL_0223:
			num2 = 30;
			continue;
			IL_0353:
			num2 = 10;
		}
		IL_00B1:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
		IL_00C1:
		IL_00FE:
		throw new NotImplementedException(A_0.LocalName);
		IL_021E:
		throw new ArgumentNullException(RecordTableEnumerator.b("娸吺匼䬾⑀ⵂㅄࡆ㽈⹊㽌㵎㡐㝒ご\u2456", num));
		IL_025D:
		throw new XmlException(RecordTableEnumerator.b("稸娺匼儾⹀㝂敄⭆♈⡊ⱌ㭎㑐獒ご⽖⥘⽚㡜㱞ᕠ٢Ť䝦ᅨ٪Ŭ佮հቲቴ", num));
		IL_039A:
		throw new ArgumentNullException(RecordTableEnumerator.b("娸吺匼䬾⑀ⵂㅄ\u0346ⱈⵊⱌ㩎㵐❒♔", num));
		IL_0405:
		throw new XmlException(RecordTableEnumerator.b("稸娺匼儾⹀㝂敄⭆♈⡊ⱌ㭎㑐獒㑔❖⥘⥚㉜⽞፠\u0a62Ѥ፦౨䭪ᕬɮᵰ卲ŴᙶṸ", num));
	}

	// Token: 0x06004F7E RID: 20350 RVA: 0x00301E90 File Offset: 0x00300E90
	public void ᜀ(XmlReader A_0, RelationsCollection A_1, sprវ A_2, string A_3, Stream A_4, Stream A_5, ref List<Dictionary<string, string>> A_6, Stream A_7)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			int num2 = 11;
			XmlWriter xmlWriter;
			int num4;
			int num5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					int num3;
					switch (num3)
					{
					case 0:
					{
						this.ᜫ(A_0);
						bool flag;
						StreamWriter streamWriter;
						this.ᜀ(ref flag, ref xmlWriter, ref streamWriter, A_5);
						num2 = 24;
						continue;
					}
					case 1:
					{
						this.ᜁ(A_0, A_1, A_2, A_3);
						bool flag;
						StreamWriter streamWriter;
						this.ᜀ(ref flag, ref xmlWriter, ref streamWriter, A_5);
						num2 = 29;
						continue;
					}
					case 2:
					{
						A_6 = this.ᜀ(A_0, out num4, out num5);
						bool flag;
						StreamWriter streamWriter;
						this.ᜀ(ref flag, ref xmlWriter, ref streamWriter, A_5);
						num2 = 12;
						continue;
					}
					case 3:
						this.ᜟ(A_0);
						num2 = 1;
						continue;
					case 4:
						this.ᜂ(A_0);
						num2 = 3;
						continue;
					case 5:
						this.\u171E(A_0);
						num2 = 22;
						continue;
					case 6:
						this.ᜀ(A_0, this.ᜉ.DataHolder.\u171B());
						num2 = 31;
						continue;
					case 7:
					{
						XmlWriter xmlWriter2 = UtilityMethods.ᜀ(A_7, Encoding.UTF8);
						xmlWriter2.WriteNode(A_0, false);
						num2 = 2;
						continue;
					}
					case 8:
						this.ᜠ(A_0);
						num2 = 13;
						continue;
					case 9:
						this.ᜢ(A_0);
						num2 = 4;
						continue;
					default:
						num2 = 15;
						continue;
					}
					break;
				}
				case 1:
					goto IL_05EA;
				case 2:
					goto IL_05EA;
				case 3:
					goto IL_05EA;
				case 4:
					goto IL_05EA;
				case 5:
					num2 = 7;
					continue;
				case 6:
					num2 = 33;
					continue;
				case 7:
					if (spr\u22D2.\u177B == null)
					{
						num2 = 36;
						continue;
					}
					goto IL_0425;
				case 8:
					num2 = 0;
					continue;
				case 9:
					goto IL_05EA;
				case 10:
					goto IL_060F;
				case 12:
					goto IL_05EA;
				case 13:
					goto IL_05EA;
				case 14:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0225;
				}
				case 15:
					num2 = 27;
					continue;
				case 16:
					goto IL_00D6;
				case 17:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0125;
					default:
					{
						if (false)
						{
						}
						bool flag = false;
						StreamWriter streamWriter = new StreamWriter(A_4);
						xmlWriter = UtilityMethods.ᜀ(streamWriter);
						xmlWriter.WriteStartElement(RecordTableEnumerator.b("㕆♈⑊㥌", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\uf88aﶌﶎ\uf490\uf292\uf194\ue496\uf198ﺚ\uf89c\ueb9e철쾢誤閦馨鮪鮬肮\udcb0튲\udcb4\ud9b6", num));
						A_0.Read();
						num4 = 0;
						num5 = 0;
						num2 = 21;
						continue;
					}
					}
					break;
				case 18:
					goto IL_0119;
				case 19:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 10;
						continue;
					}
					num2 = 32;
					continue;
				case 20:
					goto IL_0425;
				case 21:
					goto IL_05EA;
				case 22:
					goto IL_05EA;
				case 23:
					goto IL_05EA;
				case 24:
					goto IL_05EA;
				case 25:
					goto IL_0125;
				case 26:
					num2 = 14;
					continue;
				case 27:
					goto IL_0225;
				case 28:
					if (A_5 == null)
					{
						num2 = 30;
						continue;
					}
					goto IL_0119;
				case 29:
					goto IL_05EA;
				case 30:
					goto IL_0176;
				case 31:
					goto IL_05EA;
				case 32:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 26;
						continue;
					}
					A_0.Read();
					num2 = 23;
					continue;
				case 33:
					if (true)
					{
					}
					if (A_0.LocalName == RecordTableEnumerator.b("う♈㥊♌ⵎ㹐㱒㹔", num))
					{
						num2 = 17;
						continue;
					}
					goto IL_0614;
				case 34:
				{
					int num3;
					string localName;
					if (spr\u22D2.\u177B.TryGetValue(localName, out num3))
					{
						num2 = 8;
						continue;
					}
					goto IL_0225;
				}
				case 35:
					if (A_4 == null)
					{
						num2 = 37;
						continue;
					}
					num2 = 28;
					continue;
				case 36:
					spr\u22D2.\u177B = new Dictionary<string, int>(10)
					{
						{
							RecordTableEnumerator.b("⍆ⱈⵊ\u244cⅎ㑐㝒᭔㙖㑘㹚⹜", num),
							0
						},
						{
							RecordTableEnumerator.b("㑆ⅈ⹊⡌㭎≐", num),
							1
						},
						{
							RecordTableEnumerator.b("╆♈⑊♌᥎㡐㙒≔\u2456", num),
							2
						},
						{
							RecordTableEnumerator.b("⑆⡈❊⹌\u1f4e⍐", num),
							3
						},
						{
							RecordTableEnumerator.b("≆ㅈ㽊⡌㵎㽐㉒㥔Ֆ㱘㵚㡜ⵞѠ\u0d62٤ɦ\u1a68", num),
							4
						},
						{
							RecordTableEnumerator.b("う♈㥊♌ⵎ㹐㱒㹔ݖ⭘㑚⥜㩞ɠᝢ\u0c64ࡦݨ", num),
							5
						},
						{
							RecordTableEnumerator.b("ⅆ⁈❊⡌᥎㑐⅒♔㹖㙘㕚", num),
							6
						},
						{
							RecordTableEnumerator.b("ⅆ㱈╊⹌㭎㡐㱒㭔\u1056⭘㑚⡜⽞በ", num),
							7
						},
						{
							RecordTableEnumerator.b("う♈㥊♌ⵎ㹐㱒㹔ݖ⭘", num),
							8
						},
						{
							RecordTableEnumerator.b("㝆⁈㵊≌㭎ቐ㉒㙔㽖㱘⡚", num),
							9
						}
					};
					num2 = 20;
					continue;
				case 37:
					goto IL_05A6;
				}
				if (A_0 == null)
				{
					num2 = 16;
					continue;
				}
				num2 = 35;
				continue;
				IL_0119:
				num2 = 25;
				continue;
				IL_0125:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 6;
					continue;
				}
				A_0.Read();
				num2 = 18;
				continue;
				IL_0225:
				xmlWriter.WriteNode(A_0, false);
				num2 = 9;
				continue;
				IL_0425:
				num2 = 34;
				continue;
				IL_05EA:
				num2 = 19;
			}
			IL_00D6:
			throw new ArgumentNullException(RecordTableEnumerator.b("㕆ⱈ⩊⥌⩎⍐", num));
			IL_0176:
			throw new ArgumentNullException(RecordTableEnumerator.b("㑆㵈㥊⡌⹎㱐ᙒ㭔㍖", num));
			IL_05A6:
			throw new ArgumentNullException(RecordTableEnumerator.b("㑆㵈㥊⡌⹎㱐R⅔㙖⭘⽚", num));
			IL_060F:
			this.ᜉ.ActiveSheetIndex = num4;
			this.ᜉ.DisplayedTab = num5;
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
			return;
			IL_0614:
			throw new XmlException(RecordTableEnumerator.b("ቆ❈⹊㕌㽎㑐げ⅔㉖㵘筚╜㉞ൠ䍢ᅤ٦\u0e68兪䵬", num) + A_0.LocalName);
		}
		}
	}

	// Token: 0x06004F7F RID: 20351 RVA: 0x003024D0 File Offset: 0x003014D0
	public void ᜂ()
	{
		WorksheetsCollection worksheetsCollection = this.ᜉ.Worksheets as WorksheetsCollection;
		IEnumerator<IWorksheet> enumerator = worksheetsCollection.GetEnumerator();
		try
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_00B5;
				case 2:
					num = 1;
					continue;
				case 4:
				{
					if (!enumerator.MoveNext())
					{
						num = 2;
						continue;
					}
					XlsWorksheet xlsWorksheet = (XlsWorksheet)enumerator.Current;
					xlsWorksheet.DataHolder.ᜀ(xlsWorksheet);
					num = 3;
					continue;
				}
				}
				IL_006C:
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
					num = 4;
					continue;
				}
				goto IL_006C;
			}
			IL_00B5:;
		}
		finally
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					enumerator.Dispose();
					num = 2;
					continue;
				case 2:
					goto IL_00EE;
				}
				if (enumerator == null)
				{
					break;
				}
				num = 1;
			}
			IL_00EE:;
		}
	}

	// Token: 0x06004F80 RID: 20352 RVA: 0x003025E0 File Offset: 0x003015E0
	public void ᜀ(Dictionary<int, int> A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				if (true)
				{
				}
				ITabSheets objects = this.ᜉ.Objects;
				spr\u17FF spr_u17FF = this.ᜉ.AppImplementation;
				int num = objects.Count + 4;
				spr_u17FF.ᜀ(4L, (long)num);
				int num2 = 0;
				int count = objects.Count;
				int num3 = 3;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						return;
					case 1:
						goto IL_0079;
					case 2:
						if (num2 < count)
						{
							XlsWorksheetBase xlsWorksheetBase = (XlsWorksheetBase)objects[num2];
							xlsWorksheetBase.ParseData(A_0);
							xlsWorksheetBase.IsSaved = false;
							spr_u17FF.ᜀ((long)(num2 + 4 + 1), (long)num);
							num2++;
							num3 = 1;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0077;
						default:
							if (false)
							{
							}
							num3 = 0;
							continue;
						}
						break;
					case 3:
						goto IL_0077;
					}
					break;
					IL_0079:
					num3 = 2;
					continue;
					IL_0077:
					goto IL_0079;
				}
			}
			return;
		}
	}

	// Token: 0x06004F81 RID: 20353 RVA: 0x003026DC File Offset: 0x003016DC
	private void ᜢ(XmlReader A_0)
	{
		int num = 10;
		int num2 = 10;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!A_0.IsEmptyElement)
				{
					num2 = 13;
					continue;
				}
				goto IL_01C5;
			case 1:
				goto IL_0112;
			case 2:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 14;
					continue;
				}
				A_0.Skip();
				num2 = 6;
				continue;
			case 3:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("〿⭁㉃⥅㱇\u0949ⵋⵍ㡏㝑", num))
				{
					num2 = 15;
					continue;
				}
				goto IL_007E;
			}
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 5;
						continue;
					}
					num2 = 2;
					continue;
				}
				break;
			case 5:
				goto IL_0158;
			case 6:
				goto IL_0112;
			case 7:
				num2 = 3;
				continue;
			case 8:
				goto IL_0112;
			case 9:
				goto IL_0112;
			case 11:
				goto IL_007C;
			case 12:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 7;
					continue;
				}
				goto IL_007E;
			}
			case 13:
				A_0.Read();
				num2 = 9;
				continue;
			case 14:
				if (true)
				{
				}
				num2 = 12;
				continue;
			case 15:
				this.ᜡ(A_0);
				num2 = 1;
				continue;
			}
			if (A_0.LocalName != RecordTableEnumerator.b("〿⭁㉃⥅㱇\u0949ⵋⵍ㡏㝑❓", num))
			{
				num2 = 11;
				continue;
			}
			num2 = 0;
			continue;
			IL_007E:
			A_0.Skip();
			num2 = 8;
			continue;
			IL_0112:
			num2 = 4;
		}
		IL_007C:
		throw new XmlException();
		IL_0158:
		IL_01C5:
		A_0.Read();
	}

	// Token: 0x06004F82 RID: 20354 RVA: 0x003028B8 File Offset: 0x003018B8
	private void ᜡ(XmlReader A_0)
	{
		int num = 12;
		int num2 = 5;
		string text;
		string text2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⭁⁃", num), RecordTableEnumerator.b("⩁ぃ㉅㡇灉捋慍⍏ㅑ㱓㍕㕗㭙⽛灝ཟቡţࡥ\u1067ݩk\u086dὯqᥳ\u1775౷ॹ剻ᅽ\uf27f\ue581ꮃ\ue985\uee87\uec89\ue58b\ued8d\uf58f횑ﮓ\uf595\ued97\uf799鍊\uf09d풟趡隣隥颧鲩莫\udcad햯\udeb1햳습톷햹튻춽\ua8bfꯁ듃뗅", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_012B;
			case 1:
				goto IL_008D;
			case 2:
				goto IL_00F4;
			case 3:
				text = A_0.Value;
				num2 = 2;
				continue;
			case 4:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⅁╃╅⁇⽉Ջ⩍", num)))
				{
					num2 = 6;
					continue;
				}
				goto IL_008F;
			case 5:
				if (true)
				{
				}
				break;
			case 6:
				text2 = A_0.Value;
				num2 = 7;
				continue;
			case 7:
				goto IL_008F;
			}
			if (!(A_0.LocalName != RecordTableEnumerator.b("㉁ⵃぅ❇㹉ཋ⽍㍏㩑ㅓ", num)))
			{
				text2 = null;
				text = null;
				num2 = 4;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_008D;
			default:
				if (false)
				{
				}
				num2 = 1;
				continue;
			}
			IL_008F:
			num2 = 0;
		}
		IL_008D:
		throw new XmlException();
		IL_00F4:
		IL_012B:
		this.ᜉ.DataHolder.ᜁ(text2, text);
		A_0.MoveToElement();
		A_0.Skip();
	}

	// Token: 0x06004F83 RID: 20355 RVA: 0x00302A10 File Offset: 0x00301A10
	private void ᜀ(XmlReader A_0, FileVersion A_1)
	{
		int num = 15;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				A_1.LowestEdited = (A_0.MoveToAttribute(RecordTableEnumerator.b("⥄⡆㹈⹊㹌㭎ᑐ㝒㱔⍖㱘㽚", num)) ? A_0.Value : null);
				num2 = 5;
				continue;
			case 2:
				A_1.ApplicationName = (A_0.MoveToAttribute(RecordTableEnumerator.b("⑄㝆㥈Պⱌ≎㑐", num)) ? (A_1.ApplicationName = A_0.Value) : null);
				if (true)
				{
				}
				num2 = 4;
				continue;
			case 3:
				goto IL_0062;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					A_1.BuildVersion = (A_0.MoveToAttribute(RecordTableEnumerator.b("㝄㉆㥈\u094a㡌♎㵐㝒", num)) ? A_0.Value : null);
					num2 = 1;
					continue;
				}
				break;
			case 5:
				A_1.LastEdited = (A_0.MoveToAttribute(RecordTableEnumerator.b("⥄♆㩈㽊ࡌ⭎㡐❒ご㍖", num)) ? A_0.Value : null);
				num2 = 6;
				continue;
			case 6:
				goto IL_016F;
			}
			IL_003F:
			if (A_0.LocalName != RecordTableEnumerator.b("⍄⹆╈⹊ᭌ⩎⍐⁒㱔㡖㝘", num))
			{
				num2 = 3;
				continue;
			}
			num2 = 2;
			continue;
			goto IL_003F;
		}
		IL_0062:
		throw new XmlException();
		IL_016F:
		A_1.CodeName = (A_0.MoveToAttribute(RecordTableEnumerator.b("♄⡆ⵈ⹊\u034c⹎㱐㙒", num)) ? A_0.Value : null);
		A_0.MoveToElement();
		A_0.Skip();
	}

	// Token: 0x06004F84 RID: 20356 RVA: 0x00302BC4 File Offset: 0x00301BC4
	private void ᜠ(XmlReader A_0)
	{
		int num = 6;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.LocalName != RecordTableEnumerator.b("䬻儽㈿⥁♃⥅❇ⅉ\u1c4b㱍", num))
				{
					num2 = 1;
					continue;
				}
				num2 = 7;
				continue;
			case 1:
				goto IL_0107;
			case 2:
				goto IL_0125;
			case 3:
				this.ᜉ.Date1904 = XmlConvert.ToBoolean(A_0.Value);
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0127;
				default:
					if (false)
					{
					}
					num2 = 4;
					continue;
				}
				break;
			case 4:
				goto IL_013B;
			case 6:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("弻儽\u243f❁\u0a43❅╇⽉", num)))
				{
					num2 = 9;
					continue;
				}
				goto IL_016F;
			case 7:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("堻弽㐿❁畃罅硇繉", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_013B;
			case 8:
				goto IL_0059;
			case 9:
				this.ᜉ.CodeName = A_0.Value;
				num2 = 2;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 8;
				continue;
			}
			num2 = 0;
			continue;
			IL_013B:
			num2 = 6;
		}
		IL_0059:
		goto IL_0127;
		IL_0107:
		throw new XmlException();
		IL_0125:
		goto IL_016F;
		IL_0127:
		throw new ArgumentException(RecordTableEnumerator.b("主嬽ℿ♁⅃㑅", num));
		IL_016F:
		A_0.Skip();
	}

	// Token: 0x06004F85 RID: 20357 RVA: 0x00302D48 File Offset: 0x00301D48
	private void ᜟ(XmlReader A_0)
	{
		int num = 10;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⌿⍁⡃╅Ň⹉", num)))
				{
					num2 = 8;
					continue;
				}
				goto IL_0177;
			case 1:
				if (A_0.LocalName != RecordTableEnumerator.b("⌿⍁⡃╅ᡇ㡉", num))
				{
					num2 = 9;
					continue;
				}
				num2 = 2;
				continue;
			case 2:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("☿㝁⡃⩅ᡇ㡉⥋ⵍ㥏⅑㵓㥕㙗", num)))
				{
					num2 = 5;
					continue;
				}
				goto IL_0143;
			case 3:
				goto IL_0059;
			case 4:
				goto IL_012D;
			case 5:
				this.ᜉ.IsDisplayPrecision = !XmlConvert.ToBoolean(A_0.Value);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_012F;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 7;
					continue;
				}
				break;
			case 7:
				goto IL_0143;
			case 8:
				this.ᜉ.DataHolder.ᜊ(A_0.Value);
				num2 = 4;
				continue;
			case 9:
				goto IL_010A;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num2 = 1;
			continue;
			IL_0143:
			num2 = 0;
		}
		IL_0059:
		goto IL_012F;
		IL_010A:
		throw new XmlException();
		IL_012D:
		goto IL_0177;
		IL_012F:
		throw new ArgumentException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
		IL_0177:
		A_0.Skip();
	}

	// Token: 0x06004F86 RID: 20358 RVA: 0x00302ED4 File Offset: 0x00301ED4
	private void \u171E(XmlReader A_0)
	{
		int num = 17;
		int num2 = 9;
		ushort num3;
		for (;;)
		{
			bool flag;
			bool flag2;
			switch (num2)
			{
			case 0:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⭆♈⡊♌ᱎ═⅒\u2054㑖ⵘ⹚⽜㩞", num)))
				{
					num2 = 4;
					continue;
				}
				goto IL_0127;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01AC;
				default:
					goto IL_0085;
				}
				break;
			case 2:
				goto IL_0158;
			case 3:
				goto IL_01D1;
			case 4:
				flag = XmlConvert.ToBoolean(A_0.Value);
				num2 = 5;
				continue;
			case 5:
				goto IL_0127;
			case 6:
				if (A_0.LocalName != RecordTableEnumerator.b("う♈㥊♌ⵎ㹐㱒㹔ݖ⭘㑚⥜㩞ɠᝢ\u0c64ࡦݨ", num))
				{
					if (true)
					{
					}
					num2 = 11;
					continue;
				}
				flag = false;
				flag2 = false;
				num3 = 0;
				num2 = 17;
				continue;
			case 7:
				if (!flag)
				{
					num2 = 8;
					continue;
				}
				goto IL_0158;
			case 8:
				num2 = 16;
				continue;
			case 10:
				goto IL_01AC;
			case 11:
				goto IL_0125;
			case 12:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⭆♈⡊♌ᡎ㡐㵒ㅔ㡖⹘⡚", num)))
				{
					num2 = 14;
					continue;
				}
				goto IL_01AC;
			case 13:
				num3 = ushort.Parse(A_0.Value, NumberStyles.HexNumber, CultureInfo.CurrentCulture);
				num2 = 3;
				continue;
			case 14:
				flag2 = XmlConvert.ToBoolean(A_0.Value);
				num2 = 10;
				continue;
			case 15:
				goto IL_0170;
			case 16:
				if (flag2)
				{
					num2 = 2;
					continue;
				}
				goto IL_0246;
			case 17:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("う♈㥊♌ⵎ㹐㱒㹔ݖ㡘⡚⹜⡞\u0e60ᅢŤ", num)))
				{
					num2 = 13;
					continue;
				}
				goto IL_01D1;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			num2 = 6;
			continue;
			IL_0127:
			num2 = 12;
			continue;
			IL_0158:
			this.ᜉ.Protect(flag2, flag);
			num2 = 15;
			continue;
			IL_01AC:
			A_0.Read();
			num2 = 7;
			continue;
			IL_01D1:
			num2 = 0;
		}
		IL_0085:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㕆ⱈ⩊⥌⩎⍐", num));
		IL_0125:
		throw new XmlException();
		IL_0170:
		IL_0246:
		this.ᜉ.Password.ᜀ(num3);
	}

	// Token: 0x06004F87 RID: 20359 RVA: 0x00303138 File Offset: 0x00302138
	private List<Dictionary<string, string>> ᜀ(XmlReader A_0, out int A_1, out int A_2)
	{
		int num = 19;
		int num2 = 5;
		List<Dictionary<string, string>> list;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
			{
				Dictionary<string, string> dictionary = list[0];
				num2 = 1;
				continue;
			}
			case 1:
			{
				Dictionary<string, string> dictionary;
				string text;
				if (dictionary.TryGetValue(RecordTableEnumerator.b("⡈⡊㥌♎❐㙒Ŕ㙖㭘", num), out text))
				{
					num2 = 8;
					continue;
				}
				goto IL_00E3;
			}
			case 2:
				goto IL_00E3;
			case 3:
				goto IL_01C9;
			case 4:
				if (A_0.LocalName == RecordTableEnumerator.b("㹈⑊㽌\u244e㍐㱒㩔㱖མ㉚㡜⡞", num))
				{
					num2 = 10;
					continue;
				}
				goto IL_01C9;
			case 6:
				goto IL_009E;
			case 7:
			{
				string text;
				A_2 = XmlConvert.ToInt32(text);
				num2 = 9;
				continue;
			}
			case 8:
			{
				string text;
				A_1 = XmlConvert.ToInt32(text);
				num2 = 2;
				continue;
			}
			case 9:
				goto IL_0178;
			case 10:
			{
				Dictionary<string, string> dictionary = this.\u171D(A_0);
				list.Add(dictionary);
				num2 = 3;
				continue;
			}
			case 11:
			{
				Dictionary<string, string> dictionary;
				string text;
				if (dictionary.TryGetValue(RecordTableEnumerator.b("⽈≊㽌㱎═R㵔㉖㱘⽚", num), out text))
				{
					num2 = 7;
					continue;
				}
				goto IL_01DF;
			}
			case 12:
				goto IL_0084;
			case 13:
				goto IL_009E;
			case 14:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 0;
					continue;
				}
				num2 = 4;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_01CF:
				num2 = 13;
				continue;
			default:
				if (false)
				{
				}
				if (A_0 == null)
				{
					num2 = 12;
					continue;
				}
				A_0.Read();
				A_1 = 0;
				A_2 = 0;
				list = new List<Dictionary<string, string>>();
				num2 = 6;
				continue;
			}
			IL_009E:
			num2 = 14;
			continue;
			IL_00E3:
			num2 = 11;
			continue;
			IL_01C9:
			A_0.Skip();
			goto IL_01CF;
		}
		IL_0084:
		throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊ⱌ⭎㑐⅒", num));
		IL_0178:
		IL_01DF:
		A_0.Skip();
		return list;
	}

	// Token: 0x06004F88 RID: 20360 RVA: 0x00303338 File Offset: 0x00302338
	private Dictionary<string, string> \u171D(XmlReader A_0)
	{
		int num = 15;
		int num2 = 2;
		Dictionary<string, string> dictionary;
		for (;;)
		{
			int num3;
			int attributeCount;
			switch (num2)
			{
			case 0:
				goto IL_009C;
			case 1:
				if (num3 >= attributeCount)
				{
					num2 = 4;
					continue;
				}
				A_0.MoveToAttribute(num3);
				dictionary.Add(A_0.Name, A_0.Value);
				num3++;
				num2 = 5;
				continue;
			case 3:
				goto IL_003C;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007E;
				default:
					goto IL_00CC;
				}
				break;
			case 5:
				goto IL_009C;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			dictionary = new Dictionary<string, string>();
			num3 = 0;
			attributeCount = A_0.AttributeCount;
			IL_007E:
			num2 = 0;
			continue;
			IL_009C:
			num2 = 1;
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("㝄≆⡈⽊⡌㵎", num));
		IL_00CC:
		if (true)
		{
		}
		if (false)
		{
		}
		return dictionary;
	}

	// Token: 0x06004F89 RID: 20361 RVA: 0x00303424 File Offset: 0x00302424
	public void ᜀ(XmlReader A_0, XlsWorksheet A_1, string A_2, ref MemoryStream A_3, ref MemoryStream A_4, List<int> A_5, Dictionary<string, object> A_6, Dictionary<int, int> A_7)
	{
		int num = 16;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.LocalName != RecordTableEnumerator.b("ㅅ❇㡉❋㵍㡏㝑ㅓ≕", num))
				{
					num2 = 2;
					continue;
				}
				A_0.Read();
				this.\u1712 = A_1;
				this.ᜀ(A_0, A_1, A_3, A_5);
				num2 = 11;
				continue;
			case 1:
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 6;
				continue;
			case 2:
				goto IL_0237;
			case 3:
				goto IL_00BE;
			case 4:
				goto IL_0143;
			case 5:
				goto IL_00F9;
			case 6:
				if (A_3 == null)
				{
					num2 = 8;
					continue;
				}
				goto IL_00BE;
			case 8:
				goto IL_01BC;
			case 9:
				this.ᜀ(A_0, A_1, A_5, RecordTableEnumerator.b("╅", num));
				num2 = 5;
				continue;
			case 10:
				A_1.ᜀ(A_7, new spr\u202C(A_1.ParentWorkbook.InnerSST.AddIncrease));
				num2 = 12;
				continue;
			case 11:
				if (A_0.LocalName == RecordTableEnumerator.b("㕅⁇⽉⥋㩍ᑏ㍑⁓㝕", num))
				{
					num2 = 9;
					continue;
				}
				goto IL_00F9;
			case 12:
				goto IL_0182;
			case 13:
				num2 = 0;
				continue;
			case 14:
				if (A_7 != null)
				{
					num2 = 10;
					continue;
				}
				goto IL_0264;
			case 15:
				goto IL_006B;
			case 16:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 13;
					continue;
				}
				A_0.Read();
				num2 = 3;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 15;
				continue;
			}
			num2 = 1;
			continue;
			IL_00BE:
			num2 = 16;
			continue;
			IL_00F9:
			if (true)
			{
			}
			num2 = 14;
		}
		IL_006B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⭉⡋⭍≏", num));
		IL_0143:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕅⁇⽉⥋㩍", num));
		IL_0182:
		goto IL_0264;
		IL_01BC:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0237:
			throw new XmlException(RecordTableEnumerator.b("ㅅ❇㡉❋㵍㡏㝑ㅓ≕硗⹙㵛㥝䁟ᕡգᕥ䡧ѩ\u036b\u1a6d偯ᑱ\u1b73\u0375ᙷṹ剻", num));
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㕅㱇㡉⥋⽍㵏ő⁓㝕⩗⹙", num));
		}
		IL_0264:
		this.ᜀ(A_0, A_1, ref A_4, A_2, A_6);
	}

	// Token: 0x06004F8A RID: 20362 RVA: 0x003036A4 File Offset: 0x003026A4
	private void ᜀ(XmlReader A_0, XlsWorksheet A_1, Stream A_2, List<int> A_3)
	{
		int num = 13;
		XmlWriter xmlWriter;
		for (;;)
		{
			xmlWriter = UtilityMethods.ᜀ(A_2, Encoding.UTF8);
			xmlWriter.WriteStartElement(RecordTableEnumerator.b("ㅂ⩄⡆㵈", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\uf486麗力\ue88c\uee8e\uf590\ue092ﶔ\uf296ﲘ\uef9a\uf09c\uf39e躠醢閤鞦龨蒪사캮\ud8b0\uddb2", num));
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_024E;
				case 1:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 19;
						continue;
					}
					goto IL_024E;
				}
				case 2:
					goto IL_0131;
				case 3:
					num2 = 0;
					continue;
				case 4:
					goto IL_0131;
				case 5:
					if (!A_0.EOF)
					{
						num2 = 24;
						continue;
					}
					goto IL_033F;
				case 6:
					if (!(A_0.LocalName != RecordTableEnumerator.b("あⵄ≆ⱈ㽊\u094c⹎═㉒", num)))
					{
						num2 = 7;
						continue;
					}
					num2 = 1;
					continue;
				case 7:
					goto IL_01CC;
				case 8:
					num2 = 14;
					continue;
				case 9:
					goto IL_0131;
				case 10:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num2 = 15;
						continue;
					}
					goto IL_033F;
				case 11:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("あⵄ≆ⱈ㽊\u0b4c⁎⍐㹒㑔⍖क़⥚", num)))
					{
						num2 = 3;
						continue;
					}
					this.ᜑ(A_0, A_1);
					this.ᜐ(A_0, A_1);
					A_0.MoveToElement();
					num2 = 18;
					continue;
				}
				case 12:
					goto IL_0131;
				case 13:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("あⵄ≆ⱈ㽊ᭌ♎㑐\u2452♔", num)))
					{
						num2 = 8;
						continue;
					}
					this.ᜄ(A_0, A_1);
					num2 = 23;
					continue;
				}
				case 14:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("❂ⱄ⩆ⱈ╊㹌♎㹐㵒", num)))
					{
						num2 = 16;
						continue;
					}
					A_0.Skip();
					num2 = 2;
					continue;
				}
				case 15:
					num2 = 6;
					continue;
				case 16:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01E2;
					default:
						if (false)
						{
						}
						num2 = 11;
						continue;
					}
					break;
				case 17:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("⁂⩄⭆㩈", num)))
					{
						num2 = 22;
						continue;
					}
					this.ᜁ(A_0, A_1, A_3);
					A_0.Read();
					goto IL_01E2;
				}
				case 18:
					goto IL_024E;
				case 19:
					num2 = 17;
					continue;
				case 20:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("あⵄ≆ⱈ㽊ᵌ㵎", num)))
					{
						num2 = 21;
						continue;
					}
					this.ᜀ(A_0, A_1);
					num2 = 12;
					continue;
				}
				case 21:
					num2 = 13;
					continue;
				case 22:
					num2 = 20;
					continue;
				case 23:
					if (true)
					{
					}
					goto IL_0131;
				case 24:
					num2 = 10;
					continue;
				case 25:
					goto IL_0131;
				}
				break;
				IL_0131:
				num2 = 5;
				continue;
				IL_01E2:
				num2 = 9;
				continue;
				IL_024E:
				xmlWriter.WriteNode(A_0, false);
				num2 = 25;
			}
		}
		IL_01CC:
		IL_033F:
		xmlWriter.WriteEndElement();
		xmlWriter.Flush();
		A_2.Position = 0L;
	}

	// Token: 0x06004F8B RID: 20363 RVA: 0x00303A04 File Offset: 0x00302A04
	private void ᜄ(XmlReader A_0, XlsWorksheetBase A_1)
	{
		int num = 5;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				A_0.Read();
				num2 = 15;
				continue;
			case 2:
				goto IL_014E;
			case 3:
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 16;
				continue;
			case 4:
				goto IL_0107;
			case 5:
				goto IL_012E;
			case 6:
				this.ᜃ(A_0, A_1);
				num2 = 13;
				continue;
			case 7:
				goto IL_006B;
			case 8:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 9;
					continue;
				}
				goto IL_00CE;
			}
			case 9:
				num2 = 11;
				continue;
			case 10:
				goto IL_0200;
			case 11:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("䠺唼娾⑀㝂ፄ⹆ⱈ㱊", num))
				{
					num2 = 6;
					continue;
				}
				goto IL_00CE;
			}
			case 12:
				if (!A_0.IsEmptyElement)
				{
					num2 = 0;
					continue;
				}
				goto IL_0205;
			case 13:
				goto IL_012E;
			case 14:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 2;
					continue;
				}
				num2 = 8;
				continue;
			case 15:
				goto IL_012E;
			case 16:
				if (A_0.LocalName != RecordTableEnumerator.b("䠺唼娾⑀㝂ፄ⹆ⱈ㱊㹌", num))
				{
					num2 = 10;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_014E;
				default:
					if (false)
					{
					}
					num2 = 12;
					continue;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 7;
				continue;
			}
			num2 = 3;
			continue;
			IL_00CE:
			A_0.Skip();
			num2 = 5;
			continue;
			IL_012E:
			num2 = 14;
		}
		IL_006B:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
		IL_0107:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠺唼娾⑀㝂", num));
		IL_014E:
		goto IL_0205;
		IL_0200:
		throw new XmlException(RecordTableEnumerator.b("氺似倾⽀⑂敄㽆⑈❊浌㭎ぐ㑒", num));
		IL_0205:
		A_0.Read();
	}

	// Token: 0x06004F8C RID: 20364 RVA: 0x00303C20 File Offset: 0x00302C20
	private void ᜃ(XmlReader A_0, XlsWorksheetBase A_1)
	{
		int num = 1;
		int num2 = 15;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				string value;
				if (!(value == RecordTableEnumerator.b("䜶堸尺堼紾㍀♂⑄ⱆ᥈㥊⡌㥎㡐㙒≔", num)))
				{
					num2 = 61;
					continue;
				}
				XlsWorksheet xlsWorksheet;
				xlsWorksheet.ViewMode = ViewMode.Preview;
				xlsWorksheet.WindowTwo.ᜅ(true);
				num2 = 46;
				continue;
			}
			case 1:
			{
				string value;
				if (!(value == RecordTableEnumerator.b("䜶堸尺堼猾\u2040㩂⩄㉆㵈", num)))
				{
					num2 = 14;
					continue;
				}
				XlsWorksheet xlsWorksheet;
				xlsWorksheet.ViewMode = ViewMode.Layout;
				num2 = 73;
				continue;
			}
			case 2:
			{
				string value;
				if ((value = A_0.Value) != null)
				{
					num2 = 64;
					continue;
				}
				goto IL_0647;
			}
			case 3:
				goto IL_01BB;
			case 4:
				num2 = 2;
				continue;
			case 5:
				goto IL_02B2;
			case 6:
			{
				XlsWorksheet xlsWorksheet;
				xlsWorksheet.GridLinesVisible = XmlConvert.ToBoolean(A_0.Value);
				num2 = 43;
				continue;
			}
			case 7:
				goto IL_07A1;
			case 8:
				A_1.Select();
				num2 = 3;
				continue;
			case 9:
				num2 = 70;
				continue;
			case 10:
				goto IL_02C8;
			case 11:
			{
				XlsWorksheet xlsWorksheet;
				xlsWorksheet.IsDisplayZeros = XmlConvert.ToBoolean(A_0.Value);
				num2 = 50;
				continue;
			}
			case 12:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䔶倸尺唼䬾ᕀⱂ\u0944≆⽈㽊", num)))
				{
					num2 = 63;
					continue;
				}
				goto IL_052E;
			case 13:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䴶嘸吺值款⹀Ղⱄ㍆", num)))
				{
					num2 = 17;
					continue;
				}
				goto IL_07EC;
			case 14:
				num2 = 0;
				continue;
			case 16:
				goto IL_057D;
			case 17:
				goto IL_07A6;
			case 18:
			{
				XlsWorksheet xlsWorksheet;
				xlsWorksheet.WindowTwo.ᜃ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 57;
				continue;
			}
			case 19:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䴶嘸吺值氾≀≂⥄≆\u0748⑊㽌≎ぐ㽒", num)))
				{
					num2 = 35;
					continue;
				}
				goto IL_0441;
			case 20:
				goto IL_0683;
			case 21:
				goto IL_015D;
			case 22:
			{
				XlsWorksheet xlsWorksheet;
				xlsWorksheet.GridLineColor = (ExcelColors)XmlConvert.ToInt32(A_0.Value);
				num2 = 69;
				continue;
			}
			case 23:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䌶堸夺渼娾ⵀ♂♄㍆ⱈ⽊", num)))
				{
					if (true)
					{
					}
					num2 = 31;
					continue;
				}
				goto IL_01BB;
			case 24:
				if (!A_0.IsEmptyElement)
				{
					num2 = 39;
					continue;
				}
				goto IL_0949;
			case 25:
			{
				XlsWorksheet xlsWorksheet;
				xlsWorksheet.ZoomScalePageLayoutView = XmlConvert.ToInt32(A_0.Value);
				num2 = 20;
				continue;
			}
			case 26:
				goto IL_085F;
			case 27:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䴶嘸吺值氾≀≂⥄≆᥈⩊⩌⩎ᵐ㉒ⱔ㡖ⱘ⽚ଡ଼㙞Ѡᑢ", num)))
				{
					num2 = 25;
					continue;
				}
				goto IL_0683;
			case 28:
				goto IL_085F;
			case 29:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_07A6;
				default:
					if (false)
					{
					}
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䐶儸吺䨼派⹀㑂ل⡆╈\u034a⡌⹎㕐㙒❔\u2456", num)))
					{
						num2 = 48;
						continue;
					}
					goto IL_0375;
				}
				break;
			case 30:
				goto IL_085F;
			case 31:
				num2 = 56;
				continue;
			case 32:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("吶嘸场刼䴾ࡀ❂", num)))
				{
					num2 = 22;
					continue;
				}
				goto IL_0229;
			case 33:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䄶倸帺䨼", num)))
				{
					num2 = 4;
					continue;
				}
				goto IL_0647;
			case 34:
				goto IL_087F;
			case 35:
			{
				XlsWorksheet xlsWorksheet;
				xlsWorksheet.ZoomScaleNormal = XmlConvert.ToInt32(A_0.Value);
				num2 = 74;
				continue;
			}
			case 36:
				num2 = 75;
				continue;
			case 37:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("匶尸崺尼䨾ⵀ㝂Ʉ㕆⁈⽊\u0e4c⁎㵐㱒❔", num)))
				{
					num2 = 18;
					continue;
				}
				goto IL_05B1;
			case 38:
				A_1.Zoom = XmlConvert.ToInt32(A_0.Value);
				num2 = 16;
				continue;
			case 39:
				A_0.Read();
				num2 = 26;
				continue;
			case 40:
				goto IL_0647;
			case 41:
			{
				XlsWorksheet xlsWorksheet;
				xlsWorksheet.TopLeftCell = xlsWorksheet[A_0.Value] as CellRange;
				num2 = 67;
				continue;
			}
			case 42:
			{
				XlsWorksheet xlsWorksheet;
				xlsWorksheet.ZoomScalePageBreakView = XmlConvert.ToInt32(A_0.Value);
				num2 = 10;
				continue;
			}
			case 43:
				goto IL_0344;
			case 44:
				if (A_1 == null)
				{
					num2 = 47;
					continue;
				}
				num2 = 49;
				continue;
			case 45:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䴶嘸吺值氾≀≂⥄≆ᩈ⍊⡌⩎═ὒ㑔⹖㙘⹚⥜फ़ࡠ٢ቤ", num)))
				{
					num2 = 42;
					continue;
				}
				goto IL_02C8;
			case 46:
				goto IL_0647;
			case 47:
				goto IL_0601;
			case 48:
			{
				XlsWorksheet xlsWorksheet;
				xlsWorksheet.RowColumnHeadersVisible = XmlConvert.ToBoolean(A_0.Value);
				num2 = 55;
				continue;
			}
			case 49:
			{
				if (A_0.LocalName != RecordTableEnumerator.b("䐶儸帺堼䬾ᝀ⩂⁄う", num))
				{
					num2 = 7;
					continue;
				}
				XlsWorksheet xlsWorksheet = A_1 as XlsWorksheet;
				num2 = 51;
				continue;
			}
			case 50:
				goto IL_04C7;
			case 51:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䐶儸吺䨼砾㍀⩂⅄\u0b46⁈╊⡌㱎", num)))
				{
					num2 = 6;
					continue;
				}
				goto IL_0344;
			case 52:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䴶嘸吺值氾≀≂⥄≆", num)))
				{
					num2 = 38;
					continue;
				}
				goto IL_057D;
			case 53:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䌶嘸䬺焼娾❀㝂ل≆╈❊", num)))
				{
					num2 = 41;
					continue;
				}
				goto IL_0310;
			case 54:
				num2 = 5;
				continue;
			case 55:
				goto IL_0375;
			case 56:
				if (A_0.Value != RecordTableEnumerator.b("\u0736", num))
				{
					num2 = 8;
					continue;
				}
				goto IL_01BB;
			case 57:
				goto IL_05B1;
			case 58:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 34;
					continue;
				}
				num2 = 59;
				continue;
			case 59:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 9;
					continue;
				}
				goto IL_02B2;
			}
			case 60:
				goto IL_085F;
			case 61:
				num2 = 65;
				continue;
			case 62:
				goto IL_07EC;
			case 63:
			{
				XlsWorksheet xlsWorksheet;
				xlsWorksheet.IsRightToLeft = XmlConvert.ToBoolean(A_0.Value);
				num2 = 66;
				continue;
			}
			case 64:
				num2 = 1;
				continue;
			case 65:
			{
				string value;
				if (!(value == RecordTableEnumerator.b("夶嘸䤺值帾ⵀ", num)))
				{
					num2 = 68;
					continue;
				}
				XlsWorksheet xlsWorksheet;
				xlsWorksheet.ViewMode = ViewMode.Normal;
				num2 = 40;
				continue;
			}
			case 66:
				goto IL_052E;
			case 67:
				goto IL_0310;
			case 68:
				num2 = 71;
				continue;
			case 69:
				goto IL_0229;
			case 70:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("䜶堸唺堼", num)))
				{
					num2 = 36;
					continue;
				}
				XlsWorksheet xlsWorksheet;
				this.\u1712(A_0, xlsWorksheet);
				num2 = 60;
				continue;
			}
			case 71:
				goto IL_0647;
			case 72:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䐶儸吺䨼放⑀ㅂ⩄㑆", num)))
				{
					num2 = 11;
					continue;
				}
				goto IL_04C7;
			case 73:
				goto IL_0647;
			case 74:
				goto IL_0441;
			case 75:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("䐶尸场堼尾㕀⩂⩄⥆", num)))
				{
					num2 = 54;
					continue;
				}
				XlsWorksheet xlsWorksheet;
				this.\u1713(A_0, xlsWorksheet);
				num2 = 28;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 21;
				continue;
			}
			num2 = 44;
			continue;
			IL_01BB:
			A_0.MoveToElement();
			num2 = 24;
			continue;
			IL_0229:
			num2 = 33;
			continue;
			IL_02B2:
			A_0.Skip();
			num2 = 30;
			continue;
			IL_02C8:
			num2 = 27;
			continue;
			IL_0310:
			num2 = 72;
			continue;
			IL_0344:
			num2 = 53;
			continue;
			IL_0375:
			num2 = 12;
			continue;
			IL_0441:
			num2 = 45;
			continue;
			IL_04C7:
			num2 = 29;
			continue;
			IL_052E:
			num2 = 52;
			continue;
			IL_057D:
			num2 = 19;
			continue;
			IL_05B1:
			num2 = 32;
			continue;
			IL_0647:
			num2 = 23;
			continue;
			IL_0683:
			num2 = 13;
			continue;
			IL_07A6:
			(A_1 as XlsChart).ZoomToFit = XmlConvert.ToBoolean(A_0.Value);
			num2 = 62;
			continue;
			IL_07EC:
			num2 = 37;
			continue;
			IL_085F:
			num2 = 58;
		}
		IL_015D:
		throw new ArgumentNullException(RecordTableEnumerator.b("䔶尸娺夼娾㍀", num));
		IL_0601:
		throw new ArgumentNullException(RecordTableEnumerator.b("䐶儸帺堼䬾", num));
		IL_07A1:
		throw new XmlException(RecordTableEnumerator.b("怶䬸吺匼堾慀㭂⡄⭆楈㽊ⱌ⡎", num));
		IL_087F:
		IL_0949:
		A_0.Read();
	}

	// Token: 0x06004F8D RID: 20365 RVA: 0x00304580 File Offset: 0x00303580
	private void \u1713(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 2;
		int num2 = 8;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				A_1.Pane.ᜀ((ushort)this.ᜍ(A_0.Value));
				num2 = 4;
				continue;
			case 1:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䠷嬹刻嬽", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_00E4;
			case 2:
			{
				string value = A_0.Value;
				A_1.SetActiveCell(A_1.Range[value], false);
				num2 = 9;
				continue;
			}
			case 3:
				if (A_0.LocalName != RecordTableEnumerator.b("䬷弹倻嬽⌿㙁ⵃ⥅♇", num))
				{
					num2 = 6;
					continue;
				}
				goto IL_0189;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0189;
				default:
					if (false)
					{
					}
					goto IL_00E4;
				}
				break;
			case 5:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("夷夹䠻圽㘿❁\u0743⍅⑇♉", num)))
				{
					num2 = 2;
					continue;
				}
				goto IL_01B7;
			case 6:
				goto IL_00DF;
			case 7:
				if (A_1 == null)
				{
					num2 = 10;
					continue;
				}
				num2 = 1;
				continue;
			case 9:
				goto IL_017F;
			case 10:
				goto IL_01AC;
			case 11:
				goto IL_0054;
			}
			if (A_0 == null)
			{
				num2 = 11;
				continue;
			}
			num2 = 3;
			continue;
			IL_00E4:
			num2 = 5;
			continue;
			IL_0189:
			num2 = 7;
		}
		IL_0054:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
		IL_00DF:
		throw new XmlException();
		IL_017F:
		if (true)
		{
		}
		goto IL_01B7;
		IL_01AC:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬷刹夻嬽㐿", num));
		IL_01B7:
		A_0.MoveToElement();
		A_0.Skip();
	}

	// Token: 0x06004F8E RID: 20366 RVA: 0x00304754 File Offset: 0x00303754
	private sprᱭ.ActivePane ᜍ(string A_0)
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
		return sprᱭ.ᜌ[A_0];
	}

	// Token: 0x06004F8F RID: 20367 RVA: 0x0030479C File Offset: 0x0030379C
	private void \u1712(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 5;
		int num2 = 11;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_01E0;
			case 1:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("娺帼䬾⡀㕂⁄ᝆ⡈╊⡌", num)))
				{
					num2 = 12;
					continue;
				}
				goto IL_01E0;
			case 2:
				if (A_1 == null)
				{
					num2 = 5;
					continue;
				}
				num2 = 6;
				continue;
			case 3:
				goto IL_02A6;
			case 4:
				goto IL_0131;
			case 5:
				goto IL_0125;
			case 6:
				if (A_0.LocalName != RecordTableEnumerator.b("䬺尼儾⑀", num))
				{
					goto IL_01D3;
				}
				num2 = 14;
				continue;
			case 7:
				goto IL_01DE;
			case 8:
				A_1.VerticalSplit = XmlConvert.ToInt32(A_0.Value);
				num2 = 3;
				continue;
			case 9:
				goto IL_0214;
			case 10:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("伺刼伾\u0d40♂⍄㍆\u0a48⹊⅌⍎", num)))
				{
					num2 = 17;
					continue;
				}
				goto IL_0214;
			case 12:
			{
				sprᱭ.ActivePane activePane = (sprᱭ.ActivePane)Enum.Parse(typeof(sprᱭ.ActivePane), A_0.Value, false);
				A_1.ActivePane = (int)activePane;
				num2 = 0;
				continue;
			}
			case 13:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䈺渼伾ⵀ⩂ㅄ", num)))
				{
					num2 = 16;
					continue;
				}
				goto IL_0131;
			case 14:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䌺渼伾ⵀ⩂ㅄ", num)))
				{
					num2 = 8;
					continue;
				}
				goto IL_02A6;
			case 15:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䠺䤼帾㕀♂", num)))
				{
					num2 = 19;
					continue;
				}
				return;
			case 16:
				A_1.HorizontalSplit = XmlConvert.ToInt32(A_0.Value);
				num2 = 4;
				continue;
			case 17:
			{
				string value = A_0.Value;
				A_1.PaneFirstVisible = A_1[value];
				num2 = 9;
				continue;
			}
			case 18:
				goto IL_007B;
			case 19:
			{
				sprṫ sprṫ = A_1.WindowTwo;
				this.ᜀ(sprṫ, A_0.Value);
				num2 = 20;
				continue;
			}
			case 20:
				goto IL_0184;
			}
			if (A_0 == null)
			{
				num2 = 18;
				continue;
			}
			num2 = 2;
			continue;
			IL_0131:
			num2 = 10;
			continue;
			IL_01D3:
			num2 = 7;
			continue;
			IL_02A6:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_01D3;
			default:
				if (false)
				{
				}
				num2 = 13;
				continue;
			}
			IL_01E0:
			num2 = 15;
			continue;
			IL_0214:
			num2 = 1;
		}
		IL_007B:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
		IL_0125:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠺唼娾⑀㝂", num));
		IL_0184:
		return;
		IL_01DE:
		throw new XmlException(RecordTableEnumerator.b("氺似倾⽀⑂敄㽆⑈❊浌㭎ぐ㑒", num));
	}

	// Token: 0x06004F90 RID: 20368 RVA: 0x00304AA0 File Offset: 0x00303AA0
	private void ᜀ(sprṫ A_0, string A_1)
	{
		int num = 11;
		int num2 = 9;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 6;
				continue;
			case 1:
				goto IL_00D0;
			case 2:
				goto IL_0058;
			case 3:
				goto IL_0065;
			case 4:
				if (true)
				{
				}
				num2 = 12;
				continue;
			case 5:
				if (A_1 != null)
				{
					num2 = 4;
					continue;
				}
				goto IL_01BB;
			case 6:
				if (A_1 == RecordTableEnumerator.b("❀ㅂ⩄㵆ⱈ╊Ṍ㽎㵐㩒⅔", num))
				{
					goto IL_00D2;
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
					num2 = 10;
					continue;
				}
				break;
			case 7:
				if (!(A_1 == RecordTableEnumerator.b("㉀㍂⥄⹆㵈", num)))
				{
					num2 = 8;
					continue;
				}
				goto IL_0104;
			case 8:
				num2 = 3;
				continue;
			case 10:
				num2 = 7;
				continue;
			case 11:
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 5;
				continue;
			case 12:
				if (!(A_1 == RecordTableEnumerator.b("❀ㅂ⩄㵆ⱈ╊", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_00F5;
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 11;
			}
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙀⩂⭄⍆♈㱊᥌㡎㹐", num));
		IL_0065:
		goto IL_01BB;
		IL_00D0:
		throw new ArgumentNullException(RecordTableEnumerator.b("㉀㝂⑄㍆ⱈ", num));
		IL_00D2:
		A_0.ᜊ(true);
		A_0.ᜈ(false);
		return;
		IL_00F5:
		A_0.ᜊ(true);
		A_0.ᜈ(true);
		return;
		IL_0104:
		A_0.ᜊ(false);
		A_0.ᜈ(false);
		return;
		IL_01BB:
		throw new XmlException();
	}

	// Token: 0x06004F91 RID: 20369 RVA: 0x00304C70 File Offset: 0x00303C70
	public void ᜁ(XmlReader A_0, XlsChart A_1)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			int num2 = 9;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0246;
				case 1:
					goto IL_0246;
				case 2:
					goto IL_0246;
				case 3:
					goto IL_0246;
				case 4:
					goto IL_04FF;
				case 5:
					goto IL_0246;
				case 6:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 14;
						continue;
					}
					goto IL_01B0;
				}
				case 7:
					goto IL_014F;
				case 8:
					goto IL_0252;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0252;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 10:
					num2 = 6;
					continue;
				case 11:
					if (spr\u22D2.\u177C == null)
					{
						num2 = 17;
						continue;
					}
					goto IL_043A;
				case 12:
					num2 = 24;
					continue;
				case 13:
				{
					string localName;
					int num3;
					if (spr\u22D2.\u177C.TryGetValue(localName, out num3))
					{
						num2 = 12;
						continue;
					}
					goto IL_01B0;
				}
				case 14:
					num2 = 11;
					continue;
				case 15:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 10;
						continue;
					}
					A_0.Skip();
					if (true)
					{
					}
					num2 = 28;
					continue;
				case 16:
					num2 = 27;
					continue;
				case 17:
					spr\u22D2.\u177C = new Dictionary<string, int>(9)
					{
						{
							RecordTableEnumerator.b("あⵄ≆ⱈ㽊ᵌ㵎", num),
							0
						},
						{
							RecordTableEnumerator.b("あⵄ≆ⱈ㽊ᭌ♎㑐\u2452♔", num),
							1
						},
						{
							RecordTableEnumerator.b("㍂⑄⁆ⱈيⱌ㵎㙐㩒㭔\u2456", num),
							2
						},
						{
							RecordTableEnumerator.b("㍂⑄⁆ⱈᡊ⡌㭎\u2450⍒", num),
							3
						},
						{
							RecordTableEnumerator.b("⭂⁄♆ⵈ⹊㽌\u094e㹐㱒⅔㉖⭘", num),
							4
						},
						{
							RecordTableEnumerator.b("❂㝄♆㹈≊⍌⡎", num),
							5
						},
						{
							RecordTableEnumerator.b("⽂⁄⁆⡈⡊㑌\u0b4e⍐㉒≔㹖㝘㱚", num),
							6
						},
						{
							RecordTableEnumerator.b("⽂⁄⁆⡈⡊㑌\u0b4e⍐㉒≔㹖㝘㱚ᕜᥞ", num),
							7
						},
						{
							RecordTableEnumerator.b("あⵄ≆ⱈ㽊ᵌ㵎㹐❒ご㑖ⵘ㉚㉜ㅞ", num),
							8
						}
					};
					num2 = 19;
					continue;
				case 18:
					return;
				case 19:
					goto IL_043A;
				case 20:
					goto IL_0246;
				case 21:
					num2 = 22;
					continue;
				case 22:
				{
					if (A_0.LocalName != RecordTableEnumerator.b("⁂ⵄ♆㭈㽊㹌❎㑐㙒⅔", num))
					{
						num2 = 7;
						continue;
					}
					A_0.Read();
					XlsPageSetupBase pageSetupBase = A_1.PageSetupBase;
					pageSetupBase.IsSettingsNotValid = true;
					num2 = 32;
					continue;
				}
				case 23:
					goto IL_0246;
				case 24:
				{
					int num3;
					switch (num3)
					{
					case 0:
						this.ᜀ(A_0, A_1);
						num2 = 3;
						continue;
					case 1:
						this.ᜄ(A_0, A_1);
						num2 = 26;
						continue;
					case 2:
					{
						XlsPageSetupBase pageSetupBase;
						bool flag = pageSetupBase.IsSettingsNotValid;
						spr\u2306.ᜀ(A_0, A_1.PageSetup, new spr\u1CDC());
						pageSetupBase.IsSettingsNotValid = flag;
						num2 = 0;
						continue;
					}
					case 3:
						spr\u2306.ᜁ(A_0, A_1.PageSetupBase);
						num2 = 20;
						continue;
					case 4:
					{
						XlsPageSetupBase pageSetupBase;
						bool flag = pageSetupBase.IsSettingsNotValid;
						spr\u2306.ᜀ(A_0, A_1.PageSetupBase);
						pageSetupBase.IsSettingsNotValid = flag;
						num2 = 25;
						continue;
					}
					case 5:
						this.ᜀ(A_0, A_1);
						num2 = 2;
						continue;
					case 6:
						this.ᜁ(A_0, A_1);
						num2 = 23;
						continue;
					case 7:
						spr\u2306.ᜀ(A_0, A_1, null);
						num2 = 31;
						continue;
					case 8:
						this.ᜀ(A_0, A_1, RecordTableEnumerator.b("⁂⩄⥆㵈⹊⍌㭎", num));
						num2 = 5;
						continue;
					default:
						num2 = 16;
						continue;
					}
					break;
				}
				case 25:
					goto IL_0246;
				case 26:
					goto IL_0246;
				case 27:
					goto IL_01B0;
				case 28:
					goto IL_0246;
				case 29:
					if (A_1 == null)
					{
						num2 = 4;
						continue;
					}
					goto IL_02B7;
				case 30:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 21;
						continue;
					}
					A_0.Read();
					num2 = 34;
					continue;
				case 31:
					goto IL_0246;
				case 32:
					goto IL_0246;
				case 33:
					goto IL_00E6;
				case 34:
					goto IL_02B7;
				}
				if (A_0 == null)
				{
					num2 = 33;
					continue;
				}
				num2 = 29;
				continue;
				IL_01B0:
				A_0.Skip();
				num2 = 1;
				continue;
				IL_0246:
				num2 = 8;
				continue;
				IL_0252:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 18;
					continue;
				}
				num2 = 15;
				continue;
				IL_02B7:
				num2 = 30;
				continue;
				IL_043A:
				num2 = 13;
			}
			IL_00E6:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⁄♆ⵈ⹊㽌", num));
			IL_014F:
			throw new XmlException(RecordTableEnumerator.b("ᙂ⭄≆ㅈ㭊⡌ⱎ═㙒ㅔ睖⅘㙚ㅜ罞ᕠɢɤ䥦", num));
			IL_04FF:
			throw new ArgumentNullException(RecordTableEnumerator.b("⁂ⵄ♆㭈㽊", num));
		}
		}
	}

	// Token: 0x06004F92 RID: 20370 RVA: 0x003051C8 File Offset: 0x003041C8
	private void ᜀ(XmlReader A_0, XlsChart A_1)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 18;
			XmlReader xmlReader;
			sprវ sprវ;
			string text;
			RelationsCollection relationsCollection;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!(xmlReader.LocalName != RecordTableEnumerator.b("堺唼帾㍀㝂", num)))
					{
						num2 = 9;
						continue;
					}
					num2 = 10;
					continue;
				case 1:
				{
					if (!A_0.MoveToAttribute(RecordTableEnumerator.b("刺夼", num), RecordTableEnumerator.b("区䤼䬾ㅀ祂橄框㩈⡊╌⩎㱐㉒♔祖㙘⭚㡜ㅞᥠ\u0e62।Ŧ٨ᥪl\u0e6eհr孴ᡶ\u0b78ᱺ剼ၾ\ue780\ue582\uec84\ue486\uec88쾊\ue28c\uec8e\ue490ﺒ\uf094練\ued98뒚꾜꾞醠関誤햦첨잪첬\udbae\ud8b0\udcb2\udbb4쒶톸튺춼첾", num)))
					{
						num2 = 13;
						continue;
					}
					string value = A_0.Value;
					sprᦨ sprᦨ = A_1.ᜠ.ᜇ()[value];
					A_1.ᜠ.ᜇ().Remove(value);
					goto IL_0307;
				}
				case 2:
				{
					Size size = this.\u171C(xmlReader);
					A_1.Width = (double)size.Width;
					A_1.Height = (double)size.Height;
					num2 = 6;
					continue;
				}
				case 3:
					if (A_1 == null)
					{
						num2 = 7;
						continue;
					}
					num2 = 15;
					continue;
				case 4:
					goto IL_0084;
				case 5:
				{
					sprᦨ sprᦨ;
					if (sprᦨ == null)
					{
						num2 = 11;
						continue;
					}
					sprᦨ.ᜂ();
					sprវ = A_1.ᜠ.ᜋ();
					text = A_1.ᜠ.ᜉ().ᜇ();
					string text2;
					sprវ.ᜀ(text, out text2);
					xmlReader = sprវ.ᜂ(sprᦨ, text2, out text);
					string text3 = sprវ.ᜁ(text);
					relationsCollection = sprវ.ᜇ(text3);
					num2 = 16;
					continue;
				}
				case 6:
					goto IL_019E;
				case 7:
					goto IL_0140;
				case 8:
					goto IL_019E;
				case 9:
					goto IL_01D5;
				case 10:
					if (xmlReader.NodeType != XmlNodeType.Element)
					{
						goto IL_0222;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0307;
					default:
						if (false)
						{
						}
						num2 = 12;
						continue;
					}
					break;
				case 11:
					goto IL_0325;
				case 12:
					num2 = 14;
					continue;
				case 13:
					goto IL_02D8;
				case 14:
					if (xmlReader.LocalName == RecordTableEnumerator.b("娺弼䰾⹀⽂い㍆ⱈ\u0a4a⍌ⱎ㥐㱒❔", num))
					{
						num2 = 2;
						continue;
					}
					goto IL_0222;
				case 15:
					if (A_0.LocalName != RecordTableEnumerator.b("强似帾㙀⩂⭄⁆", num))
					{
						num2 = 17;
						continue;
					}
					num2 = 1;
					continue;
				case 16:
					goto IL_019E;
				case 17:
					goto IL_0220;
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 3;
				continue;
				IL_019E:
				num2 = 0;
				continue;
				IL_0222:
				xmlReader.Read();
				num2 = 8;
				continue;
				IL_0307:
				num2 = 5;
			}
			IL_0084:
			throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
			IL_0140:
			throw new ArgumentNullException(RecordTableEnumerator.b("堺唼帾㍀㝂", num));
			IL_01D5:
			this.ᜀ(xmlReader, A_1, relationsCollection, sprវ, text);
			return;
			IL_0220:
			throw new XmlException(RecordTableEnumerator.b("渺匼娾㥀㍂⁄⑆㵈⹊⥌潎⥐㹒㥔睖ⵘ㩚㩜煞", num));
			IL_02D8:
			throw new XmlException();
			IL_0325:
			if (true)
			{
			}
			throw new XmlException();
		}
		}
	}

	// Token: 0x06004F93 RID: 20371 RVA: 0x00305510 File Offset: 0x00304510
	private Size \u171C(XmlReader A_0)
	{
		int num = 18;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!(A_0.LocalName != RecordTableEnumerator.b("ⵇ㉉㡋", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_0058;
			case 1:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0058;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 3:
				goto IL_0056;
			}
			IL_002B:
			num2 = 0;
			continue;
			goto IL_002B;
			IL_0058:
			A_0.Read();
			num2 = 1;
		}
		IL_0056:
		return this.\u1719(A_0);
	}

	// Token: 0x06004F94 RID: 20372 RVA: 0x003055C0 File Offset: 0x003045C0
	private void ᜀ(XmlReader A_0, XlsChart A_1, RelationsCollection A_2, sprវ A_3, string A_4)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			RelationsCollection relationsCollection;
			string value;
			XmlReader xmlReader;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_013D;
				case 1:
				{
					IEnumerator enumerator = relationsCollection.GetEnumerator();
					num2 = 4;
					continue;
				}
				case 2:
					A_1.Relations.ItemPath = relationsCollection.ItemPath;
					num2 = 6;
					continue;
				case 3:
					goto IL_007C;
				case 4:
					goto IL_007C;
				case 5:
				{
					IEnumerator enumerator;
					if (!enumerator.MoveNext())
					{
						num2 = 2;
						continue;
					}
					object obj = enumerator.Current;
					KeyValuePair<string, sprᦨ> keyValuePair = (KeyValuePair<string, sprᦨ>)obj;
					A_1.Relations[keyValuePair.Key] = keyValuePair.Value;
					num2 = 3;
					continue;
				}
				case 6:
					goto IL_00D7;
				case 8:
					goto IL_007A;
				}
				if (!A_0.MoveToAttribute(RecordTableEnumerator.b("吼嬾", num), RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㑚ⵜ㩞འ᭢ࡤ୦ཨѪὬɮၰݲٴ奶ᙸॺ\u1a7c偾\uee80\ue582\ue384\uee86\uea88\uee8a즌\ue08e\uf290\ue692\uf894\uf296\uf798\uef9a늜궞醠鎢鎤袦\udba8캪솬캮얰\udab2\udab4\ud9b6쪸펺풼쾾닀", num)))
				{
					num2 = 8;
					continue;
				}
				value = A_0.Value;
				sprᦨ sprᦨ = A_2[value];
				string text;
				sprវ.ᜀ(A_4, out text);
				string text2;
				xmlReader = A_3.ᜂ(sprᦨ, text, out text2);
				string text3 = sprវ.ᜁ(text2);
				relationsCollection = A_3.ᜇ(text3);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_013D;
				default:
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				IL_007C:
				num2 = 5;
				continue;
				IL_013D:
				if (relationsCollection == null)
				{
					goto IL_0196;
				}
				if (true)
				{
				}
				num2 = 1;
			}
			IL_007A:
			throw new XmlException();
			IL_00D7:
			IL_0196:
			ChartParser chartParser = new ChartParser(this.ᜉ);
			chartParser.ParseChart(xmlReader, A_1, relationsCollection);
			A_3.\u1714().ᜀ(A_4);
			A_2.Remove(value);
			return;
		}
		}
	}

	// Token: 0x06004F95 RID: 20373 RVA: 0x0030579C File Offset: 0x0030479C
	private void ᜑ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 8;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00C4;
			case 1:
				A_1.DefaultRowHeight = XmlConvert.ToDouble(A_0.Value);
				num2 = 8;
				continue;
			case 2:
				A_1.BaseColumnWidth = (int)XmlConvert.ToInt16(A_0.Value);
				num2 = 6;
				continue;
			case 3:
				goto IL_0168;
			case 4:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("娽┿⑁╃㍅⑇㹉ṋ⅍❏ᩑㅓ㽕㽗㉙⡛", num)))
				{
					num2 = 1;
					continue;
				}
				goto IL_0285;
			case 6:
				goto IL_0230;
			case 7:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("尽ℿㅁ⅃Յ❇♉ᭋ❍㑏♑㱓", num)))
				{
					num2 = 2;
					continue;
				}
				goto IL_0230;
			case 8:
				goto IL_0285;
			case 9:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("儽㔿㙁⡃⽅♇⽉K⭍♏㝑㡓ᕕ㝗㙙", num)))
				{
					num2 = 17;
					continue;
				}
				goto IL_00C4;
			case 10:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 4;
				continue;
			case 11:
				goto IL_0280;
			case 12:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䨽⠿⭁❃ⵅ᱇╉㱋", num)))
				{
					num2 = 13;
					continue;
				}
				goto IL_0352;
			case 13:
				A_1.IsThickTop = XmlConvert.ToBoolean(A_0.Value);
				num2 = 11;
				continue;
			case 14:
				A_1.OutlineLevelRow = XmlConvert.ToByte(A_0.Value);
				num2 = 18;
				continue;
			case 15:
				A_1.CustomHeight = XmlConvert.ToBoolean(A_0.Value);
				num2 = 16;
				continue;
			case 16:
				goto IL_01C2;
			case 17:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0254;
				default:
					if (false)
					{
					}
					A_1.OutlineLevelColumn = XmlConvert.ToByte(A_0.Value);
					num2 = 0;
					continue;
				}
				break;
			case 18:
				goto IL_0090;
			case 19:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("儽㔿㙁⡃⽅♇⽉K⭍♏㝑㡓ѕ㝗ⵙ", num)))
				{
					num2 = 14;
					continue;
				}
				goto IL_0090;
			case 20:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("崽㔿ㅁぃ⥅╇ɉ⥋❍㝏㩑⁓", num)))
				{
					num2 = 15;
					continue;
				}
				goto IL_01C2;
			case 21:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䨽⠿⭁❃ⵅ\u0a47╉㡋㩍㽏㽑", num)))
				{
					goto IL_0254;
				}
				goto IL_018E;
			case 22:
				A_1.IsThickBottom = XmlConvert.ToBoolean(A_0.Value);
				num2 = 24;
				continue;
			case 23:
				goto IL_008B;
			case 24:
				goto IL_018E;
			}
			if (A_0 == null)
			{
				num2 = 23;
				continue;
			}
			num2 = 10;
			continue;
			IL_0090:
			num2 = 7;
			continue;
			IL_00C4:
			if (true)
			{
			}
			num2 = 19;
			continue;
			IL_018E:
			num2 = 12;
			continue;
			IL_01C2:
			num2 = 9;
			continue;
			IL_0230:
			num2 = 21;
			continue;
			IL_0254:
			num2 = 22;
			continue;
			IL_0285:
			A_1.CustomHeight = false;
			num2 = 20;
		}
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
		IL_0168:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴽⠿❁⅃㉅", num));
		IL_0280:
		IL_0352:
		A_0.MoveToElement();
	}

	// Token: 0x06004F96 RID: 20374 RVA: 0x00305B04 File Offset: 0x00304B04
	private void ᜐ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 17;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					num2 = 5;
					continue;
				}
				num2 = 4;
				continue;
			case 1:
				goto IL_004B;
			case 2:
				goto IL_00D7;
			case 3:
				A_1.IsZeroHeight = XmlConvert.ToBoolean(A_0.Value);
				(A_1.PageSetup as XlsPageSetup).DefaultRowHeightFlag = false;
				num2 = 2;
				continue;
			case 4:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㵆ⱈ㥊≌ݎ㑐㩒㉔㽖ⵘ", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_00F7;
			case 5:
				goto IL_00F5;
			case 6:
				if (true)
				{
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 1;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_004B:
		IL_0096:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕆ⱈ⩊⥌⩎⍐", num));
		IL_00D7:
		goto IL_00F7;
		IL_00F5:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑆ⅈ⹊⡌㭎", num));
		IL_00F7:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0096;
		default:
			if (false)
			{
			}
			A_0.MoveToElement();
			return;
		}
	}

	// Token: 0x06004F97 RID: 20375 RVA: 0x00305C2C File Offset: 0x00304C2C
	public void \u1717(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 18;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0139;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 1:
				goto IL_00C3;
			case 2:
				goto IL_00BE;
			case 3:
				this.ᜃ(A_0, A_1);
				num2 = 8;
				continue;
			case 4:
				if (A_0.LocalName == RecordTableEnumerator.b("╇⽉㹋⥍㕏ᅑㅓ㩕㑗⥙", num))
				{
					num2 = 6;
					continue;
				}
				return;
			case 5:
				goto IL_00C3;
			case 6:
				A_0.Read();
				num2 = 1;
				continue;
			case 7:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 15;
					continue;
				}
				num2 = 13;
				continue;
			case 8:
				goto IL_00C3;
			case 9:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 12;
					continue;
				}
				return;
			case 10:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 9;
				continue;
			case 11:
				return;
			case 12:
				goto IL_0139;
			case 13:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 3;
					continue;
				}
				A_0.Read();
				num2 = 5;
				continue;
			case 14:
				goto IL_0080;
			case 15:
				A_0.Read();
				if (true)
				{
				}
				num2 = 11;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 14;
				continue;
			}
			num2 = 10;
			continue;
			IL_00C3:
			num2 = 7;
			continue;
			IL_0139:
			num2 = 4;
		}
		IL_0080:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩇⽉ⵋ⩍㕏⁑", num));
		IL_00BE:
		throw new ArgumentNullException(RecordTableEnumerator.b("㭇≉⥋⭍\u244f", num));
	}

	// Token: 0x06004F98 RID: 20376 RVA: 0x00305E08 File Offset: 0x00304E08
	public void ᜫ(XmlReader A_0)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num3;
			List<string> list;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_013C:
				int num2;
				int count;
				if (num2 >= count)
				{
					num3 = 0;
				}
				else
				{
					INameRanges names;
					XlsName xlsName = (XlsName)names[num2];
					xlsName.ᜀ(this.ᜊ.ᜃ(list[num2]));
					num2++;
					num3 = 13;
				}
				break;
			}
			default:
				if (false)
				{
				}
				num3 = 8;
				break;
			}
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_01A2;
				case 1:
					A_0.Read();
					list = new List<string>();
					num3 = 12;
					continue;
				case 2:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num3 = 3;
						continue;
					}
					goto IL_0241;
				case 3:
				{
					string text = this.\u1716(A_0);
					list.Add(text);
					if (true)
					{
					}
					num3 = 16;
					continue;
				}
				case 4:
					if (!A_0.IsEmptyElement)
					{
						num3 = 1;
						continue;
					}
					goto IL_01A2;
				case 5:
				{
					INameRanges names = this.ᜉ.Names;
					int num2 = 0;
					int count = list.Count;
					num3 = 9;
					continue;
				}
				case 6:
					goto IL_017B;
				case 7:
					num3 = 4;
					continue;
				case 9:
					goto IL_0130;
				case 10:
					num3 = 19;
					continue;
				case 11:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num3 = 5;
						continue;
					}
					num3 = 2;
					continue;
				case 12:
					goto IL_017B;
				case 13:
					goto IL_0130;
				case 14:
					goto IL_00A4;
				case 15:
					return;
				case 16:
					goto IL_0241;
				case 17:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num3 = 10;
						continue;
					}
					return;
				case 18:
					goto IL_013C;
				case 19:
					if (A_0.LocalName == RecordTableEnumerator.b("╀♂⍄⹆❈⹊⥌Ŏぐ㹒ご\u2456", num))
					{
						num3 = 7;
						continue;
					}
					return;
				}
				if (A_0 == null)
				{
					num3 = 14;
					continue;
				}
				num3 = 17;
				continue;
				IL_0130:
				num3 = 18;
				continue;
				IL_017B:
				num3 = 11;
				continue;
				IL_01A2:
				A_0.Read();
				num3 = 15;
				continue;
				IL_0241:
				A_0.Read();
				num3 = 6;
			}
			IL_00A4:
			throw new ArgumentNullException(RecordTableEnumerator.b("㍀♂⑄⍆ⱈ㥊", num));
		}
		}
	}

	// Token: 0x06004F99 RID: 20377 RVA: 0x003060AC File Offset: 0x003050AC
	public List<int> ᜀ(XmlReader A_0, ref Stream A_1)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			List<int> list5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0193;
				case 2:
					goto IL_0173;
				case 3:
				{
					bool flag;
					if (flag)
					{
						num2 = 14;
						continue;
					}
					goto IL_0205;
				}
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_021E;
					default:
						if (false)
						{
						}
						num2 = 31;
						continue;
					}
					break;
				case 5:
					goto IL_00CE;
				case 6:
					goto IL_0193;
				case 7:
					if (spr\u22D2.\u177D == null)
					{
						num2 = 19;
						continue;
					}
					goto IL_022F;
				case 8:
					goto IL_0193;
				case 9:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 27;
						continue;
					}
					A_0.Read();
					num2 = 16;
					continue;
				case 10:
					num2 = 12;
					continue;
				case 11:
					goto IL_0205;
				case 12:
				{
					int num3;
					switch (num3)
					{
					case 0:
						this.ᜑ(A_0);
						num2 = 22;
						continue;
					case 1:
					{
						List<int> list = this.\u1715(A_0);
						num2 = 34;
						continue;
					}
					case 2:
					{
						List<XlsFill> list2 = this.ᜎ(A_0);
						num2 = 30;
						continue;
					}
					case 3:
					{
						List<XlsBordersCollection> list3 = this.ᜉ(A_0);
						num2 = 20;
						continue;
					}
					case 4:
					{
						List<int> list;
						List<XlsFill> list2;
						List<XlsBordersCollection> list3;
						List<int> list4 = this.ᜀ(A_0, list, list2, list3);
						num2 = 32;
						continue;
					}
					case 5:
					{
						List<int> list;
						List<XlsFill> list2;
						List<XlsBordersCollection> list3;
						List<int> list4;
						list5 = this.ᜀ(A_0, list, list2, list3, list4);
						num2 = 0;
						continue;
					}
					case 6:
					{
						List<int> list4;
						this.ᜂ(A_0, list4);
						num2 = 8;
						continue;
					}
					case 7:
					{
						A_1 = new MemoryStream();
						StreamWriter streamWriter = new StreamWriter(A_1);
						XmlWriter xmlWriter = UtilityMethods.ᜀ(streamWriter);
						xmlWriter.WriteNode(A_0, false);
						xmlWriter.Flush();
						bool flag = false;
						num2 = 6;
						continue;
					}
					case 8:
					{
						this.ᜉ.CustomTableStylesStream = ShapeParser.ReadNodeAsStream(A_0);
						bool flag = false;
						num2 = 25;
						continue;
					}
					case 9:
						this.ᜆ(A_0);
						num2 = 28;
						continue;
					case 10:
					{
						this.\u171B(A_0);
						bool flag = false;
						num2 = 35;
						continue;
					}
					default:
						num2 = 4;
						continue;
					}
					break;
				}
				case 13:
				{
					int num3;
					string localName;
					if (spr\u22D2.\u177D.TryGetValue(localName, out num3))
					{
						num2 = 10;
						continue;
					}
					goto IL_01F9;
				}
				case 14:
					A_0.Read();
					num2 = 11;
					continue;
				case 15:
					num2 = 33;
					continue;
				case 16:
					goto IL_04EA;
				case 17:
					num2 = 7;
					continue;
				case 18:
				{
					if (A_0.LocalName != RecordTableEnumerator.b("伻䨽㤿⹁⅃ᕅ⁇⽉⥋㩍", num))
					{
						num2 = 2;
						continue;
					}
					List<int> list = null;
					List<XlsBordersCollection> list3 = null;
					List<XlsFill> list2 = null;
					List<int> list4 = null;
					list5 = null;
					A_0.Read();
					num2 = 24;
					continue;
				}
				case 19:
					spr\u22D2.\u177D = new Dictionary<string, int>(11)
					{
						{
							RecordTableEnumerator.b("刻䬽ⴿс⥃㉅㭇", num),
							0
						},
						{
							RecordTableEnumerator.b("娻儽⸿㙁㝃", num),
							1
						},
						{
							RecordTableEnumerator.b("娻圽ⰿ⹁㝃", num),
							2
						},
						{
							RecordTableEnumerator.b("帻儽㈿♁⅃㑅㭇", num),
							3
						},
						{
							RecordTableEnumerator.b("弻嬽ⰿ⹁ᝃ㉅ㅇ♉⥋ᙍ㙏⅑", num),
							4
						},
						{
							RecordTableEnumerator.b("弻嬽ⰿ⹁᱃⁅㭇", num),
							5
						},
						{
							RecordTableEnumerator.b("弻嬽ⰿ⹁ᝃ㉅ㅇ♉⥋㵍", num),
							6
						},
						{
							RecordTableEnumerator.b("堻䘽☿ㅁ", num),
							7
						},
						{
							RecordTableEnumerator.b("䠻弽∿⹁⅃ᕅ㱇㍉⁋⭍⍏", num),
							8
						},
						{
							RecordTableEnumerator.b("弻儽ⰿⵁ㙃㕅", num),
							9
						},
						{
							RecordTableEnumerator.b("夻䘽㐿แ㝃㉅", num),
							10
						}
					};
					num2 = 21;
					continue;
				case 20:
					goto IL_0193;
				case 21:
					goto IL_022F;
				case 22:
					goto IL_0193;
				case 23:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 15;
						continue;
					}
					goto IL_0193;
				case 24:
					goto IL_0205;
				case 25:
					goto IL_0193;
				case 26:
				{
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						goto IL_021E;
					}
					bool flag = true;
					num2 = 23;
					continue;
				}
				case 27:
					num2 = 18;
					continue;
				case 28:
					goto IL_0193;
				case 29:
					goto IL_022A;
				case 30:
					goto IL_0193;
				case 31:
					goto IL_03B7;
				case 32:
					goto IL_0193;
				case 33:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 17;
						continue;
					}
					goto IL_01F9;
				}
				case 34:
					goto IL_0193;
				case 35:
					goto IL_0193;
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				goto IL_04EA;
				IL_0193:
				num2 = 3;
				continue;
				IL_0205:
				num2 = 26;
				continue;
				IL_021E:
				num2 = 29;
				continue;
				IL_022F:
				num2 = 13;
				continue;
				IL_04EA:
				num2 = 9;
			}
			IL_00CE:
			throw new ArgumentNullException(RecordTableEnumerator.b("主嬽ℿ♁⅃㑅", num));
			IL_0173:
			if (true)
			{
			}
			throw new XmlException(RecordTableEnumerator.b("椻倽┿㩁㑃⍅⭇㹉⥋⩍灏⩑㥓㩕硗⹙㵛㥝䁟", num) + A_0.Name);
			IL_01F9:
			throw new NotImplementedException(A_0.LocalName);
			IL_022A:
			AddtionalFormatWrapper addtionalFormatWrapper = (AddtionalFormatWrapper)this.ᜉ.InnerStyles[RecordTableEnumerator.b("爻儽㈿⽁╃⩅", num)];
			spr\u192F spr_u192F = addtionalFormatWrapper.Wrapped.ᜭ();
			spr_u192F = this.ᜉ.InnerExtFormats.ᜁ(spr_u192F);
			this.ᜉ.DefaultXFIndex = spr_u192F.ᜠ();
			return list5;
			IL_03B7:
			goto IL_01F9;
		}
		}
	}

	// Token: 0x06004F9A RID: 20378 RVA: 0x003066A8 File Offset: 0x003056A8
	private void \u171B(XmlReader A_0)
	{
		int num = 16;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				if (!(A_0.LocalName != RecordTableEnumerator.b("⍅ぇ㹉K㵍\u244f", num)))
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_00A5;
					}
				}
				num2 = 2;
				continue;
			case 2:
				goto IL_0079;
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
		throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⭉⡋⭍≏", num));
		IL_0079:
		throw new XmlException();
		IL_00A5:
		if (false)
		{
		}
		Stream stream = ShapeParser.ReadNodeAsStream(A_0, true);
		this.ᜉ.DataHolder.ᜀ(stream);
	}

	// Token: 0x06004F9B RID: 20379 RVA: 0x0030677C File Offset: 0x0030577C
	public Dictionary<int, int> ᜤ(XmlReader A_0)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 9;
			Dictionary<int, int> dictionary;
			int num3;
			SSTDictionary sstdictionary;
			for (;;)
			{
				XmlReader xmlReader;
				switch (num2)
				{
				case 0:
				{
					int num4;
					dictionary[num3] = num4;
					num2 = 2;
					continue;
				}
				case 1:
					if (xmlReader.NodeType != XmlNodeType.EndElement)
					{
						num2 = 6;
						continue;
					}
					goto IL_02D3;
				case 2:
					goto IL_01F5;
				case 3:
					goto IL_01CB;
				case 4:
				{
					int num4 = this.ᜭ(xmlReader);
					num2 = 20;
					continue;
				}
				case 5:
					goto IL_01C9;
				case 6:
					num2 = 17;
					continue;
				case 7:
					goto IL_0205;
				case 8:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 16;
						continue;
					}
					A_0.Read();
					num2 = 11;
					continue;
				case 10:
					goto IL_0185;
				case 11:
					goto IL_00E2;
				case 12:
					if (xmlReader.LocalName == RecordTableEnumerator.b("丼嘾", num))
					{
						num2 = 4;
						continue;
					}
					goto IL_0108;
				case 13:
					if (A_0.LocalName != RecordTableEnumerator.b("丼䰾㕀", num))
					{
						num2 = 5;
						continue;
					}
					num2 = 19;
					continue;
				case 14:
					goto IL_0252;
				case 15:
					goto IL_01CB;
				case 16:
					num2 = 13;
					continue;
				case 17:
					if (xmlReader.NodeType == XmlNodeType.None)
					{
						num2 = 10;
						continue;
					}
					if (true)
					{
					}
					num2 = 12;
					continue;
				case 18:
					goto IL_0089;
				case 19:
					if (A_0.IsEmptyElement)
					{
						num2 = 14;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0205;
					default:
						if (false)
						{
						}
						this.ᜉ.SSTStream = ShapeParser.ReadNodeAsStream(A_0);
						this.ᜉ.SSTStream.Position = 0L;
						xmlReader = UtilityMethods.ᜀ(this.ᜉ.SSTStream);
						xmlReader.Read();
						num3 = 0;
						dictionary = new Dictionary<int, int>();
						sstdictionary = this.ᜉ.InnerSST;
						num2 = 3;
						continue;
					}
					break;
				case 20:
				{
					int num4;
					if (num3 != num4)
					{
						num2 = 0;
						continue;
					}
					goto IL_01F5;
				}
				}
				if (A_0 == null)
				{
					num2 = 18;
					continue;
				}
				IL_00E2:
				num2 = 8;
				continue;
				IL_0108:
				xmlReader.Skip();
				num2 = 15;
				continue;
				IL_0205:
				goto IL_0108;
				IL_01CB:
				num2 = 1;
				continue;
				IL_01F5:
				num3++;
				num2 = 7;
			}
			IL_0089:
			throw new ArgumentNullException(RecordTableEnumerator.b("似娾\u2040❂⁄㕆", num));
			IL_0185:
			goto IL_02D3;
			IL_01C9:
			throw new XmlException(RecordTableEnumerator.b("似娾\u2040❂⁄㕆", num));
			IL_0252:
			return null;
			IL_02D3:
			sstdictionary.UpdateRefCounts(num3);
			return dictionary;
		}
		}
	}

	// Token: 0x06004F9C RID: 20380 RVA: 0x00306A64 File Offset: 0x00305A64
	public int ᜭ(XmlReader A_0)
	{
		int num = 11;
		int num2 = 1;
		int num3;
		for (;;)
		{
			bool flag;
			switch (num2)
			{
			case 0:
				num2 = 17;
				continue;
			case 2:
				num3 = this.ᜉ.InnerSST.AddIncrease(string.Empty, false);
				A_0.Skip();
				num2 = 6;
				continue;
			case 3:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("㍀", num)))
				{
					num2 = 13;
					continue;
				}
				num3 = this.ᜬ(A_0);
				num2 = 8;
				continue;
			}
			case 4:
				goto IL_00F5;
			case 5:
				if (A_0.IsEmptyElement)
				{
					num2 = 2;
					continue;
				}
				goto IL_0168;
			case 6:
				return num3;
			case 7:
				goto IL_01EA;
			case 8:
				goto IL_0168;
			case 9:
				num2 = 3;
				continue;
			case 10:
				goto IL_0168;
			case 11:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 18;
					continue;
				}
				num2 = 16;
				continue;
			case 12:
				goto IL_007B;
			case 13:
				num2 = 7;
				continue;
			case 14:
				num2 = 15;
				continue;
			case 15:
				if (A_0.LocalName != RecordTableEnumerator.b("⡀あ", num))
				{
					num2 = 4;
					continue;
				}
				goto IL_0234;
			case 16:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 0;
					continue;
				}
				goto IL_01EA;
			}
			case 17:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("㕀", num)))
				{
					num2 = 9;
					continue;
				}
				num3 = this.ᜂ(A_0, flag);
				num2 = 10;
				continue;
			}
			case 18:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_010F;
				default:
					goto IL_01A6;
				}
				break;
			case 19:
				goto IL_0168;
			case 20:
				if (A_0.LocalName != RecordTableEnumerator.b("㉀⩂", num))
				{
					num2 = 14;
					continue;
				}
				goto IL_0234;
			}
			if (A_0 == null)
			{
				num2 = 12;
				continue;
			}
			IL_010F:
			num2 = 20;
			continue;
			IL_0168:
			if (true)
			{
			}
			num2 = 11;
			continue;
			IL_01EA:
			A_0.Skip();
			num2 = 19;
			continue;
			IL_0234:
			flag = A_0.LocalName == RecordTableEnumerator.b("⡀あ", num);
			num3 = -1;
			A_0.Read();
			num2 = 5;
		}
		IL_007B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㍀♂⑄⍆ⱈ㥊", num));
		IL_00F5:
		throw new XmlException(RecordTableEnumerator.b("㍀♂⑄⍆ⱈ㥊", num));
		IL_01A6:
		if (false)
		{
		}
		return num3;
	}

	// Token: 0x06004F9D RID: 20381 RVA: 0x00306D2C File Offset: 0x00305D2C
	internal int ᜀ(XmlReader A_0, out string A_1)
	{
		int num = 10;
		if (true)
		{
		}
		int num2 = 20;
		int num3;
		for (;;)
		{
			bool flag;
			switch (num2)
			{
			case 0:
				goto IL_0083;
			case 1:
				goto IL_0171;
			case 2:
				num3 = this.ᜉ.InnerSST.AddIncrease(string.Empty, false);
				A_0.Skip();
				num2 = 4;
				continue;
			case 3:
				if (A_0.LocalName != RecordTableEnumerator.b("⤿ㅁ", num))
				{
					num2 = 8;
					continue;
				}
				goto IL_0235;
			case 4:
				return num3;
			case 5:
				goto IL_0171;
			case 6:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("㈿", num)))
				{
					num2 = 12;
					continue;
				}
				num3 = this.ᜬ(A_0);
				num2 = 5;
				continue;
			}
			case 7:
				num2 = 6;
				continue;
			case 8:
				goto IL_00FD;
			case 9:
				goto IL_0171;
			case 10:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 14;
					continue;
				}
				goto IL_01EB;
			}
			case 11:
				if (A_0.LocalName != RecordTableEnumerator.b("㌿⭁", num))
				{
					num2 = 15;
					continue;
				}
				goto IL_0235;
			case 12:
				num2 = 16;
				continue;
			case 13:
				if (A_0.IsEmptyElement)
				{
					num2 = 2;
					continue;
				}
				goto IL_0171;
			case 14:
				num2 = 17;
				continue;
			case 15:
				num2 = 3;
				continue;
			case 16:
				goto IL_01EB;
			case 17:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("㐿", num)))
				{
					num2 = 7;
					continue;
				}
				num3 = this.ᜀ(A_0, flag, out A_1);
				num2 = 9;
				continue;
			}
			case 18:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 19;
					continue;
				}
				num2 = 10;
				continue;
			case 19:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0117;
				default:
					goto IL_01A7;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			IL_0117:
			num2 = 11;
			continue;
			IL_0171:
			num2 = 18;
			continue;
			IL_01EB:
			A_0.Skip();
			num2 = 1;
			continue;
			IL_0235:
			flag = A_0.LocalName == RecordTableEnumerator.b("⤿ㅁ", num);
			num3 = -1;
			A_0.Read();
			A_1 = string.Empty;
			num2 = 13;
		}
		IL_0083:
		throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
		IL_00FD:
		throw new XmlException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
		IL_01A7:
		if (false)
		{
		}
		return num3;
	}

	// Token: 0x06004F9E RID: 20382 RVA: 0x00306FFC File Offset: 0x00305FFC
	public void ᜀ(XmlReader A_0, ShapeCollectionBase A_1, RelationsCollection A_2, string A_3)
	{
		int num = 16;
		int num2 = 16;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 24;
				continue;
			case 1:
				goto IL_0231;
			case 2:
				goto IL_015F;
			case 3:
				if (A_0.NodeType != XmlNodeType.EndElement)
				{
					if (true)
					{
					}
					num2 = 4;
					continue;
				}
				return;
			case 4:
				num2 = 12;
				continue;
			case 5:
				goto IL_015F;
			case 6:
				goto IL_015F;
			case 7:
			{
				if (A_0.LocalName != RecordTableEnumerator.b("㹅╇♉", num))
				{
					num2 = 13;
					continue;
				}
				A_0.Read();
				Dictionary<string, XlsShape> dictionary = new Dictionary<string, XlsShape>();
				Stream stream = null;
				num2 = 2;
				continue;
			}
			case 8:
				if (A_0.NodeType != XmlNodeType.None)
				{
					num2 = 9;
					continue;
				}
				goto IL_01C3;
			case 9:
				goto IL_00F9;
			case 10:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_02CB;
				default:
					if (false)
					{
					}
					num2 = 17;
					continue;
				}
				break;
			case 11:
				goto IL_0367;
			case 12:
				if (A_0.EOF)
				{
					num2 = 1;
					continue;
				}
				num2 = 23;
				continue;
			case 13:
				goto IL_01F4;
			case 14:
				goto IL_015F;
			case 15:
				num2 = 20;
				continue;
			case 17:
				goto IL_0120;
			case 18:
				goto IL_015F;
			case 19:
				goto IL_00A9;
			case 20:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("㕅⁇⭉㱋⭍\u244f⭑\u2453㍕", num)))
				{
					num2 = 0;
					continue;
				}
				Dictionary<string, XlsShape> dictionary;
				Stream stream;
				this.ᜀ(A_0, A_1, dictionary, stream);
				num2 = 5;
				continue;
			}
			case 21:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 15;
					continue;
				}
				goto IL_0120;
			}
			case 22:
				if (A_1 == null)
				{
					num2 = 11;
					continue;
				}
				goto IL_00F9;
			case 23:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					goto IL_02CB;
				}
				A_0.Read();
				num2 = 14;
				continue;
			case 24:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("㕅⁇⭉㱋⭍", num)))
				{
					num2 = 29;
					continue;
				}
				Dictionary<string, XlsShape> dictionary;
				this.ᜀ(A_0, dictionary, A_2, A_3);
				num2 = 18;
				continue;
			}
			case 25:
				num2 = 21;
				continue;
			case 26:
				goto IL_01C3;
			case 27:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 26;
					continue;
				}
				A_0.Read();
				num2 = 8;
				continue;
			case 28:
				goto IL_015F;
			case 29:
				num2 = 30;
				continue;
			case 30:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("㕅⁇⭉㱋⭍㱏㍑ⵓ㥕ⵗ⹙", num)))
				{
					num2 = 10;
					continue;
				}
				Stream stream = ShapeParser.ReadNodeAsStream(A_0);
				stream.Position = 0L;
				num2 = 28;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 19;
				continue;
			}
			num2 = 22;
			continue;
			IL_00F9:
			num2 = 27;
			continue;
			IL_0120:
			A_0.Skip();
			num2 = 6;
			continue;
			IL_015F:
			num2 = 3;
			continue;
			IL_01C3:
			num2 = 7;
			continue;
			IL_02CB:
			num2 = 25;
		}
		IL_00A9:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⭉⡋⭍≏", num));
		IL_01F4:
		throw new XmlException(RecordTableEnumerator.b("ፅ♇⽉㑋㹍㕏ㅑ⁓㍕㱗穙⡛㽝ݟ", num));
		IL_0231:
		return;
		IL_0367:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕅⁇⽉⥋㩍", num));
	}

	// Token: 0x06004F9F RID: 20383 RVA: 0x003073AC File Offset: 0x003063AC
	public RelationsCollection ᜧ(XmlReader A_0)
	{
		int num = 0;
		int num2 = 5;
		for (;;)
		{
			RelationsCollection relationsCollection;
			switch (num2)
			{
			case 0:
				goto IL_012F;
			case 1:
				if (true)
				{
				}
				num2 = 8;
				continue;
			case 2:
				return relationsCollection;
			case 3:
				goto IL_012F;
			case 4:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 2;
					continue;
				}
				num2 = 14;
				continue;
			case 6:
				num2 = 10;
				continue;
			case 7:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					goto IL_018A;
				}
				A_0.Read();
				num2 = 12;
				continue;
			case 8:
				if (A_0.LocalName != RecordTableEnumerator.b("搵崷嘹崻䨽⤿ⵁ⩃㕅⁇⍉㱋㵍", num))
				{
					num2 = 16;
					continue;
				}
				A_0.Read();
				num2 = 3;
				continue;
			case 9:
				goto IL_0173;
			case 10:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_018A;
				default:
					if (false)
					{
					}
					if (A_0.LocalName == RecordTableEnumerator.b("搵崷嘹崻䨽⤿ⵁ⩃㕅⁇⍉㱋", num))
					{
						num2 = 15;
						continue;
					}
					goto IL_0197;
				}
				break;
			case 11:
				goto IL_0068;
			case 12:
				goto IL_0173;
			case 13:
				goto IL_00A9;
			case 14:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 6;
					continue;
				}
				goto IL_00A9;
			case 15:
				spr\u2306.ᜂ(A_0, relationsCollection);
				num2 = 13;
				continue;
			case 16:
				goto IL_022D;
			}
			if (A_0 == null)
			{
				num2 = 11;
				continue;
			}
			relationsCollection = new RelationsCollection();
			num2 = 9;
			continue;
			IL_00A9:
			A_0.Read();
			num2 = 0;
			continue;
			IL_012F:
			num2 = 4;
			continue;
			IL_0173:
			num2 = 7;
			continue;
			IL_018A:
			num2 = 1;
		}
		IL_0068:
		throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷嬹堻嬽㈿", num));
		IL_0197:
		throw new XmlException(RecordTableEnumerator.b("挵嘷弹䐻丽┿⅁ぃ⍅ⱇ橉㡋⽍㝏牑", num) + A_0.Value);
		IL_022D:
		throw new XmlException(RecordTableEnumerator.b("挵嘷弹䐻丽┿⅁ぃ⍅ⱇ橉㡋⽍㝏牑", num) + A_0.Name);
	}

	// Token: 0x06004FA0 RID: 20384 RVA: 0x003075EC File Offset: 0x003065EC
	public Dictionary<string, string> ᜀ(XmlReader A_0, IInternalWorksheet A_1, List<int> A_2, string A_3)
	{
		int num = 8;
		int num2 = 7;
		Dictionary<string, string> dictionary;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				A_0.Read();
				int num3 = 1;
				num2 = 18;
				continue;
			}
			case 1:
				if (A_1 == null)
				{
					num2 = 16;
					continue;
				}
				num2 = 19;
				continue;
			case 2:
				goto IL_00FF;
			case 3:
				goto IL_007F;
			case 4:
				goto IL_015C;
			case 5:
				goto IL_01E7;
			case 6:
				if (A_0.MoveToFirstAttribute())
				{
					num2 = 11;
					continue;
				}
				goto IL_015C;
			case 8:
				goto IL_01A2;
			case 9:
				goto IL_00A5;
			case 10:
				if (!A_0.IsEmptyElement)
				{
					num2 = 0;
					continue;
				}
				goto IL_02C3;
			case 11:
				dictionary = new Dictionary<string, string>();
				dictionary.Add(A_0.LocalName, A_0.Value);
				num2 = 9;
				continue;
			case 12:
				A_0.MoveToElement();
				num2 = 4;
				continue;
			case 13:
				if (A_0.LocalName == RecordTableEnumerator.b("䰽⼿㕁", num))
				{
					num2 = 20;
					continue;
				}
				goto IL_01E7;
			case 14:
				if (!A_0.MoveToNextAttribute())
				{
					num2 = 12;
					continue;
				}
				dictionary.Add(A_0.LocalName, A_0.Value);
				num2 = 15;
				continue;
			case 15:
				goto IL_01C4;
			case 16:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01C4;
				default:
					goto IL_0154;
				}
				break;
			case 17:
				goto IL_0182;
			case 18:
				if (true)
				{
				}
				goto IL_0182;
			case 19:
				if (A_0.LocalName != RecordTableEnumerator.b("䴽⠿❁⅃㉅\u0c47⭉㡋⽍", num))
				{
					num2 = 2;
					continue;
				}
				A_0.MoveToElement();
				dictionary = null;
				num2 = 6;
				continue;
			case 20:
			{
				int num3 = this.ᜀ(A_0, A_1, A_2, A_3, num3);
				num3++;
				num2 = 5;
				continue;
			}
			case 21:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 8;
					continue;
				}
				num2 = 13;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num2 = 1;
			continue;
			IL_00A5:
			num2 = 14;
			continue;
			IL_01C4:
			goto IL_00A5;
			IL_015C:
			num2 = 10;
			continue;
			IL_0182:
			num2 = 21;
			continue;
			IL_01E7:
			A_0.Skip();
			num2 = 17;
		}
		IL_007F:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
		IL_00FF:
		throw new XmlException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
		IL_0154:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䴽⠿❁⅃㉅", num));
		IL_01A2:
		IL_02C3:
		A_0.Read();
		return dictionary;
	}

	// Token: 0x06004FA1 RID: 20385 RVA: 0x003078C4 File Offset: 0x003068C4
	public void \u1714(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 8;
		int num2 = 6;
		for (;;)
		{
			List<string> list;
			switch (num2)
			{
			case 0:
				num2 = 16;
				continue;
			case 1:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 4;
					continue;
				}
				goto IL_00CA;
			case 2:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 19;
					continue;
				}
				A_0.Skip();
				num2 = 11;
				continue;
			case 3:
				goto IL_0257;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01DC;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 13;
					continue;
				}
				break;
			case 5:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 23;
					continue;
				}
				goto IL_00F5;
			}
			case 7:
				return;
			case 8:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("弽㔿㙁ⱃ⥅㩇㥉", num)))
				{
					num2 = 0;
					continue;
				}
				list = this.\u1717(A_0);
				num2 = 10;
				continue;
			}
			case 9:
				goto IL_0087;
			case 10:
				goto IL_01F3;
			case 11:
				goto IL_01F3;
			case 12:
				num2 = 18;
				continue;
			case 13:
				if (A_0.LocalName == RecordTableEnumerator.b("崽⼿⽁⥃⍅♇㹉㽋", num))
				{
					num2 = 21;
					continue;
				}
				goto IL_0257;
			case 14:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 7;
					continue;
				}
				num2 = 2;
				continue;
			case 15:
				goto IL_01F3;
			case 16:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("崽⼿⽁⥃⍅♇㹉K❍⍏♑", num)))
				{
					num2 = 12;
					continue;
				}
				this.ᜀ(A_0, list, A_1);
				goto IL_01DC;
			}
			case 17:
				goto IL_0122;
			case 18:
				goto IL_0097;
			case 19:
				num2 = 5;
				continue;
			case 20:
				if (A_1 == null)
				{
					num2 = 17;
					continue;
				}
				goto IL_00CA;
			case 21:
				A_0.Read();
				num2 = 3;
				continue;
			case 22:
				goto IL_01F3;
			case 23:
				num2 = 8;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 9;
				continue;
			}
			num2 = 20;
			continue;
			IL_00CA:
			A_0.Read();
			num2 = 1;
			continue;
			IL_01DC:
			num2 = 15;
			continue;
			IL_01F3:
			num2 = 14;
			continue;
			IL_0257:
			list = null;
			num2 = 22;
		}
		IL_0087:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
		IL_0097:
		IL_00F5:
		throw new XmlException(RecordTableEnumerator.b("欽⸿❁㱃㙅ⵇ⥉㡋⭍㑏牑ⱓ㭕㑗穙⡛㽝ݟ䱡", num));
		IL_0122:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴽⠿❁⅃㉅", num));
	}

	// Token: 0x06004FA2 RID: 20386 RVA: 0x00307B94 File Offset: 0x00306B94
	public void ᜄ(XmlReader A_0, XlsWorksheetBase A_1, string A_2, List<string> A_3, Dictionary<string, object> A_4)
	{
		int num = 4;
		int num2 = 23;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_01EE;
			case 1:
				num2 = 7;
				continue;
			case 2:
				goto IL_0247;
			case 3:
				num2 = 6;
				continue;
			case 4:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("丹䬻儽\u033f❁⡃⩅\u0947⑉⽋♍㽏⁑", num)))
				{
					num2 = 12;
					continue;
				}
				goto IL_02FD;
			}
			case 5:
				num2 = 28;
				continue;
			case 6:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("笹倻䨽┿ぁ⩃❅㱇⽉ཋ⅍㹏♑ㅓ㡕ⱗ", num)))
				{
					goto IL_017D;
				}
				this.ᜃ(A_0, A_1, A_2, A_3, A_4);
				num2 = 22;
				continue;
			}
			case 7:
				if (A_0.LocalName != RecordTableEnumerator.b("䴹伻稽㈿", num))
				{
					num2 = 20;
					continue;
				}
				goto IL_034B;
			case 8:
				if (A_3 == null)
				{
					num2 = 34;
					continue;
				}
				goto IL_0260;
			case 9:
				if (A_0.NodeType != XmlNodeType.Element)
				{
					A_0.Read();
					num2 = 26;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_017D;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			case 10:
				if (A_0.LocalName != RecordTableEnumerator.b("伹伻嬽㈿ᅁⱃ❅㡇⽉㽋", num))
				{
					num2 = 2;
					continue;
				}
				goto IL_034B;
			case 11:
				goto IL_01EE;
			case 12:
				num2 = 30;
				continue;
			case 13:
				goto IL_01EE;
			case 14:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 31;
					continue;
				}
				goto IL_01DB;
			}
			case 15:
				goto IL_00B9;
			case 16:
				goto IL_03EE;
			case 17:
				num2 = 24;
				continue;
			case 18:
				goto IL_020E;
			case 19:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 25;
					continue;
				}
				A_0.Skip();
				num2 = 11;
				continue;
			case 20:
				num2 = 10;
				continue;
			case 21:
				num2 = 13;
				continue;
			case 22:
				goto IL_01EE;
			case 24:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("䠹夻刽ጿ⭁㹃⍅\u0947⑉⽋♍㽏⁑", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_02FD;
			}
			case 25:
				num2 = 14;
				continue;
			case 26:
				goto IL_0260;
			case 27:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 18;
					continue;
				}
				num2 = 19;
				continue;
			case 28:
				goto IL_01DB;
			case 29:
				if (A_0.NodeType != XmlNodeType.None)
				{
					num2 = 21;
					continue;
				}
				return;
			case 30:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("唹刻嬽\u033f❁⡃⩅\u0947⑉⽋♍㽏⁑", num)))
				{
					num2 = 17;
					continue;
				}
				goto IL_02FD;
			}
			case 31:
				num2 = 4;
				continue;
			case 32:
				if (A_1 == null)
				{
					num2 = 16;
					continue;
				}
				num2 = 8;
				continue;
			case 33:
				goto IL_01EE;
			case 34:
				goto IL_02C2;
			}
			if (A_0 == null)
			{
				num2 = 15;
				continue;
			}
			num2 = 32;
			continue;
			IL_017D:
			num2 = 5;
			continue;
			IL_01DB:
			A_0.Skip();
			num2 = 33;
			continue;
			IL_01EE:
			num2 = 27;
			continue;
			IL_0260:
			num2 = 9;
			continue;
			IL_02FD:
			this.ᜁ(A_0, A_1, A_2, A_3, A_4);
			num2 = 0;
			continue;
			IL_034B:
			A_0.Read();
			num2 = 29;
		}
		IL_00B9:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻弽\u243f❁㙃", num));
		IL_020E:
		return;
		IL_0247:
		throw new XmlException(RecordTableEnumerator.b("漹刻嬽㠿㉁⅃╅㱇⽉⡋湍⡏㽑㡓癕ⱗ㭙㭛繝", num) + A_0.LocalName);
		IL_02C2:
		throw new ArgumentNullException(RecordTableEnumerator.b("嘹伻䨽ሿ❁⡃❅㱇⍉⍋⁍㑏᭑こ╕", num));
		IL_03EE:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤹吻嬽┿㙁", num));
	}

	// Token: 0x06004FA3 RID: 20387 RVA: 0x00307FB4 File Offset: 0x00306FB4
	private void ᜃ(XmlReader A_0, XlsWorksheetBase A_1, string A_2, List<string> A_3, Dictionary<string, object> A_4)
	{
		int num = 19;
		int num2 = 11;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("\u0a48⍊≌♎㉐㙒", num))
				{
					num2 = 13;
					continue;
				}
				goto IL_01B2;
			}
			case 1:
				goto IL_0176;
			case 2:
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
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num2 = 4;
						continue;
					}
					break;
				}
				num2 = 1;
				continue;
			case 3:
				goto IL_01B0;
			case 4:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 6;
					continue;
				}
				A_0.Skip();
				num2 = 10;
				continue;
			case 5:
				goto IL_0125;
			case 6:
				num2 = 14;
				continue;
			case 7:
				goto IL_0125;
			case 8:
				goto IL_0125;
			case 9:
				goto IL_006C;
			case 10:
				goto IL_0125;
			case 12:
				if (A_3 == null)
				{
					num2 = 3;
					continue;
				}
				A_0.Read();
				this.ᜑ = true;
				num2 = 5;
				continue;
			case 13:
				this.ᜂ(A_0, A_1, A_2, A_3, A_4);
				num2 = 8;
				continue;
			case 14:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 16;
					continue;
				}
				goto IL_01B2;
			}
			case 15:
				if (A_1 == null)
				{
					num2 = 17;
					continue;
				}
				num2 = 12;
				continue;
			case 16:
				num2 = 0;
				continue;
			case 17:
				goto IL_00EF;
			}
			if (A_0 == null)
			{
				num2 = 9;
				continue;
			}
			num2 = 15;
			continue;
			IL_0125:
			num2 = 2;
			continue;
			IL_01B2:
			A_0.Skip();
			num2 = 7;
		}
		IL_006C:
		throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊ⱌ⭎㑐⅒", num));
		IL_00EF:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩈⍊⡌⩎═", num));
		IL_0176:
		A_0.Read();
		return;
		IL_01B0:
		throw new ArgumentNullException(RecordTableEnumerator.b("╈㡊㥌ᵎ㑐㽒㑔⍖じ㑚㍜ᙞՠ\u1062", num));
	}

	// Token: 0x06004FA4 RID: 20388 RVA: 0x003081E0 File Offset: 0x003071E0
	private void ᜏ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 2;
		int num2 = 15;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0149;
			case 1:
				goto IL_00D8;
			case 2:
				goto IL_0129;
			case 3:
				goto IL_0129;
			case 4:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("笷刹医圽⌿❁", num))
				{
					num2 = 14;
					continue;
				}
				goto IL_010C;
			}
			case 5:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 13;
					continue;
				}
				goto IL_010C;
			}
			case 6:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 0;
					continue;
				}
				num2 = 10;
				continue;
			case 7:
				goto IL_0129;
			case 8:
				if (A_1 != null)
				{
					A_0.Read();
					num2 = 3;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0170;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			case 9:
				goto IL_0170;
			case 10:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 9;
					continue;
				}
				A_0.Skip();
				if (true)
				{
				}
				num2 = 7;
				continue;
			case 11:
				goto IL_0129;
			case 12:
				goto IL_0064;
			case 13:
				num2 = 4;
				continue;
			case 14:
				this.ᜎ(A_0, A_1);
				num2 = 2;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 12;
				continue;
			}
			num2 = 8;
			continue;
			IL_010C:
			A_0.Skip();
			num2 = 11;
			continue;
			IL_0129:
			num2 = 6;
			continue;
			IL_0170:
			num2 = 5;
		}
		IL_0064:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
		IL_00D8:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬷刹夻嬽㐿", num));
		IL_0149:
		A_0.Read();
	}

	// Token: 0x06004FA5 RID: 20389 RVA: 0x003083C8 File Offset: 0x003073C8
	private void ᜂ(XmlReader A_0, XlsWorksheetBase A_1, string A_2, List<string> A_3, Dictionary<string, object> A_4)
	{
		int num = 11;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				num2 = 4;
				continue;
			case 2:
				goto IL_016E;
			case 3:
				num2 = 18;
				continue;
			case 4:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("㕀㑂⩄цⱈ❊⅌\u0e4e㽐げ㵔㡖⭘", num)))
				{
					num2 = 20;
					continue;
				}
				goto IL_01E9;
			}
			case 5:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("⹀ⵂ⁄цⱈ❊⅌\u0e4e㽐げ㵔㡖⭘", num)))
				{
					num2 = 14;
					continue;
				}
				goto IL_01E9;
			}
			case 6:
				goto IL_016E;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0107;
				default:
					goto IL_021C;
				}
				break;
			case 8:
				goto IL_018E;
			case 9:
				goto IL_0089;
			case 10:
				goto IL_01E9;
			case 11:
				if (A_3 == null)
				{
					num2 = 7;
					continue;
				}
				A_0.Read();
				num2 = 15;
				continue;
			case 12:
				goto IL_0130;
			case 13:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 8;
					continue;
				}
				num2 = 16;
				continue;
			case 14:
				num2 = 17;
				continue;
			case 15:
				goto IL_016E;
			case 16:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 3;
					continue;
				}
				A_0.Skip();
				num2 = 21;
				continue;
			case 17:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("㍀♂⥄ᑆ⁈ㅊ⡌\u0e4e㽐げ㵔㡖⭘", num))
				{
					num2 = 10;
					continue;
				}
				goto IL_0101;
			}
			case 18:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 1;
					continue;
				}
				goto IL_0101;
			}
			case 19:
				if (A_1 == null)
				{
					num2 = 12;
					continue;
				}
				num2 = 11;
				continue;
			case 20:
				if (true)
				{
				}
				num2 = 5;
				continue;
			case 21:
				goto IL_016E;
			}
			if (A_0 == null)
			{
				num2 = 9;
				continue;
			}
			num2 = 19;
			continue;
			IL_0107:
			num2 = 6;
			continue;
			IL_0101:
			A_0.Skip();
			goto IL_0107;
			IL_016E:
			num2 = 13;
			continue;
			IL_01E9:
			this.ᜁ(A_0, A_1, A_2, A_3, A_4);
			num2 = 2;
		}
		IL_0089:
		throw new ArgumentNullException(RecordTableEnumerator.b("㍀♂⑄⍆ⱈ㥊", num));
		IL_0130:
		throw new ArgumentNullException(RecordTableEnumerator.b("㉀⭂⁄≆㵈", num));
		IL_018E:
		A_0.Read();
		return;
		IL_021C:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("ⵀあㅄᕆⱈ❊ⱌ㭎㡐㱒㭔Ṗ㵘⡚", num));
	}

	// Token: 0x06004FA6 RID: 20390 RVA: 0x00308668 File Offset: 0x00307668
	private void ᜎ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 17;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_016D;
			case 1:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("⑆♈╊㥌㵎㹐㽒♔", num))
				{
					num2 = 13;
					continue;
				}
				goto IL_010C;
			}
			case 2:
				goto IL_0129;
			case 3:
				goto IL_00E0;
			case 4:
				goto IL_0149;
			case 5:
				goto IL_0129;
			case 7:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 8;
					continue;
				}
				goto IL_010C;
			}
			case 8:
				num2 = 1;
				continue;
			case 9:
				goto IL_0129;
			case 10:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 4;
					continue;
				}
				num2 = 14;
				continue;
			case 11:
				if (A_1 != null)
				{
					A_0.Read();
					num2 = 5;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_016D;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 3;
					continue;
				}
				break;
			case 12:
				goto IL_0064;
			case 13:
				this.ᜈ(A_0, A_1);
				num2 = 9;
				continue;
			case 14:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 0;
					continue;
				}
				A_0.Skip();
				num2 = 2;
				continue;
			case 15:
				goto IL_0129;
			}
			if (A_0 == null)
			{
				num2 = 12;
				continue;
			}
			num2 = 11;
			continue;
			IL_010C:
			A_0.Skip();
			num2 = 15;
			continue;
			IL_0129:
			num2 = 10;
			continue;
			IL_016D:
			num2 = 7;
		}
		IL_0064:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕆ⱈ⩊⥌⩎⍐", num));
		IL_00E0:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑆ⅈ⹊⡌㭎", num));
		IL_0149:
		A_0.Read();
	}

	// Token: 0x06004FA7 RID: 20391 RVA: 0x00308850 File Offset: 0x00307850
	private void ᜀ(XmlReader A_0, XlsWorksheet A_1, ref MemoryStream A_2, string A_3, Dictionary<string, object> A_4)
	{
		int num = 5;
		XmlWriter xmlWriter;
		for (;;)
		{
			A_2 = new MemoryStream();
			xmlWriter = UtilityMethods.ᜀ(A_2, Encoding.UTF8);
			xmlWriter.WriteStartElement(RecordTableEnumerator.b("䤺刼倾㕀", num), RecordTableEnumerator.b("区䤼䬾ㅀ祂橄框㩈⡊╌⩎㱐㉒♔祖㙘⭚㡜ㅞᥠ\u0e62।Ŧ٨ᥪl\u0e6eհr孴ᡶ\u0b78ᱺ剼౾\uf180\uf182\ue084\ue686\ued88\uf88a\ue58c\uea8e\uf490\ue792\uf894ﮖ뚘ꦚ궜꾞鞠貢좤욦삨얪", num));
			int num2 = 24;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_06D7;
				case 1:
					goto IL_06D7;
				case 2:
					goto IL_06D7;
				case 3:
					spr\u22D2.\u177E = new Dictionary<string, int>(23)
					{
						{
							RecordTableEnumerator.b("嘺堼䴾♀♂ل≆╈❊㹌", num),
							0
						},
						{
							RecordTableEnumerator.b("䬺唼倾⽀♂ㅄ⹆⩈ᭊ㽌", num),
							1
						},
						{
							RecordTableEnumerator.b("场堼堾\u2040⁂㱄\u0346㭈⩊㩌♎㽐㑒", num),
							2
						},
						{
							RecordTableEnumerator.b("吺儼娾เ⅂⽄≆⩈㽊㹌", num),
							3
						},
						{
							RecordTableEnumerator.b("场堼堾\u2040⁂㱄\u0346㭈⩊㩌♎㽐㑒ᵔᅖ", num),
							4
						},
						{
							RecordTableEnumerator.b("强似帾㙀⩂⭄⁆", num),
							5
						},
						{
							RecordTableEnumerator.b("堺刼儾╀⩂ㅄ⹆♈╊ⱌ⍎ᝐ㱒❔㩖㡘⽚⥜㙞འѢ", num),
							6
						},
						{
							RecordTableEnumerator.b("䬺吼尾㕀㙂㝄≆", num),
							7
						},
						{
							RecordTableEnumerator.b("强尼䬾\u2040ᕂ⑄⭆⁈⽊ⱌ㭎㡐㱒㭔\u2456", num),
							8
						},
						{
							RecordTableEnumerator.b("娺䠼䬾⹀Ղⱄ⭆㵈⹊㽌", num),
							9
						},
						{
							RecordTableEnumerator.b("区䐼伾⑀ㅂ⥄⹆❈⁊㹌", num),
							10
						},
						{
							RecordTableEnumerator.b("䬺似嘾⽀㝂\u0a44㝆㵈≊≌ⅎ≐", num),
							11
						},
						{
							RecordTableEnumerator.b("䬺尼堾⑀โ⑄㕆⹈≊⍌㱎", num),
							12
						},
						{
							RecordTableEnumerator.b("䬺尼堾⑀၂⁄㍆㱈㭊", num),
							13
						},
						{
							RecordTableEnumerator.b("区堼帾╀♂㝄ņ♈⑊㥌⩎⍐", num),
							14
						},
						{
							RecordTableEnumerator.b("䤺刼䠾\u0340ㅂ⁄♆≈㡊", num),
							15
						},
						{
							RecordTableEnumerator.b("堺刼匾\u0340ㅂ⁄♆≈㡊", num),
							16
						},
						{
							RecordTableEnumerator.b("堺䠼䰾㕀ⱂ⡄ᝆ㭈⑊㵌⩎⍐❒㱔㉖⩘", num),
							17
						},
						{
							RecordTableEnumerator.b("刺娼儾⹀ㅂ⁄⍆\u0c48㥊㽌⁎⍐⁒", num),
							18
						},
						{
							RecordTableEnumerator.b("䠺唼娾⑀㝂ᕄ㕆♈㽊⡌ⱎ═㩒㩔㥖", num),
							19
						},
						{
							RecordTableEnumerator.b("稺儼䬾⑀ㅂ⭄♆㵈⹊\u0e4c⁎㽐❒ご㥖ⵘ", num),
							20
						},
						{
							RecordTableEnumerator.b("堺刼儾㕀ㅂ⩄⭆㩈", num),
							21
						},
						{
							RecordTableEnumerator.b("伺尼崾ⵀ♂ᕄ♆㭈㽊㹌", num),
							22
						}
					};
					num2 = 28;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02B9;
					default:
					{
						if (false)
						{
						}
						if (true)
						{
						}
						string localName;
						int num3;
						if (spr\u22D2.\u177E.TryGetValue(localName, out num3))
						{
							num2 = 10;
							continue;
						}
						goto IL_034E;
					}
					}
					break;
				case 5:
					goto IL_06D7;
				case 6:
					goto IL_06D7;
				case 7:
					goto IL_06D7;
				case 8:
					num2 = 39;
					continue;
				case 9:
					goto IL_06D7;
				case 10:
					goto IL_02B9;
				case 11:
					goto IL_06D7;
				case 12:
					if (spr\u22D2.\u177E == null)
					{
						num2 = 3;
						continue;
					}
					goto IL_0168;
				case 13:
					goto IL_06D7;
				case 14:
					goto IL_06D7;
				case 15:
					goto IL_06D7;
				case 16:
					if (!A_0.EOF)
					{
						num2 = 34;
						continue;
					}
					goto IL_0735;
				case 17:
					goto IL_06D7;
				case 18:
					goto IL_06D7;
				case 19:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 35;
						continue;
					}
					goto IL_034E;
				}
				case 20:
				{
					int num3;
					switch (num3)
					{
					case 0:
						this.\u1717(A_0, A_1);
						num2 = 40;
						continue;
					case 1:
						A_0.Skip();
						num2 = 6;
						continue;
					case 2:
						this.ᜁ(A_0, A_1);
						num2 = 26;
						continue;
					case 3:
						this.ᜂ(A_0, A_1);
						num2 = 15;
						continue;
					case 4:
						spr\u2306.ᜀ(A_0, A_1, null);
						num2 = 22;
						continue;
					case 5:
						this.ᜀ(A_0, A_1, A_4);
						num2 = 1;
						continue;
					case 6:
						xmlWriter.WriteNode(A_0, false);
						num2 = 2;
						continue;
					case 7:
						this.ᜀ(A_0, A_1, A_3);
						num2 = 31;
						continue;
					case 8:
						this.\u1716(A_0, A_1);
						num2 = 29;
						continue;
					case 9:
						this.\u1715(A_0, A_1);
						num2 = 13;
						continue;
					case 10:
						this.ᜂ(A_0, A_1);
						num2 = 9;
						continue;
					case 11:
						spr\u2306.ᜀ(A_0, A_1.PageSetup);
						num2 = 18;
						continue;
					case 12:
						spr\u2306.ᜀ(A_0, A_1.PageSetup, new spr\u1CDC());
						num2 = 0;
						continue;
					case 13:
						spr\u2306.ᜁ(A_0, (XlsPageSetup)A_1.PageSetup);
						num2 = 11;
						continue;
					case 14:
						spr\u2306.ᜀ(A_0, (XlsPageSetup)A_1.PageSetup);
						num2 = 17;
						continue;
					case 15:
						this.ᜁ(A_0, A_1);
						num2 = 36;
						continue;
					case 16:
						this.ᜀ(A_0, A_1);
						num2 = 21;
						continue;
					case 17:
						this.ᜅ(A_0, A_1);
						num2 = 33;
						continue;
					case 18:
						this.ᜇ(A_0, A_1);
						num2 = 38;
						continue;
					case 19:
						this.ᜀ(A_0, A_1, RecordTableEnumerator.b("䠺唼娾⑀㝂", num));
						num2 = 25;
						continue;
					case 20:
						this.ᜏ(A_0, A_1);
						num2 = 23;
						continue;
					case 21:
						this.ᜈ(A_0, A_1);
						num2 = 5;
						continue;
					case 22:
						this.ᜂ(A_0, A_1, A_3);
						num2 = 14;
						continue;
					default:
						num2 = 8;
						continue;
					}
					break;
				}
				case 21:
					goto IL_06D7;
				case 22:
					goto IL_06D7;
				case 23:
					goto IL_06D7;
				case 24:
					goto IL_06D7;
				case 25:
					goto IL_06D7;
				case 26:
					goto IL_06D7;
				case 27:
					goto IL_025D;
				case 28:
					goto IL_0168;
				case 29:
					goto IL_06D7;
				case 30:
					num2 = 19;
					continue;
				case 31:
					goto IL_06D7;
				case 32:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 27;
						continue;
					}
					num2 = 37;
					continue;
				case 33:
					goto IL_06D7;
				case 34:
					num2 = 32;
					continue;
				case 35:
					num2 = 12;
					continue;
				case 36:
					goto IL_06D7;
				case 37:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 30;
						continue;
					}
					A_0.Skip();
					num2 = 41;
					continue;
				case 38:
					goto IL_06D7;
				case 39:
					goto IL_034E;
				case 40:
					goto IL_06D7;
				case 41:
					goto IL_06D7;
				}
				break;
				IL_0168:
				num2 = 4;
				continue;
				IL_02B9:
				num2 = 20;
				continue;
				IL_034E:
				A_0.Skip();
				num2 = 7;
				continue;
				IL_06D7:
				num2 = 16;
			}
		}
		IL_025D:
		IL_0735:
		xmlWriter.WriteEndElement();
		xmlWriter.Flush();
		A_2.Position = 0L;
	}

	// Token: 0x06004FA8 RID: 20392 RVA: 0x00308FA8 File Offset: 0x00307FA8
	private void ᜍ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 12;
		int num2 = 9;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					if (true)
					{
					}
					num2 = 8;
					continue;
				}
				num2 = 10;
				continue;
			case 1:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 3;
					continue;
				}
				goto IL_00EC;
			}
			case 2:
				goto IL_013A;
			case 3:
				num2 = 14;
				continue;
			case 4:
				goto IL_00FD;
			case 5:
				goto IL_013A;
			case 6:
				num2 = 1;
				continue;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00FD;
				default:
					if (false)
					{
					}
					goto IL_013A;
				}
				break;
			case 8:
				goto IL_0123;
			case 10:
				if (A_0.LocalName != RecordTableEnumerator.b("❁㱃㉅ч㥉㡋", num))
				{
					num2 = 19;
					continue;
				}
				num2 = 15;
				continue;
			case 11:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 6;
					continue;
				}
				A_0.Skip();
				num2 = 2;
				continue;
			case 12:
				goto IL_0077;
			case 13:
				this.ᜁ(A_1, A_0);
				num2 = 5;
				continue;
			case 14:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("❁㱃㉅", num))
				{
					num2 = 13;
					continue;
				}
				goto IL_00EC;
			}
			case 15:
				if (!A_0.IsEmptyElement)
				{
					num2 = 16;
					continue;
				}
				goto IL_0240;
			case 16:
				A_0.Read();
				num2 = 7;
				continue;
			case 17:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 18;
					continue;
				}
				num2 = 11;
				continue;
			case 18:
				goto IL_015D;
			case 19:
				goto IL_01C3;
			}
			if (A_0 == null)
			{
				num2 = 12;
				continue;
			}
			num2 = 0;
			continue;
			IL_00EC:
			A_0.Skip();
			num2 = 4;
			continue;
			IL_013A:
			num2 = 17;
			continue;
			IL_00FD:
			goto IL_013A;
		}
		IL_0077:
		throw new ArgumentNullException(RecordTableEnumerator.b("ぁ⅃❅ⱇ⽉㹋", num));
		IL_0123:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅁⱃ⍅ⵇ㹉", num));
		IL_015D:
		goto IL_0240;
		IL_01C3:
		throw new XmlException();
		IL_0240:
		A_0.Read();
	}

	// Token: 0x06004FA9 RID: 20393 RVA: 0x003091FC File Offset: 0x003081FC
	private void ᜁ(XlsWorksheet A_0, XmlReader A_1)
	{
		int num = 7;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1.NodeType == XmlNodeType.Element)
				{
					num2 = 8;
					continue;
				}
				A_1.Skip();
				num2 = 3;
				continue;
			case 1:
				this.ᜀ(A_0, A_1);
				num2 = 15;
				continue;
			case 2:
				if (!A_1.IsEmptyElement)
				{
					num2 = 9;
					continue;
				}
				goto IL_023D;
			case 3:
				if (true)
				{
				}
				goto IL_012F;
			case 4:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("丼伾\u2040ㅂ⹄⭆⁈╊⡌ࡎ⍐㱒\u2054❖⩘", num))
				{
					num2 = 1;
					continue;
				}
				goto IL_00EC;
			}
			case 6:
				num2 = 4;
				continue;
			case 7:
				goto IL_00FD;
			case 8:
				num2 = 19;
				continue;
			case 9:
				A_1.Read();
				num2 = 13;
				continue;
			case 10:
				goto IL_0152;
			case 11:
				goto IL_0077;
			case 12:
				goto IL_01B8;
			case 13:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00FD;
				default:
					if (false)
					{
					}
					goto IL_012F;
				}
				break;
			case 14:
				goto IL_0118;
			case 15:
				goto IL_012F;
			case 16:
				if (A_1 == null)
				{
					num2 = 14;
					continue;
				}
				num2 = 17;
				continue;
			case 17:
				if (A_1.LocalName != RecordTableEnumerator.b("堼䜾㕀", num))
				{
					num2 = 12;
					continue;
				}
				num2 = 2;
				continue;
			case 18:
				if (A_1.NodeType == XmlNodeType.EndElement)
				{
					num2 = 10;
					continue;
				}
				num2 = 0;
				continue;
			case 19:
			{
				string localName;
				if ((localName = A_1.LocalName) != null)
				{
					num2 = 6;
					continue;
				}
				goto IL_00EC;
			}
			}
			if (A_0 == null)
			{
				num2 = 11;
				continue;
			}
			num2 = 16;
			continue;
			IL_00EC:
			A_1.Skip();
			num2 = 7;
			continue;
			IL_012F:
			num2 = 18;
			continue;
			IL_00FD:
			goto IL_012F;
		}
		IL_0077:
		throw new ArgumentNullException(RecordTableEnumerator.b("丼圾⑀♂ㅄ", num));
		IL_0118:
		throw new ArgumentNullException(RecordTableEnumerator.b("似娾\u2040❂⁄㕆", num));
		IL_0152:
		goto IL_023D;
		IL_01B8:
		throw new XmlException();
		IL_023D:
		A_1.Read();
	}

	// Token: 0x06004FAA RID: 20394 RVA: 0x00309450 File Offset: 0x00308450
	private void ᜀ(XlsWorksheet A_0, XmlReader A_1)
	{
		int num = 8;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0144;
			case 1:
				if (A_1.LocalName != RecordTableEnumerator.b("䴽〿⍁㙃ⵅ⑇⍉≋⭍ᝏ⁑㭓⍕⡗⥙", num))
				{
					num2 = 4;
					continue;
				}
				num2 = 10;
				continue;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00FD;
				default:
					if (false)
					{
					}
					goto IL_0144;
				}
				break;
			case 4:
				goto IL_01CD;
			case 5:
				goto IL_0144;
			case 6:
				goto IL_0077;
			case 7:
				goto IL_011B;
			case 8:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("䴽〿⍁㙃ⵅ⑇⍉≋⭍ᝏ⁑㭓⍕⡗", num))
				{
					num2 = 9;
					continue;
				}
				goto IL_00EC;
			}
			case 9:
				A_0.SparklineGroups.Add(this.ᜌ(A_1, A_0));
				A_1.Read();
				num2 = 0;
				continue;
			case 10:
				if (!A_1.IsEmptyElement)
				{
					num2 = 19;
					continue;
				}
				return;
			case 11:
				if (A_1.NodeType == XmlNodeType.Element)
				{
					num2 = 13;
					continue;
				}
				A_1.Skip();
				num2 = 5;
				continue;
			case 12:
			{
				string localName;
				if ((localName = A_1.LocalName) != null)
				{
					num2 = 17;
					continue;
				}
				goto IL_00EC;
			}
			case 13:
				num2 = 12;
				continue;
			case 14:
				if (A_1.NodeType == XmlNodeType.EndElement)
				{
					num2 = 16;
					continue;
				}
				num2 = 11;
				continue;
			case 15:
				if (A_1 == null)
				{
					num2 = 7;
					continue;
				}
				num2 = 1;
				continue;
			case 16:
				goto IL_0167;
			case 17:
				num2 = 8;
				continue;
			case 18:
				goto IL_00FD;
			case 19:
				A_1.Read();
				num2 = 3;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 15;
			continue;
			IL_00EC:
			A_1.Skip();
			num2 = 18;
			continue;
			IL_0144:
			num2 = 14;
			continue;
			IL_00FD:
			goto IL_0144;
		}
		IL_0077:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴽⠿❁⅃㉅", num));
		IL_011B:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
		IL_0167:
		return;
		IL_01CD:
		if (true)
		{
		}
		throw new XmlException();
	}

	// Token: 0x06004FAB RID: 20395 RVA: 0x003096B0 File Offset: 0x003086B0
	private SparklineGroup ᜌ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 123;
			SparklineGroup sparklineGroup;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("圾⡀⑂ⵄ", num)))
					{
						num2 = 34;
						continue;
					}
					goto IL_10D1;
				case 1:
					goto IL_0FFE;
				case 2:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("刾\u2040㭂ф㽆⁈㡊᥌㙎⅐㙒", num)))
					{
						num2 = 36;
						continue;
					}
					goto IL_0299;
				case 3:
					if (true)
					{
					}
					goto IL_1107;
				case 4:
					goto IL_0975;
				case 5:
				{
					string value;
					if (!(value == RecordTableEnumerator.b("䰾㕀≂♄ⱆⱈ⽊", num)))
					{
						num2 = 113;
						continue;
					}
					sparklineGroup.SparklineType = SparklineType.Stacked;
					num2 = 4;
					continue;
				}
				case 6:
					goto IL_1107;
				case 7:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䴾⡀⑂ⵄ㍆ᵈ⑊Ō⩎㝐❒", num)))
					{
						num2 = 119;
						continue;
					}
					goto IL_0E80;
				case 8:
				{
					string value2;
					if (!(value2 == RecordTableEnumerator.b("尾㑀あㅄ⡆⑈", num)))
					{
						num2 = 51;
						continue;
					}
					sparklineGroup.VerticalAxisMinimum.ᜀ(SpartlineVerticalAxisType.Custom);
					num2 = 12;
					continue;
				}
				case 9:
					sparklineGroup.LineWeight = XmlConvert.ToDouble(A_0.Value);
					num2 = 97;
					continue;
				case 10:
					goto IL_1131;
				case 11:
					goto IL_0975;
				case 12:
					goto IL_1131;
				case 13:
					sparklineGroup.VerticalAxisMaximum.ᜀ(Convert.ToDouble(A_0.Value));
					num2 = 133;
					continue;
				case 14:
					sparklineGroup.IsHorizontalDateAxis = true;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_1023;
					default:
						if (false)
						{
						}
						num2 = 104;
						continue;
					}
					break;
				case 15:
					num2 = 132;
					continue;
				case 16:
					goto IL_0299;
				case 17:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 111;
						continue;
					}
					goto IL_044E;
				}
				case 18:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 117;
						continue;
					}
					A_0.Read();
					num2 = 126;
					continue;
				case 19:
					goto IL_0640;
				case 20:
					goto IL_0640;
				case 21:
					sparklineGroup.ShowLastPoint = XmlConvert.ToBoolean(A_0.Value);
					num2 = 125;
					continue;
				case 22:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䬾㡀㍂⁄", num)))
					{
						num2 = 59;
						continue;
					}
					goto IL_0975;
				case 23:
					goto IL_05C6;
				case 24:
				{
					string value;
					if (!(value == RecordTableEnumerator.b("尾⹀⽂い⩆❈", num)))
					{
						num2 = 114;
						continue;
					}
					sparklineGroup.SparklineType = SparklineType.Column;
					num2 = 128;
					continue;
				}
				case 25:
					sparklineGroup.ShowHorizontalAxis = XmlConvert.ToBoolean(A_0.Value);
					num2 = 69;
					continue;
				case 26:
					spr\u22D2.\u177F = new Dictionary<string, int>(10)
					{
						{
							RecordTableEnumerator.b("尾⹀⽂⩄㕆ᩈ⹊㽌♎㑐⁒", num),
							0
						},
						{
							RecordTableEnumerator.b("尾⹀⽂⩄㕆\u0748⹊⩌⹎═㩒⍔㉖", num),
							1
						},
						{
							RecordTableEnumerator.b("尾⹀⽂⩄㕆ࡈ㍊\u244c㱎", num),
							2
						},
						{
							RecordTableEnumerator.b("尾⹀⽂⩄㕆ш⩊㽌\u244e㑐⅒♔", num),
							3
						},
						{
							RecordTableEnumerator.b("尾⹀⽂⩄㕆\u0f48≊㽌㱎═", num),
							4
						},
						{
							RecordTableEnumerator.b("尾⹀⽂⩄㕆Ո⩊㹌㭎", num),
							5
						},
						{
							RecordTableEnumerator.b("尾⹀⽂⩄㕆ň≊⩌❎", num),
							6
						},
						{
							RecordTableEnumerator.b("尾⹀⽂⩄㕆Ո⑊㩌", num),
							7
						},
						{
							RecordTableEnumerator.b("夾", num),
							8
						},
						{
							RecordTableEnumerator.b("䰾ㅀ≂㝄ⱆ╈≊⍌⩎≐", num),
							9
						}
					};
					num2 = 72;
					continue;
				case 27:
					goto IL_1131;
				case 28:
					sparklineGroup.ShowMarkers = XmlConvert.ToBoolean(A_0.Value);
					num2 = 23;
					continue;
				case 29:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("匾\u2040あㅄ", num)))
					{
						num2 = 21;
						continue;
					}
					goto IL_0573;
				case 30:
					sparklineGroup.IsDisplayHidden = XmlConvert.ToBoolean(A_0.Value);
					num2 = 127;
					continue;
				case 31:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("匾⡀ⵂ⁄၆ⱈ≊⩌❎═", num)))
					{
						num2 = 9;
						continue;
					}
					goto IL_0D94;
				case 32:
					goto IL_1107;
				case 33:
					num2 = 24;
					continue;
				case 34:
					sparklineGroup.ShowHighPoint = XmlConvert.ToBoolean(A_0.Value);
					num2 = 96;
					continue;
				case 35:
				{
					int num3;
					switch (num3)
					{
					case 0:
						sparklineGroup.SparklineColor = this.ᜏ(A_0).ᜁ(this.ᜉ);
						num2 = 45;
						continue;
					case 1:
						sparklineGroup.NegativePointColor = this.ᜏ(A_0).ᜁ(this.ᜉ);
						num2 = 99;
						continue;
					case 2:
						sparklineGroup.HorizontalAxisColor = this.ᜏ(A_0).ᜁ(this.ᜉ);
						num2 = 6;
						continue;
					case 3:
						sparklineGroup.MarkersColor = this.ᜏ(A_0).ᜁ(this.ᜉ);
						num2 = 39;
						continue;
					case 4:
						sparklineGroup.FirstPointColor = this.ᜏ(A_0).ᜁ(this.ᜉ);
						num2 = 58;
						continue;
					case 5:
						sparklineGroup.LastPointColor = this.ᜏ(A_0).ᜁ(this.ᜉ);
						num2 = 47;
						continue;
					case 6:
						sparklineGroup.HighPointColor = this.ᜏ(A_0).ᜁ(this.ᜉ);
						num2 = 3;
						continue;
					case 7:
						sparklineGroup.LowPointColor = this.ᜏ(A_0).ᜁ(this.ᜉ);
						num2 = 32;
						continue;
					case 8:
					{
						bool isEmptyElement = A_0.IsEmptyElement;
						num2 = 92;
						continue;
					}
					case 9:
						sparklineGroup.Add(this.ᜋ(A_0, A_1));
						num2 = 57;
						continue;
					default:
						num2 = 15;
						continue;
					}
					break;
				}
				case 36:
					num2 = 107;
					continue;
				case 37:
					goto IL_07ED;
				case 38:
				{
					string localName;
					int num3;
					if (spr\u22D2.\u177F.TryGetValue(localName, out num3))
					{
						num2 = 116;
						continue;
					}
					goto IL_044E;
				}
				case 39:
					goto IL_1107;
				case 40:
					goto IL_0E0F;
				case 41:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("嬾⡀あ㕄⭆⡈㉊ࡌ≎⅐❒ⱔᑖ㱘㝚ㅜⱞ\u2060\u1062", num)))
					{
						num2 = 94;
						continue;
					}
					goto IL_0640;
				case 42:
					num2 = 73;
					continue;
				case 43:
					num2 = 100;
					continue;
				case 44:
					num2 = 50;
					continue;
				case 45:
					goto IL_1107;
				case 46:
					num2 = 20;
					continue;
				case 47:
					goto IL_1107;
				case 48:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 124;
						continue;
					}
					num2 = 18;
					continue;
				case 49:
					num2 = 8;
					continue;
				case 50:
				{
					string value3;
					if (!(value3 == RecordTableEnumerator.b("尾㑀あㅄ⡆⑈", num)))
					{
						num2 = 53;
						continue;
					}
					sparklineGroup.VerticalAxisMaximum.ᜀ(SpartlineVerticalAxisType.Custom);
					num2 = 88;
					continue;
				}
				case 51:
					num2 = 91;
					continue;
				case 52:
					goto IL_0E80;
				case 53:
					num2 = 16;
					continue;
				case 54:
					num2 = 106;
					continue;
				case 55:
					goto IL_1107;
				case 56:
					goto IL_0299;
				case 57:
					goto IL_1107;
				case 58:
					goto IL_1107;
				case 59:
					num2 = 102;
					continue;
				case 60:
					goto IL_1107;
				case 61:
				{
					string value2;
					if (!(value2 == RecordTableEnumerator.b("堾㍀ⱂい㝆", num)))
					{
						num2 = 49;
						continue;
					}
					sparklineGroup.VerticalAxisMinimum.ᜀ(SpartlineVerticalAxisType.Same);
					num2 = 10;
					continue;
				}
				case 62:
				{
					string value3;
					if (!(value3 == RecordTableEnumerator.b("堾㍀ⱂい㝆", num)))
					{
						num2 = 44;
						continue;
					}
					sparklineGroup.VerticalAxisMaximum.ᜀ(SpartlineVerticalAxisType.Same);
					num2 = 67;
					continue;
				}
				case 63:
				{
					string value;
					if (!(value == RecordTableEnumerator.b("匾⡀ⵂ⁄", num)))
					{
						num2 = 33;
						continue;
					}
					sparklineGroup.SparklineType = SparklineType.Line;
					num2 = 121;
					continue;
				}
				case 64:
					num2 = 109;
					continue;
				case 65:
				{
					string value2;
					if ((value2 = A_0.Value) != null)
					{
						num2 = 42;
						continue;
					}
					goto IL_1131;
				}
				case 66:
					num2 = 61;
					continue;
				case 67:
					goto IL_0299;
				case 68:
					goto IL_0747;
				case 69:
					goto IL_0BF5;
				case 70:
				{
					string value4;
					if (!(value4 == RecordTableEnumerator.b("䰾ㅀ≂⭄", num)))
					{
						num2 = 43;
						continue;
					}
					sparklineGroup.EmptyCellsType = SparklineEmptyCells.Line;
					num2 = 19;
					continue;
				}
				case 71:
					sparklineGroup.VerticalAxisMinimum.ᜀ(Convert.ToDouble(A_0.Value));
					num2 = 81;
					continue;
				case 72:
					goto IL_0522;
				case 73:
				{
					string value2;
					if (!(value2 == RecordTableEnumerator.b("嘾⽀❂ⱄㅆ⁈⽊㡌⹎㵐", num)))
					{
						num2 = 66;
						continue;
					}
					sparklineGroup.VerticalAxisMinimum.ᜀ(SpartlineVerticalAxisType.Automatic);
					num2 = 27;
					continue;
				}
				case 74:
					num2 = 65;
					continue;
				case 75:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("夾⡀ㅂ㙄㍆", num)))
					{
						goto IL_1023;
					}
					goto IL_0747;
				case 76:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("刾⡀ⵂф㽆⁈㡊᥌㙎⅐㙒", num)))
					{
						num2 = 74;
						continue;
					}
					goto IL_1131;
				case 77:
					sparklineGroup.ShowFirstPoint = XmlConvert.ToBoolean(A_0.Value);
					num2 = 68;
					continue;
				case 78:
					num2 = 63;
					continue;
				case 79:
					num2 = 70;
					continue;
				case 80:
				{
					bool isEmptyElement;
					if (!isEmptyElement)
					{
						num2 = 105;
						continue;
					}
					goto IL_0C7E;
				}
				case 81:
					goto IL_0263;
				case 82:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("刾\u2040ㅂ⹄≆㭈㡊", num)))
					{
						num2 = 28;
						continue;
					}
					goto IL_05C6;
				case 83:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("嬾\u2040㝂⁄نㅈ≊㹌", num)))
					{
						num2 = 14;
						continue;
					}
					goto IL_0A8F;
				case 84:
					A_0.Read();
					num2 = 55;
					continue;
				case 85:
					A_0.Read();
					num2 = 89;
					continue;
				case 86:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("刾\u2040ⵂい♆╈يⱌ㝎", num)))
					{
						num2 = 13;
						continue;
					}
					goto IL_0358;
				case 87:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("嬾⡀あ㕄⭆⡈㉊ᕌ\u0e4e⥐㩒♔", num)))
					{
						num2 = 25;
						continue;
					}
					goto IL_0BF5;
				case 88:
					goto IL_0299;
				case 89:
					goto IL_07F2;
				case 90:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("儾⑀⑂⑄㍆⁈㵊⡌", num)))
					{
						num2 = 110;
						continue;
					}
					goto IL_0CCC;
				case 91:
					goto IL_1131;
				case 92:
				{
					bool isEmptyElement;
					if (!isEmptyElement)
					{
						num2 = 85;
						continue;
					}
					goto IL_07F2;
				}
				case 93:
					if (spr\u22D2.\u177F == null)
					{
						num2 = 26;
						continue;
					}
					goto IL_0522;
				case 94:
					num2 = 118;
					continue;
				case 95:
					goto IL_0CCC;
				case 96:
					goto IL_10D1;
				case 97:
					goto IL_0D94;
				case 98:
					num2 = 62;
					continue;
				case 99:
					goto IL_1107;
				case 100:
				{
					string value4;
					if (!(value4 == RecordTableEnumerator.b("堾\u2040㍂", num)))
					{
						num2 = 54;
						continue;
					}
					sparklineGroup.EmptyCellsType = SparklineEmptyCells.Gaps;
					num2 = 122;
					continue;
				}
				case 101:
					goto IL_025E;
				case 102:
				{
					string value;
					if ((value = A_0.Value) != null)
					{
						num2 = 78;
						continue;
					}
					goto IL_0975;
				}
				case 103:
					goto IL_0640;
				case 104:
					goto IL_0A8F;
				case 105:
					A_0.Skip();
					num2 = 115;
					continue;
				case 106:
				{
					string value4;
					if (!(value4 == RecordTableEnumerator.b("䔾⑀ㅂ⩄", num)))
					{
						num2 = 46;
						continue;
					}
					sparklineGroup.EmptyCellsType = SparklineEmptyCells.Zero;
					num2 = 103;
					continue;
				}
				case 107:
				{
					string value3;
					if ((value3 = A_0.Value) != null)
					{
						num2 = 64;
						continue;
					}
					goto IL_0299;
				}
				case 108:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("嬾⡀あ㕄⭆⡈㉊Ռ♎㕐㝒ご㥖", num)))
					{
						num2 = 30;
						continue;
					}
					goto IL_0E4A;
				case 109:
				{
					string value3;
					if (!(value3 == RecordTableEnumerator.b("嘾⽀❂ⱄㅆ⁈⽊㡌⹎㵐", num)))
					{
						num2 = 98;
						continue;
					}
					sparklineGroup.VerticalAxisMaximum.ᜀ(SpartlineVerticalAxisType.Automatic);
					num2 = 56;
					continue;
				}
				case 110:
					sparklineGroup.ShowNegativePoint = XmlConvert.ToBoolean(A_0.Value);
					num2 = 95;
					continue;
				case 111:
					num2 = 93;
					continue;
				case 112:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("匾⹀㑂", num)))
					{
						num2 = 130;
						continue;
					}
					goto IL_0FFE;
				case 113:
					num2 = 11;
					continue;
				case 114:
					num2 = 5;
					continue;
				case 115:
					goto IL_0C7E;
				case 116:
					num2 = 35;
					continue;
				case 117:
					num2 = 17;
					continue;
				case 118:
				{
					string value4;
					if ((value4 = A_0.Value) != null)
					{
						num2 = 79;
						continue;
					}
					goto IL_0640;
				}
				case 119:
					sparklineGroup.PlotRightToLeft = true;
					num2 = 52;
					continue;
				case 120:
					if (A_1 == null)
					{
						num2 = 40;
						continue;
					}
					num2 = 129;
					continue;
				case 121:
					goto IL_0975;
				case 122:
					goto IL_0640;
				case 124:
					goto IL_112C;
				case 125:
					goto IL_0573;
				case 126:
					goto IL_1107;
				case 127:
					goto IL_0E4A;
				case 128:
					goto IL_0975;
				case 129:
					if (A_0.LocalName != RecordTableEnumerator.b("䰾ㅀ≂㝄ⱆ╈≊⍌⩎ᙐ⅒㩔≖⥘", num))
					{
						num2 = 37;
						continue;
					}
					sparklineGroup = new SparklineGroup(A_1.ParentWorkbook);
					num2 = 31;
					continue;
				case 130:
					sparklineGroup.ShowLowPoint = XmlConvert.ToBoolean(A_0.Value);
					num2 = 1;
					continue;
				case 131:
					goto IL_1107;
				case 132:
					goto IL_044E;
				case 133:
					goto IL_0358;
				case 134:
					if (!A_0.IsEmptyElement)
					{
						num2 = 84;
						continue;
					}
					goto IL_11B9;
				case 135:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("刾\u2040ⵂい♆╈ي\u244cⅎ", num)))
					{
						num2 = 71;
						continue;
					}
					goto IL_0263;
				}
				if (A_0 == null)
				{
					num2 = 101;
					continue;
				}
				num2 = 120;
				continue;
				IL_0263:
				num2 = 7;
				continue;
				IL_0299:
				num2 = 76;
				continue;
				IL_0358:
				num2 = 135;
				continue;
				IL_044E:
				A_0.Read();
				num2 = 60;
				continue;
				IL_0522:
				num2 = 38;
				continue;
				IL_0573:
				num2 = 90;
				continue;
				IL_05C6:
				num2 = 0;
				continue;
				IL_0640:
				num2 = 82;
				continue;
				IL_0747:
				num2 = 29;
				continue;
				IL_07F2:
				sparklineGroup.HorizontalDateAxisRange = (CellRange)A_1.Range[A_0.Value];
				num2 = 80;
				continue;
				IL_0975:
				num2 = 83;
				continue;
				IL_0A8F:
				num2 = 41;
				continue;
				IL_0BF5:
				num2 = 108;
				continue;
				IL_0C7E:
				A_0.Skip();
				num2 = 131;
				continue;
				IL_0CCC:
				num2 = 87;
				continue;
				IL_0D94:
				num2 = 22;
				continue;
				IL_0E4A:
				num2 = 2;
				continue;
				IL_0E80:
				num2 = 134;
				continue;
				IL_0FFE:
				num2 = 75;
				continue;
				IL_1023:
				num2 = 77;
				continue;
				IL_10D1:
				num2 = 112;
				continue;
				IL_1107:
				num2 = 48;
				continue;
				IL_1131:
				num2 = 86;
			}
			IL_025E:
			throw new ArgumentNullException(RecordTableEnumerator.b("䴾⑀≂⅄≆㭈", num));
			IL_07ED:
			throw new XmlException();
			IL_0E0F:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰾⥀♂⁄㍆", num));
			IL_112C:
			IL_11B9:
			A_0.Read();
			return sparklineGroup;
		}
		}
	}

	// Token: 0x06004FAC RID: 20396 RVA: 0x0030A880 File Offset: 0x00309880
	private SparklineCollection ᜋ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 9;
		int num2 = 2;
		SparklineCollection sparklineCollection;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					num2 = 17;
					continue;
				}
				num2 = 18;
				continue;
			case 1:
				if (true)
				{
				}
				sparklineCollection.Add(this.ᜊ(A_0, A_1));
				A_0.Read();
				num2 = 13;
				continue;
			case 3:
				goto IL_0144;
			case 4:
				goto IL_0144;
			case 5:
				goto IL_0234;
			case 6:
				A_0.Read();
				num2 = 14;
				continue;
			case 7:
				if (!A_0.IsEmptyElement)
				{
					num2 = 6;
					continue;
				}
				goto IL_0234;
			case 8:
				IL_014F:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 5;
					continue;
				}
				num2 = 11;
				continue;
			case 9:
				num2 = 10;
				continue;
			case 10:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 16;
					continue;
				}
				goto IL_00F4;
			}
			case 11:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 9;
					continue;
				}
				A_0.Skip();
				num2 = 3;
				continue;
			case 12:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("䰾ㅀ≂㝄ⱆ╈≊⍌⩎", num))
				{
					num2 = 1;
					continue;
				}
				goto IL_00F4;
			}
			case 13:
				goto IL_0144;
			case 14:
				goto IL_0144;
			case 15:
				goto IL_0077;
			case 16:
				num2 = 12;
				continue;
			case 17:
				goto IL_0120;
			case 18:
				if (A_0.LocalName != RecordTableEnumerator.b("䰾ㅀ≂㝄ⱆ╈≊⍌⩎≐", num))
				{
					num2 = 19;
					continue;
				}
				sparklineCollection = new SparklineCollection();
				num2 = 7;
				continue;
			case 19:
				goto IL_01B1;
			}
			if (A_0 == null)
			{
				num2 = 15;
				continue;
			}
			num2 = 0;
			continue;
			IL_0234:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_014F;
			default:
				goto IL_024A;
			}
			IL_00F4:
			A_0.Skip();
			num2 = 4;
			continue;
			IL_0144:
			num2 = 8;
		}
		IL_0077:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴾⑀≂⅄≆㭈", num));
		IL_0120:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰾⥀♂⁄㍆", num));
		IL_01B1:
		throw new XmlException();
		IL_024A:
		if (false)
		{
		}
		return sparklineCollection;
	}

	// Token: 0x06004FAD RID: 20397 RVA: 0x0030AAE0 File Offset: 0x00309AE0
	private Sparkline ᜊ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 10;
		int num2 = 20;
		Sparkline sparkline;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!A_0.IsEmptyElement)
				{
					num2 = 33;
					continue;
				}
				goto IL_0410;
			case 1:
				goto IL_0131;
			case 2:
				goto IL_01D1;
			case 3:
				num2 = 13;
				continue;
			case 4:
				goto IL_03D3;
			case 5:
				goto IL_02A0;
			case 6:
				goto IL_01D3;
			case 7:
			{
				bool flag;
				if (!flag)
				{
					num2 = 28;
					continue;
				}
				goto IL_0396;
			}
			case 8:
				goto IL_01D3;
			case 9:
				A_0.Skip();
				num2 = 1;
				continue;
			case 10:
				A_0.Skip();
				num2 = 24;
				continue;
			case 11:
				if (A_1 == null)
				{
					num2 = 22;
					continue;
				}
				num2 = 27;
				continue;
			case 12:
				num2 = 19;
				continue;
			case 13:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("㌿㍁㙃⍅⹇", num)))
				{
					num2 = 21;
					continue;
				}
				bool flag = A_0.IsEmptyElement;
				num2 = 7;
				continue;
			}
			case 14:
				goto IL_02CD;
			case 15:
				goto IL_01D3;
			case 16:
				goto IL_00BD;
			case 17:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 35;
					continue;
				}
				num2 = 18;
				continue;
			case 18:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 12;
					continue;
				}
				A_0.Skip();
				num2 = 8;
				continue;
			case 19:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 23;
					continue;
				}
				goto IL_02CD;
			}
			case 21:
				num2 = 14;
				continue;
			case 22:
				goto IL_0391;
			case 23:
				num2 = 26;
				continue;
			case 24:
				goto IL_01BF;
			case 25:
				goto IL_0396;
			case 26:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("☿", num)))
				{
					num2 = 3;
					continue;
				}
				bool flag = A_0.IsEmptyElement;
				num2 = 29;
				continue;
			}
			case 27:
				if (A_0.LocalName != RecordTableEnumerator.b("㌿㉁╃㑅⍇♉╋⁍㕏", num))
				{
					num2 = 5;
					continue;
				}
				sparkline = new Sparkline();
				num2 = 0;
				continue;
			case 28:
				A_0.Read();
				num2 = 25;
				continue;
			case 29:
			{
				bool flag;
				if (!flag)
				{
					num2 = 34;
					continue;
				}
				goto IL_03D3;
			}
			case 30:
				goto IL_01D3;
			case 31:
			{
				bool flag;
				if (!flag)
				{
					num2 = 10;
					continue;
				}
				goto IL_01BF;
			}
			case 32:
			{
				bool flag;
				if (!flag)
				{
					num2 = 9;
					continue;
				}
				goto IL_0131;
			}
			case 33:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01D1;
				default:
					if (false)
					{
					}
					A_0.Read();
					num2 = 30;
					continue;
				}
				break;
			case 34:
				A_0.Read();
				num2 = 4;
				continue;
			case 35:
				goto IL_01F6;
			}
			if (A_0 == null)
			{
				num2 = 16;
				continue;
			}
			num2 = 11;
			continue;
			IL_0131:
			A_0.Skip();
			num2 = 6;
			continue;
			IL_01BF:
			A_0.Read();
			num2 = 2;
			continue;
			IL_01D3:
			num2 = 17;
			continue;
			IL_01D1:
			goto IL_01D3;
			IL_02CD:
			A_0.Skip();
			num2 = 15;
			continue;
			IL_0396:
			sparkline.RefRange = (CellRange)A_1.Range[A_0.Value];
			num2 = 31;
			continue;
			IL_03D3:
			sparkline.DataRange = (CellRange)A_1.Range[A_0.Value];
			num2 = 32;
		}
		IL_00BD:
		throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
		IL_01F6:
		goto IL_0410;
		IL_02A0:
		throw new XmlException();
		IL_0391:
		throw new ArgumentNullException(RecordTableEnumerator.b("㌿⩁⅃⍅㱇", num));
		IL_0410:
		if (true)
		{
		}
		return sparkline;
	}

	// Token: 0x06004FAE RID: 20398 RVA: 0x0030AF08 File Offset: 0x00309F08
	private void ᜂ(XmlReader A_0, XlsWorksheetBase A_1)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 15;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_017D;
				case 1:
				{
					string localName;
					if (localName == RecordTableEnumerator.b("ⵁ⡃⍅\u0747⡉♋⭍㍏♑", num))
					{
						num2 = 16;
						continue;
					}
					goto IL_0122;
				}
				case 2:
					goto IL_017D;
				case 3:
					A_0.Read();
					num2 = 0;
					continue;
				case 4:
					goto IL_011D;
				case 5:
					num2 = 1;
					continue;
				case 6:
				{
					XlsWorksheet xlsWorksheet;
					if (xlsWorksheet == null)
					{
						num2 = 21;
						continue;
					}
					sprᜭ sprᜭ = (sprᜭ)xlsWorksheet.OleObjects;
					num2 = 7;
					continue;
				}
				case 7:
					if (true)
					{
					}
					if (!A_0.IsEmptyElement)
					{
						num2 = 3;
						continue;
					}
					return;
				case 8:
					goto IL_017D;
				case 9:
				{
					if (A_0.LocalName != RecordTableEnumerator.b("ⵁ⡃⍅\u0747⡉♋⭍㍏♑❓", num))
					{
						num2 = 4;
						continue;
					}
					XlsWorksheet xlsWorksheet = A_1 as XlsWorksheet;
					num2 = 6;
					continue;
				}
				case 10:
					if (A_1 == null)
					{
						num2 = 13;
						continue;
					}
					num2 = 9;
					continue;
				case 11:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0122;
				}
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0087;
					default:
						if (false)
						{
						}
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 18;
							continue;
						}
						num2 = 19;
						continue;
					}
					break;
				case 13:
					goto IL_0151;
				case 14:
					num2 = 11;
					continue;
				case 16:
				{
					XlsWorksheet xlsWorksheet;
					sprᰑ sprᰑ = this.ᜉ(A_0, xlsWorksheet);
					sprᜭ sprᜭ;
					sprᜭ.ᜁ(sprᰑ);
					num2 = 20;
					continue;
				}
				case 17:
					goto IL_0090;
				case 18:
					goto IL_01BE;
				case 19:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 14;
						continue;
					}
					A_0.Skip();
					num2 = 2;
					continue;
				case 20:
					goto IL_017D;
				case 21:
					return;
				}
				goto IL_0081;
				IL_0087:
				num2 = 17;
				continue;
				IL_0081:
				if (A_0 == null)
				{
					goto IL_0087;
				}
				num2 = 10;
				continue;
				IL_0122:
				A_0.Skip();
				num2 = 8;
				continue;
				IL_017D:
				num2 = 12;
			}
			IL_0090:
			throw new ArgumentNullException(RecordTableEnumerator.b("ぁ⅃❅ⱇ⽉㹋", num));
			IL_011D:
			throw new XmlException();
			IL_0151:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅁⱃ⍅ⵇ㹉", num));
			IL_01BE:
			return;
		}
		}
	}

	// Token: 0x06004FAF RID: 20399 RVA: 0x0030B1CC File Offset: 0x0030A1CC
	private sprᰑ ᜉ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 6;
			sprᰑ sprᰑ;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0.LocalName != RecordTableEnumerator.b("⭃⩅ⵇՉ⹋\u244d㕏ㅑ⁓", num))
					{
						num2 = 19;
						continue;
					}
					sprᰑ = new sprᰑ(A_1);
					num2 = 3;
					continue;
				case 1:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⁃ぅ\u0947㥉㱋⭍㍏♑", num)))
					{
						num2 = 4;
						continue;
					}
					goto IL_031D;
				case 2:
					goto IL_0255;
				case 3:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㑃㑅❇ⵉՋ⩍", num)))
					{
						num2 = 12;
						continue;
					}
					goto IL_01CF;
				case 4:
					num2 = 9;
					continue;
				case 5:
				{
					if (true)
					{
					}
					sprᰑ.ᜀ(OleLinkType.Link);
					string text = this.ᜀ(A_0.Value, sprᰑ);
					sprᰑ.ᜈ(text);
					num2 = 14;
					continue;
				}
				case 7:
					goto IL_031D;
				case 8:
					goto IL_015F;
				case 9:
					if (A_0.Value == DVAspect.DVASPECT_ICON.ToString())
					{
						num2 = 11;
						continue;
					}
					goto IL_031D;
				case 10:
					sprᰑ.ᜀ(XmlConvert.ToInt32(A_0.Value));
					num2 = 2;
					continue;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02B2;
					default:
						if (false)
						{
						}
						sprᰑ.ᜀ(true);
						num2 = 7;
						continue;
					}
					break;
				case 12:
					sprᰑ.ᜀ(spr\u20E9.ᜁ(A_0.Value));
					num2 = 18;
					continue;
				case 13:
					goto IL_019C;
				case 14:
					goto IL_019C;
				case 15:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㝃⹅⥇㩉⥋ݍ㑏", num)))
					{
						num2 = 10;
						continue;
					}
					goto IL_0361;
				case 16:
				{
					string value = A_0.Value;
					sprᡟ sprᡟ = A_1.DataHolder;
					sprᡟ.ᜀ(A_1, value, sprᰑ);
					sprᰑ.ᜂ(value);
					sprᰑ.ᜀ(OleLinkType.Embed);
					num2 = 13;
					continue;
				}
				case 17:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⡃⽅♇ⅉ", num)))
					{
						num2 = 5;
						continue;
					}
					goto IL_013E;
				case 18:
					goto IL_01CF;
				case 19:
					goto IL_0139;
				case 20:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("ⵃ≅", num), RecordTableEnumerator.b("ⱃ㉅㱇㩉癋慍罏⅑㝓㹕㵗㝙㵛ⵝ也ൡᑣ\u0365٧ቩūɭᙯᵱٳ᭵\u1977\u0e79\u0f7b偽\uef7f\uf081\ue383ꦅ\ue787\uec89\uea8b\ue78d\uf38f\uf791킓秊ﮗ\uef99\uf19bﮝ캟횡讣钥颧骩骫膭슯ힱ\ud8b3ힵ첷펹펻킽뎿\uaac1귃뛅믇", num)))
					{
						num2 = 16;
						continue;
					}
					num2 = 17;
					continue;
				case 21:
					goto IL_0094;
				case 22:
					if (A_1 == null)
					{
						num2 = 8;
						continue;
					}
					num2 = 0;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 21;
					continue;
				}
				num2 = 22;
				continue;
				IL_019C:
				num2 = 15;
				continue;
				IL_01CF:
				num2 = 1;
				continue;
				IL_031D:
				num2 = 20;
			}
			IL_0094:
			throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
			IL_0139:
			throw new XmlException();
			IL_013E:
			throw new XmlException();
			IL_015F:
			goto IL_02B2;
			IL_0255:
			goto IL_0361;
			IL_02B2:
			throw new ArgumentNullException(RecordTableEnumerator.b("㝃⹅ⵇ⽉㡋", num));
			IL_0361:
			A_0.Read();
			return sprᰑ;
		}
		}
	}

	// Token: 0x06004FB0 RID: 20400 RVA: 0x0030B544 File Offset: 0x0030A544
	private string ᜀ(string A_0, sprᰑ A_1)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			string text;
			string text2;
			for (;;)
			{
				int num2 = A_0.IndexOf('!');
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num3 = 8;
						continue;
					case 1:
						goto IL_019B;
					case 2:
						if (num2 < 0)
						{
							num3 = 6;
							continue;
						}
						text = A_0.Substring(0, num2);
						text2 = A_0.Substring(num2 + 1, A_0.Length - num2 - 1);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_013C;
						default:
							if (false)
							{
							}
							num3 = 9;
							continue;
						}
						break;
					case 3:
						num3 = 4;
						continue;
					case 4:
						if (text[text.Length - 1] != ']')
						{
							num3 = 1;
							continue;
						}
						if (true)
						{
						}
						text = text.Substring(1, text.Length - 2);
						num3 = 7;
						continue;
					case 5:
						goto IL_013A;
					case 6:
						goto IL_0075;
					case 7:
						if (text2[0] == '\'')
						{
							num3 = 0;
							continue;
						}
						goto IL_01A0;
					case 8:
						if (text2[text2.Length - 1] == '\'')
						{
							num3 = 10;
							continue;
						}
						goto IL_01A0;
					case 9:
						if (text[0] == '[')
						{
							num3 = 3;
							continue;
						}
						goto IL_00BA;
					case 10:
						text2 = text2.Substring(1, text2.Length - 2);
						num3 = 5;
						continue;
					}
					break;
				}
			}
			IL_0075:
			goto IL_013C;
			IL_00BA:
			throw new XmlException();
			IL_013A:
			goto IL_01A0;
			IL_013C:
			throw new XmlException();
			IL_019B:
			goto IL_00BA;
			IL_01A0:
			int num4 = int.Parse(text);
			text2 = text2.Replace(RecordTableEnumerator.b("ᠾ晀", num), RecordTableEnumerator.b("ᠾ", num));
			XlsExternWorkbook xlsExternWorkbook = this.ᜉ.ExternWorkbooks[num4 - 1];
			return xlsExternWorkbook.URL;
		}
		}
	}

	// Token: 0x06004FB1 RID: 20401 RVA: 0x0030B738 File Offset: 0x0030A738
	private void ᜂ(XmlReader A_0, XlsWorksheet A_1, string A_2)
	{
		int num = 12;
		for (;;)
		{
			IL_0009:
			int num2 = 10;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_0077;
				case 1:
					if (A_0 == null)
					{
						num2 = 8;
						continue;
					}
					new List<string>();
					num2 = 16;
					continue;
				case 2:
					num2 = 12;
					continue;
				case 3:
					goto IL_014A;
				case 4:
					goto IL_014A;
				case 5:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 2;
						continue;
					}
					A_0.Skip();
					num2 = 6;
					continue;
				case 6:
					goto IL_014A;
				case 7:
					A_0.Read();
					num2 = 4;
					continue;
				case 8:
					goto IL_0117;
				case 9:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 17;
						continue;
					}
					num2 = 5;
					continue;
				case 11:
					this.ᜁ(A_0, A_1, A_2);
					num2 = 3;
					continue;
				case 12:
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
						string localName;
						if ((localName = A_0.LocalName) != null)
						{
							num2 = 15;
							continue;
						}
						goto IL_0197;
					}
					}
					break;
				case 13:
					goto IL_014A;
				case 14:
				{
					string localName;
					if (localName == RecordTableEnumerator.b("㙁╃⑅⑇⽉\u1c4b⽍≏♑", num))
					{
						num2 = 11;
						continue;
					}
					goto IL_0197;
				}
				case 15:
					num2 = 14;
					continue;
				case 16:
					if (!A_0.IsEmptyElement)
					{
						num2 = 7;
						continue;
					}
					goto IL_0204;
				case 17:
					goto IL_016A;
				}
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 1;
				continue;
				IL_014A:
				num2 = 9;
				continue;
				IL_0197:
				A_0.Skip();
				num2 = 13;
			}
		}
		IL_0077:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅁⱃ⍅ⵇ㹉", num));
		IL_0117:
		throw new ArgumentNullException(RecordTableEnumerator.b("ぁ⅃❅ⱇ⽉㹋", num));
		IL_016A:
		IL_0204:
		A_0.Read();
	}

	// Token: 0x06004FB2 RID: 20402 RVA: 0x0030B950 File Offset: 0x0030A950
	private string ᜁ(XmlReader A_0, XlsWorksheet A_1, string A_2)
	{
		int num = 14;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00DC:
			if (A_0.MoveToAttribute(RecordTableEnumerator.b("ⵃ≅", num), RecordTableEnumerator.b("ⱃ㉅㱇㩉癋慍罏⅑㝓㹕㵗㝙㵛ⵝ也ൡᑣ\u0365٧ቩūɭᙯᵱٳ᭵\u1977\u0e79\u0f7b偽\uef7f\uf081\ue383ꦅ\ue787\uec89\uea8b\ue78d\uf38f\uf791킓秊ﮗ\uef99\uf19bﮝ캟횡讣钥颧骩骫膭슯ힱ\ud8b3ힵ첷펹펻킽뎿\uaac1귃뛅믇", num)))
			{
				string value = A_0.Value;
				A_1.DataHolder.ᜀ(A_1, value, A_2);
				A_0.MoveToElement();
				A_0.Skip();
				return value;
			}
			if (true)
			{
			}
			num2 = 2;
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
				if (A_0.LocalName != RecordTableEnumerator.b("ぃ❅⩇♉⥋ṍㅏ⁑⁓", num))
				{
					num2 = 4;
					continue;
				}
				num2 = 7;
				continue;
			case 2:
				goto IL_0113;
			case 3:
				goto IL_00B5;
			case 4:
				goto IL_009D;
			case 5:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 1;
				continue;
			case 6:
				goto IL_0060;
			case 7:
				goto IL_00DC;
			}
			if (A_0 == null)
			{
				num2 = 6;
			}
			else
			{
				num2 = 5;
			}
		}
		IL_0060:
		throw new ArgumentException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
		IL_009D:
		throw new XmlException();
		IL_00B5:
		throw new ArgumentException(RecordTableEnumerator.b("㝃⹅ⵇ⽉㡋", num));
		IL_0113:
		throw new XmlException();
	}

	// Token: 0x06004FB3 RID: 20403 RVA: 0x0030BAAC File Offset: 0x0030AAAC
	private void ᜈ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 4;
		for (;;)
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					if (A_0 == null)
					{
						num2 = 4;
						continue;
					}
					num2 = 5;
					continue;
				case 2:
					goto IL_003F;
				case 3:
					goto IL_0092;
				case 4:
					goto IL_00E3;
				case 5:
					if (A_0.LocalName != RecordTableEnumerator.b("夹医倽㐿ぁ⭃⩅㭇", num))
					{
						num2 = 3;
						continue;
					}
					goto IL_00E5;
				}
				if (A_1 == null)
				{
					num2 = 2;
				}
				else
				{
					num2 = 0;
				}
			}
			IL_003F:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0055;
			}
		}
		IL_0055:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䤹吻嬽┿㙁", num));
		IL_0092:
		throw new XmlException();
		IL_00E3:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻弽\u243f❁㙃", num));
		IL_00E5:
		sprᡟ sprᡟ = A_1.DataHolder;
		MemoryStream memoryStream = new MemoryStream();
		XmlWriter xmlWriter = UtilityMethods.ᜀ(memoryStream, Encoding.UTF8);
		xmlWriter.WriteNode(A_0, false);
		xmlWriter.Flush();
		sprᡟ.ᜀ(memoryStream);
	}

	// Token: 0x06004FB4 RID: 20404 RVA: 0x0030BBCC File Offset: 0x0030ABCC
	private void ᜀ(XmlReader A_0, XlsWorksheetBase A_1, string A_2)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 8;
			ushort num3;
			bool flag;
			SheetProtectionType sheetProtectionType;
			for (;;)
			{
				string[] array;
				spr\u2306.ᜀ ᜀ;
				int num4;
				int num5;
				switch (num2)
				{
				case 0:
				{
					string value = A_0.Value;
					num3 = ushort.Parse(value, NumberStyles.AllowHexSpecifier);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0203;
					default:
						if (false)
						{
						}
						num2 = 13;
						continue;
					}
					break;
				}
				case 1:
					goto IL_015E;
				case 2:
					goto IL_0139;
				case 3:
					array = sprᱳ.\u1717;
					ᜀ = new spr\u2306.ᜀ(this.ᜀ);
					num2 = 12;
					continue;
				case 4:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㡇⭉㽋㵍❏㵑♓㉕", num)))
					{
						num2 = 0;
						continue;
					}
					goto IL_00C8;
				case 5:
					goto IL_0091;
				case 6:
					goto IL_015E;
				case 7:
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					num2 = 17;
					continue;
				case 8:
					if (true)
					{
					}
					break;
				case 9:
					goto IL_017F;
				case 10:
					flag = XmlConvert.ToBoolean(A_0.Value);
					num2 = 5;
					continue;
				case 11:
					if (A_0.MoveToAttribute(A_2))
					{
						num2 = 10;
						continue;
					}
					goto IL_0091;
				case 12:
					goto IL_0104;
				case 13:
					goto IL_00C8;
				case 14:
					if (num4 >= num5)
					{
						num2 = 9;
						continue;
					}
					goto IL_0203;
				case 15:
					if (A_1 is XlsChart)
					{
						num2 = 3;
						continue;
					}
					goto IL_0104;
				case 16:
					goto IL_0201;
				case 17:
					if (A_0.LocalName != RecordTableEnumerator.b("㭇≉⥋⭍\u244fɑ♓㥕ⱗ㽙㽛⩝य़ൡ\u0a63", num))
					{
						num2 = 16;
						continue;
					}
					sheetProtectionType = SheetProtectionType.None;
					num3 = 0;
					num2 = 4;
					continue;
				case 18:
					goto IL_008C;
				}
				if (A_0 == null)
				{
					num2 = 18;
					continue;
				}
				num2 = 7;
				continue;
				IL_0091:
				array = sprᱳ.\u1719;
				ᜀ = new spr\u2306.ᜀ(this.ᜁ);
				num2 = 15;
				continue;
				IL_00C8:
				flag = false;
				num2 = 11;
				continue;
				IL_0104:
				num4 = 0;
				num5 = array.Length;
				num2 = 1;
				continue;
				IL_015E:
				num2 = 14;
				continue;
				IL_0203:
				sheetProtectionType = ᜀ(A_0, array[num4], sprᱳ.\u171A[num4], sprᱳ.\u171B[num4], sheetProtectionType);
				num4++;
				num2 = 6;
			}
			IL_008C:
			throw new ArgumentNullException(RecordTableEnumerator.b("㽇㡉╋㩍㕏⁑", num));
			IL_0139:
			throw new ArgumentNullException(RecordTableEnumerator.b("㭇≉⥋⭍\u244f", num));
			IL_017F:
			A_1.ᜀ(num3, sheetProtectionType);
			A_1.ProtectContents = flag;
			A_0.Read();
			return;
			IL_0201:
			throw new XmlException();
		}
		}
	}

	// Token: 0x06004FB5 RID: 20405 RVA: 0x0030BE9C File Offset: 0x0030AE9C
	private SheetProtectionType ᜁ(XmlReader A_0, string A_1, SheetProtectionType A_2, bool A_3, SheetProtectionType A_4)
	{
		int num = 18;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				A_4 |= A_2;
				goto IL_00B4;
			case 1:
			{
				bool flag;
				if (flag)
				{
					num2 = 0;
					continue;
				}
				A_4 &= ~A_2;
				num2 = 8;
				continue;
			}
			case 3:
				goto IL_016B;
			case 4:
				if (A_1 != null)
				{
					num2 = 5;
					continue;
				}
				goto IL_011A;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B4;
				default:
					if (false)
					{
					}
					num2 = 7;
					continue;
				}
				break;
			case 6:
				if (A_0.MoveToAttribute(A_1))
				{
					num2 = 10;
					continue;
				}
				goto IL_005A;
			case 7:
			{
				if (A_1.Length == 0)
				{
					num2 = 3;
					continue;
				}
				bool flag = A_3;
				num2 = 6;
				continue;
			}
			case 8:
				goto IL_0118;
			case 9:
				goto IL_005A;
			case 10:
			{
				bool flag = XmlConvert.ToBoolean(A_0.Value);
				num2 = 9;
				continue;
			}
			case 11:
				goto IL_00C7;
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
			IL_005A:
			num2 = 1;
			continue;
			IL_00B4:
			if (true)
			{
			}
			num2 = 11;
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩇⽉ⵋ⩍㕏⁑", num));
		IL_00C7:
		IL_0118:
		return A_4;
		IL_011A:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⥇㹉㡋㱍㥏け⅓≕㵗ᑙ㵛㍝՟", num));
		IL_016B:
		goto IL_011A;
	}

	// Token: 0x06004FB6 RID: 20406 RVA: 0x0030C018 File Offset: 0x0030B018
	private SheetProtectionType ᜀ(XmlReader A_0, string A_1, SheetProtectionType A_2, bool A_3, SheetProtectionType A_4)
	{
		int num = 2;
		int num2 = 8;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				if (A_1.Length == 0)
				{
					num2 = 3;
					continue;
				}
				bool flag = A_3;
				num2 = 12;
				continue;
			}
			case 1:
				goto IL_0110;
			case 2:
				goto IL_00BF;
			case 3:
				goto IL_016B;
			case 4:
				goto IL_005A;
			case 5:
			{
				bool flag = XmlConvert.ToBoolean(A_0.Value);
				num2 = 4;
				continue;
			}
			case 6:
				A_4 |= A_2;
				goto IL_00B4;
			case 7:
				if (A_1 != null)
				{
					num2 = 9;
					continue;
				}
				goto IL_0112;
			case 9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B4;
				default:
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			case 10:
				goto IL_0058;
			case 11:
			{
				bool flag;
				if (flag)
				{
					num2 = 6;
					continue;
				}
				A_4 &= ~A_2;
				num2 = 1;
				continue;
			}
			case 12:
				if (A_0.MoveToAttribute(A_1))
				{
					num2 = 5;
					continue;
				}
				goto IL_005A;
			}
			if (A_0 == null)
			{
				num2 = 10;
				continue;
			}
			num2 = 7;
			continue;
			IL_005A:
			num2 = 11;
			continue;
			IL_00B4:
			num2 = 2;
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
		IL_00BF:
		IL_0110:
		return A_4;
		IL_0112:
		if (true)
		{
		}
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("夷丹䠻䰽⤿⁁ㅃ㉅ⵇщⵋ⍍㕏", num));
		IL_016B:
		goto IL_0112;
	}

	// Token: 0x06004FB7 RID: 20407 RVA: 0x0030C194 File Offset: 0x0030B194
	private void ᜇ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 3;
		int num2 = 15;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0152;
			case 1:
				goto IL_0172;
			case 2:
				num2 = 16;
				continue;
			case 3:
				if (A_0.LocalName != RecordTableEnumerator.b("倸尺匼倾㍀♂⅄Ɇ㭈㥊≌㵎≐", num))
				{
					num2 = 4;
					continue;
				}
				num2 = 13;
				continue;
			case 4:
				goto IL_01FA;
			case 5:
				goto IL_0152;
			case 6:
				if (A_1 == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 3;
				continue;
			case 7:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 1;
					continue;
				}
				num2 = 12;
				continue;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A6;
				default:
					goto IL_00D8;
				}
				break;
			case 9:
				A_0.Read();
				num2 = 10;
				continue;
			case 10:
				goto IL_0152;
			case 11:
				goto IL_0073;
			case 12:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 2;
					continue;
				}
				goto IL_00F2;
			case 13:
				if (!A_0.IsEmptyElement)
				{
					num2 = 9;
					continue;
				}
				goto IL_01FF;
			case 14:
				goto IL_00A6;
			case 16:
				if (A_0.LocalName == RecordTableEnumerator.b("倸尺匼倾㍀♂⅄Ɇ㭈㥊≌㵎", num))
				{
					num2 = 14;
					continue;
				}
				goto IL_00F2;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 11;
				continue;
			}
			num2 = 6;
			continue;
			IL_00A6:
			this.ᜆ(A_0, A_1);
			num2 = 5;
			continue;
			IL_00F2:
			A_0.Read();
			num2 = 0;
			continue;
			IL_0152:
			num2 = 7;
		}
		IL_0073:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
		IL_00D8:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䨸区堼娾㕀", num));
		IL_0172:
		goto IL_01FF;
		IL_01FA:
		throw new XmlException();
		IL_01FF:
		A_0.Read();
	}

	// Token: 0x06004FB8 RID: 20408 RVA: 0x0030C3A8 File Offset: 0x0030B3A8
	private void ᜆ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			string text;
			IgnoreErrorType ignoreErrorType;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_0222;
				case 1:
					goto IL_00E4;
				case 2:
					goto IL_0088;
				case 4:
					goto IL_013F;
				case 5:
					if (true)
					{
					}
					if (text == null)
					{
						num2 = 0;
						continue;
					}
					goto IL_0289;
				case 6:
				{
					if (A_0.LocalName != RecordTableEnumerator.b("⭁⍃⡅❇㡉⥋⩍ᕏ⁑♓㥕⩗", num))
					{
						num2 = 17;
						continue;
					}
					ignoreErrorType = IgnoreErrorType.None;
					text = null;
					num3 = 0;
					int attributeCount = A_0.AttributeCount;
					num2 = 11;
					continue;
				}
				case 7:
				{
					int num4;
					ignoreErrorType |= spr\u1B7A.ᡂ[num4];
					num2 = 9;
					continue;
				}
				case 8:
					if (A_1 == null)
					{
						num2 = 4;
						continue;
					}
					num2 = 6;
					continue;
				case 9:
					goto IL_0227;
				case 10:
					text = A_0.Value;
					num2 = 13;
					continue;
				case 11:
					goto IL_00E4;
				case 12:
				{
					int num4 = Array.IndexOf<string>(spr\u1B7A.ᡅ, A_0.LocalName);
					num2 = 19;
					continue;
				}
				case 13:
					goto IL_0227;
				case 14:
					num2 = 5;
					continue;
				case 15:
				{
					int attributeCount;
					if (num3 >= attributeCount)
					{
						num2 = 14;
						continue;
					}
					A_0.MoveToAttribute(num3);
					num2 = 16;
					continue;
				}
				case 16:
					if (A_0.LocalName == RecordTableEnumerator.b("ㅁ㕃㑅ⵇⱉ", num))
					{
						num2 = 10;
						continue;
					}
					num2 = 18;
					continue;
				case 17:
					goto IL_01F3;
				case 18:
					if (XmlConvert.ToBoolean(A_0.Value))
					{
						num2 = 12;
						continue;
					}
					goto IL_0227;
				case 19:
				{
					int num4;
					if (num4 >= 0)
					{
						num2 = 7;
						continue;
					}
					goto IL_0227;
				}
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 8;
				continue;
				IL_00E4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_023C;
				default:
					if (false)
					{
					}
					num2 = 15;
					continue;
				}
				IL_0227:
				num3++;
				num2 = 1;
			}
			IL_0088:
			throw new ArgumentNullException(RecordTableEnumerator.b("ぁ⅃❅ⱇ⽉㹋", num));
			IL_013F:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅁⱃ⍅ⵇ㹉", num));
			IL_01F3:
			goto IL_023C;
			IL_0222:
			throw new XmlException();
			IL_023C:
			throw new XmlException();
			IL_0289:
			this.ᜀ(text, ignoreErrorType, A_1);
			A_0.MoveToElement();
			A_0.Read();
			return;
		}
		}
	}

	// Token: 0x06004FB9 RID: 20409 RVA: 0x0030C658 File Offset: 0x0030B658
	private void ᜀ(string A_0, IgnoreErrorType A_1, XlsWorksheet A_2)
	{
		switch (0)
		{
		default:
		{
			spr\u1F7E spr_u1F7E;
			for (;;)
			{
				spr_u1F7E = new spr\u1F7E(A_1);
				string[] array = A_0.Split(new char[] { ' ' });
				IWorkbook workbook = A_2.Workbook;
				int num = 0;
				int num2 = array.Length;
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_005F;
					case 1:
						goto IL_005F;
					case 2:
					{
						if (num >= num2)
						{
							goto IL_0092;
						}
						int num4;
						int num5;
						int num6;
						int num7;
						sprṔ.ᜀ(array[num], workbook, out num4, out num5, out num6, out num7);
						Rectangle rectangle = Rectangle.FromLTRB(num5 - 1, num4 - 1, num7 - 1, num6 - 1);
						spr_u1F7E.ᜄ(rectangle);
						num++;
						num3 = 0;
						continue;
					}
					case 3:
						goto IL_00A8;
					}
					break;
					IL_005F:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0092:
						num3 = 3;
						break;
					default:
						if (false)
						{
						}
						num3 = 2;
						break;
					}
				}
			}
			IL_00A8:
			A_2.ErrorIndicators.ᜀ(spr_u1F7E);
			return;
		}
		}
	}

	// Token: 0x06004FBA RID: 20410 RVA: 0x0030C764 File Offset: 0x0030B764
	private void ᜅ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 4;
		int num2 = 16;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				goto IL_0073;
			case 1:
				goto IL_0147;
			case 2:
				this.ᜄ(A_0, A_1);
				num2 = 13;
				continue;
			case 3:
				goto IL_0147;
			case 4:
				if (A_0.LocalName == RecordTableEnumerator.b("夹䤻䴽㐿ⵁ⥃ᙅ㩇", num))
				{
					num2 = 2;
					continue;
				}
				goto IL_00D6;
			case 5:
				num2 = 4;
				continue;
			case 6:
				goto IL_0167;
			case 7:
				if (A_1 == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 9;
				continue;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01D3;
				default:
					goto IL_011B;
				}
				break;
			case 9:
				goto IL_01D3;
			case 10:
				if (!A_0.IsEmptyElement)
				{
					num2 = 14;
					continue;
				}
				goto IL_01FE;
			case 11:
				goto IL_01F9;
			case 12:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 5;
					continue;
				}
				goto IL_00D6;
			case 13:
				goto IL_0147;
			case 14:
				A_0.Read();
				num2 = 1;
				continue;
			case 15:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 6;
					continue;
				}
				num2 = 12;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num2 = 7;
			continue;
			IL_00D6:
			A_0.Skip();
			num2 = 3;
			continue;
			IL_0147:
			num2 = 15;
			continue;
			IL_01D3:
			if (A_0.LocalName != RecordTableEnumerator.b("夹䤻䴽㐿ⵁ⥃ᙅ㩇╉㱋⭍≏♑㵓㍕⭗", num))
			{
				num2 = 11;
			}
			else
			{
				num2 = 10;
			}
		}
		IL_0073:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻弽\u243f❁㙃", num));
		IL_011B:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䤹吻嬽┿㙁", num));
		IL_0167:
		goto IL_01FE;
		IL_01F9:
		throw new XmlException();
		IL_01FE:
		A_0.Read();
	}

	// Token: 0x06004FBB RID: 20411 RVA: 0x0030C978 File Offset: 0x0030B978
	private void ᜄ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 19;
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
					if (!A_0.MoveToAttribute(RecordTableEnumerator.b("⁈⽊", num), RecordTableEnumerator.b("ⅈ㽊㥌㽎歐籒穔\u2456㩘㍚㡜㉞`\u1062䭤ࡦᥨ\u0e6a\u036cᝮᱰὲ፴ᡶ\u0b78ᙺᱼ\u0b7e\uf280궂\uea84\uf586\uee88ꒊ\ue28c\ue98e\uf790朗\uf694\uf296\udd98\uf49aﺜ\uea9e철욢쮤펦蚨馪鶬龮螰鲲잴튶햸\udaba즼횾껀귂뛄꿆ꃈ믊뻌", num)))
					{
						num2 = 6;
						continue;
					}
					goto IL_0178;
				case 1:
					if (A_1 == null)
					{
						num2 = 8;
						continue;
					}
					num2 = 2;
					continue;
				case 2:
					if (true)
					{
					}
					if (A_0.LocalName != RecordTableEnumerator.b("⩈㹊㹌㭎㹐㹒Ք╖", num))
					{
						num2 = 9;
						continue;
					}
					num2 = 5;
					continue;
				case 3:
					goto IL_0067;
				case 5:
				{
					if (!A_0.MoveToAttribute(RecordTableEnumerator.b("❈⩊⁌⩎", num)))
					{
						num2 = 7;
						continue;
					}
					string value = A_0.Value;
					num2 = 0;
					continue;
				}
				case 6:
					goto IL_00D5;
				case 7:
					goto IL_0119;
				case 8:
					goto IL_008D;
				case 9:
					goto IL_015F;
				}
				if (A_0 == null)
				{
					num2 = 3;
				}
				else
				{
					num2 = 1;
				}
			}
			IL_0067:
			throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊ⱌ⭎㑐⅒", num));
			IL_006F:
			throw new XmlException();
			IL_008D:
			throw new ArgumentNullException(RecordTableEnumerator.b("㩈⍊⡌⩎═", num));
			IL_00D5:
			throw new XmlException();
			IL_0119:
			throw new XmlException();
			IL_015F:
			goto IL_006F;
			IL_0178:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_006F;
			default:
			{
				if (false)
				{
				}
				string value2 = A_0.Value;
				IWorksheetCustomProperties customProperties = A_1.CustomProperties;
				string value;
				ICustomProperty customProperty = customProperties.Add(value);
				customProperty.Value = this.ᜀ(value2, A_1.DataHolder);
				A_0.MoveToElement();
				A_0.Skip();
				return;
			}
			}
			break;
		}
		}
	}

	// Token: 0x06004FBC RID: 20412 RVA: 0x0030CB50 File Offset: 0x0030BB50
	private static int ᜌ(string A_0)
	{
		int num = 14;
		while (A_0.StartsWith(RecordTableEnumerator.b("楃", num)))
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
				return XmlConvert.ToInt32(A_0);
			}
		}
		return (int)XmlConvert.ToUInt32(A_0);
	}

	// Token: 0x06004FBD RID: 20413 RVA: 0x0030CBBC File Offset: 0x0030BBBC
	private string ᜀ(string A_0, sprᡟ A_1)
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
		RelationsCollection relationsCollection = A_1.ᜇ();
		sprᦨ sprᦨ = relationsCollection[A_0];
		relationsCollection.Remove(A_0);
		string text = A_1.ᜉ().ᜇ();
		text = Path.GetDirectoryName(text);
		text = text.Replace('\\', '/');
		byte[] array = A_1.ᜋ().ᜀ(sprᦨ, text, true);
		return Encoding.Unicode.GetString(array, 0, array.Length);
	}

	// Token: 0x06004FBE RID: 20414 RVA: 0x0030CC4C File Offset: 0x0030BC4C
	internal static void ᜀ(XmlReader A_0, XlsWorksheetBase A_1, RelationsCollection A_2)
	{
		int num = 7;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00A0;
			case 2:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 6;
				continue;
			case 3:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("吼嬾", num), RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㑚ⵜ㩞འ᭢ࡤ୦ཨѪὬɮၰݲٴ奶ᙸॺ\u1a7c偾\uee80\ue582\ue384\uee86\uea88\uee8a즌\ue08e\uf290\ue692\uf894\uf296\uf798\uef9a늜궞醠鎢鎤袦\udba8캪솬캮얰\udab2\udab4\ud9b6쪸펺풼쾾닀", num)))
				{
					num2 = 7;
					continue;
				}
				goto IL_0146;
			case 4:
				goto IL_0088;
			case 5:
				goto IL_0044;
			case 6:
				if (A_0.LocalName != RecordTableEnumerator.b("儼娾♀≂♄㹆\u0d48㥊ⱌ㡎㡐㵒㉔ὖ\u1f58", num))
				{
					num2 = 4;
					continue;
				}
				num2 = 3;
				continue;
			case 7:
				goto IL_012D;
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
		IL_0044:
		throw new ArgumentNullException(RecordTableEnumerator.b("似娾\u2040❂⁄㕆", num));
		IL_0088:
		throw new XmlException(RecordTableEnumerator.b("格儾⑀㭂㕄≆⩈㽊⡌⭎煐⭒㡔㭖祘⽚㱜㡞你", num));
		IL_00A0:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("丼圾⑀♂ㅄ", num));
		IL_012D:
		string value = A_0.Value;
		sprᡟ sprᡟ = A_1.DataHolder;
		sprᡟ.ᜁ(value);
		sprᡟ.ᜀ(A_1.HeaderFooterShapes, value, A_2);
		A_0.MoveToElement();
		A_0.Skip();
		return;
		IL_0146:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0044;
		default:
			if (false)
			{
			}
			throw new XmlException(RecordTableEnumerator.b("樼䴾⹀ⵂ≄杆ㅈ♊⅌潎㝐㱒❔㩖㡘⽚", num));
		}
	}

	// Token: 0x06004FBF RID: 20415 RVA: 0x0030CDD8 File Offset: 0x0030BDD8
	private void ᜀ(XmlReader A_0, XlsWorksheet A_1, Dictionary<string, object> A_2)
	{
		int num = 4;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_011F;
			case 1:
				if (A_1 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 7;
				continue;
			case 2:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("匹堻", num), RecordTableEnumerator.b("刹䠻䨽〿硁歃楅㭇⥉\u244b⭍㵏㍑❓硕㝗⩙㥛そᡟཡࡣeݧᡩū\u0f6dѯű婳\u1975\u0a77ᵹ卻ᅽ\ue67f\ue481\ued83\ue585\ued87캉\ue38b\ued8d\ue58fﾑ\uf193\uf895\uec97떙꺛꺝邟钡讣풥춧용춫\udaad\ud9af\uddb1\udab3억킷펹첻춽", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_0140;
			case 4:
				goto IL_0088;
			case 5:
				goto IL_0044;
			case 6:
				goto IL_00A0;
			case 7:
				if (A_0.LocalName != RecordTableEnumerator.b("帹主弽㜿⭁⩃ⅅ", num))
				{
					num2 = 4;
					continue;
				}
				num2 = 2;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 5;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_0044:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻弽\u243f❁㙃", num));
		IL_0088:
		throw new XmlException(RecordTableEnumerator.b("漹刻嬽㠿㉁⅃╅㱇⽉⡋湍⡏㽑㡓癕ⱗ㭙㭛灝", num));
		IL_00A0:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤹吻嬽┿㙁", num));
		IL_011F:
		if (true)
		{
		}
		string value = A_0.Value;
		sprᡟ sprᡟ = A_1.DataHolder;
		sprᡟ.ᜀ(A_1, value, A_2);
		sprᡟ.ᜃ(value);
		A_0.MoveToElement();
		A_0.Skip();
		return;
		IL_0140:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0044;
		default:
			if (false)
			{
			}
			throw new XmlException(RecordTableEnumerator.b("洹主儽⸿╁摃㹅╇♉汋⡍㽏⁑㥓㝕ⱗ", num));
		}
	}

	// Token: 0x06004FC0 RID: 20416 RVA: 0x0030CF60 File Offset: 0x0030BF60
	private void ᜁ(XmlReader A_0, XlsWorksheetBase A_1)
	{
		int num = 0;
		if (true)
		{
		}
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("張尷", num), RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ᕹ\u1a7b\u187d\ue97f\ue181\ue183슅\ue787\ue989曆\ue38d\uf58fﲑ\ue093릕ꪗꪙ겛ꢝ辟킡솣쪥즧\udea9얫솭\udeaf솱\udcb3\udfb5좷즹", num)))
				{
					num2 = 1;
					continue;
				}
				goto IL_0146;
			case 1:
				goto IL_012D;
			case 2:
				goto IL_0090;
			case 3:
				goto IL_004C;
			case 4:
				if (A_1 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 5;
				continue;
			case 5:
				if (A_0.LocalName != RecordTableEnumerator.b("娵崷崹崻崽㤿ف㙃❅㽇⍉≋⥍", num))
				{
					num2 = 2;
					continue;
				}
				num2 = 0;
				continue;
			case 6:
				goto IL_00A8;
			}
			if (A_0 == null)
			{
				num2 = 3;
			}
			else
			{
				num2 = 4;
			}
		}
		IL_004C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷嬹堻嬽㈿", num));
		IL_0090:
		throw new XmlException(RecordTableEnumerator.b("挵嘷弹䐻丽┿⅁ぃ⍅ⱇ橉㑋⍍㱏牑⁓㝕㽗瑙", num));
		IL_00A8:
		throw new ArgumentNullException(RecordTableEnumerator.b("䔵倷弹夻䨽", num));
		IL_012D:
		string value = A_0.Value;
		sprᡟ sprᡟ = A_1.DataHolder;
		sprᡟ.ᜀ(A_1.InnerShapes, value, null);
		sprᡟ.ᜄ(value);
		A_0.MoveToElement();
		A_0.Skip();
		return;
		IL_0146:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_004C;
		default:
			if (false)
			{
			}
			throw new XmlException(RecordTableEnumerator.b("愵䨷唹刻夽怿㩁⥃⩅桇ⱉ⍋㱍㵏㍑⁓", num));
		}
	}

	// Token: 0x06004FC1 RID: 20417 RVA: 0x0030D0EC File Offset: 0x0030C0EC
	private void ᜁ(XmlReader A_0, XlsWorksheetBase A_1, string A_2, List<string> A_3, Dictionary<string, object> A_4)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			int num2 = 40;
			XlsShape xlsShape;
			MemoryStream memoryStream;
			string text;
			for (;;)
			{
				Rectangle rectangle;
				Rectangle rectangle2;
				Size size;
				Stream stream;
				switch (num2)
				{
				case 0:
					goto IL_020B;
				case 1:
					goto IL_0555;
				case 2:
					xlsShape = new XlsShape(A_1.AppImplementation, A_1.InnerShapes);
					A_1.InnerShapes.AddShape(xlsShape);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_05CC;
					default:
						if (false)
						{
						}
						num2 = 15;
						continue;
					}
					break;
				case 3:
					num2 = 34;
					continue;
				case 4:
					num2 = 10;
					continue;
				case 5:
					goto IL_020B;
				case 6:
					if (this.ᜑ)
					{
						num2 = 48;
						continue;
					}
					goto IL_020B;
				case 7:
					A_0.Read();
					num2 = 22;
					continue;
				case 8:
					goto IL_020B;
				case 9:
					if (xlsShape == null)
					{
						num2 = 28;
						continue;
					}
					goto IL_06EB;
				case 10:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 44;
						continue;
					}
					goto IL_071E;
				}
				case 11:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("♂⅄⹆㵈\u0a4a㹌", num)))
					{
						num2 = 39;
						continue;
					}
					goto IL_0168;
				case 12:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 7;
						continue;
					}
					num2 = 36;
					continue;
				case 13:
					goto IL_020B;
				case 14:
				{
					int num3;
					switch (num3)
					{
					case 0:
						rectangle = this.\u1718(A_0);
						num2 = 0;
						continue;
					case 1:
						rectangle2 = this.\u1718(A_0);
						num2 = 8;
						continue;
					case 2:
						size = this.\u1719(A_0);
						num2 = 46;
						continue;
					case 3:
						xlsShape = this.ᜀ(A_0, A_1, A_2, A_3, A_4);
						num2 = 5;
						continue;
					case 4:
						A_0.Skip();
						num2 = 35;
						continue;
					case 5:
						if (true)
						{
						}
						xlsShape = this.ᜀ(A_0, A_1, ref memoryStream);
						num2 = 6;
						continue;
					case 6:
						stream = this.\u171A(A_0);
						num2 = 9;
						continue;
					case 7:
						goto IL_071E;
					case 8:
						memoryStream = this.\u171A(A_0);
						xlsShape = this.ᜁ(memoryStream, A_1, A_2);
						num2 = 26;
						continue;
					default:
						num2 = 3;
						continue;
					}
					break;
				}
				case 15:
					goto IL_020B;
				case 16:
					goto IL_020B;
				case 17:
					goto IL_0168;
				case 18:
				{
					bool flag;
					this.ᜀ(xlsShape, rectangle, rectangle2, size, flag);
					num2 = 38;
					continue;
				}
				case 19:
				{
					string localName;
					int num3;
					if (spr\u22D2.ក.TryGetValue(localName, out num3))
					{
						num2 = 24;
						continue;
					}
					goto IL_071E;
				}
				case 20:
					goto IL_020B;
				case 21:
					goto IL_05EB;
				case 22:
					if (xlsShape != null)
					{
						num2 = 18;
						continue;
					}
					goto IL_0757;
				case 23:
					goto IL_020B;
				case 24:
					num2 = 14;
					continue;
				case 25:
				{
					if (A_3 == null)
					{
						num2 = 21;
						continue;
					}
					bool flag = A_0.LocalName == RecordTableEnumerator.b("ㅂ⁄⭆ᩈ≊㝌⩎ၐ㵒㙔㽖㙘⥚", num);
					text = null;
					num2 = 11;
					continue;
				}
				case 26:
					if (xlsShape == null)
					{
						num2 = 2;
						continue;
					}
					memoryStream = null;
					num2 = 49;
					continue;
				case 27:
					xlsShape = new XlsShape(A_1.AppImplementation, A_1.InnerShapes);
					A_1.InnerShapes.AddShape(xlsShape);
					num2 = 47;
					continue;
				case 28:
					xlsShape = new XlsShape(A_1.AppImplementation, A_1.InnerShapes);
					A_1.InnerShapes.AddShape(xlsShape);
					num2 = 29;
					continue;
				case 29:
					goto IL_06EB;
				case 30:
					if (xlsShape == null)
					{
						num2 = 27;
						continue;
					}
					memoryStream = null;
					num2 = 42;
					continue;
				case 31:
					goto IL_01EC;
				case 32:
					if (xlsShape.ᜪ == null)
					{
						num2 = 45;
						continue;
					}
					goto IL_01EC;
				case 33:
					spr\u22D2.ក = new Dictionary<string, int>(9)
					{
						{
							RecordTableEnumerator.b("╂㝄⡆⑈", num),
							0
						},
						{
							RecordTableEnumerator.b("㝂⩄", num),
							1
						},
						{
							RecordTableEnumerator.b("♂㵄㍆", num),
							2
						},
						{
							RecordTableEnumerator.b("㍂ⱄ⑆", num),
							3
						},
						{
							RecordTableEnumerator.b("⁂⥄⹆ⱈ╊㥌\u0b4eぐ❒㑔", num),
							4
						},
						{
							RecordTableEnumerator.b("あ㕄", num),
							5
						},
						{
							RecordTableEnumerator.b("⁂㵄⥆ᩈ㭊", num),
							6
						},
						{
							RecordTableEnumerator.b("⑂㝄㝆ᩈ㭊", num),
							7
						},
						{
							RecordTableEnumerator.b("⑂㝄♆㥈⍊\u244cⱎᝐ⅒㑔㩖㱘", num),
							8
						}
					};
					num2 = 1;
					continue;
				case 34:
					goto IL_071E;
				case 35:
					goto IL_020B;
				case 36:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 4;
						continue;
					}
					A_0.Skip();
					num2 = 13;
					continue;
				case 37:
					if (spr\u22D2.ក == null)
					{
						num2 = 33;
						continue;
					}
					goto IL_0555;
				case 38:
					goto IL_029F;
				case 39:
					text = A_0.Value;
					num2 = 17;
					continue;
				case 41:
					if (A_1 == null)
					{
						num2 = 43;
						continue;
					}
					goto IL_05CC;
				case 42:
					goto IL_020B;
				case 43:
					goto IL_0638;
				case 44:
					num2 = 37;
					continue;
				case 45:
					xlsShape.ᜪ = new List<Stream>();
					num2 = 31;
					continue;
				case 46:
					goto IL_020B;
				case 47:
					goto IL_020B;
				case 48:
					xlsShape.EnableAlternateContent = this.ᜑ;
					num2 = 23;
					continue;
				case 49:
					goto IL_020B;
				case 50:
					goto IL_010A;
				}
				if (A_0 == null)
				{
					num2 = 50;
					continue;
				}
				num2 = 41;
				continue;
				IL_0168:
				A_0.Read();
				rectangle = default(Rectangle);
				rectangle2 = default(Rectangle);
				xlsShape = null;
				memoryStream = null;
				size = new Size(-1, -1);
				num2 = 16;
				continue;
				IL_01EC:
				xlsShape.ᜪ.Add(stream);
				num2 = 20;
				continue;
				IL_020B:
				num2 = 12;
				continue;
				IL_0555:
				num2 = 19;
				continue;
				IL_05CC:
				num2 = 25;
				continue;
				IL_06EB:
				num2 = 32;
				continue;
				IL_071E:
				memoryStream = this.\u171A(A_0);
				xlsShape = this.ᜀ(memoryStream, A_1, A_2);
				num2 = 30;
			}
			IL_010A:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⁄♆ⵈ⹊㽌", num));
			IL_029F:
			goto IL_0757;
			IL_05EB:
			throw new ArgumentNullException(RecordTableEnumerator.b("⽂㙄㍆ᭈ⹊⅌⹎═㩒㩔㥖\u1058㽚⹜", num));
			IL_0638:
			throw new ArgumentNullException(RecordTableEnumerator.b("あⵄ≆ⱈ㽊", num));
			IL_0757:
			this.ᜀ(xlsShape, text);
			xlsShape.XmlDataStream = memoryStream;
			this.ᜑ = false;
			return;
		}
		}
	}

	// Token: 0x06004FC2 RID: 20418 RVA: 0x0030D86C File Offset: 0x0030C86C
	private XlsShape ᜀ(XmlReader A_0, XlsWorksheetBase A_1, ref MemoryStream A_2)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			XlsShape xlsShape;
			for (;;)
			{
				A_2 = this.\u171A(A_0);
				A_2.Position = 0L;
				A_0 = UtilityMethods.ᜀ(A_2);
				ExcelShapeType excelShapeType = ExcelShapeType.Unknown;
				xlsShape = null;
				int? num2 = null;
				int num3 = 25;
				for (;;)
				{
					ExcelShapeType excelShapeType2;
					switch (num3)
					{
					case 0:
						goto IL_0270;
					case 1:
						goto IL_0289;
					case 2:
						if (this.ᜑ)
						{
							num3 = 19;
							continue;
						}
						goto IL_03D8;
					case 3:
						if (A_0.LocalName == RecordTableEnumerator.b("╅ه㱉\u1c4b㱍", num))
						{
							num3 = 8;
							continue;
						}
						goto IL_03D8;
					case 4:
						num3 = 12;
						continue;
					case 5:
						xlsShape.ShapeId = num2.Value;
						num3 = 22;
						continue;
					case 6:
						num3 = 11;
						continue;
					case 7:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("㉅ぇࡉ⍋㙍", num)))
						{
							num3 = 4;
							continue;
						}
						goto IL_01BA;
					case 8:
						num3 = 21;
						continue;
					case 9:
						num3 = 7;
						continue;
					case 10:
						if (num2 != null)
						{
							goto IL_03C7;
						}
						goto IL_041C;
					case 11:
					{
						int num4;
						if (int.TryParse(A_0.Value, out num4))
						{
							num3 = 31;
							continue;
						}
						goto IL_03D8;
					}
					case 12:
						if (XmlConvert.ToBoolean(A_0.Value))
						{
							num3 = 24;
							continue;
						}
						goto IL_01BA;
					case 13:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num3 = 16;
							continue;
						}
						goto IL_03D8;
					case 14:
						goto IL_03D8;
					case 15:
						if (num2 != null)
						{
							num3 = 26;
							continue;
						}
						goto IL_0270;
					case 16:
						num3 = 17;
						continue;
					case 17:
						if (A_0.LocalName == RecordTableEnumerator.b("╅ه㱉Ὃ㹍O⁑", num))
						{
							num3 = 9;
							continue;
						}
						num3 = 2;
						continue;
					case 18:
						goto IL_01BA;
					case 19:
						num3 = 3;
						continue;
					case 20:
						if (excelShapeType2 == ExcelShapeType.TextBox)
						{
							num3 = 29;
							continue;
						}
						goto IL_041C;
					case 21:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("⽅ⱇ", num)))
						{
							num3 = 6;
							continue;
						}
						goto IL_03D8;
					case 22:
						goto IL_026B;
					case 23:
						if (A_0.NodeType != XmlNodeType.None)
						{
							A_0.Read();
							num3 = 13;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03C7;
						default:
							if (false)
							{
							}
							num3 = 28;
							continue;
						}
						break;
					case 24:
						excelShapeType = ExcelShapeType.TextBox;
						num3 = 18;
						continue;
					case 25:
						goto IL_03D8;
					case 26:
						xlsShape.ShapeId = num2.Value;
						num3 = 0;
						continue;
					case 27:
						if (excelShapeType2 != ExcelShapeType.Unknown)
						{
							num3 = 30;
							continue;
						}
						xlsShape = new XlsShape(A_1.AppImplementation, A_1.InnerShapes);
						num3 = 15;
						continue;
					case 28:
						goto IL_01BA;
					case 29:
					{
						ITextBoxShape textBoxShape = A_1.Shapes.AddTextBox();
						xlsShape = (XlsShape)textBoxShape;
						spr\u1F16.ᜁ(textBoxShape, A_0, this);
						num3 = 10;
						continue;
					}
					case 30:
						num3 = 20;
						continue;
					case 31:
					{
						int num4;
						num2 = new int?(num4);
						num3 = 14;
						continue;
					}
					}
					break;
					IL_01BA:
					A_2.Position = 0L;
					A_0 = UtilityMethods.ᜀ(A_2);
					excelShapeType2 = excelShapeType;
					num3 = 27;
					continue;
					IL_0270:
					A_1.InnerShapes.AddShape(xlsShape);
					num3 = 1;
					continue;
					IL_03C7:
					num3 = 5;
					continue;
					IL_03D8:
					num3 = 23;
				}
			}
			IL_026B:
			IL_0289:
			IL_041C:
			if (true)
			{
			}
			return xlsShape;
		}
		}
	}

	// Token: 0x06004FC3 RID: 20419 RVA: 0x0030DCA0 File Offset: 0x0030CCA0
	private XlsShape ᜁ(MemoryStream A_0, XlsWorksheetBase A_1, string A_2)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			for (;;)
			{
				XmlReader xmlReader;
				XlsChartShape xlsChartShape;
				switch (num2)
				{
				case 0:
					if (xmlReader.MoveToAttribute(RecordTableEnumerator.b("ⵂ⑄⩆ⱈ", num)))
					{
						num2 = 7;
						continue;
					}
					goto IL_010F;
				case 1:
					goto IL_010F;
				case 2:
					return xlsChartShape;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0205;
					default:
						goto IL_00C7;
					}
					break;
				case 4:
				{
					string text;
					xlsChartShape.Name = text;
					num2 = 8;
					continue;
				}
				case 6:
					num2 = 15;
					continue;
				case 7:
				{
					string text = xmlReader.Value;
					num2 = 16;
					continue;
				}
				case 8:
					goto IL_0205;
				case 9:
					if (xmlReader.LocalName == RecordTableEnumerator.b("⁂ⵄ♆㭈㽊", num))
					{
						num2 = 12;
						continue;
					}
					goto IL_0205;
				case 10:
				{
					string text2 = xmlReader.Value;
					num2 = 1;
					continue;
				}
				case 11:
				{
					string text;
					if (text != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_0205;
				}
				case 12:
				{
					xlsChartShape = (XlsChartShape)(A_1.Charts as XlsWorksheetChartsCollection).Add();
					XlsChart xlsChart = xlsChartShape.ChartObject;
					sprᡟ sprᡟ = A_1.DataHolder;
					sprវ sprវ = sprᡟ.ᜋ();
					RelationsCollection relationsCollection = sprᡟ.ᜈ();
					xlsChart.DataHolder = sprᡟ;
					this.ᜀ(xmlReader, xlsChart, relationsCollection, sprវ, A_2);
					xlsChart.DataHolder = null;
					num2 = 11;
					continue;
				}
				case 13:
					goto IL_0192;
				case 14:
					goto IL_00D2;
				case 15:
					if (xmlReader.NodeType == XmlNodeType.None)
					{
						num2 = 14;
						continue;
					}
					num2 = 18;
					continue;
				case 16:
					if (xmlReader.MoveToAttribute(RecordTableEnumerator.b("⩂⅄", num)))
					{
						num2 = 10;
						continue;
					}
					goto IL_010F;
				case 17:
					num2 = 0;
					continue;
				case 18:
					if (xmlReader.LocalName == RecordTableEnumerator.b("⁂\u0b44ㅆ᥈㥊", num))
					{
						num2 = 17;
						continue;
					}
					goto IL_010F;
				case 19:
				{
					string text2;
					xlsChartShape.ShapeId = int.Parse(text2);
					num2 = 2;
					continue;
				}
				case 20:
					if (xlsChartShape != null)
					{
						num2 = 19;
						continue;
					}
					return xlsChartShape;
				case 21:
				{
					if (A_1 == null)
					{
						num2 = 13;
						continue;
					}
					A_0.Position = 0L;
					xmlReader = UtilityMethods.ᜀ(A_0);
					xmlReader.Read();
					string text = null;
					string text2 = RecordTableEnumerator.b("獂", num);
					num2 = 22;
					continue;
				}
				case 22:
					goto IL_035B;
				case 23:
					goto IL_035B;
				case 24:
					if (xmlReader.LocalName != RecordTableEnumerator.b("⁂ⵄ♆㭈㽊", num))
					{
						num2 = 6;
						continue;
					}
					goto IL_00D2;
				}
				if (A_0 == null)
				{
					if (true)
					{
					}
					num2 = 3;
					continue;
				}
				num2 = 21;
				continue;
				IL_00D2:
				xlsChartShape = null;
				num2 = 9;
				continue;
				IL_010F:
				xmlReader.Read();
				num2 = 23;
				continue;
				IL_0205:
				num2 = 20;
				continue;
				IL_035B:
				num2 = 24;
			}
			IL_00C7:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("❂⑄㍆⡈", num));
			IL_0192:
			throw new ArgumentNullException(RecordTableEnumerator.b("あⵄ≆ⱈ㽊", num));
		}
		}
	}

	// Token: 0x06004FC4 RID: 20420 RVA: 0x0030E044 File Offset: 0x0030D044
	private XlsShape ᜀ(MemoryStream A_0, XlsWorksheetBase A_1, string A_2)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			int num2 = 33;
			for (;;)
			{
				XmlReader xmlReader;
				XlsShape xlsShape;
				XlsChartShape xlsChartShape;
				string text;
				bool flag;
				Stream stream;
				Stream stream2;
				Stream stream3;
				Stream stream4;
				switch (num2)
				{
				case 0:
					goto IL_0558;
				case 1:
					if (xmlReader.MoveToAttribute(RecordTableEnumerator.b("⑆ㅈ", num)))
					{
						num2 = 18;
						continue;
					}
					goto IL_039C;
				case 2:
					goto IL_032F;
				case 3:
					goto IL_032F;
				case 4:
					xlsShape.ᜩ = new List<Stream>();
					num2 = 62;
					continue;
				case 5:
					xlsChartShape.Name = text;
					num2 = 0;
					continue;
				case 6:
					if (xmlReader.MoveToAttribute(RecordTableEnumerator.b("㹆", num)))
					{
						num2 = 58;
						continue;
					}
					goto IL_032F;
				case 7:
					goto IL_016E;
				case 8:
					num2 = 10;
					continue;
				case 9:
					if (xmlReader.LocalName == RecordTableEnumerator.b("⑆\u0748㵊ᵌ㵎", num))
					{
						num2 = 17;
						continue;
					}
					goto IL_032F;
				case 10:
					if (spr\u22D2.ខ == null)
					{
						num2 = 19;
						continue;
					}
					goto IL_0476;
				case 11:
				{
					if (A_1 == null)
					{
						num2 = 53;
						continue;
					}
					A_0.Position = 0L;
					xmlReader = UtilityMethods.ᜀ(A_0);
					xmlReader.Read();
					text = null;
					string text2 = RecordTableEnumerator.b("睆", num);
					xlsChartShape = null;
					xlsShape = A_1.InnerShapes.AddShape(new XlsShape(A_1.AppImplementation, A_1.InnerShapes));
					flag = false;
					num2 = 57;
					continue;
				}
				case 12:
					goto IL_07FA;
				case 13:
					return xlsShape;
				case 14:
					if (xlsShape.ᜫ == null)
					{
						num2 = 42;
						continue;
					}
					goto IL_071A;
				case 15:
				{
					int num3;
					switch (num3)
					{
					case 0:
						stream = this.\u171A(xmlReader);
						num2 = 16;
						continue;
					case 1:
						stream2 = this.\u171A(xmlReader);
						num2 = 21;
						continue;
					case 2:
						num2 = 9;
						continue;
					case 3:
						stream3 = this.\u171A(xmlReader);
						num2 = 14;
						continue;
					case 4:
						stream4 = this.\u171A(xmlReader);
						num2 = 32;
						continue;
					case 5:
						num2 = 73;
						continue;
					case 6:
						xlsChartShape = new XlsChartShape(A_1.AppImplementation, xlsShape);
						num2 = 43;
						continue;
					case 7:
						num2 = 23;
						continue;
					default:
						num2 = 51;
						continue;
					}
					break;
				}
				case 16:
					if (((XlsWorksheet)A_1).\u173E == null)
					{
						num2 = 26;
						continue;
					}
					goto IL_0376;
				case 17:
					num2 = 48;
					continue;
				case 18:
					xlsChartShape.ExtentsX = XmlConvert.ToInt32(xmlReader.Value);
					num2 = 68;
					continue;
				case 19:
					spr\u22D2.ខ = new Dictionary<string, int>(8)
					{
						{
							RecordTableEnumerator.b("⥆㽈\u0c4a㽌㽎ɐ⍒Ք╖", num),
							0
						},
						{
							RecordTableEnumerator.b("⁆㭈㭊Ṍ㽎Ő⅒", num),
							1
						},
						{
							RecordTableEnumerator.b("⑆\u0748㵊ᵌ㵎", num),
							2
						},
						{
							RecordTableEnumerator.b("㝆⁈⡊", num),
							3
						},
						{
							RecordTableEnumerator.b("㑆㥈", num),
							4
						},
						{
							RecordTableEnumerator.b("⑆ⅈ⩊㽌㭎", num),
							5
						},
						{
							RecordTableEnumerator.b("⡆⽈ⵊ", num),
							6
						},
						{
							RecordTableEnumerator.b("≆ㅈ㽊", num),
							7
						}
					};
					num2 = 49;
					continue;
				case 20:
					xlsChartShape = new XlsChartShape(A_1.AppImplementation, xlsShape);
					num2 = 29;
					continue;
				case 21:
					if (((XlsWorksheet)A_1).\u173E == null)
					{
						num2 = 36;
						continue;
					}
					goto IL_0612;
				case 22:
				{
					string text2 = xmlReader.Value;
					num2 = 2;
					continue;
				}
				case 23:
					if (xlsChartShape == null)
					{
						num2 = 30;
						continue;
					}
					goto IL_05D7;
				case 24:
					if (text != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0558;
				case 25:
					goto IL_05D7;
				case 26:
					((XlsWorksheet)A_1).\u173E = new List<Stream>();
					num2 = 37;
					continue;
				case 27:
					num2 = 41;
					continue;
				case 28:
					goto IL_0A80;
				case 29:
					goto IL_0944;
				case 30:
					xlsChartShape = new XlsChartShape(A_1.AppImplementation, xlsShape);
					num2 = 25;
					continue;
				case 31:
				{
					string localName;
					if ((localName = xmlReader.LocalName) != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_032F;
				}
				case 32:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0A80;
					default:
						if (false)
						{
						}
						if (xlsShape.ᜩ == null)
						{
							num2 = 4;
							continue;
						}
						goto IL_06F8;
					}
					break;
				case 34:
					num2 = 64;
					continue;
				case 35:
					num2 = 55;
					continue;
				case 36:
					((XlsWorksheet)A_1).\u173E = new List<Stream>();
					num2 = 46;
					continue;
				case 37:
					goto IL_0376;
				case 38:
				{
					int num3;
					string localName;
					if (spr\u22D2.ខ.TryGetValue(localName, out num3))
					{
						num2 = 63;
						continue;
					}
					goto IL_032F;
				}
				case 39:
					goto IL_032F;
				case 40:
					xlsChartShape.ExtentsY = XmlConvert.ToInt32(xmlReader.Value);
					num2 = 3;
					continue;
				case 41:
					if (xmlReader.MoveToAttribute(RecordTableEnumerator.b("㽆", num)))
					{
						num2 = 67;
						continue;
					}
					goto IL_09D7;
				case 42:
					xlsShape.ᜫ = new List<Stream>();
					num2 = 66;
					continue;
				case 43:
					if (xmlReader.LocalName == RecordTableEnumerator.b("⡆⽈ⵊ", num))
					{
						num2 = 27;
						continue;
					}
					goto IL_032F;
				case 44:
					if (!flag)
					{
						num2 = 71;
						continue;
					}
					goto IL_07FA;
				case 45:
					goto IL_032F;
				case 46:
					goto IL_0612;
				case 47:
					if (xlsChartShape != null)
					{
						num2 = 60;
						continue;
					}
					goto IL_032F;
				case 48:
					if (xmlReader.MoveToAttribute(RecordTableEnumerator.b("⥆⡈♊⡌", num)))
					{
						num2 = 28;
						continue;
					}
					goto IL_032F;
				case 49:
					goto IL_0476;
				case 50:
					if (xmlReader.MoveToAttribute(RecordTableEnumerator.b("⑆え", num)))
					{
						num2 = 40;
						continue;
					}
					goto IL_032F;
				case 51:
					num2 = 75;
					continue;
				case 52:
					if (xmlReader.LocalName != RecordTableEnumerator.b("⁆㭈㭊Ṍ㽎", num))
					{
						num2 = 34;
						continue;
					}
					return xlsShape;
				case 53:
					goto IL_06F3;
				case 54:
					goto IL_032F;
				case 55:
					if (xlsChartShape == null)
					{
						num2 = 20;
						continue;
					}
					goto IL_0944;
				case 56:
					goto IL_032F;
				case 57:
					goto IL_03DC;
				case 58:
					xlsChartShape.OffsetY = XmlConvert.ToInt32(xmlReader.Value);
					num2 = 54;
					continue;
				case 59:
					goto IL_09D7;
				case 60:
				{
					string text2;
					xlsChartShape.ShapeId = int.Parse(text2);
					num2 = 45;
					continue;
				}
				case 61:
					goto IL_032F;
				case 62:
					goto IL_06F8;
				case 63:
					num2 = 15;
					continue;
				case 64:
					if (xmlReader.NodeType == XmlNodeType.None)
					{
						num2 = 13;
						continue;
					}
					num2 = 31;
					continue;
				case 65:
					if (xmlReader.MoveToAttribute(RecordTableEnumerator.b("⹆ⵈ", num)))
					{
						num2 = 22;
						continue;
					}
					goto IL_032F;
				case 66:
					goto IL_071A;
				case 67:
					xlsChartShape.OffsetX = XmlConvert.ToInt32(xmlReader.Value);
					num2 = 59;
					continue;
				case 68:
					goto IL_039C;
				case 69:
					goto IL_03DC;
				case 70:
					goto IL_032F;
				case 71:
					xmlReader.Read();
					num2 = 12;
					continue;
				case 72:
					if (xmlReader.LocalName == RecordTableEnumerator.b("≆ㅈ㽊", num))
					{
						num2 = 74;
						continue;
					}
					goto IL_032F;
				case 73:
					if (xmlReader.LocalName == RecordTableEnumerator.b("⑆ⅈ⩊㽌㭎", num))
					{
						num2 = 35;
						continue;
					}
					goto IL_0558;
				case 74:
					num2 = 1;
					continue;
				case 75:
					goto IL_032F;
				}
				if (A_0 == null)
				{
					num2 = 7;
					continue;
				}
				num2 = 11;
				continue;
				IL_032F:
				num2 = 44;
				continue;
				IL_0376:
				((XlsWorksheet)A_1).\u173E.Add(stream);
				flag = true;
				num2 = 39;
				continue;
				IL_039C:
				num2 = 50;
				continue;
				IL_03DC:
				if (true)
				{
				}
				num2 = 52;
				continue;
				IL_0476:
				num2 = 38;
				continue;
				IL_0558:
				num2 = 47;
				continue;
				IL_05D7:
				num2 = 72;
				continue;
				IL_0612:
				((XlsWorksheet)A_1).\u173E.Add(stream2);
				flag = true;
				num2 = 61;
				continue;
				IL_06F8:
				xlsShape.ᜩ.Add(stream4);
				flag = true;
				num2 = 56;
				continue;
				IL_071A:
				xlsShape.ᜫ.Add(stream3);
				flag = true;
				num2 = 70;
				continue;
				IL_07FA:
				flag = false;
				num2 = 69;
				continue;
				IL_0944:
				xlsShape.ChildShapes.Add(xlsChartShape);
				XlsChart xlsChart = xlsChartShape.ChartObject;
				sprᡟ sprᡟ = A_1.DataHolder;
				sprវ sprវ = sprᡟ.ᜋ();
				RelationsCollection relationsCollection = sprᡟ.ᜈ();
				xlsChart.DataHolder = sprᡟ;
				this.ᜀ(xmlReader, xlsChart, relationsCollection, sprវ, A_2);
				xlsChart.DataHolder = null;
				num2 = 24;
				continue;
				IL_09D7:
				num2 = 6;
				continue;
				IL_0A80:
				text = xmlReader.Value;
				num2 = 65;
			}
			IL_016E:
			throw new ArgumentNullException(RecordTableEnumerator.b("⍆⡈㽊ⱌ", num));
			IL_06F3:
			throw new ArgumentNullException(RecordTableEnumerator.b("㑆ⅈ⹊⡌㭎", num));
		}
		}
	}

	// Token: 0x06004FC5 RID: 20421 RVA: 0x0030EAF0 File Offset: 0x0030DAF0
	private MemoryStream \u171A(XmlReader A_0)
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
		MemoryStream memoryStream = new MemoryStream();
		XmlWriter xmlWriter = UtilityMethods.ᜀ(memoryStream, Encoding.UTF8);
		xmlWriter.WriteNode(A_0, false);
		xmlWriter.Flush();
		return memoryStream;
	}

	// Token: 0x06004FC6 RID: 20422 RVA: 0x0030EB4C File Offset: 0x0030DB4C
	private Size \u1719(XmlReader A_0)
	{
		int num = 2;
		int num2 = 5;
		int num3;
		int num4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("嬷䌹", num)))
				{
					num2 = 1;
					continue;
				}
				goto IL_0120;
			case 1:
				num3 = int.Parse(A_0.Value);
				num2 = 7;
				continue;
			case 2:
				num4 = int.Parse(A_0.Value);
				num2 = 4;
				continue;
			case 3:
				goto IL_0051;
			case 4:
				goto IL_0053;
			case 6:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("嬷䈹", num)))
				{
					num2 = 2;
					continue;
				}
				goto IL_0053;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0049;
				default:
					goto IL_00E0;
				}
				break;
			}
			goto IL_0039;
			IL_0049:
			num2 = 3;
			continue;
			IL_0039:
			if (A_0 == null)
			{
				goto IL_0049;
			}
			num4 = -1;
			num3 = -1;
			num2 = 6;
			continue;
			IL_0053:
			if (true)
			{
			}
			num2 = 0;
		}
		IL_0051:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
		IL_00E0:
		if (false)
		{
		}
		IL_0120:
		num4 = (int)Math.Round(spr\u17FF.ᜁ((double)num4, MeasureUnits.EMU));
		num3 = (int)Math.Round(spr\u17FF.ᜁ((double)num3, MeasureUnits.EMU));
		return new Size(num4, num3);
	}

	// Token: 0x06004FC7 RID: 20423 RVA: 0x0030ECA0 File Offset: 0x0030DCA0
	private void ᜀ(XlsShape A_0, string A_1)
	{
		int num = 19;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!(A_1 == RecordTableEnumerator.b("♈╊⡌\u0c4e㑐㽒㥔", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_00BA;
			case 2:
				goto IL_00B8;
			case 3:
				num2 = 12;
				continue;
			case 4:
				if (A_1 != null)
				{
					num2 = 10;
					continue;
				}
				goto IL_01A2;
			case 5:
				return;
			case 6:
				goto IL_0062;
			case 7:
				num2 = 6;
				continue;
			case 8:
				if (!(A_1 == RecordTableEnumerator.b("㵈㱊≌\u0c4e㑐㽒㥔", num)))
				{
					num2 = 11;
					continue;
				}
				goto IL_00CA;
			case 9:
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 4;
				continue;
			case 10:
				if (true)
				{
				}
				num2 = 8;
				continue;
			case 11:
				num2 = 0;
				continue;
			case 12:
				if (A_1 == RecordTableEnumerator.b("⡈⥊㹌⁎㵐♒⅔㉖", num))
				{
					goto IL_00D9;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0092;
				default:
					if (false)
					{
					}
					num2 = 7;
					continue;
				}
				break;
			}
			if (A_1 == null)
			{
				num2 = 5;
				continue;
			}
			IL_0092:
			num2 = 9;
		}
		return;
		IL_0062:
		goto IL_01A2;
		IL_00B8:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩈⍊ⱌ㽎㑐", num));
		IL_00BA:
		A_0.IsMoveWithCell = true;
		A_0.IsSizeWithCell = false;
		return;
		IL_00CA:
		A_0.IsMoveWithCell = true;
		A_0.IsSizeWithCell = true;
		return;
		IL_00D9:
		A_0.IsMoveWithCell = false;
		A_0.IsSizeWithCell = false;
		return;
		IL_01A2:
		throw new XmlException();
	}

	// Token: 0x06004FC8 RID: 20424 RVA: 0x0030EE54 File Offset: 0x0030DE54
	private void ᜀ(XlsShape A_0, Rectangle A_1, Rectangle A_2, Size A_3, bool A_4)
	{
		int num = 16;
		sprᮋ sprᮋ;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			IL_006A:
			IWorksheet worksheet = A_0.Worksheet as XlsWorksheet;
			A_1 = this.ᜀ(A_1, worksheet);
			A_2 = this.ᜀ(A_2, worksheet);
			sprᮋ = A_0.ClientAnchor;
			sprᮋ.ᜇ(A_1.Left);
			sprᮋ.ᜀ(A_1.Width);
			sprᮋ.ᜆ(A_1.Top);
			sprᮋ.ᜁ(A_1.Height);
			sprᮋ.ᜂ(A_2.Left);
			sprᮋ.ᜃ(A_2.Width);
			sprᮋ.ᜅ(A_2.Top);
			sprᮋ.ᜄ(A_2.Height);
			A_0.EvaluateTopLeftPosition();
			num2 = 3;
			break;
		}
		default:
			if (false)
			{
			}
			num2 = 1;
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0058;
			case 2:
				goto IL_011F;
			case 3:
				if (A_3.Width < 0)
				{
					num2 = 2;
					continue;
				}
				goto IL_0138;
			}
			if (A_0 != null)
			{
				goto IL_006A;
			}
			if (true)
			{
			}
			num2 = 0;
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕅⁇⭉㱋⭍", num));
		IL_011F:
		A_0.UpdateHeight();
		A_0.UpdateWidth();
		return;
		IL_0138:
		A_0.Width = A_3.Width;
		A_0.Height = A_3.Height;
		sprᮋ.ᜂ(true);
	}

	// Token: 0x06004FC9 RID: 20425 RVA: 0x0030EFC4 File Offset: 0x0030DFC4
	private Rectangle ᜀ(Rectangle A_0, IWorksheet A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 17;
			int num3;
			int num6;
			for (;;)
			{
				int num2;
				int num4;
				int num7;
				int num9;
				switch (num)
				{
				case 0:
					num2 = 0;
					goto IL_0152;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_025D;
					default:
						goto IL_0092;
					}
					break;
				case 2:
					if (num3 == 0)
					{
						num = 9;
						continue;
					}
					num = 6;
					continue;
				case 3:
					goto IL_01AD;
				case 4:
					goto IL_0211;
				case 5:
					goto IL_0211;
				case 6:
				{
					double num5;
					num4 = (int)Math.Round(num5 * 1024.0 / (double)num3);
					goto IL_0202;
				}
				case 7:
					if (num6 == 0)
					{
						num = 15;
						continue;
					}
					num = 14;
					continue;
				case 8:
				{
					if (num7 > A_1.Workbook.MaxRowCount)
					{
						num = 10;
						continue;
					}
					double num8 = (double)A_0.Height;
					num8 = spr\u17FF.ᜁ(num8, MeasureUnits.EMU);
					num6 = (A_1 as XlsWorksheet).GetRowHeightPixels(num7);
					num = 7;
					continue;
				}
				case 9:
					num = 12;
					continue;
				case 10:
					A_0.Y = A_1.Workbook.MaxRowCount - 1;
					num6 = 256;
					num = 4;
					continue;
				case 11:
					A_0.X = A_1.Workbook.MaxColumnCount - 1;
					num3 = 1024;
					num = 3;
					continue;
				case 12:
					num4 = 0;
					goto IL_0202;
				case 13:
					goto IL_020F;
				case 14:
				{
					double num8;
					num2 = (int)Math.Round(num8 * 256.0 / (double)num6);
					goto IL_0152;
				}
				case 15:
					num = 0;
					continue;
				case 16:
				{
					if (num9 > A_1.Workbook.MaxColumnCount)
					{
						num = 11;
						continue;
					}
					double num5 = (double)A_0.Width;
					num5 = spr\u17FF.ᜁ(num5, MeasureUnits.EMU);
					num3 = (A_1 as XlsWorksheet).GetColumnWidthPixels(num9);
					goto IL_025D;
				}
				}
				if (true)
				{
				}
				if (A_1 == null)
				{
					num = 1;
					continue;
				}
				num3 = 0;
				num6 = 0;
				num9 = A_0.Left + 1;
				num7 = A_0.Top + 1;
				num = 8;
				continue;
				IL_0152:
				num6 = num2;
				num = 5;
				continue;
				IL_0202:
				num3 = num4;
				num = 13;
				continue;
				IL_0211:
				num = 16;
				continue;
				IL_025D:
				num = 2;
			}
			IL_0092:
			if (false)
			{
			}
			return A_0;
			IL_01AD:
			IL_020F:
			A_0.Width = num3;
			A_0.Height = num6;
			return A_0;
		}
		}
	}

	// Token: 0x06004FCA RID: 20426 RVA: 0x0030F264 File Offset: 0x0030E264
	private Rectangle \u1718(XmlReader A_0)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 6;
			Rectangle rectangle;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_01D8;
				case 1:
					goto IL_01D8;
				case 2:
					goto IL_0202;
				case 3:
					goto IL_01D8;
				case 4:
					goto IL_01D8;
				case 5:
				{
					string localName = A_0.LocalName;
					string text = A_0.ReadElementContentAsString();
					num2 = 12;
					continue;
				}
				case 7:
					goto IL_01FD;
				case 8:
					spr\u22D2.គ = new Dictionary<string, int>(6)
					{
						{
							RecordTableEnumerator.b("堺刼匾", num),
							0
						},
						{
							RecordTableEnumerator.b("堺刼匾เ╂⍄", num),
							1
						},
						{
							RecordTableEnumerator.b("䤺刼䠾", num),
							2
						},
						{
							RecordTableEnumerator.b("䤺刼䠾เ╂⍄", num),
							3
						},
						{
							RecordTableEnumerator.b("䌺", num),
							4
						},
						{
							RecordTableEnumerator.b("䈺", num),
							5
						}
					};
					num2 = 2;
					continue;
				case 9:
					if (spr\u22D2.គ == null)
					{
						num2 = 8;
						continue;
					}
					goto IL_0202;
				case 10:
					num2 = 23;
					continue;
				case 11:
				{
					int num3;
					switch (num3)
					{
					case 0:
					{
						string text;
						rectangle.X = XmlConvert.ToInt32(text);
						num2 = 1;
						continue;
					}
					case 1:
					{
						string text;
						rectangle.Width = XmlConvert.ToInt32(text);
						num2 = 18;
						continue;
					}
					case 2:
					{
						if (true)
						{
						}
						string text;
						rectangle.Y = XmlConvert.ToInt32(text);
						num2 = 16;
						continue;
					}
					case 3:
					{
						string text;
						rectangle.Height = XmlConvert.ToInt32(text);
						num2 = 0;
						continue;
					}
					case 4:
					{
						string text;
						rectangle.X = (int)(XmlConvert.ToDouble(text) * 1000.0);
						num2 = 4;
						continue;
					}
					case 5:
					{
						string text;
						rectangle.Y = (int)(XmlConvert.ToDouble(text) * 1000.0);
						num2 = 22;
						continue;
					}
					default:
						num2 = 10;
						continue;
					}
					break;
				}
				case 12:
				{
					string localName;
					string text2;
					if ((text2 = localName) != null)
					{
						num2 = 21;
						continue;
					}
					goto IL_0113;
				}
				case 13:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 5;
						continue;
					}
					A_0.Skip();
					num2 = 15;
					continue;
				case 14:
				{
					int num3;
					string text2;
					if (!spr\u22D2.គ.TryGetValue(text2, out num3))
					{
						goto IL_0113;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num2 = 20;
						continue;
					}
					break;
				}
				case 15:
					goto IL_01D8;
				case 16:
					goto IL_01D8;
				case 17:
					goto IL_0098;
				case 18:
					goto IL_01D8;
				case 19:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 7;
						continue;
					}
					num2 = 13;
					continue;
				case 20:
					num2 = 11;
					continue;
				case 21:
					num2 = 9;
					continue;
				case 22:
					goto IL_01D8;
				case 23:
					goto IL_018A;
				}
				if (A_0 == null)
				{
					num2 = 17;
					continue;
				}
				rectangle = default(Rectangle);
				A_0.Read();
				num2 = 3;
				continue;
				IL_01D8:
				num2 = 19;
				continue;
				IL_0202:
				num2 = 14;
			}
			IL_0098:
			throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
			IL_0113:
			throw new XmlException(RecordTableEnumerator.b("渺匼娾㥀㍂⁄⑆㵈⹊⥌潎⥐㹒㥔睖ⵘ㩚㩜煞", num));
			IL_018A:
			goto IL_0113;
			IL_01FD:
			A_0.Read();
			return rectangle;
		}
		}
	}

	// Token: 0x06004FCB RID: 20427 RVA: 0x0030F624 File Offset: 0x0030E624
	private XlsShape ᜀ(XmlReader A_0, XlsWorksheetBase A_1, string A_2, List<string> A_3, Dictionary<string, object> A_4)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 20;
			XlsBitmapShape xlsBitmapShape;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_0400;
				case 1:
					num2 = 5;
					continue;
				case 2:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 6;
						continue;
					}
					num2 = 11;
					continue;
				case 3:
					num2 = 10;
					continue;
				case 4:
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					num2 = 7;
					continue;
				case 5:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("䔵䠷樹主", num)))
					{
						num2 = 3;
						continue;
					}
					this.ᜂ(A_0, xlsBitmapShape);
					num2 = 21;
					continue;
				}
				case 6:
					goto IL_024A;
				case 7:
					if (A_3 == null)
					{
						num2 = 18;
						continue;
					}
					num2 = 13;
					continue;
				case 8:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("堵丷樹唻崽ဿぁ", num)))
					{
						num2 = 14;
						continue;
					}
					RelationsCollection relationsCollection;
					sprវ sprវ;
					this.ᜁ(A_0, xlsBitmapShape, relationsCollection, A_2, sprវ, A_3, A_4);
					num2 = 9;
					continue;
				}
				case 9:
					goto IL_0209;
				case 10:
					goto IL_01F5;
				case 11:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 25;
						continue;
					}
					A_0.Skip();
					num2 = 26;
					continue;
				case 12:
					goto IL_0209;
				case 13:
				{
					if (A_0.LocalName != RecordTableEnumerator.b("䘵儷夹", num))
					{
						num2 = 17;
						continue;
					}
					xlsBitmapShape = new ExcelPicture((spr\u2158)A_1.AppImplementation, A_1.InnerShapes);
					sprᡟ sprᡟ = A_1.DataHolder;
					RelationsCollection relationsCollection = sprᡟ.ᜈ();
					sprវ sprវ = sprᡟ.ᜋ();
					num2 = 16;
					continue;
				}
				case 14:
					num2 = 24;
					continue;
				case 15:
					goto IL_0209;
				case 16:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("嬵夷夹主儽", num)))
					{
						num2 = 27;
						continue;
					}
					goto IL_035E;
				case 17:
					goto IL_01F0;
				case 18:
					goto IL_02A6;
				case 19:
					goto IL_0209;
				case 21:
					goto IL_0209;
				case 22:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 28;
						continue;
					}
					goto IL_01F5;
				}
				case 23:
					goto IL_00BE;
				case 24:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("吵吷匹䰻砽⤿⹁⡃", num)))
					{
						num2 = 1;
						continue;
					}
					RelationsCollection relationsCollection;
					sprវ sprវ;
					this.ᜁ(A_0, xlsBitmapShape, relationsCollection, A_2, sprវ, A_3, A_4);
					num2 = 12;
					continue;
				}
				case 25:
					num2 = 22;
					continue;
				case 26:
					goto IL_0209;
				case 27:
					xlsBitmapShape.Macro = A_0.Value;
					A_0.MoveToElement();
					num2 = 29;
					continue;
				case 28:
					num2 = 8;
					continue;
				case 29:
					goto IL_035E;
				}
				if (A_0 == null)
				{
					num2 = 23;
					continue;
				}
				num2 = 4;
				continue;
				IL_01F5:
				A_0.Skip();
				num2 = 19;
				continue;
				IL_0209:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0405;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				IL_035E:
				A_0.Read();
				num2 = 15;
			}
			IL_00BE:
			throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷嬹堻嬽㈿", num));
			IL_01F0:
			throw new XmlException(RecordTableEnumerator.b("挵嘷弹䐻丽┿⅁ぃ⍅ⱇ橉㑋⍍㱏牑⁓㝕㽗瑙", num));
			IL_024A:
			goto IL_0405;
			IL_02A6:
			throw new ArgumentNullException(RecordTableEnumerator.b("娵䬷丹渻嬽ⰿ⍁ぃ⽅❇⑉Ջ⩍⍏", num));
			IL_0400:
			throw new ArgumentNullException(RecordTableEnumerator.b("䔵倷弹夻䨽", num));
			IL_0405:
			A_0.Read();
			A_1.InnerShapes.ᜀ(xlsBitmapShape);
			return xlsBitmapShape;
		}
		}
	}

	// Token: 0x06004FCC RID: 20428 RVA: 0x0030FA4C File Offset: 0x0030EA4C
	private void ᜂ(XmlReader A_0, XlsShape A_1)
	{
		int num = 0;
		int num2 = 3;
		XlsBitmapShape xlsBitmapShape;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					num2 = 5;
					continue;
				}
				if (true)
				{
				}
				num2 = 7;
				continue;
			case 1:
				goto IL_0116;
			case 2:
				goto IL_004E;
			case 4:
				goto IL_009D;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_010B;
				default:
					goto IL_012E;
				}
				break;
			case 6:
				if (xlsBitmapShape != null)
				{
					goto IL_010B;
				}
				goto IL_0148;
			case 7:
				if (A_0.LocalName != RecordTableEnumerator.b("䔵䠷樹主", num))
				{
					num2 = 4;
					continue;
				}
				xlsBitmapShape = A_1 as XlsBitmapShape;
				num2 = 6;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 0;
			continue;
			IL_010B:
			num2 = 1;
		}
		IL_004E:
		throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷嬹堻嬽㈿", num));
		IL_009D:
		throw new XmlException(RecordTableEnumerator.b("挵嘷弹䐻丽┿⅁ぃ⍅ⱇ橉㑋⍍㱏牑⁓㝕㽗瑙", num));
		IL_0116:
		Stream stream = new MemoryStream();
		XmlWriter xmlWriter = UtilityMethods.ᜀ(stream, Encoding.UTF8);
		xmlWriter.WriteNode(A_0, false);
		xmlWriter.Flush();
		xlsBitmapShape.ShapePropertiesStream = stream;
		return;
		IL_012E:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䔵倷嬹䰻嬽", num));
		IL_0148:
		A_0.Skip();
	}

	// Token: 0x06004FCD RID: 20429 RVA: 0x0030FBA8 File Offset: 0x0030EBA8
	private void ᜁ(XmlReader A_0, XlsBitmapShape A_1, RelationsCollection A_2, string A_3, sprវ A_4, List<string> A_5, Dictionary<string, object> A_6)
	{
		int num = 8;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 13;
				continue;
			case 1:
				goto IL_01D0;
			case 2:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("䴽㈿⅁ᙃ⍅⭇㹉", num)))
				{
					num2 = 5;
					continue;
				}
				MemoryStream memoryStream = new MemoryStream();
				XmlWriter xmlWriter = UtilityMethods.ᜀ(memoryStream, Encoding.UTF8);
				xmlWriter.WriteNode(A_0, false);
				xmlWriter.Flush();
				A_1.SourceRectStream = memoryStream;
				num2 = 1;
				continue;
			}
			case 3:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("䴽㐿ぁ⅃㉅⭇≉", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_00F7;
			}
			case 4:
				goto IL_009A;
			case 5:
				num2 = 3;
				continue;
			case 7:
				if (true)
				{
				}
				goto IL_01D0;
			case 8:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 9;
					continue;
				}
				goto IL_01BC;
			}
			case 9:
				num2 = 12;
				continue;
			case 10:
				goto IL_01D0;
			case 11:
				num2 = 23;
				continue;
			case 12:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("尽ⰿ⭁㑃", num)))
				{
					num2 = 26;
					continue;
				}
				this.ᜀ(A_0, A_1, A_2, A_3, A_4, A_5, A_6);
				num2 = 10;
				continue;
			}
			case 13:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("䨽⤿⹁⅃", num)))
				{
					num2 = 11;
					continue;
				}
				goto IL_00F7;
			}
			case 14:
				goto IL_035A;
			case 15:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 18;
					continue;
				}
				A_0.Skip();
				num2 = 25;
				continue;
			case 16:
				if (A_5 == null)
				{
					num2 = 19;
					continue;
				}
				num2 = 21;
				continue;
			case 17:
				goto IL_01F3;
			case 18:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00AF;
				default:
					if (false)
					{
					}
					num2 = 8;
					continue;
				}
				break;
			case 19:
				goto IL_0248;
			case 20:
				goto IL_01B7;
			case 21:
				if (A_0.LocalName != RecordTableEnumerator.b("尽ⰿ⭁㑃Eⅇ♉⁋", num))
				{
					num2 = 20;
					continue;
				}
				A_0.Read();
				num2 = 7;
				continue;
			case 22:
				goto IL_01D0;
			case 23:
				goto IL_00AA;
			case 24:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 17;
					continue;
				}
				num2 = 15;
				continue;
			case 25:
				goto IL_01D0;
			case 26:
				goto IL_00AF;
			case 27:
				if (A_1 == null)
				{
					num2 = 14;
					continue;
				}
				num2 = 16;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 27;
			continue;
			IL_00AF:
			num2 = 2;
			continue;
			IL_00F7:
			A_0.Skip();
			num2 = 22;
			continue;
			IL_01D0:
			num2 = 24;
		}
		IL_009A:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
		IL_00AA:
		goto IL_01BC;
		IL_01B7:
		throw new XmlException(RecordTableEnumerator.b("欽⸿❁㱃㙅ⵇ⥉㡋⭍㑏牑ⱓ㭕㑗穙⡛㽝ݟ䱡", num));
		IL_01BC:
		throw new XmlException(RecordTableEnumerator.b("欽⸿❁㱃㙅ⵇ⥉㡋⭍㑏牑ⱓ㭕㑗穙⡛㽝ݟ䱡", num));
		IL_01F3:
		A_0.Read();
		return;
		IL_0248:
		throw new ArgumentNullException(RecordTableEnumerator.b("刽㌿㙁ᙃ⍅⑇⭉㡋❍㽏㱑ᵓ㉕⭗", num));
		IL_035A:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴽⠿⍁㑃⍅", num));
	}

	// Token: 0x06004FCE RID: 20430 RVA: 0x0030FF50 File Offset: 0x0030EF50
	private void ᜀ(XmlReader A_0, XlsBitmapShape A_1, RelationsCollection A_2, string A_3, sprវ A_4, List<string> A_5, Dictionary<string, object> A_6)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_026D:
				num2 = 22;
				break;
			default:
				if (false)
				{
				}
				num2 = 5;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					string value = A_0.Value;
					sprᦨ sprᦨ = A_2[value];
					A_5.Add(value);
					num2 = 21;
					continue;
				}
				case 1:
					if (!A_0.IsEmptyElement)
					{
						num2 = 14;
						continue;
					}
					goto IL_03C5;
				case 2:
					goto IL_020E;
				case 3:
					goto IL_00B4;
				case 4:
					goto IL_01CB;
				case 6:
					goto IL_0304;
				case 7:
				{
					XmlWriter xmlWriter;
					xmlWriter.WriteEndElement();
					xmlWriter.Flush();
					MemoryStream memoryStream;
					A_1.BlipSubNodesStream = memoryStream;
					num2 = 12;
					continue;
				}
				case 8:
					goto IL_01CB;
				case 9:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("嬽ⴿ⁁⅃≅", num), RecordTableEnumerator.b("嘽㐿㙁㑃籅杇敉㽋ⵍ㡏㝑㥓㝕⭗瑙㍛⹝՟ౡᱣ\u0b65ѧ౩\u036bᱭᵯ፱sյ噷ᕹ\u0e7b\u197d꽿\ued81\ue283\ue085\ue187\ue989\ue98b쪍ﾏ\uf191\ue193ﮕﶗ\uf499\ue89b놝銟銡钣邥螧\ud8a9즫슭톯욱\uddb3\ud9b5횷즹풻ힽ낿뇁", num)))
					{
						num2 = 0;
						continue;
					}
					goto IL_0304;
				case 10:
					if (A_3 == null)
					{
						num2 = 11;
						continue;
					}
					goto IL_026D;
				case 11:
					goto IL_02BE;
				case 12:
					goto IL_0268;
				case 13:
					if (A_1 == null)
					{
						num2 = 23;
						continue;
					}
					num2 = 20;
					continue;
				case 14:
				{
					MemoryStream memoryStream = new MemoryStream();
					XmlWriter xmlWriter = UtilityMethods.ᜀ(memoryStream, Encoding.UTF8);
					xmlWriter.WriteStartElement(RecordTableEnumerator.b("䰽⼿ⵁぃ", num));
					A_0.Read();
					num2 = 8;
					continue;
				}
				case 15:
					goto IL_028C;
				case 16:
					if (A_5 == null)
					{
						num2 = 2;
						continue;
					}
					num2 = 9;
					continue;
				case 17:
				{
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 7;
						continue;
					}
					XmlWriter xmlWriter;
					xmlWriter.WriteNode(A_0, false);
					num2 = 4;
					continue;
				}
				case 18:
					goto IL_015F;
				case 19:
					goto IL_0368;
				case 20:
					if (A_2 == null)
					{
						num2 = 18;
						continue;
					}
					num2 = 10;
					continue;
				case 21:
				{
					sprᦨ sprᦨ;
					if (sprᦨ == null)
					{
						num2 = 19;
						continue;
					}
					spr\u2570 spr_u = A_4.ᜀ(sprᦨ, A_3);
					Image image = A_4.ᜋ(spr_u.ᜇ());
					A_1.Picture = image;
					XlsWorkbook xlsWorkbook = (XlsWorkbook)A_1.Workbook;
					sprᜪ sprᜪ = xlsWorkbook.ShapesData.Pictures[(int)(A_1.BlipId - 1U)];
					sprᜪ.ᜀ(spr_u.ᜇ());
					A_6[spr_u.ᜇ()] = null;
					num2 = 6;
					continue;
				}
				case 22:
					if (A_4 == null)
					{
						num2 = 15;
						continue;
					}
					num2 = 16;
					continue;
				case 23:
					goto IL_02EB;
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 13;
				continue;
				IL_01CB:
				num2 = 17;
				continue;
				IL_0304:
				A_0.MoveToElement();
				num2 = 1;
			}
			IL_00B4:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
			IL_015F:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⹁╃㉅ⅇ╉≋㵍", num));
			IL_020E:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("刽㌿㙁ᙃ⍅⑇⭉㡋❍㽏㱑ᵓ㉕⭗", num));
			IL_0268:
			goto IL_03C5;
			IL_028C:
			throw new ArgumentNullException(RecordTableEnumerator.b("嘽⼿⹁⁃⍅㩇", num));
			IL_02BE:
			throw new ArgumentNullException(RecordTableEnumerator.b("䴽㐿ぁᑃ❅㩇⽉≋㩍O㍑⁓㹕", num));
			IL_02EB:
			throw new ArgumentNullException(RecordTableEnumerator.b("䴽⠿⍁㑃⍅", num));
			IL_0368:
			throw new XmlException(RecordTableEnumerator.b("紽ℿⱁ⩃⥅㱇橉⩋❍㹏㙑瑓\u2455㵗⭙⥛㝝\u125fݡc䙥\u1a67ཀྵk\u0f6dѯ\u1b71\u1b73ᡵ", num));
			IL_03C5:
			A_0.Skip();
			return;
		}
		}
	}

	// Token: 0x06004FCF RID: 20431 RVA: 0x00310328 File Offset: 0x0030F328
	private void ᜁ(XmlReader A_0, XlsShape A_1, RelationsCollection A_2, string A_3, sprវ A_4, List<string> A_5, Dictionary<string, object> A_6)
	{
		int num = 0;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_038B;
			case 1:
				if (A_2 == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 14;
				continue;
			case 2:
				goto IL_0312;
			case 3:
				num2 = 6;
				continue;
			case 5:
				if (A_4 == null)
				{
					num2 = 26;
					continue;
				}
				num2 = 23;
				continue;
			case 6:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("唵瘷䰹氻圽⌿ቁ㙃", num)))
				{
					num2 = 16;
					continue;
				}
				this.ᜁ(A_0, A_1);
				if (true)
				{
				}
				num2 = 24;
				continue;
			}
			case 7:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 20;
					continue;
				}
				goto IL_0390;
			}
			case 8:
				goto IL_02A1;
			case 9:
				goto IL_0258;
			case 10:
				if (A_0.LocalName != RecordTableEnumerator.b("堵丷樹唻崽ဿぁ", num))
				{
					num2 = 2;
					continue;
				}
				A_0.Read();
				num2 = 15;
				continue;
			case 11:
				num2 = 7;
				continue;
			case 12:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("帵吷匹刻唽\u033f⹁ⵃ╅⍇", num)))
				{
					num2 = 25;
					continue;
				}
				this.ᜀ(A_0, A_1, A_2, A_3, A_4, A_5, A_6);
				num2 = 28;
				continue;
			}
			case 13:
				goto IL_0213;
			case 14:
				if (A_3 == null)
				{
					num2 = 17;
					continue;
				}
				num2 = 5;
				continue;
			case 15:
				goto IL_0213;
			case 16:
				num2 = 12;
				continue;
			case 17:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_014A;
				}
				break;
			case 18:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 11;
					continue;
				}
				A_0.Skip();
				num2 = 19;
				continue;
			case 19:
				goto IL_0213;
			case 20:
				num2 = 21;
				continue;
			case 21:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("唵瘷䰹氻䰽", num)))
				{
					num2 = 3;
					continue;
				}
				spr\u2306.ᜀ(A_0, A_1);
				num2 = 13;
				continue;
			}
			case 22:
				goto IL_00B7;
			case 23:
				if (A_5 == null)
				{
					num2 = 9;
					continue;
				}
				num2 = 10;
				continue;
			case 24:
				goto IL_0213;
			case 25:
				num2 = 30;
				continue;
			case 26:
				goto IL_036A;
			case 27:
				if (A_1 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 1;
				continue;
			case 28:
				goto IL_0213;
			case 29:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 31;
					continue;
				}
				num2 = 18;
				continue;
			case 30:
				goto IL_02D9;
			case 31:
				goto IL_0236;
			}
			if (A_0 == null)
			{
				num2 = 22;
				continue;
			}
			num2 = 27;
			continue;
			IL_0213:
			num2 = 29;
		}
		IL_00B7:
		throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷嬹堻嬽㈿", num));
		IL_014A:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䔵䰷䠹氻弽㈿❁⩃㉅ᡇ⭉㡋♍", num));
		IL_0236:
		A_0.Read();
		return;
		IL_0258:
		throw new ArgumentNullException(RecordTableEnumerator.b("娵䬷丹渻嬽ⰿ⍁ぃ⽅❇⑉Ջ⩍⍏", num));
		IL_02A1:
		throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷嘹崻䨽⤿ⵁ⩃㕅", num));
		IL_02D9:
		goto IL_0390;
		IL_0312:
		throw new XmlException(RecordTableEnumerator.b("挵嘷弹䐻崽〿❁❃㉅ⵇ⹉汋㙍㵏㹑瑓≕㥗㵙", num));
		IL_036A:
		throw new ArgumentNullException(RecordTableEnumerator.b("帵圷嘹堻嬽㈿", num));
		IL_038B:
		throw new ArgumentNullException(RecordTableEnumerator.b("䔵倷嬹䰻嬽", num));
		IL_0390:
		throw new XmlException(RecordTableEnumerator.b("挵嘷弹䐻丽┿⅁ぃ⍅ⱇ橉㑋⍍㱏牑⁓㝕㽗瑙", num));
	}

	// Token: 0x06004FD0 RID: 20432 RVA: 0x00310728 File Offset: 0x0030F728
	private void ᜁ(XmlReader A_0, XlsShape A_1)
	{
		int num = 14;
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
					goto IL_00D0;
				default:
					if (false)
					{
					}
					if (A_0.LocalName != RecordTableEnumerator.b("❃ࡅ㹇ᩉ╋ⵍO⁑", num))
					{
						num2 = 4;
						continue;
					}
					goto IL_00F6;
				}
				break;
			case 2:
				goto IL_003F;
			case 3:
				goto IL_00F4;
			case 4:
				goto IL_0088;
			case 5:
				if (A_1 == null)
				{
					if (true)
					{
					}
					num2 = 3;
					continue;
				}
				num2 = 1;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			IL_00D0:
			num2 = 5;
		}
		IL_003F:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
		IL_0088:
		throw new XmlException(RecordTableEnumerator.b("ᅃ⡅ⵇ㉉㱋⭍㍏♑ㅓ㉕硗≙ㅛ㉝䁟ᙡգť䙧", num));
		IL_00F4:
		throw new ArgumentNullException(RecordTableEnumerator.b("㝃⹅⥇㩉⥋", num));
		IL_00F6:
		A_0.Skip();
	}

	// Token: 0x06004FD1 RID: 20433 RVA: 0x00310834 File Offset: 0x0030F834
	internal static void ᜀ(XmlReader A_0, XlsShape A_1)
	{
		int num = 1;
		int num2 = 13;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				A_1.AlternativeText = A_0.Value;
				num2 = 2;
				continue;
			case 1:
				goto IL_007C;
			case 2:
				goto IL_00DF;
			case 3:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("弶倸强夼娾⽀", num)))
				{
					num2 = 5;
					continue;
				}
				goto IL_027A;
			case 4:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("帶崸", num)))
				{
					num2 = 15;
					continue;
				}
				goto IL_021E;
			case 5:
				A_1.Visible = !XmlConvert.ToBoolean(A_0.Value);
				num2 = 14;
				continue;
			case 6:
				if (A_1 == null)
				{
					num2 = 7;
					continue;
				}
				num2 = 8;
				continue;
			case 7:
				goto IL_012C;
			case 8:
				if (!(A_0.LocalName != RecordTableEnumerator.b("吶眸䴺洼䴾", num)))
				{
					A_1.Visible = true;
					num2 = 4;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0110;
				default:
					if (false)
					{
					}
					num2 = 9;
					continue;
				}
				break;
			case 9:
				goto IL_01F6;
			case 10:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("夶堸嘺堼", num)))
				{
					num2 = 11;
					continue;
				}
				goto IL_007C;
			case 11:
				A_1.Name = A_0.Value;
				num2 = 1;
				continue;
			case 12:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("匶尸䠺帼䴾", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_00DF;
			case 14:
				goto IL_0169;
			case 15:
				A_1.ShapeId = XmlConvert.ToInt32(A_0.Value);
				num2 = 17;
				continue;
			case 16:
				goto IL_0077;
			case 17:
				goto IL_021E;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 16;
				continue;
			}
			goto IL_0110;
			IL_007C:
			num2 = 12;
			continue;
			IL_00DF:
			num2 = 3;
			continue;
			IL_0110:
			num2 = 6;
			continue;
			IL_021E:
			num2 = 10;
		}
		IL_0077:
		throw new ArgumentNullException(RecordTableEnumerator.b("䔶尸娺夼娾㍀", num));
		IL_012C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䐶儸娺䴼娾", num));
		IL_0169:
		goto IL_027A;
		IL_01F6:
		throw new XmlException(RecordTableEnumerator.b("戶圸帺䔼伾⑀⁂ㅄ≆ⵈ歊㕌≎㵐獒⅔㙖㹘畚", num));
		IL_027A:
		A_0.MoveToElement();
		A_0.Skip();
	}

	// Token: 0x06004FD2 RID: 20434 RVA: 0x00310AC8 File Offset: 0x0030FAC8
	private void ᜀ(XmlReader A_0, XlsShape A_1, RelationsCollection A_2, string A_3, sprវ A_4, List<string> A_5, Dictionary<string, object> A_6)
	{
		int num = 18;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				if (true)
				{
				}
				if (A_4 == null)
				{
					num2 = 11;
					continue;
				}
				num2 = 7;
				continue;
			case 2:
				goto IL_0179;
			case 3:
				if (A_2 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 9;
				continue;
			case 4:
				goto IL_006B;
			case 5:
				goto IL_0104;
			case 6:
				goto IL_00DC;
			case 7:
				if (A_5 == null)
				{
					num2 = 10;
					continue;
				}
				num2 = 12;
				continue;
			case 8:
			{
				string value = A_0.Value;
				sprᦨ sprᦨ = A_2[value];
				A_5.Add(value);
				num2 = 14;
				continue;
			}
			case 9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00EC;
				default:
					if (false)
					{
					}
					if (A_3 == null)
					{
						num2 = 16;
						continue;
					}
					num2 = 1;
					continue;
				}
				break;
			case 10:
				goto IL_0120;
			case 11:
				goto IL_0259;
			case 12:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("ⅇ⹉", num), RecordTableEnumerator.b("⁇㹉㡋㹍橏絑筓╕㭗㉙㥛㍝şᅡ䩣॥ᡧཀྵɫ᙭ᵯṱታ\u1975\u0a77\u1779ᵻ\u0a7d\uf37f겁\ueb83\uf485\uef87ꖉ\ue38b\ue88d\uf68fﮑ\uf793\uf395\udc97\uf599ﾛ\ueb9d춟잡쪣튥螧颩鲫麭蚯鶱욳펵풷\udbb9좻ힽ꾿곁럃껅ꇇ뫉뿋", num)))
				{
					num2 = 8;
					continue;
				}
				goto IL_025E;
			case 13:
				goto IL_00EC;
			case 14:
			{
				sprᦨ sprᦨ;
				if (sprᦨ == null)
				{
					num2 = 6;
					continue;
				}
				A_1.ImageRelation = sprᦨ;
				A_1.IsHyperlink = true;
				A_0.Skip();
				num2 = 15;
				continue;
			}
			case 15:
				goto IL_0144;
			case 16:
				goto IL_022F;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 13;
			continue;
			IL_00EC:
			if (A_1 == null)
			{
				num2 = 5;
			}
			else
			{
				num2 = 3;
			}
		}
		IL_006B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩇⽉ⵋ⩍㕏⁑", num));
		IL_00DC:
		throw new XmlException(RecordTableEnumerator.b("\u0b47⭉≋⁍㽏♑瑓さㅗ㑙㡛繝\u125fݡᕣ፥ŧᡩ५੭偯qᅳ\u1a75\u1977\u0e79ᕻᅽ\uee7f", num));
		IL_0104:
		throw new ArgumentNullException(RecordTableEnumerator.b("㭇≉ⵋ㹍㕏", num));
		IL_0120:
		throw new ArgumentNullException(RecordTableEnumerator.b("⑇㥉㡋ᱍ㕏㹑㕓≕ㅗ㕙㉛\u175dџᅡ", num));
		IL_0144:
		goto IL_025E;
		IL_0179:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩇⽉⁋⽍\u244f㭑㭓㡕⭗", num));
		IL_022F:
		throw new ArgumentNullException(RecordTableEnumerator.b("㭇㹉㹋ṍㅏ⁑ㅓ㡕ⱗਖ਼㵛⩝\u085f", num));
		IL_0259:
		throw new ArgumentNullException(RecordTableEnumerator.b("⁇╉⁋⩍㕏⁑", num));
		IL_025E:
		A_0.Skip();
	}

	// Token: 0x06004FD3 RID: 20435 RVA: 0x00310D3C File Offset: 0x0030FD3C
	private void ᜀ(XmlReader A_0, List<string> A_1, XlsWorksheet A_2)
	{
		int num = 19;
		int num2 = 13;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0128;
			case 1:
				goto IL_017E;
			case 2:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 3;
					continue;
				}
				num2 = 16;
				continue;
			case 3:
				return;
			case 4:
				goto IL_0075;
			case 5:
				this.ᜀ(A_0, A_1, A_2);
				num2 = 10;
				continue;
			case 6:
				num2 = 9;
				continue;
			case 7:
				goto IL_014E;
			case 8:
				if (A_1 == null)
				{
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				num2 = 15;
				continue;
			case 9:
				if (A_0.LocalName == RecordTableEnumerator.b("⩈⑊⁌≎㑐㵒⅔", num))
				{
					num2 = 5;
					continue;
				}
				goto IL_00F1;
			case 10:
				goto IL_014E;
			case 11:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_017E;
				default:
					goto IL_00C3;
				}
				break;
			case 12:
				goto IL_01C2;
			case 14:
				goto IL_014E;
			case 15:
				if (A_2 == null)
				{
					num2 = 12;
					continue;
				}
				num2 = 1;
				continue;
			case 16:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 6;
					continue;
				}
				goto IL_00F1;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 8;
			continue;
			IL_00F1:
			A_0.Skip();
			num2 = 7;
			continue;
			IL_014E:
			num2 = 2;
			continue;
			IL_017E:
			if (A_0.LocalName != RecordTableEnumerator.b("⩈⑊⁌≎㑐㵒⅔᭖じ⡚⥜", num))
			{
				num2 = 11;
			}
			else
			{
				A_0.Read();
				num2 = 14;
			}
		}
		IL_0075:
		throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊ⱌ⭎㑐⅒", num));
		IL_00C3:
		if (false)
		{
		}
		throw new XmlException(RecordTableEnumerator.b("᱈╊⡌㝎⅐㙒㙔⍖㱘㽚絜⭞`Ѣ", num));
		IL_0128:
		throw new ArgumentNullException(RecordTableEnumerator.b("⡈㥊㽌\u0e4e\u2450❒㵔㡖⭘⡚", num));
		IL_01C2:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩈⍊⡌⩎═", num));
	}

	// Token: 0x06004FD4 RID: 20436 RVA: 0x00310F68 File Offset: 0x0030FF68
	private void ᜀ(XmlReader A_0, IList<string> A_1, XlsWorksheet A_2)
	{
		int num = 16;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			}
			break;
		}
		int num2 = 11;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_028B;
			case 1:
				goto IL_0124;
			case 2:
				if (A_1 == null)
				{
					num2 = 16;
					continue;
				}
				num2 = 10;
				continue;
			case 3:
				num2 = 13;
				continue;
			case 4:
			{
				if (!A_0.MoveToAttribute(RecordTableEnumerator.b("㑅ⵇⱉ", num)))
				{
					num2 = 15;
					continue;
				}
				string value = A_0.Value;
				num2 = 8;
				continue;
			}
			case 5:
				if (A_0.LocalName != RecordTableEnumerator.b("╅❇❉⅋⭍㹏♑", num))
				{
					num2 = 0;
					continue;
				}
				num2 = 4;
				continue;
			case 6:
				goto IL_015C;
			case 7:
				if (!A_0.IsEmptyElement)
				{
					num2 = 14;
					continue;
				}
				return;
			case 8:
			{
				if (!A_0.MoveToAttribute(RecordTableEnumerator.b("❅㵇㹉\u244b⅍≏᭑こ", num)))
				{
					num2 = 17;
					continue;
				}
				int num3 = int.Parse(A_0.Value);
				string value;
				XlsComment xlsComment = A_2[value].AddComment() as XlsComment;
				xlsComment.Author = A_1[num3];
				num2 = 7;
				continue;
			}
			case 9:
				goto IL_01C5;
			case 10:
				if (A_2 == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 5;
				continue;
			case 12:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 3;
					continue;
				}
				goto IL_0228;
			case 13:
			{
				if (A_0.LocalName != RecordTableEnumerator.b("㉅ⵇ㉉㡋", num))
				{
					num2 = 6;
					continue;
				}
				A_0.Read();
				spr\u223A spr_u223A = this.ᜂ(A_0, RecordTableEnumerator.b("㉅ⵇ㉉㡋", num));
				A_0.Read();
				XlsComment xlsComment;
				xlsComment.ᜀ(spr_u223A);
				A_0.Read();
				num2 = 9;
				continue;
			}
			case 14:
				goto IL_0228;
			case 15:
				goto IL_01FB;
			case 16:
				goto IL_017C;
			case 17:
				goto IL_0301;
			case 18:
				goto IL_00A8;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 18;
				continue;
			}
			num2 = 2;
			continue;
			IL_0228:
			A_0.Read();
			num2 = 12;
		}
		IL_00A8:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⭉⡋⭍≏", num));
		IL_0124:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕅⁇⽉⥋㩍", num));
		IL_015C:
		throw new XmlException(RecordTableEnumerator.b("ፅ♇⽉㑋㹍㕏ㅑ⁓㍕㱗穙\u245b㍝\u0c5f䉡\u1063ݥཧ", num));
		IL_017C:
		throw new ArgumentNullException(RecordTableEnumerator.b("❅㵇㹉\u244b⅍≏⅑", num));
		IL_01C5:
		return;
		IL_01FB:
		throw new XmlException();
		IL_028B:
		throw new XmlException(RecordTableEnumerator.b("ፅ♇⽉㑋㹍㕏ㅑ⁓㍕㱗穙\u245b㍝\u0c5f䉡\u1063ݥཧ", num));
		IL_0301:
		throw new XmlException();
	}

	// Token: 0x06004FD5 RID: 20437 RVA: 0x00311288 File Offset: 0x00310288
	private List<string> \u1717(XmlReader A_0)
	{
		int num = 11;
		int num2 = 10;
		List<string> list;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 3;
					continue;
				}
				goto IL_0174;
			case 1:
				if (A_0.LocalName != RecordTableEnumerator.b("\u2040㙂ㅄ⽆♈㥊㹌", num))
				{
					num2 = 8;
					continue;
				}
				list = new List<string>();
				A_0.Read();
				num2 = 11;
				continue;
			case 2:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 12;
					continue;
				}
				goto IL_0088;
			case 3:
				num2 = 1;
				continue;
			case 4:
				list.Add(A_0.ReadElementContentAsString());
				num2 = 5;
				continue;
			case 5:
				goto IL_014F;
			case 6:
				goto IL_014F;
			case 7:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 14;
					continue;
				}
				goto IL_00CD;
			case 8:
				goto IL_01AB;
			case 9:
				if (A_0.LocalName == RecordTableEnumerator.b("\u2040㙂ㅄ⽆♈㥊", num))
				{
					num2 = 4;
					continue;
				}
				goto IL_00CD;
			case 11:
				goto IL_014F;
			case 12:
				goto IL_0172;
			case 13:
				goto IL_0060;
			case 14:
				num2 = 9;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 13;
				continue;
			}
			num2 = 0;
			continue;
			IL_0088:
			num2 = 7;
			continue;
			IL_00CD:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0088;
			default:
				if (false)
				{
				}
				A_0.Read();
				if (true)
				{
				}
				num2 = 6;
				continue;
			}
			IL_014F:
			num2 = 2;
		}
		IL_0060:
		throw new ArgumentNullException(RecordTableEnumerator.b("㍀♂⑄⍆ⱈ㥊", num));
		IL_0172:
		A_0.Read();
		return list;
		IL_0174:
		throw new XmlException();
		IL_01AB:
		goto IL_0174;
	}

	// Token: 0x06004FD6 RID: 20438 RVA: 0x00311464 File Offset: 0x00310464
	private void ᜀ(XmlReader A_0, Dictionary<string, XlsShape> A_1, RelationsCollection A_2, string A_3)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 11;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00F7;
				case 1:
					goto IL_02DE;
				case 2:
					if (A_3.Length == 0)
					{
						num2 = 17;
						continue;
					}
					goto IL_02B0;
				case 3:
					goto IL_01D6;
				case 4:
					goto IL_0089;
				case 5:
				{
					ShapeParser shapeParser;
					XlsShape xlsShape;
					if (!shapeParser.ParseShape(A_0, xlsShape, A_2, A_3))
					{
						num2 = 9;
						continue;
					}
					return;
				}
				case 6:
				{
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䐶䤸伺", num)))
					{
						num2 = 13;
						continue;
					}
					XlsShape xlsShape;
					int num3 = xlsShape.InnerSpRecord.\u1714();
					num2 = 3;
					continue;
				}
				case 7:
				{
					ShapeParser shapeParser;
					int num3;
					if (!this.ᜋ.TryGetValue(num3, out shapeParser))
					{
						num2 = 19;
						continue;
					}
					A_0.MoveToElement();
					MemoryStream memoryStream = new MemoryStream();
					XmlWriter xmlWriter = UtilityMethods.ᜀ(memoryStream, Encoding.UTF8);
					xmlWriter.WriteNode(A_0, false);
					xmlWriter.Flush();
					memoryStream.Position = 0L;
					A_0 = UtilityMethods.ᜀ(memoryStream);
					num2 = 5;
					continue;
				}
				case 8:
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					num2 = 14;
					continue;
				case 9:
				{
					ShapeParser shapeParser = new spr\u181F();
					MemoryStream memoryStream;
					memoryStream.Position = 0L;
					A_0 = UtilityMethods.ᜀ(memoryStream);
					XlsShape xlsShape;
					int instance = xlsShape.Instance;
					Stream xmlTypeStream = xlsShape.XmlTypeStream;
					xlsShape = new XlsShape(xlsShape.AppImplementation, xlsShape.Parent);
					xlsShape.VmlShape = true;
					xlsShape.XmlTypeStream = xmlTypeStream;
					xlsShape.ᜄ(instance);
					shapeParser.ParseShape(A_0, xlsShape, A_2, A_3);
					num2 = 18;
					continue;
				}
				case 10:
					goto IL_031A;
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02B0;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 13:
				{
					int num3 = int.Parse(A_0.Value);
					num2 = 20;
					continue;
				}
				case 14:
					if (A_3 != null)
					{
						num2 = 12;
						continue;
					}
					goto IL_0274;
				case 15:
				{
					XlsShape xlsShape;
					string text;
					if (!A_1.TryGetValue(text, out xlsShape))
					{
						num2 = 10;
						continue;
					}
					int num3 = -1;
					num2 = 6;
					continue;
				}
				case 16:
				{
					if (!A_0.MoveToAttribute(RecordTableEnumerator.b("䌶䀸䬺堼", num)))
					{
						num2 = 1;
						continue;
					}
					string text = UtilityMethods.ᜀ(A_0.Value);
					if (true)
					{
					}
					num2 = 15;
					continue;
				}
				case 17:
					goto IL_01D1;
				case 18:
					goto IL_026F;
				case 19:
					goto IL_0201;
				case 20:
					goto IL_01D6;
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 8;
				continue;
				IL_01D6:
				num2 = 7;
				continue;
				IL_02B0:
				num2 = 16;
			}
			IL_0089:
			throw new ArgumentNullException(RecordTableEnumerator.b("䔶尸娺夼娾㍀", num));
			IL_00F7:
			throw new ArgumentNullException(RecordTableEnumerator.b("匶倸堺䤼氾⥀≂㕄≆H⽊᥌⁎ɐ㭒㑔❖㱘", num));
			IL_01D1:
			goto IL_0274;
			IL_0201:
			throw new XmlException();
			IL_026F:
			return;
			IL_0274:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䜶堸䤺堼儾㕀\u0a42ㅄ≆⑈ᭊⱌ㭎㥐", num));
			IL_02DE:
			throw new XmlException();
			IL_031A:
			A_0.Skip();
			return;
		}
		}
	}

	// Token: 0x06004FD7 RID: 20439 RVA: 0x003117C8 File Offset: 0x003107C8
	private void ᜀ(XmlReader A_0, ShapeCollectionBase A_1, Dictionary<string, XlsShape> A_2, Stream A_3)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				int num3;
				ShapeParser shapeParser;
				XlsShape xlsShape;
				switch (num2)
				{
				case 0:
					goto IL_00DF;
				case 1:
					goto IL_02A7;
				case 3:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㌿㉁ぃ", num), RecordTableEnumerator.b("㔿ぁ⩃籅㭇⥉\u244b⭍㵏㍑❓筕㕗㍙㽛ⱝཟᅡ\u0b63eᱧ䝩ཫŭᵯ䡱\u1b73ၵṷ፹ύ᭽멿\ued81\ue283\ue085\ue187\ue989\ue98b", num)))
					{
						num2 = 10;
						continue;
					}
					goto IL_00DF;
				case 4:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⤿♁", num)))
					{
						num2 = 5;
						continue;
					}
					goto IL_02A7;
				case 5:
				{
					string text = A_0.Value;
					num2 = 1;
					continue;
				}
				case 6:
				{
					string text2;
					if (text2 == null)
					{
						num2 = 7;
						continue;
					}
					num3 = int.Parse(text2);
					A_0.MoveToElement();
					num2 = 19;
					continue;
				}
				case 7:
					goto IL_032D;
				case 8:
					goto IL_0139;
				case 9:
					goto IL_0227;
				case 10:
				{
					string text2 = A_0.Value;
					num2 = 0;
					continue;
				}
				case 11:
				{
					string text;
					if (!A_2.ContainsKey(text))
					{
						num2 = 13;
						continue;
					}
					return;
				}
				case 12:
					shapeParser = new spr\u181F();
					this.ᜋ[num3] = shapeParser;
					num2 = 21;
					continue;
				case 13:
				{
					string text;
					A_2.Add(text, xlsShape);
					num2 = 9;
					continue;
				}
				case 14:
					if (A_3 != null)
					{
						num2 = 23;
						continue;
					}
					goto IL_017A;
				case 15:
				{
					if (A_2 == null)
					{
						num2 = 8;
						continue;
					}
					string text = null;
					string text2 = null;
					num2 = 4;
					continue;
				}
				case 16:
					goto IL_009C;
				case 17:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0093;
					default:
					{
						if (false)
						{
						}
						string text;
						if (text != null)
						{
							num2 = 20;
							continue;
						}
						goto IL_0174;
					}
					}
					break;
				case 18:
					goto IL_016F;
				case 19:
					if (!this.ᜋ.TryGetValue(num3, out shapeParser))
					{
						num2 = 12;
						continue;
					}
					goto IL_01E6;
				case 20:
					num2 = 6;
					continue;
				case 21:
					goto IL_01E6;
				case 22:
					if (A_1 == null)
					{
						num2 = 18;
						continue;
					}
					num2 = 15;
					continue;
				case 23:
					A_1.ShapeLayoutStream = A_3;
					num2 = 24;
					continue;
				case 24:
					goto IL_017A;
				}
				goto IL_008D;
				IL_0093:
				num2 = 16;
				continue;
				IL_008D:
				if (A_0 == null)
				{
					goto IL_0093;
				}
				num2 = 22;
				continue;
				IL_00DF:
				num2 = 17;
				continue;
				IL_017A:
				xlsShape = shapeParser.ParseShapeType(A_0, A_1);
				xlsShape.ᜄ(num3);
				xlsShape.VmlShape = true;
				num2 = 11;
				continue;
				IL_01E6:
				if (true)
				{
				}
				num2 = 14;
				continue;
				IL_02A7:
				num2 = 3;
			}
			IL_009C:
			throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
			IL_0139:
			throw new ArgumentNullException(RecordTableEnumerator.b("\u243f⭁❃㉅ᭇ≉ⵋ㹍㕏᭑こɕ㝗ख़㑛㽝\u105fݡ", num));
			IL_016F:
			throw new ArgumentNullException(RecordTableEnumerator.b("㌿⩁⅃⍅㱇", num));
			IL_0174:
			throw new XmlException();
			IL_0227:
			return;
			IL_032D:
			goto IL_0174;
		}
		}
	}

	// Token: 0x06004FD8 RID: 20440 RVA: 0x00311B08 File Offset: 0x00310B08
	internal int ᜬ(XmlReader A_0)
	{
		int num = 5;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_0034;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BC;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					if (A_0.LocalName != RecordTableEnumerator.b("䤺", num))
					{
						num2 = 3;
						continue;
					}
					goto IL_00BC;
				}
				break;
			case 3:
				goto IL_00A6;
			}
			if (A_0 == null)
			{
				num2 = 1;
			}
			else
			{
				num2 = 2;
			}
		}
		IL_0034:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
		IL_00A6:
		throw new XmlException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
		IL_00BC:
		SSTDictionary sstdictionary = this.ᜉ.InnerSST;
		spr\u223A spr_u223A = this.ᜂ(A_0, RecordTableEnumerator.b("䠺吼", num));
		return sstdictionary.AddIncrease(spr_u223A, false);
	}

	// Token: 0x06004FD9 RID: 20441 RVA: 0x00311BFC File Offset: 0x00310BFC
	private spr\u223A ᜂ(XmlReader A_0, string A_1)
	{
		int num = 0;
		int num2 = 16;
		spr\u223A spr_u223A;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				this.ᜀ(A_0, spr_u223A);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0146;
				default:
					if (false)
					{
					}
					num2 = 15;
					continue;
				}
				break;
			case 1:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 14;
					continue;
				}
				goto IL_0135;
			case 2:
				if (A_1.Length == 0)
				{
					num2 = 9;
					continue;
				}
				spr_u223A = new spr\u223A();
				num2 = 11;
				continue;
			case 3:
				num2 = 2;
				continue;
			case 4:
				if (true)
				{
				}
				if (A_0.LocalName != A_1)
				{
					num2 = 12;
					continue;
				}
				return spr_u223A;
			case 5:
				goto IL_0146;
			case 6:
				if (A_0.LocalName == RecordTableEnumerator.b("䐵", num))
				{
					num2 = 0;
					continue;
				}
				goto IL_0135;
			case 7:
				if (A_1 != null)
				{
					num2 = 3;
					continue;
				}
				goto IL_01DF;
			case 8:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 10;
					continue;
				}
				num2 = 1;
				continue;
			case 9:
				goto IL_01A4;
			case 10:
				goto IL_016B;
			case 11:
				goto IL_00F0;
			case 12:
				num2 = 8;
				continue;
			case 13:
				goto IL_0068;
			case 14:
				num2 = 6;
				continue;
			case 15:
				goto IL_00F0;
			}
			if (A_0 == null)
			{
				num2 = 13;
				continue;
			}
			num2 = 7;
			continue;
			IL_00F0:
			num2 = 4;
			continue;
			IL_0146:
			goto IL_00F0;
			IL_0135:
			A_0.Skip();
			num2 = 5;
		}
		IL_0068:
		throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷嬹堻嬽㈿", num));
		IL_016B:
		return spr_u223A;
		IL_01A4:
		IL_01DF:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("唵吷唹伻圽⸿╁၃❅⽇щⵋ⍍㕏", num));
	}

	// Token: 0x06004FDA RID: 20442 RVA: 0x00311E00 File Offset: 0x00310E00
	private void ᜀ(XmlReader A_0, spr\u223A A_1)
	{
		int num = 6;
		int num2 = 8;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 9;
					continue;
				}
				goto IL_0202;
			case 1:
				A_0.Skip();
				num2 = 22;
				continue;
			case 2:
				goto IL_035D;
			case 3:
			{
				int num3 = this.ᜀ(A_0, null);
				A_0.Skip();
				num2 = 17;
				continue;
			}
			case 4:
			{
				int num3;
				int num4;
				A_1.ᜀ(num4, A_1.ᜏ().Length - 1, num3);
				num2 = 6;
				continue;
			}
			case 5:
				goto IL_0167;
			case 6:
				return;
			case 7:
				goto IL_035D;
			case 9:
				num2 = 11;
				continue;
			case 10:
			{
				int num4;
				if (num4 >= 0)
				{
					num2 = 4;
					continue;
				}
				return;
			}
			case 11:
				if (!(A_0.LocalName != RecordTableEnumerator.b("主", num)))
				{
					num2 = 1;
					continue;
				}
				goto IL_0202;
			case 12:
			{
				int num4 = A_1.ᜏ().Length;
				A_0.Read();
				string text = A_0.Value;
				text = text.Replace(RecordTableEnumerator.b("ㄻ", num), string.Empty);
				A_1.ᜁ(A_1.ᜏ() + text);
				A_0.Skip();
				num2 = 27;
				continue;
			}
			case 13:
				num2 = 18;
				continue;
			case 14:
				goto IL_0147;
			case 15:
				if (A_0.LocalName == RecordTableEnumerator.b("主渽㈿", num))
				{
					num2 = 3;
					continue;
				}
				num2 = 25;
				continue;
			case 16:
			{
				if (A_1 == null)
				{
					num2 = 14;
					continue;
				}
				int num3 = -1;
				int num4 = -1;
				A_0.Read();
				num2 = 21;
				continue;
			}
			case 17:
				goto IL_035D;
			case 18:
				if (A_0.LocalName == RecordTableEnumerator.b("䠻", num))
				{
					num2 = 20;
					continue;
				}
				goto IL_035D;
			case 19:
				if (!A_0.IsEmptyElement)
				{
					num2 = 12;
					continue;
				}
				A_0.Skip();
				num2 = 5;
				continue;
			case 20:
				A_0.Skip();
				num2 = 2;
				continue;
			case 21:
				goto IL_035D;
			case 22:
			{
				int num3;
				if (num3 >= 0)
				{
					num2 = 26;
					continue;
				}
				return;
			}
			case 23:
				if (true)
				{
				}
				num2 = 19;
				continue;
			case 24:
				goto IL_009A;
			case 25:
				if (!(A_0.LocalName == RecordTableEnumerator.b("䠻", num)))
				{
					A_0.Skip();
					num2 = 7;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0167;
				default:
					if (false)
					{
					}
					num2 = 23;
					continue;
				}
				break;
			case 26:
				num2 = 10;
				continue;
			case 27:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 13;
					continue;
				}
				goto IL_035D;
			}
			if (A_0 == null)
			{
				num2 = 24;
				continue;
			}
			num2 = 16;
			continue;
			IL_0202:
			num2 = 15;
			continue;
			IL_035D:
			num2 = 0;
			continue;
			IL_0167:
			goto IL_035D;
		}
		IL_009A:
		throw new ArgumentNullException(RecordTableEnumerator.b("主嬽ℿ♁⅃㑅", num));
		IL_0147:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠻嬽㠿㙁ፃ⽅㱇≉\u0a4b⅍≏㽑㕓≕", num));
	}

	// Token: 0x06004FDB RID: 20443 RVA: 0x003121A8 File Offset: 0x003111A8
	private int ᜂ(XmlReader A_0, bool A_1)
	{
		int num = 8;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0109;
				default:
					goto IL_00D1;
				}
				break;
			case 1:
			{
				int num3;
				return num3;
			}
			case 2:
			{
				string text;
				if (!string.IsNullOrEmpty(text))
				{
					num2 = 5;
					continue;
				}
				int num3;
				return num3;
			}
			case 3:
				if (true)
				{
				}
				break;
			case 4:
				goto IL_004B;
			case 5:
				goto IL_0109;
			case 6:
			{
				if (A_0.LocalName != RecordTableEnumerator.b("䨽", num))
				{
					num2 = 0;
					continue;
				}
				SSTDictionary sstdictionary = this.ᜉ.InnerSST;
				A_0.Read();
				string text = XmlConvert.DecodeName(A_0.Value);
				text = text.Replace(RecordTableEnumerator.b("㌽", num), string.Empty);
				int num3 = sstdictionary.AddIncrease(text, A_1);
				A_0.Skip();
				num2 = 2;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 6;
			continue;
			IL_0109:
			A_0.Skip();
			num2 = 1;
		}
		IL_004B:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
		IL_00D1:
		if (false)
		{
		}
		throw new XmlException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
	}

	// Token: 0x06004FDC RID: 20444 RVA: 0x0031230C File Offset: 0x0031130C
	private int ᜀ(XmlReader A_0, bool A_1, out string A_2)
	{
		int num = 7;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_005D:
			if (A_0 == null)
			{
				num2 = 1;
			}
			else
			{
				num2 = 0;
			}
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				num2 = 2;
				break;
			}
			break;
		}
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				if (A_0.LocalName != RecordTableEnumerator.b("䤼", num))
				{
					num2 = 3;
					continue;
				}
				goto IL_00C2;
			case 1:
				goto IL_0069;
			case 3:
				goto IL_00AC;
			}
			break;
		}
		goto IL_005D;
		IL_0069:
		throw new ArgumentNullException(RecordTableEnumerator.b("似娾\u2040❂⁄㕆", num));
		IL_00AC:
		throw new XmlException(RecordTableEnumerator.b("似娾\u2040❂⁄㕆", num));
		IL_00C2:
		SSTDictionary sstdictionary = this.ᜉ.InnerSST;
		A_0.Read();
		string text;
		A_2 = (text = XmlConvert.DecodeName(A_0.Value));
		string text2 = text;
		text2 = text2.Replace(RecordTableEnumerator.b("〼", num), string.Empty);
		int num3 = sstdictionary.AddIncrease(text2, A_1);
		A_0.Skip();
		A_0.Skip();
		return num3;
	}

	// Token: 0x06004FDD RID: 20445 RVA: 0x0031243C File Offset: 0x0031143C
	private List<int> ᜀ(XmlReader A_0, List<int> A_1, List<XlsFill> A_2, List<XlsBordersCollection> A_3)
	{
		int num = 18;
		int num2 = 12;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.LocalName != RecordTableEnumerator.b("⭇⽉⁋≍\u034f♑ⵓ㩕㵗ə㩛ⵝ", num))
				{
					num2 = 11;
					continue;
				}
				num2 = 8;
				continue;
			case 1:
				num2 = 0;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00F6;
				default:
					goto IL_0218;
				}
				break;
			case 3:
				if (A_1 == null)
				{
					num2 = 16;
					continue;
				}
				num2 = 10;
				continue;
			case 4:
				if (A_3 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 13;
				continue;
			case 5:
				goto IL_01B8;
			case 6:
				goto IL_007B;
			case 7:
			{
				spr\u192F spr_u192F = this.ᜀ(A_0, A_1, A_2, A_3, null, null);
				spr_u192F = this.ᜉ.InnerExtFormats.ᜀ(spr_u192F);
				List<int> list;
				list.Add(spr_u192F.ᜠ());
				goto IL_00F6;
			}
			case 8:
			{
				if (A_0.IsEmptyElement)
				{
					num2 = 19;
					continue;
				}
				A_0.Read();
				List<int> list = new List<int>();
				num2 = 14;
				continue;
			}
			case 9:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 7;
					continue;
				}
				goto IL_0145;
			case 10:
				if (A_2 == null)
				{
					num2 = 18;
					continue;
				}
				num2 = 4;
				continue;
			case 11:
				goto IL_028D;
			case 13:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 1;
					continue;
				}
				goto IL_0082;
			case 14:
				goto IL_01B8;
			case 15:
			{
				List<int> list;
				return list;
			}
			case 16:
				goto IL_0126;
			case 17:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 15;
					continue;
				}
				num2 = 9;
				continue;
			case 18:
				goto IL_00BD;
			case 19:
				goto IL_02B3;
			case 20:
				goto IL_0145;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 3;
			continue;
			IL_00F6:
			num2 = 20;
			continue;
			IL_0145:
			A_0.Read();
			num2 = 5;
			continue;
			IL_01B8:
			if (true)
			{
			}
			num2 = 17;
		}
		IL_007B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩇⽉ⵋ⩍㕏⁑", num));
		IL_0082:
		throw new XmlException(RecordTableEnumerator.b("ᵇ⑉⥋㙍⁏㝑㝓≕㵗㹙籛♝ൟ\u0e61䑣ብ१൩䱫", num) + A_0.LocalName);
		IL_00BD:
		throw new ArgumentNullException(RecordTableEnumerator.b("⥇㡉㹋ࡍ㥏㹑㡓╕", num));
		IL_0126:
		throw new ArgumentNullException(RecordTableEnumerator.b("⥇㡉㹋ࡍ㽏㱑⁓ὕ㙗㹙㥛♝՟ᅡ", num));
		IL_0218:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("⥇㡉㹋\u0c4d㽏⁑こ㍕⩗⥙", num));
		IL_028D:
		goto IL_0082;
		IL_02B3:
		return null;
	}

	// Token: 0x06004FDE RID: 20446 RVA: 0x00312704 File Offset: 0x00311704
	private List<int> ᜀ(XmlReader A_0, List<int> A_1, List<XlsFill> A_2, List<XlsBordersCollection> A_3, List<int> A_4)
	{
		int num = 10;
		int num2 = 10;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 3;
					continue;
				}
				goto IL_02C7;
			case 1:
			{
				if (A_0.IsEmptyElement)
				{
					num2 = 17;
					continue;
				}
				A_0.Read();
				List<int> list = new List<int>();
				num2 = 12;
				continue;
			}
			case 2:
			{
				List<int> list;
				return list;
			}
			case 3:
				num2 = 6;
				continue;
			case 4:
				goto IL_02A8;
			case 5:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 22;
					continue;
				}
				goto IL_0146;
			case 6:
				if (A_0.LocalName != RecordTableEnumerator.b("⌿❁⡃⩅၇ⱉ㽋", num))
				{
					num2 = 18;
					continue;
				}
				num2 = 1;
				continue;
			case 7:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 2;
					continue;
				}
				num2 = 5;
				continue;
			case 8:
				goto IL_0286;
			case 9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_029D;
				default:
					if (false)
					{
					}
					goto IL_0146;
				}
				break;
			case 11:
				goto IL_0083;
			case 12:
				goto IL_01FE;
			case 13:
				goto IL_0267;
			case 14:
				goto IL_00D9;
			case 15:
				if (A_2 == null)
				{
					num2 = 13;
					continue;
				}
				num2 = 19;
				continue;
			case 16:
				if (A_1 == null)
				{
					num2 = 14;
					continue;
				}
				num2 = 15;
				continue;
			case 17:
				goto IL_0141;
			case 18:
				goto IL_00B8;
			case 19:
				if (A_3 == null)
				{
					goto IL_029D;
				}
				num2 = 0;
				continue;
			case 20:
				if (A_4 == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 16;
				continue;
			case 21:
				goto IL_01FE;
			case 22:
			{
				spr\u192F spr_u192F = this.ᜀ(A_0, A_1, A_2, A_3, A_4, new bool?(false));
				spr_u192F = this.ᜉ.InnerExtFormats.ᜁ(spr_u192F);
				List<int> list;
				list.Add(spr_u192F.ᜠ());
				num2 = 9;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 11;
				continue;
			}
			num2 = 20;
			continue;
			IL_0146:
			A_0.Read();
			if (true)
			{
			}
			num2 = 21;
			continue;
			IL_01FE:
			num2 = 7;
			continue;
			IL_029D:
			num2 = 4;
		}
		IL_0083:
		throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
		IL_00B8:
		goto IL_02C7;
		IL_00D9:
		throw new ArgumentNullException(RecordTableEnumerator.b("ℿぁ㙃ࡅⵇ㵉\u0a4b⅍㹏♑ᵓ㡕㱗㽙\u245b㭝\u135f", num));
		IL_0141:
		return null;
		IL_0267:
		throw new ArgumentNullException(RecordTableEnumerator.b("ℿぁ㙃Eⅇ♉⁋㵍", num));
		IL_0286:
		throw new ArgumentNullException(RecordTableEnumerator.b("⸿⍁⥃⍅ⱇ᥉㡋㝍㱏㝑ᵓ㡕㱗㽙\u245b㭝\u135f", num));
		IL_02A8:
		throw new ArgumentNullException(RecordTableEnumerator.b("ℿぁ㙃х❇㡉⡋⭍≏⅑", num));
		IL_02C7:
		throw new XmlException(RecordTableEnumerator.b("ᔿⱁ⅃㹅㡇⽉⽋㩍㕏㙑瑓⹕㕗㙙籛⩝şա䑣", num) + A_0.LocalName);
	}

	// Token: 0x06004FDF RID: 20447 RVA: 0x00312A0C File Offset: 0x00311A0C
	private void ᜂ(XmlReader A_0, List<int> A_1)
	{
		int num = 2;
		int num2 = 8;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_013A;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				break;
			case 1:
				goto IL_007D;
			case 2:
				if (A_0.LocalName != RecordTableEnumerator.b("嬷弹倻刽ጿ㙁㵃⩅ⵇ㥉", num))
				{
					num2 = 4;
					continue;
				}
				A_0.Read();
				this.ᜉ.InnerStyles.Clear();
				num2 = 16;
				continue;
			case 3:
				goto IL_013A;
			case 4:
				goto IL_024C;
			case 5:
				goto IL_00FF;
			case 6:
				if (A_0.LocalName == RecordTableEnumerator.b("嬷弹倻刽ጿ㙁㵃⩅ⵇ", num))
				{
					num2 = 10;
					continue;
				}
				goto IL_01BE;
			case 7:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 0;
					continue;
				}
				goto IL_0162;
			case 9:
				return;
			case 10:
				this.ᜁ(A_0, A_1);
				num2 = 11;
				continue;
			case 11:
				goto IL_00CF;
			case 12:
				num2 = 6;
				continue;
			case 13:
				if (A_1 == null)
				{
					num2 = 5;
					continue;
				}
				num2 = 7;
				continue;
			case 14:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 9;
					continue;
				}
				num2 = 15;
				continue;
			case 15:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 12;
					continue;
				}
				goto IL_00CF;
			case 16:
				goto IL_013A;
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				num2 = 1;
				continue;
			}
			num2 = 13;
			continue;
			IL_00CF:
			A_0.Read();
			num2 = 3;
			continue;
			IL_013A:
			num2 = 14;
		}
		IL_007D:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
		IL_00FF:
		throw new ArgumentNullException(RecordTableEnumerator.b("夷䠹主瀽ℿ⽁⅃≅ᭇ㹉㕋≍㕏᭑㩓㉕㵗≙㥛ⵝ", num));
		IL_0162:
		throw new XmlException(RecordTableEnumerator.b("洷吹夻䘽〿❁❃㉅ⵇ⹉汋㙍㵏㹑瑓㍕㑗㽙ㅛ㭝\u0e5fᙡ䑣", num) + A_0.Name);
		IL_01BE:
		throw new XmlException(RecordTableEnumerator.b("洷吹夻䘽〿❁❃㉅ⵇ⹉汋㙍㵏㹑瑓≕㥗㵙籛", num) + A_0.LocalName);
		IL_024C:
		goto IL_0162;
	}

	// Token: 0x06004FE0 RID: 20448 RVA: 0x00312C6C File Offset: 0x00311C6C
	private void ᜁ(XmlReader A_0, List<int> A_1)
	{
		int num = 19;
		int num2 = 16;
		sprᬐ sprᬐ;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				sprᬐ.ᜀ(A_0.Value);
				num2 = 5;
				continue;
			case 1:
				sprᬐ.ᜀ(XmlConvert.ToByte(A_0.Value));
				num2 = 10;
				continue;
			case 2:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("❈⩊⁌⩎", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_0222;
			case 3:
				goto IL_0077;
			case 4:
				goto IL_0131;
			case 5:
				if (true)
				{
				}
				goto IL_0222;
			case 6:
				goto IL_02A6;
			case 7:
				goto IL_01EE;
			case 8:
				num2 = 9;
				continue;
			case 9:
				if (A_0.LocalName != RecordTableEnumerator.b("⩈⹊⅌⍎ɐ❒ⱔ㭖㱘", num))
				{
					num2 = 6;
					continue;
				}
				sprᬐ = (sprᬐ)spr\u175E.ᜀ(TBIFFRecord.Style);
				num2 = 2;
				continue;
			case 10:
				goto IL_0181;
			case 11:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("ㅈⵊь⭎", num)))
				{
					num2 = 19;
					continue;
				}
				goto IL_0131;
			case 12:
				if (A_1 == null)
				{
					num2 = 18;
					continue;
				}
				num2 = 15;
				continue;
			case 13:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⭈㹊\u244c⍎═㩒㭔Ṗ㵘", num)))
				{
					num2 = 17;
					continue;
				}
				goto IL_01EE;
			case 14:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⁈\u074a⡌㥎㑐㽒", num)))
				{
					num2 = 1;
					continue;
				}
				goto IL_02DB;
			case 15:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 8;
					continue;
				}
				goto IL_02BC;
			case 16:
				IL_0011:
				break;
			case 17:
			{
				int num3 = XmlConvert.ToInt32(A_0.Value);
				sprᬐ.ᜁ((byte)num3);
				sprᬐ.ᜀ(true);
				num2 = 7;
				continue;
			}
			case 18:
				goto IL_012F;
			case 19:
			{
				int num4 = XmlConvert.ToInt32(A_0.Value);
				sprᬐ.ᜀ((ushort)A_1[num4]);
				num2 = 4;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num2 = 12;
			continue;
			IL_0222:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0011;
			default:
				if (false)
				{
				}
				num2 = 11;
				continue;
			}
			IL_0131:
			num2 = 13;
			continue;
			IL_01EE:
			num2 = 14;
		}
		IL_0077:
		throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊ⱌ⭎㑐⅒", num));
		IL_012F:
		throw new ArgumentNullException(RecordTableEnumerator.b("⡈㥊㽌Ŏぐ㹒ご㍖\u0a58⽚\u245c㍞Ѡ⩢\u0b64\u0366౨፪\u086cᱮ", num));
		IL_0181:
		goto IL_02DB;
		IL_02A6:
		IL_02BC:
		throw new XmlException(RecordTableEnumerator.b("᱈╊⡌㝎⅐㙒㙔⍖㱘㽚絜❞ౠར䕤\u0e66ᵨ\u0e6al佮", num) + A_0.LocalName);
		IL_02DB:
		this.ᜉ.InnerStyles.ᜀ(sprᬐ);
	}

	// Token: 0x06004FE1 RID: 20449 RVA: 0x00312F68 File Offset: 0x00311F68
	private spr\u192F ᜀ(XmlReader A_0, List<int> A_1, List<XlsFill> A_2, List<XlsBordersCollection> A_3, List<int> A_4, bool? A_5)
	{
		int num = 4;
		int num2 = 4;
		sprỶ sprỶ;
		spr\u192F spr_u192F;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䈹娻眽\u243f", num)))
				{
					num2 = 9;
					continue;
				}
				sprỶ.ᜇ((ushort)this.ᜉ.MaxXFCount);
				sprỶ.ᜀ(sprỶ.TXFType.XF_CELL);
				num2 = 2;
				continue;
			case 1:
				goto IL_022E;
			case 2:
				goto IL_0167;
			case 3:
			{
				int num3;
				sprỶ.ᜇ((ushort)A_4[num3]);
				num2 = 8;
				continue;
			}
			case 5:
				goto IL_0167;
			case 6:
				if (A_0.LocalName != RecordTableEnumerator.b("䈹娻", num))
				{
					goto IL_02B4;
				}
				spr_u192F = new spr\u192F(this.ᜉ.AppImplementation, this.ᜉ);
				spr_u192F.ᜏ(true);
				sprỶ = spr_u192F.ᜑ();
				num2 = 0;
				continue;
			case 7:
				if (A_4 != null)
				{
					num2 = 3;
					continue;
				}
				goto IL_01FB;
			case 8:
				goto IL_01FB;
			case 9:
			{
				int num3 = (int)XmlConvert.ToUInt16(A_0.Value);
				num2 = 7;
				continue;
			}
			case 10:
				goto IL_0143;
			case 11:
				if (A_3 == null)
				{
					num2 = 21;
					continue;
				}
				num2 = 20;
				continue;
			case 12:
				goto IL_0087;
			case 13:
				goto IL_00F5;
			case 14:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_02B4;
				default:
					if (false)
					{
					}
					num2 = 6;
					continue;
				}
				break;
			case 15:
				if (A_2 == null)
				{
					num2 = 13;
					continue;
				}
				num2 = 11;
				continue;
			case 16:
				goto IL_02BF;
			case 17:
				if (A_1 == null)
				{
					num2 = 10;
					continue;
				}
				num2 = 15;
				continue;
			case 18:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("吹䤻匽ؿ⽁ぃཅⱇ", num)))
				{
					num2 = 19;
					continue;
				}
				goto IL_031D;
			case 19:
				sprỶ.ᜈ(XmlConvert.ToUInt16(A_0.Value));
				num2 = 1;
				continue;
			case 20:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 14;
					continue;
				}
				goto IL_00BA;
			case 21:
				goto IL_0250;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 12;
				continue;
			}
			num2 = 17;
			continue;
			IL_0167:
			this.ᜀ(A_0, spr_u192F, A_1, A_2, A_3);
			num2 = 18;
			continue;
			IL_01FB:
			sprỶ.ᜀ(sprỶ.TXFType.XF_STYLE);
			num2 = 5;
			continue;
			IL_02B4:
			num2 = 16;
		}
		IL_0087:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻弽\u243f❁㙃", num));
		IL_00BA:
		throw new XmlException(RecordTableEnumerator.b("漹刻嬽㠿㉁⅃╅㱇⽉⡋湍⡏㽑㡓癕ⱗ㭙㭛繝", num) + A_0.LocalName);
		IL_00F5:
		throw new ArgumentNullException(RecordTableEnumerator.b("嬹主䰽ؿ⭁⡃⩅㭇", num));
		IL_0143:
		throw new ArgumentNullException(RecordTableEnumerator.b("嬹主䰽ؿⵁ⩃㉅Ň⑉⡋⭍⡏㝑❓", num));
		IL_022E:
		goto IL_031D;
		IL_0250:
		throw new ArgumentNullException(RecordTableEnumerator.b("嬹主䰽ȿⵁ㙃≅ⵇ㡉㽋", num));
		IL_02BF:
		goto IL_00BA;
		IL_031D:
		this.ᜀ(A_0, spr_u192F, A_5);
		this.ᜂ(A_0, sprỶ);
		return spr_u192F;
	}

	// Token: 0x06004FE2 RID: 20450 RVA: 0x003132A8 File Offset: 0x003122A8
	private void ᜂ(XmlReader A_0, sprỶ A_1)
	{
		int num = 8;
		int num2 = 17;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0109;
			case 1:
				goto IL_018A;
			case 2:
				goto IL_018A;
			case 3:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					if (true)
					{
					}
					num2 = 5;
					continue;
				}
				goto IL_00D7;
			}
			case 4:
				goto IL_0078;
			case 5:
				num2 = 8;
				continue;
			case 6:
				num2 = 0;
				continue;
			case 7:
				return;
			case 8:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("弽ⰿ⭁⍃⡅╇⽉≋㩍", num)))
				{
					num2 = 15;
					continue;
				}
				this.ᜁ(A_0, A_1);
				num2 = 1;
				continue;
			}
			case 9:
				goto IL_00FC;
			case 10:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 7;
					continue;
				}
				num2 = 11;
				continue;
			case 11:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 18;
					continue;
				}
				goto IL_018A;
			case 12:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("丽㈿ⵁぃ⍅⭇㹉╋⅍㹏", num)))
				{
					num2 = 6;
					continue;
				}
				this.ᜀ(A_0, A_1);
				num2 = 2;
				continue;
			}
			case 13:
				goto IL_010B;
			case 14:
				if (A_1 == null)
				{
					num2 = 9;
					continue;
				}
				A_0.MoveToElement();
				num2 = 16;
				continue;
			case 15:
				num2 = 12;
				continue;
			case 16:
				if (!A_0.IsEmptyElement)
				{
					num2 = 20;
					continue;
				}
				return;
			case 18:
				num2 = 3;
				continue;
			case 19:
				goto IL_010B;
			case 20:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					A_0.Read();
					num2 = 13;
					continue;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 14;
			continue;
			IL_010B:
			num2 = 10;
			continue;
			IL_018A:
			A_0.Read();
			num2 = 19;
		}
		IL_0078:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
		IL_00D7:
		throw new NotImplementedException(A_0.LocalName);
		IL_00FC:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⅁⭃㑅ⱇ", num));
		IL_0109:
		goto IL_00D7;
	}

	// Token: 0x06004FE3 RID: 20451 RVA: 0x00313518 File Offset: 0x00312518
	private void ᜁ(XmlReader A_0, sprỶ A_1)
	{
		int num = 16;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0280;
			case 1:
				A_1.ᜁ(XmlConvert.ToUInt16(A_0.Value));
				num2 = 28;
				continue;
			case 2:
				A_1.ᜌ(XmlConvert.ToBoolean(A_0.Value));
				goto IL_00C3;
			case 3:
				if (A_0.LocalName != RecordTableEnumerator.b("❅⑇⍉⭋⁍㵏㝑㩓≕", num))
				{
					num2 = 22;
					continue;
				}
				num2 = 26;
				continue;
			case 5:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⽅♇⹉⥋⁍\u244f", num)))
				{
					num2 = 14;
					continue;
				}
				goto IL_01F2;
			case 6:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㉅ⵇ㉉㡋ᱍ㽏♑㕓≕ㅗ㕙㉛", num)))
				{
					num2 = 1;
					continue;
				}
				goto IL_0148;
			case 7:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("ⱅ㵇㥉㡋❍㙏⭑ᡓ㝕⭗⹙ၛ㝝\u0e5fݡ", num)))
				{
					num2 = 30;
					continue;
				}
				goto IL_00DB;
			case 8:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㑅ⵇ⭉⡋❍㹏㕑᭓\u2455㱗㽙⹛", num)))
				{
					num2 = 18;
					continue;
				}
				goto IL_018D;
			case 9:
			{
				string value = A_0.Value;
				A_1.ᜀ((HorizontalAlignType)Enum.Parse(typeof(XLSXHAlign), value, true));
				num2 = 0;
				continue;
			}
			case 10:
				A_1.ᜈ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 15;
				continue;
			case 11:
				goto IL_00AD;
			case 12:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C3;
				default:
					if (false)
					{
					}
					goto IL_01F2;
				}
				break;
			case 13:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("ぅⵇ㡉㡋❍㍏㍑㡓", num)))
				{
					num2 = 31;
					continue;
				}
				return;
			case 14:
				A_1.ᜀ(XmlConvert.ToByte(A_0.Value));
				num2 = 12;
				continue;
			case 15:
				goto IL_01C1;
			case 16:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("ㅅ㩇⭉㱋ᩍ㕏⩑⁓", num)))
				{
					num2 = 10;
					continue;
				}
				goto IL_01C1;
			case 17:
				num2 = 3;
				continue;
			case 18:
				A_1.ᜋ(XmlConvert.ToUInt16(A_0.Value));
				num2 = 23;
				continue;
			case 19:
				goto IL_037E;
			case 20:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㕅⁇㡉╋⁍㭏\u0651㭓ၕㅗ⹙", num)))
				{
					num2 = 2;
					continue;
				}
				goto IL_037E;
			case 21:
				goto IL_044A;
			case 22:
				goto IL_0143;
			case 23:
				goto IL_018D;
			case 24:
				goto IL_00DB;
			case 25:
				if (A_1 == null)
				{
					num2 = 21;
					continue;
				}
				num2 = 29;
				continue;
			case 26:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⹅❇㡉╋㑍㽏㱑⁓㝕㑗", num)))
				{
					num2 = 9;
					continue;
				}
				goto IL_0280;
			case 27:
				goto IL_027B;
			case 28:
				goto IL_0148;
			case 29:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 17;
					continue;
				}
				goto IL_0226;
			case 30:
				A_1.ᜄ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 24;
				continue;
			case 31:
			{
				string value2 = A_0.Value;
				A_1.ᜀ((VerticalAlignType)Enum.Parse(typeof(XLSXVAlign), value2, true));
				num2 = 27;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 11;
				continue;
			}
			num2 = 25;
			continue;
			IL_00C3:
			if (true)
			{
			}
			num2 = 19;
			continue;
			IL_00DB:
			num2 = 8;
			continue;
			IL_0148:
			num2 = 16;
			continue;
			IL_018D:
			num2 = 20;
			continue;
			IL_01C1:
			num2 = 13;
			continue;
			IL_01F2:
			num2 = 7;
			continue;
			IL_0280:
			num2 = 5;
			continue;
			IL_037E:
			num2 = 6;
		}
		IL_00AD:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⭉⡋⭍≏", num));
		IL_0143:
		IL_0226:
		throw new XmlException();
		IL_027B:
		return;
		IL_044A:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⥉⍋㱍㑏", num));
	}

	// Token: 0x06004FE4 RID: 20452 RVA: 0x00313974 File Offset: 0x00312974
	private void ᜀ(XmlReader A_0, sprỶ A_1)
	{
		int num = 13;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					num2 = 12;
					continue;
				}
				num2 = 9;
				continue;
			case 1:
				num2 = 10;
				continue;
			case 2:
				A_1.ᜎ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 4;
				continue;
			case 3:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⽂⩄⑆≈⹊⥌", num)))
				{
					num2 = 2;
					continue;
				}
				goto IL_01DF;
			case 4:
				goto IL_016C;
			case 5:
				goto IL_00D0;
			case 7:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⭂ⱄ⍆ⵈ⹊⍌", num)))
				{
					num2 = 13;
					continue;
				}
				goto IL_00D0;
			case 8:
				goto IL_01DA;
			case 9:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 1;
					continue;
				}
				goto IL_009B;
			case 10:
				if (A_0.LocalName != RecordTableEnumerator.b("㍂㝄⡆㵈⹊⹌㭎㡐㱒㭔", num))
				{
					num2 = 8;
					continue;
				}
				num2 = 7;
				continue;
			case 11:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0141;
				default:
					goto IL_0072;
				}
				break;
			case 12:
				goto IL_00CB;
			case 13:
				goto IL_0141;
			}
			if (A_0 == null)
			{
				num2 = 11;
				continue;
			}
			num2 = 0;
			continue;
			IL_00D0:
			num2 = 3;
			continue;
			IL_0141:
			A_1.ᜂ(XmlConvert.ToBoolean(A_0.Value));
			num2 = 5;
		}
		IL_0072:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⁄♆ⵈ⹊㽌", num));
		IL_009B:
		throw new XmlException(RecordTableEnumerator.b("ᙂ⭄♆⭈❊⡌潎═㱒畔㭖㙘㡚㱜⭞Ѡ䍢\u0b64ɦ੨\u0e6aṬᱮၰŲ\u0c74坶Ÿᙺᅼ彾\uf580\ue282\ue284", num));
		IL_00CB:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⁄⑆♈㥊⥌", num));
		IL_016C:
		goto IL_01DF;
		IL_01DA:
		goto IL_009B;
		IL_01DF:
		if (true)
		{
		}
	}

	// Token: 0x06004FE5 RID: 20453 RVA: 0x00313B68 File Offset: 0x00312B68
	private void ᜀ(XmlReader A_0, spr\u192F A_1, bool? A_2)
	{
		int num = 18;
		int num2 = 29;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				A_1.ᜊ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 12;
				continue;
			case 1:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⥇㩉㱋≍⥏ፑ㡓㽕㽗㑙ㅛ㭝\u0e5fᙡ", num)))
				{
					num2 = 35;
					continue;
				}
				num2 = 15;
				continue;
			case 2:
				goto IL_0184;
			case 3:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⥇㩉㱋≍⥏ᑑ㭓㡕ⱗ", num)))
				{
					num2 = 25;
					continue;
				}
				num2 = 32;
				continue;
			case 4:
				goto IL_02D2;
			case 5:
				goto IL_020E;
			case 6:
				goto IL_0464;
			case 7:
				if (true)
				{
				}
				goto IL_02D2;
			case 8:
				if (A_2 != null)
				{
					num2 = 33;
					continue;
				}
				goto IL_0369;
			case 9:
				A_1.ᜃ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 2;
				continue;
			case 10:
				goto IL_020E;
			case 11:
				goto IL_0276;
			case 12:
				goto IL_0369;
			case 13:
				if (A_2 != null)
				{
					num2 = 16;
					continue;
				}
				goto IL_020E;
			case 14:
			{
				sprỶ sprỶ;
				sprỶ.ᜃ(A_2.Value);
				num2 = 38;
				continue;
			}
			case 15:
				if (A_2 != null)
				{
					num2 = 19;
					continue;
				}
				goto IL_02D2;
			case 16:
			{
				sprỶ sprỶ;
				sprỶ.ᜋ(A_2.Value);
				num2 = 5;
				continue;
			}
			case 17:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⥇㩉㱋≍⥏ᑑ㵓㩕㑗", num)))
				{
					num2 = 20;
					continue;
				}
				num2 = 13;
				continue;
			case 18:
				goto IL_0369;
			case 19:
			{
				sprỶ sprỶ;
				sprỶ.ᜍ(A_2.Value);
				num2 = 4;
				continue;
			}
			case 20:
				A_1.ᜍ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 10;
				continue;
			case 21:
				if (!A_0.MoveToAttribute(RecordTableEnumerator.b("⥇㩉㱋≍⥏ɑ♓㥕ⱗ㽙㽛⩝य़ൡ\u0a63", num)))
				{
					num2 = 34;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0422;
				default:
					if (false)
					{
					}
					num2 = 28;
					continue;
				}
				break;
			case 22:
				if (A_2 != null)
				{
					num2 = 30;
					continue;
				}
				goto IL_0184;
			case 23:
				goto IL_0184;
			case 24:
			{
				sprỶ sprỶ;
				sprỶ.ᜅ(A_2.Value);
				num2 = 11;
				continue;
			}
			case 25:
				A_1.ᜉ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 26;
				continue;
			case 26:
				goto IL_0469;
			case 27:
			{
				if (A_1 == null)
				{
					num2 = 6;
					continue;
				}
				sprỶ sprỶ = A_1.ᜑ();
				num2 = 1;
				continue;
			}
			case 28:
				goto IL_0259;
			case 30:
			{
				sprỶ sprỶ;
				sprỶ.ᜁ(A_2.Value);
				num2 = 23;
				continue;
			}
			case 31:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⥇㩉㱋≍⥏ၑ㭓\u2455㱗㽙⹛", num)))
				{
					num2 = 0;
					continue;
				}
				num2 = 8;
				continue;
			case 32:
				if (A_2 != null)
				{
					num2 = 14;
					continue;
				}
				goto IL_0469;
			case 33:
			{
				sprỶ sprỶ;
				sprỶ.ᜆ(A_2.Value);
				num2 = 18;
				continue;
			}
			case 34:
				goto IL_0422;
			case 35:
				A_1.ᜈ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 7;
				continue;
			case 36:
				goto IL_00C9;
			case 37:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⥇㩉㱋≍⥏᱑⅓㭕㩗㽙⹛ᡝཟၡ\u0963ݥᱧ", num)))
				{
					num2 = 9;
					continue;
				}
				num2 = 22;
				continue;
			case 38:
				goto IL_0469;
			}
			if (A_0 == null)
			{
				num2 = 36;
				continue;
			}
			num2 = 27;
			continue;
			IL_0184:
			num2 = 17;
			continue;
			IL_020E:
			num2 = 21;
			continue;
			IL_02D2:
			num2 = 31;
			continue;
			IL_0369:
			num2 = 3;
			continue;
			IL_0422:
			if (A_2 != null)
			{
				num2 = 24;
				continue;
			}
			return;
			IL_0469:
			num2 = 37;
		}
		IL_00C9:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩇⽉ⵋ⩍㕏⁑", num));
		IL_0259:
		A_1.ᜋ(XmlConvert.ToBoolean(A_0.Value));
		return;
		IL_0276:
		return;
		IL_0464:
		throw new ArgumentNullException(RecordTableEnumerator.b("⹇╉㹋⍍ㅏ♑", num));
	}

	// Token: 0x06004FE6 RID: 20454 RVA: 0x00314038 File Offset: 0x00313038
	private void ᜀ(XmlReader A_0, spr\u192F A_1, List<int> A_2, List<XlsFill> A_3, List<XlsBordersCollection> A_4)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 6;
			for (;;)
			{
				int num4;
				switch (num2)
				{
				case 0:
				{
					int num3 = XmlConvert.ToInt32(A_0.Value);
					sprỶ sprỶ;
					sprỶ.ᜉ((ushort)A_2[num3]);
					num2 = 1;
					continue;
				}
				case 1:
					goto IL_00BE;
				case 2:
					goto IL_0154;
				case 3:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⁅ⅇ♉⁋ݍ㑏", num)))
					{
						if (true)
						{
						}
						num2 = 10;
						continue;
					}
					goto IL_0229;
				case 4:
					if (A_1 == null)
					{
						num2 = 8;
						continue;
					}
					num2 = 12;
					continue;
				case 5:
					num4 = A_4.Count - 1;
					num2 = 21;
					continue;
				case 7:
					goto IL_00B9;
				case 8:
					goto IL_01A9;
				case 9:
					if (A_3 == null)
					{
						num2 = 13;
						continue;
					}
					num2 = 17;
					continue;
				case 10:
				{
					int num5 = XmlConvert.ToInt32(A_0.Value);
					XlsFill xlsFill = A_3[num5];
					spr\u2306.ᜀ(xlsFill, A_1);
					num2 = 11;
					continue;
				}
				case 11:
					goto IL_0229;
				case 12:
					if (A_2 == null)
					{
						num2 = 2;
						continue;
					}
					num2 = 9;
					continue;
				case 13:
					goto IL_02A3;
				case 14:
					if (num4 == A_4.Count)
					{
						num2 = 5;
						continue;
					}
					goto IL_025F;
				case 15:
					num4 = XmlConvert.ToInt32(A_0.Value);
					num2 = 14;
					continue;
				case 16:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⑅❇㡉⡋⭍≏᭑こ", num)))
					{
						num2 = 15;
						continue;
					}
					return;
				case 17:
				{
					if (A_4 == null)
					{
						num2 = 19;
						continue;
					}
					sprỶ sprỶ = A_1.ᜑ();
					num2 = 20;
					continue;
				}
				case 18:
					goto IL_027F;
				case 19:
					goto IL_0210;
				case 20:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⁅❇⑉㡋ݍ㑏", num)))
					{
						num2 = 0;
						continue;
					}
					goto IL_00BE;
				case 21:
					goto IL_025F;
				}
				if (A_0 != null)
				{
					num2 = 4;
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
					num2 = 7;
					continue;
				}
				IL_00BE:
				num2 = 3;
				continue;
				IL_0229:
				num2 = 16;
				continue;
				IL_025F:
				XlsBordersCollection xlsBordersCollection = A_4[num4];
				this.ᜀ(xlsBordersCollection, A_1);
				num2 = 18;
			}
			IL_00B9:
			throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⭉⡋⭍≏", num));
			IL_0154:
			throw new ArgumentNullException(RecordTableEnumerator.b("❅㩇㡉\u0a4b⅍㹏♑ᵓ㡕㱗㽙\u245b㭝\u135f", num));
			IL_01A9:
			goto IL_02B9;
			IL_0210:
			throw new ArgumentNullException(RecordTableEnumerator.b("❅㩇㡉\u0e4b⅍≏㙑ㅓ\u2455⭗", num));
			IL_027F:
			return;
			IL_02A3:
			throw new ArgumentNullException(RecordTableEnumerator.b("❅㩇㡉\u0a4b❍㱏㹑❓", num));
			IL_02B9:
			throw new ArgumentNullException(RecordTableEnumerator.b("⍅ぇ㹉⥋⁍㑏㝑こၕ㝗⡙ㅛ㽝ᑟ", num));
		}
		}
	}

	// Token: 0x06004FE7 RID: 20455 RVA: 0x00314368 File Offset: 0x00313368
	private void ᜀ(XlsBordersCollection A_0, spr\u192F A_1)
	{
		int num = 16;
		int num2 = 12;
		for (;;)
		{
			IBorder border;
			switch (num2)
			{
			case 0:
				num2 = 30;
				continue;
			case 1:
				goto IL_0170;
			case 2:
				goto IL_02CE;
			case 3:
				goto IL_01DE;
			case 4:
				if (spr\u2306.ᜀ(border, A_1.ᜟ(), A_1.\u1736()))
				{
					num2 = 22;
					continue;
				}
				goto IL_02B7;
			case 5:
				num2 = 6;
				continue;
			case 6:
				if (spr\u2306.ᜀ(border, A_1.\u173F(), A_1.\u1738()))
				{
					num2 = 21;
					continue;
				}
				goto IL_0239;
			case 7:
				num2 = 18;
				continue;
			case 8:
				num2 = 44;
				continue;
			case 9:
				if (A_1 == null)
				{
					num2 = 19;
					continue;
				}
				border = A_0[BordersLineType.EdgeLeft];
				num2 = 14;
				continue;
			case 10:
				goto IL_0397;
			case 11:
				goto IL_0310;
			case 13:
				num2 = 38;
				continue;
			case 14:
				if (border != null)
				{
					num2 = 34;
					continue;
				}
				goto IL_0260;
			case 15:
				num2 = 36;
				continue;
			case 16:
				goto IL_05A0;
			case 17:
				if (spr\u2306.ᜀ(border, A_1.ᝅ(), A_1.ᝉ()))
				{
					num2 = 11;
					continue;
				}
				goto IL_0260;
			case 18:
				if (!A_1.\u1719())
				{
					num2 = 39;
					continue;
				}
				goto IL_056B;
			case 19:
				goto IL_0566;
			case 20:
				if (border == null)
				{
					return;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_046F;
				default:
					if (false)
					{
					}
					num2 = 7;
					continue;
				}
				break;
			case 21:
				goto IL_0515;
			case 22:
				goto IL_056B;
			case 23:
				if (!A_1.\u1719())
				{
					num2 = 5;
					continue;
				}
				goto IL_0515;
			case 24:
				if (!A_1.\u1719())
				{
					num2 = 0;
					continue;
				}
				goto IL_0408;
			case 25:
				if (border != null)
				{
					num2 = 37;
					continue;
				}
				goto IL_0170;
			case 26:
				goto IL_04B1;
			case 27:
				if (border != null)
				{
					num2 = 29;
					continue;
				}
				goto IL_02D3;
			case 28:
				goto IL_02B7;
			case 29:
				goto IL_046F;
			case 30:
				if (spr\u2306.ᜀ(border, A_1.\u1756(), A_1.ᜫ()))
				{
					num2 = 43;
					continue;
				}
				goto IL_02D3;
			case 31:
				goto IL_00ED;
			case 32:
				if (border != null)
				{
					num2 = 8;
					continue;
				}
				goto IL_01DE;
			case 33:
				goto IL_02D3;
			case 34:
				num2 = 41;
				continue;
			case 35:
				if (border != null)
				{
					num2 = 47;
					continue;
				}
				goto IL_0239;
			case 36:
				if (spr\u2306.ᜀ(border, A_1.ᜟ(), A_1.\u173C()))
				{
					num2 = 26;
					continue;
				}
				goto IL_0397;
			case 37:
				num2 = 46;
				continue;
			case 38:
				if (spr\u2306.ᜀ(border, A_1.ᜡ(), A_1.ᜍ()))
				{
					num2 = 16;
					continue;
				}
				goto IL_01DE;
			case 39:
				num2 = 4;
				continue;
			case 40:
				goto IL_0239;
			case 41:
				if (!A_1.\u1719())
				{
					num2 = 45;
					continue;
				}
				goto IL_0310;
			case 42:
				goto IL_0260;
			case 43:
				goto IL_0408;
			case 44:
				if (!A_1.\u1719())
				{
					num2 = 13;
					continue;
				}
				goto IL_05A0;
			case 45:
				num2 = 17;
				continue;
			case 46:
				if (!A_1.\u1719())
				{
					num2 = 15;
					continue;
				}
				goto IL_04B1;
			case 47:
				num2 = 23;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 31;
				continue;
			}
			num2 = 9;
			continue;
			IL_0170:
			border = A_0[BordersLineType.DiagonalUp];
			num2 = 20;
			continue;
			IL_01DE:
			border = A_0[BordersLineType.DiagonalDown];
			num2 = 25;
			continue;
			IL_0239:
			border = A_0[BordersLineType.EdgeBottom];
			num2 = 32;
			continue;
			IL_0260:
			border = A_0[BordersLineType.EdgeRight];
			num2 = 27;
			continue;
			IL_02B7:
			A_1.ᜀ(border.ShowDiagonalLine);
			num2 = 2;
			continue;
			IL_02D3:
			border = A_0[BordersLineType.EdgeTop];
			num2 = 35;
			continue;
			IL_0310:
			A_1.ᜊ(true);
			A_1.ᝅ().ᜀ(border.OColor, true);
			A_1.ᜀ(border.LineStyle);
			num2 = 42;
			continue;
			IL_0397:
			A_1.ᜄ(border.ShowDiagonalLine);
			num2 = 1;
			continue;
			IL_0408:
			A_1.ᜊ(true);
			A_1.\u1756().ᜀ(border.OColor, true);
			A_1.ᜂ(border.LineStyle);
			num2 = 33;
			continue;
			IL_046F:
			if (true)
			{
			}
			num2 = 24;
			continue;
			IL_04B1:
			A_1.ᜊ(true);
			A_1.ᜟ().ᜀ(border.OColor, true);
			A_1.ᜁ(border.LineStyle);
			num2 = 10;
			continue;
			IL_0515:
			A_1.ᜊ(true);
			A_1.\u173F().ᜀ(border.OColor, true);
			A_1.ᜄ(border.LineStyle);
			num2 = 40;
			continue;
			IL_056B:
			A_1.ᜊ(true);
			A_1.ᜟ().ᜀ(border.OColor, true);
			A_1.ᜃ(border.LineStyle);
			num2 = 28;
			continue;
			IL_05A0:
			A_1.ᜊ(true);
			A_1.ᜡ().ᜀ(border.OColor, true);
			A_1.ᜅ(border.LineStyle);
			num2 = 3;
		}
		IL_00ED:
		throw new ArgumentNullException(RecordTableEnumerator.b("⑅❇㡉⡋⭍≏⅑", num));
		IL_02CE:
		return;
		IL_0566:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⥉⍋㱍㑏", num));
	}

	// Token: 0x06004FE8 RID: 20456 RVA: 0x0031494C File Offset: 0x0031394C
	private static bool ᜀ(IBorder A_0, OColor A_1, LineStyleType A_2)
	{
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return true;
			default:
			{
				if (false)
				{
				}
				OColor ocolor = A_0.OColor;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						num = 3;
						continue;
					case 1:
						if (ocolor.ColorType == A_1.ColorType)
						{
							num = 0;
							continue;
						}
						return true;
					case 2:
						goto IL_009B;
					case 3:
						if (ocolor.Value == A_1.Value)
						{
							num = 2;
							continue;
						}
						return true;
					}
					break;
				}
				break;
			}
			}
		}
		IL_009B:
		return A_0.LineStyle != A_2;
	}

	// Token: 0x06004FE9 RID: 20457 RVA: 0x003149F8 File Offset: 0x003139F8
	private static void ᜂ(XmlReader A_0, RelationsCollection A_1)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			string text;
			string text2;
			string text3;
			bool flag;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					text = A_0.Value;
					num2 = 3;
					continue;
				case 1:
					goto IL_00A7;
				case 2:
					if (true)
					{
					}
					goto IL_01C2;
				case 3:
					goto IL_0105;
				case 5:
					if (A_1 == null)
					{
						num2 = 13;
						continue;
					}
					text2 = null;
					text3 = null;
					text = null;
					flag = false;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01C2;
					default:
						if (false)
						{
						}
						num2 = 12;
						continue;
					}
					break;
				case 6:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("ᅄ㹆㥈⹊", num)))
					{
						num2 = 2;
						continue;
					}
					goto IL_007A;
				case 7:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("ᅄ♆㭈ⱊ⡌㭎", num)))
					{
						num2 = 0;
						continue;
					}
					goto IL_0105;
				case 8:
					text2 = A_0.Value;
					num2 = 1;
					continue;
				case 9:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("ᅄ♆㭈ⱊ⡌㭎᱐㱒ㅔ㉖", num)))
					{
						num2 = 14;
						continue;
					}
					goto IL_0234;
				case 10:
					goto IL_007A;
				case 11:
					goto IL_0075;
				case 12:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("\u0c44⍆", num)))
					{
						num2 = 8;
						continue;
					}
					goto IL_00A7;
				case 13:
					goto IL_0100;
				case 14:
					flag = A_0.Value == RecordTableEnumerator.b("D㽆㵈⹊㽌ⅎぐ㽒", num);
					num2 = 15;
					continue;
				case 15:
					goto IL_0191;
				}
				if (A_0 == null)
				{
					num2 = 11;
					continue;
				}
				num2 = 5;
				continue;
				IL_007A:
				num2 = 7;
				continue;
				IL_00A7:
				num2 = 6;
				continue;
				IL_0105:
				num2 = 9;
				continue;
				IL_01C2:
				text3 = A_0.Value;
				num2 = 10;
			}
			IL_0075:
			throw new ArgumentNullException(RecordTableEnumerator.b("㝄≆⡈⽊⡌㵎", num));
			IL_0100:
			throw new ArgumentNullException(RecordTableEnumerator.b("㝄≆╈⩊㥌♎㹐㵒♔", num));
			IL_0191:
			IL_0234:
			sprᦨ sprᦨ = new sprᦨ(text, text3, flag);
			A_1[text2] = sprᦨ;
			return;
		}
		}
	}

	// Token: 0x06004FEA RID: 20458 RVA: 0x00314C4C File Offset: 0x00313C4C
	private void ᜁ(XmlReader A_0, RelationsCollection A_1, sprវ A_2, string A_3)
	{
		int num = 8;
		int num2 = 8;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 13;
					continue;
				}
				num2 = 7;
				continue;
			case 1:
				if (A_0.LocalName == RecordTableEnumerator.b("䴽⠿❁⅃㉅", num))
				{
					num2 = 14;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E9;
				default:
					goto IL_0190;
				}
				break;
			case 2:
				goto IL_0060;
			case 3:
				goto IL_011F;
			case 4:
				goto IL_00E9;
			case 5:
				if (A_1 == null)
				{
					num2 = 12;
					continue;
				}
				num2 = 10;
				continue;
			case 6:
				goto IL_011F;
			case 7:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 4;
					continue;
				}
				if (true)
				{
				}
				A_0.Read();
				num2 = 6;
				continue;
			case 9:
				goto IL_011F;
			case 10:
				if (A_0.LocalName != RecordTableEnumerator.b("䴽⠿❁⅃㉅㭇", num))
				{
					num2 = 11;
					continue;
				}
				this.ᜉ.Objects.Clear();
				this.ᜉ.InnerWorksheets.Clear();
				this.ᜉ.InnerCharts.Clear();
				A_0.Read();
				num2 = 3;
				continue;
			case 11:
				goto IL_0237;
			case 12:
				goto IL_00E7;
			case 13:
				goto IL_0142;
			case 14:
				this.ᜀ(A_0, A_1, A_2, A_3);
				num2 = 9;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 5;
			continue;
			IL_00E9:
			num2 = 1;
			continue;
			IL_011F:
			num2 = 0;
		}
		IL_0060:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
		IL_00E7:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⹁╃㉅ⅇ╉≋㵍", num));
		IL_0142:
		A_0.Read();
		return;
		IL_0190:
		if (false)
		{
		}
		throw new XmlException(RecordTableEnumerator.b("欽⸿⥁⩃⥅㽇⑉汋㩍ㅏ㕑瑓", num) + A_0.Value);
		IL_0237:
		throw new XmlException(RecordTableEnumerator.b("欽⸿❁㱃㙅ⵇ⥉㡋⭍㑏牑⁓㝕㽗穙㉛㽝ൟݡ䑣", num) + A_0.Name);
	}

	// Token: 0x06004FEB RID: 20459 RVA: 0x00314E9C File Offset: 0x00313E9C
	private void ᜀ(XmlReader A_0, RelationsCollection A_1, sprវ A_2, string A_3)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			int num2 = 22;
			sprᦨ sprᦨ;
			XlsWorksheetBase xlsWorksheetBase;
			string text;
			string text3;
			string text4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					if (sprᦨ == null)
					{
						num2 = 9;
						continue;
					}
					xlsWorksheetBase = null;
					num2 = 19;
					continue;
				case 1:
					num2 = 10;
					continue;
				case 2:
					text = A_0.Value;
					num2 = 16;
					continue;
				case 3:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㑆ⅈ⹊⡌㭎ᡐ㝒", num)))
					{
						num2 = 23;
						continue;
					}
					goto IL_039C;
				case 4:
					goto IL_039C;
				case 5:
					goto IL_0269;
				case 6:
				{
					string text2 = A_0.Value;
					num2 = 17;
					continue;
				}
				case 7:
				{
					if (A_1 == null)
					{
						num2 = 13;
						continue;
					}
					string text2 = null;
					text3 = null;
					text = null;
					text4 = null;
					num2 = 26;
					continue;
				}
				case 8:
					goto IL_01CD;
				case 9:
					goto IL_03CC;
				case 10:
				{
					string text5;
					if (text5 == RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\ue48a\ueb8c\ue98e\uf890\uf092\uf094펖\uf698\uf89a\ue89c\uf29e쒠춢톤袦鮨鮪鶬馮麰솲킴\udbb6\ud8b8쾺풼킾꿀냂귄껆마룊\ue2cc룎뻐ꇒ뻔ꓖ뇘뻚룜ꯞ", num))
					{
						string text2;
						xlsWorksheetBase = (XlsWorksheetBase)this.ᜉ.InnerWorksheets.Add(text2);
						num2 = 11;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02ED;
					default:
						if (false)
						{
						}
						num2 = 15;
						continue;
					}
					break;
				}
				case 11:
					goto IL_0244;
				case 12:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⹆ⵈ", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\ue48a\ueb8c\ue98e\uf890\uf092\uf094펖\uf698\uf89a\ue89c\uf29e쒠춢톤袦鮨鮪鶬馮麰솲킴\udbb6\ud8b8쾺풼킾꿀냂귄껆마룊", num)))
					{
						num2 = 2;
						continue;
					}
					goto IL_01D2;
				case 13:
					goto IL_031C;
				case 14:
					text3 = A_0.Value;
					num2 = 5;
					continue;
				case 15:
					num2 = 25;
					continue;
				case 16:
					goto IL_01D2;
				case 17:
					goto IL_02C8;
				case 18:
					num2 = 24;
					continue;
				case 19:
				{
					string text5;
					if ((text5 = sprᦨ.ᜃ()) != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_0249;
				}
				case 20:
					goto IL_00A7;
				case 21:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㑆㵈⩊㥌⩎", num)))
					{
						goto IL_02ED;
					}
					goto IL_0269;
				case 23:
					text4 = A_0.Value;
					num2 = 4;
					continue;
				case 24:
					goto IL_0161;
				case 25:
				{
					string text5;
					if (!(text5 == RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\ue48a\ueb8c\ue98e\uf890\uf092\uf094펖\uf698\uf89a\ue89c\uf29e쒠춢톤袦鮨鮪鶬馮麰솲킴\udbb6\ud8b8쾺풼킾꿀냂귄껆마룊\ue2cc곎말닒\ua7d4ꏖ\uaad8돚룜뫞闠", num)))
					{
						num2 = 18;
						continue;
					}
					string text2;
					xlsWorksheetBase = (XlsWorksheetBase)this.ᜉ.InnerCharts.Add(text2);
					num2 = 8;
					continue;
				}
				case 26:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⥆⡈♊⡌", num)))
					{
						num2 = 6;
						continue;
					}
					goto IL_02C8;
				}
				if (A_0 == null)
				{
					num2 = 20;
					continue;
				}
				num2 = 7;
				continue;
				IL_01D2:
				num2 = 3;
				continue;
				IL_0269:
				num2 = 12;
				continue;
				IL_02C8:
				num2 = 21;
				continue;
				IL_02ED:
				num2 = 14;
				continue;
				IL_039C:
				sprᦨ = A_1[text];
				num2 = 0;
			}
			IL_00A7:
			throw new ArgumentNullException(RecordTableEnumerator.b("㕆ⱈ⩊⥌⩎⍐", num));
			IL_0161:
			goto IL_0249;
			IL_01CD:
			IL_0244:
			goto IL_03CE;
			IL_0249:
			throw new XmlException(RecordTableEnumerator.b("ቆ❈⁊⍌⁎♐㵒畔❖㡘⥚⥜罞ᕠ\u1a62ᕤɦ卨䭪", num) + sprᦨ.ᜃ());
			IL_031C:
			throw new ArgumentNullException(RecordTableEnumerator.b("㕆ⱈ❊ⱌ㭎㡐㱒㭔\u2456", num));
			IL_03CC:
			throw new XmlException(RecordTableEnumerator.b("ᕆⱈ❊ⱌ㭎㡐㱒㭔睖㡘⽚⥜ⵞࡠŢ\u1064፦౨䭪lٮɰr\u1074፶", num));
			IL_03CE:
			xlsWorksheetBase.DataHolder = new sprᡟ(A_2, sprᦨ, A_3);
			xlsWorksheetBase.ᜠ.ᜂ(text);
			xlsWorksheetBase.ᜠ.ᜅ(text4);
			xlsWorksheetBase.IsSaved = true;
			this.ᜀ(xlsWorksheetBase, text3);
			A_1.Remove(text);
			return;
		}
		}
	}

	// Token: 0x06004FEC RID: 20460 RVA: 0x003152BC File Offset: 0x003142BC
	private void ᜀ(XlsWorksheetBase A_0, string A_1)
	{
		int num = 12;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00C5;
			case 1:
				if (!(A_1 == RecordTableEnumerator.b("⩁ⵃ≅ⱇ⽉≋", num)))
				{
					goto IL_0143;
				}
				goto IL_0052;
			case 2:
				num2 = 4;
				continue;
			case 3:
				num2 = 0;
				continue;
			case 4:
				if (!(A_1 == RecordTableEnumerator.b("㑁⅃㑅ㅇɉ╋⩍㑏㝑㩓", num)))
				{
					num2 = 7;
					continue;
				}
				goto IL_00B1;
			case 6:
				return;
			case 7:
				num2 = 9;
				continue;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0143;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			case 9:
				if (!(A_1 == RecordTableEnumerator.b("㑁ⵃ㕅ⅇ⡉⁋⭍", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_00CA;
			case 10:
				if (A_1 != null)
				{
					num2 = 8;
					continue;
				}
				goto IL_0150;
			}
			if (A_1 == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 10;
			continue;
			IL_0143:
			num2 = 2;
		}
		return;
		IL_0052:
		if (true)
		{
		}
		A_0.Visibility = WorksheetVisibility.Hidden;
		return;
		IL_00B1:
		A_0.Visibility = WorksheetVisibility.StrongHidden;
		return;
		IL_00C5:
		goto IL_0150;
		IL_00CA:
		A_0.Visibility = WorksheetVisibility.Visible;
		return;
		IL_0150:
		throw new ArgumentException(RecordTableEnumerator.b("ᝁ⩃ⵅ♇╉㭋⁍灏\u2451㵓╕ㅗ㡙㕛㉝य़ᙡᵣ䙥᭧ṩ൫\u1a6dᕯ剱s\u0f75ࡷό", num));
	}

	// Token: 0x06004FED RID: 20461 RVA: 0x0031542C File Offset: 0x0031442C
	private void ᜀ(XmlReader A_0, IDictionary<string, string> A_1, string A_2, string A_3)
	{
		int num = 2;
		string text;
		string text2;
		for (;;)
		{
			text = null;
			text2 = null;
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00C8;
				case 1:
					goto IL_00F2;
				case 2:
					text2 = A_0.Value;
					num2 = 1;
					continue;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0045;
					default:
						if (false)
						{
						}
						num2 = 5;
						continue;
					}
					break;
				case 4:
					text = A_0.Value;
					num2 = 0;
					continue;
				case 5:
					if (text2 == null)
					{
						num2 = 8;
						continue;
					}
					goto IL_011A;
				case 6:
					if (text != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_00B4;
				case 7:
					goto IL_0045;
				case 8:
					goto IL_008A;
				case 9:
					if (true)
					{
					}
					if (A_0.MoveToAttribute(A_3))
					{
						num2 = 2;
						continue;
					}
					goto IL_00F2;
				}
				break;
				IL_0045:
				if (A_0.MoveToAttribute(A_2))
				{
					num2 = 4;
					continue;
				}
				IL_00C8:
				num2 = 9;
				continue;
				IL_00F2:
				num2 = 6;
			}
		}
		IL_008A:
		IL_00B4:
		throw new spr\u23EE(RecordTableEnumerator.b("洷吹崻尽ⰿ❁摃㉅❇橉㱋⽍≏⅑ㅓ癕㱗㍙㽛⩝य़ൡ\u0a63ݥ\u1a67፩䱫୭ṯٱٳ\u0f75塷፹ࡻ᭽\ued7fꊁ\ue283\uf485\ue787\ue789겋춍ﾏﲑ\ue093\uf395\uf697\uee99벛\uea9d\ud99f튡솣", num));
		IL_011A:
		A_1.Add(text, text2);
	}

	// Token: 0x06004FEE RID: 20462 RVA: 0x0031555C File Offset: 0x0031455C
	private void ᜃ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 3;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 3;
				continue;
			case 1:
				goto IL_007C;
			case 2:
				if (A_1 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 5;
				continue;
			case 3:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䬸帺嬼", num)))
				{
					goto IL_0074;
				}
				goto IL_00F3;
			case 5:
				if (A_0.LocalName == RecordTableEnumerator.b("吸帺似堾⑀B⁄⭆╈", num))
				{
					num2 = 0;
					continue;
				}
				return;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0074;
				default:
					goto IL_00E3;
				}
				break;
			case 7:
				goto IL_0044;
			}
			if (A_0 == null)
			{
				num2 = 7;
				continue;
			}
			num2 = 2;
			continue;
			IL_0074:
			num2 = 1;
		}
		IL_0044:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
		IL_007C:
		string value = A_0.Value;
		A_1.AllocatedRange[value].Merge();
		A_0.Skip();
		return;
		IL_00E3:
		if (false)
		{
		}
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䨸区堼娾㕀", num));
		IL_00F3:
		throw new InvalidDataException();
	}

	// Token: 0x06004FEF RID: 20463 RVA: 0x003156AC File Offset: 0x003146AC
	private string \u1716(XmlReader A_0)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 12;
			for (;;)
			{
				XlsWorksheet xlsWorksheet;
				bool flag;
				string text;
				int num3;
				bool flag2;
				bool flag3;
				string text2;
				XlsWorksheet xlsWorksheet2;
				bool flag4;
				switch (num2)
				{
				case 0:
					goto IL_0124;
				case 1:
					num2 = 3;
					continue;
				case 2:
					goto IL_031F;
				case 3:
					flag = xlsWorksheet != null;
					goto IL_03F8;
				case 4:
					return text;
				case 5:
				{
					XlsName xlsName;
					xlsName.Record.ᜀ((ushort)(num3 + 1));
					num2 = 18;
					continue;
				}
				case 6:
					goto IL_034B;
				case 7:
					flag = true;
					goto IL_03F8;
				case 8:
				{
					this.ᜉ.HasApostrophe = text.Contains(RecordTableEnumerator.b("ᴹ", num));
					INamedRange namedRange;
					XlsName xlsName = (XlsName)namedRange;
					xlsName.ᜀ(this.ᜊ.ᜃ(text));
					xlsName.Visible = !flag2;
					num2 = 29;
					continue;
				}
				case 9:
					flag3 = true;
					num3 = int.Parse(A_0.Value);
					num2 = 14;
					continue;
				case 10:
					if (flag3)
					{
						num2 = 7;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_034B;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 11:
				{
					INamedRange namedRange = xlsWorksheet.Names.Add(text2);
					num2 = 21;
					continue;
				}
				case 13:
					num2 = 6;
					continue;
				case 14:
					goto IL_016D;
				case 15:
					if (A_0.LocalName == RecordTableEnumerator.b("帹夻堽⤿ⱁ⅃≅ه⭉⅋⭍", num))
					{
						num2 = 17;
						continue;
					}
					return text;
				case 16:
					xlsWorksheet2 = this.ᜉ.Objects[num3] as XlsWorksheet;
					goto IL_02A8;
				case 17:
					num2 = 20;
					continue;
				case 18:
					goto IL_020E;
				case 19:
					flag2 = XmlConvert.ToBoolean(A_0.Value);
					num2 = 2;
					continue;
				case 20:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("吹崻匽┿", num)))
					{
						num2 = 27;
						continue;
					}
					goto IL_01DC;
				case 21:
					goto IL_0124;
				case 22:
					if (!flag3)
					{
						num2 = 28;
						continue;
					}
					num2 = 16;
					continue;
				case 23:
				{
					if (flag4)
					{
						num2 = 11;
						continue;
					}
					INamedRange namedRange = this.ᜉ.Names.Add(text2);
					num2 = 0;
					continue;
				}
				case 24:
					xlsWorksheet2 = null;
					goto IL_02A8;
				case 25:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("刹唻娽\u243f❁⩃", num)))
					{
						num2 = 19;
						continue;
					}
					goto IL_031F;
				case 26:
					goto IL_00B6;
				case 27:
					text2 = A_0.Value;
					num2 = 13;
					continue;
				case 28:
					num2 = 24;
					continue;
				case 29:
					if (flag3)
					{
						num2 = 5;
						continue;
					}
					goto IL_020E;
				}
				if (A_0 == null)
				{
					num2 = 26;
					continue;
				}
				text2 = null;
				text = null;
				flag3 = false;
				num3 = -1;
				flag2 = false;
				num2 = 15;
				continue;
				IL_0124:
				if (true)
				{
				}
				A_0.Read();
				text = A_0.Value;
				num2 = 8;
				continue;
				IL_016D:
				num2 = 25;
				continue;
				IL_034B:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("嘹医崽ℿ⹁ᝃ⹅ⵇ⽉㡋ݍ㑏", num)))
				{
					num2 = 9;
					continue;
				}
				goto IL_016D;
				IL_020E:
				A_0.Skip();
				num2 = 4;
				continue;
				IL_02A8:
				xlsWorksheet = xlsWorksheet2;
				num2 = 10;
				continue;
				IL_031F:
				num2 = 22;
				continue;
				IL_03F8:
				flag4 = flag;
				num2 = 23;
			}
			IL_00B6:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻弽\u243f❁㙃", num));
			IL_01DC:
			throw new ApplicationException(RecordTableEnumerator.b("礹崻倽⸿ⵁぃ晅⹇⍉≋⩍灏㱑㕓㭕㵗穙㩛ㅝ\u125f䉡\u0a63ݥէཀྵ\u086b乭ɯ፱\u1a73ᅵᵷ", num));
		}
		}
	}

	// Token: 0x06004FF0 RID: 20464 RVA: 0x00315AD8 File Offset: 0x00314AD8
	private List<int> \u1715(XmlReader A_0)
	{
		int num = 6;
		int num2 = 2;
		for (;;)
		{
			List<int> list;
			switch (num2)
			{
			case 0:
				goto IL_0058;
			case 1:
				goto IL_009F;
			case 3:
				this.ᜀ(A_0, list);
				num2 = 8;
				continue;
			case 4:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 3;
					continue;
				}
				goto IL_00F1;
			case 5:
				if (!(A_0.LocalName == RecordTableEnumerator.b("娻儽⸿㙁㝃", num)))
				{
					return list;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009F;
				default:
					if (false)
					{
					}
					num2 = 11;
					continue;
				}
				break;
			case 6:
				return list;
			case 7:
				goto IL_00B8;
			case 8:
				goto IL_00F1;
			case 9:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 6;
					continue;
				}
				num2 = 4;
				continue;
			case 10:
				goto IL_00B8;
			case 11:
				if (true)
				{
				}
				A_0.Read();
				num2 = 7;
				continue;
			case 12:
				num2 = 5;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			list = new List<int>();
			num2 = 1;
			continue;
			IL_009F:
			if (A_0.NodeType == XmlNodeType.Element)
			{
				num2 = 12;
				continue;
			}
			return list;
			IL_00B8:
			num2 = 9;
			continue;
			IL_00F1:
			A_0.Read();
			num2 = 10;
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("主嬽ℿ♁⅃㑅", num));
	}

	// Token: 0x06004FF1 RID: 20465 RVA: 0x00315C60 File Offset: 0x00314C60
	private int ᜀ(XmlReader A_0, List<int> A_1)
	{
		int num = 3;
		int num2 = 5;
		XlsFont xlsFont;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				A_1.Add(xlsFont.Index);
				num2 = 6;
				continue;
			case 1:
				goto IL_0051;
			case 2:
				xlsFont.OColor.SetTheme(this.ᜎ.Value, this.ᜉ);
				num2 = 4;
				continue;
			case 3:
				if (A_1 != null)
				{
					num2 = 0;
					continue;
				}
				goto IL_0149;
			case 4:
				goto IL_0053;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003F;
				default:
					goto IL_00F4;
				}
				break;
			case 7:
				if (this.ᜎ != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_0053;
			}
			goto IL_0039;
			IL_003F:
			num2 = 1;
			continue;
			IL_0039:
			if (A_0 == null)
			{
				goto IL_003F;
			}
			xlsFont = (XlsFont)this.ᜉ.CreateFont(null, false);
			A_0.Read();
			num2 = 7;
			continue;
			IL_0053:
			this.ᜀ(A_0, xlsFont);
			xlsFont = (XlsFont)this.ᜉ.InnerFonts.Add(xlsFont);
			num2 = 3;
		}
		IL_0051:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
		IL_00F4:
		if (false)
		{
		}
		if (true)
		{
		}
		IL_0149:
		return xlsFont.Index;
	}

	// Token: 0x06004FF2 RID: 20466 RVA: 0x00315DBC File Offset: 0x00314DBC
	private XlsFont \u1714(XmlReader A_0)
	{
		int num = 4;
		if (A_0 == null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0048;
			}
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻弽\u243f❁㙃", num));
		}
		IL_0048:
		if (true)
		{
		}
		XlsFont xlsFont = new XlsFont(this.ᜉ.AppImplementation, this.ᜉ);
		A_0.Read();
		this.ᜀ(A_0, xlsFont);
		return xlsFont;
	}

	// Token: 0x06004FF3 RID: 20467 RVA: 0x00315E40 File Offset: 0x00314E40
	private void ᜀ(XmlReader A_0, XlsFont A_1)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 13;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0270;
				case 2:
					num2 = 7;
					continue;
				case 3:
					goto IL_0270;
				case 4:
				{
					int num3;
					switch (num3)
					{
					case 0:
						A_1.IsBold = this.ᜀ(A_0, RecordTableEnumerator.b("㑁╃⩅", num), true);
						num2 = 12;
						continue;
					case 1:
						A_1.IsItalic = this.ᜀ(A_0, RecordTableEnumerator.b("㑁╃⩅", num), true);
						num2 = 24;
						continue;
					case 2:
					case 3:
						A_1.FontName = this.ᜁ(A_0, RecordTableEnumerator.b("㑁╃⩅", num));
						num2 = 14;
						continue;
					case 4:
					{
						string text = this.ᜁ(A_0, RecordTableEnumerator.b("㑁╃⩅", num));
						A_1.Size = double.Parse(text, CultureInfo.InvariantCulture);
						num2 = 27;
						continue;
					}
					case 5:
						A_1.IsStrikethrough = this.ᜀ(A_0, RecordTableEnumerator.b("㑁╃⩅", num), true);
						num2 = 18;
						continue;
					case 6:
					{
						string text2 = this.ᜁ(A_0, RecordTableEnumerator.b("㑁╃⩅", num));
						num2 = 26;
						continue;
					}
					case 7:
					{
						string text3 = this.ᜁ(A_0, RecordTableEnumerator.b("㑁╃⩅", num));
						A_1.VerticalAlignment = (FontVertialAlignmentType)Enum.Parse(typeof(FontVertialAlignmentType), text3, true);
						num2 = 5;
						continue;
					}
					case 8:
						A_1.MacOSShadow = this.ᜀ(A_0, RecordTableEnumerator.b("㑁╃⩅", num), true);
						num2 = 3;
						continue;
					case 9:
						A_1.OColor.ᜀ(this.ᜏ(A_0), true);
						num2 = 22;
						continue;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							A_1.CharSet = this.\u1712(A_0);
							num2 = 21;
							continue;
						}
						break;
					case 11:
						break;
					default:
						num2 = 16;
						continue;
					}
					A_1.Family = this.\u1713(A_0);
					num2 = 15;
					continue;
				}
				case 5:
					goto IL_0270;
				case 6:
					num2 = 4;
					continue;
				case 7:
					if (spr\u22D2.ឃ == null)
					{
						num2 = 19;
						continue;
					}
					goto IL_012E;
				case 8:
				{
					int num3;
					string localName;
					if (spr\u22D2.ឃ.TryGetValue(localName, out num3))
					{
						num2 = 6;
						continue;
					}
					goto IL_0270;
				}
				case 9:
					goto IL_0270;
				case 10:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 11;
						continue;
					}
					num2 = 23;
					continue;
				case 11:
					return;
				case 12:
					goto IL_0270;
				case 14:
					goto IL_0270;
				case 15:
					if (true)
					{
					}
					goto IL_0270;
				case 16:
					num2 = 0;
					continue;
				case 17:
					goto IL_012E;
				case 18:
					goto IL_0270;
				case 19:
					spr\u22D2.ឃ = new Dictionary<string, int>(12)
					{
						{
							RecordTableEnumerator.b("⁁", num),
							0
						},
						{
							RecordTableEnumerator.b("⭁", num),
							1
						},
						{
							RecordTableEnumerator.b("ⱁ╃⭅ⵇ", num),
							2
						},
						{
							RecordTableEnumerator.b("ぁɃ⥅♇㹉", num),
							3
						},
						{
							RecordTableEnumerator.b("ㅁ㹃", num),
							4
						},
						{
							RecordTableEnumerator.b("ㅁぃ㑅ⅇⅉ⥋", num),
							5
						},
						{
							RecordTableEnumerator.b("㝁", num),
							6
						},
						{
							RecordTableEnumerator.b("㑁⅃㑅㱇\u0b49⁋❍㝏㱑", num),
							7
						},
						{
							RecordTableEnumerator.b("ㅁⱃ❅ⱇ╉㭋", num),
							8
						},
						{
							RecordTableEnumerator.b("⅁⭃⩅❇㡉", num),
							9
						},
						{
							RecordTableEnumerator.b("⅁ⱃ❅㩇㥉⥋㩍", num),
							10
						},
						{
							RecordTableEnumerator.b("⑁╃⭅ⅇ♉㕋", num),
							11
						}
					};
					num2 = 17;
					continue;
				case 20:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0270;
				}
				case 21:
					goto IL_0270;
				case 22:
					goto IL_0270;
				case 23:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 25;
						continue;
					}
					break;
				case 24:
					goto IL_0270;
				case 25:
					num2 = 20;
					continue;
				case 26:
				{
					string text2;
					A_1.Underline = ((text2 != null) ? ((FontUnderlineType)Enum.Parse(typeof(FontUnderlineType), text2, true)) : (A_1.Underline = FontUnderlineType.Single));
					num2 = 9;
					continue;
				}
				case 27:
					goto IL_0270;
				}
				goto IL_0099;
				IL_012E:
				num2 = 8;
				continue;
				IL_0270:
				A_0.Read();
				num2 = 1;
				continue;
				IL_051D:
				num2 = 10;
				continue;
				IL_0099:
				goto IL_051D;
			}
			return;
		}
		}
	}

	// Token: 0x06004FF4 RID: 20468 RVA: 0x003163A8 File Offset: 0x003153A8
	private byte \u1713(XmlReader A_0)
	{
		int num = 11;
		byte b;
		for (;;)
		{
			IL_0043:
			if (true)
			{
			}
			b = 0;
			int num2 = 1;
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
						return b;
					case 1:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("㝀≂⥄", num)))
						{
							num2 = 2;
							continue;
						}
						return b;
					case 2:
						goto IL_0075;
					}
					goto IL_0043;
				}
				IL_0075:
				b = byte.Parse(A_0.Value);
				num2 = 0;
			}
		}
		return b;
	}

	// Token: 0x06004FF5 RID: 20469 RVA: 0x00316444 File Offset: 0x00315444
	private byte \u1712(XmlReader A_0)
	{
		int num = 8;
		byte b;
		for (;;)
		{
			b = 1;
			int num2 = 2;
			for (;;)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0075;
				}
				if (false)
				{
				}
				switch (num2)
				{
				case 0:
					return b;
				case 1:
					goto IL_0075;
				case 2:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䠽ℿ⹁", num)))
					{
						num2 = 1;
						continue;
					}
					return b;
				}
				break;
				IL_0075:
				b = byte.Parse(A_0.Value);
				num2 = 0;
			}
		}
		return b;
	}

	// Token: 0x06004FF6 RID: 20470 RVA: 0x003164E0 File Offset: 0x003154E0
	private void ᜑ(XmlReader A_0)
	{
		int num = 8;
		int num2 = 9;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!A_0.IsEmptyElement)
				{
					num2 = 4;
					continue;
				}
				return;
			case 1:
				if (A_0.LocalName != RecordTableEnumerator.b("倽㔿⽁Ƀ⭅㱇㥉", num))
				{
					num2 = 14;
					continue;
				}
				num2 = 0;
				continue;
			case 2:
				goto IL_00F4;
			case 3:
				goto IL_0060;
			case 4:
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
				A_0.Read();
				num2 = 2;
				continue;
			case 5:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 10;
					continue;
				}
				goto IL_0121;
			case 6:
				this.ᜐ(A_0);
				num2 = 13;
				continue;
			case 7:
				goto IL_0114;
			case 8:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 6;
					continue;
				}
				goto IL_00A8;
			case 10:
				num2 = 1;
				continue;
			case 11:
				goto IL_00F4;
			case 12:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 7;
					continue;
				}
				num2 = 8;
				continue;
			case 13:
				goto IL_00A8;
			case 14:
				goto IL_017B;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num2 = 5;
			continue;
			IL_00A8:
			A_0.Read();
			num2 = 11;
			continue;
			IL_00F4:
			num2 = 12;
		}
		IL_0060:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
		IL_0114:
		if (true)
		{
		}
		return;
		IL_0121:
		throw new XmlException(RecordTableEnumerator.b("欽⸿❁㱃㙅ⵇ⥉㡋⭍㑏牑⁓㝕㽗穙", num) + A_0.LocalName);
		IL_017B:
		goto IL_0121;
	}

	// Token: 0x06004FF7 RID: 20471 RVA: 0x003166AC File Offset: 0x003156AC
	private void ᜐ(XmlReader A_0)
	{
		int num = 8;
		int num2 = 11;
		int num3;
		string text;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0054;
			case 1:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("堽⼿ぁ⥃❅㱇\u0949⍋⩍㕏", num)))
				{
					num2 = 4;
					continue;
				}
				goto IL_0105;
			case 2:
				goto IL_0169;
			case 3:
				if (A_0.LocalName != RecordTableEnumerator.b("倽㔿⽁Ƀ⭅㱇", num))
				{
					num2 = 2;
					continue;
				}
				num3 = -1;
				text = null;
				num2 = 8;
				continue;
			case 4:
				text = A_0.Value;
				num2 = 5;
				continue;
			case 5:
				goto IL_00D8;
			case 6:
				num2 = 1;
				continue;
			case 7:
				num3 = Convert.ToInt32(A_0.Value);
				num2 = 6;
				continue;
			case 8:
				if (!A_0.MoveToAttribute(RecordTableEnumerator.b("倽㔿⽁Ƀ⭅㱇\u0349⡋", num)))
				{
					goto IL_00F1;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B1;
				default:
					if (false)
					{
					}
					num2 = 7;
					continue;
				}
				break;
			case 9:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					goto IL_00B1;
				}
				goto IL_0119;
			case 10:
				if (true)
				{
				}
				num2 = 3;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num2 = 9;
			continue;
			IL_00B1:
			num2 = 10;
		}
		IL_0054:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
		IL_00D8:
		this.ᜉ.InnerFormats.ᜀ(num3, text);
		return;
		IL_00F1:
		throw new XmlException(RecordTableEnumerator.b("倽㔿⽁Ƀ⭅㱇\u0349⡋湍❏㍑❓㡕罗⹙籛㡝ཟᝡ\u0a63ɥ", num));
		IL_0105:
		throw new XmlException(RecordTableEnumerator.b("堽⼿ぁ⥃❅㱇\u0949⍋⩍㕏牑⍓㝕⭗㑙筛⩝䁟ѡ\u0b63፥٧\u0e69", num));
		IL_0119:
		throw new XmlException(RecordTableEnumerator.b("欽⸿❁㱃㙅ⵇ⥉㡋⭍㑏牑⁓㝕㽗穙", num) + A_0.LocalName);
		IL_0169:
		goto IL_0119;
	}

	// Token: 0x06004FF8 RID: 20472 RVA: 0x00316894 File Offset: 0x00315894
	private OColor ᜏ(XmlReader A_0)
	{
		int num = 11;
		if (A_0 == null)
		{
			if (true)
			{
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
				throw new ArgumentNullException(RecordTableEnumerator.b("㍀♂⑄⍆ⱈ㥊", num));
			}
		}
		OColor ocolor = new OColor(ExcelColors.BlackCustom);
		this.ᜀ(A_0, ocolor);
		return ocolor;
	}

	// Token: 0x06004FF9 RID: 20473 RVA: 0x00316904 File Offset: 0x00315904
	private void ᜀ(XmlReader A_0, OColor A_1)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			double num4;
			Color color;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					int num3 = Convert.ToInt32(A_0.Value);
					A_1.SetTheme(num3, this.ᜉ, num4);
					num2 = 6;
					continue;
				}
				case 1:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䠻圽⸿㙁", num)))
					{
						num2 = 11;
						continue;
					}
					goto IL_0131;
				case 3:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("主夽∿", num)))
					{
						num2 = 8;
						continue;
					}
					goto IL_00EA;
				case 4:
					goto IL_0065;
				case 5:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䠻嘽┿⽁⅃", num)))
					{
						num2 = 0;
						continue;
					}
					return;
				case 6:
					return;
				case 7:
					goto IL_0131;
				case 8:
					goto IL_015F;
				case 9:
					goto IL_00DD;
				case 10:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("唻倽\u243f❁㱃⍅ⱇ", num)))
					{
						num2 = 9;
						continue;
					}
					color = spr\u1D39.ᜂ;
					num4 = 0.0;
					num2 = 1;
					continue;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00EA;
					default:
						if (false)
						{
						}
						num4 = XmlConvert.ToDouble(A_0.Value);
						num2 = 7;
						continue;
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 10;
				continue;
				IL_00EA:
				num2 = 5;
				continue;
				IL_0131:
				num2 = 3;
			}
			IL_0065:
			throw new ArgumentNullException(RecordTableEnumerator.b("主嬽ℿ♁⅃㑅", num));
			IL_00DD:
			if (true)
			{
			}
			ExcelColors excelColors = (ExcelColors)Convert.ToInt32(A_0.Value);
			A_1.ᜀ(excelColors, true, this.ᜉ);
			return;
			IL_015F:
			color = spr\u1D39.ᜀ(int.Parse(A_0.Value, NumberStyles.HexNumber));
			A_1.SetRGB(color, this.ᜉ, num4);
			return;
		}
		}
	}

	// Token: 0x06004FFA RID: 20474 RVA: 0x00316B28 File Offset: 0x00315B28
	internal static Color ᜀ(Color A_0, double A_1)
	{
		double num;
		double num2;
		double num3;
		for (;;)
		{
			spr\u2306.ᜀ(A_0, out num, out num2, out num3);
			int num4 = 1;
			for (;;)
			{
				switch (num4)
				{
				case 0:
					goto IL_00B3;
				case 1:
					goto IL_0034;
				case 2:
					goto IL_00B1;
				case 3:
					num2 = num2 * (1.0 - A_1) + (255.0 - 255.0 * (1.0 - A_1));
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0034;
					default:
						if (false)
						{
						}
						num4 = 2;
						continue;
					}
					break;
				case 4:
					if (true)
					{
					}
					num2 *= 1.0 + A_1;
					num4 = 0;
					continue;
				case 5:
					if (A_1 > 0.0)
					{
						num4 = 3;
						continue;
					}
					goto IL_00F2;
				}
				break;
				IL_0034:
				if (A_1 < 0.0)
				{
					num4 = 4;
					continue;
				}
				IL_00B3:
				num4 = 5;
			}
		}
		IL_00B1:
		IL_00F2:
		spr\u2306.ᜁ(num, num2, num3);
		return spr\u2306.ᜁ(num, num2, num3);
	}

	// Token: 0x06004FFB RID: 20475 RVA: 0x00316C38 File Offset: 0x00315C38
	internal static void ᜀ(Color A_0, out double A_1, out double A_2, out double A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				A_1 = 0.0;
				A_2 = 0.0;
				A_3 = 0.0;
				byte r = A_0.R;
				byte g = A_0.G;
				byte b = A_0.B;
				byte b2 = Math.Min(r, Math.Min(g, b));
				byte b3 = Math.Max(r, Math.Max(g, b));
				double num = (double)(b3 - b2);
				double num2 = (double)(b3 + b2);
				A_2 = (num2 * 255.0 + 255.0) / 510.0;
				int num3 = 14;
				for (;;)
				{
					double num4;
					double num5;
					double num6;
					switch (num3)
					{
					case 0:
						goto IL_0415;
					case 1:
						A_3 = 255.0;
						if (true)
						{
						}
						num3 = 15;
						continue;
					case 2:
						if (g == b3)
						{
							num3 = 10;
							continue;
						}
						A_1 = 170.0 + num4 - num5;
						num3 = 5;
						continue;
					case 3:
						A_1 -= 255.0;
						num3 = 0;
						continue;
					case 4:
						A_1 = num6 - num4;
						num3 = 27;
						continue;
					case 5:
						goto IL_045E;
					case 6:
						if (A_2 > 255.0)
						{
							num3 = 31;
							continue;
						}
						return;
					case 7:
						A_1 += 255.0;
						num3 = 29;
						continue;
					case 8:
						goto IL_045E;
					case 9:
						A_3 = 0.0;
						A_1 = 170.0;
						num3 = 24;
						continue;
					case 10:
						A_1 = 85.0 + num5 - num6;
						num3 = 8;
						continue;
					case 11:
						if (A_2 <= 127.0)
						{
							num3 = 21;
							continue;
						}
						A_3 = (num * 255.0 + (510.0 - num2) / 2.0) / (510.0 - num2);
						num3 = 22;
						continue;
					case 12:
						if (A_1 > 255.0)
						{
							num3 = 3;
							continue;
						}
						goto IL_0415;
					case 13:
						if (r == b3)
						{
							num3 = 4;
							continue;
						}
						num3 = 2;
						continue;
					case 14:
						if (b3 == b2)
						{
							num3 = 9;
							continue;
						}
						num3 = 11;
						continue;
					case 15:
						goto IL_0201;
					case 16:
						return;
					case 17:
						if (A_1 < 0.0)
						{
							num3 = 7;
							continue;
						}
						goto IL_0161;
					case 18:
						goto IL_018E;
					case 19:
						goto IL_0284;
					case 20:
						A_2 = 0.0;
						goto IL_02F0;
					case 21:
						A_3 = (num * 255.0 + num2 / 2.0) / num2;
						num3 = 18;
						continue;
					case 22:
						goto IL_018E;
					case 23:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02F0;
						default:
							if (false)
							{
							}
							A_3 = 0.0;
							num3 = 26;
							continue;
						}
						break;
					case 24:
						goto IL_0415;
					case 25:
						if (A_2 < 0.0)
						{
							num3 = 20;
							continue;
						}
						goto IL_0284;
					case 26:
						goto IL_025A;
					case 27:
						goto IL_045E;
					case 28:
						if (A_3 < 0.0)
						{
							num3 = 23;
							continue;
						}
						goto IL_025A;
					case 29:
						goto IL_0161;
					case 30:
						if (A_3 > 255.0)
						{
							num3 = 1;
							continue;
						}
						goto IL_0201;
					case 31:
						A_2 = 255.0;
						num3 = 16;
						continue;
					}
					break;
					IL_0161:
					num3 = 12;
					continue;
					IL_018E:
					num5 = ((double)((b3 - r) * 42) + num / 2.0) / num;
					num4 = ((double)((b3 - g) * 42) + num / 2.0) / num;
					num6 = ((double)((b3 - b) * 42) + num / 2.0) / num;
					num3 = 13;
					continue;
					IL_0201:
					num3 = 25;
					continue;
					IL_025A:
					num3 = 30;
					continue;
					IL_0284:
					num3 = 6;
					continue;
					IL_02F0:
					num3 = 19;
					continue;
					IL_0415:
					num3 = 28;
					continue;
					IL_045E:
					num3 = 17;
				}
			}
			return;
		}
	}

	// Token: 0x06004FFC RID: 20476 RVA: 0x0031711C File Offset: 0x0031611C
	internal static Color ᜁ(double A_0, double A_1, double A_2)
	{
		switch (0)
		{
		default:
		{
			int num;
			int num2;
			int num3;
			for (;;)
			{
				num = 0;
				num2 = 0;
				num3 = 0;
				int num4 = 23;
				for (;;)
				{
					double num5;
					switch (num4)
					{
					case 0:
						goto IL_01C5;
					case 1:
						num5 = (A_1 * (255.0 + A_2) + 127.0) / 255.0;
						num4 = 0;
						continue;
					case 2:
						goto IL_0271;
					case 3:
						goto IL_02B8;
					case 4:
						goto IL_00AE;
					case 5:
						if (num2 < 0)
						{
							num4 = 17;
							continue;
						}
						goto IL_00D6;
					case 6:
						if (num2 > 255)
						{
							num4 = 22;
							continue;
						}
						goto IL_0271;
					case 7:
						if (A_1 <= 127.0)
						{
							num4 = 1;
							continue;
						}
						num5 = A_1 + A_2 - (A_1 * A_2 + 127.0) / 255.0;
						num4 = 18;
						continue;
					case 8:
						num3 = (int)(A_1 * 255.0 / 255.0);
						num = num3;
						num2 = num3;
						num4 = 15;
						continue;
					case 9:
						num3 = 255;
						num4 = 16;
						continue;
					case 10:
						if (true)
						{
						}
						num2 = 255;
						num4 = 13;
						continue;
					case 11:
						if (num2 > 255)
						{
							num4 = 10;
							continue;
						}
						goto IL_0179;
					case 12:
						goto IL_01A1;
					case 13:
						goto IL_0179;
					case 14:
						if (num < 0)
						{
							num4 = 24;
							continue;
						}
						goto IL_01A1;
					case 15:
						goto IL_02B8;
					case 16:
						goto IL_02B3;
					case 17:
						num2 = 0;
						num4 = 20;
						continue;
					case 18:
						goto IL_01C5;
					case 19:
						if (num3 < 0)
						{
							num4 = 21;
							continue;
						}
						goto IL_00AE;
					case 20:
						goto IL_00D6;
					case 21:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008E;
						default:
							if (false)
							{
							}
							num3 = 0;
							num4 = 4;
							continue;
						}
						break;
					case 22:
						num = 255;
						num4 = 2;
						continue;
					case 23:
						goto IL_008E;
					case 24:
						num = 0;
						num4 = 12;
						continue;
					case 25:
						if (num3 > 255)
						{
							num4 = 9;
							continue;
						}
						goto IL_0398;
					}
					break;
					IL_008E:
					if (A_2 == 0.0)
					{
						num4 = 8;
						continue;
					}
					num4 = 7;
					continue;
					IL_00AE:
					num4 = 6;
					continue;
					IL_00D6:
					num4 = 19;
					continue;
					IL_0179:
					num4 = 25;
					continue;
					IL_01A1:
					num4 = 5;
					continue;
					IL_01C5:
					double num6 = 2.0 * A_1 - num5;
					num = (int)((spr\u2306.ᜀ(num6, num5, A_0 + 85.0) * 255.0 + 127.0) / 255.0);
					num2 = (int)((spr\u2306.ᜀ(num6, num5, A_0) * 255.0 + 127.0) / 255.0);
					num3 = (int)((spr\u2306.ᜀ(num6, num5, A_0 - 85.0) * 255.0 + 127.0) / 255.0);
					num4 = 3;
					continue;
					IL_0271:
					num4 = 11;
					continue;
					IL_02B8:
					num4 = 14;
				}
			}
			IL_02B3:
			IL_0398:
			return Color.FromArgb(0, (int)((byte)num), (int)((byte)num2), (int)((byte)num3));
		}
		}
	}

	// Token: 0x06004FFD RID: 20477 RVA: 0x003174D0 File Offset: 0x003164D0
	internal static double ᜀ(double A_0, double A_1, double A_2)
	{
		int num = 14;
		double num2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_2 < 127.0)
				{
					num = 10;
					continue;
				}
				num = 1;
				continue;
			case 1:
				if (A_2 < 170.0)
				{
					if (true)
					{
					}
					num = 12;
					continue;
				}
				num2 = A_0;
				num = 6;
				continue;
			case 2:
				goto IL_0157;
			case 3:
				return num2;
			case 4:
				goto IL_00B9;
			case 5:
				return num2;
			case 6:
				return num2;
			case 7:
				if (A_2 < 42.0)
				{
					num = 13;
					continue;
				}
				num = 0;
				continue;
			case 8:
				A_2 -= 255.0;
				num = 2;
				continue;
			case 9:
				A_2 += 255.0;
				num = 4;
				continue;
			case 10:
				num2 = A_1;
				num = 11;
				continue;
			case 11:
				return num2;
			case 12:
				num2 = A_0 + ((A_1 - A_0) * (170.0 - A_2) + 21.0) / 42.0;
				num = 5;
				continue;
			case 13:
				num2 = A_0 + ((A_1 - A_0) * A_2 + 21.0) / 42.0;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 3;
					continue;
				}
				break;
			case 15:
				if (A_2 > 255.0)
				{
					num = 8;
					continue;
				}
				goto IL_0157;
			}
			if (A_2 < 0.0)
			{
				num = 9;
				continue;
			}
			IL_00B9:
			num = 15;
			continue;
			IL_0157:
			num = 7;
		}
		return num2;
	}

	// Token: 0x06004FFE RID: 20478 RVA: 0x003176C8 File Offset: 0x003166C8
	private bool ᜀ(XmlReader A_0, string A_1, bool A_2)
	{
		bool flag;
		for (;;)
		{
			for (;;)
			{
				if (true)
				{
				}
				flag = A_2;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						flag = XmlConvert.ToBoolean(A_0.Value);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 1:
						if (A_0.MoveToAttribute(A_1))
						{
							num = 0;
							continue;
						}
						return flag;
					case 2:
						return flag;
					}
					break;
				}
			}
		}
		return flag;
	}

	// Token: 0x06004FFF RID: 20479 RVA: 0x0031774C File Offset: 0x0031674C
	private string ᜁ(XmlReader A_0, string A_1)
	{
		string text;
		for (;;)
		{
			for (;;)
			{
				text = null;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						text = A_0.Value;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num = 1;
							continue;
						}
						break;
					case 1:
						return text;
					case 2:
						if (A_0.MoveToAttribute(A_1))
						{
							num = 0;
							continue;
						}
						return text;
					}
					break;
				}
			}
		}
		return text;
	}

	// Token: 0x06005000 RID: 20480 RVA: 0x003177CC File Offset: 0x003167CC
	private List<XlsFill> ᜎ(XmlReader A_0)
	{
		int num = 9;
		int num2 = 0;
		List<XlsFill> list;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				A_0.Read();
				num2 = 12;
				continue;
			case 2:
			{
				XlsFill xlsFill = this.ᜁ(A_0, true);
				list.Add(xlsFill);
				num2 = 11;
				continue;
			}
			case 3:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 10;
					continue;
				}
				num2 = 8;
				continue;
			case 4:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 9;
					continue;
				}
				return list;
			case 5:
				if (A_0.LocalName == RecordTableEnumerator.b("夾⡀⽂⥄㑆", num))
				{
					num2 = 1;
					continue;
				}
				return list;
			case 6:
				goto IL_00EB;
			case 7:
				goto IL_0062;
			case 8:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 2;
					continue;
				}
				goto IL_0129;
			case 9:
				num2 = 5;
				continue;
			case 10:
				goto IL_010B;
			case 11:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					goto IL_0129;
				}
				break;
			case 12:
				goto IL_00EB;
			}
			IL_0057:
			if (A_0 == null)
			{
				num2 = 7;
				continue;
			}
			list = new List<XlsFill>();
			num2 = 4;
			continue;
			goto IL_0057;
			IL_00EB:
			num2 = 3;
			continue;
			IL_0129:
			A_0.Read();
			num2 = 6;
		}
		IL_0062:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴾⑀≂⅄≆㭈", num));
		IL_010B:
		if (true)
		{
		}
		return list;
	}

	// Token: 0x06005001 RID: 20481 RVA: 0x00317960 File Offset: 0x00316960
	private XlsFill ᜁ(XmlReader A_0, bool A_1)
	{
		int num = 3;
		int num2 = 3;
		XlsFill xlsFill;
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
					goto IL_0096;
				}
				break;
			case 1:
				goto IL_0100;
			case 2:
				num2 = 10;
				continue;
			case 4:
				num2 = 6;
				continue;
			case 5:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("常䤺尼嬾⡀♂⭄㍆\u0f48≊⅌⍎", num)))
				{
					num2 = 4;
					continue;
				}
				xlsFill = this.ᜍ(A_0);
				num2 = 7;
				continue;
			}
			case 6:
				goto IL_013C;
			case 7:
				goto IL_0118;
			case 8:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_013E;
			}
			case 9:
				num2 = 5;
				continue;
			case 10:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("䤸娺䤼䬾⑀ㅂ⭄ņ⁈❊⅌", num)))
				{
					num2 = 9;
					continue;
				}
				xlsFill = this.ᜀ(A_0, A_1);
				if (true)
				{
				}
				num2 = 0;
				continue;
			}
			case 11:
				if (A_0.LocalName != RecordTableEnumerator.b("弸刺儼匾", num))
				{
					num2 = 1;
					continue;
				}
				A_0.Read();
				xlsFill = null;
				num2 = 8;
				continue;
			case 12:
				goto IL_0062;
			}
			IL_004D:
			if (A_0 == null)
			{
				num2 = 12;
				continue;
			}
			num2 = 11;
			continue;
			goto IL_004D;
		}
		IL_0062:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
		IL_0096:
		if (false)
		{
		}
		return xlsFill;
		IL_0100:
		throw new XmlException(RecordTableEnumerator.b("游䤺刼儾♀捂ㅄ♆⹈歊⍌⹎㱐㙒畔", num) + A_0.LocalName);
		IL_0118:
		return xlsFill;
		IL_013C:
		IL_013E:
		throw new ArgumentException(RecordTableEnumerator.b("永唺堼䜾ㅀ♂♄㍆ⱈ⽊浌㭎ぐ㑒畔睖", num) + A_0.LocalName);
	}

	// Token: 0x06005002 RID: 20482 RVA: 0x00317B4C File Offset: 0x00316B4C
	private XlsFill ᜍ(XmlReader A_0)
	{
		int num = 0;
		XlsFill xlsFill;
		for (;;)
		{
			IL_0009:
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0.LocalName != RecordTableEnumerator.b("儵䨷嬹堻圽┿ⱁぃEⅇ♉⁋", num))
					{
						num2 = 4;
						continue;
					}
					xlsFill = null;
					num2 = 6;
					continue;
				case 1:
					num2 = 8;
					continue;
				case 2:
					goto IL_014E;
				case 3:
					goto IL_011D;
				case 4:
					goto IL_0108;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 6:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䈵䄷䨹夻", num)))
					{
						num2 = 1;
						continue;
					}
					goto IL_010A;
				case 7:
					goto IL_0068;
				case 8:
					if (A_0.Value == RecordTableEnumerator.b("䘵夷丹吻", num))
					{
						num2 = 9;
						continue;
					}
					goto IL_010A;
				case 9:
					xlsFill = this.ᜌ(A_0);
					num2 = 2;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 7;
					continue;
				}
				num2 = 0;
				continue;
				IL_010A:
				xlsFill = this.ᜊ(A_0);
				num2 = 3;
			}
		}
		IL_0068:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷嬹堻嬽㈿", num));
		IL_0108:
		throw new XmlException(RecordTableEnumerator.b("挵嘷弹䐻丽┿⅁ぃ⍅ⱇ橉㡋⽍㝏牑", num) + A_0.LocalName);
		IL_011D:
		IL_014E:
		A_0.Skip();
		return xlsFill;
	}

	// Token: 0x06005003 RID: 20483 RVA: 0x00317CD0 File Offset: 0x00316CD0
	private XlsFill ᜌ(XmlReader A_0)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			XlsFill xlsFill;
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
				int num2 = 33;
				for (;;)
				{
					double num3;
					double num4;
					double num5;
					double num6;
					switch (num2)
					{
					case 0:
						if (num3 == 1.0)
						{
							num2 = 5;
							continue;
						}
						goto IL_01E7;
					case 1:
						num2 = 8;
						continue;
					case 2:
						xlsFill.GradientStyle = GradientStyleType.From_Corner;
						xlsFill.GradientVariant = GradientVariantsType.ShadingVariants2;
						num2 = 20;
						continue;
					case 3:
						goto IL_00F6;
					case 4:
						xlsFill.GradientStyle = GradientStyleType.From_Corner;
						xlsFill.GradientVariant = GradientVariantsType.ShadingVariants1;
						num2 = 11;
						continue;
					case 5:
						num2 = 14;
						continue;
					case 6:
						num2 = 34;
						continue;
					case 7:
						num2 = 29;
						continue;
					case 8:
						if (num4 == 0.5)
						{
							num2 = 28;
							continue;
						}
						goto IL_0327;
					case 9:
						if (num5 == 0.5)
						{
							num2 = 13;
							continue;
						}
						goto IL_0327;
					case 10:
						if (double.IsNaN(num6))
						{
							num2 = 4;
							continue;
						}
						goto IL_04CA;
					case 11:
						goto IL_02B9;
					case 12:
						num2 = 24;
						continue;
					case 13:
						num2 = 25;
						continue;
					case 14:
						if (num4 == 1.0)
						{
							num2 = 27;
							continue;
						}
						goto IL_01E7;
					case 15:
						if (num3 == 0.5)
						{
							num2 = 1;
							continue;
						}
						goto IL_0327;
					case 16:
						xlsFill.GradientStyle = GradientStyleType.From_Center;
						xlsFill.GradientVariant = GradientVariantsType.ShadingVariants1;
						num2 = 31;
						continue;
					case 17:
						num2 = 36;
						continue;
					case 18:
						if (double.IsNaN(num3))
						{
							num2 = 7;
							continue;
						}
						goto IL_04CA;
					case 19:
						xlsFill.GradientStyle = GradientStyleType.From_Corner;
						xlsFill.GradientVariant = GradientVariantsType.ShadingVariants4;
						num2 = 26;
						continue;
					case 20:
						goto IL_03BE;
					case 21:
						if (num5 == 1.0)
						{
							num2 = 17;
							continue;
						}
						goto IL_037C;
					case 22:
						if (num6 == 1.0)
						{
							num2 = 19;
							continue;
						}
						goto IL_03ED;
					case 23:
						num2 = 32;
						continue;
					case 24:
						if (num5 == 1.0)
						{
							num2 = 38;
							continue;
						}
						goto IL_03ED;
					case 25:
						if (true)
						{
						}
						if (num6 == 0.5)
						{
							num2 = 16;
							continue;
						}
						goto IL_0327;
					case 26:
						goto IL_0253;
					case 27:
						xlsFill.GradientStyle = GradientStyleType.From_Corner;
						xlsFill.GradientVariant = GradientVariantsType.ShadingVariants3;
						num2 = 30;
						continue;
					case 28:
						num2 = 9;
						continue;
					case 29:
						if (double.IsNaN(num4))
						{
							num2 = 23;
							continue;
						}
						goto IL_04CA;
					case 30:
						goto IL_0433;
					case 31:
						goto IL_0272;
					case 32:
						if (double.IsNaN(num5))
						{
							num2 = 37;
							continue;
						}
						goto IL_04CA;
					case 34:
						if (num4 == 1.0)
						{
							num2 = 12;
							continue;
						}
						goto IL_03ED;
					case 35:
						if (num3 == 1.0)
						{
							num2 = 6;
							continue;
						}
						goto IL_03ED;
					case 36:
						if (num6 == 1.0)
						{
							num2 = 2;
							continue;
						}
						goto IL_037C;
					case 37:
						num2 = 10;
						continue;
					case 38:
						num2 = 22;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 3;
						continue;
					}
					xlsFill = new XlsFill();
					xlsFill.FillType = ShapeFillType.Gradient;
					num3 = this.ᜀ(A_0, RecordTableEnumerator.b("㉅❇㩉", num));
					num4 = this.ᜀ(A_0, RecordTableEnumerator.b("⑅❇㹉㡋⅍㵏", num));
					num5 = this.ᜀ(A_0, RecordTableEnumerator.b("⩅ⵇⱉ㡋", num));
					num6 = this.ᜀ(A_0, RecordTableEnumerator.b("㑅ⅇⵉ\u244b㩍", num));
					num2 = 15;
					continue;
					IL_01E7:
					num2 = 21;
					continue;
					IL_0327:
					num2 = 35;
					continue;
					IL_037C:
					num2 = 18;
					continue;
					IL_03ED:
					num2 = 0;
				}
				IL_00F6:
				throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⭉⡋⭍≏", num));
				IL_0272:
				IL_02B9:
				IL_03BE:
				IL_0433:
				break;
			}
			}
			IL_0253:
			IL_04CA:
			A_0.Read();
			List<OColor> list = this.ᜋ(A_0);
			xlsFill.PatternColorObject.ᜀ(list[0], true);
			xlsFill.OColor.ᜀ(list[1], true);
			return xlsFill;
		}
		}
	}

	// Token: 0x06005004 RID: 20484 RVA: 0x003181E0 File Offset: 0x003171E0
	private List<OColor> ᜋ(XmlReader A_0)
	{
		int num = 19;
		if (true)
		{
		}
		List<OColor> list;
		for (;;)
		{
			list = new List<OColor>();
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00D8;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E3;
					default:
						if (false)
						{
						}
						A_0.Read();
						list.Add(this.ᜏ(A_0));
						A_0.Skip();
						num2 = 4;
						continue;
					}
					break;
				case 2:
					goto IL_00D8;
				case 3:
					goto IL_00E3;
				case 4:
					goto IL_0052;
				case 5:
					if (A_0.LocalName == RecordTableEnumerator.b("㩈㽊≌㽎", num))
					{
						num2 = 1;
						continue;
					}
					goto IL_0052;
				case 6:
					return list;
				}
				break;
				IL_0052:
				A_0.Skip();
				num2 = 2;
				continue;
				IL_00E3:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 6;
					continue;
				}
				num2 = 5;
				continue;
				IL_00D8:
				num2 = 3;
			}
		}
		return list;
	}

	// Token: 0x06005005 RID: 20485 RVA: 0x003182E8 File Offset: 0x003172E8
	private XlsFill ᜊ(XmlReader A_0)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 16;
			XlsFill xlsFill;
			for (;;)
			{
				double num4;
				int num3;
				int num5;
				List<OColor> list;
				switch (num2)
				{
				case 0:
					num2 = 23;
					continue;
				case 1:
					num2 = 4;
					continue;
				case 2:
					num2 = 7;
					continue;
				case 3:
					goto IL_01B8;
				case 4:
					num3 = (int)num4;
					goto IL_0288;
				case 5:
					num2 = 12;
					continue;
				case 6:
					num2 = 24;
					continue;
				case 7:
					if (num5 != 45)
					{
						num2 = 9;
						continue;
					}
					xlsFill.GradientStyle = GradientStyleType.Diagonl_Up;
					num2 = 11;
					continue;
				case 8:
					goto IL_00FF;
				case 9:
					num2 = 3;
					continue;
				case 10:
					if (num5 != 90)
					{
						num2 = 0;
						continue;
					}
					xlsFill.GradientStyle = GradientStyleType.Horizontal;
					num2 = 15;
					continue;
				case 11:
					return xlsFill;
				case 12:
					goto IL_0196;
				case 13:
					return xlsFill;
				case 14:
					if (true)
					{
					}
					goto IL_0259;
				case 15:
					goto IL_00B1;
				case 17:
					num3 = 0;
					goto IL_0288;
				case 18:
					if (!double.IsNaN(num4))
					{
						num2 = 1;
						continue;
					}
					num2 = 17;
					continue;
				case 19:
					return xlsFill;
				case 20:
					if (list.Count == 3)
					{
						num2 = 14;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0259;
					}
					if (false)
					{
					}
					this.ᜀ(xlsFill, num4);
					num2 = 13;
					continue;
				case 21:
					goto IL_0099;
				case 22:
					if (num5 <= 45)
					{
						num2 = 6;
						continue;
					}
					num2 = 10;
					continue;
				case 23:
					if (num5 != 135)
					{
						num2 = 5;
						continue;
					}
					xlsFill.GradientStyle = GradientStyleType.Diagonl_Down;
					num2 = 8;
					continue;
				case 24:
					if (num5 != 0)
					{
						num2 = 2;
						continue;
					}
					xlsFill.GradientStyle = GradientStyleType.Vertical;
					num2 = 19;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 21;
					continue;
				}
				xlsFill = new XlsFill();
				xlsFill.FillType = ShapeFillType.Gradient;
				num4 = this.ᜀ(A_0, RecordTableEnumerator.b("♁⅃ⅅ㩇⽉⥋", num));
				A_0.Read();
				list = this.ᜋ(A_0);
				xlsFill.PatternColorObject.ᜀ(list[0], true);
				xlsFill.OColor.ᜀ(list[1], true);
				num2 = 20;
				continue;
				IL_0259:
				xlsFill.GradientVariant = GradientVariantsType.ShadingVariants3;
				num2 = 18;
				continue;
				IL_0288:
				int num6 = num3;
				num5 = num6;
				num2 = 22;
			}
			IL_0099:
			throw new ArgumentNullException(RecordTableEnumerator.b("ぁ⅃❅ⱇ⽉㹋", num));
			IL_00B1:
			IL_00FF:
			return xlsFill;
			IL_0196:
			IL_0198:
			throw new ArgumentException(RecordTableEnumerator.b("ᝁ⩃㕅㵇㩉㱋⅍≏♑ㅓ㉕硗㹙㥛㥝\u125fݡţ䙥ṧ୩k\u1b6dᕯ", num));
			IL_01B8:
			goto IL_0198;
		}
		}
	}

	// Token: 0x06005006 RID: 20486 RVA: 0x0031860C File Offset: 0x0031760C
	private void ᜀ(XlsFill A_0, double A_1)
	{
		int num = 6;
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
			int num2 = 16;
			for (;;)
			{
				int num3;
				int num4;
				switch (num2)
				{
				case 0:
					if (num3 != 90)
					{
						num2 = 1;
						continue;
					}
					goto IL_0280;
				case 1:
					num2 = 5;
					continue;
				case 2:
					num2 = 13;
					continue;
				case 3:
					if (num3 != 0)
					{
						num2 = 20;
						continue;
					}
					goto IL_0218;
				case 4:
					if (num3 != 180)
					{
						num2 = 10;
						continue;
					}
					goto IL_0152;
				case 5:
					if (num3 != 135)
					{
						num2 = 27;
						continue;
					}
					goto IL_01C4;
				case 6:
					goto IL_0103;
				case 7:
					if (num3 != 45)
					{
						num2 = 9;
						continue;
					}
					goto IL_02AF;
				case 8:
					num2 = 23;
					continue;
				case 9:
					num2 = 14;
					continue;
				case 10:
					num2 = 19;
					continue;
				case 11:
					if (num3 != 270)
					{
						num2 = 8;
						continue;
					}
					goto IL_02BE;
				case 12:
					num2 = 29;
					continue;
				case 13:
					if (num3 <= 45)
					{
						num2 = 26;
						continue;
					}
					num2 = 0;
					continue;
				case 14:
					goto IL_00D3;
				case 15:
					num4 = 0;
					goto IL_0227;
				case 17:
					num4 = (int)A_1;
					goto IL_0227;
				case 18:
					num2 = 4;
					continue;
				case 19:
					if (num3 != 225)
					{
						if (true)
						{
						}
						num2 = 21;
						continue;
					}
					goto IL_0187;
				case 20:
					num2 = 7;
					continue;
				case 21:
					num2 = 6;
					continue;
				case 22:
					if (num3 <= 225)
					{
						num2 = 18;
						continue;
					}
					num2 = 11;
					continue;
				case 23:
					if (num3 != 315)
					{
						num2 = 12;
						continue;
					}
					goto IL_02CD;
				case 24:
					num2 = 17;
					continue;
				case 25:
					goto IL_014D;
				case 26:
					num2 = 3;
					continue;
				case 27:
					num2 = 25;
					continue;
				case 28:
					if (num3 <= 135)
					{
						num2 = 2;
						continue;
					}
					num2 = 22;
					continue;
				case 29:
					goto IL_02E7;
				}
				if (!double.IsNaN(A_1))
				{
					num2 = 24;
					continue;
				}
				num2 = 15;
				continue;
				IL_0227:
				int num5 = num4;
				num3 = num5;
				num2 = 28;
			}
			IL_00D3:
			IL_014D:
			break;
			IL_0152:
			A_0.GradientStyle = GradientStyleType.Vertical;
			A_0.GradientVariant = GradientVariantsType.ShadingVariants2;
			return;
			IL_0187:
			A_0.GradientStyle = GradientStyleType.Diagonl_Up;
			A_0.GradientVariant = GradientVariantsType.ShadingVariants2;
			return;
			IL_01C4:
			A_0.GradientStyle = GradientStyleType.Diagonl_Down;
			A_0.GradientVariant = GradientVariantsType.ShadingVariants1;
			return;
			IL_0218:
			A_0.GradientStyle = GradientStyleType.Vertical;
			A_0.GradientVariant = GradientVariantsType.ShadingVariants1;
			return;
			IL_0280:
			A_0.GradientStyle = GradientStyleType.Horizontal;
			A_0.GradientVariant = GradientVariantsType.ShadingVariants1;
			return;
			IL_02AF:
			A_0.GradientStyle = GradientStyleType.Diagonl_Up;
			A_0.GradientVariant = GradientVariantsType.ShadingVariants1;
			return;
			IL_02BE:
			A_0.GradientStyle = GradientStyleType.Horizontal;
			A_0.GradientVariant = GradientVariantsType.ShadingVariants2;
			return;
			IL_02CD:
			A_0.GradientStyle = GradientStyleType.Diagonl_Down;
			A_0.GradientVariant = GradientVariantsType.ShadingVariants2;
			return;
			IL_02E7:
			break;
		}
		}
		IL_0103:
		throw new ArgumentException(RecordTableEnumerator.b("椻倽㌿㝁㑃㙅❇㡉㡋⭍㑏牑こ㍕㽗⡙㥛㭝䁟ᑡգ\u0a65ᵧཀྵ", num));
	}

	// Token: 0x06005007 RID: 20487 RVA: 0x00318958 File Offset: 0x00317958
	private double ᜀ(XmlReader A_0, string A_1)
	{
		if (A_0.MoveToAttribute(A_1))
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0009;
			}
			if (false)
			{
			}
			return XmlConvert.ToDouble(A_0.Value);
		}
		IL_0009:
		if (true)
		{
		}
		return double.NaN;
	}

	// Token: 0x06005008 RID: 20488 RVA: 0x003189B4 File Offset: 0x003179B4
	private XlsFill ᜀ(XmlReader A_0, bool A_1)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 6;
			XlsFill xlsFill;
			for (;;)
			{
				OColor ocolor;
				OColor ocolor2;
				switch (num2)
				{
				case 0:
					if (xlsFill.Pattern != ExcelPatternType.Solid)
					{
						num2 = 2;
						continue;
					}
					goto IL_033F;
				case 1:
					xlsFill.PatternColorObject.ᜀ(ocolor, true);
					num2 = 4;
					continue;
				case 2:
					goto IL_0368;
				case 3:
					goto IL_033F;
				case 4:
					goto IL_01E6;
				case 5:
					goto IL_01AA;
				case 7:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("堹嬻紽⼿⹁⭃㑅", num)))
					{
						num2 = 13;
						continue;
					}
					ocolor = new OColor(ExcelColors.BlackCustom);
					this.ᜀ(A_0, ocolor);
					num2 = 22;
					continue;
				}
				case 8:
					if (ocolor != null)
					{
						num2 = 1;
						continue;
					}
					xlsFill.PatternColorObject.SetKnownColor(ExcelColors.BlackCustom);
					num2 = 30;
					continue;
				case 9:
					xlsFill.Pattern = spr\u2306.ᜋ(A_0.Value);
					num2 = 23;
					continue;
				case 10:
					A_0.Read();
					num2 = 5;
					continue;
				case 11:
					if (A_1)
					{
						num2 = 26;
						continue;
					}
					goto IL_033F;
				case 12:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 25;
						continue;
					}
					goto IL_01EB;
				}
				case 13:
					num2 = 24;
					continue;
				case 14:
					goto IL_0457;
				case 15:
					num2 = 16;
					continue;
				case 16:
					goto IL_01EB;
				case 17:
					if (A_0.LocalName != RecordTableEnumerator.b("䨹崻䨽㐿❁㙃⡅\u0e47⍉⁋≍", num))
					{
						num2 = 32;
						continue;
					}
					xlsFill = new XlsFill();
					num2 = 33;
					continue;
				case 18:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 34;
						continue;
					}
					goto IL_01EB;
				case 19:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 20;
						continue;
					}
					num2 = 18;
					continue;
				case 20:
					num2 = 36;
					continue;
				case 21:
					goto IL_0104;
				case 22:
					goto IL_01EB;
				case 23:
					goto IL_012E;
				case 24:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("尹嬻紽⼿⹁⭃㑅", num)))
					{
						num2 = 15;
						continue;
					}
					ocolor2 = new OColor((ExcelColors)65);
					this.ᜀ(A_0, ocolor2);
					num2 = 28;
					continue;
				}
				case 25:
					num2 = 7;
					continue;
				case 26:
					num2 = 0;
					continue;
				case 27:
					goto IL_0104;
				case 28:
					goto IL_01EB;
				case 29:
					goto IL_0457;
				case 30:
					goto IL_0260;
				case 31:
					goto IL_00D6;
				case 32:
					goto IL_044A;
				case 33:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䨹崻䨽㐿❁㙃⡅᱇㍉㱋⭍", num)))
					{
						num2 = 9;
						continue;
					}
					goto IL_012E;
				case 34:
					num2 = 12;
					continue;
				case 35:
					if (ocolor2 != null)
					{
						num2 = 37;
						continue;
					}
					xlsFill.OColor.SetKnownColor((ExcelColors)65);
					num2 = 29;
					continue;
				case 36:
					if (A_0.LocalName == RecordTableEnumerator.b("䨹崻䨽㐿❁㙃⡅\u0e47⍉⁋≍", num))
					{
						num2 = 10;
						continue;
					}
					goto IL_01AA;
				case 37:
					xlsFill.OColor.ᜀ(ocolor2, true);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0368;
					default:
						if (false)
						{
						}
						num2 = 14;
						continue;
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 31;
					continue;
				}
				num2 = 17;
				continue;
				IL_0104:
				num2 = 19;
				continue;
				IL_012E:
				A_0.Read();
				ocolor = null;
				ocolor2 = null;
				num2 = 21;
				continue;
				IL_01AA:
				num2 = 11;
				continue;
				IL_01EB:
				A_0.Read();
				num2 = 27;
				continue;
				IL_033F:
				num2 = 35;
				continue;
				IL_0368:
				OColor ocolor3 = ocolor2;
				ocolor2 = ocolor;
				ocolor = ocolor3;
				num2 = 3;
				continue;
				IL_0457:
				num2 = 8;
			}
			IL_00D6:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻弽\u243f❁㙃", num));
			IL_01E6:
			IL_0260:
			return xlsFill;
			IL_044A:
			if (true)
			{
			}
			throw new XmlException(RecordTableEnumerator.b("漹刻嬽㠿㉁⅃╅㱇⽉⡋湍\u244f㍑㍓癕", num) + A_0.LocalName);
		}
		}
	}

	// Token: 0x06005009 RID: 20489 RVA: 0x00318E7C File Offset: 0x00317E7C
	private static ExcelPatternType ᜋ(string A_0)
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
		return (ExcelPatternType)((XLSXPattern)Enum.Parse(typeof(XLSXPattern), A_0, true));
	}

	// Token: 0x0600500A RID: 20490 RVA: 0x00318ED0 File Offset: 0x00317ED0
	private List<XlsBordersCollection> ᜉ(XmlReader A_0)
	{
		int num = 9;
		int num2 = 4;
		List<XlsBordersCollection> list;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 5;
				continue;
			case 1:
				num2 = 14;
				continue;
			case 2:
				goto IL_01B1;
			case 3:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 1;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return list;
				default:
					if (false)
					{
					}
					A_0.Read();
					num2 = 8;
					continue;
				}
				break;
			case 5:
				if (A_0.LocalName != RecordTableEnumerator.b("崾⹀ㅂ⅄≆㭈㡊", num))
				{
					num2 = 2;
					continue;
				}
				A_0.Read();
				num2 = 10;
				continue;
			case 6:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 9;
					continue;
				}
				num2 = 3;
				continue;
			case 7:
			{
				XlsBordersCollection xlsBordersCollection = this.ᜈ(A_0);
				list.Add(xlsBordersCollection);
				num2 = 13;
				continue;
			}
			case 8:
				goto IL_0132;
			case 9:
				goto IL_0155;
			case 10:
				goto IL_0132;
			case 11:
				goto IL_0060;
			case 12:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 0;
					continue;
				}
				goto IL_01EC;
			case 13:
				goto IL_0132;
			case 14:
				if (A_0.LocalName == RecordTableEnumerator.b("崾⹀ㅂ⅄≆㭈", num))
				{
					num2 = 7;
					continue;
				}
				goto IL_0113;
			}
			if (A_0 == null)
			{
				num2 = 11;
				continue;
			}
			list = new List<XlsBordersCollection>();
			num2 = 12;
			continue;
			IL_0132:
			num2 = 6;
		}
		IL_0060:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴾⑀≂⅄≆㭈", num));
		IL_0113:
		throw new XmlException(RecordTableEnumerator.b("樾⽀♂㵄㝆ⱈ⡊㥌⩎㕐獒ⵔ㩖㕘筚⥜㹞٠䍢", num) + A_0.LocalName);
		IL_0155:
		if (true)
		{
		}
		return list;
		IL_01B1:
		IL_01EC:
		throw new XmlException(RecordTableEnumerator.b("樾⽀♂㵄㝆ⱈ⡊㥌⩎㕐獒ⵔ㩖㕘筚⥜㹞٠䍢", num) + A_0.LocalName);
	}

	// Token: 0x0600500B RID: 20491 RVA: 0x003190EC File Offset: 0x003180EC
	private XlsBordersCollection ᜈ(XmlReader A_0)
	{
		int num = 1;
		XlsBordersCollection xlsBordersCollection;
		for (;;)
		{
			IL_0009:
			switch (0)
			{
			default:
			{
				int num2 = 20;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_012A;
					case 1:
						goto IL_01B2;
					case 2:
						goto IL_0264;
					case 3:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 18;
							continue;
						}
						goto IL_012A;
					case 4:
						num2 = 7;
						continue;
					case 5:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("匶倸娺娼倾⽀≂⥄ቆ㥈", num)))
						{
							num2 = 9;
							continue;
						}
						goto IL_0269;
					case 6:
						if (A_0.IsEmptyElement)
						{
							num2 = 23;
							continue;
						}
						A_0.Read();
						num2 = 24;
						continue;
					case 7:
					{
						if (A_0.LocalName != RecordTableEnumerator.b("唶嘸䤺夼娾㍀", num))
						{
							num2 = 19;
							continue;
						}
						xlsBordersCollection = new XlsBordersCollection(this.ᜉ.AppImplementation, this.ᜉ, true);
						bool flag = false;
						bool flag2 = false;
						num2 = 5;
						continue;
					}
					case 8:
					{
						XLSXBorderIndex xlsxborderIndex;
						if (xlsxborderIndex == XLSXBorderIndex.diagonal)
						{
							num2 = 22;
							continue;
						}
						BordersLineType bordersLineType = (BordersLineType)xlsxborderIndex;
						sprᡦ sprᡦ;
						xlsBordersCollection.ᜀ(bordersLineType, sprᡦ);
						num2 = 0;
						continue;
					}
					case 9:
					{
						bool flag = XmlConvert.ToBoolean(A_0.Value);
						num2 = 15;
						continue;
					}
					case 10:
					{
						bool flag2 = XmlConvert.ToBoolean(A_0.Value);
						num2 = 1;
						continue;
					}
					case 11:
						goto IL_00BF;
					case 12:
						goto IL_0106;
					case 13:
						A_0.Read();
						num2 = 2;
						continue;
					case 14:
						goto IL_018B;
					case 15:
						goto IL_0269;
					case 16:
						goto IL_012A;
					case 17:
						if (A_0.NodeType == XmlNodeType.EndElement)
						{
							num2 = 13;
							continue;
						}
						num2 = 3;
						continue;
					case 18:
					{
						XLSXBorderIndex xlsxborderIndex;
						sprᡦ sprᡦ = this.ᜀ(A_0, out xlsxborderIndex);
						num2 = 8;
						continue;
					}
					case 19:
						goto IL_02E6;
					case 21:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("匶倸娺娼倾⽀≂⥄\u0346♈㱊⍌", num)))
						{
							num2 = 10;
							continue;
						}
						goto IL_01B2;
					case 22:
					{
						sprᡦ sprᡦ;
						sprᡦ sprᡦ2 = (sprᡦ)sprᡦ.ᜄ();
						bool flag;
						sprᡦ.ᜀ(flag);
						bool flag2;
						sprᡦ2.ᜀ(flag2);
						xlsBordersCollection.ᜀ(BordersLineType.DiagonalUp, sprᡦ);
						xlsBordersCollection.ᜀ(BordersLineType.DiagonalDown, sprᡦ2);
						num2 = 16;
						continue;
					}
					case 23:
						A_0.Read();
						num2 = 12;
						continue;
					case 24:
						goto IL_018B;
					case 25:
						if (A_0.NodeType == XmlNodeType.Element)
						{
							num2 = 4;
							continue;
						}
						goto IL_010B;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						if (A_0 == null)
						{
							num2 = 11;
							continue;
						}
						num2 = 25;
						continue;
					}
					IL_012A:
					A_0.Read();
					num2 = 14;
					continue;
					IL_018B:
					num2 = 17;
					continue;
					IL_01B2:
					num2 = 6;
					continue;
					IL_0269:
					num2 = 21;
				}
				break;
			}
			}
		}
		IL_00BF:
		throw new ArgumentNullException(RecordTableEnumerator.b("䔶尸娺夼娾㍀", num));
		IL_0106:
		return xlsBordersCollection;
		IL_010B:
		throw new XmlException(RecordTableEnumerator.b("戶圸帺䔼伾⑀⁂ㅄ≆ⵈ歊㕌≎㵐獒⅔㙖㹘筚", num) + A_0.LocalName);
		IL_0264:
		return xlsBordersCollection;
		IL_02E6:
		if (true)
		{
		}
		goto IL_010B;
	}

	// Token: 0x0600500C RID: 20492 RVA: 0x00319480 File Offset: 0x00318480
	private sprᡦ ᜀ(XmlReader A_0, out XLSXBorderIndex A_1)
	{
		int num = 3;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				A_0.Read();
				num2 = 14;
				continue;
			case 1:
			{
				sprᡦ sprᡦ;
				return sprᡦ;
			}
			case 2:
			{
				if (A_0.NodeType != XmlNodeType.Element)
				{
					num2 = 11;
					continue;
				}
				A_1 = (XLSXBorderIndex)Enum.Parse(typeof(XLSXBorderIndex), A_0.LocalName, true);
				sprᡦ sprᡦ = new sprᡦ();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0199;
				default:
					if (false)
					{
					}
					num2 = 3;
					continue;
				}
				break;
			}
			case 3:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䨸伺䐼匾⑀", num)))
				{
					num2 = 7;
					continue;
				}
				goto IL_01CC;
			case 5:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 8;
					continue;
				}
				goto IL_00EA;
			case 6:
				if (A_0.LocalName == RecordTableEnumerator.b("娸吺儼倾㍀", num))
				{
					if (true)
					{
					}
					num2 = 10;
					continue;
				}
				goto IL_00EA;
			case 7:
			{
				XLSXBorderLineStyle xlsxborderLineStyle = (XLSXBorderLineStyle)Enum.Parse(typeof(XLSXBorderLineStyle), A_0.Value, true);
				sprᡦ sprᡦ;
				sprᡦ.ᜀ((LineStyleType)xlsxborderLineStyle);
				num2 = 13;
				continue;
			}
			case 8:
				num2 = 6;
				continue;
			case 9:
				goto IL_0146;
			case 10:
			{
				sprᡦ sprᡦ;
				this.ᜀ(A_0, sprᡦ.ᜅ());
				num2 = 17;
				continue;
			}
			case 11:
				goto IL_0120;
			case 12:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 1;
					continue;
				}
				num2 = 5;
				continue;
			case 13:
				goto IL_0199;
			case 14:
				goto IL_0146;
			case 15:
				goto IL_006F;
			case 16:
			{
				if (!A_0.IsEmptyElement)
				{
					num2 = 0;
					continue;
				}
				sprᡦ sprᡦ;
				return sprᡦ;
			}
			case 17:
				goto IL_00EA;
			}
			if (A_0 == null)
			{
				num2 = 15;
				continue;
			}
			num2 = 2;
			continue;
			IL_00EA:
			A_0.Read();
			num2 = 9;
			continue;
			IL_0146:
			num2 = 12;
			continue;
			IL_01CC:
			num2 = 16;
			continue;
			IL_0199:
			goto IL_01CC;
		}
		IL_006F:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
		IL_0120:
		throw new XmlException(RecordTableEnumerator.b("永唺堼䜾ㅀ♂♄㍆ⱈ⽊浌ⅎ㹐㝒ご睖ⵘ≚ⵜ㩞䅠", num) + A_0.NodeType);
	}

	// Token: 0x0600500D RID: 20493 RVA: 0x00319700 File Offset: 0x00318700
	private int ᜀ(XmlReader A_0, IInternalWorksheet A_1, List<int> A_2, string A_3, int A_4)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 9;
			bool flag;
			sprᱧ sprᱧ;
			for (;;)
			{
				int num3;
				int num4;
				int num5;
				int num6;
				double num7;
				switch (num2)
				{
				case 0:
					A_0.Read();
					num2 = 55;
					continue;
				case 1:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("嘸为䤼匾⡀ⵂ⁄\u0b46ⱈ㵊⡌⍎", num)))
					{
						num2 = 47;
						continue;
					}
					goto IL_03FC;
				case 2:
					goto IL_03C9;
				case 3:
					if (A_1.FirstRow > num3)
					{
						num2 = 5;
						continue;
					}
					goto IL_061A;
				case 4:
					goto IL_03FC;
				case 5:
					goto IL_04C5;
				case 6:
					goto IL_0126;
				case 7:
					if (A_0.LocalName != RecordTableEnumerator.b("䬸吺䨼", num))
					{
						num2 = 26;
						continue;
					}
					num3 = 0;
					num4 = this.ᜉ.DefaultXFIndex;
					num5 = A_1.DefaultPrintRowHeight;
					flag = false;
					num2 = 18;
					continue;
				case 8:
					goto IL_0754;
				case 10:
					goto IL_02B2;
				case 11:
					sprᱧ.ᜅ(XmlConvert.ToBoolean(A_0.Value));
					num2 = 53;
					continue;
				case 12:
					sprᱧ.ᜄ(XmlConvert.ToBoolean(A_0.Value));
					num2 = 45;
					continue;
				case 13:
					flag = XmlConvert.ToBoolean(A_0.Value);
					num2 = 21;
					continue;
				case 14:
					if (A_1.FirstRow >= 0)
					{
						num2 = 24;
						continue;
					}
					goto IL_04C5;
				case 15:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䴸区吼尾⩀ł⩄㍆", num)))
					{
						num2 = 12;
						continue;
					}
					goto IL_01DF;
				case 16:
					goto IL_02D7;
				case 17:
					num3 = (A_4 = XmlConvert.ToInt32(A_0.Value));
					num2 = 48;
					continue;
				case 18:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䬸", num)))
					{
						num2 = 17;
						continue;
					}
					num3 = A_4;
					num2 = 19;
					continue;
				case 19:
					goto IL_0171;
				case 20:
					if (!A_0.IsEmptyElement)
					{
						num2 = 0;
						continue;
					}
					goto IL_078F;
				case 21:
					goto IL_04DD;
				case 22:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 16;
						continue;
					}
					num2 = 42;
					continue;
				case 23:
					goto IL_036E;
				case 24:
					num2 = 3;
					continue;
				case 25:
					goto IL_070A;
				case 26:
					goto IL_06D2;
				case 27:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("娸为丼䬾⹀⹂\u0d44≆⁈ⱊ╌㭎", num)))
					{
						num2 = 35;
						continue;
					}
					goto IL_03C9;
				case 28:
					num6 = this.ᜀ(A_0, A_1, A_2, num3, num6);
					num6++;
					num2 = 56;
					continue;
				case 29:
					goto IL_0244;
				case 30:
					goto IL_0510;
				case 31:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䴸区吼尾⩀ᝂ⩄㝆", num)))
					{
						num2 = 43;
						continue;
					}
					goto IL_0754;
				case 32:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("儸伺", num)))
					{
						num2 = 46;
						continue;
					}
					goto IL_0244;
				case 33:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("娸为丼䬾⹀⹂\u0344⡆㭈♊ⱌ㭎", num)))
					{
						num2 = 13;
						continue;
					}
					flag = false;
					num2 = 34;
					continue;
				case 34:
					goto IL_04DD;
				case 35:
					sprᱧ.ᜊ(XmlConvert.ToBoolean(A_0.Value));
					num2 = 2;
					continue;
				case 36:
					A_1.LastRow = num3;
					num2 = 23;
					continue;
				case 37:
					if (num7 > 409.5)
					{
						num2 = 52;
						continue;
					}
					goto IL_070A;
				case 38:
					sprᱧ.ᜁ(XmlConvert.ToBoolean(A_0.Value));
					num2 = 30;
					continue;
				case 39:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䨸", num)))
					{
						num2 = 51;
						continue;
					}
					goto IL_0585;
				case 40:
					goto IL_0585;
				case 41:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("娸吺儼匾\u2040㍂㙄≆ⵈ", num)))
					{
						num2 = 38;
						continue;
					}
					goto IL_0510;
				case 42:
					if (A_0.LocalName == A_3)
					{
						num2 = 28;
						continue;
					}
					goto IL_06F3;
				case 43:
					sprᱧ.ᜂ(XmlConvert.ToBoolean(A_0.Value));
					num2 = 8;
					continue;
				case 44:
					if (A_1 == null)
					{
						num2 = 57;
						continue;
					}
					num2 = 7;
					continue;
				case 45:
					goto IL_01DF;
				case 46:
					num7 = XmlConvert.ToDouble(A_0.Value);
					goto IL_0650;
				case 47:
					sprᱧ.ᜂ(XmlConvert.ToUInt16(A_0.Value));
					num2 = 4;
					continue;
				case 48:
					goto IL_0171;
				case 49:
					if (A_1.LastRow < num3)
					{
						num2 = 36;
						continue;
					}
					goto IL_036E;
				case 50:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("儸刺夼嬾⑀ⵂ", num)))
					{
						num2 = 11;
						continue;
					}
					goto IL_0432;
				case 51:
					num4 = A_2[XmlConvert.ToInt32(A_0.Value)];
					num2 = 40;
					continue;
				case 52:
					num7 = 409.5;
					num2 = 25;
					continue;
				case 53:
					goto IL_0432;
				case 54:
					goto IL_061A;
				case 55:
					goto IL_02B2;
				case 56:
					goto IL_06F3;
				case 57:
					goto IL_05D6;
				}
				if (A_0 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 44;
				continue;
				IL_0171:
				sprᱧ = sprᜑ.ᜀ(A_1, num3 - 1, true);
				num2 = 41;
				continue;
				IL_01DF:
				num2 = 31;
				continue;
				IL_0244:
				num2 = 39;
				continue;
				IL_02B2:
				num2 = 22;
				continue;
				IL_036E:
				A_0.MoveToElement();
				num6 = 1;
				num2 = 20;
				continue;
				IL_03C9:
				num2 = 1;
				continue;
				IL_03FC:
				num2 = 32;
				continue;
				IL_0432:
				num2 = 15;
				continue;
				IL_04C5:
				A_1.FirstRow = num3;
				num2 = 54;
				continue;
				IL_04DD:
				num2 = 27;
				continue;
				IL_0510:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0650:
					num2 = 37;
					continue;
				default:
					if (false)
					{
					}
					num2 = 33;
					continue;
				}
				IL_0585:
				num2 = 50;
				continue;
				IL_061A:
				num2 = 49;
				continue;
				IL_06F3:
				A_0.Skip();
				num2 = 10;
				continue;
				IL_070A:
				num5 = (int)(num7 * 20.0);
				sprᱧ.ᜃ(true);
				num2 = 29;
				continue;
				IL_0754:
				sprᱧ.ᜀ((ushort)num4);
				sprᱧ.ᜃ((ushort)num5);
				num2 = 14;
			}
			IL_0126:
			throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
			IL_02D7:
			goto IL_078F;
			IL_05D6:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䨸区堼娾㕀", num));
			IL_06D2:
			throw new XmlException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
			IL_078F:
			sprᱧ.ᜇ(flag);
			return A_4;
		}
		}
	}

	// Token: 0x0600500E RID: 20494 RVA: 0x00319EA8 File Offset: 0x00318EA8
	private int ᜀ(XmlReader A_0, IInternalWorksheet A_1, List<int> A_2, int A_3, int A_4)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			int num2 = 14;
			int num4;
			for (;;)
			{
				bool flag;
				int num6;
				SSTDictionary sstdictionary;
				switch (num2)
				{
				case 0:
				{
					bool isEmptyElement;
					if (!isEmptyElement)
					{
						num2 = 4;
						continue;
					}
					goto IL_01D2;
				}
				case 1:
				{
					spr\u1B7A.CellType cellType = spr\u2306.ᜊ(A_0.Value);
					num2 = 36;
					continue;
				}
				case 2:
				{
					if (A_1 == null)
					{
						num2 = 39;
						continue;
					}
					flag = false;
					int num3 = A_3;
					num4 = A_4;
					int num5 = this.ᜉ.DefaultXFIndex;
					spr\u1B7A.CellType cellType = spr\u1B7A.CellType.n;
					XlsCellRecordCollection cellRecords = A_1.CellRecords;
					num2 = 17;
					continue;
				}
				case 3:
					goto IL_0265;
				case 4:
					A_0.Read();
					num2 = 22;
					continue;
				case 5:
					A_0.Read();
					num2 = 47;
					continue;
				case 6:
					goto IL_022A;
				case 7:
					goto IL_036A;
				case 8:
					goto IL_00FE;
				case 9:
					goto IL_05E0;
				case 10:
				{
					int num5 = A_2[XmlConvert.ToInt32(A_0.Value)];
					num2 = 3;
					continue;
				}
				case 11:
					return num4;
				case 12:
					goto IL_0166;
				case 13:
				{
					bool isEmptyElement = A_0.IsEmptyElement;
					num2 = 0;
					continue;
				}
				case 15:
					goto IL_0416;
				case 16:
					if (A_0.LocalName == RecordTableEnumerator.b("⹆㩈", num))
					{
						num2 = 18;
						continue;
					}
					goto IL_022A;
				case 17:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㕆", num)))
					{
						num2 = 41;
						continue;
					}
					goto IL_036A;
				case 18:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0356;
					default:
					{
						if (false)
						{
						}
						string empty = string.Empty;
						num6 = this.ᜀ(A_0, out empty);
						sstdictionary = this.ᜉ.InnerSST;
						int num3;
						int num5;
						XlsCellRecordCollection cellRecords;
						cellRecords.SetSingleStringValue(num3, num4, num5, num6);
						num2 = 45;
						continue;
					}
					}
					break;
				case 19:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㍆", num)))
					{
						num2 = 1;
						continue;
					}
					goto IL_03BD;
				case 20:
				{
					int num3;
					if (sprᜑ.ᜀ(A_1, num3, num4))
					{
						num2 = 25;
						continue;
					}
					spr\u1B7A.CellType cellType;
					int num5;
					XlsCellRecordCollection cellRecords;
					this.ᜀ(cellType, A_0.Value, cellRecords, num3, num4, num5);
					num2 = 15;
					continue;
				}
				case 21:
				{
					XlsCellRecordCollection cellRecords;
					if (cellRecords.sheet is XlsExternWorksheet)
					{
						num2 = 30;
						continue;
					}
					int num3;
					int num5;
					cellRecords.SetBlank(num3, num4, num5);
					num2 = 27;
					continue;
				}
				case 22:
					goto IL_01D2;
				case 23:
					goto IL_0568;
				case 24:
					A_0.Skip();
					num2 = 12;
					continue;
				case 25:
				{
					spr\u1B7A.CellType cellType;
					int num3;
					this.ᜀ(A_1, cellType, A_0.Value, num3, num4);
					num2 = 33;
					continue;
				}
				case 26:
				{
					bool isEmptyElement;
					if (!isEmptyElement)
					{
						num2 = 24;
						continue;
					}
					goto IL_0166;
				}
				case 27:
					goto IL_02DE;
				case 28:
					if (A_0.LocalName == RecordTableEnumerator.b("ㅆ", num))
					{
						num2 = 13;
						continue;
					}
					goto IL_0166;
				case 29:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㑆", num)))
					{
						num2 = 10;
						continue;
					}
					goto IL_0265;
				case 30:
				{
					int num3;
					int num5;
					XlsCellRecordCollection cellRecords;
					this.ᜀ(spr\u1B7A.CellType.n, RecordTableEnumerator.b("睆", num), cellRecords, num3, num4, num5);
					num2 = 11;
					continue;
				}
				case 31:
					goto IL_03EC;
				case 32:
					if (A_0.LocalName == RecordTableEnumerator.b("ⅆ", num))
					{
						num2 = 35;
						continue;
					}
					goto IL_05E0;
				case 33:
					goto IL_0416;
				case 34:
					if (!flag)
					{
						num2 = 38;
						continue;
					}
					return num4;
				case 35:
				{
					int num3;
					int num5;
					this.ᜀ(A_0, A_1, num3, num4, num5);
					flag = true;
					num2 = 9;
					continue;
				}
				case 36:
					goto IL_03BD;
				case 37:
					if (!A_0.IsEmptyElement)
					{
						num2 = 5;
						continue;
					}
					goto IL_029B;
				case 38:
					num2 = 21;
					continue;
				case 39:
					goto IL_05BA;
				case 40:
					if (!this.ᜉ.HasInlineStrings)
					{
						num2 = 44;
						continue;
					}
					goto IL_0568;
				case 41:
				{
					int num3;
					sprṔ.ᜀ(A_0.Value, out num3, out num4);
					num2 = 7;
					continue;
				}
				case 42:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 46;
						continue;
					}
					num2 = 16;
					continue;
				case 43:
				{
					int num3;
					string text = sprṔ.ᜂ(num4, num3);
					string empty;
					this.ᜁ().InlineStrings.Add(text, empty);
					num2 = 40;
					continue;
				}
				case 44:
					this.ᜉ.HasInlineStrings = true;
					num2 = 23;
					continue;
				case 45:
				{
					string empty;
					if (empty != null)
					{
						num2 = 43;
						continue;
					}
					goto IL_0568;
				}
				case 46:
					goto IL_029B;
				case 47:
					goto IL_03EC;
				}
				if (A_0 == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 2;
				continue;
				IL_0166:
				A_0.Skip();
				num2 = 31;
				continue;
				IL_01D2:
				num2 = 20;
				continue;
				IL_022A:
				num2 = 32;
				continue;
				IL_0265:
				num2 = 19;
				continue;
				IL_029B:
				num2 = 34;
				continue;
				IL_036A:
				num2 = 29;
				continue;
				IL_03BD:
				A_0.MoveToElement();
				num2 = 37;
				continue;
				IL_03EC:
				num2 = 42;
				continue;
				IL_0416:
				flag = true;
				num2 = 26;
				continue;
				IL_0568:
				sstdictionary.RemoveDecrease(num6);
				flag = true;
				num2 = 6;
				continue;
				IL_05E0:
				num2 = 28;
			}
			IL_00FE:
			goto IL_0356;
			IL_02DE:
			if (true)
			{
			}
			return num4;
			IL_0356:
			throw new ArgumentNullException(RecordTableEnumerator.b("㕆ⱈ⩊⥌⩎⍐", num));
			IL_05BA:
			throw new ArgumentNullException(RecordTableEnumerator.b("㑆ⅈ⹊⡌㭎", num));
		}
		}
	}

	// Token: 0x0600500F RID: 20495 RVA: 0x0031A4FC File Offset: 0x003194FC
	private static spr\u1B7A.CellType ᜊ(string A_0)
	{
		int num = 2;
		if (true)
		{
		}
		int num2 = 14;
		spr\u1B7A.CellType cellType;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return cellType;
			case 1:
				goto IL_008F;
			case 2:
				goto IL_0080;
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
					goto IL_0094;
				}
				break;
			case 4:
				goto IL_00D0;
			case 5:
				spr\u22D2.ង = new Dictionary<string, int>(6)
				{
					{
						RecordTableEnumerator.b("娷", num),
						0
					},
					{
						RecordTableEnumerator.b("崷", num),
						1
					},
					{
						RecordTableEnumerator.b("儷吹倻圽⸿❁ᝃ㉅㩇", num),
						2
					},
					{
						RecordTableEnumerator.b("嘷", num),
						3
					},
					{
						RecordTableEnumerator.b("䬷", num),
						4
					},
					{
						RecordTableEnumerator.b("䬷丹主", num),
						5
					}
				};
				num2 = 3;
				continue;
			case 6:
				num2 = 7;
				continue;
			case 7:
				if (spr\u22D2.ង == null)
				{
					num2 = 5;
					continue;
				}
				goto IL_0094;
			case 8:
			{
				int num3;
				switch (num3)
				{
				case 0:
					cellType = spr\u1B7A.CellType.b;
					num2 = 15;
					continue;
				case 1:
					cellType = spr\u1B7A.CellType.e;
					num2 = 1;
					continue;
				case 2:
					cellType = spr\u1B7A.CellType.inlineStr;
					num2 = 9;
					continue;
				case 3:
					cellType = spr\u1B7A.CellType.n;
					num2 = 2;
					continue;
				case 4:
					cellType = spr\u1B7A.CellType.s;
					num2 = 0;
					continue;
				case 5:
					cellType = spr\u1B7A.CellType.str;
					num2 = 4;
					continue;
				default:
					num2 = 11;
					continue;
				}
				break;
			}
			case 9:
				goto IL_0199;
			case 10:
			{
				int num3;
				if (spr\u22D2.ង.TryGetValue(A_0, out num3))
				{
					num2 = 13;
					continue;
				}
				goto IL_019E;
			}
			case 11:
				num2 = 12;
				continue;
			case 12:
				goto IL_01AF;
			case 13:
				num2 = 8;
				continue;
			case 15:
				return cellType;
			}
			IL_0061:
			if (A_0 != null)
			{
				num2 = 6;
				continue;
			}
			goto IL_019E;
			goto IL_0061;
			IL_0094:
			num2 = 10;
		}
		IL_0080:
		IL_008F:
		IL_00D0:
		IL_0199:
		return cellType;
		IL_019E:
		throw new ArgumentOutOfRangeException();
		IL_01AF:
		goto IL_019E;
	}

	// Token: 0x06005010 RID: 20496 RVA: 0x0031A744 File Offset: 0x00319744
	private void ᜀ(XmlReader A_0, IInternalWorksheet A_1, int A_2, int A_3, int A_4)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			int num2 = 18;
			for (;;)
			{
				string text;
				bool flag;
				uint num3;
				string text2;
				XLSXFormulaType xlsxformulaType;
				XLSXFormulaType xlsxformulaType2;
				switch (num2)
				{
				case 0:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num2 = 6;
						continue;
					}
					goto IL_03AF;
				case 1:
				{
					spr᱒ spr᱒ = (spr᱒)spr\u175E.ᜀ(TBIFFRecord.Formula);
					spr᱒.ᜁ(this.ᜊ.ᜀ(text, A_1, null));
					spr᱒.ᜇ(A_2 - 1);
					spr᱒.ᜆ(A_3 - 1);
					spr᱒.ᜁ((ushort)A_4);
					spr᱒.ᜃ(flag);
					XlsCellRecordCollection cellRecords;
					cellRecords.ᜁ(A_2, A_3, spr᱒);
					num2 = 28;
					continue;
				}
				case 2:
					num3 = XmlConvert.ToUInt32(A_0.Value);
					num2 = 23;
					continue;
				case 3:
				{
					if (A_0.LocalName != RecordTableEnumerator.b("ⅆ", num))
					{
						num2 = 20;
						continue;
					}
					text2 = null;
					text = RecordTableEnumerator.b("穆", num);
					num3 = 0U;
					xlsxformulaType = XLSXFormulaType.normal;
					XlsCellRecordCollection cellRecords = A_1.CellRecords;
					flag = false;
					num2 = 11;
					continue;
				}
				case 4:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㕆ⱈⵊ", num)))
					{
						num2 = 27;
						continue;
					}
					goto IL_0416;
				case 5:
					goto IL_0363;
				case 6:
					text += A_0.Value;
					A_0.Skip();
					num2 = 15;
					continue;
				case 7:
					goto IL_0416;
				case 8:
					if (!A_0.IsEmptyElement)
					{
						num2 = 10;
						continue;
					}
					goto IL_03AF;
				case 9:
					goto IL_02A2;
				case 10:
					A_0.Read();
					num2 = 0;
					continue;
				case 11:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㍆", num)))
					{
						num2 = 24;
						continue;
					}
					goto IL_0363;
				case 12:
					flag = XmlConvert.ToBoolean(A_0.Value);
					num2 = 14;
					continue;
				case 13:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0280;
					default:
						goto IL_02DA;
					}
					break;
				case 14:
					goto IL_0449;
				case 15:
					goto IL_03AF;
				case 16:
					goto IL_03AA;
				case 17:
					if (A_1 == null)
					{
						num2 = 29;
						continue;
					}
					num2 = 3;
					continue;
				case 19:
					if (text.Length > 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_049B;
				case 20:
					goto IL_0334;
				case 21:
					if (true)
					{
					}
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㑆⁈", num)))
					{
						num2 = 2;
						continue;
					}
					goto IL_03E3;
				case 22:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⑆⡈", num)))
					{
						num2 = 12;
						continue;
					}
					goto IL_0449;
				case 23:
					goto IL_03E3;
				case 24:
					xlsxformulaType = (XLSXFormulaType)Enum.Parse(typeof(XLSXFormulaType), A_0.Value, false);
					num2 = 5;
					continue;
				case 25:
					goto IL_01A6;
				case 26:
					switch (xlsxformulaType2)
					{
					case XLSXFormulaType.array:
						this.ᜀ(A_1 as XlsWorksheet, text, text2, A_4);
						num2 = 25;
						continue;
					case XLSXFormulaType.dataTable:
						goto IL_049B;
					case XLSXFormulaType.normal:
						text = UtilityMethods.ᜀ(text);
						num2 = 19;
						continue;
					case XLSXFormulaType.shared:
						goto IL_0280;
					default:
						num2 = 30;
						continue;
					}
					break;
				case 27:
					text2 = A_0.Value;
					num2 = 7;
					continue;
				case 28:
					goto IL_027B;
				case 29:
					goto IL_0496;
				case 30:
					num2 = 16;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 13;
					continue;
				}
				num2 = 17;
				continue;
				IL_0280:
				this.ᜀ(A_1 as XlsWorksheet, text, text2, num3, A_2, A_3, A_4, flag);
				num2 = 9;
				continue;
				IL_0363:
				num2 = 21;
				continue;
				IL_03AF:
				xlsxformulaType2 = xlsxformulaType;
				num2 = 26;
				continue;
				IL_03E3:
				num2 = 4;
				continue;
				IL_0416:
				num2 = 22;
				continue;
				IL_0449:
				A_0.MoveToElement();
				num2 = 8;
			}
			IL_01A6:
			IL_027B:
			IL_02A2:
			goto IL_049B;
			IL_02DA:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㕆ⱈ⩊⥌⩎⍐", num));
			IL_0334:
			throw new XmlException(RecordTableEnumerator.b("㕆ⱈ⩊⥌⩎⍐", num));
			IL_03AA:
			goto IL_049B;
			IL_0496:
			throw new ArgumentNullException(RecordTableEnumerator.b("㑆ⅈ⹊⡌㭎", num));
			IL_049B:
			A_0.Skip();
			return;
		}
		}
	}

	// Token: 0x06005011 RID: 20497 RVA: 0x0031ABF4 File Offset: 0x00319BF4
	private void ᜇ(XmlReader A_0)
	{
		int num = 2;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				num2 = 13;
				continue;
			case 2:
				goto IL_0163;
			case 3:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 6;
					continue;
				}
				goto IL_0190;
			case 4:
				return;
			case 5:
				goto IL_0105;
			case 6:
				num2 = 12;
				continue;
			case 7:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 4;
					continue;
				}
				num2 = 10;
				continue;
			case 8:
				goto IL_01F1;
			case 9:
				goto IL_0063;
			case 10:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 1;
					continue;
				}
				goto IL_0105;
			case 11:
			{
				A_0.MoveToAttribute(RecordTableEnumerator.b("䨷崹帻", num));
				int num3 = int.Parse(A_0.Value, NumberStyles.HexNumber);
				Color color = spr\u1D39.ᜀ(num3);
				int num4;
				this.ᜉ.SetPaletteColor(num4, color);
				num4++;
				num2 = 5;
				continue;
			}
			case 12:
			{
				if (A_0.LocalName != RecordTableEnumerator.b("儷吹堻嬽㠿❁⁃Յ❇♉⍋㱍⍏", num))
				{
					num2 = 8;
					continue;
				}
				A_0.Read();
				int num4 = 0;
				num2 = 14;
				continue;
			}
			case 13:
				if (A_0.LocalName == RecordTableEnumerator.b("䨷崹帻紽⼿⹁⭃㑅", num))
				{
					num2 = 11;
					continue;
				}
				goto IL_0105;
			case 14:
				goto IL_0163;
			}
			if (A_0 == null)
			{
				num2 = 9;
				continue;
			}
			num2 = 3;
			continue;
			IL_0105:
			A_0.Read();
			num2 = 2;
			continue;
			IL_0163:
			if (true)
			{
			}
			num2 = 7;
		}
		IL_0063:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
		IL_0190:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_01F1:
			goto IL_0190;
		default:
			if (false)
			{
			}
			throw new XmlException(RecordTableEnumerator.b("笷嬹刻倽⼿㙁摃⩅❇⥉ⵋ㩍㕏牑⁓㝕㽗穙㕛そџݡᱣ\u0365౧⥩\u036bɭὯqݳ", num));
		}
	}

	// Token: 0x06005012 RID: 20498 RVA: 0x0031AE10 File Offset: 0x00319E10
	private void ᜆ(XmlReader A_0)
	{
		int num = 1;
		for (;;)
		{
			IL_0009:
			int num2 = 11;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!A_0.IsEmptyElement)
					{
						num2 = 15;
						continue;
					}
					return;
				case 1:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 3;
						continue;
					}
					goto IL_00FF;
				case 2:
					if (A_0.LocalName != RecordTableEnumerator.b("吶嘸场刼䴾㉀", num))
					{
						num2 = 16;
						continue;
					}
					num2 = 0;
					continue;
				case 3:
					num2 = 8;
					continue;
				case 4:
					num2 = 2;
					continue;
				case 5:
					goto IL_015B;
				case 6:
					goto IL_00FF;
				case 7:
					goto IL_0070;
				case 8:
					if (A_0.LocalName == RecordTableEnumerator.b("帶圸强堼䜾⑀❂ل⡆╈⑊㽌㱎", num))
					{
						num2 = 14;
						continue;
					}
					goto IL_00FF;
				case 9:
					goto IL_013B;
				case 10:
					goto IL_013B;
				case 12:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 4;
						continue;
					}
					goto IL_01EA;
				case 13:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 5;
						continue;
					}
					num2 = 1;
					continue;
				case 14:
					this.ᜇ(A_0);
					num2 = 6;
					continue;
				case 15:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						A_0.Read();
						num2 = 10;
						continue;
					}
					break;
				case 16:
					goto IL_01C1;
				}
				if (A_0 == null)
				{
					if (true)
					{
					}
					num2 = 7;
					continue;
				}
				num2 = 12;
				continue;
				IL_00FF:
				A_0.Read();
				num2 = 9;
				continue;
				IL_013B:
				num2 = 13;
			}
		}
		IL_0070:
		throw new ArgumentNullException(RecordTableEnumerator.b("䔶尸娺夼娾㍀", num));
		IL_015B:
		return;
		IL_01C1:
		IL_01EA:
		throw new XmlException(RecordTableEnumerator.b("琶堸唺匼倾㕀捂⥄⡆⩈⩊㥌⩎煐❒㑔ざ祘㡚㉜㍞\u0e60ᅢᙤ", num));
	}

	// Token: 0x06005013 RID: 20499 RVA: 0x0031B01C File Offset: 0x0031A01C
	private void ᜁ(XmlReader A_0, XlsWorksheet A_1, List<int> A_2)
	{
		int num = 3;
		int num2 = 12;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00CE;
				default:
					if (false)
					{
					}
					if (A_1 == null)
					{
						num2 = 3;
						continue;
					}
					num2 = 5;
					continue;
				}
				break;
			case 1:
				this.ᜀ(A_0, A_1, A_2);
				goto IL_00CE;
			case 2:
				goto IL_0151;
			case 3:
				goto IL_0116;
			case 4:
				if (A_0.LocalName == RecordTableEnumerator.b("娸吺儼", num))
				{
					num2 = 1;
					continue;
				}
				goto IL_01D2;
			case 5:
				if (A_2 == null)
				{
					num2 = 10;
					continue;
				}
				num2 = 13;
				continue;
			case 6:
				goto IL_0174;
			case 7:
				num2 = 14;
				continue;
			case 8:
				goto IL_01D2;
			case 9:
				goto IL_01B2;
			case 10:
				goto IL_01D0;
			case 11:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 16;
					continue;
				}
				goto IL_01D2;
			case 13:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 7;
					continue;
				}
				goto IL_009D;
			case 14:
				if (A_0.LocalName != RecordTableEnumerator.b("娸吺儼䰾", num))
				{
					num2 = 9;
					continue;
				}
				A_0.Read();
				num2 = 15;
				continue;
			case 15:
				goto IL_0151;
			case 16:
				num2 = 4;
				continue;
			case 17:
				goto IL_007A;
			case 18:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 6;
					continue;
				}
				num2 = 11;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 17;
				continue;
			}
			num2 = 0;
			continue;
			IL_00CE:
			num2 = 8;
			continue;
			IL_0151:
			num2 = 18;
			continue;
			IL_01D2:
			A_0.Read();
			num2 = 2;
		}
		IL_007A:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
		IL_009D:
		throw new XmlException(RecordTableEnumerator.b("永唺尼崾ⵀ♂敄㍆♈歊⅌⁎㉐㉒⅔㉖祘⍚ぜ㍞䅠ᝢѤf䥨ࡪɬ\u036eɰ", num));
		IL_0116:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨸区堼娾㕀", num));
		IL_0174:
		if (true)
		{
		}
		return;
		IL_01B2:
		goto IL_009D;
		IL_01D0:
		throw new ArgumentNullException(RecordTableEnumerator.b("堸䤺似氾㕀㩂⥄≆㩈", num));
	}

	// Token: 0x06005014 RID: 20500 RVA: 0x0031B278 File Offset: 0x0031A278
	private void ᜀ(XmlReader A_0, XlsWorksheet A_1, List<int> A_2)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			int num2 = 28;
			spr\u216E spr_u216E;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0335;
				case 1:
					if (A_0.LocalName != RecordTableEnumerator.b("⁂⩄⭆", num))
					{
						num2 = 36;
						continue;
					}
					spr_u216E = (spr\u216E)spr\u175E.ᜀ(TBIFFRecord.ColumnInfo);
					num2 = 40;
					continue;
				case 2:
					spr_u216E.ᜃ(XmlConvert.ToBoolean(A_0.Value));
					num2 = 0;
					continue;
				case 3:
					spr_u216E.ᜂ(XmlConvert.ToBoolean(A_0.Value));
					num2 = 19;
					continue;
				case 4:
					goto IL_042D;
				case 5:
					spr_u216E.ᜀ(XmlConvert.ToUInt16(A_0.Value) - 1);
					num2 = 18;
					continue;
				case 6:
					num2 = 1;
					continue;
				case 7:
					goto IL_0518;
				case 8:
					spr_u216E.ᜀ(XmlConvert.ToBoolean(A_0.Value));
					num2 = 35;
					continue;
				case 9:
					goto IL_03DE;
				case 10:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⁂⩄⭆╈⩊㵌㱎㑐㝒", num)))
					{
						num2 = 20;
						continue;
					}
					goto IL_0230;
				case 11:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("ⱂい㍆╈≊⍌⩎ᵐ㙒⍔㉖㕘", num)))
					{
						num2 = 30;
						continue;
					}
					goto IL_0571;
				case 12:
					goto IL_0230;
				case 13:
					goto IL_056C;
				case 14:
					if (true)
					{
					}
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⅂⁄㑆㵈\u0d4a\u244c㭎", num)))
					{
						num2 = 3;
						continue;
					}
					goto IL_0197;
				case 15:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⭂ⱄ⍆ⵈ⹊⍌", num)))
					{
						num2 = 17;
						continue;
					}
					goto IL_05C6;
				case 16:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㍂ⵄ⡆❈⹊㥌♎㉐", num)))
					{
						num2 = 8;
						continue;
					}
					goto IL_0375;
				case 17:
					spr_u216E.ᜄ(XmlConvert.ToBoolean(A_0.Value));
					num2 = 32;
					continue;
				case 18:
					goto IL_03A8;
				case 19:
					goto IL_0197;
				case 20:
					spr_u216E.ᜁ(XmlConvert.ToBoolean(A_0.Value));
					num2 = 12;
					continue;
				case 21:
					spr_u216E.ᜄ(XmlConvert.ToUInt16(A_0.Value) - 1);
					num2 = 9;
					continue;
				case 22:
					goto IL_0192;
				case 23:
				{
					double num3 = XmlConvert.ToDouble(A_0.Value);
					int num4 = (int)Math.Round(num3 * 256.0);
					spr_u216E.ᜅ((ushort)num4);
					num2 = 7;
					continue;
				}
				case 24:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 6;
						continue;
					}
					goto IL_021C;
				case 25:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⹂⑄㽆", num)))
					{
						num2 = 5;
						continue;
					}
					goto IL_03A8;
				case 26:
				{
					int num5 = int.Parse(A_0.Value);
					num5 = A_2[num5];
					spr_u216E.ᜃ((ushort)num5);
					num2 = 33;
					continue;
				}
				case 27:
					if (A_1 == null)
					{
						num2 = 13;
						continue;
					}
					num2 = 29;
					continue;
				case 29:
					if (A_2 == null)
					{
						num2 = 22;
						continue;
					}
					num2 = 24;
					continue;
				case 30:
					IL_0261:
					spr_u216E.ᜂ(XmlConvert.ToUInt16(A_0.Value));
					num2 = 38;
					continue;
				case 31:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("あㅄ㹆╈⹊", num)))
					{
						num2 = 26;
						continue;
					}
					spr_u216E.ᜃ((ushort)this.ᜉ.DefaultXFIndex);
					num2 = 4;
					continue;
				case 32:
					goto IL_0283;
				case 33:
					goto IL_042D;
				case 34:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㑂ⱄ⍆㵈⍊", num)))
					{
						num2 = 23;
						continue;
					}
					goto IL_0518;
				case 35:
					goto IL_0375;
				case 36:
					goto IL_02F7;
				case 37:
					goto IL_00E2;
				case 38:
					goto IL_0571;
				case 39:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⁂い㑆㵈⑊⁌ᡎ㡐㝒⅔㽖", num)))
					{
						num2 = 2;
						continue;
					}
					goto IL_0335;
				case 40:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⹂ⱄ⥆", num)))
					{
						num2 = 21;
						continue;
					}
					goto IL_03DE;
				}
				if (A_0 == null)
				{
					num2 = 37;
					continue;
				}
				num2 = 27;
				continue;
				IL_0197:
				num2 = 16;
				continue;
				IL_0230:
				num2 = 11;
				continue;
				IL_03DE:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0261;
				default:
					if (false)
					{
					}
					num2 = 25;
					continue;
				}
				IL_0335:
				num2 = 10;
				continue;
				IL_0375:
				num2 = 39;
				continue;
				IL_03A8:
				num2 = 34;
				continue;
				IL_042D:
				num2 = 14;
				continue;
				IL_0518:
				num2 = 31;
				continue;
				IL_0571:
				num2 = 15;
			}
			IL_00E2:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⁄♆ⵈ⹊㽌", num));
			IL_0192:
			throw new ArgumentNullException(RecordTableEnumerator.b("≂㝄㕆ᩈ㽊㑌⍎㑐⁒", num));
			IL_021C:
			throw new XmlException(RecordTableEnumerator.b("ᙂ⭄♆⭈❊⡌潎═㱒畔㭖㙘㡚㱜⭞Ѡ䍢ᵤ੦ը䭪ᥬ\u0e6eᙰ卲ᙴᡶᕸ", num));
			IL_0283:
			goto IL_05C6;
			IL_02F7:
			goto IL_021C;
			IL_056C:
			throw new ArgumentNullException(RecordTableEnumerator.b("あⵄ≆ⱈ㽊", num));
			IL_05C6:
			A_1.ᜀ(spr_u216E, false);
			return;
		}
		}
	}

	// Token: 0x06005015 RID: 20501 RVA: 0x0031B854 File Offset: 0x0031A854
	private void ᜀ(ref bool A_0, ref XmlWriter A_1, ref StreamWriter A_2, Stream A_3)
	{
		int num = 17;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007C;
				default:
					goto IL_00A4;
				}
				break;
			case 2:
				A_0 = true;
				A_1.WriteEndElement();
				A_1.Flush();
				A_2 = new StreamWriter(A_3);
				A_1 = UtilityMethods.ᜀ(A_2);
				A_1.WriteStartElement(RecordTableEnumerator.b("㕆♈⑊㥌", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\uf88aﶌﶎ\uf490\uf292\uf194\ue496\uf198ﺚ\uf89c\ueb9e철쾢誤閦馨鮪鮬肮\udcb0튲\udcb4\ud9b6", num));
				goto IL_007C;
			}
			if (!A_0)
			{
				num2 = 2;
				continue;
			}
			return;
			IL_007C:
			num2 = 0;
		}
		IL_00A4:
		if (true)
		{
		}
		if (false)
		{
		}
	}

	// Token: 0x06005016 RID: 20502 RVA: 0x0031B918 File Offset: 0x0031A918
	public void \u1716(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 10;
		int num2 = 17;
		for (;;)
		{
			spr\u22CB spr_u22CB;
			XlsDataValidationCollection xlsDataValidationCollection;
			switch (num2)
			{
			case 0:
				spr_u22CB.ᜁ(XmlConvert.ToInt32(A_0.Value));
				num2 = 3;
				continue;
			case 1:
				goto IL_00B0;
			case 2:
				goto IL_0212;
			case 3:
				goto IL_008C;
			case 4:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("\u243f⭁㝃❅⩇♉⥋ṍ≏㵑㥓♕ⱗ⥙", num)))
				{
					goto IL_026E;
				}
				goto IL_0187;
			case 5:
				goto IL_0212;
			case 6:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㤿ᕁⵃ⡅ⱇ╉㭋", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_008C;
			case 7:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㠿ᕁⵃ⡅ⱇ╉㭋", num)))
				{
					num2 = 20;
					continue;
				}
				goto IL_00B0;
			case 8:
				goto IL_0115;
			case 9:
				if (A_1 == null)
				{
					num2 = 13;
					continue;
				}
				num2 = 15;
				continue;
			case 10:
				goto IL_0087;
			case 11:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 16;
					continue;
				}
				goto IL_0171;
			case 12:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 23;
					continue;
				}
				num2 = 11;
				continue;
			case 13:
				goto IL_014B;
			case 14:
				goto IL_0187;
			case 15:
				if (A_0.LocalName != RecordTableEnumerator.b("\u243f⍁ぃ❅ṇ⭉⁋❍㑏㍑⁓㽕㝗㑙⽛", num))
				{
					num2 = 8;
					continue;
				}
				spr_u22CB = (spr\u22CB)spr\u175E.ᜀ(TBIFFRecord.DVal);
				num2 = 4;
				continue;
			case 16:
				num2 = 22;
				continue;
			case 18:
				spr_u22CB.ᜀ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 14;
				continue;
			case 19:
				this.ᜀ(A_0, xlsDataValidationCollection);
				num2 = 2;
				continue;
			case 20:
				spr_u22CB.ᜀ(XmlConvert.ToInt32(A_0.Value));
				num2 = 1;
				continue;
			case 21:
				goto IL_0212;
			case 22:
				if (A_0.LocalName == RecordTableEnumerator.b("\u243f⍁ぃ❅ṇ⭉⁋❍㑏㍑⁓㽕㝗㑙", num))
				{
					num2 = 19;
					continue;
				}
				goto IL_0171;
			case 23:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_026E;
				default:
					goto IL_0324;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 10;
				continue;
			}
			num2 = 9;
			continue;
			IL_008C:
			xlsDataValidationCollection = A_1.DVTable.ᜀ(spr_u22CB);
			A_0.Read();
			num2 = 21;
			continue;
			IL_00B0:
			num2 = 6;
			continue;
			IL_0171:
			A_0.Skip();
			num2 = 5;
			continue;
			IL_0187:
			num2 = 7;
			continue;
			IL_0212:
			num2 = 12;
			continue;
			IL_026E:
			num2 = 18;
		}
		IL_0087:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
		IL_0115:
		throw new XmlException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
		IL_014B:
		throw new ArgumentNullException(RecordTableEnumerator.b("㌿⩁⅃⍅㱇", num));
		IL_0324:
		if (false)
		{
		}
		A_0.Skip();
	}

	// Token: 0x06005017 RID: 20503 RVA: 0x0031BC58 File Offset: 0x0031AC58
	private void ᜀ(XmlReader A_0, XlsDataValidationCollection A_1)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 33;
			XlsValidation xlsValidation;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_01C7;
				case 1:
					goto IL_02FB;
				case 2:
					xlsValidation.AllowType = this.ᜆ(A_0.Value);
					num2 = 11;
					continue;
				case 3:
					xlsValidation.InputMessage = this.ᜀ(A_0.Value);
					num2 = 18;
					continue;
				case 4:
					xlsValidation.InputTitle = A_0.Value;
					num2 = 26;
					continue;
				case 5:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⼿㉁⅃㑅⥇㹉⍋㱍", num)))
					{
						num2 = 29;
						continue;
					}
					goto IL_015D;
				case 6:
					goto IL_031D;
				case 7:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㌿㍁㙃⍅⹇", num)))
					{
						num2 = 34;
						continue;
					}
					goto IL_028A;
				case 8:
					xlsValidation.ErrorTitle = A_0.Value;
					num2 = 40;
					continue;
				case 9:
					goto IL_070F;
				case 10:
					goto IL_0122;
				case 11:
					goto IL_03B3;
				case 12:
					goto IL_0127;
				case 13:
					xlsValidation.ShowError = XmlConvert.ToBoolean(A_0.Value);
					num2 = 43;
					continue;
				case 14:
					goto IL_05DA;
				case 15:
				{
					int num3;
					TAddr[] array;
					if (num3 >= array.Length)
					{
						num2 = 31;
						continue;
					}
					if (true)
					{
					}
					TAddr taddr = array[num3];
					xlsValidation.ᜀ(taddr);
					num3++;
					num2 = 50;
					continue;
				}
				case 16:
					goto IL_036C;
				case 17:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("ℿ⹁⡃⥅㽇ࡉ⁋⽍㹏㥑", num)))
					{
						num2 = 51;
						continue;
					}
					goto IL_04FA;
				case 18:
					goto IL_0586;
				case 19:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("┿ぁ㙃⥅㩇ṉ╋㩍㱏㝑", num)))
					{
						num2 = 8;
						continue;
					}
					goto IL_0652;
				case 20:
					num2 = 52;
					continue;
				case 21:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㐿㭁㑃⍅", num)))
					{
						num2 = 2;
						continue;
					}
					goto IL_03B3;
				case 22:
					goto IL_02FB;
				case 23:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("〿ぁ⭃⭅㡇㹉ᡋ❍\u244f㹑ㅓ", num)))
					{
						num2 = 4;
						continue;
					}
					goto IL_072D;
				case 24:
					xlsValidation.ErrorMessage = this.ᜀ(A_0.Value);
					num2 = 53;
					continue;
				case 25:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㌿⩁⭃ㅅŇ⑉㱋㭍\u244fὑㅓ╕⭗㭙㭛㭝", num)))
					{
						num2 = 39;
						continue;
					}
					goto IL_01C7;
				case 26:
					goto IL_072D;
				case 27:
					A_0.Read();
					num2 = 22;
					continue;
				case 28:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("〿ぁ⭃⭅㡇㹉", num)))
					{
						num2 = 3;
						continue;
					}
					goto IL_0586;
				case 29:
					xlsValidation.CompareOperator = this.ᜄ(A_0.Value);
					num2 = 55;
					continue;
				case 30:
					xlsValidation.AlertStyle = this.ᜅ(A_0.Value);
					num2 = 48;
					continue;
				case 31:
					goto IL_028A;
				case 32:
					if (!(A_0.LocalName == RecordTableEnumerator.b("☿ⵁ㙃⭅㵇♉ⵋ罍", num)))
					{
						num2 = 20;
						continue;
					}
					goto IL_0714;
				case 34:
				{
					TAddr[] array2 = this.ᜃ(A_0.Value);
					TAddr[] array = array2;
					int num3 = 0;
					num2 = 16;
					continue;
				}
				case 35:
					goto IL_0688;
				case 36:
					xlsValidation.IsSuppressDropDownArrow = XmlConvert.ToBoolean(A_0.Value);
					num2 = 12;
					continue;
				case 37:
					if (A_0.LocalName != RecordTableEnumerator.b("\u243f⍁ぃ❅ṇ⭉⁋❍㑏㍑⁓㽕㝗㑙", num))
					{
						num2 = 9;
						continue;
					}
					xlsValidation = new XlsValidation(A_1);
					num2 = 7;
					continue;
				case 38:
					IL_05C8:
					if (A_1 == null)
					{
						num2 = 14;
						continue;
					}
					num2 = 37;
					continue;
				case 39:
					xlsValidation.ShowInput = XmlConvert.ToBoolean(A_0.Value);
					num2 = 0;
					continue;
				case 40:
					goto IL_0652;
				case 41:
					if (!A_0.IsEmptyElement)
					{
						num2 = 27;
						continue;
					}
					goto IL_0785;
				case 42:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("┿ぁ㙃⥅㩇᥉㡋㝍㱏㝑", num)))
					{
						num2 = 30;
						continue;
					}
					goto IL_0553;
				case 43:
					goto IL_061C;
				case 44:
					goto IL_061C;
				case 45:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("┿ぁ㙃⥅㩇", num)))
					{
						num2 = 24;
						continue;
					}
					goto IL_0322;
				case 46:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㌿⩁⭃ㅅ\u0c47㡉⍋㹍ᑏ㵑⍓㡕", num)))
					{
						num2 = 36;
						continue;
					}
					goto IL_0127;
				case 47:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㌿⩁⭃ㅅ\u0d47㡉㹋⅍≏ὑㅓ╕⭗㭙㭛㭝", num)))
					{
						num2 = 13;
						continue;
					}
					xlsValidation.ShowError = false;
					num2 = 44;
					continue;
				case 48:
					goto IL_0553;
				case 49:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 6;
						continue;
					}
					num2 = 32;
					continue;
				case 50:
					goto IL_036C;
				case 51:
					xlsValidation.IgnoreBlank = XmlConvert.ToBoolean(A_0.Value);
					num2 = 54;
					continue;
				case 52:
					if (A_0.LocalName == RecordTableEnumerator.b("☿ⵁ㙃⭅㵇♉ⵋ籍", num))
					{
						num2 = 56;
						continue;
					}
					goto IL_0688;
				case 53:
					goto IL_0322;
				case 54:
					goto IL_04FA;
				case 55:
					goto IL_015D;
				case 56:
					goto IL_0714;
				}
				if (A_0 == null)
				{
					num2 = 10;
					continue;
				}
				num2 = 38;
				continue;
				IL_0127:
				num2 = 47;
				continue;
				IL_015D:
				num2 = 28;
				continue;
				IL_01C7:
				A_0.MoveToElement();
				num2 = 41;
				continue;
				IL_028A:
				num2 = 21;
				continue;
				IL_02FB:
				num2 = 49;
				continue;
				IL_0322:
				num2 = 42;
				continue;
				IL_036C:
				num2 = 15;
				continue;
				IL_03B3:
				num2 = 17;
				continue;
				IL_04FA:
				num2 = 45;
				continue;
				IL_0553:
				num2 = 19;
				continue;
				IL_0586:
				num2 = 23;
				continue;
				IL_0688:
				A_0.Skip();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_05C8;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				IL_061C:
				num2 = 25;
				continue;
				IL_0652:
				num2 = 5;
				continue;
				IL_0714:
				this.ᜀ(A_0, xlsValidation);
				num2 = 35;
				continue;
				IL_072D:
				num2 = 46;
			}
			IL_0122:
			throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
			IL_031D:
			goto IL_0785;
			IL_05DA:
			throw new ArgumentNullException(RecordTableEnumerator.b("\u243f㑁\u0743⥅⑇♉⥋ⵍ\u244f㭑㭓㡕", num));
			IL_070F:
			throw new XmlException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
			IL_0785:
			this.ᜀ(xlsValidation);
			A_0.Read();
			A_1.Add(xlsValidation);
			return;
		}
		}
	}

	// Token: 0x06005018 RID: 20504 RVA: 0x0031C400 File Offset: 0x0031B400
	private void ᜀ(XlsValidation A_0)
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
		sprᡣ sprᡣ = A_0.DVRecord;
		Ptg[] array = sprᡣ.\u1713();
		sprᡣ.ᜃ(sprᡣ.ᜍ() == CellDataType.User && array != null && sprᡣ.\u1714() == null && array.Length == 1 && array[0].TokenCode == FormulaToken.tStringConstant);
	}

	// Token: 0x06005019 RID: 20505 RVA: 0x0031C484 File Offset: 0x0031B484
	private void ᜀ(XmlReader A_0, XlsValidation A_1)
	{
		int num = 0;
		if (true)
		{
		}
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				if (A_1 == null)
				{
					num2 = 6;
					continue;
				}
				string localName = A_0.LocalName;
				A_0.Read();
				num2 = 7;
				continue;
			}
			case 2:
				goto IL_0092;
			case 3:
				goto IL_00DD;
			case 4:
				goto IL_004F;
			case 5:
				A_1.ᜀ(A_0.Value, this.ᜊ, true);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0139;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				break;
			case 6:
				goto IL_00F8;
			case 7:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("倵圷䠹儻䬽ⰿ⍁畃", num))
				{
					num2 = 5;
					continue;
				}
				A_1.ᜀ(A_0.Value, this.ᜊ, false);
				num2 = 3;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 4;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_004F:
		throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷嬹堻嬽㈿", num));
		IL_0092:
		IL_00DD:
		goto IL_0139;
		IL_00F8:
		throw new ArgumentNullException(RecordTableEnumerator.b("刵夷丹崻栽ℿ⹁ⵃ≅⥇㹉╋⅍㹏", num));
		IL_0139:
		A_0.Skip();
	}

	// Token: 0x0600501A RID: 20506 RVA: 0x0031C5D0 File Offset: 0x0031B5D0
	public void \u1715(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 4;
		int num2 = 12;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_013B;
			case 1:
				if (A_0.IsEmptyElement)
				{
					num2 = 11;
					continue;
				}
				goto IL_0234;
			case 2:
				goto IL_00FF;
			case 3:
				goto IL_00FA;
			case 4:
			{
				TAddr taddr = this.ᜂ(A_0.Value);
				XlsAutoFiltersCollection xlsAutoFiltersCollection;
				xlsAutoFiltersCollection.Range = A_1[taddr.FirstRow + 1, taddr.FirstCol + 1, taddr.LastRow + 1, taddr.LastCol + 1];
				num2 = 6;
				continue;
			}
			case 5:
				goto IL_0064;
			case 6:
				goto IL_009C;
			case 7:
				if (true)
				{
				}
				goto IL_013B;
			case 8:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 10;
					continue;
				}
				num2 = 9;
				continue;
			case 9:
				if (A_0.LocalName == RecordTableEnumerator.b("尹唻刽㐿❁㙃Յ❇♉㥋⍍㹏", num))
				{
					num2 = 13;
					continue;
				}
				goto IL_00FF;
			case 10:
				goto IL_0168;
			case 11:
				A_0.Read();
				num2 = 7;
				continue;
			case 13:
			{
				XlsAutoFiltersCollection xlsAutoFiltersCollection;
				this.ᜀ(A_0, xlsAutoFiltersCollection);
				num2 = 2;
				continue;
			}
			case 14:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䠹夻堽", num)))
				{
					num2 = 4;
					continue;
				}
				goto IL_009C;
			case 15:
			{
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
						num2 = 3;
						continue;
					}
				}
				bool isEmptyElement = A_0.IsEmptyElement;
				XlsAutoFiltersCollection xlsAutoFiltersCollection = (XlsAutoFiltersCollection)A_1.AutoFilters;
				num2 = 14;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			num2 = 15;
			continue;
			IL_009C:
			num2 = 1;
			continue;
			IL_00FF:
			A_0.Skip();
			num2 = 0;
			continue;
			IL_013B:
			num2 = 8;
		}
		IL_0064:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻弽\u243f❁㙃", num));
		IL_00FA:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤹吻嬽┿㙁", num));
		IL_0168:
		IL_0234:
		A_0.Skip();
	}

	// Token: 0x0600501B RID: 20507 RVA: 0x0031C818 File Offset: 0x0031B818
	private void ᜀ(XmlReader A_0, XlsAutoFiltersCollection A_1)
	{
		int num = 7;
		int num2 = 12;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				if (!A_0.MoveToAttribute(RecordTableEnumerator.b("帼倾ⵀ\u0a42⅄", num)))
				{
					num2 = 7;
					continue;
				}
				int num3 = XmlConvert.ToInt32(A_0.Value);
				XlsAutoFilter xlsAutoFilter = (XlsAutoFilter)A_1[num3];
				xlsAutoFilter.Index = num3;
				A_0.Read();
				num2 = 3;
				continue;
			}
			case 1:
				if (A_0.LocalName == RecordTableEnumerator.b("嬼嘾ⵀ㝂⁄㕆㩈", num))
				{
					num2 = 18;
					continue;
				}
				goto IL_01D9;
			case 2:
				if (A_1 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 0;
				continue;
			case 3:
				goto IL_011F;
			case 4:
				if (A_0.NodeType != XmlNodeType.EndElement)
				{
					num2 = 16;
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
					num2 = 15;
					continue;
				}
				break;
			case 5:
				goto IL_011F;
			case 6:
				goto IL_00E7;
			case 7:
				goto IL_01D7;
			case 8:
			{
				XlsAutoFilter xlsAutoFilter;
				this.ᜁ(A_0, xlsAutoFilter);
				num2 = 13;
				continue;
			}
			case 9:
				goto IL_01D9;
			case 10:
				goto IL_00E9;
			case 11:
				goto IL_01FA;
			case 13:
				goto IL_01EF;
			case 14:
				goto IL_0070;
			case 15:
				goto IL_0165;
			case 16:
				if (A_0.LocalName == RecordTableEnumerator.b("帼䨾㉀㝂⩄⩆\u0f48≊⅌㭎㑐⅒♔", num))
				{
					num2 = 8;
					continue;
				}
				goto IL_01EF;
			case 17:
			{
				XlsAutoFilter xlsAutoFilter;
				this.ᜂ(A_0, xlsAutoFilter);
				num2 = 10;
				continue;
			}
			case 18:
			{
				XlsAutoFilter xlsAutoFilter;
				this.ᜃ(A_0, xlsAutoFilter);
				num2 = 9;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 14;
				continue;
			}
			num2 = 2;
			continue;
			IL_00E9:
			num2 = 1;
			continue;
			IL_01FA:
			if (A_0.LocalName == RecordTableEnumerator.b("䤼倾ㅀ牂畄", num))
			{
				num2 = 17;
				continue;
			}
			goto IL_00E9;
			IL_011F:
			num2 = 4;
			continue;
			IL_01D9:
			A_0.Skip();
			num2 = 5;
			continue;
			IL_01EF:
			num2 = 11;
		}
		IL_0070:
		throw new ArgumentNullException(RecordTableEnumerator.b("似娾\u2040❂⁄㕆", num));
		IL_00E7:
		throw new ArgumentNullException(RecordTableEnumerator.b("尼䨾㕀ⱂ\u0344⹆╈㽊⡌㵎≐", num));
		IL_0165:
		if (true)
		{
		}
		A_0.Skip();
		return;
		IL_01D7:
		throw new spr\u23EE(RecordTableEnumerator.b("漼娾\u3040㙂ⱄ㕆ⱈ⽊浌⹎═❒❔㹖㭘⹚⥜㩞䅠ᑢѤ०䥨ժɬ\u1b6e兰Ͳݴቶ\u0a78Ṻ፼\u0b7e꾀", num));
	}

	// Token: 0x0600501C RID: 20508 RVA: 0x0031CAB4 File Offset: 0x0031BAB4
	private void ᜃ(XmlReader A_0, XlsAutoFilter A_1)
	{
		int num = 10;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 3;
				continue;
			case 1:
				goto IL_0053;
			case 2:
				goto IL_012A;
			case 3:
				if (!A_0.MoveToAttribute(RecordTableEnumerator.b("㘿⍁⡃", num)))
				{
					return;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			case 4:
				goto IL_010F;
			case 5:
			{
				A_1.IsSimple1 = true;
				XlsAutoFilterCondition xlsAutoFilterCondition = (XlsAutoFilterCondition)A_1.FirstCondition;
				xlsAutoFilterCondition.DataType = FilterDataType.String;
				xlsAutoFilterCondition.ConditionOperator = FilterConditionType.Equal;
				xlsAutoFilterCondition.String = A_0.Value;
				A_0.Skip();
				num2 = 4;
				continue;
			}
			case 7:
				if (A_0.LocalName == RecordTableEnumerator.b("☿⭁⡃㉅ⵇ㡉", num))
				{
					num2 = 0;
					continue;
				}
				return;
			case 8:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				A_0.Read();
				num2 = 7;
				continue;
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				num2 = 1;
			}
			else
			{
				num2 = 8;
			}
		}
		IL_0053:
		throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
		IL_010F:
		return;
		IL_012A:
		throw new ArgumentNullException(RecordTableEnumerator.b("ℿ㝁ぃ⥅\u0e47⍉⁋㩍㕏⁑", num));
	}

	// Token: 0x0600501D RID: 20509 RVA: 0x0031CC30 File Offset: 0x0031BC30
	private void ᜂ(XmlReader A_0, XlsAutoFilter A_1)
	{
		int num = 19;
		int num2 = 9;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_023A;
				default:
				{
					if (false)
					{
					}
					XlsAutoFilterCondition xlsAutoFilterCondition = (XlsAutoFilterCondition)A_1.FirstCondition;
					xlsAutoFilterCondition.ConditionOperator = FilterConditionType.GreaterOrEqual;
					xlsAutoFilterCondition.DataType = FilterDataType.FloatingPoint;
					xlsAutoFilterCondition.Double = XmlConvert.ToDouble(A_0.Value);
					num2 = 8;
					continue;
				}
				}
				break;
			case 1:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㽈⩊⅌", num)))
				{
					num2 = 6;
					continue;
				}
				goto IL_00E6;
			case 2:
				goto IL_0064;
			case 3:
				if (true)
				{
				}
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⽈≊⅌㭎㑐⅒\u0354㙖㕘", num)))
				{
					num2 = 0;
					continue;
				}
				return;
			case 4:
				A_1.IsTop10Percent = XmlConvert.ToBoolean(A_0.Value);
				num2 = 5;
				continue;
			case 5:
				goto IL_0069;
			case 6:
				A_1.Top10Items = XmlConvert.ToInt32(A_0.Value);
				num2 = 10;
				continue;
			case 7:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㵈⑊㵌", num)))
				{
					goto IL_023A;
				}
				goto IL_0094;
			case 8:
				return;
			case 10:
				goto IL_00E6;
			case 11:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㥈⹊㽌ⱎ㑐㵒⅔", num)))
				{
					num2 = 4;
					continue;
				}
				goto IL_0069;
			case 12:
				goto IL_0094;
			case 13:
				A_1.ShowTopItem = XmlConvert.ToBoolean(A_0.Value);
				num2 = 12;
				continue;
			case 14:
				if (A_1 == null)
				{
					num2 = 15;
					continue;
				}
				A_1.IsTop10Items = true;
				A_1.ShowTopItem = true;
				num2 = 7;
				continue;
			case 15:
				goto IL_00E1;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 14;
			continue;
			IL_0069:
			num2 = 1;
			continue;
			IL_0094:
			num2 = 11;
			continue;
			IL_00E6:
			num2 = 3;
			continue;
			IL_023A:
			num2 = 13;
		}
		IL_0064:
		throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊ⱌ⭎㑐⅒", num));
		IL_00E1:
		throw new ArgumentNullException(RecordTableEnumerator.b("⡈㹊㥌⁎ᝐ㩒㥔⍖㱘⥚", num));
	}

	// Token: 0x0600501E RID: 20510 RVA: 0x0031CE88 File Offset: 0x0031BE88
	private void ᜁ(XmlReader A_0, XlsAutoFilter A_1)
	{
		int num = 9;
		int num2 = 10;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00AD;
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
					A_1.IsAnd = XmlConvert.ToBoolean(A_0.Value);
					break;
				}
				num2 = 7;
				continue;
			case 2:
				if (A_0.LocalName == RecordTableEnumerator.b("尾㑀あㅄ⡆⑈\u0d4a\u244c⍎═㙒❔", num))
				{
					num2 = 3;
					continue;
				}
				goto IL_00AD;
			case 3:
				this.ᜀ(A_0, A_1);
				num2 = 0;
				continue;
			case 4:
				if (A_1 == null)
				{
					num2 = 5;
					continue;
				}
				num2 = 8;
				continue;
			case 5:
				goto IL_00A8;
			case 6:
				goto IL_0114;
			case 7:
				goto IL_0078;
			case 8:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("帾⽀❂", num)))
				{
					num2 = 1;
					continue;
				}
				goto IL_0078;
			case 9:
				goto IL_005C;
			case 11:
				return;
			case 12:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 11;
					continue;
				}
				num2 = 2;
				continue;
			case 13:
				goto IL_0114;
			}
			if (A_0 == null)
			{
				num2 = 9;
				continue;
			}
			num2 = 4;
			continue;
			IL_0078:
			A_0.Read();
			num2 = 13;
			continue;
			IL_00AD:
			A_0.Skip();
			num2 = 6;
			continue;
			IL_0114:
			num2 = 12;
		}
		IL_005C:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䴾⑀≂⅄≆㭈", num));
		IL_00A8:
		throw new ArgumentNullException(RecordTableEnumerator.b("帾㑀㝂⩄ņ⁈❊㥌⩎⍐", num));
	}

	// Token: 0x0600501F RID: 20511 RVA: 0x0031D050 File Offset: 0x0031C050
	private void ᜀ(XmlReader A_0, XlsAutoFilter A_1)
	{
		int num = 14;
		int num2 = 3;
		for (;;)
		{
			XlsAutoFilterCondition xlsAutoFilterCondition;
			XlsAutoFilterCondition xlsAutoFilterCondition2;
			switch (num2)
			{
			case 0:
				return;
			case 1:
				if (!A_1.HasFirstCondition)
				{
					num2 = 6;
					continue;
				}
				num2 = 7;
				continue;
			case 2:
				goto IL_0078;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00AE;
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
					num2 = 11;
					continue;
				}
				num2 = 1;
				continue;
			case 5:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㉃❅⑇", num)))
				{
					num2 = 9;
					continue;
				}
				return;
			case 6:
				num2 = 13;
				continue;
			case 7:
				xlsAutoFilterCondition = (XlsAutoFilterCondition)A_1.FirstCondition;
				goto IL_011C;
			case 8:
				goto IL_00CF;
			case 9:
				if (true)
				{
				}
				xlsAutoFilterCondition2.String = A_0.Value;
				xlsAutoFilterCondition2.DataType = FilterDataType.String;
				num2 = 0;
				continue;
			case 10:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⭃㙅ⵇ㡉ⵋ㩍㽏⁑", num)))
				{
					num2 = 12;
					continue;
				}
				goto IL_00CF;
			case 11:
				goto IL_00CA;
			case 12:
				xlsAutoFilterCondition2.ConditionOperator = this.ᜁ(A_0.Value);
				num2 = 8;
				continue;
			case 13:
				xlsAutoFilterCondition = (XlsAutoFilterCondition)A_1.SecondCondition;
				goto IL_011C;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			IL_00AE:
			num2 = 4;
			continue;
			IL_00CF:
			num2 = 5;
			continue;
			IL_011C:
			xlsAutoFilterCondition2 = xlsAutoFilterCondition;
			xlsAutoFilterCondition2.ConditionOperator = FilterConditionType.Equal;
			num2 = 10;
		}
		IL_0078:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
		IL_00CA:
		throw new ArgumentNullException(RecordTableEnumerator.b("╃㍅㱇╉\u0a4b❍㱏♑ㅓ\u2455", num));
	}

	// Token: 0x06005020 RID: 20512 RVA: 0x0031D230 File Offset: 0x0031C230
	internal List<Color> ᜪ(XmlReader A_0)
	{
		int num = 2;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 11;
					continue;
				}
				A_0.Read();
				num2 = 14;
				continue;
			case 1:
				goto IL_0105;
			case 2:
				if (A_0.LocalName != RecordTableEnumerator.b("䰷刹夻匽┿", num))
				{
					goto IL_01E4;
				}
				num2 = 6;
				continue;
			case 3:
				goto IL_00CA;
			case 4:
				goto IL_006C;
			case 6:
				if (A_0.IsEmptyElement)
				{
					num2 = 10;
					continue;
				}
				A_0.Read();
				num2 = 1;
				continue;
			case 7:
				if (A_0.NodeType != XmlNodeType.EndElement)
				{
					num2 = 8;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01E4;
				default:
					if (false)
					{
					}
					num2 = 12;
					continue;
				}
				break;
			case 8:
				if (A_0.LocalName == RecordTableEnumerator.b("䰷刹夻匽┿\u0741⡃⍅╇⽉≋㩍⍏", num))
				{
					num2 = 9;
					continue;
				}
				goto IL_00CA;
			case 9:
				this.ᜌ = this.ᜥ(A_0);
				num2 = 3;
				continue;
			case 10:
				goto IL_01B9;
			case 11:
				num2 = 2;
				continue;
			case 12:
				goto IL_014E;
			case 13:
				goto IL_0105;
			case 14:
				goto IL_00A6;
			case 15:
				goto IL_01EF;
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				num2 = 4;
				continue;
			}
			IL_00A6:
			num2 = 0;
			continue;
			IL_00CA:
			A_0.Skip();
			num2 = 13;
			continue;
			IL_0105:
			num2 = 7;
			continue;
			IL_01E4:
			num2 = 15;
		}
		IL_006C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
		IL_014E:
		this.ᜉ.MajorFonts = this.ᜏ;
		this.ᜉ.MinorFonts = this.ᜐ;
		return this.ᜌ;
		IL_01B9:
		return null;
		IL_01EF:
		throw new XmlException(RecordTableEnumerator.b("䨷弹崻娽┿ぁ", num));
	}

	// Token: 0x06005021 RID: 20513 RVA: 0x0031D45C File Offset: 0x0031C45C
	internal List<Color> ᜥ(XmlReader A_0)
	{
		int num = 10;
		int num2 = 16;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 11;
					continue;
				}
				A_0.Skip();
				num2 = 5;
				continue;
			case 1:
				if (A_0.NodeType != XmlNodeType.EndElement)
				{
					num2 = 0;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01A2;
				default:
					if (false)
					{
					}
					num2 = 4;
					continue;
				}
				break;
			case 2:
				num2 = 10;
				continue;
			case 3:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_0103;
			}
			case 4:
			{
				List<Color> list;
				return list;
			}
			case 5:
				goto IL_0103;
			case 6:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("☿ⵁ⩃㉅ᭇ⥉\u244b⭍㵏㝑", num)))
				{
					num2 = 18;
					continue;
				}
				this.ᜅ(A_0);
				goto IL_01A2;
			}
			case 7:
				goto IL_0103;
			case 8:
				goto IL_00F4;
			case 9:
				goto IL_0103;
			case 10:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("⌿⹁㙃ᕅ⭇≉⥋⍍㕏", num)))
				{
					num2 = 15;
					continue;
				}
				List<Color> list = this.ᜀ(A_0, out this.ᜍ);
				num2 = 13;
				continue;
			}
			case 11:
				num2 = 3;
				continue;
			case 12:
				goto IL_0070;
			case 13:
				goto IL_0103;
			case 14:
			{
				if (A_0.IsEmptyElement)
				{
					num2 = 8;
					continue;
				}
				List<Color> list = new List<Color>();
				A_0.Read();
				num2 = 17;
				continue;
			}
			case 15:
				num2 = 6;
				continue;
			case 17:
				goto IL_0103;
			case 18:
				num2 = 7;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 12;
				continue;
			}
			num2 = 14;
			continue;
			IL_0103:
			if (true)
			{
			}
			num2 = 1;
			continue;
			IL_01A2:
			num2 = 9;
		}
		IL_0070:
		throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
		IL_00F4:
		return null;
	}

	// Token: 0x06005022 RID: 20514 RVA: 0x0031D688 File Offset: 0x0031C688
	private void ᜅ(XmlReader A_0)
	{
		int num = 8;
		int num2 = 11;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0086;
			case 1:
				num2 = 12;
				continue;
			case 2:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("匽⤿ⱁ⭃㑅\u0e47╉≋㩍", num)))
				{
					num2 = 10;
					continue;
				}
				this.ᜁ(A_0, out this.ᜐ);
				num2 = 0;
				continue;
			}
			case 3:
				goto IL_0198;
			case 4:
				return;
			case 5:
				goto IL_010F;
			case 6:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 1;
					continue;
				}
				goto IL_0198;
			}
			case 7:
				goto IL_010F;
			case 8:
				goto IL_006C;
			case 9:
				goto IL_010F;
			case 10:
				num2 = 3;
				continue;
			case 12:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("匽ℿ⡁⭃㑅\u0e47╉≋㩍", num)))
				{
					num2 = 14;
					continue;
				}
				this.ᜀ(A_0, out this.ᜏ);
				num2 = 7;
				continue;
			}
			case 13:
				if (A_0.NodeType != XmlNodeType.EndElement)
				{
					num2 = 17;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0086;
				default:
					if (false)
					{
					}
					num2 = 4;
					continue;
				}
				break;
			case 14:
				num2 = 2;
				continue;
			case 15:
				goto IL_010F;
			case 16:
				num2 = 6;
				continue;
			case 17:
				if (true)
				{
				}
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 16;
					continue;
				}
				A_0.Skip();
				num2 = 9;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 8;
				continue;
			}
			A_0.Read();
			num2 = 15;
			continue;
			IL_010F:
			num2 = 13;
			continue;
			IL_0086:
			goto IL_010F;
			IL_0198:
			A_0.Skip();
			num2 = 5;
		}
		IL_006C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
	}

	// Token: 0x06005023 RID: 20515 RVA: 0x0031D89C File Offset: 0x0031C89C
	private void ᜁ(XmlReader A_0, out Dictionary<string, XlsFont> A_1)
	{
		int num = 9;
		int num2 = 4;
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
				goto IL_00EC;
			}
			case 1:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("尾㉀", num)))
				{
					num2 = 15;
					continue;
				}
				XlsFont xlsFont = this.ᜩ(A_0);
				A_1.Add(RecordTableEnumerator.b("尾㉀", num), xlsFont);
				num2 = 19;
				continue;
			}
			case 2:
				num2 = 1;
				continue;
			case 3:
				goto IL_014A;
			case 5:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("匾\u2040㝂ⱄ⥆", num)))
				{
					num2 = 7;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0085;
				default:
				{
					if (false)
					{
					}
					XlsFont xlsFont = this.ᜩ(A_0);
					A_1.Add(RecordTableEnumerator.b("匾\u2040㝂ⱄ⥆", num), xlsFont);
					num2 = 6;
					continue;
				}
				}
				break;
			}
			case 6:
				goto IL_014A;
			case 7:
				num2 = 10;
				continue;
			case 8:
				goto IL_016D;
			case 9:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 13;
					continue;
				}
				A_0.Skip();
				num2 = 3;
				continue;
			case 10:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("娾\u2040", num)))
				{
					num2 = 2;
					continue;
				}
				XlsFont xlsFont = this.ᜩ(A_0);
				A_1.Add(RecordTableEnumerator.b("娾\u2040", num), xlsFont);
				num2 = 20;
				continue;
			}
			case 11:
				goto IL_014A;
			case 12:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 8;
					continue;
				}
				num2 = 9;
				continue;
			case 13:
				num2 = 0;
				continue;
			case 14:
				goto IL_00EC;
			case 15:
				num2 = 14;
				continue;
			case 16:
				goto IL_014A;
			case 17:
				num2 = 5;
				continue;
			case 18:
				goto IL_0085;
			case 19:
				goto IL_014A;
			case 20:
				goto IL_014A;
			}
			if (A_0 == null)
			{
				num2 = 18;
				continue;
			}
			A_0.Read();
			A_1 = new Dictionary<string, XlsFont>();
			num2 = 16;
			continue;
			IL_00EC:
			A_0.Skip();
			num2 = 11;
			continue;
			IL_014A:
			num2 = 12;
		}
		IL_0085:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴾⑀≂⅄≆㭈", num));
		IL_016D:
		if (true)
		{
		}
		A_0.Read();
	}

	// Token: 0x06005024 RID: 20516 RVA: 0x0031DB58 File Offset: 0x0031CB58
	private void ᜀ(XmlReader A_0, out Dictionary<string, XlsFont> A_1)
	{
		int num = 1;
		int num2 = 20;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 19;
				continue;
			case 1:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("嬶堸伺吼儾", num)))
				{
					num2 = 0;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0085;
				default:
				{
					if (false)
					{
					}
					XlsFont xlsFont = this.ᜩ(A_0);
					A_1.Add(RecordTableEnumerator.b("嬶䴸", num), xlsFont);
					num2 = 8;
					continue;
				}
				}
				break;
			}
			case 2:
				goto IL_014A;
			case 3:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("吶䨸", num)))
				{
					num2 = 15;
					continue;
				}
				XlsFont xlsFont = this.ᜩ(A_0);
				A_1.Add(RecordTableEnumerator.b("吶䨸", num), xlsFont);
				num2 = 11;
				continue;
			}
			case 4:
				num2 = 1;
				continue;
			case 5:
				goto IL_00EC;
			case 6:
				goto IL_014A;
			case 7:
				num2 = 14;
				continue;
			case 8:
				goto IL_014A;
			case 9:
				goto IL_014A;
			case 10:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 7;
					continue;
				}
				A_0.Skip();
				num2 = 2;
				continue;
			case 11:
				goto IL_014A;
			case 12:
				goto IL_0085;
			case 13:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 17;
					continue;
				}
				num2 = 10;
				continue;
			case 14:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 4;
					continue;
				}
				goto IL_00EC;
			}
			case 15:
				num2 = 5;
				continue;
			case 16:
				goto IL_014A;
			case 17:
				goto IL_016D;
			case 18:
				num2 = 3;
				continue;
			case 19:
			{
				if (true)
				{
				}
				string localName;
				if (!(localName == RecordTableEnumerator.b("制堸", num)))
				{
					num2 = 18;
					continue;
				}
				XlsFont xlsFont = this.ᜩ(A_0);
				A_1.Add(RecordTableEnumerator.b("制堸", num), xlsFont);
				num2 = 6;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 12;
				continue;
			}
			A_0.Read();
			A_1 = new Dictionary<string, XlsFont>();
			num2 = 16;
			continue;
			IL_00EC:
			A_0.Skip();
			num2 = 9;
			continue;
			IL_014A:
			num2 = 13;
		}
		IL_0085:
		throw new ArgumentNullException(RecordTableEnumerator.b("䔶尸娺夼娾㍀", num));
		IL_016D:
		A_0.Read();
	}

	// Token: 0x06005025 RID: 20517 RVA: 0x0031DE14 File Offset: 0x0031CE14
	internal XlsFont ᜩ(XmlReader A_0)
	{
		int num = 7;
		XlsFont xlsFont;
		for (;;)
		{
			xlsFont = null;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return xlsFont;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						xlsFont = (XlsFont)this.ᜉ.CreateFont(null, false);
						xlsFont.FontName = A_0.Value;
						num2 = 2;
						continue;
					}
					break;
				case 1:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䤼䘾ㅀ♂⍄♆⩈⹊", num)))
					{
						num2 = 0;
						continue;
					}
					return xlsFont;
				case 2:
					return xlsFont;
				}
				break;
			}
		}
		return xlsFont;
	}

	// Token: 0x06005026 RID: 20518 RVA: 0x0031DEC4 File Offset: 0x0031CEC4
	internal List<Color> ᜀ(XmlReader A_0, out Dictionary<string, Color> A_1)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 20;
			List<Color> list;
			for (;;)
			{
				Color color;
				string localName;
				switch (num2)
				{
				case 0:
					goto IL_0152;
				case 1:
					goto IL_03D2;
				case 2:
				{
					int num3;
					if (num3 >= list.Count)
					{
						num2 = 16;
						continue;
					}
					num2 = 4;
					continue;
				}
				case 3:
					color = spr\u1D39.ᜀ(A_0.Value);
					goto IL_00DE;
				case 4:
				{
					int num3;
					if (SystemColors.WindowText == list[num3])
					{
						num2 = 17;
						continue;
					}
					num3++;
					num2 = 12;
					continue;
				}
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DE;
					default:
						if (false)
						{
						}
						goto IL_023D;
					}
					break;
				case 6:
					if (A_0.LocalName == RecordTableEnumerator.b("䤹主夽∿Ł⡃㑅", num))
					{
						num2 = 8;
						continue;
					}
					num2 = 19;
					continue;
				case 7:
				{
					list.Reverse(0, 2);
					list.Reverse(2, 2);
					int num3 = 0;
					num2 = 5;
					continue;
				}
				case 8:
					num2 = 11;
					continue;
				case 9:
					goto IL_0152;
				case 10:
					if (A_0.IsEmptyElement)
					{
						num2 = 1;
						continue;
					}
					A_0.Read();
					list = new List<Color>();
					A_1 = new Dictionary<string, Color>();
					num2 = 0;
					continue;
				case 11:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䰹崻刽", num)))
					{
						num2 = 18;
						continue;
					}
					goto IL_02F6;
				case 12:
					goto IL_023D;
				case 13:
					goto IL_0349;
				case 14:
					goto IL_0152;
				case 15:
					num2 = 25;
					continue;
				case 16:
					goto IL_0261;
				case 17:
				{
					int num3;
					this.ᜎ = new int?(num3);
					num2 = 27;
					continue;
				}
				case 18:
					color = spr\u1D39.ᜀ(int.Parse(A_0.Value, NumberStyles.HexNumber));
					num2 = 28;
					continue;
				case 19:
					if (A_0.LocalName == RecordTableEnumerator.b("䤹䔻䴽\u033f⹁㙃", num))
					{
						num2 = 15;
						continue;
					}
					goto IL_0349;
				case 21:
					goto IL_00B6;
				case 22:
					goto IL_0349;
				case 23:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 26;
						continue;
					}
					A_0.Skip();
					num2 = 14;
					continue;
				case 24:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 7;
						continue;
					}
					if (true)
					{
					}
					num2 = 23;
					continue;
				case 25:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䰹崻刽", num)))
					{
						num2 = 3;
						continue;
					}
					goto IL_03D7;
				case 26:
					localName = A_0.LocalName;
					A_0.Read();
					color = spr\u1D39.ᜀ;
					num2 = 6;
					continue;
				case 27:
					goto IL_0238;
				case 28:
					goto IL_02F6;
				case 29:
					goto IL_03D7;
				}
				if (A_0 == null)
				{
					num2 = 21;
					continue;
				}
				A_1 = null;
				num2 = 10;
				continue;
				IL_00DE:
				num2 = 29;
				continue;
				IL_0152:
				num2 = 24;
				continue;
				IL_023D:
				num2 = 2;
				continue;
				IL_02F6:
				A_0.Skip();
				num2 = 13;
				continue;
				IL_0349:
				list.Add(color);
				this.ᜍ.Add(localName, color);
				A_0.Skip();
				num2 = 9;
				continue;
				IL_03D7:
				A_0.Skip();
				num2 = 22;
			}
			IL_00B6:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻弽\u243f❁㙃", num));
			IL_0238:
			IL_0261:
			goto IL_03EE;
			IL_03D2:
			return null;
			IL_03EE:
			this.ᜍ.Add(RecordTableEnumerator.b("丹䐻༽", num), list[1]);
			this.ᜍ.Add(RecordTableEnumerator.b("丹䐻ఽ", num), list[3]);
			A_0.Read();
			return list;
		}
		}
	}

	// Token: 0x06005027 RID: 20519 RVA: 0x0031E308 File Offset: 0x0031D308
	public List<spr\u21A7> ᜣ(XmlReader A_0)
	{
		int num = 14;
		int num2 = 2;
		List<spr\u21A7> list;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.NodeType != XmlNodeType.None)
				{
					num2 = 9;
					continue;
				}
				return list;
			case 1:
				goto IL_0089;
			case 3:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 6;
					continue;
				}
				num2 = 4;
				continue;
			case 4:
				if (A_0.LocalName == RecordTableEnumerator.b("⁃㹅⹇", num))
				{
					if (true)
					{
					}
					num2 = 12;
					continue;
				}
				A_0.Skip();
				num2 = 10;
				continue;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0089;
				default:
					goto IL_018E;
				}
				break;
			case 6:
				goto IL_013C;
			case 7:
				goto IL_011C;
			case 8:
				goto IL_0058;
			case 9:
				num2 = 11;
				continue;
			case 10:
				goto IL_011C;
			case 11:
				goto IL_011C;
			case 12:
				list.Add(this.ᜄ(A_0));
				num2 = 7;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 8;
				continue;
			}
			num2 = 1;
			continue;
			IL_0089:
			if (A_0.LocalName != RecordTableEnumerator.b("⁃㹅⹇㥉", num))
			{
				num2 = 5;
				continue;
			}
			list = new List<spr\u21A7>();
			A_0.Read();
			num2 = 0;
			continue;
			IL_011C:
			num2 = 3;
		}
		IL_0058:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
		IL_013C:
		return list;
		IL_018E:
		if (false)
		{
		}
		throw new XmlException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
	}

	// Token: 0x06005028 RID: 20520 RVA: 0x0031E4C0 File Offset: 0x0031D4C0
	private spr\u21A7 ᜄ(XmlReader A_0)
	{
		int num = 16;
		int num2 = 11;
		spr\u21A7 spr_u21A;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("⁅❇⑉㡋", num)))
				{
					num2 = 5;
					continue;
				}
				spr_u21A.ᜀ(this.\u1714(A_0));
				A_0.Skip();
				num2 = 8;
				continue;
			}
			case 1:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("⑅❇㡉⡋⭍≏", num)))
				{
					num2 = 12;
					continue;
				}
				spr_u21A.ᜀ(this.ᜈ(A_0));
				num2 = 3;
				continue;
			}
			case 2:
				goto IL_0129;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01CF;
				default:
					if (false)
					{
					}
					goto IL_0129;
				}
				break;
			case 4:
				goto IL_0129;
			case 5:
				goto IL_01CF;
			case 6:
				num2 = 14;
				continue;
			case 7:
				goto IL_00D3;
			case 8:
				goto IL_0129;
			case 9:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 13;
					continue;
				}
				num2 = 16;
				continue;
			case 10:
				goto IL_0129;
			case 12:
				num2 = 7;
				continue;
			case 13:
				goto IL_014C;
			case 14:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("⁅ⅇ♉⁋", num)))
				{
					num2 = 17;
					continue;
				}
				spr_u21A.ᜀ(this.ᜁ(A_0, false));
				A_0.Skip();
				if (true)
				{
				}
				num2 = 4;
				continue;
			}
			case 15:
				goto IL_0079;
			case 16:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 6;
					continue;
				}
				goto IL_00D3;
			}
			case 17:
				num2 = 0;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 15;
				continue;
			}
			spr_u21A = new spr\u21A7();
			A_0.Read();
			num2 = 2;
			continue;
			IL_00D3:
			A_0.Skip();
			num2 = 10;
			continue;
			IL_0129:
			num2 = 9;
			continue;
			IL_01CF:
			num2 = 1;
		}
		IL_0079:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⭉⡋⭍≏", num));
		IL_014C:
		A_0.Read();
		return spr_u21A;
	}

	// Token: 0x06005029 RID: 20521 RVA: 0x0031E70C File Offset: 0x0031D70C
	public void ᜀ(XmlReader A_0, XlsWorksheetConditionalFormats A_1, List<spr\u21A7> A_2)
	{
		int num = 8;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 14;
				continue;
			case 1:
			{
				XlsConditionalFormats xlsConditionalFormats;
				A_1.Add(xlsConditionalFormats);
				num2 = 15;
				continue;
			}
			case 2:
				if (A_0.LocalName == RecordTableEnumerator.b("崽⼿ⱁ⁃⽅㱇⍉⍋⁍ㅏ㹑ቓ㥕⩗㝙㵛⩝ᑟୡ\u0a63ť", num))
				{
					num2 = 5;
					continue;
				}
				A_0.Skip();
				num2 = 10;
				continue;
			case 3:
				goto IL_01DF;
			case 5:
			{
				XlsConditionalFormats xlsConditionalFormats = new XlsConditionalFormats(this.ᜉ.AppImplementation, A_1);
				bool flag = this.ᜀ(A_0, xlsConditionalFormats, A_2);
				num2 = 9;
				continue;
			}
			case 6:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 13;
					continue;
				}
				num2 = 2;
				continue;
			case 7:
				if (A_0.NodeType == XmlNodeType.None)
				{
					goto IL_00D2;
				}
				num2 = 8;
				continue;
			case 8:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				goto IL_0126;
			case 9:
			{
				bool flag;
				if (flag)
				{
					num2 = 0;
					continue;
				}
				goto IL_0126;
			}
			case 10:
				goto IL_0126;
			case 11:
				goto IL_0064;
			case 12:
				return;
			case 13:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00D2;
				default:
					goto IL_015F;
				}
				break;
			case 14:
			{
				XlsConditionalFormats xlsConditionalFormats;
				if (xlsConditionalFormats.Count != 0)
				{
					num2 = 1;
					continue;
				}
				goto IL_0126;
			}
			case 15:
				if (true)
				{
				}
				goto IL_0126;
			}
			if (A_0 == null)
			{
				num2 = 11;
				continue;
			}
			num2 = 7;
			continue;
			IL_00D2:
			num2 = 12;
			continue;
			IL_0126:
			num2 = 6;
		}
		IL_0064:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
		IL_015F:
		if (false)
		{
		}
		return;
		IL_01DF:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴽⠿❁⅃㉅\u0b47╉≋⩍㥏♑㵓㥕㙗㭙せᡝཟၡ\u0963ݥᱧᥩ", num));
	}

	// Token: 0x0600502A RID: 20522 RVA: 0x0031E8FC File Offset: 0x0031D8FC
	public bool ᜀ(XmlReader A_0, XlsConditionalFormats A_1, List<spr\u21A7> A_2)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 15;
			bool flag;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_0252;
				}
				case 1:
					num2 = 22;
					continue;
				case 2:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 10;
						continue;
					}
					num2 = 13;
					continue;
				case 3:
				{
					XlsConditionalFormats xlsConditionalFormats = null;
					WorksheetConditionalFormats worksheetConditionalFormats;
					XlsRange xlsRange;
					xlsConditionalFormats = worksheetConditionalFormats.Find(xlsRange.GetRectangles());
					num2 = 17;
					continue;
				}
				case 4:
					if (A_1 == null)
					{
						num2 = 5;
						continue;
					}
					flag = true;
					num2 = 9;
					continue;
				case 5:
					goto IL_019F;
				case 6:
				{
					XlsWorksheet xlsWorksheet;
					if (xlsWorksheet != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_01E6;
				}
				case 7:
					goto IL_0267;
				case 8:
				{
					XlsRange xlsRange;
					if (xlsRange != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_01E6;
				}
				case 9:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䴽ㄿぁ⅃⁅", num)))
					{
						goto IL_0159;
					}
					goto IL_03B8;
				case 10:
					goto IL_028C;
				case 11:
				{
					XlsWorksheet xlsWorksheet;
					XlsRange xlsRange = xlsWorksheet.GetRangeByString(A_0.Value) as XlsRange;
					num2 = 8;
					continue;
				}
				case 12:
				{
					TAddr[] array = this.ᜃ(A_0.Value);
					WorksheetConditionalFormats worksheetConditionalFormats = A_1.Parent as WorksheetConditionalFormats;
					num2 = 26;
					continue;
				}
				case 13:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 23;
						continue;
					}
					A_0.Skip();
					num2 = 20;
					continue;
				case 14:
					goto IL_03FB;
				case 16:
				{
					int num3;
					TAddr[] array2;
					if (num3 >= array2.Length)
					{
						num2 = 24;
						continue;
					}
					TAddr taddr = array2[num3];
					Rectangle rectangle = taddr.GetRectangle();
					A_1.ᜀ(rectangle);
					num3++;
					num2 = 28;
					continue;
				}
				case 17:
				{
					XlsConditionalFormats xlsConditionalFormats;
					if (xlsConditionalFormats != null)
					{
						if (true)
						{
						}
						num2 = 30;
						continue;
					}
					goto IL_01E6;
				}
				case 18:
					goto IL_01E6;
				case 19:
					this.ᜁ(A_0, A_1, A_2);
					num2 = 25;
					continue;
				case 20:
					goto IL_0267;
				case 21:
					num2 = 32;
					continue;
				case 22:
				{
					string localName;
					if (localName == RecordTableEnumerator.b("崽☿၁ㅃ⩅ⵇ", num))
					{
						num2 = 19;
						continue;
					}
					goto IL_0252;
				}
				case 23:
					num2 = 0;
					continue;
				case 24:
					goto IL_03B8;
				case 25:
					goto IL_0267;
				case 26:
				{
					WorksheetConditionalFormats worksheetConditionalFormats;
					if (worksheetConditionalFormats != null)
					{
						num2 = 27;
						continue;
					}
					goto IL_01E6;
				}
				case 27:
				{
					WorksheetConditionalFormats worksheetConditionalFormats;
					XlsWorksheet xlsWorksheet = worksheetConditionalFormats.Parent as XlsWorksheet;
					num2 = 6;
					continue;
				}
				case 28:
					goto IL_03FB;
				case 29:
					goto IL_0267;
				case 30:
				{
					XlsConditionalFormats xlsConditionalFormats;
					A_1 = xlsConditionalFormats;
					flag = false;
					num2 = 18;
					continue;
				}
				case 31:
					goto IL_02FE;
				case 32:
					if (A_0.LocalName != RecordTableEnumerator.b("崽⼿ⱁ⁃⽅㱇⍉⍋⁍ㅏ㹑ቓ㥕⩗㝙㵛⩝ᑟୡ\u0a63ť", num))
					{
						num2 = 31;
						continue;
					}
					num2 = 4;
					continue;
				}
				if (A_0 != null)
				{
					num2 = 21;
					continue;
				}
				goto IL_03E7;
				IL_0159:
				num2 = 12;
				continue;
				IL_01E6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0159;
				default:
				{
					if (false)
					{
					}
					TAddr[] array;
					TAddr[] array2 = array;
					int num3 = 0;
					num2 = 14;
					continue;
				}
				}
				IL_0252:
				A_0.Read();
				num2 = 29;
				continue;
				IL_0267:
				num2 = 2;
				continue;
				IL_03B8:
				A_0.Read();
				num2 = 7;
				continue;
				IL_03FB:
				num2 = 16;
			}
			IL_019F:
			throw new ArgumentNullException(RecordTableEnumerator.b("崽⼿ⱁ⁃⽅㱇⍉⍋⁍ㅏ㹑ቓ㥕⩗㝙㵛⩝\u135f", num));
			IL_028C:
			A_0.Read();
			return flag;
			IL_02FE:
			IL_03E7:
			throw new ArgumentException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
		}
		}
	}

	// Token: 0x0600502B RID: 20523 RVA: 0x0031ED34 File Offset: 0x0031DD34
	public void ᜁ(XmlReader A_0, XlsConditionalFormats A_1, List<spr\u21A7> A_2)
	{
		int num = 10;
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = false;
				bool flag2 = false;
				ConditionalFormatType conditionalFormatType = ConditionalFormatType.CellValue;
				ComparisonOperatorType comparisonOperatorType = ComparisonOperatorType.Between;
				int num2 = 1;
				for (;;)
				{
					sprᲖ sprᲖ;
					switch (num2)
					{
					case 0:
						comparisonOperatorType = this.ᜀ(A_0.Value, out flag2);
						num2 = 2;
						continue;
					case 1:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("㐿㭁㑃⍅", num)))
						{
							if (true)
							{
							}
							num2 = 7;
							continue;
						}
						goto IL_00E2;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00BD;
						default:
							if (false)
							{
							}
							goto IL_00C2;
						}
						break;
					case 3:
						return;
					case 4:
						if (flag2)
						{
							num2 = 6;
							continue;
						}
						goto IL_0112;
					case 5:
						sprᲖ = A_1.AddCondition() as sprᲖ;
						sprᲖ.FormatType = conditionalFormatType;
						num2 = 4;
						continue;
					case 6:
						goto IL_00BD;
					case 7:
						conditionalFormatType = this.ᜁ(A_0.Value, out flag);
						num2 = 8;
						continue;
					case 8:
						goto IL_00E2;
					case 9:
						goto IL_0112;
					case 10:
						if (flag)
						{
							num2 = 5;
							continue;
						}
						return;
					case 11:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("⼿㉁⅃㑅⥇㹉⍋㱍", num)))
						{
							num2 = 0;
							continue;
						}
						goto IL_00C2;
					}
					break;
					IL_00BD:
					sprᲖ.Operator = comparisonOperatorType;
					num2 = 9;
					continue;
					IL_00C2:
					num2 = 10;
					continue;
					IL_00E2:
					num2 = 11;
					continue;
					IL_0112:
					this.ᜀ(A_0, sprᲖ, A_2);
					num2 = 3;
				}
			}
			return;
		}
	}

	// Token: 0x0600502C RID: 20524 RVA: 0x0031EEE4 File Offset: 0x0031DEE4
	private void ᜀ(XmlReader A_0, sprᲖ A_1, List<spr\u21A7> A_2)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_0247;
				case 2:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 3;
						continue;
					}
					num2 = 18;
					continue;
				case 3:
					goto IL_026C;
				case 4:
					num2 = 9;
					continue;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0221;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 22;
						continue;
					}
					break;
				case 6:
					A_0.Read();
					num2 = 15;
					continue;
				case 7:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 28;
						continue;
					}
					goto IL_0232;
				}
				case 8:
					num2 = 16;
					continue;
				case 9:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("ⱇ⭉㡋⽍\u124f㍑♓", num)))
					{
						num2 = 5;
						continue;
					}
					XlsConditionalFormat xlsConditionalFormat;
					this.ᜀ(A_0, xlsConditionalFormat.InnerDataBar, xlsConditionalFormat.Workbook);
					num2 = 1;
					continue;
				}
				case 10:
				{
					int num3 = XmlConvert.ToInt32(A_0.Value);
					spr\u21A7 spr_u21A = A_2[num3];
					spr_u21A.ᜀ(A_1);
					num2 = 14;
					continue;
				}
				case 11:
					goto IL_0247;
				case 12:
					goto IL_0247;
				case 13:
					goto IL_03B5;
				case 14:
					goto IL_020A;
				case 15:
					goto IL_0247;
				case 16:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("⭇╉⁋⅍≏ő㝓㝕㑗㽙", num)))
					{
						num2 = 21;
						continue;
					}
					XlsConditionalFormat xlsConditionalFormat;
					this.ᜀ(A_0, xlsConditionalFormat.ColorScale.Wrapped, xlsConditionalFormat.Workbook);
					num2 = 11;
					continue;
				}
				case 17:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("ⱇ㉉⩋ݍ㑏", num)))
					{
						num2 = 10;
						continue;
					}
					goto IL_020A;
				case 18:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 20;
						continue;
					}
					A_0.Read();
					num2 = 12;
					continue;
				case 19:
					if (!A_0.IsEmptyElement)
					{
						goto IL_0221;
					}
					goto IL_03FA;
				case 20:
				{
					XlsConditionalFormat xlsConditionalFormat = (XlsConditionalFormat)A_1;
					num2 = 7;
					continue;
				}
				case 21:
					num2 = 25;
					continue;
				case 22:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("ⅇ⥉⍋⁍\u034f㝑⁓", num)))
					{
						num2 = 8;
						continue;
					}
					XlsConditionalFormat xlsConditionalFormat;
					this.ᜀ(A_0, xlsConditionalFormat.IconSet.Wrapped, xlsConditionalFormat.Workbook);
					num2 = 23;
					continue;
				}
				case 23:
					goto IL_0247;
				case 24:
					goto IL_0247;
				case 25:
					goto IL_0232;
				case 26:
					goto IL_00BA;
				case 27:
					goto IL_0247;
				case 28:
					num2 = 30;
					continue;
				case 29:
					if (A_1 == null)
					{
						num2 = 13;
						continue;
					}
					num2 = 17;
					continue;
				case 30:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("⹇╉㹋⍍╏㹑㕓", num)))
					{
						num2 = 4;
						continue;
					}
					XlsConditionalFormat xlsConditionalFormat;
					this.ᜀ(A_0, xlsConditionalFormat);
					num2 = 27;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 26;
					continue;
				}
				num2 = 29;
				continue;
				IL_020A:
				num2 = 19;
				continue;
				IL_0221:
				num2 = 6;
				continue;
				IL_0232:
				A_0.Read();
				num2 = 24;
				continue;
				IL_0247:
				num2 = 2;
			}
			IL_00BA:
			throw new ArgumentNullException(RecordTableEnumerator.b("㩇⽉ⵋ⩍㕏⁑", num));
			IL_026C:
			goto IL_03FA;
			IL_03B5:
			throw new ArgumentNullException(RecordTableEnumerator.b("⭇╉≋ࡍ㽏⁑㥓㝕ⱗ", num));
			IL_03FA:
			A_0.Read();
			return;
		}
		}
	}

	// Token: 0x0600502D RID: 20525 RVA: 0x0031F2F4 File Offset: 0x0031E2F4
	private void ᜀ(XmlReader A_0, IColorScale A_1, XlsWorkbook A_2)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 22;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0098;
				case 1:
					goto IL_01E3;
				case 2:
				{
					A_0.Read();
					int num3 = 0;
					num2 = 1;
					continue;
				}
				case 3:
					num2 = 9;
					continue;
				case 4:
					goto IL_014E;
				case 5:
					if (!A_0.IsEmptyElement)
					{
						num2 = 2;
						continue;
					}
					goto IL_030C;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num2 = 15;
						continue;
					}
					break;
				case 7:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("帼夾㝀ⱂ", num)))
					{
						num2 = 6;
						continue;
					}
					spr\u24B3 spr_u24B = new spr\u24B3();
					this.ᜀ(A_0, A_2, spr_u24B);
					IList<IColorConditionValue> criteria;
					criteria.Add(spr_u24B);
					num2 = 23;
					continue;
				}
				case 8:
					goto IL_0117;
				case 9:
					goto IL_011C;
				case 10:
					goto IL_0205;
				case 11:
					goto IL_01E3;
				case 12:
					if (A_1 == null)
					{
						num2 = 4;
						continue;
					}
					num2 = 18;
					continue;
				case 13:
					goto IL_01E3;
				case 14:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 10;
						continue;
					}
					num2 = 16;
					continue;
				case 15:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("帼倾ⵀⱂ㝄", num)))
					{
						num2 = 3;
						continue;
					}
					int num3;
					IList<IColorConditionValue> criteria;
					criteria[num3].FormatColor = this.ᜏ(A_0).ᜁ(A_2);
					num3++;
					num2 = 20;
					continue;
				}
				case 16:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 17;
						continue;
					}
					A_0.Read();
					num2 = 11;
					continue;
				case 17:
					num2 = 19;
					continue;
				case 18:
				{
					if (A_0.LocalName != RecordTableEnumerator.b("帼倾ⵀⱂ㝄ᑆ⩈⩊⅌⩎", num))
					{
						num2 = 8;
						continue;
					}
					IList<IColorConditionValue> criteria = A_1.Criteria;
					criteria.Clear();
					num2 = 5;
					continue;
				}
				case 19:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						if (true)
						{
						}
						num2 = 21;
						continue;
					}
					goto IL_011C;
				}
				case 20:
					goto IL_01E3;
				case 21:
					num2 = 7;
					continue;
				case 23:
					goto IL_01E3;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 12;
				continue;
				IL_011C:
				A_0.Skip();
				num2 = 13;
				continue;
				IL_01E3:
				num2 = 14;
			}
			IL_0098:
			throw new ArgumentNullException(RecordTableEnumerator.b("似娾\u2040❂⁄㕆", num));
			IL_0117:
			throw new XmlException();
			IL_014E:
			throw new ArgumentNullException(RecordTableEnumerator.b("帼倾ⵀⱂ㝄ᑆ⩈⩊⅌⩎", num));
			IL_0205:
			IL_030C:
			A_0.Read();
			return;
		}
		}
	}

	// Token: 0x0600502E RID: 20526 RVA: 0x0031F614 File Offset: 0x0031E614
	private void ᜀ(XmlReader A_0, spr\u24CD A_1, IWorkbook A_2)
	{
		int num = 4;
		int num2 = 29;
		for (;;)
		{
			sprἫ sprἫ;
			int num3;
			switch (num2)
			{
			case 0:
				A_1.ᜀ(sprἫ);
				num2 = 35;
				continue;
			case 1:
				goto IL_014A;
			case 2:
				if (num3 == 0)
				{
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				num2 = 22;
				continue;
			case 3:
				goto IL_01CC;
			case 4:
				goto IL_031C;
			case 5:
				goto IL_0245;
			case 6:
				num2 = 33;
				continue;
			case 7:
				goto IL_0437;
			case 8:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("夹医刽⼿ぁ", num)))
				{
					num2 = 9;
					continue;
				}
				A_1.ᜀ(this.ᜏ(A_0).ᜁ(A_2));
				num2 = 28;
				continue;
			}
			case 9:
				num2 = 3;
				continue;
			case 10:
				goto IL_0245;
			case 11:
				A_1.ᜁ(XmlConvert.ToInt32(A_0.Value));
				num2 = 26;
				continue;
			case 12:
				goto IL_0245;
			case 13:
				A_1.ᜀ(XmlConvert.ToInt32(A_0.Value));
				num2 = 14;
				continue;
			case 14:
				goto IL_02A8;
			case 15:
				if (!A_0.IsEmptyElement)
				{
					num2 = 25;
					continue;
				}
				goto IL_0487;
			case 16:
				if (A_0.LocalName != RecordTableEnumerator.b("帹崻䨽ℿA╃㑅", num))
				{
					num2 = 38;
					continue;
				}
				num2 = 37;
				continue;
			case 17:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 31;
					continue;
				}
				num2 = 18;
				continue;
			case 18:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 6;
					continue;
				}
				A_0.Read();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0317;
				default:
					if (false)
					{
					}
					num2 = 10;
					continue;
				}
				break;
			case 19:
				goto IL_0317;
			case 20:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("圹崻䘽\u0c3f❁⩃ⅅ㱇≉", num)))
				{
					num2 = 11;
					continue;
				}
				goto IL_036F;
			case 21:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䤹吻儽㜿ᑁ╃⩅㵇⽉", num)))
				{
					num2 = 23;
					continue;
				}
				goto IL_031C;
			case 22:
				if (num3 == 1)
				{
					num2 = 19;
					continue;
				}
				goto IL_02F7;
			case 23:
				A_1.ᜀ(XmlConvert.ToBoolean(A_0.Value));
				num2 = 4;
				continue;
			case 24:
				num2 = 34;
				continue;
			case 25:
				A_0.Read();
				num3 = 0;
				num2 = 12;
				continue;
			case 26:
				goto IL_036F;
			case 27:
				if (spr\u24CD.ᜁ(A_1, null))
				{
					num2 = 7;
					continue;
				}
				num2 = 16;
				continue;
			case 28:
				goto IL_0245;
			case 30:
				goto IL_0245;
			case 31:
				goto IL_0268;
			case 32:
				num2 = 8;
				continue;
			case 33:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 24;
					continue;
				}
				goto IL_01CC;
			}
			case 34:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("夹娻䠽⼿", num)))
				{
					num2 = 32;
					continue;
				}
				sprἫ = new sprἫ();
				this.ᜀ(A_0, A_2, sprἫ);
				num2 = 2;
				continue;
			}
			case 35:
				goto IL_014A;
			case 36:
				goto IL_00C9;
			case 37:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("圹唻倽\u0c3f❁⩃ⅅ㱇≉", num)))
				{
					num2 = 13;
					continue;
				}
				goto IL_02A8;
			case 38:
				goto IL_018F;
			}
			if (A_0 == null)
			{
				num2 = 36;
				continue;
			}
			num2 = 27;
			continue;
			IL_014A:
			num3++;
			num2 = 30;
			continue;
			IL_01CC:
			A_0.Skip();
			num2 = 5;
			continue;
			IL_0245:
			num2 = 17;
			continue;
			IL_02A8:
			num2 = 20;
			continue;
			IL_0317:
			A_1.ᜁ(sprἫ);
			num2 = 1;
			continue;
			IL_031C:
			A_0.MoveToElement();
			num2 = 15;
			continue;
			IL_036F:
			num2 = 21;
		}
		IL_00C9:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻弽\u243f❁㙃", num));
		IL_018F:
		throw new XmlException();
		IL_0268:
		goto IL_0487;
		IL_02F7:
		throw new XmlException();
		IL_0437:
		throw new ArgumentNullException(RecordTableEnumerator.b("帹崻䨽ℿA╃㑅", num));
		IL_0487:
		A_0.Read();
	}

	// Token: 0x0600502F RID: 20527 RVA: 0x0031FAB0 File Offset: 0x0031EAB0
	private void ᜀ(XmlReader A_0, IIconSet A_1, IWorkbook A_2)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 29;
			for (;;)
			{
				IList<IConditionValue> iconCriteria;
				switch (num2)
				{
				case 0:
					num2 = 3;
					continue;
				case 1:
					A_1.ShowIconOnly = !XmlConvert.ToBoolean(A_0.Value);
					num2 = 5;
					continue;
				case 2:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("丼圾⹀㑂ፄ♆╈㹊⡌", num)))
					{
						num2 = 1;
						continue;
					}
					goto IL_03D8;
				case 3:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_020F;
				}
				case 4:
					if (A_0.LocalName != RecordTableEnumerator.b("吼尾⹀ⵂᙄ≆㵈", num))
					{
						num2 = 22;
						continue;
					}
					num2 = 17;
					continue;
				case 5:
					goto IL_03D8;
				case 6:
					A_1.IconSet = (IconSetType)Array.IndexOf<string>(spr\u21EF.ᜥ, A_0.Value);
					num2 = 9;
					continue;
				case 7:
					goto IL_03A5;
				case 8:
				{
					string localName;
					if (localName == RecordTableEnumerator.b("帼夾㝀ⱂ", num))
					{
						num2 = 26;
						continue;
					}
					goto IL_020F;
				}
				case 9:
					goto IL_02E2;
				case 10:
				{
					A_0.Read();
					int num3 = 0;
					num2 = 20;
					continue;
				}
				case 11:
					num2 = 8;
					continue;
				case 12:
					if (!A_0.IsEmptyElement)
					{
						num2 = 10;
						continue;
					}
					goto IL_042E;
				case 13:
					A_1.IsReverseOrder = !XmlConvert.ToBoolean(A_0.Value);
					num2 = 7;
					continue;
				case 14:
					goto IL_0429;
				case 15:
					goto IL_0223;
				case 16:
					goto IL_0248;
				case 17:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("吼尾⹀ⵂᙄ≆㵈", num)))
					{
						num2 = 6;
						continue;
					}
					goto IL_02E2;
				case 18:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 0;
						continue;
					}
					A_0.Read();
					num2 = 27;
					continue;
				case 19:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䴼娾㍀⁂⁄⥆㵈", num)))
					{
						num2 = 30;
						continue;
					}
					goto IL_0372;
				case 20:
					goto IL_0223;
				case 21:
					if (A_1 == null)
					{
						num2 = 14;
						continue;
					}
					num2 = 4;
					continue;
				case 22:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_022F;
					default:
						goto IL_0127;
					}
					break;
				case 23:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("似娾㝀♂㝄㑆ⱈ", num)))
					{
						num2 = 13;
						continue;
					}
					goto IL_03A5;
				case 24:
					goto IL_00BE;
				case 25:
					goto IL_0372;
				case 26:
				{
					sprἫ sprἫ = new sprἫ();
					this.ᜀ(A_0, A_2, sprἫ);
					int num3;
					iconCriteria[num3] = sprἫ;
					num3++;
					num2 = 28;
					continue;
				}
				case 27:
					if (true)
					{
					}
					goto IL_0223;
				case 28:
					goto IL_0223;
				case 30:
					A_1.PercentileValues = XmlConvert.ToBoolean(A_0.Value);
					num2 = 25;
					continue;
				case 31:
					goto IL_022F;
				}
				if (A_0 == null)
				{
					num2 = 24;
					continue;
				}
				num2 = 21;
				continue;
				IL_022F:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 16;
					continue;
				}
				num2 = 18;
				continue;
				IL_020F:
				A_0.Skip();
				num2 = 15;
				continue;
				IL_0223:
				num2 = 31;
				continue;
				IL_02E2:
				num2 = 19;
				continue;
				IL_0372:
				num2 = 23;
				continue;
				IL_03A5:
				num2 = 2;
				continue;
				IL_03D8:
				A_0.MoveToElement();
				iconCriteria = A_1.IconCriteria;
				num2 = 12;
			}
			IL_00BE:
			throw new ArgumentNullException(RecordTableEnumerator.b("似娾\u2040❂⁄㕆", num));
			IL_0127:
			if (false)
			{
			}
			throw new XmlException();
			IL_0248:
			goto IL_042E;
			IL_0429:
			throw new ArgumentNullException(RecordTableEnumerator.b("吼尾⹀ⵂᙄ≆㵈", num));
			IL_042E:
			A_0.Read();
			return;
		}
		}
	}

	// Token: 0x06005030 RID: 20528 RVA: 0x0031FEF4 File Offset: 0x0031EEF4
	private void ᜀ(XmlReader A_0, IWorkbook A_1, sprἫ A_2)
	{
		int num = 9;
		int num2 = 9;
		string text;
		string text2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				text = A_0.Value;
				num2 = 11;
				continue;
			case 1:
				goto IL_0178;
			case 2:
				goto IL_0066;
			case 3:
				goto IL_0095;
			case 4:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䤾\u2040⽂", num)))
				{
					num2 = 7;
					continue;
				}
				goto IL_0191;
			case 5:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 8;
				continue;
			case 6:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䬾㡀㍂⁄", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_009A;
			case 7:
				text2 = A_0.Value;
				num2 = 10;
				continue;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					if (A_0.LocalName != RecordTableEnumerator.b("尾❀㕂⩄", num))
					{
						num2 = 1;
						continue;
					}
					text = null;
					text2 = null;
					num2 = 6;
					continue;
				}
				break;
			case 9:
				if (true)
				{
				}
				break;
			case 10:
				goto IL_0126;
			case 11:
				goto IL_009A;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 5;
			continue;
			IL_009A:
			num2 = 4;
		}
		IL_0066:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴾⑀≂⅄≆㭈", num));
		IL_0095:
		throw new ArgumentNullException(RecordTableEnumerator.b("崾⹀ⱂ⹄", num));
		IL_0126:
		goto IL_0191;
		IL_0178:
		throw new XmlException();
		IL_0191:
		ConditionValueType conditionValueType = this.ᜉ(text);
		A_2.ᜀ(conditionValueType);
		A_2.ᜀ(text2);
	}

	// Token: 0x06005031 RID: 20529 RVA: 0x003200A8 File Offset: 0x0031F0A8
	private ConditionValueType ᜉ(string A_0)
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
		return (ConditionValueType)Array.IndexOf<string>(spr\u21EF.ᜤ, A_0);
	}

	// Token: 0x06005032 RID: 20530 RVA: 0x003200F0 File Offset: 0x0031F0F0
	private void ᜀ(XmlReader A_0, XlsConditionalFormat A_1)
	{
		int num = 19;
		int num2 = 6;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				if (A_0.LocalName == RecordTableEnumerator.b("⽈⑊㽌≎\u2450㽒㑔", num))
				{
					num2 = 8;
					continue;
				}
				return;
			case 1:
				A_0.Read();
				A_1.ᜀ(this.ᜊ, A_0.Value, true);
				A_0.Skip();
				A_0.Skip();
				num2 = 5;
				continue;
			case 2:
				goto IL_005E;
			case 3:
				return;
			case 4:
				if (A_1 == null)
				{
					num2 = 9;
					continue;
				}
				num2 = 7;
				continue;
			case 5:
				goto IL_014D;
			case 7:
				if (A_0.LocalName == RecordTableEnumerator.b("⽈⑊㽌≎\u2450㽒㑔", num))
				{
					num2 = 1;
					continue;
				}
				goto IL_014D;
			case 8:
				A_0.Read();
				A_1.ᜀ(this.ᜊ, A_0.Value, false);
				A_0.Skip();
				A_0.Skip();
				num2 = 3;
				continue;
			case 9:
				goto IL_00E5;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 4;
			continue;
			IL_014D:
			num2 = 0;
		}
		IL_005E:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0183:
			throw new ArgumentNullException(RecordTableEnumerator.b("⩈\u0d4a≌㵎㱐㉒⅔", num));
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊ⱌ⭎㑐⅒", num));
		}
		IL_00E5:
		goto IL_0183;
	}

	// Token: 0x06005033 RID: 20531 RVA: 0x00320294 File Offset: 0x0031F294
	internal static void ᜀ(XmlReader A_0, IPageSetupBase A_1)
	{
		int num = 4;
		if (true)
		{
		}
		int num2 = 7;
		for (;;)
		{
			XlsPageSetup xlsPageSetup;
			switch (num2)
			{
			case 0:
				A_1.CenterHorizontally = A_0.MoveToAttribute(RecordTableEnumerator.b("刹医䰽⤿㡁⭃⡅㱇⭉⁋\u0d4d㕏㱑⁓㍕⩗㽙㡛", num)) && XmlConvert.ToBoolean(A_0.Value);
				num2 = 1;
				continue;
			case 1:
				goto IL_0231;
			case 2:
				goto IL_01A8;
			case 3:
				goto IL_00F0;
			case 4:
				goto IL_0064;
			case 5:
				num2 = 9;
				continue;
			case 6:
				goto IL_01E3;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01A8;
				default:
					goto IL_00A3;
				}
				break;
			case 9:
				xlsPageSetup.IsPrintGridlines = A_0.MoveToAttribute(RecordTableEnumerator.b("崹主圽\u243fแⵃ⡅ⵇ㥉", num)) && XmlConvert.ToBoolean(A_0.Value);
				num2 = 11;
				continue;
			case 10:
				if (A_1 == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 13;
				continue;
			case 11:
				xlsPageSetup.IsPrintGridlines = A_0.MoveToAttribute(RecordTableEnumerator.b("崹主圽\u243fแⵃ⡅ⵇ㥉", num)) && XmlConvert.ToBoolean(A_0.Value);
				num2 = 2;
				continue;
			case 12:
				if (xlsPageSetup != null)
				{
					num2 = 5;
					continue;
				}
				goto IL_01E3;
			case 13:
				if (A_0.LocalName != RecordTableEnumerator.b("䨹主圽⸿㙁\u0b43㙅㱇⍉⍋⁍⍏", num))
				{
					num2 = 3;
					continue;
				}
				xlsPageSetup = A_1 as XlsPageSetup;
				num2 = 12;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 10;
			continue;
			IL_01A8:
			xlsPageSetup.IsPrintHeadings = A_0.MoveToAttribute(RecordTableEnumerator.b("刹夻弽\u243f⭁⩃ⅅ㭇", num)) && XmlConvert.ToBoolean(A_0.Value);
			num2 = 6;
			continue;
			IL_01E3:
			num2 = 0;
		}
		IL_0064:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻弽\u243f❁㙃", num));
		IL_00A3:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䨹崻夽┿ᅁ⅃㉅㵇㩉", num));
		IL_00F0:
		throw new XmlException(RecordTableEnumerator.b("漹刻嬽㠿㉁⅃╅㱇⽉⡋湍⡏㽑㡓癕ⱗ㭙㭛灝", num));
		IL_0231:
		A_1.CenterVertically = A_0.MoveToAttribute(RecordTableEnumerator.b("䰹夻䰽㐿⭁❃❅⑇\u0949⥋⁍\u244f㝑♓㍕㱗", num)) && XmlConvert.ToBoolean(A_0.Value);
		A_0.Read();
	}

	// Token: 0x06005034 RID: 20532 RVA: 0x00320508 File Offset: 0x0031F508
	internal static void ᜀ(XmlReader A_0, IPageSetupBase A_1, spr\u171C A_2)
	{
		int num = 12;
		for (;;)
		{
			int num2 = 22;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00CF;
				case 1:
					A_1.RightMargin = XmlConvert.ToDouble(A_0.Value);
					num2 = 0;
					continue;
				case 2:
					if (A_0.MoveToAttribute(A_2.ᜅ()))
					{
						num2 = 7;
						continue;
					}
					goto IL_019F;
				case 3:
					goto IL_019F;
				case 4:
					if (A_0.MoveToAttribute(A_2.ᜂ()))
					{
						num2 = 1;
						continue;
					}
					goto IL_00CF;
				case 5:
					goto IL_009E;
				case 6:
					goto IL_00A3;
				case 7:
					A_1.HeaderMarginInch = XmlConvert.ToDouble(A_0.Value);
					num2 = 3;
					continue;
				case 8:
					if (A_0.MoveToAttribute(A_2.ᜆ()))
					{
						num2 = 12;
						continue;
					}
					goto IL_0309;
				case 9:
					goto IL_0208;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00CF;
					default:
						if (false)
						{
						}
						if (A_0.LocalName != A_2.ᜀ())
						{
							num2 = 17;
							continue;
						}
						num2 = 14;
						continue;
					}
					break;
				case 11:
					A_1.TopMargin = XmlConvert.ToDouble(A_0.Value);
					num2 = 6;
					continue;
				case 12:
					A_1.FooterMarginInch = XmlConvert.ToDouble(A_0.Value);
					num2 = 21;
					continue;
				case 13:
					if (A_0.MoveToAttribute(A_2.ᜄ()))
					{
						num2 = 23;
						continue;
					}
					goto IL_0208;
				case 14:
					if (A_0.MoveToAttribute(A_2.ᜁ()))
					{
						num2 = 16;
						continue;
					}
					goto IL_01C8;
				case 15:
					if (A_0.MoveToAttribute(A_2.ᜃ()))
					{
						num2 = 11;
						continue;
					}
					goto IL_00A3;
				case 16:
					A_1.LeftMargin = XmlConvert.ToDouble(A_0.Value);
					num2 = 18;
					continue;
				case 17:
					goto IL_0140;
				case 18:
					goto IL_01C8;
				case 19:
					goto IL_017C;
				case 20:
					if (A_1 == null)
					{
						num2 = 19;
						continue;
					}
					num2 = 10;
					continue;
				case 21:
					goto IL_0250;
				case 22:
					if (true)
					{
					}
					if (A_0 == null)
					{
						num2 = 5;
						continue;
					}
					num2 = 20;
					continue;
				case 23:
					A_1.BottomMargin = XmlConvert.ToDouble(A_0.Value);
					num2 = 9;
					continue;
				}
				break;
				IL_00A3:
				num2 = 13;
				continue;
				IL_00CF:
				num2 = 15;
				continue;
				IL_019F:
				num2 = 8;
				continue;
				IL_01C8:
				num2 = 4;
				continue;
				IL_0208:
				num2 = 2;
			}
		}
		IL_009E:
		throw new ArgumentNullException(RecordTableEnumerator.b("ぁ⅃❅ⱇ⽉㹋", num));
		IL_0140:
		throw new XmlException(RecordTableEnumerator.b("ᝁ⩃⍅ぇ㩉⥋ⵍ\u244f㝑こ癕⁗㝙せ繝ᑟ\u0361\u0363䡥", num));
		IL_017C:
		throw new ArgumentNullException(RecordTableEnumerator.b("㉁╃ⅅⵇ᥉⥋㩍╏≑", num));
		IL_0250:
		IL_0309:
		A_0.MoveToElement();
		A_0.Skip();
	}

	// Token: 0x06005035 RID: 20533 RVA: 0x0032082C File Offset: 0x0031F82C
	internal static void ᜁ(XmlReader A_0, XlsPageSetupBase A_1)
	{
		int num = 8;
		int num2 = 19;
		for (;;)
		{
			int num3;
			int num4;
			int num5;
			XlsPageSetup xlsPageSetup;
			switch (num2)
			{
			case 0:
				goto IL_06A4;
			case 1:
				num3 = XmlConvert.ToInt32(A_0.Value);
				num2 = 29;
				continue;
			case 2:
				num4 = num3;
				goto IL_04F3;
			case 3:
				goto IL_0456;
			case 4:
				goto IL_0422;
			case 5:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("堽⤿ぁ㝃㉅ᡇ⭉⭋⭍ṏ❑㥓㑕㵗⡙", num)))
				{
					num2 = 43;
					continue;
				}
				goto IL_0422;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0487;
				default:
					if (false)
					{
					}
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("丽ℿ╁⅃\u0945㩇⹉⥋㱍", num)))
					{
						num2 = 30;
						continue;
					}
					goto IL_015B;
				}
				break;
			case 7:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("儽㈿⭁⅃⡅㱇⭉㡋❍㽏㱑", num)))
				{
					num2 = 11;
					continue;
				}
				goto IL_076B;
			case 8:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("丽ℿ㉁⅃㑅ᭇ⍉㙋⭍", num)))
				{
					num2 = 38;
					continue;
				}
				A_1.PaperSize = PaperSizeType.PaperLetter;
				num2 = 15;
				continue;
			case 9:
				goto IL_079C;
			case 10:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䠽┿ぁぃ⽅⭇⭉⁋\u0a4d⁏㭑", num)))
				{
					num2 = 32;
					continue;
				}
				goto IL_06A4;
			case 11:
				A_1.Orientation = (PageOrientationType)Enum.Parse(typeof(PageOrientationType), A_0.Value, true);
				num2 = 50;
				continue;
			case 12:
				goto IL_0766;
			case 13:
				goto IL_0818;
			case 14:
				goto IL_05E4;
			case 15:
				goto IL_034E;
			case 16:
				goto IL_015B;
			case 17:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("圽\u243f", num)))
				{
					num2 = 52;
					continue;
				}
				goto IL_083B;
			case 18:
				A_1.FitToPagesWide = XmlConvert.ToInt32(A_0.Value);
				num2 = 14;
				continue;
			case 20:
				A_1.Draft = XmlConvert.ToBoolean(A_0.Value);
				num2 = 28;
				continue;
			case 21:
				num4 = 10;
				goto IL_04F3;
			case 22:
				goto IL_07D0;
			case 23:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("堽⤿㙁၃⥅G⽉╋⥍㡏♑", num)))
				{
					num2 = 64;
					continue;
				}
				goto IL_0594;
			case 24:
				A_1.HResolution = spr\u2306.ᜌ(A_0.Value);
				num2 = 40;
				continue;
			case 25:
				if (A_0.LocalName != RecordTableEnumerator.b("丽ℿ╁⅃ᕅⵇ㹉㥋㹍", num))
				{
					num2 = 12;
					continue;
				}
				num2 = 8;
				continue;
			case 26:
				A_1.PrintComments = spr\u2306.ᜈ(A_0.Value);
				num2 = 9;
				continue;
			case 27:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("尽ⰿ⍁❃ⵅ\u0947⑉⡋᥍㡏㭑⁓㍕", num)))
				{
					num2 = 35;
					continue;
				}
				goto IL_07D0;
			case 28:
				goto IL_0229;
			case 29:
				if (num3 <= 400)
				{
					num2 = 62;
					continue;
				}
				num2 = 48;
				continue;
			case 30:
				A_1.Order = (OrderType)Enum.Parse(typeof(OrderType), A_0.Value, true);
				num2 = 16;
				continue;
			case 31:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("嘽⼿ぁⵃ㱅❇⑉㡋⽍㱏ᙑ\u2453㽕", num)))
				{
					num2 = 24;
					continue;
				}
				goto IL_03BA;
			case 32:
				A_1.VResolution = spr\u2306.ᜌ(A_0.Value);
				num2 = 0;
				continue;
			case 33:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("堽⤿㙁၃⥅\u1f47⍉⡋㩍㡏", num)))
				{
					num2 = 18;
					continue;
				}
				goto IL_05E4;
			case 34:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("崽⼿㉁ⵃ⍅㭇", num)))
				{
					num2 = 45;
					continue;
				}
				goto IL_0654;
			case 35:
				goto IL_0487;
			case 36:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䴽⌿⍁⡃⍅", num)))
				{
					num2 = 1;
					continue;
				}
				A_1.Zoom = 100;
				num2 = 3;
				continue;
			case 37:
				A_1.AutoFirstPageNumber = !XmlConvert.ToBoolean(A_0.Value);
				num2 = 46;
				continue;
			case 38:
				A_1.PaperSize = (PaperSizeType)XmlConvert.ToInt32(A_0.Value);
				num2 = 58;
				continue;
			case 39:
				A_1.PrintErrors = spr\u2306.ᜇ(A_0.Value);
				num2 = 60;
				continue;
			case 40:
				goto IL_03BA;
			case 41:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("嬽㈿ぁ⭃㑅㭇", num)))
				{
					num2 = 39;
					continue;
				}
				goto IL_01C1;
			case 42:
				goto IL_058F;
			case 43:
				A_1.FirstPageNumber = XmlConvert.ToInt32(A_0.Value);
				num2 = 4;
				continue;
			case 44:
				goto IL_0654;
			case 45:
				A_1.Copies = XmlConvert.ToInt32(A_0.Value);
				num2 = 44;
				continue;
			case 46:
				goto IL_03EE;
			case 47:
				if (A_1 == null)
				{
					if (true)
					{
					}
					num2 = 42;
					continue;
				}
				num2 = 25;
				continue;
			case 48:
				num5 = 400;
				goto IL_0396;
			case 49:
				goto IL_0594;
			case 50:
				goto IL_076B;
			case 51:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䬽㌿❁Ƀ⽅㩇㥉㡋ṍㅏ㕑ㅓᡕⵗ㝙㹛㭝\u125f", num)))
				{
					num2 = 37;
					continue;
				}
				goto IL_03EE;
			case 52:
				xlsPageSetup.RelationId = A_0.Value;
				num2 = 13;
				continue;
			case 53:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("崽┿⹁⡃Յ❇❉⅋⭍㹏♑❓", num)))
				{
					num2 = 26;
					continue;
				}
				goto IL_079C;
			case 54:
				goto IL_0456;
			case 55:
				if (num3 >= 10)
				{
					num2 = 61;
					continue;
				}
				num2 = 21;
				continue;
			case 56:
				goto IL_0135;
			case 57:
				num2 = 17;
				continue;
			case 58:
				goto IL_034E;
			case 59:
				num5 = num3;
				goto IL_0396;
			case 60:
				goto IL_01C1;
			case 61:
				num2 = 2;
				continue;
			case 62:
				num2 = 59;
				continue;
			case 63:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("娽㈿⍁≃㉅", num)))
				{
					num2 = 20;
					continue;
				}
				goto IL_0229;
			case 64:
				A_1.FitToPagesTall = XmlConvert.ToInt32(A_0.Value);
				num2 = 49;
				continue;
			case 65:
				if (xlsPageSetup != null)
				{
					num2 = 57;
					continue;
				}
				goto IL_083B;
			}
			if (A_0 == null)
			{
				num2 = 56;
				continue;
			}
			num2 = 47;
			continue;
			IL_015B:
			num2 = 7;
			continue;
			IL_01C1:
			num2 = 31;
			continue;
			IL_0229:
			num2 = 53;
			continue;
			IL_034E:
			num2 = 36;
			continue;
			IL_0396:
			num3 = num5;
			num2 = 55;
			continue;
			IL_03BA:
			num2 = 10;
			continue;
			IL_03EE:
			num2 = 41;
			continue;
			IL_0422:
			num2 = 33;
			continue;
			IL_0456:
			num2 = 5;
			continue;
			IL_0487:
			A_1.BlackAndWhite = XmlConvert.ToBoolean(A_0.Value);
			num2 = 22;
			continue;
			IL_04F3:
			num3 = num4;
			A_1.Zoom = num3;
			num2 = 54;
			continue;
			IL_0594:
			num2 = 6;
			continue;
			IL_05E4:
			num2 = 23;
			continue;
			IL_0654:
			xlsPageSetup = A_1 as XlsPageSetup;
			num2 = 65;
			continue;
			IL_06A4:
			num2 = 34;
			continue;
			IL_076B:
			num2 = 27;
			continue;
			IL_079C:
			num2 = 51;
			continue;
			IL_07D0:
			num2 = 63;
		}
		IL_0135:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤽㈿⭁ぃ⍅㩇", num));
		IL_058F:
		throw new ArgumentNullException(RecordTableEnumerator.b("丽ℿ╁⅃ᕅⵇ㹉㥋㹍", num));
		IL_0766:
		throw new XmlException(RecordTableEnumerator.b("欽⸿❁㱃㙅ⵇ⥉㡋⭍㑏牑ⱓ㭕㑗穙⡛㽝ݟ䱡", num));
		IL_0818:
		IL_083B:
		A_0.MoveToElement();
		A_0.Skip();
	}

	// Token: 0x06005036 RID: 20534 RVA: 0x00321084 File Offset: 0x00320084
	internal static void ᜀ(XmlReader A_0, XlsPageSetupBase A_1)
	{
		int num = 4;
		int num2 = 9;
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
				num2 = 15;
				continue;
			case 1:
				if (!A_0.IsEmptyElement)
				{
					num2 = 17;
					continue;
				}
				goto IL_02CF;
			case 2:
				num2 = 21;
				continue;
			case 3:
				goto IL_0110;
			case 4:
				goto IL_0144;
			case 5:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("唹堻娽ؿⵁ⭃㉅ⵇ㡉", num)))
				{
					num2 = 7;
					continue;
				}
				goto IL_01B2;
			}
			case 6:
				goto IL_020C;
			case 7:
				num2 = 20;
				continue;
			case 8:
				goto IL_01E9;
			case 10:
				if (true)
				{
				}
				num2 = 23;
				continue;
			case 11:
				goto IL_0087;
			case 12:
				if (A_0.LocalName != RecordTableEnumerator.b("刹夻弽\u243f❁㙃E❇╉㡋⭍≏", num))
				{
					num2 = 3;
					continue;
				}
				num2 = 1;
				continue;
			case 13:
				goto IL_01E9;
			case 14:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01B2;
				default:
					if (false)
					{
					}
					goto IL_01E9;
				}
				break;
			case 15:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 2;
					continue;
				}
				A_0.Skip();
				num2 = 16;
				continue;
			case 16:
				goto IL_01E9;
			case 17:
				A_0.Read();
				num2 = 8;
				continue;
			case 18:
				num2 = 5;
				continue;
			case 19:
				goto IL_01E9;
			case 20:
				goto IL_0115;
			case 21:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 10;
					continue;
				}
				goto IL_0115;
			}
			case 22:
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 12;
				continue;
			case 23:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("唹堻娽\u083f❁╃≅ⵇ㡉", num)))
				{
					num2 = 18;
					continue;
				}
				string text = A_0.ReadElementContentAsString();
				A_1.FullHeaderString = text;
				num2 = 19;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 11;
				continue;
			}
			num2 = 22;
			continue;
			IL_0115:
			A_0.Skip();
			num2 = 13;
			continue;
			IL_01B2:
			string text2 = A_0.ReadElementContentAsString();
			A_1.FullFooterString = text2;
			num2 = 14;
			continue;
			IL_01E9:
			num2 = 0;
		}
		IL_0087:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻弽\u243f❁㙃", num));
		IL_0110:
		throw new XmlException(RecordTableEnumerator.b("漹刻嬽㠿㉁⅃╅㱇⽉⡋湍⡏㽑㡓癕ⱗ㭙㭛灝", num));
		IL_0144:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨹崻夽┿ᅁ⅃㉅㵇㩉", num));
		IL_020C:
		IL_02CF:
		A_0.Read();
	}

	// Token: 0x06005037 RID: 20535 RVA: 0x00321368 File Offset: 0x00320368
	private static PrintCommentType ᜈ(string A_0)
	{
		int num = 12;
		int num2 = 5;
		PrintCommentType printCommentType;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!(A_0 == RecordTableEnumerator.b("ⱁ⭃⡅ⵇ", num)))
				{
					num2 = 9;
					continue;
				}
				printCommentType = PrintCommentType.NoComments;
				num2 = 4;
				continue;
			case 1:
				num2 = 10;
				continue;
			case 2:
				num2 = 8;
				continue;
			case 3:
				return printCommentType;
			case 4:
				goto IL_0062;
			case 6:
				if (!(A_0 == RecordTableEnumerator.b("⍁ぃ\u0345♇⹉", num)))
				{
					if (true)
					{
					}
					num2 = 2;
					continue;
				}
				printCommentType = PrintCommentType.SheetEnd;
				num2 = 3;
				continue;
			case 7:
				num2 = 0;
				continue;
			case 8:
				goto IL_00A4;
			case 9:
				IL_009F:
				num2 = 6;
				continue;
			case 10:
				if (!(A_0 == RecordTableEnumerator.b("⍁㝃Ʌⅇ㥉㱋≍ㅏ⭑ㅓ㉕", num)))
				{
					num2 = 7;
					continue;
				}
				printCommentType = PrintCommentType.InPlace;
				num2 = 11;
				continue;
			case 11:
				goto IL_0071;
			}
			if (A_0 != null)
			{
				num2 = 1;
				continue;
			}
			IL_00A4:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_009F;
			default:
				goto IL_00BA;
			}
		}
		IL_0062:
		IL_0071:
		return printCommentType;
		IL_00BA:
		if (false)
		{
		}
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㉁㙃⽅♇㹉K⅍㍏㍑⁓㽕㝗㑙", num));
	}

	// Token: 0x06005038 RID: 20536 RVA: 0x003214E0 File Offset: 0x003204E0
	private static PrintErrorsType ᜇ(string A_0)
	{
		int num = 12;
		int num2 = 1;
		PrintErrorsType printErrorsType;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 8;
				continue;
			case 2:
				goto IL_00C0;
			case 3:
				if (!(A_0 == RecordTableEnumerator.b("♁╃㕅⁇", num)))
				{
					num2 = 5;
					continue;
				}
				printErrorsType = PrintErrorsType.Dash;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00CD;
				default:
					if (false)
					{
					}
					num2 = 9;
					continue;
				}
				break;
			case 4:
				num2 = 3;
				continue;
			case 5:
				num2 = 7;
				continue;
			case 6:
				goto IL_0080;
			case 7:
				if (!(A_0 == RecordTableEnumerator.b("♁ⵃ㕅㡇♉ⵋ㝍㕏㙑", num)))
				{
					num2 = 11;
					continue;
				}
				printErrorsType = PrintErrorsType.Displayed;
				num2 = 12;
				continue;
			case 8:
				goto IL_01B4;
			case 9:
				goto IL_0124;
			case 10:
				if (!(A_0 == RecordTableEnumerator.b("\u0c41Ճ", num)))
				{
					num2 = 0;
					continue;
				}
				printErrorsType = PrintErrorsType.NA;
				num2 = 2;
				continue;
			case 11:
				num2 = 10;
				continue;
			case 12:
				goto IL_0071;
			case 13:
				goto IL_00CD;
			case 14:
				if (!(A_0 == RecordTableEnumerator.b("⁁⡃❅♇ⅉ", num)))
				{
					num2 = 4;
					continue;
				}
				printErrorsType = PrintErrorsType.Blank;
				num2 = 6;
				continue;
			}
			if (A_0 != null)
			{
				num2 = 13;
				continue;
			}
			goto IL_0129;
			IL_00CD:
			num2 = 14;
		}
		IL_0071:
		IL_0080:
		return printErrorsType;
		IL_00C0:
		if (true)
		{
		}
		IL_0124:
		return printErrorsType;
		IL_0129:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㉁㙃⽅♇㹉K⅍㍏㍑⁓㽕㝗㑙", num));
		IL_01B4:
		goto IL_0129;
	}

	// Token: 0x06005039 RID: 20537 RVA: 0x003216A8 File Offset: 0x003206A8
	private void ᜂ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 10;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0050;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_012C;
				default:
					goto IL_0163;
				}
				break;
			case 2:
			{
				XlsHyperLinksCollection innerHyperLinks;
				RelationsCollection relationsCollection;
				this.ᜀ(A_0, A_1, innerHyperLinks, relationsCollection);
				num2 = 5;
				continue;
			}
			case 4:
				goto IL_00C1;
			case 5:
				goto IL_00F7;
			case 6:
				goto IL_00BF;
			case 7:
				if (A_0.LocalName == RecordTableEnumerator.b("⠿㭁㑃⍅㩇♉╋⁍㭏", num))
				{
					num2 = 2;
					continue;
				}
				goto IL_00F7;
			case 8:
			{
				if (A_1 == null)
				{
					num2 = 6;
					continue;
				}
				XlsHyperLinksCollection innerHyperLinks = A_1.InnerHyperLinks;
				RelationsCollection relationsCollection = A_1.DataHolder.ᜇ();
				A_0.Read();
				goto IL_012C;
			}
			case 9:
				goto IL_00C1;
			case 10:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 1;
					continue;
				}
				num2 = 7;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num2 = 8;
			continue;
			IL_00C1:
			num2 = 10;
			continue;
			IL_00F7:
			A_0.Skip();
			if (true)
			{
			}
			num2 = 4;
			continue;
			IL_012C:
			num2 = 9;
		}
		IL_0050:
		throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
		IL_00BF:
		throw new ArgumentNullException(RecordTableEnumerator.b("㌿⩁⅃⍅㱇", num));
		IL_0163:
		if (false)
		{
		}
		A_0.Skip();
	}

	// Token: 0x0600503A RID: 20538 RVA: 0x00321824 File Offset: 0x00320824
	private void ᜀ(XmlReader A_0, XlsWorksheet A_1, XlsHyperLinksCollection A_2, RelationsCollection A_3)
	{
		int num = 0;
		HyperLink hyperLink;
		for (;;)
		{
			IL_0009:
			switch (0)
			{
			default:
			{
				int num2 = 26;
				for (;;)
				{
					string text;
					string text2;
					string value;
					switch (num2)
					{
					case 0:
						goto IL_0253;
					case 1:
					{
						IXLSRange ixlsrange;
						hyperLink.TextToDisplay = (ixlsrange.HasFormula ? ixlsrange.FormulaStringValue : ixlsrange.Text);
						num2 = 16;
						continue;
					}
					case 2:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("張尷", num), RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ᕹ\u1a7b\u187d\ue97f\ue181\ue183슅\ue787\ue989曆\ue38d\uf58fﲑ\ue093릕ꪗꪙ겛ꢝ辟킡솣쪥즧\udea9얫솭\udeaf솱\udcb3\udfb5좷즹", num)))
						{
							num2 = 29;
							continue;
						}
						hyperLink.Type = HyperLinkType.Workbook;
						hyperLink.SetAddress(text, false);
						num2 = 28;
						continue;
					case 3:
						hyperLink.ScreenTip = A_0.Value;
						num2 = 30;
						continue;
					case 4:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("䐵崷尹", num)))
						{
							num2 = 24;
							continue;
						}
						goto IL_033F;
					case 5:
						text = A_0.Value;
						num2 = 25;
						continue;
					case 6:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("刵儷䤹䰻刽ℿ㭁", num)))
						{
							num2 = 13;
							continue;
						}
						goto IL_054B;
					case 7:
						if (!text2.StartsWith(RecordTableEnumerator.b("嬵夷匹倻䨽⼿", num)))
						{
							num2 = 33;
							continue;
						}
						goto IL_0406;
					case 8:
						num2 = 6;
						continue;
					case 9:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("娵圷夹崻䨽⤿ⵁ⩃", num)))
						{
							num2 = 5;
							continue;
						}
						goto IL_028D;
					case 10:
						goto IL_04FA;
					case 11:
						text2 = text2.Remove(0, RecordTableEnumerator.b("倵儷嘹夻н漿流歃", num).Length);
						num2 = 19;
						continue;
					case 12:
						if (text2.StartsWith(RecordTableEnumerator.b("樵搷", num)))
						{
							num2 = 31;
							continue;
						}
						num2 = 7;
						continue;
					case 13:
						hyperLink.TextToDisplay = A_0.Value;
						num2 = 0;
						continue;
					case 14:
						goto IL_0476;
					case 15:
						goto IL_0476;
					case 16:
						goto IL_033F;
					case 17:
						goto IL_00F0;
					case 18:
						if (text2.StartsWith(RecordTableEnumerator.b("倵儷嘹夻н漿流歃", num)))
						{
							num2 = 11;
							continue;
						}
						goto IL_016A;
					case 19:
						goto IL_016A;
					case 20:
						if (text2.IndexOf(RecordTableEnumerator.b("వ\u1737ᔹ", num)) != -1)
						{
							num2 = 32;
							continue;
						}
						hyperLink.Type = HyperLinkType.File;
						num2 = 15;
						continue;
					case 21:
						if (A_1 == null)
						{
							num2 = 10;
							continue;
						}
						hyperLink = new HyperLink((spr\u2158)this.ᜉ.AppImplementation, A_2);
						text = string.Empty;
						num2 = 4;
						continue;
					case 22:
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("䈵圷唹倻䨽⤿㉁", num)))
						{
							num2 = 3;
							continue;
						}
						goto IL_03BB;
					case 23:
						if (hyperLink.TextToDisplay == string.Empty)
						{
							num2 = 8;
							continue;
						}
						goto IL_054B;
					case 24:
					{
						TAddr taddr = this.ᜂ(A_0.Value);
						IXLSRange ixlsrange = A_1[taddr.FirstRow + 1, taddr.FirstCol + 1, taddr.LastRow + 1, taddr.LastCol + 1];
						hyperLink.Range = ixlsrange as CellRange;
						ixlsrange = A_1[taddr.FirstRow + 1, taddr.FirstCol + 1];
						num2 = 1;
						continue;
					}
					case 25:
						goto IL_028D;
					case 26:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0009;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 27:
						goto IL_0476;
					case 28:
						goto IL_051C;
					case 29:
					{
						value = A_0.Value;
						sprᦨ sprᦨ = A_3[value];
						text2 = HttpUtility.UrlDecode(sprᦨ.ᜂ());
						num2 = 18;
						continue;
					}
					case 30:
						goto IL_03BB;
					case 31:
						hyperLink.Type = HyperLinkType.Unc;
						num2 = 27;
						continue;
					case 32:
						goto IL_0406;
					case 33:
						num2 = 20;
						continue;
					case 34:
						goto IL_051C;
					}
					if (A_0 == null)
					{
						num2 = 17;
						continue;
					}
					num2 = 21;
					continue;
					IL_016A:
					num2 = 12;
					continue;
					IL_028D:
					num2 = 2;
					continue;
					IL_033F:
					num2 = 22;
					continue;
					IL_03BB:
					num2 = 9;
					continue;
					IL_0406:
					hyperLink.Type = HyperLinkType.Url;
					num2 = 14;
					continue;
					IL_0476:
					if (true)
					{
					}
					hyperLink.SetAddress(text2, false);
					hyperLink.SetSubAddress(text);
					A_3.Remove(value);
					num2 = 34;
					continue;
					IL_051C:
					num2 = 23;
				}
				break;
			}
			}
		}
		IL_00F0:
		throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷嬹堻嬽㈿", num));
		IL_0253:
		goto IL_054B;
		IL_04FA:
		throw new ArgumentNullException(RecordTableEnumerator.b("帵䄷䨹夻䰽ⰿ⭁⩃ⵅ㭇", num));
		IL_054B:
		A_2.Add(hyperLink);
		A_2.ᜀ(hyperLink);
	}

	// Token: 0x0600503B RID: 20539 RVA: 0x00321D8C File Offset: 0x00320D8C
	private void ᜀ(XmlReader A_0, XlsWorksheetBase A_1)
	{
		int num = 19;
		if (true)
		{
		}
		int num2 = 25;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_01DF;
			case 1:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⩈⑊⥌⩎ὐ㉒㡔㉖", num)))
				{
					num2 = 19;
					continue;
				}
				goto IL_019B;
			case 2:
				num2 = 14;
				continue;
			case 3:
				num2 = 10;
				continue;
			case 4:
				if (A_1 == null)
				{
					num2 = 7;
					continue;
				}
				num2 = 1;
				continue;
			case 5:
				num2 = 30;
				continue;
			case 6:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 13;
					continue;
				}
				A_0.Skip();
				num2 = 11;
				continue;
			case 7:
				goto IL_0354;
			case 8:
				if (!A_0.IsEmptyElement)
				{
					num2 = 20;
					continue;
				}
				goto IL_03A9;
			case 9:
				goto IL_01DF;
			case 10:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("㥈⩊⩌⩎ɐ㙒⅔ɖ⥘\u0b5a⽜", num)))
				{
					num2 = 29;
					continue;
				}
				this.ᜁ(A_0, A_1.PageSetupBase as IPageSetup);
				num2 = 21;
				continue;
			}
			case 11:
				goto IL_01DF;
			case 12:
				goto IL_00B1;
			case 13:
				num2 = 28;
				continue;
			case 14:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("㵈⩊⽌\u0c4e㹐㽒㩔╖", num)))
				{
					num2 = 5;
					continue;
				}
				this.ᜀ(A_0, A_1.TabColorObject);
				num2 = 26;
				continue;
			}
			case 15:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 17;
					continue;
				}
				num2 = 6;
				continue;
			case 16:
				goto IL_0211;
			case 17:
				goto IL_020C;
			case 18:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㵈㥊ⱌⅎ≐㩒⅔㹖㙘㕚ᡜ⥞`ར\u1064٦ᵨɪɬŮ", num)))
				{
					num2 = 27;
					continue;
				}
				goto IL_0211;
			case 19:
				A_1.CodeName = A_0.Value;
				num2 = 22;
				continue;
			case 20:
				A_0.Read();
				num2 = 9;
				continue;
			case 21:
				goto IL_01DF;
			case 22:
				goto IL_019B;
			case 23:
				goto IL_01CC;
			case 24:
				goto IL_01DD;
			case 26:
				goto IL_01DF;
			case 27:
				A_1.IsTransitionEvaluation = XmlConvert.ToBoolean(A_0.Value);
				num2 = 16;
				continue;
			case 28:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_01CC;
			}
			case 29:
				num2 = 23;
				continue;
			case 30:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("♈㹊㥌⍎㡐㵒ごݖ⭘", num))
				{
					this.ᜀ(A_0, A_1.PageSetupBase as IPageSetup);
					num2 = 0;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01DD;
				default:
					if (false)
					{
					}
					num2 = 3;
					continue;
				}
				break;
			}
			}
			if (A_0 == null)
			{
				num2 = 12;
				continue;
			}
			num2 = 4;
			continue;
			IL_019B:
			num2 = 18;
			continue;
			IL_01CC:
			A_0.Skip();
			num2 = 24;
			continue;
			IL_01DF:
			num2 = 15;
			continue;
			IL_01DD:
			goto IL_01DF;
			IL_0211:
			A_0.MoveToElement();
			num2 = 8;
		}
		IL_00B1:
		throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊ⱌ⭎㑐⅒", num));
		IL_020C:
		goto IL_03A9;
		IL_0354:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩈⍊⡌⩎═", num));
		IL_03A9:
		A_0.Read();
	}

	// Token: 0x0600503C RID: 20540 RVA: 0x0032214C File Offset: 0x0032114C
	private void ᜁ(XmlReader A_0, IPageSetup A_1)
	{
		int num = 7;
		int num2 = 8;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0073;
				default:
					goto IL_011D;
				}
				break;
			case 1:
				if (A_1 == null)
				{
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				num2 = 3;
				continue;
			case 2:
				A_1.IsFitToPage = XmlConvert.ToBoolean(A_0.Value);
				num2 = 6;
				continue;
			case 3:
				if (A_0.LocalName != RecordTableEnumerator.b("䴼帾♀♂ᙄ≆㵈Ṋ㵌\u1f4e⍐", num))
				{
					goto IL_0073;
				}
				num2 = 5;
				continue;
			case 4:
				goto IL_0048;
			case 5:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("嬼嘾㕀ᝂ⩄ᝆ⡈ⱊ⡌", num)))
				{
					num2 = 2;
					continue;
				}
				goto IL_0137;
			case 6:
				goto IL_00C3;
			case 7:
				goto IL_007B;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 1;
			continue;
			IL_0073:
			num2 = 7;
		}
		IL_0048:
		throw new ArgumentNullException(RecordTableEnumerator.b("似娾\u2040❂⁄㕆", num));
		IL_007B:
		throw new XmlException();
		IL_00C3:
		goto IL_0137;
		IL_011D:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䴼帾♀♂ᙄ≆㵈㹊㵌", num));
		IL_0137:
		A_0.Read();
	}

	// Token: 0x0600503D RID: 20541 RVA: 0x00322298 File Offset: 0x00321298
	private void ᜀ(XmlReader A_0, IPageSetup A_1)
	{
		int num = 19;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_011B;
			case 1:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㩈㹊⁌≎ぐ⅒ⱔՖじ㱚㕜⭞", num)))
				{
					num2 = 8;
					continue;
				}
				goto IL_015D;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					A_1.IsSummaryRowBelow = XmlConvert.ToBoolean(A_0.Value);
					num2 = 0;
					continue;
				}
				break;
			case 4:
				goto IL_00DF;
			case 5:
				goto IL_0105;
			case 6:
				goto IL_004F;
			case 7:
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 9;
				continue;
			case 8:
				if (true)
				{
				}
				A_1.IsSummaryColumnRight = XmlConvert.ToBoolean(A_0.Value);
				num2 = 5;
				continue;
			case 9:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("㩈㹊⁌≎ぐ⅒ⱔᕖ㱘㝚㉜⡞", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_011B;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 7;
			continue;
			IL_011B:
			num2 = 1;
		}
		IL_004F:
		throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊ⱌ⭎㑐⅒", num));
		IL_00DF:
		throw new ArgumentNullException(RecordTableEnumerator.b("㥈⩊⩌⩎ɐ㙒⅔≖⥘", num));
		IL_0105:
		IL_015D:
		A_0.MoveToElement();
		A_0.Skip();
	}

	// Token: 0x0600503E RID: 20542 RVA: 0x00322410 File Offset: 0x00321410
	private void ᜀ(XmlReader A_0, XlsWorksheet A_1, string A_2)
	{
		int num = 5;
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
					goto IL_00CE;
				case 1:
					goto IL_01B0;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01B0;
					default:
						goto IL_0077;
					}
					break;
				case 4:
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					num2 = 6;
					continue;
				case 5:
					goto IL_015E;
				case 6:
					if (A_2 == null)
					{
						num2 = 7;
						continue;
					}
					num2 = 8;
					continue;
				case 7:
					goto IL_00B1;
				case 8:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("刺夼", num), RecordTableEnumerator.b("区䤼䬾ㅀ祂橄框㩈⡊╌⩎㱐㉒♔祖㙘⭚㡜ㅞᥠ\u0e62।Ŧ٨ᥪl\u0e6eհr孴ᡶ\u0b78ᱺ剼ၾ\ue780\ue582\uec84\ue486\uec88쾊\ue28c\uec8e\ue490ﺒ\uf094練\ued98뒚꾜꾞醠関誤햦첨잪첬\udbae\ud8b0\udcb2\udbb4쒶톸튺춼첾", num)))
					{
						num2 = 1;
						continue;
					}
					goto IL_01C9;
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 4;
				continue;
				IL_01B0:
				string value = A_0.Value;
				sprᡟ sprᡟ = A_1.DataHolder;
				RelationsCollection relationsCollection = sprᡟ.ᜇ();
				sprᦨ sprᦨ = relationsCollection[value];
				sprវ sprវ = sprᡟ.ᜋ();
				spr\u2570 spr_u = sprវ.ᜀ(sprᦨ, A_2);
				Stream stream = new MemoryStream();
				MemoryStream memoryStream = (MemoryStream)spr_u.ᜐ();
				memoryStream.WriteTo(stream);
				A_1.PageSetup.BackgoundImage = (Bitmap)Image.FromStream(stream);
				relationsCollection.Remove(value);
				sprវ.\u1714().ᜀ(spr_u.ᜇ());
				num2 = 5;
			}
			IL_0077:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
			IL_00B1:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠺䤼䴾ᅀ≂㝄≆❈㽊ᵌ⹎═㭒", num));
			IL_00CE:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠺唼娾⑀㝂", num));
			IL_015E:
			IL_01C9:
			A_0.Skip();
			return;
		}
		}
	}

	// Token: 0x0600503F RID: 20543 RVA: 0x003225F8 File Offset: 0x003215F8
	public void ᜮ(XmlReader A_0)
	{
		int num = 4;
		int num2 = 22;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 1:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 10;
					continue;
				}
				A_0.Read();
				num2 = 26;
				continue;
			case 2:
				goto IL_01D7;
			case 3:
				if (spr\u22D2.ច == null)
				{
					num2 = 33;
					continue;
				}
				goto IL_03F9;
			case 4:
				goto IL_01D7;
			case 5:
				goto IL_01D7;
			case 6:
				goto IL_01D7;
			case 7:
				num2 = 32;
				continue;
			case 8:
				goto IL_01D7;
			case 9:
				if (true)
				{
				}
				num2 = 3;
				continue;
			case 10:
				num2 = 27;
				continue;
			case 11:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					goto IL_02A0;
				}
				A_0.Skip();
				num2 = 5;
				continue;
			case 12:
			{
				int num3;
				switch (num3)
				{
				case 0:
				{
					XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties;
					xlsBuiltInDocumentProperties.Category = this.ᜀ(A_0);
					num2 = 8;
					continue;
				}
				case 1:
				{
					XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties;
					xlsBuiltInDocumentProperties.CreatedTime = DateTime.Parse(this.ᜀ(A_0));
					num2 = 6;
					continue;
				}
				case 2:
				{
					XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties;
					xlsBuiltInDocumentProperties.Author = this.ᜀ(A_0);
					num2 = 2;
					continue;
				}
				case 3:
				{
					XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties;
					xlsBuiltInDocumentProperties.Comments = this.ᜀ(A_0);
					num2 = 28;
					continue;
				}
				case 4:
				{
					XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties;
					xlsBuiltInDocumentProperties.Keywords = this.ᜀ(A_0);
					num2 = 14;
					continue;
				}
				case 5:
				{
					XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties;
					xlsBuiltInDocumentProperties.LastAuthor = this.ᜀ(A_0);
					num2 = 34;
					continue;
				}
				case 6:
				{
					XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties;
					xlsBuiltInDocumentProperties.LastPrinted = DateTime.Parse(this.ᜀ(A_0));
					num2 = 4;
					continue;
				}
				case 7:
				{
					XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties;
					xlsBuiltInDocumentProperties.LastSaveTime = DateTime.Parse(this.ᜀ(A_0));
					num2 = 16;
					continue;
				}
				case 8:
				{
					XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties;
					xlsBuiltInDocumentProperties.Subject = this.ᜀ(A_0);
					num2 = 19;
					continue;
				}
				case 9:
				{
					XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties;
					xlsBuiltInDocumentProperties.Title = this.ᜀ(A_0);
					num2 = 13;
					continue;
				}
				default:
					num2 = 7;
					continue;
				}
				break;
			}
			case 13:
				goto IL_01D7;
			case 14:
				goto IL_01D7;
			case 15:
				num2 = 12;
				continue;
			case 16:
				goto IL_01D7;
			case 17:
				num2 = 24;
				continue;
			case 18:
				goto IL_03F9;
			case 19:
				goto IL_01D7;
			case 20:
			{
				if (A_0.IsEmptyElement)
				{
					num2 = 0;
					continue;
				}
				XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties = this.ᜉ.BuiltInDocumentProperties as XlsBuiltInDocumentProperties;
				A_0.Read();
				num2 = 30;
				continue;
			}
			case 21:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 23;
					continue;
				}
				num2 = 11;
				continue;
			case 23:
				return;
			case 24:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 9;
					continue;
				}
				goto IL_0199;
			}
			case 25:
			{
				int num3;
				string localName;
				if (spr\u22D2.ច.TryGetValue(localName, out num3))
				{
					num2 = 15;
					continue;
				}
				goto IL_0199;
			}
			case 26:
				goto IL_046D;
			case 27:
				if (A_0.LocalName != RecordTableEnumerator.b("夹医䰽┿ቁ㙃⥅㡇⽉㹋㩍㥏㝑❓", num))
				{
					num2 = 31;
					continue;
				}
				num2 = 20;
				continue;
			case 28:
				goto IL_01D7;
			case 29:
				goto IL_01D7;
			case 30:
				goto IL_01D7;
			case 31:
				goto IL_017A;
			case 32:
				goto IL_0199;
			case 33:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_02A0;
				default:
					if (false)
					{
					}
					spr\u22D2.ច = new Dictionary<string, int>(10)
					{
						{
							RecordTableEnumerator.b("夹崻䨽┿╁⭃㑅ㅇ", num),
							0
						},
						{
							RecordTableEnumerator.b("夹主嬽ℿ㙁⅃≅", num),
							1
						},
						{
							RecordTableEnumerator.b("夹主嬽ℿ㙁⭃㑅", num),
							2
						},
						{
							RecordTableEnumerator.b("帹夻䴽⌿ぁⵃ㙅㱇⍉⍋⁍", num),
							3
						},
						{
							RecordTableEnumerator.b("儹夻䜽㜿ⵁ㙃≅㭇", num),
							4
						},
						{
							RecordTableEnumerator.b("嘹崻䴽㐿ཁ⭃≅ⅇⱉ╋⭍㑏ၑⵓ", num),
							5
						},
						{
							RecordTableEnumerator.b("嘹崻䴽㐿ቁ㙃⽅♇㹉⥋⩍", num),
							6
						},
						{
							RecordTableEnumerator.b("圹医娽⤿⑁ⵃ⍅ⱇ", num),
							7
						},
						{
							RecordTableEnumerator.b("䤹䤻尽⨿❁❃㉅", num),
							8
						},
						{
							RecordTableEnumerator.b("丹唻䨽ⰿ❁", num),
							9
						}
					};
					num2 = 18;
					continue;
				}
				break;
			case 34:
				goto IL_01D7;
			case 35:
				goto IL_00BD;
			}
			if (A_0 == null)
			{
				num2 = 35;
				continue;
			}
			goto IL_046D;
			IL_0199:
			A_0.Skip();
			num2 = 29;
			continue;
			IL_01D7:
			num2 = 21;
			continue;
			IL_02A0:
			num2 = 17;
			continue;
			IL_03F9:
			num2 = 25;
			continue;
			IL_046D:
			num2 = 1;
		}
		IL_00BD:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻弽\u243f❁㙃", num));
		IL_017A:
		throw new XmlException(RecordTableEnumerator.b("漹刻嬽㠿㉁⅃╅㱇⽉⡋湍⡏㽑㡓癕ⱗ㭙㭛繝", num) + A_0.LocalName);
	}

	// Token: 0x06005040 RID: 20544 RVA: 0x00322B50 File Offset: 0x00321B50
	public void ᜦ(XmlReader A_0)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 33;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0269;
				case 1:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 18;
						continue;
					}
					A_0.Skip();
					num2 = 12;
					continue;
				case 2:
					goto IL_0269;
				case 3:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 17;
						continue;
					}
					goto IL_0210;
				case 4:
					goto IL_0269;
				case 5:
					num2 = 7;
					continue;
				case 6:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 19;
						continue;
					}
					A_0.Read();
					num2 = 32;
					continue;
				case 7:
					if (spr\u22D2.ឆ == null)
					{
						num2 = 34;
						continue;
					}
					goto IL_03E6;
				case 8:
				{
					if (A_0.IsEmptyElement)
					{
						num2 = 20;
						continue;
					}
					XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties = this.ᜉ.BuiltInDocumentProperties as XlsBuiltInDocumentProperties;
					A_0.Read();
					num2 = 2;
					continue;
				}
				case 9:
					goto IL_00EA;
				case 10:
					this.ᜉ.Version = ExcelVersion.Version2010;
					num2 = 35;
					continue;
				case 11:
				{
					string localName;
					int num3;
					if (spr\u22D2.ឆ.TryGetValue(localName, out num3))
					{
						num2 = 13;
						continue;
					}
					goto IL_01DE;
				}
				case 12:
					goto IL_0269;
				case 13:
					num2 = 38;
					continue;
				case 14:
					goto IL_0269;
				case 15:
					goto IL_01DE;
				case 16:
					goto IL_0269;
				case 17:
					return;
				case 18:
					num2 = 42;
					continue;
				case 19:
					num2 = 28;
					continue;
				case 20:
					return;
				case 21:
					num2 = 15;
					continue;
				case 22:
					goto IL_05D1;
				case 23:
					goto IL_0269;
				case 24:
					if (true)
					{
					}
					goto IL_0269;
				case 25:
					goto IL_0269;
				case 26:
					goto IL_0269;
				case 27:
					goto IL_03E6;
				case 28:
					if (A_0.LocalName != RecordTableEnumerator.b("ቁ㙃⥅㡇⽉㹋㩍㥏㝑❓", num))
					{
						num2 = 22;
						continue;
					}
					num2 = 8;
					continue;
				case 29:
					goto IL_0269;
				case 30:
					goto IL_0269;
				case 31:
					goto IL_0269;
				case 32:
					goto IL_0642;
				case 34:
					spr\u22D2.ឆ = new Dictionary<string, int>(15)
					{
						{
							RecordTableEnumerator.b("\u0341㑃㙅⑇⍉⽋⽍\u244f㭑㭓㡕", num),
							0
						},
						{
							RecordTableEnumerator.b("Łⱃ❅㩇⭉⽋㩍㕏⁑❓", num),
							1
						},
						{
							RecordTableEnumerator.b("Ł⭃⭅㡇⭉≋㝍", num),
							2
						},
						{
							RecordTableEnumerator.b("แⵃ⡅ⵇ㥉", num),
							3
						},
						{
							RecordTableEnumerator.b("ཁ╃⡅⥇ⵉ⥋㱍", num),
							4
						},
						{
							RecordTableEnumerator.b("ཁ\u0943Յ⑇⍉㱋㵍", num),
							5
						},
						{
							RecordTableEnumerator.b("\u0c41⭃㉅ⵇ㥉", num),
							6
						},
						{
							RecordTableEnumerator.b("ቁ╃ⅅⵇ㥉", num),
							7
						},
						{
							RecordTableEnumerator.b("ቁ╃㑅⥇ⵉ㹋⽍⁏㩑❓", num),
							8
						},
						{
							RecordTableEnumerator.b("ቁ㙃⍅㭇⽉≋㩍ㅏ♑㵓㥕㙗᱙㍛ⱝൟ\u0361\u1063", num),
							9
						},
						{
							RecordTableEnumerator.b("ᙁ⅃⭅㡇♉ⵋ㩍㕏", num),
							10
						},
						{
							RecordTableEnumerator.b("ᙁ⭃㉅⥇♉ᡋ❍㵏㝑", num),
							11
						},
						{
							RecordTableEnumerator.b("ᕁ⭃㑅ⱇ㥉", num),
							12
						},
						{
							RecordTableEnumerator.b("\u0a41㵃㙅ⵇ㡉⁋❍㹏㥑ᙓ㝕⭗㽙", num),
							13
						},
						{
							RecordTableEnumerator.b("\u0341㑃㙅ṇ⽉㹋㵍㥏㵑㩓", num),
							14
						}
					};
					num2 = 27;
					continue;
				case 35:
					goto IL_0269;
				case 36:
					goto IL_0269;
				case 37:
					goto IL_0269;
				case 38:
				{
					int num3;
					switch (num3)
					{
					case 0:
					{
						XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties;
						xlsBuiltInDocumentProperties.ApplicationName = this.ᜀ(A_0);
						num2 = 29;
						continue;
					}
					case 1:
					{
						XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties;
						xlsBuiltInDocumentProperties.Characters = XmlConvert.ToInt32(this.ᜀ(A_0));
						num2 = 0;
						continue;
					}
					case 2:
					{
						XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties;
						xlsBuiltInDocumentProperties.Company = this.ᜀ(A_0);
						num2 = 30;
						continue;
					}
					case 3:
					{
						XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties;
						xlsBuiltInDocumentProperties.LineCount = XmlConvert.ToInt32(this.ᜀ(A_0));
						num2 = 41;
						continue;
					}
					case 4:
					{
						XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties;
						xlsBuiltInDocumentProperties.Manager = this.ᜀ(A_0);
						num2 = 26;
						continue;
					}
					case 5:
					{
						XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties;
						xlsBuiltInDocumentProperties.MultimediaClipCount = XmlConvert.ToInt32(this.ᜀ(A_0));
						num2 = 37;
						continue;
					}
					case 6:
					{
						XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties;
						xlsBuiltInDocumentProperties.SlideCount = XmlConvert.ToInt32(this.ᜀ(A_0));
						num2 = 23;
						continue;
					}
					case 7:
					{
						XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties;
						xlsBuiltInDocumentProperties.PageCount = XmlConvert.ToInt32(this.ᜀ(A_0));
						num2 = 25;
						continue;
					}
					case 8:
					{
						XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties;
						xlsBuiltInDocumentProperties.ParagraphCount = XmlConvert.ToInt32(this.ᜀ(A_0));
						num2 = 14;
						continue;
					}
					case 9:
					{
						XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties;
						xlsBuiltInDocumentProperties.PresentationTarget = this.ᜀ(A_0);
						num2 = 36;
						continue;
					}
					case 10:
					{
						XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties;
						xlsBuiltInDocumentProperties.Template = this.ᜀ(A_0);
						num2 = 40;
						continue;
					}
					case 11:
					{
						XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties;
						xlsBuiltInDocumentProperties.EditTime = TimeSpan.FromMinutes((double)XmlConvert.ToInt32(this.ᜀ(A_0)));
						num2 = 24;
						continue;
					}
					case 12:
					{
						XlsBuiltInDocumentProperties xlsBuiltInDocumentProperties;
						xlsBuiltInDocumentProperties.WordCount = XmlConvert.ToInt32(this.ᜀ(A_0));
						num2 = 31;
						continue;
					}
					case 13:
					{
						spr\u1AA2 spr_u1AA = (spr\u1AA2)this.ᜉ.CustomDocumentProperties;
						XlsDocumentProperty xlsDocumentProperty = (XlsDocumentProperty)spr_u1AA.ᜃ(RecordTableEnumerator.b("ᵁᑃཅ\u0c47ᕉKݍṏᥑᙓ\u1755\u0b57Ὑ", num));
						xlsDocumentProperty.Blob = Encoding.Unicode.GetBytes(this.ᜀ(A_0) + RecordTableEnumerator.b("䉁", num));
						num2 = 4;
						continue;
					}
					case 14:
					{
						double num4 = A_0.ReadElementContentAsDouble();
						num2 = 39;
						continue;
					}
					default:
						num2 = 21;
						continue;
					}
					break;
				}
				case 39:
				{
					double num4;
					if (num4 > 14.0)
					{
						num2 = 10;
						continue;
					}
					goto IL_0269;
				}
				case 40:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0210;
					default:
						if (false)
						{
						}
						goto IL_0269;
					}
					break;
				case 41:
					goto IL_0269;
				case 42:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_01DE;
				}
				}
				if (A_0 == null)
				{
					num2 = 9;
					continue;
				}
				goto IL_0642;
				IL_01DE:
				A_0.Skip();
				num2 = 16;
				continue;
				IL_0210:
				num2 = 1;
				continue;
				IL_0269:
				num2 = 3;
				continue;
				IL_03E6:
				num2 = 11;
				continue;
				IL_0642:
				num2 = 6;
			}
			IL_00EA:
			throw new ArgumentNullException(RecordTableEnumerator.b("ぁ⅃❅ⱇ⽉㹋", num));
			IL_05D1:
			throw new XmlException(RecordTableEnumerator.b("ᝁ⩃⍅ぇ㩉⥋ⵍ\u244f㝑こ癕⁗㝙せ繝ᑟ\u0361\u0363䙥", num) + A_0.LocalName);
		}
		}
	}

	// Token: 0x06005041 RID: 20545 RVA: 0x003232B0 File Offset: 0x003222B0
	public void ᜨ(XmlReader A_0)
	{
		int num = 14;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0129;
			case 1:
				num2 = 6;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00DA;
				default:
				{
					if (false)
					{
					}
					if (A_0.IsEmptyElement)
					{
						num2 = 11;
						continue;
					}
					spr\u1AA2 spr_u1AA = (spr\u1AA2)this.ᜉ.CustomDocumentProperties;
					A_0.Read();
					num2 = 14;
					continue;
				}
				}
				break;
			case 3:
				goto IL_006C;
			case 5:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 15;
					continue;
				}
				A_0.Skip();
				goto IL_00DA;
			case 6:
				if (A_0.LocalName != RecordTableEnumerator.b("ᑃ㑅❇㩉⥋㱍\u244f㭑ㅓ╕", num))
				{
					num2 = 12;
					continue;
				}
				num2 = 2;
				continue;
			case 7:
				goto IL_0129;
			case 8:
				return;
			case 9:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 8;
					continue;
				}
				num2 = 5;
				continue;
			case 10:
			{
				spr\u1AA2 spr_u1AA;
				this.ᜀ(A_0, spr_u1AA);
				num2 = 7;
				continue;
			}
			case 11:
				return;
			case 12:
				goto IL_01BE;
			case 13:
				if (A_0.LocalName == RecordTableEnumerator.b("㑃㑅❇㩉⥋㱍\u244f⭑", num))
				{
					num2 = 10;
					continue;
				}
				goto IL_0129;
			case 14:
				goto IL_0129;
			case 15:
				num2 = 13;
				continue;
			case 16:
				goto IL_00B0;
			case 17:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 1;
					continue;
				}
				A_0.Read();
				num2 = 16;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			IL_00B0:
			num2 = 17;
			continue;
			IL_00DA:
			num2 = 0;
			continue;
			IL_0129:
			num2 = 9;
		}
		IL_006C:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅⥇⹉⥋㱍", num));
		IL_01BE:
		throw new XmlException(RecordTableEnumerator.b("ᅃ⡅ⵇ㉉㱋⭍㍏♑ㅓ㉕硗≙ㅛ㉝䁟ᙡգť䡧", num) + A_0.LocalName);
	}

	// Token: 0x06005042 RID: 20546 RVA: 0x003234F0 File Offset: 0x003224F0
	public void ᜀ(XmlReader A_0, spr\u1AA2 A_1)
	{
		int num = 18;
		int num2 = 13;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				num2 = 33;
				continue;
			case 1:
				goto IL_0254;
			case 2:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 3;
					continue;
				}
				goto IL_0443;
			}
			case 3:
				num2 = 4;
				continue;
			case 4:
				if (true)
				{
				}
				if (spr\u22D2.ជ == null)
				{
					num2 = 31;
					continue;
				}
				goto IL_01DC;
			case 5:
				goto IL_00B9;
			case 6:
			{
				if (A_0.LocalName != RecordTableEnumerator.b("㡇㡉⍋㹍㕏⁑⁓⽕", num))
				{
					num2 = 15;
					continue;
				}
				XlsDocumentProperty xlsDocumentProperty = null;
				num2 = 21;
				continue;
			}
			case 7:
				if (A_1 == null)
				{
					num2 = 28;
					continue;
				}
				num2 = 6;
				continue;
			case 8:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 32;
					continue;
				}
				num2 = 18;
				continue;
			case 9:
				num2 = 23;
				continue;
			case 10:
				goto IL_0254;
			case 11:
				A_0.Read();
				num2 = 26;
				continue;
			case 12:
				num2 = 2;
				continue;
			case 14:
				goto IL_0254;
			case 15:
				goto IL_030A;
			case 16:
				goto IL_0254;
			case 17:
				goto IL_0254;
			case 18:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 12;
					continue;
				}
				A_0.Read();
				num2 = 17;
				continue;
			case 19:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00F3;
				default:
					if (false)
					{
					}
					goto IL_0254;
				}
				break;
			case 20:
				goto IL_01DC;
			case 21:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("♇⭉⅋⭍", num)))
				{
					num2 = 25;
					continue;
				}
				goto IL_03F5;
			case 22:
				if (!A_0.IsEmptyElement)
				{
					num2 = 11;
					continue;
				}
				goto IL_052E;
			case 23:
				goto IL_00F3;
			case 24:
				goto IL_03F5;
			case 25:
			{
				XlsDocumentProperty xlsDocumentProperty = (XlsDocumentProperty)A_1.ᜃ(A_0.Value);
				num2 = 24;
				continue;
			}
			case 26:
				goto IL_0254;
			case 27:
				goto IL_0254;
			case 28:
				goto IL_043E;
			case 29:
				goto IL_0254;
			case 30:
			{
				string localName;
				if (spr\u22D2.ជ.TryGetValue(localName, out num3))
				{
					num2 = 9;
					continue;
				}
				goto IL_0443;
			}
			case 31:
				spr\u22D2.ជ = new Dictionary<string, int>(7)
				{
					{
						RecordTableEnumerator.b("⑇㩉㭋㵍\u244f⁑", num),
						0
					},
					{
						RecordTableEnumerator.b("⑇㩉㽋㩍≏", num),
						1
					},
					{
						RecordTableEnumerator.b("⹇⍉⁋⭍\u244f㭑㥓㍕", num),
						2
					},
					{
						RecordTableEnumerator.b("㩇牉", num),
						3
					},
					{
						RecordTableEnumerator.b("ⅇ繉", num),
						4
					},
					{
						RecordTableEnumerator.b("ⅇ⑉㡋", num),
						5
					},
					{
						RecordTableEnumerator.b("⩇╉⍋≍", num),
						6
					}
				};
				num2 = 20;
				continue;
			case 32:
				goto IL_0277;
			case 33:
				goto IL_0443;
			case 34:
				goto IL_0254;
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			num2 = 7;
			continue;
			IL_00F3:
			switch (num3)
			{
			case 0:
			{
				XlsDocumentProperty xlsDocumentProperty;
				xlsDocumentProperty.PropertyType = PropertyType.String;
				xlsDocumentProperty.Text = this.ᜀ(A_0);
				num2 = 14;
				continue;
			}
			case 1:
			{
				XlsDocumentProperty xlsDocumentProperty;
				xlsDocumentProperty.PropertyType = PropertyType.AsciiString;
				xlsDocumentProperty.Text = this.ᜀ(A_0);
				num2 = 16;
				continue;
			}
			case 2:
			{
				XlsDocumentProperty xlsDocumentProperty;
				xlsDocumentProperty.PropertyType = PropertyType.DateTime;
				xlsDocumentProperty.DateTime = DateTime.Parse(this.ᜀ(A_0));
				num2 = 1;
				continue;
			}
			case 3:
			{
				XlsDocumentProperty xlsDocumentProperty;
				xlsDocumentProperty.PropertyType = PropertyType.Double;
				xlsDocumentProperty.Double = XmlConvert.ToDouble(this.ᜀ(A_0));
				num2 = 27;
				continue;
			}
			case 4:
			{
				XlsDocumentProperty xlsDocumentProperty;
				xlsDocumentProperty.PropertyType = PropertyType.Int32;
				xlsDocumentProperty.Int32 = XmlConvert.ToInt32(this.ᜀ(A_0));
				num2 = 19;
				continue;
			}
			case 5:
			{
				XlsDocumentProperty xlsDocumentProperty;
				xlsDocumentProperty.PropertyType = PropertyType.Int;
				xlsDocumentProperty.Integer = XmlConvert.ToInt32(this.ᜀ(A_0));
				num2 = 10;
				continue;
			}
			case 6:
			{
				XlsDocumentProperty xlsDocumentProperty;
				xlsDocumentProperty.PropertyType = PropertyType.Bool;
				xlsDocumentProperty.Boolean = bool.Parse(this.ᜀ(A_0));
				num2 = 34;
				continue;
			}
			default:
				num2 = 0;
				continue;
			}
			IL_01DC:
			num2 = 30;
			continue;
			IL_0254:
			num2 = 8;
			continue;
			IL_03F5:
			A_0.MoveToElement();
			num2 = 22;
			continue;
			IL_0443:
			A_0.Skip();
			num2 = 29;
		}
		IL_00B9:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩇⽉ⵋ⩍㕏⁑", num));
		IL_0277:
		goto IL_052E;
		IL_030A:
		throw new XmlException(RecordTableEnumerator.b("ᵇ⑉⥋㙍⁏㝑㝓≕㵗㹙籛♝ൟ\u0e61䑣ብ१൩䱫", num) + A_0.LocalName);
		IL_043E:
		throw new ArgumentNullException(RecordTableEnumerator.b("⭇㽉㽋㩍㽏㽑ѓ\u2455㝗⩙㥛ⱝᑟୡţᕥ", num));
		IL_052E:
		A_0.Read();
	}

	// Token: 0x06005043 RID: 20547 RVA: 0x00323A34 File Offset: 0x00322A34
	internal void ᜃ(XmlReader A_0, RelationsCollection A_1)
	{
		int num = 13;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0116;
			case 1:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 9;
					continue;
				}
				goto IL_01D2;
			}
			case 2:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("ⱂ⥄≆Ո≊⍌\u244e", num)))
				{
					num2 = 5;
					continue;
				}
				goto IL_00F9;
			}
			case 3:
			{
				string localName;
				if (!(localName == RecordTableEnumerator.b("♂㵄㍆ⱈ㥊⍌⹎㵐ᅒ㩔㡖㉘", num)))
				{
					num2 = 4;
					continue;
				}
				goto IL_00CC;
			}
			case 4:
				num2 = 2;
				continue;
			case 5:
				goto IL_00E9;
			case 6:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 8;
					continue;
				}
				A_0.Read();
				num2 = 0;
				continue;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E9;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 10;
					continue;
				}
				break;
			case 9:
				num2 = 3;
				continue;
			case 10:
				if (A_0.LocalName != RecordTableEnumerator.b("♂㵄㍆ⱈ㥊⍌⹎㵐ὒ㱔㥖㉘", num))
				{
					num2 = 13;
					continue;
				}
				A_0.Read();
				num2 = 1;
				continue;
			case 11:
				goto IL_005F;
			case 12:
				goto IL_00F4;
			case 13:
				goto IL_01CD;
			}
			if (A_0 == null)
			{
				num2 = 11;
				continue;
			}
			goto IL_0116;
			IL_00E9:
			num2 = 12;
			continue;
			IL_0116:
			num2 = 6;
		}
		IL_005F:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⁄♆ⵈ⹊㽌", num));
		IL_00CC:
		this.ᜀ(A_0, A_1);
		return;
		IL_00F4:
		goto IL_01D2;
		IL_00F9:
		this.ᜁ(A_0, A_1);
		return;
		IL_01CD:
		throw new XmlException(RecordTableEnumerator.b("ᙂ⭄≆ㅈ㭊⡌ⱎ═㙒ㅔ睖⅘㙚ㅜ罞ᕠɢɤ䥦", num));
		IL_01D2:
		throw new XmlException(RecordTableEnumerator.b("ᙂ⭄㑆㱈㭊㵌⁎⍐❒ご㍖祘⍚ぜ㍞䅠ᝢѤf", num));
	}

	// Token: 0x06005044 RID: 20548 RVA: 0x00323C28 File Offset: 0x00322C28
	private void ᜁ(XmlReader A_0, RelationsCollection A_1)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			XlsExternWorkbook xlsExternWorkbook;
			string text;
			for (;;)
			{
				string text2;
				switch (num2)
				{
				case 0:
					goto IL_0069;
				case 1:
					xlsExternWorkbook.ProgramId = A_0.Value;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0212;
					default:
						if (false)
						{
						}
						num2 = 6;
						continue;
					}
					break;
				case 2:
					goto IL_00EF;
				case 4:
					text = text.Substring(RecordTableEnumerator.b("⍄⹆╈⹊睌恎繐籒", num).Length);
					num2 = 5;
					continue;
				case 5:
					goto IL_0212;
				case 6:
					goto IL_00F4;
				case 7:
					goto IL_0190;
				case 8:
					if (A_0.LocalName != RecordTableEnumerator.b("⩄⭆ⱈ\u074a\u244cⅎ㩐", num))
					{
						num2 = 2;
						continue;
					}
					text2 = null;
					num2 = 10;
					continue;
				case 9:
					if (text.StartsWith(RecordTableEnumerator.b("⍄⹆╈⹊睌恎繐籒", num)))
					{
						num2 = 4;
						continue;
					}
					goto IL_0278;
				case 10:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("ⱄ⍆", num), RecordTableEnumerator.b("ⵄ㍆㵈㭊睌恎繐⁒㙔㽖㱘㙚㱜ⱞ你\u0c62ᕤɦݨ፪l\u036eᝰᱲݴ\u1a76ᡸ\u0f7a\u0e7c兾\uee80\uf182\ue284ꢆ\ue688\ued8a\ueb8c\ue68e\uf290\uf692톔\uf896滛\uee9a\uf09c爵쾠힢誤閦馨鮪鮬肮쎰횲\ud9b4횶춸튺튼톾닀ꯂ계럆뫈", num)))
					{
						num2 = 11;
						continue;
					}
					goto IL_0190;
				case 11:
					text2 = A_0.Value;
					num2 = 7;
					continue;
				case 12:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㕄㕆♈ⱊь⭎", num)))
					{
						num2 = 1;
						continue;
					}
					goto IL_00F4;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 8;
				continue;
				IL_00F4:
				int num3;
				spr\u2141 spr_u = xlsExternWorkbook.ExternNames.ᜀ(num3).ᜄ();
				spr_u.ᜄ(true);
				spr_u.ᜃ(false);
				spr_u.ᜁ(true);
				spr_u.ᜀ(true);
				spr_u.ᜂ(false);
				sprᦨ sprᦨ = A_1[text2];
				text = Uri.UnescapeDataString(sprᦨ.ᜂ());
				num2 = 9;
				continue;
				IL_0190:
				xlsExternWorkbook = this.ᜀ(A_1, text2, null);
				num3 = xlsExternWorkbook.ExternNames.ᜃ(RecordTableEnumerator.b("扄", num));
				num2 = 12;
			}
			IL_0069:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㝄≆⡈⽊⡌㵎", num));
			IL_00EF:
			throw new XmlException(RecordTableEnumerator.b("၄⥆ⱈ㍊㵌⩎㉐❒ご㍖祘⍚ぜ㍞䅠ᝢѤf䝨", num));
			IL_0212:
			IL_0278:
			xlsExternWorkbook.URL = text;
			A_0.Skip();
			return;
		}
		}
	}

	// Token: 0x06005045 RID: 20549 RVA: 0x00323EBC File Offset: 0x00322EBC
	private void ᜀ(XmlReader A_0, RelationsCollection A_1)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				XlsExternWorkbook xlsExternWorkbook;
				switch (num2)
				{
				case 0:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("丼圾⑀♂ㅄ\u0346⡈㽊ⱌᱎ㑐❒", num)))
					{
						num2 = 20;
						continue;
					}
					this.ᜁ(A_0, xlsExternWorkbook);
					num2 = 10;
					continue;
				}
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01A1;
					default:
						if (false)
						{
						}
						num2 = 19;
						continue;
					}
					break;
				case 3:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 5;
						continue;
					}
					A_0.Read();
					if (true)
					{
					}
					num2 = 16;
					continue;
				case 4:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("夼娾❀⩂⭄≆ⵈՊⱌ≎㑐⁒", num)))
					{
						num2 = 8;
						continue;
					}
					this.ᜃ(A_0, xlsExternWorkbook);
					num2 = 6;
					continue;
				}
				case 5:
					num2 = 11;
					continue;
				case 6:
					goto IL_020C;
				case 7:
					goto IL_02B7;
				case 8:
					num2 = 26;
					continue;
				case 9:
				{
					if (A_0.LocalName != RecordTableEnumerator.b("堼䜾㕀♂㝄⥆⡈❊ཌ⁎㹐㡒", num))
					{
						num2 = 7;
						continue;
					}
					string text = null;
					num2 = 14;
					continue;
				}
				case 10:
					goto IL_020C;
				case 11:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_01F8;
				}
				case 12:
					goto IL_00A7;
				case 13:
					goto IL_020C;
				case 14:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("吼嬾", num), RecordTableEnumerator.b("唼䬾㕀㍂罄框晈㡊⹌❎㑐㹒㑔\u2456睘㑚ⵜ㩞འ᭢ࡤ୦ཨѪὬɮၰݲٴ奶ᙸॺ\u1a7c偾\uee80\ue582\ue384\uee86\uea88\uee8a즌\ue08e\uf290\ue692\uf894\uf296\uf798\uef9a늜궞醠鎢鎤袦\udba8캪솬캮얰\udab2\udab4\ud9b6쪸펺풼쾾닀", num)))
					{
						num2 = 25;
						continue;
					}
					goto IL_0258;
				case 15:
					num2 = 0;
					continue;
				case 16:
					goto IL_01A1;
				case 17:
					goto IL_0258;
				case 18:
					goto IL_020C;
				case 19:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("丼圾⑀♂ㅄ\u0946⡈♊⡌㱎", num)))
					{
						num2 = 15;
						continue;
					}
					List<string> list = this.ᜃ(A_0);
					string text;
					xlsExternWorkbook = this.ᜀ(A_1, text, list);
					num2 = 18;
					continue;
				}
				case 20:
					num2 = 4;
					continue;
				case 21:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 23;
						continue;
					}
					num2 = 3;
					continue;
				case 22:
					num2 = 13;
					continue;
				case 23:
					goto IL_0231;
				case 24:
					if (!A_0.IsEmptyElement)
					{
						num2 = 22;
						continue;
					}
					goto IL_0377;
				case 25:
				{
					string text = A_0.Value;
					num2 = 17;
					continue;
				}
				case 26:
					goto IL_0184;
				}
				if (A_0 == null)
				{
					num2 = 12;
					continue;
				}
				num2 = 9;
				continue;
				IL_020C:
				num2 = 21;
				continue;
				IL_01A1:
				goto IL_020C;
				IL_0258:
				xlsExternWorkbook = null;
				num2 = 24;
			}
			IL_00A7:
			throw new ArgumentNullException(RecordTableEnumerator.b("似娾\u2040❂⁄㕆", num));
			IL_0184:
			IL_01F8:
			throw new XmlException(RecordTableEnumerator.b("格儾⑀㭂㕄≆⩈㽊⡌⭎煐⭒㡔㭖祘⽚㱜㡞你", num));
			IL_0231:
			goto IL_0377;
			IL_02B7:
			throw new XmlException(RecordTableEnumerator.b("格儾⑀㭂㕄≆⩈㽊⡌⭎煐⭒㡔㭖祘⽚㱜㡞你", num));
			IL_0377:
			A_0.Read();
			return;
		}
		}
	}

	// Token: 0x06005046 RID: 20550 RVA: 0x00324248 File Offset: 0x00323248
	private void ᜃ(XmlReader A_0, XlsExternWorkbook A_1)
	{
		int num = 0;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 12;
				continue;
			case 1:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 13;
					continue;
				}
				num2 = 14;
				continue;
			case 2:
				if (!A_0.IsEmptyElement)
				{
					num2 = 15;
					continue;
				}
				goto IL_01C6;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01C6;
				default:
					if (false)
					{
					}
					goto IL_013D;
				}
				break;
			case 4:
				num2 = 7;
				continue;
			case 5:
				this.ᜂ(A_0, A_1);
				num2 = 11;
				continue;
			case 7:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("刵崷尹唻倽┿♁\u0a43❅╇⽉", num))
				{
					num2 = 5;
					continue;
				}
				goto IL_0089;
			}
			case 8:
				goto IL_0084;
			case 9:
				goto IL_013D;
			case 10:
				goto IL_013D;
			case 11:
				goto IL_013D;
			case 12:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 4;
					continue;
				}
				goto IL_0089;
			}
			case 13:
				goto IL_015D;
			case 14:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 0;
					continue;
				}
				A_0.Skip();
				num2 = 3;
				continue;
			case 15:
				A_0.Read();
				num2 = 9;
				continue;
			}
			if (true)
			{
			}
			if (A_0.LocalName != RecordTableEnumerator.b("刵崷尹唻倽┿♁\u0a43❅╇⽉㽋", num))
			{
				num2 = 8;
				continue;
			}
			num2 = 2;
			continue;
			IL_0089:
			A_0.Skip();
			num2 = 10;
			continue;
			IL_013D:
			num2 = 1;
		}
		IL_0084:
		throw new XmlException();
		IL_015D:
		IL_01C6:
		A_0.Read();
	}

	// Token: 0x06005047 RID: 20551 RVA: 0x00324424 File Offset: 0x00323424
	private void ᜂ(XmlReader A_0, XlsExternWorkbook A_1)
	{
		int num = 9;
		int num2 = 0;
		string text;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				break;
			case 1:
				goto IL_0058;
			case 2:
				text = A_0.Value;
				num2 = 3;
				continue;
			case 3:
				goto IL_0069;
			case 4:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("儾\u2040⹂⁄", num)))
				{
					goto IL_00A7;
				}
				goto IL_00C4;
			}
			if (A_0.LocalName != RecordTableEnumerator.b("嬾⑀╂ⱄ⥆ⱈ⽊\u034c⹎㱐㙒", num))
			{
				num2 = 1;
				continue;
			}
			text = null;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				num2 = 4;
				continue;
			}
			IL_00A7:
			num2 = 2;
		}
		IL_0058:
		throw new XmlException();
		IL_0069:
		IL_00C4:
		A_1.ExternNames.ᜃ(text);
	}

	// Token: 0x06005048 RID: 20552 RVA: 0x00324504 File Offset: 0x00323504
	private void ᜁ(XmlReader A_0, XlsExternWorkbook A_1)
	{
		int num = 17;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_01C0;
			case 1:
				num2 = 8;
				continue;
			case 2:
				goto IL_0153;
			case 4:
				num2 = 16;
				continue;
			case 5:
				goto IL_0176;
			case 6:
				if (!A_0.IsEmptyElement)
				{
					num2 = 17;
					continue;
				}
				goto IL_023D;
			case 7:
				goto IL_0153;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E4;
				default:
				{
					if (false)
					{
					}
					string localName;
					if (localName == RecordTableEnumerator.b("㑆ⅈ⹊⡌㭎ᕐ㉒⅔㙖", num))
					{
						num2 = 14;
						continue;
					}
					goto IL_0108;
				}
				}
				break;
			case 9:
				goto IL_0153;
			case 10:
				goto IL_0153;
			case 11:
				goto IL_013C;
			case 12:
				goto IL_0081;
			case 13:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 5;
					continue;
				}
				num2 = 19;
				continue;
			case 14:
				this.ᜀ(A_0, A_1);
				num2 = 7;
				continue;
			case 15:
				if (A_1 == null)
				{
					if (true)
					{
					}
					num2 = 11;
					continue;
				}
				num2 = 18;
				continue;
			case 16:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 1;
					continue;
				}
				goto IL_0108;
			}
			case 17:
				A_0.Read();
				num2 = 2;
				continue;
			case 18:
				if (A_0.LocalName != RecordTableEnumerator.b("㑆ⅈ⹊⡌㭎ᕐ㉒⅔㙖\u0a58㹚⥜", num))
				{
					num2 = 0;
					continue;
				}
				num2 = 6;
				continue;
			case 19:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					goto IL_00E4;
				}
				A_0.Skip();
				num2 = 9;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 12;
				continue;
			}
			num2 = 15;
			continue;
			IL_00E4:
			num2 = 4;
			continue;
			IL_0108:
			A_0.Skip();
			num2 = 10;
			continue;
			IL_0153:
			num2 = 13;
		}
		IL_0081:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕆ⱈ⩊⥌⩎⍐", num));
		IL_013C:
		throw new ArgumentNullException(RecordTableEnumerator.b("≆ㅈ㽊⡌㵎㽐ᅒ㩔㡖㉘", num));
		IL_0176:
		goto IL_023D;
		IL_01C0:
		throw new XmlException();
		IL_023D:
		A_0.Skip();
	}

	// Token: 0x06005049 RID: 20553 RVA: 0x00324754 File Offset: 0x00323754
	private void ᜀ(XmlReader A_0, XlsExternWorkbook A_1)
	{
		int num = 7;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0044;
			case 1:
				goto IL_00B3;
			case 2:
				goto IL_00DA;
			case 3:
				goto IL_00FB;
			case 4:
				if (A_0.LocalName != RecordTableEnumerator.b("丼圾⑀♂ㅄ\u0346⡈㽊ⱌ", num))
				{
					num2 = 5;
					continue;
				}
				num2 = 2;
				continue;
			case 5:
				goto IL_0077;
			case 7:
				if (A_1 != null)
				{
					num2 = 4;
					continue;
				}
				if (true)
				{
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
					num2 = 1;
					continue;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num2 = 7;
			continue;
			IL_00DA:
			if (A_0.MoveToAttribute(RecordTableEnumerator.b("丼圾⑀♂ㅄๆⵈ", num)))
			{
				goto IL_011B;
			}
			num2 = 3;
		}
		IL_0044:
		throw new ArgumentException(RecordTableEnumerator.b("似娾\u2040❂⁄㕆", num));
		IL_0077:
		throw new XmlException();
		IL_00B3:
		throw new ArgumentNullException(RecordTableEnumerator.b("堼䜾㕀♂㝄⥆\u0b48⑊≌\u244e", num));
		IL_00FB:
		throw new XmlException();
		IL_011B:
		int num3 = XmlConvert.ToInt32(A_0.Value);
		XlsExternWorksheet xlsExternWorksheet = A_1.Worksheets[num3];
		A_0.MoveToElement();
		xlsExternWorksheet.AdditionalAttributes = this.ᜀ(A_0, xlsExternWorksheet, null, RecordTableEnumerator.b("帼娾ⵀ⽂", num));
	}

	// Token: 0x0600504A RID: 20554 RVA: 0x003248BC File Offset: 0x003238BC
	private XlsExternWorkbook ᜀ(RelationsCollection A_0, string A_1, List<string> A_2)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			string text;
			for (;;)
			{
				sprᦨ sprᦨ = A_0[A_1];
				text = sprᦨ.ᜂ();
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00B9;
					case 1:
						if (!text.StartsWith(RecordTableEnumerator.b("娻圽ⰿ❁繃楅杇敉", num)))
						{
							goto IL_00BB;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case 2:
						text = text.Substring(RecordTableEnumerator.b("娻圽ⰿ❁繃楅杇敉", num).Length);
						num2 = 0;
						continue;
					}
					break;
				}
			}
			IL_00B9:
			IL_00BB:
			text = Uri.UnescapeDataString(text);
			string fileName = Path.GetFileName(text);
			string text2 = text.Substring(0, text.Length - fileName.Length);
			int num3 = this.ᜉ.ExternWorkbooks.Add(text2, fileName, A_2, null);
			return this.ᜉ.ExternWorkbooks[num3];
		}
		}
	}

	// Token: 0x0600504B RID: 20555 RVA: 0x003249D0 File Offset: 0x003239D0
	private List<string> ᜃ(XmlReader A_0)
	{
		int num = 5;
		int num2 = 0;
		List<string> list;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				if (!A_0.IsEmptyElement)
				{
					num2 = 2;
					continue;
				}
				goto IL_0214;
			case 2:
				goto IL_015F;
			case 3:
				goto IL_0135;
			case 4:
			{
				if (!A_0.MoveToAttribute(RecordTableEnumerator.b("䴺尼匾", num)))
				{
					num2 = 3;
					continue;
				}
				string value = A_0.Value;
				list.Add(value);
				num2 = 9;
				continue;
			}
			case 5:
				goto IL_013A;
			case 6:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 10;
					continue;
				}
				goto IL_00BF;
			case 7:
				if (A_0.LocalName != RecordTableEnumerator.b("䠺唼娾⑀㝂\u0b44♆⑈⹊㹌", num))
				{
					num2 = 15;
					continue;
				}
				list = new List<string>();
				num2 = 1;
				continue;
			case 8:
				goto IL_015A;
			case 9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_015F;
				default:
					if (false)
					{
					}
					goto IL_00BF;
				}
				break;
			case 10:
				num2 = 14;
				continue;
			case 11:
				goto IL_013A;
			case 12:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 8;
					continue;
				}
				num2 = 6;
				continue;
			case 13:
				num2 = 4;
				continue;
			case 14:
				if (A_0.LocalName == RecordTableEnumerator.b("䠺唼娾⑀㝂\u0b44♆⑈⹊", num))
				{
					num2 = 13;
					continue;
				}
				goto IL_00BF;
			case 15:
				goto IL_0107;
			case 16:
				goto IL_0068;
			}
			if (A_0 == null)
			{
				num2 = 16;
				continue;
			}
			num2 = 7;
			continue;
			IL_00BF:
			A_0.Read();
			num2 = 5;
			continue;
			IL_013A:
			num2 = 12;
			continue;
			IL_015F:
			num2 = 11;
		}
		IL_0068:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
		IL_0107:
		throw new XmlException(RecordTableEnumerator.b("渺匼娾㥀㍂⁄⑆㵈⹊⥌潎⥐㹒㥔睖ⵘ㩚㩜", num));
		IL_0135:
		throw new XmlException();
		IL_015A:
		IL_0214:
		A_0.Read();
		return list;
	}

	// Token: 0x0600504C RID: 20556 RVA: 0x00324BFC File Offset: 0x00323BFC
	private void ᜁ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2;
			int num3;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00D7:
				num2 = (int)XmlConvert.ToUInt16(A_0.Value);
				goto IL_0299;
			default:
				if (false)
				{
				}
				num3 = 12;
				break;
			}
			XlsHPageBreak xlsHPageBreak;
			int num6;
			int num7;
			for (;;)
			{
				IL_0048:
				int num4;
				int num5;
				XlsHPageBreaksCollection xlsHPageBreaksCollection;
				switch (num3)
				{
				case 0:
					if (!A_0.MoveToAttribute(RecordTableEnumerator.b("嘾╀", num)))
					{
						num3 = 15;
						continue;
					}
					num3 = 2;
					continue;
				case 1:
					goto IL_01DA;
				case 2:
					num4 = XmlConvert.ToInt32(A_0.Value);
					goto IL_0324;
				case 3:
					goto IL_01FF;
				case 4:
					num5 = 0;
					goto IL_02ED;
				case 5:
					goto IL_01C4;
				case 6:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num3 = 3;
						continue;
					}
					num3 = 8;
					continue;
				case 7:
					goto IL_0160;
				case 8:
					if (A_0.LocalName == RecordTableEnumerator.b("崾㍀⡂", num))
					{
						num3 = 22;
						continue;
					}
					goto IL_0166;
				case 9:
					num3 = 7;
					continue;
				case 10:
					xlsHPageBreak.Type = PageBreakType.Manual;
					num3 = 5;
					continue;
				case 11:
					if (!A_0.MoveToAttribute(RecordTableEnumerator.b("刾⡀ⵂ", num)))
					{
						num3 = 18;
						continue;
					}
					num3 = 20;
					continue;
				case 13:
					goto IL_0166;
				case 14:
					goto IL_00D7;
				case 15:
					num3 = 17;
					continue;
				case 16:
					if (!A_0.MoveToAttribute(RecordTableEnumerator.b("刾\u2040㭂", num)))
					{
						num3 = 9;
						continue;
					}
					num3 = 14;
					continue;
				case 17:
					num4 = 0;
					goto IL_0324;
				case 18:
					num3 = 4;
					continue;
				case 19:
					if (A_1 == null)
					{
						num3 = 21;
						continue;
					}
					A_0.Read();
					xlsHPageBreaksCollection = (XlsHPageBreaksCollection)A_1.HPageBreaks;
					num3 = 23;
					continue;
				case 20:
					num5 = (int)XmlConvert.ToUInt16(A_0.Value);
					goto IL_02ED;
				case 21:
					goto IL_0278;
				case 22:
					num3 = 0;
					continue;
				case 23:
					goto IL_01DA;
				case 24:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("刾\u2040ⵂ", num)))
					{
						num3 = 10;
						continue;
					}
					goto IL_01C4;
				case 25:
					goto IL_00C6;
				}
				if (A_0 == null)
				{
					num3 = 25;
					continue;
				}
				num3 = 19;
				continue;
				IL_0166:
				A_0.Skip();
				num3 = 1;
				continue;
				IL_01C4:
				xlsHPageBreaksCollection.ᜀ(xlsHPageBreak);
				num3 = 13;
				continue;
				IL_01DA:
				num3 = 6;
				continue;
				IL_02ED:
				num6 = num5;
				num3 = 16;
				continue;
				IL_0324:
				num7 = num4;
				if (true)
				{
				}
				num3 = 11;
			}
			IL_00C6:
			throw new ArgumentNullException(RecordTableEnumerator.b("䴾⑀≂⅄≆㭈", num));
			IL_0160:
			num2 = 0;
			goto IL_0299;
			IL_01FF:
			A_0.Skip();
			return;
			IL_0278:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰾⥀♂⁄㍆", num));
			IL_0299:
			int num8 = num2;
			spr\u2539.ᜀ ᜀ = new spr\u2539.ᜀ((ushort)num7, (ushort)num6, (ushort)num8);
			xlsHPageBreak = new XlsHPageBreak(A_1.AppImplementation, A_1, ᜀ);
			num3 = 24;
			goto IL_0048;
		}
		}
	}

	// Token: 0x0600504D RID: 20557 RVA: 0x00324F74 File Offset: 0x00323F74
	private void ᜀ(XmlReader A_0, XlsWorksheet A_1)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2;
			int num3;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00D7:
				num2 = XmlConvert.ToInt32(A_0.Value);
				goto IL_02A1;
			default:
				if (false)
				{
				}
				num3 = 14;
				break;
			}
			XlsVPageBreak xlsVPageBreak;
			int num6;
			int num7;
			for (;;)
			{
				IL_0048:
				int num4;
				int num5;
				XlsVPageBreaksCollection xlsVPageBreaksCollection;
				switch (num3)
				{
				case 0:
					goto IL_0160;
				case 1:
					if (!A_0.MoveToAttribute(RecordTableEnumerator.b("張尷", num)))
					{
						num3 = 12;
						continue;
					}
					num3 = 15;
					continue;
				case 2:
					num4 = 0;
					goto IL_02F5;
				case 3:
					if (!A_0.MoveToAttribute(RecordTableEnumerator.b("嬵夷䈹", num)))
					{
						num3 = 18;
						continue;
					}
					num3 = 17;
					continue;
				case 4:
					goto IL_0166;
				case 5:
					goto IL_00C6;
				case 6:
					goto IL_01DA;
				case 7:
					num3 = 1;
					continue;
				case 8:
					num5 = 0;
					goto IL_032C;
				case 9:
					goto IL_01C4;
				case 10:
					xlsVPageBreak.Type = PageBreakType.Manual;
					num3 = 9;
					continue;
				case 11:
					num4 = XmlConvert.ToInt32(A_0.Value);
					goto IL_02F5;
				case 12:
					num3 = 8;
					continue;
				case 13:
					num3 = 2;
					continue;
				case 15:
					num5 = XmlConvert.ToInt32(A_0.Value);
					goto IL_032C;
				case 16:
					goto IL_0280;
				case 17:
					goto IL_00D7;
				case 18:
					num3 = 0;
					continue;
				case 19:
					goto IL_01DA;
				case 20:
					if (A_1 == null)
					{
						num3 = 16;
						continue;
					}
					A_0.Read();
					xlsVPageBreaksCollection = (XlsVPageBreaksCollection)A_1.VPageBreaks;
					num3 = 19;
					continue;
				case 21:
					if (!A_0.MoveToAttribute(RecordTableEnumerator.b("嬵儷吹", num)))
					{
						num3 = 13;
						continue;
					}
					num3 = 11;
					continue;
				case 22:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("嬵夷吹", num)))
					{
						num3 = 10;
						continue;
					}
					goto IL_01C4;
				case 23:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num3 = 24;
						continue;
					}
					num3 = 25;
					continue;
				case 24:
					goto IL_01FF;
				case 25:
					if (A_0.LocalName == RecordTableEnumerator.b("吵䨷儹", num))
					{
						num3 = 7;
						continue;
					}
					goto IL_0166;
				}
				if (A_0 == null)
				{
					num3 = 5;
					continue;
				}
				num3 = 20;
				continue;
				IL_0166:
				A_0.Skip();
				num3 = 6;
				continue;
				IL_01C4:
				xlsVPageBreaksCollection.ᜀ(xlsVPageBreak);
				num3 = 4;
				continue;
				IL_01DA:
				num3 = 23;
				continue;
				IL_02F5:
				num6 = num4;
				num3 = 3;
				continue;
				IL_032C:
				num7 = num5;
				num3 = 21;
			}
			IL_00C6:
			throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷嬹堻嬽㈿", num));
			IL_0160:
			num2 = 0;
			goto IL_02A1;
			IL_01FF:
			if (true)
			{
			}
			A_0.Skip();
			return;
			IL_0280:
			throw new ArgumentNullException(RecordTableEnumerator.b("䔵倷弹夻䨽", num));
			IL_02A1:
			int num8 = num2;
			spr\u2583.ᜀ ᜀ = new spr\u2583.ᜀ((ushort)num7, (ushort)num6, (ushort)num8);
			xlsVPageBreak = new XlsVPageBreak(A_1.AppImplementation, A_1, ᜀ);
			num3 = 22;
			goto IL_0048;
		}
		}
	}

	// Token: 0x0600504E RID: 20558 RVA: 0x003252EC File Offset: 0x003242EC
	private void ᜂ(XmlReader A_0)
	{
		int num = 11;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				bool isEmptyElement;
				if (!isEmptyElement)
				{
					num2 = 7;
					continue;
				}
				return;
			}
			case 1:
				goto IL_00D7;
			case 2:
				goto IL_0064;
			case 3:
				goto IL_00D7;
			case 5:
				this.ᜁ(A_0);
				num2 = 12;
				continue;
			case 6:
				if (A_0.LocalName == RecordTableEnumerator.b("⑀㭂ㅄ≆㭈╊ⱌ⍎\u0350㙒㍔㉖⭘㹚㍜㱞Ѡ", num))
				{
					num2 = 5;
					continue;
				}
				goto IL_0129;
			case 7:
				num2 = 3;
				continue;
			case 8:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 11;
					continue;
				}
				goto IL_0129;
			case 9:
			{
				if (A_0.LocalName != RecordTableEnumerator.b("⑀㭂ㅄ≆㭈╊ⱌ⍎\u0350㙒㍔㉖⭘㹚㍜㱞Ѡ\u1062", num))
				{
					num2 = 15;
					continue;
				}
				bool isEmptyElement = A_0.IsEmptyElement;
				A_0.Read();
				num2 = 0;
				continue;
			}
			case 10:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 13;
					continue;
				}
				goto IL_007A;
			case 11:
				num2 = 6;
				continue;
			case 12:
				goto IL_00D7;
			case 13:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007A;
				default:
					if (false)
					{
					}
					A_0.Read();
					num2 = 14;
					continue;
				}
				break;
			case 14:
				goto IL_014F;
			case 15:
				goto IL_00D2;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 9;
			continue;
			IL_007A:
			num2 = 8;
			continue;
			IL_00D7:
			num2 = 10;
			continue;
			IL_0129:
			A_0.Read();
			num2 = 1;
		}
		IL_0064:
		throw new ArgumentNullException(RecordTableEnumerator.b("㍀♂⑄⍆ⱈ㥊", num));
		IL_00D2:
		throw new XmlException(RecordTableEnumerator.b("ᑀⵂ⁄㽆㥈⹊⹌㭎㑐㝒畔⽖㑘㝚絜⭞`Ѣ䭤", num));
		IL_014F:
		if (true)
		{
		}
	}

	// Token: 0x0600504F RID: 20559 RVA: 0x003254E8 File Offset: 0x003244E8
	private void ᜁ(XmlReader A_0)
	{
		int num = 8;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.LocalName != RecordTableEnumerator.b("嬽㠿㙁⅃㑅♇⭉⁋ᱍ㕏㑑ㅓ\u2455㵗㑙㽛㭝", num))
				{
					num2 = 1;
					continue;
				}
				num2 = 4;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006D;
				default:
					goto IL_00F7;
				}
				break;
			case 2:
				goto IL_0075;
			case 3:
				goto IL_003C;
			case 4:
				if (!A_0.MoveToAttribute(RecordTableEnumerator.b("圽\u243f", num), RecordTableEnumerator.b("嘽㐿㙁㑃籅杇敉㽋ⵍ㡏㝑㥓㝕⭗瑙㍛⹝՟ౡᱣ\u0b65ѧ౩\u036bᱭᵯ፱sյ噷ᕹ\u0e7b\u197d꽿\ued81\ue283\ue085\ue187\ue989\ue98b쪍ﾏ\uf191\ue193ﮕﶗ\uf499\ue89b놝銟銡钣邥螧\ud8a9즫슭톯욱\uddb3\ud9b5횷즹풻ힽ낿뇁", num)))
				{
					goto IL_006D;
				}
				goto IL_010C;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num2 = 0;
			continue;
			IL_006D:
			num2 = 2;
		}
		IL_003C:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
		IL_0075:
		throw new XmlException();
		IL_00F7:
		if (false)
		{
		}
		throw new XmlException(RecordTableEnumerator.b("欽⸿❁㱃㙅ⵇ⥉㡋⭍㑏牑ⱓ㭕㑗穙⡛㽝ݟ䱡", num));
		IL_010C:
		string value = A_0.Value;
		this.ᜉ.DataHolder.ᜈ(value);
	}

	// Token: 0x06005050 RID: 20560 RVA: 0x0032561C File Offset: 0x0032461C
	private void ᜀ(spr\u1B7A.CellType A_0, string A_1, XlsCellRecordCollection A_2, int A_3, int A_4, int A_5)
	{
		int num = 15;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_008B;
			case 2:
				return;
			case 3:
				num2 = 6;
				continue;
			case 4:
				switch (A_0)
				{
				case spr\u1B7A.CellType.b:
					goto IL_0046;
				case spr\u1B7A.CellType.e:
					goto IL_005B;
				case spr\u1B7A.CellType.inlineStr:
				case spr\u1B7A.CellType.s:
					goto IL_00A0;
				case spr\u1B7A.CellType.n:
					goto IL_008D;
				case spr\u1B7A.CellType.str:
					goto IL_0141;
				default:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005B;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				}
				break;
			case 5:
				if (A_2 == null)
				{
					num2 = 7;
					continue;
				}
				if (true)
				{
				}
				num2 = 4;
				continue;
			case 6:
				if (A_1.Length == 0)
				{
					num2 = 1;
					continue;
				}
				num2 = 5;
				continue;
			case 7:
				goto IL_00E0;
			}
			if (A_1 == null)
			{
				return;
			}
			num2 = 3;
		}
		IL_0046:
		A_2.SetBooleanValue(A_3, A_4, XmlConvert.ToBoolean(A_1), A_5);
		return;
		IL_005B:
		A_2.SetErrorValue(A_3, A_4, A_1, A_5);
		return;
		IL_008B:
		return;
		IL_008D:
		A_2.SetNumberValue(A_3, A_4, XmlConvert.ToDouble(A_1), A_5);
		return;
		IL_00A0:
		A_2.SetSingleStringValue(A_3, A_4, A_5, XmlConvert.ToInt32(A_1));
		return;
		IL_00E0:
		throw new ArgumentNullException(RecordTableEnumerator.b("♄≆╈❊㹌", num));
		IL_0141:
		A_2.ᜀ(A_3, A_4, A_5, A_1);
	}

	// Token: 0x06005051 RID: 20561 RVA: 0x00325778 File Offset: 0x00324778
	private void ᜀ(IInternalWorksheet A_0, spr\u1B7A.CellType A_1, string A_2, int A_3, int A_4)
	{
		int num = 17;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00D0;
			case 2:
				switch (A_1)
				{
				case spr\u1B7A.CellType.b:
					goto IL_0062;
				case spr\u1B7A.CellType.e:
					goto IL_0056;
				case spr\u1B7A.CellType.inlineStr:
				case spr\u1B7A.CellType.s:
					return;
				case spr\u1B7A.CellType.n:
					goto IL_00E6;
				case spr\u1B7A.CellType.str:
					A_0.SetFormulaStringValue(A_3, A_4, A_2);
					num2 = 0;
					continue;
				default:
					num2 = 3;
					continue;
				}
				break;
			case 3:
				return;
			case 4:
				goto IL_0054;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
				if (false)
				{
				}
				if (A_2 == null)
				{
					num2 = 4;
				}
				else
				{
					if (true)
					{
					}
					num2 = 2;
				}
				break;
			}
		}
		IL_0054:
		throw new NullReferenceException(RecordTableEnumerator.b("㑆㵈㥊ᭌ⹎㵐♒ご", num));
		IL_0056:
		A_0.SetFormulaErrorValue(A_3, A_4, A_2);
		return;
		IL_0062:
		A_0.SetFormulaBoolValue(A_3, A_4, XmlConvert.ToBoolean(A_2));
		return;
		IL_00D0:
		return;
		IL_00E6:
		A_0.SetFormulaNumberValue(A_3, A_4, XmlConvert.ToDouble(A_2));
	}

	// Token: 0x06005052 RID: 20562 RVA: 0x00325880 File Offset: 0x00324880
	private void ᜀ(XlsWorksheet A_0, string A_1, string A_2, int A_3)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			spr\u225F spr_u225F;
			for (;;)
			{
				switch (num2)
				{
				case 1:
				{
					string text;
					spr_u225F.ᜂ(Convert.ToInt32(text) - 1);
					string text2;
					spr_u225F.ᜃ(sprṔ.ᜀ(text2) - 1);
					string text3;
					spr_u225F.ᜀ(Convert.ToInt32(text3) - 1);
					string text4;
					spr_u225F.ᜁ(sprṔ.ᜀ(text4) - 1);
					num2 = 8;
					continue;
				}
				case 2:
					goto IL_01EB;
				case 3:
					goto IL_016D;
				case 4:
					goto IL_0060;
				case 5:
				{
					if (A_2 == null)
					{
						num2 = 2;
						continue;
					}
					spr_u225F = (spr\u225F)spr\u175E.ᜀ(TBIFFRecord.Array);
					A_1 = UtilityMethods.ᜀ(A_1);
					spr_u225F.ᜀ(this.ᜊ.ᜀ(A_1, A_0, null));
					string text = null;
					string text2 = null;
					string text3 = null;
					string text4 = null;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D9;
					default:
						if (false)
						{
						}
						num2 = 7;
						continue;
					}
					break;
				}
				case 6:
					goto IL_0124;
				case 7:
				{
					string text;
					string text2;
					string text3;
					string text4;
					if (this.ᜊ.ᜀ(A_2, false, out text, out text2, out text3, out text4))
					{
						goto IL_00D9;
					}
					int num3 = 0;
					int num4 = 0;
					sprṔ.ᜀ(A_2, out num3, out num4);
					spr_u225F.ᜂ(num3 - 1);
					spr_u225F.ᜃ(num4 - 1);
					spr_u225F.ᜀ(num3 - 1);
					spr_u225F.ᜁ(num4 - 1);
					num2 = 3;
					continue;
				}
				case 8:
					goto IL_01CB;
				case 9:
					if (true)
					{
					}
					if (A_1 == null)
					{
						num2 = 6;
						continue;
					}
					num2 = 5;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 9;
				continue;
				IL_00D9:
				num2 = 1;
			}
			IL_0060:
			throw new ArgumentNullException(RecordTableEnumerator.b("㭇≉⥋⭍\u244f", num));
			IL_0124:
			throw new ArgumentNullException(RecordTableEnumerator.b("㭇㹉㹋ࡍ㽏⁑㥓⍕㑗㭙ཛ⩝\u125fୡ\u0a63ť", num));
			IL_016D:
			IL_01CB:
			goto IL_020E;
			IL_01EB:
			throw new ArgumentNullException(RecordTableEnumerator.b("㭇㹉㹋\u0d4d㕏㹑㡓ѕ㥗㑙㭛㭝", num));
			IL_020E:
			XlsRange xlsRange = (XlsRange)A_0.AllocatedRange[A_2];
			xlsRange.ᜀ(spr_u225F, A_3);
			return;
		}
		}
	}

	// Token: 0x06005053 RID: 20563 RVA: 0x00325AB8 File Offset: 0x00324AB8
	private void ᜀ(XlsWorksheet A_0, string A_1, string A_2, uint A_3, int A_4, int A_5, int A_6, bool A_7)
	{
		switch (0)
		{
		default:
		{
			XlsCellRecordCollection cellRecords;
			for (;;)
			{
				cellRecords = A_0.CellRecords;
				int num = 7;
				for (;;)
				{
					string text;
					string text2;
					string text3;
					string text4;
					switch (num)
					{
					case 0:
					{
						bool flag;
						if (flag = FormulaUtil.IsCell(A_2, false, out text, out text2))
						{
							num = 10;
							continue;
						}
						goto IL_0068;
					}
					case 1:
						goto IL_0068;
					case 2:
						goto IL_0183;
					case 3:
						if (A_1 != null)
						{
							num = 6;
							continue;
						}
						goto IL_01FA;
					case 4:
					{
						int num2 = Convert.ToInt32(text);
						int num3 = sprṔ.ᜀ(text2);
						spr\u1DE2 spr_u1DE;
						spr_u1DE.ᜂ(num2);
						spr_u1DE.ᜃ(num3);
						spr_u1DE.ᜀ(Convert.ToInt32(text3));
						spr_u1DE.ᜁ(sprṔ.ᜀ(text4));
						A_1 = UtilityMethods.ᜀ(A_1);
						spr_u1DE.ᜀ(this.ᜊ.ᜀ(A_1, A_4, A_5, A_0));
						sprủ sprủ = cellRecords.Table;
						int count = sprủ.ᜅ().Count;
						sprủ.ᜀ(0, (int)A_3, spr_u1DE);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01E4;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					}
					case 5:
					{
						bool flag;
						if (!(flag = this.ᜊ.ᜀ(A_2, false, out text, out text2, out text3, out text4)))
						{
							if (true)
							{
							}
							num = 11;
							continue;
						}
						goto IL_0068;
					}
					case 6:
					{
						text = null;
						text2 = null;
						text3 = null;
						text4 = null;
						spr\u1DE2 spr_u1DE = (spr\u1DE2)spr\u175E.ᜀ(TBIFFRecord.SharedFormula2);
						bool flag = false;
						num = 5;
						continue;
					}
					case 7:
						if (A_2 != null)
						{
							num = 9;
							continue;
						}
						goto IL_01FA;
					case 8:
					{
						bool flag;
						if (flag)
						{
							num = 4;
							continue;
						}
						goto IL_01FA;
					}
					case 9:
						num = 3;
						continue;
					case 10:
						goto IL_01E4;
					case 11:
						num = 0;
						continue;
					}
					break;
					IL_0068:
					num = 8;
					continue;
					IL_01E4:
					text3 = text;
					text4 = text2;
					num = 1;
				}
			}
			IL_0183:
			IL_01FA:
			spr᱒ spr᱒ = (spr᱒)spr\u175E.ᜀ(TBIFFRecord.Formula);
			spr\u1DE2 spr_u1DE2 = cellRecords.Table.ᜅ()[(long)A_3];
			spr᱒.ᜁ(FormulaUtil.ᜀ(spr_u1DE2, A_0.ParentWorkbook, A_4 - 1, A_5 - 1));
			spr᱒.ᜇ(A_4 - 1);
			spr᱒.ᜆ(A_5 - 1);
			spr᱒.ᜁ((ushort)A_6);
			spr᱒.ᜃ(A_7);
			cellRecords.ᜁ(A_4, A_5, spr᱒);
			return;
		}
		}
	}

	// Token: 0x06005054 RID: 20564 RVA: 0x00325D34 File Offset: 0x00324D34
	private CellDataType ᜆ(string A_0)
	{
		int num = 0;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00B3;
			case 1:
				goto IL_00FB;
			case 3:
				goto IL_015A;
			case 4:
				num2 = 6;
				continue;
			case 5:
			{
				int num3;
				if (spr\u22D2.ឈ.TryGetValue(A_0, out num3))
				{
					num2 = 4;
					continue;
				}
				goto IL_0267;
			}
			case 6:
			{
				int num3;
				switch (num3)
				{
				case 0:
					return CellDataType.Formula;
				case 1:
					return CellDataType.Date;
				case 2:
					return CellDataType.Decimal;
				case 3:
					return CellDataType.User;
				case 4:
					return CellDataType.Any;
				case 5:
					return CellDataType.TextLength;
				case 6:
					return CellDataType.Time;
				case 7:
					goto IL_009E;
				default:
					num2 = 13;
					continue;
				}
				break;
			}
			case 7:
				if (A_0 == null)
				{
					goto IL_0267;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006D;
				default:
					if (false)
					{
					}
					num2 = 11;
					continue;
				}
				break;
			case 8:
				if (A_0 == string.Empty)
				{
					num2 = 3;
					continue;
				}
				num2 = 7;
				continue;
			case 9:
				spr\u22D2.ឈ = new Dictionary<string, int>(8)
				{
					{
						RecordTableEnumerator.b("唵䴷䤹䠻儽ⴿ", num),
						0
					},
					{
						RecordTableEnumerator.b("刵夷丹夻", num),
						1
					},
					{
						RecordTableEnumerator.b("刵崷夹唻匽ℿ⹁", num),
						2
					},
					{
						RecordTableEnumerator.b("娵儷䤹䠻", num),
						3
					},
					{
						RecordTableEnumerator.b("堵圷吹夻", num),
						4
					},
					{
						RecordTableEnumerator.b("䈵崷䈹䠻爽┿ⱁ⍃㉅⁇", num),
						5
					},
					{
						RecordTableEnumerator.b("䈵儷圹夻", num),
						6
					},
					{
						RecordTableEnumerator.b("䄵倷唹倻嬽", num),
						7
					}
				};
				num2 = 1;
				continue;
			case 10:
				goto IL_006D;
			case 11:
				num2 = 10;
				continue;
			case 12:
				num2 = 8;
				continue;
			case 13:
				num2 = 0;
				continue;
			}
			if (A_0 != null)
			{
				num2 = 12;
				continue;
			}
			goto IL_0088;
			IL_006D:
			if (spr\u22D2.ឈ == null)
			{
				num2 = 9;
				continue;
			}
			IL_00FB:
			num2 = 5;
		}
		return CellDataType.User;
		IL_0088:
		throw new ArgumentNullException(RecordTableEnumerator.b("䔵䰷䠹礻䰽㈿ⵁ㙃ᕅ㱇㍉⁋⭍", num));
		IL_009E:
		if (true)
		{
		}
		return CellDataType.Integer;
		IL_00B3:
		goto IL_0267;
		IL_015A:
		goto IL_0088;
		IL_0267:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("刵夷丹崻栽ℿ⹁ⵃ≅⥇㹉╋⅍㹏\u0651ⵓ♕㵗", num));
	}

	// Token: 0x06005055 RID: 20565 RVA: 0x00325FBC File Offset: 0x00324FBC
	private AlertStyleType ᜅ(string A_0)
	{
		int num = 5;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00EB;
			case 1:
				num2 = 5;
				continue;
			case 2:
				if (true)
				{
				}
				num2 = 10;
				continue;
			case 3:
				num2 = 8;
				continue;
			case 5:
				if (!(A_0 == RecordTableEnumerator.b("刺匼夾⹀ㅂ⡄♆㵈≊≌ⅎ", num)))
				{
					num2 = 7;
					continue;
				}
				return AlertStyleType.Info;
			case 6:
				if (A_0 != null)
				{
					goto IL_0140;
				}
				goto IL_0181;
			case 7:
				num2 = 12;
				continue;
			case 8:
				if (!(A_0 == RecordTableEnumerator.b("䰺尼䴾⽀⩂⭄⁆", num)))
				{
					num2 = 9;
					continue;
				}
				return AlertStyleType.Warning;
			case 9:
				num2 = 11;
				continue;
			case 10:
				if (A_0 == string.Empty)
				{
					num2 = 0;
					continue;
				}
				num2 = 6;
				continue;
			case 11:
				goto IL_00F8;
			case 12:
				if (!(A_0 == RecordTableEnumerator.b("䠺䤼倾ㅀ", num)))
				{
					num2 = 3;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0140;
				default:
					goto IL_00B6;
				}
				break;
			}
			if (A_0 != null)
			{
				num2 = 2;
				continue;
			}
			goto IL_008C;
			IL_0140:
			num2 = 1;
		}
		return AlertStyleType.Info;
		IL_008C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠺䤼䴾рㅂ㝄⡆㭈ᡊ㥌㙎㵐㙒", num));
		IL_00B6:
		if (false)
		{
		}
		return AlertStyleType.Stop;
		IL_00EB:
		goto IL_008C;
		IL_00F8:
		IL_0181:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䠺䤼䴾рㅂ㝄⡆㭈ᡊ㥌㙎㵐㙒", num));
	}

	// Token: 0x06005056 RID: 20566 RVA: 0x00326160 File Offset: 0x00325160
	private ValidationComparisonOperator ᜄ(string A_0)
	{
		int num = 2;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				int num3;
				if (spr\u22D2.ញ.TryGetValue(A_0, out num3))
				{
					num2 = 12;
					continue;
				}
				goto IL_0264;
			}
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_021C;
				default:
					if (false)
					{
					}
					num2 = 9;
					continue;
				}
				break;
			case 2:
				goto IL_0157;
			case 3:
				num2 = 13;
				continue;
			case 4:
				spr\u22D2.ញ = new Dictionary<string, int>(8)
				{
					{
						RecordTableEnumerator.b("娷弹䠻䤽┿❁⩃", num),
						0
					},
					{
						RecordTableEnumerator.b("崷䬹䤻弽ⰿ", num),
						1
					},
					{
						RecordTableEnumerator.b("強䠹夻弽㐿❁㙃ቅ⁇⭉≋", num),
						2
					},
					{
						RecordTableEnumerator.b("強䠹夻弽㐿❁㙃ቅ⁇⭉≋ō≏ᝑ╓⍕㥗㙙", num),
						3
					},
					{
						RecordTableEnumerator.b("吷弹伻䴽ᐿ⩁╃⡅", num),
						4
					},
					{
						RecordTableEnumerator.b("吷弹伻䴽ᐿ⩁╃⡅\u0747㡉\u094b㽍╏㍑㡓", num),
						5
					},
					{
						RecordTableEnumerator.b("嘷唹䠻簽┿㙁㍃⍅ⵇ⑉", num),
						6
					},
					{
						RecordTableEnumerator.b("嘷唹䠻笽ㄿ㝁╃⩅", num),
						7
					}
				};
				num2 = 8;
				continue;
			case 5:
				if (A_0 != null)
				{
					num2 = 1;
					continue;
				}
				goto IL_0264;
			case 7:
				num2 = 10;
				continue;
			case 8:
				goto IL_021C;
			case 9:
				if (spr\u22D2.ញ == null)
				{
					num2 = 4;
					continue;
				}
				goto IL_0105;
			case 10:
				if (A_0 == string.Empty)
				{
					num2 = 2;
					continue;
				}
				num2 = 5;
				continue;
			case 11:
			{
				int num3;
				switch (num3)
				{
				case 0:
					return ValidationComparisonOperator.Between;
				case 1:
					return ValidationComparisonOperator.Equal;
				case 2:
					return ValidationComparisonOperator.Greater;
				case 3:
					return ValidationComparisonOperator.GreaterOrEqual;
				case 4:
					return ValidationComparisonOperator.Less;
				case 5:
					return ValidationComparisonOperator.LessOrEqual;
				case 6:
					return ValidationComparisonOperator.NotBetween;
				case 7:
					return ValidationComparisonOperator.NotEqual;
				default:
					num2 = 3;
					continue;
				}
				break;
			}
			case 12:
				num2 = 11;
				continue;
			case 13:
				goto IL_00D1;
			}
			if (A_0 != null)
			{
				num2 = 7;
				continue;
			}
			goto IL_00AE;
			IL_0105:
			num2 = 0;
			continue;
			IL_021C:
			goto IL_0105;
		}
		return ValidationComparisonOperator.GreaterOrEqual;
		IL_00AE:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬷丹主焽〿❁㙃❅㱇╉㹋", num));
		IL_00D1:
		if (true)
		{
		}
		goto IL_0264;
		IL_0157:
		goto IL_00AE;
		IL_0264:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䬷丹主焽〿❁㙃❅㱇╉㹋", num));
	}

	// Token: 0x06005057 RID: 20567 RVA: 0x003263E4 File Offset: 0x003253E4
	private TAddr[] ᜃ(string A_0)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 6;
			List<TAddr> list;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00DB;
				case 1:
				{
					int num3;
					string[] array;
					if (num3 >= array.Length)
					{
						num2 = 3;
						continue;
					}
					string text = array[num3];
					list.Add(this.ᜂ(text));
					num3++;
					num2 = 0;
					continue;
				}
				case 2:
					goto IL_0100;
				case 3:
					goto IL_00FE;
				case 4:
				{
					if (A_0 == string.Empty)
					{
						num2 = 2;
						continue;
					}
					string[] array2 = A_0.Split(new char[] { ' ' });
					list = new List<TAddr>();
					string[] array = array2;
					int num3 = 0;
					num2 = 5;
					continue;
				}
				case 5:
					if (true)
					{
					}
					goto IL_00DB;
				case 7:
					num2 = 4;
					continue;
				}
				goto IL_0049;
				IL_004F:
				num2 = 7;
				continue;
				IL_0049:
				if (A_0 != null)
				{
					goto IL_004F;
				}
				goto IL_0100;
				IL_00DB:
				num2 = 1;
				continue;
				IL_0100:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004F;
				default:
					goto IL_0116;
				}
			}
			IL_00FE:
			return list.ToArray();
			IL_0116:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㝃㉅㩇ᡉⵋ⁍㝏㝑", num));
		}
		}
	}

	// Token: 0x06005058 RID: 20568 RVA: 0x00326534 File Offset: 0x00325534
	private TAddr ᜂ(string A_0)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			TAddr taddr;
			for (;;)
			{
				string empty;
				string empty2;
				string empty3;
				string empty4;
				switch (num2)
				{
				case 0:
					if (A_0 == string.Empty)
					{
						num2 = 7;
						continue;
					}
					goto IL_00BE;
				case 1:
					return taddr;
				case 2:
					if (FormulaUtil.IsCell(A_0, false, out empty, out empty2))
					{
						num2 = 3;
						continue;
					}
					num2 = 4;
					continue;
				case 3:
				{
					int num3 = Convert.ToInt32(empty) - 1;
					int num4 = sprṔ.ᜀ(empty2);
					taddr = new TAddr(num3, num4, num3, num4);
					num2 = 1;
					continue;
				}
				case 4:
					if (this.ᜊ.ᜀ(A_0, false, out empty, out empty2, out empty3, out empty4))
					{
						num2 = 6;
						continue;
					}
					return taddr;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BE;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 6:
				{
					int num5 = Convert.ToInt32(empty) - 1;
					int num6 = sprṔ.ᜀ(empty2) - 1;
					int num7 = Convert.ToInt32(empty3) - 1;
					int num8 = sprṔ.ᜀ(empty4) - 1;
					taddr = new TAddr(num5, num6, num7, num8);
					num2 = 9;
					continue;
				}
				case 7:
					goto IL_012D;
				case 8:
					if (true)
					{
					}
					num2 = 0;
					continue;
				case 9:
					goto IL_0172;
				}
				if (A_0 != null)
				{
					num2 = 8;
					continue;
				}
				break;
				IL_00BE:
				empty = string.Empty;
				empty2 = string.Empty;
				empty3 = string.Empty;
				empty4 = string.Empty;
				taddr = default(TAddr);
				num2 = 2;
			}
			IL_012D:
			goto IL_0174;
			IL_0172:
			return taddr;
			IL_0174:
			throw new ArgumentNullException(RecordTableEnumerator.b("伻䨽㈿၁╃⡅⽇⽉", num));
		}
		}
	}

	// Token: 0x06005059 RID: 20569 RVA: 0x003266FC File Offset: 0x003256FC
	private FilterConditionType ᜁ(string A_0)
	{
		int num = 16;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0157;
			case 1:
				spr\u22D2.ដ = new Dictionary<string, int>(6)
				{
					{
						RecordTableEnumerator.b("⍅㥇㽉ⵋ≍", num),
						0
					},
					{
						RecordTableEnumerator.b("ⅅ㩇⽉ⵋ㩍㕏⁑S㹕㥗㑙", num),
						1
					},
					{
						RecordTableEnumerator.b("ⅅ㩇⽉ⵋ㩍㕏⁑S㹕㥗㑙\u135bⱝ╟፡ᅣݥѧ", num),
						2
					},
					{
						RecordTableEnumerator.b("⩅ⵇ㥉㽋ᩍ㡏㍑㩓", num),
						3
					},
					{
						RecordTableEnumerator.b("⩅ⵇ㥉㽋ᩍ㡏㍑㩓ᥕ⩗Ὑⵛ⭝ş\u0e61", num),
						4
					},
					{
						RecordTableEnumerator.b("⡅❇㹉\u094b㽍╏㍑㡓", num),
						5
					}
				};
				num2 = 0;
				continue;
			case 2:
			{
				int num3;
				if (spr\u22D2.ដ.TryGetValue(A_0, out num3))
				{
					num2 = 6;
					continue;
				}
				goto IL_01B8;
			}
			case 3:
				num2 = 9;
				continue;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_012D;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 5:
			{
				int num3;
				switch (num3)
				{
				case 0:
					goto IL_007E;
				case 1:
					return FilterConditionType.Greater;
				case 2:
					return FilterConditionType.GreaterOrEqual;
				case 3:
					return FilterConditionType.Less;
				case 4:
					return FilterConditionType.LessOrEqual;
				case 5:
					return FilterConditionType.NotEqual;
				default:
					num2 = 8;
					continue;
				}
				break;
			}
			case 6:
				num2 = 5;
				continue;
			case 7:
				goto IL_0155;
			case 8:
				num2 = 7;
				continue;
			case 9:
				goto IL_012D;
			}
			if (A_0 != null)
			{
				num2 = 3;
				continue;
			}
			goto IL_01B8;
			IL_012D:
			if (spr\u22D2.ដ == null)
			{
				num2 = 1;
				continue;
			}
			IL_0157:
			num2 = 2;
		}
		return FilterConditionType.GreaterOrEqual;
		IL_007E:
		if (true)
		{
		}
		return FilterConditionType.Equal;
		IL_0155:
		IL_01B8:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㕅㱇㡉ཋ⅍㹏㙑㵓≕ㅗ㕙㉛", num));
	}

	// Token: 0x0600505A RID: 20570 RVA: 0x003268D4 File Offset: 0x003258D4
	private ConditionalFormatType ᜁ(string A_0, out bool A_1)
	{
		int num = 17;
		for (;;)
		{
			A_1 = true;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0 != null)
					{
						num2 = 12;
						continue;
					}
					goto IL_0196;
				case 1:
					num2 = 5;
					continue;
				case 2:
					if (!(A_0 == RecordTableEnumerator.b("⑆♈❊≌㵎ɐげ㑔㭖㱘", num)))
					{
						num2 = 9;
						continue;
					}
					goto IL_00D1;
				case 3:
					if (!(A_0 == RecordTableEnumerator.b("≆ㅈ㭊㽌⩎≐⁒㱔㡖㝘", num)))
					{
						num2 = 1;
						continue;
					}
					return ConditionalFormatType.Formula;
				case 4:
					goto IL_00CD;
				case 5:
					if (!(A_0 == RecordTableEnumerator.b("⍆⡈㽊ⱌൎぐ⅒", num)))
					{
						num2 = 7;
						continue;
					}
					return ConditionalFormatType.DataBar;
				case 6:
					if (!(A_0 == RecordTableEnumerator.b("⑆ⱈ❊⅌\u064e≐", num)))
					{
						num2 = 4;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00CD;
					default:
						goto IL_015A;
					}
					break;
				case 7:
					num2 = 11;
					continue;
				case 8:
					num2 = 2;
					continue;
				case 9:
					num2 = 10;
					continue;
				case 10:
					goto IL_006C;
				case 11:
					if (!(A_0 == RecordTableEnumerator.b("⹆⩈⑊⍌ᱎ㑐❒", num)))
					{
						num2 = 8;
						continue;
					}
					return ConditionalFormatType.IconSet;
				case 12:
					num2 = 6;
					continue;
				}
				break;
				IL_00CD:
				num2 = 3;
			}
		}
		return ConditionalFormatType.Formula;
		IL_006C:
		goto IL_0196;
		IL_00D1:
		if (true)
		{
		}
		return ConditionalFormatType.ColorScale;
		IL_015A:
		if (false)
		{
		}
		return ConditionalFormatType.CellValue;
		IL_0196:
		A_1 = false;
		return ConditionalFormatType.CellValue;
	}

	// Token: 0x0600505B RID: 20571 RVA: 0x00326A7C File Offset: 0x00325A7C
	private ComparisonOperatorType ᜀ(string A_0, out bool A_1)
	{
		int num = 11;
		for (;;)
		{
			A_1 = true;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					int num3;
					if (spr\u22D2.ឋ.TryGetValue(A_0, out num3))
					{
						num2 = 7;
						continue;
					}
					goto IL_0266;
				}
				case 1:
					if (A_0 != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_0266;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01AF;
					default:
						if (false)
						{
						}
						if (spr\u22D2.ឋ == null)
						{
							num2 = 8;
							continue;
						}
						goto IL_0065;
					}
					break;
				case 3:
					goto IL_0065;
				case 4:
					num2 = 9;
					continue;
				case 5:
				{
					int num3;
					switch (num3)
					{
					case 0:
						return ComparisonOperatorType.Between;
					case 1:
						return ComparisonOperatorType.Equal;
					case 2:
						return ComparisonOperatorType.Greater;
					case 3:
						return ComparisonOperatorType.GreaterOrEqual;
					case 4:
						return ComparisonOperatorType.Less;
					case 5:
						goto IL_0059;
					case 6:
						return ComparisonOperatorType.None;
					case 7:
						return ComparisonOperatorType.NotBetween;
					case 8:
						return ComparisonOperatorType.NotEqual;
					case 9:
					case 10:
					case 11:
						goto IL_01AF;
					default:
						num2 = 4;
						continue;
					}
					break;
				}
				case 6:
					num2 = 2;
					continue;
				case 7:
					num2 = 5;
					continue;
				case 8:
					spr\u22D2.ឋ = new Dictionary<string, int>(12)
					{
						{
							RecordTableEnumerator.b("⍀♂ㅄうⱈ⹊⍌", num),
							0
						},
						{
							RecordTableEnumerator.b("⑀㉂い♆╈", num),
							1
						},
						{
							RecordTableEnumerator.b("♀ㅂ⁄♆㵈⹊㽌᭎㥐㉒㭔", num),
							2
						},
						{
							RecordTableEnumerator.b("♀ㅂ⁄♆㵈⹊㽌᭎㥐㉒㭔ᡖ⭘Ṛⱜ⩞`ར", num),
							3
						},
						{
							RecordTableEnumerator.b("ⵀ♂㙄㑆ᵈ⍊ⱌⅎ", num),
							4
						},
						{
							RecordTableEnumerator.b("ⵀ♂㙄㑆ᵈ⍊ⱌⅎṐ⅒ၔ♖ⱘ㩚ㅜ", num),
							5
						},
						{
							RecordTableEnumerator.b("⽀ⱂㅄц♈╊㥌⹎㡐㵒♔", num),
							6
						},
						{
							RecordTableEnumerator.b("⽀ⱂㅄՆⱈ㽊㩌⩎㑐㵒", num),
							7
						},
						{
							RecordTableEnumerator.b("⽀ⱂㅄɆ㡈㹊ⱌ⍎", num),
							8
						},
						{
							RecordTableEnumerator.b("⍀♂≄⹆❈㡊ᩌ♎═㭒", num),
							9
						},
						{
							RecordTableEnumerator.b("≀ⱂ⭄㍆⡈≊⍌㱎Ր㙒ⵔ⍖", num),
							10
						},
						{
							RecordTableEnumerator.b("⑀ⵂ⅄㑆Ṉ≊㥌❎", num),
							11
						}
					};
					num2 = 3;
					continue;
				case 9:
					goto IL_021D;
				}
				break;
				IL_0065:
				num2 = 0;
			}
		}
		IL_0059:
		if (true)
		{
		}
		return ComparisonOperatorType.LessOrEqual;
		IL_01AF:
		A_1 = false;
		return ComparisonOperatorType.Between;
		IL_021D:
		IL_0266:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㉀㝂㝄ࡆ㥈⹊㽌⹎═㱒❔", num));
	}

	// Token: 0x0600505C RID: 20572 RVA: 0x00326D04 File Offset: 0x00325D04
	private string ᜀ(XmlReader A_0)
	{
		int num = 3;
		string text;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00B6;
			case 1:
				goto IL_0038;
			case 2:
				goto IL_004F;
			case 4:
				text = A_0.Value;
				A_0.Skip();
				num = 2;
				continue;
			case 5:
				if (A_0.NodeType != XmlNodeType.EndElement)
				{
					num = 4;
					continue;
				}
				text = string.Empty;
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004F;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				break;
			}
			if (A_0.IsEmptyElement)
			{
				num = 1;
			}
			else
			{
				A_0.Read();
				num = 5;
			}
		}
		IL_0038:
		A_0.Read();
		return string.Empty;
		IL_004F:
		IL_00B6:
		A_0.Skip();
		return text;
	}

	// Token: 0x0600505D RID: 20573 RVA: 0x00326DDC File Offset: 0x00325DDC
	internal Color ᜁ(Color A_0, double A_1)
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
		byte b = (byte)((double)A_0.A * A_1);
		byte b2 = (byte)((double)A_0.R * A_1);
		byte b3 = (byte)((double)A_0.G * A_1);
		byte b4 = (byte)((double)A_0.B * A_1);
		return Color.FromArgb((int)b, (int)b2, (int)b3, (int)b4);
	}

	// Token: 0x0600505E RID: 20574 RVA: 0x00326E50 File Offset: 0x00325E50
	private string ᜀ(string A_0)
	{
		int num = 6;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		A_0 = A_0.Replace(RecordTableEnumerator.b("挻䘽瀿牁瑃❅ᝇ", num), RecordTableEnumerator.b("㘻", num));
		A_0 = A_0.Replace(RecordTableEnumerator.b("挻䘽瀿牁瑃≅ᝇ", num), RecordTableEnumerator.b("ㄻ", num));
		A_0 = A_0.Replace(RecordTableEnumerator.b("挻䘽瀿牁瑃罅ᝇ", num), RecordTableEnumerator.b("㔻", num));
		A_0 = A_0.Replace(RecordTableEnumerator.b("挻䘽瀿牁瑃繅ᝇ", num), RecordTableEnumerator.b("㐻", num));
		A_0 = A_0.Replace(RecordTableEnumerator.b("挻䘽瀿牁瑃癅ᝇ", num), RecordTableEnumerator.b("㰻", num));
		return A_0;
	}

	// Token: 0x0600505F RID: 20575 RVA: 0x00326F4C File Offset: 0x00325F4C
	public static void ᜀ(XlsFill A_0, spr\u192F A_1)
	{
		while (A_0.FillType == ShapeFillType.Gradient)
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
				if (true)
				{
				}
				A_1.ᜀ(new XlsShapeFill(A_1.AppImplementation, A_1, ShapeFillType.Gradient));
				IGradient gradient = A_1.ᝐ();
				gradient.GradientStyle = A_0.GradientStyle;
				gradient.GradientVariant = A_0.GradientVariant;
				gradient.BackColorObject.ᜀ(A_0.PatternColorObject, true);
				gradient.ForeColorObject.ᜀ(A_0.OColor, true);
				A_1.ᜑ().ᜌ(4000);
				return;
			}
			}
		}
		A_1.ᜍ(true);
		A_1.ᝄ().ᜀ(A_0.OColor, true);
		A_1.\u1754().ᜀ(A_0.PatternColorObject, true);
		A_1.ᜀ(A_0.Pattern);
	}

	// Token: 0x040023FC RID: 9212
	internal const byte ᜀ = 255;

	// Token: 0x040023FD RID: 9213
	private const byte ᜁ = 255;

	// Token: 0x040023FE RID: 9214
	private const double ᜂ = 170.0;

	// Token: 0x040023FF RID: 9215
	public const int ᜃ = 4;

	// Token: 0x04002400 RID: 9216
	private const string ᜄ = "_x000d_";

	// Token: 0x04002401 RID: 9217
	private const string ᜅ = "_x000a_";

	// Token: 0x04002402 RID: 9218
	private const string ᜆ = "_x0000_";

	// Token: 0x04002403 RID: 9219
	private const string ᜇ = "_x0008_";

	// Token: 0x04002404 RID: 9220
	private const string ᜈ = "_x0009_";

	// Token: 0x04002405 RID: 9221
	private XlsWorkbook ᜉ;

	// Token: 0x04002406 RID: 9222
	private FormulaUtil ᜊ;

	// Token: 0x04002407 RID: 9223
	private Dictionary<int, ShapeParser> ᜋ;

	// Token: 0x04002408 RID: 9224
	private List<Color> ᜌ;

	// Token: 0x04002409 RID: 9225
	private Dictionary<string, Color> ᜍ;

	// Token: 0x0400240A RID: 9226
	private int? ᜎ;

	// Token: 0x0400240B RID: 9227
	private Dictionary<string, XlsFont> ᜏ;

	// Token: 0x0400240C RID: 9228
	private Dictionary<string, XlsFont> ᜐ;

	// Token: 0x0400240D RID: 9229
	private bool ᜑ;

	// Token: 0x0400240E RID: 9230
	private XlsWorksheet \u1712;

	// Token: 0x02000521 RID: 1313
	// (Invoke) Token: 0x06005061 RID: 20577
	private delegate SheetProtectionType ᜀ(XmlReader A_0, string A_1, SheetProtectionType A_2, bool A_3, SheetProtectionType A_4);
}
