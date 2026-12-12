using System;
using Spire.Pdf.Actions;

// Token: 0x02000A6D RID: 2669
internal sealed class sprⅆ
{
	// Token: 0x0600531F RID: 21279 RVA: 0x0042CE40 File Offset: 0x0042BE40
	internal sprⅆ(spr\u24B8 A_0, object A_1, int A_2)
	{
		this.ᜍ = A_0;
		this.\u1716 = new int[4320];
		this.ᜟ = new byte[A_2];
		this.\u1715 = A_2;
		this.\u1713 = A_1;
		this.\u171B = 0;
		this.ᜀ(null);
	}

	// Token: 0x06005320 RID: 21280 RVA: 0x0042CEC0 File Offset: 0x0042BEC0
	internal void ᜀ(long[] A_0)
	{
		int num = 6;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.\u1713 != null)
				{
					num = 5;
					continue;
				}
				goto IL_0122;
			case 1:
				goto IL_0122;
			case 2:
				goto IL_004E;
			case 3:
				if (this.\u171B != 4)
				{
					num = 8;
					continue;
				}
				goto IL_004E;
			case 4:
				A_0[0] = this.\u1712;
				goto IL_00C6;
			case 5:
				this.ᜍ.ᜋ = (this.\u1712 = sprᴣ.ᜀ(0L, null, 0, 0));
				num = 1;
				continue;
			case 7:
				goto IL_00FE;
			case 8:
			{
				int u171B = this.\u171B;
				num = 2;
				continue;
			}
			}
			if (A_0 != null)
			{
				num = 4;
				continue;
			}
			goto IL_00FE;
			IL_004E:
			int u171B2 = this.\u171B;
			this.\u171B = 0;
			this.ᜐ = 0;
			this.ᜏ = 0;
			this.\u171C = (this.ᜠ = 0);
			if (true)
			{
			}
			num = 0;
			continue;
			IL_00C6:
			num = 7;
			continue;
			IL_0122:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00C6;
			default:
				goto IL_0138;
			}
			IL_00FE:
			num = 3;
		}
		IL_0138:
		if (false)
		{
		}
	}

	// Token: 0x06005321 RID: 21281 RVA: 0x0042D00C File Offset: 0x0042C00C
	internal int ᜀ(int A_0)
	{
		int num = 0;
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
				num2 = this.ᜍ.ᜁ;
				num3 = this.ᜍ.ᜂ;
				num4 = this.ᜏ;
				num5 = this.ᜐ;
				num6 = this.ᜠ;
				int num7 = 131;
				for (;;)
				{
					int num9;
					int num10;
					int num11;
					int num12;
					int num13;
					int u171B;
					int num14;
					int num15;
					int num17;
					int num16;
					int num18;
					int num20;
					int num23;
					int num24;
					int num25;
					switch (num7)
					{
					case 0:
						num8 = this.ᜎ[0];
						num7 = 29;
						continue;
					case 1:
						num9 = this.\u171C - num6 - 1;
						goto IL_0ADC;
					case 2:
						num7 = 25;
						continue;
					case 3:
						num3--;
						num4 |= (int)(this.ᜍ.ᜀ[num2++] & byte.MaxValue) << num5;
						num5 += 8;
						num7 = 171;
						continue;
					case 4:
						if (num10 == 0)
						{
							num7 = 96;
							continue;
						}
						goto IL_0B61;
					case 5:
						if ((A_0 = this.\u1714.ᜀ(this, A_0)) != 1)
						{
							num7 = 19;
							continue;
						}
						A_0 = 0;
						num2 = this.ᜍ.ᜁ;
						num3 = this.ᜍ.ᜂ;
						num4 = this.ᜏ;
						num5 = this.ᜐ;
						num6 = this.ᜠ;
						num7 = 11;
						continue;
					case 6:
						if (num11 < 16)
						{
							num7 = 156;
							continue;
						}
						num7 = 136;
						continue;
					case 7:
						if (num8 > num10)
						{
							num7 = 90;
							continue;
						}
						goto IL_0BCB;
					case 8:
						goto IL_15B0;
					case 9:
						num7 = 95;
						continue;
					case 10:
						goto IL_11B6;
					case 11:
						if (num6 >= this.\u171C)
						{
							num7 = 107;
							continue;
						}
						num7 = 137;
						continue;
					case 12:
						if (num8 > num3)
						{
							num7 = 32;
							continue;
						}
						goto IL_0B9B;
					case 13:
						goto IL_087A;
					case 14:
						num7 = 161;
						continue;
					case 15:
						goto IL_036A;
					case 16:
						num12 = this.\u1715 - num6;
						goto IL_035A;
					case 17:
					{
						if (this.\u1717 < 258 + (num8 & 31) + ((num8 >> 5) & 31))
						{
							num7 = 0;
							continue;
						}
						this.\u171E[0] = -1;
						int[] array = new int[] { 9 };
						int[] array2 = new int[] { 6 };
						int[] array3 = new int[1];
						int[] array4 = new int[1];
						num8 = this.\u171D;
						num8 = this.\u1718.ᜀ(257 + (num8 & 31), 1 + ((num8 >> 5) & 31), this.ᜑ, array, array2, array3, array4, this.\u1716, this.ᜍ);
						num7 = 79;
						continue;
					}
					case 18:
						if (num3 != 0)
						{
							num7 = 157;
							continue;
						}
						goto IL_1451;
					case 19:
						goto IL_18C0;
					case 20:
						num7 = 101;
						continue;
					case 21:
						if (--num13 == 0)
						{
							num7 = 119;
							continue;
						}
						goto IL_168D;
					case 22:
						goto IL_101C;
					case 23:
						A_0 = 0;
						num7 = 46;
						continue;
					case 24:
						num7 = 111;
						continue;
					case 25:
						goto IL_036A;
					case 26:
						switch (u171B)
						{
						case 0:
							goto IL_04A5;
						case 1:
							goto IL_073A;
						case 2:
							num7 = 45;
							continue;
						case 3:
							goto IL_0D1D;
						case 4:
							goto IL_101C;
						case 5:
							goto IL_11B6;
						case 6:
							goto IL_1846;
						case 7:
							goto IL_19A1;
						case 8:
							goto IL_1AA4;
						case 9:
							goto IL_1AFE;
						default:
							num7 = 168;
							continue;
						}
						break;
					case 27:
						A_0 = 0;
						num7 = 155;
						continue;
					case 28:
						goto IL_12CA;
					case 29:
						goto IL_12CA;
					case 30:
						this.ᜑ = null;
						this.\u171B = 9;
						num7 = 62;
						continue;
					case 31:
						goto IL_0ED4;
					case 32:
						num8 = num3;
						num7 = 99;
						continue;
					case 33:
						num9 = this.\u1715 - num6;
						goto IL_0ADC;
					case 34:
						if (num3 != 0)
						{
							num7 = 160;
							continue;
						}
						goto IL_123C;
					case 35:
						goto IL_0E6C;
					case 36:
						num14 = this.\u1715 - num6;
						goto IL_0A32;
					case 37:
						num7 = 58;
						continue;
					case 38:
						num7 = 36;
						continue;
					case 39:
						if (num5 >= 3)
						{
							num7 = 140;
							continue;
						}
						num7 = 59;
						continue;
					case 40:
						num15 = this.\u171C - num6 - 1;
						goto IL_0994;
					case 41:
						num16 = this.ᜑ[num17 - 1];
						goto IL_167D;
					case 42:
						goto IL_0EB5;
					case 43:
						if (this.\u1717 >= 4 + sprᦍ.ᜀ(this.\u171D, 10))
						{
							num7 = 37;
							continue;
						}
						goto IL_0FBE;
					case 44:
						if (num6 >= this.\u171C)
						{
							num7 = 70;
							continue;
						}
						num7 = 40;
						continue;
					case 45:
						if (num3 == 0)
						{
							num7 = 13;
							continue;
						}
						num7 = 133;
						continue;
					case 46:
						num3--;
						num4 |= (int)(this.ᜍ.ᜀ[num2++] & byte.MaxValue) << num5;
						num5 += 8;
						num7 = 72;
						continue;
					case 47:
						if (num5 >= 32)
						{
							num7 = 167;
							continue;
						}
						num7 = 51;
						continue;
					case 48:
						goto IL_0EB5;
					case 49:
						num18 = num11 - 14;
						goto IL_13CE;
					case 50:
						goto IL_11B6;
					case 51:
						if (num3 != 0)
						{
							num7 = 55;
							continue;
						}
						goto IL_06AC;
					case 52:
						if (num5 >= 3)
						{
							num7 = 77;
							continue;
						}
						num7 = 97;
						continue;
					case 53:
						this.\u171B = 0;
						num7 = 115;
						continue;
					case 54:
						num7 = 112;
						continue;
					case 55:
						A_0 = 0;
						num7 = 91;
						continue;
					case 56:
						goto IL_036A;
					case 57:
						goto IL_09A4;
					case 58:
						goto IL_108D;
					case 59:
						if (num3 != 0)
						{
							num7 = 23;
							continue;
						}
						goto IL_0F30;
					case 60:
						goto IL_0BCB;
					case 61:
						goto IL_1846;
					case 62:
						goto IL_1141;
					case 63:
					{
						int num19;
						if (num19 >= num8)
						{
							num7 = 139;
							continue;
						}
						this.ᜑ[num19] = 0;
						num19++;
						num7 = 48;
						continue;
					}
					case 64:
						num20 = this.\u171C - num6 - 1;
						goto IL_1A0E;
					case 65:
						goto IL_03C7;
					case 66:
						if ((sprᦍ.ᜀ(~num4, 16) & 65535) != (num4 & 65535))
						{
							num7 = 100;
							continue;
						}
						this.\u171A = num4 & 65535;
						num5 = (num4 = 0);
						num7 = 123;
						continue;
					case 67:
						goto IL_0D95;
					case 68:
						num7 = 108;
						continue;
					case 69:
						num7 = 49;
						continue;
					case 70:
						num7 = 71;
						continue;
					case 71:
						num15 = this.\u1715 - num6;
						goto IL_0994;
					case 72:
						goto IL_0FBE;
					case 73:
						A_0 = 0;
						num7 = 130;
						continue;
					case 74:
						goto IL_17AE;
					case 75:
						if (this.\u171C != this.ᜠ)
						{
							num7 = 165;
							continue;
						}
						this.\u171B = 8;
						num7 = 169;
						continue;
					case 76:
						goto IL_0AEC;
					case 77:
					{
						num8 = num4 & 7;
						this.\u1719 = num8 & 1;
						int num21 = sprᦍ.ᜀ(num8, 1);
						num7 = 142;
						continue;
					}
					case 78:
						num7 = 105;
						continue;
					case 79:
					{
						if (num8 != 0)
						{
							num7 = 150;
							continue;
						}
						int[] array;
						int[] array2;
						int[] array3;
						int[] array4;
						this.\u1714.ᜀ(array[0], array2[0], this.\u1716, array3[0], this.\u1716, array4[0]);
						this.\u171B = 6;
						num7 = 61;
						continue;
					}
					case 80:
						if ((num8 & 31) <= 29)
						{
							num7 = 89;
							continue;
						}
						goto IL_0D97;
					case 81:
						num18 = 7;
						goto IL_13CE;
					case 82:
						if (num5 >= num8 + num17)
						{
							num7 = 109;
							continue;
						}
						num7 = 18;
						continue;
					case 83:
						num3--;
						num4 |= (int)(this.ᜍ.ᜀ[num2++] & byte.MaxValue) << num5;
						num5 += 8;
						num7 = 28;
						continue;
					case 84:
						num6 = 0;
						num7 = 44;
						continue;
					case 85:
						if (num11 != 16)
						{
							num7 = 166;
							continue;
						}
						num7 = 41;
						continue;
					case 86:
						num20 = this.\u1715 - num6;
						goto IL_1A0E;
					case 87:
						this.ᜑ = null;
						this.\u171B = 9;
						num7 = 74;
						continue;
					case 88:
						if (num17 + num13 <= 258 + (num8 & 31) + ((num8 >> 5) & 31))
						{
							num7 = 14;
							continue;
						}
						goto IL_15B2;
					case 89:
						num7 = 129;
						continue;
					case 90:
						goto IL_0BB8;
					case 91:
						num3--;
						num4 |= (int)(this.ᜍ.ᜀ[num2++] & byte.MaxValue) << num5;
						num5 += 8;
						num7 = 147;
						continue;
					case 92:
						if (A_0 == -3)
						{
							num7 = 30;
							continue;
						}
						goto IL_1143;
					case 93:
						A_0 = num8;
						num7 = 92;
						continue;
					case 94:
						if (num10 == 0)
						{
							num7 = 113;
							continue;
						}
						goto IL_0B61;
					case 95:
						this.\u171B = ((this.\u1719 != 0) ? 7 : 0);
						num7 = 143;
						continue;
					case 96:
						this.ᜠ = num6;
						A_0 = this.ᜁ(A_0);
						num6 = this.ᜠ;
						num7 = 154;
						continue;
					case 97:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0BB8;
						default:
							if (false)
							{
							}
							if (num3 != 0)
							{
								num7 = 27;
								continue;
							}
							goto IL_0417;
						}
						break;
					case 98:
					{
						int num22 = this.\u171E[0];
						num8 = this.\u1716[(this.\u171E[0] + (num4 & sprⅆ.ᜋ[num8])) * 3 + 1];
						num11 = this.\u1716[(this.\u171E[0] + (num4 & sprⅆ.ᜋ[num8])) * 3 + 2];
						num7 = 6;
						continue;
					}
					case 99:
						goto IL_0B9B;
					case 100:
						goto IL_078F;
					case 101:
						num23 = 3;
						goto IL_140F;
					case 102:
						if (this.\u171C != 0)
						{
							num7 = 84;
							continue;
						}
						goto IL_09A4;
					case 103:
						if (num3 != 0)
						{
							num7 = 73;
							continue;
						}
						goto IL_0C8F;
					case 104:
						goto IL_14DF;
					case 105:
						if (this.\u171C != 0)
						{
							num7 = 158;
							continue;
						}
						goto IL_0AEC;
					case 106:
						goto IL_04A5;
					case 107:
						num7 = 172;
						continue;
					case 108:
					{
						if (this.ᜑ.Length < num8)
						{
							num7 = 35;
							continue;
						}
						int num19 = 0;
						num7 = 42;
						continue;
					}
					case 109:
						num4 = sprᦍ.ᜀ(num4, num8);
						num5 -= num8;
						num13 += num4 & sprⅆ.ᜋ[num17];
						num4 = sprᦍ.ᜀ(num4, num17);
						num5 -= num17;
						num17 = this.\u1717;
						num8 = this.\u171D;
						num7 = 88;
						continue;
					case 110:
						if (num11 != 18)
						{
							num7 = 20;
							continue;
						}
						num7 = 163;
						continue;
					case 111:
						if (num17 < 1)
						{
							num7 = 8;
							continue;
						}
						goto IL_1635;
					case 112:
						if (num6 == this.\u1715)
						{
							num7 = 149;
							continue;
						}
						goto IL_09A4;
					case 113:
						goto IL_0B08;
					case 114:
						if (true)
						{
						}
						if (num6 >= this.\u171C)
						{
							num7 = 116;
							continue;
						}
						num7 = 1;
						continue;
					case 115:
						goto IL_036A;
					case 116:
						num7 = 33;
						continue;
					case 117:
						goto IL_036A;
					case 118:
						num7 = 16;
						continue;
					case 119:
						this.\u1717 = num17;
						num7 = 132;
						continue;
					case 120:
						this.ᜎ[0] = 7;
						num8 = this.\u1718.ᜀ(this.ᜑ, this.ᜎ, this.\u171E, this.\u1716, this.ᜍ);
						num7 = 153;
						continue;
					case 121:
						goto IL_036A;
					case 122:
						goto IL_168D;
					case 123:
						this.\u171B = ((this.\u171A != 0) ? 2 : ((this.\u1719 != 0) ? 7 : 0));
						num7 = 121;
						continue;
					case 124:
						num12 = this.\u171C - num6 - 1;
						goto IL_035A;
					case 125:
						num14 = this.\u171C - num6 - 1;
						goto IL_0A32;
					case 126:
						num7 = 86;
						continue;
					case 127:
						goto IL_19A1;
					case 128:
						num8 = (this.\u171D = num4 & 16383);
						num7 = 80;
						continue;
					case 129:
						if (((num8 >> 5) & 31) > 29)
						{
							num7 = 67;
							continue;
						}
						num8 = 258 + (num8 & 31) + ((num8 >> 5) & 31);
						num7 = 145;
						continue;
					case 130:
						num3--;
						num4 |= (int)(this.ᜍ.ᜀ[num2++] & byte.MaxValue) << num5;
						num5 += 8;
						num7 = 146;
						continue;
					case 131:
						if (num6 >= this.\u171C)
						{
							num7 = 118;
							continue;
						}
						num7 = 124;
						continue;
					case 132:
						goto IL_11B6;
					case 133:
						if (num10 == 0)
						{
							num7 = 54;
							continue;
						}
						goto IL_0B61;
					case 134:
						num16 = 0;
						goto IL_167D;
					case 135:
						if (this.\u1717 >= 19)
						{
							num7 = 120;
							continue;
						}
						this.ᜑ[sprⅆ.ᜌ[this.\u1717++]] = 0;
						num7 = 159;
						continue;
					case 136:
						if (num11 != 18)
						{
							num7 = 69;
							continue;
						}
						num7 = 81;
						continue;
					case 137:
						num24 = this.\u171C - num6 - 1;
						goto IL_1950;
					case 138:
						if (num5 >= num8)
						{
							num7 = 98;
							continue;
						}
						num7 = 34;
						continue;
					case 139:
						goto IL_0ED4;
					case 140:
						this.ᜑ[sprⅆ.ᜌ[this.\u1717++]] = num4 & 7;
						num4 = sprᦍ.ᜀ(num4, 3);
						num5 -= 3;
						num7 = 151;
						continue;
					case 141:
						if (num25 == 0)
						{
							num7 = 9;
							continue;
						}
						goto IL_036A;
					case 142:
					{
						int num21;
						switch (num21)
						{
						case 0:
							num4 = sprᦍ.ᜀ(num4, 3);
							num5 -= 3;
							num8 = num5 & 7;
							num4 = sprᦍ.ᜀ(num4, num8);
							num5 -= num8;
							this.\u171B = 1;
							num7 = 15;
							continue;
						case 1:
						{
							int[] array5 = new int[1];
							int[] array6 = new int[1];
							int[][] array7 = new int[1][];
							int[][] array8 = new int[1][];
							spr\u2212.ᜀ(array5, array6, array7, array8, this.ᜍ);
							this.\u1714.ᜀ(array5[0], array6[0], array7[0], 0, array8[0], 0);
							num4 = sprᦍ.ᜀ(num4, 3);
							num5 -= 3;
							this.\u171B = 6;
							num7 = 56;
							continue;
						}
						case 2:
							num4 = sprᦍ.ᜀ(num4, 3);
							num5 -= 3;
							this.\u171B = 3;
							num7 = 164;
							continue;
						case 3:
							goto IL_05EB;
						default:
							num7 = 2;
							continue;
						}
						break;
					}
					case 143:
						goto IL_036A;
					case 144:
						if (num5 >= 14)
						{
							num7 = 128;
							continue;
						}
						num7 = 103;
						continue;
					case 145:
						if (this.ᜑ != null)
						{
							num7 = 68;
							continue;
						}
						goto IL_0E6C;
					case 146:
						goto IL_0D1D;
					case 147:
						goto IL_073A;
					case 148:
						if (num8 == -3)
						{
							num7 = 87;
							continue;
						}
						goto IL_17B0;
					case 149:
						num7 = 102;
						continue;
					case 150:
						num7 = 148;
						continue;
					case 151:
						goto IL_101C;
					case 152:
						if (num6 >= this.\u171C)
						{
							num7 = 126;
							continue;
						}
						num7 = 64;
						continue;
					case 153:
						if (num8 != 0)
						{
							num7 = 93;
							continue;
						}
						this.\u1717 = 0;
						this.\u171B = 5;
						num7 = 50;
						continue;
					case 154:
						if (num6 >= this.\u171C)
						{
							num7 = 38;
							continue;
						}
						num7 = 125;
						continue;
					case 155:
						num3--;
						num4 |= (int)(this.ᜍ.ᜀ[num2++] & byte.MaxValue) << num5;
						num5 += 8;
						num7 = 106;
						continue;
					case 156:
						num4 = sprᦍ.ᜀ(num4, num8);
						num5 -= num8;
						this.ᜑ[this.\u1717++] = num11;
						num7 = 10;
						continue;
					case 157:
						A_0 = 0;
						num7 = 3;
						continue;
					case 158:
						num6 = 0;
						num7 = 114;
						continue;
					case 159:
						goto IL_108D;
					case 160:
						A_0 = 0;
						num7 = 83;
						continue;
					case 161:
						if (num11 == 16)
						{
							num7 = 24;
							continue;
						}
						goto IL_1635;
					case 162:
						if (num6 == this.\u1715)
						{
							num7 = 78;
							continue;
						}
						goto IL_0AEC;
					case 163:
						num23 = 11;
						goto IL_140F;
					case 164:
						goto IL_036A;
					case 165:
						goto IL_1A36;
					case 166:
						num7 = 134;
						continue;
					case 167:
						num7 = 66;
						continue;
					case 168:
						num7 = 65;
						continue;
					case 169:
						goto IL_1AA2;
					case 170:
						if (this.\u1719 == 0)
						{
							num7 = 53;
							continue;
						}
						this.\u171B = 7;
						num7 = 127;
						continue;
					case 171:
						goto IL_14DF;
					case 172:
						num24 = this.\u1715 - num6;
						goto IL_1950;
					}
					break;
					IL_035A:
					num10 = num12;
					num7 = 117;
					continue;
					IL_036A:
					u171B = this.\u171B;
					num7 = 26;
					continue;
					IL_04A5:
					num7 = 52;
					continue;
					IL_073A:
					num7 = 47;
					continue;
					IL_0994:
					num10 = num15;
					num7 = 57;
					continue;
					IL_09A4:
					num7 = 4;
					continue;
					IL_0A32:
					num10 = num14;
					num7 = 162;
					continue;
					IL_0ADC:
					num10 = num9;
					num7 = 76;
					continue;
					IL_0AEC:
					num7 = 94;
					continue;
					IL_0B61:
					A_0 = 0;
					num8 = this.\u171A;
					num7 = 12;
					continue;
					IL_0B9B:
					num7 = 7;
					continue;
					IL_0BB8:
					num8 = num10;
					num7 = 60;
					continue;
					IL_0BCB:
					Array.Copy(this.ᜍ.ᜀ, num2, this.ᜟ, num6, num8);
					num2 += num8;
					num3 -= num8;
					num6 += num8;
					num10 -= num8;
					num25 = (this.\u171A -= num8);
					num7 = 141;
					continue;
					IL_0D1D:
					num7 = 144;
					continue;
					IL_0E6C:
					this.ᜑ = new int[num8];
					num7 = 31;
					continue;
					IL_0EB5:
					num7 = 63;
					continue;
					IL_0ED4:
					num4 = sprᦍ.ᜀ(num4, 14);
					num5 -= 14;
					this.\u1717 = 0;
					this.\u171B = 4;
					num7 = 22;
					continue;
					IL_0FBE:
					num7 = 39;
					continue;
					IL_101C:
					num7 = 43;
					continue;
					IL_108D:
					num7 = 135;
					continue;
					IL_11B6:
					num8 = this.\u171D;
					num7 = 17;
					continue;
					IL_12CA:
					num7 = 138;
					continue;
					IL_13CE:
					num17 = num18;
					num7 = 110;
					continue;
					IL_140F:
					num13 = num23;
					num7 = 104;
					continue;
					IL_14DF:
					num7 = 82;
					continue;
					IL_1635:
					num7 = 85;
					continue;
					IL_167D:
					num11 = num16;
					num7 = 122;
					continue;
					IL_168D:
					this.ᜑ[num17++] = num11;
					num7 = 21;
					continue;
					IL_1846:
					this.ᜏ = num4;
					this.ᜐ = num5;
					this.ᜍ.ᜂ = num3;
					this.ᜍ.ᜃ += (long)(num2 - this.ᜍ.ᜁ);
					this.ᜍ.ᜁ = num2;
					this.ᜠ = num6;
					num7 = 5;
					continue;
					IL_1950:
					num10 = num24;
					num7 = 170;
					continue;
					IL_19A1:
					this.ᜠ = num6;
					A_0 = this.ᜁ(A_0);
					num6 = this.ᜠ;
					num7 = 152;
					continue;
					IL_1A0E:
					num10 = num20;
					num7 = 75;
				}
			}
			IL_03C7:
			A_0 = -2;
			this.ᜏ = num4;
			this.ᜐ = num5;
			this.ᜍ.ᜂ = num3;
			this.ᜍ.ᜃ += (long)(num2 - this.ᜍ.ᜁ);
			this.ᜍ.ᜁ = num2;
			this.ᜠ = num6;
			return this.ᜁ(A_0);
			IL_0417:
			this.ᜏ = num4;
			this.ᜐ = num5;
			this.ᜍ.ᜂ = num3;
			this.ᜍ.ᜃ += (long)(num2 - this.ᜍ.ᜁ);
			this.ᜍ.ᜁ = num2;
			this.ᜠ = num6;
			return this.ᜁ(A_0);
			IL_05EB:
			num4 = sprᦍ.ᜀ(num4, 3);
			num5 -= 3;
			this.\u171B = 9;
			this.ᜍ.ᜈ = PdfNamedAction.b("\u177d\uee7f\uf481\ue583\uea85\ue187\uee89겋\uec8dﲏ\ufd91\uf793ﶕ뢗\uee99\ue59b\uee9d얟", num);
			A_0 = -3;
			this.ᜏ = num4;
			this.ᜐ = num5;
			this.ᜍ.ᜂ = num3;
			this.ᜍ.ᜃ += (long)(num2 - this.ᜍ.ᜁ);
			this.ᜍ.ᜁ = num2;
			this.ᜠ = num6;
			return this.ᜁ(A_0);
			IL_06AC:
			this.ᜏ = num4;
			this.ᜐ = num5;
			this.ᜍ.ᜂ = num3;
			this.ᜍ.ᜃ += (long)(num2 - this.ᜍ.ᜁ);
			this.ᜍ.ᜁ = num2;
			this.ᜠ = num6;
			return this.ᜁ(A_0);
			IL_078F:
			this.\u171B = 9;
			this.ᜍ.ᜈ = PdfNamedAction.b("\u177d\uee7f\uf481\ue583\uea85\ue187\uee89겋ﶍ\ue48f\ufd91\ue693\uf395ﲗ몙ﺛ\uf29d쾟송쾣蚥쒧쾩슫즭쒯\udab1잳", num);
			A_0 = -3;
			this.ᜏ = num4;
			this.ᜐ = num5;
			this.ᜍ.ᜂ = num3;
			this.ᜍ.ᜃ += (long)(num2 - this.ᜍ.ᜁ);
			this.ᜍ.ᜁ = num2;
			this.ᜠ = num6;
			return this.ᜁ(A_0);
			IL_087A:
			this.ᜏ = num4;
			this.ᜐ = num5;
			this.ᜍ.ᜂ = num3;
			this.ᜍ.ᜃ += (long)(num2 - this.ᜍ.ᜁ);
			this.ᜍ.ᜁ = num2;
			this.ᜠ = num6;
			return this.ᜁ(A_0);
			IL_0B08:
			this.ᜏ = num4;
			this.ᜐ = num5;
			this.ᜍ.ᜂ = num3;
			this.ᜍ.ᜃ += (long)(num2 - this.ᜍ.ᜁ);
			this.ᜍ.ᜁ = num2;
			this.ᜠ = num6;
			return this.ᜁ(A_0);
			IL_0C8F:
			this.ᜏ = num4;
			this.ᜐ = num5;
			this.ᜍ.ᜂ = num3;
			this.ᜍ.ᜃ += (long)(num2 - this.ᜍ.ᜁ);
			this.ᜍ.ᜁ = num2;
			this.ᜠ = num6;
			return this.ᜁ(A_0);
			IL_0D95:
			IL_0D97:
			this.\u171B = 9;
			this.ᜍ.ᜈ = PdfNamedAction.b("\u0a7d\uef7f\ued81ꒃ\ueb85\ue987\ue489\uf58b꺍ﲏ\uf791望\uf195\uec97\uf299벛\uf19d튟芡삣쾥\udba7\udea9춫삭펯ힱ钳억솷ힹ\udebb톽겿뇁", num);
			A_0 = -3;
			this.ᜏ = num4;
			this.ᜐ = num5;
			this.ᜍ.ᜂ = num3;
			this.ᜍ.ᜃ += (long)(num2 - this.ᜍ.ᜁ);
			this.ᜍ.ᜁ = num2;
			this.ᜠ = num6;
			return this.ᜁ(A_0);
			IL_0F30:
			this.ᜏ = num4;
			this.ᜐ = num5;
			this.ᜍ.ᜂ = num3;
			this.ᜍ.ᜃ += (long)(num2 - this.ᜍ.ᜁ);
			this.ᜍ.ᜁ = num2;
			this.ᜠ = num6;
			return this.ᜁ(A_0);
			IL_1141:
			IL_1143:
			this.ᜏ = num4;
			this.ᜐ = num5;
			this.ᜍ.ᜂ = num3;
			this.ᜍ.ᜃ += (long)(num2 - this.ᜍ.ᜁ);
			this.ᜍ.ᜁ = num2;
			this.ᜠ = num6;
			return this.ᜁ(A_0);
			IL_123C:
			this.ᜏ = num4;
			this.ᜐ = num5;
			this.ᜍ.ᜂ = num3;
			this.ᜍ.ᜃ += (long)(num2 - this.ᜍ.ᜁ);
			this.ᜍ.ᜁ = num2;
			this.ᜠ = num6;
			return this.ᜁ(A_0);
			IL_1451:
			this.ᜏ = num4;
			this.ᜐ = num5;
			this.ᜍ.ᜂ = num3;
			this.ᜍ.ᜃ += (long)(num2 - this.ᜍ.ᜁ);
			this.ᜍ.ᜁ = num2;
			this.ᜠ = num6;
			return this.ᜁ(A_0);
			IL_15B0:
			IL_15B2:
			this.ᜑ = null;
			this.\u171B = 9;
			this.ᜍ.ᜈ = PdfNamedAction.b("\u177d\uee7f\uf481\ue583\uea85\ue187\uee89겋\uec8d憐\ue691뒓歹ﶗ\uf499ﮛ\uea9d좟芡횣쎥\ud8a7쾩춫\udaad", num);
			A_0 = -3;
			this.ᜏ = num4;
			this.ᜐ = num5;
			this.ᜍ.ᜂ = num3;
			this.ᜍ.ᜃ += (long)(num2 - this.ᜍ.ᜁ);
			this.ᜍ.ᜁ = num2;
			this.ᜠ = num6;
			return this.ᜁ(A_0);
			IL_17AE:
			IL_17B0:
			A_0 = num8;
			this.ᜏ = num4;
			this.ᜐ = num5;
			this.ᜍ.ᜂ = num3;
			this.ᜍ.ᜃ += (long)(num2 - this.ᜍ.ᜁ);
			this.ᜍ.ᜁ = num2;
			this.ᜠ = num6;
			return this.ᜁ(A_0);
			IL_18C0:
			return this.ᜁ(A_0);
			IL_1A36:
			this.ᜏ = num4;
			this.ᜐ = num5;
			this.ᜍ.ᜂ = num3;
			this.ᜍ.ᜃ += (long)(num2 - this.ᜍ.ᜁ);
			this.ᜍ.ᜁ = num2;
			this.ᜠ = num6;
			return this.ᜁ(A_0);
			IL_1AA2:
			IL_1AA4:
			A_0 = 1;
			this.ᜏ = num4;
			this.ᜐ = num5;
			this.ᜍ.ᜂ = num3;
			this.ᜍ.ᜃ += (long)(num2 - this.ᜍ.ᜁ);
			this.ᜍ.ᜁ = num2;
			this.ᜠ = num6;
			return this.ᜁ(A_0);
			IL_1AFE:
			A_0 = -3;
			this.ᜏ = num4;
			this.ᜐ = num5;
			this.ᜍ.ᜂ = num3;
			this.ᜍ.ᜃ += (long)(num2 - this.ᜍ.ᜁ);
			this.ᜍ.ᜁ = num2;
			this.ᜠ = num6;
			return this.ᜁ(A_0);
		}
		}
	}

	// Token: 0x06005322 RID: 21282 RVA: 0x0042EBCC File Offset: 0x0042DBCC
	internal void ᜀ()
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
		this.ᜀ(null);
		this.ᜟ = null;
		this.\u1716 = null;
	}

	// Token: 0x06005323 RID: 21283 RVA: 0x0042EC1C File Offset: 0x0042DC1C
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
		Array.Copy(A_0, A_1, this.ᜟ, 0, A_2);
		this.ᜠ = A_2;
		this.\u171C = A_2;
	}

	// Token: 0x06005324 RID: 21284 RVA: 0x0042EC78 File Offset: 0x0042DC78
	internal int ᜁ()
	{
		while (this.\u171B != 1)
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
				if (true)
				{
				}
				return 0;
			}
		}
		return 1;
	}

	// Token: 0x06005325 RID: 21285 RVA: 0x0042ECC4 File Offset: 0x0042DCC4
	internal int ᜁ(int A_0)
	{
		switch (0)
		{
		default:
		{
			int num;
			int num2;
			for (;;)
			{
				num = this.ᜍ.ᜅ;
				num2 = this.\u171C;
				int num3 = 3;
				for (;;)
				{
					int num4;
					int u;
					switch (num3)
					{
					case 0:
						num3 = 15;
						continue;
					case 1:
						if (num4 > this.ᜍ.ᜆ)
						{
							num3 = 7;
							continue;
						}
						goto IL_00D2;
					case 2:
						if (A_0 == -5)
						{
							num3 = 20;
							continue;
						}
						goto IL_0268;
					case 3:
						if (num2 > this.ᜠ)
						{
							num3 = 0;
							continue;
						}
						num3 = 24;
						continue;
					case 4:
						num4 = this.ᜍ.ᜆ;
						num3 = 16;
						continue;
					case 5:
						if (num4 != 0)
						{
							num3 = 26;
							continue;
						}
						goto IL_0268;
					case 6:
						if (this.ᜠ == this.\u1715)
						{
							num3 = 13;
							continue;
						}
						goto IL_0214;
					case 7:
						num4 = this.ᜍ.ᜆ;
						num3 = 29;
						continue;
					case 8:
						goto IL_03C8;
					case 9:
						goto IL_0268;
					case 10:
						if (A_0 == -5)
						{
							num3 = 12;
							continue;
						}
						goto IL_01C5;
					case 11:
						goto IL_0214;
					case 12:
						A_0 = 0;
						num3 = 22;
						continue;
					case 13:
						this.ᜠ = 0;
						num3 = 11;
						continue;
					case 14:
						num2 = 0;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_033E;
						default:
							if (false)
							{
							}
							num3 = 6;
							continue;
						}
						break;
					case 15:
						u = this.\u1715;
						goto IL_03CA;
					case 16:
						goto IL_03F8;
					case 17:
						this.ᜍ.ᜋ = (this.\u1712 = sprᴣ.ᜀ(this.\u1712, this.ᜟ, num2, num4));
						num3 = 25;
						continue;
					case 18:
						goto IL_039B;
					case 19:
						if (num2 == this.\u1715)
						{
							num3 = 14;
							continue;
						}
						goto IL_041D;
					case 20:
						A_0 = 0;
						goto IL_033E;
					case 21:
						this.ᜍ.ᜋ = (this.\u1712 = sprᴣ.ᜀ(this.\u1712, this.ᜟ, num2, num4));
						num3 = 18;
						continue;
					case 22:
						goto IL_01C5;
					case 23:
						if (num4 > this.ᜍ.ᜆ)
						{
							num3 = 4;
							continue;
						}
						goto IL_03F8;
					case 24:
						u = this.ᜠ;
						goto IL_03CA;
					case 25:
						if (true)
						{
						}
						goto IL_013B;
					case 26:
						num3 = 2;
						continue;
					case 27:
						if (this.\u1713 != null)
						{
							num3 = 17;
							continue;
						}
						goto IL_013B;
					case 28:
						if (this.\u1713 != null)
						{
							num3 = 21;
							continue;
						}
						goto IL_039B;
					case 29:
						goto IL_00D2;
					}
					break;
					IL_00D2:
					num3 = 5;
					continue;
					IL_013B:
					Array.Copy(this.ᜟ, num2, this.ᜍ.ᜄ, num, num4);
					num += num4;
					num2 += num4;
					num3 = 19;
					continue;
					IL_01C5:
					this.ᜍ.ᜆ -= num4;
					this.ᜍ.ᜇ += (long)num4;
					num3 = 27;
					continue;
					IL_0214:
					num4 = this.ᜠ - num2;
					num3 = 1;
					continue;
					IL_0268:
					this.ᜍ.ᜆ -= num4;
					this.ᜍ.ᜇ += (long)num4;
					num3 = 28;
					continue;
					IL_033E:
					num3 = 9;
					continue;
					IL_039B:
					Array.Copy(this.ᜟ, num2, this.ᜍ.ᜄ, num, num4);
					num += num4;
					num2 += num4;
					num3 = 8;
					continue;
					IL_03CA:
					num4 = u - num2;
					num3 = 23;
					continue;
					IL_03F8:
					num3 = 10;
				}
			}
			IL_03C8:
			IL_041D:
			this.ᜍ.ᜅ = num;
			this.\u171C = num2;
			return A_0;
		}
		}
	}

	// Token: 0x06005326 RID: 21286 RVA: 0x0042F104 File Offset: 0x0042E104
	// Note: this type is marked as 'beforefieldinit'.
	static sprⅆ()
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
		sprⅆ.ᜋ = new int[]
		{
			0, 1, 3, 7, 15, 31, 63, 127, 255, 511,
			1023, 2047, 4095, 8191, 16383, 32767, 65535
		};
		sprⅆ.ᜌ = new int[]
		{
			16, 17, 18, 0, 8, 7, 9, 6, 10, 5,
			11, 4, 12, 3, 13, 2, 14, 1, 15
		};
	}

	// Token: 0x04003B7E RID: 15230
	private const int ᜀ = 1440;

	// Token: 0x04003B7F RID: 15231
	private const int ᜁ = 0;

	// Token: 0x04003B80 RID: 15232
	private const int ᜂ = 1;

	// Token: 0x04003B81 RID: 15233
	private const int ᜃ = 2;

	// Token: 0x04003B82 RID: 15234
	private const int ᜄ = 3;

	// Token: 0x04003B83 RID: 15235
	private const int ᜅ = 4;

	// Token: 0x04003B84 RID: 15236
	private const int ᜆ = 5;

	// Token: 0x04003B85 RID: 15237
	private const int ᜇ = 6;

	// Token: 0x04003B86 RID: 15238
	private const int ᜈ = 7;

	// Token: 0x04003B87 RID: 15239
	private const int ᜉ = 8;

	// Token: 0x04003B88 RID: 15240
	private const int ᜊ = 9;

	// Token: 0x04003B89 RID: 15241
	private static readonly int[] ᜋ;

	// Token: 0x04003B8A RID: 15242
	internal static readonly int[] ᜌ;

	// Token: 0x04003B8B RID: 15243
	internal spr\u24B8 ᜍ;

	// Token: 0x04003B8C RID: 15244
	internal int[] ᜎ = new int[1];

	// Token: 0x04003B8D RID: 15245
	internal int ᜏ;

	// Token: 0x04003B8E RID: 15246
	internal int ᜐ;

	// Token: 0x04003B8F RID: 15247
	internal int[] ᜑ;

	// Token: 0x04003B90 RID: 15248
	internal long \u1712;

	// Token: 0x04003B91 RID: 15249
	internal object \u1713;

	// Token: 0x04003B92 RID: 15250
	internal sprᠱ \u1714 = new sprᠱ();

	// Token: 0x04003B93 RID: 15251
	internal int \u1715;

	// Token: 0x04003B94 RID: 15252
	internal int[] \u1716;

	// Token: 0x04003B95 RID: 15253
	internal int \u1717;

	// Token: 0x04003B96 RID: 15254
	internal spr\u2212 \u1718 = new spr\u2212();

	// Token: 0x04003B97 RID: 15255
	internal int \u1719;

	// Token: 0x04003B98 RID: 15256
	internal int \u171A;

	// Token: 0x04003B99 RID: 15257
	internal int \u171B;

	// Token: 0x04003B9A RID: 15258
	internal int \u171C;

	// Token: 0x04003B9B RID: 15259
	internal int \u171D;

	// Token: 0x04003B9C RID: 15260
	internal int[] \u171E = new int[1];

	// Token: 0x04003B9D RID: 15261
	internal byte[] ᜟ;

	// Token: 0x04003B9E RID: 15262
	internal int ᜠ;
}
