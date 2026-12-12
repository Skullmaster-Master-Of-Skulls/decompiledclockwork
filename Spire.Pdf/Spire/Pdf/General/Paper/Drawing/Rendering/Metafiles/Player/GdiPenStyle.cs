using System;

namespace Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player
{
	// Token: 0x02000D9A RID: 3482
	[Flags]
	internal enum GdiPenStyle
	{
		// Token: 0x040050A7 RID: 20647
		Solid = 0,
		// Token: 0x040050A8 RID: 20648
		Dash = 1,
		// Token: 0x040050A9 RID: 20649
		Dot = 2,
		// Token: 0x040050AA RID: 20650
		DashDot = 3,
		// Token: 0x040050AB RID: 20651
		DashDotDot = 4,
		// Token: 0x040050AC RID: 20652
		Null = 5,
		// Token: 0x040050AD RID: 20653
		InsideFrame = 6,
		// Token: 0x040050AE RID: 20654
		UserStyle = 7,
		// Token: 0x040050AF RID: 20655
		Alternate = 8,
		// Token: 0x040050B0 RID: 20656
		StyleMask = 15,
		// Token: 0x040050B1 RID: 20657
		EndCapRound = 0,
		// Token: 0x040050B2 RID: 20658
		EndCapSquare = 256,
		// Token: 0x040050B3 RID: 20659
		EndCapFlat = 512,
		// Token: 0x040050B4 RID: 20660
		EndCapMask = 3840,
		// Token: 0x040050B5 RID: 20661
		JoinRound = 0,
		// Token: 0x040050B6 RID: 20662
		JoinBevel = 4096,
		// Token: 0x040050B7 RID: 20663
		JoinMiter = 8192,
		// Token: 0x040050B8 RID: 20664
		JoinMask = 61440,
		// Token: 0x040050B9 RID: 20665
		Cosmetic = 0,
		// Token: 0x040050BA RID: 20666
		Geometric = 65536,
		// Token: 0x040050BB RID: 20667
		TypeMask = 983040
	}
}
