using System;
using Org.BouncyCastle.Crypto.Utilities;

namespace Org.BouncyCastle.Math.Raw
{
	// Token: 0x0200055F RID: 1375
	internal abstract class Nat
	{
		// Token: 0x060029BD RID: 10685 RVA: 0x000D6888 File Offset: 0x000D5888
		public static uint Add(int len, uint[] x, uint[] y, uint[] z)
		{
			ulong num = 0UL;
			for (int i = 0; i < len; i++)
			{
				num += (ulong)x[i] + (ulong)y[i];
				z[i] = (uint)num;
				num >>= 32;
			}
			return (uint)num;
		}

		// Token: 0x060029BE RID: 10686 RVA: 0x000D68BC File Offset: 0x000D58BC
		public static uint Add33At(int len, uint x, uint[] z, int zPos)
		{
			ulong num = (ulong)z[zPos] + (ulong)x;
			z[zPos] = (uint)num;
			num >>= 32;
			num += (ulong)z[zPos + 1] + 1UL;
			z[zPos + 1] = (uint)num;
			num >>= 32;
			if (num != 0UL)
			{
				return Nat.IncAt(len, z, zPos + 2);
			}
			return 0U;
		}

		// Token: 0x060029BF RID: 10687 RVA: 0x000D6904 File Offset: 0x000D5904
		public static uint Add33At(int len, uint x, uint[] z, int zOff, int zPos)
		{
			ulong num = (ulong)z[zOff + zPos] + (ulong)x;
			z[zOff + zPos] = (uint)num;
			num >>= 32;
			num += (ulong)z[zOff + zPos + 1] + 1UL;
			z[zOff + zPos + 1] = (uint)num;
			num >>= 32;
			if (num != 0UL)
			{
				return Nat.IncAt(len, z, zOff, zPos + 2);
			}
			return 0U;
		}

		// Token: 0x060029C0 RID: 10688 RVA: 0x000D695C File Offset: 0x000D595C
		public static uint Add33To(int len, uint x, uint[] z)
		{
			ulong num = (ulong)z[0] + (ulong)x;
			z[0] = (uint)num;
			num >>= 32;
			num += (ulong)z[1] + 1UL;
			z[1] = (uint)num;
			num >>= 32;
			if (num != 0UL)
			{
				return Nat.IncAt(len, z, 2);
			}
			return 0U;
		}

		// Token: 0x060029C1 RID: 10689 RVA: 0x000D69A0 File Offset: 0x000D59A0
		public static uint Add33To(int len, uint x, uint[] z, int zOff)
		{
			ulong num = (ulong)z[zOff] + (ulong)x;
			z[zOff] = (uint)num;
			num >>= 32;
			num += (ulong)z[zOff + 1] + 1UL;
			z[zOff + 1] = (uint)num;
			num >>= 32;
			if (num != 0UL)
			{
				return Nat.IncAt(len, z, zOff, 2);
			}
			return 0U;
		}

		// Token: 0x060029C2 RID: 10690 RVA: 0x000D69E8 File Offset: 0x000D59E8
		public static uint AddBothTo(int len, uint[] x, uint[] y, uint[] z)
		{
			ulong num = 0UL;
			for (int i = 0; i < len; i++)
			{
				num += (ulong)x[i] + (ulong)y[i] + (ulong)z[i];
				z[i] = (uint)num;
				num >>= 32;
			}
			return (uint)num;
		}

		// Token: 0x060029C3 RID: 10691 RVA: 0x000D6A24 File Offset: 0x000D5A24
		public static uint AddBothTo(int len, uint[] x, int xOff, uint[] y, int yOff, uint[] z, int zOff)
		{
			ulong num = 0UL;
			for (int i = 0; i < len; i++)
			{
				num += (ulong)x[xOff + i] + (ulong)y[yOff + i] + (ulong)z[zOff + i];
				z[zOff + i] = (uint)num;
				num >>= 32;
			}
			return (uint)num;
		}

		// Token: 0x060029C4 RID: 10692 RVA: 0x000D6A6C File Offset: 0x000D5A6C
		public static uint AddDWordAt(int len, ulong x, uint[] z, int zPos)
		{
			ulong num = (ulong)z[zPos] + (x & (ulong)(-1));
			z[zPos] = (uint)num;
			num >>= 32;
			num += (ulong)z[zPos + 1] + (x >> 32);
			z[zPos + 1] = (uint)num;
			num >>= 32;
			if (num != 0UL)
			{
				return Nat.IncAt(len, z, zPos + 2);
			}
			return 0U;
		}

		// Token: 0x060029C5 RID: 10693 RVA: 0x000D6AB8 File Offset: 0x000D5AB8
		public static uint AddDWordAt(int len, ulong x, uint[] z, int zOff, int zPos)
		{
			ulong num = (ulong)z[zOff + zPos] + (x & (ulong)(-1));
			z[zOff + zPos] = (uint)num;
			num >>= 32;
			num += (ulong)z[zOff + zPos + 1] + (x >> 32);
			z[zOff + zPos + 1] = (uint)num;
			num >>= 32;
			if (num != 0UL)
			{
				return Nat.IncAt(len, z, zOff, zPos + 2);
			}
			return 0U;
		}

