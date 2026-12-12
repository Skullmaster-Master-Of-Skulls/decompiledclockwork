using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Math.EC.Multiplier;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x02000357 RID: 855
	public class RsaKeyPairGenerator : IAsymmetricCipherKeyPairGenerator
	{
		// Token: 0x060016A6 RID: 5798 RVA: 0x00081E1C File Offset: 0x00080E1C
		public virtual void Init(KeyGenerationParameters parameters)
		{
			if (parameters is RsaKeyGenerationParameters)
			{
				this.parameters = (RsaKeyGenerationParameters)parameters;
				return;
			}
			this.parameters = new RsaKeyGenerationParameters(RsaKeyPairGenerator.DefaultPublicExponent, parameters.Random, parameters.Strength, 100);
		}

		// Token: 0x060016A7 RID: 5799 RVA: 0x00081E5C File Offset: 0x00080E5C
		public virtual AsymmetricCipherKeyPair GenerateKeyPair()
		{
			int num2;
			BigInteger publicExponent;
			BigInteger bigInteger;
			BigInteger bigInteger2;
			BigInteger bigInteger4;
			BigInteger bigInteger6;
			BigInteger bigInteger7;
			BigInteger bigInteger10;
			do
			{
				int strength = this.parameters.Strength;
				int num = (strength + 1) / 2;
				num2 = strength - num;
				int num3 = strength / 3;
				int num4 = strength >> 2;
				publicExponent = this.parameters.PublicExponent;
				bigInteger = this.ChooseRandomPrime(num, publicExponent);
				for (;;)
				{
					bigInteger2 = this.ChooseRandomPrime(num2, publicExponent);
					BigInteger bigInteger3 = bigInteger2.Subtract(bigInteger).Abs();
					if (bigInteger3.BitLength >= num3)
					{
						bigInteger4 = bigInteger.Multiply(bigInteger2);
						if (bigInteger4.BitLength != strength)
						{
							bigInteger = bigInteger.Max(bigInteger2);
						}
						else
						{
							if (WNafUtilities.GetNafWeight(bigInteger4) >= num4)
							{
								break;
							}
							bigInteger = this.ChooseRandomPrime(num, publicExponent);
						}
					}
				}
				if (bigInteger.CompareTo(bigInteger2) < 0)
				{
					BigInteger bigInteger5 = bigInteger;
					bigInteger = bigInteger2;
					bigInteger2 = bigInteger5;
				}
				bigInteger6 = bigInteger.Subtract(RsaKeyPairGenerator.One);
				bigInteger7 = bigInteger2.Subtract(RsaKeyPairGenerator.One);
				BigInteger bigInteger8 = bigInteger6.Gcd(bigInteger7);
				BigInteger bigInteger9 = bigInteger6.Divide(bigInteger8).Multiply(bigInteger7);
				bigInteger10 = publicExponent.ModInverse(bigInteger9);
			}
			while (bigInteger10.BitLength <= num2);
			BigInteger bigInteger11 = bigInteger10.Remainder(bigInteger6);
			BigInteger bigInteger12 = bigInteger10.Remainder(bigInteger7);
			BigInteger bigInteger13 = bigInteger2.ModInverse(bigInteger);
			return new AsymmetricCipherKeyPair(new RsaKeyParameters(false, bigInteger4, publicExponent), new RsaPrivateCrtKeyParameters(bigInteger4, publicExponent, bigInteger10, bigInteger, bigInteger2, bigInteger11, bigInteger12, bigInteger13));
		}

		// Token: 0x060016A8 RID: 5800 RVA: 0x00081FB0 File Offset: 0x00080FB0
		protected virtual BigInteger ChooseRandomPrime(int bitlength, BigInteger e)
		{
			bool flag = e.BitLength <= RsaKeyPairGenerator.SPECIAL_E_BITS && Arrays.Contains(RsaKeyPairGenerator.SPECIAL_E_VALUES, e.IntValue);
			BigInteger bigInteger;
			do
			{
				bigInteger = new BigInteger(bitlength, 1, this.parameters.Random);
			}
			while (bigInteger.Mod(e).Equals(RsaKeyPairGenerator.One) || !bigInteger.IsProbablePrime(this.parameters.Certainty, true) || (!flag && !e.Gcd(bigInteger.Subtract(RsaKeyPairGenerator.One)).Equals(RsaKeyPairGenerator.One)));
			return bigInteger;
		}

		// Token: 0x04000E55 RID: 3669
		protected const int DefaultTests = 100;

		// Token: 0x04000E56 RID: 3670
		private static readonly int[] SPECIAL_E_VALUES = new int[] { 3, 5, 17, 257, 65537 };

		// Token: 0x04000E57 RID: 3671
		private static readonly int SPECIAL_E_HIGHEST = RsaKeyPairGenerator.SPECIAL_E_VALUES[RsaKeyPairGenerator.SPECIAL_E_VALUES.Length - 1];

		// Token: 0x04000E58 RID: 3672
		private static readonly int SPECIAL_E_BITS = BigInteger.ValueOf((long)RsaKeyPairGenerator.SPECIAL_E_HIGHEST).BitLength;

		// Token: 0x04000E59 RID: 3673
		protected static readonly BigInteger One = BigInteger.One;

		// Token: 0x04000E5A RID: 3674
		protected static readonly BigInteger DefaultPublicExponent = BigInteger.ValueOf(65537L);

		// Token: 0x04000E5B RID: 3675
		protected RsaKeyGenerationParameters parameters;
	}
}
