using System;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Asn1.Crmf
{
	// Token: 0x0200006B RID: 107
	public class CertTemplateBuilder
	{
		// Token: 0x060002EC RID: 748 RVA: 0x0000BDF8 File Offset: 0x0000ADF8
		public virtual CertTemplateBuilder SetVersion(int ver)
		{
			this.version = new DerInteger(ver);
			return this;
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0000BE14 File Offset: 0x0000AE14
		public virtual CertTemplateBuilder SetSerialNumber(DerInteger ser)
		{
			this.serialNumber = ser;
			return this;
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000BE2C File Offset: 0x0000AE2C
		public virtual CertTemplateBuilder SetSigningAlg(AlgorithmIdentifier aid)
		{
			this.signingAlg = aid;
			return this;
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0000BE44 File Offset: 0x0000AE44
		public virtual CertTemplateBuilder SetIssuer(X509Name name)
		{
			this.issuer = name;
			return this;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0000BE5C File Offset: 0x0000AE5C
		public virtual CertTemplateBuilder SetValidity(OptionalValidity v)
		{
			this.validity = v;
			return this;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0000BE74 File Offset: 0x0000AE74
		public virtual CertTemplateBuilder SetSubject(X509Name name)
		{
			this.subject = name;
			return this;
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000BE8C File Offset: 0x0000AE8C
		public virtual CertTemplateBuilder SetPublicKey(SubjectPublicKeyInfo spki)
		{
			this.publicKey = spki;
			return this;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0000BEA4 File Offset: 0x0000AEA4
		public virtual CertTemplateBuilder SetIssuerUID(DerBitString uid)
		{
			this.issuerUID = uid;
			return this;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0000BEBC File Offset: 0x0000AEBC
		public virtual CertTemplateBuilder SetSubjectUID(DerBitString uid)
		{
			this.subjectUID = uid;
			return this;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0000BED4 File Offset: 0x0000AED4
		public virtual CertTemplateBuilder SetExtensions(X509Extensions extens)
		{
			this.extensions = extens;
			return this;
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x0000BEEC File Offset: 0x0000AEEC
		public virtual CertTemplate Build()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			this.AddOptional(asn1EncodableVector, 0, false, this.version);
			this.AddOptional(asn1EncodableVector, 1, false, this.serialNumber);
			this.AddOptional(asn1EncodableVector, 2, false, this.signingAlg);
			this.AddOptional(asn1EncodableVector, 3, true, this.issuer);
			this.AddOptional(asn1EncodableVector, 4, false, this.validity);
			this.AddOptional(asn1EncodableVector, 5, true, this.subject);
			this.AddOptional(asn1EncodableVector, 6, false, this.publicKey);
			this.AddOptional(asn1EncodableVector, 7, false, this.issuerUID);
			this.AddOptional(asn1EncodableVector, 8, false, this.subjectUID);
			this.AddOptional(asn1EncodableVector, 9, false, this.extensions);
			return CertTemplate.GetInstance(new DerSequence(asn1EncodableVector));
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0000BFA8 File Offset: 0x0000AFA8
		private void AddOptional(Asn1EncodableVector v, int tagNo, bool isExplicit, Asn1Encodable obj)
		{
			if (obj != null)
			{
				v.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(isExplicit, tagNo, obj)
				});
			}
		}

		// Token: 0x0400019E RID: 414
		private DerInteger version;

		// Token: 0x0400019F RID: 415
		private DerInteger serialNumber;

		// Token: 0x040001A0 RID: 416
		private AlgorithmIdentifier signingAlg;

		// Token: 0x040001A1 RID: 417
		private X509Name issuer;

		// Token: 0x040001A2 RID: 418
		private OptionalValidity validity;

		// Token: 0x040001A3 RID: 419
		private X509Name subject;

		// Token: 0x040001A4 RID: 420
		private SubjectPublicKeyInfo publicKey;

		// Token: 0x040001A5 RID: 421
		private DerBitString issuerUID;

		// Token: 0x040001A6 RID: 422
		private DerBitString subjectUID;

		// Token: 0x040001A7 RID: 423
		private X509Extensions extensions;
	}
}
