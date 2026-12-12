using System;
using Org.BouncyCastle.Math.Raw;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x020004F7 RID: 1271
	internal class SecP521R1Field
	{
		// Token: 0x0600248E RID: 9358 RVA: 0x000BB508 File Offset: 0x000BA508
		public static void Add(uint[] x, uint[] y, uint[] z)
		{
			uint num = Nat.Add(16, x, y, z) + x[16] + y[16];
			if (num > 511U || (num == 511U && Nat.Eq(16, z, SecP521R1Field.P)))
			{
				num += Nat.Inc(16, z);
				num &= 511U;
			}
			z[16] = num;
		}

		// Token: 0x0600248F RID: 9359 RVA: 0x000BB564 File Offset: 0x000BA564
		public static void AddOne(uint[] x, uint[] z)
		{
			uint num = Nat.Inc(16, x, z) + x[16];
			if (num > 511U || (num == 511U && Nat.Eq(16, z, SecP521R1Field.P)))
			{
				num += Nat.Inc(16, z);
				num &= 511U;
			}
			z[16] = num;
		}

		// Token: 0x06002490 RID: 9360 RVA: 0x000BB5B8 File Offset: 0x000BA5B8
		public static uint[] FromBigInteger(BigInteger x)
		{
			uint[] array = Nat.FromBigInteger(521, x);
			if (Nat.Eq(17, array, SecP521R1Field.P))
			{
				Nat.Zero(17, array);
			}
			return array;
		}

		// Token: 0x06002491 RID: 9361 RVA: 0x000BB5EC File Offset: 0x000BA5EC
		public static void Half(uint[] x, uint[] z)
		{
			uint num = x[16];
			uint num2 = Nat.ShiftDownBit(16, x, num, z);
			z[16] = (num >> 1) | (num2 >> 23);
		}

		// Token: 0x06002492 RID: 9362 RVA: 0x000BB618 File Offset: 0x000BA618
		public static void Multiply(uint[] x, uint[] y, uint[] z)
		{
			uint[] array = Nat.Create(33);
			SecP521R1Field.ImplMultiply(x, y, array);
			SecP521R1Field.Reduce(array, z);
		}

		// Token: 0x06002493 RID: 9363 RVA: 0x000BB63C File Offset: 0x000BA63C
		public static void Negate(uint[] x, uint[] z)
		{
			if (Nat.IsZero(17, x))
			{
				Nat.Zero(17, z);
				return;
			}
			Nat.Sub(17, SecP521R1Field.P, x, z);
		}

		// Token: 0x06002494 RID: 9364 RVA: 0x000BB66C File Offset: 0x000BA66C
		public static void Reduce(uint[] xx, uint[] z)
		{
			uint num = xx[32];
			uint num2 = Nat.ShiftDownBits(16, xx, 16, 9, num, z, 0) >> 23;
			num2 += num >> 9;
			num2 += Nat.AddTo(16, xx, z);
			if (num2 > 511U || (num2 == 511U && Nat.Eq(16, z, SecP521R1Field.P)))
			{
				num2 += Nat.Inc(16, z);
				num2 &= 511U;
			}
			z[16] = num2;
		}

		// Token: 0x06002495 RID: 9365 RVA: 0x000BB6DC File Offset: 0x000BA6DC
		public static void Reduce23(uint[] z)
		{
			uint num = z[16];
			uint num2 = Nat.AddWordTo(16, num >> 9, z) + (num & 511U);
			if (num2 > 511U || (num2 == 511U && Nat.Eq(16, z, SecP521R1Field.P)))
			{
				num2 += Nat.Inc(16, z);
				num2 &= 511U;
			}
			z[16] = num2;
		}

		// Token: 0x06002496 RID: 9366 RVA: 0x000BB73C File Offset: 0x000BA73C
		public static void Square(uint[] x, uint[] z)
		{
			uint[] array = Nat.Create(33);
			SecP521R1Field.ImplSquare(x, array);
			SecP521R1Field.Reduce(array, z);
		}

		// Token: 0x06002497 RID: 9367 RVA: 0x000BB760 File Offset: 0x000BA760
		public static void SquareN(uint[] x, int n, uint[] z)
		{
			uint[] array = Nat.Create(33);
			SecP521R1Field.ImplSquare(x, array);
			SecP521R1Field.Reduce(array, z);
			while (--n > 0)
			{
				SecP521R1Field.ImplSquare(z, array);
				SecP521R1Field.Reduce(array, z);
			}
		}

		// Token: 0x06002498 RID: 9368 RVA: 0x000BB79C File Offset: 0x000BA79C
		public static void Subtract(uint[] x, uint[] y, uint[] z)
		{
			int num = Nat.Sub(16, x, y, z) + (int)(x[16] - y[16]);
			if (num < 0)
			{
				num += Nat.Dec(16, z);
				num &= 511;
			}
			z[16] = (uint)num;
		}

		// Token: 0x06002499 RID: 9369 RVA: 0x000BB7DC File Offset: 0x000BA7DC
		public static void Twice(uint[] x, uint[] z)
		{
			uint num = x[16];
			uint num2 = Nat.ShiftUpBit(16, x, num << 23, z) | (num << 1);
			z[16] = num2 & 511U;
		}

		// Token: 0x0600249A RID: 9370 RVA: 0x000BB80C File Offset: 0x000BA80C
		protected static void ImplMultiply(uint[] x, uint[] y, uint[] zz)
		{
			Nat512.Mul(x, y, zz);
			uint num = x[16];
			uint num2 = y[16];
			zz[32] = Nat.Mul31BothAdd(16, num, y, num2, x, zz, 16) + num * num2;
		}

		// Token: 0x0600249B RID: 9371 RVA: 0x000BB844 File Offset: 0x000BA844
		protected static void ImplSquare(uint[] x, uint[] zz)
		{
			Nat512.Square(x, zz);
			uint num = x[16];
			zz[32] = Nat.MulWordAddTo(16, num << 1, x, 0, zz, 16) + num * num;
		}

		// Token: 0x0400153C RID: 5436
		private const int P16 = 511;

		// Token: 0x0400153D RID: 5437
		internal static readonly uint[] P = new uint[]
		{
			uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue,
			uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue, uint.MaxValue, 511U
		};
	}
}
