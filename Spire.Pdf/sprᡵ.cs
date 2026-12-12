using System;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x0200053A RID: 1338
internal class sprᡵ : sprᲚ
{
	// Token: 0x0600243C RID: 9276 RVA: 0x001C40E4 File Offset: 0x001C30E4
	public sprᡵ(sprᲚ A_0, byte[] A_1)
	{
		int num = 16;
		base..ctor(A_0, A_1);
		base.ᜁ(true);
		this.ᜂ = new byte[][] { Encoding.ASCII.GetBytes(PdfNamedAction.b("\uf58d", num)) };
		this.ᜁ = new byte[][] { Encoding.ASCII.GetBytes(PdfNamedAction.b("\uf38d", num)) };
		this.ᜁ = new StringBuilder();
	}

	// Token: 0x0600243D RID: 9277 RVA: 0x001C4168 File Offset: 0x001C3168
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

	// Token: 0x0600243E RID: 9278 RVA: 0x001C41AC File Offset: 0x001C31AC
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

	// Token: 0x0600243F RID: 9279 RVA: 0x001C41F0 File Offset: 0x001C31F0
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

	// Token: 0x06002440 RID: 9280 RVA: 0x001C4244 File Offset: 0x001C3244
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

	// Token: 0x06002441 RID: 9281 RVA: 0x001C42B0 File Offset: 0x001C32B0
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

	// Token: 0x04001E8E RID: 7822
	private new string ᜀ;

	// Token: 0x04001E8F RID: 7823
	private new StringBuilder ᜁ;
}
