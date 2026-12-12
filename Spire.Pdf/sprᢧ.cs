using System;
using System.IO;

// Token: 0x0200099F RID: 2463
internal class sprᢧ
{
	// Token: 0x06004BA7 RID: 19367 RVA: 0x003C52DC File Offset: 0x003C42DC
	internal static long ᜀ(uint A_0, bool A_1)
	{
		if (A_1)
		{
			for (;;)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0023;
				}
			}
			IL_0023:
			if (false)
			{
			}
			return (long)((ulong)((A_0 + 1U) * 512U));
		}
		return (long)((ulong)(A_0 * 64U));
	}

	// Token: 0x06004BA8 RID: 19368 RVA: 0x003C532C File Offset: 0x003C432C
	internal static uint ᜀ(long A_0, bool A_1)
	{
		if (A_1)
		{
			for (;;)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0023;
				}
			}
			IL_0023:
			if (false)
			{
			}
			return (uint)(A_0 / 512L - 1L);
		}
		return (uint)(A_0 / 64L);
	}

	// Token: 0x06004BA9 RID: 19369 RVA: 0x003C5380 File Offset: 0x003C4380
	internal static void ᜀ(BinaryWriter A_0)
	{
		for (;;)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0.BaseStream.Position % 512L == 0L)
					{
						num = 2;
						continue;
					}
					A_0.Write(uint.MaxValue);
					num = 3;
					continue;
				case 2:
					goto IL_0048;
				}
				IL_0022:
				num = 0;
				continue;
				goto IL_0022;
			}
			IL_0048:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0071;
			}
		}
		IL_0071:
		if (true)
		{
		}
		if (false)
		{
		}
	}

	// Token: 0x04003611 RID: 13841
	internal const int ᜀ = 512;

	// Token: 0x04003612 RID: 13842
	internal const int ᜁ = 64;

	// Token: 0x04003613 RID: 13843
	internal const int ᜂ = 4;

	// Token: 0x04003614 RID: 13844
	internal const int ᜃ = 128;

	// Token: 0x04003615 RID: 13845
	internal const int ᜄ = 127;
}
