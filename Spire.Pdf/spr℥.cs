using System;

// Token: 0x020008DC RID: 2268
internal class spr\u2125
{
	// Token: 0x060045EC RID: 17900 RVA: 0x0037E4B8 File Offset: 0x0037D4B8
	public spr\u2125(int A_0, double A_1)
	{
		this.ᜁ = A_1;
		this.ᜂ = A_0;
		this.ᜃ = A_1 * (double)A_0 / 72.0;
		this.ᜀ = new byte[(int)Math.Ceiling(this.ᜃ / 8.0), (int)Math.Ceiling(this.ᜃ)];
		this.ᜄ = 0;
		this.ᜅ = 0;
	}

	// Token: 0x060045ED RID: 17901 RVA: 0x0037E52C File Offset: 0x0037D52C
	public byte[,] ᜂ()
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
		return this.ᜀ;
	}

	// Token: 0x060045EE RID: 17902 RVA: 0x0037E570 File Offset: 0x0037D570
	public double ᜀ()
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
		return this.ᜁ;
	}

	// Token: 0x060045EF RID: 17903 RVA: 0x0037E5B4 File Offset: 0x0037D5B4
	public double ᜄ()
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
		return this.ᜃ;
	}

	// Token: 0x060045F0 RID: 17904 RVA: 0x0037E5F8 File Offset: 0x0037D5F8
	public int ᜁ()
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
		return this.ᜂ;
	}

	// Token: 0x060045F1 RID: 17905 RVA: 0x0037E63C File Offset: 0x0037D63C
	public int ᜆ()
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
		return this.ᜄ;
	}

	// Token: 0x060045F2 RID: 17906 RVA: 0x0037E680 File Offset: 0x0037D680
	public void ᜁ(int A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x060045F3 RID: 17907 RVA: 0x0037E6C4 File Offset: 0x0037D6C4
	public int ᜃ()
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
		return this.ᜅ;
	}

	// Token: 0x060045F4 RID: 17908 RVA: 0x0037E708 File Offset: 0x0037D708
	public void ᜂ(int A_0)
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
		this.ᜅ = A_0;
	}

	// Token: 0x060045F5 RID: 17909 RVA: 0x0037E74C File Offset: 0x0037D74C
	public int ᜅ()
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
		return this.ᜆ;
	}

	// Token: 0x060045F6 RID: 17910 RVA: 0x0037E790 File Offset: 0x0037D790
	public void ᜀ(int A_0)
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
		this.ᜆ = A_0;
	}

	// Token: 0x060045F7 RID: 17911 RVA: 0x0037E7D4 File Offset: 0x0037D7D4
	public void ᜀ(int A_0, int A_1)
	{
		for (;;)
		{
			int num = A_0 - this.ᜄ;
			int num2 = A_1 - this.ᜅ;
			int num3 = 1;
			for (;;)
			{
				if (true)
				{
				}
				int num4;
				switch (num3)
				{
				case 0:
					if (num >= 8)
					{
						goto IL_0087;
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
						num3 = 2;
						continue;
					}
					break;
				case 1:
					if (num >= 0)
					{
						num3 = 6;
						continue;
					}
					return;
				case 2:
					try
					{
						ref byte ptr = ref this.ᜂ()[num4, num2];
						ptr |= (byte)(1 << num);
						return;
					}
					catch (IndexOutOfRangeException)
					{
						return;
					}
					goto IL_0087;
				case 3:
					goto IL_00D1;
				case 4:
					goto IL_00C2;
				case 5:
					goto IL_00D1;
				case 6:
					num3 = 7;
					continue;
				case 7:
					if (num2 >= 0)
					{
						num3 = 4;
						continue;
					}
					return;
				}
				break;
				IL_0087:
				num -= 8;
				num4++;
				num3 = 5;
				continue;
				IL_00C2:
				num4 = 0;
				num3 = 3;
				continue;
				IL_00D1:
				num3 = 0;
			}
		}
	}

	// Token: 0x04003285 RID: 12933
	private byte[,] ᜀ;

	// Token: 0x04003286 RID: 12934
	private double ᜁ;

	// Token: 0x04003287 RID: 12935
	private int ᜂ;

	// Token: 0x04003288 RID: 12936
	private double ᜃ;

	// Token: 0x04003289 RID: 12937
	private int ᜄ;

	// Token: 0x0400328A RID: 12938
	private int ᜅ;

	// Token: 0x0400328B RID: 12939
	private int ᜆ;
}
