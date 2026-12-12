using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream.writer;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.encoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy.encoder
{
	// Token: 0x02000D29 RID: 3369
	public class EBCOTRateAllocator : PostCompRateAllocator
	{
		// Token: 0x060065FF RID: 26111 RVA: 0x00518264 File Offset: 0x00517264
		public EBCOTRateAllocator(CodedCBlkDataSrcEnc src, LayersInfo lyrs, CodestreamWriter writer, EncoderSpecs encSpec, ParameterList pl)
			: base(src, lyrs.TotNumLayers, writer, encSpec)
		{
			this.ᜌ = lyrs;
			this.ᜊ = new int[64];
			int numTiles = src.getNumTiles();
			int numComps = this.NumComps;
			this.ᜅ = new CBlkRateDistStats[numTiles][][][][];
			for (int i = 0; i < numTiles; i++)
			{
				this.ᜅ[i] = new CBlkRateDistStats[numComps][][][];
			}
			this.ᜆ = new int[numTiles][][][][][];
			for (int j = 0; j < numTiles; j++)
			{
				this.ᜆ[j] = new int[this.num_Layers][][][][];
				for (int k = 0; k < this.num_Layers; k++)
				{
					this.ᜆ[j][k] = new int[numComps][][][];
				}
			}
			Coord coord = null;
			Coord coord2 = null;
			int cbULX = src.CbULX;
			int cbULY = src.CbULY;
			src.setTile(0, 0);
			for (int l = 0; l < numTiles; l++)
			{
				coord2 = src.getNumTiles(coord2);
				coord = src.getTile(coord);
				int imgULX = this.ImgULX;
				int imgULY = this.ImgULY;
				int num = imgULX + this.ImgWidth;
				int num2 = imgULY + this.ImgHeight;
				int tilePartULX = src.TilePartULX;
				int tilePartULY = src.TilePartULY;
				int nomTileWidth = src.NomTileWidth;
				int nomTileHeight = src.NomTileHeight;
				int num3 = ((coord.x == 0) ? imgULX : (tilePartULX + coord.x * nomTileWidth));
				int num4 = ((coord.y == 0) ? imgULY : (tilePartULY + coord.y * nomTileHeight));
				int num5 = ((coord.x != coord2.x - 1) ? (tilePartULX + (coord.x + 1) * nomTileWidth) : num);
				int num6 = ((coord.y != coord2.y - 1) ? (tilePartULY + (coord.y + 1) * nomTileHeight) : num2);
				for (int m = 0; m < numComps; m++)
				{
					SubbandAn anSubbandTree = src.getAnSubbandTree(l, m);
					int num7 = anSubbandTree.resLvl + 1;
					if (this.ᜇ == null)
					{
						Coord[][][] array = new Coord[numTiles][][];
						for (int n = 0; n < numTiles; n++)
						{
							array[n] = new Coord[numComps][];
						}
						this.ᜇ = array;
					}
					if (this.ᜇ[l][m] == null)
					{
						this.ᜇ[l][m] = new Coord[num7];
					}
					int compSubsX = src.getCompSubsX(m);
					int compSubsY = src.getCompSubsY(m);
					int num8 = (int)Math.Ceiling((double)num3 / (double)compSubsX);
					int num9 = (int)Math.Ceiling((double)num4 / (double)compSubsY);
					int num10 = (int)Math.Ceiling((double)num5 / (double)compSubsX);
					int num11 = (int)Math.Ceiling((double)num6 / (double)compSubsY);
					this.ᜅ[l][m] = new CBlkRateDistStats[num7][][];
					for (int num12 = 0; num12 < this.num_Layers; num12++)
					{
						this.ᜆ[l][num12][m] = new int[num7][][];
					}
					for (int num13 = 0; num13 < num7; num13++)
					{
						int num14 = (int)Math.Ceiling((double)num8 / (double)(1 << num7 - 1 - num13));
						int num15 = (int)Math.Ceiling((double)num9 / (double)(1 << num7 - 1 - num13));
						int num16 = (int)Math.Ceiling((double)num10 / (double)(1 << num7 - 1 - num13));
						int num17 = (int)Math.Ceiling((double)num11 / (double)(1 << num7 - 1 - num13));
						double num18 = (double)encSpec.pss.getPPX(l, m, num13);
						double num19 = (double)encSpec.pss.getPPY(l, m, num13);
						this.ᜇ[l][m][num13] = new Coord();
						if (num16 > num14)
						{
							this.ᜇ[l][m][num13].x = (int)Math.Ceiling((double)(num16 - cbULX) / num18) - (int)Math.Floor((double)(num14 - cbULX) / num18);
						}
						else
						{
							this.ᜇ[l][m][num13].x = 0;
						}
						if (num17 > num15)
						{
							this.ᜇ[l][m][num13].y = (int)Math.Ceiling((double)(num17 - cbULY) / num19) - (int)Math.Floor((double)(num15 - cbULY) / num19);
						}
						else
						{
							this.ᜇ[l][m][num13].y = 0;
						}
						int num20 = ((num13 == 0) ? 0 : 1);
						int num21 = ((num13 == 0) ? 1 : 4);
						this.ᜅ[l][m][num13] = new CBlkRateDistStats[num21][];
						for (int num12 = 0; num12 < this.num_Layers; num12++)
						{
							this.ᜆ[l][num12][m][num13] = new int[num21][];
						}
						for (int num22 = num20; num22 < num21; num22++)
						{
							SubbandAn subbandAn = (SubbandAn)anSubbandTree.getSubbandByIdx(num13, num22);
							Coord numCb = subbandAn.numCb;
							int num23 = numCb.x * numCb.y;
							this.ᜅ[l][m][num13][num22] = new CBlkRateDistStats[num23];
							for (int num12 = 0; num12 < this.num_Layers; num12++)
							{
								this.ᜆ[l][num12][m][num13][num22] = new int[num23];
								for (int num24 = 0; num24 < num23; num24++)
								{
									this.ᜆ[l][num12][m][num13][num22][num24] = -1;
								}
							}
						}
					}
				}
				if (l != numTiles - 1)
				{
					src.nextTile();
				}
			}
			this.ᜋ = new PktEncoder(src, encSpec, this.ᜇ, pl);
		}

		// Token: 0x06006600 RID: 26112 RVA: 0x00518920 File Offset: 0x00517920
		public override void runAndWrite()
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
			this.ᜀ();
		}

		// Token: 0x06006601 RID: 26113 RVA: 0x00518964 File Offset: 0x00517964
		public override void initialize()
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num9;
				for (;;)
				{
					int numTiles = this.src.getNumTiles();
					int numComps = this.src.NumComps;
					this.ᜁ();
					int num2 = this.ᜊ[0];
					int num3 = 0;
					int num4 = 76;
					for (;;)
					{
						int num5;
						Progression[] array;
						int num6;
						int num7;
						int num8;
						double num13;
						double num15;
						int num16;
						int num19;
						int num22;
						int num26;
						int num27;
						int num28;
						switch (num4)
						{
						case 0:
							goto IL_09F4;
						case 1:
							num4 = 60;
							continue;
						case 2:
							if (num5 >= array.Length)
							{
								num4 = 80;
								continue;
							}
							num4 = 52;
							continue;
						case 3:
							goto IL_0AC9;
						case 4:
							goto IL_0AEF;
						case 5:
							goto IL_03B4;
						case 6:
							if (num6 < 0)
							{
								num4 = 54;
								continue;
							}
							this.ᜈ[num6] = new spr\u22E8();
							num6--;
							num4 = 26;
							continue;
						case 7:
							if (num7 > num2)
							{
								num4 = 65;
								continue;
							}
							goto IL_066F;
						case 8:
							this.ᜈ = new spr\u22E8[this.num_Layers];
							num6 = this.num_Layers - 1;
							num4 = 55;
							continue;
						case 9:
							if (num8 == 0)
							{
								num4 = 90;
								continue;
							}
							num9 = 0;
							num4 = 79;
							continue;
						case 10:
						{
							int num10;
							int num11;
							if (num10 < num11)
							{
								num4 = 67;
								continue;
							}
							int num14;
							int num12 = (int)num13 - num14;
							this.ᜈ[num6].ᜀ = num12;
							num13 *= num15;
							num6++;
							num4 = 70;
							continue;
						}
						case 11:
						{
							if (num16 >= numComps)
							{
								num4 = 13;
								continue;
							}
							int num18;
							int num17 = this.src.getAnSubbandTree(num18, num16).resLvl + 1;
							num4 = 57;
							continue;
						}
						case 12:
							goto IL_0A1A;
						case 13:
						{
							int num18;
							num18++;
							num4 = 74;
							continue;
						}
						case 14:
							goto IL_0A1A;
						case 15:
							num3++;
							num4 = 69;
							continue;
						case 16:
						{
							num6 = 0;
							num19 = 0;
							int num12 = 0;
							num4 = 77;
							continue;
						}
						case 17:
							if (this.num_Layers == 1)
							{
								num4 = 1;
								continue;
							}
							this.num_Layers--;
							num6--;
							num4 = 86;
							continue;
						case 18:
						{
							int num20;
							num20 += 2;
							num4 = 32;
							continue;
						}
						case 19:
							goto IL_0BC2;
						case 20:
							return;
						case 21:
							goto IL_0978;
						case 22:
						{
							int num21;
							if (num21 >= numTiles)
							{
								num4 = 8;
								continue;
							}
							this.ᜂ.reset();
							this.ᜂ.encodeTilePartHeader(0, num21);
							int num14;
							num14 += this.ᜂ.Length;
							num21++;
							num4 = 0;
							continue;
						}
						case 23:
							if (num9 >= numTiles)
							{
								num4 = 20;
								continue;
							}
							num4 = 81;
							continue;
						case 24:
							goto IL_031D;
						case 25:
							if (num22 >= array.Length)
							{
								num4 = 43;
								continue;
							}
							num4 = 75;
							continue;
						case 26:
							goto IL_026D;
						case 27:
							goto IL_0A5E;
						case 28:
							goto IL_0A77;
						case 29:
							goto IL_04C2;
						case 30:
						{
							int num17;
							int num23;
							if (num23 >= num17)
							{
								num4 = 56;
								continue;
							}
							int num18;
							int num24 = this.ᜇ[num18][num16][num23].x * this.ᜇ[num18][num16][num23].y;
							int num11;
							num11 += 32 * num24;
							num23++;
							num4 = 31;
							continue;
						}
						case 31:
							goto IL_0AC9;
						case 32:
							goto IL_04FD;
						case 33:
						{
							float num25;
							num7 = (int)(this.ᜌ.getTargetBitrate(num19 + 1) * num25);
							num4 = 7;
							continue;
						}
						case 34:
							goto IL_04A6;
						case 35:
						{
							int num14 = this.ᜂ.Length;
							float num25 = (float)(this.src.ImgWidth * this.src.ImgHeight) / 8f;
							int num21 = 0;
							num4 = 91;
							continue;
						}
						case 36:
							goto IL_0356;
						case 37:
						{
							int num10 = num7 - ((num6 >= 0) ? this.ᜈ[num6].ᜀ : 0);
							num4 = 5;
							continue;
						}
						case 38:
						{
							if (num6 >= this.num_Layers - 1)
							{
								num4 = 50;
								continue;
							}
							float num25;
							num13 = Math.Floor((double)(this.ᜌ.getTargetBitrate(num19) * num25));
							num4 = 46;
							continue;
						}
						case 39:
						{
							int num18;
							if (num18 >= numTiles)
							{
								num4 = 16;
								continue;
							}
							num16 = 0;
							num4 = 92;
							continue;
						}
						case 40:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0664;
							default:
								if (false)
								{
								}
								goto IL_0B73;
							}
							break;
						case 41:
							goto IL_03B4;
						case 42:
							if (num8 == 0)
							{
								num4 = 27;
								continue;
							}
							goto IL_04AB;
						case 43:
							num4 = 42;
							continue;
						case 44:
							goto IL_0460;
						case 45:
						{
							int num20;
							num20 += 6;
							num4 = 89;
							continue;
						}
						case 46:
							if (num19 < this.ᜌ.NOptPoints - 1)
							{
								num4 = 33;
								continue;
							}
							num7 = 1;
							num4 = 66;
							continue;
						case 47:
							array = (Progression[])this.encSpec.pocs.getTileDef(num9);
							num8 = array.Length;
							num22 = 0;
							num4 = 71;
							continue;
						case 48:
							goto IL_08B6;
						case 49:
						{
							if (num26 >= numComps)
							{
								num4 = 15;
								continue;
							}
							int num17 = this.src.getAnSubbandTree(num3, num26).resLvl + 1;
							num4 = 88;
							continue;
						}
						case 50:
						{
							num6 = this.num_Layers - 2;
							int num14;
							float num25;
							num7 = (int)(this.ᜌ.TotBitrate * num25) - num14;
							num4 = 37;
							continue;
						}
						case 51:
							goto IL_08B6;
						case 52:
							if (array[num5].lye > this.num_Layers)
							{
								num4 = 53;
								continue;
							}
							goto IL_01E1;
						case 53:
							goto IL_0664;
						case 54:
						{
							int num11 = 0;
							int num18 = 0;
							num4 = 19;
							continue;
						}
						case 55:
							goto IL_026D;
						case 56:
							goto IL_031D;
						case 57:
						{
							int num18;
							if (!this.src.precinctPartitionUsed(num16, num18))
							{
								num4 = 78;
								continue;
							}
							int num23 = 0;
							num4 = 3;
							continue;
						}
						case 58:
						{
							if (num3 >= numTiles)
							{
								num4 = 35;
								continue;
							}
							int num20 = 2;
							num4 = 62;
							continue;
						}
						case 59:
						{
							int num10;
							int num11;
							if (num10 >= num11)
							{
								num4 = 28;
								continue;
							}
							num4 = 17;
							continue;
						}
						case 60:
						{
							int num10;
							if (num10 <= 0)
							{
								num4 = 34;
								continue;
							}
							goto IL_0A77;
						}
						case 61:
							goto IL_01F8;
						case 62:
							if (((string)this.encSpec.sops.getTileDef(num3)).ToUpper().Equals(PdfNamedAction.b("\ue787\ue489", num).ToUpper()))
							{
								num4 = 45;
								continue;
							}
							goto IL_099E;
						case 63:
						{
							if (num27 >= num28)
							{
								num4 = 85;
								continue;
							}
							int num14;
							int num12;
							int num10 = (int)num13 - num12 - num14;
							num4 = 10;
							continue;
						}
						case 64:
						{
							int num17;
							int num20;
							num2 += this.num_Layers * num20 * num17;
							num4 = 29;
							continue;
						}
						case 65:
							num7 = num2;
							num4 = 84;
							continue;
						case 66:
							goto IL_066F;
						case 67:
							num13 *= num15;
							this.num_Layers--;
							num4 = 40;
							continue;
						case 68:
							goto IL_0830;
						case 69:
							goto IL_06B6;
						case 70:
							goto IL_0B73;
						case 71:
							goto IL_01F8;
						case 72:
							array[num22].lye = this.num_Layers;
							num4 = 4;
							continue;
						case 73:
							if (((string)this.encSpec.ephs.getTileDef(num3)).ToUpper().Equals(PdfNamedAction.b("\ue787\ue489", num).ToUpper()))
							{
								num4 = 18;
								continue;
							}
							goto IL_04FD;
						case 74:
							goto IL_0BC2;
						case 75:
							if (array[num22].lye > this.num_Layers)
							{
								num4 = 72;
								continue;
							}
							goto IL_0AEF;
						case 76:
							goto IL_06B6;
						case 77:
							goto IL_0CC2;
						case 78:
						{
							int num11;
							int num17;
							num11 += 32 * num17;
							num4 = 24;
							continue;
						}
						case 79:
							goto IL_0978;
						case 80:
							num4 = 9;
							continue;
						case 81:
							if (this.encSpec.pocs.isTileSpecified(num9))
							{
								num4 = 47;
								continue;
							}
							goto IL_04AB;
						case 82:
						{
							int num17;
							int num29;
							if (num29 >= num17)
							{
								num4 = 93;
								continue;
							}
							int num24 = this.ᜇ[num3][num26][num29].x * this.ᜇ[num3][num26][num29].y;
							int num20;
							num2 += this.num_Layers * num20 * num24;
							num29++;
							num4 = 48;
							continue;
						}
						case 83:
							goto IL_0356;
						case 84:
							goto IL_066F;
						case 85:
							num19++;
							num4 = 94;
							continue;
						case 86:
						{
							int num10 = num7 - ((num6 >= 0) ? this.ᜈ[num6].ᜀ : 0);
							num4 = 41;
							continue;
						}
						case 87:
							goto IL_01E1;
						case 88:
						{
							if (!this.src.precinctPartitionUsed(num26, num3))
							{
								num4 = 64;
								continue;
							}
							int num29 = 0;
							num4 = 51;
							continue;
						}
						case 89:
							goto IL_099E;
						case 90:
							goto IL_04F8;
						case 91:
							goto IL_09F4;
						case 92:
							goto IL_0460;
						case 93:
							goto IL_04C2;
						case 94:
							goto IL_0CC2;
						case 95:
							goto IL_0830;
						}
						break;
						IL_01E1:
						num5++;
						num4 = 95;
						continue;
						IL_01F8:
						num4 = 25;
						continue;
						IL_026D:
						num4 = 6;
						continue;
						IL_031D:
						num16++;
						num4 = 44;
						continue;
						IL_0356:
						num4 = 49;
						continue;
						IL_03B4:
						num4 = 59;
						continue;
						IL_0460:
						num4 = 11;
						continue;
						IL_04AB:
						num9++;
						num4 = 21;
						continue;
						IL_04C2:
						num26++;
						num4 = 36;
						continue;
						IL_04FD:
						num26 = 0;
						if (true)
						{
						}
						num4 = 83;
						continue;
						IL_0664:
						array[num5].lye = this.num_Layers;
						num4 = 87;
						continue;
						IL_066F:
						num28 = this.ᜌ.getExtraLayers(num19) + 1;
						num15 = Math.Exp(Math.Log((double)num7 / num13) / (double)num28);
						this.ᜈ[num6].ᜂ = true;
						num27 = 0;
						num4 = 14;
						continue;
						IL_06B6:
						num4 = 58;
						continue;
						IL_0830:
						num4 = 2;
						continue;
						IL_08B6:
						num4 = 82;
						continue;
						IL_0978:
						num4 = 23;
						continue;
						IL_099E:
						num4 = 73;
						continue;
						IL_09F4:
						num4 = 22;
						continue;
						IL_0A1A:
						num4 = 63;
						continue;
						IL_0A77:
						num6++;
						this.ᜈ[num6].ᜀ = num7;
						this.ᜈ[num6].ᜂ = true;
						array = (Progression[])this.encSpec.pocs.getDefault();
						num8 = array.Length;
						num5 = 0;
						num4 = 68;
						continue;
						IL_0AC9:
						num4 = 30;
						continue;
						IL_0AEF:
						num22++;
						num4 = 61;
						continue;
						IL_0B73:
						num27++;
						num4 = 12;
						continue;
						IL_0BC2:
						num4 = 39;
						continue;
						IL_0CC2:
						num4 = 38;
					}
				}
				IL_04A6:
				throw new ArgumentException(PdfNamedAction.b("잇ﲉ\ue98bﲍ\uf18fﺑ\uf893뚕\uec97ﮙ\uee9b劣얟횡蒣쒥솧\udea9\udeab쾭쒯ힱ钳습ힷ햹鲻튽꾿뗁\ue8c3\ue6c5꿇ꏉ뫋ꯍ뻏\uf2d1ꃓ뻕뷗龎뿛ꯝ鋟郡臣裥鳧쫩軫蟭蓯틱蟳苵諷鿹鷻鏽\u20ff樁愃朅氇漉縋⸍缏搑焓搕瀗缙紛稝", num));
				IL_04F8:
				throw new ApplicationException(PdfNamedAction.b("\udd87\ue489\ued8b\uec8dﲏ\uf791뒓\ue295\uf797몙\uf59b\uf09d즟횡춣장쒧쎩횫쮭邯삱햳습\uddb7骹\uddbb튽겿귁ꟃꟅ볇ꗉ뻋\uf4cd\uf0cf鳑믓\uf6d5볗뿙뫛뿝闟軡郣웥飧飩菫觭苯韱蟳藵釷闹鋻\udefd瓿笁球挅⠇戉洋納』瀑焓猕瘗㨙砛笝䘟䬡䨣䌥䰧Щ", num));
				IL_0A5E:
				throw new ApplicationException(PdfNamedAction.b("\udd87\ue489\ued8b\uec8dﲏ\uf791뒓\ue295\uf797몙\uf59b\uf09d즟횡춣장쒧쎩횫쮭邯삱햳습\uddb7骹\uddbb튽겿귁ꟃꟅ볇ꗉ뻋\uf4cd\uf0cf鳑믓\uf6d5볗뿙뫛뿝闟軡郣웥飧飩菫觭苯韱蟳藵釷闹鋻\udefd瓿笁球挅⠇戉洋納』瀑焓猕瘗㨙砛笝䘟䬡䨣䌥䰧\u0a29䨫䄭䈯ሱ䀳張吷弹᰻", num) + num9);
			}
			}
		}

		// Token: 0x06006602 RID: 26114 RVA: 0x00519674 File Offset: 0x00518674
		private new void ᜁ()
		{
			int num = 5;
			switch (0)
			{
			default:
				for (;;)
				{
					CBlkRateDistStats cblkRateDistStats = null;
					Coord coord = null;
					this.ᜍ = 0f;
					this.ᜎ = float.MaxValue;
					int numComps = this.src.NumComps;
					int numTiles = this.src.getNumTiles();
					int num2 = 0;
					int num3 = 0;
					ProgressWatch progressWatch = FacilityManager.ProgressWatch;
					this.src.setTile(0, 0);
					int num4 = 0;
					int num5 = 35;
					for (;;)
					{
						SubbandAn subbandAn;
						int num6;
						int num7;
						SubbandAn anSubbandTree;
						float num9;
						int num8;
						int num10;
						int sbandIdx;
						int num11;
						switch (num5)
						{
						case 0:
							goto IL_03DC;
						case 1:
							this.src.nextTile();
							if (true)
							{
							}
							num5 = 20;
							continue;
						case 2:
							num2 += subbandAn.numCb.x * subbandAn.numCb.y;
							num5 = 11;
							continue;
						case 3:
							goto IL_0618;
						case 4:
							goto IL_0570;
						case 5:
							goto IL_0474;
						case 6:
							goto IL_0570;
						case 7:
							goto IL_04A1;
						case 8:
							goto IL_01D9;
						case 9:
							goto IL_04A1;
						case 10:
							if (progressWatch != null)
							{
								num5 = 52;
								continue;
							}
							goto IL_0252;
						case 11:
							goto IL_037C;
						case 12:
							num5 = 30;
							continue;
						case 13:
							goto IL_0252;
						case 14:
							goto IL_0700;
						case 15:
							num2 += subbandAn.numCb.x * subbandAn.numCb.y;
							num5 = 31;
							continue;
						case 16:
							num2 += subbandAn.numCb.x * subbandAn.numCb.y;
							num5 = 0;
							continue;
						case 17:
							if ((cblkRateDistStats = this.src.getNextCodeBlock(num6, cblkRateDistStats)) == null)
							{
								num5 = 3;
								continue;
							}
							num5 = 24;
							continue;
						case 18:
							if (num6 >= numComps)
							{
								num5 = 27;
								continue;
							}
							goto IL_04FC;
						case 19:
							progressWatch.initProgressWatch(0, num2, PdfNamedAction.b("욂\ueb84\ue486\ue688\uef8a\ue48c\ue18e\uf690뎒\ue194ﺖ\uf598ﺚ붜", num) + num4 + PdfNamedAction.b("궂ꮄꦆ", num));
							num5 = 5;
							continue;
						case 20:
							goto IL_06CD;
						case 21:
							if (subbandAn != null)
							{
								num5 = 16;
								continue;
							}
							goto IL_03DC;
						case 22:
							if (num4 >= numTiles)
							{
								num5 = 32;
								continue;
							}
							num3 = 0;
							num2 = 0;
							num6 = 0;
							num5 = 4;
							continue;
						case 23:
							goto IL_0487;
						case 24:
							if (progressWatch != null)
							{
								num5 = 46;
								continue;
							}
							goto IL_0700;
						case 25:
							goto IL_01D9;
						case 26:
							if (num7 == 0)
							{
								num5 = 44;
								continue;
							}
							subbandAn = (SubbandAn)anSubbandTree.getSubbandByIdx(num7, 1);
							num5 = 53;
							continue;
						case 27:
							num5 = 10;
							continue;
						case 28:
							goto IL_0784;
						case 29:
							if (subbandAn != null)
							{
								num5 = 58;
								continue;
							}
							goto IL_03DC;
						case 30:
							if (progressWatch != null)
							{
								num5 = 19;
								continue;
							}
							goto IL_0474;
						case 31:
							goto IL_02AF;
						case 32:
							return;
						case 33:
							if (num4 < numTiles - 1)
							{
								num5 = 1;
								continue;
							}
							goto IL_06CD;
						case 34:
							num8 = EBCOTRateAllocator.ᜀ(num9);
							num10--;
							num5 = 28;
							continue;
						case 35:
							goto IL_02FB;
						case 36:
							goto IL_0594;
						case 37:
							if (num6 >= numComps)
							{
								num5 = 12;
								continue;
							}
							anSubbandTree = this.src.getAnSubbandTree(num4, num6);
							num7 = 0;
							num5 = 9;
							continue;
						case 38:
							if (subbandAn != null)
							{
								num5 = 15;
								continue;
							}
							goto IL_02AF;
						case 39:
							goto IL_03DC;
						case 40:
							if (num10 < 0)
							{
								num5 = 41;
								continue;
							}
							num9 = cblkRateDistStats.truncSlopes[num10];
							num5 = 56;
							continue;
						case 41:
							this.ᜅ[num4][num6][num7][sbandIdx][cblkRateDistStats.m * coord.x + cblkRateDistStats.n] = cblkRateDistStats;
							cblkRateDistStats = null;
							num5 = 48;
							continue;
						case 42:
							goto IL_022C;
						case 43:
							if (num7 > anSubbandTree.resLvl)
							{
								num5 = 47;
								continue;
							}
							num5 = 26;
							continue;
						case 44:
							subbandAn = (SubbandAn)anSubbandTree.getSubbandByIdx(0, 0);
							num5 = 21;
							continue;
						case 45:
							if (num9 < this.ᜎ)
							{
								num5 = 54;
								continue;
							}
							goto IL_0487;
						case 46:
							num3++;
							progressWatch.updateProgressWatch(num3, null);
							num5 = 14;
							continue;
						case 47:
							num6++;
							num5 = 6;
							continue;
						case 48:
							goto IL_04FC;
						case 49:
							if (num11 <= num8)
							{
								num5 = 34;
								continue;
							}
							this.ᜊ[num11] += cblkRateDistStats.truncRates[cblkRateDistStats.truncIdxs[num10]];
							num11--;
							num5 = 42;
							continue;
						case 50:
							this.ᜍ = num9;
							num5 = 36;
							continue;
						case 51:
							goto IL_022C;
						case 52:
							progressWatch.terminateProgressWatch();
							num5 = 13;
							continue;
						case 53:
							if (subbandAn != null)
							{
								num5 = 2;
								continue;
							}
							goto IL_037C;
						case 54:
							this.ᜎ = num9;
							num5 = 23;
							continue;
						case 55:
							goto IL_0784;
						case 56:
							if (num9 > this.ᜍ)
							{
								num5 = 50;
								continue;
							}
							goto IL_0594;
						case 57:
							goto IL_02FB;
						case 58:
							num2 += subbandAn.numCb.x * subbandAn.numCb.y;
							num5 = 39;
							continue;
						}
						break;
						IL_01D9:
						num5 = 18;
						continue;
						IL_022C:
						num5 = 49;
						continue;
						IL_0252:
						num5 = 33;
						continue;
						IL_02AF:
						subbandAn = (SubbandAn)anSubbandTree.getSubbandByIdx(num7, 3);
						num5 = 29;
						continue;
						IL_02FB:
						num5 = 22;
						continue;
						IL_037C:
						subbandAn = (SubbandAn)anSubbandTree.getSubbandByIdx(num7, 2);
						num5 = 38;
						continue;
						IL_03DC:
						num7++;
						num5 = 7;
						continue;
						IL_0474:
						num6 = 0;
						num5 = 25;
						continue;
						IL_0487:
						num11 = EBCOTRateAllocator.ᜀ(num9);
						num5 = 51;
						continue;
						IL_04A1:
						num5 = 43;
						continue;
						IL_04FC:
						num5 = 17;
						continue;
						IL_0570:
						num5 = 37;
						continue;
						IL_0594:
						num5 = 45;
						continue;
						IL_0618:
						num6++;
						num5 = 8;
						continue;
						IL_06CD:
						num4++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0618;
						default:
							if (false)
							{
							}
							num5 = 57;
							continue;
						}
						IL_0700:
						SubbandAn sb = cblkRateDistStats.sb;
						num7 = sb.resLvl;
						sbandIdx = sb.sbandIdx;
						coord = sb.numCb;
						num8 = -1;
						num10 = cblkRateDistStats.nVldTrunc - 1;
						num5 = 55;
						continue;
						IL_0784:
						num5 = 40;
					}
				}
				return;
			}
		}

		// Token: 0x06006603 RID: 26115 RVA: 0x00519E2C File Offset: 0x00518E2C
		private void ᜀ()
		{
			int num = 10;
			switch (0)
			{
			default:
				for (;;)
				{
					int num2 = 0;
					BitOutputBuffer bitOutputBuffer = null;
					byte[] array = null;
					int numComps = this.src.NumComps;
					int numTiles = this.src.getNumTiles();
					float num3 = this.ᜍ;
					int[] array2 = new int[numTiles];
					int num4 = 0;
					int num5 = 0;
					int num6 = 27;
					for (;;)
					{
						int num9;
						int num10;
						int num11;
						int num12;
						int num14;
						int cs;
						switch (num6)
						{
						case 0:
						{
							int num7 = 0;
							num6 = 7;
							continue;
						}
						case 1:
							this.ᜈ[num5].ᜃ = num3;
							this.ᜈ[num5].ᜁ = num4;
							num5++;
							num6 = 20;
							continue;
						case 2:
							return;
						case 3:
							goto IL_02A7;
						case 4:
						{
							if (num5 >= this.num_Layers - 1)
							{
								num6 = 55;
								continue;
							}
							int num8;
							num3 = this.ᜀ(num8, this.ᜈ[num5 - 1]);
							num6 = 3;
							continue;
						}
						case 5:
							goto IL_048F;
						case 6:
							goto IL_02E0;
						case 7:
							goto IL_04A4;
						case 8:
							goto IL_0827;
						case 9:
							if (this.ᜋ.PacketWritable)
							{
								num6 = 30;
								continue;
							}
							goto IL_06D4;
						case 10:
						{
							int num8;
							num3 = this.ᜀ(num5, num3, num8, num4);
							num6 = 62;
							continue;
						}
						case 11:
							goto IL_034C;
						case 12:
							goto IL_0946;
						case 13:
						{
							int[][] array3;
							int lye;
							array3[num9][num10] = lye;
							num6 = 12;
							continue;
						}
						case 14:
						{
							if (num11 >= numComps)
							{
								num6 = 58;
								continue;
							}
							bool flag = ((string)this.encSpec.sops.getTileDef(num12)).ToUpper().Equals(PdfNamedAction.b("\ue787\ue489", num).ToUpper());
							bool flag2 = ((string)this.encSpec.ephs.getTileDef(num12)).ToUpper().Equals(PdfNamedAction.b("\ue787\ue489", num).ToUpper());
							SubbandAn subbandAn = this.src.getAnSubbandTree(num12, num11);
							int num13 = subbandAn.resLvl + 1;
							num6 = 36;
							continue;
						}
						case 15:
							goto IL_08C1;
						case 16:
							num6 = 4;
							continue;
						case 17:
						{
							if (num14 >= num2)
							{
								num6 = 38;
								continue;
							}
							int num7;
							SubbandAn subbandAn;
							this.ᜀ(num5, num11, num7, num12, subbandAn, num3, num14);
							bitOutputBuffer = this.ᜋ.encodePacket(num5 + 1, num11, num7, num12, this.ᜅ[num12][num11][num7], this.ᜆ[num12][num5][num11][num7], bitOutputBuffer, array, num14);
							num6 = 9;
							continue;
						}
						case 18:
							goto IL_07FF;
						case 19:
							goto IL_0A3C;
						case 20:
							goto IL_0730;
						case 21:
						{
							int[] array4;
							if (num10 <= array4[num9])
							{
								num6 = 13;
								continue;
							}
							goto IL_0946;
						}
						case 22:
							goto IL_06D4;
						case 23:
							goto IL_034C;
						case 24:
						{
							this.ᜋ.reset();
							int[] array4 = new int[numComps];
							int num15 = 0;
							num6 = 26;
							continue;
						}
						case 25:
						{
							int num16;
							num16++;
							num6 = 66;
							continue;
						}
						case 26:
							goto IL_09A7;
						case 27:
							goto IL_0730;
						case 28:
							this.ᜂ.reset();
							this.ᜂ.encodeTilePartHeader(0, num12);
							array2[num12] += this.ᜂ.Length;
							num6 = 65;
							continue;
						case 29:
							goto IL_04CA;
						case 30:
						{
							bool flag;
							bool flag2;
							int num17 = this.ᜁ.writePacketHead(bitOutputBuffer.Buffer, bitOutputBuffer.Length, true, flag, flag2);
							num17 += this.ᜁ.writePacketBody(this.ᜋ.LastBodyBuf, this.ᜋ.LastBodyLen, true, this.ᜋ.ROIinPkt, this.ᜋ.ROILen);
							num4 += num17;
							array2[num12] += num17;
							num6 = 22;
							continue;
						}
						case 31:
						{
							this.ᜂ.reset();
							int num15;
							this.ᜂ.encodeTilePartHeader(array2[num15], num15);
							this.ᜁ.commitBitstreamHeader(this.ᜂ);
							Progression[] array5 = (Progression[])this.encSpec.pocs.getTileDef(num15);
							int num16 = 0;
							num6 = 18;
							continue;
						}
						case 32:
							num6 = 52;
							continue;
						case 33:
							if (num5 == 0)
							{
								num6 = 28;
								continue;
							}
							goto IL_03DF;
						case 34:
							num11++;
							num6 = 29;
							continue;
						case 35:
						{
							int re;
							if (num10 >= re)
							{
								num6 = 67;
								continue;
							}
							num6 = 21;
							continue;
						}
						case 36:
							goto IL_0323;
						case 37:
							goto IL_02E0;
						case 38:
						{
							SubbandAn subbandAn = subbandAn.parentband;
							int num7;
							num7++;
							num6 = 51;
							continue;
						}
						case 39:
						{
							int num7;
							int num13;
							if (num7 >= num13)
							{
								num6 = 34;
								continue;
							}
							num2 = this.ᜇ[num12][num11][num7].x * this.ᜇ[num12][num11][num7].y;
							num14 = 0;
							num6 = 8;
							continue;
						}
						case 40:
						{
							int ce;
							if (num9 >= ce)
							{
								num6 = 25;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0478;
							default:
							{
								if (false)
								{
								}
								int rs;
								num10 = rs;
								num6 = 23;
								continue;
							}
							}
							break;
						}
						case 41:
							goto IL_048F;
						case 42:
							goto IL_048F;
						case 43:
						{
							int num16;
							Progression[] array5;
							if (num16 >= array5.Length)
							{
								num6 = 57;
								continue;
							}
							int lye = array5[num16].lye;
							cs = array5[num16].cs;
							int ce = array5[num16].ce;
							int rs = array5[num16].rs;
							int re = array5[num16].re;
							int type = array5[num16].type;
							num6 = 59;
							continue;
						}
						case 44:
							goto IL_048F;
						case 45:
						{
							SubbandAn subbandAn;
							if (subbandAn.subb_LL == null)
							{
								num6 = 0;
								continue;
							}
							subbandAn = subbandAn.subb_LL;
							num6 = 48;
							continue;
						}
						case 46:
							if (num12 >= numTiles)
							{
								num6 = 1;
								continue;
							}
							num6 = 33;
							continue;
						case 47:
							goto IL_09A7;
						case 48:
							goto IL_0323;
						case 49:
							if (this.ᜈ[num5].ᜂ)
							{
								num6 = 10;
								continue;
							}
							num6 = 53;
							continue;
						case 50:
							goto IL_08C1;
						case 51:
							goto IL_04A4;
						case 52:
							goto IL_0A6B;
						case 53:
							if (num5 > 0)
							{
								num6 = 16;
								continue;
							}
							goto IL_09CD;
						case 54:
						{
							if (num5 >= this.num_Layers)
							{
								num6 = 24;
								continue;
							}
							int num8 = this.ᜈ[num5].ᜀ;
							num6 = 49;
							continue;
						}
						case 55:
							goto IL_08BC;
						case 56:
							goto IL_0A3C;
						case 57:
						{
							int num15;
							num15++;
							num6 = 47;
							continue;
						}
						case 58:
							num12++;
							num6 = 50;
							continue;
						case 59:
						{
							int type;
							switch (type)
							{
							case 0:
							{
								int[][] array3;
								int lye;
								int num15;
								int re;
								int ce;
								int rs;
								this.writeLyResCompPos(num15, rs, re, cs, ce, array3, lye);
								num6 = 42;
								continue;
							}
							case 1:
							{
								int[][] array3;
								int lye;
								int num15;
								int re;
								int ce;
								int rs;
								this.writeResLyCompPos(num15, rs, re, cs, ce, array3, lye);
								if (true)
								{
								}
								num6 = 44;
								continue;
							}
							case 2:
							{
								int[][] array3;
								int lye;
								int num15;
								int re;
								int ce;
								int rs;
								this.writeResPosCompLy(num15, rs, re, cs, ce, array3, lye);
								num6 = 5;
								continue;
							}
							case 3:
							{
								int[][] array3;
								int lye;
								int num15;
								int re;
								int ce;
								int rs;
								this.writePosCompResLy(num15, rs, re, cs, ce, array3, lye);
								num6 = 41;
								continue;
							}
							case 4:
							{
								int[][] array3;
								int lye;
								int num15;
								int re;
								int ce;
								int rs;
								this.writeCompPosResLy(num15, rs, re, cs, ce, array3, lye);
								num6 = 60;
								continue;
							}
							default:
								num6 = 32;
								continue;
							}
							break;
						}
						case 60:
							goto IL_048F;
						case 61:
							goto IL_0827;
						case 62:
							goto IL_02A7;
						case 63:
						{
							int num15;
							if (num15 >= numTiles)
							{
								num6 = 2;
								continue;
							}
							int[][] array3 = new int[numComps][];
							int num18 = 0;
							num6 = 19;
							continue;
						}
						case 64:
							goto IL_04CA;
						case 65:
							goto IL_03DF;
						case 66:
							goto IL_07FF;
						case 67:
							goto IL_0478;
						case 68:
						{
							int num18;
							if (num18 >= numComps)
							{
								num6 = 31;
								continue;
							}
							int[] array4;
							int num15;
							array4[num18] = this.src.getAnSubbandTree(num15, num18).resLvl;
							int[][] array3;
							array3[num18] = new int[array4[num18] + 1];
							num18++;
							num6 = 56;
							continue;
						}
						}
						break;
						IL_02A7:
						num12 = 0;
						num6 = 15;
						continue;
						IL_02E0:
						num6 = 40;
						continue;
						IL_0323:
						num6 = 45;
						continue;
						IL_034C:
						num6 = 35;
						continue;
						IL_03DF:
						num11 = 0;
						num6 = 64;
						continue;
						IL_0478:
						num9++;
						num6 = 6;
						continue;
						IL_048F:
						num9 = cs;
						num6 = 37;
						continue;
						IL_04A4:
						num6 = 39;
						continue;
						IL_04CA:
						num6 = 14;
						continue;
						IL_06D4:
						num14++;
						num6 = 61;
						continue;
						IL_0730:
						num6 = 54;
						continue;
						IL_07FF:
						num6 = 43;
						continue;
						IL_0827:
						num6 = 17;
						continue;
						IL_08C1:
						num6 = 46;
						continue;
						IL_0946:
						num10++;
						num6 = 11;
						continue;
						IL_09A7:
						num6 = 63;
						continue;
						IL_0A3C:
						num6 = 68;
					}
				}
				IL_08BC:
				IL_09CD:
				throw new ArgumentException(PdfNamedAction.b("\udc87\ue289\ue98b꺍\uf68fﮑ\ue693\ue595\uec97몙ﶛ\uf09d쒟芡킣캥춧誩삫쾭쎯욱钳\udab5\ud9b7쎹\ud9bb첽\ue0bf뛁곃듅귇막\ua4cbꇍ볏뛑ꟓ\uf6d5뗗꿙꿛ꫝ샟胡臣웥蟧髩飫蟭鷯鯱軳鏵鳷", num));
				IL_0A6B:
				throw new ApplicationException(PdfNamedAction.b("\udd87\ue489ﾋﮍ\ue08f\ue291ﮓ\ue495\uec97ﾙ\uf89b뺝슟쮡킣蚥\udba7\udea9\udeab쮭톯\udfb1钳욵쪷햹\udbbb첽ꖿ뇁럃꿅Ꟈ\ua4c9\ueccb뫍ꧏꋑ뇓", num));
			}
		}

		// Token: 0x06006604 RID: 26116 RVA: 0x0051A8AC File Offset: 0x005198AC
		public virtual void writeResLyCompPos(int t, int rs, int re, int cs, int ce, int[][] lys, int lye)
		{
			int num = 13;
			switch (0)
			{
			default:
				for (;;)
				{
					int numComps = this.src.NumComps;
					int[] array = new int[numComps];
					BitOutputBuffer bitOutputBuffer = null;
					byte[] array2 = null;
					int num2 = 0;
					int num3 = 0;
					int num4 = 0;
					int num5 = 10;
					for (;;)
					{
						int num6;
						int num7;
						int num8;
						int num12;
						switch (num5)
						{
						case 0:
							goto IL_0258;
						case 1:
						{
							bool flag;
							bool flag2;
							this.ᜁ.writePacketHead(bitOutputBuffer.Buffer, bitOutputBuffer.Length, false, flag, flag2);
							this.ᜁ.writePacketBody(this.ᜋ.LastBodyBuf, this.ᜋ.LastBodyLen, false, this.ᜋ.ROIinPkt, this.ᜋ.ROILen);
							num5 = 13;
							continue;
						}
						case 2:
							if (num6 >= ce)
							{
								num5 = 20;
								continue;
							}
							num5 = 24;
							continue;
						case 3:
							goto IL_0408;
						case 4:
							goto IL_02E8;
						case 5:
							if (this.ᜋ.PacketWritable)
							{
								num5 = 1;
								continue;
							}
							goto IL_03DC;
						case 6:
							num7 = rs;
							num5 = 18;
							continue;
						case 7:
							goto IL_0481;
						case 8:
							if (num7 <= array[num8])
							{
								num5 = 41;
								continue;
							}
							goto IL_01F6;
						case 9:
							if (array[num4] > num3)
							{
								num5 = 27;
								continue;
							}
							goto IL_046A;
						case 10:
							goto IL_020D;
						case 11:
							goto IL_0258;
						case 12:
							goto IL_020D;
						case 13:
							goto IL_03DC;
						case 14:
						{
							int num9;
							if (num9 >= lys[num8][num7])
							{
								num5 = 46;
								continue;
							}
							goto IL_01F6;
						}
						case 15:
							if (num7 < lys[num8].Length)
							{
								num5 = 43;
								continue;
							}
							goto IL_01F6;
						case 16:
						{
							int num10;
							if (lys[num6][num7] < num10)
							{
								num5 = 44;
								continue;
							}
							goto IL_044E;
						}
						case 17:
							if (num4 >= numComps)
							{
								num5 = 6;
								continue;
							}
							array[num4] = this.src.getAnSubbandTree(t, num4).resLvl;
							num5 = 9;
							continue;
						case 18:
							goto IL_02E8;
						case 19:
							return;
						case 20:
						{
							int num10;
							int num9 = num10;
							num5 = 0;
							continue;
						}
						case 21:
							if (num7 >= re)
							{
								num5 = 19;
								continue;
							}
							num5 = 25;
							continue;
						case 22:
							goto IL_044E;
						case 23:
							goto IL_0408;
						case 24:
							if (num7 < lys[num6].Length)
							{
								num5 = 26;
								continue;
							}
							goto IL_044E;
						case 25:
							if (num7 <= num3)
							{
								num5 = 38;
								continue;
							}
							goto IL_0646;
						case 26:
							num5 = 16;
							continue;
						case 27:
							num3 = array[num4];
							num5 = 42;
							continue;
						case 28:
							goto IL_0646;
						case 29:
						{
							int num9;
							if (num9 >= lye)
							{
								num5 = 28;
								continue;
							}
							num8 = cs;
							num5 = 36;
							continue;
						}
						case 30:
						{
							int num9;
							num9++;
							num5 = 11;
							continue;
						}
						case 31:
							goto IL_03B6;
						case 32:
							goto IL_01F6;
						case 33:
						{
							int num9;
							float num11 = this.ᜈ[num9].ᜃ;
							SubbandAn subbandAn;
							this.ᜀ(num9, num8, num7, t, subbandAn, num11, num12);
							bitOutputBuffer = this.ᜋ.encodePacket(num9 + 1, num8, num7, t, this.ᜅ[t][num8][num7], this.ᜆ[t][num9][num8][num7], bitOutputBuffer, array2, num12);
							num5 = 5;
							continue;
						}
						case 34:
						{
							int num13;
							if (num13 <= num7)
							{
								num5 = 33;
								continue;
							}
							SubbandAn subbandAn = subbandAn.subb_LL;
							num13--;
							num5 = 40;
							continue;
						}
						case 35:
							if (num12 >= num2)
							{
								num5 = 32;
								continue;
							}
							goto IL_05CB;
						case 36:
							goto IL_03B6;
						case 37:
							goto IL_0481;
						case 38:
						{
							int num10 = 100000;
							num6 = cs;
							num5 = 3;
							continue;
						}
						case 39:
							if (num8 >= ce)
							{
								num5 = 30;
								continue;
							}
							num5 = 15;
							continue;
						case 40:
							goto IL_0232;
						case 41:
							num2 = this.ᜇ[t][num8][num7].x * this.ᜇ[t][num8][num7].y;
							num12 = 0;
							num5 = 7;
							continue;
						case 42:
							goto IL_046A;
						case 43:
							num5 = 14;
							continue;
						case 44:
						{
							int num10 = lys[num6][num7];
							num5 = 22;
							continue;
						}
						case 45:
							goto IL_0232;
						case 46:
							num5 = 8;
							continue;
						}
						break;
						IL_01F6:
						num8++;
						num5 = 31;
						continue;
						IL_020D:
						num5 = 17;
						continue;
						IL_0232:
						num5 = 34;
						continue;
						IL_0258:
						num5 = 29;
						continue;
						IL_02E8:
						num5 = 21;
						continue;
						IL_03B6:
						num5 = 39;
						continue;
						IL_03DC:
						num12++;
						num5 = 37;
						continue;
						IL_0408:
						num5 = 2;
						continue;
						IL_044E:
						if (true)
						{
						}
						num6++;
						num5 = 23;
						continue;
						IL_046A:
						num4++;
						num5 = 12;
						continue;
						IL_0481:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
						{
							IL_05CB:
							bool flag = ((string)this.encSpec.sops.getTileDef(t)).Equals(PdfNamedAction.b("\ue48a\ue38c", num));
							bool flag2 = ((string)this.encSpec.ephs.getTileDef(t)).Equals(PdfNamedAction.b("\ue48a\ue38c", num));
							SubbandAn subbandAn = this.src.getAnSubbandTree(t, num8);
							int num13 = array[num8];
							num5 = 45;
							continue;
						}
						default:
							if (false)
							{
							}
							num5 = 35;
							continue;
						}
						IL_0646:
						num7++;
						num5 = 4;
					}
				}
				return;
			}
		}

		// Token: 0x06006605 RID: 26117 RVA: 0x0051AF18 File Offset: 0x00519F18
		public virtual void writeLyResCompPos(int t, int rs, int re, int cs, int ce, int[][] lys, int lye)
		{
			int num = 3;
			switch (0)
			{
			default:
				for (;;)
				{
					int numComps = this.src.NumComps;
					BitOutputBuffer bitOutputBuffer = null;
					byte[] array = null;
					int num2 = 0;
					int num3 = 100000;
					int num4 = cs;
					int num5 = 4;
					for (;;)
					{
						int num8;
						int num9;
						int num10;
						switch (num5)
						{
						case 0:
						{
							int num6;
							num6++;
							num5 = 14;
							continue;
						}
						case 1:
							return;
						case 2:
							goto IL_01EC;
						case 3:
						{
							int num7;
							int resLvl;
							if (num7 <= resLvl)
							{
								num5 = 17;
								continue;
							}
							goto IL_0434;
						}
						case 4:
							goto IL_04CD;
						case 5:
						{
							int num7;
							if (num7 < lys[num8].Length)
							{
								num5 = 35;
								continue;
							}
							goto IL_0434;
						}
						case 6:
							goto IL_0203;
						case 7:
						{
							bool flag;
							bool flag2;
							this.ᜁ.writePacketHead(bitOutputBuffer.Buffer, bitOutputBuffer.Length, false, flag, flag2);
							this.ᜁ.writePacketBody(this.ᜋ.LastBodyBuf, this.ᜋ.LastBodyLen, false, this.ᜋ.ROIinPkt, this.ᜋ.ROILen);
							num5 = 19;
							continue;
						}
						case 8:
							goto IL_05D6;
						case 9:
							goto IL_051E;
						case 10:
						{
							int num7;
							num7++;
							num5 = 13;
							continue;
						}
						case 11:
						{
							int num6;
							if (num6 < lye)
							{
								int num7 = rs;
								num5 = 39;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_04F3;
							default:
								if (false)
								{
								}
								num5 = 1;
								continue;
							}
							break;
						}
						case 12:
							goto IL_051E;
						case 13:
							goto IL_02DC;
						case 14:
							goto IL_0374;
						case 15:
							num3 = lys[num4][num9];
							num5 = 2;
							continue;
						case 16:
							goto IL_05D6;
						case 17:
							num5 = 5;
							continue;
						case 18:
							goto IL_03DC;
						case 19:
							goto IL_044B;
						case 20:
							if (num9 >= lys.Length)
							{
								num5 = 30;
								continue;
							}
							num5 = 36;
							continue;
						case 21:
						{
							int num7;
							num2 = this.ᜇ[t][num8][num7].x * this.ᜇ[t][num8][num7].y;
							num10 = 0;
							num5 = 9;
							continue;
						}
						case 22:
							goto IL_0434;
						case 23:
						{
							int num6;
							float num11 = this.ᜈ[num6].ᜃ;
							int num7;
							SubbandAn subbandAn;
							this.ᜀ(num6, num8, num7, t, subbandAn, num11, num10);
							bitOutputBuffer = this.ᜋ.encodePacket(num6 + 1, num8, num7, t, this.ᜅ[t][num8][num7], this.ᜆ[t][num6][num8][num7], bitOutputBuffer, array, num10);
							num5 = 38;
							continue;
						}
						case 24:
						{
							int num6 = num3;
							num5 = 42;
							continue;
						}
						case 25:
							if (num9 < lys[num4].Length)
							{
								num5 = 31;
								continue;
							}
							goto IL_01EC;
						case 26:
						{
							int num6;
							int num7;
							if (num6 >= lys[num8][num7])
							{
								num5 = 21;
								continue;
							}
							goto IL_0434;
						}
						case 27:
							goto IL_04F3;
						case 28:
							goto IL_0203;
						case 29:
							if (num4 >= ce)
							{
								num5 = 24;
								continue;
							}
							num9 = 0;
							num5 = 18;
							continue;
						case 30:
							num4++;
							if (true)
							{
							}
							num5 = 37;
							continue;
						case 31:
							num5 = 33;
							continue;
						case 32:
						{
							if (num10 >= num2)
							{
								num5 = 22;
								continue;
							}
							bool flag = ((string)this.encSpec.sops.getTileDef(t)).Equals(PdfNamedAction.b("\uee80\ued82", num));
							bool flag2 = ((string)this.encSpec.ephs.getTileDef(t)).Equals(PdfNamedAction.b("\uee80\ued82", num));
							SubbandAn subbandAn = this.src.getAnSubbandTree(t, num8);
							int resLvl;
							int num12 = resLvl;
							num5 = 8;
							continue;
						}
						case 33:
							if (lys[num4][num9] < num3)
							{
								num5 = 15;
								continue;
							}
							goto IL_01EC;
						case 34:
						{
							if (num8 >= ce)
							{
								num5 = 10;
								continue;
							}
							int resLvl = this.src.getAnSubbandTree(t, num8).resLvl;
							num5 = 3;
							continue;
						}
						case 35:
							num5 = 26;
							continue;
						case 36:
							if (lys[num4] != null)
							{
								num5 = 27;
								continue;
							}
							goto IL_01EC;
						case 37:
							goto IL_04CD;
						case 38:
							if (this.ᜋ.PacketWritable)
							{
								num5 = 7;
								continue;
							}
							goto IL_044B;
						case 39:
							goto IL_02DC;
						case 40:
						{
							int num7;
							if (num7 >= re)
							{
								num5 = 0;
								continue;
							}
							num8 = cs;
							num5 = 6;
							continue;
						}
						case 41:
							goto IL_03DC;
						case 42:
							goto IL_0374;
						case 43:
						{
							int num7;
							int num12;
							if (num12 <= num7)
							{
								num5 = 23;
								continue;
							}
							SubbandAn subbandAn = subbandAn.subb_LL;
							num12--;
							num5 = 16;
							continue;
						}
						}
						break;
						IL_01EC:
						num9++;
						num5 = 41;
						continue;
						IL_0203:
						num5 = 34;
						continue;
						IL_02DC:
						num5 = 40;
						continue;
						IL_0374:
						num5 = 11;
						continue;
						IL_03DC:
						num5 = 20;
						continue;
						IL_0434:
						num8++;
						num5 = 28;
						continue;
						IL_044B:
						num10++;
						num5 = 12;
						continue;
						IL_04CD:
						num5 = 29;
						continue;
						IL_04F3:
						num5 = 25;
						continue;
						IL_051E:
						num5 = 32;
						continue;
						IL_05D6:
						num5 = 43;
					}
				}
				return;
			}
		}

		// Token: 0x06006606 RID: 26118 RVA: 0x0051B524 File Offset: 0x0051A524
		public virtual void writePosCompResLy(int t, int rs, int re, int cs, int ce, int[][] lys, int lye)
		{
			int num = 1;
			switch (0)
			{
			default:
			{
				int num22;
				int num23;
				for (;;)
				{
					int numComps = this.src.NumComps;
					BitOutputBuffer bitOutputBuffer = null;
					byte[] array = null;
					Coord numTiles = this.src.getNumTiles(null);
					Coord tile = this.src.getTile(null);
					int imgULX = this.src.ImgULX;
					int imgULY = this.src.ImgULY;
					int num2 = imgULX + this.src.ImgWidth;
					int num3 = imgULY + this.src.ImgHeight;
					int tilePartULX = this.src.TilePartULX;
					int tilePartULY = this.src.TilePartULY;
					int nomTileWidth = this.src.NomTileWidth;
					int nomTileHeight = this.src.NomTileHeight;
					int num4 = 62;
					for (;;)
					{
						int num5;
						int num7;
						int num10;
						int num12;
						int num13;
						int num15;
						int num16;
						int num18;
						int num19;
						int num21;
						int num20;
						int num24;
						int num25;
						int num26;
						int[][] array2;
						int num27;
						int num29;
						int num30;
						int num31;
						int num32;
						int num33;
						int num34;
						switch (num4)
						{
						case 0:
							num4 = 47;
							continue;
						case 1:
							goto IL_0435;
						case 2:
						{
							int num6;
							if (num5 > num6)
							{
								num4 = 49;
								continue;
							}
							num7 = 0;
							num4 = 27;
							continue;
						}
						case 3:
						{
							int num8;
							num8++;
							num4 = 90;
							continue;
						}
						case 4:
						{
							int num8;
							if (num8 >= ce)
							{
								num4 = 92;
								continue;
							}
							int num9 = this.src.getAnSubbandTree(t, num8).resLvl;
							num10 = rs;
							num4 = 97;
							continue;
						}
						case 5:
							goto IL_08CC;
						case 6:
						{
							int num11 = num12 + num7 * num13;
							num4 = 103;
							continue;
						}
						case 7:
							num4 = 25;
							continue;
						case 8:
						{
							int num14;
							if (num14 <= num10)
							{
								num4 = 110;
								continue;
							}
							SubbandAn subbandAn = subbandAn.subb_LL;
							num14--;
							num4 = 5;
							continue;
						}
						case 9:
							if (num15 < lys[num16].Length)
							{
								num4 = 96;
								continue;
							}
							goto IL_059A;
						case 10:
						{
							int num17 = num18 + num5 * num19;
							num4 = 105;
							continue;
						}
						case 11:
							goto IL_0435;
						case 12:
							if (this.ᜋ.PacketWritable)
							{
								num4 = 73;
								continue;
							}
							goto IL_0388;
						case 13:
							num4 = 9;
							continue;
						case 14:
							goto IL_0ACE;
						case 15:
						{
							PrecInfo precInfo;
							num12 = precInfo.rgulx;
							num4 = 81;
							continue;
						}
						case 16:
							num20 = num21;
							num4 = 115;
							continue;
						case 17:
							return;
						case 18:
							goto IL_059A;
						case 19:
							num22++;
							num4 = 67;
							continue;
						case 20:
							num4 = 75;
							continue;
						case 21:
							if (num23 >= re)
							{
								num4 = 19;
								continue;
							}
							num4 = 30;
							continue;
						case 22:
							goto IL_0E8D;
						case 23:
						{
							PrecInfo precInfo;
							if (precInfo.rgulx != num24)
							{
								num4 = 7;
								continue;
							}
							goto IL_07FD;
						}
						case 24:
						{
							PrecInfo precInfo;
							num25 = precInfo.rguly;
							num4 = 35;
							continue;
						}
						case 25:
						{
							PrecInfo precInfo;
							if (precInfo.rgulx < num12)
							{
								num4 = 15;
								continue;
							}
							goto IL_063A;
						}
						case 26:
							if (tile.y == numTiles.y - 1)
							{
								num4 = 20;
								continue;
							}
							num4 = 104;
							continue;
						case 27:
							goto IL_0342;
						case 28:
							num26 = tilePartULX + (tile.x + 1) * nomTileWidth;
							goto IL_0A35;
						case 29:
							goto IL_0A69;
						case 30:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_063A;
							default:
							{
								if (false)
								{
								}
								int num9;
								if (num23 <= num9)
								{
									num4 = 100;
									continue;
								}
								goto IL_0B7F;
							}
							}
							break;
						case 31:
							num26 = num2;
							goto IL_0A35;
						case 32:
							num21 = lys[num16][num15];
							num4 = 18;
							continue;
						case 33:
							goto IL_0523;
						case 34:
							num4 = 56;
							continue;
						case 35:
							goto IL_0EE6;
						case 36:
							num4 = 108;
							continue;
						case 37:
							goto IL_02BC;
						case 38:
							goto IL_0DD1;
						case 39:
							if (num20 >= lye)
							{
								num4 = 58;
								continue;
							}
							num4 = 93;
							continue;
						case 40:
							if (lys[num16][num15] < num21)
							{
								num4 = 32;
								continue;
							}
							goto IL_059A;
						case 41:
							if (array2[num22][num23] < this.ᜇ[t][num22][num23].x * this.ᜇ[t][num22][num23].y - 1)
							{
								num4 = 72;
								continue;
							}
							goto IL_0B7F;
						case 42:
							goto IL_0D6C;
						case 43:
						{
							if (num27 == 0)
							{
								num4 = 51;
								continue;
							}
							int num6 = (num25 - num18) / num19 + 1;
							int num28 = (num29 - num12) / num13 + 1;
							int num17 = num30;
							int num11 = num24;
							num5 = 0;
							num4 = 113;
							continue;
						}
						case 44:
						{
							PrecInfo precInfo;
							num13 = precInfo.rgw;
							num19 = precInfo.rgh;
							num4 = 45;
							continue;
						}
						case 45:
							goto IL_0548;
						case 46:
							goto IL_08CC;
						case 47:
							num31 = tilePartULY + tile.y * nomTileHeight;
							goto IL_0EB2;
						case 48:
						{
							if (num16 >= ce)
							{
								num4 = 80;
								continue;
							}
							int num9 = this.src.getAnSubbandTree(t, num16).resLvl;
							array2[num16] = new int[num9 + 1];
							num15 = rs;
							num4 = 11;
							continue;
						}
						case 49:
							num22 = cs;
							num4 = 69;
							continue;
						case 50:
						{
							if (num22 >= ce)
							{
								num4 = 17;
								continue;
							}
							int num9 = this.src.getAnSubbandTree(t, num22).resLvl;
							num23 = rs;
							num4 = 114;
							continue;
						}
						case 51:
							goto IL_0BCA;
						case 52:
						{
							PrecInfo precInfo;
							if (precInfo.rguly > num25)
							{
								num4 = 24;
								continue;
							}
							goto IL_0EE6;
						}
						case 53:
						{
							int num8;
							if (num20 >= lys[num8][num10])
							{
								num4 = 55;
								continue;
							}
							goto IL_0388;
						}
						case 54:
							num31 = imgULY;
							goto IL_0EB2;
						case 55:
						{
							bool flag = ((string)this.encSpec.sops.getTileDef(t)).Equals(PdfNamedAction.b("ၾ\uef80", num));
							bool flag2 = ((string)this.encSpec.ephs.getTileDef(t)).Equals(PdfNamedAction.b("ၾ\uef80", num));
							int num8;
							SubbandAn subbandAn = this.src.getAnSubbandTree(t, num8);
							int num9;
							int num14 = num9;
							num4 = 46;
							continue;
						}
						case 56:
						{
							int num17;
							PrecInfo precInfo;
							if (precInfo.rguly == num17)
							{
								num4 = 16;
								continue;
							}
							goto IL_0DD1;
						}
						case 57:
							num4 = 59;
							continue;
						case 58:
						{
							int num8;
							array2[num8][num10]++;
							num4 = 38;
							continue;
						}
						case 59:
						{
							PrecInfo precInfo;
							if (precInfo.rguly < num18)
							{
								num4 = 109;
								continue;
							}
							goto IL_0D6C;
						}
						case 60:
							goto IL_075E;
						case 61:
						{
							int num8;
							PrecInfo precInfo = this.ᜋ.getPrecInfo(t, num8, num10, array2[num8][num10]);
							num4 = 70;
							continue;
						}
						case 62:
							if (tile.x != 0)
							{
								num4 = 91;
								continue;
							}
							num4 = 111;
							continue;
						case 63:
						{
							int num9;
							if (num10 <= num9)
							{
								num4 = 36;
								continue;
							}
							goto IL_0DD1;
						}
						case 64:
							goto IL_0523;
						case 65:
							goto IL_05D6;
						case 66:
							num4 = 31;
							continue;
						case 67:
							goto IL_0F0A;
						case 68:
						{
							int num28;
							if (num7 > num28)
							{
								num4 = 71;
								continue;
							}
							int num8 = cs;
							num4 = 29;
							continue;
						}
						case 69:
							goto IL_0F0A;
						case 70:
						{
							int num11;
							PrecInfo precInfo;
							if (precInfo.rgulx == num11)
							{
								num4 = 34;
								continue;
							}
							goto IL_0DD1;
						}
						case 71:
							num4 = 84;
							continue;
						case 72:
							goto IL_07F8;
						case 73:
						{
							bool flag;
							bool flag2;
							this.ᜁ.writePacketHead(bitOutputBuffer.Buffer, bitOutputBuffer.Length, false, flag, flag2);
							this.ᜁ.writePacketBody(this.ᜋ.LastBodyBuf, this.ᜋ.LastBodyLen, false, this.ᜋ.ROIinPkt, this.ᜋ.ROILen);
							num4 = 99;
							continue;
						}
						case 74:
							goto IL_0E0F;
						case 75:
							num32 = num3;
							goto IL_0828;
						case 76:
							goto IL_0548;
						case 77:
						{
							int num9;
							if (num15 <= num9)
							{
								num4 = 13;
								continue;
							}
							goto IL_0E0F;
						}
						case 78:
						{
							PrecInfo precInfo;
							if (precInfo.rguly != num30)
							{
								num4 = 57;
								continue;
							}
							goto IL_0EE6;
						}
						case 79:
							num16++;
							num4 = 14;
							continue;
						case 80:
							num4 = 43;
							continue;
						case 81:
							goto IL_063A;
						case 82:
							if (num15 >= re)
							{
								num4 = 79;
								continue;
							}
							num4 = 77;
							continue;
						case 83:
							goto IL_0407;
						case 84:
						{
							int num6;
							if (num5 != num6)
							{
								num4 = 10;
								continue;
							}
							int num17 = num30;
							num4 = 83;
							continue;
						}
						case 85:
						{
							if (num27 == 0)
							{
								num4 = 44;
								continue;
							}
							PrecInfo precInfo;
							num13 = MathUtil.gcd(num13, precInfo.rgw);
							num19 = MathUtil.gcd(num19, precInfo.rgh);
							num4 = 76;
							continue;
						}
						case 86:
							num4 = 53;
							continue;
						case 87:
							goto IL_0342;
						case 88:
							if (num10 >= re)
							{
								num4 = 3;
								continue;
							}
							num4 = 63;
							continue;
						case 89:
						{
							if (num33 < 0)
							{
								num4 = 74;
								continue;
							}
							PrecInfo precInfo = this.ᜋ.getPrecInfo(t, num16, num15, num33);
							num4 = 23;
							continue;
						}
						case 90:
							goto IL_0A69;
						case 91:
							num4 = 107;
							continue;
						case 92:
							num4 = 106;
							continue;
						case 93:
						{
							int num8;
							if (num10 < lys[num8].Length)
							{
								num4 = 86;
								continue;
							}
							goto IL_0388;
						}
						case 94:
							goto IL_0927;
						case 95:
							goto IL_07FD;
						case 96:
							num4 = 40;
							continue;
						case 97:
							goto IL_0927;
						case 98:
							if (tile.y != 0)
							{
								num4 = 0;
								continue;
							}
							num4 = 54;
							continue;
						case 99:
							goto IL_0388;
						case 100:
							num4 = 41;
							continue;
						case 101:
							goto IL_0ACE;
						case 102:
						{
							PrecInfo precInfo;
							num29 = precInfo.rgulx;
							num4 = 95;
							continue;
						}
						case 103:
							goto IL_05D6;
						case 104:
							num32 = tilePartULY + (tile.y + 1) * nomTileHeight;
							goto IL_0828;
						case 105:
							goto IL_0407;
						case 106:
						{
							int num28;
							if (num7 != num28)
							{
								num4 = 6;
								continue;
							}
							int num11 = num24;
							num4 = 65;
							continue;
						}
						case 107:
							num34 = tilePartULX + tile.x * nomTileWidth;
							goto IL_068A;
						case 108:
						{
							int num8;
							if (array2[num8][num10] < this.ᜇ[t][num8][num10].x * this.ᜇ[t][num8][num10].y)
							{
								num4 = 61;
								continue;
							}
							goto IL_0DD1;
						}
						case 109:
						{
							PrecInfo precInfo;
							num18 = precInfo.rguly;
							num4 = 42;
							continue;
						}
						case 110:
						{
							float num35 = this.ᜈ[num20].ᜃ;
							int num8;
							SubbandAn subbandAn;
							this.ᜀ(num20, num8, num10, t, subbandAn, num35, array2[num8][num10]);
							bitOutputBuffer = this.ᜋ.encodePacket(num20 + 1, num8, num10, t, this.ᜅ[t][num8][num10], this.ᜆ[t][num20][num8][num10], bitOutputBuffer, array, array2[num8][num10]);
							num4 = 12;
							continue;
						}
						case 111:
							num34 = imgULX;
							goto IL_068A;
						case 112:
							if (tile.x == numTiles.x - 1)
							{
								num4 = 66;
								continue;
							}
							num4 = 28;
							continue;
						case 113:
							goto IL_075E;
						case 114:
							goto IL_0E8D;
						case 115:
							goto IL_02BC;
						case 116:
						{
							PrecInfo precInfo;
							if (precInfo.rgulx > num29)
							{
								num4 = 102;
								continue;
							}
							goto IL_07FD;
						}
						}
						break;
						IL_02BC:
						num4 = 39;
						continue;
						IL_0342:
						num4 = 68;
						continue;
						IL_0388:
						num20++;
						num4 = 37;
						continue;
						IL_0407:
						num5++;
						num4 = 60;
						continue;
						IL_0435:
						num4 = 82;
						continue;
						IL_0523:
						num4 = 89;
						continue;
						IL_0548:
						num27++;
						num33--;
						num4 = 64;
						continue;
						IL_059A:
						num33 = this.ᜇ[t][num16][num15].y * this.ᜇ[t][num16][num15].x - 1;
						num4 = 33;
						continue;
						IL_05D6:
						if (true)
						{
						}
						num7++;
						num4 = 87;
						continue;
						IL_063A:
						num4 = 116;
						continue;
						IL_068A:
						num24 = num34;
						num4 = 98;
						continue;
						IL_075E:
						num4 = 2;
						continue;
						IL_07FD:
						num4 = 78;
						continue;
						IL_0828:
						int num36 = num32;
						num13 = 0;
						num19 = 0;
						num27 = 0;
						array2 = new int[ce][];
						num21 = 100000;
						int num37;
						num12 = num37;
						num18 = num36;
						num29 = num24;
						num25 = num30;
						num16 = cs;
						num4 = 101;
						continue;
						IL_08CC:
						num4 = 8;
						continue;
						IL_0927:
						num4 = 88;
						continue;
						IL_0A35:
						num37 = num26;
						num4 = 26;
						continue;
						IL_0A69:
						num4 = 4;
						continue;
						IL_0ACE:
						num4 = 48;
						continue;
						IL_0B7F:
						num23++;
						num4 = 22;
						continue;
						IL_0D6C:
						num4 = 52;
						continue;
						IL_0DD1:
						num10++;
						num4 = 94;
						continue;
						IL_0E0F:
						num15++;
						num4 = 1;
						continue;
						IL_0E8D:
						num4 = 21;
						continue;
						IL_0EB2:
						num30 = num31;
						num4 = 112;
						continue;
						IL_0EE6:
						num4 = 85;
						continue;
						IL_0F0A:
						num4 = 50;
					}
				}
				IL_07F8:
				throw new ApplicationException(string.Concat(new object[]
				{
					PdfNamedAction.b("㕾쮀놂떄랆릈ꮊ\uef8c搜\uf690ꦒ떔\ud896\uf798ﺚ붜\uef9e펠욢욤캦잨좪\ud9ac辮킰잲閴\udbb6\udcb8\udaba캼쮾\ue1c0ꯂ꓄듆\ue9c8ꗊꋌ믎\uf1d0뇒냔닖럘ﯚꫜ귞裠韢釤苦蟨쯪诬胮菰폲蟴鋶諸铺釼諾甀樂樄椆⤈朊栌礎琐缒㔔", num),
					num23,
					PdfNamedAction.b("彾\uee80\ue582ꖄ\ue486\ue688\ue68aﶌ\ue08eﾐ\uf692ﮔ\ue396릘", num),
					num22,
					PdfNamedAction.b("彾\ue880\ued82ꖄ\uf386\ue088\ue78a\ue88c꾎", num),
					t,
					PdfNamedAction.b("兾", num)
				}));
				IL_0BCA:
				throw new ApplicationException(PdfNamedAction.b("㙾\uec80\ue282\ue284\ue286ꦈ\ue88a\uec8c\ue18eﾐﲒ\ue194랖\uf198漢\ueb9c爵膠춢쪤螦\ud9a8\ud9aa좬첮\ud8b0\uddb2횴쎶", num));
			}
			}
		}

		// Token: 0x06006607 RID: 26119 RVA: 0x0051C4DC File Offset: 0x0051B4DC
		public virtual void writeCompPosResLy(int t, int rs, int re, int cs, int ce, int[][] lys, int lye)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				int num16;
				int num33;
				for (;;)
				{
					int numComps = this.src.NumComps;
					BitOutputBuffer bitOutputBuffer = null;
					byte[] array = null;
					Coord numTiles = this.src.getNumTiles(null);
					Coord tile = this.src.getTile(null);
					int imgULX = this.src.ImgULX;
					int imgULY = this.src.ImgULY;
					int num2 = imgULX + this.src.ImgWidth;
					int num3 = imgULY + this.src.ImgHeight;
					int tilePartULX = this.src.TilePartULX;
					int tilePartULY = this.src.TilePartULY;
					int nomTileWidth = this.src.NomTileWidth;
					int nomTileHeight = this.src.NomTileHeight;
					int num4 = 37;
					for (;;)
					{
						int num5;
						int[][] array2;
						int num8;
						int num9;
						int num10;
						int num11;
						int num13;
						int num15;
						int num17;
						int num18;
						int num20;
						int num22;
						int num23;
						int num24;
						int num21;
						int num25;
						int num26;
						int num27;
						int num28;
						int num29;
						int num31;
						int num32;
						int num34;
						switch (num4)
						{
						case 0:
							if (num5 >= re)
							{
								num4 = 76;
								continue;
							}
							num4 = 54;
							continue;
						case 1:
							goto IL_0E8A;
						case 2:
							goto IL_0625;
						case 3:
						{
							int num6;
							PrecInfo precInfo = this.ᜋ.getPrecInfo(t, num6, num5, array2[num6][num5]);
							num4 = 10;
							continue;
						}
						case 4:
						{
							bool flag;
							bool flag2;
							this.ᜁ.writePacketHead(bitOutputBuffer.Buffer, bitOutputBuffer.Length, false, flag, flag2);
							this.ᜁ.writePacketBody(this.ᜋ.LastBodyBuf, this.ᜋ.LastBodyLen, false, this.ᜋ.ROIinPkt, this.ᜋ.ROILen);
							num4 = 49;
							continue;
						}
						case 5:
						{
							int num7 = num8 + num9 * num10;
							num4 = 9;
							continue;
						}
						case 6:
						{
							if (num11 >= ce)
							{
								num4 = 39;
								continue;
							}
							int num12 = this.src.getAnSubbandTree(t, num11).resLvl;
							num13 = rs;
							num4 = 29;
							continue;
						}
						case 7:
							goto IL_04F0;
						case 8:
							num4 = 34;
							continue;
						case 9:
							goto IL_08DD;
						case 10:
						{
							PrecInfo precInfo;
							int num14;
							if (precInfo.rgulx == num14)
							{
								num4 = 79;
								continue;
							}
							goto IL_0DCE;
						}
						case 11:
							goto IL_0F07;
						case 12:
							num15 = tilePartULX + tile.x * nomTileWidth;
							goto IL_0661;
						case 13:
							if (num16 >= re)
							{
								num4 = 87;
								continue;
							}
							num4 = 17;
							continue;
						case 14:
						{
							int num12;
							if (num13 <= num12)
							{
								num4 = 30;
								continue;
							}
							goto IL_0E0C;
						}
						case 15:
							goto IL_0BBD;
						case 16:
						{
							int num6;
							if (num17 >= lys[num6][num5])
							{
								num4 = 93;
								continue;
							}
							goto IL_037D;
						}
						case 17:
						{
							int num12;
							if (num16 <= num12)
							{
								num4 = 23;
								continue;
							}
							goto IL_0B73;
						}
						case 18:
						{
							if (num18 == 0)
							{
								num4 = 15;
								continue;
							}
							int num19 = (num20 - num8) / num10 + 1;
							num21 = (num22 - num23) / num24 + 1;
							int num6 = cs;
							num4 = 65;
							continue;
						}
						case 19:
							return;
						case 20:
						{
							PrecInfo precInfo;
							num8 = precInfo.rguly;
							num4 = 21;
							continue;
						}
						case 21:
							goto IL_0D58;
						case 22:
						{
							int num6;
							if (num5 < lys[num6].Length)
							{
								num4 = 41;
								continue;
							}
							goto IL_037D;
						}
						case 23:
							num4 = 82;
							continue;
						case 24:
						{
							PrecInfo precInfo;
							int num7;
							if (precInfo.rguly == num7)
							{
								num4 = 25;
								continue;
							}
							goto IL_0DCE;
						}
						case 25:
							num17 = num25;
							num4 = 38;
							continue;
						case 26:
							goto IL_0E8A;
						case 27:
							num4 = 85;
							continue;
						case 28:
							if (this.ᜋ.PacketWritable)
							{
								num4 = 4;
								continue;
							}
							goto IL_037D;
						case 29:
							goto IL_042A;
						case 30:
						{
							int num12;
							array2[num11] = new int[num12 + 1];
							num4 = 115;
							continue;
						}
						case 31:
						{
							int num14 = num23 + num26 * num24;
							num4 = 7;
							continue;
						}
						case 32:
							if (num17 >= lye)
							{
								num4 = 80;
								continue;
							}
							num4 = 22;
							continue;
						case 33:
							num4 = 12;
							continue;
						case 34:
							num27 = num3;
							goto IL_07FD;
						case 35:
						{
							PrecInfo precInfo;
							if (precInfo.rguly != num28)
							{
								num4 = 109;
								continue;
							}
							goto IL_0EE3;
						}
						case 36:
							goto IL_0DCE;
						case 37:
							if (tile.x != 0)
							{
								num4 = 33;
								continue;
							}
							num4 = 50;
							continue;
						case 38:
							goto IL_02BC;
						case 39:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0DB4;
							default:
								if (false)
								{
								}
								num4 = 18;
								continue;
							}
							break;
						case 40:
						{
							PrecInfo precInfo;
							num23 = precInfo.rgulx;
							num4 = 2;
							continue;
						}
						case 41:
							num4 = 16;
							continue;
						case 42:
							num29 = tilePartULY + tile.y * nomTileHeight;
							goto IL_0EAF;
						case 43:
							goto IL_07D2;
						case 44:
						{
							int num6;
							num6++;
							num4 = 71;
							continue;
						}
						case 45:
						{
							PrecInfo precInfo;
							if (precInfo.rguly < num8)
							{
								num4 = 20;
								continue;
							}
							goto IL_0D58;
						}
						case 46:
							goto IL_0DA8;
						case 47:
							if (tile.y == numTiles.y - 1)
							{
								num4 = 8;
								continue;
							}
							num4 = 57;
							continue;
						case 48:
						{
							int num19;
							if (num9 != num19)
							{
								num4 = 5;
								continue;
							}
							int num7 = num28;
							num4 = 78;
							continue;
						}
						case 49:
							goto IL_037D;
						case 50:
							num15 = imgULX;
							goto IL_0661;
						case 51:
							goto IL_042A;
						case 52:
						{
							int num6;
							if (array2[num6][num5] < this.ᜇ[t][num6][num5].x * this.ᜇ[t][num6][num5].y)
							{
								num4 = 3;
								continue;
							}
							goto IL_0DCE;
						}
						case 53:
							goto IL_07CD;
						case 54:
						{
							int num12;
							if (num5 <= num12)
							{
								num4 = 91;
								continue;
							}
							goto IL_0DCE;
						}
						case 55:
							goto IL_02BC;
						case 56:
							num4 = 72;
							continue;
						case 57:
							num27 = tilePartULY + (tile.y + 1) * nomTileHeight;
							goto IL_07FD;
						case 58:
							goto IL_0A8A;
						case 59:
							num4 = 97;
							continue;
						case 60:
						{
							float num30 = this.ᜈ[num17].ᜃ;
							int num6;
							SubbandAn subbandAn;
							this.ᜀ(num17, num6, num5, t, subbandAn, num30, array2[num6][num5]);
							bitOutputBuffer = this.ᜋ.encodePacket(num17 + 1, num6, num5, t, this.ᜅ[t][num6][num5], this.ᜆ[t][num17][num6][num5], bitOutputBuffer, array, array2[num6][num5]);
							num4 = 28;
							continue;
						}
						case 61:
						{
							if (num31 < 0)
							{
								num4 = 116;
								continue;
							}
							PrecInfo precInfo = this.ᜋ.getPrecInfo(t, num11, num13, num31);
							num4 = 63;
							continue;
						}
						case 62:
							goto IL_0DA8;
						case 63:
						{
							PrecInfo precInfo;
							if (precInfo.rgulx != num32)
							{
								num4 = 59;
								continue;
							}
							goto IL_07D2;
						}
						case 64:
							if (tile.y != 0)
							{
								num4 = 102;
								continue;
							}
							num4 = 111;
							continue;
						case 65:
							goto IL_0733;
						case 66:
							goto IL_04F0;
						case 67:
							goto IL_057E;
						case 68:
						{
							int num6;
							if (num6 >= ce)
							{
								num4 = 100;
								continue;
							}
							int num7 = num28;
							int num14 = num32;
							int num12 = this.src.getAnSubbandTree(t, num6).resLvl;
							num9 = 0;
							num4 = 108;
							continue;
						}
						case 69:
							goto IL_0DB4;
						case 70:
						{
							PrecInfo precInfo;
							num20 = precInfo.rguly;
							num4 = 83;
							continue;
						}
						case 71:
							goto IL_0733;
						case 72:
							if (lys[num11][num13] < num25)
							{
								num4 = 86;
								continue;
							}
							goto IL_057E;
						case 73:
							goto IL_052C;
						case 74:
							goto IL_089D;
						case 75:
							num11++;
							num4 = 58;
							continue;
						case 76:
							num4 = 77;
							continue;
						case 77:
						{
							if (num26 != num21)
							{
								num4 = 31;
								continue;
							}
							int num14 = num32;
							num4 = 66;
							continue;
						}
						case 78:
							goto IL_08DD;
						case 79:
							num4 = 24;
							continue;
						case 80:
						{
							int num6;
							array2[num6][num5]++;
							num4 = 36;
							continue;
						}
						case 81:
						{
							PrecInfo precInfo;
							num24 = precInfo.rgw;
							num10 = precInfo.rgh;
							num4 = 96;
							continue;
						}
						case 82:
							if (array2[num33][num16] < this.ᜇ[t][num33][num16].x * this.ᜇ[t][num33][num16].y - 1)
							{
								num4 = 53;
								continue;
							}
							goto IL_0B73;
						case 83:
							goto IL_0EE3;
						case 84:
						{
							if (num33 >= ce)
							{
								num4 = 19;
								continue;
							}
							int num12 = this.src.getAnSubbandTree(t, num33).resLvl;
							num16 = rs;
							num4 = 1;
							continue;
						}
						case 85:
							num34 = num2;
							goto IL_09FC;
						case 86:
							num25 = lys[num11][num13];
							num4 = 67;
							continue;
						case 87:
							num33++;
							num4 = 101;
							continue;
						case 88:
							num34 = tilePartULX + (tile.x + 1) * nomTileWidth;
							goto IL_09FC;
						case 89:
						{
							if (num18 == 0)
							{
								num4 = 81;
								continue;
							}
							PrecInfo precInfo;
							num24 = MathUtil.gcd(num24, precInfo.rgw);
							num10 = MathUtil.gcd(num10, precInfo.rgh);
							num4 = 73;
							continue;
						}
						case 90:
							goto IL_08F1;
						case 91:
							num4 = 52;
							continue;
						case 92:
						{
							int num19;
							if (num9 > num19)
							{
								num4 = 44;
								continue;
							}
							num26 = 0;
							num4 = 46;
							continue;
						}
						case 93:
						{
							if (true)
							{
							}
							bool flag = ((string)this.encSpec.sops.getTileDef(t)).Equals(PdfNamedAction.b("\uea84\ue986", num));
							bool flag2 = ((string)this.encSpec.ephs.getTileDef(t)).Equals(PdfNamedAction.b("\uea84\ue986", num));
							int num6;
							SubbandAn subbandAn = this.src.getAnSubbandTree(t, num6);
							int num12;
							int num35 = num12;
							num4 = 98;
							continue;
						}
						case 94:
							goto IL_0507;
						case 95:
							if (num13 >= re)
							{
								num4 = 75;
								continue;
							}
							num4 = 14;
							continue;
						case 96:
							goto IL_052C;
						case 97:
						{
							PrecInfo precInfo;
							if (precInfo.rgulx < num23)
							{
								num4 = 40;
								continue;
							}
							goto IL_0625;
						}
						case 98:
							goto IL_089D;
						case 99:
							num4 = 48;
							continue;
						case 100:
							num33 = cs;
							num4 = 11;
							continue;
						case 101:
							goto IL_0F07;
						case 102:
							num4 = 42;
							continue;
						case 103:
							goto IL_0916;
						case 104:
						{
							int num35;
							if (num35 <= num5)
							{
								num4 = 60;
								continue;
							}
							SubbandAn subbandAn = subbandAn.subb_LL;
							num35--;
							num4 = 74;
							continue;
						}
						case 105:
							goto IL_0507;
						case 106:
							if (tile.x == numTiles.x - 1)
							{
								num4 = 27;
								continue;
							}
							num4 = 88;
							continue;
						case 107:
						{
							PrecInfo precInfo;
							if (precInfo.rgulx > num22)
							{
								num4 = 114;
								continue;
							}
							goto IL_07D2;
						}
						case 108:
							goto IL_0916;
						case 109:
							num4 = 45;
							continue;
						case 110:
						{
							PrecInfo precInfo;
							if (precInfo.rguly > num20)
							{
								num4 = 70;
								continue;
							}
							goto IL_0EE3;
						}
						case 111:
							num29 = imgULY;
							goto IL_0EAF;
						case 112:
							goto IL_0A8A;
						case 113:
							goto IL_08F1;
						case 114:
						{
							PrecInfo precInfo;
							num22 = precInfo.rgulx;
							num4 = 43;
							continue;
						}
						case 115:
							if (num13 < lys[num11].Length)
							{
								num4 = 56;
								continue;
							}
							goto IL_057E;
						case 116:
							goto IL_0E0C;
						}
						break;
						IL_02BC:
						num4 = 32;
						continue;
						IL_037D:
						num17++;
						num4 = 55;
						continue;
						IL_042A:
						num4 = 95;
						continue;
						IL_04F0:
						num26++;
						num4 = 62;
						continue;
						IL_0507:
						num4 = 61;
						continue;
						IL_052C:
						num18++;
						num31--;
						num4 = 105;
						continue;
						IL_057E:
						num31 = this.ᜇ[t][num11][num13].y * this.ᜇ[t][num11][num13].x - 1;
						num4 = 94;
						continue;
						IL_0625:
						num4 = 107;
						continue;
						IL_0DB4:
						if (num26 > num21)
						{
							num4 = 99;
							continue;
						}
						num5 = rs;
						num4 = 90;
						continue;
						IL_0661:
						num32 = num15;
						num4 = 64;
						continue;
						IL_0733:
						num4 = 68;
						continue;
						IL_07D2:
						num4 = 35;
						continue;
						IL_07FD:
						int num36 = num27;
						num24 = 0;
						num10 = 0;
						num18 = 0;
						array2 = new int[ce][];
						num25 = 100000;
						int num37;
						num23 = num37;
						num8 = num36;
						num22 = num32;
						num20 = num28;
						num11 = cs;
						num4 = 112;
						continue;
						IL_089D:
						num4 = 104;
						continue;
						IL_08DD:
						num9++;
						num4 = 103;
						continue;
						IL_08F1:
						num4 = 0;
						continue;
						IL_0916:
						num4 = 92;
						continue;
						IL_09FC:
						num37 = num34;
						num4 = 47;
						continue;
						IL_0A8A:
						num4 = 6;
						continue;
						IL_0B73:
						num16++;
						num4 = 26;
						continue;
						IL_0D58:
						num4 = 110;
						continue;
						IL_0DA8:
						num4 = 69;
						continue;
						IL_0DCE:
						num5++;
						num4 = 113;
						continue;
						IL_0E0C:
						num13++;
						num4 = 51;
						continue;
						IL_0E8A:
						num4 = 13;
						continue;
						IL_0EAF:
						num28 = num29;
						num4 = 106;
						continue;
						IL_0EE3:
						num4 = 89;
						continue;
						IL_0F07:
						num4 = 84;
					}
				}
				IL_07CD:
				throw new ApplicationException(string.Concat(new object[]
				{
					PdfNamedAction.b("쾄춆뮈뮊붌뾎놐\uf192\ue094\uf096ꎘ뮚튜\uf19e쒠莢햤햦첨좪쒬솮튰잲閴횶춸鮺톼\udabeꃀ냂뇄\ue7c6ꇈ\uaaca뻌\uefce뿐볒ꇔ\uf7d6믘뻚룜뇞쇠铢韤軦鷨鿪裬臮퇰闲髴藶\ud9f8觺飼賾渀漂瀄猆怈搊挌⼎紐瘒挔爖甘㬚", num),
					num16,
					PdfNamedAction.b("ꖄ\ue886\uef88ꮊ\uee8c\ue08eﲐ\ue392杖練ﲘ\uf59a\ue99c뾞", num),
					num33,
					PdfNamedAction.b("ꖄ\uee86\ue788ꮊ歷\ue68e\ufd90\uf692떔", num),
					t,
					PdfNamedAction.b("ꮄ", num)
				}));
				IL_0BBD:
				throw new ApplicationException(PdfNamedAction.b("첄\uea86\ue888\uec8a\ue88c꾎\uf290\uf292ﮔ練\uf698\uef9a붜\uf79e삠햢삤螦잨쒪趬\udfae쎰횲횴\udeb6ힸ\ud8ba즼", num));
			}
			}
		}

		// Token: 0x06006608 RID: 26120 RVA: 0x0051D490 File Offset: 0x0051C490
		public virtual void writeResPosCompLy(int t, int rs, int re, int cs, int ce, int[][] lys, int lye)
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				int num15;
				int num20;
				for (;;)
				{
					int numComps = this.src.NumComps;
					BitOutputBuffer bitOutputBuffer = null;
					byte[] array = null;
					Coord numTiles = this.src.getNumTiles(null);
					Coord tile = this.src.getTile(null);
					int imgULX = this.src.ImgULX;
					int imgULY = this.src.ImgULY;
					int num2 = imgULX + this.src.ImgWidth;
					int num3 = imgULY + this.src.ImgHeight;
					int tilePartULX = this.src.TilePartULX;
					int tilePartULY = this.src.TilePartULY;
					int nomTileWidth = this.src.NomTileWidth;
					int nomTileHeight = this.src.NomTileHeight;
					int num4 = 94;
					for (;;)
					{
						int num5;
						int num7;
						int[][] array2;
						int num8;
						int num10;
						int num14;
						int num16;
						int num18;
						int num17;
						int num21;
						int num22;
						int num23;
						int num24;
						int num26;
						int num27;
						int num28;
						int num29;
						int num30;
						int num31;
						int num32;
						int num34;
						int num35;
						switch (num4)
						{
						case 0:
							num4 = 67;
							continue;
						case 1:
							goto IL_0AB0;
						case 2:
						{
							int num6;
							if (num5 > num6)
							{
								num4 = 104;
								continue;
							}
							num7 = 0;
							num4 = 4;
							continue;
						}
						case 3:
						{
							int num9;
							if (array2[num8][num9] < this.ᜇ[t][num8][num9].x * this.ᜇ[t][num8][num9].y)
							{
								num4 = 113;
								continue;
							}
							goto IL_0DCE;
						}
						case 4:
							goto IL_0DA8;
						case 5:
							num10++;
							num4 = 38;
							continue;
						case 6:
						{
							PrecInfo precInfo;
							int num11;
							if (precInfo.rgulx == num11)
							{
								num4 = 97;
								continue;
							}
							goto IL_0DCE;
						}
						case 7:
						{
							bool flag = ((string)this.encSpec.sops.getTileDef(t)).Equals(PdfNamedAction.b("ᅽ\uee7f", num));
							bool flag2 = ((string)this.encSpec.ephs.getTileDef(t)).Equals(PdfNamedAction.b("ᅽ\uee7f", num));
							SubbandAn subbandAn = this.src.getAnSubbandTree(t, num8);
							int num13;
							int num12 = num13;
							num4 = 32;
							continue;
						}
						case 8:
							goto IL_0F07;
						case 9:
						{
							PrecInfo precInfo;
							if (precInfo.rguly != num14)
							{
								num4 = 91;
								continue;
							}
							goto IL_0EE3;
						}
						case 10:
							goto IL_04FD;
						case 11:
							num15 = cs;
							num4 = 63;
							continue;
						case 12:
							goto IL_0514;
						case 13:
							if (num16 >= re)
							{
								num4 = 5;
								continue;
							}
							num4 = 35;
							continue;
						case 14:
							if (num16 < lys[num10].Length)
							{
								num4 = 23;
								continue;
							}
							goto IL_0593;
						case 15:
							num17 = num18;
							num4 = 43;
							continue;
						case 16:
						{
							float num19 = this.ᜈ[num17].ᜃ;
							int num9;
							SubbandAn subbandAn;
							this.ᜀ(num17, num8, num9, t, subbandAn, num19, array2[num8][num9]);
							bitOutputBuffer = this.ᜋ.encodePacket(num17 + 1, num8, num9, t, this.ᜅ[t][num8][num9], this.ᜆ[t][num17][num8][num9], bitOutputBuffer, array, array2[num8][num9]);
							num4 = 29;
							continue;
						}
						case 17:
							num4 = 52;
							continue;
						case 18:
							num4 = 22;
							continue;
						case 19:
							goto IL_063A;
						case 20:
						{
							if (num15 >= ce)
							{
								num4 = 44;
								continue;
							}
							int num13 = this.src.getAnSubbandTree(t, num15).resLvl;
							num20 = rs;
							num4 = 87;
							continue;
						}
						case 21:
						{
							PrecInfo precInfo;
							if (precInfo.rguly < num21)
							{
								num4 = 78;
								continue;
							}
							goto IL_0D44;
						}
						case 22:
							num22 = num3;
							goto IL_0837;
						case 23:
							num4 = 99;
							continue;
						case 24:
						{
							PrecInfo precInfo;
							if (precInfo.rgulx != num23)
							{
								num4 = 33;
								continue;
							}
							goto IL_080C;
						}
						case 25:
						{
							int num13;
							if (num20 <= num13)
							{
								num4 = 49;
								continue;
							}
							goto IL_0B69;
						}
						case 26:
							num4 = 36;
							continue;
						case 27:
							num24 = num2;
							goto IL_0A22;
						case 28:
							goto IL_0944;
						case 29:
							if (this.ᜋ.PacketWritable)
							{
								num4 = 66;
								continue;
							}
							goto IL_037D;
						case 30:
							goto IL_0DA8;
						case 31:
							goto IL_090A;
						case 32:
							goto IL_08CA;
						case 33:
							num4 = 75;
							continue;
						case 34:
							goto IL_037D;
						case 35:
						{
							int num13;
							if (num16 <= num13)
							{
								num4 = 112;
								continue;
							}
							goto IL_0E0C;
						}
						case 36:
						{
							int num25;
							if (num7 != num25)
							{
								num4 = 58;
								continue;
							}
							int num11 = num23;
							num4 = 48;
							continue;
						}
						case 37:
							num26 = tilePartULY + tile.y * nomTileHeight;
							goto IL_0EAF;
						case 38:
							goto IL_0AB0;
						case 39:
						{
							PrecInfo precInfo;
							num27 = precInfo.rgulx;
							num4 = 81;
							continue;
						}
						case 40:
						{
							PrecInfo precInfo;
							num28 = precInfo.rgw;
							num29 = precInfo.rgh;
							num4 = 46;
							continue;
						}
						case 41:
							num18 = lys[num10][num16];
							num4 = 69;
							continue;
						case 42:
							if (true)
							{
							}
							goto IL_08CA;
						case 43:
							goto IL_02BC;
						case 44:
							return;
						case 45:
						{
							if (num30 == 0)
							{
								num4 = 98;
								continue;
							}
							int num6 = (num31 - num21) / num29 + 1;
							int num25 = (num27 - num32) / num28 + 1;
							int num9 = rs;
							num4 = 88;
							continue;
						}
						case 46:
							goto IL_0539;
						case 47:
							goto IL_0D44;
						case 48:
							goto IL_04FD;
						case 49:
							num4 = 83;
							continue;
						case 50:
						{
							if (num8 >= ce)
							{
								num4 = 26;
								continue;
							}
							int num13 = this.src.getAnSubbandTree(t, num8).resLvl;
							num4 = 111;
							continue;
						}
						case 51:
						{
							PrecInfo precInfo;
							int num33;
							if (precInfo.rguly == num33)
							{
								num4 = 15;
								continue;
							}
							goto IL_0DCE;
						}
						case 52:
						{
							int num9;
							if (num17 >= lys[num8][num9])
							{
								num4 = 7;
								continue;
							}
							goto IL_037D;
						}
						case 53:
							num4 = 3;
							continue;
						case 54:
							goto IL_0EE3;
						case 55:
						{
							if (num30 == 0)
							{
								num4 = 40;
								continue;
							}
							PrecInfo precInfo;
							num28 = MathUtil.gcd(num28, precInfo.rgw);
							num29 = MathUtil.gcd(num29, precInfo.rgh);
							num4 = 115;
							continue;
						}
						case 56:
							goto IL_091E;
						case 57:
						{
							PrecInfo precInfo;
							num32 = precInfo.rgulx;
							num4 = 19;
							continue;
						}
						case 58:
						{
							int num11 = num32 + num7 * num28;
							num4 = 10;
							continue;
						}
						case 59:
							goto IL_0752;
						case 60:
							num24 = tilePartULX + (tile.x + 1) * nomTileWidth;
							goto IL_0A22;
						case 61:
							goto IL_0DCE;
						case 62:
						{
							int num9;
							if (num9 >= re)
							{
								num4 = 11;
								continue;
							}
							int num33 = num14;
							int num11 = num23;
							num5 = 0;
							num4 = 108;
							continue;
						}
						case 63:
							goto IL_0F07;
						case 64:
							num22 = tilePartULY + (tile.y + 1) * nomTileHeight;
							goto IL_0837;
						case 65:
							goto IL_042A;
						case 66:
						{
							bool flag;
							bool flag2;
							this.ᜁ.writePacketHead(bitOutputBuffer.Buffer, bitOutputBuffer.Length, false, flag, flag2);
							this.ᜁ.writePacketBody(this.ᜋ.LastBodyBuf, this.ᜋ.LastBodyLen, false, this.ᜋ.ROIinPkt, this.ᜋ.ROILen);
							num4 = 34;
							continue;
						}
						case 67:
						{
							int num6;
							if (num5 != num6)
							{
								num4 = 86;
								continue;
							}
							int num33 = num14;
							num4 = 31;
							continue;
						}
						case 68:
							if (tile.y != 0)
							{
								num4 = 70;
								continue;
							}
							num4 = 74;
							continue;
						case 69:
							goto IL_0593;
						case 70:
							num4 = 37;
							continue;
						case 71:
						{
							PrecInfo precInfo;
							if (precInfo.rgulx > num27)
							{
								num4 = 39;
								continue;
							}
							goto IL_080C;
						}
						case 72:
						{
							PrecInfo precInfo;
							num31 = precInfo.rguly;
							num4 = 54;
							continue;
						}
						case 73:
							goto IL_02BC;
						case 74:
							num26 = imgULY;
							goto IL_0EAF;
						case 75:
						{
							PrecInfo precInfo;
							if (precInfo.rgulx < num32)
							{
								num4 = 57;
								continue;
							}
							goto IL_063A;
						}
						case 76:
							num15++;
							num4 = 8;
							continue;
						case 77:
						{
							PrecInfo precInfo;
							if (precInfo.rguly > num31)
							{
								num4 = 72;
								continue;
							}
							goto IL_0EE3;
						}
						case 78:
						{
							PrecInfo precInfo;
							num21 = precInfo.rguly;
							num4 = 47;
							continue;
						}
						case 79:
							if (num17 >= lye)
							{
								num4 = 96;
								continue;
							}
							num4 = 103;
							continue;
						case 80:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0635;
							default:
								if (false)
								{
								}
								num34 = imgULX;
								goto IL_0677;
							}
							break;
						case 81:
							goto IL_0635;
						case 82:
							goto IL_0514;
						case 83:
							if (array2[num15][num20] < this.ᜇ[t][num15][num20].x * this.ᜇ[t][num15][num20].y - 1)
							{
								num4 = 106;
								continue;
							}
							goto IL_0B69;
						case 84:
						{
							if (num10 >= ce)
							{
								num4 = 116;
								continue;
							}
							int num13 = this.src.getAnSubbandTree(t, num10).resLvl;
							array2[num10] = new int[num13 + 1];
							num16 = rs;
							num4 = 105;
							continue;
						}
						case 85:
							num4 = 27;
							continue;
						case 86:
						{
							int num33 = num21 + num5 * num29;
							num4 = 95;
							continue;
						}
						case 87:
							goto IL_0E8A;
						case 88:
							goto IL_0752;
						case 89:
						{
							int num25;
							if (num7 > num25)
							{
								num4 = 0;
								continue;
							}
							num8 = cs;
							num4 = 93;
							continue;
						}
						case 90:
							num34 = tilePartULX + tile.x * nomTileWidth;
							goto IL_0677;
						case 91:
							num4 = 21;
							continue;
						case 92:
							if (tile.y == numTiles.y - 1)
							{
								num4 = 18;
								continue;
							}
							num4 = 64;
							continue;
						case 93:
							goto IL_091E;
						case 94:
							if (tile.x != 0)
							{
								num4 = 100;
								continue;
							}
							num4 = 80;
							continue;
						case 95:
							goto IL_090A;
						case 96:
						{
							int num9;
							array2[num8][num9]++;
							num4 = 61;
							continue;
						}
						case 97:
							num4 = 51;
							continue;
						case 98:
							goto IL_0BB3;
						case 99:
							if (lys[num10][num16] < num18)
							{
								num4 = 41;
								continue;
							}
							goto IL_0593;
						case 100:
							num4 = 90;
							continue;
						case 101:
						{
							if (num35 < 0)
							{
								num4 = 110;
								continue;
							}
							PrecInfo precInfo = this.ᜋ.getPrecInfo(t, num10, num16, num35);
							num4 = 24;
							continue;
						}
						case 102:
							if (num20 >= re)
							{
								num4 = 76;
								continue;
							}
							num4 = 25;
							continue;
						case 103:
						{
							int num9;
							if (num9 < lys[num8].Length)
							{
								num4 = 17;
								continue;
							}
							goto IL_037D;
						}
						case 104:
						{
							int num9;
							num9++;
							num4 = 59;
							continue;
						}
						case 105:
							goto IL_042A;
						case 106:
							goto IL_0807;
						case 107:
							goto IL_0E8A;
						case 108:
							goto IL_0944;
						case 109:
						{
							int num9;
							int num12;
							if (num12 <= num9)
							{
								num4 = 16;
								continue;
							}
							SubbandAn subbandAn = subbandAn.subb_LL;
							num12--;
							num4 = 42;
							continue;
						}
						case 110:
							goto IL_0E0C;
						case 111:
						{
							int num9;
							int num13;
							if (num9 <= num13)
							{
								num4 = 53;
								continue;
							}
							goto IL_0DCE;
						}
						case 112:
							num4 = 14;
							continue;
						case 113:
						{
							int num9;
							PrecInfo precInfo = this.ᜋ.getPrecInfo(t, num8, num9, array2[num8][num9]);
							num4 = 6;
							continue;
						}
						case 114:
							if (tile.x == numTiles.x - 1)
							{
								num4 = 85;
								continue;
							}
							num4 = 60;
							continue;
						case 115:
							goto IL_0539;
						case 116:
							num4 = 45;
							continue;
						}
						break;
						IL_02BC:
						num4 = 79;
						continue;
						IL_037D:
						num17++;
						num4 = 73;
						continue;
						IL_042A:
						num4 = 13;
						continue;
						IL_04FD:
						num7++;
						num4 = 30;
						continue;
						IL_0514:
						num4 = 101;
						continue;
						IL_0539:
						num30++;
						num35--;
						num4 = 12;
						continue;
						IL_0593:
						num35 = this.ᜇ[t][num10][num16].y * this.ᜇ[t][num10][num16].x - 1;
						num4 = 82;
						continue;
						IL_063A:
						num4 = 71;
						continue;
						IL_0677:
						num23 = num34;
						num4 = 68;
						continue;
						IL_0752:
						num4 = 62;
						continue;
						IL_080C:
						num4 = 9;
						continue;
						IL_0635:
						goto IL_080C;
						IL_0837:
						int num36 = num22;
						num28 = 0;
						num29 = 0;
						num30 = 0;
						array2 = new int[ce][];
						num18 = 100000;
						int num37;
						num32 = num37;
						num21 = num36;
						num27 = num23;
						num31 = num14;
						num10 = cs;
						num4 = 1;
						continue;
						IL_08CA:
						num4 = 109;
						continue;
						IL_090A:
						num5++;
						num4 = 28;
						continue;
						IL_091E:
						num4 = 50;
						continue;
						IL_0944:
						num4 = 2;
						continue;
						IL_0A22:
						num37 = num24;
						num4 = 92;
						continue;
						IL_0AB0:
						num4 = 84;
						continue;
						IL_0B69:
						num20++;
						num4 = 107;
						continue;
						IL_0D44:
						num4 = 77;
						continue;
						IL_0DA8:
						num4 = 89;
						continue;
						IL_0DCE:
						num8++;
						num4 = 56;
						continue;
						IL_0E0C:
						num16++;
						num4 = 65;
						continue;
						IL_0E8A:
						num4 = 102;
						continue;
						IL_0EAF:
						num14 = num26;
						num4 = 114;
						continue;
						IL_0EE3:
						num4 = 55;
						continue;
						IL_0F07:
						num4 = 20;
					}
				}
				IL_0807:
				throw new ApplicationException(string.Concat(new object[]
				{
					PdfNamedAction.b("㑽쩿낁뒃뚅뢇ꪉ\uee8bﮍ\uf78fꢑ뒓\ud995\uf697ﾙ벛\uee9d튟잡잣쾥욧즩\ud8ab躭톯욱钳\udab5\uddb7\udbb9쾻쪽\ue0bf\uaac1ꗃ뗅\ue8c7\ua4c9ꏋ뫍\uf0cf냑뇓돕뛗龎ꯛ곝觟雡郣菥蛧쫩諫臭苯틱蛳鏵请闹郻诽瓿欁欃栅⠇昉椋砍甏縑㐓", num),
					num20,
					PdfNamedAction.b("幽\uef7f\ue481ꒃ\ue585\ue787\ue789ﲋ\ue18dﺏ\uf791望\ue295뢗", num),
					num15,
					PdfNamedAction.b("幽\ue97f\uec81ꒃ\uf285\ue187\ue689\ue98b꺍", num),
					t,
					PdfNamedAction.b("偽", num)
				}));
				IL_0BB3:
				throw new ApplicationException(PdfNamedAction.b("㝽\ued7f\ue381\ue383\ue385ꢇ\ue989\ued8b\ue08dﺏ\ufd91\ue093뚕\uf097ﮙ\uea9bﮝ肟첡쮣蚥\ud8a7\ud8a9즫춭\ud9af\udcb1ힳ습", num));
			}
			}
		}

		// Token: 0x06006609 RID: 26121 RVA: 0x0051E444 File Offset: 0x0051D444
		private float ᜀ(int A_0, float A_1, int A_2, int A_3)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				float num6;
				for (;;)
				{
					this.ᜋ.save();
					int numTiles = this.src.getNumTiles();
					int numComps = this.src.NumComps;
					BitOutputBuffer bitOutputBuffer = null;
					byte[] array = null;
					int num2 = 63;
					int num3 = 31;
					for (;;)
					{
						int num4;
						float num7;
						int num9;
						int num12;
						switch (num3)
						{
						case 0:
							num2--;
							num3 = 30;
							continue;
						case 1:
							goto IL_05ED;
						case 2:
						{
							if (num4 >= numTiles)
							{
								num3 = 22;
								continue;
							}
							int num5 = 0;
							num3 = 25;
							continue;
						}
						case 3:
							if (num6 <= num7)
							{
								num3 = 12;
								continue;
							}
							goto IL_0387;
						case 4:
						{
							SubbandAn subbandAn = subbandAn.parentband;
							int num8;
							num8++;
							num3 = 18;
							continue;
						}
						case 5:
							if (this.ᜋ.PacketWritable)
							{
								num3 = 8;
								continue;
							}
							goto IL_05ED;
						case 6:
						{
							int num5;
							num5++;
							num3 = 43;
							continue;
						}
						case 7:
							num4++;
							num3 = 15;
							continue;
						case 8:
						{
							array = this.ᜋ.LastBodyBuf;
							bool flag;
							bool flag2;
							num9 += this.ᜁ.writePacketHead(bitOutputBuffer.Buffer, bitOutputBuffer.Length, true, flag, flag2);
							num9 += this.ᜁ.writePacketBody(array, this.ᜋ.LastBodyLen, true, this.ᜋ.ROIinPkt, this.ᜋ.ROILen);
							num3 = 1;
							continue;
						}
						case 9:
							if (num2 <= 0)
							{
								num3 = 42;
								continue;
							}
							num3 = 48;
							continue;
						case 10:
							goto IL_0247;
						case 11:
							if (num6 <= 1E-10f)
							{
								num3 = 29;
								continue;
							}
							num6 = A_1;
							num3 = 46;
							continue;
						case 12:
							num6 = A_1;
							num3 = 26;
							continue;
						case 13:
							return num6;
						case 14:
							num7 = 0f;
							num3 = 21;
							continue;
						case 15:
							goto IL_01C8;
						case 16:
							goto IL_067A;
						case 17:
						{
							int num5;
							if (num5 >= numComps)
							{
								num3 = 7;
								continue;
							}
							bool flag = ((string)this.encSpec.sops.getTileDef(num4)).ToUpper().Equals(PdfNamedAction.b("\uee80\ued82", num).ToUpper());
							bool flag2 = ((string)this.encSpec.ephs.getTileDef(num4)).ToUpper().Equals(PdfNamedAction.b("\uee80\ued82", num).ToUpper());
							SubbandAn subbandAn = this.src.getAnSubbandTree(num4, num5);
							int num10 = subbandAn.resLvl + 1;
							subbandAn = (SubbandAn)subbandAn.getSubbandByIdx(0, 0);
							int num8 = 0;
							num3 = 37;
							continue;
						}
						case 18:
							goto IL_0149;
						case 19:
							if (num6 >= A_1 - 1E-10f)
							{
								num3 = 38;
								continue;
							}
							goto IL_0387;
						case 20:
							if (num6 < A_1 * 0.9999f)
							{
								num3 = 41;
								continue;
							}
							goto IL_01ED;
						case 21:
							goto IL_0358;
						case 22:
							num3 = 32;
							continue;
						case 23:
							num2--;
							num7 = EBCOTRateAllocator.ᜀ(num2);
							num3 = 39;
							continue;
						case 24:
							if (num2 <= 0)
							{
								num3 = 14;
								continue;
							}
							goto IL_0358;
						case 25:
							IL_04CF:
							goto IL_049B;
						case 26:
							goto IL_0387;
						case 27:
							goto IL_01C8;
						case 28:
							num6 = A_1;
							num3 = 10;
							continue;
						case 29:
							num6 = 0f;
							num3 = 13;
							continue;
						case 30:
							goto IL_0609;
						case 31:
							goto IL_0609;
						case 32:
							if (num9 > A_2)
							{
								num3 = 44;
								continue;
							}
							A_1 = num6;
							num3 = 33;
							continue;
						case 33:
							goto IL_04F4;
						case 34:
							goto IL_04F4;
						case 35:
						{
							int num8;
							int num10;
							if (num8 >= num10)
							{
								num3 = 6;
								continue;
							}
							int num5;
							int num11 = this.ᜇ[num4][num5][num8].x * this.ᜇ[num4][num5][num8].y;
							num12 = 0;
							num3 = 16;
							continue;
						}
						case 36:
						{
							int num11;
							if (num12 >= num11)
							{
								num3 = 4;
								continue;
							}
							int num5;
							SubbandAn subbandAn;
							int num8;
							this.ᜀ(A_0, num5, num8, num4, subbandAn, num6, num12);
							bitOutputBuffer = this.ᜋ.encodePacket(A_0 + 1, num5, num8, num4, this.ᜅ[num4][num5][num8], this.ᜆ[num4][A_0][num5][num8], bitOutputBuffer, array, num12);
							num3 = 5;
							continue;
						}
						case 37:
							goto IL_0149;
						case 38:
							goto IL_01ED;
						case 39:
							goto IL_0336;
						case 40:
							if (true)
							{
							}
							goto IL_067A;
						case 41:
							num3 = 19;
							continue;
						case 42:
							goto IL_019A;
						case 43:
							goto IL_049B;
						case 44:
							num7 = num6;
							num3 = 34;
							continue;
						case 45:
							if (num7 >= A_1)
							{
								num3 = 23;
								continue;
							}
							goto IL_0336;
						case 46:
							return num6;
						case 47:
							if (num6 <= num7)
							{
								num3 = 28;
								continue;
							}
							goto IL_0247;
						case 48:
							if (this.ᜊ[num2] < A_2)
							{
								num3 = 0;
								continue;
							}
							goto IL_019A;
						}
						break;
						IL_0149:
						num3 = 35;
						continue;
						IL_019A:
						num7 = EBCOTRateAllocator.ᜀ(num2);
						num3 = 45;
						continue;
						IL_01C8:
						num3 = 2;
						continue;
						IL_01ED:
						num3 = 11;
						continue;
						IL_0247:
						this.ᜋ.restore();
						num3 = 20;
						continue;
						IL_0336:
						num3 = 24;
						continue;
						IL_0358:
						num6 = (A_1 + num7) / 2f;
						num3 = 3;
						continue;
						IL_0387:
						num9 = A_3;
						this.src.setTile(0, 0);
						num4 = 0;
						num3 = 27;
						continue;
						IL_049B:
						num3 = 17;
						continue;
						IL_04F4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_04CF;
						default:
							if (false)
							{
							}
							num6 = (A_1 + num7) / 2f;
							num3 = 47;
							continue;
						}
						IL_05ED:
						num12++;
						num3 = 40;
						continue;
						IL_0609:
						num3 = 9;
						continue;
						IL_067A:
						num3 = 36;
					}
				}
				return num6;
			}
			}
		}

		// Token: 0x0600660A RID: 26122 RVA: 0x0051EB20 File Offset: 0x0051DB20
		private float ᜀ(int A_0, spr\u22E8 A_1)
		{
			switch (0)
			{
			default:
			{
				float num9;
				for (;;)
				{
					float num = A_1.ᜃ;
					int num2 = 20;
					for (;;)
					{
						float num3;
						int num4;
						float num5;
						float num6;
						int num8;
						float num7;
						float num10;
						switch (num2)
						{
						case 0:
							goto IL_0342;
						case 1:
							if (num3 < 0f)
							{
								num2 = 27;
								continue;
							}
							goto IL_0406;
						case 2:
							num4--;
							num2 = 4;
							continue;
						case 3:
							goto IL_02A9;
						case 4:
							goto IL_00FC;
						case 5:
							num4 = 1;
							num2 = 12;
							continue;
						case 6:
							num5 = (float)Math.Log((double)(this.ᜊ[num4 - 1] + 1));
							num6 = (float)Math.Log((double)((this.ᜊ[num4 - 1] << 1) + 1));
							num7 = (float)Math.Log((double)(num8 + this.ᜊ[num4 - 1] + 1));
							num2 = 9;
							continue;
						case 7:
							goto IL_0406;
						case 8:
							goto IL_04D4;
						case 9:
							goto IL_0235;
						case 10:
							goto IL_017C;
						case 11:
							if (this.ᜊ[num4] == 0)
							{
								num2 = 6;
								continue;
							}
							num5 = (float)Math.Log((double)this.ᜊ[num4]);
							num6 = (float)Math.Log((double)this.ᜊ[num4 - 1]);
							num7 = (float)Math.Log((double)num8);
							num2 = 19;
							continue;
						case 12:
							goto IL_03DB;
						case 13:
							if (num4 <= 0)
							{
								goto IL_0190;
							}
							goto IL_03DB;
						case 14:
							num9 = 0f;
							num2 = 3;
							continue;
						case 15:
							if (num < 1E-10f)
							{
								num2 = 8;
								continue;
							}
							num4 = EBCOTRateAllocator.ᜀ(num);
							num2 = 33;
							continue;
						case 16:
							goto IL_01A1;
						case 17:
							num4 = 62;
							num2 = 22;
							continue;
						case 18:
							num = this.ᜍ;
							num2 = 31;
							continue;
						case 19:
							goto IL_0235;
						case 20:
							if (true)
							{
							}
							if (num > this.ᜍ)
							{
								num2 = 18;
								continue;
							}
							goto IL_04B0;
						case 21:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0190;
							default:
								if (false)
								{
								}
								num9 = num;
								num2 = 16;
								continue;
							}
							break;
						case 22:
							goto IL_02E9;
						case 23:
							num5 = (float)Math.Log((double)((this.ᜊ[num4] << 1) + 1));
							num6 = (float)Math.Log((double)(this.ᜊ[num4] + 1));
							num10 = (float)Math.Log((double)(A_1.ᜁ + this.ᜊ[num4] + 1));
							num2 = 26;
							continue;
						case 24:
							goto IL_00FC;
						case 25:
							if (num4 < 0)
							{
								num2 = 34;
								continue;
							}
							num2 = 30;
							continue;
						case 26:
							goto IL_0342;
						case 27:
							num3 = 0f;
							num2 = 7;
							continue;
						case 28:
							if (num9 > num)
							{
								num2 = 21;
								continue;
							}
							goto IL_01A1;
						case 29:
							if (num4 >= 64)
							{
								num2 = 36;
								continue;
							}
							goto IL_017C;
						case 30:
							if (this.ᜊ[num4] < num8)
							{
								num2 = 2;
								continue;
							}
							goto IL_052F;
						case 31:
							goto IL_04B0;
						case 32:
							if (num9 < 1E-10f)
							{
								num2 = 14;
								continue;
							}
							return num9;
						case 33:
							if (num4 >= 63)
							{
								num2 = 17;
								continue;
							}
							goto IL_02E9;
						case 34:
							goto IL_052F;
						case 35:
							if (this.ᜊ[num4 + 1] == 0)
							{
								num2 = 23;
								continue;
							}
							num5 = (float)Math.Log((double)this.ᜊ[num4]);
							num6 = (float)Math.Log((double)this.ᜊ[num4 + 1]);
							num10 = (float)Math.Log((double)A_1.ᜁ);
							num2 = 0;
							continue;
						case 36:
							num4 = 63;
							num2 = 10;
							continue;
						}
						break;
						IL_00FC:
						num2 = 25;
						continue;
						IL_017C:
						num2 = 13;
						continue;
						IL_0190:
						num2 = 5;
						continue;
						IL_01A1:
						num2 = 32;
						continue;
						IL_0235:
						float num11 = (float)Math.Log((double)EBCOTRateAllocator.ᜀ(num4));
						float num12 = (float)Math.Log((double)EBCOTRateAllocator.ᜀ(num4 - 1));
						float num13 = num11 + (num7 - num5) * (num11 - num12) / (num5 - num6);
						num9 = (float)Math.Exp((double)num13);
						num2 = 28;
						continue;
						IL_02E9:
						num2 = 35;
						continue;
						IL_0342:
						num11 = (float)Math.Log((double)EBCOTRateAllocator.ᜀ(num4));
						num12 = (float)Math.Log((double)EBCOTRateAllocator.ᜀ(num4 + 1));
						num13 = (float)Math.Log((double)num);
						num7 = num5 + (num13 - num11) * (num5 - num6) / (num11 - num12);
						num3 = num10 - num7;
						num2 = 1;
						continue;
						IL_03DB:
						num2 = 11;
						continue;
						IL_0406:
						num8 = (int)((float)A_0 / (float)Math.Exp((double)num3));
						num4 = 63;
						num2 = 24;
						continue;
						IL_04B0:
						num2 = 15;
						continue;
						IL_052F:
						num4++;
						num2 = 29;
					}
				}
				IL_02A9:
				return num9;
				IL_04D4:
				return 0f;
			}
			}
		}

		// Token: 0x0600660B RID: 26123 RVA: 0x0051F08C File Offset: 0x0051E08C
		private void ᜀ(int A_0, int A_1, int A_2, int A_3, SubbandAn A_4, float A_5, int A_6)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					PrecInfo precInfo = this.ᜋ.getPrecInfo(A_3, A_1, A_2, A_6);
					SubbandAn subbandAn = A_4;
					int num = 7;
					for (;;)
					{
						int num2;
						int num3;
						int num4;
						int num5;
						int num6;
						int num7;
						int num8;
						int num9;
						int num10;
						int num11;
						int num12;
						int num13;
						switch (num)
						{
						case 0:
							num = 27;
							continue;
						case 1:
							num2 = 1;
							goto IL_0216;
						case 2:
							num = 1;
							continue;
						case 3:
							num = 21;
							continue;
						case 4:
							goto IL_03DD;
						case 5:
							goto IL_02F0;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0182;
							default:
								if (false)
								{
								}
								goto IL_024F;
							}
							break;
						case 7:
							goto IL_01D6;
						case 8:
							num = 17;
							continue;
						case 9:
							if (subbandAn.subb_HH == null)
							{
								num = 3;
								continue;
							}
							subbandAn = subbandAn.subb_HH;
							num = 15;
							continue;
						case 10:
							num3++;
							num = 11;
							continue;
						case 11:
							goto IL_040B;
						case 12:
							goto IL_040B;
						case 13:
							num4 = 1;
							goto IL_0374;
						case 14:
							goto IL_024F;
						case 15:
							goto IL_01D6;
						case 16:
							goto IL_02F0;
						case 17:
							num4 = 4;
							goto IL_0374;
						case 18:
							subbandAn = (SubbandAn)subbandAn.nextSubband();
							num5++;
							num = 32;
							continue;
						case 19:
							if (num6 >= num7)
							{
								num = 18;
								continue;
							}
							num = 31;
							continue;
						case 20:
							num8 = precInfo.cblk[num5].Length;
							goto IL_045E;
						case 21:
							if (A_2 != 0)
							{
								num = 2;
								continue;
							}
							num = 33;
							continue;
						case 22:
							if (A_2 != 0)
							{
								num = 8;
								continue;
							}
							num = 13;
							continue;
						case 23:
							if (num5 >= num9)
							{
								num = 35;
								continue;
							}
							num = 25;
							continue;
						case 24:
						{
							CBlkRateDistStats cblkRateDistStats;
							if (num3 >= cblkRateDistStats.nVldTrunc)
							{
								num = 4;
								continue;
							}
							num = 36;
							continue;
						}
						case 25:
							if (precInfo.cblk[num5] == null)
							{
								num = 34;
								continue;
							}
							num = 20;
							continue;
						case 26:
							num10 = precInfo.cblk[num5][num6].Length;
							goto IL_03AB;
						case 27:
							num10 = 0;
							goto IL_03AB;
						case 28:
							num6++;
							num = 16;
							continue;
						case 29:
							goto IL_0182;
						case 30:
							num8 = 0;
							goto IL_045E;
						case 31:
							if (precInfo.cblk[num5][num6] == null)
							{
								num = 0;
								continue;
							}
							num = 26;
							continue;
						case 32:
							goto IL_0182;
						case 33:
							num2 = 0;
							goto IL_0216;
						case 34:
							num = 30;
							continue;
						case 35:
							return;
						case 36:
						{
							CBlkRateDistStats cblkRateDistStats;
							if (cblkRateDistStats.truncSlopes[num3] >= A_5)
							{
								num = 10;
								continue;
							}
							goto IL_03DD;
						}
						case 37:
						{
							if (num11 >= num12)
							{
								num = 28;
								continue;
							}
							Coord idx = precInfo.cblk[num5][num6][num11].idx;
							num13 = idx.x + idx.y * subbandAn.numCb.x;
							CBlkRateDistStats cblkRateDistStats = this.ᜅ[A_3][A_1][A_2][num5][num13];
							num3 = 0;
							num = 12;
							continue;
						}
						}
						break;
						IL_0182:
						num = 23;
						continue;
						IL_01D6:
						if (true)
						{
						}
						num = 9;
						continue;
						IL_0216:
						int num14 = num2;
						num = 22;
						continue;
						IL_024F:
						num = 37;
						continue;
						IL_02F0:
						num = 19;
						continue;
						IL_0374:
						num9 = num4;
						subbandAn = (SubbandAn)A_4.getSubbandByIdx(A_2, num14);
						num5 = num14;
						num = 29;
						continue;
						IL_03AB:
						num12 = num10;
						num11 = 0;
						num = 6;
						continue;
						IL_03DD:
						this.ᜆ[A_3][A_0][A_1][A_2][num5][num13] = num3 - 1;
						num11++;
						num = 14;
						continue;
						IL_040B:
						num = 24;
						continue;
						IL_045E:
						num7 = num8;
						num6 = 0;
						num = 5;
					}
				}
				return;
			}
		}

		// Token: 0x0600660C RID: 26124 RVA: 0x0051F510 File Offset: 0x0051E510
		private static int ᜀ(float A_0)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0076:
				num = 2;
				break;
			default:
				if (false)
				{
				}
				goto IL_0034;
			}
			int num2;
			for (;;)
			{
				IL_001E:
				switch (num)
				{
				case 0:
					return 0;
				case 1:
					if (num2 < 0)
					{
						num = 0;
						continue;
					}
					goto IL_0076;
				case 2:
					if (num2 >= 64)
					{
						num = 3;
						continue;
					}
					return num2;
				case 3:
					return 63;
				}
				goto IL_0034;
			}
			return 0;
			IL_0034:
			if (true)
			{
			}
			num2 = (int)Math.Floor(Math.Log((double)A_0) / EBCOTRateAllocator.ᜉ) + 24;
			num = 1;
			goto IL_001E;
		}

		// Token: 0x0600660D RID: 26125 RVA: 0x0051F5B0 File Offset: 0x0051E5B0
		private static float ᜀ(int A_0)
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
			return (float)Math.Pow(2.0, (double)(A_0 - 24));
		}

		// Token: 0x0600660E RID: 26126 RVA: 0x0051F600 File Offset: 0x0051E600
		// Note: this type is marked as 'beforefieldinit'.
		static EBCOTRateAllocator()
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
			EBCOTRateAllocator.ᜉ = Math.Log(2.0);
		}

		// Token: 0x04004C4F RID: 19535
		private const int ᜀ = 24;

		// Token: 0x04004C50 RID: 19536
		private new const int ᜁ = 64;

		// Token: 0x04004C51 RID: 19537
		private new const float ᜂ = 0.0001f;

		// Token: 0x04004C52 RID: 19538
		private const float ᜃ = 1E-10f;

		// Token: 0x04004C53 RID: 19539
		private const int ᜄ = 32;

		// Token: 0x04004C54 RID: 19540
		private bool[] \u25D8\u00AC\u0099\u008E;

		// Token: 0x04004C55 RID: 19541
		private CBlkRateDistStats[][][][][] ᜅ;

		// Token: 0x04004C56 RID: 19542
		private int[][][][][][] ᜆ;

		// Token: 0x04004C57 RID: 19543
		private Coord[][][] ᜇ;

		// Token: 0x04004C58 RID: 19544
		private spr\u22E8[] ᜈ;

		// Token: 0x04004C59 RID: 19545
		private static readonly double ᜉ;

		// Token: 0x04004C5A RID: 19546
		private int[] ᜊ;

		// Token: 0x04004C5B RID: 19547
		private float[] \u2460\u008B\u00AC\u0082;

		// Token: 0x04004C5C RID: 19548
		private PktEncoder ᜋ;

		// Token: 0x04004C5D RID: 19549
		private LayersInfo ᜌ;

		// Token: 0x04004C5E RID: 19550
		private float ᜍ;

		// Token: 0x04004C5F RID: 19551
		private int \u2609\u008B\u00AB\u0097;

		// Token: 0x04004C60 RID: 19552
		private float ᜎ;
	}
}
