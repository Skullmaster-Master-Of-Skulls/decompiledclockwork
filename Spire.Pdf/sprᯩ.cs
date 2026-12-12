using System;

// Token: 0x020007A5 RID: 1957
internal class spr\u1BE9
{
	// Token: 0x06003BA9 RID: 15273 RVA: 0x00305EF0 File Offset: 0x00304EF0
	private spr\u1BE9()
	{
	}

	// Token: 0x06003BAA RID: 15274 RVA: 0x00305F04 File Offset: 0x00304F04
	public static spr\u2262 ᜀ(spr\u2262 A_0, spr\u2262 A_1, double A_2)
	{
		int num = 1;
		double[] array;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0099;
			case 2:
				goto IL_0082;
			case 3:
				return A_1;
			case 4:
				return A_0;
			case 5:
				goto IL_0082;
			case 6:
			{
				int num2;
				if (num2 >= 3)
				{
					num = 0;
					continue;
				}
				if (true)
				{
				}
				double[] array2;
				array[num2] = array2[num2] * A_2 + array[num2] * (1.0 - A_2);
				num2++;
				num = 5;
				continue;
			}
			case 7:
				goto IL_00C2;
			}
			if (A_2 == 0.0)
			{
				num = 3;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00C2;
			default:
				if (false)
				{
				}
				num = 7;
				continue;
			}
			IL_0082:
			num = 6;
			continue;
			IL_00C2:
			if (A_2 == 1.0)
			{
				num = 4;
			}
			else
			{
				double[] array2 = spr\u1BE9.ᜀ(A_0);
				array = spr\u1BE9.ᜀ(A_1);
				int num2 = 0;
				num = 2;
			}
		}
		return A_1;
		IL_0099:
		return spr\u1BE9.ᜀ(array);
	}

	// Token: 0x06003BAB RID: 15275 RVA: 0x00306010 File Offset: 0x00305010
	internal static double[] ᜀ(spr\u2262 A_0)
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
		return spr\u2109.ᜀ(spr\u1BE9.ᜀ, spr\u2240.ᜀ(A_0));
	}

	// Token: 0x06003BAC RID: 15276 RVA: 0x0030605C File Offset: 0x0030505C
	internal static spr\u2262 ᜀ(double[] A_0)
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
		return spr\u2240.ᜀ(spr\u2109.ᜀ(spr\u1BE9.ᜁ, A_0));
	}

	// Token: 0x06003BAD RID: 15277 RVA: 0x003060A8 File Offset: 0x003050A8
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u1BE9()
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
		spr\u1BE9.ᜀ = new double[] { 0.4360747, 0.3850649, 0.1430804, 0.2225045, 0.7168786, 0.0606169, 0.0139322, 0.0971045, 0.7141733 };
		spr\u1BE9.ᜁ = new double[] { 3.1338561, -1.6168667, -0.4906146, -0.9787684, 1.9161415, 0.033454, 0.0719453, -0.2289914, 1.4052427 };
	}

	// Token: 0x04002B69 RID: 11113
	private static readonly double[] ᜀ;

	// Token: 0x04002B6A RID: 11114
	private static readonly double[] ᜁ;
}
