using System;
using System.Collections.Generic;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000861 RID: 2145
internal class spr\u200B : spr\u21C6
{
	// Token: 0x0600420E RID: 16910 RVA: 0x00351B14 File Offset: 0x00350B14
	public spr\u2392 ᜀ(sprᢻ A_0)
	{
		int num = 14;
		try
		{
			this.ᜁ = A_0;
			this.ᜁ();
			this.ᜀ();
		}
		catch (EndOfStreamException ex)
		{
			if (spr\u23A2.ᜀ().ᜂ() != spr\u23A2.ParsingStrictness.Tolerant)
			{
				if (true)
				{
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
					throw new spr᠘(PdfNamedAction.b("쪋\ue18dﺏ\ue691뒓\ue695聯\ue899\uef9b\uf79d캟얡蒣쎥킧즩즫\udead쒯\udbb1\udbb3\ud8b5", num), ex);
				}
			}
		}
		catch (spr\u222D)
		{
			throw;
		}
		catch (Exception ex2)
		{
			throw new spr᠘(PdfNamedAction.b("쪋\ue18dﺏ\ue691뒓\ue695聯\ue899\uef9b\uf79d캟얡蒣쎥킧즩즫\udead쒯\udbb1\udbb3\ud8b5", num), ex2);
		}
		return this.ᜂ;
	}

