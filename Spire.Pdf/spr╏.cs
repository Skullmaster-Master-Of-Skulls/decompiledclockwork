using System;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x0200085F RID: 2143
internal class spr\u254F : spr\u192B, sprᡂ
{
	// Token: 0x06004200 RID: 16896 RVA: 0x00351594 File Offset: 0x00350594
	public spr\u254F(spr\u1DAA A_0, spr\u192B A_1)
	{
		int num = 13;
		base..ctor(A_0, A_1);
		base.ᜂ(true);
		this.ᜂ = new byte[][]
		{
			Encoding.ASCII.GetBytes(PdfNamedAction.b("\ud98a즌꾎", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("Ꚋ\uf18c꾎", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("\ud98a즌", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("Ꚋ\uf18c", num))
		};
		this.ᜁ = new byte[][]
		{
			Encoding.ASCII.GetBytes(PdfNamedAction.b("ꮊ쎌쮎鲐", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("ꮊ쎌쮎鮐", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("ꮊ\uf18cꊎ鲐", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("ꮊ\uf18cꊎ鮐", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("얊즌芎", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("얊즌薎", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("\uf78aꂌ芎", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("\uf78aꂌ薎", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("ꮊ\ue38c\ue08e\uf090\uf092\uf694\uf296\uea98\ue89a붜ﮞ쒠얢", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("\ue58a\ue28c\uee8e\uf290\uf092\uf094\ue496\uea98뮚列爵잠", num))
		};
	}

	// Token: 0x06004201 RID: 16897 RVA: 0x00351754 File Offset: 0x00350754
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
		return this.ᜂ;
	}

	// Token: 0x06004202 RID: 16898 RVA: 0x00351798 File Offset: 0x00350798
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
		return this.ᜁ;
	}

	// Token: 0x06004203 RID: 16899 RVA: 0x003517DC File Offset: 0x003507DC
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
		this.ᜁ = A_0;
	}

	// Token: 0x06004204 RID: 16900 RVA: 0x00351820 File Offset: 0x00350820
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
		return this.ᜀ;
	}

	// Token: 0x06004205 RID: 16901 RVA: 0x00351864 File Offset: 0x00350864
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
		this.ᜀ = A_0;
	}

	// Token: 0x06004206 RID: 16902 RVA: 0x003518A8 File Offset: 0x003508A8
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
		this.ᜂ = null;
		this.ᜃ = null;
		this.ᜄ = new spr\u1CFB(spr\u1CFB.Mode.Charstring);
		base.ᜁ();
	}

	// Token: 0x06004207 RID: 16903 RVA: 0x00351904 File Offset: 0x00350904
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
		byte b = this.ᜄ.ᜁ(this.ᜄ[A_0]);
		this.ᜃ.ᜀ(b);
		base.ᜀ(A_0);
	}

	// Token: 0x06004208 RID: 16904 RVA: 0x00351968 File Offset: 0x00350968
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
		this.ᜃ = new spr\u2178(((sprᡂ)this).ᜀ());
	}

	// Token: 0x06004209 RID: 16905 RVA: 0x003519BC File Offset: 0x003509BC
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
		this.ᜂ = new byte[this.ᜃ.ᜁ() - base.ᜆ().ᜂ()];
		Array.Copy(this.ᜃ.ᜀ(), base.ᜆ().ᜂ(), this.ᜂ, 0, this.ᜃ.ᜁ() - base.ᜆ().ᜂ());
		base.ᜂ();
	}

	// Token: 0x04003010 RID: 12304
	private new int ᜀ;

	// Token: 0x04003011 RID: 12305
	private new int ᜁ;

	// Token: 0x04003012 RID: 12306
	private new byte[] ᜂ;

	// Token: 0x04003013 RID: 12307
	private new spr\u2178 ᜃ;

	// Token: 0x04003014 RID: 12308
	private new spr\u1CFB ᜄ;
}
