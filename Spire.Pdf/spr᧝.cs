using System;
using System.Globalization;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Font.PostScript.Objects;

// Token: 0x0200066F RID: 1647
internal class spr\u19DD : spr\u22BE
{
	// Token: 0x06002F98 RID: 12184 RVA: 0x00278670 File Offset: 0x00277670
	public spr\u19DD(spr\u19DF A_0)
		: base(A_0)
	{
	}

	// Token: 0x06002F99 RID: 12185 RVA: 0x00278684 File Offset: 0x00277684
	public new PSObjectTypeEnum ᜁ()
	{
		for (;;)
		{
			byte b = this.ᜀ.ᜀ(this.ᜁ);
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004A;
					default:
						if (false)
						{
						}
						goto IL_00E3;
					}
					break;
				case 1:
					goto IL_004A;
				case 2:
					if (b > 29)
					{
						num = 0;
						continue;
					}
					return PSObjectTypeEnum.Int;
				case 3:
					num = 2;
					continue;
				case 4:
					if (b >= 32)
					{
						num = 6;
						continue;
					}
					goto IL_005C;
				case 5:
					if (b == 30)
					{
						num = 8;
						continue;
					}
					return PSObjectTypeEnum.Name;
				case 6:
					num = 7;
					continue;
				case 7:
					if (b <= 254)
					{
						num = 9;
						continue;
					}
					goto IL_005C;
				case 8:
					return PSObjectTypeEnum.Real;
				case 9:
					return PSObjectTypeEnum.Int;
				}
				break;
				IL_004A:
				if (b >= 28)
				{
					num = 3;
					continue;
				}
				goto IL_00E3;
				IL_005C:
				if (true)
				{
				}
				num = 5;
				continue;
				IL_00E3:
				num = 4;
			}
		}
		return PSObjectTypeEnum.Real;
	}

	// Token: 0x06002F9A RID: 12186 RVA: 0x0027879C File Offset: 0x0027779C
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
				int num = 11;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if ((long)(this.ᜁ + 2) < this.ᜀ.ᜂ())
						{
							num = 2;
							continue;
						}
						goto IL_0353;
					case 1:
						goto IL_0203;
					case 2:
						goto IL_02BC;
					case 3:
						goto IL_0127;
					case 4:
						if (b <= 246)
						{
							num = 1;
							continue;
						}
						goto IL_0266;
					case 5:
						if (b == 29)
						{
							num = 7;
							continue;
						}
						num = 4;
						continue;
					case 6:
						if ((long)(this.ᜁ + 4) < this.ᜀ.ᜂ())
						{
							num = 14;
							continue;
						}
						goto IL_0353;
					case 7:
						num = 6;
						continue;
					case 8:
						goto IL_019F;
					case 9:
						num = 0;
						continue;
					case 10:
						num = 17;
						continue;
					case 11:
						if (b == 28)
						{
							num = 9;
							continue;
						}
						num = 5;
						continue;
					case 12:
						if (b <= 250)
						{
							num = 16;
							continue;
						}
						num = 15;
						continue;
					case 13:
						if ((long)(this.ᜁ + 1) < this.ᜀ.ᜂ())
						{
							num = 8;
							continue;
						}
						goto IL_0353;
					case 14:
						goto IL_0239;
					case 15:
						if (b <= 254)
						{
							num = 10;
							continue;
						}
						goto IL_0353;
					case 16:
						num = 13;
						continue;
					case 17:
						if (true)
						{
						}
						if ((long)(this.ᜁ + 1) < this.ᜀ.ᜂ())
						{
							num = 3;
							continue;
						}
						goto IL_0353;
					}
					break;
					IL_0266:
					num = 12;
					continue;
					IL_0353:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0266;
					default:
						goto IL_0369;
					}
				}
			}
			IL_0127:
			int num2 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			return -((int)(b - 251) * 256) - num2 - 108;
			IL_019F:
			int num3 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			return (int)(b - 247) * 256 + num3 + 108;
			IL_0203:
			return (int)(b - 139);
			IL_0239:
			int num4 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			int num5 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			int num6 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			int num7 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			return (num4 << 24) | (num5 << 16) | (num6 << 8) | num7;
			IL_02BC:
			int num8 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			int num9 = (int)this.ᜀ.ᜀ(++this.ᜁ);
			return (int)((short)((num8 << 8) | num9));
			IL_0369:
			if (false)
			{
			}
			return 0;
		}
		}
	}

	// Token: 0x06002F9B RID: 12187 RVA: 0x00278B1C File Offset: 0x00277B1C
	public new double ᜀ()
	{
		int num = 13;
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
				int num2 = 1;
				for (;;)
				{
					byte b2;
					byte b3;
					switch (num2)
					{
					case 0:
						b = this.ᜀ.ᜀ(++this.ᜁ);
						num2 = 20;
						continue;
					case 1:
						goto IL_0215;
					case 2:
						stringBuilder.Append(b2);
						num2 = 22;
						continue;
					case 3:
						goto IL_01CF;
					case 4:
						goto IL_01F1;
					case 5:
						goto IL_0234;
					case 6:
						goto IL_01F1;
					case 7:
						goto IL_01F1;
					case 8:
						if (true)
						{
						}
						goto IL_010B;
					case 9:
						goto IL_010B;
					case 10:
						if (flag)
						{
							num2 = 0;
							continue;
						}
						goto IL_0215;
					case 11:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01CF;
						default:
							if (false)
							{
							}
							num2 = 16;
							continue;
						}
						break;
					case 12:
						if (flag2)
						{
							num2 = 5;
							continue;
						}
						num2 = 15;
						continue;
					case 13:
						b2 = (byte)(b >> 4);
						num2 = 9;
						continue;
					case 14:
						goto IL_01F1;
					case 15:
						if (flag)
						{
							num2 = 13;
							continue;
						}
						b2 = b & 15;
						num2 = 8;
						continue;
					case 16:
						goto IL_01F1;
					case 17:
						flag = !flag;
						num2 = 10;
						continue;
					case 18:
						if (b2 >= 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_028E;
					case 19:
						goto IL_01F1;
					case 20:
						goto IL_0215;
					case 21:
						if (b2 <= 9)
						{
							num2 = 2;
							continue;
						}
						goto IL_028E;
					case 22:
						goto IL_01F1;
					case 23:
						if (!flag2)
						{
							num2 = 17;
							continue;
						}
						goto IL_0327;
					case 24:
						switch (b3)
						{
						case 10:
							stringBuilder.Append(CultureInfo.InvariantCulture.NumberFormat.NumberDecimalSeparator);
							num2 = 14;
							continue;
						case 11:
							stringBuilder.Append(PdfNamedAction.b("캊", num));
							num2 = 19;
							continue;
						case 12:
							stringBuilder.Append(PdfNamedAction.b("캊ꂌ", num));
							num2 = 4;
							continue;
						case 13:
							goto IL_01F1;
						case 14:
							stringBuilder.Append(PdfNamedAction.b("Ꚋ", num));
							num2 = 7;
							continue;
						case 15:
							flag2 = true;
							num2 = 6;
							continue;
						default:
							num2 = 11;
							continue;
						}
						break;
					}
					break;
					IL_010B:
					num2 = 18;
					continue;
					IL_01CF:
					num2 = 21;
					continue;
					IL_01F1:
					num2 = 23;
					continue;
					IL_0215:
					num2 = 12;
					continue;
					IL_028E:
					b3 = b2;
					num2 = 24;
				}
			}
			IL_0234:
			IL_0327:
			return double.Parse(stringBuilder.ToString(), CultureInfo.InvariantCulture);
		}
		}
	}

	// Token: 0x06002F9C RID: 12188 RVA: 0x00278E60 File Offset: 0x00277E60
	public string ᜃ()
	{
		int num = 11;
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
						goto IL_0146;
					case 1:
					{
						byte b2;
						switch (b2)
						{
						case 0:
							goto IL_03D5;
						case 1:
							goto IL_02FE;
						case 2:
							goto IL_00B5;
						case 3:
							goto IL_0178;
						case 4:
							goto IL_0169;
						case 5:
							goto IL_0097;
						case 6:
						case 7:
						case 8:
						case 9:
						case 10:
						case 11:
							goto IL_047E;
						case 12:
							num2 = 9;
							continue;
						case 13:
							goto IL_02C2;
						case 14:
							goto IL_010D;
						case 15:
							goto IL_0187;
						case 16:
							goto IL_02EF;
						case 17:
							goto IL_02B3;
						case 18:
							goto IL_02E0;
						default:
							num2 = 5;
							continue;
						}
						break;
					}
					case 2:
						num2 = 0;
						continue;
					case 3:
					{
						int num3;
						switch (num3)
						{
						case 0:
							goto IL_0295;
						case 1:
							goto IL_0399;
						case 2:
							goto IL_03B7;
						case 3:
							goto IL_038A;
						case 4:
							goto IL_00FE;
						case 5:
							goto IL_0088;
						case 6:
							goto IL_030D;
						case 7:
							goto IL_040C;
						case 8:
							goto IL_02A4;
						case 9:
						case 10:
						case 11:
						case 12:
						case 13:
						case 14:
						case 15:
						case 16:
						case 17:
						case 18:
						case 19:
						case 24:
						case 25:
						case 26:
						case 27:
						case 28:
						case 29:
							goto IL_03FD;
						case 20:
							goto IL_0460;
						case 21:
							goto IL_00C4;
						case 22:
							goto IL_0079;
						case 23:
							goto IL_046F;
						case 30:
							goto IL_0451;
						case 31:
							goto IL_01A5;
						case 32:
							goto IL_02D1;
						case 33:
							goto IL_00A6;
						case 34:
							goto IL_03A8;
						case 35:
							goto IL_011C;
						case 36:
							goto IL_0196;
						case 37:
							goto IL_00D3;
						case 38:
							goto IL_03C6;
						default:
							num2 = 2;
							continue;
						}
						break;
					}
					case 4:
					{
						this.ᜁ++;
						int num4 = (int)this.ᜀ.ᜀ(this.ᜁ);
						int num3 = num4;
						num2 = 3;
						continue;
					}
					case 5:
						num2 = 8;
						continue;
					case 6:
					{
						if (b > 31)
						{
							num2 = 7;
							continue;
						}
						byte b2 = b;
						num2 = 1;
						continue;
					}
					case 7:
						goto IL_0074;
					case 8:
						goto IL_03F0;
					case 9:
						if ((long)(this.ᜁ + 1) < this.ᜀ.ᜂ())
						{
							num2 = 4;
							continue;
						}
						goto IL_012B;
					}
					break;
				}
			}
			IL_0074:
			throw new spr\u208D(PdfNamedAction.b("\udc88\ue58a\ue68c\ue08e\ue690ﶒ떔\uf896ﮘ\uf19a\uf89cﲞ햠莢톤\udea6\ud9a8캪趬욮\udfb0鎲어얶횸\udcba쾼\udebe곀\uedc2", num));
			IL_0079:
			return PdfNamedAction.b("쮈\uea8aﺌ\uea8e힐ﲒﮔ\ue396힘漢\uf09c爵", num);
			IL_0088:
			return PdfNamedAction.b("\ud988\uea8a\ue48c\ue18e\ue590잒\uec94\ue796ﲘ", num);
			IL_0097:
			return PdfNamedAction.b("쾈\ue48a\ue38cﮎ펐톒杖\uef96", num);
			IL_00A6:
			return PdfNamedAction.b("쪈슊즌즎ﺐﶒ\ue194쎖\ue098\ueb9a\uf89c", num);
			IL_00B5:
			return PdfNamedAction.b("쾈ﺊ\ue18c\ue38e\udf90\uf292\uf894\uf296", num);
			IL_00C4:
			return PdfNamedAction.b("\ud988\ue48aﺌﮎ슐\uf092\ue794ﺖ\ue998\uef9a", num);
			IL_00D3:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_03A8:
				return PdfNamedAction.b("쪈슊즌첎ﺐ\ue692ﮔ\ue396", num);
			default:
				if (false)
				{
				}
				return PdfNamedAction.b("쾈쾊\ude8c\uea8e\ufd90\uf692\uf694\ue396", num);
			}
			IL_00FE:
			return PdfNamedAction.b("\udc88\ue58a\ue98c\uea8e\ue390ﾒﲔ練ﲘ쾚\uf59c\uf69e슠좢쮤슦\udaa8\ud8aa", num);
			IL_010D:
			return PdfNamedAction.b("톈\ude8a쒌쮎", num);
			IL_011C:
			return PdfNamedAction.b("\udc88슊즌춎\uf090\ue092\uf094", num);
			IL_012B:
			return PdfNamedAction.b("있ꒊ첌", num);
			IL_0146:
			goto IL_03FD;
			IL_0169:
			return PdfNamedAction.b("\ude88\uee8a\ue48c\ue88e戀\ue792", num);
			IL_0178:
			return PdfNamedAction.b("쾈\uea8a\ue08c\ue68e\ufd90\uea92\udb94\uf696\uf498ﺚ", num);
			IL_0187:
			return PdfNamedAction.b("\uea88\ue38a\uec8cﶎ\ue290\uf692\ue194", num);
			IL_0196:
			return PdfNamedAction.b("쾈쾊첌ﶎ\ue390\uf292\uec94", num);
			IL_01A5:
			return PdfNamedAction.b("쪈슊즌즎ﺐﶒ\ue194솖ﲘ\ue99a\uee9c\uf69e캠춢", num);
			IL_0295:
			return PdfNamedAction.b("쪈\ue48aﶌ\uf68e\ue390朗\uf294ﾖ\ued98", num);
			IL_02A4:
			return PdfNamedAction.b("\uda88ﾊﾌ\ue08e敖\uf692슔ﺖﶘ\uef9a\uf59c", num);
			IL_02B3:
			return PdfNamedAction.b("쪈\ue38a\uec8cﶎ슐\ue792\ue794ﺖ\uf798ﲚ\uee9c", num);
			IL_02C2:
			return PdfNamedAction.b("\udc88\ue58a\ue48cﺎ\ue490\uf692\udc94펖", num);
			IL_02D1:
			return PdfNamedAction.b("쪈슊즌즎ﺐﶒ\ue194얖ﲘ\ued9a\uf49c\uec9e좠첢쮤", num);
			IL_02E0:
			return PdfNamedAction.b("\ud988力\ue48c年\uf090\ue792\uf094", num);
			IL_02EF:
			return PdfNamedAction.b("첈\ue58a\uee8c\ue08e\uf590朗ﮔ\uf096", num);
			IL_02FE:
			return PdfNamedAction.b("있\ue48a歷\ue68e\uf290\uf692", num);
			IL_030D:
			return PdfNamedAction.b("쪈\ue38a\uec8cﶎ\ue290\ue792\ue794ﺖ\uf798ﲚ즜\ue69e토욢", num);
			IL_038A:
			return PdfNamedAction.b("\udc88\ue58a\ue98c\uea8e\ue390ﾒﲔ練ﲘ쮚\uf29c\uec9e좠힢첤좦잨", num);
			IL_0399:
			return PdfNamedAction.b("\ue088\uf88a쮌\ue68e\ue990\uf692\uf194잖\uf098\uef9aﺜ\uf79e", num);
			IL_03B7:
			return PdfNamedAction.b("삈ﾊ\uec8c\ue38e\uf890\uf092풔練ﺘ\uf79a\uf89c", num);
			IL_03C6:
			return PdfNamedAction.b("쾈\ue48a\ue38cﮎ\udf90\uf292\uf894\uf296", num);
			IL_03D5:
			return PdfNamedAction.b("ﾈ\uee8aﾌﲎ\uf890ﲒﮔ", num);
			IL_03F0:
			if (true)
			{
			}
			goto IL_047E;
			IL_03FD:
			return PdfNamedAction.b("있ꒊ첌", num);
			IL_040C:
			return PdfNamedAction.b("쾈\ue48a\ue38cﮎ\udc90\uf292\ue194\ue596\uf098\ue39a", num);
			IL_0451:
			return PdfNamedAction.b("\udb88쒊\ude8c", num);
			IL_0460:
			return PdfNamedAction.b("\uda88\uf28a\ue38cﮎ戀\uf692\ue194ﺖ滛\ud99aﲜ\uec9e쒠", num);
			IL_046F:
			return PdfNamedAction.b("쮈\uea8aﺌ\uea8e힐ﲒﮔ\ue396\udb98\uf79a\uf89c\uf19e얠", num);
			IL_047E:
			return PdfNamedAction.b("있ꒊ첌", num);
		}
	}

	// Token: 0x06002F9D RID: 12189 RVA: 0x002792FC File Offset: 0x002782FC
	public new static byte[] ᜀ(int A_0)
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
		return new byte[]
		{
			29,
			(byte)(A_0 >> 24),
			(byte)(A_0 >> 16),
			(byte)(A_0 >> 8),
			(byte)A_0
		};
	}
}
