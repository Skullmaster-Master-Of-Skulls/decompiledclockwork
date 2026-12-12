using System;
using System.Collections;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200016B RID: 363
	public class PolicyMappings : Asn1Encodable
	{
		// Token: 0x06000918 RID: 2328 RVA: 0x00024E68 File Offset: 0x00023E68
		public PolicyMappings(Asn1Sequence seq)
		{
			this.seq = seq;
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x00024E84 File Offset: 0x00023E84
		public PolicyMappings(Hashtable mappings)
			: this(mappings)
		{
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x00024E98 File Offset: 0x00023E98
		public PolicyMappings(IDictionary mappings)
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			foreach (object obj in mappings.Keys)
			{
				string text = (string)obj;
				string text2 = (string)mappings[text];
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerSequence(new Asn1Encodable[]
					{
						new DerObjectIdentifier(text),
						new DerObjectIdentifier(text2)
					})
				});
			}
			this.seq = new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x00024F5C File Offset: 0x00023F5C
		public override Asn1Object ToAsn1Object()
		{
			return this.seq;
		}

		// Token: 0x0400061B RID: 1563
		private readonly Asn1Sequence seq;
	}
}
