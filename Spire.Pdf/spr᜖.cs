using System;
using Spire.Pdf.General.Paper.Drawing.Rendering.BasicLayout;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x02000700 RID: 1792
internal class spr\u1716 : sprᲗ, spr\u1B65, spr\u20DC, spr\u1BFF, spr\u2444, spr\u2031
{
	// Token: 0x0600349A RID: 13466 RVA: 0x002B00BC File Offset: 0x002AF0BC
	public spr\u1716(string A_0, spr\u2382 A_1, sprᤕ A_2, sprᝊ A_3, bool A_4)
	{
		this.ᜄ = A_0;
		this.ᜂ = A_1;
		this.ᜀ = A_2;
		this.ᜁ = A_3;
		this.ᜃ = A_4;
		this.ᜅ = new spr\u2334((double)A_1.ᜊ());
	}

	// Token: 0x0600349B RID: 13467 RVA: 0x002B0108 File Offset: 0x002AF108
	spr\u20DC[] sprᲗ.ᜃ()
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
		return new spr\u20DC[] { this };
	}

	// Token: 0x0600349C RID: 13468 RVA: 0x002B0150 File Offset: 0x002AF150
	spr\u1B65 sprᲗ.ᜇ()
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
		return this;
	}

	// Token: 0x0600349D RID: 13469 RVA: 0x002B018C File Offset: 0x002AF18C
	TextAnchoringType spr\u1B65.ᜁ()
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
		return this.ᜁ(this.ᜂ.ᜈ());
	}

	// Token: 0x0600349E RID: 13470 RVA: 0x002B01D8 File Offset: 0x002AF1D8
	int spr\u1B65.ᜐ()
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
		return 1;
	}

	// Token: 0x0600349F RID: 13471 RVA: 0x002B0214 File Offset: 0x002AF214
	double spr\u1B65.ᜑ()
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
		return 0.0;
	}

	// Token: 0x060034A0 RID: 13472 RVA: 0x002B0258 File Offset: 0x002AF258
	private TextAnchoringType ᜁ(EmfPlusStringAlignment A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				return TextAnchoringType.Top;
			case 2:
				num = 1;
				continue;
			case 3:
				return TextAnchoringType.Top;
			case 4:
				switch (A_0)
				{
				case EmfPlusStringAlignment.Near:
					return TextAnchoringType.Top;
				case EmfPlusStringAlignment.Center:
					goto IL_0036;
				case EmfPlusStringAlignment.Far:
					return TextAnchoringType.Bottom;
				default:
					num = 2;
					continue;
				}
				break;
			}
			if (this.ᜃ)
			{
				num = 3;
			}
			else
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0036;
				default:
					if (false)
					{
					}
					num = 4;
					break;
				}
			}
		}
		return TextAnchoringType.Top;
		IL_0036:
		if (true)
		{
		}
		return TextAnchoringType.Center;
	}

	// Token: 0x060034A1 RID: 13473 RVA: 0x002B0308 File Offset: 0x002AF308
	sprᢲ[] spr\u20DC.ᜌ()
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
		return new sprᢲ[] { this };
	}

	// Token: 0x060034A2 RID: 13474 RVA: 0x002B0350 File Offset: 0x002AF350
	spr\u1BFF spr\u20DC.ᜉ()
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
		return this;
	}

	// Token: 0x060034A3 RID: 13475 RVA: 0x002B038C File Offset: 0x002AF38C
	TextAlignment spr\u1BFF.ᜄ()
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
		return this.ᜀ(this.ᜂ.ᜄ());
	}

	// Token: 0x060034A4 RID: 13476 RVA: 0x002B03D8 File Offset: 0x002AF3D8
	double spr\u1BFF.ᜊ()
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
		return 0.0;
	}

	// Token: 0x060034A5 RID: 13477 RVA: 0x002B041C File Offset: 0x002AF41C
	double spr\u1BFF.ᜋ()
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return (double)(this.ᜂ.ᜋ() * this.ᜁ.ᜐ());
	}

	// Token: 0x060034A6 RID: 13478 RVA: 0x002B0470 File Offset: 0x002AF470
	double spr\u1BFF.ᜎ()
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
		return (double)(this.ᜂ.ᜂ() * this.ᜁ.ᜐ());
	}

	// Token: 0x060034A7 RID: 13479 RVA: 0x002B04C4 File Offset: 0x002AF4C4
	spr\u2026 spr\u1BFF.ᜆ()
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
		return new spr\u2257(1.0);
	}

	// Token: 0x060034A8 RID: 13480 RVA: 0x002B0510 File Offset: 0x002AF510
	spr\u2026 spr\u1BFF.\u1712()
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
		return new spr\u2257(0.0);
	}

	// Token: 0x060034A9 RID: 13481 RVA: 0x002B055C File Offset: 0x002AF55C
	spr\u2026 spr\u1BFF.ᜏ()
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
		return new spr\u2257(0.0);
	}

	// Token: 0x060034AA RID: 13482 RVA: 0x002B05A8 File Offset: 0x002AF5A8
	private TextAlignment ᜀ(EmfPlusStringAlignment A_0)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch (A_0)
				{
				case EmfPlusStringAlignment.Near:
					return TextAlignment.Left;
				case EmfPlusStringAlignment.Center:
					return TextAlignment.Center;
				case EmfPlusStringAlignment.Far:
					return TextAlignment.Right;
				default:
					num = 3;
					continue;
				}
				break;
			case 1:
				return TextAlignment.Left;
			case 2:
				return TextAlignment.Left;
			case 3:
				num = 1;
				continue;
			case 4:
				if (true)
				{
				}
				break;
			}
			if (this.ᜃ)
			{
				num = 2;
			}
			else
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return TextAlignment.Center;
				default:
					if (false)
					{
					}
					num = 0;
					break;
				}
			}
		}
		return TextAlignment.Left;
	}

	// Token: 0x060034AB RID: 13483 RVA: 0x002B0658 File Offset: 0x002AF658
	spr\u2031 sprᢲ.ᜂ()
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
		return this;
	}

	// Token: 0x060034AC RID: 13484 RVA: 0x002B0694 File Offset: 0x002AF694
	string spr\u2444.ᜅ()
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
		return this.ᜄ;
	}

	// Token: 0x060034AD RID: 13485 RVA: 0x002B06D8 File Offset: 0x002AF6D8
	spr\u2321 spr\u2031.ᜍ()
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
		return this.ᜅ;
	}

	// Token: 0x060034AE RID: 13486 RVA: 0x002B071C File Offset: 0x002AF71C
	spr\u2262 spr\u2031.ᜈ()
	{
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
			if (this.ᜀ is spr\u253E)
			{
				return ((spr\u253E)this.ᜀ).ᜀ();
			}
			break;
		}
		return spr\u2262.ᜋ;
	}

	// Token: 0x060034AF RID: 13487 RVA: 0x002B077C File Offset: 0x002AF77C
	spr\u2262 spr\u2031.\u1713()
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
		return spr\u2262.ទ;
	}

	// Token: 0x060034B0 RID: 13488 RVA: 0x002B07BC File Offset: 0x002AF7BC
	sprᝊ spr\u2031.ᜀ()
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

	// Token: 0x040028B8 RID: 10424
	private readonly sprᤕ ᜀ;

	// Token: 0x040028B9 RID: 10425
	private readonly sprᝊ ᜁ;

	// Token: 0x040028BA RID: 10426
	private readonly spr\u2382 ᜂ;

	// Token: 0x040028BB RID: 10427
	private readonly bool ᜃ;

	// Token: 0x040028BC RID: 10428
	private readonly string ᜄ;

	// Token: 0x040028BD RID: 10429
	private readonly spr\u2334 ᜅ;
}
