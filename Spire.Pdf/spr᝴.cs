using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Themes;

// Token: 0x0200056D RID: 1389
internal class spr\u1774
{
	// Token: 0x06002603 RID: 9731 RVA: 0x001D28E4 File Offset: 0x001D18E4
	internal spr\u1774(sprᝨ A_0)
	{
		this.ᜁ = spr\u1774.ᜀ(A_0.ᜈ().ᜆ(), A_0);
		this.ᜂ = new sprᢒ();
		this.ᜂ.ᜀ(this.ᜁ);
		this.ᜂ.ᜁ(new spr\u2582((int)((double)this.ᜁ.ᜄ().ᜃ() * 1.2)));
		this.ᜂ.ᜅ(true);
	}

	// Token: 0x06002604 RID: 9732 RVA: 0x001D2964 File Offset: 0x001D1964
	internal bool ᜂ()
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
		return this.ᜀ().ᜄ().ᜃ() == 1000;
	}

	// Token: 0x06002605 RID: 9733 RVA: 0x001D29B8 File Offset: 0x001D19B8
	internal sprᢒ ᜀ()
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

	// Token: 0x06002606 RID: 9734 RVA: 0x001D29FC File Offset: 0x001D19FC
	internal sprᢒ ᜁ()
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
		return this.ᜂ;
	}

	// Token: 0x06002607 RID: 9735 RVA: 0x001D2A40 File Offset: 0x001D1A40
	private static sprᢒ ᜀ(sprᣙ A_0, sprᝨ A_1)
	{
		int num = 19;
		sprᢒ sprᢒ;
		for (;;)
		{
			sprᢒ = new sprᢒ();
			sprᢒ.ᜁ(new spr\u2582(1000));
			sprᢒ.ᜀ(new spr᥈());
			sprᢒ.ᜃ().ᜁ(A_1.ᜅ().ᜂ().ᜀ(ThemeFont.MinorAscii));
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00A0;
				case 1:
					goto IL_0130;
				case 2:
					num2 = 0;
					continue;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						goto IL_00B4;
					}
					break;
				case 4:
					if (A_0 == null)
					{
						num2 = 2;
						continue;
					}
					num2 = 1;
					continue;
				case 5:
					if (!spr\u1CC6.ᜋ(sprᢒ.ᜃ().ᜀ()))
					{
						num2 = 6;
						continue;
					}
					goto IL_00B4;
				case 6:
					sprᢒ.ᜃ().ᜁ(PdfNamedAction.b("튐\uf292璉ﺖﮘ\ue99a\uf49c", num));
					num2 = 3;
					continue;
				}
				break;
				IL_00B4:
				sprᢒ.ᜀ(spr\u1774.ᜀ(A_1));
				num2 = 4;
			}
		}
		IL_00A0:
		sprᢒ sprᢒ2 = new sprᢒ();
		goto IL_0138;
		IL_0130:
		sprᢒ2 = A_0.ᜁ();
		IL_0138:
		sprᢒ sprᢒ3 = sprᢒ2;
		sprᢒ3.ᜀ(sprᢒ);
		return sprᢒ3;
	}

	// Token: 0x06002608 RID: 9736 RVA: 0x001D2B90 File Offset: 0x001D1B90
	private static spr\u2473 ᜀ(sprᝨ A_0)
	{
		spr\u230E spr_u230E;
		for (;;)
		{
			spr_u230E = A_0.ᜃ().ᜁ().ᜅ(0);
			sprᲥ sprᲥ = A_0.ᜃ().ᜁ().ᜀ(0);
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (sprᲥ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0095;
				case 1:
					spr_u230E.ᜀ().Add(sprᲥ);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0089;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 2:
					goto IL_0089;
				}
				break;
			}
		}
		IL_0089:
		IL_0095:
		return new spr\u23B6(spr_u230E);
	}

	// Token: 0x04001F0E RID: 7950
	private const int ᜀ = 1000;

	// Token: 0x04001F0F RID: 7951
	private readonly sprᢒ ᜁ;

	// Token: 0x04001F10 RID: 7952
	private readonly sprᢒ ᜂ;
}
