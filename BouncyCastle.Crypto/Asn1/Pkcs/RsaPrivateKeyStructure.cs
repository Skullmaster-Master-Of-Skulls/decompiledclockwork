using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000F3 RID: 243
	public class RsaPrivateKeyStructure : Asn1Encodable
	{
		// Token: 0x06000650 RID: 1616 RVA: 0x00019478 File Offset: 0x00018478
		public static RsaPrivateKeyStructure GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			return RsaPrivateKeyStructure.GetInstance(Asn1Sequence.GetInstance(obj, isExplicit));
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00019494 File Offset: 0x00018494
		public static RsaPrivateKeyStructure GetInstance(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			if (obj is RsaPrivateKeyStructure)
			{
				return (RsaPrivateKeyStructure)obj;
			}
			return new RsaPrivateKeyStructure(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x000194C0 File Offset: 0x000184C0
		public RsaPrivateKeyStructure(BigInteger modulus, BigInteger publicExponent, BigInteger privateExponent, BigInteger prime1, BigInteger prime2, BigInteger exponent1, BigInteger exponent2, BigInteger coefficient)
		{
			this.modulus = modulus;
			this.publicExponent = publicExponent;
			this.privateExponent = privateExponent;
			this.prime1 = prime1;
			this.prime2 = prime2;
			this.exponent1 = exponent1;
			this.exponent2 = exponent2;
			this.coefficient = coefficient;
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x00019510 File Offset: 0x00018510
		[Obsolete("Use 'GetInstance' method(s) instead")]
		public RsaPrivateKeyStructure(Asn1Sequence seq)
		{
			BigInteger value = ((DerInteger)seq[0]).Value;
			if (value.IntValue != 0)
			{
				throw new ArgumentException("wrong version for RSA private key");
			}
			this.modulus = ((DerInteger)seq[1]).Value;
			this.publicExponent = ((DerInteger)seq[2]).Value;
			this.privateExponent = ((DerInteger)seq[3]).Value;
			this.prime1 = ((DerInteger)seq[4]).Value;
			this.prime2 = ((DerInteger)seq[5]).Value;
			this.exponent1 = ((DerInteger)seq[6]).Value;
			this.exponent2 = ((DerInteger)seq[7]).Value;
			this.coefficient = ((DerInteger)seq[8]).Value;
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x00019600 File Offset: 0x00018600
		public BigInteger Modulus
		{
			get
			{
				return this.modulus;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x00019614 File Offset: 0x00018614
		public BigInteger PublicExponent
		{
			get
			{
				return this.publicExponent;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x00019628 File Offset: 0x00018628
		public BigInteger PrivateExponent
		{
			get
			{
				return this.privateExponent;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x0001963C File Offset: 0x0001863C
		public BigInteger Prime1
		{
			get
			{
				return this.prime1;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x00019650 File Offset: 0x00018650
		public BigInteger Prime2
		{
			get
			{
				return this.prime2;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x00019664 File Offset: 0x00018664
		public BigInteger Exponent1
		{
			get
			{
				return this.exponent1;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x00019678 File Offset: 0x00018678
		public BigInteger Exponent2
		{
			get
			{
				return this.exponent2;
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x0001968C File Offset: 0x0001868C
		public BigInteger Coefficient
		{
			get
			{
				return this.coefficient;
			}
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x000196A0 File Offset: 0x000186A0
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[]
			{
				new DerInteger(0),
				new DerInteger(this.Modulus),
				new DerInteger(this.PublicExponent),
				new DerInteger(this.PrivateExponent),
				new DerInteger(this.Prime1),
				new DerInteger(this.Prime2),
				new DerInteger(this.Exponent1),
				new DerInteger(this.Exponent2),
				new DerInteger(this.Coefficient)
			});
		}

		// Token: 0x04000463 RID: 1123
		private readonly BigInteger modulus;

		// Token: 0x04000464 RID: 1124
		private readonly BigInteger publicExponent;

		// Token: 0x04000465 RID: 1125
		private readonly BigInteger privateExponent;

		// Token: 0x04000466 RID: 1126
		private readonly BigInteger prime1;

		// Token: 0x04000467 RID: 1127
		private readonly BigInteger prime2;

		// Token: 0x04000468 RID: 1128
		private readonly BigInteger exponent1;

		// Token: 0x04000469 RID: 1129
		private readonly BigInteger exponent2;

		// Token: 0x0400046A RID: 1130
		private readonly BigInteger coefficient;
	}
}
