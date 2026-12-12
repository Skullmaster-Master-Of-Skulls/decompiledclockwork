using System;

namespace Spire.Pdf.General.Render.Font.TrueTypeFont
{
	/// <summary>
	/// Description of IFont.
	/// </summary>
	// Token: 0x02000021 RID: 33
	public interface IFont : IDisposable
	{
		// Token: 0x060000D3 RID: 211
		OutlineGlyph GetGlyph(int glyphId, float width);

		// Token: 0x060000D4 RID: 212
		int GetGlyphId(char charCode);

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000D5 RID: 213
		string Name { get; }

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000D6 RID: 214
		// (set) Token: 0x060000D7 RID: 215
		float PixelHeight { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000D8 RID: 216
		// (set) Token: 0x060000D9 RID: 217
		float PixelWidth { get; set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000DA RID: 218
		float LineGap { get; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000DB RID: 219
		float Ascender { get; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000DC RID: 220
		float Descender { get; }
	}
}
