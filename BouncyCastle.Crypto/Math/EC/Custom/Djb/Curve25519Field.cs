using System;
using Org.BouncyCastle.Math.Raw;

namespace Org.BouncyCastle.Math.EC.Custom.Djb
{
	// Token: 0x020004C5 RID: 1221
	internal class Curve25519Field
	{
		// Token: 0x0600218A RID: 8586 RVA: 0x000AE168 File Offset: 0x000AD168
		public static void Add(uint[] x, uint[] y, uint[] z)
		{
			Nat256.Add(x, y, z);
			if (Nat256.Gte(z, Curve25519Field.P))
			{
				Curve25519Field.SubPFrom(z);
			}
		}

		// Token: 0x0600218B RID: 8587 RVA: 0x000AE194 File Offset: 0x000AD194
		public static void AddExt(uint[] xx, uint[] yy, uint[] zz)
		{
			Nat.Add(16, xx, yy, zz);
			if (Nat.Gte(16, zz, Curve25519Field.PExt))
			{
				Curve25519Field.SubPExtFrom(zz);
			}
		}

		// Token: 0x0600218C RID: 8588 RVA: 0x000AE1C4 File Offset: 0x000AD1C4
		public static void AddOne(uint[] x, uint[] z)
		{
			Nat.Inc(8, x, z);
			if (Nat256.Gte(z, Curve25519Field.P))
			{
				Curve25519Field.SubPFrom(z);
			}
		}

		// Token: 0x0600218D RID: 8589 RVA: 0x000AE1F0 File Offset: 0x000AD1F0
		public static uint[] FromBigInteger(BigInteger x)
		{
			uint[] array = Nat256.FromBigInteger(x);
			while (Nat256.Gte(array, Curve25519Field.P))
			{
				Nat256.SubFrom(Curve25519Field.P, array);
			}
			return array;
		}

		// Token: 0x0600218E RID: 8590 RVA: 0x000AE220 File Offset: 0x000AD220
		public static void Half(uint[] x, uint[] z)
		{
			if ((x[0] & 1U) == 0U)
			{
				Nat.ShiftDownBit(8, x, 0U, z);
				return;
			}
			Nat256.Add(x, Curve25519Field.P, z);
			Nat.ShiftDownBit(8, z, 0U);
		}

		// Token: 0x0600218F RID: 8591 RVA: 0x000AE258 File Offset: 0x000AD258
		public static void Multiply(uint[] x, uint[] y, uint[] z)
		{
			uint[] array = Nat256.CreateExt();
			Nat256.Mul(x, y, array);
			Curve25519Field.Reduce(array, z);
		}

		// Token: 0x06002190 RID: 8592 RVA: 0x000AE27C File Offset: 0x000AD27C
		public static void MultiplyAddToExt(uint[] x, uint[] y, uint[] zz)
		{
			Nat256.MulAddTo(x, y, zz);
			if (Nat.Gte(16, zz, Curve25519Field.PExt))
			{
				Curve25519Field.SubPExtFrom(zz);
			}
		}

		// Token: 0x06002191 RID: 8593 RVA: 0x000AE2A8 File Offset: 0x000AD2A8
		public static void Negate(uint[] x, uint[] z)
		{
			if (Nat256.IsZero(x))
			{
				Nat256.Zero(z);
				return;
			}
			Nat256.Sub(Curve25519Field.P, x, z);
		}

		// Token: 0x06002192 RID: 8594 RVA: 0x000AE2D4 File Offset: 0x000AD2D4
		public static void Reduce(uint[] xx, uint[] z)
		{
			uint num = xx[7];
			Nat.ShiftUpBit(8, xx, 8, num, z, 0);
			uint num2 = Nat256.MulByWordAddTo(19U, xx, z) << 1;
			uint num3 = z[7];
			num2 += (num3 >> 31) - (num >> 31);
			num3 &= 2147483647U;
			num3 += Nat.AddWordTo(7, num2 * 19U, z);
			z[7] = num3;
			if (num3 >= 2147483647U && Nat256.Gte(z, Curve25519Field.P))
			{
				Curve25519Field.SubPFrom(z);
			}
		}

		// Token: 0x06002193 RID: 8595 RVA: 0x000AE344 File Offset: 0x000AD344
		public static void Reduce27(uint x, uint[] z)
		{
			uint num = z[7];
			uint num2 = (x << 1) | (num >> 31);
			num &= 2147483647U;
			num += Nat.AddWordTo(7, num2 * 19U, z);
			z[7] = num;
			if (num >= 2147483647U && Nat256.Gte(z, Curve25519Field.P))
			{
				Curve25519Field.SubPFrom(z);
			}
		}

