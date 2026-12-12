using System;

// Token: 0x02000567 RID: 1383
internal class sprᯃ : spr\u2202
{
	// Token: 0x060025D4 RID: 9684 RVA: 0x001D1100 File Offset: 0x001D0100
	public sprᯃ()
	{
	}

	// Token: 0x060025D5 RID: 9685 RVA: 0x001D1114 File Offset: 0x001D0114
	public sprᯃ(spr᪉ A_0)
	{
		base.ᜀ(A_0);
	}

	// Token: 0x060025D6 RID: 9686 RVA: 0x001D1130 File Offset: 0x001D0130
	public override spr\u2262 ᜀ(spr\u2262 A_0)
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
		int num = this.ᜀ(A_0.ᜃ());
		int num2 = this.ᜀ(A_0.ᜆ());
		int num3 = this.ᜀ(A_0.ᜄ());
		return new spr\u2262(A_0.ᜁ(), num, num2, num3);
	}

	// Token: 0x060025D7 RID: 9687 RVA: 0x001D11A0 File Offset: 0x001D01A0
	private int ᜀ(int A_0)
	{
		double num;
		for (;;)
		{
			for (;;)
			{
				num = spr\u2240.ᜀ(A_0);
				double num2 = base.ᜂ().ᜀ();
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_00AD;
					case 1:
						if (true)
						{
						}
						if (num2 > 0.0)
						{
							num3 = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num *= 1.0 + num2;
							num3 = 2;
							continue;
						}
						break;
					case 2:
						goto IL_0090;
					case 3:
						num = num * num2 + (1.0 - num2);
						num3 = 0;
						continue;
					}
					break;
				}
			}
		}
		IL_0090:
		IL_00AD:
		return spr\u2240.ᜀ(num);
	}

	// Token: 0x060025D8 RID: 9688 RVA: 0x001D1264 File Offset: 0x001D0264
	protected override spr\u2202 ᜀ()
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
		return new sprᯃ();
	}
}
