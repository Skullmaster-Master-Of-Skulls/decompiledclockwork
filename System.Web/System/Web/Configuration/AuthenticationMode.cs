using System;

namespace System.Web.Configuration
{
	/// <summary>Specifies the authentication mode to use in a Web application.</summary>
	// Token: 0x0200069D RID: 1693
	public enum AuthenticationMode
	{
		/// <summary>Specifies no authentication.</summary>
		// Token: 0x04002B03 RID: 11011
		None,
		/// <summary>Specifies Windows as the authentication mode. This mode applies when using the Internet Information Services (IIS) authentication methods Basic, Digest, Integrated Windows (NTLM/Kerberos), or certificates.</summary>
		// Token: 0x04002B04 RID: 11012
		Windows,
		/// <summary>Specifies Microsoft Passport as the authentication mode.</summary>
		// Token: 0x04002B05 RID: 11013
		[Obsolete("This field is obsolete. The Passport authentication product is no longer supported and has been superseded by Live ID.")]
		Passport,
		/// <summary>Specifies ASP.NET Forms-based authentication as the authentication mode.</summary>
		// Token: 0x04002B06 RID: 11014
		Forms
	}
}
