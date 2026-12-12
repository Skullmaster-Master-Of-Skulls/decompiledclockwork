using System;
using System.Security.Claims;
using System.Security.Principal;

namespace Microsoft.Owin.Security
{
	/// <summary>
	/// Acts as the return value from calls to the IAuthenticationManager's AuthenticeAsync methods.
	/// </summary>
	// Token: 0x02000035 RID: 53
	public class AuthenticateResult
	{
		/// <summary>
		/// Create an instance of the result object
		/// </summary>
		/// <param name="identity">Assigned to Identity. May be null.</param>
		/// <param name="properties">Assigned to Properties. Contains extra information carried along with the identity.</param>
		/// <param name="description">Assigned to Description. Contains information describing the authentication provider.</param>
		// Token: 0x06000181 RID: 385 RVA: 0x000062F4 File Offset: 0x000044F4
		public AuthenticateResult(IIdentity identity, AuthenticationProperties properties, AuthenticationDescription description)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			if (description == null)
			{
				throw new ArgumentNullException("description");
			}
			if (identity != null)
			{
				this.Identity = (identity as ClaimsIdentity) ?? new ClaimsIdentity(identity);
			}
			this.Properties = properties;
			this.Description = description;
		}

		/// <summary>
		/// Contains the claims that were authenticated by the given AuthenticationType. If the authentication
		/// type was not successful the Identity property will be null.
		/// </summary>
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000182 RID: 386 RVA: 0x0000634A File Offset: 0x0000454A
		// (set) Token: 0x06000183 RID: 387 RVA: 0x00006352 File Offset: 0x00004552
		public ClaimsIdentity Identity { get; private set; }

		/// <summary>
		/// Contains extra values that were provided with the original SignIn call.
		/// </summary>
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000184 RID: 388 RVA: 0x0000635B File Offset: 0x0000455B
		// (set) Token: 0x06000185 RID: 389 RVA: 0x00006363 File Offset: 0x00004563
		public AuthenticationProperties Properties { get; private set; }

		/// <summary>
		/// Contains description properties for the middleware authentication type in general. Does not
		/// vary per request.
		/// </summary>
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000186 RID: 390 RVA: 0x0000636C File Offset: 0x0000456C
		// (set) Token: 0x06000187 RID: 391 RVA: 0x00006374 File Offset: 0x00004574
		public AuthenticationDescription Description { get; private set; }
	}
}
