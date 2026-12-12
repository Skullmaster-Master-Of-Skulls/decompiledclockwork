using System;

namespace Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player
{
	// Token: 0x02000D98 RID: 3480
	internal enum GdiEmfRecordType
	{
		// Token: 0x04004FEC RID: 20460
		None,
		// Token: 0x04004FED RID: 20461
		EmfHeader,
		// Token: 0x04004FEE RID: 20462
		EmfPolyBezier,
		// Token: 0x04004FEF RID: 20463
		EmfPolygon,
		// Token: 0x04004FF0 RID: 20464
		EmfPolyline,
		// Token: 0x04004FF1 RID: 20465
		EmfPolyBezierTo,
		// Token: 0x04004FF2 RID: 20466
		EmfPolylineTo,
		// Token: 0x04004FF3 RID: 20467
		EmfPolyPolyline,
		// Token: 0x04004FF4 RID: 20468
		EmfPolyPolygon,
		// Token: 0x04004FF5 RID: 20469
		EmfSetWindowExtEx,
		// Token: 0x04004FF6 RID: 20470
		EmfSetWindowOrgEx,
		// Token: 0x04004FF7 RID: 20471
		EmfSetViewportExtEx,
		// Token: 0x04004FF8 RID: 20472
		EmfSetViewportOrgEx,
		// Token: 0x04004FF9 RID: 20473
		EmfSetBrushOrgEx,
		// Token: 0x04004FFA RID: 20474
		EmfEOF,
		// Token: 0x04004FFB RID: 20475
		EmfSetPixelV,
		// Token: 0x04004FFC RID: 20476
		EmfSetMapperFlags,
		// Token: 0x04004FFD RID: 20477
		EmfSetMapMode,
		// Token: 0x04004FFE RID: 20478
		EmfSetBkMode,
		// Token: 0x04004FFF RID: 20479
		EmfSetPolyFillMode,
		// Token: 0x04005000 RID: 20480
		EmfSetROP2,
		// Token: 0x04005001 RID: 20481
		EmfSetStretchBltMode,
		// Token: 0x04005002 RID: 20482
		EmfSetTextAlign,
		// Token: 0x04005003 RID: 20483
		EmfSetColorAdjustment,
		// Token: 0x04005004 RID: 20484
		EmfSetTextColor,
		// Token: 0x04005005 RID: 20485
		EmfSetBkColor,
		// Token: 0x04005006 RID: 20486
		EmfOffsetClipRgn,
		// Token: 0x04005007 RID: 20487
		EmfMoveToEx,
		// Token: 0x04005008 RID: 20488
		EmfSetMetaRgn,
		// Token: 0x04005009 RID: 20489
		EmfExcludeClipRect,
		// Token: 0x0400500A RID: 20490
		EmfIntersectClipRect,
		// Token: 0x0400500B RID: 20491
		EmfScaleViewportExtEx,
		// Token: 0x0400500C RID: 20492
		EmfScaleWindowExtEx,
		// Token: 0x0400500D RID: 20493
		EmfSaveDC,
		// Token: 0x0400500E RID: 20494
		EmfRestoreDC,
		// Token: 0x0400500F RID: 20495
		EmfSetWorldTransform,
		// Token: 0x04005010 RID: 20496
		EmfModifyWorldTransform,
		// Token: 0x04005011 RID: 20497
		EmfSelectObject,
		// Token: 0x04005012 RID: 20498
		EmfCreatePen,
		// Token: 0x04005013 RID: 20499
		EmfCreateBrushIndirect,
		// Token: 0x04005014 RID: 20500
		EmfDeleteObject,
		// Token: 0x04005015 RID: 20501
		EmfAngleArc,
		// Token: 0x04005016 RID: 20502
		EmfEllipse,
		// Token: 0x04005017 RID: 20503
		EmfRectangle,
		// Token: 0x04005018 RID: 20504
		EmfRoundRect,
		// Token: 0x04005019 RID: 20505
		EmfArc,
		// Token: 0x0400501A RID: 20506
		EmfChord,
		// Token: 0x0400501B RID: 20507
		EmfPie,
		// Token: 0x0400501C RID: 20508
		EmfSelectPalette,
		// Token: 0x0400501D RID: 20509
		EmfCreatePalette,
		// Token: 0x0400501E RID: 20510
		EmfSetPaletteEntries,
		// Token: 0x0400501F RID: 20511
		EmfResizePalette,
		// Token: 0x04005020 RID: 20512
		EmfRealizePalette,
		// Token: 0x04005021 RID: 20513
		EmfExtFloodFill,
		// Token: 0x04005022 RID: 20514
		EmfLineTo,
		// Token: 0x04005023 RID: 20515
		EmfArcTo,
		// Token: 0x04005024 RID: 20516
		EmfPolyDraw,
		// Token: 0x04005025 RID: 20517
		EmfSetArcDirection,
		// Token: 0x04005026 RID: 20518
		EmfSetMiterLimit,
		// Token: 0x04005027 RID: 20519
		EmfBeginPath,
		// Token: 0x04005028 RID: 20520
		EmfEndPath,
		// Token: 0x04005029 RID: 20521
		EmfCloseFigure,
		// Token: 0x0400502A RID: 20522
		EmfFillPath,
		// Token: 0x0400502B RID: 20523
		EmfStrokeAndFillPath,
		// Token: 0x0400502C RID: 20524
		EmfStrokePath,
		// Token: 0x0400502D RID: 20525
		EmfFlattenPath,
		// Token: 0x0400502E RID: 20526
		EmfWidenPath,
		// Token: 0x0400502F RID: 20527
		EmfSelectClipPath,
		// Token: 0x04005030 RID: 20528
		EmfAbortPath,
		// Token: 0x04005031 RID: 20529
		EmfReserved_069,
		// Token: 0x04005032 RID: 20530
		EmfGdiComment,
		// Token: 0x04005033 RID: 20531
		EmfFillRgn,
		// Token: 0x04005034 RID: 20532
		EmfFrameRgn,
		// Token: 0x04005035 RID: 20533
		EmfInvertRgn,
		// Token: 0x04005036 RID: 20534
		EmfPaintRgn,
		// Token: 0x04005037 RID: 20535
		EmfExtSelectClipRgn,
		// Token: 0x04005038 RID: 20536
		EmfBitBlt,
		// Token: 0x04005039 RID: 20537
		EmfStretchBlt,
		// Token: 0x0400503A RID: 20538
		EmfMaskBlt,
		// Token: 0x0400503B RID: 20539
		EmfPlgBlt,
		// Token: 0x0400503C RID: 20540
		EmfSetDIBitsToDevice,
		// Token: 0x0400503D RID: 20541
		EmfStretchDIBits,
		// Token: 0x0400503E RID: 20542
		EmfExtCreateFontIndirect,
		// Token: 0x0400503F RID: 20543
		EmfExtTextOutA,
		// Token: 0x04005040 RID: 20544
		EmfExtTextOutW,
		// Token: 0x04005041 RID: 20545
		EmfPolyBezier16,
		// Token: 0x04005042 RID: 20546
		EmfPolygon16,
		// Token: 0x04005043 RID: 20547
		EmfPolyline16,
		// Token: 0x04005044 RID: 20548
		EmfPolyBezierTo16,
		// Token: 0x04005045 RID: 20549
		EmfPolylineTo16,
		// Token: 0x04005046 RID: 20550
		EmfPolyPolyline16,
		// Token: 0x04005047 RID: 20551
		EmfPolyPolygon16,
		// Token: 0x04005048 RID: 20552
		EmfPolyDraw16,
		// Token: 0x04005049 RID: 20553
		EmfCreateMonoBrush,
		// Token: 0x0400504A RID: 20554
		EmfCreateDIBPatternBrushPt,
		// Token: 0x0400504B RID: 20555
		EmfExtCreatePen,
		// Token: 0x0400504C RID: 20556
		EmfPolyTextOutA,
		// Token: 0x0400504D RID: 20557
		EmfPolyTextOutW,
		// Token: 0x0400504E RID: 20558
		EmfSetICMMode,
		// Token: 0x0400504F RID: 20559
		EmfCreateColorSpace,
		// Token: 0x04005050 RID: 20560
		EmfSetColorSpace,
		// Token: 0x04005051 RID: 20561
		EmfDeleteColorSpace,
		// Token: 0x04005052 RID: 20562
		EmfGLSRecord,
		// Token: 0x04005053 RID: 20563
		EmfGLSBoundedRecord,
		// Token: 0x04005054 RID: 20564
		EmfPixelFormat,
		// Token: 0x04005055 RID: 20565
		EmfDrawEscape,
		// Token: 0x04005056 RID: 20566
		EmfExtEscape,
		// Token: 0x04005057 RID: 20567
		EmfStartDoc,
		// Token: 0x04005058 RID: 20568
		EmfSmallTextOut,
		// Token: 0x04005059 RID: 20569
		EmfForceUFIMapping,
		// Token: 0x0400505A RID: 20570
		EmfNamedEscape,
		// Token: 0x0400505B RID: 20571
		EmfColorCorrectPalette,
		// Token: 0x0400505C RID: 20572
		EmfSetICMProfileA,
		// Token: 0x0400505D RID: 20573
		EmfSetICMProfileW,
		// Token: 0x0400505E RID: 20574
		EmfAlphaBlend,
		// Token: 0x0400505F RID: 20575
		EmfSetLayout,
		// Token: 0x04005060 RID: 20576
		EmfTransparentBlt,
		// Token: 0x04005061 RID: 20577
		EmfReserved_117,
		// Token: 0x04005062 RID: 20578
		EmfGradientFill,
		// Token: 0x04005063 RID: 20579
		EmfSetLinkedUFIs,
		// Token: 0x04005064 RID: 20580
		EmfSetTextJustification,
		// Token: 0x04005065 RID: 20581
		EmfColorMatchToTargetW,
		// Token: 0x04005066 RID: 20582
		EmfCreateColorSpaceW,
		// Token: 0x04005067 RID: 20583
		EmfMax = 122,
		// Token: 0x04005068 RID: 20584
		EmfMin = 1
	}
}
