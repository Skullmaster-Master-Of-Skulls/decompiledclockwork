using System;
using System.Security.Claims;
using Microsoft.Owin.Security.Provider;

namespace Microsoft.Owin.Security.Cookies
{
	/// <summary>
	/// Context object passed to the ICookieAuthenticationProvider method ResponseSignedIn.
	/// </summary>    
	// Token: 0x0200000D RID: 13
	public class CookieResponseSignedInContext : BaseContext<CookieAuthenticationOptions>
	{
		/// <summary>
		/// Creates a new instance of the context object.
		/// </summary>
		/// <param name="context">The OWIN request context</param>
		/// <param name="options">The middleware options</param>
		/// <param name="authenticationType">Initializes AuthenticationType property</param>
		/// <param name="identity">Initializes Identity property</param>
		/// <param name="properties">Initializes Properties property</param>
		// Token: 0x06000055 RID: 85 RVA: 0x00003A0B File Offset: 0x00001C0B
		public CookieResponseSignedInContext(IOwinContext context, CookieAuthenticationOptions options, string authenticationType, ClaimsIdentity identity, AuthenticationProperties properties)
			: base(context, options)
		{
			this.AuthenticationType = authenticationType;
			this.Identity = identity;
			this.Properties = properties;
		}

		/// <summary>
		/// The name of the AuthenticationType creating a cookie
		/// </summary>
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00003A2C File Offset: 0x00001C2C
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00003A34 File Offset: 0x00001C34
		public string AuthenticationType { get; private set; }

		/// <summary>
		/// Contains the claims that were converted into the outgoing cookie.
		/// </summary>
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00003A3D File Offset: 0x00001C3D
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00003A45 File Offset: 0x00001C45
		public ClaimsIdentity Identity { get; private set; }

		/// <summary>
		/// Contains the extra data that was contained in the outgoing cookie.
		/// </summary>
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00003A4E File Offset: 0x00001C4E
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00003A56 File Offset: 0x00001C56
		public AuthenticationProperties Properties { get; private set; }
	}
}
