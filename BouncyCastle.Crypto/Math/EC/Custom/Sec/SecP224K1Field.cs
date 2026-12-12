using System;
using Org.BouncyCastle.Math.Raw;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004E3 RID: 1251
	internal class SecP224K1Field
	{
		// Token: 0x0600235D RID: 9053 RVA: 0x000B5A04 File Offset: 0x000B4A04
		public static void Add(uint[] x, uint[] y, uint[] z)
		{
			if (Nat224.Add(x, y, z) != 0U || (z[6] == 4294967295U && Nat224.Gte(z, SecP224K1Field.P)))
			{
				Nat.Add33To(7, 6803U, z);
			}
		}

		// Token: 0x0600235E RID: 9054 RVA: 0x000B5A40 File Offset: 0x000B4A40
		public static void AddExt(uint[] xx, uint[] yy, uint[] zz)
		{
			if ((Nat.Add(14, xx, yy, zz) != 0U || (zz[13] == 4294967295U && Nat.Gte(14, zz, SecP224K1Field.PExt))) && Nat.AddTo(SecP224K1Field.PExtInv.Length, SecP224K1Field.PExtInv, zz) != 0U)
			{
				Nat.IncAt(14, zz, SecP224K1Field.PExtInv.Length);
			}
		}

		// Token: 0x0600235F RID: 9055 RVA: 0x000B5A98 File Offset: 0x000B4A98
		public static void AddOne(uint[] x, uint[] z)
		{
			if (Nat.Inc(7, x, z) != 0U || (z[6] == 4294967295U && Nat224.Gte(z, SecP224K1Field.P)))
			{
				Nat.Add33To(7, 6803U, z);
			}
		}

		// Token: 0x06002360 RID: 9056 RVA: 0x000B5AD4 File Offset: 0x000B4AD4
		public static uint[] FromBigInteger(BigInteger x)
		{
			uint[] array = Nat224.FromBigInteger(x);
			if (array[6] == 4294967295U && Nat224.Gte(array, SecP224K1Field.P))
			{
				Nat224.SubFrom(SecP224K1Field.P, array);
			}
			return array;
		}

		// Token: 0x06002361 RID: 9057 RVA: 0x000B5B08 File Offset: 0x000B4B08
		public static void Half(uint[] x, uint[] z)
		{
			if ((x[0] & 1U) == 0U)
			{
				Nat.ShiftDownBit(7, x, 0U, z);
				return;
			}
			uint num = Nat224.Add(x, SecP224K1Field.P, z);
			Nat.ShiftDownBit(7, z, num);
		}

		// Token: 0x06002362 RID: 9058 RVA: 0x000B5B40 File Offset: 0x000B4B40
		public static void Multiply(uint[] x, uint[] y, uint[] z)
		{
			uint[] array = Nat224.CreateExt();
			Nat224.Mul(x, y, array);
			SecP224K1Field.Reduce(array, z);
		}

		// Token: 0x06002363 RID: 9059 RVA: 0x000B5B64 File Offset: 0x000B4B64
		public static void MultiplyAddToExt(uint[] x, uint[] y, uint[] zz)
		{
			if ((Nat224.MulAddTo(x, y, zz) != 0U || (zz[13] == 4294967295U && Nat.Gte(14, zz, SecP224K1Field.PExt))) && Nat.AddTo(SecP224K1Field.PExtInv.Length, SecP224K1Field.PExtInv, zz) != 0U)
			{
				Nat.IncAt(14, zz, SecP224K1Field.PExtInv.Length);
			}
		}

		// Token: 0x06002364 RID: 9060 RVA: 0x000B5BB8 File Offset: 0x000B4BB8
		public static void Negate(uint[] x, uint[] z)
		{
			if (Nat224.IsZero(x))
			{
				Nat224.Zero(z);
				return;
			}
			Nat224.Sub(SecP224K1Field.P, x, z);
		}

		// Token: 0x06002365 RID: 9061 RVA: 0x000B5BE4 File Offset: 0x000B4BE4
		public static void Reduce(uint[] xx, uint[] z)
		{
			ulong num = Nat224.Mul33Add(6803U, xx, 7, xx, 0, z, 0);
			if (Nat224.Mul33DWordAdd(6803U, num, z, 0) != 0U || (z[6] == 4294967295U && Nat224.Gte(z, SecP224K1Field.P)))
			{
				Nat.Add33To(7, 6803U, z);
			}
		}

		// Token: 0x06002366 RID: 9062 RVA: 0x000B5C34 File Offset: 0x000B4C34
		public static void Reduce32(uint x, uint[] z)
		{
			if ((x != 0U && Nat224.Mul33WordAdd(6803U, x, z, 0) != 0U) || (z[6] == 4294967295U && Nat224.Gte(z, SecP224K1Field.P)))
			{
				Nat.Add33To(7, 6803U, z);
			}
		}

		// Token: 0x06002367 RID: 9063 RVA: 0x000B5C74 File Offset: 0x000B4C74
		public static void Square(uint[] x, uint[] z)
		{
			uint[] array = Nat224.CreateExt();
			Nat224.Square(x, array);
			SecP224K1Field.Reduce(array, z);
		}

		// Token: 0x06002368 RID: 9064 RVA: 0x000B5C98 File Offset: 0x000B4C98
		public static void SquareN(uint[] x, int n, uint[] z)
		{
			uint[] array = Nat224.CreateExt();
			Nat224.Square(x, array);
			SecP224K1Field.Reduce(array, z);
			while (--n > 0)
			{
				Nat224.Square(z, array);
				SecP224K1Field.Reduce(array, z);
			}
		}

		// Token: 0x06002369 RID: 9065 RVA: 0x000B5CD4 File Offset: 0x000B4CD4
		public static void Subtract(uint[] x, uint[] y, uint[] z)
		{
			int num = Nat224.Sub(x, y, z);
			if (num != 0)
			{
				Nat.Sub33From(7, 6803U, z);
			}
		}

		// Token: 0x0600236A RID: 9066 RVA: 0x000B5CFC File Offset: 0x000B4CFC
		public static void SubtractExt(uint[] xx, uint[] yy, uint[] zz)
		{
			int num = Nat.Sub(14, xx, yy, zz);
			if (num != 0 && Nat.SubFrom(SecP224K1Field.PExtInv.Length, SecP224K1Field.PExtInv, zz) != 0)
			{
				Nat.DecAt(14, zz, SecP224K1Field.PExtInv.Length);
			}
		}

		// Token: 0x0600236B RID: 9067 RVA: 0x000B5D3C File Offset: 0x000B4D3C
		public static void Twice(uint[] x, uint[] z)
		{
			if (Nat.ShiftUpBit(7, x, 0U, z) != 0U || (z[6] == 4294967295U && Nat224.Gte(z, SecP224K1Field.P)))
			{
				Nat.Add33To(7, 6803U, z);
			}
		}

		// Token: 0x04001508 RID: 5384
		private const uint P6 = 4294967295U;

		// Token: 0x04001509 RID: 5385
		private const uint PExt13 = 4294967295U;

		// Token: 0x0400150A RID: 5386
		private const uint PInv33 = 6803U;

		// Token: 0x0400150B RID: 5387
		internal static readonly uint[] P = new uint[] { 4294960493U, 4294967294U, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue };

		// Token: 0x0400150C RID: 5388
		internal static readonly uint[] PExt = new uint[]
		{
			46280809U, 13606U, 1U, 0U, 0U, 0U, 0U, 4294953690U, 4294967293U, uint.MaxValue,
			uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue
		};

		// Token: 0x0400150D RID: 5389
		private static readonly uint[] PExtInv = new uint[] { 4248686487U, 4294953689U, 4294967294U, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue, 13605U, 2U };
	}
}
