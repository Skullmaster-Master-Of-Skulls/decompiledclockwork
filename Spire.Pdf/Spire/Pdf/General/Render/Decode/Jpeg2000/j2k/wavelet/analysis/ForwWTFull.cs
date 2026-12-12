using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.encoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis
{
	// Token: 0x02000D12 RID: 3346
	public class ForwWTFull : ForwardWT
	{
		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06006534 RID: 25908 RVA: 0x00507B88 File Offset: 0x00506B88
		public override int CbULX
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
				return this.ᜃ;
			}
		}

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06006535 RID: 25909 RVA: 0x00507BCC File Offset: 0x00506BCC
		public override int CbULY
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
				return this.ᜄ;
			}
		}

		// Token: 0x06006536 RID: 25910 RVA: 0x00507C10 File Offset: 0x00506C10
		public ForwWTFull(BlkImgDataSrc src, EncoderSpecs encSpec, int cb0x, int cb0y)
			: base(src)
		{
			this.ᜂ = src;
			this.ᜃ = cb0x;
			this.ᜄ = cb0y;
			this.ᜅ = encSpec.dls;
			this.ᜆ = encSpec.wfs;
			this.ᜇ = encSpec.cblks;
			this.ᜈ = encSpec.pss;
			int numComps = src.NumComps;
			int numTiles = src.getNumTiles();
			this.ᜌ = new SubbandAn[numComps];
			this.ᜉ = new DataBlk[numComps];
			this.ᜁ = new SubbandAn[numTiles][];
			for (int i = 0; i < numTiles; i++)
			{
				this.ᜁ[i] = new SubbandAn[numComps];
			}
			this.ᜊ = new int[numComps];
			this.ᜋ = new int[numComps];
		}

		// Token: 0x06006537 RID: 25911 RVA: 0x00507CD4 File Offset: 0x00506CD4
		public override int getImplementationType(int c)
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
			return WaveletTransform_Fields.WT_IMPL_FULL;
		}

		// Token: 0x06006538 RID: 25912 RVA: 0x00507D14 File Offset: 0x00506D14
		public override int getDecompLevels(int t, int c)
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
			return (int)this.ᜅ.getTileCompVal(t, c);
		}

		// Token: 0x06006539 RID: 25913 RVA: 0x00507D64 File Offset: 0x00506D64
		public override int getDecomp(int t, int c)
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
			return 0;
		}

		// Token: 0x0600653A RID: 25914 RVA: 0x00507DA0 File Offset: 0x00506DA0
		public override AnWTFilter[] getHorAnWaveletFilters(int t, int c)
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
			return this.ᜆ.getHFilters(t, c);
		}

		// Token: 0x0600653B RID: 25915 RVA: 0x00507DE8 File Offset: 0x00506DE8
		public override AnWTFilter[] getVertAnWaveletFilters(int t, int c)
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
			return this.ᜆ.getVFilters(t, c);
		}

		// Token: 0x0600653C RID: 25916 RVA: 0x00507E30 File Offset: 0x00506E30
		public override bool isReversible(int t, int c)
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
			return this.ᜆ.isReversible(t, c);
		}

		// Token: 0x0600653D RID: 25917 RVA: 0x00507E78 File Offset: 0x00506E78
		public override int getFixedPoint(int c)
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
			return this.ᜂ.getFixedPoint(c);
		}

		// Token: 0x0600653E RID: 25918 RVA: 0x00507EC0 File Offset: 0x00506EC0
		public override CBlkWTData getNextInternCodeBlock(int c, CBlkWTData cblk)
		{
			int num = 17;
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜀ = this.ᜆ.getWTDataType(this.tIdx, c) == 3;
					int num2 = 0;
					for (;;)
					{
						int num3;
						int num4;
						SubbandAn subbandAn;
						int num5;
						int num6;
						DataBlk dataBlk;
						int num7;
						int compULX;
						object data;
						int tileCompWidth;
						int num8;
						int num9;
						int num10;
						switch (num2)
						{
						case 0:
							if (this.ᜉ[c] == null)
							{
								num2 = 14;
								continue;
							}
							goto IL_042A;
						case 1:
							goto IL_013E;
						case 2:
							if (num3 == 0)
							{
								num2 = 37;
								continue;
							}
							cblk.ulx = (num4 + num3) * subbandAn.nomCBlkW - (subbandAn.ulcx - num5) + subbandAn.ulx;
							num2 = 33;
							continue;
						case 3:
							goto IL_048B;
						case 4:
							goto IL_02D3;
						case 5:
							this.ᜌ[c] = this.ᜀ(c);
							this.ᜊ[c] = -1;
							this.ᜋ[c] = 0;
							num2 = 40;
							continue;
						case 6:
						{
							int tileCompHeight;
							if (num6 >= tileCompHeight)
							{
								num2 = 30;
								continue;
							}
							dataBlk.uly = num7;
							dataBlk.ulx = compULX;
							dataBlk = this.ᜂ.getInternCompData(dataBlk, c);
							Array.Copy((Array)dataBlk.Data, dataBlk.offset, (Array)data, num6 * tileCompWidth, tileCompWidth);
							num6++;
							num7++;
							num2 = 23;
							continue;
						}
						case 7:
							if (num3 < this.ᜍ.x - 1)
							{
								num2 = 28;
								continue;
							}
							cblk.w = subbandAn.ulx + subbandAn.w - cblk.ulx;
							num2 = 4;
							continue;
						case 8:
							goto IL_04F7;
						case 9:
							goto IL_0244;
						case 10:
							goto IL_042A;
						case 11:
							goto IL_065A;
						case 12:
							goto IL_0244;
						case 13:
							goto IL_03D5;
						case 14:
						{
							tileCompWidth = this.getTileCompWidth(this.tIdx, c);
							int tileCompHeight = this.getTileCompHeight(this.tIdx, c);
							num2 = 41;
							continue;
						}
						case 15:
							cblk.uly = subbandAn.uly;
							num2 = 31;
							continue;
						case 16:
							this.ᜊ[c] = 0;
							this.ᜋ[c]++;
							num2 = 11;
							continue;
						case 17:
							if (cblk == null)
							{
								num2 = 43;
								continue;
							}
							goto IL_0244;
						case 18:
							cblk.h = (num8 + num9 + 1) * subbandAn.nomCBlkH - (subbandAn.ulcy - num10) + subbandAn.uly - cblk.uly;
							num2 = 35;
							continue;
						case 19:
							goto IL_01AF;
						case 20:
							goto IL_013E;
						case 21:
						{
							int sbandIdx;
							switch (sbandIdx)
							{
							case 0:
								goto IL_013E;
							case 1:
								num5 = 0;
								num2 = 20;
								continue;
							case 2:
								num10 = 0;
								num2 = 42;
								continue;
							case 3:
								num5 = 0;
								num10 = 0;
								num2 = 1;
								continue;
							default:
								num2 = 29;
								continue;
							}
							break;
						}
						case 22:
							goto IL_05D6;
						case 23:
							goto IL_048B;
						case 24:
						{
							if (this.ᜋ[c] >= this.ᜍ.y)
							{
								num2 = 5;
								continue;
							}
							num5 = this.ᜃ;
							num10 = this.ᜄ;
							int sbandIdx = this.ᜌ[c].sbandIdx;
							num2 = 21;
							continue;
						}
						case 25:
							cblk = new CBlkWTDataInt();
							num2 = 12;
							continue;
						case 26:
							if (this.ᜊ[c] == this.ᜍ.x)
							{
								num2 = 16;
								continue;
							}
							goto IL_065A;
						case 27:
							goto IL_0529;
						case 28:
							cblk.w = (num4 + num3 + 1) * subbandAn.nomCBlkW - (subbandAn.ulcx - num5) + subbandAn.ulx - cblk.ulx;
							num2 = 38;
							continue;
						case 29:
							num2 = 13;
							continue;
						case 30:
							this.ᜁ(this.ᜉ[c], this.getAnSubbandTree(this.tIdx, c), c);
							this.ᜌ[c] = this.ᜀ(c);
							this.ᜊ[c] = -1;
							this.ᜋ[c] = 0;
							num2 = 10;
							continue;
						case 31:
							goto IL_01AF;
						case 32:
							if (num9 < this.ᜍ.y - 1)
							{
								num2 = 18;
								continue;
							}
							cblk.h = subbandAn.uly + subbandAn.h - cblk.uly;
							num2 = 45;
							continue;
						case 33:
							goto IL_0529;
						case 34:
							if (num9 == 0)
							{
								num2 = 15;
								continue;
							}
							cblk.uly = (num8 + num9) * subbandAn.nomCBlkH - (subbandAn.ulcy - num10) + subbandAn.uly;
							num2 = 19;
							continue;
						case 35:
							goto IL_07B7;
						case 36:
							if (this.ᜀ)
							{
								num2 = 25;
								continue;
							}
							cblk = new CBlkWTDataFloat();
							num2 = 9;
							continue;
						case 37:
							cblk.ulx = subbandAn.ulx;
							num2 = 27;
							continue;
						case 38:
							goto IL_02D3;
						case 39:
						{
							int tileCompHeight;
							this.ᜉ[c] = new DataBlkInt(0, 0, tileCompWidth, tileCompHeight);
							dataBlk = new DataBlkInt();
							num2 = 44;
							continue;
						}
						case 40:
							if (this.ᜌ[c] == null)
							{
								num2 = 8;
								continue;
							}
							goto IL_042A;
						case 41:
						{
							if (this.ᜀ)
							{
								num2 = 39;
								continue;
							}
							int tileCompHeight;
							this.ᜉ[c] = new DataBlkFloat(0, 0, tileCompWidth, tileCompHeight);
							dataBlk = new DataBlkFloat();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_065A;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								num2 = 22;
								continue;
							}
							break;
						}
						case 42:
							goto IL_013E;
						case 43:
							num2 = 36;
							continue;
						case 44:
							goto IL_05D6;
						case 45:
							goto IL_03C4;
						}
						break;
						IL_013E:
						num2 = 17;
						continue;
						IL_01AF:
						num2 = 7;
						continue;
						IL_0244:
						num3 = this.ᜊ[c];
						num9 = this.ᜋ[c];
						subbandAn = this.ᜌ[c];
						cblk.n = num3;
						cblk.m = num9;
						cblk.sb = subbandAn;
						num4 = (subbandAn.ulcx - num5 + subbandAn.nomCBlkW) / subbandAn.nomCBlkW - 1;
						num8 = (subbandAn.ulcy - num10 + subbandAn.nomCBlkH) / subbandAn.nomCBlkH - 1;
						num2 = 2;
						continue;
						IL_02D3:
						num2 = 32;
						continue;
						IL_042A:
						this.ᜍ = this.ᜌ[c].numCb;
						this.ᜊ[c]++;
						num2 = 26;
						continue;
						IL_048B:
						num2 = 6;
						continue;
						IL_0529:
						num2 = 34;
						continue;
						IL_05D6:
						data = this.ᜉ[c].Data;
						compULX = this.getCompULX(c);
						dataBlk.ulx = compULX;
						dataBlk.w = tileCompWidth;
						dataBlk.h = 1;
						num7 = this.getCompULY(c);
						num6 = 0;
						num2 = 3;
						continue;
						IL_065A:
						num2 = 24;
					}
				}
				IL_03C4:
				goto IL_07EE;
				IL_03D5:
				throw new ApplicationException(PdfNamedAction.b("욎ﾐ\ue792\uf094\ue596\uf798漢\uf19c뾞\ueba0\ue9a2鞤鞦馨鮪趬쪮쎰솲\udab4얶", num));
				IL_04F7:
				this.ᜉ[c] = null;
				return null;
				IL_07B7:
				IL_07EE:
				cblk.wmseScaling = 1f;
				cblk.offset = cblk.uly * this.ᜉ[c].w + cblk.ulx;
				cblk.scanw = this.ᜉ[c].w;
				cblk.Data = this.ᜉ[c].Data;
				return cblk;
			}
		}

		// Token: 0x0600653F RID: 25919 RVA: 0x00508710 File Offset: 0x00507710
		public override CBlkWTData getNextCodeBlock(int c, CBlkWTData cblk)
		{
			switch (0)
			{
			default:
			{
				object obj;
				int w;
				for (;;)
				{
					IL_006B:
					if (true)
					{
					}
					this.ᜀ = this.ᜆ.getWTDataType(this.tIdx, c) == 3;
					obj = null;
					for (;;)
					{
						int num = 2;
						for (;;)
						{
							int num2;
							object data;
							int num3;
							switch (num)
							{
							case 0:
							{
								float[] array;
								if (array != null)
								{
									num = 9;
									continue;
								}
								goto IL_00B3;
							}
							case 1:
								goto IL_00D7;
							case 2:
								if (cblk != null)
								{
									num = 18;
									continue;
								}
								goto IL_012D;
							case 3:
								goto IL_0155;
							case 4:
								goto IL_0229;
							case 5:
								num = 15;
								continue;
							case 6:
								goto IL_00B3;
							case 7:
								goto IL_018A;
							case 8:
								goto IL_01A9;
							case 9:
								num = 19;
								continue;
							case 10:
								if (num2 < 0)
								{
									num = 8;
									continue;
								}
								Array.Copy((Array)data, num3, (Array)obj, num2, w);
								num2 -= w;
								num3 -= cblk.scanw;
								num = 11;
								continue;
							case 11:
								goto IL_018A;
							case 12:
							{
								int[] array2 = (int[])obj;
								num = 13;
								continue;
							}
							case 13:
							{
								int[] array2;
								if (array2 != null)
								{
									num = 5;
									continue;
								}
								goto IL_00D7;
							}
							case 14:
								goto IL_0229;
							case 15:
							{
								int[] array2;
								if (array2.Length < cblk.w * cblk.h)
								{
									num = 1;
									continue;
								}
								goto IL_0229;
							}
							case 16:
								goto IL_012D;
							case 17:
							{
								if (this.ᜀ)
								{
									num = 12;
									continue;
								}
								float[] array = (float[])obj;
								num = 0;
								continue;
							}
							case 18:
								obj = cblk.Data;
								num = 16;
								continue;
							case 19:
							{
								float[] array;
								if (array.Length < cblk.w * cblk.h)
								{
									num = 6;
									continue;
								}
								goto IL_0229;
							}
							case 20:
								if (cblk == null)
								{
									num = 3;
									continue;
								}
								num = 17;
								continue;
							}
							goto IL_006B;
							IL_00B3:
							obj = new float[cblk.w * cblk.h];
							num = 14;
							continue;
							IL_00D7:
							obj = new int[cblk.w * cblk.h];
							num = 4;
							continue;
							IL_012D:
							cblk = this.getNextInternCodeBlock(c, cblk);
							num = 20;
							continue;
							IL_018A:
							num = 10;
							continue;
							IL_0229:
							data = cblk.Data;
							w = cblk.w;
							num2 = w * (cblk.h - 1);
							num3 = cblk.offset + (cblk.h - 1) * cblk.scanw;
							num = 7;
						}
						IL_01A9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_01BF;
						}
					}
				}
				IL_0155:
				return null;
				IL_01BF:
				if (false)
				{
				}
				cblk.Data = obj;
				cblk.offset = 0;
				cblk.scanw = w;
				return cblk;
			}
			}
		}

		// Token: 0x06006540 RID: 25920 RVA: 0x00508A10 File Offset: 0x00507A10
		public override int getDataType(int t, int c)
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
			return this.ᜆ.getWTDataType(t, c);
		}

		// Token: 0x06006541 RID: 25921 RVA: 0x00508A58 File Offset: 0x00507A58
		private SubbandAn ᜀ(int A_0)
		{
			switch (0)
			{
			default:
			{
				SubbandAn subbandAn;
				for (;;)
				{
					int num = 1;
					int num2 = 0;
					int num3 = num;
					subbandAn = this.ᜌ[A_0];
					int num4 = 16;
					for (;;)
					{
						switch (num4)
						{
						case 0:
						{
							int orientation;
							switch (orientation)
							{
							case 0:
								subbandAn = (SubbandAn)subbandAn.Parent;
								num3 = num2;
								num4 = 21;
								continue;
							case 1:
								subbandAn = (SubbandAn)subbandAn.Parent.LL;
								num3 = num;
								num4 = 27;
								continue;
							case 2:
								subbandAn = (SubbandAn)subbandAn.Parent.HL;
								num3 = num;
								num4 = 23;
								continue;
							case 3:
								subbandAn = (SubbandAn)subbandAn.Parent.LH;
								num3 = num;
								num4 = 28;
								continue;
							default:
								num4 = 14;
								continue;
							}
							break;
						}
						case 1:
							goto IL_025A;
						case 2:
							goto IL_01C2;
						case 3:
							goto IL_01C2;
						case 4:
							goto IL_01C2;
						case 5:
							if (subbandAn != null)
							{
								num4 = 9;
								continue;
							}
							return subbandAn;
						case 6:
						{
							int orientation = subbandAn.orientation;
							num4 = 0;
							continue;
						}
						case 7:
							if (num3 == num2)
							{
								num4 = 6;
								continue;
							}
							goto IL_01C2;
						case 8:
							if (!subbandAn.isNode)
							{
								num4 = 20;
								continue;
							}
							goto IL_015B;
						case 9:
							num4 = 24;
							continue;
						case 10:
							subbandAn = this.getAnSubbandTree(this.tIdx, A_0);
							num4 = 8;
							continue;
						case 11:
							if (!subbandAn.isNode)
							{
								num4 = 12;
								continue;
							}
							num4 = 30;
							continue;
						case 12:
						{
							int orientation2 = subbandAn.orientation;
							num4 = 22;
							continue;
						}
						case 13:
							goto IL_01C2;
						case 14:
							num4 = 13;
							continue;
						case 15:
							if (subbandAn != null)
							{
								if (true)
								{
								}
								num4 = 19;
								continue;
							}
							return subbandAn;
						case 16:
							if (subbandAn == null)
							{
								num4 = 10;
								continue;
							}
							goto IL_015B;
						case 17:
							goto IL_01C2;
						case 18:
							goto IL_01C2;
						case 19:
							num4 = 11;
							continue;
						case 20:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_039A;
							default:
								goto IL_03F5;
							}
							break;
						case 21:
							goto IL_01C2;
						case 22:
						{
							int orientation2;
							switch (orientation2)
							{
							case 0:
								subbandAn = (SubbandAn)subbandAn.Parent;
								num3 = num2;
								num4 = 3;
								continue;
							case 1:
								subbandAn = (SubbandAn)subbandAn.Parent.LL;
								num3 = num;
								num4 = 17;
								continue;
							case 2:
								subbandAn = (SubbandAn)subbandAn.Parent.HL;
								num3 = num;
								num4 = 18;
								continue;
							case 3:
								subbandAn = (SubbandAn)subbandAn.Parent.LH;
								num3 = num;
								num4 = 2;
								continue;
							default:
								num4 = 32;
								continue;
							}
							break;
						}
						case 23:
							goto IL_01C2;
						case 24:
							if (!subbandAn.isNode)
							{
								num4 = 1;
								continue;
							}
							goto IL_015B;
						case 25:
							goto IL_01C2;
						case 26:
							subbandAn = (SubbandAn)subbandAn.HH;
							num4 = 25;
							continue;
						case 27:
							goto IL_01C2;
						case 28:
							goto IL_01C2;
						case 29:
							if (num3 == num)
							{
								num4 = 26;
								continue;
							}
							num4 = 7;
							continue;
						case 30:
							if (subbandAn.isNode)
							{
								num4 = 31;
								continue;
							}
							goto IL_01C2;
						case 31:
							goto IL_039A;
						case 32:
							num4 = 4;
							continue;
						}
						break;
						IL_015B:
						num4 = 15;
						continue;
						IL_01C2:
						num4 = 5;
						continue;
						IL_039A:
						num4 = 29;
					}
				}
				IL_025A:
				return subbandAn;
				IL_03F5:
				if (false)
				{
				}
				return subbandAn;
			}
			}
		}

		// Token: 0x06006542 RID: 25922 RVA: 0x00508E64 File Offset: 0x00507E64
		private void ᜁ(DataBlk A_0, SubbandAn A_1, int A_2)
		{
			if (!A_1.isNode)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					return;
				}
			}
			this.ᜀ(A_0, A_1, A_2);
			this.ᜁ(A_0, (SubbandAn)A_1.HH, A_2);
			this.ᜁ(A_0, (SubbandAn)A_1.LH, A_2);
			this.ᜁ(A_0, (SubbandAn)A_1.HL, A_2);
			this.ᜁ(A_0, (SubbandAn)A_1.LL, A_2);
		}

		// Token: 0x06006543 RID: 25923 RVA: 0x00508F00 File Offset: 0x00507F00
		private void ᜀ(DataBlk A_0, SubbandAn A_1, int A_2)
		{
			switch (0)
			{
			default:
			{
				int num = 74;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						float[] array;
						int h;
						float[] dataFloat;
						int num2;
						int tileCompWidth;
						A_1.vFilter.analyze_lpf(array, 0, h, 1, dataFloat, num2, tileCompWidth, dataFloat, num2 + (h + 1) / 2 * tileCompWidth, tileCompWidth);
						int num3;
						num3++;
						num = 16;
						continue;
					}
					case 1:
					{
						int num4 = 0;
						num = 48;
						continue;
					}
					case 2:
					{
						int h;
						int tileCompWidth;
						int[] array2;
						int[] dataInt;
						int num5;
						A_1.vFilter.analyze_hpf(array2, 0, h, 1, dataInt, num5, tileCompWidth, dataInt, num5 + h / 2 * tileCompWidth, tileCompWidth);
						int num6;
						num6++;
						num = 12;
						continue;
					}
					case 3:
					{
						if (A_1.ulcy % 2 == 0)
						{
							num = 10;
							continue;
						}
						int num6 = 0;
						num = 30;
						continue;
					}
					case 4:
						goto IL_03C2;
					case 5:
					{
						int h;
						int num7;
						if (num7 >= h)
						{
							num = 60;
							continue;
						}
						int tileCompWidth;
						int[] array2;
						int[] dataInt;
						int num5;
						array2[num7] = dataInt[num5 + num7 * tileCompWidth];
						num7++;
						num = 45;
						continue;
					}
					case 6:
					{
						int h;
						int num4;
						if (num4 >= h)
						{
							num = 78;
							continue;
						}
						int tileCompWidth;
						int uly;
						int ulx;
						int num2 = (uly + num4) * tileCompWidth + ulx;
						int num3 = 0;
						num = 46;
						continue;
					}
					case 7:
						goto IL_03E2;
					case 8:
					{
						int num3;
						int w;
						if (num3 >= w)
						{
							num = 13;
							continue;
						}
						int tileCompWidth;
						int uly;
						int ulx;
						int num2 = uly * tileCompWidth + ulx + num3;
						int num4 = 0;
						num = 17;
						continue;
					}
					case 9:
					{
						float[] array;
						int h;
						float[] dataFloat;
						int num2;
						int tileCompWidth;
						A_1.vFilter.analyze_hpf(array, 0, h, 1, dataFloat, num2, tileCompWidth, dataFloat, num2 + h / 2 * tileCompWidth, tileCompWidth);
						int num3;
						num3++;
						num = 49;
						continue;
					}
					case 10:
					{
						int num6 = 0;
						num = 79;
						continue;
					}
					case 11:
					{
						float[] array;
						float[] dataFloat;
						int num2;
						int w;
						A_1.hFilter.analyze_lpf(array, 0, w, 1, dataFloat, num2, 1, dataFloat, num2 + (w + 1) / 2, 1);
						int num4;
						num4++;
						num = 14;
						continue;
					}
					case 12:
						goto IL_049C;
					case 13:
						goto IL_0398;
					case 14:
						goto IL_028E;
					case 15:
					{
						int h;
						int num4;
						if (num4 >= h)
						{
							num = 9;
							continue;
						}
						float[] array;
						float[] dataFloat;
						int num2;
						int tileCompWidth;
						array[num4] = dataFloat[num2 + num4 * tileCompWidth];
						num4++;
						num = 68;
						continue;
					}
					case 16:
						goto IL_03E2;
					case 17:
						goto IL_08A6;
					case 18:
					{
						int h;
						int num7;
						if (num7 >= h)
						{
							num = 43;
							continue;
						}
						int tileCompWidth;
						int uly;
						int ulx;
						int num5 = (uly + num7) * tileCompWidth + ulx;
						int num6 = 0;
						num = 19;
						continue;
					}
					case 19:
						goto IL_0907;
					case 20:
						return;
					case 21:
						goto IL_0269;
					case 22:
					{
						float[] array;
						float[] dataFloat;
						int num2;
						int w;
						A_1.hFilter.analyze_hpf(array, 0, w, 1, dataFloat, num2, 1, dataFloat, num2 + w / 2, 1);
						int num4;
						num4++;
						num = 62;
						continue;
					}
					case 23:
					{
						if (this.ᜀ)
						{
							num = 44;
							continue;
						}
						int h;
						int w;
						float[] array = new float[Math.Max(w, h)];
						float[] dataFloat = ((DataBlkFloat)A_0).DataFloat;
						num = 71;
						continue;
					}
					case 24:
					{
						int h;
						int num4;
						if (num4 >= h)
						{
							num = 0;
							continue;
						}
						float[] array;
						float[] dataFloat;
						int num2;
						int tileCompWidth;
						array[num4] = dataFloat[num2 + num4 * tileCompWidth];
						num4++;
						num = 31;
						continue;
					}
					case 25:
						goto IL_0548;
					case 26:
						goto IL_04BE;
					case 27:
						goto IL_06E6;
					case 28:
					{
						int num6;
						int w;
						if (num6 >= w)
						{
							num = 64;
							continue;
						}
						int[] array2;
						int[] dataInt;
						int num5;
						array2[num6] = dataInt[num5 + num6];
						num6++;
						num = 53;
						continue;
					}
					case 29:
						goto IL_0398;
					case 30:
						goto IL_049C;
					case 31:
						goto IL_080C;
					case 32:
						goto IL_07D6;
					case 33:
						goto IL_04F2;
					case 34:
					{
						int[] array2;
						int[] dataInt;
						int num5;
						int w;
						A_1.hFilter.analyze_hpf(array2, 0, w, 1, dataInt, num5, 1, dataInt, num5 + w / 2, 1);
						int num7;
						num7++;
						num = 33;
						continue;
					}
					case 35:
						goto IL_07B1;
					case 36:
					{
						int num6;
						int w;
						if (num6 >= w)
						{
							num = 26;
							continue;
						}
						int tileCompWidth;
						int uly;
						int ulx;
						int num5 = uly * tileCompWidth + ulx + num6;
						int num7 = 0;
						num = 72;
						continue;
					}
					case 37:
					{
						int h;
						int num7;
						if (num7 >= h)
						{
							num = 20;
							continue;
						}
						int tileCompWidth;
						int uly;
						int ulx;
						int num5 = (uly + num7) * tileCompWidth + ulx;
						int num6 = 0;
						num = 27;
						continue;
					}
					case 38:
					{
						int h;
						int num7;
						if (num7 >= h)
						{
							num = 2;
							continue;
						}
						int tileCompWidth;
						int[] array2;
						int[] dataInt;
						int num5;
						array2[num7] = dataInt[num5 + num7 * tileCompWidth];
						num7++;
						num = 21;
						continue;
					}
					case 39:
						num = 29;
						continue;
					case 40:
						goto IL_03C2;
					case 41:
						goto IL_07B1;
					case 42:
						goto IL_031F;
					case 43:
						return;
					case 44:
					{
						int h;
						int w;
						int[] array2 = new int[Math.Max(w, h)];
						int[] dataInt = ((DataBlkInt)A_0).DataInt;
						num = 3;
						continue;
					}
					case 45:
						goto IL_01FD;
					case 46:
						goto IL_07D6;
					case 47:
						goto IL_04BE;
					case 48:
						goto IL_028E;
					case 49:
						goto IL_0548;
					case 50:
						goto IL_0907;
					case 51:
					{
						int num3;
						int w;
						if (num3 >= w)
						{
							num = 22;
							continue;
						}
						float[] array;
						float[] dataFloat;
						int num2;
						array[num3] = dataFloat[num2 + num3];
						num3++;
						num = 32;
						continue;
					}
					case 52:
						goto IL_080C;
					case 53:
						goto IL_06E6;
					case 54:
					{
						if (A_1.ulcx % 2 == 0)
						{
							num = 55;
							continue;
						}
						int num7 = 0;
						num = 67;
						continue;
					}
					case 55:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_06B9;
						default:
						{
							if (false)
							{
							}
							int num7 = 0;
							num = 40;
							continue;
						}
						}
						break;
					case 56:
						goto IL_0990;
					case 57:
					{
						int num6;
						int w;
						if (num6 >= w)
						{
							num = 34;
							continue;
						}
						int[] array2;
						int[] dataInt;
						int num5;
						array2[num6] = dataInt[num5 + num6];
						num6++;
						num = 50;
						continue;
					}
					case 58:
					{
						if (A_1.h == 0)
						{
							num = 42;
							continue;
						}
						int ulx = A_1.ulx;
						int uly = A_1.uly;
						int w = A_1.w;
						int h = A_1.h;
						int tileCompWidth = this.getTileCompWidth(this.tIdx, A_2);
						this.getTileCompHeight(this.tIdx, A_2);
						num = 23;
						continue;
					}
					case 59:
						goto IL_06B9;
					case 60:
					{
						int h;
						int tileCompWidth;
						int[] array2;
						int[] dataInt;
						int num5;
						A_1.vFilter.analyze_lpf(array2, 0, h, 1, dataInt, num5, tileCompWidth, dataInt, num5 + (h + 1) / 2 * tileCompWidth, tileCompWidth);
						int num6;
						num6++;
						num = 59;
						continue;
					}
					case 61:
					{
						int h;
						int num4;
						if (num4 >= h)
						{
							num = 73;
							continue;
						}
						int tileCompWidth;
						int uly;
						int ulx;
						int num2 = (uly + num4) * tileCompWidth + ulx;
						int num3 = 0;
						num = 35;
						continue;
					}
					case 62:
						goto IL_0990;
					case 63:
					{
						int num3;
						int w;
						if (num3 >= w)
						{
							num = 39;
							continue;
						}
						int tileCompWidth;
						int uly;
						int ulx;
						int num2 = uly * tileCompWidth + ulx + num3;
						int num4 = 0;
						num = 52;
						continue;
					}
					case 64:
					{
						int[] array2;
						int[] dataInt;
						int num5;
						int w;
						A_1.hFilter.analyze_lpf(array2, 0, w, 1, dataInt, num5, 1, dataInt, num5 + (w + 1) / 2, 1);
						int num7;
						num7++;
						num = 4;
						continue;
					}
					case 65:
					{
						int num3 = 0;
						num = 7;
						continue;
					}
					case 66:
					{
						int num3;
						int w;
						if (num3 >= w)
						{
							num = 11;
							continue;
						}
						float[] array;
						float[] dataFloat;
						int num2;
						array[num3] = dataFloat[num2 + num3];
						num3++;
						num = 41;
						continue;
					}
					case 67:
						goto IL_04F2;
					case 68:
						goto IL_08A6;
					case 69:
					{
						if (A_1.ulcx % 2 == 0)
						{
							num = 1;
							continue;
						}
						int num4 = 0;
						num = 56;
						continue;
					}
					case 70:
						num = 58;
						continue;
					case 71:
					{
						if (A_1.ulcy % 2 == 0)
						{
							num = 65;
							continue;
						}
						int num3 = 0;
						num = 25;
						continue;
					}
					case 72:
						goto IL_0269;
					case 73:
						return;
					case 75:
						num = 47;
						continue;
					case 76:
						goto IL_01FD;
					case 77:
					{
						int num6;
						int w;
						if (num6 >= w)
						{
							num = 75;
							continue;
						}
						int tileCompWidth;
						int uly;
						int ulx;
						int num5 = uly * tileCompWidth + ulx + num6;
						int num7 = 0;
						num = 76;
						continue;
					}
					case 78:
						return;
					case 79:
						goto IL_0338;
					}
					if (A_1.w != 0)
					{
						num = 70;
						continue;
					}
					return;
					IL_01FD:
					num = 5;
					continue;
					IL_0269:
					num = 38;
					continue;
					IL_028E:
					num = 61;
					continue;
					IL_0338:
					num = 77;
					continue;
					IL_06B9:
					goto IL_0338;
					IL_0398:
					num = 69;
					continue;
					IL_03C2:
					num = 37;
					continue;
					IL_03E2:
					num = 63;
					continue;
					IL_049C:
					num = 36;
					continue;
					IL_04BE:
					num = 54;
					continue;
					IL_04F2:
					num = 18;
					continue;
					IL_0548:
					num = 8;
					continue;
					IL_06E6:
					num = 28;
					continue;
					IL_07B1:
					num = 66;
					continue;
					IL_07D6:
					num = 51;
					continue;
					IL_080C:
					num = 24;
					continue;
					IL_08A6:
					num = 15;
					continue;
					IL_0907:
					num = 57;
					continue;
					IL_0990:
					num = 6;
				}
				return;
				IL_031F:
				return;
			}
			}
		}

		// Token: 0x06006544 RID: 25924 RVA: 0x00509904 File Offset: 0x00508904
		public override void setTile(int x, int y)
		{
			for (;;)
			{
				base.setTile(x, y);
				int num = 4;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						return;
					case 1:
					{
						int num2;
						if (num2 < 0)
						{
							num = 0;
							continue;
						}
						this.ᜉ[num2] = null;
						this.ᜌ[num2] = null;
						num2--;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C2;
						default:
							if (false)
							{
							}
							num = 5;
							continue;
						}
						break;
					}
					case 2:
						goto IL_00C2;
					case 3:
					{
						int num2 = this.ᜉ.Length - 1;
						num = 2;
						continue;
					}
					case 4:
						if (this.ᜉ != null)
						{
							num = 3;
							continue;
						}
						return;
					case 5:
						goto IL_0057;
					}
					break;
					IL_0057:
					num = 1;
					continue;
					IL_00C2:
					goto IL_0057;
				}
			}
		}

		// Token: 0x06006545 RID: 25925 RVA: 0x005099D8 File Offset: 0x005089D8
		public override void nextTile()
		{
			for (;;)
			{
				base.nextTile();
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						int num2;
						if (num2 < 0)
						{
							num = 2;
							continue;
						}
						this.ᜉ[num2] = null;
						this.ᜌ[num2] = null;
						num2--;
						num = 5;
						continue;
					}
					case 1:
						IL_008C:
						goto IL_0040;
					case 2:
						goto IL_008E;
					case 3:
						if (this.ᜉ != null)
						{
							num = 4;
							continue;
						}
						goto IL_008E;
					case 4:
					{
						int num2 = this.ᜉ.Length - 1;
						num = 1;
						continue;
					}
					case 5:
						goto IL_0040;
					}
					break;
					IL_0040:
					num = 0;
					continue;
					IL_008E:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008C;
					default:
						goto IL_00AC;
					}
				}
			}
			IL_00AC:
			if (false)
			{
			}
		}

		// Token: 0x06006546 RID: 25926 RVA: 0x00509AA4 File Offset: 0x00508AA4
		public override SubbandAn getAnSubbandTree(int t, int c)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0061;
				case 2:
					goto IL_00C5;
				}
				if (true)
				{
				}
				if (this.ᜁ[t][c] != null)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				IL_0061:
				this.ᜁ[t][c] = new SubbandAn(this.getTileCompWidth(t, c), this.getTileCompHeight(t, c), this.getCompULX(c), this.getCompULY(c), this.getDecompLevels(t, c), this.getHorAnWaveletFilters(t, c), this.getVertAnWaveletFilters(t, c));
				this.ᜀ(t, c, this.ᜁ[t][c]);
				num = 2;
			}
			IL_00C5:
			return this.ᜁ[t][c];
		}

		// Token: 0x06006547 RID: 25927 RVA: 0x00509B84 File Offset: 0x00508B84
		private void ᜀ(int A_0, int A_1, Subband A_2)
		{
			int num = 13;
			int num7;
			int num8;
			for (;;)
			{
				IL_0009:
				switch (0)
				{
				default:
					for (;;)
					{
						int cblkWidth = this.ᜇ.getCBlkWidth(3, A_0, A_1);
						int cblkHeight = this.ᜇ.getCBlkHeight(3, A_0, A_1);
						int num2 = 5;
						for (;;)
						{
							int resLvl;
							int ppy;
							int num3;
							int num4;
							int num5;
							int num6;
							int ppx;
							switch (num2)
							{
							case 0:
								goto IL_0155;
							case 1:
								goto IL_028F;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0009;
								default:
									if (false)
									{
									}
									A_2.numCb = new Coord();
									num2 = 9;
									continue;
								}
								break;
							case 3:
								num2 = 30;
								continue;
							case 4:
								if (A_2.numCb == null)
								{
									num2 = 2;
									continue;
								}
								goto IL_02E6;
							case 5:
								if (!A_2.isNode)
								{
									num2 = 22;
									continue;
								}
								goto IL_04D7;
							case 6:
								if (resLvl == 0)
								{
									num2 = 19;
									continue;
								}
								num2 = 11;
								continue;
							case 7:
								if (ppy != 65535)
								{
									num2 = 0;
									continue;
								}
								A_2.nomCBlkW = cblkWidth;
								A_2.nomCBlkH = cblkHeight;
								num2 = 15;
								continue;
							case 8:
								goto IL_03DB;
							case 9:
								goto IL_02E6;
							case 10:
								num2 = 16;
								continue;
							case 11:
								A_2.nomCBlkW = ((num3 < num4 - 1) ? (1 << num3) : (1 << num4 - 1));
								num2 = 13;
								continue;
							case 12:
								A_2.nomCBlkW = ((num3 < num4) ? (1 << num3) : (1 << num4));
								num2 = 21;
								continue;
							case 13:
								A_2.nomCBlkH = ((num5 < num6 - 1) ? (1 << num5) : (1 << num6 - 1));
								num2 = 1;
								continue;
							case 14:
								goto IL_03DB;
							case 15:
								goto IL_028F;
							case 16:
								if (A_2.ulcy - num7 < 0)
								{
									num2 = 26;
									continue;
								}
								goto IL_043B;
							case 17:
							{
								int sbandIdx;
								switch (sbandIdx)
								{
								case 0:
									goto IL_03DB;
								case 1:
									num8 = 0;
									num2 = 8;
									continue;
								case 2:
									num7 = 0;
									num2 = 20;
									continue;
								case 3:
									num8 = 0;
									num7 = 0;
									num2 = 14;
									continue;
								default:
									num2 = 24;
									continue;
								}
								break;
							}
							case 18:
								if (A_2.w != 0)
								{
									num2 = 3;
									continue;
								}
								goto IL_04B2;
							case 19:
								num2 = 12;
								continue;
							case 20:
								goto IL_03DB;
							case 21:
								A_2.nomCBlkH = ((num5 < num6) ? (1 << num5) : (1 << num6));
								num2 = 29;
								continue;
							case 22:
								ppx = this.ᜈ.getPPX(A_0, A_1, A_2.resLvl);
								ppy = this.ᜈ.getPPY(A_0, A_1, A_2.resLvl);
								num2 = 25;
								continue;
							case 23:
							{
								num8 = this.ᜃ;
								num7 = this.ᜄ;
								int sbandIdx = A_2.sbandIdx;
								num2 = 17;
								continue;
							}
							case 24:
								num2 = 31;
								continue;
							case 25:
								if (ppx == 65535)
								{
									num2 = 28;
									continue;
								}
								goto IL_0155;
							case 26:
								goto IL_0425;
							case 27:
								if (A_2.ulcx - num8 >= 0)
								{
									num2 = 10;
									continue;
								}
								goto IL_0427;
							case 28:
								num2 = 7;
								continue;
							case 29:
								goto IL_028F;
							case 30:
								if (A_2.h != 0)
								{
									num2 = 23;
									continue;
								}
								goto IL_04B2;
							case 31:
								goto IL_0385;
							}
							break;
							IL_0155:
							num4 = MathUtil.log2(ppx);
							num6 = MathUtil.log2(ppy);
							num3 = MathUtil.log2(cblkWidth);
							num5 = MathUtil.log2(cblkHeight);
							resLvl = A_2.resLvl;
							num2 = 6;
							continue;
							IL_028F:
							num2 = 4;
							continue;
							IL_02E6:
							num2 = 18;
							continue;
							IL_03DB:
							num2 = 27;
						}
					}
					break;
				}
			}
			IL_0385:
			throw new ApplicationException(PdfNamedAction.b("슊\ue38cﮎ\uf490\ue192ﮔ\uf696\uf598뮚힜햞鎠鎢閤鞦覨캪\udfac\uddae\udeb0솲", num));
			IL_0425:
			IL_0427:
			throw new ArgumentException(PdfNamedAction.b("슊\ue38c年\uf090ﾒﲔ\uf396릘\uf89a\uf29cﮞ쒠躢잤쮦욨좪욬\udcae醰쎲풴얶춸튺즼횾껀귂\ue5c4\ua8c6믈ꋊ\uaaccꛎ뿐\uf3d2뫔ꗖ律닚냜뻞蛠蛢엤裦迨跪黬諮藰폲鳴駶\ud9f8迺闼髾℀焂怄愆氈礊栌愎爐瘒㔔瀖欘爚礜ㄞ", num));
			IL_043B:
			int num9 = A_2.ulcx - num8 + A_2.nomCBlkW;
			A_2.numCb.x = (num9 + A_2.w - 1) / A_2.nomCBlkW - (num9 / A_2.nomCBlkW - 1);
			num9 = A_2.ulcy - num7 + A_2.nomCBlkH;
			A_2.numCb.y = (num9 + A_2.h - 1) / A_2.nomCBlkH - (num9 / A_2.nomCBlkH - 1);
			return;
			IL_04B2:
			if (true)
			{
			}
			A_2.numCb.x = (A_2.numCb.y = 0);
			return;
			IL_04D7:
			this.ᜀ(A_0, A_1, A_2.LL);
			this.ᜀ(A_0, A_1, A_2.HL);
			this.ᜀ(A_0, A_1, A_2.LH);
			this.ᜀ(A_0, A_1, A_2.HH);
		}

		// Token: 0x04004B5F RID: 19295
		private bool ᜀ;

		// Token: 0x04004B60 RID: 19296
		private SubbandAn[][] ᜁ;

		// Token: 0x04004B61 RID: 19297
		private BlkImgDataSrc ᜂ;

		// Token: 0x04004B62 RID: 19298
		private byte[] \u2593\u0091\u00A0\u008C;

		// Token: 0x04004B63 RID: 19299
		private int ᜃ;

		// Token: 0x04004B64 RID: 19300
		private int ᜄ;

		// Token: 0x04004B65 RID: 19301
		private string \u25D8\u00B0\u008A\u00A7;

		// Token: 0x04004B66 RID: 19302
		private IntegerSpec ᜅ;

		// Token: 0x04004B67 RID: 19303
		private AnWTFilterSpec ᜆ;

		// Token: 0x04004B68 RID: 19304
		private CBlkSizeSpec ᜇ;

		// Token: 0x04004B69 RID: 19305
		private PrecinctSizeSpec ᜈ;

		// Token: 0x04004B6A RID: 19306
		private DataBlk[] ᜉ;

		// Token: 0x04004B6B RID: 19307
		private int[] ᜊ;

		// Token: 0x04004B6C RID: 19308
		private int[] ᜋ;

		// Token: 0x04004B6D RID: 19309
		internal SubbandAn[] ᜌ;

		// Token: 0x04004B6E RID: 19310
		private long \u25D8\u00A1\u00A9\u008B;

		// Token: 0x04004B6F RID: 19311
		internal Coord ᜍ;
	}
}
