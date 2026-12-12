using System;
using System.Collections;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000150 RID: 336
	public class CertificateList : Asn1Encodable
	{
		// Token: 0x06000835 RID: 2101 RVA: 0x00021468 File Offset: 0x00020468
		public static CertificateList GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return CertificateList.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x00021484 File Offset: 0x00020484
		public static CertificateList GetInstance(object obj)
		{
			if (obj is CertificateList)
			{
				return (CertificateList)obj;
			}
			if (obj != null)
			{
				return new CertificateList(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x000214B0 File Offset: 0x000204B0
		private CertificateList(Asn1Sequence seq)
		{
			if (seq.Count != 3)
			{
				throw new ArgumentException("sequence wrong size for CertificateList", "seq");
			}
			this.tbsCertList = TbsCertificateList.GetInstance(seq[0]);
			this.sigAlgID = AlgorithmIdentifier.GetInstance(seq[1]);
			this.sig = DerBitString.GetInstance(seq[2]);
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000838 RID: 2104 RVA: 0x00021514 File Offset: 0x00020514
		public TbsCertificateList TbsCertList
		{
			get
			{
				return this.tbsCertList;
			}
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x00021528 File Offset: 0x00020528
		public CrlEntry[] GetRevokedCertificates()
		{
			return this.tbsCertList.GetRevokedCertificates();
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x00021540 File Offset: 0x00020540
		public IEnumerable GetRevokedCertificateEnumeration()
		{
			return this.tbsCertList.GetRevokedCertificateEnumeration();
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x0600083B RID: 2107 RVA: 0x00021558 File Offset: 0x00020558
		public AlgorithmIdentifier SignatureAlgorithm
		{
			get
			{
				return this.sigAlgID;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x0600083C RID: 2108 RVA: 0x0002156C File Offset: 0x0002056C
		public DerBitString Signature
		{
			get
			{
				return this.sig;
			}
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00021580 File Offset: 0x00020580
		public byte[] GetSignatureOctets()
		{
			return this.sig.GetOctets();
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x0600083E RID: 2110 RVA: 0x00021598 File Offset: 0x00020598
		public int Version
		{
			get
			{
				return this.tbsCertList.Version;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x0600083F RID: 2111 RVA: 0x000215B0 File Offset: 0x000205B0
		public X509Name Issuer
		{
			get
			{
				return this.tbsCertList.Issuer;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000840 RID: 2112 RVA: 0x000215C8 File Offset: 0x000205C8
		public Time ThisUpdate
		{
			get
			{
				return this.tbsCertList.ThisUpdate;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000841 RID: 2113 RVA: 0x000215E0 File Offset: 0x000205E0
		public Time NextUpdate
		{
			get
			{
				return this.tbsCertList.NextUpdate;
			}
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x000215F8 File Offset: 0x000205F8
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.tbsCertList, this.sigAlgID, this.sig });
		}

		// Token: 0x040005AB RID: 1451
		private readonly TbsCertificateList tbsCertList;

		// Token: 0x040005AC RID: 1452
		private readonly AlgorithmIdentifier sigAlgID;

		// Token: 0x040005AD RID: 1453
		private readonly DerBitString sig;
	}
}
