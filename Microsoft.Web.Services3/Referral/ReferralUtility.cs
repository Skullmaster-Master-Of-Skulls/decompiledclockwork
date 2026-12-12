using System;

namespace Microsoft.Web.Services3.Referral
{
	// Token: 0x02000159 RID: 345
	internal class ReferralUtility
	{
		// Token: 0x06000ACC RID: 2764 RVA: 0x0002F4A0 File Offset: 0x0002E4A0
		private ReferralUtility()
		{
		}

		// Token: 0x040006F7 RID: 1783
		internal const string NamespaceURI = "http://schemas.xmlsoap.org/ws/2001/10/referral";

		// Token: 0x040006F8 RID: 1784
		internal const string Prefix = "r";

		// Token: 0x0200015A RID: 346
		internal class ElementNames
		{
			// Token: 0x040006F9 RID: 1785
			internal const string Referrals = "referrals";

			// Token: 0x040006FA RID: 1786
			internal const string Ref = "ref";

			// Token: 0x040006FB RID: 1787
			internal const string For = "for";

			// Token: 0x040006FC RID: 1788
			internal const string If = "if";

			// Token: 0x040006FD RID: 1789
			internal const string Go = "go";

			// Token: 0x040006FE RID: 1790
			internal const string Via = "via";

			// Token: 0x040006FF RID: 1791
			internal const string Exact = "exact";

			// Token: 0x04000700 RID: 1792
			internal const string Prefix = "prefix";

			// Token: 0x04000701 RID: 1793
			internal const string RefId = "refId";

			// Token: 0x04000702 RID: 1794
			internal const string Rid = "rid";

			// Token: 0x04000703 RID: 1795
			internal const string Desc = "desc";

			// Token: 0x04000704 RID: 1796
			internal const string RefAddr = "refAddr";

			// Token: 0x04000705 RID: 1797
			internal const string Invalidates = "invalidates";

			// Token: 0x04000706 RID: 1798
			internal const string Ttl = "ttl";
		}

		// Token: 0x0200015B RID: 347
		internal class ActionUri
		{
			// Token: 0x04000707 RID: 1799
			internal const string Query = "http://schemas.xmlsoap.org/ws/2001/10/referral#query";

			// Token: 0x04000708 RID: 1800
			internal const string QueryResponse = "http://schemas.xmlsoap.org/ws/2001/10/referral#queryResponse";

			// Token: 0x04000709 RID: 1801
			internal const string Registration = "http://schemas.xmlsoap.org/ws/2001/10/referral#registration";
		}
	}
}
