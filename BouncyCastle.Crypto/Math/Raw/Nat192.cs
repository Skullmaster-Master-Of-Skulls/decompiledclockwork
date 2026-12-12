using System;
using Org.BouncyCastle.Crypto.Utilities;

namespace Org.BouncyCastle.Math.Raw
{
	// Token: 0x02000562 RID: 1378
	internal abstract class Nat192
	{
		// Token: 0x06002A66 RID: 10854 RVA: 0x000DA5BC File Offset: 0x000D95BC
		public static uint Add(uint[] x, uint[] y, uint[] z)
		{
			ulong num = 0UL;
			num += (ulong)x[0] + (ulong)y[0];
			z[0] = (uint)num;
			num >>= 32;
			num += (ulong)x[1] + (ulong)y[1];
			z[1] = (uint)num;
			num >>= 32;
			num += (ulong)x[2] + (ulong)y[2];
			z[2] = (uint)num;
			num >>= 32;
			num += (ulong)x[3] + (ulong)y[3];
			z[3] = (uint)num;
			num >>= 32;
			num += (ulong)x[4] + (ulong)y[4];
			z[4] = (uint)num;
			num >>= 32;
			num += (ulong)x[5] + (ulong)y[5];
			z[5] = (uint)num;
			num >>= 32;
			return (uint)num;
		}

		// Token: 0x06002A67 RID: 10855 RVA: 0x000DA654 File Offset: 0x000D9654
		public static uint AddBothTo(uint[] x, uint[] y, uint[] z)
		{
			ulong num = 0UL;
			num += (ulong)x[0] + (ulong)y[0] + (ulong)z[0];
			z[0] = (uint)num;
			num >>= 32;
			num += (ulong)x[1] + (ulong)y[1] + (ulong)z[1];
			z[1] = (uint)num;
			num >>= 32;
			num += (ulong)x[2] + (ulong)y[2] + (ulong)z[2];
			z[2] = (uint)num;
			num >>= 32;
			num += (ulong)x[3] + (ulong)y[3] + (ulong)z[3];
			z[3] = (uint)num;
			num >>= 32;
			num += (ulong)x[4] + (ulong)y[4] + (ulong)z[4];
			z[4] = (uint)num;
			num >>= 32;
			num += (ulong)x[5] + (ulong)y[5] + (ulong)z[5];
			z[5] = (uint)num;
			num >>= 32;
			return (uint)num;
		}

		// Token: 0x06002A68 RID: 10856 RVA: 0x000DA708 File Offset: 0x000D9708
		public static uint AddTo(uint[] x, uint[] z)
		{
			ulong num = 0UL;
			num += (ulong)x[0] + (ulong)z[0];
			z[0] = (uint)num;
			num >>= 32;
			num += (ulong)x[1] + (ulong)z[1];
			z[1] = (uint)num;
			num >>= 32;
			num += (ulong)x[2] + (ulong)z[2];
			z[2] = (uint)num;
			num >>= 32;
			num += (ulong)x[3] + (ulong)z[3];
			z[3] = (uint)num;
			num >>= 32;
			num += (ulong)x[4] + (ulong)z[4];
			z[4] = (uint)num;
			num >>= 32;
			num += (ulong)x[5] + (ulong)z[5];
			z[5] = (uint)num;
			num >>= 32;
			return (uint)num;
		}

		// Token: 0x06002A69 RID: 10857 RVA: 0x000DA7A0 File Offset: 0x000D97A0
		public static uint AddTo(uint[] x, int xOff, uint[] z, int zOff, uint cIn)
		{
			ulong num = (ulong)cIn;
			num += (ulong)x[xOff] + (ulong)z[zOff];
			z[zOff] = (uint)num;
			num >>= 32;
			num += (ulong)x[xOff + 1] + (ulong)z[zOff + 1];
			z[zOff + 1] = (uint)num;
			num >>= 32;
			num += (ulong)x[xOff + 2] + (ulong)z[zOff + 2];
			z[zOff + 2] = (uint)num;
			num >>= 32;
			num += (ulong)x[xOff + 3] + (ulong)z[zOff + 3];
			z[zOff + 3] = (uint)num;
			num >>= 32;
			num += (ulong)x[xOff + 4] + (ulong)z[zOff + 4];
			z[zOff + 4] = (uint)num;
			num >>= 32;
			num += (ulong)x[xOff + 5] + (ulong)z[zOff + 5];
			z[zOff + 5] = (uint)num;
			num >>= 32;
			return (uint)num;
		}

