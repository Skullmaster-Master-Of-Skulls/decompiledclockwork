using System;
using Org.BouncyCastle.Math.Raw;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004CD RID: 1229
	internal class SecP128R1Field
	{
		// Token: 0x0600221F RID: 8735 RVA: 0x000AFFC0 File Offset: 0x000AEFC0
		public static void Add(uint[] x, uint[] y, uint[] z)
		{
			if (Nat128.Add(x, y, z) != 0U || (z[3] == 4294967293U && Nat128.Gte(z, SecP128R1Field.P)))
			{
				SecP128R1Field.AddPInvTo(z);
			}
		}

		// Token: 0x06002220 RID: 8736 RVA: 0x000AFFF4 File Offset: 0x000AEFF4
		public static void AddExt(uint[] xx, uint[] yy, uint[] zz)
		{
			if (Nat256.Add(xx, yy, zz) != 0U || (zz[7] == 4294967292U && Nat256.Gte(zz, SecP128R1Field.PExt)))
			{
				Nat.AddTo(SecP128R1Field.PExtInv.Length, SecP128R1Field.PExtInv, zz);
			}
		}

		// Token: 0x06002221 RID: 8737 RVA: 0x000B0034 File Offset: 0x000AF034
		public static void AddOne(uint[] x, uint[] z)
		{
			if (Nat.Inc(4, x, z) != 0U || (z[3] == 4294967293U && Nat128.Gte(z, SecP128R1Field.P)))
			{
				SecP128R1Field.AddPInvTo(z);
			}
		}

		// Token: 0x06002222 RID: 8738 RVA: 0x000B0068 File Offset: 0x000AF068
		public static uint[] FromBigInteger(BigInteger x)
		{
			uint[] array = Nat128.FromBigInteger(x);
			if (array[3] == 4294967293U && Nat128.Gte(array, SecP128R1Field.P))
			{
				Nat128.SubFrom(SecP128R1Field.P, array);
			}
			return array;
		}

		// Token: 0x06002223 RID: 8739 RVA: 0x000B00A0 File Offset: 0x000AF0A0
		public static void Half(uint[] x, uint[] z)
		{
			if ((x[0] & 1U) == 0U)
			{
				Nat.ShiftDownBit(4, x, 0U, z);
				return;
			}
			uint num = Nat128.Add(x, SecP128R1Field.P, z);
			Nat.ShiftDownBit(4, z, num);
		}

		// Token: 0x06002224 RID: 8740 RVA: 0x000B00D8 File Offset: 0x000AF0D8
		public static void Multiply(uint[] x, uint[] y, uint[] z)
		{
			uint[] array = Nat128.CreateExt();
			Nat128.Mul(x, y, array);
			SecP128R1Field.Reduce(array, z);
		}

		// Token: 0x06002225 RID: 8741 RVA: 0x000B00FC File Offset: 0x000AF0FC
		public static void MultiplyAddToExt(uint[] x, uint[] y, uint[] zz)
		{
			if (Nat128.MulAddTo(x, y, zz) != 0U || (zz[7] == 4294967292U && Nat256.Gte(zz, SecP128R1Field.PExt)))
			{
				Nat.AddTo(SecP128R1Field.PExtInv.Length, SecP128R1Field.PExtInv, zz);
			}
		}

		// Token: 0x06002226 RID: 8742 RVA: 0x000B013C File Offset: 0x000AF13C
		public static void Negate(uint[] x, uint[] z)
		{
			if (Nat128.IsZero(x))
			{
				Nat128.Zero(z);
				return;
			}
			Nat128.Sub(SecP128R1Field.P, x, z);
		}

		// Token: 0x06002227 RID: 8743 RVA: 0x000B0168 File Offset: 0x000AF168
		public static void Reduce(uint[] xx, uint[] z)
		{
			ulong num = (ulong)xx[0];
			ulong num2 = (ulong)xx[1];
			ulong num3 = (ulong)xx[2];
			ulong num4 = (ulong)xx[3];
			ulong num5 = (ulong)xx[4];
			ulong num6 = (ulong)xx[5];
			ulong num7 = (ulong)xx[6];
			ulong num8 = (ulong)xx[7];
			num4 += num8;
			num7 += num8 << 1;
			num3 += num7;
			num6 += num7 << 1;
			num2 += num6;
			num5 += num6 << 1;
			num += num5;
			num4 += num5 << 1;
			z[0] = (uint)num;
			num2 += num >> 32;
			z[1] = (uint)num2;
			num3 += num2 >> 32;
			z[2] = (uint)num3;
			num4 += num3 >> 32;
			z[3] = (uint)num4;
			SecP128R1Field.Reduce32((uint)(num4 >> 32), z);
		}

		// Token: 0x06002228 RID: 8744 RVA: 0x000B020C File Offset: 0x000AF20C
		public static void Reduce32(uint x, uint[] z)
		{
			while (x != 0U)
			{
				ulong num = (ulong)x;
				ulong num2 = (ulong)z[0] + num;
				z[0] = (uint)num2;
				num2 >>= 32;
				if (num2 != 0UL)
				{
					num2 += (ulong)z[1];
					z[1] = (uint)num2;
					num2 >>= 32;
					num2 += (ulong)z[2];
					z[2] = (uint)num2;
					num2 >>= 32;
				}
				num2 += (ulong)z[3] + (num << 1);
				z[3] = (uint)num2;
				num2 >>= 32;
				x = (uint)num2;
			}
		}

		// Token: 0x06002229 RID: 8745 RVA: 0x000B0274 File Offset: 0x000AF274
		public static void Square(uint[] x, uint[] z)
		{
			uint[] array = Nat128.CreateExt();
			Nat128.Square(x, array);
			SecP128R1Field.Reduce(array, z);
		}

		// Token: 0x0600222A RID: 8746 RVA: 0x000B0298 File Offset: 0x000AF298
		public static void SquareN(uint[] x, int n, uint[] z)
		{
			uint[] array = Nat128.CreateExt();
			Nat128.Square(x, array);
			SecP128R1Field.Reduce(array, z);
			while (--n > 0)
			{
				Nat128.Square(z, array);
				SecP128R1Field.Reduce(array, z);
			}
		}

		// Token: 0x0600222B RID: 8747 RVA: 0x000B02D4 File Offset: 0x000AF2D4
		public static void Subtract(uint[] x, uint[] y, uint[] z)
		{
			int num = Nat128.Sub(x, y, z);
			if (num != 0)
			{
				SecP128R1Field.SubPInvFrom(z);
			}
		}

		// Token: 0x0600222C RID: 8748 RVA: 0x000B02F4 File Offset: 0x000AF2F4
		public static void SubtractExt(uint[] xx, uint[] yy, uint[] zz)
		{
			int num = Nat.Sub(10, xx, yy, zz);
			if (num != 0)
			{
				Nat.SubFrom(SecP128R1Field.PExtInv.Length, SecP128R1Field.PExtInv, zz);
			}
		}

		// Token: 0x0600222D RID: 8749 RVA: 0x000B0324 File Offset: 0x000AF324
		public static void Twice(uint[] x, uint[] z)
		{
			if (Nat.ShiftUpBit(4, x, 0U, z) != 0U || (z[3] == 4294967293U && Nat128.Gte(z, SecP128R1Field.P)))
			{
				SecP128R1Field.AddPInvTo(z);
			}
		}

		// Token: 0x0600222E RID: 8750 RVA: 0x000B0358 File Offset: 0x000AF358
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
				num += (long)((ulong)z[2]);
				z[2] = (uint)num;
				num >>= 32;
			}
			num += (long)((ulong)z[3] + 2UL);
			z[3] = (uint)num;
		}

		// Token: 0x0600222F RID: 8751 RVA: 0x000B03B0 File Offset: 0x000AF3B0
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
				num += (long)((ulong)z[2]);
				z[2] = (uint)num;
				num >>= 32;
			}
			num += (long)((ulong)z[3] - 2UL);
			z[3] = (uint)num;
		}

		// Token: 0x040014D0 RID: 5328
		private const uint P3 = 4294967293U;

		// Token: 0x040014D1 RID: 5329
		private const uint PExt7 = 4294967292U;

		// Token: 0x040014D2 RID: 5330
		internal static readonly uint[] P = new uint[] { uint.MaxValue, uint.MaxValue, uint.MaxValue, 4294967293U };

		// Token: 0x040014D3 RID: 5331
		internal static readonly uint[] PExt = new uint[] { 1U, 0U, 0U, 4U, 4294967294U, uint.MaxValue, 3U, 4294967292U };

		// Token: 0x040014D4 RID: 5332
		private static readonly uint[] PExtInv = new uint[] { uint.MaxValue, uint.MaxValue, uint.MaxValue, 4294967291U, 1U, 0U, 4294967292U, 3U };
	}
}
