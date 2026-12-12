using System;
using System.Collections;
using System.Drawing;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x02000A4C RID: 2636
internal class spr\u1D50
{
	// Token: 0x06005141 RID: 20801 RVA: 0x00418B84 File Offset: 0x00417B84
	public spr\u1D50(spr\u2002 A_0, SizeF A_1, sprὯ A_2, sprά A_3)
	{
		this.ᜀ = A_2;
		this.ᜁ = new sprᱤ(A_0, A_1, true);
		this.ᜁ.ᜎ();
		this.ᜂ = A_3;
	}

	// Token: 0x06005142 RID: 20802 RVA: 0x00418BC0 File Offset: 0x00417BC0
	public spr\u24A6 ᜫ()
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
		return ((sprᱤ)this.ᜁ).ᜍ();
	}

	// Token: 0x06005143 RID: 20803 RVA: 0x00418C0C File Offset: 0x00417C0C
	public spr\u24A6 ᜪ()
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
		return ((sprᱤ)this.ᜁ).ᜌ();
	}

	// Token: 0x06005144 RID: 20804 RVA: 0x00418C58 File Offset: 0x00417C58
	public bool ᜬ()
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
		return this.ᜃ;
	}

	// Token: 0x06005145 RID: 20805 RVA: 0x00418C9C File Offset: 0x00417C9C
	private sprᜋ ᜩ()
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
		return this.ᜁ.ᜏ();
	}

	// Token: 0x06005146 RID: 20806 RVA: 0x00418CE4 File Offset: 0x00417CE4
	private spr\u2409 ᜨ()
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
		return this.ᜁ.ᜏ().ᜁ();
	}

	// Token: 0x06005147 RID: 20807 RVA: 0x00418D30 File Offset: 0x00417D30
	private sprᢎ ᜧ()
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
		return this.ᜁ.ᜏ().ᜄ();
	}

	// Token: 0x06005148 RID: 20808 RVA: 0x00418D7C File Offset: 0x00417D7C
	public void ᜭ()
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
		((sprᱤ)this.ᜁ).ᜋ();
	}

	// Token: 0x06005149 RID: 20809 RVA: 0x00418DC8 File Offset: 0x00417DC8
	public void ᜂ(GdiEmfRecordType A_0)
	{
		switch (0)
		{
		default:
		{
			for (;;)
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0507;
					case 1:
						goto IL_0662;
					case 2:
						num = 1;
						continue;
					case 3:
						switch (A_0)
						{
						case GdiEmfRecordType.EmfPolyBezier:
							goto IL_0381;
						case GdiEmfRecordType.EmfPolygon:
							goto IL_064C;
						case GdiEmfRecordType.EmfPolyline:
							goto IL_062E;
						case GdiEmfRecordType.EmfPolyBezierTo:
							goto IL_0379;
						case GdiEmfRecordType.EmfPolylineTo:
							goto IL_033A;
						case GdiEmfRecordType.EmfPolyPolyline:
							goto IL_055A;
						case GdiEmfRecordType.EmfPolyPolygon:
							goto IL_04BB;
						case GdiEmfRecordType.EmfSetWindowExtEx:
							goto IL_0491;
						case GdiEmfRecordType.EmfSetWindowOrgEx:
							goto IL_03F5;
						case GdiEmfRecordType.EmfSetViewportExtEx:
							goto IL_0305;
						case GdiEmfRecordType.EmfSetViewportOrgEx:
							goto IL_0277;
						case GdiEmfRecordType.EmfSetBrushOrgEx:
						case GdiEmfRecordType.EmfSetArcDirection:
						case GdiEmfRecordType.EmfSetMiterLimit:
						case GdiEmfRecordType.EmfFlattenPath:
						case GdiEmfRecordType.EmfWidenPath:
						case GdiEmfRecordType.EmfAbortPath:
						case GdiEmfRecordType.EmfGdiComment:
						case GdiEmfRecordType.EmfCreateColorSpace:
						case GdiEmfRecordType.EmfPixelFormat:
						case GdiEmfRecordType.EmfForceUFIMapping:
						case GdiEmfRecordType.EmfSetTextJustification:
						case GdiEmfRecordType.EmfColorMatchToTargetW:
						case GdiEmfRecordType.EmfCreateColorSpaceW:
							goto IL_063D;
						case GdiEmfRecordType.EmfEOF:
						case GdiEmfRecordType.EmfSetMapperFlags:
						case GdiEmfRecordType.EmfSetColorAdjustment:
						case GdiEmfRecordType.EmfSelectPalette:
						case GdiEmfRecordType.EmfSetPaletteEntries:
						case GdiEmfRecordType.EmfResizePalette:
						case GdiEmfRecordType.EmfRealizePalette:
						case GdiEmfRecordType.EmfReserved_069:
						case GdiEmfRecordType.EmfSetColorSpace:
						case GdiEmfRecordType.EmfDeleteColorSpace:
						case GdiEmfRecordType.EmfGLSRecord:
						case GdiEmfRecordType.EmfGLSBoundedRecord:
						case GdiEmfRecordType.EmfDrawEscape:
						case GdiEmfRecordType.EmfExtEscape:
						case GdiEmfRecordType.EmfStartDoc:
						case GdiEmfRecordType.EmfNamedEscape:
						case GdiEmfRecordType.EmfColorCorrectPalette:
						case GdiEmfRecordType.EmfSetICMProfileA:
						case GdiEmfRecordType.EmfSetICMProfileW:
						case GdiEmfRecordType.EmfSetLayout:
						case GdiEmfRecordType.EmfReserved_117:
						case GdiEmfRecordType.EmfSetLinkedUFIs:
							goto IL_0662;
						case GdiEmfRecordType.EmfSetPixelV:
							goto IL_0390;
						case GdiEmfRecordType.EmfSetMapMode:
							goto IL_024C;
						case GdiEmfRecordType.EmfSetBkMode:
							goto IL_0569;
						case GdiEmfRecordType.EmfSetPolyFillMode:
							goto IL_048A;
						case GdiEmfRecordType.EmfSetROP2:
							goto IL_0469;
						case GdiEmfRecordType.EmfSetStretchBltMode:
							goto IL_03DF;
						case GdiEmfRecordType.EmfSetTextAlign:
							goto IL_02B1;
						case GdiEmfRecordType.EmfSetTextColor:
							goto IL_05E4;
						case GdiEmfRecordType.EmfSetBkColor:
							goto IL_0321;
						case GdiEmfRecordType.EmfOffsetClipRgn:
							goto IL_0599;
						case GdiEmfRecordType.EmfMoveToEx:
							goto IL_0617;
						case GdiEmfRecordType.EmfSetMetaRgn:
							goto IL_0419;
						case GdiEmfRecordType.EmfExcludeClipRect:
							goto IL_05B0;
						case GdiEmfRecordType.EmfIntersectClipRect:
							goto IL_043C;
						case GdiEmfRecordType.EmfScaleViewportExtEx:
							goto IL_05FB;
						case GdiEmfRecordType.EmfScaleWindowExtEx:
							goto IL_0420;
						case GdiEmfRecordType.EmfSaveDC:
							goto IL_03BD;
						case GdiEmfRecordType.EmfRestoreDC:
							num = 4;
							continue;
						case GdiEmfRecordType.EmfSetWorldTransform:
							goto IL_054C;
						case GdiEmfRecordType.EmfModifyWorldTransform:
							goto IL_0654;
						case GdiEmfRecordType.EmfSelectObject:
							goto IL_0580;
						case GdiEmfRecordType.EmfCreatePen:
							goto IL_045A;
						case GdiEmfRecordType.EmfCreateBrushIndirect:
							goto IL_04CD;
						case GdiEmfRecordType.EmfDeleteObject:
							goto IL_034A;
						case GdiEmfRecordType.EmfAngleArc:
						case GdiEmfRecordType.EmfExtFloodFill:
						case GdiEmfRecordType.EmfMaskBlt:
						case GdiEmfRecordType.EmfPlgBlt:
						case GdiEmfRecordType.EmfSetDIBitsToDevice:
						case GdiEmfRecordType.EmfSmallTextOut:
						case GdiEmfRecordType.EmfAlphaBlend:
						case GdiEmfRecordType.EmfTransparentBlt:
						case GdiEmfRecordType.EmfGradientFill:
							goto IL_02C8;
						case GdiEmfRecordType.EmfEllipse:
							goto IL_05C7;
						case GdiEmfRecordType.EmfRectangle:
							goto IL_039E;
						case GdiEmfRecordType.EmfRoundRect:
							goto IL_0553;
						case GdiEmfRecordType.EmfArc:
							goto IL_0268;
						case GdiEmfRecordType.EmfChord:
							goto IL_02F7;
						case GdiEmfRecordType.EmfPie:
							goto IL_0389;
						case GdiEmfRecordType.EmfCreatePalette:
							goto IL_050C;
						case GdiEmfRecordType.EmfLineTo:
							goto IL_029A;
						case GdiEmfRecordType.EmfArcTo:
							goto IL_03E6;
						case GdiEmfRecordType.EmfPolyDraw:
							goto IL_0363;
						case GdiEmfRecordType.EmfBeginPath:
							goto IL_0562;
						case GdiEmfRecordType.EmfEndPath:
							goto IL_0270;
						case GdiEmfRecordType.EmfCloseFigure:
							goto IL_0636;
						case GdiEmfRecordType.EmfFillPath:
							goto IL_04AD;
						case GdiEmfRecordType.EmfStrokeAndFillPath:
							goto IL_05DD;
						case GdiEmfRecordType.EmfStrokePath:
							goto IL_065B;
						case GdiEmfRecordType.EmfSelectClipPath:
							goto IL_04D4;
						case GdiEmfRecordType.EmfFillRgn:
							goto IL_0245;
						case GdiEmfRecordType.EmfFrameRgn:
							goto IL_036B;
						case GdiEmfRecordType.EmfInvertRgn:
							goto IL_0237;
						case GdiEmfRecordType.EmfPaintRgn:
							goto IL_02FE;
						case GdiEmfRecordType.EmfExtSelectClipRgn:
							goto IL_0645;
						case GdiEmfRecordType.EmfBitBlt:
							goto IL_03EE;
						case GdiEmfRecordType.EmfStretchBlt:
							goto IL_0397;
						case GdiEmfRecordType.EmfStretchDIBits:
							goto IL_05CE;
						case GdiEmfRecordType.EmfExtCreateFontIndirect:
							goto IL_0545;
						case GdiEmfRecordType.EmfExtTextOutA:
							goto IL_0453;
						case GdiEmfRecordType.EmfExtTextOutW:
							goto IL_02F0;
						case GdiEmfRecordType.EmfPolyBezier16:
							goto IL_0411;
						case GdiEmfRecordType.EmfPolygon16:
							goto IL_03B5;
						case GdiEmfRecordType.EmfPolyline16:
							goto IL_03D7;
						case GdiEmfRecordType.EmfPolyBezierTo16:
							goto IL_05D5;
						case GdiEmfRecordType.EmfPolylineTo16:
							goto IL_0342;
						case GdiEmfRecordType.EmfPolyPolyline16:
							goto IL_051A;
						case GdiEmfRecordType.EmfPolyPolygon16:
							goto IL_02D7;
						case GdiEmfRecordType.EmfPolyDraw16:
							goto IL_0461;
						case GdiEmfRecordType.EmfCreateMonoBrush:
							goto IL_0293;
						case GdiEmfRecordType.EmfCreateDIBPatternBrushPt:
							goto IL_023E;
						case GdiEmfRecordType.EmfExtCreatePen:
							goto IL_04B4;
						case GdiEmfRecordType.EmfPolyTextOutA:
							goto IL_0522;
						case GdiEmfRecordType.EmfPolyTextOutW:
							goto IL_0513;
						case GdiEmfRecordType.EmfSetICMMode:
							goto IL_0372;
						default:
							num = 2;
							continue;
						}
						break;
					case 4:
						if (this.ᜄ > 0)
						{
							num = 0;
							continue;
						}
						return;
					case 5:
						return;
					}
					break;
					IL_0662:
					this.ᜀ(A_0);
					num = 5;
				}
			}
			IL_0237:
			this.\u1717();
			return;
			IL_023E:
			this.ᜅ();
			return;
			IL_0245:
			this.\u1719();
			return;
			IL_024C:
			this.ᜨ().ᜌ().ᜀ((GdiMapMode)this.ᜀ.ReadInt32());
			return;
			IL_0268:
			this.ᜂ(GdiPolyType.Default);
			return;
			IL_0270:
			this.ᜟ();
			return;
			IL_0277:
			this.ᜨ().ᜌ().ᜁ(this.ᜀ.ᜂ());
			return;
			IL_0293:
			this.ᜄ();
			return;
			IL_029A:
			this.ᜩ().ᜁ(this.ᜀ.ᜂ());
			return;
			IL_02B1:
			this.ᜨ().ᜀ((GdiTextAlign)this.ᜀ.ReadInt32());
			return;
			IL_02C8:
			this.ᜁ(A_0);
			this.ᜃ = true;
			return;
			IL_02D7:
			this.ᜄ(GdiPolyType.Poly16);
			return;
			IL_02F0:
			this.ᜎ();
			return;
			IL_02F7:
			this.ᜈ();
			return;
			IL_02FE:
			this.\u1716();
			return;
			IL_0305:
			this.ᜨ().ᜌ().ᜀ(this.ᜀ.ᜅ());
			return;
			IL_0321:
			spr\u2262 spr_u = this.ᜀ.ᜁ();
			this.ᜨ().ᜁ(spr_u);
			return;
			IL_033A:
			this.ᜈ(GdiPolyType.PolyTo);
			return;
			IL_0342:
			this.ᜈ(GdiPolyType.Poly16 | GdiPolyType.PolyTo);
			return;
			IL_034A:
			int num2 = this.ᜀ.ReadInt32();
			this.ᜧ().ᜂ(num2);
			return;
			IL_0363:
			this.ᜃ(GdiPolyType.Default);
			return;
			IL_036B:
			this.\u1718();
			return;
			IL_0372:
			this.\u171A();
			return;
			IL_0379:
			this.ᜇ(GdiPolyType.PolyTo);
			return;
			IL_0381:
			this.ᜇ(GdiPolyType.Default);
			return;
			IL_0389:
			this.ᜇ();
			return;
			IL_0390:
			this.ᜊ();
			return;
			IL_0397:
			this.ᜤ();
			return;
			IL_039E:
			this.ᜁ.ᜂ(this.ᜀ.ᜌ());
			return;
			IL_03B5:
			this.ᜅ(GdiPolyType.Poly16);
			return;
			IL_03BD:
			this.ᜩ().ᜃ();
			this.ᜄ++;
			return;
			IL_03D7:
			this.ᜈ(GdiPolyType.Poly16);
			return;
			IL_03DF:
			this.ᜣ();
			return;
			IL_03E6:
			this.ᜂ(GdiPolyType.PolyTo);
			return;
			IL_03EE:
			this.ᜥ();
			return;
			IL_03F5:
			this.ᜨ().ᜌ().ᜀ(this.ᜀ.ᜂ());
			return;
			IL_0411:
			this.ᜇ(GdiPolyType.Poly16);
			return;
			IL_0419:
			this.\u1712();
			return;
			IL_0420:
			this.ᜨ().ᜌ().ᜂ(this.ᜀ.ᜎ());
			return;
			IL_043C:
			this.ᜨ().ᜀ(this.ᜀ.ᜌ());
			return;
			IL_0453:
			this.ᜏ();
			return;
			IL_045A:
			this.ᜂ();
			return;
			IL_0461:
			this.ᜃ(GdiPolyType.Poly16);
			return;
			IL_0469:
			this.ᜐ();
			return;
			IL_048A:
			this.ᜑ();
			return;
			IL_0491:
			this.ᜨ().ᜌ().ᜁ(this.ᜀ.ᜅ());
			return;
			IL_04AD:
			this.\u171D();
			return;
			IL_04B4:
			this.ᜁ();
			return;
			IL_04BB:
			this.ᜄ(GdiPolyType.Default);
			return;
			IL_04CD:
			this.ᜆ();
			return;
			IL_04D4:
			if (true)
			{
			}
			this.\u1713();
			return;
			IL_0507:
			this.ᜄ--;
			this.ᜩ().ᜀ();
			return;
			IL_050C:
			this.ᜀ();
			return;
			IL_0513:
			this.ᜍ();
			return;
			IL_051A:
			this.ᜆ(GdiPolyType.Poly16);
			return;
			IL_0522:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0562:
				this.ᜠ();
				return;
			default:
				if (false)
				{
				}
				this.ᜌ();
				return;
			}
			IL_0545:
			this.ᜃ();
			return;
			IL_054C:
			this.ᜡ();
			return;
			IL_0553:
			this.ᜋ();
			return;
			IL_055A:
			this.ᜆ(GdiPolyType.Default);
			return;
			IL_0569:
			this.ᜨ().ᜀ((GdiBackgroundMode)this.ᜀ.ReadInt32());
			return;
			IL_0580:
			int num3 = this.ᜀ.ReadInt32();
			this.ᜨ().ᜁ(num3);
			return;
			IL_0599:
			this.ᜨ().ᜁ(this.ᜀ.ᜅ());
			return;
			IL_05B0:
			this.ᜨ().ᜁ(this.ᜀ.ᜌ());
			return;
			IL_05C7:
			this.ᜉ();
			return;
			IL_05CE:
			this.ᜦ();
			return;
			IL_05D5:
			this.ᜇ(GdiPolyType.Poly16 | GdiPolyType.PolyTo);
			return;
			IL_05DD:
			this.\u171B();
			return;
			IL_05E4:
			this.ᜨ().ᜀ(this.ᜀ.ᜁ());
			return;
			IL_05FB:
			this.ᜨ().ᜌ().ᜀ(this.ᜀ.ᜎ());
			return;
			IL_0617:
			this.ᜩ().ᜀ(this.ᜀ.ᜂ());
			return;
			IL_062E:
			this.ᜈ(GdiPolyType.Default);
			return;
			IL_0636:
			this.\u171E();
			return;
			IL_063D:
			this.ᜁ(A_0);
			return;
			IL_0645:
			this.\u1714();
			return;
			IL_064C:
			this.ᜅ(GdiPolyType.Default);
			return;
			IL_0654:
			this.ᜢ();
			return;
			IL_065B:
			this.\u171C();
			return;
		}
		}
	}

	// Token: 0x0600514A RID: 20810 RVA: 0x0041944C File Offset: 0x0041844C
	private void ᜁ(GdiEmfRecordType A_0)
	{
		int num = 2;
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
		this.ᜂ.ᜀ(WarningTypeCore.DataLoss, WarningSourceCore.Metafile, PdfNamedAction.b("ꝿ女뒃ﮅ꾇ꪉﺋ\ueb8d\uf38f\ufd91\ue693\uf295뢗\uf399\uef9b뺝캟춡킣蚥\udba7\udfa9\udcab\udead\udfaf삱삳펵\udcb7钹", num), text);
	}

	// Token: 0x0600514B RID: 20811 RVA: 0x004194B4 File Offset: 0x004184B4
	private void ᜀ(GdiEmfRecordType A_0)
	{
		int num = 9;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		this.ᜂ.ᜀ(WarningTypeCore.UnexpectedContent, WarningSourceCore.Metafile, PdfNamedAction.b("햆\uec88\ue88a\ue28cﶎ\uf590뎒\ue294ﺖ\ued98\uf39a붜뢞\udaa0鎢\ud8a4肦覨\udfaa풬\udfae풰鎲\udcb4쒶馸햺튼쮾\ue1c0냂냄럆마\ua4ca뿌믎듐럒ﯔ", num), (int)A_0);
	}

	// Token: 0x0600514C RID: 20812 RVA: 0x0041951C File Offset: 0x0041851C
	private void ᜦ()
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
		this.ᜀ.ᜌ();
		int num = this.ᜀ.ReadInt32();
		int num2 = this.ᜀ.ReadInt32();
		int num3 = this.ᜀ.ReadInt32();
		int num4 = this.ᜀ.ReadInt32();
		int num5 = this.ᜀ.ReadInt32();
		int num6 = this.ᜀ.ReadInt32();
		this.ᜀ.ReadInt32();
		int num7 = this.ᜀ.ReadInt32();
		this.ᜀ.ReadInt32();
		int num8 = this.ᜀ.ReadInt32();
		this.ᜀ.ReadInt32();
		GdiTernaryRasterOperation gdiTernaryRasterOperation = (GdiTernaryRasterOperation)this.ᜀ.ReadInt32();
		int num9 = this.ᜀ.ReadInt32();
		int num10 = this.ᜀ.ReadInt32();
		RectangleF rectangleF = new RectangleF((float)num3, (float)num4, (float)num5, (float)num6);
		RectangleF rectangleF2 = new RectangleF((float)num, (float)num2, (float)num9, (float)num10);
		this.ᜀ(rectangleF, rectangleF2, gdiTernaryRasterOperation, new spr\u25FD(), num7, num8);
	}

	// Token: 0x0600514D RID: 20813 RVA: 0x0041964C File Offset: 0x0041864C
	private void ᜥ()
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
		this.ᜀ(false);
	}

	// Token: 0x0600514E RID: 20814 RVA: 0x00419690 File Offset: 0x00418690
	private void ᜤ()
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
		this.ᜀ(true);
	}

	// Token: 0x0600514F RID: 20815 RVA: 0x004196D4 File Offset: 0x004186D4
	private void ᜀ(bool A_0)
	{
		switch (0)
		{
		default:
		{
			int num;
			int num2;
			int num3;
			int num4;
			GdiTernaryRasterOperation gdiTernaryRasterOperation;
			int num5;
			int num6;
			spr\u25FD spr_u25FD;
			int num7;
			int num8;
			int num9;
			int num10;
			for (;;)
			{
				this.ᜀ.ᜌ();
				num = this.ᜀ.ReadInt32();
				num2 = this.ᜀ.ReadInt32();
				num3 = this.ᜀ.ReadInt32();
				num4 = this.ᜀ.ReadInt32();
				gdiTernaryRasterOperation = (GdiTernaryRasterOperation)this.ᜀ.ReadInt32();
				num5 = this.ᜀ.ReadInt32();
				num6 = this.ᜀ.ReadInt32();
				spr_u25FD = this.ᜀ.ᜈ();
				this.ᜀ.ᜁ();
				this.ᜀ.ReadInt32();
				this.ᜀ.ReadInt32();
				num7 = this.ᜀ.ReadInt32();
				this.ᜀ.ReadInt32();
				num8 = this.ᜀ.ReadInt32();
				num9 = num3;
				num10 = num4;
				if (true)
				{
				}
				int num11 = 1;
				for (;;)
				{
					switch (num11)
					{
					case 0:
						num9 = this.ᜀ.ReadInt32();
						num10 = this.ᜀ.ReadInt32();
						num11 = 2;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0154;
						default:
							if (false)
							{
							}
							if (A_0)
							{
								num11 = 0;
								continue;
							}
							goto IL_0156;
						}
						break;
					case 2:
						goto IL_0154;
					}
					break;
				}
			}
			IL_0154:
			IL_0156:
			RectangleF rectangleF = new RectangleF((float)num5, (float)num6, (float)num9, (float)num10);
			RectangleF rectangleF2 = new RectangleF((float)num, (float)num2, (float)num3, (float)num4);
			this.ᜀ(rectangleF, rectangleF2, gdiTernaryRasterOperation, spr_u25FD, num7, num8);
			return;
		}
		}
	}

	// Token: 0x06005150 RID: 20816 RVA: 0x0041986C File Offset: 0x0041886C
	private void ᜀ(RectangleF A_0, RectangleF A_1, GdiTernaryRasterOperation A_2, spr\u25FD A_3, int A_4, int A_5)
	{
		for (;;)
		{
			bool flag = A_5 > 0;
			int num = 24;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_2 != GdiTernaryRasterOperation.D)
					{
						num = 8;
						continue;
					}
					return;
				case 1:
					num = 12;
					continue;
				case 2:
					goto IL_00B7;
				case 3:
					if (A_2 != GdiTernaryRasterOperation.SrcPaint)
					{
						num = 11;
						continue;
					}
					goto IL_01C8;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02B8;
					default:
						if (false)
						{
						}
						num = 25;
						continue;
					}
					break;
				case 5:
					return;
				case 6:
					if (A_2 != GdiTernaryRasterOperation.SrcCopy)
					{
						num = 14;
						continue;
					}
					num = 16;
					continue;
				case 7:
					if (A_2 != GdiTernaryRasterOperation.SrcInvert)
					{
						num = 1;
						continue;
					}
					goto IL_01C8;
				case 8:
					num = 6;
					continue;
				case 9:
					num = 0;
					continue;
				case 10:
					goto IL_01E9;
				case 11:
					num = 23;
					continue;
				case 12:
					if (A_2 != GdiTernaryRasterOperation.SrcAnd)
					{
						num = 4;
						continue;
					}
					goto IL_01C8;
				case 13:
					num = 20;
					continue;
				case 14:
					num = 10;
					continue;
				case 15:
					goto IL_02B8;
				case 16:
					if (flag)
					{
						num = 2;
						continue;
					}
					return;
				case 17:
					if (A_2 <= GdiTernaryRasterOperation.SrcCopy)
					{
						num = 9;
						continue;
					}
					num = 3;
					continue;
				case 18:
					num = 7;
					continue;
				case 19:
					goto IL_01E9;
				case 20:
					if (A_2 != GdiTernaryRasterOperation.SrcErase)
					{
						num = 18;
						continue;
					}
					goto IL_01C8;
				case 21:
					goto IL_01E4;
				case 22:
					if (flag)
					{
						num = 21;
						continue;
					}
					return;
				case 23:
					if (A_2 != GdiTernaryRasterOperation.PatCopy)
					{
						num = 15;
						continue;
					}
					goto IL_0183;
				case 24:
					if (A_2 <= GdiTernaryRasterOperation.SrcAnd)
					{
						num = 13;
						continue;
					}
					if (true)
					{
					}
					num = 17;
					continue;
				case 25:
					goto IL_01E9;
				}
				break;
				IL_01C8:
				num = 22;
				continue;
				IL_01E9:
				this.ᜀ(A_2);
				num = 5;
				continue;
				IL_02B8:
				num = 19;
			}
		}
		IL_00B7:
		this.ᜁ.ᜀ(A_0, A_1, A_3, spr\u2075.ᜀ(this.ᜀ, A_4, A_5));
		return;
		IL_0183:
		this.ᜁ.ᜁ(A_1);
		return;
		IL_01E4:
		this.ᜁ.ᜀ(A_0, A_1, A_3, spr\u2075.ᜀ(this.ᜀ, A_4, A_5));
		this.ᜀ(A_2);
	}

	// Token: 0x06005151 RID: 20817 RVA: 0x00419B44 File Offset: 0x00418B44
	private void ᜀ(GdiTernaryRasterOperation A_0)
	{
		int num = 19;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜂ.ᜀ(WarningTypeCore.UnexpectedContent, WarningSourceCore.Metafile, PdfNamedAction.b("\uea90ꎒ\ue894랖\ueb98漢\uee9c\ueb9e쒠톢薤좦\ud9a8캪\udfac캮얰\udab2\udab4\ud9b6馸튺캼龾꿀곂뇄\ue7c6뫈뻊뷌뿎뻐ꇒꇔ닖뷘\uf5da", num), spr\u261D.ᜀ(A_0));
		this.ᜃ = true;
	}

	// Token: 0x06005152 RID: 20818 RVA: 0x00419BB0 File Offset: 0x00418BB0
	private void ᜣ()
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
		this.ᜨ().ᜀ((GdiStretchBltMode)this.ᜀ.ReadInt32());
	}

	// Token: 0x06005153 RID: 20819 RVA: 0x00419C04 File Offset: 0x00418C04
	private void ᜢ()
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
		spr\u25FD spr_u25FD = this.ᜀ.ᜈ();
		GdiTransformMode gdiTransformMode = (GdiTransformMode)this.ᜀ.ReadInt32();
		this.ᜨ().ᜌ().ᜀ(spr_u25FD, gdiTransformMode);
		this.ᜁ.ᜀ();
	}

	// Token: 0x06005154 RID: 20820 RVA: 0x00419C74 File Offset: 0x00418C74
	private void ᜡ()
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
		spr\u25FD spr_u25FD = this.ᜀ.ᜈ();
		this.ᜨ().ᜌ().ᜀ(spr_u25FD, GdiTransformMode.Set);
		this.ᜁ.ᜀ();
	}

	// Token: 0x06005155 RID: 20821 RVA: 0x00419CD8 File Offset: 0x00418CD8
	private void ᜠ()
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
		this.ᜁ.ᜁ();
	}

	// Token: 0x06005156 RID: 20822 RVA: 0x00419D20 File Offset: 0x00418D20
	private void ᜟ()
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
		this.ᜁ.ᜅ();
	}

	// Token: 0x06005157 RID: 20823 RVA: 0x00419D68 File Offset: 0x00418D68
	private void \u171E()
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
		this.ᜁ.ᜃ();
	}

	// Token: 0x06005158 RID: 20824 RVA: 0x00419DB0 File Offset: 0x00418DB0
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
		this.ᜁ.ᜂ();
	}

	// Token: 0x06005159 RID: 20825 RVA: 0x00419DF8 File Offset: 0x00418DF8
	private void \u171C()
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
		this.ᜁ.ᜆ();
	}

	// Token: 0x0600515A RID: 20826 RVA: 0x00419E40 File Offset: 0x00418E40
	private void \u171B()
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
		this.ᜁ.ᜄ();
	}

	// Token: 0x0600515B RID: 20827 RVA: 0x00419E88 File Offset: 0x00418E88
	private void \u171A()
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
		this.ᜨ().ᜀ((GdiIcmMode)this.ᜀ.ReadInt32());
	}

	// Token: 0x0600515C RID: 20828 RVA: 0x00419EDC File Offset: 0x00418EDC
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
		this.ᜀ.ᜌ();
		this.ᜀ.ReadInt32();
		int num = this.ᜀ.ReadInt32();
		spr\u25F4 spr_u25F = this.\u1715();
		this.ᜁ.ᜀ(spr_u25F, null, this.ᜨ().ᜃ(num));
	}

	// Token: 0x0600515D RID: 20829 RVA: 0x00419F5C File Offset: 0x00418F5C
	private void \u1718()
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
		this.ᜀ.ᜌ();
		this.ᜀ.ReadInt32();
		int num = this.ᜀ.ReadInt32();
		int num2 = this.ᜀ.ReadInt32();
		this.ᜀ.ReadInt32();
		spr\u23F1 spr_u23F = new spr\u23F1(this.ᜨ().ᜃ(num), (float)num2);
		spr\u25F4 spr_u25F = this.\u1715();
		this.ᜁ.ᜀ(spr_u25F, spr_u23F, null);
	}

	// Token: 0x0600515E RID: 20830 RVA: 0x00419FFC File Offset: 0x00418FFC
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
		this.ᜀ.ᜌ();
		this.ᜀ.ReadInt32();
		spr\u25F4 spr_u25F = this.\u1715();
		this.ᜁ.ᜀ(spr_u25F, new spr\u23F1(spr\u2262.ᜋ), null);
	}

	// Token: 0x0600515F RID: 20831 RVA: 0x0041A070 File Offset: 0x00419070
	private void \u1716()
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
		this.ᜀ.ᜌ();
		this.ᜀ.ReadInt32();
		spr\u25F4 spr_u25F = this.\u1715();
		this.ᜁ.ᜀ(spr_u25F, null, this.ᜨ().\u171B());
	}

	// Token: 0x06005160 RID: 20832 RVA: 0x0041A0E4 File Offset: 0x004190E4
	private spr\u25F4 \u1715()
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
		return spr_u25F;
	}

	// Token: 0x06005161 RID: 20833 RVA: 0x0041A134 File Offset: 0x00419134
	private void \u1714()
	{
		GdiRegionMode gdiRegionMode;
		for (;;)
		{
			int num = this.ᜀ.ReadInt32();
			gdiRegionMode = (GdiRegionMode)this.ᜀ.ReadInt32();
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0054;
				case 1:
					if (num == 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_00A6;
				case 2:
					if (true)
					{
					}
					num2 = 4;
					continue;
				case 3:
					goto IL_0067;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0054;
					default:
						if (false)
						{
						}
						if (gdiRegionMode == GdiRegionMode.Copy)
						{
							num2 = 0;
							continue;
						}
						return;
					}
					break;
				}
				break;
				IL_0054:
				this.ᜨ().\u1719();
				num2 = 3;
			}
		}
		return;
		IL_0067:
		return;
		IL_00A6:
		Region region = spr\u2606.ᜁ(this.ᜀ);
		this.ᜨ().ᜀ(region, gdiRegionMode);
	}

	// Token: 0x06005162 RID: 20834 RVA: 0x0041A200 File Offset: 0x00419200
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
		GdiRegionMode gdiRegionMode = (GdiRegionMode)this.ᜀ.ReadInt32();
		this.ᜁ.ᜀ(gdiRegionMode);
	}

	// Token: 0x06005163 RID: 20835 RVA: 0x0041A254 File Offset: 0x00419254
	private void \u1712()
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
		this.ᜨ().ᜎ();
	}

	// Token: 0x06005164 RID: 20836 RVA: 0x0041A29C File Offset: 0x0041929C
	private void ᜑ()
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
		this.ᜨ().ᜀ((GdiFillMode)this.ᜀ.ReadInt32());
		this.ᜁ.ᜀ(this.ᜨ().ᜅ());
	}

	// Token: 0x06005165 RID: 20837 RVA: 0x0041A304 File Offset: 0x00419304
	private void ᜐ()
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
		this.ᜨ().ᜀ((GdiBinaryRasterOperation)this.ᜀ.ReadUInt32());
	}

	// Token: 0x06005166 RID: 20838 RVA: 0x0041A358 File Offset: 0x00419358
	private void ᜏ()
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
		this.ᜎ();
	}

	// Token: 0x06005167 RID: 20839 RVA: 0x0041A39C File Offset: 0x0041939C
	private void ᜀ(long A_0, GdiGraphicsMode A_1, float A_2, float A_3)
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			PointF pointF;
			string text;
			SizeF[] array2;
			for (;;)
			{
				pointF = this.ᜀ.ᜂ();
				int num = this.ᜀ.ReadInt32();
				int num2 = 9;
				for (;;)
				{
					EmfExtTextOutOptions emfExtTextOutOptions;
					int num4;
					switch (num2)
					{
					case 0:
						goto IL_017E;
					case 1:
						goto IL_00A2;
					case 2:
					{
						RectangleF rectangleF;
						this.ᜨ().ᜀ(rectangleF);
						goto IL_016C;
					}
					case 3:
					{
						int[] array = this.ᜀ.ᜆ(num);
						text = this.ᜀ(array);
						num2 = 5;
						continue;
					}
					case 4:
						if ((emfExtTextOutOptions & EmfExtTextOutOptions.Clipped) != (EmfExtTextOutOptions)0)
						{
							num2 = 2;
							continue;
						}
						goto IL_0201;
					case 5:
						goto IL_00A2;
					case 6:
						if ((emfExtTextOutOptions & EmfExtTextOutOptions.GlyphIndex) != (EmfExtTextOutOptions)0)
						{
							num2 = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_016C;
						default:
							if (false)
							{
							}
							text = this.ᜀ.ᜀ(num);
							num2 = 1;
							continue;
						}
						break;
					case 7:
					{
						RectangleF rectangleF;
						this.ᜁ.ᜀ(rectangleF);
						num2 = 0;
						continue;
					}
					case 8:
						goto IL_0178;
					case 9:
					{
						if (num == 0)
						{
							num2 = 10;
							continue;
						}
						int num3 = this.ᜀ.ReadInt32();
						emfExtTextOutOptions = (EmfExtTextOutOptions)this.ᜀ.ReadInt32();
						RectangleF rectangleF = this.ᜀ.ᜌ();
						num4 = this.ᜀ.ReadInt32();
						this.ᜀ.BaseStream.Position = A_0 + (long)num3;
						num2 = 6;
						continue;
					}
					case 10:
						return;
					case 11:
						if ((emfExtTextOutOptions & EmfExtTextOutOptions.Opaque) != (EmfExtTextOutOptions)0)
						{
							num2 = 7;
							continue;
						}
						goto IL_017E;
					}
					break;
					IL_00A2:
					this.ᜀ.BaseStream.Position = A_0 + (long)num4;
					array2 = this.ᜀ(text, emfExtTextOutOptions);
					this.ᜩ().ᜃ();
					num2 = 11;
					continue;
					IL_016C:
					num2 = 8;
					continue;
					IL_017E:
					num2 = 4;
				}
			}
			return;
			IL_0178:
			IL_0201:
			this.ᜁ.ᜀ(pointF, text, array2, A_1, A_2, A_3);
			this.ᜩ().ᜀ();
			return;
		}
		}
	}

	// Token: 0x06005168 RID: 20840 RVA: 0x0041A5CC File Offset: 0x004195CC
	private string ᜀ(int[] A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 0;
			StringBuilder stringBuilder;
			for (;;)
			{
				switch (num)
				{
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BA;
					default:
						if (false)
						{
						}
						num = 6;
						continue;
					}
					break;
				case 2:
					goto IL_00C8;
				case 3:
					if (true)
					{
					}
					goto IL_00C8;
				case 4:
					num = 9;
					continue;
				case 5:
					goto IL_0141;
				case 6:
				{
					if (this.ᜨ().\u171D().ᜊ()
						.ᜋ() == null)
					{
						num = 5;
						continue;
					}
					spr\u2567 spr_u = this.ᜨ().\u171D().ᜊ()
						.ᜋ();
					stringBuilder = new StringBuilder(A_0.Length);
					int num2 = 0;
					num = 2;
					continue;
				}
				case 7:
					goto IL_00E7;
				case 8:
				{
					int num2;
					if (num2 >= A_0.Length)
					{
						num = 7;
						continue;
					}
					int num3 = A_0[num2];
					spr\u2567 spr_u;
					stringBuilder.Append(sprᝅ.ᜂ(spr_u.ᜁ(num3).ᜁ()));
					num2++;
					num = 3;
					continue;
				}
				case 9:
					if (this.ᜨ().\u171D().ᜊ() != null)
					{
						goto IL_00BA;
					}
					goto IL_0096;
				}
				if (this.ᜨ().\u171D() != null)
				{
					num = 4;
					continue;
				}
				break;
				IL_00BA:
				num = 1;
				continue;
				IL_00C8:
				num = 8;
			}
			IL_0096:
			return string.Empty;
			IL_00E7:
			return stringBuilder.ToString();
			IL_0141:
			goto IL_0096;
		}
		}
	}

	// Token: 0x06005169 RID: 20841 RVA: 0x0041A75C File Offset: 0x0041975C
	private SizeF[] ᜀ(string A_0, EmfExtTextOutOptions A_1)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0155;
		}
		if (false)
		{
		}
		ArrayList arrayList;
		switch (0)
		{
		default:
		{
			arrayList = new ArrayList();
			IEnumerator enumerator = new spr\u2333(A_0).ᜂ();
			try
			{
				int num = 7;
				for (;;)
				{
					SizeF sizeF;
					switch (num)
					{
					case 0:
					{
						int num2;
						if (sprᝅ.ᜀ(num2))
						{
							num = 2;
							continue;
						}
						goto IL_00E4;
					}
					case 2:
						sizeF += this.ᜀ(A_1);
						num = 6;
						continue;
					case 3:
						goto IL_010B;
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num = 5;
							continue;
						}
						int num2 = (int)enumerator.Current;
						sizeF = this.ᜀ(A_1);
						num = 0;
						continue;
					}
					case 5:
						num = 3;
						continue;
					case 6:
						goto IL_00E4;
					}
					IL_00AC:
					num = 4;
					continue;
					goto IL_00AC;
					IL_00E4:
					arrayList.Add(sizeF);
					num = 1;
				}
				IL_010B:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							disposable.Dispose();
							num = 2;
							continue;
						case 1:
							if (disposable != null)
							{
								num = 0;
								continue;
							}
							goto IL_0154;
						case 2:
							goto IL_0152;
						}
						break;
					}
				}
				IL_0152:
				IL_0154:;
			}
			break;
		}
		}
		IL_0155:
		if (true)
		{
		}
		return (SizeF[])arrayList.ToArray(typeof(SizeF));
	}

	// Token: 0x0600516A RID: 20842 RVA: 0x0041A8EC File Offset: 0x004198EC
	private SizeF ᜀ(EmfExtTextOutOptions A_0)
	{
		int num;
		for (;;)
		{
			if (true)
			{
			}
			num = this.ᜀ.ReadInt32();
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = -num;
					num2 = 1;
					continue;
				case 1:
					goto IL_005E;
				case 2:
					goto IL_005B;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_00B4;
					}
					break;
				case 4:
					if ((A_0 & EmfExtTextOutOptions.RtlReading) != (EmfExtTextOutOptions)0)
					{
						num2 = 0;
						continue;
					}
					goto IL_005E;
				case 5:
					if ((A_0 & EmfExtTextOutOptions.Pdy) == (EmfExtTextOutOptions)0)
					{
						num2 = 6;
						continue;
					}
					num2 = 3;
					continue;
				case 6:
					num2 = 2;
					continue;
				}
				break;
				IL_005E:
				num2 = 5;
			}
		}
		IL_005B:
		int num3 = 0;
		goto IL_00C8;
		IL_00B4:
		if (false)
		{
		}
		num3 = -this.ᜀ.ReadInt32();
		IL_00C8:
		int num4 = num3;
		return new SizeF((float)num, (float)num4);
	}

	// Token: 0x0600516B RID: 20843 RVA: 0x0041A9CC File Offset: 0x004199CC
	private void ᜎ()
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
		long num = this.ᜀ.BaseStream.Position - 8L;
		this.ᜀ.ᜌ();
		GdiGraphicsMode gdiGraphicsMode = (GdiGraphicsMode)this.ᜀ.ReadInt32();
		float num2 = this.ᜀ.ReadSingle();
		float num3 = this.ᜀ.ReadSingle();
		this.ᜀ(num, gdiGraphicsMode, num2, num3);
	}

	// Token: 0x0600516C RID: 20844 RVA: 0x0041AA58 File Offset: 0x00419A58
	private void ᜍ()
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
		this.ᜌ();
	}

	// Token: 0x0600516D RID: 20845 RVA: 0x0041AA9C File Offset: 0x00419A9C
	private void ᜌ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				long num = this.ᜀ.BaseStream.Position - 8L;
				this.ᜀ.ᜌ();
				GdiGraphicsMode gdiGraphicsMode = (GdiGraphicsMode)this.ᜀ.ReadInt32();
				float num2 = this.ᜀ.ReadSingle();
				float num3 = this.ᜀ.ReadSingle();
				int num4 = this.ᜀ.ReadInt32();
				int num5 = 0;
				int num6 = 3;
				for (;;)
				{
					switch (num6)
					{
					case 0:
						return;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							if (num5 >= num4)
							{
								num6 = 0;
								continue;
							}
							this.ᜀ(num, gdiGraphicsMode, num2, num3);
							num5++;
							num6 = 2;
							continue;
						}
						break;
					case 2:
						goto IL_0086;
					case 3:
						goto IL_0086;
					}
					break;
					IL_0086:
					num6 = 1;
				}
			}
			return;
		}
	}

	// Token: 0x0600516E RID: 20846 RVA: 0x0041AB98 File Offset: 0x00419B98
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
		RectangleF rectangleF = this.ᜀ.ᜌ();
		SizeF sizeF = this.ᜀ.ᜅ();
		this.ᜁ.ᜀ(rectangleF, sizeF);
	}

	// Token: 0x0600516F RID: 20847 RVA: 0x0041ABF8 File Offset: 0x00419BF8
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
		PointF pointF = this.ᜀ.ᜂ();
		spr\u2262 spr_u = this.ᜀ.ᜁ();
		this.ᜁ.ᜀ(pointF, spr_u);
	}

	// Token: 0x06005170 RID: 20848 RVA: 0x0041AC58 File Offset: 0x00419C58
	private PointF[] ᜀ(PointF[] A_0)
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
		PointF[] array = new PointF[A_0.Length + 1];
		array[0] = this.ᜩ().ᜂ();
		A_0.CopyTo(array, 1);
		return array;
	}

	// Token: 0x06005171 RID: 20849 RVA: 0x0041ACC0 File Offset: 0x00419CC0
	private void ᜈ(GdiPolyType A_0)
	{
		PointF[] array;
		for (;;)
		{
			this.ᜀ.ᜌ();
			int num = 7;
			for (;;)
			{
				PointF[] array2;
				switch (num)
				{
				case 0:
					goto IL_0114;
				case 1:
					if (array.Length < 1)
					{
						num = 6;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0101;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 2:
					goto IL_0101;
				case 3:
					num = 5;
					continue;
				case 4:
					array2 = this.ᜀ.ᜊ();
					goto IL_008A;
				case 5:
					array2 = this.ᜀ.ᜇ();
					goto IL_008A;
				case 6:
					return;
				case 7:
					if (true)
					{
					}
					if (!spr\u1D50.ᜁ(A_0))
					{
						num = 3;
						continue;
					}
					num = 4;
					continue;
				}
				break;
				IL_008A:
				array = array2;
				num = 1;
				continue;
				IL_0101:
				if (!spr\u1D50.ᜀ(A_0))
				{
					goto IL_0116;
				}
				num = 0;
			}
		}
		return;
		IL_0114:
		array = this.ᜀ(array);
		this.ᜁ.ᜂ(array);
		this.ᜩ().ᜂ(array[array.Length - 1]);
		return;
		IL_0116:
		this.ᜁ.ᜂ(array);
	}

	// Token: 0x06005172 RID: 20850 RVA: 0x0041ADF0 File Offset: 0x00419DF0
	private void ᜇ(GdiPolyType A_0)
	{
		PointF[] array2;
		for (;;)
		{
			this.ᜀ.ᜌ();
			int num = 1;
			for (;;)
			{
				PointF[] array;
				switch (num)
				{
				case 0:
					return;
				case 1:
					if (!spr\u1D50.ᜁ(A_0))
					{
						num = 4;
						continue;
					}
					if (true)
					{
					}
					num = 5;
					continue;
				case 2:
					goto IL_0114;
				case 3:
					goto IL_0101;
				case 4:
					num = 6;
					continue;
				case 5:
					array = this.ᜀ.ᜊ();
					goto IL_008A;
				case 6:
					array = this.ᜀ.ᜇ();
					goto IL_008A;
				case 7:
					if (array2.Length < 1)
					{
						num = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0101;
					default:
						if (false)
						{
						}
						num = 3;
						continue;
					}
					break;
				}
				break;
				IL_008A:
				array2 = array;
				num = 7;
				continue;
				IL_0101:
				if (!spr\u1D50.ᜀ(A_0))
				{
					goto IL_0116;
				}
				num = 2;
			}
		}
		return;
		IL_0114:
		array2 = this.ᜀ(array2);
		this.ᜁ.ᜀ(array2);
		this.ᜩ().ᜂ(array2[array2.Length - 1]);
		return;
		IL_0116:
		this.ᜁ.ᜀ(array2);
	}

	// Token: 0x06005173 RID: 20851 RVA: 0x0041AF20 File Offset: 0x00419F20
	private void ᜆ(GdiPolyType A_0)
	{
		for (;;)
		{
			IL_0018:
			this.ᜀ.ᜌ();
			for (;;)
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0046;
					case 1:
						if (!spr\u1D50.ᜁ(A_0))
						{
							num = 3;
							continue;
						}
						num = 0;
						continue;
					case 2:
						goto IL_005B;
					case 3:
						num = 2;
						continue;
					}
					goto IL_0018;
				}
				IL_005B:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				goto Block_2;
			}
		}
		IL_0046:
		PointF[][] array = this.ᜀ.ᜆ();
		goto IL_0096;
		Block_2:
		if (true)
		{
		}
		if (false)
		{
		}
		array = this.ᜀ.ᜍ();
		IL_0096:
		PointF[][] array2 = array;
		this.ᜁ.ᜀ(array2);
	}

	// Token: 0x06005174 RID: 20852 RVA: 0x0041AFD0 File Offset: 0x00419FD0
	private void ᜅ(GdiPolyType A_0)
	{
		for (;;)
		{
			IL_0018:
			this.ᜀ.ᜌ();
			for (;;)
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0046;
					case 1:
						if (!spr\u1D50.ᜁ(A_0))
						{
							num = 2;
							continue;
						}
						num = 0;
						continue;
					case 2:
						num = 3;
						continue;
					case 3:
						goto IL_005B;
					}
					goto IL_0018;
				}
				IL_005B:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				goto Block_2;
			}
		}
		IL_0046:
		PointF[] array = this.ᜀ.ᜊ();
		goto IL_0096;
		Block_2:
		if (false)
		{
		}
		if (true)
		{
		}
		array = this.ᜀ.ᜇ();
		IL_0096:
		PointF[] array2 = array;
		this.ᜁ.ᜁ(array2);
	}

	// Token: 0x06005175 RID: 20853 RVA: 0x0041B080 File Offset: 0x0041A080
	private void ᜄ(GdiPolyType A_0)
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
		this.ᜀ.ᜌ();
		this.ᜁ.ᜁ(spr\u1D50.ᜁ(A_0) ? this.ᜀ.ᜆ() : this.ᜀ.ᜍ());
	}

	// Token: 0x06005176 RID: 20854 RVA: 0x0041B0F8 File Offset: 0x0041A0F8
	private void ᜃ(GdiPolyType A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜀ.ᜌ();
				int num = this.ᜀ.ReadInt32();
				int num2 = 10;
				for (;;)
				{
					PointF[] array;
					GdiPolyPointType[] array2;
					int num3;
					PointF[] array3;
					switch (num2)
					{
					case 0:
						array = this.ᜀ.ᜅ(num);
						goto IL_02B0;
					case 1:
						if ((array2[num3] & GdiPolyPointType.CloseFigure) == GdiPolyPointType.CloseFigure)
						{
							num2 = 7;
							continue;
						}
						num3++;
						num2 = 12;
						continue;
					case 2:
						this.ᜩ().ᜂ(array3[num3]);
						num3++;
						num2 = 8;
						continue;
					case 3:
						if (true)
						{
						}
						if ((array2[num3] & GdiPolyPointType.MoveTo) == GdiPolyPointType.MoveTo)
						{
							num2 = 2;
							continue;
						}
						goto IL_0227;
					case 4:
						if ((array2[num3] & GdiPolyPointType.CloseFigure) == GdiPolyPointType.CloseFigure)
						{
							num2 = 16;
							continue;
						}
						goto IL_024F;
					case 5:
						goto IL_009D;
					case 6:
						array = this.ᜀ.ᜁ(num);
						goto IL_02B0;
					case 7:
						return;
					case 8:
						goto IL_0227;
					case 9:
						this.ᜁ.ᜀ(array3[num3]);
						this.ᜩ().ᜂ(array3[num3]);
						num2 = 1;
						continue;
					case 10:
						if (!spr\u1D50.ᜁ(A_0))
						{
							num2 = 18;
							continue;
						}
						num2 = 6;
						continue;
					case 11:
					{
						PointF[] array4 = new PointF[]
						{
							this.ᜩ().ᜂ(),
							array3[++num3],
							array3[++num3],
							array3[++num3]
						};
						this.ᜁ.ᜀ(array4);
						this.ᜩ().ᜂ(array3[num3]);
						num2 = 4;
						continue;
					}
					case 12:
						goto IL_02E4;
					case 13:
						if ((array2[num3] & GdiPolyPointType.BezierTo) == GdiPolyPointType.BezierTo)
						{
							num2 = 11;
							continue;
						}
						goto IL_024F;
					case 14:
						if ((array2[num3] & GdiPolyPointType.LineTo) == GdiPolyPointType.LineTo)
						{
							num2 = 9;
							continue;
						}
						goto IL_02E4;
					case 15:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02C0;
						default:
							goto IL_028E;
						}
						break;
					case 16:
						return;
					case 17:
						if (num3 >= num)
						{
							num2 = 15;
							continue;
						}
						goto IL_009D;
					case 18:
						num2 = 0;
						continue;
					}
					break;
					IL_009D:
					num2 = 3;
					continue;
					IL_0227:
					num2 = 14;
					continue;
					IL_024F:
					num2 = 17;
					continue;
					IL_02C0:
					num2 = 5;
					continue;
					IL_02B0:
					array3 = array;
					array2 = this.ᜀ.ᜃ(num);
					num3 = 0;
					goto IL_02C0;
					IL_02E4:
					num2 = 13;
				}
			}
			return;
			IL_028E:
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x06005177 RID: 20855 RVA: 0x0041B414 File Offset: 0x0041A414
	private void ᜂ(GdiPolyType A_0)
	{
		for (;;)
		{
			IL_0014:
			RectangleF rectangleF = this.ᜀ.ᜌ();
			PointF pointF = this.ᜀ.ᜂ();
			PointF pointF2 = this.ᜀ.ᜂ();
			this.ᜁ.ᜂ(rectangleF, pointF, pointF2);
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0072;
				case 1:
					if ((A_0 & GdiPolyType.PolyTo) == GdiPolyType.PolyTo)
					{
						num = 2;
						continue;
					}
					goto IL_009A;
				case 2:
					this.ᜩ().ᜂ(pointF2);
					num = 0;
					continue;
				}
				goto IL_0014;
			}
			IL_0072:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0088;
			}
		}
		IL_0088:
		if (false)
		{
		}
		IL_009A:
		if (true)
		{
		}
	}

	// Token: 0x06005178 RID: 20856 RVA: 0x0041B4C4 File Offset: 0x0041A4C4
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
		RectangleF rectangleF = this.ᜀ.ᜌ();
		rectangleF = new RectangleF(rectangleF.X, rectangleF.Y, rectangleF.Width, rectangleF.Height);
		this.ᜁ.ᜃ(rectangleF);
	}

	// Token: 0x06005179 RID: 20857 RVA: 0x0041B53C File Offset: 0x0041A53C
	private void ᜈ()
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
		RectangleF rectangleF = this.ᜀ.ᜌ();
		PointF pointF = this.ᜀ.ᜂ();
		PointF pointF2 = this.ᜀ.ᜂ();
		this.ᜁ.ᜀ(rectangleF, pointF, pointF2);
	}

	// Token: 0x0600517A RID: 20858 RVA: 0x0041B5AC File Offset: 0x0041A5AC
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
		RectangleF rectangleF = this.ᜀ.ᜌ();
		PointF pointF = this.ᜀ.ᜂ();
		PointF pointF2 = this.ᜀ.ᜂ();
		this.ᜁ.ᜁ(rectangleF, pointF, pointF2);
	}

	// Token: 0x0600517B RID: 20859 RVA: 0x0041B61C File Offset: 0x0041A61C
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
		spr\u1BAD spr_u1BAD = new spr\u1BAD();
		spr_u1BAD.ᜁ(this.ᜀ);
		this.ᜧ().ᜀ(spr_u1BAD);
	}

	// Token: 0x0600517C RID: 20860 RVA: 0x0041B678 File Offset: 0x0041A678
	private void ᜅ()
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
		spr\u1BAD spr_u1BAD = new spr\u1BAD();
		spr_u1BAD.ᜀ(this.ᜀ);
		this.ᜧ().ᜀ(spr_u1BAD);
	}

	// Token: 0x0600517D RID: 20861 RVA: 0x0041B6D4 File Offset: 0x0041A6D4
	private void ᜄ()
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
		spr\u1BAD spr_u1BAD = new spr\u1BAD();
		spr_u1BAD.ᜀ(this.ᜀ, this.ᜨ().\u1717(), this.ᜨ().ᜟ());
		this.ᜧ().ᜀ(spr_u1BAD);
	}

	// Token: 0x0600517E RID: 20862 RVA: 0x0041B744 File Offset: 0x0041A744
	private void ᜃ()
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
		sprῂ sprῂ = new sprῂ();
		sprῂ.ᜀ(this.ᜀ);
		this.ᜧ().ᜀ(sprῂ);
	}

	// Token: 0x0600517F RID: 20863 RVA: 0x0041B7A0 File Offset: 0x0041A7A0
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
		sprᠨ sprᠨ = new sprᠨ();
		sprᠨ.ᜁ(this.ᜀ);
		this.ᜧ().ᜀ(sprᠨ);
	}

	// Token: 0x06005180 RID: 20864 RVA: 0x0041B7FC File Offset: 0x0041A7FC
	private void ᜁ()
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
		this.ᜧ().ᜀ(sprᠨ);
	}

	// Token: 0x06005181 RID: 20865 RVA: 0x0041B858 File Offset: 0x0041A858
	private void ᜀ()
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
		spr\u2615 spr_u = new spr\u2615();
		spr_u.ᜀ(this.ᜀ);
		this.ᜧ().ᜀ(spr_u);
	}

	// Token: 0x06005182 RID: 20866 RVA: 0x0041B8B4 File Offset: 0x0041A8B4
	private static bool ᜁ(GdiPolyType A_0)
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
		return (A_0 & GdiPolyType.Poly16) == GdiPolyType.Poly16;
	}

	// Token: 0x06005183 RID: 20867 RVA: 0x0041B8F8 File Offset: 0x0041A8F8
	private static bool ᜀ(GdiPolyType A_0)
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
		return (A_0 & GdiPolyType.PolyTo) == GdiPolyType.PolyTo;
	}

	// Token: 0x04003ACA RID: 15050
	private readonly sprὯ ᜀ;

	// Token: 0x04003ACB RID: 15051
	private readonly spr\u1FA9 ᜁ;

	// Token: 0x04003ACC RID: 15052
	private readonly sprά ᜂ;

	// Token: 0x04003ACD RID: 15053
	private bool ᜃ;

	// Token: 0x04003ACE RID: 15054
	private int ᜄ;
}
