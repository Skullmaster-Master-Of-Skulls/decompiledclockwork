using System;
using Org.BouncyCastle.Math.Raw;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004EB RID: 1259
	internal class SecP256K1Field
	{
		// Token: 0x060023DA RID: 9178 RVA: 0x000B7E78 File Offset: 0x000B6E78
		public static void Add(uint[] x, uint[] y, uint[] z)
		{
			if (Nat256.Add(x, y, z) != 0U || (z[7] == 4294967295U && Nat256.Gte(z, SecP256K1Field.P)))
			{
				Nat.Add33To(8, 977U, z);
			}
		}

		// Token: 0x060023DB RID: 9179 RVA: 0x000B7EB4 File Offset: 0x000B6EB4
		public static void AddExt(uint[] xx, uint[] yy, uint[] zz)
		{
			if ((Nat.Add(16, xx, yy, zz) != 0U || (zz[15] == 4294967295U && Nat.Gte(16, zz, SecP256K1Field.PExt))) && Nat.AddTo(SecP256K1Field.PExtInv.Length, SecP256K1Field.PExtInv, zz) != 0U)
			{
				Nat.IncAt(16, zz, SecP256K1Field.PExtInv.Length);
			}
		}

		// Token: 0x060023DC RID: 9180 RVA: 0x000B7F0C File Offset: 0x000B6F0C
		public static void AddOne(uint[] x, uint[] z)
		{
			if (Nat.Inc(8, x, z) != 0U || (z[7] == 4294967295U && Nat256.Gte(z, SecP256K1Field.P)))
			{
				Nat.Add33To(8, 977U, z);
			}
		}

		// Token: 0x060023DD RID: 9181 RVA: 0x000B7F48 File Offset: 0x000B6F48
		public static uint[] FromBigInteger(BigInteger x)
		{
			uint[] array = Nat256.FromBigInteger(x);
			if (array[7] == 4294967295U && Nat256.Gte(array, SecP256K1Field.P))
			{
				Nat256.SubFrom(SecP256K1Field.P, array);
			}
			return array;
		}

		// Token: 0x060023DE RID: 9182 RVA: 0x000B7F7C File Offset: 0x000B6F7C
		public static void Half(uint[] x, uint[] z)
		{
			if ((x[0] & 1U) == 0U)
			{
				Nat.ShiftDownBit(8, x, 0U, z);
				return;
			}
			uint num = Nat256.Add(x, SecP256K1Field.P, z);
			Nat.ShiftDownBit(8, z, num);
		}

		// Token: 0x060023DF RID: 9183 RVA: 0x000B7FB4 File Offset: 0x000B6FB4
		public static void Multiply(uint[] x, uint[] y, uint[] z)
		{
			uint[] array = Nat256.CreateExt();
			Nat256.Mul(x, y, array);
			SecP256K1Field.Reduce(array, z);
		}

		// Token: 0x060023E0 RID: 9184 RVA: 0x000B7FD8 File Offset: 0x000B6FD8
		public static void MultiplyAddToExt(uint[] x, uint[] y, uint[] zz)
		{
			if ((Nat256.MulAddTo(x, y, zz) != 0U || (zz[15] == 4294967295U && Nat.Gte(16, zz, SecP256K1Field.PExt))) && Nat.AddTo(SecP256K1Field.PExtInv.Length, SecP256K1Field.PExtInv, zz) != 0U)
			{
				Nat.IncAt(16, zz, SecP256K1Field.PExtInv.Length);
			}
		}

		// Token: 0x060023E1 RID: 9185 RVA: 0x000B802C File Offset: 0x000B702C
		public static void Negate(uint[] x, uint[] z)
		{
			if (Nat256.IsZero(x))
			{
				Nat256.Zero(z);
				return;
			}
			Nat256.Sub(SecP256K1Field.P, x, z);
		}

		// Token: 0x060023E2 RID: 9186 RVA: 0x000B8058 File Offset: 0x000B7058
		public static void Reduce(uint[] xx, uint[] z)
		{
			ulong num = Nat256.Mul33Add(977U, xx, 8, xx, 0, z, 0);
			if (Nat256.Mul33DWordAdd(977U, num, z, 0) != 0U || (z[7] == 4294967295U && Nat256.Gte(z, SecP256K1Field.P)))
			{
				Nat.Add33To(8, 977U, z);
			}
		}

		// Token: 0x060023E3 RID: 9187 RVA: 0x000B80A8 File Offset: 0x000B70A8
		public static void Reduce32(uint x, uint[] z)
		{
			if ((x != 0U && Nat256.Mul33WordAdd(977U, x, z, 0) != 0U) || (z[7] == 4294967295U && Nat256.Gte(z, SecP256K1Field.P)))
			{
				Nat.Add33To(8, 977U, z);
			}
		}

		// Token: 0x060023E4 RID: 9188 RVA: 0x000B80E8 File Offset: 0x000B70E8
		public static void Square(uint[] x, uint[] z)
		{
			uint[] array = Nat256.CreateExt();
			Nat256.Square(x, array);
			SecP256K1Field.Reduce(array, z);
		}

		// Token: 0x060023E5 RID: 9189 RVA: 0x000B810C File Offset: 0x000B710C
		public static void SquareN(uint[] x, int n, uint[] z)
		{
			uint[] array = Nat256.CreateExt();
			Nat256.Square(x, array);
			SecP256K1Field.Reduce(array, z);
			while (--n > 0)
			{
				Nat256.Square(z, array);
				SecP256K1Field.Reduce(array, z);
			}
		}

		// Token: 0x060023E6 RID: 9190 RVA: 0x000B8148 File Offset: 0x000B7148
		public static void Subtract(uint[] x, uint[] y, uint[] z)
		{
			int num = Nat256.Sub(x, y, z);
			if (num != 0)
			{
				Nat.Sub33From(8, 977U, z);
			}
		}

		// Token: 0x060023E7 RID: 9191 RVA: 0x000B8170 File Offset: 0x000B7170
		public static void SubtractExt(uint[] xx, uint[] yy, uint[] zz)
		{
			int num = Nat.Sub(16, xx, yy, zz);
			if (num != 0 && Nat.SubFrom(SecP256K1Field.PExtInv.Length, SecP256K1Field.PExtInv, zz) != 0)
			{
				Nat.DecAt(16, zz, SecP256K1Field.PExtInv.Length);
			}
		}

		// Token: 0x060023E8 RID: 9192 RVA: 0x000B81B0 File Offset: 0x000B71B0
		public static void Twice(uint[] x, uint[] z)
		{
			if (Nat.ShiftUpBit(8, x, 0U, z) != 0U || (z[7] == 4294967295U && Nat256.Gte(z, SecP256K1Field.P)))
			{
				Nat.Add33To(8, 977U, z);
			}
		}

		// Token: 0x0400151E RID: 5406
		private const uint P7 = 4294967295U;

		// Token: 0x0400151F RID: 5407
		private const uint PExt15 = 4294967295U;

		// Token: 0x04001520 RID: 5408
		private const uint PInv33 = 977U;

		// Token: 0x04001521 RID: 5409
		internal static readonly uint[] P = new uint[] { 4294966319U, 4294967294U, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue };

		// Token: 0x04001522 RID: 5410
		internal static readonly uint[] PExt = new uint[]
		{
			954529U, 1954U, 1U, 0U, 0U, 0U, 0U, 0U, 4294965342U, 4294967293U,
			uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue
		};

		// Token: 0x04001523 RID: 5411
		private static readonly uint[] PExtInv = new uint[] { 4294012767U, 4294965341U, 4294967294U, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue, 1953U, 2U };
	}
}
