using System;

// Token: 0x020007BB RID: 1979
internal sealed class spr\u21A2
{
	// Token: 0x06003CDA RID: 15578 RVA: 0x0031DD2C File Offset: 0x0031CD2C
	internal long ᜀ(long A_0, byte[] A_1, int A_2, int A_3)
	{
		int num = 4;
		long num4;
		long num5;
		for (;;)
		{
			int num2;
			int num3;
			switch (num)
			{
			case 0:
				num = 7;
				continue;
			case 1:
				if (A_3 >= 5552)
				{
					num = 14;
					continue;
				}
				num = 6;
				continue;
			case 2:
				goto IL_02B4;
			case 3:
				goto IL_024D;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_030E;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 5:
				goto IL_02D2;
			case 6:
				num2 = A_3;
				goto IL_031E;
			case 7:
				if (num3 != 0)
				{
					num = 16;
					continue;
				}
				goto IL_024D;
			case 8:
				goto IL_0291;
			case 9:
				if (A_3 <= 0)
				{
					num = 5;
					continue;
				}
				num = 1;
				continue;
			case 10:
				goto IL_0291;
			case 11:
				if (--num3 == 0)
				{
					goto IL_030E;
				}
				goto IL_02E6;
			case 12:
				if (num3 < 16)
				{
					num = 0;
					continue;
				}
				if (true)
				{
				}
				num4 += (long)(A_1[A_2++] & byte.MaxValue);
				num5 += num4;
				num4 += (long)(A_1[A_2++] & byte.MaxValue);
				num5 += num4;
				num4 += (long)(A_1[A_2++] & byte.MaxValue);
				num5 += num4;
				num4 += (long)(A_1[A_2++] & byte.MaxValue);
				num5 += num4;
				num4 += (long)(A_1[A_2++] & byte.MaxValue);
				num5 += num4;
				num4 += (long)(A_1[A_2++] & byte.MaxValue);
				num5 += num4;
				num4 += (long)(A_1[A_2++] & byte.MaxValue);
				num5 += num4;
				num4 += (long)(A_1[A_2++] & byte.MaxValue);
				num5 += num4;
				num4 += (long)(A_1[A_2++] & byte.MaxValue);
				num5 += num4;
				num4 += (long)(A_1[A_2++] & byte.MaxValue);
				num5 += num4;
				num4 += (long)(A_1[A_2++] & byte.MaxValue);
				num5 += num4;
				num4 += (long)(A_1[A_2++] & byte.MaxValue);
				num5 += num4;
				num4 += (long)(A_1[A_2++] & byte.MaxValue);
				num5 += num4;
				num4 += (long)(A_1[A_2++] & byte.MaxValue);
				num5 += num4;
				num4 += (long)(A_1[A_2++] & byte.MaxValue);
				num5 += num4;
				num4 += (long)(A_1[A_2++] & byte.MaxValue);
				num5 += num4;
				num3 -= 16;
				num = 8;
				continue;
			case 13:
				goto IL_008C;
			case 14:
				num = 17;
				continue;
			case 15:
				goto IL_02B4;
			case 16:
				goto IL_02E6;
			case 17:
				num2 = 5552;
				goto IL_031E;
			}
			if (A_1 == null)
			{
				num = 13;
				continue;
			}
			num4 = A_0 & 65535L;
			num5 = (A_0 >> 16) & 65535L;
			num = 15;
			continue;
			IL_024D:
			num4 %= 65521L;
			num5 %= 65521L;
			num = 2;
			continue;
			IL_0291:
			num = 12;
			continue;
			IL_02B4:
			num = 9;
			continue;
			IL_02E6:
			num4 += (long)(A_1[A_2++] & byte.MaxValue);
			num5 += num4;
			num = 11;
			continue;
			IL_030E:
			num = 3;
			continue;
			IL_031E:
			num3 = num2;
			A_3 -= num3;
			num = 10;
		}
		IL_008C:
		return 1L;
		IL_02D2:
		return (num5 << 16) | num4;
	}

	// Token: 0x04002BD6 RID: 11222
	private const int ᜀ = 65521;

	// Token: 0x04002BD7 RID: 11223
	private const int ᜁ = 5552;
}
