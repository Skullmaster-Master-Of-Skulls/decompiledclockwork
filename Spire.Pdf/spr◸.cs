using System;
using System.Collections;

// Token: 0x020007A7 RID: 1959
internal class spr\u25F8 : spr\u2438
{
	// Token: 0x06003BAF RID: 15279 RVA: 0x00306114 File Offset: 0x00305114
	public spr\u25F8()
	{
		this.ᜀ = new SortedList();
	}

	// Token: 0x06003BB0 RID: 15280 RVA: 0x00306134 File Offset: 0x00305134
	private spr\u25F8(SortedList A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06003BB1 RID: 15281 RVA: 0x00306150 File Offset: 0x00305150
	public bool ᜂ(object A_0)
	{
		object obj;
		for (;;)
		{
			obj = spr\u1753.ᜀ(A_0);
			if (this.ᜀ.Contains(obj))
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0041;
			}
		}
		if (true)
		{
		}
		return false;
		IL_0041:
		if (false)
		{
		}
		this.ᜀ.Add(obj, A_0);
		return true;
	}

	// Token: 0x06003BB2 RID: 15282 RVA: 0x003061B4 File Offset: 0x003051B4
	public void ᜄ()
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
		this.ᜀ.Clear();
	}

	// Token: 0x06003BB3 RID: 15283 RVA: 0x003061FC File Offset: 0x003051FC
	public bool ᜀ(object A_0)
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
		return this.ᜀ.Contains(spr\u1753.ᜀ(A_0));
	}

	// Token: 0x06003BB4 RID: 15284 RVA: 0x00306248 File Offset: 0x00305248
	public IEnumerator ᜃ()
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
		return this.ᜀ.GetValueList().GetEnumerator();
	}

	// Token: 0x06003BB5 RID: 15285 RVA: 0x00306294 File Offset: 0x00305294
	public bool ᜁ(object A_0)
	{
		for (;;)
		{
			A_0 = spr\u1753.ᜀ(A_0);
			if (!this.ᜀ.Contains(A_0))
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_003A;
			}
		}
		return false;
		IL_003A:
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜀ.Remove(A_0);
		return true;
	}

	// Token: 0x06003BB6 RID: 15286 RVA: 0x003062F8 File Offset: 0x003052F8
	public int ᜂ()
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
		return this.ᜀ.Count;
	}

	// Token: 0x06003BB7 RID: 15287 RVA: 0x00306340 File Offset: 0x00305340
	public static spr\u25F8 ᜁ()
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
		return new spr\u25F8(new SortedList(spr\u1DC0.ᜀ));
	}

	// Token: 0x06003BB8 RID: 15288 RVA: 0x0030638C File Offset: 0x0030538C
	public static spr\u25F8 ᜀ()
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
		return new spr\u25F8(new SortedList(sprᦷ.ᜀ));
	}

	// Token: 0x04002B6B RID: 11115
	private readonly SortedList ᜀ;
}
