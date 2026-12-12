using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing;

// Token: 0x020008E3 RID: 2275
internal class sprℋ
{
	// Token: 0x06004612 RID: 17938 RVA: 0x0037F7C8 File Offset: 0x0037E7C8
	private sprℋ()
	{
	}

	// Token: 0x06004613 RID: 17939 RVA: 0x0037F7DC File Offset: 0x0037E7DC
	internal static void ᜀ(spr\u24B4 A_0, spr\u1AAE A_1, sprᤕ A_2)
	{
		int num = 6;
		for (;;)
		{
			PsBrushType psBrushType = A_2.ᜋ();
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
					goto IL_00A4;
				case 2:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						switch (psBrushType)
						{
						case PsBrushType.Solid:
							goto IL_00B9;
						case PsBrushType.Hatch:
							goto IL_00C6;
						case PsBrushType.Texture:
							goto IL_0081;
						case PsBrushType.LinearGradient:
							goto IL_0074;
						case PsBrushType.PathGradient:
							goto IL_00A6;
						default:
							num2 = 0;
							continue;
						}
						break;
					}
					break;
				}
				break;
			}
		}
		IL_0074:
		sprℋ.ᜀ(A_0, (spr\u201C)A_2);
		return;
		IL_0081:
		sprℋ.ᜀ(A_0, A_1, (spr\u1BE7)A_2);
		return;
		IL_00A4:
		throw new NotSupportedException(PdfNamedAction.b("톃\ue885ﮇﾉﲋﺍﾏ\ue091\ue093\uf395ﲗ몙ﺛ\uec9d햟톡첣蚥\udca7펩\udcab쮭麯", num));
		IL_00A6:
		sprℋ.ᜀ(A_0, A_1, spr\u23C3.ᜀ((spr\u1D5C)A_2));
		return;
		IL_00B9:
		sprℋ.ᜀ(A_0, (spr\u253E)A_2);
		return;
		IL_00C6:
		sprℋ.ᜀ(A_0, A_1, (spr᮷)A_2);
	}

	// Token: 0x06004614 RID: 17940 RVA: 0x0037F8D0 File Offset: 0x0037E8D0
	internal static void ᜀ(spr\u24B4 A_0, spr\u1AAE A_1, byte[] A_2, sprᢕ A_3, RectangleF A_4, WrapMode A_5, spr\u25FD A_6)
	{
		int num = 9;
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0017:
				for (;;)
				{
					spr\u235B spr_u235B = A_1.ᜀ(A_2, A_3);
					A_0.ᜉ(PdfNamedAction.b("캆\ue488\uea8a\uea8c\uea8e펐\ue192\ue094\ue496\uf198", num));
					A_0.ᜅ(PdfNamedAction.b("캆\ue488\uea8a\uea8c\uea8e슐ﲒ\ue094\ue596滛ﺚ", num), spr_u235B.ᜁ());
					spr\u2481 spr_u = spr_u235B.ᜂ();
					RectangleF rectangleF = new RectangleF(0f, 0f, (float)spr\u25E2.ᜀ(spr_u.ᜅ()), (float)spr\u25E2.ᜀ(spr_u.ᜃ()));
					A_0.ᜀ(PdfNamedAction.b("톆\ue088\uee8a戴\ued8eﺐ\ueb92", num), rectangleF);
					int num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (spr\u25FD.ᜀ(A_6, null))
							{
								num2 = 5;
								continue;
							}
							goto IL_0226;
						case 1:
							goto IL_0224;
						case 2:
							A_4 = A_3.ᜁ(A_4);
							if (true)
							{
							}
							num2 = 3;
							continue;
						case 3:
							goto IL_0104;
						case 4:
							if (!sprᢕ.ᜀ(A_3))
							{
								num2 = 2;
								continue;
							}
							goto IL_0104;
						case 5:
							A_0.ᜀ(PdfNamedAction.b("펆ﮈ\uea8a\ue38cﲎ\uf790ﲒ\ue794殺", num), A_6);
							num2 = 1;
							continue;
						case 6:
						{
							RectangleF rectangleF2 = new RectangleF(A_4.X, A_4.Y, (A_4.Width > 0f) ? A_4.Width : ((float)spr_u.ᜅ()), (A_4.Height > 0f) ? A_4.Height : ((float)spr_u.ᜃ()));
							A_0.ᜀ(PdfNamedAction.b("톆\ue088\uee8a戴ﾎﺐ\ue192\ue194", num), rectangleF2);
							A_0.ᜅ(PdfNamedAction.b("톆\ue088\uee8a戴\ued8eﺐ\ueb92삔練\uf098\uef9a\uee9c", num), PdfNamedAction.b("욆\ueb88\uf88a\ue28c\ue38e\ue490\ue792\uf094", num));
							A_0.ᜅ(PdfNamedAction.b("톆\ue088\uee8a戴ﾎﺐ\ue192\ue194슖\uf798\uf29a\ue99c\uec9e", num), PdfNamedAction.b("욆\ueb88\uf88a\ue28c\ue38e\ue490\ue792\uf094", num));
							num2 = 0;
							continue;
						}
						}
						break;
						IL_0104:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0017;
						default:
							if (false)
							{
							}
							num2 = 6;
							break;
						}
					}
				}
			}
			IL_0224:
			IL_0226:
			A_0.ᜅ(PdfNamedAction.b("펆\ue088\ue78a\ue88c슎ﺐ\uf792\uf094", num), spr\u25E2.ᜀ(A_5));
			A_0.ᜈ();
			return;
		}
	}

	// Token: 0x06004615 RID: 17941 RVA: 0x0037FB24 File Offset: 0x0037EB24
	private static void ᜀ(spr\u24B4 A_0, spr\u253E A_1)
	{
		int num = 11;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		A_0.ᜉ(PdfNamedAction.b("\uda88\ue48a\ue18c\ue68e\uf590킒杖ﮖ\uf698\ue99a\udf9c\ued9e풠킢춤", num));
		A_0.ᜀ(PdfNamedAction.b("쪈\ue48a\ue18c\ue08e\ue390", num), A_1.ᜀ());
		A_0.ᜈ();
	}

	// Token: 0x06004616 RID: 17942 RVA: 0x0037FB9C File Offset: 0x0037EB9C
	private static void ᜀ(spr\u24B4 A_0, spr\u201C A_1)
	{
		int num = 18;
		switch (0)
		{
		default:
			for (;;)
			{
				A_0.ᜉ(PdfNamedAction.b("\udc8fﮑ望\uf395聯\ue899\udb9b\uec9d솟욡춣쎥욧\udea9\ueeab\udcad얯솱\udcb3", num));
				A_0.ᜅ(PdfNamedAction.b("\udd8f\uf391\ue493\ue695\uf197\uf499ﮛ펝쾟욡솣", num), PdfNamedAction.b("톏\uf091\ue793秊\uf497\uef99\ue89bﮝ", num));
				A_0.ᜀ(PdfNamedAction.b("쎏\ue691\uf593\ue495\uec97쪙\uf39b\uf79d캟횡", num), A_1.ᜅ().X, A_1.ᜅ().Y);
				A_0.ᜀ(PdfNamedAction.b("햏ﲑ\uf093욕\uf797\uf399\uf29b\uea9d", num), A_1.ᜅ().Right, A_1.ᜅ().Top);
				A_0.ᜅ(PdfNamedAction.b("쎏\ue291\ue693\uf395聯ﺙ톛ﮝ풟쪡쮣슥", num), PdfNamedAction.b("슏\uf791\ue493\uf395聯\uee99", num));
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3;
						sprᨂ[] array;
						if (num3 >= array.Length)
						{
							num2 = 5;
							continue;
						}
						sprᨂ sprᨂ = array[num3];
						sprℋ.ᜀ(A_0, sprᨂ.ᜀ(), sprᨂ.ᜁ());
						num3++;
						num2 = 4;
						continue;
					}
					case 1:
						if (spr\u25FD.ᜀ(A_1.ᜉ(), null))
						{
							num2 = 2;
							continue;
						}
						goto IL_01DB;
					case 2:
						A_0.ᜀ(PdfNamedAction.b("쒏\ue091\uf593\uf895\ueb97ﲙ\uf39b\uec9d춟", num), A_1.ᜉ());
						num2 = 9;
						continue;
					case 3:
						goto IL_0186;
					case 4:
						goto IL_01B3;
					case 5:
						goto IL_01D6;
					case 6:
						goto IL_0259;
					case 7:
						sprℋ.ᜀ(A_0, A_1.ᜀ(), 0f);
						sprℋ.ᜀ(A_0, A_1.ᜁ(), 1f);
						num2 = 3;
						continue;
					case 8:
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0259;
						}
						if (false)
						{
						}
						if (A_1.ᜇ() == null)
						{
							if (true)
							{
							}
							num2 = 7;
							continue;
						}
						sprᨂ[] array = A_1.ᜇ();
						int num3 = 0;
						num2 = 6;
						continue;
					}
					case 9:
						goto IL_01DB;
					}
					break;
					IL_01B3:
					num2 = 0;
					continue;
					IL_0259:
					goto IL_01B3;
					IL_01DB:
					A_0.ᜉ(PdfNamedAction.b("\udc8fﮑ望\uf395聯\ue899\udb9b\uec9d솟욡춣쎥욧\udea9\ueeab\udcad얯솱\udcb3颵ﾷ좹\uddbb\udabd\ua9bfꟁ\uaac3닅鯇뻉ꏋ뻍ꏏ", num));
					num2 = 8;
				}
			}
			IL_0186:
			IL_01D6:
			A_0.ᜈ();
			A_0.ᜈ();
			return;
		}
	}

	// Token: 0x06004617 RID: 17943 RVA: 0x0037FE14 File Offset: 0x0037EE14
	private static void ᜀ(spr\u24B4 A_0, spr\u2262 A_1, float A_2)
	{
		int num = 13;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		A_0.ᜉ(PdfNamedAction.b("첊ﾌ\uee8e\uf590朗\uf094練\ued98좚\ue99c\uf09e토", num));
		A_0.ᜀ(PdfNamedAction.b("좊\ue28c\ue38eﺐ\ue192", num), A_1);
		A_0.ᜀ(PdfNamedAction.b("쒊\ueb8c\ue98e\ue290\uf692\ue194", num), A_2);
		A_0.ᜈ();
	}

	// Token: 0x06004618 RID: 17944 RVA: 0x0037FE9C File Offset: 0x0037EE9C
	private static void ᜀ(spr\u24B4 A_0, spr\u1AAE A_1, spr᮷ A_2)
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
		byte[] array = spr\u216F.ᜂ(A_2);
		sprℋ.ᜀ(A_0, A_1, array, null, RectangleF.Empty, WrapMode.Tile, null);
	}

	// Token: 0x06004619 RID: 17945 RVA: 0x0037FEF0 File Offset: 0x0037EEF0
	private static void ᜀ(spr\u24B4 A_0, spr\u1AAE A_1, spr\u1BE7 A_2)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			spr\u2091 spr_u = new spr\u2091(A_2);
			try
			{
				byte[] array = A_1.ᜇ().ᜀ(spr_u);
				spr\u2481 spr_u2 = spr\u2075.\u171A(array);
				RectangleF rectangleF = new RectangleF(0f, 0f, (float)spr_u2.ᜁ(), (float)spr_u2.ᜎ());
				sprℋ.ᜀ(A_0, A_1, array, null, rectangleF, A_2.ᜊ(), A_2.ᜉ().ᜎ());
			}
			finally
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							goto IL_00D0;
						case 2:
							((IDisposable)spr_u).Dispose();
							num = 1;
							continue;
						}
						if (spr_u == null)
						{
							break;
						}
						num = 2;
					}
					IL_00D0:
					break;
				}
				}
			}
			return;
		}
		}
	}
}
