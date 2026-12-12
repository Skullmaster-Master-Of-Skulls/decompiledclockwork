using System;
using System.Reflection;
using Spire.Pdf.Actions;

// Token: 0x020004F8 RID: 1272
[DefaultMember("Item")]
internal class sprᬨ
{
	// Token: 0x060021F9 RID: 8697 RVA: 0x001A1C08 File Offset: 0x001A0C08
	public sprᬨ()
		: this(true)
	{
	}

	// Token: 0x060021FA RID: 8698 RVA: 0x001A1C1C File Offset: 0x001A0C1C
	public sprᬨ(float[][] A_0)
	{
		this.ᜁ = new float[5, 5];
		base..ctor();
		for (int i = 0; i < 5; i++)
		{
			for (int j = 0; j < 5; j++)
			{
				this.ᜁ[i, j] = A_0[i][j];
			}
		}
	}

	// Token: 0x060021FB RID: 8699 RVA: 0x001A1C70 File Offset: 0x001A0C70
	private sprᬨ(bool A_0)
	{
		this.ᜁ = new float[5, 5];
		base..ctor();
		if (A_0)
		{
			for (int i = 0; i < 5; i++)
			{
				this.ᜁ[i, i] = 1f;
			}
		}
	}

	// Token: 0x060021FC RID: 8700 RVA: 0x001A1CB8 File Offset: 0x001A0CB8
	public bool ᜀ()
	{
		for (;;)
		{
			int num = 0;
			int num2 = 10;
			for (;;)
			{
				int num3;
				float num4;
				switch (num2)
				{
				case 0:
					num++;
					num2 = 5;
					continue;
				case 1:
					goto IL_00EB;
				case 2:
					if (num3 >= 5)
					{
						num2 = 0;
						continue;
					}
					num4 = this.ᜁ[num, num3];
					num2 = 14;
					continue;
				case 3:
					if (num != num3)
					{
						num2 = 7;
						continue;
					}
					goto IL_00BB;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0151;
					default:
						if (false)
						{
						}
						if (num4 == 1f)
						{
							num2 = 1;
							continue;
						}
						return false;
					}
					break;
				case 5:
					goto IL_00CC;
				case 6:
					goto IL_0054;
				case 7:
					num2 = 13;
					continue;
				case 8:
					goto IL_0171;
				case 9:
					num2 = 4;
					continue;
				case 10:
					goto IL_00CC;
				case 11:
					return true;
				case 12:
					goto IL_0054;
				case 13:
					goto IL_0151;
				case 14:
					if (true)
					{
					}
					if (num == num3)
					{
						num2 = 9;
						continue;
					}
					goto IL_00EB;
				case 15:
					if (num >= 5)
					{
						num2 = 11;
						continue;
					}
					num3 = 0;
					num2 = 6;
					continue;
				}
				break;
				IL_0054:
				num2 = 2;
				continue;
				IL_00BB:
				num3++;
				num2 = 12;
				continue;
				IL_0151:
				if (num4 != 0f)
				{
					num2 = 8;
					continue;
				}
				goto IL_00BB;
				IL_00CC:
				num2 = 15;
				continue;
				IL_00EB:
				num2 = 3;
			}
		}
		return false;
		IL_0171:
		return false;
	}

	// Token: 0x060021FD RID: 8701 RVA: 0x001A1E3C File Offset: 0x001A0E3C
	public float ᜀ(int A_0, int A_1)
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
		return this.ᜁ[A_0, A_1];
	}

	// Token: 0x060021FE RID: 8702 RVA: 0x001A1E84 File Offset: 0x001A0E84
	public void ᜀ(int A_0, int A_1, float A_2)
	{
		int num = 17;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 > 4)
				{
					num2 = 2;
					continue;
				}
				goto IL_008F;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_007F;
				}
				break;
			case 3:
				num2 = 0;
				continue;
			}
			if (A_0 > 4)
			{
				break;
			}
			num2 = 3;
		}
		IL_0041:
		throw new IndexOutOfRangeException(PdfNamedAction.b("\udf8e\ue290킒杖ﮖ\uf698\ue99a킜ﺞ햠톢첤\udfa6覨쎪첬\udcae醰삲\udcb4춶\udcb8鮺袼잾\uf4c0\uedc2", num));
		IL_007F:
		if (true)
		{
		}
		if (false)
		{
		}
		goto IL_0041;
		IL_008F:
		this.ᜁ[A_0, A_1] = A_2;
	}

	// Token: 0x060021FF RID: 8703 RVA: 0x001A1F30 File Offset: 0x001A0F30
	public static sprᬨ ᜀ(sprᬨ A_0, sprᬨ A_1)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 13;
			for (;;)
			{
				sprᬨ sprᬨ2;
				int num5;
				switch (num2)
				{
				case 0:
				{
					int num3;
					if (num3 >= 5)
					{
						num2 = 7;
						continue;
					}
					sprᬨ sprᬨ;
					int num4;
					int num7;
					int num6;
					(sprᬨ = sprᬨ2).ᜀ(num4 = num5, num6 = num7, sprᬨ.ᜀ(num4, num6) + A_0.ᜀ(num5, num3) * A_1.ᜀ(num3, num7));
					num3++;
					num2 = 12;
					continue;
				}
				case 1:
					goto IL_0082;
				case 2:
					return sprᬨ2;
				case 3:
					if (true)
					{
					}
					num5++;
					num2 = 10;
					continue;
				case 4:
					goto IL_011F;
				case 5:
					if (A_1 == null)
					{
						num2 = 14;
						continue;
					}
					goto IL_01E0;
				case 6:
					goto IL_01A4;
				case 7:
				{
					int num7;
					num7++;
					num2 = 6;
					continue;
				}
				case 8:
					if (num5 >= 5)
					{
						num2 = 2;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01E0;
					default:
					{
						if (false)
						{
						}
						int num7 = 0;
						num2 = 9;
						continue;
					}
					}
					break;
				case 9:
					goto IL_01A4;
				case 10:
					goto IL_0143;
				case 11:
				{
					int num7;
					if (num7 >= 5)
					{
						num2 = 3;
						continue;
					}
					int num3 = 0;
					num2 = 4;
					continue;
				}
				case 12:
					goto IL_011F;
				case 14:
					goto IL_011D;
				case 15:
					goto IL_0143;
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 5;
				continue;
				IL_011F:
				num2 = 0;
				continue;
				IL_0143:
				num2 = 8;
				continue;
				IL_01A4:
				num2 = 11;
				continue;
				IL_01E0:
				sprᬨ2 = new sprᬨ(false);
				num5 = 0;
				num2 = 15;
			}
			IL_0082:
			throw new ArgumentNullException(PdfNamedAction.b("\ue588\uee8a\ueb8cﮎ\udc90\uf292\ue194\ue596\uf098\ue39a", num));
			IL_011D:
			throw new ArgumentNullException(PdfNamedAction.b("ﮈ\ue28a\uea8c\ue78e\ue590\ude92\uf494\ue396\ueb98\uf29a\ue59c", num));
		}
		}
	}

	// Token: 0x06002200 RID: 8704 RVA: 0x001A2138 File Offset: 0x001A1138
	public static spr\u2262 ᜀ(spr\u2262 A_0, sprᬨ A_1)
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
		int num = spr\u2109.ᜁ((double)((float)A_0.ᜃ() * A_1.ᜀ(0, 0) + (float)A_0.ᜆ() * A_1.ᜀ(1, 0) + (float)A_0.ᜄ() * A_1.ᜀ(2, 0) + (float)A_0.ᜁ() * A_1.ᜀ(3, 0) + 255f * A_1.ᜀ(4, 0)));
		int num2 = spr\u2109.ᜁ((double)((float)A_0.ᜃ() * A_1.ᜀ(0, 1) + (float)A_0.ᜆ() * A_1.ᜀ(1, 1) + (float)A_0.ᜄ() * A_1.ᜀ(2, 1) + (float)A_0.ᜁ() * A_1.ᜀ(3, 1) + 255f * A_1.ᜀ(4, 1)));
		int num3 = spr\u2109.ᜁ((double)((float)A_0.ᜃ() * A_1.ᜀ(0, 2) + (float)A_0.ᜆ() * A_1.ᜀ(1, 2) + (float)A_0.ᜄ() * A_1.ᜀ(2, 2) + (float)A_0.ᜁ() * A_1.ᜀ(3, 2) + 255f * A_1.ᜀ(4, 2)));
		int num4 = spr\u2109.ᜁ((double)((float)A_0.ᜃ() * A_1.ᜀ(0, 3) + (float)A_0.ᜆ() * A_1.ᜀ(1, 3) + (float)A_0.ᜄ() * A_1.ᜀ(2, 3) + (float)A_0.ᜁ() * A_1.ᜀ(3, 3) + 255f * A_1.ᜀ(4, 3)));
		return new spr\u2262(num4, num, num2, num3);
	}

	// Token: 0x04001D01 RID: 7425
	public const int ᜀ = 5;

	// Token: 0x04001D02 RID: 7426
	private readonly float[,] ᜁ;
}
