using System;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x02000412 RID: 1042
internal class spr\u20C9 : spr\u192B
{
	// Token: 0x06001A70 RID: 6768 RVA: 0x001501B4 File Offset: 0x0014F1B4
	public spr\u20C9(spr\u1DAA A_0, spr\u192B A_1)
	{
		int num = 1;
		base..ctor(A_0, A_1);
		this.ᜂ = new byte[][] { Encoding.ASCII.GetBytes(PdfNamedAction.b("㱾슀", num)) };
		this.ᜁ = new byte[][]
		{
			Encoding.ASCII.GetBytes(PdfNamedAction.b("牾讀", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("牾", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("畾", num))
		};
		base.ᜀ(new sprᲚ[0]);
	}

	// Token: 0x06001A71 RID: 6769 RVA: 0x00150268 File Offset: 0x0014F268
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

	// Token: 0x06001A72 RID: 6770 RVA: 0x001502AC File Offset: 0x0014F2AC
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

	// Token: 0x06001A73 RID: 6771 RVA: 0x001502F0 File Offset: 0x0014F2F0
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

	// Token: 0x06001A74 RID: 6772 RVA: 0x00150344 File Offset: 0x0014F344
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

	// Token: 0x06001A75 RID: 6773 RVA: 0x001503B0 File Offset: 0x0014F3B0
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

	// Token: 0x06001A76 RID: 6774 RVA: 0x001503F4 File Offset: 0x0014F3F4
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

	// Token: 0x040018C8 RID: 6344
	private new string ᜀ;

	// Token: 0x040018C9 RID: 6345
	private new StringBuilder ᜁ;
}
