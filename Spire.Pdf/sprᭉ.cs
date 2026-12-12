using System;
using System.Globalization;
using Spire.Pdf.Actions;

// Token: 0x0200063A RID: 1594
internal class sprᭉ
{
	// Token: 0x06002DE9 RID: 11753 RVA: 0x00240D3C File Offset: 0x0023FD3C
	public sprᭉ(string A_0)
	{
		int num = 5;
		base..ctor();
		string[] array = A_0.Split(new char[] { ';' });
		if (array.Length != 2)
		{
			throw new ArgumentException(PdfNamedAction.b("\uea82\ueb84Ꞇ\ue888力\uea8c搜ﲐ\uf692ﮔ\ue396릘\uf39aﲜ\uec9e膠풢\ud7a4좦잨첪趬즮\udeb0솲\ud8b4횶춸", num));
		}
		this.ᜁ(array[0]);
		this.ᜀ(array[1].Replace(PdfNamedAction.b("ꎂ", num), ""));
	}

	// Token: 0x06002DEA RID: 11754 RVA: 0x00240DB4 File Offset: 0x0023FDB4
	public sprᭉ(string A_0, string A_1)
	{
		this.ᜁ(A_0);
		this.ᜀ(A_1);
	}

	// Token: 0x06002DEB RID: 11755 RVA: 0x00240DD8 File Offset: 0x0023FDD8
	public bool ᜂ()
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
		return this.ᜅ().Length > 4;
	}

	// Token: 0x06002DEC RID: 11756 RVA: 0x00240E24 File Offset: 0x0023FE24
	public int[] ᜃ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
			{
				int num2;
				if (num2 >= this.ᜂ.Length)
				{
					num = 5;
					continue;
				}
				this.ᜂ[num2] = int.Parse(this.ᜅ().Substring(num2 * 4, 4), NumberStyles.HexNumber);
				num2++;
				num = 2;
				continue;
			}
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0045;
				default:
					if (false)
					{
					}
					goto IL_0045;
				}
				break;
			case 3:
			{
				if (true)
				{
				}
				int num3 = this.ᜅ().Length / 4;
				this.ᜂ = new int[num3];
				int num2 = 0;
				num = 4;
				continue;
			}
			case 4:
				goto IL_0045;
			case 5:
				goto IL_0060;
			}
			if (this.ᜂ == null)
			{
				num = 3;
				continue;
			}
			break;
			IL_0045:
			num = 0;
		}
		IL_0060:
		return this.ᜂ;
	}

	// Token: 0x06002DED RID: 11757 RVA: 0x00240F20 File Offset: 0x0023FF20
	public string ᜁ()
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

	// Token: 0x06002DEE RID: 11758 RVA: 0x00240F64 File Offset: 0x0023FF64
	private void ᜁ(string A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x06002DEF RID: 11759 RVA: 0x00240FA8 File Offset: 0x0023FFA8
	public string ᜅ()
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

	// Token: 0x06002DF0 RID: 11760 RVA: 0x00240FEC File Offset: 0x0023FFEC
	private void ᜀ(string A_0)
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

	// Token: 0x06002DF1 RID: 11761 RVA: 0x00241030 File Offset: 0x00240030
	public int ᜀ()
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
		return this.ᜃ()[0];
	}

	// Token: 0x06002DF2 RID: 11762 RVA: 0x00241074 File Offset: 0x00240074
	public virtual string ᜄ()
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
		return string.Concat(new object[]
		{
			this.ᜁ(),
			';',
			this.ᜅ(),
			'(',
			(char)this.ᜀ(),
			')'
		});
	}

	// Token: 0x04002459 RID: 9305
	private string ᜀ;

	// Token: 0x0400245A RID: 9306
	private string ᜁ;

	// Token: 0x0400245B RID: 9307
	private int[] ᜂ;
}
