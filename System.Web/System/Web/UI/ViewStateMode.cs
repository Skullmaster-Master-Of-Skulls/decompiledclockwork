using System;

namespace System.Web.UI
{
	/// <summary>Specifies whether view state will be enabled for a control.</summary>
	// Token: 0x0200032B RID: 811
	public enum ViewStateMode
	{
		/// <summary>Inherit the value of <see cref="T:System.Web.UI.ViewStateMode" /> from the parent <see cref="T:System.Web.UI.Control" />.</summary>
		// Token: 0x04001D9C RID: 7580
		Inherit,
		/// <summary>Enable view state for this control even if the parent control has view state disabled.</summary>
		// Token: 0x04001D9D RID: 7581
		Enabled,
		/// <summary>Disable view state for this control even if the parent control has view state enabled.</summary>
		// Token: 0x04001D9E RID: 7582
		Disabled
	}
}
