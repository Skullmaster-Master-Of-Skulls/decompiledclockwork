using System;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Design;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x0200022B RID: 555
	public interface IIssuedToken
	{
		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x0600101D RID: 4125
		// (set) Token: 0x0600101E RID: 4126
		AppliesTo AppliesTo { get; set; }

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x0600101F RID: 4127
		// (set) Token: 0x06001020 RID: 4128
		SecurityToken BaseToken { get; set; }

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06001021 RID: 4129
		// (set) Token: 0x06001022 RID: 4130
		LifeTime LifeTime { get; set; }

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06001023 RID: 4131
		// (set) Token: 0x06001024 RID: 4132
		RequestedProofToken ProofToken { get; set; }

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06001025 RID: 4133
		SecurityTokenCollection SupportingTokens { get; }

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06001026 RID: 4134
		// (set) Token: 0x06001027 RID: 4135
		EndpointReference TokenIssuer { get; set; }
	}
}
