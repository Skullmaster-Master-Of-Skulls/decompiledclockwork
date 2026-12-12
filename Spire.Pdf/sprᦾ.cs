using System;
using System.Drawing;

// Token: 0x02000C42 RID: 3138
internal class sprᦾ
{
	// Token: 0x06006154 RID: 24916 RVA: 0x004D81F4 File Offset: 0x004D71F4
	internal static bool ᜀ(sprἂ A_0, sprἂ A_1, spr᮱ A_2)
	{
		bool flag;
		for (;;)
		{
			flag = spr\u2499.ᜄ(A_0, A_1);
			flag &= spr\u2499.ᜆ(A_0, A_1);
			if (true)
			{
			}
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						goto IL_0043;
					}
					return flag;
				case 1:
					return flag;
				case 2:
				{
					spr\u1DBB spr_u1DBB = A_2.ᜂ(RectangleF.Union(A_0.ᜆ(), A_1.ᜆ()));
					flag &= !spr_u1DBB.ᜁ();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0043;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				}
				}
				break;
				IL_0043:
				num = 2;
			}
		}
		return flag;
	}
}
