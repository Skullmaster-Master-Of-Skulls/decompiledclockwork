using System;

// Token: 0x02000A0E RID: 2574
internal struct spr᪅
{
	// Token: 0x06004F79 RID: 20345 RVA: 0x00401028 File Offset: 0x00400028
	public spr᪅(float A_0, float A_1, float A_2)
	{
		this.ᜀ = 255;
		this.ᜂ = spr\u2109.ᜀ(A_0, 0f, 255f);
		this.ᜃ = spr\u2109.ᜀ(A_1, 0f, 255f);
		this.ᜁ = spr\u2109.ᜀ(A_2, 0f, 255f);
	}

	// Token: 0x06004F7A RID: 20346 RVA: 0x00401084 File Offset: 0x00400084
	public spr᪅(int A_0, float A_1, float A_2, float A_3)
	{
		this.ᜀ = A_0;
		this.ᜂ = spr\u2109.ᜀ(A_1, 0f, 255f);
		this.ᜃ = spr\u2109.ᜀ(A_2, 0f, 255f);
		this.ᜁ = spr\u2109.ᜀ(A_3, 0f, 255f);
	}

	// Token: 0x06004F7B RID: 20347 RVA: 0x004010DC File Offset: 0x004000DC
	public spr᪅(spr\u2262 A_0)
	{
		this.ᜀ = A_0.ᜁ();
		this.ᜂ = 0f;
		this.ᜃ = 0f;
		this.ᜁ = 0f;
		float num = (float)A_0.ᜃ();
		float num2 = (float)A_0.ᜆ();
		float num3 = (float)A_0.ᜄ();
		float num4 = Math.Max(num, Math.Max(num2, num3));
		if (num4 <= 0f)
		{
			return;
		}
		float num5 = Math.Min(num, Math.Min(num2, num3));
		float num6 = num4 - num5;
		if (num4 > num5)
		{
			if (num2 == num4)
			{
				this.ᜂ = (num3 - num) / num6 * 60f + 120f;
			}
			else if (num3 == num4)
			{
				this.ᜂ = (num - num2) / num6 * 60f + 240f;
			}
			else if (num3 > num2)
			{
				this.ᜂ = (num2 - num3) / num6 * 60f + 360f;
			}
			else
			{
				this.ᜂ = (num2 - num3) / num6 * 60f;
			}
			if (this.ᜂ < 0f)
			{
				this.ᜂ += 360f;
			}
		}
		else
		{
			this.ᜂ = 0f;
		}
		this.ᜂ *= 0.7083333f;
		this.ᜃ = num6 / num4 * 255f;
		this.ᜁ = num4;
	}

