using System;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x020009CF RID: 2511
internal class sprḮ : sprᲚ
{
	// Token: 0x06004D4A RID: 19786 RVA: 0x003EBFAC File Offset: 0x003EAFAC
	public sprḮ(sprᲚ A_0, byte[] A_1)
	{
		int num = 18;
		base..ctor(A_0, A_1);
		this.ᜂ = new byte[][] { Encoding.ASCII.GetBytes(PdfNamedAction.b("뾏", num)) };
		this.ᜁ = new byte[][] { Encoding.ASCII.GetBytes(PdfNamedAction.b("낏", num)) };
		this.ᜁ = new StringBuilder();
	}

	// Token: 0x06004D4B RID: 19787 RVA: 0x003EC028 File Offset: 0x003EB028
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

	// Token: 0x06004D4C RID: 19788 RVA: 0x003EC06C File Offset: 0x003EB06C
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

	// Token: 0x06004D4D RID: 19789 RVA: 0x003EC0B0 File Offset: 0x003EB0B0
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

	// Token: 0x06004D4E RID: 19790 RVA: 0x003EC104 File Offset: 0x003EB104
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

	// Token: 0x06004D4F RID: 19791 RVA: 0x003EC170 File Offset: 0x003EB170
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

	// Token: 0x04003818 RID: 14360
	private new string ᜀ;

	// Token: 0x04003819 RID: 14361
	private new StringBuilder ᜁ;
}
