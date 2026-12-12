using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.IsisMtt.Ocsp
{
	// Token: 0x020000AD RID: 173
	public class CertHash : Asn1Encodable
	{
		// Token: 0x06000498 RID: 1176 RVA: 0x000127C8 File Offset: 0x000117C8
		public static CertHash GetInstance(object obj)
		{
			if (obj == null || obj is CertHash)
			{
				return (CertHash)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CertHash((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00012818 File Offset: 0x00011818
		private CertHash(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			this.hashAlgorithm = AlgorithmIdentifier.GetInstance(seq[0]);
			this.certificateHash = Asn1OctetString.GetInstance(seq[1]).GetOctets();
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00012878 File Offset: 0x00011878
		public CertHash(AlgorithmIdentifier hashAlgorithm, byte[] certificateHash)
		{
			if (hashAlgorithm == null)
			{
				throw new ArgumentNullException("hashAlgorithm");
			}
			if (certificateHash == null)
			{
				throw new ArgumentNullException("certificateHash");
			}
			this.hashAlgorithm = hashAlgorithm;
			this.certificateHash = (byte[])certificateHash.Clone();
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x000128C0 File Offset: 0x000118C0
		public AlgorithmIdentifier HashAlgorithm
		{
			get
			{
				return this.hashAlgorithm;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x000128D4 File Offset: 0x000118D4
		public byte[] CertificateHash
		{
			get
			{
				return (byte[])this.certificateHash.Clone();
			}
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x000128F4 File Offset: 0x000118F4
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[]
			{
				this.hashAlgorithm,
				new DerOctetString(this.certificateHash)
			});
		}

		// Token: 0x040002A6 RID: 678
		private readonly AlgorithmIdentifier hashAlgorithm;

		// Token: 0x040002A7 RID: 679
		private readonly byte[] certificateHash;
	}
}
