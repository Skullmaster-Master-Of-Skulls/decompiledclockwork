using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000184 RID: 388
	public class V3TbsCertificateGenerator
	{
		// Token: 0x060009D0 RID: 2512 RVA: 0x00027368 File Offset: 0x00026368
		public void SetSerialNumber(DerInteger serialNumber)
		{
			this.serialNumber = serialNumber;
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x0002737C File Offset: 0x0002637C
		public void SetSignature(AlgorithmIdentifier signature)
		{
			this.signature = signature;
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x00027390 File Offset: 0x00026390
		public void SetIssuer(X509Name issuer)
		{
			this.issuer = issuer;
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x000273A4 File Offset: 0x000263A4
		public void SetStartDate(DerUtcTime startDate)
		{
			this.startDate = new Time(startDate);
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x000273C0 File Offset: 0x000263C0
		public void SetStartDate(Time startDate)
		{
			this.startDate = startDate;
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x000273D4 File Offset: 0x000263D4
		public void SetEndDate(DerUtcTime endDate)
		{
			this.endDate = new Time(endDate);
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x000273F0 File Offset: 0x000263F0
		public void SetEndDate(Time endDate)
		{
			this.endDate = endDate;
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x00027404 File Offset: 0x00026404
		public void SetSubject(X509Name subject)
		{
			this.subject = subject;
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x00027418 File Offset: 0x00026418
		public void SetIssuerUniqueID(DerBitString uniqueID)
		{
			this.issuerUniqueID = uniqueID;
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x0002742C File Offset: 0x0002642C
		public void SetSubjectUniqueID(DerBitString uniqueID)
		{
			this.subjectUniqueID = uniqueID;
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x00027440 File Offset: 0x00026440
		public void SetSubjectPublicKeyInfo(SubjectPublicKeyInfo pubKeyInfo)
		{
			this.subjectPublicKeyInfo = pubKeyInfo;
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x00027454 File Offset: 0x00026454
		public void SetExtensions(X509Extensions extensions)
		{
			this.extensions = extensions;
			if (extensions != null)
			{
				X509Extension extension = extensions.GetExtension(X509Extensions.SubjectAlternativeName);
				if (extension != null && extension.IsCritical)
				{
					this.altNamePresentAndCritical = true;
				}
			}
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x0002748C File Offset: 0x0002648C
		public TbsCertificateStructure GenerateTbsCertificate()
		{
			if (this.serialNumber == null || this.signature == null || this.issuer == null || this.startDate == null || this.endDate == null || (this.subject == null && !this.altNamePresentAndCritical) || this.subjectPublicKeyInfo == null)
			{
				throw new InvalidOperationException("not all mandatory fields set in V3 TBScertificate generator");
			}
			DerSequence derSequence = new DerSequence(new Asn1Encodable[] { this.startDate, this.endDate });
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.version, this.serialNumber, this.signature, this.issuer, derSequence });
			if (this.subject != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.subject });
			}
			else
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { DerSequence.Empty });
			}
			asn1EncodableVector.Add(new Asn1Encodable[] { this.subjectPublicKeyInfo });
			if (this.issuerUniqueID != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 1, this.issuerUniqueID)
				});
			}
			if (this.subjectUniqueID != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 2, this.subjectUniqueID)
				});
			}
			if (this.extensions != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(3, this.extensions)
				});
			}
			return new TbsCertificateStructure(new DerSequence(asn1EncodableVector));
		}

		// Token: 0x04000674 RID: 1652
		internal DerTaggedObject version = new DerTaggedObject(0, new DerInteger(2));

		// Token: 0x04000675 RID: 1653
		internal DerInteger serialNumber;

		// Token: 0x04000676 RID: 1654
		internal AlgorithmIdentifier signature;

		// Token: 0x04000677 RID: 1655
		internal X509Name issuer;

		// Token: 0x04000678 RID: 1656
		internal Time startDate;

		// Token: 0x04000679 RID: 1657
		internal Time endDate;

		// Token: 0x0400067A RID: 1658
		internal X509Name subject;

		// Token: 0x0400067B RID: 1659
		internal SubjectPublicKeyInfo subjectPublicKeyInfo;

		// Token: 0x0400067C RID: 1660
		internal X509Extensions extensions;

		// Token: 0x0400067D RID: 1661
		private bool altNamePresentAndCritical;

		// Token: 0x0400067E RID: 1662
		private DerBitString issuerUniqueID;

		// Token: 0x0400067F RID: 1663
		private DerBitString subjectUniqueID;
	}
}
