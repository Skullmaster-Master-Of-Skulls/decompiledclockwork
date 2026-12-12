using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image.input;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.quantization.quantizer;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.roi.encoder
{
	// Token: 0x02000197 RID: 407
	public class ArbROIMaskGenerator : ROIMaskGenerator
	{
		// Token: 0x06000B7E RID: 2942 RVA: 0x000C3904 File Offset: 0x000C2904
		public ArbROIMaskGenerator(ROI[] rois, int nrc, Quantizer src)
			: base(rois, nrc)
		{
			this.ᜁ = new int[nrc][];
			this.ᜀ = src;
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x000C392C File Offset: 0x000C292C
		public override bool getROIMask(DataBlkInt db, Subband sb, int magbits, int c)
		{
			for (;;)
			{
				IL_0000:
				switch (0)
				{
				default:
					for (;;)
					{
						int ulx = db.ulx;
						int uly = db.uly;
						int w = db.w;
						int h = db.h;
						int w2 = sb.w;
						int h2 = sb.h;
						int[] array = (int[])db.Data;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
							{
								int num2;
								if (num2 <= 0)
								{
									num = 10;
									continue;
								}
								int num3 = w;
								num = 11;
								continue;
							}
							case 1:
								if (!this.tileMaskMade[c])
								{
									num = 6;
									continue;
								}
								goto IL_00E3;
							case 2:
								goto IL_00A8;
							case 3:
								goto IL_019E;
							case 4:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0000;
								default:
									if (false)
									{
									}
									goto IL_019E;
								}
								break;
							case 5:
							{
								int num3;
								if (num3 <= 0)
								{
									num = 9;
									continue;
								}
								int num4;
								int[] array2;
								int num5;
								array[num4] = array2[num5];
								num3--;
								num5--;
								num4--;
								num = 2;
								continue;
							}
							case 6:
								this.makeMask(sb, magbits, c);
								this.tileMaskMade[c] = true;
								num = 7;
								continue;
							case 7:
								goto IL_00E3;
							case 8:
							{
								if (!this.ᜅ)
								{
									num = 12;
									continue;
								}
								int[] array2 = this.ᜁ[c];
								int num5 = (uly + h - 1) * w2 + ulx + w - 1;
								int num4 = w * h - 1;
								int num6 = w2 - w;
								int num2 = h;
								num = 3;
								continue;
							}
							case 9:
							{
								if (true)
								{
								}
								int num5;
								int num6;
								num5 -= num6;
								int num2;
								num2--;
								num = 4;
								continue;
							}
							case 10:
								return true;
							case 11:
								goto IL_00A8;
							case 12:
								return false;
							}
							break;
							IL_00A8:
							num = 5;
							continue;
							IL_00E3:
							num = 8;
							continue;
							IL_019E:
							num = 0;
						}
					}
					break;
				}
			}
			return false;
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x000C3B38 File Offset: 0x000C2B38
		public override string ToString()
		{
			int num = 12;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return PdfNamedAction.b("첉\ued8bﶍ\ue48f늑\ue693\uf395ﮗ\uee99ﶛ\uf09d잟힡좣장\udaa7誩ﺫ\ue1ad羚銱\ud9b3ힵ쮷톹鲻\ud9bdꖿ곁ꇃ듅꧇뻉ꏋ볍", num);
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x000C3B8C File Offset: 0x000C2B8C
		public override void makeMask(Subband sb, int magbits, int c)
		{
			int num = 10;
			switch (0)
			{
			default:
				for (;;)
				{
					ROI[] roi_array = this.roi_array;
					int ulcx = sb.ulcx;
					int ulcy = sb.ulcy;
					int w = sb.w;
					int h = sb.h;
					int num2 = 52;
					for (;;)
					{
						int num5;
						int num4;
						int num6;
						int num7;
						int num9;
						int num11;
						int num12;
						int num13;
						int num14;
						int num15;
						int num16;
						int num18;
						int num21;
						int num22;
						int[] array;
						int num23;
						int num24;
						int num25;
						int num26;
						int num27;
						int num28;
						int num30;
						int num31;
						int num32;
						DataBlkInt dataBlkInt;
						int num33;
						switch (num2)
						{
						case 0:
							if (this.ᜃ != null)
							{
								num2 = 123;
								continue;
							}
							goto IL_0DF1;
						case 1:
						{
							int num3;
							if (num3 <= w - 1)
							{
								num2 = 107;
								continue;
							}
							num2 = 85;
							continue;
						}
						case 2:
							num4 = num5;
							goto IL_09FC;
						case 3:
							if (sb.isNode)
							{
								num2 = 105;
								continue;
							}
							return;
						case 4:
							goto IL_0543;
						case 5:
							goto IL_04B5;
						case 6:
						{
							num6 -= ulcx;
							int num3;
							num3 -= ulcx;
							num7 -= ulcy;
							int num8;
							num8 -= ulcy;
							num9 = 0;
							int num10 = 0;
							num2 = 15;
							continue;
						}
						case 7:
							num2 = 70;
							continue;
						case 8:
							num11 -= num12;
							num13--;
							num2 = 26;
							continue;
						case 9:
						{
							int num8;
							if (num8 >= ulcy)
							{
								num2 = 6;
								continue;
							}
							goto IL_0BE1;
						}
						case 10:
							goto IL_0DF1;
						case 11:
							num2 = 100;
							continue;
						case 12:
							if (this.ᜃ.Length < (num14 + 1) / 2)
							{
								num2 = 10;
								continue;
							}
							goto IL_0379;
						case 13:
							if (roi_array[num15].arbShape)
							{
								num2 = 91;
								continue;
							}
							num2 = 68;
							continue;
						case 14:
							if (num7 >= 0)
							{
								num2 = 22;
								continue;
							}
							num2 = 77;
							continue;
						case 15:
							if (num6 < 0)
							{
								num2 = 92;
								continue;
							}
							goto IL_07F9;
						case 16:
							num2 = 13;
							continue;
						case 17:
							goto IL_0DCC;
						case 18:
						{
							int num8;
							if (num8 <= h - 1)
							{
								num2 = 124;
								continue;
							}
							num2 = 83;
							continue;
						}
						case 19:
						{
							int num17;
							if (num16 <= num17)
							{
								num2 = 54;
								continue;
							}
							num2 = 102;
							continue;
						}
						case 20:
						{
							int num19;
							int num20;
							int r;
							if ((num18 - num19) * (num18 - num19) + (num13 - num20) * (num13 - num20) < r * r)
							{
								num2 = 43;
								continue;
							}
							goto IL_0C0C;
						}
						case 21:
							num21 = num7;
							goto IL_0F74;
						case 22:
							num2 = 21;
							continue;
						case 23:
							num13--;
							num2 = 44;
							continue;
						case 24:
							num22 = num6;
							goto IL_0DA5;
						case 25:
							if (this.ᜅ)
							{
								num2 = 47;
								continue;
							}
							return;
						case 26:
							goto IL_02CC;
						case 27:
							if (num11 < 0)
							{
								num2 = 28;
								continue;
							}
							array[num11] = 0;
							num11--;
							num2 = 89;
							continue;
						case 28:
							goto IL_06FB;
						case 29:
							if (num15 < 0)
							{
								num2 = 64;
								continue;
							}
							num2 = 73;
							continue;
						case 30:
							this.ᜅ = true;
							num2 = 133;
							continue;
						case 31:
							num2 = 112;
							continue;
						case 32:
							if (num7 <= ulcy + h)
							{
								num2 = 131;
								continue;
							}
							goto IL_0BE1;
						case 33:
							goto IL_02CC;
						case 34:
							if (num18 <= 0)
							{
								num2 = 86;
								continue;
							}
							num2 = 110;
							continue;
						case 35:
							if (num7 <= ulcy + h)
							{
								num2 = 31;
								continue;
							}
							goto IL_0BE1;
						case 36:
							goto IL_0B11;
						case 37:
							num2 = 59;
							continue;
						case 38:
							num23 = num5;
							goto IL_081B;
						case 39:
						{
							int num3;
							num24 = num3 + 1 - num6;
							goto IL_04ED;
						}
						case 40:
							goto IL_08C3;
						case 41:
							array[num11] = magbits;
							num25++;
							goto IL_04A7;
						case 42:
							if (num7 < 0)
							{
								num2 = 128;
								continue;
							}
							goto IL_057A;
						case 43:
							array[num11] = magbits;
							this.ᜅ = true;
							num2 = 74;
							continue;
						case 44:
							goto IL_0477;
						case 45:
							num2 = 24;
							continue;
						case 46:
						{
							int num8;
							num26 = num8 + 1 - num7;
							goto IL_086A;
						}
						case 47:
							this.ᜀ(sb, w, h, c);
							num2 = 63;
							continue;
						case 48:
						{
							ImgReaderPGM maskPGM;
							if (this.ᜀ.ImgWidth == maskPGM.ImgWidth)
							{
								num2 = 55;
								continue;
							}
							goto IL_0BF8;
						}
						case 49:
							num2 = 79;
							continue;
						case 50:
						{
							int num8;
							if (num8 <= h - 1)
							{
								num2 = 69;
								continue;
							}
							num2 = 117;
							continue;
						}
						case 51:
							if (num13 <= 0)
							{
								num2 = 126;
								continue;
							}
							num18 = num27;
							num2 = 94;
							continue;
						case 52:
							if (w <= h)
							{
								num2 = 37;
								continue;
							}
							num2 = 101;
							continue;
						case 53:
							goto IL_045E;
						case 54:
							num2 = 87;
							continue;
						case 55:
							num2 = 62;
							continue;
						case 56:
							num22 = 0;
							goto IL_0DA5;
						case 57:
						{
							num6 = roi_array[num15].ulx;
							num7 = roi_array[num15].uly;
							int num3 = roi_array[num15].w + num6 - 1;
							int num8 = roi_array[num15].h + num7 - 1;
							num2 = 118;
							continue;
						}
						case 58:
							goto IL_06B1;
						case 59:
							num28 = h;
							goto IL_0E8B;
						case 60:
							goto IL_0F36;
						case 61:
							goto IL_06B1;
						case 62:
						{
							ImgReaderPGM maskPGM;
							if (this.ᜀ.ImgHeight != maskPGM.ImgHeight)
							{
								num2 = 53;
								continue;
							}
							num6 = this.ᜀ.ImgULX;
							num7 = this.ᜀ.ImgULY;
							int num3 = num6 + this.ᜀ.ImgWidth - 1;
							int num8 = num7 + this.ᜀ.ImgHeight - 1;
							num2 = 106;
							continue;
						}
						case 63:
							goto IL_05BA;
						case 64:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_04A7;
							default:
								if (false)
								{
								}
								num2 = 3;
								continue;
							}
							break;
						case 65:
							num24 = w - num6;
							goto IL_04ED;
						case 66:
							goto IL_0BE1;
						case 67:
							num2 = 32;
							continue;
						case 68:
						{
							if (roi_array[num15].rect)
							{
								num2 = 57;
								continue;
							}
							int num19 = roi_array[num15].x - ulcx;
							int num20 = roi_array[num15].y - ulcy;
							int r = roi_array[num15].r;
							num11 = h * w - 1;
							num13 = h - 1;
							num2 = 104;
							continue;
						}
						case 69:
							num2 = 46;
							continue;
						case 70:
						{
							int num29;
							num4 = num29;
							goto IL_09FC;
						}
						case 71:
							if (num18 <= 0)
							{
								num2 = 8;
								continue;
							}
							array[num11] = magbits;
							num18--;
							num11--;
							num2 = 129;
							continue;
						case 72:
							num2 = 96;
							continue;
						case 73:
							if (roi_array[num15].comp == c)
							{
								num2 = 16;
								continue;
							}
							goto IL_0BE1;
						case 74:
							goto IL_0C0C;
						case 75:
						{
							int num29;
							if (num5 <= num29)
							{
								num2 = 7;
								continue;
							}
							num2 = 2;
							continue;
						}
						case 76:
						{
							int num3;
							if (num3 >= ulcx)
							{
								num2 = 127;
								continue;
							}
							goto IL_0BE1;
						}
						case 77:
							num21 = 0;
							goto IL_0F74;
						case 78:
							if (num13 < 0)
							{
								num2 = 103;
								continue;
							}
							num18 = w - 1;
							num2 = 4;
							continue;
						case 79:
							if (this.ᜁ[c].Length < w * h)
							{
								num2 = 60;
								continue;
							}
							array = this.ᜁ[c];
							num11 = w * h - 1;
							num2 = 119;
							continue;
						case 80:
							num2 = 113;
							continue;
						case 81:
							if (num5 <= num16)
							{
								num2 = 11;
								continue;
							}
							num2 = 38;
							continue;
						case 82:
						{
							int num3;
							num30 = num3 + 1 - num6;
							goto IL_0D4B;
						}
						case 83:
							num31 = h - num7;
							goto IL_099B;
						case 84:
							num2 = 39;
							continue;
						case 85:
							num30 = w - num6;
							goto IL_0D4B;
						case 86:
							num11 -= num12;
							num13--;
							num2 = 5;
							continue;
						case 87:
						{
							int num17;
							num32 = num17;
							goto IL_0B90;
						}
						case 88:
						{
							this.ᜅ = true;
							num6 -= ulcx;
							int num3;
							num3 -= ulcx;
							num7 -= ulcy;
							int num8;
							num8 -= ulcy;
							num2 = 130;
							continue;
						}
						case 89:
							goto IL_089F;
						case 90:
							goto IL_0379;
						case 91:
						{
							ImgReaderPGM maskPGM = roi_array[num15].maskPGM;
							num2 = 48;
							continue;
						}
						case 92:
							num9 = -num6;
							num6 = 0;
							num2 = 98;
							continue;
						case 93:
							num2 = 99;
							continue;
						case 94:
							goto IL_0C4B;
						case 95:
							goto IL_0543;
						case 96:
							if (num25 != 0)
							{
								num2 = 30;
								continue;
							}
							goto IL_0BE1;
						case 97:
						{
							int num3;
							if (num3 <= w - 1)
							{
								num2 = 84;
								continue;
							}
							num2 = 65;
							continue;
						}
						case 98:
							goto IL_07F9;
						case 99:
							if (this.ᜂ.Length < (num14 + 1) / 2)
							{
								num2 = 36;
								continue;
							}
							goto IL_0DCC;
						case 100:
							num23 = num16;
							goto IL_081B;
						case 101:
							num28 = w;
							goto IL_0E8B;
						case 102:
							num32 = num16;
							goto IL_0B90;
						case 103:
							goto IL_0BE1;
						case 104:
							goto IL_0477;
						case 105:
						{
							WaveletFilter verWFilter = sb.VerWFilter;
							WaveletFilter horWFilter = sb.HorWFilter;
							num5 = verWFilter.SynLowNegSupport + verWFilter.SynLowPosSupport;
							int num29 = verWFilter.SynHighNegSupport + verWFilter.SynHighPosSupport;
							num16 = horWFilter.SynLowNegSupport + horWFilter.SynLowPosSupport;
							int num17 = horWFilter.SynHighNegSupport + horWFilter.SynHighPosSupport;
							num2 = 75;
							continue;
						}
						case 106:
							if (num6 <= ulcx + w)
							{
								num2 = 67;
								continue;
							}
							goto IL_0BE1;
						case 107:
							num2 = 82;
							continue;
						case 108:
							goto IL_06FB;
						case 109:
						{
							if (num13 <= 0)
							{
								num2 = 72;
								continue;
							}
							int num10;
							dataBlkInt.uly = num10 + num13 - 1;
							ImgReaderPGM maskPGM;
							dataBlkInt = (DataBlkInt)maskPGM.getInternCompData(dataBlkInt, 0);
							int[] dataInt = dataBlkInt.DataInt;
							num18 = num27;
							num2 = 61;
							continue;
						}
						case 110:
						{
							int[] dataInt;
							if (dataInt[num18 - 1] != num33)
							{
								num2 = 41;
								continue;
							}
							goto IL_052A;
						}
						case 111:
							goto IL_08C3;
						case 112:
						{
							int num3;
							if (num3 >= ulcx)
							{
								num2 = 80;
								continue;
							}
							goto IL_0BE1;
						}
						case 113:
						{
							int num8;
							if (num8 >= ulcy)
							{
								num2 = 88;
								continue;
							}
							goto IL_0BE1;
						}
						case 114:
							goto IL_04B5;
						case 115:
							num2 = 35;
							continue;
						case 116:
							if (num18 < 0)
							{
								num2 = 23;
								continue;
							}
							num2 = 20;
							continue;
						case 117:
							num26 = h - num7;
							goto IL_086A;
						case 118:
							if (num6 <= ulcx + w)
							{
								num2 = 115;
								continue;
							}
							goto IL_0BE1;
						case 119:
							goto IL_089F;
						case 120:
							if (this.ᜂ != null)
							{
								num2 = 93;
								continue;
							}
							goto IL_0B11;
						case 121:
							goto IL_052A;
						case 122:
							goto IL_057A;
						case 123:
							num2 = 12;
							continue;
						case 124:
							num2 = 132;
							continue;
						case 125:
							if (this.ᜁ[c] != null)
							{
								num2 = 49;
								continue;
							}
							goto IL_0F36;
						case 126:
							num2 = 66;
							continue;
						case 127:
							num2 = 9;
							continue;
						case 128:
						{
							int num10 = -num7;
							num7 = 0;
							num2 = 122;
							continue;
						}
						case 129:
							goto IL_0C4B;
						case 130:
							if (num6 >= 0)
							{
								num2 = 45;
								continue;
							}
							num2 = 56;
							continue;
						case 131:
							num2 = 76;
							continue;
						case 132:
						{
							int num8;
							num31 = num8 + 1 - num7;
							goto IL_099B;
						}
						case 133:
							goto IL_0BE1;
						}
						break;
						IL_02CC:
						num2 = 51;
						continue;
						IL_0379:
						this.ᜅ = false;
						num15 = roi_array.Length - 1;
						num2 = 111;
						continue;
						IL_0477:
						num2 = 78;
						continue;
						IL_04A7:
						num2 = 121;
						continue;
						IL_04B5:
						num2 = 109;
						continue;
						IL_04ED:
						int num34 = num24;
						num2 = 50;
						continue;
						IL_052A:
						num18--;
						num11--;
						num2 = 58;
						continue;
						IL_0543:
						num2 = 116;
						continue;
						IL_057A:
						num2 = 1;
						continue;
						IL_06B1:
						num2 = 34;
						continue;
						IL_06FB:
						num2 = 120;
						continue;
						IL_07F9:
						num2 = 42;
						continue;
						IL_081B:
						num5 = num23;
						this.ᜄ = new int[num14 + num5];
						num2 = 25;
						continue;
						IL_086A:
						int num35 = num26;
						num11 = (num7 + num35 - 1) * w + num6 + num34 - 1;
						num27 = num34;
						num12 = w - num27;
						num13 = num35;
						num2 = 33;
						continue;
						IL_089F:
						num2 = 27;
						continue;
						IL_08C3:
						num2 = 29;
						continue;
						IL_099B:
						num35 = num31;
						dataBlkInt = new DataBlkInt();
						num33 = -ImgReaderPGM.DC_OFFSET;
						num25 = 0;
						dataBlkInt.ulx = num9;
						dataBlkInt.w = num34;
						dataBlkInt.h = 1;
						num11 = (num7 + num35 - 1) * w + num6 + num34 - 1;
						num27 = num34;
						num12 = w - num27;
						num13 = num35;
						num2 = 114;
						continue;
						IL_09FC:
						num5 = num4;
						num2 = 19;
						continue;
						IL_0B11:
						this.ᜂ = new int[(num14 + 1) / 2];
						num2 = 17;
						continue;
						IL_0B90:
						num16 = num32;
						num2 = 81;
						continue;
						IL_0BE1:
						num15--;
						num2 = 40;
						continue;
						IL_0C0C:
						num18--;
						num11--;
						num2 = 95;
						continue;
						IL_0C4B:
						num2 = 71;
						continue;
						IL_0D4B:
						num34 = num30;
						if (true)
						{
						}
						num2 = 18;
						continue;
						IL_0DA5:
						num6 = num22;
						num2 = 14;
						continue;
						IL_0DCC:
						num2 = 0;
						continue;
						IL_0DF1:
						this.ᜃ = new int[(num14 + 1) / 2];
						num2 = 90;
						continue;
						IL_0E8B:
						num14 = num28;
						num2 = 125;
						continue;
						IL_0F36:
						this.ᜁ[c] = new int[w * h];
						array = this.ᜁ[c];
						num2 = 108;
						continue;
						IL_0F74:
						num7 = num21;
						num2 = 97;
					}
				}
				IL_045E:
				goto IL_0BF8;
				IL_05BA:
				return;
				IL_0BF8:
				throw new ArgumentException(PdfNamedAction.b("솇\ue489ﲋﮍ\ue48f늑ﶓﮕ聯ﶙ鍊뺝솟첡삣蚥盛\ue5a9\ue5ab躭\uddaf펱잳\uddb5颷ힹ즻춽뒿\ue2c1곃Ʂ뻇꿉\ueccb뫍룏럑\uf4d3ꗕ맗럙맛ﻝ鏟诡黣菥", num));
			}
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x000C4B5C File Offset: 0x000C3B5C
		private void ᜀ(Subband A_0, int A_1, int A_2, int A_3)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int ulx = A_0.ulx;
					int uly = A_0.uly;
					int w = A_0.w;
					int h = A_0.h;
					int num = 0;
					int num2 = 0;
					int[] array = this.ᜁ[A_3];
					int[] array2 = this.ᜂ;
					int[] array3 = this.ᜃ;
					int[] array4 = this.ᜄ;
					int num3 = 0;
					int num4 = 49;
					for (;;)
					{
						int num6;
						int num10;
						int num11;
						int num16;
						int num20;
						int num22;
						int num24;
						int num25;
						switch (num4)
						{
						case 0:
							goto IL_066C;
						case 1:
						{
							int num7;
							int num8;
							int num5 = num6 - num3 + 2 * num7 + 1 + num8;
							int num9 = num7;
							num4 = 29;
							continue;
						}
						case 2:
						{
							int num9;
							if (num9 <= 0)
							{
								num4 = 27;
								continue;
							}
							array4[num10] = array[num2];
							num9--;
							num2 -= A_1;
							num10--;
							num4 = 70;
							continue;
						}
						case 3:
							goto IL_0926;
						case 4:
						{
							int num9;
							if (num9 < 0)
							{
								num4 = 62;
								continue;
							}
							int num5;
							num10 = num5;
							int num12;
							num11 = num12;
							num4 = 69;
							continue;
						}
						case 5:
						{
							int num13 = (uly + h) * A_1 + ulx + w - 1;
							int num14 = h - 1;
							num4 = 0;
							continue;
						}
						case 6:
						{
							int num15 = w / 2 - 1;
							int num7 = num15;
							num4 = 102;
							continue;
						}
						case 7:
							goto IL_07BE;
						case 8:
							goto IL_0528;
						case 9:
							goto IL_0416;
						case 10:
						{
							int num8;
							num16 = num8;
							goto IL_0732;
						}
						case 11:
						{
							if (num11 <= 0)
							{
								num4 = 109;
								continue;
							}
							int num17 = array4[num10];
							num4 = 26;
							continue;
						}
						case 12:
							goto IL_0895;
						case 13:
							if (num10 < 0)
							{
								num4 = 125;
								continue;
							}
							array4[num10] = 0;
							num10--;
							num4 = 39;
							continue;
						case 14:
						{
							if (num11 <= 0)
							{
								num4 = 92;
								continue;
							}
							int num17 = array4[num10];
							num4 = 32;
							continue;
						}
						case 15:
						{
							int num17;
							if (num17 > num)
							{
								num4 = 103;
								continue;
							}
							goto IL_0D9B;
						}
						case 16:
						{
							if (num11 <= 0)
							{
								num4 = 73;
								continue;
							}
							int num17 = array4[num10];
							num4 = 20;
							continue;
						}
						case 17:
						{
							if (num3 == 0)
							{
								num4 = 107;
								continue;
							}
							int num7 = (w + 1) / 2 - 1;
							int num15 = w / 2 - 1;
							num4 = 28;
							continue;
						}
						case 18:
						{
							int num15 = h / 2 - 1;
							int num7 = num15;
							num4 = 117;
							continue;
						}
						case 19:
							goto IL_043C;
						case 20:
						{
							int num17;
							if (num17 > num)
							{
								num4 = 40;
								continue;
							}
							goto IL_0895;
						}
						case 21:
						{
							int num14;
							if (num14 < 0)
							{
								num4 = 46;
								continue;
							}
							int num13;
							num13--;
							num2 = num13;
							int num9 = h;
							num10 = num9 - 1 + num6;
							num4 = 63;
							continue;
						}
						case 22:
						{
							int num8;
							int num18;
							if (num18 <= num8)
							{
								num4 = 65;
								continue;
							}
							num4 = 79;
							continue;
						}
						case 23:
						{
							int num9;
							if (num9 < 0)
							{
								num4 = 1;
								continue;
							}
							int num5;
							num10 = num5;
							int num19;
							num11 = num19;
							num4 = 37;
							continue;
						}
						case 24:
						{
							int num15;
							int num9 = num15;
							num4 = 89;
							continue;
						}
						case 25:
							num4 = 43;
							continue;
						case 26:
						{
							int num17;
							if (num17 > num)
							{
								num4 = 95;
								continue;
							}
							goto IL_0784;
						}
						case 27:
						{
							int num15;
							int num18;
							int num5 = num6 + num3 + 2 * num15 + num18;
							int num9 = num15;
							num4 = 42;
							continue;
						}
						case 28:
							if (true)
							{
							}
							goto IL_07E3;
						case 29:
							goto IL_0503;
						case 30:
							return;
						case 31:
						{
							int num21;
							num20 = num21;
							goto IL_037E;
						}
						case 32:
						{
							int num17;
							if (num17 > num)
							{
								num4 = 83;
								continue;
							}
							goto IL_0C77;
						}
						case 33:
						{
							int num9;
							if (num9 < 0)
							{
								num4 = 94;
								continue;
							}
							array[num2] = array2[num9];
							num9--;
							num2--;
							num4 = 113;
							continue;
						}
						case 34:
						{
							int num9;
							if (num9 < 0)
							{
								num4 = 88;
								continue;
							}
							array[num2] = array3[num9];
							num9--;
							num2 -= A_1;
							num4 = 99;
							continue;
						}
						case 35:
						{
							int num14;
							num14--;
							num4 = 120;
							continue;
						}
						case 36:
						{
							int num13;
							num2 = num13;
							int num7;
							int num9 = num7;
							num4 = 81;
							continue;
						}
						case 37:
							goto IL_05C5;
						case 38:
						{
							int num9;
							if (num9 < 0)
							{
								num4 = 36;
								continue;
							}
							int num5;
							num10 = num5;
							int num12;
							num11 = num12;
							num4 = 104;
							continue;
						}
						case 39:
							goto IL_0528;
						case 40:
						{
							int num17;
							num = num17;
							num4 = 12;
							continue;
						}
						case 41:
							if (num10 < w)
							{
								num4 = 5;
								continue;
							}
							array4[num10] = 0;
							num10--;
							num4 = 19;
							continue;
						case 42:
							goto IL_0C2C;
						case 43:
						{
							int num21;
							num22 = num21;
							goto IL_0EF2;
						}
						case 44:
							goto IL_0416;
						case 45:
						{
							int num21;
							int num23;
							if (num23 <= num21)
							{
								num4 = 74;
								continue;
							}
							num4 = 78;
							continue;
						}
						case 46:
							num4 = 82;
							continue;
						case 47:
						{
							int num8;
							int num18;
							if (num18 <= num8)
							{
								num4 = 66;
								continue;
							}
							num4 = 106;
							continue;
						}
						case 48:
						{
							int num9;
							if (num9 < 0)
							{
								num4 = 100;
								continue;
							}
							int num5;
							num10 = num5;
							int num19;
							num11 = num19;
							num4 = 110;
							continue;
						}
						case 49:
						{
							if (!A_0.isNode)
							{
								num4 = 90;
								continue;
							}
							WaveletFilter waveletFilter = A_0.HorWFilter;
							int num23 = waveletFilter.SynLowNegSupport;
							int num21 = waveletFilter.SynHighNegSupport;
							int num18 = waveletFilter.SynLowPosSupport;
							int num8 = waveletFilter.SynHighPosSupport;
							int num19 = num23 + num18 + 1;
							int num12 = num21 + num8 + 1;
							num3 = A_0.ulcx % 2;
							num4 = 126;
							continue;
						}
						case 50:
							goto IL_0BC3;
						case 51:
							goto IL_0BC3;
						case 52:
							num10 = num6 + w - 1 + num24;
							num4 = 124;
							continue;
						case 53:
						{
							int num15 = (h + 1) / 2 - 1;
							int num7 = h / 2 - 1;
							num4 = 3;
							continue;
						}
						case 54:
							goto IL_0D9B;
						case 55:
						{
							if (A_0.ulcy % 2 == 0)
							{
								num4 = 53;
								continue;
							}
							int num7 = (h + 1) / 2 - 1;
							int num15 = h / 2 - 1;
							num4 = 105;
							continue;
						}
						case 56:
						{
							WaveletFilter waveletFilter = A_0.VerWFilter;
							int num23 = waveletFilter.SynLowNegSupport;
							int num21 = waveletFilter.SynHighNegSupport;
							int num18 = waveletFilter.SynLowPosSupport;
							int num8 = waveletFilter.SynHighPosSupport;
							int num19 = num23 + num18 + 1;
							int num12 = num21 + num8 + 1;
							num3 = A_0.ulcy % 2;
							num4 = 121;
							continue;
						}
						case 57:
						{
							int num8;
							num25 = num8;
							goto IL_0AF6;
						}
						case 58:
							if (num10 < 0)
							{
								num4 = 52;
								continue;
							}
							array4[num10] = 0;
							num10--;
							num4 = 85;
							continue;
						case 59:
							goto IL_0C77;
						case 60:
							goto IL_09F7;
						case 61:
							goto IL_066C;
						case 62:
						{
							int num13;
							num2 = num13;
							int num7;
							int num9 = num7;
							num4 = 9;
							continue;
						}
						case 63:
							goto IL_0C31;
						case 64:
							goto IL_08B2;
						case 65:
							num4 = 10;
							continue;
						case 66:
							num4 = 57;
							continue;
						case 67:
						{
							int num9;
							if (num9 < 0)
							{
								num4 = 35;
								continue;
							}
							array[num2] = array2[num9];
							num9--;
							num2 -= A_1;
							num4 = 60;
							continue;
						}
						case 68:
						{
							int num9;
							array2[num9] = num;
							num = 0;
							num9--;
							int num5;
							num5 -= 2;
							num4 = 115;
							continue;
						}
						case 69:
							goto IL_06EB;
						case 70:
							goto IL_0C31;
						case 71:
						{
							if (num11 <= 0)
							{
								num4 = 68;
								continue;
							}
							int num17 = array4[num10];
							num4 = 15;
							continue;
						}
						case 72:
							if (num10 < h)
							{
								num4 = 86;
								continue;
							}
							array4[num10] = 0;
							num10--;
							num4 = 123;
							continue;
						case 73:
						{
							int num9;
							array3[num9] = num;
							num = 0;
							num9--;
							int num5;
							num5 -= 2;
							num4 = 64;
							continue;
						}
						case 74:
							num4 = 31;
							continue;
						case 75:
						{
							int num21;
							int num23;
							if (num23 <= num21)
							{
								num4 = 25;
								continue;
							}
							num4 = 80;
							continue;
						}
						case 76:
							goto IL_08B2;
						case 77:
							goto IL_054D;
						case 78:
						{
							int num23;
							num20 = num23;
							goto IL_037E;
						}
						case 79:
						{
							int num18;
							num16 = num18;
							goto IL_0732;
						}
						case 80:
						{
							int num23;
							num22 = num23;
							goto IL_0EF2;
						}
						case 81:
							goto IL_0CB5;
						case 82:
							if (A_0.isNode)
							{
								num4 = 87;
								continue;
							}
							return;
						case 83:
						{
							int num17;
							num = num17;
							num4 = 59;
							continue;
						}
						case 84:
						{
							int num9;
							if (num9 <= 0)
							{
								num4 = 118;
								continue;
							}
							array4[num10] = array[num2];
							num9--;
							num2--;
							num10--;
							num4 = 50;
							continue;
						}
						case 85:
							goto IL_0461;
						case 86:
						{
							int num13 = (uly + h - 1) * A_1 + ulx + w;
							int num14 = w - 1;
							num4 = 98;
							continue;
						}
						case 87:
							this.ᜀ(A_0.HH, A_1, A_2, A_3);
							this.ᜀ(A_0.LH, A_1, A_2, A_3);
							this.ᜀ(A_0.HL, A_1, A_2, A_3);
							this.ᜀ(A_0.LL, A_1, A_2, A_3);
							num4 = 30;
							continue;
						case 88:
						{
							int num15;
							int num9 = num15;
							num4 = 122;
							continue;
						}
						case 89:
							goto IL_0BE8;
						case 90:
							return;
						case 91:
							goto IL_0503;
						case 92:
						{
							int num9;
							array3[num9] = num;
							num = 0;
							num9--;
							int num5;
							num5 -= 2;
							num4 = 91;
							continue;
						}
						case 93:
							goto IL_0D24;
						case 94:
						{
							int num14;
							num14--;
							num4 = 61;
							continue;
						}
						case 95:
						{
							int num17;
							num = num17;
							num4 = 111;
							continue;
						}
						case 96:
							goto IL_054D;
						case 97:
						{
							int num9;
							if (num9 < 0)
							{
								num4 = 24;
								continue;
							}
							array[num2] = array3[num9];
							num9--;
							num2--;
							num4 = 44;
							continue;
						}
						case 98:
							goto IL_03F1;
						case 99:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0C2C;
							default:
								if (false)
								{
								}
								goto IL_0CB5;
							}
							break;
						case 100:
						{
							int num7;
							int num8;
							int num5 = num6 - num3 + 2 * num7 + 1 + num8;
							int num9 = num7;
							num4 = 76;
							continue;
						}
						case 101:
							goto IL_07E3;
						case 102:
							goto IL_07E3;
						case 103:
						{
							int num17;
							num = num17;
							num4 = 54;
							continue;
						}
						case 104:
							goto IL_070D;
						case 105:
							goto IL_0926;
						case 106:
						{
							int num18;
							num25 = num18;
							goto IL_0AF6;
						}
						case 107:
						{
							int num15 = (w + 1) / 2 - 1;
							int num7 = w / 2 - 1;
							num4 = 101;
							continue;
						}
						case 108:
							goto IL_0461;
						case 109:
						{
							int num9;
							array2[num9] = num;
							num = 0;
							num9--;
							int num5;
							num5 -= 2;
							num4 = 77;
							continue;
						}
						case 110:
							goto IL_07BE;
						case 111:
							goto IL_0784;
						case 112:
							goto IL_06EB;
						case 113:
							goto IL_0BE8;
						case 114:
						{
							int num14;
							if (num14 < 0)
							{
								num4 = 56;
								continue;
							}
							int num13;
							num13 -= A_1;
							num2 = num13;
							int num9 = w;
							num10 = w - 1 + num6;
							num4 = 51;
							continue;
						}
						case 115:
							goto IL_0AD1;
						case 116:
							goto IL_05C5;
						case 117:
							goto IL_0926;
						case 118:
						{
							int num15;
							int num18;
							int num5 = num6 + num3 + 2 * num15 + num18;
							int num9 = num15;
							num4 = 96;
							continue;
						}
						case 119:
							goto IL_070D;
						case 120:
							goto IL_03F1;
						case 121:
							if (A_0.h % 2 == 0)
							{
								num4 = 18;
								continue;
							}
							num4 = 55;
							continue;
						case 122:
							goto IL_09F7;
						case 123:
							goto IL_0D24;
						case 124:
							goto IL_043C;
						case 125:
							num10 = num6 + h - 1 + num24;
							num4 = 93;
							continue;
						case 126:
							if (A_0.w % 2 == 0)
							{
								num4 = 6;
								continue;
							}
							num4 = 17;
							continue;
						}
						break;
						IL_037E:
						num6 = num20;
						num4 = 47;
						continue;
						IL_03F1:
						num4 = 21;
						continue;
						IL_0416:
						num4 = 97;
						continue;
						IL_043C:
						num4 = 41;
						continue;
						IL_0461:
						num4 = 58;
						continue;
						IL_0503:
						num4 = 4;
						continue;
						IL_0528:
						num4 = 13;
						continue;
						IL_054D:
						num4 = 23;
						continue;
						IL_05C5:
						num4 = 11;
						continue;
						IL_066C:
						num4 = 114;
						continue;
						IL_06EB:
						num4 = 14;
						continue;
						IL_070D:
						num4 = 16;
						continue;
						IL_0732:
						num24 = num16;
						num10 = num6 - 1;
						num4 = 108;
						continue;
						IL_0784:
						num11--;
						num10--;
						num4 = 116;
						continue;
						IL_07BE:
						num4 = 71;
						continue;
						IL_07E3:
						num4 = 75;
						continue;
						IL_0895:
						num11--;
						num10--;
						num4 = 119;
						continue;
						IL_08B2:
						num4 = 38;
						continue;
						IL_0926:
						num4 = 45;
						continue;
						IL_09F7:
						num4 = 67;
						continue;
						IL_0AD1:
						num4 = 48;
						continue;
						IL_0C2C:
						goto IL_0AD1;
						IL_0AF6:
						num24 = num25;
						num10 = num6 - 1;
						num4 = 8;
						continue;
						IL_0BC3:
						num4 = 84;
						continue;
						IL_0BE8:
						num4 = 33;
						continue;
						IL_0C31:
						num4 = 2;
						continue;
						IL_0C77:
						num11--;
						num10--;
						num4 = 112;
						continue;
						IL_0CB5:
						num4 = 34;
						continue;
						IL_0D24:
						num4 = 72;
						continue;
						IL_0D9B:
						num11--;
						num10--;
						num4 = 7;
						continue;
						IL_0EF2:
						num6 = num22;
						num4 = 22;
					}
				}
				return;
			}
		}

		// Token: 0x04000BD8 RID: 3032
		private Quantizer ᜀ;

		// Token: 0x04000BD9 RID: 3033
		private string[] \u2609\u0089\u008F\u00A2;

		// Token: 0x04000BDA RID: 3034
		private int[][] ᜁ;

		// Token: 0x04000BDB RID: 3035
		private string \u2460\u009E\u00B0\u009D;

		// Token: 0x04000BDC RID: 3036
		private long \u25D8\u008E\u0095\u008F;

		// Token: 0x04000BDD RID: 3037
		private int[] ᜂ;

		// Token: 0x04000BDE RID: 3038
		private int[] ᜃ;

		// Token: 0x04000BDF RID: 3039
		private long[] \u2460\u0080\u00A2\u008D;

		// Token: 0x04000BE0 RID: 3040
		private int[] ᜄ;

		// Token: 0x04000BE1 RID: 3041
		private bool ᜅ;
	}
}
