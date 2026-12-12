using System;
using Org.BouncyCastle.Math.Raw;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004D3 RID: 1235
	internal class SecP160R1Field
	{
		// Token: 0x0600226F RID: 8815 RVA: 0x000B177C File Offset: 0x000B077C
		public static void Add(uint[] x, uint[] y, uint[] z)
		{
			if (Nat160.Add(x, y, z) != 0U || (z[4] == 4294967295U && Nat160.Gte(z, SecP160R1Field.P)))
			{
				Nat.AddWordTo(5, 2147483649U, z);
			}
		}

		// Token: 0x06002270 RID: 8816 RVA: 0x000B17B8 File Offset: 0x000B07B8
		public static void AddExt(uint[] xx, uint[] yy, uint[] zz)
		{
			if ((Nat.Add(10, xx, yy, zz) != 0U || (zz[9] == 4294967295U && Nat.Gte(10, zz, SecP160R1Field.PExt))) && Nat.AddTo(SecP160R1Field.PExtInv.Length, SecP160R1Field.PExtInv, zz) != 0U)
			{
				Nat.IncAt(10, zz, SecP160R1Field.PExtInv.Length);
			}
		}

		// Token: 0x06002271 RID: 8817 RVA: 0x000B1810 File Offset: 0x000B0810
		public static void AddOne(uint[] x, uint[] z)
		{
			if (Nat.Inc(5, x, z) != 0U || (z[4] == 4294967295U && Nat160.Gte(z, SecP160R1Field.P)))
			{
				Nat.AddWordTo(5, 2147483649U, z);
			}
		}

		// Token: 0x06002272 RID: 8818 RVA: 0x000B184C File Offset: 0x000B084C
		public static uint[] FromBigInteger(BigInteger x)
		{
			uint[] array = Nat160.FromBigInteger(x);
			if (array[4] == 4294967295U && Nat160.Gte(array, SecP160R1Field.P))
			{
				Nat160.SubFrom(SecP160R1Field.P, array);
			}
			return array;
		}

		// Token: 0x06002273 RID: 8819 RVA: 0x000B1880 File Offset: 0x000B0880
		public static void Half(uint[] x, uint[] z)
		{
			if ((x[0] & 1U) == 0U)
			{
				Nat.ShiftDownBit(5, x, 0U, z);
				return;
			}
			uint num = Nat160.Add(x, SecP160R1Field.P, z);
			Nat.ShiftDownBit(5, z, num);
		}

		// Token: 0x06002274 RID: 8820 RVA: 0x000B18B8 File Offset: 0x000B08B8
		public static void Multiply(uint[] x, uint[] y, uint[] z)
		{
			uint[] array = Nat160.CreateExt();
			Nat160.Mul(x, y, array);
			SecP160R1Field.Reduce(array, z);
		}

		// Token: 0x06002275 RID: 8821 RVA: 0x000B18DC File Offset: 0x000B08DC
		public static void MultiplyAddToExt(uint[] x, uint[] y, uint[] zz)
		{
			if ((Nat160.MulAddTo(x, y, zz) != 0U || (zz[9] == 4294967295U && Nat.Gte(10, zz, SecP160R1Field.PExt))) && Nat.AddTo(SecP160R1Field.PExtInv.Length, SecP160R1Field.PExtInv, zz) != 0U)
			{
				Nat.IncAt(10, zz, SecP160R1Field.PExtInv.Length);
			}
		}

		// Token: 0x06002276 RID: 8822 RVA: 0x000B1930 File Offset: 0x000B0930
		public static void Negate(uint[] x, uint[] z)
		{
			if (Nat160.IsZero(x))
			{
				Nat160.Zero(z);
				return;
			}
			Nat160.Sub(SecP160R1Field.P, x, z);
		}

		// Token: 0x06002277 RID: 8823 RVA: 0x000B195C File Offset: 0x000B095C
		public static void Reduce(uint[] xx, uint[] z)
		{
			ulong num = (ulong)xx[5];
			ulong num2 = (ulong)xx[6];
			ulong num3 = (ulong)xx[7];
			ulong num4 = (ulong)xx[8];
			ulong num5 = (ulong)xx[9];
			ulong num6 = 0UL;
			num6 += (ulong)xx[0] + num + (num << 31);
			z[0] = (uint)num6;
			num6 >>= 32;
			num6 += (ulong)xx[1] + num2 + (num2 << 31);
			z[1] = (uint)num6;
			num6 >>= 32;
			num6 += (ulong)xx[2] + num3 + (num3 << 31);
			z[2] = (uint)num6;
			num6 >>= 32;
			num6 += (ulong)xx[3] + num4 + (num4 << 31);
			z[3] = (uint)num6;
			num6 >>= 32;
			num6 += (ulong)xx[4] + num5 + (num5 << 31);
			z[4] = (uint)num6;
			num6 >>= 32;
			SecP160R1Field.Reduce32((uint)num6, z);
		}

		// Token: 0x06002278 RID: 8824 RVA: 0x000B1A24 File Offset: 0x000B0A24
		public static void Reduce32(uint x, uint[] z)
		{
			if ((x != 0U && Nat160.MulWordsAdd(2147483649U, x, z, 0) != 0U) || (z[4] == 4294967295U && Nat160.Gte(z, SecP160R1Field.P)))
			{
				Nat.AddWordTo(5, 2147483649U, z);
			}
		}

		// Token: 0x06002279 RID: 8825 RVA: 0x000B1A64 File Offset: 0x000B0A64
		public static void Square(uint[] x, uint[] z)
		{
			uint[] array = Nat160.CreateExt();
			Nat160.Square(x, array);
			SecP160R1Field.Reduce(array, z);
		}

		// Token: 0x0600227A RID: 8826 RVA: 0x000B1A88 File Offset: 0x000B0A88
		public static void SquareN(uint[] x, int n, uint[] z)
		{
			uint[] array = Nat160.CreateExt();
			Nat160.Square(x, array);
			SecP160R1Field.Reduce(array, z);
			while (--n > 0)
			{
				Nat160.Square(z, array);
				SecP160R1Field.Reduce(array, z);
			}
		}

		// Token: 0x0600227B RID: 8827 RVA: 0x000B1AC4 File Offset: 0x000B0AC4
		public static void Subtract(uint[] x, uint[] y, uint[] z)
		{
			int num = Nat160.Sub(x, y, z);
			if (num != 0)
			{
				Nat.SubWordFrom(5, 2147483649U, z);
			}
		}

		// Token: 0x0600227C RID: 8828 RVA: 0x000B1AEC File Offset: 0x000B0AEC
		public static void SubtractExt(uint[] xx, uint[] yy, uint[] zz)
		{
			int num = Nat.Sub(10, xx, yy, zz);
			if (num != 0 && Nat.SubFrom(SecP160R1Field.PExtInv.Length, SecP160R1Field.PExtInv, zz) != 0)
			{
				Nat.DecAt(10, zz, SecP160R1Field.PExtInv.Length);
			}
		}

		// Token: 0x0600227D RID: 8829 RVA: 0x000B1B2C File Offset: 0x000B0B2C
		public static void Twice(uint[] x, uint[] z)
		{
			if (Nat.ShiftUpBit(5, x, 0U, z) != 0U || (z[4] == 4294967295U && Nat160.Gte(z, SecP160R1Field.P)))
			{
				Nat.AddWordTo(5, 2147483649U, z);
			}
		}

		// Token: 0x040014DD RID: 5341
		private const uint P4 = 4294967295U;

		// Token: 0x040014DE RID: 5342
		private const uint PExt9 = 4294967295U;

		// Token: 0x040014DF RID: 5343
		private const uint PInv = 2147483649U;

		// Token: 0x040014E0 RID: 5344
		internal static readonly uint[] P = new uint[] { 2147483647U, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue };

		// Token: 0x040014E1 RID: 5345
		internal static readonly uint[] PExt = new uint[] { 1U, 1073741825U, 0U, 0U, 0U, 4294967294U, 4294967294U, uint.MaxValue, uint.MaxValue, uint.MaxValue };

		// Token: 0x040014E2 RID: 5346
		private static readonly uint[] PExtInv = new uint[] { uint.MaxValue, 3221225470U, uint.MaxValue, uint.MaxValue, uint.MaxValue, 1U, 1U };
	}
}
