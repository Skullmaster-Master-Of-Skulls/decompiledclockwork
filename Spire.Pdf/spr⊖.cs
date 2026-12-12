using System;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x0200095D RID: 2397
internal class spr\u2296 : spr\u192B
{
	// Token: 0x06004998 RID: 18840 RVA: 0x003B2BD8 File Offset: 0x003B1BD8
	public spr\u2296(spr\u1DAA A_0, spr\u192B A_1)
	{
		int num = 9;
		base..ctor(A_0, A_1);
		this.ᜂ = new byte[][]
		{
			Encoding.ASCII.GetBytes(PdfNamedAction.b("쒆", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("쒆솈", num))
		};
		this.ᜁ = new byte[][]
		{
			Encoding.ASCII.GetBytes(PdfNamedAction.b("誆莈", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("誆", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("趆", num))
		};
		base.ᜀ(new sprᲚ[0]);
	}

	// Token: 0x06004999 RID: 18841 RVA: 0x003B2CA8 File Offset: 0x003B1CA8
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

	// Token: 0x0600499A RID: 18842 RVA: 0x003B2CEC File Offset: 0x003B1CEC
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

	// Token: 0x0600499B RID: 18843 RVA: 0x003B2D30 File Offset: 0x003B1D30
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

	// Token: 0x0600499C RID: 18844 RVA: 0x003B2D84 File Offset: 0x003B1D84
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

	// Token: 0x0600499D RID: 18845 RVA: 0x003B2DF0 File Offset: 0x003B1DF0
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

	// Token: 0x0600499E RID: 18846 RVA: 0x003B2E34 File Offset: 0x003B1E34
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

	// Token: 0x0400351D RID: 13597
	private new string ᜀ;

	// Token: 0x0400351E RID: 13598
	private new StringBuilder ᜁ;
}
