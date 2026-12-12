using System;

namespace Spire.Pdf.Graphics
{
	// Token: 0x02000F04 RID: 3844
	internal enum FontDescriptorFlags
	{
		/// <summary>
		/// All glyphs have the same width (as opposed to proportional or variable-pitch
		/// fonts, which have different widths).
		/// </summary>
		// Token: 0x04005E21 RID: 24097
		FixedPitch = 1,
		/// <summary>
		/// Glyphs have serifs, which are short strokes drawn at an angle on the top and
		/// bottom of glyph stems (as opposed to sans serif fonts, which do not).
		/// </summary>
		// Token: 0x04005E22 RID: 24098
		Serif,
		/// <summary>
		/// Font contains glyphs outside the Adobe standard Latin character set. The
		/// flag and the nonsymbolic flag cannot both be set or both be clear.
		/// </summary>
		// Token: 0x04005E23 RID: 24099
		Symbolic = 4,
		/// <summary>
		/// Glyphs resemble cursive handwriting.
		/// </summary>
		// Token: 0x04005E24 RID: 24100
		Script = 8,
		/// <summary>
		/// Font uses the Adobe standard Latin character set or a subset of it.
		/// </summary>
		// Token: 0x04005E25 RID: 24101
		Nonsymbolic = 32,
		/// <summary>
		/// Glyphs have dominant vertical strokes that are slanted.
		/// </summary>
		// Token: 0x04005E26 RID: 24102
		Italic = 64,
		/// <summary>
		/// Bold font.
		/// </summary>
		// Token: 0x04005E27 RID: 24103
		ForceBold = 262144
	}
}
