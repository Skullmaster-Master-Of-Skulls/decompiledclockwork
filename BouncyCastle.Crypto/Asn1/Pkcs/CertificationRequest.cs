using System;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000DF RID: 223
	public class CertificationRequest : Asn1Encodable
	{
		// Token: 0x060005C6 RID: 1478 RVA: 0x000171E0 File Offset: 0x000161E0
		public static CertificationRequest GetInstance(object obj)
		{
			if (obj is CertificationRequest)
			{
				return (CertificationRequest)obj;
			}
			if (obj != null)
			{
				return new CertificationRequest((Asn1Sequence)obj);
			}
			return null;
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0001720C File Offset: 0x0001620C
		protected CertificationRequest()
		{
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00017220 File Offset: 0x00016220
		public CertificationRequest(CertificationRequestInfo requestInfo, AlgorithmIdentifier algorithm, DerBitString signature)
		{
			this.reqInfo = requestInfo;
			this.sigAlgId = algorithm;
			this.sigBits = signature;
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00017248 File Offset: 0x00016248
		public CertificationRequest(Asn1Sequence seq)
		{
			if (seq.Count != 3)
			{
				throw new ArgumentException("Wrong number of elements in sequence", "seq");
			}
			this.reqInfo = CertificationRequestInfo.GetInstance(seq[0]);
			this.sigAlgId = AlgorithmIdentifier.GetInstance(seq[1]);
			this.sigBits = DerBitString.GetInstance(seq[2]);
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x000172AC File Offset: 0x000162AC
		public CertificationRequestInfo GetCertificationRequestInfo()
		{
			return this.reqInfo;
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x000172C0 File Offset: 0x000162C0
		public AlgorithmIdentifier SignatureAlgorithm
		{
			get
			{
				return this.sigAlgId;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x000172D4 File Offset: 0x000162D4
		public DerBitString Signature
		{
			get
			{
				return this.sigBits;
			}
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x000172E8 File Offset: 0x000162E8
		public byte[] GetSignatureOctets()
		{
			return this.sigBits.GetOctets();
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x00017300 File Offset: 0x00016300
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.reqInfo, this.sigAlgId, this.sigBits });
		}

		// Token: 0x040003AE RID: 942
		protected CertificationRequestInfo reqInfo;

		// Token: 0x040003AF RID: 943
		protected AlgorithmIdentifier sigAlgId;

		// Token: 0x040003B0 RID: 944
		protected DerBitString sigBits;
	}
}
