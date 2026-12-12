using System;

namespace Telerik.Web
{
	/// <summary>
	/// Script loader for polling on a certain condition on the client side.
	/// </summary>
	// Token: 0x020001D8 RID: 472
	[RequiredScript(typeof(Core))]
	[RequiredScript(typeof(jQuery))]
	[ClientScriptResource("Telerik.Web.UI.Widgets.Polling", "Telerik.Web.UI.Common.Widgets.Polling.js")]
	public static class Polling
	{
	}
}
