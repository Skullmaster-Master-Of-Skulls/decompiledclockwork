using System;

// Token: 0x020005C6 RID: 1478
internal class spr\u1D55 : sprᨵ
{
	// Token: 0x06002AB1 RID: 10929 RVA: 0x00215184 File Offset: 0x00214184
	public spr\u1D55(double[] A_0, double[] A_1, double A_2, double A_3)
	{
		if (A_0 != null)
		{
			this.ᜀ = (double[])A_0.Clone();
		}
		if (A_1 != null)
		{
			this.ᜁ = (double[])A_1.Clone();
		}
		this.ᜂ = A_2;
		this.ᜃ = A_3;
	}

	// Token: 0x06002AB2 RID: 10930 RVA: 0x002151D8 File Offset: 0x002141D8
	public double[] ᜀ()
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

	// Token: 0x06002AB3 RID: 10931 RVA: 0x0021521C File Offset: 0x0021421C
	public double[] ᜃ()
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

	// Token: 0x06002AB4 RID: 10932 RVA: 0x00215260 File Offset: 0x00214260
	public double ᜁ()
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

	// Token: 0x06002AB5 RID: 10933 RVA: 0x002152A4 File Offset: 0x002142A4
	public double ᜂ()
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

	// Token: 0x06002AB6 RID: 10934 RVA: 0x002152E8 File Offset: 0x002142E8
	public bool ᜀ(double A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int num2 = 16;
				for (;;)
				{
					int num5;
					switch (num2)
					{
					case 0:
						goto IL_0217;
					case 1:
					{
						int num3;
						if (A_0 >= this.ᜁ[num3] - sprᨪ.ᜀ().ᜃ())
						{
							num2 = 11;
							continue;
						}
						goto IL_024A;
					}
					case 2:
					{
						int num4;
						if (A_0 > this.ᜀ[num4] + sprᨪ.ᜀ().ᜃ())
						{
							num2 = 7;
							continue;
						}
						return true;
					}
					case 3:
						num5 = 0;
						num2 = 10;
						continue;
					case 4:
						goto IL_0087;
					case 5:
					{
						int num6;
						if (A_0 <= this.ᜁ[num6] + sprᨪ.ᜀ().ᜃ())
						{
							num2 = 18;
							continue;
						}
						goto IL_024A;
					}
					case 6:
					{
						int num6;
						if (A_0 >= this.ᜁ[num6] - sprᨪ.ᜀ().ᜃ())
						{
							num2 = 20;
							continue;
						}
						goto IL_0087;
					}
					case 7:
						goto IL_00F9;
					case 8:
					{
						if (num >= this.ᜀ.Length)
						{
							num2 = 3;
							continue;
						}
						int num7 = num;
						int num4;
						num = (num4 = num + 1);
						num2 = 14;
						continue;
					}
					case 9:
						return false;
					case 10:
						goto IL_01C1;
					case 11:
						goto IL_0296;
					case 12:
					{
						int num7;
						if (A_0 > this.ᜀ[num7] + sprᨪ.ᜀ().ᜃ())
						{
							goto IL_02DB;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0217;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					}
					case 13:
						goto IL_01EC;
					case 14:
					{
						int num7;
						if (A_0 >= this.ᜀ[num7] - sprᨪ.ᜀ().ᜃ())
						{
							num2 = 21;
							continue;
						}
						goto IL_00F9;
					}
					case 15:
						goto IL_0248;
					case 16:
						goto IL_01EC;
					case 17:
					{
						if (num5 >= this.ᜁ.Length)
						{
							num2 = 9;
							continue;
						}
						int num6 = num5;
						int num3;
						num5 = (num3 = num5 + 1);
						num2 = 6;
						continue;
					}
					case 18:
						num2 = 1;
						continue;
					case 19:
					{
						int num3;
						if (A_0 > this.ᜁ[num3] + sprᨪ.ᜀ().ᜃ())
						{
							num2 = 4;
							continue;
						}
						return true;
					}
					case 20:
						num2 = 19;
						continue;
					case 21:
						num2 = 2;
						continue;
					case 22:
						goto IL_01C1;
					case 23:
					{
						int num4;
						if (A_0 >= this.ᜀ[num4] - sprᨪ.ᜀ().ᜃ())
						{
							num2 = 15;
							continue;
						}
						goto IL_02DB;
					}
					}
					break;
					IL_0087:
					num2 = 5;
					continue;
					IL_00F9:
					num2 = 12;
					continue;
					IL_01C1:
					num2 = 17;
					continue;
					IL_01EC:
					num2 = 8;
					continue;
					IL_0217:
					num2 = 23;
					continue;
					IL_024A:
					if (true)
					{
					}
					num5++;
					num2 = 22;
					continue;
					IL_02DB:
					num++;
					num2 = 13;
				}
			}
			return true;
			IL_0248:
			return true;
			IL_0296:
			return true;
		}
	}

	// Token: 0x06002AB7 RID: 10935 RVA: 0x002155FC File Offset: 0x002145FC
	public double ᜁ(double A_0)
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
		return A_0;
	}

	// Token: 0x04002279 RID: 8825
	private double[] ᜀ;

	// Token: 0x0400227A RID: 8826
	private double[] ᜁ;

	// Token: 0x0400227B RID: 8827
	private double ᜂ;

	// Token: 0x0400227C RID: 8828
	private double ᜃ;
}
