using System;
using System.ComponentModel;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies the rendering mode of the control.
	/// </summary>
	// Token: 0x02000A19 RID: 2585
	public enum RenderMode
	{
		// Token: 0x040017F9 RID: 6137
		[DefaultValue("Auto")]
		Auto,
		/// <summary>
		/// Renders the control in "classic" mode i.e. compatibility with older browsers is preserved.
		/// </summary>
		/// <remarks>
		/// This is the default value.
		/// </remarks>
		// Token: 0x040017FA RID: 6138
		[DefaultValue("Classic")]
		Classic,
		/// <summary>
		/// Renders the control using HTML 5 markup and CSS 3. 
		/// </summary>
		/// <remarks>
		/// Using HTML 5 and CSS 3 greatly reduces the size and the complexity of the html/css used to skin the control.
		/// </remarks>
		// Token: 0x040017FB RID: 6139
		[DefaultValue("Lite")]
		Lightweight,
		/// <summary>
		/// Renders the control as a native HTML element. For now, only RadComboBox supports such rendering.
		/// </summary>
		/// <remarks>
		/// For now, only RadComboBox supports such rendering.
		/// </remarks>
		// Token: 0x040017FC RID: 6140
		[DefaultValue("Native")]
		Native,
		/// <summary>
		/// Renders the control with a special mobile friendly UI.
		/// </summary>
		/// <remarks>
		/// Applicable only when the target control will be exclusively shown under mobile devices. If this is not the case
		/// please use RenderMode.Auto
		/// </remarks>
		// Token: 0x040017FD RID: 6141
		[DefaultValue("Mobile")]
		Mobile
	}
}