		// Token: 0x060029C6 RID: 10694 RVA: 0x000D6B14 File Offset: 0x000D5B14
		public static uint AddDWordTo(int len, ulong x, uint[] z)
		{
			ulong num = (ulong)z[0] + (x & (ulong)(-1));
			z[0] = (uint)num;
			num >>= 32;
			num += (ulong)z[1] + (x >> 32);
			z[1] = (uint)num;
			num >>= 32;
			if (num != 0UL)
			{
				return Nat.IncAt(len, z, 2);
			}
			return 0U;
		}

		// Token: 0x060029C7 RID: 10695 RVA: 0x000D6B5C File Offset: 0x000D5B5C
		public static uint AddDWordTo(int len, ulong x, uint[] z, int zOff)
		{
			ulong num = (ulong)z[zOff] + (x & (ulong)(-1));
			z[zOff] = (uint)num;
			num >>= 32;
			num += (ulong)z[zOff + 1] + (x >> 32);
			z[zOff + 1] = (uint)num;
			num >>= 32;
			if (num != 0UL)
			{
				return Nat.IncAt(len, z, zOff, 2);
			}
			return 0U;
		}

		// Token: 0x060029C8 RID: 10696 RVA: 0x000D6BA8 File Offset: 0x000D5BA8
		public static uint AddTo(int len, uint[] x, uint[] z)
		{
			ulong num = 0UL;
			for (int i = 0; i < len; i++)
			{
				num += (ulong)x[i] + (ulong)z[i];
				z[i] = (uint)num;
				num >>= 32;
			}
			return (uint)num;
		}

		// Token: 0x060029C9 RID: 10697 RVA: 0x000D6BDC File Offset: 0x000D5BDC
		public static uint AddTo(int len, uint[] x, int xOff, uint[] z, int zOff)
		{
			ulong num = 0UL;
			for (int i = 0; i < len; i++)
			{
				num += (ulong)x[xOff + i] + (ulong)z[zOff + i];
				z[zOff + i] = (uint)num;
				num >>= 32;
			}
			return (uint)num;
		}

		// Token: 0x060029CA RID: 10698 RVA: 0x000D6C18 File Offset: 0x000D5C18
		public static uint AddWordAt(int len, uint x, uint[] z, int zPos)
		{
			ulong num = (ulong)x + (ulong)z[zPos];
			z[zPos] = (uint)num;
			num >>= 32;
			if (num != 0UL)
			{
				return Nat.IncAt(len, z, zPos + 1);
			}
			return 0U;
		}

		// Token: 0x060029CB RID: 10699 RVA: 0x000D6C48 File Offset: 0x000D5C48
		public static uint AddWordAt(int len, uint x, uint[] z, int zOff, int zPos)
		{
			ulong num = (ulong)x + (ulong)z[zOff + zPos];
			z[zOff + zPos] = (uint)num;
			num >>= 32;
			if (num != 0UL)
			{
				return Nat.IncAt(len, z, zOff, zPos + 1);
			}
			return 0U;
		}

		// Token: 0x060029CC RID: 10700 RVA: 0x000D6C80 File Offset: 0x000D5C80
		public static uint AddWordTo(int len, uint x, uint[] z)
		{
			ulong num = (ulong)x + (ulong)z[0];
			z[0] = (uint)num;
			num >>= 32;
			if (num != 0UL)
			{
				return Nat.IncAt(len, z, 1);
			}
			return 0U;
		}

		// Token: 0x060029CD RID: 10701 RVA: 0x000D6CB0 File Offset: 0x000D5CB0
		public static uint AddWordTo(int len, uint x, uint[] z, int zOff)
		{
			ulong num = (ulong)x + (ulong)z[zOff];
			z[zOff] = (uint)num;
			num >>= 32;
			if (num != 0UL)
			{
				return Nat.IncAt(len, z, zOff, 1);
			}
			return 0U;
		}

		// Token: 0x060029CE RID: 10702 RVA: 0x000D6CE0 File Offset: 0x000D5CE0
		public static void Copy(int len, uint[] x, uint[] z)
		{
			Array.Copy(x, 0, z, 0, len);
		}

		// Token: 0x060029CF RID: 10703 RVA: 0x000D6CF8 File Offset: 0x000D5CF8
		public static uint[] Copy(int len, uint[] x)
		{
			uint[] array = new uint[len];
			Array.Copy(x, 0, array, 0, len);
			return array;
		}

		// Token: 0x060029D0 RID: 10704 RVA: 0x000D6D18 File Offset: 0x000D5D18
		public static uint[] Create(int len)
		{
			return new uint[len];
		}

		// Token: 0x060029D1 RID: 10705 RVA: 0x000D6D2C File Offset: 0x000D5D2C
		public static ulong[] Create64(int len)
		{
			return new ulong[len];
		}

