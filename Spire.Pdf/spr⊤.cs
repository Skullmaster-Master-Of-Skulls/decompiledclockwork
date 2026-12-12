using System;
using Spire.Pdf.Actions;

// Token: 0x020009B1 RID: 2481
internal sealed class spr\u22A4
{
	// Token: 0x06004C98 RID: 19608 RVA: 0x003DC7D0 File Offset: 0x003DB7D0
	internal int ᜀ(spr\u229C A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_0.\u171B == null)
				{
					num = 2;
					continue;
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
					A_0.\u1714 = (A_0.\u1718 = 0L);
					A_0.\u1719 = null;
					num = 3;
					continue;
				}
				break;
			case 2:
				return -2;
			case 3:
				goto IL_009F;
			case 4:
				if (true)
				{
				}
				num = 0;
				continue;
			}
			if (A_0 == null)
			{
				break;
			}
			num = 4;
		}
		return -2;
		IL_009F:
		A_0.\u171B.ᜟ = ((A_0.\u171B.ᜤ != 0) ? 7 : 0);
		A_0.\u171B.ᜦ.ᜀ(A_0, null);
		return 0;
	}

	// Token: 0x06004C99 RID: 19609 RVA: 0x003DC8B0 File Offset: 0x003DB8B0
	internal int ᜁ(spr\u229C A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜦ.ᜀ(A_0);
				num = 1;
				continue;
			case 1:
				goto IL_0070;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0048;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					break;
				}
				break;
			}
			goto IL_0040;
			IL_0048:
			num = 0;
			continue;
			IL_0040:
			if (this.ᜦ != null)
			{
				goto IL_0048;
			}
			break;
		}
		IL_0070:
		this.ᜦ = null;
		return 0;
	}

	// Token: 0x06004C9A RID: 19610 RVA: 0x003DC938 File Offset: 0x003DB938
	internal int ᜀ(spr\u229C A_0, int A_1)
	{
		for (;;)
		{
			A_0.\u1719 = null;
			this.ᜦ = null;
			this.ᜤ = 0;
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0062;
				case 1:
					goto IL_0083;
				case 2:
					A_1 = -A_1;
					this.ᜤ = 1;
					num = 1;
					continue;
				case 3:
					if (A_1 >= 8)
					{
						num = 7;
						continue;
					}
					goto IL_0078;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0109;
					}
					if (true)
					{
					}
					if (false)
					{
					}
					if (A_1 > 15)
					{
						num = 6;
						continue;
					}
					this.ᜥ = A_1;
					num = 0;
					continue;
				case 5:
					if (A_1 < 0)
					{
						num = 2;
						continue;
					}
					goto IL_0083;
				case 6:
					goto IL_0109;
				case 7:
					num = 4;
					continue;
				}
				break;
				IL_0083:
				num = 3;
			}
		}
		IL_0062:
		A_0.\u171B.ᜦ = new sprẼ(A_0, (A_0.\u171B.ᜤ != 0) ? null : this, 1 << A_1);
		this.ᜀ(A_0);
		return 0;
		IL_0078:
		this.ᜁ(A_0);
		return -2;
		IL_0109:
		goto IL_0078;
	}

	// Token: 0x06004C9B RID: 19611 RVA: 0x003DCA6C File Offset: 0x003DBA6C
	internal int ᜁ(spr\u229C A_0, int A_1)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 50;
			int num3;
			for (;;)
			{
				int num5;
				int num6;
				switch (num2)
				{
				case 0:
					if (A_0.ᜑ == null)
					{
						num2 = 42;
						continue;
					}
					num2 = 19;
					continue;
				case 1:
					if (A_0.\u1713 == 0)
					{
						num2 = 55;
						continue;
					}
					num3 = A_1;
					A_0.\u1713--;
					A_0.\u1714 += 1L;
					A_0.\u171B.ᜢ += (long)((long)(A_0.ᜑ[A_0.\u1712++] & byte.MaxValue) << 8) & 65280L;
					A_0.\u171B.ᜟ = 11;
					num2 = 63;
					continue;
				case 2:
					goto IL_0B47;
				case 3:
					goto IL_06C3;
				case 4:
					if (A_0.\u1713 == 0)
					{
						num2 = 69;
						continue;
					}
					num3 = A_1;
					A_0.\u1713--;
					A_0.\u1714 += 1L;
					A_0.\u171B.ᜢ += (long)((long)(A_0.ᜑ[A_0.\u1712++] & byte.MaxValue) << 16) & 16711680L;
					A_0.\u171B.ᜟ = 10;
					num2 = 39;
					continue;
				case 5:
					if (A_0.\u1713 == 0)
					{
						num2 = 58;
						continue;
					}
					goto IL_08A2;
				case 6:
					goto IL_0620;
				case 7:
					return num3;
				case 8:
					A_0.\u171B.ᜟ = 12;
					num2 = 29;
					continue;
				case 9:
					if (A_0.\u171B != null)
					{
						num2 = 33;
						continue;
					}
					return -2;
				case 10:
					return num3;
				case 11:
				{
					int num4;
					if ((num4 & 15) != 8)
					{
						num2 = 67;
						continue;
					}
					num2 = 32;
					continue;
				}
				case 12:
					A_0.\u171B.ᜟ = 13;
					A_0.\u171B.ᜣ = 0;
					num2 = 62;
					continue;
				case 13:
					if (A_0.\u1713 == 0)
					{
						num2 = 26;
						continue;
					}
					num3 = A_1;
					A_0.\u1713--;
					A_0.\u1714 += 1L;
					A_0.\u171B.ᜢ = (long)(((int)(A_0.ᜑ[A_0.\u1712++] & byte.MaxValue) << 24) & -16777216);
					A_0.\u171B.ᜟ = 9;
					num2 = 65;
					continue;
				case 14:
					goto IL_0B47;
				case 15:
					if (A_0.\u1713 == 0)
					{
						num2 = 44;
						continue;
					}
					num3 = A_1;
					A_0.\u1713--;
					A_0.\u1714 += 1L;
					A_0.\u171B.ᜢ += (long)((ulong)A_0.ᜑ[A_0.\u1712++] & 255UL);
					num2 = 40;
					continue;
				case 16:
					if (A_0.\u1713 == 0)
					{
						num2 = 10;
						continue;
					}
					num3 = A_1;
					A_0.\u1713--;
					A_0.\u1714 += 1L;
					A_0.\u171B.ᜢ += (long)((long)(A_0.ᜑ[A_0.\u1712++] & byte.MaxValue) << 8) & 65280L;
					A_0.\u171B.ᜟ = 5;
					num2 = 48;
					continue;
				case 17:
					num5 = -5;
					goto IL_0847;
				case 18:
					num5 = 0;
					goto IL_0847;
				case 19:
					if (A_1 != 4)
					{
						num2 = 68;
						continue;
					}
					num2 = 17;
					continue;
				case 20:
					num2 = 9;
					continue;
				case 21:
					goto IL_0741;
				case 22:
					if (num3 != 1)
					{
						num2 = 27;
						continue;
					}
					num3 = A_1;
					A_0.\u171B.ᜦ.ᜀ(A_0, A_0.\u171B.ᜡ);
					num2 = 41;
					continue;
				case 23:
					switch (num6)
					{
					case 0:
						num2 = 38;
						continue;
					case 1:
						goto IL_085D;
					case 2:
						goto IL_0620;
					case 3:
						goto IL_0741;
					case 4:
						goto IL_01A1;
					case 5:
						goto IL_0719;
					case 6:
						goto IL_09CB;
					case 7:
						num3 = A_0.\u171B.ᜦ.ᜀ(A_0, num3);
						num2 = 28;
						continue;
					case 8:
						goto IL_04F4;
					case 9:
						goto IL_0242;
					case 10:
						goto IL_07A7;
					case 11:
						goto IL_0BD6;
					case 12:
						return 1;
					case 13:
						return -3;
					default:
						num2 = 54;
						continue;
					}
					break;
				case 24:
					if (A_0.\u1713 == 0)
					{
						num2 = 7;
						continue;
					}
					num3 = A_1;
					A_0.\u1713--;
					A_0.\u1714 += 1L;
					A_0.\u171B.ᜢ += (long)((long)(A_0.ᜑ[A_0.\u1712++] & byte.MaxValue) << 16) & 16711680L;
					A_0.\u171B.ᜟ = 4;
					num2 = 52;
					continue;
				case 25:
					goto IL_0B47;
				case 26:
					return num3;
				case 27:
					return num3;
				case 28:
					if (num3 == -3)
					{
						num2 = 12;
						continue;
					}
					num2 = 34;
					continue;
				case 29:
					goto IL_0B47;
				case 30:
					return num3;
				case 31:
					A_0.\u171B.ᜟ = 13;
					A_0.\u1719 = PdfNamedAction.b("\ue088\ue58a\uee8c\ue08e\ue390\ue192\uf094\uf496\ued98뮚列ﺞ햠슢薤쒦솨캪캬쒮", num);
					A_0.\u171B.ᜣ = 5;
					num2 = 25;
					continue;
				case 32:
					if ((A_0.\u171B.ᜠ >> 4) + 8 > A_0.\u171B.ᜥ)
					{
						num2 = 66;
						continue;
					}
					A_0.\u171B.ᜟ = 1;
					num2 = 47;
					continue;
				case 33:
					num2 = 0;
					continue;
				case 34:
					if (num3 == 0)
					{
						num2 = 35;
						continue;
					}
					goto IL_06C3;
				case 35:
					num3 = A_1;
					num2 = 3;
					continue;
				case 36:
					goto IL_030F;
				case 37:
					goto IL_04F4;
				case 38:
				{
					if (A_0.\u1713 == 0)
					{
						num2 = 30;
						continue;
					}
					num3 = A_1;
					A_0.\u1713--;
					A_0.\u1714 += 1L;
					int num4 = (A_0.\u171B.ᜠ = (int)A_0.ᜑ[A_0.\u1712++]);
					num2 = 11;
					continue;
				}
				case 39:
					goto IL_07A7;
				case 40:
					if ((int)A_0.\u171B.ᜡ[0] != (int)A_0.\u171B.ᜢ)
					{
						num2 = 31;
						continue;
					}
					A_0.\u171B.ᜟ = 12;
					num2 = 36;
					continue;
				case 41:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0AD5;
					default:
						if (false)
						{
						}
						if (A_0.\u171B.ᜤ != 0)
						{
							num2 = 8;
							continue;
						}
						A_0.\u171B.ᜟ = 8;
						num2 = 37;
						continue;
					}
					break;
				case 42:
					goto IL_0472;
				case 43:
					goto IL_0B47;
				case 44:
					return num3;
				case 45:
					if (A_0.\u1713 == 0)
					{
						num2 = 53;
						continue;
					}
					num3 = A_1;
					A_0.\u1713--;
					A_0.\u1714 += 1L;
					A_0.\u171B.ᜢ = (long)(((int)(A_0.ᜑ[A_0.\u1712++] & byte.MaxValue) << 24) & -16777216);
					A_0.\u171B.ᜟ = 3;
					num2 = 21;
					continue;
				case 46:
					A_0.\u171B.ᜟ = 7;
					num2 = 14;
					continue;
				case 47:
					goto IL_085D;
				case 48:
					goto IL_0719;
				case 49:
				{
					if (A_0.\u1713 == 0)
					{
						num2 = 60;
						continue;
					}
					num3 = A_1;
					A_0.\u1713--;
					A_0.\u1714 += 1L;
					int num7 = (int)(A_0.ᜑ[A_0.\u1712++] & byte.MaxValue);
					num2 = 59;
					continue;
				}
				case 51:
				{
					int num7;
					if ((num7 & 32) == 0)
					{
						num2 = 46;
						continue;
					}
					A_0.\u171B.ᜟ = 2;
					if (true)
					{
					}
					num2 = 6;
					continue;
				}
				case 52:
					goto IL_01A1;
				case 53:
					return num3;
				case 54:
					num2 = 61;
					continue;
				case 55:
					return num3;
				case 56:
					goto IL_0B47;
				case 57:
					goto IL_0AD5;
				case 58:
					return num3;
				case 59:
				{
					int num7;
					if (((A_0.\u171B.ᜠ << 8) + num7) % 31 != 0)
					{
						num2 = 64;
						continue;
					}
					num2 = 51;
					continue;
				}
				case 60:
					return num3;
				case 61:
					return -2;
				case 62:
					goto IL_0B47;
				case 63:
					goto IL_0BD6;
				case 64:
					A_0.\u171B.ᜟ = 13;
					A_0.\u1719 = PdfNamedAction.b("\ue088\ue58a\uee8c\ue08e\ue390\ue192\uf094\uf496\ued98뮚\uf59c爵삠잢삤햦覨좪얬쪮튰\ud8b2", num);
					A_0.\u171B.ᜣ = 5;
					num2 = 2;
					continue;
				case 65:
					goto IL_0242;
				case 66:
					A_0.\u171B.ᜟ = 13;
					A_0.\u1719 = PdfNamedAction.b("\ue088\ue58aﮌ\uee8e\ufd90朗\uf194랖\uee98\uf29a\uf39cﮞ캠풢薤풦삨톪좬", num);
					A_0.\u171B.ᜣ = 5;
					num2 = 43;
					continue;
				case 67:
					A_0.\u171B.ᜟ = 13;
					A_0.\u1719 = PdfNamedAction.b("ﲈ\ue58a\ue68c\ue18eﺐ\ue492ﮔ랖滛\uf49a\uf09c\uef9e펠욢횤풦삨쒪쎬辮\udcb0횲솴\udfb6횸\udfba", num);
					A_0.\u171B.ᜣ = 5;
					num2 = 57;
					continue;
				case 68:
					num2 = 18;
					continue;
				case 69:
					return num3;
				}
				if (A_0 != null)
				{
					num2 = 20;
					continue;
				}
				return -2;
				IL_01A1:
				num2 = 16;
				continue;
				IL_0242:
				num2 = 4;
				continue;
				IL_04F4:
				num2 = 13;
				continue;
				IL_0620:
				num2 = 45;
				continue;
				IL_06C3:
				num2 = 22;
				continue;
				IL_0719:
				num2 = 5;
				continue;
				IL_0741:
				num2 = 24;
				continue;
				IL_07A7:
				num2 = 1;
				continue;
				IL_0847:
				A_1 = num5;
				num3 = -5;
				num2 = 56;
				continue;
				IL_085D:
				num2 = 49;
				continue;
				IL_0B47:
				num6 = A_0.\u171B.ᜟ;
				num2 = 23;
				continue;
				IL_0AD5:
				goto IL_0B47;
				IL_0BD6:
				num2 = 15;
			}
			return -3;
			IL_030F:
			return 1;
			IL_0472:
			return -2;
			IL_08A2:
			num3 = A_1;
			A_0.\u1713--;
			A_0.\u1714 += 1L;
			A_0.\u171B.ᜢ += (long)((ulong)A_0.ᜑ[A_0.\u1712++] & 255UL);
			A_0.\u171D = A_0.\u171B.ᜢ;
			A_0.\u171B.ᜟ = 6;
			return 2;
			IL_09CB:
			A_0.\u171B.ᜟ = 13;
			A_0.\u1719 = PdfNamedAction.b("\ue788\uee8a\ue88c\ueb8e놐\uf792ﲔ\uf496\ued98\uf29a\uf29c\uf19e삠톢\udca4", num);
			A_0.\u171B.ᜣ = 0;
			return -2;
		}
		}
	}

	// Token: 0x06004C9C RID: 19612 RVA: 0x003DD6B8 File Offset: 0x003DC6B8
	internal int ᜀ(spr\u229C A_0, byte[] A_1, int A_2)
	{
		int num;
		int num2;
		for (;;)
		{
			num = 0;
			num2 = A_2;
			int num3 = 3;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (A_0.\u171B != null)
					{
						num3 = 8;
						continue;
					}
					return -2;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0142;
					default:
						if (false)
						{
						}
						if (A_0.\u171E.ᜀ(1L, A_1, 0, A_2) != A_0.\u171D)
						{
							num3 = 10;
							continue;
						}
						A_0.\u171D = A_0.\u171E.ᜀ(0L, null, 0, 0);
						num3 = 7;
						continue;
					}
					break;
				case 2:
					if (A_0.\u171B.ᜟ != 6)
					{
						num3 = 5;
						continue;
					}
					num3 = 1;
					continue;
				case 3:
					if (A_0 != null)
					{
						num3 = 9;
						continue;
					}
					return -2;
				case 4:
					goto IL_00ED;
				case 5:
					goto IL_00C6;
				case 6:
					num2 = (1 << A_0.\u171B.ᜥ) - 1;
					num = A_2 - num2;
					num3 = 4;
					continue;
				case 7:
					goto IL_0142;
				case 8:
					num3 = 2;
					continue;
				case 9:
					if (true)
					{
					}
					num3 = 0;
					continue;
				case 10:
					return -3;
				}
				break;
				IL_0142:
				if (num2 < 1 << A_0.\u171B.ᜥ)
				{
					goto IL_0168;
				}
				num3 = 6;
			}
		}
		return -3;
		IL_00C6:
		return -2;
		IL_00ED:
		IL_0168:
		A_0.\u171B.ᜦ.ᜀ(A_1, num, num2);
		A_0.\u171B.ᜟ = 7;
		return 0;
	}

	// Token: 0x06004C9D RID: 19613 RVA: 0x003DD850 File Offset: 0x003DC850
	internal int ᜂ(spr\u229C A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 20;
			for (;;)
			{
				int num2;
				int num3;
				int num4;
				switch (num)
				{
				case 0:
					num = 19;
					continue;
				case 1:
					goto IL_020E;
				case 2:
					goto IL_020E;
				case 3:
					if (num2 != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0149;
				case 4:
					if (true)
					{
					}
					goto IL_0149;
				case 5:
					if (num3 >= 4)
					{
						num = 4;
						continue;
					}
					num = 15;
					continue;
				case 6:
					return -5;
				case 7:
					if ((num2 = A_0.\u1713) == 0)
					{
						num = 6;
						continue;
					}
					num4 = A_0.\u1712;
					num3 = A_0.\u171B.ᜣ;
					num = 2;
					continue;
				case 8:
					num = 5;
					continue;
				case 9:
					goto IL_0130;
				case 10:
					if (A_0.ᜑ[num4] != 0)
					{
						num = 13;
						continue;
					}
					num3 = 4 - num3;
					num = 23;
					continue;
				case 11:
					goto IL_01E7;
				case 12:
					goto IL_0257;
				case 13:
					num3 = 0;
					num = 9;
					continue;
				case 14:
					if (A_0.\u171B.ᜟ != 13)
					{
						num = 17;
						continue;
					}
					goto IL_01E7;
				case 15:
					if (A_0.ᜑ[num4] == spr\u22A4.ᜧ[num3])
					{
						num = 16;
						continue;
					}
					num = 10;
					continue;
				case 16:
					num3++;
					num = 18;
					continue;
				case 17:
					A_0.\u171B.ᜟ = 13;
					A_0.\u171B.ᜣ = 0;
					num = 11;
					continue;
				case 18:
					goto IL_0130;
				case 19:
					if (A_0.\u171B == null)
					{
						num = 12;
						continue;
					}
					num = 14;
					continue;
				case 21:
					if (num3 == 4)
					{
						goto IL_02D7;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02D7;
					default:
						if (false)
						{
						}
						num = 22;
						continue;
					}
					break;
				case 22:
					return -3;
				case 23:
					goto IL_0130;
				}
				if (A_0 != null)
				{
					num = 0;
					continue;
				}
				break;
				IL_0130:
				num4++;
				num2--;
				num = 1;
				continue;
				IL_0149:
				A_0.\u1714 += (long)(num4 - A_0.\u1712);
				A_0.\u1712 = num4;
				A_0.\u1713 = num2;
				A_0.\u171B.ᜣ = num3;
				num = 21;
				continue;
				IL_01E7:
				num = 7;
				continue;
				IL_020E:
				num = 3;
			}
			return -2;
			IL_0257:
			return -2;
			IL_02D7:
			long u = A_0.\u1714;
			long u2 = A_0.\u1718;
			this.ᜀ(A_0);
			A_0.\u1714 = u;
			A_0.\u1718 = u2;
			A_0.\u171B.ᜟ = 7;
			return 0;
		}
		}
	}

	// Token: 0x06004C9E RID: 19614 RVA: 0x003DDB68 File Offset: 0x003DCB68
	internal int ᜃ(spr\u229C A_0)
	{
		int num = 2;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				if (A_0.\u171B != null)
				{
					num = 1;
					continue;
				}
				return -2;
			case 1:
				num = 4;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006E;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 3:
				num = 0;
				continue;
			case 4:
				goto IL_006E;
			case 5:
				goto IL_0083;
			}
			if (A_0 != null)
			{
				num = 3;
				continue;
			}
			break;
			IL_006E:
			if (A_0.\u171B.ᜦ != null)
			{
				goto IL_009F;
			}
			num = 5;
		}
		return -2;
		IL_0083:
		return -2;
		IL_009F:
		return A_0.\u171B.ᜦ.ᜀ();
	}

	// Token: 0x06004CA0 RID: 19616 RVA: 0x003DDC44 File Offset: 0x003DCC44
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u22A4()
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
		spr\u22A4.ᜧ = new byte[]
		{
			0,
			0,
			(byte)spr\u22E9.ᜀ(255L),
			(byte)spr\u22E9.ᜀ(255L)
		};
	}

	// Token: 0x0400365D RID: 13917
	private const int ᜀ = 15;

	// Token: 0x0400365E RID: 13918
	private const int ᜁ = 32;

	// Token: 0x0400365F RID: 13919
	internal const int ᜂ = 0;

	// Token: 0x04003660 RID: 13920
	internal const int ᜃ = 1;

	// Token: 0x04003661 RID: 13921
	internal const int ᜄ = 2;

	// Token: 0x04003662 RID: 13922
	internal const int ᜅ = 3;

	// Token: 0x04003663 RID: 13923
	internal const int ᜆ = 4;

	// Token: 0x04003664 RID: 13924
	private const int ᜇ = 8;

	// Token: 0x04003665 RID: 13925
	private const int ᜈ = 0;

	// Token: 0x04003666 RID: 13926
	private const int ᜉ = 1;

	// Token: 0x04003667 RID: 13927
	private const int ᜊ = 2;

	// Token: 0x04003668 RID: 13928
	private const int ᜋ = -1;

	// Token: 0x04003669 RID: 13929
	private const int ᜌ = -2;

	// Token: 0x0400366A RID: 13930
	private const int ᜍ = -3;

	// Token: 0x0400366B RID: 13931
	private const int ᜎ = -4;

	// Token: 0x0400366C RID: 13932
	private const int ᜏ = -5;

	// Token: 0x0400366D RID: 13933
	private const int ᜐ = -6;

	// Token: 0x0400366E RID: 13934
	private const int ᜑ = 0;

	// Token: 0x0400366F RID: 13935
	private const int \u1712 = 1;

	// Token: 0x04003670 RID: 13936
	private const int \u1713 = 2;

	// Token: 0x04003671 RID: 13937
	private const int \u1714 = 3;

	// Token: 0x04003672 RID: 13938
	private const int \u1715 = 4;

	// Token: 0x04003673 RID: 13939
	private const int \u1716 = 5;

	// Token: 0x04003674 RID: 13940
	private const int \u1717 = 6;

	// Token: 0x04003675 RID: 13941
	private const int \u1718 = 7;

	// Token: 0x04003676 RID: 13942
	private const int \u1719 = 8;

	// Token: 0x04003677 RID: 13943
	private const int \u171A = 9;

	// Token: 0x04003678 RID: 13944
	private const int \u171B = 10;

	// Token: 0x04003679 RID: 13945
	private const int \u171C = 11;

	// Token: 0x0400367A RID: 13946
	private const int \u171D = 12;

	// Token: 0x0400367B RID: 13947
	private const int \u171E = 13;

	// Token: 0x0400367C RID: 13948
	internal int ᜟ;

	// Token: 0x0400367D RID: 13949
	internal int ᜠ;

	// Token: 0x0400367E RID: 13950
	internal long[] ᜡ = new long[1];

	// Token: 0x0400367F RID: 13951
	internal long ᜢ;

	// Token: 0x04003680 RID: 13952
	internal int ᜣ;

	// Token: 0x04003681 RID: 13953
	internal int ᜤ;

	// Token: 0x04003682 RID: 13954
	internal int ᜥ;

	// Token: 0x04003683 RID: 13955
	internal sprẼ ᜦ;

	// Token: 0x04003684 RID: 13956
	private static readonly byte[] ᜧ;
}
