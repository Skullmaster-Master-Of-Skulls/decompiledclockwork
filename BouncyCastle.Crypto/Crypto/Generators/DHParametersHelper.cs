using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC.Multiplier;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x02000344 RID: 836
	internal class DHParametersHelper
	{
		// Token: 0x0600162B RID: 5675 RVA: 0x0007EC28 File Offset: 0x0007DC28
		private static BigInteger[] ConstructBigPrimeProducts(int[] primeProducts)
		{
			BigInteger[] array = new BigInteger[primeProducts.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = BigInteger.ValueOf((long)primeProducts[i]);
			}
			return array;
		}

		// Token: 0x0600162C RID: 5676 RVA: 0x0007EC5C File Offset: 0x0007DC5C
		internal static BigInteger[] GenerateSafePrimes(int size, int certainty, SecureRandom random)
		{
			int num = size - 1;
			int num2 = size >> 2;
			BigInteger bigInteger;
			BigInteger bigInteger2;
			if (size <= 32)
			{
				for (;;)
				{
					bigInteger = new BigInteger(num, 2, random);
					bigInteger2 = bigInteger.ShiftLeft(1).Add(BigInteger.One);
					if (bigInteger2.IsProbablePrime(certainty, true))
					{
						if (certainty <= 2 || bigInteger.IsProbablePrime(certainty, true))
						{
							break;
						}
					}
				}
			}
			else
			{
				for (;;)
				{
					bigInteger = new BigInteger(num, 0, random);
					for (;;)
					{
						IL_0051:
						for (int i = 0; i < DHParametersHelper.primeLists.Length; i++)
						{
							int num3 = bigInteger.Remainder(DHParametersHelper.BigPrimeProducts[i]).IntValue;
							if (i == 0)
							{
								int num4 = num3 % 3;
								if (num4 != 2)
								{
									int num5 = 2 * num4 + 2;
									bigInteger = bigInteger.Add(BigInteger.ValueOf((long)num5));
									num3 = (num3 + num5) % DHParametersHelper.primeProducts[i];
								}
							}
							foreach (int num6 in DHParametersHelper.primeLists[i])
							{
								int num7 = num3 % num6;
								if (num7 == 0 || num7 == num6 >> 1)
								{
									bigInteger = bigInteger.Add(DHParametersHelper.Six);
									goto IL_0051;
								}
							}
						}
						break;
					}
					if (bigInteger.BitLength == num && bigInteger.RabinMillerTest(2, random, true))
					{
						bigInteger2 = bigInteger.ShiftLeft(1).Add(BigInteger.One);
						if (bigInteger2.RabinMillerTest(certainty, random, true) && (certainty <= 2 || bigInteger.RabinMillerTest(certainty - 2, random, true)) && WNafUtilities.GetNafWeight(bigInteger2) >= num2)
						{
							break;
						}
					}
				}
			}
			return new BigInteger[] { bigInteger2, bigInteger };
		}

		// Token: 0x0600162D RID: 5677 RVA: 0x0007EDD8 File Offset: 0x0007DDD8
		internal static BigInteger SelectGenerator(BigInteger p, BigInteger q, SecureRandom random)
		{
			BigInteger bigInteger = p.Subtract(BigInteger.Two);
			BigInteger bigInteger3;
			do
			{
				BigInteger bigInteger2 = BigIntegers.CreateRandomInRange(BigInteger.Two, bigInteger, random);
				bigInteger3 = bigInteger2.ModPow(BigInteger.Two, p);
			}
			while (bigInteger3.Equals(BigInteger.One));
			return bigInteger3;
		}

		// Token: 0x04000E26 RID: 3622
		private static readonly BigInteger Six = BigInteger.ValueOf(6L);

		// Token: 0x04000E27 RID: 3623
		private static readonly int[][] primeLists = BigInteger.primeLists;

		// Token: 0x04000E28 RID: 3624
		private static readonly int[] primeProducts = BigInteger.primeProducts;

		// Token: 0x04000E29 RID: 3625
		private static readonly BigInteger[] BigPrimeProducts = DHParametersHelper.ConstructBigPrimeProducts(DHParametersHelper.primeProducts);
	}
}
