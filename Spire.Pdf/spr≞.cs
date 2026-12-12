using System;

// Token: 0x02000A1F RID: 2591
internal class spr\u225E
{
	// Token: 0x06005000 RID: 20480 RVA: 0x0040A640 File Offset: 0x00409640
	internal spr\u225E(sprᜎ A_0)
	{
		this.ᜆ = A_0;
		this.ᜃ = A_0.ᜀ();
		this.ᜂ = A_0.ᜁ();
	}

	// Token: 0x06005001 RID: 20481 RVA: 0x0040A674 File Offset: 0x00409674
	internal void ᜀ(int A_0, int A_1)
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
		this.ᜀ = A_0;
		this.ᜁ = A_1;
		this.ᜅ = 0;
	}

	// Token: 0x06005002 RID: 20482 RVA: 0x0040A6C4 File Offset: 0x004096C4
	internal int ᜀ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0043;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num = 1;
					continue;
				}
				break;
			case 1:
				if (this.ᜁ < this.ᜃ)
				{
					num = 6;
					continue;
				}
				return 0;
			case 3:
				goto IL_00E8;
			case 4:
				goto IL_008A;
			case 5:
				if (this.ᜀ < 0)
				{
					num = 4;
					continue;
				}
				goto IL_00EA;
			case 6:
				num = 7;
				continue;
			case 7:
				if (this.ᜀ >= this.ᜂ)
				{
					num = 3;
					continue;
				}
				num = 5;
				continue;
			}
			goto IL_003A;
			IL_0043:
			num = 0;
			continue;
			IL_003A:
			if (this.ᜁ >= 0)
			{
				goto IL_0043;
			}
			return 0;
		}
		IL_008A:
		this.ᜀ++;
		return 0;
		IL_00E8:
		return 0;
		IL_00EA:
		int num2 = this.ᜆ.ᜂ(this.ᜀ, this.ᜁ);
		this.ᜀ++;
		return num2;
	}

	// Token: 0x040039D4 RID: 14804
	private int ᜀ;

	// Token: 0x040039D5 RID: 14805
	private int ᜁ;

	// Token: 0x040039D6 RID: 14806
	private int ᜂ;

	// Token: 0x040039D7 RID: 14807
	private int ᜃ;

	// Token: 0x040039D8 RID: 14808
	private int ᜄ;

	// Token: 0x040039D9 RID: 14809
	private int ᜅ;

	// Token: 0x040039DA RID: 14810
	private sprᜎ ᜆ;
}
