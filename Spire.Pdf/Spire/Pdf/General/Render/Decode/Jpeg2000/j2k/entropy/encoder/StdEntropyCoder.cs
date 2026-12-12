using System;
using System.Collections;
using System.Threading;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.quantization.quantizer;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy.encoder
{
	// Token: 0x02000D2C RID: 3372
	public class StdEntropyCoder : EntropyCoder
	{
		// Token: 0x06006621 RID: 26145 RVA: 0x0051FB5C File Offset: 0x0051EB5C
		public StdEntropyCoder(CBlkQuantDataSrcEnc src, CBlkSizeSpec cblks, PrecinctSizeSpec pss, StringSpec bms, StringSpec mqrs, StringSpec rts, StringSpec css, StringSpec sss, StringSpec lcs, StringSpec tts)
		{
			int num = 0;
			base..ctor(src);
			this.ᜧ = cblks;
			this.ᜨ = pss;
			this.bms = bms;
			this.mqrs = mqrs;
			this.rts = rts;
			this.css = css;
			this.sss = sss;
			this.lcs = lcs;
			this.tts = tts;
			int maxCBlkWidth = cblks.MaxCBlkWidth;
			int maxCBlkHeight = cblks.MaxCBlkHeight;
			int processorCount = Environment.ProcessorCount;
			int num2;
			if (processorCount > 0)
			{
				FacilityManager.getMsgLogger().printmsg(1, PdfNamedAction.b("⭽\uf37f\ueb81\uea83\ue185ꢇ\ue789曆\ue28d\ue48fﮑ\ue093ﺕ\uea97ﾙﶛ瞧얟욡蒣쎥욧\udea9\udeab솭삯쮱钳햵ힷ\udeb9\ud9bb첽\ue0bf뗁귃닅ꃇ\ueac9", num) + processorCount + PdfNamedAction.b("幽\ue37f\ued81\ue983\uf685慎\uef89ﾋﶍﾏ\ue091뒓\ue295\uf097\ue899鍊ﾝ쒟톡誣", num));
				num2 = processorCount;
				this.ᜠ = new ArrayList();
				this.ᜡ = new ArrayList[src.NumComps];
				this.ᜟ = new Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util.ThreadPool(processorCount, (int)spr\u238D.ᜇ.ᜀ().ᜂ(), PdfNamedAction.b("\u2d7d\uf47f\ue681솃\ue885ﲇ\uf889\ue38bﺍ\ue98f톑ﮓ\uf295ﶗ\ue899", num));
				this.ᜢ = new int[src.NumComps];
				this.ᜣ = new bool[src.NumComps];
				for (int i = src.NumComps - 1; i >= 0; i--)
				{
					this.ᜡ[i] = new ArrayList();
				}
				for (int i = 0; i < processorCount; i++)
				{
					this.ᜠ.Add(new StdEntropyCoder.ᜀ(this, i));
				}
			}
			else
			{
				num2 = 1;
				this.ᜟ = null;
				this.ᜠ = null;
				this.ᜡ = null;
				this.ᜢ = null;
				this.ᜣ = null;
			}
			this.ᜦ = new ByteOutputBuffer[num2];
			this.ᜤ = new MQCoder[num2];
			this.ᜥ = new spr\u2166[num2];
			this.\u1734 = new int[num2][];
			for (int j = 0; j < num2; j++)
			{
				this.\u1734[j] = new int[(maxCBlkWidth + 2) * ((maxCBlkHeight + 1) / 2 + 2)];
			}
			this.\u1753 = new int[num2][];
			for (int k = 0; k < num2; k++)
			{
				this.\u1753[k] = new int[maxCBlkWidth * (StdEntropyCoderOptions.STRIPE_HEIGHT * 2 + 2)];
			}
			this.\u1754 = new int[num2][];
			for (int l = 0; l < num2; l++)
			{
				this.\u1754[l] = new int[maxCBlkWidth * (StdEntropyCoderOptions.STRIPE_HEIGHT * 2 + 2)];
			}
			this.ᝏ = new double[num2][];
			for (int m = 0; m < num2; m++)
			{
				this.ᝏ[m] = new double[32 * StdEntropyCoderOptions.NUM_PASSES];
			}
			this.ᝐ = new int[num2][];
			for (int n = 0; n < num2; n++)
			{
				this.ᝐ[n] = new int[32 * StdEntropyCoderOptions.NUM_PASSES];
			}
			this.ᝑ = new bool[num2][];
			for (int num3 = 0; num3 < num2; num3++)
			{
				this.ᝑ[num3] = new bool[32 * StdEntropyCoderOptions.NUM_PASSES];
			}
			this.\u1752 = new CBlkWTData[num2];
			for (int i = 0; i < num2; i++)
			{
				this.ᜦ[i] = new ByteOutputBuffer();
				this.ᜤ[i] = new MQCoder(this.ᜦ[i], 19, StdEntropyCoder.ᜱ);
			}
			this.\u1755 = new bool[src.NumComps][];
			for (int num4 = 0; num4 < src.NumComps; num4++)
			{
				this.\u1755[num4] = new bool[src.getNumTiles()];
			}
			Coord coord = null;
			int numComps = this.NumComps;
			coord = src.getNumTiles(coord);
			this.initTileComp(this.getNumTiles(), numComps);
			for (int num5 = 0; num5 < numComps; num5++)
			{
				for (int num6 = 0; num6 < coord.y; num6++)
				{
					for (int num7 = 0; num7 < coord.x; num7++)
					{
						this.\u1755[num5][this.tIdx] = false;
					}
				}
			}
		}

		// Token: 0x06006622 RID: 26146 RVA: 0x0051FFE4 File Offset: 0x0051EFE4
		public override int getCBlkWidth(int t, int c)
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
			return this.ᜧ.getCBlkWidth(3, t, c);
		}

		// Token: 0x06006623 RID: 26147 RVA: 0x00520030 File Offset: 0x0051F030
		public override int getCBlkHeight(int t, int c)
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
			return this.ᜧ.getCBlkHeight(3, t, c);
		}

		// Token: 0x06006624 RID: 26148 RVA: 0x0052007C File Offset: 0x0051F07C
		public override CBlkRateDistStats getNextCodeBlock(int c, CBlkRateDistStats ccb)
		{
			switch (0)
			{
			default:
			{
				int num = 29;
				ArrayList arrayList;
				for (;;)
				{
					StdEntropyCoder.ᜀ ᜀ;
					switch (num)
					{
					case 0:
						goto IL_0149;
					case 1:
					{
						int num2;
						if (this.\u1752[num2] != null)
						{
							num = 17;
							continue;
						}
						this.ᜠ.Add(ᜀ);
						this.ᜣ[c] = true;
						num = 21;
						continue;
					}
					case 2:
						num = 20;
						continue;
					case 3:
						if (ccb == null)
						{
							num = 27;
							continue;
						}
						goto IL_03BD;
					case 4:
						goto IL_0450;
					case 5:
						goto IL_03BB;
					case 6:
						if (this.ᜢ[c] > 0)
						{
							num = 16;
							continue;
						}
						goto IL_02CD;
					case 7:
						goto IL_0379;
					case 8:
						if ((this.ᜩ[this.tIdx][c] & StdEntropyCoderOptions.OPT_BYPASS) != 0)
						{
							num = 28;
							continue;
						}
						goto IL_01D9;
					case 9:
						ccb = new CBlkRateDistStats();
						num = 12;
						continue;
					case 10:
						if (!this.ᜣ[c])
						{
							num = 15;
							continue;
						}
						goto IL_0450;
					case 11:
					{
						int num2;
						this.ᜥ[num2] = new spr\u2166(this.ᜦ[num2]);
						num = 22;
						continue;
					}
					case 12:
						goto IL_047B;
					case 13:
						if (this.ᜥ[0] == null)
						{
							num = 14;
							continue;
						}
						goto IL_01D9;
					case 14:
						this.ᜥ[0] = new spr\u2166(this.ᜦ[0]);
						num = 26;
						continue;
					case 15:
						num = 24;
						continue;
					case 16:
						Monitor.Enter(arrayList = this.ᜡ[c]);
						num = 0;
						continue;
					case 17:
						num = 23;
						continue;
					case 18:
						this.\u1752[0] = this.src.getNextInternCodeBlock(c, this.\u1752[0]);
						num = 30;
						continue;
					case 19:
						if (ccb == null)
						{
							num = 9;
							continue;
						}
						goto IL_047B;
					case 20:
					{
						int num2;
						if (this.ᜥ[num2] == null)
						{
							num = 11;
							continue;
						}
						goto IL_00E5;
					}
					case 21:
						goto IL_00BB;
					case 22:
						goto IL_00E5;
					case 23:
						if ((this.ᜩ[this.tIdx][c] & StdEntropyCoderOptions.OPT_BYPASS) != 0)
						{
							if (true)
							{
							}
							num = 2;
							continue;
						}
						goto IL_00E5;
					case 24:
					{
						if (this.ᜠ.Count == 0)
						{
							num = 4;
							continue;
						}
						ᜀ = (StdEntropyCoder.ᜀ)spr\u238D.ᜂ.ᜀ(this.ᜠ);
						int num2 = ᜀ.ᜀ();
						this.\u1752[num2] = this.src.getNextInternCodeBlock(c, this.\u1752[num2]);
						num = 1;
						continue;
					}
					case 25:
						goto IL_00BB;
					case 26:
						goto IL_01D9;
					case 27:
						ccb = new CBlkRateDistStats();
						num = 5;
						continue;
					case 28:
						num = 13;
						continue;
					case 30:
						if (this.\u1752[0] == null)
						{
							num = 7;
							continue;
						}
						num = 8;
						continue;
					}
					if (this.ᜟ == null)
					{
						num = 18;
						continue;
					}
					IL_00BB:
					num = 10;
					continue;
					IL_00E5:
					num = 19;
					continue;
					IL_01D9:
					num = 3;
					continue;
					IL_0450:
					num = 6;
					continue;
					IL_047B:
					ᜀ.ᜂ = ccb;
					ᜀ.ᜃ = c;
					ᜀ.ᜄ = this.ᜩ[this.tIdx][c];
					ᜀ.ᜅ = this.isReversible(this.tIdx, c);
					ᜀ.ᜆ = this.ᜪ[this.tIdx][c];
					ᜀ.ᜇ = this.ᜫ[this.tIdx][c];
					this.ᜢ[c]++;
					ccb = null;
					this.ᜟ.runTarget(ᜀ, this.ᜡ[c]);
					num = 25;
				}
				IL_0149:
				try
				{
					num = 2;
					CBlkRateDistStats cblkRateDistStats;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							if (false)
							{
							}
							switch (num)
							{
							case 0:
								goto IL_02C1;
							case 1:
								try
								{
									Monitor.Wait(this.ᜡ[c]);
								}
								catch (ThreadInterruptedException)
								{
								}
								goto IL_0263;
							}
							goto IL_0236;
							IL_0263:
							StdEntropyCoder.ᜀ ᜀ = (StdEntropyCoder.ᜀ)spr\u238D.ᜂ.ᜀ(this.ᜡ[c]);
							int num2 = ᜀ.ᜀ();
							this.ᜢ[c]--;
							this.ᜠ.Add(ᜀ);
							this.ᜟ.checkTargetErrors();
							cblkRateDistStats = ᜀ.ᜂ;
							num = 0;
							continue;
							IL_0236:
							if (this.ᜡ[c].Count != 0)
							{
								goto IL_0263;
							}
							break;
						}
						}
						num = 1;
					}
					IL_02C1:
					return cblkRateDistStats;
				}
				finally
				{
					Monitor.Exit(arrayList);
				}
				IL_02CD:
				this.ᜟ.checkTargetErrors();
				return null;
				IL_0379:
				return null;
				IL_03BB:
				IL_03BD:
				StdEntropyCoder.ᜀ(c, ccb, this.\u1752[0], this.ᜤ[0], this.ᜥ[0], this.ᜦ[0], this.\u1734[0], this.ᝏ[0], this.ᝐ[0], this.ᝑ[0], this.\u1753[0], this.\u1754[0], this.ᜩ[this.tIdx][c], this.isReversible(this.tIdx, c), this.ᜪ[this.tIdx][c], this.ᜫ[this.tIdx][c]);
				return ccb;
			}
			}
		}

		// Token: 0x06006625 RID: 26149 RVA: 0x00520670 File Offset: 0x0051F670
		public override void setTile(int x, int y)
		{
			for (;;)
			{
				base.setTile(x, y);
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0094;
					case 1:
					{
						int num2 = this.src.NumComps - 1;
						num = 4;
						continue;
					}
					case 2:
						if (this.ᜣ != null)
						{
							num = 1;
							continue;
						}
						goto IL_0094;
					case 3:
					{
						IL_004A:
						int num2;
						if (num2 < 0)
						{
							num = 0;
							continue;
						}
						this.ᜣ[num2] = false;
						num2--;
						num = 5;
						continue;
					}
					case 4:
						goto IL_0042;
					case 5:
						goto IL_0042;
					}
					break;
					IL_0042:
					num = 3;
					continue;
					IL_0094:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004A;
					default:
						goto IL_00B2;
					}
				}
			}
			IL_00B2:
			if (false)
			{
			}
		}

		// Token: 0x06006626 RID: 26150 RVA: 0x00520738 File Offset: 0x0051F738
		public override void nextTile()
		{
			int num = 4;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					goto IL_003D;
				case 1:
					goto IL_0051;
				case 2:
					if (num2 < 0)
					{
						num = 1;
						continue;
					}
					goto IL_0053;
				case 3:
					goto IL_003D;
				case 5:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0053;
					default:
						if (false)
						{
						}
						num2 = this.src.NumComps - 1;
						num = 3;
						continue;
					}
					break;
				}
				if (this.ᜣ != null)
				{
					num = 5;
					continue;
				}
				break;
				IL_003D:
				num = 2;
				continue;
				IL_0053:
				this.ᜣ[num2] = false;
				num2--;
				num = 0;
			}
			IL_0051:
			base.nextTile();
		}

		// Token: 0x06006627 RID: 26151 RVA: 0x00520800 File Offset: 0x0051F800
		private static void ᜀ(int A_0, CBlkRateDistStats A_1, CBlkWTData A_2, MQCoder A_3, spr\u2166 A_4, ByteOutputBuffer A_5, int[] A_6, double[] A_7, int[] A_8, bool[] A_9, int[] A_10, int[] A_11, int A_12, bool A_13, int A_14, int A_15)
		{
			int num = 6;
			switch (0)
			{
			default:
			{
				int num2 = 53;
				for (;;)
				{
					int num3;
					int num4;
					double num5;
					int num6;
					int[] array;
					int num7;
					double num8;
					int[] array2;
					int num9;
					int orientation;
					int[] array3;
					int num10;
					switch (num2)
					{
					case 0:
						if (A_13)
						{
							num2 = 38;
							continue;
						}
						goto IL_0533;
					case 1:
						if (31 - StdEntropyCoderOptions.NUM_NON_BYPASS_MS_BP - num3 <= num4)
						{
							num2 = 41;
							continue;
						}
						A_4.ᜀ((A_12 & StdEntropyCoderOptions.OPT_PRED_TERM) != 0);
						num5 += (double)StdEntropyCoder.ᜀ(A_2, A_4, A_9[num6], num4, A_6, array, A_8, num6, num7, A_12) * num8;
						num2 = 35;
						continue;
					case 2:
						if (A_1.nROIcoeff != 0)
						{
							num2 = 20;
							continue;
						}
						A_1.nROIcp = 0;
						num2 = 12;
						continue;
					case 3:
						goto IL_0279;
					case 4:
						goto IL_060C;
					case 5:
						A_1.selectConvexHull(A_8, A_7, ((A_12 & (StdEntropyCoderOptions.OPT_BYPASS | StdEntropyCoderOptions.OPT_TERM_PASS)) != 0) ? A_9 : null, num6, A_13);
						A_3.reset();
						num2 = 34;
						continue;
					case 6:
						goto IL_033B;
					case 7:
						num2 = 16;
						continue;
					case 8:
						num2 = 55;
						continue;
					case 9:
						num2 = 60;
						continue;
					case 10:
						A_1.data = new byte[A_5.size()];
						A_5.toByteArray(0, A_5.size(), A_1.data, 0);
						StdEntropyCoder.ᜀ(A_1.data, A_8, A_9, num6);
						num2 = 5;
						continue;
					case 11:
						num7 = num6;
						num2 = 61;
						continue;
					case 12:
						goto IL_0279;
					case 13:
						num2 = 1;
						continue;
					case 14:
						goto IL_0533;
					case 15:
						num2 = 25;
						continue;
					case 16:
						if (31 - StdEntropyCoderOptions.NUM_NON_BYPASS_MS_BP - num3 <= num4)
						{
							num2 = 44;
							continue;
						}
						A_4.ᜀ((A_12 & StdEntropyCoderOptions.OPT_PRED_TERM) != 0);
						num5 += (double)StdEntropyCoder.ᜁ(A_2, A_4, A_9[num6], num4, A_6, array2, A_8, num6, num7, A_12) * num8;
						num2 = 4;
						continue;
					case 17:
						if (num9 >= 0)
						{
							num2 = 63;
							continue;
						}
						num2 = 39;
						continue;
					case 18:
						num2 = 30;
						continue;
					case 19:
						goto IL_033B;
					case 20:
						A_1.nROIcp = 3 * (A_2.nROIbp - num3 - 1) + 1;
						num2 = 3;
						continue;
					case 21:
						if (A_9[num6])
						{
							num2 = 11;
							continue;
						}
						goto IL_0787;
					case 22:
						goto IL_04B2;
					case 23:
						if (num4 == num9)
						{
							num2 = 62;
							continue;
						}
						goto IL_0533;
					case 24:
						if ((A_12 & StdEntropyCoderOptions.OPT_BYPASS) != 0)
						{
							num2 = 7;
							continue;
						}
						goto IL_0591;
					case 25:
						if (A_15 != 3)
						{
							num2 = 57;
							continue;
						}
						goto IL_017B;
					case 26:
						if (true)
						{
						}
						array2 = StdEntropyCoder.ᝎ;
						num2 = 45;
						continue;
					case 27:
						if (A_9[num6])
						{
							num2 = 33;
							continue;
						}
						goto IL_04B2;
					case 28:
						goto IL_060C;
					case 29:
						if ((A_12 & StdEntropyCoderOptions.OPT_BYPASS) != 0)
						{
							num2 = 13;
							continue;
						}
						goto IL_06D5;
					case 30:
						goto IL_02C3;
					case 31:
						A_9[num6] = (A_12 & StdEntropyCoderOptions.OPT_TERM_PASS) != 0 || ((A_12 & StdEntropyCoderOptions.OPT_BYPASS) != 0 && 31 - StdEntropyCoderOptions.NUM_NON_BYPASS_MS_BP - num3 > num4);
						num2 = 29;
						continue;
					case 32:
						for (;;)
						{
							switch (orientation)
							{
							case 0:
							case 2:
								goto IL_02F5;
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									continue;
								default:
									goto IL_02DB;
								}
								break;
							case 3:
								goto IL_0309;
							}
							break;
						}
						num2 = 18;
						continue;
						IL_02DB:
						if (false)
						{
						}
						array3 = StdEntropyCoder.ᜭ;
						num2 = 56;
						continue;
						IL_02F5:
						array3 = StdEntropyCoder.ᜬ;
						num2 = 19;
						continue;
						IL_0309:
						array3 = StdEntropyCoder.ᜮ;
						num2 = 6;
						continue;
					case 33:
						num7 = num6;
						num2 = 22;
						continue;
					case 34:
						if (A_4 != null)
						{
							num2 = 58;
							continue;
						}
						return;
					case 35:
						goto IL_074D;
					case 36:
						if (num4 >= num9)
						{
							num2 = 9;
							continue;
						}
						goto IL_085C;
					case 37:
						num7 = num6;
						num2 = 40;
						continue;
					case 38:
						num2 = 23;
						continue;
					case 39:
						num10 = 0;
						goto IL_01D6;
					case 40:
						goto IL_0646;
					case 41:
						goto IL_06D5;
					case 42:
						goto IL_0836;
					case 43:
						goto IL_085C;
					case 44:
						goto IL_0591;
					case 45:
						goto IL_0409;
					case 46:
						if (A_9[num6])
						{
							num2 = 37;
							continue;
						}
						goto IL_0646;
					case 47:
						A_9[num6] = (A_12 & StdEntropyCoderOptions.OPT_TERM_PASS) != 0 || num4 == num9 || ((A_12 & StdEntropyCoderOptions.OPT_BYPASS) != 0 && 31 - StdEntropyCoderOptions.NUM_NON_BYPASS_MS_BP - num3 >= num4);
						num5 += (double)StdEntropyCoder.ᜀ(A_2, A_3, A_9[num6], num4, A_6, array2, array3, A_10, A_11, A_8, num6, num7, A_12) * num8;
						A_7[num6] = num5;
						num2 = 51;
						continue;
					case 48:
						A_9[num6] = (A_12 & StdEntropyCoderOptions.OPT_TERM_PASS) != 0 || num4 == num9 || ((A_12 & StdEntropyCoderOptions.OPT_BYPASS) != 0 && 31 - StdEntropyCoderOptions.NUM_NON_BYPASS_MS_BP - num3 >= num4);
						num5 += (double)StdEntropyCoder.ᜀ(A_2, A_3, A_9[num6], num4, A_6, array2, array3, A_10, A_11, A_8, num6, num7, A_12) * num8;
						A_7[num6] = num5;
						num2 = 27;
						continue;
					case 49:
						goto IL_074D;
					case 50:
						num7 = num6;
						num2 = 42;
						continue;
					case 51:
						if (A_9[num6])
						{
							num2 = 50;
							continue;
						}
						goto IL_0836;
					case 52:
						goto IL_085C;
					case 54:
						return;
					case 55:
						if (num4 == num9)
						{
							num2 = 26;
							continue;
						}
						goto IL_0409;
					case 56:
						goto IL_033B;
					case 57:
						goto IL_0165;
					case 58:
						A_4.ᜀ();
						num2 = 54;
						continue;
					case 59:
						if (num4 < num9)
						{
							num2 = 10;
							continue;
						}
						num2 = 0;
						continue;
					case 60:
						if (A_13)
						{
							num2 = 8;
							continue;
						}
						goto IL_0409;
					case 61:
						goto IL_0787;
					case 62:
						array2 = StdEntropyCoder.ᝍ;
						array = StdEntropyCoder.ᝎ;
						num2 = 14;
						continue;
					case 63:
						num2 = 64;
						continue;
					case 64:
						num10 = num9;
						goto IL_01D6;
					}
					if ((A_12 & StdEntropyCoderOptions.OPT_PRED_TERM) != 0)
					{
						num2 = 15;
						continue;
					}
					IL_017B:
					A_3.LenCalcType = A_14;
					A_3.TermType = A_15;
					num9 = 30 - A_2.magbits + 1;
					num2 = 17;
					continue;
					IL_01D6:
					num9 = num10;
					ArrayUtil.intArraySet(A_6, 0);
					num3 = StdEntropyCoder.ᜀ(A_2, num9);
					A_1.m = A_2.m;
					A_1.n = A_2.n;
					A_1.sb = A_2.sb;
					A_1.nROIcoeff = A_2.nROIcoeff;
					A_1.skipMSBP = num3;
					num2 = 2;
					continue;
					IL_0279:
					orientation = A_2.sb.orientation;
					num2 = 32;
					continue;
					IL_033B:
					num4 = 30 - num3;
					array2 = StdEntropyCoder.ᝋ;
					array = StdEntropyCoder.ᝌ;
					num8 = Math.Pow(2.0, (double)((num4 - num9 << 1) - 13)) * (double)A_2.sb.stepWMSE * (double)A_2.wmseScaling;
					num5 = 0.0;
					num6 = 0;
					num7 = -1;
					num2 = 36;
					continue;
					IL_0409:
					num2 = 48;
					continue;
					IL_04B2:
					num6++;
					num8 *= 0.25;
					num4--;
					num2 = 43;
					continue;
					IL_0533:
					A_9[num6] = (A_12 & StdEntropyCoderOptions.OPT_TERM_PASS) != 0;
					num2 = 24;
					continue;
					IL_0591:
					num5 += (double)StdEntropyCoder.ᜁ(A_2, A_3, A_9[num6], num4, A_6, array2, array3, A_10, A_11, A_8, num6, num7, A_12) * num8;
					num2 = 28;
					continue;
					IL_060C:
					A_7[num6] = num5;
					num2 = 46;
					continue;
					IL_0646:
					num6++;
					num2 = 31;
					continue;
					IL_06D5:
					num5 += (double)StdEntropyCoder.ᜀ(A_2, A_3, A_9[num6], num4, A_6, array, A_10, A_11, A_8, num6, num7, A_12) * num8;
					num2 = 49;
					continue;
					IL_074D:
					A_7[num6] = num5;
					num2 = 21;
					continue;
					IL_0787:
					num6++;
					num2 = 47;
					continue;
					IL_0836:
					num6++;
					num8 *= 0.25;
					num4--;
					num2 = 52;
					continue;
					IL_085C:
					num2 = 59;
				}
				IL_0165:
				throw new ArgumentException(PdfNamedAction.b("솃\ueb85\uea87\uef89\ue88b\uea8d\uf58f\uf691뒓\uf395\uea97\ue899\uf39b\uec9d趟킡솣향솧용얫쮭\udeaf욱钳\udfb5횷\udcb9펻麽\ua9bf곁\ue4c3诅駇\ueac9룋ꯍꋏ뿑뷓룕맗껙뗛뇝軟싡诣雥鳧菩菫胭탯臱蓳鏵鯷鏹髻韽旿昁␃搅紇縉Ⰻ服縏焑笓搕樗缙缛樝\u001f漡産إ尧伩師䌭夯就唳䈵儷唹刻ḽ〿ⵁ⡃⽅⭇㍉汋㵍⁏㝑㝓㽕㹗㍙㥛㩝", num));
				IL_02C3:
				throw new ApplicationException(PdfNamedAction.b("캃첅몇몉벋뺍낏ﮑ望\ue295ﶗ\ue899\uf29bﾝ첟芡솣풥\udaa7얩\udeab", num));
			}
			}
		}

		// Token: 0x06006628 RID: 26152 RVA: 0x00521130 File Offset: 0x00520130
		private static int ᜀ(CBlkWTData A_0, int A_1)
		{
			switch (0)
			{
			default:
			{
				int num6;
				for (;;)
				{
					int[] array = (int[])A_0.Data;
					int w = A_0.w;
					int h = A_0.h;
					int num = 0;
					int num2 = int.MaxValue & ~((1 << A_1) - 1);
					int num3 = h - 1;
					int num4 = A_0.offset;
					int num5 = 11;
					for (;;)
					{
						switch (num5)
						{
						case 0:
							goto IL_01BA;
						case 1:
							if (((1 << num6) & num) == 0)
							{
								num5 = 7;
								continue;
							}
							goto IL_0202;
						case 2:
							num4 += A_0.scanw - w;
							num3--;
							num5 = 3;
							continue;
						case 3:
							goto IL_014A;
						case 4:
							if (num6 < A_1)
							{
								num5 = 8;
								continue;
							}
							goto IL_010B;
						case 5:
						{
							int num7;
							if (num7 > num)
							{
								num5 = 9;
								continue;
							}
							goto IL_01BA;
						}
						case 6:
						{
							if (num3 < 0)
							{
								num5 = 14;
								continue;
							}
							int num8 = num4 + w;
							num5 = 13;
							continue;
						}
						case 7:
							num6--;
							num5 = 4;
							continue;
						case 8:
							goto IL_01B8;
						case 9:
						{
							int num7;
							num = num7;
							num5 = 0;
							continue;
						}
						case 10:
						{
							int num8;
							if (num4 >= num8)
							{
								num5 = 2;
								continue;
							}
							int num7 = array[num4] & num2;
							if (true)
							{
							}
							num5 = 5;
							continue;
						}
						case 11:
							goto IL_014A;
						case 12:
							goto IL_01DE;
						case 13:
							goto IL_01DE;
						case 14:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01BA;
							}
							if (false)
							{
							}
							num6 = 30;
							num5 = 15;
							continue;
						case 15:
							goto IL_010B;
						}
						break;
						IL_010B:
						num5 = 1;
						continue;
						IL_014A:
						num5 = 6;
						continue;
						IL_01BA:
						num4++;
						num5 = 12;
						continue;
						IL_01DE:
						num5 = 10;
					}
				}
				IL_01B8:
				IL_0202:
				return 30 - num6;
			}
			}
		}

		// Token: 0x06006629 RID: 26153 RVA: 0x00521344 File Offset: 0x00520344
		private static int ᜁ(CBlkWTData A_0, MQCoder A_1, bool A_2, int A_3, int[] A_4, int[] A_5, int[] A_6, int[] A_7, int[] A_8, int[] A_9, int A_10, int A_11, int A_12)
		{
			switch (0)
			{
			default:
			{
				int num7;
				for (;;)
				{
					int num = 0;
					int scanw = A_0.scanw;
					int num2 = A_0.w + 2;
					int num3 = num2 * StdEntropyCoderOptions.STRIPE_HEIGHT / 2 - A_0.w;
					int num4 = scanw * StdEntropyCoderOptions.STRIPE_HEIGHT - A_0.w;
					int num5 = 1 << A_3;
					int[] array = (int[])A_0.Data;
					int num6 = (A_0.h + StdEntropyCoderOptions.STRIPE_HEIGHT - 1) / StdEntropyCoderOptions.STRIPE_HEIGHT;
					num7 = 0;
					int num8 = A_3 - 6;
					int num9 = 35;
					for (;;)
					{
						int num10;
						int num11;
						int num12;
						int num13;
						int num15;
						int num17;
						int num18;
						int num19;
						int num20;
						int num23;
						int num24;
						bool flag;
						int num25;
						int num26;
						int num29;
						int num30;
						switch (num9)
						{
						case 0:
							if (num10 < 0)
							{
								num9 = 2;
								continue;
							}
							num9 = 41;
							continue;
						case 1:
							goto IL_06E8;
						case 2:
							num9 = 17;
							continue;
						case 3:
							num11 = A_0.h - (num6 - 1) * StdEntropyCoderOptions.STRIPE_HEIGHT;
							goto IL_0ACA;
						case 4:
							goto IL_08AC;
						case 5:
							if (num8 > 0)
							{
								num9 = 55;
								continue;
							}
							num9 = 12;
							continue;
						case 6:
							goto IL_0AEA;
						case 7:
							A_4[num12 - num2] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝀ | StdEntropyCoder.\u173B;
							num9 = 34;
							continue;
						case 8:
							A_9[A_10] += A_9[A_11];
							num9 = 74;
							continue;
						case 9:
						{
							A_8[num] = A_6[num13 & 255];
							int num14 = (A_7[num++] = spr\u238D.ᜀ(array[num15] & num5, A_3));
							num9 = 60;
							continue;
						}
						case 10:
						{
							num15 += scanw;
							A_8[num] = A_6[spr\u238D.ᜀ(num13, 16) & 255];
							int num16 = (A_7[num++] = spr\u238D.ᜀ(array[num15] & num5, A_3));
							num9 = 47;
							continue;
						}
						case 11:
							num9 = 94;
							continue;
						case 12:
							num17 = 0;
							goto IL_11DF;
						case 13:
							num15 = num18 + (scanw << 1);
							num9 = 58;
							continue;
						case 14:
							goto IL_1184;
						case 15:
							if (A_2)
							{
								num9 = 26;
								continue;
							}
							A_9[A_10] = A_1.NumCodedBytes;
							num9 = 68;
							continue;
						case 16:
							num19 = 0;
							goto IL_08D1;
						case 17:
							if ((A_12 & StdEntropyCoderOptions.OPT_RESET_MQ) != 0)
							{
								num9 = 20;
								continue;
							}
							goto IL_0A2A;
						case 18:
							if (num20 >= 3)
							{
								num9 = 66;
								continue;
							}
							goto IL_07A5;
						case 19:
							if (num20 < 4)
							{
								num9 = 82;
								continue;
							}
							num9 = 77;
							continue;
						case 20:
							A_1.resetCtxts();
							num9 = 86;
							continue;
						case 21:
							if ((num13 & (StdEntropyCoder.\u1735 | StdEntropyCoder.\u1737)) == StdEntropyCoder.\u1737)
							{
								num9 = 78;
								continue;
							}
							goto IL_0FE6;
						case 22:
							num9 = 3;
							continue;
						case 23:
							goto IL_06B8;
						case 24:
							goto IL_07A5;
						case 25:
							goto IL_0C87;
						case 26:
							A_9[A_10] = A_1.terminate();
							num9 = 25;
							continue;
						case 27:
						{
							int num21 = spr\u238D.ᜀ(array[num15], 31);
							int num22 = StdEntropyCoder.ᜯ[spr\u238D.ᜀ(num13, StdEntropyCoder.ᝈ) & StdEntropyCoder.ᝉ];
							A_7[num] = num21 ^ spr\u238D.ᜀ(num22, 31);
							A_8[num++] = num22 & 15;
							A_4[num12 + num23] |= 8196;
							A_4[num12 + num24] |= 8200;
							num9 = 63;
							continue;
						}
						case 28:
						{
							int num21;
							if (num21 != 0)
							{
								num9 = 65;
								continue;
							}
							num13 |= 49152 | StdEntropyCoder.\u1737 | StdEntropyCoder.\u173F;
							A_4[num12 - num2] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝀ;
							A_4[num12 + 1] |= 8192 | StdEntropyCoder.\u1737 | 128 | StdEntropyCoder.ᝁ;
							A_4[num12 - 1] |= 8192 | StdEntropyCoder.\u1737 | 64 | StdEntropyCoder.ᝂ;
							num9 = 23;
							continue;
						}
						case 29:
							if (!flag)
							{
								num9 = 81;
								continue;
							}
							goto IL_0453;
						case 30:
						{
							int num21;
							if (num21 != 0)
							{
								num9 = 84;
								continue;
							}
							num13 |= 49152 | StdEntropyCoder.\u1737 | StdEntropyCoder.\u173F;
							num9 = 57;
							continue;
						}
						case 31:
							num11 = StdEntropyCoderOptions.STRIPE_HEIGHT;
							goto IL_0ACA;
						case 32:
							A_1.codeSymbols(A_7, A_8, num);
							num10--;
							num18 += num4;
							num25 += num3;
							num9 = 40;
							continue;
						case 33:
							goto IL_0FFD;
						case 34:
							goto IL_07F8;
						case 35:
							if (num8 < 0)
							{
								num9 = 11;
								continue;
							}
							num9 = 16;
							continue;
						case 36:
							goto IL_033A;
						case 37:
							A_4[num12] = num13;
							num9 = 24;
							continue;
						case 38:
							num13 |= StdEntropyCoder.\u1735 | StdEntropyCoder.\u1736 | 8192 | 16 | 512;
							A_4[num12 + num2] |= 9248;
							A_4[num12 + 1] |= 8192 | StdEntropyCoder.\u1737 | 2 | StdEntropyCoder.\u173D | StdEntropyCoder.\u1738;
							A_4[num12 - 1] |= 8192 | StdEntropyCoder.\u1737 | 1 | StdEntropyCoder.\u173E | StdEntropyCoder.\u1739;
							num9 = 33;
							continue;
						case 39:
							goto IL_0913;
						case 40:
							goto IL_0B8B;
						case 41:
							if (num10 == 0)
							{
								num9 = 22;
								continue;
							}
							num9 = 31;
							continue;
						case 42:
							goto IL_0FFD;
						case 43:
							if (num20 < 2)
							{
								num9 = 37;
								continue;
							}
							num9 = 21;
							continue;
						case 44:
							goto IL_0B4B;
						case 45:
							goto IL_07A5;
						case 46:
							goto IL_0B1B;
						case 47:
						{
							int num16;
							if (num16 != 0)
							{
								num9 = 72;
								continue;
							}
							num13 |= StdEntropyCoder.\u1736;
							num9 = 6;
							continue;
						}
						case 48:
							num13 |= StdEntropyCoder.\u1735 | StdEntropyCoder.\u1736 | 8192 | 16 | 512;
							A_4[num12 + num2] |= 9248;
							A_4[num12 + 1] |= 8192 | StdEntropyCoder.\u1737 | 2 | StdEntropyCoder.\u173D | StdEntropyCoder.\u1738;
							A_4[num12 - 1] |= 8192 | StdEntropyCoder.\u1737 | 1 | StdEntropyCoder.\u173E | StdEntropyCoder.\u1739;
							num9 = 67;
							continue;
						case 49:
							goto IL_06B8;
						case 50:
							goto IL_0913;
						case 51:
							goto IL_033A;
						case 52:
							goto IL_0AEA;
						case 53:
							goto IL_1229;
						case 54:
							if (num18 >= num26)
							{
								num9 = 32;
								continue;
							}
							num12 = num25;
							num13 = A_4[num12];
							num9 = 75;
							continue;
						case 55:
							num9 = 89;
							continue;
						case 56:
							num15 = num18;
							num9 = 70;
							continue;
						case 57:
							if (!flag)
							{
								num9 = 71;
								continue;
							}
							goto IL_06E8;
						case 58:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_1229;
							default:
								if (false)
								{
								}
								if ((num13 & 40960) == 8192)
								{
									num9 = 83;
									continue;
								}
								goto IL_0B4B;
							}
							break;
						case 59:
							if ((~(num13 != 0) & (num13 << 2) & StdEntropyCoder.ᝅ) != 0)
							{
								num9 = 13;
								continue;
							}
							goto IL_07A5;
						case 60:
						{
							int num14;
							if (num14 != 0)
							{
								num9 = 76;
								continue;
							}
							num13 |= 16384;
							num9 = 50;
							continue;
						}
						case 61:
						{
							int num27;
							if (num27 != 0)
							{
								num9 = 27;
								continue;
							}
							num13 |= StdEntropyCoder.\u1736;
							num9 = 90;
							continue;
						}
						case 62:
							A_1.finishLengthCalculation(A_9, A_10);
							num9 = 88;
							continue;
						case 63:
						{
							int num21;
							if (num21 != 0)
							{
								num9 = 38;
								continue;
							}
							num13 |= StdEntropyCoder.\u1735 | StdEntropyCoder.\u1736 | 8192 | 16;
							A_4[num12 + num2] |= 8224;
							A_4[num12 + 1] |= 8192 | StdEntropyCoder.\u1737 | 2 | StdEntropyCoder.\u173D;
							A_4[num12 - 1] |= 8192 | StdEntropyCoder.\u1737 | 1 | StdEntropyCoder.\u173E;
							num9 = 42;
							continue;
						}
						case 64:
						{
							int num28;
							if (num28 != 0)
							{
								num9 = 73;
								continue;
							}
							num13 |= 16384;
							num9 = 79;
							continue;
						}
						case 65:
							num13 |= 49152 | StdEntropyCoder.\u1737 | StdEntropyCoder.\u173F | StdEntropyCoder.\u173A;
							A_4[num12 - num2] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝀ | StdEntropyCoder.\u173B;
							A_4[num12 + 1] |= 8192 | StdEntropyCoder.\u1737 | 128 | 4096 | StdEntropyCoder.ᝁ;
							A_4[num12 - 1] |= 8192 | StdEntropyCoder.\u1737 | 64 | 2048 | StdEntropyCoder.ᝂ;
							num9 = 49;
							continue;
						case 66:
							num12 += num2;
							num13 = A_4[num12];
							num9 = 59;
							continue;
						case 67:
							goto IL_1184;
						case 68:
							goto IL_0C87;
						case 69:
							goto IL_0FE6;
						case 70:
							if ((num13 & 40960) == 8192)
							{
								num9 = 9;
								continue;
							}
							goto IL_0913;
						case 71:
							A_4[num12 - num2] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝀ;
							num9 = 1;
							continue;
						case 72:
						{
							int num21 = spr\u238D.ᜀ(array[num15], 31);
							int num22 = StdEntropyCoder.ᜯ[spr\u238D.ᜀ(num13, StdEntropyCoder.ᝈ) & StdEntropyCoder.ᝉ];
							A_7[num] = num21 ^ spr\u238D.ᜀ(num22, 31);
							A_8[num++] = num22 & 15;
							A_4[num12 + num23] |= 8196;
							A_4[num12 + num24] |= 8200;
							num9 = 91;
							continue;
						}
						case 73:
						{
							int num21 = spr\u238D.ᜀ(array[num15], 31);
							int num22 = StdEntropyCoder.ᜯ[spr\u238D.ᜀ(num13, 4) & StdEntropyCoder.ᝉ];
							A_7[num] = num21 ^ spr\u238D.ᜀ(num22, 31);
							A_8[num++] = num22 & 15;
							A_4[num12 + num29] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝄ;
							A_4[num12 + num30] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝃ;
							num9 = 28;
							continue;
						}
						case 74:
							goto IL_04A1;
						case 75:
							if ((~(num13 != 0) & (num13 << 2) & StdEntropyCoder.ᝅ) != 0)
							{
								num9 = 56;
								continue;
							}
							goto IL_08AC;
						case 76:
						{
							int num21 = spr\u238D.ᜀ(array[num15], 31);
							int num22 = StdEntropyCoder.ᜯ[spr\u238D.ᜀ(num13, 4) & StdEntropyCoder.ᝉ];
							A_7[num] = num21 ^ spr\u238D.ᜀ(num22, 31);
							A_8[num++] = num22 & 15;
							num9 = 29;
							continue;
						}
						case 77:
							if ((num13 & (StdEntropyCoder.\u1735 | StdEntropyCoder.\u1737)) == StdEntropyCoder.\u1737)
							{
								num9 = 10;
								continue;
							}
							goto IL_0AEA;
						case 78:
						{
							num15 += scanw;
							A_8[num] = A_6[spr\u238D.ᜀ(num13, 16) & 255];
							int num27 = (A_7[num++] = spr\u238D.ᜀ(array[num15] & num5, A_3));
							num9 = 61;
							continue;
						}
						case 79:
							goto IL_0B4B;
						case 80:
							if (A_11 >= 0)
							{
								num9 = 8;
								continue;
							}
							goto IL_04A1;
						case 81:
							A_4[num12 + num29] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝄ;
							A_4[num12 + num30] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝃ;
							num9 = 93;
							continue;
						case 82:
							A_4[num12] = num13;
							num9 = 92;
							continue;
						case 83:
						{
							A_8[num] = A_6[num13 & 255];
							int num28 = (A_7[num++] = spr\u238D.ᜀ(array[num15] & num5, A_3));
							num9 = 64;
							continue;
						}
						case 84:
							num13 |= 49152 | StdEntropyCoder.\u1737 | StdEntropyCoder.\u173F | StdEntropyCoder.\u173A;
							num9 = 95;
							continue;
						case 85:
							goto IL_0B1B;
						case 86:
							goto IL_0A2A;
						case 87:
							if (A_2)
							{
								num9 = 62;
								continue;
							}
							return num7;
						case 88:
							return num7;
						case 89:
							num17 = num8;
							goto IL_11DF;
						case 90:
							goto IL_0FE6;
						case 91:
						{
							int num21;
							if (num21 != 0)
							{
								num9 = 48;
								continue;
							}
							num13 |= StdEntropyCoder.\u1735 | StdEntropyCoder.\u1736 | 8192 | 16;
							A_4[num12 + num2] |= 8224;
							A_4[num12 + 1] |= 8192 | StdEntropyCoder.\u1737 | 2 | StdEntropyCoder.\u173D;
							A_4[num12 - 1] |= 8192 | StdEntropyCoder.\u1737 | 1 | StdEntropyCoder.\u173E;
							num9 = 14;
							continue;
						}
						case 92:
							goto IL_07A5;
						case 93:
							goto IL_0453;
						case 94:
							num19 = -num8;
							goto IL_08D1;
						case 95:
							if (!flag)
							{
								num9 = 7;
								continue;
							}
							goto IL_07F8;
						}
						break;
						IL_033A:
						num9 = 54;
						continue;
						IL_0453:
						num9 = 30;
						continue;
						IL_04A1:
						num9 = 87;
						continue;
						IL_06B8:
						int num32;
						int num33;
						int num31 = array[num15] >> num32 << num33;
						num7 += A_5[num31 & 63];
						num9 = 44;
						continue;
						IL_06E8:
						A_4[num12 + 1] |= 8192 | StdEntropyCoder.\u1737 | 128 | StdEntropyCoder.ᝁ;
						A_4[num12 - 1] |= 8192 | StdEntropyCoder.\u1737 | 64 | StdEntropyCoder.ᝂ;
						num9 = 46;
						continue;
						IL_07A5:
						num18++;
						num25++;
						num9 = 36;
						continue;
						IL_07F8:
						A_4[num12 + 1] |= 8192 | StdEntropyCoder.\u1737 | 128 | 4096 | StdEntropyCoder.ᝁ;
						A_4[num12 - 1] |= 8192 | StdEntropyCoder.\u1737 | 64 | 2048 | StdEntropyCoder.ᝂ;
						num9 = 85;
						continue;
						IL_08AC:
						num9 = 18;
						continue;
						IL_08D1:
						num33 = num19;
						num9 = 5;
						continue;
						IL_0913:
						num9 = 43;
						continue;
						IL_0A2A:
						num9 = 15;
						continue;
						IL_0ACA:
						num20 = num11;
						num26 = num18 + A_0.w;
						num = 0;
						num9 = 51;
						continue;
						IL_0AEA:
						A_4[num12] = num13;
						if (true)
						{
						}
						num9 = 45;
						continue;
						IL_0B1B:
						num31 = array[num15] >> num32 << num33;
						num7 += A_5[num31 & 63];
						num9 = 39;
						continue;
						IL_0B4B:
						num9 = 19;
						continue;
						IL_0B8B:
						num9 = 0;
						continue;
						IL_1229:
						goto IL_0B8B;
						IL_0C87:
						num9 = 80;
						continue;
						IL_0FE6:
						A_4[num12] = num13;
						num9 = 4;
						continue;
						IL_0FFD:
						num31 = array[num15] >> num32 << num33;
						num7 += A_5[num31 & 63];
						num9 = 69;
						continue;
						IL_1184:
						num31 = array[num15] >> num32 << num33;
						num7 += A_5[num31 & 63];
						num9 = 52;
						continue;
						IL_11DF:
						num32 = num17;
						flag = (A_12 & StdEntropyCoderOptions.OPT_VERT_STR_CAUSAL) != 0;
						num29 = -num2 - 1;
						num30 = -num2 + 1;
						num24 = num2 + 1;
						num23 = num2 - 1;
						num18 = A_0.offset;
						num25 = num2 + 1;
						num10 = num6 - 1;
						num9 = 53;
					}
				}
				return num7;
			}
			}
		}

		// Token: 0x0600662A RID: 26154 RVA: 0x00522594 File Offset: 0x00521594
		private static int ᜁ(CBlkWTData A_0, spr\u2166 A_1, bool A_2, int A_3, int[] A_4, int[] A_5, int[] A_6, int A_7, int A_8, int A_9)
		{
			switch (0)
			{
			default:
			{
				int num7;
				for (;;)
				{
					int num = 0;
					int scanw = A_0.scanw;
					int num2 = A_0.w + 2;
					int num3 = num2 * StdEntropyCoderOptions.STRIPE_HEIGHT / 2 - A_0.w;
					int num4 = scanw * StdEntropyCoderOptions.STRIPE_HEIGHT - A_0.w;
					int num5 = 1 << A_3;
					int[] array = (int[])A_0.Data;
					int num6 = (A_0.h + StdEntropyCoderOptions.STRIPE_HEIGHT - 1) / StdEntropyCoderOptions.STRIPE_HEIGHT;
					num7 = 0;
					int num8 = A_3 - 6;
					int num9 = 55;
					for (;;)
					{
						int num10;
						int num11;
						int num13;
						int num14;
						int num15;
						int num16;
						int num17;
						int num18;
						int num19;
						int num20;
						int num21;
						int num22;
						int num23;
						bool flag;
						int num24;
						int num25;
						switch (num9)
						{
						case 0:
							A_6[A_7] = A_1.ᜂ();
							num9 = 7;
							continue;
						case 1:
							num10 |= StdEntropyCoder.\u1735 | StdEntropyCoder.\u1736 | 8192 | 16 | 512;
							A_4[num11 + num2] |= 9248;
							A_4[num11 + 1] |= 8192 | StdEntropyCoder.\u1737 | 2 | StdEntropyCoder.\u173D | StdEntropyCoder.\u1738;
							A_4[num11 - 1] |= 8192 | StdEntropyCoder.\u1737 | 1 | StdEntropyCoder.\u173E | StdEntropyCoder.\u1739;
							num9 = 36;
							continue;
						case 2:
						{
							int num12;
							if (num12 != 0)
							{
								num9 = 10;
								continue;
							}
							num10 |= 49152 | StdEntropyCoder.\u1737 | StdEntropyCoder.\u173F;
							num9 = 48;
							continue;
						}
						case 3:
							A_4[num11 - num2] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝀ;
							num9 = 82;
							continue;
						case 4:
							goto IL_1081;
						case 5:
							num10 |= StdEntropyCoder.\u1735 | StdEntropyCoder.\u1736 | 8192 | 16 | 512;
							A_4[num11 + num2] |= 9248;
							A_4[num11 + 1] |= 8192 | StdEntropyCoder.\u1737 | 2 | StdEntropyCoder.\u173D | StdEntropyCoder.\u1738;
							A_4[num11 - 1] |= 8192 | StdEntropyCoder.\u1737 | 1 | StdEntropyCoder.\u173E | StdEntropyCoder.\u1739;
							num9 = 71;
							continue;
						case 6:
							if (A_8 >= 0)
							{
								num9 = 12;
								continue;
							}
							return num7;
						case 7:
							goto IL_03BE;
						case 8:
							if (num13 >= num14)
							{
								num9 = 40;
								continue;
							}
							num11 = num15;
							num10 = A_4[num11];
							num9 = 53;
							continue;
						case 9:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_020E;
							default:
							{
								if (false)
								{
								}
								int num12;
								if (num12 != 0)
								{
									num9 = 80;
									continue;
								}
								num10 |= StdEntropyCoder.\u1736;
								num9 = 30;
								continue;
							}
							}
							break;
						case 10:
							num10 |= 49152 | StdEntropyCoder.\u1737 | StdEntropyCoder.\u173F | StdEntropyCoder.\u173A;
							num9 = 56;
							continue;
						case 11:
							if (num8 > 0)
							{
								num9 = 59;
								continue;
							}
							num9 = 28;
							continue;
						case 12:
							A_6[A_7] += A_6[A_8];
							num9 = 27;
							continue;
						case 13:
							num16 = num13 + (scanw << 1);
							num9 = 42;
							continue;
						case 14:
							if ((num10 & (StdEntropyCoder.\u1735 | StdEntropyCoder.\u1737)) == StdEntropyCoder.\u1737)
							{
								num9 = 26;
								continue;
							}
							goto IL_0C02;
						case 15:
							A_4[num11 + num17] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝄ;
							A_4[num11 + num18] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝃ;
							num9 = 88;
							continue;
						case 16:
							num19 = -num8;
							goto IL_082F;
						case 17:
							num20 = num8;
							goto IL_0E62;
						case 18:
							if (num21 < 4)
							{
								num9 = 72;
								continue;
							}
							num9 = 14;
							continue;
						case 19:
							goto IL_0321;
						case 20:
						{
							int num12 = spr\u238D.ᜀ(array[num16] & num5, A_3);
							A_1.ᜀ(num12);
							num++;
							num9 = 52;
							continue;
						}
						case 21:
							if ((num10 & (StdEntropyCoder.\u1735 | StdEntropyCoder.\u1737)) == StdEntropyCoder.\u1737)
							{
								num9 = 37;
								continue;
							}
							goto IL_0FE3;
						case 22:
							goto IL_058D;
						case 23:
						{
							int num12;
							if (num12 != 0)
							{
								num9 = 68;
								continue;
							}
							num10 |= StdEntropyCoder.\u1736;
							num9 = 89;
							continue;
						}
						case 24:
							if (num21 >= 3)
							{
								num9 = 69;
								continue;
							}
							goto IL_0949;
						case 25:
							goto IL_020E;
						case 26:
						{
							num16 += scanw;
							int num12 = spr\u238D.ᜀ(array[num16] & num5, A_3);
							A_1.ᜀ(num12);
							num++;
							num9 = 23;
							continue;
						}
						case 27:
							return num7;
						case 28:
							num20 = 0;
							goto IL_0E62;
						case 29:
							num16 = num13;
							num9 = 32;
							continue;
						case 30:
							goto IL_0FE3;
						case 31:
							goto IL_02B4;
						case 32:
							if ((num10 & 40960) == 8192)
							{
								num9 = 20;
								continue;
							}
							goto IL_058D;
						case 33:
							num22 = A_0.h - (num6 - 1) * StdEntropyCoderOptions.STRIPE_HEIGHT;
							goto IL_045D;
						case 34:
							goto IL_0346;
						case 35:
							goto IL_058D;
						case 36:
							goto IL_0856;
						case 37:
						{
							num16 += scanw;
							int num12 = spr\u238D.ᜀ(array[num16] & num5, A_3);
							A_1.ᜀ(num12);
							num++;
							num9 = 9;
							continue;
						}
						case 38:
							num9 = 50;
							continue;
						case 39:
							goto IL_0856;
						case 40:
							num23--;
							num13 += num4;
							num15 += num3;
							num9 = 19;
							continue;
						case 41:
							goto IL_0FE3;
						case 42:
							if ((num10 & 40960) == 8192)
							{
								num9 = 81;
								continue;
							}
							goto IL_0213;
						case 43:
							goto IL_0949;
						case 44:
							num19 = 0;
							goto IL_082F;
						case 45:
							if (!flag)
							{
								num9 = 15;
								continue;
							}
							goto IL_0375;
						case 46:
							if (num23 == 0)
							{
								num9 = 60;
								continue;
							}
							num9 = 86;
							continue;
						case 47:
							goto IL_0399;
						case 48:
							if (!flag)
							{
								num9 = 3;
								continue;
							}
							goto IL_0A83;
						case 49:
							goto IL_0949;
						case 50:
							if (A_2)
							{
								num9 = 0;
								continue;
							}
							A_6[A_7] = A_1.ᜁ();
							num9 = 63;
							continue;
						case 51:
							goto IL_0C02;
						case 52:
						{
							int num12;
							if (num12 != 0)
							{
								num9 = 78;
								continue;
							}
							num10 |= 16384;
							num9 = 22;
							continue;
						}
						case 53:
							if ((~(num10 != 0) & (num10 << 2) & StdEntropyCoder.ᝅ) != 0)
							{
								num9 = 29;
								continue;
							}
							goto IL_0346;
						case 54:
							goto IL_0712;
						case 55:
							if (num8 < 0)
							{
								num9 = 25;
								continue;
							}
							num9 = 44;
							continue;
						case 56:
							if (!flag)
							{
								num9 = 66;
								continue;
							}
							goto IL_0712;
						case 57:
							goto IL_0213;
						case 58:
						{
							int num12 = spr\u238D.ᜀ(array[num16], 31);
							A_1.ᜀ(num12);
							num++;
							A_4[num11 + num17] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝄ;
							A_4[num11 + num18] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝃ;
							num9 = 83;
							continue;
						}
						case 59:
							num9 = 17;
							continue;
						case 60:
							num9 = 33;
							continue;
						case 61:
							if (num23 < 0)
							{
								num9 = 38;
								continue;
							}
							num9 = 46;
							continue;
						case 62:
							goto IL_1081;
						case 63:
							goto IL_03BE;
						case 64:
						{
							int num12;
							if (num12 != 0)
							{
								num9 = 1;
								continue;
							}
							num10 |= StdEntropyCoder.\u1735 | StdEntropyCoder.\u1736 | 8192 | 16;
							A_4[num11 + num2] |= 8224;
							A_4[num11 + 1] |= 8192 | StdEntropyCoder.\u1737 | 2 | StdEntropyCoder.\u173D;
							A_4[num11 - 1] |= 8192 | StdEntropyCoder.\u1737 | 1 | StdEntropyCoder.\u173E;
							num9 = 39;
							continue;
						}
						case 65:
							goto IL_0399;
						case 66:
							A_4[num11 - num2] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝀ | StdEntropyCoder.\u173B;
							num9 = 54;
							continue;
						case 67:
							goto IL_0FFA;
						case 68:
						{
							int num12 = spr\u238D.ᜀ(array[num16], 31);
							A_1.ᜀ(num12);
							num++;
							A_4[num11 + num24] |= 8196;
							A_4[num11 + num25] |= 8200;
							num9 = 73;
							continue;
						}
						case 69:
							num11 += num2;
							num10 = A_4[num11];
							num9 = 75;
							continue;
						case 70:
							goto IL_0321;
						case 71:
							goto IL_02B4;
						case 72:
							A_4[num11] = num10;
							num9 = 49;
							continue;
						case 73:
						{
							int num12;
							if (num12 != 0)
							{
								num9 = 5;
								continue;
							}
							num10 |= StdEntropyCoder.\u1735 | StdEntropyCoder.\u1736 | 8192 | 16;
							A_4[num11 + num2] |= 8224;
							A_4[num11 + 1] |= 8192 | StdEntropyCoder.\u1737 | 2 | StdEntropyCoder.\u173D;
							A_4[num11 - 1] |= 8192 | StdEntropyCoder.\u1737 | 1 | StdEntropyCoder.\u173E;
							num9 = 31;
							continue;
						}
						case 74:
							num10 |= 49152 | StdEntropyCoder.\u1737 | StdEntropyCoder.\u173F | StdEntropyCoder.\u173A;
							A_4[num11 - num2] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝀ | StdEntropyCoder.\u173B;
							A_4[num11 + 1] |= 8192 | StdEntropyCoder.\u1737 | 128 | 4096 | StdEntropyCoder.ᝁ;
							A_4[num11 - 1] |= 8192 | StdEntropyCoder.\u1737 | 64 | 2048 | StdEntropyCoder.ᝂ;
							num9 = 62;
							continue;
						case 75:
							if ((~(num10 != 0) & (num10 << 2) & StdEntropyCoder.ᝅ) != 0)
							{
								num9 = 13;
								continue;
							}
							goto IL_0949;
						case 76:
							A_4[num11] = num10;
							num9 = 77;
							continue;
						case 77:
							goto IL_0949;
						case 78:
						{
							int num12 = spr\u238D.ᜀ(array[num16], 31);
							A_1.ᜀ(num12);
							num++;
							num9 = 45;
							continue;
						}
						case 79:
							if (num21 < 2)
							{
								num9 = 76;
								continue;
							}
							num9 = 21;
							continue;
						case 80:
						{
							int num12 = spr\u238D.ᜀ(array[num16], 31);
							A_1.ᜀ(num12);
							num++;
							A_4[num11 + num24] |= 8196;
							A_4[num11 + num25] |= 8200;
							num9 = 64;
							continue;
						}
						case 81:
						{
							int num12 = spr\u238D.ᜀ(array[num16] & num5, A_3);
							A_1.ᜀ(num12);
							num++;
							num9 = 84;
							continue;
						}
						case 82:
							goto IL_0A83;
						case 83:
						{
							int num12;
							if (num12 != 0)
							{
								num9 = 74;
								continue;
							}
							num10 |= 49152 | StdEntropyCoder.\u1737 | StdEntropyCoder.\u173F;
							A_4[num11 - num2] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝀ;
							A_4[num11 + 1] |= 8192 | StdEntropyCoder.\u1737 | 128 | StdEntropyCoder.ᝁ;
							A_4[num11 - 1] |= 8192 | StdEntropyCoder.\u1737 | 64 | StdEntropyCoder.ᝂ;
							num9 = 4;
							continue;
						}
						case 84:
						{
							int num12;
							if (num12 != 0)
							{
								num9 = 58;
								continue;
							}
							num10 |= 16384;
							num9 = 87;
							continue;
						}
						case 85:
							goto IL_0FFA;
						case 86:
							num22 = StdEntropyCoderOptions.STRIPE_HEIGHT;
							goto IL_045D;
						case 87:
							goto IL_0213;
						case 88:
							goto IL_0375;
						case 89:
							goto IL_0C02;
						}
						break;
						IL_020E:
						num9 = 16;
						continue;
						IL_0213:
						num9 = 18;
						continue;
						IL_02B4:
						int num27;
						int num28;
						int num26 = array[num16] >> num27 << num28;
						num7 += A_5[num26 & 63];
						num9 = 51;
						continue;
						IL_0321:
						num9 = 61;
						continue;
						IL_0346:
						num9 = 24;
						continue;
						IL_0375:
						num9 = 2;
						continue;
						IL_0399:
						num9 = 8;
						continue;
						IL_03BE:
						num9 = 6;
						continue;
						IL_045D:
						num21 = num22;
						num14 = num13 + A_0.w;
						if (true)
						{
						}
						num9 = 47;
						continue;
						IL_058D:
						num9 = 79;
						continue;
						IL_0712:
						A_4[num11 + 1] |= 8192 | StdEntropyCoder.\u1737 | 128 | 4096 | StdEntropyCoder.ᝁ;
						A_4[num11 - 1] |= 8192 | StdEntropyCoder.\u1737 | 64 | 2048 | StdEntropyCoder.ᝂ;
						num9 = 67;
						continue;
						IL_082F:
						num28 = num19;
						num9 = 11;
						continue;
						IL_0856:
						num26 = array[num16] >> num27 << num28;
						num7 += A_5[num26 & 63];
						num9 = 41;
						continue;
						IL_0949:
						num13++;
						num15++;
						num9 = 65;
						continue;
						IL_0A83:
						A_4[num11 + 1] |= 8192 | StdEntropyCoder.\u1737 | 128 | StdEntropyCoder.ᝁ;
						A_4[num11 - 1] |= 8192 | StdEntropyCoder.\u1737 | 64 | StdEntropyCoder.ᝂ;
						num9 = 85;
						continue;
						IL_0C02:
						A_4[num11] = num10;
						num9 = 43;
						continue;
						IL_0E62:
						num27 = num20;
						flag = (A_9 & StdEntropyCoderOptions.OPT_VERT_STR_CAUSAL) != 0;
						num17 = -num2 - 1;
						num18 = -num2 + 1;
						num25 = num2 + 1;
						num24 = num2 - 1;
						num13 = A_0.offset;
						num15 = num2 + 1;
						num23 = num6 - 1;
						num9 = 70;
						continue;
						IL_0FE3:
						A_4[num11] = num10;
						num9 = 34;
						continue;
						IL_0FFA:
						num26 = array[num16] >> num27 << num28;
						num7 += A_5[num26 & 63];
						num9 = 35;
						continue;
						IL_1081:
						num26 = array[num16] >> num27 << num28;
						num7 += A_5[num26 & 63];
						num9 = 57;
					}
				}
				return num7;
			}
			}
		}

		// Token: 0x0600662B RID: 26155 RVA: 0x00523654 File Offset: 0x00522654
		private static int ᜀ(CBlkWTData A_0, MQCoder A_1, bool A_2, int A_3, int[] A_4, int[] A_5, int[] A_6, int[] A_7, int[] A_8, int A_9, int A_10, int A_11)
		{
			switch (0)
			{
			default:
			{
				int num7;
				for (;;)
				{
					int num = 0;
					int scanw = A_0.scanw;
					int num2 = A_0.w + 2;
					int num3 = num2 * StdEntropyCoderOptions.STRIPE_HEIGHT / 2 - A_0.w;
					int num4 = scanw * StdEntropyCoderOptions.STRIPE_HEIGHT - A_0.w;
					int num5 = 1 << A_3;
					int[] array = (int[])A_0.Data;
					int num6 = (A_0.h + StdEntropyCoderOptions.STRIPE_HEIGHT - 1) / StdEntropyCoderOptions.STRIPE_HEIGHT;
					num7 = 0;
					int num8 = A_3 - 6;
					int num9 = 53;
					for (;;)
					{
						int num11;
						int num13;
						int num14;
						int num15;
						int num16;
						int num17;
						int num18;
						int num19;
						int num21;
						int num20;
						int num22;
						int num23;
						switch (num9)
						{
						case 0:
						{
							int num10;
							num10 += scanw;
							A_6[num] = spr\u238D.ᜀ(array[num10] & num5, A_3);
							A_7[num++] = StdEntropyCoder.ᜰ[spr\u238D.ᜀ(num11, 16) & StdEntropyCoder.ᝊ];
							num11 |= StdEntropyCoder.\u173C;
							int num12 = array[num10] >> num13 << num14;
							num7 += A_5[num12 & 127];
							num9 = 13;
							continue;
						}
						case 1:
							A_8[A_9] += A_8[A_10];
							num9 = 32;
							continue;
						case 2:
							if (num > 0)
							{
								num9 = 60;
								continue;
							}
							goto IL_0500;
						case 3:
							goto IL_0500;
						case 4:
							if (A_10 >= 0)
							{
								num9 = 1;
								continue;
							}
							goto IL_0619;
						case 5:
							num9 = 19;
							continue;
						case 6:
							goto IL_0725;
						case 7:
							if (num15 < 0)
							{
								num9 = 10;
								continue;
							}
							num9 = 58;
							continue;
						case 8:
							goto IL_07B3;
						case 9:
						{
							int num10;
							num10 += scanw;
							A_6[num] = spr\u238D.ᜀ(array[num10] & num5, A_3);
							A_7[num++] = StdEntropyCoder.ᜰ[spr\u238D.ᜀ(num11, 16) & StdEntropyCoder.ᝊ];
							num11 |= StdEntropyCoder.\u173C;
							int num12 = array[num10] >> num13 << num14;
							num7 += A_5[num12 & 127];
							num9 = 39;
							continue;
						}
						case 10:
							num9 = 15;
							continue;
						case 11:
							if (num16 < 2)
							{
								num9 = 46;
								continue;
							}
							num9 = 48;
							continue;
						case 12:
							goto IL_024D;
						case 13:
							goto IL_0875;
						case 14:
							return num7;
						case 15:
							if ((A_11 & StdEntropyCoderOptions.OPT_RESET_MQ) != 0)
							{
								num9 = 26;
								continue;
							}
							goto IL_02E4;
						case 16:
						{
							int num10;
							A_6[num] = spr\u238D.ᜀ(array[num10] & num5, A_3);
							A_7[num++] = StdEntropyCoder.ᜰ[num11 & StdEntropyCoder.ᝊ];
							num11 |= 256;
							int num12 = array[num10] >> num13 << num14;
							num7 += A_5[num12 & 127];
							num9 = 42;
							continue;
						}
						case 17:
							if (num8 > 0)
							{
								num9 = 5;
								continue;
							}
							num9 = 24;
							continue;
						case 18:
							goto IL_024D;
						case 19:
							num17 = num8;
							goto IL_04DB;
						case 20:
							goto IL_029E;
						case 21:
							if (num18 >= num19)
							{
								num9 = 38;
								continue;
							}
							num20 = num21;
							num11 = A_4[num20];
							num9 = 28;
							continue;
						case 22:
							if (A_2)
							{
								num9 = 50;
								continue;
							}
							A_8[A_9] = A_1.NumCodedBytes;
							num9 = 30;
							continue;
						case 23:
							goto IL_02E4;
						case 24:
							num17 = 0;
							goto IL_04DB;
						case 25:
						{
							int num10;
							A_6[num] = spr\u238D.ᜀ(array[num10] & num5, A_3);
							A_7[num++] = StdEntropyCoder.ᜰ[num11 & StdEntropyCoder.ᝊ];
							num11 |= 256;
							int num12 = array[num10] >> num13 << num14;
							num7 += A_5[num12 & 127];
							num9 = 20;
							continue;
						}
						case 26:
							A_1.resetCtxts();
							num9 = 23;
							continue;
						case 27:
							if ((spr\u238D.ᜀ(num11, 1) & ~(num11 != 0) & StdEntropyCoder.ᝆ) != 0)
							{
								num9 = 44;
								continue;
							}
							goto IL_024D;
						case 28:
							if ((spr\u238D.ᜀ(num11, 1) & ~(num11 != 0) & StdEntropyCoder.ᝆ) != 0)
							{
								num9 = 34;
								continue;
							}
							goto IL_0752;
						case 29:
							if (num16 < 4)
							{
								num9 = 41;
								continue;
							}
							num9 = 57;
							continue;
						case 30:
							goto IL_07EC;
						case 31:
							goto IL_07B3;
						case 32:
							goto IL_0619;
						case 33:
							goto IL_024D;
						case 34:
						{
							int num10 = num18;
							num9 = 54;
							continue;
						}
						case 35:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0772;
							default:
								if (false)
								{
								}
								num9 = 43;
								continue;
							}
							break;
						case 36:
							num22 = StdEntropyCoderOptions.STRIPE_HEIGHT;
							goto IL_043B;
						case 37:
							goto IL_07EC;
						case 38:
							num9 = 2;
							continue;
						case 39:
							goto IL_02CD;
						case 40:
							num22 = A_0.h - (num6 - 1) * StdEntropyCoderOptions.STRIPE_HEIGHT;
							goto IL_043B;
						case 41:
							A_4[num20] = num11;
							num9 = 12;
							continue;
						case 42:
							goto IL_05D2;
						case 43:
							num23 = -num8;
							goto IL_0654;
						case 44:
						{
							int num10 = num18 + (scanw << 1);
							num9 = 55;
							continue;
						}
						case 45:
							A_1.finishLengthCalculation(A_8, A_9);
							num9 = 14;
							continue;
						case 46:
							A_4[num20] = num11;
							num9 = 18;
							continue;
						case 47:
							if (A_2)
							{
								num9 = 45;
								continue;
							}
							return num7;
						case 48:
							if ((num11 & (StdEntropyCoder.\u1735 | StdEntropyCoder.\u1736)) == StdEntropyCoder.\u1735)
							{
								num9 = 9;
								continue;
							}
							goto IL_02CD;
						case 49:
							goto IL_0725;
						case 50:
							A_8[A_9] = A_1.terminate();
							num9 = 37;
							continue;
						case 51:
							num9 = 40;
							continue;
						case 52:
							goto IL_0752;
						case 53:
							if (num8 < 0)
							{
								num9 = 35;
								continue;
							}
							num9 = 56;
							continue;
						case 54:
							if ((num11 & 49152) == 32768)
							{
								num9 = 25;
								continue;
							}
							goto IL_029E;
						case 55:
							if ((num11 & 49152) == 32768)
							{
								num9 = 16;
								continue;
							}
							goto IL_05D2;
						case 56:
							num23 = 0;
							goto IL_0654;
						case 57:
							if ((A_4[num20] & (StdEntropyCoder.\u1735 | StdEntropyCoder.\u1736)) == StdEntropyCoder.\u1735)
							{
								num9 = 0;
								continue;
							}
							goto IL_0875;
						case 58:
							if (num15 == 0)
							{
								num9 = 51;
								continue;
							}
							num9 = 36;
							continue;
						case 59:
							goto IL_0772;
						case 60:
							A_1.codeSymbols(A_6, A_7, num);
							num9 = 3;
							continue;
						case 61:
							if (num16 >= 3)
							{
								num9 = 59;
								continue;
							}
							goto IL_024D;
						}
						break;
						IL_024D:
						num18++;
						num21++;
						num9 = 6;
						continue;
						IL_029E:
						num9 = 11;
						continue;
						IL_02CD:
						A_4[num20] = num11;
						num9 = 52;
						continue;
						IL_02E4:
						num9 = 22;
						continue;
						IL_043B:
						num16 = num22;
						num19 = num18 + A_0.w;
						num = 0;
						num9 = 49;
						continue;
						IL_04DB:
						num13 = num17;
						num18 = A_0.offset;
						num21 = num2 + 1;
						num15 = num6 - 1;
						num9 = 31;
						continue;
						IL_0500:
						num15--;
						num18 += num4;
						num21 += num3;
						num9 = 8;
						continue;
						IL_05D2:
						num9 = 29;
						continue;
						IL_0619:
						num9 = 47;
						continue;
						IL_0654:
						num14 = num23;
						num9 = 17;
						continue;
						IL_0725:
						if (true)
						{
						}
						num9 = 21;
						continue;
						IL_0752:
						num9 = 61;
						continue;
						IL_0772:
						num20 += num2;
						num11 = A_4[num20];
						num9 = 27;
						continue;
						IL_07B3:
						num9 = 7;
						continue;
						IL_07EC:
						num9 = 4;
						continue;
						IL_0875:
						A_4[num20] = num11;
						num9 = 33;
					}
				}
				return num7;
			}
			}
		}

		// Token: 0x0600662C RID: 26156 RVA: 0x00523EF0 File Offset: 0x00522EF0
		private static int ᜀ(CBlkWTData A_0, spr\u2166 A_1, bool A_2, int A_3, int[] A_4, int[] A_5, int[] A_6, int A_7, int A_8, int A_9)
		{
			switch (0)
			{
			default:
			{
				int num7;
				for (;;)
				{
					int num = 0;
					int scanw = A_0.scanw;
					int num2 = A_0.w + 2;
					int num3 = num2 * StdEntropyCoderOptions.STRIPE_HEIGHT / 2 - A_0.w;
					int num4 = scanw * StdEntropyCoderOptions.STRIPE_HEIGHT - A_0.w;
					int num5 = 1 << A_3;
					int[] array = (int[])A_0.Data;
					int num6 = (A_0.h + StdEntropyCoderOptions.STRIPE_HEIGHT - 1) / StdEntropyCoderOptions.STRIPE_HEIGHT;
					num7 = 0;
					int num8 = A_3 - 6;
					int num9 = 37;
					for (;;)
					{
						int num11;
						int num13;
						int num14;
						int num15;
						int num16;
						int num18;
						int num20;
						int num21;
						int num22;
						int num23;
						switch (num9)
						{
						case 0:
							goto IL_0438;
						case 1:
							A_6[A_7] = A_1.ᜂ();
							num9 = 14;
							continue;
						case 2:
						{
							int num10 = num11 + (scanw << 1);
							num9 = 28;
							continue;
						}
						case 3:
						{
							int num12;
							if ((spr\u238D.ᜀ(num12, 1) & ~(num12 != 0) & StdEntropyCoder.ᝆ) != 0)
							{
								num9 = 2;
								continue;
							}
							goto IL_0647;
						}
						case 4:
							if (num13 >= 2)
							{
								num9 = 48;
								continue;
							}
							goto IL_0647;
						case 5:
							goto IL_045D;
						case 6:
							if (true)
							{
							}
							num9 = 36;
							continue;
						case 7:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0404;
							default:
								if (false)
								{
								}
								num9 = 29;
								continue;
							}
							break;
						case 8:
						{
							int num10 = num11;
							num9 = 21;
							continue;
						}
						case 9:
							if (num14 < 0)
							{
								num9 = 7;
								continue;
							}
							num9 = 11;
							continue;
						case 10:
							if (A_8 >= 0)
							{
								num9 = 24;
								continue;
							}
							return num7;
						case 11:
							if (num14 == 0)
							{
								num9 = 44;
								continue;
							}
							num9 = 15;
							continue;
						case 12:
							num9 = 38;
							continue;
						case 13:
							goto IL_0232;
						case 14:
							goto IL_0693;
						case 15:
							num15 = StdEntropyCoderOptions.STRIPE_HEIGHT;
							goto IL_03F8;
						case 16:
						{
							if (num11 >= num16)
							{
								num9 = 17;
								continue;
							}
							int num17 = num18;
							int num12 = A_4[num17];
							num9 = 45;
							continue;
						}
						case 17:
							num14--;
							num11 += num4;
							num18 += num3;
							num9 = 13;
							continue;
						case 18:
							goto IL_0613;
						case 19:
							goto IL_0438;
						case 20:
						{
							int num10;
							A_1.ᜀ(spr\u238D.ᜀ(array[num10] & num5, A_3));
							num++;
							int num19 = array[num10] >> num20 << num21;
							num7 += A_5[num19 & 127];
							num9 = 18;
							continue;
						}
						case 21:
						{
							int num12;
							if ((num12 & 49152) == 32768)
							{
								num9 = 39;
								continue;
							}
							goto IL_045D;
						}
						case 22:
							if (num13 >= 3)
							{
								num9 = 32;
								continue;
							}
							goto IL_0647;
						case 23:
							num22 = 0;
							goto IL_059E;
						case 24:
							A_6[A_7] += A_6[A_8];
							num9 = 30;
							continue;
						case 25:
							num9 = 33;
							continue;
						case 26:
						{
							int num10;
							num10 += scanw;
							A_1.ᜀ(spr\u238D.ᜀ(array[num10] & num5, A_3));
							num++;
							int num19 = array[num10] >> num20 << num21;
							num7 += A_5[num19 & 127];
							num9 = 31;
							continue;
						}
						case 27:
						{
							int num12;
							if ((num12 & (StdEntropyCoder.\u1735 | StdEntropyCoder.\u1736)) == StdEntropyCoder.\u1735)
							{
								num9 = 26;
								continue;
							}
							goto IL_02D9;
						}
						case 28:
						{
							int num12;
							if ((num12 & 49152) == 32768)
							{
								num9 = 20;
								continue;
							}
							goto IL_0613;
						}
						case 29:
							if (A_2)
							{
								num9 = 1;
								continue;
							}
							A_6[A_7] = A_1.ᜁ();
							num9 = 41;
							continue;
						case 30:
							return num7;
						case 31:
							goto IL_02D9;
						case 32:
						{
							int num17;
							num17 += num2;
							int num12 = A_4[num17];
							num9 = 3;
							continue;
						}
						case 33:
						{
							int num17;
							if ((A_4[num17] & (StdEntropyCoder.\u1735 | StdEntropyCoder.\u1736)) == StdEntropyCoder.\u1735)
							{
								num9 = 34;
								continue;
							}
							goto IL_0647;
						}
						case 34:
						{
							int num10;
							num10 += scanw;
							A_1.ᜀ(spr\u238D.ᜀ(array[num10] & num5, A_3));
							num++;
							int num19 = array[num10] >> num20 << num21;
							num7 += A_5[num19 & 127];
							num9 = 43;
							continue;
						}
						case 35:
							num15 = A_0.h - (num6 - 1) * StdEntropyCoderOptions.STRIPE_HEIGHT;
							goto IL_03F8;
						case 36:
							num22 = -num8;
							goto IL_059E;
						case 37:
							if (num8 < 0)
							{
								num9 = 6;
								continue;
							}
							num9 = 23;
							continue;
						case 38:
							num23 = num8;
							goto IL_03C4;
						case 39:
						{
							int num10;
							A_1.ᜀ(spr\u238D.ᜀ(array[num10] & num5, A_3));
							num++;
							int num19 = array[num10] >> num20 << num21;
							num7 += A_5[num19 & 127];
							num9 = 5;
							continue;
						}
						case 40:
							goto IL_0232;
						case 41:
							goto IL_0693;
						case 42:
							num23 = 0;
							goto IL_03C4;
						case 43:
							goto IL_0647;
						case 44:
							num9 = 35;
							continue;
						case 45:
						{
							int num12;
							if ((spr\u238D.ᜀ(num12, 1) & ~(num12 != 0) & StdEntropyCoder.ᝆ) != 0)
							{
								num9 = 8;
								continue;
							}
							goto IL_02D9;
						}
						case 46:
							if (num8 > 0)
							{
								num9 = 12;
								continue;
							}
							num9 = 42;
							continue;
						case 47:
							if (num13 >= 4)
							{
								num9 = 25;
								continue;
							}
							goto IL_0647;
						case 48:
							num9 = 27;
							continue;
						}
						break;
						IL_0232:
						num9 = 9;
						continue;
						IL_02D9:
						num9 = 22;
						continue;
						IL_03C4:
						num20 = num23;
						num11 = A_0.offset;
						num18 = num2 + 1;
						num14 = num6 - 1;
						num9 = 40;
						continue;
						IL_0404:
						num9 = 0;
						continue;
						IL_03F8:
						num13 = num15;
						num16 = num11 + A_0.w;
						goto IL_0404;
						IL_0438:
						num9 = 16;
						continue;
						IL_045D:
						num9 = 4;
						continue;
						IL_059E:
						num21 = num22;
						num9 = 46;
						continue;
						IL_0613:
						num9 = 47;
						continue;
						IL_0647:
						num11++;
						num18++;
						num9 = 19;
						continue;
						IL_0693:
						num9 = 10;
					}
				}
				return num7;
			}
			}
		}

		// Token: 0x0600662D RID: 26157 RVA: 0x005245B4 File Offset: 0x005235B4
		private static int ᜀ(CBlkWTData A_0, MQCoder A_1, bool A_2, int A_3, int[] A_4, int[] A_5, int[] A_6, int[] A_7, int[] A_8, int[] A_9, int A_10, int A_11, int A_12)
		{
			switch (0)
			{
			default:
			{
				int num7;
				for (;;)
				{
					int num = 0;
					int scanw = A_0.scanw;
					int num2 = A_0.w + 2;
					int num3 = num2 * StdEntropyCoderOptions.STRIPE_HEIGHT / 2 - A_0.w;
					int num4 = scanw * StdEntropyCoderOptions.STRIPE_HEIGHT - A_0.w;
					int num5 = 1 << A_3;
					int[] array = (int[])A_0.Data;
					int num6 = (A_0.h + StdEntropyCoderOptions.STRIPE_HEIGHT - 1) / StdEntropyCoderOptions.STRIPE_HEIGHT;
					num7 = 0;
					int num8 = A_3 - 6;
					int num9 = 45;
					for (;;)
					{
						int num11;
						int num10;
						int num13;
						int num14;
						int num15;
						int num16;
						int num17;
						int num19;
						int num21;
						int num22;
						int num23;
						int num24;
						bool flag;
						int num25;
						int num26;
						int num28;
						int num30;
						int num31;
						switch (num9)
						{
						case 0:
						{
							num10 = spr\u238D.ᜀ(array[num11], 31);
							int num12 = StdEntropyCoder.ᜯ[spr\u238D.ᜀ(num13, 4) & StdEntropyCoder.ᝉ];
							A_7[num] = num10 ^ spr\u238D.ᜀ(num12, 31);
							A_8[num++] = num12 & 15;
							num9 = 143;
							continue;
						}
						case 1:
							goto IL_03EA;
						case 2:
							goto IL_1305;
						case 3:
							num14 = A_0.h - (num6 - 1) * StdEntropyCoderOptions.STRIPE_HEIGHT;
							goto IL_13A2;
						case 4:
							if (A_4[num15 + num2] == 0)
							{
								num9 = 91;
								continue;
							}
							goto IL_05A5;
						case 5:
							goto IL_0DEA;
						case 6:
						{
							num10 = spr\u238D.ᜀ(array[num11], 31);
							int num12 = StdEntropyCoder.ᜯ[spr\u238D.ᜀ(num13, StdEntropyCoder.ᝈ) & StdEntropyCoder.ᝉ];
							A_7[num] = num10 ^ spr\u238D.ᜀ(num12, 31);
							A_8[num++] = num12 & 15;
							A_4[num15 + num16] |= 8196;
							A_4[num15 + num17] |= 8200;
							num9 = 36;
							continue;
						}
						case 7:
							goto IL_09BB;
						case 8:
							goto IL_0A94;
						case 9:
						{
							int num18;
							if (num18 != 0)
							{
								num9 = 77;
								continue;
							}
							goto IL_0E0C;
						}
						case 10:
							if (num19 >= 3)
							{
								num9 = 46;
								continue;
							}
							goto IL_1729;
						case 11:
						{
							num10 = spr\u238D.ᜀ(array[num11], 31);
							int num12 = StdEntropyCoder.ᜯ[spr\u238D.ᜀ(num13, StdEntropyCoder.ᝈ) & StdEntropyCoder.ᝉ];
							A_7[num] = num10 ^ spr\u238D.ᜀ(num12, 31);
							A_8[num++] = num12 & 15;
							A_4[num15 + num16] |= 8196;
							A_4[num15 + num17] |= 8200;
							num9 = 61;
							continue;
						}
						case 12:
						{
							A_8[num] = A_6[num13 & 255];
							int num20 = (A_7[num++] = spr\u238D.ᜀ(array[num11] & num5, A_3));
							num9 = 134;
							continue;
						}
						case 13:
							num21 = 0;
							goto IL_1751;
						case 14:
							goto IL_1729;
						case 15:
							if (num22 == 0)
							{
								num9 = 39;
								continue;
							}
							goto IL_095E;
						case 16:
							goto IL_1847;
						case 17:
							goto IL_18C9;
						case 18:
							goto IL_0868;
						case 19:
							if ((array[num11 += scanw] & num5) != 0)
							{
								num9 = 65;
								continue;
							}
							num9 = 27;
							continue;
						case 20:
							num9 = 3;
							continue;
						case 21:
							if (num8 > 0)
							{
								num9 = 32;
								continue;
							}
							num9 = 13;
							continue;
						case 22:
							goto IL_0FE2;
						case 23:
							goto IL_13D4;
						case 24:
							goto IL_0DEA;
						case 25:
							num11 = num23;
							num9 = 98;
							continue;
						case 26:
						{
							int num12 = StdEntropyCoder.ᜯ[spr\u238D.ᜀ(num13, 4) & StdEntropyCoder.ᝉ];
							A_7[num] = num10 ^ spr\u238D.ᜀ(num12, 31);
							A_8[num++] = num12 & 15;
							num9 = 74;
							continue;
						}
						case 27:
							if ((array[num11 += scanw] & num5) != 0)
							{
								num9 = 72;
								continue;
							}
							A_7[num] = 0;
							A_8[num++] = 1;
							num9 = 14;
							continue;
						case 28:
							if (num10 != 0)
							{
								num9 = 48;
								continue;
							}
							num13 |= 49152 | StdEntropyCoder.\u1737 | StdEntropyCoder.\u173F;
							num9 = 42;
							continue;
						case 29:
							num13 &= ~(16384 | StdEntropyCoder.\u1736);
							A_4[num15] = num13;
							num9 = 59;
							continue;
						case 30:
							if (num24 == 0)
							{
								num9 = 20;
								continue;
							}
							num9 = 142;
							continue;
						case 31:
							num11 = num23;
							num9 = 76;
							continue;
						case 32:
							num9 = 63;
							continue;
						case 33:
							if (num > 0)
							{
								num9 = 90;
								continue;
							}
							goto IL_053D;
						case 34:
							if (!flag)
							{
								num9 = 87;
								continue;
							}
							goto IL_0AB8;
						case 35:
							A_4[num15 - num2] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝀ;
							num9 = 2;
							continue;
						case 36:
							if (num10 != 0)
							{
								num9 = 120;
								continue;
							}
							num13 |= StdEntropyCoder.\u1735 | StdEntropyCoder.\u1736 | 8192 | 16;
							A_4[num15 + num2] |= 8224;
							A_4[num15 + 1] |= 8192 | StdEntropyCoder.\u1737 | 2 | StdEntropyCoder.\u173D;
							A_4[num15 - 1] |= 8192 | StdEntropyCoder.\u1737 | 1 | StdEntropyCoder.\u173E;
							num9 = 131;
							continue;
						case 37:
							A_1.finishLengthCalculation(A_9, A_10);
							num9 = 138;
							continue;
						case 38:
							if ((((num13 >> 1) | num13) & StdEntropyCoder.ᝆ) != StdEntropyCoder.ᝆ)
							{
								num9 = 25;
								continue;
							}
							goto IL_1231;
						case 39:
							num9 = 119;
							continue;
						case 40:
							goto IL_0898;
						case 41:
							if (!flag)
							{
								num9 = 7;
								continue;
							}
							goto IL_0997;
						case 42:
							if (num22 == 0)
							{
								num9 = 94;
								continue;
							}
							goto IL_1A4F;
						case 43:
							goto IL_1729;
						case 44:
							goto IL_1729;
						case 45:
							if (num8 < 0)
							{
								num9 = 86;
								continue;
							}
							num9 = 114;
							continue;
						case 46:
							num15 += num2;
							num13 = A_4[num15];
							num9 = 129;
							continue;
						case 47:
							if (num13 == 0)
							{
								num9 = 128;
								continue;
							}
							goto IL_05A5;
						case 48:
							num13 |= 49152 | StdEntropyCoder.\u1737 | StdEntropyCoder.\u173F | StdEntropyCoder.\u173A;
							num9 = 15;
							continue;
						case 49:
							num13 |= StdEntropyCoder.\u1735 | StdEntropyCoder.\u1736 | 8192 | 16 | 512;
							A_4[num15 + num2] |= 9248;
							A_4[num15 + 1] |= 8192 | StdEntropyCoder.\u1737 | 2 | StdEntropyCoder.\u173D | StdEntropyCoder.\u1738;
							A_4[num15 - 1] |= 8192 | StdEntropyCoder.\u1737 | 1 | StdEntropyCoder.\u173E | StdEntropyCoder.\u1739;
							num9 = 54;
							continue;
						case 50:
							A_9[A_10] = A_1.terminate();
							num9 = 62;
							continue;
						case 51:
							goto IL_1A03;
						case 52:
							A_4[num15 + num25] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝄ;
							A_4[num15 + num26] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝃ;
							num9 = 8;
							continue;
						case 53:
							goto IL_1659;
						case 54:
							goto IL_0868;
						case 55:
							if (A_11 >= 0)
							{
								num9 = 126;
								continue;
							}
							goto IL_1A03;
						case 56:
							A_1.resetCtxts();
							num9 = 112;
							continue;
						case 57:
							goto IL_18EE;
						case 58:
							if (num10 != 0)
							{
								num9 = 99;
								continue;
							}
							num13 |= 49152 | StdEntropyCoder.\u1737 | StdEntropyCoder.\u173F;
							num9 = 82;
							continue;
						case 59:
							goto IL_1729;
						case 60:
							goto IL_03A6;
						case 61:
							if (num10 != 0)
							{
								num9 = 49;
								continue;
							}
							num13 |= StdEntropyCoder.\u1735 | StdEntropyCoder.\u1736 | 8192 | 16;
							A_4[num15 + num2] |= 8224;
							A_4[num15 + 1] |= 8192 | StdEntropyCoder.\u1737 | 2 | StdEntropyCoder.\u173D;
							A_4[num15 - 1] |= 8192 | StdEntropyCoder.\u1737 | 1 | StdEntropyCoder.\u173E;
							num9 = 18;
							continue;
						case 62:
							goto IL_18C9;
						case 63:
							num21 = num8;
							goto IL_1751;
						case 64:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_18EE;
							default:
								if (false)
								{
								}
								goto IL_0E56;
							}
							break;
						case 65:
							num22 = 2;
							num15 += num2;
							num13 = A_4[num15];
							num9 = 66;
							continue;
						case 66:
							goto IL_13D4;
						case 67:
							goto IL_0AB8;
						case 68:
							if (num24 < 0)
							{
								num9 = 106;
								continue;
							}
							num9 = 30;
							continue;
						case 69:
							num9 = 41;
							continue;
						case 70:
							num13 |= StdEntropyCoder.\u1735 | 8192 | 16 | 512;
							A_4[num15 + num2] |= 9248;
							A_4[num15 + 1] |= 8192 | StdEntropyCoder.\u1737 | 2 | StdEntropyCoder.\u173D | StdEntropyCoder.\u1738;
							A_4[num15 - 1] |= 8192 | StdEntropyCoder.\u1737 | 1 | StdEntropyCoder.\u173E | StdEntropyCoder.\u1739;
							num9 = 16;
							continue;
						case 71:
							if (true)
							{
							}
							goto IL_17A0;
						case 72:
							num22 = 3;
							num15 += num2;
							num13 = A_4[num15];
							num9 = 127;
							continue;
						case 73:
							num13 |= 49152 | StdEntropyCoder.\u1737 | StdEntropyCoder.\u173F | StdEntropyCoder.\u173A;
							A_4[num15 - num2] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝀ | StdEntropyCoder.\u173B;
							A_4[num15 + 1] |= 8192 | StdEntropyCoder.\u1737 | 128 | 4096 | StdEntropyCoder.ᝁ;
							A_4[num15 - 1] |= 8192 | StdEntropyCoder.\u1737 | 64 | 2048 | StdEntropyCoder.ᝂ;
							num9 = 75;
							continue;
						case 74:
							if (num22 == 0)
							{
								num9 = 69;
								continue;
							}
							goto IL_09BB;
						case 75:
							goto IL_103B;
						case 76:
							if ((array[num11] & num5) != 0)
							{
								num9 = 107;
								continue;
							}
							num9 = 116;
							continue;
						case 77:
						{
							num10 = spr\u238D.ᜀ(array[num11], 31);
							int num12 = StdEntropyCoder.ᜯ[spr\u238D.ᜀ(num13, 4) & StdEntropyCoder.ᝉ];
							A_7[num] = num10 ^ spr\u238D.ᜀ(num12, 31);
							A_8[num++] = num12 & 15;
							A_4[num15 + num25] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝄ;
							A_4[num15 + num26] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝃ;
							num9 = 145;
							continue;
						}
						case 78:
							num22 = 1;
							num9 = 23;
							continue;
						case 79:
						{
							num11 += scanw;
							A_8[num] = A_6[spr\u238D.ᜀ(num13, 16) & 255];
							int num27 = (A_7[num++] = spr\u238D.ᜀ(array[num11] & num5, A_3));
							num9 = 125;
							continue;
						}
						case 80:
							if (num22 >> 1 == 0)
							{
								num9 = 83;
								continue;
							}
							goto IL_1729;
						case 81:
							if (A_2)
							{
								num9 = 37;
								continue;
							}
							return num7;
						case 82:
							if (!flag)
							{
								num9 = 35;
								continue;
							}
							goto IL_1305;
						case 83:
							num15 += num2;
							num13 = A_4[num15];
							num9 = 93;
							continue;
						case 84:
							goto IL_103B;
						case 85:
							if (num19 == StdEntropyCoderOptions.STRIPE_HEIGHT)
							{
								num9 = 31;
								continue;
							}
							goto IL_05A5;
						case 86:
							num9 = 123;
							continue;
						case 87:
							goto IL_1A4F;
						case 88:
							goto IL_092E;
						case 89:
							goto IL_0997;
						case 90:
							A_1.codeSymbols(A_7, A_8, num);
							num9 = 133;
							continue;
						case 91:
							num9 = 85;
							continue;
						case 92:
							goto IL_0E56;
						case 93:
							goto IL_17A0;
						case 94:
							num9 = 34;
							continue;
						case 95:
							if ((num13 & (StdEntropyCoder.\u1735 | StdEntropyCoder.\u1736)) == 0)
							{
								num9 = 130;
								continue;
							}
							goto IL_03EA;
						case 96:
							if (A_2)
							{
								num9 = 50;
								continue;
							}
							A_9[A_10] = A_1.NumCodedBytes;
							num9 = 17;
							continue;
						case 97:
						{
							if ((num22 & 1) == 0)
							{
								num9 = 26;
								continue;
							}
							int num12 = StdEntropyCoder.ᜯ[spr\u238D.ᜀ(num13, StdEntropyCoder.ᝈ) & StdEntropyCoder.ᝉ];
							A_7[num] = num10 ^ spr\u238D.ᜀ(num12, 31);
							A_8[num++] = num12 & 15;
							A_4[num15 + num16] |= 8196;
							A_4[num15 + num17] |= 8200;
							num9 = 144;
							continue;
						}
						case 98:
							if ((num13 & 49152) == 0)
							{
								num9 = 12;
								continue;
							}
							goto IL_03A6;
						case 99:
							num13 |= 49152 | StdEntropyCoder.\u1737 | StdEntropyCoder.\u173F | StdEntropyCoder.\u173A;
							num9 = 110;
							continue;
						case 100:
							goto IL_0489;
						case 101:
							if (num19 < 2)
							{
								num9 = 29;
								continue;
							}
							num9 = 108;
							continue;
						case 102:
							goto IL_1231;
						case 103:
							goto IL_13D4;
						case 104:
							if ((A_12 & StdEntropyCoderOptions.OPT_SEG_SYMBOLS) != 0)
							{
								num9 = 57;
								continue;
							}
							goto IL_0489;
						case 105:
							goto IL_1847;
						case 106:
							num9 = 104;
							continue;
						case 107:
							num22 = 0;
							num9 = 103;
							continue;
						case 108:
							if ((num13 & (StdEntropyCoder.\u1735 | StdEntropyCoder.\u1736)) == 0)
							{
								num9 = 79;
								continue;
							}
							goto IL_1231;
						case 109:
							if (num22 >> 1 != 0)
							{
								num9 = 122;
								continue;
							}
							goto IL_05A5;
						case 110:
							if (!flag)
							{
								num9 = 141;
								continue;
							}
							goto IL_0A0D;
						case 111:
							goto IL_0FE2;
						case 112:
							goto IL_19B0;
						case 113:
							if ((A_12 & StdEntropyCoderOptions.OPT_RESET_MQ) != 0)
							{
								num9 = 56;
								continue;
							}
							goto IL_19B0;
						case 114:
							num28 = 0;
							goto IL_0BA9;
						case 115:
							if ((((num13 >> 1) | num13) & StdEntropyCoder.ᝆ) != StdEntropyCoder.ᝆ)
							{
								num9 = 136;
								continue;
							}
							goto IL_03EA;
						case 116:
							if ((array[num11 += scanw] & num5) != 0)
							{
								num9 = 78;
								continue;
							}
							num9 = 19;
							continue;
						case 117:
							goto IL_0E0C;
						case 118:
							num9 = 33;
							continue;
						case 119:
							if (!flag)
							{
								num9 = 147;
								continue;
							}
							goto IL_0898;
						case 120:
							num13 |= StdEntropyCoder.\u1735 | StdEntropyCoder.\u1736 | 8192 | 16 | 512;
							A_4[num15 + num2] |= 9248;
							A_4[num15 + 1] |= 8192 | StdEntropyCoder.\u1737 | 2 | StdEntropyCoder.\u173D | StdEntropyCoder.\u1738;
							A_4[num15 - 1] |= 8192 | StdEntropyCoder.\u1737 | 1 | StdEntropyCoder.\u173E | StdEntropyCoder.\u1739;
							num9 = 88;
							continue;
						case 121:
							if (num19 < 4)
							{
								num9 = 137;
								continue;
							}
							num9 = 95;
							continue;
						case 122:
							num9 = 71;
							continue;
						case 123:
							num28 = -num8;
							goto IL_0BA9;
						case 124:
							goto IL_0A0D;
						case 125:
						{
							int num27;
							if (num27 != 0)
							{
								num9 = 11;
								continue;
							}
							goto IL_1231;
						}
						case 126:
							A_9[A_10] += A_9[A_11];
							num9 = 51;
							continue;
						case 127:
							goto IL_13D4;
						case 128:
							num9 = 4;
							continue;
						case 129:
							goto IL_17A0;
						case 130:
						{
							num11 += scanw;
							A_8[num] = A_6[spr\u238D.ᜀ(num13, 16) & 255];
							int num29 = (A_7[num++] = spr\u238D.ᜀ(array[num11] & num5, A_3));
							num9 = 132;
							continue;
						}
						case 131:
							goto IL_092E;
						case 132:
						{
							int num29;
							if (num29 != 0)
							{
								num9 = 6;
								continue;
							}
							goto IL_03EA;
						}
						case 133:
							goto IL_053D;
						case 134:
						{
							int num20;
							if (num20 != 0)
							{
								num9 = 0;
								continue;
							}
							goto IL_03A6;
						}
						case 135:
							goto IL_1659;
						case 136:
							num11 = num23 + (scanw << 1);
							num9 = 146;
							continue;
						case 137:
							num13 &= ~(16384 | StdEntropyCoder.\u1736);
							A_4[num15] = num13;
							num9 = 43;
							continue;
						case 138:
							return num7;
						case 139:
						{
							A_8[num] = A_6[num13 & 255];
							int num18 = (A_7[num++] = spr\u238D.ᜀ(array[num11] & num5, A_3));
							num9 = 9;
							continue;
						}
						case 140:
							if (num23 >= num30)
							{
								num9 = 118;
								continue;
							}
							num15 = num31;
							num13 = A_4[num15];
							num9 = 47;
							continue;
						case 141:
							A_4[num15 - num2] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝀ | StdEntropyCoder.\u173B;
							num9 = 124;
							continue;
						case 142:
							num14 = StdEntropyCoderOptions.STRIPE_HEIGHT;
							goto IL_13A2;
						case 143:
							if (!flag)
							{
								num9 = 52;
								continue;
							}
							goto IL_0A94;
						case 144:
							if (num10 != 0)
							{
								num9 = 70;
								continue;
							}
							num13 |= StdEntropyCoder.\u1735 | 8192 | 16;
							A_4[num15 + num2] |= 8224;
							A_4[num15 + 1] |= 8192 | StdEntropyCoder.\u1737 | 2 | StdEntropyCoder.\u173D;
							A_4[num15 - 1] |= 8192 | StdEntropyCoder.\u1737 | 1 | StdEntropyCoder.\u173E;
							num9 = 105;
							continue;
						case 145:
							if (num10 != 0)
							{
								num9 = 73;
								continue;
							}
							num13 |= 49152 | StdEntropyCoder.\u1737 | StdEntropyCoder.\u173F;
							A_4[num15 - num2] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝀ;
							A_4[num15 + 1] |= 8192 | StdEntropyCoder.\u1737 | 128 | StdEntropyCoder.ᝁ;
							A_4[num15 - 1] |= 8192 | StdEntropyCoder.\u1737 | 64 | StdEntropyCoder.ᝂ;
							num9 = 84;
							continue;
						case 146:
							if ((num13 & 49152) == 0)
							{
								num9 = 139;
								continue;
							}
							goto IL_0E0C;
						case 147:
							goto IL_095E;
						}
						break;
						IL_03A6:
						num9 = 101;
						continue;
						IL_03EA:
						num13 &= ~(16384 | StdEntropyCoder.\u1736);
						A_4[num15] = num13;
						num9 = 44;
						continue;
						IL_0489:
						num9 = 113;
						continue;
						IL_053D:
						num24--;
						num23 += num4;
						num31 += num3;
						num9 = 64;
						continue;
						IL_05A5:
						num9 = 38;
						continue;
						IL_0868:
						int num33;
						int num34;
						int num32 = array[num11] >> num33 << num34;
						num7 += A_5[num32 & 63];
						num9 = 102;
						continue;
						IL_0898:
						A_4[num15 + 1] |= 8192 | StdEntropyCoder.\u1737 | 128 | 4096 | StdEntropyCoder.ᝁ;
						A_4[num15 - 1] |= 8192 | StdEntropyCoder.\u1737 | 64 | 2048 | StdEntropyCoder.ᝂ;
						num9 = 135;
						continue;
						IL_092E:
						num32 = array[num11] >> num33 << num34;
						num7 += A_5[num32 & 63];
						num9 = 1;
						continue;
						IL_095E:
						A_4[num15 - num2] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝀ | StdEntropyCoder.\u173B;
						num9 = 40;
						continue;
						IL_0997:
						num9 = 28;
						continue;
						IL_09BB:
						A_4[num15 + num25] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝄ;
						A_4[num15 + num26] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝃ;
						num9 = 89;
						continue;
						IL_0A0D:
						A_4[num15 + 1] |= 8192 | StdEntropyCoder.\u1737 | 128 | 4096 | StdEntropyCoder.ᝁ;
						A_4[num15 - 1] |= 8192 | StdEntropyCoder.\u1737 | 64 | 2048 | StdEntropyCoder.ᝂ;
						num9 = 111;
						continue;
						IL_0A94:
						num9 = 58;
						continue;
						IL_0AB8:
						A_4[num15 + 1] |= 8192 | StdEntropyCoder.\u1737 | 128 | StdEntropyCoder.ᝁ;
						A_4[num15 - 1] |= 8192 | StdEntropyCoder.\u1737 | 64 | StdEntropyCoder.ᝂ;
						num9 = 53;
						continue;
						IL_0BA9:
						num34 = num28;
						num9 = 21;
						continue;
						IL_0DEA:
						num9 = 140;
						continue;
						IL_0E0C:
						num9 = 121;
						continue;
						IL_0E56:
						num9 = 68;
						continue;
						IL_0FE2:
						num32 = array[num11] >> num33 << num34;
						num7 += A_5[num32 & 63];
						num9 = 60;
						continue;
						IL_103B:
						num32 = array[num11] >> num33 << num34;
						num7 += A_5[num32 & 63];
						num9 = 117;
						continue;
						IL_1231:
						num13 &= ~(16384 | StdEntropyCoder.\u1736);
						A_4[num15] = num13;
						num9 = 10;
						continue;
						IL_1305:
						A_4[num15 + 1] |= 8192 | StdEntropyCoder.\u1737 | 128 | StdEntropyCoder.ᝁ;
						A_4[num15 - 1] |= 8192 | StdEntropyCoder.\u1737 | 64 | StdEntropyCoder.ᝂ;
						num9 = 22;
						continue;
						IL_13A2:
						num19 = num14;
						num30 = num23 + A_0.w;
						num = 0;
						num9 = 5;
						continue;
						IL_13D4:
						A_7[num] = 1;
						A_8[num++] = 1;
						A_7[num] = num22 >> 1;
						A_8[num++] = 0;
						A_7[num] = num22 & 1;
						A_8[num++] = 0;
						num32 = array[num11] >> num33 << num34;
						num7 += A_5[num32 & 63];
						num10 = spr\u238D.ᜀ(array[num11], 31);
						num9 = 97;
						continue;
						IL_1659:
						num9 = 109;
						continue;
						IL_1729:
						num23++;
						num31++;
						num9 = 24;
						continue;
						IL_1751:
						num33 = num21;
						flag = (A_12 & StdEntropyCoderOptions.OPT_VERT_STR_CAUSAL) != 0;
						num25 = -num2 - 1;
						num26 = -num2 + 1;
						num17 = num2 + 1;
						num16 = num2 - 1;
						num23 = A_0.offset;
						num31 = num2 + 1;
						num24 = num6 - 1;
						num9 = 92;
						continue;
						IL_17A0:
						num9 = 115;
						continue;
						IL_1847:
						A_4[num15] = num13;
						num9 = 80;
						continue;
						IL_18C9:
						num9 = 55;
						continue;
						IL_18EE:
						A_1.codeSymbols(StdEntropyCoder.\u1732, StdEntropyCoder.\u1733, StdEntropyCoder.\u1732.Length);
						num9 = 100;
						continue;
						IL_19B0:
						num9 = 96;
						continue;
						IL_1A03:
						num9 = 81;
						continue;
						IL_1A4F:
						A_4[num15 - num2] |= StdEntropyCoder.\u1737 | StdEntropyCoder.ᝀ;
						num9 = 67;
					}
				}
				return num7;
			}
			}
		}

		// Token: 0x0600662E RID: 26158 RVA: 0x005260A4 File Offset: 0x005250A4
		private static void ᜀ(byte[] A_0, int[] A_1, bool[] A_2, int A_3)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					if (true)
					{
					}
					int num2;
					if (A_0[num2] == 255)
					{
						num = 18;
						continue;
					}
					goto IL_01E6;
				}
				case 2:
					return;
				case 3:
					goto IL_01B4;
				case 4:
					if (A_3 < 0)
					{
						num = 10;
						continue;
					}
					num = 16;
					continue;
				case 5:
					goto IL_0157;
				case 6:
					num = 19;
					continue;
				case 7:
					goto IL_020A;
				case 8:
					goto IL_0157;
				case 9:
				{
					int num2 = A_1[A_3] - 1;
					num = 11;
					continue;
				}
				case 10:
					return;
				case 11:
				{
					int num2;
					if (num2 >= 0)
					{
						num = 6;
						continue;
					}
					goto IL_01B4;
				}
				case 12:
					A_1[A_3]--;
					num = 3;
					continue;
				case 13:
					goto IL_020A;
				case 14:
					num = 0;
					continue;
				case 15:
				{
					if (A_3 < 0)
					{
						num = 2;
						continue;
					}
					int num2 = A_1[A_3] - 1;
					num = 20;
					continue;
				}
				case 16:
					if (!A_2[A_3])
					{
						num = 9;
						continue;
					}
					goto IL_01B4;
				case 17:
					goto IL_01E6;
				case 18:
					A_1[A_3]--;
					num = 17;
					continue;
				case 19:
				{
					int num2;
					if (A_0[num2] == 255)
					{
						num = 12;
						continue;
					}
					goto IL_01B4;
				}
				case 20:
				{
					int num2;
					if (num2 >= 0)
					{
						num = 14;
						continue;
					}
					goto IL_01E6;
				}
				case 21:
					A_3--;
					num = 13;
					continue;
				}
				if (A_2 == null)
				{
					num = 21;
					continue;
				}
				A_3--;
				num = 5;
				continue;
				IL_0157:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_01B4:
					A_3--;
					num = 8;
					continue;
				default:
					if (false)
					{
					}
					num = 4;
					continue;
				}
				IL_01E6:
				A_3--;
				num = 7;
				continue;
				IL_020A:
				num = 15;
			}
		}

		// Token: 0x0600662F RID: 26159 RVA: 0x005262E0 File Offset: 0x005252E0
		public virtual void initTileComp(int nt, int nc)
		{
			int num = 13;
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜩ = new int[nt][];
					int num2 = 0;
					int num3 = 28;
					for (;;)
					{
						int num4;
						int num5;
						string text;
						string text2;
						switch (num3)
						{
						case 0:
							if (((string)this.mqrs.getTileCompVal(num4, num5)).ToUpper().Equals(PdfNamedAction.b("\ue48a\ue38c", num).ToUpper()))
							{
								num3 = 20;
								continue;
							}
							goto IL_05C3;
						case 1:
							if (((string)this.css.getTileCompVal(num4, num5)).ToUpper().Equals(PdfNamedAction.b("\ue48a\ue38c", num).ToUpper()))
							{
								num3 = 35;
								continue;
							}
							goto IL_0804;
						case 2:
							goto IL_078B;
						case 3:
							goto IL_01D2;
						case 4:
							goto IL_0574;
						case 5:
							this.ᜪ[num4][num5] = 0;
							num3 = 39;
							continue;
						case 6:
							if (num2 >= nt)
							{
								num3 = 10;
								continue;
							}
							this.ᜩ[num2] = new int[nc];
							num2++;
							num3 = 9;
							continue;
						case 7:
							this.ᜫ[num4][num5] = 0;
							num3 = 12;
							continue;
						case 8:
							goto IL_024C;
						case 9:
							goto IL_066B;
						case 10:
						{
							this.ᜪ = new int[nt][];
							int num6 = 0;
							num3 = 3;
							continue;
						}
						case 11:
							goto IL_02FE;
						case 12:
							goto IL_024C;
						case 13:
							goto IL_024C;
						case 14:
							goto IL_078B;
						case 15:
							if (text.ToUpper().Equals(PdfNamedAction.b("ﮊﾌ\uea8e\uf590朗\uf694\ue396", num).ToUpper()))
							{
								num3 = 23;
								continue;
							}
							goto IL_03ED;
						case 16:
							if (text2.Equals(PdfNamedAction.b("\ue78a\uec8c\uf58e\ue890", num)))
							{
								num3 = 5;
								continue;
							}
							goto IL_0856;
						case 17:
							if (text.ToUpper().Equals(PdfNamedAction.b("\ued8a\uf88c\ue38e\ufd90", num).ToUpper()))
							{
								num3 = 7;
								continue;
							}
							num3 = 48;
							continue;
						case 18:
							this.ᜫ[num4][num5] = 1;
							num3 = 8;
							continue;
						case 19:
							goto IL_024C;
						case 20:
							this.ᜩ[num4][num5] |= StdEntropyCoderOptions.OPT_RESET_MQ;
							num3 = 53;
							continue;
						case 21:
							goto IL_01F6;
						case 22:
							this.ᜩ[num4][num5] |= StdEntropyCoderOptions.OPT_BYPASS;
							num3 = 4;
							continue;
						case 23:
							this.ᜫ[num4][num5] = 3;
							this.ᜩ[num4][num5] |= StdEntropyCoderOptions.OPT_PRED_TERM;
							num3 = 55;
							continue;
						case 24:
						{
							int num6;
							if (num6 >= nt)
							{
								num3 = 40;
								continue;
							}
							this.ᜪ[num6] = new int[nc];
							num6++;
							num3 = 31;
							continue;
						}
						case 25:
							if (((string)this.rts.getTileCompVal(num4, num5)).ToUpper().Equals(PdfNamedAction.b("\ue48a\ue38c", num).ToUpper()))
							{
								num3 = 41;
								continue;
							}
							goto IL_02FE;
						case 26:
							goto IL_02DA;
						case 27:
							goto IL_01F6;
						case 28:
							goto IL_066B;
						case 29:
							goto IL_073F;
						case 30:
						{
							int num7;
							if (num7 >= nt)
							{
								num3 = 33;
								continue;
							}
							this.ᜫ[num7] = new int[nc];
							num7++;
							num3 = 36;
							continue;
						}
						case 31:
							goto IL_01D2;
						case 32:
							if (text2.Equals(PdfNamedAction.b("\ue58a\ue88c\uee8e\ue390첒杖\ue796\ued98", num)))
							{
								num3 = 38;
								continue;
							}
							num3 = 34;
							continue;
						case 33:
							num4 = 0;
							num3 = 57;
							continue;
						case 34:
							if (text2.Equals(PdfNamedAction.b("\ue78a\uec8c\uf58e\ue890첒\uf294\uf896\uf698ﾚ", num)))
							{
								num3 = 54;
								continue;
							}
							num3 = 16;
							continue;
						case 35:
							this.ᜩ[num4][num5] |= StdEntropyCoderOptions.OPT_VERT_STR_CAUSAL;
							num3 = 49;
							continue;
						case 36:
							goto IL_037B;
						case 37:
							if (((string)this.sss.getTileCompVal(num4, num5)).ToUpper().Equals(PdfNamedAction.b("\ue48a\ue38c", num).ToUpper()))
							{
								num3 = 47;
								continue;
							}
							goto IL_073F;
						case 38:
							this.ᜪ[num4][num5] = 2;
							num3 = 21;
							continue;
						case 39:
							goto IL_01F6;
						case 40:
						{
							this.ᜫ = new int[nt][];
							int num7 = 0;
							num3 = 46;
							continue;
						}
						case 41:
							this.ᜩ[num4][num5] |= StdEntropyCoderOptions.OPT_TERM_PASS;
							num3 = 11;
							continue;
						case 42:
							this.ᜫ[num4][num5] = 2;
							num3 = 13;
							continue;
						case 43:
							IL_073A:
							FacilityManager.getMsgLogger().printmsg(1, PdfNamedAction.b("\ude8aﺌ\ue68eﾐ\uf492떔\uf296\ueb98\ue99a\uf29c\ued9e膠톢삤풦삨잪쒬쪮\udfb0잲閴襁\ue8b8鮺즼\udabe돀껂계꧆\ua8c8뿊\ua4ccꃎ뿐ￒ\uf5d4뗖곘꿚\ufddcꯞ蓠釢裤軦蟨諪駬蛮鿰铲헴飶韸韺蓼\udffe怀眂┄猆愈渊ⴌ樎缐眒㔔砖缘㬚縜瀞䔠䘢ࠤ䔦䔨䐪丬䐮䈰ᴲᔴ挶儸帺ᴼ娾㍀ㅂ⩄㕆楈㭊㽌⁎═㙒㙔⍖じ㑚㍜罞\u0e60բ\u0364ɦ᭨\u0e6a६佮፰ੲ啴Ͷᅸቺ\u0e7c彾\uee80\uf382\uf184\uee86\ue688\ue58a권\uf88e\uf890ﾒ璉랖ﮘﺚ붜\ue99e쒠톢\udca4螦\udea8캪첬쒮龰鎲\ue6b4잶\udcb8\ud8ba풼\ud9be룀\ue3c2뇄꿆곈\uebca\ueacc賎ꗐ뛒\ua7d4뫖냘뗚볜ꯞ蓠쓢엤蛦蟨迪심胮菰폲틴듶鯸苺跼黾爀瀂∄✆昈笊礌明縐紒㔔焖瘘椚㴜瘞传䀢圤䈦䠨堪䠬䬮ᄰ嘲䜴䔶嘸䤺ᴼ䴾⑀あⱄ⭆⁈⹊⍌ⱎ㑐絒", num));
							num3 = 19;
							continue;
						case 44:
							if (((string)this.bms.getTileCompVal(num4, num5)).ToUpper().Equals(PdfNamedAction.b("\ue48a\ue38c", num).ToUpper()))
							{
								num3 = 22;
								continue;
							}
							goto IL_0574;
						case 45:
							if (num4 >= nt)
							{
								num3 = 56;
								continue;
							}
							num5 = 0;
							num3 = 2;
							continue;
						case 46:
							goto IL_037B;
						case 47:
							this.ᜩ[num4][num5] |= StdEntropyCoderOptions.OPT_SEG_SYMBOLS;
							num3 = 29;
							continue;
						case 48:
							if (text.ToUpper().Equals(PdfNamedAction.b("\ue58a\ue88c\uee8e\ue390첒杖\ue796\ued98", num).ToUpper()))
							{
								num3 = 18;
								continue;
							}
							num3 = 15;
							continue;
						case 49:
							goto IL_0804;
						case 50:
							if (num5 >= nc)
							{
								num3 = 52;
								continue;
							}
							this.ᜩ[num4][num5] = 0;
							num3 = 44;
							continue;
						case 51:
							if (text.ToUpper().Equals(PdfNamedAction.b("\uee8a\uec8cﲎ\ue890", num).ToUpper()))
							{
								num3 = 42;
								continue;
							}
							num3 = 17;
							continue;
						case 52:
							num4++;
							num3 = 26;
							continue;
						case 53:
							goto IL_05C3;
						case 54:
							this.ᜪ[num4][num5] = 1;
							num3 = 27;
							continue;
						case 55:
							if ((this.ᜩ[num4][num5] & (StdEntropyCoderOptions.OPT_TERM_PASS | StdEntropyCoderOptions.OPT_BYPASS)) == 0)
							{
								num3 = 43;
								continue;
							}
							goto IL_024C;
						case 56:
							return;
						case 57:
							goto IL_02DA;
						}
						break;
						IL_01D2:
						num3 = 24;
						continue;
						IL_01F6:
						text = (string)this.tts.getTileCompVal(num4, num5);
						num3 = 51;
						continue;
						IL_024C:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_073A;
						default:
							if (false)
							{
							}
							num5++;
							num3 = 14;
							continue;
						}
						IL_02DA:
						num3 = 45;
						continue;
						IL_02FE:
						if (true)
						{
						}
						num3 = 1;
						continue;
						IL_037B:
						num3 = 30;
						continue;
						IL_0574:
						num3 = 0;
						continue;
						IL_05C3:
						num3 = 25;
						continue;
						IL_066B:
						num3 = 6;
						continue;
						IL_073F:
						text2 = (string)this.lcs.getTileCompVal(num4, num5);
						num3 = 32;
						continue;
						IL_078B:
						num3 = 50;
						continue;
						IL_0804:
						num3 = 37;
					}
				}
				return;
				IL_03ED:
				throw new ArgumentException(PdfNamedAction.b("\ude8a\ue38cﶎ\uf490\uf092杖\uf096\uf798\uf29a\ue79c爵얠莢쪤햦覨\udeaa쎬\udcae쒰쎲어\ud8b6쮸쾺\ud8bc\udbbe\ue1c0軂铄\ue7c6\uaac8\ua4ca꧌\uaaceꏐ\uf3d2ꇔ닖ꯘ뛚드뇞胠韢賤裦蟨엪", num));
				IL_0856:
				throw new ArgumentException(PdfNamedAction.b("\ude8a\ue38cﶎ\uf490\uf092杖\uf096\uf798\uf29a\ue79c爵얠莢쪤햦覨\udeaa쎬\udcae쒰쎲어\ud8b6쮸쾺\ud8bc\udbbe\ue1c0軂铄\ue7c6ꗈ껊ꏌ꣎ꗐ믒\uf5d4듖룘럚뻜꫞跠苢釤軦蛨藪쏬", num));
			}
		}

		// Token: 0x06006630 RID: 26160 RVA: 0x00526BB4 File Offset: 0x00525BB4
		public override int getPPX(int t, int c, int rl)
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
			return this.ᜨ.getPPX(t, c, rl);
		}

		// Token: 0x06006631 RID: 26161 RVA: 0x00526C00 File Offset: 0x00525C00
		public override int getPPY(int t, int c, int rl)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return this.ᜨ.getPPY(t, c, rl);
		}

		// Token: 0x06006632 RID: 26162 RVA: 0x00526C4C File Offset: 0x00525C4C
		public override bool precinctPartitionUsed(int c, int t)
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
			return this.\u1755[c][t];
		}

		// Token: 0x06006633 RID: 26163 RVA: 0x00526C94 File Offset: 0x00525C94
		static StdEntropyCoder()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					StdEntropyCoder.ᜬ = new int[256];
					StdEntropyCoder.ᜭ = new int[256];
					StdEntropyCoder.ᜮ = new int[256];
					StdEntropyCoder.ᜯ = new int[512];
					StdEntropyCoder.ᜰ = new int[512];
					StdEntropyCoder.ᜱ = new int[]
					{
						46, 3, 4, 0, 0, 0, 0, 0, 0, 0,
						0, 0, 0, 0, 0, 0, 0, 0, 0
					};
					int[] array = new int[4];
					array[0] = 1;
					array[2] = 1;
					StdEntropyCoder.\u1732 = array;
					int[] array2 = new int[4];
					StdEntropyCoder.\u1733 = array2;
					StdEntropyCoder.\u1735 = int.MinValue;
					StdEntropyCoder.\u1736 = 1073741824;
					StdEntropyCoder.\u1737 = 536870912;
					StdEntropyCoder.\u1738 = 268435456;
					StdEntropyCoder.\u1739 = 134217728;
					StdEntropyCoder.\u173A = 67108864;
					StdEntropyCoder.\u173B = 33554432;
					StdEntropyCoder.\u173C = 16777216;
					StdEntropyCoder.\u173D = 8388608;
					StdEntropyCoder.\u173E = 4194304;
					StdEntropyCoder.\u173F = 2097152;
					StdEntropyCoder.ᝀ = 1048576;
					StdEntropyCoder.ᝁ = 524288;
					StdEntropyCoder.ᝂ = 262144;
					StdEntropyCoder.ᝃ = 131072;
					StdEntropyCoder.ᝄ = 65536;
					StdEntropyCoder.ᝅ = 32768 | StdEntropyCoder.\u1735;
					StdEntropyCoder.ᝆ = 16384 | StdEntropyCoder.\u1736;
					StdEntropyCoder.ᝇ = 32768 | StdEntropyCoder.\u1735 | 16384 | StdEntropyCoder.\u1736 | 8192 | StdEntropyCoder.\u1737;
					StdEntropyCoder.ᝈ = 20;
					StdEntropyCoder.ᝉ = 511;
					StdEntropyCoder.ᝊ = 511;
					StdEntropyCoder.ᝋ = new int[64];
					StdEntropyCoder.ᝌ = new int[128];
					StdEntropyCoder.ᝍ = new int[64];
					StdEntropyCoder.ᝎ = new int[128];
					StdEntropyCoder.ᜬ[0] = 2;
					int num = 1;
					int num2 = 83;
					for (;;)
					{
						int num4;
						int[] array4;
						int num7;
						int num8;
						int num9;
						int num10;
						int num11;
						int num12;
						int num13;
						int num16;
						int num17;
						switch (num2)
						{
						case 0:
							goto IL_06E3;
						case 1:
							goto IL_0C7A;
						case 2:
						{
							int[] array3;
							if (num >= array3.Length)
							{
								num2 = 138;
								continue;
							}
							int num3 = 0;
							num2 = 134;
							continue;
						}
						case 3:
							goto IL_0957;
						case 4:
						{
							int num3;
							if (num3 >= 16)
							{
								num2 = 9;
								continue;
							}
							StdEntropyCoder.ᜭ[(num << 6) | 32 | num3] = 9;
							StdEntropyCoder.ᜭ[(num << 6) | 16 | num3] = 9;
							num3++;
							num2 = 1;
							continue;
						}
						case 5:
							goto IL_0851;
						case 6:
							num4 = 1;
							goto IL_0B68;
						case 7:
							array4 = null;
							StdEntropyCoder.ᜰ[0] = 16;
							num = 1;
							num2 = 36;
							continue;
						case 8:
							num2 = 120;
							continue;
						case 9:
							num++;
							num2 = 108;
							continue;
						case 10:
							goto IL_0F10;
						case 11:
							goto IL_0526;
						case 12:
							StdEntropyCoder.ᜬ[128] = 7;
							StdEntropyCoder.ᜬ[64] = 7;
							num = 1;
							num2 = 98;
							continue;
						case 13:
							StdEntropyCoder.ᜭ[32] = 7;
							StdEntropyCoder.ᜭ[16] = 7;
							num = 1;
							num2 = 58;
							continue;
						case 14:
							if (true)
							{
							}
							goto IL_04EF;
						case 15:
							num = 0;
							num2 = 20;
							continue;
						case 16:
							goto IL_0EC5;
						case 17:
							num = 0;
							num2 = 64;
							continue;
						case 18:
						{
							int[] array5;
							if (num >= array5.Length)
							{
								num2 = 31;
								continue;
							}
							int num3 = 0;
							num2 = 77;
							continue;
						}
						case 19:
							if (num >= 16)
							{
								num2 = 13;
								continue;
							}
							StdEntropyCoder.ᜭ[128 | num] = 5;
							StdEntropyCoder.ᜭ[64 | num] = 5;
							StdEntropyCoder.ᜭ[192 | num] = 6;
							num++;
							num2 = 103;
							continue;
						case 20:
							goto IL_07A6;
						case 21:
						{
							if (num >= 64)
							{
								num2 = 25;
								continue;
							}
							double num5 = (double)num / 64.0 + 1.0;
							double num6 = num5 * num5;
							StdEntropyCoder.ᝍ[num] = (int)Math.Floor(num6 * 8192.0 + 0.5);
							num5 -= 1.5;
							num6 -= num5 * num5;
							StdEntropyCoder.ᝋ[num] = (int)Math.Floor(num6 * 8192.0 + 0.5);
							num++;
							num2 = 86;
							continue;
						}
						case 22:
						{
							double num5;
							num5 -= ((num < 64) ? 0.5 : 1.5);
							double num6;
							num6 -= num5 * num5;
							StdEntropyCoder.ᝌ[num] = (int)Math.Floor(num6 * 8192.0 + 0.5);
							num++;
							num2 = 143;
							continue;
						}
						case 23:
							num = 0;
							num2 = 131;
							continue;
						case 24:
						{
							int[] array5;
							if (num >= array5.Length)
							{
								num2 = 66;
								continue;
							}
							StdEntropyCoder.ᜮ[array5[num]] = 5;
							num++;
							num2 = 97;
							continue;
						}
						case 25:
							num = 0;
							num2 = 99;
							continue;
						case 26:
							if (num7 > 1)
							{
								num2 = 76;
								continue;
							}
							num2 = 75;
							continue;
						case 27:
							goto IL_0BD4;
						case 28:
							if (num >= 16)
							{
								num2 = 89;
								continue;
							}
							StdEntropyCoder.ᜬ[128 | num] = 8;
							StdEntropyCoder.ᜬ[64 | num] = 8;
							num++;
							num2 = 3;
							continue;
						case 29:
							goto IL_121F;
						case 30:
							num4 = num8;
							goto IL_0B68;
						case 31:
							num = 0;
							num2 = 128;
							continue;
						case 32:
						{
							int[] array3;
							if (num >= array3.Length)
							{
								num2 = 96;
								continue;
							}
							StdEntropyCoder.ᜮ[array3[num] << 4] = 4;
							num++;
							num2 = 47;
							continue;
						}
						case 33:
							goto IL_07FF;
						case 34:
						{
							if (num >= 4)
							{
								num2 = 95;
								continue;
							}
							int num3 = 0;
							num2 = 126;
							continue;
						}
						case 35:
							goto IL_06AB;
						case 36:
							goto IL_0ABA;
						case 37:
							goto IL_1101;
						case 38:
							goto IL_0FEE;
						case 39:
							num9 = 1;
							goto IL_0D40;
						case 40:
							goto IL_0B2C;
						case 41:
						{
							int num3;
							if (num3 >= 16)
							{
								num2 = 133;
								continue;
							}
							StdEntropyCoder.ᜬ[128 | (num << 4) | num3] = 9;
							StdEntropyCoder.ᜬ[64 | (num << 4) | num3] = 9;
							num3++;
							num2 = 70;
							continue;
						}
						case 42:
							num10 = num8;
							goto IL_0A93;
						case 43:
							goto IL_0EC5;
						case 44:
							if (num >= 16)
							{
								num2 = 12;
								continue;
							}
							StdEntropyCoder.ᜬ[32 | num] = 5;
							StdEntropyCoder.ᜬ[16 | num] = 5;
							StdEntropyCoder.ᜬ[48 | num] = 6;
							num++;
							num2 = 80;
							continue;
						case 45:
							goto IL_07FF;
						case 46:
						{
							if (num >= 16)
							{
								num2 = 81;
								continue;
							}
							int num3;
							int[] array6;
							StdEntropyCoder.ᜮ[(num << 4) | array6[num3]] = 9;
							num++;
							num2 = 106;
							continue;
						}
						case 47:
							goto IL_1199;
						case 48:
							return;
						case 49:
							if (num >= 16)
							{
								num2 = 85;
								continue;
							}
							StdEntropyCoder.ᜬ[num] = 4;
							num++;
							num2 = 67;
							continue;
						case 50:
							goto IL_12D2;
						case 51:
							goto IL_11F8;
						case 52:
							num2 = 29;
							continue;
						case 53:
						{
							int num3;
							if (num3 >= 16)
							{
								num2 = 114;
								continue;
							}
							StdEntropyCoder.ᜭ[(num << 6) | 32 | 16 | num3] = 10;
							num3++;
							num2 = 16;
							continue;
						}
						case 54:
							goto IL_0FEE;
						case 55:
							num = 0;
							num2 = 62;
							continue;
						case 56:
							goto IL_11F8;
						case 57:
							goto IL_11D3;
						case 58:
							goto IL_0F10;
						case 59:
							goto IL_0F6F;
						case 60:
						{
							int num3;
							int[] array5;
							if (num3 >= array5.Length)
							{
								num2 = 82;
								continue;
							}
							int[] array3;
							StdEntropyCoder.ᜮ[(array3[num] << 4) | array5[num3]] = 7;
							num3++;
							num2 = 40;
							continue;
						}
						case 61:
							goto IL_1101;
						case 62:
							goto IL_06AB;
						case 63:
							goto IL_08EE;
						case 64:
							goto IL_1199;
						case 65:
							goto IL_1180;
						case 66:
							num = 0;
							num2 = 110;
							continue;
						case 67:
							goto IL_1061;
						case 68:
							if (num >= 4)
							{
								num2 = 84;
								continue;
							}
							StdEntropyCoder.ᜬ[1 << num] = 3;
							num++;
							num2 = 45;
							continue;
						case 69:
							goto IL_0F6F;
						case 70:
							goto IL_1086;
						case 71:
							goto IL_1296;
						case 72:
							goto IL_11D3;
						case 73:
						{
							if (num >= 4)
							{
								num2 = 139;
								continue;
							}
							int num3 = 0;
							num2 = 119;
							continue;
						}
						case 74:
							if (num >= 4)
							{
								num2 = 88;
								continue;
							}
							StdEntropyCoder.ᜭ[1 << num] = 3;
							num++;
							num2 = 93;
							continue;
						case 75:
							num9 = num7;
							goto IL_0D40;
						case 76:
							num2 = 39;
							continue;
						case 77:
							goto IL_0F48;
						case 78:
						{
							int[] array6;
							if (num >= array6.Length)
							{
								num2 = 123;
								continue;
							}
							StdEntropyCoder.ᜮ[array6[num]] = 8;
							num++;
							num2 = 71;
							continue;
						}
						case 79:
							if (num >= 256)
							{
								num2 = 52;
								continue;
							}
							StdEntropyCoder.ᜰ[num] = 17;
							num++;
							num2 = 102;
							continue;
						case 80:
							goto IL_0C55;
						case 81:
						{
							int num3;
							num3++;
							num2 = 56;
							continue;
						}
						case 82:
							num++;
							num2 = 5;
							continue;
						case 83:
							goto IL_1061;
						case 84:
							num = 0;
							num2 = 137;
							continue;
						case 85:
							num = 0;
							num2 = 33;
							continue;
						case 86:
							goto IL_0708;
						case 87:
						{
							int num3;
							int[] array7;
							if (num3 >= array7.Length)
							{
								num2 = 94;
								continue;
							}
							StdEntropyCoder.ᜮ[(num << 4) | array7[num3]] = 10;
							num3++;
							num2 = 50;
							continue;
						}
						case 88:
							num = 0;
							num2 = 27;
							continue;
						case 89:
							num = 1;
							num2 = 54;
							continue;
						case 90:
						{
							int[] array6 = new int[] { 3, 5, 6, 9, 10, 12 };
							int[] array5 = new int[] { 1, 2, 4, 8 };
							int[] array3 = new int[]
							{
								3, 5, 6, 7, 9, 10, 11, 12, 13, 14,
								15
							};
							int[] array7 = new int[] { 7, 11, 13, 14, 15 };
							StdEntropyCoder.ᜮ[0] = 2;
							num = 0;
							num2 = 14;
							continue;
						}
						case 91:
							if (num >= 64)
							{
								num2 = 111;
								continue;
							}
							StdEntropyCoder.ᜬ[192 | num] = 10;
							num++;
							num2 = 57;
							continue;
						case 92:
						{
							int num3;
							int[] array6;
							if (num3 >= array6.Length)
							{
								num2 = 55;
								continue;
							}
							num = 1;
							num2 = 0;
							continue;
						}
						case 93:
							goto IL_07A6;
						case 94:
							num++;
							num2 = 35;
							continue;
						case 95:
							num = 0;
							num2 = 100;
							continue;
						case 96:
							num = 0;
							num2 = 140;
							continue;
						case 97:
							goto IL_0A3B;
						case 98:
							goto IL_0957;
						case 99:
							goto IL_0C1B;
						case 100:
							goto IL_08EE;
						case 101:
							num = 1;
							num2 = 142;
							continue;
						case 102:
							goto IL_0ABA;
						case 103:
							goto IL_0BD4;
						case 104:
							goto IL_121F;
						case 105:
							goto IL_04EF;
						case 106:
							goto IL_06E3;
						case 107:
						{
							int[] array5;
							if (num >= array5.Length)
							{
								num2 = 17;
								continue;
							}
							StdEntropyCoder.ᜮ[array5[num] << 4] = 3;
							num++;
							num2 = 105;
							continue;
						}
						case 108:
							goto IL_0AE2;
						case 109:
							goto IL_0F48;
						case 110:
							goto IL_0526;
						case 111:
							StdEntropyCoder.ᜭ[0] = 2;
							num = 1;
							num2 = 59;
							continue;
						case 112:
						{
							if (num >= 128)
							{
								num2 = 48;
								continue;
							}
							double num5 = (double)num / 64.0;
							double num6 = (num5 - 1.0) * (num5 - 1.0);
							StdEntropyCoder.ᝎ[num] = (int)Math.Floor(num6 * 8192.0 + 0.5);
							num2 = 22;
							continue;
						}
						case 113:
							array4 = new int[36];
							array4[18] = 15;
							array4[17] = 14;
							array4[16] = 13;
							array4[10] = 12;
							array4[9] = 11;
							array4[8] = -2147483636;
							array4[2] = -2147483635;
							array4[1] = -2147483634;
							array4[0] = -2147483633;
							num = 0;
							num2 = 37;
							continue;
						case 114:
							num++;
							num2 = 63;
							continue;
						case 115:
							num2 = 144;
							continue;
						case 116:
							if (num8 > 1)
							{
								num2 = 129;
								continue;
							}
							num2 = 30;
							continue;
						case 117:
							if (num >= 512)
							{
								num2 = 23;
								continue;
							}
							StdEntropyCoder.ᜰ[num] = 18;
							num++;
							num2 = 104;
							continue;
						case 118:
							if (num >= 16)
							{
								num2 = 101;
								continue;
							}
							StdEntropyCoder.ᜭ[32 | num] = 8;
							StdEntropyCoder.ᜭ[16 | num] = 8;
							num++;
							num2 = 10;
							continue;
						case 119:
							goto IL_1086;
						case 120:
							num11 = -1;
							goto IL_1247;
						case 121:
							if (num >= 16)
							{
								num2 = 15;
								continue;
							}
							StdEntropyCoder.ᜭ[num] = 4;
							num++;
							num2 = 69;
							continue;
						case 122:
							num11 = num7;
							goto IL_1247;
						case 123:
						{
							int num3 = 0;
							num2 = 51;
							continue;
						}
						case 124:
							goto IL_12D2;
						case 125:
						{
							if (num >= 511)
							{
								num2 = 7;
								continue;
							}
							num12 = num & 1;
							num13 = (num >> 1) & 1;
							int num14 = (num >> 2) & 1;
							int num15 = (num >> 3) & 1;
							num16 = (num >> 5) & 1;
							num17 = (num >> 6) & 1;
							int num18 = (num >> 7) & 1;
							int num19 = (num >> 8) & 1;
							num8 = num15 * (1 - 2 * num19) + num14 * (1 - 2 * num18);
							num2 = 65;
							continue;
						}
						case 126:
							goto IL_0C7A;
						case 127:
							goto IL_1296;
						case 128:
							goto IL_0851;
						case 129:
							num2 = 6;
							continue;
						case 130:
							num++;
							num2 = 11;
							continue;
						case 131:
							goto IL_0708;
						case 132:
							if (num7 < -1)
							{
								num2 = 8;
								continue;
							}
							num2 = 122;
							continue;
						case 133:
							num++;
							num2 = 38;
							continue;
						case 134:
							goto IL_0B2C;
						case 135:
						{
							if (num >= 16)
							{
								num2 = 113;
								continue;
							}
							int num3 = 0;
							num2 = 124;
							continue;
						}
						case 136:
						{
							if (num >= 4)
							{
								num2 = 90;
								continue;
							}
							int num3 = 0;
							num2 = 43;
							continue;
						}
						case 137:
							goto IL_0C55;
						case 138:
							num = 0;
							num2 = 127;
							continue;
						case 139:
							num = 0;
							num2 = 72;
							continue;
						case 140:
							goto IL_0A3B;
						case 141:
						{
							int num3;
							int[] array5;
							if (num3 >= array5.Length)
							{
								num2 = 130;
								continue;
							}
							StdEntropyCoder.ᜮ[(array5[num] << 4) | array5[num3]] = 6;
							num3++;
							num2 = 109;
							continue;
						}
						case 142:
							goto IL_0AE2;
						case 143:
							goto IL_0C1B;
						case 144:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_1180;
							default:
								if (false)
								{
								}
								num10 = -1;
								goto IL_0A93;
							}
							break;
						}
						break;
						IL_04EF:
						num2 = 107;
						continue;
						IL_0526:
						num2 = 18;
						continue;
						IL_1180:
						if (num8 < -1)
						{
							num2 = 115;
							continue;
						}
						num2 = 42;
						continue;
						IL_06AB:
						num2 = 135;
						continue;
						IL_06E3:
						num2 = 46;
						continue;
						IL_0708:
						num2 = 21;
						continue;
						IL_07A6:
						num2 = 74;
						continue;
						IL_07FF:
						num2 = 68;
						continue;
						IL_0851:
						num2 = 2;
						continue;
						IL_08EE:
						num2 = 136;
						continue;
						IL_0957:
						num2 = 28;
						continue;
						IL_0A3B:
						num2 = 24;
						continue;
						IL_0A93:
						num8 = num10;
						num2 = 116;
						continue;
						IL_0ABA:
						num2 = 79;
						continue;
						IL_0AE2:
						num2 = 34;
						continue;
						IL_0B2C:
						num2 = 60;
						continue;
						IL_0B68:
						num8 = num4;
						num7 = num13 * (1 - 2 * num17) + num12 * (1 - 2 * num16);
						num2 = 132;
						continue;
						IL_0BD4:
						num2 = 19;
						continue;
						IL_0C1B:
						num2 = 112;
						continue;
						IL_0C55:
						num2 = 44;
						continue;
						IL_0C7A:
						num2 = 4;
						continue;
						IL_0D40:
						num7 = num9;
						StdEntropyCoder.ᜯ[num] = array4[(num8 + 1 << 3) | (num7 + 1)];
						num++;
						num2 = 61;
						continue;
						IL_0EC5:
						num2 = 53;
						continue;
						IL_0F10:
						num2 = 118;
						continue;
						IL_0F48:
						num2 = 141;
						continue;
						IL_0F6F:
						num2 = 121;
						continue;
						IL_0FEE:
						num2 = 73;
						continue;
						IL_1061:
						num2 = 49;
						continue;
						IL_1086:
						num2 = 41;
						continue;
						IL_1101:
						num2 = 125;
						continue;
						IL_1199:
						num2 = 32;
						continue;
						IL_11D3:
						num2 = 91;
						continue;
						IL_11F8:
						num2 = 92;
						continue;
						IL_121F:
						num2 = 117;
						continue;
						IL_1247:
						num7 = num11;
						num2 = 26;
						continue;
						IL_1296:
						num2 = 78;
						continue;
						IL_12D2:
						num2 = 87;
					}
				}
				return;
			}
		}

		// Token: 0x04004C67 RID: 19559
		private const bool ᜀ = false;

		// Token: 0x04004C68 RID: 19560
		public const string THREADS_PROP_NAME = "jj2000.j2k.entropy.encoder.StdEntropyCoder.nthreads";

		// Token: 0x04004C69 RID: 19561
		public const string DEF_THREADS_NUM = "0";

		// Token: 0x04004C6A RID: 19562
		public const int THREADS_PRIORITY_INC = 0;

		// Token: 0x04004C6B RID: 19563
		private const int ᜁ = 8;

		// Token: 0x04004C6C RID: 19564
		private const int ᜂ = 9;

		// Token: 0x04004C6D RID: 19565
		private const int ᜃ = 15;

		// Token: 0x04004C6E RID: 19566
		private const int ᜄ = 31;

		// Token: 0x04004C6F RID: 19567
		private const int ᜅ = -2147483648;

		// Token: 0x04004C70 RID: 19568
		private const int ᜆ = 9;

		// Token: 0x04004C71 RID: 19569
		private const int ᜇ = 19;

		// Token: 0x04004C72 RID: 19570
		private const int ᜈ = 1;

		// Token: 0x04004C73 RID: 19571
		private const int ᜉ = 0;

		// Token: 0x04004C74 RID: 19572
		private const int ᜊ = 16;

		// Token: 0x04004C75 RID: 19573
		private const int ᜋ = 32768;

		// Token: 0x04004C76 RID: 19574
		private const int ᜌ = 16384;

		// Token: 0x04004C77 RID: 19575
		private const int ᜍ = 8192;

		// Token: 0x04004C78 RID: 19576
		private const int ᜎ = 4096;

		// Token: 0x04004C79 RID: 19577
		private const int ᜏ = 2048;

		// Token: 0x04004C7A RID: 19578
		private const int ᜐ = 1024;

		// Token: 0x04004C7B RID: 19579
		private const int ᜑ = 512;

		// Token: 0x04004C7C RID: 19580
		private const int \u1712 = 256;

		// Token: 0x04004C7D RID: 19581
		private const int \u1713 = 128;

		// Token: 0x04004C7E RID: 19582
		private const int \u1714 = 64;

		// Token: 0x04004C7F RID: 19583
		private const int \u1715 = 32;

		// Token: 0x04004C80 RID: 19584
		private const int \u1716 = 16;

		// Token: 0x04004C81 RID: 19585
		private const int \u1717 = 8;

		// Token: 0x04004C82 RID: 19586
		private const int \u1718 = 4;

		// Token: 0x04004C83 RID: 19587
		private const int \u1719 = 2;

		// Token: 0x04004C84 RID: 19588
		private const int \u171A = 1;

		// Token: 0x04004C85 RID: 19589
		private const int \u171B = 255;

		// Token: 0x04004C86 RID: 19590
		private const int \u171C = 4;

		// Token: 0x04004C87 RID: 19591
		private const int \u171D = 7;

		// Token: 0x04004C88 RID: 19592
		private const int \u171E = 13;

		// Token: 0x04004C89 RID: 19593
		private Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util.ThreadPool ᜟ;

		// Token: 0x04004C8A RID: 19594
		private ArrayList ᜠ;

		// Token: 0x04004C8B RID: 19595
		private ArrayList[] ᜡ;

		// Token: 0x04004C8C RID: 19596
		private int[] ᜢ;

		// Token: 0x04004C8D RID: 19597
		private bool[] ᜣ;

		// Token: 0x04004C8E RID: 19598
		private MQCoder[] ᜤ;

		// Token: 0x04004C8F RID: 19599
		private spr\u2166[] ᜥ;

		// Token: 0x04004C90 RID: 19600
		private ByteOutputBuffer[] ᜦ;

		// Token: 0x04004C91 RID: 19601
		private CBlkSizeSpec ᜧ;

		// Token: 0x04004C92 RID: 19602
		private PrecinctSizeSpec ᜨ;

		// Token: 0x04004C93 RID: 19603
		public StringSpec bms;

		// Token: 0x04004C94 RID: 19604
		public StringSpec mqrs;

		// Token: 0x04004C95 RID: 19605
		public StringSpec rts;

		// Token: 0x04004C96 RID: 19606
		public StringSpec css;

		// Token: 0x04004C97 RID: 19607
		public StringSpec sss;

		// Token: 0x04004C98 RID: 19608
		public StringSpec lcs;

		// Token: 0x04004C99 RID: 19609
		public StringSpec tts;

		// Token: 0x04004C9A RID: 19610
		private int[][] ᜩ;

		// Token: 0x04004C9B RID: 19611
		private int[][] ᜪ;

		// Token: 0x04004C9C RID: 19612
		private int[][] ᜫ;

		// Token: 0x04004C9D RID: 19613
		private static readonly int[] ᜬ;

		// Token: 0x04004C9E RID: 19614
		private static readonly int[] ᜭ;

		// Token: 0x04004C9F RID: 19615
		private static readonly int[] ᜮ;

		// Token: 0x04004CA0 RID: 19616
		private static readonly int[] ᜯ;

		// Token: 0x04004CA1 RID: 19617
		private static readonly int[] ᜰ;

		// Token: 0x04004CA2 RID: 19618
		private static readonly int[] ᜱ;

		// Token: 0x04004CA3 RID: 19619
		private static readonly int[] \u1732;

		// Token: 0x04004CA4 RID: 19620
		private static readonly int[] \u1733;

		// Token: 0x04004CA5 RID: 19621
		private int[][] \u1734;

		// Token: 0x04004CA6 RID: 19622
		private static readonly int \u1735;

		// Token: 0x04004CA7 RID: 19623
		private static readonly int \u1736;

		// Token: 0x04004CA8 RID: 19624
		private static readonly int \u1737;

		// Token: 0x04004CA9 RID: 19625
		private static readonly int \u1738;

		// Token: 0x04004CAA RID: 19626
		private static readonly int \u1739;

		// Token: 0x04004CAB RID: 19627
		private static readonly int \u173A;

		// Token: 0x04004CAC RID: 19628
		private static readonly int \u173B;

		// Token: 0x04004CAD RID: 19629
		private static readonly int \u173C;

		// Token: 0x04004CAE RID: 19630
		private static readonly int \u173D;

		// Token: 0x04004CAF RID: 19631
		private static readonly int \u173E;

		// Token: 0x04004CB0 RID: 19632
		private static readonly int \u173F;

		// Token: 0x04004CB1 RID: 19633
		private static readonly int ᝀ;

		// Token: 0x04004CB2 RID: 19634
		private static readonly int ᝁ;

		// Token: 0x04004CB3 RID: 19635
		private static readonly int ᝂ;

		// Token: 0x04004CB4 RID: 19636
		private static readonly int ᝃ;

		// Token: 0x04004CB5 RID: 19637
		private static readonly int ᝄ;

		// Token: 0x04004CB6 RID: 19638
		private static readonly int ᝅ;

		// Token: 0x04004CB7 RID: 19639
		private static readonly int ᝆ;

		// Token: 0x04004CB8 RID: 19640
		private static readonly int ᝇ;

		// Token: 0x04004CB9 RID: 19641
		private static readonly int ᝈ;

		// Token: 0x04004CBA RID: 19642
		private static readonly int ᝉ;

		// Token: 0x04004CBB RID: 19643
		private static readonly int ᝊ;

		// Token: 0x04004CBC RID: 19644
		private static readonly int[] ᝋ;

		// Token: 0x04004CBD RID: 19645
		private static readonly int[] ᝌ;

		// Token: 0x04004CBE RID: 19646
		private static readonly int[] ᝍ;

		// Token: 0x04004CBF RID: 19647
		private static readonly int[] ᝎ;

		// Token: 0x04004CC0 RID: 19648
		private double[][] ᝏ;

		// Token: 0x04004CC1 RID: 19649
		private int[][] ᝐ;

		// Token: 0x04004CC2 RID: 19650
		private bool[][] ᝑ;

		// Token: 0x04004CC3 RID: 19651
		private CBlkWTData[] \u1752;

		// Token: 0x04004CC4 RID: 19652
		private int[][] \u1753;

		// Token: 0x04004CC5 RID: 19653
		private int[][] \u1754;

		// Token: 0x04004CC6 RID: 19654
		private bool[][] \u1755;

		// Token: 0x02000D2D RID: 3373
		private class ᜀ : IThreadRunnable
		{
			// Token: 0x06006634 RID: 26164 RVA: 0x00527FC8 File Offset: 0x00526FC8
			private void ᜀ(StdEntropyCoder A_0)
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
				this.ᜀ = A_0;
			}

			// Token: 0x06006635 RID: 26165 RVA: 0x0052800C File Offset: 0x0052700C
			public virtual int ᜀ()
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
				return this.ᜁ;
			}

			// Token: 0x06006636 RID: 26166 RVA: 0x00528050 File Offset: 0x00527050
			public StdEntropyCoder ᜁ()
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
				return this.ᜀ;
			}

			// Token: 0x06006637 RID: 26167 RVA: 0x00528094 File Offset: 0x00527094
			internal ᜀ(StdEntropyCoder A_0, int A_1)
			{
				this.ᜀ(A_0);
				this.ᜁ = A_1;
			}

			// Token: 0x06006638 RID: 26168 RVA: 0x005280B8 File Offset: 0x005270B8
			public virtual void ᜂ()
			{
				try
				{
					switch (1 == 1)
					{
					}
					if (false)
					{
					}
					StdEntropyCoder.ᜀ(this.ᜃ, this.ᜂ, this.ᜁ().\u1752[this.ᜁ], this.ᜁ().ᜤ[this.ᜁ], this.ᜁ().ᜥ[this.ᜁ], this.ᜁ().ᜦ[this.ᜁ], this.ᜁ().\u1734[this.ᜁ], this.ᜁ().ᝏ[this.ᜁ], this.ᜁ().ᝐ[this.ᜁ], this.ᜁ().ᝑ[this.ᜁ], this.ᜁ().\u1753[this.ᜁ], this.ᜁ().\u1754[this.ᜁ], this.ᜄ, this.ᜅ, this.ᜆ, this.ᜇ);
				}
				finally
				{
					this.ᜁ().ᜡ[this.ᜃ].Add(this);
				}
				if (true)
				{
				}
			}

			// Token: 0x06006639 RID: 26169 RVA: 0x005281FC File Offset: 0x005271FC
			internal virtual long ᜀ(int A_0)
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
				return 0L;
			}

			// Token: 0x04004CC7 RID: 19655
			private StdEntropyCoder ᜀ;

			// Token: 0x04004CC8 RID: 19656
			private int ᜁ;

			// Token: 0x04004CC9 RID: 19657
			internal CBlkRateDistStats ᜂ;

			// Token: 0x04004CCA RID: 19658
			internal int ᜃ;

			// Token: 0x04004CCB RID: 19659
			internal int ᜄ;

			// Token: 0x04004CCC RID: 19660
			internal bool ᜅ;

			// Token: 0x04004CCD RID: 19661
			internal int ᜆ;

			// Token: 0x04004CCE RID: 19662
			internal int ᜇ;
		}
	}
}
