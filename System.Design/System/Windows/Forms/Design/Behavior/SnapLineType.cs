using System;

namespace System.Windows.Forms.Design.Behavior
{
	/// <summary>Specifies the orientation and relative location of a snapline.</summary>
	// Token: 0x02000390 RID: 912
	public enum SnapLineType
	{
		/// <summary>A horizontal snapline typically aligned to the top edge of a control.</summary>
		// Token: 0x04001B1D RID: 6941
		Top,
		/// <summary>A horizontal snapline typically aligned to the bottom edge of a control.</summary>
		// Token: 0x04001B1E RID: 6942
		Bottom,
		/// <summary>A vertical snapline typically aligned to the left edge of a control.</summary>
		// Token: 0x04001B1F RID: 6943
		Left,
		/// <summary>A vertical snapline typically aligned to the right edge of a control.</summary>
		// Token: 0x04001B20 RID: 6944
		Right,
		/// <summary>A horizontal snapline typically not associated with an edge of a control.</summary>
		// Token: 0x04001B21 RID: 6945
		Horizontal,
		/// <summary>A vertical snapline typically not associated with an edge of a control.</summary>
		// Token: 0x04001B22 RID: 6946
		Vertical,
		/// <summary>A horizontal snapline typically associated with a primary internal feature of a control; for example, the base of the text string in a <see cref="T:System.Windows.Forms.Label" /> control.</summary>
		// Token: 0x04001B23 RID: 6947
		Baseline
	}
}
