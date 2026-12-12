using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;
using Spire.Pdf.Native;

// Token: 0x02000593 RID: 1427
internal class spr\u19EC : sprἈ
{
	// Token: 0x0600285F RID: 10335 RVA: 0x001EEC5C File Offset: 0x001EDC5C
	public override MetafileType ᜁ()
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
		return this.ᜃ;
	}

	// Token: 0x06002860 RID: 10336 RVA: 0x001EECA0 File Offset: 0x001EDCA0
	private sprᱞ ᜈ()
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

	// Token: 0x06002861 RID: 10337 RVA: 0x001EECE4 File Offset: 0x001EDCE4
	private spr\u1DE9 ᜇ()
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
		return base.ᜎ() as spr\u1DE9;
	}

	// Token: 0x06002862 RID: 10338 RVA: 0x001EED2C File Offset: 0x001EDD2C
	private spr\u257A ᜆ()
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
		return base.ᜉ() as spr\u257A;
	}

	// Token: 0x06002863 RID: 10339 RVA: 0x001EED74 File Offset: 0x001EDD74
	public spr\u19EC(MetafileType A_0, SizeF A_1)
	{
		this.ᜃ = A_0;
		base.ᜀ(new spr\u1DE9());
		base.ᜁ(new spr\u257A());
		this.ᜂ = new sprᱞ(A_1);
	}

	// Token: 0x06002864 RID: 10340 RVA: 0x001EEDB0 File Offset: 0x001EDDB0
	internal spr\u19EC(SizeF A_0)
	{
		base.ᜀ(new spr\u1DE9());
		base.ᜁ(new spr\u257A());
		this.ᜂ = new sprᱞ(A_0);
	}

	// Token: 0x06002865 RID: 10341 RVA: 0x001EEDE8 File Offset: 0x001EDDE8
	internal spr\u19EC(spr\u1C3A A_0)
		: base(A_0)
	{
	}

	// Token: 0x06002866 RID: 10342 RVA: 0x001EEDFC File Offset: 0x001EDDFC
	public override void ᜅ()
	{
		for (;;)
		{
			base.ᜅ();
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002C;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						this.ᜂ.ᜉ();
						this.ᜂ = null;
						num = 0;
						continue;
					}
					break;
				case 2:
					goto IL_002C;
				}
				break;
				IL_002C:
				if (this.ᜂ == null)
				{
					return;
				}
				num = 1;
			}
		}
	}

	// Token: 0x06002867 RID: 10343 RVA: 0x001EEE88 File Offset: 0x001EDE88
	protected override Graphics.EnumerateMetafileProc ᜀ()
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
		return new Graphics.EnumerateMetafileProc(this.ᜂ);
	}

	// Token: 0x06002868 RID: 10344 RVA: 0x001EEED0 File Offset: 0x001EDED0
	internal new bool ᜂ(EmfPlusRecordType A_0, int A_1, int A_2, IntPtr A_3, PlayRecordCallback A_4)
	{
		try
		{
			for (;;)
			{
				int num = 28;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0B83;
					case 1:
						goto IL_0B83;
					case 2:
						goto IL_0B83;
					case 3:
						goto IL_0B83;
					case 4:
						goto IL_0B83;
					case 5:
						goto IL_0B83;
					case 6:
						if (true)
						{
						}
						goto IL_0B83;
					case 7:
						goto IL_0B83;
					case 8:
						goto IL_0B83;
					case 9:
						goto IL_0B83;
					case 10:
						goto IL_0B83;
					case 11:
						goto IL_0B83;
					case 12:
						goto IL_0B83;
					case 13:
						goto IL_0B83;
					case 14:
						goto IL_0B83;
					case 15:
						goto IL_0B83;
					case 16:
						goto IL_0B83;
					case 17:
						goto IL_0B83;
					case 18:
						goto IL_0B83;
					case 19:
						goto IL_0B83;
					case 20:
						goto IL_0B83;
					case 21:
						goto IL_0B83;
					case 22:
						goto IL_0B83;
					case 23:
						goto IL_0B83;
					case 24:
						goto IL_0B83;
					case 25:
						goto IL_0B83;
					case 26:
						goto IL_0B83;
					case 27:
						goto IL_0B83;
					case 28:
						switch (A_0)
						{
						case EmfPlusRecordType.EmfHeader:
							this.ᜄ(this.ᜀ(A_3, A_2));
							num = 10;
							continue;
						case EmfPlusRecordType.EmfPolyBezier:
							this.ᜨ(A_3);
							num = 51;
							continue;
						case EmfPlusRecordType.EmfPolygon:
							this.ᜦ(A_3);
							num = 35;
							continue;
						case EmfPlusRecordType.EmfPolyline:
							this.ᜥ(A_3);
							num = 71;
							continue;
						case EmfPlusRecordType.EmfPolyBezierTo:
							this.ᜣ(A_3);
							num = 33;
							continue;
						case EmfPlusRecordType.EmfPolyLineTo:
							this.ᜡ(A_3);
							num = 76;
							continue;
						case EmfPlusRecordType.EmfPolyPolyline:
							this.ᜁ(this.ᜀ(A_3, A_2), true);
							num = 78;
							continue;
						case EmfPlusRecordType.EmfPolyPolygon:
							this.ᜂ(this.ᜀ(A_3, A_2), true);
							num = 47;
							continue;
						case EmfPlusRecordType.EmfSetWindowExtEx:
							this.\u1736(A_3);
							num = 8;
							continue;
						case EmfPlusRecordType.EmfSetWindowOrgEx:
							this.\u1737(A_3);
							num = 40;
							continue;
						case EmfPlusRecordType.EmfSetViewportExtEx:
							this.\u1734(A_3);
							num = 29;
							continue;
						case EmfPlusRecordType.EmfSetViewportOrgEx:
							this.\u1735(A_3);
							num = 25;
							continue;
						case EmfPlusRecordType.EmfSetBrushOrgEx:
						case EmfPlusRecordType.EmfSetMapperFlags:
						case EmfPlusRecordType.EmfSetROP2:
						case EmfPlusRecordType.EmfSetColorAdjustment:
						case EmfPlusRecordType.EmfSelectPalette:
						case EmfPlusRecordType.EmfCreatePalette:
						case EmfPlusRecordType.EmfSetPaletteEntries:
						case EmfPlusRecordType.EmfResizePalette:
						case EmfPlusRecordType.EmfRealizePalette:
						case EmfPlusRecordType.EmfExtFloodFill:
						case EmfPlusRecordType.EmfReserved069:
						case EmfPlusRecordType.EmfGdiComment:
						case EmfPlusRecordType.EmfFrameRgn:
						case EmfPlusRecordType.EmfInvertRgn:
						case EmfPlusRecordType.EmfPlgBlt:
						case EmfPlusRecordType.EmfSetDIBitsToDevice:
						case EmfPlusRecordType.EmfCreateMonoBrush:
						case EmfPlusRecordType.EmfPolyTextOutA:
						case EmfPlusRecordType.EmfPolyTextOutW:
						case EmfPlusRecordType.EmfCreateColorSpace:
						case EmfPlusRecordType.EmfSetColorSpace:
						case EmfPlusRecordType.EmfDeleteColorSpace:
						case EmfPlusRecordType.EmfGlsRecord:
						case EmfPlusRecordType.EmfGlsBoundedRecord:
						case EmfPlusRecordType.EmfPixelFormat:
						case EmfPlusRecordType.EmfDrawEscape:
						case EmfPlusRecordType.EmfExtEscape:
						case EmfPlusRecordType.EmfStartDoc:
						case EmfPlusRecordType.EmfSmallTextOut:
						case EmfPlusRecordType.EmfForceUfiMapping:
						case EmfPlusRecordType.EmfNamedEscpae:
						case EmfPlusRecordType.EmfColorCorrectPalette:
						case EmfPlusRecordType.EmfSetIcmProfileA:
						case EmfPlusRecordType.EmfSetIcmProfileW:
							goto IL_0B83;
						case EmfPlusRecordType.EmfEof:
							this.ᜄ();
							num = 38;
							continue;
						case EmfPlusRecordType.EmfSetPixelV:
							this.ᜁ(A_3);
							num = 12;
							continue;
						case EmfPlusRecordType.EmfSetMapMode:
							this.\u1738(A_3);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0654;
							default:
								if (false)
								{
								}
								num = 59;
								continue;
							}
							break;
						case EmfPlusRecordType.EmfSetBkMode:
							this.\u1719(A_3);
							num = 6;
							continue;
						case EmfPlusRecordType.EmfSetPolyFillMode:
							this.\u1739(A_3);
							num = 41;
							continue;
						case EmfPlusRecordType.EmfSetStretchBltMode:
							this.ᜃ(A_3);
							num = 17;
							continue;
						case EmfPlusRecordType.EmfSetTextAlign:
							this.\u1718(A_3);
							num = 23;
							continue;
						case EmfPlusRecordType.EmfSetTextColor:
							this.\u1717(A_3);
							num = 52;
							continue;
						case EmfPlusRecordType.EmfSetBkColor:
							this.\u1716(A_3);
							num = 42;
							continue;
						case EmfPlusRecordType.EmfOffsetClipRgn:
							this.ᜟ(A_3);
							num = 56;
							continue;
						case EmfPlusRecordType.EmfMoveToEx:
							this.ᜰ(A_3);
							num = 14;
							continue;
						case EmfPlusRecordType.EmfSetMetaRgn:
							this.ᜀ(A_3);
							num = 83;
							continue;
						case EmfPlusRecordType.EmfExcludeClipRect:
							this.\u171E(A_3);
							num = 13;
							continue;
						case EmfPlusRecordType.EmfIntersectClipRect:
							this.\u171D(A_3);
							num = 36;
							continue;
						case EmfPlusRecordType.EmfScaleViewportExtEx:
							this.\u1733(A_3);
							num = 46;
							continue;
						case EmfPlusRecordType.EmfScaleWindowExtEx:
							this.\u1732(A_3);
							num = 21;
							continue;
						case EmfPlusRecordType.EmfSaveDC:
							this.ᜃ(this.ᜀ(A_3, A_2));
							num = 79;
							continue;
						case EmfPlusRecordType.EmfRestoreDC:
							this.ᜂ(this.ᜀ(A_3, A_2));
							num = 22;
							continue;
						case EmfPlusRecordType.EmfSetWorldTransform:
							this.\u1715(A_3);
							num = 45;
							continue;
						case EmfPlusRecordType.EmfModifyWorldTransform:
							this.\u173C(A_3);
							num = 5;
							continue;
						case EmfPlusRecordType.EmfSelectObject:
							this.ᜁ(this.ᜀ(A_3, A_2));
							num = 24;
							continue;
						case EmfPlusRecordType.EmfCreatePen:
							this.\u1714(A_3);
							num = 43;
							continue;
						case EmfPlusRecordType.EmfCreateBrushIndirect:
							this.\u173A(A_3);
							num = 82;
							continue;
						case EmfPlusRecordType.EmfDeleteObject:
							this.ᜀ(this.ᜀ(A_3, A_2));
							num = 7;
							continue;
						case EmfPlusRecordType.EmfAngleArc:
							this.\u1713(A_3);
							num = 72;
							continue;
						case EmfPlusRecordType.EmfEllipse:
							this.\u1712(A_3);
							num = 62;
							continue;
						case EmfPlusRecordType.EmfRectangle:
							this.ᜑ(A_3);
							num = 3;
							continue;
						case EmfPlusRecordType.EmfRoundRect:
							this.ᜐ(A_3);
							num = 9;
							continue;
						case EmfPlusRecordType.EmfRoundArc:
							this.ᜁ(A_3, false);
							num = 66;
							continue;
						case EmfPlusRecordType.EmfChord:
							this.ᜏ(A_3);
							num = 55;
							continue;
						case EmfPlusRecordType.EmfPie:
							this.ᜎ(A_3);
							num = 60;
							continue;
						case EmfPlusRecordType.EmfLineTo:
							this.ᜯ(A_3);
							num = 2;
							continue;
						case EmfPlusRecordType.EmfArcTo:
							this.ᜁ(A_3, true);
							num = 19;
							continue;
						case EmfPlusRecordType.EmfPolyDraw:
							this.ᜀ(this.ᜀ(A_3, A_2), true);
							num = 74;
							continue;
						case EmfPlusRecordType.EmfSetArcDirection:
							this.\u171C(A_3);
							num = 77;
							continue;
						case EmfPlusRecordType.EmfSetMiterLimit:
							this.\u173D(A_3);
							num = 30;
							continue;
						case EmfPlusRecordType.EmfBeginPath:
							this.ᜱ(A_3);
							num = 49;
							continue;
						case EmfPlusRecordType.EmfEndPath:
							this.ᜮ(A_3);
							num = 37;
							continue;
						case EmfPlusRecordType.EmfCloseFigure:
							this.ᜍ(A_3);
							num = 67;
							continue;
						case EmfPlusRecordType.EmfFillPath:
							this.ᜌ(A_3);
							num = 15;
							continue;
						case EmfPlusRecordType.EmfStrokeAndFillPath:
							this.ᜋ(A_3);
							num = 26;
							continue;
						case EmfPlusRecordType.EmfStrokePath:
							this.ᜊ(A_3);
							num = 54;
							continue;
						case EmfPlusRecordType.EmfFlattenPath:
							this.\u171B(A_3);
							num = 18;
							continue;
						case EmfPlusRecordType.EmfWidenPath:
							this.\u171A(A_3);
							num = 80;
							continue;
						case EmfPlusRecordType.EmfSelectClipPath:
							this.ᜬ(A_3);
							num = 73;
							continue;
						case EmfPlusRecordType.EmfAbortPath:
							this.ᜭ(A_3);
							num = 27;
							continue;
						case EmfPlusRecordType.EmfFillRgn:
							this.ᜂ(this.ᜀ(A_3, A_2), A_3);
							num = 34;
							continue;
						case EmfPlusRecordType.EmfPaintRgn:
							this.ᜁ(this.ᜀ(A_3, A_2), A_3);
							num = 53;
							continue;
						case EmfPlusRecordType.EmfExtSelectClipRgn:
							this.ᜀ(this.ᜀ(A_3, A_2), A_3);
							num = 31;
							continue;
						case EmfPlusRecordType.EmfBitBlt:
							this.ᜈ(A_3);
							num = 61;
							continue;
						case EmfPlusRecordType.EmfStretchBlt:
							this.ᜇ(A_3);
							num = 57;
							continue;
						case EmfPlusRecordType.EmfMaskBlt:
							this.ᜆ(A_3);
							num = 11;
							continue;
						case EmfPlusRecordType.EmfStretchDIBits:
							this.ᜉ(A_3);
							num = 68;
							continue;
						case EmfPlusRecordType.EmfExtCreateFontIndirect:
							this.ᜅ(A_3);
							num = 58;
							continue;
						case EmfPlusRecordType.EmfExtTextOutA:
							this.ᜀ(A_3, false);
							num = 70;
							continue;
						case EmfPlusRecordType.EmfExtTextOutW:
							this.ᜀ(A_3, true);
							num = 69;
							continue;
						case EmfPlusRecordType.EmfPolyBezier16:
							this.ᜧ(A_3);
							num = 0;
							continue;
						case EmfPlusRecordType.EmfPolygon16:
							this.ᜫ(A_3);
							num = 50;
							continue;
						case EmfPlusRecordType.EmfPolyline16:
							this.ᜤ(A_3);
							num = 20;
							continue;
						case EmfPlusRecordType.EmfPolyBezierTo16:
							this.ᜢ(A_3);
							num = 63;
							continue;
						case EmfPlusRecordType.EmfPolylineTo16:
							this.ᜠ(A_3);
							num = 65;
							continue;
						case EmfPlusRecordType.EmfPolyPolyline16:
							this.ᜂ(this.ᜀ(A_3, A_2), false);
							num = 16;
							continue;
						case EmfPlusRecordType.EmfPolyPolygon16:
							this.ᜂ(this.ᜀ(A_3, A_2), false);
							num = 44;
							continue;
						case EmfPlusRecordType.EmfPolyDraw16:
							this.ᜀ(this.ᜀ(A_3, A_2), false);
							num = 32;
							continue;
						case EmfPlusRecordType.EmfCreateDibPatternBrushPt:
							this.ᜄ(A_3);
							num = 4;
							continue;
						case EmfPlusRecordType.EmfExtCreatePen:
							this.\u173B(A_3);
							num = 75;
							continue;
						case EmfPlusRecordType.EmfSetIcmMode:
							this.ᜪ(A_3);
							num = 84;
							continue;
						case EmfPlusRecordType.EmfAlphaBlend:
							this.ᜩ(A_3);
							num = 48;
							continue;
						case EmfPlusRecordType.EmfSetLayout:
							this.ᜂ(A_3);
							num = 64;
							continue;
						default:
							num = 39;
							continue;
						}
						break;
					case 29:
						goto IL_0B83;
					case 30:
						goto IL_0B83;
					case 31:
						goto IL_0B83;
					case 32:
						goto IL_0B83;
					case 33:
						goto IL_0B83;
					case 34:
						goto IL_0B83;
					case 35:
						goto IL_0654;
					case 36:
						goto IL_0B83;
					case 37:
						goto IL_0B83;
					case 38:
						goto IL_0B83;
					case 39:
						num = 1;
						continue;
					case 40:
						goto IL_0B83;
					case 41:
						goto IL_0B83;
					case 42:
						goto IL_0B83;
					case 43:
						goto IL_0B83;
					case 44:
						goto IL_0B83;
					case 45:
						goto IL_0B83;
					case 46:
						goto IL_0B83;
					case 47:
						goto IL_0B83;
					case 48:
						goto IL_0B83;
					case 49:
						goto IL_0B83;
					case 50:
						goto IL_0B83;
					case 51:
						goto IL_0B83;
					case 52:
						goto IL_0B83;
					case 53:
						goto IL_0B83;
					case 54:
						goto IL_0B83;
					case 55:
						goto IL_0B83;
					case 56:
						goto IL_0B83;
					case 57:
						goto IL_0B83;
					case 58:
						goto IL_0B83;
					case 59:
						goto IL_0B83;
					case 60:
						goto IL_0B83;
					case 61:
						goto IL_0B83;
					case 62:
						goto IL_0B83;
					case 63:
						goto IL_0B83;
					case 64:
						goto IL_0B83;
					case 65:
						goto IL_0B83;
					case 66:
						goto IL_0B83;
					case 67:
						goto IL_0B83;
					case 68:
						goto IL_0B83;
					case 69:
						goto IL_0B83;
					case 70:
						goto IL_0B83;
					case 71:
						goto IL_0B83;
					case 72:
						goto IL_0B83;
					case 73:
						goto IL_0B83;
					case 74:
						goto IL_0B83;
					case 75:
						goto IL_0B83;
					case 76:
						goto IL_0B83;
					case 77:
						goto IL_0B83;
					case 78:
						goto IL_0B83;
					case 79:
						goto IL_0B83;
					case 80:
						goto IL_0B83;
					case 81:
						goto IL_0B8E;
					case 82:
						goto IL_0B83;
					case 83:
						goto IL_0B83;
					case 84:
						goto IL_0B83;
					}
					break;
					IL_0B83:
					num = 81;
					continue;
					IL_0654:
					goto IL_0B83;
				}
			}
			IL_0B8E:;
		}
		catch (Exception)
		{
		}
		return true;
	}

	// Token: 0x06002869 RID: 10345 RVA: 0x001EFA98 File Offset: 0x001EEA98
	private new void ᜄ(byte[] A_0)
	{
		int num = 14;
		switch (0)
		{
		default:
			for (;;)
			{
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_0085;
					case 2:
					{
						PointF location;
						if (location != PointF.Empty)
						{
							num2 = 4;
							continue;
						}
						return;
					}
					case 3:
						goto IL_0051;
					case 4:
					{
						float num3;
						float num4;
						base.ᜏ().ᜀ(num3 + 1f, num4 + 1f, MatrixOrder.Append);
						num2 = 1;
						continue;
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
						int num5 = 0;
						RectangleF rectangleF = sprỡ.ᜁ(this.ᜀ(A_0, ref num5));
						sprỡ.ᜁ(this.ᜀ(A_0, ref num5));
						sprᱚ.SetMapMode(this.ᜈ().ᜏ(), 8);
						sprᣪ sprᣪ = default(sprᣪ);
						float width = rectangleF.Width;
						float height = rectangleF.Height;
						sprᱚ.SetWindowOrgEx(this.ᜈ().ᜏ(), (int)rectangleF.X, (int)rectangleF.Y, ref sprᣪ);
						base.ᜏ().\u1717();
						RectangleF rectangleF2 = new RectangleF(PointF.Empty, new SizeF(rectangleF.Width + 1f, rectangleF.Height + 1f));
						SizeF size = base.ᜏ().\u171E().Size;
						float num6 = size.Width / rectangleF2.Width;
						float num7 = size.Height / rectangleF2.Height;
						PointF location = rectangleF.Location;
						float num3 = Math.Abs(location.X);
						float num4 = Math.Abs(location.Y);
						num2 = 2;
					}
				}
				IL_0085:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_009B;
				}
			}
			IL_0051:
			throw new ArgumentNullException(PdfNamedAction.b("\ue88b\uef8d\ue48f\uf391", num));
			IL_009B:
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x0600286A RID: 10346 RVA: 0x001EFC84 File Offset: 0x001EEC84
	private new void ᜄ()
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
		base.ᜏ().\u1714();
	}

	// Token: 0x0600286B RID: 10347 RVA: 0x001EFCCC File Offset: 0x001EECCC
	private new void ᜃ(byte[] A_0)
	{
		int num = 11;
		if (true)
		{
		}
		if (A_0 != null)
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
				sprᱚ.SaveDC(this.ᜈ().ᜏ());
				this.ᜈ().ᜀ(base.ᜏ().ᜠ());
				this.ᜈ().\u1715();
				return;
			}
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ued88\uea8a歷\uee8e", num));
	}

	// Token: 0x0600286C RID: 10348 RVA: 0x001EFD5C File Offset: 0x001EED5C
	private new void ᜂ(byte[] A_0)
	{
		int num = 12;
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
				int num2 = BitConverter.ToInt32(A_0, 0);
				sprᱚ.RestoreDC(this.ᜈ().ᜏ(), num2);
				base.ᜏ().ᜀ(this.ᜈ().ᜆ());
				this.ᜈ().ᜀ(num2);
				return;
			}
			}
		}
		if (true)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\uee89\ued8b揄\uf18f", num));
	}

	// Token: 0x0600286D RID: 10349 RVA: 0x001EFDF8 File Offset: 0x001EEDF8
	private void \u173D(IntPtr A_0)
	{
		int num = 0;
		switch (num)
		{
		default:
			for (;;)
			{
				if (true)
				{
				}
				Type typeFromHandle = typeof(sprᴨ);
				sprᴨ sprᴨ = (sprᴨ)this.ᜀ(A_0, typeFromHandle);
				float num2;
				bool flag = sprᱚ.SetMiterLimit(this.ᜈ().ᜏ(), (float)sprᴨ.ᜀ, out num2);
				sprἈ.ᜀ(flag);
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
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						if (this.ᜈ().ᜂ() != null)
						{
							num = 2;
							continue;
						}
						return;
					case 2:
						this.ᜈ().ᜂ().MiterLimit = this.ᜆ((float)sprᴨ.ᜀ);
						num = 0;
						continue;
					}
					break;
				}
			}
			return;
		}
	}

	// Token: 0x0600286E RID: 10350 RVA: 0x001EFEE0 File Offset: 0x001EEEE0
	private void \u173C(IntPtr A_0)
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
		Type typeFromHandle = typeof(spr\u238A);
		spr\u238A spr_u238A = (spr\u238A)this.ᜀ(A_0, typeFromHandle);
		this.ᜄ = this.ᜀ(spr_u238A);
		this.ᜃ();
		bool flag = sprᱚ.ModifyWorldTransform(this.ᜈ().ᜏ(), ref spr_u238A.ᜀ, (int)spr_u238A.ᜁ);
		sprἈ.ᜀ(flag);
	}

	// Token: 0x0600286F RID: 10351 RVA: 0x001EFF6C File Offset: 0x001EEF6C
	private void \u173B(IntPtr A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u2082 spr_u;
			Pen pen;
			for (;;)
			{
				spr_u = (spr\u2082)this.ᜀ(A_0, default(spr\u2082));
				PS_PEN_TYPE ps_PEN_TYPE = (PS_PEN_TYPE)(spr_u.ᜅ & 983040);
				float num = (float)spr_u.ᜆ;
				int num2 = 22;
				for (;;)
				{
					PS_PEN_CAP_STYLE ps_PEN_CAP_STYLE;
					PS_PEN_JOIN_STYLE ps_PEN_JOIN_STYLE;
					float num3;
					PS_PEN_STYLE ps_PEN_STYLE;
					bool miterLimit;
					switch (num2)
					{
					case 0:
						pen.EndCap = LineCap.Flat;
						num2 = 6;
						continue;
					case 1:
						num2 = 8;
						continue;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0237;
						default:
							if (false)
							{
							}
							num = this.ᜄ(num);
							num2 = 21;
							continue;
						}
						break;
					case 3:
						goto IL_020B;
					case 4:
						goto IL_012A;
					case 5:
						num2 = 24;
						continue;
					case 6:
						goto IL_01C2;
					case 7:
						if (ps_PEN_CAP_STYLE != PS_PEN_CAP_STYLE.PS_ENDCAP_ROUND)
						{
							num2 = 5;
							continue;
						}
						pen.EndCap = LineCap.Round;
						num2 = 10;
						continue;
					case 8:
						if (ps_PEN_JOIN_STYLE != PS_PEN_JOIN_STYLE.PS_JOIN_MITER)
						{
							num2 = 14;
							continue;
						}
						pen.LineJoin = LineJoin.Miter;
						num2 = 3;
						continue;
					case 9:
						if (ps_PEN_CAP_STYLE == PS_PEN_CAP_STYLE.PS_ENDCAP_FLAT)
						{
							num2 = 0;
							continue;
						}
						goto IL_01C2;
					case 10:
						goto IL_01C2;
					case 11:
						pen.MiterLimit = num3;
						num2 = 4;
						continue;
					case 12:
						goto IL_02EA;
					case 13:
						if (ps_PEN_JOIN_STYLE != PS_PEN_JOIN_STYLE.PS_JOIN_BEVEL)
						{
							num2 = 1;
							continue;
						}
						pen.LineJoin = LineJoin.Bevel;
						num2 = 26;
						continue;
					case 14:
						num2 = 20;
						continue;
					case 15:
						pen.DashStyle = (DashStyle)ps_PEN_STYLE;
						goto IL_0237;
					case 16:
						num2 = 13;
						continue;
					case 17:
						num2 = 9;
						continue;
					case 18:
						goto IL_01C2;
					case 19:
						if (ps_PEN_STYLE < PS_PEN_STYLE.PS_NULL)
						{
							num2 = 15;
							continue;
						}
						goto IL_02EA;
					case 20:
						goto IL_0254;
					case 21:
						goto IL_0174;
					case 22:
						if (ps_PEN_TYPE == PS_PEN_TYPE.PS_GEOMETRIC)
						{
							num2 = 2;
							continue;
						}
						goto IL_0174;
					case 23:
						if (ps_PEN_JOIN_STYLE != PS_PEN_JOIN_STYLE.PS_JOIN_ROUND)
						{
							num2 = 16;
							continue;
						}
						pen.LineJoin = LineJoin.Round;
						num2 = 25;
						continue;
					case 24:
						if (ps_PEN_CAP_STYLE != PS_PEN_CAP_STYLE.PS_ENDCAP_SQUARE)
						{
							num2 = 17;
							continue;
						}
						pen.EndCap = LineCap.Square;
						num2 = 18;
						continue;
					case 25:
						goto IL_026D;
					case 26:
						goto IL_016F;
					case 27:
						if (miterLimit)
						{
							num2 = 11;
							continue;
						}
						goto IL_012A;
					}
					break;
					IL_012A:
					ps_PEN_STYLE = (PS_PEN_STYLE)(spr_u.ᜅ & 15);
					num2 = 19;
					continue;
					IL_0174:
					Color color = ColorTranslator.FromWin32(spr_u.ᜈ);
					pen = new Pen(color, num);
					miterLimit = sprᱚ.GetMiterLimit(this.ᜈ().ᜏ(), out num3);
					num2 = 27;
					continue;
					IL_01C2:
					PS_PEN_JOIN_STYLE ps_PEN_JOIN_STYLE2 = (PS_PEN_JOIN_STYLE)(spr_u.ᜅ & 61440);
					ps_PEN_JOIN_STYLE = ps_PEN_JOIN_STYLE2;
					num2 = 23;
					continue;
					IL_0237:
					num2 = 12;
					continue;
					IL_02EA:
					PS_PEN_CAP_STYLE ps_PEN_CAP_STYLE2 = (PS_PEN_CAP_STYLE)(spr_u.ᜅ & 3840);
					ps_PEN_CAP_STYLE = ps_PEN_CAP_STYLE2;
					num2 = 7;
				}
			}
			IL_016F:
			goto IL_038D;
			IL_020B:
			if (true)
			{
			}
			IL_0254:
			IL_026D:
			IL_038D:
			int num4 = spr_u.ᜀ;
			this.ᜈ().ᜇ().ᜀ(pen, num4);
			return;
		}
		}
	}

	// Token: 0x06002870 RID: 10352 RVA: 0x001F0324 File Offset: 0x001EF324
	private new void ᜁ(byte[] A_0)
	{
		int num = 0;
		int num2 = 1;
		for (;;)
		{
			object obj;
			switch (num2)
			{
			case 0:
				goto IL_005B;
			case 1:
				if (true)
				{
				}
				break;
			case 2:
				this.ᜅ = (obj as spr\u2298).ᜁ();
				goto IL_0053;
			case 3:
				if (obj is spr\u2298)
				{
					num2 = 2;
					continue;
				}
				return;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0053;
				default:
					goto IL_00C0;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			int num3 = BitConverter.ToInt32(A_0, 0);
			obj = this.ᜈ().ᜇ().ᜂ(num3);
			this.ᜈ().ᜀ(obj);
			num2 = 3;
			continue;
			IL_0053:
			num2 = 0;
		}
		IL_005B:
		return;
		IL_00C0:
		if (false)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\u1a7d\ue17f\uf681\ue583", num));
	}

	// Token: 0x06002871 RID: 10353 RVA: 0x001F040C File Offset: 0x001EF40C
	private new void ᜀ(byte[] A_0)
	{
		int num = 11;
		if (A_0 != null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				int num2 = BitConverter.ToInt32(A_0, 0);
				object obj = this.ᜈ().ᜇ().ᜃ(num2);
				this.ᜈ().ᜁ(obj);
				return;
			}
			}
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ued88\uea8a歷\uee8e", num));
	}

	// Token: 0x06002872 RID: 10354 RVA: 0x001F0490 File Offset: 0x001EF490
	private void \u173A(IntPtr A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				Type typeFromHandle = typeof(spr\u2027);
				spr\u2027 spr_u = (spr\u2027)this.ᜀ(A_0, typeFromHandle);
				Brush brush = null;
				Color color = ColorTranslator.FromWin32(spr_u.ᜁ.ᜁ);
				BS_BRUSH_STYLE bs_BRUSH_STYLE = spr_u.ᜁ.ᜀ;
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00A0;
					case 1:
						return;
					case 2:
						goto IL_00A0;
					case 3:
						switch (bs_BRUSH_STYLE)
						{
						case BS_BRUSH_STYLE.BS_SOLID:
							brush = new SolidBrush(color);
							num = 4;
							continue;
						case BS_BRUSH_STYLE.BS_NULL:
							brush = new SolidBrush(Color.Empty);
							num = 5;
							continue;
						case BS_BRUSH_STYLE.BS_HATCHED:
						{
							HatchStyle hatchStyle = (HatchStyle)spr_u.ᜁ.ᜂ;
							int bkColor = sprᱚ.GetBkColor(this.ᜈ().ᜏ());
							Color color2 = ColorTranslator.FromWin32(bkColor);
							brush = new HatchBrush(hatchStyle, color, color2);
							num = 2;
							continue;
						}
						default:
							num = 6;
							continue;
						}
						break;
					case 4:
						goto IL_00A0;
					case 5:
						goto IL_00DF;
					case 6:
						num = 0;
						continue;
					case 7:
						if (brush != null)
						{
							if (true)
							{
							}
							num = 8;
							continue;
						}
						return;
					case 8:
					{
						int num2 = spr_u.ᜀ;
						this.ᜈ().ᜇ().ᜀ(brush, num2);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00DF;
						default:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					}
					}
					break;
					IL_00A0:
					num = 7;
					continue;
					IL_00DF:
					goto IL_00A0;
				}
			}
			return;
		}
	}

	// Token: 0x06002873 RID: 10355 RVA: 0x001F063C File Offset: 0x001EF63C
	private void \u1739(IntPtr A_0)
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
		Type typeFromHandle = typeof(sprỂ);
		FillMode fillMode = (FillMode)(((sprỂ)this.ᜀ(A_0, typeFromHandle)).ᜀ - 1);
		this.ᜈ().ᜀ(fillMode);
	}

	// Token: 0x06002874 RID: 10356 RVA: 0x001F06A8 File Offset: 0x001EF6A8
	private new void ᜂ(byte[] A_0, bool A_1)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			int num2 = 14;
			GraphicsPath graphicsPath;
			for (;;)
			{
				int num3;
				Point[] array;
				int num5;
				int num6;
				int num7;
				int num8;
				int[] array3;
				switch (num2)
				{
				case 0:
					goto IL_00C6;
				case 1:
				{
					bool flag = true;
					num2 = 28;
					continue;
				}
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_03D0;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 25;
						continue;
					}
					break;
				case 3:
				{
					int num4;
					if (num3 >= num4)
					{
						num2 = 11;
						continue;
					}
					PointF pointF = array[num3];
					PointF[] array2;
					array2[num5] = pointF;
					num2 = 18;
					continue;
				}
				case 4:
					goto IL_023A;
				case 5:
					goto IL_0210;
				case 6:
				{
					bool flag;
					if (flag)
					{
						num2 = 8;
						continue;
					}
					goto IL_023A;
				}
				case 7:
				{
					PointF[] array2;
					PointF pointF2 = array2[num5 - 1];
					num2 = 24;
					continue;
				}
				case 8:
				{
					PointF[] array2;
					graphicsPath.AddPolygon(array2);
					graphicsPath.CloseFigure();
					num2 = 4;
					continue;
				}
				case 9:
					if (this.ᜈ().ᜅ() != null)
					{
						num2 = 30;
						continue;
					}
					goto IL_038B;
				case 10:
					goto IL_035E;
				case 11:
					num6 += num5;
					num2 = 6;
					continue;
				case 12:
					base.ᜏ().ᜀ(this.ᜈ().ᜅ(), graphicsPath);
					goto IL_03D0;
				case 13:
				{
					if (num7 >= num8)
					{
						num2 = 2;
						continue;
					}
					int num9 = array3[num7];
					PointF[] array2 = new PointF[num9];
					num5 = 0;
					bool flag = false;
					num3 = num6;
					int num4 = num6 + num9;
					num2 = 10;
					continue;
				}
				case 15:
					goto IL_0402;
				case 16:
					if (this.ᜈ().ᜄ() == FillMode.Alternate)
					{
						num2 = 22;
						continue;
					}
					goto IL_0210;
				case 17:
					if (this.ᜈ().ᜂ() != null)
					{
						num2 = 23;
						continue;
					}
					goto IL_04B7;
				case 18:
					if (num5 > 0)
					{
						num2 = 7;
						continue;
					}
					goto IL_0344;
				case 19:
					goto IL_035E;
				case 20:
					goto IL_02B9;
				case 21:
					goto IL_0446;
				case 22:
					base.ᜏ().ᜀ(this.ᜈ().ᜅ(), new Region(graphicsPath));
					num2 = 5;
					continue;
				case 23:
					base.ᜏ().ᜀ(new Pen(this.ᜈ().ᜅ()), graphicsPath);
					num2 = 20;
					continue;
				case 24:
				{
					PointF pointF;
					PointF pointF2;
					if (pointF2 != pointF)
					{
						num2 = 1;
						continue;
					}
					goto IL_0344;
				}
				case 25:
					if (this.ᜈ().ᜑ())
					{
						num2 = 26;
						continue;
					}
					num2 = 9;
					continue;
				case 26:
					this.ᜈ().ᜎ().AddPath(graphicsPath, false);
					num2 = 21;
					continue;
				case 27:
					num2 = 16;
					continue;
				case 28:
					goto IL_0344;
				case 29:
					if (this.ᜈ().ᜄ() == FillMode.Winding)
					{
						num2 = 12;
						continue;
					}
					goto IL_038B;
				case 30:
					num2 = 29;
					continue;
				case 31:
					goto IL_0402;
				case 32:
					if (this.ᜈ().ᜅ() != null)
					{
						num2 = 27;
						continue;
					}
					goto IL_0210;
				case 33:
					goto IL_0210;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				int num10 = 0;
				int num11 = sprἈ.ᜂ;
				this.ᜀ(A_0, ref num10);
				num8 = BitConverter.ToInt32(A_0, num10);
				num10 += num11;
				int num12 = BitConverter.ToInt32(A_0, num10);
				num10 += num11;
				array3 = this.ᜀ(A_0, num8, ref num10);
				array = this.ᜀ(A_0, num12, ref num10, A_1);
				num6 = 0;
				graphicsPath = new GraphicsPath(this.ᜈ().ᜄ());
				num7 = 0;
				num2 = 15;
				continue;
				IL_0210:
				num2 = 17;
				continue;
				IL_023A:
				num7++;
				num2 = 31;
				continue;
				IL_0344:
				num5++;
				num3++;
				num2 = 19;
				continue;
				IL_035E:
				num2 = 3;
				continue;
				IL_038B:
				num2 = 32;
				continue;
				IL_03D0:
				num2 = 33;
				continue;
				IL_0402:
				num2 = 13;
			}
			IL_00C6:
			throw new ArgumentNullException(PdfNamedAction.b("\ueb8e\uf090\ue792\uf494", num));
			IL_02B9:
			IL_0446:
			IL_04B7:
			graphicsPath.Dispose();
			return;
		}
		}
	}

	// Token: 0x06002875 RID: 10357 RVA: 0x001F0B74 File Offset: 0x001EFB74
	private void \u1738(IntPtr A_0)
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
		Type typeFromHandle = typeof(sprỂ);
		sprỂ sprỂ = (sprỂ)this.ᜀ(A_0, typeFromHandle);
		sprᱚ.SetMapMode(this.ᜈ().ᜏ(), sprỂ.ᜀ);
	}

	// Token: 0x06002876 RID: 10358 RVA: 0x001F0BE0 File Offset: 0x001EFBE0
	private void \u1737(IntPtr A_0)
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
		Type typeFromHandle = typeof(sprⅎ);
		spr\u193E spr_u193E = ((sprⅎ)this.ᜀ(A_0, typeFromHandle)).ᜀ;
		sprᣪ sprᣪ = default(sprᣪ);
		sprᱚ.SetWindowOrgEx(this.ᜈ().ᜏ(), spr_u193E.ᜀ, spr_u193E.ᜁ, ref sprᣪ);
	}

	// Token: 0x06002877 RID: 10359 RVA: 0x001F0C68 File Offset: 0x001EFC68
	private void \u1736(IntPtr A_0)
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
		Type typeFromHandle = typeof(sprⅎ);
		spr\u193E spr_u193E = ((sprⅎ)this.ᜀ(A_0, typeFromHandle)).ᜀ;
		spr\u193E spr_u193E2 = default(spr\u193E);
		sprᱚ.SetWindowExtEx(this.ᜈ().ᜏ(), spr_u193E.ᜀ, spr_u193E.ᜁ, ref spr_u193E2);
	}

	// Token: 0x06002878 RID: 10360 RVA: 0x001F0CF0 File Offset: 0x001EFCF0
	private void \u1735(IntPtr A_0)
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
		Type typeFromHandle = typeof(spr\u24FF);
		sprᣪ sprᣪ = ((spr\u24FF)this.ᜀ(A_0, typeFromHandle)).ᜀ;
		sprᣪ sprᣪ2 = default(sprᣪ);
		sprᱚ.SetViewportOrgEx(this.ᜈ().ᜏ(), sprᣪ.ᜀ, sprᣪ.ᜁ, ref sprᣪ2);
	}

	// Token: 0x06002879 RID: 10361 RVA: 0x001F0D78 File Offset: 0x001EFD78
	private void \u1734(IntPtr A_0)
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
		Type typeFromHandle = typeof(sprⅎ);
		spr\u193E spr_u193E = ((sprⅎ)this.ᜀ(A_0, typeFromHandle)).ᜀ;
		spr\u193E spr_u193E2 = default(spr\u193E);
		sprᱚ.SetViewportExtEx(this.ᜈ().ᜏ(), spr_u193E.ᜀ, spr_u193E.ᜁ, ref spr_u193E2);
	}

	// Token: 0x0600287A RID: 10362 RVA: 0x001F0E00 File Offset: 0x001EFE00
	private new bool ᜀ(spr\u193E A_0)
	{
		if (A_0.ᜀ > 1)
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
				if (true)
				{
				}
				return false;
			}
		}
		return A_0.ᜁ <= 1;
	}

	// Token: 0x0600287B RID: 10363 RVA: 0x001F0E58 File Offset: 0x001EFE58
	private void \u1733(IntPtr A_0)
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
		Type typeFromHandle = typeof(spr\u2061);
		spr\u2061 spr_u = (spr\u2061)this.ᜀ(A_0, typeFromHandle);
		spr\u193E spr_u193E = default(spr\u193E);
		bool flag = sprᱚ.ScaleViewportExtEx(this.ᜈ().ᜏ(), spr_u.ᜀ, spr_u.ᜁ, spr_u.ᜂ, spr_u.ᜃ, ref spr_u193E);
		sprἈ.ᜀ(flag);
	}

	// Token: 0x0600287C RID: 10364 RVA: 0x001F0EEC File Offset: 0x001EFEEC
	private void \u1732(IntPtr A_0)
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
		Type typeFromHandle = typeof(spr\u2061);
		spr\u2061 spr_u = (spr\u2061)this.ᜀ(A_0, typeFromHandle);
		spr\u193E spr_u193E = default(spr\u193E);
		bool flag = sprᱚ.ScaleWindowExtEx(this.ᜈ().ᜏ(), spr_u.ᜀ, spr_u.ᜁ, spr_u.ᜂ, spr_u.ᜃ, ref spr_u193E);
		sprἈ.ᜀ(flag);
	}

	// Token: 0x0600287D RID: 10365 RVA: 0x001F0F80 File Offset: 0x001EFF80
	private void ᜱ(IntPtr A_0)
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
		bool flag = sprᱚ.BeginPath(this.ᜈ().ᜏ());
		sprἈ.ᜀ(flag);
		FillMode fillMode = this.ᜈ().ᜄ();
		this.ᜈ().ᜀ(new GraphicsPath(fillMode));
		this.ᜈ().ᜀ(true);
	}

	// Token: 0x0600287E RID: 10366 RVA: 0x001F0FFC File Offset: 0x001EFFFC
	private void ᜰ(IntPtr A_0)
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
		Type typeFromHandle = typeof(spr\u1A6E);
		sprᣪ sprᣪ = ((spr\u1A6E)this.ᜀ(A_0, typeFromHandle)).ᜀ;
		this.ᜈ().ᜀ(sprᣪ.ᜀ(sprᣪ));
	}

	// Token: 0x0600287F RID: 10367 RVA: 0x001F106C File Offset: 0x001F006C
	private void ᜯ(IntPtr A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			PointF pointF;
			PointF pointF2;
			for (;;)
			{
				Type typeFromHandle = typeof(spr\u1A6E);
				sprᣪ sprᣪ = ((spr\u1A6E)this.ᜀ(A_0, typeFromHandle)).ᜀ;
				pointF = this.ᜈ().ᜃ();
				pointF2 = new PointF((float)sprᣪ.ᜀ, (float)sprᣪ.ᜁ);
				pointF = this.ᜁ(pointF);
				pointF.X += this.ᜈ().ᜂ().Width / 2f;
				pointF.Y += this.ᜈ().ᜂ().Width / 2f;
				pointF2 = this.ᜁ(pointF2);
				pointF2.X += this.ᜈ().ᜂ().Width / 2f;
				pointF2.Y += this.ᜈ().ᜂ().Width / 2f;
				bool flag = sprᱚ.LineTo(this.ᜈ().ᜏ(), sprᣪ.ᜀ, sprᣪ.ᜁ);
				sprἈ.ᜀ(flag);
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜈ().ᜂ() != null)
						{
							num = 4;
							continue;
						}
						return;
					case 1:
						return;
					case 2:
						goto IL_0168;
					case 3:
						if (this.ᜈ().ᜑ())
						{
							num = 2;
							continue;
						}
						num = 0;
						continue;
					case 4:
					{
						PointF[] array = new PointF[] { pointF, pointF2 };
						base.ᜏ().ᜀ(this.ᜈ().ᜂ(), array);
						num = 1;
						continue;
					}
					}
					break;
				}
			}
			IL_0168:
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
			this.ᜈ().ᜎ().AddLine(pointF, pointF2);
			return;
		}
		}
	}

	// Token: 0x06002880 RID: 10368 RVA: 0x001F1294 File Offset: 0x001F0294
	private void ᜮ(IntPtr A_0)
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
		bool flag = sprᱚ.EndPath(this.ᜈ().ᜏ());
		sprἈ.ᜀ(flag);
		this.ᜈ().ᜀ(false);
	}

	// Token: 0x06002881 RID: 10369 RVA: 0x001F12F4 File Offset: 0x001F02F4
	private void ᜭ(IntPtr A_0)
	{
		for (;;)
		{
			bool flag = sprᱚ.AbortPath(this.ᜈ().ᜏ());
			sprἈ.ᜀ(flag);
			GraphicsPath graphicsPath = this.ᜈ().ᜎ();
			if (true)
			{
			}
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (graphicsPath != null)
					{
						goto IL_004A;
					}
					goto IL_0086;
				case 1:
					this.ᜈ().ᜀ(null);
					num = 2;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004A;
					default:
						goto IL_007E;
					}
					break;
				}
				break;
				IL_004A:
				num = 1;
			}
		}
		IL_007E:
		if (false)
		{
		}
		IL_0086:
		this.ᜈ().ᜀ(false);
	}

	// Token: 0x06002882 RID: 10370 RVA: 0x001F13A0 File Offset: 0x001F03A0
	private void ᜬ(IntPtr A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				Type typeFromHandle = typeof(sprỂ);
				sprỂ sprỂ = (sprỂ)this.ᜀ(A_0, typeFromHandle);
				bool flag = sprᱚ.SelectClipPath(this.ᜈ().ᜏ(), sprỂ.ᜀ);
				sprἈ.ᜀ(flag);
				GraphicsPath graphicsPath = this.ᜈ().ᜎ();
				int num = 0;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
						if (graphicsPath != null)
						{
							num = 5;
							continue;
						}
						return;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A9;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 2:
					{
						COMBINE_RGN combine_RGN;
						num2 = (int)combine_RGN;
						goto IL_0108;
					}
					case 3:
						return;
					case 4:
					{
						COMBINE_RGN combine_RGN;
						if (combine_RGN != COMBINE_RGN.RGN_COPY)
						{
							num = 1;
							continue;
						}
						num = 6;
						continue;
					}
					case 5:
					{
						COMBINE_RGN combine_RGN = (COMBINE_RGN)sprỂ.ᜀ;
						num = 4;
						continue;
					}
					case 6:
						goto IL_00A9;
					}
					break;
					IL_0108:
					int num3 = num2;
					CombineMode combineMode = (CombineMode)num3;
					base.ᜏ().ᜀ(graphicsPath, combineMode);
					num = 3;
					continue;
					IL_00A9:
					num2 = 0;
					goto IL_0108;
				}
			}
			return;
		}
	}

	// Token: 0x06002883 RID: 10371 RVA: 0x001F14D8 File Offset: 0x001F04D8
	private void ᜫ(IntPtr A_0)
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
			switch (0)
			{
			}
			break;
		}
		if (true)
		{
		}
		PointF[] array = this.ᜁ(((spr\u192E)this.ᜀ(A_0, default(spr\u192E))).ᜂ);
		try
		{
			int num = 11;
			for (;;)
			{
				GraphicsPath graphicsPath;
				switch (num)
				{
				case 0:
				{
					Color color;
					if (color.A != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0182;
				}
				case 1:
					goto IL_01E9;
				case 2:
					goto IL_01F5;
				case 3:
					this.ᜈ().ᜎ().AddPolygon(array);
					num = 4;
					continue;
				case 4:
					goto IL_01E9;
				case 5:
					goto IL_0196;
				case 6:
					if (this.ᜈ().ᜅ() != null)
					{
						num = 12;
						continue;
					}
					goto IL_0196;
				case 7:
					base.ᜏ().ᜀ(this.ᜈ().ᜂ(), graphicsPath);
					num = 9;
					continue;
				case 8:
				{
					Color color = this.ᜈ().ᜂ().Color;
					num = 0;
					continue;
				}
				case 9:
					goto IL_0182;
				case 10:
					if (this.ᜈ().ᜂ() != null)
					{
						num = 8;
						continue;
					}
					goto IL_0182;
				case 12:
					base.ᜏ().ᜀ(this.ᜈ().ᜅ(), graphicsPath);
					this.ᜁ(array);
					num = 5;
					continue;
				}
				if (this.ᜈ().ᜑ())
				{
					num = 3;
					continue;
				}
				graphicsPath = new GraphicsPath(this.ᜈ().ᜄ());
				graphicsPath.AddPolygon(array);
				num = 6;
				continue;
				IL_0182:
				graphicsPath.Dispose();
				num = 1;
				continue;
				IL_0196:
				num = 10;
				continue;
				IL_01E9:
				num = 2;
			}
			IL_01F5:;
		}
		catch
		{
		}
	}

	// Token: 0x06002884 RID: 10372 RVA: 0x001F16FC File Offset: 0x001F06FC
	private new void ᜁ(PointF[] A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			float num2;
			float num4;
			for (;;)
			{
				int num3;
				switch (num)
				{
				case 0:
					goto IL_00A2;
				case 1:
					num2 = A_0[num3].Y;
					num = 9;
					continue;
				case 3:
					if (A_0[num3].Y < num4)
					{
						num = 4;
						continue;
					}
					goto IL_00A2;
				case 4:
					num4 = A_0[num3].Y;
					num = 0;
					continue;
				case 5:
					if (A_0.Length < 2)
					{
						num = 12;
						continue;
					}
					num4 = A_0[0].Y;
					num2 = A_0[0].Y;
					num3 = 1;
					num = 7;
					continue;
				case 6:
					if (true)
					{
					}
					num = 5;
					continue;
				case 7:
					goto IL_0129;
				case 8:
					if (num3 >= A_0.Length)
					{
						num = 11;
						continue;
					}
					num = 10;
					continue;
				case 9:
					goto IL_009F;
				case 10:
					if (A_0[num3].Y > num2)
					{
						num = 1;
						continue;
					}
					num = 3;
					continue;
				case 11:
					goto IL_0147;
				case 12:
					goto IL_00F1;
				case 13:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009F;
					default:
						if (false)
						{
						}
						goto IL_0129;
					}
					break;
				}
				if (A_0 != null)
				{
					num = 6;
					continue;
				}
				break;
				IL_00A2:
				num3++;
				num = 13;
				continue;
				IL_009F:
				goto IL_00A2;
				IL_0129:
				num = 8;
			}
			return;
			IL_00F1:
			return;
			IL_0147:
			sprᠳ sprᠳ = new sprᠳ(num4, num2 - num4 + 1f);
			this.ᜆ().ᜂ(sprᠳ);
			return;
		}
		}
	}

	// Token: 0x06002885 RID: 10373 RVA: 0x001F18C4 File Offset: 0x001F08C4
	private void ᜪ(IntPtr A_0)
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
		Type typeFromHandle = typeof(sprỂ);
		sprỂ sprỂ = (sprỂ)this.ᜀ(A_0, typeFromHandle);
		sprᱚ.SetICMMode(this.ᜈ().ᜏ(), sprỂ.ᜀ);
	}

	// Token: 0x06002886 RID: 10374 RVA: 0x001F1930 File Offset: 0x001F0930
	private void ᜩ(IntPtr A_0)
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			sprᬏ sprᬏ;
			Rectangle rectangle;
			Rectangle rectangle2;
			Image image;
			Graphics graphics;
			for (;;)
			{
				Type type = typeof(sprᬏ);
				sprᬏ = (sprᬏ)this.ᜀ(A_0, type);
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						Point location;
						if (location.Y != 0)
						{
							num = 1;
							continue;
						}
						goto IL_02F5;
					}
					case 1:
					{
						sprᠳ sprᠳ = new sprᠳ((float)rectangle.Location.Y, (float)rectangle.Height);
						this.ᜆ().ᜂ(sprᠳ);
						num = 4;
						continue;
					}
					case 2:
						goto IL_0076;
					case 3:
					{
						if (this.ᜈ().ᜊ() != null)
						{
							num = 2;
							continue;
						}
						int num2 = sprᬏ.ᜋ;
						num2 -= 2 * sprἈ.ᜂ;
						IntPtr intPtr = new IntPtr(A_0.ToInt64() + (long)num2);
						type = typeof(sprᢄ);
						sprᢄ sprᢄ = (sprᢄ)this.ᜀ(intPtr, type);
						int ᜍ = sprᬏ.ᜍ;
						uint ᜎ = sprᬏ.ᜎ;
						rectangle2 = new Rectangle(sprᬏ.ᜆ, sprᬏ.ᜇ, sprᬏ.ᜏ, sprᬏ.ᜐ);
						rectangle = new Rectangle(sprᬏ.ᜁ, sprᬏ.ᜂ, sprᬏ.ᜃ, sprᬏ.ᜄ);
						rectangle = Rectangle.Truncate(this.ᜁ(rectangle));
						rectangle2 = Rectangle.Truncate(this.ᜁ(rectangle2));
						image = this.ᜀ(ᜍ, ᜎ, A_0, intPtr, sprᢄ, sprᬏ.ᜊ);
						graphics = Graphics.FromImage(image);
						num = 6;
						continue;
					}
					case 4:
						goto IL_02F3;
					case 5:
					{
						Point location = rectangle.Location;
						num = 0;
						continue;
					}
					case 6:
						if (rectangle.Height <= 0)
						{
							goto IL_02F5;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02F3;
						default:
							if (false)
							{
							}
							num = 5;
							continue;
						}
						break;
					}
					break;
				}
			}
			IL_0076:
			RectangleF empty = RectangleF.Empty;
			empty.X = this.ᜆ((float)sprᬏ.ᜆ);
			empty.Y = this.ᜅ((float)sprᬏ.ᜇ);
			empty.Width = this.ᜄ((float)sprᬏ.ᜏ);
			empty.Height = this.ᜃ((float)sprᬏ.ᜐ);
			RectangleF empty2 = RectangleF.Empty;
			empty2.X = this.ᜆ((float)sprᬏ.ᜁ);
			empty2.Y = this.ᜅ((float)sprᬏ.ᜂ);
			empty2.Width = this.ᜄ((float)sprᬏ.ᜃ);
			empty2.Height = this.ᜃ((float)sprᬏ.ᜄ);
			base.ᜏ().ᜀ(this.ᜈ().ᜊ(), empty2, empty, this.ᜈ().\u1714().PageUnit);
			return;
			IL_02F3:
			IL_02F5:
			base.ᜏ().ᜀ(image, rectangle, rectangle2, graphics.PageUnit);
			graphics.Dispose();
			return;
		}
		}
	}

	// Token: 0x06002887 RID: 10375 RVA: 0x001F1C5C File Offset: 0x001F0C5C
	private void ᜨ(IntPtr A_0)
	{
		PointF[] array;
		for (;;)
		{
			array = this.ᜀ(((sprᦝ)this.ᜀ(A_0, default(sprᦝ))).ᜂ);
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0083;
					default:
						if (false)
						{
						}
						if (this.ᜈ().ᜂ() != null)
						{
							num = 4;
							continue;
						}
						return;
					}
					break;
				case 1:
					goto IL_0062;
				case 2:
					return;
				case 3:
					if (this.ᜈ().ᜑ())
					{
						num = 1;
						continue;
					}
					num = 0;
					continue;
				case 4:
					base.ᜏ().ᜂ(this.ᜈ().ᜂ(), array);
					goto IL_0083;
				}
				break;
				IL_0083:
				num = 2;
			}
		}
		IL_0062:
		if (true)
		{
		}
		this.ᜈ().ᜎ().AddBeziers(array);
	}

	// Token: 0x06002888 RID: 10376 RVA: 0x001F1D58 File Offset: 0x001F0D58
	private void ᜧ(IntPtr A_0)
	{
		PointF[] array;
		for (;;)
		{
			array = this.ᜁ(((spr\u192E)this.ᜀ(A_0, default(spr\u192E))).ᜂ);
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					base.ᜏ().ᜂ(this.ᜈ().ᜂ(), array);
					goto IL_007B;
				case 1:
					return;
				case 2:
					goto IL_0062;
				case 3:
					if (this.ᜈ().ᜑ())
					{
						num = 2;
						continue;
					}
					num = 4;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007B;
					default:
						if (false)
						{
						}
						if (this.ᜈ().ᜂ() != null)
						{
							num = 0;
							continue;
						}
						return;
					}
					break;
				}
				break;
				IL_007B:
				num = 1;
			}
		}
		IL_0062:
		this.ᜈ().ᜎ().AddBeziers(array);
	}

	// Token: 0x06002889 RID: 10377 RVA: 0x001F1E54 File Offset: 0x001F0E54
	private void ᜦ(IntPtr A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (true)
			{
			}
			if (false)
			{
			}
			PointF[] array = this.ᜀ(((sprᦝ)this.ᜀ(A_0, default(sprᦝ))).ᜂ);
			try
			{
				int num = 0;
				for (;;)
				{
					GraphicsPath graphicsPath;
					switch (num)
					{
					case 1:
						goto IL_017A;
					case 2:
						goto IL_00D9;
					case 3:
						goto IL_017A;
					case 4:
						if (this.ᜈ().ᜅ() != null)
						{
							num = 7;
							continue;
						}
						goto IL_0131;
					case 5:
						goto IL_0185;
					case 6:
						base.ᜏ().ᜀ(this.ᜈ().ᜂ(), graphicsPath);
						num = 2;
						continue;
					case 7:
						base.ᜏ().ᜀ(this.ᜈ().ᜅ(), graphicsPath);
						num = 10;
						continue;
					case 8:
						if (this.ᜈ().ᜂ() != null)
						{
							num = 6;
							continue;
						}
						goto IL_00D9;
					case 9:
						this.ᜈ().ᜎ().AddPolygon(array);
						num = 3;
						continue;
					case 10:
						goto IL_0131;
					}
					if (this.ᜈ().ᜑ())
					{
						num = 9;
						continue;
					}
					graphicsPath = new GraphicsPath(this.ᜈ().ᜄ());
					graphicsPath.AddPolygon(array);
					num = 4;
					continue;
					IL_00D9:
					graphicsPath.Dispose();
					num = 1;
					continue;
					IL_0131:
					num = 8;
					continue;
					IL_017A:
					num = 5;
				}
				IL_0185:;
			}
			catch
			{
			}
			break;
		}
		}
	}

	// Token: 0x0600288A RID: 10378 RVA: 0x001F2014 File Offset: 0x001F1014
	private void ᜥ(IntPtr A_0)
	{
		PointF[] array;
		for (;;)
		{
			array = this.ᜀ(((sprᦝ)this.ᜀ(A_0, default(sprᦝ))).ᜂ);
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					base.ᜏ().ᜀ(this.ᜈ().ᜂ(), array);
					goto IL_007B;
				case 1:
					goto IL_0086;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007B;
					default:
						if (false)
						{
						}
						if (this.ᜈ().ᜂ() != null)
						{
							num = 0;
							continue;
						}
						return;
					}
					break;
				case 3:
					goto IL_0062;
				case 4:
					if (this.ᜈ().ᜑ())
					{
						num = 3;
						continue;
					}
					num = 2;
					continue;
				}
				break;
				IL_007B:
				num = 1;
			}
		}
		IL_0062:
		this.ᜈ().ᜎ().AddLines(array);
		return;
		IL_0086:
		if (true)
		{
		}
	}

	// Token: 0x0600288B RID: 10379 RVA: 0x001F2110 File Offset: 0x001F1110
	private void ᜤ(IntPtr A_0)
	{
		PointF[] array;
		for (;;)
		{
			array = this.ᜁ(((spr\u192E)this.ᜀ(A_0, default(spr\u192E))).ᜂ);
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0062;
				case 1:
					if (this.ᜈ().ᜑ())
					{
						num = 0;
						continue;
					}
					if (true)
					{
					}
					num = 3;
					continue;
				case 2:
					return;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007B;
					default:
						if (false)
						{
						}
						if (this.ᜈ().ᜂ() != null)
						{
							num = 4;
							continue;
						}
						return;
					}
					break;
				case 4:
					base.ᜏ().ᜀ(this.ᜈ().ᜂ(), array);
					goto IL_007B;
				}
				break;
				IL_007B:
				num = 2;
			}
		}
		IL_0062:
		this.ᜈ().ᜎ().AddLines(array);
	}

	// Token: 0x0600288C RID: 10380 RVA: 0x001F220C File Offset: 0x001F120C
	private void ᜣ(IntPtr A_0)
	{
		PointF[] array2;
		for (;;)
		{
			sprᦝ sprᦝ = (sprᦝ)this.ᜀ(A_0, default(sprᦝ));
			PointF[] array = this.ᜀ(sprᦝ.ᜂ);
			array2 = this.ᜀ(array);
			sprᱚ.PolyBezierTo(this.ᜈ().ᜏ(), sprᦝ.ᜂ, sprᦝ.ᜁ);
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					goto IL_008C;
				case 2:
					base.ᜏ().ᜂ(this.ᜈ().ᜂ(), array2);
					goto IL_00A5;
				case 3:
					if (this.ᜈ().ᜑ())
					{
						num = 1;
						continue;
					}
					if (true)
					{
					}
					num = 4;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A5;
					default:
						if (false)
						{
						}
						if (this.ᜈ().ᜂ() != null)
						{
							num = 2;
							continue;
						}
						return;
					}
					break;
				}
				break;
				IL_00A5:
				num = 0;
			}
		}
		IL_008C:
		this.ᜈ().ᜎ().AddBeziers(array2);
	}

	// Token: 0x0600288D RID: 10381 RVA: 0x001F2330 File Offset: 0x001F1330
	private void ᜢ(IntPtr A_0)
	{
		switch (0)
		{
		default:
		{
			PointF[] array2;
			for (;;)
			{
				spr\u192E spr_u192E = (spr\u192E)this.ᜀ(A_0, default(spr\u192E));
				PointF[] array = this.ᜁ(spr_u192E.ᜂ);
				array2 = this.ᜀ(array);
				sprᣪ[] array3 = this.ᜀ(spr_u192E.ᜂ);
				sprᱚ.PolyBezierTo(this.ᜈ().ᜏ(), array3, spr_u192E.ᜁ);
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜈ().ᜂ() != null)
						{
							num = 4;
							continue;
						}
						return;
					case 1:
						if (this.ᜈ().ᜑ())
						{
							num = 3;
							continue;
						}
						num = 0;
						continue;
					case 2:
						return;
					case 3:
						goto IL_00A5;
					case 4:
						base.ᜏ().ᜂ(this.ᜈ().ᜂ(), array2);
						num = 2;
						continue;
					}
					break;
				}
			}
			IL_00A5:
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
				break;
			}
			this.ᜈ().ᜎ().AddBeziers(array2);
			return;
		}
		}
	}

	// Token: 0x0600288E RID: 10382 RVA: 0x001F2470 File Offset: 0x001F1470
	private void ᜡ(IntPtr A_0)
	{
		PointF[] array2;
		for (;;)
		{
			sprᦝ sprᦝ = (sprᦝ)this.ᜀ(A_0, default(sprᦝ));
			PointF[] array = this.ᜀ(sprᦝ.ᜂ);
			array2 = this.ᜀ(array);
			sprᱚ.PolylineTo(this.ᜈ().ᜏ(), sprᦝ.ᜂ, sprᦝ.ᜁ);
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					base.ᜏ().ᜀ(this.ᜈ().ᜂ(), array2);
					goto IL_00AD;
				case 1:
					goto IL_008C;
				case 2:
					if (this.ᜈ().ᜑ())
					{
						num = 1;
						continue;
					}
					num = 3;
					continue;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AD;
					default:
						if (false)
						{
						}
						if (this.ᜈ().ᜂ() != null)
						{
							num = 0;
							continue;
						}
						return;
					}
					break;
				case 4:
					return;
				}
				break;
				IL_00AD:
				num = 4;
			}
		}
		IL_008C:
		this.ᜈ().ᜎ().AddLines(array2);
	}

	// Token: 0x0600288F RID: 10383 RVA: 0x001F2594 File Offset: 0x001F1594
	private void ᜠ(IntPtr A_0)
	{
		switch (0)
		{
		default:
		{
			PointF[] array2;
			for (;;)
			{
				spr\u192E spr_u192E = (spr\u192E)this.ᜀ(A_0, default(spr\u192E));
				PointF[] array = this.ᜁ(spr_u192E.ᜂ);
				array2 = this.ᜀ(array);
				sprᣪ[] array3 = this.ᜀ(spr_u192E.ᜂ);
				sprᱚ.PolylineTo(this.ᜈ().ᜏ(), array3, spr_u192E.ᜁ);
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜈ().ᜑ())
						{
							num = 3;
							continue;
						}
						num = 2;
						continue;
					case 1:
						base.ᜏ().ᜀ(this.ᜈ().ᜂ(), array2);
						goto IL_00D0;
					case 2:
						if (this.ᜈ().ᜂ() == null)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D0;
						default:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					case 3:
						goto IL_00AF;
					case 4:
						return;
					}
					break;
					IL_00D0:
					num = 4;
				}
			}
			IL_00AF:
			if (true)
			{
			}
			this.ᜈ().ᜎ().AddLines(array2);
			return;
		}
		}
	}

	// Token: 0x06002890 RID: 10384 RVA: 0x001F26D4 File Offset: 0x001F16D4
	private new void ᜁ(byte[] A_0, bool A_1)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 10;
			GraphicsPath graphicsPath;
			for (;;)
			{
				Point[] array;
				int num6;
				int num7;
				int[] array3;
				int num9;
				switch (num2)
				{
				case 0:
					if (this.ᜈ().ᜂ() != null)
					{
						num2 = 3;
						continue;
					}
					return;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01BB;
					default:
					{
						if (false)
						{
						}
						int num3;
						int num4;
						if (num3 >= num4)
						{
							num2 = 7;
							continue;
						}
						PointF pointF = array[num3];
						PointF[] array2;
						int num5;
						array2[num5] = pointF;
						num5++;
						num3++;
						num2 = 12;
						continue;
					}
					}
					break;
				case 2:
					goto IL_0280;
				case 3:
					base.ᜏ().ᜀ(this.ᜈ().ᜂ(), graphicsPath);
					graphicsPath.Dispose();
					num2 = 8;
					continue;
				case 4:
					if (this.ᜈ().ᜂ() != null)
					{
						num2 = 15;
						continue;
					}
					goto IL_0280;
				case 5:
					goto IL_00AF;
				case 6:
				{
					if (num6 >= num7)
					{
						goto IL_01BB;
					}
					int num8 = array3[num6];
					PointF[] array2 = new PointF[num8];
					int num5 = 0;
					int num3 = num9;
					int num4 = num9 + num8;
					num2 = 9;
					continue;
				}
				case 7:
				{
					int num5;
					num9 += num5;
					num2 = 4;
					continue;
				}
				case 8:
					return;
				case 9:
					goto IL_02AB;
				case 11:
					goto IL_019D;
				case 12:
					goto IL_02AB;
				case 13:
					num2 = 17;
					continue;
				case 14:
					goto IL_019D;
				case 15:
				{
					PointF[] array2;
					graphicsPath.AddLines(array2);
					graphicsPath.CloseFigure();
					num2 = 2;
					continue;
				}
				case 16:
					goto IL_0080;
				case 17:
					if (true)
					{
					}
					if (this.ᜈ().ᜑ())
					{
						num2 = 5;
						continue;
					}
					num2 = 0;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 16;
					continue;
				}
				int num10 = 0;
				int num11 = sprἈ.ᜂ;
				this.ᜀ(A_0, ref num10);
				num7 = BitConverter.ToInt32(A_0, num10);
				num10 += num11;
				int num12 = BitConverter.ToInt32(A_0, num10);
				num10 += num11;
				array3 = this.ᜀ(A_0, num7, ref num10);
				array = this.ᜀ(A_0, num12, ref num10, A_1);
				num9 = 0;
				graphicsPath = new GraphicsPath(this.ᜈ().ᜄ());
				num6 = 0;
				num2 = 14;
				continue;
				IL_019D:
				num2 = 6;
				continue;
				IL_01BB:
				num2 = 13;
				continue;
				IL_0280:
				num6++;
				num2 = 11;
				continue;
				IL_02AB:
				num2 = 1;
			}
			IL_0080:
			throw new ArgumentNullException(PdfNamedAction.b("\ue580\ue282\uf184\ue686", num));
			IL_00AF:
			this.ᜈ().ᜎ().AddPath(graphicsPath, false);
			return;
		}
		}
	}

	// Token: 0x06002891 RID: 10385 RVA: 0x001F29D0 File Offset: 0x001F19D0
	private void ᜟ(IntPtr A_0)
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
		Type typeFromHandle = typeof(spr\u1FFE);
		spr\u1FFE spr_u1FFE = (spr\u1FFE)this.ᜀ(A_0, typeFromHandle);
		float num = this.ᜆ((float)spr_u1FFE.ᜀ.ᜀ);
		float num2 = this.ᜅ((float)spr_u1FFE.ᜀ.ᜁ);
		base.ᜏ().ᜀ(num, num2);
	}

	// Token: 0x06002892 RID: 10386 RVA: 0x001F2A5C File Offset: 0x001F1A5C
	private void \u171E(IntPtr A_0)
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
		Type typeFromHandle = typeof(spr\u23B7);
		RectangleF rectangleF = this.ᜁ(sprỡ.ᜁ(((spr\u23B7)this.ᜀ(A_0, typeFromHandle)).ᜀ));
		base.ᜏ().ᜀ(Rectangle.Truncate(rectangleF));
	}

	// Token: 0x06002893 RID: 10387 RVA: 0x001F2AD4 File Offset: 0x001F1AD4
	private void \u171D(IntPtr A_0)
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
		Type typeFromHandle = typeof(spr\u23B7);
		RectangleF rectangleF = this.ᜁ(sprỡ.ᜁ(((spr\u23B7)this.ᜀ(A_0, typeFromHandle)).ᜀ));
		base.ᜏ().ᜂ(rectangleF);
		base.ᜏ().ᜀ(new Rectangle((int)rectangleF.Left, (int)rectangleF.Top, (int)rectangleF.Width, (int)rectangleF.Height));
	}

	// Token: 0x06002894 RID: 10388 RVA: 0x001F2B78 File Offset: 0x001F1B78
	private new void ᜀ(byte[] A_0, bool A_1)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			int num2 = 12;
			GraphicsPath graphicsPath;
			for (;;)
			{
				Point[] array;
				byte[] array2;
				PathPointType pathPointType;
				int num3;
				int num4;
				switch (num2)
				{
				case 0:
					return;
				case 1:
					if (this.ᜈ().ᜑ())
					{
						num2 = 2;
						continue;
					}
					num2 = 10;
					continue;
				case 2:
					goto IL_01AF;
				case 3:
				{
					PT_POINT_TYPE pt_POINT_TYPE;
					if ((byte)(pt_POINT_TYPE & PT_POINT_TYPE.PT_BEZIERTO) <= 0)
					{
						goto IL_027C;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E4;
					default:
						if (false)
						{
						}
						num2 = 13;
						continue;
					}
					break;
				}
				case 4:
					goto IL_0088;
				case 5:
					graphicsPath = new GraphicsPath(array, array2);
					graphicsPath.FillMode = this.ᜈ().ᜄ();
					num2 = 1;
					continue;
				case 6:
					if (true)
					{
					}
					base.ᜏ().ᜀ(this.ᜈ().ᜂ(), graphicsPath);
					graphicsPath.Dispose();
					num2 = 0;
					continue;
				case 7:
				{
					PT_POINT_TYPE pt_POINT_TYPE;
					if ((byte)(pt_POINT_TYPE & PT_POINT_TYPE.PT_CLOSEFIGURE) > 0)
					{
						goto IL_00E4;
					}
					goto IL_02B0;
				}
				case 8:
					pathPointType |= PathPointType.CloseSubpath;
					num2 = 17;
					continue;
				case 9:
					goto IL_008D;
				case 10:
					if (this.ᜈ().ᜂ() != null)
					{
						num2 = 6;
						continue;
					}
					return;
				case 11:
				{
					PT_POINT_TYPE pt_POINT_TYPE;
					if ((byte)(pt_POINT_TYPE & PT_POINT_TYPE.PT_LINETO) > 0)
					{
						num2 = 19;
						continue;
					}
					goto IL_01EC;
				}
				case 13:
					pathPointType |= PathPointType.Bezier;
					num2 = 18;
					continue;
				case 14:
					goto IL_008D;
				case 15:
				{
					if (num3 >= num4)
					{
						num2 = 5;
						continue;
					}
					PT_POINT_TYPE pt_POINT_TYPE = (PT_POINT_TYPE)A_0[num3];
					pathPointType = PathPointType.Start;
					num2 = 7;
					continue;
				}
				case 16:
					goto IL_01EC;
				case 17:
					goto IL_02B0;
				case 18:
					goto IL_027C;
				case 19:
					pathPointType |= PathPointType.Line;
					num2 = 16;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				int num5 = 0;
				int num6 = sprἈ.ᜂ;
				this.ᜀ(A_0, ref num5);
				int num7 = BitConverter.ToInt32(A_0, num5);
				num5 += num6;
				array = this.ᜀ(A_0, num7, ref num5, A_1);
				num4 = Math.Min(array.Length, A_0.Length - num5);
				this.ᜈ().ᜃ();
				array2 = new byte[num4];
				num3 = num5;
				num2 = 9;
				continue;
				IL_008D:
				num2 = 15;
				continue;
				IL_00E4:
				num2 = 8;
				continue;
				IL_01EC:
				num2 = 3;
				continue;
				IL_027C:
				array[num3 - num5];
				array2[num3] = (byte)pathPointType;
				num3 += num6;
				num2 = 14;
				continue;
				IL_02B0:
				num2 = 11;
			}
			IL_0088:
			throw new ArgumentNullException(PdfNamedAction.b("\ue47f\ue381\uf083\ue785", num));
			IL_01AF:
			this.ᜈ().ᜎ().AddPath(graphicsPath, false);
			return;
		}
		}
	}

	// Token: 0x06002895 RID: 10389 RVA: 0x001F2E88 File Offset: 0x001F1E88
	private void \u171C(IntPtr A_0)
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
		Type typeFromHandle = typeof(spr\u22EE);
		AD_ANGLEDIRECTION ad_ANGLEDIRECTION = (AD_ANGLEDIRECTION)((spr\u22EE)this.ᜀ(A_0, typeFromHandle)).ᜀ;
		this.ᜈ().ᜀ(ad_ANGLEDIRECTION);
	}

	// Token: 0x06002896 RID: 10390 RVA: 0x001F2EF0 File Offset: 0x001F1EF0
	private void \u171B(IntPtr A_0)
	{
		int num = 2;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0073;
			default:
				if (false)
				{
				}
				switch (num)
				{
				case 0:
					this.ᜈ().ᜎ().Flatten();
					num = 1;
					continue;
				case 1:
					goto IL_0071;
				}
				if (this.ᜈ().ᜎ() == null)
				{
					goto IL_0073;
				}
				num = 0;
				break;
			}
		}
		IL_0071:
		IL_0073:
		if (true)
		{
		}
	}

	// Token: 0x06002897 RID: 10391 RVA: 0x001F2F78 File Offset: 0x001F1F78
	private void \u171A(IntPtr A_0)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				if (this.ᜈ().ᜂ() != null)
				{
					num = 4;
					continue;
				}
				return;
			case 2:
				num = 1;
				continue;
			case 4:
				this.ᜈ().ᜎ().Widen(this.ᜈ().ᜂ());
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0034;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num = 0;
					continue;
				}
				break;
			}
			goto IL_0024;
			IL_0034:
			num = 2;
			continue;
			IL_0024:
			if (this.ᜈ().ᜎ() != null)
			{
				goto IL_0034;
			}
			break;
		}
	}

	// Token: 0x06002898 RID: 10392 RVA: 0x001F3040 File Offset: 0x001F2040
	private new void ᜂ(byte[] A_0, IntPtr A_1)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			Region region;
			for (;;)
			{
				spr\u2159 spr_u;
				int num4;
				int num5;
				int num6;
				int num7;
				switch (num2)
				{
				case 0:
				{
					Brush brush;
					if (brush != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_01EB;
				}
				case 1:
					goto IL_01C5;
				case 2:
				{
					int num3 = spr_u.ᜂ;
					object obj = this.ᜈ().ᜇ().ᜂ()[num3];
					Brush brush = obj as Brush;
					num2 = 0;
					continue;
				}
				case 4:
				{
					Brush brush;
					base.ᜏ().ᜀ(brush, region);
					goto IL_011F;
				}
				case 5:
				{
					if (num4 >= num5)
					{
						num2 = 2;
						continue;
					}
					RectangleF rectangleF = sprỡ.ᜁ(this.ᜀ(A_0, ref num6));
					rectangleF = this.ᜁ(rectangleF);
					region.Union(rectangleF);
					num4 += num7;
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_011F;
					default:
						goto IL_0141;
					}
					break;
				case 7:
					goto IL_01C5;
				case 8:
					goto IL_005C;
				}
				if (A_0 == null)
				{
					num2 = 8;
					continue;
				}
				Type typeFromHandle = typeof(spr\u2159);
				spr_u = (spr\u2159)this.ᜀ(A_1, typeFromHandle);
				int num8 = Marshal.SizeOf(typeFromHandle);
				int num9 = spr_u.ᜃ.ᜀ.ᜂ;
				num6 = num8;
				num5 = Math.Min(num9 * sprἈ.ᜂ * 4, A_0.Length - num6);
				num7 = Marshal.SizeOf(typeof(sprỡ));
				region = new Region(Rectangle.Empty);
				num4 = 0;
				num2 = 7;
				continue;
				IL_011F:
				num2 = 6;
				continue;
				IL_01C5:
				num2 = 5;
			}
			IL_005C:
			throw new ArgumentNullException(PdfNamedAction.b("\ueb8e\uf090\ue792\uf494", num));
			IL_0141:
			if (false)
			{
			}
			IL_01EB:
			region.Dispose();
			return;
		}
		}
	}

	// Token: 0x06002899 RID: 10393 RVA: 0x001F3240 File Offset: 0x001F2240
	private new void ᜁ(byte[] A_0, IntPtr A_1)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			Region region;
			for (;;)
			{
				int num3;
				int num4;
				int num5;
				int num6;
				switch (num2)
				{
				case 0:
					goto IL_0197;
				case 1:
				{
					if (num3 >= num4)
					{
						num2 = 2;
						continue;
					}
					RectangleF rectangleF = sprỡ.ᜁ(this.ᜀ(A_0, ref num5));
					rectangleF = this.ᜁ(rectangleF);
					region.Union(rectangleF);
					num3 += num6;
					num2 = 0;
					continue;
				}
				case 2:
					num2 = 8;
					continue;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0195;
					default:
						goto IL_0113;
					}
					break;
				case 5:
					goto IL_0195;
				case 6:
					base.ᜏ().ᜀ(this.ᜈ().ᜅ(), region);
					num2 = 3;
					continue;
				case 7:
					goto IL_005C;
				case 8:
					if (this.ᜈ().ᜅ() != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_01C7;
				}
				if (A_0 == null)
				{
					num2 = 7;
					continue;
				}
				Type typeFromHandle = typeof(sprἡ);
				sprἡ sprἡ = (sprἡ)this.ᜀ(A_1, typeFromHandle);
				int num7 = Marshal.SizeOf(typeFromHandle);
				int num8 = sprἡ.ᜂ.ᜀ.ᜂ;
				num5 = num7;
				num4 = Math.Min(num8 * sprἈ.ᜂ * 4, A_0.Length - num5);
				num6 = Marshal.SizeOf(typeof(sprỡ));
				region = new Region(Rectangle.Empty);
				num3 = 0;
				num2 = 5;
				continue;
				IL_0197:
				num2 = 1;
				continue;
				IL_0195:
				goto IL_0197;
			}
			IL_005C:
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue285\ue987ﺉ\ued8b", num));
			IL_0113:
			if (false)
			{
			}
			IL_01C7:
			region.Dispose();
			return;
		}
		}
	}

	// Token: 0x0600289A RID: 10394 RVA: 0x001F341C File Offset: 0x001F241C
	private new void ᜀ(byte[] A_0, IntPtr A_1)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 10;
			for (;;)
			{
				sprἚ sprἚ;
				int num3;
				Region region;
				int num6;
				int num8;
				int num9;
				switch (num2)
				{
				case 0:
					goto IL_00B5;
				case 1:
					if (sprἚ.ᜀ > 0)
					{
						num2 = 9;
						continue;
					}
					return;
				case 2:
				{
					COMBINE_RGN combine_RGN;
					num3 = (int)combine_RGN;
					goto IL_01BE;
				}
				case 3:
					num2 = 2;
					continue;
				case 4:
					goto IL_019C;
				case 5:
					goto IL_019C;
				case 6:
					goto IL_00B5;
				case 7:
				{
					COMBINE_RGN combine_RGN = (COMBINE_RGN)sprἚ.ᜁ;
					goto IL_0279;
				}
				case 8:
				{
					COMBINE_RGN combine_RGN2;
					switch (combine_RGN2)
					{
					case COMBINE_RGN.RGN_AND:
					{
						RectangleF rectangleF;
						region.Intersect(rectangleF);
						num2 = 5;
						continue;
					}
					case COMBINE_RGN.RGN_OR:
					{
						RectangleF rectangleF;
						region.Union(rectangleF);
						num2 = 17;
						continue;
					}
					case COMBINE_RGN.RGN_XOR:
					{
						RectangleF rectangleF;
						region.Xor(rectangleF);
						num2 = 18;
						continue;
					}
					case COMBINE_RGN.RGN_DIFF:
					{
						RectangleF rectangleF;
						region.Exclude(rectangleF);
						num2 = 20;
						continue;
					}
					case COMBINE_RGN.RGN_COPY:
					{
						RectangleF rectangleF;
						region.Union(rectangleF);
						num2 = 12;
						continue;
					}
					default:
						num2 = 13;
						continue;
					}
					break;
				}
				case 9:
				{
					int num4 = sprἚ.ᜂ.ᜀ.ᜂ;
					int num5 = num6;
					int num7 = Math.Min(num4 * sprἈ.ᜂ * 4, A_0.Length - num5);
					num8 = Marshal.SizeOf(typeof(sprỡ));
					region = new Region(Rectangle.Empty);
					num9 = 0;
					num2 = 6;
					continue;
				}
				case 10:
					if (true)
					{
					}
					break;
				case 11:
					return;
				case 12:
					goto IL_019C;
				case 13:
					num2 = 4;
					continue;
				case 14:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0279;
					default:
						goto IL_00AA;
					}
					break;
				case 15:
				{
					COMBINE_RGN combine_RGN;
					if (combine_RGN != COMBINE_RGN.RGN_COPY)
					{
						num2 = 3;
						continue;
					}
					num2 = 19;
					continue;
				}
				case 16:
				{
					int num7;
					if (num9 >= num7)
					{
						num2 = 7;
						continue;
					}
					int num5;
					RectangleF rectangleF = sprỡ.ᜁ(this.ᜀ(A_0, ref num5));
					COMBINE_RGN combine_RGN2 = (COMBINE_RGN)sprἚ.ᜁ;
					num2 = 8;
					continue;
				}
				case 17:
					goto IL_019C;
				case 18:
					goto IL_019C;
				case 19:
					num3 = 0;
					goto IL_01BE;
				case 20:
					goto IL_019C;
				}
				if (A_0 == null)
				{
					num2 = 14;
					continue;
				}
				Type typeFromHandle = typeof(sprἚ);
				sprἚ = (sprἚ)this.ᜀ(A_1, typeFromHandle);
				num6 = Marshal.SizeOf(typeFromHandle);
				num2 = 1;
				continue;
				IL_00B5:
				num2 = 16;
				continue;
				IL_019C:
				num9 += num8;
				num2 = 0;
				continue;
				IL_01BE:
				int num10 = num3;
				CombineMode combineMode = (CombineMode)num10;
				base.ᜏ().ᜀ(region, combineMode);
				region.Dispose();
				num2 = 11;
				continue;
				IL_0279:
				num2 = 15;
			}
			IL_00AA:
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue98c\uee8e\ue590\uf292", num));
		}
		}
	}

	// Token: 0x0600289B RID: 10395 RVA: 0x001F3738 File Offset: 0x001F2738
	private void \u1719(IntPtr A_0)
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
		Type typeFromHandle = typeof(sprỂ);
		sprỂ sprỂ = (sprỂ)this.ᜀ(A_0, typeFromHandle);
		sprᱚ.SetBkMode(this.ᜈ().ᜏ(), sprỂ.ᜀ);
	}

	// Token: 0x0600289C RID: 10396 RVA: 0x001F37A4 File Offset: 0x001F27A4
	private void \u1718(IntPtr A_0)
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
		Type typeFromHandle = typeof(sprỂ);
		TA_TEXT_ALIGN ta_TEXT_ALIGN = (TA_TEXT_ALIGN)((sprỂ)this.ᜀ(A_0, typeFromHandle)).ᜀ;
		this.ᜈ().ᜀ(ta_TEXT_ALIGN);
	}

	// Token: 0x0600289D RID: 10397 RVA: 0x001F380C File Offset: 0x001F280C
	private void \u1717(IntPtr A_0)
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
		Type typeFromHandle = typeof(spr\u1FC1);
		Color color = ColorTranslator.FromWin32(((spr\u1FC1)this.ᜀ(A_0, typeFromHandle)).ᜀ);
		this.ᜈ().ᜁ(color);
	}

	// Token: 0x0600289E RID: 10398 RVA: 0x001F387C File Offset: 0x001F287C
	private void \u1716(IntPtr A_0)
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
		Type typeFromHandle = typeof(spr\u1FC1);
		Color color = ColorTranslator.FromWin32(((spr\u1FC1)this.ᜀ(A_0, typeFromHandle)).ᜀ);
		this.ᜈ().ᜀ(color);
	}

	// Token: 0x0600289F RID: 10399 RVA: 0x001F38EC File Offset: 0x001F28EC
	private void \u1715(IntPtr A_0)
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
		Type typeFromHandle = typeof(spr\u23D9);
		spr\u23D9 spr_u23D = (spr\u23D9)this.ᜀ(A_0, typeFromHandle);
		this.ᜃ();
		bool flag = sprᱚ.SetWorldTransform(this.ᜈ().ᜏ(), ref spr_u23D.ᜀ);
		sprἈ.ᜀ(flag);
	}

	// Token: 0x060028A0 RID: 10400 RVA: 0x001F3964 File Offset: 0x001F2964
	private void \u1714(IntPtr A_0)
	{
		switch (0)
		{
		default:
		{
			sprỤ sprỤ;
			Pen pen;
			for (;;)
			{
				Type typeFromHandle = typeof(sprỤ);
				sprỤ = (sprỤ)this.ᜀ(A_0, typeFromHandle);
				int num = sprỤ.ᜁ.ᜂ;
				Color color = ColorTranslator.FromWin32(num);
				pen = new Pen(color);
				Point point = sprᣪ.ᜁ(sprỤ.ᜁ.ᜁ);
				int num2 = 1;
				for (;;)
				{
					if (true)
					{
					}
					PS_PEN_STYLE ps_PEN_STYLE;
					switch (num2)
					{
					case 0:
						goto IL_00AD;
					case 1:
						if (point.IsEmpty)
						{
							num2 = 3;
							continue;
						}
						pen.Width = this.ᜄ((float)point.X);
						num2 = 0;
						continue;
					case 2:
						if (ps_PEN_STYLE == PS_PEN_STYLE.PS_INSIDEFRAME)
						{
							goto IL_015E;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_011C;
						default:
							if (false)
							{
							}
							num2 = 6;
							continue;
						}
						break;
					case 3:
						goto IL_011C;
					case 4:
						goto IL_015C;
					case 5:
						goto IL_00AD;
					case 6:
					{
						DashStyle dashStyle = (DashStyle)sprỤ.ᜁ.ᜀ;
						pen.DashStyle = dashStyle;
						num2 = 4;
						continue;
					}
					}
					break;
					IL_00AD:
					ps_PEN_STYLE = (PS_PEN_STYLE)sprỤ.ᜁ.ᜀ;
					num2 = 2;
					continue;
					IL_011C:
					pen.Width = 1f;
					num2 = 5;
				}
			}
			IL_015C:
			IL_015E:
			int num3 = sprỤ.ᜀ;
			this.ᜈ().ᜇ().ᜀ(pen, num3);
			return;
		}
		}
	}

	// Token: 0x060028A1 RID: 10401 RVA: 0x001F3AEC File Offset: 0x001F2AEC
	private void \u1713(IntPtr A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u23CC spr_u23CC;
			int num;
			for (;;)
			{
				Type typeFromHandle = typeof(spr\u23CC);
				spr_u23CC = (spr\u23CC)this.ᜀ(A_0, typeFromHandle);
				num = spr_u23CC.ᜁ;
				RectangleF rectangleF = RectangleF.Empty;
				rectangleF.X = (float)(spr_u23CC.ᜀ.ᜀ - num);
				rectangleF.Y = (float)(spr_u23CC.ᜀ.ᜁ - num);
				rectangleF.Width = (float)(2 * num);
				rectangleF.Height = (float)(2 * num);
				PointF pointF = this.ᜈ().ᜃ();
				bool flag = sprᱚ.AngleArc(this.ᜈ().ᜏ(), spr_u23CC.ᜀ.ᜀ, spr_u23CC.ᜀ.ᜁ, spr_u23CC.ᜁ, spr_u23CC.ᜂ, spr_u23CC.ᜂ);
				sprἈ.ᜀ(flag);
				PointF pointF2 = this.ᜈ().ᜃ();
				float num2 = -spr_u23CC.ᜂ;
				float num3 = -spr_u23CC.ᜃ;
				rectangleF = this.ᜁ(rectangleF);
				pointF = this.ᜁ(pointF);
				pointF2 = this.ᜁ(pointF2);
				int num4 = 1;
				for (;;)
				{
					switch (num4)
					{
					case 0:
					{
						PointF[] array = new PointF[] { pointF, pointF2 };
						base.ᜏ().ᜀ(this.ᜈ().ᜂ(), array);
						base.ᜏ().ᜁ(this.ᜈ().ᜂ(), rectangleF, num2, num3);
						num4 = 2;
						continue;
					}
					case 1:
						if (this.ᜈ().ᜑ())
						{
							num4 = 5;
							continue;
						}
						num4 = 4;
						continue;
					case 2:
						goto IL_01BE;
					case 3:
						goto IL_0250;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0150;
						default:
							if (false)
							{
							}
							if (this.ᜈ().ᜂ() != null)
							{
								if (true)
								{
								}
								num4 = 0;
								continue;
							}
							goto IL_0252;
						}
						break;
					case 5:
						goto IL_0150;
					}
					break;
					IL_0150:
					this.ᜈ().ᜎ().AddLine(pointF, pointF2);
					this.ᜈ().ᜎ().AddArc(rectangleF, num2, num3);
					num4 = 3;
				}
			}
			IL_01BE:
			IL_0250:
			IL_0252:
			sprᱚ.AngleArc(this.ᜈ().ᜏ(), spr_u23CC.ᜀ.ᜀ, spr_u23CC.ᜀ.ᜁ, num, spr_u23CC.ᜂ, spr_u23CC.ᜃ);
			return;
		}
		}
	}

	// Token: 0x060028A2 RID: 10402 RVA: 0x001F3D84 File Offset: 0x001F2D84
	private void \u1712(IntPtr A_0)
	{
		RectangleF rectangleF;
		for (;;)
		{
			Type typeFromHandle = typeof(sprᰈ);
			rectangleF = this.ᜁ(sprỡ.ᜁ(((sprᰈ)this.ᜀ(A_0, typeFromHandle)).ᜀ));
			int num = 6;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0074;
				case 1:
					goto IL_0080;
				case 2:
					if (this.ᜈ().ᜅ() != null)
					{
						num = 7;
						continue;
					}
					goto IL_0080;
				case 3:
					if (this.ᜈ().ᜂ() != null)
					{
						num = 5;
						continue;
					}
					return;
				case 4:
					return;
				case 5:
					if (true)
					{
					}
					base.ᜏ().ᜀ(this.ᜈ().ᜂ(), rectangleF);
					goto IL_0119;
				case 6:
					if (this.ᜈ().ᜑ())
					{
						num = 0;
						continue;
					}
					num = 2;
					continue;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0119;
					default:
						if (false)
						{
						}
						base.ᜏ().ᜀ(this.ᜈ().ᜅ(), rectangleF);
						num = 1;
						continue;
					}
					break;
				}
				break;
				IL_0080:
				num = 3;
				continue;
				IL_0119:
				num = 4;
			}
		}
		IL_0074:
		this.ᜈ().ᜎ().AddEllipse(rectangleF);
	}

	// Token: 0x060028A3 RID: 10403 RVA: 0x001F3EE4 File Offset: 0x001F2EE4
	private void ᜑ(IntPtr A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			RectangleF rectangleF;
			for (;;)
			{
				IL_003F:
				Type typeFromHandle = typeof(sprᰈ);
				rectangleF = this.ᜁ(sprỡ.ᜁ(((sprᰈ)this.ᜀ(A_0, typeFromHandle)).ᜀ));
				RectangleF[] array = new RectangleF[] { rectangleF };
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00A9;
					case 1:
						if (this.ᜈ().ᜂ() != null)
						{
							num = 5;
							continue;
						}
						goto IL_0168;
					case 2:
						goto IL_0139;
					case 3:
						if (this.ᜈ().ᜑ())
						{
							num = 0;
							continue;
						}
						num = 7;
						continue;
					case 4:
						goto IL_00AB;
					case 5:
						base.ᜏ().ᜀ(this.ᜈ().ᜂ(), array);
						num = 2;
						continue;
					case 6:
						base.ᜏ().ᜀ(this.ᜈ().ᜅ(), array);
						num = 4;
						continue;
					case 7:
						if (this.ᜈ().ᜅ() != null)
						{
							num = 6;
							continue;
						}
						goto IL_00AB;
					}
					goto IL_003F;
					IL_00AB:
					num = 1;
				}
				IL_0168:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_017E;
				}
				IL_0139:
				goto IL_0168;
			}
			IL_00A9:
			this.ᜈ().ᜎ().AddRectangle(rectangleF);
			return;
			IL_017E:
			if (false)
			{
			}
			return;
		}
		}
	}

	// Token: 0x060028A4 RID: 10404 RVA: 0x001F4078 File Offset: 0x001F3078
	private void ᜐ(IntPtr A_0)
	{
		switch (0)
		{
		default:
		{
			GraphicsPath graphicsPath;
			for (;;)
			{
				Type typeFromHandle = typeof(spr\u250F);
				spr\u250F spr_u250F = (spr\u250F)this.ᜀ(A_0, typeFromHandle);
				float num = (float)spr_u250F.ᜁ.ᜀ / 2f;
				float num2 = (float)spr_u250F.ᜁ.ᜁ / 2f;
				RectangleF rectangleF = sprỡ.ᜁ(spr_u250F.ᜀ);
				graphicsPath = new GraphicsPath();
				num = this.ᜄ(num);
				num2 = this.ᜃ(num2);
				rectangleF = this.ᜁ(rectangleF);
				float num3 = rectangleF.X;
				float num4 = rectangleF.Bottom - num2;
				float num5 = num3;
				float num6 = rectangleF.Y + num2;
				graphicsPath.AddLine(num3, num4, num5, num6);
				float num7 = 180f;
				float num8 = 90f;
				RectangleF empty = RectangleF.Empty;
				empty.Location = rectangleF.Location;
				empty.Width = this.ᜄ((float)spr_u250F.ᜁ.ᜀ);
				empty.Height = this.ᜃ((float)spr_u250F.ᜁ.ᜁ);
				graphicsPath.AddArc(empty, num7, num8);
				num3 = rectangleF.X + num;
				num4 = rectangleF.Y;
				num5 = rectangleF.Right - num;
				num6 = num4;
				graphicsPath.AddLine(num3, num4, num5, num6);
				num7 = -90f;
				num8 = 90f;
				empty.X = rectangleF.Right - empty.Width;
				empty.Y = rectangleF.Y;
				graphicsPath.AddArc(empty, num7, num8);
				num3 = rectangleF.Right;
				num4 = rectangleF.Y + num2;
				num5 = num3;
				num6 = rectangleF.Bottom - num2;
				graphicsPath.AddLine(num3, num4, num5, num6);
				num7 = 0f;
				num8 = 90f;
				empty.X = rectangleF.Right - empty.Width;
				empty.Y = rectangleF.Bottom - empty.Height;
				graphicsPath.AddArc(empty, num7, num8);
				num3 = rectangleF.Right - num;
				num4 = rectangleF.Bottom;
				num5 = rectangleF.X + num;
				num6 = num4;
				graphicsPath.AddLine(num3, num4, num5, num6);
				num7 = 90f;
				num8 = 90f;
				empty.X = rectangleF.X;
				empty.Y = rectangleF.Bottom - empty.Height;
				graphicsPath.AddArc(empty, num7, num8);
				int num9;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_02D4:
					num9 = 8;
					break;
				default:
					if (false)
					{
					}
					num9 = 7;
					break;
				}
				for (;;)
				{
					switch (num9)
					{
					case 0:
						goto IL_037F;
					case 1:
						goto IL_02E2;
					case 2:
						goto IL_0351;
					case 3:
						if (this.ᜈ().ᜅ() != null)
						{
							num9 = 4;
							continue;
						}
						goto IL_02E2;
					case 4:
						base.ᜏ().ᜀ(this.ᜈ().ᜅ(), graphicsPath);
						num9 = 1;
						continue;
					case 5:
						if (this.ᜈ().ᜂ() != null)
						{
							num9 = 6;
							continue;
						}
						goto IL_03AE;
					case 6:
						base.ᜏ().ᜀ(this.ᜈ().ᜂ(), graphicsPath);
						if (true)
						{
						}
						num9 = 0;
						continue;
					case 7:
						if (this.ᜈ().ᜑ())
						{
							goto IL_02D4;
						}
						num9 = 3;
						continue;
					case 8:
						this.ᜈ().ᜎ().AddPath(graphicsPath, false);
						num9 = 2;
						continue;
					}
					break;
					IL_02E2:
					num9 = 5;
				}
			}
			IL_0351:
			IL_037F:
			IL_03AE:
			graphicsPath.Dispose();
			return;
		}
		}
	}

	// Token: 0x060028A5 RID: 10405 RVA: 0x001F4444 File Offset: 0x001F3444
	private void ᜏ(IntPtr A_0)
	{
		switch (0)
		{
		default:
		{
			GraphicsPath graphicsPath;
			for (;;)
			{
				Type typeFromHandle = typeof(spr\u1B4D);
				spr\u1B4D spr_u1B4D = (spr\u1B4D)this.ᜀ(A_0, typeFromHandle);
				RectangleF rectangleF = this.ᜁ(sprỡ.ᜁ(spr_u1B4D.ᜀ));
				float num = (rectangleF.Left + rectangleF.Right) / 2f;
				float num2 = (rectangleF.Top + rectangleF.Bottom) / 2f;
				PointF pointF = this.ᜁ(sprᣪ.ᜀ(spr_u1B4D.ᜁ));
				PointF pointF2 = this.ᜁ(sprᣪ.ᜀ(spr_u1B4D.ᜂ));
				float num3 = this.ᜀ(num, num2, pointF.X, pointF.Y);
				float num4 = this.ᜀ(num, num2, pointF2.X, pointF2.Y);
				num4 -= num3;
				int num5 = 9;
				for (;;)
				{
					float num6;
					switch (num5)
					{
					case 0:
						num6 = num4;
						goto IL_0221;
					case 1:
						this.ᜈ().ᜎ().AddPath(graphicsPath, false);
						num5 = 3;
						continue;
					case 2:
						if (this.ᜈ().ᜅ() != null)
						{
							num5 = 7;
							continue;
						}
						goto IL_01CC;
					case 3:
						goto IL_021F;
					case 4:
						if (this.ᜈ().ᜑ())
						{
							num5 = 1;
							continue;
						}
						num5 = 2;
						continue;
					case 5:
						goto IL_01CC;
					case 6:
						if (this.ᜈ().ᜂ() != null)
						{
							num5 = 10;
							continue;
						}
						goto IL_028E;
					case 7:
						base.ᜏ().ᜀ(this.ᜈ().ᜅ(), graphicsPath);
						goto IL_0145;
					case 8:
						num6 = num4 - 360f;
						goto IL_0221;
					case 9:
						if (num4 >= 0f)
						{
							num5 = 12;
							continue;
						}
						num5 = 0;
						continue;
					case 10:
						base.ᜏ().ᜀ(this.ᜈ().ᜂ(), graphicsPath);
						num5 = 11;
						continue;
					case 11:
						goto IL_01B1;
					case 12:
						num5 = 8;
						continue;
					}
					break;
					IL_0145:
					num5 = 5;
					continue;
					IL_0221:
					num4 = num6;
					graphicsPath = new GraphicsPath();
					graphicsPath.AddArc(rectangleF, num3, num4);
					graphicsPath.CloseFigure();
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0145;
					default:
						if (false)
						{
						}
						num5 = 4;
						continue;
					}
					IL_01CC:
					num5 = 6;
				}
			}
			IL_01B1:
			IL_021F:
			IL_028E:
			graphicsPath.Dispose();
			return;
		}
		}
	}

	// Token: 0x060028A6 RID: 10406 RVA: 0x001F46E8 File Offset: 0x001F36E8
	private void ᜎ(IntPtr A_0)
	{
		switch (0)
		{
		default:
		{
			Rectangle rectangle;
			float num;
			float num2;
			int num3;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0155:
				base.ᜏ().ᜀ(this.ᜈ().ᜅ(), (float)rectangle.X, (float)rectangle.Y, (float)rectangle.Width, (float)rectangle.Height, num, num2);
				num3 = 8;
				break;
			default:
				if (false)
				{
				}
				goto IL_0063;
			}
			for (;;)
			{
				IL_002C:
				float num4;
				switch (num3)
				{
				case 0:
					if (this.ᜈ().ᜑ())
					{
						num3 = 6;
						continue;
					}
					num3 = 4;
					continue;
				case 1:
					num3 = 10;
					continue;
				case 2:
					if (num2 >= 0f)
					{
						if (true)
						{
						}
						num3 = 1;
						continue;
					}
					num3 = 3;
					continue;
				case 3:
					num4 = num2;
					goto IL_0268;
				case 4:
					if (this.ᜈ().ᜅ() != null)
					{
						num3 = 5;
						continue;
					}
					goto IL_0221;
				case 5:
					goto IL_01C5;
				case 6:
					goto IL_0292;
				case 7:
					if (this.ᜈ().ᜂ() != null)
					{
						num3 = 9;
						continue;
					}
					return;
				case 8:
					goto IL_0221;
				case 9:
					base.ᜏ().ᜀ(this.ᜈ().ᜂ(), rectangle, num, num2);
					num3 = 11;
					continue;
				case 10:
					num4 = num2 - 360f;
					goto IL_0268;
				case 11:
					goto IL_0206;
				}
				goto IL_0063;
				IL_0221:
				num3 = 7;
				continue;
				IL_0268:
				num2 = num4;
				num3 = 0;
			}
			IL_01C5:
			goto IL_0155;
			IL_0206:
			return;
			IL_0292:
			this.ᜈ().ᜎ().AddPie(rectangle, num, num2);
			return;
			IL_0063:
			Type typeFromHandle = typeof(spr\u1B4D);
			spr\u1B4D spr_u1B4D = (spr\u1B4D)this.ᜀ(A_0, typeFromHandle);
			rectangle = Rectangle.Truncate(this.ᜁ(sprỡ.ᜁ(spr_u1B4D.ᜀ)));
			float num5 = (float)(rectangle.Left + rectangle.Right) / 2f;
			float num6 = (float)(rectangle.Top + rectangle.Bottom) / 2f;
			PointF pointF = this.ᜁ(sprᣪ.ᜀ(spr_u1B4D.ᜁ));
			PointF pointF2 = this.ᜁ(sprᣪ.ᜀ(spr_u1B4D.ᜂ));
			num = this.ᜀ(num5, num6, pointF.X, pointF.Y);
			num2 = this.ᜀ(num5, num6, pointF2.X, pointF2.Y);
			num2 -= num;
			num3 = 2;
			goto IL_002C;
		}
		}
	}

	// Token: 0x060028A7 RID: 10407 RVA: 0x001F498C File Offset: 0x001F398C
	private new void ᜁ(IntPtr A_0, bool A_1)
	{
		switch (0)
		{
		default:
		{
			spr\u1B4D spr_u1B4D;
			Point point;
			Point point2;
			for (;;)
			{
				Type typeFromHandle = typeof(spr\u1B4D);
				spr_u1B4D = (spr\u1B4D)this.ᜀ(A_0, typeFromHandle);
				RectangleF rectangleF = this.ᜁ(sprỡ.ᜁ(spr_u1B4D.ᜀ));
				float num = (rectangleF.Left + rectangleF.Right) / 2f;
				float num2 = (rectangleF.Top + rectangleF.Bottom) / 2f;
				PointF pointF = this.ᜁ(sprᣪ.ᜀ(spr_u1B4D.ᜁ));
				PointF pointF2 = this.ᜁ(sprᣪ.ᜀ(spr_u1B4D.ᜂ));
				float num3 = this.ᜀ(num, num2, pointF.X, pointF.Y);
				float num4 = this.ᜀ(num, num2, pointF2.X, pointF2.Y);
				num4 -= num3;
				int num5 = 9;
				for (;;)
				{
					PointF pointF3;
					PointF pointF4;
					float num6;
					switch (num5)
					{
					case 0:
					{
						PointF[] array = new PointF[] { pointF3, pointF4 };
						base.ᜏ().ᜀ(this.ᜈ().ᜂ(), array);
						num5 = 19;
						continue;
					}
					case 1:
						num6 = num4;
						goto IL_0263;
					case 2:
						num6 = num4 - 360f;
						goto IL_0263;
					case 3:
						this.ᜈ().ᜎ().AddLine(pointF3, pointF4);
						num5 = 8;
						continue;
					case 4:
						if (A_1)
						{
							num5 = 0;
							continue;
						}
						goto IL_01B5;
					case 5:
						if (A_1)
						{
							num5 = 3;
							continue;
						}
						goto IL_030C;
					case 6:
						goto IL_0227;
					case 7:
						num5 = 4;
						continue;
					case 8:
						goto IL_030C;
					case 9:
						if (num4 >= 0f)
						{
							num5 = 18;
							continue;
						}
						num5 = 1;
						continue;
					case 10:
						if (A_1)
						{
							goto IL_028D;
						}
						goto IL_018B;
					case 11:
						if (this.ᜈ().ᜂ() != null)
						{
							num5 = 7;
							continue;
						}
						goto IL_0227;
					case 12:
						if (A_1)
						{
							num5 = 14;
							continue;
						}
						goto IL_0420;
					case 13:
						num5 = 5;
						continue;
					case 14:
						goto IL_0261;
					case 15:
						pointF3 = this.ᜁ(this.ᜈ().ᜃ());
						pointF4 = this.ᜀ(sprỡ.ᜂ(spr_u1B4D.ᜀ), sprᣪ.ᜁ(spr_u1B4D.ᜁ));
						pointF4 = this.ᜁ(pointF4);
						num5 = 20;
						continue;
					case 16:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_028D;
						default:
							if (false)
							{
							}
							goto IL_0227;
						}
						break;
					case 17:
						if (this.ᜈ().ᜑ())
						{
							num5 = 13;
							continue;
						}
						num5 = 11;
						continue;
					case 18:
						num5 = 2;
						continue;
					case 19:
						goto IL_01B5;
					case 20:
						goto IL_018B;
					}
					break;
					IL_018B:
					num5 = 17;
					continue;
					IL_01B5:
					base.ᜏ().ᜁ(this.ᜈ().ᜂ(), rectangleF, num3, num4);
					num5 = 16;
					continue;
					IL_0227:
					point = sprᣪ.ᜁ(spr_u1B4D.ᜁ);
					point2 = sprᣪ.ᜁ(spr_u1B4D.ᜂ);
					num5 = 12;
					continue;
					IL_0263:
					num4 = num6;
					pointF3 = PointF.Empty;
					pointF4 = PointF.Empty;
					if (true)
					{
					}
					num5 = 10;
					continue;
					IL_028D:
					num5 = 15;
					continue;
					IL_030C:
					this.ᜈ().ᜎ().AddArc(rectangleF, num3, num4);
					num5 = 6;
				}
			}
			IL_0261:
			sprᱚ.ArcTo(this.ᜈ().ᜏ(), spr_u1B4D.ᜀ.ᜀ, spr_u1B4D.ᜀ.ᜁ, spr_u1B4D.ᜀ.ᜂ, spr_u1B4D.ᜀ.ᜃ, point.X, point.Y, point2.X, point2.Y);
			return;
			IL_0420:
			sprᱚ.Arc(this.ᜈ().ᜏ(), spr_u1B4D.ᜀ.ᜀ, spr_u1B4D.ᜀ.ᜁ, spr_u1B4D.ᜀ.ᜂ, spr_u1B4D.ᜀ.ᜃ, point.X, point.Y, point2.X, point2.Y);
			return;
		}
		}
	}

	// Token: 0x060028A8 RID: 10408 RVA: 0x001F4E18 File Offset: 0x001F3E18
	private void ᜍ(IntPtr A_0)
	{
		for (;;)
		{
			IL_0000:
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 2:
					this.ᜈ().ᜎ().CloseFigure();
					sprᱚ.CloseFigure(this.ᜈ().ᜏ());
					if (true)
					{
					}
					num = 0;
					continue;
				}
				if (!this.ᜈ().ᜑ())
				{
					return;
				}
				num = 2;
			}
		}
	}

	// Token: 0x060028A9 RID: 10409 RVA: 0x001F4EB4 File Offset: 0x001F3EB4
	private void ᜌ(IntPtr A_0)
	{
		if (true)
		{
		}
		for (;;)
		{
			Type typeFromHandle = typeof(sprᬓ);
			sprᬓ sprᬓ = (sprᬓ)this.ᜀ(A_0, typeFromHandle);
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_004D;
				case 1:
					goto IL_00B1;
				case 2:
					this.ᜈ().ᜎ().FillMode = this.ᜈ().ᜄ();
					base.ᜏ().ᜀ(this.ᜈ().ᜅ(), this.ᜈ().ᜎ());
					num = 1;
					continue;
				case 3:
					if (!this.ᜈ().ᜑ())
					{
						num = 6;
						continue;
					}
					goto IL_013C;
				case 4:
					num = 3;
					continue;
				case 5:
					if (this.ᜈ().ᜅ() == null)
					{
						goto IL_013C;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004D;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 6:
					this.ᜈ().ᜎ().CloseAllFigures();
					num = 5;
					continue;
				}
				break;
				IL_004D:
				if (this.ᜈ().ᜎ() == null)
				{
					goto IL_013C;
				}
				num = 4;
			}
		}
		IL_00B1:
		IL_013C:
		sprᱚ.FillPath(this.ᜈ().ᜏ());
		this.ᜈ().ᜀ(null);
	}

	// Token: 0x060028AA RID: 10410 RVA: 0x001F501C File Offset: 0x001F401C
	private void ᜋ(IntPtr A_0)
	{
		for (;;)
		{
			if (true)
			{
			}
			Type typeFromHandle = typeof(sprᬓ);
			sprᬓ sprᬓ = (sprᬓ)this.ᜀ(A_0, typeFromHandle);
			int num = 8;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜈ().ᜎ().CloseAllFigures();
					this.ᜈ().ᜎ().FillMode = this.ᜈ().ᜄ();
					num = 9;
					continue;
				case 1:
					goto IL_017F;
				case 2:
					base.ᜏ().ᜀ(this.ᜈ().ᜂ(), this.ᜈ().ᜎ());
					num = 1;
					continue;
				case 3:
					if (this.ᜈ().ᜂ() != null)
					{
						num = 2;
						continue;
					}
					goto IL_017F;
				case 4:
					num = 7;
					continue;
				case 5:
					goto IL_007D;
				case 6:
					base.ᜏ().ᜀ(this.ᜈ().ᜅ(), this.ᜈ().ᜎ());
					goto IL_00C6;
				case 7:
					if (!this.ᜈ().ᜑ())
					{
						num = 0;
						continue;
					}
					goto IL_017F;
				case 8:
					if (this.ᜈ().ᜎ() != null)
					{
						num = 4;
						continue;
					}
					goto IL_017F;
				case 9:
					if (this.ᜈ().ᜅ() != null)
					{
						num = 6;
						continue;
					}
					goto IL_007D;
				}
				break;
				IL_007D:
				num = 3;
				continue;
				IL_00C6:
				num = 5;
				continue;
				IL_017F:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00C6;
				default:
					goto IL_0195;
				}
			}
		}
		IL_0195:
		if (false)
		{
		}
		sprᱚ.StrokeAndFillPath(this.ᜈ().ᜏ());
		this.ᜈ().ᜀ(null);
	}

	// Token: 0x060028AB RID: 10411 RVA: 0x001F51E4 File Offset: 0x001F41E4
	private void ᜊ(IntPtr A_0)
	{
		for (;;)
		{
			Type typeFromHandle = typeof(sprᬓ);
			sprᬓ sprᬓ = (sprᬓ)this.ᜀ(A_0, typeFromHandle);
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (sprᬓ.ᜀ.ᜃ >= 0)
					{
						num = 7;
						continue;
					}
					goto IL_0140;
				case 1:
					if (this.ᜈ().ᜎ() != null)
					{
						num = 6;
						continue;
					}
					goto IL_0140;
				case 2:
					if (this.ᜈ().ᜂ() != null)
					{
						num = 5;
						continue;
					}
					goto IL_0140;
				case 3:
					goto IL_013E;
				case 4:
					if (!this.ᜈ().ᜑ())
					{
						num = 8;
						continue;
					}
					goto IL_0140;
				case 5:
					num = 0;
					continue;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0140;
					default:
						if (false)
						{
						}
						num = 4;
						continue;
					}
					break;
				case 7:
					this.ᜈ().ᜎ().FillMode = this.ᜈ().ᜄ();
					base.ᜏ().ᜀ(this.ᜈ().ᜂ(), this.ᜈ().ᜎ());
					num = 3;
					continue;
				case 8:
					num = 2;
					continue;
				}
				break;
			}
		}
		IL_013E:
		IL_0140:
		if (true)
		{
		}
		sprᱚ.StrokePath(this.ᜈ().ᜏ());
		this.ᜈ().ᜀ(null);
	}

	// Token: 0x060028AC RID: 10412 RVA: 0x001F5360 File Offset: 0x001F4360
	private void ᜉ(IntPtr A_0)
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
		Type type = typeof(sprព);
		sprព sprព = (sprព)this.ᜀ(A_0, type);
		int num = sprព.ᜇ;
		num -= 2 * sprἈ.ᜂ;
		IntPtr intPtr = new IntPtr(A_0.ToInt64() + (long)num);
		type = typeof(sprᢄ);
		sprᢄ sprᢄ = (sprᢄ)this.ᜀ(intPtr, type);
		int ᜉ = sprព.ᜉ;
		uint ᜊ = sprព.ᜊ;
		Rectangle rectangle = new Rectangle(sprព.ᜃ, sprព.ᜄ, sprព.ᜅ, sprព.ᜆ);
		Rectangle rectangle2 = new Rectangle(sprព.ᜁ, sprព.ᜂ, sprព.ᜍ, sprព.ᜎ);
		rectangle2 = Rectangle.Truncate(this.ᜁ(rectangle2));
		rectangle = Rectangle.Truncate(this.ᜁ(rectangle));
		this.ᜀ(ᜉ, ᜊ, A_0, intPtr, rectangle2, rectangle, (RASTER_CODE)sprព.ᜌ, sprព.ᜋ);
	}

	// Token: 0x060028AD RID: 10413 RVA: 0x001F5498 File Offset: 0x001F4498
	private void ᜈ(IntPtr A_0)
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
		Type type = typeof(sprដ);
		sprដ sprដ = (sprដ)this.ᜀ(A_0, type);
		int num = sprដ.ᜋ;
		num -= 2 * sprἈ.ᜂ;
		IntPtr intPtr = new IntPtr(A_0.ToInt64() + (long)num);
		type = typeof(sprᢄ);
		sprᢄ sprᢄ = (sprᢄ)this.ᜀ(intPtr, type);
		int ᜍ = sprដ.ᜍ;
		uint ᜎ = sprដ.ᜎ;
		Rectangle rectangle = new Rectangle(sprដ.ᜆ, sprដ.ᜇ, sprដ.ᜃ, sprដ.ᜄ);
		Rectangle rectangle2 = new Rectangle(sprដ.ᜁ, sprដ.ᜂ, sprដ.ᜃ, sprដ.ᜄ);
		rectangle2 = Rectangle.Truncate(this.ᜁ(rectangle2));
		rectangle = Rectangle.Truncate(this.ᜁ(rectangle));
		this.ᜀ(ᜍ, ᜎ, A_0, intPtr, rectangle2, rectangle, sprដ.ᜅ, sprដ.ᜊ);
	}

	// Token: 0x060028AE RID: 10414 RVA: 0x001F55D0 File Offset: 0x001F45D0
	private void ᜇ(IntPtr A_0)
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
		Type type = typeof(sprᥣ);
		sprᥣ sprᥣ = (sprᥣ)this.ᜀ(A_0, type);
		int num = sprᥣ.ᜋ;
		num -= 2 * sprἈ.ᜂ;
		IntPtr intPtr = new IntPtr(A_0.ToInt64() + (long)num);
		type = typeof(sprᢄ);
		sprᢄ sprᢄ = (sprᢄ)this.ᜀ(intPtr, type);
		int ᜍ = sprᥣ.ᜍ;
		uint ᜎ = sprᥣ.ᜎ;
		Rectangle rectangle = new Rectangle(sprᥣ.ᜆ, sprᥣ.ᜇ, sprᥣ.ᜏ, sprᥣ.ᜐ);
		Rectangle rectangle2 = new Rectangle(sprᥣ.ᜁ, sprᥣ.ᜂ, sprᥣ.ᜃ, sprᥣ.ᜄ);
		rectangle2 = Rectangle.Truncate(this.ᜁ(rectangle2));
		rectangle = Rectangle.Truncate(this.ᜁ(rectangle));
		this.ᜀ(ᜍ, ᜎ, A_0, intPtr, rectangle2, rectangle, sprᥣ.ᜅ, sprᥣ.ᜊ);
	}

	// Token: 0x060028AF RID: 10415 RVA: 0x001F5708 File Offset: 0x001F4708
	private void ᜆ(IntPtr A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				Type type = typeof(spr\u2610);
				spr\u2610 spr_u = (spr\u2610)this.ᜀ(A_0, type);
				int num = spr_u.ᜋ;
				num -= 2 * sprἈ.ᜂ;
				IntPtr intPtr = new IntPtr(A_0.ToInt64() + (long)num);
				int num2 = spr_u.ᜍ;
				uint num3 = spr_u.ᜎ;
				Bitmap bitmap = null;
				int num4 = 12;
				for (;;)
				{
					Bitmap bitmap2;
					Rectangle rectangle;
					switch (num4)
					{
					case 0:
						bitmap = this.ᜁ(num2, num3, A_0, intPtr, spr_u.ᜊ);
						num4 = 11;
						continue;
					case 1:
						if (bitmap2 != null)
						{
							num4 = 16;
							continue;
						}
						return;
					case 2:
						if (num3 > 0U)
						{
							num4 = 8;
							continue;
						}
						goto IL_00F9;
					case 3:
						if (rectangle.Height > 0)
						{
							num4 = 14;
							continue;
						}
						goto IL_00D5;
					case 4:
						return;
					case 5:
						goto IL_01F6;
					case 6:
						goto IL_00D5;
					case 7:
						goto IL_00F9;
					case 8:
						bitmap2 = this.ᜁ(num2, num3, A_0, intPtr, 1);
						num4 = 7;
						continue;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01F6;
						default:
							if (false)
							{
							}
							if (num3 > 0U)
							{
								num4 = 0;
								continue;
							}
							goto IL_0311;
						}
						break;
					case 10:
						num4 = 9;
						continue;
					case 11:
						goto IL_0311;
					case 12:
						if (num2 > 0)
						{
							num4 = 10;
							continue;
						}
						goto IL_0311;
					case 13:
						if (num2 > 0)
						{
							num4 = 15;
							continue;
						}
						goto IL_00F9;
					case 14:
					{
						sprᠳ sprᠳ = new sprᠳ((float)rectangle.Location.Y, (float)rectangle.Height);
						this.ᜆ().ᜂ(sprᠳ);
						num4 = 6;
						continue;
					}
					case 15:
						num4 = 2;
						continue;
					case 16:
						bitmap2.Dispose();
						num4 = 4;
						continue;
					case 17:
						if (bitmap != null)
						{
							num4 = 5;
							continue;
						}
						return;
					}
					break;
					IL_00D5:
					num4 = 17;
					continue;
					IL_00F9:
					rectangle = new Rectangle(spr_u.ᜁ, spr_u.ᜂ, spr_u.ᜃ, spr_u.ᜄ);
					Rectangle rectangle2 = new Rectangle(spr_u.ᜆ, spr_u.ᜇ, spr_u.ᜃ, spr_u.ᜄ);
					Rectangle rectangle3 = new Rectangle(spr_u.ᜏ, spr_u.ᜐ, spr_u.ᜃ, spr_u.ᜄ);
					rectangle = Rectangle.Truncate(this.ᜁ(rectangle));
					rectangle2 = Rectangle.Truncate(this.ᜁ(rectangle2));
					rectangle3 = Rectangle.Truncate(this.ᜁ(rectangle3));
					if (true)
					{
					}
					num4 = 3;
					continue;
					IL_01F6:
					base.ᜏ().ᜀ(bitmap, this.ᜈ().ᜅ(), rectangle, rectangle2, (uint)spr_u.ᜅ);
					bitmap.Dispose();
					num4 = 1;
					continue;
					IL_0311:
					num = spr_u.\u1712;
					num -= 2 * sprἈ.ᜂ;
					intPtr = new IntPtr(A_0.ToInt64() + (long)num);
					type = typeof(sprᢄ);
					sprᢄ sprᢄ = (sprᢄ)this.ᜀ(intPtr, type);
					num2 = spr_u.\u1714;
					num3 = spr_u.\u1715;
					bitmap2 = null;
					IntPtr zero = IntPtr.Zero;
					num4 = 13;
				}
			}
			return;
		}
	}

	// Token: 0x060028B0 RID: 10416 RVA: 0x001F5AC4 File Offset: 0x001F4AC4
	private void ᜅ(IntPtr A_0)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			sprῡ sprῡ;
			Font font;
			for (;;)
			{
				Type typeFromHandle = typeof(sprῡ);
				sprῡ = (sprῡ)this.ᜀ(A_0, typeFromHandle);
				string text = this.ᜀ(sprῡ.ᜁ.ᜍ);
				float num2 = (float)sprῡ.ᜁ.ᜀ;
				num2 = this.ᜀ(num2);
				int num3 = 3;
				for (;;)
				{
					FontStyle fontStyle;
					switch (num3)
					{
					case 0:
						goto IL_01A1;
					case 1:
						return;
					case 2:
						goto IL_01E6;
					case 3:
						if (num2 <= 0f)
						{
							num3 = 1;
							continue;
						}
						goto IL_0168;
					case 4:
						fontStyle |= FontStyle.Italic;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_023B;
						default:
							if (false)
							{
							}
							num3 = 9;
							continue;
						}
						break;
					case 5:
						fontStyle |= FontStyle.Bold;
						num3 = 2;
						continue;
					case 6:
						goto IL_0204;
					case 7:
						try
						{
							font = new Font(text, num2, fontStyle);
							goto IL_025A;
						}
						catch (ArgumentException ex)
						{
							if (ex.Message == PdfNamedAction.b("첉\ue38b\ue08d\ue48f늑뎓\udb95\uf797\uf499\uf39b\uea9d\ud99f튡솣蚥\ueba7얩\udeab\uddad\ud9af쒱햳醵颷\udeb9펻\udbbd뎿\ue2c1\uaac3꧅볇\ueac9뿋믍ꃏꋑ믓ꓕ곗龎꿛ꫝ駟軡臣웥쿧룩觫觭藯黱闳蓵\udff7퓹", num))
							{
								font = new Font(text, num2, FontStyle.Italic);
							}
							goto IL_025A;
						}
						goto IL_0168;
					case 8:
						fontStyle |= FontStyle.Underline;
						num3 = 6;
						continue;
					case 9:
						goto IL_022F;
					case 10:
						if (sprῡ.ᜁ.ᜇ)
						{
							num3 = 13;
							continue;
						}
						goto IL_01A1;
					case 11:
						if (sprῡ.ᜁ.ᜅ)
						{
							if (true)
							{
							}
							num3 = 4;
							continue;
						}
						goto IL_022F;
					case 12:
						if (sprῡ.ᜁ.ᜄ > FW_FONT_WEIGHT.FW_SEMIBOLD)
						{
							num3 = 5;
							continue;
						}
						goto IL_01E6;
					case 13:
						fontStyle |= FontStyle.Strikeout;
						num3 = 0;
						continue;
					case 14:
						goto IL_023B;
					}
					break;
					IL_0168:
					fontStyle = FontStyle.Regular;
					num3 = 11;
					continue;
					IL_01A1:
					num3 = 12;
					continue;
					IL_01E6:
					font = null;
					num3 = 7;
					continue;
					IL_0204:
					num3 = 10;
					continue;
					IL_023B:
					if (sprῡ.ᜁ.ᜆ)
					{
						num3 = 8;
						continue;
					}
					goto IL_0204;
					IL_022F:
					num3 = 14;
				}
			}
			return;
			IL_025A:
			this.ᜅ = font;
			spr\u2298 spr_u = new spr\u2298(font, sprῡ.ᜁ);
			int num4 = sprῡ.ᜀ;
			this.ᜈ().ᜇ().ᜀ(spr_u, num4);
			return;
		}
		}
	}

	// Token: 0x060028B1 RID: 10417 RVA: 0x001F5D70 File Offset: 0x001F4D70
	private new void ᜀ(IntPtr A_0, bool A_1)
	{
		StringFormat stringFormat;
		for (;;)
		{
			IL_0000:
			switch (0)
			{
			default:
				for (;;)
				{
					Type typeFromHandle = typeof(spr\u2195);
					spr\u2195 spr_u = (spr\u2195)this.ᜀ(A_0, typeFromHandle);
					RectangleF rectangleF = sprỡ.ᜁ(spr_u.ᜀ);
					PointF pointF = sprᣪ.ᜀ(spr_u.ᜄ.ᜀ);
					int num = 16;
					for (;;)
					{
						string text;
						float[] array;
						int num2;
						int num3;
						int num4;
						string text2;
						byte[] array2;
						int[] array3;
						switch (num)
						{
						case 0:
							if (pointF.X >= 0f)
							{
								num = 12;
								continue;
							}
							goto IL_0689;
						case 1:
						{
							spr\u17F7 spr_u17F;
							this.ᜀ(text, stringFormat, rectangleF, spr_u17F, array);
							num = 19;
							continue;
						}
						case 2:
							goto IL_0553;
						case 3:
							goto IL_0183;
						case 4:
						{
							num2 = spr_u.ᜄ.ᜅ - 2 * sprἈ.ᜂ;
							IntPtr intPtr = new IntPtr(A_0.ToInt64() + (long)num2);
							sprᣪ sprᣪ = spr_u.ᜄ.ᜀ;
							bool flag = sprᱚ.ExtTextOut(this.ᜈ().ᜏ(), sprᣪ.ᜀ, sprᣪ.ᜁ, spr_u.ᜄ.ᜃ, ref spr_u.ᜄ.ᜄ, text, num3, intPtr);
							sprἈ.ᜀ(flag);
							num = 32;
							continue;
						}
						case 5:
							sprỡ.ᜁ(spr_u.ᜄ.ᜄ);
							stringFormat.FormatFlags &= ~StringFormatFlags.NoClip;
							num = 28;
							continue;
						case 6:
							num4 = num3 * 2;
							goto IL_0481;
						case 7:
						{
							Font font = this.ᜅ;
							num = 47;
							continue;
						}
						case 8:
						{
							Font font;
							if (font != null)
							{
								num = 33;
								continue;
							}
							goto IL_0610;
						}
						case 9:
							num = 26;
							continue;
						case 10:
							if (!string.IsNullOrEmpty(text2))
							{
								num = 1;
								continue;
							}
							goto IL_07DE;
						case 11:
							num = 0;
							continue;
						case 12:
							this.ᜈ().ᜀ(-this.ᜈ().ᜋ());
							num = 44;
							continue;
						case 13:
							if (spr_u.ᜄ.ᜅ > 0)
							{
								if (true)
								{
								}
								num = 36;
								continue;
							}
							goto IL_063A;
						case 14:
						{
							ETO eto;
							if ((eto & ETO.RTLREADING) != (ETO)0)
							{
								num = 31;
								continue;
							}
							goto IL_033A;
						}
						case 15:
							try
							{
								Brush brush;
								base.ᜏ().ᜀ(brush, new RectangleF[] { rectangleF });
								goto IL_0736;
							}
							finally
							{
								num = 2;
								for (;;)
								{
									Brush brush;
									switch (num)
									{
									case 0:
										((IDisposable)brush).Dispose();
										num = 1;
										continue;
									case 1:
										goto IL_05DB;
									}
									if (brush == null)
									{
										break;
									}
									num = 0;
								}
								IL_05DB:;
							}
							goto IL_05DE;
						case 16:
							if (pointF.Y < 0f)
							{
								num = 11;
								continue;
							}
							goto IL_0689;
						case 17:
							text = Encoding.Unicode.GetString(array2);
							num = 2;
							continue;
						case 18:
							if ((this.ᜈ().ᜌ() & TA_TEXT_ALIGN.TA_UPDATECP) > TA_TEXT_ALIGN.TA_NOUPDATECP)
							{
								num = 4;
								continue;
							}
							goto IL_07DE;
						case 19:
							if (rectangleF.Height > 0f)
							{
								num = 46;
								continue;
							}
							goto IL_077B;
						case 20:
						{
							if (this.ᜅ != null)
							{
								num = 7;
								continue;
							}
							Font font = this.ᜈ().ᜐ();
							num = 3;
							continue;
						}
						case 21:
						{
							ETO eto;
							if ((eto & (ETO.OPAQUE | ETO.CLIPPED)) != (ETO)0)
							{
								num = 5;
								continue;
							}
							stringFormat.FormatFlags |= StringFormatFlags.NoClip;
							stringFormat.FormatFlags |= StringFormatFlags.NoWrap;
							stringFormat.Trimming = StringTrimming.None;
							num = 43;
							continue;
						}
						case 22:
							num = 23;
							continue;
						case 23:
							if (text.Length == 0)
							{
								num = 37;
								continue;
							}
							num = 20;
							continue;
						case 24:
							goto IL_0553;
						case 25:
						{
							Brush brush = new SolidBrush(this.ᜈ().\u1712());
							num = 15;
							continue;
						}
						case 26:
							num4 = num3;
							goto IL_0481;
						case 27:
							goto IL_063A;
						case 28:
						{
							ETO eto;
							if ((eto & ETO.OPAQUE) != (ETO)0)
							{
								num = 25;
								continue;
							}
							goto IL_0736;
						}
						case 29:
							if (text != null)
							{
								num = 22;
								continue;
							}
							return;
						case 30:
							if (!A_1)
							{
								num = 9;
								continue;
							}
							num = 6;
							continue;
						case 31:
							stringFormat.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
							num = 41;
							continue;
						case 32:
							goto IL_03F3;
						case 33:
						{
							Font font;
							text = this.ᜀ(text, font);
							num = 42;
							continue;
						}
						case 34:
							if (A_1)
							{
								num = 17;
								continue;
							}
							goto IL_05DE;
						case 35:
							goto IL_0314;
						case 36:
						{
							num2 = spr_u.ᜄ.ᜅ - 2 * sprἈ.ᜂ;
							IntPtr intPtr2 = new IntPtr(A_0.ToInt64() + (long)num2);
							array3 = new int[num3];
							Marshal.Copy(intPtr2, array3, 0, num3);
							int num5 = array3.Length;
							array = new float[num5];
							int num6 = 0;
							num = 45;
							continue;
						}
						case 37:
							return;
						case 38:
							goto IL_077B;
						case 39:
						{
							ETO eto;
							if ((eto & ETO.GLYPH_INDEX) != (ETO)0)
							{
								num = 40;
								continue;
							}
							goto IL_0610;
						}
						case 40:
							num = 8;
							continue;
						case 41:
							goto IL_033A;
						case 42:
							goto IL_0610;
						case 43:
							goto IL_0736;
						case 44:
							goto IL_0689;
						case 45:
							goto IL_0314;
						case 46:
						{
							sprℴ sprℴ = new sprℴ(rectangleF.Location.Y, rectangleF.Height);
							this.ᜇ().ᜂ(sprℴ);
							num = 38;
							continue;
						}
						case 47:
							goto IL_0183;
						case 48:
						{
							int num5;
							int num6;
							if (num6 >= num5)
							{
								num = 27;
								continue;
							}
							array[num6] = this.ᜄ((float)array3[num6]);
							num6++;
							num = 35;
							continue;
						}
						}
						break;
						IL_0183:
						PointF pointF3;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
						{
							if (false)
							{
							}
							Font font;
							spr\u17F7 spr_u17F = this.ᜀ(font);
							PointF pointF2 = pointF3;
							stringFormat = this.ᜀ(text, spr_u17F, ref pointF2);
							rectangleF.Location = pointF2;
							ETO eto = (ETO)spr_u.ᜄ.ᜃ;
							num = 21;
							continue;
						}
						}
						IL_0314:
						num = 48;
						continue;
						IL_033A:
						text2 = text.Trim();
						num = 10;
						continue;
						IL_0481:
						int num7 = num4;
						array2 = new byte[num7];
						IntPtr intPtr3;
						Marshal.Copy(intPtr3, array2, 0, num7);
						array3 = null;
						array = null;
						num = 13;
						continue;
						IL_0553:
						num = 29;
						continue;
						IL_05DE:
						text = Encoding.UTF8.GetString(array2);
						num = 24;
						continue;
						IL_0610:
						num = 14;
						continue;
						IL_063A:
						text = string.Empty;
						num = 34;
						continue;
						IL_0689:
						pointF3 = this.ᜁ(pointF);
						num3 = spr_u.ᜄ.ᜁ;
						num2 = spr_u.ᜄ.ᜂ - 2 * sprἈ.ᜂ;
						intPtr3 = new IntPtr(A_0.ToInt64() + (long)num2);
						num = 30;
						continue;
						IL_0736:
						num = 39;
						continue;
						IL_077B:
						num = 18;
					}
				}
				break;
			}
		}
		IL_03F3:
		IL_07DE:
		stringFormat.Dispose();
	}

	// Token: 0x060028B2 RID: 10418 RVA: 0x001F6574 File Offset: 0x001F5574
	private new void ᜄ(IntPtr A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00FA:
			num = 1;
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_0051;
			}
			break;
		}
		Bitmap bitmap;
		spr᧖ spr᧖;
		for (;;)
		{
			IL_003E:
			switch (num)
			{
			case 0:
				return;
			case 1:
			{
				TextureBrush textureBrush = new TextureBrush(bitmap);
				int num2 = spr᧖.ᜀ;
				this.ᜈ().ᜇ().ᜀ(textureBrush, num2);
				num = 0;
				continue;
			}
			case 2:
				goto IL_00F6;
			}
			goto IL_0051;
		}
		IL_00F6:
		if (bitmap != null)
		{
			goto IL_00FA;
		}
		return;
		IL_0051:
		Type type = typeof(spr᧖);
		spr᧖ = (spr᧖)this.ᜀ(A_0, type);
		int num3 = spr᧖.ᜂ;
		num3 -= 2 * sprἈ.ᜂ;
		IntPtr intPtr = new IntPtr(A_0.ToInt64() + (long)num3);
		type = typeof(sprᢄ);
		sprᢄ sprᢄ = (sprᢄ)this.ᜀ(intPtr, type);
		int num4 = spr᧖.ᜄ;
		uint num5 = spr᧖.ᜅ;
		Rectangle rectangle = new Rectangle(0, 0, sprᢄ.ᜁ, Math.Abs(sprᢄ.ᜂ));
		bitmap = this.ᜁ(num4, num5, A_0, intPtr, spr᧖.ᜁ);
		num = 2;
		goto IL_003E;
	}

	// Token: 0x060028B3 RID: 10419 RVA: 0x001F66C0 File Offset: 0x001F56C0
	private new void ᜃ(IntPtr A_0)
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
		Type typeFromHandle = typeof(sprỂ);
		sprỂ sprỂ = (sprỂ)this.ᜀ(A_0, typeFromHandle);
		sprᱚ.SetStretchBltMode(this.ᜈ().ᜏ(), sprỂ.ᜀ);
	}

	// Token: 0x060028B4 RID: 10420 RVA: 0x001F672C File Offset: 0x001F572C
	private new void ᜂ(IntPtr A_0)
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
		Type typeFromHandle = typeof(sprỂ);
		sprỂ sprỂ = (sprỂ)this.ᜀ(A_0, typeFromHandle);
		sprᱚ.SetLayout(this.ᜈ().ᜏ(), sprỂ.ᜀ);
	}

	// Token: 0x060028B5 RID: 10421 RVA: 0x001F6798 File Offset: 0x001F5798
	private new void ᜁ(IntPtr A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_003C;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		switch (0)
		{
		default:
		{
			IL_003C:
			Type typeFromHandle = typeof(spr\u247D);
			spr\u247D spr_u247D = (spr\u247D)this.ᜀ(A_0, typeFromHandle);
			Color color = ColorTranslator.FromWin32(spr_u247D.ᜁ);
			PointF pointF = this.ᜁ(sprᣪ.ᜀ(spr_u247D.ᜀ));
			PointF[] array = new PointF[] { pointF, pointF };
			Pen pen = new Pen(color);
			try
			{
				base.ᜏ().ᜀ(pen, array);
			}
			finally
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_00F5;
					case 2:
						((IDisposable)pen).Dispose();
						num = 1;
						continue;
					}
					if (pen == null)
					{
						break;
					}
					num = 2;
				}
				IL_00F5:;
			}
			return;
		}
		}
	}

	// Token: 0x060028B6 RID: 10422 RVA: 0x001F68B0 File Offset: 0x001F58B0
	private new void ᜀ(IntPtr A_0)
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
		sprᱚ.SetMetaRgn(this.ᜈ().ᜏ());
	}

	// Token: 0x060028B7 RID: 10423 RVA: 0x001F68FC File Offset: 0x001F58FC
	private new string ᜀ(string A_0, Font A_1)
	{
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				spr\u203D spr_u203D = new spr\u203D(A_1, A_1.Size, CompositeFontType.Type0);
				((spr\u2004)spr_u203D).ᜄ();
				spr\u1F9D spr_u1F9D = spr_u203D.\u1715();
				text = string.Empty;
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0059;
					case 1:
						goto IL_0059;
					case 2:
						if (true)
						{
						}
						if (num >= A_0.Length)
						{
							num2 = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0059;
						default:
						{
							if (false)
							{
							}
							char c = A_0[num];
							text += (char)spr_u1F9D.ᜃ((int)c).ᜂ;
							num++;
							num2 = 1;
							continue;
						}
						}
						break;
					case 3:
						return text;
					}
					break;
					IL_0059:
					num2 = 2;
				}
			}
			return text;
		}
		}
	}

	// Token: 0x060028B8 RID: 10424 RVA: 0x001F69F0 File Offset: 0x001F59F0
	private new string ᜀ(string A_0)
	{
		for (;;)
		{
			for (;;)
			{
				int num = A_0.IndexOf('(');
				if (true)
				{
				}
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num > 0)
						{
							num2 = 1;
							continue;
						}
						return A_0;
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
							A_0 = A_0.Substring(0, num);
							A_0 = A_0.Trim();
							num2 = 2;
							continue;
						}
						break;
					case 2:
						return A_0;
					}
					break;
				}
			}
		}
		return A_0;
	}

	// Token: 0x060028B9 RID: 10425 RVA: 0x001F6A7C File Offset: 0x001F5A7C
	private new void ᜀ(byte[] A_0, EmfPlusRecordType A_1)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num >= A_0.Length)
					{
						num2 = 3;
						continue;
					}
					num++;
					if (true)
					{
					}
					num2 = 2;
					continue;
				case 1:
					goto IL_002C;
				case 2:
					goto IL_002E;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002C;
					default:
						goto IL_005A;
					}
					break;
				}
				break;
				IL_002E:
				num2 = 0;
				continue;
				IL_002C:
				goto IL_002E;
			}
		}
		IL_005A:
		if (false)
		{
		}
	}

	// Token: 0x060028BA RID: 10426 RVA: 0x001F6B04 File Offset: 0x001F5B04
	private new ValueType ᜀ(IntPtr A_0, Type A_1)
	{
		int num = 0;
		if (true)
		{
		}
		if (A_1 == null)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0036;
				}
			}
			IL_0036:
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\u0a7d勵\uf281\ue183", num));
		}
		return (ValueType)Marshal.PtrToStructure(A_0, A_1);
	}

	// Token: 0x060028BB RID: 10427 RVA: 0x001F6B70 File Offset: 0x001F5B70
	private new ValueType ᜀ(IntPtr A_0, ValueType A_1)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_014C:
			num = 3;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_006F;
			}
			break;
		}
		IntPtr intPtr;
		object obj2;
		uint num2;
		int num5;
		int num6;
		FieldInfo[] fields;
		for (;;)
		{
			IL_002C:
			Type fieldType;
			switch (num)
			{
			case 0:
				goto IL_015D;
			case 1:
				goto IL_01A9;
			case 2:
			{
				object obj = Marshal.PtrToStructure(intPtr, fieldType);
				FieldInfo fieldInfo;
				fieldInfo.SetValue(obj2, obj, BindingFlags.Public, null, CultureInfo.InvariantCulture);
				num = 4;
				continue;
			}
			case 3:
			{
				object obj;
				num2 = (uint)obj;
				num = 12;
				continue;
			}
			case 4:
				if (fieldType == typeof(uint))
				{
					goto IL_014C;
				}
				goto IL_01F7;
			case 5:
			{
				if (!fieldType.IsArray)
				{
					num = 2;
					continue;
				}
				if (true)
				{
				}
				Type elementType = fieldType.GetElementType();
				int num3 = Marshal.SizeOf(elementType);
				ArrayList arrayList = new ArrayList();
				int num4 = 0;
				num = 1;
				continue;
			}
			case 6:
				goto IL_015D;
			case 7:
			{
				int num4;
				if ((long)num4 >= (long)((ulong)num2))
				{
					num = 10;
					continue;
				}
				Type elementType;
				object obj3 = Marshal.PtrToStructure(intPtr, elementType);
				ArrayList arrayList;
				arrayList.Add(obj3);
				int num3;
				intPtr = new IntPtr(intPtr.ToInt64() + (long)num3);
				num4++;
				num = 9;
				continue;
			}
			case 8:
				goto IL_01F2;
			case 9:
				goto IL_01A9;
			case 10:
			{
				Type elementType;
				ArrayList arrayList;
				Array array = arrayList.ToArray(elementType);
				FieldInfo fieldInfo;
				fieldInfo.SetValue(obj2, array, BindingFlags.Instance, null, CultureInfo.InvariantCulture);
				num = 6;
				continue;
			}
			case 11:
				goto IL_01D1;
			case 12:
				goto IL_01F7;
			case 13:
			{
				if (num5 >= num6)
				{
					num = 8;
					continue;
				}
				FieldInfo fieldInfo = fields[num5];
				fieldType = fieldInfo.FieldType;
				num = 5;
				continue;
			}
			case 14:
				goto IL_01D1;
			}
			goto IL_006F;
			IL_015D:
			num5++;
			num = 14;
			continue;
			IL_01A9:
			num = 7;
			continue;
			IL_01D1:
			num = 13;
			continue;
			IL_01F7:
			int num7 = Marshal.SizeOf(fieldType);
			intPtr = new IntPtr(intPtr.ToInt64() + (long)num7);
			num = 0;
		}
		IL_01F2:
		A_1 = (ValueType)obj2;
		return A_1;
		IL_006F:
		obj2 = A_1;
		Type type = A_1.GetType();
		intPtr = new IntPtr(A_0.ToInt64());
		fields = type.GetFields();
		num2 = 0U;
		num5 = 0;
		num6 = fields.Length;
		num = 11;
		goto IL_002C;
	}

	// Token: 0x060028BC RID: 10428 RVA: 0x001F6E00 File Offset: 0x001F5E00
	private new PointF ᜁ(PointF A_0)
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
		Point point = Point.Truncate(A_0);
		sprᣪ[] array = new sprᣪ[] { sprᣪ.ᜀ(point) };
		sprᱚ.LPtoDP(this.ᜈ().ᜏ(), array, 1);
		point = sprᣪ.ᜁ(array[0]);
		return point;
	}

	// Token: 0x060028BD RID: 10429 RVA: 0x001F6E88 File Offset: 0x001F5E88
	public new RectangleF ᜁ(RectangleF A_0)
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
		RectangleF empty = RectangleF.Empty;
		empty.Location = this.ᜁ(A_0.Location);
		empty.Width = this.ᜄ(A_0.Width);
		empty.Height = this.ᜃ(A_0.Height);
		return empty;
	}

	// Token: 0x060028BE RID: 10430 RVA: 0x001F6F08 File Offset: 0x001F5F08
	private float ᜆ(float A_0)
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
		Point point = new Point((int)A_0, (int)A_0);
		sprᣪ[] array = new sprᣪ[] { sprᣪ.ᜀ(point) };
		sprᱚ.LPtoDP(this.ᜈ().ᜏ(), array, 1);
		point = sprᣪ.ᜁ(array[0]);
		return (float)point.X;
	}

	// Token: 0x060028BF RID: 10431 RVA: 0x001F6F98 File Offset: 0x001F5F98
	private float ᜅ(float A_0)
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
		Point point = new Point((int)A_0, (int)A_0);
		sprᣪ[] array = new sprᣪ[] { sprᣪ.ᜀ(point) };
		sprᱚ.LPtoDP(this.ᜈ().ᜏ(), array, 1);
		point = sprᣪ.ᜁ(array[0]);
		return (float)point.Y;
	}

	// Token: 0x060028C0 RID: 10432 RVA: 0x001F7028 File Offset: 0x001F6028
	private new float ᜄ(float A_0)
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
		PointF pointF = new PointF(A_0, A_0);
		PointF pointF2 = this.ᜁ(pointF);
		PointF pointF3 = this.ᜁ(PointF.Empty);
		return pointF2.X - pointF3.X;
	}

	// Token: 0x060028C1 RID: 10433 RVA: 0x001F7094 File Offset: 0x001F6094
	private new float ᜃ(float A_0)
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
		PointF pointF = new PointF(A_0, A_0);
		PointF pointF2 = this.ᜁ(pointF);
		PointF pointF3 = this.ᜁ(PointF.Empty);
		return pointF2.Y - pointF3.Y;
	}

	// Token: 0x060028C2 RID: 10434 RVA: 0x001F7100 File Offset: 0x001F6100
	private new PointF ᜀ(PointF A_0)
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
		Point point = Point.Truncate(A_0);
		sprᣪ[] array = new sprᣪ[] { sprᣪ.ᜀ(point) };
		sprᱚ.DPtoLP(this.ᜈ().ᜏ(), array, 1);
		point = sprᣪ.ᜁ(array[0]);
		return point;
	}

	// Token: 0x060028C3 RID: 10435 RVA: 0x001F7188 File Offset: 0x001F6188
	private new float ᜂ(float A_0)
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
		PointF pointF = new PointF(A_0, A_0);
		PointF pointF2 = this.ᜀ(pointF);
		PointF pointF3 = this.ᜀ(PointF.Empty);
		return pointF2.X - pointF3.X;
	}

	// Token: 0x060028C4 RID: 10436 RVA: 0x001F71F4 File Offset: 0x001F61F4
	private new float ᜁ(float A_0)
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
		PointF pointF = new PointF(A_0, A_0);
		PointF pointF2 = this.ᜀ(pointF);
		PointF pointF3 = this.ᜀ(PointF.Empty);
		return pointF2.Y - pointF3.Y;
	}

	// Token: 0x060028C5 RID: 10437 RVA: 0x001F7260 File Offset: 0x001F6260
	private new RectangleF ᜀ(RectangleF A_0)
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
		RectangleF empty = RectangleF.Empty;
		empty.Location = this.ᜀ(A_0.Location);
		empty.Width = this.ᜂ(A_0.Width);
		empty.Height = this.ᜁ(A_0.Height);
		return empty;
	}

	// Token: 0x060028C6 RID: 10438 RVA: 0x001F72E0 File Offset: 0x001F62E0
	private new sprỡ ᜀ(byte[] A_0, ref int A_1)
	{
		int num = 16;
		if (A_0 == null)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_002E;
				}
			}
			IL_002E:
			if (true)
			{
			}
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uea8d\uf18f\ue691\uf593", num));
		}
		int num2 = sprἈ.ᜂ;
		int num3 = BitConverter.ToInt32(A_0, A_1);
		A_1 += num2;
		int num4 = BitConverter.ToInt32(A_0, A_1);
		A_1 += num2;
		int num5 = BitConverter.ToInt32(A_0, A_1);
		A_1 += num2;
		int num6 = BitConverter.ToInt32(A_0, A_1);
		A_1 += num2;
		sprỡ sprỡ = new sprỡ(num3, num4, num5, num6);
		return sprỡ;
	}

	// Token: 0x060028C7 RID: 10439 RVA: 0x001F7390 File Offset: 0x001F6390
	private new int[] ᜀ(byte[] A_0, int A_1, ref int A_2)
	{
		int num = 12;
		for (;;)
		{
			IL_0009:
			int num2 = 3;
			for (;;)
			{
				int[] array;
				int num3;
				switch (num2)
				{
				case 0:
					return array;
				case 1:
					goto IL_003C;
				case 2:
					goto IL_00BB;
				case 4:
					goto IL_00BB;
				case 5:
				{
					if (num3 >= A_1)
					{
						num2 = 0;
						continue;
					}
					int num4 = BitConverter.ToInt32(A_0, A_2);
					A_2 += sprἈ.ᜂ;
					array[num3] = num4;
					num3++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				}
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				array = new int[A_1];
				num3 = 0;
				num2 = 2;
				continue;
				IL_00BB:
				num2 = 5;
			}
		}
		IL_003C:
		throw new ArgumentNullException(PdfNamedAction.b("\uee89\ued8b揄\uf18f", num));
	}

	// Token: 0x060028C8 RID: 10440 RVA: 0x001F7478 File Offset: 0x001F6478
	private new Point[] ᜀ(byte[] A_0, int A_1, ref int A_2, bool A_3)
	{
		int num = 8;
		Point[] array;
		int num2;
		Point point;
		int num3;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00CF:
			array[num2] = Point.Truncate(this.ᜁ(point));
			num3 = 7;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				num3 = 4;
				break;
			}
			break;
		}
		for (;;)
		{
			switch (num3)
			{
			case 0:
				goto IL_009F;
			case 1:
				if (this.ᜈ().ᜂ().Width > 1f)
				{
					num3 = 10;
					continue;
				}
				goto IL_013A;
			case 2:
				goto IL_0114;
			case 3:
				goto IL_0114;
			case 4:
				if (true)
				{
				}
				break;
			case 5:
				if (A_3)
				{
					num3 = 12;
					continue;
				}
				array[num2] = Point.Truncate(this.ᜁ(point));
				num3 = 3;
				continue;
			case 6:
				return array;
			case 7:
				goto IL_0114;
			case 8:
				goto IL_015F;
			case 9:
				goto IL_0219;
			case 10:
				num3 = 11;
				continue;
			case 11:
				if (A_1 > 1360)
				{
					num3 = 9;
					continue;
				}
				goto IL_013A;
			case 12:
				num3 = 1;
				continue;
			case 13:
				goto IL_015F;
			case 14:
			{
				if (num2 >= A_1)
				{
					num3 = 6;
					continue;
				}
				int num4 = this.ᜀ(A_0, ref A_2, A_3);
				int num5 = this.ᜀ(A_0, ref A_2, A_3);
				point = new Point(num4, num5);
				num3 = 5;
				continue;
			}
			}
			if (A_0 == null)
			{
				num3 = 0;
				continue;
			}
			array = new Point[A_1];
			num2 = 0;
			num3 = 13;
			continue;
			IL_0114:
			num2++;
			num3 = 8;
			continue;
			IL_013A:
			array[num2] = Point.Truncate(point);
			num3 = 2;
			continue;
			IL_015F:
			num3 = 14;
		}
		IL_009F:
		throw new ArgumentNullException(PdfNamedAction.b("\ue285\ue987ﺉ\ued8b", num));
		IL_0219:
		goto IL_00CF;
	}

	// Token: 0x060028C9 RID: 10441 RVA: 0x001F76A4 File Offset: 0x001F66A4
	private new int ᜀ(byte[] A_0, ref int A_1, bool A_2)
	{
		int num = 10;
		int num2;
		int num3;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00A1:
			num2 = (int)BitConverter.ToInt16(A_0, A_1);
			goto IL_00C0;
		default:
			if (false)
			{
			}
			num3 = 3;
			break;
		}
		for (;;)
		{
			IL_002F:
			if (true)
			{
			}
			switch (num3)
			{
			case 0:
				goto IL_00B6;
			case 1:
				num3 = 4;
				continue;
			case 2:
				goto IL_00CC;
			case 4:
				goto IL_00A1;
			case 5:
				goto IL_0064;
			case 6:
				if (!A_2)
				{
					num3 = 1;
					continue;
				}
				num3 = 0;
				continue;
			}
			if (A_0 == null)
			{
				num3 = 5;
			}
			else
			{
				num3 = 6;
			}
		}
		IL_0064:
		throw new ArgumentNullException(PdfNamedAction.b("\uec87\ueb89\uf88b\uef8d", num));
		IL_00B6:
		num2 = BitConverter.ToInt32(A_0, A_1);
		goto IL_00C0;
		IL_00CC:
		A_1 += (A_2 ? sprἈ.ᜂ : sprἈ.ᜃ);
		int num4;
		return num4;
		IL_00C0:
		num4 = num2;
		num3 = 2;
		goto IL_002F;
	}

	// Token: 0x060028CA RID: 10442 RVA: 0x001F7798 File Offset: 0x001F6798
	private new void ᜃ()
	{
		for (;;)
		{
			for (;;)
			{
				int graphicsMode = sprᱚ.GetGraphicsMode(this.ᜈ().ᜏ());
				int num = 4;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						sprᱚ.SetGraphicsMode(this.ᜈ().ᜏ(), 2);
						num = 1;
						continue;
					case 1:
						return;
					case 2:
					{
						GM_GraphicsMode gm_GraphicsMode = (GM_GraphicsMode)graphicsMode;
						num = 3;
						continue;
					}
					case 3:
					{
						GM_GraphicsMode gm_GraphicsMode;
						if (gm_GraphicsMode != GM_GraphicsMode.GM_ADVANCED)
						{
							num = 0;
							continue;
						}
						return;
					}
					case 4:
						if (graphicsMode <= 0)
						{
							return;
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
							num = 2;
							continue;
						}
						break;
					}
					break;
				}
			}
		}
	}

	// Token: 0x060028CB RID: 10443 RVA: 0x001F7854 File Offset: 0x001F6854
	private new PointF[] ᜁ(spr\u242B[] A_0)
	{
		int num = 12;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0062;
			case 1:
			{
				PointF[] array;
				return array;
			}
			case 2:
			{
				int num3;
				int num4;
				if (num3 >= num4)
				{
					num2 = 1;
					continue;
				}
				PointF[] array;
				array[num3] = this.ᜁ(spr\u242B.ᜀ(A_0[num3]));
				num3++;
				if (true)
				{
				}
				num2 = 3;
				continue;
			}
			case 3:
				goto IL_009E;
			case 5:
				goto IL_00D0;
			}
			if (A_0 != null)
			{
				PointF[] array = new PointF[A_0.Length];
				int num3 = 0;
				int num4 = A_0.Length;
				num2 = 5;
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
			IL_00D0:
			num2 = 2;
			continue;
			IL_009E:
			goto IL_00D0;
		}
		IL_0062:
		throw new ArgumentNullException(PdfNamedAction.b("憎\ue38b\ue78dﺏ\ue691\ue793", num));
	}

	// Token: 0x060028CC RID: 10444 RVA: 0x001F7950 File Offset: 0x001F6950
	private new PointF[] ᜀ(sprᣪ[] A_0)
	{
		int num = 7;
		int num2 = 0;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				int num3;
				int num4;
				PointF[] array;
				switch (num2)
				{
				case 1:
					goto IL_00F6;
				case 2:
					if (num3 >= num4)
					{
						num2 = 8;
						continue;
					}
					num2 = 9;
					continue;
				case 3:
					array[num3] = this.ᜁ(sprᣪ.ᜀ(A_0[num3]));
					num2 = 5;
					continue;
				case 4:
					num2 = 11;
					continue;
				case 5:
					goto IL_0129;
				case 6:
					goto IL_0129;
				case 7:
					goto IL_0078;
				case 8:
					return array;
				case 9:
					if (this.ᜈ().ᜂ().Width > 1f)
					{
						num2 = 4;
						continue;
					}
					goto IL_007D;
				case 10:
					goto IL_00F6;
				case 11:
					if (A_0.Length > 1360)
					{
						num2 = 3;
						continue;
					}
					goto IL_007D;
				}
				if (A_0 == null)
				{
					num2 = 7;
					continue;
				}
				array = new PointF[A_0.Length];
				num3 = 0;
				num4 = A_0.Length;
				num2 = 1;
				continue;
				IL_007D:
				array[num3] = sprᣪ.ᜀ(A_0[num3]);
				break;
				IL_00F6:
				num2 = 2;
				continue;
				IL_0129:
				num3++;
				num2 = 10;
				continue;
			}
			}
			num2 = 6;
		}
		IL_0078:
		throw new ArgumentNullException(PdfNamedAction.b("\uf584\ue886\ue088\ue58a歷ﲎ", num));
	}

	// Token: 0x060028CD RID: 10445 RVA: 0x001F7AFC File Offset: 0x001F6AFC
	private new sprᣪ[] ᜀ(spr\u242B[] A_0)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			sprᣪ[] array;
			for (;;)
			{
				int num3;
				int num4;
				switch (num2)
				{
				case 1:
					goto IL_00C5;
				case 2:
					if (num3 < num4)
					{
						spr\u242B spr_u242B = A_0[num3];
						array[num3] = new sprᣪ((int)spr_u242B.ᜀ, (int)spr_u242B.ᜁ);
						num3++;
						num2 = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004E;
					default:
						if (false)
						{
						}
						num2 = 5;
						continue;
					}
					break;
				case 3:
					goto IL_00C5;
				case 4:
					goto IL_0057;
				case 5:
					goto IL_00FD;
				}
				goto IL_004B;
				IL_004E:
				num2 = 4;
				continue;
				IL_004B:
				if (A_0 == null)
				{
					goto IL_004E;
				}
				array = new sprᣪ[A_0.Length];
				num3 = 0;
				num4 = A_0.Length;
				num2 = 3;
				continue;
				IL_00C5:
				num2 = 2;
			}
			IL_0057:
			throw new ArgumentNullException(PdfNamedAction.b("ﶌ\ue08e\uf890ﶒ\ue194\ue496", num));
			IL_00FD:
			if (true)
			{
			}
			return array;
		}
		}
	}

	// Token: 0x060028CE RID: 10446 RVA: 0x001F7C14 File Offset: 0x001F6C14
	private new PointF[] ᜀ(PointF[] A_0)
	{
		int num = 9;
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
			if (A_0 != null)
			{
				this.ᜈ().ᜃ();
				PointF[] array = new PointF[A_0.Length + 1];
				array[0] = this.ᜁ(this.ᜈ().ᜃ());
				Array.Copy(A_0, 0, array, 1, A_0.Length);
				return array;
			}
			break;
		}
		throw new ArgumentNullException(PdfNamedAction.b("\uf786\ue688\ue28a\ue38cﮎ\ue290", num));
	}

	// Token: 0x060028CF RID: 10447 RVA: 0x001F7CB4 File Offset: 0x001F6CB4
	private new Matrix ᜀ(spr\u1DC3 A_0)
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
		return new Matrix(A_0.ᜀ, A_0.ᜁ, A_0.ᜂ, A_0.ᜃ, A_0.ᜄ, A_0.ᜅ);
	}

	// Token: 0x060028D0 RID: 10448 RVA: 0x001F7D20 File Offset: 0x001F6D20
	private new float ᜀ(float A_0, float A_1, float A_2, float A_3)
	{
		switch (0)
		{
		default:
		{
			float num2;
			for (;;)
			{
				double num = Math.Sqrt(Math.Pow((double)(A_2 - A_0), 2.0) + Math.Pow((double)(A_3 - A_1), 2.0));
				num2 = 0f;
				int num3 = 3;
				for (;;)
				{
					float num4;
					switch (num3)
					{
					case 0:
						if (num2 < 0f)
						{
							num3 = 8;
							continue;
						}
						num3 = 6;
						continue;
					case 1:
						num4 = 360f + num2;
						goto IL_0138;
					case 2:
						if (A_3 < A_1)
						{
							num3 = 7;
							continue;
						}
						goto IL_00AA;
					case 3:
						if (num != 0.0)
						{
							num3 = 4;
							continue;
						}
						return num2;
					case 4:
					{
						double num5 = (double)(A_2 - A_0) / num;
						float num6 = (float)Math.Acos(num5);
						num2 = (float)((double)num6 / 3.141592653589793 * 180.0);
						num3 = 2;
						continue;
					}
					case 5:
						goto IL_00AA;
					case 6:
						num4 = num2;
						goto IL_0138;
					case 7:
						num2 = -num2;
						num3 = 5;
						continue;
					case 8:
						num3 = 1;
						continue;
					case 9:
						goto IL_0145;
					}
					break;
					IL_00AA:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0145;
					default:
						if (false)
						{
						}
						num3 = 0;
						continue;
					}
					IL_0138:
					num2 = num4;
					num3 = 9;
				}
			}
			IL_0145:
			if (true)
			{
			}
			return num2;
		}
		}
	}

	// Token: 0x060028D1 RID: 10449 RVA: 0x001F7EA8 File Offset: 0x001F6EA8
	private new PointF ᜀ(Rectangle A_0, Point A_1)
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
		PointF pointF = this.ᜈ().ᜃ();
		sprᱚ.ArcTo(this.ᜈ().ᜏ(), A_0.Left, A_0.Top, A_0.Right, A_0.Bottom, A_1.X, A_1.Y, A_1.X, A_1.Y);
		PointF pointF2 = this.ᜈ().ᜃ();
		this.ᜈ().ᜀ(pointF);
		return pointF2;
	}

	// Token: 0x060028D2 RID: 10450 RVA: 0x001F7F54 File Offset: 0x001F6F54
	private new Image ᜀ(int A_0, uint A_1, IntPtr A_2, IntPtr A_3, sprᢄ A_4, int A_5)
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
		A_0 -= 2 * sprἈ.ᜂ;
		IntPtr intPtr = new IntPtr(A_2.ToInt64() + (long)A_0);
		byte[] array = new byte[A_1];
		Marshal.Copy(intPtr, array, 0, array.Length);
		Bitmap bitmap = new Bitmap(A_4.ᜁ, A_4.ᜂ, PixelFormat.Format32bppPArgb);
		BitmapData bitmapData = new BitmapData();
		Rectangle rectangle = new Rectangle(0, 0, A_4.ᜁ, A_4.ᜂ);
		bitmap.LockBits(rectangle, ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb, bitmapData);
		Marshal.Copy(array, 0, bitmapData.Scan0, array.Length);
		bitmap.UnlockBits(bitmapData);
		bitmap.RotateFlip(RotateFlipType.Rotate180FlipX);
		MemoryStream memoryStream = new MemoryStream();
		bitmap.Save(memoryStream, ImageFormat.Png);
		bitmap.Dispose();
		return Image.FromStream(memoryStream);
	}

	// Token: 0x060028D3 RID: 10451 RVA: 0x001F8048 File Offset: 0x001F7048
	private new Bitmap ᜁ(int A_0, uint A_1, IntPtr A_2, IntPtr A_3, int A_4)
	{
		IntPtr intPtr2;
		Bitmap bitmap;
		for (;;)
		{
			IL_0000:
			switch (0)
			{
			default:
				for (;;)
				{
					A_0 -= 2 * sprἈ.ᜂ;
					IntPtr intPtr = new IntPtr(A_2.ToInt64() + (long)A_0);
					byte[] array = new byte[A_1];
					Marshal.Copy(intPtr, array, 0, array.Length);
					intPtr2 = sprᱚ.CreateDIBitmap(this.ᜈ().ᜏ(), A_3, 4U, array, A_3, (uint)A_4);
					bitmap = null;
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
					{
						if (false)
						{
						}
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (intPtr2 != IntPtr.Zero)
								{
									num = 1;
									continue;
								}
								goto IL_00E3;
							case 1:
								bitmap = Image.FromHbitmap(intPtr2);
								bitmap = bitmap.Clone() as Bitmap;
								num = 2;
								continue;
							case 2:
								goto IL_00E1;
							}
							break;
						}
						break;
					}
					}
				}
				break;
			}
		}
		IL_00E1:
		IL_00E3:
		sprᱚ.DeleteObject(intPtr2);
		return bitmap;
	}

	// Token: 0x060028D4 RID: 10452 RVA: 0x001F8140 File Offset: 0x001F7140
	private new IntPtr ᜀ(int A_0, uint A_1, IntPtr A_2, IntPtr A_3, int A_4)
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
		A_0 -= 2 * sprἈ.ᜂ;
		IntPtr intPtr = new IntPtr(A_2.ToInt64() + (long)A_0);
		byte[] array = new byte[A_1];
		Marshal.Copy(intPtr, array, 0, array.Length);
		return sprᱚ.CreateDIBitmap(this.ᜈ().ᜏ(), A_3, 4U, array, A_3, (uint)A_4);
	}

	// Token: 0x060028D5 RID: 10453 RVA: 0x001F81C4 File Offset: 0x001F71C4
	private new float ᜀ(float A_0)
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
		A_0 = Math.Abs(A_0);
		float num = this.ᜃ(A_0);
		return Math.Abs(num);
	}

	// Token: 0x060028D6 RID: 10454 RVA: 0x001F8218 File Offset: 0x001F7218
	private new spr\u17F7 ᜀ(Font A_0)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				Bitmap bitmap;
				IntPtr intPtr2;
				spr\u17F7 spr_u17F;
				switch (num2)
				{
				case 1:
					try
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
							Graphics graphics = Graphics.FromImage(bitmap);
							try
							{
								for (;;)
								{
									IntPtr hdc = graphics.GetHdc();
									IntPtr intPtr = sprᱚ.SelectObject(hdc, intPtr2);
									int num3 = sprᱚ.ᜀ(hdc, 0, IntPtr.Zero);
									num2 = 0;
									for (;;)
									{
										IntPtr intPtr3;
										switch (num2)
										{
										case 0:
											if (num3 != 0)
											{
												num2 = 3;
												continue;
											}
											goto IL_0142;
										case 1:
											goto IL_0142;
										case 2:
											goto IL_00D6;
										case 3:
											intPtr3 = Marshal.AllocHGlobal(num3);
											num3 = sprᱚ.ᜀ(hdc, num3, intPtr3);
											num2 = 5;
											continue;
										case 4:
											goto IL_0170;
										case 5:
											if (num3 != 0)
											{
												num2 = 6;
												continue;
											}
											goto IL_00D6;
										case 6:
											spr_u17F = (spr\u17F7)this.ᜀ(intPtr3, typeof(spr\u17F7));
											num2 = 2;
											continue;
										}
										break;
										IL_00D6:
										Marshal.FreeHGlobal(intPtr3);
										num2 = 1;
										continue;
										IL_0142:
										sprᱚ.SelectObject(this.ᜈ().ᜏ(), intPtr);
										sprᱚ.DeleteObject(intPtr2);
										graphics.ReleaseHdc(hdc);
										num2 = 4;
									}
								}
								IL_0170:;
							}
							finally
							{
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										((IDisposable)graphics).Dispose();
										num2 = 1;
										continue;
									case 1:
										goto IL_01AD;
									}
									if (graphics == null)
									{
										break;
									}
									num2 = 0;
								}
								IL_01AD:;
							}
							break;
						}
						}
						return spr_u17F;
					}
					finally
					{
						num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								((IDisposable)bitmap).Dispose();
								num2 = 2;
								continue;
							case 2:
								goto IL_01F0;
							}
							if (bitmap == null)
							{
								break;
							}
							num2 = 0;
						}
						IL_01F0:;
					}
					goto IL_01F3;
				case 2:
					goto IL_004E;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				IL_01F3:
				spr_u17F = default(spr\u17F7);
				intPtr2 = A_0.ToHfont();
				bitmap = new Bitmap(1, 1);
				if (true)
				{
				}
				num2 = 1;
			}
			IL_004E:
			throw new ArgumentNullException(PdfNamedAction.b("\ue67f\ued81\uea83\uf285", num));
		}
		}
	}

	// Token: 0x060028D7 RID: 10455 RVA: 0x001F8494 File Offset: 0x001F7494
	private new StringFormat ᜀ(string A_0, spr\u17F7 A_1, ref PointF A_2)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 23;
			for (;;)
			{
				TA_TEXT_ALIGN ta_TEXT_ALIGN;
				TA_TEXT_ALIGN ta_TEXT_ALIGN2;
				StringFormat stringFormat;
				float num4;
				TA_TEXT_ALIGN ta_TEXT_ALIGN3;
				switch (num2)
				{
				case 0:
					goto IL_00CA;
				case 1:
					if (ta_TEXT_ALIGN == TA_TEXT_ALIGN.TA_NOUPDATECP)
					{
						num2 = 16;
						continue;
					}
					goto IL_01E8;
				case 2:
					if ((ta_TEXT_ALIGN2 & TA_TEXT_ALIGN.TA_RTLREADING) > TA_TEXT_ALIGN.TA_NOUPDATECP)
					{
						num2 = 17;
						continue;
					}
					return stringFormat;
				case 3:
				{
					float num3 = (float)(A_1.ᜏ.ᜁ - A_1.ᜏ.ᜃ);
					A_2.Y -= num3;
					stringFormat.LineAlignment = StringAlignment.Far;
					num2 = 21;
					continue;
				}
				case 4:
					stringFormat.Alignment = StringAlignment.Center;
					A_2.X -= num4 / 2f;
					num2 = 19;
					continue;
				case 5:
				{
					Font font = this.ᜅ;
					float num5 = font.SizeInPoints / (float)font.FontFamily.GetEmHeight(font.Style) * (float)font.FontFamily.GetCellAscent(font.Style);
					A_2.Y -= num5 + 0.5f;
					stringFormat.LineAlignment = StringAlignment.Center;
					num2 = 24;
					continue;
				}
				case 6:
					if ((ta_TEXT_ALIGN2 & TA_TEXT_ALIGN.TA_UPDATECP) > TA_TEXT_ALIGN.TA_NOUPDATECP)
					{
						num2 = 9;
						continue;
					}
					goto IL_00F3;
				case 7:
					if (ta_TEXT_ALIGN == TA_TEXT_ALIGN.TA_BOTTOM)
					{
						num2 = 3;
						continue;
					}
					num2 = 1;
					continue;
				case 8:
					if (ta_TEXT_ALIGN3 == TA_TEXT_ALIGN.TA_RIGHT)
					{
						num2 = 15;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A5;
					default:
						if (false)
						{
						}
						num2 = 22;
						continue;
					}
					break;
				case 9:
					A_2 = this.ᜁ(this.ᜈ().ᜃ());
					num2 = 25;
					continue;
				case 10:
					if (ta_TEXT_ALIGN3 == TA_TEXT_ALIGN.TA_CENTER)
					{
						num2 = 4;
						continue;
					}
					num2 = 8;
					continue;
				case 11:
					if (ta_TEXT_ALIGN == TA_TEXT_ALIGN.TA_BASELINE)
					{
						num2 = 5;
						continue;
					}
					goto IL_00A5;
				case 12:
					goto IL_01E8;
				case 13:
					goto IL_00CA;
				case 14:
					return stringFormat;
				case 15:
					stringFormat.Alignment = StringAlignment.Far;
					A_2.X -= num4;
					num2 = 0;
					continue;
				case 16:
					stringFormat.LineAlignment = StringAlignment.Near;
					num2 = 12;
					continue;
				case 17:
					stringFormat.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
					num2 = 14;
					continue;
				case 18:
					stringFormat.Alignment = StringAlignment.Near;
					num2 = 13;
					continue;
				case 19:
					goto IL_00CA;
				case 20:
					goto IL_00A0;
				case 21:
					goto IL_01E8;
				case 22:
					if (ta_TEXT_ALIGN3 == TA_TEXT_ALIGN.TA_NOUPDATECP)
					{
						num2 = 18;
						continue;
					}
					goto IL_00CA;
				case 24:
					goto IL_01E8;
				case 25:
					goto IL_00F3;
				}
				if (A_0 == null)
				{
					num2 = 20;
					continue;
				}
				spr\u193E spr_u193E = default(spr\u193E);
				sprᱚ.GetTextExtentPoint32(this.ᜈ().ᜏ(), A_0, A_0.Length, out spr_u193E);
				num4 = this.ᜄ((float)spr_u193E.ᜀ);
				ta_TEXT_ALIGN2 = this.ᜈ().ᜌ();
				stringFormat = StringFormat.GenericTypographic.Clone() as StringFormat;
				num2 = 6;
				continue;
				IL_00A5:
				num2 = 7;
				continue;
				IL_00CA:
				ta_TEXT_ALIGN = ta_TEXT_ALIGN2 & TA_TEXT_ALIGN.TA_BASELINE;
				num2 = 11;
				continue;
				IL_00F3:
				ta_TEXT_ALIGN3 = ta_TEXT_ALIGN2 & TA_TEXT_ALIGN.TA_CENTER;
				num2 = 10;
				continue;
				IL_01E8:
				num2 = 2;
			}
			IL_00A0:
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uf681\ue183ﺅﲇ", num));
		}
		}
	}

	// Token: 0x060028D8 RID: 10456 RVA: 0x001F887C File Offset: 0x001F787C
	private new void ᜀ(string A_0, StringFormat A_1, RectangleF A_2, spr\u17F7 A_3, float[] A_4)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			Font font;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 6;
					continue;
				case 1:
				{
					Brush brush = new SolidBrush(this.ᜈ().ᜍ());
					num2 = 15;
					continue;
				}
				case 2:
					goto IL_0702;
				case 3:
					if (A_1 == null)
					{
						num2 = 11;
						continue;
					}
					num2 = 7;
					continue;
				case 4:
					goto IL_015D;
				case 6:
					if (font != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0109;
				case 7:
					if (this.ᜅ != null)
					{
						num2 = 16;
						continue;
					}
					font = this.ᜈ().ᜐ();
					num2 = 4;
					continue;
				case 8:
					if (this.ᜈ().ᜋ() != 0f)
					{
						num2 = 12;
						continue;
					}
					return;
				case 9:
					goto IL_015D;
				case 10:
					goto IL_007D;
				case 11:
					goto IL_0107;
				case 12:
					base.ᜏ().ᜀ(this.ᜈ().ᜆ());
					num2 = 13;
					continue;
				case 13:
					goto IL_0158;
				case 14:
					if (this.ᜈ().ᜑ())
					{
						num2 = 0;
						continue;
					}
					goto IL_0109;
				case 15:
					if (true)
					{
					}
					try
					{
						num2 = 14;
						for (;;)
						{
							bool flag;
							RectangleF rectangleF;
							bool flag2;
							switch (num2)
							{
							case 0:
								goto IL_03EB;
							case 1:
								if (A_1.Alignment != StringAlignment.Near)
								{
									num2 = 12;
									continue;
								}
								goto IL_0370;
							case 2:
							{
								if (this.ᜈ().ᜋ() != 0f)
								{
									num2 = 10;
									continue;
								}
								Brush brush;
								base.ᜏ().ᜀ(A_0, font, brush, A_2, A_1);
								num2 = 33;
								continue;
							}
							case 3:
								goto IL_064C;
							case 4:
								goto IL_064C;
							case 5:
								if ((A_1.FormatFlags & StringFormatFlags.DirectionRightToLeft) == (StringFormatFlags)0)
								{
									num2 = 24;
									continue;
								}
								num2 = 6;
								continue;
							case 6:
								flag = A_1.Alignment == StringAlignment.Near;
								goto IL_0472;
							case 7:
							{
								if (this.ᜈ().ᜋ() != 0f)
								{
									num2 = 25;
									continue;
								}
								Brush brush;
								base.ᜏ().ᜀ(A_0, font, brush, A_2, A_1);
								num2 = 32;
								continue;
							}
							case 8:
								flag = A_1.Alignment == StringAlignment.Far;
								goto IL_0472;
							case 9:
								if ((A_1.FormatFlags & StringFormatFlags.DirectionRightToLeft) != (StringFormatFlags)0)
								{
									num2 = 36;
									continue;
								}
								goto IL_0370;
							case 10:
							{
								Brush brush;
								base.ᜏ().ᜀ(A_0, font, brush, A_2, A_1, this.ᜈ().ᜋ());
								num2 = 18;
								continue;
							}
							case 11:
							{
								Brush brush;
								base.ᜏ().ᜀ(A_0, font, brush, A_2, A_1, this.ᜄ);
								num2 = 27;
								continue;
							}
							case 12:
								num2 = 9;
								continue;
							case 13:
								if (A_1.Alignment == StringAlignment.Center)
								{
									num2 = 26;
									continue;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0402;
								default:
									if (false)
									{
									}
									num2 = 5;
									continue;
								}
								break;
							case 15:
								if (this.ᜄ != 0f)
								{
									num2 = 19;
									continue;
								}
								num2 = 2;
								continue;
							case 16:
								goto IL_0312;
							case 17:
								goto IL_0370;
							case 18:
								goto IL_064C;
							case 19:
							{
								Brush brush;
								base.ᜏ().ᜀ(A_0, font, brush, A_2, A_1, this.ᜄ);
								num2 = 3;
								continue;
							}
							case 20:
								goto IL_0658;
							case 21:
								goto IL_0312;
							case 22:
							{
								float num3;
								rectangleF.X += rectangleF.Width - num3;
								num2 = 21;
								continue;
							}
							case 23:
								A_1.Alignment = (((A_1.FormatFlags & StringFormatFlags.DirectionRightToLeft) != (StringFormatFlags)0) ? StringAlignment.Far : StringAlignment.Near);
								num2 = 17;
								continue;
							case 24:
								num2 = 8;
								continue;
							case 25:
							{
								Brush brush;
								base.ᜏ().ᜀ(A_0, font, brush, A_2, A_1, this.ᜈ().ᜋ());
								num2 = 4;
								continue;
							}
							case 26:
							{
								float num3;
								rectangleF.X += (rectangleF.Width - num3) / 2f;
								A_1.Alignment = StringAlignment.Near;
								num2 = 16;
								continue;
							}
							case 27:
								goto IL_064C;
							case 28:
								if (this.ᜄ != 0f)
								{
									num2 = 11;
									continue;
								}
								num2 = 7;
								continue;
							case 29:
								num2 = 15;
								continue;
							case 30:
								if (flag2)
								{
									num2 = 22;
									continue;
								}
								goto IL_0312;
							case 31:
								num2 = 13;
								continue;
							case 32:
								goto IL_064C;
							case 33:
								goto IL_064C;
							case 34:
								goto IL_03EB;
							case 35:
							{
								int num4;
								if (num4 >= A_4.Length)
								{
									goto IL_0402;
								}
								float num5 = A_4[num4];
								float num3;
								num3 += num5;
								num4++;
								num2 = 34;
								continue;
							}
							case 36:
							{
								float num3 = 0f;
								int num4 = 0;
								num2 = 0;
								continue;
							}
							}
							if (A_4 == null)
							{
								num2 = 29;
								continue;
							}
							rectangleF = A_2;
							num2 = 1;
							continue;
							IL_0312:
							num2 = 23;
							continue;
							IL_0370:
							num2 = 28;
							continue;
							IL_03EB:
							num2 = 35;
							continue;
							IL_0402:
							num2 = 31;
							continue;
							IL_0472:
							flag2 = flag;
							num2 = 30;
							continue;
							IL_064C:
							num2 = 20;
						}
						IL_0658:
						goto IL_01AF;
					}
					finally
					{
						num2 = 0;
						for (;;)
						{
							Brush brush;
							switch (num2)
							{
							case 1:
								((IDisposable)brush).Dispose();
								num2 = 2;
								continue;
							case 2:
								goto IL_0698;
							}
							if (brush == null)
							{
								break;
							}
							num2 = 1;
						}
						IL_0698:;
					}
					goto IL_069B;
					IL_01AF:
					num2 = 8;
					continue;
				case 16:
					goto IL_069B;
				case 17:
					if (font != null)
					{
						num2 = 1;
						continue;
					}
					return;
				}
				if (A_0 == null)
				{
					num2 = 10;
					continue;
				}
				num2 = 3;
				continue;
				IL_0109:
				num2 = 17;
				continue;
				IL_015D:
				num2 = 14;
				continue;
				IL_069B:
				font = this.ᜅ;
				num2 = 9;
			}
			IL_007D:
			throw new ArgumentNullException(PdfNamedAction.b("\uf285\ued87\uf289\uf88b", num));
			IL_0107:
			throw new ArgumentNullException(PdfNamedAction.b("\ue085\ue787\uf889\ue18b\uef8d\ue48f", num));
			IL_0158:
			return;
			IL_0702:
			this.ᜈ().ᜎ().AddString(A_0, font.FontFamily, (int)font.Style, font.SizeInPoints, A_2.Location, A_1);
			return;
		}
		}
	}

	// Token: 0x060028D9 RID: 10457 RVA: 0x001F8FAC File Offset: 0x001F7FAC
	private new MAPPING_MODE ᜂ()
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
		return (MAPPING_MODE)sprᱚ.GetMapMode(this.ᜈ().ᜏ());
	}

	// Token: 0x060028DA RID: 10458 RVA: 0x001F8FFC File Offset: 0x001F7FFC
	private new byte[] ᜀ(IntPtr A_0, int A_1)
	{
		byte[] array;
		for (;;)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				array = new byte[A_1];
				num = 2;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					return array;
				case 1:
					if (true)
					{
					}
					Marshal.Copy(A_0, array, 0, A_1);
					num = 0;
					continue;
				case 2:
					if (A_0 != IntPtr.Zero)
					{
						num = 1;
						continue;
					}
					return array;
				}
				break;
			}
		}
		return array;
	}

	// Token: 0x060028DB RID: 10459 RVA: 0x001F9088 File Offset: 0x001F8088
	private new void ᜀ(int A_0, uint A_1, IntPtr A_2, IntPtr A_3, RectangleF A_4, RectangleF A_5, RASTER_CODE A_6, int A_7)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				Bitmap bitmap = null;
				int num = 12;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						Color color;
						if (color.A != 0)
						{
							goto IL_0236;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E4;
						default:
							if (false)
							{
							}
							num = 22;
							continue;
						}
						break;
					}
					case 1:
						bitmap.Dispose();
						num = 13;
						continue;
					case 2:
						if (A_4.Width > 0f)
						{
							num = 9;
							continue;
						}
						goto IL_02BC;
					case 3:
						if (A_1 > 0U)
						{
							num = 19;
							continue;
						}
						goto IL_02BC;
					case 4:
						if (A_4.Height > 0f)
						{
							num = 20;
							continue;
						}
						goto IL_0264;
					case 5:
						if (bitmap != null)
						{
							num = 1;
							continue;
						}
						return;
					case 6:
						if (this.ᜈ().ᜅ() is SolidBrush)
						{
							num = 17;
							continue;
						}
						goto IL_0236;
					case 7:
						goto IL_0123;
					case 8:
						num = 3;
						continue;
					case 9:
						num = 10;
						continue;
					case 10:
						if (A_4.Height > 0f)
						{
							num = 15;
							continue;
						}
						goto IL_02BC;
					case 11:
					{
						sprᠳ sprᠳ = new sprᠳ(A_4.Location.Y, A_4.Height);
						this.ᜆ().ᜂ(sprᠳ);
						goto IL_00E4;
					}
					case 12:
						if (A_0 > 0)
						{
							num = 8;
							continue;
						}
						goto IL_02BC;
					case 13:
						return;
					case 14:
						goto IL_02BC;
					case 15:
						bitmap = this.ᜁ(A_0, A_1, A_2, A_3, A_7);
						num = 14;
						continue;
					case 16:
					{
						PointF location;
						if (location.Y != 0f)
						{
							num = 11;
							continue;
						}
						goto IL_0264;
					}
					case 17:
					{
						Color color = (this.ᜈ().ᜅ() as SolidBrush).Color;
						num = 0;
						continue;
					}
					case 18:
						goto IL_0123;
					case 19:
						if (true)
						{
						}
						num = 2;
						continue;
					case 20:
					{
						PointF location = A_4.Location;
						num = 16;
						continue;
					}
					case 21:
						goto IL_0264;
					case 22:
						base.ᜏ().ᜀ(bitmap, A_4, A_5, GraphicsUnit.Pixel);
						num = 7;
						continue;
					}
					break;
					IL_00E4:
					num = 21;
					continue;
					IL_0123:
					num = 5;
					continue;
					IL_0236:
					base.ᜏ().ᜀ(bitmap, this.ᜈ().ᜅ(), A_4, A_5, (uint)A_6);
					num = 18;
					continue;
					IL_0264:
					num = 6;
					continue;
					IL_02BC:
					num = 4;
				}
			}
			return;
		}
	}

	// Token: 0x060028DC RID: 10460 RVA: 0x001F937C File Offset: 0x001F837C
	private new float ᜀ(spr\u238A A_0)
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
		float num = A_0.ᜀ.ᜁ;
		double num2 = (double)num;
		double num3 = Math.Asin(num2);
		return (float)(num3 * 180.0 / 3.141592653589793);
	}

	// Token: 0x0400205F RID: 8287
	private new const int ᜀ = 72;

	// Token: 0x04002060 RID: 8288
	internal new const float ᜁ = 180f;

	// Token: 0x04002061 RID: 8289
	private new sprᱞ ᜂ;

	// Token: 0x04002062 RID: 8290
	private new MetafileType ᜃ;

	// Token: 0x04002063 RID: 8291
	internal new float ᜄ;

	// Token: 0x04002064 RID: 8292
	private new Font ᜅ;
}
