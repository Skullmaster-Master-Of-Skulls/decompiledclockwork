using System;
using System.Drawing;
using System.Text.RegularExpressions;
using Spire.CompoundFile.Doc;
using Spire.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Fields;
using Spire.Doc.Formatting;
using Spire.Layouting;

// Token: 0x02000148 RID: 328
internal class spr\u249D : spr\u2573
{
	// Token: 0x060008D7 RID: 2263 RVA: 0x000706A8 File Offset: 0x0006F6A8
	public spr\u249D(spr\u2297 A_0, sprᴉ A_1)
	{
		int num = 19;
		this.ᜁ = new Regex(ClipboardData.b("╸ࡺ", num));
		base..ctor(A_0, A_1);
	}

	// Token: 0x060008D8 RID: 2264 RVA: 0x000706E0 File Offset: 0x0006F6E0
	public new spr\u2297 ᜅ()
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
		return this.ᜂ as spr\u2297;
	}

	// Token: 0x060008D9 RID: 2265 RVA: 0x00070728 File Offset: 0x0006F728
	internal new spr\u25E5 ᜄ()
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
		return this.ᜂ;
	}

	// Token: 0x060008DA RID: 2266 RVA: 0x0007076C File Offset: 0x0006F76C
	internal new void ᜀ(spr\u25E5 A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x060008DB RID: 2267 RVA: 0x000707B0 File Offset: 0x0006F7B0
	public override sprᦰ ᜀ(RectangleF A_0)
	{
		int num = 13;
		switch (0)
		{
		default:
			for (;;)
			{
				base.ᜃ(A_0);
				float width = A_0.Width;
				spr\u2297 spr_u = this.ᜅ();
				SizeF sizeF = spr_u.ᜀ(base.\u171E());
				int num2 = 112;
				for (;;)
				{
					float num3;
					spr\u17BA spr_u17BA;
					bool flag;
					float num4;
					float num5;
					sprḈ sprḈ;
					bool flag2;
					bool flag3;
					sprᦰ sprᦰ2;
					sprℐ sprℐ;
					bool flag4;
					float num6;
					bool flag5;
					sprᡌ sprᡌ2;
					RectangleF rectangleF3;
					spr\u17BA spr_u17BA2;
					RectangleF rectangleF5;
					bool flag6;
					bool flag7;
					RectangleF rectangleF6;
					switch (num2)
					{
					case 0:
						if (A_0.Height >= 1f)
						{
							goto IL_0ABE;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0DDB;
						default:
							if (false)
							{
							}
							num2 = 110;
							continue;
						}
						break;
					case 1:
					{
						sprᦰ sprᦰ = this.ᜀ(this.ᜅ(), sizeF, A_0, this.ᜅ.ᜇ().Width);
						num2 = 109;
						continue;
					}
					case 2:
						num2 = 216;
						continue;
					case 3:
						goto IL_1802;
					case 4:
						num2 = 188;
						continue;
					case 5:
						goto IL_0DDB;
					case 6:
						goto IL_1B19;
					case 7:
						if (num3 != 0f)
						{
							num2 = 65;
							continue;
						}
						goto IL_12D2;
					case 8:
						this.ᜀ(ref A_0, ref sizeF);
						num2 = 185;
						continue;
					case 9:
						num2 = 73;
						continue;
					case 10:
						goto IL_12D2;
					case 11:
						spr_u17BA = this.ᜅ() as spr\u17BA;
						num2 = 47;
						continue;
					case 12:
						num2 = 28;
						continue;
					case 13:
						goto IL_1A5A;
					case 14:
						num2 = 211;
						continue;
					case 15:
						if (!this.ᜂ())
						{
							num2 = 122;
							continue;
						}
						goto IL_10B9;
					case 16:
						if (num3 >= this.ᜅ.ᜆ().Height)
						{
							num2 = 220;
							continue;
						}
						goto IL_10B9;
					case 17:
						goto IL_0A18;
					case 18:
						goto IL_1A5A;
					case 19:
						if (sizeF.Height > this.ᜅ.ᜆ().Height)
						{
							num2 = 68;
							continue;
						}
						goto IL_12D2;
					case 20:
						num2 = 48;
						continue;
					case 21:
						num2 = 90;
						continue;
					case 22:
						num2 = 100;
						continue;
					case 23:
					{
						object obj;
						if ((obj as TextRange).NextSibling is FieldMark)
						{
							num2 = 4;
							continue;
						}
						goto IL_0F7B;
					}
					case 24:
						goto IL_141E;
					case 25:
						if (!((this.ᜅ() as TextRange).PreviousSibling as TextRange).Text.EndsWith(ClipboardData.b("卲", num)))
						{
							num2 = 9;
							continue;
						}
						goto IL_1D3C;
					case 26:
						goto IL_0A18;
					case 27:
						if ((((spr_u as spr\u208E).ᜂ() as TextRange).NextSibling as Break).BreakType == BreakType.LineBreak)
						{
							num2 = 128;
							continue;
						}
						goto IL_1D76;
					case 28:
					{
						Paragraph paragraph;
						if ((paragraph.Owner.Owner.Owner as Table).IsFrame)
						{
							num2 = 55;
							continue;
						}
						goto IL_0ABE;
					}
					case 29:
					{
						object obj;
						if (((obj as TextRange).PreviousSibling as FieldMark).Type == FieldMarkType.FieldSeparator)
						{
							num2 = 155;
							continue;
						}
						goto IL_0F7B;
					}
					case 30:
						num2 = 127;
						continue;
					case 31:
						num2 = 212;
						continue;
					case 32:
					{
						sprᡌ sprᡌ;
						if (sprᡌ.ᜂ().ᜁ() != TextWrappingStyle.InFrontOfText)
						{
							num2 = 168;
							continue;
						}
						goto IL_1D3C;
					}
					case 33:
						num2 = 190;
						continue;
					case 34:
						if (num3 >= this.ᜅ.ᜆ().Height)
						{
							num2 = 6;
							continue;
						}
						goto IL_0C91;
					case 35:
						num2 = 93;
						continue;
					case 36:
					{
						Section section;
						section.IsColumnsBreak = true;
						num2 = 138;
						continue;
					}
					case 37:
					{
						Paragraph paragraph;
						if (paragraph != null)
						{
							num2 = 123;
							continue;
						}
						goto IL_0ABE;
					}
					case 38:
						num2 = 183;
						continue;
					case 39:
						num2 = 156;
						continue;
					case 40:
						goto IL_08FF;
					case 41:
					{
						TextRange textRange;
						Paragraph paragraph = textRange.OwnerParagraph;
						num2 = 13;
						continue;
					}
					case 42:
						num2 = 152;
						continue;
					case 43:
						if (flag)
						{
							num2 = 222;
							continue;
						}
						goto IL_13E6;
					case 44:
						num2 = 148;
						continue;
					case 45:
						num2 = 181;
						continue;
					case 46:
					{
						sprᡌ sprᡌ;
						num4 = sprᡌ.ᜀ().X - A_0.X;
						num2 = 26;
						continue;
					}
					case 47:
						if (spr_u17BA != null)
						{
							num2 = 95;
							continue;
						}
						goto IL_1AD7;
					case 48:
						if (num5 <= sprḈ.ᜃ.ᜂ())
						{
							num2 = 226;
							continue;
						}
						goto IL_1B19;
					case 49:
					{
						object obj;
						if (((obj as TextRange).NextSibling as Field).Type != FieldType.FieldPage)
						{
							num2 = 30;
							continue;
						}
						goto IL_116C;
					}
					case 50:
					{
						sprᦰ sprᦰ;
						return sprᦰ;
					}
					case 51:
						if (flag2)
						{
							num2 = 62;
							continue;
						}
						goto IL_0C91;
					case 52:
						this.ᜅ.ᜈ();
						num2 = 162;
						continue;
					case 53:
					{
						RectangleF rectangleF;
						if (!rectangleF.IsEmpty)
						{
							num2 = 21;
							continue;
						}
						goto IL_1D3C;
					}
					case 54:
						if (spr_u is spr\u208E)
						{
							num2 = 232;
							continue;
						}
						goto IL_1D76;
					case 55:
						flag3 = true;
						num2 = 200;
						continue;
					case 56:
						goto IL_141E;
					case 57:
						if (!(this.ᜅ() is TextRange))
						{
							num2 = 147;
							continue;
						}
						goto IL_1802;
					case 58:
						if (spr_u is TextRange)
						{
							num2 = 44;
							continue;
						}
						goto IL_16B2;
					case 59:
						goto IL_0F7B;
					case 60:
						num2 = 105;
						continue;
					case 61:
						if ((this.ᜅ() as TextRange).Text.Length > 0)
						{
							num2 = 171;
							continue;
						}
						goto IL_1D3C;
					case 62:
						num2 = 88;
						continue;
					case 63:
						return sprᦰ2;
					case 64:
						if (!char.IsPunctuation(((this.ᜅ() as TextRange).PreviousSibling as TextRange).Text, ((this.ᜅ() as TextRange).PreviousSibling as TextRange).Text.Length - 1))
						{
							num2 = 141;
							continue;
						}
						goto IL_1D3C;
					case 65:
						num2 = 85;
						continue;
					case 66:
					{
						object obj;
						if ((obj as Field).DocumentObjectType == DocumentObjectType.Field)
						{
							num2 = 193;
							continue;
						}
						goto IL_17D9;
					}
					case 67:
						flag4 = sprℐ.\u171E();
						goto IL_1180;
					case 68:
						num2 = 7;
						continue;
					case 69:
						num2 = 192;
						continue;
					case 70:
						if (sprḈ == null)
						{
							num2 = 39;
							continue;
						}
						goto IL_12D2;
					case 71:
						num2 = 72;
						continue;
					case 72:
					{
						sprᡌ sprᡌ;
						if (sprᡌ.ᜂ().ᜁ() != TextWrappingStyle.Behind)
						{
							num2 = 131;
							continue;
						}
						goto IL_1D3C;
					}
					case 73:
						if (((this.ᜅ() as TextRange).PreviousSibling as TextRange).Text.Length > 0)
						{
							num2 = 151;
							continue;
						}
						goto IL_1D3C;
					case 74:
						this.ᜃ = this.ᜀ(A_0, sizeF);
						num2 = 159;
						continue;
					case 75:
						num2 = 70;
						continue;
					case 76:
					{
						object obj;
						if (((obj as TextRange).NextSibling as Field).DocumentObjectType == DocumentObjectType.Field)
						{
							num2 = 87;
							continue;
						}
						goto IL_0C68;
					}
					case 77:
						num2 = 86;
						continue;
					case 78:
						num2 = 186;
						continue;
					case 79:
					{
						Paragraph paragraph = (spr_u as TextRange).OwnerParagraph;
						num2 = 199;
						continue;
					}
					case 80:
						num2 = 176;
						continue;
					case 81:
						num2 = 117;
						continue;
					case 82:
						goto IL_10B9;
					case 83:
						goto IL_0531;
					case 84:
						flag4 = false;
						goto IL_1180;
					case 85:
						if (num3 >= this.ᜅ.ᜆ().Height)
						{
							num2 = 10;
							continue;
						}
						goto IL_0C91;
					case 86:
						if (((spr_u as spr\u208E).ᜂ() as TextRange).NextSibling is Break)
						{
							num2 = 214;
							continue;
						}
						goto IL_1D76;
					case 87:
						num2 = 49;
						continue;
					case 88:
						if (sprḈ != null)
						{
							num2 = 20;
							continue;
						}
						goto IL_1B19;
					case 89:
						num2 = 25;
						continue;
					case 90:
					{
						sprᡌ sprᡌ;
						if (sprᡌ.ᜂ().ᜁ() != TextWrappingStyle.Inline)
						{
							num2 = 71;
							continue;
						}
						goto IL_1D3C;
					}
					case 91:
						if (flag2)
						{
							num2 = 120;
							continue;
						}
						goto IL_0C91;
					case 92:
						if ((spr_u as spr\u208E).ᜂ() is TextRange)
						{
							num2 = 77;
							continue;
						}
						goto IL_1D76;
					case 93:
						num6 = 0f;
						goto IL_1396;
					case 94:
						num2 = 149;
						continue;
					case 95:
						num2 = 234;
						continue;
					case 96:
						if (num3 != 0f)
						{
							num2 = 98;
							continue;
						}
						goto IL_1B19;
					case 97:
						num2 = 15;
						continue;
					case 98:
						num2 = 34;
						continue;
					case 99:
						goto IL_122A;
					case 100:
						if ((this.ᜅ() as TextRange).PreviousSibling != null)
						{
							num2 = 78;
							continue;
						}
						goto IL_1D3C;
					case 101:
					{
						TextRange textRange;
						if (textRange.OwnerParagraph != null)
						{
							num2 = 41;
							continue;
						}
						num2 = 215;
						continue;
					}
					case 102:
						flag5 = this.ᜅ().ᜀ().ᜀ();
						goto IL_14D2;
					case 103:
						num2 = 19;
						continue;
					case 104:
						if (!(this.ᜃ.ᜂ() is TextRange))
						{
							num2 = 129;
							continue;
						}
						goto IL_08FF;
					case 105:
						if ((spr_u as TextRange).OwnerParagraph != null)
						{
							num2 = 79;
							continue;
						}
						num2 = 136;
						continue;
					case 106:
						if (((spr_u as TextRange).NextSibling as Break).BreakType != BreakType.LineBreak)
						{
							num2 = 198;
							continue;
						}
						goto IL_0519;
					case 107:
					{
						object obj;
						if (obj is TextRange)
						{
							num2 = 113;
							continue;
						}
						goto IL_0F7B;
					}
					case 108:
						if (this.ᜅ() is spr\u208E)
						{
							num2 = 3;
							continue;
						}
						num2 = 236;
						continue;
					case 109:
					{
						sprᦰ sprᦰ;
						if (sprᦰ != null)
						{
							num2 = 50;
							continue;
						}
						this.ᜀ(sizeF, spr_u);
						sprᡌ2 = base.\u171E().\u171D().ᜀ(this.ᜃ.ᜁ(), this.ᜃ.ᜂ());
						num2 = 104;
						continue;
					}
					case 110:
					{
						Paragraph paragraph = null;
						num2 = 223;
						continue;
					}
					case 111:
					{
						RectangleF rectangleF2;
						if (rectangleF2.Height > 0f)
						{
							num2 = 82;
							continue;
						}
						goto IL_13E6;
					}
					case 112:
						if (spr_u is Break)
						{
							num2 = 45;
							continue;
						}
						goto IL_184B;
					case 113:
						num2 = 23;
						continue;
					case 114:
						goto IL_16B2;
					case 115:
						if (this.ᜅ() is TextRange)
						{
							num2 = 170;
							continue;
						}
						goto IL_1D3C;
					case 116:
						if (num3 != 0f)
						{
							num2 = 209;
							continue;
						}
						goto IL_0CD8;
					case 117:
					{
						object obj;
						if ((obj as Field).Type != FieldType.FieldNumPages)
						{
							num2 = 118;
							continue;
						}
						goto IL_116C;
					}
					case 118:
						goto IL_17D9;
					case 119:
						if (spr_u is TextRange)
						{
							num2 = 33;
							continue;
						}
						goto IL_122A;
					case 120:
						num2 = 208;
						continue;
					case 121:
						num2 = 58;
						continue;
					case 122:
						num2 = 116;
						continue;
					case 123:
						num2 = 133;
						continue;
					case 124:
					{
						object obj;
						if ((obj as TextRange).PreviousSibling is FieldMark)
						{
							num2 = 158;
							continue;
						}
						goto IL_0F7B;
					}
					case 125:
						goto IL_141E;
					case 126:
						goto IL_1044;
					case 127:
					{
						object obj;
						if (((obj as TextRange).NextSibling as Field).Type != FieldType.FieldNumPages)
						{
							num2 = 187;
							continue;
						}
						goto IL_116C;
					}
					case 128:
						goto IL_0519;
					case 129:
						num2 = 230;
						continue;
					case 130:
						if (rectangleF3.Width <= 0f)
						{
							num2 = 14;
							continue;
						}
						goto IL_0F7B;
					case 131:
						num2 = 32;
						continue;
					case 132:
						if (spr_u is spr\u208E)
						{
							num2 = 69;
							continue;
						}
						goto IL_1A5A;
					case 133:
					{
						Paragraph paragraph;
						if (paragraph.IsInCell)
						{
							num2 = 12;
							continue;
						}
						goto IL_0ABE;
					}
					case 134:
						goto IL_141E;
					case 135:
						if ((this.ᜆ as spr\u1DA4).ᜂ())
						{
							num2 = 142;
							continue;
						}
						goto IL_1044;
					case 136:
						if ((spr_u as TextRange).OwnerEmptyParagraph != null)
						{
							num2 = 233;
							continue;
						}
						goto IL_1A5A;
					case 137:
					{
						object obj;
						if ((obj as Field).Type != FieldType.FieldPage)
						{
							num2 = 81;
							continue;
						}
						goto IL_116C;
					}
					case 138:
						goto IL_184B;
					case 139:
						num2 = 157;
						continue;
					case 140:
					{
						TextRange textRange = (spr_u as spr\u208E).ᜂ() as TextRange;
						num2 = 101;
						continue;
					}
					case 141:
					{
						RectangleF rectangleF4 = new RectangleF(A_0.Location, sizeF);
						sprᡌ sprᡌ = base.\u171E().\u171D().ᜀ(rectangleF4, this.ᜅ());
						num2 = 115;
						continue;
					}
					case 142:
						goto IL_0600;
					case 143:
						if (spr_u17BA2 != null)
						{
							num2 = 167;
							continue;
						}
						goto IL_13E6;
					case 144:
						goto IL_1976;
					case 145:
						num2 = 218;
						continue;
					case 146:
						flag3 = true;
						num2 = 114;
						continue;
					case 147:
						num2 = 108;
						continue;
					case 148:
						if ((spr_u as TextRange).Text.Length == 1)
						{
							num2 = 2;
							continue;
						}
						goto IL_16B2;
					case 149:
						if (num3 < this.ᜅ.ᜆ().Height)
						{
							num2 = 245;
							continue;
						}
						goto IL_1AD7;
					case 150:
						num2 = 174;
						continue;
					case 151:
						num2 = 64;
						continue;
					case 152:
						if (this.ᜅ.ᜂ() != 0.0)
						{
							num2 = 52;
							continue;
						}
						goto IL_0931;
					case 153:
					{
						sprᡌ sprᡌ;
						if (A_0.X < sprᡌ.ᜀ().X)
						{
							num2 = 46;
							continue;
						}
						num4 = this.ᜅ.ᜇ().Right - sprᡌ.ᜀ().Right;
						rectangleF5.X = sprᡌ.ᜀ().Right;
						num2 = 17;
						continue;
					}
					case 154:
						if (sprᡌ2.ᜂ().ᜁ() != TextWrappingStyle.InFrontOfText)
						{
							num2 = 11;
							continue;
						}
						goto IL_1BE1;
					case 155:
						goto IL_116C;
					case 156:
						if (sizeF.Width < this.ᜅ.ᜆ().Width)
						{
							num2 = 103;
							continue;
						}
						goto IL_12D2;
					case 157:
					{
						object obj;
						if ((obj as TextRange).NextSibling is Field)
						{
							num2 = 169;
							continue;
						}
						goto IL_0C68;
					}
					case 158:
						num2 = 29;
						continue;
					case 159:
						if (this.ᜃ != null)
						{
							num2 = 144;
							continue;
						}
						goto IL_0F4A;
					case 160:
						flag6 = spr_u is Symbol;
						goto IL_13A9;
					case 161:
					{
						object obj = spr_u;
						num2 = 163;
						continue;
					}
					case 162:
						goto IL_0931;
					case 163:
					{
						object obj;
						if (obj is TextRange)
						{
							num2 = 139;
							continue;
						}
						goto IL_0C68;
					}
					case 164:
						if (sprḈ != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_1044;
					case 165:
						if (this.ᜅ() is TextRange)
						{
							num2 = 74;
							continue;
						}
						goto IL_0F4A;
					case 166:
						if (num3 != 0f)
						{
							num2 = 94;
							continue;
						}
						goto IL_1AD7;
					case 167:
						num2 = 205;
						continue;
					case 168:
						num4 = 0f;
						rectangleF5 = A_0;
						num2 = 153;
						continue;
					case 169:
						num2 = 76;
						continue;
					case 170:
					{
						sprᡌ sprᡌ;
						RectangleF rectangleF = sprᡌ.ᜀ();
						num2 = 53;
						continue;
					}
					case 171:
						num2 = 197;
						continue;
					case 172:
						num2 = 124;
						continue;
					case 173:
					{
						Section section;
						if (section != null)
						{
							num2 = 36;
							continue;
						}
						goto IL_184B;
					}
					case 174:
						if (base.\u171A().ᜇ())
						{
							num2 = 5;
							continue;
						}
						this.ᜀ = LayoutState.Breaked;
						num2 = 134;
						continue;
					case 175:
						num2 = 84;
						continue;
					case 176:
						if (sprᡌ2.ᜂ().ᜁ() != TextWrappingStyle.Inline)
						{
							num2 = 239;
							continue;
						}
						goto IL_1BE1;
					case 177:
						goto IL_1257;
					case 178:
						if (this.ᜅ() is TextRange)
						{
							num2 = 31;
							continue;
						}
						goto IL_1D3C;
					case 179:
						if (spr_u is TextRange)
						{
							num2 = 145;
							continue;
						}
						goto IL_1BB9;
					case 180:
					{
						TextRange textRange;
						Paragraph paragraph = textRange.OwnerEmptyParagraph;
						num2 = 18;
						continue;
					}
					case 181:
						if ((spr_u as Break).BreakType == BreakType.ColumnBreak)
						{
							num2 = 195;
							continue;
						}
						goto IL_184B;
					case 182:
						num2 = 206;
						continue;
					case 183:
						if (!this.ᜂ())
						{
							num2 = 217;
							continue;
						}
						goto IL_0D39;
					case 184:
						if (!flag3)
						{
							num2 = 121;
							continue;
						}
						goto IL_16B2;
					case 185:
						if (!(this.ᜆ as spr\u1DA4).ᜅ())
						{
							num2 = 219;
							continue;
						}
						goto IL_0600;
					case 186:
						if ((this.ᜅ() as TextRange).PreviousSibling is TextRange)
						{
							num2 = 89;
							continue;
						}
						goto IL_1D3C;
					case 187:
						goto IL_0C68;
					case 188:
					{
						object obj;
						if (((obj as TextRange).NextSibling as FieldMark).Type == FieldMarkType.FieldEnd)
						{
							num2 = 172;
							continue;
						}
						goto IL_0F7B;
					}
					case 189:
						if (flag2)
						{
							num2 = 75;
							continue;
						}
						goto IL_0C91;
					case 190:
						if (sizeF.Height <= this.ᜅ.ᜆ().Height)
						{
							num2 = 35;
							continue;
						}
						num2 = 231;
						continue;
					case 191:
						if (sprᡌ2.ᜂ().ᜁ() != TextWrappingStyle.Behind)
						{
							num2 = 244;
							continue;
						}
						goto IL_1BE1;
					case 192:
						if ((spr_u as spr\u208E).ᜂ() is TextRange)
						{
							num2 = 140;
							continue;
						}
						goto IL_1A5A;
					case 193:
						num2 = 137;
						continue;
					case 194:
						if (base.\u171A().ᜀ())
						{
							num2 = 42;
							continue;
						}
						goto IL_0931;
					case 195:
					{
						sizeF = new SizeF(0f, A_0.Height);
						Section section = this.ᜁ(spr_u as Break);
						num2 = 173;
						continue;
					}
					case 196:
						num2 = 210;
						continue;
					case 197:
						if (!char.IsPunctuation((this.ᜅ() as TextRange).Text, 0))
						{
							num2 = 22;
							continue;
						}
						goto IL_1D3C;
					case 198:
						goto IL_1BB9;
					case 199:
						goto IL_1A5A;
					case 200:
						goto IL_0ABE;
					case 201:
						if (this.ᜃ != null)
						{
							num2 = 235;
							continue;
						}
						goto IL_1D76;
					case 202:
						num2 = 61;
						continue;
					case 203:
						num2 = 96;
						continue;
					case 204:
					{
						object obj;
						if (obj is Field)
						{
							num2 = 242;
							continue;
						}
						goto IL_17D9;
					}
					case 205:
						if (sizeF.Height > this.ᜅ.ᜆ().Height)
						{
							num2 = 97;
							continue;
						}
						goto IL_10B9;
					case 206:
						if (sizeF.Height > this.ᜅ.ᜆ().Height)
						{
							num2 = 177;
							continue;
						}
						goto IL_0C91;
					case 207:
						goto IL_141E;
					case 208:
						if (sprḈ != null)
						{
							num2 = 196;
							continue;
						}
						goto IL_1257;
					case 209:
						num2 = 16;
						continue;
					case 210:
						if (num5 <= sprḈ.ᜃ.ᜂ())
						{
							num2 = 182;
							continue;
						}
						goto IL_1257;
					case 211:
						if (!flag3)
						{
							num2 = 161;
							continue;
						}
						goto IL_0F7B;
					case 212:
						if (!(this.ᜅ() as TextRange).Text.StartsWith(ClipboardData.b("卲", num)))
						{
							num2 = 202;
							continue;
						}
						goto IL_1D3C;
					case 213:
						goto IL_141E;
					case 214:
						num2 = 27;
						continue;
					case 215:
					{
						TextRange textRange;
						if (textRange.OwnerEmptyParagraph != null)
						{
							num2 = 180;
							continue;
						}
						goto IL_1A5A;
					}
					case 216:
						if (!base.\u171E().ᜄ((spr_u as TextRange).Text[0]))
						{
							num2 = 146;
							continue;
						}
						goto IL_16B2;
					case 217:
						num2 = 166;
						continue;
					case 218:
						if ((spr_u as TextRange).NextSibling is Break)
						{
							num2 = 225;
							continue;
						}
						goto IL_1BB9;
					case 219:
						if (true)
						{
						}
						num2 = 135;
						continue;
					case 220:
						goto IL_0CD8;
					case 221:
						if (flag3)
						{
							num2 = 1;
							continue;
						}
						num2 = 178;
						continue;
					case 222:
					{
						RectangleF rectangleF2 = this.ᜅ.ᜆ();
						num2 = 111;
						continue;
					}
					case 223:
						if (spr_u is TextRange)
						{
							num2 = 60;
							continue;
						}
						num2 = 132;
						continue;
					case 224:
						num2 = 0;
						continue;
					case 225:
						num2 = 106;
						continue;
					case 226:
						num2 = 228;
						continue;
					case 227:
						goto IL_1A5A;
					case 228:
						if (sizeF.Height > this.ᜅ.ᜆ().Height)
						{
							num2 = 203;
							continue;
						}
						goto IL_1B19;
					case 229:
						if (flag7)
						{
							num2 = 150;
							continue;
						}
						goto IL_04C4;
					case 230:
						if (this.ᜃ.ᜂ() is spr\u208E)
						{
							num2 = 40;
							continue;
						}
						goto IL_1BE1;
					case 231:
						num6 = (spr_u as TextRange).CharacterFormat.FontSize;
						goto IL_1396;
					case 232:
						num2 = 92;
						continue;
					case 233:
					{
						Paragraph paragraph = (spr_u as TextRange).OwnerEmptyParagraph;
						num2 = 227;
						continue;
					}
					case 234:
						if (sizeF.Height > this.ᜅ.ᜆ().Height)
						{
							num2 = 38;
							continue;
						}
						goto IL_0D39;
					case 235:
						num2 = 179;
						continue;
					case 236:
						flag5 = false;
						goto IL_14D2;
					case 237:
						if (!flag3)
						{
							num2 = 224;
							continue;
						}
						goto IL_0ABE;
					case 238:
						if (!rectangleF6.IsEmpty)
						{
							num2 = 80;
							continue;
						}
						goto IL_1BE1;
					case 239:
						num2 = 191;
						continue;
					case 240:
						flag6 = true;
						goto IL_13A9;
					case 241:
						if (sprℐ == null)
						{
							num2 = 175;
							continue;
						}
						num2 = 67;
						continue;
					case 242:
						num2 = 66;
						continue;
					case 243:
						if (sprᦰ2 != null)
						{
							num2 = 63;
							continue;
						}
						goto IL_1D3C;
					case 244:
						num2 = 154;
						continue;
					case 245:
						goto IL_0D39;
					}
					break;
					IL_04C4:
					this.ᜀ = LayoutState.Fitted;
					num2 = 56;
					continue;
					IL_0DDB:
					goto IL_04C4;
					IL_0519:
					this.ᜃ.ᜂ(true);
					num2 = 83;
					continue;
					IL_0600:
					(spr_u as TextRange).Text = ClipboardData.b("穲", num);
					num2 = 126;
					continue;
					IL_08FF:
					rectangleF6 = sprᡌ2.ᜀ();
					num2 = 238;
					continue;
					IL_0931:
					num5 = A_0.X + sizeF.Width;
					num3 = 0f;
					num2 = 119;
					continue;
					IL_0A18:
					sprᦰ2 = this.ᜀ(this.ᜅ(), sizeF, rectangleF5, num4);
					num2 = 243;
					continue;
					IL_0ABE:
					num2 = 184;
					continue;
					IL_0C68:
					num2 = 204;
					continue;
					IL_0C91:
					num2 = 240;
					continue;
					IL_0CD8:
					num2 = 43;
					continue;
					IL_0D39:
					this.ᜀ(spr_u17BA, this.ᜅ.ᜇ().Width);
					num2 = 213;
					continue;
					IL_0F4A:
					sprḈ = spr_u.ᜀ() as sprḈ;
					num2 = 164;
					continue;
					IL_0F7B:
					num2 = 237;
					continue;
					IL_1044:
					num2 = 194;
					continue;
					IL_10B9:
					this.ᜀ(spr_u17BA2, width);
					num2 = 24;
					continue;
					IL_116C:
					flag3 = true;
					num2 = 59;
					continue;
					IL_1180:
					flag7 = flag4;
					num2 = 229;
					continue;
					IL_122A:
					flag2 = this.ᜅ(sizeF);
					num2 = 91;
					continue;
					IL_1257:
					num2 = 51;
					continue;
					IL_12D2:
					num2 = 160;
					continue;
					IL_1396:
					num3 = num6;
					num2 = 99;
					continue;
					IL_13A9:
					flag3 = flag6;
					rectangleF3 = this.ᜅ.ᜇ();
					num2 = 130;
					continue;
					IL_13E6:
					this.ᜀ = LayoutState.NotFitted;
					this.ᜇ = sizeF.Height > this.ᜅ.ᜆ().Height;
					num2 = 207;
					continue;
					IL_141E:
					this.ᜈ();
					num2 = 201;
					continue;
					IL_14D2:
					flag = flag5;
					num2 = 143;
					continue;
					IL_16B2:
					num2 = 221;
					continue;
					IL_17D9:
					num2 = 107;
					continue;
					IL_1802:
					num2 = 102;
					continue;
					IL_184B:
					this.ᜁ(spr_u, sizeF, ref A_0);
					num2 = 165;
					continue;
					IL_1A5A:
					num2 = 37;
					continue;
					IL_1AD7:
					this.ᜀ = LayoutState.NotFitted;
					this.ᜇ = sizeF.Height > this.ᜅ.ᜆ().Height;
					num2 = 125;
					continue;
					IL_1B19:
					num2 = 189;
					continue;
					IL_1BB9:
					num2 = 54;
					continue;
					IL_1BE1:
					sprℐ = base.\u171A() as sprℐ;
					num2 = 241;
					continue;
					IL_1D3C:
					spr_u17BA2 = this.ᜅ() as spr\u17BA;
					num2 = 57;
				}
			}
			IL_0531:
			goto IL_1D76;
			IL_1976:
			return this.ᜃ;
			IL_1D76:
			return this.ᜃ;
		}
	}

	// Token: 0x060008DC RID: 2268 RVA: 0x0007253C File Offset: 0x0007153C
	private new Section ᜁ(DocumentObject A_0)
	{
		DocumentObject documentObject;
		for (;;)
		{
			documentObject = A_0.Owner;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_006B;
				case 1:
					goto IL_006D;
				case 2:
					if (documentObject is Section)
					{
						num = 0;
						continue;
					}
					documentObject = documentObject.Owner;
					num = 3;
					continue;
				case 3:
					goto IL_006D;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0075;
					default:
						goto IL_00A1;
					}
					break;
				case 5:
					goto IL_0075;
				}
				break;
				IL_0075:
				if (true)
				{
				}
				if (documentObject == null)
				{
					num = 4;
					continue;
				}
				num = 2;
				continue;
				IL_006D:
				num = 5;
			}
		}
		IL_006B:
		return documentObject as Section;
		IL_00A1:
		if (false)
		{
		}
		return null;
	}

	// Token: 0x060008DD RID: 2269 RVA: 0x000725F4 File Offset: 0x000715F4
	private new sprᦰ ᜀ(spr\u2297 A_0, SizeF A_1, RectangleF A_2, float A_3)
	{
		int num = 13;
		switch (0)
		{
		default:
			for (;;)
			{
				TextRange textRange = A_0 as TextRange;
				bool flag = false;
				int num2 = 24;
				for (;;)
				{
					TextRange textRange2;
					string text;
					TextRange textRange3;
					spr\u1AB8 spr_u1AB2;
					string text2;
					float num3;
					TextRange textRange4;
					TableCell tableCell;
					SizeF sizeF;
					spr\u17BA[] array2;
					RectangleF rectangleF;
					TextRange textRange5;
					int num5;
					bool flag2;
					TextRange textRange6;
					TextRange textRange7;
					TextRange textRange8;
					int num7;
					int num8;
					float num11;
					int num12;
					int num13;
					float num15;
					int num16;
					switch (num2)
					{
					case 0:
						num2 = 43;
						continue;
					case 1:
						goto IL_1C15;
					case 2:
						if (!textRange2.Text.StartsWith(ClipboardData.b("卲", num)))
						{
							num2 = 12;
							continue;
						}
						goto IL_05FF;
					case 3:
					{
						spr\u1AB8 spr_u1AB;
						if (text.Length != (spr_u1AB as spr\u208E).ᜃ().Length)
						{
							num2 = 143;
							continue;
						}
						goto IL_1623;
					}
					case 4:
						if (textRange.NextSibling is TextRange)
						{
							num2 = 66;
							continue;
						}
						goto IL_17CC;
					case 5:
						num2 = 157;
						continue;
					case 6:
						num2 = 149;
						continue;
					case 7:
					{
						string[] array;
						textRange3.Text = array[0] + ClipboardData.b("卲", num);
						num2 = 128;
						continue;
					}
					case 8:
						goto IL_04F4;
					case 9:
						text2 = (spr_u1AB2 as TextRange).Text;
						num2 = 27;
						continue;
					case 10:
						goto IL_081F;
					case 11:
						if (base.\u171E().ᜄ(textRange.Text.ToCharArray()[0]))
						{
							num2 = 65;
							continue;
						}
						goto IL_1157;
					case 12:
						num2 = 38;
						continue;
					case 13:
						goto IL_1623;
					case 14:
						goto IL_098E;
					case 15:
						if (flag)
						{
							num2 = 155;
							continue;
						}
						goto IL_19DE;
					case 16:
						num3 = 0f;
						goto IL_0B58;
					case 17:
						goto IL_04F4;
					case 18:
						num2 = 129;
						continue;
					case 19:
						num2 = 2;
						continue;
					case 20:
						if (textRange4 != null)
						{
							num2 = 205;
							continue;
						}
						goto IL_1971;
					case 21:
						if (textRange.Text.Length > 0)
						{
							num2 = 190;
							continue;
						}
						goto IL_05FF;
					case 22:
						if (!tableCell.CellFormat.Paddings.IsEmpty)
						{
							num2 = 25;
							continue;
						}
						num2 = 162;
						continue;
					case 23:
						goto IL_16AC;
					case 24:
						if (A_3 > 0f)
						{
							num2 = 60;
							continue;
						}
						goto IL_1C39;
					case 25:
						num2 = 53;
						continue;
					case 26:
						num2 = 106;
						continue;
					case 27:
						goto IL_0B95;
					case 28:
						goto IL_1AB6;
					case 29:
						goto IL_042E;
					case 30:
						num2 = 183;
						continue;
					case 31:
						num3 = (tableCell.Owner.Owner as Table).TableFormat.Paddings.Left;
						goto IL_0B58;
					case 32:
						if (A_3 - A_1.Width - sizeF.Width <= -1f)
						{
							num2 = 110;
							continue;
						}
						goto IL_1C39;
					case 33:
					{
						this.ᜃ = new sprᦰ(array2[0]);
						SizeF sizeF2 = array2[0].ᜀ(base.\u171E());
						this.ᜃ.ᜀ(new RectangleF(rectangleF.Location, sizeF2));
						num2 = 82;
						continue;
					}
					case 34:
						if (!textRange.Text.EndsWith(ClipboardData.b("卲", num)))
						{
							num2 = 142;
							continue;
						}
						goto IL_05FF;
					case 35:
						num2 = 166;
						continue;
					case 36:
					{
						string text3;
						if (char.IsPunctuation(text3.ToCharArray()[0]))
						{
							num2 = 199;
							continue;
						}
						goto IL_1B59;
					}
					case 37:
					{
						spr\u2297 spr_u = textRange5;
						float num4;
						num4 += spr_u.ᜀ(base.\u171E()).Width;
						num5++;
						textRange5 = textRange5.PreviousSibling as TextRange;
						num2 = 8;
						continue;
					}
					case 38:
						if (textRange2.Text.Length > 0)
						{
							num2 = 123;
							continue;
						}
						goto IL_05FF;
					case 39:
						if (!textRange.Text.Contains(ClipboardData.b("卲", num)))
						{
							num2 = 42;
							continue;
						}
						goto IL_19DE;
					case 40:
						num2 = 3;
						continue;
					case 41:
						goto IL_17CC;
					case 42:
						num2 = 52;
						continue;
					case 43:
						if (!base.\u171E().ᜁ(textRange3.Text))
						{
							num2 = 5;
							continue;
						}
						goto IL_05FF;
					case 44:
						goto IL_19DE;
					case 45:
						if (spr_u1AB2 is TextRange)
						{
							num2 = 139;
							continue;
						}
						goto IL_15FA;
					case 46:
						flag2 = true;
						tableCell = textRange.Owner.Owner as TableCell;
						num2 = 22;
						continue;
					case 47:
						num2 = 80;
						continue;
					case 48:
					{
						string text3;
						if (base.\u171E().ᜃ(text3.ToCharArray()[0]))
						{
							num2 = 187;
							continue;
						}
						goto IL_1B59;
					}
					case 49:
						goto IL_1ADC;
					case 50:
						num2 = 112;
						continue;
					case 51:
						goto IL_15B3;
					case 52:
						if (!this.ᜀ(textRange2.Text))
						{
							num2 = 172;
							continue;
						}
						goto IL_19DE;
					case 53:
						num3 = tableCell.CellFormat.Paddings.Left;
						goto IL_0B58;
					case 54:
						textRange6 = new TextRange(textRange.Document);
						textRange6.ᜀ(textRange4.Owner);
						textRange6.CharacterFormat.Font = textRange4.CharacterFormat.Font;
						textRange6.CharacterFormat.FontSize = textRange4.CharacterFormat.FontSize;
						num2 = 191;
						continue;
					case 55:
						num2 = 152;
						continue;
					case 56:
						num2 = 31;
						continue;
					case 57:
						goto IL_1132;
					case 58:
						goto IL_0CE7;
					case 59:
						textRange7 = null;
						goto IL_191E;
					case 60:
						num2 = 71;
						continue;
					case 61:
						num2 = 189;
						continue;
					case 62:
						if (!(tableCell.Owner.Owner as Table).TableFormat.Paddings.IsEmpty)
						{
							num2 = 115;
							continue;
						}
						num2 = 197;
						continue;
					case 63:
						goto IL_0ACE;
					case 64:
						goto IL_1971;
					case 65:
						array2[0] = new spr\u208E(textRange, string.Empty);
						array2[1] = new spr\u208E(textRange, textRange.Text.TrimStart(new char[0]));
						num2 = 44;
						continue;
					case 66:
						num2 = 202;
						continue;
					case 67:
					{
						spr\u1AB8 spr_u1AB;
						text = (spr_u1AB as TextRange).Text;
						num2 = 13;
						continue;
					}
					case 68:
						num2 = 102;
						continue;
					case 69:
						textRange8 = new TextRange(textRange.Document);
						textRange8.ᜀ(textRange5.Owner);
						textRange8.CharacterFormat.Font = textRange5.CharacterFormat.Font;
						textRange8.CharacterFormat.FontSize = textRange5.CharacterFormat.FontSize;
						num2 = 10;
						continue;
					case 70:
						num2 = 147;
						continue;
					case 71:
						if (textRange != null)
						{
							num2 = 170;
							continue;
						}
						goto IL_1C39;
					case 72:
						if (!this.ᜀ(textRange.Text))
						{
							num2 = 158;
							continue;
						}
						goto IL_19DE;
					case 73:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0CE7;
						default:
							if (false)
							{
							}
							if (num5 <= this.ᜄ().\u171B().ᜊ()
								.Count)
							{
								num2 = 58;
								continue;
							}
							goto IL_19DE;
						}
						break;
					case 74:
					{
						spr\u2297 spr_u2 = textRange4;
						float num6;
						num6 += spr_u2.ᜀ(base.\u171E()).Width;
						num7++;
						textRange4 = textRange4.PreviousSibling as TextRange;
						num2 = 97;
						continue;
					}
					case 75:
						num2 = 113;
						continue;
					case 76:
						num2 = 86;
						continue;
					case 77:
						if (!textRange.Text.StartsWith(ClipboardData.b("卲", num)))
						{
							num2 = 50;
							continue;
						}
						goto IL_18B5;
					case 78:
						goto IL_0D48;
					case 79:
						if (textRange4.Text.Contains(ClipboardData.b("卲", num)))
						{
							num2 = 181;
							continue;
						}
						textRange6 = textRange4;
						num2 = 132;
						continue;
					case 80:
						if (!char.IsPunctuation(textRange.Text, 0))
						{
							num2 = 18;
							continue;
						}
						goto IL_18B5;
					case 81:
						if (num8 >= num7)
						{
							num2 = 194;
							continue;
						}
						this.ᜄ().\u171B().ᜊ()
							.RemoveAt(this.ᜄ().\u171B().ᜊ()
								.Count - 1);
						num8++;
						num2 = 28;
						continue;
					case 82:
						if (array2[1] != null)
						{
							num2 = 167;
							continue;
						}
						goto IL_0D5C;
					case 83:
						num2 = 95;
						continue;
					case 84:
						if (textRange != null)
						{
							num2 = 83;
							continue;
						}
						goto IL_1C39;
					case 85:
					{
						spr\u1AB8 spr_u1AB;
						if (text.Length != (spr_u1AB as TextRange).Text.Length)
						{
							num2 = 67;
							continue;
						}
						goto IL_0A81;
					}
					case 86:
						if (textRange.TextToSplit != ClipboardData.b("穲", num))
						{
							num2 = 192;
							continue;
						}
						goto IL_1C39;
					case 87:
					{
						int num9 = text2.LastIndexOf(' ');
						array2[0] = new spr\u208E(textRange5, text2.Substring(0, num9 + 1));
						array2[1] = new spr\u208E(textRange5, text2.Substring(num9 + 1, text2.Length - num9 - 1).TrimStart(new char[0]));
						flag = true;
						num2 = 78;
						continue;
					}
					case 88:
						num2 = 188;
						continue;
					case 89:
						goto IL_0D48;
					case 90:
					{
						string text4 = textRange.Text;
						int num10 = text4.LastIndexOf(' ');
						array2[0] = new spr\u208E(A_0 as spr\u1C7D, text4.Substring(0, num10 + 1));
						array2[1] = new spr\u208E(A_0 as spr\u1C7D, text4.Substring(num10 + 1, text4.Length - num10 - 1).TrimStart(new char[0]));
						flag = true;
						num2 = 135;
						continue;
					}
					case 91:
					{
						TextRange textRange9;
						if (textRange9 != null)
						{
							num2 = 26;
							continue;
						}
						goto IL_0391;
					}
					case 92:
						if (textRange.Text.Length > 0)
						{
							num2 = 47;
							continue;
						}
						goto IL_18B5;
					case 93:
						if (textRange2.Text.Length > 1)
						{
							num2 = 35;
							continue;
						}
						goto IL_19DE;
					case 94:
					{
						bool flag3 = true;
						num2 = 154;
						continue;
					}
					case 95:
						if (textRange.DocumentObjectType == DocumentObjectType.TextRange)
						{
							num2 = 76;
							continue;
						}
						goto IL_1C39;
					case 96:
						text2 = (spr_u1AB2 as spr\u208E).ᜃ();
						num2 = 137;
						continue;
					case 97:
						goto IL_0E21;
					case 98:
						num2 = 39;
						continue;
					case 99:
						goto IL_0E21;
					case 100:
						num2 = 153;
						continue;
					case 101:
						if (!tableCell.CellFormat.Paddings.IsEmpty)
						{
							num2 = 30;
							continue;
						}
						num2 = 62;
						continue;
					case 102:
					{
						float num4;
						if (num4 > num11)
						{
							num2 = 1;
							continue;
						}
						goto IL_0AAA;
					}
					case 103:
						goto IL_154D;
					case 104:
						goto IL_1623;
					case 105:
						if (num12 == 1)
						{
							num2 = 114;
							continue;
						}
						goto IL_1157;
					case 106:
					{
						TextRange textRange9;
						if (this.ᜀ(textRange9.Text))
						{
							num2 = 94;
							continue;
						}
						goto IL_0391;
					}
					case 107:
						if (!textRange2.Text.Contains(ClipboardData.b("卲", num)))
						{
							num2 = 51;
							continue;
						}
						goto IL_146D;
					case 108:
						num2 = 206;
						continue;
					case 109:
						if (!char.IsPunctuation(textRange.Text, 0))
						{
							num2 = 19;
							continue;
						}
						goto IL_05FF;
					case 110:
					{
						array2 = new spr\u17BA[2];
						rectangleF = new RectangleF(new PointF((float)((double)A_2.X - base.\u171A().ᜊ().ᜃ()), (float)((double)A_2.Y - base.\u171A().ᜊ().ᜁ())), new SizeF(0f, 0f));
						TextRange textRange9 = textRange.PreviousSibling as TextRange;
						bool flag3 = false;
						num2 = 91;
						continue;
					}
					case 111:
						num2 = 92;
						continue;
					case 112:
						if (!this.ᜀ(textRange.Text))
						{
							num2 = 111;
							continue;
						}
						goto IL_18B5;
					case 113:
					{
						if (textRange.Text.Contains(ClipboardData.b("卲", num)))
						{
							num2 = 90;
							continue;
						}
						num7 = 0;
						textRange4 = textRange;
						float num6 = sizeF.Width;
						num2 = 99;
						continue;
					}
					case 114:
						num2 = 11;
						continue;
					case 115:
						num2 = 185;
						continue;
					case 116:
						if (textRange2 != null)
						{
							num2 = 174;
							continue;
						}
						goto IL_1C39;
					case 117:
						if (flag2)
						{
							num2 = 61;
							continue;
						}
						goto IL_15B3;
					case 118:
						if (spr_u1AB2 is spr\u208E)
						{
							num2 = 120;
							continue;
						}
						goto IL_0B95;
					case 119:
						textRange7 = textRange.NextSibling as TextRange;
						goto IL_191E;
					case 120:
						num2 = 168;
						continue;
					case 121:
						goto IL_19DE;
					case 122:
						if (textRange5.Text.Contains(ClipboardData.b("卲", num)))
						{
							num2 = 87;
							continue;
						}
						textRange8 = textRange5;
						num2 = 146;
						continue;
					case 123:
						num2 = 182;
						continue;
					case 124:
						if (textRange5 != null)
						{
							num2 = 164;
							continue;
						}
						goto IL_19DE;
					case 125:
						num2 = 133;
						continue;
					case 126:
						goto IL_19DE;
					case 127:
						if (text2.Length != (spr_u1AB2 as TextRange).Text.Length)
						{
							num2 = 9;
							continue;
						}
						goto IL_15FA;
					case 128:
						goto IL_098E;
					case 129:
					{
						TextRange textRange9;
						if (textRange9 != null)
						{
							num2 = 108;
							continue;
						}
						goto IL_18B5;
					}
					case 130:
						if (textRange.Owner.Owner is TableCell)
						{
							num2 = 46;
							continue;
						}
						goto IL_1ADC;
					case 131:
						if (textRange4.DocumentObjectType != DocumentObjectType.TextRange)
						{
							num2 = 64;
							continue;
						}
						num2 = 201;
						continue;
					case 132:
						if (textRange.Document != null)
						{
							num2 = 54;
							continue;
						}
						goto IL_18E3;
					case 133:
						goto IL_19DE;
					case 134:
						goto IL_0ACE;
					case 135:
						goto IL_19DE;
					case 136:
					{
						if (num13 < 0)
						{
							num2 = 23;
							continue;
						}
						string text3 = textRange.Text.Substring(num13, 1);
						num2 = 36;
						continue;
					}
					case 137:
						goto IL_0B95;
					case 138:
					{
						TextRange textRange9;
						if (textRange9.Text.Length > 0)
						{
							num2 = 6;
							continue;
						}
						goto IL_18B5;
					}
					case 139:
						num2 = 127;
						continue;
					case 140:
					{
						text = textRange4.Text;
						spr\u1AB8 spr_u1AB = this.ᜄ().\u171B().ᜊ()[this.ᜄ().\u171B().ᜊ()
							.Count - num7].ᜂ();
						num2 = 186;
						continue;
					}
					case 141:
						num2 = 85;
						continue;
					case 142:
						num2 = 21;
						continue;
					case 143:
					{
						spr\u1AB8 spr_u1AB;
						text = (spr_u1AB as spr\u208E).ᜃ();
						num2 = 104;
						continue;
					}
					case 144:
						if (flag)
						{
							num2 = 33;
							continue;
						}
						goto IL_1C39;
					case 145:
						if (textRange.Owner != null)
						{
							num2 = 70;
							continue;
						}
						goto IL_1ADC;
					case 146:
						if (textRange.Document != null)
						{
							num2 = 69;
							continue;
						}
						goto IL_081F;
					case 147:
						if (textRange.Owner.Owner != null)
						{
							num2 = 184;
							continue;
						}
						goto IL_1ADC;
					case 148:
						if (flag2)
						{
							num2 = 68;
							continue;
						}
						goto IL_1C15;
					case 149:
					{
						TextRange textRange9;
						if (!char.IsPunctuation(textRange9.Text, textRange9.Text.Length - 1))
						{
							num2 = 171;
							continue;
						}
						goto IL_18B5;
					}
					case 150:
						num2 = 138;
						continue;
					case 151:
						if (num7 <= this.ᜄ().\u171B().ᜊ()
							.Count)
						{
							num2 = 140;
							continue;
						}
						goto IL_19DE;
					case 152:
					{
						TextRange textRange9;
						if (!textRange9.Text.Contains(ClipboardData.b("卲", num)))
						{
							num2 = 150;
							continue;
						}
						goto IL_18B5;
					}
					case 153:
						if (!base.\u171E().ᜁ(textRange.Text))
						{
							num2 = 0;
							continue;
						}
						goto IL_05FF;
					case 154:
						goto IL_0391;
					case 155:
						num12 += base.\u171E().ᜂ(textRange.Text, num12);
						num2 = 105;
						continue;
					case 156:
						goto IL_0AAA;
					case 157:
					{
						bool flag3;
						if (!flag3)
						{
							num2 = 75;
							continue;
						}
						goto IL_05FF;
					}
					case 158:
						num12 = 0;
						num13 = textRange.Text.Length - 1;
						num2 = 193;
						continue;
					case 159:
					{
						bool flag3;
						if (!flag3)
						{
							num2 = 165;
							continue;
						}
						goto IL_18B5;
					}
					case 160:
						if (textRange5 != null)
						{
							num2 = 88;
							continue;
						}
						goto IL_154D;
					case 161:
						if (!flag2)
						{
							num2 = 156;
							continue;
						}
						goto IL_19DE;
					case 162:
						if (!(tableCell.Owner.Owner as Table).TableFormat.Paddings.IsEmpty)
						{
							num2 = 56;
							continue;
						}
						num2 = 16;
						continue;
					case 163:
						if (text2 == textRange5.Text)
						{
							num2 = 203;
							continue;
						}
						goto IL_19DE;
					case 164:
						num2 = 73;
						continue;
					case 165:
					{
						num5 = 1;
						TextRange textRange9;
						textRange5 = textRange9;
						float num4 = sizeF.Width;
						num2 = 17;
						continue;
					}
					case 166:
						if (!textRange2.Text.Contains(ClipboardData.b("卲", num)))
						{
							num2 = 98;
							continue;
						}
						goto IL_19DE;
					case 167:
						this.ᜁ = array2[1];
						this.ᜀ = LayoutState.Splitted;
						num2 = 196;
						continue;
					case 168:
						if (text2.Length != (spr_u1AB2 as spr\u208E).ᜃ().Length)
						{
							num2 = 96;
							continue;
						}
						goto IL_0B95;
					case 169:
						goto IL_16AC;
					case 170:
						num2 = 84;
						continue;
					case 171:
						num2 = 159;
						continue;
					case 172:
						num2 = 72;
						continue;
					case 173:
						if (textRange4 != null)
						{
							num2 = 200;
							continue;
						}
						goto IL_19DE;
					case 174:
					{
						string[] array = textRange2.Text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
						textRange3 = (TextRange)textRange2.Clone();
						num2 = 204;
						continue;
					}
					case 175:
						goto IL_1AB6;
					case 176:
						goto IL_042E;
					case 177:
						num2 = 107;
						continue;
					case 178:
						if (!textRange5.Text.Contains(ClipboardData.b("卲", num)))
						{
							num2 = 37;
							continue;
						}
						goto IL_154D;
					case 179:
						goto IL_146D;
					case 180:
						if (!flag2)
						{
							num2 = 179;
							continue;
						}
						goto IL_19DE;
					case 181:
					{
						int num14 = text.LastIndexOf(' ');
						array2[0] = new spr\u208E(textRange4, text.Substring(0, num14 + 1));
						array2[1] = new spr\u208E(textRange4, text.Substring(num14 + 1, text.Length - num14 - 1).TrimStart(new char[0]));
						flag = true;
						num2 = 63;
						continue;
					}
					case 182:
						if (!char.IsPunctuation(textRange2.Text, 0))
						{
							num2 = 100;
							continue;
						}
						goto IL_05FF;
					case 183:
						num15 = tableCell.CellFormat.Paddings.Right;
						goto IL_1BF3;
					case 184:
						num2 = 130;
						continue;
					case 185:
						num15 = (tableCell.Owner.Owner as Table).TableFormat.Paddings.Right;
						goto IL_1BF3;
					case 186:
					{
						spr\u1AB8 spr_u1AB;
						if (spr_u1AB is TextRange)
						{
							num2 = 141;
							continue;
						}
						goto IL_0A81;
					}
					case 187:
						num12 = num13 + 1;
						flag = true;
						num2 = 169;
						continue;
					case 188:
						if (textRange5.DocumentObjectType != DocumentObjectType.TextRange)
						{
							num2 = 103;
							continue;
						}
						num2 = 178;
						continue;
					case 189:
					{
						float num6;
						if (num6 <= num11)
						{
							num2 = 177;
							continue;
						}
						goto IL_15B3;
					}
					case 190:
						num2 = 109;
						continue;
					case 191:
						goto IL_18E3;
					case 192:
						num2 = 4;
						continue;
					case 193:
						goto IL_1132;
					case 194:
						num2 = 121;
						continue;
					case 195:
					{
						spr\u1AB8 spr_u1AB;
						if (spr_u1AB is spr\u208E)
						{
							num2 = 40;
							continue;
						}
						goto IL_1623;
					}
					case 196:
						goto IL_0F99;
					case 197:
						num15 = 0f;
						goto IL_1BF3;
					case 198:
						if (num16 >= num5)
						{
							num2 = 125;
							continue;
						}
						this.ᜄ().\u171B().ᜊ()
							.RemoveAt(this.ᜄ().\u171B().ᜊ()
								.Count - 1);
						num16++;
						num2 = 176;
						continue;
					case 199:
						num2 = 48;
						continue;
					case 200:
						num2 = 151;
						continue;
					case 201:
						if (!textRange4.Text.Contains(ClipboardData.b("卲", num)))
						{
							num2 = 74;
							continue;
						}
						goto IL_1971;
					case 202:
						if ((textRange.NextSibling as TextRange).DocumentObjectType != DocumentObjectType.TextRange)
						{
							num2 = 41;
							continue;
						}
						num2 = 119;
						continue;
					case 203:
						this.ᜄ().ᜀ(this.ᜄ().ᜍ() - num5);
						rectangleF = this.ᜄ().\u171B().ᜊ()[this.ᜄ().\u171B().ᜊ()
							.Count - num5].ᜁ();
						num2 = 122;
						continue;
					case 204:
					{
						string[] array;
						if (array.Length >= 2)
						{
							num2 = 7;
							continue;
						}
						textRange3.Text = textRange2.Text;
						num2 = 14;
						continue;
					}
					case 205:
						num2 = 131;
						continue;
					case 206:
					{
						TextRange textRange9;
						if (!textRange9.Text.EndsWith(ClipboardData.b("卲", num)))
						{
							num2 = 55;
							continue;
						}
						goto IL_18B5;
					}
					}
					break;
					IL_0391:
					num2 = 34;
					continue;
					IL_042E:
					num2 = 198;
					continue;
					IL_04F4:
					num2 = 160;
					continue;
					IL_05FF:
					num2 = 77;
					continue;
					IL_081F:
					array2[0] = new spr\u208E(textRange8, string.Empty);
					array2[1] = new spr\u208E(textRange5, text2.TrimStart(new char[0]));
					flag = true;
					num2 = 89;
					continue;
					IL_098E:
					spr\u2297 spr_u3 = textRange3;
					sizeF = spr_u3.ᜀ(base.\u171E());
					flag2 = false;
					num11 = 0f;
					num2 = 145;
					continue;
					IL_0A81:
					num2 = 195;
					continue;
					IL_0AAA:
					num2 = 124;
					continue;
					IL_0ACE:
					num8 = 0;
					num2 = 175;
					continue;
					IL_0B58:
					float num17 = num3;
					if (true)
					{
					}
					num2 = 101;
					continue;
					IL_0B95:
					num2 = 163;
					continue;
					IL_0CE7:
					text2 = textRange5.Text;
					spr_u1AB2 = this.ᜄ().\u171B().ᜊ()[this.ᜄ().\u171B().ᜊ()
						.Count - num5].ᜂ();
					num2 = 45;
					continue;
					IL_0D48:
					num16 = 0;
					num2 = 29;
					continue;
					IL_0E21:
					num2 = 20;
					continue;
					IL_1132:
					num2 = 136;
					continue;
					IL_1157:
					array2[0] = new spr\u208E(textRange, textRange.Text.Substring(0, num12));
					array2[1] = new spr\u208E(textRange, textRange.Text.Substring(num12).TrimStart(new char[0]));
					num2 = 126;
					continue;
					IL_146D:
					num2 = 173;
					continue;
					IL_154D:
					num2 = 148;
					continue;
					IL_15B3:
					num2 = 180;
					continue;
					IL_15FA:
					num2 = 118;
					continue;
					IL_1623:
					this.ᜄ().ᜀ(this.ᜄ().ᜍ() - num7);
					rectangleF = this.ᜄ().\u171B().ᜊ()[this.ᜄ().\u171B().ᜊ()
						.Count - num7].ᜁ();
					num2 = 79;
					continue;
					IL_16AC:
					num2 = 15;
					continue;
					IL_17CC:
					num2 = 59;
					continue;
					IL_18B5:
					num2 = 93;
					continue;
					IL_18E3:
					array2[0] = new spr\u208E(textRange6, string.Empty);
					array2[1] = new spr\u208E(textRange4, text.TrimStart(new char[0]));
					flag = true;
					num2 = 134;
					continue;
					IL_191E:
					textRange2 = textRange7;
					num2 = 116;
					continue;
					IL_1971:
					num2 = 117;
					continue;
					IL_19DE:
					num2 = 144;
					continue;
					IL_1AB6:
					num2 = 81;
					continue;
					IL_1ADC:
					num2 = 32;
					continue;
					IL_1B59:
					num13--;
					num2 = 57;
					continue;
					IL_1BF3:
					float num18 = num15;
					num11 = tableCell.Width - num17 - num18;
					num2 = 49;
					continue;
					IL_1C15:
					num2 = 161;
				}
			}
			IL_0D5C:
			return this.ᜃ;
			IL_0F99:
			goto IL_0D5C;
			IL_1C39:
			return null;
		}
	}

	// Token: 0x060008DE RID: 2270 RVA: 0x0007423C File Offset: 0x0007323C
	private new void ᜀ(ref RectangleF A_0, ref SizeF A_1)
	{
		switch (0)
		{
		default:
		{
			float num4;
			sprḈ sprḈ;
			for (;;)
			{
				float num = A_0.X;
				float num2 = A_0.X - ((this.ᜆ as spr\u1DA4).ᜊ().ᜂ() - (this.ᜆ as spr\u1DA4).ᜄ());
				int num3 = 41;
				for (;;)
				{
					float num5;
					bool flag;
					spr\u2297 spr_u;
					float num6;
					switch (num3)
					{
					case 0:
						num3 = 25;
						continue;
					case 1:
						if ((double)(num4 + num) > (double)num5 + sprḈ.ᜀ())
						{
							num3 = 27;
							continue;
						}
						goto IL_02DC;
					case 2:
						goto IL_0333;
					case 3:
						goto IL_0383;
					case 4:
						if (flag)
						{
							num3 = 16;
							continue;
						}
						goto IL_0661;
					case 5:
						num3 = 11;
						continue;
					case 6:
						num3 = 15;
						continue;
					case 7:
						num4 = num5 - (num - (float)sprḈ.ᜀ());
						num3 = 47;
						continue;
					case 8:
						num3 = 43;
						continue;
					case 9:
						if (!this.ᜃ())
						{
							num3 = 33;
							continue;
						}
						goto IL_08B1;
					case 10:
						num = A_0.Right;
						num3 = 23;
						continue;
					case 11:
						if (sprḈ.ᜅ() != Spire.Layouting.TabJustification.Right)
						{
							num3 = 60;
							continue;
						}
						goto IL_0825;
					case 12:
						if ((double)num > (double)num5 + sprḈ.ᜀ())
						{
							num3 = 54;
							continue;
						}
						goto IL_088D;
					case 13:
						goto IL_0825;
					case 14:
						if ((double)num < (double)num5 + sprḈ.ᜀ())
						{
							num3 = 38;
							continue;
						}
						goto IL_02DC;
					case 15:
						if (num5 != 0f)
						{
							num3 = 39;
							continue;
						}
						goto IL_0862;
					case 16:
						num3 = 44;
						continue;
					case 17:
						goto IL_05F1;
					case 18:
						goto IL_05F1;
					case 19:
						goto IL_088D;
					case 20:
						if ((spr_u as TextRange).OwnerParagraph.Format.FirstLineIndent >= 0f)
						{
							num3 = 8;
							continue;
						}
						num3 = 57;
						continue;
					case 21:
						if (sprḈ.ᜃ.ᜂ() != 0f)
						{
							num3 = 36;
							continue;
						}
						goto IL_0333;
					case 22:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_05A5;
						default:
							if (false)
							{
							}
							num = (this.ᜆ as spr\u1DA4).ᜊ().ᜂ();
							A_0.Width -= num - A_0.X;
							A_0.X = num;
							base.ᜃ(A_0);
							num3 = 18;
							continue;
						}
						break;
					case 23:
						goto IL_06B0;
					case 24:
						if (sprḈ.ᜃ.ᜁ() == Spire.Layouting.TabJustification.Left)
						{
							num3 = 51;
							continue;
						}
						goto IL_04B7;
					case 25:
						if (num2 / 2f < (this.ᜆ as spr\u1DA4).ᜄ())
						{
							num3 = 53;
							continue;
						}
						goto IL_0255;
					case 26:
						if (flag)
						{
							num3 = 48;
							continue;
						}
						goto IL_0333;
					case 27:
						num3 = 55;
						continue;
					case 28:
						if (num4 > this.ᜅ.ᜇ().Width)
						{
							num3 = 56;
							continue;
						}
						goto IL_0333;
					case 29:
						if (sprḈ.ᜅ() == Spire.Layouting.TabJustification.Decimal)
						{
							num3 = 13;
							continue;
						}
						goto IL_08B1;
					case 30:
						if ((this.ᜆ as spr\u1DA4).ᜊ().ᜁ() == Spire.Layouting.TabJustification.Right)
						{
							num3 = 37;
							continue;
						}
						goto IL_01EB;
					case 31:
						if ((double)(num + num4) < (double)num5 + sprḈ.ᜀ())
						{
							num3 = 45;
							continue;
						}
						goto IL_0862;
					case 32:
						if (!(spr_u as DocumentObject).Document.DOP.ᜁ().ᜉ())
						{
							num3 = 52;
							continue;
						}
						goto IL_0862;
					case 33:
						A_1.Width = 0f;
						num3 = 3;
						continue;
					case 34:
						if (A_0.X < (this.ᜆ as spr\u1DA4).ᜊ().ᜂ())
						{
							num3 = 22;
							continue;
						}
						goto IL_01EB;
					case 35:
						if (sprḈ.ᜁ.Count == 0)
						{
							num3 = 6;
							continue;
						}
						goto IL_0862;
					case 36:
						goto IL_04B7;
					case 37:
						num3 = 34;
						continue;
					case 38:
						num3 = 1;
						continue;
					case 39:
						num3 = 31;
						continue;
					case 40:
						goto IL_05A5;
					case 41:
						if ((this.ᜆ as spr\u1DA4).ᜊ().ᜁ() == Spire.Layouting.TabJustification.Centered)
						{
							num3 = 0;
							continue;
						}
						goto IL_0255;
					case 42:
						if ((spr_u as TextRange).CharacterFormat.CharacterSpacing != 0f)
						{
							num3 = 46;
							continue;
						}
						goto IL_088D;
					case 43:
						num6 = 0f;
						goto IL_0516;
					case 44:
						if (spr_u is TextRange)
						{
							num3 = 59;
							continue;
						}
						goto IL_0661;
					case 45:
						num4 = num5 - (num - (float)sprḈ.ᜀ());
						num3 = 40;
						continue;
					case 46:
						num4 += (spr_u as TextRange).CharacterFormat.CharacterSpacing;
						num3 = 19;
						continue;
					case 47:
						goto IL_02DC;
					case 48:
						num3 = 28;
						continue;
					case 49:
						if ((this.ᜆ as spr\u1DA4).ᜊ().ᜁ() == Spire.Layouting.TabJustification.Decimal)
						{
							num3 = 63;
							continue;
						}
						goto IL_05F1;
					case 50:
						goto IL_0661;
					case 51:
						num3 = 21;
						continue;
					case 52:
						num3 = 35;
						continue;
					case 53:
						num = (this.ᜆ as spr\u1DA4).ᜊ().ᜂ() + num2 / 2f;
						num3 = 58;
						continue;
					case 54:
						num3 = 42;
						continue;
					case 55:
						if ((spr_u as TextRange).OwnerParagraph.Format.FirstLineIndent != 0f)
						{
							num3 = 7;
							continue;
						}
						goto IL_02DC;
					case 56:
						num3 = 24;
						continue;
					case 57:
						num6 = (spr_u as TextRange).OwnerParagraph.Format.LeftIndent;
						goto IL_0516;
					case 58:
						if (A_0.Right < (this.ᜆ as spr\u1DA4).ᜊ().ᜂ() + num2 / 2f)
						{
							num3 = 10;
							continue;
						}
						goto IL_06B0;
					case 59:
					{
						TableCell tableCell = (spr_u as TextRange).OwnerParagraph.Owner as TableCell;
						sprḈ.ᜀ((double)(tableCell.ᜀ as spr\u2032).ᜍ());
						num3 = 50;
						continue;
					}
					case 60:
						num3 = 29;
						continue;
					case 61:
						if (sprḈ.ᜅ() != Spire.Layouting.TabJustification.Centered)
						{
							num3 = 5;
							continue;
						}
						goto IL_0825;
					case 62:
						goto IL_05F1;
					case 63:
						this.ᜀ(ref A_0, ref num, num2);
						num3 = 62;
						continue;
					}
					break;
					IL_01EB:
					num3 = 49;
					continue;
					IL_0255:
					num3 = 30;
					continue;
					IL_02DC:
					num3 = 32;
					continue;
					IL_0333:
					A_1.Width = num4;
					if (true)
					{
					}
					num3 = 61;
					continue;
					IL_04B7:
					num4 = this.ᜅ.ᜇ().Width;
					num3 = 2;
					continue;
					IL_0516:
					num5 = num6;
					num4 = (float)sprḈ.ᜀ((double)num, (spr_u as TextRange).OwnerParagraph);
					num3 = 14;
					continue;
					IL_05F1:
					spr_u = this.ᜅ();
					sprḈ = spr_u.ᜀ() as sprḈ;
					num5 = 0f;
					flag = this.ᜆ();
					num3 = 4;
					continue;
					IL_0661:
					num3 = 20;
					continue;
					IL_06B0:
					A_0.Width -= num - A_0.X;
					A_0.X = num;
					base.ᜃ(A_0);
					num3 = 17;
					continue;
					IL_0825:
					num3 = 9;
					continue;
					IL_0862:
					num3 = 12;
					continue;
					IL_05A5:
					goto IL_0862;
					IL_088D:
					num3 = 26;
				}
			}
			IL_0383:
			IL_08B1:
			(this.ᜆ as spr\u1DA4).ᜀ(num4);
			sprḈ.ᜀ(num4);
			(this.ᜆ as spr\u1DA4).ᜀ(sprḈ.ᜃ);
			return;
		}
		}
	}

	// Token: 0x060008DF RID: 2271 RVA: 0x00074B2C File Offset: 0x00073B2C
	private new bool ᜀ(string A_0)
	{
		int num = 13;
		for (;;)
		{
			Regex regex = new Regex(ClipboardData.b("⡲⥴ɶ䵸Ṻ䵼佾검\udf82\uf084뺆\uef88\uea8a뢌튎몐", num));
			int num2 = 2;
			for (;;)
			{
				Regex regex3;
				switch (num2)
				{
				case 0:
					goto IL_0090;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007C;
					default:
						goto IL_006C;
					}
					break;
				case 2:
				{
					if (regex.IsMatch(A_0))
					{
						num2 = 1;
						continue;
					}
					Regex regex2 = new Regex(ClipboardData.b("⡲⥴ɶ䩸䭺䥼佾검\udf82\uf084뒆릈늊\ueb8c튎몐", num));
					regex3 = new Regex(ClipboardData.b("⡲⥴ɶ䩸䭺ᱼ佾검\udf82\uf084뒆릈\ued8a\ueb8c튎몐", num));
					num2 = 3;
					continue;
				}
				case 3:
				{
					Regex regex2;
					if (!regex2.IsMatch(A_0))
					{
						num2 = 5;
						continue;
					}
					return true;
				}
				case 4:
					goto IL_007C;
				case 5:
					num2 = 4;
					continue;
				}
				break;
				IL_007C:
				if (!regex3.IsMatch(A_0))
				{
					return false;
				}
				num2 = 0;
			}
		}
		IL_006C:
		if (false)
		{
		}
		return true;
		IL_0090:
		if (true)
		{
		}
		return true;
	}

	// Token: 0x060008E0 RID: 2272 RVA: 0x00074C2C File Offset: 0x00073C2C
	private new void ᜀ(ref RectangleF A_0, ref float A_1, float A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				Paragraph ownerParagraph = (this.ᜅ() as TextRange).OwnerParagraph;
				int num = ownerParagraph.ChildObjects.IndexOf(this.ᜅ() as TextRange);
				int num2 = 0;
				int num3 = num - 1;
				int num4 = 0;
				for (;;)
				{
					float num5;
					switch (num4)
					{
					case 0:
						goto IL_008A;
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
							num4 = 11;
							continue;
						}
						break;
					case 2:
						if (num3 < 0)
						{
							if (true)
							{
							}
							num4 = 5;
							continue;
						}
						num4 = 7;
						continue;
					case 3:
						return;
					case 4:
						if (num5 < (this.ᜆ as spr\u1DA4).ᜄ())
						{
							num4 = 6;
							continue;
						}
						return;
					case 5:
						goto IL_01AB;
					case 6:
						A_2 -= num5;
						A_1 = (this.ᜆ as spr\u1DA4).ᜊ().ᜂ() + A_2;
						A_0.Width -= A_1 - A_0.X;
						A_0.X = A_1;
						base.ᜃ(A_0);
						num4 = 3;
						continue;
					case 7:
						if (ownerParagraph.ChildObjects[num3] is TextRange)
						{
							num4 = 1;
							continue;
						}
						goto IL_00B6;
					case 8:
						goto IL_008A;
					case 9:
						goto IL_01AB;
					case 10:
						num2 = num3;
						num4 = 9;
						continue;
					case 11:
						if ((ownerParagraph.ChildObjects[num3] as spr\u2297).ᜀ() is sprḈ)
						{
							num4 = 10;
							continue;
						}
						goto IL_00B6;
					}
					break;
					IL_008A:
					num4 = 2;
					continue;
					IL_00B6:
					num3--;
					num4 = 8;
					continue;
					IL_01AB:
					num5 = base.\u171E().ᜀ(ownerParagraph, num2, num);
					num4 = 4;
				}
			}
			return;
		}
	}

	// Token: 0x060008E1 RID: 2273 RVA: 0x00074E38 File Offset: 0x00073E38
	private new bool ᜃ()
	{
		switch (0)
		{
		default:
		{
			TextRange textRange;
			for (;;)
			{
				bool flag = false;
				Paragraph ownerParagraph = (this.ᜅ() as TextRange).OwnerParagraph;
				int num = 0;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (textRange != null)
						{
							num2 = 11;
							continue;
						}
						goto IL_0158;
					case 1:
					{
						ParagraphBase paragraphBase;
						if (paragraphBase == this.ᜅ())
						{
							num2 = 12;
							continue;
						}
						goto IL_0158;
					}
					case 2:
						goto IL_00DF;
					case 3:
						goto IL_0188;
					case 4:
						if (flag)
						{
							num2 = 8;
							continue;
						}
						num2 = 1;
						continue;
					case 5:
						return false;
					case 6:
						goto IL_00DF;
					case 7:
						goto IL_0158;
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0188;
						default:
							if (false)
							{
							}
							textRange = ownerParagraph.Items[num] as TextRange;
							num2 = 10;
							continue;
						}
						break;
					case 9:
					{
						if (num >= ownerParagraph.Items.Count - 1)
						{
							num2 = 5;
							continue;
						}
						ParagraphBase paragraphBase = ownerParagraph.Items[num];
						num2 = 4;
						continue;
					}
					case 10:
						if (textRange != null)
						{
							num2 = 3;
							continue;
						}
						goto IL_0158;
					case 11:
						goto IL_01A4;
					case 12:
						flag = true;
						num2 = 7;
						continue;
					}
					break;
					IL_00DF:
					num2 = 9;
					continue;
					IL_0158:
					num++;
					if (true)
					{
					}
					num2 = 6;
					continue;
					IL_0188:
					num2 = 0;
				}
			}
			return false;
			IL_01A4:
			return ((spr\u1AB8)textRange).ᜀ() is sprḈ;
		}
		}
	}

	// Token: 0x060008E2 RID: 2274 RVA: 0x00074FEC File Offset: 0x00073FEC
	internal new bool ᜅ(SizeF A_0)
	{
		bool flag;
		for (;;)
		{
			if (true)
			{
			}
			flag = false;
			bool flag2 = this.ᜄ(A_0);
			int num = 7;
			for (;;)
			{
				bool flag3;
				bool flag4;
				switch (num)
				{
				case 0:
					num = 13;
					continue;
				case 1:
					goto IL_019C;
				case 2:
					flag3 = this.ᜅ.ᜀ(A_0);
					goto IL_0152;
				case 3:
					flag3 = this.ᜅ.ᜈ() != 0.0;
					goto IL_0152;
				case 4:
					flag4 = this.ᜁ(A_0);
					goto IL_00DE;
				case 5:
					num = 16;
					continue;
				case 6:
					num = 8;
					continue;
				case 7:
					if (this.ᜂ())
					{
						num = 9;
						continue;
					}
					num = 18;
					continue;
				case 8:
					if (!flag2)
					{
						num = 15;
						continue;
					}
					goto IL_018F;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_017F;
					default:
						goto IL_01F7;
					}
					break;
				case 10:
					flag3 = false;
					goto IL_0152;
				case 11:
					goto IL_018F;
				case 12:
					num = 3;
					continue;
				case 13:
					if (!(this.ᜅ() is spr\u208E))
					{
						num = 5;
						continue;
					}
					goto IL_01A1;
				case 14:
					if (!(this.ᜅ() is TextRange))
					{
						num = 0;
						continue;
					}
					goto IL_01A1;
				case 15:
					num = 14;
					continue;
				case 16:
					flag4 = false;
					goto IL_00DE;
				case 17:
					if (this.ᜃ(A_0))
					{
						num = 12;
						continue;
					}
					num = 10;
					continue;
				case 18:
					if (!(this.ᜅ() is DocPicture))
					{
						num = 19;
						continue;
					}
					goto IL_01FF;
				case 19:
					num = 20;
					continue;
				case 20:
					if (!(this.ᜅ() is DocOleObject))
					{
						goto IL_017F;
					}
					goto IL_01FF;
				case 21:
					num = 2;
					continue;
				case 22:
					goto IL_014D;
				}
				break;
				IL_00DE:
				if (flag4)
				{
					num = 11;
					continue;
				}
				flag = true;
				num = 22;
				continue;
				IL_0152:
				if (!flag3)
				{
					num = 6;
					continue;
				}
				goto IL_018F;
				IL_017F:
				num = 21;
				continue;
				IL_018F:
				flag = false;
				num = 1;
				continue;
				IL_01A1:
				num = 4;
				continue;
				IL_01FF:
				num = 17;
			}
		}
		IL_014D:
		IL_019C:
		return flag;
		IL_01F7:
		if (false)
		{
		}
		return true;
	}

	// Token: 0x060008E3 RID: 2275 RVA: 0x00075260 File Offset: 0x00074260
	private new bool ᜂ()
	{
		int num = 12;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!(this.ᜅ() as spr\u208E).ᜃ().Contains(ClipboardData.b("硱", num)))
				{
					num2 = 3;
					continue;
				}
				return true;
			case 2:
				goto IL_018A;
			case 3:
				goto IL_00D2;
			case 4:
				num2 = 6;
				continue;
			case 5:
				if (!(this.ᜅ() as TextRange).Text.Contains(ClipboardData.b("硱", num)))
				{
					num2 = 9;
					continue;
				}
				goto IL_01B2;
			case 6:
				if ((this.ᜅ() as spr\u208E).ᜃ() != null)
				{
					num2 = 10;
					continue;
				}
				return false;
			case 7:
				if (!(this.ᜅ() as TextRange).Text.Contains(ClipboardData.b("罱", num)))
				{
					num2 = 2;
					continue;
				}
				goto IL_01B2;
			case 8:
				if (this.ᜅ() is spr\u208E)
				{
					num2 = 4;
					continue;
				}
				return false;
			case 9:
				num2 = 7;
				continue;
			case 10:
				num2 = 0;
				continue;
			case 11:
				num2 = 5;
				continue;
			}
			if (this.ᜅ() is TextRange)
			{
				num2 = 11;
				continue;
			}
			IL_018A:
			num2 = 8;
		}
		IL_00D2:
		if (true)
		{
		}
		return (this.ᜅ() as spr\u208E).ᜃ().Contains(ClipboardData.b("罱", num));
		IL_01B2:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_00D2;
		default:
			if (false)
			{
			}
			return true;
		}
	}

	// Token: 0x060008E4 RID: 2276 RVA: 0x0007543C File Offset: 0x0007443C
	private new bool ᜄ(SizeF A_0)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				int num = 15;
				for (;;)
				{
					TextRange textRange;
					DocumentObject documentObject;
					DocumentObject documentObject2;
					float num2;
					TextRange textRange2;
					float num3;
					float num4;
					switch (num)
					{
					case 0:
						if (!(this.ᜅ() is TextRange))
						{
							num = 54;
							continue;
						}
						goto IL_0B0D;
					case 1:
						return flag;
					case 2:
						goto IL_0546;
					case 3:
						if (base.\u171A().ᜈ())
						{
							num = 2;
							continue;
						}
						goto IL_0730;
					case 4:
						textRange = (this.ᜅ() as spr\u208E).ᜂ() as TextRange;
						goto IL_09C0;
					case 5:
						goto IL_076F;
					case 6:
						num = 10;
						continue;
					case 7:
						goto IL_04DC;
					case 8:
						num = 26;
						continue;
					case 9:
						if ((this.ᜅ() as spr\u208E).ᜃ() != null)
						{
							num = 56;
							continue;
						}
						goto IL_0811;
					case 10:
						if (A_0.Width > this.ᜅ.ᜇ().Width)
						{
							num = 31;
							continue;
						}
						goto IL_0546;
					case 11:
						if (documentObject is DocPicture)
						{
							num = 19;
							continue;
						}
						goto IL_0A77;
					case 12:
						if (A_0.Width > this.ᜅ.ᜇ().Height)
						{
							num = 76;
							continue;
						}
						goto IL_076F;
					case 13:
						goto IL_0B0D;
					case 14:
						if ((documentObject as DocPicture).TextWrappingStyle == TextWrappingStyle.Inline)
						{
							num = 78;
							continue;
						}
						goto IL_0B0D;
					case 15:
						if (!(this.ᜅ() is DocPicture))
						{
							num = 87;
							continue;
						}
						num = 20;
						continue;
					case 16:
						num = 84;
						continue;
					case 17:
						flag = true;
						num = 73;
						continue;
					case 18:
						num = 59;
						continue;
					case 19:
						num = 47;
						continue;
					case 20:
						documentObject2 = this.ᜅ() as DocPicture;
						goto IL_08DA;
					case 21:
						if (A_0.Width <= num2)
						{
							num = 52;
							continue;
						}
						goto IL_0B0D;
					case 22:
						if ((this.ᜅ() as Symbol).OwnerParagraph.IsInCell)
						{
							num = 75;
							continue;
						}
						return flag;
					case 23:
						num = 28;
						continue;
					case 24:
						if (textRange2.Text.Length != 1)
						{
							num = 7;
							continue;
						}
						goto IL_0265;
					case 25:
					{
						DocumentObject documentObject3;
						if (documentObject3 is Table)
						{
							num = 62;
							continue;
						}
						goto IL_0B0D;
					}
					case 26:
						num3 = 0f;
						goto IL_0B3A;
					case 27:
						if (A_0.Width > num4)
						{
							num = 41;
							continue;
						}
						goto IL_079C;
					case 28:
						if (this.ᜅ.ᜈ() != 0.0)
						{
							num = 71;
							continue;
						}
						goto IL_0B0D;
					case 29:
						goto IL_0631;
					case 30:
						num = 24;
						continue;
					case 31:
						num = 3;
						continue;
					case 32:
						if (this.ᜅ.ᜂ() != 0.0)
						{
							num = 23;
							continue;
						}
						goto IL_0B0D;
					case 33:
						flag = true;
						num = 89;
						continue;
					case 34:
						if ((this.ᜅ() as spr\u208E).ᜃ().Length == 1)
						{
							num = 88;
							continue;
						}
						goto IL_0811;
					case 35:
						if (this.ᜅ() is Symbol)
						{
							num = 40;
							continue;
						}
						return flag;
					case 36:
						num = 21;
						continue;
					case 37:
						num = 32;
						continue;
					case 38:
						if (this.ᜀ(textRange2))
						{
							num = 33;
							continue;
						}
						goto IL_0811;
					case 39:
						num = 12;
						continue;
					case 40:
						num = 22;
						continue;
					case 41:
						flag = true;
						num = 83;
						continue;
					case 42:
						documentObject2 = this.ᜅ() as DocumentObject;
						goto IL_08DA;
					case 43:
						if (base.\u171A().ᜈ())
						{
							num = 74;
							continue;
						}
						goto IL_0631;
					case 44:
						if (!(this.ᜅ() is spr\u208E))
						{
							num = 37;
							continue;
						}
						goto IL_0B0D;
					case 45:
						if (A_0.Height > this.ᜅ.ᜇ().Width)
						{
							num = 85;
							continue;
						}
						goto IL_0631;
					case 46:
						if (((spr\u1AB8)(documentObject as DocPicture).OwnerParagraph).ᜀ().ᜀ())
						{
							num = 49;
							continue;
						}
						goto IL_049C;
					case 47:
						if (!(documentObject as DocPicture).LayoutInCell)
						{
							num = 69;
							continue;
						}
						goto IL_05A0;
					case 48:
						num = 0;
						continue;
					case 49:
						num = 82;
						continue;
					case 50:
						if (!(this.ᜅ() is DocOleObject))
						{
							num = 94;
							continue;
						}
						num = 80;
						continue;
					case 51:
						if (textRange2 != null)
						{
							num = 30;
							continue;
						}
						goto IL_04DC;
					case 52:
						flag = false;
						num = 13;
						continue;
					case 53:
						textRange = this.ᜅ() as TextRange;
						goto IL_09C0;
					case 54:
						num = 44;
						continue;
					case 55:
						if (A_0.Height <= this.ᜅ.ᜇ().Height)
						{
							num = 6;
							continue;
						}
						goto IL_0546;
					case 56:
						num = 34;
						continue;
					case 57:
						if (!(documentObject.Owner.Owner is TableCell))
						{
							num = 8;
							continue;
						}
						num = 90;
						continue;
					case 58:
						goto IL_049C;
					case 59:
						if (A_0.Width > this.ᜅ.ᜇ().Width)
						{
							num = 36;
							continue;
						}
						goto IL_0B0D;
					case 60:
						if (textRange2.OwnerParagraph != null)
						{
							num = 16;
							continue;
						}
						goto IL_0811;
					case 61:
						if (!(this.ᜅ() is spr\u208E))
						{
							num = 93;
							continue;
						}
						num = 4;
						continue;
					case 62:
						num = 57;
						continue;
					case 63:
						num4 = base.\u171E().ᜂ(textRange2);
						num = 27;
						continue;
					case 64:
						if (A_0.Width > num4)
						{
							num = 68;
							continue;
						}
						return flag;
					case 65:
						if (base.\u171A().ᜀ())
						{
							num = 48;
							continue;
						}
						goto IL_0B0D;
					case 66:
						textRange = null;
						goto IL_09C0;
					case 67:
						if (!(this.ᜅ() is TextRange))
						{
							num = 91;
							continue;
						}
						num = 53;
						continue;
					case 68:
						flag = true;
						num = 1;
						continue;
					case 69:
						if (true)
						{
						}
						num = 96;
						continue;
					case 70:
						if (A_0.Height <= this.ᜅ.ᜇ().Height)
						{
							num = 18;
							continue;
						}
						goto IL_0B0D;
					case 71:
						num = 11;
						continue;
					case 72:
						if (base.\u171A().ᜈ())
						{
							num = 77;
							continue;
						}
						goto IL_076F;
					case 73:
						goto IL_0B0D;
					case 74:
						num = 45;
						continue;
					case 75:
						num4 = base.\u171E().ᜂ(this.ᜅ() as DocumentObject);
						num = 64;
						continue;
					case 76:
						goto IL_0730;
					case 77:
						num = 97;
						continue;
					case 78:
					{
						DocumentObject documentObject3 = this.ᜀ(documentObject);
						num = 25;
						continue;
					}
					case 79:
						goto IL_05A0;
					case 80:
						documentObject2 = (this.ᜅ() as DocOleObject).OlePicture;
						goto IL_08DA;
					case 81:
						if (this.ᜅ() is spr\u208E)
						{
							num = 92;
							continue;
						}
						goto IL_0811;
					case 82:
						if (base.\u171A().ᜈ())
						{
							num = 58;
							continue;
						}
						goto IL_058D;
					case 83:
						goto IL_079C;
					case 84:
						if (textRange2.OwnerParagraph.IsInCell)
						{
							num = 63;
							continue;
						}
						goto IL_079C;
					case 85:
						goto IL_058D;
					case 86:
						if (A_0.Height > this.ᜅ.ᜇ().Height)
						{
							num = 98;
							continue;
						}
						goto IL_049C;
					case 87:
						num = 50;
						continue;
					case 88:
						goto IL_0265;
					case 89:
						goto IL_0811;
					case 90:
						num3 = (documentObject.Owner.Owner as TableCell).Width;
						goto IL_0B3A;
					case 91:
						num = 61;
						continue;
					case 92:
						IL_0504:
						num = 9;
						continue;
					case 93:
						num = 66;
						continue;
					case 94:
						num = 42;
						continue;
					case 95:
						if (!(documentObject is DocPicture))
						{
							num = 17;
							continue;
						}
						goto IL_0B0D;
					case 96:
						if ((documentObject as DocPicture).TextWrappingStyle == TextWrappingStyle.Inline)
						{
							num = 79;
							continue;
						}
						goto IL_0A77;
					case 97:
						if (A_0.Height <= this.ᜅ.ᜇ().Width)
						{
							num = 39;
							continue;
						}
						goto IL_076F;
					case 98:
						num = 46;
						continue;
					}
					break;
					IL_0265:
					num = 60;
					continue;
					IL_049C:
					num = 43;
					continue;
					IL_04DC:
					num = 81;
					continue;
					IL_05A0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0504;
					default:
						if (false)
						{
						}
						num = 86;
						continue;
					}
					IL_0546:
					num = 72;
					continue;
					IL_058D:
					flag = true;
					num = 29;
					continue;
					IL_0631:
					num = 55;
					continue;
					IL_0730:
					flag = true;
					num = 5;
					continue;
					IL_076F:
					num = 14;
					continue;
					IL_079C:
					num = 38;
					continue;
					IL_0811:
					num = 35;
					continue;
					IL_08DA:
					documentObject = documentObject2;
					num = 65;
					continue;
					IL_09C0:
					textRange2 = textRange;
					num4 = this.ᜅ.ᜇ().Width;
					num = 51;
					continue;
					IL_0A77:
					num = 95;
					continue;
					IL_0B0D:
					num = 67;
					continue;
					IL_0B3A:
					num2 = num3;
					num = 70;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x060008E5 RID: 2277 RVA: 0x00075FC0 File Offset: 0x00074FC0
	private new bool ᜀ(ParagraphBase A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				float num = 0f;
				float num2 = 0f;
				int num3 = 11;
				for (;;)
				{
					sprℐ sprℐ;
					float num4;
					switch (num3)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0283;
						default:
						{
							if (false)
							{
							}
							DocumentObject documentObject;
							if (documentObject is Section)
							{
								num3 = 4;
								continue;
							}
							num3 = 20;
							continue;
						}
						}
						break;
					case 1:
					{
						DocumentObject documentObject;
						if (documentObject is Table)
						{
							num3 = 17;
							continue;
						}
						goto IL_0117;
					}
					case 2:
						num3 = 22;
						continue;
					case 3:
						goto IL_00B6;
					case 4:
						goto IL_01D2;
					case 5:
						if (num > num2)
						{
							num3 = 15;
							continue;
						}
						return false;
					case 6:
						if (sprℐ.ᜣ())
						{
							if (true)
							{
							}
							num3 = 16;
							continue;
						}
						num = (float)sprℐ.ᜰ().ᜃ();
						num3 = 21;
						continue;
					case 7:
					{
						DocumentObject documentObject;
						if ((documentObject as Table).Rows[0].Cells[0].WidthType != FtsWidth.Percentage)
						{
							num3 = 23;
							continue;
						}
						num3 = 27;
						continue;
					}
					case 8:
						goto IL_02ED;
					case 9:
						goto IL_0168;
					case 10:
						num4 = (A_0.OwnerParagraph.OwnerTextBody as TableCell).Width;
						goto IL_0218;
					case 11:
						if (A_0 != null)
						{
							num3 = 2;
							continue;
						}
						goto IL_00B6;
					case 12:
					{
						DocumentObject documentObject;
						if (documentObject.Owner != null)
						{
							num3 = 13;
							continue;
						}
						goto IL_01D2;
					}
					case 13:
					{
						DocumentObject documentObject = documentObject.Owner;
						num3 = 25;
						continue;
					}
					case 14:
						num3 = 12;
						continue;
					case 15:
						return true;
					case 16:
						num = (float)sprℐ.ᜰ().ᜃ() + sprℐ.\u171B();
						num3 = 3;
						continue;
					case 17:
						goto IL_0283;
					case 18:
					{
						DocumentObject documentObject;
						if (documentObject is Section)
						{
							num3 = 26;
							continue;
						}
						goto IL_02ED;
					}
					case 19:
						goto IL_0117;
					case 20:
					{
						DocumentObject documentObject;
						if (!(documentObject is Table))
						{
							num3 = 14;
							continue;
						}
						goto IL_01D2;
					}
					case 21:
						goto IL_00B6;
					case 22:
						if (A_0.OwnerParagraph != null)
						{
							num3 = 24;
							continue;
						}
						goto IL_00B6;
					case 23:
						num3 = 10;
						continue;
					case 24:
					{
						DocumentObject documentObject = A_0;
						num3 = 9;
						continue;
					}
					case 25:
						goto IL_0168;
					case 26:
						num2 = (this.ᜆ as spr\u1DA4).ᜈ().Width;
						num3 = 8;
						continue;
					case 27:
						num4 = (A_0.OwnerParagraph.OwnerTextBody as TableCell).Width / 20f;
						goto IL_0218;
					}
					break;
					IL_00B6:
					num3 = 5;
					continue;
					IL_0117:
					sprℐ = ((spr\u1AB8)A_0.OwnerParagraph).ᜀ() as sprℐ;
					num3 = 6;
					continue;
					IL_0168:
					num3 = 0;
					continue;
					IL_01D2:
					num3 = 18;
					continue;
					IL_0218:
					num2 = num4;
					num3 = 19;
					continue;
					IL_0283:
					num3 = 7;
					continue;
					IL_02ED:
					num3 = 1;
				}
			}
			return true;
		}
	}

	// Token: 0x060008E6 RID: 2278 RVA: 0x00076334 File Offset: 0x00075334
	private new bool ᜃ(SizeF A_0)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				int num = 83;
				for (;;)
				{
					DocPicture docPicture;
					Paragraph paragraph;
					DocPicture docPicture2;
					float num3;
					float num4;
					float num5;
					float num6;
					DocumentObject documentObject;
					sprℐ sprℐ;
					float num7;
					switch (num)
					{
					case 0:
						paragraph = docPicture.Owner.Owner.Owner as Paragraph;
						num = 18;
						continue;
					case 1:
					{
						float num2;
						if (num2 > this.ᜅ.ᜇ().Bottom)
						{
							num = 32;
							continue;
						}
						goto IL_0929;
					}
					case 2:
						if (docPicture.Owner is spr\u1AD2)
						{
							num = 0;
							continue;
						}
						goto IL_093C;
					case 3:
						docPicture2 = (this.ᜅ() as DocOleObject).OlePicture;
						goto IL_08BB;
					case 4:
						goto IL_028D;
					case 5:
						goto IL_0661;
					case 6:
					{
						RectangleF rectangleF;
						if (rectangleF.X + A_0.Width <= num3)
						{
							num = 63;
							continue;
						}
						goto IL_0B05;
					}
					case 7:
						num = 50;
						continue;
					case 8:
						if (A_0.Height > this.ᜅ.ᜇ().Height)
						{
							num = 34;
							continue;
						}
						goto IL_038B;
					case 9:
					{
						RectangleF rectangleF2;
						if (rectangleF2.X + A_0.Width > num4)
						{
							num = 21;
							continue;
						}
						goto IL_0B05;
					}
					case 10:
					{
						Paragraph paragraph2;
						if (paragraph2.Format != null)
						{
							num = 56;
							continue;
						}
						return flag;
					}
					case 11:
						if (A_0.Width > this.ᜅ.ᜇ().Width)
						{
							num = 37;
							continue;
						}
						goto IL_09B6;
					case 12:
						return true;
					case 13:
						num = 11;
						continue;
					case 14:
						num5 = (docPicture.Owner.Owner as TableCell).Width;
						goto IL_0A54;
					case 15:
						goto IL_038B;
					case 16:
						flag = true;
						num = 66;
						continue;
					case 17:
						if (A_0.Height > num6)
						{
							num = 15;
							continue;
						}
						return flag;
					case 18:
						goto IL_093C;
					case 19:
						return flag;
					case 20:
						num = 45;
						continue;
					case 21:
						goto IL_09B6;
					case 22:
						num4 = (documentObject as Section).PageSetup.ClientWidth;
						num = 5;
						continue;
					case 23:
						docPicture2 = this.ᜅ() as DocPicture;
						goto IL_08BB;
					case 24:
						num = 27;
						continue;
					case 25:
						num = 85;
						continue;
					case 26:
						if (documentObject is Table)
						{
							num = 46;
							continue;
						}
						num = 52;
						continue;
					case 27:
						if (docPicture.TextWrappingStyle != TextWrappingStyle.Inline)
						{
							num = 70;
							continue;
						}
						goto IL_086C;
					case 28:
						num4 = (this.ᜆ as spr\u1DA4).ᜈ().Width - (float)(sprℐ.ᜰ().ᜃ() + sprℐ.ᜰ().ᜂ() + (double)sprℐ.\u171B() + (double)sprℐ.ᜢ());
						num = 71;
						continue;
					case 29:
						num = 51;
						continue;
					case 30:
						goto IL_0929;
					case 31:
						if (true)
						{
						}
						num = 79;
						continue;
					case 32:
						num = 54;
						continue;
					case 33:
					{
						Paragraph paragraph2 = documentObject as Paragraph;
						num = 10;
						continue;
					}
					case 34:
						num = 17;
						continue;
					case 35:
						if (docPicture.VerticalOrigin == VerticalOrigin.Paragraph)
						{
							num = 68;
							continue;
						}
						goto IL_086C;
					case 36:
						if (A_0.Width <= num3)
						{
							num = 7;
							continue;
						}
						goto IL_0B05;
					case 37:
					{
						RectangleF rectangleF2 = this.ᜅ.ᜇ();
						num = 9;
						continue;
					}
					case 38:
						num = 57;
						continue;
					case 39:
					{
						RectangleF rectangleF3;
						if (rectangleF3.X + A_0.Width >= num4)
						{
							num = 55;
							continue;
						}
						goto IL_0B05;
					}
					case 40:
					{
						RectangleF rectangleF3 = this.ᜅ.ᜇ();
						num = 39;
						continue;
					}
					case 41:
						if (docPicture.TextWrappingStyle == TextWrappingStyle.TopAndBottom)
						{
							num = 38;
							continue;
						}
						flag = true;
						num = 47;
						continue;
					case 42:
						if (A_0.Width > this.ᜅ.ᜇ().Width)
						{
							num = 13;
							continue;
						}
						goto IL_0B05;
					case 43:
						num = 23;
						continue;
					case 44:
						if (A_0.Width > this.ᜅ.ᜇ().Width)
						{
							num = 29;
							continue;
						}
						goto IL_0250;
					case 45:
						if (!(docPicture.Owner.Owner is TableCell))
						{
							num = 25;
							continue;
						}
						num = 14;
						continue;
					case 46:
						num = 62;
						continue;
					case 47:
						return flag;
					case 48:
						if (A_0.Width <= num4)
						{
							num = 40;
							continue;
						}
						goto IL_030A;
					case 49:
						if (sprℐ.ᜣ())
						{
							num = 28;
							continue;
						}
						num = 84;
						continue;
					case 50:
						if (A_0.Width > num4)
						{
							num = 72;
							continue;
						}
						goto IL_0729;
					case 51:
						if (A_0.Width <= num7)
						{
							num = 67;
							continue;
						}
						goto IL_0250;
					case 52:
						if (documentObject is Paragraph)
						{
							num = 33;
							continue;
						}
						return flag;
					case 53:
						num6 = (this.ᜆ as spr\u1DA4).ᜈ().Height;
						num4 = (this.ᜆ as spr\u1DA4).ᜈ().Width;
						num3 = (documentObject as Section).PageSetup.PageSize.Width;
						num = 49;
						continue;
					case 54:
					{
						float num2;
						if (num2 <= (documentObject as Section).PageSetup.PageSize.Height)
						{
							num = 30;
							continue;
						}
						return flag;
					}
					case 55:
						goto IL_030A;
					case 56:
						num = 76;
						continue;
					case 57:
						if (A_0.Height <= this.ᜅ.ᜇ().Height)
						{
							num = 80;
							continue;
						}
						return flag;
					case 58:
						if (docPicture.TextWrappingStyle != TextWrappingStyle.Inline)
						{
							num = 24;
							continue;
						}
						goto IL_028D;
					case 59:
					{
						RectangleF rectangleF4;
						if (rectangleF4.X + A_0.Width < num3)
						{
							num = 64;
							continue;
						}
						return flag;
					}
					case 60:
					{
						RectangleF rectangleF4 = this.ᜅ.ᜇ();
						num = 59;
						continue;
					}
					case 61:
						return flag;
					case 62:
						if ((documentObject as Table).IsTextBox)
						{
							num = 20;
							continue;
						}
						goto IL_0250;
					case 63:
						goto IL_0729;
					case 64:
						goto IL_0B05;
					case 65:
						if (documentObject is Section)
						{
							num = 53;
							continue;
						}
						num = 26;
						continue;
					case 66:
						goto IL_062C;
					case 67:
						return false;
					case 68:
						num = 77;
						continue;
					case 69:
						if (A_0.Height <= this.ᜅ.ᜇ().Height)
						{
							num = 74;
							continue;
						}
						goto IL_0250;
					case 70:
						num = 35;
						continue;
					case 71:
						goto IL_0661;
					case 72:
					{
						RectangleF rectangleF = this.ᜅ.ᜇ();
						num = 6;
						continue;
					}
					case 73:
						if (A_0.Height <= this.ᜅ.ᜇ().Height)
						{
							num = 16;
							continue;
						}
						return flag;
					case 74:
						num = 44;
						continue;
					case 75:
					{
						float num2 = this.ᜅ.ᜇ().Y + docPicture.VerticalPosition + A_0.Height;
						num = 1;
						continue;
					}
					case 76:
					{
						Paragraph paragraph2;
						if (paragraph2.Format.IsFrame)
						{
							num = 12;
							continue;
						}
						return flag;
					}
					case 77:
						if (!(documentObject is Table))
						{
							goto IL_0AF4;
						}
						goto IL_086C;
					case 78:
						goto IL_0661;
					case 79:
						if (docPicture.TextWrappingStyle != TextWrappingStyle.Inline)
						{
							num = 75;
							continue;
						}
						goto IL_052C;
					case 80:
						return true;
					case 81:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0AF4;
						default:
							if (false)
							{
							}
							if (docPicture.VerticalOrigin == VerticalOrigin.Paragraph)
							{
								num = 31;
								continue;
							}
							goto IL_052C;
						}
						break;
					case 82:
						if (A_0.Width > num4)
						{
							num = 60;
							continue;
						}
						return flag;
					case 83:
						if (!(this.ᜅ() is DocOleObject))
						{
							num = 43;
							continue;
						}
						num = 3;
						continue;
					case 84:
						if ((documentObject as Section).Columns.Count == 1)
						{
							num = 22;
							continue;
						}
						num4 = base.\u171E().ᜀ(documentObject as Section);
						num = 78;
						continue;
					case 85:
						num5 = 0f;
						goto IL_0A54;
					}
					break;
					IL_0250:
					num = 73;
					continue;
					IL_028D:
					num6 = 0f;
					num4 = 0f;
					num3 = 0f;
					paragraph = docPicture.OwnerParagraph;
					num = 2;
					continue;
					IL_030A:
					num = 82;
					continue;
					IL_038B:
					num = 42;
					continue;
					IL_052C:
					num = 8;
					continue;
					IL_0661:
					num6 = (documentObject as Section).PageSetup.PageSize.Height - (documentObject as Section).PageSetup.Margins.Top - (documentObject as Section).PageSetup.Margins.Bottom;
					num = 81;
					continue;
					IL_0729:
					num = 48;
					continue;
					IL_086C:
					num = 41;
					continue;
					IL_08BB:
					docPicture = docPicture2;
					documentObject = this.ᜀ(docPicture);
					num = 58;
					continue;
					IL_0929:
					flag = true;
					num = 61;
					continue;
					IL_093C:
					sprℐ = ((spr\u1AB8)paragraph).ᜀ() as sprℐ;
					sprℐ.ᜰ().ᜁ();
					sprℐ.ᜭ().ᜁ();
					num = 65;
					continue;
					IL_09B6:
					num = 36;
					continue;
					IL_0A54:
					num7 = num5;
					num = 69;
					continue;
					IL_0AF4:
					num = 4;
					continue;
					IL_0B05:
					flag = true;
					num = 19;
				}
			}
			return true;
			IL_062C:
			return flag;
		}
		}
	}

	// Token: 0x060008E7 RID: 2279 RVA: 0x00076E98 File Offset: 0x00075E98
	private new DocumentObject ᜀ(DocumentObject A_0)
	{
		DocumentObject documentObject;
		for (;;)
		{
			if (true)
			{
			}
			documentObject = A_0;
			DocPicture docPicture = A_0 as DocPicture;
			int num = 18;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if ((documentObject as Paragraph).Format.IsFrame)
					{
						num = 2;
						continue;
					}
					goto IL_00A4;
				case 1:
					if ((documentObject as Paragraph).Format != null)
					{
						num = 3;
						continue;
					}
					goto IL_00A4;
				case 2:
					goto IL_020B;
				case 3:
					num = 0;
					continue;
				case 4:
					if (docPicture.TextWrappingStyle != TextWrappingStyle.Inline)
					{
						num = 19;
						continue;
					}
					return documentObject;
				case 5:
					goto IL_0172;
				case 6:
					if (docPicture != null)
					{
						num = 8;
						continue;
					}
					goto IL_00A4;
				case 7:
					documentObject = documentObject.Owner;
					num = 5;
					continue;
				case 8:
					num = 20;
					continue;
				case 9:
					return documentObject;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_020B;
					default:
						if (false)
						{
						}
						num = 16;
						continue;
					}
					break;
				case 11:
					num = 4;
					continue;
				case 12:
					if (documentObject.Owner != null)
					{
						num = 7;
						continue;
					}
					return documentObject;
				case 13:
					if (documentObject is Table)
					{
						num = 10;
						continue;
					}
					goto IL_014F;
				case 14:
					num = 1;
					continue;
				case 15:
					if (documentObject is Paragraph)
					{
						num = 14;
						continue;
					}
					goto IL_00A4;
				case 16:
					if (!docPicture.LayoutInCell)
					{
						num = 11;
						continue;
					}
					return documentObject;
				case 17:
					if (documentObject is Section)
					{
						num = 9;
						continue;
					}
					num = 15;
					continue;
				case 18:
					goto IL_0172;
				case 19:
					goto IL_014F;
				case 20:
					if (docPicture.TextWrappingStyle != TextWrappingStyle.Inline)
					{
						num = 21;
						continue;
					}
					return documentObject;
				case 21:
					goto IL_00A4;
				}
				break;
				IL_00A4:
				num = 13;
				continue;
				IL_014F:
				num = 12;
				continue;
				IL_0172:
				num = 17;
				continue;
				IL_020B:
				num = 6;
			}
		}
		return documentObject;
	}

	// Token: 0x060008E8 RID: 2280 RVA: 0x000770D4 File Offset: 0x000760D4
	private new bool ᜂ(SizeF A_0)
	{
		for (;;)
		{
			TextRange textRange = null;
			int num = 19;
			for (;;)
			{
				Paragraph paragraph;
				Paragraph paragraph2;
				switch (num)
				{
				case 0:
					num = 17;
					continue;
				case 1:
					num = 7;
					continue;
				case 2:
					if ((paragraph.Owner as TableCell).OwnerRow != null)
					{
						num = 4;
						continue;
					}
					return false;
				case 3:
					if ((paragraph.Owner as TableCell).OwnerRow.OwnerTable.\u1712 != null)
					{
						num = 12;
						continue;
					}
					return false;
				case 4:
					num = 11;
					continue;
				case 5:
					goto IL_00D8;
				case 6:
					goto IL_0288;
				case 7:
					paragraph2 = textRange.OwnerEmptyParagraph;
					goto IL_0248;
				case 8:
					if (true)
					{
					}
					if (paragraph != null)
					{
						num = 0;
						continue;
					}
					return false;
				case 9:
					textRange = (this.ᜅ() as spr\u208E).ᜂ() as TextRange;
					num = 6;
					continue;
				case 10:
					num = 5;
					continue;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D8;
					default:
						if (false)
						{
						}
						if ((paragraph.Owner as TableCell).OwnerRow.OwnerTable != null)
						{
							num = 20;
							continue;
						}
						return false;
					}
					break;
				case 12:
					goto IL_0137;
				case 13:
					if (textRange.OwnerParagraph == null)
					{
						num = 1;
						continue;
					}
					num = 15;
					continue;
				case 14:
					textRange = this.ᜅ() as TextRange;
					num = 18;
					continue;
				case 15:
					paragraph2 = textRange.OwnerParagraph;
					goto IL_0248;
				case 16:
					num = 2;
					continue;
				case 17:
					if (paragraph.Owner is TableCell)
					{
						num = 16;
						continue;
					}
					return false;
				case 18:
					goto IL_0288;
				case 19:
					if (this.ᜅ() is TextRange)
					{
						num = 14;
						continue;
					}
					num = 21;
					continue;
				case 20:
					num = 3;
					continue;
				case 21:
					if (this.ᜅ() is spr\u208E)
					{
						num = 10;
						continue;
					}
					goto IL_0288;
				}
				break;
				IL_00D8:
				if ((this.ᜅ() as spr\u208E).ᜂ() is TextRange)
				{
					num = 9;
					continue;
				}
				goto IL_0288;
				IL_0248:
				paragraph = paragraph2;
				num = 8;
				continue;
				IL_0288:
				num = 13;
			}
		}
		IL_0137:
		return spr\u17C7.ᜀ((double)A_0.Width, (double)this.ᜅ.ᜇ().Width) <= 0;
	}

	// Token: 0x060008E9 RID: 2281 RVA: 0x00077390 File Offset: 0x00076390
	private new bool ᜁ(SizeF A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 20;
			SizeF sizeF;
			for (;;)
			{
				bool flag;
				switch (num)
				{
				case 0:
					if (flag)
					{
						return flag;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0293;
					default:
						if (false)
						{
						}
						num = 11;
						continue;
					}
					break;
				case 1:
				{
					TextRange textRange = (this.ᜅ() as spr\u208E).ᜂ() as TextRange;
					string text = (this.ᜅ() as spr\u208E).ᜃ();
					num = 15;
					continue;
				}
				case 2:
					if (this.ᜅ() is spr\u208E)
					{
						num = 23;
						continue;
					}
					goto IL_0301;
				case 3:
					if (this.ᜅ() is TextRange)
					{
						num = 13;
						continue;
					}
					num = 2;
					continue;
				case 4:
				{
					TextRange textRange;
					string text2;
					sizeF = base.\u171E().ᜀ(textRange, text2);
					num = 18;
					continue;
				}
				case 5:
					num = 14;
					continue;
				case 6:
					return true;
				case 7:
					goto IL_0301;
				case 8:
				{
					string text;
					string text2;
					if (text != text2)
					{
						num = 4;
						continue;
					}
					goto IL_0276;
				}
				case 9:
					if ((this.ᜅ() as spr\u208E).ᜂ() is TextRange)
					{
						num = 1;
						continue;
					}
					goto IL_0301;
				case 10:
					goto IL_0271;
				case 11:
				{
					TextRange textRange = null;
					string text = null;
					num = 3;
					continue;
				}
				case 12:
				{
					TextRange textRange;
					spr\u1AB8 ownerParagraph = textRange.OwnerParagraph;
					num = 17;
					continue;
				}
				case 13:
				{
					TextRange textRange = this.ᜅ() as TextRange;
					string text = textRange.Text;
					num = 7;
					continue;
				}
				case 14:
				{
					string text;
					if (text != null)
					{
						num = 21;
						continue;
					}
					return flag;
				}
				case 15:
					goto IL_0301;
				case 16:
				{
					TextRange textRange;
					if (textRange != null)
					{
						num = 5;
						continue;
					}
					return flag;
				}
				case 17:
				{
					spr\u1AB8 ownerParagraph;
					if (ownerParagraph != null)
					{
						if (true)
						{
						}
						num = 19;
						continue;
					}
					goto IL_01C2;
				}
				case 18:
					goto IL_0276;
				case 19:
				{
					spr\u1AB8 ownerParagraph;
					sizeF.Width = (float)((double)sizeF.Width - ownerParagraph.ᜀ().ᜊ().ᜂ() - ownerParagraph.ᜀ().ᜋ().ᜂ());
					num = 10;
					continue;
				}
				case 21:
				{
					string text;
					string text2 = text.TrimEnd(new char[0]);
					sizeF = A_0;
					num = 8;
					continue;
				}
				case 22:
				{
					string text2;
					if (!this.ᜁ.IsMatch(text2))
					{
						goto IL_0293;
					}
					goto IL_01C2;
				}
				case 23:
					num = 9;
					continue;
				}
				if (this.ᜂ(A_0))
				{
					num = 6;
					continue;
				}
				flag = this.ᜀ(A_0);
				num = 0;
				continue;
				IL_0276:
				num = 22;
				continue;
				IL_0293:
				num = 12;
				continue;
				IL_0301:
				num = 16;
			}
			return true;
			IL_01C2:
			return this.ᜀ(sizeF);
			IL_0271:
			goto IL_01C2;
		}
		}
	}

	// Token: 0x060008EA RID: 2282 RVA: 0x000776C4 File Offset: 0x000766C4
	private new bool ᜁ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006A;
				default:
					if (false)
					{
					}
					if ((this.ᜆ as spr\u1DA4).ᜊ().ᜂ() < (((this.ᜅ() as TextRange).OwnerParagraph.OwnerTextBody as TableCell).ᜀ as spr\u2032).ᜍ() + base.\u171E().ᜂ(this.ᜅ() as DocumentObject))
					{
						num = 3;
						continue;
					}
					goto IL_00F5;
				}
				break;
			case 2:
				goto IL_006A;
			case 3:
				goto IL_00F0;
			}
			if (this.ᜆ())
			{
				num = 2;
				continue;
			}
			break;
			IL_006A:
			num = 1;
		}
		IL_003C:
		return (this.ᜆ as spr\u1DA4).ᜊ().ᜂ() >= this.ᜅ.ᜇ().Right;
		IL_00F0:
		goto IL_003C;
		IL_00F5:
		if (true)
		{
		}
		return true;
	}

	// Token: 0x060008EB RID: 2283 RVA: 0x000777D0 File Offset: 0x000767D0
	private new bool ᜀ(SizeF A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = false;
				int num = 13;
				for (;;)
				{
					TextRange textRange;
					switch (num)
					{
					case 0:
						textRange = this.ᜅ() as TextRange;
						num = 17;
						continue;
					case 1:
						num = 16;
						continue;
					case 2:
						goto IL_023E;
					case 3:
						goto IL_03BF;
					case 4:
						num = 32;
						continue;
					case 5:
						if (!flag)
						{
							num = 23;
							continue;
						}
						return flag;
					case 6:
						goto IL_0100;
					case 7:
						num = 19;
						continue;
					case 8:
						goto IL_0123;
					case 9:
						if (this.ᜅ() is TextRange)
						{
							num = 0;
							continue;
						}
						num = 29;
						continue;
					case 10:
						if (spr\u17C7.ᜀ((double)(this.ᜆ as spr\u1DA4).ᜊ().ᜂ(), (double)this.ᜅ.ᜇ().Right) > 0)
						{
							num = 8;
							continue;
						}
						goto IL_023E;
					case 11:
						if (spr\u17C7.ᜀ((double)A_0.Height, this.ᜅ.ᜂ()) > 0)
						{
							num = 26;
							continue;
						}
						goto IL_0123;
					case 12:
						goto IL_02BA;
					case 13:
						if (base.\u171A().ᜀ())
						{
							num = 20;
							continue;
						}
						goto IL_0164;
					case 14:
					{
						Paragraph ownerParagraph;
						if (ownerParagraph.Format.FrameHeight < 0)
						{
							num = 28;
							continue;
						}
						return flag;
					}
					case 15:
						num = 24;
						continue;
					case 16:
					{
						Paragraph ownerParagraph;
						if (ownerParagraph.Format.IsFrame)
						{
							num = 7;
							continue;
						}
						return flag;
					}
					case 17:
						goto IL_0100;
					case 18:
						if (spr\u17C7.ᜀ((double)A_0.Width, (double)this.ᜅ.ᜇ().Width) <= 0)
						{
							num = 12;
							continue;
						}
						return false;
					case 19:
					{
						Paragraph ownerParagraph;
						if (ownerParagraph.Format.FrameHeight > 0)
						{
							num = 21;
							continue;
						}
						num = 14;
						continue;
					}
					case 20:
						num = 25;
						continue;
					case 21:
						goto IL_00F3;
					case 22:
					{
						Paragraph ownerParagraph;
						if (ownerParagraph != null)
						{
							num = 4;
							continue;
						}
						return flag;
					}
					case 23:
						textRange = null;
						num = 9;
						continue;
					case 24:
						if ((this.ᜅ() as spr\u208E).ᜂ() is TextRange)
						{
							num = 3;
							continue;
						}
						goto IL_0100;
					case 25:
						if (spr\u17C7.ᜀ((double)A_0.Width, this.ᜅ.ᜈ()) <= 0)
						{
							num = 31;
							continue;
						}
						goto IL_0164;
					case 26:
						goto IL_0164;
					case 27:
					{
						Paragraph ownerParagraph = textRange.OwnerParagraph;
						num = 22;
						continue;
					}
					case 28:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03BF;
						default:
							if (false)
							{
							}
							num = 18;
							continue;
						}
						break;
					case 29:
						if (this.ᜅ() is spr\u208E)
						{
							num = 15;
							continue;
						}
						goto IL_0100;
					case 30:
						if (textRange != null)
						{
							num = 27;
							continue;
						}
						return flag;
					case 31:
						num = 11;
						continue;
					case 32:
					{
						Paragraph ownerParagraph;
						if (ownerParagraph.Format != null)
						{
							num = 1;
							continue;
						}
						return flag;
					}
					}
					break;
					IL_0100:
					num = 30;
					continue;
					IL_0123:
					flag = true;
					num = 2;
					continue;
					IL_0164:
					num = 10;
					continue;
					IL_023E:
					num = 5;
					continue;
					IL_03BF:
					textRange = (this.ᜅ() as spr\u208E).ᜂ() as TextRange;
					num = 6;
				}
			}
			IL_00F3:
			if (true)
			{
			}
			return spr\u17C7.ᜀ((double)A_0.Width, (double)this.ᜅ.ᜇ().Width) <= 0;
			IL_02BA:
			return spr\u17C7.ᜀ((double)A_0.Height, (double)(-(double)this.ᜅ.ᜇ().Height)) <= 0;
		}
	}

	// Token: 0x060008EC RID: 2284 RVA: 0x00077C38 File Offset: 0x00076C38
	internal new sprᦰ ᜀ(RectangleF A_0, SizeF A_1)
	{
		int num = 18;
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
					if (this.ᜁ())
					{
						num2 = 3;
						continue;
					}
					num2 = 25;
					continue;
				case 1:
					if (this.ᜆ())
					{
						num2 = 16;
						continue;
					}
					goto IL_0142;
				case 2:
					if ((this.ᜅ() as TextRange).OwnerParagraph == null)
					{
						num2 = 23;
						continue;
					}
					goto IL_04BF;
				case 3:
					goto IL_02CB;
				case 4:
				{
					TextRange textRange;
					if (!(((spr\u1AB8)textRange).ᜀ() is sprḈ))
					{
						num2 = 6;
						continue;
					}
					goto IL_02D0;
				}
				case 5:
					num2 = 0;
					continue;
				case 6:
				{
					TextRange textRange;
					SizeF sizeF;
					sizeF += base.\u171E().ᜀ(textRange, textRange.Text);
					string text;
					text += textRange.Text;
					num2 = 12;
					continue;
				}
				case 7:
					if (true)
					{
					}
					if (this.ᜀ(A_1, A_0))
					{
						num2 = 27;
						continue;
					}
					goto IL_04BF;
				case 8:
					if (this.ᜅ() is TextRange)
					{
						num2 = 29;
						continue;
					}
					goto IL_04BF;
				case 9:
					num2 = 7;
					continue;
				case 10:
					goto IL_013D;
				case 11:
					num2 = 17;
					continue;
				case 12:
					goto IL_040C;
				case 14:
				{
					string text;
					if (!this.ᜁ(text))
					{
						num2 = 18;
						continue;
					}
					goto IL_04BF;
				}
				case 15:
				{
					SizeF sizeF;
					SizeF sizeF2 = A_1 + sizeF;
					num2 = 22;
					continue;
				}
				case 16:
					num2 = 2;
					continue;
				case 17:
				{
					TextRange textRange;
					if (((spr\u1AB8)textRange).ᜀ() is sprḈ)
					{
						num2 = 10;
						continue;
					}
					goto IL_040C;
				}
				case 18:
					num2 = 35;
					continue;
				case 19:
					num2 = 8;
					continue;
				case 20:
				{
					TextRange textRange;
					if (this.ᜀ(textRange))
					{
						num2 = 15;
						continue;
					}
					goto IL_02D0;
				}
				case 21:
					num2 = 32;
					continue;
				case 22:
				{
					SizeF sizeF2;
					if (sizeF2.Width >= A_0.Width)
					{
						num2 = 26;
						continue;
					}
					TextRange textRange = textRange.NextSibling as TextRange;
					num2 = 33;
					continue;
				}
				case 23:
					goto IL_0142;
				case 24:
					if (this.ᜀ(this.ᜅ() as TextRange))
					{
						num2 = 5;
						continue;
					}
					goto IL_04BF;
				case 25:
					if (!this.ᜁ((this.ᜅ() as TextRange).Text))
					{
						num2 = 9;
						continue;
					}
					goto IL_04BF;
				case 26:
					goto IL_01A9;
				case 27:
				{
					TextRange textRange = (this.ᜅ() as TextRange).NextSibling as TextRange;
					string text = textRange.Text;
					SizeF sizeF = base.\u171E().ᜀ(textRange, textRange.Text);
					num2 = 30;
					continue;
				}
				case 28:
				{
					SizeF sizeF;
					float width = (A_1 + sizeF).Width;
					float width2 = A_0.Width;
					num2 = 31;
					continue;
				}
				case 29:
					num2 = 1;
					continue;
				case 30:
				{
					string text;
					if (!text.StartsWith(ClipboardData.b("塷", num)))
					{
						num2 = 21;
						continue;
					}
					goto IL_04B4;
				}
				case 31:
					goto IL_031E;
				case 32:
					if (!(this.ᜅ() as TextRange).Text.EndsWith(ClipboardData.b("塷", num)))
					{
						num2 = 11;
						continue;
					}
					goto IL_04B4;
				case 33:
				{
					TextRange textRange;
					if (!textRange.Text.Contains(ClipboardData.b("塷", num)))
					{
						num2 = 34;
						continue;
					}
					goto IL_02D0;
				}
				case 34:
					num2 = 4;
					continue;
				case 35:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01A9;
					default:
						if (false)
						{
						}
						if (A_1.Width <= A_0.Width)
						{
							num2 = 28;
							continue;
						}
						goto IL_04BF;
					}
					break;
				}
				if (A_1.Width != 0f)
				{
					num2 = 19;
					continue;
				}
				goto IL_04BF;
				IL_0142:
				num2 = 24;
				continue;
				IL_02D0:
				num2 = 14;
				continue;
				IL_01A9:
				goto IL_02D0;
				IL_040C:
				num2 = 20;
			}
			IL_013D:
			goto IL_04B4;
			IL_02CB:
			return null;
			IL_031E:
			goto IL_04BF;
			IL_04B4:
			return this.ᜃ = null;
			IL_04BF:
			return this.ᜃ = null;
		}
		}
	}

	// Token: 0x060008ED RID: 2285 RVA: 0x00078110 File Offset: 0x00077110
	internal new bool ᜆ()
	{
		bool flag;
		for (;;)
		{
			flag = false;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					flag = true;
					num = 6;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0070;
					default:
						if (false)
						{
						}
						if (this.ᜅ() is TextRange)
						{
							num = 5;
							continue;
						}
						return flag;
					}
					break;
				case 2:
					goto IL_0070;
				case 3:
					if (true)
					{
					}
					if ((this.ᜅ() as TextRange).OwnerParagraph != null)
					{
						num = 2;
						continue;
					}
					return flag;
				case 4:
					if ((this.ᜅ() as TextRange).OwnerParagraph.IsInCell)
					{
						num = 0;
						continue;
					}
					return flag;
				case 5:
					num = 3;
					continue;
				case 6:
					return flag;
				}
				break;
				IL_0070:
				num = 4;
			}
		}
		return flag;
	}

	// Token: 0x060008EE RID: 2286 RVA: 0x000781F8 File Offset: 0x000771F8
	internal new bool ᜀ(TextRange A_0)
	{
		bool flag;
		for (;;)
		{
			IL_0024:
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0072:
				num = 4;
				break;
			case 1:
				goto IL_0044;
			default:
				goto IL_0044;
			}
			for (;;)
			{
				IL_0002:
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					flag = true;
					num = 1;
					continue;
				case 1:
					return flag;
				case 2:
					if (A_0.NextSibling != null)
					{
						num = 3;
						continue;
					}
					return flag;
				case 3:
					goto IL_0064;
				case 4:
					if (A_0.NextSibling is TextRange)
					{
						num = 0;
						continue;
					}
					return flag;
				}
				goto IL_0024;
			}
			IL_0064:
			goto IL_0072;
			IL_0044:
			if (false)
			{
			}
			flag = false;
			num = 2;
			goto IL_0002;
		}
		return flag;
	}

	// Token: 0x060008EF RID: 2287 RVA: 0x0007829C File Offset: 0x0007729C
	internal new void ᜀ(spr\u17BA A_0, SizeF A_1)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 19;
			spr\u17BA[] array2;
			for (;;)
			{
				int num4;
				spr\u17BA[] array3;
				switch (num2)
				{
				case 0:
					goto IL_026E;
				case 1:
				{
					string[] array;
					if (array.Length == 1)
					{
						num2 = 15;
						continue;
					}
					goto IL_0102;
				}
				case 2:
				{
					sprℐ sprℐ;
					if (sprℐ.ᜣ())
					{
						num2 = 12;
						continue;
					}
					float num3 = (this.ᜆ as spr\u1DA4).ᜈ().Width - (float)(sprℐ.ᜰ().ᜃ() + sprℐ.ᜰ().ᜂ() + (double)sprℐ.ᜢ());
					num2 = 0;
					continue;
				}
				case 3:
					goto IL_026E;
				case 4:
				{
					string[] array;
					if (num4 >= array.Length - 1)
					{
						num2 = 10;
						continue;
					}
					string text = text + array[num4] + ClipboardData.b("味", num);
					num4++;
					num2 = 29;
					continue;
				}
				case 5:
					A_1.Width = this.ᜅ.ᜆ().Width;
					num2 = 13;
					continue;
				case 6:
				{
					array2 = null;
					float num3 = (this.ᜆ as spr\u1DA4).ᜈ().Width;
					num2 = 8;
					continue;
				}
				case 7:
					goto IL_0444;
				case 8:
					if ((this.ᜅ() as TextRange).OwnerParagraph != null)
					{
						num2 = 17;
						continue;
					}
					goto IL_03E8;
				case 9:
					if (true)
					{
					}
					A_1 = array2[0].ᜀ(base.\u171E());
					num2 = 16;
					continue;
				case 10:
				{
					string text;
					spr\u1C7D spr_u1C7D;
					array3[0] = new spr\u208E(spr_u1C7D, text);
					string[] array;
					array3[1] = new spr\u208E(spr_u1C7D, array[array.Length - 1].TrimStart(new char[0]));
					num2 = 24;
					continue;
				}
				case 11:
					return;
				case 12:
				{
					sprℐ sprℐ;
					float num3 = (this.ᜆ as spr\u1DA4).ᜈ().Width - (float)(sprℐ.ᜰ().ᜃ() + sprℐ.ᜰ().ᜂ() + (double)sprℐ.\u171B() + (double)sprℐ.ᜢ());
					num2 = 3;
					continue;
				}
				case 13:
					goto IL_02CC;
				case 14:
				{
					string[] array;
					spr\u1C7D spr_u1C7D;
					array3[0] = new spr\u208E(spr_u1C7D, array[0]);
					string text;
					array3[1] = new spr\u208E(spr_u1C7D, text.TrimStart(new char[0]));
					num2 = 7;
					continue;
				}
				case 15:
					num2 = 23;
					continue;
				case 16:
					if (!this.ᜅ.ᜀ(A_1))
					{
						num2 = 5;
						continue;
					}
					goto IL_020D;
				case 17:
				{
					sprℐ sprℐ = ((spr\u1AB8)(this.ᜅ() as TextRange).OwnerParagraph).ᜀ() as sprℐ;
					num2 = 2;
					continue;
				}
				case 18:
					array2 = new spr\u17BA[] { A_0, A_0 };
					num2 = 21;
					continue;
				case 20:
					num2 = 25;
					continue;
				case 21:
					goto IL_0412;
				case 22:
					if (array2 != null)
					{
						num2 = 9;
						continue;
					}
					return;
				case 23:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_027A;
					default:
					{
						if (false)
						{
						}
						float num3;
						if (A_1.Width > num3)
						{
							num2 = 14;
							continue;
						}
						goto IL_0102;
					}
					}
					break;
				case 24:
					goto IL_0444;
				case 25:
					if (A_1.Height <= this.ᜅ.ᜆ().Height)
					{
						num2 = 6;
						continue;
					}
					goto IL_02D1;
				case 26:
					goto IL_027A;
				case 27:
					goto IL_01E3;
				case 28:
					goto IL_0412;
				case 29:
					goto IL_01E3;
				case 30:
				{
					float num3 = base.\u171E().ᜂ(this.ᜅ() as TextRange);
					num2 = 31;
					continue;
				}
				case 31:
					goto IL_03E8;
				case 32:
				{
					if (base.\u171A() is sprḈ)
					{
						num2 = 18;
						continue;
					}
					spr\u1C7D spr_u1C7D = this.ᜅ() as spr\u1C7D;
					string text = "";
					string[] array = (this.ᜅ() as TextRange).Text.Split(new char[] { ' ' });
					array3 = new spr\u17BA[2];
					num2 = 1;
					continue;
				}
				}
				if (A_0 != null)
				{
					num2 = 20;
					continue;
				}
				goto IL_02D1;
				IL_0102:
				num4 = 0;
				num2 = 27;
				continue;
				IL_01E3:
				num2 = 4;
				continue;
				IL_026E:
				num2 = 26;
				continue;
				IL_027A:
				if ((this.ᜅ() as TextRange).OwnerParagraph.IsInCell)
				{
					num2 = 30;
					continue;
				}
				goto IL_03E8;
				IL_02D1:
				this.ᜀ = LayoutState.NotFitted;
				this.ᜇ = A_1.Height > this.ᜅ.ᜆ().Height;
				num2 = 11;
				continue;
				IL_03E8:
				num2 = 32;
				continue;
				IL_0412:
				this.ᜀ = LayoutState.NotFitted;
				num2 = 22;
				continue;
				IL_0444:
				array2 = array3;
				num2 = 28;
			}
			IL_020D:
			this.ᜀ(A_1, array2[0]);
			this.ᜁ = array2[1];
			this.ᜀ = LayoutState.Splitted;
			return;
			IL_02CC:
			goto IL_020D;
		}
		}
	}

	// Token: 0x060008F0 RID: 2288 RVA: 0x00078828 File Offset: 0x00077828
	internal new bool ᜁ(string A_0)
	{
		int num = 6;
		bool flag;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return false;
			case 1:
			{
				char[] array;
				int num2;
				if (array[num2] > 'ÿ')
				{
					num = 3;
					continue;
				}
				num2++;
				num = 2;
				continue;
			}
			case 2:
				goto IL_0076;
			case 3:
				flag = true;
				num = 5;
				continue;
			case 4:
			{
				char[] array;
				int num2;
				if (num2 >= array.Length)
				{
					num = 8;
					continue;
				}
				char c = array[num2];
				num = 1;
				continue;
			}
			case 5:
				goto IL_00DC;
			case 7:
				goto IL_0076;
			case 8:
				goto IL_008F;
			}
			if (!string.IsNullOrEmpty(A_0))
			{
				char[] array = A_0.ToCharArray();
				flag = false;
				int num2 = 0;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003C;
				}
				if (false)
				{
				}
				num = 7;
				continue;
			}
			IL_003C:
			num = 0;
			continue;
			IL_0076:
			num = 4;
		}
		return false;
		IL_008F:
		IL_00DC:
		if (true)
		{
		}
		return flag;
	}

	// Token: 0x060008F1 RID: 2289 RVA: 0x0007891C File Offset: 0x0007791C
	internal new bool ᜀ(SizeF A_0, RectangleF A_1)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = this.ᜇ();
				int num2 = 12;
				for (;;)
				{
					TextRange textRange;
					SizeF sizeF2;
					switch (num2)
					{
					case 0:
						goto IL_02D9;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0379;
						default:
							if (false)
							{
							}
							goto IL_021F;
						}
						break;
					case 2:
						if ((this.ᜅ() as TextRange).PreviousSibling == null)
						{
							num2 = 0;
							continue;
						}
						return flag;
					case 3:
						if (!((this.ᜅ() as TextRange).PreviousSibling as TextRange).Text.EndsWith(""))
						{
							num2 = 9;
							continue;
						}
						goto IL_02D9;
					case 4:
						goto IL_0379;
					case 5:
						if (((this.ᜅ() as TextRange).NextSibling as TextRange).Text.EndsWith(""))
						{
							num2 = 19;
							continue;
						}
						return flag;
					case 6:
					{
						int num3;
						if (num3 != -1)
						{
							num2 = 13;
							continue;
						}
						return flag;
					}
					case 7:
						return flag;
					case 8:
						if (textRange.CharacterFormat.FontSize == 0f)
						{
							num2 = 25;
							continue;
						}
						goto IL_021F;
					case 9:
						goto IL_016E;
					case 10:
					{
						SizeF sizeF;
						if (sizeF.Width > A_1.Width)
						{
							num2 = 16;
							continue;
						}
						goto IL_0280;
					}
					case 11:
					{
						SizeF sizeF = A_0 + sizeF2;
						num2 = 10;
						continue;
					}
					case 12:
						if ((this.ᜅ() as TextRange).PreviousSibling != null)
						{
							num2 = 23;
							continue;
						}
						goto IL_016E;
					case 13:
						textRange = (this.ᜅ() as TextRange).NextSibling as TextRange;
						num2 = 8;
						continue;
					case 14:
						num2 = 5;
						continue;
					case 15:
						if (A_0.Width <= A_1.Width)
						{
							num2 = 11;
							continue;
						}
						goto IL_0280;
					case 16:
						flag = true;
						num2 = 20;
						continue;
					case 17:
						if ((this.ᜅ() as TextRange).Text.StartsWith(""))
						{
							num2 = 24;
							continue;
						}
						return flag;
					case 18:
						if ((this.ᜅ() as TextRange).PreviousSibling is TextRange)
						{
							num2 = 26;
							continue;
						}
						goto IL_016E;
					case 19:
					{
						int num3 = ((this.ᜅ() as TextRange).NextSibling as TextRange).Text.IndexOf(ClipboardData.b("䭪", num));
						num2 = 6;
						continue;
					}
					case 20:
						return flag;
					case 21:
						if (((this.ᜅ() as TextRange).NextSibling as TextRange).Text.StartsWith(""))
						{
							num2 = 14;
							continue;
						}
						return flag;
					case 22:
						num2 = 21;
						continue;
					case 23:
						if (true)
						{
						}
						num2 = 18;
						continue;
					case 24:
						num2 = 4;
						continue;
					case 25:
						textRange.CharacterFormat.FontSize = (this.ᜅ() as TextRange).CharacterFormat.FontSize;
						num2 = 1;
						continue;
					case 26:
						num2 = 3;
						continue;
					}
					break;
					IL_016E:
					num2 = 2;
					continue;
					IL_021F:
					sizeF2 = base.\u171E().ᜀ(textRange, textRange.Text.Substring(0, textRange.Text.IndexOf(ClipboardData.b("䭪", num)) + 1));
					num2 = 15;
					continue;
					IL_0280:
					flag = false;
					num2 = 7;
					continue;
					IL_02D9:
					num2 = 17;
					continue;
					IL_0379:
					if (!(this.ᜅ() as TextRange).Text.EndsWith(""))
					{
						return flag;
					}
					num2 = 22;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x060008F2 RID: 2290 RVA: 0x00078D58 File Offset: 0x00077D58
	internal new bool ᜇ()
	{
		int num = 6;
		bool flag;
		for (;;)
		{
			flag = true;
			int num2 = 23;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 10;
					continue;
				case 1:
					goto IL_0241;
				case 2:
					if (((this.ᜅ() as TextRange).NextSibling as TextRange).Text.StartsWith(""))
					{
						num2 = 26;
						continue;
					}
					goto IL_0241;
				case 3:
					num2 = 5;
					continue;
				case 4:
					if (((this.ᜅ() as TextRange).PreviousSibling as TextRange).Text.EndsWith(""))
					{
						num2 = 8;
						continue;
					}
					return flag;
				case 5:
					if (!((this.ᜅ() as TextRange).NextSibling as TextRange).Text.StartsWith(ClipboardData.b("䁫", num)))
					{
						num2 = 12;
						continue;
					}
					goto IL_0241;
				case 6:
					num2 = 9;
					continue;
				case 7:
					num2 = 4;
					continue;
				case 8:
					num2 = 17;
					continue;
				case 9:
					if ((this.ᜅ() as TextRange).Text.EndsWith(""))
					{
						num2 = 19;
						continue;
					}
					return flag;
				case 10:
					if (true)
					{
					}
					if (!((this.ᜅ() as TextRange).NextSibling as TextRange).Text.StartsWith(ClipboardData.b("䱫", num)))
					{
						num2 = 18;
						continue;
					}
					goto IL_0241;
				case 11:
					if (!((this.ᜅ() as TextRange).NextSibling as TextRange).Text.EndsWith(""))
					{
						num2 = 1;
						continue;
					}
					return flag;
				case 12:
					num2 = 20;
					continue;
				case 13:
					if ((this.ᜅ() as TextRange).PreviousSibling is TextRange)
					{
						num2 = 7;
						continue;
					}
					return flag;
				case 14:
					if (!(this.ᜅ() as TextRange).Text.EndsWith(ClipboardData.b("䉫", num)))
					{
						num2 = 21;
						continue;
					}
					goto IL_0241;
				case 15:
					num2 = 13;
					continue;
				case 16:
					num2 = 14;
					continue;
				case 17:
					if ((this.ᜅ() as TextRange).Text.StartsWith(""))
					{
						num2 = 6;
						continue;
					}
					return flag;
				case 18:
					num2 = 25;
					continue;
				case 19:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0183;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 20:
					if ((this.ᜅ() as TextRange).PreviousSibling != null)
					{
						num2 = 15;
						continue;
					}
					return flag;
				case 21:
					num2 = 24;
					continue;
				case 22:
					return flag;
				case 23:
					if (!(this.ᜅ() as TextRange).Text.EndsWith(ClipboardData.b("䱫", num)))
					{
						num2 = 16;
						continue;
					}
					goto IL_0241;
				case 24:
					if (!(this.ᜅ() as TextRange).Text.EndsWith(ClipboardData.b("䁫", num)))
					{
						num2 = 0;
						continue;
					}
					goto IL_0241;
				case 25:
					if (!((this.ᜅ() as TextRange).NextSibling as TextRange).Text.StartsWith(ClipboardData.b("䉫", num)))
					{
						num2 = 3;
						continue;
					}
					goto IL_0241;
				case 26:
					goto IL_0183;
				}
				break;
				IL_0183:
				num2 = 11;
				continue;
				IL_0241:
				flag = false;
				num2 = 22;
			}
		}
		return flag;
	}

	// Token: 0x060008F3 RID: 2291 RVA: 0x00079174 File Offset: 0x00078174
	internal new void ᜁ(spr\u2297 A_0, SizeF A_1, ref RectangleF A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				Paragraph paragraph = null;
				int num = 20;
				for (;;)
				{
					int num2;
					float num4;
					float num3;
					RectangleF rectangleF;
					RectangleF rectangleF2;
					switch (num)
					{
					case 0:
						if (A_0 is DocPicture)
						{
							num = 61;
							continue;
						}
						goto IL_0F7E;
					case 1:
					{
						DocumentObject documentObject;
						if (documentObject == null)
						{
							num = 19;
							continue;
						}
						num = 115;
						continue;
					}
					case 2:
						if (A_2.Y + A_1.Height >= spr\u25E5.ᜄ[num2].Y)
						{
							num = 62;
							continue;
						}
						goto IL_048B;
					case 3:
						if (A_2.X < spr\u25E5.ᜄ[num2].Right)
						{
							num = 102;
							continue;
						}
						goto IL_0B40;
					case 4:
					{
						DocumentObject documentObject;
						if (!(documentObject is Paragraph))
						{
							num = 83;
							continue;
						}
						goto IL_04A0;
					}
					case 5:
						A_2.Width -= spr\u25E5.ᜄ[num2].Right - A_2.X;
						A_2.X = spr\u25E5.ᜄ[num2].Right;
						base.ᜃ(A_2);
						num = 30;
						continue;
					case 6:
						if (num2 >= spr\u25E5.ᜄ.Count)
						{
							num = 23;
							continue;
						}
						num = 31;
						continue;
					case 7:
						if (A_2.X > spr\u25E5.ᜄ[num2].Right)
						{
							num = 52;
							continue;
						}
						goto IL_0B04;
					case 8:
						num = 55;
						continue;
					case 9:
						num = 125;
						continue;
					case 10:
						if (A_2.X >= spr\u25E5.ᜄ[num2].X)
						{
							num = 21;
							continue;
						}
						goto IL_0B40;
					case 11:
						goto IL_0EAA;
					case 12:
						num3 = Math.Abs(num4);
						goto IL_0F6B;
					case 13:
						if (A_2.Y + A_1.Height < spr\u25E5.ᜄ[num2].Bottom)
						{
							num = 46;
							continue;
						}
						goto IL_056B;
					case 14:
						goto IL_048B;
					case 15:
						if (A_2.X > spr\u25E5.ᜄ[num2].X)
						{
							num = 109;
							continue;
						}
						goto IL_0B04;
					case 16:
						goto IL_091B;
					case 17:
						num = 49;
						continue;
					case 18:
						A_2.Y = spr\u25E5.ᜄ[num2].Bottom;
						A_2.Height -= spr\u25E5.ᜄ[num2].Height;
						base.ᜃ(A_2);
						num = 88;
						continue;
					case 19:
						goto IL_04A0;
					case 20:
						goto IL_023C;
					case 21:
						num = 3;
						continue;
					case 22:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_023C;
						default:
							if (false)
							{
							}
							num = 74;
							continue;
						}
						break;
					case 23:
						return;
					case 24:
						num = 80;
						continue;
					case 25:
						goto IL_11D5;
					case 26:
						num = 123;
						continue;
					case 27:
					{
						DocumentObject documentObject;
						if (documentObject != null)
						{
							num = 79;
							continue;
						}
						goto IL_062D;
					}
					case 28:
						if (!(this.ᜆ as spr\u1DA4).ᜁ())
						{
							num = 36;
							continue;
						}
						return;
					case 29:
						if (A_2.Y >= spr\u25E5.ᜄ[num2].Y)
						{
							num = 47;
							continue;
						}
						goto IL_091B;
					case 30:
						goto IL_048B;
					case 31:
						if (rectangleF.X <= spr\u25E5.ᜄ[num2].Right + 16f)
						{
							num = 22;
							continue;
						}
						goto IL_048B;
					case 32:
						if (A_2.Width < 16f)
						{
							num = 107;
							continue;
						}
						A_2.X = spr\u25E5.ᜄ[num2].Right;
						base.ᜃ(A_2);
						num = 105;
						continue;
					case 33:
						goto IL_028F;
					case 34:
						if (A_2.Y >= spr\u25E5.ᜄ[num2].Bottom)
						{
							num = 16;
							continue;
						}
						goto IL_0E7C;
					case 35:
						if (A_0 is ParagraphBase)
						{
							num = 90;
							continue;
						}
						goto IL_028F;
					case 36:
						num = 122;
						continue;
					case 37:
						goto IL_0E7C;
					case 38:
						if (A_2.Y + A_1.Height < spr\u25E5.ᜄ[num2].Bottom)
						{
							num = 37;
							continue;
						}
						goto IL_048B;
					case 39:
						return;
					case 40:
						if (A_2.Y + A_1.Height >= spr\u25E5.ᜄ[num2].Y)
						{
							num = 124;
							continue;
						}
						goto IL_056B;
					case 41:
						goto IL_048B;
					case 42:
						goto IL_0F7E;
					case 43:
						if (paragraph.Format.FrameVerticalPos != 2)
						{
							num = 39;
							continue;
						}
						goto IL_08C6;
					case 44:
						num4 = (float)(((spr\u1AB8)(A_0 as ParagraphBase).OwnerParagraph).ᜀ() as sprℐ).ᜰ().ᜂ();
						num = 11;
						continue;
					case 45:
						if (paragraph != null)
						{
							num = 24;
							continue;
						}
						goto IL_08C6;
					case 46:
						goto IL_06F7;
					case 47:
						num = 34;
						continue;
					case 48:
						if (spr\u25E5.ᜄ.Count > 0)
						{
							num = 121;
							continue;
						}
						return;
					case 49:
						if (spr\u25E5.ᜅ[num2] != TextWrappingStyle.Behind)
						{
							num = 60;
							continue;
						}
						goto IL_056B;
					case 50:
						if (spr\u25E5.ᜅ[num2] == TextWrappingStyle.TopAndBottom)
						{
							num = 18;
							continue;
						}
						goto IL_048B;
					case 51:
						num = 43;
						continue;
					case 52:
						A_2.Width = this.ᜅ.ᜆ().Width;
						base.ᜃ(A_2);
						num = 68;
						continue;
					case 53:
						if (A_2.X + A_1.Width > spr\u25E5.ᜄ[num2].X)
						{
							num = 72;
							continue;
						}
						goto IL_062D;
					case 54:
						paragraph = ((A_0 as spr\u208E).ᜂ() as TextRange).OwnerParagraph;
						num = 112;
						continue;
					case 55:
						if (A_2.Y >= spr\u25E5.ᜄ[num2].Bottom)
						{
							num = 96;
							continue;
						}
						goto IL_06F7;
					case 56:
					{
						Paragraph paragraph2;
						num4 = (float)(((spr\u1AB8)paragraph2).ᜀ() as sprℐ).ᜰ().ᜂ();
						num = 86;
						continue;
					}
					case 57:
						if (paragraph.Format.IsFrame)
						{
							num = 116;
							continue;
						}
						goto IL_0697;
					case 58:
						num = 53;
						continue;
					case 59:
						goto IL_048B;
					case 60:
					{
						DocumentObject documentObject = A_0 as DocumentObject;
						num = 93;
						continue;
					}
					case 61:
						paragraph = (A_0 as DocPicture).OwnerParagraph;
						num = 106;
						continue;
					case 62:
						num = 38;
						continue;
					case 63:
					{
						Paragraph paragraph2 = (A_0 as TextRange).CharacterFormat.BaseFormat.OwnerBase as Paragraph;
						num = 130;
						continue;
					}
					case 64:
						if (A_2.Y >= spr\u25E5.ᜄ[num2].Y)
						{
							num = 8;
							continue;
						}
						goto IL_0724;
					case 65:
						if (A_2.X < spr\u25E5.ᜄ[num2].X)
						{
							num = 58;
							continue;
						}
						goto IL_062D;
					case 66:
						if (A_2.Width < 16f)
						{
							num = 71;
							continue;
						}
						A_2.X = spr\u25E5.ᜄ[num2].Right;
						base.ᜃ(A_2);
						num = 41;
						continue;
					case 67:
						goto IL_048B;
					case 68:
						goto IL_048B;
					case 69:
						num = 57;
						continue;
					case 70:
						if (spr\u25E5.ᜅ[num2] != TextWrappingStyle.Inline)
						{
							num = 114;
							continue;
						}
						goto IL_056B;
					case 71:
						A_2.Y = spr\u25E5.ᜄ[num2].Bottom;
						A_2.Width = this.ᜅ.ᜆ().Width;
						A_2.Height -= spr\u25E5.ᜄ[num2].Bottom - A_2.Y;
						base.ᜃ(A_2);
						num = 67;
						continue;
					case 72:
						A_2.Y = spr\u25E5.ᜄ[num2].Bottom;
						A_2.Height -= spr\u25E5.ᜄ[num2].Height;
						base.ᜃ(A_2);
						num = 76;
						continue;
					case 73:
						num = 132;
						continue;
					case 74:
						if (rectangleF.Right >= spr\u25E5.ᜄ[num2].X - 16f)
						{
							num = 73;
							continue;
						}
						goto IL_048B;
					case 75:
						paragraph = (A_0 as TextRange).OwnerParagraph;
						num = 42;
						continue;
					case 76:
						goto IL_048B;
					case 77:
						goto IL_11D5;
					case 78:
					{
						DocumentObject documentObject = documentObject.Owner;
						num = 99;
						continue;
					}
					case 79:
						num = 104;
						continue;
					case 80:
						if (paragraph.Format != null)
						{
							num = 51;
							continue;
						}
						goto IL_08C6;
					case 81:
						if (A_0 is spr\u208E)
						{
							num = 111;
							continue;
						}
						goto IL_0FA1;
					case 82:
						if (spr\u25E5.ᜅ[num2] != TextWrappingStyle.InFrontOfText)
						{
							num = 17;
							continue;
						}
						goto IL_056B;
					case 83:
						num = 1;
						continue;
					case 84:
						if (rectangleF2.X > A_2.X)
						{
							num = 127;
							continue;
						}
						goto IL_06BB;
					case 85:
						num = 65;
						continue;
					case 86:
						goto IL_0EAA;
					case 87:
						A_2.Width = this.ᜅ.ᜇ().Right - spr\u25E5.ᜄ[num2].Right - num4;
						num = 97;
						continue;
					case 88:
						goto IL_048B;
					case 89:
						if (num4 >= 0f)
						{
							num = 9;
							continue;
						}
						num = 12;
						continue;
					case 90:
						num = 101;
						continue;
					case 91:
						if ((A_0 as spr\u208E).ᜂ() is TextRange)
						{
							num = 54;
							continue;
						}
						goto IL_0FA1;
					case 92:
						if (A_2.Width < 16f)
						{
							num = 87;
							continue;
						}
						base.ᜃ(A_2);
						num = 14;
						continue;
					case 93:
						goto IL_0605;
					case 94:
						A_2.Width = spr\u25E5.ᜄ[num2].X - A_2.X - num4;
						num = 92;
						continue;
					case 95:
						num = 64;
						continue;
					case 96:
						goto IL_0724;
					case 97:
						if (A_2.Width < 16f)
						{
							num = 100;
							continue;
						}
						goto IL_048B;
					case 98:
					{
						DocumentObject documentObject;
						if (documentObject != null)
						{
							num = 78;
							continue;
						}
						goto IL_04A0;
					}
					case 99:
						goto IL_0605;
					case 100:
						A_2.Y = spr\u25E5.ᜄ[num2].Bottom;
						A_2.Height -= spr\u25E5.ᜄ[num2].Height;
						base.ᜃ(A_2);
						num = 59;
						continue;
					case 101:
						if ((A_0 as ParagraphBase).OwnerParagraph != null)
						{
							num = 44;
							continue;
						}
						num = 119;
						continue;
					case 102:
						A_2.Width = A_2.Width - (spr\u25E5.ᜄ[num2].Right - A_2.X) - num4;
						num = 32;
						continue;
					case 103:
						goto IL_0697;
					case 104:
					{
						DocumentObject documentObject;
						if (documentObject is Paragraph)
						{
							num = 26;
							continue;
						}
						goto IL_062D;
					}
					case 105:
						goto IL_048B;
					case 106:
						goto IL_0F7E;
					case 107:
						A_2.Width = this.ᜅ.ᜇ().Right - spr\u25E5.ᜄ[num2].Right - num4;
						num = 66;
						continue;
					case 108:
						num = 98;
						continue;
					case 109:
						num = 7;
						continue;
					case 110:
						if (A_2.X < spr\u25E5.ᜄ[num2].Right)
						{
							num = 5;
							continue;
						}
						goto IL_048B;
					case 111:
						num = 91;
						continue;
					case 112:
						goto IL_0F7E;
					case 113:
						if (A_2.Right > spr\u25E5.ᜄ[num2].X)
						{
							num = 94;
							continue;
						}
						goto IL_06BB;
					case 114:
						num = 128;
						continue;
					case 115:
					{
						DocumentObject documentObject;
						if (!(documentObject is Paragraph))
						{
							num = 108;
							continue;
						}
						goto IL_04A0;
					}
					case 116:
						goto IL_04EC;
					case 117:
						if (spr\u25E5.ᜄ.Count > 0)
						{
							num = 129;
							continue;
						}
						goto IL_048B;
					case 118:
						num = 110;
						continue;
					case 119:
						if (A_0 is TextRange)
						{
							if (true)
							{
							}
							num = 63;
							continue;
						}
						goto IL_0EAA;
					case 120:
						num = 82;
						continue;
					case 121:
						num = 28;
						continue;
					case 122:
						if (paragraph != null)
						{
							num = 69;
							continue;
						}
						goto IL_04EC;
					case 123:
					{
						DocumentObject documentObject;
						if ((documentObject as Paragraph).Format.HorizontalAlignment != Spire.Doc.Documents.HorizontalAlignment.Left)
						{
							num = 85;
							continue;
						}
						goto IL_062D;
					}
					case 124:
						num = 13;
						continue;
					case 125:
						num3 = 0f;
						goto IL_0F6B;
					case 126:
						if (paragraph == null)
						{
							num = 103;
							continue;
						}
						return;
					case 127:
						num = 113;
						continue;
					case 128:
						if (spr\u25E5.ᜅ[num2] != TextWrappingStyle.TopAndBottom)
						{
							num = 120;
							continue;
						}
						goto IL_056B;
					case 129:
						num = 29;
						continue;
					case 130:
					{
						Paragraph paragraph2;
						if (paragraph2 != null)
						{
							num = 56;
							continue;
						}
						goto IL_0EAA;
					}
					case 131:
						if (A_2.X > spr\u25E5.ᜄ[num2].X)
						{
							num = 118;
							continue;
						}
						goto IL_048B;
					case 132:
						if (spr\u25E5.ᜄ.Count > 0)
						{
							num = 95;
							continue;
						}
						goto IL_056B;
					}
					break;
					IL_023C:
					if (A_0 is TextRange)
					{
						num = 75;
						continue;
					}
					num = 81;
					continue;
					IL_028F:
					num = 27;
					continue;
					IL_048B:
					num2++;
					num = 25;
					continue;
					IL_04A0:
					num4 = 0f;
					num = 35;
					continue;
					IL_04EC:
					num = 126;
					continue;
					IL_056B:
					num = 117;
					continue;
					IL_0605:
					num = 4;
					continue;
					IL_062D:
					num = 10;
					continue;
					IL_0697:
					rectangleF = (this.ᜆ as spr\u1DA4).ᜈ();
					num2 = 0;
					num = 77;
					continue;
					IL_06BB:
					num = 15;
					continue;
					IL_06F7:
					num = 70;
					continue;
					IL_0724:
					num = 40;
					continue;
					IL_08C6:
					num = 48;
					continue;
					IL_091B:
					num = 2;
					continue;
					IL_0B04:
					num = 131;
					continue;
					IL_0B40:
					rectangleF2 = spr\u25E5.ᜄ[num2];
					num = 84;
					continue;
					IL_0E7C:
					num = 50;
					continue;
					IL_0EAA:
					num = 89;
					continue;
					IL_0F6B:
					num4 = num3;
					num = 33;
					continue;
					IL_0F7E:
					num = 45;
					continue;
					IL_0FA1:
					num = 0;
					continue;
					IL_11D5:
					num = 6;
				}
			}
			return;
		}
	}

	// Token: 0x060008F4 RID: 2292 RVA: 0x0007A380 File Offset: 0x00079380
	protected override void ᜈ()
	{
		for (;;)
		{
			spr\u1DBA spr_u1DBA = base.\u171A() as spr\u1DBA;
			int num = 8;
			for (;;)
			{
				bool flag;
				bool flag2;
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 1:
					flag = false;
					goto IL_00D2;
				case 2:
					num = 6;
					continue;
				case 3:
					goto IL_00B9;
				case 4:
					this.ᜆ.ᜀ(this.ᜃ);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B9;
					default:
						if (false)
						{
						}
						num = 7;
						continue;
					}
					break;
				case 5:
					if (flag2)
					{
						num = 2;
						continue;
					}
					return;
				case 6:
					if (this.ᜃ != null)
					{
						num = 4;
						continue;
					}
					return;
				case 7:
					return;
				case 8:
					if (spr_u1DBA == null)
					{
						num = 0;
						continue;
					}
					num = 3;
					continue;
				}
				break;
				IL_00D2:
				flag2 = flag;
				if (true)
				{
				}
				num = 5;
				continue;
				IL_00B9:
				flag = spr_u1DBA.ᜀ() > -1;
				goto IL_00D2;
			}
		}
	}

	// Token: 0x060008F5 RID: 2293 RVA: 0x0007A488 File Offset: 0x00079488
	private new void ᜀ(spr\u2297 A_0, SizeF A_1, ref RectangleF A_2)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
			{
				TextRange textRange = A_0 as TextRange;
				num = 6;
				continue;
			}
			case 1:
			{
				Paragraph ownerParagraph;
				if (ownerParagraph.IsInCell)
				{
					num = 4;
					continue;
				}
				return;
			}
			case 3:
			{
				Paragraph ownerParagraph;
				if (ownerParagraph.Owner is TableCell)
				{
					num = 5;
					continue;
				}
				return;
			}
			case 4:
				num = 3;
				continue;
			case 5:
			{
				Paragraph ownerParagraph;
				float right = (ownerParagraph.Owner.Owner.Owner as Table).TableFormat.Paddings.Right;
				A_2 = new RectangleF(A_2.X, A_2.Y, A_2.Width + right, A_2.Height);
				base.ᜃ(A_2);
				num = 10;
				continue;
			}
			case 6:
				if (A_0 is TextRange)
				{
					num = 7;
					continue;
				}
				return;
			case 7:
				num = 9;
				continue;
			case 8:
			{
				TextRange textRange;
				Paragraph ownerParagraph = textRange.OwnerParagraph;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 1;
					continue;
				}
				break;
			}
			case 9:
			{
				TextRange textRange;
				if (textRange.OwnerParagraph != null)
				{
					num = 8;
					continue;
				}
				return;
			}
			case 10:
				return;
			}
			IL_003C:
			if (A_1.Width > A_2.Width)
			{
				if (true)
				{
				}
				num = 0;
				continue;
			}
			break;
			goto IL_003C;
		}
	}

	// Token: 0x060008F6 RID: 2294 RVA: 0x0007A618 File Offset: 0x00079618
	private new void ᜀ(SizeF A_0, spr\u1AB8 A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				double num = (double)A_0.Width + base.\u171A().ᜊ().ᜃ() + base.\u171A().ᜊ().ᜂ();
				double num2 = (double)A_0.Height + base.\u171A().ᜊ().ᜁ() + base.\u171A().ᜊ().ᜀ();
				double num3 = 0.0;
				double num4 = 0.0;
				bool flag = false;
				DocPicture docPicture = null;
				int num5 = 145;
				for (;;)
				{
					float num6;
					double num12;
					double num14;
					sprᡌ sprᡌ;
					float num18;
					int num20;
					ParagraphBase paragraphBase;
					bool flag4;
					Paragraph paragraph;
					ShapeVerticalAlignment verticalAlignment3;
					HorizontalOrigin horizontalOrigin;
					int num22;
					VerticalOrigin verticalOrigin;
					switch (num5)
					{
					case 0:
					{
						ShapeVerticalAlignment verticalAlignment;
						switch (verticalAlignment)
						{
						case ShapeVerticalAlignment.None:
							goto IL_1A37;
						case ShapeVerticalAlignment.Top:
							num4 = 0.0;
							num5 = 95;
							continue;
						case ShapeVerticalAlignment.Center:
						{
							float num7;
							num4 = (double)((num6 - num7) / 2f);
							num5 = 103;
							continue;
						}
						case ShapeVerticalAlignment.Bottom:
						{
							float num7;
							num4 = (double)(num6 - num7);
							num5 = 122;
							continue;
						}
						case ShapeVerticalAlignment.Inside:
						{
							float num8;
							num4 = (double)num8;
							num5 = 69;
							continue;
						}
						case ShapeVerticalAlignment.Outside:
						{
							float num7;
							float num9;
							num4 = (double)(num6 - num9 - num7);
							num5 = 131;
							continue;
						}
						default:
							num5 = 10;
							continue;
						}
						break;
					}
					case 1:
					{
						bool flag2;
						if (flag2)
						{
							num5 = 71;
							continue;
						}
						float num10;
						float num11;
						num3 = (double)((num10 - num11) / 2f);
						num5 = 114;
						continue;
					}
					case 2:
					{
						Section section;
						if (section != null)
						{
							num5 = 110;
							continue;
						}
						num3 = (double)(this.ᜅ.ᜆ().X + docPicture.HorizontalPosition);
						num5 = 36;
						continue;
					}
					case 3:
						goto IL_155E;
					case 4:
						num5 = 84;
						continue;
					case 5:
						return;
					case 6:
						if (docPicture.LayoutInCell)
						{
							num5 = 188;
							continue;
						}
						goto IL_06F6;
					case 7:
						num12 = (double)0f;
						goto IL_13DD;
					case 8:
					{
						float num11;
						float num13;
						num12 = (double)(num13 - num11);
						goto IL_13DD;
					}
					case 9:
					{
						float num11;
						float num13;
						if (num11 <= num13)
						{
							num5 = 105;
							continue;
						}
						num5 = 7;
						continue;
					}
					case 10:
						num5 = 27;
						continue;
					case 11:
						goto IL_17D2;
					case 12:
						num5 = 6;
						continue;
					case 13:
					{
						float num10;
						float num15;
						num14 = (double)(num10 - num15);
						goto IL_0D29;
					}
					case 14:
					{
						DocumentObject documentObject = documentObject.Owner;
						num5 = 158;
						continue;
					}
					case 15:
						this.ᜃ.ᜀ(new RectangleF((float)((double)this.ᜅ.ᜆ().X - base.\u171A().ᜊ().ᜃ() + num3), (float)((double)this.ᜅ.ᜆ().Y - base.\u171A().ᜊ().ᜁ() + num4), (float)num, (float)num2));
						num5 = 99;
						continue;
					case 16:
						num5 = 177;
						continue;
					case 17:
					{
						ShapeVerticalAlignment verticalAlignment2;
						switch (verticalAlignment2)
						{
						case ShapeVerticalAlignment.None:
							goto IL_1A37;
						case ShapeVerticalAlignment.Top:
						{
							float num16;
							num4 = (double)(docPicture.VerticalPosition + num16) - base.\u171A().ᜊ().ᜁ();
							num5 = 139;
							continue;
						}
						case ShapeVerticalAlignment.Center:
						{
							float num7;
							float num16;
							float num17;
							num4 = (double)(num16 + (num17 - num7) / 2f) - base.\u171A().ᜊ().ᜁ();
							num5 = 153;
							continue;
						}
						case ShapeVerticalAlignment.Bottom:
						{
							float num7;
							float num17;
							num4 = (double)(num17 - num7) - base.\u171A().ᜊ().ᜁ();
							num5 = 48;
							continue;
						}
						case ShapeVerticalAlignment.Inside:
						{
							float num16;
							num4 = (double)(docPicture.VerticalPosition + num16) - base.\u171A().ᜊ().ᜁ();
							num5 = 21;
							continue;
						}
						case ShapeVerticalAlignment.Outside:
						{
							float num7;
							float num17;
							num4 = (double)(num17 - num7) - base.\u171A().ᜊ().ᜁ();
							num5 = 169;
							continue;
						}
						default:
							num5 = 20;
							continue;
						}
						break;
					}
					case 18:
						if (sprᡌ.ᜂ().ᜁ() == TextWrappingStyle.TopAndBottom)
						{
							num5 = 163;
							continue;
						}
						return;
					case 19:
					{
						float num11;
						num3 = (double)(base.\u171E().ᜂ(docPicture) - num11);
						num5 = 168;
						continue;
					}
					case 20:
						num5 = 186;
						continue;
					case 21:
						goto IL_1A37;
					case 22:
					{
						bool flag2;
						if (flag2)
						{
							num5 = 35;
							continue;
						}
						num3 = (double)docPicture.HorizontalPosition;
						num5 = 173;
						continue;
					}
					case 23:
						if (base.\u171A().ᜈ())
						{
							num5 = 85;
							continue;
						}
						goto IL_135C;
					case 24:
						num2 = (double)this.ᜅ.ᜆ().Height;
						num5 = 93;
						continue;
					case 25:
						goto IL_1A37;
					case 26:
						goto IL_1BE5;
					case 27:
						goto IL_1A37;
					case 28:
						goto IL_1BE5;
					case 29:
						goto IL_1BE5;
					case 30:
						if (sprᡌ.ᜂ().ᜁ() != TextWrappingStyle.Behind)
						{
							num5 = 76;
							continue;
						}
						goto IL_0A15;
					case 31:
					{
						bool flag3 = false;
						num5 = 81;
						continue;
					}
					case 32:
						goto IL_17D2;
					case 33:
						goto IL_0572;
					case 34:
						if (!(docPicture.OwnerParagraph.Owner.Owner.Owner as Table).IsSDTTable)
						{
							num5 = 156;
							continue;
						}
						goto IL_0D5A;
					case 35:
					{
						sprḰ sprḰ = (docPicture.OwnerParagraph.OwnerTextBody as TableCell).ᜀ;
						num3 = (double)((docPicture.OwnerParagraph.OwnerTextBody as TableCell).ᜀ as spr\u2032).ᜍ() - sprḰ.ᜋ().ᜃ() - sprḰ.ᜊ().ᜃ() + (double)docPicture.HorizontalPosition;
						num5 = 175;
						continue;
					}
					case 36:
						goto IL_155E;
					case 37:
						goto IL_1A37;
					case 38:
						goto IL_1BE5;
					case 39:
						if (sprᡌ.ᜂ().ᜁ() != TextWrappingStyle.Inline)
						{
							num5 = 137;
							continue;
						}
						goto IL_0A15;
					case 40:
						if ((A_1 as DocPicture).ShapeInfo != null)
						{
							num5 = 80;
							continue;
						}
						goto IL_184E;
					case 41:
						num5 = 74;
						continue;
					case 42:
						if ((A_1 as DocPicture).ShapeInfo == null)
						{
							num5 = 87;
							continue;
						}
						num5 = 57;
						continue;
					case 43:
						goto IL_17D2;
					case 44:
					{
						DocumentObject documentObject;
						if ((documentObject as Table).IsSDTTable)
						{
							num5 = 63;
							continue;
						}
						goto IL_0C02;
					}
					case 45:
						base.\u171E().\u171D().ᜀ(sprᡌ);
						num5 = 51;
						continue;
					case 46:
					{
						float num11;
						float num15;
						if (num11 >= num15)
						{
							num5 = 55;
							continue;
						}
						num5 = 13;
						continue;
					}
					case 47:
						goto IL_1A37;
					case 48:
						goto IL_1A37;
					case 49:
					{
						DocumentObject documentObject;
						if (documentObject is Section)
						{
							num5 = 136;
							continue;
						}
						goto IL_1694;
					}
					case 50:
					{
						float num19;
						num18 = num19;
						num5 = 129;
						continue;
					}
					case 51:
						goto IL_0A15;
					case 52:
					{
						DocumentObject documentObject;
						if (documentObject is Table)
						{
							num5 = 12;
							continue;
						}
						goto IL_06F6;
					}
					case 53:
						if (!flag)
						{
							num5 = 15;
							continue;
						}
						this.ᜃ.ᜀ(new RectangleF((float)(num3 - base.\u171A().ᜊ().ᜃ()), (float)(num4 - base.\u171A().ᜊ().ᜁ()), (float)num, (float)num2));
						num5 = 101;
						continue;
					case 54:
						goto IL_14D5;
					case 55:
						num5 = 125;
						continue;
					case 56:
						goto IL_1A37;
					case 57:
						num20 = (A_1 as DocPicture).ShapeInfo.\u1755();
						goto IL_0A95;
					case 58:
						goto IL_0745;
					case 59:
						num5 = 155;
						continue;
					case 60:
					{
						Section section;
						if (section != null)
						{
							num5 = 117;
							continue;
						}
						num3 = (double)(this.ᜅ.ᜆ().X + docPicture.HorizontalPosition);
						if (true)
						{
						}
						num5 = 73;
						continue;
					}
					case 61:
						if (paragraphBase.Owner is spr\u1AD2)
						{
							num5 = 97;
							continue;
						}
						goto IL_0FB0;
					case 62:
					{
						DocumentObject documentObject = docPicture.Owner;
						num5 = 67;
						continue;
					}
					case 63:
						goto IL_06F6;
					case 64:
					{
						ShapeHorizontalAlignment horizontalAlignment;
						switch (horizontalAlignment)
						{
						case ShapeHorizontalAlignment.None:
							num5 = 22;
							continue;
						case ShapeHorizontalAlignment.Left:
							num5 = 9;
							continue;
						case ShapeHorizontalAlignment.Center:
							num5 = 1;
							continue;
						case ShapeHorizontalAlignment.Right:
							num5 = 138;
							continue;
						default:
							num5 = 134;
							continue;
						}
						break;
					}
					case 65:
					{
						ShapeHorizontalAlignment horizontalAlignment2 = docPicture.HorizontalAlignment;
						num5 = 184;
						continue;
					}
					case 66:
					{
						ShapeHorizontalAlignment horizontalAlignment3;
						switch (horizontalAlignment3)
						{
						case ShapeHorizontalAlignment.None:
							goto IL_1BE5;
						case ShapeHorizontalAlignment.Left:
							num3 = 0.0;
							num5 = 130;
							continue;
						case ShapeHorizontalAlignment.Center:
						{
							float num11;
							float num13;
							num3 = (double)((num13 - num11) / 2f);
							num5 = 150;
							continue;
						}
						case ShapeHorizontalAlignment.Right:
						{
							float num11;
							float num13;
							num3 = (double)(num13 - num11);
							num5 = 28;
							continue;
						}
						default:
							num5 = 124;
							continue;
						}
						break;
					}
					case 67:
						goto IL_15EB;
					case 68:
						goto IL_0FB0;
					case 69:
						goto IL_1A37;
					case 70:
						num5 = 176;
						continue;
					case 71:
					{
						float num11;
						num3 = (double)((base.\u171E().ᜂ(docPicture) - num11) / 2f);
						num5 = 32;
						continue;
					}
					case 72:
						goto IL_1A37;
					case 73:
						goto IL_03AA;
					case 74:
						flag4 = true;
						goto IL_1172;
					case 75:
					{
						DocumentObject documentObject;
						if (documentObject.Owner != null)
						{
							num5 = 14;
							continue;
						}
						goto IL_0C02;
					}
					case 76:
						num5 = 123;
						continue;
					case 77:
						num5 = 40;
						continue;
					case 78:
					{
						ShapeHorizontalAlignment horizontalAlignment4 = docPicture.HorizontalAlignment;
						num5 = 182;
						continue;
					}
					case 79:
						if (paragraph.IsInCell)
						{
							num5 = 16;
							continue;
						}
						goto IL_06AE;
					case 80:
						(A_1 as DocPicture).ShapeInfo.ᜀ(this.ᜃ.ᜁ().Location);
						num5 = 119;
						continue;
					case 81:
						goto IL_1694;
					case 82:
						goto IL_1A37;
					case 83:
						flag4 = (this.ᜅ() as DocPicture).TextWrappingStyle == TextWrappingStyle.Inline;
						goto IL_1172;
					case 84:
						if (num2 > (double)this.ᜅ.ᜆ().Width)
						{
							num5 = 181;
							continue;
						}
						goto IL_135C;
					case 85:
						num5 = 149;
						continue;
					case 86:
						num5 = 54;
						continue;
					case 87:
						num5 = 104;
						continue;
					case 88:
						if (num3 < 0.0)
						{
							num5 = 70;
							continue;
						}
						goto IL_1BE5;
					case 89:
						num5 = 178;
						continue;
					case 90:
						if (docPicture.OwnerParagraph.IsInCell)
						{
							num5 = 167;
							continue;
						}
						goto IL_0D5A;
					case 91:
						if (!(A_1 is DocPicture))
						{
							num5 = 41;
							continue;
						}
						num5 = 79;
						continue;
					case 92:
						num5 = 164;
						continue;
					case 93:
						goto IL_0C92;
					case 94:
						goto IL_1BE5;
					case 95:
						goto IL_1A37;
					case 96:
						goto IL_1BE5;
					case 97:
						paragraph = paragraphBase.Owner.Owner.Owner as Paragraph;
						num5 = 68;
						continue;
					case 98:
					{
						DocumentObject documentObject;
						if (documentObject is Section)
						{
							num5 = 106;
							continue;
						}
						num5 = 52;
						continue;
					}
					case 99:
						goto IL_04A4;
					case 100:
						num5 = 82;
						continue;
					case 101:
						goto IL_04A4;
					case 102:
						goto IL_1BE5;
					case 103:
						goto IL_1A37;
					case 104:
						num20 = 0;
						goto IL_0A95;
					case 105:
						num5 = 8;
						continue;
					case 106:
						goto IL_0C02;
					case 107:
						goto IL_135C;
					case 108:
						num5 = 33;
						continue;
					case 109:
						goto IL_03AA;
					case 110:
					{
						float num13;
						num3 = (double)(num13 + docPicture.HorizontalPosition);
						num5 = 3;
						continue;
					}
					case 111:
						num5 = 18;
						continue;
					case 112:
						num5 = 170;
						continue;
					case 113:
						goto IL_1BE5;
					case 114:
						goto IL_17D2;
					case 115:
						if (sprᡌ.ᜂ().ᜁ() == TextWrappingStyle.Behind)
						{
							num5 = 160;
							continue;
						}
						goto IL_067F;
					case 116:
						num5 = 42;
						continue;
					case 117:
					{
						Section section;
						num3 = (double)(section.PageSetup.Margins.Left + docPicture.HorizontalPosition);
						num5 = 109;
						continue;
					}
					case 118:
						goto IL_1A37;
					case 119:
						goto IL_184E;
					case 120:
					{
						flag = true;
						float num13 = 0f;
						float num15 = 0f;
						float num16 = 0f;
						float num9 = 0f;
						float num8 = 0f;
						float num19 = 0f;
						Section section = null;
						docPicture = A_1 as DocPicture;
						float num10 = 0f;
						num6 = 0f;
						float num21 = 0f;
						float num17 = 0f;
						bool flag3 = true;
						float num11 = docPicture.Width * docPicture.WidthScale / 100f;
						float num7 = docPicture.Height * docPicture.WidthScale / 100f;
						num5 = 128;
						continue;
					}
					case 121:
						goto IL_067F;
					case 122:
						goto IL_1A37;
					case 123:
						if (sprᡌ.ᜂ().ᜁ() != TextWrappingStyle.InFrontOfText)
						{
							num5 = 45;
							continue;
						}
						goto IL_0A15;
					case 124:
						num5 = 38;
						continue;
					case 125:
					{
						float num10;
						float num11;
						num14 = (double)(num10 - num11);
						goto IL_0D29;
					}
					case 126:
						if (docPicture.LayoutInCell)
						{
							num5 = 147;
							continue;
						}
						goto IL_0D5A;
					case 127:
						goto IL_17D2;
					case 128:
						if (docPicture.Owner != null)
						{
							num5 = 62;
							continue;
						}
						goto IL_1694;
					case 129:
						goto IL_0745;
					case 130:
						goto IL_1BE5;
					case 131:
						goto IL_1A37;
					case 132:
						if ((A_1 as DocPicture).TextWrappingStyle == TextWrappingStyle.InFrontOfText)
						{
							num5 = 171;
							continue;
						}
						num5 = 165;
						continue;
					case 133:
						num5 = 132;
						continue;
					case 134:
						num5 = 11;
						continue;
					case 135:
						num5 = 26;
						continue;
					case 136:
					{
						DocumentObject documentObject;
						Section section = documentObject as Section;
						float num13 = section.PageSetup.Margins.Left;
						float num15 = section.PageSetup.Margins.Right;
						float num16 = section.PageSetup.Margins.Top;
						float num9 = section.PageSetup.Margins.Bottom;
						num6 = section.PageSetup.PageSize.Height;
						float num10 = section.PageSetup.PageSize.Width;
						float num21 = section.PageSetup.ClientWidth;
						float num19 = section.PageSetup.FooterDistance;
						float num8 = section.PageSetup.HeaderDistance;
						float num17 = (float)this.ᜅ.ᜂ();
						num5 = 159;
						continue;
					}
					case 137:
						num5 = 30;
						continue;
					case 138:
					{
						bool flag2;
						if (flag2)
						{
							num5 = 19;
							continue;
						}
						num5 = 46;
						continue;
					}
					case 139:
						goto IL_1A37;
					case 140:
						switch (verticalAlignment3)
						{
						case ShapeVerticalAlignment.None:
							goto IL_1A37;
						case ShapeVerticalAlignment.Top:
							num4 = (double)(num6 - num18) - base.\u171A().ᜊ().ᜁ();
							num5 = 157;
							continue;
						case ShapeVerticalAlignment.Center:
						{
							float num7;
							num4 = (double)(num6 - num18 + (num18 - num7) / 2f) - base.\u171A().ᜊ().ᜁ();
							num5 = 56;
							continue;
						}
						case ShapeVerticalAlignment.Bottom:
						{
							float num7;
							num4 = (double)(num6 - num7) - base.\u171A().ᜊ().ᜁ();
							num5 = 25;
							continue;
						}
						case ShapeVerticalAlignment.Inside:
							num4 = (double)(num6 - num18) - base.\u171A().ᜊ().ᜁ();
							num5 = 47;
							continue;
						case ShapeVerticalAlignment.Outside:
						{
							float num7;
							num4 = (double)(num6 - num7) - base.\u171A().ᜊ().ᜁ();
							num5 = 72;
							continue;
						}
						default:
							num5 = 100;
							continue;
						}
						break;
					case 141:
					{
						bool flag3;
						if (flag3)
						{
							num5 = 65;
							continue;
						}
						goto IL_1BE5;
					}
					case 142:
					{
						sprḰ sprḰ2 = (docPicture.OwnerParagraph.OwnerTextBody as TableCell).ᜀ;
						num3 = (double)((docPicture.OwnerParagraph.OwnerTextBody as TableCell).ᜀ as spr\u2032).ᜍ() - sprḰ2.ᜋ().ᜃ() - sprḰ2.ᜊ().ᜃ();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03AA;
						default:
							if (false)
							{
							}
							num5 = 189;
							continue;
						}
						break;
					}
					case 143:
						goto IL_1BE5;
					case 144:
					{
						bool flag2 = false;
						num5 = 90;
						continue;
					}
					case 145:
						if (A_1 is DocPicture)
						{
							num5 = 120;
							continue;
						}
						goto IL_1BE5;
					case 146:
						goto IL_1BE5;
					case 147:
						num5 = 34;
						continue;
					case 148:
						paragraphBase = (A_1 as spr\u208E).ᜂ() as ParagraphBase;
						num5 = 185;
						continue;
					case 149:
						if (A_1 is DocPicture)
						{
							num5 = 59;
							continue;
						}
						goto IL_135C;
					case 150:
						goto IL_1BE5;
					case 151:
						switch (horizontalOrigin)
						{
						case HorizontalOrigin.Margin:
							num5 = 2;
							continue;
						case HorizontalOrigin.Page:
						{
							num3 = (double)docPicture.HorizontalPosition;
							ShapeHorizontalAlignment horizontalAlignment = docPicture.HorizontalAlignment;
							num5 = 64;
							continue;
						}
						case HorizontalOrigin.Column:
							num5 = 60;
							continue;
						case HorizontalOrigin.Character:
							goto IL_14D5;
						case HorizontalOrigin.LeftMarginArea:
						{
							float num13;
							num3 = (double)num13;
							ShapeHorizontalAlignment horizontalAlignment3 = docPicture.HorizontalAlignment;
							num5 = 66;
							continue;
						}
						default:
							num5 = 86;
							continue;
						}
						break;
					case 152:
						if ((A_1 as DocPicture).Image == null)
						{
							num5 = 116;
							continue;
						}
						num5 = 187;
						continue;
					case 153:
						goto IL_1A37;
					case 154:
						goto IL_1BE5;
					case 155:
						if ((this.ᜅ() as DocPicture).TextWrappingStyle == TextWrappingStyle.Inline)
						{
							num5 = 4;
							continue;
						}
						goto IL_135C;
					case 156:
					{
						bool flag2 = true;
						num4 = this.ᜁ(docPicture);
						num3 = this.ᜀ(docPicture);
						num5 = 146;
						continue;
					}
					case 157:
						goto IL_1A37;
					case 158:
						goto IL_15EB;
					case 159:
					{
						Section section;
						if (section.Columns.Count > 1)
						{
							num5 = 31;
							continue;
						}
						goto IL_1694;
					}
					case 160:
					{
						spr\u2591 spr_u = new spr\u2591();
						spr_u.ᜀ(A_1 as DocPicture);
						spr_u.ᜀ(true);
						spr_u.ᜀ(this.ᜃ);
						spr_u.ᜁ(base.\u171E().ᜈ());
						spr_u.ᜀ(num22);
						base.\u171E().\u171D().ᜁ(spr_u);
						num5 = 121;
						continue;
					}
					case 161:
						switch (verticalOrigin)
						{
						case VerticalOrigin.Margin:
						{
							float num16;
							num4 = (double)(num16 + docPicture.VerticalPosition);
							ShapeVerticalAlignment verticalAlignment2 = docPicture.VerticalAlignment;
							num5 = 17;
							continue;
						}
						case VerticalOrigin.Page:
						{
							num4 = (double)docPicture.VerticalPosition;
							ShapeVerticalAlignment verticalAlignment = docPicture.VerticalAlignment;
							num5 = 0;
							continue;
						}
						case VerticalOrigin.Paragraph:
							num4 = (double)(this.ᜅ.ᜆ().Y + docPicture.VerticalPosition);
							num5 = 37;
							continue;
						case VerticalOrigin.Line:
						case VerticalOrigin.TopMarginArea:
							goto IL_0572;
						case VerticalOrigin.BottomMarginArea:
							num18 = 0f;
							num5 = 179;
							continue;
						default:
							num5 = 108;
							continue;
						}
						break;
					case 162:
						goto IL_1BE5;
					case 163:
						goto IL_0F49;
					case 164:
						if ((A_1 as DocPicture).TextWrappingStyle != TextWrappingStyle.Behind)
						{
							num5 = 133;
							continue;
						}
						goto IL_06AE;
					case 165:
						flag4 = true;
						goto IL_1172;
					case 166:
						if (sprᡌ.ᜂ().ᜁ() != TextWrappingStyle.InFrontOfText)
						{
							num5 = 111;
							continue;
						}
						goto IL_0F49;
					case 167:
						num5 = 126;
						continue;
					case 168:
						goto IL_17D2;
					case 169:
						goto IL_1A37;
					case 170:
						if (num2 > (double)this.ᜅ.ᜆ().Height)
						{
							num5 = 24;
							continue;
						}
						goto IL_0C92;
					case 171:
						goto IL_06AE;
					case 172:
					{
						bool flag3;
						if (flag3)
						{
							num5 = 78;
							continue;
						}
						goto IL_1BE5;
					}
					case 173:
						goto IL_17D2;
					case 174:
						if (docPicture.TextWrappingStyle != TextWrappingStyle.Inline)
						{
							num5 = 144;
							continue;
						}
						flag = false;
						num5 = 94;
						continue;
					case 175:
						goto IL_17D2;
					case 176:
					{
						bool flag2;
						if (flag2)
						{
							num5 = 142;
							continue;
						}
						goto IL_1BE5;
					}
					case 177:
						if ((A_1 as DocPicture).LayoutInCell)
						{
							num5 = 92;
							continue;
						}
						goto IL_06AE;
					case 178:
						goto IL_1BE5;
					case 179:
						if (base.\u171E().ᜈ())
						{
							num5 = 50;
							continue;
						}
						num18 = base.\u171E().\u171D().ᜀ()[1].ᜁ().Height;
						num5 = 58;
						continue;
					case 180:
						if (A_1 is spr\u208E)
						{
							num5 = 148;
							continue;
						}
						goto IL_1C1B;
					case 181:
					{
						spr\u1D30 spr_u1D = (paragraph.OwnerTextBody as TableCell).ᜀ;
						num2 = (double)this.ᜅ.ᜆ().Width + paragraph.ᜀ.ᜋ().ᜂ() - 2.0 * (spr_u1D.ᜋ().ᜁ() + spr_u1D.ᜋ().ᜀ()) - (spr_u1D.ᜋ().ᜃ() + spr_u1D.ᜋ().ᜂ());
						num5 = 107;
						continue;
					}
					case 182:
					{
						ShapeHorizontalAlignment horizontalAlignment4;
						switch (horizontalAlignment4)
						{
						case ShapeHorizontalAlignment.None:
							goto IL_1BE5;
						case ShapeHorizontalAlignment.Left:
							num3 = (double)this.ᜅ.ᜆ().X;
							num5 = 162;
							continue;
						case ShapeHorizontalAlignment.Center:
						{
							float num11;
							float num21;
							num3 = (double)(this.ᜅ.ᜆ().X + (num21 - num11) / 2f);
							num5 = 102;
							continue;
						}
						case ShapeHorizontalAlignment.Right:
						{
							float num11;
							float num21;
							num3 = (double)(this.ᜅ.ᜆ().X + num21 - num11);
							num5 = 96;
							continue;
						}
						default:
							num5 = 135;
							continue;
						}
						break;
					}
					case 183:
						if (A_1 is DocPicture)
						{
							num5 = 77;
							continue;
						}
						return;
					case 184:
					{
						ShapeHorizontalAlignment horizontalAlignment2;
						switch (horizontalAlignment2)
						{
						case ShapeHorizontalAlignment.None:
							goto IL_1BE5;
						case ShapeHorizontalAlignment.Left:
							num3 = (double)this.ᜅ.ᜆ().X;
							num5 = 143;
							continue;
						case ShapeHorizontalAlignment.Center:
						{
							float num11;
							float num13;
							float num21;
							num3 = (double)(num13 + (num21 - num11) / 2f);
							num5 = 154;
							continue;
						}
						case ShapeHorizontalAlignment.Right:
						{
							float num11;
							num3 = (double)(this.ᜅ.ᜆ().Right - num11);
							num5 = 29;
							continue;
						}
						default:
							num5 = 89;
							continue;
						}
						break;
					}
					case 185:
						goto IL_1C1B;
					case 186:
						goto IL_1A37;
					case 187:
						num20 = (A_1 as DocPicture).OrderIndex;
						goto IL_0A95;
					case 188:
						num5 = 44;
						continue;
					case 189:
						goto IL_1BE5;
					}
					break;
					IL_03AA:
					num5 = 172;
					continue;
					IL_04A4:
					this.ᜀ();
					this.ᜃ.ᜀ((this.ᜆ as spr\u1DA4).ᜊ().ᜁ());
					num5 = 183;
					continue;
					IL_0572:
					num4 = (double)this.ᜅ.ᜆ().Y - base.\u171A().ᜊ().ᜁ() + (double)docPicture.VerticalPosition;
					num5 = 118;
					continue;
					IL_067F:
					num5 = 166;
					continue;
					IL_06AE:
					num5 = 83;
					continue;
					IL_06F6:
					num5 = 75;
					continue;
					IL_0745:
					num4 = (double)(num6 - num18) - base.\u171A().ᜊ().ᜁ();
					verticalAlignment3 = docPicture.VerticalAlignment;
					num5 = 140;
					continue;
					IL_0A15:
					num5 = 152;
					continue;
					IL_0A95:
					num22 = num20;
					num5 = 115;
					continue;
					IL_0C02:
					num5 = 49;
					continue;
					IL_0C92:
					num5 = 23;
					continue;
					IL_1172:
					if (flag4)
					{
						num5 = 112;
						continue;
					}
					goto IL_0C92;
					IL_0D29:
					num3 = num14;
					num5 = 43;
					continue;
					IL_0D5A:
					verticalOrigin = docPicture.VerticalOrigin;
					num5 = 161;
					continue;
					IL_0F49:
					spr\u2591 spr_u2 = new spr\u2591();
					spr_u2.ᜀ(A_1 as DocPicture);
					spr_u2.ᜀ(true);
					spr_u2.ᜀ(this.ᜃ);
					spr_u2.ᜁ(base.\u171E().ᜈ());
					spr_u2.ᜀ(num22);
					base.\u171E().\u171D().ᜀ(spr_u2);
					num5 = 5;
					continue;
					IL_0FB0:
					num5 = 91;
					continue;
					IL_135C:
					this.ᜃ = new sprᦰ(A_1);
					num5 = 53;
					continue;
					IL_13DD:
					num3 = num12;
					num5 = 127;
					continue;
					IL_14D5:
					num3 = (double)(this.ᜅ.ᜆ().X + docPicture.HorizontalPosition);
					num5 = 113;
					continue;
					IL_155E:
					num5 = 141;
					continue;
					IL_15EB:
					num5 = 98;
					continue;
					IL_1694:
					num5 = 174;
					continue;
					IL_17D2:
					num5 = 88;
					continue;
					IL_184E:
					float num23 = (A_1 as DocPicture).WrapDistanceTop;
					float num24 = (A_1 as DocPicture).WrapDistanceBottom;
					float num25 = (A_1 as DocPicture).WrapDistanceLeft;
					float num26 = (A_1 as DocPicture).WrapDistanceRight;
					sprᡌ = new sprᡌ();
					sprᡌ.ᜀ(new RectangleF(this.ᜃ.ᜁ().X - num25, this.ᜃ.ᜁ().Y - num23, this.ᜃ.ᜁ().Width + num25 + num26, this.ᜃ.ᜁ().Height + num23 + num24));
					sprᡌ.ᜂ().ᜀ((A_1 as DocPicture).TextWrappingStyle);
					sprᡌ.ᜂ().ᜀ((A_1 as DocPicture).TextWrappingType);
					sprᡌ.ᜁ((A_1 as DocPicture).LayoutInCell);
					num5 = 39;
					continue;
					IL_1A37:
					horizontalOrigin = docPicture.HorizontalOrigin;
					num5 = 151;
					continue;
					IL_1BE5:
					num = this.ᜀ(num, A_1);
					paragraphBase = A_1 as ParagraphBase;
					num5 = 180;
					continue;
					IL_1C1B:
					paragraph = paragraphBase.OwnerParagraph;
					num5 = 61;
				}
			}
			return;
		}
	}

	// Token: 0x060008F7 RID: 2295 RVA: 0x0007C278 File Offset: 0x0007B278
	private new double ᜁ(DocPicture A_0)
	{
		switch (0)
		{
		default:
		{
			double num;
			double num2;
			for (;;)
			{
				num = 0.0;
				num2 = (double)((A_0.OwnerParagraph.OwnerTextBody as TableCell).ᜀ as spr\u2032).\u1713();
				VerticalOrigin verticalOrigin = A_0.VerticalOrigin;
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_012E;
					case 1:
						goto IL_00EF;
					case 2:
						switch (verticalOrigin)
						{
						case VerticalOrigin.Margin:
						case VerticalOrigin.Page:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_012E;
							default:
								if (false)
								{
								}
								num = num2 + (double)A_0.VerticalPosition;
								num3 = 0;
								continue;
							}
							break;
						default:
							num3 = 4;
							continue;
						}
						break;
					case 3:
						goto IL_009B;
					case 4:
						num3 = 6;
						continue;
					case 5:
						goto IL_012E;
					case 6:
						num = (double)(this.ᜅ.ᜆ().Y + A_0.VerticalPosition);
						num3 = 5;
						continue;
					case 7:
						num3 = 3;
						continue;
					case 8:
						if (num >= num2)
						{
							num3 = 7;
							continue;
						}
						num3 = 1;
						continue;
					}
					break;
					IL_012E:
					num3 = 8;
				}
			}
			IL_009B:
			return num;
			IL_00EF:
			return num2;
		}
		}
	}

	// Token: 0x060008F8 RID: 2296 RVA: 0x0007C3D8 File Offset: 0x0007B3D8
	private new double ᜀ(DocPicture A_0)
	{
		switch (0)
		{
		default:
		{
			double num;
			for (;;)
			{
				num = 0.0;
				sprḰ sprḰ = (A_0.OwnerParagraph.OwnerTextBody as TableCell).ᜀ;
				double num2 = (double)base.\u171E().ᜂ(A_0) + sprḰ.ᜊ().ᜃ() + sprḰ.ᜊ().ᜂ();
				double num3 = (double)((A_0.OwnerParagraph.OwnerTextBody as TableCell).ᜀ as spr\u2032).ᜍ() - sprḰ.ᜊ().ᜃ();
				float left = (A_0.OwnerParagraph.Owner.Owner.Owner as Table).TableBounds.Left;
				HorizontalOrigin horizontalOrigin = A_0.HorizontalOrigin;
				int num4 = 4;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_01F4;
					case 1:
						goto IL_01F4;
					case 2:
						goto IL_01F4;
					case 3:
						goto IL_01F4;
					case 4:
						switch (horizontalOrigin)
						{
						case HorizontalOrigin.Margin:
						case HorizontalOrigin.Column:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0142;
							default:
							{
								if (false)
								{
								}
								ShapeHorizontalAlignment horizontalAlignment = A_0.HorizontalAlignment;
								num4 = 17;
								continue;
							}
							}
							break;
						case HorizontalOrigin.Page:
						{
							num = (double)A_0.HorizontalPosition;
							ShapeHorizontalAlignment horizontalAlignment2 = A_0.HorizontalAlignment;
							num4 = 8;
							continue;
						}
						default:
							num4 = 6;
							continue;
						}
						break;
					case 5:
						goto IL_01F4;
					case 6:
						goto IL_0142;
					case 7:
						if (num < num3)
						{
							num4 = 18;
							continue;
						}
						return num;
					case 8:
					{
						ShapeHorizontalAlignment horizontalAlignment2;
						switch (horizontalAlignment2)
						{
						case ShapeHorizontalAlignment.None:
							num = num3 + (double)A_0.HorizontalPosition;
							num4 = 5;
							continue;
						case ShapeHorizontalAlignment.Left:
							num = num3;
							num4 = 1;
							continue;
						case ShapeHorizontalAlignment.Center:
							num = num3 + (num2 - (double)A_0.Width) / 2.0;
							num4 = 10;
							continue;
						case ShapeHorizontalAlignment.Right:
							num = num3 + (num2 - (double)A_0.Width);
							num4 = 11;
							continue;
						default:
							num4 = 20;
							continue;
						}
						break;
					}
					case 9:
						num4 = 2;
						continue;
					case 10:
						goto IL_01F4;
					case 11:
						goto IL_01F4;
					case 12:
						return num;
					case 13:
						num4 = 7;
						continue;
					case 14:
						goto IL_01F4;
					case 15:
						goto IL_01F4;
					case 16:
						goto IL_01F4;
					case 17:
					{
						ShapeHorizontalAlignment horizontalAlignment;
						switch (horizontalAlignment)
						{
						case ShapeHorizontalAlignment.None:
							num = num3 + sprḰ.ᜊ().ᜃ() + (double)A_0.HorizontalPosition;
							num4 = 14;
							continue;
						case ShapeHorizontalAlignment.Left:
							num = num3 + sprḰ.ᜊ().ᜃ();
							num4 = 21;
							continue;
						case ShapeHorizontalAlignment.Center:
							num = num3 + sprḰ.ᜊ().ᜃ() + (num2 - sprḰ.ᜊ().ᜃ() - sprḰ.ᜊ().ᜂ() - (double)A_0.Width) / 2.0;
							num4 = 16;
							continue;
						case ShapeHorizontalAlignment.Right:
							num = num3 + sprḰ.ᜊ().ᜃ() + (num2 - sprḰ.ᜊ().ᜃ() - sprḰ.ᜊ().ᜂ() - (double)A_0.Width);
							num4 = 3;
							continue;
						default:
							num4 = 9;
							continue;
						}
						break;
					}
					case 18:
						num = num3;
						num4 = 12;
						continue;
					case 19:
						num = num3 + sprḰ.ᜊ().ᜃ() + (double)A_0.HorizontalPosition;
						num4 = 15;
						continue;
					case 20:
						num4 = 0;
						continue;
					case 21:
						goto IL_01F4;
					case 22:
						if (A_0.HorizontalOrigin == HorizontalOrigin.Column)
						{
							num4 = 13;
							continue;
						}
						return num;
					}
					break;
					IL_0142:
					num4 = 19;
					continue;
					IL_01F4:
					if (true)
					{
					}
					num4 = 22;
				}
			}
			return num;
		}
		}
	}

	// Token: 0x060008F9 RID: 2297 RVA: 0x0007C7D0 File Offset: 0x0007B7D0
	private new void ᜀ()
	{
		switch (0)
		{
		default:
		{
			int num = 7;
			for (;;)
			{
				float num2;
				spr\u1D30 spr_u1D;
				switch (num)
				{
				case 0:
				{
					TableCell tableCell;
					if (tableCell.OwnerRow.OwnerTable.TableFormat.CellSpacing > 0f)
					{
						num = 1;
						continue;
					}
					goto IL_016E;
				}
				case 1:
				{
					TableCell tableCell;
					num2 = tableCell.OwnerRow.OwnerTable.TableFormat.CellSpacing * 2f;
					num = 5;
					continue;
				}
				case 2:
					num = 3;
					continue;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0214;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						if ((this.ᜃ.ᜂ() as TextRange).OwnerParagraph != null)
						{
							num = 10;
							continue;
						}
						return;
					}
					break;
				case 4:
					num2 = 0f;
					goto IL_0214;
				case 5:
					goto IL_016E;
				case 6:
					if ((this.ᜃ.ᜂ() as TextRange).OwnerParagraph.IsInCell)
					{
						num = 11;
						continue;
					}
					return;
				case 8:
				{
					RectangleF rectangleF;
					if (rectangleF.X < (spr_u1D as spr\u2032).ᜍ())
					{
						num = 4;
						continue;
					}
					return;
				}
				case 9:
					return;
				case 10:
					num = 6;
					continue;
				case 11:
				{
					ParagraphFormat format = (base.\u1718() as TextRange).OwnerParagraph.Format;
					TableCell tableCell = (base.\u1718() as TextRange).OwnerParagraph.Owner as TableCell;
					spr_u1D = ((spr\u1AB8)tableCell).ᜀ();
					RectangleF rectangleF = this.ᜃ.ᜁ();
					num = 8;
					continue;
				}
				}
				if (this.ᜃ.ᜂ() is TextRange)
				{
					num = 2;
					continue;
				}
				break;
				IL_016E:
				float num3 = (float)(spr_u1D.ᜊ().ᜃ() + spr_u1D.ᜋ().ᜃ() - (double)num2);
				this.ᜃ.ᜁ((spr_u1D as spr\u2032).ᜍ() - this.ᜃ.ᜁ().X - num3);
				num = 9;
				continue;
				IL_0214:
				num = 0;
			}
			return;
		}
		}
	}

	// Token: 0x060008FA RID: 2298 RVA: 0x0007CA30 File Offset: 0x0007BA30
	private new double ᜀ(double A_0, spr\u1AB8 A_1)
	{
		switch (0)
		{
		default:
		{
			Paragraph paragraph;
			for (;;)
			{
				IL_00AA:
				ParagraphBase paragraphBase = A_1 as ParagraphBase;
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0369:
					num = 22;
					break;
				default:
					if (false)
					{
					}
					num = 34;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (base.\u171A().ᜈ())
						{
							num = 2;
							continue;
						}
						return A_0;
					case 1:
						goto IL_04A0;
					case 2:
						goto IL_022E;
					case 3:
						if (this.ᜆ())
						{
							num = 27;
							continue;
						}
						goto IL_0122;
					case 4:
						if (paragraphBase.Owner is spr\u1AD2)
						{
							num = 20;
							continue;
						}
						goto IL_0369;
					case 5:
						if (A_0 > (double)this.ᜅ.ᜇ().Height + (paragraph.Owner as TableCell).ᜀ.ᜊ().ᜀ())
						{
							num = 17;
							continue;
						}
						return A_0;
					case 6:
						if (A_0 > (double)this.ᜅ.ᜇ().Width + (paragraph.Owner as TableCell).ᜀ.ᜊ().ᜂ())
						{
							num = 16;
							continue;
						}
						goto IL_03EB;
					case 7:
						if (base.\u171A().ᜀ())
						{
							num = 30;
							continue;
						}
						return A_0;
					case 8:
						goto IL_03C6;
					case 9:
					{
						RectangleF rectangleF = this.ᜅ.ᜆ();
						num = 15;
						continue;
					}
					case 10:
						if (A_1 is DocPicture)
						{
							num = 35;
							continue;
						}
						goto IL_03EB;
					case 11:
						if (A_0 > (double)this.ᜅ.ᜆ().Width)
						{
							num = 9;
							continue;
						}
						goto IL_0122;
					case 12:
						if (true)
						{
						}
						if ((this.ᜆ as spr\u1DA4).ᜊ().ᜁ() == Spire.Layouting.TabJustification.Centered)
						{
							num = 8;
							continue;
						}
						goto IL_0233;
					case 13:
						if ((this.ᜆ as spr\u1DA4).ᜊ().ᜁ() != Spire.Layouting.TabJustification.Right)
						{
							num = 26;
							continue;
						}
						goto IL_03C6;
					case 14:
						paragraphBase = (A_1 as spr\u208E).ᜂ() as ParagraphBase;
						num = 29;
						continue;
					case 15:
					{
						RectangleF rectangleF;
						if (rectangleF.Width > 0f)
						{
							num = 21;
							continue;
						}
						goto IL_0122;
					}
					case 16:
						num = 32;
						continue;
					case 17:
						num = 0;
						continue;
					case 18:
						goto IL_011D;
					case 19:
						num = 6;
						continue;
					case 20:
						paragraph = paragraphBase.Owner.Owner.Owner as Paragraph;
						num = 24;
						continue;
					case 21:
						num = 13;
						continue;
					case 22:
						if (!(A_1 is DocPicture))
						{
							num = 23;
							continue;
						}
						goto IL_0122;
					case 23:
						num = 11;
						continue;
					case 24:
						goto IL_01D0;
					case 25:
						if (A_1 is DocPicture)
						{
							num = 28;
							continue;
						}
						return A_0;
					case 26:
						num = 12;
						continue;
					case 27:
						num = 33;
						continue;
					case 28:
						num = 7;
						continue;
					case 29:
						goto IL_04A5;
					case 30:
						num = 5;
						continue;
					case 31:
						if (base.\u171A().ᜀ())
						{
							num = 19;
							continue;
						}
						goto IL_03EB;
					case 32:
						if (!base.\u171A().ᜈ())
						{
							num = 18;
							continue;
						}
						goto IL_03EB;
					case 33:
						if ((this.ᜆ as spr\u1DA4).ᜊ().ᜁ() == Spire.Layouting.TabJustification.Right)
						{
							num = 1;
							continue;
						}
						goto IL_0122;
					case 34:
						if (A_1 is spr\u208E)
						{
							num = 14;
							continue;
						}
						goto IL_04A5;
					case 35:
						num = 31;
						continue;
					}
					goto IL_00AA;
					IL_0122:
					num = 10;
					continue;
					IL_03C6:
					num = 3;
					continue;
					IL_03EB:
					num = 25;
					continue;
					IL_04A5:
					paragraph = paragraphBase.OwnerParagraph;
					num = 4;
				}
				IL_01D0:
				goto IL_0369;
			}
			IL_011D:
			return (double)this.ᜅ.ᜆ().Width + (paragraph.Owner as TableCell).ᜀ.ᜊ().ᜂ();
			IL_022E:
			return (double)this.ᜅ.ᜆ().Height + (paragraph.Owner as TableCell).ᜀ.ᜊ().ᜀ();
			IL_0233:
			return (double)this.ᜅ.ᜆ().Width;
			IL_04A0:
			goto IL_0233;
		}
		}
	}

	// Token: 0x060008FB RID: 2299 RVA: 0x0007CF44 File Offset: 0x0007BF44
	private new void ᜀ(spr\u17BA A_0, float A_1)
	{
		switch (0)
		{
		default:
		{
			SizeF sizeF;
			for (;;)
			{
				IL_0057:
				spr\u17BA[] array = null;
				for (;;)
				{
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 13;
							continue;
						case 1:
							if (!base.\u171A().ᜆ())
							{
								num = 2;
								continue;
							}
							goto IL_0197;
						case 2:
							num = 11;
							continue;
						case 3:
							if (base.\u171A() is sprḈ)
							{
								num = 4;
								continue;
							}
							array = A_0.ᜀ(base.\u171E(), this.ᜅ.ᜆ().Size, (this.ᜆ as spr\u1DA4).ᜈ().Width, A_1);
							num = 5;
							continue;
						case 4:
							array = new spr\u17BA[] { A_0, A_0 };
							num = 6;
							continue;
						case 5:
							goto IL_01DD;
						case 6:
							goto IL_01DD;
						case 7:
							goto IL_01D8;
						case 8:
							goto IL_0179;
						case 9:
							if (!this.ᜅ.ᜀ(sizeF))
							{
								num = 0;
								continue;
							}
							goto IL_007D;
						case 10:
							goto IL_01B3;
						case 11:
							if (array[1] == null)
							{
								num = 8;
								continue;
							}
							goto IL_0197;
						case 12:
							sizeF = array[0].ᜀ(base.\u171E());
							num = 9;
							continue;
						case 13:
							if (this.ᜂ())
							{
								num = 7;
								continue;
							}
							sizeF.Width = this.ᜅ.ᜆ().Width;
							num = 15;
							continue;
						case 14:
							if (array != null)
							{
								num = 12;
								continue;
							}
							return;
						case 15:
							goto IL_007D;
						}
						goto IL_0057;
						IL_007D:
						if (true)
						{
						}
						this.ᜀ(sizeF, array[0]);
						num = 1;
						continue;
						IL_0197:
						this.ᜁ = array[1];
						this.ᜀ = LayoutState.Splitted;
						num = 10;
						continue;
						IL_01DD:
						this.ᜀ = LayoutState.NotFitted;
						num = 14;
					}
					IL_0179:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_018F;
					}
				}
			}
			IL_018F:
			if (false)
			{
			}
			this.ᜀ = LayoutState.Fitted;
			return;
			IL_01B3:
			return;
			IL_01D8:
			this.ᜀ = LayoutState.NotFitted;
			this.ᜇ = sizeF.Height > this.ᜅ.ᜆ().Height;
			return;
		}
		}
	}

	// Token: 0x0400135B RID: 4955
	private new const float ᜀ = 16f;

	// Token: 0x0400135C RID: 4956
	private new Regex ᜁ;

	// Token: 0x0400135D RID: 4957
	private new spr\u25E5 ᜂ;
}
