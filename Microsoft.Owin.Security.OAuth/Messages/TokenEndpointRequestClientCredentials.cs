using System;
using System.Collections.Generic;

namespace Microsoft.Owin.Security.OAuth.Messages
{
	/// <summary>
	/// Data object used by TokenEndpointRequest when the "grant_type" is "client_credentials".
	/// </summary>    
	// Token: 0x02000007 RID: 7
	public class TokenEndpointRequestClientCredentials
	{
		/// <summary>
		/// The value passed to the Token endpoint in the "scope" parameter
		/// </summary>
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000036 RID: 54 RVA: 0x000025FD File Offset: 0x000007FD
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00002605 File Offset: 0x00000805
		public IList<string> Scope { get; set; }
	}
}
