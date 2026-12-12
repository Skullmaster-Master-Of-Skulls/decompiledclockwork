using System;
using Org.BouncyCastle.Crypto.Utilities;

namespace Org.BouncyCastle.Crypto.Modes.Gcm
{
	// Token: 0x0200036E RID: 878
	internal abstract class GcmUtilities
	{
		// Token: 0x0600178B RID: 6027 RVA: 0x00086300 File Offset: 0x00085300
		private static uint[] GenerateLookup()
		{
			uint[] array = new uint[256];
			for (int i = 0; i < 256; i++)
			{
				uint num = 0U;
				for (int j = 7; j >= 0; j--)
				{
					if ((i & (1 << j)) != 0)
					{
						num ^= 3774873600U >> 7 - j;
					}
				}
				array[i] = num;
			}
			return array;
		}

		// Token: 0x0600178C RID: 6028 RVA: 0x00086354 File Offset: 0x00085354
		internal static byte[] OneAsBytes()
		{
			byte[] array = new byte[16];
			array[0] = 128;
			return array;
		}

		// Token: 0x0600178D RID: 6029 RVA: 0x00086374 File Offset: 0x00085374
		internal static uint[] OneAsUints()
		{
			uint[] array = new uint[4];
			array[0] = 2147483648U;
			return array;
		}

		// Token: 0x0600178E RID: 6030 RVA: 0x00086394 File Offset: 0x00085394
		internal static ulong[] OneAsUlongs()
		{
			ulong[] array = new ulong[2];
			array[0] = 9223372036854775808UL;
			return array;
		}

		// Token: 0x0600178F RID: 6031 RVA: 0x000863B8 File Offset: 0x000853B8
		internal static byte[] AsBytes(uint[] x)
		{
			return Pack.UInt32_To_BE(x);
		}

		// Token: 0x06001790 RID: 6032 RVA: 0x000863CC File Offset: 0x000853CC
		internal static void AsBytes(uint[] x, byte[] z)
		{
			Pack.UInt32_To_BE(x, z, 0);
		}

		// Token: 0x06001791 RID: 6033 RVA: 0x000863E4 File Offset: 0x000853E4
		internal static byte[] AsBytes(ulong[] x)
		{
			byte[] array = new byte[16];
			Pack.UInt64_To_BE(x, array, 0);
			return array;
		}

		// Token: 0x06001792 RID: 6034 RVA: 0x00086404 File Offset: 0x00085404
		internal static void AsBytes(ulong[] x, byte[] z)
		{
			Pack.UInt64_To_BE(x, z, 0);
		}

		// Token: 0x06001793 RID: 6035 RVA: 0x0008641C File Offset: 0x0008541C
		internal static uint[] AsUints(byte[] bs)
		{
			uint[] array = new uint[4];
			Pack.BE_To_UInt32(bs, 0, array);
			return array;
		}

		// Token: 0x06001794 RID: 6036 RVA: 0x0008643C File Offset: 0x0008543C
		internal static void AsUints(byte[] bs, uint[] output)
		{
			Pack.BE_To_UInt32(bs, 0, output);
		}

		// Token: 0x06001795 RID: 6037 RVA: 0x00086454 File Offset: 0x00085454
		internal static ulong[] AsUlongs(byte[] x)
		{
			ulong[] array = new ulong[2];
			Pack.BE_To_UInt64(x, 0, array);
			return array;
		}

		// Token: 0x06001796 RID: 6038 RVA: 0x00086474 File Offset: 0x00085474
		public static void AsUlongs(byte[] x, ulong[] z)
		{
			Pack.BE_To_UInt64(x, 0, z);
		}

		// Token: 0x06001797 RID: 6039 RVA: 0x0008648C File Offset: 0x0008548C
		internal static void Multiply(byte[] x, byte[] y)
		{
			uint[] array = GcmUtilities.AsUints(x);
			uint[] array2 = GcmUtilities.AsUints(y);
			GcmUtilities.Multiply(array, array2);
			GcmUtilities.AsBytes(array, x);
		}

