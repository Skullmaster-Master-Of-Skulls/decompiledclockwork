using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Specifies the horizontal alignment of items within a container.</summary>
	// Token: 0x0200042F RID: 1071
	[TypeConverter(typeof(HorizontalAlignConverter))]
	public enum HorizontalAlign
	{
		/// <summary>The horizontal alignment is not set.</summary>
		// Token: 0x04002185 RID: 8581
		NotSet,
		/// <summary>The contents of a container are left justified.</summary>
		// Token: 0x04002186 RID: 8582
		Left,
		/// <summary>The contents of a container are centered.</summary>
		// Token: 0x04002187 RID: 8583
		Center,
		/// <summary>The contents of a container are right justified.</summary>
		// Token: 0x04002188 RID: 8584
		Right,
		/// <summary>The contents of a container are uniformly spread out and aligned with both the left and right margins.</summary>
		// Token: 0x04002189 RID: 8585
		Justify
	}
}
