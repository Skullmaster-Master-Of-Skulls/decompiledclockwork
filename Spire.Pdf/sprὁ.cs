using System;
using Spire.Pdf.General.Paper.Font.PostScript.Objects;

// Token: 0x02000AA4 RID: 2724
internal class sprὁ : spr\u258B
{
	// Token: 0x06005587 RID: 21895 RVA: 0x0044EC28 File Offset: 0x0044DC28
	public sprὁ()
	{
	}

	// Token: 0x06005588 RID: 21896 RVA: 0x0044EC3C File Offset: 0x0044DC3C
	public sprὁ(sprḑ A_0)
		: base(A_0)
	{
	}

	// Token: 0x06005589 RID: 21897 RVA: 0x0044EC50 File Offset: 0x0044DC50
	protected override void ᜀ(spr\u22BE A_0)
	{
		sprᮚ sprᮚ;
		string text;
		for (;;)
		{
			sprᮚ = (sprᮚ)A_0;
			PSObjectTypeEnum psobjectTypeEnum = sprᮚ.ᜁ();
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch (psobjectTypeEnum)
					{
					case PSObjectTypeEnum.Name:
						goto IL_00A1;
					case PSObjectTypeEnum.Int:
						goto IL_008E;
					case PSObjectTypeEnum.Real:
						goto IL_00C3;
					default:
						if (true)
						{
						}
						num = 3;
						continue;
					}
					break;
				case 1:
					goto IL_00C1;
				case 2:
					if (text == null)
					{
						num = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A1;
					default:
						goto IL_0072;
					}
					break;
				case 3:
					return;
				}
				break;
				IL_00A1:
				text = sprᮚ.ᜃ();
				num = 2;
			}
		}
		return;
		IL_0072:
		if (false)
		{
		}
		base.ᜄ().ᜀ(text);
		return;
		IL_008E:
		this.ᜃ.ᜀ((double)sprᮚ.ᜂ());
		return;
		IL_00C1:
		base.ᜀ(text);
		return;
		IL_00C3:
		this.ᜃ.ᜀ(sprᮚ.ᜀ());
	}

	// Token: 0x0600558A RID: 21898 RVA: 0x0044ED34 File Offset: 0x0044DD34
	protected override spr\u22BE ᜀ(spr\u19DF A_0)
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
		return new sprᮚ(A_0);
	}
}
