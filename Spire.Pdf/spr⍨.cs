using System;

// Token: 0x02000997 RID: 2455
internal class spr\u2368 : sprᦥ
{
	// Token: 0x06004B86 RID: 19334 RVA: 0x003C3A8C File Offset: 0x003C2A8C
	public spr\u2368(sprᢚ A_0, int A_1, int A_2, int A_3)
		: base(A_0, A_1)
	{
		this.ᜁ = A_2;
		this.ᜀ = A_3;
	}

	// Token: 0x06004B87 RID: 19335 RVA: 0x003C3AB0 File Offset: 0x003C2AB0
	public override bool ᜁ()
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0039;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		if (this.ᜁ != 3)
		{
			return false;
		}
		IL_0039:
		return this.ᜀ == 0;
	}

	// Token: 0x06004B88 RID: 19336 RVA: 0x003C3B04 File Offset: 0x003C2B04
	protected override spr\u24AF[] ᜀ()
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
		return new spr\u24AF[]
		{
			new sprᭈ(this.ᜁ, this.ᜀ, this.ᜑ, this.ᜐ)
		};
	}

	// Token: 0x040035E2 RID: 13794
	private new readonly int ᜀ;

	// Token: 0x040035E3 RID: 13795
	private new readonly int ᜁ;
}
