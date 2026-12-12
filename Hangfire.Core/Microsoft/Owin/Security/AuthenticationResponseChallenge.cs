using System;

namespace Microsoft.Owin.Security
{
	// Token: 0x02000178 RID: 376
	internal class AuthenticationResponseChallenge
	{
		// Token: 0x06000ADF RID: 2783 RVA: 0x000221BC File Offset: 0x000203BC
		public AuthenticationResponseChallenge(string[] authenticationTypes, AuthenticationProperties properties)
		{
			this.AuthenticationTypes = authenticationTypes;
			this.Properties = properties ?? new AuthenticationProperties();
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000AE0 RID: 2784 RVA: 0x000221F0 File Offset: 0x000203F0
		// (set) Token: 0x06000AE1 RID: 2785 RVA: 0x000221F8 File Offset: 0x000203F8
		public string[] AuthenticationTypes { get; private set; }

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000AE2 RID: 2786 RVA: 0x00022204 File Offset: 0x00020404
		// (set) Token: 0x06000AE3 RID: 2787 RVA: 0x0002220C File Offset: 0x0002040C
		public AuthenticationProperties Properties { get; private set; }
	}
}
