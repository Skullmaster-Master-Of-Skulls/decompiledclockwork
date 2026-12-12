using System;

// Token: 0x020004E9 RID: 1257
internal class spr\u23B6 : spr\u2473
{
	// Token: 0x0600218B RID: 8587 RVA: 0x0019E834 File Offset: 0x0019D834
	public spr\u23B6()
	{
	}

	// Token: 0x0600218C RID: 8588 RVA: 0x0019E848 File Offset: 0x0019D848
	public spr\u23B6(spr\u230E A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x0600218D RID: 8589 RVA: 0x0019E864 File Offset: 0x0019D864
	public spr\u230E ᜁ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0065;
			case 2:
				this.ᜀ = new spr៩();
				goto IL_005D;
			}
			if (true)
			{
			}
			if (this.ᜀ != null)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				num = 2;
				continue;
			}
			IL_005D:
			num = 0;
		}
		IL_0065:
		return this.ᜀ;
	}

	// Token: 0x0600218E RID: 8590 RVA: 0x0019E8E8 File Offset: 0x0019D8E8
	public void ᜁ(spr\u230E A_0)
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

	// Token: 0x0600218F RID: 8591 RVA: 0x0019E92C File Offset: 0x0019D92C
	public override sprᤕ ᜁ(sprᶃ A_0)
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
		spr\u2262 spr_u = this.ᜀ(A_0);
		return new spr\u253E(spr_u);
	}

	// Token: 0x06002190 RID: 8592 RVA: 0x0019E978 File Offset: 0x0019D978
	public override void ᜀ(spr\u230E A_0)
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
		this.ᜁ().ᜋ(A_0);
	}

	// Token: 0x06002191 RID: 8593 RVA: 0x0019E9C0 File Offset: 0x0019D9C0
	public override spr\u2473 ᜀ()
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
		spr\u23B6 spr_u23B = new spr\u23B6();
		spr_u23B.ᜁ(this.ᜁ().ᜅ());
		return spr_u23B;
	}

	// Token: 0x06002192 RID: 8594 RVA: 0x0019EA14 File Offset: 0x0019DA14
	public override spr\u2262 ᜀ(sprᶃ A_0)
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
		return this.ᜁ().ᜀ(A_0.ᜈ(), A_0.ᜇ());
	}

	// Token: 0x04001CE8 RID: 7400
	private new spr\u230E ᜀ;
}
