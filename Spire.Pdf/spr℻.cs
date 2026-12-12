using System;

// Token: 0x02000841 RID: 2113
internal class spr\u213B
{
	// Token: 0x060040E4 RID: 16612 RVA: 0x003450DC File Offset: 0x003440DC
	internal int ᜁ()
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

	// Token: 0x060040E5 RID: 16613 RVA: 0x00345120 File Offset: 0x00344120
	internal spr\u213B(int A_0)
	{
		this.ᜀ = A_0;
		this.ᜁ = new int[A_0];
		this.ᜀ();
	}

	// Token: 0x060040E6 RID: 16614 RVA: 0x0034514C File Offset: 0x0034414C
	internal void ᜀ()
	{
		for (;;)
		{
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					if (true)
					{
					}
					goto IL_002C;
				case 2:
					goto IL_002C;
				case 3:
					if (num >= this.ᜀ)
					{
						num2 = 0;
						continue;
					}
					this.ᜁ[num] = 0;
					num++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				}
				break;
				IL_002C:
				num2 = 3;
			}
		}
	}

	// Token: 0x060040E7 RID: 16615 RVA: 0x003451E0 File Offset: 0x003441E0
	internal void ᜀ(int A_0, int A_1, int A_2)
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
		this.ᜁ[A_0] = (A_1 << A_1) + A_2;
	}

	// Token: 0x060040E8 RID: 16616 RVA: 0x0034522C File Offset: 0x0034422C
	internal int ᜀ(int A_0)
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
		return this.ᜁ[A_0];
	}

	// Token: 0x060040E9 RID: 16617 RVA: 0x00345270 File Offset: 0x00344270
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
		this.ᜁ[A_0] = A_1;
	}

	// Token: 0x060040EA RID: 16618 RVA: 0x003452B4 File Offset: 0x003442B4
	internal void ᜀ(spr\u213B A_0)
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
		Array.Copy(A_0.ᜁ, 0, this.ᜁ, 0, this.ᜀ);
	}

	// Token: 0x060040EB RID: 16619 RVA: 0x00345308 File Offset: 0x00344308
	internal spr\u213B ᜂ()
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
		spr\u213B spr_u213B = new spr\u213B(this.ᜀ);
		Array.Copy(this.ᜁ, 0, spr_u213B.ᜁ, 0, this.ᜀ);
		return spr_u213B;
	}

	// Token: 0x04002E45 RID: 11845
	private int ᜀ;

	// Token: 0x04002E46 RID: 11846
	private int[] ᜁ;
}
