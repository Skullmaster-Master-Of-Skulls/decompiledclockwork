using System;

// Token: 0x0200078D RID: 1933
internal class spr\u2080 : sprᱍ
{
	// Token: 0x06003A68 RID: 14952 RVA: 0x002F3190 File Offset: 0x002F2190
	public spr\u2080()
	{
	}

	// Token: 0x06003A69 RID: 14953 RVA: 0x002F31A4 File Offset: 0x002F21A4
	public spr\u2080(string A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06003A6A RID: 14954 RVA: 0x002F31C0 File Offset: 0x002F21C0
	public string ᜁ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_004B;
			case 2:
				this.ᜀ = string.Empty;
				num = 1;
				continue;
			}
			if (true)
			{
			}
			if (this.ᜀ == null)
			{
				num = 2;
				continue;
			}
			IL_004B:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0061;
			}
		}
		IL_0061:
		if (false)
		{
		}
		return this.ᜀ;
	}

	// Token: 0x06003A6B RID: 14955 RVA: 0x002F3244 File Offset: 0x002F2244
	public void ᜀ(string A_0)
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

	// Token: 0x06003A6C RID: 14956 RVA: 0x002F3288 File Offset: 0x002F2288
	protected override spr\u2262 ᜀ(spr\u1735 A_0)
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
		return spr\u17F5.ᜀ(this.ᜁ());
	}

	// Token: 0x06003A6D RID: 14957 RVA: 0x002F32D0 File Offset: 0x002F22D0
	public virtual spr\u230E ᜀ()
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
		spr\u2080 spr_u = new spr\u2080();
		spr_u.ᜀ(this.ᜁ());
		base.ᜀ(spr_u);
		return spr_u;
	}

	// Token: 0x04002B0B RID: 11019
	private new string ᜀ;
}
