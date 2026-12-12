using System;
using System.Collections.Generic;

namespace Microsoft.Owin.Security.OAuth.Messages
{
	/// <summary>
	/// Data object used by TokenEndpointRequest when the "grant_type" parameter is "refresh_token".
	/// </summary>
	// Token: 0x02000003 RID: 3
	public class TokenEndpointRequestRefreshToken
	{
		/// <summary>
		/// The value passed to the Token endpoint in the "refresh_token" parameter
		/// </summary>
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000004 RID: 4 RVA: 0x000020E9 File Offset: 0x000002E9
		// (set) Token: 0x06000005 RID: 5 RVA: 0x000020F1 File Offset: 0x000002F1
		public string RefreshToken { get; set; }

		/// <summary>
		/// The value passed to the Token endpoint in the "scope" parameter
		/// </summary>
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000006 RID: 6 RVA: 0x000020FA File Offset: 0x000002FA
		// (set) Token: 0x06000007 RID: 7 RVA: 0x00002102 File Offset: 0x00000302
		public IList<string> Scope { get; set; }
	}
}
