using System;

namespace Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player
{
	// Token: 0x02000D99 RID: 3481
	internal enum GdiEmfPlusRecordType
	{
		// Token: 0x0400506A RID: 20586
		EmfPlusHeader = 16385,
		// Token: 0x0400506B RID: 20587
		EmfPlusEndOfFile,
		// Token: 0x0400506C RID: 20588
		EmfPlusComment,
		// Token: 0x0400506D RID: 20589
		EmfPlusGetDC,
		// Token: 0x0400506E RID: 20590
		EmfPlusMultiFormatStart,
		// Token: 0x0400506F RID: 20591
		EmfPlusMultiFormatSection,
		// Token: 0x04005070 RID: 20592
		EmfPlusMultiFormatEnd,
		// Token: 0x04005071 RID: 20593
		EmfPlusObject,
		// Token: 0x04005072 RID: 20594
		EmfPlusClear,
		// Token: 0x04005073 RID: 20595
		EmfPlusFillRects,
		// Token: 0x04005074 RID: 20596
		EmfPlusDrawRects,
		// Token: 0x04005075 RID: 20597
		EmfPlusFillPolygon,
		// Token: 0x04005076 RID: 20598
		EmfPlusDrawLines,
		// Token: 0x04005077 RID: 20599
		EmfPlusFillEllipse,
		// Token: 0x04005078 RID: 20600
		EmfPlusDrawEllipse,
		// Token: 0x04005079 RID: 20601
		EmfPlusFillPie,
		// Token: 0x0400507A RID: 20602
		EmfPlusDrawPie,
		// Token: 0x0400507B RID: 20603
		EmfPlusDrawArc,
		// Token: 0x0400507C RID: 20604
		EmfPlusFillRegion,
		// Token: 0x0400507D RID: 20605
		EmfPlusFillPath,
		// Token: 0x0400507E RID: 20606
		EmfPlusDrawPath,
		// Token: 0x0400507F RID: 20607
		EmfPlusFillClosedCurve,
		// Token: 0x04005080 RID: 20608
		EmfPlusDrawClosedCurve,
		// Token: 0x04005081 RID: 20609
		EmfPlusDrawCurve,
		// Token: 0x04005082 RID: 20610
		EmfPlusDrawBeziers,
		// Token: 0x04005083 RID: 20611
		EmfPlusDrawImage,
		// Token: 0x04005084 RID: 20612
		EmfPlusDrawImagePoints,
		// Token: 0x04005085 RID: 20613
		EmfPlusDrawString,
		// Token: 0x04005086 RID: 20614
		EmfPlusSetRenderingOrigin,
		// Token: 0x04005087 RID: 20615
		EmfPlusSetAntiAliasMode,
		// Token: 0x04005088 RID: 20616
		EmfPlusSetTextRenderingHint,
		// Token: 0x04005089 RID: 20617
		EmfPlusSetTextContrast,
		// Token: 0x0400508A RID: 20618
		EmfPlusSetInterpolationMode,
		// Token: 0x0400508B RID: 20619
		EmfPlusSetPixelOffsetMode,
		// Token: 0x0400508C RID: 20620
		EmfPlusSetCompositingMode,
		// Token: 0x0400508D RID: 20621
		EmfPlusSetCompositingQuality,
		// Token: 0x0400508E RID: 20622
		EmfPlusSave,
		// Token: 0x0400508F RID: 20623
		EmfPlusRestore,
		// Token: 0x04005090 RID: 20624
		EmfPlusBeginContainer,
		// Token: 0x04005091 RID: 20625
		EmfPlusBeginContainerNoParams,
		// Token: 0x04005092 RID: 20626
		EmfPlusEndContainer,
		// Token: 0x04005093 RID: 20627
		EmfPlusSetWorldTransform,
		// Token: 0x04005094 RID: 20628
		EmfPlusResetWorldTransform,
		// Token: 0x04005095 RID: 20629
		EmfPlusMultiplyWorldTransform,
		// Token: 0x04005096 RID: 20630
		EmfPlusTranslateWorldTransform,
		// Token: 0x04005097 RID: 20631
		EmfPlusScaleWorldTransform,
		// Token: 0x04005098 RID: 20632
		EmfPlusRotateWorldTransform,
		// Token: 0x04005099 RID: 20633
		EmfPlusSetPageTransform,
		// Token: 0x0400509A RID: 20634
		EmfPlusResetClip,
		// Token: 0x0400509B RID: 20635
		EmfPlusSetClipRect,
		// Token: 0x0400509C RID: 20636
		EmfPlusSetClipPath,
		// Token: 0x0400509D RID: 20637
		EmfPlusSetClipRegion,
		// Token: 0x0400509E RID: 20638
		EmfPlusOffsetClip,
		// Token: 0x0400509F RID: 20639
		EmfPlusDrawDriverString,
		// Token: 0x040050A0 RID: 20640
		EmfPlusStrokeFillPath,
		// Token: 0x040050A1 RID: 20641
		EmfPlusSerializableObject,
		// Token: 0x040050A2 RID: 20642
		EmfPlusSetTSGraphics,
		// Token: 0x040050A3 RID: 20643
		EmfPlusSetTSClip,
		// Token: 0x040050A4 RID: 20644
		EmfPlusMin = 16385,
		// Token: 0x040050A5 RID: 20645
		EmfPlusMax = 16442
	}
}
