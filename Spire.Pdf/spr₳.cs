using System;

// Token: 0x020008A3 RID: 2211
internal class spr\u20B3
{
	// Token: 0x06004448 RID: 17480 RVA: 0x0036C8A0 File Offset: 0x0036B8A0
	public static void ᜀ(ref long A_0, byte[] A_1, int A_2, int A_3)
	{
		switch (0)
		{
		default:
		{
			uint num;
			uint num2;
			uint num3;
			for (;;)
			{
				num = (uint)A_0;
				num2 = num & 65535U;
				num3 = num >> 16;
				int num4 = 5;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_00DA;
					case 1:
					{
						if (A_3 <= 0)
						{
							num4 = 0;
							continue;
						}
						int num5 = Math.Min(A_3, 3800);
						A_3 -= num5;
						num4 = 4;
						continue;
					}
					case 2:
					{
						int num5;
						if (--num5 < 0)
						{
							goto IL_0091;
						}
						num2 += (uint)(A_1[A_2++] & byte.MaxValue);
						num3 += num2;
						num4 = 6;
						continue;
					}
					case 3:
						goto IL_00BE;
					case 4:
						goto IL_0076;
					case 5:
						goto IL_00BE;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0091;
						default:
							if (false)
							{
							}
							goto IL_0076;
						}
						break;
					case 7:
						num2 %= 65521U;
						num3 %= 65521U;
						if (true)
						{
						}
						num4 = 3;
						continue;
					}
					break;
					IL_0076:
					num4 = 2;
					continue;
					IL_0091:
					num4 = 7;
					continue;
					IL_00BE:
					num4 = 1;
				}
			}
			IL_00DA:
			num = (num3 << 16) | num2;
			A_0 = (long)((ulong)num);
			return;
		}
		}
	}

	// Token: 0x06004449 RID: 17481 RVA: 0x0036C9D8 File Offset: 0x0036B9D8
	public static long ᜀ(byte[] A_0, int A_1, int A_2)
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
		long num = 1L;
		spr\u20B3.ᜀ(ref num, A_0, A_1, A_2);
		return num;
	}

	// Token: 0x04003154 RID: 12628
	private const int ᜀ = 16;

	// Token: 0x04003155 RID: 12629
	private const int ᜁ = 65521;

	// Token: 0x04003156 RID: 12630
	private const int ᜂ = 3800;
}
