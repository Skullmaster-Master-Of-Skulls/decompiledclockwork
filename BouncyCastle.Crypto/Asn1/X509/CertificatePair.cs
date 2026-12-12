using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000151 RID: 337
	public class CertificatePair : Asn1Encodable
	{
		// Token: 0x06000843 RID: 2115 RVA: 0x00021630 File Offset: 0x00020630
		public static CertificatePair GetInstance(object obj)
		{
			if (obj == null || obj is CertificatePair)
			{
				return (CertificatePair)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CertificatePair((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x00021680 File Offset: 0x00020680
		private CertificatePair(Asn1Sequence seq)
		{
			if (seq.Count != 1 && seq.Count != 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			foreach (object obj in seq)
			{
				Asn1TaggedObject instance = Asn1TaggedObject.GetInstance(obj);
				if (instance.TagNo == 0)
				{
					this.forward = X509CertificateStructure.GetInstance(instance, true);
				}
				else
				{
					if (instance.TagNo != 1)
					{
						throw new ArgumentException("Bad tag number: " + instance.TagNo);
					}
					this.reverse = X509CertificateStructure.GetInstance(instance, true);
				}
			}
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x00021760 File Offset: 0x00020760
		public CertificatePair(X509CertificateStructure forward, X509CertificateStructure reverse)
		{
			this.forward = forward;
			this.reverse = reverse;
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x00021784 File Offset: 0x00020784
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.forward != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(0, this.forward)
				});
			}
			if (this.reverse != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(1, this.reverse)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000847 RID: 2119 RVA: 0x000217F0 File Offset: 0x000207F0
		public X509CertificateStructure Forward
		{
			get
			{
				return this.forward;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000848 RID: 2120 RVA: 0x00021804 File Offset: 0x00020804
		public X509CertificateStructure Reverse
		{
			get
			{
				return this.reverse;
			}
		}

		// Token: 0x040005AE RID: 1454
		private X509CertificateStructure forward;

		// Token: 0x040005AF RID: 1455
		private X509CertificateStructure reverse;
	}
}
