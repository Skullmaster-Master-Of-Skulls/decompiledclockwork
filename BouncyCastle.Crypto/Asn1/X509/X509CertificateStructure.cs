using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000186 RID: 390
	public class X509CertificateStructure : Asn1Encodable
	{
		// Token: 0x060009DF RID: 2527 RVA: 0x00027634 File Offset: 0x00026634
		public static X509CertificateStructure GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return X509CertificateStructure.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x00027650 File Offset: 0x00026650
		public static X509CertificateStructure GetInstance(object obj)
		{
			if (obj is X509CertificateStructure)
			{
				return (X509CertificateStructure)obj;
			}
			if (obj == null)
			{
				return null;
			}
			return new X509CertificateStructure(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x0002767C File Offset: 0x0002667C
		public X509CertificateStructure(TbsCertificateStructure tbsCert, AlgorithmIdentifier sigAlgID, DerBitString sig)
		{
			if (tbsCert == null)
			{
				throw new ArgumentNullException("tbsCert");
			}
			if (sigAlgID == null)
			{
				throw new ArgumentNullException("sigAlgID");
			}
			if (sig == null)
			{
				throw new ArgumentNullException("sig");
			}
			this.tbsCert = tbsCert;
			this.sigAlgID = sigAlgID;
			this.sig = sig;
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x000276D0 File Offset: 0x000266D0
		private X509CertificateStructure(Asn1Sequence seq)
		{
			if (seq.Count != 3)
			{
				throw new ArgumentException("sequence wrong size for a certificate", "seq");
			}
			this.tbsCert = TbsCertificateStructure.GetInstance(seq[0]);
			this.sigAlgID = AlgorithmIdentifier.GetInstance(seq[1]);
			this.sig = DerBitString.GetInstance(seq[2]);
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x060009E3 RID: 2531 RVA: 0x00027734 File Offset: 0x00026734
		public TbsCertificateStructure TbsCertificate
		{
			get
			{
				return this.tbsCert;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x060009E4 RID: 2532 RVA: 0x00027748 File Offset: 0x00026748
		public int Version
		{
			get
			{
				return this.tbsCert.Version;
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x060009E5 RID: 2533 RVA: 0x00027760 File Offset: 0x00026760
		public DerInteger SerialNumber
		{
			get
			{
				return this.tbsCert.SerialNumber;
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x060009E6 RID: 2534 RVA: 0x00027778 File Offset: 0x00026778
		public X509Name Issuer
		{
			get
			{
				return this.tbsCert.Issuer;
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x060009E7 RID: 2535 RVA: 0x00027790 File Offset: 0x00026790
		public Time StartDate
		{
			get
			{
				return this.tbsCert.StartDate;
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x060009E8 RID: 2536 RVA: 0x000277A8 File Offset: 0x000267A8
		public Time EndDate
		{
			get
			{
				return this.tbsCert.EndDate;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x060009E9 RID: 2537 RVA: 0x000277C0 File Offset: 0x000267C0
		public X509Name Subject
		{
			get
			{
				return this.tbsCert.Subject;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x060009EA RID: 2538 RVA: 0x000277D8 File Offset: 0x000267D8
		public SubjectPublicKeyInfo SubjectPublicKeyInfo
		{
			get
			{
				return this.tbsCert.SubjectPublicKeyInfo;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x060009EB RID: 2539 RVA: 0x000277F0 File Offset: 0x000267F0
		public AlgorithmIdentifier SignatureAlgorithm
		{
			get
			{
				return this.sigAlgID;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x060009EC RID: 2540 RVA: 0x00027804 File Offset: 0x00026804
		public DerBitString Signature
		{
			get
			{
				return this.sig;
			}
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x00027818 File Offset: 0x00026818
		public byte[] GetSignatureOctets()
		{
			return this.sig.GetOctets();
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x00027830 File Offset: 0x00026830
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.tbsCert, this.sigAlgID, this.sig });
		}

		// Token: 0x04000681 RID: 1665
		private readonly TbsCertificateStructure tbsCert;

		// Token: 0x04000682 RID: 1666
		private readonly AlgorithmIdentifier sigAlgID;

		// Token: 0x04000683 RID: 1667
		private readonly DerBitString sig;
	}
}
