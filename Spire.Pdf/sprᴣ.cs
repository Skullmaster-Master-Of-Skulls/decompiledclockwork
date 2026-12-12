using System;

// Token: 0x0200099D RID: 2461
internal sealed class sprᴣ
{
	// Token: 0x06004B9D RID: 19357 RVA: 0x003C41D4 File Offset: 0x003C31D4
	internal static long ᜀ(long A_0, byte[] A_1, int A_2, int A_3)
	{
		int num = 9;
		long num3;
		long num4;
		for (;;)
		{
			int num2;
			int num5;
			switch (num)
			{
			case 0:
				if (num2 != 0)
				{
					num = 2;
					continue;
				}
				goto IL_0233;
			case 1:
				if (--num2 == 0)
				{
					num = 15;
					continue;
				}
				goto IL_02E9;
			case 2:
				goto IL_02E9;
			case 3:
				goto IL_029A;
			case 4:
				if (num2 < 16)
				{
					num = 7;
					continue;
				}
				num3 += (long)(A_1[A_2++] & byte.MaxValue);
				num4 += num3;
				num3 += (long)(A_1[A_2++] & byte.MaxValue);
				num4 += num3;
				num3 += (long)(A_1[A_2++] & byte.MaxValue);
				num4 += num3;
				num3 += (long)(A_1[A_2++] & byte.MaxValue);
				num4 += num3;
				num3 += (long)(A_1[A_2++] & byte.MaxValue);
				num4 += num3;
				num3 += (long)(A_1[A_2++] & byte.MaxValue);
				num4 += num3;
				num3 += (long)(A_1[A_2++] & byte.MaxValue);
				num4 += num3;
				num3 += (long)(A_1[A_2++] & byte.MaxValue);
				num4 += num3;
				num3 += (long)(A_1[A_2++] & byte.MaxValue);
				num4 += num3;
				num3 += (long)(A_1[A_2++] & byte.MaxValue);
				num4 += num3;
				num3 += (long)(A_1[A_2++] & byte.MaxValue);
				num4 += num3;
				num3 += (long)(A_1[A_2++] & byte.MaxValue);
				num4 += num3;
				num3 += (long)(A_1[A_2++] & byte.MaxValue);
				num4 += num3;
				num3 += (long)(A_1[A_2++] & byte.MaxValue);
				num4 += num3;
				num3 += (long)(A_1[A_2++] & byte.MaxValue);
				num4 += num3;
				num3 += (long)(A_1[A_2++] & byte.MaxValue);
				num4 += num3;
				num2 -= 16;
				num = 10;
				continue;
			case 5:
				goto IL_02A5;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_02A5;
				default:
					goto IL_02E0;
				}
				break;
			case 7:
				num = 0;
				continue;
			case 8:
				num = 13;
				continue;
			case 10:
				goto IL_0277;
			case 11:
				goto IL_02B7;
			case 12:
				goto IL_0277;
			case 13:
				num5 = sprᴣ.ᜁ;
				goto IL_0321;
			case 14:
				goto IL_029A;
			case 15:
				goto IL_0233;
			case 16:
				if (A_3 >= sprᴣ.ᜁ)
				{
					num = 8;
					continue;
				}
				num = 17;
				continue;
			case 17:
				num5 = A_3;
				goto IL_0321;
			}
			if (A_1 == null)
			{
				num = 6;
				continue;
			}
			num3 = A_0 & 65535L;
			num4 = (A_0 >> 16) & 65535L;
			num = 14;
			continue;
			IL_02A5:
			if (A_3 <= 0)
			{
				num = 11;
				continue;
			}
			if (true)
			{
			}
			num = 16;
			continue;
			IL_0233:
			num3 %= (long)sprᴣ.ᜀ;
			num4 %= (long)sprᴣ.ᜀ;
			num = 3;
			continue;
			IL_0277:
			num = 4;
			continue;
			IL_029A:
			num = 5;
			continue;
			IL_02E9:
			num3 += (long)(A_1[A_2++] & byte.MaxValue);
			num4 += num3;
			num = 1;
			continue;
			IL_0321:
			num2 = num5;
			A_3 -= num2;
			num = 12;
		}
		IL_02B7:
		return (num4 << 16) | num3;
		IL_02E0:
		if (false)
		{
		}
		return 1L;
	}

	// Token: 0x06004B9F RID: 19359 RVA: 0x003C4544 File Offset: 0x003C3544
	// Note: this type is marked as 'beforefieldinit'.
	static sprᴣ()
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		sprᴣ.ᜀ = 65521;
		sprᴣ.ᜁ = 5552;
	}

	// Token: 0x040035F7 RID: 13815
	private static int ᜀ;

	// Token: 0x040035F8 RID: 13816
	private static int ᜁ;
}