		// Token: 0x06002A6A RID: 10858 RVA: 0x000DA858 File Offset: 0x000D9858
		public static uint AddToEachOther(uint[] u, int uOff, uint[] v, int vOff)
		{
			ulong num = 0UL;
			num += (ulong)u[uOff] + (ulong)v[vOff];
			u[uOff] = (uint)num;
			v[vOff] = (uint)num;
			num >>= 32;
			num += (ulong)u[uOff + 1] + (ulong)v[vOff + 1];
			u[uOff + 1] = (uint)num;
			v[vOff + 1] = (uint)num;
			num >>= 32;
			num += (ulong)u[uOff + 2] + (ulong)v[vOff + 2];
			u[uOff + 2] = (uint)num;
			v[vOff + 2] = (uint)num;
			num >>= 32;
			num += (ulong)u[uOff + 3] + (ulong)v[vOff + 3];
			u[uOff + 3] = (uint)num;
			v[vOff + 3] = (uint)num;
			num >>= 32;
			num += (ulong)u[uOff + 4] + (ulong)v[vOff + 4];
			u[uOff + 4] = (uint)num;
			v[vOff + 4] = (uint)num;
			num >>= 32;
			num += (ulong)u[uOff + 5] + (ulong)v[vOff + 5];
			u[uOff + 5] = (uint)num;
			v[vOff + 5] = (uint)num;
			num >>= 32;
			return (uint)num;
		}

		// Token: 0x06002A6B RID: 10859 RVA: 0x000DA934 File Offset: 0x000D9934
		public static void Copy(uint[] x, uint[] z)
		{
			z[0] = x[0];
			z[1] = x[1];
			z[2] = x[2];
			z[3] = x[3];
			z[4] = x[4];
			z[5] = x[5];
		}

		// Token: 0x06002A6C RID: 10860 RVA: 0x000DA968 File Offset: 0x000D9968
		public static void Copy64(ulong[] x, ulong[] z)
		{
			z[0] = x[0];
			z[1] = x[1];
			z[2] = x[2];
		}

		// Token: 0x06002A6D RID: 10861 RVA: 0x000DA988 File Offset: 0x000D9988
		public static uint[] Create()
		{
			return new uint[6];
		}

		// Token: 0x06002A6E RID: 10862 RVA: 0x000DA99C File Offset: 0x000D999C
		public static ulong[] Create64()
		{
			return new ulong[3];
		}

		// Token: 0x06002A6F RID: 10863 RVA: 0x000DA9B0 File Offset: 0x000D99B0
		public static uint[] CreateExt()
		{
			return new uint[12];
		}

		// Token: 0x06002A70 RID: 10864 RVA: 0x000DA9C4 File Offset: 0x000D99C4
		public static ulong[] CreateExt64()
		{
			return new ulong[6];
		}

		// Token: 0x06002A71 RID: 10865 RVA: 0x000DA9D8 File Offset: 0x000D99D8
		public static bool Diff(uint[] x, int xOff, uint[] y, int yOff, uint[] z, int zOff)
		{
			bool flag = Nat192.Gte(x, xOff, y, yOff);
			if (flag)
			{
				Nat192.Sub(x, xOff, y, yOff, z, zOff);
			}
			else
			{
				Nat192.Sub(y, yOff, x, xOff, z, zOff);
			}
			return flag;
		}

