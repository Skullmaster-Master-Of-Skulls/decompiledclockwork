using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Font.PostScript.Objects;

// Token: 0x02000670 RID: 1648
internal class spr\u1D3A : spr\u22BE
{
	// Token: 0x06002F9E RID: 12190 RVA: 0x00279360 File Offset: 0x00278360
	public spr\u1D3A(spr\u19DF A_0, int A_1)
		: base(A_0)
	{
		this.ᜀ = A_1;
	}

	// Token: 0x06002F9F RID: 12191 RVA: 0x0027937C File Offset: 0x0027837C
	public new PSObjectTypeEnum ᜁ()
	{
		for (;;)
		{
			IL_004C:
			byte b = this.ᜀ.ᜀ(this.ᜁ);
			int num = 4;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E9;
				default:
					if (false)
					{
					}
					switch (num)
					{
					case 0:
						num = 2;
						continue;
					case 1:
						return PSObjectTypeEnum.Real;
					case 2:
						if (b >= 32)
						{
							num = 5;
							continue;
						}
						goto IL_00A1;
					case 3:
						if (b == 255)
						{
							num = 9;
							continue;
						}
						return PSObjectTypeEnum.Name;
					case 4:
						if (b != 28)
						{
							if (true)
							{
							}
							num = 0;
							continue;
						}
						return PSObjectTypeEnum.Int;
					case 5:
						num = 7;
						continue;
					case 6:
						if (this.ᜀ == 2)
						{
							num = 1;
							continue;
						}
						return PSObjectTypeEnum.Int;
					case 7:
						if (b < 255)
						{
							num = 8;
							continue;
						}
						goto IL_00A1;
					case 8:
						goto IL_00E9;
					case 9:
						num = 6;
						continue;
					}
					goto IL_004C;
					IL_00A1:
					num = 3;
					break;
				}
			}
		}
		return PSObjectTypeEnum.Real;
		IL_00E9:
		return PSObjectTypeEnum.Int;
	}

	// Token: 0x06002FA0 RID: 12192 RVA: 0x00279498 File Offset: 0x00278498
	public int ᜂ()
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
		return (int)this.ᜀ.ᜀ(this.ᜁ);
	}

	// Token: 0x06002FA1 RID: 12193 RVA: 0x002794E4 File Offset: 0x002784E4
	public int ᜃ()
	{
		switch (0)
		{
		default:
		{
			byte b;
			for (;;)
			{
				IL_007B:
				b = this.ᜀ.ᜀ(this.ᜁ);
				int num = 17;
				for (;;)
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
						switch (num)
						{
						case 0:
							if ((long)(this.ᜁ + 4) < this.ᜀ.ᜂ())
							{
								num = 3;
								continue;
							}
							return 0;
						case 1:
							if (b <= 250)
							{
								num = 2;
								continue;
							}
							num = 16;
							continue;
						case 2:
							num = 15;
							continue;
						case 3:
							goto IL_0179;
						case 4:
							num = 6;
							continue;
						case 5:
							goto IL_01F1;
						case 6:
							if ((long)(this.ᜁ + 1) < this.ᜀ.ᜂ())
							{
								num = 5;
								continue;
							}
							return 0;
						case 7:
							if ((long)(this.ᜁ + 2) < this.ᜀ.ᜂ())
							{
								num = 10;
								continue;
							}
							return 0;
						case 8:
							goto IL_0143;
						case 9:
							num = 0;
							continue;
						case 10:
							goto IL_034E;
						case 11:
							goto IL_02BB;
						case 12:
							if (true)
							{
							}
							num = 7;
							continue;
						case 13:
							if (b <= 246)
							{
								num = 8;
								continue;
							}
							num = 1;
							continue;
						case 14:
							if (b == 255)
							{
								num = 9;
								continue;
							}
							return 0;
						case 15:
							if ((long)(this.ᜁ + 1) < this.ᜀ.ᜂ())
							{
								num = 11;
								continue;
							}
							return 0;
						case 16:
							if (b <= 254)
							{
								num = 4;
								continue;
							}
							num = 14;
							continue;
						case 17:
							goto IL_00A3;
						}
						goto IL_007B;
					}
					IL_00A3:
					if (b == 28)
					{
						num = 12;
					}
					else
					{
						num = 13;
					}
				}
			}
			IL_0143:
			return (int)(b - 139);
			IL_0179:
			int num2 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			int num3 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			int num4 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			int num5 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			return (num2 << 24) | (num3 << 16) | (num4 << 8) | num5;
			IL_01F1:
			int num6 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			return -((int)(b - 251) * 256) - num6 - 108;
			IL_02BB:
			int num7 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			return (int)(b - 247) * 256 + num7 + 108;
			IL_034E:
			int num8 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			int num9 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			return (int)((short)((num8 << 8) | num9));
		}
		}
	}

	// Token: 0x06002FA2 RID: 12194 RVA: 0x0027986C File Offset: 0x0027886C
	public new double ᜀ()
	{
		switch (0)
		{
		default:
		{
			for (;;)
			{
				IL_004D:
				byte b = this.ᜀ.ᜀ(this.ᜁ);
				int num = 3;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0159;
					default:
						if (false)
						{
						}
						switch (num)
						{
						case 0:
							num = 1;
							continue;
						case 1:
							if ((long)(this.ᜁ + 4) < this.ᜀ.ᜂ())
							{
								if (true)
								{
								}
								num = 2;
								continue;
							}
							goto IL_015E;
						case 2:
							goto IL_0159;
						case 3:
							if (b == 255)
							{
								num = 0;
								continue;
							}
							goto IL_015E;
						}
						goto IL_004D;
					}
				}
			}
			IL_0159:
			int num2 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			int num3 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			int num4 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			int num5 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			short num6 = (short)((num2 << 8) | num3);
			int num7 = (num4 << 8) | num5;
			return (double)num6 + (double)num7 / 65536.0;
			IL_015E:
			return 0.0;
		}
		}
	}

	// Token: 0x06002FA3 RID: 12195 RVA: 0x002799E0 File Offset: 0x002789E0
	public string ᜄ()
	{
		int num = 10;
		switch (0)
		{
		default:
			for (;;)
			{
				byte b = this.ᜀ.ᜀ(this.ᜁ);
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (b > 31)
						{
							num2 = 6;
							continue;
						}
						byte b2 = b;
						num2 = 4;
						continue;
					}
					case 1:
						goto IL_0527;
					case 2:
						if ((long)(this.ᜁ + 1) < this.ᜀ.ᜂ())
						{
							num2 = 7;
							continue;
						}
						goto IL_054A;
					case 3:
						goto IL_03B9;
					case 4:
					{
						byte b2;
						switch (b2)
						{
						case 1:
							goto IL_053B;
						case 2:
						case 9:
						case 13:
						case 15:
						case 16:
						case 17:
						case 28:
							goto IL_0568;
						case 3:
							goto IL_045E;
						case 4:
							goto IL_03FA;
						case 5:
							goto IL_00B5;
						case 6:
							goto IL_0440;
						case 7:
							goto IL_0150;
						case 8:
							goto IL_04FD;
						case 10:
							goto IL_0141;
						case 11:
							goto IL_0097;
						case 12:
							num2 = 2;
							continue;
						case 14:
							goto IL_01E4;
						case 18:
							goto IL_00F1;
						case 19:
							goto IL_015F;
						case 20:
							goto IL_021B;
						case 21:
							goto IL_0202;
						case 22:
							goto IL_01D5;
						case 23:
							goto IL_022A;
						case 24:
							goto IL_0431;
						case 25:
							goto IL_03BE;
						case 26:
							goto IL_018C;
						case 27:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_03B9;
							default:
								goto IL_01B1;
							}
							break;
						case 29:
							goto IL_011E;
						case 30:
							goto IL_03DC;
						case 31:
							goto IL_046D;
						default:
							num2 = 9;
							continue;
						}
						break;
					}
					case 5:
					{
						int num3;
						switch (num3)
						{
						case 3:
							goto IL_0239;
						case 4:
							goto IL_00E2;
						case 5:
							goto IL_0088;
						case 6:
						case 7:
						case 8:
						case 13:
						case 16:
						case 17:
						case 19:
						case 25:
						case 31:
						case 32:
						case 33:
							goto IL_010F;
						case 9:
							goto IL_0559;
						case 10:
							goto IL_050C;
						case 11:
							goto IL_01C6;
						case 12:
							goto IL_052C;
						case 14:
							goto IL_047C;
						case 15:
							goto IL_00C4;
						case 18:
							goto IL_0079;
						case 20:
							goto IL_04EE;
						case 21:
							goto IL_04D0;
						case 22:
							goto IL_03CD;
						case 23:
							goto IL_017D;
						case 24:
							goto IL_044F;
						case 26:
							goto IL_01F3;
						case 27:
							goto IL_00A6;
						case 28:
							goto IL_04DF;
						case 29:
							goto IL_03EB;
						case 30:
							goto IL_0100;
						case 34:
							goto IL_016E;
						case 35:
							goto IL_00D3;
						case 36:
							goto IL_04C1;
						case 37:
							goto IL_0422;
						default:
							num2 = 3;
							continue;
						}
						break;
					}
					case 6:
						goto IL_0074;
					case 7:
					{
						this.ᜁ++;
						int num4 = (int)this.ᜀ.ᜀ(this.ᜁ);
						int num3 = num4;
						num2 = 5;
						continue;
					}
					case 8:
						goto IL_0415;
					case 9:
						num2 = 8;
						continue;
					}
					break;
					IL_03B9:
					num2 = 1;
				}
			}
			IL_0074:
			throw new spr\u208D(PdfNamedAction.b("\udd87\ue489\ue78b\ue18d\ue78fﲑ뒓秊流\uf099鍊ﶝ풟芡킣\udfa5\ud8a7쾩貫잭\udeaf銱쒳쒵ힷ\uddb9캻\udfbd궿\uecc1", num));
			IL_0079:
			return PdfNamedAction.b("\uec87\uf889\ue38bﺍ", num);
			IL_0088:
			return PdfNamedAction.b("\ue687\ue589\uf88b", num);
			IL_0097:
			return PdfNamedAction.b("慎\uef89\uf88bﮍ\ue28fﲑ", num);
			IL_00A6:
			return PdfNamedAction.b("\uec87ﾉﲋ", num);
			IL_00B5:
			return PdfNamedAction.b("慎\ue689\ue58b\ue08d\uf58f\ue691ﮓ", num);
			IL_00C4:
			return PdfNamedAction.b("\ued87ﮉ", num);
			IL_00D3:
			return PdfNamedAction.b("\uee87\ue689\ue98b\uf68d", num);
			IL_00E2:
			return PdfNamedAction.b("\ue787\uf889", num);
			IL_00F1:
			return PdfNamedAction.b("\ue087黎\uf88b\ueb8dﶏ晴煉", num);
			IL_0100:
			return PdfNamedAction.b("慎\ue589\ue08b\ue28d", num);
			IL_010F:
			return PdfNamedAction.b("욇ꖉ춋", num);
			IL_011E:
			return PdfNamedAction.b("\ueb87\ueb89\ue08b\ue28d\uf78f\ue191\ue193\uf495\uea97", num);
			IL_0141:
			return PdfNamedAction.b("\ueb87\ueb89\ue08b\ue28d\ue38f\ue791\uf693\ue495", num);
			IL_0150:
			return PdfNamedAction.b("ﺇ\ue689\ue58b\ue08d\uf58f\ue691ﮓ", num);
			IL_015F:
			return PdfNamedAction.b("\ue087\ue389\ue28b揄ﶏ\uf391\ue793ﶕ", num);
			IL_016E:
			return PdfNamedAction.b("\ue087\uec89\ue08b\ueb8d\ue88f", num);
			IL_017D:
			return PdfNamedAction.b("慎\ueb89\ue28b\uea8dﾏﾑ", num);
			IL_018C:
			return PdfNamedAction.b("ﺇﲉ\uef8bﮍ\ue28f\ue491\uf193\ue295\uf797", num);
			IL_01B1:
			if (false)
			{
			}
			return PdfNamedAction.b("\ue087\ue289\uef8bﮍ\ue28f\ue491\uf193\ue295\uf797", num);
			IL_01C6:
			return PdfNamedAction.b("ﮇﾉ\uee8b", num);
			IL_01D5:
			return PdfNamedAction.b("\ue087\ue789\ue38b\uf88d\uf58f\ue691ﮓ", num);
			IL_01E4:
			return PdfNamedAction.b("\ued87\ue489\ue88b\ued8d\uf88f\uf391\ue693", num);
			IL_01F3:
			return PdfNamedAction.b("ﮇﮉﺋ揄", num);
			IL_0202:
			return PdfNamedAction.b("慎\ue789\ue38b\uf88d\uf58f\ue691ﮓ", num);
			IL_021B:
			return PdfNamedAction.b("\ueb87\ue489\uf88bﲍﶏ\uf391\ue793ﶕ", num);
			IL_022A:
			return PdfNamedAction.b("ﺇ黎\uf88b\ueb8dﶏ晴煉", num);
			IL_0239:
			return PdfNamedAction.b("\ue987\ue489\ue88b", num);
			IL_03BE:
			return PdfNamedAction.b("慎\ue689\ue58b\ue08d\uf58f\uf191\ue193\ue495\uee97ﾙ", num);
			IL_03CD:
			return PdfNamedAction.b("\ue187\uec89\ue98b\ue28d\ue38f\uf791", num);
			IL_03DC:
			return PdfNamedAction.b("ﺇ\ue289\uef8bﮍ\ue28f\ue491\uf193\ue295\uf797", num);
			IL_03EB:
			return PdfNamedAction.b("\ue187\ue489\ue88b\ueb8d\ue88f", num);
			IL_03FA:
			return PdfNamedAction.b("ﺇ\ue789\ue38b\uf88d\uf58f\ue691ﮓ", num);
			IL_0415:
			if (true)
			{
			}
			goto IL_0568;
			IL_0422:
			return PdfNamedAction.b("\uee87\ue689\ue98b\uf68dꆏ", num);
			IL_0431:
			return PdfNamedAction.b("慎\ue989曆ﲍ\ue68f\uf791\uf893ﾕ\uf697ﾙ", num);
			IL_0440:
			return PdfNamedAction.b("\ue087\ue689\ue58b\ue08d\uf58f\ue691ﮓ", num);
			IL_044F:
			return PdfNamedAction.b("\ue587ﾉ\ue08b", num);
			IL_045E:
			return PdfNamedAction.b("ﺇ黎\uf88b\ueb8dﶏ", num);
			IL_046D:
			return PdfNamedAction.b("\ue087ﲉ\uef8bﮍ\ue28f\ue491\uf193\ue295\uf797", num);
			IL_047C:
			return PdfNamedAction.b("\ue687\uef89\ueb8b", num);
			IL_04C1:
			return PdfNamedAction.b("\ue087\uec89\ue08b\ueb8d\ue88fꎑ", num);
			IL_04D0:
			return PdfNamedAction.b("\uef87\uef89\uf88b", num);
			IL_04DF:
			return PdfNamedAction.b("\ued87\uf289\uef8b\ue68d", num);
			IL_04EE:
			return PdfNamedAction.b("\uf887ﾉ\uf88b", num);
			IL_04FD:
			return PdfNamedAction.b("慎\uf889\uef8bﮍ\ue28f\ue491\uf193\ue295\uf797", num);
			IL_050C:
			return PdfNamedAction.b("\ue987\uee89\ue88b", num);
			IL_0527:
			goto IL_010F;
			IL_052C:
			return PdfNamedAction.b("\uec87\ue389懲", num);
			IL_053B:
			return PdfNamedAction.b("\ue087黎\uf88b\ueb8dﶏ", num);
			IL_054A:
			return PdfNamedAction.b("욇ꖉ춋", num);
			IL_0559:
			return PdfNamedAction.b("\ue987\ue889ﾋ", num);
			IL_0568:
			return PdfNamedAction.b("욇ꖉ춋", num);
		}
	}

	// Token: 0x04002706 RID: 9990
	private new int ᜀ;
}
