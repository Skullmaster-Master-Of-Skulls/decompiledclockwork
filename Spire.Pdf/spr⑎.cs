using System;

// Token: 0x0200084D RID: 2125
internal class spr\u244E : spr\u219A
{
	// Token: 0x0600415A RID: 16730 RVA: 0x00349354 File Offset: 0x00348354
	internal spr\u244E(spr\u22C7 A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x0600415B RID: 16731 RVA: 0x00349370 File Offset: 0x00348370
	double spr\u219A.ᜀ(spr\u22C7 A_0, spr\u22C7 A_1)
	{
		double num;
		for (;;)
		{
			num = 0.0;
			int num2 = 0;
			int num3 = 0;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (true)
					{
					}
					goto IL_0036;
				case 1:
					return num;
				case 2:
					goto IL_0036;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return num;
					default:
						if (false)
						{
						}
						if (num2 >= A_0.ᜀ())
						{
							num3 = 1;
							continue;
						}
						num += Math.Abs(A_0.ᜀ(num2) - A_1.ᜀ(num2)) * this.ᜀ.ᜀ(num2);
						num2++;
						num3 = 2;
						continue;
					}
					break;
				}
				break;
				IL_0036:
				num3 = 3;
			}
		}
		return num;
	}

	// Token: 0x04002E6F RID: 11887
	private spr\u22C7 ᜀ;
}
