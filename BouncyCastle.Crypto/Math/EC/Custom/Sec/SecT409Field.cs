using System;
using Org.BouncyCastle.Math.Raw;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x02000526 RID: 1318
	internal class SecT409Field
	{
		// Token: 0x0600278E RID: 10126 RVA: 0x000C95D0 File Offset: 0x000C85D0
		public static void Add(ulong[] x, ulong[] y, ulong[] z)
		{
			z[0] = x[0] ^ y[0];
			z[1] = x[1] ^ y[1];
			z[2] = x[2] ^ y[2];
			z[3] = x[3] ^ y[3];
			z[4] = x[4] ^ y[4];
			z[5] = x[5] ^ y[5];
			z[6] = x[6] ^ y[6];
		}

		// Token: 0x0600278F RID: 10127 RVA: 0x000C9624 File Offset: 0x000C8624
		public static void AddExt(ulong[] xx, ulong[] yy, ulong[] zz)
		{
			for (int i = 0; i < 13; i++)
			{
				zz[i] = xx[i] ^ yy[i];
			}
		}

		// Token: 0x06002790 RID: 10128 RVA: 0x000C9648 File Offset: 0x000C8648
		public static void AddOne(ulong[] x, ulong[] z)
		{
			z[0] = x[0] ^ 1UL;
			z[1] = x[1];
			z[2] = x[2];
			z[3] = x[3];
			z[4] = x[4];
			z[5] = x[5];
			z[6] = x[6];
		}

		// Token: 0x06002791 RID: 10129 RVA: 0x000C9684 File Offset: 0x000C8684
		public static ulong[] FromBigInteger(BigInteger x)
		{
			ulong[] array = Nat448.FromBigInteger64(x);
			SecT409Field.Reduce39(array, 0);
			return array;
		}

		// Token: 0x06002792 RID: 10130 RVA: 0x000C96A0 File Offset: 0x000C86A0
		public static void Invert(ulong[] x, ulong[] z)
		{
			if (Nat448.IsZero64(x))
			{
				throw new InvalidOperationException();
			}
			ulong[] array = Nat448.Create64();
			ulong[] array2 = Nat448.Create64();
			ulong[] array3 = Nat448.Create64();
			SecT409Field.Square(x, array);
			SecT409Field.SquareN(array, 1, array2);
			SecT409Field.Multiply(array, array2, array);
			SecT409Field.SquareN(array2, 1, array2);
			SecT409Field.Multiply(array, array2, array);
			SecT409Field.SquareN(array, 3, array2);
			SecT409Field.Multiply(array, array2, array);
			SecT409Field.SquareN(array, 6, array2);
			SecT409Field.Multiply(array, array2, array);
			SecT409Field.SquareN(array, 12, array2);
			SecT409Field.Multiply(array, array2, array3);
			SecT409Field.SquareN(array3, 24, array);
			SecT409Field.SquareN(array, 24, array2);
			SecT409Field.Multiply(array, array2, array);
			SecT409Field.SquareN(array, 48, array2);
			SecT409Field.Multiply(array, array2, array);
			SecT409Field.SquareN(array, 96, array2);
			SecT409Field.Multiply(array, array2, array);
			SecT409Field.SquareN(array, 192, array2);
			SecT409Field.Multiply(array, array2, array);
			SecT409Field.Multiply(array, array3, z);
		}

		// Token: 0x06002793 RID: 10131 RVA: 0x000C9780 File Offset: 0x000C8780
		public static void Multiply(ulong[] x, ulong[] y, ulong[] z)
		{
			ulong[] array = Nat448.CreateExt64();
			SecT409Field.ImplMultiply(x, y, array);
			SecT409Field.Reduce(array, z);
		}

		// Token: 0x06002794 RID: 10132 RVA: 0x000C97A4 File Offset: 0x000C87A4
		public static void MultiplyAddToExt(ulong[] x, ulong[] y, ulong[] zz)
		{
			ulong[] array = Nat448.CreateExt64();
			SecT409Field.ImplMultiply(x, y, array);
			SecT409Field.AddExt(zz, array, zz);
		}

		// Token: 0x06002795 RID: 10133 RVA: 0x000C97C8 File Offset: 0x000C87C8
		public static void Reduce(ulong[] xx, ulong[] z)
		{
			ulong num = xx[0];
			ulong num2 = xx[1];
			ulong num3 = xx[2];
			ulong num4 = xx[3];
			ulong num5 = xx[4];
			ulong num6 = xx[5];
			ulong num7 = xx[6];
			ulong num8 = xx[7];
			ulong num9 = xx[12];
			num6 ^= num9 << 39;
			num7 ^= (num9 >> 25) ^ (num9 << 62);
			num8 ^= num9 >> 2;
			num9 = xx[11];
			num5 ^= num9 << 39;
			num6 ^= (num9 >> 25) ^ (num9 << 62);
			num7 ^= num9 >> 2;
			num9 = xx[10];
			num4 ^= num9 << 39;
			num5 ^= (num9 >> 25) ^ (num9 << 62);
			num6 ^= num9 >> 2;
			num9 = xx[9];
			num3 ^= num9 << 39;
			num4 ^= (num9 >> 25) ^ (num9 << 62);
			num5 ^= num9 >> 2;
			num9 = xx[8];
			num2 ^= num9 << 39;
			num3 ^= (num9 >> 25) ^ (num9 << 62);
			num4 ^= num9 >> 2;
			num9 = num8;
			num ^= num9 << 39;
			num2 ^= (num9 >> 25) ^ (num9 << 62);
			num3 ^= num9 >> 2;
			ulong num10 = num7 >> 25;
			z[0] = num ^ num10;
			z[1] = num2 ^ (num10 << 23);
			z[2] = num3;
			z[3] = num4;
			z[4] = num5;
			z[5] = num6;
			z[6] = num7 & 33554431UL;
		}

		// Token: 0x06002796 RID: 10134 RVA: 0x000C9910 File Offset: 0x000C8910
		public static void Reduce39(ulong[] z, int zOff)
		{
			ulong num = z[zOff + 6];
			ulong num2 = num >> 25;
			z[zOff] ^= num2;
			IntPtr intPtr;
			z[(int)(intPtr = (IntPtr)(zOff + 1))] = z[(int)intPtr] ^ (num2 << 23);
			z[zOff + 6] = num & 33554431UL;
		}

		// Token: 0x06002797 RID: 10135 RVA: 0x000C9954 File Offset: 0x000C8954
		public static void Sqrt(ulong[] x, ulong[] z)
		{
			ulong num = Interleave.Unshuffle(x[0]);
			ulong num2 = Interleave.Unshuffle(x[1]);
			ulong num3 = (num & (ulong)(-1)) | (num2 << 32);
			ulong num4 = (num >> 32) | (num2 & 18446744069414584320UL);
			num = Interleave.Unshuffle(x[2]);
			num2 = Interleave.Unshuffle(x[3]);
			ulong num5 = (num & (ulong)(-1)) | (num2 << 32);
			ulong num6 = (num >> 32) | (num2 & 18446744069414584320UL);
			num = Interleave.Unshuffle(x[4]);
			num2 = Interleave.Unshuffle(x[5]);
			ulong num7 = (num & (ulong)(-1)) | (num2 << 32);
			ulong num8 = (num >> 32) | (num2 & 18446744069414584320UL);
			num = Interleave.Unshuffle(x[6]);
			ulong num9 = num & (ulong)(-1);
			ulong num10 = num >> 32;
			z[0] = num3 ^ (num4 << 44);
			z[1] = num5 ^ (num6 << 44) ^ (num4 >> 20);
			z[2] = num7 ^ (num8 << 44) ^ (num6 >> 20);
			z[3] = num9 ^ (num10 << 44) ^ (num8 >> 20) ^ (num4 << 13);
			z[4] = (num10 >> 20) ^ (num6 << 13) ^ (num4 >> 51);
			z[5] = (num8 << 13) ^ (num6 >> 51);
			z[6] = (num10 << 13) ^ (num8 >> 51);
		}

		// Token: 0x06002798 RID: 10136 RVA: 0x000C9A70 File Offset: 0x000C8A70
		public static void Square(ulong[] x, ulong[] z)
		{
			ulong[] array = Nat.Create64(13);
			SecT409Field.ImplSquare(x, array);
			SecT409Field.Reduce(array, z);
		}

		// Token: 0x06002799 RID: 10137 RVA: 0x000C9A94 File Offset: 0x000C8A94
		public static void SquareAddToExt(ulong[] x, ulong[] zz)
		{
			ulong[] array = Nat.Create64(13);
			SecT409Field.ImplSquare(x, array);
			SecT409Field.AddExt(zz, array, zz);
		}

		// Token: 0x0600279A RID: 10138 RVA: 0x000C9AB8 File Offset: 0x000C8AB8
		public static void SquareN(ulong[] x, int n, ulong[] z)
		{
			ulong[] array = Nat.Create64(13);
			SecT409Field.ImplSquare(x, array);
			SecT409Field.Reduce(array, z);
			while (--n > 0)
			{
				SecT409Field.ImplSquare(z, array);
				SecT409Field.Reduce(array, z);
			}
		}

		// Token: 0x0600279B RID: 10139 RVA: 0x000C9AF4 File Offset: 0x000C8AF4
		public static uint Trace(ulong[] x)
		{
			return (uint)x[0] & 1U;
		}

		// Token: 0x0600279C RID: 10140 RVA: 0x000C9B08 File Offset: 0x000C8B08
		protected static void ImplCompactExt(ulong[] zz)
		{
			ulong num = zz[0];
			ulong num2 = zz[1];
			ulong num3 = zz[2];
			ulong num4 = zz[3];
			ulong num5 = zz[4];
			ulong num6 = zz[5];
			ulong num7 = zz[6];
			ulong num8 = zz[7];
			ulong num9 = zz[8];
			ulong num10 = zz[9];
			ulong num11 = zz[10];
			ulong num12 = zz[11];
			ulong num13 = zz[12];
			ulong num14 = zz[13];
			zz[0] = num ^ (num2 << 59);
			zz[1] = (num2 >> 5) ^ (num3 << 54);
			zz[2] = (num3 >> 10) ^ (num4 << 49);
			zz[3] = (num4 >> 15) ^ (num5 << 44);
			zz[4] = (num5 >> 20) ^ (num6 << 39);
			zz[5] = (num6 >> 25) ^ (num7 << 34);
			zz[6] = (num7 >> 30) ^ (num8 << 29);
			zz[7] = (num8 >> 35) ^ (num9 << 24);
			zz[8] = (num9 >> 40) ^ (num10 << 19);
			zz[9] = (num10 >> 45) ^ (num11 << 14);
			zz[10] = (num11 >> 50) ^ (num12 << 9);
			zz[11] = (num12 >> 55) ^ (num13 << 4) ^ (num14 << 63);
			zz[12] = (num13 >> 60) ^ (num14 >> 1);
			zz[13] = 0UL;
		}

		// Token: 0x0600279D RID: 10141 RVA: 0x000C9C18 File Offset: 0x000C8C18
		protected static void ImplExpand(ulong[] x, ulong[] z)
		{
			ulong num = x[0];
			ulong num2 = x[1];
			ulong num3 = x[2];
			ulong num4 = x[3];
			ulong num5 = x[4];
			ulong num6 = x[5];
			ulong num7 = x[6];
			z[0] = num & 576460752303423487UL;
			z[1] = ((num >> 59) ^ (num2 << 5)) & 576460752303423487UL;
			z[2] = ((num2 >> 54) ^ (num3 << 10)) & 576460752303423487UL;
			z[3] = ((num3 >> 49) ^ (num4 << 15)) & 576460752303423487UL;
			z[4] = ((num4 >> 44) ^ (num5 << 20)) & 576460752303423487UL;
			z[5] = ((num5 >> 39) ^ (num6 << 25)) & 576460752303423487UL;
			z[6] = (num6 >> 34) ^ (num7 << 30);
		}

		// Token: 0x0600279E RID: 10142 RVA: 0x000C9CD0 File Offset: 0x000C8CD0
		protected static void ImplMultiply(ulong[] x, ulong[] y, ulong[] zz)
		{
			ulong[] array = new ulong[7];
			ulong[] array2 = new ulong[7];
			SecT409Field.ImplExpand(x, array);
			SecT409Field.ImplExpand(y, array2);
			for (int i = 0; i < 7; i++)
			{
				SecT409Field.ImplMulwAcc(array, array2[i], zz, i);
			}
			SecT409Field.ImplCompactExt(zz);
		}

		// Token: 0x0600279F RID: 10143 RVA: 0x000C9D18 File Offset: 0x000C8D18
		protected static void ImplMulwAcc(ulong[] xs, ulong y, ulong[] z, int zOff)
		{
			ulong[] array = new ulong[8];
			array[1] = y;
			array[2] = array[1] << 1;
			array[3] = array[2] ^ y;
			array[4] = array[2] << 1;
			array[5] = array[4] ^ y;
			array[6] = array[3] << 1;
			array[7] = array[6] ^ y;
			for (int i = 0; i < 7; i++)
			{
				ulong num = xs[i];
				uint num2 = (uint)num;
				ulong num3 = 0UL;
				ulong num4 = array[(int)((UIntPtr)(num2 & 7U))] ^ (array[(int)((UIntPtr)((num2 >> 3) & 7U))] << 3);
				int num5 = 54;
				do
				{
					num2 = (uint)(num >> num5);
					ulong num6 = array[(int)((UIntPtr)(num2 & 7U))] ^ (array[(int)((UIntPtr)((num2 >> 3) & 7U))] << 3);
					num4 ^= num6 << num5;
					num3 ^= num6 >> -num5;
				}
				while ((num5 -= 6) > 0);
				IntPtr intPtr;
				z[(int)(intPtr = (IntPtr)(zOff + i))] = z[(int)intPtr] ^ (num4 & 576460752303423487UL);
				z[(int)(intPtr = (IntPtr)(zOff + i + 1))] = z[(int)intPtr] ^ ((num4 >> 59) ^ (num3 << 5));
			}
		}

		// Token: 0x060027A0 RID: 10144 RVA: 0x000C9E10 File Offset: 0x000C8E10
		protected static void ImplSquare(ulong[] x, ulong[] zz)
		{
			for (int i = 0; i < 6; i++)
			{
				Interleave.Expand64To128(x[i], zz, i << 1);
			}
			zz[12] = Interleave.Expand32to64((uint)x[6]);
		}

		// Token: 0x04001575 RID: 5493
		private const ulong M25 = 33554431UL;

		// Token: 0x04001576 RID: 5494
		private const ulong M59 = 576460752303423487UL;
	}
}
