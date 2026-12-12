using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font
{
	// Token: 0x02000E36 RID: 3638
	public class FontSupport
	{
		// Token: 0x06006BF9 RID: 27641 RVA: 0x00577094 File Offset: 0x00576094
		public static string GetName(int i)
		{
			int num = 3;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (i < FontSupport.macExtras.Length)
					{
						num2 = 2;
						continue;
					}
					goto IL_0098;
				case 2:
					goto IL_008E;
				case 3:
					goto IL_0043;
				}
				if (i < FontSupport.stdNames.Length)
				{
					if (true)
					{
					}
					num2 = 3;
				}
				else
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008E;
					default:
						if (false)
						{
						}
						i -= FontSupport.stdNames.Length;
						num2 = 0;
						break;
					}
				}
			}
			IL_0043:
			return FontSupport.stdNames[i];
			IL_008E:
			return FontSupport.macExtras[i];
			IL_0098:
			return PdfNamedAction.b("꾀\ued82\uea84\uf386\ued88\uee8a\ueb8c", num);
		}

		// Token: 0x06006BFA RID: 27642 RVA: 0x00577154 File Offset: 0x00576154
		public static int FindName(string name, string[] table)
		{
			int num;
			for (;;)
			{
				num = 0;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return num;
					case 1:
						if (num >= table.Length)
						{
							num2 = 5;
							continue;
						}
						num2 = 4;
						continue;
					case 2:
						goto IL_006B;
					case 3:
						goto IL_006B;
					case 4:
						if (name.Equals(table[num]))
						{
							num2 = 0;
							continue;
						}
						num++;
						if (true)
						{
						}
						num2 = 2;
						continue;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006B;
						default:
							goto IL_0099;
						}
						break;
					}
					break;
					IL_006B:
					num2 = 1;
				}
			}
			return num;
			IL_0099:
			if (false)
			{
			}
			return -1;
		}

		// Token: 0x06006BFB RID: 27643 RVA: 0x00577204 File Offset: 0x00576204
		public static int FindName(string name, int[] table)
		{
			int num;
			for (;;)
			{
				num = 0;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return num;
					case 1:
						goto IL_0068;
					case 2:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0068;
						default:
							goto IL_009E;
						}
						break;
					case 3:
						if (num >= table.Length)
						{
							num2 = 2;
							continue;
						}
						num2 = 4;
						continue;
					case 4:
						if (name.Equals(FontSupport.GetName(table[num])))
						{
							num2 = 0;
							continue;
						}
						num++;
						num2 = 1;
						continue;
					case 5:
						goto IL_0068;
					}
					break;
					IL_0068:
					num2 = 3;
				}
			}
			return num;
			IL_009E:
			if (false)
			{
			}
			return -1;
		}

		// Token: 0x06006BFC RID: 27644 RVA: 0x005772B8 File Offset: 0x005762B8
		public static int GetStrIndex(string name)
		{
			int num;
			for (;;)
			{
				num = 0;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return num;
					case 1:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0067;
						default:
							goto IL_00A1;
						}
						break;
					case 2:
						if (num >= FontSupport.stdNames.Length)
						{
							num2 = 1;
							continue;
						}
						num2 = 5;
						continue;
					case 3:
						goto IL_0067;
					case 4:
						goto IL_0067;
					case 5:
						if (name.Equals(FontSupport.stdNames[num]))
						{
							num2 = 0;
							continue;
						}
						num++;
						num2 = 4;
						continue;
					}
					break;
					IL_0067:
					num2 = 2;
				}
			}
			return num;
			IL_00A1:
			if (false)
			{
			}
			return -1;
		}

		// Token: 0x06006BFE RID: 27646 RVA: 0x00577384 File Offset: 0x00576384
		// Note: this type is marked as 'beforefieldinit'.
		static FontSupport()
		{
			int num = 4;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			FontSupport.stdNames = new string[]
			{
				PdfNamedAction.b("겁\uea83\ue985ﲇ\uee89\ue98b\ue88d", num),
				PdfNamedAction.b("\uf181\uf483\ue785\ueb87\uef89", num),
				PdfNamedAction.b("\ue781ﲃ\ue585\ue487\ueb89\ue18b", num),
				PdfNamedAction.b("\uf381\uf183\ue985ﲇ\uef89\ue88b\uec8dﲏ", num),
				PdfNamedAction.b("\uec81\uf183\ueb85\uea87\uef89ﺋﶍ憐\uf591望", num),
				PdfNamedAction.b("\ue681\ueb83\uea85\ue487\ueb89ﺋ", num),
				PdfNamedAction.b("\uf281\ue183\uf485\ueb87\uef89\ue28b揄", num),
				PdfNamedAction.b("\ue381\ue983\uf685\ued87\uf889ﾋ\uef8dﺏ\uf691", num),
				PdfNamedAction.b("\uf381\uf183\ue985ﲇ\uef89ﺋ\ue78d\uf78f晴\ue093", num),
				PdfNamedAction.b("\uf281\ue583\uf485\ued87\ue489\ue08b\ueb8d\uf68f\ue691", num),
				PdfNamedAction.b("\uf281\ue583\uf485\ued87\ue489ﺋ\ue78d\uf78f晴\ue093", num),
				PdfNamedAction.b("\ue381\uf783\uf285\ued87\uf889\ue58bﶍﮏ", num),
				PdfNamedAction.b("\uf281\ue883\uf385ﮇ", num),
				PdfNamedAction.b("\ue181\ueb83\ueb85\ue587\ueb89", num),
				PdfNamedAction.b("\uea81ﶃ\uf685\ue087\uef89\ue28b", num),
				PdfNamedAction.b("\uf281\ue183\uf485\ue187\ue589\ue88b", num),
				PdfNamedAction.b("\uf181\ue883\ue785ﮇ\ue289", num),
				PdfNamedAction.b("\uf881\ue183\uf485\ue787", num),
				PdfNamedAction.b("\ued81\uea83\ue385", num),
				PdfNamedAction.b("\uf681\uf383\ue985", num),
				PdfNamedAction.b("\uf681\uec83\uf485\ued87\uef89", num),
				PdfNamedAction.b("\ue481\ueb83\uf385慎", num),
				PdfNamedAction.b("\ue481\ued83\uf085\ued87", num),
				PdfNamedAction.b("\uf181\ued83ﺅ", num),
				PdfNamedAction.b("\uf181\ue183\uf085\ued87\ue489", num),
				PdfNamedAction.b("\ue781\ued83\ue185\ue087ﺉ", num),
				PdfNamedAction.b("\uec81\ued83\ue885\ued87", num),
				PdfNamedAction.b("\ue181\ueb83\uea85\ue787\ue489", num),
				PdfNamedAction.b("\uf181\ue183\ueb85\ue187\ue989\ue38b\ue28dﾏﲑ", num),
				PdfNamedAction.b("\uee81\ue183\uf585ﮇ", num),
				PdfNamedAction.b("\ue781\uf583\uf385\ue987\ue689", num),
				PdfNamedAction.b("\ue581\uf683\ue385\ue987ﺉ\ue98bﲍ", num),
				PdfNamedAction.b("\uf381\uf183\ue385ﮇﺉ\ue58b\ue18dﺏ", num),
				PdfNamedAction.b("\ue381\uf083", num),
				PdfNamedAction.b("쎁", num),
				PdfNamedAction.b("삁", num),
				PdfNamedAction.b("솁", num),
				PdfNamedAction.b("욁", num),
				PdfNamedAction.b("잁", num),
				PdfNamedAction.b("쒁", num),
				PdfNamedAction.b("얁", num),
				PdfNamedAction.b("쪁", num),
				PdfNamedAction.b("쮁", num),
				PdfNamedAction.b("좁", num),
				PdfNamedAction.b("즁", num),
				PdfNamedAction.b("캁", num),
				PdfNamedAction.b("쾁", num),
				PdfNamedAction.b("첁", num),
				PdfNamedAction.b("춁", num),
				PdfNamedAction.b("튁", num),
				PdfNamedAction.b("펁", num),
				PdfNamedAction.b("킁", num),
				PdfNamedAction.b("톁", num),
				PdfNamedAction.b("횁", num),
				PdfNamedAction.b("힁", num),
				PdfNamedAction.b("풁", num),
				PdfNamedAction.b("햁", num),
				PdfNamedAction.b("\uda81", num),
				PdfNamedAction.b("\udb81", num),
				PdfNamedAction.b("\ud881", num),
				PdfNamedAction.b("\ue081\uf683\ue785\ueb87\ue189\ue98b揄ﲏ\uf791\uf293\ue295", num),
				PdfNamedAction.b("\ue081\ue583\ue585\ue387黎\ue08b\uef8d\ue38f晴", num),
				PdfNamedAction.b("\ue081\uf683\ue785\ueb87\ue189\ue98b揄\ue28fﮑ\uf393ﺕ\uec97", num),
				PdfNamedAction.b("\ue381\uf783\ue585\ue187\ue389\uef8b\ue78d\ue28f\uf191\ue193ﮕ", num),
				PdfNamedAction.b("\uf781\uea83\ue285\ued87\uf889ﾋ\ued8dﾏ\ue091\uf193", num),
				PdfNamedAction.b("\uf381\uf183\ue985ﲇ\uef89\ue08b\ueb8d\uf68f\ue691", num),
				PdfNamedAction.b("\ue381", num),
				PdfNamedAction.b("\ue081", num),
				PdfNamedAction.b("\ue181", num),
				PdfNamedAction.b("\ue681", num),
				PdfNamedAction.b("\ue781", num),
				PdfNamedAction.b("\ue481", num),
				PdfNamedAction.b("\ue581", num),
				PdfNamedAction.b("\uea81", num),
				PdfNamedAction.b("\ueb81", num),
				PdfNamedAction.b("\ue881", num),
				PdfNamedAction.b("\ue981", num),
				PdfNamedAction.b("\uee81", num),
				PdfNamedAction.b("\uef81", num),
				PdfNamedAction.b("\uec81", num),
				PdfNamedAction.b("\ued81", num),
				PdfNamedAction.b("\uf281", num),
				PdfNamedAction.b("\uf381", num),
				PdfNamedAction.b("\uf081", num),
				PdfNamedAction.b("\uf181", num),
				PdfNamedAction.b("\uf681", num),
				PdfNamedAction.b("\uf781", num),
				PdfNamedAction.b("\uf481", num),
				PdfNamedAction.b("\uf581", num),
				PdfNamedAction.b("嬨", num),
				PdfNamedAction.b("ﮁ", num),
				PdfNamedAction.b("\uf881", num),
				PdfNamedAction.b("\ue081\uf683\ue785\ueb87\uef89\ue08b\ueb8d\uf68f\ue691", num),
				PdfNamedAction.b("\ue081\ue583\uf485", num),
				PdfNamedAction.b("\ue081\uf683\ue785\ueb87\uef89ﺋ\ue78d\uf78f晴\ue093", num),
				PdfNamedAction.b("\ue381\uf783\ue585\ue187\ue389\uf88b\ue78dﲏ\uf691\uf193", num),
				PdfNamedAction.b("\ue781ﲃ\ue585\ue487\ueb89\ue18b\uea8dﾏ\ue591望", num),
				PdfNamedAction.b("\ue181\ue183\ue885ﲇ", num),
				PdfNamedAction.b("\uf181\uf083\ue385慎\ue689\ue58b\ue08d\uf78f", num),
				PdfNamedAction.b("\ue481\uf683\ue785\ueb87ﺉ\ue58b\ue18dﺏ", num),
				PdfNamedAction.b("ﮁ\ue183\ue885", num),
				PdfNamedAction.b("\ue481\ue883\ue985慎\ue389\ue28b", num),
				PdfNamedAction.b("\uf181\ue183\ue585ﲇ\ue389\ue38b\ue08d", num),
				PdfNamedAction.b("\ue181\uf183\uf485慎\uef89\ue28b\ued8d\ue98f", num),
				PdfNamedAction.b("\uf381\uf183\ue985ﲇ\uef89ﾋ\ue78dﺏ\uf591\uf893\uf395", num),
				PdfNamedAction.b("\uf381\uf183\ue985ﲇ\uef89\ue88b\uec8dﲏﺑ\uf193\uf095\uec97", num),
				PdfNamedAction.b("\ue581\uf183\uef85\ue487\ue689\ue98b\ue38dﾏ\ue691\uf893\uf395ﺗ\uee99", num),
				PdfNamedAction.b("\ue581\uf183\uef85\ue487黎\ue58b\ue08d\uf78fﺑ\uf893\uf395ﺗ\uee99", num),
				PdfNamedAction.b("\ue581\uf183\uef85\ue487黎\ue58b\ue08d\uf78fﺑ\ue693ﾕﾗ\uf299\ue89b", num),
				PdfNamedAction.b("\ue481\ued83", num),
				PdfNamedAction.b("\ue481\ue883", num),
				PdfNamedAction.b("\ue781\uea83\ue285\ue987黎\ue48b", num),
				PdfNamedAction.b("\ue681\ue583\ue185\uef87\uef89ﺋ", num),
				PdfNamedAction.b("\ue681\ue583\ue185\uef87\uef89ﺋ\uea8d\uf28fﺑ", num),
				PdfNamedAction.b("\uf281\ue183\uf485\ue187\ue589\ue88b\ued8d\uf58fﲑ\ue093\uf395\uea97ﾙ\uf89b", num),
				PdfNamedAction.b("\uf281\ue583\uf485\ue987\ued89ﺋ\uef8d\ue08f晴", num),
				PdfNamedAction.b("\ue081\uf183\uea85\ue487\uef89\uf88b", num),
				PdfNamedAction.b("\uf381\uf183\ue985ﲇ\uef89ﾋ\ue78dﺏ\uf591\uf893\uf495聯\ue999鍊", num),
				PdfNamedAction.b("\uf381\uf183\ue985ﲇ\uef89\ue88b\uec8dﲏ\uf091\uf593\ue595ﶗ", num),
				PdfNamedAction.b("\uf381\uf183\ue985ﲇ\uef89\ue88b\uec8dﲏ\ue091ﶓ\uf195\uf097\uee99", num),
				PdfNamedAction.b("\ue581\uf183\uef85\ue487\ue689\ue98b\ue38dﾏ\ue691\ue693ﾕﾗ\uf299\ue89b", num),
				PdfNamedAction.b("\ue781\ue883\uea85\ue187憎ﾋ\ue78d\ue38f", num),
				PdfNamedAction.b("\uf281\ue183\uf485ﲇ\ue289\ue38bﮍ\ue38f\uf391望\uf295", num),
				PdfNamedAction.b("\uf381\uf183\ue385ﮇﺉ\ue58b\ue18dﺏ\uf691ﮓ\ue195\uf697", num),
				PdfNamedAction.b("\ue581\uf683\ue785ﺇ\uef89", num),
				PdfNamedAction.b("\ue381\ue783\uf385ﲇ\uef89", num),
				PdfNamedAction.b("\ue181\ued83\uf485\ueb87ﾉ\ue18b\ue88dﲏ\uf791\uec93", num),
				PdfNamedAction.b("\uf681\ued83\uea85\uec87\uef89", num),
				PdfNamedAction.b("\uef81\ue583\ue585慎\ue589\ue28b", num),
				PdfNamedAction.b("\ue081\uf683\ue385ﺇ\uef89", num),
				PdfNamedAction.b("\ue681\ueb83\uf285\ue987\ue989\uef8b\ueb8dﺏ\ue691", num),
				PdfNamedAction.b("\ue681\ued83\ue385慎\uef89ﾋ\ue78d\ue38f", num),
				PdfNamedAction.b("\uf081\ued83\ue885\uef87", num),
				PdfNamedAction.b("\ue181\ue183\ue285\ue187\ue689\ue08b\uef8d", num),
				PdfNamedAction.b("\uea81\uf183\ue885\uef87\ueb89ﺋﮍﶏﺑ\uf593\ue395\uec97", num),
				PdfNamedAction.b("\ued81\ue383\ue985\ue687\uef89\ue78b", num),
				PdfNamedAction.b("\ue181\ue583\uf485\ue787\ue489", num),
				PdfNamedAction.b("\ue781\ue983\ue285\ue987黎\ue48b", num),
				PdfNamedAction.b("쎁솃", num),
				PdfNamedAction.b("\ued81\uf683\ue285\uee87\uef89\ue18b\ue78dﺏﮑ望\uf395", num),
				PdfNamedAction.b("캁\uf783\uea85\ue987黎\ue48b", num),
				PdfNamedAction.b("춁\uf783\uea85\ue987黎\ue48b", num),
				PdfNamedAction.b("춁솃", num),
				PdfNamedAction.b("\ued81\uf683\ue285\ue587\ueb89ﾋ\ued8d\ue58fﺑﶓ\uf895ﶗ", num),
				PdfNamedAction.b("\ue381\ue183", num),
				PdfNamedAction.b("\ue681\ueb83\uf285\ue487\uef89ﾋﶍ憐", num),
				PdfNamedAction.b("\uee81\uf783\uea85\ue987黎\ue48b", num),
				PdfNamedAction.b("\ued81\uf783\uea85\ue987黎\ue48b", num),
				PdfNamedAction.b("\ued81\ue183", num),
				PdfNamedAction.b("\ue581\ue183\uf485\ue587\ueb89\ue28b\uea8d\uf28fﺑ\ue793", num),
				PdfNamedAction.b("\ued81\uea83\ue385ﮇﾉﲋ\ueb8d\ue28fﮑﮓ\ue495", num),
				PdfNamedAction.b("\uee81\ueb83\ue185\ue187\ue989\ued8b\ue28dﺏ\ufd91\ue093", num),
				PdfNamedAction.b("\uef81\uf183", num),
				PdfNamedAction.b("\uf681\uf683\ue785\uec87\uef89\ue18b\uef8d\ue28f撚", num),
				PdfNamedAction.b("잁\uf083\uee85", num),
				PdfNamedAction.b("\ued81\uea83\ue385\ue087\ueb89\ue08b\ue88d", num),
				PdfNamedAction.b("\uf281\ue883\uf385ﮇ\ue789\ue58b\ue08d\ue58f\ue191", num),
				PdfNamedAction.b("횁\uec83\ue985慎\ue489", num),
				PdfNamedAction.b("\ued81\uea83\ue385驪ﾉ\ued8bﲍ\ue48f\uf791\ue693", num),
				PdfNamedAction.b("\ue681\ued83\uf085\ue187\uee89\ue98b", num),
				PdfNamedAction.b("\ue081\uf683\ue985\ue387\uef89\ue28b\uec8d\uf18f\ue091", num),
				PdfNamedAction.b("\ue681\ue183\ue185慎\uef89\ue98b", num),
				PdfNamedAction.b("\uf681\uec83\ue985慎\ue489", num),
				PdfNamedAction.b("\uf681\uec83\uf485\ued87\uef89ﶋﮍ\uf18f\ue091\ue093\uf395\uea97\ue999", num),
				PdfNamedAction.b("\uf681\uf383\ue985ﮇﾉﲋ\ueb8d\ue28fﮑﮓ\ue495", num),
				PdfNamedAction.b("\uf081\ue183\ue185\ue187黎\uf88b\ueb8d\ue28f\uf791\uf093", num),
				PdfNamedAction.b("\uef81\ued83\ue885ﶇ黎", num),
				PdfNamedAction.b("\ue781\uf083\uee85", num),
				PdfNamedAction.b("\uef81\uf183\uea85ﲇ\ue389ﲋ\ue28d\ue98f", num),
				PdfNamedAction.b("\uf681\uec83\uf485\ued87\uef89ﾋﮍ\ue08f\uf791\ue693ﾕ\uf797\ue899", num),
				PdfNamedAction.b("\ue181\ueb83\uf685\uf187\uf889\ue58b\ue98d\uf88f\ue691", num),
				PdfNamedAction.b("쎁\ue583\ue585ﶇﺉ\ue98b", num),
				PdfNamedAction.b("쎁\ue783\uef85慎\ue989曆\ue38d\uf68fﺑ\uf193\uee95", num),
				PdfNamedAction.b("쎁\ue083\uef85\ued87\uf889\ue98bﶍ憐\ue191", num),
				PdfNamedAction.b("쎁\ue383\uf485\ue987ﲉ\ue98b", num),
				PdfNamedAction.b("쎁\uf683\uef85\ue687\ued89", num),
				PdfNamedAction.b("쎁\uf083\uef85\ue487\uee89\ue98b", num),
				PdfNamedAction.b("솁\ue783\ue385\uec87\ue389\ue08b\ue28d\uf18f", num),
				PdfNamedAction.b("잁\ue583\ue585ﶇﺉ\ue98b", num),
				PdfNamedAction.b("잁\ue783\uef85慎\ue989曆\ue38d\uf68fﺑ\uf193\uee95", num),
				PdfNamedAction.b("잁\ue083\uef85\ued87\uf889\ue98bﶍ憐\ue191", num),
				PdfNamedAction.b("잁\ue383\uf485\ue987ﲉ\ue98b", num),
				PdfNamedAction.b("쮁\ue583\ue585ﶇﺉ\ue98b", num),
				PdfNamedAction.b("쮁\ue783\uef85慎\ue989曆\ue38d\uf68fﺑ\uf193\uee95", num),
				PdfNamedAction.b("쮁\ue083\uef85\ued87\uf889\ue98bﶍ憐\ue191", num),
				PdfNamedAction.b("쮁\ue383\uf485\ue987ﲉ\ue98b", num),
				PdfNamedAction.b("첁\uf083\uef85\ue487\uee89\ue98b", num),
				PdfNamedAction.b("춁\ue583\ue585ﶇﺉ\ue98b", num),
				PdfNamedAction.b("춁\ue783\uef85慎\ue989曆\ue38d\uf68fﺑ\uf193\uee95", num),
				PdfNamedAction.b("춁\ue083\uef85\ued87\uf889\ue98bﶍ憐\ue191", num),
				PdfNamedAction.b("춁\ue383\uf485\ue987ﲉ\ue98b", num),
				PdfNamedAction.b("춁\uf083\uef85\ue487\uee89\ue98b", num),
				PdfNamedAction.b("톁\ue783\ue785慎\ue589\ue28b", num),
				PdfNamedAction.b("힁\ue583\ue585ﶇﺉ\ue98b", num),
				PdfNamedAction.b("힁\ue783\uef85慎\ue989曆\ue38d\uf68fﺑ\uf193\uee95", num),
				PdfNamedAction.b("힁\ue083\uef85\ued87\uf889\ue98bﶍ憐\ue191", num),
				PdfNamedAction.b("힁\ue383\uf485\ue987ﲉ\ue98b", num),
				PdfNamedAction.b("\udb81\ue583\ue585ﶇﺉ\ue98b", num),
				PdfNamedAction.b("\udb81\ue083\uef85\ued87\uf889\ue98bﶍ憐\ue191", num),
				PdfNamedAction.b("\ud881\ue783\ue785慎\ue589\ue28b", num),
				PdfNamedAction.b("\ue381\ue583\ue585ﶇﺉ\ue98b", num),
				PdfNamedAction.b("\ue381\ue783\uef85慎\ue989曆\ue38d\uf68fﺑ\uf193\uee95", num),
				PdfNamedAction.b("\ue381\ue083\uef85\ued87\uf889\ue98bﶍ憐\ue191", num),
				PdfNamedAction.b("\ue381\ue383\uf485\ue987ﲉ\ue98b", num),
				PdfNamedAction.b("\ue381\uf683\uef85\ue687\ued89", num),
				PdfNamedAction.b("\ue381\uf083\uef85\ue487\uee89\ue98b", num),
				PdfNamedAction.b("\ue181\ue783\ue385\uec87\ue389\ue08b\ue28d\uf18f", num),
				PdfNamedAction.b("\ue781\ue583\ue585ﶇﺉ\ue98b", num),
				PdfNamedAction.b("\ue781\ue783\uef85慎\ue989曆\ue38d\uf68fﺑ\uf193\uee95", num),
				PdfNamedAction.b("\ue781\ue083\uef85\ued87\uf889\ue98bﶍ憐\ue191", num),
				PdfNamedAction.b("\ue781\ue383\uf485\ue987ﲉ\ue98b", num),
				PdfNamedAction.b("\ueb81\ue583\ue585ﶇﺉ\ue98b", num),
				PdfNamedAction.b("\ueb81\ue783\uef85慎\ue989曆\ue38d\uf68fﺑ\uf193\uee95", num),
				PdfNamedAction.b("\ueb81\ue083\uef85\ued87\uf889\ue98bﶍ憐\ue191", num),
				PdfNamedAction.b("\ueb81\ue383\uf485\ue987ﲉ\ue98b", num),
				PdfNamedAction.b("\uec81\uf083\uef85\ue487\uee89\ue98b", num),
				PdfNamedAction.b("\ued81\ue583\ue585ﶇﺉ\ue98b", num),
				PdfNamedAction.b("\ued81\ue783\uef85慎\ue989曆\ue38d\uf68fﺑ\uf193\uee95", num),
				PdfNamedAction.b("\ued81\ue083\uef85\ued87\uf889\ue98bﶍ憐\ue191", num),
				PdfNamedAction.b("\ued81\ue383\uf485\ue987ﲉ\ue98b", num),
				PdfNamedAction.b("\ued81\uf083\uef85\ue487\uee89\ue98b", num),
				PdfNamedAction.b("\uf181\ue783\ue785慎\ue589\ue28b", num),
				PdfNamedAction.b("\uf781\ue583\ue585ﶇﺉ\ue98b", num),
				PdfNamedAction.b("\uf781\ue783\uef85慎\ue989曆\ue38d\uf68fﺑ\uf193\uee95", num),
				PdfNamedAction.b("\uf781\ue083\uef85\ued87\uf889\ue98bﶍ憐\ue191", num),
				PdfNamedAction.b("\uf781\ue383\uf485\ue987ﲉ\ue98b", num),
				PdfNamedAction.b("ﮁ\ue583\ue585ﶇﺉ\ue98b", num),
				PdfNamedAction.b("ﮁ\ue083\uef85\ued87\uf889\ue98bﶍ憐\ue191", num),
				PdfNamedAction.b("\uf881\ue783\ue785慎\ue589\ue28b", num),
				PdfNamedAction.b("\ue781ﲃ\ue585\ue487\ueb89\ue18bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("쪁\uf183\ue885\uef87\ueb89ﺋﮍﶏﺑ\uf593\ue395\uec97\ue999\uf19bﾝ첟캡", num),
				PdfNamedAction.b("\ue681\ueb83\uea85\ue487\ueb89ﺋ\ue18dﲏ\uf691\ue793\ue295\ue197\uf699鍊", num),
				PdfNamedAction.b("\ue681\ueb83\uea85\ue487\ueb89ﺋﶍ\ue58f\ue291\uf193\ue495\uf197\uf599\uee9b", num),
				PdfNamedAction.b("\ue381\ue983\uf685\ued87\uf889ﾋ\uef8dﺏ\uf691\ue793ﮕ聯\uf699\uf09b", num),
				PdfNamedAction.b("쎁\ue783\uf385ﲇ\uef89ﾋ\ue38d\uf18fﺑ\uf893", num),
				PdfNamedAction.b("\uf281\ue583\uf485\ued87\ue489\ue08b\ueb8d\uf68f\ue691\ue793\ue395\ue897ﾙ\uee9b\uf79d쾟킡", num),
				PdfNamedAction.b("\uf281\ue583\uf485\ued87\ue489ﺋ\ue78d\uf78f晴\ue093\ue595\ued97\uea99鍊\uec9d즟춡횣", num),
				PdfNamedAction.b("\uf681\uf383\ue985\uec87\ue589\uf88b\ueb8dﺏﺑ\uf193\uf795ﲗﾙ\uee9b", num),
				PdfNamedAction.b("\ued81\uea83\ue385\uec87\ue589\uf88b\ueb8dﺏﺑ\uf193\uf795ﲗﾙ\uee9b", num),
				PdfNamedAction.b("\uf881\ue183\uf485\ue787\ue589\ue08b\uea8d\ue38f\ue691\ued93歹ﶗ", num),
				PdfNamedAction.b("\ued81\uea83\ue385\ue787\ue689\ue88bﶍ\ue48f\ueb91\uf893\uf395", num),
				PdfNamedAction.b("\uf681\uf383\ue985\ue787\ue689\ue88bﶍ\ue48f\ueb91\uf893\uf395", num),
				PdfNamedAction.b("\uf681\uec83\uf485\ued87\uef89\ue38b\ue28d\uf48f\ue191\ue093\uef95\uf497ﾙ", num),
				PdfNamedAction.b("\ue481\ueb83\uf385慎\ue589\ue08b\uea8d\ue38f\ue691\ued93歹ﶗ", num),
				PdfNamedAction.b("\ue481\ued83\uf085\ued87\ue589\ue08b\uea8d\ue38f\ue691\ued93歹ﶗ", num),
				PdfNamedAction.b("\uf181\ued83ﺅ\ue787\ue689\ue88bﶍ\ue48f\ueb91\uf893\uf395", num),
				PdfNamedAction.b("\uf181\ue183\uf085\ued87\ue489\ue38b\ue28d\uf48f\ue191\ue093\uef95\uf497ﾙ", num),
				PdfNamedAction.b("\ue781\ued83\ue185\ue087ﺉ\ue38b\ue28d\uf48f\ue191\ue093\uef95\uf497ﾙ", num),
				PdfNamedAction.b("\uec81\ued83\ue885\ued87\ue589\ue08b\uea8d\ue38f\ue691\ued93歹ﶗ", num),
				PdfNamedAction.b("\ue181\ueb83\ueb85\ue587\ueb89ﾋﮍ\ue08f\uf791\ue693ﾕ\uf797\ue899", num),
				PdfNamedAction.b("\uf681\uec83\uf485\ued87\uef89ﶋﮍ\uf18f\ue091\ue093\uf395\uea97\ue999鍊\uf39d쒟쎡힣캥", num),
				PdfNamedAction.b("\uf281\ue183\uf485\ue187\ue589\ue88bﶍ\ue58f\ue291\uf193\ue495\uf197\uf599\uee9b", num),
				PdfNamedAction.b("\uf381\uf183\ue385ﮇﺉ\ue58b\ue18dﺏ\ue191煉\uf795\uf497\uf699", num),
				PdfNamedAction.b("\ue381\uf783\uf385\uf887\uef89ﺋ\ue78dﾏ\ue091", num),
				PdfNamedAction.b("\ue081\uf783\uf385\uf887\uef89ﺋ\ue78dﾏ\ue091", num),
				PdfNamedAction.b("\ue181\ue183\ue885ﲇ黎曆ﺍ\uf58f\ue091ﶓ秊\uea97", num),
				PdfNamedAction.b("\ue681\uf783\uf385\uf887\uef89ﺋ\ue78dﾏ\ue091", num),
				PdfNamedAction.b("\ue781\uf783\uf385\uf887\uef89ﺋ\ue78dﾏ\ue091", num),
				PdfNamedAction.b("\ueb81\uf783\uf385\uf887\uef89ﺋ\ue78dﾏ\ue091", num),
				PdfNamedAction.b("\uee81\uf783\uf385\uf887\uef89ﺋ\ue78dﾏ\ue091", num),
				PdfNamedAction.b("\uef81\uf783\uf385\uf887\uef89ﺋ\ue78dﾏ\ue091", num),
				PdfNamedAction.b("\uec81\uf783\uf385\uf887\uef89ﺋ\ue78dﾏ\ue091", num),
				PdfNamedAction.b("\ued81\uf783\uf385\uf887\uef89ﺋ\ue78dﾏ\ue091", num),
				PdfNamedAction.b("\uf081\uf783\uf385\uf887\uef89ﺋ\ue78dﾏ\ue091", num),
				PdfNamedAction.b("\uf181\uf783\uf385\uf887\uef89ﺋ\ue78dﾏ\ue091", num),
				PdfNamedAction.b("\uf681\uf783\uf385\uf887\uef89ﺋ\ue78dﾏ\ue091", num),
				PdfNamedAction.b("\ue481\ue283", num),
				PdfNamedAction.b("\ue481\ue283\uef85", num),
				PdfNamedAction.b("\ue481\ue283\uea85", num),
				PdfNamedAction.b("\uf281\ue583\uf485\ued87\ue489\ue08b\ueb8d\uf68f\ue691ﶓ\uf895ﺗﾙ\uee9b\uf79d쾟킡", num),
				PdfNamedAction.b("\uf281\ue583\uf485\ued87\ue489ﺋ\ue78d\uf78f晴\ue093ﾕ\uf697ﲙ鍊\uec9d즟춡횣", num),
				PdfNamedAction.b("솁\ued83\uf485\ueb87ﾉ\ue18b\ue88dﲏ\uf791\uec93\ue595\uf597ﮙ\uf09b\uf29d", num),
				PdfNamedAction.b("\uea81ﶃ\uf685\ue087\uef89\ue28bﶍ\ue58f\ue291\uf193\ue495\uf197\uf599\uee9b", num),
				PdfNamedAction.b("얁\uf683\ue785ﺇ\uef89ﾋ\ue38d\uf18fﺑ\uf893", num),
				PdfNamedAction.b("쎁\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("삁\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("솁\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("욁\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("잁\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("쒁\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("얁\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("쪁\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("쮁\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("좁\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("즁\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("캁\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("쾁\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("첁\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("춁\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("튁\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("펁\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("킁\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("톁\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("횁\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("힁\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("풁\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("햁\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("\uda81\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("\udb81\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("\ud881\uf783\ueb85\ue987\ue689\ue08b", num),
				PdfNamedAction.b("\ue181\ueb83\uea85\ue787\ue489\ue18b\ue18dﺏ\uf791\ue093\uf795\uea97\ue399", num),
				PdfNamedAction.b("\ued81\uea83\ue385\uee87\ue389\uf88b揄\uf58f\uf691", num),
				PdfNamedAction.b("\uf081\uf183\uf685\ue187\ueb89\ue48b", num),
				PdfNamedAction.b("횁\ued83\uea85\uec87\uef89ﾋ\ue38d\uf18fﺑ\uf893", num),
				PdfNamedAction.b("\ue781ﲃ\ue585\ue487\ueb89\ue18b\uea8dﾏ\ue591望\ue595\uf597ﮙ\uf09b\uf29d", num),
				PdfNamedAction.b("\ue181\ue183\ue885ﲇ\ue589\ue08b\uea8d\ue38f\ue691\ued93歹ﶗ", num),
				PdfNamedAction.b("캁\uf783\uea85\ue987黎\ue48bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("톁\ue783\ue785慎\ue589\ue28bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("\ud881\ue783\ue785慎\ue589\ue28bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("욁\ued83\ue385慎\uef89ﾋ\ue78d\ue38f\ue191煉\uf795\uf497\uf699", num),
				PdfNamedAction.b("삁\uf683\ue385ﺇ\uef89ﾋ\ue38d\uf18fﺑ\uf893", num),
				PdfNamedAction.b("솁\ue583\uf485\ue787\ue489ﾋ\ue38d\uf18fﺑ\uf893", num),
				PdfNamedAction.b("욁\ueb83\uf285\ue987\ue989\uef8b\ueb8dﺏ\ue691\ue793ﮕ聯\uf699\uf09b", num),
				PdfNamedAction.b("쾁\ue583\ue585慎\ue589\ue28bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("\ue481\ued83\ue185ﶇ\uf889\ue98b\uea8d\uf18f\ue191ﲓ", num),
				PdfNamedAction.b("\uea81ﶃ\uf685\ue087\uef89\ue28b\ue78dﺏ\uf491\uf193\ue495\uf197\uf599\uee9b", num),
				PdfNamedAction.b("춁\ue383\ue985\ue687\uef89\ue78bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("킁\ued83\ue885\uef87黎\ue18b\uef8dﲏﺑ", num),
				PdfNamedAction.b("솁\ue183\ue285\ue187\ue689\ue08b\uef8d\ue38fﾑ\uf593歹\uf497", num),
				PdfNamedAction.b("\uf381\uf183\ue385ﮇﺉ\ue58b\ue18dﺏ\uf691ﮓ\ue195\uf697\ue999\uf19bﾝ첟캡", num),
				PdfNamedAction.b("\ued81\uea83\ue385\ued87\ue389\ueb8b\ue68d\ue48f晴", num),
				PdfNamedAction.b("\uf681\uec83\uf485\ued87\uef89\ue98b\ue78d\uf78f晴\ue093ﺕ\ueb97", num),
				PdfNamedAction.b("\ue481\ued83\uf085\ued87\uef89\ue58b\ue98d\uf88f\ue691ﲓ\ue595", num),
				PdfNamedAction.b("\uf181\ue183\uf085\ued87\ue489\ue98b\ue78d\uf78f晴\ue093ﺕ\ueb97", num),
				PdfNamedAction.b("\ued81\uea83\ue385ﲇ\ue289\ue58bﲍ\uf48f", num),
				PdfNamedAction.b("\uf681\uf383\ue985ﲇ\ue289\ue58bﲍ\uf48f\ue191", num),
				PdfNamedAction.b("\uf881\ue183\uf485\ue787黎曆ﺍ\uf58f\ue091ﶓ秊\uea97", num),
				PdfNamedAction.b("\ue481\ueb83\uf385慎黎曆ﺍ\uf58f\ue091ﶓ秊\uea97", num),
				PdfNamedAction.b("\ue481\ued83\uf085\ued87黎曆ﺍ\uf58f\ue091ﶓ秊\uea97", num),
				PdfNamedAction.b("\uf181\ued83ﺅﮇﾉﲋ\ueb8d\ue28fﮑﮓ\ue495", num),
				PdfNamedAction.b("\uf181\ue183\uf085\ued87\ue489ﾋﮍ\ue08f\uf791\ue693ﾕ\uf797\ue899", num),
				PdfNamedAction.b("\ue781\ued83\ue185\ue087ﺉﾋﮍ\ue08f\uf791\ue693ﾕ\uf797\ue899", num),
				PdfNamedAction.b("\uec81\ued83\ue885\ued87黎曆ﺍ\uf58f\ue091ﶓ秊\uea97", num),
				PdfNamedAction.b("\uf881\ue183\uf485\ue787\ue389\ue28b\ue88d\uf58f\ue091ﶓ秊\uea97", num),
				PdfNamedAction.b("\ued81\uea83\ue385\ue187\ue489\uea8b\ueb8d\ue28fﮑﮓ\ue495", num),
				PdfNamedAction.b("\uf681\uf383\ue985\ue187\ue489\uea8b\ueb8d\ue28fﮑﮓ\ue495", num),
				PdfNamedAction.b("\uf681\uec83\uf485\ued87\uef89\ue58b\ue08d\uf68f\uf791\ue693ﾕ\uf797\ue899", num),
				PdfNamedAction.b("\ue481\ueb83\uf385慎\ue389\ue28b\ue88d\uf58f\ue091ﶓ秊\uea97", num),
				PdfNamedAction.b("\ue481\ued83\uf085\ued87\ue389\ue28b\ue88d\uf58f\ue091ﶓ秊\uea97", num),
				PdfNamedAction.b("\uf181\ued83ﺅ\ue187\ue489\uea8b\ueb8d\ue28fﮑﮓ\ue495", num),
				PdfNamedAction.b("\uf181\ue183\uf085\ued87\ue489\ue58b\ue08d\uf68f\uf791\ue693ﾕ\uf797\ue899", num),
				PdfNamedAction.b("\ue781\ued83\ue185\ue087ﺉ\ue58b\ue08d\uf68f\uf791\ue693ﾕ\uf797\ue899", num),
				PdfNamedAction.b("\uec81\ued83\ue885\ued87\ue389\ue28b\ue88d\uf58f\ue091ﶓ秊\uea97", num),
				PdfNamedAction.b("\ue181\ue183\ue885ﲇ\ue389\ue28b\ue88d\uf58f\ue091ﶓ秊\uea97", num),
				PdfNamedAction.b("\ue681\ueb83\uea85\ue487\ueb89ﺋ\ue78dﺏ\uf491\uf193\ue495\uf197\uf599\uee9b", num),
				PdfNamedAction.b("\uf281\ue183\uf485\ue187\ue589\ue88b\ue78dﺏ\uf491\uf193\ue495\uf197\uf599\uee9b", num),
				PdfNamedAction.b("\ue181\ueb83\ueb85\ue587\ueb89\ue58b\ue08d\uf68f\uf791\ue693ﾕ\uf797\ue899", num),
				PdfNamedAction.b("쎁\ue383\uf485\ue987ﲉ\ue98bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("쎁\ue583\ue585ﶇﺉ\ue98bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("쎁\ue783\uef85慎\ue989曆\ue38d\uf68fﺑ\uf193\uee95\ueb97\uf799ﶛ\uf29d첟", num),
				PdfNamedAction.b("쎁\uf083\uef85\ue487\uee89\ue98bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("쎁\ue083\uef85\ued87\uf889\ue98bﶍ憐\ue191\ue793ﮕ聯\uf699\uf09b", num),
				PdfNamedAction.b("쎁\uf683\uef85\ue687\ued89ﾋ\ue38d\uf18fﺑ\uf893", num),
				PdfNamedAction.b("쎁솃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("솁\ue783\ue385\uec87\ue389\ue08b\ue28d\uf18f\ue191煉\uf795\uf497\uf699", num),
				PdfNamedAction.b("잁\ue383\uf485\ue987ﲉ\ue98bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("잁\ue583\ue585ﶇﺉ\ue98bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("잁\ue783\uef85慎\ue989曆\ue38d\uf68fﺑ\uf193\uee95\ueb97\uf799ﶛ\uf29d첟", num),
				PdfNamedAction.b("잁\ue083\uef85\ued87\uf889\ue98bﶍ憐\ue191\ue793ﮕ聯\uf699\uf09b", num),
				PdfNamedAction.b("쮁\ue383\uf485\ue987ﲉ\ue98bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("쮁\ue583\ue585ﶇﺉ\ue98bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("쮁\ue783\uef85慎\ue989曆\ue38d\uf68fﺑ\uf193\uee95\ueb97\uf799ﶛ\uf29d첟", num),
				PdfNamedAction.b("쮁\ue083\uef85\ued87\uf889\ue98bﶍ憐\ue191\ue793ﮕ聯\uf699\uf09b", num),
				PdfNamedAction.b("잁\uf083\uee85ﮇ\ue789\ued8b\ue28dﲏ", num),
				PdfNamedAction.b("첁\uf083\uef85\ue487\uee89\ue98bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("춁\ue383\uf485\ue987ﲉ\ue98bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("춁\ue583\ue585ﶇﺉ\ue98bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("춁\ue783\uef85慎\ue989曆\ue38d\uf68fﺑ\uf193\uee95\ueb97\uf799ﶛ\uf29d첟", num),
				PdfNamedAction.b("춁\uf083\uef85\ue487\uee89\ue98bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("춁\ue083\uef85\ued87\uf889\ue98bﶍ憐\ue191\ue793ﮕ聯\uf699\uf09b", num),
				PdfNamedAction.b("춁솃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("춁\uf783\uea85\ue987黎\ue48bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("힁\ue383\uf485\ue987ﲉ\ue98bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("힁\ue583\ue585ﶇﺉ\ue98bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("힁\ue783\uef85慎\ue989曆\ue38d\uf68fﺑ\uf193\uee95\ueb97\uf799ﶛ\uf29d첟", num),
				PdfNamedAction.b("힁\ue083\uef85\ued87\uf889\ue98bﶍ憐\ue191\ue793ﮕ聯\uf699\uf09b", num),
				PdfNamedAction.b("\udb81\ue583\ue585ﶇﺉ\ue98bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("횁\uec83\ue985慎\ue489ﾋ\ue38d\uf18fﺑ\uf893", num),
				PdfNamedAction.b("\udb81\ue083\uef85\ued87\uf889\ue98bﶍ憐\ue191\ue793ﮕ聯\uf699\uf09b", num),
				PdfNamedAction.b("늁뒃랅ꚇ몉벋뺍", num),
				PdfNamedAction.b("늁뒃랅ꚇ몉벋뾍", num),
				PdfNamedAction.b("늁뒃랅ꚇ몉벋벍", num),
				PdfNamedAction.b("늁뒃랅ꚇ몉벋붍", num),
				PdfNamedAction.b("삁\ue883\ue785\ueb87\ue189", num),
				PdfNamedAction.b("삁\ueb83\uea85\uec87", num),
				PdfNamedAction.b("삁\ueb83\ue985\ue387", num),
				PdfNamedAction.b("캁\ued83\ue185\ue087ﺉ", num),
				PdfNamedAction.b("쾁\ue183\ue285\ue187ﾉ\ue18b", num),
				PdfNamedAction.b("킁\ue183\ue185ﶇ\ue689\ued8bﲍ", num),
				PdfNamedAction.b("킁\ueb83\ueb85\ue987\ue489", num),
				PdfNamedAction.b("톁\ue183\ueb85\ue187\ue889\ue38b\ue28d\uf48f", num)
			};
			FontSupport.ᜀ = new string[]
			{
				"",
				PdfNamedAction.b("ꊁ", num),
				PdfNamedAction.b("ꎁ", num),
				PdfNamedAction.b("ꂁ", num),
				PdfNamedAction.b("ꆁ", num),
				PdfNamedAction.b("ꚁ", num),
				PdfNamedAction.b("ꞁ", num),
				PdfNamedAction.b("ꒁ", num),
				PdfNamedAction.b("ꖁ", num),
				PdfNamedAction.b("ꪁ", num),
				PdfNamedAction.b("ꮁ", num),
				PdfNamedAction.b("\ua881", num),
				PdfNamedAction.b("\ua981", num),
				PdfNamedAction.b("꺁", num),
				PdfNamedAction.b("꾁", num),
				PdfNamedAction.b("겁", num),
				PdfNamedAction.b("궁", num),
				PdfNamedAction.b("늁", num),
				PdfNamedAction.b("뎁", num),
				PdfNamedAction.b("낁", num),
				PdfNamedAction.b("놁", num),
				PdfNamedAction.b("뚁", num),
				PdfNamedAction.b("랁", num),
				PdfNamedAction.b("뒁", num),
				PdfNamedAction.b("떁", num),
				PdfNamedAction.b("몁", num),
				PdfNamedAction.b("뮁", num),
				PdfNamedAction.b("뢁", num),
				PdfNamedAction.b("릁", num),
				PdfNamedAction.b("뺁", num),
				PdfNamedAction.b("뾁", num),
				PdfNamedAction.b("벁", num),
				PdfNamedAction.b("북", num),
				PdfNamedAction.b("슁", num),
				PdfNamedAction.b("쎁", num),
				PdfNamedAction.b("삁", num),
				PdfNamedAction.b("솁", num),
				PdfNamedAction.b("욁", num),
				PdfNamedAction.b("잁", num),
				PdfNamedAction.b("쒁", num),
				PdfNamedAction.b("얁", num),
				PdfNamedAction.b("쪁", num),
				PdfNamedAction.b("쮁", num),
				PdfNamedAction.b("좁", num),
				PdfNamedAction.b("즁", num),
				PdfNamedAction.b("캁", num),
				PdfNamedAction.b("쾁", num),
				PdfNamedAction.b("첁", num),
				PdfNamedAction.b("춁", num),
				PdfNamedAction.b("튁", num),
				PdfNamedAction.b("펁", num),
				PdfNamedAction.b("킁", num),
				PdfNamedAction.b("톁", num),
				PdfNamedAction.b("횁", num),
				PdfNamedAction.b("힁", num),
				PdfNamedAction.b("풁", num),
				PdfNamedAction.b("햁", num),
				PdfNamedAction.b("\uda81", num),
				PdfNamedAction.b("\udb81", num),
				PdfNamedAction.b("\ud881", num),
				PdfNamedAction.b("\ud981", num),
				PdfNamedAction.b("\ude81", num),
				PdfNamedAction.b("\udf81", num),
				PdfNamedAction.b("\udc81", num),
				PdfNamedAction.b("\udd81", num),
				PdfNamedAction.b("\ue281", num),
				PdfNamedAction.b("\ue381", num),
				PdfNamedAction.b("\ue081", num),
				PdfNamedAction.b("\ue181", num),
				PdfNamedAction.b("\ue681", num),
				PdfNamedAction.b("\ue781", num),
				PdfNamedAction.b("\ue481", num),
				PdfNamedAction.b("\ue581", num),
				PdfNamedAction.b("\uea81", num),
				PdfNamedAction.b("\ueb81", num),
				PdfNamedAction.b("\ue881", num),
				PdfNamedAction.b("\ue981", num),
				PdfNamedAction.b("\uee81", num),
				PdfNamedAction.b("\uef81", num),
				PdfNamedAction.b("\uec81", num),
				PdfNamedAction.b("\ued81", num),
				PdfNamedAction.b("\uf281", num),
				PdfNamedAction.b("\uf381", num),
				PdfNamedAction.b("\uf081", num),
				PdfNamedAction.b("\uf181", num),
				PdfNamedAction.b("\uf681", num),
				PdfNamedAction.b("\uf781", num),
				PdfNamedAction.b("\uf481", num),
				PdfNamedAction.b("\uf581", num),
				PdfNamedAction.b("嬨", num),
				PdfNamedAction.b("ﮁ", num),
				PdfNamedAction.b("\uf881", num),
				PdfNamedAction.b("女", num),
				PdfNamedAction.b("ﺁ", num),
				PdfNamedAction.b("ﾁ", num),
				PdfNamedAction.b("ﲁ", num),
				PdfNamedAction.b("⎁", num),
				PdfNamedAction.b("₁", num),
				PdfNamedAction.b("ↁ", num),
				PdfNamedAction.b("궁\ue283\uf485\ue987\ue989\uf88b\ue78dﾏﲑ", num),
				PdfNamedAction.b("➁", num),
				PdfNamedAction.b("쒁\ue283\uea85\ue787\uf889\ue58b\ue08d", num),
				PdfNamedAction.b("▁", num),
				PdfNamedAction.b("⚁", num),
				PdfNamedAction.b("㚁\uf583\uf385\ue787ﺉ\ue98bﶍ憐ﲑ\uf393歹ﶗ", num),
				PdfNamedAction.b("麡", num),
				PdfNamedAction.b("북\ue383\uf385\ue187\ue689\ue08b\ueb8dﶏ\ufd91\ue093歹ﶗﲙ\ue89b", num),
				PdfNamedAction.b("뮡", num),
				PdfNamedAction.b("뢡", num),
				PdfNamedAction.b("\ue481\ued83", num),
				PdfNamedAction.b("\ue481\ue883", num),
				PdfNamedAction.b("꾁\ua983", num),
				PdfNamedAction.b("ꊡ", num),
				PdfNamedAction.b("ꎡ", num),
				PdfNamedAction.b("㖁", num),
				PdfNamedAction.b("㒁", num),
				PdfNamedAction.b("ꂡ", num),
				PdfNamedAction.b("ꖁ\uf583\uf385\ue787ﺉ\ue98bﶍ憐ﲑ\uf393歹流ﮙ\uef9bﮝ", num),
				PdfNamedAction.b("ꂁ\uf583\uf385\ue787ﺉ\ue98b\uea8d\uf28fﺑ\uf693\uf795\ueb97ﾙ", num),
				PdfNamedAction.b("ꂁ\uf583\uf385\ue787ﺉ\ue98b\uea8d\uf28fﺑ\ue693ﾕﾗ\uf299\ue89b", num),
				PdfNamedAction.b("북\ue383\uf385\ue187\ue689\ue08b\ueb8dﶏ\ufd91\ue093\ue495\uf197ﶙ\uf49b\uea9d", num),
				PdfNamedAction.b("겁ꪃꢅ\ued87\ue689\ue08b\ue78d\ue08f\ue191ﶓ\ue595", num),
				PdfNamedAction.b("ꞁ\uf483\ue385慎ﺉ\ue48b\ue18d\ue58f\ue191\uf593\uf895ﲗ", num),
				PdfNamedAction.b("북\uf583\uf385\ued87黎\uf88b\ue78dﾏﲑ\uf093秊\uef97\uf499", num),
				PdfNamedAction.b("\ue281\ue383\uf485\ue987ﲉ\ue98b", num),
				PdfNamedAction.b("ꖁ\ue583\ue585ﶇﺉ\ue98b", num),
				PdfNamedAction.b("\udc81\ue783\uef85慎\ue989曆\ue38d\uf68fﺑ\uf193\uee95", num),
				PdfNamedAction.b("ﲁ\uf083\uef85\ue487\uee89\ue98b", num),
				PdfNamedAction.b("꾁\ue983\ue785\ueb87\uf889\ue38b\ue08d", num),
				PdfNamedAction.b("북\ue683\uf485\ued87ﲉ\ue98b", num),
				PdfNamedAction.b("북\ue083\ue985ﲇ\ueb89\uef8b\ued8d\uf58fﲑ\ue093", num),
				PdfNamedAction.b("북\ue083\uef85\ued87\uf889\ue98bﶍ憐\ue191", num),
				PdfNamedAction.b("\ued81\uf683\uef85\ue687\ued89", num),
				PdfNamedAction.b("\ue181\ue783\ue385\uec87\ue389\ue08b\ue28d\uf18f", num),
				PdfNamedAction.b("뢁\uec83\uf385\ue687\ued89\ued8bﲍ\ue58fﾑ\uf893\uf795\ued97\uee99", num),
				PdfNamedAction.b("북\ueb83\ue185\ue787\ue489\ue98b\ue58d", num),
				PdfNamedAction.b("꺁\ue783\ue785慎\ue589\ue28b", num),
				PdfNamedAction.b("꾁\ua983ꮅ\ued87\ue789\ue88b\uef8d\ue38f晴", num),
				PdfNamedAction.b("쎁솃", num),
				PdfNamedAction.b("\ue381\ueb83\uf485\uec87\uec89\ue98b\ue38d憐ﲑﶓ\uf895ﶗ", num),
				PdfNamedAction.b("캁좃\uf585\ue487\ueb89ﾋ\ue68d", num),
				PdfNamedAction.b("춁쮃\uf585\ue487\ueb89ﾋ\ue68d", num),
				PdfNamedAction.b("춁솃", num),
				PdfNamedAction.b("\ued81\ueb83\uf485\uec87\ue789\ued8bﶍ\uf38f\ue791\uf893ﾕ\uf697ﾙ", num),
				PdfNamedAction.b("\ue381\ue183", num),
				PdfNamedAction.b("\ueb81\ue083\ue985ﲇ\ue689\ue98bﶍ\ue38fﮑ", num),
				PdfNamedAction.b("\uee81\ue883\uf585\ue487\ueb89ﾋ\ue68d", num),
				PdfNamedAction.b("\ued81\ueb83\uf585\ue487\ueb89ﾋ\ue68d", num),
				PdfNamedAction.b("\ued81\ue183", num),
				PdfNamedAction.b("삁\ue383\ue385慎\ue789\ued8b\ue08d\uf48f\uf091\uf893\ue595", num),
				PdfNamedAction.b("뎁\ueb83\ue885\ued87黎曆ﺍ\uf58f\ue091ﶓ秊\uea97", num),
				PdfNamedAction.b("ﲁ\ue883\ue985\uef87\ue389\uef8b\uef8dﲏﲑﮓ\ue295", num),
				PdfNamedAction.b("북\ue983\uf385", num),
				PdfNamedAction.b("ꪁ킃쮅ꆇﺉﺋ\uef8d\uf48f\uf791煉\uf795\uea97\uf199", num),
				PdfNamedAction.b("북솃\uf285\ue087", num),
				PdfNamedAction.b("뎁ꮃ뒅", num),
				PdfNamedAction.b("\ua981ꮃꮅ", num),
				PdfNamedAction.b("북킃\uee85\ue787\uf889\ue28b", num),
				PdfNamedAction.b("뎁ꮃ늅", num),
				PdfNamedAction.b("궁\ue083\uef85ﺇ\ue389\ue88b\ueb8d", num),
				PdfNamedAction.b("ﺁ\ue683\uf485\ue787\ue189\ue98b\ue08d\uf28f\uf391\ue693", num),
				PdfNamedAction.b("\ua881\ue083\ue385\uef87\uf889\ue98b\ueb8d", num),
				PdfNamedAction.b("북\uf083\uee85\ue787\uf889\ue28b", num),
				PdfNamedAction.b("놁ꮃ늅", num),
				PdfNamedAction.b("낁\uf083\uf185\ue787黎曆ﺍ\uf58f\ue091ﶓ秊\uea97", num),
				PdfNamedAction.b("ꪁ횃꾅", num),
				PdfNamedAction.b("꾁\ue983\uef85\ue687ﾉﾋ", num),
				PdfNamedAction.b("북\ue183\uf285\ue087", num),
				PdfNamedAction.b("\ua881\ue983\uf385\ue487ﺉ\ue58bﺍﲏ\ueb91", num),
				PdfNamedAction.b("놁\uf083\uee85慎\uef89\ue98bﶍ\ue58f\ue291\uf193\ue495\uf197\uf599\uee9b", num),
				PdfNamedAction.b("ꪁ잃꾅", num),
				PdfNamedAction.b("쎁얃\ue785\ueb87ﾉ\uf88b\ueb8d", num),
				PdfNamedAction.b("쎁얃\ue585\ue187\uf889\uef8bﮍﶏ\uf491\uf893\uf395\ue097", num),
				PdfNamedAction.b("쎁얃\ue285\ue187\uef89ﺋ\ueb8d\ue38fﮑ\ue793", num),
				PdfNamedAction.b("쎁얃\ue185慎\ueb89懲\ueb8d", num),
				PdfNamedAction.b("쎁얃\uf485\ue187\ue489\ueb8b", num),
				PdfNamedAction.b("쎁얃\uf285\ue187\ue689\ue88b\ueb8d", num),
				PdfNamedAction.b("솁잃\ue585\ued87\uee89\ue58b\ue28dﲏ\uf391", num),
				PdfNamedAction.b("잁솃\ue785\ueb87ﾉ\uf88b\ueb8d", num),
				PdfNamedAction.b("잁솃\ue585\ue187\uf889\uef8bﮍﶏ\uf491\uf893\uf395\ue097", num),
				PdfNamedAction.b("잁솃\ue285\ue187\uef89ﺋ\ueb8d\ue38fﮑ\ue793", num),
				PdfNamedAction.b("잁솃\ue185慎\ueb89懲\ueb8d", num),
				PdfNamedAction.b("쮁춃\ue785\ueb87ﾉ\uf88b\ueb8d", num),
				PdfNamedAction.b("쮁춃\ue585\ue187\uf889\uef8bﮍﶏ\uf491\uf893\uf395\ue097", num),
				PdfNamedAction.b("쮁춃\ue285\ue187\uef89ﺋ\ueb8d\ue38fﮑ\ue793", num),
				PdfNamedAction.b("쮁춃\ue185慎\ueb89懲\ueb8d", num),
				PdfNamedAction.b("첁쪃\uf285\ue187\ue689\ue88b\ueb8d", num),
				PdfNamedAction.b("춁쮃\ue785\ueb87ﾉ\uf88b\ueb8d", num),
				PdfNamedAction.b("춁쮃\ue585\ue187\uf889\uef8bﮍﶏ\uf491\uf893\uf395\ue097", num),
				PdfNamedAction.b("춁쮃\ue285\ue187\uef89ﺋ\ueb8d\ue38fﮑ\ue793", num),
				PdfNamedAction.b("춁쮃\ue185慎\ueb89懲\ueb8d", num),
				PdfNamedAction.b("춁쮃\uf285\ue187\ue689\ue88b\ueb8d", num),
				PdfNamedAction.b("톁힃\ue585\ue987\uf889\ue38b\ue08d", num),
				PdfNamedAction.b("힁톃\ue785\ueb87ﾉ\uf88b\ueb8d", num),
				PdfNamedAction.b("힁톃\ue585\ue187\uf889\uef8bﮍﶏ\uf491\uf893\uf395\ue097", num),
				PdfNamedAction.b("힁톃\ue285\ue187\uef89ﺋ\ueb8d\ue38fﮑ\ue793", num),
				PdfNamedAction.b("힁톃\ue185慎\ueb89懲\ueb8d", num),
				PdfNamedAction.b("\udb81\udd83\ue785\ueb87ﾉ\uf88b\ueb8d", num),
				PdfNamedAction.b("\udb81\udd83\ue285\ue187\uef89ﺋ\ueb8d\ue38fﮑ\ue793", num),
				PdfNamedAction.b("\ud881\ude83\ue585\ue987\uf889\ue38b\ue08d", num),
				PdfNamedAction.b("\ue381\ue583\ue785\ueb87ﾉ\uf88b\ueb8d", num),
				PdfNamedAction.b("\ue381\ue583\ue585\ue187\uf889\uef8bﮍﶏ\uf491\uf893\uf395\ue097", num),
				PdfNamedAction.b("\ue381\ue583\ue285\ue187\uef89ﺋ\ueb8d\ue38fﮑ\ue793", num),
				PdfNamedAction.b("\ue381\ue583\ue185慎\ueb89懲\ueb8d", num),
				PdfNamedAction.b("\ue381\ue583\uf485\ue187\ue489\ueb8b", num),
				PdfNamedAction.b("\ue381\ue583\uf285\ue187\ue689\ue88b\ueb8d", num),
				PdfNamedAction.b("\ue181\ue783\ue585\ued87\uee89\ue58b\ue28dﲏ\uf391", num),
				PdfNamedAction.b("\ue781\ue183\ue785\ueb87ﾉ\uf88b\ueb8d", num),
				PdfNamedAction.b("\ue781\ue183\ue585\ue187\uf889\uef8bﮍﶏ\uf491\uf893\uf395\ue097", num),
				PdfNamedAction.b("\ue781\ue183\ue285\ue187\uef89ﺋ\ueb8d\ue38fﮑ\ue793", num),
				PdfNamedAction.b("\ue781\ue183\ue185慎\ueb89懲\ueb8d", num),
				PdfNamedAction.b("\ueb81\ued83\ue785\ueb87ﾉ\uf88b\ueb8d", num),
				PdfNamedAction.b("\ueb81\ued83\ue585\ue187\uf889\uef8bﮍﶏ\uf491\uf893\uf395\ue097", num),
				PdfNamedAction.b("\ueb81\ued83\ue285\ue187\uef89ﺋ\ueb8d\ue38fﮑ\ue793", num),
				PdfNamedAction.b("\ueb81\ued83\ue185慎\ueb89懲\ueb8d", num),
				PdfNamedAction.b("\uec81\uea83\uf285\ue187\ue689\ue88b\ueb8d", num),
				PdfNamedAction.b("\ued81\ueb83\ue785\ueb87ﾉ\uf88b\ueb8d", num),
				PdfNamedAction.b("\ued81\ueb83\ue585\ue187\uf889\uef8bﮍﶏ\uf491\uf893\uf395\ue097", num),
				PdfNamedAction.b("\ued81\ueb83\ue285\ue187\uef89ﺋ\ueb8d\ue38fﮑ\ue793", num),
				PdfNamedAction.b("\ued81\ueb83\ue185慎\ueb89懲\ueb8d", num),
				PdfNamedAction.b("\ued81\ueb83\uf285\ue187\ue689\ue88b\ueb8d", num),
				PdfNamedAction.b("\uf181\uf783\ue585\ue987\uf889\ue38b\ue08d", num),
				PdfNamedAction.b("\uf781\uf183\ue785\ueb87ﾉ\uf88b\ueb8d", num),
				PdfNamedAction.b("\uf781\uf183\ue585\ue187\uf889\uef8bﮍﶏ\uf491\uf893\uf395\ue097", num),
				PdfNamedAction.b("\uf781\uf183\ue285\ue187\uef89ﺋ\ueb8d\ue38fﮑ\ue793", num),
				PdfNamedAction.b("\uf781\uf183\ue185慎\ueb89懲\ueb8d", num),
				PdfNamedAction.b("ﮁﶃ\ue785\ueb87ﾉ\uf88b\ueb8d", num),
				PdfNamedAction.b("ﮁﶃ\ue285\ue187\uef89ﺋ\ueb8d\ue38fﮑ\ue793", num),
				PdfNamedAction.b("\uf881ﺃ\ue585\ue987\uf889\ue38b\ue08d", num),
				PdfNamedAction.b("ꎁ\ue183ﺅ\ueb87\ue689\ued8b\ue38d\ue38fﾑ\uf593歹\uf497", num),
				PdfNamedAction.b("북첃\uf385\ue687\ued89\ued8bﲍ\ue58fﾑ\uf893\uf795\ued97\uee99\uef9b\uf39d솟캡좣", num),
				PdfNamedAction.b("ꚁ\ue083\ue985\ue487\ue689\ued8bﲍﾏﺑ\uf093\ue595\uec97\ue399\uf09bﮝ", num),
				PdfNamedAction.b("ꚁ\ue083\ue985\ue487\ue689\ued8bﲍ\ue38f\ue791\ue493\uf395\uea97\uf399\uf39b\uec9d", num),
				PdfNamedAction.b("ꒁ\ue583\ueb85\uf887\uef89ﺋﶍ\uf18fﲑ\uf093\ue595\uf597ﮙ\uf09b\uf29d", num),
				PdfNamedAction.b("ꖁ얃\ue585ﶇﺉ\ue98bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("궁\uf483\ue785慎\uef89\ue28b\ue28d\uf58f\uf491\ue093\ue595\ued97\uea99鍊\uec9d즟춡횣", num),
				PdfNamedAction.b("\ude81\uf483\ue785慎\uef89\ue28bﲍ憐\uf591ﲓ\ue295\ueb97\uef99\uec9bﮝ튟쮡쮣풥", num),
				PdfNamedAction.b("북\uf083\uf185\ue787\uee89\ue38b揄\uf58fﲑ\uf893\uf395聯ﺙ鍊\uec9d", num),
				PdfNamedAction.b("북\ueb83\ue885\ued87\uee89\ue38b揄\uf58fﲑ\uf893\uf395聯ﺙ鍊\uec9d", num),
				PdfNamedAction.b("늁ﺃ\ue385慎\ue589\ue38b\ue28d\uf48f\ue191\ue093\uef95\uf497ﾙ", num),
				PdfNamedAction.b("뎁\ueb83\ue885\ued87\ue589\ue08b\uea8d\ue38f\ue691\ued93歹ﶗ", num),
				PdfNamedAction.b("낁\uf083\uf185\ue787\ue589\ue08b\uea8d\ue38f\ue691\ued93歹ﶗ", num),
				PdfNamedAction.b("놁\uf083\uee85慎\uef89\ue98b\ue18dﲏ\uf691\ue793\ue295\ue197\uf699鍊", num),
				PdfNamedAction.b("뚁\ue283\ue985ﶇ\uf889\ue38b\ue28d\uf48f\ue191\ue093\uef95\uf497ﾙ", num),
				PdfNamedAction.b("랁\ue283\uef85ﺇ\uef89\ue38b\ue28d\uf48f\ue191\ue093\uef95\uf497ﾙ", num),
				PdfNamedAction.b("뒁\uf783\uef85\uf087\ue589\ue08b\uea8d\ue38f\ue691\ued93歹ﶗ", num),
				PdfNamedAction.b("떁\uf783\ue385ﺇ\uef89\ue28b\ue18dﲏ\uf691\ue793\ue295\ue197\uf699鍊", num),
				PdfNamedAction.b("몁\ue183\uef85\uef87\ue289\uf88b\ue18dﲏ\uf691\ue793\ue295\ue197\uf699鍊", num),
				PdfNamedAction.b("뮁\uea83\uef85\ue687\uef89\ue38b\ue28d\uf48f\ue191\ue093\uef95\uf497ﾙ", num),
				PdfNamedAction.b("ꖁ\ue783\ue985\ue587\ue789\ued8bﶍ\ue58f\ue291\uf193\ue495\uf197\uf599\uee9b", num),
				PdfNamedAction.b("꾁\ua983\uf285\ue087\uf889\ue98b\ueb8d\ue18f\ue791\uf593\ue495\uec97ﾙ\uee9b\ued9d얟쾡삣장\udba7슩", num),
				PdfNamedAction.b("겁\uf483\ue385慎\ue389\ue38b\uea8d\ue38f\ue791\ue493\uf395\uea97\uf399\uf39b\uec9d", num),
				PdfNamedAction.b("북\uf583\uf385\ued87黎\uf88b\ue78dﾏﲑ\ue793ﮕ聯\uf699\uf09b", num),
				PdfNamedAction.b("\ue381\ue583\uf585ﶇ憎\ue98bﲍ憐\ufd91\ue693", num),
				PdfNamedAction.b("\ue081\ue683\uf585ﶇ憎\ue98bﲍ憐\ufd91\ue693", num),
				PdfNamedAction.b("\ue181\ue783\ue385\ue687ﺉﾋﮍ\ue08f\uf791\ue693ﾕ\uf797\ue899", num),
				PdfNamedAction.b("\ue681\ue083\uf585ﶇ憎\ue98bﲍ憐\ufd91\ue693", num),
				PdfNamedAction.b("\ue781\ue183\uf585ﶇ憎\ue98bﲍ憐\ufd91\ue693", num),
				PdfNamedAction.b("\ueb81\ued83\uf585ﶇ憎\ue98bﲍ憐\ufd91\ue693", num),
				PdfNamedAction.b("\uee81\ue883\uf585ﶇ憎\ue98bﲍ憐\ufd91\ue693", num),
				PdfNamedAction.b("\uef81\ue983\uf585ﶇ憎\ue98bﲍ憐\ufd91\ue693", num),
				PdfNamedAction.b("\uec81\uea83\uf585ﶇ憎\ue98bﲍ憐\ufd91\ue693", num),
				PdfNamedAction.b("\ued81\ueb83\uf585ﶇ憎\ue98bﲍ憐\ufd91\ue693", num),
				PdfNamedAction.b("\uf081\uf683\uf585ﶇ憎\ue98bﲍ憐\ufd91\ue693", num),
				PdfNamedAction.b("\uf181\uf783\uf585ﶇ憎\ue98bﲍ憐\ufd91\ue693", num),
				PdfNamedAction.b("\uf681\uf083\uf585ﶇ憎\ue98bﲍ憐\ufd91\ue693", num),
				PdfNamedAction.b("\ue481\ue283", num),
				PdfNamedAction.b("\ue481\ue283\uef85", num),
				PdfNamedAction.b("\ue481\ue283\uea85", num),
				PdfNamedAction.b("\ude81\uf483\ue785慎\uef89\ue28b\ue28d\uf58f\uf491\ue093ﾕ\uf697ﲙ鍊\uec9d즟춡횣", num),
				PdfNamedAction.b("궁\uf483\ue785慎\uef89\ue28bﲍ憐\uf591ﲓ\ue295\uf197\uf499瀞ﮝ튟쮡쮣풥", num),
				PdfNamedAction.b("\udc81잃\uef85慎\ue989曆\ue38d\uf68fﺑ\uf193\uee95\ueb97\uf799ﶛ\uf29d첟", num),
				PdfNamedAction.b("꾁\uec83ﾅ\uf887\ue289\ue98b\ue08d\ue38f\ue791\ue493\uf395\uea97\uf399\uf39b\uec9d", num),
				PdfNamedAction.b("\ue281쎃\uf485\ue987ﲉ\ue98bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("쎁얃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("삁욃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("솁잃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("욁삃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("잁솃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("쒁슃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("얁쎃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("쪁첃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("쮁춃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("좁캃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("즁쾃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("캁좃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("쾁즃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("첁쪃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("춁쮃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("튁풃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("펁햃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("킁횃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("톁힃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("횁킃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("힁톃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("풁튃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("햁펃\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("\uda81\udc83\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("\udb81\udd83\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("\ud881\ude83\uf585\ue587\ueb89\ue08b\ue28d", num),
				PdfNamedAction.b("뢁\ue783\ue985\ue487\ue589\ue28b\ue38dﾏﲑ\uf193\ue295聯\ue899\ue59b", num),
				PdfNamedAction.b("뎁\ueb83\ue885\ued87\uec89\ue58b揄\ue48f\uf791\uf093", num),
				PdfNamedAction.b("북\uf683\uf385\uf887\ue389\ued8b\ue68d", num),
				PdfNamedAction.b("ﲁ킃\uef85\ue487\uee89\ue98bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("ꎁ\ue183ﺅ\ueb87\ue689\ued8b\ue38d\uf48f\ufd91\ue393\uf895\ueb97\uf799ﶛ\uf29d첟", num),
				PdfNamedAction.b("\ue181\ue783\ue385\ue687ﺉ\ue38b\ue28d\uf48f\ue191\ue093\uef95\uf497ﾙ", num),
				PdfNamedAction.b("캁좃\uf585\ue487\ueb89ﾋ\ue68d\ue38fﾑ\uf593歹\uf497", num),
				PdfNamedAction.b("톁힃\ue585\ue987\uf889\ue38b\ue08d\ue38fﾑ\uf593歹\uf497", num),
				PdfNamedAction.b("\ud881\ude83\ue585\ue987\uf889\ue38b\ue08d\ue38fﾑ\uf593歹\uf497", num),
				PdfNamedAction.b("북삃\uef85\ued87\uf889\ue98bﶍ憐\ue191\ue793ﮕ聯\uf699\uf09b", num),
				PdfNamedAction.b("북욃\uf485\ued87ﲉ\ue98bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("\udc81잃\ue785慎\ue589\ue28bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("북삃\ue985ﲇ\ueb89\uef8b\ued8d\uf58fﲑ\ue093\ue595\uf597ﮙ\uf09b\uf29d", num),
				PdfNamedAction.b("북즃\ue785\ueb87\uf889\ue38b\ue08d\ue38fﾑ\uf593歹\uf497", num),
				PdfNamedAction.b("꾁\ua983\ue085\ue187\ued89曆ﲍ\uf58f\uf691\uf593\ue595\uf097", num),
				PdfNamedAction.b("꾁\uec83ﾅ\uf887\ue289\ue98b\ue08d憐ﲑ\uf293\uf395\uea97\uf399\uf39b\uec9d", num),
				PdfNamedAction.b("북쮃\ue185\ue787\ue489\ue98b\ue58d\ue38fﾑ\uf593歹\uf497", num),
				PdfNamedAction.b("\ued81횃\uef85\ue687\ued89ﾋ\ue38d\uf18fﺑ\uf893", num),
				PdfNamedAction.b("꺁잃\ue385\uec87\ue389\ue08b\ue28d\uf18f\ue191煉\uf795\uf497\uf699", num),
				PdfNamedAction.b("북\uf583\uf385\ued87黎\uf88b\ue78dﾏﲑ\uf093秊\uef97\uf499\uef9b\uf39d솟캡좣", num),
				PdfNamedAction.b("뎁ꮃ뺅\ue787\ue489\ue98b\ueb8d憐\uf591ﲓ\ue295\uf097", num),
				PdfNamedAction.b("놁ꮃ뺅ﲇ\ue289ﺋ\ueb8d\uf58f\uf791ﶓ\uf195\uf097\uee99\uf49b\ued9d", num),
				PdfNamedAction.b("랁ꮃ뺅\uee87\ue389懲\ueb8d\uf58fﮑ\uf393ﺕ\uec97\uf299\uef9b", num),
				PdfNamedAction.b("떁ꮃ뺅ﮇ\uef89懲\ueb8dﺏ\uf791ﶓ\uf195\uf097\uee99\uf49b\ued9d", num),
				PdfNamedAction.b("뎁ꮃ떅\ue787\ue489\ue98b揄\uf88fﮑ\ue693\uf295", num),
				PdfNamedAction.b("낁ꮃ떅ﲇﶉ\ue38b揄\uf88fﮑ\ue693\uf295\ueb97", num),
				PdfNamedAction.b("늁ﺃ\ue385慎\ue589ﾋﮍ\ue08f\uf791\ue693ﾕ\uf797\ue899", num),
				PdfNamedAction.b("뚁\ue283\ue985ﶇ\uf889ﾋﮍ\ue08f\uf791\ue693ﾕ\uf797\ue899", num),
				PdfNamedAction.b("랁\ue283\uef85ﺇ\uef89ﾋﮍ\ue08f\uf791\ue693ﾕ\uf797\ue899", num),
				PdfNamedAction.b("뒁\uf783\uef85\uf087黎曆ﺍ\uf58f\ue091ﶓ秊\uea97", num),
				PdfNamedAction.b("떁\uf783\ue385ﺇ\uef89\ue28bﶍ\ue58f\ue291\uf193\ue495\uf197\uf599\uee9b", num),
				PdfNamedAction.b("몁\ue183\uef85\uef87\ue289\uf88bﶍ\ue58f\ue291\uf193\ue495\uf197\uf599\uee9b", num),
				PdfNamedAction.b("뮁\uea83\uef85\ue687\uef89ﾋﮍ\ue08f\uf791\ue693ﾕ\uf797\ue899", num),
				PdfNamedAction.b("늁ﺃ\ue385慎\ue589\ue58b\ue08d\uf68f\uf791\ue693ﾕ\uf797\ue899", num),
				PdfNamedAction.b("뎁\ueb83\ue885\ued87\ue389\ue28b\ue88d\uf58f\ue091ﶓ秊\uea97", num),
				PdfNamedAction.b("낁\uf083\uf185\ue787\ue389\ue28b\ue88d\uf58f\ue091ﶓ秊\uea97", num),
				PdfNamedAction.b("놁\uf083\uee85慎\uef89\ue98b\ue78dﺏ\uf491\uf193\ue495\uf197\uf599\uee9b", num),
				PdfNamedAction.b("뚁\ue283\ue985ﶇ\uf889\ue58b\ue08d\uf68f\uf791\ue693ﾕ\uf797\ue899", num),
				PdfNamedAction.b("랁\ue283\uef85ﺇ\uef89\ue58b\ue08d\uf68f\uf791\ue693ﾕ\uf797\ue899", num),
				PdfNamedAction.b("뒁\uf783\uef85\uf087\ue389\ue28b\ue88d\uf58f\ue091ﶓ秊\uea97", num),
				PdfNamedAction.b("떁\uf783\ue385ﺇ\uef89\ue28b\ue78dﺏ\uf491\uf193\ue495\uf197\uf599\uee9b", num),
				PdfNamedAction.b("몁\ue183\uef85\uef87\ue289\uf88b\ue78dﺏ\uf491\uf193\ue495\uf197\uf599\uee9b", num),
				PdfNamedAction.b("뮁\uea83\uef85\ue687\uef89\ue58b\ue08d\uf68f\uf791\ue693ﾕ\uf797\ue899", num),
				PdfNamedAction.b("\ue181\ue783\ue385\ue687ﺉ\ue58b\ue08d\uf68f\uf791\ue693ﾕ\uf797\ue899", num),
				PdfNamedAction.b("ꚁ\ue083\ue985\ue487\ue689\ued8bﲍ憐ﲑ\uf293\uf395\uea97\uf399\uf39b\uec9d", num),
				PdfNamedAction.b("겁\uf483\ue385慎\ue389\ue38b\uea8d憐ﲑ\uf293\uf395\uea97\uf399\uf39b\uec9d", num),
				PdfNamedAction.b("꺁\ue783\ue985\ue587\ue789\ued8b\ue78dﺏ\uf491\uf193\ue495\uf197\uf599\uee9b", num),
				PdfNamedAction.b("쎁얃\ue185慎\ueb89懲\ueb8d\ue38fﾑ\uf593歹\uf497", num),
				PdfNamedAction.b("쎁얃\ue785\ueb87ﾉ\uf88b\ueb8d\ue38fﾑ\uf593歹\uf497", num),
				PdfNamedAction.b("쎁얃\ue585\ue187\uf889\uef8bﮍﶏ\uf491\uf893\uf395\ue097\ue999\uf19bﾝ첟캡", num),
				PdfNamedAction.b("쎁얃\uf285\ue187\ue689\ue88b\ueb8d\ue38fﾑ\uf593歹\uf497", num),
				PdfNamedAction.b("쎁얃\ue285\ue187\uef89ﺋ\ueb8d\ue38fﮑ\ue793\ue595\uf597ﮙ\uf09b\uf29d", num),
				PdfNamedAction.b("쎁얃\uf485\ue187\ue489\ueb8bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("쎁솃입춇黎\ue18b\uef8dﲏﺑ", num),
				PdfNamedAction.b("솁잃\ue585\ued87\uee89\ue58b\ue28dﲏ\uf391\ue793ﮕ聯\uf699\uf09b", num),
				PdfNamedAction.b("잁솃\ue185慎\ueb89懲\ueb8d\ue38fﾑ\uf593歹\uf497", num),
				PdfNamedAction.b("잁솃\ue785\ueb87ﾉ\uf88b\ueb8d\ue38fﾑ\uf593歹\uf497", num),
				PdfNamedAction.b("잁솃\ue585\ue187\uf889\uef8bﮍﶏ\uf491\uf893\uf395\ue097\ue999\uf19bﾝ첟캡", num),
				PdfNamedAction.b("잁솃\ue285\ue187\uef89ﺋ\ueb8d\ue38fﮑ\ue793\ue595\uf597ﮙ\uf09b\uf29d", num),
				PdfNamedAction.b("쮁춃\ue185慎\ueb89懲\ueb8d\ue38fﾑ\uf593歹\uf497", num),
				PdfNamedAction.b("쮁춃\ue785\ueb87ﾉ\uf88b\ueb8d\ue38fﾑ\uf593歹\uf497", num),
				PdfNamedAction.b("쮁춃\ue585\ue187\uf889\uef8bﮍﶏ\uf491\uf893\uf395\ue097\ue999\uf19bﾝ첟캡", num),
				PdfNamedAction.b("쮁춃\ue285\ue187\uef89ﺋ\ueb8d\ue38fﮑ\ue793\ue595\uf597ﮙ\uf09b\uf29d", num),
				PdfNamedAction.b("잁\uf083\uee85춇ﺉ\ue48bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("첁쪃\uf285\ue187\ue689\ue88b\ueb8d\ue38fﾑ\uf593歹\uf497", num),
				PdfNamedAction.b("춁쮃\ue185慎\ueb89懲\ueb8d\ue38fﾑ\uf593歹\uf497", num),
				PdfNamedAction.b("춁쮃\ue785\ueb87ﾉ\uf88b\ueb8d\ue38fﾑ\uf593歹\uf497", num),
				PdfNamedAction.b("춁쮃\ue585\ue187\uf889\uef8bﮍﶏ\uf491\uf893\uf395\ue097\ue999\uf19bﾝ첟캡", num),
				PdfNamedAction.b("춁쮃\uf285\ue187\ue689\ue88b\ueb8d\ue38fﾑ\uf593歹\uf497", num),
				PdfNamedAction.b("춁쮃\ue285\ue187\uef89ﺋ\ueb8d\ue38fﮑ\ue793\ue595\uf597ﮙ\uf09b\uf29d", num),
				PdfNamedAction.b("춁솃즅춇黎\ue18b\uef8dﲏﺑ", num),
				PdfNamedAction.b("춁쮃\uf585\ue487\ueb89ﾋ\ue68d\ue38fﾑ\uf593歹\uf497", num),
				PdfNamedAction.b("힁톃\ue185慎\ueb89懲\ueb8d\ue38fﾑ\uf593歹\uf497", num),
				PdfNamedAction.b("힁톃\ue785\ueb87ﾉ\uf88b\ueb8d\ue38fﾑ\uf593歹\uf497", num),
				PdfNamedAction.b("힁톃\ue585\ue187\uf889\uef8bﮍﶏ\uf491\uf893\uf395\ue097\ue999\uf19bﾝ첟캡", num),
				PdfNamedAction.b("힁톃\ue285\ue187\uef89ﺋ\ueb8d\ue38fﮑ\ue793\ue595\uf597ﮙ\uf09b\uf29d", num),
				PdfNamedAction.b("\udb81\udd83\ue785\ueb87ﾉ\uf88b\ueb8d\ue38fﾑ\uf593歹\uf497", num),
				PdfNamedAction.b("북킃\uee85\ue787\uf889\ue28bﶍﶏ\uf391\uf893歹", num),
				PdfNamedAction.b("\udb81\udd83\ue285\ue187\uef89ﺋ\ueb8d\ue38fﮑ\ue793\ue595\uf597ﮙ\uf09b\uf29d", num),
				PdfNamedAction.b("북뒃뚅릇ꒉ벋뺍ꂏ", num),
				PdfNamedAction.b("북뒃뚅릇ꒉ벋뺍ꆏ", num),
				PdfNamedAction.b("북뒃뚅릇ꒉ벋뺍ꊏ", num),
				PdfNamedAction.b("북뒃뚅릇ꒉ벋뺍ꎏ", num),
				PdfNamedAction.b("ꊁ욃\uea85\ue987\ue989\ue78b", num),
				PdfNamedAction.b("ꊁ욃\ue985\ue487\uee89", num),
				PdfNamedAction.b("ꊁ욃\ue985\ue787\ue189", num),
				PdfNamedAction.b("ꊁ좃\uef85\uef87\ue289\uf88b", num),
				PdfNamedAction.b("ꊁ즃\ue385\uec87\ue389曆\ue38d", num),
				PdfNamedAction.b("ꊁ횃\ue385\uef87ﾉ\ue08b\uef8d\ue28f", num),
				PdfNamedAction.b("ꊁ횃\ue985\ue587\ueb89\ue28b", num),
				PdfNamedAction.b("ꊁ힃\ue385\ue587\ue389\uee8b\ue18dﲏ\uf691", num),
				PdfNamedAction.b("북쪃펅쒇", num),
				PdfNamedAction.b("북첃튅", num),
				PdfNamedAction.b("ꊁ좃삅", num),
				PdfNamedAction.b("ꊁ잃풅", num),
				PdfNamedAction.b("북삃쪅춇", num),
				PdfNamedAction.b("북삃얅릇", num),
				PdfNamedAction.b("북삃얅몇", num),
				PdfNamedAction.b("북삃얅뮇", num),
				PdfNamedAction.b("북삃얅벇", num),
				PdfNamedAction.b("북횃햅", num),
				PdfNamedAction.b("북톃햅", num),
				PdfNamedAction.b("ꎁ릃", num),
				PdfNamedAction.b("북삃쎅쒇", num),
				PdfNamedAction.b("북\ued83\ue885\uee87\ue389\ue28b\ue78d\ue48f\ueb91", num),
				PdfNamedAction.b("뺁릃", num),
				PdfNamedAction.b("벁릃", num),
				PdfNamedAction.b("북\uf483\ue785慎ﺉ\ue58b\uef8dﲏ\uf691ﶓ\uf095ﺗ", num),
				PdfNamedAction.b("북\uf783\uf385\ue587\ue789\ued8b揄憐\ufd91望", num),
				PdfNamedAction.b("嬨\uf483\uf485\ue787\uee89曆\ued8d\ue48f", num),
				PdfNamedAction.b("북\uf483\uef85", num),
				PdfNamedAction.b("북\ued83\ue885ﲇ\uef89\ueb8bﲍ\uf18fﺑ", num),
				PdfNamedAction.b("북쮃\ueb85\ued87\ued89\ued8b", num),
				PdfNamedAction.b("북\uf683\ue785\uec87\ue389\uef8b\uef8dﲏ", num),
				PdfNamedAction.b("ﲁ릃", num),
				PdfNamedAction.b("북삃\ue385\ue487ﺉ\ued8b", num),
				PdfNamedAction.b("ꊁ\uea83\ue485ﮇ憎\ued8b\ued8d\uf58f", num),
				PdfNamedAction.b("북\ue883\ue985\uf287\uef89\ue28b\ue98d\uf58f", num),
				PdfNamedAction.b("북\ue583\uf685\uf887\ue689\ue98b", num)
			};
			FontSupport.type1CExpertCharset = new int[]
			{
				1, 229, 230, 231, 232, 233, 234, 235, 236, 237,
				238, 13, 14, 15, 99, 239, 240, 241, 242, 243,
				244, 245, 246, 247, 248, 27, 28, 249, 250, 251,
				252, 253, 254, 255, 256, 257, 258, 259, 260, 261,
				262, 263, 264, 265, 266, 109, 110, 267, 268, 269,
				270, 271, 272, 273, 274, 275, 276, 277, 278, 279,
				280, 281, 282, 283, 284, 285, 286, 287, 288, 289,
				290, 291, 292, 293, 294, 295, 296, 297, 298, 299,
				300, 301, 302, 303, 304, 305, 306, 307, 308, 309,
				310, 311, 312, 313, 314, 315, 316, 317, 318, 158,
				155, 163, 319, 320, 321, 322, 323, 324, 325, 326,
				150, 164, 169, 327, 328, 329, 330, 331, 332, 333,
				334, 335, 336, 337, 338, 339, 340, 341, 342, 343,
				344, 345, 346, 347, 348, 349, 350, 351, 352, 353,
				354, 355, 356, 357, 358, 359, 360, 361, 362, 363,
				364, 365, 366, 367, 368, 369, 370, 371, 372, 373,
				374, 375, 376, 377, 378
			};
			FontSupport.type1CExpertSubCharset = new int[]
			{
				1, 231, 232, 235, 236, 237, 238, 13, 14, 15,
				99, 239, 240, 241, 242, 243, 244, 245, 246, 247,
				248, 27, 28, 249, 250, 251, 253, 254, 255, 256,
				257, 258, 259, 260, 261, 262, 263, 264, 265, 266,
				109, 110, 267, 268, 269, 270, 272, 300, 301, 302,
				305, 314, 315, 158, 155, 163, 320, 321, 322, 323,
				324, 325, 326, 150, 164, 169, 327, 328, 329, 330,
				331, 332, 333, 334, 335, 336, 337, 338, 339, 340,
				341, 342, 343, 344, 345, 346
			};
			FontSupport.macExtras = new string[]
			{
				PdfNamedAction.b("첁톃쪅", num),
				PdfNamedAction.b("쪁킃", num),
				PdfNamedAction.b("캁슃", num),
				PdfNamedAction.b("솁횃", num),
				PdfNamedAction.b("욁좃쎅", num),
				PdfNamedAction.b("욁잃랅", num),
				PdfNamedAction.b("욁잃뒅", num),
				PdfNamedAction.b("욁잃떅", num),
				PdfNamedAction.b("욁잃늅", num),
				PdfNamedAction.b("킁힃", num),
				PdfNamedAction.b("힁힃", num),
				PdfNamedAction.b("\uec81\ueb83\uf285\ued87ﮉ曆\uef8dﲏ", num),
				PdfNamedAction.b("욁솃쪅", num),
				PdfNamedAction.b("\ueb81\uea83\ue085\ue187\ue489\ue58b揄\ue98f", num),
				PdfNamedAction.b("\uee81\ue183\uf585ﮇ\uef89ﶋﮍ\uf18fﺑ", num),
				PdfNamedAction.b("\ue581\uf683\ue385\ue987ﺉ\ue98bﲍ\uf58f\ue391\ue193\uf795\uf497", num),
				PdfNamedAction.b("\uf281\ue583\uf485ﲇ\ue389\ued8b\ue28d\uf48fﮑ\uf293\uf095", num),
				PdfNamedAction.b("\uf181\uf183\ueb85\ue587\ueb89\uf88b\ue78dﾏﲑ", num),
				PdfNamedAction.b("\uf281\uf683\ue985\uec87ﾉ\uef8b揄", num),
				PdfNamedAction.b("\uf281\ued83", num),
				PdfNamedAction.b("\ueb81\uea83\uf285\ued87\ued89ﺋ\uef8dﲏ", num),
				PdfNamedAction.b("춁\ue983\ue385\uef87\ueb89", num),
				PdfNamedAction.b("\uf081\ue583\ue285\ue187\ue989\ued8b\ue28d", num),
				PdfNamedAction.b("\ue381\uf483\uf685慎\ue589\uf48b\ueb8d\ue18f\ue791\uf593歹", num),
				PdfNamedAction.b("욁\ue183\uea85ﲇ\ueb89", num),
				PdfNamedAction.b("\uec81\ue683\uf585\uf887\ueb89\uef8b\ueb8d", num),
				PdfNamedAction.b("\uee81\ueb83ﲅ\ued87\ue489\ueb8b\ueb8d", num),
				PdfNamedAction.b("\ue381\uf483\uf685\ue487\uef89", num)
			};
			FontSupport.macRomanEncoding = new int[]
			{
				391, 154, 167, 140, 146, 192, 221, 197, 226, 392,
				393, 157, 162, 394, 199, 228, 395, 396, 397, 398,
				399, 155, 158, 150, 163, 169, 164, 160, 166, 168,
				400, 401, 1, 2, 3, 4, 5, 6, 7, 104,
				9, 10, 11, 12, 13, 14, 15, 16, 17, 18,
				19, 20, 21, 22, 23, 24, 25, 26, 27, 28,
				29, 30, 31, 32, 33, 34, 35, 36, 37, 38,
				39, 40, 41, 42, 43, 44, 45, 46, 47, 48,
				49, 50, 51, 52, 53, 54, 55, 56, 57, 58,
				59, 60, 61, 62, 63, 64, 124, 66, 67, 68,
				69, 70, 71, 72, 73, 74, 75, 76, 77, 78,
				79, 80, 81, 82, 83, 84, 85, 86, 87, 88,
				89, 90, 91, 92, 93, 94, 95, 403, 173, 175,
				177, 178, 186, 189, 195, 200, 203, 201, 202, 205,
				204, 206, 207, 210, 208, 209, 211, 214, 212, 213,
				215, 216, 219, 217, 218, 220, 222, 225, 223, 224,
				112, 161, 97, 98, 102, 116, 115, 149, 165, 170,
				153, 125, 131, 402, 138, 141, 404, 156, 405, 406,
				100, 152, 407, 408, 409, 410, 411, 139, 143, 412,
				144, 147, 123, 96, 151, 413, 101, 414, 415, 106,
				120, 121, 416, 174, 176, 191, 142, 148, 111, 137,
				105, 119, 65, 8, 159, 417, 227, 198, 99, 103,
				107, 108, 109, 110, 113, 114, 117, 118, 122, 172,
				179, 171, 180, 181, 182, 183, 184, 185, 187, 188,
				418, 190, 193, 194, 196, 145, 126, 127, 128, 129,
				130, 132, 133, 134, 135, 136
			};
			FontSupport.isoLatin1Encoding = new int[]
			{
				0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 0, 1, 2, 3, 4, 5, 6, 7, 8,
				9, 10, 11, 12, 13, 166, 15, 16, 17, 18,
				19, 20, 21, 22, 23, 24, 25, 26, 27, 28,
				29, 30, 31, 32, 33, 34, 35, 36, 37, 38,
				39, 40, 41, 42, 43, 44, 45, 46, 47, 48,
				49, 50, 51, 52, 53, 54, 55, 56, 57, 58,
				59, 60, 61, 62, 63, 64, 65, 66, 67, 68,
				69, 70, 71, 72, 73, 74, 75, 76, 77, 78,
				79, 80, 81, 82, 83, 84, 85, 86, 87, 88,
				89, 90, 91, 92, 93, 94, 95, 0, 0, 0,
				0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 0, 0, 0, 145, 124, 125, 126, 127, 128,
				129, 130, 131, 0, 132, 133, 0, 134, 135, 136,
				1, 96, 97, 98, 103, 100, 160, 102, 131, 170,
				139, 106, 151, 14, 165, 128, 161, 156, 164, 169,
				125, 152, 115, 114, 133, 150, 143, 120, 158, 155,
				163, 123, 174, 171, 172, 176, 173, 175, 138, 177,
				181, 178, 179, 180, 185, 182, 183, 184, 154, 186,
				190, 187, 188, 191, 189, 168, 141, 196, 193, 194,
				195, 197, 157, 149, 203, 200, 201, 205, 202, 204,
				144, 206, 210, 207, 208, 209, 214, 211, 212, 213,
				167, 215, 219, 216, 217, 220, 218, 159, 147, 225,
				222, 223, 224, 226, 162, 227
			};
			FontSupport.winAnsiEncoding = new int[]
			{
				124, 125, 126, 127, 128, 129, 130, 131, 132, 133,
				134, 135, 136, 145, 0, 0, 0, 0, 0, 0,
				0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 0, 1, 2, 3, 4, 5, 6, 7, 8,
				9, 10, 11, 12, 13, 14, 15, 16, 17, 18,
				19, 20, 21, 22, 23, 24, 25, 26, 27, 28,
				29, 30, 31, 32, 33, 34, 35, 36, 37, 38,
				39, 40, 41, 42, 43, 44, 45, 46, 47, 48,
				49, 50, 51, 52, 53, 54, 55, 56, 57, 58,
				59, 60, 61, 62, 63, 64, 65, 66, 67, 68,
				69, 70, 71, 72, 73, 74, 75, 76, 77, 78,
				79, 80, 81, 82, 83, 84, 85, 86, 87, 88,
				89, 90, 91, 92, 93, 94, 95, 0, 0, 0,
				117, 101, 118, 121, 112, 113, 0, 122, 192, 107,
				142, 0, 0, 0, 0, 65, 8, 105, 119, 116,
				111, 137, 0, 153, 221, 108, 148, 0, 0, 198,
				1, 96, 97, 98, 103, 100, 160, 102, 131, 170,
				139, 106, 151, 14, 165, 128, 161, 156, 164, 169,
				125, 152, 115, 114, 133, 150, 143, 120, 158, 155,
				163, 123, 174, 171, 172, 176, 173, 175, 138, 177,
				181, 178, 179, 180, 185, 182, 183, 184, 154, 186,
				190, 187, 188, 191, 189, 168, 141, 196, 193, 194,
				195, 197, 157, 149, 203, 200, 201, 205, 202, 204,
				144, 206, 210, 207, 208, 209, 214, 211, 212, 213,
				167, 215, 219, 216, 217, 220, 218, 159, 147, 225,
				222, 223, 224, 226, 162, 227
			};
			FontSupport.standardEncoding = new int[]
			{
				0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 0, 1, 2, 3, 4, 5, 6, 7, 8,
				9, 10, 11, 12, 13, 14, 15, 16, 17, 18,
				19, 20, 21, 22, 23, 24, 25, 26, 27, 28,
				29, 30, 31, 32, 33, 34, 35, 36, 37, 38,
				39, 40, 41, 42, 43, 44, 45, 46, 47, 48,
				49, 50, 51, 52, 53, 54, 55, 56, 57, 58,
				59, 60, 61, 62, 63, 64, 65, 66, 67, 68,
				69, 70, 71, 72, 73, 74, 75, 76, 77, 78,
				79, 80, 81, 82, 83, 84, 85, 86, 87, 88,
				89, 90, 91, 92, 93, 94, 95, 0, 0, 0,
				0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 96, 97, 98, 99, 100, 101, 102, 103, 104,
				105, 106, 107, 108, 109, 110, 0, 111, 112, 113,
				114, 0, 115, 116, 117, 118, 119, 120, 121, 122,
				0, 123, 0, 124, 125, 126, 127, 128, 129, 130,
				131, 0, 132, 133, 0, 134, 135, 136, 137, 0,
				0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 0, 0, 0, 0, 138, 0, 139, 0, 0,
				0, 0, 140, 141, 142, 143, 0, 0, 0, 0,
				0, 144, 0, 0, 0, 145, 0, 0, 146, 147,
				148, 149, 0, 0, 0, 0
			};
		}

		// Token: 0x04005692 RID: 22162
		private bool \u2593\u00A5\u0086\u0095;

		// Token: 0x04005693 RID: 22163
		public static readonly string[] stdNames;

		// Token: 0x04005694 RID: 22164
		internal static readonly string[] ᜀ;

		// Token: 0x04005695 RID: 22165
		public static readonly int[] type1CExpertCharset;

		// Token: 0x04005696 RID: 22166
		public static readonly int[] type1CExpertSubCharset;

		// Token: 0x04005697 RID: 22167
		public static readonly string[] macExtras;

		// Token: 0x04005698 RID: 22168
		private string[] \u2460\u009E\u008E\u0098;

		// Token: 0x04005699 RID: 22169
		public static readonly int[] macRomanEncoding;

		// Token: 0x0400569A RID: 22170
		public static readonly int[] isoLatin1Encoding;

		// Token: 0x0400569B RID: 22171
		public static readonly int[] winAnsiEncoding;

		// Token: 0x0400569C RID: 22172
		public static readonly int[] standardEncoding;
	}
}
