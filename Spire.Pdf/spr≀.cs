using System;

// Token: 0x02000615 RID: 1557
internal class spr\u2240
{
	// Token: 0x06002C95 RID: 11413 RVA: 0x0022578C File Offset: 0x0022478C
	public static double ᜀ(int A_0)
	{
		double num;
		for (;;)
		{
			num = (double)A_0 / 255.0;
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_005B;
				case 1:
					if (num <= 0.04045)
					{
						num2 = 5;
						continue;
					}
					num2 = 3;
					continue;
				case 2:
					goto IL_0079;
				case 3:
					if (num <= 1.0)
					{
						num2 = 2;
						continue;
					}
					goto IL_00D9;
				case 4:
					if (num < 0.0)
					{
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					num2 = 1;
					continue;
				case 5:
					goto IL_00D7;
				}
				break;
			}
		}
		IL_005B:
		return 0.0;
		IL_0079:
		return Math.Pow((num + 0.055) / 1.055, 2.4);
		IL_007B:
		return num / 12.92;
		IL_00D7:
		goto IL_007B;
		IL_00D9:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_007B;
		default:
			if (false)
			{
			}
			return 1.0;
		}
	}

	// Token: 0x06002C96 RID: 11414 RVA: 0x00225898 File Offset: 0x00224898
	public static int ᜀ(double A_0)
	{
		double num;
		for (;;)
		{
			num = 0.0;
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = 1.055 * Math.Pow(A_0, 0.4166666666666667) - 0.055;
					num2 = 2;
					continue;
				case 1:
					if (A_0 < 1.0)
					{
						num2 = 0;
						continue;
					}
					num = 1.0;
					num2 = 8;
					continue;
				case 2:
					goto IL_00B8;
				case 3:
					goto IL_00EB;
				case 4:
					if (A_0 < 0.0)
					{
						num2 = 7;
						continue;
					}
					num2 = 6;
					continue;
				case 5:
					goto IL_00D4;
				case 6:
					if (A_0 <= 0.0031308)
					{
						num2 = 9;
						continue;
					}
					num2 = 1;
					continue;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D4;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						num = 0.0;
						num2 = 3;
						continue;
					}
					break;
				case 8:
					goto IL_0102;
				case 9:
					num = A_0 * 12.92;
					num2 = 5;
					continue;
				}
				break;
			}
		}
		IL_00B8:
		IL_00D4:
		IL_00EB:
		IL_0102:
		return spr\u2109.ᜂ(num * 255.0);
	}

	// Token: 0x06002C97 RID: 11415 RVA: 0x00225A04 File Offset: 0x00224A04
	public static double[] ᜀ(spr\u2262 A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0095:
			goto IL_004E;
		default:
			if (false)
			{
			}
			goto IL_0034;
		}
		int num;
		double[] array;
		int num2;
		int num3;
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
				return array;
			case 1:
				goto IL_004C;
			case 2:
				goto IL_0095;
			case 3:
				if (num2 < 0)
				{
					num = 0;
					continue;
				}
				if (true)
				{
				}
				array[num2] = spr\u2240.ᜀ(num3 & 255);
				num3 >>= 8;
				num2--;
				num = 2;
				continue;
			}
			goto IL_0034;
		}
		IL_004C:
		goto IL_004E;
		IL_0034:
		num3 = A_0.ᜉ();
		array = new double[3];
		num2 = 2;
		num = 1;
		goto IL_001E;
		IL_004E:
		num = 3;
		goto IL_001E;
	}

	// Token: 0x06002C98 RID: 11416 RVA: 0x00225AAC File Offset: 0x00224AAC
	public static spr\u2262 ᜀ(double[] A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0058:
			num = 3;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_0043;
			}
			break;
		}
		int num2;
		int num4;
		for (;;)
		{
			IL_002C:
			switch (num)
			{
			case 0:
				goto IL_0070;
			case 1:
				goto IL_0099;
			case 2:
				goto IL_0056;
			case 3:
			{
				if (num2 >= A_0.Length)
				{
					num = 0;
					continue;
				}
				double num3 = A_0[num2];
				num4 <<= 8;
				num4 |= spr\u2240.ᜀ(num3);
				num2++;
				if (true)
				{
				}
				num = 1;
				continue;
			}
			}
			goto IL_0043;
		}
		IL_0056:
		goto IL_0058;
		IL_0070:
		return new spr\u2262(num4);
		IL_0099:
		goto IL_0058;
		IL_0043:
		num4 = 255;
		num2 = 0;
		num = 2;
		goto IL_002C;
	}
}
