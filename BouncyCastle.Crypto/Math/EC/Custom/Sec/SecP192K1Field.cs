using System;
using Org.BouncyCastle.Math.Raw;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004DB RID: 1243
	internal class SecP192K1Field
	{
		// Token: 0x060022E5 RID: 8933 RVA: 0x000B3854 File Offset: 0x000B2854
		public static void Add(uint[] x, uint[] y, uint[] z)
		{
			if (Nat192.Add(x, y, z) != 0U || (z[5] == 4294967295U && Nat192.Gte(z, SecP192K1Field.P)))
			{
				Nat.Add33To(6, 4553U, z);
			}
		}

		// Token: 0x060022E6 RID: 8934 RVA: 0x000B3890 File Offset: 0x000B2890
		public static void AddExt(uint[] xx, uint[] yy, uint[] zz)
		{
			if ((Nat.Add(12, xx, yy, zz) != 0U || (zz[11] == 4294967295U && Nat.Gte(12, zz, SecP192K1Field.PExt))) && Nat.AddTo(SecP192K1Field.PExtInv.Length, SecP192K1Field.PExtInv, zz) != 0U)
			{
				Nat.IncAt(12, zz, SecP192K1Field.PExtInv.Length);
			}
		}

		// Token: 0x060022E7 RID: 8935 RVA: 0x000B38E8 File Offset: 0x000B28E8
		public static void AddOne(uint[] x, uint[] z)
		{
			if (Nat.Inc(6, x, z) != 0U || (z[5] == 4294967295U && Nat192.Gte(z, SecP192K1Field.P)))
			{
				Nat.Add33To(6, 4553U, z);
			}
		}

		// Token: 0x060022E8 RID: 8936 RVA: 0x000B3924 File Offset: 0x000B2924
		public static uint[] FromBigInteger(BigInteger x)
		{
			uint[] array = Nat192.FromBigInteger(x);
			if (array[5] == 4294967295U && Nat192.Gte(array, SecP192K1Field.P))
			{
				Nat192.SubFrom(SecP192K1Field.P, array);
			}
			return array;
		}

		// Token: 0x060022E9 RID: 8937 RVA: 0x000B3958 File Offset: 0x000B2958
		public static void Half(uint[] x, uint[] z)
		{
			if ((x[0] & 1U) == 0U)
			{
				Nat.ShiftDownBit(6, x, 0U, z);
				return;
			}
			uint num = Nat192.Add(x, SecP192K1Field.P, z);
			Nat.ShiftDownBit(6, z, num);
		}

		// Token: 0x060022EA RID: 8938 RVA: 0x000B3990 File Offset: 0x000B2990
		public static void Multiply(uint[] x, uint[] y, uint[] z)
		{
			uint[] array = Nat192.CreateExt();
			Nat192.Mul(x, y, array);
			SecP192K1Field.Reduce(array, z);
		}

		// Token: 0x060022EB RID: 8939 RVA: 0x000B39B4 File Offset: 0x000B29B4
		public static void MultiplyAddToExt(uint[] x, uint[] y, uint[] zz)
		{
			if ((Nat192.MulAddTo(x, y, zz) != 0U || (zz[11] == 4294967295U && Nat.Gte(12, zz, SecP192K1Field.PExt))) && Nat.AddTo(SecP192K1Field.PExtInv.Length, SecP192K1Field.PExtInv, zz) != 0U)
			{
				Nat.IncAt(12, zz, SecP192K1Field.PExtInv.Length);
			}
		}

		// Token: 0x060022EC RID: 8940 RVA: 0x000B3A08 File Offset: 0x000B2A08
		public static void Negate(uint[] x, uint[] z)
		{
			if (Nat192.IsZero(x))
			{
				Nat192.Zero(z);
				return;
			}
			Nat192.Sub(SecP192K1Field.P, x, z);
		}

		// Token: 0x060022ED RID: 8941 RVA: 0x000B3A34 File Offset: 0x000B2A34
		public static void Reduce(uint[] xx, uint[] z)
		{
			ulong num = Nat192.Mul33Add(4553U, xx, 6, xx, 0, z, 0);
			if (Nat192.Mul33DWordAdd(4553U, num, z, 0) != 0U || (z[5] == 4294967295U && Nat192.Gte(z, SecP192K1Field.P)))
			{
				Nat.Add33To(6, 4553U, z);
			}
		}

		// Token: 0x060022EE RID: 8942 RVA: 0x000B3A84 File Offset: 0x000B2A84
		public static void Reduce32(uint x, uint[] z)
		{
			if ((x != 0U && Nat192.Mul33WordAdd(4553U, x, z, 0) != 0U) || (z[5] == 4294967295U && Nat192.Gte(z, SecP192K1Field.P)))
			{
				Nat.Add33To(6, 4553U, z);
			}
		}

		// Token: 0x060022EF RID: 8943 RVA: 0x000B3AC4 File Offset: 0x000B2AC4
		public static void Square(uint[] x, uint[] z)
		{
			uint[] array = Nat192.CreateExt();
			Nat192.Square(x, array);
			SecP192K1Field.Reduce(array, z);
		}

		// Token: 0x060022F0 RID: 8944 RVA: 0x000B3AE8 File Offset: 0x000B2AE8
		public static void SquareN(uint[] x, int n, uint[] z)
		{
			uint[] array = Nat192.CreateExt();
			Nat192.Square(x, array);
			SecP192K1Field.Reduce(array, z);
			while (--n > 0)
			{
				Nat192.Square(z, array);
				SecP192K1Field.Reduce(array, z);
			}
		}

		// Token: 0x060022F1 RID: 8945 RVA: 0x000B3B24 File Offset: 0x000B2B24
		public static void Subtract(uint[] x, uint[] y, uint[] z)
		{
			int num = Nat192.Sub(x, y, z);
			if (num != 0)
			{
				Nat.Sub33From(6, 4553U, z);
			}
		}

		// Token: 0x060022F2 RID: 8946 RVA: 0x000B3B4C File Offset: 0x000B2B4C
		public static void SubtractExt(uint[] xx, uint[] yy, uint[] zz)
		{
			int num = Nat.Sub(12, xx, yy, zz);
			if (num != 0 && Nat.SubFrom(SecP192K1Field.PExtInv.Length, SecP192K1Field.PExtInv, zz) != 0)
			{
				Nat.DecAt(12, zz, SecP192K1Field.PExtInv.Length);
			}
		}

		// Token: 0x060022F3 RID: 8947 RVA: 0x000B3B8C File Offset: 0x000B2B8C
		public static void Twice(uint[] x, uint[] z)
		{
			if (Nat.ShiftUpBit(6, x, 0U, z) != 0U || (z[5] == 4294967295U && Nat192.Gte(z, SecP192K1Field.P)))
			{
				Nat.Add33To(6, 4553U, z);
			}
		}

		// Token: 0x040014F3 RID: 5363
		private const uint P5 = 4294967295U;

		// Token: 0x040014F4 RID: 5364
		private const uint PExt11 = 4294967295U;

		// Token: 0x040014F5 RID: 5365
		private const uint PInv33 = 4553U;

		// Token: 0x040014F6 RID: 5366
		internal static readonly uint[] P = new uint[] { 4294962743U, 4294967294U, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue };

		// Token: 0x040014F7 RID: 5367
		internal static readonly uint[] PExt = new uint[]
		{
			20729809U, 9106U, 1U, 0U, 0U, 0U, 4294958190U, 4294967293U, uint.MaxValue, uint.MaxValue,
			uint.MaxValue, uint.MaxValue
		};

		// Token: 0x040014F8 RID: 5368
		private static readonly uint[] PExtInv = new uint[] { 4274237487U, 4294958189U, 4294967294U, uint.MaxValue, uint.MaxValue, uint.MaxValue, 9105U, 2U };
	}
}
