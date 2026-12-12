using System;
using System.Security.Claims;
using System.Security.Principal;

namespace Microsoft.Owin.Security
{
	// Token: 0x02000161 RID: 353
	internal class AuthenticateResult
	{
		// Token: 0x060009C6 RID: 2502 RVA: 0x000201D0 File Offset: 0x0001E3D0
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

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x060009C7 RID: 2503 RVA: 0x00020238 File Offset: 0x0001E438
		// (set) Token: 0x060009C8 RID: 2504 RVA: 0x00020240 File Offset: 0x0001E440
		public ClaimsIdentity Identity { get; private set; }

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x060009C9 RID: 2505 RVA: 0x0002024C File Offset: 0x0001E44C
		// (set) Token: 0x060009CA RID: 2506 RVA: 0x00020254 File Offset: 0x0001E454
		public AuthenticationProperties Properties { get; private set; }

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x060009CB RID: 2507 RVA: 0x00020260 File Offset: 0x0001E460
		// (set) Token: 0x060009CC RID: 2508 RVA: 0x00020268 File Offset: 0x0001E468
		public AuthenticationDescription Description { get; private set; }
	}
}
