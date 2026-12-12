using System;

namespace Microsoft.Owin.Security
{
	/// <summary>
	/// Exposes the security.SignOut and security.SignOutProperties environment values as a strong type.
	/// </summary>
	// Token: 0x02000050 RID: 80
	public class AuthenticationResponseRevoke
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.Security.AuthenticationResponseRevoke" /> class
		/// </summary>
		/// <param name="authenticationTypes"></param>
		// Token: 0x060002AB RID: 683 RVA: 0x0000871D File Offset: 0x0000691D
		public AuthenticationResponseRevoke(string[] authenticationTypes)
			: this(authenticationTypes, new AuthenticationProperties())
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.Security.AuthenticationResponseRevoke" /> class
		/// </summary>
		/// <param name="authenticationTypes"></param>
		/// <param name="properties"></param>
		// Token: 0x060002AC RID: 684 RVA: 0x0000872B File Offset: 0x0000692B
		public AuthenticationResponseRevoke(string[] authenticationTypes, AuthenticationProperties properties)
		{
			this.AuthenticationTypes = authenticationTypes;
			this.Properties = properties;
		}

		/// <summary>
		/// List of the authentication types that should be revoked on sign out.
		/// </summary>
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060002AD RID: 685 RVA: 0x00008741 File Offset: 0x00006941
		// (set) Token: 0x060002AE RID: 686 RVA: 0x00008749 File Offset: 0x00006949
		public string[] AuthenticationTypes { get; private set; }

		/// <summary>
		/// Dictionary used to store state values about the authentication session.
		/// </summary>
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060002AF RID: 687 RVA: 0x00008752 File Offset: 0x00006952
		// (set) Token: 0x060002B0 RID: 688 RVA: 0x0000875A File Offset: 0x0000695A
		public AuthenticationProperties Properties { get; private set; }
	}
}
