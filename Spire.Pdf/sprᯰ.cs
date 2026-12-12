using System;

// Token: 0x020004BE RID: 1214
internal class spr\u1BF0
{
	// Token: 0x060020B6 RID: 8374 RVA: 0x00198144 File Offset: 0x00197144
	public static bool ᜀ(double A_0, double A_1, double A_2)
	{
		int num = 5;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 6;
				continue;
			case 1:
				num = 4;
				continue;
			case 2:
				goto IL_0064;
			case 3:
				if (A_0 > A_1)
				{
					num = 2;
					continue;
				}
				return false;
			case 4:
				goto IL_00A8;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A8;
				default:
					if (false)
					{
					}
					if (A_0 < A_1)
					{
						num = 1;
						continue;
					}
					goto IL_0050;
				}
				break;
			case 7:
				goto IL_0050;
			}
			if (A_0 != A_1)
			{
				num = 0;
				continue;
			}
			return true;
			IL_0050:
			num = 3;
			continue;
			IL_00A8:
			if (A_0 > A_1 - A_2)
			{
				return true;
			}
			num = 7;
		}
		IL_0064:
		if (true)
		{
		}
		return A_0 < A_1 + A_2;
	}
}
