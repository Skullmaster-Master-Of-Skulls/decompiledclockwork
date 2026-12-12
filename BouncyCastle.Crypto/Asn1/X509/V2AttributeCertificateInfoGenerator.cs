using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000181 RID: 385
	public class V2AttributeCertificateInfoGenerator
	{
		// Token: 0x060009AA RID: 2474 RVA: 0x00026B58 File Offset: 0x00025B58
		public V2AttributeCertificateInfoGenerator()
		{
			this.version = new DerInteger(1);
			this.attributes = new Asn1EncodableVector(new Asn1Encodable[0]);
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x00026B88 File Offset: 0x00025B88
		public void SetHolder(Holder holder)
		{
			this.holder = holder;
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x00026B9C File Offset: 0x00025B9C
		public void AddAttribute(string oid, Asn1Encodable value)
		{
			this.attributes.Add(new Asn1Encodable[]
			{
				new AttributeX509(new DerObjectIdentifier(oid), new DerSet(value))
			});
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x00026BD0 File Offset: 0x00025BD0
		public void AddAttribute(AttributeX509 attribute)
		{
			this.attributes.Add(new Asn1Encodable[] { attribute });
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x00026BF4 File Offset: 0x00025BF4
		public void SetSerialNumber(DerInteger serialNumber)
		{
			this.serialNumber = serialNumber;
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x00026C08 File Offset: 0x00025C08
		public void SetSignature(AlgorithmIdentifier signature)
		{
			this.signature = signature;
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x00026C1C File Offset: 0x00025C1C
		public void SetIssuer(AttCertIssuer issuer)
		{
			this.issuer = issuer;
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x00026C30 File Offset: 0x00025C30
		public void SetStartDate(DerGeneralizedTime startDate)
		{
			this.startDate = startDate;
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x00026C44 File Offset: 0x00025C44
		public void SetEndDate(DerGeneralizedTime endDate)
		{
			this.endDate = endDate;
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x00026C58 File Offset: 0x00025C58
		public void SetIssuerUniqueID(DerBitString issuerUniqueID)
		{
			this.issuerUniqueID = issuerUniqueID;
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x00026C6C File Offset: 0x00025C6C
		public void SetExtensions(X509Extensions extensions)
		{
			this.extensions = extensions;
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x00026C80 File Offset: 0x00025C80
		public AttributeCertificateInfo GenerateAttributeCertificateInfo()
		{
			if (this.serialNumber == null || this.signature == null || this.issuer == null || this.startDate == null || this.endDate == null || this.holder == null || this.attributes == null)
			{
				throw new InvalidOperationException("not all mandatory fields set in V2 AttributeCertificateInfo generator");
			}
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.version, this.holder, this.issuer, this.signature, this.serialNumber });
			asn1EncodableVector.Add(new Asn1Encodable[]
			{
				new AttCertValidityPeriod(this.startDate, this.endDate)
			});
			asn1EncodableVector.Add(new Asn1Encodable[]
			{
				new DerSequence(this.attributes)
			});
			if (this.issuerUniqueID != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.issuerUniqueID });
			}
			if (this.extensions != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.extensions });
			}
			return AttributeCertificateInfo.GetInstance(new DerSequence(asn1EncodableVector));
		}

		// Token: 0x04000660 RID: 1632
		internal DerInteger version;

		// Token: 0x04000661 RID: 1633
		internal Holder holder;

		// Token: 0x04000662 RID: 1634
		internal AttCertIssuer issuer;

		// Token: 0x04000663 RID: 1635
		internal AlgorithmIdentifier signature;

		// Token: 0x04000664 RID: 1636
		internal DerInteger serialNumber;

		// Token: 0x04000665 RID: 1637
		internal Asn1EncodableVector attributes;

		// Token: 0x04000666 RID: 1638
		internal DerBitString issuerUniqueID;

		// Token: 0x04000667 RID: 1639
		internal X509Extensions extensions;

		// Token: 0x04000668 RID: 1640
		internal DerGeneralizedTime startDate;

		// Token: 0x04000669 RID: 1641
		internal DerGeneralizedTime endDate;
	}
}
