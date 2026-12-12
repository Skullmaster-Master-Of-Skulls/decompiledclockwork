using System;

namespace System.Web.Configuration
{
	/// <summary>Specifies the authentication level for COM security.</summary>
	// Token: 0x0200072C RID: 1836
	public enum ProcessModelComImpersonationLevel
	{
		/// <summary>Specifies that DCOM determines the impersonation level. This field is constant. </summary>
		// Token: 0x04002EFD RID: 12029
		Default,
		/// <summary>Specifies that the client is anonymous to the server. This field is constant. </summary>
		// Token: 0x04002EFE RID: 12030
		Anonymous,
		/// <summary>Specifies that the server process can impersonate the client's security context while acting on behalf of the client. This field is constant. </summary>
		// Token: 0x04002EFF RID: 12031
		Delegate,
		/// <summary>Specifies that the server can obtain the client's identity. This field is constant. </summary>
		// Token: 0x04002F00 RID: 12032
		Identify,
		/// <summary>Specifies that the server process can impersonate the client's security context while acting on behalf of the client. This field is constant. </summary>
		// Token: 0x04002F01 RID: 12033
		Impersonate
	}
}
