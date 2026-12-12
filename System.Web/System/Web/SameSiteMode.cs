using System;

namespace System.Web
{
	/// <summary>Specifies constants that indicate the value for the SameSite attribute of the cookie.</summary>
	// Token: 0x02000093 RID: 147
	public enum SameSiteMode
	{
		/// <summary>No mode is specified.</summary>
		// Token: 0x04000399 RID: 921
		None,
		/// <summary>The cookie will be sent with "same-site" requests, and with "cross-site" top level navigation.</summary>
		// Token: 0x0400039A RID: 922
		Lax,
		/// <summary> When the value is Strict, or if the value is invalid, the cookie will only be sent along with "same-site" requests.</summary>
		// Token: 0x0400039B RID: 923
		Strict
	}
}
