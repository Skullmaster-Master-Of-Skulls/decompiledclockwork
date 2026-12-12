using System;
using System.Drawing;
using Spire.Pdf.Actions;

// Token: 0x02000836 RID: 2102
internal class sprᠳ
{
	// Token: 0x0600405B RID: 16475 RVA: 0x00338B1C File Offset: 0x00337B1C
	public sprᠳ()
	{
	}

	// Token: 0x0600405C RID: 16476 RVA: 0x00338B30 File Offset: 0x00337B30
	public sprᠳ(float A_0, float A_1)
	{
		int num = 19;
		base..ctor();
		if (A_1 < 0f)
		{
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("戀\uf692ﲔ\uf096\uf198\uef9a", num), A_1, PdfNamedAction.b("자\uf292璉\ue296ﲘ뮚ﺜﺞ쾠莢쮤좦\udda8讪쾬쪮醰\udfb2킴쒶쪸鮺趼", num));
		}
		this.ᜀ(A_0);
		this.ᜁ(A_1);
	}

	// Token: 0x0600405D RID: 16477 RVA: 0x00338B8C File Offset: 0x00337B8C
	public float ᜁ()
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

	// Token: 0x0600405E RID: 16478 RVA: 0x00338BD0 File Offset: 0x00337BD0
	public void ᜀ(float A_0)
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

	// Token: 0x0600405F RID: 16479 RVA: 0x00338C14 File Offset: 0x00337C14
	public float ᜀ()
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

	// Token: 0x06004060 RID: 16480 RVA: 0x00338C58 File Offset: 0x00337C58
	public void ᜁ(float A_0)
	{
		int num = 5;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			if (A_0 >= 0f)
			{
				this.ᜁ = A_0;
				return;
			}
			break;
		}
		if (true)
		{
		}
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf582\ue484\ueb86ﲈ\uee8a", num), A_0, PdfNamedAction.b("쮂\ue084\uee86\uee88\ue38a歷꾎\uf290\uf292ﮔ랖\uf798\uf49a\ue99c뾞쎠욢薤쮦첨\ud8aa\udeac辮膰", num));
	}

	// Token: 0x06004061 RID: 16481 RVA: 0x00338CD8 File Offset: 0x00337CD8
	public static sprᠳ ᜀ(sprᠳ A_0, sprᠳ A_1)
	{
		int num = 4;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0078;
				default:
					goto IL_005F;
				}
				break;
			case 1:
				if (!A_0.ᜀ(A_1))
				{
					goto IL_0078;
				}
				goto IL_00E1;
			case 2:
				goto IL_0080;
			case 3:
				goto IL_00DF;
			case 4:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 1;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num2 = 4;
			continue;
			IL_0078:
			num2 = 2;
		}
		IL_005F:
		if (false)
		{
		}
		if (true)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\uf081\ue183\ue185\ue187\ue589\ue28b뾍", num));
		IL_0080:
		throw new ArgumentException(PdfNamedAction.b("횁\uec83\ue385ꢇ黎ﲋ\ueb8d\uf38fﮑ\uf293ﾕﶗﺙ벛\uec9d얟얡춣즥욧\ud9a9貫쪭\udfaf\udcb1鎳습颷펹튻쪽ꖿ냁럃ꏅꯇ뻉", num));
		IL_00DF:
		throw new ArgumentNullException(PdfNamedAction.b("\uf081\ue183\ue185\ue187\ue589\ue28b벍", num));
		IL_00E1:
		sprᠳ sprᠳ = new sprᠳ();
		float num3 = Math.Min(A_0.ᜁ(), A_1.ᜁ());
		float num4 = Math.Max(A_0.ᜁ() + A_0.ᜀ(), A_1.ᜁ() + A_1.ᜀ()) - num3;
		sprᠳ.ᜀ(num3);
		sprᠳ.ᜁ(num4);
		return sprᠳ;
	}

	// Token: 0x06004062 RID: 16482 RVA: 0x00338E10 File Offset: 0x00337E10
	public bool ᜀ(sprᠳ A_0)
	{
		int num = 4;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			if (A_0 != null)
			{
				RectangleF rectangleF = new RectangleF(0f, this.ᜁ(), 1f, this.ᜀ());
				RectangleF rectangleF2 = new RectangleF(0f, A_0.ᜁ(), 1f, A_0.ᜀ());
				return rectangleF.IntersectsWith(rectangleF2);
			}
			break;
		}
		throw new ArgumentNullException(PdfNamedAction.b("\uf081\ue183\ue185\ue187\ue589\ue28b", num));
	}

	// Token: 0x04002DE1 RID: 11745
	private float ᜀ;

	// Token: 0x04002DE2 RID: 11746
	private float ᜁ;
}
