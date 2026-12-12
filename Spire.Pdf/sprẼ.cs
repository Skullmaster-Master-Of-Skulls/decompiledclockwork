using System;
using Spire.Pdf.Actions;

// Token: 0x0200083A RID: 2106
internal sealed class sprẼ
{
	// Token: 0x060040AD RID: 16557 RVA: 0x0034137C File Offset: 0x0034037C
	internal sprẼ(spr\u229C A_0, object A_1, int A_2)
	{
		this.ᜡ = new int[4320];
		this.ᜢ = new byte[A_2];
		this.ᜣ = A_2;
		this.ᜦ = A_1;
		this.\u1716 = 0;
		this.ᜀ(A_0, null);
	}

	// Token: 0x060040AE RID: 16558 RVA: 0x003413E0 File Offset: 0x003403E0
	internal void ᜀ(spr\u229C A_0, long[] A_1)
	{
		int num = 8;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.\u1716 == 5)
				{
					num = 1;
					continue;
				}
				goto IL_0071;
			case 1:
				goto IL_0155;
			case 2:
				A_1[0] = this.ᜧ;
				num = 13;
				continue;
			case 3:
				this.\u171D.ᜀ(A_0);
				num = 6;
				continue;
			case 4:
				if (this.ᜦ != null)
				{
					num = 5;
					continue;
				}
				return;
			case 5:
				A_0.\u171D = (this.ᜧ = A_0.\u171E.ᜀ(0L, null, 0, 0));
				num = 9;
				continue;
			case 6:
				goto IL_0103;
			case 7:
				if (true)
				{
				}
				if (this.\u1716 == 6)
				{
					num = 3;
					continue;
				}
				goto IL_0103;
			case 9:
				return;
			case 10:
				goto IL_0071;
			case 11:
				if (this.\u1716 != 4)
				{
					num = 12;
					continue;
				}
				goto IL_0155;
			case 12:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004B;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				break;
			case 13:
				goto IL_0097;
			}
			goto IL_0048;
			IL_004B:
			num = 2;
			continue;
			IL_0048:
			if (A_1 != null)
			{
				goto IL_004B;
			}
			goto IL_0097;
			IL_0071:
			num = 7;
			continue;
			IL_0097:
			num = 11;
			continue;
			IL_0103:
			this.\u1716 = 0;
			this.ᜟ = 0;
			this.ᜠ = 0;
			this.ᜤ = (this.ᜥ = 0);
			num = 4;
			continue;
			IL_0155:
			this.\u171A = null;
			num = 10;
		}
	}

	// Token: 0x060040AF RID: 16559 RVA: 0x0034159C File Offset: 0x0034059C
	internal int ᜀ(spr\u229C A_0, int A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2;
			int num3;
			int num4;
			int num5;
			int num6;
			int num8;
			for (;;)
			{
				num2 = A_0.\u1712;
				num3 = A_0.\u1713;
				num4 = this.ᜠ;
				num5 = this.ᜟ;
				num6 = this.ᜥ;
				int num7 = 88;
				for (;;)
				{
					int num9;
					int num10;
					int num11;
					int num12;
					int num13;
					int num14;
					int num15;
					int num16;
					int num17;
					int num20;
					int num21;
					int u;
					int num22;
					int num23;
					int num24;
					switch (num7)
					{
					case 0:
						goto IL_0F6B;
					case 1:
						goto IL_0FCD;
					case 2:
						num3--;
						num4 |= (int)(A_0.ᜑ[num2++] & byte.MaxValue) << num5;
						num5 += 8;
						num7 = 95;
						continue;
					case 3:
						num7 = 140;
						continue;
					case 4:
						goto IL_17F1;
					case 5:
						goto IL_033C;
					case 6:
						num7 = 134;
						continue;
					case 7:
						goto IL_0EC2;
					case 8:
						if (num5 >= num8 + num9)
						{
							num7 = 91;
							continue;
						}
						num7 = 70;
						continue;
					case 9:
						if (num6 >= this.ᜤ)
						{
							num7 = 62;
							continue;
						}
						num7 = 148;
						continue;
					case 10:
						num7 = 144;
						continue;
					case 11:
						num7 = 41;
						continue;
					case 12:
						num6 = 0;
						num7 = 122;
						continue;
					case 13:
						goto IL_0C9D;
					case 14:
						if (num10 == 0)
						{
							num7 = 30;
							continue;
						}
						goto IL_0A7F;
					case 15:
						if (num6 >= this.ᜤ)
						{
							num7 = 3;
							continue;
						}
						num7 = 29;
						continue;
					case 16:
						num8 = num10;
						num7 = 102;
						continue;
					case 17:
						this.\u1716 = 0;
						num7 = 69;
						continue;
					case 18:
						goto IL_0AB9;
					case 19:
						if (num3 != 0)
						{
							num7 = 98;
							continue;
						}
						goto IL_03CD;
					case 20:
						num11 = 0;
						goto IL_1465;
					case 21:
						this.\u1716 = ((this.\u1717 != 0) ? 2 : ((this.\u171E != 0) ? 7 : 0));
						num7 = 106;
						continue;
					case 22:
						if ((spr\u22E9.ᜀ(~num4, 16) & 65535) != (num4 & 65535))
						{
							num7 = 79;
							continue;
						}
						this.\u1717 = num4 & 65535;
						num5 = (num4 = 0);
						num7 = 21;
						continue;
					case 23:
						if (num8 == -3)
						{
							num7 = 145;
							continue;
						}
						goto IL_1585;
					case 24:
						goto IL_10C9;
					case 25:
						num12 = this.ᜣ - num6;
						goto IL_170A;
					case 26:
						goto IL_0698;
					case 27:
						if (num6 == this.ᜣ)
						{
							num7 = 10;
							continue;
						}
						goto IL_0A1D;
					case 28:
						if (num8 > num10)
						{
							num7 = 16;
							continue;
						}
						goto IL_0AE9;
					case 29:
						num13 = this.ᜤ - num6 - 1;
						goto IL_17C9;
					case 30:
						this.ᜥ = num6;
						A_1 = this.ᜁ(A_0, A_1);
						num6 = this.ᜥ;
						num7 = 125;
						continue;
					case 31:
						num8 = num3;
						num7 = 18;
						continue;
					case 32:
						goto IL_0FCD;
					case 33:
						A_1 = 0;
						num7 = 157;
						continue;
					case 34:
						goto IL_1583;
					case 35:
						if (this.\u1719 >= 4 + spr\u22E9.ᜀ(this.\u1718, 10))
						{
							num7 = 57;
							continue;
						}
						goto IL_0DF3;
					case 36:
						goto IL_033C;
					case 37:
						if (num8 > num3)
						{
							num7 = 31;
							continue;
						}
						goto IL_0AB9;
					case 38:
						num7 = 60;
						continue;
					case 39:
						if ((num8 & 31) <= 29)
						{
							num7 = 64;
							continue;
						}
						goto IL_0C9F;
					case 40:
						if (num10 == 0)
						{
							num7 = 38;
							continue;
						}
						goto IL_0A7F;
					case 41:
						if (this.ᜤ != 0)
						{
							num7 = 12;
							continue;
						}
						goto IL_08D4;
					case 42:
						if (num8 != 0)
						{
							num7 = 66;
							continue;
						}
						this.\u1719 = 0;
						this.\u1716 = 5;
						num7 = 1;
						continue;
					case 43:
						if (num5 >= 32)
						{
							num7 = 163;
							continue;
						}
						num7 = 46;
						continue;
					case 44:
						if (--num14 == 0)
						{
							num7 = 162;
							continue;
						}
						goto IL_1475;
					case 45:
						if (num3 != 0)
						{
							num7 = 86;
							continue;
						}
						goto IL_0BA8;
					case 46:
						if (num3 != 0)
						{
							num7 = 103;
							continue;
						}
						goto IL_0622;
					case 47:
						A_1 = 0;
						num7 = 2;
						continue;
					case 48:
						if (num3 != 0)
						{
							num7 = 47;
							continue;
						}
						goto IL_1053;
					case 49:
						if (num3 != 0)
						{
							num7 = 154;
							continue;
						}
						goto IL_0D7D;
					case 50:
						if (num15 == 16)
						{
							num7 = 92;
							continue;
						}
						goto IL_141D;
					case 51:
					{
						if (this.\u1719 < 258 + (num8 & 31) + ((num8 >> 5) & 31))
						{
							num7 = 96;
							continue;
						}
						this.\u171C[0] = -1;
						int[] array = new int[1];
						int[] array2 = new int[1];
						int[] array3 = new int[1];
						int[] array4 = new int[1];
						array[0] = 9;
						array2[0] = 6;
						num8 = this.\u1718;
						num8 = spr\u2221.ᜀ(257 + (num8 & 31), 1 + ((num8 >> 5) & 31), this.\u171A, array, array2, array3, array4, this.ᜡ, A_0);
						num7 = 156;
						continue;
					}
					case 52:
						num3--;
						num4 |= (int)(A_0.ᜑ[num2++] & byte.MaxValue) << num5;
						num5 += 8;
						num7 = 80;
						continue;
					case 53:
						goto IL_12E2;
					case 54:
						num3--;
						num4 |= (int)(A_0.ᜑ[num2++] & byte.MaxValue) << num5;
						num5 += 8;
						num7 = 99;
						continue;
					case 55:
						goto IL_0A1D;
					case 56:
						if (((num8 >> 5) & 31) > 29)
						{
							num7 = 13;
							continue;
						}
						num8 = 258 + (num8 & 31) + ((num8 >> 5) & 31);
						this.\u171A = new int[num8];
						num4 = spr\u22E9.ᜀ(num4, 14);
						num5 -= 14;
						this.\u1719 = 0;
						this.\u1716 = 4;
						num7 = 93;
						continue;
					case 57:
						num7 = 149;
						continue;
					case 58:
						num7 = 50;
						continue;
					case 59:
						if (num10 == 0)
						{
							num7 = 142;
							continue;
						}
						goto IL_0A7F;
					case 60:
						if (num6 == this.ᜣ)
						{
							num7 = 11;
							continue;
						}
						goto IL_08D4;
					case 61:
						num16 = 7;
						goto IL_11CD;
					case 62:
						num7 = 25;
						continue;
					case 63:
						goto IL_12E2;
					case 64:
						num7 = 56;
						continue;
					case 65:
						if (this.\u171E == 0)
						{
							num7 = 17;
							continue;
						}
						this.\u1716 = 7;
						num7 = 150;
						continue;
					case 66:
						A_1 = num8;
						num7 = 90;
						continue;
					case 67:
						num7 = 155;
						continue;
					case 68:
						num7 = 108;
						continue;
					case 69:
						goto IL_033C;
					case 70:
						if (num3 != 0)
						{
							num7 = 33;
							continue;
						}
						goto IL_126C;
					case 71:
						if (num5 >= 3)
						{
							num7 = 116;
							continue;
						}
						num7 = 49;
						continue;
					case 72:
						goto IL_07BD;
					case 73:
						num4 = spr\u22E9.ᜀ(num4, num8);
						num5 -= num8;
						this.\u171A[this.\u1719++] = num15;
						num7 = 32;
						continue;
					case 74:
						if (num17 == 0)
						{
							num7 = 94;
							continue;
						}
						goto IL_033C;
					case 75:
						goto IL_033C;
					case 76:
						goto IL_0399;
					case 77:
						num8 = (this.\u1718 = num4 & 16383);
						num7 = 39;
						continue;
					case 78:
						if (num3 == 0)
						{
							num7 = 72;
							continue;
						}
						num7 = 40;
						continue;
					case 79:
						goto IL_06EA;
					case 80:
						goto IL_0C28;
					case 81:
						goto IL_1677;
					case 82:
						goto IL_184A;
					case 83:
					{
						num8 = num4 & 7;
						this.\u171E = num8 & 1;
						int num18 = spr\u22E9.ᜀ(num8, 1);
						num7 = 110;
						continue;
					}
					case 84:
						goto IL_0443;
					case 85:
						num3--;
						num4 |= (int)(A_0.ᜑ[num2++] & byte.MaxValue) << num5;
						num5 += 8;
						num7 = 84;
						continue;
					case 86:
						A_1 = 0;
						num7 = 52;
						continue;
					case 87:
						goto IL_1610;
					case 88:
						if (num6 >= this.ᜤ)
						{
							num7 = 68;
							continue;
						}
						num7 = 138;
						continue;
					case 89:
						this.\u1716 = ((this.\u171E != 0) ? 7 : 0);
						num7 = 146;
						continue;
					case 90:
						if (A_1 == -3)
						{
							num7 = 126;
							continue;
						}
						goto IL_0F6D;
					case 91:
						num4 = spr\u22E9.ᜀ(num4, num8);
						num5 -= num8;
						num14 += num4 & sprẼ.\u1714[num9];
						num4 = spr\u22E9.ᜀ(num4, num9);
						num5 -= num9;
						num9 = this.\u1719;
						num8 = this.\u1718;
						num7 = 158;
						continue;
					case 92:
						num7 = 104;
						continue;
					case 93:
						goto IL_0E51;
					case 94:
						num7 = 89;
						continue;
					case 95:
						goto IL_10C9;
					case 96:
						num8 = this.\u171B[0];
						num7 = 24;
						continue;
					case 97:
					{
						int num19 = this.\u171C[0];
						num8 = this.ᜡ[(this.\u171C[0] + (num4 & sprẼ.\u1714[num8])) * 3 + 1];
						num15 = this.ᜡ[(this.\u171C[0] + (num4 & sprẼ.\u1714[num8])) * 3 + 2];
						num7 = 127;
						continue;
					}
					case 98:
						A_1 = 0;
						num7 = 85;
						continue;
					case 99:
						goto IL_0DF3;
					case 100:
						num7 = 76;
						continue;
					case 101:
						num20 = this.ᜤ - num6 - 1;
						goto IL_0963;
					case 102:
						goto IL_0AE9;
					case 103:
						A_1 = 0;
						num7 = 119;
						continue;
					case 104:
						if (num9 < 1)
						{
							num7 = 117;
							continue;
						}
						goto IL_141D;
					case 105:
						if (num15 != 18)
						{
							num7 = 143;
							continue;
						}
						num7 = 114;
						continue;
					case 106:
						goto IL_033C;
					case 107:
						num6 = 0;
						num7 = 130;
						continue;
					case 108:
						num21 = this.ᜣ - num6;
						goto IL_032C;
					case 109:
						switch (u)
						{
						case 0:
							goto IL_0443;
						case 1:
							goto IL_0698;
						case 2:
							num7 = 78;
							continue;
						case 3:
							goto IL_0C28;
						case 4:
							goto IL_0E51;
						case 5:
							goto IL_0FCD;
						case 6:
							goto IL_1610;
						case 7:
							goto IL_175B;
						case 8:
							goto IL_184C;
						case 9:
							goto IL_1893;
						default:
							num7 = 100;
							continue;
						}
						break;
					case 110:
					{
						int num18;
						switch (num18)
						{
						case 0:
							num4 = spr\u22E9.ᜀ(num4, 3);
							num5 -= 3;
							num8 = num5 & 7;
							num4 = spr\u22E9.ᜀ(num4, num8);
							num5 -= num8;
							this.\u1716 = 1;
							num7 = 152;
							continue;
						case 1:
						{
							int[] array5 = new int[1];
							int[] array6 = new int[1];
							int[][] array7 = new int[1][];
							int[][] array8 = new int[1][];
							spr\u2221.ᜀ(array5, array6, array7, array8, A_0);
							this.\u171D = new spr\u25DD(array5[0], array6[0], array7[0], array8[0], A_0);
							num4 = spr\u22E9.ᜀ(num4, 3);
							num5 -= 3;
							this.\u1716 = 6;
							num7 = 36;
							continue;
						}
						case 2:
							num4 = spr\u22E9.ᜀ(num4, 3);
							num5 -= 3;
							this.\u1716 = 3;
							num7 = 5;
							continue;
						case 3:
							goto IL_0583;
						default:
							num7 = 67;
							continue;
						}
						break;
					}
					case 111:
						num7 = 20;
						continue;
					case 112:
						goto IL_0FCD;
					case 113:
						goto IL_0E51;
					case 114:
						num22 = 11;
						goto IL_122A;
					case 115:
						if (num5 >= 3)
						{
							num7 = 83;
							continue;
						}
						num7 = 19;
						continue;
					case 116:
						this.\u171A[sprẼ.\u1715[this.\u1719++]] = num4 & 7;
						num4 = spr\u22E9.ᜀ(num4, 3);
						num5 -= 3;
						num7 = 113;
						continue;
					case 117:
						goto IL_13B0;
					case 118:
						this.\u171B[0] = 7;
						num8 = spr\u2221.ᜀ(this.\u171A, this.\u171B, this.\u171C, this.ᜡ, A_0);
						num7 = 42;
						continue;
					case 119:
						num3--;
						num4 |= (int)(A_0.ᜑ[num2++] & byte.MaxValue) << num5;
						num5 += 8;
						num7 = 26;
						continue;
					case 120:
						num7 = 133;
						continue;
					case 121:
						if (num5 >= 14)
						{
							num7 = 77;
							continue;
						}
						num7 = 45;
						continue;
					case 122:
						if (num6 >= this.ᜤ)
						{
							num7 = 6;
							continue;
						}
						num7 = 153;
						continue;
					case 123:
						num23 = this.ᜤ - num6 - 1;
						goto IL_0A0D;
					case 124:
						if (this.ᜤ != this.ᜥ)
						{
							num7 = 4;
							continue;
						}
						this.\u1716 = 8;
						num7 = 82;
						continue;
					case 125:
						if (num6 >= this.ᜤ)
						{
							num7 = 161;
							continue;
						}
						num7 = 101;
						continue;
					case 126:
						this.\u171A = null;
						this.\u1716 = 9;
						num7 = 0;
						continue;
					case 127:
						if (num15 < 16)
						{
							num7 = 73;
							continue;
						}
						num7 = 131;
						continue;
					case 128:
						goto IL_1475;
					case 129:
						if (num5 >= num8)
						{
							num7 = 97;
							continue;
						}
						num7 = 48;
						continue;
					case 130:
						if (num6 >= this.ᜤ)
						{
							num7 = 120;
							continue;
						}
						num7 = 123;
						continue;
					case 131:
						if (num15 != 18)
						{
							num7 = 160;
							continue;
						}
						num7 = 61;
						continue;
					case 132:
						num16 = num15 - 14;
						goto IL_11CD;
					case 133:
						num23 = this.ᜣ - num6;
						goto IL_0A0D;
					case 134:
						num24 = this.ᜣ - num6;
						goto IL_08C4;
					case 135:
						if ((A_1 = this.\u171D.ᜀ(this, A_0, A_1)) != 1)
						{
							num7 = 81;
							continue;
						}
						A_1 = 0;
						this.\u171D.ᜀ(A_0);
						num2 = A_0.\u1712;
						num3 = A_0.\u1713;
						num4 = this.ᜠ;
						num5 = this.ᜟ;
						num6 = this.ᜥ;
						num7 = 9;
						continue;
					case 136:
						num20 = this.ᜣ - num6;
						goto IL_0963;
					case 137:
						num11 = this.\u171A[num9 - 1];
						goto IL_1465;
					case 138:
						num21 = this.ᜤ - num6 - 1;
						goto IL_032C;
					case 139:
						if (this.\u1719 >= 19)
						{
							num7 = 118;
							continue;
						}
						this.\u171A[sprẼ.\u1715[this.\u1719++]] = 0;
						num7 = 7;
						continue;
					case 140:
						num13 = this.ᜣ - num6;
						goto IL_17C9;
					case 141:
						num22 = 3;
						goto IL_122A;
					case 142:
						goto IL_0A39;
					case 143:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_144C;
						default:
							if (false)
							{
							}
							num7 = 141;
							continue;
						}
						break;
					case 144:
						if (this.ᜤ != 0)
						{
							if (true)
							{
							}
							num7 = 107;
							continue;
						}
						goto IL_0A1D;
					case 145:
						this.\u171A = null;
						this.\u1716 = 9;
						num7 = 34;
						continue;
					case 146:
						goto IL_033C;
					case 147:
						num7 = 23;
						continue;
					case 148:
						num12 = this.ᜤ - num6 - 1;
						goto IL_170A;
					case 149:
						goto IL_0EC2;
					case 150:
						goto IL_175B;
					case 151:
						if (num15 != 16)
						{
							num7 = 111;
							continue;
						}
						goto IL_144C;
					case 152:
						goto IL_033C;
					case 153:
						num24 = this.ᜤ - num6 - 1;
						goto IL_08C4;
					case 154:
						A_1 = 0;
						num7 = 54;
						continue;
					case 155:
						goto IL_033C;
					case 156:
					{
						if (num8 != 0)
						{
							num7 = 147;
							continue;
						}
						int[] array;
						int[] array2;
						int[] array3;
						int[] array4;
						this.\u171D = new spr\u25DD(array[0], array2[0], this.ᜡ, array3[0], this.ᜡ, array4[0], A_0);
						this.\u171A = null;
						this.\u1716 = 6;
						num7 = 87;
						continue;
					}
					case 157:
						num3--;
						num4 |= (int)(A_0.ᜑ[num2++] & byte.MaxValue) << num5;
						num5 += 8;
						num7 = 53;
						continue;
					case 158:
						if (num9 + num14 <= 258 + (num8 & 31) + ((num8 >> 5) & 31))
						{
							num7 = 58;
							continue;
						}
						goto IL_13B2;
					case 159:
						goto IL_08D4;
					case 160:
						num7 = 132;
						continue;
					case 161:
						num7 = 136;
						continue;
					case 162:
						this.\u1719 = num9;
						num7 = 112;
						continue;
					case 163:
						num7 = 22;
						continue;
					}
					break;
					IL_032C:
					num10 = num21;
					num7 = 75;
					continue;
					IL_033C:
					u = this.\u1716;
					num7 = 109;
					continue;
					IL_0443:
					num7 = 115;
					continue;
					IL_0698:
					num7 = 43;
					continue;
					IL_08C4:
					num10 = num24;
					num7 = 159;
					continue;
					IL_08D4:
					num7 = 14;
					continue;
					IL_0963:
					num10 = num20;
					num7 = 27;
					continue;
					IL_0A0D:
					num10 = num23;
					num7 = 55;
					continue;
					IL_0A1D:
					num7 = 59;
					continue;
					IL_0A7F:
					A_1 = 0;
					num8 = this.\u1717;
					num7 = 37;
					continue;
					IL_0AB9:
					num7 = 28;
					continue;
					IL_0AE9:
					Buffer.BlockCopy(A_0.ᜑ, num2, this.ᜢ, num6, num8);
					num2 += num8;
					num3 -= num8;
					num6 += num8;
					num10 -= num8;
					num17 = (this.\u1717 -= num8);
					num7 = 74;
					continue;
					IL_0C28:
					num7 = 121;
					continue;
					IL_0DF3:
					num7 = 71;
					continue;
					IL_0E51:
					num7 = 35;
					continue;
					IL_0EC2:
					num7 = 139;
					continue;
					IL_0FCD:
					num8 = this.\u1718;
					num7 = 51;
					continue;
					IL_10C9:
					num7 = 129;
					continue;
					IL_11CD:
					num9 = num16;
					num7 = 105;
					continue;
					IL_122A:
					num14 = num22;
					num7 = 63;
					continue;
					IL_12E2:
					num7 = 8;
					continue;
					IL_141D:
					num7 = 151;
					continue;
					IL_144C:
					num7 = 137;
					continue;
					IL_1465:
					num15 = num11;
					num7 = 128;
					continue;
					IL_1475:
					this.\u171A[num9++] = num15;
					num7 = 44;
					continue;
					IL_1610:
					this.ᜠ = num4;
					this.ᜟ = num5;
					A_0.\u1713 = num3;
					A_0.\u1714 += (long)(num2 - A_0.\u1712);
					A_0.\u1712 = num2;
					this.ᜥ = num6;
					num7 = 135;
					continue;
					IL_170A:
					num10 = num12;
					num7 = 65;
					continue;
					IL_175B:
					this.ᜥ = num6;
					A_1 = this.ᜁ(A_0, A_1);
					num6 = this.ᜥ;
					num7 = 15;
					continue;
					IL_17C9:
					num10 = num13;
					num7 = 124;
				}
			}
			IL_0399:
			A_1 = -2;
			this.ᜠ = num4;
			this.ᜟ = num5;
			A_0.\u1713 = num3;
			A_0.\u1714 += (long)(num2 - A_0.\u1712);
			A_0.\u1712 = num2;
			this.ᜥ = num6;
			return this.ᜁ(A_0, A_1);
			IL_03CD:
			this.ᜠ = num4;
			this.ᜟ = num5;
			A_0.\u1713 = num3;
			A_0.\u1714 += (long)(num2 - A_0.\u1712);
			A_0.\u1712 = num2;
			this.ᜥ = num6;
			return this.ᜁ(A_0, A_1);
			IL_0583:
			num4 = spr\u22E9.ᜀ(num4, 3);
			num5 -= 3;
			this.\u1716 = 9;
			A_0.\u1719 = PdfNamedAction.b("\ue78dﺏ\ue491\uf593歹\uf197ﺙ벛ﲝ첟춡잣춥袧\udea9햫\udead햯", num);
			A_1 = -3;
			this.ᜠ = num4;
			this.ᜟ = num5;
			A_0.\u1713 = num3;
			A_0.\u1714 += (long)(num2 - A_0.\u1712);
			A_0.\u1712 = num2;
			this.ᜥ = num6;
			return this.ᜁ(A_0, A_1);
			IL_0622:
			this.ᜠ = num4;
			this.ᜟ = num5;
			A_0.\u1713 = num3;
			A_0.\u1714 += (long)(num2 - A_0.\u1712);
			A_0.\u1712 = num2;
			this.ᜥ = num6;
			return this.ᜁ(A_0, A_1);
			IL_06EA:
			this.\u1716 = 9;
			A_0.\u1719 = PdfNamedAction.b("\ue78dﺏ\ue491\uf593歹\uf197ﺙ벛\ued9d풟춡횣쎥첧誩캫슭\udfaf톱\udfb3隵풷\udfb9튻\ud9bd뒿\uaac1럃", num);
			A_1 = -3;
			this.ᜠ = num4;
			this.ᜟ = num5;
			A_0.\u1713 = num3;
			A_0.\u1714 += (long)(num2 - A_0.\u1712);
			A_0.\u1712 = num2;
			this.ᜥ = num6;
			return this.ᜁ(A_0, A_1);
			IL_07BD:
			this.ᜠ = num4;
			this.ᜟ = num5;
			A_0.\u1713 = num3;
			A_0.\u1714 += (long)(num2 - A_0.\u1712);
			A_0.\u1712 = num2;
			this.ᜥ = num6;
			return this.ᜁ(A_0, A_1);
			IL_0A39:
			this.ᜠ = num4;
			this.ᜟ = num5;
			A_0.\u1713 = num3;
			A_0.\u1714 += (long)(num2 - A_0.\u1712);
			A_0.\u1712 = num2;
			this.ᜥ = num6;
			return this.ᜁ(A_0, A_1);
			IL_0BA8:
			this.ᜠ = num4;
			this.ᜟ = num5;
			A_0.\u1713 = num3;
			A_0.\u1714 += (long)(num2 - A_0.\u1712);
			A_0.\u1712 = num2;
			this.ᜥ = num6;
			return this.ᜁ(A_0, A_1);
			IL_0C9D:
			IL_0C9F:
			this.\u1716 = 9;
			A_0.\u1719 = PdfNamedAction.b("揄ﾏ\ufd91뒓ﮕ聯\uf499\ue59b뺝첟잡쪣솥\udca7슩貫솭슯銱킳\udfb5쮷캹\uddbb킽ꎿꟁ\ue4c3뗅뇇Ꟊ껋ꇍ볏ꇑ", num);
			A_1 = -3;
			this.ᜠ = num4;
			this.ᜟ = num5;
			A_0.\u1713 = num3;
			A_0.\u1714 += (long)(num2 - A_0.\u1712);
			A_0.\u1712 = num2;
			this.ᜥ = num6;
			return this.ᜁ(A_0, A_1);
			IL_0D7D:
			this.ᜠ = num4;
			this.ᜟ = num5;
			A_0.\u1713 = num3;
			A_0.\u1714 += (long)(num2 - A_0.\u1712);
			A_0.\u1712 = num2;
			this.ᜥ = num6;
			return this.ᜁ(A_0, A_1);
			IL_0F6B:
			IL_0F6D:
			this.ᜠ = num4;
			this.ᜟ = num5;
			A_0.\u1713 = num3;
			A_0.\u1714 += (long)(num2 - A_0.\u1712);
			A_0.\u1712 = num2;
			this.ᜥ = num6;
			return this.ᜁ(A_0, A_1);
			IL_1053:
			this.ᜠ = num4;
			this.ᜟ = num5;
			A_0.\u1713 = num3;
			A_0.\u1714 += (long)(num2 - A_0.\u1712);
			A_0.\u1712 = num2;
			this.ᜥ = num6;
			return this.ᜁ(A_0, A_1);
			IL_126C:
			this.ᜠ = num4;
			this.ᜟ = num5;
			A_0.\u1713 = num3;
			A_0.\u1714 += (long)(num2 - A_0.\u1712);
			A_0.\u1712 = num2;
			this.ᜥ = num6;
			return this.ᜁ(A_0, A_1);
			IL_13B0:
			IL_13B2:
			this.\u171A = null;
			this.\u1716 = 9;
			A_0.\u1719 = PdfNamedAction.b("\ue78dﺏ\ue491\uf593歹\uf197ﺙ벛ﲝ즟횡蒣쪥춧쒩쮫\udaad\ud8af銱욳펵좷\udfb9\uddbb쪽", num);
			A_1 = -3;
			this.ᜠ = num4;
			this.ᜟ = num5;
			A_0.\u1713 = num3;
			A_0.\u1714 += (long)(num2 - A_0.\u1712);
			A_0.\u1712 = num2;
			this.ᜥ = num6;
			return this.ᜁ(A_0, A_1);
			IL_1583:
			IL_1585:
			A_1 = num8;
			this.ᜠ = num4;
			this.ᜟ = num5;
			A_0.\u1713 = num3;
			A_0.\u1714 += (long)(num2 - A_0.\u1712);
			A_0.\u1712 = num2;
			this.ᜥ = num6;
			return this.ᜁ(A_0, A_1);
			IL_1677:
			return this.ᜁ(A_0, A_1);
			IL_17F1:
			this.ᜠ = num4;
			this.ᜟ = num5;
			A_0.\u1713 = num3;
			A_0.\u1714 += (long)(num2 - A_0.\u1712);
			A_0.\u1712 = num2;
			this.ᜥ = num6;
			return this.ᜁ(A_0, A_1);
			IL_184A:
			IL_184C:
			A_1 = 1;
			this.ᜠ = num4;
			this.ᜟ = num5;
			A_0.\u1713 = num3;
			A_0.\u1714 += (long)(num2 - A_0.\u1712);
			A_0.\u1712 = num2;
			this.ᜥ = num6;
			return this.ᜁ(A_0, A_1);
			IL_1893:
			A_1 = -3;
			this.ᜠ = num4;
			this.ᜟ = num5;
			A_0.\u1713 = num3;
			A_0.\u1714 += (long)(num2 - A_0.\u1712);
			A_0.\u1712 = num2;
			this.ᜥ = num6;
			return this.ᜁ(A_0, A_1);
		}
		}
	}

	// Token: 0x060040B0 RID: 16560 RVA: 0x00342ECC File Offset: 0x00341ECC
	internal void ᜀ(spr\u229C A_0)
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
		this.ᜀ(A_0, null);
		this.ᜢ = null;
		this.ᜡ = null;
	}

	// Token: 0x060040B1 RID: 16561 RVA: 0x00342F20 File Offset: 0x00341F20
	internal void ᜀ(byte[] A_0, int A_1, int A_2)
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
		Buffer.BlockCopy(A_0, A_1, this.ᜢ, 0, A_2);
		this.ᜥ = A_2;
		this.ᜤ = A_2;
	}

	// Token: 0x060040B2 RID: 16562 RVA: 0x00342F7C File Offset: 0x00341F7C
	internal int ᜀ()
	{
		if (this.\u1716 == 1)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				return 1;
			}
		}
		return 0;
	}

	// Token: 0x060040B3 RID: 16563 RVA: 0x00342FC8 File Offset: 0x00341FC8
	internal int ᜁ(spr\u229C A_0, int A_1)
	{
		switch (0)
		{
		default:
		{
			int num;
			int num2;
			for (;;)
			{
				num = A_0.\u1716;
				num2 = this.ᜤ;
				int num3 = 21;
				for (;;)
				{
					int num4;
					int num5;
					switch (num3)
					{
					case 0:
						num3 = 14;
						continue;
					case 1:
						goto IL_03C2;
					case 2:
						if (true)
						{
						}
						num3 = 13;
						continue;
					case 3:
						num3 = 27;
						continue;
					case 4:
						A_1 = 0;
						num3 = 5;
						continue;
					case 5:
						goto IL_0167;
					case 6:
						if (num4 > A_0.\u1717)
						{
							num3 = 16;
							continue;
						}
						goto IL_03C2;
					case 7:
						goto IL_024C;
					case 8:
						if (this.ᜦ != null)
						{
							num3 = 28;
							continue;
						}
						goto IL_0207;
					case 9:
						goto IL_0142;
					case 10:
						A_1 = 0;
						num3 = 7;
						continue;
					case 11:
						goto IL_01D5;
					case 12:
						goto IL_035B;
					case 13:
						if (A_1 == -5)
						{
							num3 = 4;
							continue;
						}
						goto IL_0167;
					case 14:
						if (A_1 == -5)
						{
							num3 = 10;
							continue;
						}
						goto IL_024C;
					case 15:
						goto IL_0207;
					case 16:
						num4 = A_0.\u1717;
						num3 = 1;
						continue;
					case 17:
						num5 = this.ᜥ;
						goto IL_031B;
					case 18:
						if (num4 != 0)
						{
							num3 = 2;
							continue;
						}
						goto IL_0167;
					case 19:
						num2 = 0;
						num3 = 31;
						continue;
					case 20:
						if (this.ᜦ != null)
						{
							num3 = 30;
							continue;
						}
						goto IL_035B;
					case 21:
						if (num2 > this.ᜥ)
						{
							num3 = 3;
							continue;
						}
						num3 = 17;
						continue;
					case 22:
						this.ᜥ = 0;
						num3 = 11;
						continue;
					case 23:
						num4 = A_0.\u1717;
						num3 = 9;
						continue;
					case 24:
						if (num4 > A_0.\u1717)
						{
							num3 = 23;
							continue;
						}
						goto IL_0142;
					case 25:
						if (num4 != 0)
						{
							num3 = 0;
							continue;
						}
						goto IL_024C;
					case 26:
						if (num2 == this.ᜣ)
						{
							num3 = 19;
							continue;
						}
						goto IL_0407;
					case 27:
						num5 = this.ᜣ;
						goto IL_031B;
					case 28:
						A_0.\u171D = (this.ᜧ = A_0.\u171E.ᜀ(this.ᜧ, this.ᜢ, num2, num4));
						num3 = 15;
						continue;
					case 29:
						goto IL_0383;
					case 30:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0407;
						default:
							if (false)
							{
							}
							A_0.\u171D = (this.ᜧ = A_0.\u171E.ᜀ(this.ᜧ, this.ᜢ, num2, num4));
							num3 = 12;
							continue;
						}
						break;
					case 31:
						if (this.ᜥ == this.ᜣ)
						{
							num3 = 22;
							continue;
						}
						goto IL_01D5;
					}
					break;
					IL_0142:
					num3 = 18;
					continue;
					IL_0167:
					A_0.\u1717 -= num4;
					A_0.\u1718 += (long)num4;
					num3 = 8;
					continue;
					IL_01D5:
					num4 = this.ᜥ - num2;
					num3 = 6;
					continue;
					IL_0207:
					Buffer.BlockCopy(this.ᜢ, num2, A_0.\u1715, num, num4);
					num += num4;
					num2 += num4;
					num3 = 26;
					continue;
					IL_024C:
					A_0.\u1717 -= num4;
					A_0.\u1718 += (long)num4;
					num3 = 20;
					continue;
					IL_031B:
					num4 = num5 - num2;
					num3 = 24;
					continue;
					IL_035B:
					Buffer.BlockCopy(this.ᜢ, num2, A_0.\u1715, num, num4);
					num += num4;
					num2 += num4;
					num3 = 29;
					continue;
					IL_03C2:
					num3 = 25;
				}
			}
			IL_0383:
			IL_0407:
			A_0.\u1716 = num;
			this.ᜤ = num2;
			return A_1;
		}
		}
	}

	// Token: 0x060040B4 RID: 16564 RVA: 0x003433EC File Offset: 0x003423EC
	// Note: this type is marked as 'beforefieldinit'.
	static sprẼ()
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
		sprẼ.\u1714 = new int[]
		{
			0, 1, 3, 7, 15, 31, 63, 127, 255, 511,
			1023, 2047, 4095, 8191, 16383, 32767, 65535
		};
		sprẼ.\u1715 = new int[]
		{
			16, 17, 18, 0, 8, 7, 9, 6, 10, 5,
			11, 4, 12, 3, 13, 2, 14, 1, 15
		};
	}

	// Token: 0x04002DF7 RID: 11767
	private const int ᜀ = 1440;

	// Token: 0x04002DF8 RID: 11768
	private const int ᜁ = 0;

	// Token: 0x04002DF9 RID: 11769
	private const int ᜂ = 1;

	// Token: 0x04002DFA RID: 11770
	private const int ᜃ = 2;

	// Token: 0x04002DFB RID: 11771
	private const int ᜄ = -1;

	// Token: 0x04002DFC RID: 11772
	private const int ᜅ = -2;

	// Token: 0x04002DFD RID: 11773
	private const int ᜆ = -3;

	// Token: 0x04002DFE RID: 11774
	private const int ᜇ = -4;

	// Token: 0x04002DFF RID: 11775
	private const int ᜈ = -5;

	// Token: 0x04002E00 RID: 11776
	private const int ᜉ = -6;

	// Token: 0x04002E01 RID: 11777
	private const int ᜊ = 0;

	// Token: 0x04002E02 RID: 11778
	private const int ᜋ = 1;

	// Token: 0x04002E03 RID: 11779
	private const int ᜌ = 2;

	// Token: 0x04002E04 RID: 11780
	private const int ᜍ = 3;

	// Token: 0x04002E05 RID: 11781
	private const int ᜎ = 4;

	// Token: 0x04002E06 RID: 11782
	private const int ᜏ = 5;

	// Token: 0x04002E07 RID: 11783
	private const int ᜐ = 6;

	// Token: 0x04002E08 RID: 11784
	private const int ᜑ = 7;

	// Token: 0x04002E09 RID: 11785
	private const int \u1712 = 8;

	// Token: 0x04002E0A RID: 11786
	private const int \u1713 = 9;

	// Token: 0x04002E0B RID: 11787
	private static readonly int[] \u1714;

	// Token: 0x04002E0C RID: 11788
	internal static readonly int[] \u1715;

	// Token: 0x04002E0D RID: 11789
	internal int \u1716;

	// Token: 0x04002E0E RID: 11790
	internal int \u1717;

	// Token: 0x04002E0F RID: 11791
	internal int \u1718;

	// Token: 0x04002E10 RID: 11792
	internal int \u1719;

	// Token: 0x04002E11 RID: 11793
	internal int[] \u171A;

	// Token: 0x04002E12 RID: 11794
	internal int[] \u171B = new int[1];

	// Token: 0x04002E13 RID: 11795
	internal int[] \u171C = new int[1];

	// Token: 0x04002E14 RID: 11796
	internal spr\u25DD \u171D;

	// Token: 0x04002E15 RID: 11797
	internal int \u171E;

	// Token: 0x04002E16 RID: 11798
	internal int ᜟ;

	// Token: 0x04002E17 RID: 11799
	internal int ᜠ;

	// Token: 0x04002E18 RID: 11800
	internal int[] ᜡ;

	// Token: 0x04002E19 RID: 11801
	internal byte[] ᜢ;

	// Token: 0x04002E1A RID: 11802
	internal int ᜣ;

	// Token: 0x04002E1B RID: 11803
	internal int ᜤ;

	// Token: 0x04002E1C RID: 11804
	internal int ᜥ;

	// Token: 0x04002E1D RID: 11805
	internal object ᜦ;

	// Token: 0x04002E1E RID: 11806
	internal long ᜧ;
}
