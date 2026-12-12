using System;

// Token: 0x0200054F RID: 1359
internal class sprℱ : spr\u232E
{
	// Token: 0x06002513 RID: 9491 RVA: 0x001C9EF0 File Offset: 0x001C8EF0
	public sprℱ(spr\u2262 A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06002514 RID: 9492 RVA: 0x001C9F0C File Offset: 0x001C8F0C
	internal override void ᜀ(spr\u1B70 A_0)
	{
		int num = 2;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				switch (num)
				{
				case 0:
					A_0.ᜀ(new spr\u253E(this.ᜀ));
					num = 1;
					continue;
				case 1:
					return;
				case 3:
					A_0.ᜆ().ᜀ(new spr\u253E(this.ᜀ));
					num = 5;
					continue;
				case 4:
					goto IL_008E;
				case 5:
					goto IL_0083;
				}
				if (true)
				{
				}
				if (A_0.ᜆ() != null)
				{
					num = 3;
					continue;
				}
				IL_0083:
				num = 4;
				continue;
			}
			IL_008E:
			if (A_0.ᜅ() == null)
			{
				break;
			}
			num = 0;
		}
	}

	// Token: 0x06002515 RID: 9493 RVA: 0x001C9FE0 File Offset: 0x001C8FE0
	internal override void ᜀ(spr\u2025 A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_006A;
			case 2:
				this.ᜀ();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 1;
					continue;
				}
				break;
			}
			if (true)
			{
			}
			if (this.ᜁ != null)
			{
				break;
			}
			num = 2;
		}
		IL_006A:
		A_0.ᜁ().ᜀ(this.ᜁ);
	}

	// Token: 0x06002516 RID: 9494 RVA: 0x001CA06C File Offset: 0x001C906C
	private void ᜀ()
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
		this.ᜁ = new sprᬨ();
		this.ᜁ.ᜀ(0, 0, 0f);
		this.ᜁ.ᜀ(4, 0, (float)this.ᜀ.ᜃ());
		this.ᜁ.ᜀ(1, 1, 0f);
		this.ᜁ.ᜀ(4, 1, (float)this.ᜀ.ᜆ());
		this.ᜁ.ᜀ(2, 2, 0f);
		this.ᜁ.ᜀ(4, 2, (float)this.ᜀ.ᜄ());
		this.ᜁ.ᜀ(3, 3, 0f);
		this.ᜁ.ᜀ(4, 3, (float)this.ᜀ.ᜁ());
		this.ᜁ.ᜀ(4, 0, 0.01f);
		this.ᜁ.ᜀ(4, 1, 0.01f);
		this.ᜁ.ᜀ(4, 2, 0.01f);
	}

	// Token: 0x04001ED1 RID: 7889
	private new readonly spr\u2262 ᜀ;

	// Token: 0x04001ED2 RID: 7890
	private sprᬨ ᜁ;
}
