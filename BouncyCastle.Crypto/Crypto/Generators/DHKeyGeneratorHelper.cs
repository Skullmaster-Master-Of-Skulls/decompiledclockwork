using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC.Multiplier;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x02000341 RID: 833
	internal class DHKeyGeneratorHelper
	{
		// Token: 0x06001621 RID: 5665 RVA: 0x0007EA3C File Offset: 0x0007DA3C
		private DHKeyGeneratorHelper()
		{
		}

		// Token: 0x06001622 RID: 5666 RVA: 0x0007EA50 File Offset: 0x0007DA50
		internal BigInteger CalculatePrivate(DHParameters dhParams, SecureRandom random)
		{
			int l = dhParams.L;
			if (l != 0)
			{
				int num = l >> 2;
				BigInteger bigInteger;
				do
				{
					bigInteger = new BigInteger(l, random).SetBit(l - 1);
				}
				while (WNafUtilities.GetNafWeight(bigInteger) < num);
				return bigInteger;
			}
			BigInteger bigInteger2 = BigInteger.Two;
			int m = dhParams.M;
			if (m != 0)
			{
				bigInteger2 = BigInteger.One.ShiftLeft(m - 1);
			}
			BigInteger bigInteger3 = dhParams.Q;
			if (bigInteger3 == null)
			{
				bigInteger3 = dhParams.P;
			}
			BigInteger bigInteger4 = bigInteger3.Subtract(BigInteger.Two);
			int num2 = bigInteger4.BitLength >> 2;
			BigInteger bigInteger5;
			do
			{
				bigInteger5 = BigIntegers.CreateRandomInRange(bigInteger2, bigInteger4, random);
			}
			while (WNafUtilities.GetNafWeight(bigInteger5) < num2);
			return bigInteger5;
		}

		// Token: 0x06001623 RID: 5667 RVA: 0x0007EAEC File Offset: 0x0007DAEC
		internal BigInteger CalculatePublic(DHParameters dhParams, BigInteger x)
		{
			return dhParams.G.ModPow(x, dhParams.P);
		}

		// Token: 0x04000E21 RID: 3617
		internal static readonly DHKeyGeneratorHelper Instance = new DHKeyGeneratorHelper();
	}
}
