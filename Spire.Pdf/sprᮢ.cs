using System;
using System.Collections;
using System.IO;

// Token: 0x02000893 RID: 2195
internal abstract class spr\u1BA2
{
	// Token: 0x060043B1 RID: 17329 RVA: 0x003643EC File Offset: 0x003633EC
	protected spr\u1BA2(spr\u24A2 A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x060043B2 RID: 17330 RVA: 0x00364414 File Offset: 0x00363414
	public spr\u24A2 ᜄ()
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

	// Token: 0x060043B3 RID: 17331 RVA: 0x00364458 File Offset: 0x00363458
	public sprᢚ ᜃ()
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

	// Token: 0x060043B4 RID: 17332
	public abstract bool ᜁ();

	// Token: 0x060043B5 RID: 17333 RVA: 0x0036449C File Offset: 0x0036349C
	protected void ᜅ()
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
		this.ᜁ(this.ᜄ().ᜋ().ᜁ()
			.ᜁ());
	}

	// Token: 0x060043B6 RID: 17334 RVA: 0x003644F4 File Offset: 0x003634F4
	public int ᜁ(int A_0)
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
			if (!this.ᜁ.ᜄ(A_0))
			{
				spr\u2211 spr_u = this.ᜄ().ᜋ().ᜃ(A_0);
				int num = this.ᜀ(spr_u.ᜃ());
				this.ᜁ.ᜁ(A_0, num);
				return num;
			}
			break;
		}
		if (true)
		{
		}
		return (int)this.ᜁ.ᜇ(A_0);
	}

	// Token: 0x060043B7 RID: 17335
	public abstract void ᜀ(Stream A_0);

	// Token: 0x060043B8 RID: 17336
	public abstract Hashtable ᜀ();

	// Token: 0x060043B9 RID: 17337
	protected abstract int ᜀ(int A_0);

	// Token: 0x040030D1 RID: 12497
	private readonly spr\u24A2 ᜀ;

	// Token: 0x040030D2 RID: 12498
	private readonly sprᢚ ᜁ = new sprᢚ();
}
