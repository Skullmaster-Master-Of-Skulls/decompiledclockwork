using System;

// Token: 0x02000442 RID: 1090
internal abstract class sprᰝ : sprᦐ, sprᥐ
{
	// Token: 0x06001BB7 RID: 7095 RVA: 0x001562F0 File Offset: 0x001552F0
	public spr\u2473 ᜆ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_0065;
			case 2:
				for (;;)
				{
					this.ᜀ = new spr᪃();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0057;
					}
				}
				IL_0057:
				if (false)
				{
				}
				num = 1;
				continue;
			}
			if (true)
			{
			}
			if (this.ᜀ != null)
			{
				break;
			}
			num = 2;
		}
		IL_0065:
		return this.ᜀ;
	}

	// Token: 0x06001BB8 RID: 7096 RVA: 0x00156374 File Offset: 0x00155374
	public void ᜀ(spr\u2473 A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x06001BB9 RID: 7097 RVA: 0x001563B8 File Offset: 0x001553B8
	spr\u2473 sprᥐ.ᜅ()
	{
		int num = 0;
		sprᦐ sprᦐ;
		for (;;)
		{
			switch (num)
			{
			case 1:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BC;
				default:
					if (false)
					{
					}
					num = 3;
					continue;
				}
				break;
			case 2:
				goto IL_003D;
			case 3:
				if (sprᦐ is sprᥐ)
				{
					num = 4;
					continue;
				}
				goto IL_00BC;
			case 4:
				goto IL_007D;
			case 5:
				if (sprᦐ != null)
				{
					num = 1;
					continue;
				}
				goto IL_00BC;
			}
			if (!(this.ᜆ() is sprḟ))
			{
				num = 2;
			}
			else
			{
				sprᦐ = base.ᜎ();
				num = 5;
			}
		}
		IL_003D:
		return this.ᜆ();
		IL_007D:
		return ((sprᥐ)sprᦐ).ᜀ();
		IL_00BC:
		return null;
	}

	// Token: 0x04001936 RID: 6454
	private new spr\u2473 ᜀ;
}
