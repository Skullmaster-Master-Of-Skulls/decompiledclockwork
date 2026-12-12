using System;

// Token: 0x02000A17 RID: 2583
internal class spr\u21AC
{
	// Token: 0x06004FD5 RID: 20437 RVA: 0x00404F94 File Offset: 0x00403F94
	public void ᜀ(spr\u239D A_0, float[] A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜁ = 1500;
				this.ᜈ = A_0;
				double num = 1.0 / (double)this.ᜈ.ᜊ;
				this.ᜂ = (this.ᜈ.ᜁ - this.ᜈ.ᜇ) / (float)this.ᜁ;
				int num2 = 0;
				int num3 = 6;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						int num4;
						if (num4 > this.ᜁ)
						{
							num3 = 7;
							continue;
						}
						this.ᜋ[num4] = (float)this.ᜈ.ᜆ * (float)Math.Pow((double)num4 / (double)this.ᜁ, num);
						num4++;
						num3 = 3;
						continue;
					}
					case 1:
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0171;
						}
						if (false)
						{
						}
						num = 1.0 / (double)this.ᜈ.ᜌ;
						this.ᜄ = (this.ᜈ.ᜁ - this.ᜈ.ᜇ) / (float)this.ᜁ;
						int num4 = 0;
						if (true)
						{
						}
						num3 = 4;
						continue;
					}
					case 2:
					{
						num = 1.0 / (double)this.ᜈ.ᜋ;
						this.ᜃ = (this.ᜈ.ᜁ - this.ᜈ.ᜇ) / (float)this.ᜁ;
						int num5 = 0;
						num3 = 10;
						continue;
					}
					case 3:
						goto IL_0171;
					case 4:
						goto IL_0171;
					case 5:
					{
						int num5;
						if (num5 > this.ᜁ)
						{
							num3 = 1;
							continue;
						}
						this.ᜊ[num5] = (float)this.ᜈ.ᜅ * (float)Math.Pow((double)num5 / (double)this.ᜁ, num);
						num5++;
						num3 = 8;
						continue;
					}
					case 6:
						goto IL_014B;
					case 7:
						goto IL_0192;
					case 8:
						goto IL_0122;
					case 9:
						goto IL_014B;
					case 10:
						goto IL_0122;
					case 11:
						if (num2 > this.ᜁ)
						{
							num3 = 2;
							continue;
						}
						this.ᜉ[num2] = (float)this.ᜈ.ᜄ * (float)Math.Pow((double)num2 / (double)this.ᜁ, num);
						num2++;
						num3 = 9;
						continue;
					}
					break;
					IL_0122:
					num3 = 5;
					continue;
					IL_014B:
					num3 = 11;
					continue;
					IL_0171:
					num3 = 0;
				}
			}
			IL_0192:
			this.ᜅ = A_1[0];
			this.ᜆ = A_1[1];
			this.ᜇ = A_1[2];
			return;
		}
	}

	// Token: 0x06004FD6 RID: 20438 RVA: 0x00405254 File Offset: 0x00404254
	public void ᜀ(int A_0, int A_1, int A_2, out float A_3, out float A_4, out float A_5)
	{
		float num4;
		for (;;)
		{
			float num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				num = (float)A_0 * 100f / 255f;
				break;
			}
			int num2 = 1;
			for (;;)
			{
				float num3;
				switch (num2)
				{
				case 0:
					A_4 = num * this.ᜆ / 903.292f;
					num3 = 7.787f * (A_4 / this.ᜆ) + 0.13793103f;
					num2 = 2;
					continue;
				case 1:
					if (num < 8.856f)
					{
						num2 = 0;
						continue;
					}
					num3 = (num + 16f) / 116f;
					A_4 = this.ᜆ * num3 * num3 * num3;
					num2 = 4;
					continue;
				case 2:
					goto IL_016F;
				case 3:
					if (num4 < 0.2069f)
					{
						num2 = 6;
						continue;
					}
					if (true)
					{
					}
					A_3 = this.ᜅ * num4 * num4 * num4;
					num2 = 9;
					continue;
				case 4:
					goto IL_016F;
				case 5:
					if (num4 < 0.2069f)
					{
						num2 = 7;
						continue;
					}
					goto IL_01A0;
				case 6:
					A_3 = this.ᜅ * (num4 - 0.13793f) / 7.787f;
					num2 = 8;
					continue;
				case 7:
					goto IL_016D;
				case 8:
					goto IL_0144;
				case 9:
					goto IL_0144;
				}
				break;
				IL_0144:
				num4 = num3 - (float)A_2 / 200f;
				num2 = 5;
				continue;
				IL_016F:
				num4 = (float)A_1 / 500f + num3;
				num2 = 3;
			}
		}
		IL_016D:
		A_5 = this.ᜇ * (num4 - 0.13793f) / 7.787f;
		return;
		IL_01A0:
		A_5 = this.ᜇ * num4 * num4 * num4;
	}

	// Token: 0x06004FD7 RID: 20439 RVA: 0x00405410 File Offset: 0x00404410
	public void ᜀ(float A_0, float A_1, float A_2, out int A_3, out int A_4, out int A_5)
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
		float num = this.ᜈ.ᜀ[0][0] * A_0 + this.ᜈ.ᜀ[0][1] * A_1 + this.ᜈ.ᜀ[0][2] * A_2;
		float num2 = this.ᜈ.ᜀ[1][0] * A_0 + this.ᜈ.ᜀ[1][1] * A_1 + this.ᜈ.ᜀ[1][2] * A_2;
		float num3 = this.ᜈ.ᜀ[2][0] * A_0 + this.ᜈ.ᜀ[2][1] * A_1 + this.ᜈ.ᜀ[2][2] * A_2;
		num = Math.Max(num, this.ᜈ.ᜇ);
		num2 = Math.Max(num2, this.ᜈ.ᜈ);
		num3 = Math.Max(num3, this.ᜈ.ᜉ);
		num = Math.Min(num, this.ᜈ.ᜁ);
		num2 = Math.Min(num2, this.ᜈ.ᜂ);
		num3 = Math.Min(num3, this.ᜈ.ᜃ);
		int num4 = (int)((num - this.ᜈ.ᜇ) / this.ᜂ);
		num4 = Math.Min(this.ᜁ, num4);
		A_3 = spr\u21AC.ᜀ(this.ᜉ[num4]);
		num4 = (int)((num2 - this.ᜈ.ᜈ) / this.ᜃ);
		num4 = Math.Min(this.ᜁ, num4);
		A_4 = spr\u21AC.ᜀ(this.ᜊ[num4]);
		num4 = (int)((num3 - this.ᜈ.ᜉ) / this.ᜄ);
		num4 = Math.Min(this.ᜁ, num4);
		A_5 = spr\u21AC.ᜀ(this.ᜋ[num4]);
		A_3 = Math.Min(A_3, this.ᜈ.ᜄ);
		A_4 = Math.Min(A_4, this.ᜈ.ᜅ);
		A_5 = Math.Min(A_5, this.ᜈ.ᜆ);
	}

	// Token: 0x06004FD8 RID: 20440 RVA: 0x00405634 File Offset: 0x00404634
	private static int ᜀ(float A_0)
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
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num = 3;
					continue;
				}
				break;
			case 1:
				goto IL_0044;
			case 3:
				goto IL_007E;
			}
			if (A_0 <= 0f)
			{
				num = 0;
			}
			else
			{
				num = 1;
			}
		}
		IL_0044:
		int num2 = (int)((double)A_0 + 0.5);
		goto IL_008C;
		IL_007E:
		num2 = (int)((double)A_0 - 0.5);
		IL_008C:
		return num2;
	}

	// Token: 0x04003996 RID: 14742
	public const int ᜀ = 1500;

	// Token: 0x04003997 RID: 14743
	private int ᜁ;

	// Token: 0x04003998 RID: 14744
	private float ᜂ;

	// Token: 0x04003999 RID: 14745
	private float ᜃ;

	// Token: 0x0400399A RID: 14746
	private float ᜄ;

	// Token: 0x0400399B RID: 14747
	private float ᜅ;

	// Token: 0x0400399C RID: 14748
	private float ᜆ;

	// Token: 0x0400399D RID: 14749
	private float ᜇ;

	// Token: 0x0400399E RID: 14750
	private spr\u239D ᜈ;

	// Token: 0x0400399F RID: 14751
	private float[] ᜉ = new float[1501];

	// Token: 0x040039A0 RID: 14752
	private float[] ᜊ = new float[1501];

	// Token: 0x040039A1 RID: 14753
	private float[] ᜋ = new float[1501];
}