	// Token: 0x0600420F RID: 16911 RVA: 0x00351BDC File Offset: 0x00350BDC
	private void ᜁ()
	{
		int num = 1;
		int num2 = 5;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				goto IL_016F;
			case 1:
				goto IL_0081;
			case 2:
				if (this.ᜁ.ᜅ().Length == 1)
				{
					num2 = 13;
					continue;
				}
				goto IL_0290;
			case 3:
				goto IL_0211;
			case 4:
				num2 = 12;
				continue;
			case 6:
				if (this.ᜁ.ᜅ()[0].ᜂ() == null)
				{
					num2 = 8;
					continue;
				}
				goto IL_0290;
			case 7:
				if (this.ᜀ == null)
				{
					num2 = 9;
					continue;
				}
				return;
			case 8:
				this.ᜀ = this.ᜁ.ᜅ()[0];
				goto IL_0201;
			case 9:
				goto IL_0142;
			case 10:
				if (num3 < 0)
				{
					num2 = 14;
					continue;
				}
				num2 = 19;
				continue;
			case 11:
				num2 = 18;
				continue;
			case 12:
				if (this.ᜁ.ᜅ()[num3].ᜂ() == spr\u25A2.ᜁ().ᜁ())
				{
					goto IL_016F;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0201;
				default:
					if (false)
					{
					}
					num2 = 11;
					continue;
				}
				break;
			case 13:
				num2 = 6;
				continue;
			case 14:
				if (true)
				{
				}
				goto IL_0121;
			case 15:
				goto IL_007C;
			case 16:
				goto IL_0121;
			case 17:
				goto IL_0211;
			case 18:
				if (this.ᜁ.ᜅ()[num3].ᜂ() == spr\u25A2.ᜁ().ᜂ())
				{
					num2 = 0;
					continue;
				}
				goto IL_0081;
			case 19:
				if (!(this.ᜁ.ᜅ()[num3].ᜂ() == spr\u25A2.ᜁ().ᜃ()))
				{
					num2 = 4;
					continue;
				}
				goto IL_016F;
			}
			if (this.ᜁ == null)
			{
				num2 = 15;
				continue;
			}
			num2 = 2;
			continue;
			IL_0081:
			num3--;
			num2 = 17;
			continue;
			IL_0121:
			num2 = 7;
			continue;
			IL_016F:
			this.ᜀ = this.ᜁ.ᜅ()[num3];
			num2 = 1;
			continue;
			IL_0201:
			num2 = 16;
			continue;
			IL_0211:
			num2 = 10;
			continue;
			IL_0290:
			num3 = this.ᜁ.ᜅ().Length - 1;
			num2 = 3;
		}
		IL_007C:
		throw new spr\u1B82(PdfNamedAction.b("㥾\ue080\uea82\ue984Ꞇﶈ\ue48a권\uec8e\ue390\uf692\uf494\ue396ﲘ뮚\udb9c\uf09e쾠힢认螦쾨쒪쎬\udbae醰킲풴\ud9b6馸햺튼쮾\ue1c0ꇂꃄ\ue7c6꿈\ua4ca료ꇎ뗐\ufdd2", num));
		IL_0142:
		throw new spr\u2018(PdfNamedAction.b("᱾\uee80\uf682\ue984\ue386ꦈ\ue58a\ue28cﮎ놐ﾒ杖\uf696ﶘ뮚ﮜ\uf09e쾠힢", num));
	}

	// Token: 0x06004210 RID: 16912 RVA: 0x00351E9C File Offset: 0x00350E9C
	private void ᜀ()
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			spr\u2545 spr_u = new spr\u2545(this.ᜀ.ᜁ());
			try
			{
				for (;;)
				{
					spr\u20DA spr_u20DA = spr\u20DA.ᜀ();
					spr\u2579 spr_u2 = new spr\u2579(this.ᜀ, spr_u20DA);
					spr_u.ᜀ(this.ᜀ.ᜃ());
					spr_u20DA.ᜀ(new sprᬘ(spr_u.ᜑ(), spr_u.ᜄ(), spr_u.ᜄ(), spr_u.ᜄ(), spr_u.ᜄ()));
					int num2 = 0;
					int num3 = 11;
					for (;;)
					{
						uint num5;
						uint num6;
						uint num7;
						switch (num3)
						{
						case 0:
							goto IL_08A7;
						case 1:
							goto IL_089B;
						case 2:
							num3 = 19;
							continue;
						case 3:
							spr᱅.\u19ED = new Dictionary<string, int>(15)
							{
								{
									PdfNamedAction.b("\ue58a\uec8c\ue28e\uf490", num),
									0
								},
								{
									PdfNamedAction.b("\ue68a\uec8c\uf78e\ue190", num),
									1
								},
								{
									PdfNamedAction.b("\ue38a\ue88c\uee8e\uf590", num),
									2
								},
								{
									PdfNamedAction.b("\uec8a\ue18c\uf68e\uf790", num),
									3
								},
								{
									PdfNamedAction.b("\ue78a\ue28c\uec8e\uf090", num),
									4
								},
								{
									PdfNamedAction.b("\ue88a\ue08c\uee8e\ue190", num),
									5
								},
								{
									PdfNamedAction.b("\ue38a\ue58c\uea8e\uf090", num),
									6
								},
								{
									PdfNamedAction.b("\ue38a\ue08cﮎ\ue990", num),
									7
								},
								{
									PdfNamedAction.b("ﮊ\ue28cﲎ\ue590", num),
									8
								},
								{
									PdfNamedAction.b("\ue08a\ue88cﶎﾐ", num),
									9
								},
								{
									PdfNamedAction.b("\ue88a\ueb8c\ue98e", num),
									10
								},
								{
									PdfNamedAction.b("\ue88aﮌﮎ", num),
									11
								},
								{
									PdfNamedAction.b("\ued8aﶌ\ue88eﲐ", num),
									12
								},
								{
									PdfNamedAction.b("ﮊﾌ\uea8e\ue190", num),
									13
								},
								{
									PdfNamedAction.b("\ue48aﺌꂎꎐ", num),
									14
								}
							};
							num3 = 18;
							continue;
						case 4:
							goto IL_0230;
						case 5:
							goto IL_0230;
						case 6:
							goto IL_0230;
						case 7:
							goto IL_0230;
						case 8:
						{
							int num4;
							switch (num4)
							{
							case 0:
								spr_u20DA.ᜀ(new spr\u22ED(spr_u2, num5, num6, num7));
								num3 = 26;
								continue;
							case 1:
								spr_u20DA.ᜀ(new spr᮰(spr_u2, num5, num6, num7));
								num3 = 13;
								continue;
							case 2:
								spr_u20DA.ᜀ(new spr\u2176(spr_u2, num5, num6, num7));
								num3 = 9;
								continue;
							case 3:
								spr_u20DA.ᜀ(new sprᱯ(spr_u2, num5, num6, num7));
								num3 = 27;
								continue;
							case 4:
								spr_u20DA.ᜀ(new sprᮗ(spr_u2, num5, num6, num7));
								num3 = 14;
								continue;
							case 5:
								spr_u20DA.ᜀ(new spr\u227B(spr_u2, num5, num6, num7));
								num3 = 17;
								continue;
							case 6:
								spr_u20DA.ᜀ(new sprᶅ(spr_u2, num5, num6, num7));
								num3 = 7;
								continue;
							case 7:
								spr_u20DA.ᜀ(new spr\u25D9(spr_u2, num5, num6, num7));
								num3 = 21;
								continue;
							case 8:
								spr_u20DA.ᜀ(new sprᱝ(spr_u2, num5, num6, num7));
								num3 = 4;
								continue;
							case 9:
								spr_u20DA.ᜀ(new sprᩔ(spr_u2, num5, num6, num7));
								num3 = 6;
								continue;
							case 10:
								spr_u20DA.ᜀ(new sprᾢ(spr_u2, num5, num6, num7));
								num3 = 25;
								continue;
							case 11:
								spr_u20DA.ᜀ(new sprἑ(spr_u2, num5, num6, num7));
								num3 = 12;
								continue;
							case 12:
								goto IL_0439;
							case 13:
								spr_u20DA.ᜀ(new sprᢙ(spr_u2, num5, num6, num7));
								num3 = 31;
								continue;
							case 14:
								spr_u20DA.ᜀ(new spr\u18FF(spr_u2, num5, num6, num7));
								num3 = 15;
								continue;
							default:
								num3 = 22;
								continue;
							}
							break;
						}
						case 9:
							goto IL_0230;
						case 10:
							goto IL_0230;
						case 11:
							goto IL_01BC;
						case 12:
							goto IL_0230;
						case 13:
							goto IL_0230;
						case 14:
							goto IL_0230;
						case 15:
							goto IL_0230;
						case 16:
							if (this.ᜂ.ᜍ().ᜂ() != null)
							{
								num3 = 29;
								continue;
							}
							goto IL_089B;
						case 17:
							goto IL_0230;
						case 18:
							goto IL_014E;
						case 19:
							if (spr᱅.\u19ED == null)
							{
								num3 = 3;
								continue;
							}
							goto IL_014E;
						case 20:
							goto IL_01BC;
						case 21:
							goto IL_0230;
						case 22:
							num3 = 10;
							continue;
						case 23:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0439;
							default:
							{
								if (false)
								{
								}
								int num4;
								string text;
								if (spr᱅.\u19ED.TryGetValue(text, out num4))
								{
									num3 = 24;
									continue;
								}
								goto IL_0230;
							}
							}
							break;
						case 24:
							num3 = 8;
							continue;
						case 25:
							goto IL_0230;
						case 26:
							goto IL_0230;
						case 27:
							goto IL_0230;
						case 28:
						{
							if (num2 >= (int)spr_u20DA.ᜑ().ᜄ())
							{
								num3 = 32;
								continue;
							}
							string text2 = spr_u.ᜀ(4);
							num5 = spr_u.ᜑ();
							num6 = spr_u.ᜑ();
							num7 = spr_u.ᜑ();
							num3 = 30;
							continue;
						}
						case 29:
							this.ᜂ.ᜄ(this.ᜂ.ᜍ().ᜂ().ᜀ(spr\u22ED.NameID.FullName));
							this.ᜂ.ᜀ(this.ᜂ.ᜍ().ᜂ().ᜁ(spr\u22ED.NameID.FullName));
							this.ᜂ.ᜁ(this.ᜂ.ᜍ().ᜂ().ᜁ(spr\u22ED.NameID.PostScriptName));
							this.ᜂ.ᜃ(this.ᜂ.ᜍ().ᜂ().ᜀ(spr\u22ED.NameID.FontFamily));
							this.ᜂ.ᜁ(this.ᜂ.ᜍ().ᜂ().ᜀ(spr\u22ED.NameID.FontSubfamily));
							num3 = 1;
							continue;
						case 30:
						{
							string text;
							string text2;
							if ((text = text2.ToLower().Trim()) != null)
							{
								num3 = 2;
								continue;
							}
							goto IL_0230;
						}
						case 31:
							goto IL_0230;
						case 32:
							this.ᜀ(PdfNamedAction.b("\ue38a\ue88c\uee8e\uf590", num), spr_u20DA.ᜁ(), spr_u);
							this.ᜀ(PdfNamedAction.b("\ue58a\uec8c\ue28e\uf490", num), spr_u20DA.ᜂ(), spr_u, false);
							this.ᜀ(PdfNamedAction.b("\ue68a\uec8c\uf78e\ue190", num), spr_u20DA.ᜇ(), spr_u);
							this.ᜀ(PdfNamedAction.b("\ue78a\ue28c\uec8e\uf090", num), spr_u20DA.ᜏ(), spr_u, false);
							this.ᜀ(PdfNamedAction.b("\ue88a\ue08c\uee8e\ue190", num), spr_u20DA.ᜐ(), spr_u, false);
							this.ᜀ(PdfNamedAction.b("\ue38a\ue58c\uea8e\uf090", num), spr_u20DA.ᜅ(), spr_u);
							this.ᜀ(PdfNamedAction.b("\ue38a\ue08cﮎ\ue990", num), spr_u20DA.ᜈ(), spr_u);
							this.ᜀ(PdfNamedAction.b("ﮊ\ue28cﲎ\ue590", num), spr_u20DA.ᜎ(), spr_u, false);
							this.ᜀ(PdfNamedAction.b("\uec8a\ue18c\uf68e\uf790", num), spr_u20DA.ᜊ(), spr_u, false);
							this.ᜀ(PdfNamedAction.b("\ue08a\ue88cﶎﾐ", num), spr_u20DA.ᜄ(), spr_u, false);
							this.ᜀ(PdfNamedAction.b("\ue88a\ueb8c\ue98e", num), spr_u20DA.ᜃ(), spr_u, false);
							this.ᜀ(PdfNamedAction.b("\ue88aﮌﮎ", num), spr_u20DA.ᜉ(), spr_u, false);
							this.ᜀ(PdfNamedAction.b("\ued8aﶌ\ue88eﲐ", num), spr_u20DA.ᜌ(), spr_u, false);
							this.ᜀ(PdfNamedAction.b("ﮊﾌ\uea8e\ue190", num), spr_u20DA.ᜍ(), spr_u, false);
							this.ᜀ(PdfNamedAction.b("쒊\ude8cꂎꎐ", num), spr_u20DA.ᜋ(), spr_u, false);
							this.ᜂ = new sprᜠ(this.ᜁ, spr_u20DA);
							num3 = 16;
							continue;
						}
						break;
						IL_014E:
						num3 = 23;
						continue;
						IL_01BC:
						num3 = 28;
						continue;
						IL_0230:
						num2++;
						num3 = 20;
						continue;
						IL_0439:
						spr_u20DA.ᜀ(new sprᦗ(spr_u2, num5, num6, num7));
						num3 = 5;
						continue;
						IL_089B:
						num3 = 0;
					}
				}
				IL_08A7:;
			}
			finally
			{
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_08E4;
					case 1:
						((IDisposable)spr_u).Dispose();
						num3 = 0;
						continue;
					}
					if (spr_u == null)
					{
						break;
					}
					num3 = 1;
				}
				IL_08E4:;
			}
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06004211 RID: 16913 RVA: 0x003527C0 File Offset: 0x003517C0
	private void ᜀ(string A_0, spr៤ A_1, spr\u2545 A_2)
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
		this.ᜀ(A_0, A_1, A_2, true);
	}

	// Token: 0x06004212 RID: 16914 RVA: 0x00352808 File Offset: 0x00351808
	private void ᜀ(string A_0, spr៤ A_1, spr\u2545 A_2, bool A_3)
	{
		int num = 11;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				if (A_1 == null)
				{
					num2 = 7;
					continue;
				}
				goto IL_0108;
			case 1:
				if (A_3)
				{
					num2 = 5;
					continue;
				}
				return;
			case 2:
				goto IL_014A;
			case 3:
				if ((ulong)A_1.ᜨ() < (ulong)A_2.ᜅ())
				{
					num2 = 2;
					continue;
				}
				goto IL_0076;
			case 4:
				num2 = 3;
				continue;
			case 5:
				num2 = 0;
				continue;
			case 7:
				goto IL_0071;
			}
			if (A_1 != null)
			{
				num2 = 4;
				continue;
			}
			IL_0076:
			num2 = 1;
		}
		IL_0071:
		throw new spr\u1A8E(string.Format(PdfNamedAction.b("\udd88\ue38a\ue88c꾎\ue390\uf692\ue494\ue296\uf098\ue99a\uf89cﮞ膠힢쒤얦얨캪趬袮쪰莲좴邶馸첺\udcbc첾\ue1c0귂\uaac4돆\ue9c8귊ꋌ뫎뿐럒ﯔ", num), A_0));
		IL_0108:
		throw new spr\u1A8E(string.Format(PdfNamedAction.b("\udd88\ue38a\ue88c꾎\ue390\uf692\ue494\ue296\uf098\ue99a\uf89cﮞ膠힢쒤얦얨캪趬袮쪰莲좴邶馸튺캼龾껀뛂뇄\ue7c6ꛈ귊\uedcc\ua9ce룐뿒냔淪律迚뗜뫞쇠藢諤触鷨쯪诬蛮鷰雲헴黶諸\udbfa鿼跾渀栂怄椆✈", num), A_0));
		IL_014A:
		try
		{
			long num3 = A_2.ᜊ();
			A_1.ᜀ(A_2);
			A_2.ᜀ(num3);
			return;
		}
		catch (EndOfStreamException ex)
		{
			if (spr\u23A2.ᜀ().ᜂ() != spr\u23A2.ParsingStrictness.Tolerant)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					throw new spr᠘(PdfNamedAction.b("쾈\ue48a\ue38cﮎ놐\ue392\uf494\ue596\uea98\uf29a\uf39c\uf89e膠욢\udda4쒦첨\udbaa\ud9ac욮\udeb0\uddb2", num), ex);
				}
			}
			return;
		}
		catch (Exception ex2)
		{
			throw new spr\u1A8E(string.Format(PdfNamedAction.b("\ud988\uea8aﾌﲎ\uf890ﶒ\uf294랖\uf698ﶚ붜\ueb9e삠솢즤슦覨貪횬龮첰钲閴\udfb6\ud8b8좺鶼\ud9beꃀꫂ꧄ꋆ귈\ue5ca", num), A_0), ex2);
		}
		goto IL_0108;
	}

	// Token: 0x04003016 RID: 12310
	private spr᥍ ᜀ;

	// Token: 0x04003017 RID: 12311
	private sprᢻ ᜁ;

	// Token: 0x04003018 RID: 12312
	private sprᜠ ᜂ;
}
