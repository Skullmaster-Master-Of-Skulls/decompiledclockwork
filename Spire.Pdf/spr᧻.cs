using System;
using System.Drawing.Drawing2D;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x02000B96 RID: 2966
internal class spr\u19FB
{
	// Token: 0x06005CB3 RID: 23731 RVA: 0x004A0730 File Offset: 0x0049F730
	internal static bool ᜀ(spr\u24B4 A_0, spr\u1AAE A_1, spr\u1B70 A_2)
	{
		int num = 14;
		for (;;)
		{
			spr\u1D9E spr_u1D9E = new spr\u1D9E();
			string text = spr_u1D9E.ᜁ(A_2);
			int num2 = 11;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_2.ᜆ().ᜄ() == LineJoin.MiterClipped)
					{
						num2 = 10;
						continue;
					}
					goto IL_035E;
				case 1:
					goto IL_00CD;
				case 2:
					A_0.ᜅ(PdfNamedAction.b("쾋\ue28d憐\ue291", num), spr_u1D9E.ᜁ(A_2.ᜇ()));
					num2 = 1;
					continue;
				case 3:
					if (true)
					{
					}
					spr\u19FB.ᜀ(A_0, A_1, A_2.ᜅ());
					num2 = 20;
					continue;
				case 4:
					if (A_2.ᜇ() != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_030D;
				case 5:
					if (A_2.ᜆ() != null)
					{
						num2 = 15;
						continue;
					}
					goto IL_03CE;
				case 6:
					A_0.ᜀ(PdfNamedAction.b("\ude8b\ueb8dﺏ\uf691\uf193\ue495첗\ue899ﶛ\uf09d펟쒡쮣풥얧", num), A_2.ᜂ());
					num2 = 23;
					continue;
				case 7:
					spr\u19FB.ᜀ(A_0, A_1, A_2.ᜆ());
					num2 = 19;
					continue;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00CD;
					default:
						if (false)
						{
						}
						A_0.ᜀ(PdfNamedAction.b("\udf8b揄\ue28f\ufd91ﾓ\uf395\udc97ﮙ\uef9b\uf69d\uef9f쒡슣향춧\udea9", num), A_2.ᜆ().ᜂ());
						A_0.ᜅ(PdfNamedAction.b("\udf8b揄\ue28f\ufd91ﾓ\uf395\udc97ﮙ\uef9b\uf69d\ue39f쎡풣", num), spr\u25E2.ᜀ(A_2.ᜆ().ᜇ()));
						A_0.ᜅ(PdfNamedAction.b("\udf8b揄\ue28f\ufd91ﾓ\uf395\udc97ﮙ\uef9b\uf69d\ue19f킡횣장톧", num), spr\u19FB.ᜀ(A_2.ᜆ().ᜋ()));
						num2 = 16;
						continue;
					}
					break;
				case 9:
					if (spr\u25FD.ᜀ(A_2.ᜂ(), null))
					{
						num2 = 6;
						continue;
					}
					goto IL_01C9;
				case 10:
					goto IL_0330;
				case 11:
					if (!spr\u1CC6.ᜋ(text))
					{
						num2 = 17;
						continue;
					}
					A_0.ᜉ(PdfNamedAction.b("\udc8b\uef8d\ue48f晴", num));
					num2 = 5;
					continue;
				case 12:
					if (A_2.ᜆ().ᜄ() != LineJoin.Miter)
					{
						num2 = 22;
						continue;
					}
					goto IL_0330;
				case 13:
					if (A_2.ᜅ() != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_02E7;
				case 14:
					goto IL_035E;
				case 15:
					A_0.ᜀ(PdfNamedAction.b("\udf8b揄\ue28f\ufd91ﾓ\uf395첗\uf299\uf59bﶝ쮟첡솣향\udba7", num), A_2.ᜆ().ᜀ());
					A_0.ᜅ(PdfNamedAction.b("\udf8b揄\ue28f\ufd91ﾓ\uf395풗\uf399\uf29bﮝ\uea9f춡춣좥", num), spr\u25E2.ᜀ(A_2.ᜆ().ᜄ()));
					num2 = 12;
					continue;
				case 16:
					goto IL_03CE;
				case 17:
					return false;
				case 18:
					if (A_2.ᜆ().ᜍ() != DashStyle.Solid)
					{
						num2 = 8;
						continue;
					}
					goto IL_03CE;
				case 19:
					return true;
				case 20:
					goto IL_02E7;
				case 21:
					if (A_2.ᜆ() != null)
					{
						num2 = 7;
						continue;
					}
					return true;
				case 22:
					num2 = 0;
					continue;
				case 23:
					goto IL_01C9;
				}
				break;
				IL_01C9:
				A_0.ᜅ(PdfNamedAction.b("좋\uef8d\ue48f\uf391", num), text);
				num2 = 4;
				continue;
				IL_02E7:
				num2 = 21;
				continue;
				IL_030D:
				num2 = 13;
				continue;
				IL_00CD:
				goto IL_030D;
				IL_0330:
				A_0.ᜀ(PdfNamedAction.b("\udf8b揄\ue28f\ufd91ﾓ\uf395햗\uf399\ue89bﮝ튟\ueea1춣쮥솧\udea9", num), A_2.ᜆ().ᜅ());
				num2 = 14;
				continue;
				IL_035E:
				A_0.ᜅ(PdfNamedAction.b("\udf8b揄\ue28f\ufd91ﾓ\uf395쮗\uee99ﶛ\uec9d풟\ueea1춣좥춧\ue9a9춫\udead", num), spr\u25E2.ᜀ(A_2.ᜆ().ᜁ()));
				A_0.ᜅ(PdfNamedAction.b("\udf8b揄\ue28f\ufd91ﾓ\uf395\udd97\uf499\uf89b튝즟첡솣\ue5a5즧\udaa9", num), spr\u25E2.ᜀ(A_2.ᜆ().ᜃ()));
				num2 = 18;
				continue;
				IL_03CE:
				num2 = 9;
			}
		}
		return false;
	}

	// Token: 0x06005CB4 RID: 23732 RVA: 0x004A0B38 File Offset: 0x0049FB38
	internal static void ᜀ(sprḋ A_0)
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
		A_0.ᜈ();
	}

	// Token: 0x06005CB5 RID: 23733 RVA: 0x004A0B7C File Offset: 0x0049FB7C
	private static string ᜀ(float[] A_0)
	{
		int num = 7;
		StringBuilder stringBuilder;
		for (;;)
		{
			stringBuilder = new StringBuilder();
			int num2 = 0;
			int num3 = 6;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_0119;
				case 1:
					if (num2 >= A_0.Length)
					{
						num3 = 4;
						continue;
					}
					stringBuilder.Append(sprᜌ.ᜀ(A_0[num2]));
					goto IL_00AA;
				case 2:
					if (num2 < A_0.Length - 1)
					{
						num3 = 3;
						continue;
					}
					goto IL_0087;
				case 3:
					stringBuilder.Append(PdfNamedAction.b("ꖄ", num));
					num3 = 9;
					continue;
				case 4:
					num3 = 7;
					continue;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AA;
					default:
						if (false)
						{
						}
						stringBuilder.Append(PdfNamedAction.b("ꖄ랆", num));
						num3 = 8;
						continue;
					}
					break;
				case 6:
					goto IL_0119;
				case 7:
					if (A_0.Length % 2 == 1)
					{
						num3 = 5;
						continue;
					}
					goto IL_013D;
				case 8:
					goto IL_00EA;
				case 9:
					if (true)
					{
					}
					goto IL_0087;
				}
				break;
				IL_0087:
				num2++;
				num3 = 0;
				continue;
				IL_00AA:
				num3 = 2;
				continue;
				IL_0119:
				num3 = 1;
			}
		}
		IL_00EA:
		IL_013D:
		return stringBuilder.ToString();
	}

	// Token: 0x06005CB6 RID: 23734 RVA: 0x004A0CD8 File Offset: 0x0049FCD8
	internal static void ᜀ(spr\u24B4 A_0, spr\u1AAE A_1, spr\u23F1 A_2)
	{
		int num = 10;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		A_0.ᜉ(PdfNamedAction.b("\ud887\ueb89\uf88b\ue68d뺏솑\ue093\ue495\uf797\uf199鍊", num));
		sprℋ.ᜀ(A_0, A_1, A_2.ᜌ());
		A_0.ᜈ();
	}

	// Token: 0x06005CB7 RID: 23735 RVA: 0x004A0D44 File Offset: 0x0049FD44
	internal static void ᜀ(spr\u24B4 A_0, spr\u1AAE A_1, sprᤕ A_2)
	{
		int num = 2;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		A_0.ᜉ(PdfNamedAction.b("큿\ue381\uf083\uee85ꚇ첉\ue58b\ue28dﲏ", num));
		sprℋ.ᜀ(A_0, A_1, A_2);
		A_0.ᜈ();
	}
}
