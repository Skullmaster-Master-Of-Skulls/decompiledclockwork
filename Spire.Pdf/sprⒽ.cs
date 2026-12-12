using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base;

// Token: 0x0200054A RID: 1354
internal class spr\u24BD
{
	// Token: 0x060024DD RID: 9437 RVA: 0x001C72A8 File Offset: 0x001C62A8
	internal spr\u24BD(spr\u1AAE A_0, spr\u24B4 A_1, bool A_2)
	{
		this.ᜁ = A_0;
		this.ᜂ = A_1;
		this.ᜃ = A_2;
	}

	// Token: 0x060024DE RID: 9438 RVA: 0x001C72D0 File Offset: 0x001C62D0
	internal void ᜀ(int A_0, float A_1, float A_2)
	{
		int num = 8;
		for (;;)
		{
			this.ᜄ = A_0;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0068;
				case 1:
					this.ᜂ.ᜇ(PdfNamedAction.b("삅\ue187\uf289\ue98b\uea8d삏\uf391\uf393\uf395", num));
					num2 = 8;
					continue;
				case 2:
					if (this.ᜃ)
					{
						num2 = 11;
						continue;
					}
					goto IL_0298;
				case 3:
					if (this.ᜃ)
					{
						num2 = 1;
						continue;
					}
					this.ᜂ.ᜉ(PdfNamedAction.b("삅\ue187\uf289\ue98b\uea8d삏\uf391\uf393\uf395", num));
					num2 = 7;
					continue;
				case 4:
					if (this.ᜃ)
					{
						num2 = 9;
						continue;
					}
					goto IL_0068;
				case 5:
					goto IL_0227;
				case 6:
					num2 = 2;
					continue;
				case 7:
					goto IL_0272;
				case 8:
					goto IL_0272;
				case 9:
					this.ᜂ.ᜅ(PdfNamedAction.b("ﺅ\ue587\ue689\ue28bﶍ", num), PdfNamedAction.b("\uee85ﲇﺉﲋ뒍뾏붑\ue793\uf595\uf097ﾙ\uf19bﾝ펟財즣쾥쮧\ud8a9쎫\uddad\udfaf풱삳颵\udbb7햹톻醽뢿닁럃\ue9c5難韛ﳋ\ufbcdￏ\ue2d1\ue2d3", num));
					this.ᜂ.ᜅ(PdfNamedAction.b("ﺅ\ue587\ue689\ue28bﶍꪏ\uea91", num), PdfNamedAction.b("\uee85ﲇﺉﲋ뒍뾏붑\ue793\uf595\uf097ﾙ\uf19bﾝ펟財즣쾥쮧\ud8a9쎫\uddad\udfaf풱삳颵\udbb7햹톻醽뢿닁럃\ue9c5難韛ﳋ\ufbcdￏ\ue2d1\ue2d3崙\uaad7뿙꿛뇝闟郡蟣菥賧菩迫髭駯鷱髳韵諷菹퇻闽旿笁", num));
					goto IL_01B0;
				case 10:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01B0;
					default:
						if (false)
						{
						}
						if (spr\u1CC6.ᜋ(this.ᜁ.ᜄ().ᜀ()))
						{
							num2 = 6;
							continue;
						}
						goto IL_0298;
					}
					break;
				case 11:
					this.ᜂ.ᜇ().WriteComment(string.Format(PdfNamedAction.b("솅\ued87\ue489\ue98bﲍ\uf18f\ue691\uf193\uf295뢗\uf899\ue59b뺝\udb9f銡\ud9a3", num), this.ᜁ.ᜄ().ᜀ()));
					num2 = 5;
					continue;
				}
				break;
				IL_0068:
				this.ᜂ.ᜅ(PdfNamedAction.b("ﺅ\ue587\ue689뚋\ue28d\uf18fﲑ\uf393", num), PdfNamedAction.b("\ue385\ue687\ua789曆ﶍ", num));
				this.ᜂ.ᜀ(PdfNamedAction.b("톅\ue187\uee89\uf88b\ue68d", num), spr\u24BD.ᜀ(A_1));
				this.ᜂ.ᜀ(PdfNamedAction.b("캅\ued87\ue389\ueb8b\ue68d\ue48f", num), spr\u24BD.ᜀ(A_2));
				this.ᜂ.ᜅ(PdfNamedAction.b("종\ue987\ue789\ue98b", num), string.Format(PdfNamedAction.b("횅\ue987\ued89\ue98b\uf58dꂏ\uef91", num), A_0));
				num2 = 10;
				continue;
				IL_01B0:
				num2 = 0;
				continue;
				IL_0272:
				num2 = 4;
			}
		}
		IL_0227:
		IL_0298:
		this.ᜂ.ᜉ(PdfNamedAction.b("얅\ue987\ue489懲\uef8d\ue38f", num));
		spr\u25FD spr_u25FD = new spr\u25FD();
		spr_u25FD.ᜁ(1.3333334f, 1.3333334f, MatrixOrder.Prepend);
		this.ᜂ.ᜀ(PdfNamedAction.b("풅\ued87\ue489\ue88b\ueb8d\ue28f욑\ue693\uf795\uf697\ue999瀞\uf19d튟쾡", num), spr_u25FD);
	}

	// Token: 0x060024DF RID: 9439 RVA: 0x001C75C0 File Offset: 0x001C65C0
	private static double ᜀ(float A_0)
	{
		for (;;)
		{
			double num = spr\u25E2.ᜀ((double)A_0);
			if (num > 48.0)
			{
				return num;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_002A;
			}
		}
		IL_002A:
		if (true)
		{
		}
		if (false)
		{
		}
		return 48.0;
	}

	// Token: 0x060024E0 RID: 9440 RVA: 0x001C761C File Offset: 0x001C661C
	internal void ᜀ()
	{
		for (;;)
		{
			this.ᜂ.ᜈ();
			if (!this.ᜃ)
			{
				goto IL_004F;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0029;
			}
		}
		IL_0029:
		if (false)
		{
		}
		if (true)
		{
		}
		this.ᜂ.ᜆ();
		return;
		IL_004F:
		this.ᜂ.ᜈ();
	}

	// Token: 0x060024E1 RID: 9441 RVA: 0x001C7684 File Offset: 0x001C6684
	internal void ᜀ(spr\u24A6 A_0)
	{
		int num = 16;
		for (;;)
		{
			IL_0035:
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_00B5:
				spr\u1D9E spr_u1D9E = new spr\u1D9E();
				this.ᜂ.ᜅ(PdfNamedAction.b("춍ﲏﮑ\ue493", num), spr_u1D9E.ᜁ(A_0.ᜃ()));
				num2 = 7;
				break;
			}
			case 1:
				goto IL_0055;
			default:
				goto IL_0055;
			}
			for (;;)
			{
				IL_000B:
				switch (num2)
				{
				case 0:
					goto IL_0159;
				case 1:
					if (spr\u2066.ᜀ(A_0))
					{
						num2 = 3;
						continue;
					}
					return;
				case 2:
					this.ᜀ(A_0.ᜁ());
					this.ᜂ.ᜅ(PdfNamedAction.b("좍憐\uea91\uf193\uf295좗ﮙﮛﮝ躟\ueca1얣킥솧충춫\udaad햯\ue7b1욳\udfb5", num), this.ᜁ(A_0.ᜁ()));
					num2 = 0;
					continue;
				case 3:
					goto IL_00B5;
				case 4:
					if (A_0.ᜁ() != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0159;
				case 5:
					if (spr\u25FD.ᜀ(A_0.ᜀ(), null))
					{
						num2 = 8;
						continue;
					}
					goto IL_0094;
				case 6:
					goto IL_0094;
				case 7:
					return;
				case 8:
					this.ᜂ.ᜀ(PdfNamedAction.b("\udc8d\uf58fﲑ\uf093\uf395\uea97캙\uee9bﾝ캟톡슣즥\udaa7잩", num), A_0.ᜀ());
					num2 = 6;
					continue;
				}
				goto IL_0035;
				IL_0094:
				num2 = 1;
				continue;
				IL_0159:
				if (true)
				{
				}
				num2 = 5;
			}
			IL_0055:
			if (false)
			{
			}
			this.ᜂ.ᜉ(PdfNamedAction.b("춍\uf18fﲑ\ue293\uf795\ueb97", num));
			num2 = 4;
			goto IL_000B;
		}
	}

	// Token: 0x060024E2 RID: 9442 RVA: 0x001C7820 File Offset: 0x001C6820
	internal void ᜂ()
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
		this.ᜂ.ᜈ();
	}

	// Token: 0x060024E3 RID: 9443 RVA: 0x001C7868 File Offset: 0x001C6868
	internal void ᜀ(spr\u1B70 A_0)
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
		this.ᜅ = spr\u19FB.ᜀ(this.ᜂ, this.ᜁ, A_0);
	}

	// Token: 0x060024E4 RID: 9444 RVA: 0x001C78BC File Offset: 0x001C68BC
	internal void ᜁ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				spr\u19FB.ᜀ(this.ᜂ);
				goto IL_0067;
			case 1:
				return;
			}
			if (true)
			{
			}
			if (!this.ᜅ)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				num = 0;
				continue;
			}
			IL_0067:
			num = 1;
		}
	}

	// Token: 0x060024E5 RID: 9445 RVA: 0x001C793C File Offset: 0x001C693C
	internal void ᜁ(spr\u1DB3 A_0)
	{
		int num = 17;
		for (;;)
		{
			this.ᜂ.ᜉ(PdfNamedAction.b("\udf8e\uf090\ue792ﶔ", num));
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0099;
				case 1:
					goto IL_005A;
				case 2:
					if (A_0.ᜈ() != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0142;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005A;
					default:
						goto IL_008E;
					}
					break;
				case 4:
					if (A_0.ᜇ() != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_0099;
				case 5:
					this.ᜀ(A_0);
					num2 = 3;
					continue;
				}
				break;
				IL_005A:
				this.ᜀ(A_0.ᜇ());
				this.ᜂ.ᜅ(PdfNamedAction.b("즎\uf890\ueb92\uf094\uf396즘漢煮爵辠\ueda2쒤톦삨첪첬\udbae풰\ue6b2잴\udeb6", num), this.ᜁ(A_0.ᜇ()));
				num2 = 0;
				continue;
				IL_0099:
				if (true)
				{
				}
				spr\u1B70 spr_u1B = spr\u1B70.ᜀ(new RectangleF(A_0.ᜊ(), A_0.ᜂ()));
				spr\u1D9E spr_u1D9E = new spr\u1D9E();
				this.ᜂ.ᜅ(PdfNamedAction.b("쮎\uf090\ue792\uf494", num), spr_u1D9E.ᜁ(spr_u1B));
				num2 = 2;
			}
		}
		IL_008E:
		if (false)
		{
		}
		IL_0142:
		this.ᜂ.ᜉ(PdfNamedAction.b("\udf8e\uf090\ue792ﶔ릖\udf98\uf29a\uf19c\uf39e", num));
		sprℋ.ᜀ(this.ᜂ, this.ᜁ, A_0.ᜅ(), A_0.ᜆ(), A_0.ᜉ(), WrapMode.Clamp, null);
		this.ᜂ.ᜈ();
		this.ᜂ.ᜈ();
	}

	// Token: 0x060024E6 RID: 9446 RVA: 0x001C7AE0 File Offset: 0x001C6AE0
	internal void ᜀ(spr\u23EB A_0)
	{
		int num = 8;
		switch (0)
		{
		default:
			for (;;)
			{
				string text = this.ᜂ.ᜈ(A_0.\u1712());
				text = this.ᜁ.ᜀ(A_0.ᜐ().ᜊ(), text);
				string text2 = this.ᜁ.ᜁ(A_0.ᜐ().ᜊ(), text);
				int num2 = 6;
				for (;;)
				{
					string text3;
					spr\u2262 spr_u;
					string text4;
					switch (num2)
					{
					case 0:
						goto IL_01FC;
					case 1:
						text3 = text;
						goto IL_02DE;
					case 2:
						if (spr\u25FD.ᜀ(A_0.ᜃ(), null))
						{
							num2 = 16;
							continue;
						}
						goto IL_02B6;
					case 3:
						goto IL_02B6;
					case 4:
						return;
					case 5:
						this.ᜀ(A_0.ᜆ());
						this.ᜂ.ᜅ(PdfNamedAction.b("삅\ue187\uf289\ue98b\uea8d삏\uf391\uf393\uf395뚗풙ﶛ\ue89d즟얡얣튥춧ﾩ\udeab잭", num), this.ᜁ(A_0.ᜆ()));
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_039D;
						default:
							if (false)
							{
							}
							num2 = 27;
							continue;
						}
						break;
					case 6:
						if (spr\u1CC6.ᜋ(text))
						{
							num2 = 11;
							continue;
						}
						return;
					case 7:
						goto IL_01CF;
					case 8:
						if (A_0.ᜏ() != null)
						{
							num2 = 15;
							continue;
						}
						goto IL_01FC;
					case 9:
						this.ᜂ.ᜅ(PdfNamedAction.b("쾅\ue687\uee89\ue58b\ued8d\uf58f\ue191", num), text2);
						num2 = 7;
						continue;
					case 10:
						if (A_0.ᜆ() != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_04A3;
					case 11:
						num2 = 18;
						continue;
					case 12:
						num2 = 20;
						continue;
					case 13:
						spr_u = spr\u2262.ᜋ;
						goto IL_03C7;
					case 14:
						num2 = 1;
						continue;
					case 15:
					{
						spr\u1D9E spr_u1D9E = new spr\u1D9E();
						this.ᜂ.ᜅ(PdfNamedAction.b("얅\ue487\ue389ﲋ", num), spr_u1D9E.ᜁ(A_0.ᜏ()));
						num2 = 0;
						continue;
					}
					case 16:
						this.ᜂ.ᜀ(PdfNamedAction.b("풅\ued87\ue489\ue88b\ueb8d\ue28f욑\ue693\uf795\uf697\ue999瀞\uf19d튟쾡", num), A_0.ᜃ());
						num2 = 3;
						continue;
					case 17:
						text3 = PdfNamedAction.b("ﶅ\uf587", num) + text;
						goto IL_02DE;
					case 18:
						if (!text.StartsWith(PdfNamedAction.b("ﶅ", num)))
						{
							num2 = 14;
							continue;
						}
						num2 = 17;
						continue;
					case 19:
						spr_u = A_0.ᜌ();
						goto IL_03C7;
					case 20:
						spr_u = A_0.\u1714();
						goto IL_03C7;
					case 21:
						if (!A_0.ᜌ().ᜇ())
						{
							num2 = 24;
							continue;
						}
						num2 = 13;
						continue;
					case 22:
						if (spr\u1CC6.ᜋ(text2))
						{
							num2 = 9;
							continue;
						}
						goto IL_01CF;
					case 23:
						if (true)
						{
						}
						this.ᜂ.ᜅ(PdfNamedAction.b("햅ﲇ\uf389\ue08b\ueb8d쎏ﮑ煉\ue395\uf497ﮙ\ue89b\uf79d쾟첡힣", num), text4);
						num2 = 25;
						continue;
					case 24:
						num2 = 19;
						continue;
					case 25:
						goto IL_04EA;
					case 26:
						if (spr\u1CC6.ᜋ(text4))
						{
							num2 = 23;
							continue;
						}
						goto IL_04EA;
					case 27:
						goto IL_04A3;
					case 28:
						if (!A_0.\u1714().ᜇ())
						{
							num2 = 12;
							continue;
						}
						goto IL_039D;
					}
					break;
					IL_01CF:
					num2 = 28;
					continue;
					IL_01FC:
					num2 = 10;
					continue;
					IL_02B6:
					num2 = 8;
					continue;
					IL_02DE:
					text = text3;
					this.ᜂ.ᜉ(PdfNamedAction.b("솅\ue487\uf389ﲋ\ue68d\ue38f", num));
					this.ᜂ.ᜀ(PdfNamedAction.b("즅慎\ue389\ueb8b\ue78dﺏ쪑", num), A_0.ᜀ().X);
					this.ᜂ.ᜀ(PdfNamedAction.b("즅慎\ue389\ueb8b\ue78dﺏ쮑", num), A_0.ᜀ().Y);
					this.ᜂ.ᜅ(PdfNamedAction.b("펅\ue687\ue389\uef8b\ue18d\uf48f\uf791잓\ue295\uea97\uf399\uf29b劣", num), text);
					num2 = 22;
					continue;
					IL_039D:
					num2 = 21;
					continue;
					IL_03C7:
					spr\u2262 spr_u2 = spr_u;
					this.ᜂ.ᜀ(PdfNamedAction.b("삅\ue187\ue689\ue08b", num), spr_u2);
					this.ᜂ.ᜀ(PdfNamedAction.b("삅\ue787\ue489\uf88b\udc8d\uf58fﲑ\uf093\uf395\uea97\uf399\uf29b劣\ue59f쾡\uf7a3쾥튧쾩", num), A_0.ᜐ().ᜐ());
					string text5 = this.ᜁ.ᜀ(A_0.ᜐ().ᜊ());
					this.ᜂ.ᜅ(PdfNamedAction.b("삅\ue787\ue489\uf88b\udb8d\ue28fﮑ", num), text5);
					text4 = spr\u24BD.ᜀ(A_0.ᜐ());
					num2 = 26;
					continue;
					IL_04A3:
					this.ᜂ.ᜈ();
					num2 = 4;
					continue;
					IL_04EA:
					num2 = 2;
				}
			}
			return;
		}
	}

	// Token: 0x060024E7 RID: 9447 RVA: 0x001C8008 File Offset: 0x001C7008
	internal void ᜀ(string A_0, PointF A_1)
	{
		int num = 6;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		this.ᜂ.ᜉ(PdfNamedAction.b("풃\ue785ﲇ\ue289", num));
		this.ᜂ.ᜅ(PdfNamedAction.b("쪃\ue785\ue587\uef89", num), A_0);
		string text = string.Format(PdfNamedAction.b("즃ꚅ\uf387몉\uf18bꊍ\ueb8fꎑ\ue993", num), sprᜌ.ᜀ(A_1.X), sprᜌ.ᜀ(A_1.Y));
		this.ᜂ.ᜅ(PdfNamedAction.b("삃\ue785ﲇ\ueb89", num), text);
		this.ᜂ.ᜀ(PdfNamedAction.b("슃\uef85\ue487\ue689", num), spr\u2262.ទ);
		this.ᜂ.ᜈ();
	}

	// Token: 0x060024E8 RID: 9448 RVA: 0x001C80F0 File Offset: 0x001C70F0
	private static string ᜀ(sprᝊ A_0)
	{
		int num = 3;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0011;
			case 1:
				goto IL_006E;
			case 2:
				num2 = 6;
				continue;
			case 3:
				goto IL_00B1;
			case 4:
				if (A_0.ᜍ())
				{
					num2 = 1;
					continue;
				}
				goto IL_0100;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0011;
				default:
					if (false)
					{
					}
					if (A_0.ᜋ())
					{
						num2 = 3;
						continue;
					}
					num2 = 4;
					continue;
				}
				break;
			case 6:
				if (A_0.ᜍ())
				{
					num2 = 7;
					continue;
				}
				goto IL_0070;
			case 7:
				goto IL_00D1;
			}
			IL_0041:
			if (A_0.ᜋ())
			{
				num2 = 2;
				continue;
			}
			goto IL_0070;
			IL_0011:
			if (true)
			{
			}
			goto IL_0041;
			IL_0070:
			num2 = 5;
		}
		IL_006E:
		return PdfNamedAction.b("좀\uf782\ue484\ueb86\ue088\ue88a\ude8c\ue68eﲐ\ue692璉\uf696\ued98\uf29a\uf29c\uf19e", num);
		IL_00B1:
		return PdfNamedAction.b("쎀\uec82\ue984\ue386\uda88\ue28a\ue08c搜\ufd90\uf292\ue194ﺖ\uf698\uf59a", num);
		IL_00D1:
		return PdfNamedAction.b("쎀\uec82\ue984\ue386삈ﾊ\uec8c\ue38e\uf890\uf092요ﺖ\uf498\uee9a\uf19cﺞ햠쪢쪤즦", num);
		IL_0100:
		return "";
	}

	// Token: 0x060024E9 RID: 9449 RVA: 0x001C8204 File Offset: 0x001C7204
	private string ᜁ(spr\u252E A_0)
	{
		int num = 4;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!this.ᜃ)
				{
					num2 = 4;
					continue;
				}
				num2 = 3;
				continue;
			case 2:
				goto IL_0079;
			case 3:
				goto IL_00B8;
			case 4:
				num2 = 2;
				continue;
			case 5:
				goto IL_0065;
			}
			if (!A_0.ᜀ())
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0065;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 5;
					break;
				}
			}
			else
			{
				num2 = 0;
			}
		}
		IL_0065:
		return A_0.ᜂ();
		IL_0079:
		string text = PdfNamedAction.b("ꆁﾃ뚅\uf587", num);
		goto IL_00C8;
		IL_00B8:
		text = PdfNamedAction.b("겁ꪃꦅ캇\ue389\uf48b\ueb8d\uf48f횑ﮓ\uf595\ued97\uf799鍊\uf09d풟財슣슥잧즩辫햭肯쾱", num);
		IL_00C8:
		return string.Format(text, this.ᜁ.ᜁ(A_0.ᜂ()));
	}

	// Token: 0x060024EA RID: 9450 RVA: 0x001C82F0 File Offset: 0x001C72F0
	private void ᜀ(spr\u1DB3 A_0)
	{
		int num = 8;
		this.ᜂ.ᜉ(PdfNamedAction.b("횅\ue987ﺉ\ue48bꂍ\udf8f\ue291\uf593\uf595\uf197\uee99\ue59b펝솟톡쾣", num));
		spr\u2091 spr_u = new spr\u2091(A_0.ᜅ());
		try
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				spr_u.ᜀ(A_0.ᜈ());
				MemoryStream memoryStream = new MemoryStream();
				try
				{
					spr_u.ᜀ(memoryStream, FileFormat.Png);
					sprℋ.ᜀ(this.ᜂ, this.ᜁ, memoryStream.ToArray(), A_0.ᜆ(), A_0.ᜉ(), WrapMode.Clamp, null);
				}
				finally
				{
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 1:
							((IDisposable)memoryStream).Dispose();
							num2 = 2;
							continue;
						case 2:
							goto IL_00D8;
						}
						if (memoryStream == null)
						{
							break;
						}
						num2 = 1;
					}
					IL_00D8:;
				}
				break;
			}
			}
		}
		finally
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					((IDisposable)spr_u).Dispose();
					num2 = 2;
					continue;
				case 2:
					goto IL_0114;
				}
				if (spr_u == null)
				{
					break;
				}
				num2 = 0;
			}
			IL_0114:;
		}
		this.ᜂ.ᜈ();
	}

	// Token: 0x060024EB RID: 9451 RVA: 0x001C843C File Offset: 0x001C743C
	private void ᜀ(spr\u252E A_0)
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
	}

	// Token: 0x04001EB5 RID: 7861
	private const double ᜀ = 48.0;

	// Token: 0x04001EB6 RID: 7862
	private readonly spr\u1AAE ᜁ;

	// Token: 0x04001EB7 RID: 7863
	private readonly spr\u24B4 ᜂ;

	// Token: 0x04001EB8 RID: 7864
	private readonly bool ᜃ;

	// Token: 0x04001EB9 RID: 7865
	private int ᜄ;

	// Token: 0x04001EBA RID: 7866
	private bool ᜅ;
}
