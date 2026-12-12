using System;
using System.Linq;
using System.Security.Claims;

namespace Microsoft.Owin.Security
{
	// Token: 0x02000179 RID: 377
	internal class AuthenticationResponseGrant
	{
		// Token: 0x06000AE4 RID: 2788 RVA: 0x00022218 File Offset: 0x00020418
		public AuthenticationResponseGrant(ClaimsIdentity identity, AuthenticationProperties properties)
		{
			this.Principal = new ClaimsPrincipal(identity);
			this.Identity = identity;
			this.Properties = properties;
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x0002224C File Offset: 0x0002044C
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

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000AE6 RID: 2790 RVA: 0x00022294 File Offset: 0x00020494
		// (set) Token: 0x06000AE7 RID: 2791 RVA: 0x0002229C File Offset: 0x0002049C
		public ClaimsIdentity Identity { get; private set; }

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000AE8 RID: 2792 RVA: 0x000222A8 File Offset: 0x000204A8
		// (set) Token: 0x06000AE9 RID: 2793 RVA: 0x000222B0 File Offset: 0x000204B0
		public ClaimsPrincipal Principal { get; private set; }

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000AEA RID: 2794 RVA: 0x000222BC File Offset: 0x000204BC
		// (set) Token: 0x06000AEB RID: 2795 RVA: 0x000222C4 File Offset: 0x000204C4
		public AuthenticationProperties Properties { get; private set; }
	}
}
