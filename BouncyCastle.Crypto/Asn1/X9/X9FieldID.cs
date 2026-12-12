using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Asn1.X9
{
	// Token: 0x020001B2 RID: 434
	public class X9FieldID : Asn1Encodable
	{
		// Token: 0x06000ADC RID: 2780 RVA: 0x0002C134 File Offset: 0x0002B134
		public X9FieldID(BigInteger primeP)
		{
			this.id = X9ObjectIdentifiers.PrimeField;
			this.parameters = new DerInteger(primeP);
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x0002C160 File Offset: 0x0002B160
		public X9FieldID(int m, int k1)
			: this(m, k1, 0, 0)
		{
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x0002C178 File Offset: 0x0002B178
		public X9FieldID(int m, int k1, int k2, int k3)
		{
			this.id = X9ObjectIdentifiers.CharacteristicTwoField;
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[]
			{
				new DerInteger(m)
			});
			if (k2 == 0)
			{
				if (k3 != 0)
				{
					throw new ArgumentException("inconsistent k values");
				}
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					X9ObjectIdentifiers.TPBasis,
					new DerInteger(k1)
				});
			}
			else
			{
				if (k2 <= k1 || k3 <= k2)
				{
					throw new ArgumentException("inconsistent k values");
				}
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					X9ObjectIdentifiers.PPBasis,
					new DerSequence(new Asn1Encodable[]
					{
						new DerInteger(k1),
						new DerInteger(k2),
						new DerInteger(k3)
					})
				});
			}
			this.parameters = new DerSequence(asn1EncodableVector);
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x0002C244 File Offset: 0x0002B244
		private X9FieldID(Asn1Sequence seq)
		{
			this.id = DerObjectIdentifier.GetInstance(seq[0]);
			this.parameters = seq[1].ToAsn1Object();
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x0002C27C File Offset: 0x0002B27C
		public static X9FieldID GetInstance(object obj)
		{
			if (obj is X9FieldID)
			{
				return (X9FieldID)obj;
			}
			if (obj == null)
			{
				return null;
			}
			return new X9FieldID(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000AE1 RID: 2785 RVA: 0x0002C2A8 File Offset: 0x0002B2A8
		public DerObjectIdentifier Identifier
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000AE2 RID: 2786 RVA: 0x0002C2BC File Offset: 0x0002B2BC
		public Asn1Object Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x0002C2D0 File Offset: 0x0002B2D0
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.id, this.parameters });
		}

		// Token: 0x04000722 RID: 1826
		private readonly DerObjectIdentifier id;

		// Token: 0x04000723 RID: 1827
		private readonly Asn1Object parameters;
	}
}
