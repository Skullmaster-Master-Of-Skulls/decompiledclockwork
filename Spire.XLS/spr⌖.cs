using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Resources;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlReaders.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x02000299 RID: 665
internal abstract class spr\u2316 : ShapeParser
{
	// Token: 0x06002714 RID: 10004 RVA: 0x00162988 File Offset: 0x00161988
	public static void ᜂ()
	{
		int num = 19;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u2316.ᜎ = new Dictionary<string, ShapeLineStyleType>();
		spr\u2316.ᜎ.Add(RecordTableEnumerator.b("㩈≊⍌⡎㵐㙒", num), ShapeLineStyleType.LineSingle);
		spr\u2316.ᜎ.Add(RecordTableEnumerator.b("㵈⍊\u244cⅎՐ㭒㱔㥖", num), ShapeLineStyleType.LineThinThin);
		spr\u2316.ᜎ.Add(RecordTableEnumerator.b("㵈⍊\u244cⅎՐ㭒㱔㑖㉘", num), ShapeLineStyleType.LineThinThick);
		spr\u2316.ᜎ.Add(RecordTableEnumerator.b("㵈⍊\u244cⱎ㩐ݒ㵔㹖㝘", num), ShapeLineStyleType.LineThickThin);
		spr\u2316.ᜎ.Add(RecordTableEnumerator.b("㵈⍊\u244cⱎ㩐ᅒご⍖⹘㹚㡜ㅞ㕠\u0b62\u0c64०", num), ShapeLineStyleType.LineThickBetweenThin);
	}

	// Token: 0x06002715 RID: 10005 RVA: 0x00162A54 File Offset: 0x00161A54
	public static void ᜁ()
	{
		int num = 10;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u2316.ᜏ = new Dictionary<string, ShapeDashLineStyleType>();
		spr\u2316.ᜏ.Add(RecordTableEnumerator.b("㌿ⵁ⡃⽅ⱇ", num), ShapeDashLineStyleType.Solid);
		spr\u2316.ᜏ.Add(RecordTableEnumerator.b("焿扁畃", num), ShapeDashLineStyleType.DottedRound);
		spr\u2316.ᜏ.Add(RecordTableEnumerator.b("㌿㍁ㅃ❅㩇⽉ࡋ⅍\u244f", num), ShapeDashLineStyleType.Dotted);
		spr\u2316.ᜏ.Add(RecordTableEnumerator.b("\u243f⍁㝃⹅", num), ShapeDashLineStyleType.Dashed);
		spr\u2316.ᜏ.Add(RecordTableEnumerator.b("\u243f⍁㝃⹅\u0c47╉㡋", num), ShapeDashLineStyleType.DashDot);
		spr\u2316.ᜏ.Add(RecordTableEnumerator.b("ⰿⵁ⩃ⅅ\u0c47⭉㽋♍", num), ShapeDashLineStyleType.MediumDashed);
		spr\u2316.ᜏ.Add(RecordTableEnumerator.b("ⰿⵁ⩃ⅅ\u0c47⭉㽋♍ᑏ㵑⁓", num), ShapeDashLineStyleType.MediumDashDot);
		spr\u2316.ᜏ.Add(RecordTableEnumerator.b("ⰿⵁ⩃ⅅ\u0c47⭉㽋♍ᑏ㵑⁓ቕ㝗⹙", num), ShapeDashLineStyleType.DashDotDot);
	}

