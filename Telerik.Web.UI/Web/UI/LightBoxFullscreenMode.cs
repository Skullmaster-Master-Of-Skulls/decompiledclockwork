using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Determines the fullscreen mode of RadLightBox
	/// - Emulation - default value. Simulates a native fullscreen mode.
	/// - Native - uses the browsers' native fullscreen mode, if supported.
	/// </summary>
	// Token: 0x02000567 RID: 1383
	public enum LightBoxFullscreenMode
	{
		/// <summary>
		/// Simulates a native fullscreen mode. Default value.
		/// </summary>
		// Token: 0x04000D77 RID: 3447
		Emulation,
		/// <summary>
		/// Uses the browsers' native fullscreen mode, if supported.
		/// </summary>
		// Token: 0x04000D78 RID: 3448
		Native
	}
}
