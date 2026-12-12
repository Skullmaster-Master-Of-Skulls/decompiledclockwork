using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Specifies the vertical alignment of an object or text in a control.</summary>
	// Token: 0x0200050F RID: 1295
	[TypeConverter(typeof(VerticalAlignConverter))]
	public enum VerticalAlign
	{
		/// <summary>Vertical alignment is not set.</summary>
		// Token: 0x040024FC RID: 9468
		NotSet,
		/// <summary>Text or object is aligned with the top of the enclosing control.</summary>
		// Token: 0x040024FD RID: 9469
		Top,
		/// <summary>Text or object is aligned with the center of the enclosing control.</summary>
		// Token: 0x040024FE RID: 9470
		Middle,
		/// <summary>Text or object is aligned with the bottom of the enclosing control.</summary>
		// Token: 0x040024FF RID: 9471
		Bottom
	}
}