		// Token: 0x060029D2 RID: 10706 RVA: 0x000D6D40 File Offset: 0x000D5D40
		public static int Dec(int len, uint[] z)
		{
			for (int i = 0; i < len; i++)
			{
				IntPtr intPtr;
				if ((z[(int)(intPtr = (IntPtr)i)] = z[(int)intPtr] - 1U) != 4294967295U)
				{
					return 0;
				}
			}
			return -1;
		}

		// Token: 0x060029D3 RID: 10707 RVA: 0x000D6D70 File Offset: 0x000D5D70
		public static int Dec(int len, uint[] x, uint[] z)
		{
			int i = 0;
			while (i < len)
			{
				uint num = x[i] - 1U;
				z[i] = num;
				i++;
				if (num != 4294967295U)
				{
					while (i < len)
					{
						z[i] = x[i];
						i++;
					}
					return 0;
				}
			}
			return -1;
		}

		// Token: 0x060029D4 RID: 10708 RVA: 0x000D6DAC File Offset: 0x000D5DAC
		public static int DecAt(int len, uint[] z, int zPos)
		{
			for (int i = zPos; i < len; i++)
			{
				IntPtr intPtr;
				if ((z[(int)(intPtr = (IntPtr)i)] = z[(int)intPtr] - 1U) != 4294967295U)
				{
					return 0;
				}
			}
			return -1;
		}

		// Token: 0x060029D5 RID: 10709 RVA: 0x000D6DDC File Offset: 0x000D5DDC
		public static int DecAt(int len, uint[] z, int zOff, int zPos)
		{
			for (int i = zPos; i < len; i++)
			{
				IntPtr intPtr;
				if ((z[(int)(intPtr = (IntPtr)(zOff + i))] = z[(int)intPtr] - 1U) != 4294967295U)
				{
					return 0;
				}
			}
			return -1;
		}

