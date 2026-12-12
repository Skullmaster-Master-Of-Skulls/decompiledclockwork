using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200014A RID: 330
	public class AttributeCertificate : Asn1Encodable
	{
		// Token: 0x060007FC RID: 2044 RVA: 0x00020780 File Offset: 0x0001F780
		public static AttributeCertificate GetInstance(object obj)
		{
			if (obj is AttributeCertificate)
			{
				return (AttributeCertificate)obj;
			}
			if (obj != null)
			{
				return new AttributeCertificate(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x000207AC File Offset: 0x0001F7AC
		public AttributeCertificate(AttributeCertificateInfo acinfo, AlgorithmIdentifier signatureAlgorithm, DerBitString signatureValue)
		{
			this.acinfo = acinfo;
			this.signatureAlgorithm = signatureAlgorithm;
			this.signatureValue = signatureValue;
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x000207D4 File Offset: 0x0001F7D4
		private AttributeCertificate(Asn1Sequence seq)
		{
			if (seq.Count != 3)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			this.acinfo = AttributeCertificateInfo.GetInstance(seq[0]);
			this.signatureAlgorithm = AlgorithmIdentifier.GetInstance(seq[1]);
			this.signatureValue = DerBitString.GetInstance(seq[2]);
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060007FF RID: 2047 RVA: 0x00020844 File Offset: 0x0001F844
		public AttributeCertificateInfo ACInfo
		{
			get
			{
				return this.acinfo;
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000800 RID: 2048 RVA: 0x00020858 File Offset: 0x0001F858
		public AlgorithmIdentifier SignatureAlgorithm
		{
			get
			{
				return this.signatureAlgorithm;
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000801 RID: 2049 RVA: 0x0002086C File Offset: 0x0001F86C
		public DerBitString SignatureValue
		{
			get
			{
				return this.signatureValue;
			}
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x00020880 File Offset: 0x0001F880
		public byte[] GetSignatureOctets()
		{
			return this.signatureValue.GetOctets();
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x00020898 File Offset: 0x0001F898
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.acinfo, this.signatureAlgorithm, this.signatureValue });
		}

		// Token: 0x04000598 RID: 1432
		private readonly AttributeCertificateInfo acinfo;

		// Token: 0x04000599 RID: 1433
		private readonly AlgorithmIdentifier signatureAlgorithm;

		// Token: 0x0400059A RID: 1434
		private readonly DerBitString signatureValue;
	}
}
