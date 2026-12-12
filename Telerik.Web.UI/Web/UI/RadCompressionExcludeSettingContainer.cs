using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// A container class for the <see cref="T:Telerik.Web.UI.RadCompressionExcludeSetting" /> configuration element.
	/// </summary>
	// Token: 0x0200182D RID: 6189
	public class RadCompressionExcludeSettingContainer
	{
		/// <summary>
		/// A string property that stores a handler that should be excluded from compression. /&gt; configuration element.
		/// </summary>
		/// <returns><see cref="T:System.String" /></returns>
		// Token: 0x170048BF RID: 18623
		// (get) Token: 0x0600F0BA RID: 61626 RVA: 0x0036B9CA File Offset: 0x00369BCA
		// (set) Token: 0x0600F0BB RID: 61627 RVA: 0x0036B9D2 File Offset: 0x00369BD2
		public string HandlerPath { get; set; }

		/// <summary>
		/// A boolean property that indicates whether the HandlerPath should be matched exactly as it is defined. /&gt; configuration element.
		/// </summary>
		/// <returns><see cref="T:System.Boolean" /></returns>
		// Token: 0x170048C0 RID: 18624
		// (get) Token: 0x0600F0BC RID: 61628 RVA: 0x0036B9DB File Offset: 0x00369BDB
		// (set) Token: 0x0600F0BD RID: 61629 RVA: 0x0036B9E3 File Offset: 0x00369BE3
		public bool MatchExact { get; set; }
	}
}
