using System;

namespace Microsoft.Owin.Security
{
	/// <summary>
	/// Controls the behavior of authentication middleware
	/// </summary>
	// Token: 0x02000003 RID: 3
	public enum AuthenticationMode
	{
		/// <summary>
		/// In Active mode the authentication middleware will alter the user identity as the request arrives, and
		/// will also alter a plain 401 as the response leaves.
		/// </summary>
		// Token: 0x04000002 RID: 2
		Active,
		/// <summary>
		/// In Passive mode the authentication middleware will only provide user identity when asked, and will only
		/// alter 401 responses where the authentication type named in the extra challenge data.
		/// </summary>
		// Token: 0x04000003 RID: 3
		Passive
	}
}
