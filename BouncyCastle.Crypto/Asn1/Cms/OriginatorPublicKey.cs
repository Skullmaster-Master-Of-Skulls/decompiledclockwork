using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000052 RID: 82
	public class OriginatorPublicKey : Asn1Encodable
	{
		// Token: 0x06000224 RID: 548 RVA: 0x00009484 File Offset: 0x00008484
		public OriginatorPublicKey(AlgorithmIdentifier algorithm, byte[] publicKey)
		{
			this.mAlgorithm = algorithm;
			this.mPublicKey = new DerBitString(publicKey);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x000094AC File Offset: 0x000084AC
		[Obsolete("Use 'GetInstance' instead")]
		public OriginatorPublicKey(Asn1Sequence seq)
		{
			this.mAlgorithm = AlgorithmIdentifier.GetInstance(seq[0]);
			this.mPublicKey = DerBitString.GetInstance(seq[1]);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x000094E4 File Offset: 0x000084E4
		public static OriginatorPublicKey GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return OriginatorPublicKey.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00009500 File Offset: 0x00008500
		public static OriginatorPublicKey GetInstance(object obj)
		{
			if (obj == null || obj is OriginatorPublicKey)
			{
				return (OriginatorPublicKey)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new OriginatorPublicKey(Asn1Sequence.GetInstance(obj));
			}
			throw new ArgumentException("Invalid OriginatorPublicKey: " + Platform.GetTypeName(obj));
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000228 RID: 552 RVA: 0x00009548 File Offset: 0x00008548
		public AlgorithmIdentifier Algorithm
		{
			get
			{
				return this.mAlgorithm;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000229 RID: 553 RVA: 0x0000955C File Offset: 0x0000855C
		public DerBitString PublicKey
		{
			get
			{
				return this.mPublicKey;
			}
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00009570 File Offset: 0x00008570
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.mAlgorithm, this.mPublicKey });
		}

		// Token: 0x0400014B RID: 331
		private readonly AlgorithmIdentifier mAlgorithm;

		// Token: 0x0400014C RID: 332
		private readonly DerBitString mPublicKey;
	}
}
