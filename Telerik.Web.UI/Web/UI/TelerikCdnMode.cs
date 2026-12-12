using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Enumeration of the possible modes for the Telerik CDN.
	/// </summary>
	// Token: 0x02001AAA RID: 6826
	public enum TelerikCdnMode
	{
		/// <summary>
		/// The Telerik static resources are served from a CDN
		/// </summary>
		// Token: 0x040049E6 RID: 18918
		Enabled = 1,
		/// <summary>
		/// The Telerik static resources are served locally
		/// </summary>
		// Token: 0x040049E7 RID: 18919
		Disabled,
		/// <summary>
		/// Value is determined from ScriptManager.EnableCdn for .NET 4.0;
		/// For earlier versions of ASP.NET the value is set to Disabled
		/// </summary>
		// Token: 0x040049E8 RID: 18920
		Auto
	}
}
