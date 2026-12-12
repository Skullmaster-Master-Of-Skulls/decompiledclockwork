using System;
using System.Globalization;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Font.PostScript.Objects;

// Token: 0x02000C5D RID: 3165
internal class spr\u2182 : spr\u22BE
{
	// Token: 0x0600621D RID: 25117 RVA: 0x004E04EC File Offset: 0x004DF4EC
	public spr\u2182(spr\u19DF A_0)
		: base(A_0)
	{
	}

	// Token: 0x0600621E RID: 25118 RVA: 0x004E0500 File Offset: 0x004DF500
	public new PSObjectTypeEnum ᜁ()
	{
		for (;;)
		{
			byte b = this.ᜀ.ᜀ(this.ᜁ);
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00C7;
				case 1:
					if (b >= 32)
					{
						num = 5;
						continue;
					}
					goto IL_0063;
				case 2:
					if (b >= 28)
					{
						num = 4;
						continue;
					}
					goto IL_00C7;
				case 3:
					if (b == 30)
					{
						num = 7;
						continue;
					}
					return PSObjectTypeEnum.Name;
				case 4:
					num = 9;
					continue;
				case 5:
					num = 8;
					continue;
				case 6:
					goto IL_00E4;
				case 7:
					return PSObjectTypeEnum.Real;
				case 8:
					IL_0093:
					if (b <= 254)
					{
						num = 6;
						continue;
					}
					goto IL_0063;
				case 9:
					if (b > 29)
					{
						num = 0;
						continue;
					}
					goto IL_00E4;
				}
				break;
				IL_0063:
				if (true)
				{
				}
				num = 3;
				continue;
				IL_00E4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0093;
				default:
					goto IL_00FA;
				}
				IL_00C7:
				num = 1;
			}
		}
		return PSObjectTypeEnum.Real;
		IL_00FA:
		if (false)
		{
		}
		return PSObjectTypeEnum.Int;
	}

	// Token: 0x0600621F RID: 25119 RVA: 0x004E0610 File Offset: 0x004DF610
	public int ᜂ()
	{
		switch (0)
		{
		default:
		{
			byte b;
			for (;;)
			{
				b = this.ᜀ.ᜀ(this.ᜁ);
				int num = 10;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_023C;
					case 1:
						if (b <= 250)
						{
							num = 14;
							continue;
						}
						num = 17;
						continue;
					case 2:
						num = 4;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01F2;
						default:
							if (false)
							{
							}
							num = 16;
							continue;
						}
						break;
					case 4:
						if ((long)(this.ᜁ + 4) < this.ᜀ.ᜂ())
						{
							num = 0;
							continue;
						}
						return 0;
					case 5:
						if (b == 29)
						{
							num = 2;
							continue;
						}
						num = 9;
						continue;
					case 6:
						if ((long)(this.ᜁ + 1) < this.ᜀ.ᜂ())
						{
							num = 15;
							continue;
						}
						return 0;
					case 7:
						if (true)
						{
						}
						if ((long)(this.ᜁ + 1) < this.ᜀ.ᜂ())
						{
							num = 13;
							continue;
						}
						return 0;
					case 8:
						num = 7;
						continue;
					case 9:
						goto IL_01F2;
					case 10:
						if (b == 28)
						{
							num = 3;
							continue;
						}
						num = 5;
						continue;
					case 11:
						goto IL_02DB;
					case 12:
						goto IL_0206;
					case 13:
						goto IL_0134;
					case 14:
						num = 6;
						continue;
					case 15:
						goto IL_01AC;
					case 16:
						if ((long)(this.ᜁ + 2) < this.ᜀ.ᜂ())
						{
							num = 11;
							continue;
						}
						return 0;
					case 17:
						if (b <= 254)
						{
							num = 8;
							continue;
						}
						return 0;
					}
					break;
					IL_01F2:
					if (b <= 246)
					{
						num = 12;
					}
					else
					{
						num = 1;
					}
				}
			}
			IL_0134:
			int num2 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			return -((int)(b - 251) * 256) - num2 - 108;
			IL_01AC:
			int num3 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			return (int)(b - 247) * 256 + num3 + 108;
			IL_0206:
			return (int)(b - 139);
			IL_023C:
			int num4 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			int num5 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			int num6 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			int num7 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			return (num4 << 24) | (num5 << 16) | (num6 << 8) | num7;
			IL_02DB:
			int num8 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			int num9 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			return (int)((short)((num8 << 8) | num9));
		}
		}
	}

	// Token: 0x06006220 RID: 25120 RVA: 0x004E0990 File Offset: 0x004DF990
	public new double ᜀ()
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			StringBuilder stringBuilder;
			for (;;)
			{
				byte b = this.ᜀ.ᜀ(++this.ᜁ);
				stringBuilder = new StringBuilder();
				bool flag = true;
				bool flag2 = false;
				int num2 = 24;
				for (;;)
				{
					byte b2;
					byte b3;
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						goto IL_010B;
					case 1:
						num2 = 16;
						continue;
					case 2:
						num2 = 7;
						continue;
					case 3:
						if (flag)
						{
							num2 = 13;
							continue;
						}
						goto IL_0215;
					case 4:
						if (flag)
						{
							num2 = 18;
							continue;
						}
						b2 = b & 15;
						num2 = 0;
						continue;
					case 5:
						goto IL_01F1;
					case 6:
						goto IL_01F1;
					case 7:
						if (b2 <= 9)
						{
							num2 = 21;
							continue;
						}
						goto IL_028E;
					case 8:
						goto IL_01F1;
					case 9:
						if (b2 >= 0)
						{
							num2 = 2;
							continue;
						}
						goto IL_028E;
					case 10:
						if (flag2)
						{
							num2 = 17;
							continue;
						}
						num2 = 4;
						continue;
					case 11:
						goto IL_0210;
					case 12:
						switch (b3)
						{
						case 10:
							stringBuilder.Append(CultureInfo.InvariantCulture.NumberFormat.NumberDecimalSeparator);
							num2 = 8;
							continue;
						case 11:
							stringBuilder.Append(PdfNamedAction.b("잁", num));
							num2 = 14;
							continue;
						case 12:
							stringBuilder.Append(PdfNamedAction.b("잁\ua983", num));
							num2 = 22;
							continue;
						case 13:
							goto IL_01F1;
						case 14:
							stringBuilder.Append(PdfNamedAction.b("꾁", num));
							num2 = 6;
							continue;
						case 15:
							flag2 = true;
							num2 = 5;
							continue;
						default:
							num2 = 1;
							continue;
						}
						break;
					case 13:
						b = this.ᜀ.ᜀ(++this.ᜁ);
						num2 = 20;
						continue;
					case 14:
						goto IL_01F1;
					case 15:
						goto IL_01F1;
					case 16:
						goto IL_01F1;
					case 17:
						goto IL_0234;
					case 18:
						b2 = (byte)(b >> 4);
						num2 = 19;
						continue;
					case 19:
						goto IL_010B;
					case 20:
						goto IL_0215;
					case 21:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0210;
						default:
							if (false)
							{
							}
							stringBuilder.Append(b2);
							num2 = 15;
							continue;
						}
						break;
					case 22:
						goto IL_01F1;
					case 23:
						if (!flag2)
						{
							num2 = 11;
							continue;
						}
						goto IL_0327;
					case 24:
						goto IL_0215;
					}
					break;
					IL_010B:
					num2 = 9;
					continue;
					IL_01F1:
					num2 = 23;
					continue;
					IL_0210:
					flag = !flag;
					num2 = 3;
					continue;
					IL_0215:
					num2 = 10;
					continue;
					IL_028E:
					b3 = b2;
					num2 = 12;
				}
			}
			IL_0234:
			IL_0327:
			return double.Parse(stringBuilder.ToString(), CultureInfo.InvariantCulture);
		}
		}
	}

	// Token: 0x06006221 RID: 25121 RVA: 0x004E0CD4 File Offset: 0x004DFCD4
	public string ᜃ()
	{
		int num = 9;
		switch (0)
		{
		default:
			for (;;)
			{
				byte b = this.ᜀ.ᜀ(this.ᜁ);
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_007E;
					case 1:
						goto IL_00CA;
					case 2:
						goto IL_009E;
					case 3:
					{
						int num3;
						switch (num3)
						{
						case 9:
							goto IL_0236;
						case 10:
							goto IL_0308;
						case 11:
							goto IL_00CF;
						case 12:
							goto IL_0083;
						case 13:
							goto IL_0209;
						case 14:
							goto IL_01FA;
						case 15:
						case 16:
							goto IL_00DE;
						case 17:
							goto IL_00AF;
						case 18:
							goto IL_018C;
						case 19:
							goto IL_02C3;
						default:
							num2 = 7;
							continue;
						}
						break;
					}
					case 4:
						num2 = 1;
						continue;
					case 5:
						if ((long)(this.ᜁ + 1) < this.ᜀ.ᜂ())
						{
							num2 = 9;
							continue;
						}
						goto IL_019B;
					case 6:
					{
						if (b > 31)
						{
							num2 = 0;
							continue;
						}
						byte b2 = b;
						num2 = 8;
						continue;
					}
					case 7:
						num2 = 2;
						continue;
					case 8:
					{
						byte b2;
						switch (b2)
						{
						case 6:
							goto IL_01DC;
						case 7:
							goto IL_01CD;
						case 8:
							goto IL_00A0;
						case 9:
							goto IL_0161;
						case 10:
							goto IL_0245;
						case 11:
							goto IL_01EB;
						case 12:
							num2 = 5;
							continue;
						case 13:
						case 14:
						case 15:
						case 16:
						case 17:
						case 18:
							goto IL_0317;
						case 19:
							goto IL_01AA;
						case 20:
							goto IL_0227;
						case 21:
							goto IL_0218;
						default:
							if (true)
							{
							}
							num2 = 4;
							continue;
						}
						break;
					}
					case 9:
					{
						this.ᜁ++;
						int num4 = (int)this.ᜀ.ᜀ(this.ᜁ);
						int num3 = num4;
						num2 = 3;
						continue;
					}
					}
					break;
				}
			}
			IL_007E:
			throw new spr\u208D(PdfNamedAction.b("튆\ue788\ue08a\ue28c\uf88eﾐ뎒杖\uf596\uf398ﺚﺜ\ueb9e膠힢\udca4\ud7a6첨讪쒬솮醰쎲잴\ud8b6\udeb8즺\udcbc튾\uefc0", num));
			IL_0083:
			return PdfNamedAction.b("풆ﶈ\uee8a\ue08c\udc8eﾐ\uf292\ue594\udf96", num);
			IL_009E:
			goto IL_00DE;
			IL_00A0:
			return PdfNamedAction.b("솆\ue888\ue68a\ue48c\ue38e\ue890톒璉\ue296ﲘ\ue89a", num);
			IL_00AF:
			return PdfNamedAction.b("쮆\ue888\ue58a\uea8c搜\uf090\uf492\uf094킖\ueb98\uf49a\ue89c\uef9e", num);
			IL_00CA:
			goto IL_0317;
			IL_00CF:
			return PdfNamedAction.b("얆\ue588ﺊ\ue88c즎\ue490\ue992\uef94", num);
			IL_00DE:
			return PdfNamedAction.b("즆Ꚉ쪊", num);
			IL_0161:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_01CD:
				return PdfNamedAction.b("좆ﶈ\ue38a\ue88cﶎ펐ﾒ\ue094\uf296\uea98", num);
			default:
				if (false)
				{
				}
				return PdfNamedAction.b("솆\ue888\ue68a\ue48c\ue38e\ue890\udc92\ue194ﾖﲘ\ue99a\udf9c\uf39e풠욢횤", num);
			}
			IL_018C:
			return PdfNamedAction.b("슆\uf188ﮊ\uec8c\ue18e\ue290朗杖練\udf98漢ﺜ\ueb9e캠톢", num);
			IL_019B:
			return PdfNamedAction.b("즆Ꚉ쪊", num);
			IL_01AA:
			return PdfNamedAction.b("풆ﲈ\ue98aﾌﲎ", num);
			IL_01DC:
			return PdfNamedAction.b("얆\ue588ﺊ\ue88c\ud98e\uf090ﾒ\ue094\uf296\uea98", num);
			IL_01EB:
			return PdfNamedAction.b("풆ﶈ\uef8a\udb8c\ud88e", num);
			IL_01FA:
			return PdfNamedAction.b("솆\ue688力\uee8c\uea8e펐ﲒ璉\uf396", num);
			IL_0209:
			return PdfNamedAction.b("풆ﶈ\uee8a\ue08c\udc8eﾐ\uf292\ue594솖", num);
			IL_0218:
			return PdfNamedAction.b("\ue986\ue688\ue68a\ue48c\ue18e\uf090ﾒ슔ﺖﶘ\uef9a\uf59c잞", num);
			IL_0227:
			return PdfNamedAction.b("\ue386\uec88\ued8a\uec8c搜\ufd90\ue792슔ﺖﶘ\uef9a\uf59c잞", num);
			IL_0236:
			return PdfNamedAction.b("얆\ue588ﺊ\ue88c\udc8e\uf290\uf292璉\uf296", num);
			IL_0245:
			return PdfNamedAction.b("풆ﶈ\uef8a얌\ud88e", num);
			IL_02C3:
			return PdfNamedAction.b("\uee86\ue788\ue28a歷\ue68e\uf090ﾒ잔\uf696\uf798ﾚ\uf29c\uf29e\uf2a0욢삤쎦", num);
			IL_0308:
			return PdfNamedAction.b("얆\ue588ﺊ\ue88c\udc8e戀朗\uf394\ue396", num);
			IL_0317:
			return PdfNamedAction.b("즆Ꚉ쪊", num);
		}
	}
}
