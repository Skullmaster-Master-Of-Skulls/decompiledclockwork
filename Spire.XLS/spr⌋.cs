using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Parser.Biff_Records.Formula;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlReaders.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x0200043D RID: 1085
internal class spr\u230B : ShapeParser
{
	// Token: 0x06004146 RID: 16710 RVA: 0x0024868C File Offset: 0x0024768C
	public virtual XlsShape ᜀ(XmlReader A_0, ShapeCollectionBase A_1)
	{
		int num = 5;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				goto IL_00A1;
			case 2:
				goto IL_008B;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0052;
				}
				break;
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
				num2 = 1;
			}
		}
		IL_0052:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠺唼帾ㅀ♂㙄", num));
		IL_00A1:
		A_0.Skip();
		return A_1.AppImplementation.ᜊ(A_1);
	}

	// Token: 0x06004147 RID: 16711 RVA: 0x00248750 File Offset: 0x00247750
	public virtual bool ᜀ(XmlReader A_0, XlsShape A_1, RelationsCollection A_2, string A_3)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 23;
			for (;;)
			{
				bool flag;
				XlsComboBoxShape xlsComboBoxShape;
				switch (num2)
				{
				case 0:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 3;
						continue;
					}
					A_0.Skip();
					num2 = 17;
					continue;
				case 1:
					return flag;
				case 2:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num2 = 16;
						continue;
					}
					goto IL_01C3;
				case 3:
					num2 = 6;
					continue;
				case 4:
					goto IL_01C3;
				case 5:
					goto IL_0234;
				case 6:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 18;
						continue;
					}
					goto IL_00A5;
				}
				case 7:
					if (!flag)
					{
						num2 = 4;
						continue;
					}
					num2 = 0;
					continue;
				case 8:
					goto IL_00A0;
				case 9:
					goto IL_01AA;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01E8;
					default:
						if (false)
						{
						}
						if (A_0.MoveToAttribute(RecordTableEnumerator.b("䐶䴸䈺儼娾", num)))
						{
							num2 = 22;
							continue;
						}
						goto IL_0276;
					}
					break;
				case 11:
					if (flag)
					{
						num2 = 15;
						continue;
					}
					return flag;
				case 12:
					goto IL_0234;
				case 13:
					goto IL_0234;
				case 14:
					A_0.Read();
					flag = true;
					num2 = 13;
					continue;
				case 15:
					goto IL_01E8;
				case 16:
					num2 = 7;
					continue;
				case 17:
					goto IL_0234;
				case 18:
					num2 = 24;
					continue;
				case 19:
					if (A_1 == null)
					{
						num2 = 9;
						continue;
					}
					xlsComboBoxShape = (XlsComboBoxShape)A_1.Clone(A_1.Parent, null, null, false);
					spr\u2316.ᜀ(A_0, xlsComboBoxShape);
					num2 = 10;
					continue;
				case 20:
					flag = this.ᜀ(A_0, xlsComboBoxShape);
					num2 = 12;
					continue;
				case 21:
					goto IL_0276;
				case 22:
				{
					if (true)
					{
					}
					string value = A_0.Value;
					this.ᜀ(value, xlsComboBoxShape);
					A_0.MoveToElement();
					num2 = 21;
					continue;
				}
				case 24:
				{
					string localName;
					if (localName == RecordTableEnumerator.b("琶唸刺堼儾㕀\u0742⑄㍆⡈", num))
					{
						num2 = 20;
						continue;
					}
					goto IL_00A5;
				}
				case 25:
					if (!A_0.IsEmptyElement)
					{
						num2 = 14;
						continue;
					}
					goto IL_01C3;
				}
				if (A_0 == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 19;
				continue;
				IL_00A5:
				A_0.Skip();
				num2 = 5;
				continue;
				IL_01C3:
				A_0.Read();
				num2 = 11;
				continue;
				IL_01E8:
				this.ᜀ(xlsComboBoxShape);
				num2 = 1;
				continue;
				IL_0234:
				num2 = 2;
				continue;
				IL_0276:
				flag = false;
				num2 = 25;
			}
			IL_00A0:
			throw new ArgumentNullException(RecordTableEnumerator.b("䔶尸娺夼娾㍀", num));
			IL_01AA:
			throw new ArgumentNullException(RecordTableEnumerator.b("匶尸崺尼䨾ⵀ㝂ᙄ⽆⡈㭊⡌", num));
		}
		}
	}

	// Token: 0x06004148 RID: 16712 RVA: 0x00248A84 File Offset: 0x00247A84
	private void ᜀ(string A_0, XlsShape A_1)
	{
		int num = 3;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		Dictionary<string, string> dictionary = base.SplitStyle(A_0);
		A_1.Left = (int)this.ᜀ(dictionary, RecordTableEnumerator.b("吸娺似堾⡀ⵂ桄⭆ⱈⵊ㥌", num));
		A_1.Top = (int)this.ᜀ(dictionary, RecordTableEnumerator.b("吸娺似堾⡀ⵂ桄㍆♈㭊", num));
		A_1.Width = (int)this.ᜀ(dictionary, RecordTableEnumerator.b("丸刺夼䬾⥀", num));
		A_1.Height = (int)this.ᜀ(dictionary, RecordTableEnumerator.b("儸帺吼堾⥀㝂", num));
	}

	// Token: 0x06004149 RID: 16713 RVA: 0x00248B40 File Offset: 0x00247B40
	private double ᜀ(Dictionary<string, string> A_0, string A_1)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			double num2;
			for (;;)
			{
				num2 = 0.0;
				int num3 = 4;
				for (;;)
				{
					MeasureUnits measureUnits;
					string text;
					switch (num3)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_007F;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							measureUnits = MeasureUnits.Millimeter;
							num3 = 12;
							continue;
						}
						break;
					case 1:
						if (text.Length >= 2)
						{
							num3 = 3;
							continue;
						}
						goto IL_0134;
					case 2:
						text = text.Substring(0, text.Length - 2);
						num3 = 6;
						continue;
					case 3:
					{
						string text2 = text.Substring(text.Length - 2);
						num3 = 11;
						continue;
					}
					case 4:
						if (A_0.TryGetValue(A_1, out text))
						{
							goto IL_007F;
						}
						return num2;
					case 5:
						return num2;
					case 6:
						goto IL_00DD;
					case 7:
						num3 = 10;
						continue;
					case 8:
					{
						string text2 = null;
						measureUnits = MeasureUnits.Pixel;
						num3 = 1;
						continue;
					}
					case 9:
					{
						string text2;
						string text3;
						if ((text3 = text2) != null)
						{
							num3 = 7;
							continue;
						}
						goto IL_0134;
					}
					case 10:
					{
						string text3;
						if (text3 == RecordTableEnumerator.b("唷圹", num))
						{
							num3 = 0;
							continue;
						}
						goto IL_0134;
					}
					case 11:
					{
						string text2;
						if (!char.IsNumber(text2[1]))
						{
							num3 = 2;
							continue;
						}
						goto IL_00DD;
					}
					case 12:
						goto IL_0134;
					}
					break;
					IL_007F:
					num3 = 8;
					continue;
					IL_00DD:
					num3 = 9;
					continue;
					IL_0134:
					num2 = double.Parse(text, NumberStyles.Any, CultureInfo.InvariantCulture);
					num2 = spr\u17FF.ᜁ(num2, measureUnits);
					num3 = 5;
				}
			}
			return num2;
		}
		}
	}

	// Token: 0x0600414A RID: 16714 RVA: 0x00248D0C File Offset: 0x00247D0C
	private bool ᜀ(XmlReader A_0, XlsComboBoxShape A_1)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					string localName;
					int num3;
					if (spr\u22D2.\u1759.TryGetValue(localName, out num3))
					{
						num2 = 11;
						continue;
					}
					goto IL_025B;
				}
				case 2:
				{
					A_0.Read();
					XlsWorkbook parentWorkbook = A_1.ParentWorkbook;
					IWorksheet worksheet = A_1.Worksheet as IWorksheet;
					num2 = 28;
					continue;
				}
				case 3:
					goto IL_0356;
				case 4:
					spr\u22D2.\u1759 = new Dictionary<string, int>(6)
					{
						{
							RecordTableEnumerator.b("\u0f48♊⅌⹎ᵐ㩒㭔㱖", num),
							0
						},
						{
							RecordTableEnumerator.b("\u0f48♊⅌⹎\u0350㉒㭔ざ㱘", num),
							1
						},
						{
							RecordTableEnumerator.b("ᩈ⹊⅌", num),
							2
						},
						{
							RecordTableEnumerator.b("ࡈ╊⹌❎㹐⅒", num),
							3
						},
						{
							RecordTableEnumerator.b("\u0d48㥊≌㽎ᵐ㩒㭔㉖⩘", num),
							4
						},
						{
							RecordTableEnumerator.b("\u0748⑊᥌❎⍐㙒ごፖ歘", num),
							5
						}
					};
					num2 = 36;
					continue;
				case 5:
					return false;
				case 6:
					num2 = 15;
					continue;
				case 7:
					goto IL_025B;
				case 8:
					num2 = 40;
					continue;
				case 9:
					goto IL_0208;
				case 10:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("و⥊❌⩎㉐❒Ŕ⹖⥘㹚", num)))
					{
						num2 = 6;
						continue;
					}
					goto IL_051B;
				case 11:
					num2 = 34;
					continue;
				case 12:
					if (!(A_0.LocalName != RecordTableEnumerator.b("\u0a48❊\u244c⩎㽐❒ᅔ㙖ⵘ㩚", num)))
					{
						num2 = 10;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_050A;
					default:
						if (false)
						{
						}
						num2 = 9;
						continue;
					}
					break;
				case 13:
					goto IL_032C;
				case 14:
					goto IL_032C;
				case 15:
					if (A_0.Value != RecordTableEnumerator.b("\u0d48㥊≌㽎", num))
					{
						num2 = 5;
						continue;
					}
					goto IL_051B;
				case 16:
				{
					XlsWorkbook parentWorkbook;
					FormulaUtil formulaUtil = parentWorkbook.DataHolder.\u1718().ᜀ();
					string text;
					Ptg[] array = formulaUtil.ᜃ(text);
					sprỜ sprỜ = array[0] as sprỜ;
					IWorksheet worksheet;
					A_1.ListFillRange = sprỜ.ᜀ(parentWorkbook, worksheet);
					num2 = 20;
					continue;
				}
				case 17:
					if (A_1 == null)
					{
						num2 = 21;
						continue;
					}
					num2 = 12;
					continue;
				case 18:
					goto IL_00EE;
				case 19:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 35;
						continue;
					}
					num2 = 31;
					continue;
				case 20:
					goto IL_032C;
				case 21:
					goto IL_05F9;
				case 22:
				{
					XlsWorkbook parentWorkbook;
					IWorksheet worksheet = parentWorkbook.Worksheets[0];
					num2 = 3;
					continue;
				}
				case 23:
					base.ParseAnchor(A_0, A_1);
					num2 = 37;
					continue;
				case 24:
				{
					string text;
					if (text != RecordTableEnumerator.b("橈᥊ࡌ\u094e灐", num))
					{
						num2 = 16;
						continue;
					}
					goto IL_032C;
				}
				case 25:
					goto IL_032C;
				case 26:
					goto IL_032C;
				case 27:
					goto IL_032C;
				case 28:
				{
					IWorksheet worksheet;
					if (worksheet == null)
					{
						num2 = 32;
						continue;
					}
					goto IL_0356;
				}
				case 29:
					if (A_1.Worksheet is XlsWorksheet)
					{
						goto IL_050A;
					}
					goto IL_025B;
				case 30:
					num2 = 7;
					continue;
				case 31:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 33;
						continue;
					}
					A_0.Read();
					num2 = 43;
					continue;
				case 32:
				{
					XlsWorkbook parentWorkbook;
					IWorksheets worksheets = parentWorkbook.Worksheets;
					if (true)
					{
					}
					num2 = 38;
					continue;
				}
				case 33:
					num2 = 39;
					continue;
				case 34:
				{
					int num3;
					switch (num3)
					{
					case 0:
					{
						string text = A_0.ReadElementContentAsString();
						XlsWorkbook parentWorkbook;
						FormulaUtil formulaUtil = parentWorkbook.DataHolder.\u1718().ᜀ();
						Ptg[] array2 = formulaUtil.ᜃ(text);
						sprỜ sprỜ2 = array2[0] as sprỜ;
						IWorksheet worksheet;
						A_1.LinkedCell = sprỜ2.ᜀ(parentWorkbook, worksheet);
						num2 = 14;
						continue;
					}
					case 1:
					{
						string text = A_0.ReadElementContentAsString();
						num2 = 24;
						continue;
					}
					case 2:
						A_1.SelectedIndex = A_0.ReadElementContentAsInt();
						num2 = 13;
						continue;
					case 3:
						num2 = 29;
						continue;
					case 4:
						A_1.DropDownLines = A_0.ReadElementContentAsInt();
						num2 = 26;
						continue;
					case 5:
						A_1.Display3DShading = false;
						A_0.Read();
						num2 = 27;
						continue;
					default:
						num2 = 30;
						continue;
					}
					break;
				}
				case 35:
					goto IL_0351;
				case 36:
					goto IL_0130;
				case 37:
					goto IL_032C;
				case 38:
				{
					IWorksheets worksheets;
					if (worksheets.Count > 0)
					{
						num2 = 22;
						continue;
					}
					goto IL_0356;
				}
				case 39:
				{
					string localName;
					if ((localName = A_0.LocalName) != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_025B;
				}
				case 40:
					if (spr\u22D2.\u1759 == null)
					{
						num2 = 4;
						continue;
					}
					goto IL_0130;
				case 41:
					if (!A_0.IsEmptyElement)
					{
						num2 = 2;
						continue;
					}
					goto IL_0652;
				case 42:
					goto IL_032C;
				case 43:
					goto IL_032C;
				}
				if (A_0 == null)
				{
					num2 = 18;
					continue;
				}
				num2 = 17;
				continue;
				IL_0130:
				num2 = 0;
				continue;
				IL_025B:
				A_0.Skip();
				num2 = 25;
				continue;
				IL_032C:
				num2 = 19;
				continue;
				IL_0356:
				A_1.Display3DShading = true;
				num2 = 42;
				continue;
				IL_050A:
				num2 = 23;
				continue;
				IL_051B:
				num2 = 41;
			}
			IL_00EE:
			throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊ⱌ⭎㑐⅒", num));
			IL_0208:
			throw new XmlException(RecordTableEnumerator.b("᱈╊⡌㝎⅐㙒㙔⍖㱘㽚絜❞ౠར䕤፦٨j\u086cŮ", num));
			IL_0351:
			goto IL_0652;
			IL_05F9:
			throw new ArgumentNullException(RecordTableEnumerator.b("⩈⑊⁌ⵎ㹐ᅒ㩔⽖", num));
			IL_0652:
			A_0.Read();
			return true;
		}
		}
	}

	// Token: 0x0600414B RID: 16715 RVA: 0x00249374 File Offset: 0x00248374
	protected virtual void ᜀ(XlsComboBoxShape A_0)
	{
		int num = 16;
		if (A_0 != null)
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
				XlsWorksheetBase worksheet = A_0.Worksheet;
				worksheet.InnerShapes.AddShape(A_0);
				worksheet.TypedComboBoxes.AddComboBox(A_0);
				return;
			}
			}
		}
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("╅❇❉⹋⅍\u124f㵑ⱓ", num));
	}

	// Token: 0x04001D0A RID: 7434
	private const string ᜀ = "#REF!";
}