		// Token: 0x06002A72 RID: 10866 RVA: 0x000DAA14 File Offset: 0x000D9A14
		public static bool Eq(uint[] x, uint[] y)
		{
			for (int i = 5; i >= 0; i--)
			{
				if (x[i] != y[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002A73 RID: 10867 RVA: 0x000DAA38 File Offset: 0x000D9A38
		public static bool Eq64(ulong[] x, ulong[] y)
		{
			for (int i = 2; i >= 0; i--)
			{
				if (x[i] != y[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002A74 RID: 10868 RVA: 0x000DAA5C File Offset: 0x000D9A5C
		public static uint[] FromBigInteger(BigInteger x)
		{
			if (x.SignValue < 0 || x.BitLength > 192)
			{
				throw new ArgumentException();
			}
			uint[] array = Nat192.Create();
			int num = 0;
			while (x.SignValue != 0)
			{
				array[num++] = (uint)x.IntValue;
				x = x.ShiftRight(32);
			}
			return array;
		}

		// Token: 0x06002A75 RID: 10869 RVA: 0x000DAAB0 File Offset: 0x000D9AB0
		public static ulong[] FromBigInteger64(BigInteger x)
		{
			if (x.SignValue < 0 || x.BitLength > 192)
			{
				throw new ArgumentException();
			}
			ulong[] array = Nat192.Create64();
			int num = 0;
			while (x.SignValue != 0)
			{
				array[num++] = (ulong)x.LongValue;
				x = x.ShiftRight(64);
			}
			return array;
		}

		// Token: 0x06002A76 RID: 10870 RVA: 0x000DAB04 File Offset: 0x000D9B04
		public static uint GetBit(uint[] x, int bit)
		{
			if (bit == 0)
			{
				return x[0] & 1U;
			}
			int num = bit >> 5;
			if (num < 0 || num >= 6)
			{
				return 0U;
			}
			int num2 = bit & 31;
			return (x[num] >> num2) & 1U;
		}

		// Token: 0x06002A77 RID: 10871 RVA: 0x000DAB38 File Offset: 0x000D9B38
		public static bool Gte(uint[] x, uint[] y)
		{
			for (int i = 5; i >= 0; i--)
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

		// Token: 0x06002A78 RID: 10872 RVA: 0x000DAB68 File Offset: 0x000D9B68
		public static bool Gte(uint[] x, int xOff, uint[] y, int yOff)
		{
			for (int i = 5; i >= 0; i--)
			{
				uint num = x[xOff + i];
				uint num2 = y[yOff + i];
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

		// Token: 0x06002A79 RID: 10873 RVA: 0x000DAB9C File Offset: 0x000D9B9C
		public static bool IsOne(uint[] x)
		{
			if (x[0] != 1U)
			{
				return false;
			}
			for (int i = 1; i < 6; i++)
			{
				if (x[i] != 0U)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002A7A RID: 10874 RVA: 0x000DABC8 File Offset: 0x000D9BC8
		public static bool IsOne64(ulong[] x)
		{
			if (x[0] != 1UL)
			{
				return false;
			}
			for (int i = 1; i < 3; i++)
			{
				if (x[i] != 0UL)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002A7B RID: 10875 RVA: 0x000DABF4 File Offset: 0x000D9BF4
		public static bool IsZero(uint[] x)
		{
			for (int i = 0; i < 6; i++)
			{
				if (x[i] != 0U)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002A7C RID: 10876 RVA: 0x000DAC18 File Offset: 0x000D9C18
		public static bool IsZero64(ulong[] x)
		{
			for (int i = 0; i < 3; i++)
			{
				if (x[i] != 0UL)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002A7D RID: 10877 RVA: 0x000DAC3C File Offset: 0x000D9C3C
		public static void Mul(uint[] x, uint[] y, uint[] zz)
		{
			ulong num = (ulong)y[0];
			ulong num2 = (ulong)y[1];
			ulong num3 = (ulong)y[2];
			ulong num4 = (ulong)y[3];
			ulong num5 = (ulong)y[4];
			ulong num6 = (ulong)y[5];
			ulong num7 = 0UL;
			ulong num8 = (ulong)x[0];
			num7 += num8 * num;
			zz[0] = (uint)num7;
			num7 >>= 32;
			num7 += num8 * num2;
			zz[1] = (uint)num7;
			num7 >>= 32;
			num7 += num8 * num3;
			zz[2] = (uint)num7;
			num7 >>= 32;
			num7 += num8 * num4;
			zz[3] = (uint)num7;
			num7 >>= 32;
			num7 += num8 * num5;
			zz[4] = (uint)num7;
			num7 >>= 32;
			num7 += num8 * num6;
			zz[5] = (uint)num7;
			num7 >>= 32;
			zz[6] = (uint)num7;
			for (int i = 1; i < 6; i++)
			{
				ulong num9 = 0UL;
				ulong num10 = (ulong)x[i];
				num9 += num10 * num + (ulong)zz[i];
				zz[i] = (uint)num9;
				num9 >>= 32;
				num9 += num10 * num2 + (ulong)zz[i + 1];
				zz[i + 1] = (uint)num9;
				num9 >>= 32;
				num9 += num10 * num3 + (ulong)zz[i + 2];
				zz[i + 2] = (uint)num9;
				num9 >>= 32;
				num9 += num10 * num4 + (ulong)zz[i + 3];
				zz[i + 3] = (uint)num9;
				num9 >>= 32;
				num9 += num10 * num5 + (ulong)zz[i + 4];
				zz[i + 4] = (uint)num9;
				num9 >>= 32;
				num9 += num10 * num6 + (ulong)zz[i + 5];
				zz[i + 5] = (uint)num9;
				num9 >>= 32;
				zz[i + 6] = (uint)num9;
			}
		}

		// Token: 0x06002A7E RID: 10878 RVA: 0x000DADF0 File Offset: 0x000D9DF0
		public static void Mul(uint[] x, int xOff, uint[] y, int yOff, uint[] zz, int zzOff)
		{
			ulong num = (ulong)y[yOff];
			ulong num2 = (ulong)y[yOff + 1];
			ulong num3 = (ulong)y[yOff + 2];
			ulong num4 = (ulong)y[yOff + 3];
			ulong num5 = (ulong)y[yOff + 4];
			ulong num6 = (ulong)y[yOff + 5];
			ulong num7 = 0UL;
			ulong num8 = (ulong)x[xOff];
			num7 += num8 * num;
			zz[zzOff] = (uint)num7;
			num7 >>= 32;
			num7 += num8 * num2;
			zz[zzOff + 1] = (uint)num7;
			num7 >>= 32;
			num7 += num8 * num3;
			zz[zzOff + 2] = (uint)num7;
			num7 >>= 32;
			num7 += num8 * num4;
			zz[zzOff + 3] = (uint)num7;
			num7 >>= 32;
			num7 += num8 * num5;
			zz[zzOff + 4] = (uint)num7;
			num7 >>= 32;
			num7 += num8 * num6;
			zz[zzOff + 5] = (uint)num7;
			num7 >>= 32;
			zz[zzOff + 6] = (uint)num7;
			for (int i = 1; i < 6; i++)
			{
				zzOff++;
				ulong num9 = 0UL;
				ulong num10 = (ulong)x[xOff + i];
				num9 += num10 * num + (ulong)zz[zzOff];
				zz[zzOff] = (uint)num9;
				num9 >>= 32;
				num9 += num10 * num2 + (ulong)zz[zzOff + 1];
				zz[zzOff + 1] = (uint)num9;
				num9 >>= 32;
				num9 += num10 * num3 + (ulong)zz[zzOff + 2];
				zz[zzOff + 2] = (uint)num9;
				num9 >>= 32;
				num9 += num10 * num4 + (ulong)zz[zzOff + 3];
				zz[zzOff + 3] = (uint)num9;
				num9 >>= 32;
				num9 += num10 * num5 + (ulong)zz[zzOff + 4];
				zz[zzOff + 4] = (uint)num9;
				num9 >>= 32;
				num9 += num10 * num6 + (ulong)zz[zzOff + 5];
				zz[zzOff + 5] = (uint)num9;
				num9 >>= 32;
				zz[zzOff + 6] = (uint)num9;
			}
		}

		// Token: 0x06002A7F RID: 10879 RVA: 0x000DAFDC File Offset: 0x000D9FDC
		public static uint MulAddTo(uint[] x, uint[] y, uint[] zz)
		{
			ulong num = (ulong)y[0];
			ulong num2 = (ulong)y[1];
			ulong num3 = (ulong)y[2];
			ulong num4 = (ulong)y[3];
			ulong num5 = (ulong)y[4];
			ulong num6 = (ulong)y[5];
			ulong num7 = 0UL;
			for (int i = 0; i < 6; i++)
			{
				ulong num8 = 0UL;
				ulong num9 = (ulong)x[i];
				num8 += num9 * num + (ulong)zz[i];
				zz[i] = (uint)num8;
				num8 >>= 32;
				num8 += num9 * num2 + (ulong)zz[i + 1];
				zz[i + 1] = (uint)num8;
				num8 >>= 32;
				num8 += num9 * num3 + (ulong)zz[i + 2];
				zz[i + 2] = (uint)num8;
				num8 >>= 32;
				num8 += num9 * num4 + (ulong)zz[i + 3];
				zz[i + 3] = (uint)num8;
				num8 >>= 32;
				num8 += num9 * num5 + (ulong)zz[i + 4];
				zz[i + 4] = (uint)num8;
				num8 >>= 32;
				num8 += num9 * num6 + (ulong)zz[i + 5];
				zz[i + 5] = (uint)num8;
				num8 >>= 32;
				num8 += num7 + (ulong)zz[i + 6];
				zz[i + 6] = (uint)num8;
				num7 = num8 >> 32;
			}
			return (uint)num7;
		}

		// Token: 0x06002A80 RID: 10880 RVA: 0x000DB114 File Offset: 0x000DA114
		public static uint MulAddTo(uint[] x, int xOff, uint[] y, int yOff, uint[] zz, int zzOff)
		{
			ulong num = (ulong)y[yOff];
			ulong num2 = (ulong)y[yOff + 1];
			ulong num3 = (ulong)y[yOff + 2];
			ulong num4 = (ulong)y[yOff + 3];
			ulong num5 = (ulong)y[yOff + 4];
			ulong num6 = (ulong)y[yOff + 5];
			ulong num7 = 0UL;
			for (int i = 0; i < 6; i++)
			{
				ulong num8 = 0UL;
				ulong num9 = (ulong)x[xOff + i];
				num8 += num9 * num + (ulong)zz[zzOff];
				zz[zzOff] = (uint)num8;
				num8 >>= 32;
				num8 += num9 * num2 + (ulong)zz[zzOff + 1];
				zz[zzOff + 1] = (uint)num8;
				num8 >>= 32;
				num8 += num9 * num3 + (ulong)zz[zzOff + 2];
				zz[zzOff + 2] = (uint)num8;
				num8 >>= 32;
				num8 += num9 * num4 + (ulong)zz[zzOff + 3];
				zz[zzOff + 3] = (uint)num8;
				num8 >>= 32;
				num8 += num9 * num5 + (ulong)zz[zzOff + 4];
				zz[zzOff + 4] = (uint)num8;
				num8 >>= 32;
				num8 += num9 * num6 + (ulong)zz[zzOff + 5];
				zz[zzOff + 5] = (uint)num8;
				num8 >>= 32;
				num8 += num7 + (ulong)zz[zzOff + 6];
				zz[zzOff + 6] = (uint)num8;
				num7 = num8 >> 32;
				zzOff++;
			}
			return (uint)num7;
		}

		// Token: 0x06002A81 RID: 10881 RVA: 0x000DB26C File Offset: 0x000DA26C
		public static ulong Mul33Add(uint w, uint[] x, int xOff, uint[] y, int yOff, uint[] z, int zOff)
		{
			ulong num = 0UL;
			ulong num2 = (ulong)w;
			ulong num3 = (ulong)x[xOff];
			num += num2 * num3 + (ulong)y[yOff];
			z[zOff] = (uint)num;
			num >>= 32;
			ulong num4 = (ulong)x[xOff + 1];
			num += num2 * num4 + num3 + (ulong)y[yOff + 1];
			z[zOff + 1] = (uint)num;
			num >>= 32;
			ulong num5 = (ulong)x[xOff + 2];
			num += num2 * num5 + num4 + (ulong)y[yOff + 2];
			z[zOff + 2] = (uint)num;
			num >>= 32;
			ulong num6 = (ulong)x[xOff + 3];
			num += num2 * num6 + num5 + (ulong)y[yOff + 3];
			z[zOff + 3] = (uint)num;
			num >>= 32;
			ulong num7 = (ulong)x[xOff + 4];
			num += num2 * num7 + num6 + (ulong)y[yOff + 4];
			z[zOff + 4] = (uint)num;
			num >>= 32;
			ulong num8 = (ulong)x[xOff + 5];
			num += num2 * num8 + num7 + (ulong)y[yOff + 5];
			z[zOff + 5] = (uint)num;
			num >>= 32;
			return num + num8;
		}

		// Token: 0x06002A82 RID: 10882 RVA: 0x000DB368 File Offset: 0x000DA368
		public static uint MulWordAddExt(uint x, uint[] yy, int yyOff, uint[] zz, int zzOff)
		{
			ulong num = 0UL;
			ulong num2 = (ulong)x;
			num += num2 * (ulong)yy[yyOff] + (ulong)zz[zzOff];
			zz[zzOff] = (uint)num;
			num >>= 32;
			num += num2 * (ulong)yy[yyOff + 1] + (ulong)zz[zzOff + 1];
			zz[zzOff + 1] = (uint)num;
			num >>= 32;
			num += num2 * (ulong)yy[yyOff + 2] + (ulong)zz[zzOff + 2];
			zz[zzOff + 2] = (uint)num;
			num >>= 32;
			num += num2 * (ulong)yy[yyOff + 3] + (ulong)zz[zzOff + 3];
			zz[zzOff + 3] = (uint)num;
			num >>= 32;
			num += num2 * (ulong)yy[yyOff + 4] + (ulong)zz[zzOff + 4];
			zz[zzOff + 4] = (uint)num;
			num >>= 32;
			num += num2 * (ulong)yy[yyOff + 5] + (ulong)zz[zzOff + 5];
			zz[zzOff + 5] = (uint)num;
			num >>= 32;
			return (uint)num;
		}

		// Token: 0x06002A83 RID: 10883 RVA: 0x000DB438 File Offset: 0x000DA438
		public static uint Mul33DWordAdd(uint x, ulong y, uint[] z, int zOff)
		{
			ulong num = 0UL;
			ulong num2 = (ulong)x;
			ulong num3 = y & (ulong)(-1);
			num += num2 * num3 + (ulong)z[zOff];
			z[zOff] = (uint)num;
			num >>= 32;
			ulong num4 = y >> 32;
			num += num2 * num4 + num3 + (ulong)z[zOff + 1];
			z[zOff + 1] = (uint)num;
			num >>= 32;
			num += num4 + (ulong)z[zOff + 2];
			z[zOff + 2] = (uint)num;
			num >>= 32;
			num += (ulong)z[zOff + 3];
			z[zOff + 3] = (uint)num;
			num >>= 32;
			if (num != 0UL)
			{
				return Nat.IncAt(6, z, zOff, 4);
			}
			return 0U;
		}

		// Token: 0x06002A84 RID: 10884 RVA: 0x000DB4C4 File Offset: 0x000DA4C4
		public static uint Mul33WordAdd(uint x, uint y, uint[] z, int zOff)
		{
			ulong num = 0UL;
			ulong num2 = (ulong)y;
			num += num2 * (ulong)x + (ulong)z[zOff];
			z[zOff] = (uint)num;
			num >>= 32;
			num += num2 + (ulong)z[zOff + 1];
			z[zOff + 1] = (uint)num;
			num >>= 32;
			num += (ulong)z[zOff + 2];
			z[zOff + 2] = (uint)num;
			num >>= 32;
			if (num != 0UL)
			{
				return Nat.IncAt(6, z, zOff, 3);
			}
			return 0U;
		}

		// Token: 0x06002A85 RID: 10885 RVA: 0x000DB52C File Offset: 0x000DA52C
		public static uint MulWordDwordAdd(uint x, ulong y, uint[] z, int zOff)
		{
			ulong num = 0UL;
			ulong num2 = (ulong)x;
			num += num2 * y + (ulong)z[zOff];
			z[zOff] = (uint)num;
			num >>= 32;
			num += num2 * (y >> 32) + (ulong)z[zOff + 1];
			z[zOff + 1] = (uint)num;
			num >>= 32;
			num += (ulong)z[zOff + 2];
			z[zOff + 2] = (uint)num;
			num >>= 32;
			if (num != 0UL)
			{
				return Nat.IncAt(6, z, zOff, 3);
			}
			return 0U;
		}

		// Token: 0x06002A86 RID: 10886 RVA: 0x000DB598 File Offset: 0x000DA598
		public static uint MulWord(uint x, uint[] y, uint[] z, int zOff)
		{
			ulong num = 0UL;
			ulong num2 = (ulong)x;
			int num3 = 0;
			do
			{
				num += num2 * (ulong)y[num3];
				z[zOff + num3] = (uint)num;
				num >>= 32;
			}
			while (++num3 < 6);
			return (uint)num;
		}

		// Token: 0x06002A87 RID: 10887 RVA: 0x000DB5CC File Offset: 0x000DA5CC
		public static void Square(uint[] x, uint[] zz)
		{
			ulong num = (ulong)x[0];
			uint num2 = 0U;
			int num3 = 5;
			int num4 = 12;
			do
			{
				ulong num5 = (ulong)x[num3--];
				ulong num6 = num5 * num5;
				zz[--num4] = (num2 << 31) | (uint)(num6 >> 33);
				zz[--num4] = (uint)(num6 >> 1);
				num2 = (uint)num6;
			}
			while (num3 > 0);
			ulong num7 = num * num;
			ulong num8 = (ulong)((ulong)num2 << 31) | (num7 >> 33);
			zz[0] = (uint)num7;
			num2 = (uint)(num7 >> 32) & 1U;
			ulong num9 = (ulong)x[1];
			ulong num10 = (ulong)zz[2];
			num8 += num9 * num;
			uint num11 = (uint)num8;
			zz[1] = (num11 << 1) | num2;
			num2 = num11 >> 31;
			num10 += num8 >> 32;
			ulong num12 = (ulong)x[2];
			ulong num13 = (ulong)zz[3];
			ulong num14 = (ulong)zz[4];
			num10 += num12 * num;
			num11 = (uint)num10;
			zz[2] = (num11 << 1) | num2;
			num2 = num11 >> 31;
			num13 += (num10 >> 32) + num12 * num9;
			num14 += num13 >> 32;
			num13 &= (ulong)(-1);
			ulong num15 = (ulong)x[3];
			ulong num16 = (ulong)zz[5];
			ulong num17 = (ulong)zz[6];
			num13 += num15 * num;
			num11 = (uint)num13;
			zz[3] = (num11 << 1) | num2;
			num2 = num11 >> 31;
			num14 += (num13 >> 32) + num15 * num9;
			num16 += (num14 >> 32) + num15 * num12;
			num14 &= (ulong)(-1);
			num17 += num16 >> 32;
			num16 &= (ulong)(-1);
			ulong num18 = (ulong)x[4];
			ulong num19 = (ulong)zz[7];
			ulong num20 = (ulong)zz[8];
			num14 += num18 * num;
			num11 = (uint)num14;
			zz[4] = (num11 << 1) | num2;
			num2 = num11 >> 31;
			num16 += (num14 >> 32) + num18 * num9;
			num17 += (num16 >> 32) + num18 * num12;
			num16 &= (ulong)(-1);
			num19 += (num17 >> 32) + num18 * num15;
			num17 &= (ulong)(-1);
			num20 += num19 >> 32;
			num19 &= (ulong)(-1);
			ulong num21 = (ulong)x[5];
			ulong num22 = (ulong)zz[9];
			ulong num23 = (ulong)zz[10];
			num16 += num21 * num;
			num11 = (uint)num16;
			zz[5] = (num11 << 1) | num2;
			num2 = num11 >> 31;
			num17 += (num16 >> 32) + num21 * num9;
			num19 += (num17 >> 32) + num21 * num12;
			num20 += (num19 >> 32) + num21 * num15;
			num22 += (num20 >> 32) + num21 * num18;
			num23 += num22 >> 32;
			num11 = (uint)num17;
			zz[6] = (num11 << 1) | num2;
			num2 = num11 >> 31;
			num11 = (uint)num19;
			zz[7] = (num11 << 1) | num2;
			num2 = num11 >> 31;
			num11 = (uint)num20;
			zz[8] = (num11 << 1) | num2;
			num2 = num11 >> 31;
			num11 = (uint)num22;
			zz[9] = (num11 << 1) | num2;
			num2 = num11 >> 31;
			num11 = (uint)num23;
			zz[10] = (num11 << 1) | num2;
			num2 = num11 >> 31;
			num11 = zz[11] + (uint)(num23 >> 32);
			zz[11] = (num11 << 1) | num2;
		}

		// Token: 0x06002A88 RID: 10888 RVA: 0x000DB884 File Offset: 0x000DA884
		public static void Square(uint[] x, int xOff, uint[] zz, int zzOff)
		{
			ulong num = (ulong)x[xOff];
			uint num2 = 0U;
			int num3 = 5;
			int num4 = 12;
			do
			{
				ulong num5 = (ulong)x[xOff + num3--];
				ulong num6 = num5 * num5;
				zz[zzOff + --num4] = (num2 << 31) | (uint)(num6 >> 33);
				zz[zzOff + --num4] = (uint)(num6 >> 1);
				num2 = (uint)num6;
			}
			while (num3 > 0);
			ulong num7 = num * num;
			ulong num8 = (ulong)((ulong)num2 << 31) | (num7 >> 33);
			zz[zzOff] = (uint)num7;
			num2 = (uint)(num7 >> 32) & 1U;
			ulong num9 = (ulong)x[xOff + 1];
			ulong num10 = (ulong)zz[zzOff + 2];
			num8 += num9 * num;
			uint num11 = (uint)num8;
			zz[zzOff + 1] = (num11 << 1) | num2;
			num2 = num11 >> 31;
			num10 += num8 >> 32;
			ulong num12 = (ulong)x[xOff + 2];
			ulong num13 = (ulong)zz[zzOff + 3];
			ulong num14 = (ulong)zz[zzOff + 4];
			num10 += num12 * num;
			num11 = (uint)num10;
			zz[zzOff + 2] = (num11 << 1) | num2;
			num2 = num11 >> 31;
			num13 += (num10 >> 32) + num12 * num9;
			num14 += num13 >> 32;
			num13 &= (ulong)(-1);
			ulong num15 = (ulong)x[xOff + 3];
			ulong num16 = (ulong)zz[zzOff + 5];
			ulong num17 = (ulong)zz[zzOff + 6];
			num13 += num15 * num;
			num11 = (uint)num13;
			zz[zzOff + 3] = (num11 << 1) | num2;
			num2 = num11 >> 31;
			num14 += (num13 >> 32) + num15 * num9;
			num16 += (num14 >> 32) + num15 * num12;
			num14 &= (ulong)(-1);
			num17 += num16 >> 32;
			num16 &= (ulong)(-1);
			ulong num18 = (ulong)x[xOff + 4];
			ulong num19 = (ulong)zz[zzOff + 7];
			ulong num20 = (ulong)zz[zzOff + 8];
			num14 += num18 * num;
			num11 = (uint)num14;
			zz[zzOff + 4] = (num11 << 1) | num2;
			num2 = num11 >> 31;
			num16 += (num14 >> 32) + num18 * num9;
			num17 += (num16 >> 32) + num18 * num12;
			num16 &= (ulong)(-1);
			num19 += (num17 >> 32) + num18 * num15;
			num17 &= (ulong)(-1);
			num20 += num19 >> 32;
			num19 &= (ulong)(-1);
			ulong num21 = (ulong)x[xOff + 5];
			ulong num22 = (ulong)zz[zzOff + 9];
			ulong num23 = (ulong)zz[zzOff + 10];
			num16 += num21 * num;
			num11 = (uint)num16;
			zz[zzOff + 5] = (num11 << 1) | num2;
			num2 = num11 >> 31;
			num17 += (num16 >> 32) + num21 * num9;
			num19 += (num17 >> 32) + num21 * num12;
			num20 += (num19 >> 32) + num21 * num15;
			num22 += (num20 >> 32) + num21 * num18;
			num23 += num22 >> 32;
			num11 = (uint)num17;
			zz[zzOff + 6] = (num11 << 1) | num2;
			num2 = num11 >> 31;
			num11 = (uint)num19;
			zz[zzOff + 7] = (num11 << 1) | num2;
			num2 = num11 >> 31;
			num11 = (uint)num20;
			zz[zzOff + 8] = (num11 << 1) | num2;
			num2 = num11 >> 31;
			num11 = (uint)num22;
			zz[zzOff + 9] = (num11 << 1) | num2;
			num2 = num11 >> 31;
			num11 = (uint)num23;
			zz[zzOff + 10] = (num11 << 1) | num2;
			num2 = num11 >> 31;
			num11 = zz[zzOff + 11] + (uint)(num23 >> 32);
			zz[zzOff + 11] = (num11 << 1) | num2;
		}

		// Token: 0x06002A89 RID: 10889 RVA: 0x000DBB74 File Offset: 0x000DAB74
		public static int Sub(uint[] x, uint[] y, uint[] z)
		{
			long num = 0L;
			num += (long)((ulong)x[0] - (ulong)y[0]);
			z[0] = (uint)num;
			num >>= 32;
			num += (long)((ulong)x[1] - (ulong)y[1]);
			z[1] = (uint)num;
			num >>= 32;
			num += (long)((ulong)x[2] - (ulong)y[2]);
			z[2] = (uint)num;
			num >>= 32;
			num += (long)((ulong)x[3] - (ulong)y[3]);
			z[3] = (uint)num;
			num >>= 32;
			num += (long)((ulong)x[4] - (ulong)y[4]);
			z[4] = (uint)num;
			num >>= 32;
			num += (long)((ulong)x[5] - (ulong)y[5]);
			z[5] = (uint)num;
			num >>= 32;
			return (int)num;
		}

		// Token: 0x06002A8A RID: 10890 RVA: 0x000DBC0C File Offset: 0x000DAC0C
		public static int Sub(uint[] x, int xOff, uint[] y, int yOff, uint[] z, int zOff)
		{
			long num = 0L;
			num += (long)((ulong)x[xOff] - (ulong)y[yOff]);
			z[zOff] = (uint)num;
			num >>= 32;
			num += (long)((ulong)x[xOff + 1] - (ulong)y[yOff + 1]);
			z[zOff + 1] = (uint)num;
			num >>= 32;
			num += (long)((ulong)x[xOff + 2] - (ulong)y[yOff + 2]);
			z[zOff + 2] = (uint)num;
			num >>= 32;
			num += (long)((ulong)x[xOff + 3] - (ulong)y[yOff + 3]);
			z[zOff + 3] = (uint)num;
			num >>= 32;
			num += (long)((ulong)x[xOff + 4] - (ulong)y[yOff + 4]);
			z[zOff + 4] = (uint)num;
			num >>= 32;
			num += (long)((ulong)x[xOff + 5] - (ulong)y[yOff + 5]);
			z[zOff + 5] = (uint)num;
			num >>= 32;
			return (int)num;
		}

		// Token: 0x06002A8B RID: 10891 RVA: 0x000DBCCC File Offset: 0x000DACCC
		public static int SubBothFrom(uint[] x, uint[] y, uint[] z)
		{
			long num = 0L;
			num += (long)((ulong)z[0] - (ulong)x[0] - (ulong)y[0]);
			z[0] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[1] - (ulong)x[1] - (ulong)y[1]);
			z[1] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[2] - (ulong)x[2] - (ulong)y[2]);
			z[2] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[3] - (ulong)x[3] - (ulong)y[3]);
			z[3] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[4] - (ulong)x[4] - (ulong)y[4]);
			z[4] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[5] - (ulong)x[5] - (ulong)y[5]);
			z[5] = (uint)num;
			num >>= 32;
			return (int)num;
		}

		// Token: 0x06002A8C RID: 10892 RVA: 0x000DBD80 File Offset: 0x000DAD80
		public static int SubFrom(uint[] x, uint[] z)
		{
			long num = 0L;
			num += (long)((ulong)z[0] - (ulong)x[0]);
			z[0] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[1] - (ulong)x[1]);
			z[1] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[2] - (ulong)x[2]);
			z[2] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[3] - (ulong)x[3]);
			z[3] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[4] - (ulong)x[4]);
			z[4] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[5] - (ulong)x[5]);
			z[5] = (uint)num;
			num >>= 32;
			return (int)num;
		}

		// Token: 0x06002A8D RID: 10893 RVA: 0x000DBE18 File Offset: 0x000DAE18
		public static int SubFrom(uint[] x, int xOff, uint[] z, int zOff)
		{
			long num = 0L;
			num += (long)((ulong)z[zOff] - (ulong)x[xOff]);
			z[zOff] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[zOff + 1] - (ulong)x[xOff + 1]);
			z[zOff + 1] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[zOff + 2] - (ulong)x[xOff + 2]);
			z[zOff + 2] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[zOff + 3] - (ulong)x[xOff + 3]);
			z[zOff + 3] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[zOff + 4] - (ulong)x[xOff + 4]);
			z[zOff + 4] = (uint)num;
			num >>= 32;
			num += (long)((ulong)z[zOff + 5] - (ulong)x[xOff + 5]);
			z[zOff + 5] = (uint)num;
			num >>= 32;
			return (int)num;
		}

		// Token: 0x06002A8E RID: 10894 RVA: 0x000DBECC File Offset: 0x000DAECC
		public static BigInteger ToBigInteger(uint[] x)
		{
			byte[] array = new byte[24];
			for (int i = 0; i < 6; i++)
			{
				uint num = x[i];
				if (num != 0U)
				{
					Pack.UInt32_To_BE(num, array, 5 - i << 2);
				}
			}
			return new BigInteger(1, array);
		}

		// Token: 0x06002A8F RID: 10895 RVA: 0x000DBF08 File Offset: 0x000DAF08
		public static BigInteger ToBigInteger64(ulong[] x)
		{
			byte[] array = new byte[24];
			for (int i = 0; i < 3; i++)
			{
				ulong num = x[i];
				if (num != 0UL)
				{
					Pack.UInt64_To_BE(num, array, 2 - i << 3);
				}
			}
			return new BigInteger(1, array);
		}

		// Token: 0x06002A90 RID: 10896 RVA: 0x000DBF48 File Offset: 0x000DAF48
		public static void Zero(uint[] z)
		{
			z[0] = 0U;
			z[1] = 0U;
			z[2] = 0U;
			z[3] = 0U;
			z[4] = 0U;
			z[5] = 0U;
		}

		// Token: 0x040015CB RID: 5579
		private const ulong M = 4294967295UL;
	}
}
