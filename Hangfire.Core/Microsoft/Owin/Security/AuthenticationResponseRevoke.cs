using System;

namespace Microsoft.Owin.Security
{
	// Token: 0x0200017A RID: 378
	internal class AuthenticationResponseRevoke
	{
		// Token: 0x06000AEC RID: 2796 RVA: 0x000222D0 File Offset: 0x000204D0
		public AuthenticationResponseRevoke(string[] authenticationTypes)
			: this(authenticationTypes, new AuthenticationProperties())
		{
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x000222E0 File Offset: 0x000204E0
		public AuthenticationResponseRevoke(string[] authenticationTypes, AuthenticationProperties properties)
		{
			this.AuthenticationTypes = authenticationTypes;
			this.Properties = properties;
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000AEE RID: 2798 RVA: 0x000222F8 File Offset: 0x000204F8
		// (set) Token: 0x06000AEF RID: 2799 RVA: 0x00022300 File Offset: 0x00020500
		public string[] AuthenticationTypes { get; private set; }

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000AF0 RID: 2800 RVA: 0x0002230C File Offset: 0x0002050C
		// (set) Token: 0x06000AF1 RID: 2801 RVA: 0x00022314 File Offset: 0x00020514
		public AuthenticationProperties Properties { get; private set; }
	}
}
