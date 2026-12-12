using System;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Asn1.Smime
{
	// Token: 0x0200011F RID: 287
	public class SmimeCapabilitiesAttribute : AttributeX509
	{
		// Token: 0x06000710 RID: 1808 RVA: 0x0001C638 File Offset: 0x0001B638
		public SmimeCapabilitiesAttribute(SmimeCapabilityVector capabilities)
			: base(SmimeAttributes.SmimeCapabilities, new DerSet(new DerSequence(capabilities.ToAsn1EncodableVector())))
		{
		}
	}
}
