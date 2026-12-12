using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Microsoft.Owin.Security
{
	// Token: 0x02000175 RID: 373
	internal interface IAuthenticationManager
	{
		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000AA0 RID: 2720
		// (set) Token: 0x06000AA1 RID: 2721
		ClaimsPrincipal User { get; set; }

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000AA2 RID: 2722
		// (set) Token: 0x06000AA3 RID: 2723
		AuthenticationResponseChallenge AuthenticationResponseChallenge { get; set; }

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000AA4 RID: 2724
		// (set) Token: 0x06000AA5 RID: 2725
		AuthenticationResponseGrant AuthenticationResponseGrant { get; set; }

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000AA6 RID: 2726
		// (set) Token: 0x06000AA7 RID: 2727
		AuthenticationResponseRevoke AuthenticationResponseRevoke { get; set; }

		// Token: 0x06000AA8 RID: 2728
		IEnumerable<AuthenticationDescription> GetAuthenticationTypes();

		// Token: 0x06000AA9 RID: 2729
		IEnumerable<AuthenticationDescription> GetAuthenticationTypes(Func<AuthenticationDescription, bool> predicate);

		// Token: 0x06000AAA RID: 2730
		Task<AuthenticateResult> AuthenticateAsync(string authenticationType);

		// Token: 0x06000AAB RID: 2731
		Task<IEnumerable<AuthenticateResult>> AuthenticateAsync(string[] authenticationTypes);

		// Token: 0x06000AAC RID: 2732
		void Challenge(AuthenticationProperties properties, params string[] authenticationTypes);

		// Token: 0x06000AAD RID: 2733
		void Challenge(params string[] authenticationTypes);

		// Token: 0x06000AAE RID: 2734
		void SignIn(AuthenticationProperties properties, params ClaimsIdentity[] identities);

		// Token: 0x06000AAF RID: 2735
		void SignIn(params ClaimsIdentity[] identities);

		// Token: 0x06000AB0 RID: 2736
		void SignOut(AuthenticationProperties properties, params string[] authenticationTypes);

		// Token: 0x06000AB1 RID: 2737
		void SignOut(params string[] authenticationTypes);
	}
}
