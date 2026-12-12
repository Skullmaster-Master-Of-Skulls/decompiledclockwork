using System;

namespace System.Web.Security
{
	/// <summary>Describes how information in a cookie is protected.</summary>
	// Token: 0x020005D7 RID: 1495
	public enum CookieProtection
	{
		/// <summary>Do not protect information in the cookie. Information in the cookie is stored in clear text and not validated when sent back to the server.</summary>
		// Token: 0x040028BE RID: 10430
		None,
		/// <summary>Ensure that the information in the cookie has not been altered before being sent back to the server.</summary>
		// Token: 0x040028BF RID: 10431
		Validation,
		/// <summary>Encrypt the information in the cookie.</summary>
		// Token: 0x040028C0 RID: 10432
		Encryption,
		/// <summary>Use both <see cref="F:System.Web.Security.CookieProtection.Validation" /> and <see cref="F:System.Web.Security.CookieProtection.Encryption" /> to protect the information in the cookie.</summary>
		// Token: 0x040028C1 RID: 10433
		All
	}
}
