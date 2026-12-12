using System;
using System.Collections;
using System.Reflection;

// Token: 0x020003F8 RID: 1016
[DefaultMember("Item")]
internal abstract class sprត : IEnumerable, IEnumerator
{
	// Token: 0x060019B2 RID: 6578 RVA: 0x0014A608 File Offset: 0x00149608
	internal sprត(spr\u244F A_0)
	{
		this.ᜂ = A_0;
	}

	// Token: 0x060019B3 RID: 6579 RVA: 0x0014A630 File Offset: 0x00149630
	internal sprត()
	{
		this.ᜂ = new spr\u244F();
	}

	// Token: 0x060019B4 RID: 6580 RVA: 0x0014A65C File Offset: 0x0014965C
	internal virtual void ᜀ(sprត A_0)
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
		this.ᜀ.Add(A_0);
	}

	// Token: 0x060019B5 RID: 6581
	internal abstract void ᜀ(sprᢢ A_0);

	// Token: 0x060019B6 RID: 6582 RVA: 0x0014A6A4 File Offset: 0x001496A4
	internal int ᜆ()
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

	// Token: 0x060019B7 RID: 6583 RVA: 0x0014A6EC File Offset: 0x001496EC
	public void ᜅ()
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
		this.ᜁ.Reset();
	}

	// Token: 0x060019B8 RID: 6584 RVA: 0x0014A734 File Offset: 0x00149734
	public bool ᜈ()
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
		return this.ᜁ.MoveNext();
	}

	// Token: 0x060019B9 RID: 6585 RVA: 0x0014A77C File Offset: 0x0014977C
	public IEnumerator ᜃ()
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
		this.ᜁ = this.ᜀ.GetEnumerator();
		this.ᜅ();
		return this.ᜁ;
	}

	// Token: 0x060019BA RID: 6586 RVA: 0x0014A7D4 File Offset: 0x001497D4
	internal virtual sprត ᜀ(int A_0)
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
		return (sprត)this.ᜀ[A_0];
	}

	// Token: 0x060019BB RID: 6587 RVA: 0x0014A820 File Offset: 0x00149820
	internal spr\u244F ᜇ()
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
		return this.ᜂ;
	}

	// Token: 0x060019BC RID: 6588 RVA: 0x0014A864 File Offset: 0x00149864
	public object ᜄ()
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
		return this.ᜁ.Current;
	}

	// Token: 0x04001889 RID: 6281
	private readonly ArrayList ᜀ = new ArrayList();

	// Token: 0x0400188A RID: 6282
	private IEnumerator ᜁ;

	// Token: 0x0400188B RID: 6283
	private spr\u244F ᜂ;
}
