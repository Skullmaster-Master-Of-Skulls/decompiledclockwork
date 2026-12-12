using System;
using Spire.Pdf.Actions;

// Token: 0x02000612 RID: 1554
internal sealed class spr\u2212
{
	// Token: 0x06002C86 RID: 11398 RVA: 0x002240FC File Offset: 0x002230FC
	private int ᜀ(int[] A_0, int A_1, int A_2, int A_3, int[] A_4, int[] A_5, int[] A_6, int[] A_7, int[] A_8, int[] A_9, int[] A_10)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int num2 = A_2;
				int num3 = 47;
				for (;;)
				{
					int num4;
					int num5;
					int num6;
					int num9;
					int num8;
					int num10;
					int num12;
					int num13;
					int num17;
					switch (num3)
					{
					case 0:
						goto IL_08C6;
					case 1:
						return -3;
					case 2:
					{
						if (num4 <= num5 + num6)
						{
							num3 = 69;
							continue;
						}
						int num7;
						num7++;
						num5 += num6;
						num8 = num9 - num5;
						num3 = 23;
						continue;
					}
					case 3:
						goto IL_090C;
					case 4:
						if (this.\u1713[num10] == 0)
						{
							num3 = 31;
							continue;
						}
						goto IL_090C;
					case 5:
						goto IL_082C;
					case 6:
						num4++;
						num3 = 22;
						continue;
					case 7:
						if ((num10 = A_0[A_1 + num]) != 0)
						{
							num3 = 93;
							continue;
						}
						goto IL_0687;
					case 8:
					{
						if (num10 >= num8)
						{
							num3 = 41;
							continue;
						}
						int num11;
						Array.Copy(this.\u1715, 0, A_8, (num11 + num10) * 3, 3);
						num10 += num12;
						num3 = 14;
						continue;
					}
					case 9:
						num2--;
						num3 = 84;
						continue;
					case 10:
						goto IL_02CB;
					case 11:
						goto IL_074F;
					case 12:
						num6 = num2;
						num3 = 11;
						continue;
					case 13:
						num13 = num8;
						goto IL_0B16;
					case 14:
						goto IL_02FA;
					case 15:
						if (num >= A_2)
						{
							num3 = 81;
							continue;
						}
						num3 = 60;
						continue;
					case 16:
						goto IL_078C;
					case 17:
					{
						int num14;
						if ((num12 = 1 << ((num10 = num4 - num5) & 31)) > num14 + 1)
						{
							num3 = 43;
							continue;
						}
						goto IL_0428;
					}
					case 18:
						if (num9 == 1)
						{
							num3 = 74;
							continue;
						}
						return -5;
					case 19:
						goto IL_0A8E;
					case 20:
						goto IL_04DD;
					case 21:
					{
						int num15;
						if ((num12 <<= 1) > this.\u1713[++num15])
						{
							num3 = 42;
							continue;
						}
						goto IL_0428;
					}
					case 22:
						goto IL_021C;
					case 23:
						if (num8 <= num6)
						{
							num3 = 76;
							continue;
						}
						num3 = 39;
						continue;
					case 24:
					{
						num2 ^= num10;
						int num16 = (1 << num5) - 1;
						num3 = 44;
						continue;
					}
					case 25:
						if (num6 > num2)
						{
							num3 = 12;
							continue;
						}
						goto IL_074F;
					case 26:
						this.\u1715[0] = (int)((A_10[num] < 256) ? 0 : 96);
						this.\u1715[2] = A_10[num++];
						num3 = 19;
						continue;
					case 27:
					{
						int num7;
						if (num7 != 0)
						{
							num3 = 92;
							continue;
						}
						int num11;
						A_6[0] = num11;
						num3 = 37;
						continue;
					}
					case 28:
						goto IL_0973;
					case 29:
						if (num6 < num10)
						{
							num3 = 40;
							continue;
						}
						goto IL_04C8;
					case 30:
					{
						if (A_9[0] + num8 > 1440)
						{
							num3 = 50;
							continue;
						}
						int num7;
						int num11 = (this.\u1716[num7] = A_9[0]);
						A_9[0] += num8;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0A8E;
						default:
							if (false)
							{
							}
							num3 = 27;
							continue;
						}
						break;
					}
					case 31:
						num10++;
						num3 = 80;
						continue;
					case 32:
						goto IL_0375;
					case 33:
						goto IL_0241;
					case 34:
						num3 = 18;
						continue;
					case 35:
					{
						int num14;
						if (num14-- == 0)
						{
							num3 = 6;
							continue;
						}
						goto IL_082C;
					}
					case 36:
						if (num2 == 0)
						{
							num3 = 85;
							continue;
						}
						num3 = 62;
						continue;
					case 37:
						goto IL_082C;
					case 38:
						goto IL_04DD;
					case 39:
						num13 = num6;
						goto IL_0B16;
					case 40:
						num6 = num10;
						num3 = 72;
						continue;
					case 41:
						num10 = 1 << num4 - 1;
						num3 = 28;
						continue;
					case 42:
					{
						int num15;
						num12 -= this.\u1713[num15];
						num3 = 55;
						continue;
					}
					case 43:
					{
						int num14;
						num12 -= num14 + 1;
						int num15 = num4;
						num3 = 49;
						continue;
					}
					case 44:
						goto IL_02CB;
					case 45:
						if ((num2 & num10) == 0)
						{
							num3 = 24;
							continue;
						}
						num2 ^= num10;
						num10 = sprᦍ.ᜀ(num10, 1);
						num3 = 61;
						continue;
					case 46:
						num3 = 0;
						continue;
					case 47:
						goto IL_0B7B;
					case 48:
					{
						A_2 = this.\u1718[num9];
						num2 = (this.\u1718[0] = 0);
						num = 0;
						int num7 = -1;
						num5 = -num6;
						this.\u1716[0] = 0;
						int num11 = 0;
						num8 = 0;
						num3 = 83;
						continue;
					}
					case 49:
						if (num10 < num8)
						{
							num3 = 46;
							continue;
						}
						goto IL_0428;
					case 50:
						goto IL_0457;
					case 51:
						goto IL_0428;
					case 52:
						goto IL_0375;
					case 53:
						goto IL_07E9;
					case 54:
						return -3;
					case 55:
						goto IL_08C6;
					case 56:
						if (num10 >= num2)
						{
							num3 = 87;
							continue;
						}
						num3 = 65;
						continue;
					case 57:
						if (num2 == 0)
						{
							num3 = 63;
							continue;
						}
						goto IL_0B7B;
					case 58:
					{
						if (num4 > num9)
						{
							num3 = 66;
							continue;
						}
						int num14 = this.\u1713[num4];
						num3 = 38;
						continue;
					}
					case 59:
					{
						int num7;
						int num16;
						if ((num2 & num16) == this.\u1718[num7])
						{
							num3 = 20;
							continue;
						}
						num7--;
						num5 -= num6;
						num16 = (1 << num5) - 1;
						num3 = 10;
						continue;
					}
					case 60:
						if (A_10[num] < A_3)
						{
							num3 = 91;
							continue;
						}
						this.\u1715[0] = (int)((sbyte)(A_5[A_10[num] - A_3] + 16 + 64));
						this.\u1715[2] = A_4[A_10[num++] - A_3];
						num3 = 53;
						continue;
					case 61:
						goto IL_0973;
					case 62:
						if (this.\u1713[num2] == 0)
						{
							num3 = 9;
							continue;
						}
						goto IL_0A93;
					case 63:
						num3 = 75;
						continue;
					case 64:
						goto IL_0404;
					case 65:
						if ((num17 -= this.\u1713[num10]) < 0)
						{
							num3 = 1;
							continue;
						}
						num10++;
						num17 <<= 1;
						num3 = 79;
						continue;
					case 66:
						num3 = 71;
						continue;
					case 67:
						goto IL_0881;
					case 68:
						if (num10 > 15)
						{
							num3 = 3;
							continue;
						}
						num3 = 4;
						continue;
					case 69:
						this.\u1715[1] = (int)((sbyte)(num4 - num5));
						num3 = 15;
						continue;
					case 70:
						num2 = 0;
						num = 0;
						num3 = 16;
						continue;
					case 71:
						if (num17 != 0)
						{
							num3 = 34;
							continue;
						}
						return 0;
					case 72:
						goto IL_04C8;
					case 73:
					{
						if (--num2 == 0)
						{
							num3 = 70;
							continue;
						}
						int num15;
						num10 = (this.\u1718[num15] = num10 + this.\u1713[num]);
						num15++;
						num++;
						num3 = 52;
						continue;
					}
					case 74:
						return 0;
					case 75:
						if (this.\u1713[0] == A_2)
						{
							num3 = 67;
							continue;
						}
						num6 = A_7[0];
						num10 = 1;
						num3 = 33;
						continue;
					case 76:
						num3 = 13;
						continue;
					case 77:
					{
						if ((num17 -= this.\u1713[num2]) < 0)
						{
							num3 = 54;
							continue;
						}
						this.\u1713[num2] += num17;
						num10 = (this.\u1718[1] = 0);
						num = 1;
						int num15 = 2;
						num3 = 32;
						continue;
					}
					case 78:
						goto IL_02FA;
					case 79:
						goto IL_0950;
					case 80:
						goto IL_0241;
					case 81:
						this.\u1715[0] = 192;
						num3 = 86;
						continue;
					case 82:
						if (++num10 >= num8)
						{
							num3 = 51;
							continue;
						}
						num3 = 21;
						continue;
					case 83:
						goto IL_021C;
					case 84:
						goto IL_0404;
					case 85:
						goto IL_0A93;
					case 86:
						goto IL_07E9;
					case 87:
						num3 = 77;
						continue;
					case 88:
						goto IL_0950;
					case 89:
						if (++num2 >= A_2)
						{
							num3 = 48;
							continue;
						}
						goto IL_078C;
					case 90:
						goto IL_0687;
					case 91:
						num3 = 26;
						continue;
					case 92:
					{
						int num7;
						this.\u1718[num7] = num2;
						this.\u1715[0] = (int)((sbyte)num10);
						this.\u1715[1] = (int)((sbyte)num6);
						num10 = sprᦍ.ᜀ(num2, num5 - num6);
						int num11;
						this.\u1715[2] = num11 - this.\u1716[num7 - 1] - num10;
						Array.Copy(this.\u1715, 0, A_8, (this.\u1716[num7 - 1] + num10) * 3, 3);
						num3 = 5;
						continue;
					}
					case 93:
						A_10[this.\u1718[num10]++] = num2;
						num3 = 90;
						continue;
					}
					break;
					IL_021C:
					num3 = 58;
					continue;
					IL_0241:
					num3 = 68;
					continue;
					IL_02CB:
					num3 = 59;
					continue;
					IL_02FA:
					num3 = 8;
					continue;
					IL_0375:
					num3 = 73;
					continue;
					IL_0404:
					num3 = 36;
					continue;
					IL_0428:
					num8 = 1 << num10;
					num3 = 30;
					continue;
					IL_04C8:
					num2 = 15;
					num3 = 64;
					continue;
					IL_04DD:
					num3 = 35;
					continue;
					IL_0687:
					num++;
					num3 = 89;
					continue;
					IL_074F:
					A_7[0] = num6;
					num17 = 1 << num10;
					num3 = 88;
					continue;
					IL_078C:
					num3 = 7;
					continue;
					IL_07E9:
					num12 = 1 << num4 - num5;
					num10 = sprᦍ.ᜀ(num2, num5);
					num3 = 78;
					continue;
					IL_0A8E:
					goto IL_07E9;
					IL_082C:
					num3 = 2;
					continue;
					IL_08C6:
					num3 = 82;
					continue;
					IL_090C:
					num4 = num10;
					num3 = 29;
					continue;
					IL_0950:
					num3 = 56;
					continue;
					IL_0973:
					num3 = 45;
					continue;
					IL_0A93:
					num9 = num2;
					num3 = 25;
					continue;
					IL_0B16:
					num8 = num13;
					num3 = 17;
					continue;
					IL_0B7B:
					this.\u1713[A_0[A_1 + num]]++;
					num++;
					num2--;
					num3 = 57;
				}
			}
			return 0;
			IL_0457:
			if (true)
			{
			}
			return -3;
			IL_0881:
			A_6[0] = -1;
			A_7[0] = 0;
			return 0;
		}
	}

	// Token: 0x06002C87 RID: 11399 RVA: 0x00224CD4 File Offset: 0x00223CD4
	internal int ᜀ(int[] A_0, int[] A_1, int[] A_2, int[] A_3, spr\u24B8 A_4)
	{
		int num = 14;
		int num2;
		for (;;)
		{
			this.ᜀ(19);
			this.\u1714[0] = 0;
			num2 = this.ᜀ(A_0, 0, 19, 19, null, null, A_2, A_1, A_3, this.\u1714, this.\u1717);
			int num3 = 5;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					A_4.ᜈ = PdfNamedAction.b("\ue38b\uf88d\uf58f\ue091\ue793\ue395流\ue999ﾛ\uec9d즟삡솣슥袧캩햫삭톯\udfb1\uddb3햵颷\ud8b9햻쪽\ue0bf껁ꇃ\ua8c5꿇뻉\ua4cb뷍\uf0cfꛑꛓ돕뷗", num);
					num3 = 2;
					continue;
				case 1:
					if (true)
					{
					}
					num3 = 3;
					continue;
				case 2:
					return num2;
				case 3:
					if (A_1[0] == 0)
					{
						num3 = 7;
						continue;
					}
					return num2;
				case 4:
					goto IL_00C4;
				case 5:
					if (num2 == -3)
					{
						num3 = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C4;
					default:
						if (false)
						{
						}
						num3 = 4;
						continue;
					}
					break;
				case 6:
					return num2;
				case 7:
					goto IL_00F8;
				}
				break;
				IL_00C4:
				if (num2 != -5)
				{
					num3 = 1;
					continue;
				}
				IL_00F8:
				A_4.ᜈ = PdfNamedAction.b("\ue58b\ue08d\uf38f\ufd91煉\ue695\uf497ﾙ\ue89bﮝ肟욡\udda3좥즧잩얫춭邯킱\uddb3습颷횹\ud9bb킽ꞿ뛁곃뗅\ue8c7뻉뻋ꯍ뗏", num);
				num2 = -3;
				num3 = 6;
			}
		}
		return num2;
	}

	// Token: 0x06002C88 RID: 11400 RVA: 0x00224E0C File Offset: 0x00223E0C
	internal int ᜀ(int A_0, int A_1, int[] A_2, int[] A_3, int[] A_4, int[] A_5, int[] A_6, int[] A_7, spr\u24B8 A_8)
	{
		int num = 17;
		int num2;
		for (;;)
		{
			this.ᜀ(288);
			this.\u1714[0] = 0;
			num2 = this.ᜀ(A_2, 0, A_0, 257, spr\u2212.ᜏ, spr\u2212.ᜐ, A_5, A_3, A_7, this.\u1714, this.\u1717);
			int num3 = 18;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_015E;
				case 1:
					A_8.ᜈ = PdfNamedAction.b("\ue68eﾐ\uf092杖殺\ue998\uf79a\uf89c\ueb9e쒠莢솤캦\udaa8\udfaa첬솮튰횲閴쎶쮸\udeba\ud8bc", num);
					num2 = -3;
					num3 = 19;
					continue;
				case 2:
					if (A_0 > 257)
					{
						num3 = 24;
						continue;
					}
					return 0;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_011B;
					default:
						if (false)
						{
						}
						num3 = 2;
						continue;
					}
					break;
				case 4:
					goto IL_022E;
				case 5:
					goto IL_0209;
				case 6:
					goto IL_02A9;
				case 7:
					if (num2 != -4)
					{
						num3 = 10;
						continue;
					}
					return num2;
				case 8:
					if (num2 == 0)
					{
						num3 = 23;
						continue;
					}
					goto IL_02FB;
				case 9:
					if (A_3[0] == 0)
					{
						num3 = 0;
						continue;
					}
					this.ᜀ(288);
					num2 = this.ᜀ(A_2, A_0, A_1, 0, spr\u2212.ᜑ, spr\u2212.\u1712, A_6, A_4, A_7, this.\u1714, this.\u1717);
					num3 = 8;
					continue;
				case 10:
					A_8.ᜈ = PdfNamedAction.b("\uea8eﲐ\ue392\ue194\uee96릘ﾚ\uf49c\uec9e햠슢쮤쒦첨讪\ud9ac\uddae풰횲閴삶킸쾺햼龾귀ꛂꯄꃆ뷈ꏊ뻌", num);
					num2 = -3;
					num3 = 4;
					continue;
				case 11:
					num3 = 9;
					continue;
				case 12:
					A_8.ᜈ = PdfNamedAction.b("\ue08e\ue790\uf692\ue794\ue496\uec98連\uee9cﲞ펠쪢잤슦춨讪솬욮얰횲잴횶햸钺톼\udabe꿀꓂뇄꿆\ue9c8뿊뿌\uaace듐", num);
					num3 = 5;
					continue;
				case 13:
					if (num2 == -5)
					{
						num3 = 1;
						continue;
					}
					num3 = 7;
					continue;
				case 14:
					A_8.ᜈ = PdfNamedAction.b("\ue08e\ue790\uf692\ue794\ue496\uec98連\uee9cﲞ펠쪢잤슦춨讪즬욮슰잲풴\ud9b6\udab8\udeba鶼쮾돀ꛂꃄ", num);
					num3 = 16;
					continue;
				case 15:
					A_8.ᜈ = PdfNamedAction.b("\ue68eﾐ\uf092杖殺\ue998\uf79a\uf89c\ueb9e쒠莢즤캦\udda8캪\udfac캮\uddb0鲲\ud9b4튶ힸ\udcba즼ힾ\ue1c0럂럄ꋆ곈", num);
					num2 = -3;
					if (true)
					{
					}
					num3 = 6;
					continue;
				case 16:
					return num2;
				case 17:
					if (num2 == -3)
					{
						num3 = 12;
						continue;
					}
					goto IL_011B;
				case 18:
					if (num2 == 0)
					{
						num3 = 11;
						continue;
					}
					goto IL_015E;
				case 19:
					goto IL_0256;
				case 20:
					if (num2 != -4)
					{
						num3 = 15;
						continue;
					}
					return num2;
				case 21:
					if (num2 == -3)
					{
						num3 = 14;
						continue;
					}
					num3 = 13;
					continue;
				case 22:
					if (A_4[0] == 0)
					{
						num3 = 3;
						continue;
					}
					return 0;
				case 23:
					num3 = 22;
					continue;
				case 24:
					goto IL_02FB;
				}
				break;
				IL_011B:
				num3 = 20;
				continue;
				IL_015E:
				num3 = 17;
				continue;
				IL_02FB:
				num3 = 21;
			}
		}
		return num2;
		IL_0209:
		return num2;
		IL_022E:
		IL_0256:
		return num2;
		IL_02A9:
		return num2;
	}

	// Token: 0x06002C89 RID: 11401 RVA: 0x00225138 File Offset: 0x00224138
	internal static int ᜀ(int[] A_0, int[] A_1, int[][] A_2, int[][] A_3, spr\u24B8 A_4)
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
		A_0[0] = 9;
		A_1[0] = 5;
		A_2[0] = spr\u2212.ᜍ;
		A_3[0] = spr\u2212.ᜎ;
		return 0;
	}

	// Token: 0x06002C8A RID: 11402 RVA: 0x00225190 File Offset: 0x00224190
	private void ᜀ(int A_0)
	{
		int num = 6;
		for (;;)
		{
			int num2;
			int num3;
			switch (num)
			{
			case 0:
				this.\u1714 = new int[1];
				this.\u1717 = new int[A_0];
				this.\u1713 = new int[16];
				this.\u1715 = new int[3];
				this.\u1716 = new int[15];
				this.\u1718 = new int[16];
				num = 16;
				continue;
			case 1:
				goto IL_020E;
			case 2:
				if (num2 >= A_0)
				{
					num = 5;
					continue;
				}
				this.\u1717[num2] = 0;
				num2++;
				if (true)
				{
				}
				num = 4;
				continue;
			case 3:
				goto IL_013E;
			case 4:
				goto IL_01EC;
			case 5:
				num3 = 0;
				num = 17;
				continue;
			case 7:
			{
				int num4;
				if (num4 >= 3)
				{
					num = 13;
					continue;
				}
				this.\u1715[num4] = 0;
				num4++;
				num = 3;
				continue;
			}
			case 8:
			{
				int num4 = 0;
				num = 12;
				continue;
			}
			case 9:
				goto IL_0097;
			case 10:
				goto IL_008C;
			case 11:
				goto IL_01EC;
			case 12:
				goto IL_013E;
			case 13:
				goto IL_0158;
			case 14:
				if (this.\u1717.Length < A_0)
				{
					num = 15;
					continue;
				}
				goto IL_020E;
			case 15:
				this.\u1717 = new int[A_0];
				num = 1;
				continue;
			case 16:
				goto IL_00F1;
			case 17:
				goto IL_008C;
			}
			if (this.\u1714 != null)
			{
				goto IL_00F1;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0097;
			default:
				if (false)
				{
				}
				num = 0;
				continue;
			}
			IL_008C:
			num = 9;
			continue;
			IL_0097:
			if (num3 >= 16)
			{
				num = 8;
				continue;
			}
			this.\u1713[num3] = 0;
			num3++;
			num = 10;
			continue;
			IL_00F1:
			num = 14;
			continue;
			IL_013E:
			num = 7;
			continue;
			IL_01EC:
			num = 2;
			continue;
			IL_020E:
			num2 = 0;
			num = 11;
		}
		IL_0158:
		Array.Copy(this.\u1713, 0, this.\u1716, 0, 15);
		Array.Copy(this.\u1713, 0, this.\u1718, 0, 16);
	}

	// Token: 0x06002C8C RID: 11404 RVA: 0x002253F8 File Offset: 0x002243F8
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u2212()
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
		spr\u2212.ᜍ = new int[]
		{
			96, 7, 256, 0, 8, 80, 0, 8, 16, 84,
			8, 115, 82, 7, 31, 0, 8, 112, 0, 8,
			48, 0, 9, 192, 80, 7, 10, 0, 8, 96,
			0, 8, 32, 0, 9, 160, 0, 8, 0, 0,
			8, 128, 0, 8, 64, 0, 9, 224, 80, 7,
			6, 0, 8, 88, 0, 8, 24, 0, 9, 144,
			83, 7, 59, 0, 8, 120, 0, 8, 56, 0,
			9, 208, 81, 7, 17, 0, 8, 104, 0, 8,
			40, 0, 9, 176, 0, 8, 8, 0, 8, 136,
			0, 8, 72, 0, 9, 240, 80, 7, 4, 0,
			8, 84, 0, 8, 20, 85, 8, 227, 83, 7,
			43, 0, 8, 116, 0, 8, 52, 0, 9, 200,
			81, 7, 13, 0, 8, 100, 0, 8, 36, 0,
			9, 168, 0, 8, 4, 0, 8, 132, 0, 8,
			68, 0, 9, 232, 80, 7, 8, 0, 8, 92,
			0, 8, 28, 0, 9, 152, 84, 7, 83, 0,
			8, 124, 0, 8, 60, 0, 9, 216, 82, 7,
			23, 0, 8, 108, 0, 8, 44, 0, 9, 184,
			0, 8, 12, 0, 8, 140, 0, 8, 76, 0,
			9, 248, 80, 7, 3, 0, 8, 82, 0, 8,
			18, 85, 8, 163, 83, 7, 35, 0, 8, 114,
			0, 8, 50, 0, 9, 196, 81, 7, 11, 0,
			8, 98, 0, 8, 34, 0, 9, 164, 0, 8,
			2, 0, 8, 130, 0, 8, 66, 0, 9, 228,
			80, 7, 7, 0, 8, 90, 0, 8, 26, 0,
			9, 148, 84, 7, 67, 0, 8, 122, 0, 8,
			58, 0, 9, 212, 82, 7, 19, 0, 8, 106,
			0, 8, 42, 0, 9, 180, 0, 8, 10, 0,
			8, 138, 0, 8, 74, 0, 9, 244, 80, 7,
			5, 0, 8, 86, 0, 8, 22, 192, 8, 0,
			83, 7, 51, 0, 8, 118, 0, 8, 54, 0,
			9, 204, 81, 7, 15, 0, 8, 102, 0, 8,
			38, 0, 9, 172, 0, 8, 6, 0, 8, 134,
			0, 8, 70, 0, 9, 236, 80, 7, 9, 0,
			8, 94, 0, 8, 30, 0, 9, 156, 84, 7,
			99, 0, 8, 126, 0, 8, 62, 0, 9, 220,
			82, 7, 27, 0, 8, 110, 0, 8, 46, 0,
			9, 188, 0, 8, 14, 0, 8, 142, 0, 8,
			78, 0, 9, 252, 96, 7, 256, 0, 8, 81,
			0, 8, 17, 85, 8, 131, 82, 7, 31, 0,
			8, 113, 0, 8, 49, 0, 9, 194, 80, 7,
			10, 0, 8, 97, 0, 8, 33, 0, 9, 162,
			0, 8, 1, 0, 8, 129, 0, 8, 65, 0,
			9, 226, 80, 7, 6, 0, 8, 89, 0, 8,
			25, 0, 9, 146, 83, 7, 59, 0, 8, 121,
			0, 8, 57, 0, 9, 210, 81, 7, 17, 0,
			8, 105, 0, 8, 41, 0, 9, 178, 0, 8,
			9, 0, 8, 137, 0, 8, 73, 0, 9, 242,
			80, 7, 4, 0, 8, 85, 0, 8, 21, 80,
			8, 258, 83, 7, 43, 0, 8, 117, 0, 8,
			53, 0, 9, 202, 81, 7, 13, 0, 8, 101,
			0, 8, 37, 0, 9, 170, 0, 8, 5, 0,
			8, 133, 0, 8, 69, 0, 9, 234, 80, 7,
			8, 0, 8, 93, 0, 8, 29, 0, 9, 154,
			84, 7, 83, 0, 8, 125, 0, 8, 61, 0,
			9, 218, 82, 7, 23, 0, 8, 109, 0, 8,
			45, 0, 9, 186, 0, 8, 13, 0, 8, 141,
			0, 8, 77, 0, 9, 250, 80, 7, 3, 0,
			8, 83, 0, 8, 19, 85, 8, 195, 83, 7,
			35, 0, 8, 115, 0, 8, 51, 0, 9, 198,
			81, 7, 11, 0, 8, 99, 0, 8, 35, 0,
			9, 166, 0, 8, 3, 0, 8, 131, 0, 8,
			67, 0, 9, 230, 80, 7, 7, 0, 8, 91,
			0, 8, 27, 0, 9, 150, 84, 7, 67, 0,
			8, 123, 0, 8, 59, 0, 9, 214, 82, 7,
			19, 0, 8, 107, 0, 8, 43, 0, 9, 182,
			0, 8, 11, 0, 8, 139, 0, 8, 75, 0,
			9, 246, 80, 7, 5, 0, 8, 87, 0, 8,
			23, 192, 8, 0, 83, 7, 51, 0, 8, 119,
			0, 8, 55, 0, 9, 206, 81, 7, 15, 0,
			8, 103, 0, 8, 39, 0, 9, 174, 0, 8,
			7, 0, 8, 135, 0, 8, 71, 0, 9, 238,
			80, 7, 9, 0, 8, 95, 0, 8, 31, 0,
			9, 158, 84, 7, 99, 0, 8, 127, 0, 8,
			63, 0, 9, 222, 82, 7, 27, 0, 8, 111,
			0, 8, 47, 0, 9, 190, 0, 8, 15, 0,
			8, 143, 0, 8, 79, 0, 9, 254, 96, 7,
			256, 0, 8, 80, 0, 8, 16, 84, 8, 115,
			82, 7, 31, 0, 8, 112, 0, 8, 48, 0,
			9, 193, 80, 7, 10, 0, 8, 96, 0, 8,
			32, 0, 9, 161, 0, 8, 0, 0, 8, 128,
			0, 8, 64, 0, 9, 225, 80, 7, 6, 0,
			8, 88, 0, 8, 24, 0, 9, 145, 83, 7,
			59, 0, 8, 120, 0, 8, 56, 0, 9, 209,
			81, 7, 17, 0, 8, 104, 0, 8, 40, 0,
			9, 177, 0, 8, 8, 0, 8, 136, 0, 8,
			72, 0, 9, 241, 80, 7, 4, 0, 8, 84,
			0, 8, 20, 85, 8, 227, 83, 7, 43, 0,
			8, 116, 0, 8, 52, 0, 9, 201, 81, 7,
			13, 0, 8, 100, 0, 8, 36, 0, 9, 169,
			0, 8, 4, 0, 8, 132, 0, 8, 68, 0,
			9, 233, 80, 7, 8, 0, 8, 92, 0, 8,
			28, 0, 9, 153, 84, 7, 83, 0, 8, 124,
			0, 8, 60, 0, 9, 217, 82, 7, 23, 0,
			8, 108, 0, 8, 44, 0, 9, 185, 0, 8,
			12, 0, 8, 140, 0, 8, 76, 0, 9, 249,
			80, 7, 3, 0, 8, 82, 0, 8, 18, 85,
			8, 163, 83, 7, 35, 0, 8, 114, 0, 8,
			50, 0, 9, 197, 81, 7, 11, 0, 8, 98,
			0, 8, 34, 0, 9, 165, 0, 8, 2, 0,
			8, 130, 0, 8, 66, 0, 9, 229, 80, 7,
			7, 0, 8, 90, 0, 8, 26, 0, 9, 149,
			84, 7, 67, 0, 8, 122, 0, 8, 58, 0,
			9, 213, 82, 7, 19, 0, 8, 106, 0, 8,
			42, 0, 9, 181, 0, 8, 10, 0, 8, 138,
			0, 8, 74, 0, 9, 245, 80, 7, 5, 0,
			8, 86, 0, 8, 22, 192, 8, 0, 83, 7,
			51, 0, 8, 118, 0, 8, 54, 0, 9, 205,
			81, 7, 15, 0, 8, 102, 0, 8, 38, 0,
			9, 173, 0, 8, 6, 0, 8, 134, 0, 8,
			70, 0, 9, 237, 80, 7, 9, 0, 8, 94,
			0, 8, 30, 0, 9, 157, 84, 7, 99, 0,
			8, 126, 0, 8, 62, 0, 9, 221, 82, 7,
			27, 0, 8, 110, 0, 8, 46, 0, 9, 189,
			0, 8, 14, 0, 8, 142, 0, 8, 78, 0,
			9, 253, 96, 7, 256, 0, 8, 81, 0, 8,
			17, 85, 8, 131, 82, 7, 31, 0, 8, 113,
			0, 8, 49, 0, 9, 195, 80, 7, 10, 0,
			8, 97, 0, 8, 33, 0, 9, 163, 0, 8,
			1, 0, 8, 129, 0, 8, 65, 0, 9, 227,
			80, 7, 6, 0, 8, 89, 0, 8, 25, 0,
			9, 147, 83, 7, 59, 0, 8, 121, 0, 8,
			57, 0, 9, 211, 81, 7, 17, 0, 8, 105,
			0, 8, 41, 0, 9, 179, 0, 8, 9, 0,
			8, 137, 0, 8, 73, 0, 9, 243, 80, 7,
			4, 0, 8, 85, 0, 8, 21, 80, 8, 258,
			83, 7, 43, 0, 8, 117, 0, 8, 53, 0,
			9, 203, 81, 7, 13, 0, 8, 101, 0, 8,
			37, 0, 9, 171, 0, 8, 5, 0, 8, 133,
			0, 8, 69, 0, 9, 235, 80, 7, 8, 0,
			8, 93, 0, 8, 29, 0, 9, 155, 84, 7,
			83, 0, 8, 125, 0, 8, 61, 0, 9, 219,
			82, 7, 23, 0, 8, 109, 0, 8, 45, 0,
			9, 187, 0, 8, 13, 0, 8, 141, 0, 8,
			77, 0, 9, 251, 80, 7, 3, 0, 8, 83,
			0, 8, 19, 85, 8, 195, 83, 7, 35, 0,
			8, 115, 0, 8, 51, 0, 9, 199, 81, 7,
			11, 0, 8, 99, 0, 8, 35, 0, 9, 167,
			0, 8, 3, 0, 8, 131, 0, 8, 67, 0,
			9, 231, 80, 7, 7, 0, 8, 91, 0, 8,
			27, 0, 9, 151, 84, 7, 67, 0, 8, 123,
			0, 8, 59, 0, 9, 215, 82, 7, 19, 0,
			8, 107, 0, 8, 43, 0, 9, 183, 0, 8,
			11, 0, 8, 139, 0, 8, 75, 0, 9, 247,
			80, 7, 5, 0, 8, 87, 0, 8, 23, 192,
			8, 0, 83, 7, 51, 0, 8, 119, 0, 8,
			55, 0, 9, 207, 81, 7, 15, 0, 8, 103,
			0, 8, 39, 0, 9, 175, 0, 8, 7, 0,
			8, 135, 0, 8, 71, 0, 9, 239, 80, 7,
			9, 0, 8, 95, 0, 8, 31, 0, 9, 159,
			84, 7, 99, 0, 8, 127, 0, 8, 63, 0,
			9, 223, 82, 7, 27, 0, 8, 111, 0, 8,
			47, 0, 9, 191, 0, 8, 15, 0, 8, 143,
			0, 8, 79, 0, 9, 255
		};
		spr\u2212.ᜎ = new int[]
		{
			80, 5, 1, 87, 5, 257, 83, 5, 17, 91,
			5, 4097, 81, 5, 5, 89, 5, 1025, 85, 5,
			65, 93, 5, 16385, 80, 5, 3, 88, 5, 513,
			84, 5, 33, 92, 5, 8193, 82, 5, 9, 90,
			5, 2049, 86, 5, 129, 192, 5, 24577, 80, 5,
			2, 87, 5, 385, 83, 5, 25, 91, 5, 6145,
			81, 5, 7, 89, 5, 1537, 85, 5, 97, 93,
			5, 24577, 80, 5, 4, 88, 5, 769, 84, 5,
			49, 92, 5, 12289, 82, 5, 13, 90, 5, 3073,
			86, 5, 193, 192, 5, 24577
		};
		spr\u2212.ᜏ = new int[]
		{
			3, 4, 5, 6, 7, 8, 9, 10, 11, 13,
			15, 17, 19, 23, 27, 31, 35, 43, 51, 59,
			67, 83, 99, 115, 131, 163, 195, 227, 258, 0,
			0
		};
		spr\u2212.ᜐ = new int[]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 1, 1,
			1, 1, 2, 2, 2, 2, 3, 3, 3, 3,
			4, 4, 4, 4, 5, 5, 5, 5, 0, 112,
			112
		};
		spr\u2212.ᜑ = new int[]
		{
			1, 2, 3, 4, 5, 7, 9, 13, 17, 25,
			33, 49, 65, 97, 129, 193, 257, 385, 513, 769,
			1025, 1537, 2049, 3073, 4097, 6145, 8193, 12289, 16385, 24577
		};
		spr\u2212.\u1712 = new int[]
		{
			0, 0, 0, 0, 1, 1, 2, 2, 3, 3,
			4, 4, 5, 5, 6, 6, 7, 7, 8, 8,
			9, 9, 10, 10, 11, 11, 12, 12, 13, 13
		};
	}

	// Token: 0x04002322 RID: 8994
	private const int ᜀ = 1440;

	// Token: 0x04002323 RID: 8995
	private const int ᜁ = 0;

	// Token: 0x04002324 RID: 8996
	private const int ᜂ = 1;

	// Token: 0x04002325 RID: 8997
	private const int ᜃ = 2;

	// Token: 0x04002326 RID: 8998
	private const int ᜄ = -1;

	// Token: 0x04002327 RID: 8999
	private const int ᜅ = -2;

	// Token: 0x04002328 RID: 9000
	private const int ᜆ = -3;

	// Token: 0x04002329 RID: 9001
	private const int ᜇ = -4;

	// Token: 0x0400232A RID: 9002
	private const int ᜈ = -5;

	// Token: 0x0400232B RID: 9003
	private const int ᜉ = -6;

	// Token: 0x0400232C RID: 9004
	internal const int ᜊ = 9;

	// Token: 0x0400232D RID: 9005
	internal const int ᜋ = 5;

	// Token: 0x0400232E RID: 9006
	internal const int ᜌ = 15;

	// Token: 0x0400232F RID: 9007
	internal static readonly int[] ᜍ;

	// Token: 0x04002330 RID: 9008
	internal static readonly int[] ᜎ;

	// Token: 0x04002331 RID: 9009
	internal static readonly int[] ᜏ;

	// Token: 0x04002332 RID: 9010
	internal static readonly int[] ᜐ;

	// Token: 0x04002333 RID: 9011
	internal static readonly int[] ᜑ;

	// Token: 0x04002334 RID: 9012
	internal static readonly int[] \u1712;

	// Token: 0x04002335 RID: 9013
	internal int[] \u1713;

	// Token: 0x04002336 RID: 9014
	internal int[] \u1714;

	// Token: 0x04002337 RID: 9015
	internal int[] \u1715;

	// Token: 0x04002338 RID: 9016
	internal int[] \u1716;

	// Token: 0x04002339 RID: 9017
	internal int[] \u1717;

	// Token: 0x0400233A RID: 9018
	internal int[] \u1718;
}