	// Token: 0x06002716 RID: 10006 RVA: 0x00162B6C File Offset: 0x00161B6C
	private bool ᜀ()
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
		return this.ᜐ;
	}

	// Token: 0x06002717 RID: 10007 RVA: 0x00162BB0 File Offset: 0x00161BB0
	private void ᜀ(bool A_0)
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
		this.ᜐ = A_0;
	}

	// Token: 0x06002718 RID: 10008 RVA: 0x00162BF4 File Offset: 0x00161BF4
	public virtual bool ᜀ(XmlReader A_0, XlsShape A_1, RelationsCollection A_2, string A_3)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 40;
			for (;;)
			{
				TextBoxShapeBase textBoxShapeBase;
				bool flag;
				bool flag2;
				string text;
				switch (num2)
				{
				case 0:
					this.ᜁ(A_0, textBoxShapeBase);
					num2 = 35;
					continue;
				case 1:
				{
					string value;
					if (value.Contains(RecordTableEnumerator.b("㙅㱇", num)))
					{
						num2 = 32;
						continue;
					}
					num2 = 64;
					continue;
				}
				case 2:
				{
					OColor ocolor = this.ᜈ(A_0.Value);
					textBoxShapeBase.FillColor = ocolor.ᜁ(textBoxShapeBase.Workbook);
					textBoxShapeBase.Fill.ForeColor = textBoxShapeBase.FillColor;
					num2 = 25;
					continue;
				}
				case 3:
					goto IL_02D7;
				case 4:
					goto IL_089F;
				case 5:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("㉅ⵇ㉉㡋ⱍ㽏⩑", num)))
					{
						num2 = 46;
						continue;
					}
					this.ᜇ(A_0, textBoxShapeBase);
					num2 = 57;
					continue;
				}
				case 6:
					if (flag)
					{
						num2 = 54;
						continue;
					}
					return flag;
				case 7:
					goto IL_02D7;
				case 8:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("Յ⑇⍉⥋⁍\u244fᙑ㕓≕㥗", num)))
					{
						num2 = 51;
						continue;
					}
					flag2 = true;
					flag = this.ᜀ(A_0, textBoxShapeBase, out text);
					num2 = 30;
					continue;
				}
				case 9:
					goto IL_0382;
				case 10:
					goto IL_043D;
				case 11:
					goto IL_068D;
				case 12:
				{
					OColor ocolor2 = this.ᜈ(A_0.Value);
					textBoxShapeBase.Line.BackColor = ocolor2.ᜁ(textBoxShapeBase.Workbook);
					textBoxShapeBase.Line.DashStyle = ShapeDashLineStyleType.Solid;
					textBoxShapeBase.Line.HasPattern = false;
					textBoxShapeBase.Line.Style = ShapeLineStyleType.LineSingle;
					textBoxShapeBase.Line.Weight = 0.5;
					num2 = 26;
					continue;
				}
				case 13:
					goto IL_0162;
				case 14:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㕅㱇㡉⍋╍㕏ㅑ㭓㩕㝗⡙", num)))
					{
						num2 = 12;
						continue;
					}
					goto IL_03CD;
				case 15:
					goto IL_0259;
				case 16:
					num2 = 42;
					continue;
				case 17:
					goto IL_0836;
				case 18:
					if (true)
					{
					}
					textBoxShapeBase.AlternativeText = A_0.Value.Split(new char[] { '#' })[0];
					num2 = 4;
					continue;
				case 19:
					num2 = 70;
					continue;
				case 20:
					num2 = 17;
					continue;
				case 21:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("㕅㱇㡉⍋╍㕏", num)))
					{
						num2 = 20;
						continue;
					}
					num2 = 45;
					continue;
				}
				case 22:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㕅㡇⍉⡋", num), RecordTableEnumerator.b("㍅㩇⑉癋㵍㍏㩑ㅓ㭕㥗⥙煛㍝य़šᙣ॥᭧թ੫\u1a6d嵯ᅱ\u1b73᭵䉷ᕹ\u1a7b\u187d\ue97f\ue181\ue183벅\ue787\uec89\uea8b\ue78d\uf38f\uf791", num)))
					{
						num2 = 36;
						continue;
					}
					goto IL_0178;
				case 23:
					goto IL_02D7;
				case 24:
					goto IL_0516;
				case 25:
					goto IL_06C8;
				case 26:
					goto IL_03CD;
				case 27:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㕅㱇㍉⁋⭍", num)))
					{
						num2 = 0;
						continue;
					}
					goto IL_01EC;
				case 28:
				{
					string localName;
					if (!(localName == RecordTableEnumerator.b("⁅ⅇ♉⁋", num)))
					{
						num2 = 33;
						continue;
					}
					goto IL_0421;
				}
				case 29:
					textBoxShapeBase.HasLineFormat = A_0.Value != RecordTableEnumerator.b("⁅", num);
					num2 = 24;
					continue;
				case 30:
					goto IL_02D7;
				case 31:
					if (A_0.NodeType == XmlNodeType.Element)
					{
						num2 = 61;
						continue;
					}
					A_0.Skip();
					num2 = 69;
					continue;
				case 32:
				{
					string value;
					textBoxShapeBase.Line.Weight = Convert.ToDouble(value.Split(new char[] { 'p' })[0]);
					num2 = 39;
					continue;
				}
				case 33:
					num2 = 21;
					continue;
				case 34:
					if (textBoxShapeBase.HasLineFormat)
					{
						num2 = 50;
						continue;
					}
					goto IL_043D;
				case 35:
					goto IL_01EC;
				case 36:
					num2 = 48;
					continue;
				case 37:
					textBoxShapeBase.Name = A_0.Value;
					num2 = 71;
					continue;
				case 38:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⁅ⅇ♉⁋⭍㑏", num)))
					{
						num2 = 65;
						continue;
					}
					textBoxShapeBase.HasFill = true;
					num2 = 9;
					continue;
				case 39:
					goto IL_043D;
				case 41:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("❅⑇㹉", num)))
					{
						num2 = 18;
						continue;
					}
					goto IL_089F;
				case 42:
					if (!flag)
					{
						num2 = 15;
						continue;
					}
					num2 = 31;
					continue;
				case 43:
					goto IL_02D7;
				case 44:
					num2 = 8;
					continue;
				case 45:
					if (textBoxShapeBase.HasLineFormat)
					{
						num2 = 53;
						continue;
					}
					goto IL_0836;
				case 46:
					num2 = 28;
					continue;
				case 47:
				{
					string value = A_0.Value;
					num2 = 1;
					continue;
				}
				case 48:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⽅ⱇ", num)))
					{
						num2 = 37;
						continue;
					}
					goto IL_0178;
				case 49:
					num2 = 60;
					continue;
				case 50:
					num2 = 14;
					continue;
				case 51:
					num2 = 5;
					continue;
				case 52:
					goto IL_0382;
				case 53:
					this.ᜁ(A_0, textBoxShapeBase, A_2, A_3);
					num2 = 3;
					continue;
				case 54:
					num2 = 62;
					continue;
				case 55:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㕅㱇㡉⍋╍㕏㙑", num)))
					{
						num2 = 29;
						continue;
					}
					goto IL_0516;
				case 56:
					if (A_1 == null)
					{
						num2 = 11;
						continue;
					}
					textBoxShapeBase = (TextBoxShapeBase)A_1.Clone(A_1.Parent, null, null, false);
					spr\u2316.ᜀ(A_0, textBoxShapeBase);
					num2 = 27;
					continue;
				case 57:
					goto IL_02D7;
				case 58:
					return flag;
				case 59:
					this.ᜀ(textBoxShapeBase);
					num2 = 58;
					continue;
				case 60:
					if (text != RecordTableEnumerator.b("ᕅ⁇⭉㱋⭍", num))
					{
						num2 = 59;
						continue;
					}
					return flag;
				case 61:
					num2 = 66;
					continue;
				case 62:
					if (flag2)
					{
						num2 = 49;
						continue;
					}
					return flag;
				case 63:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㕅㱇㡉⍋╍㕏║ㅓ㽕㽗㉙⡛", num)))
					{
						num2 = 47;
						continue;
					}
					goto IL_043D;
				case 64:
				{
					string value;
					if (value.Contains(RecordTableEnumerator.b("⭅╇", num)))
					{
						num2 = 67;
						continue;
					}
					goto IL_043D;
				}
				case 65:
					textBoxShapeBase.HasFill = false;
					textBoxShapeBase.Fill.BackColor = spr\u1D39.ᜂ;
					textBoxShapeBase.Fill.ForeColor = spr\u1D39.ᜂ;
					num2 = 52;
					continue;
				case 66:
				{
					string localName;
					if ((localName = A_0.LocalName) == null)
					{
						goto IL_0836;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0421;
					default:
						if (false)
						{
						}
						num2 = 44;
						continue;
					}
					break;
				}
				case 67:
				{
					string value;
					textBoxShapeBase.Line.Weight = Convert.ToDouble(value.Split(new char[] { 'm' })[0]);
					num2 = 10;
					continue;
				}
				case 68:
					if (A_0.NodeType != XmlNodeType.EndElement)
					{
						num2 = 16;
						continue;
					}
					goto IL_0259;
				case 69:
					goto IL_02D7;
				case 70:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⁅ⅇ♉⁋ⵍ㽏㹑㭓\u2455", num)))
					{
						num2 = 2;
						continue;
					}
					goto IL_06C8;
				case 71:
					goto IL_0178;
				case 72:
					if (textBoxShapeBase.HasFill)
					{
						num2 = 19;
						continue;
					}
					goto IL_06C8;
				}
				if (A_0 == null)
				{
					num2 = 13;
					continue;
				}
				num2 = 56;
				continue;
				IL_0178:
				A_0.MoveToElement();
				A_0.Read();
				flag = true;
				flag2 = false;
				text = null;
				num2 = 43;
				continue;
				IL_01EC:
				num2 = 38;
				continue;
				IL_0259:
				A_0.Read();
				num2 = 6;
				continue;
				IL_02D7:
				num2 = 68;
				continue;
				IL_0382:
				num2 = 55;
				continue;
				IL_03CD:
				num2 = 63;
				continue;
				IL_0421:
				this.ᜂ(A_0, textBoxShapeBase, A_2, A_3);
				num2 = 7;
				continue;
				IL_043D:
				num2 = 72;
				continue;
				IL_0516:
				num2 = 34;
				continue;
				IL_06C8:
				num2 = 41;
				continue;
				IL_0836:
				A_0.Skip();
				num2 = 23;
				continue;
				IL_089F:
				num2 = 22;
			}
			IL_0162:
			throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⭉⡋⭍≏", num));
			IL_068D:
			throw new ArgumentNullException(RecordTableEnumerator.b("≅ⵇⱉⵋ㭍㱏♑ݓ㹕㥗⩙㥛", num));
		}
		}
	}

	// Token: 0x06002719 RID: 10009 RVA: 0x001635D0 File Offset: 0x001625D0
	internal static void ᜀ(XmlReader A_0, XlsShape A_1)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				XlsShape xlsShape;
				spr\u1D9B spr_u1D9B;
				int num3;
				switch (num2)
				{
				case 1:
					if (xlsShape.EnableAlternateContent)
					{
						num2 = 4;
						continue;
					}
					return;
				case 2:
					num2 = 1;
					continue;
				case 3:
					if (true)
					{
					}
					spr_u1D9B.StartId = num3;
					num2 = 13;
					continue;
				case 4:
					A_1.EnableAlternateContent = true;
					A_1.XmlDataStream = xlsShape.XmlDataStream;
					xlsShape.Remove();
					num2 = 7;
					continue;
				case 5:
					spr_u1D9B = A_1.Worksheet.InnerShapes;
					num2 = 11;
					continue;
				case 6:
				{
					string text;
					if (int.TryParse(text, out num3))
					{
						num2 = 5;
						continue;
					}
					return;
				}
				case 7:
					return;
				case 8:
					if (xlsShape != null)
					{
						num2 = 2;
						continue;
					}
					return;
				case 9:
				{
					string value;
					int num4;
					string text = value.Substring(num4 + 2);
					num2 = 6;
					continue;
				}
				case 10:
				{
					int num4;
					if (num4 >= 0)
					{
						num2 = 9;
						continue;
					}
					return;
				}
				case 11:
					if (spr_u1D9B.StartId != 0)
					{
						goto IL_0088;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_015E;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 12:
				{
					string value = A_0.Value;
					int num4 = value.IndexOf(RecordTableEnumerator.b("ᵁ㝃", num));
					goto IL_015E;
				}
				case 13:
					goto IL_0088;
				}
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⭁⁃", num)))
				{
					num2 = 12;
					continue;
				}
				break;
				IL_0088:
				xlsShape = spr_u1D9B.ᜀ(num3);
				A_1.ShapeId = num3;
				num2 = 8;
				continue;
				IL_015E:
				num2 = 10;
			}
			return;
		}
		}
	}

	// Token: 0x0600271A RID: 10010 RVA: 0x001637D8 File Offset: 0x001627D8
	private void ᜇ(XmlReader A_0, TextBoxShapeBase A_1)
	{
		int num = 3;
		int num2 = 8;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				A_0.Read();
				num2 = 16;
				continue;
			case 1:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 21;
					continue;
				}
				num2 = 22;
				continue;
			case 2:
				if (!A_0.IsEmptyElement)
				{
					num2 = 0;
					continue;
				}
				goto IL_02CB;
			case 3:
			{
				string value = A_0.Value;
				Dictionary<string, string> dictionary = base.SplitStyle(value);
				this.ᜁ(A_1, dictionary);
				num2 = 5;
				continue;
			}
			case 4:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("䨸伺䐼匾⑀", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_0199;
			case 5:
				goto IL_0199;
			case 6:
				goto IL_010E;
			case 7:
				this.ᜆ(A_0, A_1);
				num2 = 19;
				continue;
			case 9:
				goto IL_0147;
			case 10:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 17;
					continue;
				}
				goto IL_0113;
			}
			case 11:
				goto IL_008D;
			case 12:
				num2 = 10;
				continue;
			case 13:
				if (A_1 == null)
				{
					goto IL_013C;
				}
				num2 = 18;
				continue;
			case 14:
				goto IL_0171;
			case 15:
				goto IL_0171;
			case 16:
				goto IL_0171;
			case 17:
				num2 = 20;
				continue;
			case 18:
				if (A_0.LocalName != RecordTableEnumerator.b("䴸帺䔼䬾⍀ⱂ㵄", num))
				{
					num2 = 6;
					continue;
				}
				num2 = 4;
				continue;
			case 19:
				goto IL_0171;
			case 20:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("崸刺䬼", num))
				{
					num2 = 7;
					continue;
				}
				goto IL_0113;
			}
			case 21:
				goto IL_0194;
			case 22:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 12;
					continue;
				}
				A_0.Skip();
				num2 = 14;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 11;
				continue;
			}
			num2 = 13;
			continue;
			IL_0113:
			if (true)
			{
			}
			A_0.Skip();
			num2 = 15;
			continue;
			IL_013C:
			num2 = 9;
			continue;
			IL_0199:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_013C;
			default:
				if (false)
				{
				}
				A_0.MoveToElement();
				num2 = 2;
				continue;
			}
			IL_0171:
			num2 = 1;
		}
		IL_008D:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
		IL_010E:
		throw new XmlException(RecordTableEnumerator.b("永唺堼䜾≀㍂⁄⑆㵈⹊⥌潎⥐㹒㥔睖ⵘ㩚㩜煞", num));
		IL_0147:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴸帺䔼䬾\u0340ⱂ㵄", num));
		IL_0194:
		IL_02CB:
		A_0.Skip();
	}

	// Token: 0x0600271B RID: 10011 RVA: 0x00163AB8 File Offset: 0x00162AB8
	private void ᜆ(XmlReader A_0, TextBoxShapeBase A_1)
	{
		int num = 12;
		int num2 = 13;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_013D;
			case 1:
				goto IL_013D;
			case 2:
				goto IL_013D;
			case 3:
				goto IL_010A;
			case 4:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 16;
				continue;
			case 5:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 15;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01E1;
				default:
					if (false)
					{
					}
					A_0.Skip();
					num2 = 8;
					continue;
				}
				break;
			case 6:
			{
				string localName;
				if (localName == RecordTableEnumerator.b("⑁⭃⡅㱇", num))
				{
					num2 = 7;
					continue;
				}
				goto IL_0192;
			}
			case 7:
				this.ᜅ(A_0, A_1);
				num2 = 2;
				continue;
			case 8:
				goto IL_013D;
			case 9:
				goto IL_006F;
			case 10:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 17;
					continue;
				}
				goto IL_0192;
			}
			case 11:
				A_0.Read();
				num2 = 1;
				continue;
			case 12:
				goto IL_0165;
			case 14:
				if (true)
				{
				}
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 12;
					continue;
				}
				num2 = 5;
				continue;
			case 15:
				num2 = 10;
				continue;
			case 16:
				goto IL_01E1;
			case 17:
				num2 = 6;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 9;
				continue;
			}
			num2 = 4;
			continue;
			IL_013D:
			num2 = 14;
			continue;
			IL_0192:
			A_0.Skip();
			num2 = 0;
			continue;
			IL_01E1:
			if (A_0.IsEmptyElement)
			{
				goto IL_01F9;
			}
			num2 = 11;
		}
		IL_006F:
		throw new ArgumentNullException(RecordTableEnumerator.b("ぁ⅃❅ⱇ⽉㹋", num));
		IL_010A:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙁⅃㹅㱇ࡉ⍋㙍", num));
		IL_0165:
		IL_01F9:
		A_0.Read();
	}

	// Token: 0x0600271C RID: 10012 RVA: 0x00163CC8 File Offset: 0x00162CC8
	private void ᜅ(XmlReader A_0, TextBoxShapeBase A_1)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			XmlReader xmlReader;
			IFont font;
			string text;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					goto IL_00FC;
				case 1:
					goto IL_0065;
				case 2:
				{
					if (A_1 == null)
					{
						num2 = 4;
						continue;
					}
					Stream stream = ShapeParser.ReadNodeAsStream(A_0);
					stream.Position = 0L;
					xmlReader = UtilityMethods.ᜀ(stream);
					bool flag = this.ᜀ(xmlReader);
					stream.Position = 0L;
					xmlReader = UtilityMethods.ᜀ(stream);
					font = A_1.Workbook.CreateFont();
					num2 = 11;
					continue;
				}
				case 4:
					goto IL_00F7;
				case 5:
					if (xmlReader.MoveToAttribute(RecordTableEnumerator.b("㙄⹆㍈⹊", num)))
					{
						num2 = 8;
						continue;
					}
					goto IL_00FC;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0208;
					}
					if (false)
					{
					}
					font.FontName = xmlReader.Value;
					num2 = 9;
					continue;
				case 7:
					goto IL_0128;
				case 8:
					font.Size = (double)XmlConvert.ToInt32(xmlReader.Value) / 20.0;
					num2 = 0;
					continue;
				case 9:
					goto IL_013E;
				case 10:
				{
					bool flag;
					if (flag)
					{
						num2 = 7;
						continue;
					}
					goto IL_021C;
				}
				case 11:
					if (xmlReader.MoveToAttribute(RecordTableEnumerator.b("⍄♆⩈⹊", num)))
					{
						num2 = 6;
						continue;
					}
					goto IL_013E;
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 2;
				continue;
				IL_00FC:
				xmlReader.MoveToElement();
				text = string.Empty;
				num2 = 10;
				continue;
				IL_013E:
				num2 = 5;
			}
			IL_0065:
			throw new ArgumentNullException(RecordTableEnumerator.b("㝄≆⡈⽊⡌㵎", num));
			IL_00F7:
			goto IL_0208;
			IL_0128:
			text = xmlReader.ReadElementContentAsString();
			IRichTextString richText = A_1.RichText;
			int length = richText.Text.Length;
			richText.Append(text, font);
			return;
			IL_0208:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅄ≆ㅈ㽊ཌ⁎⥐", num));
			IL_021C:
			xmlReader.Skip();
			return;
		}
		}
	}

	// Token: 0x0600271D RID: 10013 RVA: 0x00163EF8 File Offset: 0x00162EF8
	private bool ᜀ(XmlReader A_0)
	{
		int num = 8;
		int num2 = 7;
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
					goto IL_006A;
				case 1:
					return true;
				case 2:
					if (A_0.LocalName != RecordTableEnumerator.b("堽⼿ⱁぃ", num))
					{
						num2 = 5;
						continue;
					}
					if (true)
					{
					}
					A_0.Read();
					A_0.Read();
					num2 = 4;
					continue;
				case 3:
					num2 = 6;
					continue;
				case 4:
					if (A_0.LocalName == RecordTableEnumerator.b("堽⼿ⱁぃ", num))
					{
						num2 = 3;
						continue;
					}
					return false;
				case 5:
					goto IL_00CA;
				case 6:
					if (A_0.NodeType == XmlNodeType.EndElement)
					{
						num2 = 1;
						continue;
					}
					return false;
				}
				break;
			}
			IL_0055:
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num2 = 2;
			continue;
			goto IL_0055;
		}
		IL_006A:
		throw new ArgumentNullException();
		IL_00CA:
		throw new XmlException();
	}

	// Token: 0x0600271E RID: 10014 RVA: 0x00164020 File Offset: 0x00163020
	protected virtual void ᜀ(TextBoxShapeBase A_0)
	{
		int num = 7;
		if (true)
		{
		}
		if (A_0 != null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0014;
			}
			if (false)
			{
			}
			XlsWorksheet xlsWorksheet = (XlsWorksheet)A_0.Worksheet;
			xlsWorksheet.InnerShapes.AddShape(A_0);
			return;
		}
		IL_0014:
		throw new ArgumentNullException(RecordTableEnumerator.b("帼倾ⱀ⹂⁄⥆㵈", num));
	}

	// Token: 0x0600271F RID: 10015 RVA: 0x00164098 File Offset: 0x00163098
	private bool ᜀ(XmlReader A_0, TextBoxShapeBase A_1, out string A_2)
	{
		int num = 15;
		int num2 = 8;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_017B;
			case 1:
			{
				int num3;
				switch (num3)
				{
				case 0:
					A_1.IsMoveWithCell = !spr\u2316.ᜀ(A_0, true);
					num2 = 5;
					continue;
				case 1:
					A_1.IsSizeWithCell = !spr\u2316.ᜀ(A_0, true);
					num2 = 3;
					continue;
				case 2:
					base.ParseAnchor(A_0, A_1);
					num2 = 27;
					continue;
				case 3:
					A_1.HAlignment = (CommentHAlignType)Enum.Parse(typeof(CommentHAlignType), A_0.ReadElementContentAsString(), false);
					num2 = 0;
					continue;
				case 4:
					A_1.VAlignment = (CommentVAlignType)Enum.Parse(typeof(CommentVAlignType), A_0.ReadElementContentAsString(), false);
					num2 = 23;
					continue;
				case 5:
				{
					string text = A_0.ReadElementContentAsString();
					A_1.IsTextLocked = XmlConvert.ToBoolean(text.ToLower());
					num2 = 26;
					continue;
				}
				default:
					num2 = 29;
					continue;
				}
				break;
			}
			case 2:
				if (A_0.LocalName != RecordTableEnumerator.b("ل⭆⁈⹊⍌㭎ᕐ㉒⅔㙖", num))
				{
					num2 = 7;
					continue;
				}
				A_2 = null;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					num2 = 14;
					continue;
				}
				break;
			case 3:
				goto IL_017B;
			case 4:
			{
				int num3;
				string localName;
				if (spr\u22D2.\u1712.TryGetValue(localName, out num3))
				{
					num2 = 32;
					continue;
				}
				goto IL_03B2;
			}
			case 5:
				goto IL_017B;
			case 6:
				goto IL_00D6;
			case 7:
				goto IL_0388;
			case 9:
				goto IL_03B2;
			case 10:
				return false;
			case 11:
				num2 = 13;
				continue;
			case 12:
				goto IL_045C;
			case 13:
			{
				string localName;
				if ((localName = A_0.LocalName) != null)
				{
					num2 = 18;
					continue;
				}
				goto IL_03B2;
			}
			case 14:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("\u0a44╆⍈⹊⹌㭎Ր⩒╔㉖", num)))
				{
					num2 = 21;
					continue;
				}
				goto IL_038D;
			case 15:
				goto IL_02A4;
			case 16:
				if (spr\u22D2.\u1712 == null)
				{
					num2 = 19;
					continue;
				}
				goto IL_00D6;
			case 17:
				goto IL_02A4;
			case 18:
				num2 = 16;
				continue;
			case 19:
				spr\u22D2.\u1712 = new Dictionary<string, int>(6)
				{
					{
						RecordTableEnumerator.b("ࡄ⡆㽈⹊ᩌ♎═㭒ᙔ㉖㕘㝚⹜", num),
						0
					},
					{
						RecordTableEnumerator.b("ᙄ⹆㍈⹊ᩌ♎═㭒ᙔ㉖㕘㝚⹜", num),
						1
					},
					{
						RecordTableEnumerator.b("ф⥆⩈⍊≌㵎", num),
						2
					},
					{
						RecordTableEnumerator.b("ᅄ≆ㅈ㽊Ռ\u0e4e㵐㩒㉔㥖", num),
						3
					},
					{
						RecordTableEnumerator.b("ᅄ≆ㅈ㽊ᭌ\u0e4e㵐㩒㉔㥖", num),
						4
					},
					{
						RecordTableEnumerator.b("\u0944⡆⩈⁊᥌⩎⥐❒", num),
						5
					}
				};
				num2 = 6;
				continue;
			case 20:
				if (A_1 == null)
				{
					num2 = 12;
					continue;
				}
				num2 = 2;
				continue;
			case 21:
				A_2 = A_0.Value;
				if (true)
				{
				}
				num2 = 24;
				continue;
			case 22:
				goto IL_017B;
			case 23:
				goto IL_017B;
			case 24:
				if (A_2 == RecordTableEnumerator.b("ᕄ⹆⩈㽊", num))
				{
					num2 = 10;
					continue;
				}
				goto IL_038D;
			case 25:
				if (A_0.NodeType == XmlNodeType.EndElement)
				{
					num2 = 30;
					continue;
				}
				num2 = 31;
				continue;
			case 26:
				goto IL_017B;
			case 27:
				goto IL_017B;
			case 28:
				goto IL_00B1;
			case 29:
				num2 = 9;
				continue;
			case 30:
				goto IL_02C7;
			case 31:
				if (A_0.NodeType == XmlNodeType.Element)
				{
					num2 = 11;
					continue;
				}
				goto IL_017B;
			case 32:
				num2 = 1;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 28;
				continue;
			}
			num2 = 20;
			continue;
			IL_00D6:
			num2 = 4;
			continue;
			IL_017B:
			A_0.Read();
			num2 = 17;
			continue;
			IL_02A4:
			num2 = 25;
			continue;
			IL_038D:
			A_0.Read();
			A_1.IsMoveWithCell = true;
			A_1.IsSizeWithCell = true;
			num2 = 15;
			continue;
			IL_03B2:
			this.ᜀ(A_0, A_1);
			num2 = 22;
		}
		IL_00B1:
		throw new ArgumentNullException(RecordTableEnumerator.b("㝄≆⡈⽊⡌㵎", num));
		IL_02C7:
		A_0.Read();
		return true;
		IL_0388:
		throw new XmlException(RecordTableEnumerator.b("၄⥆ⱈ㍊㵌⩎㉐❒ご㍖祘⍚ぜ㍞䅠ᝢ\u0a64౦౨ժ", num));
		IL_045C:
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅄ≆ㅈ㽊ཌ⁎⥐", num));
	}

	// Token: 0x06002720 RID: 10016 RVA: 0x00164578 File Offset: 0x00163578
	protected virtual void ᜀ(XmlReader A_0, TextBoxShapeBase A_1)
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
		A_0.Skip();
	}

	// Token: 0x06002721 RID: 10017 RVA: 0x001645BC File Offset: 0x001635BC
	public static bool ᜀ(XmlReader A_0, bool A_1)
	{
		int num = 13;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0063;
			case 1:
			{
				bool flag;
				return flag;
			}
			case 2:
				if (!A_0.IsEmptyElement)
				{
					num2 = 7;
					continue;
				}
				A_0.Read();
				num2 = 3;
				continue;
			case 3:
			{
				bool flag;
				return flag;
			}
			case 5:
			{
				string text;
				bool flag = bool.Parse(text);
				goto IL_0074;
			}
			case 6:
			{
				string text;
				if (text.Length != 0)
				{
					num2 = 5;
					continue;
				}
				bool flag;
				return flag;
			}
			case 7:
			{
				string text = A_0.ReadElementContentAsString();
				num2 = 6;
				continue;
			}
			}
			if (A_0 != null)
			{
				bool flag = A_1;
				num2 = 2;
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
			IL_0074:
			num2 = 1;
		}
		IL_0063:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⁄♆ⵈ⹊㽌", num));
	}

	// Token: 0x06002722 RID: 10018 RVA: 0x001646C0 File Offset: 0x001636C0
	private void ᜂ(XmlReader A_0, TextBoxShapeBase A_1, RelationsCollection A_2, string A_3)
	{
		int num = 10;
		int num2 = 17;
		for (;;)
		{
			ShapeFillType shapeFillType;
			ShapeFillType shapeFillType2;
			switch (num2)
			{
			case 0:
			{
				OColor ocolor = this.ᜈ(A_0.Value);
				A_1.FillColor = ocolor.ᜁ(A_1.Workbook);
				num2 = 15;
				continue;
			}
			case 1:
				if (true)
				{
				}
				num2 = 13;
				continue;
			case 2:
				goto IL_02AC;
			case 3:
				switch (shapeFillType)
				{
				case ShapeFillType.SolidColor:
					goto IL_0282;
				case ShapeFillType.Pattern:
					goto IL_0125;
				case ShapeFillType.Texture:
					goto IL_01A7;
				case ShapeFillType.Picture:
					this.ᜀ(A_0, A_1, A_2);
					num2 = 14;
					continue;
				case ShapeFillType.UnknownGradient:
				case (ShapeFillType)5:
				case (ShapeFillType)6:
					return;
				case ShapeFillType.Gradient:
					goto IL_00C5;
				default:
					num2 = 8;
					continue;
				}
				break;
			case 4:
				goto IL_00E2;
			case 5:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⼿㉁╃╅ⅇ㹉㕋", num)))
				{
					num2 = 10;
					continue;
				}
				goto IL_02AC;
			case 6:
				goto IL_024F;
			case 7:
				goto IL_0077;
			case 8:
				return;
			case 9:
				if (!A_0.MoveToAttribute(RecordTableEnumerator.b("㐿㭁㑃⍅", num)))
				{
					num2 = 1;
					continue;
				}
				num2 = 16;
				continue;
			case 10:
				A_1.Fill.Transparency = 1.0 - this.ᜇ(A_0.Value);
				num2 = 2;
				continue;
			case 11:
				A_1.HasFill = false;
				num2 = 18;
				continue;
			case 12:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C5;
				default:
					if (false)
					{
					}
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⌿ⵁ⡃⥅㩇", num)))
					{
						num2 = 0;
						continue;
					}
					goto IL_00E2;
				}
				break;
			case 13:
				shapeFillType2 = this.ᜊ(RecordTableEnumerator.b("㌿ⵁ⡃⽅ⱇ", num));
				goto IL_01CA;
			case 14:
				goto IL_01C5;
			case 15:
				if (A_1.FillColor == spr\u1D39.ᜂ)
				{
					num2 = 11;
					continue;
				}
				goto IL_028B;
			case 16:
				shapeFillType2 = this.ᜊ(A_0.Value);
				goto IL_01CA;
			case 18:
				goto IL_028B;
			case 19:
				if (A_1 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 9;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 7;
				continue;
			}
			num2 = 19;
			continue;
			IL_00E2:
			ShapeFillType shapeFillType3;
			shapeFillType = shapeFillType3;
			num2 = 3;
			continue;
			IL_01CA:
			shapeFillType3 = shapeFillType2;
			num2 = 5;
			continue;
			IL_028B:
			A_1.Fill.ForeColor = A_1.FillColor;
			num2 = 4;
			continue;
			IL_02AC:
			num2 = 12;
		}
		IL_0077:
		throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
		IL_00C5:
		this.ᜃ(A_0, A_1);
		return;
		IL_0125:
		this.ᜁ(A_0, A_1, A_2);
		return;
		IL_01A7:
		this.ᜂ(A_0, A_1, A_2);
		return;
		IL_01C5:
		return;
		IL_024F:
		throw new ArgumentNullException(RecordTableEnumerator.b("㐿❁㱃㉅\u0a47╉㑋", num));
		IL_0282:
		this.ᜄ(A_0, A_1);
	}

	// Token: 0x06002723 RID: 10019 RVA: 0x001649CC File Offset: 0x001639CC
	private void ᜄ(XmlReader A_0, TextBoxShapeBase A_1)
	{
		int num = 4;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				goto IL_004D;
			case 1:
				goto IL_00D8;
			case 2:
				if (true)
				{
				}
				break;
			case 3:
				goto IL_004B;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004D;
				default:
					goto IL_010C;
				}
				break;
			case 5:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("唹䰻弽⌿⭁ぃ㽅", num)))
				{
					num2 = 6;
					continue;
				}
				goto IL_0121;
			case 6:
				A_1.Fill.Transparency = 1.0 - this.ᜇ(A_0.Value);
				num2 = 1;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num2 = 0;
			continue;
			IL_004D:
			A_1.Fill.FillType = ShapeFillType.SolidColor;
			num2 = 5;
		}
		IL_004B:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻弽\u243f❁㙃", num));
		IL_00D8:
		goto IL_0121;
		IL_010C:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("丹夻䘽㐿A⭃㹅", num));
		IL_0121:
		A_0.MoveToElement();
		A_0.Skip();
	}

	// Token: 0x06002724 RID: 10020 RVA: 0x00164B08 File Offset: 0x00163B08
	private void ᜃ(XmlReader A_0, TextBoxShapeBase A_1)
	{
		int num = 5;
		int num2 = 0;
		for (;;)
		{
			string text;
			switch (num2)
			{
			case 1:
				goto IL_007C;
			case 2:
				num2 = 5;
				continue;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00CB;
				default:
				{
					if (false)
					{
					}
					if (A_1 == null)
					{
						num2 = 7;
						continue;
					}
					A_1.Fill.FillType = ShapeFillType.Gradient;
					text = null;
					A_1.Fill.GradientColorType = this.ᜀ(A_0, out text);
					GradientColorType gradientColorType = A_1.Fill.GradientColorType;
					if (true)
					{
					}
					num2 = 4;
					continue;
				}
				}
				break;
			case 4:
			{
				GradientColorType gradientColorType;
				switch (gradientColorType)
				{
				case GradientColorType.OneColor:
					A_1.Fill.BackColor = A_1.FillColor;
					A_1.Fill.GradientDegree = this.ᜆ(text);
					num2 = 1;
					continue;
				case GradientColorType.TwoColor:
				{
					OColor ocolor = this.ᜈ(text);
					A_1.Fill.BackColor = A_1.FillColor;
					A_1.Fill.ForeColor = ocolor.ᜁ(A_1.Workbook);
					num2 = 8;
					continue;
				}
				case GradientColorType.Preset:
					goto IL_00CB;
				default:
					num2 = 2;
					continue;
				}
				break;
			}
			case 5:
				goto IL_0089;
			case 6:
				goto IL_004C;
			case 7:
				goto IL_00C6;
			case 8:
				goto IL_0146;
			case 9:
				goto IL_00F2;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 3;
			continue;
			IL_00CB:
			A_1.Fill.PresetGradient(this.ᜅ(text));
			num2 = 9;
		}
		IL_004C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
		IL_007C:
		IL_0089:
		goto IL_01BF;
		IL_00C6:
		throw new ArgumentNullException(RecordTableEnumerator.b("伺堼䜾㕀ł⩄㽆", num));
		IL_00F2:
		IL_0146:
		IL_01BF:
		this.ᜂ(A_0, A_1);
	}

	// Token: 0x06002725 RID: 10021 RVA: 0x00164CDC File Offset: 0x00163CDC
	private void ᜂ(XmlReader A_0, TextBoxShapeBase A_1, RelationsCollection A_2)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			string text;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_0197;
				case 2:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䨽⤿㙁⡃⍅", num), RecordTableEnumerator.b("䬽㈿ⱁ繃㕅⭇≉⥋⍍ㅏ⅑祓㭕ㅗ㥙⹛ㅝ\u135fൡɣብ䕧३\u036b\u036d䩯ᵱታၵᅷ\u1979\u197b䑽\uef7f\ue481\ue283\uef85\ueb87\uef89", num)))
					{
						num2 = 5;
						continue;
					}
					goto IL_0071;
				case 3:
					goto IL_0153;
				case 4:
					goto IL_006C;
				case 5:
					goto IL_01AD;
				case 6:
					goto IL_0071;
				case 7:
					if (A_1 == null)
					{
						num2 = 3;
						continue;
					}
					num2 = 11;
					continue;
				case 8:
					if (A_1.Fill.Texture == GradientTextureType.UserDefined)
					{
						num2 = 9;
						continue;
					}
					goto IL_0286;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01AD;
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
				case 10:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䰽┿⹁ⵃ≅", num), RecordTableEnumerator.b("䬽㈿ⱁ繃㕅⭇≉⥋⍍ㅏ⅑祓㭕ㅗ㥙⹛ㅝ\u135fൡɣብ䕧३\u036b\u036d䩯ᵱታၵᅷ\u1979\u197b䑽\uef7f\ue481\ue283\uef85\ueb87\uef89", num)))
					{
						num2 = 1;
						continue;
					}
					goto IL_0286;
				case 11:
					if (A_2 == null)
					{
						num2 = 12;
						continue;
					}
					text = RecordTableEnumerator.b("圽ⴿ⍁⍃⍅", num);
					num2 = 2;
					continue;
				case 12:
					goto IL_025C;
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 7;
				continue;
				IL_0071:
				A_1.Fill.FillType = ShapeFillType.Texture;
				A_1.Fill.Texture = this.ᜃ(text);
				num2 = 8;
				continue;
				IL_01AD:
				text = A_0.Value;
				num2 = 6;
			}
			IL_006C:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⍁⁃⍅㩇", num));
			IL_0153:
			throw new ArgumentNullException(RecordTableEnumerator.b("䨽┿㩁ぃх❇㉉", num));
			IL_0197:
			sprវ sprវ = A_1.ParentWorkbook.DataHolder;
			string value = A_0.Value;
			sprᦨ sprᦨ = A_2[value];
			string text2 = A_2.ItemPath;
			int num3 = text2.LastIndexOf('/');
			text2 = text2.Substring(0, num3);
			num3 = text2.LastIndexOf('/');
			text2 = text2.Substring(0, num3);
			text2 = sprវ.ᜀ(text2, sprᦨ.ᜂ());
			Image image = sprវ.ᜋ(text2);
			A_1.Fill.CustomTexture(image, text);
			return;
			IL_025C:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⹁╃㉅ⅇ╉≋湍㍏㵑㡓㩕㵗㥙⡛㝝ཟౡ", num));
			IL_0286:
			A_1.Fill.PresetTextured(this.ᜃ(text));
			return;
		}
		}
	}

	// Token: 0x06002726 RID: 10022 RVA: 0x00164F84 File Offset: 0x00163F84
	private void ᜁ(XmlReader A_0, TextBoxShapeBase A_1, RelationsCollection A_2)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					string text = A_0.Value;
					num2 = 8;
					continue;
				}
				case 1:
				{
					sprវ sprវ = A_1.ParentWorkbook.DataHolder;
					string value = A_0.Value;
					sprᦨ sprᦨ = A_2[value];
					string text2 = A_2.ItemPath;
					int num3 = text2.LastIndexOf('/');
					text2 = text2.Substring(0, num3);
					num3 = text2.LastIndexOf('/');
					text2 = text2.Substring(0, num3);
					text2 = sprវ.ᜀ(text2, sprᦨ.ᜂ());
					sprវ.ᜋ(text2);
					A_1.Fill.Patterned(A_1.Fill.Pattern);
					num2 = 10;
					continue;
				}
				case 2:
					goto IL_02EB;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0079;
					default:
						goto IL_013A;
					}
					break;
				case 5:
					goto IL_0074;
				case 6:
					if (A_1 == null)
					{
						num2 = 4;
						continue;
					}
					num2 = 7;
					continue;
				case 7:
				{
					if (A_2 == null)
					{
						num2 = 2;
						continue;
					}
					string text = RecordTableEnumerator.b("唻匽ℿ╁⅃", num);
					num2 = 11;
					continue;
				}
				case 8:
					goto IL_0079;
				case 9:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("弻儽ⰿⵁ㙃瑅", num)))
					{
						num2 = 14;
						continue;
					}
					goto IL_0145;
				case 10:
					goto IL_028B;
				case 11:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䠻圽㐿⹁⅃", num), RecordTableEnumerator.b("䤻䰽⸿硁㝃╅⁇⽉⅋⽍⍏网㥓㽕㭗⡙㍛ⵝཟѡ\u1063䭥୧թū呭Ὧᑱታή᭷ό䙻ᅽ\ue67f\ue481\ued83\ue585\ued87", num)))
					{
						num2 = 0;
						continue;
					}
					goto IL_0079;
				case 12:
					goto IL_0145;
				case 13:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("主嬽ⰿ⭁⁃", num), RecordTableEnumerator.b("䤻䰽⸿硁㝃╅⁇⽉⅋⽍⍏网㥓㽕㭗⡙㍛ⵝཟѡ\u1063䭥୧թū呭Ὧᑱታή᭷ό䙻ᅽ\ue67f\ue481\ued83\ue585\ued87", num)))
					{
						num2 = 1;
						continue;
					}
					goto IL_02ED;
				case 14:
				{
					OColor ocolor = this.ᜈ(A_0.Value);
					A_1.Fill.BackColor = A_1.FillColor;
					A_1.Fill.ForeColor = ocolor.ᜁ(A_1.Workbook);
					A_1.Fill.FillType = ShapeFillType.Pattern;
					string text;
					A_1.Fill.Pattern = this.ᜂ(text);
					num2 = 12;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				num2 = 6;
				continue;
				IL_0079:
				num2 = 9;
				continue;
				IL_0145:
				num2 = 13;
			}
			IL_0074:
			throw new ArgumentNullException(RecordTableEnumerator.b("主嬽ℿ♁⅃㑅", num));
			IL_013A:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䠻嬽㠿㙁ك⥅ぇ", num));
			IL_028B:
			goto IL_02ED;
			IL_02EB:
			throw new ArgumentNullException(RecordTableEnumerator.b("主嬽ⰿ⍁ぃ⽅❇⑉汋ⵍ㽏㹑㡓㍕㭗⹙㕛ㅝ\u0e5f", num));
			IL_02ED:
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06002727 RID: 10023 RVA: 0x00165288 File Offset: 0x00164288
	private void ᜀ(XmlReader A_0, TextBoxShapeBase A_1, RelationsCollection A_2)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00B3;
				case 1:
				{
					if (A_2 == null)
					{
						num2 = 8;
						continue;
					}
					string text = RecordTableEnumerator.b("帶吸娺娼娾", num);
					num2 = 3;
					continue;
				}
				case 2:
				{
					string text = A_0.Value;
					num2 = 9;
					continue;
				}
				case 3:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䌶倸伺儼娾", num), RecordTableEnumerator.b("䈶䬸唺\u073c䰾≀⭂⁄⩆⡈㡊恌≎㡐げ❔㡖⩘㑚㭜⭞䱠b\u0a64੦卨Ѫ୬८ᡰ\u1072\u1074䵶ᙸᵺ᭼ᙾ\ue280\ue682", num)))
					{
						num2 = 2;
						continue;
					}
					goto IL_00B8;
				case 4:
				{
					sprវ sprវ = A_1.ParentWorkbook.DataHolder;
					string value = A_0.Value;
					sprᦨ sprᦨ = A_2[value];
					string text2 = A_2.ItemPath;
					int num3 = text2.LastIndexOf('/');
					text2 = text2.Substring(0, num3);
					num3 = text2.LastIndexOf('/');
					text2 = text2.Substring(0, num3);
					text2 = sprវ.ᜀ(text2, sprᦨ.ᜂ());
					Image image = sprវ.ᜋ(text2);
					string text;
					A_1.Fill.CustomPicture(image, text);
					num2 = 6;
					continue;
				}
				case 5:
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					num2 = 1;
					continue;
				case 6:
					goto IL_0203;
				case 8:
					goto IL_022D;
				case 9:
					goto IL_00B8;
				case 10:
					goto IL_006D;
				case 11:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("䔶尸场吼嬾", num), RecordTableEnumerator.b("䈶䬸唺\u073c䰾≀⭂⁄⩆⡈㡊恌≎㡐げ❔㡖⩘㑚㭜⭞䱠b\u0a64੦卨Ѫ୬८ᡰ\u1072\u1074䵶ᙸᵺ᭼ᙾ\ue280\ue682", num)))
					{
						num2 = 4;
						continue;
					}
					return;
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 10;
					continue;
				}
				num2 = 5;
				continue;
				IL_00B8:
				num2 = 11;
			}
			IL_006D:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0203:
				return;
			default:
				if (false)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("䔶尸娺夼娾㍀", num));
			}
			IL_00B3:
			throw new ArgumentNullException(RecordTableEnumerator.b("䌶尸䌺䤼紾⹀㭂", num));
			IL_022D:
			throw new ArgumentNullException(RecordTableEnumerator.b("䔶尸场尼䬾⡀ⱂ⭄杆⩈⑊⅌⍎㑐げ⅔㹖㙘㕚", num));
		}
		}
	}

	// Token: 0x06002728 RID: 10024 RVA: 0x001654DC File Offset: 0x001644DC
	private void ᜂ(XmlReader A_0, TextBoxShapeBase A_1)
	{
		int num = 9;
		int num2 = 28;
		for (;;)
		{
			IL_0016:
			int num3;
			int num4;
			switch (num2)
			{
			case 0:
				A_1.Fill.TransparencyFrom = this.ᜇ(A_0.Value);
				num2 = 16;
				continue;
			case 1:
				num3 = A_0.ReadContentAsInt();
				num2 = 29;
				continue;
			case 2:
				num2 = 8;
				continue;
			case 3:
				return;
			case 4:
				if (num4 != -135)
				{
					num2 = 2;
					continue;
				}
				goto IL_02A8;
			case 5:
				if (this.ᜀ())
				{
					num2 = 18;
					continue;
				}
				goto IL_03E8;
			case 6:
				if (A_1 == null)
				{
					num2 = 23;
					continue;
				}
				num3 = 0;
				num2 = 17;
				continue;
			case 7:
				goto IL_00AD;
			case 8:
				if (num4 != -90)
				{
					num2 = 3;
					continue;
				}
				goto IL_02B5;
			case 9:
				if (A_0.NodeType != XmlNodeType.EndElement)
				{
					num2 = 31;
					continue;
				}
				goto IL_0145;
			case 10:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("夾⹀⁂い㑆", num)))
				{
					num2 = 13;
					continue;
				}
				goto IL_01DF;
			case 11:
				A_1.Fill.TransparencyTo = this.ᜇ(A_0.Value);
				num2 = 14;
				continue;
			case 12:
				num2 = 21;
				continue;
			case 13:
				A_1.Fill.GradientVariant = this.ᜄ(A_0.Value);
				num2 = 25;
				continue;
			case 14:
				goto IL_0323;
			case 15:
				if (num4 <= -90)
				{
					num2 = 27;
					continue;
				}
				num2 = 20;
				continue;
			case 16:
				goto IL_00C0;
			case 17:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("倾ㅀ≂♄⹆㵈㉊", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_00C0;
			case 18:
				A_0.Read();
				num2 = 9;
				continue;
			case 19:
				if (A_0.NodeType == XmlNodeType.Whitespace)
				{
					num2 = 26;
					continue;
				}
				goto IL_01D2;
			case 20:
				if (num4 != -45)
				{
					num2 = 12;
					continue;
				}
				num2 = 5;
				continue;
			case 21:
				if (num4 != 0)
				{
					num2 = 30;
					continue;
				}
				goto IL_00B2;
			case 22:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("帾⽀⑂⥄≆", num)))
				{
					num2 = 1;
					continue;
				}
				goto IL_02C2;
			case 23:
				goto IL_0373;
			case 24:
				while (A_0.MoveToAttribute(RecordTableEnumerator.b("倾筀ⱂ㕄♆⩈≊㥌㙎捐", num)))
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
						num2 = 11;
						goto IL_0016;
					}
				}
				goto IL_0323;
			case 25:
				goto IL_01DF;
			case 26:
				goto IL_039B;
			case 27:
				num2 = 4;
				continue;
			case 29:
				goto IL_02C2;
			case 30:
				return;
			case 31:
				num2 = 19;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 7;
				continue;
			}
			num2 = 6;
			continue;
			IL_00C0:
			num2 = 24;
			continue;
			IL_01DF:
			num2 = 22;
			continue;
			IL_02C2:
			num4 = num3;
			if (true)
			{
			}
			num2 = 15;
			continue;
			IL_0323:
			num2 = 10;
		}
		IL_00AD:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴾⑀≂⅄≆㭈", num));
		IL_00B2:
		A_1.Fill.GradientStyle = GradientStyleType.Horizontal;
		return;
		IL_0145:
		A_1.Fill.GradientStyle = GradientStyleType.From_Center;
		return;
		IL_01D2:
		A_1.Fill.GradientStyle = GradientStyleType.From_Corner;
		return;
		IL_02A8:
		A_1.Fill.GradientStyle = GradientStyleType.Diagonl_Up;
		return;
		IL_02B5:
		A_1.Fill.GradientStyle = GradientStyleType.Vertical;
		return;
		IL_0373:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬾⑀㭂ㅄՆ♈㍊", num));
		IL_039B:
		goto IL_0145;
		IL_03E8:
		A_1.Fill.GradientStyle = GradientStyleType.Diagonl_Down;
	}

	// Token: 0x06002729 RID: 10025 RVA: 0x001658E0 File Offset: 0x001648E0
	private void ᜁ(XmlReader A_0, TextBoxShapeBase A_1, RelationsCollection A_2, string A_3)
	{
		int num = 18;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					num2 = 9;
					continue;
				}
				num2 = 2;
				continue;
			case 1:
				goto IL_01AA;
			case 2:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⹇⍉⁋≍\u244f⭑\u2453㍕", num)))
				{
					num2 = 1;
					continue;
				}
				num2 = 11;
				continue;
			case 3:
				A_1.Line.DashStyle = this.ᜁ(A_0.Value);
				num2 = 8;
				continue;
			case 4:
				goto IL_0054;
			case 5:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⑇⍉≋⭍⍏♑ⵓ㩕㵗", num)))
				{
					num2 = 7;
					continue;
				}
				goto IL_01C3;
			case 7:
				goto IL_00E2;
			case 8:
				goto IL_00B3;
			case 9:
				goto IL_00AE;
			case 10:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E2;
				default:
					goto IL_016B;
				}
				break;
			case 11:
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("ⱇ⭉㽋♍⍏♑ⵓ㩕㵗", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_00B3;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			num2 = 0;
			continue;
			IL_00B3:
			num2 = 5;
			continue;
			IL_00E2:
			A_1.Line.Style = this.ᜀ(A_0.Value);
			num2 = 10;
		}
		IL_0054:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩇⽉ⵋ⩍㕏⁑", num));
		IL_00AE:
		throw new ArgumentNullException(RecordTableEnumerator.b("㱇⽉㑋㩍\u124f㵑ⱓ", num));
		IL_016B:
		if (false)
		{
		}
		if (true)
		{
		}
		goto IL_01C3;
		IL_01AA:
		A_1.Line.HasPattern = true;
		this.ᜀ(A_0, A_1, A_2, A_3);
		return;
		IL_01C3:
		A_0.MoveToElement();
		A_0.Skip();
	}

	// Token: 0x0600272A RID: 10026 RVA: 0x00165AC0 File Offset: 0x00164AC0
	private void ᜀ(XmlReader A_0, TextBoxShapeBase A_1, RelationsCollection A_2, string A_3)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 10;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F5;
					default:
						goto IL_013D;
					}
					break;
				case 1:
					goto IL_00B1;
				case 2:
					goto IL_01D1;
				case 3:
					goto IL_00F5;
				case 4:
					goto IL_01F1;
				case 5:
					if (A_2 == null)
					{
						num2 = 4;
						continue;
					}
					num2 = 7;
					continue;
				case 6:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("㈿❁⡃⽅ⱇ", num), RecordTableEnumerator.b("㔿ぁ⩃籅㭇⥉\u244b⭍㵏㍑❓筕㕗㍙㽛ⱝཟᅡ\u0b63eᱧ䝩ཫŭᵯ䡱\u1b73ၵṷ፹ύ᭽멿\ued81\ue283\ue085\ue187\ue989\ue98b", num)))
					{
						num2 = 3;
						continue;
					}
					return;
				case 7:
					if (A_3 == null)
					{
						num2 = 0;
						continue;
					}
					num2 = 6;
					continue;
				case 8:
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					num2 = 5;
					continue;
				case 9:
					goto IL_0069;
				case 10:
					if (true)
					{
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 9;
					continue;
				}
				num2 = 8;
				continue;
				IL_00F5:
				sprវ sprវ = A_1.ParentWorkbook.DataHolder;
				string value = A_0.Value;
				sprᦨ sprᦨ = A_2[value];
				string text = A_2.ItemPath;
				int num3 = text.LastIndexOf('/');
				text = text.Substring(0, num3);
				num3 = text.LastIndexOf('/');
				text = text.Substring(0, num3);
				text = sprវ.ᜀ(text, sprᦨ.ᜂ());
				sprវ.ᜋ(text);
				this.ᜀ((long)sprវ.ᜀ(sprᦨ, A_3, false).Length);
				num2 = 2;
			}
			IL_0069:
			throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁╃≅ⵇ㡉", num));
			IL_00B1:
			throw new ArgumentNullException(RecordTableEnumerator.b("㐿❁㱃㉅\u0a47╉㑋", num));
			IL_013D:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁㝃⥅㵇㡉⽋⭍灏≑㕓≕し", num));
			IL_01D1:
			return;
			IL_01F1:
			throw new ArgumentNullException(RecordTableEnumerator.b("㈿❁⡃❅㱇⍉⍋⁍灏ㅑ㭓㩕㑗㽙㽛⩝य़ൡ\u0a63", num));
		}
		}
	}

	// Token: 0x0600272B RID: 10027 RVA: 0x00165CD8 File Offset: 0x00164CD8
	private void ᜁ(XmlReader A_0, TextBoxShapeBase A_1)
	{
		int num = 3;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_008B;
			case 1:
				if (A_1 == null)
				{
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				goto IL_00A1;
			case 3:
				goto IL_005A;
			}
			if (A_0 == null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				if (false)
				{
				}
				num2 = 3;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_005A:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬸帺尼嬾⑀ㅂ", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("䴸帺䔼䬾\u0340ⱂ㵄", num));
		IL_00A1:
		string value = A_0.Value;
		Dictionary<string, string> dictionary = base.SplitStyle(value);
		this.ᜀ(A_1, dictionary);
	}

	// Token: 0x0600272C RID: 10028 RVA: 0x00165DA0 File Offset: 0x00164DA0
	protected virtual void ᜀ(TextBoxShapeBase A_0, Dictionary<string, string> A_1)
	{
		int num = 8;
		int num2 = 3;
		for (;;)
		{
			string text;
			switch (num2)
			{
			case 0:
				num2 = 1;
				continue;
			case 1:
				if (text == RecordTableEnumerator.b("嘽⤿♁⁃⍅♇", num))
				{
					goto IL_009A;
				}
				goto IL_00A4;
			case 2:
				goto IL_007A;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009A;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 4:
				A_0.Visible = false;
				num2 = 2;
				continue;
			}
			if (A_1.TryGetValue(RecordTableEnumerator.b("䠽⤿ㅁⵃ⑅ⅇ♉╋㩍⥏", num), out text))
			{
				num2 = 0;
				continue;
			}
			break;
			IL_009A:
			num2 = 4;
		}
		IL_007A:
		IL_00A4:
		if (true)
		{
		}
	}

	// Token: 0x0600272D RID: 10029 RVA: 0x00165E64 File Offset: 0x00164E64
	private void ᜁ(TextBoxShapeBase A_0, Dictionary<string, string> A_1)
	{
		int num = 9;
		int num2 = 12;
		for (;;)
		{
			TextRotationType textRotationType;
			switch (num2)
			{
			case 0:
				goto IL_013E;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0071;
				default:
				{
					if (false)
					{
					}
					string text;
					if (text == RecordTableEnumerator.b("䬾⹀㍂桄㍆♈晊⽌⁎═❒㩔㩖", num))
					{
						num2 = 3;
						continue;
					}
					num2 = 8;
					continue;
				}
				}
				break;
			case 2:
			{
				string text2;
				if (text2 == RecordTableEnumerator.b("䤾⑀ㅂㅄ⹆⩈⩊⅌", num))
				{
					num2 = 10;
					continue;
				}
				return;
			}
			case 3:
				textRotationType = TextRotationType.TopToBottom;
				num2 = 7;
				continue;
			case 4:
				num2 = 2;
				continue;
			case 5:
				textRotationType = TextRotationType.CounterClockwise;
				num2 = 14;
				continue;
			case 6:
				goto IL_010A;
			case 7:
				goto IL_013E;
			case 8:
			{
				string text;
				if (text == RecordTableEnumerator.b("崾⹀㝂ㅄ⡆⑈晊㥌⁎籐❒㩔❖", num))
				{
					num2 = 5;
					continue;
				}
				textRotationType = TextRotationType.Clockwise;
				num2 = 0;
				continue;
			}
			case 9:
				goto IL_0071;
			case 10:
				goto IL_00A1;
			case 11:
			{
				string text;
				if (text == null)
				{
					num2 = 4;
					continue;
				}
				goto IL_00A1;
			}
			case 13:
				return;
			case 14:
				goto IL_013E;
			case 15:
			{
				if (A_1 == null)
				{
					num2 = 6;
					continue;
				}
				if (true)
				{
				}
				string text;
				A_1.TryGetValue(RecordTableEnumerator.b("刾㉀ⱂ桄⭆⡈㉊≌㩎═繒㍔㭖㙘ⱚ灜㹞ൠᝢ", num), out text);
				string text2;
				A_1.TryGetValue(RecordTableEnumerator.b("匾\u2040㩂⩄㉆㵈晊⭌⍎㹐\u2452", num), out text2);
				num2 = 11;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 9;
				continue;
			}
			num2 = 15;
			continue;
			IL_00A1:
			num2 = 1;
			continue;
			IL_013E:
			A_0.TextRotation = textRotationType;
			num2 = 13;
		}
		IL_0071:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬾⑀㭂ㅄՆ♈㍊", num));
		IL_010A:
		throw new ArgumentNullException(RecordTableEnumerator.b("嬾⡀⁂ㅄᝆ㭈⑊㵌⩎⍐❒㱔㉖⩘", num));
	}

	// Token: 0x0600272E RID: 10030 RVA: 0x00166074 File Offset: 0x00165074
	private ShapeFillType ᜊ(string A_0)
	{
		int num = 1;
		Dictionary<string, ShapeFillType> dictionary;
		for (;;)
		{
			IL_004B:
			dictionary = new Dictionary<string, ShapeFillType>();
			dictionary.Add(RecordTableEnumerator.b("倶䬸娺夼嘾⑀ⵂㅄ", num), ShapeFillType.Gradient);
			dictionary.Add(RecordTableEnumerator.b("倶䬸娺夼嘾⑀ⵂㅄᕆ⡈⽊\u244c⹎㵐", num), ShapeFillType.Gradient);
			dictionary.Add(RecordTableEnumerator.b("䜶堸伺䤼娾㍀ⵂ", num), ShapeFillType.Pattern);
			dictionary.Add(RecordTableEnumerator.b("儶䬸娺值娾", num), ShapeFillType.Picture);
			dictionary.Add(RecordTableEnumerator.b("䌶倸场堼", num), ShapeFillType.Texture);
			dictionary.Add(RecordTableEnumerator.b("䐶嘸场吼嬾", num), ShapeFillType.SolidColor);
			for (;;)
			{
				IL_00CF:
				int num2 = 1;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00CF;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						switch (num2)
						{
						case 0:
							this.ᜀ(true);
							num2 = 2;
							continue;
						case 1:
							if (A_0.Equals(RecordTableEnumerator.b("倶䬸娺夼嘾⑀ⵂㅄᕆ⡈⽊\u244c⹎㵐", num)))
							{
								num2 = 0;
								continue;
							}
							goto IL_0111;
						case 2:
							goto IL_010F;
						}
						goto IL_004B;
					}
				}
			}
		}
		IL_010F:
		IL_0111:
		return dictionary[A_0];
	}

	// Token: 0x0600272F RID: 10031 RVA: 0x0016619C File Offset: 0x0016519C
	private byte ᜉ(string A_0)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return 3;
			case 1:
				return 1;
			case 2:
				if (true)
				{
				}
				if (A_0.Contains('#'.ToString()))
				{
					num = 0;
					continue;
				}
				return 2;
			}
			if (A_0.Contains('['.ToString()))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				if (false)
				{
				}
				num = 1;
			}
			else
			{
				num = 2;
			}
		}
		return 1;
	}

	// Token: 0x06002730 RID: 10032 RVA: 0x00166240 File Offset: 0x00165240
	private OColor ᜈ(string A_0)
	{
		for (;;)
		{
			IL_0014:
			byte b = this.ᜉ(A_0);
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 1:
					goto IL_00C2;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0014;
					}
					if (false)
					{
					}
					switch (b)
					{
					case 1:
						goto IL_0082;
					case 2:
						goto IL_00CC;
					case 3:
						goto IL_0068;
					default:
						num = 0;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_0068:
		return new OColor(ColorType.RGB, int.Parse(this.ᜀ(A_0, false), NumberStyles.HexNumber, null));
		IL_0082:
		return new OColor(ColorType.Known, Convert.ToInt32(A_0.Split(new char[] { '[' })[1].Split(new char[] { ']' })[0]));
		IL_00C2:
		if (true)
		{
		}
		return new OColor(ColorType.RGB, 1);
		IL_00CC:
		return new OColor(spr\u1D39.ᜀ(A_0));
	}

	// Token: 0x06002731 RID: 10033 RVA: 0x0016632C File Offset: 0x0016532C
	private double ᜇ(string A_0)
	{
		int num = 0;
		while (!A_0.EndsWith(RecordTableEnumerator.b("倵", num)))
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
				return Convert.ToDouble(A_0);
			}
		}
		if (true)
		{
		}
		A_0 = this.ᜀ(A_0, true);
		return Convert.ToDouble(A_0) / 65536.0;
	}

	// Token: 0x06002732 RID: 10034 RVA: 0x001663AC File Offset: 0x001653AC
	private string ᜀ(string A_0, bool A_1)
	{
		for (;;)
		{
			if (true)
			{
			}
			if (!A_1)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0036;
			}
		}
		return A_0.Remove(0, 1);
		IL_0036:
		if (false)
		{
		}
		return A_0.Remove(A_0.Length - 1);
	}

	// Token: 0x06002733 RID: 10035 RVA: 0x00166404 File Offset: 0x00165404
	private GradientColorType ᜀ(XmlReader A_0, out string A_1)
	{
		int num = 10;
		int num2 = 0;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00EF;
			default:
				if (false)
				{
				}
				switch (num2)
				{
				case 1:
					return GradientColorType.OneColor;
				case 2:
					if (A_1.StartsWith(RecordTableEnumerator.b("☿⭁⡃⩅", num)))
					{
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					return GradientColorType.TwoColor;
				case 3:
					goto IL_006B;
				case 4:
					A_1 = A_0.Value;
					num2 = 2;
					continue;
				case 5:
					if (A_0.MoveToAttribute(RecordTableEnumerator.b("⌿ⵁ⡃⥅㩇硉", num)))
					{
						num2 = 4;
						continue;
					}
					goto IL_00EF;
				}
				if (A_0.MoveToAttribute(RecordTableEnumerator.b("⌿ⵁ⡃⥅㩇㥉", num)))
				{
					num2 = 3;
				}
				else
				{
					num2 = 5;
				}
				break;
			}
		}
		IL_006B:
		A_1 = A_0.Value;
		return GradientColorType.Preset;
		IL_00EF:
		A_1 = RecordTableEnumerator.b("☿⭁⡃⩅桇⹉ⵋ㱍㭏㝑㩓繕桗獙", num);
		return GradientColorType.OneColor;
	}

	// Token: 0x06002734 RID: 10036 RVA: 0x00166514 File Offset: 0x00165514
	private double ᜆ(string A_0)
	{
		int num = 12;
		int num2 = 2;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				double num3;
				return num3;
			}
			default:
				if (false)
				{
				}
				switch (num2)
				{
				case 0:
				{
					double num3;
					return num3;
				}
				case 1:
				{
					if (A_0.Contains(RecordTableEnumerator.b("⑁ⵃ⩅⑇橉⁋❍㝏㩑⁓㍕㙗", num)))
					{
						num2 = 4;
						continue;
					}
					double num3 = (num3 - 0.5) / 255.0;
					num2 = 5;
					continue;
				}
				case 3:
					goto IL_0060;
				case 4:
				{
					double num3;
					num3 /= 255.0;
					num2 = 0;
					continue;
				}
				case 5:
				{
					double num3;
					return num3;
				}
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
					double num3 = XmlConvert.ToDouble(A_0.Split(new char[] { '(' })[1].Split(new char[] { ')' })[0]);
					num2 = 1;
				}
				break;
			}
		}
		IL_0060:
		throw new ArgumentNullException(RecordTableEnumerator.b("♁⅃ⅅ㩇⽉⥋", num));
	}

	// Token: 0x06002735 RID: 10037 RVA: 0x00166640 File Offset: 0x00165640
	private GradientPresetType ᜅ(string A_0)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			GradientPresetType[] array;
			int num2;
			for (;;)
			{
				IL_0054:
				array = new GradientPresetType[]
				{
					GradientPresetType.GradEarlySunset,
					GradientPresetType.GradLateSunset,
					GradientPresetType.GradNightfall,
					GradientPresetType.GradDaybreak,
					GradientPresetType.GradHorizon,
					GradientPresetType.GradDesert,
					GradientPresetType.GradOcean,
					GradientPresetType.GradCalmWater,
					GradientPresetType.GradFire,
					GradientPresetType.GradFog,
					GradientPresetType.GradMoss,
					GradientPresetType.GradPeacock,
					GradientPresetType.GradWheat,
					GradientPresetType.GradParchment,
					GradientPresetType.GradMahogany,
					GradientPresetType.GradRainbow,
					GradientPresetType.GradRainbow2,
					GradientPresetType.GradGold,
					GradientPresetType.GradGold2,
					GradientPresetType.GradBrass,
					GradientPresetType.GradChrome,
					GradientPresetType.GradChrome2,
					GradientPresetType.GradSilver,
					GradientPresetType.GradSapphire
				};
				ResourceManager resourceManager = new ResourceManager(RecordTableEnumerator.b("ᙄ㝆⁈㥊⡌慎ॐὒ\u0654祖མᙚᅜᡞ፠ɢŤ\u0e66౨ժᥬ", num), typeof(spr\u2316).Assembly);
				num2 = 0;
				int num3 = array.Length;
				int num4 = 2;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01A9;
					default:
						if (false)
						{
						}
						switch (num4)
						{
						case 0:
							if (num2 >= num3)
							{
								num4 = 4;
								continue;
							}
							num4 = 5;
							continue;
						case 1:
							goto IL_0189;
						case 2:
							goto IL_018B;
						case 3:
							goto IL_018B;
						case 4:
							goto IL_01A7;
						case 5:
							if (resourceManager.GetString(array[num2].ToString()).Equals(A_0))
							{
								num4 = 1;
								continue;
							}
							num2++;
							if (true)
							{
							}
							num4 = 3;
							continue;
						}
						goto IL_0054;
						IL_018B:
						num4 = 0;
						break;
					}
				}
			}
			IL_0189:
			return array[num2];
			IL_01A7:
			IL_01A9:
			throw new IndexOutOfRangeException(RecordTableEnumerator.b("ᕄ㕆ⱈ㡊⡌㭎≐", num));
		}
		}
	}

	// Token: 0x06002736 RID: 10038 RVA: 0x0016680C File Offset: 0x0016580C
	private ExcelPatternType ᜀ(long A_0)
	{
		int num = 4;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		throw new NotImplementedException(RecordTableEnumerator.b("䨹崻䨽㐿❁㙃⡅", num));
	}

	// Token: 0x06002737 RID: 10039 RVA: 0x00166864 File Offset: 0x00165864
	private GradientVariantsType ᜄ(string A_0)
	{
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return GradientVariantsType.ShadingVariants2;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				int num = Convert.ToInt32(this.ᜀ(A_0, true));
				int num2 = num;
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (num2 != -50)
						{
							num3 = 5;
							continue;
						}
						return GradientVariantsType.ShadingVariants4;
					case 1:
						if (num2 == 100)
						{
							num3 = 2;
							continue;
						}
						return GradientVariantsType.ShadingVariants2;
					case 2:
						return GradientVariantsType.ShadingVariants1;
					case 3:
						num3 = 1;
						continue;
					case 4:
						if (num2 != 50)
						{
							num3 = 3;
							continue;
						}
						return GradientVariantsType.ShadingVariants3;
					case 5:
						num3 = 4;
						continue;
					}
					break;
				}
				break;
			}
			}
		}
		return GradientVariantsType.ShadingVariants3;
	}

	// Token: 0x06002738 RID: 10040 RVA: 0x00166924 File Offset: 0x00165924
	private GradientTextureType ᜃ(string A_0)
	{
		GradientTextureType gradientTextureType;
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
			A_0 = A_0.Replace(' ', '_');
			try
			{
				gradientTextureType = (GradientTextureType)Enum.Parse(typeof(GradientTextureType), A_0, true);
			}
			catch (Exception)
			{
				gradientTextureType = GradientTextureType.UserDefined;
			}
			break;
		}
		return gradientTextureType;
	}

	// Token: 0x06002739 RID: 10041 RVA: 0x0016699C File Offset: 0x0016599C
	private GradientPatternType ᜂ(string A_0)
	{
		int num = 11;
		if (true)
		{
		}
		GradientPatternType gradientPatternType;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			A_0 = RecordTableEnumerator.b("ㅀ≂ㅄᡆ", num) + A_0.Replace(' ', '_');
			try
			{
				gradientPatternType = (GradientPatternType)Enum.Parse(typeof(GradientPatternType), A_0, true);
			}
			catch (Exception)
			{
				gradientPatternType = GradientPatternType.Pat10Percent;
			}
			break;
		}
		return gradientPatternType;
	}

	// Token: 0x0600273A RID: 10042 RVA: 0x00166A30 File Offset: 0x00165A30
	private ShapeDashLineStyleType ᜁ(string A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0090;
			case 1:
				if (!char.IsDigit(A_0[0]))
				{
					num = 0;
					continue;
				}
				return ShapeDashLineStyleType.DottedRound;
			case 3:
				goto IL_006F;
			case 4:
				spr\u2316.ᜁ();
				num = 3;
				continue;
			}
			IL_002E:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_002E;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				if (spr\u2316.ᜏ == null)
				{
					num = 4;
					continue;
				}
				break;
			}
			IL_006F:
			num = 1;
		}
		IL_0090:
		return spr\u2316.ᜏ[A_0];
	}

	// Token: 0x0600273B RID: 10043 RVA: 0x00166AE4 File Offset: 0x00165AE4
	private ShapeLineStyleType ᜀ(string A_0)
	{
		for (;;)
		{
			IL_0000:
			int num = 0;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0000;
				default:
					if (false)
					{
					}
					switch (num)
					{
					case 1:
						spr\u2316.ᜂ();
						num = 2;
						continue;
					case 2:
						goto IL_0060;
					}
					if (spr\u2316.ᜎ != null)
					{
						goto IL_006A;
					}
					num = 1;
					break;
				}
			}
		}
		IL_0060:
		if (true)
		{
		}
		IL_006A:
		return spr\u2316.ᜎ[A_0];
	}

	// Token: 0x04001353 RID: 4947
	internal const int ᜀ = 0;

	// Token: 0x04001354 RID: 4948
	internal const int ᜁ = -90;

	// Token: 0x04001355 RID: 4949
	internal const int ᜂ = -135;

	// Token: 0x04001356 RID: 4950
	internal const int ᜃ = -45;

	// Token: 0x04001357 RID: 4951
	private const byte ᜄ = 1;

	// Token: 0x04001358 RID: 4952
	private const byte ᜅ = 2;

	// Token: 0x04001359 RID: 4953
	private const byte ᜆ = 3;

	// Token: 0x0400135A RID: 4954
	internal const int ᜇ = 100;

	// Token: 0x0400135B RID: 4955
	internal const int ᜈ = 50;

	// Token: 0x0400135C RID: 4956
	internal const int ᜉ = -50;

	// Token: 0x0400135D RID: 4957
	internal const string ᜊ = "pat_";

	// Token: 0x0400135E RID: 4958
	private const string ᜋ = "LINE_";

	// Token: 0x0400135F RID: 4959
	private const string ᜌ = "Patt";

	// Token: 0x04001360 RID: 4960
	private const string ᜍ = "solid";

	// Token: 0x04001361 RID: 4961
	public static Dictionary<string, ShapeLineStyleType> ᜎ;

	// Token: 0x04001362 RID: 4962
	public static Dictionary<string, ShapeDashLineStyleType> ᜏ;

	// Token: 0x04001363 RID: 4963
	private bool ᜐ;
}
