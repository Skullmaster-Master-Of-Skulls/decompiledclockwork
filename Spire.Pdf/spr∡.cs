using System;
using Spire.Pdf.Actions;

// Token: 0x0200050F RID: 1295
internal sealed class spr\u2221
{
	// Token: 0x06002317 RID: 8983 RVA: 0x001B2440 File Offset: 0x001B1440
	internal static int ᜀ(int[] A_0, int A_1, int A_2, int A_3, int[] A_4, int[] A_5, int[] A_6, int[] A_7, int[] A_8, int[] A_9, int[] A_10)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int[] array = new int[16];
				int[] array2 = new int[3];
				int[] array3 = new int[15];
				int[] array4 = new int[16];
				int num = 0;
				int num2 = A_2;
				int num3 = 57;
				for (;;)
				{
					int num4;
					int num5;
					int num6;
					int num8;
					int num9;
					int num11;
					int num13;
					int num15;
					int num17;
					switch (num3)
					{
					case 0:
						goto IL_07C4;
					case 1:
						goto IL_0445;
					case 2:
						goto IL_0891;
					case 3:
						if (num4 < num5)
						{
							num3 = 26;
							continue;
						}
						goto IL_0445;
					case 4:
						if ((num4 = A_0[A_1 + num]) != 0)
						{
							num3 = 31;
							continue;
						}
						goto IL_0674;
					case 5:
						goto IL_0A39;
					case 6:
						if (num6 < num4)
						{
							num3 = 54;
							continue;
						}
						goto IL_04C7;
					case 7:
						goto IL_02DB;
					case 8:
					{
						num2 ^= num4;
						int num7 = (1 << num8) - 1;
						num3 = 7;
						continue;
					}
					case 9:
						num9 = num6;
						goto IL_0ABC;
					case 10:
						if (++num2 >= A_2)
						{
							num3 = 43;
							continue;
						}
						goto IL_076C;
					case 11:
					{
						int num7;
						int num10;
						if ((num2 & num7) == array4[num10])
						{
							num3 = 85;
							continue;
						}
						num10--;
						num8 -= num6;
						num7 = (1 << num8) - 1;
						num3 = 52;
						continue;
					}
					case 12:
						goto IL_07C4;
					case 13:
						goto IL_0230;
					case 14:
						num6 = num2;
						num3 = 70;
						continue;
					case 15:
						num3 = 20;
						continue;
					case 16:
						goto IL_0807;
					case 17:
						if (num >= A_2)
						{
							num3 = 48;
							continue;
						}
						num3 = 28;
						continue;
					case 18:
						goto IL_0857;
					case 19:
						if (num4 > 15)
						{
							num3 = 50;
							continue;
						}
						num3 = 65;
						continue;
					case 20:
					{
						if ((num11 -= array[num2]) < 0)
						{
							num3 = 35;
							continue;
						}
						array[num2] += num11;
						num4 = (array4[1] = 0);
						num = 1;
						int num12 = 2;
						num3 = 86;
						continue;
					}
					case 21:
						num3 = 60;
						continue;
					case 22:
						goto IL_0307;
					case 23:
						num13++;
						num3 = 13;
						continue;
					case 24:
						goto IL_04C7;
					case 25:
						if (num4 >= num2)
						{
							num3 = 15;
							continue;
						}
						num3 = 59;
						continue;
					case 26:
						num3 = 2;
						continue;
					case 27:
					{
						int num14;
						if (num14-- == 0)
						{
							num3 = 23;
							continue;
						}
						goto IL_0807;
					}
					case 28:
						if (A_10[num] < A_3)
						{
							num3 = 37;
							continue;
						}
						array2[0] = (int)((byte)(A_5[A_10[num] - A_3] + 16 + 64));
						array2[2] = A_4[A_10[num++] - A_3];
						num3 = 69;
						continue;
					case 29:
						if (num13 <= num8 + num6)
						{
							num3 = 67;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0B52;
						default:
						{
							if (false)
							{
							}
							int num10;
							num10++;
							num8 += num6;
							num5 = num15 - num8;
							num3 = 62;
							continue;
						}
						}
						break;
					case 30:
						num3 = 39;
						continue;
					case 31:
						A_10[array4[num4]++] = num2;
						num3 = 42;
						continue;
					case 32:
						goto IL_0307;
					case 33:
						goto IL_04DC;
					case 34:
						goto IL_0916;
					case 35:
						return -3;
					case 36:
						if ((num2 & num4) == 0)
						{
							num3 = 8;
							continue;
						}
						num2 ^= num4;
						num4 = spr\u22E9.ᜀ(num4, 1);
						num3 = 90;
						continue;
					case 37:
						num3 = 77;
						continue;
					case 38:
						num2--;
						num3 = 40;
						continue;
					case 39:
						if (num15 == 1)
						{
							num3 = 79;
							continue;
						}
						return -5;
					case 40:
						goto IL_0421;
					case 41:
						goto IL_0891;
					case 42:
						goto IL_0674;
					case 43:
					{
						A_2 = array4[num15];
						num2 = (array4[0] = 0);
						num = 0;
						int num10 = -1;
						num8 = -num6;
						array3[0] = 0;
						int num16 = 0;
						num5 = 0;
						num3 = 45;
						continue;
					}
					case 44:
						goto IL_0939;
					case 45:
						goto IL_0230;
					case 46:
						num4++;
						num3 = 64;
						continue;
					case 47:
						num3 = 49;
						continue;
					case 48:
						array2[0] = 192;
						num3 = 0;
						continue;
					case 49:
						num9 = num5;
						goto IL_0ABC;
					case 50:
						goto IL_08D2;
					case 51:
					{
						int num12;
						num17 -= array[num12];
						num3 = 41;
						continue;
					}
					case 52:
						goto IL_02DB;
					case 53:
						num4 = 1 << num13 - 1;
						num3 = 44;
						continue;
					case 54:
						num6 = num4;
						num3 = 24;
						continue;
					case 55:
						goto IL_0B52;
					case 56:
					{
						int num14;
						num17 -= num14 + 1;
						int num12 = num13;
						num3 = 3;
						continue;
					}
					case 57:
						goto IL_0B21;
					case 58:
					{
						int num10;
						if (num10 != 0)
						{
							num3 = 92;
							continue;
						}
						int num16;
						A_6[0] = num16;
						num3 = 73;
						continue;
					}
					case 59:
						if ((num11 -= array[num4]) < 0)
						{
							num3 = 93;
							continue;
						}
						num4++;
						num11 <<= 1;
						num3 = 74;
						continue;
					case 60:
						if (num11 != 0)
						{
							num3 = 30;
							continue;
						}
						return 0;
					case 61:
						goto IL_076C;
					case 62:
						if (num5 <= num6)
						{
							num3 = 47;
							continue;
						}
						num3 = 9;
						continue;
					case 63:
						goto IL_0379;
					case 64:
						goto IL_0255;
					case 65:
						if (array[num4] == 0)
						{
							num3 = 46;
							continue;
						}
						goto IL_08D2;
					case 66:
						goto IL_0255;
					case 67:
						array2[1] = (int)((byte)(num13 - num8));
						num3 = 17;
						continue;
					case 68:
						if (num6 > num2)
						{
							num3 = 14;
							continue;
						}
						goto IL_0734;
					case 69:
						goto IL_07C4;
					case 70:
						goto IL_0734;
					case 71:
					{
						if (num13 > num15)
						{
							num3 = 21;
							continue;
						}
						int num14 = array[num13];
						num3 = 33;
						continue;
					}
					case 72:
					{
						if (--num2 == 0)
						{
							num3 = 75;
							continue;
						}
						int num12;
						num4 = (array4[num12] = num4 + array[num]);
						num12++;
						num++;
						num3 = 63;
						continue;
					}
					case 73:
						goto IL_0807;
					case 74:
						goto IL_0916;
					case 75:
						num2 = 0;
						num = 0;
						num3 = 61;
						continue;
					case 76:
						if (num2 == 0)
						{
							num3 = 5;
							continue;
						}
						num3 = 91;
						continue;
					case 77:
						array2[0] = (int)((A_10[num] < 256) ? 0 : 96);
						array2[2] = A_10[num++];
						num3 = 12;
						continue;
					case 78:
					{
						int num14;
						if ((num17 = 1 << ((num4 = num13 - num8) & 31)) > num14 + 1)
						{
							num3 = 56;
							continue;
						}
						goto IL_0445;
					}
					case 79:
						return 0;
					case 80:
					{
						if (num4 >= num5)
						{
							num3 = 53;
							continue;
						}
						int num16;
						Buffer.BlockCopy(array2, 0, A_8, (num16 + num4) * 3 * 4, 12);
						num4 += num17;
						num3 = 22;
						continue;
					}
					case 81:
						return -3;
					case 82:
						if (array[0] == A_2)
						{
							num3 = 18;
							continue;
						}
						num6 = A_7[0];
						num4 = 1;
						num3 = 66;
						continue;
					case 83:
						if (++num4 >= num5)
						{
							num3 = 1;
							continue;
						}
						num3 = 84;
						continue;
					case 84:
					{
						int num12;
						if ((num17 <<= 1) > array[++num12])
						{
							num3 = 51;
							continue;
						}
						goto IL_0445;
					}
					case 85:
						goto IL_04DC;
					case 86:
						goto IL_0379;
					case 87:
					{
						if (A_9[0] + num5 > 1440)
						{
							num3 = 81;
							continue;
						}
						int num10;
						int num16 = (array3[num10] = A_9[0]);
						A_9[0] += num5;
						num3 = 58;
						continue;
					}
					case 88:
						goto IL_0421;
					case 89:
						num3 = 82;
						continue;
					case 90:
						goto IL_0939;
					case 91:
						if (array[num2] == 0)
						{
							num3 = 38;
							continue;
						}
						goto IL_0A39;
					case 92:
					{
						int num10;
						array4[num10] = num2;
						array2[0] = (int)((byte)num4);
						array2[1] = (int)((byte)num6);
						num4 = spr\u22E9.ᜀ(num2, num8 - num6);
						int num16;
						array2[2] = num16 - array3[num10 - 1] - num4;
						Buffer.BlockCopy(array2, 0, A_8, (array3[num10 - 1] + num4) * 3 * 4, 12);
						num3 = 16;
						continue;
					}
					case 93:
						return -3;
					}
					break;
					IL_0230:
					num3 = 71;
					continue;
					IL_0255:
					num3 = 19;
					continue;
					IL_02DB:
					num3 = 11;
					continue;
					IL_0307:
					num3 = 80;
					continue;
					IL_0379:
					num3 = 72;
					continue;
					IL_0421:
					num3 = 76;
					continue;
					IL_0445:
					num5 = 1 << num4;
					if (true)
					{
					}
					num3 = 87;
					continue;
					IL_04C7:
					num2 = 15;
					num3 = 88;
					continue;
					IL_04DC:
					num3 = 27;
					continue;
					IL_0674:
					num++;
					num3 = 10;
					continue;
					IL_0734:
					A_7[0] = num6;
					num11 = 1 << num4;
					num3 = 34;
					continue;
					IL_076C:
					num3 = 4;
					continue;
					IL_07C4:
					num17 = 1 << num13 - num8;
					num4 = spr\u22E9.ᜀ(num2, num8);
					num3 = 32;
					continue;
					IL_0807:
					num3 = 29;
					continue;
					IL_0891:
					num3 = 83;
					continue;
					IL_08D2:
					num13 = num4;
					num3 = 6;
					continue;
					IL_0916:
					num3 = 25;
					continue;
					IL_0939:
					num3 = 36;
					continue;
					IL_0A39:
					num15 = num2;
					num3 = 68;
					continue;
					IL_0ABC:
					num5 = num9;
					num3 = 78;
					continue;
					IL_0B21:
					array[A_0[A_1 + num]]++;
					num++;
					num2--;
					num3 = 55;
					continue;
					IL_0B52:
					if (num2 != 0)
					{
						goto IL_0B21;
					}
					num3 = 89;
				}
			}
			return 0;
			IL_0857:
			A_6[0] = -1;
			A_7[0] = 0;
			return 0;
		}
	}

	// Token: 0x06002318 RID: 8984 RVA: 0x001B2FB8 File Offset: 0x001B1FB8
	internal static int ᜀ(int[] A_0, int[] A_1, int[] A_2, int[] A_3, spr\u229C A_4)
	{
		int num = 12;
		int num2;
		for (;;)
		{
			int[] array = new int[1];
			int[] array2 = new int[19];
			num2 = spr\u2221.ᜀ(A_0, 0, 19, 19, null, null, A_2, A_1, A_3, array, array2);
			int num3 = 7;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (num2 != -5)
					{
						num3 = 6;
						continue;
					}
					goto IL_00D8;
				case 1:
					goto IL_00D6;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00CB;
					default:
						goto IL_0111;
					}
					break;
				case 3:
					A_4.\u1719 = PdfNamedAction.b("\ue589懲\ueb8d\ue28f\ue191\ue193\uf495\ueb97蓮\uee9b\uf79d슟잡삣蚥첧펩슫쾭\uddaf\udbb1ힳ隵\udab7펹좻麽겿ꟁ\uaac3ꇅ볇ꋉ뿋\ueecd\ua4cfꃑ뇓돕", num);
					goto IL_00CB;
				case 4:
					goto IL_00D8;
				case 5:
					if (A_1[0] == 0)
					{
						num3 = 4;
						continue;
					}
					return num2;
				case 6:
					if (true)
					{
					}
					num3 = 5;
					continue;
				case 7:
					if (num2 == -3)
					{
						num3 = 3;
						continue;
					}
					num3 = 0;
					continue;
				}
				break;
				IL_00CB:
				num3 = 1;
				continue;
				IL_00D8:
				A_4.\u1719 = PdfNamedAction.b("\ue389\ue28b\ued8dﾏﾑ\ue493歹ﶗ\uee99鍊뺝쒟\udba1쪣장얧쎩쾫躭튯\udbb1삳隵풷\udfb9튻\ud9bd뒿\uaac1럃\ue6c5볇룉꧋ꯍ", num);
				num2 = -3;
				num3 = 2;
			}
		}
		IL_00D6:
		return num2;
		IL_0111:
		if (false)
		{
		}
		return num2;
	}

	// Token: 0x06002319 RID: 8985 RVA: 0x001B30E0 File Offset: 0x001B20E0
	internal static int ᜀ(int A_0, int A_1, int[] A_2, int[] A_3, int[] A_4, int[] A_5, int[] A_6, int[] A_7, spr\u229C A_8)
	{
		int num = 3;
		int num2;
		for (;;)
		{
			int[] array = new int[1];
			int[] array2 = new int[288];
			num2 = spr\u2221.ᜀ(A_2, 0, A_0, 257, spr\u2221.ᜏ, spr\u2221.ᜐ, A_5, A_3, A_7, array, array2);
			int num3 = 11;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					A_8.\u1719 = PdfNamedAction.b("\ue880\ued82\ue684\ue886\ue488ﮊ\ue18c\uea8e\ue590\uf692떔\uf396\uf098\ue89a\ue99cﺞ쾠삢삤螦\udda8\ud9aa좬쪮", num);
					num2 = -3;
					num3 = 6;
					continue;
				case 1:
					num3 = 13;
					continue;
				case 2:
					if (A_3[0] == 0)
					{
						num3 = 8;
						continue;
					}
					num2 = spr\u2221.ᜀ(A_2, A_0, A_1, 0, spr\u2221.ᜑ, spr\u2221.\u1712, A_6, A_4, A_7, array, array2);
					num3 = 24;
					continue;
				case 3:
					return num2;
				case 4:
					if (num2 == -3)
					{
						num3 = 23;
						continue;
					}
					num3 = 19;
					continue;
				case 5:
					goto IL_02D3;
				case 6:
					goto IL_023B;
				case 7:
					goto IL_0216;
				case 8:
					goto IL_0150;
				case 9:
					num3 = 22;
					continue;
				case 10:
					A_8.\u1719 = PdfNamedAction.b("\ue880\ued82\ue684\ue886\ue488ﮊ\ue18c\uea8e\ue590\uf692떔ﮖ\uf098\uef9a\uf89c\ued9e삠쾢誤쮦첨얪쪬\udbae\ud9b0鎲솴얶\udcb8\udeba", num);
					num2 = -3;
					if (true)
					{
					}
					num3 = 14;
					continue;
				case 11:
					if (num2 == 0)
					{
						num3 = 15;
						continue;
					}
					goto IL_0150;
				case 12:
					goto IL_01F1;
				case 13:
					if (A_4[0] == 0)
					{
						num3 = 9;
						continue;
					}
					return 0;
				case 14:
					goto IL_0297;
				case 15:
					num3 = 2;
					continue;
				case 16:
					if (num2 == -3)
					{
						num3 = 17;
						continue;
					}
					num3 = 21;
					continue;
				case 17:
					A_8.\u1719 = PdfNamedAction.b("\uee80\uf582\ue084\uf586愈ﺊ\uef8cﲎ\uf290\ue192ﲔ\uf596ﲘﾚ붜ﮞ좠킢톤욦잨좪좬辮얰솲킴튶", num);
					num3 = 3;
					continue;
				case 18:
					if (num2 != -4)
					{
						num3 = 20;
						continue;
					}
					return num2;
				case 19:
					if (num2 != -4)
					{
						num3 = 10;
						continue;
					}
					return num2;
				case 20:
					A_8.\u1719 = PdfNamedAction.b("\ue480\uee82\uf584\uf386\uf088ꮊ\ue98c\ue68e\ue290\ue792\uf494練滛ﺚ붜\ueb9e펠욢삤螦\udea8슪\ud9ac잮醰\udfb2킴\ud9b6\udeb8쾺햼첾", num);
					num2 = -3;
					num3 = 7;
					continue;
				case 21:
					if (num2 == -5)
					{
						num3 = 0;
						continue;
					}
					num3 = 18;
					continue;
				case 22:
					if (A_0 > 257)
					{
						goto IL_00FD;
					}
					return 0;
				case 23:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00FD;
					default:
						if (false)
						{
						}
						A_8.\u1719 = PdfNamedAction.b("\uee80\uf582\ue084\uf586愈ﺊ\uef8cﲎ\uf290\ue192ﲔ\uf596ﲘﾚ붜\uf39e좠힢삤햦좨잪芬쎮풰\uddb2튴쎶톸鮺즼춾꓀ꛂ", num);
						num3 = 12;
						continue;
					}
					break;
				case 24:
					if (num2 == 0)
					{
						num3 = 1;
						continue;
					}
					goto IL_02D3;
				}
				break;
				IL_00FD:
				num3 = 5;
				continue;
				IL_0150:
				num3 = 4;
				continue;
				IL_02D3:
				num3 = 16;
			}
		}
		return num2;
		IL_01F1:
		return num2;
		IL_0216:
		IL_023B:
		return num2;
		IL_0297:
		return num2;
	}

	// Token: 0x0600231A RID: 8986 RVA: 0x001B33E4 File Offset: 0x001B23E4
	internal static int ᜀ(int[] A_0, int[] A_1, int[][] A_2, int[][] A_3, spr\u229C A_4)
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
		A_2[0] = spr\u2221.ᜍ;
		A_3[0] = spr\u2221.ᜎ;
		return 0;
	}

	// Token: 0x0600231C RID: 8988 RVA: 0x001B3450 File Offset: 0x001B2450
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u2221()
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
		spr\u2221.ᜍ = new int[]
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
		spr\u2221.ᜎ = new int[]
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
		spr\u2221.ᜏ = new int[]
		{
			3, 4, 5, 6, 7, 8, 9, 10, 11, 13,
			15, 17, 19, 23, 27, 31, 35, 43, 51, 59,
			67, 83, 99, 115, 131, 163, 195, 227, 258, 0,
			0
		};
		spr\u2221.ᜐ = new int[]
		{
			0, 0, 0, 0, 0, 0, 0, 0, 1, 1,
			1, 1, 2, 2, 2, 2, 3, 3, 3, 3,
			4, 4, 4, 4, 5, 5, 5, 5, 0, 112,
			112
		};
		spr\u2221.ᜑ = new int[]
		{
			1, 2, 3, 4, 5, 7, 9, 13, 17, 25,
			33, 49, 65, 97, 129, 193, 257, 385, 513, 769,
			1025, 1537, 2049, 3073, 4097, 6145, 8193, 12289, 16385, 24577
		};
		spr\u2221.\u1712 = new int[]
		{
			0, 0, 0, 0, 1, 1, 2, 2, 3, 3,
			4, 4, 5, 5, 6, 6, 7, 7, 8, 8,
			9, 9, 10, 10, 11, 11, 12, 12, 13, 13
		};
	}

	// Token: 0x04001DAA RID: 7594
	private const int ᜀ = 1440;

	// Token: 0x04001DAB RID: 7595
	private const int ᜁ = 0;

	// Token: 0x04001DAC RID: 7596
	private const int ᜂ = 1;

	// Token: 0x04001DAD RID: 7597
	private const int ᜃ = 2;

	// Token: 0x04001DAE RID: 7598
	private const int ᜄ = -1;

	// Token: 0x04001DAF RID: 7599
	private const int ᜅ = -2;

	// Token: 0x04001DB0 RID: 7600
	private const int ᜆ = -3;

	// Token: 0x04001DB1 RID: 7601
	private const int ᜇ = -4;

	// Token: 0x04001DB2 RID: 7602
	private const int ᜈ = -5;

	// Token: 0x04001DB3 RID: 7603
	private const int ᜉ = -6;

	// Token: 0x04001DB4 RID: 7604
	internal const int ᜊ = 9;

	// Token: 0x04001DB5 RID: 7605
	internal const int ᜋ = 5;

	// Token: 0x04001DB6 RID: 7606
	internal const int ᜌ = 15;

	// Token: 0x04001DB7 RID: 7607
	internal static readonly int[] ᜍ;

	// Token: 0x04001DB8 RID: 7608
	internal static readonly int[] ᜎ;

	// Token: 0x04001DB9 RID: 7609
	internal static readonly int[] ᜏ;

	// Token: 0x04001DBA RID: 7610
	internal static readonly int[] ᜐ;

	// Token: 0x04001DBB RID: 7611
	internal static readonly int[] ᜑ;

	// Token: 0x04001DBC RID: 7612
	internal static readonly int[] \u1712;
}