		// Token: 0x060029D6 RID: 10710 RVA: 0x000D6E0C File Offset: 0x000D5E0C
		public static bool Eq(int len, uint[] x, uint[] y)
		{
			for (int i = len - 1; i >= 0; i--)
			{
				if (x[i] != y[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060029D7 RID: 10711 RVA: 0x000D6E34 File Offset: 0x000D5E34
		public static uint[] FromBigInteger(int bits, BigInteger x)
		{
			if (x.SignValue < 0 || x.BitLength > bits)
			{
				throw new ArgumentException();
			}
			int num = bits + 31 >> 5;
			uint[] array = Nat.Create(num);
			int num2 = 0;
			while (x.SignValue != 0)
			{
				array[num2++] = (uint)x.IntValue;
				x = x.ShiftRight(32);
			}
			return array;
		}

		// Token: 0x060029D8 RID: 10712 RVA: 0x000D6E8C File Offset: 0x000D5E8C
		public static uint GetBit(uint[] x, int bit)
		{
			if (bit == 0)
			{
				return x[0] & 1U;
			}
			int num = bit >> 5;
			if (num < 0 || num >= x.Length)
			{
				return 0U;
			}
			int num2 = bit & 31;
			return (x[num] >> num2) & 1U;
		}

		// Token: 0x060029D9 RID: 10713 RVA: 0x000D6EC4 File Offset: 0x000D5EC4
		public static bool Gte(int len, uint[] x, uint[] y)
		{
			for (int i = len - 1; i >= 0; i--)
			{
				uint num = x[i];
				uint num2 = y[i];
				if (num < num2)
				{
					return false;
				}
				if (num > num2)
				{
					return true;
				}
			}
			return true;
		}

		// Token: 0x060029DA RID: 10714 RVA: 0x000D6EF4 File Offset: 0x000D5EF4
		public static uint Inc(int len, uint[] z)
		{
			for (int i = 0; i < len; i++)
			{
				IntPtr intPtr;
				if ((z[(int)(intPtr = (IntPtr)i)] = z[(int)intPtr] + 1U) != 0U)
				{
					return 0U;
				}
			}
			return 1U;
		}

		// Token: 0x060029DB RID: 10715 RVA: 0x000D6F24 File Offset: 0x000D5F24
		public static uint Inc(int len, uint[] x, uint[] z)
		{
			int i = 0;
			while (i < len)
			{
				uint num = x[i] + 1U;
				z[i] = num;
				i++;
				if (num != 0U)
				{
					while (i < len)
					{
						z[i] = x[i];
						i++;
					}
					return 0U;
				}
			}
			return 1U;
		}

		// Token: 0x060029DC RID: 10716 RVA: 0x000D6F60 File Offset: 0x000D5F60
		public static uint IncAt(int len, uint[] z, int zPos)
		{
			for (int i = zPos; i < len; i++)
			{
				IntPtr intPtr;
				if ((z[(int)(intPtr = (IntPtr)i)] = z[(int)intPtr] + 1U) != 0U)
				{
					return 0U;
				}
			}
			return 1U;
		}

		// Token: 0x060029DD RID: 10717 RVA: 0x000D6F90 File Offset: 0x000D5F90
		public static uint IncAt(int len, uint[] z, int zOff, int zPos)
		{
			for (int i = zPos; i < len; i++)
			{
				IntPtr intPtr;
				if ((z[(int)(intPtr = (IntPtr)(zOff + i))] = z[(int)intPtr] + 1U) != 0U)
				{
					return 0U;
				}
			}
			return 1U;
		}

		// Token: 0x060029DE RID: 10718 RVA: 0x000D6FC0 File Offset: 0x000D5FC0
		public static bool IsOne(int len, uint[] x)
		{
			if (x[0] != 1U)
			{
				return false;
			}
			for (int i = 1; i < len; i++)
			{
				if (x[i] != 0U)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060029DF RID: 10719 RVA: 0x000D6FEC File Offset: 0x000D5FEC
		public static bool IsZero(int len, uint[] x)
		{
			if (x[0] != 0U)
			{
				return false;
			}
			for (int i = 1; i < len; i++)
			{
				if (x[i] != 0U)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060029E0 RID: 10720 RVA: 0x000D7014 File Offset: 0x000D6014
		public static void Mul(int len, uint[] x, uint[] y, uint[] zz)
		{
			zz[len] = Nat.MulWord(len, x[0], y, zz);
			for (int i = 1; i < len; i++)
			{
				zz[i + len] = Nat.MulWordAddTo(len, x[i], y, 0, zz, i);
			}
		}

		// Token: 0x060029E1 RID: 10721 RVA: 0x000D7050 File Offset: 0x000D6050
		public static void Mul(int len, uint[] x, int xOff, uint[] y, int yOff, uint[] zz, int zzOff)
		{
			zz[zzOff + len] = Nat.MulWord(len, x[xOff], y, yOff, zz, zzOff);
			for (int i = 1; i < len; i++)
			{
				zz[zzOff + i + len] = Nat.MulWordAddTo(len, x[xOff + i], y, yOff, zz, zzOff + i);
			}
		}

		// Token: 0x060029E2 RID: 10722 RVA: 0x000D70A0 File Offset: 0x000D60A0
		public static uint Mul31BothAdd(int len, uint a, uint[] x, uint b, uint[] y, uint[] z, int zOff)
		{
			ulong num = 0UL;
			ulong num2 = (ulong)a;
			ulong num3 = (ulong)b;
			int num4 = 0;
			do
			{
				num += num2 * (ulong)x[num4] + num3 * (ulong)y[num4] + (ulong)z[zOff + num4];
				z[zOff + num4] = (uint)num;
				num >>= 32;
			}
			while (++num4 < len);
			return (uint)num;
		}

		// Token: 0x060029E3 RID: 10723 RVA: 0x000D70EC File Offset: 0x000D60EC
		public static uint MulWord(int len, uint x, uint[] y, uint[] z)
		{
			ulong num = 0UL;
			ulong num2 = (ulong)x;
			int num3 = 0;
			do
			{
				num += num2 * (ulong)y[num3];
				z[num3] = (uint)num;
				num >>= 32;
			}
			while (++num3 < len);
			return (uint)num;
		}

		// Token: 0x060029E4 RID: 10724 RVA: 0x000D7120 File Offset: 0x000D6120
		public static uint MulWord(int len, uint x, uint[] y, int yOff, uint[] z, int zOff)
		{
			ulong num = 0UL;
			ulong num2 = (ulong)x;
			int num3 = 0;
			do
			{
				num += num2 * (ulong)y[yOff + num3];
				z[zOff + num3] = (uint)num;
				num >>= 32;
			}
			while (++num3 < len);
			return (uint)num;
		}

		// Token: 0x060029E5 RID: 10725 RVA: 0x000D7158 File Offset: 0x000D6158
		public static uint MulWordAddTo(int len, uint x, uint[] y, int yOff, uint[] z, int zOff)
		{
			ulong num = 0UL;
			ulong num2 = (ulong)x;
			int num3 = 0;
			do
			{
				num += num2 * (ulong)y[yOff + num3] + (ulong)z[zOff + num3];
				z[zOff + num3] = (uint)num;
				num >>= 32;
			}
			while (++num3 < len);
			return (uint)num;
		}

		// Token: 0x060029E6 RID: 10726 RVA: 0x000D719C File Offset: 0x000D619C
		public static uint MulWordDwordAddAt(int len, uint x, ulong y, uint[] z, int zPos)
		{
			ulong num = 0UL;
			ulong num2 = (ulong)x;
			num += num2 * (ulong)((uint)y) + (ulong)z[zPos];
			z[zPos] = (uint)num;
			num >>= 32;
			num += num2 * (y >> 32) + (ulong)z[zPos + 1];
			z[zPos + 1] = (uint)num;
			num >>= 32;
			num += (ulong)z[zPos + 2];
			z[zPos + 2] = (uint)num;
			num >>= 32;
			if (num != 0UL)
			{
				return Nat.IncAt(len, z, zPos + 3);
			}
			return 0U;
		}

		// Token: 0x060029E7 RID: 10727 RVA: 0x000D7210 File Offset: 0x000D6210
		public static uint ShiftDownBit(int len, uint[] z, uint c)
		{
			int num = len;
			while (--num >= 0)
			{
				uint num2 = z[num];
				z[num] = (num2 >> 1) | (c << 31);
				c = num2;
			}
			return c << 31;
		}

		// Token: 0x060029E8 RID: 10728 RVA: 0x000D7240 File Offset: 0x000D6240
		public static uint ShiftDownBit(int len, uint[] z, int zOff, uint c)
		{
			int num = len;
			while (--num >= 0)
			{
				uint num2 = z[zOff + num];
				z[zOff + num] = (num2 >> 1) | (c << 31);
				c = num2;
			}
			return c << 31;
		}

		// Token: 0x060029E9 RID: 10729 RVA: 0x000D7274 File Offset: 0x000D6274
		public static uint ShiftDownBit(int len, uint[] x, uint c, uint[] z)
		{
			int num = len;
			while (--num >= 0)
			{
				uint num2 = x[num];
				z[num] = (num2 >> 1) | (c << 31);
				c = num2;
			}
			return c << 31;
		}

		// Token: 0x060029EA RID: 10730 RVA: 0x000D72A4 File Offset: 0x000D62A4
		public static uint ShiftDownBit(int len, uint[] x, int xOff, uint c, uint[] z, int zOff)
		{
			int num = len;
			while (--num >= 0)
			{
				uint num2 = x[xOff + num];
				z[zOff + num] = (num2 >> 1) | (c << 31);
				c = num2;
			}
			return c << 31;
		}

		// Token: 0x060029EB RID: 10731 RVA: 0x000D72DC File Offset: 0x000D62DC
		public static uint ShiftDownBits(int len, uint[] z, int bits, uint c)
		{
			int num = len;
			while (--num >= 0)
			{
				uint num2 = z[num];
				z[num] = (num2 >> bits) | (c << -bits);
				c = num2;
			}
			return c << -bits;
		}

		// Token: 0x060029EC RID: 10732 RVA: 0x000D7314 File Offset: 0x000D6314
		public static uint ShiftDownBits(int len, uint[] z, int zOff, int bits, uint c)
		{
			int num = len;
			while (--num >= 0)
			{
				uint num2 = z[zOff + num];
				z[zOff + num] = (num2 >> bits) | (c << -bits);
				c = num2;
			}
			return c << -bits;
		}

		// Token: 0x060029ED RID: 10733 RVA: 0x000D7354 File Offset: 0x000D6354
		public static uint ShiftDownBits(int len, uint[] x, int bits, uint c, uint[] z)
		{
			int num = len;
			while (--num >= 0)
			{
				uint num2 = x[num];
				z[num] = (num2 >> bits) | (c << -bits);
				c = num2;
			}
			return c << -bits;
		}

		// Token: 0x060029EE RID: 10734 RVA: 0x000D7390 File Offset: 0x000D6390
		public static uint ShiftDownBits(int len, uint[] x, int xOff, int bits, uint c, uint[] z, int zOff)
		{
			int num = len;
			while (--num >= 0)
			{
				uint num2 = x[xOff + num];
				z[zOff + num] = (num2 >> bits) | (c << -bits);
				c = num2;
			}
			return c << -bits;
		}

		// Token: 0x060029EF RID: 10735 RVA: 0x000D73D0 File Offset: 0x000D63D0
		public static uint ShiftDownWord(int len, uint[] z, uint c)
		{
			int num = len;
			while (--num >= 0)
			{
				uint num2 = z[num];
				z[num] = c;
				c = num2;
			}
			return c;
		}

		// Token: 0x060029F0 RID: 10736 RVA: 0x000D73F8 File Offset: 0x000D63F8
		public static uint ShiftUpBit(int len, uint[] z, uint c)
		{
			for (int i = 0; i < len; i++)
			{
				uint num = z[i];
				z[i] = (num << 1) | (c >> 31);
				c = num;
			}
			return c >> 31;
		}

		// Token: 0x060029F1 RID: 10737 RVA: 0x000D7428 File Offset: 0x000D6428
		public static uint ShiftUpBit(int len, uint[] z, int zOff, uint c)
		{
			for (int i = 0; i < len; i++)
			{
				uint num = z[zOff + i];
				z[zOff + i] = (num << 1) | (c >> 31);
				c = num;
			}
			return c >> 31;
		}

		// Token: 0x060029F2 RID: 10738 RVA: 0x000D745C File Offset: 0x000D645C
		public static uint ShiftUpBit(int len, uint[] x, uint c, uint[] z)
		{
			for (int i = 0; i < len; i++)
			{
				uint num = x[i];
				z[i] = (num << 1) | (c >> 31);
				c = num;
			}
			return c >> 31;
		}

		// Token: 0x060029F3 RID: 10739 RVA: 0x000D748C File Offset: 0x000D648C
		public static uint ShiftUpBit(int len, uint[] x, int xOff, uint c, uint[] z, int zOff)
		{
			for (int i = 0; i < len; i++)
			{
				uint num = x[xOff + i];
				z[zOff + i] = (num << 1) | (c >> 31);
				c = num;
			}
			return c >> 31;
		}

		// Token: 0x060029F4 RID: 10740 RVA: 0x000D74C4 File Offset: 0x000D64C4
		public static ulong ShiftUpBit64(int len, ulong[] x, int xOff, ulong c, ulong[] z, int zOff)
		{
			for (int i = 0; i < len; i++)
			{
				ulong num = x[xOff + i];
				z[zOff + i] = (num << 1) | (c >> 63);
				c = num;
			}
			return c >> 63;
		}

		// Token: 0x060029F5 RID: 10741 RVA: 0x000D74FC File Offset: 0x000D64FC
		public static uint ShiftUpBits(int len, uint[] z, int bits, uint c)
		{
			for (int i = 0; i < len; i++)
			{
				uint num = z[i];
				z[i] = (num << bits) | (c >> -bits);
				c = num;
			}
			return c >> -bits;
		}

		// Token: 0x060029F6 RID: 10742 RVA: 0x000D7534 File Offset: 0x000D6534
		public static uint ShiftUpBits(int len, uint[] z, int zOff, int bits, uint c)
		{
			for (int i = 0; i < len; i++)
			{
				uint num = z[zOff + i];
				z[zOff + i] = (num << bits) | (c >> -bits);
				c = num;
			}
			return c >> -bits;
		}

		// Token: 0x060029F7 RID: 10743 RVA: 0x000D7574 File Offset: 0x000D6574
		public static ulong ShiftUpBits64(int len, ulong[] z, int zOff, int bits, ulong c)
		{
			for (int i = 0; i < len; i++)
			{
				ulong num = z[zOff + i];
				z[zOff + i] = (num << bits) | (c >> -bits);
				c = num;
			}
			return c >> -bits;
		}

		// Token: 0x060029F8 RID: 10744 RVA: 0x000D75B4 File Offset: 0x000D65B4
		public static uint ShiftUpBits(int len, uint[] x, int bits, uint c, uint[] z)
		{
			for (int i = 0; i < len; i++)
			{
				uint num = x[i];
				z[i] = (num << bits) | (c >> -bits);
				c = num;
			}
			return c >> -bits;
		}

		// Token: 0x060029F9 RID: 10745 RVA: 0x000D75F0 File Offset: 0x000D65F0
		public static uint ShiftUpBits(int len, uint[] x, int xOff, int bits, uint c, uint[] z, int zOff)
		{
			for (int i = 0; i < len; i++)
			{
				uint num = x[xOff + i];
				z[zOff + i] = (num << bits) | (c >> -bits);
				c = num;
			}
			return c >> -bits;
		}

		// Token: 0x060029FA RID: 10746 RVA: 0x000D7630 File Offset: 0x000D6630
		public static ulong ShiftUpBits64(int len, ulong[] x, int xOff, int bits, ulong c, ulong[] z, int zOff)
		{
			for (int i = 0; i < len; i++)
			{
				ulong num = x[xOff + i];
				z[zOff + i] = (num << bits) | (c >> -bits);
				c = num;
			}
			return c >> -bits;
		}

		// Token: 0x060029FB RID: 10747 RVA: 0x000D7670 File Offset: 0x000D6670
		public static void Square(int len, uint[] x, uint[] zz)
		{
			int num = len << 1;
			uint num2 = 0U;
			int num3 = len;
			int num4 = num;
			do
			{
				ulong num5 = (ulong)x[--num3];
				ulong num6 = num5 * num5;
				zz[--num4] = (num2 << 31) | (uint)(num6 >> 33);
				zz[--num4] = (uint)(num6 >> 1);
				num2 = (uint)num6;
			}
			while (num3 > 0);
			for (int i = 1; i < len; i++)
			{
				num2 = Nat.SquareWordAdd(x, i, zz);
				Nat.AddWordAt(num, num2, zz, i << 1);
			}
			Nat.ShiftUpBit(num, zz, x[0] << 31);
		}

		// Token: 0x060029FC RID: 10748 RVA: 0x000D76F4 File Offset: 0x000D66F4
		public static void Square(int len, uint[] x, int xOff, uint[] zz, int zzOff)
		{
			int num = len << 1;
			uint num2 = 0U;
			int num3 = len;
			int num4 = num;
			do
			{
				ulong num5 = (ulong)x[xOff + --num3];
				ulong num6 = num5 * num5;
				zz[zzOff + --num4] = (num2 << 31) | (uint)(num6 >> 33);
				zz[zzOff + --num4] = (uint)(num6 >> 1);
				num2 = (uint)num6;
			}
			while (num3 > 0);
			for (int i = 1; i < len; i++)
			{
				num2 = Nat.SquareWordAdd(x, xOff, i, zz, zzOff);
				Nat.AddWordAt(num, num2, zz, zzOff, i << 1);
			}
			Nat.ShiftUpBit(num, zz, zzOff, x[xOff] << 31);
		}

		// Token: 0x060029FD RID: 10749 RVA: 0x000D7788 File Offset: 0x000D6788
		public static uint SquareWordAdd(uint[] x, int xPos, uint[] z)
		{
			ulong num = 0UL;
			ulong num2 = (ulong)x[xPos];
			int num3 = 0;
			do
			{
				num += num2 * (ulong)x[num3] + (ulong)z[xPos + num3];
				z[xPos + num3] = (uint)num;
				num >>= 32;
			}
			while (++num3 < xPos);
			return (uint)num;
		}

		// Token: 0x060029FE RID: 10750 RVA: 0x000D77C8 File Offset: 0x000D67C8
		public static uint SquareWordAdd(uint[] x, int xOff, int xPos, uint[] z, int zOff)
		{
			ulong num = 0UL;
			ulong num2 = (ulong)x[xOff + xPos];
			int num3 = 0;
			do
			{
				num += num2 * ((ulong)x[xOff + num3] & (ulong)(-1)) + ((ulong)z[xPos + zOff] & (ulong)(-1));
				z[xPos + zOff] = (uint)num;
				num >>= 32;
				zOff++;
			}
			while (++num3 < xPos);
			return (uint)num;
		}

		// Token: 0x060029FF RID: 10751 RVA: 0x000D7818 File Offset: 0x000D6818
		public static int Sub(int len, uint[] x, uint[] y, uint[] z)
		{
			long num = 0L;
			for (int i = 0; i < len; i++)
			{
				num += (long)((ulong)x[i] - (ulong)y[i]);
				z[i] = (uint)num;
				num >>= 32;
			}
			return (int)num;
		}

		// Token: 0x06002A00 RID: 10752 RVA: 0x000D784C File Offset: 0x000D684C
		public static int Sub(int len, uint[] x, int xOff, uint[] y, int yOff, uint[] z, int zOff)
		{
			long num = 0L;
			for (int i = 0; i < len; i++)
			{
				num += (long)((ulong)x[xOff + i] - (ulong)y[yOff + i]);
				z[zOff + i] = (uint)num;
				num >>= 32;
			}
			return (int)num;
		}

		// Token: 0x06002A01 RID: 10753 RVA: 0x000D788C File Offset: 0x000D688C
		public static int Sub33At(int len, uint x, uint[] z, int zPos)
		{
			long num = (long)((ulong)z[zPos] - (ulong)x);
			z[zPos] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[zPos + 1] - 1UL);
			z[zPos + 1] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				return Nat.DecAt(len, z, zPos + 2);
			}
			return 0;
		}

		// Token: 0x06002A02 RID: 10754 RVA: 0x000D78D4 File Offset: 0x000D68D4
		public static int Sub33At(int len, uint x, uint[] z, int zOff, int zPos)
		{
			long num = (long)((ulong)z[zOff + zPos] - (ulong)x);
			z[zOff + zPos] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[zOff + zPos + 1] - 1UL);
			z[zOff + zPos + 1] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				return Nat.DecAt(len, z, zOff, zPos + 2);
			}
			return 0;
		}

		// Token: 0x06002A03 RID: 10755 RVA: 0x000D792C File Offset: 0x000D692C
		public static int Sub33From(int len, uint x, uint[] z)
		{
			long num = (long)((ulong)z[0] - (ulong)x);
			z[0] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[1] - 1UL);
			z[1] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				return Nat.DecAt(len, z, 2);
			}
			return 0;
		}

		// Token: 0x06002A04 RID: 10756 RVA: 0x000D7970 File Offset: 0x000D6970
		public static int Sub33From(int len, uint x, uint[] z, int zOff)
		{
			long num = (long)((ulong)z[zOff] - (ulong)x);
			z[zOff] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[zOff + 1] - 1UL);
			z[zOff + 1] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				return Nat.DecAt(len, z, zOff, 2);
			}
			return 0;
		}

