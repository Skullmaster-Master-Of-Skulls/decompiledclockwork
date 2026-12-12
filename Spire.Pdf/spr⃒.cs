using System;

// Token: 0x02000920 RID: 2336
internal struct spr\u20D2 : IComparable
{
	// Token: 0x060047BB RID: 18363 RVA: 0x00390714 File Offset: 0x0038F714
	public bool ᜀ()
	{
		int num = 2;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				goto IL_006C;
			case 1:
				goto IL_0081;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006C;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 3:
				if (this.ᜁ == this.ᜂ)
				{
					num = 4;
					continue;
				}
				goto IL_006E;
			case 4:
				num = 1;
				continue;
			case 5:
				goto IL_0076;
			}
			if (this.ᜀ == this.ᜁ)
			{
				num = 0;
				continue;
			}
			goto IL_006E;
			IL_006C:
			num = 3;
			continue;
			IL_006E:
			num = 5;
		}
		IL_0076:
		return false;
		IL_0081:
		return this.ᜂ == 0;
	}

	// Token: 0x060047BC RID: 18364 RVA: 0x003907D0 File Offset: 0x0038F7D0
	public int ᜀ(object A_0)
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
		spr\u20D2 spr_u20D = (spr\u20D2)A_0;
		return this.ᜀ - spr_u20D.ᜀ;
	}

	// Token: 0x040033B1 RID: 13233
	public int ᜀ;

	// Token: 0x040033B2 RID: 13234
	public int ᜁ;

	// Token: 0x040033B3 RID: 13235
	public int ᜂ;
}
