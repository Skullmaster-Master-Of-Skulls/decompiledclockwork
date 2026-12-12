using System;
using System.Collections;
using System.Drawing;

// Token: 0x020005E2 RID: 1506
internal class sprᜋ
{
	// Token: 0x06002B6A RID: 11114 RVA: 0x00218ED4 File Offset: 0x00217ED4
	public sprᜋ(spr\u2002 A_0, spr\u1FA9 A_1, bool A_2)
	{
		this.ᜁ = new sprᢎ(A_2);
		if (A_2)
		{
			this.ᜄ().ᜂ();
		}
		else
		{
			this.ᜄ().ᜁ(A_0.ᜊ());
		}
		this.ᜄ = new spr\u2409(this.ᜄ(), A_0, A_2);
		this.ᜂ = A_1;
	}

	// Token: 0x06002B6B RID: 11115 RVA: 0x00218F48 File Offset: 0x00217F48
	public PointF ᜂ()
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

	// Token: 0x06002B6C RID: 11116 RVA: 0x00218F8C File Offset: 0x00217F8C
	public void ᜂ(PointF A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x06002B6D RID: 11117 RVA: 0x00218FD0 File Offset: 0x00217FD0
	public spr\u2409 ᜁ()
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
		return this.ᜄ;
	}

	// Token: 0x06002B6E RID: 11118 RVA: 0x00219014 File Offset: 0x00218014
	public sprᢎ ᜄ()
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

	// Token: 0x06002B6F RID: 11119 RVA: 0x00219058 File Offset: 0x00218058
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
		this.ᜀ.Push(this.ᜄ);
		this.ᜄ = this.ᜄ.ᜏ();
	}

	// Token: 0x06002B70 RID: 11120 RVA: 0x002190B8 File Offset: 0x002180B8
	public void ᜀ()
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
		this.ᜄ = (spr\u2409)this.ᜀ.Pop();
	}

	// Token: 0x06002B71 RID: 11121 RVA: 0x0021910C File Offset: 0x0021810C
	public void ᜀ(PointF A_0)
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
		this.ᜂ(A_0);
		this.ᜂ.ᜀ(false);
	}

	// Token: 0x06002B72 RID: 11122 RVA: 0x0021915C File Offset: 0x0021815C
	public void ᜁ(PointF A_0)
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
		this.ᜂ.ᜀ(A_0);
		this.ᜂ(A_0);
	}

	// Token: 0x040022B5 RID: 8885
	private readonly Stack ᜀ = new Stack();

	// Token: 0x040022B6 RID: 8886
	private readonly sprᢎ ᜁ;

	// Token: 0x040022B7 RID: 8887
	private readonly spr\u1FA9 ᜂ;

	// Token: 0x040022B8 RID: 8888
	private PointF ᜃ = PointF.Empty;

	// Token: 0x040022B9 RID: 8889
	private spr\u2409 ᜄ;
}
