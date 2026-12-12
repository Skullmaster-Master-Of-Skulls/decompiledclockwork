using System;
using Org.BouncyCastle.Math.Raw;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004F3 RID: 1267
	internal class SecP384R1Field
	{
		// Token: 0x06002452 RID: 9298 RVA: 0x000BA124 File Offset: 0x000B9124
		public static void Add(uint[] x, uint[] y, uint[] z)
		{
			if (Nat.Add(12, x, y, z) != 0U || (z[11] == 4294967295U && Nat.Gte(12, z, SecP384R1Field.P)))
			{
				SecP384R1Field.AddPInvTo(z);
			}
		}

		// Token: 0x06002453 RID: 9299 RVA: 0x000BA15C File Offset: 0x000B915C
		public static void AddExt(uint[] xx, uint[] yy, uint[] zz)
		{
			if ((Nat.Add(24, xx, yy, zz) != 0U || (zz[23] == 4294967295U && Nat.Gte(24, zz, SecP384R1Field.PExt))) && Nat.AddTo(SecP384R1Field.PExtInv.Length, SecP384R1Field.PExtInv, zz) != 0U)
			{
				Nat.IncAt(24, zz, SecP384R1Field.PExtInv.Length);
			}
		}

		// Token: 0x06002454 RID: 9300 RVA: 0x000BA1B4 File Offset: 0x000B91B4
		public static void AddOne(uint[] x, uint[] z)
		{
			if (Nat.Inc(12, x, z) != 0U || (z[11] == 4294967295U && Nat.Gte(12, z, SecP384R1Field.P)))
			{
				SecP384R1Field.AddPInvTo(z);
			}
		}

		// Token: 0x06002455 RID: 9301 RVA: 0x000BA1EC File Offset: 0x000B91EC
		public static uint[] FromBigInteger(BigInteger x)
		{
			uint[] array = Nat.FromBigInteger(384, x);
			if (array[11] == 4294967295U && Nat.Gte(12, array, SecP384R1Field.P))
			{
				Nat.SubFrom(12, SecP384R1Field.P, array);
			}
			return array;
		}

		// Token: 0x06002456 RID: 9302 RVA: 0x000BA22C File Offset: 0x000B922C
		public static void Half(uint[] x, uint[] z)
		{
			if ((x[0] & 1U) == 0U)
			{
				Nat.ShiftDownBit(12, x, 0U, z);
				return;
			}
			uint num = Nat.Add(12, x, SecP384R1Field.P, z);
			Nat.ShiftDownBit(12, z, num);
		}

		// Token: 0x06002457 RID: 9303 RVA: 0x000BA268 File Offset: 0x000B9268
		public static void Multiply(uint[] x, uint[] y, uint[] z)
		{
			uint[] array = Nat.Create(24);
			Nat384.Mul(x, y, array);
			SecP384R1Field.Reduce(array, z);
		}

		// Token: 0x06002458 RID: 9304 RVA: 0x000BA28C File Offset: 0x000B928C
		public static void Negate(uint[] x, uint[] z)
		{
			if (Nat.IsZero(12, x))
			{
				Nat.Zero(12, z);
				return;
			}
			Nat.Sub(12, SecP384R1Field.P, x, z);
		}

		// Token: 0x06002459 RID: 9305 RVA: 0x000BA2BC File Offset: 0x000B92BC
		public static void Reduce(uint[] xx, uint[] z)
		{
			long num = (long)((ulong)xx[16]);
			long num2 = (long)((ulong)xx[17]);
			long num3 = (long)((ulong)xx[18]);
			long num4 = (long)((ulong)xx[19]);
			long num5 = (long)((ulong)xx[20]);
			long num6 = (long)((ulong)xx[21]);
			long num7 = (long)((ulong)xx[22]);
			long num8 = (long)((ulong)xx[23]);
			long num9 = (long)((ulong)xx[12] + (ulong)num5 - 1UL);
			long num10 = (long)((ulong)xx[13] + (ulong)num7);
			long num11 = (long)((ulong)xx[14] + (ulong)num7 + (ulong)num8);
			long num12 = (long)((ulong)xx[15] + (ulong)num8);
			long num13 = num2 + num6;
			long num14 = num6 - num8;
			long num15 = num7 - num8;
			long num16 = 0L;
			num16 += (long)((ulong)xx[0] + (ulong)num9 + (ulong)num14);
			z[0] = (uint)num16;
			num16 >>= 32;
			num16 += (long)((ulong)xx[1] + (ulong)num8 - (ulong)num9 + (ulong)num10);
			z[1] = (uint)num16;
			num16 >>= 32;
			num16 += (long)((ulong)xx[2] - (ulong)num6 - (ulong)num10 + (ulong)num11);
			z[2] = (uint)num16;
			num16 >>= 32;
			num16 += (long)((ulong)xx[3] + (ulong)num9 - (ulong)num11 + (ulong)num12 + (ulong)num14);
			z[3] = (uint)num16;
			num16 >>= 32;
			num16 += (long)((ulong)xx[4] + (ulong)num + (ulong)num6 + (ulong)num9 + (ulong)num10 - (ulong)num12 + (ulong)num14);
			z[4] = (uint)num16;
			num16 >>= 32;
			num16 += (long)((ulong)xx[5] - (ulong)num + (ulong)num10 + (ulong)num11 + (ulong)num13);
			z[5] = (uint)num16;
			num16 >>= 32;
			num16 += (long)((ulong)xx[6] + (ulong)num3 - (ulong)num2 + (ulong)num11 + (ulong)num12);
			z[6] = (uint)num16;
			num16 >>= 32;
			num16 += (long)((ulong)xx[7] + (ulong)num + (ulong)num4 - (ulong)num3 + (ulong)num12);
			z[7] = (uint)num16;
			num16 >>= 32;
			num16 += (long)((ulong)xx[8] + (ulong)num + (ulong)num2 + (ulong)num5 - (ulong)num4);
			z[8] = (uint)num16;
			num16 >>= 32;
			num16 += (long)((ulong)xx[9] + (ulong)num3 - (ulong)num5 + (ulong)num13);
			z[9] = (uint)num16;
			num16 >>= 32;
			num16 += (long)((ulong)xx[10] + (ulong)num3 + (ulong)num4 - (ulong)num14 + (ulong)num15);
			z[10] = (uint)num16;
			num16 >>= 32;
			num16 += (long)((ulong)xx[11] + (ulong)num4 + (ulong)num5 - (ulong)num15);
			z[11] = (uint)num16;
			num16 >>= 32;
			num16 += 1L;
			SecP384R1Field.Reduce32((uint)num16, z);
		}

		// Token: 0x0600245A RID: 9306 RVA: 0x000BA4D8 File Offset: 0x000B94D8
		public static void Reduce32(uint x, uint[] z)
		{
			long num = 0L;
			if (x != 0U)
			{
				long num2 = (long)((ulong)x);
				num += (long)((ulong)z[0] + (ulong)num2);
				z[0] = (uint)num;
				num >>= 32;
				num += (long)((ulong)z[1] - (ulong)num2);
				z[1] = (uint)num;
				num >>= 32;
				if (num != 0L)
				{
					num += (long)((ulong)z[2]);
					z[2] = (uint)num;
					num >>= 32;
				}
				num += (long)((ulong)z[3] + (ulong)num2);
				z[3] = (uint)num;
				num >>= 32;
				num += (long)((ulong)z[4] + (ulong)num2);
				z[4] = (uint)num;
				num >>= 32;
			}
			if ((num != 0L && Nat.IncAt(12, z, 5) != 0U) || (z[11] == 4294967295U && Nat.Gte(12, z, SecP384R1Field.P)))
			{
				SecP384R1Field.AddPInvTo(z);
			}
		}

		// Token: 0x0600245B RID: 9307 RVA: 0x000BA57C File Offset: 0x000B957C
		public static void Square(uint[] x, uint[] z)
		{
			uint[] array = Nat.Create(24);
			Nat384.Square(x, array);
			SecP384R1Field.Reduce(array, z);
		}

		// Token: 0x0600245C RID: 9308 RVA: 0x000BA5A0 File Offset: 0x000B95A0
		public static void SquareN(uint[] x, int n, uint[] z)
		{
			uint[] array = Nat.Create(24);
			Nat384.Square(x, array);
			SecP384R1Field.Reduce(array, z);
			while (--n > 0)
			{
				Nat384.Square(z, array);
				SecP384R1Field.Reduce(array, z);
			}
		}

		// Token: 0x0600245D RID: 9309 RVA: 0x000BA5DC File Offset: 0x000B95DC
		public static void Subtract(uint[] x, uint[] y, uint[] z)
		{
			int num = Nat.Sub(12, x, y, z);
			if (num != 0)
			{
				SecP384R1Field.SubPInvFrom(z);
			}
		}

		// Token: 0x0600245E RID: 9310 RVA: 0x000BA600 File Offset: 0x000B9600
		public static void SubtractExt(uint[] xx, uint[] yy, uint[] zz)
		{
			int num = Nat.Sub(24, xx, yy, zz);
			if (num != 0 && Nat.SubFrom(SecP384R1Field.PExtInv.Length, SecP384R1Field.PExtInv, zz) != 0)
			{
				Nat.DecAt(24, zz, SecP384R1Field.PExtInv.Length);
			}
		}

		// Token: 0x0600245F RID: 9311 RVA: 0x000BA640 File Offset: 0x000B9640
		public static void Twice(uint[] x, uint[] z)
		{
			if (Nat.ShiftUpBit(12, x, 0U, z) != 0U || (z[11] == 4294967295U && Nat.Gte(12, z, SecP384R1Field.P)))
			{
				SecP384R1Field.AddPInvTo(z);
			}
		}

		// Token: 0x06002460 RID: 9312 RVA: 0x000BA678 File Offset: 0x000B9678
		private static void AddPInvTo(uint[] z)
		{
			long num = (long)((ulong)z[0] + 1UL);
			z[0] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[1] - 1UL);
			z[1] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				num += (long)((ulong)z[2]);
				z[2] = (uint)num;
				num >>= 32;
			}
			num += (long)((ulong)z[3] + 1UL);
			z[3] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[4] + 1UL);
			z[4] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				Nat.IncAt(12, z, 5);
			}
		}

		// Token: 0x06002461 RID: 9313 RVA: 0x000BA6F8 File Offset: 0x000B96F8
		private static void SubPInvFrom(uint[] z)
		{
			long num = (long)((ulong)z[0] - 1UL);
			z[0] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[1] + 1UL);
			z[1] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				num += (long)((ulong)z[2]);
				z[2] = (uint)num;
				num >>= 32;
			}
			num += (long)((ulong)z[3] - 1UL);
			z[3] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[4] - 1UL);
			z[4] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				Nat.DecAt(12, z, 5);
			}
		}

		// Token: 0x04001532 RID: 5426
		private const uint P11 = 4294967295U;

		// Token: 0x04001533 RID: 5427
		private const uint PExt23 = 4294967295U;

		// Token: 0x04001534 RID: 5428
		internal static readonly uint[] P = new uint[]
		{
			uint.MaxValue, 0U, 0U, uint.MaxValue, 4294967294U, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue,
			uint.MaxValue, uint.MaxValue
		};

		// Token: 0x04001535 RID: 5429
		internal static readonly uint[] PExt = new uint[]
		{
			1U, 4294967294U, 0U, 2U, 0U, 4294967294U, 0U, 2U, 1U, 0U,
			0U, 0U, 4294967294U, 1U, 0U, 4294967294U, 4294967293U, uint.MaxValue, uint.MaxValue, uint.MaxValue,
			uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue
		};

		// Token: 0x04001536 RID: 5430
		private static readonly uint[] PExtInv = new uint[]
		{
			uint.MaxValue, 1U, uint.MaxValue, 4294967293U, uint.MaxValue, 1U, uint.MaxValue, 4294967293U, 4294967294U, uint.MaxValue,
			uint.MaxValue, uint.MaxValue, 1U, 4294967294U, uint.MaxValue, 1U, 2U
		};
	}
}
