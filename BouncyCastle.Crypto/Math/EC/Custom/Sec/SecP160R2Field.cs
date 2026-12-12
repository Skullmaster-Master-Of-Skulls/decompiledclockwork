using System;
using Org.BouncyCastle.Math.Raw;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004D7 RID: 1239
	internal class SecP160R2Field
	{
		// Token: 0x060022AA RID: 8874 RVA: 0x000B27E0 File Offset: 0x000B17E0
		public static void Add(uint[] x, uint[] y, uint[] z)
		{
			if (Nat160.Add(x, y, z) != 0U || (z[4] == 4294967295U && Nat160.Gte(z, SecP160R2Field.P)))
			{
				Nat.Add33To(5, 21389U, z);
			}
		}

		// Token: 0x060022AB RID: 8875 RVA: 0x000B281C File Offset: 0x000B181C
		public static void AddExt(uint[] xx, uint[] yy, uint[] zz)
		{
			if ((Nat.Add(10, xx, yy, zz) != 0U || (zz[9] == 4294967295U && Nat.Gte(10, zz, SecP160R2Field.PExt))) && Nat.AddTo(SecP160R2Field.PExtInv.Length, SecP160R2Field.PExtInv, zz) != 0U)
			{
				Nat.IncAt(10, zz, SecP160R2Field.PExtInv.Length);
			}
		}

		// Token: 0x060022AC RID: 8876 RVA: 0x000B2874 File Offset: 0x000B1874
		public static void AddOne(uint[] x, uint[] z)
		{
			if (Nat.Inc(5, x, z) != 0U || (z[4] == 4294967295U && Nat160.Gte(z, SecP160R2Field.P)))
			{
				Nat.Add33To(5, 21389U, z);
			}
		}

		// Token: 0x060022AD RID: 8877 RVA: 0x000B28B0 File Offset: 0x000B18B0
		public static uint[] FromBigInteger(BigInteger x)
		{
			uint[] array = Nat160.FromBigInteger(x);
			if (array[4] == 4294967295U && Nat160.Gte(array, SecP160R2Field.P))
			{
				Nat160.SubFrom(SecP160R2Field.P, array);
			}
			return array;
		}

		// Token: 0x060022AE RID: 8878 RVA: 0x000B28E4 File Offset: 0x000B18E4
		public static void Half(uint[] x, uint[] z)
		{
			if ((x[0] & 1U) == 0U)
			{
				Nat.ShiftDownBit(5, x, 0U, z);
				return;
			}
			uint num = Nat160.Add(x, SecP160R2Field.P, z);
			Nat.ShiftDownBit(5, z, num);
		}

		// Token: 0x060022AF RID: 8879 RVA: 0x000B291C File Offset: 0x000B191C
		public static void Multiply(uint[] x, uint[] y, uint[] z)
		{
			uint[] array = Nat160.CreateExt();
			Nat160.Mul(x, y, array);
			SecP160R2Field.Reduce(array, z);
		}

		// Token: 0x060022B0 RID: 8880 RVA: 0x000B2940 File Offset: 0x000B1940
		public static void MultiplyAddToExt(uint[] x, uint[] y, uint[] zz)
		{
			if ((Nat160.MulAddTo(x, y, zz) != 0U || (zz[9] == 4294967295U && Nat.Gte(10, zz, SecP160R2Field.PExt))) && Nat.AddTo(SecP160R2Field.PExtInv.Length, SecP160R2Field.PExtInv, zz) != 0U)
			{
				Nat.IncAt(10, zz, SecP160R2Field.PExtInv.Length);
			}
		}

		// Token: 0x060022B1 RID: 8881 RVA: 0x000B2994 File Offset: 0x000B1994
		public static void Negate(uint[] x, uint[] z)
		{
			if (Nat160.IsZero(x))
			{
				Nat160.Zero(z);
				return;
			}
			Nat160.Sub(SecP160R2Field.P, x, z);
		}

		// Token: 0x060022B2 RID: 8882 RVA: 0x000B29C0 File Offset: 0x000B19C0
		public static void Reduce(uint[] xx, uint[] z)
		{
			ulong num = Nat160.Mul33Add(21389U, xx, 5, xx, 0, z, 0);
			if (Nat160.Mul33DWordAdd(21389U, num, z, 0) != 0U || (z[4] == 4294967295U && Nat160.Gte(z, SecP160R2Field.P)))
			{
				Nat.Add33To(5, 21389U, z);
			}
		}

		// Token: 0x060022B3 RID: 8883 RVA: 0x000B2A10 File Offset: 0x000B1A10
		public static void Reduce32(uint x, uint[] z)
		{
			if ((x != 0U && Nat160.Mul33WordAdd(21389U, x, z, 0) != 0U) || (z[4] == 4294967295U && Nat160.Gte(z, SecP160R2Field.P)))
			{
				Nat.Add33To(5, 21389U, z);
			}
		}

		// Token: 0x060022B4 RID: 8884 RVA: 0x000B2A50 File Offset: 0x000B1A50
		public static void Square(uint[] x, uint[] z)
		{
			uint[] array = Nat160.CreateExt();
			Nat160.Square(x, array);
			SecP160R2Field.Reduce(array, z);
		}

		// Token: 0x060022B5 RID: 8885 RVA: 0x000B2A74 File Offset: 0x000B1A74
		public static void SquareN(uint[] x, int n, uint[] z)
		{
			uint[] array = Nat160.CreateExt();
			Nat160.Square(x, array);
			SecP160R2Field.Reduce(array, z);
			while (--n > 0)
			{
				Nat160.Square(z, array);
				SecP160R2Field.Reduce(array, z);
			}
		}

		// Token: 0x060022B6 RID: 8886 RVA: 0x000B2AB0 File Offset: 0x000B1AB0
		public static void Subtract(uint[] x, uint[] y, uint[] z)
		{
			int num = Nat160.Sub(x, y, z);
			if (num != 0)
			{
				Nat.Sub33From(5, 21389U, z);
			}
		}

		// Token: 0x060022B7 RID: 8887 RVA: 0x000B2AD8 File Offset: 0x000B1AD8
		public static void SubtractExt(uint[] xx, uint[] yy, uint[] zz)
		{
			int num = Nat.Sub(10, xx, yy, zz);
			if (num != 0 && Nat.SubFrom(SecP160R2Field.PExtInv.Length, SecP160R2Field.PExtInv, zz) != 0)
			{
				Nat.DecAt(10, zz, SecP160R2Field.PExtInv.Length);
			}
		}

		// Token: 0x060022B8 RID: 8888 RVA: 0x000B2B18 File Offset: 0x000B1B18
		public static void Twice(uint[] x, uint[] z)
		{
			if (Nat.ShiftUpBit(5, x, 0U, z) != 0U || (z[4] == 4294967295U && Nat160.Gte(z, SecP160R2Field.P)))
			{
				Nat.Add33To(5, 21389U, z);
			}
		}

		// Token: 0x040014E8 RID: 5352
		private const uint P4 = 4294967295U;

		// Token: 0x040014E9 RID: 5353
		private const uint PExt9 = 4294967295U;

		// Token: 0x040014EA RID: 5354
		private const uint PInv33 = 21389U;

		// Token: 0x040014EB RID: 5355
		internal static readonly uint[] P = new uint[] { 4294945907U, 4294967294U, uint.MaxValue, uint.MaxValue, uint.MaxValue };

		// Token: 0x040014EC RID: 5356
		internal static readonly uint[] PExt = new uint[] { 457489321U, 42778U, 1U, 0U, 0U, 4294924518U, 4294967293U, uint.MaxValue, uint.MaxValue, uint.MaxValue };

		// Token: 0x040014ED RID: 5357
		private static readonly uint[] PExtInv = new uint[] { 3837477975U, 4294924517U, 4294967294U, uint.MaxValue, uint.MaxValue, 42777U, 2U };
	}
}
