using System;
using System.Web.Services.Protocols;

namespace Microsoft.Web.Services3.Referral
{
	// Token: 0x02000156 RID: 342
	[Serializable]
	public class ReferralFormatException : WseSoapHeaderException
	{
		// Token: 0x06000AC3 RID: 2755 RVA: 0x0002F197 File Offset: 0x0002E197
		private static string BuildMessage(Uri refid, string message)
		{
			if (refid != null)
			{
				return message + " The Referral Id is: " + refid.ToString();
			}
			return message;
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x0002F1B5 File Offset: 0x0002E1B5
		public ReferralFormatException(string message)
			: base(message, SoapException.ClientFaultCode)
		{
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x0002F1C3 File Offset: 0x0002E1C3
		public ReferralFormatException(Uri refid, string message)
			: base(ReferralFormatException.BuildMessage(refid, message), SoapException.ClientFaultCode)
		{
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x0002F1D7 File Offset: 0x0002E1D7
		public ReferralFormatException(Uri refid, string message, Exception innerException)
			: base(ReferralFormatException.BuildMessage(refid, message), SoapException.ClientFaultCode, innerException)
		{
		}

		// Token: 0x040006E5 RID: 1765
		public static readonly string BadRefIdValue = SR.GetString("WSE605");

		// Token: 0x040006E6 RID: 1766
		public static readonly string BadMatchCombination = SR.GetString("WSE606");

		// Token: 0x040006E7 RID: 1767
		public static readonly string BadDescValue = SR.GetString("WSE607");

		// Token: 0x040006E8 RID: 1768
		public static readonly string BadExactValue = SR.GetString("WSE608");

		// Token: 0x040006E9 RID: 1769
		public static readonly string BadPrefixValue = SR.GetString("WSE609");

		// Token: 0x040006EA RID: 1770
		public static readonly string BadViaValue = SR.GetString("WSE610");

		// Token: 0x040006EB RID: 1771
		public static readonly string NegativeTtlValue = SR.GetString("WSE626");

		// Token: 0x040006EC RID: 1772
		public static readonly string BadTtlValue = SR.GetString("WSE612");

		// Token: 0x040006ED RID: 1773
		public static readonly string BadTransport = SR.GetString("WSE625");

		// Token: 0x040006EE RID: 1774
		public static readonly string BadRidValue = SR.GetString("WSE611");

		// Token: 0x040006EF RID: 1775
		public static readonly string SignedTtlValue = SR.GetString("WSE628");

		// Token: 0x040006F0 RID: 1776
		public static readonly string ExactIsNotAbsoluteUri = SR.GetString("WSE629");

		// Token: 0x040006F1 RID: 1777
		public static readonly string PrefixIsNotAbsoluteUri = SR.GetString("WSE630");

		// Token: 0x040006F2 RID: 1778
		public static readonly string ViaIsNotAbsoluteUri = SR.GetString("WSE631");

		// Token: 0x040006F3 RID: 1779
		public static readonly string MoreThanOneReferralHeaders = SR.GetString("WSE633");

		// Token: 0x040006F4 RID: 1780
		public static readonly string BadRefAddrValue = SR.GetString("WSE602");

		// Token: 0x040006F5 RID: 1781
		public static readonly string BadCreatedValue = SR.GetString("WSE634");

		// Token: 0x040006F6 RID: 1782
		public static readonly string RefAddrIsNotAbsoluteUri = SR.GetString("WSE603");
	}
}
