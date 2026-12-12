using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math
{
	// Token: 0x0200056B RID: 1387
	public abstract class Primes
	{
		// Token: 0x06002B76 RID: 11126 RVA: 0x000E4F98 File Offset: 0x000E3F98
		public static Primes.STOutput GenerateSTRandomPrime(IDigest hash, int length, byte[] inputSeed)
		{
			if (hash == null)
			{
				throw new ArgumentNullException("hash");
			}
			if (length < 2)
			{
				throw new ArgumentException("must be >= 2", "length");
			}
			if (inputSeed == null)
			{
				throw new ArgumentNullException("inputSeed");
			}
			if (inputSeed.Length == 0)
			{
				throw new ArgumentException("cannot be empty", "inputSeed");
			}
			return Primes.ImplSTRandomPrime(hash, length, Arrays.Clone(inputSeed));
		}

		// Token: 0x06002B77 RID: 11127 RVA: 0x000E4FF8 File Offset: 0x000E3FF8
		public static Primes.MROutput EnhancedMRProbablePrimeTest(BigInteger candidate, SecureRandom random, int iterations)
		{
			Primes.CheckCandidate(candidate, "candidate");
			if (random == null)
			{
				throw new ArgumentNullException("random");
			}
			if (iterations < 1)
			{
				throw new ArgumentException("must be > 0", "iterations");
			}
			if (candidate.BitLength == 2)
			{
				return Primes.MROutput.ProbablyPrime();
			}
			if (!candidate.TestBit(0))
			{
				return Primes.MROutput.ProvablyCompositeWithFactor(Primes.Two);
			}
			BigInteger bigInteger = candidate.Subtract(Primes.One);
			BigInteger bigInteger2 = candidate.Subtract(Primes.Two);
			int lowestSetBit = bigInteger.GetLowestSetBit();
			BigInteger bigInteger3 = bigInteger.ShiftRight(lowestSetBit);
			for (int i = 0; i < iterations; i++)
			{
				BigInteger bigInteger4 = BigIntegers.CreateRandomInRange(Primes.Two, bigInteger2, random);
				BigInteger bigInteger5 = bigInteger4.Gcd(candidate);
				if (bigInteger5.CompareTo(Primes.One) > 0)
				{
					return Primes.MROutput.ProvablyCompositeWithFactor(bigInteger5);
				}
				BigInteger bigInteger6 = bigInteger4.ModPow(bigInteger3, candidate);
				if (!bigInteger6.Equals(Primes.One) && !bigInteger6.Equals(bigInteger))
				{
					bool flag = false;
					BigInteger bigInteger7 = bigInteger6;
					for (int j = 1; j < lowestSetBit; j++)
					{
						bigInteger6 = bigInteger6.ModPow(Primes.Two, candidate);
						if (bigInteger6.Equals(bigInteger))
						{
							flag = true;
							break;
						}
						if (bigInteger6.Equals(Primes.One))
						{
							break;
						}
						bigInteger7 = bigInteger6;
					}
					if (!flag)
					{
						if (!bigInteger6.Equals(Primes.One))
						{
							bigInteger7 = bigInteger6;
							bigInteger6 = bigInteger6.ModPow(Primes.Two, candidate);
							if (!bigInteger6.Equals(Primes.One))
							{
								bigInteger7 = bigInteger6;
							}
						}
						bigInteger5 = bigInteger7.Subtract(Primes.One).Gcd(candidate);
						if (bigInteger5.CompareTo(Primes.One) > 0)
						{
							return Primes.MROutput.ProvablyCompositeWithFactor(bigInteger5);
						}
						return Primes.MROutput.ProvablyCompositeNotPrimePower();
					}
				}
			}
			return Primes.MROutput.ProbablyPrime();
		}

		// Token: 0x06002B78 RID: 11128 RVA: 0x000E51A4 File Offset: 0x000E41A4
		public static bool HasAnySmallFactors(BigInteger candidate)
		{
			Primes.CheckCandidate(candidate, "candidate");
			return Primes.ImplHasAnySmallFactors(candidate);
		}

		// Token: 0x06002B79 RID: 11129 RVA: 0x000E51C4 File Offset: 0x000E41C4
		public static bool IsMRProbablePrime(BigInteger candidate, SecureRandom random, int iterations)
		{
			Primes.CheckCandidate(candidate, "candidate");
			if (random == null)
			{
				throw new ArgumentException("cannot be null", "random");
			}
			if (iterations < 1)
			{
				throw new ArgumentException("must be > 0", "iterations");
			}
			if (candidate.BitLength == 2)
			{
				return true;
			}
			if (!candidate.TestBit(0))
			{
				return false;
			}
			BigInteger bigInteger = candidate.Subtract(Primes.One);
			BigInteger bigInteger2 = candidate.Subtract(Primes.Two);
			int lowestSetBit = bigInteger.GetLowestSetBit();
			BigInteger bigInteger3 = bigInteger.ShiftRight(lowestSetBit);
			for (int i = 0; i < iterations; i++)
			{
				BigInteger bigInteger4 = BigIntegers.CreateRandomInRange(Primes.Two, bigInteger2, random);
				if (!Primes.ImplMRProbablePrimeToBase(candidate, bigInteger, bigInteger3, lowestSetBit, bigInteger4))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002B7A RID: 11130 RVA: 0x000E5274 File Offset: 0x000E4274
		public static bool IsMRProbablePrimeToBase(BigInteger candidate, BigInteger baseValue)
		{
			Primes.CheckCandidate(candidate, "candidate");
			Primes.CheckCandidate(baseValue, "baseValue");
			if (baseValue.CompareTo(candidate.Subtract(Primes.One)) >= 0)
			{
				throw new ArgumentException("must be < ('candidate' - 1)", "baseValue");
			}
			if (candidate.BitLength == 2)
			{
				return true;
			}
			BigInteger bigInteger = candidate.Subtract(Primes.One);
			int lowestSetBit = bigInteger.GetLowestSetBit();
			BigInteger bigInteger2 = bigInteger.ShiftRight(lowestSetBit);
			return Primes.ImplMRProbablePrimeToBase(candidate, bigInteger, bigInteger2, lowestSetBit, baseValue);
		}

		// Token: 0x06002B7B RID: 11131 RVA: 0x000E52F0 File Offset: 0x000E42F0
		private static void CheckCandidate(BigInteger n, string name)
		{
			if (n == null || n.SignValue < 1 || n.BitLength < 2)
			{
				throw new ArgumentException("must be non-null and >= 2", name);
			}
		}

		// Token: 0x06002B7C RID: 11132 RVA: 0x000E5320 File Offset: 0x000E4320
		private static bool ImplHasAnySmallFactors(BigInteger x)
		{
			int num = 223092870;
			int num2 = x.Mod(BigInteger.ValueOf((long)num)).IntValue;
			if (num2 % 2 == 0 || num2 % 3 == 0 || num2 % 5 == 0 || num2 % 7 == 0 || num2 % 11 == 0 || num2 % 13 == 0 || num2 % 17 == 0 || num2 % 19 == 0 || num2 % 23 == 0)
			{
				return true;
			}
			num = 58642669;
			num2 = x.Mod(BigInteger.ValueOf((long)num)).IntValue;
			if (num2 % 29 == 0 || num2 % 31 == 0 || num2 % 37 == 0 || num2 % 41 == 0 || num2 % 43 == 0)
			{
				return true;
			}
			num = 600662303;
			num2 = x.Mod(BigInteger.ValueOf((long)num)).IntValue;
			if (num2 % 47 == 0 || num2 % 53 == 0 || num2 % 59 == 0 || num2 % 61 == 0 || num2 % 67 == 0)
			{
				return true;
			}
			num = 33984931;
			num2 = x.Mod(BigInteger.ValueOf((long)num)).IntValue;
			if (num2 % 71 == 0 || num2 % 73 == 0 || num2 % 79 == 0 || num2 % 83 == 0)
			{
				return true;
			}
			num = 89809099;
			num2 = x.Mod(BigInteger.ValueOf((long)num)).IntValue;
			if (num2 % 89 == 0 || num2 % 97 == 0 || num2 % 101 == 0 || num2 % 103 == 0)
			{
				return true;
			}
			num = 167375713;
			num2 = x.Mod(BigInteger.ValueOf((long)num)).IntValue;
			if (num2 % 107 == 0 || num2 % 109 == 0 || num2 % 113 == 0 || num2 % 127 == 0)
			{
				return true;
			}
			num = 371700317;
			num2 = x.Mod(BigInteger.ValueOf((long)num)).IntValue;
			if (num2 % 131 == 0 || num2 % 137 == 0 || num2 % 139 == 0 || num2 % 149 == 0)
			{
				return true;
			}
			num = 645328247;
			num2 = x.Mod(BigInteger.ValueOf((long)num)).IntValue;
			if (num2 % 151 == 0 || num2 % 157 == 0 || num2 % 163 == 0 || num2 % 167 == 0)
			{
				return true;
			}
			num = 1070560157;
			num2 = x.Mod(BigInteger.ValueOf((long)num)).IntValue;
			if (num2 % 173 == 0 || num2 % 179 == 0 || num2 % 181 == 0 || num2 % 191 == 0)
			{
				return true;
			}
			num = 1596463769;
			num2 = x.Mod(BigInteger.ValueOf((long)num)).IntValue;
			return num2 % 193 == 0 || num2 % 197 == 0 || num2 % 199 == 0 || num2 % 211 == 0;
		}

		// Token: 0x06002B7D RID: 11133 RVA: 0x000E5584 File Offset: 0x000E4584
		private static bool ImplMRProbablePrimeToBase(BigInteger w, BigInteger wSubOne, BigInteger m, int a, BigInteger b)
		{
			BigInteger bigInteger = b.ModPow(m, w);
			if (bigInteger.Equals(Primes.One) || bigInteger.Equals(wSubOne))
			{
				return true;
			}
			bool flag = false;
			for (int i = 1; i < a; i++)
			{
				bigInteger = bigInteger.ModPow(Primes.Two, w);
				if (bigInteger.Equals(wSubOne))
				{
					flag = true;
					break;
				}
				if (bigInteger.Equals(Primes.One))
				{
					return false;
				}
			}
			return flag;
		}

		// Token: 0x06002B7E RID: 11134 RVA: 0x000E55EC File Offset: 0x000E45EC
		private static Primes.STOutput ImplSTRandomPrime(IDigest d, int length, byte[] primeSeed)
		{
			int digestSize = d.GetDigestSize();
			if (length < 33)
			{
				int num = 0;
				byte[] array = new byte[digestSize];
				byte[] array2 = new byte[digestSize];
				uint num2;
				for (;;)
				{
					Primes.Hash(d, primeSeed, array, 0);
					Primes.Inc(primeSeed, 1);
					Primes.Hash(d, primeSeed, array2, 0);
					Primes.Inc(primeSeed, 1);
					num2 = Primes.Extract32(array) ^ Primes.Extract32(array2);
					num2 &= uint.MaxValue >> 32 - length;
					num2 |= (1U << length - 1) | 1U;
					num++;
					if (Primes.IsPrime32(num2))
					{
						break;
					}
					if (num > 4 * length)
					{
						goto Block_3;
					}
				}
				return new Primes.STOutput(BigInteger.ValueOf((long)((ulong)num2)), primeSeed, num);
				Block_3:
				throw new InvalidOperationException("Too many iterations in Shawe-Taylor Random_Prime Routine");
			}
			Primes.STOutput stoutput = Primes.ImplSTRandomPrime(d, (length + 3) / 2, primeSeed);
			BigInteger prime = stoutput.Prime;
			primeSeed = stoutput.PrimeSeed;
			int num3 = stoutput.PrimeGenCounter;
			int num4 = 8 * digestSize;
			int num5 = (length - 1) / num4;
			int num6 = num3;
			BigInteger bigInteger = Primes.HashGen(d, primeSeed, num5 + 1);
			bigInteger = bigInteger.Mod(Primes.One.ShiftLeft(length - 1)).SetBit(length - 1);
			BigInteger bigInteger2 = prime.ShiftLeft(1);
			BigInteger bigInteger3 = bigInteger.Subtract(Primes.One).Divide(bigInteger2).Add(Primes.One)
				.ShiftLeft(1);
			int num7 = 0;
			BigInteger bigInteger4 = bigInteger3.Multiply(prime).Add(Primes.One);
			for (;;)
			{
				if (bigInteger4.BitLength > length)
				{
					bigInteger3 = Primes.One.ShiftLeft(length - 1).Subtract(Primes.One).Divide(bigInteger2)
						.Add(Primes.One)
						.ShiftLeft(1);
					bigInteger4 = bigInteger3.Multiply(prime).Add(Primes.One);
				}
				num3++;
				if (!Primes.ImplHasAnySmallFactors(bigInteger4))
				{
					BigInteger bigInteger5 = Primes.HashGen(d, primeSeed, num5 + 1);
					bigInteger5 = bigInteger5.Mod(bigInteger4.Subtract(Primes.Three)).Add(Primes.Two);
					bigInteger3 = bigInteger3.Add(BigInteger.ValueOf((long)num7));
					num7 = 0;
					BigInteger bigInteger6 = bigInteger5.ModPow(bigInteger3, bigInteger4);
					if (bigInteger4.Gcd(bigInteger6.Subtract(Primes.One)).Equals(Primes.One) && bigInteger6.ModPow(prime, bigInteger4).Equals(Primes.One))
					{
						break;
					}
				}
				else
				{
					Primes.Inc(primeSeed, num5 + 1);
				}
				if (num3 >= 4 * length + num6)
				{
					goto Block_8;
				}
				num7 += 2;
				bigInteger4 = bigInteger4.Add(bigInteger2);
			}
			return new Primes.STOutput(bigInteger4, primeSeed, num3);
			Block_8:
			throw new InvalidOperationException("Too many iterations in Shawe-Taylor Random_Prime Routine");
		}

		// Token: 0x06002B7F RID: 11135 RVA: 0x000E5864 File Offset: 0x000E4864
		private static uint Extract32(byte[] bs)
		{
			uint num = 0U;
			int num2 = Math.Min(4, bs.Length);
			for (int i = 0; i < num2; i++)
			{
				uint num3 = (uint)bs[bs.Length - (i + 1)];
				num |= num3 << 8 * i;
			}
			return num;
		}

		// Token: 0x06002B80 RID: 11136 RVA: 0x000E58A0 File Offset: 0x000E48A0
		private static void Hash(IDigest d, byte[] input, byte[] output, int outPos)
		{
			d.BlockUpdate(input, 0, input.Length);
			d.DoFinal(output, outPos);
		}

		// Token: 0x06002B81 RID: 11137 RVA: 0x000E58C4 File Offset: 0x000E48C4
		private static BigInteger HashGen(IDigest d, byte[] seed, int count)
		{
			int digestSize = d.GetDigestSize();
			int num = count * digestSize;
			byte[] array = new byte[num];
			for (int i = 0; i < count; i++)
			{
				num -= digestSize;
				Primes.Hash(d, seed, array, num);
				Primes.Inc(seed, 1);
			}
			return new BigInteger(1, array);
		}

		// Token: 0x06002B82 RID: 11138 RVA: 0x000E590C File Offset: 0x000E490C
		private static void Inc(byte[] seed, int c)
		{
			int num = seed.Length;
			while (c > 0 && --num >= 0)
			{
				c += (int)seed[num];
				seed[num] = (byte)c;
				c >>= 8;
			}
		}

		// Token: 0x06002B83 RID: 11139 RVA: 0x000E5960 File Offset: 0x000E4960
		private static bool IsPrime32(uint x)
		{
			if (x <= 5U)
			{
				return x == 2U || x == 3U || x == 5U;
			}
			if ((x & 1U) == 0U || x % 3U == 0U || x % 5U == 0U)
			{
				return false;
			}
			uint[] array = new uint[] { 1U, 7U, 11U, 13U, 17U, 19U, 23U, 29U };
			uint num = 0U;
			int num2 = 1;
			for (;;)
			{
				if (num2 >= array.Length)
				{
					num += 30U;
					if (num >> 16 != 0U || num * num >= x)
					{
						return true;
					}
					num2 = 0;
				}
				else
				{
					uint num3 = num + array[num2];
					if (x % num3 == 0U)
					{
						break;
					}
					num2++;
				}
			}
			return x < 30U;
		}

		// Token: 0x040015F1 RID: 5617
		public static readonly int SmallFactorLimit = 211;

		// Token: 0x040015F2 RID: 5618
		private static readonly BigInteger One = BigInteger.One;

		// Token: 0x040015F3 RID: 5619
		private static readonly BigInteger Two = BigInteger.Two;

		// Token: 0x040015F4 RID: 5620
		private static readonly BigInteger Three = BigInteger.Three;

		// Token: 0x0200056C RID: 1388
		public class MROutput
		{
			// Token: 0x06002B86 RID: 11142 RVA: 0x000E5A28 File Offset: 0x000E4A28
			internal static Primes.MROutput ProbablyPrime()
			{
				return new Primes.MROutput(false, null);
			}

			// Token: 0x06002B87 RID: 11143 RVA: 0x000E5A3C File Offset: 0x000E4A3C
			internal static Primes.MROutput ProvablyCompositeWithFactor(BigInteger factor)
			{
				return new Primes.MROutput(true, factor);
			}

			// Token: 0x06002B88 RID: 11144 RVA: 0x000E5A50 File Offset: 0x000E4A50
			internal static Primes.MROutput ProvablyCompositeNotPrimePower()
			{
				return new Primes.MROutput(true, null);
			}

			// Token: 0x06002B89 RID: 11145 RVA: 0x000E5A64 File Offset: 0x000E4A64
			private MROutput(bool provablyComposite, BigInteger factor)
			{
				this.mProvablyComposite = provablyComposite;
				this.mFactor = factor;
			}

			// Token: 0x1700074C RID: 1868
			// (get) Token: 0x06002B8A RID: 11146 RVA: 0x000E5A88 File Offset: 0x000E4A88
			public BigInteger Factor
			{
				get
				{
					return this.mFactor;
				}
			}

			// Token: 0x1700074D RID: 1869
			// (get) Token: 0x06002B8B RID: 11147 RVA: 0x000E5A9C File Offset: 0x000E4A9C
			public bool IsProvablyComposite
			{
				get
				{
					return this.mProvablyComposite;
				}
			}

			// Token: 0x1700074E RID: 1870
			// (get) Token: 0x06002B8C RID: 11148 RVA: 0x000E5AB0 File Offset: 0x000E4AB0
			public bool IsNotPrimePower
			{
				get
				{
					return this.mProvablyComposite && this.mFactor == null;
				}
			}

			// Token: 0x040015F5 RID: 5621
			private readonly bool mProvablyComposite;

			// Token: 0x040015F6 RID: 5622
			private readonly BigInteger mFactor;
		}

		// Token: 0x0200056D RID: 1389
		public class STOutput
		{
			// Token: 0x06002B8D RID: 11149 RVA: 0x000E5AD0 File Offset: 0x000E4AD0
			internal STOutput(BigInteger prime, byte[] primeSeed, int primeGenCounter)
			{
				this.mPrime = prime;
				this.mPrimeSeed = primeSeed;
				this.mPrimeGenCounter = primeGenCounter;
			}

			// Token: 0x1700074F RID: 1871
			// (get) Token: 0x06002B8E RID: 11150 RVA: 0x000E5AF8 File Offset: 0x000E4AF8
			public BigInteger Prime
			{
				get
				{
					return this.mPrime;
				}
			}

			// Token: 0x17000750 RID: 1872
			// (get) Token: 0x06002B8F RID: 11151 RVA: 0x000E5B0C File Offset: 0x000E4B0C
			public byte[] PrimeSeed
			{
				get
				{
					return this.mPrimeSeed;
				}
			}

			// Token: 0x17000751 RID: 1873
			// (get) Token: 0x06002B90 RID: 11152 RVA: 0x000E5B20 File Offset: 0x000E4B20
			public int PrimeGenCounter
			{
				get
				{
					return this.mPrimeGenCounter;
				}
			}

			// Token: 0x040015F7 RID: 5623
			private readonly BigInteger mPrime;

			// Token: 0x040015F8 RID: 5624
			private readonly byte[] mPrimeSeed;

			// Token: 0x040015F9 RID: 5625
			private readonly int mPrimeGenCounter;
		}
	}
}
