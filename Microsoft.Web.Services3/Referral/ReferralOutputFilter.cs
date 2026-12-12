using System;

namespace Microsoft.Web.Services3.Referral
{
	// Token: 0x02000158 RID: 344
	internal class ReferralOutputFilter : SoapOutputFilter
	{
		// Token: 0x06000ACB RID: 2763 RVA: 0x0002F460 File Offset: 0x0002E460
		public override void ProcessMessage(SoapEnvelope envelope)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			if (envelope.Context.Referrals.Count > 0)
			{
				envelope.CreateHeader().AppendChild(envelope.Context.Referrals.GetXml(envelope));
			}
		}
	}
}
