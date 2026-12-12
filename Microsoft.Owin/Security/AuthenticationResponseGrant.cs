using System;
using System.Linq;
using System.Security.Claims;

namespace Microsoft.Owin.Security
{
	/// <summary>
	/// Exposes the security.SignIn environment value as a strong type.
	/// </summary>
	// Token: 0x0200004F RID: 79
	public class AuthenticationResponseGrant
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.Security.AuthenticationResponseGrant" /> class.
		/// </summary>
		/// <param name="identity"></param>
		/// <param name="properties"></param>
		// Token: 0x060002A3 RID: 675 RVA: 0x00008693 File Offset: 0x00006893
		public AuthenticationResponseGrant(ClaimsIdentity identity, AuthenticationProperties properties)
		{
			this.Principal = new ClaimsPrincipal(identity);
			this.Identity = identity;
			this.Properties = properties;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Owin.Security.AuthenticationResponseGrant" /> class.
		/// </summary>
		/// <param name="principal"></param>
		/// <param name="properties"></param>
		// Token: 0x060002A4 RID: 676 RVA: 0x000086B5 File Offset: 0x000068B5
		public AuthenticationResponseGrant(ClaimsPrincipal principal, AuthenticationProperties properties)
		{
			if (principal == null)
			{
				throw new ArgumentNullException("principal");
			}
			this.Principal = principal;
			this.Identity = principal.Identities.FirstOrDefault<ClaimsIdentity>();
			this.Properties = properties;
		}

		/// <summary>
		/// The identity associated with the user sign in.
		/// </summary>
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x000086EA File Offset: 0x000068EA
		// (set) Token: 0x060002A6 RID: 678 RVA: 0x000086F2 File Offset: 0x000068F2
		public ClaimsIdentity Identity { get; private set; }

		/// <summary>
		/// The security principal associated with the user sign in.
		/// </summary>
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x000086FB File Offset: 0x000068FB
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x00008703 File Offset: 0x00006903
		public ClaimsPrincipal Principal { get; private set; }

		/// <summary>
		/// Dictionary used to store state values about the authentication session.
		/// </summary>
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x0000870C File Offset: 0x0000690C
		// (set) Token: 0x060002AA RID: 682 RVA: 0x00008714 File Offset: 0x00006914
		public AuthenticationProperties Properties { get; private set; }
	}
}
