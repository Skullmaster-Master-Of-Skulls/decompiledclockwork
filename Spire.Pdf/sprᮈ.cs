using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x020009A7 RID: 2471
internal class sprᮈ : sprℓ
{
	// Token: 0x06004C1F RID: 19487 RVA: 0x003D3C90 File Offset: 0x003D2C90
	public sprᧆ ᜂ()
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

	// Token: 0x06004C20 RID: 19488 RVA: 0x003D3CD4 File Offset: 0x003D2CD4
	public void ᜀ(sprᧆ A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06004C21 RID: 19489 RVA: 0x003D3D18 File Offset: 0x003D2D18
	public string ᜃ()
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

	// Token: 0x06004C22 RID: 19490 RVA: 0x003D3D5C File Offset: 0x003D2D5C
	public void ᜀ(string A_0)
	{
		int num = 6;
		for (;;)
		{
			IL_0009:
			int num2 = 1;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0009;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						if (A_0.Length == 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_009C;
					case 2:
						goto IL_0050;
					case 3:
						goto IL_007E;
					}
					if (A_0 == null)
					{
						num2 = 2;
					}
					else
					{
						num2 = 0;
					}
					break;
				}
			}
		}
		IL_0050:
		throw new ArgumentNullException(PdfNamedAction.b("슃\uef85\ue487\uef89슋\uef8dﶏ\uf791", num));
		IL_007E:
		if (true)
		{
		}
		throw new ArithmeticException(PdfNamedAction.b("슃\uef85\ue487\uef89슋\uef8dﶏ\uf791뒓\uf595聯\uf499벛\uf09d쾟횡蒣쒥춧誩즫쎭삯욱춳隵쮷캹캻ힽ꺿ꗁ\ueac3", num));
		IL_009C:
		this.ᜀ = Path.GetFullPath(A_0);
	}

	// Token: 0x06004C23 RID: 19491 RVA: 0x003D3E1C File Offset: 0x003D2E1C
	public sprᮈ(string A_0)
	{
		int num = 16;
		this.ᜀ = string.Empty;
		this.ᜁ = new sprᧆ();
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\ue88d憐ﺑ\uf193\ud895聯\uf799鍊", num));
		}
		spr\u1A63.ᜀ(A_0);
		this.ᜀ(A_0);
		this.ᜁ.ᜁ(new sprỨ(this.ᜀ));
	}

	// Token: 0x06004C24 RID: 19492 RVA: 0x003D3E8C File Offset: 0x003D2E8C
	private void ᜀ(object A_0, spr\u2353 A_1)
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
		this.ᜀ();
	}

	// Token: 0x06004C25 RID: 19493 RVA: 0x003D3ED0 File Offset: 0x003D2ED0
	protected void ᜀ()
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		FileStream fileStream = new FileStream(this.ᜃ(), FileMode.Open, FileAccess.Read);
		try
		{
			byte[] array = sprᧆ.ᜁ(fileStream);
			this.ᜁ.ᜋ();
			this.ᜁ.ᜂ().Write(array, 0, array.Length);
		}
		finally
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					((IDisposable)fileStream).Dispose();
					num = 2;
					continue;
				case 2:
					goto IL_009E;
				}
				if (fileStream == null)
				{
					break;
				}
				num = 0;
			}
			IL_009E:;
		}
	}

	// Token: 0x06004C26 RID: 19494 RVA: 0x003D3F90 File Offset: 0x003D2F90
	spr\u23E2 sprℓ.ᜁ()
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

	// Token: 0x04003629 RID: 13865
	private string ᜀ;

	// Token: 0x0400362A RID: 13866
	private sprᧆ ᜁ;
}
