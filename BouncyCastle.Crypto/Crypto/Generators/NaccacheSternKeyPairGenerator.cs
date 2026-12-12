using System;
using System.Collections;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Generators
{
	// Token: 0x0200034F RID: 847
	public class NaccacheSternKeyPairGenerator : IAsymmetricCipherKeyPairGenerator
	{
		// Token: 0x06001663 RID: 5731 RVA: 0x00080944 File Offset: 0x0007F944
		public void Init(KeyGenerationParameters parameters)
		{
			this.param = (NaccacheSternKeyGenerationParameters)parameters;
		}

		// Token: 0x06001664 RID: 5732 RVA: 0x00080960 File Offset: 0x0007F960
		public AsymmetricCipherKeyPair GenerateKeyPair()
		{
			int strength = this.param.Strength;
			SecureRandom random = this.param.Random;
			int certainty = this.param.Certainty;
			IList list = NaccacheSternKeyPairGenerator.findFirstPrimes(this.param.CountSmallPrimes);
			list = NaccacheSternKeyPairGenerator.permuteList(list, random);
			BigInteger bigInteger = BigInteger.One;
			BigInteger bigInteger2 = BigInteger.One;
			for (int i = 0; i < list.Count / 2; i++)
			{
				bigInteger = bigInteger.Multiply((BigInteger)list[i]);
			}
			for (int j = list.Count / 2; j < list.Count; j++)
			{
				bigInteger2 = bigInteger2.Multiply((BigInteger)list[j]);
			}
			BigInteger bigInteger3 = bigInteger.Multiply(bigInteger2);
			int num = strength - bigInteger3.BitLength - 48;
			BigInteger bigInteger4 = NaccacheSternKeyPairGenerator.generatePrime(num / 2 + 1, certainty, random);
			BigInteger bigInteger5 = NaccacheSternKeyPairGenerator.generatePrime(num / 2 + 1, certainty, random);
			long num2 = 0L;
			BigInteger bigInteger6 = bigInteger4.Multiply(bigInteger).ShiftLeft(1);
			BigInteger bigInteger7 = bigInteger5.Multiply(bigInteger2).ShiftLeft(1);
			BigInteger bigInteger8;
			BigInteger bigInteger9;
			BigInteger bigInteger10;
			BigInteger bigInteger11;
			for (;;)
			{
				num2 += 1L;
				bigInteger8 = NaccacheSternKeyPairGenerator.generatePrime(24, certainty, random);
				bigInteger9 = bigInteger8.Multiply(bigInteger6).Add(BigInteger.One);
				if (bigInteger9.IsProbablePrime(certainty, true))
				{
					for (;;)
					{
						bigInteger10 = NaccacheSternKeyPairGenerator.generatePrime(24, certainty, random);
						if (!bigInteger8.Equals(bigInteger10))
						{
							bigInteger11 = bigInteger10.Multiply(bigInteger7).Add(BigInteger.One);
							if (bigInteger11.IsProbablePrime(certainty, true))
							{
								break;
							}
						}
					}
					if (bigInteger3.Gcd(bigInteger8.Multiply(bigInteger10)).Equals(BigInteger.One) && bigInteger9.Multiply(bigInteger11).BitLength >= strength)
					{
						break;
					}
				}
			}
			BigInteger bigInteger12 = bigInteger9.Multiply(bigInteger11);
			BigInteger bigInteger13 = bigInteger9.Subtract(BigInteger.One).Multiply(bigInteger11.Subtract(BigInteger.One));
			num2 = 0L;
			BigInteger bigInteger16;
			bool flag;
			do
			{
				IList list2 = Platform.CreateArrayList();
				for (int num3 = 0; num3 != list.Count; num3++)
				{
					BigInteger bigInteger14 = (BigInteger)list[num3];
					BigInteger bigInteger15 = bigInteger13.Divide(bigInteger14);
					do
					{
						num2 += 1L;
						bigInteger16 = NaccacheSternKeyPairGenerator.generatePrime(strength, certainty, random);
					}
					while (bigInteger16.ModPow(bigInteger15, bigInteger12).Equals(BigInteger.One));
					list2.Add(bigInteger16);
				}
				bigInteger16 = BigInteger.One;
				for (int k = 0; k < list.Count; k++)
				{
					BigInteger bigInteger17 = (BigInteger)list2[k];
					BigInteger bigInteger18 = (BigInteger)list[k];
					bigInteger16 = bigInteger16.Multiply(bigInteger17.ModPow(bigInteger3.Divide(bigInteger18), bigInteger12)).Mod(bigInteger12);
				}
				flag = false;
				for (int l = 0; l < list.Count; l++)
				{
					if (bigInteger16.ModPow(bigInteger13.Divide((BigInteger)list[l]), bigInteger12).Equals(BigInteger.One))
					{
						flag = true;
						break;
					}
				}
			}
			while (flag || bigInteger16.ModPow(bigInteger13.ShiftRight(2), bigInteger12).Equals(BigInteger.One) || bigInteger16.ModPow(bigInteger13.Divide(bigInteger8), bigInteger12).Equals(BigInteger.One) || bigInteger16.ModPow(bigInteger13.Divide(bigInteger10), bigInteger12).Equals(BigInteger.One) || bigInteger16.ModPow(bigInteger13.Divide(bigInteger4), bigInteger12).Equals(BigInteger.One) || bigInteger16.ModPow(bigInteger13.Divide(bigInteger5), bigInteger12).Equals(BigInteger.One));
			return new AsymmetricCipherKeyPair(new NaccacheSternKeyParameters(false, bigInteger16, bigInteger12, bigInteger3.BitLength), new NaccacheSternPrivateKeyParameters(bigInteger16, bigInteger12, bigInteger3.BitLength, list, bigInteger13));
		}

		// Token: 0x06001665 RID: 5733 RVA: 0x00080D1C File Offset: 0x0007FD1C
		private static BigInteger generatePrime(int bitLength, int certainty, SecureRandom rand)
		{
			return new BigInteger(bitLength, certainty, rand);
		}

		// Token: 0x06001666 RID: 5734 RVA: 0x00080D34 File Offset: 0x0007FD34
		private static IList permuteList(IList arr, SecureRandom rand)
		{
			IList list = Platform.CreateArrayList(arr.Count);
			foreach (object obj in arr)
			{
				int num = rand.Next(list.Count + 1);
				list.Insert(num, obj);
			}
			return list;
		}

		// Token: 0x06001667 RID: 5735 RVA: 0x00080DB0 File Offset: 0x0007FDB0
		private static IList findFirstPrimes(int count)
		{
			IList list = Platform.CreateArrayList(count);
			for (int num = 0; num != count; num++)
			{
				list.Add(BigInteger.ValueOf((long)NaccacheSternKeyPairGenerator.smallPrimes[num]));
			}
			return list;
		}

		// Token: 0x04000E42 RID: 3650
		private static readonly int[] smallPrimes = new int[]
		{
			3, 5, 7, 11, 13, 17, 19, 23, 29, 31,
			37, 41, 43, 47, 53, 59, 61, 67, 71, 73,
			79, 83, 89, 97, 101, 103, 107, 109, 113, 127,
			131, 137, 139, 149, 151, 157, 163, 167, 173, 179,
			181, 191, 193, 197, 199, 211, 223, 227, 229, 233,
			239, 241, 251, 257, 263, 269, 271, 277, 281, 283,
			293, 307, 311, 313, 317, 331, 337, 347, 349, 353,
			359, 367, 373, 379, 383, 389, 397, 401, 409, 419,
			421, 431, 433, 439, 443, 449, 457, 461, 463, 467,
			479, 487, 491, 499, 503, 509, 521, 523, 541, 547,
			557
		};

		// Token: 0x04000E43 RID: 3651
		private NaccacheSternKeyGenerationParameters param;
	}
}
