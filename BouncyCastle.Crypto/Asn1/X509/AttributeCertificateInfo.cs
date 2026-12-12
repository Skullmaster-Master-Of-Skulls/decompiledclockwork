using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200014B RID: 331
	public class AttributeCertificateInfo : Asn1Encodable
	{
		// Token: 0x06000804 RID: 2052 RVA: 0x000208D0 File Offset: 0x0001F8D0
		public static AttributeCertificateInfo GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			return AttributeCertificateInfo.GetInstance(Asn1Sequence.GetInstance(obj, isExplicit));
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x000208EC File Offset: 0x0001F8EC
		public static AttributeCertificateInfo GetInstance(object obj)
		{
			if (obj is AttributeCertificateInfo)
			{
				return (AttributeCertificateInfo)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new AttributeCertificateInfo((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x00020938 File Offset: 0x0001F938
		private AttributeCertificateInfo(Asn1Sequence seq)
		{
			if (seq.Count < 7 || seq.Count > 9)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			this.version = DerInteger.GetInstance(seq[0]);
			this.holder = Holder.GetInstance(seq[1]);
			this.issuer = AttCertIssuer.GetInstance(seq[2]);
			this.signature = AlgorithmIdentifier.GetInstance(seq[3]);
			this.serialNumber = DerInteger.GetInstance(seq[4]);
			this.attrCertValidityPeriod = AttCertValidityPeriod.GetInstance(seq[5]);
			this.attributes = Asn1Sequence.GetInstance(seq[6]);
			for (int i = 7; i < seq.Count; i++)
			{
				Asn1Encodable asn1Encodable = seq[i];
				if (asn1Encodable is DerBitString)
				{
					this.issuerUniqueID = DerBitString.GetInstance(seq[i]);
				}
				else if (asn1Encodable is Asn1Sequence || asn1Encodable is X509Extensions)
				{
					this.extensions = X509Extensions.GetInstance(seq[i]);
				}
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000807 RID: 2055 RVA: 0x00020A50 File Offset: 0x0001FA50
		public DerInteger Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000808 RID: 2056 RVA: 0x00020A64 File Offset: 0x0001FA64
		public Holder Holder
		{
			get
			{
				return this.holder;
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x00020A78 File Offset: 0x0001FA78
		public AttCertIssuer Issuer
		{
			get
			{
				return this.issuer;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x00020A8C File Offset: 0x0001FA8C
		public AlgorithmIdentifier Signature
		{
			get
			{
				return this.signature;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x00020AA0 File Offset: 0x0001FAA0
		public DerInteger SerialNumber
		{
			get
			{
				return this.serialNumber;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x0600080C RID: 2060 RVA: 0x00020AB4 File Offset: 0x0001FAB4
		public AttCertValidityPeriod AttrCertValidityPeriod
		{
			get
			{
				return this.attrCertValidityPeriod;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x0600080D RID: 2061 RVA: 0x00020AC8 File Offset: 0x0001FAC8
		public Asn1Sequence Attributes
		{
			get
			{
				return this.attributes;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x00020ADC File Offset: 0x0001FADC
		public DerBitString IssuerUniqueID
		{
			get
			{
				return this.issuerUniqueID;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x0600080F RID: 2063 RVA: 0x00020AF0 File Offset: 0x0001FAF0
		public X509Extensions Extensions
		{
			get
			{
				return this.extensions;
			}
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x00020B04 File Offset: 0x0001FB04
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.version, this.holder, this.issuer, this.signature, this.serialNumber, this.attrCertValidityPeriod, this.attributes });
			if (this.issuerUniqueID != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.issuerUniqueID });
			}
			if (this.extensions != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.extensions });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400059B RID: 1435
		internal readonly DerInteger version;

		// Token: 0x0400059C RID: 1436
		internal readonly Holder holder;

		// Token: 0x0400059D RID: 1437
		internal readonly AttCertIssuer issuer;

		// Token: 0x0400059E RID: 1438
		internal readonly AlgorithmIdentifier signature;

		// Token: 0x0400059F RID: 1439
		internal readonly DerInteger serialNumber;

		// Token: 0x040005A0 RID: 1440
		internal readonly AttCertValidityPeriod attrCertValidityPeriod;

		// Token: 0x040005A1 RID: 1441
		internal readonly Asn1Sequence attributes;

		// Token: 0x040005A2 RID: 1442
		internal readonly DerBitString issuerUniqueID;

		// Token: 0x040005A3 RID: 1443
		internal readonly X509Extensions extensions;
	}
}
