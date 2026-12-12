using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Specifies the bullet styles you can apply to list items in a <see cref="T:System.Web.UI.WebControls.BulletedList" /> control. </summary>
	// Token: 0x02000384 RID: 900
	public enum BulletStyle
	{
		/// <summary>The bullet style is not set. The browser that renders the <see cref="T:System.Web.UI.WebControls.BulletedList" /> control will determine the bullet style to display.</summary>
		// Token: 0x04001E81 RID: 7809
		NotSet,
		/// <summary>The bullet style is a number (1, 2, 3, ...).</summary>
		// Token: 0x04001E82 RID: 7810
		Numbered,
		/// <summary>The bullet style is a lowercase letter (a, b, c, ...).</summary>
		// Token: 0x04001E83 RID: 7811
		LowerAlpha,
		/// <summary>The bullet style is an uppercase letter (A, B, C, ...).</summary>
		// Token: 0x04001E84 RID: 7812
		UpperAlpha,
		/// <summary>The bullet style is a lowercase Roman numeral (i, ii, iii, ...).</summary>
		// Token: 0x04001E85 RID: 7813
		LowerRoman,
		/// <summary>The bullet style is an uppercase Roman numeral (I, II, III, ...).</summary>
		// Token: 0x04001E86 RID: 7814
		UpperRoman,
		/// <summary>The bullet style is a filled circle shape.</summary>
		// Token: 0x04001E87 RID: 7815
		Disc,
		/// <summary>The bullet style is an empty circle shape.</summary>
		// Token: 0x04001E88 RID: 7816
		Circle,
		/// <summary>The bullet style is a filled square shape.</summary>
		// Token: 0x04001E89 RID: 7817
		Square,
		/// <summary>The bullet style is a custom image.</summary>
		// Token: 0x04001E8A RID: 7818
		CustomImage
	}
}
