using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Clientside implementation of visual element resize functionality
	/// </summary>
	// Token: 0x020001D5 RID: 469
	[ClientScriptResource("Telerik.Web.UI.Common.MaterialRipple", "Telerik.Web.UI.Common.MaterialRipple.MaterialRippleScripts.js", LoadOrder = 1)]
	[RequiredScript(typeof(Core))]
	public static class MaterialRipple
	{
		// Token: 0x040004D3 RID: 1235
		internal const string RippleEffectCssClass = "t-ripple-effect";

		// Token: 0x040004D4 RID: 1236
		internal const string RippleEffectIconCssClass = "t-ripple-effect-icon";
	}
}
