using System;

namespace Telerik.Web.UI
{
	// Token: 0x02000141 RID: 321
	public enum CombinedResourceMode
	{
		/// <summary>
		/// Enables the combined resource for CDN scenarios.
		/// </summary>
		/// <remarks>
		/// This setting will automatically disable the embedded resource of the same type (be it StyleSheet or Script)
		/// and use the combined one from the CDN instead.
		/// </remarks>
		// Token: 0x04000326 RID: 806
		Enabled,
		/// <summary>
		/// Disables the combined resource for CDN scenarios.
		/// </summary>
		// Token: 0x04000327 RID: 807
		Disabled
	}
}
