using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X9
{
	// Token: 0x020001AE RID: 430
	public class X9Curve : Asn1Encodable
	{
		// Token: 0x06000AB9 RID: 2745 RVA: 0x0002B860 File Offset: 0x0002A860
		public X9Curve(ECCurve curve)
			: this(curve, null)
		{
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x0002B878 File Offset: 0x0002A878
		public X9Curve(ECCurve curve, byte[] seed)
		{
			if (curve == null)
			{
				throw new ArgumentNullException("curve");
			}
			this.curve = curve;
			this.seed = Arrays.Clone(seed);
			if (ECAlgorithms.IsFpCurve(curve))
			{
				this.fieldIdentifier = X9ObjectIdentifiers.PrimeField;
				return;
			}
			if (ECAlgorithms.IsF2mCurve(curve))
			{
				this.fieldIdentifier = X9ObjectIdentifiers.CharacteristicTwoField;
				return;
			}
			throw new ArgumentException("This type of ECCurve is not implemented");
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x0002B8E0 File Offset: 0x0002A8E0
		public X9Curve(X9FieldID fieldID, Asn1Sequence seq)
		{
			if (fieldID == null)
			{
				throw new ArgumentNullException("fieldID");
			}
			if (seq == null)
			{
				throw new ArgumentNullException("seq");
			}
			this.fieldIdentifier = fieldID.Identifier;
			if (this.fieldIdentifier.Equals(X9ObjectIdentifiers.PrimeField))
			{
				BigInteger value = ((DerInteger)fieldID.Parameters).Value;
				X9FieldElement x9FieldElement = new X9FieldElement(value, (Asn1OctetString)seq[0]);
				X9FieldElement x9FieldElement2 = new X9FieldElement(value, (Asn1OctetString)seq[1]);
				this.curve = new FpCurve(value, x9FieldElement.Value.ToBigInteger(), x9FieldElement2.Value.ToBigInteger());
			}
			else if (this.fieldIdentifier.Equals(X9ObjectIdentifiers.CharacteristicTwoField))
			{
				DerSequence derSequence = (DerSequence)fieldID.Parameters;
				int intValue = ((DerInteger)derSequence[0]).Value.IntValue;
				DerObjectIdentifier derObjectIdentifier = (DerObjectIdentifier)derSequence[1];
				int num = 0;
				int num2 = 0;
				int num3;
				if (derObjectIdentifier.Equals(X9ObjectIdentifiers.TPBasis))
				{
					num3 = ((DerInteger)derSequence[2]).Value.IntValue;
				}
				else
				{
					DerSequence derSequence2 = (DerSequence)derSequence[2];
					num3 = ((DerInteger)derSequence2[0]).Value.IntValue;
					num = ((DerInteger)derSequence2[1]).Value.IntValue;
					num2 = ((DerInteger)derSequence2[2]).Value.IntValue;
				}
				X9FieldElement x9FieldElement3 = new X9FieldElement(intValue, num3, num, num2, (Asn1OctetString)seq[0]);
				X9FieldElement x9FieldElement4 = new X9FieldElement(intValue, num3, num, num2, (Asn1OctetString)seq[1]);
				this.curve = new F2mCurve(intValue, num3, num, num2, x9FieldElement3.Value.ToBigInteger(), x9FieldElement4.Value.ToBigInteger());
			}
			if (seq.Count == 3)
			{
				this.seed = ((DerBitString)seq[2]).GetBytes();
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000ABC RID: 2748 RVA: 0x0002BAE0 File Offset: 0x0002AAE0
		public ECCurve Curve
		{
			get
			{
				return this.curve;
			}
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x0002BAF4 File Offset: 0x0002AAF4
		public byte[] GetSeed()
		{
			return Arrays.Clone(this.seed);
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x0002BB0C File Offset: 0x0002AB0C
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.fieldIdentifier.Equals(X9ObjectIdentifiers.PrimeField) || this.fieldIdentifier.Equals(X9ObjectIdentifiers.CharacteristicTwoField))
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { new X9FieldElement(this.curve.A).ToAsn1Object() });
				asn1EncodableVector.Add(new Asn1Encodable[] { new X9FieldElement(this.curve.B).ToAsn1Object() });
			}
			if (this.seed != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerBitString(this.seed)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000715 RID: 1813
		private readonly ECCurve curve;

		// Token: 0x04000716 RID: 1814
		private readonly byte[] seed;

		// Token: 0x04000717 RID: 1815
		private readonly DerObjectIdentifier fieldIdentifier;
	}
}
