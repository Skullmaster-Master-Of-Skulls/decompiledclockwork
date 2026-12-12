using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

// Token: 0x020007B7 RID: 1975
internal sealed class spr\u1A7A
{
	// Token: 0x06003CA8 RID: 15528 RVA: 0x00319858 File Offset: 0x00318858
	internal static spr\u1C3E ᜀ(PdfCjkFontFamily A_0, PdfFontStyle A_1, sprᦂ A_2)
	{
		spr\u1C3E spr_u1C3E;
		for (;;)
		{
			spr_u1C3E = new spr\u1C3E();
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return spr_u1C3E;
				case 1:
					switch (A_0)
					{
					case PdfCjkFontFamily.HeiseiKakuGothicW5:
						spr\u1A7A.ᜀ(spr_u1C3E, A_1, A_0, A_2);
						num = 7;
						continue;
					case PdfCjkFontFamily.HeiseiMinchoW3:
						spr\u1A7A.ᜄ(spr_u1C3E, A_0, A_2);
						num = 3;
						continue;
					case PdfCjkFontFamily.HanyangSystemsGothicMedium:
						spr\u1A7A.ᜁ(spr_u1C3E, A_0, A_2);
						num = 6;
						continue;
					case PdfCjkFontFamily.HanyangSystemsShinMyeongJoMedium:
						spr\u1A7A.ᜅ(spr_u1C3E, A_0, A_2);
						num = 4;
						continue;
					case PdfCjkFontFamily.MonotypeHeiMedium:
						spr\u1A7A.ᜂ(spr_u1C3E, A_0, A_2);
						num = 8;
						continue;
					case PdfCjkFontFamily.MonotypeSungLight:
						spr\u1A7A.ᜆ(spr_u1C3E, A_0, A_2);
						num = 5;
						continue;
					case PdfCjkFontFamily.SinoTypeSongLight:
						spr\u1A7A.ᜃ(spr_u1C3E, A_0, A_2);
						num = 2;
						continue;
					}
					goto IL_0062;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0062;
					default:
						goto IL_00E5;
					}
					break;
				case 3:
					goto IL_009F;
				case 4:
					return spr_u1C3E;
				case 5:
					return spr_u1C3E;
				case 6:
					goto IL_00B7;
				case 7:
					return spr_u1C3E;
				case 8:
					goto IL_007F;
				case 9:
					num = 0;
					continue;
				}
				break;
				IL_0062:
				num = 9;
			}
		}
		IL_007F:
		if (true)
		{
		}
		IL_009F:
		IL_00B7:
		return spr_u1C3E;
		IL_00E5:
		if (false)
		{
		}
		return spr_u1C3E;
	}

	// Token: 0x06003CA9 RID: 15529 RVA: 0x003199AC File Offset: 0x003189AC
	private static void ᜆ(spr\u1C3E A_0, PdfCjkFontFamily A_1, sprᦂ A_2)
	{
		int num = 6;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		Rectangle rectangle = new Rectangle(-160, -249, 1175, 1137);
		spr\u1A7A.ᜀ(A_0, rectangle);
		spr\u1A7A.ᜀ(A_0, A_1, A_2);
		spr\u22BC spr_u22BC = new spr\u22BC(93);
		A_0.ᜀ(PdfNamedAction.b("힃\uf285\ued87\ue789\uda8b", num), spr_u22BC);
		A_0.ᜀ(PdfNamedAction.b("힃\uf285\ued87\ue789쒋", num), spr_u22BC);
		spr\u22BC spr_u22BC2 = new spr\u22BC(1000);
		A_0.ᜀ(PdfNamedAction.b("얃\uf085\uef87\udd89\ue58b\uea8d\ue48f晴", num), spr_u22BC2);
		A_0.ᜀ(PdfNamedAction.b("즃\ue785\uf087\udd89\ue58b\uea8d\ue48f晴", num), spr_u22BC2);
		A_0.ᜀ(PdfNamedAction.b("잃\ue785\uf887슉\ue98b\ue78d\uf78f晴\ue093", num), new spr\u22BC(880));
		A_0.ᜀ(PdfNamedAction.b("\udc83캅\ued87\ue389\ueb8b\ue68d\ue48f", num), new spr\u22BC(616));
		A_0.ᜀ(PdfNamedAction.b("좃\ue385\ue987\uee89\ue58b\ue08d\uf78f", num), new spr\u22BC(250));
	}

	// Token: 0x06003CAA RID: 15530 RVA: 0x00319ADC File Offset: 0x00318ADC
	private static void ᜀ(spr\u1C3E A_0, PdfFontStyle A_1, PdfCjkFontFamily A_2, sprᦂ A_3)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			for (;;)
			{
				Rectangle rectangle = new Rectangle(-92, -250, 1102, 1172);
				Rectangle rectangle2 = new Rectangle(-92, -250, 1102, 1932);
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						spr\u1A7A.ᜀ(A_0, rectangle);
						num2 = 3;
						continue;
					case 1:
						if ((A_1 & (PdfFontStyle.Bold | PdfFontStyle.Italic)) != PdfFontStyle.Italic)
						{
							goto IL_006F;
						}
						spr\u1A7A.ᜀ(A_0, rectangle2);
						num2 = 2;
						continue;
					case 2:
						goto IL_008A;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006F;
						default:
							goto IL_00B5;
						}
						break;
					}
					break;
					IL_006F:
					num2 = 0;
				}
			}
			IL_008A:
			goto IL_00CF;
			IL_00B5:
			if (true)
			{
			}
			if (false)
			{
			}
			IL_00CF:
			spr\u1A7A.ᜀ(A_0, A_2, A_3);
			spr\u22BC spr_u22BC = new spr\u22BC(93);
			A_0.ᜀ(PdfNamedAction.b("킂\uf184\ue286\ue488\udd8a", num), spr_u22BC);
			A_0.ᜀ(PdfNamedAction.b("킂\uf184\ue286\ue488쎊", num), spr_u22BC);
			spr\u22BC spr_u22BC2 = new spr\u22BC(1000);
			A_0.ᜀ(PdfNamedAction.b("슂\uf384\ue086\ude88\ue28a\ue98cﮎ戀", num), new spr\u22BC(689));
			A_0.ᜀ(PdfNamedAction.b("캂\ue484ﾆ\ude88\ue28a\ue98cﮎ戀", num), spr_u22BC2);
			A_0.ᜀ(PdfNamedAction.b("삂\ue484\uf786솈\uee8a\ue48c\ue88e戀\ue792", num), new spr\u22BC(718));
			A_0.ᜀ(PdfNamedAction.b("\udb82춄\ue286\ue088\uec8a\ue58cﮎ", num), new spr\u22BC(500));
			A_0.ᜀ(PdfNamedAction.b("쾂\ue084\ue686\ued88\ue28a\ue38c\ue88e", num), new spr\u22BC(250));
			return;
		}
		}
	}

	// Token: 0x06003CAB RID: 15531 RVA: 0x00319C8C File Offset: 0x00318C8C
	private static void ᜅ(spr\u1C3E A_0, PdfCjkFontFamily A_1, sprᦂ A_2)
	{
		int num = 0;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		Rectangle rectangle = new Rectangle(0, -148, 1001, 1028);
		spr\u1A7A.ᜀ(A_0, rectangle);
		spr\u1A7A.ᜀ(A_0, A_1, A_2);
		spr\u22BC spr_u22BC = new spr\u22BC(93);
		A_0.ᜀ(PdfNamedAction.b("\u2d7d\uf47f\ue781\ue983킅", num), spr_u22BC);
		A_0.ᜀ(PdfNamedAction.b("\u2d7d\uf47f\ue781\ue983캅", num), spr_u22BC);
		spr\u22BC spr_u22BC2 = new spr\u22BC(1000);
		A_0.ᜀ(PdfNamedAction.b("㽽\uf67f\ue581펃\uef85\uec87ﺉ\ue48b", num), spr_u22BC2);
		A_0.ᜀ(PdfNamedAction.b("㍽\ue17f嬨펃\uef85\uec87ﺉ\ue48b", num), spr_u22BC2);
		A_0.ᜀ(PdfNamedAction.b("㵽\ue17f\uf281첃\ue385\ue187\ued89\ue48b揄", num), new spr\u22BC(880));
		A_0.ᜀ(PdfNamedAction.b("♽졿\ue781\ued83\ue185\ue087ﺉ", num), new spr\u22BC(616));
		A_0.ᜀ(PdfNamedAction.b("㉽\ue57f\ue381\ue083\uef85\ue687\ued89", num), new spr\u22BC(250));
	}

	// Token: 0x06003CAC RID: 15532 RVA: 0x00319DB8 File Offset: 0x00318DB8
	private static void ᜄ(spr\u1C3E A_0, PdfCjkFontFamily A_1, sprᦂ A_2)
	{
		int num = 1;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		Rectangle rectangle = new Rectangle(-123, -257, 1124, 1167);
		spr\u1A7A.ᜀ(A_0, rectangle);
		spr\u1A7A.ᜀ(A_0, A_1, A_2);
		spr\u22BC spr_u22BC = new spr\u22BC(93);
		A_0.ᜀ(PdfNamedAction.b("Ȿ\uf580\ue682\ue884톆", num), spr_u22BC);
		A_0.ᜀ(PdfNamedAction.b("Ȿ\uf580\ue682\ue884쾆", num), spr_u22BC);
		spr\u22BC spr_u22BC2 = new spr\u22BC(1000);
		A_0.ᜀ(PdfNamedAction.b("㹾\uf780\ue482튄\uee86\ued88ﾊ\ue58c", num), new spr\u22BC(702));
		A_0.ᜀ(PdfNamedAction.b("㉾\ue080ﮂ튄\uee86\ued88ﾊ\ue58c", num), spr_u22BC2);
		A_0.ᜀ(PdfNamedAction.b("㱾\ue080\uf382춄\ue286\ue088\uec8a\ue58cﮎ", num), new spr\u22BC(718));
		A_0.ᜀ(PdfNamedAction.b("❾즀\ue682\uec84\ue086\ue188ﾊ", num), new spr\u22BC(500));
		A_0.ᜀ(PdfNamedAction.b("㍾\ue480\ue282\ue184\uee86\ue788\uec8a", num), new spr\u22BC(250));
	}

	// Token: 0x06003CAD RID: 15533 RVA: 0x00319EF0 File Offset: 0x00318EF0
	private static void ᜃ(spr\u1C3E A_0, PdfCjkFontFamily A_1, sprᦂ A_2)
	{
		int num = 8;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		Rectangle rectangle = new Rectangle(-25, -254, 1025, 1134);
		spr\u1A7A.ᜀ(A_0, rectangle);
		spr\u1A7A.ᜀ(A_0, A_1, A_2);
		spr\u22BC spr_u22BC = new spr\u22BC(93);
		A_0.ᜀ(PdfNamedAction.b("햅ﲇ\uef89\ue18b\ud88d", num), spr_u22BC);
		A_0.ᜀ(PdfNamedAction.b("햅ﲇ\uef89\ue18b욍", num), spr_u22BC);
		spr\u22BC spr_u22BC2 = new spr\u22BC(1000);
		A_0.ᜀ(PdfNamedAction.b("입ﺇ\ued89\udb8b\ue78d\uf48f\ue691ﲓ", num), spr_u22BC2);
		A_0.ᜀ(PdfNamedAction.b("쮅\ue987\uf289\udb8b\ue78d\uf48f\ue691ﲓ", num), spr_u22BC2);
		A_0.ᜀ(PdfNamedAction.b("얅\ue987憎쒋\ueb8d憐\uf591ﲓ\ue295", num), new spr\u22BC(880));
		A_0.ᜀ(PdfNamedAction.b("\ude85삇\uef89\ue58b\ue98d\uf88f\ue691", num), new spr\u22BC(616));
		A_0.ᜀ(PdfNamedAction.b("쪅\ued87\ueb89\ue88b\ue78dﺏ\uf591", num), new spr\u22BC(250));
	}

	// Token: 0x06003CAE RID: 15534 RVA: 0x0031A01C File Offset: 0x0031901C
	private static void ᜂ(spr\u1C3E A_0, PdfCjkFontFamily A_1, sprᦂ A_2)
	{
		int num = 7;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		Rectangle rectangle = new Rectangle(-45, -250, 1060, 1137);
		spr\u1A7A.ᜀ(A_0, rectangle);
		spr\u1A7A.ᜀ(A_0, A_1, A_2);
		spr\u22BC spr_u22BC = new spr\u22BC(93);
		A_0.ᜀ(PdfNamedAction.b("횄\uf386\uec88\ue68a\udb8c", num), spr_u22BC);
		A_0.ᜀ(PdfNamedAction.b("횄\uf386\uec88\ue68a얌", num), spr_u22BC);
		spr\u22BC spr_u22BC2 = new spr\u22BC(1000);
		A_0.ᜀ(PdfNamedAction.b("쒄\uf186\uee88\udc8a\ue48c\ueb8e\ue590ﮒ", num), spr_u22BC2);
		A_0.ᜀ(PdfNamedAction.b("좄\ue686\uf188\udc8a\ue48c\ueb8e\ue590ﮒ", num), spr_u22BC2);
		A_0.ᜀ(PdfNamedAction.b("욄\ue686麗쎊\ue88c\ue68e\uf690ﮒ\ue194", num), new spr\u22BC(880));
		A_0.ᜀ(PdfNamedAction.b("\udd84쾆\uec88\ue28a\uea8c\ue78e\ue590", num), new spr\u22BC(616));
		A_0.ᜀ(PdfNamedAction.b("즄\ue286\ue888\uef8a\ue48c\ue18e\uf690", num), new spr\u22BC(250));
	}

	// Token: 0x06003CAF RID: 15535 RVA: 0x0031A148 File Offset: 0x00319148
	private static void ᜁ(spr\u1C3E A_0, PdfCjkFontFamily A_1, sprᦂ A_2)
	{
		int num = 18;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		Rectangle rectangle = new Rectangle(-6, -145, 1009, 1025);
		spr\u1A7A.ᜀ(A_0, rectangle);
		spr\u1A7A.ᜀ(A_0, A_1, A_2);
		A_0.ᜀ(PdfNamedAction.b("횏ﺑ\uf593\uf195\ueb97", num), new spr\u22BC(4));
		spr\u22BC spr_u22BC = new spr\u22BC(93);
		A_0.ᜀ(PdfNamedAction.b("쎏\ue691\uf193ﮕ캗", num), spr_u22BC);
		A_0.ᜀ(PdfNamedAction.b("쎏\ue691\uf193ﮕ킗", num), spr_u22BC);
		spr\u22BC spr_u22BC2 = new spr\u22BC(1000);
		A_0.ᜀ(PdfNamedAction.b("톏\ue491\uf393솕\uf197ﺙ\ue89b\uf69d", num), spr_u22BC2);
		A_0.ᜀ(PdfNamedAction.b("\udd8f\uf391\uec93솕\uf197ﺙ\ue89b\uf69d", num), spr_u22BC2);
		A_0.ᜀ(PdfNamedAction.b("펏\uf391\ue493\ude95ﶗ\uf399ﮛ\uf69d풟", num), new spr\u22BC(880));
		A_0.ᜀ(PdfNamedAction.b("좏\uda91\uf193ﾕﾗ\uf299\ue89b", num), new spr\u22BC(616));
		A_0.ᜀ(PdfNamedAction.b("\udc8f\uf791\uf593\uf295\uf197\uf499ﮛ", num), new spr\u22BC(250));
	}

	// Token: 0x06003CB0 RID: 15536 RVA: 0x0031A290 File Offset: 0x00319290
	private static void ᜀ(spr\u1C3E A_0, PdfCjkFontFamily A_1, sprᦂ A_2)
	{
		int num = 0;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		A_0.ᜀ(PdfNamedAction.b("㡽\uef7f\uec81\uf083종\ue987\ue789\ue98b", num), new spr\u2017(A_2.ᜄ));
		A_0.ᜀ(PdfNamedAction.b("⩽勵\uf281\ue183", num), new spr\u2017(PdfNamedAction.b("㡽\uef7f\uec81\uf083슅\ued87黎\uef8bﲍ憐\ue291\ue093秊\uea97", num)));
		A_0.ᜀ(PdfNamedAction.b("㝽\uf47f\ue381\ue883\uef85\ueb87쮉\ue28b\ue98dﲏ\uf791", num), new spr\u22BC(0));
		A_0.ᜀ(PdfNamedAction.b("㍽\ue97f\uf181\uf783\uef85\ue687\ued89\udb8b\ue78d\uf48f\ue691ﲓ", num), new spr\u22BC((A_2.ᜁ() as spr\u1AEF).ᜂ()));
		A_0.ᜀ(PdfNamedAction.b("㽽\uf37f\ue181\ue183\ue885ﲇ", num), new spr\u22BC(A_2.ᜀ));
		A_0.ᜀ(PdfNamedAction.b("㩽\ue57f\uf181\ue783\ue385\ue687ﺉ", num), new spr\u22BC(A_2.ᜁ));
		spr\u1A7A.ᜀ(A_0, A_1);
	}

	// Token: 0x06003CB1 RID: 15537 RVA: 0x0031A3A4 File Offset: 0x003193A4
	private static void ᜀ(spr\u1C3E A_0, PdfCjkFontFamily A_1)
	{
		int num = 16;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_006D:
			num2 = 1;
			break;
		default:
			if (false)
			{
			}
			goto IL_0039;
		}
		for (;;)
		{
			IL_0027:
			switch (num2)
			{
			case 0:
				switch (A_1)
				{
				case PdfCjkFontFamily.HeiseiKakuGothicW5:
				case PdfCjkFontFamily.HanyangSystemsGothicMedium:
				case PdfCjkFontFamily.MonotypeHeiMedium:
					goto IL_008A;
				case PdfCjkFontFamily.HeiseiMinchoW3:
				case PdfCjkFontFamily.HanyangSystemsShinMyeongJoMedium:
				case PdfCjkFontFamily.MonotypeSungLight:
				case PdfCjkFontFamily.SinoTypeSongLight:
					goto IL_006F;
				default:
					num2 = 2;
					continue;
				}
				break;
			case 1:
				goto IL_00B8;
			case 2:
				goto IL_006D;
			}
			goto IL_0039;
		}
		IL_006F:
		A_0.ᜀ(PdfNamedAction.b("좍ﲏ\uf391\uf393\ue595", num), new spr\u22BC(6));
		return;
		IL_008A:
		if (true)
		{
		}
		A_0.ᜀ(PdfNamedAction.b("좍ﲏ\uf391\uf393\ue595", num), new spr\u22BC(4));
		return;
		IL_00B8:
		throw new ArgumentException(PdfNamedAction.b("\udb8dﺏ\ue191\ue193\ue695\ue897\uf599\uee9b\uea9d얟욡蒣삥잧쒩\ud8ab躭횯펱\ud9b3\udfb5풷쎹蚻麽", num) + A_1, PdfNamedAction.b("\ue88dﾏﲑ\ue093킕聯\uf799\uf59b\uf29d\ud99f", num));
		IL_0039:
		num2 = 0;
		goto IL_0027;
	}

	// Token: 0x06003CB2 RID: 15538 RVA: 0x0031A4A4 File Offset: 0x003194A4
	private static void ᜀ(spr\u1C3E A_0, Rectangle A_1)
	{
		int num = 10;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		A_0.ᜀ(PdfNamedAction.b("캇\ue589\ue28b揄튏킑ﮓ\uee95", num), spr\u2077.ᜀ(A_1));
	}
}
