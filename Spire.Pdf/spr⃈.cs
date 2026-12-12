using System;
using Spire.Pdf.General.Paper.Font.PostScript.Objects;

// Token: 0x02000875 RID: 2165
internal class spr\u20C8 : spr\u258B
{
	// Token: 0x0600428B RID: 17035 RVA: 0x00358CFC File Offset: 0x00357CFC
	protected override void ᜀ(spr\u22BE A_0)
	{
		spr\u2182 spr_u;
		string text;
		for (;;)
		{
			spr_u = (spr\u2182)A_0;
			PSObjectTypeEnum psobjectTypeEnum = spr_u.ᜁ();
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0050;
				case 1:
					goto IL_00C1;
				case 2:
					switch (psobjectTypeEnum)
					{
					case PSObjectTypeEnum.Name:
						text = spr_u.ᜃ();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num = 3;
							continue;
						}
						break;
					case PSObjectTypeEnum.Int:
						goto IL_0072;
					case PSObjectTypeEnum.Real:
						goto IL_00C3;
					default:
						if (true)
						{
						}
						num = 0;
						continue;
					}
					break;
				case 3:
					if (text == null)
					{
						num = 1;
						continue;
					}
					goto IL_0052;
				}
				break;
			}
		}
		IL_0050:
		return;
		IL_0052:
		base.ᜄ().ᜀ(text);
		return;
		IL_0072:
		this.ᜃ.ᜀ((double)spr_u.ᜂ());
		return;
		IL_00C1:
		base.ᜀ(text);
		return;
		IL_00C3:
		this.ᜃ.ᜀ(spr_u.ᜀ());
	}

	// Token: 0x0600428C RID: 17036 RVA: 0x00358DE0 File Offset: 0x00357DE0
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
		return new spr\u2182(A_0);
	}
}
