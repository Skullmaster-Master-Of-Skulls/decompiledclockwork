using System;

// Token: 0x020006E2 RID: 1762
internal abstract class sprឋ : sprᨣ
{
	// Token: 0x060033F4 RID: 13300 RVA: 0x002AA684 File Offset: 0x002A9684
	public sprឋ(spr\u2607 A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x060033F5 RID: 13301 RVA: 0x002AA6A0 File Offset: 0x002A96A0
	public void ᜀ(spr\u2392 A_0, int A_1)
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
		this.ᜀ(A_0, A_1, new sprἳ());
	}

	// Token: 0x060033F6 RID: 13302 RVA: 0x002AA6E8 File Offset: 0x002A96E8
	public void ᜀ(spr\u2392 A_0, int A_1, sprἳ A_2)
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
		this.ᜁ(A_0, new spr\u20B8(A_1), A_2);
	}

	// Token: 0x060033F7 RID: 13303 RVA: 0x002AA734 File Offset: 0x002A9734
	public void ᜀ(spr\u2392 A_0, sprᥲ A_1)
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
		this.ᜁ(A_0, A_1, new sprἳ());
	}

	// Token: 0x060033F8 RID: 13304 RVA: 0x002AA77C File Offset: 0x002A977C
	public void ᜁ(spr\u2392 A_0, sprᥲ A_1, sprἳ A_2)
	{
		sprἳ sprἳ;
		sprᠩ sprᠩ;
		for (;;)
		{
			sprἳ = new sprἳ();
			sprἳ.ᜀ(A_2.ᜂ());
			sprἳ.ᜂ(A_2.ᜄ());
			sprἳ.ᜁ(A_2.ᜃ());
			sprἳ.ᜅ(A_2.ᜆ());
			sprἳ.ᜃ(A_2.ᜀ());
			sprἳ.ᜄ(A_2.ᜁ());
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0.ᜂ().ᜀ() == spr\u25A2.ᜀ().ᜀ())
					{
						num = 2;
						continue;
					}
					sprἳ = A_0.ᜊ().ᜂ().ᜀ(sprἳ);
					num = 1;
					continue;
				case 1:
					goto IL_009F;
				case 2:
					sprἳ = ((sprᶒ)A_0.ᜊ()).ᜂ(A_1).ᜀ(sprἳ);
					if (true)
					{
					}
					num = 3;
					continue;
				case 3:
					goto IL_0134;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0134;
					default:
						if (false)
						{
						}
						if (sprᠩ == null)
						{
							num = 5;
							continue;
						}
						goto IL_013A;
					}
					break;
				case 5:
					return;
				}
				break;
				IL_009F:
				sprᠩ = this.ᜀ(A_0, A_1, sprἳ);
				num = 4;
				continue;
				IL_0134:
				goto IL_009F;
			}
		}
		return;
		IL_013A:
		this.ᜀ(sprἳ, sprᠩ, this.ᜀ);
	}

	// Token: 0x060033F9 RID: 13305 RVA: 0x002AA8D4 File Offset: 0x002A98D4
	private sprᠩ ᜀ(spr\u2392 A_0, sprᥲ A_1, sprἳ A_2)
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
		return A_0.ᜀ(A_1);
	}

	// Token: 0x060033FA RID: 13306
	protected abstract void ᜀ(sprἳ A_0, sprᠩ A_1, spr\u2607 A_2);

	// Token: 0x04002882 RID: 10370
	private spr\u2607 ᜀ;
}
