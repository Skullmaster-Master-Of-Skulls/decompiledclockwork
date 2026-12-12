using System;
using System.Collections;
using System.Drawing;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x020004D1 RID: 1233
internal class sprᡢ : spr\u1BAB
{
	// Token: 0x0600210B RID: 8459 RVA: 0x00199CF8 File Offset: 0x00198CF8
	public sprᡢ(spr\u2002 A_0)
		: this(A_0, new sprᤔ())
	{
	}

	// Token: 0x0600210C RID: 8460 RVA: 0x00199D14 File Offset: 0x00198D14
	public sprᡢ(spr\u2002 A_0, sprᤔ A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x0600210D RID: 8461 RVA: 0x00199D2C File Offset: 0x00198D2C
	protected spr\u1B34 ᜣ()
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
		return this.ᜀ;
	}

	// Token: 0x0600210E RID: 8462 RVA: 0x00199D70 File Offset: 0x00198D70
	private spr\u2409 ᜠ()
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
		return this.ᜂ.ᜏ().ᜁ();
	}

	// Token: 0x0600210F RID: 8463 RVA: 0x00199DBC File Offset: 0x00198DBC
	private sprᢎ ᜟ()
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
		return this.ᜂ.ᜏ().ᜄ();
	}

	// Token: 0x06002110 RID: 8464 RVA: 0x00199E08 File Offset: 0x00198E08
	protected sprᨀ ᜡ()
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
		return this.ᜁ;
	}

	// Token: 0x06002111 RID: 8465 RVA: 0x00199E4C File Offset: 0x00198E4C
	public RectangleF ᜢ()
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
		this.ᜂ = new spr\u18AE(base.ᜨ(), false);
		this.ᜂ.ᜎ();
		this.\u171E();
		return ((spr\u18AE)this.ᜂ).ᜉ();
	}

	// Token: 0x06002112 RID: 8466 RVA: 0x00199EBC File Offset: 0x00198EBC
	protected override spr\u24A6 ᜃ()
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
		this.ᜂ = new sprᱤ(base.ᜨ(), base.ᜥ(), false);
		this.ᜂ.ᜎ();
		this.\u171E();
		return ((sprᱤ)this.ᜂ).ᜍ();
	}

	// Token: 0x06002113 RID: 8467 RVA: 0x00199F30 File Offset: 0x00198F30
	private void \u171E()
	{
		for (;;)
		{
			Stream stream = base.ᜨ().\u1712();
			stream.Position = (long)base.ᜨ().ᜐ();
			this.ᜀ = new spr\u1B34(stream);
			this.ᜁ = new sprᨀ(this.ᜀ);
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					return;
				case 2:
					return;
				case 3:
					if (stream.Position >= stream.Length)
					{
						num = 0;
						continue;
					}
					num = 13;
					continue;
				case 4:
					goto IL_015E;
				case 5:
					if (stream.Position + 6L > stream.Length)
					{
						num = 8;
						continue;
					}
					goto IL_00B1;
				case 6:
					if (!this.ᜁ())
					{
						num = 2;
						continue;
					}
					this.ᜁ.ᜄ();
					num = 12;
					continue;
				case 7:
					if (true)
					{
					}
					if (stream.Position + (long)this.ᜁ.ᜀ() > stream.Length)
					{
						num = 10;
						continue;
					}
					num = 6;
					continue;
				case 8:
					return;
				case 9:
					if (base.ᜦ())
					{
						num = 1;
						continue;
					}
					goto IL_01AD;
				case 10:
					return;
				case 11:
					num = 9;
					continue;
				case 12:
					goto IL_015E;
				case 13:
					if (base.ᜤ().ᜃ())
					{
						num = 11;
						continue;
					}
					goto IL_01AD;
				}
				break;
				IL_00B1:
				this.ᜁ.ᜃ();
				num = 7;
				continue;
				IL_015E:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B1;
				default:
					if (false)
					{
					}
					num = 3;
					continue;
				}
				IL_01AD:
				num = 5;
			}
		}
	}

	// Token: 0x06002114 RID: 8468 RVA: 0x0019A118 File Offset: 0x00199118
	protected virtual bool ᜁ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				GdiWmfRecordType gdiWmfRecordType = this.ᜁ.ᜅ();
				int num = 29;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfDibCreatePatternBrush)
						{
							num = 119;
							continue;
						}
						this.\u1713();
						num = 160;
						continue;
					case 1:
						num = 101;
						continue;
					case 2:
						num = 36;
						continue;
					case 3:
						goto IL_0E1B;
					case 4:
						num = 83;
						continue;
					case 5:
						if (true)
						{
						}
						num = 100;
						continue;
					case 6:
						goto IL_1292;
					case 7:
						if (gdiWmfRecordType <= GdiWmfRecordType.WmfCreatePalette)
						{
							num = 132;
							continue;
						}
						num = 51;
						continue;
					case 8:
						goto IL_084C;
					case 9:
						num = 81;
						continue;
					case 10:
						if (gdiWmfRecordType == GdiWmfRecordType.WmfCreatePalette)
						{
							this.\u1719();
							num = 139;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0C34;
						default:
							if (false)
							{
							}
							num = 145;
							continue;
						}
						break;
					case 11:
						goto IL_03C0;
					case 12:
						goto IL_10C1;
					case 13:
						num = 168;
						continue;
					case 14:
						goto IL_101B;
					case 15:
						goto IL_0E81;
					case 16:
						goto IL_0B51;
					case 17:
						num = 120;
						continue;
					case 18:
						num = 79;
						continue;
					case 19:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfPolyPolygon)
						{
							num = 158;
							continue;
						}
						this.ᜊ();
						num = 59;
						continue;
					case 20:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfCreatePatternBrush)
						{
							num = 104;
							continue;
						}
						this.\u1714();
						num = 147;
						continue;
					case 21:
						switch (gdiWmfRecordType)
						{
						case GdiWmfRecordType.WmfRealizePalette:
						case GdiWmfRecordType.WmfSetPalEntries:
							goto IL_11A7;
						case (GdiWmfRecordType)54:
							goto IL_1292;
						default:
							num = 138;
							continue;
						}
						break;
					case 22:
						goto IL_0FD8;
					case 23:
						goto IL_0B68;
					case 24:
						goto IL_0A3F;
					case 25:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfChord)
						{
							num = 4;
							continue;
						}
						this.ᜆ();
						num = 85;
						continue;
					case 26:
						return true;
					case 27:
						switch (gdiWmfRecordType)
						{
						case GdiWmfRecordType.WmfCreatePenIndirect:
							this.\u1717();
							num = 70;
							continue;
						case GdiWmfRecordType.WmfCreateFontIndirect:
							this.\u1715();
							num = 71;
							continue;
						case GdiWmfRecordType.WmfCreateBrushIndirect:
							this.\u1716();
							num = 143;
							continue;
						default:
							num = 96;
							continue;
						}
						break;
					case 28:
						num = 31;
						continue;
					case 29:
						if (gdiWmfRecordType <= GdiWmfRecordType.WmfPolyline)
						{
							num = 144;
							continue;
						}
						num = 80;
						continue;
					case 30:
						switch (gdiWmfRecordType)
						{
						case GdiWmfRecordType.WmfSetBkMode:
							this.ᜠ().ᜀ((GdiBackgroundMode)this.ᜀ.ReadInt16());
							num = 61;
							continue;
						case GdiWmfRecordType.WmfSetMapMode:
						{
							GdiMapMode gdiMapMode = (GdiMapMode)this.ᜀ.ReadInt16();
							this.ᜠ().ᜌ().ᜀ(gdiMapMode);
							goto IL_0C34;
						}
						case GdiWmfRecordType.WmfSETROP2:
							this.ᜑ();
							num = 167;
							continue;
						case GdiWmfRecordType.WmfSETRELABS:
						case GdiWmfRecordType.WmfSetStretchBltMode:
							goto IL_11A7;
						case GdiWmfRecordType.WmfSetPolyFillMode:
							this.\u1712();
							num = 3;
							continue;
						case GdiWmfRecordType.WmfSetTextCharExtra:
							this.ᜐ();
							num = 32;
							continue;
						default:
							num = 55;
							continue;
						}
						break;
					case 31:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfSetPixel)
						{
							num = 107;
							continue;
						}
						this.ᜍ();
						num = 8;
						continue;
					case 32:
						goto IL_0755;
					case 33:
						num = 66;
						continue;
					case 34:
						num = 94;
						continue;
					case 35:
						goto IL_0DAB;
					case 36:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfSaveDC)
						{
							num = 154;
							continue;
						}
						this.ᜂ.ᜏ().ᜃ();
						num = 24;
						continue;
					case 37:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfCreateRegion)
						{
							num = 34;
							continue;
						}
						this.\u1718();
						num = 11;
						continue;
					case 38:
						goto IL_0539;
					case 39:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfResizePalette)
						{
							num = 44;
							continue;
						}
						goto IL_11A7;
					case 40:
						num = 169;
						continue;
					case 41:
						goto IL_0916;
					case 42:
						if (gdiWmfRecordType <= GdiWmfRecordType.WmfChord)
						{
							num = 153;
							continue;
						}
						num = 155;
						continue;
					case 43:
						num = 86;
						continue;
					case 44:
						num = 0;
						continue;
					case 45:
						goto IL_0565;
					case 46:
						num = 6;
						continue;
					case 47:
						num = 77;
						continue;
					case 48:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfExtTextOut)
						{
							num = 111;
							continue;
						}
						this.ᜎ();
						num = 142;
						continue;
					case 49:
						if (gdiWmfRecordType <= GdiWmfRecordType.WmfSETLAYOUT)
						{
							num = 117;
							continue;
						}
						num = 122;
						continue;
					case 50:
						if (gdiWmfRecordType <= GdiWmfRecordType.WmfSetMapperFlags)
						{
							num = 47;
							continue;
						}
						num = 76;
						continue;
					case 51:
						if (gdiWmfRecordType <= GdiWmfRecordType.WmfSetTextAlign)
						{
							num = 131;
							continue;
						}
						num = 39;
						continue;
					case 52:
						if (gdiWmfRecordType <= GdiWmfRecordType.WmfSetPixel)
						{
							num = 33;
							continue;
						}
						num = 88;
						continue;
					case 53:
						goto IL_0C12;
					case 54:
						goto IL_112D;
					case 55:
						num = 95;
						continue;
					case 56:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfExtFloodFill)
						{
							num = 75;
							continue;
						}
						goto IL_11A7;
					case 57:
						num = 116;
						continue;
					case 58:
						goto IL_1292;
					case 59:
						goto IL_0604;
					case 60:
						goto IL_0413;
					case 61:
						goto IL_0F88;
					case 62:
						goto IL_08B2;
					case 63:
						goto IL_1032;
					case 64:
						if (gdiWmfRecordType <= GdiWmfRecordType.WmfCreatePatternBrush)
						{
							num = 40;
							continue;
						}
						num = 165;
						continue;
					case 65:
						goto IL_077D;
					case 66:
						switch (gdiWmfRecordType)
						{
						case GdiWmfRecordType.WmfScaleWindowExt:
							this.ᜠ().ᜌ().ᜂ(this.ᜀ.ᜅ());
							num = 14;
							continue;
						case (GdiWmfRecordType)1041:
						case (GdiWmfRecordType)1043:
						case (GdiWmfRecordType)1044:
						case (GdiWmfRecordType)1047:
						case (GdiWmfRecordType)1050:
							goto IL_1292;
						case GdiWmfRecordType.WmfScaleViewportExt:
							this.ᜠ().ᜌ().ᜀ(this.ᜀ.ᜅ());
							num = 15;
							continue;
						case GdiWmfRecordType.WmfExcludeClipRect:
							this.ᜠ().ᜁ(this.ᜀ.ᜇ());
							num = 73;
							continue;
						case GdiWmfRecordType.WmfIntersectClipRect:
							this.ᜠ().ᜀ(this.ᜀ.ᜇ());
							num = 38;
							continue;
						case GdiWmfRecordType.WmfEllipse:
							this.ᜈ();
							num = 166;
							continue;
						case GdiWmfRecordType.WmfFloodFill:
							goto IL_11A7;
						case GdiWmfRecordType.WmfRectangle:
							this.ᜂ.ᜂ(this.ᜀ.ᜇ());
							num = 152;
							continue;
						default:
							num = 28;
							continue;
						}
						break;
					case 67:
						num = 102;
						continue;
					case 68:
						goto IL_1292;
					case 69:
						if (gdiWmfRecordType <= GdiWmfRecordType.WmfPolyPolygon)
						{
							num = 5;
							continue;
						}
						num = 56;
						continue;
					case 70:
						goto IL_05B3;
					case 71:
						goto IL_10AA;
					case 72:
						goto IL_1292;
					case 73:
						goto IL_03E7;
					case 74:
						num = 108;
						continue;
					case 75:
						num = 148;
						continue;
					case 76:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfSelectPalette)
						{
							num = 110;
							continue;
						}
						goto IL_11A7;
					case 77:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfFillRegion)
						{
							num = 43;
							continue;
						}
						this.\u171D();
						num = 23;
						continue;
					case 78:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfPie)
						{
							num = 171;
							continue;
						}
						this.ᜇ();
						num = 63;
						continue;
					case 79:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfEscape)
						{
							num = 149;
							continue;
						}
						this.ᜄ();
						num = 93;
						continue;
					case 80:
						if (gdiWmfRecordType <= GdiWmfRecordType.WmfEscape)
						{
							num = 125;
							continue;
						}
						num = 42;
						continue;
					case 81:
						goto IL_1292;
					case 82:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfStretchDib)
						{
							num = 1;
							continue;
						}
						this.ᜂ(this.ᜁ.ᜀ());
						num = 91;
						continue;
					case 83:
						goto IL_1292;
					case 84:
						goto IL_0D82;
					case 85:
						return true;
					case 86:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfSetMapperFlags)
						{
							num = 46;
							continue;
						}
						goto IL_11A7;
					case 87:
						num = 48;
						continue;
					case 88:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfFrameRegion)
						{
							num = 17;
							continue;
						}
						this.\u171C();
						num = 162;
						continue;
					case 89:
						if (gdiWmfRecordType <= GdiWmfRecordType.WmfArc)
						{
							num = 163;
							continue;
						}
						num = 78;
						continue;
					case 90:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfDibStretchBlt)
						{
							num = 57;
							continue;
						}
						this.ᜁ(this.ᜁ.ᜀ());
						num = 164;
						continue;
					case 91:
						goto IL_045E;
					case 92:
						num = 64;
						continue;
					case 93:
						goto IL_07E3;
					case 94:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfArc)
						{
							num = 113;
							continue;
						}
						this.ᜉ();
						num = 172;
						continue;
					case 95:
						switch (gdiWmfRecordType)
						{
						case GdiWmfRecordType.WmfRestoreDC:
							this.ᜂ.ᜏ().ᜀ();
							num = 16;
							continue;
						case (GdiWmfRecordType)296:
						case (GdiWmfRecordType)297:
							goto IL_1292;
						case GdiWmfRecordType.WmfInvertRegion:
							this.\u171B();
							num = 123;
							continue;
						case GdiWmfRecordType.WmfPaintRegion:
							this.\u171A();
							num = 12;
							continue;
						case GdiWmfRecordType.WmfSelectClipRegion:
							this.ᜀ();
							num = 159;
							continue;
						case GdiWmfRecordType.WmfSelectObject:
						{
							int num2 = (int)this.ᜀ.ReadUInt16();
							this.ᜠ().ᜁ(num2);
							num = 35;
							continue;
						}
						case GdiWmfRecordType.WmfSetTextAlign:
							this.ᜠ().ᜀ((GdiTextAlign)this.ᜀ.ReadUInt16());
							num = 98;
							continue;
						default:
							num = 127;
							continue;
						}
						break;
					case 96:
						num = 137;
						continue;
					case 97:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfOffsetClipRgn)
						{
							num = 9;
							continue;
						}
						this.ᜠ().ᜁ(this.ᜀ.ᜀ());
						num = 22;
						continue;
					case 98:
						goto IL_0A8F;
					case 99:
						goto IL_10E8;
					case 100:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfTextOut)
						{
							num = 170;
							continue;
						}
						this.ᜏ();
						num = 41;
						continue;
					case 101:
						goto IL_1292;
					case 102:
						goto IL_1292;
					case 103:
						goto IL_1292;
					case 104:
						num = 72;
						continue;
					case 105:
						goto IL_0F4A;
					case 106:
						num = 97;
						continue;
					case 107:
						num = 133;
						continue;
					case 108:
						goto IL_1292;
					case 109:
						goto IL_1292;
					case 110:
						num = 27;
						continue;
					case 111:
						num = 58;
						continue;
					case 112:
						num = 52;
						continue;
					case 113:
						num = 157;
						continue;
					case 114:
						goto IL_0475;
					case 115:
						goto IL_09F5;
					case 116:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfSetDibToDev)
						{
							num = 134;
							continue;
						}
						goto IL_11A7;
					case 117:
						num = 7;
						continue;
					case 118:
						num = 20;
						continue;
					case 119:
						num = 124;
						continue;
					case 120:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfAnimatePalette)
						{
							num = 67;
							continue;
						}
						goto IL_11A7;
					case 121:
						goto IL_0358;
					case 122:
						if (gdiWmfRecordType <= GdiWmfRecordType.WmfOffsetClipRgn)
						{
							num = 92;
							continue;
						}
						num = 50;
						continue;
					case 123:
						return true;
					case 124:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfSETLAYOUT)
						{
							num = 74;
							continue;
						}
						goto IL_11A7;
					case 125:
						num = 146;
						continue;
					case 126:
						return true;
					case 127:
						num = 68;
						continue;
					case 128:
						goto IL_1292;
					case 129:
						num = 103;
						continue;
					case 130:
						goto IL_032C;
					case 131:
						num = 30;
						continue;
					case 132:
						num = 156;
						continue;
					case 133:
						goto IL_1292;
					case 134:
						num = 82;
						continue;
					case 135:
						goto IL_1292;
					case 136:
						goto IL_0ABB;
					case 137:
						switch (gdiWmfRecordType)
						{
						case GdiWmfRecordType.WmfPolygon:
							this.ᜋ();
							num = 151;
							continue;
						case GdiWmfRecordType.WmfPolyline:
							this.ᜌ();
							num = 54;
							continue;
						default:
							num = 129;
							continue;
						}
						break;
					case 138:
						num = 10;
						continue;
					case 139:
						goto IL_0F61;
					case 140:
						num = 161;
						continue;
					case 141:
						goto IL_1292;
					case 142:
						goto IL_0FEF;
					case 143:
						goto IL_10FF;
					case 144:
						num = 49;
						continue;
					case 145:
						num = 141;
						continue;
					case 146:
						if (gdiWmfRecordType <= GdiWmfRecordType.WmfAnimatePalette)
						{
							num = 112;
							continue;
						}
						num = 69;
						continue;
					case 147:
						goto IL_0DC2;
					case 148:
						switch (gdiWmfRecordType)
						{
						case GdiWmfRecordType.WmfRoundRect:
							this.ᜅ();
							num = 65;
							continue;
						case GdiWmfRecordType.WmfPATBLT:
							this.ᜂ();
							num = 114;
							continue;
						default:
							num = 18;
							continue;
						}
						break;
					case 149:
						num = 135;
						continue;
					case 150:
						goto IL_0BE6;
					case 151:
						goto IL_0398;
					case 152:
						goto IL_1093;
					case 153:
						num = 89;
						continue;
					case 154:
						num = 128;
						continue;
					case 155:
						if (gdiWmfRecordType <= GdiWmfRecordType.WmfExtTextOut)
						{
							num = 13;
							continue;
						}
						num = 90;
						continue;
					case 156:
						if (gdiWmfRecordType <= GdiWmfRecordType.WmfSaveDC)
						{
							num = 140;
							continue;
						}
						num = 21;
						continue;
					case 157:
						goto IL_1292;
					case 158:
						num = 109;
						continue;
					case 159:
						return true;
					case 160:
						goto IL_1116;
					case 161:
						if (gdiWmfRecordType != GdiWmfRecordType.None)
						{
							num = 2;
							continue;
						}
						return false;
					case 162:
						return true;
					case 163:
						num = 37;
						continue;
					case 164:
						goto IL_094F;
					case 165:
						switch (gdiWmfRecordType)
						{
						case GdiWmfRecordType.WmfSetBkColor:
						{
							spr\u2262 spr_u = this.ᜀ.ᜉ();
							this.ᜠ().ᜁ(spr_u);
							num = 84;
							continue;
						}
						case (GdiWmfRecordType)514:
						case (GdiWmfRecordType)515:
						case (GdiWmfRecordType)516:
						case (GdiWmfRecordType)517:
						case (GdiWmfRecordType)518:
						case (GdiWmfRecordType)519:
						case (GdiWmfRecordType)520:
						case (GdiWmfRecordType)528:
						case (GdiWmfRecordType)530:
							goto IL_1292;
						case GdiWmfRecordType.WmfSetTextColor:
							this.ᜠ().ᜀ(this.ᜀ.ᜉ());
							num = 99;
							continue;
						case GdiWmfRecordType.WmfSetTextJustification:
							goto IL_11A7;
						case GdiWmfRecordType.WmfSetWindowOrg:
							this.ᜠ().ᜌ().ᜀ(this.ᜀ.ᜊ());
							num = 121;
							continue;
						case GdiWmfRecordType.WmfSetWindowExt:
							this.ᜠ().ᜌ().ᜁ(this.ᜀ.ᜀ());
							num = 136;
							continue;
						case GdiWmfRecordType.WmfSetViewportOrg:
							this.ᜠ().ᜌ().ᜁ(this.ᜀ.ᜊ());
							num = 115;
							continue;
						case GdiWmfRecordType.WmfSetViewportExt:
							this.ᜠ().ᜌ().ᜀ(this.ᜀ.ᜀ());
							num = 150;
							continue;
						case GdiWmfRecordType.WmfOffsetWindowOrg:
							this.ᜠ().ᜌ().ᜄ(this.ᜀ.ᜀ());
							num = 60;
							continue;
						case GdiWmfRecordType.WmfOffsetViewportOrg:
							this.ᜠ().ᜌ().ᜅ(this.ᜀ.ᜀ());
							num = 62;
							continue;
						case GdiWmfRecordType.WmfLineTo:
							this.ᜂ.ᜏ().ᜁ(this.ᜀ.ᜊ());
							num = 45;
							continue;
						case GdiWmfRecordType.WmfMoveTo:
							this.ᜂ.ᜏ().ᜀ(this.ᜀ.ᜊ());
							num = 53;
							continue;
						default:
							num = 106;
							continue;
						}
						break;
					case 166:
						goto IL_092D;
					case 167:
						goto IL_1144;
					case 168:
						if (gdiWmfRecordType != GdiWmfRecordType.WmfDibBitBlt)
						{
							num = 87;
							continue;
						}
						this.ᜀ(this.ᜁ.ᜀ());
						num = 105;
						continue;
					case 169:
					{
						if (gdiWmfRecordType != GdiWmfRecordType.WmfDeleteObject)
						{
							num = 118;
							continue;
						}
						int num3 = (int)this.ᜀ.ReadUInt16();
						this.ᜟ().ᜂ(num3);
						num = 130;
						continue;
					}
					case 170:
						num = 19;
						continue;
					case 171:
						num = 25;
						continue;
					case 172:
						goto IL_08FF;
					case 173:
						goto IL_0C40;
					}
					break;
					IL_0C34:
					num = 173;
					continue;
					IL_11A7:
					this.ᜁ(this.ᜁ.ᜅ());
					num = 26;
					continue;
					IL_1292:
					this.ᜀ(this.ᜁ.ᜅ());
					num = 126;
				}
			}
			IL_032C:
			IL_0358:
			IL_0398:
			IL_03C0:
			IL_03E7:
			IL_0413:
			IL_045E:
			IL_0475:
			IL_0539:
			IL_0565:
			IL_05B3:
			IL_0604:
			IL_0755:
			IL_077D:
			IL_07E3:
			IL_084C:
			IL_08B2:
			IL_08FF:
			IL_0916:
			IL_092D:
			IL_094F:
			IL_09F5:
			IL_0A3F:
			IL_0A8F:
			IL_0ABB:
			IL_0B51:
			IL_0B68:
			IL_0BE6:
			IL_0C12:
			IL_0C40:
			IL_0D82:
			IL_0DAB:
			IL_0DC2:
			IL_0E1B:
			IL_0E81:
			IL_0F4A:
			IL_0F61:
			IL_0F88:
			IL_0FD8:
			IL_0FEF:
			IL_101B:
			IL_1032:
			IL_1093:
			IL_10AA:
			IL_10C1:
			IL_10E8:
			IL_10FF:
			IL_1116:
			IL_112D:
			IL_1144:
			return true;
		}
	}

	// Token: 0x06002115 RID: 8469 RVA: 0x0019B518 File Offset: 0x0019A518
	private void ᜁ(GdiWmfRecordType A_0)
	{
		int num = 11;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		string text = spr\u261D.ᜀ(A_0);
		base.ᜧ().ᜀ(WarningTypeCore.DataLoss, WarningSourceCore.Metafile, PdfNamedAction.b("꺈\uf08a붌\uf28e뚐뎒\ue794\uf296滛\uf49a\uef9cﮞ膠쪢횤螦잨쒪\ud9ac辮슰욲어잶횸즺즼\udabeꗀ\uedc2", num), text);
	}

	// Token: 0x06002116 RID: 8470 RVA: 0x0019B580 File Offset: 0x0019A580
	private void ᜀ(GdiWmfRecordType A_0)
	{
		int num = 8;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		base.ᜧ().ᜀ(WarningTypeCore.UnexpectedContent, WarningSourceCore.Metafile, PdfNamedAction.b("풅\ued87\ue989\ue38bﲍ\uf48f늑\ue393ﾕ\uec97\uf299벛릝\udb9f銡\ud9a3膥袧\udea9햫\udead햯銱\uddb3억颷풹펻쪽\ue0bf뇁뇃뛅룇ꗉ뻋뫍뗏뛑䀘", num), (int)A_0);
	}

	// Token: 0x06002117 RID: 8471 RVA: 0x0019B5E8 File Offset: 0x0019A5E8
	private void \u171D()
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
		int num = (int)this.ᜀ.ReadUInt16();
		int num2 = (int)this.ᜀ.ReadUInt16();
		spr\u25F4 spr_u25F = (spr\u25F4)this.ᜟ().ᜀ(num);
		this.ᜂ.ᜀ(spr_u25F, null, this.ᜠ().ᜃ(num2));
	}

	// Token: 0x06002118 RID: 8472 RVA: 0x0019B668 File Offset: 0x0019A668
	private void \u171C()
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
		int num = (int)this.ᜀ.ReadUInt16();
		int num2 = (int)this.ᜀ.ReadUInt16();
		this.ᜀ.ReadInt16();
		int num3 = (int)this.ᜀ.ReadInt16();
		spr\u23F1 spr_u23F = new spr\u23F1(this.ᜠ().ᜃ(num2), (float)num3);
		spr\u25F4 spr_u25F = (spr\u25F4)this.ᜟ().ᜀ(num);
		this.ᜂ.ᜀ(spr_u25F, spr_u23F, null);
	}

	// Token: 0x06002119 RID: 8473 RVA: 0x0019B70C File Offset: 0x0019A70C
	private void \u171B()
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
		int num = (int)this.ᜀ.ReadUInt16();
		spr\u25F4 spr_u25F = (spr\u25F4)this.ᜟ().ᜀ(num);
		this.ᜂ.ᜀ(spr_u25F, new spr\u23F1(spr\u2262.ᜋ), null);
	}

	// Token: 0x0600211A RID: 8474 RVA: 0x0019B77C File Offset: 0x0019A77C
	private void \u171A()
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
		int num = (int)this.ᜀ.ReadUInt16();
		spr\u25F4 spr_u25F = (spr\u25F4)this.ᜟ().ᜀ(num);
		this.ᜂ.ᜀ(spr_u25F, null, this.ᜠ().\u171B());
	}

	// Token: 0x0600211B RID: 8475 RVA: 0x0019B7F0 File Offset: 0x0019A7F0
	private void \u1719()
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
		sprᠨ sprᠨ = new sprᠨ();
		this.ᜟ().ᜀ(sprᠨ);
	}

	// Token: 0x0600211C RID: 8476 RVA: 0x0019B840 File Offset: 0x0019A840
	private void \u1718()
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
		spr\u25F4 spr_u25F = new spr\u25F4();
		spr_u25F.ᜀ(this.ᜀ);
		this.ᜟ().ᜀ(spr_u25F);
	}

	// Token: 0x0600211D RID: 8477 RVA: 0x0019B89C File Offset: 0x0019A89C
	private void \u1717()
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
		sprᠨ sprᠨ = new sprᠨ();
		sprᠨ.ᜀ(this.ᜀ);
		this.ᜟ().ᜀ(sprᠨ);
	}

	// Token: 0x0600211E RID: 8478 RVA: 0x0019B8F8 File Offset: 0x0019A8F8
	private void \u1716()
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
		spr\u1BAD spr_u1BAD = new spr\u1BAD();
		spr_u1BAD.ᜂ(this.ᜀ);
		this.ᜟ().ᜀ(spr_u1BAD);
	}

	// Token: 0x0600211F RID: 8479 RVA: 0x0019B954 File Offset: 0x0019A954
	private void \u1715()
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
		sprῂ sprῂ = new sprῂ();
		sprῂ.ᜀ(this.ᜀ);
		this.ᜟ().ᜀ(sprῂ);
	}

	// Token: 0x06002120 RID: 8480 RVA: 0x0019B9B0 File Offset: 0x0019A9B0
	private void \u1714()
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
		spr\u1BAD spr_u1BAD = new spr\u1BAD();
		spr_u1BAD.ᜀ(this.ᜀ);
		this.ᜟ().ᜀ(spr_u1BAD);
	}

	// Token: 0x06002121 RID: 8481 RVA: 0x0019BA0C File Offset: 0x0019AA0C
	private void \u1713()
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
		this.ᜀ.ReadInt32();
		spr\u1BAD spr_u1BAD = new spr\u1BAD();
		spr_u1BAD.ᜁ(this.ᜀ);
		this.ᜟ().ᜀ(spr_u1BAD);
	}

	// Token: 0x06002122 RID: 8482 RVA: 0x0019BA74 File Offset: 0x0019AA74
	private void \u1712()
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
		this.ᜠ().ᜀ((GdiFillMode)this.ᜀ.ReadUInt16());
	}

	// Token: 0x06002123 RID: 8483 RVA: 0x0019BAC8 File Offset: 0x0019AAC8
	private void ᜑ()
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
		this.ᜠ().ᜀ((GdiBinaryRasterOperation)this.ᜀ.ReadUInt16());
	}

	// Token: 0x06002124 RID: 8484 RVA: 0x0019BB1C File Offset: 0x0019AB1C
	private void ᜐ()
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
		int num = (int)this.ᜀ.ReadInt16();
		this.ᜠ().ᜀ(num);
	}

	// Token: 0x06002125 RID: 8485 RVA: 0x0019BB70 File Offset: 0x0019AB70
	private void ᜏ()
	{
		string text;
		for (;;)
		{
			IL_0000:
			for (;;)
			{
				IL_003A:
				int num = (int)this.ᜀ.ReadUInt16();
				text = this.ᜀ.ᜀ(num, this.ᜠ().\u1713().ᜄ());
				int num2 = 1;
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
						switch (num2)
						{
						case 0:
							goto IL_00A2;
						case 1:
							if (spr\u1CC6.ᜀ((long)num))
							{
								num2 = 2;
								continue;
							}
							goto IL_00A4;
						case 2:
							this.ᜀ.BaseStream.Position += 1L;
							num2 = 0;
							continue;
						}
						goto IL_003A;
					}
				}
			}
		}
		IL_00A2:
		IL_00A4:
		if (true)
		{
		}
		PointF pointF = this.ᜀ.ᜊ();
		this.ᜀ(pointF, text, null);
	}

	// Token: 0x06002126 RID: 8486 RVA: 0x0019BC40 File Offset: 0x0019AC40
	private void ᜀ(PointF A_0, string A_1, SizeF[] A_2)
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
		this.ᜂ.ᜀ(A_0, A_1, A_2, GdiGraphicsMode.Compatible, this.ᜠ().ᜈ(), this.ᜠ().\u1714());
	}

	// Token: 0x06002127 RID: 8487 RVA: 0x0019BCA0 File Offset: 0x0019ACA0
	private void ᜎ()
	{
		switch (0)
		{
		default:
		{
			PointF pointF;
			string text;
			SizeF[] array2;
			for (;;)
			{
				IL_007B:
				pointF = this.ᜀ.ᜊ();
				int num = (int)this.ᜀ.ReadUInt16();
				WmfExtTextOutOptions wmfExtTextOutOptions = (WmfExtTextOutOptions)this.ᜀ.ReadInt16();
				RectangleF rectangleF = RectangleF.Empty;
				int num2 = 1;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007B;
					default:
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							if ((wmfExtTextOutOptions & WmfExtTextOutOptions.Clipped) != (WmfExtTextOutOptions)0)
							{
								num2 = 2;
								continue;
							}
							goto IL_01FF;
						case 1:
							if ((wmfExtTextOutOptions & WmfExtTextOutOptions.Opaque) == (WmfExtTextOutOptions)0)
							{
								num2 = 16;
								continue;
							}
							goto IL_0131;
						case 2:
							goto IL_0131;
						case 3:
							goto IL_01CB;
						case 4:
						{
							int[] array = this.ᜀ.ᜂ(num);
							text = this.ᜀ(array);
							num2 = 15;
							continue;
						}
						case 5:
							this.ᜀ.ReadByte();
							num2 = 13;
							continue;
						case 6:
							goto IL_014E;
						case 7:
							goto IL_010B;
						case 8:
							if ((wmfExtTextOutOptions & WmfExtTextOutOptions.GlyphIndex) != (WmfExtTextOutOptions)0)
							{
								num2 = 4;
								continue;
							}
							text = this.ᜀ.ᜀ(num, this.ᜠ().\u1713().ᜄ());
							num2 = 7;
							continue;
						case 9:
							if (true)
							{
							}
							if ((wmfExtTextOutOptions & WmfExtTextOutOptions.Opaque) != (WmfExtTextOutOptions)0)
							{
								num2 = 12;
								continue;
							}
							goto IL_014E;
						case 10:
							if ((wmfExtTextOutOptions & WmfExtTextOutOptions.Clipped) != (WmfExtTextOutOptions)0)
							{
								num2 = 17;
								continue;
							}
							goto IL_0265;
						case 11:
							if (spr\u1CC6.ᜀ((long)num))
							{
								num2 = 5;
								continue;
							}
							goto IL_00C7;
						case 12:
							this.ᜂ.ᜀ(rectangleF);
							num2 = 6;
							continue;
						case 13:
							goto IL_00C7;
						case 14:
							goto IL_01FF;
						case 15:
							goto IL_010B;
						case 16:
							num2 = 0;
							continue;
						case 17:
							this.ᜠ().ᜀ(rectangleF);
							num2 = 3;
							continue;
						}
						goto IL_007B;
						IL_00C7:
						array2 = this.ᜀ(num, wmfExtTextOutOptions);
						this.ᜂ.ᜏ().ᜃ();
						num2 = 9;
						break;
						IL_010B:
						num2 = 11;
						break;
						IL_0131:
						rectangleF = this.ᜀ.ᜆ();
						num2 = 14;
						break;
						IL_014E:
						num2 = 10;
						break;
						IL_01FF:
						num2 = 8;
						break;
					}
				}
			}
			IL_01CB:
			IL_0265:
			this.ᜀ(pointF, text, array2);
			this.ᜂ.ᜏ().ᜀ();
			return;
		}
		}
	}

	// Token: 0x06002128 RID: 8488 RVA: 0x0019BF30 File Offset: 0x0019AF30
	private string ᜀ(int[] A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 7;
			StringBuilder stringBuilder;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					int num2;
					if (num2 >= A_0.Length)
					{
						num = 8;
						continue;
					}
					int num3 = A_0[num2];
					spr\u2567 spr_u;
					stringBuilder.Append(sprᝅ.ᜂ(spr_u.ᜁ(num3).ᜁ()));
					num2++;
					num = 4;
					continue;
				}
				case 1:
					if (this.ᜠ().\u171D().ᜊ() != null)
					{
						num = 3;
						continue;
					}
					goto IL_008E;
				case 2:
				{
					if (this.ᜠ().\u171D().ᜊ()
						.ᜋ() == null)
					{
						goto IL_0135;
					}
					spr\u2567 spr_u = this.ᜠ().\u171D().ᜊ()
						.ᜋ();
					stringBuilder = new StringBuilder(A_0.Length);
					int num2 = 0;
					num = 9;
					continue;
				}
				case 3:
					num = 2;
					continue;
				case 4:
					goto IL_00DC;
				case 5:
					num = 1;
					continue;
				case 6:
					goto IL_008E;
				case 8:
					goto IL_0108;
				case 9:
					goto IL_00DC;
				}
				if (this.ᜠ().\u171D() != null)
				{
					num = 5;
					continue;
				}
				goto IL_008E;
				IL_00DC:
				num = 0;
				continue;
				IL_0135:
				num = 6;
				continue;
				IL_008E:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0135;
				default:
					goto IL_00A4;
				}
			}
			IL_00A4:
			if (false)
			{
			}
			return string.Empty;
			IL_0108:
			if (true)
			{
			}
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x06002129 RID: 8489 RVA: 0x0019C0C0 File Offset: 0x0019B0C0
	private SizeF[] ᜀ(int A_0, WmfExtTextOutOptions A_1)
	{
		int num = 0;
		for (;;)
		{
			int num2;
			int num4;
			switch (num)
			{
			case 1:
				goto IL_0082;
			case 2:
				goto IL_005F;
			case 3:
				num2 = 2 * A_0;
				goto IL_00FD;
			case 4:
			{
				int num3;
				if (num3 >= A_0)
				{
					goto IL_008E;
				}
				SizeF[] array;
				array[num3] = this.ᜀ(A_1);
				num3++;
				num = 1;
				continue;
			}
			case 5:
			{
				if (this.ᜁ.ᜂ() < num4)
				{
					if (true)
					{
					}
					num = 9;
					continue;
				}
				SizeF[] array = new SizeF[A_0];
				int num3 = 0;
				num = 8;
				continue;
			}
			case 6:
				num2 = 4 * A_0;
				goto IL_00FD;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008E;
				default:
					if (false)
					{
					}
					num = 3;
					continue;
				}
				break;
			case 8:
				goto IL_0082;
			case 9:
				goto IL_0134;
			case 10:
				if ((A_1 & WmfExtTextOutOptions.Pdy) == (WmfExtTextOutOptions)0)
				{
					num = 7;
					continue;
				}
				num = 6;
				continue;
			case 11:
			{
				SizeF[] array;
				return array;
			}
			}
			if (!spr\u1934.ᜀ(this.ᜠ().\u1713().ᜄ()))
			{
				num = 2;
				continue;
			}
			num = 10;
			continue;
			IL_0082:
			num = 4;
			continue;
			IL_008E:
			num = 11;
			continue;
			IL_00FD:
			num4 = num2;
			num = 5;
		}
		IL_005F:
		return null;
		IL_0134:
		return null;
	}

	// Token: 0x0600212A RID: 8490 RVA: 0x0019C220 File Offset: 0x0019B220
	private SizeF ᜀ(WmfExtTextOutOptions A_0)
	{
		int num;
		for (;;)
		{
			if (true)
			{
			}
			num = (int)this.ᜀ.ReadInt16();
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00B2:
				num2 = 0;
				break;
			default:
				if (false)
				{
				}
				num2 = 3;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00BD;
				case 1:
					num2 = 4;
					continue;
				case 2:
					num = -num;
					num2 = 5;
					continue;
				case 3:
					if ((A_0 & WmfExtTextOutOptions.RtlReading) != (WmfExtTextOutOptions)0)
					{
						num2 = 2;
						continue;
					}
					goto IL_007A;
				case 4:
					goto IL_0077;
				case 5:
					goto IL_007A;
				case 6:
					if ((A_0 & WmfExtTextOutOptions.Pdy) == (WmfExtTextOutOptions)0)
					{
						num2 = 1;
						continue;
					}
					goto IL_00B2;
				}
				break;
				IL_007A:
				num2 = 6;
			}
		}
		IL_0077:
		int num3 = 0;
		goto IL_00CB;
		IL_00BD:
		num3 = (int)(-(int)this.ᜀ.ReadInt16());
		IL_00CB:
		int num4 = num3;
		return new SizeF((float)num, (float)num4);
	}

	// Token: 0x0600212B RID: 8491 RVA: 0x0019C304 File Offset: 0x0019B304
	private void ᜍ()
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
		spr\u2262 spr_u = this.ᜀ.ᜉ();
		PointF pointF = this.ᜀ.ᜊ();
		this.ᜂ.ᜀ(pointF, spr_u);
	}

	// Token: 0x0600212C RID: 8492 RVA: 0x0019C364 File Offset: 0x0019B364
	private void ᜌ()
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
		this.ᜂ.ᜂ(this.ᜀ.ᜁ());
	}

	// Token: 0x0600212D RID: 8493 RVA: 0x0019C3B8 File Offset: 0x0019B3B8
	private void ᜋ()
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
		this.ᜂ.ᜁ(this.ᜀ.ᜁ());
	}

	// Token: 0x0600212E RID: 8494 RVA: 0x0019C40C File Offset: 0x0019B40C
	private void ᜊ()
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
		this.ᜂ.ᜁ(this.ᜀ.ᜂ());
	}

	// Token: 0x0600212F RID: 8495 RVA: 0x0019C460 File Offset: 0x0019B460
	private void ᜉ()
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
		PointF pointF = this.ᜀ.ᜊ();
		PointF pointF2 = this.ᜀ.ᜊ();
		RectangleF rectangleF = this.ᜀ.ᜇ();
		this.ᜂ.ᜂ(rectangleF, pointF, pointF2);
	}

	// Token: 0x06002130 RID: 8496 RVA: 0x0019C4D0 File Offset: 0x0019B4D0
	private void ᜈ()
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
		this.ᜂ.ᜃ(this.ᜀ.ᜇ());
	}

	// Token: 0x06002131 RID: 8497 RVA: 0x0019C524 File Offset: 0x0019B524
	private void ᜇ()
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
		PointF pointF = this.ᜀ.ᜊ();
		PointF pointF2 = this.ᜀ.ᜊ();
		RectangleF rectangleF = this.ᜀ.ᜇ();
		this.ᜂ.ᜁ(rectangleF, pointF2, pointF);
	}

	// Token: 0x06002132 RID: 8498 RVA: 0x0019C594 File Offset: 0x0019B594
	private void ᜆ()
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
		PointF pointF = this.ᜀ.ᜊ();
		PointF pointF2 = this.ᜀ.ᜊ();
		RectangleF rectangleF = this.ᜀ.ᜇ();
		this.ᜂ.ᜀ(rectangleF, pointF2, pointF);
	}

	// Token: 0x06002133 RID: 8499 RVA: 0x0019C604 File Offset: 0x0019B604
	private void ᜅ()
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
		SizeF sizeF = this.ᜀ.ᜀ();
		RectangleF rectangleF = this.ᜀ.ᜇ();
		this.ᜂ.ᜀ(rectangleF, sizeF);
	}

	// Token: 0x06002134 RID: 8500 RVA: 0x0019C664 File Offset: 0x0019B664
	private void ᜂ(int A_0)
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
		int num = 0;
		GdiTernaryRasterOperation gdiTernaryRasterOperation = (GdiTernaryRasterOperation)this.ᜀ.ReadInt32();
		this.ᜀ.ReadUInt16();
		num += 6;
		RectangleF rectangleF = this.ᜀ.ᜃ();
		RectangleF rectangleF2 = this.ᜀ.ᜃ();
		num += 16;
		this.ᜀ(gdiTernaryRasterOperation, rectangleF, rectangleF2, true, A_0 - num);
	}

	// Token: 0x06002135 RID: 8501 RVA: 0x0019C6E8 File Offset: 0x0019B6E8
	private void ᜁ(int A_0)
	{
		switch (0)
		{
		default:
		{
			int num;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0093:
				this.ᜀ.ReadInt16();
				num += 2;
				num2 = 2;
				break;
			case 1:
				goto IL_002E;
			default:
				goto IL_002E;
			}
			bool flag;
			for (;;)
			{
				IL_003E:
				switch (num2)
				{
				case 0:
					if (!flag)
					{
						num2 = 1;
						continue;
					}
					goto IL_00AE;
				case 1:
					goto IL_0091;
				case 2:
					goto IL_00AC;
				}
				goto IL_0051;
			}
			IL_0091:
			goto IL_0093;
			IL_00AC:
			IL_00AE:
			RectangleF rectangleF = this.ᜀ.ᜃ();
			num += 8;
			GdiTernaryRasterOperation gdiTernaryRasterOperation;
			RectangleF rectangleF2;
			this.ᜀ(gdiTernaryRasterOperation, rectangleF2, rectangleF, flag, A_0 - num);
			return;
			IL_002E:
			if (true)
			{
			}
			if (false)
			{
			}
			IL_0051:
			num = 0;
			flag = sprᡢ.ᜀ(A_0, GdiWmfRecordType.WmfDibBitBlt);
			gdiTernaryRasterOperation = (GdiTernaryRasterOperation)this.ᜀ.ReadInt32();
			rectangleF2 = this.ᜀ.ᜃ();
			num += 12;
			num2 = 0;
			goto IL_003E;
		}
		}
	}

	// Token: 0x06002136 RID: 8502 RVA: 0x0019C7C4 File Offset: 0x0019B7C4
	private void ᜀ(int A_0)
	{
		switch (0)
		{
		default:
		{
			int num;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00A1:
				this.ᜀ.ReadInt16();
				num += 2;
				num2 = 1;
				break;
			case 1:
				goto IL_002E;
			default:
				goto IL_002E;
			}
			bool flag;
			for (;;)
			{
				IL_0036:
				switch (num2)
				{
				case 0:
					if (!flag)
					{
						num2 = 2;
						continue;
					}
					goto IL_00BF;
				case 1:
					goto IL_00BD;
				case 2:
					goto IL_009F;
				}
				goto IL_0049;
			}
			IL_009F:
			goto IL_00A1;
			IL_00BD:
			IL_00BF:
			RectangleF rectangleF = this.ᜀ.ᜃ();
			num += 8;
			float num3;
			float num4;
			RectangleF rectangleF2 = new RectangleF(num3, num4, rectangleF.Width, rectangleF.Height);
			GdiTernaryRasterOperation gdiTernaryRasterOperation;
			this.ᜀ(gdiTernaryRasterOperation, rectangleF2, rectangleF, flag, A_0 - num);
			return;
			IL_002E:
			if (false)
			{
			}
			IL_0049:
			num = 0;
			flag = sprᡢ.ᜀ(A_0, GdiWmfRecordType.WmfDibBitBlt);
			gdiTernaryRasterOperation = (GdiTernaryRasterOperation)this.ᜀ.ReadInt32();
			num4 = (float)this.ᜀ.ReadUInt16();
			num3 = (float)this.ᜀ.ReadUInt16();
			num += 8;
			if (true)
			{
			}
			num2 = 0;
			goto IL_0036;
		}
		}
	}

	// Token: 0x06002137 RID: 8503 RVA: 0x0019C8C8 File Offset: 0x0019B8C8
	private void ᜀ(GdiTernaryRasterOperation A_0, RectangleF A_1, RectangleF A_2, bool A_3, int A_4)
	{
		for (;;)
		{
			int num = 6;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_01AA;
				case 1:
					goto IL_00B0;
				case 2:
					num = 7;
					continue;
				case 3:
					if (A_0 != GdiTernaryRasterOperation.SrcInvert)
					{
						num = 23;
						continue;
					}
					goto IL_0262;
				case 4:
					goto IL_0102;
				case 5:
					goto IL_01BC;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B0;
					default:
						if (false)
						{
						}
						if (A_0 <= GdiTernaryRasterOperation.SrcAnd)
						{
							num = 1;
							continue;
						}
						num = 16;
						continue;
					}
					break;
				case 7:
					goto IL_01AA;
				case 8:
					num = 21;
					continue;
				case 9:
					num = 0;
					continue;
				case 10:
					if (A_0 != GdiTernaryRasterOperation.PatCopy)
					{
						num = 9;
						continue;
					}
					goto IL_014F;
				case 11:
					if (A_0 != GdiTernaryRasterOperation.SrcErase)
					{
						num = 25;
						continue;
					}
					goto IL_0262;
				case 12:
					goto IL_02A1;
				case 13:
					if (A_0 != GdiTernaryRasterOperation.SrcCopy)
					{
						if (true)
						{
						}
						num = 2;
						continue;
					}
					num = 20;
					continue;
				case 14:
					num = 13;
					continue;
				case 15:
					num = 10;
					continue;
				case 16:
					if (A_0 <= GdiTernaryRasterOperation.SrcCopy)
					{
						num = 8;
						continue;
					}
					num = 19;
					continue;
				case 17:
					this.ᜂ.ᜀ(A_1, A_2, spr\u2075.ᜀ(this.ᜀ, A_4));
					num = 4;
					continue;
				case 18:
					num = 22;
					continue;
				case 19:
					if (A_0 != GdiTernaryRasterOperation.SrcPaint)
					{
						num = 15;
						continue;
					}
					goto IL_0262;
				case 20:
					if (A_3)
					{
						num = 12;
						continue;
					}
					goto IL_00B5;
				case 21:
					if (A_0 != GdiTernaryRasterOperation.D)
					{
						num = 14;
						continue;
					}
					return;
				case 22:
					goto IL_01AA;
				case 23:
					num = 26;
					continue;
				case 24:
					if (A_3)
					{
						num = 17;
						continue;
					}
					goto IL_01A2;
				case 25:
					num = 3;
					continue;
				case 26:
					if (A_0 != GdiTernaryRasterOperation.SrcAnd)
					{
						num = 18;
						continue;
					}
					goto IL_0262;
				}
				break;
				IL_00B0:
				num = 11;
				continue;
				IL_01AA:
				this.ᜀ(A_0);
				num = 5;
				continue;
				IL_0262:
				num = 24;
			}
		}
		IL_00B5:
		this.ᜀ(A_0);
		return;
		IL_0102:
		goto IL_01A2;
		IL_014F:
		this.ᜂ.ᜁ(A_2);
		return;
		IL_01A2:
		this.ᜀ(A_0);
		return;
		IL_01BC:
		return;
		IL_02A1:
		this.ᜂ.ᜀ(A_1, A_2, spr\u2075.ᜀ(this.ᜀ, A_4));
	}

	// Token: 0x06002138 RID: 8504 RVA: 0x0019CBA0 File Offset: 0x0019BBA0
	private void ᜀ(GdiTernaryRasterOperation A_0)
	{
		int num = 16;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		base.ᜧ().ᜀ(WarningTypeCore.UnexpectedContent, WarningSourceCore.Metafile, PdfNamedAction.b("\uf58dꂏ\uef91뒓\ue495聯\ue999\ue89bﮝ튟芡쮣횥춧\ud8a9춫\udaad\ud9af\uddb1\udab3隵톷즹鲻킽꾿뛁\ue4c3뗅뷇뫉볋ꇍꋏꛑ뇓닕\uf6d7", num), spr\u261D.ᜀ(A_0));
		base.ᜤ().ᜀ(true);
	}

	// Token: 0x06002139 RID: 8505 RVA: 0x0019CC14 File Offset: 0x0019BC14
	private void ᜄ()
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
		this.ᜀ.ReadInt16();
		this.ᜀ.ReadUInt16();
	}

	// Token: 0x0600213A RID: 8506 RVA: 0x0019CC68 File Offset: 0x0019BC68
	private void ᜂ()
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
		this.ᜀ.ReadInt32();
		RectangleF rectangleF = this.ᜀ.ᜃ();
		this.ᜂ.ᜁ(rectangleF);
	}

	// Token: 0x0600213B RID: 8507 RVA: 0x0019CCC8 File Offset: 0x0019BCC8
	private void ᜀ()
	{
		switch (0)
		{
		default:
		{
			Region region;
			for (;;)
			{
				IL_000E:
				for (;;)
				{
					int num = (int)this.ᜀ.ReadUInt16();
					object obj = this.ᜟ().ᜀ(num);
					int num2 = 1;
					for (;;)
					{
						IEnumerator enumerator;
						switch (num2)
						{
						case 0:
							return;
						case 1:
							if (!(obj is spr\u25F4))
							{
								if (true)
								{
								}
								num2 = 0;
								continue;
							}
							goto IL_012D;
						case 2:
							try
							{
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_00DF;
									case 1:
										num2 = 0;
										continue;
									case 3:
									{
										if (!enumerator.MoveNext())
										{
											num2 = 1;
											continue;
										}
										RectangleF rectangleF = (RectangleF)enumerator.Current;
										region.Union(rectangleF);
										num2 = 4;
										continue;
									}
									}
									IL_00B9:
									num2 = 3;
									continue;
									goto IL_00B9;
								}
								IL_00DF:
								goto IL_017B;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable = enumerator as IDisposable;
									num2 = 1;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											goto IL_012A;
										case 1:
											if (disposable != null)
											{
												num2 = 2;
												continue;
											}
											goto IL_012C;
										case 2:
											disposable.Dispose();
											num2 = 0;
											continue;
										}
										break;
									}
								}
								IL_012A:
								IL_012C:;
							}
							goto IL_012D;
						}
						break;
						IL_012D:
						spr\u25F4 spr_u25F = (spr\u25F4)obj;
						region = new Region();
						region.MakeEmpty();
						enumerator = spr_u25F.ᜁ().GetEnumerator();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_000E;
						default:
							if (false)
							{
							}
							num2 = 2;
							break;
						}
					}
				}
			}
			return;
			IL_017B:
			this.ᜠ().ᜀ(region, GdiRegionMode.Copy);
			return;
		}
		}
	}

	// Token: 0x0600213C RID: 8508 RVA: 0x0019CE70 File Offset: 0x0019BE70
	private static bool ᜀ(int A_0, GdiWmfRecordType A_1)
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
		return (A_0 + (GdiWmfRecordType)6) / (GdiWmfRecordType)2 != (A_1 >> 8) + 3;
	}

	// Token: 0x04001CCD RID: 7373
	private new spr\u1B34 ᜀ;

	// Token: 0x04001CCE RID: 7374
	private sprᨀ ᜁ;

	// Token: 0x04001CCF RID: 7375
	private spr\u1FA9 ᜂ;
}
