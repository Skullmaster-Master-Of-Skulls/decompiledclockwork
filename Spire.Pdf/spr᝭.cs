using System;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x0200095C RID: 2396
internal class spr\u176D : spr\u192B
{
	// Token: 0x06004991 RID: 18833 RVA: 0x003B2944 File Offset: 0x003B1944
	public spr\u176D(spr\u1DAA A_0, spr\u192B A_1)
	{
		int num = 18;
		base..ctor(A_0, A_1);
		this.ᜂ = new byte[][] { Encoding.ASCII.GetBytes(PdfNamedAction.b("\udb8f슑첓", num)) };
		this.ᜁ = new byte[][]
		{
			Encoding.ASCII.GetBytes(PdfNamedAction.b("鶏频", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("鶏", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("骏", num))
		};
		base.ᜀ(new sprᲚ[0]);
	}

	// Token: 0x06004992 RID: 18834 RVA: 0x003B29F8 File Offset: 0x003B19F8
	public string ᜀ()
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

	// Token: 0x06004993 RID: 18835 RVA: 0x003B2A3C File Offset: 0x003B1A3C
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

	// Token: 0x06004994 RID: 18836 RVA: 0x003B2A80 File Offset: 0x003B1A80
	public override void ᜁ()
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
		this.ᜀ = null;
		this.ᜁ = new StringBuilder();
		base.ᜁ();
	}

	// Token: 0x06004995 RID: 18837 RVA: 0x003B2AD4 File Offset: 0x003B1AD4
	protected override void ᜀ(int A_0)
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
		this.ᜁ.Append(Encoding.ASCII.GetString(new byte[] { this.ᜄ[A_0] }));
		base.ᜀ(A_0);
	}

	// Token: 0x06004996 RID: 18838 RVA: 0x003B2B40 File Offset: 0x003B1B40
	public override void ᜀ(object A_0)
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
		base.ᜀ(A_0);
	}

	// Token: 0x06004997 RID: 18839 RVA: 0x003B2B84 File Offset: 0x003B1B84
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
		this.ᜀ = this.ᜁ.ToString();
		base.ᜂ();
	}

	// Token: 0x0400351B RID: 13595
	private new string ᜀ;

	// Token: 0x0400351C RID: 13596
	private new StringBuilder ᜁ;
}
