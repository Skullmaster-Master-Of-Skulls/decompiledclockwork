using System;
using System.Collections;

// Token: 0x02000827 RID: 2087
internal class spr\u1A7F : spr\u2438
{
	// Token: 0x06003FC5 RID: 16325 RVA: 0x00332610 File Offset: 0x00331610
	public spr\u1A7F()
	{
		this.ᜀ = new Hashtable();
	}

	// Token: 0x06003FC6 RID: 16326 RVA: 0x00332630 File Offset: 0x00331630
	public spr\u1A7F(int A_0)
	{
		this.ᜀ = new Hashtable(A_0);
	}

	// Token: 0x06003FC7 RID: 16327 RVA: 0x00332650 File Offset: 0x00331650
	private spr\u1A7F(IDictionary A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06003FC8 RID: 16328 RVA: 0x0033266C File Offset: 0x0033166C
	public bool ᜂ(object A_0)
	{
		object obj = spr\u1753.ᜀ(A_0);
		if (this.ᜀ.Contains(obj))
		{
			if (true)
			{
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
				return false;
			}
		}
		this.ᜀ.Add(obj, A_0);
		return true;
	}

	// Token: 0x06003FC9 RID: 16329 RVA: 0x003326D0 File Offset: 0x003316D0
	public void ᜃ()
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

	// Token: 0x06003FCA RID: 16330 RVA: 0x00332718 File Offset: 0x00331718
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

	// Token: 0x06003FCB RID: 16331 RVA: 0x00332764 File Offset: 0x00331764
	public IEnumerator ᜂ()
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
		return this.ᜀ.Values.GetEnumerator();
	}

	// Token: 0x06003FCC RID: 16332 RVA: 0x003327B0 File Offset: 0x003317B0
	public bool ᜁ(object A_0)
	{
		A_0 = spr\u1753.ᜀ(A_0);
		if (!this.ᜀ.Contains(A_0))
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				return false;
			}
		}
		this.ᜀ.Remove(A_0);
		return true;
	}

	// Token: 0x06003FCD RID: 16333 RVA: 0x00332814 File Offset: 0x00331814
	public int ᜁ()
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

	// Token: 0x06003FCE RID: 16334 RVA: 0x0033285C File Offset: 0x0033185C
	public static spr\u1A7F ᜀ()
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
		return new spr\u1A7F(sprᡕ.ᜀ());
	}

	// Token: 0x04002D8D RID: 11661
	private readonly IDictionary ᜀ;
}
