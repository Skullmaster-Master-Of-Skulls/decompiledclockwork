using System;

namespace Spire.Doc
{
	/// <summary>
	/// This simple type specifies the line styles for a stroke.
	/// </summary>
	// Token: 0x020000D0 RID: 208
	internal enum StrokeLineStyle
	{
		/// <summary>
		/// Single line.
		/// </summary>
		// Token: 0x04000C22 RID: 3106
		Single,
		/// <summary>
		/// Thick line between thin lines.
		/// </summary>
		// Token: 0x04000C23 RID: 3107
		ThickBetweenThin,
		/// <summary>
		/// Thick line outside thin line.
		/// </summary>
		// Token: 0x04000C24 RID: 3108
		ThickThin,
		/// <summary>
		/// Thin line outside thick line.
		/// </summary>
		// Token: 0x04000C25 RID: 3109
		ThinThick,
		/// <summary>
		/// Two thin lines.
		/// </summary>
		// Token: 0x04000C26 RID: 3110
		ThinThin
	}
}
