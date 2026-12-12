using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies which is the client-side event that causes the tooltip to show. By default this is OnMouseOver.
	/// </summary>
	// Token: 0x0200133C RID: 4924
	public enum ToolTipShowEvent
	{
		/// <summary>
		/// The tooltip is shown when the mouse moves over the target element.
		/// </summary>
		/// <value>The numeric value is 1</value>
		// Token: 0x040036D8 RID: 14040
		OnMouseOver = 1,
		/// <summary>
		/// The tooltip is shown when the mouse's left button is clicked within the target element.
		/// </summary>
		/// <value>The numeric value is 2</value>
		// Token: 0x040036D9 RID: 14041
		OnClick,
		/// <summary>
		/// The tooltip is shown when the mouse's right button is clicked within the target element.
		/// </summary>
		/// <value>The numeric value is 4</value>
		// Token: 0x040036DA RID: 14042
		OnRightClick = 4,
		/// <summary>
		/// The tooltip is shown when the target element receives focus. Most useful for input elements.
		/// </summary>
		/// <value>The numeric value is 8</value>
		// Token: 0x040036DB RID: 14043
		OnFocus = 8,
		/// <summary>
		/// The tooltip is shown only when explicitly called via JavaScript.
		/// </summary>
		/// <value>The numeric value is 16</value>
		// Token: 0x040036DC RID: 14044
		FromCode = 16
	}
}
