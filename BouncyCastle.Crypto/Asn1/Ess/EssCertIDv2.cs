using System;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Ess
{
	// Token: 0x020000A1 RID: 161
	public class EssCertIDv2 : Asn1Encodable
	{
		// Token: 0x0600044E RID: 1102 RVA: 0x00011484 File Offset: 0x00010484
		public static EssCertIDv2 GetInstance(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			EssCertIDv2 essCertIDv = obj as EssCertIDv2;
			if (essCertIDv != null)
			{
				return essCertIDv;
			}
			return new EssCertIDv2(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x000114B0 File Offset: 0x000104B0
		private EssCertIDv2(Asn1Sequence seq)
		{
			if (seq.Count > 3)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			int num = 0;
			if (seq[0] is Asn1OctetString)
			{
				this.hashAlgorithm = EssCertIDv2.DefaultAlgID;
			}
			else
			{
				this.hashAlgorithm = AlgorithmIdentifier.GetInstance(seq[num++].ToAsn1Object());
			}
			this.certHash = Asn1OctetString.GetInstance(seq[num++].ToAsn1Object()).GetOctets();
			if (seq.Count > num)
			{
				this.issuerSerial = IssuerSerial.GetInstance(Asn1Sequence.GetInstance(seq[num].ToAsn1Object()));
			}
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0001156C File Offset: 0x0001056C
		public EssCertIDv2(byte[] certHash)
			: this(null, certHash, null)
		{
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x00011584 File Offset: 0x00010584
		public EssCertIDv2(AlgorithmIdentifier algId, byte[] certHash)
			: this(algId, certHash, null)
		{
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0001159C File Offset: 0x0001059C
		public EssCertIDv2(byte[] certHash, IssuerSerial issuerSerial)
			: this(null, certHash, issuerSerial)
		{
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x000115B4 File Offset: 0x000105B4
		public EssCertIDv2(AlgorithmIdentifier algId, byte[] certHash, IssuerSerial issuerSerial)
		{
			if (algId == null)
			{
				this.hashAlgorithm = EssCertIDv2.DefaultAlgID;
			}
			else
			{
				this.hashAlgorithm = algId;
			}
			this.certHash = certHash;
			this.issuerSerial = issuerSerial;
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x000115EC File Offset: 0x000105EC
		public AlgorithmIdentifier HashAlgorithm
		{
			get
			{
				return this.hashAlgorithm;
			}
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00011600 File Offset: 0x00010600
		public byte[] GetCertHash()
		{
			return Arrays.Clone(this.certHash);
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x00011618 File Offset: 0x00010618
		public IssuerSerial IssuerSerial
		{
			get
			{
				return this.issuerSerial;
			}
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0001162C File Offset: 0x0001062C
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (!this.hashAlgorithm.Equals(EssCertIDv2.DefaultAlgID))
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.hashAlgorithm });
			}
			asn1EncodableVector.Add(new Asn1Encodable[] { new DerOctetString(this.certHash).ToAsn1Object() });
			if (this.issuerSerial != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.issuerSerial });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000269 RID: 617
		private readonly AlgorithmIdentifier hashAlgorithm;

		// Token: 0x0400026A RID: 618
		private readonly byte[] certHash;

		// Token: 0x0400026B RID: 619
		private readonly IssuerSerial issuerSerial;

		// Token: 0x0400026C RID: 620
		private static readonly AlgorithmIdentifier DefaultAlgID = new AlgorithmIdentifier(NistObjectIdentifiers.IdSha256);
	}
}