		// Token: 0x06002194 RID: 8596 RVA: 0x000AE394 File Offset: 0x000AD394
		public static void Square(uint[] x, uint[] z)
		{
			uint[] array = Nat256.CreateExt();
			Nat256.Square(x, array);
			Curve25519Field.Reduce(array, z);
		}

		// Token: 0x06002195 RID: 8597 RVA: 0x000AE3B8 File Offset: 0x000AD3B8
		public static void SquareN(uint[] x, int n, uint[] z)
		{
			uint[] array = Nat256.CreateExt();
			Nat256.Square(x, array);
			Curve25519Field.Reduce(array, z);
			while (--n > 0)
			{
				Nat256.Square(z, array);
				Curve25519Field.Reduce(array, z);
			}
		}

		// Token: 0x06002196 RID: 8598 RVA: 0x000AE3F4 File Offset: 0x000AD3F4
		public static void Subtract(uint[] x, uint[] y, uint[] z)
		{
			int num = Nat256.Sub(x, y, z);
			if (num != 0)
			{
				Curve25519Field.AddPTo(z);
			}
		}

		// Token: 0x06002197 RID: 8599 RVA: 0x000AE414 File Offset: 0x000AD414
		public static void SubtractExt(uint[] xx, uint[] yy, uint[] zz)
		{
			int num = Nat.Sub(16, xx, yy, zz);
			if (num != 0)
			{
				Curve25519Field.AddPExtTo(zz);
			}
		}

		// Token: 0x06002198 RID: 8600 RVA: 0x000AE438 File Offset: 0x000AD438
		public static void Twice(uint[] x, uint[] z)
		{
			Nat.ShiftUpBit(8, x, 0U, z);
			if (Nat256.Gte(z, Curve25519Field.P))
			{
				Curve25519Field.SubPFrom(z);
			}
		}

		// Token: 0x06002199 RID: 8601 RVA: 0x000AE464 File Offset: 0x000AD464
		private static uint AddPTo(uint[] z)
		{
			long num = (long)((ulong)z[0] - 19UL);
			z[0] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				num = (long)Nat.DecAt(7, z, 1);
			}
			num += (long)((ulong)z[7] + (ulong)int.MinValue);
			z[7] = (uint)num;
			num >>= 32;
			return (uint)num;
		}

		// Token: 0x0600219A RID: 8602 RVA: 0x000AE4B0 File Offset: 0x000AD4B0
		private static uint AddPExtTo(uint[] zz)
		{
			long num = (long)((ulong)zz[0] + (ulong)Curve25519Field.PExt[0]);
			zz[0] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				num = (long)((ulong)Nat.IncAt(8, zz, 1));
			}
			num += (long)((ulong)zz[8] - 19UL);
			zz[8] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				num = (long)Nat.DecAt(15, zz, 9);
			}
			num += (long)((ulong)zz[15] + (ulong)(Curve25519Field.PExt[15] + 1U));
			zz[15] = (uint)num;
			num >>= 32;
			return (uint)num;
		}

		// Token: 0x0600219B RID: 8603 RVA: 0x000AE52C File Offset: 0x000AD52C
		private static int SubPFrom(uint[] z)
		{
			long num = (long)((ulong)z[0] + 19UL);
			z[0] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				num = (long)((ulong)Nat.IncAt(7, z, 1));
			}
			num += (long)((ulong)z[7] - (ulong)int.MinValue);
			z[7] = (uint)num;
			num >>= 32;
			return (int)num;
		}

		// Token: 0x0600219C RID: 8604 RVA: 0x000AE578 File Offset: 0x000AD578
		private static int SubPExtFrom(uint[] zz)
		{
			long num = (long)((ulong)zz[0] - (ulong)Curve25519Field.PExt[0]);
			zz[0] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				num = (long)Nat.DecAt(8, zz, 1);
			}
			num += (long)((ulong)zz[8] + 19UL);
			zz[8] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				num = (long)((ulong)Nat.IncAt(15, zz, 9));
			}
			num += (long)((ulong)zz[15] - (ulong)(Curve25519Field.PExt[15] + 1U));
			zz[15] = (uint)num;
			num >>= 32;
			return (int)num;
		}

		// Token: 0x040014BF RID: 5311
		private const uint P7 = 2147483647U;

		// Token: 0x040014C0 RID: 5312
		private const uint PInv = 19U;

		// Token: 0x040014C1 RID: 5313
		internal static readonly uint[] P = new uint[] { 4294967277U, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue, 2147483647U };

		// Token: 0x040014C2 RID: 5314
		private static readonly uint[] PExt = new uint[]
		{
			361U, 0U, 0U, 0U, 0U, 0U, 0U, 0U, 4294967277U, uint.MaxValue,
			uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue, 1073741823U
		};
	}
}
