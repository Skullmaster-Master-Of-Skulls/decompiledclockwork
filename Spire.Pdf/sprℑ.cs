using System;

// Token: 0x02000A0D RID: 2573
internal class sprℑ
{
	// Token: 0x06004F6F RID: 20335 RVA: 0x004008D8 File Offset: 0x003FF8D8
	public sprℑ(double A_0, double A_1, double A_2)
	{
		this.ᜂ(A_0);
		this.ᜁ(A_1);
		this.ᜀ(A_2);
	}

	// Token: 0x06004F70 RID: 20336 RVA: 0x00400900 File Offset: 0x003FF900
	public sprℑ(spr\u2262 A_0)
	{
		double num = (double)A_0.ᜃ() / 255.0;
		double num2 = (double)A_0.ᜆ() / 255.0;
		double num3 = (double)A_0.ᜄ() / 255.0;
		double num4 = Math.Max(Math.Max(num, num2), num3);
		double num5 = Math.Min(Math.Min(num, num2), num3);
		double num6 = (num4 + num5) / 2.0;
		this.ᜁ = num6;
		this.ᜀ = num6;
		this.ᜂ = num6;
		if (num4 == num5)
		{
			this.ᜀ = 0.0;
			this.ᜂ = 0.0;
		}
		else
		{
			double num7 = num4 - num5;
			this.ᜂ = ((this.ᜁ > 0.5) ? (num7 / (2.0 - num4 - num5)) : (num7 / (num4 + num5)));
			if (num == num4)
			{
				this.ᜀ = (num2 - num3) / num7 + (double)((num2 < num3) ? 6 : 0);
			}
			else if (num2 == num4)
			{
				this.ᜀ = (num3 - num) / num7 + 2.0;
			}
			else if (num3 == num4)
			{
				this.ᜀ = (num - num2) / num7 + 4.0;
			}
		}
		this.ᜀ /= 6.0;
	}

	// Token: 0x06004F71 RID: 20337 RVA: 0x00400A78 File Offset: 0x003FFA78
	public double ᜂ()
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

	// Token: 0x06004F72 RID: 20338 RVA: 0x00400ABC File Offset: 0x003FFABC
	public void ᜂ(double A_0)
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
		this.ᜀ = spr\u2109.ᜁ(A_0, 0.0, 1.0);
	}

	// Token: 0x06004F73 RID: 20339 RVA: 0x00400B18 File Offset: 0x003FFB18
	public double ᜀ()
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

	// Token: 0x06004F74 RID: 20340 RVA: 0x00400B5C File Offset: 0x003FFB5C
	public void ᜁ(double A_0)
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
		this.ᜂ = spr\u2109.ᜁ(A_0, 0.0, 1.0);
	}

	// Token: 0x06004F75 RID: 20341 RVA: 0x00400BB8 File Offset: 0x003FFBB8
	public double ᜃ()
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

	// Token: 0x06004F76 RID: 20342 RVA: 0x00400BFC File Offset: 0x003FFBFC
	public void ᜀ(double A_0)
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
		this.ᜁ = spr\u2109.ᜁ(A_0, 0.0, 1.0);
	}

	// Token: 0x06004F77 RID: 20343 RVA: 0x00400C58 File Offset: 0x003FFC58
	public spr\u2262 ᜁ()
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			double num3;
			double num4;
			double num5;
			for (;;)
			{
				double num2;
				switch (num)
				{
				case 0:
					if (this.ᜁ >= 0.5)
					{
						num = 9;
						continue;
					}
					num = 5;
					continue;
				case 1:
					if (true)
					{
					}
					num2 = this.ᜁ + this.ᜂ - this.ᜁ * this.ᜂ;
					goto IL_00FF;
				case 3:
					goto IL_0190;
				case 4:
					if (this.ᜂ == 0.0)
					{
						num = 10;
						continue;
					}
					num = 0;
					continue;
				case 5:
					num2 = this.ᜁ * (1.0 + this.ᜂ);
					goto IL_00FF;
				case 6:
					goto IL_0161;
				case 7:
					goto IL_01FA;
				case 8:
					num3 = 0.0;
					num4 = 0.0;
					num5 = 0.0;
					num = 3;
					continue;
				case 9:
					num = 1;
					continue;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01FA;
					default:
						if (false)
						{
						}
						num3 = this.ᜁ;
						num4 = this.ᜁ;
						num5 = this.ᜁ;
						num = 7;
						continue;
					}
					break;
				}
				if (this.ᜁ == 0.0)
				{
					num = 8;
					continue;
				}
				num = 4;
				continue;
				IL_00FF:
				double num6 = num2;
				double num7 = 2.0 * this.ᜁ - num6;
				num3 = sprℑ.ᜀ(num7, num6, this.ᜀ + 0.3333333333333333);
				num4 = sprℑ.ᜀ(num7, num6, this.ᜀ);
				num5 = sprℑ.ᜀ(num7, num6, this.ᜀ - 0.3333333333333333);
				num = 6;
			}
			IL_0161:
			IL_0190:
			IL_01FA:
			return spr\u2262.ᜀ((int)(255.0 * num3), (int)(255.0 * num4), (int)(255.0 * num5));
		}
		}
	}

	// Token: 0x06004F78 RID: 20344 RVA: 0x00400E90 File Offset: 0x003FFE90
	private static double ᜀ(double A_0, double A_1, double A_2)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0099;
				default:
					goto IL_00C9;
				}
				break;
			case 2:
				A_2 -= 1.0;
				num = 8;
				continue;
			case 3:
				goto IL_0099;
			case 4:
				A_2 += 1.0;
				num = 11;
				continue;
			case 5:
				goto IL_0168;
			case 6:
				if (A_2 < 0.16666666666666666)
				{
					num = 5;
					continue;
				}
				num = 10;
				continue;
			case 7:
				return A_1;
			case 8:
				goto IL_0146;
			case 9:
				if (A_2 > 1.0)
				{
					num = 2;
					continue;
				}
				goto IL_0146;
			case 10:
				if (A_2 < 0.5)
				{
					num = 7;
					continue;
				}
				num = 3;
				continue;
			case 11:
				if (true)
				{
				}
				goto IL_006A;
			}
			if (A_2 < 0.0)
			{
				num = 4;
				continue;
			}
			IL_006A:
			num = 9;
			continue;
			IL_0099:
			if (A_2 < 0.6666666666666666)
			{
				num = 1;
				continue;
			}
			return A_0;
			IL_0146:
			num = 6;
		}
		IL_00C9:
		if (false)
		{
		}
		return A_0 + (A_1 - A_0) * (0.6666666666666666 - A_2) * 6.0;
		IL_0168:
		return A_0 + (A_1 - A_0) * 6.0 * A_2;
	}

	// Token: 0x0400396F RID: 14703
	private double ᜀ;

	// Token: 0x04003970 RID: 14704
	private double ᜁ;

	// Token: 0x04003971 RID: 14705
	private double ᜂ;
}
