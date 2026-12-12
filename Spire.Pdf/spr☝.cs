using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x02000552 RID: 1362
internal class spr\u261D
{
	// Token: 0x0600253F RID: 9535 RVA: 0x001CAF14 File Offset: 0x001C9F14
	public static string ᜀ(GdiEmfRecordType A_0)
	{
		int num = 4;
		for (;;)
		{
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
					goto IL_02E8;
				case 2:
					switch (A_0)
					{
					case GdiEmfRecordType.None:
						goto IL_06B5;
					case GdiEmfRecordType.EmfHeader:
						goto IL_043F;
					case GdiEmfRecordType.EmfPolyBezier:
						goto IL_03CE;
					case GdiEmfRecordType.EmfPolygon:
						goto IL_062E;
					case GdiEmfRecordType.EmfPolyline:
						goto IL_06C4;
					case GdiEmfRecordType.EmfPolyBezierTo:
						goto IL_083B;
					case GdiEmfRecordType.EmfPolylineTo:
						goto IL_0915;
					case GdiEmfRecordType.EmfPolyPolyline:
						goto IL_089F;
					case GdiEmfRecordType.EmfPolyPolygon:
						goto IL_048A;
					case GdiEmfRecordType.EmfSetWindowExtEx:
						goto IL_0610;
					case GdiEmfRecordType.EmfSetWindowOrgEx:
						goto IL_0924;
					case GdiEmfRecordType.EmfSetViewportExtEx:
						goto IL_0933;
					case GdiEmfRecordType.EmfSetViewportOrgEx:
						goto IL_061F;
					case GdiEmfRecordType.EmfSetBrushOrgEx:
						goto IL_063D;
					case GdiEmfRecordType.EmfEOF:
						goto IL_053E;
					case GdiEmfRecordType.EmfSetPixelV:
						goto IL_0265;
					case GdiEmfRecordType.EmfSetMapperFlags:
						goto IL_046C;
					case GdiEmfRecordType.EmfSetMapMode:
						goto IL_0430;
					case GdiEmfRecordType.EmfSetBkMode:
						goto IL_02FC;
					case GdiEmfRecordType.EmfSetPolyFillMode:
						goto IL_071E;
					case GdiEmfRecordType.EmfSetROP2:
						goto IL_0499;
					case GdiEmfRecordType.EmfSetStretchBltMode:
						goto IL_0502;
					case GdiEmfRecordType.EmfSetTextAlign:
						goto IL_02ED;
					case GdiEmfRecordType.EmfSetColorAdjustment:
						goto IL_098D;
					case GdiEmfRecordType.EmfSetTextColor:
						goto IL_0601;
					case GdiEmfRecordType.EmfSetBkColor:
						goto IL_0247;
					case GdiEmfRecordType.EmfOffsetClipRgn:
						goto IL_0374;
					case GdiEmfRecordType.EmfMoveToEx:
						goto IL_0854;
					case GdiEmfRecordType.EmfSetMetaRgn:
						goto IL_02A1;
					case GdiEmfRecordType.EmfExcludeClipRect:
						goto IL_030B;
					case GdiEmfRecordType.EmfIntersectClipRect:
						goto IL_045D;
					case GdiEmfRecordType.EmfScaleViewportExtEx:
						goto IL_03A1;
					case GdiEmfRecordType.EmfScaleWindowExtEx:
						goto IL_03B0;
					case GdiEmfRecordType.EmfSaveDC:
						goto IL_04B7;
					case GdiEmfRecordType.EmfRestoreDC:
						goto IL_08BD;
					case GdiEmfRecordType.EmfSetWorldTransform:
						goto IL_0392;
					case GdiEmfRecordType.EmfModifyWorldTransform:
						goto IL_07A5;
					case GdiEmfRecordType.EmfSelectObject:
						goto IL_0890;
					case GdiEmfRecordType.EmfCreatePen:
						goto IL_0365;
					case GdiEmfRecordType.EmfCreateBrushIndirect:
						goto IL_075A;
					case GdiEmfRecordType.EmfDeleteObject:
						goto IL_08E8;
					case GdiEmfRecordType.EmfAngleArc:
						goto IL_03EC;
					case GdiEmfRecordType.EmfEllipse:
						goto IL_0700;
					case GdiEmfRecordType.EmfRectangle:
						goto IL_0688;
					case GdiEmfRecordType.EmfRoundRect:
						goto IL_0412;
					case GdiEmfRecordType.EmfArc:
						goto IL_0520;
					case GdiEmfRecordType.EmfChord:
						goto IL_064C;
					case GdiEmfRecordType.EmfPie:
						goto IL_0347;
					case GdiEmfRecordType.EmfSelectPalette:
						goto IL_0338;
					case GdiEmfRecordType.EmfCreatePalette:
						goto IL_07B4;
					case GdiEmfRecordType.EmfSetPaletteEntries:
						goto IL_057A;
					case GdiEmfRecordType.EmfResizePalette:
						goto IL_0906;
					case GdiEmfRecordType.EmfRealizePalette:
						goto IL_056B;
					case GdiEmfRecordType.EmfExtFloodFill:
						goto IL_02CE;
					case GdiEmfRecordType.EmfLineTo:
						goto IL_05C5;
					case GdiEmfRecordType.EmfArcTo:
						goto IL_0589;
					case GdiEmfRecordType.EmfPolyDraw:
						goto IL_06F1;
					case GdiEmfRecordType.EmfSetArcDirection:
						goto IL_0881;
					case GdiEmfRecordType.EmfSetMiterLimit:
						goto IL_03DD;
					case GdiEmfRecordType.EmfBeginPath:
						goto IL_05B6;
					case GdiEmfRecordType.EmfEndPath:
						goto IL_06E2;
					case GdiEmfRecordType.EmfCloseFigure:
						goto IL_096F;
					case GdiEmfRecordType.EmfFillPath:
						goto IL_03BF;
					case GdiEmfRecordType.EmfStrokeAndFillPath:
						goto IL_070F;
					case GdiEmfRecordType.EmfStrokePath:
						goto IL_0697;
					case GdiEmfRecordType.EmfFlattenPath:
						goto IL_0960;
					case GdiEmfRecordType.EmfWidenPath:
						goto IL_0598;
					case GdiEmfRecordType.EmfSelectClipPath:
						goto IL_052F;
					case GdiEmfRecordType.EmfAbortPath:
						goto IL_0787;
					case GdiEmfRecordType.EmfReserved_069:
						goto IL_0238;
					case GdiEmfRecordType.EmfGdiComment:
						goto IL_055C;
					case GdiEmfRecordType.EmfFillRgn:
						goto IL_05F2;
					case GdiEmfRecordType.EmfFrameRgn:
						goto IL_0292;
					case GdiEmfRecordType.EmfInvertRgn:
						goto IL_07FF;
					case GdiEmfRecordType.EmfPaintRgn:
						goto IL_0511;
					case GdiEmfRecordType.EmfExtSelectClipRgn:
						goto IL_04A8;
					case GdiEmfRecordType.EmfBitBlt:
						goto IL_05D4;
					case GdiEmfRecordType.EmfStretchBlt:
						goto IL_06D3;
					case GdiEmfRecordType.EmfMaskBlt:
						goto IL_0356;
					case GdiEmfRecordType.EmfPlgBlt:
						goto IL_0863;
					case GdiEmfRecordType.EmfSetDIBitsToDevice:
						goto IL_07D2;
					case GdiEmfRecordType.EmfStretchDIBits:
						goto IL_0679;
					case GdiEmfRecordType.EmfExtCreateFontIndirect:
						goto IL_074B;
					case GdiEmfRecordType.EmfExtTextOutA:
						goto IL_0274;
					case GdiEmfRecordType.EmfExtTextOutW:
						goto IL_066A;
					case GdiEmfRecordType.EmfPolyBezier16:
						goto IL_065B;
					case GdiEmfRecordType.EmfPolygon16:
						goto IL_0229;
					case GdiEmfRecordType.EmfPolyline16:
						goto IL_073C;
					case GdiEmfRecordType.EmfPolyBezierTo16:
						goto IL_080E;
					case GdiEmfRecordType.EmfPolylineTo16:
						goto IL_07F0;
					case GdiEmfRecordType.EmfPolyPolyline16:
						goto IL_054D;
					case GdiEmfRecordType.EmfPolyPolygon16:
						goto IL_03FB;
					case GdiEmfRecordType.EmfPolyDraw16:
						goto IL_04D5;
					case GdiEmfRecordType.EmfCreateMonoBrush:
						goto IL_0778;
					case GdiEmfRecordType.EmfCreateDIBPatternBrushPt:
						goto IL_06A6;
					case GdiEmfRecordType.EmfExtCreatePen:
						goto IL_047B;
					case GdiEmfRecordType.EmfPolyTextOutA:
						goto IL_05E3;
					case GdiEmfRecordType.EmfPolyTextOutW:
						goto IL_0329;
					case GdiEmfRecordType.EmfSetICMMode:
						goto IL_07C3;
					case GdiEmfRecordType.EmfCreateColorSpace:
						goto IL_0796;
					case GdiEmfRecordType.EmfSetColorSpace:
						goto IL_0256;
					case GdiEmfRecordType.EmfDeleteColorSpace:
						goto IL_0383;
					case GdiEmfRecordType.EmfGLSRecord:
						goto IL_04C6;
					case GdiEmfRecordType.EmfGLSBoundedRecord:
						goto IL_04E4;
					case GdiEmfRecordType.EmfPixelFormat:
						goto IL_081D;
					case GdiEmfRecordType.EmfDrawEscape:
						goto IL_0421;
					case GdiEmfRecordType.EmfExtEscape:
						goto IL_08AE;
					case GdiEmfRecordType.EmfStartDoc:
						goto IL_02B0;
					case GdiEmfRecordType.EmfSmallTextOut:
						goto IL_04F3;
					case GdiEmfRecordType.EmfForceUFIMapping:
						goto IL_031A;
					case GdiEmfRecordType.EmfNamedEscape:
						goto IL_072D;
					case GdiEmfRecordType.EmfColorCorrectPalette:
						goto IL_0283;
					case GdiEmfRecordType.EmfSetICMProfileA:
						goto IL_044E;
					case GdiEmfRecordType.EmfSetICMProfileW:
						goto IL_0769;
					case GdiEmfRecordType.EmfAlphaBlend:
						goto IL_05A7;
					case GdiEmfRecordType.EmfSetLayout:
						goto IL_0942;
					case GdiEmfRecordType.EmfTransparentBlt:
						goto IL_07E1;
					case GdiEmfRecordType.EmfReserved_117:
						goto IL_0951;
					case GdiEmfRecordType.EmfGradientFill:
						goto IL_082C;
					case GdiEmfRecordType.EmfSetLinkedUFIs:
						goto IL_02BF;
					case GdiEmfRecordType.EmfSetTextJustification:
						goto IL_097E;
					case GdiEmfRecordType.EmfColorMatchToTargetW:
						goto IL_0872;
					case GdiEmfRecordType.EmfCreateColorSpaceW:
						goto IL_08F7;
					default:
						num2 = 0;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_0229:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue589\ue08b\uf78d\uf78f\ufd91望ꞕ꺗", num);
		IL_0238:
		return PdfNamedAction.b("잁\ue983\ue085\uda87\uef89ﾋ\ueb8d\ue28f\ue491\uf193\uf295잗ꪙꪛꞝ", num);
		IL_0247:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b첍ﮏ톑ﮓ歹\uf797\ue899", num);
		IL_0256:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b춍ﾏﺑﮓ\ue495쮗\uea99ﶛﶝ얟", num);
		IL_0265:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b\ude8d憐\uea91\uf193歹캗", num);
		IL_0274:
		return PdfNamedAction.b("잁\ue983\ue085춇\uf289\uf88b\uda8d\uf58f\uea91\ue093\ud995\ued97\uee99\udd9b", num);
		IL_0283:
		return PdfNamedAction.b("잁\ue983\ue085쮇\ue589\ue08b\ue18d\ue28f톑ﮓ\ue495\uea97ﾙﾛ\uea9d\uf09f쎡좣쎥\udca7\udea9즫", num);
		IL_0292:
		return PdfNamedAction.b("잁\ue983\ue085캇\uf889\ued8b\ue38d\uf58f삑\uf393\uf895", num);
		IL_02A1:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b쎍\uf58f\ue691\uf593쒕ﾗ\uf499", num);
		IL_02B0:
		return PdfNamedAction.b("잁\ue983\ue085\udb87ﺉ\ued8bﲍ\ue48f횑ﮓ\uf595", num);
		IL_02BF:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b슍憐ﲑﾓ\uf395ﲗ쾙\uda9b힝펟", num);
		IL_02CE:
		return PdfNamedAction.b("잁\ue983\ue085춇\uf289\uf88b좍ﲏ\ufd91ﮓ\uf295\ude97\uf399\uf09b\uf29d", num);
		IL_02E8:
		return string.Empty;
		IL_02ED:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b\uda8d\uf58f\uea91\ue093힕\uf497\uf399ﮛ\uf09d", num);
		IL_02FC:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b첍ﮏ\udf91ﮓ\uf295ﶗ", num);
		IL_030B:
		return PdfNamedAction.b("잁\ue983\ue085춇\uf289\uef8b\ue28d\ue58f\uf691\uf193햕\uf497\uf399\uec9b첝얟송킣", num);
		IL_031A:
		return PdfNamedAction.b("잁\ue983\ue085캇\ue589ﺋ\ued8d\uf58f작튓\udf95햗ﮙ\uec9b\uee9d즟첡쎣", num);
		IL_0329:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue589\ue08b\uf78d쒏\uf791\uec93\ue295힗\uef99\ue89b증", num);
		IL_0338:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\ue08b\ueb8d\uf38f\ue691쒓\uf795\uf497ﾙ\ue89b\uea9d얟", num);
		IL_0347:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue389\ue98b", num);
		IL_0356:
		return PdfNamedAction.b("잁\ue983\ue085얇\ueb89ﾋ\ue58d튏ﺑ\ue093", num);
		IL_0365:
		return PdfNamedAction.b("잁\ue983\ue085쮇\uf889\ue98b\uef8d\ue48f\uf791쒓\uf395\uf697", num);
		IL_0374:
		return PdfNamedAction.b("잁\ue983\ue085잇\uec89\uea8bﶍ\uf58f\ue691힓歹\uf197\uea99캛劣캟", num);
		IL_0383:
		return PdfNamedAction.b("잁\ue983\ue085첇\uef89\ue08b\ueb8d\ue48f\uf791힓秊\uf497\uf599\uee9b춝킟쎡잣쎥", num);
		IL_0392:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b\ud98dﾏ\ue091\uf893\uf295첗\ue899ﶛ\uf09d펟쒡쮣풥얧", num);
		IL_03A1:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\ue989\ued8b\ue28d\uf58f쒑ﶓ\uf395\uef97\uea99\uf39b\uec9d풟\ue7a1\udca3튥\ueda7튩", num);
		IL_03B0:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\ue989\ued8b\ue28d\uf58f양ﶓ\uf895ﲗ\uf599\ueb9b\udb9d\ud89f횡\ue1a3\udea5", num);
		IL_03BF:
		return PdfNamedAction.b("잁\ue983\ue085캇\ue389\ue08b\ue28d삏\uf391\ue093ﺕ", num);
		IL_03CE:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue589\ue08b\uf78d튏\uf791\uee93ﾕﶗ\ue899", num);
		IL_03DD:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b쎍憐\ue691\uf193\ue495풗\uf399\uf19b\uf79d풟", num);
		IL_03EC:
		return PdfNamedAction.b("잁\ue983\ue085즇\ue489\ueb8b\ue28d\uf58f펑\ue693\uf595", num);
		IL_03FB:
		if (true)
		{
		}
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue589\ue08b\uf78d삏\ufd91\uf893\uef95ﾗ\uf599\uf29b꾝隟", num);
		IL_0412:
		return PdfNamedAction.b("잁\ue983\ue085\uda87\ue589曆\ue08d\uf48f삑\uf193\uf595\uec97", num);
		IL_0421:
		return PdfNamedAction.b("잁\ue983\ue085첇\uf889\ued8b轢햏\ue191\uf793\uf795\ue897ﾙ", num);
		IL_0430:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b쎍\uf18f\ue291\ud993秊ﲗﾙ", num);
		IL_043F:
		return PdfNamedAction.b("잁\ue983\ue085삇\uef89\ued8b\uea8d\uf58f\ue091", num);
		IL_044E:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b잍펏\udf91쒓\ue495\uf797ﲙ\uf59b\uf29d얟\ue3a1", num);
		IL_045D:
		return PdfNamedAction.b("잁\ue983\ue085솇\ue489\uf88b\ueb8d\ue28f\ue191\uf193\uf595\uec97\ud999\uf09b\uf79d킟\uf0a1솣얥\udca7", num);
		IL_046C:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b쎍\uf18f\ue291\ue493\uf395\uea97\udc99\uf09bﾝ잟톡", num);
		IL_047B:
		return PdfNamedAction.b("잁\ue983\ue085춇\uf289\uf88b춍\ue28f\uf791\uf593\ue295ﶗ쪙鍊\uf09d", num);
		IL_048A:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue589\ue08b\uf78d삏\ufd91\uf893\uef95ﾗ\uf599\uf29b", num);
		IL_0499:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b\udc8d\udf8f슑ꚓ", num);
		IL_04A8:
		return PdfNamedAction.b("잁\ue983\ue085춇\uf289\uf88b\udd8d\uf58fﺑ\uf193\uf595\uec97\ud999\uf09b\uf79d킟\uf0a1쎣좥", num);
		IL_04B7:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\ueb89懲\ueb8d풏톑", num);
		IL_04C6:
		return PdfNamedAction.b("잁\ue983\ue085쾇욉\udf8b\udc8d\uf58f\uf191ﮓ\ue495ﲗ", num);
		IL_04D5:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue589\ue08b\uf78d풏\ue091\uf593\ue195ꦗ겙", num);
		IL_04E4:
		return PdfNamedAction.b("잁\ue983\ue085쾇욉\udf8b첍ﾏ\ue791望\uf295ﶗﺙ캛ﮝ쎟춡횣슥", num);
		IL_04F3:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\ue789\ued8b\ue28dﲏ욑\uf193\uee95\uec97햙\ue99b\uea9d", num);
		IL_0502:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b\udd8d\ue48f\ue091\uf193\ue295ﮗ\uf299\ude9b\uf29d풟\uefa1쮣슥춧", num);
		IL_0511:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ueb89\ue58b\ue08d\ue48f삑\uf393\uf895", num);
		IL_0520:
		return PdfNamedAction.b("잁\ue983\ue085즇\uf889\uef8b", num);
		IL_052F:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\ue08b\ueb8d\uf38f\ue691힓歹\uf197\uea99첛ﾝ풟쪡", num);
		IL_053E:
		return PdfNamedAction.b("잁\ue983\ue085춇얉쪋", num);
		IL_054D:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue589\ue08b\uf78d삏\ufd91\uf893\uef95\uf497\uf399\uf29bﮝ醟钡", num);
		IL_055C:
		return PdfNamedAction.b("잁\ue983\ue085쾇\uee89\ue58b춍ﾏﾑ煉\uf395\uf697\uee99", num);
		IL_056B:
		return PdfNamedAction.b("잁\ue983\ue085\uda87\uef89\ued8b\ue28d憐\ue891\uf193욕聯\uf699鍊\uea9d풟잡", num);
		IL_057A:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b\ude8d\uf18fﺑ\uf193\ue295\uec97ﾙ\ud99b\uf09d풟킡춣쎥\udba7", num);
		IL_0589:
		return PdfNamedAction.b("잁\ue983\ue085즇\uf889\uef8b\uda8dﾏ", num);
		IL_0598:
		return PdfNamedAction.b("잁\ue983\ue085\udf87\ue389\ue88b\ueb8dﺏ슑\uf593\ue295\uf097", num);
		IL_05A7:
		return PdfNamedAction.b("잁\ue983\ue085즇\ue689ﲋ\ue68d\uf18f킑\uf893\uf395\uf697ﺙ", num);
		IL_05B6:
		return PdfNamedAction.b("잁\ue983\ue085쪇\uef89\ueb8b\ue78dﺏ슑\uf593\ue295\uf097", num);
		IL_05C5:
		return PdfNamedAction.b("잁\ue983\ue085쒇\ue389\ue28b\ueb8d쒏\ufd91", num);
		IL_05D4:
		return PdfNamedAction.b("잁\ue983\ue085쪇\ue389\uf88b첍ﲏ\ue691", num);
		IL_05E3:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue589\ue08b\uf78d쒏\uf791\uec93\ue295힗\uef99\ue89b\udf9d", num);
		IL_05F2:
		return PdfNamedAction.b("잁\ue983\ue085캇\ue389\ue08b\ue28d슏\uf591望", num);
		IL_0601:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b\uda8d\uf58f\uea91\ue093햕\uf797\uf699\uf39b\uec9d", num);
		IL_0610:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b\ud98d憐ﲑ\uf093秊\uef97\udf99\ue49b\uea9d\ue59f\udaa1", num);
		IL_061F:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b\ud88d憐\uf791\ue393\ue695\uf797\ue899\ue89b톝튟얡\ue1a3\udea5", num);
		IL_062E:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue589\ue08b\uf78d\uf78f\ufd91望", num);
		IL_063D:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b첍\ue28f\ue791\ue793ﺕ힗\ue899ﮛ\udb9d\ud89f", num);
		IL_064C:
		return PdfNamedAction.b("잁\ue983\ue085쮇\ue289\ue38bﲍ\uf48f", num);
		IL_065B:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue589\ue08b\uf78d튏\uf791\uee93ﾕﶗ\ue899궛ꢝ", num);
		IL_066A:
		return PdfNamedAction.b("잁\ue983\ue085춇\uf289\uf88b\uda8d\uf58f\uea91\ue093\ud995\ued97\uee99쮛", num);
		IL_0679:
		return PdfNamedAction.b("잁\ue983\ue085\udb87ﺉﺋ\ueb8d\ue48f\uf191ﲓ튕톗\ud899\uf59b\uea9d펟", num);
		IL_0688:
		return PdfNamedAction.b("잁\ue983\ue085\uda87\uef89\uef8b揄\uf18fﲑ\uf393歹ﶗ", num);
		IL_0697:
		return PdfNamedAction.b("잁\ue983\ue085\udb87ﺉﺋ\ue18dﮏ\uf791쒓\uf795\uec97\uf299", num);
		IL_06A6:
		return PdfNamedAction.b("잁\ue983\ue085쮇\uf889\ue98b\uef8d\ue48f\uf791킓\udf95\uda97쪙ﶛ\uea9d풟잡횣좥\ueaa7\ud8a9\ud9ab\uddad\ud8af\ue2b1삳", num);
		IL_06B5:
		return PdfNamedAction.b("첁\ueb83\ue885\ued87", num);
		IL_06C4:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue589\ue08b\uf78dﲏﮑ望\uf395", num);
		IL_06D3:
		return PdfNamedAction.b("잁\ue983\ue085\udb87ﺉﺋ\ueb8d\ue48f\uf191ﲓ풕\uf497\uee99", num);
		IL_06E2:
		return PdfNamedAction.b("잁\ue983\ue085춇\ue489\ue88b\ude8d\uf18f\ue691ﲓ", num);
		IL_06F1:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue589\ue08b\uf78d풏\ue091\uf593\ue195", num);
		IL_0700:
		return PdfNamedAction.b("잁\ue983\ue085춇\ue689\ue08b\ue78d\ue08f\ue191\uf193", num);
		IL_070F:
		return PdfNamedAction.b("잁\ue983\ue085\udb87ﺉﺋ\ue18dﮏ\uf791햓\uf895ﲗ\udc99\uf59b\uf29d첟\uf2a1얣튥삧", num);
		IL_071E:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b\ude8dﾏﺑ\ued93킕\uf197\uf699\uf09b펝쾟욡솣", num);
		IL_072D:
		return PdfNamedAction.b("잁\ue983\ue085욇\ueb89\ue18b\ueb8d\uf48f힑\ue793\uf595聯\uea99鍊", num);
		IL_073C:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue589\ue08b\uf78dﲏﮑ望\uf395ꦗ겙", num);
		IL_074B:
		return PdfNamedAction.b("잁\ue983\ue085춇\uf289\uf88b춍\ue28f\uf791\uf593\ue295ﶗ\udc99\uf39b\uf09d풟\ueba1쪣슥솧\ud8a9즫춭쒯", num);
		IL_075A:
		return PdfNamedAction.b("잁\ue983\ue085쮇\uf889\ue98b\uef8d\ue48f\uf791횓\ue495\ued97\ue999\uf49b힝캟욡춣풥춧즩\ud8ab", num);
		IL_0769:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b잍펏\udf91쒓\ue495\uf797ﲙ\uf59b\uf29d얟\uf5a1", num);
		IL_0778:
		return PdfNamedAction.b("잁\ue983\ue085쮇\uf889\ue98b\uef8d\ue48f\uf791\ud993秊\uf697\uf599\ude9b\uec9d햟톡첣", num);
		IL_0787:
		return PdfNamedAction.b("잁\ue983\ue085즇\ue889\ue38bﲍ\ue48f슑\uf593\ue295\uf097", num);
		IL_0796:
		return PdfNamedAction.b("잁\ue983\ue085쮇\uf889\ue98b\uef8d\ue48f\uf791힓秊\uf497\uf599\uee9b춝킟쎡잣쎥", num);
		IL_07A5:
		return PdfNamedAction.b("잁\ue983\ue085얇\ue589\ue88b\ue78d\uf68f\ueb91쎓秊\uea97\uf699\uf89b쪝튟쎡쪣향캧얩\udeab쎭", num);
		IL_07B4:
		return PdfNamedAction.b("잁\ue983\ue085쮇\uf889\ue98b\uef8d\ue48f\uf791쒓\uf795\uf497ﾙ\ue89b\uea9d얟", num);
		IL_07C3:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b잍펏\udf91\ud993秊ﲗﾙ", num);
		IL_07D2:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b쪍\ud98f킑ﶓ\ue295\ueb97캙\uf39b\uda9d얟풡춣얥춧", num);
		IL_07E1:
		return PdfNamedAction.b("잁\ue983\ue085\udc87\uf889\ued8b\ue08d\ue38f\ue291\uf593\ue495ﶗ\uf499\ue89b\udc9d첟횡", num);
		IL_07F0:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue589\ue08b\uf78dﲏﮑ望\uf395첗\uf599궛ꢝ", num);
		IL_07FF:
		return PdfNamedAction.b("잁\ue983\ue085솇\ue489懲\ueb8d\ue28f\ue691욓\uf195\uf697", num);
		IL_080E:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue589\ue08b\uf78d튏\uf791\uee93ﾕﶗ\ue899좛\uf19d醟钡", num);
		IL_081D:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue389\uf48b\ueb8dﲏ풑ﮓ\ue495\uf597ﮙ\ue89b", num);
		IL_082C:
		return PdfNamedAction.b("잁\ue983\ue085쾇\uf889\ued8b\uea8d憐\uf791望\ue295\ude97\uf399\uf09b\uf29d", num);
		IL_083B:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue589\ue08b\uf78d튏\uf791\uee93ﾕﶗ\ue899좛\uf19d", num);
		IL_0854:
		return PdfNamedAction.b("잁\ue983\ue085얇\ue589懲\ueb8d쒏\ufd91톓\uee95", num);
		IL_0863:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689\ueb8b첍ﲏ\ue691", num);
		IL_0872:
		return PdfNamedAction.b("잁\ue983\ue085쮇\ue589\ue08b\ue18d\ue28f\udf91\uf593\ue295ﮗ\uf299좛\uf19d\uf49f쎡횣솥춧\udea9ﮫ", num);
		IL_0881:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b쾍\ue28f\uf191킓ﾕ\uea97ﾙﾛ\uea9d즟춡쪣", num);
		IL_0890:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\ue08b\ueb8d\uf38f\ue691\udb93\uf495\uf297ﾙﾛ\uea9d", num);
		IL_089F:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue589\ue08b\uf78d삏\ufd91\uf893\uef95\uf497\uf399\uf29bﮝ", num);
		IL_08AE:
		return PdfNamedAction.b("잁\ue983\ue085춇\uf289\uf88b쮍\ue38f\uf191\uf593\ue695ﶗ", num);
		IL_08BD:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_02A1;
		default:
			if (false)
			{
			}
			return PdfNamedAction.b("잁\ue983\ue085\uda87\uef89ﾋ揄ﾏ\ue091\uf193튕\udb97", num);
		}
		IL_08E8:
		return PdfNamedAction.b("잁\ue983\ue085첇\uef89\ue08b\ueb8d\ue48f\uf791\udb93\uf495\uf297ﾙﾛ\uea9d", num);
		IL_08F7:
		return PdfNamedAction.b("잁\ue983\ue085쮇\uf889\ue98b\uef8d\ue48f\uf791힓秊\uf497\uf599\uee9b춝킟쎡잣쎥ﾧ", num);
		IL_0906:
		return PdfNamedAction.b("잁\ue983\ue085\uda87\uef89ﾋ\ue78d\uea8f\uf791쒓\uf795\uf497ﾙ\ue89b\uea9d얟", num);
		IL_0915:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue589\ue08b\uf78dﲏﮑ望\uf395첗\uf599", num);
		IL_0924:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b\ud98d憐ﲑ\uf093秊\uef97햙\uee9b劣\ue59f\udaa1", num);
		IL_0933:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b\ud88d憐\uf791\ue393\ue695\uf797\ue899\ue89b\udb9d\ud89f횡\ue1a3\udea5", num);
		IL_0942:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b슍\uf18f\ueb91ﮓ\ue395\uec97", num);
		IL_0951:
		return PdfNamedAction.b("잁\ue983\ue085\uda87\uef89ﾋ\ueb8d\ue28f\ue491\uf193\uf295잗ꮙ궛ꦝ", num);
		IL_0960:
		return PdfNamedAction.b("잁\ue983\ue085캇\ue689\ued8b揄\ue48f\uf791望욕聯\uee99\uf49b", num);
		IL_096F:
		return PdfNamedAction.b("잁\ue983\ue085쮇\ue689\ue38bﶍ\uf58f풑ﶓ\uf195\ued97\ue899鍊", num);
		IL_097E:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b\uda8d\uf58f\uea91\ue093\udc95\ued97\ue999\ue89b\uf79d욟쮡잣장\udca7쎩쎫삭", num);
		IL_098D:
		return PdfNamedAction.b("잁\ue983\ue085\udb87\uef89\uf88b춍ﾏﺑﮓ\ue495\ud997ﺙ\uf69b\ueb9d펟횡즣쎥욧\udea9", num);
	}

	// Token: 0x06002540 RID: 9536 RVA: 0x001CB8C4 File Offset: 0x001CA8C4
	public static string ᜀ(GdiEmfPlusRecordType A_0)
	{
		int num = 4;
		for (;;)
		{
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch (A_0)
					{
					case GdiEmfPlusRecordType.EmfPlusHeader:
						goto IL_02D8;
					case GdiEmfPlusRecordType.EmfPlusEndOfFile:
						goto IL_0341;
					case GdiEmfPlusRecordType.EmfPlusComment:
						goto IL_04A7;
					case GdiEmfPlusRecordType.EmfPlusGetDC:
						goto IL_038C;
					case GdiEmfPlusRecordType.EmfPlusMultiFormatStart:
						goto IL_0404;
					case GdiEmfPlusRecordType.EmfPlusMultiFormatSection:
						goto IL_0332;
					case GdiEmfPlusRecordType.EmfPlusMultiFormatEnd:
						goto IL_0167;
					case GdiEmfPlusRecordType.EmfPlusObject:
						goto IL_036E;
					case GdiEmfPlusRecordType.EmfPlusClear:
						goto IL_01FE;
					case GdiEmfPlusRecordType.EmfPlusFillRects:
						goto IL_039B;
					case GdiEmfPlusRecordType.EmfPlusDrawRects:
						goto IL_01EF;
					case GdiEmfPlusRecordType.EmfPlusFillPolygon:
						goto IL_0149;
					case GdiEmfPlusRecordType.EmfPlusDrawLines:
						goto IL_027E;
					case GdiEmfPlusRecordType.EmfPlusFillEllipse:
						goto IL_01A3;
					case GdiEmfPlusRecordType.EmfPlusDrawEllipse:
						goto IL_0215;
					case GdiEmfPlusRecordType.EmfPlusFillPie:
						goto IL_02AB;
					case GdiEmfPlusRecordType.EmfPlusDrawPie:
						goto IL_029C;
					case GdiEmfPlusRecordType.EmfPlusDrawArc:
						goto IL_026F;
					case GdiEmfPlusRecordType.EmfPlusFillRegion:
						goto IL_02BA;
					case GdiEmfPlusRecordType.EmfPlusFillPath:
						goto IL_035F;
					case GdiEmfPlusRecordType.EmfPlusDrawPath:
						goto IL_0440;
					case GdiEmfPlusRecordType.EmfPlusFillClosedCurve:
						goto IL_0251;
					case GdiEmfPlusRecordType.EmfPlusDrawClosedCurve:
						goto IL_0242;
					case GdiEmfPlusRecordType.EmfPlusDrawCurve:
						goto IL_01D0;
					case GdiEmfPlusRecordType.EmfPlusDrawBeziers:
						goto IL_02F6;
					case GdiEmfPlusRecordType.EmfPlusDrawImage:
						goto IL_0314;
					case GdiEmfPlusRecordType.EmfPlusDrawImagePoints:
						goto IL_03B9;
					case GdiEmfPlusRecordType.EmfPlusDrawString:
						goto IL_0422;
					case GdiEmfPlusRecordType.EmfPlusSetRenderingOrigin:
						goto IL_02E7;
					case GdiEmfPlusRecordType.EmfPlusSetAntiAliasMode:
						goto IL_0489;
					case GdiEmfPlusRecordType.EmfPlusSetTextRenderingHint:
						goto IL_02C9;
					case GdiEmfPlusRecordType.EmfPlusSetTextContrast:
						goto IL_047A;
					case GdiEmfPlusRecordType.EmfPlusSetInterpolationMode:
						goto IL_013A;
					case GdiEmfPlusRecordType.EmfPlusSetPixelOffsetMode:
						goto IL_0194;
					case GdiEmfPlusRecordType.EmfPlusSetCompositingMode:
						goto IL_0431;
					case GdiEmfPlusRecordType.EmfPlusSetCompositingQuality:
						goto IL_0413;
					case GdiEmfPlusRecordType.EmfPlusSave:
						goto IL_0260;
					case GdiEmfPlusRecordType.EmfPlusRestore:
						goto IL_0498;
					case GdiEmfPlusRecordType.EmfPlusBeginContainer:
						goto IL_03AA;
					case GdiEmfPlusRecordType.EmfPlusBeginContainerNoParams:
						goto IL_0176;
					case GdiEmfPlusRecordType.EmfPlusEndContainer:
						goto IL_012B;
					case GdiEmfPlusRecordType.EmfPlusSetWorldTransform:
						goto IL_044F;
					case GdiEmfPlusRecordType.EmfPlusResetWorldTransform:
						goto IL_03D7;
					case GdiEmfPlusRecordType.EmfPlusMultiplyWorldTransform:
						goto IL_0305;
					case GdiEmfPlusRecordType.EmfPlusTranslateWorldTransform:
						goto IL_0233;
					case GdiEmfPlusRecordType.EmfPlusScaleWorldTransform:
						goto IL_037D;
					case GdiEmfPlusRecordType.EmfPlusRotateWorldTransform:
						goto IL_028D;
					case GdiEmfPlusRecordType.EmfPlusSetPageTransform:
						goto IL_0158;
					case GdiEmfPlusRecordType.EmfPlusResetClip:
						goto IL_03E6;
					case GdiEmfPlusRecordType.EmfPlusSetClipRect:
						goto IL_03C8;
					case GdiEmfPlusRecordType.EmfPlusSetClipPath:
						goto IL_01B2;
					case GdiEmfPlusRecordType.EmfPlusSetClipRegion:
						goto IL_0224;
					case GdiEmfPlusRecordType.EmfPlusOffsetClip:
						goto IL_0185;
					case GdiEmfPlusRecordType.EmfPlusDrawDriverString:
						goto IL_0323;
					case GdiEmfPlusRecordType.EmfPlusStrokeFillPath:
						goto IL_0350;
					case GdiEmfPlusRecordType.EmfPlusSerializableObject:
						goto IL_03F5;
					case GdiEmfPlusRecordType.EmfPlusSetTSGraphics:
						goto IL_01C1;
					case GdiEmfPlusRecordType.EmfPlusSetTSClip:
						goto IL_04B6;
					default:
						num2 = 2;
						continue;
					}
					break;
				case 1:
					goto IL_01EA;
				case 2:
					num2 = 1;
					continue;
				}
				break;
			}
		}
		IL_012B:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ햏ﲑ\uf093햕\uf797\uf499\ue89bﾝ즟첡솣풥", num);
		IL_013A:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ쎏\uf791\ue093\udf95\uf697\uee99鍊\uec9d킟춡좣장\udca7쎩쎫삭ﶯ\uddb1킳펵", num);
		IL_0149:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ횏ﮑ\uf893歹좗\uf599\uf09b\ue79d잟춡쪣", num);
		IL_0158:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ쎏\uf791\ue093욕聯ﶙ鍊쪝튟쎡쪣향캧얩\udeab쎭", num);
		IL_0167:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ\udd8f\ue791\uf893\ue295\uf197\udc99\uf39b\uec9d춟쎡킣\ue3a5욧캩", num);
		IL_0176:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ튏\uf791\uf393ﾕ\uf697\ud999\uf39b\uf09d풟쎡춣좥춧\ud8a9\ue2ab솭\ue0af펱욳ힵ햷즹", num);
		IL_0185:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ\udf8f\uf491\uf293\ue595ﶗ\uee99\udf9b\uf29d즟튡", num);
		IL_0194:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ쎏\uf791\ue093욕\uf197\ue299鍊\uf29d\uef9f쒡슣향춧\udea9\ue1ab솭풯ힱ", num);
		IL_01A3:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ횏ﮑ\uf893歹\udd97\uf699\uf09b\uf79d킟톡솣", num);
		IL_01B2:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ쎏\uf791\ue093햕\uf497\uf399\uec9b캝솟횡첣", num);
		IL_01C1:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ쎏\uf791\ue093슕쮗\udd99\uee9bﾝ킟쪡춣얥\udba7", num);
		IL_01D0:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ풏\ue091\uf593\ue195\udb97\uef99\uee9b\ue89d얟", num);
		IL_01EA:
		return string.Empty;
		IL_01EF:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ풏\ue091\uf593\ue195쪗ﾙﾛ\uea9d펟", num);
		IL_01FE:
		if (true)
		{
		}
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ펏ﺑ\uf193\uf795\uea97", num);
		IL_0215:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ풏\ue091\uf593\ue195\udd97\uf699\uf09b\uf79d킟톡솣", num);
		IL_0224:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ쎏\uf791\ue093햕\uf497\uf399\uec9b첝얟얡춣즥욧", num);
		IL_0233:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ쒏\ue091\uf593\uf895\ueb97\uf699ﶛ\uea9d얟\uf5a1쮣풥쒧캩\uf8ab\udcad톯\udcb1잳킵ힷ좹톻", num);
		IL_0242:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ풏\ue091\uf593\ue195\udb97\uf699\uf39b\ued9d얟욡\ue7a3펥\udaa7\udca9즫", num);
		IL_0251:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ횏ﮑ\uf893歹\udb97\uf699\uf39b\ued9d얟욡\ue7a3펥\udaa7\udca9즫", num);
		IL_0260:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ쎏\uf391\ue293\uf395", num);
		IL_026F:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ풏\ue091\uf593\ue195\ud997\ue899ﾛ", num);
		IL_027E:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ풏\ue091\uf593\ue195풗\uf399\uf29bﮝ펟", num);
		IL_028D:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ슏\ufd91\ue093\uf795\uec97ﾙ쮛\uf19d튟캡삣\uf2a5\udaa7쮩슫\uddad횯\uddb1욳\udbb5", num);
		IL_029C:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ풏\ue091\uf593\ue195좗\uf399鍊", num);
		IL_02AB:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ횏ﮑ\uf893歹좗\uf399鍊", num);
		IL_02BA:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ횏ﮑ\uf893歹쪗ﾙﮛ\uf79d쾟첡", num);
		IL_02C9:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ쎏\uf791\ue093슕ﶗ\ue299\ue89b첝얟첡삣쎥\udaa7쎩슫즭\uf8af\udbb1\udab3습", num);
		IL_02D8:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ\ud88f\uf791\uf593\uf295ﶗ\ue899", num);
		IL_02E7:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ쎏\uf791\ue093쒕ﶗ\uf499\uf89bﮝ튟쮡쪣솥\ue7a7\ud8a9얫즭\ud9af\udcb1", num);
		IL_02F6:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ풏\ue091\uf593\ue195\uda97ﾙ\ue69b\uf79d얟킡힣", num);
		IL_0305:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ\udd8f\ue791\uf893\ue295\uf197\uea99\uf09b\ue79d\uf79f춡횣쪥첧ﺩ\udeab쾭\udeaf솱튳\ud9b5쪷ힹ", num);
		IL_0314:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ풏\ue091\uf593\ue195톗\uf799ﶛ劣얟", num);
		IL_0323:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ풏\ue091\uf593\ue195\udc97\ue899\uf59b\ue89d얟킡\uf7a3튥\udaa7쎩슫즭", num);
		IL_0332:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ\udd8f\ue791\uf893\ue295\uf197\udc99\uf39b\uec9d춟쎡킣\uf5a5춧즩\ud8ab잭\udfaf\udcb1", num);
		IL_0341:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ햏ﲑ\uf093\ud995ﺗ\udc99\uf59b\uf29d얟", num);
		IL_0350:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ쎏\ue691\ue693秊\uf397ﾙ\uda9b\uf79d첟캡\uf4a3장\udca7슩", num);
		IL_035F:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ횏ﮑ\uf893歹좗ﮙ\ue89b\uf69d", num);
		IL_036E:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ\udf8f\uf091ﺓ\uf395ﮗ\uee99", num);
		IL_037D:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ쎏\uf191\uf593歹ﶗ춙\uf39b\uec9d첟욡\uf0a3풥즧쒩\udfab좭\udfaf삱\ud9b3", num);
		IL_038C:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ힏\uf791\ue093튕\udb97", num);
		IL_039B:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ횏ﮑ\uf893歹쪗ﾙﾛ\uea9d펟", num);
		IL_03AA:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ튏\uf791\uf393ﾕ\uf697\ud999\uf39b\uf09d풟쎡춣좥춧\ud8a9", num);
		IL_03B9:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ풏\ue091\uf593\ue195톗\uf799ﶛ劣얟\uf2a1쮣쾥욧\udea9\udfab", num);
		IL_03C8:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ쎏\uf791\ue093햕\uf497\uf399\uec9b첝얟송킣", num);
		IL_03D7:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ슏\uf791\ue793\uf395\uec97춙\uf39b\uec9d첟욡\uf0a3풥즧쒩\udfab좭\udfaf삱\ud9b3", num);
		IL_03E6:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ슏\uf791\ue793\uf395\uec97\ud999\uf09b\uf79d킟", num);
		IL_03F5:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ쎏\uf791\ue693ﾕ聯\uf699\uf59b\ue49d솟삡좣쎥\ue7a7좩욫쮭펯욱", num);
		IL_0404:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ\udd8f\ue791\uf893\ue295\uf197\udc99\uf39b\uec9d춟쎡킣\uf5a5\udca7쮩\udeab\udaad", num);
		IL_0413:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ쎏\uf791\ue093햕\uf797\uf799\uec9b\uf19d펟쮡킣쾥욧충ﶫ\udbad톯\udeb1\uddb3습솷", num);
		IL_0422:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ풏\ue091\uf593\ue195쮗\uee99\uee9b\uf79d캟얡", num);
		IL_0431:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ쎏\uf791\ue093햕\uf797\uf799\uec9b\uf19d펟쮡킣쾥욧충\ue1ab솭풯ힱ", num);
		IL_0440:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ풏\ue091\uf593\ue195좗ﮙ\ue89b\uf69d", num);
		IL_044F:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0233;
		default:
			if (false)
			{
			}
			return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ쎏\uf791\ue093솕\uf797\ue899\uf09b瞧\uf49f킡얣좥\udba7첩쎫\udcad\uddaf", num);
		}
		IL_047A:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ쎏\uf791\ue093슕ﶗ\ue299\ue89b\udd9d쾟첡킣풥즧\ud9a9\ud8ab", num);
		IL_0489:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ쎏\uf791\ue093힕\uf697\uee99\uf59b\udf9d첟쮡얣향\ue5a7얩좫쮭", num);
		IL_0498:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ슏\uf791\ue793\ue295\uf797\ue899鍊", num);
		IL_04A7:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ펏\ufd91煉ﮕﶗ\uf499\ue89b", num);
		IL_04B6:
		return PdfNamedAction.b("잁\ue983\ue085\ud887\ue689曆ﶍ쎏\uf791\ue093슕쮗\ud999\uf09b\uf79d킟", num);
	}

	// Token: 0x06002541 RID: 9537 RVA: 0x001CBDA8 File Offset: 0x001CADA8
	public static string ᜀ(GdiWmfRecordType A_0)
	{
		int num = 14;
		for (;;)
		{
			int num2 = 61;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 105;
					continue;
				case 1:
					num2 = 102;
					continue;
				case 2:
					num2 = 93;
					continue;
				case 3:
					if (A_0 != GdiWmfRecordType.WmfSETLAYOUT)
					{
						num2 = 86;
						continue;
					}
					goto IL_0C4C;
				case 4:
					if (A_0 != GdiWmfRecordType.WmfSetPixel)
					{
						num2 = 103;
						continue;
					}
					goto IL_0C10;
				case 5:
					switch (A_0)
					{
					case GdiWmfRecordType.WmfRoundRect:
						goto IL_0224;
					case GdiWmfRecordType.WmfPATBLT:
						goto IL_097D;
					default:
						num2 = 114;
						continue;
					}
					break;
				case 6:
					if (A_0 != GdiWmfRecordType.WmfDeleteObject)
					{
						num2 = 49;
						continue;
					}
					goto IL_0EB6;
				case 7:
					if (A_0 != GdiWmfRecordType.WmfSetDibToDev)
					{
						num2 = 108;
						continue;
					}
					goto IL_0576;
				case 8:
					num2 = 65;
					continue;
				case 9:
					switch (A_0)
					{
					case GdiWmfRecordType.WmfRealizePalette:
						goto IL_02C4;
					case (GdiWmfRecordType)54:
						goto IL_0FF7;
					case GdiWmfRecordType.WmfSetPalEntries:
						goto IL_0B5B;
					default:
						num2 = 116;
						continue;
					}
					break;
				case 10:
					num2 = 118;
					continue;
				case 11:
					if (A_0 <= GdiWmfRecordType.WmfFrameRegion)
					{
						num2 = 34;
						continue;
					}
					num2 = 21;
					continue;
				case 12:
					num2 = 95;
					continue;
				case 13:
					if (A_0 <= GdiWmfRecordType.WmfSetTextAlign)
					{
						num2 = 31;
						continue;
					}
					num2 = 28;
					continue;
				case 14:
					num2 = 6;
					continue;
				case 15:
					if (A_0 != GdiWmfRecordType.WmfDibCreatePatternBrush)
					{
						num2 = 119;
						continue;
					}
					goto IL_0814;
				case 16:
					num2 = 90;
					continue;
				case 17:
					num2 = 64;
					continue;
				case 18:
					goto IL_0952;
				case 19:
					num2 = 40;
					continue;
				case 20:
					switch (A_0)
					{
					case GdiWmfRecordType.WmfCreatePenIndirect:
						goto IL_02D3;
					case GdiWmfRecordType.WmfCreateFontIndirect:
						goto IL_0F19;
					case GdiWmfRecordType.WmfCreateBrushIndirect:
						goto IL_0EC5;
					default:
						num2 = 35;
						continue;
					}
					break;
				case 21:
					if (A_0 != GdiWmfRecordType.WmfAnimatePalette)
					{
						num2 = 10;
						continue;
					}
					goto IL_0702;
				case 22:
					num2 = 85;
					continue;
				case 23:
					switch (A_0)
					{
					case GdiWmfRecordType.WmfPolygon:
						goto IL_078B;
					case GdiWmfRecordType.WmfPolyline:
						goto IL_09DF;
					default:
						num2 = 33;
						continue;
					}
					break;
				case 24:
					goto IL_035F;
				case 25:
					if (A_0 <= GdiWmfRecordType.WmfSETLAYOUT)
					{
						num2 = 1;
						continue;
					}
					num2 = 115;
					continue;
				case 26:
					if (A_0 != GdiWmfRecordType.WmfFrameRegion)
					{
						num2 = 54;
						continue;
					}
					goto IL_03CA;
				case 27:
					if (A_0 != GdiWmfRecordType.WmfPie)
					{
						num2 = 12;
						continue;
					}
					goto IL_0287;
				case 28:
					if (A_0 != GdiWmfRecordType.WmfResizePalette)
					{
						num2 = 99;
						continue;
					}
					goto IL_0F28;
				case 29:
					num2 = 76;
					continue;
				case 30:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num2 = 46;
						continue;
					}
					break;
				case 31:
					num2 = 66;
					continue;
				case 32:
					if (A_0 <= GdiWmfRecordType.WmfTextOut)
					{
						num2 = 97;
						continue;
					}
					num2 = 53;
					continue;
				case 33:
					num2 = 84;
					continue;
				case 34:
					num2 = 4;
					continue;
				case 35:
					num2 = 23;
					continue;
				case 36:
					if (A_0 <= GdiWmfRecordType.WmfSelectPalette)
					{
						num2 = 81;
						continue;
					}
					num2 = 20;
					continue;
				case 37:
					num2 = 52;
					continue;
				case 38:
					num2 = 71;
					continue;
				case 39:
					num2 = 91;
					continue;
				case 40:
					goto IL_0552;
				case 41:
					num2 = 121;
					continue;
				case 42:
					num2 = 45;
					continue;
				case 43:
					num2 = 96;
					continue;
				case 44:
					if (A_0 != GdiWmfRecordType.WmfCreatePalette)
					{
						num2 = 63;
						continue;
					}
					goto IL_0E5B;
				case 45:
					goto IL_0D3A;
				case 46:
					goto IL_0A4E;
				case 47:
					if (A_0 != GdiWmfRecordType.WmfChord)
					{
						num2 = 29;
						continue;
					}
					goto IL_06D5;
				case 48:
					num2 = 109;
					continue;
				case 49:
					num2 = 58;
					continue;
				case 50:
					num2 = 24;
					continue;
				case 51:
					num2 = 77;
					continue;
				case 52:
					if (A_0 <= GdiWmfRecordType.WmfPie)
					{
						num2 = 2;
						continue;
					}
					num2 = 47;
					continue;
				case 53:
					if (A_0 <= GdiWmfRecordType.WmfExtFloodFill)
					{
						num2 = 92;
						continue;
					}
					num2 = 5;
					continue;
				case 54:
					num2 = 101;
					continue;
				case 55:
					num2 = 111;
					continue;
				case 56:
					if (A_0 != GdiWmfRecordType.WmfDibBitBlt)
					{
						num2 = 67;
						continue;
					}
					goto IL_0296;
				case 57:
					num2 = 120;
					continue;
				case 58:
					if (A_0 != GdiWmfRecordType.WmfCreatePatternBrush)
					{
						num2 = 50;
						continue;
					}
					goto IL_0CB6;
				case 59:
					num2 = 7;
					continue;
				case 60:
					if (A_0 != GdiWmfRecordType.WmfPolyPolygon)
					{
						num2 = 68;
						continue;
					}
					goto IL_03BB;
				case 61:
					if (A_0 <= GdiWmfRecordType.WmfRectangle)
					{
						num2 = 83;
						continue;
					}
					num2 = 82;
					continue;
				case 62:
					if (A_0 != GdiWmfRecordType.WmfExtFloodFill)
					{
						num2 = 19;
						continue;
					}
					goto IL_0C01;
				case 63:
					num2 = 73;
					continue;
				case 64:
					goto IL_02BF;
				case 65:
					goto IL_08FC;
				case 66:
					switch (A_0)
					{
					case GdiWmfRecordType.WmfSetBkMode:
						goto IL_04EF;
					case GdiWmfRecordType.WmfSetMapMode:
						goto IL_0E4C;
					case GdiWmfRecordType.WmfSETROP2:
						goto IL_09D0;
					case GdiWmfRecordType.WmfSETRELABS:
						goto IL_0F92;
					case GdiWmfRecordType.WmfSetPolyFillMode:
						goto IL_0B79;
					case GdiWmfRecordType.WmfSetStretchBltMode:
						goto IL_0805;
					case GdiWmfRecordType.WmfSetTextCharExtra:
						goto IL_0756;
					default:
						num2 = 79;
						continue;
					}
					break;
				case 67:
					num2 = 100;
					continue;
				case 68:
					num2 = 62;
					continue;
				case 69:
					num2 = 98;
					continue;
				case 70:
					num2 = 27;
					continue;
				case 71:
					if (A_0 != GdiWmfRecordType.WmfFillRegion)
					{
						num2 = 89;
						continue;
					}
					goto IL_08A4;
				case 72:
					switch (A_0)
					{
					case GdiWmfRecordType.WmfSetBkColor:
						goto IL_0A82;
					case (GdiWmfRecordType)514:
					case (GdiWmfRecordType)515:
					case (GdiWmfRecordType)516:
					case (GdiWmfRecordType)517:
					case (GdiWmfRecordType)518:
					case (GdiWmfRecordType)519:
					case (GdiWmfRecordType)520:
					case (GdiWmfRecordType)528:
					case (GdiWmfRecordType)530:
						goto IL_0FF7;
					case GdiWmfRecordType.WmfSetTextColor:
						goto IL_0F0A;
					case GdiWmfRecordType.WmfSetTextJustification:
						goto IL_0233;
					case GdiWmfRecordType.WmfSetWindowOrg:
						goto IL_079A;
					case GdiWmfRecordType.WmfSetWindowExt:
						goto IL_08B3;
					case GdiWmfRecordType.WmfSetViewportOrg:
						goto IL_02A5;
					case GdiWmfRecordType.WmfSetViewportExt:
						goto IL_0A24;
					case GdiWmfRecordType.WmfOffsetWindowOrg:
						goto IL_0721;
					case GdiWmfRecordType.WmfOffsetViewportOrg:
						goto IL_06A0;
					case GdiWmfRecordType.WmfLineTo:
						goto IL_0E3D;
					case GdiWmfRecordType.WmfMoveTo:
						goto IL_040C;
					default:
						num2 = 39;
						continue;
					}
					break;
				case 73:
					goto IL_0DAD;
				case 74:
					if (A_0 != GdiWmfRecordType.WmfDibStretchBlt)
					{
						num2 = 59;
						continue;
					}
					goto IL_05CD;
				case 75:
					goto IL_024D;
				case 76:
					if (A_0 != GdiWmfRecordType.WmfBITBLT)
					{
						num2 = 104;
						continue;
					}
					goto IL_06E4;
				case 77:
					goto IL_0A3E;
				case 78:
					num2 = 32;
					continue;
				case 79:
					num2 = 110;
					continue;
				case 80:
					goto IL_071C;
				case 81:
					num2 = 88;
					continue;
				case 82:
					if (A_0 <= GdiWmfRecordType.WmfCreateRegion)
					{
						num2 = 78;
						continue;
					}
					num2 = 112;
					continue;
				case 83:
					num2 = 25;
					continue;
				case 84:
					switch (A_0)
					{
					case GdiWmfRecordType.WmfScaleWindowExt:
						goto IL_0895;
					case (GdiWmfRecordType)1041:
					case (GdiWmfRecordType)1043:
					case (GdiWmfRecordType)1044:
					case (GdiWmfRecordType)1047:
					case (GdiWmfRecordType)1050:
						goto IL_0FF7;
					case GdiWmfRecordType.WmfScaleViewportExt:
						goto IL_0C1F;
					case GdiWmfRecordType.WmfExcludeClipRect:
						goto IL_0BF2;
					case GdiWmfRecordType.WmfIntersectClipRect:
						goto IL_0CA7;
					case GdiWmfRecordType.WmfEllipse:
						goto IL_0B17;
					case GdiWmfRecordType.WmfFloodFill:
						goto IL_098C;
					case GdiWmfRecordType.WmfRectangle:
						goto IL_0B26;
					default:
						num2 = 17;
						continue;
					}
					break;
				case 85:
					goto IL_0A1F;
				case 86:
					num2 = 18;
					continue;
				case 87:
					if (A_0 != GdiWmfRecordType.WmfEscape)
					{
						num2 = 16;
						continue;
					}
					goto IL_0D20;
				case 88:
					if (A_0 != GdiWmfRecordType.WmfSetMapperFlags)
					{
						num2 = 69;
						continue;
					}
					goto IL_06F3;
				case 89:
					num2 = 80;
					continue;
				case 90:
					if (A_0 != GdiWmfRecordType.WmfCreateRegion)
					{
						num2 = 0;
						continue;
					}
					goto IL_0D65;
				case 91:
					if (A_0 != GdiWmfRecordType.WmfOffsetClipRgn)
					{
						num2 = 38;
						continue;
					}
					goto IL_0B6A;
				case 92:
					num2 = 60;
					continue;
				case 93:
					if (A_0 != GdiWmfRecordType.WmfArc)
					{
						num2 = 70;
						continue;
					}
					goto IL_099B;
				case 94:
					if (A_0 != GdiWmfRecordType.WmfStretchDib)
					{
						num2 = 51;
						continue;
					}
					goto IL_0E2E;
				case 95:
					goto IL_0407;
				case 96:
					if (A_0 <= GdiWmfRecordType.WmfSaveDC)
					{
						num2 = 113;
						continue;
					}
					num2 = 9;
					continue;
				case 97:
					num2 = 11;
					continue;
				case 98:
					if (A_0 != GdiWmfRecordType.WmfSelectPalette)
					{
						num2 = 107;
						continue;
					}
					goto IL_0B08;
				case 99:
					num2 = 15;
					continue;
				case 100:
					goto IL_07B4;
				case 101:
					goto IL_0EDF;
				case 102:
					if (A_0 <= GdiWmfRecordType.WmfCreatePalette)
					{
						num2 = 43;
						continue;
					}
					num2 = 13;
					continue;
				case 103:
					num2 = 26;
					continue;
				case 104:
					num2 = 56;
					continue;
				case 105:
					goto IL_0571;
				case 106:
					if (A_0 != GdiWmfRecordType.None)
					{
						num2 = 48;
						continue;
					}
					goto IL_0CC5;
				case 107:
					num2 = 75;
					continue;
				case 108:
					num2 = 94;
					continue;
				case 109:
					if (A_0 != GdiWmfRecordType.WmfSaveDC)
					{
						num2 = 22;
						continue;
					}
					goto IL_0C2E;
				case 110:
					switch (A_0)
					{
					case GdiWmfRecordType.WmfRestoreDC:
						goto IL_0628;
					case (GdiWmfRecordType)296:
					case (GdiWmfRecordType)297:
						goto IL_0FF7;
					case GdiWmfRecordType.WmfInvertRegion:
						goto IL_0B88;
					case GdiWmfRecordType.WmfPaintRegion:
						goto IL_0C3D;
					case GdiWmfRecordType.WmfSelectClipRegion:
						goto IL_0252;
					case GdiWmfRecordType.WmfSelectObject:
						goto IL_0474;
					case GdiWmfRecordType.WmfSetTextAlign:
						goto IL_0E1F;
					default:
						num2 = 8;
						continue;
					}
					break;
				case 111:
					if (A_0 != GdiWmfRecordType.WmfExtTextOut)
					{
						num2 = 41;
						continue;
					}
					goto IL_0F83;
				case 112:
					if (A_0 <= GdiWmfRecordType.WmfDibBitBlt)
					{
						num2 = 37;
						continue;
					}
					num2 = 117;
					continue;
				case 113:
					num2 = 106;
					continue;
				case 114:
					num2 = 87;
					continue;
				case 115:
					if (A_0 <= GdiWmfRecordType.WmfFillRegion)
					{
						num2 = 57;
						continue;
					}
					num2 = 36;
					continue;
				case 116:
					num2 = 44;
					continue;
				case 117:
					if (A_0 <= GdiWmfRecordType.WmfSTRETCHBLT)
					{
						num2 = 55;
						continue;
					}
					num2 = 74;
					continue;
				case 118:
					if (A_0 != GdiWmfRecordType.WmfTextOut)
					{
						num2 = 42;
						continue;
					}
					goto IL_0BE3;
				case 119:
					num2 = 3;
					continue;
				case 120:
					if (A_0 <= GdiWmfRecordType.WmfCreatePatternBrush)
					{
						num2 = 14;
						continue;
					}
					num2 = 72;
					continue;
				case 121:
					if (A_0 != GdiWmfRecordType.WmfSTRETCHBLT)
					{
						num2 = 30;
						continue;
					}
					goto IL_0557;
				}
				break;
			}
		}
		IL_0224:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f삑ﮓ\ue395\uf697ﺙ캛ﮝ쎟횡", num);
		IL_0233:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑\uf193\ue295첗ﾙ\ue49b\uea9d\uea9f힡힣튥솧첩얫춭톯욱\uddb3\ud9b5횷", num);
		IL_024D:
		goto IL_0FF7;
		IL_0252:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑\uf193歹ﶗ蓮\ue89b\udd9d첟쮡풣\uf4a5춧충얫솭\udeaf", num);
		IL_0287:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f슑ﶓ\uf395", num);
		IL_0296:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f횑ﶓ\uf495\uda97\uf399\ue89b\udc9d첟횡", num);
		IL_02A5:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑\uf193\ue295캗\uf399鍊\ue99d킟춡횣튥\ue7a7\ud8a9쮫", num);
		IL_02BF:
		goto IL_0FF7;
		IL_02C4:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f삑\uf193\uf795\uf497\uf399\ue69bﮝ\uf09f쎡좣쎥\udca7\udea9즫", num);
		IL_02D3:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f톑\ue693\uf395聯\uee99鍊캝얟첡\ueda3좥첧쎩\udeab쮭펯욱", num);
		IL_035F:
		goto IL_0FF7;
		IL_03BB:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f슑ﮓ歹\ue197쪙\uf39b\uf29d\ud99f얡쮣좥", num);
		IL_03CA:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f풑\ue693\uf795\uf597ﾙ캛ﮝ잟쮡쮣좥", num);
		IL_0407:
		goto IL_0FF7;
		IL_040C:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f\udf91ﮓ\ue095ﶗ캙\uf39b", num);
		IL_0474:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑\uf193歹ﶗ蓮\ue89b톝슟좡솣얥\udca7", num);
		IL_04EF:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑\uf193\ue295\uda97\uf199톛\uf19d쒟잡", num);
		IL_0552:
		goto IL_0FF7;
		IL_0557:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑삓쒕\udd97캙\udf9b횝\ue29f\ueea1\uf0a3", num);
		IL_0571:
		goto IL_0FF7;
		IL_0576:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑\uf193\ue295\udc97\uf399ﺛ쪝쾟\ue6a1솣킥", num);
		IL_05CD:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f횑ﶓ\uf495쮗\uee99\uee9bﮝ풟송첣\ue4a5쒧\udea9", num);
		IL_0628:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f삑\uf193\ue595\uec97\uf599\uee9bﮝ\ue49f\ue1a1", num);
		IL_06A0:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f\udd91\uf293\uf095\ueb97ﾙ\ue89b좝즟잡펣횥잧\ud8a9\ud8ab\ue1ad슯햱", num);
		IL_06D5:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f톑ﲓ秊\uea97ﺙ", num);
		IL_06E4:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f킑\udd93슕\uda97횙좛", num);
		IL_06F3:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑\uf193\ue295햗ﮙ\uec9b\uee9d얟킡\ue2a3쪥즧충\udfab", num);
		IL_0702:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f펑望ﾕ\uf597ﮙ\ue89bﮝ\uf09f쎡좣쎥\udca7\udea9즫", num);
		IL_071C:
		goto IL_0FF7;
		IL_0721:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f\udd91\uf293\uf095\ueb97ﾙ\ue89b증즟첡삣즥\udfa7\ue5a9\udeab즭", num);
		IL_0756:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑\uf193\ue295첗ﾙ\ue49b\uea9d\ue39f쪡얣풥\ueda7튩\ud8ab\udcad톯", num);
		IL_078B:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f슑ﮓ歹\ue197ﶙ\uf39b\uf09d", num);
		IL_079A:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑\uf193\ue295쾗\uf399\uf29b瞧쾟햡\ueba3풥쾧", num);
		IL_07B4:
		goto IL_0FF7;
		IL_0805:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑\uf193\ue295쮗\uee99\uee9bﮝ풟송첣\ue4a5쒧\udea9\ue1ab솭풯ힱ", num);
		IL_0814:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f횑ﶓ\uf495\udb97\ue899鍊ﾝ풟잡\uf4a3장\udca7\udea9즫\udcad\udeaf\uf0b1욳쎵쮷특", num);
		IL_0895:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑\uf793\uf795\uf497ﾙ쮛\uf79d캟욡쮣톥\ueda7튩\ud8ab", num);
		IL_08A4:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f풑ﶓ歹\uf497좙鍊劣즟춡쪣", num);
		IL_08B3:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑\uf193\ue295쾗\uf399\uf29b瞧쾟햡\ue1a3\udea5\udca7", num);
		IL_08FC:
		IL_0952:
		goto IL_0FF7;
		IL_097D:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f슑햓슕\uda97횙좛", num);
		IL_098C:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f풑\uf893秊\uf797ﺙ\uda9b\uf79d첟캡", num);
		IL_099B:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f펑\ue693\uf595", num);
		IL_09D0:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑톓슕쪗햙첛겝", num);
		IL_09DF:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f슑ﮓ歹\ue197\uf699\uf59b\uf09d얟", num);
		IL_0A1F:
		goto IL_0FF7;
		IL_0A24:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑\uf193\ue295캗\uf399鍊\ue99d킟춡횣튥\ueda7튩\ud8ab", num);
		IL_0A3E:
		IL_0A4E:
		goto IL_0FF7;
		IL_0A82:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑\uf193\ue295\uda97\uf199\udf9b\uf19d첟춡횣", num);
		IL_0B08:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑\uf193歹ﶗ蓮\ue89b캝솟캡솣튥\udca7쾩", num);
		IL_0B17:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f힑\uf893歹\uf197\uea99\uef9bﮝ", num);
		IL_0B26:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f삑\uf193\uf595\uec97ﮙ\uf29b劣첟잡", num);
		IL_0B5B:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑\uf193\ue295좗ﮙ\uf09b\udb9d캟횡횣쾥춧\ud9a9", num);
		IL_0B6A:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f\udd91\uf293\uf095\ueb97ﾙ\ue89b\udd9d첟쮡풣\uf4a5쾧쒩", num);
		IL_0B79:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑\uf193\ue295좗\uf599\uf09b\ue79d\ue69f쮡좣쪥\ue5a7얩좫쮭", num);
		IL_0B88:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f\udb91望\ue095ﶗ\ue899\ue89b첝얟얡춣즥욧", num);
		IL_0BE3:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f욑\uf193\uee95\uec97햙\ue99b\uea9d", num);
		IL_0BF2:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f힑\uec93\uf595\uf497\uef99\uf89bﮝ\ue39f캡춣횥盛쾩쾫\udaad", num);
		IL_0C01:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f힑\uec93\ue295\ude97\uf699\uf39b\uf19d쒟\ue4a1춣쪥쒧", num);
		IL_0C10:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑\uf193\ue295좗\uf399\ue49bﮝ첟", num);
		IL_0C1F:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑\uf793\uf795\uf497ﾙ쪛\uf79d얟햡풣즥\udaa7\udea9\ue9ab횭쒯", num);
		IL_0C2E:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑\uf593\ue095ﶗ\ude99\udf9b", num);
		IL_0C3D:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f슑\uf593ﾕ\uf697\uee99캛ﮝ잟쮡쮣좥", num);
		IL_0C4C:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑톓슕풗\udb99얛톝\uf59f\uf6a1", num);
		IL_0CA7:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f\udb91望\ue295ﶗ\ue899\uef9bﮝ쎟횡\ue7a3쪥솧\udaa9ﺫ쮭펯욱", num);
		IL_0CB6:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f톑\ue693\uf395聯\uee99鍊캝솟횡킣쎥\udaa7쒩\ueeab\udcad얯솱\udcb3", num);
		IL_0CC5:
		return PdfNamedAction.b("슋\ue18dﺏ\uf791", num);
		IL_0D20:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f힑\ue793\uf595聯\uea99鍊", num);
		IL_0D3A:
		goto IL_0FF7;
		IL_0D65:
		if (true)
		{
		}
		return PdfNamedAction.b("\udb8b\ue38d\uf68f톑\ue693\uf395聯\uee99鍊첝얟얡춣즥욧", num);
		IL_0DAD:
		goto IL_0FF7;
		IL_0E1F:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑\uf193\ue295첗ﾙ\ue49b\uea9d\ue19f캡춣솥욧", num);
		IL_0E2E:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑\ue093\ue495ﶗ\uee99ﾛ\uf69d\ue49f쮡욣", num);
		IL_0E3D:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f\ude91ﶓ\uf895ﶗ캙\uf39b", num);
		IL_0E4C:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑\uf193\ue295햗ﮙ\uec9b펝쾟욡솣", num);
		IL_0E5B:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f톑\ue693\uf395聯\uee99鍊캝솟캡솣튥\udca7쾩", num);
		IL_0EB6:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f횑\uf193歹ﶗ\uee99鍊톝슟좡솣얥\udca7", num);
		IL_0EC5:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f톑\ue693\uf395聯\uee99鍊\udc9d튟힡힣캥\ue1a7쒩좫잭슯ힱힳ습", num);
		IL_0EDF:
		goto IL_0FF7;
		IL_0F0A:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑\uf193\ue295첗ﾙ\ue49b\uea9d\ue39f춡좣즥\udaa7", num);
		IL_0F19:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f톑\ue693\uf395聯\uee99鍊\ud89d쾟첡킣\uefa5욧캩얫\udcad햯톱삳", num);
		IL_0F28:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f삑\uf193\ue595\uf197\ue099鍊캝솟캡솣튥\udca7쾩", num);
		IL_0F83:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f힑\uec93\ue295첗ﾙ\ue49b\uea9d\uef9f힡킣", num);
		IL_0F92:
		return PdfNamedAction.b("\udb8b\ue38d\uf68f솑톓슕쪗\udf99킛\udf9d\ue29f\uf1a1", num);
		IL_0FF7:
		return string.Empty;
	}

	// Token: 0x06002542 RID: 9538 RVA: 0x001CCDB4 File Offset: 0x001CBDB4
	public static string ᜀ(GdiTernaryRasterOperation A_0)
	{
		int num = 18;
		for (;;)
		{
			int num2 = 17;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 54;
					continue;
				case 1:
					if (A_0 != GdiTernaryRasterOperation.SrcPaint)
					{
						num2 = 41;
						continue;
					}
					goto IL_0217;
				case 2:
					num2 = 56;
					continue;
				case 3:
					if (A_0 <= GdiTernaryRasterOperation.Blackness)
					{
						num2 = 33;
						continue;
					}
					num2 = 46;
					continue;
				case 4:
					if (A_0 <= GdiTernaryRasterOperation.MergePaint)
					{
						num2 = 44;
						continue;
					}
					num2 = 37;
					continue;
				case 5:
					if (A_0 != GdiTernaryRasterOperation.NotSrcCopy)
					{
						num2 = 2;
						continue;
					}
					goto IL_045F;
				case 6:
					goto IL_01DD;
				case 7:
					goto IL_0498;
				case 8:
					num2 = 25;
					continue;
				case 9:
					num2 = 23;
					continue;
				case 10:
					num2 = 26;
					continue;
				case 11:
					if (A_0 <= GdiTernaryRasterOperation.SrcCopy)
					{
						num2 = 32;
						continue;
					}
					if (true)
					{
					}
					num2 = 52;
					continue;
				case 12:
					num2 = 19;
					continue;
				case 13:
					if (A_0 != GdiTernaryRasterOperation.CaptureBlt)
					{
						num2 = 9;
						continue;
					}
					goto IL_01B4;
				case 14:
					if (A_0 != GdiTernaryRasterOperation.PatCopy)
					{
						num2 = 51;
						continue;
					}
					goto IL_017F;
				case 15:
					num2 = 45;
					continue;
				case 16:
					if (A_0 != GdiTernaryRasterOperation.SrcInvert)
					{
						num2 = 55;
						continue;
					}
					goto IL_04C0;
				case 17:
					if (A_0 <= GdiTernaryRasterOperation.SrcAnd)
					{
						num2 = 10;
						continue;
					}
					num2 = 11;
					continue;
				case 18:
					num2 = 30;
					continue;
				case 19:
					goto IL_0382;
				case 20:
					num2 = 31;
					continue;
				case 21:
					num2 = 16;
					continue;
				case 22:
					if (A_0 != GdiTernaryRasterOperation.D)
					{
						num2 = 40;
						continue;
					}
					goto IL_05A1;
				case 23:
					goto IL_032D;
				case 24:
					num2 = 27;
					continue;
				case 25:
					if (A_0 != GdiTernaryRasterOperation.SrcCopy)
					{
						num2 = 49;
						continue;
					}
					goto IL_01C3;
				case 26:
					if (A_0 <= GdiTernaryRasterOperation.NotSrcCopy)
					{
						num2 = 50;
						continue;
					}
					num2 = 47;
					continue;
				case 27:
					if (A_0 != GdiTernaryRasterOperation.DstInvert)
					{
						num2 = 20;
						continue;
					}
					goto IL_0124;
				case 28:
					num2 = 1;
					continue;
				case 29:
					if (A_0 != GdiTernaryRasterOperation.NoMirrorBitmap)
					{
						num2 = 0;
						continue;
					}
					goto IL_02C7;
				case 30:
					goto IL_0231;
				case 31:
					goto IL_0363;
				case 32:
					num2 = 4;
					continue;
				case 33:
					num2 = 29;
					continue;
				case 34:
					num2 = 5;
					continue;
				case 35:
					goto IL_0479;
				case 36:
					if (A_0 != GdiTernaryRasterOperation.PatInvert)
					{
						num2 = 21;
						continue;
					}
					goto IL_05D0;
				case 37:
					if (A_0 != GdiTernaryRasterOperation.MergeCopy)
					{
						num2 = 8;
						continue;
					}
					goto IL_05DF;
				case 38:
					if (A_0 != GdiTernaryRasterOperation.PatPaint)
					{
						num2 = 15;
						continue;
					}
					goto IL_0208;
				case 39:
					num2 = 13;
					continue;
				case 40:
					num2 = 42;
					continue;
				case 41:
					num2 = 14;
					continue;
				case 42:
					if (A_0 != GdiTernaryRasterOperation.MergePaint)
					{
						num2 = 18;
						continue;
					}
					goto IL_051B;
				case 43:
					if (A_0 != GdiTernaryRasterOperation.SrcErase)
					{
						num2 = 24;
						continue;
					}
					goto IL_047E;
				case 44:
					num2 = 22;
					continue;
				case 45:
					if (A_0 != GdiTernaryRasterOperation.Whiteness)
					{
						num2 = 39;
						continue;
					}
					goto IL_05EE;
				case 46:
					goto IL_0500;
				case 47:
					if (A_0 <= GdiTernaryRasterOperation.DstInvert)
					{
						num2 = 53;
						continue;
					}
					num2 = 36;
					continue;
				case 48:
					num2 = 7;
					continue;
				case 49:
					num2 = 35;
					continue;
				case 50:
					num2 = 3;
					continue;
				case 51:
					num2 = 6;
					continue;
				case 52:
					if (A_0 <= GdiTernaryRasterOperation.PatCopy)
					{
						num2 = 28;
						continue;
					}
					num2 = 38;
					continue;
				case 53:
					num2 = 43;
					continue;
				case 54:
					if (A_0 == GdiTernaryRasterOperation.Blackness)
					{
						goto IL_05FD;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0500;
					default:
						if (false)
						{
						}
						num2 = 48;
						continue;
					}
					break;
				case 55:
					num2 = 57;
					continue;
				case 56:
					goto IL_028D;
				case 57:
					if (A_0 != GdiTernaryRasterOperation.SrcAnd)
					{
						num2 = 12;
						continue;
					}
					goto IL_02B8;
				}
				break;
				IL_0500:
				if (A_0 == GdiTernaryRasterOperation.NotSrcErase)
				{
					goto IL_0368;
				}
				num2 = 34;
			}
		}
		IL_0124:
		return PdfNamedAction.b("풏\ue191\ue093\udf95\uf697\uec99鍊\uec9d풟", num);
		IL_017F:
		return PdfNamedAction.b("삏\uf391\ue093햕\uf797\uea99\ue59b", num);
		IL_01B4:
		return PdfNamedAction.b("펏\uf391\ue493\ue295\ued97\ue899鍊\udc9d첟횡", num);
		IL_01C3:
		return PdfNamedAction.b("쎏\ue091\uf793햕\uf797\uea99\ue59b", num);
		IL_01DD:
		goto IL_0658;
		IL_0208:
		return PdfNamedAction.b("삏\uf391\ue093욕聯\uf399\uf29b\uea9d", num);
		IL_0217:
		return PdfNamedAction.b("쎏\ue091\uf793욕聯\uf399\uf29b\uea9d", num);
		IL_0231:
		IL_028D:
		goto IL_0658;
		IL_02B8:
		return PdfNamedAction.b("쎏\ue091\uf793힕\uf697ﺙ", num);
		IL_02C7:
		return PdfNamedAction.b("\ude8f\ufd91\ud993ﾕ\uea97\ue899\uf39b\uec9d\ue29f쮡킣쮥즧\udaa9", num);
		IL_032D:
		IL_0363:
		goto IL_0658;
		IL_0368:
		return PdfNamedAction.b("\ude8f\ufd91\ue093얕\uea97蓮\ud99b\uec9d솟톡솣", num);
		IL_0382:
		goto IL_0658;
		IL_045F:
		return PdfNamedAction.b("\ude8f\ufd91\ue093얕\uea97蓮\udf9b\uf19d킟\udba1", num);
		IL_0479:
		goto IL_0658;
		IL_047E:
		return PdfNamedAction.b("쎏\ue091\uf793펕\uea97ﮙ\uef9bﮝ", num);
		IL_0498:
		goto IL_0658;
		IL_04C0:
		return PdfNamedAction.b("쎏\ue091\uf793\udf95\uf697\uec99鍊\uec9d풟", num);
		IL_051B:
		return PdfNamedAction.b("\udd8f\uf791\ue693\uf195ﶗ쪙ﶛ\uf79d캟횡", num);
		IL_05A1:
		return PdfNamedAction.b("풏", num);
		IL_05D0:
		return PdfNamedAction.b("삏\uf391\ue093\udf95\uf697\uec99鍊\uec9d풟", num);
		IL_05DF:
		return PdfNamedAction.b("\udd8f\uf791\ue693\uf195ﶗ\ud999\uf39b\uee9d\ud99f", num);
		IL_05EE:
		return PdfNamedAction.b("잏晴ﶓ\ue295ﶗ\uf499鍊\ued9d펟", num);
		IL_05FD:
		return PdfNamedAction.b("튏ﺑ\uf593\uf595\uf397\uf499鍊\ued9d펟", num);
		IL_0658:
		return string.Format(PdfNamedAction.b("\ueb8fꊑ\ue993", num), (int)A_0);
	}
}
