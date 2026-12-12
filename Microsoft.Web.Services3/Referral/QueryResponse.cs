using System;

namespace Microsoft.Web.Services3.Referral
{
	// Token: 0x02000150 RID: 336
	public class QueryResponse
	{
		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000A76 RID: 2678 RVA: 0x0002C9C9 File Offset: 0x0002B9C9
		public ReferralCollection Referrals
		{
			get
			{
				return this._referrals;
			}
		}

		// Token: 0x040006D2 RID: 1746
		private ReferralCollection _referrals = new ReferralCollection();
	}
}
