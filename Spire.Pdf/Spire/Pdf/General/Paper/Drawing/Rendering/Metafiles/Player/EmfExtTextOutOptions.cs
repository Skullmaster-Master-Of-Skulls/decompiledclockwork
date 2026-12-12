using System;

namespace Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player
{
	// Token: 0x02000DB5 RID: 3509
	[Flags]
	internal enum EmfExtTextOutOptions
	{
		// Token: 0x040051F1 RID: 20977
		Opaque = 2,
		// Token: 0x040051F2 RID: 20978
		Clipped = 4,
		// Token: 0x040051F3 RID: 20979
		GlyphIndex = 16,
		// Token: 0x040051F4 RID: 20980
		RtlReading = 128,
		// Token: 0x040051F5 RID: 20981
		NoRect = 256,
		// Token: 0x040051F6 RID: 20982
		SmallChars = 512,
		// Token: 0x040051F7 RID: 20983
		NumericsLocal = 1024,
		// Token: 0x040051F8 RID: 20984
		NumericsLatin = 2048,
		// Token: 0x040051F9 RID: 20985
		IgnoreLanguage = 4096,
		// Token: 0x040051FA RID: 20986
		Pdy = 8192,
		// Token: 0x040051FB RID: 20987
		ReverseIndexMap = 65536
	}
}
