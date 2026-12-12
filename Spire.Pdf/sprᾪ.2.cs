using System;

// Token: 0x02000816 RID: 2070
internal class spr\u1FAA : sprᤄ
{
	// Token: 0x06003EFD RID: 16125 RVA: 0x0032C544 File Offset: 0x0032B544
	public spr\u1FAA(spr\u1BFF A_0, double A_1)
	{
		this.ᜁ = A_1 - A_0.ᜂ() - A_0.ᜃ();
		if (A_0.ᜁ() >= 0.0)
		{
			this.ᜀ = this.ᜁ - A_0.ᜁ();
			return;
		}
		this.ᜀ = this.ᜁ + A_0.ᜂ();
	}

	// Token: 0x06003EFE RID: 16126 RVA: 0x0032C5B0 File Offset: 0x0032B5B0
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

	// Token: 0x06003EFF RID: 16127 RVA: 0x0032C5F4 File Offset: 0x0032B5F4
	public double ᜀ()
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

	// Token: 0x06003F00 RID: 16128 RVA: 0x0032C638 File Offset: 0x0032B638
	public double ᜁ()
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0030;
		}
		if (false)
		{
		}
		if (!this.ᜂ)
		{
			return this.ᜀ();
		}
		IL_0030:
		if (true)
		{
		}
		this.ᜂ = false;
		return this.ᜂ();
	}

	// Token: 0x04002CCC RID: 11468
	private readonly double ᜀ;

	// Token: 0x04002CCD RID: 11469
	private readonly double ᜁ;

	// Token: 0x04002CCE RID: 11470
	private bool ᜂ = true;
}
