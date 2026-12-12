using System;

namespace Microsoft.Owin.Security
{
	/// <summary>
	/// Exposes the security.Challenge environment value as a strong type.
	/// </summary>
	// Token: 0x0200004E RID: 78
	public class AuthenticationResponseChallenge
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.Security.AuthenticationResponseChallenge" /> class
		/// </summary>
		/// <param name="authenticationTypes"></param>
		/// <param name="properties"></param>
		// Token: 0x0600029E RID: 670 RVA: 0x00008652 File Offset: 0x00006852
		public AuthenticationResponseChallenge(string[] authenticationTypes, AuthenticationProperties properties)
		{
			this.AuthenticationTypes = authenticationTypes;
			this.Properties = properties ?? new AuthenticationProperties();
		}

		/// <summary>
		/// List of the authentication types that should send a challenge in the response.
		/// </summary>
		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600029F RID: 671 RVA: 0x00008671 File Offset: 0x00006871
		// (set) Token: 0x060002A0 RID: 672 RVA: 0x00008679 File Offset: 0x00006879
		public string[] AuthenticationTypes { get; private set; }

		/// <summary>
		/// Dictionary used to store state values about the authentication session.
		/// </summary>
		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x00008682 File Offset: 0x00006882
		// (set) Token: 0x060002A2 RID: 674 RVA: 0x0000868A File Offset: 0x0000688A
		public AuthenticationProperties Properties { get; private set; }
	}
}
