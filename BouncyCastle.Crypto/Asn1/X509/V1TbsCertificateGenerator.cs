using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000180 RID: 384
	public class V1TbsCertificateGenerator
	{
		// Token: 0x060009A0 RID: 2464 RVA: 0x000269E0 File Offset: 0x000259E0
		public void SetSerialNumber(DerInteger serialNumber)
		{
			this.serialNumber = serialNumber;
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x000269F4 File Offset: 0x000259F4
		public void SetSignature(AlgorithmIdentifier signature)
		{
			this.signature = signature;
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x00026A08 File Offset: 0x00025A08
		public void SetIssuer(X509Name issuer)
		{
			this.issuer = issuer;
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x00026A1C File Offset: 0x00025A1C
		public void SetStartDate(Time startDate)
		{
			this.startDate = startDate;
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x00026A30 File Offset: 0x00025A30
		public void SetStartDate(DerUtcTime startDate)
		{
			this.startDate = new Time(startDate);
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00026A4C File Offset: 0x00025A4C
		public void SetEndDate(Time endDate)
		{
			this.endDate = endDate;
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x00026A60 File Offset: 0x00025A60
		public void SetEndDate(DerUtcTime endDate)
		{
			this.endDate = new Time(endDate);
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x00026A7C File Offset: 0x00025A7C
		public void SetSubject(X509Name subject)
		{
			this.subject = subject;
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x00026A90 File Offset: 0x00025A90
		public void SetSubjectPublicKeyInfo(SubjectPublicKeyInfo pubKeyInfo)
		{
			this.subjectPublicKeyInfo = pubKeyInfo;
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x00026AA4 File Offset: 0x00025AA4
		public TbsCertificateStructure GenerateTbsCertificate()
		{
			if (this.serialNumber == null || this.signature == null || this.issuer == null || this.startDate == null || this.endDate == null || this.subject == null || this.subjectPublicKeyInfo == null)
			{
				throw new InvalidOperationException("not all mandatory fields set in V1 TBScertificate generator");
			}
			return new TbsCertificateStructure(new DerSequence(new Asn1Encodable[]
			{
				this.serialNumber,
				this.signature,
				this.issuer,
				new DerSequence(new Asn1Encodable[] { this.startDate, this.endDate }),
				this.subject,
				this.subjectPublicKeyInfo
			}));
		}

		// Token: 0x04000658 RID: 1624
		internal DerTaggedObject version = new DerTaggedObject(0, new DerInteger(0));

		// Token: 0x04000659 RID: 1625
		internal DerInteger serialNumber;

		// Token: 0x0400065A RID: 1626
		internal AlgorithmIdentifier signature;

		// Token: 0x0400065B RID: 1627
		internal X509Name issuer;

		// Token: 0x0400065C RID: 1628
		internal Time startDate;

		// Token: 0x0400065D RID: 1629
		internal Time endDate;

		// Token: 0x0400065E RID: 1630
		internal X509Name subject;

		// Token: 0x0400065F RID: 1631
		internal SubjectPublicKeyInfo subjectPublicKeyInfo;
	}
}
