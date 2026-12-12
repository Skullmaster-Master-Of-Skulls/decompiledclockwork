using System;

// Token: 0x02000B14 RID: 2836
internal class spr\u1DD9 : spr\u219A
{
	// Token: 0x060058D8 RID: 22744 RVA: 0x00477214 File Offset: 0x00476214
	double spr\u219A.ᜀ(spr\u22C7 A_0, spr\u22C7 A_1)
	{
		double num3;
		for (;;)
		{
			IL_0018:
			int num;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0064:
				if (num >= A_0.ᜀ())
				{
					num2 = 1;
				}
				else
				{
					num3 += Math.Abs(A_0.ᜀ(num) - A_1.ᜀ(num));
					num++;
					num2 = 3;
				}
				break;
			case 1:
				goto IL_0038;
			default:
				goto IL_0038;
			}
			for (;;)
			{
				IL_0002:
				switch (num2)
				{
				case 0:
					goto IL_0064;
				case 1:
					return num3;
				case 2:
					goto IL_005C;
				case 3:
					goto IL_005C;
				}
				goto IL_0018;
				IL_005C:
				num2 = 0;
			}
			IL_0038:
			if (true)
			{
			}
			if (false)
			{
			}
			num3 = 0.0;
			num = 0;
			num2 = 2;
			goto IL_0002;
		}
		return num3;
	}
}
