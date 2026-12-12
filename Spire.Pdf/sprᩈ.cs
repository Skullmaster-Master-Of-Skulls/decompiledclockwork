using System;

// Token: 0x0200041D RID: 1053
internal class sprᩈ
{
	// Token: 0x06001ACE RID: 6862 RVA: 0x0015249C File Offset: 0x0015149C
	public static uint ᜁ(uint A_0, uint A_1)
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
		return A_0 & ~(A_1 - 1U);
	}

	// Token: 0x06001ACF RID: 6863 RVA: 0x001524E0 File Offset: 0x001514E0
	public static uint ᜀ(uint A_0, uint A_1)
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
		return sprᩈ.ᜁ(A_0 + (A_1 - 1U), A_1);
	}

	// Token: 0x06001AD0 RID: 6864 RVA: 0x00152528 File Offset: 0x00151528
	public static long ᜂ(long A_0)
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
		return A_0 & -64L;
	}

	// Token: 0x06001AD1 RID: 6865 RVA: 0x00152568 File Offset: 0x00151568
	public static long ᜁ(long A_0)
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
		return sprᩈ.ᜂ(A_0 + 32L);
	}

	// Token: 0x06001AD2 RID: 6866 RVA: 0x001525B0 File Offset: 0x001515B0
	public static long ᜀ(long A_0)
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
		return sprᩈ.ᜂ(A_0 + 63L);
	}

	// Token: 0x06001AD3 RID: 6867 RVA: 0x001525F8 File Offset: 0x001515F8
	public static long ᜁ(long A_0, long A_1)
	{
		int num;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0093:
			A_1 = -A_1;
			num = -num;
			num2 = 5;
			break;
		default:
			if (false)
			{
			}
			goto IL_004E;
		}
		long num3;
		for (;;)
		{
			IL_0028:
			switch (num2)
			{
			case 0:
				if (A_0 < 0L)
				{
					if (true)
					{
					}
					num2 = 6;
					continue;
				}
				goto IL_00BA;
			case 1:
				goto IL_00BA;
			case 2:
				goto IL_0091;
			case 3:
				goto IL_00D5;
			case 4:
				if (A_1 < 0L)
				{
					num2 = 3;
					continue;
				}
				goto IL_006F;
			case 5:
				goto IL_006F;
			case 6:
				A_0 = -A_0;
				num = -1;
				num2 = 1;
				continue;
			case 7:
				if (num <= 0)
				{
					num2 = 2;
					continue;
				}
				return num3;
			}
			goto IL_004E;
			IL_006F:
			num3 = A_0 * A_1 + 32768L >> 16;
			num2 = 7;
			continue;
			IL_00BA:
			num2 = 4;
		}
		IL_0091:
		return -num3;
		IL_00D5:
		goto IL_0093;
		IL_004E:
		num = 1;
		num2 = 0;
		goto IL_0028;
	}

	// Token: 0x06001AD4 RID: 6868 RVA: 0x001526E0 File Offset: 0x001516E0
	public static long ᜀ(long A_0, long A_1)
	{
		long num3;
		for (;;)
		{
			int num = 1;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 == 0L)
					{
						num2 = 2;
						continue;
					}
					num3 = ((A_0 << 16) + (A_1 >> 1)) / A_1;
					num2 = 6;
					continue;
				case 1:
					return num3;
				case 2:
					num3 = 2147483647L;
					num2 = 7;
					continue;
				case 3:
					if (A_1 < 0L)
					{
						num2 = 4;
						continue;
					}
					goto IL_00DA;
				case 4:
					A_1 = -A_1;
					num = -num;
					num2 = 9;
					continue;
				case 5:
					if (A_0 < 0L)
					{
						num2 = 10;
						continue;
					}
					goto IL_008C;
				case 6:
					if (true)
					{
					}
					goto IL_00BE;
				case 7:
					goto IL_00BE;
				case 8:
					goto IL_008C;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B1;
					default:
						if (false)
						{
						}
						goto IL_00DA;
					}
					break;
				case 10:
					A_0 = -A_0;
					num = -1;
					goto IL_00B1;
				case 11:
					if (num >= 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_012D;
				}
				break;
				IL_008C:
				num2 = 3;
				continue;
				IL_00B1:
				num2 = 8;
				continue;
				IL_00BE:
				num2 = 11;
				continue;
				IL_00DA:
				num2 = 0;
			}
		}
		return num3;
		IL_012D:
		return -num3;
	}
}
