using System;

namespace Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player
{
	// Token: 0x02000D97 RID: 3479
	internal enum GdiWmfRecordType
	{
		// Token: 0x04004FA5 RID: 20389
		None,
		// Token: 0x04004FA6 RID: 20390
		WmfSetBkColor = 513,
		// Token: 0x04004FA7 RID: 20391
		WmfSetBkMode = 258,
		// Token: 0x04004FA8 RID: 20392
		WmfSetMapMode,
		// Token: 0x04004FA9 RID: 20393
		WmfSETROP2,
		// Token: 0x04004FAA RID: 20394
		WmfSETRELABS,
		// Token: 0x04004FAB RID: 20395
		WmfSetPolyFillMode,
		// Token: 0x04004FAC RID: 20396
		WmfSetStretchBltMode,
		// Token: 0x04004FAD RID: 20397
		WmfSetTextCharExtra,
		// Token: 0x04004FAE RID: 20398
		WmfSetTextColor = 521,
		// Token: 0x04004FAF RID: 20399
		WmfSetTextJustification,
		// Token: 0x04004FB0 RID: 20400
		WmfSetWindowOrg,
		// Token: 0x04004FB1 RID: 20401
		WmfSetWindowExt,
		// Token: 0x04004FB2 RID: 20402
		WmfSetViewportOrg,
		// Token: 0x04004FB3 RID: 20403
		WmfSetViewportExt,
		// Token: 0x04004FB4 RID: 20404
		WmfOffsetWindowOrg,
		// Token: 0x04004FB5 RID: 20405
		WmfScaleWindowExt = 1040,
		// Token: 0x04004FB6 RID: 20406
		WmfOffsetViewportOrg = 529,
		// Token: 0x04004FB7 RID: 20407
		WmfScaleViewportExt = 1042,
		// Token: 0x04004FB8 RID: 20408
		WmfLineTo = 531,
		// Token: 0x04004FB9 RID: 20409
		WmfMoveTo,
		// Token: 0x04004FBA RID: 20410
		WmfExcludeClipRect = 1045,
		// Token: 0x04004FBB RID: 20411
		WmfIntersectClipRect,
		// Token: 0x04004FBC RID: 20412
		WmfArc = 2071,
		// Token: 0x04004FBD RID: 20413
		WmfEllipse = 1048,
		// Token: 0x04004FBE RID: 20414
		WmfFloodFill,
		// Token: 0x04004FBF RID: 20415
		WmfPie = 2074,
		// Token: 0x04004FC0 RID: 20416
		WmfRectangle = 1051,
		// Token: 0x04004FC1 RID: 20417
		WmfRoundRect = 1564,
		// Token: 0x04004FC2 RID: 20418
		WmfPATBLT,
		// Token: 0x04004FC3 RID: 20419
		WmfSaveDC = 30,
		// Token: 0x04004FC4 RID: 20420
		WmfSetPixel = 1055,
		// Token: 0x04004FC5 RID: 20421
		WmfOffsetClipRgn = 544,
		// Token: 0x04004FC6 RID: 20422
		WmfTextOut = 1313,
		// Token: 0x04004FC7 RID: 20423
		WmfBITBLT = 2338,
		// Token: 0x04004FC8 RID: 20424
		WmfSTRETCHBLT = 2851,
		// Token: 0x04004FC9 RID: 20425
		WmfPolygon = 804,
		// Token: 0x04004FCA RID: 20426
		WmfPolyline,
		// Token: 0x04004FCB RID: 20427
		WmfEscape = 1574,
		// Token: 0x04004FCC RID: 20428
		WmfRestoreDC = 295,
		// Token: 0x04004FCD RID: 20429
		WmfFillRegion = 552,
		// Token: 0x04004FCE RID: 20430
		WmfFrameRegion = 1065,
		// Token: 0x04004FCF RID: 20431
		WmfInvertRegion = 298,
		// Token: 0x04004FD0 RID: 20432
		WmfPaintRegion,
		// Token: 0x04004FD1 RID: 20433
		WmfSelectClipRegion,
		// Token: 0x04004FD2 RID: 20434
		WmfSelectObject,
		// Token: 0x04004FD3 RID: 20435
		WmfSetTextAlign,
		// Token: 0x04004FD4 RID: 20436
		WmfChord = 2096,
		// Token: 0x04004FD5 RID: 20437
		WmfSetMapperFlags = 561,
		// Token: 0x04004FD6 RID: 20438
		WmfExtTextOut = 2610,
		// Token: 0x04004FD7 RID: 20439
		WmfSetDibToDev = 3379,
		// Token: 0x04004FD8 RID: 20440
		WmfSelectPalette = 564,
		// Token: 0x04004FD9 RID: 20441
		WmfRealizePalette = 53,
		// Token: 0x04004FDA RID: 20442
		WmfAnimatePalette = 1078,
		// Token: 0x04004FDB RID: 20443
		WmfSetPalEntries = 55,
		// Token: 0x04004FDC RID: 20444
		WmfPolyPolygon = 1336,
		// Token: 0x04004FDD RID: 20445
		WmfResizePalette = 313,
		// Token: 0x04004FDE RID: 20446
		WmfDibBitBlt = 2368,
		// Token: 0x04004FDF RID: 20447
		WmfDibStretchBlt = 2881,
		// Token: 0x04004FE0 RID: 20448
		WmfDibCreatePatternBrush = 322,
		// Token: 0x04004FE1 RID: 20449
		WmfStretchDib = 3907,
		// Token: 0x04004FE2 RID: 20450
		WmfExtFloodFill = 1352,
		// Token: 0x04004FE3 RID: 20451
		WmfSETLAYOUT = 329,
		// Token: 0x04004FE4 RID: 20452
		WmfDeleteObject = 496,
		// Token: 0x04004FE5 RID: 20453
		WmfCreatePalette = 247,
		// Token: 0x04004FE6 RID: 20454
		WmfCreatePatternBrush = 505,
		// Token: 0x04004FE7 RID: 20455
		WmfCreatePenIndirect = 762,
		// Token: 0x04004FE8 RID: 20456
		WmfCreateFontIndirect,
		// Token: 0x04004FE9 RID: 20457
		WmfCreateBrushIndirect,
		// Token: 0x04004FEA RID: 20458
		WmfCreateRegion = 1791
	}
}
