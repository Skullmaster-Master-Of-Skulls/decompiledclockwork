using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Controls according to which element the tooltip's relativity is calculated.
	/// </summary>
	// Token: 0x0200133A RID: 4922
	public enum ToolTipRelativeDisplay
	{
		/// <summary>
		/// The tooltip's position is calculated with respect to the mouse pointer.
		/// </summary>
		/// <value>The numeric value is 0</value>
		// Token: 0x040036CE RID: 14030
		Mouse,
		/// <summary>
		/// The tooltip's position is calculated with respect to the target element bounds.
		/// </summary>
		/// <value>The numeric value is 1</value>
		// Token: 0x040036CF RID: 14031
		Element,
		/// <summary>
		/// The tooltip's position is calculated with respect to the browser viewport. The positions in this case refer to positions in the
		/// respective corner/side of the viewport, not outside.
		/// </summary>
		/// <value>The numeric value is 2</value>
		// Token: 0x040036D0 RID: 14032
		BrowserWindow
	}
}
