using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000174 RID: 372
	public class SubjectPublicKeyInfo : Asn1Encodable
	{
		// Token: 0x0600094E RID: 2382 RVA: 0x00025A70 File Offset: 0x00024A70
		public static SubjectPublicKeyInfo GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return SubjectPublicKeyInfo.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x00025A8C File Offset: 0x00024A8C
		public static SubjectPublicKeyInfo GetInstance(object obj)
		{
			if (obj is SubjectPublicKeyInfo)
			{
				return (SubjectPublicKeyInfo)obj;
			}
			if (obj != null)
			{
				return new SubjectPublicKeyInfo(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x00025AB8 File Offset: 0x00024AB8
		public SubjectPublicKeyInfo(AlgorithmIdentifier algID, Asn1Encodable publicKey)
		{
			this.keyData = new DerBitString(publicKey);
			this.algID = algID;
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x00025AE0 File Offset: 0x00024AE0
		public SubjectPublicKeyInfo(AlgorithmIdentifier algID, byte[] publicKey)
		{
			this.keyData = new DerBitString(publicKey);
			this.algID = algID;
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x00025B08 File Offset: 0x00024B08
		private SubjectPublicKeyInfo(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.algID = AlgorithmIdentifier.GetInstance(seq[0]);
			this.keyData = DerBitString.GetInstance(seq[1]);
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000953 RID: 2387 RVA: 0x00025B68 File Offset: 0x00024B68
		public AlgorithmIdentifier AlgorithmID
		{
			get
			{
				return this.algID;
			}
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x00025B7C File Offset: 0x00024B7C
		public Asn1Object GetPublicKey()
		{
			return Asn1Object.FromByteArray(this.keyData.GetOctets());
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000955 RID: 2389 RVA: 0x00025B9C File Offset: 0x00024B9C
		public DerBitString PublicKeyData
		{
			get
			{
				return this.keyData;
			}
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x00025BB0 File Offset: 0x00024BB0
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.algID, this.keyData });
		}

		// Token: 0x04000632 RID: 1586
		private readonly AlgorithmIdentifier algID;

		// Token: 0x04000633 RID: 1587
		private readonly DerBitString keyData;
	}
}
