using System;
using System.Collections;

// Token: 0x0200086E RID: 2158
internal class sprᢷ : IComparer
{
	// Token: 0x06004266 RID: 16998 RVA: 0x00358348 File Offset: 0x00357348
	int IComparer.ᜀ(object A_0, object A_1)
	{
		switch (0)
		{
		default:
		{
			int num2;
			for (;;)
			{
				int ᜀ = ((spr\u17EE)A_0).ᜀ;
				int ᜁ = ((spr\u17EE)A_0).ᜁ;
				int ᜀ2 = ((spr\u17EE)A_1).ᜀ;
				int ᜁ2 = ((spr\u17EE)A_1).ᜁ;
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return num2;
					case 1:
						return num2;
					case 2:
						num2 = ᜀ - ᜀ2;
						num = 3;
						continue;
					case 3:
						if (num2 != 0)
						{
							num = 0;
							continue;
						}
						return -1;
					case 4:
						if (num2 != 0)
						{
							num = 1;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0068;
						default:
							goto IL_00EA;
						}
						break;
					case 5:
						goto IL_0068;
					}
					break;
					IL_0068:
					if (ᜁ == ᜁ2)
					{
						if (true)
						{
						}
						num = 2;
					}
					else
					{
						num2 = ᜁ - ᜁ2;
						num = 4;
					}
				}
			}
			return num2;
			IL_00EA:
			if (false)
			{
			}
			return -1;
		}
		}
	}
}
