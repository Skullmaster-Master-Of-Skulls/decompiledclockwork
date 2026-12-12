using System;
using Telerik.Web.UI.Common.Helpers;

namespace Telerik.Web
{
	/// <summary>
	/// Clientside implementation of visual element resize functionality
	/// </summary>
	// Token: 0x02001029 RID: 4137
	[RequiredScript(typeof(Core))]
	[RequiredScript(typeof(IETouchActionManager))]
	[RequiredScript(typeof(jQueryPlugins))]
	[ClientScriptResource("Telerik.Web.UI.ResizeExtender", "Telerik.Web.UI.Common.Popup.PopupScripts.js")]
	public static class ResizeExtender
	{
	}
}
