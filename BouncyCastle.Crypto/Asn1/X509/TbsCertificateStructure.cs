using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000179 RID: 377
	public class TbsCertificateStructure : Asn1Encodable
	{
		// Token: 0x06000968 RID: 2408 RVA: 0x00025EE8 File Offset: 0x00024EE8
		public static TbsCertificateStructure GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return TbsCertificateStructure.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x00025F04 File Offset: 0x00024F04
		public static TbsCertificateStructure GetInstance(object obj)
		{
			if (obj is TbsCertificateStructure)
			{
				return (TbsCertificateStructure)obj;
			}
			if (obj != null)
			{
				return new TbsCertificateStructure(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x00025F30 File Offset: 0x00024F30
		internal TbsCertificateStructure(Asn1Sequence seq)
		{
			int num = 0;
			this.seq = seq;
			if (seq[0] is DerTaggedObject)
			{
				this.version = DerInteger.GetInstance((Asn1TaggedObject)seq[0], true);
			}
			else
			{
				num = -1;
				this.version = new DerInteger(0);
			}
			this.serialNumber = DerInteger.GetInstance(seq[num + 1]);
			this.signature = AlgorithmIdentifier.GetInstance(seq[num + 2]);
			this.issuer = X509Name.GetInstance(seq[num + 3]);
			Asn1Sequence asn1Sequence = (Asn1Sequence)seq[num + 4];
			this.startDate = Time.GetInstance(asn1Sequence[0]);
			this.endDate = Time.GetInstance(asn1Sequence[1]);
			this.subject = X509Name.GetInstance(seq[num + 5]);
			this.subjectPublicKeyInfo = SubjectPublicKeyInfo.GetInstance(seq[num + 6]);
			for (int i = seq.Count - (num + 6) - 1; i > 0; i--)
			{
				DerTaggedObject derTaggedObject = (DerTaggedObject)seq[num + 6 + i];
				switch (derTaggedObject.TagNo)
				{
				case 1:
					this.issuerUniqueID = DerBitString.GetInstance(derTaggedObject, false);
					break;
				case 2:
					this.subjectUniqueID = DerBitString.GetInstance(derTaggedObject, false);
					break;
				case 3:
					this.extensions = X509Extensions.GetInstance(derTaggedObject);
					break;
				}
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x0600096B RID: 2411 RVA: 0x0002608C File Offset: 0x0002508C
		public int Version
		{
			get
			{
				return this.version.Value.IntValue + 1;
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x0600096C RID: 2412 RVA: 0x000260AC File Offset: 0x000250AC
		public DerInteger VersionNumber
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x0600096D RID: 2413 RVA: 0x000260C0 File Offset: 0x000250C0
		public DerInteger SerialNumber
		{
			get
			{
				return this.serialNumber;
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x0600096E RID: 2414 RVA: 0x000260D4 File Offset: 0x000250D4
		public AlgorithmIdentifier Signature
		{
			get
			{
				return this.signature;
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x0600096F RID: 2415 RVA: 0x000260E8 File Offset: 0x000250E8
		public X509Name Issuer
		{
			get
			{
				return this.issuer;
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000970 RID: 2416 RVA: 0x000260FC File Offset: 0x000250FC
		public Time StartDate
		{
			get
			{
				return this.startDate;
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000971 RID: 2417 RVA: 0x00026110 File Offset: 0x00025110
		public Time EndDate
		{
			get
			{
				return this.endDate;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000972 RID: 2418 RVA: 0x00026124 File Offset: 0x00025124
		public X509Name Subject
		{
			get
			{
				return this.subject;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000973 RID: 2419 RVA: 0x00026138 File Offset: 0x00025138
		public SubjectPublicKeyInfo SubjectPublicKeyInfo
		{
			get
			{
				return this.subjectPublicKeyInfo;
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000974 RID: 2420 RVA: 0x0002614C File Offset: 0x0002514C
		public DerBitString IssuerUniqueID
		{
			get
			{
				return this.issuerUniqueID;
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000975 RID: 2421 RVA: 0x00026160 File Offset: 0x00025160
		public DerBitString SubjectUniqueID
		{
			get
			{
				return this.subjectUniqueID;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000976 RID: 2422 RVA: 0x00026174 File Offset: 0x00025174
		public X509Extensions Extensions
		{
			get
			{
				return this.extensions;
			}
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x00026188 File Offset: 0x00025188
		public override Asn1Object ToAsn1Object()
		{
			return this.seq;
		}

		// Token: 0x0400063B RID: 1595
		internal Asn1Sequence seq;

		// Token: 0x0400063C RID: 1596
		internal DerInteger version;

		// Token: 0x0400063D RID: 1597
		internal DerInteger serialNumber;

		// Token: 0x0400063E RID: 1598
		internal AlgorithmIdentifier signature;

		// Token: 0x0400063F RID: 1599
		internal X509Name issuer;

		// Token: 0x04000640 RID: 1600
		internal Time startDate;

		// Token: 0x04000641 RID: 1601
		internal Time endDate;

		// Token: 0x04000642 RID: 1602
		internal X509Name subject;

		// Token: 0x04000643 RID: 1603
		internal SubjectPublicKeyInfo subjectPublicKeyInfo;

		// Token: 0x04000644 RID: 1604
		internal DerBitString issuerUniqueID;

		// Token: 0x04000645 RID: 1605
		internal DerBitString subjectUniqueID;

		// Token: 0x04000646 RID: 1606
		internal X509Extensions extensions;
	}
}
