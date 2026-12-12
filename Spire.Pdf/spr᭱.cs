using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Fields;

// Token: 0x0200082E RID: 2094
internal class spr\u1B71 : sprℓ
{
	// Token: 0x06004015 RID: 16405 RVA: 0x003368B0 File Offset: 0x003358B0
	public float ᜂ()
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

	// Token: 0x06004016 RID: 16406 RVA: 0x003368F4 File Offset: 0x003358F4
	public void ᜀ(float A_0)
	{
		int num = 8;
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
		this.ᜂ.ᜀ(PdfNamedAction.b("톅", num), this.ᜀ);
	}

	// Token: 0x06004017 RID: 16407 RVA: 0x00336960 File Offset: 0x00335960
	public PdfBorderStyle ᜁ()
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

	// Token: 0x06004018 RID: 16408 RVA: 0x003369A4 File Offset: 0x003359A4
	public void ᜁ(PdfBorderStyle A_0)
	{
		int num = 2;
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
		this.ᜂ.ᜀ(PdfNamedAction.b("퍿", num), this.ᜀ(this.ᜁ));
	}

	// Token: 0x06004019 RID: 16409 RVA: 0x00336A14 File Offset: 0x00335A14
	public spr\u1B71()
	{
		int num = 18;
		this.ᜀ = 1f;
		this.ᜂ = new spr\u1C3E();
		base..ctor();
		this.ᜂ.ᜁ(PdfNamedAction.b("쒏\ueb91\ue493\uf395", num), new spr\u2017(PdfNamedAction.b("튏\ufd91\ue693\uf295ﶗ\ue899", num)));
		this.ᜂ.ᜀ(PdfNamedAction.b("쎏", num), this.ᜀ(this.ᜁ));
	}

	// Token: 0x0600401A RID: 16410 RVA: 0x00336A98 File Offset: 0x00335A98
	private string ᜀ(PdfBorderStyle A_0)
	{
		int num = 19;
		switch (A_0)
		{
		case PdfBorderStyle.Solid:
			goto IL_0069;
		case PdfBorderStyle.Dashed:
			break;
		case PdfBorderStyle.Beveled:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				return PdfNamedAction.b("펐", num);
			}
			break;
		case PdfBorderStyle.Inset:
			return PdfNamedAction.b("\ud890", num);
		case PdfBorderStyle.Underline:
			return PdfNamedAction.b("쒐", num);
		default:
			goto IL_0069;
		}
		return PdfNamedAction.b("햐", num);
		IL_0069:
		return PdfNamedAction.b("슐", num);
	}

	// Token: 0x0600401B RID: 16411 RVA: 0x00336B44 File Offset: 0x00335B44
	spr\u23E2 sprℓ.ᜀ()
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

	// Token: 0x04002DC0 RID: 11712
	private float ᜀ;

	// Token: 0x04002DC1 RID: 11713
	private PdfBorderStyle ᜁ;

	// Token: 0x04002DC2 RID: 11714
	private spr\u1C3E ᜂ;
}
