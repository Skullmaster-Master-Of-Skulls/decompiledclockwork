using System;

namespace Telerik.Web.UI.ImageEditor
{
	/// <summary>
	/// Specifies the options for enabling the canvas mode (using HTML5 canvas element for editing images) in the RadImageEditor control.
	/// </summary>
	// Token: 0x02000BA5 RID: 2981
	public enum CanvasMode
	{
		/// <summary>
		/// The RadImageEditor enables the canvas mode if the client browser supports the HTML5 canvas element,
		/// and doesn't enable the canvas mode if the canvas element is not supported.
		/// </summary>
		// Token: 0x04001E58 RID: 7768
		Automatic,
		/// <summary>
		/// The canvas mode is always enabled no matter if the browser does not support the HTML5 canvas element.
		/// </summary>
		// Token: 0x04001E59 RID: 7769
		Yes,
		/// <summary>
		/// The canvas mode is disabled.
		/// </summary>
		// Token: 0x04001E5A RID: 7770
		No
	}
}
