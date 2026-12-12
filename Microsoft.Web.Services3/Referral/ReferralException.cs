using System;

namespace Microsoft.Web.Services3.Referral
{
	// Token: 0x02000155 RID: 341
	[Serializable]
	public class ReferralException : SystemException
	{
		// Token: 0x06000AC1 RID: 2753 RVA: 0x0002F184 File Offset: 0x0002E184
		public ReferralException(string message, Exception ex)
			: base(message, ex)
		{
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x0002F18E File Offset: 0x0002E18E
		public ReferralException(string message)
			: base(message)
		{
		}
	}
}
