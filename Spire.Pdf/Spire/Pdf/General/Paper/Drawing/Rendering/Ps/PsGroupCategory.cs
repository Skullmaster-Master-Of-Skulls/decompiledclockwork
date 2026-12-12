using System;

namespace Spire.Pdf.General.Paper.Drawing.Rendering.Ps
{
	// Token: 0x02000F70 RID: 3952
	[Flags]
	internal enum PsGroupCategory
	{
		// Token: 0x040060C1 RID: 24769
		Tab = 1,
		// Token: 0x040060C2 RID: 24770
		Space = 2,
		// Token: 0x040060C3 RID: 24771
		ParagraphMark = 4,
		// Token: 0x040060C4 RID: 24772
		Bookmark = 8,
		// Token: 0x040060C5 RID: 24773
		Highlight = 16,
		// Token: 0x040060C6 RID: 24774
		SmartTag = 32,
		// Token: 0x040060C7 RID: 24775
		PicturePlaceholder = 64,
		// Token: 0x040060C8 RID: 24776
		OptionalHyphen = 128,
		// Token: 0x040060C9 RID: 24777
		ObjectAnchor = 256,
		// Token: 0x040060CA RID: 24778
		TextBounds = 512,
		// Token: 0x040060CB RID: 24779
		BackgroundGraphics = 1024,
		// Token: 0x040060CC RID: 24780
		FieldShading = 2048,
		// Token: 0x040060CD RID: 24781
		FieldCodes = 4096,
		// Token: 0x040060CE RID: 24782
		TableGrid = 8192,
		// Token: 0x040060CF RID: 24783
		UnknownElements = 16384,
		// Token: 0x040060D0 RID: 24784
		All = -1,
		// Token: 0x040060D1 RID: 24785
		None = 0
	}
}
