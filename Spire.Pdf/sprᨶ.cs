using System;

// Token: 0x020009C7 RID: 2503
internal class sprᨶ
{
	// Token: 0x06004D23 RID: 19747 RVA: 0x003EAE04 File Offset: 0x003E9E04
	public sprᨶ(spr\u248B A_0)
	{
		this.ᜀ = false;
		this.ᜂ = A_0;
	}

	// Token: 0x06004D24 RID: 19748 RVA: 0x003EAE28 File Offset: 0x003E9E28
	public bool ᜀ()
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

	// Token: 0x06004D25 RID: 19749 RVA: 0x003EAE6C File Offset: 0x003E9E6C
	public sprᬯ[] ᜃ()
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

	// Token: 0x06004D26 RID: 19750 RVA: 0x003EAEB0 File Offset: 0x003E9EB0
	public void ᜁ()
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
		this.ᜀ = true;
		this.ᜃ = 0;
		this.ᜁ = new sprᬯ[2];
		this.ᜄ = new double[3];
		this.ᜅ = new double[3];
		this.ᜆ = new double[3];
		this.ᜇ = new double[3];
	}

	// Token: 0x06004D27 RID: 19751 RVA: 0x003EAF38 File Offset: 0x003E9F38
	public void ᜂ()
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
		this.ᜁ[0] = spr\u249A.ᜀ(this.ᜂ, this.ᜅ[0], this.ᜄ[0], this.ᜅ[1], this.ᜄ[1], this.ᜅ[2], this.ᜄ[2]);
		this.ᜁ[1] = spr\u249A.ᜀ(this.ᜂ, this.ᜇ[0], this.ᜆ[0], this.ᜇ[1], this.ᜆ[1], this.ᜇ[2], this.ᜆ[2]);
		this.ᜀ = false;
	}

	// Token: 0x06004D28 RID: 19752 RVA: 0x003EB000 File Offset: 0x003EA000
	public void ᜀ(double A_0, double A_1)
	{
		for (;;)
		{
			int num = this.ᜃ;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0130;
				case 1:
					switch (num)
					{
					case 0:
						this.ᜈ = A_0;
						this.ᜉ = A_1;
						num2 = 3;
						continue;
					case 1:
						this.ᜅ[this.ᜃ - 1] = A_0 + this.ᜈ;
						this.ᜄ[this.ᜃ - 1] = A_1 + this.ᜉ;
						num2 = 4;
						continue;
					case 2:
					case 3:
						this.ᜅ[this.ᜃ - 1] = A_0;
						this.ᜄ[this.ᜃ - 1] = A_1;
						num2 = 6;
						continue;
					case 4:
					case 5:
					case 6:
						this.ᜇ[this.ᜃ - 4] = A_0;
						this.ᜆ[this.ᜃ - 4] = A_1;
						goto IL_0125;
					default:
						num2 = 5;
						continue;
					}
					break;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0125;
					default:
						goto IL_00F2;
					}
					break;
				case 3:
					goto IL_014B;
				case 4:
					goto IL_00CC;
				case 5:
					num2 = 2;
					continue;
				case 6:
					goto IL_008E;
				}
				break;
				IL_0125:
				num2 = 0;
			}
		}
		IL_008E:
		IL_00CC:
		goto IL_0157;
		IL_00F2:
		if (false)
		{
		}
		if (true)
		{
		}
		IL_0130:
		IL_014B:
		IL_0157:
		this.ᜃ++;
	}

	// Token: 0x04003805 RID: 14341
	private bool ᜀ;

	// Token: 0x04003806 RID: 14342
	private sprᬯ[] ᜁ;

	// Token: 0x04003807 RID: 14343
	private spr\u248B ᜂ;

	// Token: 0x04003808 RID: 14344
	private int ᜃ;

	// Token: 0x04003809 RID: 14345
	private double[] ᜄ;

	// Token: 0x0400380A RID: 14346
	private double[] ᜅ;

	// Token: 0x0400380B RID: 14347
	private double[] ᜆ;

	// Token: 0x0400380C RID: 14348
	private double[] ᜇ;

	// Token: 0x0400380D RID: 14349
	private double ᜈ;

	// Token: 0x0400380E RID: 14350
	private double ᜉ;
}
