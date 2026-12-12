using System;

namespace Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Themes
{
	// Token: 0x02000E47 RID: 3655
	[Flags]
	internal enum ThemeFont
	{
		// Token: 0x04005750 RID: 22352
		None = 0,
		// Token: 0x04005751 RID: 22353
		MajorAscii = 65537,
		// Token: 0x04005752 RID: 22354
		MajorBidi = 65538,
		// Token: 0x04005753 RID: 22355
		MajorEastAsia = 65539,
		// Token: 0x04005754 RID: 22356
		MajorHAnsi = 65540,
		// Token: 0x04005755 RID: 22357
		MinorAscii = 131073,
		// Token: 0x04005756 RID: 22358
		MinorBidi = 131074,
		// Token: 0x04005757 RID: 22359
		MinorEastAsia = 131075,
		// Token: 0x04005758 RID: 22360
		MinorHAnsi = 131076,
		// Token: 0x04005759 RID: 22361
		GroupMask = 16711680,
		// Token: 0x0400575A RID: 22362
		Major = 65536,
		// Token: 0x0400575B RID: 22363
		Minor = 131072,
		// Token: 0x0400575C RID: 22364
		RegionMask = 65535,
		// Token: 0x0400575D RID: 22365
		Ascii = 1,
		// Token: 0x0400575E RID: 22366
		Bidi = 2,
		// Token: 0x0400575F RID: 22367
		EastAsia = 3,
		// Token: 0x04005760 RID: 22368
		HAnsi = 4
	}
}
