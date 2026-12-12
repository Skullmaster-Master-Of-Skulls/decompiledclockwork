using System;
using Spire.Pdf.General.Paper.Font.PostScript.Objects;

// Token: 0x02000A48 RID: 2632
internal class spr\u25E0 : spr\u258B
{
	// Token: 0x06005131 RID: 20785 RVA: 0x004181C4 File Offset: 0x004171C4
	protected override void ᜀ(spr\u22BE A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u19DD spr_u19DD = (spr\u19DD)A_0;
				spr\u1DB5 spr_u1DB = base.ᜄ() as spr\u1DB5;
				int num = spr_u19DD.ᜆ();
				int num2 = 12;
				for (;;)
				{
					int num4;
					PSObjectTypeEnum psobjectTypeEnum;
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						goto IL_0192;
					case 1:
						goto IL_0192;
					case 2:
						goto IL_01B8;
					case 3:
						goto IL_013E;
					case 4:
					{
						string text;
						base.ᜀ(text);
						num2 = 11;
						continue;
					}
					case 5:
						if (spr_u1DB != null)
						{
							num2 = 2;
							continue;
						}
						return;
					case 6:
					{
						int num3;
						if (num3 >= num4)
						{
							num2 = 15;
							continue;
						}
						spr_u1DB.ᜀ().WriteByte(spr_u19DD.ᜈ().ᜀ(num3));
						num3++;
						num2 = 10;
						continue;
					}
					case 7:
						goto IL_01BD;
					case 8:
						if (!spr_u1DB.ᜂ())
						{
							num2 = 19;
							continue;
						}
						return;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01B8;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 10:
						goto IL_01BD;
					case 11:
						goto IL_0192;
					case 12:
						if (spr_u1DB != null)
						{
							num2 = 18;
							continue;
						}
						goto IL_013E;
					case 13:
						switch (psobjectTypeEnum)
						{
						case PSObjectTypeEnum.Name:
						{
							string text = spr_u19DD.ᜃ();
							num2 = 16;
							continue;
						}
						case PSObjectTypeEnum.Int:
							this.ᜃ.ᜀ((double)spr_u19DD.ᜂ());
							num2 = 17;
							continue;
						case PSObjectTypeEnum.Real:
							this.ᜃ.ᜀ(spr_u19DD.ᜀ());
							num2 = 14;
							continue;
						default:
							num2 = 9;
							continue;
						}
						break;
					case 14:
						goto IL_0192;
					case 15:
						return;
					case 16:
					{
						string text;
						if (text == null)
						{
							num2 = 4;
							continue;
						}
						base.ᜄ().ᜀ(text);
						num2 = 1;
						continue;
					}
					case 17:
						goto IL_0192;
					case 18:
						spr_u1DB.ᜀ(false);
						num2 = 3;
						continue;
					case 19:
					{
						int num3 = num;
						num2 = 7;
						continue;
					}
					}
					break;
					IL_013E:
					psobjectTypeEnum = spr_u19DD.ᜁ();
					num2 = 13;
					continue;
					IL_0192:
					num4 = spr_u19DD.ᜆ();
					num2 = 5;
					continue;
					IL_01B8:
					num2 = 8;
					continue;
					IL_01BD:
					num2 = 6;
				}
			}
			return;
		}
	}

	// Token: 0x06005132 RID: 20786 RVA: 0x00418458 File Offset: 0x00417458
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
		return new spr\u19DD(A_0);
	}
}
