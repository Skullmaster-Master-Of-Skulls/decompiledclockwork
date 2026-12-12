using System;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x0200095B RID: 2395
internal class spr\u2354 : spr\u192B
{
	// Token: 0x0600498A RID: 18826 RVA: 0x003B26B0 File Offset: 0x003B16B0
	public spr\u2354(spr\u1DAA A_0, spr\u192B A_1)
	{
		int num = 8;
		base..ctor(A_0, A_1);
		this.ᜂ = new byte[][] { Encoding.ASCII.GetBytes(PdfNamedAction.b("튅慎\ueb89\uef8b\ue58d\udb8f\uf791\ue693\uf895", num)) };
		this.ᜁ = new byte[][]
		{
			Encoding.ASCII.GetBytes(PdfNamedAction.b("讅芇", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("讅", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("貅", num))
		};
		base.ᜀ(new sprᲚ[0]);
	}

	// Token: 0x0600498B RID: 18827 RVA: 0x003B2764 File Offset: 0x003B1764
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

	// Token: 0x0600498C RID: 18828 RVA: 0x003B27A8 File Offset: 0x003B17A8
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

	// Token: 0x0600498D RID: 18829 RVA: 0x003B27EC File Offset: 0x003B17EC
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

	// Token: 0x0600498E RID: 18830 RVA: 0x003B2840 File Offset: 0x003B1840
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

	// Token: 0x0600498F RID: 18831 RVA: 0x003B28AC File Offset: 0x003B18AC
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

	// Token: 0x06004990 RID: 18832 RVA: 0x003B28F0 File Offset: 0x003B18F0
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

	// Token: 0x04003519 RID: 13593
	private new string ᜀ;

	// Token: 0x0400351A RID: 13594
	private new StringBuilder ᜁ;
}
