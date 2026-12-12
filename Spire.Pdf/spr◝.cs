using System;
using Spire.Pdf.Actions;

// Token: 0x02000598 RID: 1432
internal sealed class spr\u25DD
{
	// Token: 0x0600291D RID: 10525 RVA: 0x001FBA5C File Offset: 0x001FAA5C
	internal spr\u25DD(int A_0, int A_1, int[] A_2, int A_3, int[] A_4, int A_5, spr\u229C A_6)
	{
		this.\u1714 = 0;
		this.\u171C = (byte)A_0;
		this.\u171D = (byte)A_1;
		this.\u171E = A_2;
		this.ᜟ = A_3;
		this.ᜠ = A_4;
		this.ᜡ = A_5;
	}

	// Token: 0x0600291E RID: 10526 RVA: 0x001FBAA8 File Offset: 0x001FAAA8
	internal spr\u25DD(int A_0, int A_1, int[] A_2, int[] A_3, spr\u229C A_4)
	{
		this.\u1714 = 0;
		this.\u171C = (byte)A_0;
		this.\u171D = (byte)A_1;
		this.\u171E = A_2;
		this.ᜟ = 0;
		this.ᜠ = A_3;
		this.ᜡ = 0;
	}

	// Token: 0x0600291F RID: 10527 RVA: 0x001FBAF0 File Offset: 0x001FAAF0
	internal int ᜀ(sprẼ A_0, spr\u229C A_1, int A_2)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2;
			int num3;
			int num4;
			int num5;
			int num6;
			for (;;)
			{
				num2 = A_1.\u1712;
				num3 = A_1.\u1713;
				num4 = A_0.ᜠ;
				num5 = A_0.ᜟ;
				num6 = A_0.ᜥ;
				int num7 = 119;
				for (;;)
				{
					int num8;
					int num9;
					int num11;
					int num13;
					int num14;
					int num15;
					int num16;
					int num17;
					int num18;
					int num19;
					int num20;
					int num21;
					int u;
					switch (num7)
					{
					case 0:
						this.\u171B += num4 & spr\u25DD.\u1713[num8];
						num4 >>= num8;
						num5 -= num8;
						this.\u1714 = 5;
						num7 = 124;
						continue;
					case 1:
						if (num5 >= num8)
						{
							num7 = 0;
							continue;
						}
						num7 = 44;
						continue;
					case 2:
						num9 = A_0.ᜣ - num6;
						goto IL_0E25;
					case 3:
						goto IL_0F12;
					case 4:
					{
						int num10;
						if ((num10 & 64) == 0)
						{
							num7 = 114;
							continue;
						}
						goto IL_0AD0;
					}
					case 5:
						A_2 = 0;
						num7 = 85;
						continue;
					case 6:
						if (num11 == 0)
						{
							num7 = 147;
							continue;
						}
						goto IL_0F5B;
					case 7:
						num7 = 48;
						continue;
					case 8:
						if (num6 == A_0.ᜣ)
						{
							num7 = 132;
							continue;
						}
						goto IL_121D;
					case 9:
					{
						int num12;
						this.\u1719 = this.\u1716[num12 + 2];
						this.\u1714 = 6;
						num7 = 90;
						continue;
					}
					case 10:
						num6 = 0;
						num7 = 49;
						continue;
					case 11:
						if (num5 >= num8)
						{
							num7 = 141;
							continue;
						}
						num7 = 43;
						continue;
					case 12:
						goto IL_0892;
					case 13:
						num5 -= 8;
						num3++;
						num2--;
						num7 = 137;
						continue;
					case 14:
					{
						int num12 = (this.\u1717 + (num4 & spr\u25DD.\u1713[num8])) * 3;
						num4 >>= this.\u1716[num12 + 1];
						num5 -= this.\u1716[num12 + 1];
						int num10 = this.\u1716[num12];
						num7 = 87;
						continue;
					}
					case 15:
						goto IL_0892;
					case 16:
						num13 = A_0.ᜣ - num6;
						goto IL_02F6;
					case 17:
						num7 = 131;
						continue;
					case 18:
						goto IL_13E9;
					case 19:
						if (num5 >= num8)
						{
							num7 = 14;
							continue;
						}
						num7 = 79;
						continue;
					case 20:
					{
						int num10;
						this.\u1718 = num10;
						int num12;
						this.\u1717 = num12 / 3 + this.\u1716[num12 + 2];
						num7 = 80;
						continue;
					}
					case 21:
						num7 = 68;
						continue;
					case 22:
						goto IL_0306;
					case 23:
						if (num6 >= A_0.ᜤ)
						{
							num7 = 37;
							continue;
						}
						num7 = 133;
						continue;
					case 24:
					{
						int num10;
						if ((num10 & 64) == 0)
						{
							num7 = 20;
							continue;
						}
						num7 = 91;
						continue;
					}
					case 25:
						num14 = A_0.ᜤ - num6 - 1;
						goto IL_120D;
					case 26:
						num7 = 70;
						continue;
					case 27:
						if (num5 >= num8)
						{
							num7 = 98;
							continue;
						}
						num7 = 53;
						continue;
					case 28:
						goto IL_0C88;
					case 29:
						if (num3 >= 10)
						{
							num7 = 57;
							continue;
						}
						goto IL_04E7;
					case 30:
						if (num6 >= A_0.ᜤ)
						{
							num7 = 21;
							continue;
						}
						num7 = 116;
						continue;
					case 31:
						num13 = A_0.ᜤ - num6 - 1;
						goto IL_02F6;
					case 32:
						goto IL_0C88;
					case 33:
						A_2 = 0;
						num7 = 39;
						continue;
					case 34:
						if (num15 >= 0)
						{
							num7 = 104;
							continue;
						}
						num15 += A_0.ᜣ;
						num7 = 28;
						continue;
					case 35:
						num14 = A_0.ᜣ - num6;
						goto IL_120D;
					case 36:
						if (num6 >= A_0.ᜤ)
						{
							num7 = 101;
							continue;
						}
						num7 = 125;
						continue;
					case 37:
						num7 = 2;
						continue;
					case 38:
						num7 = 35;
						continue;
					case 39:
						num3--;
						num4 |= (int)(A_1.ᜑ[num2++] & byte.MaxValue) << num5;
						num5 += 8;
						num7 = 58;
						continue;
					case 40:
						num6 = 0;
						num7 = 74;
						continue;
					case 41:
						this.\u1714 = 7;
						num7 = 59;
						continue;
					case 42:
						goto IL_0FB2;
					case 43:
						if (num3 != 0)
						{
							num7 = 33;
							continue;
						}
						goto IL_0567;
					case 44:
						if (num3 != 0)
						{
							num7 = 5;
							continue;
						}
						goto IL_0B7E;
					case 45:
						goto IL_0306;
					case 46:
					{
						int num10;
						if (num10 == 0)
						{
							num7 = 9;
							continue;
						}
						num7 = 62;
						continue;
					}
					case 47:
						num7 = 110;
						continue;
					case 48:
						num16 = A_0.ᜣ - num6;
						goto IL_116B;
					case 49:
						if (num6 >= A_0.ᜤ)
						{
							num7 = 136;
							continue;
						}
						num7 = 54;
						continue;
					case 50:
						num7 = 94;
						continue;
					case 51:
						if (num11 == 0)
						{
							num7 = 95;
							continue;
						}
						goto IL_1282;
					case 52:
						goto IL_0306;
					case 53:
						if (num3 != 0)
						{
							if (true)
							{
							}
							num7 = 84;
							continue;
						}
						goto IL_0814;
					case 54:
						num17 = A_0.ᜤ - num6 - 1;
						goto IL_10CC;
					case 55:
						goto IL_1239;
					case 56:
						num6 = 0;
						num7 = 109;
						continue;
					case 57:
						A_0.ᜠ = num4;
						A_0.ᜟ = num5;
						A_1.\u1713 = num3;
						A_1.\u1714 += (long)(num2 - A_1.\u1712);
						A_1.\u1712 = num2;
						A_0.ᜥ = num6;
						A_2 = this.ᜀ((int)this.\u171C, (int)this.\u171D, this.\u171E, this.ᜟ, this.ᜠ, this.ᜡ, A_0, A_1);
						num2 = A_1.\u1712;
						num3 = A_1.\u1713;
						num4 = A_0.ᜠ;
						num5 = A_0.ᜟ;
						num6 = A_0.ᜥ;
						num7 = 102;
						continue;
					case 58:
						goto IL_05E5;
					case 59:
						goto IL_0306;
					case 60:
						if (num11 >= 258)
						{
							num7 = 142;
							continue;
						}
						goto IL_04E7;
					case 61:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_06DA;
						default:
							if (false)
							{
							}
							num18 = A_0.ᜤ - num6 - 1;
							goto IL_0EE6;
						}
						break;
					case 62:
					{
						int num10;
						if ((num10 & 16) != 0)
						{
							num7 = 77;
							continue;
						}
						goto IL_06DA;
					}
					case 63:
						num19 = A_0.ᜤ - num6 - 1;
						goto IL_0498;
					case 64:
						goto IL_0EF6;
					case 65:
						goto IL_0306;
					case 66:
						goto IL_0363;
					case 67:
						goto IL_138D;
					case 68:
						num20 = A_0.ᜣ - num6;
						goto IL_0D86;
					case 69:
						goto IL_09D5;
					case 70:
						num19 = A_0.ᜣ - num6;
						goto IL_0498;
					case 71:
						num18 = A_0.ᜣ - num6;
						goto IL_0EE6;
					case 72:
						num7 = 88;
						continue;
					case 73:
						goto IL_0BFC;
					case 74:
						if (num6 >= A_0.ᜤ)
						{
							num7 = 38;
							continue;
						}
						num7 = 25;
						continue;
					case 75:
					{
						int num10;
						this.\u171A = num10 & 15;
						int num12;
						this.\u171B = this.\u1716[num12 + 2];
						this.\u1714 = 4;
						num7 = 22;
						continue;
					}
					case 76:
						num7 = 66;
						continue;
					case 77:
					{
						int num10;
						this.\u171A = num10 & 15;
						int num12;
						this.\u1715 = this.\u1716[num12 + 2];
						this.\u1714 = 2;
						num7 = 45;
						continue;
					}
					case 78:
						num7 = 111;
						continue;
					case 79:
						if (num3 != 0)
						{
							num7 = 146;
							continue;
						}
						goto IL_0957;
					case 80:
						goto IL_0306;
					case 81:
						num15 = 0;
						num7 = 42;
						continue;
					case 82:
						if (num15 == A_0.ᜣ)
						{
							num7 = 81;
							continue;
						}
						goto IL_0FB2;
					case 83:
						num21 = A_0.ᜣ - num6;
						goto IL_1365;
					case 84:
						A_2 = 0;
						num7 = 140;
						continue;
					case 85:
						num3--;
						num4 |= (int)(A_1.ᜑ[num2++] & byte.MaxValue) << num5;
						num5 += 8;
						num7 = 73;
						continue;
					case 86:
						num6 = 0;
						num7 = 30;
						continue;
					case 87:
					{
						int num10;
						if ((num10 & 16) != 0)
						{
							num7 = 75;
							continue;
						}
						num7 = 4;
						continue;
					}
					case 88:
						this.\u1714 = ((A_2 == 1) ? 7 : 9);
						num7 = 65;
						continue;
					case 89:
						if (A_0.ᜤ != 0)
						{
							num7 = 86;
							continue;
						}
						goto IL_0D96;
					case 90:
						goto IL_0306;
					case 91:
					{
						int num10;
						if ((num10 & 32) != 0)
						{
							num7 = 41;
							continue;
						}
						goto IL_075E;
					}
					case 92:
						if (A_2 != 0)
						{
							num7 = 72;
							continue;
						}
						goto IL_04E7;
					case 93:
						if (num5 > 7)
						{
							num7 = 13;
							continue;
						}
						goto IL_12F7;
					case 94:
						if (num6 == A_0.ᜣ)
						{
							num7 = 115;
							continue;
						}
						goto IL_0D96;
					case 95:
						A_0.ᜥ = num6;
						A_2 = A_0.ᜁ(A_1, A_2);
						num6 = A_0.ᜥ;
						num7 = 143;
						continue;
					case 96:
						if (A_0.ᜤ != 0)
						{
							num7 = 40;
							continue;
						}
						goto IL_121D;
					case 97:
						goto IL_0FCE;
					case 98:
						this.\u1715 += num4 & spr\u25DD.\u1713[num8];
						num4 >>= num8;
						num5 -= num8;
						this.\u1718 = (int)this.\u171D;
						this.\u1716 = this.ᜠ;
						this.\u1717 = this.ᜡ;
						this.\u1714 = 3;
						num7 = 103;
						continue;
					case 99:
						if (A_0.ᜤ != A_0.ᜥ)
						{
							num7 = 67;
							continue;
						}
						this.\u1714 = 8;
						num7 = 18;
						continue;
					case 100:
						if (num11 == 0)
						{
							num7 = 50;
							continue;
						}
						goto IL_0F5B;
					case 101:
						num7 = 83;
						continue;
					case 102:
						if (num6 >= A_0.ᜤ)
						{
							num7 = 26;
							continue;
						}
						num7 = 63;
						continue;
					case 103:
						goto IL_0910;
					case 104:
						num7 = 123;
						continue;
					case 105:
						goto IL_0306;
					case 106:
						if (this.\u1715 == 0)
						{
							num7 = 128;
							continue;
						}
						num7 = 100;
						continue;
					case 107:
						goto IL_0BFC;
					case 108:
						if (num11 == 0)
						{
							num7 = 17;
							continue;
						}
						goto IL_1282;
					case 109:
						if (num6 >= A_0.ᜤ)
						{
							num7 = 121;
							continue;
						}
						num7 = 61;
						continue;
					case 110:
						if (A_0.ᜤ != 0)
						{
							num7 = 56;
							continue;
						}
						goto IL_0EF6;
					case 111:
						if (A_0.ᜤ != 0)
						{
							num7 = 10;
							continue;
						}
						goto IL_10DC;
					case 112:
						if (num6 == A_0.ᜣ)
						{
							num7 = 47;
							continue;
						}
						goto IL_0EF6;
					case 113:
						num16 = A_0.ᜤ - num6 - 1;
						goto IL_116B;
					case 114:
					{
						int num10;
						this.\u1718 = num10;
						int num12;
						this.\u1717 = num12 / 3 + this.\u1716[num12 + 2];
						num7 = 120;
						continue;
					}
					case 115:
						num7 = 89;
						continue;
					case 116:
						num20 = A_0.ᜤ - num6 - 1;
						goto IL_0D86;
					case 117:
						goto IL_0306;
					case 118:
						goto IL_05E5;
					case 119:
						if (num6 >= A_0.ᜤ)
						{
							num7 = 134;
							continue;
						}
						num7 = 31;
						continue;
					case 120:
						goto IL_0306;
					case 121:
						num7 = 71;
						continue;
					case 122:
						if (num11 == 0)
						{
							num7 = 55;
							continue;
						}
						goto IL_1282;
					case 123:
						goto IL_0FCE;
					case 124:
						goto IL_0C56;
					case 125:
						num21 = A_0.ᜤ - num6 - 1;
						goto IL_1365;
					case 126:
						goto IL_0D96;
					case 127:
						if (num11 == 0)
						{
							num7 = 3;
							continue;
						}
						goto IL_0F5B;
					case 128:
						this.\u1714 = 0;
						num7 = 117;
						continue;
					case 129:
						num3--;
						num4 |= (int)(A_1.ᜑ[num2++] & byte.MaxValue) << num5;
						num5 += 8;
						num7 = 130;
						continue;
					case 130:
						goto IL_09D5;
					case 131:
						if (num6 == A_0.ᜣ)
						{
							num7 = 78;
							continue;
						}
						goto IL_10DC;
					case 132:
						num7 = 96;
						continue;
					case 133:
						num9 = A_0.ᜤ - num6 - 1;
						goto IL_0E25;
					case 134:
						num7 = 16;
						continue;
					case 135:
						goto IL_0520;
					case 136:
						num7 = 138;
						continue;
					case 137:
						goto IL_12F7;
					case 138:
						num17 = A_0.ᜣ - num6;
						goto IL_10CC;
					case 139:
						switch (u)
						{
						case 0:
							num7 = 60;
							continue;
						case 1:
							goto IL_0520;
						case 2:
							num8 = this.\u171A;
							num7 = 12;
							continue;
						case 3:
							goto IL_0910;
						case 4:
							num8 = this.\u171A;
							num7 = 107;
							continue;
						case 5:
							goto IL_0C56;
						case 6:
							num7 = 108;
							continue;
						case 7:
							num7 = 93;
							continue;
						case 8:
							goto IL_13EB;
						case 9:
							goto IL_1435;
						default:
							num7 = 76;
							continue;
						}
						break;
					case 140:
						num3--;
						num4 |= (int)(A_1.ᜑ[num2++] & byte.MaxValue) << num5;
						num5 += 8;
						num7 = 15;
						continue;
					case 141:
					{
						int num12 = (this.\u1717 + (num4 & spr\u25DD.\u1713[num8])) * 3;
						num4 = spr\u22E9.ᜀ(num4, this.\u1716[num12 + 1]);
						num5 -= this.\u1716[num12 + 1];
						int num10 = this.\u1716[num12];
						num7 = 46;
						continue;
					}
					case 142:
						num7 = 29;
						continue;
					case 143:
						if (num6 >= A_0.ᜤ)
						{
							num7 = 7;
							continue;
						}
						num7 = 113;
						continue;
					case 144:
						goto IL_121D;
					case 145:
						goto IL_10DC;
					case 146:
						A_2 = 0;
						num7 = 129;
						continue;
					case 147:
						A_0.ᜥ = num6;
						A_2 = A_0.ᜁ(A_1, A_2);
						num6 = A_0.ᜥ;
						num7 = 23;
						continue;
					}
					break;
					IL_02F6:
					num11 = num13;
					num7 = 105;
					continue;
					IL_0306:
					u = this.\u1714;
					num7 = 139;
					continue;
					IL_0498:
					num11 = num19;
					num7 = 92;
					continue;
					IL_04E7:
					this.\u1718 = (int)this.\u171C;
					this.\u1716 = this.\u171E;
					this.\u1717 = this.ᜟ;
					this.\u1714 = 1;
					num7 = 135;
					continue;
					IL_0520:
					num8 = this.\u1718;
					num7 = 118;
					continue;
					IL_05E5:
					num7 = 11;
					continue;
					IL_06DA:
					num7 = 24;
					continue;
					IL_0892:
					num7 = 27;
					continue;
					IL_0910:
					num8 = this.\u1718;
					num7 = 69;
					continue;
					IL_09D5:
					num7 = 19;
					continue;
					IL_0BFC:
					num7 = 1;
					continue;
					IL_0C56:
					num15 = num6 - this.\u171B;
					num7 = 32;
					continue;
					IL_0C88:
					num7 = 34;
					continue;
					IL_0D86:
					num11 = num20;
					num7 = 126;
					continue;
					IL_0D96:
					num7 = 6;
					continue;
					IL_0E25:
					num11 = num9;
					num7 = 112;
					continue;
					IL_0EE6:
					num11 = num18;
					num7 = 64;
					continue;
					IL_0EF6:
					num7 = 127;
					continue;
					IL_0F5B:
					A_0.ᜢ[num6++] = A_0.ᜢ[num15++];
					num11--;
					num7 = 82;
					continue;
					IL_0FB2:
					this.\u1715--;
					num7 = 97;
					continue;
					IL_0FCE:
					num7 = 106;
					continue;
					IL_10CC:
					num11 = num17;
					num7 = 145;
					continue;
					IL_10DC:
					num7 = 51;
					continue;
					IL_116B:
					num11 = num16;
					num7 = 8;
					continue;
					IL_120D:
					num11 = num14;
					num7 = 144;
					continue;
					IL_121D:
					num7 = 122;
					continue;
					IL_1282:
					A_2 = 0;
					A_0.ᜢ[num6++] = (byte)this.\u1719;
					num11--;
					this.\u1714 = 0;
					num7 = 52;
					continue;
					IL_12F7:
					A_0.ᜥ = num6;
					A_2 = A_0.ᜁ(A_1, A_2);
					num6 = A_0.ᜥ;
					num7 = 36;
					continue;
					IL_1365:
					num11 = num21;
					num7 = 99;
				}
			}
			IL_0363:
			A_2 = -2;
			A_0.ᜠ = num4;
			A_0.ᜟ = num5;
			A_1.\u1713 = num3;
			A_1.\u1714 += (long)(num2 - A_1.\u1712);
			A_1.\u1712 = num2;
			A_0.ᜥ = num6;
			return A_0.ᜁ(A_1, A_2);
			IL_0567:
			A_0.ᜠ = num4;
			A_0.ᜟ = num5;
			A_1.\u1713 = num3;
			A_1.\u1714 += (long)(num2 - A_1.\u1712);
			A_1.\u1712 = num2;
			A_0.ᜥ = num6;
			return A_0.ᜁ(A_1, A_2);
			IL_075E:
			this.\u1714 = 9;
			A_1.\u1719 = PdfNamedAction.b("\ued83\ue885ﺇ\ueb89\ue08b\ue78d\uf48f늑\uf893ﾕ\uec97ﾙ\uee9bﾝ첟趡좣쎥욧충\ud8ab욭邯톱\udbb3튵\uddb7", num);
			A_2 = -3;
			A_0.ᜠ = num4;
			A_0.ᜟ = num5;
			A_1.\u1713 = num3;
			A_1.\u1714 += (long)(num2 - A_1.\u1712);
			A_1.\u1712 = num2;
			A_0.ᜥ = num6;
			return A_0.ᜁ(A_1, A_2);
			IL_0814:
			A_0.ᜠ = num4;
			A_0.ᜟ = num5;
			A_1.\u1713 = num3;
			A_1.\u1714 += (long)(num2 - A_1.\u1712);
			A_1.\u1712 = num2;
			A_0.ᜥ = num6;
			return A_0.ᜁ(A_1, A_2);
			IL_0957:
			A_0.ᜠ = num4;
			A_0.ᜟ = num5;
			A_1.\u1713 = num3;
			A_1.\u1714 += (long)(num2 - A_1.\u1712);
			A_1.\u1712 = num2;
			A_0.ᜥ = num6;
			return A_0.ᜁ(A_1, A_2);
			IL_0AD0:
			this.\u1714 = 9;
			A_1.\u1719 = PdfNamedAction.b("\ued83\ue885ﺇ\ueb89\ue08b\ue78d\uf48f늑\uf093ﾕ\ueb97\uee99ﶛ\uf09d쎟잡蒣얥잧캩즫", num);
			A_2 = -3;
			A_0.ᜠ = num4;
			A_0.ᜟ = num5;
			A_1.\u1713 = num3;
			A_1.\u1714 += (long)(num2 - A_1.\u1712);
			A_1.\u1712 = num2;
			A_0.ᜥ = num6;
			return A_0.ᜁ(A_1, A_2);
			IL_0B7E:
			A_0.ᜠ = num4;
			A_0.ᜟ = num5;
			A_1.\u1713 = num3;
			A_1.\u1714 += (long)(num2 - A_1.\u1712);
			A_1.\u1712 = num2;
			A_0.ᜥ = num6;
			return A_0.ᜁ(A_1, A_2);
			IL_0F12:
			A_0.ᜠ = num4;
			A_0.ᜟ = num5;
			A_1.\u1713 = num3;
			A_1.\u1714 += (long)(num2 - A_1.\u1712);
			A_1.\u1712 = num2;
			A_0.ᜥ = num6;
			return A_0.ᜁ(A_1, A_2);
			IL_1239:
			A_0.ᜠ = num4;
			A_0.ᜟ = num5;
			A_1.\u1713 = num3;
			A_1.\u1714 += (long)(num2 - A_1.\u1712);
			A_1.\u1712 = num2;
			A_0.ᜥ = num6;
			return A_0.ᜁ(A_1, A_2);
			IL_138D:
			A_0.ᜠ = num4;
			A_0.ᜟ = num5;
			A_1.\u1713 = num3;
			A_1.\u1714 += (long)(num2 - A_1.\u1712);
			A_1.\u1712 = num2;
			A_0.ᜥ = num6;
			return A_0.ᜁ(A_1, A_2);
			IL_13E9:
			IL_13EB:
			A_2 = 1;
			A_0.ᜠ = num4;
			A_0.ᜟ = num5;
			A_1.\u1713 = num3;
			A_1.\u1714 += (long)(num2 - A_1.\u1712);
			A_1.\u1712 = num2;
			A_0.ᜥ = num6;
			return A_0.ᜁ(A_1, A_2);
			IL_1435:
			A_2 = -3;
			A_0.ᜠ = num4;
			A_0.ᜟ = num5;
			A_1.\u1713 = num3;
			A_1.\u1714 += (long)(num2 - A_1.\u1712);
			A_1.\u1712 = num2;
			A_0.ᜥ = num6;
			return A_0.ᜁ(A_1, A_2);
		}
		}
	}

	// Token: 0x06002920 RID: 10528 RVA: 0x001FCFC8 File Offset: 0x001FBFC8
	internal void ᜀ(spr\u229C A_0)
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

	// Token: 0x06002921 RID: 10529 RVA: 0x001FD004 File Offset: 0x001FC004
	internal int ᜀ(int A_0, int A_1, int[] A_2, int A_3, int[] A_4, int A_5, sprẼ A_6, spr\u229C A_7)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2;
			int num3;
			int num4;
			int num5;
			int num6;
			int num10;
			for (;;)
			{
				num2 = A_7.\u1712;
				num3 = A_7.\u1713;
				num4 = A_6.ᜠ;
				num5 = A_6.ᜟ;
				num6 = A_6.ᜥ;
				int num7 = 12;
				for (;;)
				{
					int num8;
					int num9;
					int num11;
					int[] array;
					int num12;
					int num13;
					int num14;
					int num16;
					int num17;
					switch (num7)
					{
					case 0:
						goto IL_01E7;
					case 1:
						num7 = 48;
						continue;
					case 2:
						num7 = 25;
						continue;
					case 3:
						goto IL_042C;
					case 4:
						if (num6 - num8 > 0)
						{
							num7 = 9;
							continue;
						}
						goto IL_0913;
					case 5:
						num7 = 40;
						continue;
					case 6:
						if (num6 - num8 > 0)
						{
							num7 = 5;
							continue;
						}
						goto IL_08D8;
					case 7:
						num9 = A_6.ᜣ - num8;
						num7 = 15;
						continue;
					case 8:
						goto IL_0AD6;
					case 9:
						num7 = 14;
						continue;
					case 10:
						num7 = 57;
						continue;
					case 11:
						A_6.ᜢ[num6++] = A_6.ᜢ[num8++];
						num10--;
						A_6.ᜢ[num6++] = A_6.ᜢ[num8++];
						num10--;
						num7 = 78;
						continue;
					case 12:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_06D1;
						default:
							if (false)
							{
							}
							if (num6 >= A_6.ᜤ)
							{
								num7 = 1;
								continue;
							}
							num7 = 70;
							continue;
						}
						break;
					case 13:
						if ((num9 & 64) == 0)
						{
							num7 = 21;
							continue;
						}
						num7 = 56;
						continue;
					case 14:
						if (num9 > num6 - num8)
						{
							num7 = 59;
							continue;
						}
						goto IL_0913;
					case 15:
						if (num10 > num9)
						{
							num7 = 60;
							continue;
						}
						goto IL_0604;
					case 16:
						goto IL_02AF;
					case 17:
						goto IL_062C;
					case 18:
						goto IL_0A35;
					case 19:
						goto IL_0604;
					case 20:
						goto IL_03BD;
					case 21:
						num11 += array[(num12 + num11) * 3 + 2];
						num11 += num4 & spr\u25DD.\u1713[num9];
						num7 = 55;
						continue;
					case 22:
						goto IL_062C;
					case 23:
						goto IL_02B6;
					case 24:
						goto IL_0BF3;
					case 25:
						goto IL_02B6;
					case 26:
						goto IL_06D1;
					case 27:
						if (num6 - num8 > 0)
						{
							num7 = 10;
							continue;
						}
						goto IL_03F1;
					case 28:
						num7 = 49;
						continue;
					case 29:
						num4 >>= array[(num12 + num11) * 3 + 1];
						num5 -= array[(num12 + num11) * 3 + 1];
						A_6.ᜢ[num6++] = (byte)array[(num12 + num11) * 3 + 2];
						num13--;
						num7 = 30;
						continue;
					case 30:
						goto IL_06D1;
					case 31:
						num9 &= 15;
						num7 = 3;
						continue;
					case 32:
						goto IL_0604;
					case 33:
						num7 = 83;
						continue;
					case 34:
						num11 = num4 & num14;
						array = A_4;
						num12 = A_5;
						num9 = array[(num12 + num11) * 3];
						num7 = 22;
						continue;
					case 35:
						if (num5 >> 3 >= num10)
						{
							num7 = 39;
							continue;
						}
						num7 = 81;
						continue;
					case 36:
						num9 &= 15;
						num10 = array[(num12 + num11) * 3 + 2] + (num4 & spr\u25DD.\u1713[num9]);
						num4 >>= num9;
						num5 -= num9;
						num7 = 46;
						continue;
					case 37:
						num11 += array[(num12 + num11) * 3 + 2];
						num11 += num4 & spr\u25DD.\u1713[num9];
						num9 = array[(num12 + num11) * 3];
						num7 = 17;
						continue;
					case 38:
					{
						int num15 = array[(num12 + num11) * 3 + 2] + (num4 & spr\u25DD.\u1713[num9]);
						num4 >>= num9;
						num5 -= num9;
						num13 -= num10;
						num7 = 50;
						continue;
					}
					case 39:
						num7 = 68;
						continue;
					case 40:
						if (num10 > num6 - num8)
						{
							num7 = 18;
							continue;
						}
						goto IL_08D8;
					case 41:
						if ((num9 & 64) == 0)
						{
							num7 = 37;
							continue;
						}
						A_7.\u1719 = PdfNamedAction.b("\ue389\ue28b\uf88d\uf18fﺑﶓ\uf295뢗ﺙ\uf59b\ued9d풟쎡쪣얥춧誩쾫솭풯ힱ", num);
						num10 = A_7.\u1713 - num3;
						num7 = 64;
						continue;
					case 42:
						if (num8 >= 0)
						{
							num7 = 7;
							continue;
						}
						goto IL_0C38;
					case 43:
						goto IL_042C;
					case 44:
						if (num5 >> 3 >= num10)
						{
							num7 = 45;
							continue;
						}
						num7 = 77;
						continue;
					case 45:
						num7 = 74;
						continue;
					case 46:
						goto IL_094A;
					case 47:
						num4 >>= array[(num12 + num11) * 3 + 1];
						num5 -= array[(num12 + num11) * 3 + 1];
						A_6.ᜢ[num6++] = (byte)array[(num12 + num11) * 3 + 2];
						num13--;
						num7 = 26;
						continue;
					case 48:
						num16 = A_6.ᜣ - num6;
						goto IL_0B87;
					case 49:
						goto IL_06D1;
					case 50:
					{
						int num15;
						if (num6 >= num15)
						{
							num7 = 79;
							continue;
						}
						num8 = num6 - num15;
						num7 = 62;
						continue;
					}
					case 51:
						num7 = 53;
						continue;
					case 52:
						if (--num9 == 0)
						{
							num7 = 2;
							continue;
						}
						goto IL_031A;
					case 53:
						goto IL_09A2;
					case 54:
						if ((num9 & 16) != 0)
						{
							num7 = 36;
							continue;
						}
						num7 = 13;
						continue;
					case 55:
						if ((num9 = array[(num12 + num11) * 3]) == 0)
						{
							num7 = 47;
							continue;
						}
						goto IL_07C2;
					case 56:
						if ((num9 & 32) != 0)
						{
							num7 = 65;
							continue;
						}
						A_7.\u1719 = PdfNamedAction.b("\ue389\ue28b\uf88d\uf18fﺑﶓ\uf295뢗\uf699\uf59b\uea9d얟킡얣쪥螧용즫삭\ud7af욱\udcb3隵\udbb7햹\ud8bb\udbbd", num);
						num10 = A_7.\u1713 - num3;
						num7 = 44;
						continue;
					case 57:
						if (2 > num6 - num8)
						{
							num7 = 11;
							continue;
						}
						goto IL_03F1;
					case 58:
						if (num5 >= 20)
						{
							num7 = 75;
							continue;
						}
						num3--;
						num4 |= (int)(A_7.ᜑ[num2++] & byte.MaxValue) << num5;
						num5 += 8;
						num7 = 0;
						continue;
					case 59:
						goto IL_031A;
					case 60:
						num10 -= num9;
						num7 = 4;
						continue;
					case 61:
						num7 = 16;
						continue;
					case 62:
						goto IL_0C38;
					case 63:
						if ((num9 = array[(num12 + num11) * 3]) == 0)
						{
							num7 = 29;
							continue;
						}
						goto IL_07C2;
					case 64:
						if (num5 >> 3 >= num10)
						{
							num7 = 61;
							continue;
						}
						num7 = 8;
						continue;
					case 65:
						num10 = A_7.\u1713 - num3;
						num7 = 35;
						continue;
					case 66:
						if (num5 >= num9)
						{
							num7 = 38;
							continue;
						}
						num3--;
						num4 |= (int)(A_7.ᜑ[num2++] & byte.MaxValue) << num5;
						num5 += 8;
						num7 = 43;
						continue;
					case 67:
						goto IL_094A;
					case 68:
						goto IL_029C;
					case 69:
						if (num13 >= 258)
						{
							num7 = 33;
							continue;
						}
						goto IL_03BD;
					case 70:
						num16 = A_6.ᜤ - num6 - 1;
						goto IL_0B87;
					case 71:
						goto IL_01E7;
					case 72:
						if (--num10 == 0)
						{
							num7 = 28;
							continue;
						}
						goto IL_0A35;
					case 73:
						if (num5 >> 3 >= num10)
						{
							num7 = 51;
							continue;
						}
						num7 = 24;
						continue;
					case 74:
						goto IL_02D6;
					case 75:
						num11 = num4 & num17;
						array = A_2;
						num12 = A_3;
						num7 = 63;
						continue;
					case 76:
						if (num5 >= 15)
						{
							num7 = 34;
							continue;
						}
						num3--;
						num4 |= (int)(A_7.ᜑ[num2++] & byte.MaxValue) << num5;
						num5 += 8;
						num7 = 67;
						continue;
					case 77:
						goto IL_04F1;
					case 78:
						goto IL_0604;
					case 79:
					{
						if (true)
						{
						}
						int num15;
						num8 = num6 - num15;
						num7 = 27;
						continue;
					}
					case 80:
						goto IL_06D1;
					case 81:
						goto IL_0C72;
					case 82:
						if ((num9 & 16) != 0)
						{
							num7 = 31;
							continue;
						}
						num7 = 41;
						continue;
					case 83:
						if (num3 < 10)
						{
							num7 = 20;
							continue;
						}
						goto IL_01E7;
					}
					break;
					IL_01E7:
					num7 = 58;
					continue;
					IL_02B6:
					num8 = 0;
					num7 = 19;
					continue;
					IL_031A:
					A_6.ᜢ[num6++] = A_6.ᜢ[num8++];
					num7 = 52;
					continue;
					IL_03BD:
					num10 = A_7.\u1713 - num3;
					num7 = 73;
					continue;
					IL_03F1:
					Buffer.BlockCopy(A_6.ᜢ, num8, A_6.ᜢ, num6, 2);
					num6 += 2;
					num8 += 2;
					num10 -= 2;
					num7 = 32;
					continue;
					IL_042C:
					num7 = 66;
					continue;
					IL_0604:
					num7 = 6;
					continue;
					IL_062C:
					num4 >>= array[(num12 + num11) * 3 + 1];
					num5 -= array[(num12 + num11) * 3 + 1];
					num7 = 82;
					continue;
					IL_06D1:
					num7 = 69;
					continue;
					IL_07C2:
					num4 >>= array[(num12 + num11) * 3 + 1];
					num5 -= array[(num12 + num11) * 3 + 1];
					num7 = 54;
					continue;
					IL_08D8:
					Buffer.BlockCopy(A_6.ᜢ, num8, A_6.ᜢ, num6, num10);
					num6 += num10;
					num8 += num10;
					num10 = 0;
					num7 = 80;
					continue;
					IL_0913:
					Buffer.BlockCopy(A_6.ᜢ, num8, A_6.ᜢ, num6, num9);
					num6 += num9;
					num8 += num9;
					num9 = 0;
					num7 = 23;
					continue;
					IL_094A:
					num7 = 76;
					continue;
					IL_0A35:
					A_6.ᜢ[num6++] = A_6.ᜢ[num8++];
					num7 = 72;
					continue;
					IL_0B87:
					num13 = num16;
					num17 = spr\u25DD.\u1713[A_0];
					num14 = spr\u25DD.\u1713[A_1];
					num7 = 71;
					continue;
					IL_0C38:
					num8 += A_6.ᜣ;
					num7 = 42;
				}
			}
			IL_029C:
			int num18 = num10;
			goto IL_035C;
			IL_02AF:
			int num19 = num10;
			goto IL_05A2;
			IL_02D6:
			int num20 = num10;
			goto IL_0483;
			IL_035C:
			num10 = num18;
			num3 += num10;
			num2 -= num10;
			num5 -= num10 << 3;
			A_6.ᜠ = num4;
			A_6.ᜟ = num5;
			A_7.\u1713 = num3;
			A_7.\u1714 += (long)(num2 - A_7.\u1712);
			A_7.\u1712 = num2;
			A_6.ᜥ = num6;
			return 1;
			IL_0483:
			num10 = num20;
			num3 += num10;
			num2 -= num10;
			num5 -= num10 << 3;
			A_6.ᜠ = num4;
			A_6.ᜟ = num5;
			A_7.\u1713 = num3;
			A_7.\u1714 += (long)(num2 - A_7.\u1712);
			A_7.\u1712 = num2;
			A_6.ᜥ = num6;
			return -3;
			IL_04F1:
			num20 = num5 >> 3;
			goto IL_0483;
			IL_05A2:
			num10 = num19;
			num3 += num10;
			num2 -= num10;
			num5 -= num10 << 3;
			A_6.ᜠ = num4;
			A_6.ᜟ = num5;
			A_7.\u1713 = num3;
			A_7.\u1714 += (long)(num2 - A_7.\u1712);
			A_7.\u1712 = num2;
			A_6.ᜥ = num6;
			return -3;
			IL_09A2:
			int num21 = num10;
			goto IL_0CBB;
			IL_0AD6:
			num19 = num5 >> 3;
			goto IL_05A2;
			IL_0BF3:
			num21 = num5 >> 3;
			goto IL_0CBB;
			IL_0C72:
			num18 = num5 >> 3;
			goto IL_035C;
			IL_0CBB:
			num10 = num21;
			num3 += num10;
			num2 -= num10;
			num5 -= num10 << 3;
			A_6.ᜠ = num4;
			A_6.ᜟ = num5;
			A_7.\u1713 = num3;
			A_7.\u1714 += (long)(num2 - A_7.\u1712);
			A_7.\u1712 = num2;
			A_6.ᜥ = num6;
			return 0;
		}
		}
	}

	// Token: 0x06002922 RID: 10530 RVA: 0x001FDD2C File Offset: 0x001FCD2C
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u25DD()
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		spr\u25DD.\u1713 = new int[]
		{
			0, 1, 3, 7, 15, 31, 63, 127, 255, 511,
			1023, 2047, 4095, 8191, 16383, 32767, 65535
		};
	}

	// Token: 0x0400207C RID: 8316
	private const int ᜀ = 0;

	// Token: 0x0400207D RID: 8317
	private const int ᜁ = 1;

	// Token: 0x0400207E RID: 8318
	private const int ᜂ = 2;

	// Token: 0x0400207F RID: 8319
	private const int ᜃ = -1;

	// Token: 0x04002080 RID: 8320
	private const int ᜄ = -2;

	// Token: 0x04002081 RID: 8321
	private const int ᜅ = -3;

	// Token: 0x04002082 RID: 8322
	private const int ᜆ = -4;

	// Token: 0x04002083 RID: 8323
	private const int ᜇ = -5;

	// Token: 0x04002084 RID: 8324
	private const int ᜈ = -6;

	// Token: 0x04002085 RID: 8325
	private const int ᜉ = 0;

	// Token: 0x04002086 RID: 8326
	private const int ᜊ = 1;

	// Token: 0x04002087 RID: 8327
	private const int ᜋ = 2;

	// Token: 0x04002088 RID: 8328
	private const int ᜌ = 3;

	// Token: 0x04002089 RID: 8329
	private const int ᜍ = 4;

	// Token: 0x0400208A RID: 8330
	private const int ᜎ = 5;

	// Token: 0x0400208B RID: 8331
	private const int ᜏ = 6;

	// Token: 0x0400208C RID: 8332
	private const int ᜐ = 7;

	// Token: 0x0400208D RID: 8333
	private const int ᜑ = 8;

	// Token: 0x0400208E RID: 8334
	private const int \u1712 = 9;

	// Token: 0x0400208F RID: 8335
	private static readonly int[] \u1713;

	// Token: 0x04002090 RID: 8336
	internal int \u1714;

	// Token: 0x04002091 RID: 8337
	internal int \u1715;

	// Token: 0x04002092 RID: 8338
	internal int[] \u1716;

	// Token: 0x04002093 RID: 8339
	internal int \u1717;

	// Token: 0x04002094 RID: 8340
	internal int \u1718;

	// Token: 0x04002095 RID: 8341
	internal int \u1719;

	// Token: 0x04002096 RID: 8342
	internal int \u171A;

	// Token: 0x04002097 RID: 8343
	internal int \u171B;

	// Token: 0x04002098 RID: 8344
	internal byte \u171C;

	// Token: 0x04002099 RID: 8345
	internal byte \u171D;

	// Token: 0x0400209A RID: 8346
	internal int[] \u171E;

	// Token: 0x0400209B RID: 8347
	internal int ᜟ;

	// Token: 0x0400209C RID: 8348
	internal int[] ᜠ;

	// Token: 0x0400209D RID: 8349
	internal int ᜡ;
}
