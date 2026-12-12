using System;
using System.Collections;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.decoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.io;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream.reader
{
	// Token: 0x02000029 RID: 41
	public class PktDecoder
	{
		// Token: 0x06000118 RID: 280 RVA: 0x0004DBBC File Offset: 0x0004CBBC
		public PktDecoder(DecoderSpecs decSpec, HeaderDecoder hd, RandomAccessIO ehs, BitstreamReaderAgent src, bool isTruncMode, int maxCB)
		{
			this.ᜃ = decSpec;
			this.ᜄ = hd;
			this.ᜇ = ehs;
			this.\u171D = isTruncMode;
			this.ᜆ = new PktHeaderBitReader(ehs);
			this.ᜀ = src;
			this.\u1714 = 0;
			this.\u1716 = false;
			this.\u1715 = maxCB;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x0004DC20 File Offset: 0x0004CC20
		public virtual CBlkInfo[][][][][] restart(int nc, int[] mdl, int nl, CBlkInfo[][][][][] cbI, bool pph, MemoryStream pphbais)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜏ = nc;
					this.ᜎ = nl;
					this.ᜉ = this.ᜀ.TileIdx;
					this.ᜁ = pph;
					this.ᜂ = pphbais;
					this.ᜐ = (bool)this.ᜃ.sops.getTileDef(this.ᜉ);
					this.\u1712 = 0;
					this.ᜑ = (bool)this.ᜃ.ephs.getTileDef(this.ᜉ);
					cbI = new CBlkInfo[nc][][][][];
					this.ᜋ = new int[nc][][][][];
					this.ᜌ = new TagTreeDecoder[nc][][][];
					this.ᜍ = new TagTreeDecoder[nc][][][];
					this.ᜈ = new Coord[nc][];
					this.ᜊ = new PrecInfo[nc][][];
					Coord coord = null;
					int cbULX = this.ᜀ.CbULX;
					int cbULY = this.ᜀ.CbULY;
					int num = 0;
					int num2 = 2;
					for (;;)
					{
						int num4;
						int num5;
						int num6;
						int num7;
						int num8;
						int num9;
						int num10;
						int num11;
						int num14;
						int num15;
						double num16;
						int num18;
						double num19;
						int resULX;
						int resULY;
						int num21;
						int num22;
						switch (num2)
						{
						case 0:
						{
							int num3;
							if (num3 >= num4)
							{
								if (true)
								{
								}
								num2 = 9;
								continue;
							}
							this.ᜍ[num][num5][num3] = new TagTreeDecoder[num6 + 1];
							num3++;
							num2 = 32;
							continue;
						}
						case 1:
							goto IL_05A6;
						case 2:
							goto IL_0865;
						case 3:
							if (num7 > num8)
							{
								num2 = 22;
								continue;
							}
							this.ᜈ[num][num5].x = 0;
							num2 = 35;
							continue;
						case 4:
							num9 = 4;
							goto IL_04C2;
						case 5:
							if (num10 > num11)
							{
								num2 = 11;
								continue;
							}
							this.ᜈ[num][num5].y = 0;
							num2 = 17;
							continue;
						case 6:
							if (num5 != 0)
							{
								num2 = 36;
								continue;
							}
							num2 = 47;
							continue;
						case 7:
						{
							int num12;
							if (num12 >= num6)
							{
								num2 = 46;
								continue;
							}
							SubbandSyn synSubbandTree;
							SubbandSyn subbandSyn = (SubbandSyn)synSubbandTree.getSubbandByIdx(num5, num12);
							coord = subbandSyn.numCb;
							cbI[num][num5][num12] = new CBlkInfo[coord.y][];
							int num13 = 0;
							num2 = 39;
							continue;
						}
						case 8:
							num14 = 0;
							goto IL_0510;
						case 9:
						{
							cbI[num][num5] = new CBlkInfo[num6 + 1][][];
							this.ᜋ[num][num5] = new int[num6 + 1][][];
							this.ᜊ[num][num5] = new PrecInfo[num4];
							this.ᜀ(num, num5, mdl[num]);
							SubbandSyn synSubbandTree = this.ᜀ.getSynSubbandTree(this.ᜉ, num);
							int num12 = num15;
							num2 = 45;
							continue;
						}
						case 10:
							goto IL_07E2;
						case 11:
							this.ᜈ[num][num5].y = (int)Math.Ceiling((double)(num10 - cbULY) / num16) - (int)Math.Floor((double)(num11 - cbULY) / num16);
							num2 = 25;
							continue;
						case 12:
						{
							int num12;
							this.ᜋ[num][num5][num12] = new int[coord.y][];
							int num17 = 0;
							num2 = 40;
							continue;
						}
						case 13:
							goto IL_083F;
						case 14:
						{
							this.ᜍ[num][num5] = new TagTreeDecoder[num4][];
							int num3 = 0;
							num2 = 15;
							continue;
						}
						case 15:
							goto IL_0465;
						case 16:
							num14 = 1;
							goto IL_0510;
						case 17:
							goto IL_0626;
						case 18:
						{
							int num13;
							if (num13 >= coord.y)
							{
								num2 = 12;
								continue;
							}
							int num12;
							cbI[num][num5][num12][num13] = new CBlkInfo[coord.x];
							num13++;
							num2 = 27;
							continue;
						}
						case 19:
							goto IL_0778;
						case 20:
							if (num18 >= num4)
							{
								num2 = 14;
								continue;
							}
							this.ᜌ[num][num5][num18] = new TagTreeDecoder[num6 + 1];
							num18++;
							num2 = 37;
							continue;
						case 21:
							num2 = 16;
							continue;
						case 22:
							this.ᜈ[num][num5].x = (int)Math.Ceiling((double)(num7 - cbULX) / num19) - (int)Math.Floor((double)(num8 - cbULX) / num19);
							num2 = 13;
							continue;
						case 23:
						{
							int num17;
							if (num17 >= coord.y)
							{
								num2 = 44;
								continue;
							}
							int num12;
							this.ᜋ[num][num5][num12][num17] = new int[coord.x];
							num17++;
							num2 = 38;
							continue;
						}
						case 24:
							goto IL_0778;
						case 25:
							goto IL_0626;
						case 26:
							goto IL_081A;
						case 27:
							goto IL_0208;
						case 28:
							goto IL_0826;
						case 29:
						{
							int num20;
							if (num20 < 0)
							{
								num2 = 42;
								continue;
							}
							int num12;
							ArrayUtil.intArraySet(this.ᜋ[num][num5][num12][num20], this.ᜅ);
							num20--;
							num2 = 24;
							continue;
						}
						case 30:
							if (num5 != 0)
							{
								num2 = 21;
								continue;
							}
							num2 = 8;
							continue;
						case 31:
							num++;
							num2 = 33;
							continue;
						case 32:
							goto IL_0465;
						case 33:
							goto IL_0865;
						case 34:
							return cbI;
						case 35:
							goto IL_083F;
						case 36:
							num2 = 4;
							continue;
						case 37:
							goto IL_07E2;
						case 38:
							goto IL_05CC;
						case 39:
							goto IL_0208;
						case 40:
							goto IL_05CC;
						case 41:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0826;
							default:
								if (false)
								{
								}
								goto IL_081A;
							}
							break;
						case 42:
						{
							int num12;
							num12++;
							num2 = 1;
							continue;
						}
						case 43:
							if (num >= nc)
							{
								num2 = 34;
								continue;
							}
							cbI[num] = new CBlkInfo[mdl[num] + 1][][][];
							this.ᜋ[num] = new int[mdl[num] + 1][][][];
							this.ᜌ[num] = new TagTreeDecoder[mdl[num] + 1][][];
							this.ᜍ[num] = new TagTreeDecoder[mdl[num] + 1][][];
							this.ᜈ[num] = new Coord[mdl[num] + 1];
							this.ᜊ[num] = new PrecInfo[mdl[num] + 1][];
							resULX = this.ᜀ.getResULX(num, mdl[num]);
							resULY = this.ᜀ.getResULY(num, mdl[num]);
							num21 = resULX + this.ᜀ.getTileCompWidth(this.ᜉ, num, mdl[num]);
							num22 = resULY + this.ᜀ.getTileCompHeight(this.ᜉ, num, mdl[num]);
							num5 = 0;
							num2 = 26;
							continue;
						case 44:
						{
							int num20 = coord.y - 1;
							num2 = 19;
							continue;
						}
						case 45:
							goto IL_05A6;
						case 46:
							num5++;
							num2 = 41;
							continue;
						case 47:
							num9 = 1;
							goto IL_04C2;
						}
						break;
						IL_0208:
						num2 = 18;
						continue;
						IL_0826:
						if (num5 > mdl[num])
						{
							num2 = 31;
							continue;
						}
						num8 = (int)Math.Ceiling((double)resULX / (double)(1 << mdl[num] - num5));
						num11 = (int)Math.Ceiling((double)resULY / (double)(1 << mdl[num] - num5));
						num7 = (int)Math.Ceiling((double)num21 / (double)(1 << mdl[num] - num5));
						num10 = (int)Math.Ceiling((double)num22 / (double)(1 << mdl[num] - num5));
						num19 = (double)this.getPPX(this.ᜉ, num, num5);
						num16 = (double)this.getPPY(this.ᜉ, num, num5);
						this.ᜈ[num][num5] = new Coord();
						num2 = 3;
						continue;
						IL_0465:
						num2 = 0;
						continue;
						IL_04C2:
						num6 = num9;
						num4 = this.ᜈ[num][num5].x * this.ᜈ[num][num5].y;
						this.ᜌ[num][num5] = new TagTreeDecoder[num4][];
						num18 = 0;
						num2 = 10;
						continue;
						IL_0510:
						num15 = num14;
						num2 = 6;
						continue;
						IL_05A6:
						num2 = 7;
						continue;
						IL_05CC:
						num2 = 23;
						continue;
						IL_0626:
						num2 = 30;
						continue;
						IL_0778:
						num2 = 29;
						continue;
						IL_07E2:
						num2 = 20;
						continue;
						IL_081A:
						num2 = 28;
						continue;
						IL_083F:
						num2 = 5;
						continue;
						IL_0865:
						num2 = 43;
					}
				}
				return cbI;
			}
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0004E51C File Offset: 0x0004D51C
		private void ᜀ(int A_0, int A_1, int A_2)
		{
			switch (0)
			{
			default:
			{
				int num = 45;
				for (;;)
				{
					int num3;
					int num2;
					SubbandSyn subbandSyn;
					int num4;
					int num5;
					int num6;
					int num7;
					int num8;
					int num9;
					CBlkCoordInfo cblkCoordInfo;
					int num11;
					int num10;
					int num13;
					int num12;
					int num15;
					int num14;
					int num16;
					int num17;
					int num18;
					int num19;
					int num20;
					int num21;
					int num22;
					int num24;
					int num25;
					int num26;
					int num28;
					int num27;
					int num29;
					int num30;
					int num31;
					int num32;
					int num33;
					int num34;
					int num35;
					int num36;
					int num38;
					int num39;
					int num40;
					int num41;
					int num42;
					int num43;
					int num44;
					int num45;
					int num46;
					int num47;
					int num48;
					int num49;
					int num50;
					int num51;
					int num52;
					int num53;
					int num55;
					int cbULX;
					int cbULY;
					double num56;
					double num57;
					SubbandSyn synSubbandTree;
					int num58;
					int num59;
					int num60;
					int num61;
					int num62;
					int num63;
					int num64;
					int num65;
					int num66;
					int num67;
					int num68;
					int num70;
					int num71;
					int tilePartULX;
					Coord tile;
					int nomTileWidth;
					int num72;
					int num73;
					int num74;
					int imgULX;
					int num75;
					int compSubsY;
					int imgULY;
					int num76;
					int num77;
					int compSubsX;
					Coord numTiles;
					int num78;
					int num79;
					int num80;
					int num81;
					int num82;
					int num84;
					int num83;
					int tilePartULY;
					int nomTileHeight;
					switch (num)
					{
					case 0:
						goto IL_1920;
					case 1:
						goto IL_1AFC;
					case 2:
						goto IL_0F92;
					case 3:
						num2 = num3;
						goto IL_1F2B;
					case 4:
						num = 141;
						continue;
					case 5:
						num4 = subbandSyn.ulcy;
						goto IL_0A4B;
					case 6:
						if (num5 > num6)
						{
							num = 177;
							continue;
						}
						cblkCoordInfo = new CBlkCoordInfo(num7 - num8, num5 - num9);
						num = 114;
						continue;
					case 7:
						num = 207;
						continue;
					case 8:
						num10 = num11;
						goto IL_1E83;
					case 9:
						num12 = num13;
						goto IL_155F;
					case 10:
						num14 = num15;
						num = 20;
						continue;
					case 11:
						num16 = subbandSyn.ulcx + subbandSyn.w;
						goto IL_09FF;
					case 12:
						num = 3;
						continue;
					case 13:
						if (num3 <= subbandSyn.ulcy + subbandSyn.h)
						{
							num = 12;
							continue;
						}
						num = 128;
						continue;
					case 14:
					{
						if (num17 - num18 <= 0)
						{
							num = 0;
							continue;
						}
						this.ᜌ[A_0][A_1][num19][2] = new TagTreeDecoder(num20 - num21 + 1, num6 - num22 + 1);
						this.ᜍ[A_0][A_1][num19][2] = new TagTreeDecoder(num20 - num21 + 1, num6 - num22 + 1);
						CBlkCoordInfo[][] array = new CBlkCoordInfo[num20 - num21 + 1][];
						int num23 = 0;
						num = 94;
						continue;
					}
					case 15:
						num12 = subbandSyn.ulcx + subbandSyn.w;
						goto IL_155F;
					case 16:
						goto IL_166D;
					case 17:
						num = 199;
						continue;
					case 18:
						goto IL_2443;
					case 19:
						num = 155;
						continue;
					case 20:
						goto IL_08C4;
					case 21:
						if (num24 == num8)
						{
							num = 83;
							continue;
						}
						cblkCoordInfo.uly = subbandSyn.uly + num24 * num25 - (subbandSyn.ulcy - num26);
						num = 235;
						continue;
					case 22:
						num27 = num28;
						goto IL_2296;
					case 23:
						if (num28 <= subbandSyn.ulcy)
						{
							num = 63;
							continue;
						}
						num = 92;
						continue;
					case 24:
						goto IL_2480;
					case 25:
						goto IL_24B7;
					case 26:
						num = 171;
						continue;
					case 27:
						num29 = subbandSyn.ulcy;
						goto IL_1130;
					case 28:
						num30 = subbandSyn.ulcy + subbandSyn.h;
						goto IL_0AA7;
					case 29:
						goto IL_240C;
					case 30:
						if (num31 == num9)
						{
							num = 91;
							continue;
						}
						cblkCoordInfo.ulx = subbandSyn.ulx + num31 * num32 - (subbandSyn.ulcx - num33);
						num = 105;
						continue;
					case 31:
						if (num3 <= subbandSyn.ulcy + subbandSyn.h)
						{
							num = 71;
							continue;
						}
						num = 238;
						continue;
					case 32:
						goto IL_0D55;
					case 33:
						if (num13 <= subbandSyn.ulcx + subbandSyn.w)
						{
							num = 42;
							continue;
						}
						num = 205;
						continue;
					case 34:
						goto IL_20D7;
					case 35:
						num16 = num11;
						goto IL_09FF;
					case 36:
						num34 = subbandSyn.ulcx + subbandSyn.w;
						goto IL_22FE;
					case 37:
						num = 192;
						continue;
					case 38:
						if (true)
						{
						}
						if (num35 > num6)
						{
							num = 148;
							continue;
						}
						cblkCoordInfo = new CBlkCoordInfo(num36 - num8, num35 - num9);
						num = 157;
						continue;
					case 39:
					{
						if (num17 - num18 <= 0)
						{
							num = 159;
							continue;
						}
						this.ᜌ[A_0][A_1][num19][3] = new TagTreeDecoder(num20 - num21 + 1, num6 - num22 + 1);
						this.ᜍ[A_0][A_1][num19][3] = new TagTreeDecoder(num20 - num21 + 1, num6 - num22 + 1);
						CBlkCoordInfo[][] array2 = new CBlkCoordInfo[num20 - num21 + 1][];
						int num37 = 0;
						num = 34;
						continue;
					}
					case 40:
						if (num28 <= subbandSyn.ulcx)
						{
							num = 183;
							continue;
						}
						num = 214;
						continue;
					case 41:
						if (num38 >= subbandSyn.ulcx)
						{
							num = 158;
							continue;
						}
						num = 56;
						continue;
					case 42:
						num = 142;
						continue;
					case 43:
						num = 9;
						continue;
					case 44:
						return;
					case 46:
						num = 35;
						continue;
					case 47:
						num = 254;
						continue;
					case 48:
						if (num28 <= subbandSyn.ulcy)
						{
							num = 165;
							continue;
						}
						num = 210;
						continue;
					case 49:
						if (num36 == num8)
						{
							num = 170;
							continue;
						}
						cblkCoordInfo.uly = subbandSyn.uly + num36 * num25 - (subbandSyn.ulcy - num26);
						num = 153;
						continue;
					case 50:
						num = 166;
						continue;
					case 51:
						num39 = num13;
						goto IL_0F4E;
					case 52:
						goto IL_0C53;
					case 53:
						goto IL_166D;
					case 54:
						goto IL_16A4;
					case 55:
						if (num40 == num41)
						{
							num = 50;
							continue;
						}
						goto IL_08A2;
					case 56:
						num42 = subbandSyn.ulcx;
						goto IL_1088;
					case 57:
						goto IL_1D2F;
					case 58:
						if (num43 == num44)
						{
							num = 222;
							continue;
						}
						goto IL_0826;
					case 59:
						num = 264;
						continue;
					case 60:
						goto IL_20D7;
					case 61:
					{
						CBlkCoordInfo[][] array;
						this.ᜊ[A_0][A_1][num19].cblk[2] = array;
						this.ᜊ[A_0][A_1][num19].nblk[2] = (num20 - num21 + 1) * (num6 - num22 + 1);
						num7 = num21;
						num = 147;
						continue;
					}
					case 62:
						num = 262;
						continue;
					case 63:
						num = 100;
						continue;
					case 64:
						cblkCoordInfo.ulx = subbandSyn.ulx;
						num = 230;
						continue;
					case 65:
						if (num36 > num20)
						{
							num = 59;
							continue;
						}
						num35 = num22;
						num = 67;
						continue;
					case 66:
						if (num45 >= subbandSyn.ulcy)
						{
							num = 136;
							continue;
						}
						num = 5;
						continue;
					case 67:
						goto IL_0F92;
					case 68:
						if (num38 >= subbandSyn.ulcx)
						{
							num = 120;
							continue;
						}
						num = 260;
						continue;
					case 69:
						goto IL_1338;
					case 70:
						num = 160;
						continue;
					case 71:
						num = 103;
						continue;
					case 72:
						num46 = subbandSyn.ulcy + subbandSyn.h;
						goto IL_1629;
					case 73:
						goto IL_0848;
					case 74:
						num47 = subbandSyn.ulcy + subbandSyn.h;
						goto IL_23C8;
					case 75:
						num = 121;
						continue;
					case 76:
						if (num28 <= subbandSyn.ulcx)
						{
							num = 257;
							continue;
						}
						num = 117;
						continue;
					case 77:
						num = 8;
						continue;
					case 78:
						num34 = num13;
						goto IL_22FE;
					case 79:
						num10 = subbandSyn.ulcx + subbandSyn.w;
						goto IL_1E83;
					case 80:
						num47 = num13;
						goto IL_23C8;
					case 81:
						goto IL_2466;
					case 82:
						num48 = subbandSyn.ulcx + subbandSyn.w;
						goto IL_1C21;
					case 83:
						cblkCoordInfo.uly = subbandSyn.uly;
						num = 164;
						continue;
					case 84:
						if (num13 <= subbandSyn.ulcy + subbandSyn.h)
						{
							num = 215;
							continue;
						}
						num = 250;
						continue;
					case 85:
						goto IL_1338;
					case 86:
						goto IL_21D9;
					case 87:
						num49 = subbandSyn.ulcy;
						goto IL_2360;
					case 88:
						goto IL_19FA;
					case 89:
						num = 51;
						continue;
					case 90:
						if (num50 > num20)
						{
							num = 144;
							continue;
						}
						num31 = num22;
						num = 236;
						continue;
					case 91:
						cblkCoordInfo.ulx = subbandSyn.ulx;
						num = 86;
						continue;
					case 92:
						num51 = num28;
						goto IL_1C83;
					case 93:
						num40++;
						num = 256;
						continue;
					case 94:
						goto IL_19FA;
					case 95:
					{
						CBlkCoordInfo[][] array3;
						this.ᜊ[A_0][A_1][num19].cblk[0] = array3;
						this.ᜊ[A_0][A_1][num19].nblk[0] = (num20 - num21 + 1) * (num6 - num22 + 1);
						num36 = num21;
						num = 193;
						continue;
					}
					case 96:
						goto IL_1D2F;
					case 97:
						num52 = num13;
						goto IL_1CEB;
					case 98:
						num53 = num28;
						goto IL_15C1;
					case 99:
						if (num45 >= subbandSyn.ulcy)
						{
							num = 37;
							continue;
						}
						num = 188;
						continue;
					case 100:
						num51 = subbandSyn.ulcy;
						goto IL_1C83;
					case 101:
						num = 115;
						continue;
					case 102:
					{
						int num54;
						if (num54 >= num20 - num21 + 1)
						{
							num = 225;
							continue;
						}
						CBlkCoordInfo[][] array4;
						array4[num54] = new CBlkCoordInfo[num6 - num22 + 1];
						num54++;
						num = 69;
						continue;
					}
					case 103:
						num55 = num3;
						goto IL_118C;
					case 104:
						goto IL_16A4;
					case 105:
						goto IL_21D9;
					case 106:
						num49 = num28;
						goto IL_2360;
					case 107:
					{
						int num23;
						if (num23 >= num20 - num21 + 1)
						{
							num = 61;
							continue;
						}
						CBlkCoordInfo[][] array;
						array[num23] = new CBlkCoordInfo[num6 - num22 + 1];
						num23++;
						num = 88;
						continue;
					}
					case 108:
						goto IL_1D66;
					case 109:
						goto IL_2242;
					case 110:
						num24++;
						num = 104;
						continue;
					case 111:
						goto IL_1DA5;
					case 112:
						num = 14;
						continue;
					case 113:
						num33 = cbULX;
						num26 = cbULY;
						num38 = num33 + num43 * (int)num56;
						num11 = num38 + (int)num56;
						num45 = num26 + num40 * (int)num57;
						num3 = num45 + (int)num57;
						subbandSyn = (SubbandSyn)synSubbandTree.getSubbandByIdx(0, 0);
						num = 265;
						continue;
					case 114:
						if (num5 == num9)
						{
							num = 123;
							continue;
						}
						cblkCoordInfo.ulx = subbandSyn.ulx + num5 * num32 - (subbandSyn.ulcx - num33);
						num = 1;
						continue;
					case 115:
						num27 = subbandSyn.ulcx;
						goto IL_2296;
					case 116:
						goto IL_0D55;
					case 117:
						num58 = num28;
						goto IL_14F7;
					case 118:
						goto IL_2480;
					case 119:
						num = 80;
						continue;
					case 120:
						num = 127;
						continue;
					case 121:
						num59 = num11;
						goto IL_10E4;
					case 122:
						if (num13 <= subbandSyn.ulcx + subbandSyn.w)
						{
							num = 134;
							continue;
						}
						num = 82;
						continue;
					case 123:
						cblkCoordInfo.ulx = subbandSyn.ulx;
						num = 130;
						continue;
					case 124:
						if (num40 > num60)
						{
							num = 44;
							continue;
						}
						num43 = num44;
						num = 118;
						continue;
					case 125:
						if (num61 == num9)
						{
							num = 64;
							continue;
						}
						cblkCoordInfo.ulx = subbandSyn.ulx + num61 * num32 - (subbandSyn.ulcx - num33);
						num = 162;
						continue;
					case 126:
						if (A_1 == 0)
						{
							num = 113;
							continue;
						}
						num33 = 0;
						num26 = cbULY;
						num38 = num33 + num43 * num62;
						num11 = num38 + num62;
						num45 = num26 + num40 * num63;
						num3 = num45 + num63;
						subbandSyn = (SubbandSyn)synSubbandTree.getSubbandByIdx(A_1, 1);
						num = 41;
						continue;
					case 127:
						num64 = num38;
						goto IL_1E27;
					case 128:
						num2 = subbandSyn.ulcy + subbandSyn.h;
						goto IL_1F2B;
					case 129:
						if (num65 - num66 > 0)
						{
							num = 7;
							continue;
						}
						goto IL_125E;
					case 130:
						goto IL_1AFC;
					case 131:
						num67 = subbandSyn.ulcx + subbandSyn.w;
						goto IL_17A6;
					case 132:
						goto IL_125E;
					case 133:
						num68 = subbandSyn.ulcy + subbandSyn.h;
						goto IL_184E;
					case 134:
						num = 181;
						continue;
					case 135:
						goto IL_16C7;
					case 136:
						num = 179;
						continue;
					case 137:
						if (num31 > num6)
						{
							num = 168;
							continue;
						}
						cblkCoordInfo = new CBlkCoordInfo(num50 - num8, num31 - num9);
						num = 30;
						continue;
					case 138:
						goto IL_16C7;
					case 139:
						goto IL_0FD1;
					case 140:
						if (num61 > num6)
						{
							num = 110;
							continue;
						}
						cblkCoordInfo = new CBlkCoordInfo(num24 - num8, num61 - num9);
						num = 125;
						continue;
					case 141:
					{
						if (num17 - num18 <= 0)
						{
							num = 216;
							continue;
						}
						this.ᜌ[A_0][A_1][num19][0] = new TagTreeDecoder(num20 - num21 + 1, num6 - num22 + 1);
						this.ᜍ[A_0][A_1][num19][0] = new TagTreeDecoder(num20 - num21 + 1, num6 - num22 + 1);
						CBlkCoordInfo[][] array3 = new CBlkCoordInfo[num20 - num21 + 1][];
						int num69 = 0;
						num = 52;
						continue;
					}
					case 142:
						num70 = num13;
						goto IL_0E7A;
					case 143:
						num = 237;
						continue;
					case 144:
						goto IL_2466;
					case 145:
						num = 206;
						continue;
					case 146:
						if (num13 <= subbandSyn.ulcy + subbandSyn.h)
						{
							num = 89;
							continue;
						}
						num = 197;
						continue;
					case 147:
						goto IL_1D66;
					case 148:
						num36++;
						num = 139;
						continue;
					case 149:
						if (num13 <= subbandSyn.ulcy + subbandSyn.h)
						{
							num = 19;
							continue;
						}
						num = 72;
						continue;
					case 150:
						num71 = subbandSyn.ulcy;
						goto IL_0EDC;
					case 151:
						if (num38 >= subbandSyn.ulcx)
						{
							num = 252;
							continue;
						}
						num = 202;
						continue;
					case 152:
						num72 = tilePartULX + tile.x * nomTileWidth;
						goto IL_0538;
					case 153:
						goto IL_0DBE;
					case 154:
						if (num65 - num66 > 0)
						{
							num = 112;
							continue;
						}
						goto IL_1920;
					case 155:
						num46 = num13;
						goto IL_1629;
					case 156:
						num73 = subbandSyn.ulcy;
						goto IL_17F2;
					case 157:
						if (num35 == num9)
						{
							num = 217;
							continue;
						}
						cblkCoordInfo.ulx = subbandSyn.ulx + num35 * num32 - (subbandSyn.ulcx - num33);
						num = 116;
						continue;
					case 158:
						num = 174;
						continue;
					case 159:
						goto IL_1FFD;
					case 160:
						num74 = num38;
						goto IL_09A3;
					case 161:
						num72 = imgULX;
						goto IL_0538;
					case 162:
						goto IL_143A;
					case 163:
						cblkCoordInfo.uly = subbandSyn.uly;
						num = 186;
						continue;
					case 164:
						goto IL_14A3;
					case 165:
						num = 150;
						continue;
					case 166:
						if ((num75 - cbULY) % (compSubsY * (int)num57) != 0)
						{
							num = 10;
							continue;
						}
						goto IL_08A2;
					case 167:
						num76 = imgULY;
						goto IL_0586;
					case 168:
						num50++;
						num = 245;
						continue;
					case 169:
						if (num11 <= subbandSyn.ulcx + subbandSyn.w)
						{
							num = 143;
							continue;
						}
						num = 131;
						continue;
					case 170:
						cblkCoordInfo.uly = subbandSyn.uly;
						num = 263;
						continue;
					case 171:
						num68 = num3;
						goto IL_184E;
					case 172:
						goto IL_1B65;
					case 173:
						num29 = num45;
						goto IL_1130;
					case 174:
						num42 = num38;
						goto IL_1088;
					case 175:
						goto IL_0C53;
					case 176:
						if (num7 > num20)
						{
							num = 196;
							continue;
						}
						num5 = num22;
						num = 96;
						continue;
					case 177:
						num7++;
						num = 108;
						continue;
					case 178:
						goto IL_0848;
					case 179:
						num4 = num45;
						goto IL_0A4B;
					case 180:
						num = 152;
						continue;
					case 181:
						num48 = num13;
						goto IL_1C21;
					case 182:
						if ((num77 - cbULX) % (compSubsX * (int)num56) != 0)
						{
							num = 233;
							continue;
						}
						goto IL_0826;
					case 183:
						num = 228;
						continue;
					case 184:
						if (num65 - num66 > 0)
						{
							num = 259;
							continue;
						}
						goto IL_1FFD;
					case 185:
						if (tile.x != numTiles.x - 1)
						{
							num = 258;
							continue;
						}
						goto IL_05C7;
					case 186:
						goto IL_2242;
					case 187:
						goto IL_0606;
					case 188:
						num78 = subbandSyn.ulcy;
						goto IL_1ECF;
					case 189:
						if (num28 <= subbandSyn.ulcx)
						{
							num = 145;
							continue;
						}
						num = 246;
						continue;
					case 190:
						num79 = num38;
						goto IL_174A;
					case 191:
						goto IL_05C7;
					case 192:
						num78 = num45;
						goto IL_1ECF;
					case 193:
						goto IL_0FD1;
					case 194:
						num58 = subbandSyn.ulcx;
						goto IL_14F7;
					case 195:
						return;
					case 196:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_1109;
						default:
							if (false)
							{
							}
							goto IL_1DA5;
						}
						break;
					case 197:
						num39 = subbandSyn.ulcy + subbandSyn.h;
						goto IL_0F4E;
					case 198:
						goto IL_2466;
					case 199:
						num73 = num45;
						goto IL_17F2;
					case 200:
						if (num43 > num80)
						{
							num = 93;
							continue;
						}
						num = 58;
						continue;
					case 201:
					{
						CBlkCoordInfo[][] array2;
						this.ᜊ[A_0][A_1][num19].cblk[3] = array2;
						this.ᜊ[A_0][A_1][num19].nblk[3] = (num20 - num21 + 1) * (num6 - num22 + 1);
						num50 = num21;
						num = 18;
						continue;
					}
					case 202:
						num79 = subbandSyn.ulcx;
						goto IL_174A;
					case 203:
						if (tile.x != 0)
						{
							num = 180;
							continue;
						}
						num = 161;
						continue;
					case 204:
						goto IL_08C4;
					case 205:
						num70 = subbandSyn.ulcx + subbandSyn.w;
						goto IL_0E7A;
					case 206:
						num81 = subbandSyn.ulcx;
						goto IL_0E12;
					case 207:
					{
						if (num17 - num18 <= 0)
						{
							num = 132;
							continue;
						}
						this.ᜌ[A_0][A_1][num19][1] = new TagTreeDecoder(num20 - num21 + 1, num6 - num22 + 1);
						this.ᜍ[A_0][A_1][num19][1] = new TagTreeDecoder(num20 - num21 + 1, num6 - num22 + 1);
						CBlkCoordInfo[][] array4 = new CBlkCoordInfo[num20 - num21 + 1][];
						int num54 = 0;
						num = 85;
						continue;
					}
					case 208:
						num74 = subbandSyn.ulcx;
						goto IL_09A3;
					case 209:
					{
						int num69;
						if (num69 >= num20 - num21 + 1)
						{
							num = 95;
							continue;
						}
						CBlkCoordInfo[][] array3;
						array3[num69] = new CBlkCoordInfo[num6 - num22 + 1];
						num69++;
						num = 175;
						continue;
					}
					case 210:
						num71 = num28;
						goto IL_0EDC;
					case 211:
						goto IL_1B65;
					case 212:
						if (num3 <= subbandSyn.ulcy + subbandSyn.h)
						{
							num = 26;
							continue;
						}
						num = 133;
						continue;
					case 213:
						if (num24 > num20)
						{
							num = 138;
							continue;
						}
						num61 = num22;
						num = 16;
						continue;
					case 214:
						num82 = num28;
						goto IL_1BB9;
					case 215:
						num = 97;
						continue;
					case 216:
						goto IL_0B79;
					case 217:
						cblkCoordInfo.ulx = subbandSyn.ulx;
						num = 32;
						continue;
					case 218:
						if (num45 >= subbandSyn.ulcy)
						{
							num = 17;
							continue;
						}
						num = 156;
						continue;
					case 219:
						num = 78;
						continue;
					case 220:
						cblkCoordInfo.uly = subbandSyn.uly;
						num = 172;
						continue;
					case 221:
						if (num3 <= subbandSyn.ulcy + subbandSyn.h)
						{
							num = 47;
							continue;
						}
						num = 28;
						continue;
					case 222:
						num = 182;
						continue;
					case 223:
						if (num28 <= subbandSyn.ulcy)
						{
							num = 244;
							continue;
						}
						num = 106;
						continue;
					case 224:
						if (tile.y != 0)
						{
							num = 234;
							continue;
						}
						num = 167;
						continue;
					case 225:
					{
						CBlkCoordInfo[][] array4;
						this.ᜊ[A_0][A_1][num19].cblk[1] = array4;
						this.ᜊ[A_0][A_1][num19].nblk[1] = (num20 - num21 + 1) * (num6 - num22 + 1);
						num24 = num21;
						num = 54;
						continue;
					}
					case 226:
					{
						int num37;
						if (num37 >= num20 - num21 + 1)
						{
							num = 201;
							continue;
						}
						CBlkCoordInfo[][] array2;
						array2[num37] = new CBlkCoordInfo[num6 - num22 + 1];
						num37++;
						num = 60;
						continue;
					}
					case 227:
						if (num28 <= subbandSyn.ulcy)
						{
							num = 62;
							continue;
						}
						num = 98;
						continue;
					case 228:
						num82 = subbandSyn.ulcx;
						goto IL_1BB9;
					case 229:
						if (num13 <= subbandSyn.ulcx + subbandSyn.w)
						{
							num = 219;
							continue;
						}
						num = 36;
						continue;
					case 230:
						goto IL_143A;
					case 231:
						if (num45 >= subbandSyn.ulcy)
						{
							num = 239;
							continue;
						}
						num = 27;
						continue;
					case 232:
						if (num65 - num66 > 0)
						{
							num = 4;
							continue;
						}
						goto IL_0B79;
					case 233:
						num83 = num84;
						num = 178;
						continue;
					case 234:
						num = 261;
						continue;
					case 235:
						goto IL_14A3;
					case 236:
						goto IL_240C;
					case 237:
						num67 = num11;
						goto IL_17A6;
					case 238:
						num55 = subbandSyn.ulcy + subbandSyn.h;
						goto IL_118C;
					case 239:
						goto IL_1109;
					case 240:
						if (tile.y != numTiles.y - 1)
						{
							num = 241;
							continue;
						}
						goto IL_0606;
					case 241:
					{
						int y = tile.y;
						num = 187;
						continue;
					}
					case 242:
						if (num50 == num8)
						{
							num = 163;
							continue;
						}
						cblkCoordInfo.uly = subbandSyn.uly + num50 * num25 - (subbandSyn.ulcy - num26);
						num = 109;
						continue;
					case 243:
						if (num11 <= subbandSyn.ulcx + subbandSyn.w)
						{
							num = 75;
							continue;
						}
						num = 255;
						continue;
					case 244:
						num = 87;
						continue;
					case 245:
						goto IL_2443;
					case 246:
						num81 = num28;
						goto IL_0E12;
					case 247:
						if (num11 <= subbandSyn.ulcx + subbandSyn.w)
						{
							num = 77;
							continue;
						}
						num = 79;
						continue;
					case 248:
						if (num11 <= subbandSyn.ulcx + subbandSyn.w)
						{
							num = 46;
							continue;
						}
						num = 11;
						continue;
					case 249:
						if (num13 <= subbandSyn.ulcy + subbandSyn.h)
						{
							num = 119;
							continue;
						}
						num = 74;
						continue;
					case 250:
						num52 = subbandSyn.ulcy + subbandSyn.h;
						goto IL_1CEB;
					case 251:
						if (num28 <= subbandSyn.ulcx)
						{
							num = 101;
							continue;
						}
						num = 22;
						continue;
					case 252:
						num = 190;
						continue;
					case 253:
						if (num13 <= subbandSyn.ulcx + subbandSyn.w)
						{
							num = 43;
							continue;
						}
						num = 15;
						continue;
					case 254:
						num30 = num3;
						goto IL_0AA7;
					case 255:
						num59 = subbandSyn.ulcx + subbandSyn.w;
						goto IL_10E4;
					case 256:
						goto IL_24B7;
					case 257:
						num = 194;
						continue;
					case 258:
					{
						int x = tile.x;
						num = 191;
						continue;
					}
					case 259:
						num = 39;
						continue;
					case 260:
						num64 = subbandSyn.ulcx;
						goto IL_1E27;
					case 261:
						num76 = tilePartULY + tile.y * nomTileHeight;
						goto IL_0586;
					case 262:
						num53 = subbandSyn.ulcy;
						goto IL_15C1;
					case 263:
						goto IL_0DBE;
					case 264:
						goto IL_2466;
					case 265:
						if (num38 >= subbandSyn.ulcx)
						{
							num = 70;
							continue;
						}
						num = 208;
						continue;
					case 266:
						if (num7 == num8)
						{
							num = 220;
							continue;
						}
						cblkCoordInfo.uly = subbandSyn.uly + num7 * num25 - (subbandSyn.ulcy - num26);
						num = 211;
						continue;
					}
					if (this.ᜊ[A_0][A_1].Length == 0)
					{
						num = 195;
						continue;
					}
					tile = this.ᜀ.getTile(null);
					numTiles = this.ᜀ.getNumTiles(null);
					tilePartULX = this.ᜀ.TilePartULX;
					tilePartULY = this.ᜀ.TilePartULY;
					nomTileWidth = this.ᜀ.NomTileWidth;
					nomTileHeight = this.ᜀ.NomTileHeight;
					imgULX = this.ᜄ.ImgULX;
					imgULY = this.ᜄ.ImgULY;
					int imgWidth = this.ᜄ.ImgWidth;
					int imgHeight = this.ᜄ.ImgHeight;
					num = 203;
					continue;
					IL_0538:
					num84 = num72;
					num = 224;
					continue;
					IL_0586:
					num15 = num76;
					num = 185;
					continue;
					IL_05C7:
					num = 240;
					continue;
					IL_0606:
					compSubsX = this.ᜄ.getCompSubsX(A_0);
					compSubsY = this.ᜄ.getCompSubsY(A_0);
					int resULX = this.ᜀ.getResULX(A_0, A_2);
					int resULY = this.ᜀ.getResULY(A_0, A_2);
					int num85 = resULX + this.ᜀ.getTileCompWidth(this.ᜉ, A_0, A_2);
					int num86 = resULY + this.ᜀ.getTileCompHeight(this.ᜉ, A_0, A_2);
					int num87 = A_2 - A_1;
					num77 = (int)Math.Ceiling((double)resULX / (double)(1 << num87));
					num75 = (int)Math.Ceiling((double)resULY / (double)(1 << num87));
					int num88 = (int)Math.Ceiling((double)num85 / (double)(1 << num87));
					int num89 = (int)Math.Ceiling((double)num86 / (double)(1 << num87));
					cbULX = this.ᜀ.CbULX;
					cbULY = this.ᜀ.CbULY;
					num56 = (double)this.getPPX(this.ᜉ, A_0, A_1);
					num57 = (double)this.getPPY(this.ᜉ, A_0, A_1);
					num62 = (int)(num56 / 2.0);
					num63 = (int)(num57 / 2.0);
					PrecInfo[] array5 = this.ᜊ[A_0][A_1];
					num19 = 0;
					num41 = (int)Math.Floor((double)(num75 - cbULY) / num57);
					num60 = (int)Math.Floor((double)(num89 - 1 - cbULY) / num57);
					num44 = (int)Math.Floor((double)(num77 - cbULX) / num56);
					num80 = (int)Math.Floor((double)(num88 - 1 - cbULX) / num56);
					synSubbandTree = this.ᜀ.getSynSubbandTree(this.ᜉ, A_0);
					subbandSyn = null;
					int num90 = (int)num56 << num87;
					int num91 = (int)num57 << num87;
					num40 = num41;
					num = 25;
					continue;
					IL_0826:
					num83 = cbULX + num43 * compSubsX * ((int)num56 << num87);
					num = 73;
					continue;
					IL_0848:
					num = 55;
					continue;
					IL_08A2:
					num14 = cbULY + num40 * compSubsY * ((int)num57 << num87);
					num = 204;
					continue;
					IL_08C4:
					this.ᜊ[A_0][A_1][num19] = new PrecInfo(A_1, (int)((double)cbULX + (double)num43 * num56), (int)((double)cbULY + (double)num40 * num57), (int)num56, (int)num57, num83, num14, num90, num91);
					num = 126;
					continue;
					IL_09A3:
					num66 = num74;
					num = 248;
					continue;
					IL_09FF:
					num65 = num16;
					num = 66;
					continue;
					IL_0A4B:
					num18 = num4;
					num = 221;
					continue;
					IL_0AA7:
					num17 = num30;
					num32 = subbandSyn.nomCBlkW;
					num25 = subbandSyn.nomCBlkH;
					num8 = (int)Math.Floor((double)(subbandSyn.ulcy - num26) / (double)num25);
					num21 = (int)Math.Floor((double)(num18 - num26) / (double)num25);
					num20 = (int)Math.Floor((double)(num17 - 1 - num26) / (double)num25);
					num9 = (int)Math.Floor((double)(subbandSyn.ulcx - num33) / (double)num32);
					num22 = (int)Math.Floor((double)(num66 - num33) / (double)num32);
					num6 = (int)Math.Floor((double)(num65 - 1 - num33) / (double)num32);
					num = 232;
					continue;
					IL_0B79:
					this.ᜊ[A_0][A_1][num19].nblk[0] = 0;
					this.ᜌ[A_0][A_1][num19][0] = new TagTreeDecoder(0, 0);
					this.ᜍ[A_0][A_1][num19][0] = new TagTreeDecoder(0, 0);
					num = 81;
					continue;
					IL_0C53:
					num = 209;
					continue;
					IL_0D55:
					num = 49;
					continue;
					IL_0DBE:
					num28 = num33 + num35 * num32;
					num = 189;
					continue;
					IL_0E12:
					num28 = num81;
					num13 = num33 + (num35 + 1) * num32;
					num = 33;
					continue;
					IL_0E7A:
					num13 = num70;
					cblkCoordInfo.w = num13 - num28;
					num28 = num26 + num36 * num25;
					num = 48;
					continue;
					IL_0EDC:
					num28 = num71;
					num13 = num26 + (num36 + 1) * num25;
					num = 146;
					continue;
					IL_0F4E:
					num13 = num39;
					cblkCoordInfo.h = num13 - num28;
					this.ᜊ[A_0][A_1][num19].cblk[0][num36 - num21][num35 - num22] = cblkCoordInfo;
					num35++;
					num = 2;
					continue;
					IL_0F92:
					num = 38;
					continue;
					IL_0FD1:
					num = 65;
					continue;
					IL_1088:
					num66 = num42;
					num = 243;
					continue;
					IL_10E4:
					num65 = num59;
					num = 231;
					continue;
					IL_1109:
					num = 173;
					continue;
					IL_1130:
					num18 = num29;
					num = 31;
					continue;
					IL_118C:
					num17 = num55;
					num32 = subbandSyn.nomCBlkW;
					num25 = subbandSyn.nomCBlkH;
					num8 = (int)Math.Floor((double)(subbandSyn.ulcy - num26) / (double)num25);
					num21 = (int)Math.Floor((double)(num18 - num26) / (double)num25);
					num20 = (int)Math.Floor((double)(num17 - 1 - num26) / (double)num25);
					num9 = (int)Math.Floor((double)(subbandSyn.ulcx - num33) / (double)num32);
					num22 = (int)Math.Floor((double)(num66 - num33) / (double)num32);
					num6 = (int)Math.Floor((double)(num65 - 1 - num33) / (double)num32);
					num = 129;
					continue;
					IL_125E:
					this.ᜊ[A_0][A_1][num19].nblk[1] = 0;
					this.ᜌ[A_0][A_1][num19][1] = new TagTreeDecoder(0, 0);
					this.ᜍ[A_0][A_1][num19][1] = new TagTreeDecoder(0, 0);
					num = 135;
					continue;
					IL_1338:
					num = 102;
					continue;
					IL_143A:
					num = 21;
					continue;
					IL_14A3:
					num28 = num33 + num61 * num32;
					num = 76;
					continue;
					IL_14F7:
					num28 = num58;
					num13 = num33 + (num61 + 1) * num32;
					num = 253;
					continue;
					IL_155F:
					num13 = num12;
					cblkCoordInfo.w = num13 - num28;
					num28 = num26 + num24 * num25;
					num = 227;
					continue;
					IL_15C1:
					num28 = num53;
					num13 = num26 + (num24 + 1) * num25;
					num = 149;
					continue;
					IL_1629:
					num13 = num46;
					cblkCoordInfo.h = num13 - num28;
					this.ᜊ[A_0][A_1][num19].cblk[1][num24 - num21][num61 - num22] = cblkCoordInfo;
					num61++;
					num = 53;
					continue;
					IL_166D:
					num = 140;
					continue;
					IL_16A4:
					num = 213;
					continue;
					IL_16C7:
					num33 = cbULX;
					num26 = 0;
					num38 = num33 + num43 * num62;
					num11 = num38 + num62;
					num45 = num26 + num40 * num63;
					num3 = num45 + num63;
					subbandSyn = (SubbandSyn)synSubbandTree.getSubbandByIdx(A_1, 2);
					num = 151;
					continue;
					IL_174A:
					num66 = num79;
					num = 169;
					continue;
					IL_17A6:
					num65 = num67;
					num = 218;
					continue;
					IL_17F2:
					num18 = num73;
					num = 212;
					continue;
					IL_184E:
					num17 = num68;
					num32 = subbandSyn.nomCBlkW;
					num25 = subbandSyn.nomCBlkH;
					num8 = (int)Math.Floor((double)(subbandSyn.ulcy - num26) / (double)num25);
					num21 = (int)Math.Floor((double)(num18 - num26) / (double)num25);
					num20 = (int)Math.Floor((double)(num17 - 1 - num26) / (double)num25);
					num9 = (int)Math.Floor((double)(subbandSyn.ulcx - num33) / (double)num32);
					num22 = (int)Math.Floor((double)(num66 - num33) / (double)num32);
					num6 = (int)Math.Floor((double)(num65 - 1 - num33) / (double)num32);
					num = 154;
					continue;
					IL_1920:
					this.ᜊ[A_0][A_1][num19].nblk[2] = 0;
					this.ᜌ[A_0][A_1][num19][2] = new TagTreeDecoder(0, 0);
					this.ᜍ[A_0][A_1][num19][2] = new TagTreeDecoder(0, 0);
					num = 111;
					continue;
					IL_19FA:
					num = 107;
					continue;
					IL_1AFC:
					num = 266;
					continue;
					IL_1B65:
					num28 = num33 + num5 * num32;
					num = 40;
					continue;
					IL_1BB9:
					num28 = num82;
					num13 = num33 + (num5 + 1) * num32;
					num = 122;
					continue;
					IL_1C21:
					num13 = num48;
					cblkCoordInfo.w = num13 - num28;
					num28 = num26 + num7 * num25;
					num = 23;
					continue;
					IL_1C83:
					num28 = num51;
					num13 = num26 + (num7 + 1) * num25;
					num = 84;
					continue;
					IL_1CEB:
					num13 = num52;
					cblkCoordInfo.h = num13 - num28;
					this.ᜊ[A_0][A_1][num19].cblk[2][num7 - num21][num5 - num22] = cblkCoordInfo;
					num5++;
					num = 57;
					continue;
					IL_1D2F:
					num = 6;
					continue;
					IL_1D66:
					num = 176;
					continue;
					IL_1DA5:
					num33 = 0;
					num26 = 0;
					num38 = num33 + num43 * num62;
					num11 = num38 + num62;
					num45 = num26 + num40 * num63;
					num3 = num45 + num63;
					subbandSyn = (SubbandSyn)synSubbandTree.getSubbandByIdx(A_1, 3);
					num = 68;
					continue;
					IL_1E27:
					num66 = num64;
					num = 247;
					continue;
					IL_1E83:
					num65 = num10;
					num = 99;
					continue;
					IL_1ECF:
					num18 = num78;
					num = 13;
					continue;
					IL_1F2B:
					num17 = num2;
					num32 = subbandSyn.nomCBlkW;
					num25 = subbandSyn.nomCBlkH;
					num8 = (int)Math.Floor((double)(subbandSyn.ulcy - num26) / (double)num25);
					num21 = (int)Math.Floor((double)(num18 - num26) / (double)num25);
					num20 = (int)Math.Floor((double)(num17 - 1 - num26) / (double)num25);
					num9 = (int)Math.Floor((double)(subbandSyn.ulcx - num33) / (double)num32);
					num22 = (int)Math.Floor((double)(num66 - num33) / (double)num32);
					num6 = (int)Math.Floor((double)(num65 - 1 - num33) / (double)num32);
					num = 184;
					continue;
					IL_1FFD:
					this.ᜊ[A_0][A_1][num19].nblk[3] = 0;
					this.ᜌ[A_0][A_1][num19][3] = new TagTreeDecoder(0, 0);
					this.ᜍ[A_0][A_1][num19][3] = new TagTreeDecoder(0, 0);
					num = 198;
					continue;
					IL_20D7:
					num = 226;
					continue;
					IL_21D9:
					num = 242;
					continue;
					IL_2242:
					num28 = num33 + num31 * num32;
					num = 251;
					continue;
					IL_2296:
					num28 = num27;
					num13 = num33 + (num31 + 1) * num32;
					num = 229;
					continue;
					IL_22FE:
					num13 = num34;
					cblkCoordInfo.w = num13 - num28;
					num28 = num26 + num50 * num25;
					num = 223;
					continue;
					IL_2360:
					num28 = num49;
					num13 = num26 + (num50 + 1) * num25;
					num = 249;
					continue;
					IL_23C8:
					num13 = num47;
					cblkCoordInfo.h = num13 - num28;
					this.ᜊ[A_0][A_1][num19].cblk[3][num50 - num21][num31 - num22] = cblkCoordInfo;
					num31++;
					num = 29;
					continue;
					IL_240C:
					num = 137;
					continue;
					IL_2443:
					num = 90;
					continue;
					IL_2466:
					num43++;
					num19++;
					num = 24;
					continue;
					IL_2480:
					num = 200;
					continue;
					IL_24B7:
					num = 124;
				}
				return;
			}
			}
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00050A04 File Offset: 0x0004FA04
		public virtual int getNumPrecinct(int c, int r)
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
			return this.ᜈ[c][r].x * this.ᜈ[c][r].y;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00050A60 File Offset: 0x0004FA60
		public virtual bool readPktHead(int l, int r, int c, int p, CBlkInfo[][][] cbI, int[] nb)
		{
			switch (0)
			{
			default:
			{
				int tileIdx;
				for (;;)
				{
					int num = 0;
					int pos = this.ᜇ.Pos;
					int num2 = 69;
					for (;;)
					{
						int num10;
						int num15;
						int num16;
						bool flag2;
						int num17;
						int num19;
						int num20;
						int num21;
						int num22;
						int num23;
						int num24;
						SubbandSyn synSubbandTree;
						int num25;
						SubbandSyn subbandSyn;
						int num26;
						switch (num2)
						{
						case 0:
						{
							PktHeaderBitReader pktHeaderBitReader = new PktHeaderBitReader(this.ᜂ);
							num2 = 19;
							continue;
						}
						case 1:
							goto IL_041B;
						case 2:
							if (this.\u1715 == -1)
							{
								num2 = 48;
								continue;
							}
							return false;
						case 3:
							goto IL_1431;
						case 4:
							try
							{
								num2 = 58;
								bool flag;
								for (;;)
								{
									PktHeaderBitReader pktHeaderBitReader;
									int num3;
									int num4;
									CBlkInfo cblkInfo;
									int num6;
									int num7;
									int num9;
									int num11;
									PrecInfo precInfo;
									switch (num2)
									{
									case 0:
										if (num3 > nb[tileIdx])
										{
											num2 = 67;
											continue;
										}
										goto IL_112C;
									case 1:
										if (this.\u1715 == -1)
										{
											num2 = 80;
											continue;
										}
										goto IL_112C;
									case 2:
										goto IL_1103;
									case 3:
										goto IL_082B;
									case 4:
									{
										if ((num4 & StdEntropyCoderOptions.OPT_TERM_PASS) != 0)
										{
											num2 = 12;
											continue;
										}
										int num5 = cblkInfo.ctp - num6 - 1;
										num7 = cblkInfo.ctp - num6;
										int num8 = 0;
										num2 = 44;
										continue;
									}
									case 5:
									{
										Coord idx;
										num9 = pktHeaderBitReader.ᜀ(this.ᜋ[c][r][num10][idx.y][idx.x] + MathUtil.log2(num6));
										num2 = 7;
										continue;
									}
									case 6:
										goto IL_0E86;
									case 7:
										goto IL_082B;
									case 8:
									{
										this.\u1716 = true;
										this.\u1717 = tileIdx;
										this.\u1718 = c;
										this.\u1719 = num10;
										this.\u171A = r;
										Coord idx;
										this.\u171B = idx.x;
										this.\u171C = idx.y;
										num2 = 70;
										continue;
									}
									case 9:
										goto IL_1103;
									case 10:
										if (num7 >= StdEntropyCoderOptions.FIRST_BYPASS_PASS_IDX - 1)
										{
											num2 = 37;
											continue;
										}
										goto IL_0FBD;
									case 11:
										if (!this.\u1716)
										{
											num2 = 34;
											continue;
										}
										goto IL_0FFD;
									case 12:
									{
										num7 = cblkInfo.ctp - num6;
										int num8 = 0;
										num2 = 52;
										continue;
									}
									case 13:
										goto IL_0B72;
									case 14:
										if (cblkInfo.ctp <= StdEntropyCoderOptions.FIRST_BYPASS_PASS_IDX)
										{
											num2 = 77;
											continue;
										}
										num11 = 1;
										num7 = cblkInfo.ctp - num6;
										num2 = 17;
										continue;
									case 15:
									{
										int num12;
										if (num12 == 2)
										{
											num2 = 6;
											continue;
										}
										goto IL_0993;
									}
									case 16:
										num2 = 78;
										continue;
									case 17:
										goto IL_0E08;
									case 18:
									{
										Coord idx;
										int num13 = this.ᜋ[c][r][num10][idx.y][idx.x];
										int num5;
										num3 = pktHeaderBitReader.ᜀ(num13 + MathUtil.log2(num7 - num5));
										int num8;
										cblkInfo.segLen[l][num8] = num3;
										num9 += num3;
										num5 = num7;
										num8++;
										num2 = 46;
										continue;
									}
									case 19:
										goto IL_1138;
									case 20:
										goto IL_0993;
									case 21:
									{
										int num14;
										cblkInfo.msbSkipped = num14 - 2;
										num6 = 1;
										cblkInfo.addNTP(l, 0);
										this.\u1714++;
										num2 = 49;
										continue;
									}
									case 22:
										goto IL_0780;
									case 23:
										goto IL_1103;
									case 24:
										num2 = 15;
										continue;
									case 25:
									{
										Coord idx;
										int num13 = this.ᜋ[c][r][num10][idx.y][idx.x];
										int num5;
										num3 = pktHeaderBitReader.ᜀ(num13 + MathUtil.log2(num7 - num5));
										num9 += num3;
										int num8;
										cblkInfo.segLen[l][num8] = num3;
										num2 = 73;
										continue;
									}
									case 26:
										if (cblkInfo.ctp == 0)
										{
											num2 = 30;
											continue;
										}
										cblkInfo.pktIdx[l] = this.\u1712;
										num2 = 41;
										continue;
									case 27:
									{
										if (num3 > l)
										{
											num2 = 60;
											continue;
										}
										num3 = 1;
										int num14 = 1;
										num2 = 79;
										continue;
									}
									case 28:
										num2 = 55;
										continue;
									case 29:
										goto IL_1103;
									case 30:
										goto IL_10CC;
									case 31:
										if (num7 >= StdEntropyCoderOptions.FIRST_BYPASS_PASS_IDX - 1)
										{
											num2 = 66;
											continue;
										}
										goto IL_0993;
									case 32:
										if (num7 >= cblkInfo.ctp - 1)
										{
											num2 = 25;
											continue;
										}
										num2 = 10;
										continue;
									case 33:
										if (l == 0)
										{
											num2 = 53;
											continue;
										}
										cblkInfo.off[l] = (cblkInfo.len[l] = 0);
										cblkInfo.ctp -= cblkInfo.ntp[l];
										cblkInfo.ntp[l] = 0;
										cblkInfo.pktIdx[l] = -1;
										num2 = 87;
										continue;
									case 34:
										num2 = 57;
										continue;
									case 35:
										goto IL_0F41;
									case 36:
									{
										int num14;
										if (num3 < num14)
										{
											num2 = 21;
											continue;
										}
										TagTreeDecoder tagTreeDecoder;
										num3 = tagTreeDecoder.update(num15, num16, num14, pktHeaderBitReader);
										num14++;
										num2 = 61;
										continue;
									}
									case 37:
									{
										int num12 = (num7 + StdEntropyCoderOptions.NUM_EMPTY_PASSES_IN_MS_BP) % StdEntropyCoderOptions.NUM_PASSES;
										num2 = 43;
										continue;
									}
									case 38:
										num3 = pktHeaderBitReader.ᜀ(5);
										num6 += num3;
										num2 = 48;
										continue;
									case 39:
										goto IL_0A35;
									case 40:
										if ((num4 & StdEntropyCoderOptions.OPT_BYPASS) != 0)
										{
											num2 = 50;
											continue;
										}
										num11 = 1;
										num2 = 64;
										continue;
									case 41:
										goto IL_09C4;
									case 42:
									{
										Coord idx;
										cblkInfo = (cbI[num10][idx.y][idx.x] = new CBlkInfo(precInfo.cblk[num10][num15][num16].ulx, precInfo.cblk[num10][num15][num16].uly, precInfo.cblk[num10][num15][num16].w, precInfo.cblk[num10][num15][num16].h, this.ᜎ));
										num2 = 85;
										continue;
									}
									case 43:
									{
										int num12;
										if (num12 != 0)
										{
											num2 = 18;
											continue;
										}
										goto IL_0FBD;
									}
									case 44:
										goto IL_0A35;
									case 45:
										goto IL_0E08;
									case 46:
										goto IL_0FBD;
									case 47:
										if (cblkInfo == null)
										{
											num2 = 42;
											continue;
										}
										goto IL_0D87;
									case 48:
										if (num3 == 31)
										{
											num2 = 51;
											continue;
										}
										goto IL_0780;
									case 49:
										if (this.\u1715 != -1)
										{
											num2 = 59;
											continue;
										}
										goto IL_0FFD;
									case 50:
										num2 = 14;
										continue;
									case 51:
										num6 += pktHeaderBitReader.ᜀ(7);
										num2 = 22;
										continue;
									case 52:
										goto IL_0BBB;
									case 53:
									{
										Coord idx;
										cbI[num10][idx.y][idx.x] = null;
										num2 = 35;
										continue;
									}
									case 54:
										num11 = num6;
										num2 = 9;
										continue;
									case 55:
										goto IL_0EA7;
									case 56:
										goto IL_0FFD;
									case 57:
										if (this.\u1714 == this.\u1715)
										{
											num2 = 8;
											continue;
										}
										goto IL_0FFD;
									case 59:
										num2 = 11;
										continue;
									case 60:
										num2 = 13;
										continue;
									case 61:
										goto IL_0B95;
									case 62:
									{
										int num12;
										if (num12 != 1)
										{
											num2 = 24;
											continue;
										}
										goto IL_0E86;
									}
									case 63:
										if (num7 >= cblkInfo.ctp - 1)
										{
											num2 = 72;
											continue;
										}
										num2 = 31;
										continue;
									case 64:
										goto IL_1103;
									case 65:
										num6++;
										num3 = pktHeaderBitReader.ᜀ(2);
										num6 += num3;
										num2 = 82;
										continue;
									case 66:
									{
										int num12 = (num7 + StdEntropyCoderOptions.NUM_EMPTY_PASSES_IN_MS_BP) % StdEntropyCoderOptions.NUM_PASSES;
										num2 = 62;
										continue;
									}
									case 67:
										nb[tileIdx] = 0;
										num2 = 33;
										continue;
									case 68:
										goto IL_0BBB;
									case 69:
										num6++;
										num2 = 81;
										continue;
									case 70:
										goto IL_0FFD;
									case 71:
										num2 = 1;
										continue;
									case 72:
										num2 = 2;
										continue;
									case 73:
										goto IL_082B;
									case 74:
										if (this.\u171D)
										{
											num2 = 71;
											continue;
										}
										goto IL_112C;
									case 75:
										num2 = 3;
										continue;
									case 76:
										num2 = 26;
										continue;
									case 77:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_09C4;
										default:
											if (false)
											{
											}
											num11 = 1;
											num2 = 29;
											continue;
										}
										break;
									case 78:
										if (num11 == 1)
										{
											num2 = 5;
											continue;
										}
										cblkInfo.segLen[l] = new int[num11];
										num9 = 0;
										num2 = 4;
										continue;
									case 79:
										goto IL_0B95;
									case 80:
										num3 = this.ᜇ.Pos - pos;
										num2 = 0;
										continue;
									case 81:
										if (pktHeaderBitReader.ᜀ() == 1)
										{
											num2 = 65;
											continue;
										}
										goto IL_0780;
									case 82:
										if (num3 == 3)
										{
											num2 = 38;
											continue;
										}
										goto IL_0780;
									case 83:
									{
										if (num7 >= cblkInfo.ctp)
										{
											num2 = 75;
											continue;
										}
										Coord idx;
										int num13 = this.ᜋ[c][r][num10][idx.y][idx.x];
										num3 = pktHeaderBitReader.ᜀ(num13);
										int num8;
										cblkInfo.segLen[l][num8] = num3;
										num9 += num3;
										num7++;
										num8++;
										num2 = 68;
										continue;
									}
									case 84:
									{
										if (pktHeaderBitReader.ᜀ() == 0)
										{
											num2 = 16;
											continue;
										}
										Coord idx;
										this.ᜋ[c][r][num10][idx.y][idx.x]++;
										num2 = 23;
										continue;
									}
									case 85:
										goto IL_0D87;
									case 86:
										if ((num4 & StdEntropyCoderOptions.OPT_TERM_PASS) != 0)
										{
											num2 = 54;
											continue;
										}
										num2 = 40;
										continue;
									case 87:
										goto IL_0F41;
									case 88:
										goto IL_0F50;
									case 89:
										if (pktHeaderBitReader.ᜀ() == 1)
										{
											num2 = 69;
											continue;
										}
										goto IL_0780;
									}
									if (cblkInfo != null)
									{
										num2 = 76;
										continue;
									}
									goto IL_10CC;
									IL_0780:
									cblkInfo.addNTP(l, num6);
									num += num6;
									this.\u1713[num10].Add(precInfo.cblk[num10][num15][num16]);
									num4 = (int)this.ᜃ.ecopts.getTileCompVal(tileIdx, c);
									num2 = 86;
									continue;
									IL_09C4:
									if (pktHeaderBitReader.ᜀ() != 1)
									{
										num2 = 28;
										continue;
									}
									num6 = 1;
									num2 = 56;
									continue;
									IL_082B:
									cblkInfo.len[l] = num9;
									num2 = 74;
									continue;
									IL_0993:
									num7++;
									num2 = 45;
									continue;
									IL_0A35:
									num2 = 32;
									continue;
									IL_0B95:
									num2 = 36;
									continue;
									IL_0BBB:
									num2 = 83;
									continue;
									IL_0D87:
									cblkInfo.pktIdx[l] = this.\u1712;
									TagTreeDecoder tagTreeDecoder2;
									num3 = tagTreeDecoder2.update(num15, num16, l + 1, pktHeaderBitReader);
									num2 = 27;
									continue;
									IL_0E08:
									num2 = 63;
									continue;
									IL_0E86:
									num11++;
									num2 = 20;
									continue;
									IL_0F41:
									flag = true;
									num2 = 88;
									continue;
									IL_0FBD:
									num7++;
									num2 = 39;
									continue;
									IL_0FFD:
									num2 = 89;
									continue;
									IL_10CC:
									num2 = 47;
									continue;
									IL_1103:
									num2 = 84;
									continue;
									IL_112C:
									num2 = 19;
								}
								IL_0B72:
								IL_0EA7:
								goto IL_01BC;
								IL_0F50:
								return flag;
								IL_1138:
								goto IL_01BC;
							}
							catch (EndOfStreamException)
							{
								if (l == 0)
								{
									Coord idx;
									cbI[num10][idx.y][idx.x] = null;
								}
								else
								{
									CBlkInfo cblkInfo;
									cblkInfo.off[l] = (cblkInfo.len[l] = 0);
									cblkInfo.ctp -= cblkInfo.ntp[l];
									cblkInfo.ntp[l] = 0;
									cblkInfo.pktIdx[l] = -1;
								}
								return true;
							}
							goto IL_11A2;
							IL_01BC:
							num16++;
							num2 = 41;
							continue;
						case 5:
							num2 = 57;
							continue;
						case 6:
							return true;
						case 7:
						{
							if (!flag2)
							{
								num2 = 53;
								continue;
							}
							PrecInfo precInfo = this.ᜊ[c][r][p];
							PktHeaderBitReader pktHeaderBitReader;
							pktHeaderBitReader.sync();
							num2 = 24;
							continue;
						}
						case 8:
							if (this.\u171D)
							{
								num2 = 5;
								continue;
							}
							goto IL_1436;
						case 9:
						{
							this.\u1713 = new ArrayList[num17 + 1];
							int num18 = num19;
							num2 = 26;
							continue;
						}
						case 10:
						{
							PktHeaderBitReader pktHeaderBitReader;
							this.readEPHMarker(pktHeaderBitReader);
							num2 = 27;
							continue;
						}
						case 11:
						{
							int num3;
							if (num3 > nb[tileIdx])
							{
								num2 = 42;
								continue;
							}
							nb[tileIdx] -= num3;
							num2 = 33;
							continue;
						}
						case 12:
							goto IL_0499;
						case 13:
							num2 = 63;
							continue;
						case 14:
							goto IL_11A2;
						case 15:
							num20 = 4;
							goto IL_0278;
						case 16:
							this.\u1712++;
							num2 = 8;
							continue;
						case 17:
							goto IL_039D;
						case 18:
						{
							TagTreeDecoder tagTreeDecoder2 = this.ᜌ[c][r][p][num10];
							TagTreeDecoder tagTreeDecoder = this.ᜍ[c][r][p][num10];
							num2 = 74;
							continue;
						}
						case 19:
							goto IL_1525;
						case 20:
							num21 = 0;
							goto IL_1548;
						case 21:
							if (this.\u171D)
							{
								num2 = 78;
								continue;
							}
							return false;
						case 22:
							if (this.\u1713 != null)
							{
								num2 = 40;
								continue;
							}
							goto IL_15BE;
						case 23:
							if (r != 0)
							{
								num2 = 56;
								continue;
							}
							num2 = 37;
							continue;
						case 24:
						{
							PktHeaderBitReader pktHeaderBitReader;
							if (pktHeaderBitReader.ᜀ() == 0)
							{
								num2 = 9;
								continue;
							}
							num2 = 22;
							continue;
						}
						case 25:
							if (this.\u1713.Length < num17 + 1)
							{
								num2 = 71;
								continue;
							}
							goto IL_11A2;
						case 26:
							goto IL_041B;
						case 27:
							goto IL_1249;
						case 28:
							if (this.ᜑ)
							{
								num2 = 70;
								continue;
							}
							return false;
						case 29:
						{
							int num3;
							if (num3 > nb[tileIdx])
							{
								num2 = 68;
								continue;
							}
							nb[tileIdx] -= num3;
							num2 = 3;
							continue;
						}
						case 30:
							goto IL_14AF;
						case 31:
							goto IL_1316;
						case 32:
							goto IL_1525;
						case 33:
							goto IL_1436;
						case 34:
							flag2 = true;
							num2 = 66;
							continue;
						case 35:
							if (num15 >= num22)
							{
								num2 = 30;
								continue;
							}
							num2 = 50;
							continue;
						case 36:
							goto IL_138E;
						case 37:
							num20 = 1;
							goto IL_0278;
						case 38:
						{
							int num18;
							if (num18 >= num17)
							{
								num2 = 16;
								continue;
							}
							if (true)
							{
							}
							this.\u1713[num18] = ArrayList.Synchronized(new ArrayList(10));
							num18++;
							num2 = 1;
							continue;
						}
						case 39:
						{
							PrecInfo precInfo;
							if (precInfo.nblk[num10] != 0)
							{
								num2 = 18;
								continue;
							}
							goto IL_14AF;
						}
						case 40:
							num2 = 25;
							continue;
						case 41:
							goto IL_1209;
						case 42:
							goto IL_1204;
						case 43:
						{
							PrecInfo precInfo;
							num23 = precInfo.cblk[num10].Length;
							goto IL_04CE;
						}
						case 44:
						{
							if (this.ᜁ)
							{
								num2 = 0;
								continue;
							}
							PktHeaderBitReader pktHeaderBitReader = this.ᜆ;
							num2 = 32;
							continue;
						}
						case 45:
							num24 = 0;
							goto IL_1300;
						case 46:
							num21 = 1;
							goto IL_1548;
						case 47:
							num2 = 7;
							continue;
						case 48:
						{
							int num3 = this.ᜇ.Pos - pos;
							num2 = 29;
							continue;
						}
						case 49:
							num23 = 0;
							goto IL_04CE;
						case 50:
						{
							PrecInfo precInfo;
							if (precInfo.cblk[num10][num15] != null)
							{
								num2 = 80;
								continue;
							}
							num2 = 45;
							continue;
						}
						case 51:
							if (r != 0)
							{
								num2 = 59;
								continue;
							}
							num2 = 20;
							continue;
						case 52:
							goto IL_03EE;
						case 53:
							return false;
						case 54:
							goto IL_039D;
						case 55:
							goto IL_1209;
						case 56:
							num2 = 15;
							continue;
						case 57:
							if (this.\u1715 == -1)
							{
								num2 = 58;
								continue;
							}
							goto IL_1436;
						case 58:
						{
							int num3 = this.ᜇ.Pos - pos;
							num2 = 11;
							continue;
						}
						case 59:
							num2 = 46;
							continue;
						case 60:
							if (num10 >= num17)
							{
								num2 = 13;
								continue;
							}
							num2 = 75;
							continue;
						case 61:
							goto IL_138E;
						case 62:
							num15++;
							num2 = 67;
							continue;
						case 63:
							if (this.ᜑ)
							{
								num2 = 10;
								continue;
							}
							goto IL_1249;
						case 64:
							this.\u1713[num10] = ArrayList.Synchronized(new ArrayList(10));
							num2 = 54;
							continue;
						case 65:
						{
							PrecInfo precInfo;
							num24 = precInfo.cblk[num10][num15].Length;
							goto IL_1300;
						}
						case 66:
							goto IL_01FB;
						case 67:
							goto IL_1316;
						case 68:
							goto IL_1370;
						case 69:
							if (pos >= this.ᜇ.length())
							{
								num2 = 6;
								continue;
							}
							tileIdx = this.ᜀ.TileIdx;
							synSubbandTree = this.ᜀ.getSynSubbandTree(tileIdx, c);
							num2 = 44;
							continue;
						case 70:
						{
							PktHeaderBitReader pktHeaderBitReader;
							this.readEPHMarker(pktHeaderBitReader);
							num2 = 52;
							continue;
						}
						case 71:
							goto IL_15BE;
						case 72:
							num2 = 43;
							continue;
						case 73:
							goto IL_0499;
						case 74:
						{
							PrecInfo precInfo;
							if (precInfo.cblk[num10] != null)
							{
								num2 = 72;
								continue;
							}
							num2 = 49;
							continue;
						}
						case 75:
							if (this.\u1713[num10] == null)
							{
								num2 = 64;
								continue;
							}
							this.\u1713[num10].Clear();
							num2 = 17;
							continue;
						case 76:
						{
							if (num16 >= num25)
							{
								num2 = 62;
								continue;
							}
							PrecInfo precInfo;
							Coord idx = precInfo.cblk[num10][num15][num16].idx;
							int x = idx.x;
							int y = idx.y;
							int x2 = subbandSyn.numCb.x;
							CBlkInfo cblkInfo = cbI[num10][idx.y][idx.x];
							num2 = 4;
							continue;
						}
						case 77:
							if (p < this.ᜊ[c][r].Length)
							{
								num2 = 34;
								continue;
							}
							goto IL_01FB;
						case 78:
							num2 = 2;
							continue;
						case 79:
							if (num26 >= num17)
							{
								num2 = 47;
								continue;
							}
							num2 = 77;
							continue;
						case 80:
							num2 = 65;
							continue;
						}
						break;
						IL_01FB:
						num26++;
						num2 = 36;
						continue;
						IL_0278:
						num17 = num20;
						flag2 = false;
						num26 = num19;
						num2 = 61;
						continue;
						IL_039D:
						subbandSyn = (SubbandSyn)synSubbandTree.getSubbandByIdx(r, num10);
						num2 = 39;
						continue;
						IL_041B:
						num2 = 38;
						continue;
						IL_0499:
						num2 = 60;
						continue;
						IL_04CE:
						num22 = num23;
						num15 = 0;
						num2 = 31;
						continue;
						IL_11A2:
						num10 = num19;
						num2 = 12;
						continue;
						IL_1209:
						num2 = 76;
						continue;
						IL_1249:
						this.\u1712++;
						num2 = 21;
						continue;
						IL_1300:
						num25 = num24;
						num16 = 0;
						num2 = 55;
						continue;
						IL_1316:
						num2 = 35;
						continue;
						IL_138E:
						num2 = 79;
						continue;
						IL_1436:
						num2 = 28;
						continue;
						IL_14AF:
						num10++;
						num2 = 73;
						continue;
						IL_1525:
						num2 = 51;
						continue;
						IL_1548:
						num19 = num21;
						num2 = 23;
						continue;
						IL_15BE:
						this.\u1713 = new ArrayList[num17 + 1];
						num2 = 14;
					}
				}
				return true;
				IL_03EE:
				return false;
				IL_1204:
				nb[tileIdx] = 0;
				return true;
				IL_1370:
				nb[tileIdx] = 0;
				return true;
				IL_1431:
				return false;
			}
			}
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00052088 File Offset: 0x00051088
		public virtual bool readPktBody(int l, int r, int c, int p, CBlkInfo[][][] cbI, int[] nb)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num = this.ᜇ.Pos;
					bool flag = false;
					int tileIdx = this.ᜀ.TileIdx;
					bool flag2 = false;
					int num2 = 6;
					for (;;)
					{
						int num3;
						int num4;
						int num6;
						int num7;
						int num8;
						int num9;
						switch (num2)
						{
						case 0:
							goto IL_0279;
						case 1:
							this.ᜇ.seek(num);
							num2 = 44;
							continue;
						case 2:
						{
							if (l == 0)
							{
								num2 = 46;
								continue;
							}
							CBlkInfo cblkInfo;
							cblkInfo.off[l] = (cblkInfo.len[l] = 0);
							cblkInfo.ctp -= cblkInfo.ntp[l];
							cblkInfo.ntp[l] = 0;
							cblkInfo.pktIdx[l] = -1;
							num2 = 52;
							continue;
						}
						case 3:
							if (num3 >= num4)
							{
								num2 = 17;
								continue;
							}
							num2 = 47;
							continue;
						case 4:
							if (r == this.\u171A)
							{
								num2 = 13;
								continue;
							}
							goto IL_0325;
						case 5:
							goto IL_01B6;
						case 6:
							if (r != 0)
							{
								num2 = 35;
								continue;
							}
							num2 = 18;
							continue;
						case 7:
						{
							Coord idx;
							if (idx.y == this.\u171C)
							{
								num2 = 25;
								continue;
							}
							goto IL_0325;
						}
						case 8:
							if (c == this.\u1718)
							{
								num2 = 27;
								continue;
							}
							goto IL_0325;
						case 9:
							goto IL_052E;
						case 10:
							if (r != 0)
							{
								num2 = 26;
								continue;
							}
							num2 = 28;
							continue;
						case 11:
						{
							int num5;
							if (num5 == this.\u1719)
							{
								num2 = 37;
								continue;
							}
							goto IL_0325;
						}
						case 12:
							num2 = 8;
							continue;
						case 13:
							num2 = 11;
							continue;
						case 14:
							if (this.\u1716)
							{
								num2 = 36;
								continue;
							}
							goto IL_0325;
						case 15:
							try
							{
								this.ᜇ.seek(num);
							}
							catch (EndOfStreamException)
							{
								if (l == 0)
								{
									Coord idx;
									int num5;
									cbI[num5][idx.y][idx.x] = null;
									goto IL_03D6;
								}
								IL_0397:
								CBlkInfo cblkInfo;
								cblkInfo.off[l] = (cblkInfo.len[l] = 0);
								cblkInfo.ctp -= cblkInfo.ntp[l];
								cblkInfo.ntp[l] = 0;
								cblkInfo.pktIdx[l] = -1;
								IL_03D6:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0397;
								default:
									if (false)
									{
									}
									throw new EndOfStreamException();
								}
							}
							num2 = 21;
							continue;
						case 16:
							goto IL_029C;
						case 17:
							num2 = 51;
							continue;
						case 18:
							num6 = 0;
							goto IL_0624;
						case 19:
							goto IL_0675;
						case 20:
							goto IL_05EF;
						case 21:
							if (this.\u171D)
							{
								num2 = 50;
								continue;
							}
							goto IL_0698;
						case 22:
							return false;
						case 23:
						{
							int num5;
							if (num5 >= num4)
							{
								num2 = 1;
								continue;
							}
							num7 = 0;
							num2 = 16;
							continue;
						}
						case 24:
							num2 = 7;
							continue;
						case 25:
							num2 = 40;
							continue;
						case 26:
							num2 = 39;
							continue;
						case 27:
						{
							Coord idx;
							int num5;
							cbI[num5][idx.y][idx.x] = null;
							flag = true;
							num2 = 38;
							continue;
						}
						case 28:
							num8 = 1;
							goto IL_0462;
						case 29:
						{
							int num5;
							num5++;
							num2 = 45;
							continue;
						}
						case 30:
						{
							CBlkInfo cblkInfo;
							nb[tileIdx] -= cblkInfo.len[l];
							num2 = 43;
							continue;
						}
						case 31:
						{
							int num5;
							if (num7 >= this.\u1713[num5].Count)
							{
								num2 = 29;
								continue;
							}
							Coord idx = ((CBlkCoordInfo)this.\u1713[num5][num7]).idx;
							CBlkInfo cblkInfo = cbI[num5][idx.y][idx.x];
							cblkInfo.off[l] = num;
							num += cblkInfo.len[l];
							num2 = 15;
							continue;
						}
						case 32:
						{
							CBlkInfo cblkInfo;
							if (cblkInfo.len[l] > nb[tileIdx])
							{
								num2 = 19;
								continue;
							}
							goto IL_0550;
						}
						case 33:
							num2 = 32;
							continue;
						case 34:
							flag2 = true;
							num2 = 5;
							continue;
						case 35:
							num2 = 56;
							continue;
						case 36:
							num2 = 4;
							continue;
						case 37:
							num2 = 55;
							continue;
						case 38:
							goto IL_0325;
						case 39:
							num8 = 4;
							goto IL_0462;
						case 40:
							if (tileIdx == this.\u1717)
							{
								num2 = 12;
								continue;
							}
							goto IL_0325;
						case 41:
							goto IL_0550;
						case 42:
							if (!flag)
							{
								if (true)
								{
								}
								num2 = 30;
								continue;
							}
							goto IL_0698;
						case 43:
							goto IL_0698;
						case 44:
							if (flag)
							{
								num2 = 48;
								continue;
							}
							return false;
						case 45:
							goto IL_05EF;
						case 46:
						{
							Coord idx;
							int num5;
							cbI[num5][idx.y][idx.x] = null;
							num2 = 9;
							continue;
						}
						case 47:
							if (p < this.ᜊ[c][r].Length)
							{
								num2 = 34;
								continue;
							}
							goto IL_01B6;
						case 48:
							return true;
						case 49:
							if (!flag)
							{
								num2 = 33;
								continue;
							}
							goto IL_0675;
						case 50:
							num2 = 49;
							continue;
						case 51:
						{
							if (!flag2)
							{
								num2 = 22;
								continue;
							}
							int num5 = num9;
							num2 = 20;
							continue;
						}
						case 52:
							goto IL_052E;
						case 53:
							goto IL_0279;
						case 54:
							goto IL_029C;
						case 55:
						{
							Coord idx;
							if (idx.x == this.\u171B)
							{
								num2 = 24;
								continue;
							}
							goto IL_0325;
						}
						case 56:
							num6 = 1;
							goto IL_0624;
						}
						break;
						IL_01B6:
						num3++;
						num2 = 53;
						continue;
						IL_0279:
						num2 = 3;
						continue;
						IL_029C:
						num2 = 31;
						continue;
						IL_0325:
						num7++;
						num2 = 54;
						continue;
						IL_0462:
						num4 = num8;
						num3 = num9;
						num2 = 0;
						continue;
						IL_052E:
						flag = true;
						num2 = 41;
						continue;
						IL_0550:
						num2 = 42;
						continue;
						IL_05EF:
						num2 = 23;
						continue;
						IL_0624:
						num9 = num6;
						num2 = 10;
						continue;
						IL_0675:
						num2 = 2;
						continue;
						IL_0698:
						num2 = 14;
					}
				}
				return false;
			}
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00052798 File Offset: 0x00051798
		public int getPPX(int t, int c, int r)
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
			return this.ᜃ.pss.getPPX(t, c, r);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000527E8 File Offset: 0x000517E8
		public int getPPY(int t, int c, int rl)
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
			return this.ᜃ.pss.getPPY(t, c, rl);
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00052838 File Offset: 0x00051838
		public virtual bool readSOPMarker(int[] nBytes, int p, int c, int r)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				int pos;
				for (;;)
				{
					byte[] array = new byte[6];
					int tileIdx = this.ᜀ.TileIdx;
					int num2 = 22;
					for (;;)
					{
						int num3;
						int num5;
						int num6;
						int num7;
						bool flag;
						switch (num2)
						{
						case 0:
							num3 = 1;
							goto IL_01CA;
						case 1:
							return false;
						case 2:
							goto IL_0101;
						case 3:
							goto IL_0292;
						case 4:
							num3 = 4;
							goto IL_01CA;
						case 5:
							goto IL_022E;
						case 6:
							return false;
						case 7:
							goto IL_0478;
						case 8:
							goto IL_034A;
						case 9:
							goto IL_0101;
						case 10:
						{
							int num4;
							if (num4 != this.\u1712 - 1)
							{
								num2 = 8;
								continue;
							}
							return false;
						}
						case 11:
							if (num5 >= num6)
							{
								num2 = 15;
								continue;
							}
							num2 = 17;
							continue;
						case 12:
							goto IL_031F;
						case 13:
							if ((short)(((int)this.ᜇ.read() << 8) | (int)this.ᜇ.read()) != -111)
							{
								num2 = 7;
								continue;
							}
							this.ᜇ.seek(pos);
							num2 = 24;
							continue;
						case 14:
							if (this.ᜁ)
							{
								num2 = 27;
								continue;
							}
							return false;
						case 15:
							num2 = 32;
							continue;
						case 16:
							num2 = 4;
							continue;
						case 17:
							if (p < this.ᜊ[c][r].Length)
							{
								num2 = 30;
								continue;
							}
							goto IL_022E;
						case 18:
							if (r != 0)
							{
								num2 = 16;
								continue;
							}
							num2 = 0;
							continue;
						case 19:
							if (!this.ᜁ)
							{
								num2 = 28;
								continue;
							}
							goto IL_0191;
						case 20:
							num7 = 0;
							goto IL_03F7;
						case 21:
						{
							int num4;
							if (num4 != this.\u1712)
							{
								num2 = 33;
								continue;
							}
							goto IL_0191;
						}
						case 22:
							if (r != 0)
							{
								num2 = 25;
								continue;
							}
							num2 = 20;
							continue;
						case 23:
						{
							int num4;
							if (num4 != 4)
							{
								num2 = 12;
								continue;
							}
							num4 = (int)(array[4] & byte.MaxValue);
							num4 <<= 8;
							num4 |= (int)(array[5] & byte.MaxValue);
							num2 = 19;
							continue;
						}
						case 24:
						{
							if (nBytes[tileIdx] < 6)
							{
								num2 = 31;
								continue;
							}
							nBytes[tileIdx] -= 6;
							this.ᜇ.readFully(array, 0, 6);
							int num4 = (int)array[0];
							num4 <<= 8;
							num4 |= (int)array[1];
							num2 = 29;
							continue;
						}
						case 25:
							num2 = 26;
							continue;
						case 26:
							goto IL_00EF;
						case 27:
							num2 = 10;
							continue;
						case 28:
							num2 = 21;
							continue;
						case 29:
						{
							int num4;
							if (num4 != -111)
							{
								num2 = 3;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00EF;
							default:
								if (false)
								{
								}
								if (true)
								{
								}
								num4 = (int)(array[2] & byte.MaxValue);
								num4 <<= 8;
								num4 |= (int)(array[3] & byte.MaxValue);
								num2 = 23;
								continue;
							}
							break;
						}
						case 30:
							flag = true;
							num2 = 5;
							continue;
						case 31:
							return true;
						case 32:
							if (!flag)
							{
								num2 = 6;
								continue;
							}
							num2 = 34;
							continue;
						case 33:
							goto IL_02BD;
						case 34:
							if (!this.ᜐ)
							{
								num2 = 1;
								continue;
							}
							pos = this.ᜇ.Pos;
							num2 = 13;
							continue;
						}
						break;
						IL_0101:
						num2 = 11;
						continue;
						IL_0191:
						num2 = 14;
						continue;
						IL_01CA:
						num6 = num3;
						flag = false;
						int num8;
						num5 = num8;
						num2 = 9;
						continue;
						IL_022E:
						num5++;
						num2 = 2;
						continue;
						IL_03F7:
						num8 = num7;
						num2 = 18;
						continue;
						IL_00EF:
						num7 = 1;
						goto IL_03F7;
					}
				}
				return false;
				IL_0292:
				throw new ApplicationException(PdfNamedAction.b("슀\uec82\uf784\uf586ﲈﮊ歷\uea8e\uf590뎒힔ﺖ\ued98\ue89a\ue99c\ued9e쒠슢좤鶦覨\ue8aa슬\udaae\uddb0ힲ閴\ud9b6횸쾺鶼쾾ꃀ뇂뛄ꋆ\ue9c8飊苌鿎\uf1d0뻒듔ꗖ님뻚꿜\uffde샠", num));
				IL_02BD:
				throw new ApplicationException(PdfNamedAction.b("슀\uec82\uf784\uf586ﲈﮊ歷\uea8e\uf590뎒힔ﺖ\ued98\ue89a\ue99c\ued9e쒠슢좤鶦覨\uf8aa\ue2acﾮ醰\udeb2풴얶트\udeba쾼龾껀뛂뇄\ue7c6ꛈ귊\uedcc볎듐ꋒꃔ닖럘룚룜\uffde샠", num));
				IL_031F:
				throw new ApplicationException(PdfNamedAction.b("슀\uec82\uf784\uf586ﲈﮊ歷\uea8e\uf590뎒힔ﺖ\ued98\ue89a\ue99c\ued9e쒠슢좤鶦覨\ue8aa슬\uddae쎰욲어쎶\udcb8\udfba鶼\uecbe軀鏂\ue5c4\uaac6\ua8c8맊ꛌ\uaaceꏐ\uf3d2\uf4d4", num));
				IL_034A:
				throw new ApplicationException(PdfNamedAction.b("슀\uec82\uf784\uf586ﲈﮊ歷\uea8e\uf590뎒힔ﺖ\ued98\ue89a\ue99c\ued9e쒠슢좤鶦覨\uf8aa\ue2acﾮ醰\udeb2풴얶트\udeba쾼龾껀뛂뇄\ue7c6ꛈ귊\uedcc볎듐ꋒꃔ닖럘룚룜\uffde샠", num));
				IL_0478:
				this.ᜇ.seek(pos);
				return false;
			}
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00052CC4 File Offset: 0x00051CC4
		public virtual void readEPHMarker(PktHeaderBitReader bin)
		{
			int num = 2;
			for (;;)
			{
				byte[] array = new byte[2];
				int num2 = 5;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_007F;
					case 1:
						if (num3 != -110)
						{
							num2 = 0;
							continue;
						}
						return;
					case 2:
						bin.ᜁ.Read(array, 0, 2);
						num2 = 4;
						continue;
					case 3:
						goto IL_005C;
					case 4:
						goto IL_005C;
					case 5:
						if (bin.ᜂ)
						{
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						bin.ᜀ.readFully(array, 0, 2);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					}
					break;
					IL_005C:
					num3 = (int)array[0];
					num3 <<= 8;
					num3 |= (int)array[1];
					num2 = 1;
				}
			}
			IL_007F:
			throw new ApplicationException(PdfNamedAction.b("썿\ued81\uf683\uf485ﶇ憎\uf88b\ueb8d\uf48f늑횓ﾕ\uec97\ue999\ue89b\uec9d얟쎡즣鲥袧\ue9a9쎫\udbad\udcaf횱钳\ud8b5ힷ캹鲻캽ꆿ냁럃ꏅ\ue8c7迉鳋蛍\uf0cf뿑뗓ꓕ돗뿙껛ﻝ쇟싡", num));
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00052DBC File Offset: 0x00051DBC
		public virtual PrecInfo getPrecInfo(int c, int r, int p)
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
			return this.ᜊ[c][r][p];
		}

		// Token: 0x0400016A RID: 362
		private BitstreamReaderAgent ᜀ;

		// Token: 0x0400016B RID: 363
		private bool ᜁ;

		// Token: 0x0400016C RID: 364
		private MemoryStream ᜂ;

		// Token: 0x0400016D RID: 365
		private DecoderSpecs ᜃ;

		// Token: 0x0400016E RID: 366
		private HeaderDecoder ᜄ;

		// Token: 0x0400016F RID: 367
		private int ᜅ = 3;

		// Token: 0x04000170 RID: 368
		private PktHeaderBitReader ᜆ;

		// Token: 0x04000171 RID: 369
		private RandomAccessIO ᜇ;

		// Token: 0x04000172 RID: 370
		private Coord[][] ᜈ;

		// Token: 0x04000173 RID: 371
		private string[] \u25D8\u0096\u00AF\u0087;

		// Token: 0x04000174 RID: 372
		private int ᜉ;

		// Token: 0x04000175 RID: 373
		private byte[] \u25D8\u0087\u008A\u00A4;

		// Token: 0x04000176 RID: 374
		private PrecInfo[][][] ᜊ;

		// Token: 0x04000177 RID: 375
		private int[][][][][] ᜋ;

		// Token: 0x04000178 RID: 376
		private TagTreeDecoder[][][][] ᜌ;

		// Token: 0x04000179 RID: 377
		private float \u2460\u00A3\u0095\u00A3;

		// Token: 0x0400017A RID: 378
		private TagTreeDecoder[][][][] ᜍ;

		// Token: 0x0400017B RID: 379
		private int ᜎ;

		// Token: 0x0400017C RID: 380
		private int ᜏ;

		// Token: 0x0400017D RID: 381
		private bool ᜐ;

		// Token: 0x0400017E RID: 382
		private bool ᜑ;

		// Token: 0x0400017F RID: 383
		private int \u1712;

		// Token: 0x04000180 RID: 384
		private ArrayList[] \u1713;

		// Token: 0x04000181 RID: 385
		private int \u1714;

		// Token: 0x04000182 RID: 386
		private long[] \u2609\u0099\u00AC\u0083;

		// Token: 0x04000183 RID: 387
		private int[] \u2460\u0082\u009C\u0088;

		// Token: 0x04000184 RID: 388
		private int \u1715;

		// Token: 0x04000185 RID: 389
		private bool \u1716;

		// Token: 0x04000186 RID: 390
		private int \u1717;

		// Token: 0x04000187 RID: 391
		private int \u1718;

		// Token: 0x04000188 RID: 392
		private int \u1719;

		// Token: 0x04000189 RID: 393
		private int \u171A;

		// Token: 0x0400018A RID: 394
		private int \u171B;

		// Token: 0x0400018B RID: 395
		private int \u171C;

		// Token: 0x0400018C RID: 396
		private bool \u171D;
	}
}
