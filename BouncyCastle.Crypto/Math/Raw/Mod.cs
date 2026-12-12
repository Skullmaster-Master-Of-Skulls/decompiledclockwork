using System;
using Org.BouncyCastle.Crypto.Utilities;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Math.Raw
{
	// Token: 0x0200055E RID: 1374
	internal abstract class Mod
	{
		// Token: 0x060029B4 RID: 10676 RVA: 0x000D6594 File Offset: 0x000D5594
		public static void Invert(uint[] p, uint[] x, uint[] z)
		{
			int num = p.Length;
			if (Nat.IsZero(num, x))
			{
				throw new ArgumentException("cannot be 0", "x");
			}
			if (Nat.IsOne(num, x))
			{
				Array.Copy(x, 0, z, 0, num);
				return;
			}
			uint[] array = Nat.Copy(num, x);
			uint[] array2 = Nat.Create(num);
			array2[0] = 1U;
			int num2 = 0;
			if ((array[0] & 1U) == 0U)
			{
				Mod.InversionStep(p, array, num, array2, ref num2);
			}
			if (Nat.IsOne(num, array))
			{
				Mod.InversionResult(p, num2, array2, z);
				return;
			}
			uint[] array3 = Nat.Copy(num, p);
			uint[] array4 = Nat.Create(num);
			int num3 = 0;
			int num4 = num;
			for (;;)
			{
				if (array[num4 - 1] != 0U || array3[num4 - 1] != 0U)
				{
					if (Nat.Gte(num, array, array3))
					{
						Nat.SubFrom(num, array3, array);
						num2 += Nat.SubFrom(num, array4, array2) - num3;
						Mod.InversionStep(p, array, num4, array2, ref num2);
						if (Nat.IsOne(num, array))
						{
							break;
						}
					}
					else
					{
						Nat.SubFrom(num, array, array3);
						num3 += Nat.SubFrom(num, array2, array4) - num2;
						Mod.InversionStep(p, array3, num4, array4, ref num3);
						if (Nat.IsOne(num, array3))
						{
							goto Block_8;
						}
					}
				}
				else
				{
					num4--;
				}
			}
			Mod.InversionResult(p, num2, array2, z);
			return;
			Block_8:
			Mod.InversionResult(p, num3, array4, z);
		}

		// Token: 0x060029B5 RID: 10677 RVA: 0x000D66C0 File Offset: 0x000D56C0
		public static uint[] Random(uint[] p)
		{
			int num = p.Length;
			uint[] array = Nat.Create(num);
			uint num2 = p[num - 1];
			num2 |= num2 >> 1;
			num2 |= num2 >> 2;
			num2 |= num2 >> 4;
			num2 |= num2 >> 8;
			num2 |= num2 >> 16;
			do
			{
				byte[] array2 = new byte[num << 2];
				Mod.RandomSource.NextBytes(array2);
				Pack.BE_To_UInt32(array2, 0, array);
				uint[] array3;
				IntPtr intPtr;
				(array3 = array)[(int)(intPtr = (IntPtr)(num - 1))] = array3[(int)intPtr] & num2;
			}
			while (Nat.Gte(num, array, p));
			return array;
		}

		// Token: 0x060029B6 RID: 10678 RVA: 0x000D6738 File Offset: 0x000D5738
		public static void Add(uint[] p, uint[] x, uint[] y, uint[] z)
		{
			int num = p.Length;
			uint num2 = Nat.Add(num, x, y, z);
			if (num2 != 0U)
			{
				Nat.SubFrom(num, p, z);
			}
		}

		// Token: 0x060029B7 RID: 10679 RVA: 0x000D6760 File Offset: 0x000D5760
		public static void Subtract(uint[] p, uint[] x, uint[] y, uint[] z)
		{
			int num = p.Length;
			int num2 = Nat.Sub(num, x, y, z);
			if (num2 != 0)
			{
				Nat.AddTo(num, p, z);
			}
		}

		// Token: 0x060029B8 RID: 10680 RVA: 0x000D6788 File Offset: 0x000D5788
		private static void InversionResult(uint[] p, int ac, uint[] a, uint[] z)
		{
			if (ac < 0)
			{
				Nat.Add(p.Length, a, p, z);
				return;
			}
			Array.Copy(a, 0, z, 0, p.Length);
		}

		// Token: 0x060029B9 RID: 10681 RVA: 0x000D67B4 File Offset: 0x000D57B4
		private static void InversionStep(uint[] p, uint[] u, int uLen, uint[] x, ref int xc)
		{
			int num = p.Length;
			int num2 = 0;
			while (u[0] == 0U)
			{
				Nat.ShiftDownWord(uLen, u, 0U);
				num2 += 32;
			}
			int trailingZeroes = Mod.GetTrailingZeroes(u[0]);
			if (trailingZeroes > 0)
			{
				Nat.ShiftDownBits(uLen, u, trailingZeroes, 0U);
				num2 += trailingZeroes;
			}
			for (int i = 0; i < num2; i++)
			{
				if ((x[0] & 1U) != 0U)
				{
					if (xc < 0)
					{
						xc += (int)Nat.AddTo(num, p, x);
					}
					else
					{
						xc += Nat.SubFrom(num, p, x);
					}
				}
				Nat.ShiftDownBit(num, x, (uint)xc);
			}
		}

		// Token: 0x060029BA RID: 10682 RVA: 0x000D683C File Offset: 0x000D583C
		private static int GetTrailingZeroes(uint x)
		{
			int num = 0;
			while ((x & 1U) == 0U)
			{
				x >>= 1;
				num++;
			}
			return num;
		}

		// Token: 0x040015C7 RID: 5575
		private static readonly SecureRandom RandomSource = new SecureRandom();
	}
}
