using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Generators
{
	/// generate suitable parameters for GOST3410.
	// Token: 0x0200008D RID: 141
	public class Gost3410ParametersGenerator
	{
		/// initialise the key generator.
		///
		/// @param size size of the key
		/// @param typeProcedure type procedure A,B = 1;  A',B' - else
		/// @param random random byte source.
		// Token: 0x06000464 RID: 1124 RVA: 0x00016E30 File Offset: 0x00015E30
		public void Init(int size, int typeProcedure, SecureRandom random)
		{
			this.size = size;
			this.typeproc = typeProcedure;
			this.init_random = random;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00016E48 File Offset: 0x00015E48
		private int procedure_A(int x0, int c, BigInteger[] pq, int size)
		{
			while (x0 < 0 || x0 > 65536)
			{
				x0 = this.init_random.NextInt() / 32768;
			}
			while (c < 0 || c > 65536 || c / 2 == 0)
			{
				c = this.init_random.NextInt() / 32768 + 1;
			}
			BigInteger bigInteger = BigInteger.ValueOf((long)c);
			BigInteger bigInteger2 = BigInteger.ValueOf(19381L);
			BigInteger[] array = new BigInteger[] { BigInteger.ValueOf((long)x0) };
			int[] array2 = new int[] { size };
			int num = 0;
			int num2 = 0;
			while (array2[num2] >= 17)
			{
				int[] array3 = new int[array2.Length + 1];
				Array.Copy(array2, 0, array3, 0, array2.Length);
				array2 = new int[array3.Length];
				Array.Copy(array3, 0, array2, 0, array3.Length);
				array2[num2 + 1] = array2[num2] / 2;
				num = num2 + 1;
				num2++;
			}
			BigInteger[] array4 = new BigInteger[num + 1];
			array4[num] = new BigInteger("8003", 16);
			int num3 = num - 1;
			for (int i = 0; i < num; i++)
			{
				int num4 = array2[num3] / 16;
				for (;;)
				{
					BigInteger[] array5 = new BigInteger[array.Length];
					Array.Copy(array, 0, array5, 0, array.Length);
					array = new BigInteger[num4 + 1];
					Array.Copy(array5, 0, array, 0, array5.Length);
					for (int j = 0; j < num4; j++)
					{
						array[j + 1] = array[j].Multiply(bigInteger2).Add(bigInteger).Mod(BigInteger.Two.Pow(16));
					}
					BigInteger bigInteger3 = BigInteger.Zero;
					for (int k = 0; k < num4; k++)
					{
						bigInteger3 = bigInteger3.Add(array[k].ShiftLeft(16 * k));
					}
					array[0] = array[num4];
					BigInteger bigInteger4 = BigInteger.One.ShiftLeft(array2[num3] - 1).Divide(array4[num3 + 1]).Add(bigInteger3.ShiftLeft(array2[num3] - 1).Divide(array4[num3 + 1].ShiftLeft(16 * num4)));
					if (bigInteger4.TestBit(0))
					{
						bigInteger4 = bigInteger4.Add(BigInteger.One);
					}
					for (;;)
					{
						BigInteger bigInteger5 = bigInteger4.Multiply(array4[num3 + 1]);
						if (bigInteger5.BitLength > array2[num3])
						{
							break;
						}
						array4[num3] = bigInteger5.Add(BigInteger.One);
						if (BigInteger.Two.ModPow(bigInteger5, array4[num3]).CompareTo(BigInteger.One) == 0 && BigInteger.Two.ModPow(bigInteger4, array4[num3]).CompareTo(BigInteger.One) != 0)
						{
							goto IL_027C;
						}
						bigInteger4 = bigInteger4.Add(BigInteger.Two);
					}
				}
				IL_027C:
				if (--num3 < 0)
				{
					pq[0] = array4[0];
					pq[1] = array4[1];
					return array[0].IntValue;
				}
			}
			return array[0].IntValue;
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0001710C File Offset: 0x0001610C
		private long procedure_Aa(long x0, long c, BigInteger[] pq, int size)
		{
			while (x0 < 0L || x0 > 4294967296L)
			{
				x0 = (long)(this.init_random.NextInt() * 2);
			}
			while (c < 0L || c > 4294967296L || c / 2L == 0L)
			{
				c = (long)(this.init_random.NextInt() * 2 + 1);
			}
			BigInteger bigInteger = BigInteger.ValueOf(c);
			BigInteger bigInteger2 = BigInteger.ValueOf(97781173L);
			BigInteger[] array = new BigInteger[] { BigInteger.ValueOf(x0) };
			int[] array2 = new int[] { size };
			int num = 0;
			int num2 = 0;
			while (array2[num2] >= 33)
			{
				int[] array3 = new int[array2.Length + 1];
				Array.Copy(array2, 0, array3, 0, array2.Length);
				array2 = new int[array3.Length];
				Array.Copy(array3, 0, array2, 0, array3.Length);
				array2[num2 + 1] = array2[num2] / 2;
				num = num2 + 1;
				num2++;
			}
			BigInteger[] array4 = new BigInteger[num + 1];
			array4[num] = new BigInteger("8000000B", 16);
			int num3 = num - 1;
			for (int i = 0; i < num; i++)
			{
				int num4 = array2[num3] / 32;
				for (;;)
				{
					BigInteger[] array5 = new BigInteger[array.Length];
					Array.Copy(array, 0, array5, 0, array.Length);
					array = new BigInteger[num4 + 1];
					Array.Copy(array5, 0, array, 0, array5.Length);
					for (int j = 0; j < num4; j++)
					{
						array[j + 1] = array[j].Multiply(bigInteger2).Add(bigInteger).Mod(BigInteger.Two.Pow(32));
					}
					BigInteger bigInteger3 = BigInteger.Zero;
					for (int k = 0; k < num4; k++)
					{
						bigInteger3 = bigInteger3.Add(array[k].ShiftLeft(32 * k));
					}
					array[0] = array[num4];
					BigInteger bigInteger4 = BigInteger.One.ShiftLeft(array2[num3] - 1).Divide(array4[num3 + 1]).Add(bigInteger3.ShiftLeft(array2[num3] - 1).Divide(array4[num3 + 1].ShiftLeft(32 * num4)));
					if (bigInteger4.TestBit(0))
					{
						bigInteger4 = bigInteger4.Add(BigInteger.One);
					}
					for (;;)
					{
						BigInteger bigInteger5 = bigInteger4.Multiply(array4[num3 + 1]);
						if (bigInteger5.BitLength > array2[num3])
						{
							break;
						}
						array4[num3] = bigInteger5.Add(BigInteger.One);
						if (BigInteger.Two.ModPow(bigInteger5, array4[num3]).CompareTo(BigInteger.One) == 0 && BigInteger.Two.ModPow(bigInteger4, array4[num3]).CompareTo(BigInteger.One) != 0)
						{
							goto IL_0281;
						}
						bigInteger4 = bigInteger4.Add(BigInteger.Two);
					}
				}
				IL_0281:
				if (--num3 < 0)
				{
					pq[0] = array4[0];
					pq[1] = array4[1];
					return array[0].LongValue;
				}
			}
			return array[0].LongValue;
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x000173D4 File Offset: 0x000163D4
		private void procedure_B(int x0, int c, BigInteger[] pq)
		{
			while (x0 < 0 || x0 > 65536)
			{
				x0 = this.init_random.NextInt() / 32768;
			}
			while (c < 0 || c > 65536 || c / 2 == 0)
			{
				c = this.init_random.NextInt() / 32768 + 1;
			}
			BigInteger[] array = new BigInteger[2];
			BigInteger bigInteger = BigInteger.ValueOf((long)c);
			BigInteger bigInteger2 = BigInteger.ValueOf(19381L);
			x0 = this.procedure_A(x0, c, array, 256);
			BigInteger bigInteger3 = array[0];
			x0 = this.procedure_A(x0, c, array, 512);
			BigInteger bigInteger4 = array[0];
			BigInteger[] array2 = new BigInteger[65];
			array2[0] = BigInteger.ValueOf((long)x0);
			BigInteger bigInteger5 = bigInteger3.Multiply(bigInteger4);
			BigInteger bigInteger9;
			for (;;)
			{
				for (int i = 0; i < 64; i++)
				{
					array2[i + 1] = array2[i].Multiply(bigInteger2).Add(bigInteger).Mod(BigInteger.Two.Pow(16));
				}
				BigInteger bigInteger6 = BigInteger.Zero;
				for (int j = 0; j < 64; j++)
				{
					bigInteger6 = bigInteger6.Add(array2[j].ShiftLeft(16 * j));
				}
				array2[0] = array2[64];
				BigInteger bigInteger7 = BigInteger.One.ShiftLeft(1023).Divide(bigInteger5).Add(bigInteger6.ShiftLeft(1023).Divide(bigInteger5.ShiftLeft(1024)));
				if (bigInteger7.TestBit(0))
				{
					bigInteger7 = bigInteger7.Add(BigInteger.One);
				}
				for (;;)
				{
					BigInteger bigInteger8 = bigInteger5.Multiply(bigInteger7);
					if (bigInteger8.BitLength > 1024)
					{
						break;
					}
					bigInteger9 = bigInteger8.Add(BigInteger.One);
					if (BigInteger.Two.ModPow(bigInteger8, bigInteger9).CompareTo(BigInteger.One) == 0 && BigInteger.Two.ModPow(bigInteger3.Multiply(bigInteger7), bigInteger9).CompareTo(BigInteger.One) != 0)
					{
						goto Block_11;
					}
					bigInteger7 = bigInteger7.Add(BigInteger.Two);
				}
			}
			Block_11:
			pq[0] = bigInteger9;
			pq[1] = bigInteger3;
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x000175D4 File Offset: 0x000165D4
		private void procedure_Bb(long x0, long c, BigInteger[] pq)
		{
			while (x0 < 0L || x0 > 4294967296L)
			{
				x0 = (long)(this.init_random.NextInt() * 2);
			}
			while (c < 0L || c > 4294967296L || c / 2L == 0L)
			{
				c = (long)(this.init_random.NextInt() * 2 + 1);
			}
			BigInteger[] array = new BigInteger[2];
			BigInteger bigInteger = BigInteger.ValueOf(c);
			BigInteger bigInteger2 = BigInteger.ValueOf(97781173L);
			x0 = this.procedure_Aa(x0, c, array, 256);
			BigInteger bigInteger3 = array[0];
			x0 = this.procedure_Aa(x0, c, array, 512);
			BigInteger bigInteger4 = array[0];
			BigInteger[] array2 = new BigInteger[33];
			array2[0] = BigInteger.ValueOf(x0);
			BigInteger bigInteger5 = bigInteger3.Multiply(bigInteger4);
			BigInteger bigInteger9;
			for (;;)
			{
				for (int i = 0; i < 32; i++)
				{
					array2[i + 1] = array2[i].Multiply(bigInteger2).Add(bigInteger).Mod(BigInteger.Two.Pow(32));
				}
				BigInteger bigInteger6 = BigInteger.Zero;
				for (int j = 0; j < 32; j++)
				{
					bigInteger6 = bigInteger6.Add(array2[j].ShiftLeft(32 * j));
				}
				array2[0] = array2[32];
				BigInteger bigInteger7 = BigInteger.One.ShiftLeft(1023).Divide(bigInteger5).Add(bigInteger6.ShiftLeft(1023).Divide(bigInteger5.ShiftLeft(1024)));
				if (bigInteger7.TestBit(0))
				{
					bigInteger7 = bigInteger7.Add(BigInteger.One);
				}
				for (;;)
				{
					BigInteger bigInteger8 = bigInteger5.Multiply(bigInteger7);
					if (bigInteger8.BitLength > 1024)
					{
						break;
					}
					bigInteger9 = bigInteger8.Add(BigInteger.One);
					if (BigInteger.Two.ModPow(bigInteger8, bigInteger9).CompareTo(BigInteger.One) == 0 && BigInteger.Two.ModPow(bigInteger3.Multiply(bigInteger7), bigInteger9).CompareTo(BigInteger.One) != 0)
					{
						goto Block_11;
					}
					bigInteger7 = bigInteger7.Add(BigInteger.Two);
				}
			}
			Block_11:
			pq[0] = bigInteger9;
			pq[1] = bigInteger3;
		}

		/// Procedure C
		/// procedure generates the a value from the given p,q,
		/// returning the a value.
		// Token: 0x06000469 RID: 1129 RVA: 0x000177D8 File Offset: 0x000167D8
		private BigInteger procedure_C(BigInteger p, BigInteger q)
		{
			BigInteger bigInteger = p.Subtract(BigInteger.One);
			BigInteger bigInteger2 = bigInteger.Divide(q);
			BigInteger bigInteger4;
			for (;;)
			{
				BigInteger bigInteger3 = new BigInteger(p.BitLength, this.init_random);
				if (bigInteger3.CompareTo(BigInteger.One) > 0 && bigInteger3.CompareTo(bigInteger) < 0)
				{
					bigInteger4 = bigInteger3.ModPow(bigInteger2, p);
					if (bigInteger4.CompareTo(BigInteger.One) != 0)
					{
						break;
					}
				}
			}
			return bigInteger4;
		}

		/// which generates the p , q and a values from the given parameters,
		/// returning the Gost3410Parameters object.
		// Token: 0x0600046A RID: 1130 RVA: 0x0001783C File Offset: 0x0001683C
		public Gost3410Parameters GenerateParameters()
		{
			BigInteger[] array = new BigInteger[2];
			BigInteger bigInteger;
			BigInteger bigInteger2;
			BigInteger bigInteger3;
			if (this.typeproc == 1)
			{
				int num = this.init_random.NextInt();
				int num2 = this.init_random.NextInt();
				int num3 = this.size;
				if (num3 != 512)
				{
					if (num3 != 1024)
					{
						throw new ArgumentException("Ooops! key size 512 or 1024 bit.");
					}
					this.procedure_B(num, num2, array);
				}
				else
				{
					this.procedure_A(num, num2, array, 512);
				}
				bigInteger = array[0];
				bigInteger2 = array[1];
				bigInteger3 = this.procedure_C(bigInteger, bigInteger2);
				return new Gost3410Parameters(bigInteger, bigInteger2, bigInteger3, new Gost3410ValidationParameters(num, num2));
			}
			long num4 = this.init_random.NextLong();
			long num5 = this.init_random.NextLong();
			int num6 = this.size;
			if (num6 != 512)
			{
				if (num6 != 1024)
				{
					throw new InvalidOperationException("Ooops! key size 512 or 1024 bit.");
				}
				this.procedure_Bb(num4, num5, array);
			}
			else
			{
				this.procedure_Aa(num4, num5, array, 512);
			}
			bigInteger = array[0];
			bigInteger2 = array[1];
			bigInteger3 = this.procedure_C(bigInteger, bigInteger2);
			return new Gost3410Parameters(bigInteger, bigInteger2, bigInteger3, new Gost3410ValidationParameters(num4, num5));
		}

		// Token: 0x0400022F RID: 559
		private int size;

		// Token: 0x04000230 RID: 560
		private int typeproc;

		// Token: 0x04000231 RID: 561
		private SecureRandom init_random;
	}
}
