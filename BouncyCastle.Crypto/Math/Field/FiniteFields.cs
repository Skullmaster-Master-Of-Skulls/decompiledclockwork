using System;

namespace Org.BouncyCastle.Math.Field
{
	// Token: 0x02000555 RID: 1365
	public abstract class FiniteFields
	{
		// Token: 0x06002991 RID: 10641 RVA: 0x000D6004 File Offset: 0x000D5004
		public static IPolynomialExtensionField GetBinaryExtensionField(int[] exponents)
		{
			if (exponents[0] != 0)
			{
				throw new ArgumentException("Irreducible polynomials in GF(2) must have constant term", "exponents");
			}
			for (int i = 1; i < exponents.Length; i++)
			{
				if (exponents[i] <= exponents[i - 1])
				{
					throw new ArgumentException("Polynomial exponents must be montonically increasing", "exponents");
				}
			}
			return new GenericPolynomialExtensionField(FiniteFields.GF_2, new GF2Polynomial(exponents));
		}

		// Token: 0x06002992 RID: 10642 RVA: 0x000D6060 File Offset: 0x000D5060
		public static IFiniteField GetPrimeField(BigInteger characteristic)
		{
			int bitLength = characteristic.BitLength;
			if (characteristic.SignValue <= 0 || bitLength < 2)
			{
				throw new ArgumentException("Must be >= 2", "characteristic");
			}
			if (bitLength < 3)
			{
				switch (characteristic.IntValue)
				{
				case 2:
					return FiniteFields.GF_2;
				case 3:
					return FiniteFields.GF_3;
				}
			}
			return new PrimeField(characteristic);
		}

		// Token: 0x040015BF RID: 5567
		internal static readonly IFiniteField GF_2 = new PrimeField(BigInteger.ValueOf(2L));

		// Token: 0x040015C0 RID: 5568
		internal static readonly IFiniteField GF_3 = new PrimeField(BigInteger.ValueOf(3L));
	}
}
