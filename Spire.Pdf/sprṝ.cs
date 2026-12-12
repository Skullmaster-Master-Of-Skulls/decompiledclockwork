using System;

// Token: 0x0200082A RID: 2090
internal class sprṝ
{
	// Token: 0x06003FDD RID: 16349 RVA: 0x00333720 File Offset: 0x00332720
	private sprṝ()
	{
	}

	// Token: 0x06003FDE RID: 16350 RVA: 0x00333734 File Offset: 0x00332734
	public static long ᜁ(long A_0)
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
		return ((A_0 & 255L) << 56) | ((A_0 & 65280L) << 40) | ((A_0 & 16711680L) << 24) | ((A_0 & (long)((ulong)(-16777216))) << 8) | ((A_0 & 1095216660480L) >> 8) | ((A_0 & 280375465082880L) >> 24) | ((A_0 & 71776119061217280L) >> 40) | ((A_0 >> 56) & 255L);
	}

	// Token: 0x06003FDF RID: 16351 RVA: 0x003337D8 File Offset: 0x003327D8
	public static int ᜁ(int A_0)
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
		return (int)sprṝ.ᜀ((uint)A_0);
	}

	// Token: 0x06003FE0 RID: 16352 RVA: 0x0033381C File Offset: 0x0033281C
	public static uint ᜀ(uint A_0)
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
		return ((A_0 & 255U) << 24) | ((A_0 & 65280U) << 8) | ((A_0 & 16711680U) >> 8) | ((A_0 & 4278190080U) >> 24);
	}

	// Token: 0x06003FE1 RID: 16353 RVA: 0x00333880 File Offset: 0x00332880
	public static short ᜀ(short A_0)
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
		return (short)sprṝ.ᜀ((ushort)A_0);
	}

	// Token: 0x06003FE2 RID: 16354 RVA: 0x003338C4 File Offset: 0x003328C4
	public static ushort ᜀ(ushort A_0)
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
		return (ushort)(((int)(A_0 & 255) << 8) | ((A_0 & 65280) >> 8));
	}

	// Token: 0x06003FE3 RID: 16355 RVA: 0x00333914 File Offset: 0x00332914
	public static int ᜀ(int A_0, int A_1, bool A_2)
	{
		if (A_2)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				break;
			}
			return A_0 | A_1;
		}
		return A_0 & ~A_1;
	}

	// Token: 0x06003FE4 RID: 16356 RVA: 0x0033395C File Offset: 0x0033295C
	public static bool ᜁ(int A_0, int A_1)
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
		return (A_0 & A_1) != 0;
	}

	// Token: 0x06003FE5 RID: 16357 RVA: 0x003339A0 File Offset: 0x003329A0
	public static bool ᜀ(uint A_0, uint A_1)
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
		return (A_0 & A_1) != 0U;
	}

	// Token: 0x06003FE6 RID: 16358 RVA: 0x003339E4 File Offset: 0x003329E4
	public static bool ᜀ(ushort A_0, ushort A_1)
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
		return (A_0 & A_1) != 0;
	}

	// Token: 0x06003FE7 RID: 16359 RVA: 0x00333A28 File Offset: 0x00332A28
	public static bool ᜀ(byte A_0, byte A_1)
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
		return (A_0 & A_1) != 0;
	}

	// Token: 0x06003FE8 RID: 16360 RVA: 0x00333A6C File Offset: 0x00332A6C
	public static int ᜀ(int A_0, int A_1)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return A_0 ^ A_1;
	}

	// Token: 0x06003FE9 RID: 16361 RVA: 0x00333AAC File Offset: 0x00332AAC
	public static int ᜀ(int A_0)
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
		A_0 = (A_0 & 1431655765) + ((A_0 >> 1) & 1431655765);
		A_0 = (A_0 & 858993459) + ((A_0 >> 2) & 858993459);
		A_0 = (A_0 & 252645135) + ((A_0 >> 4) & 252645135);
		A_0 = (A_0 & 16711935) + ((A_0 >> 8) & 16711935);
		A_0 = (A_0 & 65535) + ((A_0 >> 16) & 65535);
		return A_0;
	}

	// Token: 0x06003FEA RID: 16362 RVA: 0x00333B48 File Offset: 0x00332B48
	public static int ᜀ(long A_0)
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
		A_0 = (A_0 & 6148914691236517205L) + ((A_0 >> 1) & 6148914691236517205L);
		A_0 = (A_0 & 3689348814741910323L) + ((A_0 >> 2) & 3689348814741910323L);
		A_0 = (A_0 & 1085102592571150095L) + ((A_0 >> 4) & 1085102592571150095L);
		A_0 = (A_0 & 71777214294589695L) + ((A_0 >> 8) & 71777214294589695L);
		A_0 = (A_0 & 281470681808895L) + ((A_0 >> 16) & 281470681808895L);
		A_0 = (A_0 & (long)((ulong)(-1))) + ((A_0 >> 32) & (long)((ulong)(-1)));
		return (int)A_0;
	}

	// Token: 0x06003FEB RID: 16363 RVA: 0x00333C1C File Offset: 0x00332C1C
	public static byte ᜀ(byte A_0)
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
		return (byte)(((((ulong)A_0 * 2050UL) & 139536UL) | (((ulong)A_0 * 32800UL) & 558144UL)) * 65793UL >> 16);
	}
}
