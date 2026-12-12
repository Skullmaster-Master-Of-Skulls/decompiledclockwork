using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Specifies how the content in a <see cref="T:System.Web.UI.WebControls.Literal" /> control is rendered.</summary>
	// Token: 0x0200045B RID: 1115
	public enum LiteralMode
	{
		/// <summary>The literal control's unsupported markup-language elements are removed. If the literal control is rendered on a browser that supports HTML or XHTML, the control's contents are not modified.</summary>
		// Token: 0x040021DD RID: 8669
		Transform,
		/// <summary>The literal control's contents are not modified.</summary>
		// Token: 0x040021DE RID: 8670
		PassThrough,
		/// <summary>The literal control's contents are HTML-encoded.</summary>
		// Token: 0x040021DF RID: 8671
		Encode
	}
}
