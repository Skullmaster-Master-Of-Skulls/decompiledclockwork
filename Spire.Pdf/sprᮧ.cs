using System;

// Token: 0x020006BB RID: 1723
internal class spr\u1BA7
{
	// Token: 0x060032E8 RID: 13032 RVA: 0x002A1504 File Offset: 0x002A0504
	public static int ᜃ(int A_0, int A_1)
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
		return A_0 >> A_1;
	}

	// Token: 0x060032E9 RID: 13033 RVA: 0x002A1548 File Offset: 0x002A0548
	public static int ᜂ(int A_0, int A_1)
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
		return spr\u1BA7.ᜃ(A_0 + (1 << A_1 - 1), A_1);
	}

	// Token: 0x060032EA RID: 13034 RVA: 0x002A1594 File Offset: 0x002A0594
	public static int ᜁ(int A_0, int A_1)
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return (A_0 + A_1 - 1) / A_1;
	}

	// Token: 0x060032EB RID: 13035 RVA: 0x002A15D8 File Offset: 0x002A05D8
	public static int ᜀ(int A_0, int A_1)
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		A_0 += A_1 - 1;
		return A_0 - A_0 % A_1;
	}

	// Token: 0x060032EC RID: 13036 RVA: 0x002A1620 File Offset: 0x002A0620
	public static void ᜀ(sprừ A_0, int A_1, byte[][] A_2, int A_3, int A_4, int A_5)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_008F;
				case 1:
					return;
				case 2:
					goto IL_002E;
				case 3:
					if (num >= A_4)
					{
						num2 = 1;
						continue;
					}
					Buffer.BlockCopy(A_0.ᜀ(A_1 + num), 0, A_2[A_3 + num], 0, A_5);
					num++;
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008F;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				}
				break;
				IL_002E:
				num2 = 3;
				continue;
				IL_008F:
				goto IL_002E;
			}
		}
	}

	// Token: 0x060032ED RID: 13037 RVA: 0x002A16C0 File Offset: 0x002A06C0
	public static void ᜀ(sprừ A_0, int A_1, sprừ A_2, int A_3, int A_4, int A_5)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num >= A_4)
					{
						num2 = 1;
						continue;
					}
					Buffer.BlockCopy(A_0.ᜀ(A_1 + num), 0, A_2.ᜀ(A_3 + num), 0, A_5);
					num++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0093;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 1:
					return;
				case 2:
					goto IL_0093;
				case 3:
					if (true)
					{
					}
					goto IL_0036;
				}
				break;
				IL_0036:
				num2 = 0;
				continue;
				IL_0093:
				goto IL_0036;
			}
		}
	}

	// Token: 0x060032EE RID: 13038 RVA: 0x002A1764 File Offset: 0x002A0764
	public static void ᜀ(byte[][] A_0, int A_1, byte[][] A_2, int A_3, int A_4, int A_5)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0091;
				case 1:
					if (true)
					{
					}
					goto IL_0036;
				case 2:
					return;
				case 3:
					if (num >= A_4)
					{
						num2 = 2;
						continue;
					}
					Buffer.BlockCopy(A_0[A_1++], 0, A_2[A_3++], 0, A_5);
					num++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0091;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				}
				break;
				IL_0036:
				num2 = 3;
				continue;
				IL_0091:
				goto IL_0036;
			}
		}
	}

	// Token: 0x060032F0 RID: 13040 RVA: 0x002A1818 File Offset: 0x002A0818
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u1BA7()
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
		spr\u1BA7.ᜀ = new int[]
		{
			0, 1, 8, 16, 9, 2, 3, 10, 17, 24,
			32, 25, 18, 11, 4, 5, 12, 19, 26, 33,
			40, 48, 41, 34, 27, 20, 13, 6, 7, 14,
			21, 28, 35, 42, 49, 56, 57, 50, 43, 36,
			29, 22, 15, 23, 30, 37, 44, 51, 58, 59,
			52, 45, 38, 31, 39, 46, 53, 60, 61, 54,
			47, 55, 62, 63, 63, 63, 63, 63, 63, 63,
			63, 63, 63, 63, 63, 63, 63, 63, 63, 63
		};
	}

	// Token: 0x04002811 RID: 10257
	public static int[] ᜀ;
}
