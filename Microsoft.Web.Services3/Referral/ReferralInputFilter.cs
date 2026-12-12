using System;
using System.Xml;

namespace Microsoft.Web.Services3.Referral
{
	// Token: 0x02000157 RID: 343
	internal class ReferralInputFilter : SoapInputFilter
	{
		// Token: 0x06000AC9 RID: 2761 RVA: 0x0002F310 File Offset: 0x0002E310
		public override void ProcessMessage(SoapEnvelope envelope)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			if (envelope.Header == null)
			{
				return;
			}
			XmlElement xmlElement = null;
			for (int i = 0; i < envelope.Header.ChildNodes.Count; i++)
			{
				XmlElement xmlElement2 = envelope.Header.ChildNodes[i] as XmlElement;
				if (xmlElement2 != null && xmlElement2.LocalName == "referrals" && xmlElement2.NamespaceURI == "http://schemas.xmlsoap.org/ws/2001/10/referral" && this.CanProcessHeader(xmlElement2, envelope.Context))
				{
					if (xmlElement != null)
					{
						throw new ReferralFormatException(ReferralFormatException.MoreThanOneReferralHeaders);
					}
					xmlElement = xmlElement2;
					foreach (object obj in xmlElement.ChildNodes)
					{
						XmlNode xmlNode = (XmlNode)obj;
						if (xmlNode is XmlElement)
						{
							Referral referral = new Referral();
							referral.LoadXml((XmlElement)xmlNode);
							ReferralCollection referrals = envelope.Context.Referrals;
							referrals.Add(referral);
							referrals.DidUnderstand = true;
						}
					}
				}
			}
			if (xmlElement != null)
			{
				envelope.Header.RemoveChild(xmlElement);
			}
		}
	}
}
