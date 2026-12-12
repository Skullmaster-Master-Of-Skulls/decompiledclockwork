using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.encoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy.encoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream.writer
{
	// Token: 0x02000017 RID: 23
	public class PktEncoder
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000047 RID: 71 RVA: 0x0003A3F4 File Offset: 0x000393F4
		public virtual byte[] LastBodyBuf
		{
			get
			{
				if (this.ᜊ != null)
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
						return this.ᜊ;
					}
				}
				if (true)
				{
				}
				throw new ArgumentException();
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000048 RID: 72 RVA: 0x0003A448 File Offset: 0x00039448
		public virtual int LastBodyLen
		{
			get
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
				return this.ᜋ;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000049 RID: 73 RVA: 0x0003A48C File Offset: 0x0003948C
		public virtual bool PacketWritable
		{
			get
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
				return this.ᜐ;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600004A RID: 74 RVA: 0x0003A4D0 File Offset: 0x000394D0
		public virtual bool ROIinPkt
		{
			get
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
				return this.ᜍ;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600004B RID: 75 RVA: 0x0003A514 File Offset: 0x00039514
		public virtual int ROILen
		{
			get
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
				return this.ᜎ;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600004C RID: 76 RVA: 0x0003A558 File Offset: 0x00039558
		public static string[][] ParameterInfo
		{
			get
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
				return PktEncoder.ᜁ;
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x0003A598 File Offset: 0x00039598
		public PktEncoder(CodedCBlkDataSrcEnc infoSrc, EncoderSpecs encSpec, Coord[][][] numPrec, ParameterList pl)
		{
			this.ᜂ = infoSrc;
			this.ᜃ = encSpec;
			pl.checkList('P', ParameterList.toNameArray(PktEncoder.ᜁ));
			int numComps = infoSrc.NumComps;
			int numTiles = infoSrc.getNumTiles();
			this.ᜄ = new TagTreeEncoder[numTiles][][][][];
			for (int i = 0; i < numTiles; i++)
			{
				this.ᜄ[i] = new TagTreeEncoder[numComps][][][];
			}
			this.ᜅ = new TagTreeEncoder[numTiles][][][][];
			for (int j = 0; j < numTiles; j++)
			{
				this.ᜅ[j] = new TagTreeEncoder[numComps][][][];
			}
			this.ᜆ = new int[numTiles][][][][];
			for (int k = 0; k < numTiles; k++)
			{
				this.ᜆ[k] = new int[numComps][][][];
			}
			this.ᜇ = new int[numTiles][][][][];
			for (int l = 0; l < numTiles; l++)
			{
				this.ᜇ[l] = new int[numComps][][][];
			}
			this.ᜏ = new PrecInfo[numTiles][][][];
			for (int m = 0; m < numTiles; m++)
			{
				this.ᜏ[m] = new PrecInfo[numComps][][];
			}
			infoSrc.setTile(0, 0);
			for (int n = 0; n < numTiles; n++)
			{
				for (int num = 0; num < numComps; num++)
				{
					SubbandAn anSubbandTree = infoSrc.getAnSubbandTree(n, num);
					int resLvl = anSubbandTree.resLvl;
					this.ᜆ[n][num] = new int[resLvl + 1][][];
					this.ᜄ[n][num] = new TagTreeEncoder[resLvl + 1][][];
					this.ᜅ[n][num] = new TagTreeEncoder[resLvl + 1][][];
					this.ᜇ[n][num] = new int[resLvl + 1][][];
					this.ᜏ[n][num] = new PrecInfo[resLvl + 1][];
					for (int num2 = 0; num2 <= resLvl; num2++)
					{
						int num3 = ((num2 == 0) ? 0 : 1);
						int num4 = ((num2 == 0) ? 1 : 4);
						int num5 = numPrec[n][num][num2].x * numPrec[n][num][num2].y;
						this.ᜄ[n][num][num2] = new TagTreeEncoder[num5][];
						for (int num6 = 0; num6 < num5; num6++)
						{
							this.ᜄ[n][num][num2][num6] = new TagTreeEncoder[num4];
						}
						this.ᜅ[n][num][num2] = new TagTreeEncoder[num5][];
						for (int num7 = 0; num7 < num5; num7++)
						{
							this.ᜅ[n][num][num2][num7] = new TagTreeEncoder[num4];
						}
						this.ᜇ[n][num][num2] = new int[num4][];
						this.ᜆ[n][num][num2] = new int[num4][];
						this.ᜏ[n][num][num2] = new PrecInfo[num5];
						this.ᜀ(n, num, num2);
						for (int num8 = num3; num8 < num4; num8++)
						{
							SubbandAn subbandAn = (SubbandAn)anSubbandTree.getSubbandByIdx(num2, num8);
							int num9 = subbandAn.numCb.x * subbandAn.numCb.y;
							this.ᜆ[n][num][num2][num8] = new int[num9];
							ArrayUtil.intArraySet(this.ᜆ[n][num][num2][num8], 3);
							this.ᜇ[n][num][num2][num8] = new int[num9];
							ArrayUtil.intArraySet(this.ᜇ[n][num][num2][num8], -1);
						}
					}
				}
				if (n != numTiles - 1)
				{
					infoSrc.nextTile();
				}
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x0003A9C8 File Offset: 0x000399C8
		private void ᜀ(int A_0, int A_1, int A_2)
		{
			switch (0)
			{
			default:
			{
				int num = 36;
				for (;;)
				{
					int num3;
					int num2;
					int num4;
					int num5;
					int num6;
					int num7;
					int num8;
					SubbandAn subbandAn;
					int num11;
					int num12;
					int num13;
					int num15;
					int num14;
					int num16;
					int num17;
					int cbULX;
					int compSubsX;
					double num18;
					int num20;
					int num19;
					int num24;
					int num25;
					int tilePartULX;
					Coord tile;
					int nomTileWidth;
					int num27;
					int num28;
					int num29;
					int num30;
					int num31;
					int num32;
					int imgULY;
					int num34;
					int num37;
					int num38;
					int num39;
					int num40;
					int num42;
					int num41;
					Coord numTiles;
					int num43;
					int num44;
					int num45;
					int num46;
					int tilePartULY;
					int nomTileHeight;
					int num47;
					int num48;
					int cbULY;
					int num49;
					int num50;
					int num51;
					SubbandAn anSubbandTree;
					int num52;
					int num53;
					int num54;
					int num55;
					int compSubsY;
					double num56;
					int num58;
					int num61;
					int num60;
					int num62;
					int num63;
					int num64;
					int num66;
					int num67;
					int num68;
					int imgULX;
					switch (num)
					{
					case 0:
						return;
					case 1:
						num = 99;
						continue;
					case 2:
						num = 130;
						continue;
					case 3:
						goto IL_1557;
					case 4:
						num2 = num3;
						goto IL_0D0E;
					case 5:
					{
						CBlkCoordInfo[][] array;
						this.ᜏ[A_0][A_1][A_2][num4].cblk[2] = array;
						this.ᜏ[A_0][A_1][A_2][num4].nblk[2] = (num5 - num6 + 1) * (num7 - num8 + 1);
						int num9 = num6;
						num = 119;
						continue;
					}
					case 6:
					{
						int num10;
						num10++;
						num = 96;
						continue;
					}
					case 7:
						num11 = subbandAn.ulcy;
						goto IL_0DB6;
					case 8:
						if (num12 > num13)
						{
							num = 0;
							continue;
						}
						num14 = num15;
						num = 92;
						continue;
					case 9:
						goto IL_0FC8;
					case 10:
						if (num16 <= subbandAn.ulcy + subbandAn.h)
						{
							num = 161;
							continue;
						}
						num = 28;
						continue;
					case 11:
						if ((num17 - cbULX) % (compSubsX * (int)num18) != 0)
						{
							num = 66;
							continue;
						}
						goto IL_06EA;
					case 12:
						num = 138;
						continue;
					case 13:
						num19 = num20;
						goto IL_04C2;
					case 14:
					{
						CBlkCoordInfo[][] array2;
						this.ᜏ[A_0][A_1][A_2][num4].cblk[3] = array2;
						this.ᜏ[A_0][A_1][A_2][num4].nblk[3] = (num5 - num6 + 1) * (num7 - num8 + 1);
						int num21 = num6;
						num = 165;
						continue;
					}
					case 15:
						goto IL_0788;
					case 16:
						num = 163;
						continue;
					case 17:
						goto IL_1500;
					case 18:
						goto IL_1893;
					case 19:
					{
						int num22;
						if (num22 > num7)
						{
							num = 72;
							continue;
						}
						int num23;
						CBlkCoordInfo cblkCoordInfo = new CBlkCoordInfo(num23 - num24, num22 - num25);
						this.ᜏ[A_0][A_1][A_2][num4].cblk[0][num23 - num6][num22 - num8] = cblkCoordInfo;
						num22++;
						num = 153;
						continue;
					}
					case 20:
						goto IL_1965;
					case 21:
						num2 = subbandAn.ulcx;
						goto IL_0D0E;
					case 22:
						goto IL_134A;
					case 23:
					{
						int num26;
						if (num26 > num7)
						{
							num = 6;
							continue;
						}
						int num10;
						CBlkCoordInfo cblkCoordInfo = new CBlkCoordInfo(num10 - num24, num26 - num25);
						this.ᜏ[A_0][A_1][A_2][num4].cblk[1][num10 - num6][num26 - num8] = cblkCoordInfo;
						num26++;
						num = 140;
						continue;
					}
					case 24:
						num27 = tilePartULX + (tile.x + 1) * nomTileWidth;
						goto IL_046A;
					case 25:
						num28 = subbandAn.ulcy + subbandAn.h;
						goto IL_16DD;
					case 26:
						goto IL_0B51;
					case 27:
						goto IL_17AF;
					case 28:
						num29 = subbandAn.ulcy + subbandAn.h;
						goto IL_0E12;
					case 29:
						num30 = subbandAn.ulcy + subbandAn.h;
						goto IL_0993;
					case 30:
						if (num31 <= subbandAn.ulcx + subbandAn.w)
						{
							num = 124;
							continue;
						}
						num = 155;
						continue;
					case 31:
						goto IL_1557;
					case 32:
						num = 4;
						continue;
					case 33:
						num32 = tilePartULX + tile.x * nomTileWidth;
						goto IL_03C5;
					case 34:
					{
						int num33;
						if (num33 >= num5 - num6 + 1)
						{
							num = 38;
							continue;
						}
						CBlkCoordInfo[][] array3;
						array3[num33] = new CBlkCoordInfo[num7 - num8 + 1];
						num33++;
						num = 9;
						continue;
					}
					case 35:
					{
						int num21;
						num21++;
						num = 51;
						continue;
					}
					case 37:
						num = 156;
						continue;
					case 38:
					{
						CBlkCoordInfo[][] array3;
						this.ᜏ[A_0][A_1][A_2][num4].cblk[1] = array3;
						this.ᜏ[A_0][A_1][A_2][num4].nblk[1] = (num5 - num6 + 1) * (num7 - num8 + 1);
						int num10 = num6;
						num = 171;
						continue;
					}
					case 39:
						goto IL_1965;
					case 40:
						goto IL_0C23;
					case 41:
						num = 55;
						continue;
					case 42:
						num = 147;
						continue;
					case 43:
						num34 = imgULY;
						goto IL_0412;
					case 44:
						goto IL_1893;
					case 45:
						if (num3 >= subbandAn.ulcx)
						{
							num = 32;
							continue;
						}
						num = 21;
						continue;
					case 46:
						num = 95;
						continue;
					case 47:
						num = 33;
						continue;
					case 48:
					{
						int num21;
						if (num21 > num5)
						{
							num = 59;
							continue;
						}
						int num35 = num8;
						num = 39;
						continue;
					}
					case 49:
						if (tile.y != 0)
						{
							num = 136;
							continue;
						}
						num = 43;
						continue;
					case 50:
					{
						int num23;
						if (num23 > num5)
						{
							num = 133;
							continue;
						}
						int num22 = num8;
						num = 40;
						continue;
					}
					case 51:
						goto IL_1999;
					case 52:
					{
						int num36;
						if (num36 >= num5 - num6 + 1)
						{
							num = 5;
							continue;
						}
						CBlkCoordInfo[][] array;
						array[num36] = new CBlkCoordInfo[num7 - num8 + 1];
						num36++;
						num = 121;
						continue;
					}
					case 53:
					{
						int num10;
						if (num10 > num5)
						{
							num = 132;
							continue;
						}
						int num26 = num8;
						num = 106;
						continue;
					}
					case 54:
					{
						int num9;
						num9++;
						num = 141;
						continue;
					}
					case 55:
					{
						if (num37 - num38 <= 0)
						{
							num = 73;
							continue;
						}
						this.ᜄ[A_0][A_1][A_2][num4][1] = new TagTreeEncoder(num5 - num6 + 1, num7 - num8 + 1);
						this.ᜅ[A_0][A_1][A_2][num4][1] = new TagTreeEncoder(num5 - num6 + 1, num7 - num8 + 1);
						CBlkCoordInfo[][] array3 = new CBlkCoordInfo[num5 - num6 + 1][];
						int num33 = 0;
						num = 164;
						continue;
					}
					case 56:
						if (num16 <= subbandAn.ulcy + subbandAn.h)
						{
							num = 127;
							continue;
						}
						num = 25;
						continue;
					case 57:
						if (num39 >= subbandAn.ulcy)
						{
							num = 137;
							continue;
						}
						num = 69;
						continue;
					case 58:
						num40 = subbandAn.ulcx;
						goto IL_1174;
					case 59:
						goto IL_19BC;
					case 60:
						goto IL_19BC;
					case 61:
						if (num31 <= subbandAn.ulcx + subbandAn.w)
						{
							num = 37;
							continue;
						}
						num = 129;
						continue;
					case 62:
					{
						if (num37 - num38 <= 0)
						{
							num = 22;
							continue;
						}
						this.ᜄ[A_0][A_1][A_2][num4][2] = new TagTreeEncoder(num5 - num6 + 1, num7 - num8 + 1);
						this.ᜅ[A_0][A_1][A_2][num4][2] = new TagTreeEncoder(num5 - num6 + 1, num7 - num8 + 1);
						CBlkCoordInfo[][] array = new CBlkCoordInfo[num5 - num6 + 1][];
						int num36 = 0;
						num = 64;
						continue;
					}
					case 63:
						if (num39 >= subbandAn.ulcy)
						{
							num = 152;
							continue;
						}
						num = 101;
						continue;
					case 64:
						goto IL_142E;
					case 65:
						num29 = num16;
						goto IL_0E12;
					case 66:
						num41 = num42;
						num = 120;
						continue;
					case 67:
						if (tile.x != 0)
						{
							num = 47;
							continue;
						}
						num = 157;
						continue;
					case 68:
						if (tile.x == numTiles.x - 1)
						{
							num = 97;
							continue;
						}
						num = 24;
						continue;
					case 69:
						num43 = subbandAn.ulcy;
						goto IL_121C;
					case 70:
						num27 = num44;
						goto IL_046A;
					case 71:
						num45 = subbandAn.ulcx;
						goto IL_15D9;
					case 72:
					{
						int num23;
						num23++;
						num = 78;
						continue;
					}
					case 73:
						goto IL_0EE4;
					case 74:
						if (num3 >= subbandAn.ulcx)
						{
							num = 16;
							continue;
						}
						num = 142;
						continue;
					case 75:
						if (num14 > num46)
						{
							num = 159;
							continue;
						}
						num = 170;
						continue;
					case 76:
					{
						int num35;
						if (num35 > num7)
						{
							num = 35;
							continue;
						}
						int num21;
						CBlkCoordInfo cblkCoordInfo = new CBlkCoordInfo(num21 - num24, num35 - num25);
						this.ᜏ[A_0][A_1][A_2][num4].cblk[3][num21 - num6][num35 - num8] = cblkCoordInfo;
						num35++;
						num = 20;
						continue;
					}
					case 77:
						num = 62;
						continue;
					case 78:
						goto IL_0C57;
					case 79:
						num34 = tilePartULY + tile.y * nomTileHeight;
						goto IL_0412;
					case 80:
						goto IL_0C57;
					case 81:
						num47 = num16;
						goto IL_1278;
					case 82:
						if (num16 <= subbandAn.ulcy + subbandAn.h)
						{
							num = 148;
							continue;
						}
						num = 112;
						continue;
					case 83:
						num = 11;
						continue;
					case 84:
						num45 = num3;
						goto IL_15D9;
					case 85:
						goto IL_19BC;
					case 86:
						if (A_2 == 0)
						{
							num = 118;
							continue;
						}
						num48 = 0;
						num49 = cbULY;
						num3 = num48 + num14 * num50;
						num31 = num3 + num50;
						num39 = num49 + num12 * num51;
						num16 = num39 + num51;
						subbandAn = (SubbandAn)anSubbandTree.getSubbandByIdx(A_2, 1);
						num = 45;
						continue;
					case 87:
						if (num16 <= subbandAn.ulcy + subbandAn.h)
						{
							num = 46;
							continue;
						}
						num = 29;
						continue;
					case 88:
						num = 13;
						continue;
					case 89:
						num52 = subbandAn.ulcy;
						goto IL_0937;
					case 90:
						num19 = tilePartULY + (tile.y + 1) * nomTileHeight;
						goto IL_04C2;
					case 91:
						if (num53 - num54 > 0)
						{
							num = 12;
							continue;
						}
						goto IL_0A6D;
					case 92:
						goto IL_19D6;
					case 93:
						num = 94;
						continue;
					case 94:
						num40 = num3;
						goto IL_1174;
					case 95:
						num30 = num16;
						goto IL_0993;
					case 96:
						goto IL_10CE;
					case 97:
						num = 70;
						continue;
					case 98:
						goto IL_1A0D;
					case 99:
						if ((num55 - cbULY) % (compSubsY * (int)num56) != 0)
						{
							num = 115;
							continue;
						}
						goto IL_0766;
					case 100:
					{
						int num57;
						if (num57 >= num5 - num6 + 1)
						{
							num = 14;
							continue;
						}
						CBlkCoordInfo[][] array2;
						array2[num57] = new CBlkCoordInfo[num7 - num8 + 1];
						num57++;
						num = 44;
						continue;
					}
					case 101:
						num58 = subbandAn.ulcy;
						goto IL_1681;
					case 102:
						goto IL_1A0D;
					case 103:
						if (tile.y == numTiles.y - 1)
						{
							num = 88;
							continue;
						}
						num = 90;
						continue;
					case 104:
						num52 = num39;
						goto IL_0937;
					case 105:
						if (num31 <= subbandAn.ulcx + subbandAn.w)
						{
							num = 143;
							continue;
						}
						num = 144;
						continue;
					case 106:
						goto IL_109A;
					case 107:
					{
						int num9;
						if (num9 > num5)
						{
							num = 3;
							continue;
						}
						int num59 = num8;
						num = 123;
						continue;
					}
					case 108:
					{
						CBlkCoordInfo[][] array4;
						this.ᜏ[A_0][A_1][A_2][num4].cblk[0] = array4;
						this.ᜏ[A_0][A_1][A_2][num4].nblk[0] = (num5 - num6 + 1) * (num7 - num8 + 1);
						int num23 = num6;
						num = 80;
						continue;
					}
					case 109:
					{
						int num59;
						if (num59 > num7)
						{
							num = 54;
							continue;
						}
						int num9;
						CBlkCoordInfo cblkCoordInfo = new CBlkCoordInfo(num9 - num24, num59 - num25);
						this.ᜏ[A_0][A_1][A_2][num4].cblk[2][num9 - num6][num59 - num8] = cblkCoordInfo;
						num59++;
						num = 17;
						continue;
					}
					case 110:
						num11 = num39;
						goto IL_0DB6;
					case 111:
						num58 = num39;
						goto IL_1681;
					case 112:
						num47 = subbandAn.ulcy + subbandAn.h;
						goto IL_1278;
					case 113:
						num43 = num39;
						goto IL_121C;
					case 114:
						goto IL_0A6D;
					case 115:
						num60 = num61;
						num = 15;
						continue;
					case 116:
						num = 110;
						continue;
					case 117:
						if (num39 >= subbandAn.ulcy)
						{
							num = 154;
							continue;
						}
						num = 89;
						continue;
					case 118:
						num48 = cbULX;
						num49 = cbULY;
						num3 = num48 + num14 * (int)num18;
						num31 = num3 + (int)num18;
						num39 = num49 + num12 * (int)num56;
						num16 = num39 + (int)num56;
						subbandAn = (SubbandAn)anSubbandTree.getSubbandByIdx(0, 0);
						num = 74;
						continue;
					case 119:
						goto IL_1534;
					case 120:
						goto IL_070C;
					case 121:
						goto IL_142E;
					case 122:
						if (num39 >= subbandAn.ulcy)
						{
							num = 116;
							continue;
						}
						num = 7;
						continue;
					case 123:
						goto IL_1500;
					case 124:
						num = 150;
						continue;
					case 125:
						if (num12 == num62)
						{
							num = 1;
							continue;
						}
						goto IL_0766;
					case 126:
						if (num53 - num54 > 0)
						{
							num = 42;
							continue;
						}
						goto IL_17AF;
					case 127:
						num = 162;
						continue;
					case 128:
						if (num53 - num54 > 0)
						{
							num = 77;
							continue;
						}
						goto IL_134A;
					case 129:
						num63 = subbandAn.ulcx + subbandAn.w;
						goto IL_11D0;
					case 130:
						num64 = num31;
						goto IL_0D6A;
					case 131:
						goto IL_19BC;
					case 132:
						goto IL_10F1;
					case 133:
						num = 85;
						continue;
					case 134:
						goto IL_10F1;
					case 135:
						goto IL_0788;
					case 136:
						num = 79;
						continue;
					case 137:
						num = 113;
						continue;
					case 138:
					{
						if (num37 - num38 <= 0)
						{
							num = 114;
							continue;
						}
						this.ᜄ[A_0][A_1][A_2][num4][0] = new TagTreeEncoder(num5 - num6 + 1, num7 - num8 + 1);
						this.ᜅ[A_0][A_1][A_2][num4][0] = new TagTreeEncoder(num5 - num6 + 1, num7 - num8 + 1);
						CBlkCoordInfo[][] array4 = new CBlkCoordInfo[num5 - num6 + 1][];
						int num65 = 0;
						num = 167;
						continue;
					}
					case 139:
						return;
					case 140:
						goto IL_109A;
					case 141:
						goto IL_1534;
					case 142:
						num66 = subbandAn.ulcx;
						goto IL_0873;
					case 143:
						num = 149;
						continue;
					case 144:
						num67 = subbandAn.ulcx + subbandAn.w;
						goto IL_1635;
					case 145:
						num64 = subbandAn.ulcx + subbandAn.w;
						goto IL_0D6A;
					case 146:
						goto IL_19D6;
					case 147:
					{
						if (num37 - num38 <= 0)
						{
							num = 27;
							continue;
						}
						this.ᜄ[A_0][A_1][A_2][num4][3] = new TagTreeEncoder(num5 - num6 + 1, num7 - num8 + 1);
						this.ᜅ[A_0][A_1][A_2][num4][3] = new TagTreeEncoder(num5 - num6 + 1, num7 - num8 + 1);
						CBlkCoordInfo[][] array2 = new CBlkCoordInfo[num5 - num6 + 1][];
						int num57 = 0;
						num = 18;
						continue;
					}
					case 148:
						num = 81;
						continue;
					case 149:
						num67 = num31;
						goto IL_1635;
					case 150:
						num68 = num31;
						goto IL_08CF;
					case 151:
						if (num3 >= subbandAn.ulcx)
						{
							num = 172;
							continue;
						}
						num = 71;
						continue;
					case 152:
						num = 111;
						continue;
					case 153:
						goto IL_0C23;
					case 154:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_112A;
						default:
							if (false)
							{
							}
							num = 104;
							continue;
						}
						break;
					case 155:
						num68 = subbandAn.ulcx + subbandAn.w;
						goto IL_08CF;
					case 156:
						num63 = num31;
						goto IL_11D0;
					case 157:
						num32 = imgULX;
						goto IL_03C5;
					case 158:
						if (num3 >= subbandAn.ulcx)
						{
							num = 93;
							continue;
						}
						num = 58;
						continue;
					case 159:
						num12++;
						num = 98;
						continue;
					case 160:
						if (num53 - num54 > 0)
						{
							num = 41;
							continue;
						}
						goto IL_0EE4;
					case 161:
						num = 65;
						continue;
					case 162:
						num28 = num16;
						goto IL_16DD;
					case 163:
						num66 = num3;
						goto IL_0873;
					case 164:
						goto IL_0FC8;
					case 165:
						goto IL_1999;
					case 166:
					{
						int num65;
						if (num65 >= num5 - num6 + 1)
						{
							num = 108;
							continue;
						}
						CBlkCoordInfo[][] array4;
						array4[num65] = new CBlkCoordInfo[num7 - num8 + 1];
						num65++;
						num = 26;
						continue;
					}
					case 167:
						goto IL_0B51;
					case 168:
						if (num31 <= subbandAn.ulcx + subbandAn.w)
						{
							num = 2;
							continue;
						}
						num = 145;
						continue;
					case 169:
						goto IL_070C;
					case 170:
						if (num14 == num15)
						{
							num = 83;
							continue;
						}
						goto IL_06EA;
					case 171:
						goto IL_10CE;
					case 172:
						num = 84;
						continue;
					}
					if (this.ᜏ[A_0][A_1][A_2].Length == 0)
					{
						num = 139;
						continue;
					}
					tile = this.ᜂ.getTile(null);
					numTiles = this.ᜂ.getNumTiles(null);
					imgULX = this.ᜂ.ImgULX;
					imgULY = this.ᜂ.ImgULY;
					num44 = imgULX + this.ᜂ.ImgWidth;
					num20 = imgULY + this.ᜂ.ImgHeight;
					tilePartULX = this.ᜂ.TilePartULX;
					tilePartULY = this.ᜂ.TilePartULY;
					nomTileWidth = this.ᜂ.NomTileWidth;
					nomTileHeight = this.ᜂ.NomTileHeight;
					num = 67;
					continue;
					IL_03C5:
					num42 = num32;
					num = 49;
					continue;
					IL_0412:
					num61 = num34;
					num = 68;
					continue;
					IL_046A:
					int num69 = num27;
					num = 103;
					continue;
					IL_04C2:
					int num70 = num19;
					compSubsX = this.ᜂ.getCompSubsX(A_1);
					compSubsY = this.ᜂ.getCompSubsY(A_1);
					int num71 = (int)Math.Ceiling((double)num42 / (double)compSubsX);
					int num72 = (int)Math.Ceiling((double)num61 / (double)compSubsY);
					int num73 = (int)Math.Ceiling((double)num69 / (double)compSubsX);
					int num74 = (int)Math.Ceiling((double)num70 / (double)compSubsY);
					int num75 = this.ᜂ.getAnSubbandTree(A_0, A_1).resLvl - A_2;
					num17 = (int)Math.Ceiling((double)num71 / (double)(1 << num75));
					num55 = (int)Math.Ceiling((double)num72 / (double)(1 << num75));
					int num76 = (int)Math.Ceiling((double)num73 / (double)(1 << num75));
					int num77 = (int)Math.Ceiling((double)num74 / (double)(1 << num75));
					cbULX = this.ᜂ.CbULX;
					cbULY = this.ᜂ.CbULY;
					num18 = (double)this.ᜃ.pss.getPPX(A_0, A_1, A_2);
					num56 = (double)this.ᜃ.pss.getPPY(A_0, A_1, A_2);
					num50 = (int)(num18 / 2.0);
					num51 = (int)(num56 / 2.0);
					PrecInfo[] array5 = this.ᜏ[A_0][A_1][A_2];
					num4 = 0;
					num62 = (int)Math.Floor((double)(num55 - cbULY) / num56);
					num13 = (int)Math.Floor((double)(num77 - 1 - cbULY) / num56);
					num15 = (int)Math.Floor((double)(num17 - cbULX) / num18);
					num46 = (int)Math.Floor((double)(num76 - 1 - cbULX) / num18);
					anSubbandTree = this.ᜂ.getAnSubbandTree(A_0, A_1);
					subbandAn = null;
					int num78 = (int)num18 << num75;
					int num79 = (int)num56 << num75;
					num12 = num62;
					num = 102;
					continue;
					IL_06EA:
					num41 = cbULX + num14 * compSubsX * ((int)num18 << num75);
					num = 169;
					continue;
					IL_070C:
					num = 125;
					continue;
					IL_0766:
					num60 = cbULY + num12 * compSubsY * ((int)num56 << num75);
					num = 135;
					continue;
					IL_0788:
					this.ᜏ[A_0][A_1][A_2][num4] = new PrecInfo(A_2, (int)((double)cbULX + (double)num14 * num18), (int)((double)cbULY + (double)num12 * num56), (int)num18, (int)num56, num41, num60, num78, num79);
					num = 86;
					continue;
					IL_0873:
					num54 = num66;
					num = 30;
					continue;
					IL_08CF:
					num53 = num68;
					num = 117;
					continue;
					IL_0937:
					num38 = num52;
					num = 87;
					continue;
					IL_0993:
					num37 = num30;
					int num80 = subbandAn.nomCBlkW;
					int num81 = subbandAn.nomCBlkH;
					num24 = (int)Math.Floor((double)(subbandAn.ulcy - num49) / (double)num81);
					num6 = (int)Math.Floor((double)(num38 - num49) / (double)num81);
					num5 = (int)Math.Floor((double)(num37 - 1 - num49) / (double)num81);
					num25 = (int)Math.Floor((double)(subbandAn.ulcx - num48) / (double)num80);
					num8 = (int)Math.Floor((double)(num54 - num48) / (double)num80);
					num7 = (int)Math.Floor((double)(num53 - 1 - num48) / (double)num80);
					if (true)
					{
					}
					num = 91;
					continue;
					IL_0A6D:
					this.ᜏ[A_0][A_1][A_2][num4].nblk[0] = 0;
					this.ᜄ[A_0][A_1][A_2][num4][0] = new TagTreeEncoder(0, 0);
					this.ᜅ[A_0][A_1][A_2][num4][0] = new TagTreeEncoder(0, 0);
					num = 60;
					continue;
					IL_0B51:
					num = 166;
					continue;
					IL_0C23:
					num = 19;
					continue;
					IL_0C57:
					num = 50;
					continue;
					IL_0D0E:
					num54 = num2;
					num = 168;
					continue;
					IL_0D6A:
					num53 = num64;
					num = 122;
					continue;
					IL_0DB6:
					num38 = num11;
					num = 10;
					continue;
					IL_0E12:
					num37 = num29;
					num80 = subbandAn.nomCBlkW;
					num81 = subbandAn.nomCBlkH;
					num24 = (int)Math.Floor((double)(subbandAn.ulcy - num49) / (double)num81);
					num6 = (int)Math.Floor((double)(num38 - num49) / (double)num81);
					num5 = (int)Math.Floor((double)(num37 - 1 - num49) / (double)num81);
					num25 = (int)Math.Floor((double)(subbandAn.ulcx - num48) / (double)num80);
					num8 = (int)Math.Floor((double)(num54 - num48) / (double)num80);
					num7 = (int)Math.Floor((double)(num53 - 1 - num48) / (double)num80);
					num = 160;
					continue;
					IL_0EE4:
					this.ᜏ[A_0][A_1][A_2][num4].nblk[1] = 0;
					this.ᜄ[A_0][A_1][A_2][num4][1] = new TagTreeEncoder(0, 0);
					this.ᜅ[A_0][A_1][A_2][num4][1] = new TagTreeEncoder(0, 0);
					num = 134;
					continue;
					IL_0FC8:
					num = 34;
					continue;
					IL_109A:
					num = 23;
					continue;
					IL_10CE:
					num = 53;
					continue;
					IL_112A:
					num = 158;
					continue;
					IL_10F1:
					num48 = cbULX;
					num49 = 0;
					num3 = num48 + num14 * num50;
					num31 = num3 + num50;
					num39 = num49 + num12 * num51;
					num16 = num39 + num51;
					subbandAn = (SubbandAn)anSubbandTree.getSubbandByIdx(A_2, 2);
					goto IL_112A;
					IL_1174:
					num54 = num40;
					num = 61;
					continue;
					IL_11D0:
					num53 = num63;
					num = 57;
					continue;
					IL_121C:
					num38 = num43;
					num = 82;
					continue;
					IL_1278:
					num37 = num47;
					num80 = subbandAn.nomCBlkW;
					num81 = subbandAn.nomCBlkH;
					num24 = (int)Math.Floor((double)(subbandAn.ulcy - num49) / (double)num81);
					num6 = (int)Math.Floor((double)(num38 - num49) / (double)num81);
					num5 = (int)Math.Floor((double)(num37 - 1 - num49) / (double)num81);
					num25 = (int)Math.Floor((double)(subbandAn.ulcx - num48) / (double)num80);
					num8 = (int)Math.Floor((double)(num54 - num48) / (double)num80);
					num7 = (int)Math.Floor((double)(num53 - 1 - num48) / (double)num80);
					num = 128;
					continue;
					IL_134A:
					this.ᜏ[A_0][A_1][A_2][num4].nblk[2] = 0;
					this.ᜄ[A_0][A_1][A_2][num4][2] = new TagTreeEncoder(0, 0);
					this.ᜅ[A_0][A_1][A_2][num4][2] = new TagTreeEncoder(0, 0);
					num = 31;
					continue;
					IL_142E:
					num = 52;
					continue;
					IL_1500:
					num = 109;
					continue;
					IL_1534:
					num = 107;
					continue;
					IL_1557:
					num48 = 0;
					num49 = 0;
					num3 = num48 + num14 * num50;
					num31 = num3 + num50;
					num39 = num49 + num12 * num51;
					num16 = num39 + num51;
					subbandAn = (SubbandAn)anSubbandTree.getSubbandByIdx(A_2, 3);
					num = 151;
					continue;
					IL_15D9:
					num54 = num45;
					num = 105;
					continue;
					IL_1635:
					num53 = num67;
					num = 63;
					continue;
					IL_1681:
					num38 = num58;
					num = 56;
					continue;
					IL_16DD:
					num37 = num28;
					num80 = subbandAn.nomCBlkW;
					num81 = subbandAn.nomCBlkH;
					num24 = (int)Math.Floor((double)(subbandAn.ulcy - num49) / (double)num81);
					num6 = (int)Math.Floor((double)(num38 - num49) / (double)num81);
					num5 = (int)Math.Floor((double)(num37 - 1 - num49) / (double)num81);
					num25 = (int)Math.Floor((double)(subbandAn.ulcx - num48) / (double)num80);
					num8 = (int)Math.Floor((double)(num54 - num48) / (double)num80);
					num7 = (int)Math.Floor((double)(num53 - 1 - num48) / (double)num80);
					num = 126;
					continue;
					IL_17AF:
					this.ᜏ[A_0][A_1][A_2][num4].nblk[3] = 0;
					this.ᜄ[A_0][A_1][A_2][num4][3] = new TagTreeEncoder(0, 0);
					this.ᜅ[A_0][A_1][A_2][num4][3] = new TagTreeEncoder(0, 0);
					num = 131;
					continue;
					IL_1893:
					num = 100;
					continue;
					IL_1965:
					num = 76;
					continue;
					IL_1999:
					num = 48;
					continue;
					IL_19BC:
					num14++;
					num4++;
					num = 146;
					continue;
					IL_19D6:
					num = 75;
					continue;
					IL_1A0D:
					num = 8;
				}
				return;
			}
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0003C408 File Offset: 0x0003B408
		public virtual BitOutputBuffer encodePacket(int ly, int c, int r, int t, CBlkRateDistStats[][] cbs, int[][] tIndx, BitOutputBuffer hbuf, byte[] bbuf, int pIdx)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				int num2 = 97;
				for (;;)
				{
					CBlkRateDistStats[] array;
					int num4;
					int[] array2;
					int num3;
					int num6;
					int num8;
					int num9;
					int num11;
					int num12;
					int num10;
					int num13;
					int num14;
					int num15;
					int num16;
					int num17;
					int[] array3;
					int num18;
					int num19;
					int num20;
					int num22;
					int num23;
					int num24;
					int num25;
					int num26;
					int num27;
					int num28;
					int num29;
					int num30;
					SubbandAn anSubbandTree;
					int num31;
					int num32;
					int num34;
					int num35;
					int num36;
					int num37;
					int num38;
					int num39;
					switch (num2)
					{
					case 0:
						num3 = array[num4].truncIdxs[array2[num4]] + 1;
						goto IL_12F3;
					case 1:
					{
						TagTreeEncoder tagTreeEncoder;
						int num5;
						tagTreeEncoder.encode(num5, num6, ly, hbuf);
						int num7 = array[num4].skipMSBP + 1;
						num8 = 1;
						num2 = 173;
						continue;
					}
					case 2:
						goto IL_0667;
					case 3:
						num9 = array[num4].truncRates[num8] - num9;
						num10 = this.ᜆ[t][c][r][num11][num4] + MathUtil.log2(num12);
						num2 = 54;
						continue;
					case 4:
						if (num13 >= num14)
						{
							num2 = 126;
							continue;
						}
						num2 = 104;
						continue;
					case 5:
						goto IL_15BB;
					case 6:
						if (hbuf.Length == 0)
						{
							num2 = 51;
							continue;
						}
						return hbuf;
					case 7:
						goto IL_137A;
					case 8:
						num2 = 10;
						continue;
					case 9:
					{
						PrecInfo precInfo;
						if (precInfo.cblk[num15] != null)
						{
							num2 = 39;
							continue;
						}
						num2 = 186;
						continue;
					}
					case 10:
						if (bbuf.Length < this.ᜋ)
						{
							num2 = 167;
							continue;
						}
						goto IL_13D0;
					case 11:
						num16 = 0;
						goto IL_06FB;
					case 12:
					{
						PrecInfo precInfo;
						if (precInfo.cblk[num15][num17] != null)
						{
							num2 = 144;
							continue;
						}
						num2 = 134;
						continue;
					}
					case 13:
					{
						PrecInfo precInfo;
						if (precInfo.nblk[num11] != 0)
						{
							num2 = 77;
							continue;
						}
						goto IL_0A9C;
					}
					case 14:
						num16 = MathUtil.log2(num9);
						goto IL_06FB;
					case 15:
						num2 = 135;
						continue;
					case 16:
						goto IL_0F72;
					case 17:
						if (array3[num4] > array2[num4])
						{
							num2 = 53;
							continue;
						}
						num2 = 49;
						continue;
					case 18:
						hbuf.writeBits(480 | (num12 - 5), 9);
						num2 = 71;
						continue;
					case 19:
						num2 = 68;
						continue;
					case 20:
						num18 = array[num4].truncRates[array[num4].truncIdxs[array2[num4]]];
						goto IL_144A;
					case 21:
						if (array[num4].isTermPass[num8])
						{
							num2 = 136;
							continue;
						}
						goto IL_0385;
					case 22:
						goto IL_0795;
					case 23:
						goto IL_0403;
					case 24:
						if (num19 >= num20)
						{
							num2 = 40;
							continue;
						}
						this.ᜆ[t][c][r][num11][num4]++;
						hbuf.writeBit(1);
						num19++;
						num2 = 110;
						continue;
					case 25:
						if (array2[num4] >= 0)
						{
							num2 = 62;
							continue;
						}
						num2 = 155;
						continue;
					case 26:
						if (array2[num4] >= 0)
						{
							num2 = 94;
							continue;
						}
						num2 = 42;
						continue;
					case 27:
						num15++;
						num2 = 102;
						continue;
					case 28:
						goto IL_16B3;
					case 29:
					{
						if (pIdx >= this.ᜏ[t][c][r].Length)
						{
							num2 = 188;
							continue;
						}
						PrecInfo precInfo = this.ᜏ[t][c][r][pIdx];
						bool flag = true;
						int num21 = num22;
						num2 = 5;
						continue;
					}
					case 30:
						if (array2[num4] != -1)
						{
							num2 = 65;
							continue;
						}
						goto IL_0361;
					case 31:
						if (num8 >= num23)
						{
							num2 = 78;
							continue;
						}
						num2 = 171;
						continue;
					case 32:
						num13++;
						num2 = 108;
						continue;
					case 33:
					{
						PrecInfo precInfo;
						num24 = precInfo.cblk[num15][num17].Length;
						goto IL_0F14;
					}
					case 34:
					{
						TagTreeEncoder tagTreeEncoder2;
						tagTreeEncoder2.setValue(num13, num25, array[num4].skipMSBP);
						num2 = 47;
						continue;
					}
					case 35:
						goto IL_0C0D;
					case 36:
						goto IL_08CD;
					case 37:
						goto IL_0F72;
					case 38:
					{
						int num5;
						num5++;
						num2 = 168;
						continue;
					}
					case 39:
						num2 = 178;
						continue;
					case 40:
						num12 = 0;
						num9 = array[num4].truncRates[num8];
						num2 = 44;
						continue;
					case 41:
					{
						bool flag;
						if (flag)
						{
							num2 = 181;
							continue;
						}
						num2 = 90;
						continue;
					}
					case 42:
						num26 = 0;
						goto IL_109F;
					case 43:
						if (array3[num4] > array2[num4])
						{
							num2 = 59;
							continue;
						}
						goto IL_16B3;
					case 44:
						goto IL_057E;
					case 45:
					{
						PrecInfo precInfo;
						int num21;
						if (precInfo.nblk[num21] != 0)
						{
							num2 = 182;
							continue;
						}
						num21++;
						num2 = 92;
						continue;
					}
					case 46:
						goto IL_09A0;
					case 47:
						goto IL_0484;
					case 48:
						goto IL_100C;
					case 49:
					{
						if (array2[num4] >= 0)
						{
							num2 = 140;
							continue;
						}
						TagTreeEncoder tagTreeEncoder;
						int num5;
						tagTreeEncoder.encode(num5, num6, ly, hbuf);
						num2 = 37;
						continue;
					}
					case 50:
					{
						if (num27 >= num28)
						{
							num2 = 86;
							continue;
						}
						PrecInfo precInfo;
						Coord coord = precInfo.cblk[num15][num17][num27].idx;
						SubbandAn subbandAn;
						num4 = coord.x + coord.y * subbandAn.numCb.x;
						num2 = 72;
						continue;
					}
					case 51:
						goto IL_11F7;
					case 52:
						if (num9 <= 0)
						{
							num2 = 70;
							continue;
						}
						num2 = 14;
						continue;
					case 53:
						num2 = 180;
						continue;
					case 54:
						if (num9 <= 0)
						{
							num2 = 19;
							continue;
						}
						num2 = 131;
						continue;
					case 55:
						goto IL_0403;
					case 56:
						goto IL_12CF;
					case 57:
						num29 = 0;
						goto IL_0F98;
					case 58:
						goto IL_0A22;
					case 59:
						num2 = 91;
						continue;
					case 60:
					{
						if (num15 >= num30)
						{
							num2 = 166;
							continue;
						}
						SubbandAn subbandAn = (SubbandAn)anSubbandTree.getSubbandByIdx(r, num15);
						array2 = this.ᜇ[t][c][r][num15];
						array = cbs[num15];
						array3 = tIndx[num15];
						num2 = 9;
						continue;
					}
					case 61:
						goto IL_13D0;
					case 62:
						num2 = 20;
						continue;
					case 63:
						num3 = 0;
						goto IL_12F3;
					case 64:
						goto IL_03A0;
					case 65:
						num2 = 83;
						continue;
					case 66:
						goto IL_0754;
					case 67:
						hbuf.writeBits(65408 | (num12 - 36), 16);
						num2 = 23;
						continue;
					case 68:
						num31 = 0;
						goto IL_17DC;
					case 69:
						goto IL_0385;
					case 70:
						num2 = 11;
						continue;
					case 71:
						goto IL_0403;
					case 72:
						if (array3[num4] > array2[num4])
						{
							num2 = 158;
							continue;
						}
						goto IL_152A;
					case 73:
						hbuf = new BitOutputBuffer();
						num2 = 100;
						continue;
					case 74:
						if (array2[num4] < 0)
						{
							num2 = 151;
							continue;
						}
						num12 = array[num4].truncIdxs[array3[num4]] - array[num4].truncIdxs[array2[num4]] - 1;
						num2 = 113;
						continue;
					case 75:
						if (array[num4].isTermPass[num8])
						{
							num2 = 189;
							continue;
						}
						goto IL_057E;
					case 76:
						num32 = 1;
						goto IL_15E1;
					case 77:
					{
						TagTreeEncoder tagTreeEncoder = this.ᜄ[t][c][r][pIdx][num11];
						TagTreeEncoder tagTreeEncoder2 = this.ᜅ[t][c][r][pIdx][num11];
						array2 = this.ᜇ[t][c][r][num11];
						array = cbs[num11];
						array3 = tIndx[num11];
						num2 = 133;
						continue;
					}
					case 78:
					{
						num9 = array[num4].truncRates[num8] - num9;
						int num33 = MathUtil.log2(num12) + this.ᜆ[t][c][r][num11][num4];
						hbuf.writeBits(num9, num33);
						num2 = 16;
						continue;
					}
					case 79:
						num2 = 107;
						continue;
					case 80:
						if (array2[num4] >= 0)
						{
							num2 = 137;
							continue;
						}
						num2 = 142;
						continue;
					case 81:
						goto IL_0FAE;
					case 82:
						goto IL_09A0;
					case 83:
						if (array[num4].truncIdxs[array2[num4]] <= array[num4].nROIcp - 1)
						{
							num2 = 145;
							continue;
						}
						goto IL_046B;
					case 84:
					{
						int num21;
						if (num21 >= num30)
						{
							num2 = 148;
							continue;
						}
						num2 = 45;
						continue;
					}
					case 85:
						this.ᜋ += array[num4].truncRates[array[num4].truncIdxs[array3[num4]]];
						num2 = 48;
						continue;
					case 86:
						num17++;
						num2 = 149;
						continue;
					case 87:
					{
						int num7;
						if (num8 > num7)
						{
							num2 = 85;
							continue;
						}
						int num5;
						TagTreeEncoder tagTreeEncoder2;
						tagTreeEncoder2.encode(num5, num6, num8, hbuf);
						num8++;
						num2 = 138;
						continue;
					}
					case 88:
						num34 = 1;
						goto IL_13F4;
					case 89:
						hbuf.writeBit(0);
						num12 = 1;
						num23 = array[num4].truncIdxs[array3[num4]];
						num2 = 25;
						continue;
					case 90:
						if (hbuf == null)
						{
							num2 = 73;
							continue;
						}
						hbuf.reset();
						num2 = 2;
						continue;
					case 91:
						if (array2[num4] < 0)
						{
							num2 = 139;
							continue;
						}
						goto IL_16B3;
					case 92:
						goto IL_15BB;
					case 93:
						goto IL_152A;
					case 94:
						num2 = 154;
						continue;
					case 95:
					{
						PrecInfo precInfo;
						num29 = precInfo.cblk[num11][num13].Length;
						goto IL_0F98;
					}
					case 96:
					{
						int num5;
						PrecInfo precInfo;
						if (num5 >= precInfo.cblk[num11].Length)
						{
							num2 = 165;
							continue;
						}
						num6 = 0;
						num2 = 127;
						continue;
					}
					case 98:
						switch (num35)
						{
						case 0:
							hbuf.writeBit(0);
							num2 = 174;
							continue;
						case 1:
							hbuf.writeBits(2, 2);
							num2 = 55;
							continue;
						case 2:
						case 3:
						case 4:
							hbuf.writeBits(12 | (num12 - 2), 4);
							num2 = 160;
							continue;
						default:
							num2 = 121;
							continue;
						}
						break;
					case 99:
						goto IL_14E5;
					case 100:
						goto IL_0667;
					case 101:
						goto IL_13AA;
					case 102:
						goto IL_16D7;
					case 103:
						if (num12 <= 163)
						{
							num2 = 67;
							continue;
						}
						goto IL_0C6A;
					case 104:
					{
						PrecInfo precInfo;
						if (precInfo.cblk[num11][num13] != null)
						{
							num2 = 164;
							continue;
						}
						num2 = 57;
						continue;
					}
					case 105:
						num2 = 30;
						continue;
					case 106:
						if (num36 >= num20)
						{
							num2 = 89;
							continue;
						}
						this.ᜆ[t][c][r][num11][num4]++;
						hbuf.writeBit(1);
						num36++;
						num2 = 111;
						continue;
					case 107:
					{
						PrecInfo precInfo;
						num37 = precInfo.cblk[num11].Length;
						goto IL_0B87;
					}
					case 108:
						goto IL_0B06;
					case 109:
						num2 = 21;
						continue;
					case 110:
						goto IL_033B;
					case 111:
						goto IL_0C12;
					case 112:
						if (num8 >= num23)
						{
							num2 = 3;
							continue;
						}
						num2 = 122;
						continue;
					case 113:
						goto IL_03A0;
					case 114:
						goto IL_08CD;
					case 115:
						hbuf = new BitOutputBuffer();
						num2 = 36;
						continue;
					case 116:
					{
						if (num11 >= num30)
						{
							num2 = 161;
							continue;
						}
						SubbandAn subbandAn = (SubbandAn)anSubbandTree.getSubbandByIdx(r, num11);
						num2 = 13;
						continue;
					}
					case 117:
						goto IL_0E54;
					case 118:
						num38 = array[num4].truncIdxs[array2[num4]] + 1;
						goto IL_0F86;
					case 119:
						if (r != 0)
						{
							num2 = 66;
							continue;
						}
						num2 = 88;
						continue;
					case 120:
						num34 = 4;
						goto IL_13F4;
					case 121:
						num2 = 15;
						continue;
					case 122:
						if (array[num4].isTermPass != null)
						{
							num2 = 163;
							continue;
						}
						goto IL_057E;
					case 123:
						num2 = 76;
						continue;
					case 124:
						goto IL_0E54;
					case 125:
						bbuf = (this.ᜊ = new byte[1]);
						num2 = 35;
						continue;
					case 126:
					{
						int num5 = 0;
						num2 = 7;
						continue;
					}
					case 127:
						goto IL_0FAE;
					case 128:
						goto IL_0A22;
					case 129:
						goto IL_0C12;
					case 130:
						num9 = array[num4].truncRates[array[num4].truncIdxs[array3[num4]]];
						Array.Copy(array[num4].data, 0, this.ᜊ, this.ᜋ, num9);
						num2 = 82;
						continue;
					case 131:
						num31 = MathUtil.log2(num9);
						goto IL_17DC;
					case 132:
						if (array2[num4] < 0)
						{
							num2 = 130;
							continue;
						}
						num9 = array[num4].truncRates[array[num4].truncIdxs[array3[num4]]] - array[num4].truncRates[array[num4].truncIdxs[array2[num4]]];
						Array.Copy(array[num4].data, array[num4].truncRates[array[num4].truncIdxs[array2[num4]]], this.ᜊ, this.ᜋ, num9);
						num2 = 46;
						continue;
					case 133:
					{
						PrecInfo precInfo;
						if (precInfo.cblk[num11] != null)
						{
							num2 = 79;
							continue;
						}
						num2 = 143;
						continue;
					}
					case 134:
						num24 = 0;
						goto IL_0F14;
					case 135:
						if (num12 <= 35)
						{
							num2 = 18;
							continue;
						}
						num2 = 103;
						continue;
					case 136:
					{
						num9 = array[num4].truncRates[num8] - num9;
						int num33 = MathUtil.log2(num12) + this.ᜆ[t][c][r][num11][num4];
						hbuf.writeBits(num9, num33);
						num12 = 0;
						num9 = array[num4].truncRates[num8];
						num2 = 69;
						continue;
					}
					case 137:
						num2 = 118;
						continue;
					case 138:
						goto IL_07CB;
					case 139:
					{
						TagTreeEncoder tagTreeEncoder;
						tagTreeEncoder.setValue(num13, num25, ly - 1);
						num2 = 28;
						continue;
					}
					case 140:
						hbuf.writeBit(0);
						num2 = 150;
						continue;
					case 141:
						if (hbuf == null)
						{
							num2 = 115;
							continue;
						}
						hbuf.reset();
						num2 = 114;
						continue;
					case 142:
						num38 = 0;
						goto IL_0F86;
					case 143:
						num37 = 0;
						goto IL_0B87;
					case 144:
						num2 = 33;
						continue;
					case 145:
						goto IL_0361;
					case 146:
						goto IL_16D7;
					case 147:
						num32 = 0;
						goto IL_15E1;
					case 148:
						goto IL_14E5;
					case 149:
						goto IL_13AA;
					case 150:
						goto IL_0F72;
					case 151:
						if (true)
						{
						}
						num12 = array[num4].truncIdxs[array3[num4]];
						num2 = 64;
						continue;
					case 152:
						if (ly == 1)
						{
							num2 = 34;
							continue;
						}
						goto IL_0484;
					case 153:
						goto IL_1212;
					case 154:
						num26 = array[num4].truncRates[array[num4].truncIdxs[array2[num4]]];
						goto IL_109F;
					case 155:
						num18 = 0;
						goto IL_144A;
					case 156:
					{
						if (num25 >= num28)
						{
							num2 = 32;
							continue;
						}
						PrecInfo precInfo;
						Coord coord = precInfo.cblk[num11][num13][num25].idx;
						SubbandAn subbandAn;
						num4 = coord.x + coord.y * subbandAn.numCb.x;
						num2 = 43;
						continue;
					}
					case 157:
						if (bbuf != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_1606;
					case 158:
						num2 = 132;
						continue;
					case 159:
						goto IL_1212;
					case 160:
						goto IL_0403;
					case 161:
						num2 = 157;
						continue;
					case 162:
						if (bbuf == null)
						{
							num2 = 125;
							continue;
						}
						goto IL_0EAF;
					case 163:
						num2 = 75;
						continue;
					case 164:
						num2 = 95;
						continue;
					case 165:
						goto IL_0A9C;
					case 166:
						this.ᜐ = true;
						num2 = 6;
						continue;
					case 167:
						goto IL_1606;
					case 168:
						goto IL_137A;
					case 169:
						goto IL_0B06;
					case 170:
						goto IL_100C;
					case 171:
						if (array[num4].isTermPass != null)
						{
							num2 = 109;
							continue;
						}
						goto IL_0385;
					case 172:
						goto IL_046B;
					case 173:
						goto IL_07CB;
					case 174:
						goto IL_0403;
					case 175:
						if (num17 >= num14)
						{
							num2 = 27;
							continue;
						}
						num2 = 12;
						continue;
					case 176:
						num2 = 0;
						continue;
					case 177:
						if (array[num4].nROIcoeff != 0)
						{
							num2 = 105;
							continue;
						}
						goto IL_046B;
					case 178:
					{
						PrecInfo precInfo;
						num39 = precInfo.cblk[num15].Length;
						goto IL_0AF0;
					}
					case 179:
						if (array2[num4] >= 0)
						{
							num2 = 176;
							continue;
						}
						num2 = 63;
						continue;
					case 180:
						if (array2[num4] < 0)
						{
							num2 = 1;
							continue;
						}
						hbuf.writeBit(1);
						this.ᜋ += array[num4].truncRates[array[num4].truncIdxs[array3[num4]]] - array[num4].truncRates[array[num4].truncIdxs[array2[num4]]];
						num2 = 170;
						continue;
					case 181:
						this.ᜐ = true;
						num2 = 141;
						continue;
					case 182:
					{
						bool flag = false;
						num2 = 99;
						continue;
					}
					case 183:
						goto IL_0795;
					case 184:
					{
						int num5;
						PrecInfo precInfo;
						if (num6 >= precInfo.cblk[num11][num5].Length)
						{
							num2 = 38;
							continue;
						}
						Coord coord = precInfo.cblk[num11][num5][num6].idx;
						SubbandAn subbandAn;
						num4 = coord.x + coord.y * subbandAn.numCb.x;
						num2 = 17;
						continue;
					}
					case 185:
						goto IL_033B;
					case 186:
						num39 = 0;
						goto IL_0AF0;
					case 187:
						goto IL_12CF;
					case 188:
						goto IL_1445;
					case 189:
						num9 = array[num4].truncRates[num8] - num9;
						num10 = this.ᜆ[t][c][r][num11][num4] + MathUtil.log2(num12);
						num2 = 52;
						continue;
					}
					if (r != 0)
					{
						num2 = 123;
						continue;
					}
					num2 = 147;
					continue;
					IL_033B:
					num2 = 24;
					continue;
					IL_0361:
					this.ᜍ = true;
					this.ᜎ = this.ᜋ;
					num2 = 172;
					continue;
					IL_0385:
					num8++;
					num12++;
					num2 = 183;
					continue;
					IL_03A0:
					num35 = num12;
					num2 = 98;
					continue;
					IL_0403:
					num12 = 1;
					num23 = array[num4].truncIdxs[array3[num4]];
					num2 = 26;
					continue;
					IL_046B:
					array2[num4] = array3[num4];
					num2 = 93;
					continue;
					IL_0484:
					num25++;
					num2 = 128;
					continue;
					IL_057E:
					num8++;
					num12++;
					num2 = 187;
					continue;
					IL_0667:
					this.ᜊ = null;
					this.ᜋ = 0;
					hbuf.writeBit(1);
					num11 = num22;
					num2 = 124;
					continue;
					IL_06FB:
					num20 = num16 + 1;
					num19 = num10;
					num2 = 185;
					continue;
					IL_0754:
					num2 = 120;
					continue;
					IL_09A0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0754;
					default:
						if (false)
						{
						}
						this.ᜋ += num9;
						num2 = 177;
						continue;
					}
					IL_0795:
					num2 = 31;
					continue;
					IL_07CB:
					num2 = 87;
					continue;
					IL_08CD:
					num2 = 162;
					continue;
					IL_0A22:
					num2 = 156;
					continue;
					IL_0A9C:
					num11++;
					num2 = 117;
					continue;
					IL_0AF0:
					num14 = num39;
					num17 = 0;
					num2 = 101;
					continue;
					IL_0B06:
					num2 = 4;
					continue;
					IL_0B87:
					num14 = num37;
					num13 = 0;
					num2 = 169;
					continue;
					IL_0C12:
					num2 = 106;
					continue;
					IL_0E54:
					num2 = 116;
					continue;
					IL_0F14:
					num28 = num24;
					num27 = 0;
					num2 = 159;
					continue;
					IL_0F72:
					num6++;
					num2 = 81;
					continue;
					IL_0F86:
					num8 = num38;
					num2 = 22;
					continue;
					IL_0F98:
					num28 = num29;
					num25 = 0;
					num2 = 58;
					continue;
					IL_0FAE:
					num2 = 184;
					continue;
					IL_100C:
					num2 = 74;
					continue;
					IL_109F:
					num9 = num26;
					num2 = 179;
					continue;
					IL_1212:
					num2 = 50;
					continue;
					IL_12CF:
					num2 = 112;
					continue;
					IL_12F3:
					num8 = num3;
					num20 = 0;
					num2 = 56;
					continue;
					IL_137A:
					num2 = 96;
					continue;
					IL_13AA:
					num2 = 175;
					continue;
					IL_13D0:
					this.ᜊ = bbuf;
					this.ᜋ = 0;
					num15 = num22;
					num2 = 146;
					continue;
					IL_13F4:
					num30 = num34;
					anSubbandTree = this.ᜂ.getAnSubbandTree(t, c);
					this.ᜍ = false;
					this.ᜎ = 0;
					num2 = 29;
					continue;
					IL_144A:
					num9 = num18;
					num2 = 80;
					continue;
					IL_14E5:
					num2 = 41;
					continue;
					IL_152A:
					num27++;
					num2 = 153;
					continue;
					IL_15BB:
					num2 = 84;
					continue;
					IL_15E1:
					num22 = num32;
					num2 = 119;
					continue;
					IL_1606:
					bbuf = new byte[this.ᜋ];
					num2 = 61;
					continue;
					IL_16B3:
					num2 = 152;
					continue;
					IL_16D7:
					num2 = 60;
					continue;
					IL_17DC:
					num20 = num31 + 1;
					num36 = num10;
					num2 = 129;
				}
				IL_0C0D:
				goto IL_0EAF;
				IL_0C6A:
				throw new ArithmeticException(PdfNamedAction.b("첀\ue282ﶄ\uee86\ue488ﺊ\ue08c꾎ﾐ\ue692\uf894\uf596ﲘ\ue99a붜\uf09e잠莢톤햦\udca8얪캬캮얰\udab2\udab4\ud9b6馸쮺튼횾꿀럂뛄\ue7c6곈돊껌\uaace듐럒냔돖", num));
				IL_0EAF:
				hbuf.writeBit(0);
				this.ᜋ = 0;
				return hbuf;
				IL_11F7:
				throw new ApplicationException(PdfNamedAction.b("\ud880\uec82\uf084Ꞇ\ue188\uea8aﮌ\uea8e놐\uf592杖\ue296\uf798ﾚ붜ﺞ膠솢키삦覨슪쎬辮\ue1b0\ud8b2솴\uf2b6ힸ\ud8ba튼\udbbe꓀뇂\ue9c4\ue7c6\ua4c8껊만\ua7ce뻐럒\uefd4\uf7d6볘뗚뻜냞藠蛢뗤蛦諨胪裬鯮", num));
				IL_1445:
				this.ᜐ = false;
				return hbuf;
			}
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0003DC20 File Offset: 0x0003CC20
		public virtual void save()
		{
			switch (0)
			{
			default:
			{
				int num = 59;
				for (;;)
				{
					int num2;
					int num4;
					int num3;
					int num9;
					int num11;
					int num12;
					int num13;
					int num14;
					int num15;
					int num16;
					int num17;
					switch (num)
					{
					case 0:
						num2 = 4;
						goto IL_061F;
					case 1:
					{
						if (true)
						{
						}
						int num5;
						int num6;
						num3 = this.ᜏ[num4][num5][num6].Length - 1;
						num = 6;
						continue;
					}
					case 2:
						goto IL_03F3;
					case 3:
						goto IL_05BE;
					case 4:
						goto IL_03BC;
					case 5:
						num4--;
						num = 3;
						continue;
					case 6:
						goto IL_0573;
					case 7:
					{
						int num5;
						if (num5 < 0)
						{
							num = 5;
							continue;
						}
						int[][][] array = this.ᜆ[num4][num5];
						int[][][] array2 = this.ᜈ[num4][num5];
						TagTreeEncoder[][][] array3 = this.ᜄ[num4][num5];
						TagTreeEncoder[][][] array4 = this.ᜅ[num4][num5];
						int num6 = array.Length - 1;
						num = 25;
						continue;
					}
					case 8:
					{
						int num7;
						if (num7 < 0)
						{
							num = 18;
							continue;
						}
						int num8;
						this.ᜈ[num8][num7] = new int[this.ᜆ[num8][num7].Length][][];
						this.ᜉ[num8][num7] = new int[this.ᜄ[num8][num7].Length][][];
						num9 = this.ᜆ[num8][num7].Length - 1;
						num = 4;
						continue;
					}
					case 9:
					{
						this.ᜈ = new int[this.ᜄ.Length][][][][];
						this.ᜉ = new int[this.ᜄ.Length][][][][];
						int num8 = this.ᜄ.Length - 1;
						num = 2;
						continue;
					}
					case 10:
					{
						int num6;
						num6--;
						num = 46;
						continue;
					}
					case 11:
					{
						int num10;
						if (num10 >= num11)
						{
							num = 16;
							continue;
						}
						TagTreeEncoder[][] array5;
						array5[num3][num10].save();
						TagTreeEncoder[][] array6;
						array6[num3][num10].save();
						num10++;
						num = 53;
						continue;
					}
					case 12:
						goto IL_033B;
					case 13:
						num12 = 0;
						goto IL_075D;
					case 14:
						goto IL_07A7;
					case 15:
					{
						int num7;
						num7--;
						num = 43;
						continue;
					}
					case 16:
						goto IL_0608;
					case 17:
					{
						int num6;
						if (num6 != 0)
						{
							num = 40;
							continue;
						}
						num = 22;
						continue;
					}
					case 18:
					{
						int num8;
						num8--;
						num = 36;
						continue;
					}
					case 19:
					{
						int num10 = num13;
						num = 39;
						continue;
					}
					case 20:
						goto IL_033B;
					case 21:
						num12 = 1;
						goto IL_075D;
					case 22:
						num14 = 0;
						goto IL_0782;
					case 23:
					{
						int num8;
						if (num8 < 0)
						{
							num = 52;
							continue;
						}
						this.ᜈ[num8] = new int[this.ᜄ[num8].Length][][][];
						this.ᜉ[num8] = new int[this.ᜄ[num8].Length][][][];
						int num7 = this.ᜄ[num8].Length - 1;
						num = 14;
						continue;
					}
					case 24:
					{
						int num5;
						num5--;
						num = 44;
						continue;
					}
					case 25:
						goto IL_0371;
					case 26:
						goto IL_05BE;
					case 27:
						goto IL_0260;
					case 28:
						goto IL_035B;
					case 29:
					{
						if (num4 < 0)
						{
							num = 47;
							continue;
						}
						int num5 = this.ᜄ[num4].Length - 1;
						num = 48;
						continue;
					}
					case 30:
						num14 = 1;
						goto IL_0782;
					case 31:
						if (num9 != 0)
						{
							num = 41;
							continue;
						}
						num = 13;
						continue;
					case 32:
						num = 34;
						continue;
					case 33:
						num2 = 1;
						goto IL_061F;
					case 34:
						num15 = 4;
						goto IL_0507;
					case 35:
						num15 = 1;
						goto IL_0507;
					case 36:
						goto IL_03F3;
					case 37:
						if (num3 < 0)
						{
							num = 10;
							continue;
						}
						num = 57;
						continue;
					case 38:
					{
						if (num9 < 0)
						{
							num = 15;
							continue;
						}
						int num7;
						int num8;
						this.ᜈ[num8][num7][num9] = new int[this.ᜆ[num8][num7][num9].Length][];
						this.ᜉ[num8][num7][num9] = new int[this.ᜇ[num8][num7][num9].Length][];
						num = 31;
						continue;
					}
					case 39:
						goto IL_0676;
					case 40:
						num = 30;
						continue;
					case 41:
						num = 21;
						continue;
					case 42:
						num = 0;
						continue;
					case 43:
						goto IL_07A7;
					case 44:
						goto IL_023B;
					case 45:
					{
						int num6;
						if (num6 != 0)
						{
							num = 42;
							continue;
						}
						num = 33;
						continue;
					}
					case 46:
						goto IL_0371;
					case 47:
						goto IL_05DE;
					case 48:
						goto IL_023B;
					case 49:
						if (num9 != 0)
						{
							num = 32;
							continue;
						}
						num = 35;
						continue;
					case 50:
					{
						int num6;
						if (num6 < 0)
						{
							num = 24;
							continue;
						}
						TagTreeEncoder[][][] array3;
						TagTreeEncoder[][] array5 = array3[num6];
						TagTreeEncoder[][][] array4;
						TagTreeEncoder[][] array6 = array4[num6];
						int num5;
						int[][] array7 = this.ᜇ[num4][num5][num6];
						int[][] array8 = this.ᜉ[num4][num5][num6];
						num = 17;
						continue;
					}
					case 51:
					{
						if (num16 >= num11)
						{
							num = 1;
							continue;
						}
						int num6;
						int[][][] array;
						int[][][] array2;
						Array.Copy(array[num6][num16], 0, array2[num6][num16], 0, array[num6][num16].Length);
						int[][] array7;
						int[][] array8;
						Array.Copy(array7[num16], 0, array8[num16], 0, array7[num16].Length);
						num16++;
						num = 55;
						continue;
					}
					case 52:
						goto IL_01B9;
					case 53:
						goto IL_0676;
					case 54:
					{
						if (num17 >= num11)
						{
							num = 28;
							continue;
						}
						int num7;
						int num8;
						this.ᜈ[num8][num7][num9][num17] = new int[this.ᜆ[num8][num7][num9][num17].Length];
						this.ᜉ[num8][num7][num9][num17] = new int[this.ᜇ[num8][num7][num9][num17].Length];
						num17++;
						num = 12;
						continue;
					}
					case 55:
						goto IL_0260;
					case 56:
						goto IL_03BC;
					case 57:
					{
						TagTreeEncoder[][] array5;
						if (num3 < array5.Length)
						{
							num = 19;
							continue;
						}
						goto IL_0608;
					}
					case 58:
						goto IL_0573;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_035B:
						num9--;
						num = 56;
						continue;
					default:
						if (false)
						{
						}
						if (this.ᜈ == null)
						{
							num = 9;
							continue;
						}
						break;
					}
					IL_01B9:
					num4 = this.ᜄ.Length - 1;
					num = 26;
					continue;
					IL_023B:
					num = 7;
					continue;
					IL_0260:
					num = 51;
					continue;
					IL_033B:
					num = 54;
					continue;
					IL_0371:
					num = 50;
					continue;
					IL_03BC:
					num = 38;
					continue;
					IL_03F3:
					num = 23;
					continue;
					IL_0507:
					num11 = num15;
					num17 = num13;
					num = 20;
					continue;
					IL_0573:
					num = 37;
					continue;
					IL_05BE:
					num = 29;
					continue;
					IL_0608:
					num3--;
					num = 58;
					continue;
					IL_061F:
					num11 = num2;
					num16 = num13;
					num = 27;
					continue;
					IL_0676:
					num = 11;
					continue;
					IL_075D:
					num13 = num12;
					num = 49;
					continue;
					IL_0782:
					num13 = num14;
					num = 45;
					continue;
					IL_07A7:
					num = 8;
				}
				IL_05DE:
				this.ᜌ = true;
				return;
			}
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0003E400 File Offset: 0x0003D400
		public virtual void restore()
		{
			switch (0)
			{
			default:
			{
				int num = 31;
				for (;;)
				{
					int num3;
					int num5;
					int num6;
					int num7;
					int num8;
					int num9;
					int num11;
					switch (num)
					{
					case 0:
					{
						int num2;
						if (num2 < 0)
						{
							num = 25;
							continue;
						}
						TagTreeEncoder[][][] array2;
						TagTreeEncoder[][] array = array2[num2];
						TagTreeEncoder[][][] array4;
						TagTreeEncoder[][] array3 = array4[num2];
						int num4;
						int[][] array5 = this.ᜇ[num3][num4][num2];
						int[][] array6 = this.ᜉ[num3][num4][num2];
						num = 23;
						continue;
					}
					case 1:
						goto IL_02FB;
					case 2:
						goto IL_0127;
					case 3:
						goto IL_0127;
					case 4:
						goto IL_040C;
					case 5:
					{
						int num4;
						if (num4 < 0)
						{
							num = 33;
							continue;
						}
						int[][][] array7 = this.ᜆ[num3][num4];
						int[][][] array8 = this.ᜈ[num3][num4];
						TagTreeEncoder[][][] array2 = this.ᜄ[num3][num4];
						TagTreeEncoder[][][] array4 = this.ᜅ[num3][num4];
						int num2 = array7.Length - 1;
						num = 2;
						continue;
					}
					case 6:
						goto IL_00D9;
					case 7:
						return;
					case 8:
						num5 = 4;
						goto IL_036D;
					case 9:
						goto IL_00D4;
					case 10:
					{
						int num2;
						int num4;
						num6 = this.ᜏ[num3][num4][num2].Length - 1;
						num = 1;
						continue;
					}
					case 11:
						goto IL_01F4;
					case 12:
						goto IL_03E7;
					case 13:
					{
						if (num7 >= num8)
						{
							num = 10;
							continue;
						}
						int num2;
						int[][][] array7;
						int[][][] array8;
						Array.Copy(array8[num2][num7], 0, array7[num2][num7], 0, array7[num2][num7].Length);
						int[][] array5;
						int[][] array6;
						Array.Copy(array6[num7], 0, array5[num7], 0, array5[num7].Length);
						num7++;
						num = 4;
						continue;
					}
					case 14:
						goto IL_03E7;
					case 15:
						num9 = 1;
						goto IL_0396;
					case 16:
						if (num6 < 0)
						{
							num = 20;
							continue;
						}
						num = 30;
						continue;
					case 17:
					{
						int num2;
						if (num2 != 0)
						{
							num = 22;
							continue;
						}
						num = 26;
						continue;
					}
					case 18:
						num9 = 0;
						goto IL_0396;
					case 19:
					{
						if (num3 < 0)
						{
							num = 7;
							continue;
						}
						int num4 = this.ᜄ[num3].Length - 1;
						num = 14;
						continue;
					}
					case 20:
					{
						int num2;
						num2--;
						num = 3;
						continue;
					}
					case 21:
					{
						int num10;
						if (num10 >= num8)
						{
							num = 6;
							continue;
						}
						TagTreeEncoder[][] array;
						array[num6][num10].restore();
						TagTreeEncoder[][] array3;
						array3[num6][num10].restore();
						num10++;
						num = 24;
						continue;
					}
					case 22:
						num = 8;
						continue;
					case 23:
					{
						int num2;
						if (num2 != 0)
						{
							num = 34;
							continue;
						}
						num = 18;
						continue;
					}
					case 24:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0197;
						default:
							if (false)
							{
							}
							goto IL_016C;
						}
						break;
					case 25:
					{
						int num4;
						num4--;
						num = 12;
						continue;
					}
					case 26:
						num5 = 1;
						goto IL_036D;
					case 27:
						goto IL_01F4;
					case 28:
						goto IL_040C;
					case 29:
						goto IL_02FB;
					case 30:
					{
						TagTreeEncoder[][] array;
						if (num6 < array.Length)
						{
							num = 35;
							continue;
						}
						goto IL_00D9;
					}
					case 32:
						goto IL_016C;
					case 33:
						num3--;
						goto IL_0197;
					case 34:
						num = 15;
						continue;
					case 35:
					{
						int num10 = num11;
						num = 32;
						continue;
					}
					}
					if (!this.ᜌ)
					{
						num = 9;
						continue;
					}
					if (true)
					{
					}
					this.ᜊ = null;
					num3 = this.ᜄ.Length - 1;
					num = 27;
					continue;
					IL_00D9:
					num6--;
					num = 29;
					continue;
					IL_0127:
					num = 0;
					continue;
					IL_016C:
					num = 21;
					continue;
					IL_0197:
					num = 11;
					continue;
					IL_01F4:
					num = 19;
					continue;
					IL_02FB:
					num = 16;
					continue;
					IL_036D:
					num8 = num5;
					num7 = num11;
					num = 28;
					continue;
					IL_0396:
					num11 = num9;
					num = 17;
					continue;
					IL_03E7:
					num = 5;
					continue;
					IL_040C:
					num = 13;
				}
				IL_00D4:
				throw new ArgumentException();
			}
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x0003E88C File Offset: 0x0003D88C
		public virtual void reset()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜌ = false;
					this.ᜊ = null;
					int num = this.ᜄ.Length - 1;
					int num2 = 14;
					for (;;)
					{
						int num3;
						int num4;
						int num6;
						int num8;
						int num9;
						int num11;
						switch (num2)
						{
						case 0:
						{
							if (num3 >= num4)
							{
								num2 = 6;
								continue;
							}
							int[][] array;
							ArrayUtil.intArraySet(array[num3], -1);
							int[][][] array2;
							int num5;
							ArrayUtil.intArraySet(array2[num5][num3], 3);
							num3++;
							num2 = 9;
							continue;
						}
						case 1:
							num6 = 0;
							goto IL_0389;
						case 2:
						{
							int num7;
							num7--;
							num2 = 19;
							continue;
						}
						case 3:
							num2 = 29;
							continue;
						case 4:
							goto IL_03DC;
						case 5:
							goto IL_0173;
						case 6:
						{
							int num5;
							int num7;
							num8 = this.ᜏ[num][num7][num5].Length - 1;
							num2 = 24;
							continue;
						}
						case 7:
							num2 = 13;
							continue;
						case 8:
							goto IL_0198;
						case 9:
							goto IL_01F9;
						case 10:
							goto IL_0218;
						case 11:
							num9 = 1;
							goto IL_01E7;
						case 12:
							goto IL_01F9;
						case 13:
							num9 = 4;
							goto IL_01E7;
						case 14:
							if (true)
							{
							}
							goto IL_03DC;
						case 15:
						{
							int num10 = num11;
							num2 = 8;
							continue;
						}
						case 16:
						{
							TagTreeEncoder[][] array3;
							if (num8 < array3.Length)
							{
								num2 = 15;
								continue;
							}
							goto IL_0218;
						}
						case 17:
						{
							if (num < 0)
							{
								num2 = 26;
								continue;
							}
							int num7 = this.ᜄ[num].Length - 1;
							num2 = 18;
							continue;
						}
						case 18:
							goto IL_029A;
						case 19:
							goto IL_029A;
						case 20:
						{
							int num7;
							if (num7 < 0)
							{
								num2 = 22;
								continue;
							}
							int[][][] array2 = this.ᜆ[num][num7];
							TagTreeEncoder[][][] array4 = this.ᜄ[num][num7];
							TagTreeEncoder[][][] array5 = this.ᜅ[num][num7];
							int num5 = array2.Length - 1;
							num2 = 21;
							continue;
						}
						case 21:
							goto IL_0173;
						case 22:
							goto IL_022C;
						case 23:
						{
							int num5;
							if (num5 != 0)
							{
								num2 = 3;
								continue;
							}
							num2 = 1;
							continue;
						}
						case 24:
							goto IL_0278;
						case 25:
							goto IL_0198;
						case 26:
							return;
						case 27:
						{
							int num5;
							num5--;
							num2 = 5;
							continue;
						}
						case 28:
							goto IL_0278;
						case 29:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_022C;
							default:
								if (false)
								{
								}
								num6 = 1;
								goto IL_0389;
							}
							break;
						case 30:
						{
							int num10;
							if (num10 >= num4)
							{
								num2 = 10;
								continue;
							}
							TagTreeEncoder[][] array3;
							array3[num8][num10].reset();
							TagTreeEncoder[][] array6;
							array6[num8][num10].reset();
							num10++;
							num2 = 25;
							continue;
						}
						case 31:
							if (num8 < 0)
							{
								num2 = 27;
								continue;
							}
							num2 = 16;
							continue;
						case 32:
						{
							int num5;
							if (num5 < 0)
							{
								num2 = 2;
								continue;
							}
							TagTreeEncoder[][][] array4;
							TagTreeEncoder[][] array3 = array4[num5];
							TagTreeEncoder[][][] array5;
							TagTreeEncoder[][] array6 = array5[num5];
							int num7;
							int[][] array = this.ᜇ[num][num7][num5];
							num2 = 23;
							continue;
						}
						case 33:
						{
							int num5;
							if (num5 != 0)
							{
								num2 = 7;
								continue;
							}
							num2 = 11;
							continue;
						}
						}
						break;
						IL_0173:
						num2 = 32;
						continue;
						IL_0198:
						num2 = 30;
						continue;
						IL_01E7:
						num4 = num9;
						num3 = num11;
						num2 = 12;
						continue;
						IL_01F9:
						num2 = 0;
						continue;
						IL_0218:
						num8--;
						num2 = 28;
						continue;
						IL_022C:
						num--;
						num2 = 4;
						continue;
						IL_0278:
						num2 = 31;
						continue;
						IL_029A:
						num2 = 20;
						continue;
						IL_0389:
						num11 = num6;
						num2 = 33;
						continue;
						IL_03DC:
						num2 = 17;
					}
				}
				return;
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0003EC98 File Offset: 0x0003DC98
		public virtual PrecInfo getPrecInfo(int t, int c, int r, int p)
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
			return this.ᜏ[t][c][r][p];
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0003ECE4 File Offset: 0x0003DCE4
		// Note: this type is marked as 'beforefieldinit'.
		static PktEncoder()
		{
			int num = 16;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			PktEncoder.ᜁ = new string[][]
			{
				new string[]
				{
					PdfNamedAction.b("\ude8d\ue38f\ufd91\ue493", num),
					PdfNamedAction.b("햍겏\ue691ﶓ歹ﶗ몙\uf59b瞧\ud89f鲡念蚥잧쒩킫솭횯풱\uefb3隵\ue3b7蚹좻ힽ겿ꟁ\ue4c3꿅곇닉\uf2cb鏍\uf0cf뷑뫓\uaad5럗볙뫛ﻝ컟쳡쫣믥", num),
					PdfNamedAction.b("\udd8d\ue08f\uf791\uf793ﾕﺗ\uf399鍊\ued9d肟햡첣쎥\udca7슩즫\udcad邯솱삳ힵ쪷캹鲻톽ꚿ\ue2c1듃Ʂꯇꇉ꧋뫍\uf0cf𣏕蟓駕裗\uf3d9ﳛ돝臟郡迣菥髧駩쳫鷭飯鷱至髵鳷\udaf9黻鯽\u20ff省眃挅氇␉Ⰻ⤍缏簑㌓㘕紗琙紛簝䰟䜡圣ਥ\u0827ഩ䌫䠭嘯ᔱᐳ刵儷䤹崻尽ⰿ❁㝃晅ⅇ㹉手", num),
					PdfNamedAction.b("\ue18d\uf68f\uf491", num)
				},
				new string[]
				{
					PdfNamedAction.b("\ude8d\uf58f\ue291ﲓ", num),
					PdfNamedAction.b("햍겏\ue691ﶓ歹ﶗ몙\uf59b瞧\ud89f鲡念蚥잧쒩킫솭횯풱\uefb3隵\ue3b7蚹좻ힽ겿ꟁ\ue4c3\ue6c5ꇇ껉듋\uf0cd跏\uf2d1믓룕ꓗ뗙뫛룝샟쳡쫣죥뗧", num),
					PdfNamedAction.b("\udd8d\ue08f\uf791\uf793ﾕﺗ\uf399鍊\ued9d肟햡첣쎥\udca7슩즫\udcad邯ힱ\udab3튵颷햹\udabb麽낿ꏁꟃ귅귇뻉\ueccbꛍ뗏돑냓돕\uaad7龎\uf4db鯝냟ꫡ췣웥藧诩黫藭闯胱蟳훵请鋹鏻诽泿昁␃搅洇⨉Ⰻ笍挏眑瀓㠕㠗㴙猛瀝ܟȡ䄣䠥䤧䠩䀫䬭䌯ḱᐳᄵ圷尹娻\u193d怿♁ⵃ㕅⥇⡉⁋⭍⍏牑㵓≕癗", num),
					PdfNamedAction.b("\ue18d\uf68f\uf491", num)
				}
			};
		}

		// Token: 0x040000B8 RID: 184
		private bool \u25D9\u0084\u008E\u0093;

		// Token: 0x040000B9 RID: 185
		private float \u25D8\u0097\u0090\u0096;

		// Token: 0x040000BA RID: 186
		public const char OPT_PREFIX = 'P';

		// Token: 0x040000BB RID: 187
		private const int ᜀ = 3;

		// Token: 0x040000BC RID: 188
		private static readonly string[][] ᜁ;

		// Token: 0x040000BD RID: 189
		private CodedCBlkDataSrcEnc ᜂ;

		// Token: 0x040000BE RID: 190
		private EncoderSpecs ᜃ;

		// Token: 0x040000BF RID: 191
		private long[] \u25D8\u00A0\u008A\u008B;

		// Token: 0x040000C0 RID: 192
		private TagTreeEncoder[][][][][] ᜄ;

		// Token: 0x040000C1 RID: 193
		private TagTreeEncoder[][][][][] ᜅ;

		// Token: 0x040000C2 RID: 194
		private long[] \u2609\u008F\u009D\u0085;

		// Token: 0x040000C3 RID: 195
		private int[][][][][] ᜆ;

		// Token: 0x040000C4 RID: 196
		private int[][][][][] ᜇ;

		// Token: 0x040000C5 RID: 197
		private int[][][][][] ᜈ;

		// Token: 0x040000C6 RID: 198
		private int[][][][][] ᜉ;

		// Token: 0x040000C7 RID: 199
		private byte[] ᜊ;

		// Token: 0x040000C8 RID: 200
		private int ᜋ;

		// Token: 0x040000C9 RID: 201
		private byte[] \u2593\u0095\u009C\u0089;

		// Token: 0x040000CA RID: 202
		private bool ᜌ;

		// Token: 0x040000CB RID: 203
		private bool ᜍ;

		// Token: 0x040000CC RID: 204
		private string \u2460\u008D\u00AD\u0091;

		// Token: 0x040000CD RID: 205
		private int ᜎ;

		// Token: 0x040000CE RID: 206
		private PrecInfo[][][][] ᜏ;

		// Token: 0x040000CF RID: 207
		private bool ᜐ;
	}
}