		// Token: 0x06001798 RID: 6040 RVA: 0x000864B8 File Offset: 0x000854B8
		internal static void Multiply(uint[] x, uint[] y)
		{
			uint num = x[0];
			uint num2 = x[1];
			uint num3 = x[2];
			uint num4 = x[3];
			uint num5 = 0U;
			uint num6 = 0U;
			uint num7 = 0U;
			uint num8 = 0U;
			for (int i = 0; i < 4; i++)
			{
				int num9 = (int)y[i];
				for (int j = 0; j < 32; j++)
				{
					uint num10 = (uint)(num9 >> 31);
					num9 <<= 1;
					num5 ^= num & num10;
					num6 ^= num2 & num10;
					num7 ^= num3 & num10;
					num8 ^= num4 & num10;
					uint num11 = (uint)((int)((int)num4 << 31) >> 8);
					num4 = (num4 >> 1) | (num3 << 31);
					num3 = (num3 >> 1) | (num2 << 31);
					num2 = (num2 >> 1) | (num << 31);
					num = (num >> 1) ^ (num11 & 3774873600U);
				}
			}
			x[0] = num5;
			x[1] = num6;
			x[2] = num7;
			x[3] = num8;
		}

		// Token: 0x06001799 RID: 6041 RVA: 0x00086580 File Offset: 0x00085580
		internal static void Multiply(ulong[] x, ulong[] y)
		{
			ulong num = x[0];
			ulong num2 = x[1];
			ulong num3 = 0UL;
			ulong num4 = 0UL;
			for (int i = 0; i < 2; i++)
			{
				long num5 = (long)y[i];
				for (int j = 0; j < 64; j++)
				{
					ulong num6 = (ulong)(num5 >> 63);
					num5 <<= 1;
					num3 ^= num & num6;
					num4 ^= num2 & num6;
					ulong num7 = num2 << 63 >> 8;
					num2 = (num2 >> 1) | (num << 63);
					num = (num >> 1) ^ (num7 & 16212958658533785600UL);
				}
			}
			x[0] = num3;
			x[1] = num4;
		}

		// Token: 0x0600179A RID: 6042 RVA: 0x00086608 File Offset: 0x00085608
		internal static void MultiplyP(uint[] x)
		{
			uint num = (uint)((int)GcmUtilities.ShiftRight(x) >> 8);
			x[0] = x[0] ^ (num & 3774873600U);
		}

		// Token: 0x0600179B RID: 6043 RVA: 0x00086630 File Offset: 0x00085630
		internal static void MultiplyP(uint[] x, uint[] z)
		{
			uint num = (uint)((int)GcmUtilities.ShiftRight(x, z) >> 8);
			z[0] = z[0] ^ (num & 3774873600U);
		}

		// Token: 0x0600179C RID: 6044 RVA: 0x00086658 File Offset: 0x00085658
		internal static void MultiplyP8(uint[] x)
		{
			uint num = GcmUtilities.ShiftRightN(x, 8);
			x[0] = x[0] ^ GcmUtilities.LOOKUP[(int)((UIntPtr)(num >> 24))];
		}

		// Token: 0x0600179D RID: 6045 RVA: 0x00086684 File Offset: 0x00085684
		internal static void MultiplyP8(uint[] x, uint[] y)
		{
			uint num = GcmUtilities.ShiftRightN(x, 8, y);
			y[0] = y[0] ^ GcmUtilities.LOOKUP[(int)((UIntPtr)(num >> 24))];
		}

		// Token: 0x0600179E RID: 6046 RVA: 0x000866B0 File Offset: 0x000856B0
		internal static uint ShiftRight(uint[] x)
		{
			uint num = x[0];
			x[0] = num >> 1;
			uint num2 = num << 31;
			num = x[1];
			x[1] = (num >> 1) | num2;
			num2 = num << 31;
			num = x[2];
			x[2] = (num >> 1) | num2;
			num2 = num << 31;
			num = x[3];
			x[3] = (num >> 1) | num2;
			return num << 31;
		}

		// Token: 0x0600179F RID: 6047 RVA: 0x00086700 File Offset: 0x00085700
		internal static uint ShiftRight(uint[] x, uint[] z)
		{
			uint num = x[0];
			z[0] = num >> 1;
			uint num2 = num << 31;
			num = x[1];
			z[1] = (num >> 1) | num2;
			num2 = num << 31;
			num = x[2];
			z[2] = (num >> 1) | num2;
			num2 = num << 31;
			num = x[3];
			z[3] = (num >> 1) | num2;
			return num << 31;
		}

