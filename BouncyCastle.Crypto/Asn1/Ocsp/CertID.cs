using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Ocsp
{
	// Token: 0x020000C9 RID: 201
	public class CertID : Asn1Encodable
	{
		// Token: 0x0600052E RID: 1326 RVA: 0x00015330 File Offset: 0x00014330
		public static CertID GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return CertID.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0001534C File Offset: 0x0001434C
		public static CertID GetInstance(object obj)
		{
			if (obj == null || obj is CertID)
			{
				return (CertID)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CertID((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0001539C File Offset: 0x0001439C
		public CertID(AlgorithmIdentifier hashAlgorithm, Asn1OctetString issuerNameHash, Asn1OctetString issuerKeyHash, DerInteger serialNumber)
		{
			this.hashAlgorithm = hashAlgorithm;
			this.issuerNameHash = issuerNameHash;
			this.issuerKeyHash = issuerKeyHash;
			this.serialNumber = serialNumber;
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x000153CC File Offset: 0x000143CC
		private CertID(Asn1Sequence seq)
		{
			if (seq.Count != 4)
			{
				throw new ArgumentException("Wrong number of elements in sequence", "seq");
			}
			this.hashAlgorithm = AlgorithmIdentifier.GetInstance(seq[0]);
			this.issuerNameHash = Asn1OctetString.GetInstance(seq[1]);
			this.issuerKeyHash = Asn1OctetString.GetInstance(seq[2]);
			this.serialNumber = DerInteger.GetInstance(seq[3]);
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x00015440 File Offset: 0x00014440
		public AlgorithmIdentifier HashAlgorithm
		{
			get
			{
				return this.hashAlgorithm;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x00015454 File Offset: 0x00014454
		public Asn1OctetString IssuerNameHash
		{
			get
			{
				return this.issuerNameHash;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x00015468 File Offset: 0x00014468
		public Asn1OctetString IssuerKeyHash
		{
			get
			{
				return this.issuerKeyHash;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x0001547C File Offset: 0x0001447C
		public DerInteger SerialNumber
		{
			get
			{
				return this.serialNumber;
			}
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x00015490 File Offset: 0x00014490
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.hashAlgorithm, this.issuerNameHash, this.issuerKeyHash, this.serialNumber });
		}

		// Token: 0x0400035F RID: 863
		private readonly AlgorithmIdentifier hashAlgorithm;

		// Token: 0x04000360 RID: 864
		private readonly Asn1OctetString issuerNameHash;

		// Token: 0x04000361 RID: 865
		private readonly Asn1OctetString issuerKeyHash;

		// Token: 0x04000362 RID: 866
		private readonly DerInteger serialNumber;
	}
}
