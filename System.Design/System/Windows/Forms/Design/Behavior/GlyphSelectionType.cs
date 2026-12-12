using System;

namespace System.Windows.Forms.Design.Behavior
{
	/// <summary>Describes the designer selection state of a <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" />.</summary>
	// Token: 0x02000381 RID: 897
	public enum GlyphSelectionType
	{
		/// <summary>The <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> is not selected.</summary>
		// Token: 0x04001AC9 RID: 6857
		NotSelected,
		/// <summary>The <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> is selected.</summary>
		// Token: 0x04001ACA RID: 6858
		Selected,
		/// <summary>The <see cref="T:System.Windows.Forms.Design.Behavior.Glyph" /> is the primary selection.</summary>
		// Token: 0x04001ACB RID: 6859
		SelectedPrimary
	}
}
