using System;

// Token: 0x020006F9 RID: 1785
internal class spr\u2334 : spr\u2321
{
	// Token: 0x06003486 RID: 13446 RVA: 0x002AFD38 File Offset: 0x002AED38
	public spr\u2334(double A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06003487 RID: 13447 RVA: 0x002AFD54 File Offset: 0x002AED54
	public double ᜁ(sprỞ A_0)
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
		string text = A_0.ToString();
		sprᝊ sprᝊ = A_0.ᜏ().ᜀ().ᜃ();
		double num = (double)sprᝊ.ᜁ(text);
		return num * this.ᜀ;
	}

	// Token: 0x06003488 RID: 13448 RVA: 0x002AFDBC File Offset: 0x002AEDBC
	public double ᜀ(sprỞ A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (true)
			{
			}
			if (false)
			{
			}
			string text = A_0.ToString();
			if (spr\u1CC6.ᜋ(text))
			{
				sprᝊ sprᝊ = A_0.ᜏ().ᜀ().ᜃ();
				double num = (double)sprᝊ.ᜁ(text);
				int num2 = spr\u2333.ᜀ(text);
				return num * (this.ᜀ - 1.0) / (double)num2;
			}
			break;
		}
		}
		return 0.0;
	}

	// Token: 0x040028B3 RID: 10419
	private readonly double ᜀ;
}
