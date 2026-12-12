using System;

// Token: 0x02000A0C RID: 2572
internal class spr\u2109
{
	// Token: 0x06004F64 RID: 20324 RVA: 0x00400588 File Offset: 0x003FF588
	private spr\u2109()
	{
	}

	// Token: 0x06004F65 RID: 20325 RVA: 0x0040059C File Offset: 0x003FF59C
	public static double ᜄ(double A_0)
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
		return 0.017453292519943295 * A_0;
	}

	// Token: 0x06004F66 RID: 20326 RVA: 0x004005E4 File Offset: 0x003FF5E4
	public static double ᜃ(double A_0)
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
		return 57.29577951308232 * A_0;
	}

	// Token: 0x06004F67 RID: 20327 RVA: 0x0040062C File Offset: 0x003FF62C
	public static double ᜁ(double A_0, double A_1, double A_2)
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
		return Math.Min(Math.Max(A_0, A_1), A_2);
	}

	// Token: 0x06004F68 RID: 20328 RVA: 0x00400674 File Offset: 0x003FF674
	public static float ᜀ(float A_0, float A_1, float A_2)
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
		return Math.Min(Math.Max(A_0, A_1), A_2);
	}

	// Token: 0x06004F69 RID: 20329 RVA: 0x004006BC File Offset: 0x003FF6BC
	public static double[] ᜀ(double[] A_0, double[] A_1)
	{
		double[] array;
		for (;;)
		{
			IL_0000:
			for (;;)
			{
				int num = A_1.Length;
				array = new double[num];
				int num2 = 0;
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						return array;
					case 1:
						goto IL_002F;
					case 2:
						goto IL_002F;
					case 3:
						if (num2 >= A_0.Length)
						{
							if (true)
							{
							}
							num3 = 0;
							continue;
						}
						array[num2 / num] += A_0[num2] * A_1[num2 % num];
						num2++;
						num3 = 1;
						continue;
					}
					break;
					IL_002F:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						num3 = 3;
						break;
					}
				}
			}
		}
		return array;
	}

	// Token: 0x06004F6A RID: 20330 RVA: 0x00400770 File Offset: 0x003FF770
	public static int ᜂ(double A_0)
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
		return (int)Math.Round(A_0);
	}

	// Token: 0x06004F6B RID: 20331 RVA: 0x004007B4 File Offset: 0x003FF7B4
	public static int ᜁ(double A_0)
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
		return (int)A_0;
	}

	// Token: 0x06004F6C RID: 20332 RVA: 0x004007F4 File Offset: 0x003FF7F4
	public static bool ᜀ(double A_0)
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
		return Math.Abs(A_0) < double.Epsilon;
	}

	// Token: 0x06004F6D RID: 20333 RVA: 0x00400840 File Offset: 0x003FF840
	public static bool ᜀ(double A_0, double A_1)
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
		return spr\u2109.ᜀ(A_0, A_1, 1E-10);
	}

	// Token: 0x06004F6E RID: 20334 RVA: 0x0040088C File Offset: 0x003FF88C
	public static bool ᜀ(double A_0, double A_1, double A_2)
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
		return Math.Abs(A_0 - A_1) < Math.Abs(A_2);
	}
}
