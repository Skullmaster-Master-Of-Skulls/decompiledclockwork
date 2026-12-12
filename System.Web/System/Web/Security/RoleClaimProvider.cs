using System;
using System.Collections.Generic;
using System.Security.Claims;

namespace System.Web.Security
{
	// Token: 0x020005EF RID: 1519
	internal class RoleClaimProvider
	{
		// Token: 0x06004CB1 RID: 19633 RVA: 0x00106170 File Offset: 0x00104370
		public RoleClaimProvider(RolePrincipal rolePrincipal, ClaimsIdentity subject)
		{
			this._rolePrincipal = rolePrincipal;
			this._subject = subject;
		}

		// Token: 0x17001693 RID: 5779
		// (get) Token: 0x06004CB2 RID: 19634 RVA: 0x00106188 File Offset: 0x00104388
		public IEnumerable<Claim> Claims
		{
			get
			{
				foreach (string text in this._rolePrincipal.GetRoles())
				{
					yield return new Claim(this._subject.RoleClaimType, text, "http://www.w3.org/2001/XMLSchema#string", this._rolePrincipal.ProviderName, this._rolePrincipal.ProviderName, this._subject);
				}
				string[] array = null;
				yield break;
			}
		}

		// Token: 0x0400290D RID: 10509
		private RolePrincipal _rolePrincipal;

		// Token: 0x0400290E RID: 10510
		private ClaimsIdentity _subject;
	}
}