		// Token: 0x06002A05 RID: 10757 RVA: 0x000D79B8 File Offset: 0x000D69B8
		public static int SubBothFrom(int len, uint[] x, uint[] y, uint[] z)
		{
			long num = 0L;
			for (int i = 0; i < len; i++)
			{
				num += (long)((ulong)z[i] - (ulong)x[i] - (ulong)y[i]);
				z[i] = (uint)num;
				num >>= 32;
			}
			return (int)num;
		}

		// Token: 0x06002A06 RID: 10758 RVA: 0x000D79F4 File Offset: 0x000D69F4
		public static int SubBothFrom(int len, uint[] x, int xOff, uint[] y, int yOff, uint[] z, int zOff)
		{
			long num = 0L;
			for (int i = 0; i < len; i++)
			{
				num += (long)((ulong)z[zOff + i] - (ulong)x[xOff + i] - (ulong)y[yOff + i]);
				z[zOff + i] = (uint)num;
				num >>= 32;
			}
			return (int)num;
		}

		// Token: 0x06002A07 RID: 10759 RVA: 0x000D7A3C File Offset: 0x000D6A3C
		public static int SubDWordAt(int len, ulong x, uint[] z, int zPos)
		{
			long num = (long)((ulong)z[zPos] - (x & (ulong)(-1)));
			z[zPos] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[zPos + 1] - (x >> 32));
			z[zPos + 1] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				return Nat.DecAt(len, z, zPos + 2);
			}
			return 0;
		}

		// Token: 0x06002A08 RID: 10760 RVA: 0x000D7A88 File Offset: 0x000D6A88
		public static int SubDWordAt(int len, ulong x, uint[] z, int zOff, int zPos)
		{
			long num = (long)((ulong)z[zOff + zPos] - (x & (ulong)(-1)));
			z[zOff + zPos] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[zOff + zPos + 1] - (x >> 32));
			z[zOff + zPos + 1] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				return Nat.DecAt(len, z, zOff, zPos + 2);
			}
			return 0;
		}

		// Token: 0x06002A09 RID: 10761 RVA: 0x000D7AE4 File Offset: 0x000D6AE4
		public static int SubDWordFrom(int len, ulong x, uint[] z)
		{
			long num = (long)((ulong)z[0] - (x & (ulong)(-1)));
			z[0] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[1] - (x >> 32));
			z[1] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				return Nat.DecAt(len, z, 2);
			}
			return 0;
		}

		// Token: 0x06002A0A RID: 10762 RVA: 0x000D7B2C File Offset: 0x000D6B2C
		public static int SubDWordFrom(int len, ulong x, uint[] z, int zOff)
		{
			long num = (long)((ulong)z[zOff] - (x & (ulong)(-1)));
			z[zOff] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[zOff + 1] - (x >> 32));
			z[zOff + 1] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				return Nat.DecAt(len, z, zOff, 2);
			}
			return 0;
		}

		// Token: 0x06002A0B RID: 10763 RVA: 0x000D7B78 File Offset: 0x000D6B78
		public static int SubFrom(int len, uint[] x, uint[] z)
		{
			long num = 0L;
			for (int i = 0; i < len; i++)
			{
				num += (long)((ulong)z[i] - (ulong)x[i]);
				z[i] = (uint)num;
				num >>= 32;
			}
			return (int)num;
		}

		// Token: 0x06002A0C RID: 10764 RVA: 0x000D7BAC File Offset: 0x000D6BAC
		public static int SubFrom(int len, uint[] x, int xOff, uint[] z, int zOff)
		{
			long num = 0L;
			for (int i = 0; i < len; i++)
			{
				num += (long)((ulong)z[zOff + i] - (ulong)x[xOff + i]);
				z[zOff + i] = (uint)num;
				num >>= 32;
			}
			return (int)num;
		}

		// Token: 0x06002A0D RID: 10765 RVA: 0x000D7BE8 File Offset: 0x000D6BE8
		public static int SubWordAt(int len, uint x, uint[] z, int zPos)
		{
			long num = (long)((ulong)z[zPos] - (ulong)x);
			z[zPos] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				return Nat.DecAt(len, z, zPos + 1);
			}
			return 0;
		}

		// Token: 0x06002A0E RID: 10766 RVA: 0x000D7C18 File Offset: 0x000D6C18
		public static int SubWordAt(int len, uint x, uint[] z, int zOff, int zPos)
		{
			long num = (long)((ulong)z[zOff + zPos] - (ulong)x);
			z[zOff + zPos] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				return Nat.DecAt(len, z, zOff, zPos + 1);
			}
			return 0;
		}

		// Token: 0x06002A0F RID: 10767 RVA: 0x000D7C50 File Offset: 0x000D6C50
		public static int SubWordFrom(int len, uint x, uint[] z)
		{
			long num = (long)((ulong)z[0] - (ulong)x);
			z[0] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				return Nat.DecAt(len, z, 1);
			}
			return 0;
		}

		// Token: 0x06002A10 RID: 10768 RVA: 0x000D7C80 File Offset: 0x000D6C80
		public static int SubWordFrom(int len, uint x, uint[] z, int zOff)
		{
			long num = (long)((ulong)z[zOff] - (ulong)x);
			z[zOff] = (uint)num;
			num >>= 32;
			if (num != 0L)
			{
				return Nat.DecAt(len, z, zOff, 1);
			}
			return 0;
		}

		// Token: 0x06002A11 RID: 10769 RVA: 0x000D7CB0 File Offset: 0x000D6CB0
		public static BigInteger ToBigInteger(int len, uint[] x)
		{
			byte[] array = new byte[len << 2];
			for (int i = 0; i < len; i++)
			{
				uint num = x[i];
				if (num != 0U)
				{
					Pack.UInt32_To_BE(num, array, len - 1 - i << 2);
				}
			}
			return new BigInteger(1, array);
		}

		// Token: 0x06002A12 RID: 10770 RVA: 0x000D7CF0 File Offset: 0x000D6CF0
		public static void Zero(int len, uint[] z)
		{
			for (int i = 0; i < len; i++)
			{
				z[i] = 0U;
			}
		}

		// Token: 0x040015C8 RID: 5576
		private const ulong M = 4294967295UL;
	}
}
