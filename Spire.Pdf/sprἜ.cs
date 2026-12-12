using System;

// Token: 0x020006A5 RID: 1701
internal class sprἜ
{
	// Token: 0x060031A4 RID: 12708 RVA: 0x0028E95C File Offset: 0x0028D95C
	public bool ᜀ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				num = 2;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (this.ᜃ != 1330926671)
					{
						return false;
					}
					break;
				}
				num = 3;
				continue;
			case 3:
				goto IL_008F;
			}
			if (true)
			{
			}
			if (this.ᜃ == 65536)
			{
				break;
			}
			num = 1;
		}
		IL_003F:
		return this.ᜂ > 0;
		IL_008F:
		goto IL_003F;
	}

	// Token: 0x060031A5 RID: 12709 RVA: 0x0028E9FC File Offset: 0x0028D9FC
	public static sprἜ ᜀ(spr\u25CD A_0)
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
		sprἜ sprἜ = new sprἜ();
		sprἜ.ᜃ = A_0.ᜁ();
		sprἜ.ᜂ = A_0.ᜆ();
		A_0.ᜆ();
		A_0.ᜆ();
		A_0.ᜆ();
		return sprἜ;
	}

	// Token: 0x060031A6 RID: 12710 RVA: 0x0028EA6C File Offset: 0x0028DA6C
	public void ᜀ(spr\u24E2 A_0)
	{
		ushort num;
		ushort num2;
		for (;;)
		{
			A_0.ᜂ(this.ᜃ);
			A_0.ᜁ((int)this.ᜂ);
			num = 0;
			num2 = 1;
			int num3 = 1;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_003E;
				case 1:
					goto IL_003E;
				case 2:
					if ((int)num2 >= this.ᜂ >> 1)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0081;
						}
						if (false)
						{
						}
						num3 = 3;
						continue;
					}
					IL_0081:
					if (true)
					{
					}
					num += 1;
					num2 = (ushort)(num2 << 1);
					num3 = 0;
					continue;
				case 3:
					goto IL_007F;
				}
				break;
				IL_003E:
				num3 = 2;
			}
		}
		IL_007F:
		num2 = (ushort)(num2 << 4);
		ushort num4 = this.ᜂ * 16 - num2;
		A_0.ᜁ((int)num2);
		A_0.ᜁ((int)num);
		A_0.ᜁ((int)num4);
	}

	// Token: 0x0400276F RID: 10095
	private const int ᜀ = 65536;

	// Token: 0x04002770 RID: 10096
	private const int ᜁ = 1330926671;

	// Token: 0x04002771 RID: 10097
	public ushort ᜂ;

	// Token: 0x04002772 RID: 10098
	public int ᜃ;
}
