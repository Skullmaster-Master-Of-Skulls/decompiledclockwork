using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Spire.Pdf;
using Spire.Pdf.Actions;

// Token: 0x020009A6 RID: 2470
internal class spr\u1B78
{
	// Token: 0x06004C15 RID: 19477 RVA: 0x003C8198 File Offset: 0x003C7198
	private spr\u1B78()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06004C16 RID: 19478 RVA: 0x003C81B0 File Offset: 0x003C71B0
	public static string ᜀ(byte[] A_0)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 2;
					continue;
				case 2:
					if (A_0.Length == 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_0055;
				case 3:
					goto IL_2960;
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					goto IL_2931;
				}
				num2 = 0;
			}
			try
			{
				IL_0055:
				string text9;
				for (;;)
				{
					string text = string.Empty;
					bool flag = false;
					string text2 = null;
					string text3 = null;
					string text4 = null;
					bool flag2 = false;
					bool flag3 = false;
					int num3 = 0;
					string text5 = "";
					bool flag4 = false;
					bool flag5 = false;
					bool flag6 = false;
					string text6 = string.Empty;
					string text7 = string.Empty;
					string text8 = string.Empty;
					string empty = string.Empty;
					char[] array = new char[spr\u1B78.ᜀ];
					int num4 = 0;
					int num5 = 0;
					num2 = 70;
					for (;;)
					{
						int num6;
						int num7;
						string text10;
						string[] array2;
						char c2;
						int num9;
						int num15;
						int num17;
						int num21;
						float num22;
						float num23;
						float num25;
						int num31;
						switch (num2)
						{
						case 0:
							num2 = 68;
							continue;
						case 1:
							if (A_0[num6 - 1] == 32)
							{
								num2 = 88;
								continue;
							}
							goto IL_1691;
						case 2:
							num2 = 95;
							continue;
						case 3:
							text9 = text;
							num2 = 316;
							continue;
						case 4:
						{
							if (A_0[num7] == 32)
							{
								num2 = 224;
								continue;
							}
							char c = (char)A_0[num7];
							text10 = c.ToString() + text10;
							num7--;
							num2 = 340;
							continue;
						}
						case 5:
							goto IL_1691;
						case 6:
							num2 = 226;
							continue;
						case 7:
							goto IL_0D87;
						case 8:
							num2 = 125;
							continue;
						case 9:
							goto IL_1AA8;
						case 10:
							num2 = 135;
							continue;
						case 11:
							if (spr\u1B78.ᜀ(array2, array))
							{
								num2 = 25;
								continue;
							}
							goto IL_2268;
						case 12:
							if (!flag)
							{
								num2 = 132;
								continue;
							}
							goto IL_211D;
						case 13:
							if (text2 == PdfNamedAction.b("幽", num))
							{
								num2 = 347;
								continue;
							}
							goto IL_20C9;
						case 14:
							goto IL_2478;
						case 15:
							if (c2 == 'r')
							{
								num2 = 41;
								continue;
							}
							goto IL_18BD;
						case 16:
						{
							flag4 = false;
							bool flag7 = true;
							char c3 = (char)A_0[num6 + 1];
							num2 = 124;
							continue;
						}
						case 17:
							if (A_0[num6 + 1] == 100)
							{
								num2 = 254;
								continue;
							}
							goto IL_10B1;
						case 18:
							if (c2 == ']')
							{
								num2 = 113;
								continue;
							}
							goto IL_1B1F;
						case 19:
							num2 = 120;
							continue;
						case 20:
							if (spr\u1B78.ᜀ(array2, array))
							{
								num2 = 67;
								continue;
							}
							array2 = new string[] { PdfNamedAction.b("⩽\uea7f", num) };
							num2 = 39;
							continue;
						case 21:
						{
							UTF8Encoding utf8Encoding;
							byte[] array3;
							string @string = utf8Encoding.GetString(array3);
							long num8 = long.Parse(@string, NumberStyles.HexNumber);
							num2 = 342;
							continue;
						}
						case 22:
							if (num9 >= array.Length)
							{
								num2 = 121;
								continue;
							}
							num2 = 91;
							continue;
						case 23:
							num2 = 283;
							continue;
						case 24:
							goto IL_2725;
						case 25:
							flag = false;
							num2 = 202;
							continue;
						case 26:
							if (num3 == 0)
							{
								num2 = 144;
								continue;
							}
							goto IL_1584;
						case 27:
							goto IL_26F7;
						case 28:
							if ((int)c2 > spr\u1B78.ᜂ.Count)
							{
								num2 = 84;
								continue;
							}
							text += spr\u1B78.ᜂ[(int)c2];
							num2 = 293;
							continue;
						case 29:
							num2 = 314;
							continue;
						case 30:
							num2 = 328;
							continue;
						case 31:
						{
							int num10;
							if (num10 < 0)
							{
								num2 = 200;
								continue;
							}
							char c4 = array[num10];
							num2 = 248;
							continue;
						}
						case 32:
							text += c2 + '\u001d';
							num2 = 220;
							continue;
						case 33:
						{
							string text11;
							if (spr\u1B78.ᜁ.ContainsKey(text11))
							{
								num2 = 307;
								continue;
							}
							flag6 = false;
							num2 = 296;
							continue;
						}
						case 34:
							num2 = 204;
							continue;
						case 35:
						{
							int num11;
							if (num11 < 0)
							{
								num2 = 117;
								continue;
							}
							string text12;
							string text13;
							text12 += text13[num11];
							num11--;
							num2 = 337;
							continue;
						}
						case 36:
							if (num6 >= A_0.Length)
							{
								num2 = 3;
								continue;
							}
							c2 = (char)A_0[num6];
							num2 = 277;
							continue;
						case 37:
							goto IL_1691;
						case 38:
							num2 = 92;
							continue;
						case 39:
							if (spr\u1B78.ᜀ(array2, array))
							{
								num2 = 255;
								continue;
							}
							goto IL_27DC;
						case 40:
							num2 = 1;
							continue;
						case 41:
							num2 = 317;
							continue;
						case 42:
						{
							int num12;
							num12--;
							num2 = 172;
							continue;
						}
						case 43:
							array2 = new string[] { PdfNamedAction.b("⩽\ue67f", num) };
							num2 = 56;
							continue;
						case 44:
							num2 = 17;
							continue;
						case 45:
							num2 = 321;
							continue;
						case 46:
						{
							text5 += c2.ToString();
							ulong num13 = Convert.ToUInt64(text5.ToString(), 16);
							char c5 = Convert.ToChar(num13);
							num2 = 77;
							continue;
						}
						case 47:
							array[spr\u1B78.ᜀ - 1] = c2;
							num2 = 12;
							continue;
						case 48:
							goto IL_1CCD;
						case 49:
						{
							bool flag8 = true;
							num2 = 9;
							continue;
						}
						case 50:
							num2 = 318;
							continue;
						case 51:
							if (array[num9 - 1] == 'T')
							{
								num2 = 313;
								continue;
							}
							goto IL_176E;
						case 52:
						{
							long num8;
							char c6 = (char)num8;
							text += c6;
							num4 = 0;
							num2 = 62;
							continue;
						}
						case 53:
							if (A_0[num6 - 1] == 10)
							{
								num2 = 10;
								continue;
							}
							array2 = new string[]
							{
								PdfNamedAction.b("好", num),
								PdfNamedAction.b("⩽ꩿ", num),
								PdfNamedAction.b("屽", num)
							};
							num2 = 20;
							continue;
						case 54:
						{
							int num14;
							if (num14 >= num15)
							{
								num2 = 73;
								continue;
							}
							byte[] array4;
							int num16;
							array4[num16] = A_0[num14];
							num16++;
							num14++;
							num2 = 7;
							continue;
						}
						case 55:
							if (A_0[num6 + 2] == 10)
							{
								num2 = 134;
								continue;
							}
							goto IL_12C8;
						case 56:
							if (spr\u1B78.ᜀ(array2, array))
							{
								num2 = 98;
								continue;
							}
							goto IL_1CE1;
						case 57:
							if (flag2)
							{
								num2 = 32;
								continue;
							}
							text += c2.ToString();
							num2 = 103;
							continue;
						case 58:
							num2 = 327;
							continue;
						case 59:
							if (num3 == 0)
							{
								num2 = 301;
								continue;
							}
							goto IL_27DC;
						case 60:
							goto IL_1CCD;
						case 61:
							goto IL_1CCD;
						case 62:
							goto IL_1372;
						case 63:
							if (A_0[num6 + 2] == 40)
							{
								num2 = 119;
								continue;
							}
							goto IL_07D0;
						case 64:
							goto IL_2749;
						case 65:
							goto IL_0D1E;
						case 66:
						{
							int num12;
							if (num12 < 0)
							{
								num2 = 86;
								continue;
							}
							char c7 = array[num12];
							num2 = 273;
							continue;
						}
						case 67:
							text += Environment.NewLine;
							num2 = 310;
							continue;
						case 68:
							if (A_0[num6 + 1] == 42)
							{
								num2 = 50;
								continue;
							}
							goto IL_07D0;
						case 69:
							goto IL_1CCD;
						case 70:
							goto IL_0780;
						case 71:
							num2 = 243;
							continue;
						case 72:
							num2 = 130;
							continue;
						case 73:
						{
							UTF8Encoding utf8Encoding = new UTF8Encoding();
							num4 = 0;
							byte[] array3 = new byte[4];
							num17 = 0;
							num2 = 264;
							continue;
						}
						case 74:
							num2 = 182;
							continue;
						case 75:
							goto IL_072B;
						case 76:
							goto IL_0D87;
						case 77:
						{
							char c5;
							if (c5 != '\0')
							{
								num2 = 258;
								continue;
							}
							goto IL_0D1E;
						}
						case 78:
							if (A_0[num6] == 84)
							{
								num2 = 265;
								continue;
							}
							goto IL_12C8;
						case 79:
							num2 = 80;
							continue;
						case 80:
							if (Convert.ToSingle(text7) >= Convert.ToSingle(text6))
							{
								num2 = 19;
								continue;
							}
							goto IL_1296;
						case 81:
							num2 = 299;
							continue;
						case 82:
							goto IL_2669;
						case 83:
							if (A_0[num6 - 1] == 92)
							{
								num2 = 332;
								continue;
							}
							goto IL_1655;
						case 84:
							num2 = 141;
							continue;
						case 85:
							num2 = 63;
							continue;
						case 86:
							goto IL_24E4;
						case 87:
						{
							byte[] array4 = new byte[num15 - num6 - 1];
							int num16 = 0;
							int num14 = num6 + 1;
							num2 = 76;
							continue;
						}
						case 88:
							num2 = 298;
							continue;
						case 89:
							if (num3 == 1)
							{
								num2 = 192;
								continue;
							}
							goto IL_1CCD;
						case 90:
							flag = true;
							num2 = 221;
							continue;
						case 91:
							if (array[num9] == '/')
							{
								num2 = 247;
								continue;
							}
							num2 = 210;
							continue;
						case 92:
							if (A_0[num6 + 1] > 126)
							{
								num2 = 323;
								continue;
							}
							goto IL_14D1;
						case 93:
							goto IL_0FFC;
						case 94:
							goto IL_1CCD;
						case 95:
							if (A_0[num6 + 2] == 13)
							{
								num2 = 24;
								continue;
							}
							goto IL_1691;
						case 96:
							goto IL_2669;
						case 97:
							try
							{
								for (;;)
								{
									string text14 = text3.Substring(text2.Length, text3.Length - text2.Length);
									text14 = text14.Trim(new char[] { '\r' });
									text14 = text14.Trim(new char[] { '\n' });
									text14 = text14.Trim(new char[] { ' ' });
									num2 = 7;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											text = text.Substring(0, text.Length - text14.Length - 1);
											num2 = 1;
											continue;
										case 1:
											goto IL_1EC8;
										case 2:
											num2 = 8;
											continue;
										case 3:
											num2 = 9;
											continue;
										case 4:
											goto IL_1F31;
										case 5:
											if (text.Length > 0)
											{
												num2 = 2;
												continue;
											}
											goto IL_1F31;
										case 6:
											text += Environment.NewLine;
											num2 = 4;
											continue;
										case 7:
											if (text14 == text4)
											{
												num2 = 3;
												continue;
											}
											goto IL_1F86;
										case 8:
											if (text[text.Length - 1] != '\n')
											{
												num2 = 6;
												continue;
											}
											goto IL_1F31;
										case 9:
											if (text14.Length > 0)
											{
												num2 = 0;
												continue;
											}
											goto IL_1EC8;
										case 10:
											goto IL_1F86;
										case 11:
											goto IL_1F96;
										}
										break;
										IL_1EC8:
										num2 = 5;
										continue;
										IL_1F31:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_1F96;
										default:
											if (false)
											{
											}
											text3 = text;
											num2 = 10;
											continue;
										}
										IL_1F86:
										text4 = text14;
										num2 = 11;
									}
								}
								IL_1F96:
								goto IL_11D6;
							}
							catch (Exception)
							{
								goto IL_11D6;
							}
							goto IL_1FA1;
						case 98:
						{
							int num18 = 0;
							int num19 = 0;
							num9 = 0;
							num2 = 256;
							continue;
						}
						case 99:
							goto IL_14D1;
						case 100:
							if (A_0[num6 + 1] == 40)
							{
								num2 = 330;
								continue;
							}
							goto IL_1AA8;
						case 101:
							num2 = 201;
							continue;
						case 102:
							num3 = 0;
							num2 = 344;
							continue;
						case 103:
							goto IL_2669;
						case 104:
							if (num3 == 0)
							{
								num2 = 207;
								continue;
							}
							goto IL_2268;
						case 105:
							if (A_0[num6 - 1] == 41)
							{
								num2 = 211;
								continue;
							}
							goto IL_1B1F;
						case 106:
							if (text.Length > 0)
							{
								num2 = 131;
								continue;
							}
							goto IL_1691;
						case 107:
							goto IL_2181;
						case 108:
							if (c2 == ')')
							{
								num2 = 29;
								continue;
							}
							goto IL_0E1A;
						case 109:
							if (flag4)
							{
								num2 = 170;
								continue;
							}
							goto IL_0B6E;
						case 110:
							goto IL_2669;
						case 111:
							if (spr\u1B78.ᜀ(array2, array))
							{
								num2 = 292;
								continue;
							}
							num2 = 345;
							continue;
						case 112:
							goto IL_13DF;
						case 113:
							num2 = 105;
							continue;
						case 114:
							if (A_0[num6] == 84)
							{
								num2 = 44;
								continue;
							}
							goto IL_10B1;
						case 115:
							if (c2 == 'T')
							{
								num2 = 0;
								continue;
							}
							goto IL_07D0;
						case 116:
							text2 = PdfNamedAction.b("幽", num);
							num2 = 193;
							continue;
						case 117:
							num2 = 284;
							continue;
						case 118:
							goto IL_1724;
						case 119:
							goto IL_0AA1;
						case 120:
							if (text6 == PdfNamedAction.b("乽", num))
							{
								num2 = 305;
								continue;
							}
							goto IL_0EB2;
						case 121:
						{
							string text15 = new string(array);
							int num18;
							int num19;
							string text16 = text15.Substring(num18 + 1, num19 - 1 - num18);
							int num20 = text16.IndexOf(' ');
							string text11 = text16.Substring(0, num20);
							num2 = 33;
							continue;
						}
						case 122:
							num2 = 176;
							continue;
						case 123:
							num2 = 53;
							continue;
						case 124:
						{
							char c3;
							if (!char.IsDigit(c3))
							{
								num2 = 228;
								continue;
							}
							goto IL_2181;
						}
						case 125:
							if (!flag3)
							{
								num2 = 133;
								continue;
							}
							goto IL_16B5;
						case 126:
							num2 = 142;
							continue;
						case 127:
							if (num3 == 0)
							{
								num2 = 8;
								continue;
							}
							goto IL_16B5;
						case 128:
							num2 = 100;
							continue;
						case 129:
							if (A_0[num6 - 1] == 41)
							{
								num2 = 217;
								continue;
							}
							goto IL_0D5F;
						case 130:
							if (c2 > '~')
							{
								num2 = 262;
								continue;
							}
							goto IL_13DF;
						case 131:
							num2 = 252;
							continue;
						case 132:
							array2 = new string[] { PdfNamedAction.b("㱽푿", num) };
							num2 = 187;
							continue;
						case 133:
							num3 = 1;
							num21 = num6;
							num2 = 227;
							continue;
						case 134:
							num2 = 280;
							continue;
						case 135:
							if (!text.EndsWith(Environment.NewLine))
							{
								num2 = 81;
								continue;
							}
							goto IL_27DC;
						case 136:
							goto IL_1B1F;
						case 137:
							if (!flag3)
							{
								num2 = 225;
								continue;
							}
							goto IL_0B6E;
						case 138:
							num2 = 274;
							continue;
						case 139:
							if (num5 >= spr\u1B78.ᜀ)
							{
								num2 = 165;
								continue;
							}
							array[num5] = ' ';
							num5++;
							num2 = 291;
							continue;
						case 140:
							goto IL_2402;
						case 141:
							if (c2 == 'n')
							{
								num2 = 23;
								continue;
							}
							goto IL_0D39;
						case 142:
						{
							bool flag7;
							if (flag7)
							{
								num2 = 87;
								continue;
							}
							goto IL_21C0;
						}
						case 143:
							num2 = 127;
							continue;
						case 144:
							num2 = 183;
							continue;
						case 145:
							goto IL_2372;
						case 146:
							goto IL_1CCD;
						case 147:
							if (A_0[num6 - 1] == 10)
							{
								num2 = 49;
								continue;
							}
							goto IL_1AA8;
						case 148:
						{
							bool flag8;
							if (!flag8)
							{
								num2 = 195;
								continue;
							}
							goto IL_1CCD;
						}
						case 149:
							flag3 = true;
							num2 = 69;
							continue;
						case 150:
							if (c2 == '>')
							{
								num2 = 58;
								continue;
							}
							goto IL_0B6E;
						case 151:
							num2 = 55;
							continue;
						case 152:
							if ((int)c2 > spr\u1B78.ᜂ.Count)
							{
								num2 = 281;
								continue;
							}
							text += spr\u1B78.ᜂ[(int)c2];
							num2 = 329;
							continue;
						case 153:
						{
							string text12;
							num22 = Convert.ToSingle(text12);
							bool flag9 = false;
							num2 = 234;
							continue;
						}
						case 154:
							text = text.Remove(text.Length - 1, 1);
							num2 = 322;
							continue;
						case 155:
							goto IL_2669;
						case 156:
							if (A_0[num6 + 2] == 74)
							{
								num2 = 185;
								continue;
							}
							goto IL_1B1F;
						case 157:
							num2 = 239;
							continue;
						case 158:
							goto IL_27DC;
						case 159:
						{
							bool flag9;
							if (flag9)
							{
								num2 = 153;
								continue;
							}
							string text12;
							num23 = Convert.ToSingle(text12);
							float num24 = num22 - num23;
							num2 = 315;
							continue;
						}
						case 160:
							if (c2 == '\\')
							{
								num2 = 6;
								continue;
							}
							goto IL_2017;
						case 161:
						{
							int num10;
							num10--;
							num2 = 93;
							continue;
						}
						case 162:
							if (c2 == 'r')
							{
								num2 = 270;
								continue;
							}
							goto IL_1655;
						case 163:
						{
							string text12;
							if (text12 != string.Empty)
							{
								num2 = 341;
								continue;
							}
							goto IL_1691;
						}
						case 164:
						{
							bool flag9;
							if (flag9)
							{
								num2 = 346;
								continue;
							}
							string text17;
							num25 = Convert.ToSingle(text17);
							float num26 = num22 - num25;
							num2 = 199;
							continue;
						}
						case 165:
						{
							num22 = 0f;
							bool flag9 = true;
							bool flag8 = false;
							num6 = 0;
							num2 = 118;
							continue;
						}
						case 166:
							if (text2.Length != text3.Length)
							{
								num2 = 97;
								continue;
							}
							goto IL_11D6;
						case 167:
							if (A_0[num6 + 2] == 84)
							{
								num2 = 218;
								continue;
							}
							goto IL_1B1F;
						case 168:
							num2 = 215;
							continue;
						case 169:
						{
							char c4;
							string text13;
							text13 += c4;
							num2 = 161;
							continue;
						}
						case 170:
							num3 = 0;
							flag4 = false;
							num2 = 94;
							continue;
						case 171:
							flag2 = false;
							num2 = 232;
							continue;
						case 172:
							goto IL_19C6;
						case 173:
						{
							char c8 = '\n';
							int num27 = (int)c8;
							text += spr\u1B78.ᜂ[num27];
							num2 = 110;
							continue;
						}
						case 174:
						{
							int num28;
							if (num28 < 0)
							{
								num2 = 238;
								continue;
							}
							string text17;
							string text18;
							text17 += text18[num28];
							num28--;
							num2 = 286;
							continue;
						}
						case 175:
							goto IL_27DC;
						case 176:
							if (text[text.Length - 1] == ' ')
							{
								num2 = 154;
								continue;
							}
							goto IL_12C8;
						case 177:
							if (A_0[num6 - 1] == 32)
							{
								num2 = 213;
								continue;
							}
							goto IL_1929;
						case 178:
							if (flag4)
							{
								num2 = 181;
								continue;
							}
							num2 = 275;
							continue;
						case 179:
							if (c2 == 'n')
							{
								num2 = 101;
								continue;
							}
							goto IL_1842;
						case 180:
							goto IL_1CCD;
						case 181:
							num2 = 196;
							continue;
						case 182:
							if (array[num9] == 'f')
							{
								num2 = 269;
								continue;
							}
							goto IL_176E;
						case 183:
							if (!flag3)
							{
								num2 = 16;
								continue;
							}
							goto IL_1584;
						case 184:
							goto IL_1691;
						case 185:
						{
							bool flag8 = false;
							num2 = 136;
							continue;
						}
						case 186:
							goto IL_12B3;
						case 187:
							if (spr\u1B78.ᜀ(array2, array))
							{
								num2 = 90;
								continue;
							}
							goto IL_211D;
						case 188:
						{
							char[] array5 = new char[3];
							Array.Copy(A_0, num15 + 1, array5, 0, 3);
							string text19 = new string(array5);
							num2 = 237;
							continue;
						}
						case 189:
							if (c2 == '[')
							{
								num2 = 128;
								continue;
							}
							goto IL_1AA8;
						case 190:
							num2 = 28;
							continue;
						case 191:
							num2 = 137;
							continue;
						case 192:
							num2 = 160;
							continue;
						case 193:
							goto IL_1885;
						case 194:
							goto IL_24E4;
						case 195:
							text += string.Empty;
							num2 = 61;
							continue;
						case 196:
							if (flag5)
							{
								num2 = 46;
								continue;
							}
							text5 += c2.ToString();
							flag5 = true;
							num2 = 263;
							continue;
						case 197:
							if (c2 >= ' ')
							{
								num2 = 72;
								continue;
							}
							goto IL_1349;
						case 198:
							if (A_0[num6 + 1] >= 255)
							{
								num2 = 331;
								continue;
							}
							goto IL_14D1;
						case 199:
						{
							float num26;
							if (num26 != 0f)
							{
								num2 = 138;
								continue;
							}
							goto IL_12B3;
						}
						case 200:
							goto IL_06D3;
						case 201:
							if (A_0[num6 - 1] == 92)
							{
								num2 = 173;
								continue;
							}
							goto IL_1842;
						case 202:
						{
							bool flag8;
							if (!flag8)
							{
								num2 = 333;
								continue;
							}
							goto IL_1CCD;
						}
						case 203:
							num2 = 152;
							continue;
						case 204:
							goto IL_1CCD;
						case 205:
							num2 = 167;
							continue;
						case 206:
							text += Environment.NewLine;
							num2 = 276;
							continue;
						case 207:
							array2 = new string[] { PdfNamedAction.b("㭽푿", num) };
							num2 = 11;
							continue;
						case 208:
							goto IL_1724;
						case 209:
							if (empty != string.Empty)
							{
								num2 = 79;
								continue;
							}
							goto IL_0EB2;
						case 210:
							if (num9 > 0)
							{
								num2 = 74;
								continue;
							}
							goto IL_176E;
						case 211:
							num2 = 244;
							continue;
						case 212:
							text += PdfNamedAction.b("幽", num);
							num2 = 145;
							continue;
						case 213:
						{
							string text12 = string.Empty;
							string text13 = string.Empty;
							int num10 = array.Length - 2;
							num2 = 250;
							continue;
						}
						case 214:
							goto IL_2669;
						case 215:
							if (!flag3)
							{
								num2 = 102;
								continue;
							}
							goto IL_0E1A;
						case 216:
							num2 = 48;
							continue;
						case 217:
							goto IL_0C53;
						case 218:
							num2 = 156;
							continue;
						case 219:
							try
							{
								num2 = 6;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_0C40;
									case 1:
									{
										Dictionary<string, List<string>>.Enumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num2 = 2;
											continue;
										}
										KeyValuePair<string, List<string>> keyValuePair = enumerator.Current;
										num2 = 4;
										continue;
									}
									case 2:
										num2 = 0;
										continue;
									case 3:
									{
										spr\u1B78.ᜂ = new List<string>();
										KeyValuePair<string, List<string>> keyValuePair;
										spr\u1B78.ᜂ = keyValuePair.Value;
										flag6 = true;
										num2 = 5;
										continue;
									}
									case 4:
									{
										string text11;
										KeyValuePair<string, List<string>> keyValuePair;
										if (keyValuePair.Key.Equals(text11))
										{
											num2 = 3;
											continue;
										}
										break;
									}
									}
									IL_0BF0:
									num2 = 1;
									continue;
									goto IL_0BF0;
								}
								IL_0C40:
								goto IL_1CE1;
							}
							finally
							{
								Dictionary<string, List<string>>.Enumerator enumerator;
								((IDisposable)enumerator).Dispose();
							}
							goto IL_0C53;
						case 220:
							goto IL_2669;
						case 221:
							goto IL_211D;
						case 222:
							if (A_0[num6 + 1] == 109)
							{
								num2 = 151;
								continue;
							}
							goto IL_12C8;
						case 223:
							num2 = 266;
							continue;
						case 224:
							text7 = text10;
							num2 = 320;
							continue;
						case 225:
							num2 = 109;
							continue;
						case 226:
							if (!flag3)
							{
								num2 = 149;
								continue;
							}
							goto IL_2017;
						case 227:
							goto IL_2749;
						case 228:
						{
							bool flag7 = false;
							num2 = 107;
							continue;
						}
						case 229:
							if (c2 == '(')
							{
								num2 = 143;
								continue;
							}
							goto IL_16B5;
						case 230:
							goto IL_07D0;
						case 231:
							goto IL_088A;
						case 232:
							goto IL_145C;
						case 233:
							goto IL_2669;
						case 234:
							goto IL_1691;
						case 235:
							text6 = PdfNamedAction.b("乽", num);
							num2 = 27;
							continue;
						case 236:
							text += Environment.NewLine;
							num2 = 186;
							continue;
						case 237:
						{
							string text19;
							if (text19.IndexOf(PdfNamedAction.b("⩽\uea7f", num)) == -1)
							{
								num2 = 30;
								continue;
							}
							goto IL_26B6;
						}
						case 238:
							num2 = 194;
							continue;
						case 239:
							if (A_0[num6 + 1] == 109)
							{
								num2 = 40;
								continue;
							}
							goto IL_1691;
						case 240:
							goto IL_2402;
						case 241:
							if (A_0[num6 + 1] >= 128)
							{
								num2 = 288;
								continue;
							}
							goto IL_1403;
						case 242:
							if (A_0[num6] == 84)
							{
								num2 = 45;
								continue;
							}
							goto IL_1929;
						case 243:
							if (num23 != 0f)
							{
								num2 = 267;
								continue;
							}
							goto IL_2253;
						case 244:
							if (A_0[num6 + 1] == 32)
							{
								num2 = 205;
								continue;
							}
							goto IL_1B1F;
						case 245:
							if (A_0[num21] == 41)
							{
								num2 = 216;
								continue;
							}
							num2 = 253;
							continue;
						case 246:
						{
							if (num15 >= A_0.Length - 1)
							{
								num2 = 34;
								continue;
							}
							char c9 = (char)A_0[num15];
							num2 = 338;
							continue;
						}
						case 247:
						{
							int num18 = num9;
							num2 = 304;
							continue;
						}
						case 248:
						{
							char c4;
							if (c4 != ' ')
							{
								num2 = 169;
								continue;
							}
							string text13;
							int num11 = text13.Length - 1;
							num2 = 295;
							continue;
						}
						case 249:
							goto IL_176E;
						case 250:
							goto IL_0FFC;
						case 251:
							num2 = 26;
							continue;
						case 252:
							if (text[text.Length - 1] != '\n')
							{
								num2 = 206;
								continue;
							}
							goto IL_1691;
						case 253:
							if (A_0[num6 + 1] >= 32)
							{
								num2 = 38;
								continue;
							}
							goto IL_17F8;
						case 254:
							num2 = 339;
							continue;
						case 255:
							text += string.Empty;
							num2 = 158;
							continue;
						case 256:
							goto IL_259F;
						case 257:
							if (flag2)
							{
								num2 = 279;
								continue;
							}
							text += c2.ToString();
							num2 = 233;
							continue;
						case 258:
						{
							char c5;
							text += c5.ToString();
							num2 = 65;
							continue;
						}
						case 259:
						{
							char c10 = '\n';
							int num29 = (int)c10;
							text += spr\u1B78.ᜂ[num29];
							num2 = 306;
							continue;
						}
						case 260:
							if (!spr\u1B78.ᜀ(array2, array))
							{
								num2 = 123;
								continue;
							}
							goto IL_27DC;
						case 261:
							num2 = 189;
							continue;
						case 262:
							goto IL_1349;
						case 263:
							goto IL_2669;
						case 264:
							goto IL_1386;
						case 265:
							num2 = 222;
							continue;
						case 266:
							if (c2 < 'ÿ')
							{
								num2 = 112;
								continue;
							}
							goto IL_0B03;
						case 267:
							text += Environment.NewLine;
							num2 = 300;
							continue;
						case 268:
							num2 = 129;
							continue;
						case 269:
							num2 = 51;
							continue;
						case 270:
							num2 = 83;
							continue;
						case 271:
							goto IL_1386;
						case 272:
							if (A_0[num6] == 39)
							{
								num2 = 268;
								continue;
							}
							goto IL_0D5F;
						case 273:
						{
							char c7;
							if (c7 != ' ')
							{
								num2 = 285;
								continue;
							}
							string text18;
							int num28 = text18.Length - 1;
							num2 = 14;
							continue;
						}
						case 274:
							if (num25 != 0f)
							{
								num2 = 236;
								continue;
							}
							goto IL_12B3;
						case 275:
							if (flag6)
							{
								num2 = 190;
								continue;
							}
							num2 = 57;
							continue;
						case 276:
							goto IL_1691;
						case 277:
							if (spr\u1B78.ᜁ.Count > 0)
							{
								num2 = 43;
								continue;
							}
							goto IL_1CE1;
						case 278:
							if (empty != text8)
							{
								num2 = 212;
								continue;
							}
							goto IL_2372;
						case 279:
							text += c2 + '\u001d';
							num2 = 96;
							continue;
						case 280:
							if (text.Length > 0)
							{
								num2 = 122;
								continue;
							}
							goto IL_12C8;
						case 281:
							num2 = 179;
							continue;
						case 282:
							goto IL_20C9;
						case 283:
							if (A_0[num6 - 1] == 92)
							{
								num2 = 259;
								continue;
							}
							goto IL_0D39;
						case 284:
							goto IL_06D3;
						case 285:
						{
							char c7;
							string text18;
							text18 += c7;
							num2 = 42;
							continue;
						}
						case 286:
							goto IL_2478;
						case 287:
							if (flag6)
							{
								num2 = 203;
								continue;
							}
							num2 = 257;
							continue;
						case 288:
							num2 = 198;
							continue;
						case 289:
						{
							if (num17 >= num15 - num6 - 1)
							{
								num2 = 188;
								continue;
							}
							byte[] array3;
							byte[] array4;
							array3[num4] = array4[num17];
							num2 = 309;
							continue;
						}
						case 290:
							if (c2 >= '\u0080')
							{
								num2 = 223;
								continue;
							}
							goto IL_0B03;
						case 291:
							goto IL_0780;
						case 292:
							text += Environment.NewLine;
							num2 = 335;
							continue;
						case 293:
							goto IL_2669;
						case 294:
							goto IL_072B;
						case 295:
							goto IL_1FA1;
						case 296:
							goto IL_1CE1;
						case 297:
							goto IL_2669;
						case 298:
							if (A_0[num6 + 2] != 10)
							{
								num2 = 2;
								continue;
							}
							goto IL_2725;
						case 299:
							if (text2 == null)
							{
								num2 = 116;
								continue;
							}
							goto IL_1885;
						case 300:
							goto IL_2253;
						case 301:
							num2 = 78;
							continue;
						case 302:
							goto IL_1372;
						case 303:
							goto IL_2669;
						case 304:
							goto IL_176E;
						case 305:
							goto IL_1296;
						case 306:
							goto IL_2669;
						case 307:
						{
							Dictionary<string, List<string>>.Enumerator enumerator = spr\u1B78.ᜁ.GetEnumerator();
							num2 = 219;
							continue;
						}
						case 308:
							goto IL_259F;
						case 309:
							if (num4 == 3)
							{
								num2 = 21;
								continue;
							}
							num4++;
							num2 = 302;
							continue;
						case 310:
							goto IL_27DC;
						case 311:
							num2 = 177;
							continue;
						case 312:
							if (c2 == '<')
							{
								num2 = 251;
								continue;
							}
							goto IL_1584;
						case 313:
						{
							int num19 = num9;
							num2 = 249;
							continue;
						}
						case 314:
							if (num3 == 1)
							{
								num2 = 168;
								continue;
							}
							goto IL_0E1A;
						case 315:
						{
							float num24;
							if (num24 != 0f)
							{
								num2 = 71;
								continue;
							}
							goto IL_2253;
						}
						case 316:
							goto IL_291C;
						case 317:
							if (A_0[num6 - 1] == 92)
							{
								num2 = 319;
								continue;
							}
							goto IL_18BD;
						case 318:
							if (A_0[num6 + 2] != 91)
							{
								num2 = 85;
								continue;
							}
							goto IL_0AA1;
						case 319:
						{
							char c11 = '\r';
							int num30 = (int)c11;
							text += spr\u1B78.ᜂ[num30];
							num2 = 214;
							continue;
						}
						case 320:
							if (text6 == "")
							{
								num2 = 235;
								continue;
							}
							goto IL_26F7;
						case 321:
							if (A_0[num6 + 1] == 68)
							{
								num2 = 311;
								continue;
							}
							goto IL_1929;
						case 322:
							goto IL_12C8;
						case 323:
							goto IL_17F8;
						case 324:
							if (num31 >= spr\u1B78.ᜀ - 1)
							{
								num2 = 47;
								continue;
							}
							array[num31] = array[num31 + 1];
							num31++;
							num2 = 75;
							continue;
						case 325:
							goto IL_0EB2;
						case 326:
							goto IL_19C6;
						case 327:
							if (num3 == 1)
							{
								num2 = 191;
								continue;
							}
							goto IL_0B6E;
						case 328:
						{
							string text19;
							if (text19.IndexOf(PdfNamedAction.b("⩽쩿", num)) != -1)
							{
								num2 = 336;
								continue;
							}
							goto IL_1CCD;
						}
						case 329:
							goto IL_2669;
						case 330:
							num2 = 147;
							continue;
						case 331:
							goto IL_1403;
						case 332:
						{
							char c12 = '\r';
							int num32 = (int)c12;
							text += spr\u1B78.ᜂ[num32];
							num2 = 155;
							continue;
						}
						case 333:
							text += PdfNamedAction.b("幽", num);
							num2 = 180;
							continue;
						case 334:
							if (flag)
							{
								num2 = 261;
								continue;
							}
							goto IL_1CCD;
						case 335:
							goto IL_1691;
						case 336:
							goto IL_26B6;
						case 337:
							goto IL_1FA1;
						case 338:
						{
							char c9;
							if (c9 == '>')
							{
								num2 = 126;
								continue;
							}
							goto IL_21C0;
						}
						case 339:
							if (A_0[num6 - 1] == 32)
							{
								num2 = 343;
								continue;
							}
							goto IL_10B1;
						case 340:
							goto IL_088A;
						case 341:
							num2 = 159;
							continue;
						case 342:
						{
							long num8;
							if (num8 < 5000L)
							{
								num2 = 52;
								continue;
							}
							goto IL_1372;
						}
						case 343:
						{
							string text17 = string.Empty;
							string text18 = string.Empty;
							int num12 = array.Length - 2;
							num2 = 326;
							continue;
						}
						case 344:
							if (flag2 = true)
							{
								num2 = 171;
								continue;
							}
							goto IL_145C;
						case 345:
							if (A_0[num6] == 84)
							{
								num2 = 157;
								continue;
							}
							goto IL_1691;
						case 346:
						{
							string text17;
							num22 = Convert.ToSingle(text17);
							bool flag9 = false;
							num2 = 5;
							continue;
						}
						case 347:
							text2 = text3;
							num2 = 282;
							continue;
						case 348:
							goto IL_1691;
						}
						break;
						IL_06D3:
						num2 = 163;
						continue;
						IL_072B:
						num2 = 324;
						continue;
						IL_0780:
						num2 = 139;
						continue;
						IL_07D0:
						num2 = 272;
						continue;
						IL_088A:
						num2 = 4;
						continue;
						IL_0AA1:
						text += Environment.NewLine;
						num2 = 230;
						continue;
						IL_0B03:
						num2 = 287;
						continue;
						IL_0B6E:
						num2 = 89;
						continue;
						IL_0C53:
						num2 = 106;
						continue;
						IL_0D1E:
						flag5 = false;
						text5 = string.Empty;
						num2 = 297;
						continue;
						IL_0D39:
						num2 = 15;
						continue;
						IL_0D5F:
						num2 = 242;
						continue;
						IL_0D87:
						num2 = 54;
						continue;
						IL_0E1A:
						num2 = 150;
						continue;
						IL_0EB2:
						num2 = 278;
						continue;
						IL_0FFC:
						num2 = 31;
						continue;
						IL_10B1:
						array2 = new string[]
						{
							PdfNamedAction.b("好", num),
							PdfNamedAction.b("⩽ꩿ", num),
							PdfNamedAction.b("屽", num)
						};
						num2 = 111;
						continue;
						IL_11D6:
						text2 = text3;
						num2 = 175;
						continue;
						IL_1296:
						text += Environment.NewLine;
						num2 = 325;
						continue;
						IL_12B3:
						num22 = num25;
						num2 = 184;
						continue;
						IL_12C8:
						array2 = new string[]
						{
							PdfNamedAction.b("⩽쑿", num),
							PdfNamedAction.b("⩽\ue47f", num)
						};
						num2 = 260;
						continue;
						IL_1349:
						num2 = 290;
						continue;
						IL_1372:
						num17++;
						num2 = 271;
						continue;
						IL_1386:
						num2 = 289;
						continue;
						IL_13DF:
						num2 = 178;
						continue;
						IL_1403:
						flag2 = true;
						num2 = 99;
						continue;
						IL_145C:
						num2 = 148;
						continue;
						IL_14D1:
						num21++;
						num2 = 64;
						continue;
						IL_1584:
						num2 = 229;
						continue;
						IL_1655:
						text += c2.ToString();
						num2 = 303;
						continue;
						IL_1691:
						num2 = 59;
						continue;
						IL_16B5:
						num2 = 108;
						continue;
						IL_1724:
						num2 = 36;
						continue;
						IL_176E:
						num9++;
						num2 = 308;
						continue;
						IL_17F8:
						num2 = 241;
						continue;
						IL_1842:
						num2 = 162;
						continue;
						IL_1885:
						text3 = text;
						num2 = 13;
						continue;
						IL_18BD:
						text += c2.ToString();
						num2 = 82;
						continue;
						IL_1929:
						num2 = 114;
						continue;
						IL_19C6:
						num2 = 66;
						continue;
						IL_1AA8:
						num2 = 18;
						continue;
						IL_1B1F:
						num2 = 115;
						continue;
						IL_1CCD:
						num31 = 0;
						num2 = 294;
						continue;
						IL_1CE1:
						num2 = 334;
						continue;
						IL_1FA1:
						num2 = 35;
						continue;
						IL_2017:
						num2 = 197;
						continue;
						IL_20C9:
						num2 = 166;
						continue;
						IL_211D:
						num6++;
						num2 = 208;
						continue;
						IL_2181:
						num15 = num6;
						num2 = 240;
						continue;
						IL_21C0:
						num15++;
						num2 = 140;
						continue;
						IL_2253:
						num22 = num23;
						num2 = 37;
						continue;
						IL_2268:
						num2 = 312;
						continue;
						IL_2372:
						text8 = empty;
						text6 = text7;
						num2 = 348;
						continue;
						IL_2402:
						num2 = 246;
						continue;
						IL_2478:
						num2 = 174;
						continue;
						IL_24E4:
						num2 = 164;
						continue;
						IL_259F:
						num2 = 22;
						continue;
						IL_2669:
						flag3 = false;
						num2 = 146;
						continue;
						IL_26B6:
						flag4 = true;
						num3 = 1;
						num2 = 60;
						continue;
						IL_26F7:
						num2 = 209;
						continue;
						IL_2725:
						text10 = string.Empty;
						string empty2 = string.Empty;
						num7 = num6 - 2;
						num2 = 231;
						continue;
						IL_2749:
						num2 = 245;
						continue;
						IL_27DC:
						num2 = 104;
					}
				}
				IL_291C:
				return text9;
			}
			catch
			{
				return PdfNamedAction.b("幽", num);
			}
			IL_2931:
			return PdfNamedAction.b("幽", num);
			IL_2960:
			goto IL_2931;
		}
		}
	}

	// Token: 0x06004C17 RID: 19479 RVA: 0x003CAB78 File Offset: 0x003C9B78
	internal static string ᜀ(byte[] A_0, bool A_1)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0.Length == 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_007B;
				case 1:
					num2 = 0;
					continue;
				case 2:
					goto IL_1505;
				}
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
					if (A_0 == null)
					{
						goto IL_14D6;
					}
					num2 = 1;
					break;
				}
			}
			try
			{
				IL_007B:
				string text11;
				for (;;)
				{
					string text = string.Empty;
					bool flag = false;
					string text2 = null;
					string text3 = null;
					string text4 = null;
					bool flag2 = false;
					int num3 = 0;
					char[] array = new char[spr\u1B78.ᜀ];
					int num4 = 0;
					num2 = 154;
					for (;;)
					{
						string[] array2;
						float num5;
						int num6;
						string text7;
						string[] array5;
						int num9;
						int num11;
						float num12;
						float num16;
						switch (num2)
						{
						case 0:
							if (flag)
							{
								num2 = 50;
								continue;
							}
							goto IL_10A8;
						case 1:
							if (spr\u1B78.ᜀ(array2, array))
							{
								num2 = 60;
								continue;
							}
							num2 = 30;
							continue;
						case 2:
						{
							bool flag3 = false;
							string text5 = string.Empty;
							num5 = 0f;
							bool flag4 = true;
							num6 = 0;
							num2 = 112;
							continue;
						}
						case 3:
							goto IL_0513;
						case 4:
							goto IL_1475;
						case 5:
							if (A_0[num6 + 2] == 10)
							{
								num2 = 134;
								continue;
							}
							goto IL_0CC6;
						case 6:
							num2 = 95;
							continue;
						case 7:
							if (A_0[num6] == 84)
							{
								num2 = 73;
								continue;
							}
							goto IL_0B53;
						case 8:
							goto IL_10A8;
						case 9:
							if (num3 == 1)
							{
								num2 = 10;
								continue;
							}
							goto IL_079B;
						case 10:
							num2 = 126;
							continue;
						case 11:
							if (text2 == null)
							{
								num2 = 108;
								continue;
							}
							goto IL_0AFE;
						case 12:
							num2 = 52;
							continue;
						case 13:
							num2 = 165;
							continue;
						case 14:
							text2 = text3;
							num2 = 143;
							continue;
						case 15:
							num2 = 22;
							continue;
						case 16:
							flag2 = true;
							num2 = 23;
							continue;
						case 17:
							num2 = 63;
							continue;
						case 18:
							text = text.Remove(text.Length - 1, 1);
							num2 = 69;
							continue;
						case 19:
							goto IL_10A8;
						case 20:
							if (!flag2)
							{
								num2 = 16;
								continue;
							}
							goto IL_1254;
						case 21:
						{
							string text6;
							num5 = Convert.ToSingle(text6);
							bool flag4 = false;
							num2 = 77;
							continue;
						}
						case 22:
						{
							char c;
							if (c > '~')
							{
								num2 = 125;
								continue;
							}
							goto IL_0513;
						}
						case 23:
							goto IL_10A8;
						case 24:
						{
							if (A_0[num6 - 1] == 10)
							{
								num2 = 136;
								continue;
							}
							string[] array3 = new string[]
							{
								PdfNamedAction.b("ꦍ", num),
								PdfNamedAction.b("\uda8d몏", num),
								PdfNamedAction.b("겍", num)
							};
							num2 = 28;
							continue;
						}
						case 25:
							text += Environment.NewLine;
							num2 = 59;
							continue;
						case 26:
						{
							char c2;
							if (c2 != ' ')
							{
								num2 = 38;
								continue;
							}
							goto IL_0762;
						}
						case 27:
							num3 = 1;
							num2 = 98;
							continue;
						case 28:
						{
							string[] array3;
							if (spr\u1B78.ᜀ(array3, array))
							{
								num2 = 135;
								continue;
							}
							string[] array4 = new string[] { PdfNamedAction.b("\uda8d摒", num) };
							num2 = 114;
							continue;
						}
						case 29:
							if (A_0[num6 + 1] == 109)
							{
								num2 = 163;
								continue;
							}
							goto IL_0CC6;
						case 30:
							if (A_0[num6] == 84)
							{
								num2 = 144;
								continue;
							}
							goto IL_0CC6;
						case 31:
							goto IL_1123;
						case 32:
							if (A_0[num6 - 1] == 32)
							{
								num2 = 85;
								continue;
							}
							goto IL_0CC6;
						case 33:
							goto IL_0F09;
						case 34:
							if (num3 == 0)
							{
								num2 = 145;
								continue;
							}
							goto IL_0A84;
						case 35:
							goto IL_0F09;
						case 36:
						{
							int num7;
							if (num7 < 0)
							{
								num2 = 74;
								continue;
							}
							char c2 = array[num7];
							num2 = 26;
							continue;
						}
						case 37:
							if (num4 >= spr\u1B78.ᜀ)
							{
								num2 = 2;
								continue;
							}
							array[num4] = ' ';
							num4++;
							num2 = 40;
							continue;
						case 38:
						{
							char c2;
							text7 += c2;
							num2 = 80;
							continue;
						}
						case 39:
							num2 = 20;
							continue;
						case 40:
							goto IL_0F89;
						case 41:
							goto IL_1084;
						case 42:
							if (!spr\u1B78.ᜀ(array5, array))
							{
								num2 = 167;
								continue;
							}
							goto IL_0ECE;
						case 43:
							if (A_0[num6] == 84)
							{
								num2 = 79;
								continue;
							}
							goto IL_11EB;
						case 44:
							text += Environment.NewLine;
							num2 = 4;
							continue;
						case 45:
						{
							string text5;
							char c;
							text5 += c.ToString();
							ulong num8 = Convert.ToUInt64(text5.ToString(), 16);
							text += Convert.ToChar(num8).ToString();
							bool flag3 = false;
							text5 = string.Empty;
							num2 = 151;
							continue;
						}
						case 46:
							goto IL_1451;
						case 47:
						{
							string[] array6 = new string[] { PdfNamedAction.b("첍쒏", num) };
							num2 = 148;
							continue;
						}
						case 48:
						{
							char c;
							if (c == '<')
							{
								num2 = 117;
								continue;
							}
							goto IL_09D5;
						}
						case 49:
							if (num9 >= spr\u1B78.ᜀ - 1)
							{
								num2 = 166;
								continue;
							}
							array[num9] = array[num9 + 1];
							num9++;
							num2 = 87;
							continue;
						case 50:
							num2 = 160;
							continue;
						case 51:
							if (A_0[num6 - 1] == 32)
							{
								num2 = 162;
								continue;
							}
							goto IL_0814;
						case 52:
							if (!flag2)
							{
								num2 = 27;
								continue;
							}
							goto IL_09D5;
						case 53:
							goto IL_10FE;
						case 54:
							goto IL_0969;
						case 55:
							if (A_0[num6 + 1] == 68)
							{
								num2 = 118;
								continue;
							}
							goto IL_0814;
						case 56:
						{
							int num10;
							num10--;
							num2 = 113;
							continue;
						}
						case 57:
							if (A_0[num6 - 1] == 41)
							{
								num2 = 119;
								continue;
							}
							goto IL_148A;
						case 58:
						{
							if (num11 < 0)
							{
								num2 = 123;
								continue;
							}
							string text8;
							text8 += text7[num11];
							num11--;
							num2 = 83;
							continue;
						}
						case 59:
							goto IL_0CC6;
						case 60:
							text += Environment.NewLine;
							num2 = 99;
							continue;
						case 61:
							if (num3 == 0)
							{
								num2 = 89;
								continue;
							}
							goto IL_0ECE;
						case 62:
							if (A_0[num6 + 1] == 100)
							{
								num2 = 137;
								continue;
							}
							goto IL_11EB;
						case 63:
							if (num12 != 0f)
							{
								num2 = 158;
								continue;
							}
							goto IL_0C49;
						case 64:
						{
							string text8;
							num5 = Convert.ToSingle(text8);
							bool flag4 = false;
							num2 = 133;
							continue;
						}
						case 65:
						{
							string[] array7;
							if (spr\u1B78.ᜀ(array7, array))
							{
								num2 = 129;
								continue;
							}
							goto IL_0A84;
						}
						case 66:
							num3 = 0;
							text += PdfNamedAction.b("꺍", num);
							num2 = 100;
							continue;
						case 67:
							if (num3 == 1)
							{
								num2 = 71;
								continue;
							}
							goto IL_10A8;
						case 68:
							flag = true;
							num2 = 109;
							continue;
						case 69:
							goto IL_0B53;
						case 70:
						{
							int num13;
							if (num13 < 0)
							{
								num2 = 110;
								continue;
							}
							string text6;
							string text9;
							text6 += text9[num13];
							num13--;
							num2 = 124;
							continue;
						}
						case 71:
							num2 = 104;
							continue;
						case 72:
							goto IL_0C49;
						case 73:
							num2 = 84;
							continue;
						case 74:
							goto IL_08DB;
						case 75:
						{
							string text9;
							char c3;
							text9 += c3;
							num2 = 56;
							continue;
						}
						case 76:
							goto IL_1084;
						case 77:
							goto IL_0CC6;
						case 78:
						{
							char c;
							if (c == '>')
							{
								num2 = 102;
								continue;
							}
							goto IL_079B;
						}
						case 79:
							num2 = 62;
							continue;
						case 80:
						{
							int num7;
							num7--;
							num2 = 35;
							continue;
						}
						case 81:
							if (text.Length > 0)
							{
								num2 = 13;
								continue;
							}
							goto IL_0CC6;
						case 82:
							goto IL_14C1;
						case 83:
							goto IL_10FE;
						case 84:
							if (A_0[num6 + 1] == 109)
							{
								num2 = 164;
								continue;
							}
							goto IL_0B53;
						case 85:
							num2 = 5;
							continue;
						case 86:
							try
							{
								for (;;)
								{
									string text10 = text3.Substring(text2.Length, text3.Length - text2.Length);
									text10 = text10.Trim(new char[] { '\r' });
									text10 = text10.Trim(new char[] { '\n' });
									text10 = text10.Trim(new char[] { ' ' });
									num2 = 10;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											if (text10.Length > 0)
											{
												num2 = 2;
												continue;
											}
											goto IL_06BF;
										case 1:
											if (text.Length > 0)
											{
												num2 = 7;
												continue;
											}
											goto IL_070E;
										case 2:
											text = text.Substring(0, text.Length - text10.Length - 1);
											num2 = 5;
											continue;
										case 3:
											goto IL_0757;
										case 4:
											goto IL_0747;
										case 5:
											goto IL_06BF;
										case 6:
											if (text[text.Length - 1] != '\n')
											{
												num2 = 11;
												continue;
											}
											goto IL_070E;
										case 7:
											num2 = 6;
											continue;
										case 8:
											goto IL_070E;
										case 9:
											num2 = 0;
											continue;
										case 10:
											if (text10 == text4)
											{
												num2 = 9;
												continue;
											}
											goto IL_0747;
										case 11:
											text += Environment.NewLine;
											num2 = 8;
											continue;
										}
										break;
										IL_06BF:
										num2 = 1;
										continue;
										IL_070E:
										text3 = text;
										num2 = 4;
										continue;
										IL_0747:
										text4 = text10;
										num2 = 3;
									}
								}
								IL_0757:
								goto IL_0FDC;
							}
							catch (Exception)
							{
								goto IL_0FDC;
							}
							goto IL_0762;
						case 87:
							goto IL_1123;
						case 88:
							num2 = 55;
							continue;
						case 89:
							num2 = 7;
							continue;
						case 90:
							if (A_0[num6] == 84)
							{
								num2 = 88;
								continue;
							}
							goto IL_0814;
						case 91:
							goto IL_04A0;
						case 92:
						{
							char c;
							if (c >= '\u0080')
							{
								num2 = 152;
								continue;
							}
							goto IL_0969;
						}
						case 93:
							goto IL_0CC6;
						case 94:
							num2 = 155;
							continue;
						case 95:
							if (text.Length > 0)
							{
								num2 = 149;
								continue;
							}
							goto IL_0B53;
						case 96:
							if (text[text.Length - 1] == ' ')
							{
								num2 = 18;
								continue;
							}
							goto IL_0B53;
						case 97:
							goto IL_0AFE;
						case 98:
							goto IL_10A8;
						case 99:
							goto IL_0CC6;
						case 100:
							goto IL_10A8;
						case 101:
						{
							float num14;
							if (num14 != 0f)
							{
								num2 = 17;
								continue;
							}
							goto IL_0C49;
						}
						case 102:
							num2 = 9;
							continue;
						case 103:
						{
							char c;
							if (c >= ' ')
							{
								num2 = 15;
								continue;
							}
							goto IL_0429;
						}
						case 104:
						{
							char c;
							if (c == '\\')
							{
								num2 = 39;
								continue;
							}
							goto IL_1254;
						}
						case 105:
							if (text2.Length != text3.Length)
							{
								num2 = 86;
								continue;
							}
							goto IL_0FDC;
						case 106:
						{
							bool flag4;
							if (flag4)
							{
								num2 = 64;
								continue;
							}
							string text8;
							num12 = Convert.ToSingle(text8);
							float num14 = num5 - num12;
							num2 = 101;
							continue;
						}
						case 107:
							if (A_0[num6 + 2] == 10)
							{
								num2 = 6;
								continue;
							}
							goto IL_0B53;
						case 108:
							text2 = PdfNamedAction.b("꺍", num);
							num2 = 97;
							continue;
						case 109:
							goto IL_13B9;
						case 110:
							num2 = 41;
							continue;
						case 111:
							goto IL_0CC6;
						case 112:
							goto IL_1451;
						case 113:
							goto IL_04A0;
						case 114:
						{
							string[] array4;
							if (spr\u1B78.ᜀ(array4, array))
							{
								num2 = 147;
								continue;
							}
							goto IL_0ECE;
						}
						case 115:
							goto IL_0ECE;
						case 116:
							if (A_0[num6 - 1] == 32)
							{
								num2 = 122;
								continue;
							}
							goto IL_11EB;
						case 117:
							num2 = 142;
							continue;
						case 118:
							num2 = 51;
							continue;
						case 119:
							num2 = 81;
							continue;
						case 120:
						{
							int num10;
							if (num10 < 0)
							{
								num2 = 76;
								continue;
							}
							char c3 = array[num10];
							num2 = 130;
							continue;
						}
						case 121:
						{
							float num15;
							if (num15 != 0f)
							{
								num2 = 94;
								continue;
							}
							goto IL_1475;
						}
						case 122:
						{
							string text8 = string.Empty;
							text7 = string.Empty;
							int num7 = array.Length - 2;
							num2 = 33;
							continue;
						}
						case 123:
							num2 = 128;
							continue;
						case 124:
							goto IL_04C5;
						case 125:
							goto IL_0429;
						case 126:
							if (!flag2)
							{
								num2 = 66;
								continue;
							}
							goto IL_079B;
						case 127:
							if (!text.EndsWith(Environment.NewLine))
							{
								num2 = 156;
								continue;
							}
							goto IL_0ECE;
						case 128:
							goto IL_08DB;
						case 129:
							flag = false;
							text += PdfNamedAction.b("꺍", num);
							num2 = 8;
							continue;
						case 130:
						{
							char c3;
							if (c3 != ' ')
							{
								num2 = 75;
								continue;
							}
							string text9;
							int num13 = text9.Length - 1;
							num2 = 139;
							continue;
						}
						case 131:
						{
							char c;
							if (c < 'ÿ')
							{
								num2 = 3;
								continue;
							}
							goto IL_0969;
						}
						case 132:
						{
							if (num6 >= A_0.Length)
							{
								num2 = 138;
								continue;
							}
							char c = (char)A_0[num6];
							num2 = 0;
							continue;
						}
						case 133:
							goto IL_0CC6;
						case 134:
							text += Environment.NewLine;
							num2 = 141;
							continue;
						case 135:
							text += Environment.NewLine;
							num2 = 159;
							continue;
						case 136:
							num2 = 127;
							continue;
						case 137:
							num2 = 116;
							continue;
						case 138:
							text11 = text;
							num2 = 82;
							continue;
						case 139:
							goto IL_04C5;
						case 140:
							if (text2 == PdfNamedAction.b("꺍", num))
							{
								num2 = 14;
								continue;
							}
							goto IL_0D0F;
						case 141:
							goto IL_0CC6;
						case 142:
							if (num3 == 0)
							{
								num2 = 12;
								continue;
							}
							goto IL_09D5;
						case 143:
							goto IL_0D0F;
						case 144:
							num2 = 29;
							continue;
						case 145:
						{
							string[] array7 = new string[] { PdfNamedAction.b("쮍쒏", num) };
							num2 = 65;
							continue;
						}
						case 146:
							goto IL_0ECE;
						case 147:
							text += string.Empty;
							num2 = 146;
							continue;
						case 148:
						{
							string[] array6;
							if (spr\u1B78.ᜀ(array6, array))
							{
								num2 = 68;
								continue;
							}
							goto IL_13B9;
						}
						case 149:
							num2 = 96;
							continue;
						case 150:
							if (!flag)
							{
								num2 = 47;
								continue;
							}
							goto IL_13B9;
						case 151:
							goto IL_0969;
						case 152:
							num2 = 131;
							continue;
						case 153:
						{
							bool flag3;
							if (flag3)
							{
								num2 = 45;
								continue;
							}
							string text5;
							char c;
							text5 += c.ToString();
							flag3 = true;
							num2 = 54;
							continue;
						}
						case 154:
							goto IL_0F89;
						case 155:
							if (num16 != 0f)
							{
								num2 = 44;
								continue;
							}
							goto IL_1475;
						case 156:
							num2 = 11;
							continue;
						case 157:
							num2 = 57;
							continue;
						case 158:
							text += Environment.NewLine;
							num2 = 72;
							continue;
						case 159:
							goto IL_0ECE;
						case 160:
							if (A_0[num6] == 39)
							{
								num2 = 157;
								continue;
							}
							goto IL_148A;
						case 161:
						{
							bool flag4;
							if (flag4)
							{
								num2 = 21;
								continue;
							}
							string text6;
							num16 = Convert.ToSingle(text6);
							float num15 = num5 - num16;
							num2 = 121;
							continue;
						}
						case 162:
						{
							string text6 = string.Empty;
							string text9 = string.Empty;
							int num10 = array.Length - 2;
							num2 = 91;
							continue;
						}
						case 163:
							num2 = 32;
							continue;
						case 164:
							num2 = 107;
							continue;
						case 165:
							if (text[text.Length - 1] != '\n')
							{
								num2 = 25;
								continue;
							}
							goto IL_0CC6;
						case 166:
						{
							char c;
							array[spr\u1B78.ᜀ - 1] = c;
							num2 = 150;
							continue;
						}
						case 167:
							num2 = 24;
							continue;
						}
						break;
						IL_0429:
						num2 = 92;
						continue;
						IL_04A0:
						num2 = 120;
						continue;
						IL_04C5:
						num2 = 70;
						continue;
						IL_0513:
						num2 = 153;
						continue;
						IL_0762:
						num11 = text7.Length - 1;
						num2 = 53;
						continue;
						IL_079B:
						num2 = 67;
						continue;
						IL_0814:
						num2 = 43;
						continue;
						IL_08DB:
						num2 = 106;
						continue;
						IL_0969:
						flag2 = false;
						num2 = 19;
						continue;
						IL_09D5:
						num2 = 78;
						continue;
						IL_0A84:
						num2 = 48;
						continue;
						IL_0AFE:
						text3 = text;
						num2 = 140;
						continue;
						IL_0B53:
						array5 = new string[]
						{
							PdfNamedAction.b("\uda8d풏", num),
							PdfNamedAction.b("\uda8d\uf48f", num)
						};
						num2 = 42;
						continue;
						IL_0C49:
						num5 = num12;
						num2 = 111;
						continue;
						IL_0CC6:
						num2 = 61;
						continue;
						IL_0D0F:
						num2 = 105;
						continue;
						IL_0ECE:
						num2 = 34;
						continue;
						IL_0F09:
						num2 = 36;
						continue;
						IL_0F89:
						num2 = 37;
						continue;
						IL_0FDC:
						text2 = text3;
						num2 = 115;
						continue;
						IL_1084:
						num2 = 161;
						continue;
						IL_10A8:
						num9 = 0;
						num2 = 31;
						continue;
						IL_10FE:
						num2 = 58;
						continue;
						IL_1123:
						num2 = 49;
						continue;
						IL_11EB:
						array2 = new string[]
						{
							PdfNamedAction.b("ꦍ", num),
							PdfNamedAction.b("\uda8d몏", num),
							PdfNamedAction.b("겍", num)
						};
						num2 = 1;
						continue;
						IL_1254:
						num2 = 103;
						continue;
						IL_13B9:
						num6++;
						num2 = 46;
						continue;
						IL_1451:
						num2 = 132;
						continue;
						IL_1475:
						num5 = num16;
						num2 = 93;
						continue;
						IL_148A:
						num2 = 90;
					}
				}
				IL_14C1:
				return text11;
			}
			catch
			{
				return PdfNamedAction.b("꺍", num);
			}
			IL_14D6:
			return PdfNamedAction.b("꺍", num);
			IL_1505:
			goto IL_14D6;
		}
		}
	}

	// Token: 0x06004C18 RID: 19480 RVA: 0x003CC0C4 File Offset: 0x003CB0C4
	public static string ᜁ(byte[] A_0, PdfPageBase A_1, List<spr\u2017> A_2, List<spr\u23E2> A_3)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2 = 48;
			string text;
			spr\u202B spr_u202B;
			for (;;)
			{
				int num3;
				spr\u1C3E spr_u1C3E2;
				int num4;
				spr\u1736 spr_u4;
				switch (num2)
				{
				case 0:
					goto IL_06B6;
				case 1:
					if (A_3[num3] is spr\u1736)
					{
						num2 = 66;
						continue;
					}
					goto IL_06B6;
				case 2:
					return text;
				case 3:
					num2 = 26;
					continue;
				case 4:
					num2 = 23;
					continue;
				case 5:
				{
					spr\u1C3E spr_u1C3E;
					if (spr_u1C3E != null)
					{
						num2 = 7;
						continue;
					}
					goto IL_06B6;
				}
				case 6:
					if (true)
					{
					}
					num2 = 34;
					continue;
				case 7:
					num2 = 21;
					continue;
				case 8:
					goto IL_0597;
				case 9:
				{
					string text2;
					if (!text2.Equals(PdfNamedAction.b("뺐잒ﲔ殺ﲘ\ue89a达춞캠캢쒤즦", num)))
					{
						num2 = 45;
						continue;
					}
					goto IL_0AA6;
				}
				case 10:
				{
					spr\u1C3E spr_u1C3E;
					spr_u1C3E.\u1714();
					Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator = spr_u1C3E.\u1714().GetEnumerator();
					num2 = 58;
					continue;
				}
				case 11:
					goto IL_05C1;
				case 12:
					if (spr_u1C3E2.ᜆ(PdfNamedAction.b("얐ﲒ삔練\uf098\uf89a\uf29cﮞ쒠", num)))
					{
						num2 = 27;
						continue;
					}
					goto IL_0AA6;
				case 13:
				{
					string text3 = spr_u1C3E2.ᜈ(PdfNamedAction.b("풐ﶒ\uf694\uf896ﶘ\uf29a\uf39c\uf89e", num)).ToString();
					num2 = 71;
					continue;
				}
				case 14:
					if (spr_u1C3E2.ᜆ(PdfNamedAction.b("\udf90\uf292\uf894\uf296", num)))
					{
						num2 = 78;
						continue;
					}
					goto IL_05C1;
				case 15:
					spr_u202B = (A_1 as PdfPageWidget).Document.CrossTable;
					num2 = 68;
					continue;
				case 16:
				{
					string text2;
					if (!text2.Equals(PdfNamedAction.b("뺐잒ﲔ殺ﲘ\ue89a난횞햠슢즤캦쪨", num)))
					{
						num2 = 60;
						continue;
					}
					goto IL_0AA6;
				}
				case 17:
					if (spr_u1C3E2.ᜈ(PdfNamedAction.b("슐\ue692\uf794\ue396\ue098\ueb9a\uf89c", num)).ToString() == PdfNamedAction.b("뺐잒\uec94\ue796ﲘꮚ", num))
					{
						num2 = 75;
						continue;
					}
					num2 = 12;
					continue;
				case 18:
					num4 = 0;
					num2 = 8;
					continue;
				case 19:
					if (num3 >= A_2.Count)
					{
						num2 = 18;
						continue;
					}
					num2 = 1;
					continue;
				case 20:
				{
					string text2;
					if (!text2.Equals(PdfNamedAction.b("뺐킒杖\ue296\ueb98\uf29a\uf89c\ued9e뎂\ue1a2쪤쮦춨", num)))
					{
						num2 = 53;
						continue;
					}
					goto IL_0AA6;
				}
				case 21:
				{
					spr\u1C3E spr_u1C3E;
					if (spr_u1C3E.ᜆ(PdfNamedAction.b("햐朗\uf394\uf196ﲘ\ue99a\uf89c\uf19e슠욢횤", num)))
					{
						num2 = 10;
						continue;
					}
					goto IL_06B6;
				}
				case 22:
					goto IL_03D5;
				case 23:
				{
					string text2;
					if (text2.Equals(PdfNamedAction.b("뺐즒\uf494\ue796ﾘ\udf9a\uf49c\uf19e욠솢쒤펦\udaa8", num)))
					{
						num2 = 33;
						continue;
					}
					num2 = 57;
					continue;
				}
				case 24:
					num2 = 31;
					continue;
				case 25:
					num2 = 20;
					continue;
				case 26:
					if (!(spr_u1C3E2.ᜈ(PdfNamedAction.b("얐ﲒ삔練\uf098\uf89a\uf29cﮞ쒠", num)).ToString() == PdfNamedAction.b("뺐\uda92\uf194\uf296\uf798\uef9a\uf49c\ueb9e\ud8a0躢\ueda4", num)))
					{
						num2 = 55;
						continue;
					}
					goto IL_0B09;
				case 27:
					num2 = 9;
					continue;
				case 28:
					num2 = 41;
					continue;
				case 29:
					if (A_1 is PdfPageWidget)
					{
						num2 = 15;
						continue;
					}
					num2 = 62;
					continue;
				case 30:
				{
					string text2;
					if (!text2.Equals(PdfNamedAction.b("뺐잒ﲔ殺ﲘ\ue89a达\udd9e캠쾢솤\ueea6\udda8쪪솬욮튰", num)))
					{
						num2 = 47;
						continue;
					}
					goto IL_0AA6;
				}
				case 31:
				{
					string text2;
					if (!text2.Equals(PdfNamedAction.b("뺐킒杖\ue296\ueb98\uf29a\uf89c\ued9e", num)))
					{
						num2 = 25;
						continue;
					}
					goto IL_0AA6;
				}
				case 32:
				{
					spr\u1736 spr_u = A_3[num4] as spr\u1736;
					spr_u1C3E2 = spr_u202B.ᜄ(spr_u) as spr\u1C3E;
					string text2 = string.Empty;
					num2 = 69;
					continue;
				}
				case 33:
					goto IL_0709;
				case 34:
				{
					string text2;
					if (!text2.Equals(PdfNamedAction.b("뺐킒杖\ue296\ueb98\uf29a\uf89c\ued9e뎂\ue1a2쪤쮦춨\ue4aa쾬쎮\ud8b0슲살튶", num)))
					{
						num2 = 39;
						continue;
					}
					goto IL_0AA6;
				}
				case 35:
					goto IL_0857;
				case 36:
				{
					string text2;
					if (!text2.Equals(PdfNamedAction.b("뺐삒\uec94殺ﮘ\uf49a\uf19c", num)))
					{
						num2 = 4;
						continue;
					}
					goto IL_0AA6;
				}
				case 37:
					goto IL_0AAF;
				case 38:
					if (num4 >= A_2.Count)
					{
						num2 = 2;
						continue;
					}
					num2 = 67;
					continue;
				case 39:
					num2 = 36;
					continue;
				case 40:
					if (spr_u1C3E2.ᜆ(PdfNamedAction.b("얐ﲒ삔練\uf098\uf89a\uf29cﮞ쒠", num)))
					{
						num2 = 70;
						continue;
					}
					goto IL_0A2B;
				case 41:
				{
					spr\u1C3E spr_u1C3E3;
					if (spr_u1C3E3.ᜆ(PdfNamedAction.b("풐ﶒ\uf694\uf896ﶘ\uf29a\uf39c\uf89e", num)))
					{
						goto IL_0A95;
					}
					goto IL_06B6;
				}
				case 42:
					goto IL_0857;
				case 43:
					num2 = 51;
					continue;
				case 44:
				{
					string text2;
					if (!text2.Equals(PdfNamedAction.b("뺐킒杖\ue296\ueb98\uf29a\uf89c\ued9e뎂\ueca2잤쮦삨\udaaa\ud8ac쪮", num)))
					{
						num2 = 6;
						continue;
					}
					goto IL_0AA6;
				}
				case 45:
					num2 = 52;
					continue;
				case 46:
					spr_u202B = A_1.Document.CrossTable;
					num2 = 37;
					continue;
				case 47:
					num2 = 77;
					continue;
				case 49:
				{
					spr\u1C3E spr_u1C3E3;
					if (spr_u1C3E3.ᜈ(PdfNamedAction.b("슐\ue692\uf794\ue396\ue098\ueb9a\uf89c", num)).ToString() != PdfNamedAction.b("뺐잒\uec94\ue796ﲘꢚ", num))
					{
						num2 = 28;
						continue;
					}
					goto IL_06B6;
				}
				case 50:
				{
					string text2 = spr_u1C3E2.ᜈ(PdfNamedAction.b("펐\uf292\ue694\uf296\udf98\uf49a\uf39c\ueb9e", num)).ToString();
					num2 = 11;
					continue;
				}
				case 51:
				{
					string text2;
					if (!text2.Equals(PdfNamedAction.b("뺐\udb92\uf094ﮖ\uef98ﺚ\ue99c\uf69e슠슢랆\ue8a6쮨잪쒬\udeae쒰횲", num)))
					{
						num2 = 79;
						continue;
					}
					goto IL_0AA6;
				}
				case 52:
				{
					string text2;
					if (!text2.Equals(PdfNamedAction.b("뺐잒ﲔ殺ﲘ\ue89a난\udd9e캠쾢솤", num)))
					{
						num2 = 65;
						continue;
					}
					goto IL_0AA6;
				}
				case 53:
					num2 = 44;
					continue;
				case 54:
					goto IL_05C1;
				case 55:
					goto IL_09C2;
				case 56:
					num2 = 76;
					continue;
				case 57:
					if (spr_u1C3E2.ᜆ(PdfNamedAction.b("풐ﶒ\uf694\uf896ﶘ\uf29a\uf39c\uf89e", num)))
					{
						num2 = 22;
						continue;
					}
					num2 = 40;
					continue;
				case 58:
				{
					List<string> list;
					try
					{
						num2 = 2;
						for (;;)
						{
							int num5;
							string text4;
							switch (num2)
							{
							case 0:
							{
								int num6;
								if (num5 >= num6)
								{
									num2 = 6;
									continue;
								}
								num2 = 10;
								continue;
							}
							case 1:
							{
								KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
								spr\u2077 spr_u2 = spr_u202B.ᜄ(keyValuePair.Value) as spr\u2077;
								int num6 = spr_u2.ᜈ();
								num5 = 0;
								num2 = 11;
								continue;
							}
							case 3:
								goto IL_03C2;
							case 4:
								goto IL_0396;
							case 5:
								goto IL_0396;
							case 7:
							{
								spr\u2077 spr_u2;
								spr\u22BC spr_u22BC = spr_u2.ᜂ(num5) as spr\u22BC;
								text4 = spr_u22BC.ᜀ().ToString();
								num2 = 4;
								continue;
							}
							case 8:
							{
								KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
								if (keyValuePair.Key.ᜅ().Equals(PdfNamedAction.b("햐朗\uf394\uf196ﲘ\ue99a\uf89c\uf19e슠욢횤", num)))
								{
									num2 = 1;
									continue;
								}
								break;
							}
							case 9:
							{
								Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num2 = 12;
									continue;
								}
								KeyValuePair<spr\u2017, spr\u23E2> keyValuePair = enumerator.Current;
								num2 = 8;
								continue;
							}
							case 10:
							{
								spr\u2077 spr_u2;
								if (spr_u2.ᜂ(num5) is spr\u22BC)
								{
									num2 = 7;
									continue;
								}
								text4 = spr\u1B78.ᜀ(spr_u2.ᜂ(num5).ToString().Trim(new char[] { '/' }));
								num2 = 5;
								continue;
							}
							case 11:
								goto IL_0303;
							case 12:
								num2 = 3;
								continue;
							case 13:
								goto IL_0303;
							}
							goto IL_023B;
							IL_0303:
							num2 = 0;
							continue;
							IL_0326:
							num2 = 9;
							continue;
							IL_023B:
							goto IL_0326;
							IL_0396:
							list.Add(text4);
							num5++;
							num2 = 13;
						}
						IL_03C2:
						goto IL_054D;
					}
					finally
					{
						Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					goto IL_03D5;
					IL_054D:
					spr\u1B78.ᜁ.Add(A_2[num3].ToString().Trim(new char[] { '/' }), list);
					num2 = 0;
					continue;
				}
				case 59:
					goto IL_0BAE;
				case 60:
					num2 = 30;
					continue;
				case 61:
				{
					spr\u1C3E spr_u1C3E3;
					spr\u1736 spr_u3 = spr_u1C3E3.ᜈ(PdfNamedAction.b("풐ﶒ\uf694\uf896ﶘ\uf29a\uf39c\uf89e", num)) as spr\u1736;
					spr\u1C3E spr_u1C3E = spr_u202B.ᜄ(spr_u3) as spr\u1C3E;
					num2 = 5;
					continue;
				}
				case 62:
					if (A_1 != null)
					{
						num2 = 46;
						continue;
					}
					goto IL_0AAF;
				case 63:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0A95;
					default:
						if (false)
						{
						}
						if (spr\u1736.ᜁ(spr_u4, null))
						{
							num2 = 13;
							continue;
						}
						goto IL_06CB;
					}
					break;
				case 64:
				{
					string text2;
					if (!text2.Equals(PdfNamedAction.b("뺐\udb92\uf094ﮖ\uef98ﺚ\ue99c\uf69e슠슢랆\ue5a6욨잪즬\ue0ae펰\udfb2\udcb4욶첸\udeba", num)))
					{
						num2 = 24;
						continue;
					}
					goto IL_0AA6;
				}
				case 65:
					num2 = 16;
					continue;
				case 66:
				{
					spr\u1736 spr_u5 = A_3[num3] as spr\u1736;
					spr\u1C3E spr_u1C3E3 = spr_u202B.ᜄ(spr_u5) as spr\u1C3E;
					List<string> list = new List<string>();
					num2 = 49;
					continue;
				}
				case 67:
					if (A_3[num4] is spr\u1736)
					{
						num2 = 32;
						continue;
					}
					goto IL_0A2B;
				case 68:
					goto IL_0AAF;
				case 69:
					if (spr_u1C3E2.ᜆ(PdfNamedAction.b("펐\uf292\ue694\uf296\udf98\uf49a\uf39c\ueb9e", num)))
					{
						num2 = 50;
						continue;
					}
					num2 = 14;
					continue;
				case 70:
					goto IL_0511;
				case 71:
				{
					string text3;
					if (text3 == PdfNamedAction.b("뺐쒒ﲔ練\ud898\uf59a\uee9c\uf69e\ue4a0춢욤좦춨슪쎬좮", num))
					{
						num2 = 59;
						continue;
					}
					goto IL_058B;
				}
				case 72:
					if (spr_u1C3E2.ᜆ(PdfNamedAction.b("얐ﲒ삔練\uf098\uf89a\uf29cﮞ쒠", num)))
					{
						num2 = 3;
						continue;
					}
					goto IL_0B09;
				case 73:
					text = null;
					spr_u202B = new spr\u202B();
					num2 = 29;
					continue;
				case 74:
					goto IL_0597;
				case 75:
					num2 = 72;
					continue;
				case 76:
				{
					string text2;
					if (!text2.Equals(PdfNamedAction.b("뺐\udb92\uf094ﮖ\uef98ﺚ\ue99c\uf69e슠슢랆\ue5a6욨잪즬", num)))
					{
						num2 = 43;
						continue;
					}
					goto IL_0AA6;
				}
				case 77:
				{
					string text2;
					if (!text2.Equals(PdfNamedAction.b("뺐\udb92\uf094ﮖ\uef98ﺚ\ue99c\uf69e슠슢", num)))
					{
						num2 = 56;
						continue;
					}
					goto IL_0AA6;
				}
				case 78:
				{
					string text2 = spr_u1C3E2.ᜈ(PdfNamedAction.b("\udf90\uf292\uf894\uf296", num)).ToString();
					num2 = 54;
					continue;
				}
				case 79:
					num2 = 64;
					continue;
				}
				if (A_2 != null)
				{
					num2 = 73;
					continue;
				}
				goto IL_0D0A;
				IL_03D5:
				spr_u4 = spr_u1C3E2.ᜈ(PdfNamedAction.b("풐ﶒ\uf694\uf896ﶘ\uf29a\uf39c\uf89e", num)) as spr\u1736;
				num2 = 63;
				continue;
				IL_0597:
				num2 = 38;
				continue;
				IL_05C1:
				num2 = 17;
				continue;
				IL_06B6:
				num3++;
				num2 = 42;
				continue;
				IL_0857:
				num2 = 19;
				continue;
				IL_0A2B:
				num4++;
				num2 = 74;
				continue;
				IL_0A95:
				num2 = 61;
				continue;
				IL_0AAF:
				spr\u1B78.ᜁ = new Dictionary<string, List<string>>();
				num3 = 0;
				num2 = 35;
			}
			IL_0511:
			text = spr\u1B78.ᜀ(A_0, A_1, A_2, A_3);
			return text;
			IL_058B:
			text = spr\u1B78.ᜁ(A_0, A_3, A_2, spr_u202B);
			return text;
			IL_06CB:
			text = spr\u1B78.ᜀ(A_0, A_1, A_2, A_3);
			return text;
			IL_0709:
			goto IL_0AA6;
			IL_09C2:
			text = spr\u1B78.ᜀ(A_0, A_1, A_2, A_3);
			return text;
			IL_0AA6:
			text = spr\u1B78.ᜀ(A_0);
			return text;
			IL_0B09:
			text = spr\u1B78.ᜀ(A_0, A_3, A_2, spr_u202B);
			return text;
			IL_0BAE:
			text = spr\u1B78.ᜀ(A_0);
			return text;
			IL_0D0A:
			return null;
		}
		}
	}

	// Token: 0x06004C19 RID: 19481 RVA: 0x003CCDF8 File Offset: 0x003CBDF8
	internal static string ᜁ(byte[] A_0, List<spr\u23E2> A_1, List<spr\u2017> A_2, spr\u202B A_3)
	{
		int num = 17;
		int num2 = 0;
		switch (num2)
		{
		default:
		{
			string text;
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
					text = string.Empty;
					num2 = 3;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0D4B;
					case 1:
						num2 = 2;
						continue;
					case 2:
						if (true)
						{
						}
						if (A_0.Length == 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_0079;
					case 3:
						if (A_0 != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_0D14;
					}
					break;
				}
			}
			try
			{
				IL_0079:
				string text7;
				for (;;)
				{
					string text2 = string.Empty;
					bool flag = false;
					bool flag2 = false;
					int num3 = 0;
					string text3 = "";
					Encoding.Default.GetString(A_0);
					string text4 = "";
					char[] array = new char[spr\u1B78.ᜀ];
					int num4 = 0;
					num2 = 7;
					for (;;)
					{
						int num6;
						int num5;
						char c;
						char c2;
						string text6;
						int num9;
						int num10;
						int num11;
						switch (num2)
						{
						case 0:
							goto IL_03A9;
						case 1:
							num5 = num6;
							num2 = 0;
							continue;
						case 2:
							if (array[num6] == '/')
							{
								num2 = 93;
								continue;
							}
							num2 = 17;
							continue;
						case 3:
							flag = false;
							text2 += PdfNamedAction.b("꾎", num);
							num2 = 48;
							continue;
						case 4:
							if (num4 >= spr\u1B78.ᜀ)
							{
								num2 = 77;
								continue;
							}
							array[num4] = ' ';
							num4++;
							num2 = 21;
							continue;
						case 5:
							if (!flag2)
							{
								num2 = 101;
								continue;
							}
							goto IL_0A5F;
						case 6:
						{
							string[] array2 = new string[]
							{
								PdfNamedAction.b("ꢎ", num),
								PdfNamedAction.b("\udb8e뮐", num),
								PdfNamedAction.b("궎", num)
							};
							num2 = 24;
							continue;
						}
						case 7:
							goto IL_07CA;
						case 8:
							goto IL_060B;
						case 9:
							num2 = 85;
							continue;
						case 10:
							array[spr\u1B78.ᜀ - 1] = c;
							num2 = 23;
							continue;
						case 11:
							goto IL_02B6;
						case 12:
							goto IL_060B;
						case 13:
							num2 = 76;
							continue;
						case 14:
							if (c > 'a')
							{
								num2 = 90;
								continue;
							}
							goto IL_05D8;
						case 15:
							goto IL_02B6;
						case 16:
							num2 = 32;
							continue;
						case 17:
							if (array[num6] == 'f')
							{
								num2 = 16;
								continue;
							}
							goto IL_040C;
						case 18:
							goto IL_0443;
						case 19:
							goto IL_040C;
						case 20:
						{
							string text5 = new string(array);
							int num7 = text5.IndexOf(' ');
							int num8 = text5.LastIndexOf(' ');
							text4 = text5.Substring(num7, num8 - num7);
							num2 = 63;
							continue;
						}
						case 21:
							goto IL_07CA;
						case 22:
							text2 += Environment.NewLine;
							num2 = 88;
							continue;
						case 23:
							if (!flag)
							{
								num2 = 72;
								continue;
							}
							goto IL_0357;
						case 24:
						{
							string[] array2;
							if (spr\u1B78.ᜀ(array2, array))
							{
								num2 = 22;
								continue;
							}
							string[] array3 = new string[] { PdfNamedAction.b("\udb8eﮐ", num) };
							num2 = 41;
							continue;
						}
						case 25:
							goto IL_0A3B;
						case 26:
							if (c2 == '\0')
							{
								num2 = 55;
								continue;
							}
							goto IL_0344;
						case 27:
							if (c == '(')
							{
								num2 = 9;
								continue;
							}
							goto IL_0A5F;
						case 28:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜈ(PdfNamedAction.b("\udc8e\ue490\uf192\ue194\uee96\ue998ﺚ", num)).ToString() == PdfNamedAction.b("ꂎ얐\uea92\ue594\uf296ꦘ", num))
							{
								num2 = 62;
								continue;
							}
							num2 = 37;
							continue;
						}
						case 29:
							if (c >= '\u0003')
							{
								num2 = 99;
								continue;
							}
							goto IL_0457;
						case 30:
							if (A_2.Contains(spr\u2017.ᜀ(text6)))
							{
								num2 = 43;
								continue;
							}
							goto IL_060B;
						case 31:
							if (!flag2)
							{
								num2 = 82;
								continue;
							}
							goto IL_0A97;
						case 32:
							if (array[num6 - 1] == 'T')
							{
								num2 = 1;
								continue;
							}
							goto IL_040C;
						case 33:
							goto IL_05D8;
						case 34:
							text2 += c.ToString();
							num2 = 38;
							continue;
						case 35:
							goto IL_0B9B;
						case 36:
							if (c < 'â')
							{
								num2 = 33;
								continue;
							}
							goto IL_0937;
						case 37:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜈ(PdfNamedAction.b("\udc8e\ue490\uf192\ue194\uee96\ue998ﺚ", num)).ToString() == PdfNamedAction.b("ꂎ얐\ue192\ue094\uf296춘\ue29a\ued9c爵", num))
							{
								num2 = 79;
								continue;
							}
							num2 = 73;
							continue;
						}
						case 38:
							goto IL_0344;
						case 39:
							if (flag)
							{
								num2 = 50;
								continue;
							}
							goto IL_0443;
						case 40:
							if (num3 == 0)
							{
								num2 = 57;
								continue;
							}
							goto IL_0A3B;
						case 41:
						{
							string[] array3;
							if (spr\u1B78.ᜀ(array3, array))
							{
								num2 = 60;
								continue;
							}
							goto IL_0A3B;
						}
						case 42:
							text7 = text2;
							num2 = 65;
							continue;
						case 43:
						{
							spr\u1736 spr_u = A_1[A_2.IndexOf(spr\u2017.ᜀ(text6))] as spr\u1736;
							spr\u1C3E spr_u1C3E = A_3.ᜄ(spr_u) as spr\u1C3E;
							spr_u1C3E.ᜈ(PdfNamedAction.b("춎\uf090\ue092\uf094톖\uf698\uf59a\ue99c", num)).ToString();
							num2 = 28;
							continue;
						}
						case 44:
							if (A_0[num9 - 1] != 10)
							{
								num2 = 6;
								continue;
							}
							goto IL_0A3B;
						case 45:
							goto IL_0357;
						case 46:
							num2 = 5;
							continue;
						case 47:
							if (!flag2)
							{
								num2 = 98;
								continue;
							}
							goto IL_08FD;
						case 48:
							goto IL_0443;
						case 49:
							num2 = 31;
							continue;
						case 50:
							num2 = 40;
							continue;
						case 51:
							goto IL_09EE;
						case 52:
							if (text == PdfNamedAction.b("\udb8e\ue890\ue392\uf094Ꚗ", num))
							{
								num2 = 34;
								continue;
							}
							num2 = 29;
							continue;
						case 53:
							flag = true;
							num2 = 45;
							continue;
						case 54:
							goto IL_0443;
						case 55:
							text2 += PdfNamedAction.b("꾎", num);
							num2 = 80;
							continue;
						case 56:
							text = PdfNamedAction.b("\udb8e\ue890\ue392\uf094Ꚗ", num);
							num2 = 8;
							continue;
						case 57:
						{
							string[] array4 = new string[]
							{
								PdfNamedAction.b("\udb8e햐", num),
								PdfNamedAction.b("\udb8e\uf590", num)
							};
							num2 = 91;
							continue;
						}
						case 58:
							if (num3 == 1)
							{
								num2 = 64;
								continue;
							}
							goto IL_0443;
						case 59:
							if (c == '\\')
							{
								num2 = 49;
								continue;
							}
							goto IL_0A97;
						case 60:
							text2 += string.Empty;
							num2 = 102;
							continue;
						case 61:
							if (num10 >= spr\u1B78.ᜀ - 1)
							{
								num2 = 10;
								continue;
							}
							array[num10] = array[num10 + 1];
							num10++;
							num2 = 15;
							continue;
						case 62:
							text = PdfNamedAction.b("\udb8e\ue890\ue392\uf094Ꞗ", num);
							num2 = 12;
							continue;
						case 63:
							if (text4 != text3)
							{
								num2 = 100;
								continue;
							}
							goto IL_0922;
						case 64:
							num2 = 59;
							continue;
						case 65:
							goto IL_0CFF;
						case 66:
						{
							string[] array5;
							if (spr\u1B78.ᜀ(array5, array))
							{
								num2 = 3;
								continue;
							}
							goto IL_0B4F;
						}
						case 67:
							goto IL_0443;
						case 68:
							goto IL_09EE;
						case 69:
							goto IL_03A9;
						case 70:
							goto IL_0443;
						case 71:
						{
							if (num9 >= A_0.Length)
							{
								num2 = 42;
								continue;
							}
							c = (char)A_0[num9];
							string[] array6 = new string[] { PdfNamedAction.b("\udb8e\uf790", num) };
							num2 = 96;
							continue;
						}
						case 72:
						{
							string[] array7 = new string[] { PdfNamedAction.b("춎얐", num) };
							num2 = 83;
							continue;
						}
						case 73:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜈ(PdfNamedAction.b("\udc8e\ue490\uf192\ue194\uee96\ue998ﺚ", num)).ToString() == PdfNamedAction.b("ꂎ얐\uea92\ue594\uf296ꢘ", num))
							{
								num2 = 56;
								continue;
							}
							goto IL_060B;
						}
						case 74:
							goto IL_060B;
						case 75:
						{
							string[] array5 = new string[] { PdfNamedAction.b("쪎얐", num) };
							num2 = 66;
							continue;
						}
						case 76:
							if (num3 == 1)
							{
								num2 = 89;
								continue;
							}
							goto IL_08FD;
						case 77:
							num9 = 0;
							num2 = 84;
							continue;
						case 78:
							if (num6 >= array.Length)
							{
								num2 = 69;
								continue;
							}
							num2 = 2;
							continue;
						case 79:
							text = PdfNamedAction.b("\udb8e\ue390\ue692\uf094쎖\ue098\ueb9a\uf89c", num);
							num2 = 74;
							continue;
						case 80:
							goto IL_0344;
						case 81:
							goto IL_0922;
						case 82:
							flag2 = true;
							num2 = 54;
							continue;
						case 83:
						{
							string[] array7;
							if (spr\u1B78.ᜀ(array7, array))
							{
								num2 = 53;
								continue;
							}
							goto IL_0357;
						}
						case 84:
							goto IL_0B9B;
						case 85:
							if (num3 == 0)
							{
								num2 = 46;
								continue;
							}
							goto IL_0A5F;
						case 86:
							if (c == ')')
							{
								num2 = 13;
								continue;
							}
							goto IL_08FD;
						case 87:
							num11 = 0;
							num5 = 0;
							num6 = 0;
							num2 = 51;
							continue;
						case 88:
							goto IL_0A3B;
						case 89:
							num2 = 47;
							continue;
						case 90:
							goto IL_0457;
						case 91:
						{
							string[] array4;
							if (spr\u1B78.ᜀ(array4, array))
							{
								num2 = 20;
								continue;
							}
							num2 = 44;
							continue;
						}
						case 92:
							num2 = 36;
							continue;
						case 93:
							num11 = num6;
							num2 = 19;
							continue;
						case 94:
							goto IL_0344;
						case 95:
							if (c >= 'c')
							{
								num2 = 92;
								continue;
							}
							goto IL_0937;
						case 96:
						{
							string[] array6;
							if (spr\u1B78.ᜀ(array6, array))
							{
								num2 = 87;
								continue;
							}
							goto IL_060B;
						}
						case 97:
							if (num3 == 0)
							{
								num2 = 75;
								continue;
							}
							goto IL_0B4F;
						case 98:
							num3 = 0;
							num2 = 18;
							continue;
						case 99:
							num2 = 14;
							continue;
						case 100:
							text2 += Environment.NewLine;
							num2 = 81;
							continue;
						case 101:
							num3 = 1;
							num2 = 70;
							continue;
						case 102:
							goto IL_0A3B;
						}
						break;
						IL_02B6:
						num2 = 61;
						continue;
						IL_0344:
						flag2 = false;
						num2 = 67;
						continue;
						IL_0357:
						num9++;
						num2 = 35;
						continue;
						IL_03A9:
						string text8 = new string(array);
						string text9 = text8.Substring(num11 + 1, num5 - 1 - num11);
						int num12 = text9.IndexOf(' ');
						text6 = text9.Substring(0, num12);
						num2 = 30;
						continue;
						IL_040C:
						num6++;
						num2 = 68;
						continue;
						IL_0443:
						num10 = 0;
						num2 = 11;
						continue;
						IL_0457:
						num2 = 95;
						continue;
						IL_05D8:
						int num13 = (int)c;
						num13 += 29;
						char c3 = (char)num13;
						c = c3;
						text2 += c.ToString();
						num2 = 94;
						continue;
						IL_060B:
						num2 = 39;
						continue;
						IL_07CA:
						num2 = 4;
						continue;
						IL_08FD:
						num2 = 58;
						continue;
						IL_0922:
						text3 = text4;
						num2 = 25;
						continue;
						IL_0937:
						c2 = array[spr\u1B78.ᜀ - 1];
						num2 = 26;
						continue;
						IL_09EE:
						num2 = 78;
						continue;
						IL_0A3B:
						num2 = 97;
						continue;
						IL_0A5F:
						num2 = 86;
						continue;
						IL_0A97:
						num2 = 52;
						continue;
						IL_0B4F:
						num2 = 27;
						continue;
						IL_0B9B:
						num2 = 71;
					}
				}
				IL_0CFF:
				return text7;
			}
			catch
			{
				return PdfNamedAction.b("꾎", num);
			}
			IL_0D14:
			return PdfNamedAction.b("꾎", num);
			IL_0D4B:
			goto IL_0D14;
		}
		}
	}

	// Token: 0x06004C1A RID: 19482 RVA: 0x003CDB70 File Offset: 0x003CCB70
	internal static string ᜀ(byte[] A_0, PdfPageBase A_1, List<spr\u2017> A_2, List<spr\u23E2> A_3)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			int num2 = 69;
			for (;;)
			{
				string @string;
				int num3;
				int num4;
				int num5;
				int num6;
				List<string> list;
				int num7;
				int num8;
				int num9;
				int num10;
				Dictionary<double, double> dictionary;
				int num11;
				spr\u1C3E spr_u1C3E;
				string text3;
				spr\u1736 spr_u3;
				switch (num2)
				{
				case 0:
					num3 = @string.IndexOf(PdfNamedAction.b("\ued8e\uf490\uf492ﲔ練滛\uf69aﲜ\uef9e", num));
					num4 = @string.IndexOf(PdfNamedAction.b("\uea8eﾐ\uf792\uf694殺\uf898\ueb9a", num));
					num2 = 20;
					continue;
				case 1:
					num2 = 48;
					continue;
				case 2:
					if (num5 >= 0)
					{
						num2 = 49;
						continue;
					}
					goto IL_0336;
				case 3:
					goto IL_0723;
				case 4:
					goto IL_0723;
				case 5:
					if (num6 + 2 < list.Count)
					{
						num2 = 59;
						continue;
					}
					goto IL_0723;
				case 6:
				{
					bool flag = false;
					num7 = 0;
					num2 = 23;
					continue;
				}
				case 7:
					goto IL_0784;
				case 8:
				{
					if (A_0.Length == 0)
					{
						num2 = 29;
						continue;
					}
					string text = string.Empty;
					if (true)
					{
					}
					num2 = 40;
					continue;
				}
				case 9:
					goto IL_0295;
				case 10:
					if (num7 >= list.Count)
					{
						num2 = 67;
						continue;
					}
					num2 = 43;
					continue;
				case 11:
					goto IL_30AA;
				case 12:
					goto IL_03BB;
				case 13:
					if (num8 >= 0)
					{
						num2 = 34;
						continue;
					}
					goto IL_0336;
				case 14:
					if (num3 < 0)
					{
						num2 = 55;
						continue;
					}
					goto IL_02C0;
				case 15:
					if (num9 < 0)
					{
						num2 = 26;
						continue;
					}
					goto IL_063F;
				case 16:
					num2 = 18;
					continue;
				case 17:
					goto IL_0701;
				case 18:
					if (long.Parse(list[num7], NumberStyles.HexNumber) == long.Parse(list[num7 + 2], NumberStyles.HexNumber))
					{
						num2 = 56;
						continue;
					}
					goto IL_01A7;
				case 19:
				{
					spr\u202B spr_u202B = A_1.Document.CrossTable;
					num2 = 68;
					continue;
				}
				case 20:
					goto IL_02C0;
				case 21:
					num2 = 15;
					continue;
				case 22:
					goto IL_05FA;
				case 23:
					goto IL_0295;
				case 24:
					num2 = 50;
					continue;
				case 25:
					goto IL_30AA;
				case 26:
					num10 = @string.IndexOf(PdfNamedAction.b("\ued8e\uf490\uf492ﲔ練滛\uf29a列\ued9e삠춢스슦", num));
					num9 = @string.IndexOf(PdfNamedAction.b("\uea8eﾐ\uf792\uf694ﺖﶘ\ue99aﲜ\uf19e욠욢", num));
					num2 = 54;
					continue;
				case 27:
					goto IL_0723;
				case 28:
					goto IL_303F;
				case 29:
					goto IL_0460;
				case 30:
					goto IL_0723;
				case 31:
					if (num6 + 2 < list.Count)
					{
						num2 = 42;
						continue;
					}
					dictionary.Add((double)long.Parse(list[num6], NumberStyles.HexNumber), (double)long.Parse(list[num6 + 1], NumberStyles.HexNumber));
					num6 += 2;
					num2 = 44;
					continue;
				case 32:
				{
					if (num11 >= A_2.Count)
					{
						num2 = 1;
						continue;
					}
					spr\u1736 spr_u = A_3[num11] as spr\u1736;
					spr\u202B spr_u202B;
					spr_u1C3E = spr_u202B.ᜄ(spr_u) as spr\u1C3E;
					spr\u1736 spr_u2 = spr_u1C3E.ᜈ(PdfNamedAction.b("쪎ﾐ\uf092杖\uf396\uf098\uf59a煮", num)) as spr\u1736;
					num2 = 41;
					continue;
				}
				case 33:
					goto IL_01FD;
				case 34:
				{
					string text2 = text3.Substring(num5 + 1, num8 - 1 - num5);
					list.Add(text2);
					text3 = text3.Substring(num8 + 1, text3.Length - 1 - num8);
					num2 = 36;
					continue;
				}
				case 35:
					if (spr\u1736.ᜀ(spr_u3, null))
					{
						num2 = 66;
						continue;
					}
					goto IL_01FD;
				case 36:
					goto IL_0336;
				case 37:
					num2 = 8;
					continue;
				case 38:
					dictionary.Add((double)long.Parse(list[num6], NumberStyles.HexNumber), (double)long.Parse(list[num6 + 1], NumberStyles.HexNumber));
					num6 += 2;
					num2 = 27;
					continue;
				case 39:
					num3 = num10;
					num4 = num9;
					num2 = 22;
					continue;
				case 40:
					try
					{
						string text30;
						for (;;)
						{
							bool flag2 = false;
							bool flag3 = false;
							int num12 = 0;
							char[] array = new char[spr\u1B78.ᜀ];
							int num13 = 0;
							num2 = 61;
							for (;;)
							{
								string text;
								int num15;
								int num14;
								string text5;
								int num16;
								string[] array2;
								string text7;
								string text8;
								List<byte> list3;
								char[] array4;
								int num21;
								int num22;
								int num23;
								string text10;
								bool flag6;
								int num29;
								int num33;
								spr\u1C3E spr_u1C3E2;
								string text17;
								string text18;
								int num38;
								int num44;
								int num46;
								int num49;
								char c10;
								int num55;
								string text29;
								switch (num2)
								{
								case 0:
									goto IL_1D2B;
								case 1:
									num14 = num15;
									num2 = 304;
									continue;
								case 2:
								{
									string text4;
									if (text4 != text5)
									{
										num2 = 311;
										continue;
									}
									goto IL_1D2B;
								}
								case 3:
									num2 = 149;
									continue;
								case 4:
									goto IL_1F3C;
								case 5:
								{
									bool flag4;
									if (flag4)
									{
										num2 = 131;
										continue;
									}
									goto IL_2971;
								}
								case 6:
								{
									bool flag4;
									if (flag4)
									{
										num2 = 94;
										continue;
									}
									goto IL_1DF5;
								}
								case 7:
									num2 = 233;
									continue;
								case 8:
								{
									if (num16 >= A_0.Length)
									{
										num2 = 213;
										continue;
									}
									char c = (char)A_0[num16];
									array2 = new string[] { PdfNamedAction.b("\udb8e\uf790", num) };
									num2 = 183;
									continue;
								}
								case 9:
									goto IL_0F54;
								case 10:
								{
									int num17;
									byte[] array3 = new byte[num17 - num16 - 1];
									int num18 = 0;
									int num19 = num16 + 1;
									num2 = 256;
									continue;
								}
								case 11:
								{
									List<string> list2;
									if (list2.Count >= 1)
									{
										num2 = 172;
										continue;
									}
									list2.Add(text5);
									num2 = 39;
									continue;
								}
								case 12:
								{
									string text6;
									if (text6.Length == 1)
									{
										num2 = 113;
										continue;
									}
									goto IL_1A68;
								}
								case 13:
									if (spr\u1B78.ᜀ(array2, array))
									{
										num2 = 117;
										continue;
									}
									goto IL_1C09;
								case 14:
									if (spr\u1B78.ᜀ(array2, array))
									{
										num2 = 290;
										continue;
									}
									goto IL_2A4D;
								case 15:
								{
									bool flag4 = false;
									text7 = null;
									string text6 = string.Empty;
									text8 = string.Empty;
									num14 = 0;
									list3 = new List<byte>();
									List<string> list4 = new List<string>();
									List<string> list2 = new List<string>();
									bool flag5 = false;
									num16 = 0;
									num2 = 24;
									continue;
								}
								case 16:
									num2 = 82;
									continue;
								case 17:
								{
									char c;
									char c2 = array4[(int)(c - '\u0001')];
									text += c2.ToString();
									num2 = 228;
									continue;
								}
								case 18:
								{
									int num20;
									char[] array5;
									if (num20 >= array5.Length)
									{
										num2 = 166;
										continue;
									}
									num2 = 293;
									continue;
								}
								case 19:
									goto IL_1701;
								case 20:
									if (num21 >= array.Length)
									{
										num2 = 154;
										continue;
									}
									num2 = 174;
									continue;
								case 21:
								{
									char c;
									if (c > '~')
									{
										num2 = 58;
										continue;
									}
									goto IL_2A87;
								}
								case 22:
									goto IL_17FB;
								case 23:
									goto IL_12BD;
								case 24:
									goto IL_213F;
								case 25:
									if (text8 == PdfNamedAction.b("ꂎ얐\uea92\ue594\uf296ꦘ", num))
									{
										num2 = 107;
										continue;
									}
									num2 = 288;
									continue;
								case 26:
									if (array[num22] == 'T')
									{
										num2 = 258;
										continue;
									}
									goto IL_0F54;
								case 27:
								{
									int num24;
									if (num23 == num24 - 1)
									{
										num2 = 260;
										continue;
									}
									goto IL_19AE;
								}
								case 28:
									if (num12 == 0)
									{
										num2 = 42;
										continue;
									}
									goto IL_2971;
								case 29:
								{
									UTF8Encoding utf8Encoding = new UTF8Encoding();
									num23 = 0;
									int num17;
									int num24 = num17 - num16 - 1;
									byte[] array6 = new byte[num24];
									num2 = 128;
									continue;
								}
								case 30:
								{
									char c;
									text += c.ToString();
									num2 = 249;
									continue;
								}
								case 31:
									num2 = 28;
									continue;
								case 32:
								{
									char c;
									if (c != '\0')
									{
										num2 = 30;
										continue;
									}
									goto IL_16B8;
								}
								case 33:
									if (num23 == 3)
									{
										num2 = 211;
										continue;
									}
									goto IL_2828;
								case 34:
								{
									int num25;
									num25++;
									List<Dictionary<double, double>> list5;
									char c3;
									string text9 = ((char)list5[num14][(double)c3]).ToString();
									text10 += text9;
									num2 = 270;
									continue;
								}
								case 35:
									num12 = 0;
									flag6 = false;
									num2 = 237;
									continue;
								case 36:
								{
									bool flag4;
									if (!flag4)
									{
										num2 = 87;
										continue;
									}
									goto IL_199A;
								}
								case 37:
									goto IL_1A68;
								case 38:
									goto IL_2BA4;
								case 39:
									goto IL_1D2B;
								case 40:
									num2 = 170;
									continue;
								case 41:
									goto IL_2B63;
								case 42:
									array2 = new string[]
									{
										PdfNamedAction.b("\udb8e햐", num),
										PdfNamedAction.b("\udb8e\uf590", num)
									};
									num2 = 122;
									continue;
								case 43:
									if (num23 == 1)
									{
										num2 = 86;
										continue;
									}
									num23++;
									num2 = 77;
									continue;
								case 44:
									goto IL_1A43;
								case 45:
								{
									List<List<string>> list6;
									if (list6.Count > num14)
									{
										num2 = 147;
										continue;
									}
									goto IL_16B8;
								}
								case 46:
									goto IL_140B;
								case 47:
								{
									char c;
									string text6;
									text6 += c.ToString();
									string text11 = Convert.ToUInt64(text6, 16).ToString();
									int num26 = Convert.ToInt32(text11);
									char c4 = (char)num26;
									c = c4;
									text6 = string.Empty;
									int num27 = 0;
									num2 = 261;
									continue;
								}
								case 48:
									goto IL_2488;
								case 49:
									num2 = 195;
									continue;
								case 50:
									goto IL_2617;
								case 51:
									goto IL_199A;
								case 52:
								{
									int num28 = num21;
									num2 = 286;
									continue;
								}
								case 53:
								{
									List<Dictionary<double, double>> list5;
									if (list5.Count > num14)
									{
										num2 = 3;
										continue;
									}
									goto IL_0FD6;
								}
								case 54:
								{
									char c;
									if (c >= ' ')
									{
										num2 = 96;
										continue;
									}
									goto IL_1E65;
								}
								case 55:
									if (num29 > 2)
									{
										num2 = 7;
										continue;
									}
									goto IL_159D;
								case 56:
								{
									char c;
									int num27;
									char[] array7;
									if (c == array7[num27])
									{
										num2 = 163;
										continue;
									}
									num27++;
									num2 = 70;
									continue;
								}
								case 57:
									goto IL_1DF5;
								case 58:
									goto IL_1E65;
								case 59:
								{
									List<Dictionary<double, double>> list5;
									if (list5.Count > num14)
									{
										num2 = 171;
										continue;
									}
									char c;
									text += c.ToString();
									num2 = 79;
									continue;
								}
								case 60:
								{
									string text12 = new string(array);
									int num30;
									int num31;
									string text13 = text12.Substring(num30 + 1, num31 - 1 - num30);
									int num32 = text13.IndexOf(' ');
									text7 = text13.Substring(0, num32);
									List<string> list4;
									list4.Add(text7);
									num2 = 192;
									continue;
								}
								case 61:
									goto IL_1152;
								case 62:
									num2 = 301;
									continue;
								case 63:
									if (spr\u1B78.ᜀ(array2, array))
									{
										num2 = 307;
										continue;
									}
									array2 = new string[] { PdfNamedAction.b("\udb8eﮐ", num) };
									num2 = 273;
									continue;
								case 64:
									goto IL_1750;
								case 65:
									goto IL_1750;
								case 66:
								{
									char c;
									if (c == '\\')
									{
										num2 = 90;
										continue;
									}
									goto IL_2314;
								}
								case 67:
									if (spr\u1B78.ᜀ(array2, array))
									{
										num2 = 200;
										continue;
									}
									goto IL_1718;
								case 68:
									goto IL_140B;
								case 69:
								{
									int num17;
									if (num17 >= A_0.Length - 1)
									{
										num2 = 225;
										continue;
									}
									char c5 = (char)A_0[num17];
									num2 = 80;
									continue;
								}
								case 70:
									goto IL_13E3;
								case 71:
								{
									string text14;
									if (num33 >= text14.Length)
									{
										num2 = 191;
										continue;
									}
									char c6 = text14[num33];
									num2 = 53;
									continue;
								}
								case 72:
									goto IL_2E7B;
								case 73:
									num2 = 245;
									continue;
								case 74:
									goto IL_16DC;
								case 75:
									goto IL_16B8;
								case 76:
									if (spr_u1C3E2.ᜆ(PdfNamedAction.b("\udb8eﺐ욒ﮔﺖ滛\uf49a列爵", num)))
									{
										num2 = 93;
										continue;
									}
									goto IL_16B8;
								case 77:
									goto IL_0EE3;
								case 78:
								{
									char c;
									if (c == '<')
									{
										num2 = 16;
										continue;
									}
									goto IL_23B8;
								}
								case 79:
									goto IL_1DF5;
								case 80:
								{
									char c5;
									if (c5 == '>')
									{
										num2 = 10;
										continue;
									}
									int num17;
									num17++;
									num2 = 169;
									continue;
								}
								case 81:
									if (array[num21] == 'T')
									{
										num2 = 280;
										continue;
									}
									goto IL_234E;
								case 82:
									if (num12 == 0)
									{
										num2 = 140;
										continue;
									}
									goto IL_23B8;
								case 83:
									if (array[num22] == '/')
									{
										num2 = 180;
										continue;
									}
									num2 = 26;
									continue;
								case 84:
									if (!flag3)
									{
										num2 = 214;
										continue;
									}
									goto IL_1D3F;
								case 85:
									num2 = 285;
									continue;
								case 86:
								{
									UTF8Encoding utf8Encoding;
									byte[] array6;
									string string2 = utf8Encoding.GetString(array6);
									char[] array8 = string2.ToCharArray();
									string text15 = null;
									text15 += array8[0];
									text15 += array8[1];
									List<List<string>> list6;
									int num34 = list6[0].IndexOf(text15);
									num34++;
									string text16 = list6[0][num34];
									long num35 = long.Parse(text16, NumberStyles.HexNumber);
									char c7 = (char)num35;
									text += c7;
									num23 = 0;
									num2 = 253;
									continue;
								}
								case 87:
								{
									num12 = 1;
									int num17 = num16;
									num2 = 181;
									continue;
								}
								case 88:
								{
									int num36 = num21;
									num2 = 264;
									continue;
								}
								case 89:
									num2 = 5;
									continue;
								case 90:
									num2 = 173;
									continue;
								case 91:
									goto IL_1A18;
								case 92:
									if (!flag2)
									{
										num2 = 269;
										continue;
									}
									goto IL_1718;
								case 93:
									num2 = 45;
									continue;
								case 94:
									num2 = 25;
									continue;
								case 95:
									goto IL_2488;
								case 96:
									num2 = 21;
									continue;
								case 97:
									if (text17.Equals(text18))
									{
										num2 = 1;
										continue;
									}
									num15++;
									num2 = 142;
									continue;
								case 98:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_122F;
									default:
										if (false)
										{
										}
										if (num12 == 1)
										{
											num2 = 219;
											continue;
										}
										goto IL_184F;
									}
									break;
								case 99:
								{
									List<List<string>> list6;
									if (list6.Count > num14)
									{
										num2 = 136;
										continue;
									}
									goto IL_1DF5;
								}
								case 100:
									goto IL_1207;
								case 101:
								{
									int num20;
									char c = array4[num20];
									num2 = 247;
									continue;
								}
								case 102:
								{
									char c;
									List<Dictionary<double, double>> list5;
									string text19 = ((char)list5[num14][(double)c]).ToString();
									string text6;
									text6 += text19;
									num2 = 75;
									continue;
								}
								case 103:
									goto IL_2995;
								case 104:
									if (num12 == 1)
									{
										num2 = 296;
										continue;
									}
									goto IL_199A;
								case 105:
									num2 = 159;
									continue;
								case 106:
									list3.Clear();
									num2 = 144;
									continue;
								case 107:
								{
									char c;
									list3.Add((byte)c);
									num2 = 109;
									continue;
								}
								case 108:
								{
									List<Dictionary<double, double>> list5;
									if (list5.Count > num14)
									{
										num2 = 240;
										continue;
									}
									goto IL_0F6B;
								}
								case 109:
									goto IL_1DF5;
								case 110:
									goto IL_1718;
								case 111:
									goto IL_0F82;
								case 112:
								{
									char c;
									string text6;
									text6 += c.ToString();
									string text20 = Convert.ToUInt64(text6, 16).ToString();
									int num37 = Convert.ToInt32(text20);
									char c8 = (char)num37;
									c = c8;
									text6 = string.Empty;
									int num20 = 0;
									num2 = 44;
									continue;
								}
								case 113:
									num2 = 284;
									continue;
								case 114:
									if (num12 == 0)
									{
										num2 = 132;
										continue;
									}
									goto IL_1D3F;
								case 115:
									num2 = 114;
									continue;
								case 116:
									goto IL_1DF5;
								case 117:
									num2 = 153;
									continue;
								case 118:
									num29 = 0;
									num38 = 0;
									num2 = 103;
									continue;
								case 119:
								{
									if (spr_u1C3E2.ᜆ(PdfNamedAction.b("\udb8eﺐ욒ﮔﺖ滛\uf49a列爵", num)))
									{
										num2 = 150;
										continue;
									}
									char c;
									text += c.ToString();
									num2 = 204;
									continue;
								}
								case 120:
								{
									int num39 = 1;
									int num40 = 0;
									num2 = 91;
									continue;
								}
								case 121:
								{
									int num41;
									List<string> list7;
									if (num41 >= list7.Count)
									{
										num2 = 120;
										continue;
									}
									string text21 = Convert.ToUInt64(list7[num41].ToString(), 16).ToString();
									int num42 = Convert.ToInt32(text21);
									char c9 = (char)num42;
									char[] array7;
									int num43;
									array7[num43] = c9;
									num43++;
									num41 += 2;
									num2 = 295;
									continue;
								}
								case 122:
									if (spr\u1B78.ᜀ(array2, array))
									{
										num2 = 89;
										continue;
									}
									array2 = new string[] { PdfNamedAction.b("\udb8e\uf790", num) };
									num2 = 135;
									continue;
								case 123:
									goto IL_1207;
								case 124:
								{
									List<string> list8;
									if (num29 >= list8.Count)
									{
										num2 = 62;
										continue;
									}
									goto IL_148C;
								}
								case 125:
								{
									int num24;
									if (num44 >= num24)
									{
										num2 = 291;
										continue;
									}
									byte[] array3;
									byte[] array6;
									array6[num23] = array3[num44];
									UTF8Encoding utf8Encoding;
									string string3 = utf8Encoding.GetString(array6);
									int num45 = 0;
									num2 = 268;
									continue;
								}
								case 126:
									goto IL_2715;
								case 127:
								{
									char c;
									list3.Add((byte)c);
									num2 = 230;
									continue;
								}
								case 128:
								{
									int num24;
									if (num24 > 3)
									{
										num2 = 138;
										continue;
									}
									bool flag5 = true;
									num46 = 0;
									num2 = 126;
									continue;
								}
								case 129:
									goto IL_1701;
								case 130:
									goto IL_199A;
								case 131:
									text += string.Empty;
									num2 = 209;
									continue;
								case 132:
									num2 = 84;
									continue;
								case 133:
									goto IL_21EC;
								case 134:
									goto IL_20C3;
								case 135:
								{
									if (spr\u1B78.ᜀ(array2, array))
									{
										num2 = 157;
										continue;
									}
									byte b = A_0[num16 - 1];
									num2 = 201;
									continue;
								}
								case 136:
								{
									List<List<string>> list6;
									List<string> list8 = list6[num14];
									char[] array5 = new char[list8.Count];
									array4 = new char[list8.Count];
									int num47 = 0;
									int num48 = 0;
									num2 = 305;
									continue;
								}
								case 137:
									goto IL_1A18;
								case 138:
									num44 = 0;
									num2 = 38;
									continue;
								case 139:
									num2 = 98;
									continue;
								case 140:
									num2 = 244;
									continue;
								case 141:
								{
									string text14;
									if (num33 >= text14.Length)
									{
										num2 = 106;
										continue;
									}
									char c3 = text14[num33];
									num2 = 108;
									continue;
								}
								case 142:
									goto IL_122F;
								case 143:
									goto IL_16B8;
								case 144:
								{
									int num25;
									string string4;
									if (num25 != string4.Length)
									{
										num2 = 199;
										continue;
									}
									goto IL_17AD;
								}
								case 145:
									if (num49 >= spr\u1B78.ᜀ - 1)
									{
										num2 = 282;
										continue;
									}
									array[num49] = array[num49 + 1];
									num49++;
									num2 = 48;
									continue;
								case 146:
								{
									int num24;
									int num50;
									if (num50 >= num24 / 2)
									{
										num2 = 257;
										continue;
									}
									string text22 = null;
									int num51 = 0;
									num2 = 74;
									continue;
								}
								case 147:
								{
									List<List<string>> list6;
									List<string> list7 = list6[num14];
									char[] array7 = new char[list7.Count];
									char[] array9 = new char[list7.Count];
									num2 = 231;
									continue;
								}
								case 148:
									text += Environment.NewLine;
									flag6 = false;
									num2 = 165;
									continue;
								case 149:
								{
									List<Dictionary<double, double>> list5;
									char c6;
									if (list5[num14].ContainsKey((double)c6))
									{
										num2 = 155;
										continue;
									}
									goto IL_0FD6;
								}
								case 150:
									num2 = 59;
									continue;
								case 151:
									num12 = 0;
									flag6 = false;
									num2 = 189;
									continue;
								case 152:
									if (array[num22 + 1] == 'f')
									{
										num2 = 278;
										continue;
									}
									goto IL_0F54;
								case 153:
									if (list3.Count > 0)
									{
										num2 = 177;
										continue;
									}
									goto IL_0D3C;
								case 154:
								{
									string text23 = new string(array);
									int num28;
									int num36;
									string text24 = text23.Substring(num36 + 1, num28 - 1 - num36);
									int num52 = text24.IndexOf(' ');
									text7 = text24.Substring(0, num52);
									List<string> list4;
									list4.Add(text7);
									num2 = 50;
									continue;
								}
								case 155:
								{
									List<Dictionary<double, double>> list5;
									char c6;
									string text25 = ((char)list5[num14][(double)c6]).ToString();
									text10 += text25;
									num2 = 297;
									continue;
								}
								case 156:
								{
									int num36 = 0;
									int num28 = 0;
									num21 = 0;
									num2 = 65;
									continue;
								}
								case 157:
								{
									int num30 = 0;
									int num31 = 0;
									num22 = 0;
									num2 = 207;
									continue;
								}
								case 158:
									goto IL_1DF5;
								case 159:
									if (num12 == 1)
									{
										num2 = 238;
										continue;
									}
									goto IL_2DC9;
								case 160:
								{
									List<string> list8;
									string text26 = Convert.ToUInt64(list8[num29].ToString(), 16).ToString();
									int num53 = Convert.ToInt32(text26);
									c10 = (char)num53;
									num2 = 55;
									continue;
								}
								case 161:
								{
									int num51;
									if (num51 >= 2)
									{
										num2 = 308;
										continue;
									}
									int num45;
									string text22;
									char[] array10;
									text22 += array10[num45];
									num45++;
									num51++;
									num2 = 190;
									continue;
								}
								case 162:
									num2 = 27;
									continue;
								case 163:
								{
									int num27;
									char[] array9;
									char c = array9[num27];
									num2 = 32;
									continue;
								}
								case 164:
									num2 = 287;
									continue;
								case 165:
									goto IL_20C3;
								case 166:
									goto IL_1A68;
								case 167:
									goto IL_1152;
								case 168:
									if (num12 == 0)
									{
										num2 = 274;
										continue;
									}
									goto IL_2A4D;
								case 169:
									goto IL_2948;
								case 170:
								{
									bool flag4;
									if (!flag4)
									{
										num2 = 210;
										continue;
									}
									goto IL_199A;
								}
								case 171:
									num2 = 182;
									continue;
								case 172:
								{
									List<string> list2;
									string text4 = list2[list2.Count - 1].ToString();
									num2 = 2;
									continue;
								}
								case 173:
									if (!flag3)
									{
										num2 = 184;
										continue;
									}
									goto IL_2314;
								case 174:
									if (array[num21] == '/')
									{
										num2 = 88;
										continue;
									}
									num2 = 81;
									continue;
								case 175:
									goto IL_2A87;
								case 176:
								{
									bool flag5;
									if (!flag5)
									{
										num2 = 203;
										continue;
									}
									goto IL_2828;
								}
								case 177:
									num2 = 271;
									continue;
								case 178:
								{
									List<string> list2;
									string text27 = list2[list2.Count - 1].ToString();
									num2 = 314;
									continue;
								}
								case 179:
								{
									text10 = string.Empty;
									list3.RemoveRange(list3.LastIndexOf(41), list3.Count - list3.LastIndexOf(41));
									string string4 = Encoding.BigEndianUnicode.GetString(list3.ToArray());
									string string5 = Encoding.ASCII.GetString(list3.ToArray());
									int num25 = 0;
									string text14 = string4;
									num33 = 0;
									num2 = 279;
									continue;
								}
								case 180:
								{
									int num30 = num22;
									num2 = 9;
									continue;
								}
								case 181:
									goto IL_2948;
								case 182:
								{
									char c;
									List<Dictionary<double, double>> list5;
									if (list5[num14].ContainsKey((double)c))
									{
										num2 = 205;
										continue;
									}
									text += c.ToString();
									num2 = 57;
									continue;
								}
								case 183:
									if (spr\u1B78.ᜀ(array2, array))
									{
										num2 = 156;
										continue;
									}
									goto IL_2617;
								case 184:
									flag3 = true;
									num2 = 197;
									continue;
								case 185:
									goto IL_2501;
								case 186:
									num2 = 241;
									continue;
								case 187:
									goto IL_20C3;
								case 188:
									goto IL_2501;
								case 189:
									goto IL_184F;
								case 190:
									goto IL_16DC;
								case 191:
									goto IL_17AD;
								case 192:
									goto IL_2971;
								case 193:
									num2 = 36;
									continue;
								case 194:
									goto IL_0F54;
								case 195:
									if (list3.Count <= 0)
									{
										num2 = 151;
										continue;
									}
									goto IL_184F;
								case 196:
								{
									char c;
									if (c == '>')
									{
										num2 = 105;
										continue;
									}
									goto IL_2DC9;
								}
								case 197:
									goto IL_1DF5;
								case 198:
									if (flag2)
									{
										num2 = 31;
										continue;
									}
									goto IL_199A;
								case 199:
								{
									text10 = "";
									string string5;
									string text14 = string5;
									num33 = 0;
									num2 = 300;
									continue;
								}
								case 200:
									flag2 = true;
									num2 = 110;
									continue;
								case 201:
									goto IL_2971;
								case 202:
									if (!flag3)
									{
										num2 = 40;
										continue;
									}
									goto IL_2DC9;
								case 203:
								{
									string string3;
									long num54 = long.Parse(string3, NumberStyles.HexNumber);
									char c11 = (char)num54;
									text += c11;
									num23 = 0;
									num2 = 19;
									continue;
								}
								case 204:
									goto IL_1DF5;
								case 205:
								{
									char c;
									List<Dictionary<double, double>> list5;
									string text28 = ((char)list5[num14][(double)c]).ToString();
									text += text28;
									num2 = 158;
									continue;
								}
								case 206:
									if (num55 >= A_2.Count)
									{
										num2 = 68;
										continue;
									}
									text29 = A_2[num55].ToString();
									num2 = 266;
									continue;
								case 207:
									goto IL_1F14;
								case 208:
								{
									char c;
									if (c == ')')
									{
										num2 = 139;
										continue;
									}
									goto IL_184F;
								}
								case 209:
									goto IL_2971;
								case 210:
								{
									num12 = 0;
									string text6 = string.Empty;
									num2 = 130;
									continue;
								}
								case 211:
									num2 = 176;
									continue;
								case 212:
									goto IL_199A;
								case 213:
									text30 = text;
									num2 = 220;
									continue;
								case 214:
								{
									num12 = 1;
									bool flag4 = true;
									num2 = 187;
									continue;
								}
								case 215:
									goto IL_199A;
								case 216:
								{
									char c;
									text += c.ToString();
									num2 = 37;
									continue;
								}
								case 217:
								{
									bool flag4;
									if (flag4)
									{
										num2 = 303;
										continue;
									}
									goto IL_1DF5;
								}
								case 218:
									if (num13 >= spr\u1B78.ᜀ)
									{
										num2 = 15;
										continue;
									}
									array[num13] = ' ';
									num13++;
									num2 = 167;
									continue;
								case 219:
									num2 = 281;
									continue;
								case 220:
									goto IL_2EB6;
								case 221:
								{
									List<Dictionary<double, double>> list5;
									char c3;
									if (list5[num14].ContainsKey((double)c3))
									{
										num2 = 34;
										continue;
									}
									goto IL_0F6B;
								}
								case 222:
								{
									char c;
									if (c == '(')
									{
										num2 = 115;
										continue;
									}
									goto IL_1D3F;
								}
								case 223:
									if (num22 >= array.Length)
									{
										num2 = 60;
										continue;
									}
									num2 = 83;
									continue;
								case 224:
									goto IL_148C;
								case 225:
									num2 = 306;
									continue;
								case 226:
								{
									List<string> list8;
									int num47;
									if (num47 >= list8.Count)
									{
										num2 = 118;
										continue;
									}
									string text31 = Convert.ToUInt64(list8[num47].ToString(), 16).ToString();
									int num56 = Convert.ToInt32(text31);
									char c12 = (char)num56;
									char[] array5;
									int num48;
									array5[num48] = c12;
									num48++;
									num47 += 2;
									num2 = 22;
									continue;
								}
								case 227:
									if (flag6)
									{
										num2 = 85;
										continue;
									}
									flag6 = true;
									num2 = 116;
									continue;
								case 228:
									goto IL_1DF5;
								case 229:
									goto IL_1E09;
								case 230:
									goto IL_1DF5;
								case 231:
								{
									bool flag4;
									if (!flag4)
									{
										num2 = 263;
										continue;
									}
									goto IL_1551;
								}
								case 232:
									if (spr\u1B78.ᜀ(array2, array))
									{
										num2 = 148;
										continue;
									}
									array2 = new string[] { PdfNamedAction.b("\udb8e뮐", num) };
									num2 = 63;
									continue;
								case 233:
								{
									List<string> list8;
									if (list8[num29 - 1] != list8[num29 - 2])
									{
										num2 = 243;
										continue;
									}
									goto IL_159D;
								}
								case 234:
									goto IL_25ED;
								case 235:
									if (num15 >= A_2.Count)
									{
										num2 = 4;
										continue;
									}
									text18 = A_2[num15].ToString();
									num2 = 97;
									continue;
								case 236:
									goto IL_2995;
								case 237:
									goto IL_20C3;
								case 238:
									num2 = 202;
									continue;
								case 239:
								{
									List<string> list2;
									list2.Add(text17);
									num2 = 185;
									continue;
								}
								case 240:
									num2 = 221;
									continue;
								case 241:
									goto IL_199A;
								case 242:
								{
									int num39;
									List<string> list7;
									if (num39 >= list7.Count)
									{
										num2 = 302;
										continue;
									}
									string text32 = Convert.ToUInt64(list7[num39].ToString(), 16).ToString();
									int num57 = Convert.ToInt32(text32);
									char c13 = (char)num57;
									int num40;
									char[] array9;
									array9[num40] = c13;
									num40++;
									num39 += 2;
									num2 = 137;
									continue;
								}
								case 243:
									array4[num38] = c10;
									array4[num38 + 1] = c10 + '\u0001';
									num38 += 2;
									num2 = 313;
									continue;
								case 244:
									if (!flag3)
									{
										num2 = 193;
										continue;
									}
									goto IL_23B8;
								case 245:
								{
									bool flag4;
									if (!flag4)
									{
										num2 = 47;
										continue;
									}
									goto IL_16B8;
								}
								case 246:
									goto IL_25ED;
								case 247:
								{
									char c;
									if (c != '\0')
									{
										num2 = 216;
										continue;
									}
									goto IL_1A68;
								}
								case 248:
									goto IL_253E;
								case 249:
									goto IL_16B8;
								case 250:
									if (array[num21 + 1] == 'f')
									{
										num2 = 52;
										continue;
									}
									goto IL_234E;
								case 251:
								{
									List<string> list8;
									if (list8[num29].ToString().Length >= 4)
									{
										num2 = 160;
										continue;
									}
									num29++;
									num2 = 224;
									continue;
								}
								case 252:
								{
									List<string> list2;
									if (list2.Count >= 1)
									{
										num2 = 178;
										continue;
									}
									list2.Add(text17);
									num2 = 188;
									continue;
								}
								case 253:
									goto IL_0EE3;
								case 254:
								{
									char c;
									if (c < 'ÿ')
									{
										num2 = 175;
										continue;
									}
									goto IL_1B05;
								}
								case 255:
									goto IL_2BA4;
								case 256:
									goto IL_253E;
								case 257:
									num23 = 0;
									num2 = 276;
									continue;
								case 258:
									num2 = 152;
									continue;
								case 259:
									goto IL_21EC;
								case 260:
								{
									string string3;
									char[] array10 = string3.ToCharArray();
									int num50 = 0;
									num2 = 259;
									continue;
								}
								case 261:
									goto IL_13E3;
								case 262:
								{
									char c;
									string text6;
									text6 += c.ToString();
									num2 = 275;
									continue;
								}
								case 263:
								{
									int num41 = 0;
									int num43 = 0;
									num2 = 72;
									continue;
								}
								case 264:
									goto IL_234E;
								case 265:
									goto IL_1A43;
								case 266:
									if (text5.Equals(text29))
									{
										num2 = 272;
										continue;
									}
									num55++;
									num2 = 234;
									continue;
								case 267:
								{
									string text6;
									if (text6.Length == 1)
									{
										num2 = 73;
										continue;
									}
									goto IL_16B8;
								}
								case 268:
								{
									bool flag5;
									if (flag5)
									{
										num2 = 162;
										continue;
									}
									goto IL_19AE;
								}
								case 269:
									array2 = new string[] { PdfNamedAction.b("춎얐", num) };
									num2 = 67;
									continue;
								case 270:
									goto IL_0F6B;
								case 271:
									if (list3.Contains(41))
									{
										num2 = 179;
										continue;
									}
									goto IL_0D3C;
								case 272:
									num14 = num55;
									num2 = 46;
									continue;
								case 273:
									if (spr\u1B78.ᜀ(array2, array))
									{
										num2 = 35;
										continue;
									}
									goto IL_20C3;
								case 274:
									array2 = new string[] { PdfNamedAction.b("쪎얐", num) };
									num2 = 14;
									continue;
								case 275:
									goto IL_1A68;
								case 276:
									goto IL_1701;
								case 277:
								{
									int num17;
									int num19;
									if (num19 >= num17)
									{
										num2 = 29;
										continue;
									}
									byte[] array3;
									int num18;
									array3[num18] = A_0[num19];
									num18++;
									num19++;
									num2 = 248;
									continue;
								}
								case 278:
								{
									int num31 = num22;
									num2 = 194;
									continue;
								}
								case 279:
									goto IL_1E09;
								case 280:
									num2 = 250;
									continue;
								case 281:
									if (!flag3)
									{
										num2 = 49;
										continue;
									}
									goto IL_184F;
								case 282:
								{
									char c;
									array[spr\u1B78.ᜀ - 1] = c;
									num2 = 92;
									continue;
								}
								case 283:
								{
									char c;
									if (c >= '\u0080')
									{
										num2 = 309;
										continue;
									}
									goto IL_1B05;
								}
								case 284:
								{
									bool flag4;
									if (!flag4)
									{
										num2 = 112;
										continue;
									}
									goto IL_1A68;
								}
								case 285:
									if (text8 == PdfNamedAction.b("ꂎ얐\uea92\ue594\uf296ꦘ", num))
									{
										num2 = 127;
										continue;
									}
									num2 = 119;
									continue;
								case 286:
									goto IL_234E;
								case 287:
								{
									char c;
									List<Dictionary<double, double>> list5;
									if (list5[num14].ContainsKey((double)c))
									{
										num2 = 102;
										continue;
									}
									goto IL_16B8;
								}
								case 288:
								{
									char c;
									if ((int)c < array4.Length)
									{
										num2 = 17;
										continue;
									}
									goto IL_1DF5;
								}
								case 289:
								{
									if (num46 >= 2)
									{
										num2 = 186;
										continue;
									}
									byte[] array3;
									byte[] array6;
									array6[num23] = array3[num46];
									num2 = 43;
									continue;
								}
								case 290:
									flag2 = false;
									text += PdfNamedAction.b("꾎", num);
									num2 = 212;
									continue;
								case 291:
									num2 = 51;
									continue;
								case 292:
									goto IL_2715;
								case 293:
								{
									char c;
									int num20;
									char[] array5;
									if (c == array5[num20])
									{
										num2 = 101;
										continue;
									}
									num20++;
									num2 = 265;
									continue;
								}
								case 294:
								{
									string text6;
									if (text6.Length == 0)
									{
										num2 = 164;
										continue;
									}
									num2 = 267;
									continue;
								}
								case 295:
									goto IL_2E7B;
								case 296:
									num2 = 66;
									continue;
								case 297:
									goto IL_0FD6;
								case 298:
									goto IL_213F;
								case 299:
									goto IL_1C09;
								case 300:
									goto IL_0F82;
								case 301:
								{
									string text6;
									if (text6.Length == 0)
									{
										num2 = 262;
										continue;
									}
									num2 = 12;
									continue;
								}
								case 302:
									goto IL_1551;
								case 303:
									num2 = 227;
									continue;
								case 304:
									goto IL_1F3C;
								case 305:
									goto IL_17FB;
								case 306:
									goto IL_199A;
								case 307:
									text += Environment.NewLine;
									flag6 = false;
									num2 = 134;
									continue;
								case 308:
								{
									List<List<string>> list6;
									string text22;
									int num58 = list6[0].IndexOf(text22);
									num58++;
									string text33 = list6[0][num58];
									long num54 = long.Parse(text33, NumberStyles.HexNumber);
									char c14 = (char)num54;
									text += c14;
									int num50;
									num50++;
									num2 = 133;
									continue;
								}
								case 309:
									num2 = 254;
									continue;
								case 310:
								{
									int num27;
									char[] array7;
									if (num27 >= array7.Length)
									{
										num2 = 143;
										continue;
									}
									num2 = 56;
									continue;
								}
								case 311:
								{
									List<string> list2;
									list2.Add(text5);
									num2 = 0;
									continue;
								}
								case 312:
									goto IL_1F14;
								case 313:
									goto IL_2B63;
								case 314:
								{
									string text27;
									if (text27 != text17)
									{
										num2 = 239;
										continue;
									}
									goto IL_2501;
								}
								}
								break;
								IL_0D3C:
								list3.Clear();
								num2 = 100;
								continue;
								IL_0EE3:
								num46++;
								num2 = 292;
								continue;
								IL_0F54:
								num22++;
								num2 = 312;
								continue;
								IL_0F6B:
								num33++;
								num2 = 229;
								continue;
								IL_0F82:
								num2 = 71;
								continue;
								IL_0FD6:
								num33++;
								num2 = 111;
								continue;
								IL_1152:
								num2 = 218;
								continue;
								IL_1207:
								num12 = 0;
								flag6 = false;
								num2 = 299;
								continue;
								IL_12BD:
								num2 = 235;
								continue;
								IL_122F:
								goto IL_12BD;
								IL_13E3:
								num2 = 310;
								continue;
								IL_140B:
								text8 = ((A_3[num14] as spr\u1736).ᜅ() as spr\u1C3E).ᜈ(PdfNamedAction.b("\udc8e\ue490\uf192\ue194\uee96\ue998ﺚ", num)).ToString();
								spr_u1C3E2 = (A_3[num14] as spr\u1736).ᜅ() as spr\u1C3E;
								num2 = 76;
								continue;
								IL_148C:
								num2 = 251;
								continue;
								IL_1551:
								num2 = 294;
								continue;
								IL_159D:
								array4[num38] = c10;
								num38++;
								num2 = 41;
								continue;
								IL_16B8:
								num2 = 217;
								continue;
								IL_16DC:
								num2 = 161;
								continue;
								IL_1701:
								num44++;
								num2 = 255;
								continue;
								IL_1718:
								num16++;
								num2 = 298;
								continue;
								IL_1750:
								num2 = 20;
								continue;
								IL_17AD:
								text += text10;
								num2 = 123;
								continue;
								IL_17FB:
								num2 = 226;
								continue;
								IL_184F:
								num2 = 196;
								continue;
								IL_199A:
								num49 = 0;
								num2 = 95;
								continue;
								IL_19AE:
								num2 = 33;
								continue;
								IL_1A18:
								num2 = 242;
								continue;
								IL_1A43:
								num2 = 18;
								continue;
								IL_1A68:
								num2 = 6;
								continue;
								IL_1B05:
								text18 = null;
								text17 = PdfNamedAction.b("ꂎ", num) + text7;
								num2 = 252;
								continue;
								IL_1C09:
								num2 = 198;
								continue;
								IL_1D2B:
								num55 = 0;
								num2 = 246;
								continue;
								IL_1D3F:
								array2 = new string[]
								{
									PdfNamedAction.b("ꢎ", num),
									PdfNamedAction.b("\udb8e뮐", num),
									PdfNamedAction.b("궎", num)
								};
								num2 = 232;
								continue;
								IL_1DF5:
								flag3 = false;
								num2 = 215;
								continue;
								IL_1E09:
								num2 = 141;
								continue;
								IL_1E65:
								num2 = 283;
								continue;
								IL_1F14:
								num2 = 223;
								continue;
								IL_1F3C:
								text8 = ((A_3[num14] as spr\u1736).ᜅ() as spr\u1C3E).ᜈ(PdfNamedAction.b("\udc8e\ue490\uf192\ue194\uee96\ue998ﺚ", num)).ToString();
								num2 = 99;
								continue;
								IL_20C3:
								num2 = 208;
								continue;
								IL_213F:
								num2 = 8;
								continue;
								IL_21EC:
								num2 = 146;
								continue;
								IL_2314:
								num2 = 54;
								continue;
								IL_234E:
								num21++;
								num2 = 64;
								continue;
								IL_23B8:
								num2 = 222;
								continue;
								IL_2488:
								num2 = 145;
								continue;
								IL_2501:
								num15 = 0;
								num2 = 23;
								continue;
								IL_253E:
								num2 = 277;
								continue;
								IL_25ED:
								num2 = 206;
								continue;
								IL_2617:
								array2 = new string[]
								{
									PdfNamedAction.b("ꢎ", num),
									PdfNamedAction.b("\udb8e뮐", num),
									PdfNamedAction.b("\udb8eﮐ", num),
									PdfNamedAction.b("\udb8e\uf590", num),
									PdfNamedAction.b("薎", num)
								};
								num2 = 13;
								continue;
								IL_2715:
								num2 = 289;
								continue;
								IL_2828:
								num23++;
								num2 = 129;
								continue;
								IL_2948:
								num2 = 69;
								continue;
								IL_2971:
								num2 = 168;
								continue;
								IL_2995:
								num2 = 124;
								continue;
								IL_2A4D:
								num2 = 78;
								continue;
								IL_2A87:
								text29 = null;
								text5 = PdfNamedAction.b("ꂎ", num) + text7;
								num2 = 11;
								continue;
								IL_2B63:
								num29 += 2;
								num2 = 236;
								continue;
								IL_2BA4:
								num2 = 125;
								continue;
								IL_2DC9:
								num2 = 104;
								continue;
								IL_2E7B:
								num2 = 121;
							}
						}
						IL_2EB6:
						return text30;
					}
					catch
					{
						return PdfNamedAction.b("꾎", num);
					}
					goto IL_2ED1;
				case 41:
				{
					spr\u1736 spr_u2;
					if (spr\u1736.ᜀ(spr_u2, null))
					{
						num2 = 61;
						continue;
					}
					goto IL_03BB;
				}
				case 42:
					dictionary.Add((double)long.Parse(list[num6], NumberStyles.HexNumber), (double)long.Parse(list[num6 + 2], NumberStyles.HexNumber));
					num6 += 3;
					num2 = 30;
					continue;
				case 43:
					if (num7 + 2 < list.Count)
					{
						num2 = 46;
						continue;
					}
					goto IL_01A7;
				case 44:
					goto IL_0723;
				case 45:
				{
					bool flag;
					if (!flag)
					{
						num2 = 24;
						continue;
					}
					num2 = 5;
					continue;
				}
				case 46:
					num2 = 58;
					continue;
				case 47:
					if (num5 < 0)
					{
						num2 = 6;
						continue;
					}
					goto IL_2ED1;
				case 48:
					if (A_0 != null)
					{
						num2 = 37;
						continue;
					}
					goto IL_0286;
				case 49:
					num2 = 13;
					continue;
				case 50:
					if (list[num6] != list[num6 + 1])
					{
						num2 = 38;
						continue;
					}
					num2 = 31;
					continue;
				case 51:
					if (num4 < 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_02C0;
				case 52:
					if (num10 < 0)
					{
						num2 = 21;
						continue;
					}
					goto IL_063F;
				case 53:
				{
					List<Dictionary<double, double>> list5;
					list5.Add(dictionary);
					List<List<string>> list6;
					list6.Add(list);
					num2 = 33;
					continue;
				}
				case 54:
					goto IL_063F;
				case 55:
					num2 = 51;
					continue;
				case 56:
				{
					bool flag = true;
					num2 = 28;
					continue;
				}
				case 57:
					if (num6 >= list.Count - 1)
					{
						num2 = 53;
						continue;
					}
					num2 = 45;
					continue;
				case 58:
					if (list[num7] != list[num7 + 1])
					{
						num2 = 16;
						continue;
					}
					goto IL_01A7;
				case 59:
					dictionary.Add((double)long.Parse(list[num6], NumberStyles.HexNumber), (double)long.Parse(list[num6 + 2], NumberStyles.HexNumber));
					num6 += 3;
					num2 = 4;
					continue;
				case 60:
					if (num10 > 0)
					{
						num2 = 39;
						continue;
					}
					goto IL_05FA;
				case 61:
				{
					spr\u202B spr_u202B;
					spr\u1736 spr_u2;
					spr\u1C3E spr_u1C3E3 = spr_u202B.ᜄ(spr_u2) as spr\u1C3E;
					spr\u2077 spr_u4 = spr_u1C3E3.ᜈ(PdfNamedAction.b("쮎\uf890\uf592\uf394\uf296\ueb98ﺚ\uf39cﲞ쒠킢", num)) as spr\u2077;
					List<spr\u2077> list9;
					list9.Add(spr_u4);
					num2 = 12;
					continue;
				}
				case 62:
				{
					spr\u202B spr_u202B = (A_1 as PdfPageWidget).Document.CrossTable;
					num2 = 7;
					continue;
				}
				case 63:
				{
					bool flag6 = false;
					List<spr\u2077> list9 = new List<spr\u2077>();
					List<List<string>> list6 = new List<List<string>>();
					List<Dictionary<double, double>> list5 = new List<Dictionary<double, double>>();
					spr\u202B spr_u202B = null;
					num2 = 65;
					continue;
				}
				case 64:
					if (A_1 != null)
					{
						num2 = 19;
						continue;
					}
					goto IL_0784;
				case 65:
					if (A_1 is PdfPageWidget)
					{
						num2 = 62;
						continue;
					}
					num2 = 64;
					continue;
				case 66:
				{
					spr\u202B spr_u202B;
					sprᩏ sprᩏ = spr_u202B.ᜄ(spr_u3) as sprᩏ;
					sprᩏ.ᜅ();
					byte[] array11 = sprᩏ.ᜃ();
					@string = Encoding.UTF8.GetString(array11, 0, array11.Length);
					num3 = @string.IndexOf(PdfNamedAction.b("\ued8e\uf490\uf492ﲔ練ﮘﶚﺜ\uf79e삠톢", num));
					num4 = @string.IndexOf(PdfNamedAction.b("\uea8eﾐ\uf792\uf794\uf196滛\uf39aﲜ\ued9e", num));
					num2 = 14;
					continue;
				}
				case 67:
					goto IL_303F;
				case 68:
					goto IL_0784;
				case 70:
					goto IL_0701;
				}
				if (A_2 != null)
				{
					num2 = 63;
					continue;
				}
				goto IL_3053;
				IL_01A7:
				num7 += 3;
				num2 = 9;
				continue;
				IL_01FD:
				num11++;
				num2 = 25;
				continue;
				IL_0295:
				num2 = 10;
				continue;
				IL_02C0:
				num10 = @string.IndexOf(PdfNamedAction.b("\ued8e\uf490\uf492ﲔ練ﮘﶚ\uef9cﺞ쾠쒢삤", num));
				num9 = @string.IndexOf(PdfNamedAction.b("\uea8eﾐ\uf792\uf794\uf196\ueb98漢\uf39c\uf89e쒠", num));
				num2 = 52;
				continue;
				IL_0336:
				int num59;
				num59++;
				num2 = 17;
				continue;
				IL_03BB:
				spr_u3 = spr_u1C3E.ᜈ(PdfNamedAction.b("\udb8eﺐ욒ﮔﺖ滛\uf49a列爵", num)) as spr\u1736;
				num2 = 35;
				continue;
				IL_05FA:
				string text34 = @string.Substring(num3 + 11, num4 - num3 - 11);
				list = new List<string>();
				text3 = text34;
				num5 = 0;
				num8 = 0;
				dictionary = new Dictionary<double, double>();
				num59 = 0;
				num2 = 70;
				continue;
				IL_063F:
				num2 = 60;
				continue;
				IL_0701:
				num2 = 47;
				continue;
				IL_0723:
				num2 = 57;
				continue;
				IL_0784:
				num11 = 0;
				num2 = 11;
				continue;
				IL_2ED1:
				num5 = text3.IndexOf('<');
				num8 = text3.IndexOf('>');
				num2 = 2;
				continue;
				IL_303F:
				num6 = 0;
				num2 = 3;
				continue;
				IL_30AA:
				num2 = 32;
			}
			IL_0286:
			return PdfNamedAction.b("꾎", num);
			IL_0460:
			goto IL_0286;
			IL_3053:
			return PdfNamedAction.b("꾎", num);
		}
		}
	}

	// Token: 0x06004C1B RID: 19483 RVA: 0x003D0CD8 File Offset: 0x003CFCD8
	internal static string ᜀ(byte[] A_0, List<spr\u23E2> A_1, List<spr\u2017> A_2, spr\u202B A_3)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				text = string.Empty;
				if (true)
				{
				}
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (A_0.Length == 0)
						{
							num2 = 2;
							continue;
						}
						goto IL_0065;
					case 1:
						num2 = 0;
						continue;
					case 2:
						goto IL_10E4;
					case 3:
						if (A_0 != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_10B5;
					}
					break;
				}
			}
			try
			{
				IL_0065:
				string text5;
				for (;;)
				{
					string text2 = string.Empty;
					bool flag = false;
					bool flag2 = false;
					int num3 = 0;
					bool flag3 = false;
					bool flag4 = false;
					char[] array = new char[spr\u1B78.ᜀ];
					int num4 = 0;
					int num2 = 84;
					for (;;)
					{
						char c;
						char c2;
						int num5;
						int num6;
						int num7;
						int num8;
						string[] array7;
						string text3;
						int num9;
						switch (num2)
						{
						case 0:
							goto IL_0307;
						case 1:
							if (c >= ' ')
							{
								num2 = 61;
								continue;
							}
							goto IL_0E42;
						case 2:
							if (!text2.EndsWith(Environment.NewLine))
							{
								num2 = 94;
								continue;
							}
							goto IL_0B66;
						case 3:
							num2 = 21;
							continue;
						case 4:
							if (c == '\\')
							{
								num2 = 126;
								continue;
							}
							goto IL_0FCA;
						case 5:
						{
							flag2 = true;
							char[] array2 = new char[4];
							num2 = 91;
							continue;
						}
						case 6:
							goto IL_0D01;
						case 7:
							num2 = 128;
							continue;
						case 8:
							if (num3 == 0)
							{
								num2 = 81;
								continue;
							}
							goto IL_0DE6;
						case 9:
							text2 += Environment.NewLine;
							flag3 = !flag3;
							num2 = 60;
							continue;
						case 10:
							if (c == '(')
							{
								num2 = 23;
								continue;
							}
							goto IL_0CE0;
						case 11:
							goto IL_0836;
						case 12:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜈ(PdfNamedAction.b("\uda88ﺊ\uef8cﮎ\ue890\ue392\uf094", num)).ToString() == PdfNamedAction.b("Ꚉ\udf8aﾌ搜\uf490잒\uec94\ue796ﲘ", num))
							{
								num2 = 136;
								continue;
							}
							goto IL_0900;
						}
						case 13:
							num2 = 69;
							continue;
						case 14:
							if (c2 == '\0')
							{
								num2 = 98;
								continue;
							}
							goto IL_0998;
						case 15:
						{
							if (num5 >= A_0.Length)
							{
								num2 = 127;
								continue;
							}
							c = (char)A_0[num5];
							string[] array3 = new string[] { PdfNamedAction.b("\udd88\ued8a", num) };
							num2 = 58;
							continue;
						}
						case 16:
							if (text == PdfNamedAction.b("\udd88\uf28aﶌ\uea8eꆐ", num))
							{
								num2 = 20;
								continue;
							}
							goto IL_0352;
						case 17:
							goto IL_0307;
						case 18:
							text = PdfNamedAction.b("\udd88\uf28aﶌ\uea8eꆐ", num);
							num2 = 100;
							continue;
						case 19:
						{
							string[] array4 = new string[] { PdfNamedAction.b("쮈\udf8a", num) };
							num2 = 107;
							continue;
						}
						case 20:
							num2 = 89;
							continue;
						case 21:
						{
							spr\u2017 spr_u;
							if (!(spr_u.ᜅ() == PdfNamedAction.b("삈\uef8a\ue88c\ue18e\ue590朗\ue194\uee96뒘펚", num)))
							{
								num2 = 130;
								continue;
							}
							goto IL_033E;
						}
						case 22:
							goto IL_07C2;
						case 23:
							num2 = 121;
							continue;
						case 24:
							goto IL_033E;
						case 25:
						{
							string[] array5;
							if (spr\u1B78.ᜀ(array5, array))
							{
								num2 = 71;
								continue;
							}
							goto IL_0B66;
						}
						case 26:
							num2 = 124;
							continue;
						case 27:
							num3 = 0;
							num2 = 17;
							continue;
						case 28:
							if (!flag2)
							{
								num2 = 27;
								continue;
							}
							goto IL_0A3E;
						case 29:
							num2 = 1;
							continue;
						case 30:
							goto IL_0998;
						case 31:
						{
							spr\u1C3E spr_u1C3E;
							spr\u2017 spr_u = spr_u1C3E.ᜈ(PdfNamedAction.b("첈\ue58a\uee8c\ue08e\uf590朗ﮔ\uf096", num)) as spr\u2017;
							num2 = 115;
							continue;
						}
						case 32:
							num5 += 3;
							num2 = 129;
							continue;
						case 33:
							num2 = 118;
							continue;
						case 34:
							goto IL_0307;
						case 35:
							goto IL_0923;
						case 36:
							num6 = 0;
							num7 = 0;
							num8 = 0;
							num2 = 11;
							continue;
						case 37:
							num2 = 105;
							continue;
						case 38:
							goto IL_0E42;
						case 39:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜈ(PdfNamedAction.b("\uda88ﺊ\uef8cﮎ\ue890\ue392\uf094", num)).ToString() == PdfNamedAction.b("Ꚉ\udf8a\uf48cﾎ\uf490ꎒ", num))
							{
								num2 = 18;
								continue;
							}
							num2 = 12;
							continue;
						}
						case 40:
							goto IL_10A0;
						case 41:
							if (num3 == 1)
							{
								num2 = 96;
								continue;
							}
							goto IL_0A3E;
						case 42:
							num2 = 4;
							continue;
						case 43:
							goto IL_0998;
						case 44:
						{
							string[] array6;
							if (spr\u1B78.ᜀ(array6, array))
							{
								num2 = 85;
								continue;
							}
							goto IL_0DE6;
						}
						case 45:
							flag4 = false;
							num2 = 93;
							continue;
						case 46:
							if (A_0[num5 - 1] == 10)
							{
								num2 = 13;
								continue;
							}
							goto IL_0A63;
						case 47:
							goto IL_0998;
						case 48:
						{
							if (spr\u1B78.ᜀ(array7, array))
							{
								num2 = 125;
								continue;
							}
							string[] array5 = new string[] { PdfNamedAction.b("\udd88\ue18a", num) };
							num2 = 25;
							continue;
						}
						case 49:
							goto IL_0836;
						case 50:
							num7 = num8;
							num2 = 75;
							continue;
						case 51:
							goto IL_074A;
						case 52:
							array[spr\u1B78.ᜀ - 1] = c;
							num2 = 78;
							continue;
						case 53:
							num2 = 76;
							continue;
						case 54:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("\udd88\ue48a\ud88c\ue18e\uf890\uf092杖\uf396ﲘ", num)))
							{
								num2 = 72;
								continue;
							}
							goto IL_0900;
						}
						case 55:
							if (c < 'ÿ')
							{
								num2 = 51;
								continue;
							}
							goto IL_0B1C;
						case 56:
							if (flag)
							{
								num2 = 33;
								continue;
							}
							goto IL_0307;
						case 57:
							text2 += c.ToString();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0D01;
							default:
								if (false)
								{
								}
								num2 = 134;
								continue;
							}
							break;
						case 58:
						{
							string[] array3;
							if (spr\u1B78.ᜀ(array3, array))
							{
								num2 = 36;
								continue;
							}
							goto IL_0900;
						}
						case 59:
							if (c >= '\u0080')
							{
								num2 = 83;
								continue;
							}
							goto IL_0B1C;
						case 60:
							goto IL_0B66;
						case 61:
							num2 = 114;
							continue;
						case 62:
							if (flag4)
							{
								num2 = 45;
								continue;
							}
							goto IL_0900;
						case 63:
							if (num8 > 0)
							{
								num2 = 53;
								continue;
							}
							goto IL_07C2;
						case 64:
							num6 = num8;
							num2 = 22;
							continue;
						case 65:
							goto IL_0900;
						case 66:
							flag = true;
							num2 = 117;
							continue;
						case 67:
						{
							string[] array8;
							if (spr\u1B78.ᜀ(array8, array))
							{
								num2 = 9;
								continue;
							}
							num2 = 46;
							continue;
						}
						case 68:
							goto IL_0B66;
						case 69:
							if (c == '-')
							{
								num2 = 102;
								continue;
							}
							goto IL_0A63;
						case 70:
							num2 = 62;
							continue;
						case 71:
							text2 += string.Empty;
							num2 = 112;
							continue;
						case 72:
						{
							spr\u1C3E spr_u1C3E;
							spr\u1736 spr_u2 = spr_u1C3E.ᜈ(PdfNamedAction.b("\udd88\ue48a\ud88c\ue18e\uf890\uf092杖\uf396ﲘ", num)) as spr\u1736;
							num2 = 74;
							continue;
						}
						case 73:
						{
							spr\u1736 spr_u3 = A_1[A_2.IndexOf(spr\u2017.ᜀ(text3))] as spr\u1736;
							spr\u1C3E spr_u1C3E = A_3.ᜄ(spr_u3) as spr\u1C3E;
							spr_u1C3E.ᜈ(PdfNamedAction.b("쮈\uea8aﺌ\uea8e힐ﲒﮔ\ue396", num)).ToString();
							num2 = 39;
							continue;
						}
						case 74:
						{
							spr\u1736 spr_u2;
							if (spr\u1736.ᜀ(spr_u2, null))
							{
								num2 = 70;
								continue;
							}
							goto IL_0900;
						}
						case 75:
							goto IL_0413;
						case 76:
							if (array[num8] == 'f')
							{
								num2 = 123;
								continue;
							}
							goto IL_07C2;
						case 77:
							if (num4 >= spr\u1B78.ᜀ)
							{
								num2 = 101;
								continue;
							}
							array[num4] = ' ';
							num4++;
							num2 = 133;
							continue;
						case 78:
							if (!flag)
							{
								num2 = 19;
								continue;
							}
							goto IL_1059;
						case 79:
							if (text == PdfNamedAction.b("\udd88力\uf88c\uea8e얐\uea92\ue594\uf296", num))
							{
								num2 = 29;
								continue;
							}
							goto IL_0B1C;
						case 80:
							if (array[num8] == '/')
							{
								num2 = 64;
								continue;
							}
							num2 = 63;
							continue;
						case 81:
						{
							string[] array6 = new string[] { PdfNamedAction.b("첈\udf8a", num) };
							num2 = 44;
							continue;
						}
						case 82:
							if (array[num8 - 1] == 'T')
							{
								num2 = 50;
								continue;
							}
							goto IL_07C2;
						case 83:
							num2 = 55;
							continue;
						case 84:
							goto IL_07D6;
						case 85:
							flag = false;
							text2 += PdfNamedAction.b("ꦈ", num);
							num2 = 88;
							continue;
						case 86:
							goto IL_0F9F;
						case 87:
							goto IL_0476;
						case 88:
							goto IL_0307;
						case 89:
							if (c >= '\u0003')
							{
								num2 = 7;
								continue;
							}
							goto IL_0923;
						case 90:
						{
							spr\u2017 spr_u;
							if (spr_u.ᜅ() == PdfNamedAction.b("삈\uef8a\ue88c\ue18e\ue590朗\ue194\uee96뒘춚", num))
							{
								num2 = 24;
								continue;
							}
							goto IL_0476;
						}
						case 91:
							if (A_0.Length >= num5 + 4)
							{
								num2 = 110;
								continue;
							}
							goto IL_0307;
						case 92:
							if (A_2.Contains(spr\u2017.ᜀ(text3)))
							{
								num2 = 73;
								continue;
							}
							goto IL_0900;
						case 93:
							goto IL_0900;
						case 94:
							text2 += Environment.NewLine;
							flag3 = !flag3;
							num2 = 111;
							continue;
						case 95:
						{
							string[] array8 = new string[] { PdfNamedAction.b("\udd88쾊", num) };
							num2 = 67;
							continue;
						}
						case 96:
							num2 = 28;
							continue;
						case 97:
							if (c >= 'c')
							{
								num2 = 26;
								continue;
							}
							goto IL_0352;
						case 98:
							text2 += PdfNamedAction.b("ꦈ", num);
							num2 = 47;
							continue;
						case 99:
							if (num8 >= array.Length)
							{
								num2 = 137;
								continue;
							}
							num2 = 80;
							continue;
						case 100:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("첈\ue58a\uee8c\ue08e\uf590朗ﮔ\uf096", num)))
							{
								num2 = 31;
								continue;
							}
							goto IL_0476;
						}
						case 101:
							num5 = 0;
							num2 = 122;
							continue;
						case 102:
							num2 = 2;
							continue;
						case 103:
							if (c == ')')
							{
								num2 = 6;
								continue;
							}
							goto IL_0A3E;
						case 104:
						{
							string text4;
							if (text4 == PdfNamedAction.b("했뮊붌뾎", num))
							{
								num2 = 32;
								continue;
							}
							goto IL_0307;
						}
						case 105:
							if (flag4)
							{
								num2 = 57;
								continue;
							}
							goto IL_0E0C;
						case 106:
							num3 = 1;
							num2 = 0;
							continue;
						case 107:
						{
							string[] array4;
							if (spr\u1B78.ᜀ(array4, array))
							{
								num2 = 66;
								continue;
							}
							goto IL_1059;
						}
						case 108:
							if (num3 == 1)
							{
								num2 = 42;
								continue;
							}
							goto IL_0307;
						case 109:
							if (!flag2)
							{
								num2 = 5;
								continue;
							}
							goto IL_0FCA;
						case 110:
						{
							char[] array2;
							Array.Copy(A_0, num5, array2, 0, 4);
							string text4 = new string(array2);
							num2 = 104;
							continue;
						}
						case 111:
							goto IL_0B66;
						case 112:
							goto IL_0B66;
						case 113:
							if (num9 >= spr\u1B78.ᜀ - 1)
							{
								num2 = 52;
								continue;
							}
							array[num9] = array[num9 + 1];
							num9++;
							num2 = 86;
							continue;
						case 114:
							if (c > '~')
							{
								num2 = 38;
								continue;
							}
							goto IL_074A;
						case 115:
						{
							spr\u2017 spr_u;
							if (spr\u2017.ᜀ(spr_u, null))
							{
								num2 = 3;
								continue;
							}
							goto IL_0476;
						}
						case 116:
							if (!flag2)
							{
								num2 = 106;
								continue;
							}
							goto IL_0CE0;
						case 117:
							goto IL_1059;
						case 118:
							if (num3 == 0)
							{
								num2 = 95;
								continue;
							}
							goto IL_0B66;
						case 119:
							goto IL_078F;
						case 120:
							goto IL_0F9F;
						case 121:
							if (num3 == 0)
							{
								num2 = 132;
								continue;
							}
							goto IL_0CE0;
						case 122:
							goto IL_106D;
						case 123:
							num2 = 82;
							continue;
						case 124:
							if (c < 'â')
							{
								num2 = 119;
								continue;
							}
							goto IL_0352;
						case 125:
							text2 += Environment.NewLine;
							num2 = 68;
							continue;
						case 126:
							num2 = 109;
							continue;
						case 127:
							text5 = text2;
							num2 = 40;
							continue;
						case 128:
							if (c > 'a')
							{
								num2 = 35;
								continue;
							}
							goto IL_078F;
						case 129:
							goto IL_1059;
						case 130:
							num2 = 90;
							continue;
						case 131:
							goto IL_106D;
						case 132:
							num2 = 116;
							continue;
						case 133:
							goto IL_07D6;
						case 134:
							goto IL_0998;
						case 135:
							if (text == PdfNamedAction.b("\udd88\uf28aﶌ\uea8eꆐ", num))
							{
								num2 = 37;
								continue;
							}
							goto IL_0E0C;
						case 136:
							text = PdfNamedAction.b("\udd88力\uf88c\uea8e얐\uea92\ue594\uf296", num);
							num2 = 65;
							continue;
						case 137:
							goto IL_0413;
						}
						break;
						IL_0307:
						num9 = 0;
						num2 = 120;
						continue;
						IL_033E:
						flag4 = true;
						num2 = 87;
						continue;
						IL_0352:
						c2 = array[spr\u1B78.ᜀ - 1];
						num2 = 14;
						continue;
						IL_0413:
						string text6 = new string(array);
						string text7 = text6.Substring(num6 + 1, num7 - 1 - num6);
						int num10 = text7.IndexOf(' ');
						text3 = text7.Substring(0, num10);
						num2 = 92;
						continue;
						IL_0476:
						num2 = 54;
						continue;
						IL_074A:
						text2 += c.ToString();
						num2 = 43;
						continue;
						IL_078F:
						int num11 = (int)c;
						num11 += 29;
						char c3 = (char)num11;
						c = c3;
						text2 += c.ToString();
						num2 = 30;
						continue;
						IL_07C2:
						num8++;
						num2 = 49;
						continue;
						IL_07D6:
						num2 = 77;
						continue;
						IL_0836:
						num2 = 99;
						continue;
						IL_0900:
						num2 = 56;
						continue;
						IL_0923:
						num2 = 97;
						continue;
						IL_0998:
						flag2 = false;
						num2 = 34;
						continue;
						IL_0A3E:
						num2 = 108;
						continue;
						IL_0A63:
						array7 = new string[]
						{
							PdfNamedAction.b("꺈", num),
							PdfNamedAction.b("\udd88ꆊ", num),
							PdfNamedAction.b("ꮈ", num)
						};
						num2 = 48;
						continue;
						IL_0B1C:
						num2 = 135;
						continue;
						IL_0B66:
						num2 = 8;
						continue;
						IL_0CE0:
						num2 = 103;
						continue;
						IL_0D01:
						num2 = 41;
						continue;
						IL_0DE6:
						num2 = 10;
						continue;
						IL_0E0C:
						num2 = 16;
						continue;
						IL_0E42:
						num2 = 59;
						continue;
						IL_0F9F:
						num2 = 113;
						continue;
						IL_0FCA:
						num2 = 79;
						continue;
						IL_1059:
						num5++;
						num2 = 131;
						continue;
						IL_106D:
						num2 = 15;
					}
				}
				IL_10A0:
				return text5;
			}
			catch
			{
				return PdfNamedAction.b("ꦈ", num);
			}
			IL_10B5:
			return PdfNamedAction.b("ꦈ", num);
			IL_10E4:
			goto IL_10B5;
		}
		}
	}

	// Token: 0x06004C1C RID: 19484 RVA: 0x003D1DEC File Offset: 0x003D0DEC
	private static bool ᜀ(string[] A_0, char[] A_1)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				int num = 0;
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return false;
					case 1:
						if (A_1[spr\u1B78.ᜀ - 4] == '\n')
						{
							num2 = 12;
							continue;
						}
						goto IL_023E;
					case 2:
					{
						string text;
						if (A_1[spr\u1B78.ᜀ - 3] == text[0])
						{
							num2 = 6;
							continue;
						}
						goto IL_023E;
					}
					case 3:
						num2 = 4;
						continue;
					case 4:
						if (A_1[spr\u1B78.ᜀ - 1] != ' ')
						{
							num2 = 32;
							continue;
						}
						goto IL_00C7;
					case 5:
					{
						string text;
						if (A_1[spr\u1B78.ᜀ - 3] == text[0])
						{
							num2 = 3;
							continue;
						}
						goto IL_023E;
					}
					case 6:
						num2 = 19;
						continue;
					case 7:
						goto IL_01BF;
					case 8:
						num2 = 1;
						continue;
					case 9:
						return flag;
					case 10:
						if (A_1[spr\u1B78.ᜀ - 1] == '\n')
						{
							num2 = 36;
							continue;
						}
						goto IL_023E;
					case 11:
						if (A_1[spr\u1B78.ᜀ - 4] != ' ')
						{
							num2 = 23;
							continue;
						}
						goto IL_03B0;
					case 12:
						goto IL_03B0;
					case 13:
						num2 = 31;
						continue;
					case 14:
						goto IL_041A;
					case 15:
						goto IL_00C7;
					case 16:
						goto IL_0156;
					case 17:
						if (A_1[spr\u1B78.ᜀ - 1] != '\r')
						{
							num2 = 14;
							continue;
						}
						goto IL_00C7;
					case 18:
						if (A_1[spr\u1B78.ᜀ - 1] != '\r')
						{
							num2 = 27;
							continue;
						}
						goto IL_02E3;
					case 19:
					{
						string text;
						if (A_1[spr\u1B78.ᜀ - 2] == text[1])
						{
							num2 = 28;
							continue;
						}
						goto IL_023E;
					}
					case 20:
						num2 = 18;
						continue;
					case 21:
					{
						if (num >= A_0.Length)
						{
							num2 = 0;
							continue;
						}
						string text = A_0[num];
						num2 = 37;
						continue;
					}
					case 22:
						if (A_1[spr\u1B78.ᜀ - 4] != '\r')
						{
							num2 = 13;
							continue;
						}
						goto IL_0148;
					case 23:
						num2 = 24;
						continue;
					case 24:
						if (A_1[spr\u1B78.ᜀ - 4] != '\r')
						{
							num2 = 8;
							continue;
						}
						goto IL_03B0;
					case 25:
						if (A_1[spr\u1B78.ᜀ - 4] != ' ')
						{
							num2 = 33;
							continue;
						}
						goto IL_0148;
					case 26:
						num2 = 2;
						continue;
					case 27:
						num2 = 10;
						continue;
					case 28:
						num2 = 29;
						continue;
					case 29:
						if (A_1[spr\u1B78.ᜀ - 1] != ' ')
						{
							num2 = 20;
							continue;
						}
						goto IL_02E3;
					case 30:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_041A;
						default:
							if (false)
							{
							}
							if (A_1[spr\u1B78.ᜀ - 1] == '\n')
							{
								num2 = 15;
								continue;
							}
							goto IL_023E;
						}
						break;
					case 31:
						if (A_1[spr\u1B78.ᜀ - 4] == '\n')
						{
							num2 = 34;
							continue;
						}
						goto IL_023E;
					case 32:
						num2 = 17;
						continue;
					case 33:
						if (true)
						{
						}
						num2 = 22;
						continue;
					case 34:
						goto IL_0148;
					case 35:
						goto IL_01BF;
					case 36:
						goto IL_02E3;
					case 37:
					{
						string text;
						if (text.Length > 1)
						{
							num2 = 26;
							continue;
						}
						num2 = 5;
						continue;
					}
					}
					break;
					IL_00C7:
					num2 = 25;
					continue;
					IL_0148:
					flag = true;
					num2 = 16;
					continue;
					IL_01BF:
					num2 = 21;
					continue;
					IL_023E:
					num++;
					num2 = 35;
					continue;
					IL_02E3:
					num2 = 11;
					continue;
					IL_03B0:
					flag = true;
					num2 = 9;
					continue;
					IL_041A:
					num2 = 30;
				}
			}
			IL_0156:
			return flag;
		}
		}
	}

	// Token: 0x06004C1D RID: 19485 RVA: 0x003D221C File Offset: 0x003D121C
	internal static string ᜀ(string A_0)
	{
		int num = 5;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				num2 = 2;
				continue;
			case 2:
				if (spr᱅.ᩏ == null)
				{
					num2 = 7;
					continue;
				}
				goto IL_1518;
			case 3:
				goto IL_0FA2;
			case 4:
				goto IL_1518;
			case 5:
				num2 = 6;
				continue;
			case 6:
			{
				int num3;
				switch (num3)
				{
				case 0:
					goto IL_146A;
				case 1:
					goto IL_190D;
				case 2:
					goto IL_19E6;
				case 3:
					goto IL_16B7;
				case 4:
					goto IL_1787;
				case 5:
					goto IL_193A;
				case 6:
					goto IL_12C6;
				case 7:
					goto IL_1711;
				case 8:
					goto IL_1796;
				case 9:
					goto IL_144C;
				case 10:
					goto IL_18E0;
				case 11:
					goto IL_191C;
				case 12:
					goto IL_17A5;
				case 13:
					goto IL_145B;
				case 14:
					goto IL_1479;
				case 15:
					goto IL_0092;
				case 16:
					goto IL_137A;
				case 17:
					goto IL_12A8;
				case 18:
					goto IL_1592;
				case 19:
					goto IL_0FF2;
				case 20:
					goto IL_0EBB;
				case 21:
					goto IL_12D5;
				case 22:
					goto IL_1958;
				case 23:
					goto IL_133E;
				case 24:
					goto IL_18D1;
				case 25:
					goto IL_0EAC;
				case 26:
					goto IL_192B;
				case 27:
					goto IL_184A;
				case 28:
					goto IL_0074;
				case 29:
					goto IL_0F33;
				case 30:
					goto IL_143D;
				case 31:
					goto IL_0ECA;
				case 32:
					goto IL_12F3;
				case 33:
					goto IL_00CE;
				case 34:
					goto IL_1299;
				case 35:
					goto IL_0F79;
				case 36:
					goto IL_0F6A;
				case 37:
					goto IL_17FF;
				case 38:
					goto IL_19B2;
				case 39:
					goto IL_16C6;
				case 40:
					goto IL_1619;
				case 41:
					goto IL_0F5B;
				case 42:
					goto IL_1886;
				case 43:
					goto IL_1985;
				case 44:
					goto IL_0F24;
				case 45:
					goto IL_15CE;
				case 46:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_1745;
					}
					break;
				case 47:
					goto IL_183B;
				case 48:
					goto IL_0FB6;
				case 49:
					goto IL_1574;
				case 50:
					goto IL_14C4;
				case 51:
					goto IL_135C;
				case 52:
					goto IL_0FD4;
				case 53:
					goto IL_1488;
				case 54:
					goto IL_1630;
				case 55:
					goto IL_1895;
				case 56:
					goto IL_13B6;
				case 57:
					goto IL_0F06;
				case 58:
					goto IL_0EF7;
				case 59:
					goto IL_175A;
				case 60:
					goto IL_1949;
				case 61:
					goto IL_1702;
				case 62:
					goto IL_13A7;
				case 63:
					goto IL_13C5;
				case 64:
					goto IL_1401;
				case 65:
					goto IL_00FB;
				case 66:
					goto IL_1565;
				case 67:
					goto IL_18EF;
				case 68:
					goto IL_1778;
				case 69:
					goto IL_13F2;
				case 70:
					goto IL_0FA7;
				case 71:
					goto IL_1556;
				case 72:
					goto IL_180E;
				case 73:
					goto IL_1583;
				case 74:
					goto IL_18C2;
				case 75:
					goto IL_16F3;
				case 76:
					goto IL_0F88;
				case 77:
					goto IL_17E1;
				case 78:
					goto IL_14D3;
				case 79:
					goto IL_1A13;
				case 80:
					goto IL_15FB;
				case 81:
					goto IL_13D4;
				case 82:
					goto IL_136B;
				case 83:
					goto IL_19A3;
				case 84:
					goto IL_142E;
				case 85:
					goto IL_0065;
				case 86:
					goto IL_1398;
				case 87:
					goto IL_1547;
				case 88:
					goto IL_1A04;
				case 89:
					goto IL_00BF;
				case 90:
					goto IL_1410;
				case 91:
					goto IL_134D;
				case 92:
					goto IL_12E4;
				case 93:
					goto IL_1994;
				case 94:
					goto IL_167B;
				case 95:
					goto IL_1859;
				case 96:
					goto IL_164E;
				case 97:
					goto IL_0F15;
				case 98:
					goto IL_15B0;
				case 99:
					goto IL_14B5;
				case 100:
					goto IL_15BF;
				case 101:
					goto IL_17D2;
				case 102:
					goto IL_14A6;
				case 103:
					goto IL_168A;
				case 104:
					goto IL_00A1;
				case 105:
					goto IL_1497;
				case 106:
					goto IL_0056;
				case 107:
					goto IL_16D5;
				case 108:
					goto IL_166C;
				case 109:
					goto IL_15EC;
				case 110:
					goto IL_163F;
				case 111:
					goto IL_17B4;
				case 112:
					goto IL_14E2;
				case 113:
					goto IL_0FC5;
				case 114:
					goto IL_1311;
				case 115:
					goto IL_1389;
				case 116:
					goto IL_1699;
				case 117:
					goto IL_160A;
				case 118:
					goto IL_12B7;
				case 119:
					goto IL_1720;
				case 120:
					goto IL_141F;
				case 121:
					goto IL_0EE8;
				case 122:
					goto IL_18B3;
				case 123:
					goto IL_19F5;
				case 124:
					goto IL_0083;
				case 125:
					goto IL_0F4C;
				case 126:
					goto IL_1967;
				case 127:
					goto IL_1302;
				case 128:
					goto IL_1320;
				case 129:
					goto IL_15A1;
				case 130:
					goto IL_15DD;
				case 131:
					goto IL_0FE3;
				case 132:
					goto IL_1976;
				case 133:
					goto IL_00DD;
				case 134:
					goto IL_132F;
				case 135:
					goto IL_18FE;
				case 136:
					goto IL_17C3;
				case 137:
					goto IL_0ED9;
				case 138:
					goto IL_165D;
				case 139:
					goto IL_00B0;
				case 140:
					goto IL_128A;
				case 141:
					goto IL_13E3;
				case 142:
					goto IL_181D;
				case 143:
					goto IL_16A8;
				case 144:
					goto IL_18A4;
				case 145:
					goto IL_1877;
				case 146:
					goto IL_17F0;
				case 147:
					goto IL_16E4;
				case 148:
					goto IL_1868;
				case 149:
					goto IL_00EC;
				case 150:
					goto IL_19D7;
				case 151:
					goto IL_182C;
				case 152:
					goto IL_19C1;
				case 153:
					goto IL_1769;
				}
				num2 = 9;
				continue;
			}
			case 7:
				spr᱅.ᩏ = new Dictionary<string, int>(154)
				{
					{
						PdfNamedAction.b("廬\ue084\uf586\ue688", num),
						0
					},
					{
						PdfNamedAction.b("\uec82\ueb84\ue286", num),
						1
					},
					{
						PdfNamedAction.b("\uf782\uf284\ue886", num),
						2
					},
					{
						PdfNamedAction.b("\uf782\ued84\uf586\uec88\uee8a", num),
						3
					},
					{
						PdfNamedAction.b("\ue582\uea84\uf286ﮈ", num),
						4
					},
					{
						PdfNamedAction.b("\ue582\uec84\uf186\uec88", num),
						5
					},
					{
						PdfNamedAction.b("\uf082\uec84ﾆ", num),
						6
					},
					{
						PdfNamedAction.b("\uf082\ue084\uf186\uec88\ue58a", num),
						7
					},
					{
						PdfNamedAction.b("\ue682\uec84\ue086\ue188ﾊ", num),
						8
					},
					{
						PdfNamedAction.b("\ued82\uec84\ue986\uec88", num),
						9
					},
					{
						PdfNamedAction.b("\ue282\uf784\uee86\ue788\uec8a", num),
						10
					},
					{
						PdfNamedAction.b("\ue282\uf684\ue486\ue088\ue28a\uee8c\ue68e\ue390\uf092\ue094殺", num),
						11
					},
					{
						PdfNamedAction.b("\ue282\uf684\ue486\ue088\ue28a歷\ue68e\ufd90\uf792\uf094", num),
						12
					},
					{
						PdfNamedAction.b("\ue282\uf684\uf386\uec88力\ue48cﲎ敖", num),
						13
					},
					{
						PdfNamedAction.b("\ue282\uf184", num),
						14
					},
					{
						PdfNamedAction.b("\ue282\uf184\uee86\ue588\uef8a\ue88c", num),
						15
					},
					{
						PdfNamedAction.b("\ue182\ue484\ue486\ue288\uf88a\ue18c\uee8e\ue290ﮒ", num),
						16
					},
					{
						PdfNamedAction.b("\ue182\ue484\uf586", num),
						17
					},
					{
						PdfNamedAction.b("\ue182\uf784\ue686\uea88\uee8a\ue18c\uea8e\uf790\ue792", num),
						18
					},
					{
						PdfNamedAction.b("\ue182\uf784\ue686\uea88\uee8aﾌ\ue68e\uf690ﮒ\ue194", num),
						19
					},
					{
						PdfNamedAction.b("\ue182\uf784\ue686\uea88\ue08a\ue88cﮎ\ufd90\uf692\uf394\ue396", num),
						20
					},
					{
						PdfNamedAction.b("\ue182\uf784\ue686\uea88\ue08a\ue88cﮎ\ue390朗\uf294ﾖ\ued98", num),
						21
					},
					{
						PdfNamedAction.b("\ue182\uf784\ue286ﾈ\uee8a", num),
						22
					},
					{
						PdfNamedAction.b("\ue182\uf784\ue886\ue288\uee8a\ue38c\ued8e\uf090\ue192", num),
						23
					},
					{
						PdfNamedAction.b("\ue182\uf084\ueb86\ue588\uee8a歷벎", num),
						24
					},
					{
						PdfNamedAction.b("\ue082\ue484\uf586\ue688\ue58a", num),
						25
					},
					{
						PdfNamedAction.b("\ue082\ue684\ue286\ued88\ue28a\ue18c\ue38e\uf090", num),
						26
					},
					{
						PdfNamedAction.b("\ue082\ue084\ue386\ue088\ue78a\ue18c\uee8e", num),
						27
					},
					{
						PdfNamedAction.b("\ue082\ue084\ue986ﶈ", num),
						28
					},
					{
						PdfNamedAction.b("\ue082\uec84\uf586\uea88ﺊ\ue08c\ue98e\ufd90\uf692\ued94", num),
						29
					},
					{
						PdfNamedAction.b("\ue082\uea84\ueb86\ue688\ue58a", num),
						30
					},
					{
						PdfNamedAction.b("\ue082\uea84\uea86\ue488\uea8a", num),
						31
					},
					{
						PdfNamedAction.b("\ue082\uea84\uf786\uf088力\ue48c\ue88e戀\ue792", num),
						32
					},
					{
						PdfNamedAction.b("\ue082\uf084\uf586ﮈ\uee8a\ue38c\uec8e\ue890ꊒ", num),
						33
					},
					{
						PdfNamedAction.b("\ue782\ue484\ue086\uee88\uee8aﾌ", num),
						34
					},
					{
						PdfNamedAction.b("\ue782\ue484\ue086\uee88\uee8aﾌ\ueb8e\uf390ﾒ", num),
						35
					},
					{
						PdfNamedAction.b("\ue782\ue084\ue086ﮈ\uee8a\ue88c", num),
						36
					},
					{
						PdfNamedAction.b("\ue782\uec84\ue286ﮈ\uee8aﺌ\ue68e\ue290", num),
						37
					},
					{
						PdfNamedAction.b("\ue782\uec84\uf186\ue088\uef8a\ue88c", num),
						38
					},
					{
						PdfNamedAction.b("\ue782\uea84\ueb86\ue588\uea8aﾌ", num),
						39
					},
					{
						PdfNamedAction.b("\ue782\uea84\uf386\ue888\ue88a\uee8c\uea8eﾐ\ue792", num),
						40
					},
					{
						PdfNamedAction.b("\ue782\uea84\uf386\ue588\uee8aﺌﲎ\uf890", num),
						41
					},
					{
						PdfNamedAction.b("\ue682\ue484\ue486ﲈﾊ\ue88c", num),
						42
					},
					{
						PdfNamedAction.b("\ue682\ue684\uee86ﮈ\ue88a\uf88c\ue28e\uf790ﾒ\uf094\uef96", num),
						43
					},
					{
						PdfNamedAction.b("\ue682\ue184\uee86\uec88力\ue88cﲎ\uf890\ue092", num),
						44
					},
					{
						PdfNamedAction.b("\ue682\ue284\uf586\ue888ﶊ\ue88c", num),
						45
					},
					{
						PdfNamedAction.b("\ue682\ue984\ueb86\ue088ﮊﺌ\ue68e\ue290", num),
						46
					},
					{
						PdfNamedAction.b("\ue682\ue884\ue386\ue888\uf88a\ue58c", num),
						47
					},
					{
						PdfNamedAction.b("\ue682\ueb84\ue386\ue888\uf88a\ue58c", num),
						48
					},
					{
						PdfNamedAction.b("\ue682\uf484\uf286\ue888\ue78a", num),
						49
					},
					{
						PdfNamedAction.b("\ue682\uf184\uef86", num),
						50
					},
					{
						PdfNamedAction.b("\ue682ﶄ\ue486\ue588\uea8a\ue08c", num),
						51
					},
					{
						PdfNamedAction.b("\ue682ﶄ\ue486\ue588\uea8a\ue08c\ueb8eﺐ\ue492ﮔ", num),
						52
					},
					{
						PdfNamedAction.b("\ue582\uec84", num),
						53
					},
					{
						PdfNamedAction.b("\ue582\ue984\ue886ﮈ\ue28a\ue38c", num),
						54
					},
					{
						PdfNamedAction.b("\ue582\uf784\ue686\uea88ﾊ\ue48c\ue08eﾐ", num),
						55
					},
					{
						PdfNamedAction.b("\ue482\ue084\uf586\ue488\uea8a\ue38c\ueb8e\uf390ﾒ\ue694", num),
						56
					},
					{
						PdfNamedAction.b("\ue482\uf784\ue686ﾈ\uee8a", num),
						57
					},
					{
						PdfNamedAction.b("\ue482\uf784\ue286\ue888ﾊ\ue88cﶎ", num),
						58
					},
					{
						PdfNamedAction.b("\ue482\uf084\uee86\ue588\ue78a\ue88c\ue28eﺐ\ue792璉\uf296ﾘ\uef9aꦜ", num),
						59
					},
					{
						PdfNamedAction.b("\ue482\uf084\uee86\ue588\ue78a\ue88c\ue28eﺐ\ue792\ue794ﺖﺘ\uf39a\ue99cꮞ", num),
						60
					},
					{
						PdfNamedAction.b("\ue482\uf084\uee86\ue588\uf88a\ue48c\ue18e\uf690ﾒ璉\uf296ﾘ\uef9a", num),
						61
					},
					{
						PdfNamedAction.b("\ue482\uf084\uee86\ue588\uf88a\ue48c\ue18e\uf690ﾒ\ue794ﺖﺘ\uf39a\ue99c", num),
						62
					},
					{
						PdfNamedAction.b("\ueb82\uf084\ue986\uee88\uea8aﾌ搜ﲐﾒ\uf494\ue296\ued98", num),
						63
					},
					{
						PdfNamedAction.b("\ueb82ﲄ\uf786\ue188\uee8a\ue38c몎", num),
						64
					},
					{
						PdfNamedAction.b("\uea82\ue484\ue486ﲈﾊ\ue88c", num),
						65
					},
					{
						PdfNamedAction.b("\uea82\ue684\uee86ﮈ\ue88a\uf88c\ue28e\uf790ﾒ\uf094\uef96", num),
						66
					},
					{
						PdfNamedAction.b("\uea82\ue184\uee86\uec88力\ue88cﲎ\uf890\ue092", num),
						67
					},
					{
						PdfNamedAction.b("\uea82\ue284\uf586\ue888ﶊ\ue88c", num),
						68
					},
					{
						PdfNamedAction.b("\uef82\ue084\uf486愈", num),
						69
					},
					{
						PdfNamedAction.b("\uef82\uea84\ue086\ue088\ue88a\uec8c\ue38eﾐﲒ\ue194", num),
						70
					},
					{
						PdfNamedAction.b("\uef82\uf684\ueb86\ue888\uf88a\ue58c", num),
						71
					},
					{
						PdfNamedAction.b("\uee82\ue484\ue486ﮈ\ue48a\ue38c", num),
						72
					},
					{
						PdfNamedAction.b("\uee82\uec84\ue986ﲈ\uf88a", num),
						73
					},
					{
						PdfNamedAction.b("\uee82\uf084", num),
						74
					},
					{
						PdfNamedAction.b("\uee82\uf084\ueb86ﶈ\ue28aﶌ\ue38e\ue890", num),
						75
					},
					{
						PdfNamedAction.b("\ued82\uf184\uee86\ue588\uef8a\ue88c", num),
						76
					},
					{
						PdfNamedAction.b("\ued82\uf084\uea86\ueb88\uee8aﾌﲎ\uf890\uf492ﮔ", num),
						77
					},
					{
						PdfNamedAction.b("\uec82\ue484\ue486ﲈﾊ\ue88c", num),
						78
					},
					{
						PdfNamedAction.b("\uec82\ue684\uee86ﮈ\ue88a\uf88c\ue28e\uf790ﾒ\uf094\uef96", num),
						79
					},
					{
						PdfNamedAction.b("\uec82\ue184\uee86\uec88力\ue88cﲎ\uf890\ue092", num),
						80
					},
					{
						PdfNamedAction.b("\uec82\ue084", num),
						81
					},
					{
						PdfNamedAction.b("\uec82\ue284\ue886\ue788\uee8a\ue68c", num),
						82
					},
					{
						PdfNamedAction.b("\uec82\ue284\uf586\ue888ﶊ\ue88c", num),
						83
					},
					{
						PdfNamedAction.b("\uec82\ueb84\ue286\ue188\uea8a\ue18c\ue98e", num),
						84
					},
					{
						PdfNamedAction.b("\uec82\ueb84\ue286\uf888ﺊ\uec8cﶎ\ue590\uf692\ue794", num),
						85
					},
					{
						PdfNamedAction.b("\uec82\ueb84\ue286愈ﺊﶌ\uea8e\ue390朗杖\ue596", num),
						86
					},
					{
						PdfNamedAction.b("\uec82\uf784\ue386\uef88\uee8a\ue08c\ue68eﾐ朗ﮔ\uf296", num),
						87
					},
					{
						PdfNamedAction.b("\uec82\uf784\ue386\ue488\uea8aﺌ\uec8e\ue490ﾒﲔ練ﲘ", num),
						88
					},
					{
						PdfNamedAction.b("\uec82\uf684\ueb86\ue888\uf88a\ue58c", num),
						89
					},
					{
						PdfNamedAction.b("\uec82\uf184\uee86\ue588\uef8a\ue88c", num),
						90
					},
					{
						PdfNamedAction.b("\uf382\ue484\uf586\ue888\uec8aﾌ\uee8e\ue190ﮒ", num),
						91
					},
					{
						PdfNamedAction.b("\uf382\ue484\uf586\uec88\ue58a\ue18c\uea8e\uf790\ue792", num),
						92
					},
					{
						PdfNamedAction.b("\uf382\ue484\uf586\uec88\ue58aﾌ\ue68e\uf690ﮒ\ue194", num),
						93
					},
					{
						PdfNamedAction.b("\uf382\ue084\uf586\uea88\uee8a\ue38cﮎ", num),
						94
					},
					{
						PdfNamedAction.b("\uf382\ue084\uf586\ue088\ue48a\ue98c", num),
						95
					},
					{
						PdfNamedAction.b("\uf382\ue084\uf586\ue088\ue48a\ue98c\uec8e\uf490ﶒ\ue194\uf296\ueb98ﺚ列", num),
						96
					},
					{
						PdfNamedAction.b("\uf382\ue084\uf586ﶈ\ue38a\ue28c搜\ue290\uf292ﮔ\uf396", num),
						97
					},
					{
						PdfNamedAction.b("\uf382\ue984\uf286愈", num),
						98
					},
					{
						PdfNamedAction.b("\uf382\ue984\uf286愈\ue68a\ue48c\ue18e\ue490\ue092", num),
						99
					},
					{
						PdfNamedAction.b("\uf282\uf084\ue286愈ﾊ\ue48c\ue08eﾐ", num),
						100
					},
					{
						PdfNamedAction.b("\uf282\uf084\ue286愈ﾊ\ue48c\ue08eﾐ\uf792杖\ue096\uf798", num),
						101
					},
					{
						PdfNamedAction.b("\uf282\uf084\ue886ﶈ\uee8a\ue98c\ued8e\ufd90", num),
						102
					},
					{
						PdfNamedAction.b("\uf282\uf084\ue886ﶈ\uee8a\ue98c\ued8e\ufd90\uf192\uf494\ue496ﲘ", num),
						103
					},
					{
						PdfNamedAction.b("\uf282\uf084\ue886ﶈ\uee8a\ue98c\ued8e\ufd90ﾒ\uf094\uf196\ued98", num),
						104
					},
					{
						PdfNamedAction.b("\uf282\uf084\ue886ﶈ\uee8a\ue98c\ued8e\ufd90\ue192ﲔ\uf096\uf198\uef9a", num),
						105
					},
					{
						PdfNamedAction.b("\uf282\uf084\ue886ﶈ\uee8a\ue18c\uea8e\uf790\ue792", num),
						106
					},
					{
						PdfNamedAction.b("\uf282\uf084\ue886ﶈ\uee8aﾌ\ue68e\uf690ﮒ\ue194", num),
						107
					},
					{
						PdfNamedAction.b("\uf282\uf084\ue886ﶈ\uee8aﺌ\ue68eﾐ\uf492璉\uf596\uf898\ue89a\uf89c", num),
						108
					},
					{
						PdfNamedAction.b("\uf282\uf084\ue886ﶈ\uee8aﺌ\ue68eﾐ\uf492璉\uf296", num),
						109
					},
					{
						PdfNamedAction.b("\uf182\ue084\ue086\ue088\uf88a歷\uea8e\ue390\uf692\uf194", num),
						110
					},
					{
						PdfNamedAction.b("\uf182\uec84\ue986\uee88", num),
						111
					},
					{
						PdfNamedAction.b("\uf082\ue684\ue686ﮈ\ue48a\ue38c", num),
						112
					},
					{
						PdfNamedAction.b("\uf082\ue084\ue486ﶈ\ue28a\ue28c\ue18e", num),
						113
					},
					{
						PdfNamedAction.b("\uf082\ue084\uea86\ue088\ue88a\ue28c\ue38eﺐﶒ", num),
						114
					},
					{
						PdfNamedAction.b("\uf082\ue984\ue686愈\ue38a", num),
						115
					},
					{
						PdfNamedAction.b("\uf082\uf584\ue686\uea88\uee8a뮌", num),
						116
					},
					{
						PdfNamedAction.b("\uf082\uf584\ue686\uea88\uee8a", num),
						117
					},
					{
						PdfNamedAction.b("\uf682\ue184\uee86\uec88力\ue88cﲎ\uf890\ue092", num),
						118
					},
					{
						PdfNamedAction.b("\ueb82ﲄ\uf786\ue188\uee8a\ue38c", num),
						119
					},
					{
						PdfNamedAction.b("\uf682\ueb84\ue386\uec88力ﺌ\uec8eﺐ\ue192\uf094", num),
						120
					},
					{
						PdfNamedAction.b("\ue282\ue184\uee86\uec88力\ue88cﲎ\uf890\ue092", num),
						121
					},
					{
						PdfNamedAction.b("\ue282\ue884\uf786\uec88力ﺌ\uee8eﾐ\uf792", num),
						122
					},
					{
						PdfNamedAction.b("슂\ue184\uee86\uec88力\ue88cﲎ\uf890\ue092", num),
						123
					},
					{
						PdfNamedAction.b("횂\ue184\uee86\uec88力\ue88cﲎ\uf890\ue092", num),
						124
					},
					{
						PdfNamedAction.b("\ue282\ue984\ue286\uef88", num),
						125
					},
					{
						PdfNamedAction.b("\ue182\ue084\uf386", num),
						126
					},
					{
						PdfNamedAction.b("\ue482\uec84\uea86\uec88\ue78a", num),
						127
					},
					{
						PdfNamedAction.b("\ue782\ue484\ueb86\uec88ﾊ", num),
						128
					},
					{
						PdfNamedAction.b("\ueb82\ue084", num),
						129
					},
					{
						PdfNamedAction.b("\uf582\ue484\uf186", num),
						130
					},
					{
						PdfNamedAction.b("廬\ue484ﺆ\ue088\ue58a", num),
						131
					},
					{
						PdfNamedAction.b("\ueb82\ue084\uf386", num),
						132
					},
					{
						PdfNamedAction.b("\uf782\ue084\uf386", num),
						133
					},
					{
						PdfNamedAction.b("廒\uea84\ue386", num),
						134
					},
					{
						PdfNamedAction.b("\ue882\ue484\ue186", num),
						135
					},
					{
						PdfNamedAction.b("\ue582\uec84\ue986\ue888\ue78a\ue68c\uee8e\uf790", num),
						136
					},
					{
						PdfNamedAction.b("\uef82\ue484\uea86\uec88\uef8a", num),
						137
					},
					{
						PdfNamedAction.b("\uee82\ue084\uea86", num),
						138
					},
					{
						PdfNamedAction.b("\ue582\uec84\ue986\ue888\ue78a\ue08c\uea8eﲐ", num),
						139
					},
					{
						PdfNamedAction.b("\ued82\uf084\ue986", num),
						140
					},
					{
						PdfNamedAction.b("\ue582\uec84\ue986\ue888\ue78a\ue38c搜ﾐ", num),
						141
					},
					{
						PdfNamedAction.b("\uf082\ue484\uea86\uec88\ue08a\ue58c", num),
						142
					},
					{
						PdfNamedAction.b("\ue282ﲄ\uee86\ue788", num),
						143
					},
					{
						PdfNamedAction.b("\uf382\ue084", num),
						144
					},
					{
						PdfNamedAction.b("\ue582\uec84\ue986\ue888\ue78aﶌ\uea8e", num),
						145
					},
					{
						PdfNamedAction.b("\uf782\uf684\ue686\ued88\ue28a", num),
						146
					},
					{
						PdfNamedAction.b("\ue582\uec84\ue986\ue888\ue78a歷ﲎ\uf090\uf792ﲔ", num),
						147
					},
					{
						PdfNamedAction.b("\uf282\uea84\ue186", num),
						148
					},
					{
						PdfNamedAction.b("\uf182\ue084\uf486\ue188", num),
						149
					},
					{
						PdfNamedAction.b("\uf082\ued84\uee86\ue788", num),
						150
					},
					{
						PdfNamedAction.b("\uf782\ue484\uf186", num),
						151
					},
					{
						PdfNamedAction.b("\uee82\ue484\uf686\ue888\ued8a", num),
						152
					},
					{
						PdfNamedAction.b("\uf382\ue484\uf486\uec88慠", num),
						153
					}
				};
				num2 = 4;
				continue;
			case 8:
			{
				int num3;
				if (spr᱅.ᩏ.TryGetValue(A_0, out num3))
				{
					num2 = 5;
					continue;
				}
				return A_0;
			}
			case 9:
				num2 = 3;
				continue;
			}
			if (A_0 != null)
			{
				num2 = 1;
				continue;
			}
			return A_0;
			IL_1518:
			num2 = 8;
		}
		IL_0056:
		return PdfNamedAction.b("鮢", num);
		IL_0065:
		return PdfNamedAction.b("늂ꪄ뎆", num);
		IL_0074:
		return PdfNamedAction.b("ↂ", num);
		IL_0083:
		return PdfNamedAction.b("徂", num);
		IL_0092:
		return PdfNamedAction.b("悂", num);
		IL_00A1:
		return PdfNamedAction.b("龢", num);
		IL_00B0:
		return PdfNamedAction.b("抇", num);
		IL_00BF:
		return PdfNamedAction.b("箂", num);
		IL_00CE:
		return PdfNamedAction.b("➂", num);
		IL_00DD:
		return PdfNamedAction.b("宇", num);
		IL_00EC:
		return PdfNamedAction.b("殇", num);
		IL_00FB:
		return PdfNamedAction.b("溂", num);
		IL_0EAC:
		return PdfNamedAction.b("䒀", num);
		IL_0EBB:
		return PdfNamedAction.b("\ud882", num);
		IL_0ECA:
		return PdfNamedAction.b("꾂", num);
		IL_0ED9:
		return PdfNamedAction.b("徇", num);
		IL_0EE8:
		return PdfNamedAction.b("枂", num);
		IL_0EF7:
		return PdfNamedAction.b("붂", num);
		IL_0F06:
		return PdfNamedAction.b("\ue382", num);
		IL_0F15:
		return PdfNamedAction.b("뎢", num);
		IL_0F24:
		return PdfNamedAction.b("梂", num);
		IL_0F33:
		return PdfNamedAction.b("䖀", num);
		IL_0F4C:
		return PdfNamedAction.b("厇", num);
		IL_0F5B:
		return PdfNamedAction.b("늃", num);
		IL_0F6A:
		return PdfNamedAction.b("㎂", num);
		IL_0F79:
		return PdfNamedAction.b("ꊢ", num);
		IL_0F88:
		return PdfNamedAction.b("犂", num);
		IL_0FA2:
		return A_0;
		IL_0FA7:
		return PdfNamedAction.b("⾂", num);
		IL_0FB6:
		return PdfNamedAction.b("邢", num);
		IL_0FC5:
		return PdfNamedAction.b("⒂", num);
		IL_0FD4:
		return PdfNamedAction.b("⊂", num);
		IL_0FE3:
		return PdfNamedAction.b("喇", num);
		IL_0FF2:
		return PdfNamedAction.b("ﺂ", num);
		IL_128A:
		return PdfNamedAction.b("掇", num);
		IL_1299:
		return PdfNamedAction.b("ꎢ", num);
		IL_12A8:
		return PdfNamedAction.b("ﾂ", num);
		IL_12B7:
		return PdfNamedAction.b("羂", num);
		IL_12C6:
		return PdfNamedAction.b("떂", num);
		IL_12D5:
		return PdfNamedAction.b("\ude82", num);
		IL_12E4:
		return PdfNamedAction.b("ꮂ", num);
		IL_12F3:
		return PdfNamedAction.b("⪂", num);
		IL_1302:
		return PdfNamedAction.b("冇", num);
		IL_1311:
		return PdfNamedAction.b("뢂", num);
		IL_1320:
		return PdfNamedAction.b("傇", num);
		IL_132F:
		return PdfNamedAction.b("媇", num);
		IL_133E:
		return PdfNamedAction.b("ﾂ", num);
		IL_134D:
		return PdfNamedAction.b("㖂", num);
		IL_135C:
		return PdfNamedAction.b("ꊂ", num);
		IL_136B:
		return PdfNamedAction.b("墀", num);
		IL_137A:
		return PdfNamedAction.b("\udf82", num);
		IL_1389:
		return PdfNamedAction.b("겂", num);
		IL_1398:
		return PdfNamedAction.b("㪂", num);
		IL_13A7:
		return PdfNamedAction.b("릢", num);
		IL_13B6:
		return PdfNamedAction.b("岂", num);
		IL_13C5:
		return PdfNamedAction.b("庀", num);
		IL_13D4:
		return PdfNamedAction.b("\uec82\ue084", num);
		IL_13E3:
		return PdfNamedAction.b("岇", num);
		IL_13F2:
		return PdfNamedAction.b("뾂", num);
		IL_1401:
		return PdfNamedAction.b("꺂", num);
		IL_1410:
		return PdfNamedAction.b("皂", num);
		IL_141F:
		return PdfNamedAction.b("\udc82", num);
		IL_142E:
		return PdfNamedAction.b("늂ꪄ떆", num);
		IL_143D:
		return PdfNamedAction.b("릂", num);
		IL_144C:
		return PdfNamedAction.b("몂", num);
		IL_145B:
		return PdfNamedAction.b("\ua982", num);
		IL_146A:
		return PdfNamedAction.b("뎂", num);
		IL_1479:
		return PdfNamedAction.b("쎂", num);
		IL_1488:
		return PdfNamedAction.b("\ue582\ue984", num);
		IL_1497:
		return PdfNamedAction.b("麢", num);
		IL_14A6:
		return PdfNamedAction.b("ꆂ", num);
		IL_14B5:
		return PdfNamedAction.b("㊂", num);
		IL_14C4:
		return PdfNamedAction.b("玂", num);
		IL_14D3:
		return PdfNamedAction.b("炂", num);
		IL_14E2:
		return PdfNamedAction.b("\ue283", num);
		IL_1547:
		return PdfNamedAction.b("⦂", num);
		IL_1556:
		return PdfNamedAction.b("솃", num);
		IL_1565:
		return PdfNamedAction.b("涂", num);
		IL_1574:
		return PdfNamedAction.b("뺂", num);
		IL_1583:
		return PdfNamedAction.b("醠", num);
		IL_1592:
		return PdfNamedAction.b("\uf882", num);
		IL_15A1:
		return PdfNamedAction.b("垇", num);
		IL_15B0:
		return PdfNamedAction.b("ꢂ", num);
		IL_15BF:
		return PdfNamedAction.b("벂", num);
		IL_15CE:
		return PdfNamedAction.b("殂", num);
		IL_15DD:
		return PdfNamedAction.b("嚇", num);
		IL_15EC:
		return PdfNamedAction.b("ꒂ", num);
		IL_15FB:
		return PdfNamedAction.b("疂", num);
		IL_160A:
		return PdfNamedAction.b("ꎂ", num);
		IL_1619:
		if (true)
		{
		}
		return PdfNamedAction.b("媀", num);
		IL_1630:
		return PdfNamedAction.b("ᆃ", num);
		IL_163F:
		return PdfNamedAction.b("ⶂ", num);
		IL_164E:
		return PdfNamedAction.b("㒂", num);
		IL_165D:
		return PdfNamedAction.b("嶇", num);
		IL_166C:
		return PdfNamedAction.b("馢", num);
		IL_167B:
		return PdfNamedAction.b("Ꚃ", num);
		IL_168A:
		return PdfNamedAction.b("鶢", num);
		IL_1699:
		return PdfNamedAction.b("ꎂ", num);
		IL_16A8:
		return PdfNamedAction.b("憇", num);
		IL_16B7:
		return PdfNamedAction.b("낂", num);
		IL_16C6:
		return PdfNamedAction.b("Ꞃ", num);
		IL_16D5:
		return PdfNamedAction.b("骢", num);
		IL_16E4:
		return PdfNamedAction.b("暇", num);
		IL_16F3:
		return PdfNamedAction.b("咂", num);
		IL_1702:
		return PdfNamedAction.b("몢", num);
		IL_1711:
		return PdfNamedAction.b("뒂", num);
		IL_1720:
		return PdfNamedAction.b("꺂", num);
		IL_1745:
		if (false)
		{
		}
		return PdfNamedAction.b("궂ꮄꦆ", num);
		IL_175A:
		return PdfNamedAction.b("⢂", num);
		IL_1769:
		return PdfNamedAction.b("ꎂ", num);
		IL_1778:
		return PdfNamedAction.b("澂", num);
		IL_1787:
		return PdfNamedAction.b("랂", num);
		IL_1796:
		return PdfNamedAction.b("뮂", num);
		IL_17A5:
		return PdfNamedAction.b("ﶂ", num);
		IL_17B4:
		return PdfNamedAction.b("妀", num);
		IL_17C3:
		return PdfNamedAction.b("妇", num);
		IL_17D2:
		return PdfNamedAction.b("㲂", num);
		IL_17E1:
		return PdfNamedAction.b("ꂂ", num);
		IL_17F0:
		return PdfNamedAction.b("文", num);
		IL_17FF:
		return PdfNamedAction.b("⮂", num);
		IL_180E:
		return PdfNamedAction.b("Ⲃ", num);
		IL_181D:
		return PdfNamedAction.b("抇", num);
		IL_182C:
		return PdfNamedAction.b("冇", num);
		IL_183B:
		return PdfNamedAction.b("鞢醤", num);
		IL_184A:
		return PdfNamedAction.b("㮂", num);
		IL_1859:
		return PdfNamedAction.b("궂", num);
		IL_1868:
		return PdfNamedAction.b("撇", num);
		IL_1877:
		return PdfNamedAction.b("悇", num);
		IL_1886:
		return PdfNamedAction.b("檂", num);
		IL_1895:
		return PdfNamedAction.b("잢", num);
		IL_18A4:
		return PdfNamedAction.b("枇", num);
		IL_18B3:
		return PdfNamedAction.b("ꖂ", num);
		IL_18C2:
		return PdfNamedAction.b("㾁", num);
		IL_18D1:
		return PdfNamedAction.b("ꆢ", num);
		IL_18E0:
		return PdfNamedAction.b("暂", num);
		IL_18EF:
		return PdfNamedAction.b("沂", num);
		IL_18FE:
		return PdfNamedAction.b("墇", num);
		IL_190D:
		return PdfNamedAction.b("늂", num);
		IL_191C:
		return PdfNamedAction.b("\udd82", num);
		IL_192B:
		return PdfNamedAction.b("撂", num);
		IL_193A:
		return PdfNamedAction.b("뚂", num);
		IL_1949:
		return PdfNamedAction.b("㢂", num);
		IL_1958:
		return PdfNamedAction.b("宀", num);
		IL_1967:
		return PdfNamedAction.b("劇", num);
		IL_1976:
		return PdfNamedAction.b("咇", num);
		IL_1985:
		return PdfNamedAction.b("概", num);
		IL_1994:
		return PdfNamedAction.b("ꪂ", num);
		IL_19A3:
		return PdfNamedAction.b("熂", num);
		IL_19B2:
		return PdfNamedAction.b("璂", num);
		IL_19C1:
		string text = "";
		return text + '\u0013';
		IL_19D7:
		return PdfNamedAction.b("檇", num);
		IL_19E6:
		return PdfNamedAction.b("놂", num);
		IL_19F5:
		return PdfNamedAction.b("䞂", num);
		IL_1A04:
		return PdfNamedAction.b("㦂", num);
		IL_1A13:
		return PdfNamedAction.b("瞂", num);
	}

	// Token: 0x06004C1E RID: 19486 RVA: 0x003D3C4C File Offset: 0x003D2C4C
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u1B78()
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
		spr\u1B78.ᜀ = 50;
	}

	// Token: 0x04003626 RID: 13862
	private static int ᜀ;

	// Token: 0x04003627 RID: 13863
	private static Dictionary<string, List<string>> ᜁ;

	// Token: 0x04003628 RID: 13864
	private static List<string> ᜂ;
}
