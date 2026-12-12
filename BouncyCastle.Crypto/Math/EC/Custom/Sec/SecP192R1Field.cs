using System;
using Org.BouncyCastle.Math.Raw;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004DF RID: 1247
	internal class SecP192R1Field
	{
		// Token: 0x06002320 RID: 8992 RVA: 0x000B4880 File Offset: 0x000B3880
		public static void Add(uint[] x, uint[] y, uint[] z)
		{
			if (Nat192.Add(x, y, z) != 0U || (z[5] == 4294967295U && Nat192.Gte(z, SecP192R1Field.P)))
			{
				SecP192R1Field.AddPInvTo(z);
			}
		}

		// Token: 0x06002321 RID: 8993 RVA: 0x000B48B4 File Offset: 0x000B38B4
		public static void AddExt(uint[] xx, uint[] yy, uint[] zz)
		{
			if ((Nat.Add(12, xx, yy, zz) != 0U || (zz[11] == 4294967295U && Nat.Gte(12, zz, SecP192R1Field.PExt))) && Nat.AddTo(SecP192R1Field.PExtInv.Length, SecP192R1Field.PExtInv, zz) != 0U)
			{
				Nat.IncAt(12, zz, SecP192R1Field.PExtInv.Length);
			}
		}

		// Token: 0x06002322 RID: 8994 RVA: 0x000B490C File Offset: 0x000B390C
		public static void AddOne(uint[] x, uint[] z)
		{
			if (Nat.Inc(6, x, z) != 0U || (z[5] == 4294967295U && Nat192.Gte(z, SecP192R1Field.P)))
			{
				SecP192R1Field.AddPInvTo(z);
			}
		}

		// Token: 0x06002323 RID: 8995 RVA: 0x000B4940 File Offset: 0x000B3940
		public static uint[] FromBigInteger(BigInteger x)
		{
			uint[] array = Nat192.FromBigInteger(x);
			if (array[5] == 4294967295U && Nat192.Gte(array, SecP192R1Field.P))
			{
				Nat192.SubFrom(SecP192R1Field.P, array);
			}
			return array;
		}

		// Token: 0x06002324 RID: 8996 RVA: 0x000B4974 File Offset: 0x000B3974
		public static void Half(uint[] x, uint[] z)
		{
			if ((x[0] & 1U) == 0U)
			{
				Nat.ShiftDownBit(6, x, 0U, z);
				return;
			}
			uint num = Nat192.Add(x, SecP192R1Field.P, z);
			Nat.ShiftDownBit(6, z, num);
		}

		// Token: 0x06002325 RID: 8997 RVA: 0x000B49AC File Offset: 0x000B39AC
		public static void Multiply(uint[] x, uint[] y, uint[] z)
		{
			uint[] array = Nat192.CreateExt();
			Nat192.Mul(x, y, array);
			SecP192R1Field.Reduce(array, z);
		}

		// Token: 0x06002326 RID: 8998 RVA: 0x000B49D0 File Offset: 0x000B39D0
		public static void MultiplyAddToExt(uint[] x, uint[] y, uint[] zz)
		{
			if ((Nat192.MulAddTo(x, y, zz) != 0U || (zz[11] == 4294967295U && Nat.Gte(12, zz, SecP192R1Field.PExt))) && Nat.AddTo(SecP192R1Field.PExtInv.Length, SecP192R1Field.PExtInv, zz) != 0U)
			{
				Nat.IncAt(12, zz, SecP192R1Field.PExtInv.Length);
			}
		}

		// Token: 0x06002327 RID: 8999 RVA: 0x000B4A24 File Offset: 0x000B3A24
		public static void Negate(uint[] x, uint[] z)
		{
			if (Nat192.IsZero(x))
			{
				Nat192.Zero(z);
				return;
			}
			Nat192.Sub(SecP192R1Field.P, x, z);
		}

		// Token: 0x06002328 RID: 9000 RVA: 0x000B4A50 File Offset: 0x000B3A50
		public static void Reduce(uint[] xx, uint[] z)
		{
			ulong num = (ulong)xx[6];
			ulong num2 = (ulong)xx[7];
			ulong num3 = (ulong)xx[8];
			ulong num4 = (ulong)xx[9];
			ulong num5 = (ulong)xx[10];
			ulong num6 = (ulong)xx[11];
			ulong num7 = num + num5;
			ulong num8 = num2 + num6;
			ulong num9 = 0UL;
			num9 += (ulong)xx[0] + num7;
			uint num10 = (uint)num9;
			num9 >>= 32;
			num9 += (ulong)xx[1] + num8;
			z[1] = (uint)num9;
			num9 >>= 32;
			num7 += num3;
			num8 += num4;
			num9 += (ulong)xx[2] + num7;
			ulong num11 = (ulong)((uint)num9);
			num9 >>= 32;
			num9 += (ulong)xx[3] + num8;
			z[3] = (uint)num9;
			num9 >>= 32;
			num7 -= num;
			num8 -= num2;
			num9 += (ulong)xx[4] + num7;
			z[4] = (uint)num9;
			num9 >>= 32;
			num9 += (ulong)xx[5] + num8;
			z[5] = (uint)num9;
			num9 >>= 32;
			num11 += num9;
			num9 += (ulong)num10;
			z[0] = (uint)num9;
			num9 >>= 32;
			if (num9 != 0UL)
			{
				num9 += (ulong)z[1];
				z[1] = (uint)num9;
				num11 += num9 >> 32;
			}
			z[2] = (uint)num11;
			num9 = num11 >> 32;
			if ((num9 != 0UL && Nat.IncAt(6, z, 3) != 0U) || (z[5] == 4294967295U && Nat192.Gte(z, SecP192R1Field.P)))
			{
				SecP192R1Field.AddPInvTo(z);
			}
		}

		// Token: 0x06002329 RID: 9001 RVA: 0x000B4BB0 File Offset: 0x000B3BB0
		public static void Reduce32(uint x, uint[] z)
		{
			ulong num = 0UL;
			if (x != 0U)
			{
				num += (ulong)z[0] + (ulong)x;
				z[0] = (uint)num;
				num >>= 32;
				if (num != 0UL)
				{
					num += (ulong)z[1];
					z[1] = (uint)num;
					num >>= 32;
				}
				num += (ulong)z[2] + (ulong)x;
				z[2] = (uint)num;
				num >>= 32;
			}
			if ((num != 0UL && Nat.IncAt(6, z, 3) != 0U) || (z[5] == 4294967295U && Nat192.Gte(z, SecP192R1Field.P)))
			{
				SecP192R1Field.AddPInvTo(z);
			}
		}

		// Token: 0x0600232A RID: 9002 RVA: 0x000B4C2C File Offset: 0x000B3C2C
		public static void Square(uint[] x, uint[] z)
		{
			uint[] array = Nat192.CreateExt();
			Nat192.Square(x, array);
			SecP192R1Field.Reduce(array, z);
		}

		// Token: 0x0600232B RID: 9003 RVA: 0x000B4C50 File Offset: 0x000B3C50
		public static void SquareN(uint[] x, int n, uint[] z)
		{
			uint[] array = Nat192.CreateExt();
			Nat192.Square(x, array);
			SecP192R1Field.Reduce(array, z);
			while (--n > 0)
			{
				Nat192.Square(z, array);
				SecP192R1Field.Reduce(array, z);
			}
		}

		// Token: 0x0600232C RID: 9004 RVA: 0x000B4C8C File Offset: 0x000B3C8C
		public static void Subtract(uint[] x, uint[] y, uint[] z)
		{
			int num = Nat192.Sub(x, y, z);
			if (num != 0)
			{
				SecP192R1Field.SubPInvFrom(z);
			}
		}

		// Token: 0x0600232D RID: 9005 RVA: 0x000B4CAC File Offset: 0x000B3CAC
		public static void SubtractExt(uint[] xx, uint[] yy, uint[] zz)
		{
			int num = Nat.Sub(12, xx, yy, zz);
			if (num != 0 && Nat.SubFrom(SecP192R1Field.PExtInv.Length, SecP192R1Field.PExtInv, zz) != 0)
			{
				Nat.DecAt(12, zz, SecP192R1Field.PExtInv.Length);
			}
		}

		// Token: 0x0600232E RID: 9006 RVA: 0x000B4CEC File Offset: 0x000B3CEC
		public static void Twice(uint[] x, uint[] z)
		{
			if (Nat.ShiftUpBit(6, x, 0U, z) != 0U || (z[5] == 4294967295U && Nat192.Gte(z, SecP192R1Field.P)))
			{
				SecP192R1Field.AddPInvTo(z);
			}
		}

		// Token: 0x0600232F RID: 9007 RVA: 0x000B4D20 File Offset: 0x000B3D20
		private static void AddPInvTo(uint[] z)
		{
			long num = (long)((ulong)z[0] + 1UL);
			z[0] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				num += (long)((ulong)z[1]);
				z[1] = (uint)num;
				num >>= 32;
			}
			num += (long)((ulong)z[2] + 1UL);
			z[2] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				Nat.IncAt(6, z, 3);
			}
		}

		// Token: 0x06002330 RID: 9008 RVA: 0x000B4D78 File Offset: 0x000B3D78
		private static void SubPInvFrom(uint[] z)
		{
			long num = (long)((ulong)z[0] - 1UL);
			z[0] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				num += (long)((ulong)z[1]);
				z[1] = (uint)num;
				num >>= 32;
			}
			num += (long)((ulong)z[2] - 1UL);
			z[2] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				Nat.DecAt(6, z, 3);
			}
		}

		// Token: 0x040014FE RID: 5374
		private const uint P5 = 4294967295U;

		// Token: 0x040014FF RID: 5375
		private const uint PExt11 = 4294967295U;

		// Token: 0x04001500 RID: 5376
		internal static readonly uint[] P = new uint[] { uint.MaxValue, uint.MaxValue, 4294967294U, uint.MaxValue, uint.MaxValue, uint.MaxValue };

		// Token: 0x04001501 RID: 5377
		internal static readonly uint[] PExt = new uint[]
		{
			1U, 0U, 2U, 0U, 1U, 0U, 4294967294U, uint.MaxValue, 4294967293U, uint.MaxValue,
			uint.MaxValue, uint.MaxValue
		};

		// Token: 0x04001502 RID: 5378
		private static readonly uint[] PExtInv = new uint[] { uint.MaxValue, uint.MaxValue, 4294967293U, uint.MaxValue, 4294967294U, uint.MaxValue, 1U, 0U, 2U };
	}
}
