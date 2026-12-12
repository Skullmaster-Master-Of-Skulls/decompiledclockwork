using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Esf
{
	// Token: 0x0200009B RID: 155
	public class SignerAttribute : Asn1Encodable
	{
		// Token: 0x06000427 RID: 1063 RVA: 0x00010BE8 File Offset: 0x0000FBE8
		public static SignerAttribute GetInstance(object obj)
		{
			if (obj == null || obj is SignerAttribute)
			{
				return (SignerAttribute)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new SignerAttribute(obj);
			}
			throw new ArgumentException("Unknown object in 'SignerAttribute' factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00010C30 File Offset: 0x0000FC30
		private SignerAttribute(object obj)
		{
			Asn1Sequence asn1Sequence = (Asn1Sequence)obj;
			DerTaggedObject derTaggedObject = (DerTaggedObject)asn1Sequence[0];
			if (derTaggedObject.TagNo == 0)
			{
				this.claimedAttributes = Asn1Sequence.GetInstance(derTaggedObject, true);
				return;
			}
			if (derTaggedObject.TagNo == 1)
			{
				this.certifiedAttributes = AttributeCertificate.GetInstance(derTaggedObject);
				return;
			}
			throw new ArgumentException("illegal tag.", "obj");
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00010C94 File Offset: 0x0000FC94
		public SignerAttribute(Asn1Sequence claimedAttributes)
		{
			this.claimedAttributes = claimedAttributes;
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00010CB0 File Offset: 0x0000FCB0
		public SignerAttribute(AttributeCertificate certifiedAttributes)
		{
			this.certifiedAttributes = certifiedAttributes;
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x00010CCC File Offset: 0x0000FCCC
		public virtual Asn1Sequence ClaimedAttributes
		{
			get
			{
				return this.claimedAttributes;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x00010CE0 File Offset: 0x0000FCE0
		public virtual AttributeCertificate CertifiedAttributes
		{
			get
			{
				return this.certifiedAttributes;
			}
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00010CF4 File Offset: 0x0000FCF4
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.claimedAttributes != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(0, this.claimedAttributes)
				});
			}
			else
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(1, this.certifiedAttributes)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400025D RID: 605
		private Asn1Sequence claimedAttributes;

		// Token: 0x0400025E RID: 606
		private AttributeCertificate certifiedAttributes;
	}
}