	// Token: 0x06004F7C RID: 20348 RVA: 0x0040123C File Offset: 0x0040023C
	public float ᜁ()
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
		return this.ᜂ;
	}

	// Token: 0x06004F7D RID: 20349 RVA: 0x00401280 File Offset: 0x00400280
	public float ᜄ()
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
		return this.ᜃ;
	}

	// Token: 0x06004F7E RID: 20350 RVA: 0x004012C4 File Offset: 0x004002C4
	public float ᜃ()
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
		return this.ᜁ;
	}

	// Token: 0x06004F7F RID: 20351 RVA: 0x00401308 File Offset: 0x00400308
	public void ᜀ(float A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06004F80 RID: 20352 RVA: 0x0040134C File Offset: 0x0040034C
	public int ᜀ()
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

	// Token: 0x06004F81 RID: 20353 RVA: 0x00401390 File Offset: 0x00400390
	public spr\u2262 ᜂ()
	{
		switch (0)
		{
		default:
		{
			double num;
			double num2;
			double num3;
			for (;;)
			{
				num = (double)this.ᜁ;
				num2 = (double)this.ᜁ;
				num3 = (double)this.ᜁ;
				int num4 = 3;
				for (;;)
				{
					double num5;
					double num6;
					double num7;
					double num8;
					switch (num4)
					{
					case 0:
						if (num5 < 240.0)
						{
							num4 = 6;
							continue;
						}
						num4 = 16;
						continue;
					case 1:
						goto IL_0229;
					case 2:
						if (num5 < 120.0)
						{
							num4 = 15;
							continue;
						}
						num4 = 4;
						continue;
					case 3:
						if (this.ᜃ != 0f)
						{
							num4 = 17;
							continue;
						}
						goto IL_0382;
					case 4:
						if (num5 < 180.0)
						{
							num4 = 12;
							continue;
						}
						num4 = 0;
						continue;
					case 5:
						goto IL_01F6;
					case 6:
						num = num6;
						num2 = -(num5 - 240.0) * num7 / 60.0 + num6;
						num3 = num8;
						num4 = 9;
						continue;
					case 7:
						goto IL_00DB;
					case 8:
						num = (num5 - 240.0) * num7 / 60.0 + num6;
						num2 = num6;
						num3 = num8;
						num4 = 7;
						continue;
					case 9:
						goto IL_02E4;
					case 10:
						goto IL_019A;
					case 11:
						if (num5 < 60.0)
						{
							num4 = 19;
							continue;
						}
						num4 = 2;
						continue;
					case 12:
						num = num6;
						num2 = num8;
						num3 = (num5 - 120.0) * num7 / 60.0 + num6;
						num4 = 1;
						continue;
					case 13:
						goto IL_025D;
					case 14:
						goto IL_0171;
					case 15:
						if (true)
						{
						}
						num = -(num5 - 120.0) * num7 / 60.0 + num6;
						num2 = num8;
						num3 = num6;
						num4 = 13;
						continue;
					case 16:
						if (num5 < 300.0)
						{
							num4 = 8;
							continue;
						}
						num4 = 20;
						continue;
					case 17:
						goto IL_02E9;
					case 18:
						num = num8;
						num2 = num6;
						num3 = -(num5 - 360.0) * num7 / 60.0 + num6;
						num4 = 14;
						continue;
					case 19:
						num = num8;
						num2 = num5 * num7 / 60.0 + num6;
						num3 = num6;
						num4 = 10;
						continue;
					case 20:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02E9;
						default:
							if (false)
							{
							}
							if (num5 <= 360.0)
							{
								num4 = 18;
								continue;
							}
							num = 0.0;
							num2 = 0.0;
							num3 = 0.0;
							num4 = 5;
							continue;
						}
						break;
					}
					break;
					IL_02E9:
					num8 = (double)this.ᜁ;
					num7 = (double)(this.ᜁ * this.ᜃ / 255f);
					num6 = (double)this.ᜁ - num7;
					num5 = (double)(this.ᜂ * 360f / 255f);
					num4 = 11;
				}
			}
			IL_00DB:
			IL_0171:
			IL_019A:
			IL_01F6:
			IL_0229:
			IL_025D:
			IL_02E4:
			IL_0382:
			return new spr\u2262(this.ᜀ, spr\u2109.ᜂ(spr\u2109.ᜁ(num, 0.0, 255.0)), spr\u2109.ᜂ(spr\u2109.ᜁ(num2, 0.0, 255.0)), spr\u2109.ᜂ(spr\u2109.ᜁ(num3, 0.0, 255.0)));
		}
		}
	}

	// Token: 0x06004F82 RID: 20354 RVA: 0x00401784 File Offset: 0x00400784
	public static spr\u2262 ᜂ(spr\u2262 A_0, float A_1)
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
		spr᪅ spr᪅ = new spr᪅(A_0);
		spr᪅.ᜂ += A_1;
		spr᪅.ᜂ = spr\u2109.ᜀ(spr᪅.ᜂ, 0f, 255f);
		return spr᪅.ᜂ();
	}

	// Token: 0x06004F83 RID: 20355 RVA: 0x004017FC File Offset: 0x004007FC
	public static spr\u2262 ᜁ(spr\u2262 A_0, float A_1)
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
		spr᪅ spr᪅ = new spr᪅(A_0);
		spr᪅.ᜃ += A_1;
		spr᪅.ᜃ = spr\u2109.ᜀ(spr᪅.ᜃ, 0f, 255f);
		return spr᪅.ᜂ();
	}

	// Token: 0x06004F84 RID: 20356 RVA: 0x00401874 File Offset: 0x00400874
	public static spr\u2262 ᜀ(spr\u2262 A_0, float A_1)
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
		spr᪅ spr᪅ = new spr᪅(A_0);
		spr᪅.ᜁ += A_1;
		spr᪅.ᜁ = spr\u2109.ᜀ(spr᪅.ᜁ, 0f, 255f);
		return spr᪅.ᜂ();
	}

	// Token: 0x04003972 RID: 14706
	private readonly int ᜀ;

	// Token: 0x04003973 RID: 14707
	private float ᜁ;

	// Token: 0x04003974 RID: 14708
	private float ᜂ;

	// Token: 0x04003975 RID: 14709
	private float ᜃ;
}
