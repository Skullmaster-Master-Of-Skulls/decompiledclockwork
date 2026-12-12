using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

// Token: 0x02000B5B RID: 2907
internal class sprᲘ : spr\u1C3E
{
	// Token: 0x06005B68 RID: 23400 RVA: 0x0049158C File Offset: 0x0049058C
	public sprᲘ(PdfCjkFontFamily A_0, PdfFontStyle A_1, sprᦂ A_2)
	{
		int num = 15;
		base..ctor();
		base.ᜀ(PdfNamedAction.b("\ud98c\uf68e\ue190\uf692", num), new spr\u2017(PdfNamedAction.b("쮌\ue08eﾐ\ue792", num)));
		base.ᜀ(PdfNamedAction.b("\ude8c搜\uf390\ue792\uec94\ue796ﲘ", num), new spr\u2017(PdfNamedAction.b("캌욎햐햒杖練\ued98쾚\ue49c\uef9e쒠醢", num)));
		base.ᜀ(PdfNamedAction.b("쾌\uee8e\ue290\uf692펔\uf896\uf798\uef9a", num), new spr\u2017(A_2.ᜄ));
		base.ᜀ(PdfNamedAction.b("즌\ud88e", num), new spr\u22BC((A_2.ᜁ() as spr\u1AEF).ᜂ()));
		base.ᜀ(PdfNamedAction.b("\uda8c", num), A_2.ᜁ().ᜀ());
		base.ᜀ(PdfNamedAction.b("쮌\ue08eﾐ\ue792톔\uf296\uea98\uf89a\uef9c\uf69e토힢쪤햦", num), spr\u1A7A.ᜀ(A_0, A_1, A_2));
		base.ᜀ(PdfNamedAction.b("캌욎햐삒\uec94\ue496\ued98ﺚ\uf09c횞쾠얢쪤", num), this.ᜀ(A_0));
	}

	// Token: 0x06005B69 RID: 23401 RVA: 0x00491694 File Offset: 0x00490694
	private spr\u1C3E ᜀ(PdfCjkFontFamily A_0)
	{
		int num = 19;
		spr\u1C3E spr_u1C3E;
		for (;;)
		{
			spr_u1C3E = new spr\u1C3E();
			spr_u1C3E.ᜀ(PdfNamedAction.b("쎐\uf692\uf294ﺖ\uea98\uef9a\uef9c\ue69e", num), new sprᡧ(PdfNamedAction.b("킐\uf792杖\uf596ﲘ", num)));
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch (A_0)
					{
					case PdfCjkFontFamily.HeiseiKakuGothicW5:
					case PdfCjkFontFamily.HeiseiMinchoW3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0171;
						default:
							if (false)
							{
							}
							spr_u1C3E.ᜀ(PdfNamedAction.b("\ude90\ue192\uf194\uf296\ueb98\uf29a\uf39c\uf89e", num), new sprᡧ(PdfNamedAction.b("\udb90\uf292\ue594\uf696\uf798ꪚ", num)));
							spr_u1C3E.ᜀ(PdfNamedAction.b("슐\ue692\ue594\ue796\uf598ﺚ\uf09c爵쾠힢", num), new spr\u22BC(2));
							num2 = 4;
							continue;
						}
						break;
					case PdfCjkFontFamily.HanyangSystemsGothicMedium:
					case PdfCjkFontFamily.HanyangSystemsShinMyeongJoMedium:
						spr_u1C3E.ᜀ(PdfNamedAction.b("\ude90\ue192\uf194\uf296\ueb98\uf29a\uf39c\uf89e", num), new sprᡧ(PdfNamedAction.b("\uda90ﲒ\ue794\uf296\uf898ꪚ", num)));
						spr_u1C3E.ᜀ(PdfNamedAction.b("슐\ue692\ue594\ue796\uf598ﺚ\uf09c爵쾠힢", num), new spr\u22BC(1));
						num2 = 3;
						continue;
					case PdfCjkFontFamily.MonotypeHeiMedium:
					case PdfCjkFontFamily.MonotypeSungLight:
						spr_u1C3E.ᜀ(PdfNamedAction.b("\ude90\ue192\uf194\uf296\ueb98\uf29a\uf39c\uf89e", num), new sprᡧ(PdfNamedAction.b("튐\udd92요Ꚗ", num)));
						spr_u1C3E.ᜀ(PdfNamedAction.b("슐\ue692\ue594\ue796\uf598ﺚ\uf09c爵쾠힢", num), new spr\u22BC(0));
						num2 = 2;
						continue;
					case PdfCjkFontFamily.SinoTypeSongLight:
						spr_u1C3E.ᜀ(PdfNamedAction.b("\ude90\ue192\uf194\uf296\ueb98\uf29a\uf39c\uf89e", num), new sprᡧ(PdfNamedAction.b("횐톒꒔", num)));
						spr_u1C3E.ᜀ(PdfNamedAction.b("슐\ue692\ue594\ue796\uf598ﺚ\uf09c爵쾠힢", num), new spr\u22BC(2));
						num2 = 1;
						continue;
					default:
						num2 = 6;
						continue;
					}
					break;
				case 1:
					goto IL_00F4;
				case 2:
					return spr_u1C3E;
				case 3:
					return spr_u1C3E;
				case 4:
					goto IL_0161;
				case 5:
					goto IL_0171;
				case 6:
					if (true)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			}
		}
		IL_00F4:
		IL_0161:
		return spr_u1C3E;
		IL_0171:
		throw new ArgumentException(PdfNamedAction.b("쒐ﶒ\ue694\ue296\ue998\ueb9a\uf29c\ued9e햠욢솤螦쾨쒪쎬\udbae醰햲풴\udab6킸ힺ쒼薾\ue1c0", num) + A_0.ToString(), PdfNamedAction.b("\uf790ﲒﮔ\ue396\udf98漢\uf09c\uf69e춠\udaa2", num));
	}
}
