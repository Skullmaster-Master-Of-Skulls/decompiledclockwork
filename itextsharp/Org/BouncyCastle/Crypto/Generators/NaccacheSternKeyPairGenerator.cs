using System;
using System.Collections;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Generators
{
	/// Key generation parameters for NaccacheStern cipher. For details on this cipher, please see
	///
	/// http://www.gemplus.com/smart/rd/publications/pdf/NS98pkcs.pdf
	// Token: 0x02000616 RID: 1558
	public class NaccacheSternKeyPairGenerator : IAsymmetricCipherKeyPairGenerator
	{
		// Token: 0x06003502 RID: 13570 RVA: 0x00148E18 File Offset: 0x00147E18
		public void Init(KeyGenerationParameters parameters)
		{
			this.param = (NaccacheSternKeyGenerationParameters)parameters;
		}

		// Token: 0x06003503 RID: 13571 RVA: 0x00148E28 File Offset: 0x00147E28
		public AsymmetricCipherKeyPair GenerateKeyPair()
		{
			int strength = this.param.Strength;
			SecureRandom random = this.param.Random;
			int certainty = this.param.Certainty;
			bool isDebug = this.param.IsDebug;
			if (isDebug)
			{
				Console.WriteLine("Fetching first " + this.param.CountSmallPrimes + " primes.");
			}
			ArrayList arrayList = NaccacheSternKeyPairGenerator.findFirstPrimes(this.param.CountSmallPrimes);
			arrayList = NaccacheSternKeyPairGenerator.permuteList(arrayList, random);
			BigInteger bigInteger = BigInteger.One;
			BigInteger bigInteger2 = BigInteger.One;
			for (int i = 0; i < arrayList.Count / 2; i++)
			{
				bigInteger = bigInteger.Multiply((BigInteger)arrayList[i]);
			}
			for (int j = arrayList.Count / 2; j < arrayList.Count; j++)
			{
				bigInteger2 = bigInteger2.Multiply((BigInteger)arrayList[j]);
			}
			BigInteger bigInteger3 = bigInteger.Multiply(bigInteger2);
			int num = strength - bigInteger3.BitLength - 48;
			BigInteger bigInteger4 = NaccacheSternKeyPairGenerator.generatePrime(num / 2 + 1, certainty, random);
			BigInteger bigInteger5 = NaccacheSternKeyPairGenerator.generatePrime(num / 2 + 1, certainty, random);
			long num2 = 0L;
			if (isDebug)
			{
				Console.WriteLine("generating p and q");
			}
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
				if (bigInteger9.IsProbablePrime(certainty))
				{
					for (;;)
					{
						bigInteger10 = NaccacheSternKeyPairGenerator.generatePrime(24, certainty, random);
						if (!bigInteger8.Equals(bigInteger10))
						{
							bigInteger11 = bigInteger10.Multiply(bigInteger7).Add(BigInteger.One);
							if (bigInteger11.IsProbablePrime(certainty))
							{
								break;
							}
						}
					}
					if (!bigInteger3.Gcd(bigInteger8.Multiply(bigInteger10)).Equals(BigInteger.One))
					{
						Console.WriteLine(string.Concat(new object[] { "sigma.gcd(_p.mult(_q)) != 1!\n _p: ", bigInteger8, "\n _q: ", bigInteger10 }));
					}
					else
					{
						if (bigInteger9.Multiply(bigInteger11).BitLength >= strength)
						{
							break;
						}
						if (isDebug)
						{
							Console.WriteLine(string.Concat(new object[]
							{
								"key size too small. Should be ",
								strength,
								" but is actually ",
								bigInteger9.Multiply(bigInteger11).BitLength
							}));
						}
					}
				}
			}
			if (isDebug)
			{
				Console.WriteLine("needed " + num2 + " tries to generate p and q.");
			}
			BigInteger bigInteger12 = bigInteger9.Multiply(bigInteger11);
			BigInteger bigInteger13 = bigInteger9.Subtract(BigInteger.One).Multiply(bigInteger11.Subtract(BigInteger.One));
			num2 = 0L;
			if (isDebug)
			{
				Console.WriteLine("generating g");
			}
			BigInteger bigInteger16;
			for (;;)
			{
				ArrayList arrayList2 = new ArrayList();
				for (int num3 = 0; num3 != arrayList.Count; num3++)
				{
					BigInteger bigInteger14 = (BigInteger)arrayList[num3];
					BigInteger bigInteger15 = bigInteger13.Divide(bigInteger14);
					do
					{
						num2 += 1L;
						bigInteger16 = NaccacheSternKeyPairGenerator.generatePrime(strength, certainty, random);
					}
					while (bigInteger16.ModPow(bigInteger15, bigInteger12).Equals(BigInteger.One));
					arrayList2.Add(bigInteger16);
				}
				bigInteger16 = BigInteger.One;
				for (int k = 0; k < arrayList.Count; k++)
				{
					BigInteger bigInteger17 = (BigInteger)arrayList2[k];
					BigInteger bigInteger18 = (BigInteger)arrayList[k];
					bigInteger16 = bigInteger16.Multiply(bigInteger17.ModPow(bigInteger3.Divide(bigInteger18), bigInteger12)).Mod(bigInteger12);
				}
				bool flag = false;
				for (int l = 0; l < arrayList.Count; l++)
				{
					if (bigInteger16.ModPow(bigInteger13.Divide((BigInteger)arrayList[l]), bigInteger12).Equals(BigInteger.One))
					{
						if (isDebug)
						{
							Console.WriteLine(string.Concat(new object[]
							{
								"g has order phi(n)/",
								arrayList[l],
								"\n g: ",
								bigInteger16
							}));
						}
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					if (bigInteger16.ModPow(bigInteger13.ShiftRight(2), bigInteger12).Equals(BigInteger.One))
					{
						if (isDebug)
						{
							Console.WriteLine("g has order phi(n)/4\n g:" + bigInteger16);
						}
					}
					else if (bigInteger16.ModPow(bigInteger13.Divide(bigInteger8), bigInteger12).Equals(BigInteger.One))
					{
						if (isDebug)
						{
							Console.WriteLine("g has order phi(n)/p'\n g: " + bigInteger16);
						}
					}
					else if (bigInteger16.ModPow(bigInteger13.Divide(bigInteger10), bigInteger12).Equals(BigInteger.One))
					{
						if (isDebug)
						{
							Console.WriteLine("g has order phi(n)/q'\n g: " + bigInteger16);
						}
					}
					else if (bigInteger16.ModPow(bigInteger13.Divide(bigInteger4), bigInteger12).Equals(BigInteger.One))
					{
						if (isDebug)
						{
							Console.WriteLine("g has order phi(n)/a\n g: " + bigInteger16);
						}
					}
					else
					{
						if (!bigInteger16.ModPow(bigInteger13.Divide(bigInteger5), bigInteger12).Equals(BigInteger.One))
						{
							break;
						}
						if (isDebug)
						{
							Console.WriteLine("g has order phi(n)/b\n g: " + bigInteger16);
						}
					}
				}
			}
			if (isDebug)
			{
				Console.WriteLine("needed " + num2 + " tries to generate g");
				Console.WriteLine();
				Console.WriteLine("found new NaccacheStern cipher variables:");
				Console.WriteLine("smallPrimes: " + Arrays.ToString(arrayList.ToArray()));
				Console.WriteLine(string.Concat(new object[] { "sigma:...... ", bigInteger3, " (", bigInteger3.BitLength, " bits)" }));
				Console.WriteLine("a:.......... " + bigInteger4);
				Console.WriteLine("b:.......... " + bigInteger5);
				Console.WriteLine("p':......... " + bigInteger8);
				Console.WriteLine("q':......... " + bigInteger10);
				Console.WriteLine("p:.......... " + bigInteger9);
				Console.WriteLine("q:.......... " + bigInteger11);
				Console.WriteLine("n:.......... " + bigInteger12);
				Console.WriteLine("phi(n):..... " + bigInteger13);
				Console.WriteLine("g:.......... " + bigInteger16);
				Console.WriteLine();
			}
			return new AsymmetricCipherKeyPair(new NaccacheSternKeyParameters(false, bigInteger16, bigInteger12, bigInteger3.BitLength), new NaccacheSternPrivateKeyParameters(bigInteger16, bigInteger12, bigInteger3.BitLength, arrayList, bigInteger13));
		}

		// Token: 0x06003504 RID: 13572 RVA: 0x001494C6 File Offset: 0x001484C6
		private static BigInteger generatePrime(int bitLength, int certainty, SecureRandom rand)
		{
			return new BigInteger(bitLength, certainty, rand);
		}

		/// Generates a permuted ArrayList from the original one. The original List
		/// is not modified
		///
		/// @param arr
		///            the ArrayList to be permuted
		/// @param rand
		///            the source of Randomness for permutation
		/// @return a new ArrayList with the permuted elements.
		// Token: 0x06003505 RID: 13573 RVA: 0x001494D0 File Offset: 0x001484D0
		private static ArrayList permuteList(ArrayList arr, SecureRandom rand)
		{
			ArrayList arrayList = new ArrayList(arr.Count);
			foreach (object obj in arr)
			{
				int num = rand.Next(arrayList.Count + 1);
				arrayList.Insert(num, obj);
			}
			return arrayList;
		}

		/// Finds the first 'count' primes starting with 3
		///
		/// @param count
		///            the number of primes to find
		/// @return a vector containing the found primes as Integer
		// Token: 0x06003506 RID: 13574 RVA: 0x00149540 File Offset: 0x00148540
		private static ArrayList findFirstPrimes(int count)
		{
			ArrayList arrayList = new ArrayList(count);
			for (int num = 0; num != count; num++)
			{
				arrayList.Add(BigInteger.ValueOf((long)NaccacheSternKeyPairGenerator.smallPrimes[num]));
			}
			return arrayList;
		}

		// Token: 0x0400237A RID: 9082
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

		// Token: 0x0400237B RID: 9083
		private NaccacheSternKeyGenerationParameters param;
	}
}
