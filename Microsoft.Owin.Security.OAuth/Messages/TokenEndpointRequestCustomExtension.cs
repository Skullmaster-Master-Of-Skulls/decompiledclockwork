using System;

namespace Microsoft.Owin.Security.OAuth.Messages
{
	/// <summary>
	/// Data object used by TokenEndpointRequest which contains parameter information when the "grant_type" is unrecognized.
	/// </summary>
	// Token: 0x02000002 RID: 2
	public class TokenEndpointRequestCustomExtension
	{
		/// <summary>
		/// The parameter information when the "grant_type" is unrecognized.
		/// </summary>
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000002D0
		// (set) Token: 0x06000002 RID: 2 RVA: 0x000020D8 File Offset: 0x000002D8
		public IReadableStringCollection Parameters { get; set; }
	}
}
