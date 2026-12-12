using System;
using System.Drawing;

// Token: 0x020004D0 RID: 1232
internal abstract class spr\u1BAB
{
	// Token: 0x06002103 RID: 8451 RVA: 0x00199B08 File Offset: 0x00198B08
	protected spr\u1BAB(spr\u2002 A_0, sprᤔ A_1)
	{
		this.ᜀ = A_1;
		this.ᜁ = A_0;
	}

	// Token: 0x06002104 RID: 8452 RVA: 0x00199B2C File Offset: 0x00198B2C
	public SizeF ᜥ()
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

	// Token: 0x06002105 RID: 8453 RVA: 0x00199B70 File Offset: 0x00198B70
	public bool ᜦ()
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
		return this.ᜃ;
	}

	// Token: 0x06002106 RID: 8454 RVA: 0x00199BB4 File Offset: 0x00198BB4
	public sprᤔ ᜤ()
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
		return this.ᜀ;
	}

	// Token: 0x06002107 RID: 8455 RVA: 0x00199BF8 File Offset: 0x00198BF8
	internal spr\u2002 ᜨ()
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
		return this.ᜁ;
	}

	// Token: 0x06002108 RID: 8456 RVA: 0x00199C3C File Offset: 0x00198C3C
	protected sprά ᜧ()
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
		return this.ᜤ().ᜀ();
	}

	// Token: 0x06002109 RID: 8457 RVA: 0x00199C84 File Offset: 0x00198C84
	internal spr\u24A6 ᜀ(SizeF A_0, bool A_1)
	{
		spr\u24A6 spr_u24A;
		try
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
			this.ᜂ = A_0;
			this.ᜃ = A_1;
			spr_u24A = this.ᜃ();
		}
		catch (Exception)
		{
			this.ᜤ().ᜀ(true);
			spr_u24A = null;
		}
		return spr_u24A;
	}

	// Token: 0x0600210A RID: 8458
	protected abstract spr\u24A6 ᜃ();

	// Token: 0x04001CC9 RID: 7369
	private readonly sprᤔ ᜀ;

	// Token: 0x04001CCA RID: 7370
	private readonly spr\u2002 ᜁ;

	// Token: 0x04001CCB RID: 7371
	private SizeF ᜂ;

	// Token: 0x04001CCC RID: 7372
	private bool ᜃ;
}
