using System;

namespace System.Web.Configuration
{
	/// <summary>Specifies the level of authentication for DCOM security.</summary>
	// Token: 0x0200072B RID: 1835
	public enum ProcessModelComAuthenticationLevel
	{
		/// <summary>Specifies no authentication. This field is constant. </summary>
		// Token: 0x04002EF5 RID: 12021
		None,
		/// <summary>Specifies that DCOM authenticates the credentials of the client. This field is constant.</summary>
		// Token: 0x04002EF6 RID: 12022
		Call,
		/// <summary>Specifies that DCOM authenticates the credentials of the client. This field is constant.</summary>
		// Token: 0x04002EF7 RID: 12023
		Connect,
		/// <summary>Specifies that DCOM determines the authentication level. This field is constant. </summary>
		// Token: 0x04002EF8 RID: 12024
		Default,
		/// <summary>Specifies that DCOM verifies that all data received is from the expected client. This field is constant. </summary>
		// Token: 0x04002EF9 RID: 12025
		Pkt,
		/// <summary>Specifies that DCOM authenticates and verifies the data transferred. This field is constant. </summary>
		// Token: 0x04002EFA RID: 12026
		PktIntegrity,
		/// <summary>Specifies that DCOM authenticates all previous levels and does encryption. This field is constant. </summary>
		// Token: 0x04002EFB RID: 12027
		PktPrivacy
	}
}
