using System;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x02000AA7 RID: 2727
internal class sprℜ : spr\u192B, sprᡂ
{
	// Token: 0x0600558E RID: 21902 RVA: 0x0044EE90 File Offset: 0x0044DE90
	public sprℜ(spr\u1DAA A_0, spr\u192B A_1)
	{
		int num = 7;
		base..ctor(A_0, A_1);
		base.ᜂ(true);
		this.ᜂ = new byte[][]
		{
			Encoding.ASCII.GetBytes(PdfNamedAction.b("힄쎆ꦈ", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("ꢄﮆꦈ", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("힄쎆", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("ꢄﮆ", num))
		};
		this.ᜁ = new byte[][]
		{
			Encoding.ASCII.GetBytes(PdfNamedAction.b("ꖄ즆\ud988膊", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("ꖄ즆\ud988蚊", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("ꖄﮆ莈", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("ꖄﮆ蒈", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("쮄힆莈", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("쮄힆蒈", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("濾趆", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("濾誆", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("ꖄ\ue986\ue688\uea8a\uee8c\uec8e\uf490\ue092\ue694랖\ue998\uee9a\ue99c", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("\ueb84\ue886\ue888\ue88a\uee8c\uea8e\ue290\ue092떔\ue796\uec98\uef9a", num))
		};
	}

	// Token: 0x0600558F RID: 21903 RVA: 0x0044F050 File Offset: 0x0044E050
	public new byte[] ᜄ()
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

	// Token: 0x06005590 RID: 21904 RVA: 0x0044F094 File Offset: 0x0044E094
	public new int ᜃ()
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
		return this.ᜄ;
	}

	// Token: 0x06005591 RID: 21905 RVA: 0x0044F0D8 File Offset: 0x0044E0D8
	public new void ᜁ(int A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x06005592 RID: 21906 RVA: 0x0044F11C File Offset: 0x0044E11C
	public int ᜀ()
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
		return this.ᜃ;
	}

	// Token: 0x06005593 RID: 21907 RVA: 0x0044F160 File Offset: 0x0044E160
	public new void ᜂ(int A_0)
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

	// Token: 0x06005594 RID: 21908 RVA: 0x0044F1A4 File Offset: 0x0044E1A4
	public override void ᜁ()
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
		this.ᜀ = null;
		this.ᜁ = null;
		this.ᜂ = new spr\u1CFB(spr\u1CFB.Mode.Charstring);
		base.ᜁ();
	}

	// Token: 0x06005595 RID: 21909 RVA: 0x0044F200 File Offset: 0x0044E200
	protected override void ᜀ(int A_0)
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
		byte b = this.ᜂ.ᜁ(this.ᜄ[A_0]);
		this.ᜁ.ᜀ(b);
		base.ᜀ(A_0);
	}

	// Token: 0x06005596 RID: 21910 RVA: 0x0044F264 File Offset: 0x0044E264
	protected override void ᜅ()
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
		base.ᜅ();
		this.ᜁ = new spr\u2178(((sprᡂ)this).ᜀ());
	}

	// Token: 0x06005597 RID: 21911 RVA: 0x0044F2B8 File Offset: 0x0044E2B8
	protected override void ᜂ()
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
		this.ᜀ = new byte[this.ᜁ.ᜁ() - base.ᜆ().ᜂ()];
		Array.Copy(this.ᜁ.ᜀ(), base.ᜆ().ᜂ(), this.ᜀ, 0, this.ᜁ.ᜁ() - base.ᜆ().ᜂ());
		base.ᜂ();
	}

	// Token: 0x04003D16 RID: 15638
	private new byte[] ᜀ;

	// Token: 0x04003D17 RID: 15639
	private new spr\u2178 ᜁ;

	// Token: 0x04003D18 RID: 15640
	private new spr\u1CFB ᜂ;

	// Token: 0x04003D19 RID: 15641
	private new int ᜃ;

	// Token: 0x04003D1A RID: 15642
	private new int ᜄ;
}