		// Token: 0x060017A0 RID: 6048 RVA: 0x00086750 File Offset: 0x00085750
		internal static uint ShiftRightN(uint[] x, int n)
		{
			uint num = x[0];
			int num2 = 32 - n;
			x[0] = num >> n;
			uint num3 = num << num2;
			num = x[1];
			x[1] = (num >> n) | num3;
			num3 = num << num2;
			num = x[2];
			x[2] = (num >> n) | num3;
			num3 = num << num2;
			num = x[3];
			x[3] = (num >> n) | num3;
			return num << num2;
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x000867B8 File Offset: 0x000857B8
		internal static uint ShiftRightN(uint[] x, int n, uint[] z)
		{
			uint num = x[0];
			int num2 = 32 - n;
			z[0] = num >> n;
			uint num3 = num << num2;
			num = x[1];
			z[1] = (num >> n) | num3;
			num3 = num << num2;
			num = x[2];
			z[2] = (num >> n) | num3;
			num3 = num << num2;
			num = x[3];
			z[3] = (num >> n) | num3;
			return num << num2;
		}

		// Token: 0x060017A2 RID: 6050 RVA: 0x00086820 File Offset: 0x00085820
		internal static void Xor(byte[] x, byte[] y)
		{
			int num = 0;
			do
			{
				IntPtr intPtr;
				x[(int)(intPtr = (IntPtr)num)] = x[(int)intPtr] ^ y[num];
				num++;
				x[(int)(intPtr = (IntPtr)num)] = x[(int)intPtr] ^ y[num];
				num++;
				x[(int)(intPtr = (IntPtr)num)] = x[(int)intPtr] ^ y[num];
				num++;
				x[(int)(intPtr = (IntPtr)num)] = x[(int)intPtr] ^ y[num];
				num++;
			}
			while (num < 16);
		}

		// Token: 0x060017A3 RID: 6051 RVA: 0x00086880 File Offset: 0x00085880
		internal static void Xor(byte[] x, byte[] y, int yOff, int yLen)
		{
			while (--yLen >= 0)
			{
				IntPtr intPtr;
				x[(int)(intPtr = (IntPtr)yLen)] = x[(int)intPtr] ^ y[yOff + yLen];
			}
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x000868AC File Offset: 0x000858AC
		internal static void Xor(byte[] x, byte[] y, byte[] z)
		{
			int num = 0;
			do
			{
				z[num] = x[num] ^ y[num];
				num++;
				z[num] = x[num] ^ y[num];
				num++;
				z[num] = x[num] ^ y[num];
				num++;
				z[num] = x[num] ^ y[num];
				num++;
			}
			while (num < 16);
		}

		// Token: 0x060017A5 RID: 6053 RVA: 0x000868FC File Offset: 0x000858FC
		internal static void Xor(uint[] x, uint[] y)
		{
			x[0] = x[0] ^ y[0];
			x[1] = x[1] ^ y[1];
			x[2] = x[2] ^ y[2];
			x[3] = x[3] ^ y[3];
		}

		// Token: 0x060017A6 RID: 6054 RVA: 0x0008693C File Offset: 0x0008593C
		internal static void Xor(uint[] x, uint[] y, uint[] z)
		{
			z[0] = x[0] ^ y[0];
			z[1] = x[1] ^ y[1];
			z[2] = x[2] ^ y[2];
			z[3] = x[3] ^ y[3];
		}

		// Token: 0x060017A7 RID: 6055 RVA: 0x00086974 File Offset: 0x00085974
		internal static void Xor(ulong[] x, ulong[] y)
		{
			x[0] = x[0] ^ y[0];
			x[1] = x[1] ^ y[1];
		}

		// Token: 0x060017A8 RID: 6056 RVA: 0x0008699C File Offset: 0x0008599C
		internal static void Xor(ulong[] x, ulong[] y, ulong[] z)
		{
			z[0] = x[0] ^ y[0];
			z[1] = x[1] ^ y[1];
		}

		// Token: 0x04000ED4 RID: 3796
		private const uint E1 = 3774873600U;

		// Token: 0x04000ED5 RID: 3797
		private const ulong E1L = 16212958658533785600UL;

		// Token: 0x04000ED6 RID: 3798
		private static readonly uint[] LOOKUP = GcmUtilities.GenerateLookup();
	}
}
