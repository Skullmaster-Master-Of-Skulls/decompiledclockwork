using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy.encoder
{
	// Token: 0x02000D26 RID: 3366
	public class CBlkRateDistStats : CodedCBlk
	{
		// Token: 0x060065EB RID: 26091 RVA: 0x0051719C File Offset: 0x0051619C
		public CBlkRateDistStats()
		{
		}

		// Token: 0x060065EC RID: 26092 RVA: 0x005171B0 File Offset: 0x005161B0
		public CBlkRateDistStats(int m, int n, int skipMSBP, byte[] data, int[] rates, double[] dists, bool[] termp, int np, bool inclast)
			: base(m, n, skipMSBP, data)
		{
			this.selectConvexHull(rates, dists, termp, np, inclast);
		}

		// Token: 0x060065ED RID: 26093 RVA: 0x005171D8 File Offset: 0x005161D8
		public virtual void selectConvexHull(int[] rates, double[] dists, bool[] termp, int n, bool inclast)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num = 0;
					int num2 = 18;
					for (;;)
					{
						int num3;
						double num4;
						int num5;
						int num6;
						int num7;
						float num8;
						float num9;
						int num10;
						switch (num2)
						{
						case 0:
							num2 = 35;
							continue;
						case 1:
							num2 = 9;
							continue;
						case 2:
							if (rates[num3] > 0)
							{
								num2 = 32;
								continue;
							}
							this.truncDists[num3] = -1.0;
							this.truncRates[num3] = -this.truncRates[num3];
							num2 = 38;
							continue;
						case 3:
							if (n > 0)
							{
								num2 = 13;
								continue;
							}
							goto IL_01BF;
						case 4:
							goto IL_05D1;
						case 5:
							this.isTermPass = new bool[n];
							Array.Copy(termp, 0, this.isTermPass, 0, n);
							num2 = 37;
							continue;
						case 6:
							num2 = 23;
							continue;
						case 7:
							num2 = 12;
							continue;
						case 8:
							if (num4 >= 0.0)
							{
								num2 = 6;
								continue;
							}
							goto IL_04F8;
						case 9:
							if (num5 <= 0)
							{
								goto IL_0417;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0364;
							default:
								if (false)
								{
								}
								num2 = 31;
								continue;
							}
							break;
						case 10:
							num2 = 22;
							continue;
						case 11:
							goto IL_0259;
						case 12:
							if (num6 >= 0)
							{
								num2 = 41;
								continue;
							}
							num5 = rates[num3];
							num4 = dists[num3];
							num2 = 47;
							continue;
						case 13:
							num2 = 33;
							continue;
						case 14:
							goto IL_02CB;
						case 15:
							goto IL_03CA;
						case 16:
							if (num6 < 0)
							{
								num2 = 40;
								continue;
							}
							this.truncSlopes[num7] = (float)((dists[num3] - dists[num6]) / (double)(rates[num3] - rates[num6]));
							if (true)
							{
							}
							num2 = 44;
							continue;
						case 17:
							goto IL_02CB;
						case 18:
							goto IL_0577;
						case 19:
							num2 = 21;
							continue;
						case 20:
							goto IL_0259;
						case 21:
							if (num8 >= num9)
							{
								num2 = 25;
								continue;
							}
							goto IL_05BD;
						case 22:
							if (rates[num] > 0)
							{
								num2 = 26;
								continue;
							}
							num++;
							num2 = 36;
							continue;
						case 23:
							if (num4 == 0.0)
							{
								num2 = 1;
								continue;
							}
							goto IL_0417;
						case 24:
							rates[n - 1] = -rates[n - 1];
							num10++;
							num2 = 49;
							continue;
						case 25:
							goto IL_0534;
						case 26:
							goto IL_0516;
						case 27:
							if (num6 >= 0)
							{
								num2 = 0;
								continue;
							}
							goto IL_05BD;
						case 28:
							goto IL_01AA;
						case 29:
							return;
						case 30:
							if (num < n)
							{
								num2 = 10;
								continue;
							}
							goto IL_0516;
						case 31:
							goto IL_04F8;
						case 32:
							this.truncDists[num3] = dists[num3];
							num2 = 16;
							continue;
						case 33:
							if (rates[n - 1] < 0)
							{
								num2 = 24;
								continue;
							}
							goto IL_01BF;
						case 34:
							goto IL_01AA;
						case 35:
							if (num5 > 0)
							{
								num2 = 19;
								continue;
							}
							goto IL_0534;
						case 36:
							goto IL_0577;
						case 37:
							goto IL_03CA;
						case 38:
							goto IL_0603;
						case 39:
							if (num3 >= n)
							{
								num2 = 42;
								continue;
							}
							num2 = 54;
							continue;
						case 40:
							this.truncSlopes[num7] = (float)(dists[num3] / (double)rates[num3]);
							num2 = 4;
							continue;
						case 41:
							num5 = rates[num3] - rates[num6];
							num4 = dists[num3] - dists[num6];
							num2 = 50;
							continue;
						case 42:
							num2 = 48;
							continue;
						case 43:
							num2 = 3;
							continue;
						case 44:
							goto IL_05D1;
						case 45:
							goto IL_0603;
						case 46:
							if (termp != null)
							{
								num2 = 5;
								continue;
							}
							this.isTermPass = null;
							num2 = 15;
							continue;
						case 47:
							goto IL_04A8;
						case 48:
							if (inclast)
							{
								num2 = 43;
								continue;
							}
							goto IL_01BF;
						case 49:
							goto IL_01BF;
						case 50:
							goto IL_04A8;
						case 51:
							goto IL_05EE;
						case 52:
							if (num3 >= n)
							{
								num2 = 29;
								continue;
							}
							num2 = 2;
							continue;
						case 53:
							goto IL_05EE;
						case 54:
							goto IL_0364;
						}
						break;
						IL_01AA:
						num6 = -1;
						num3 = num;
						num2 = 11;
						continue;
						IL_01BF:
						this.nTotTrunc = n;
						this.nVldTrunc = num10;
						this.truncRates = new int[n];
						this.truncDists = new double[n];
						this.truncSlopes = new float[num10];
						this.truncIdxs = new int[num10];
						num2 = 46;
						continue;
						IL_0259:
						num2 = 39;
						continue;
						IL_02CB:
						num2 = 52;
						continue;
						IL_0364:
						if (rates[num3] >= 0)
						{
							num2 = 7;
							continue;
						}
						goto IL_05EE;
						IL_03CA:
						Array.Copy(rates, 0, this.truncRates, 0, n);
						num3 = num;
						num6 = -1;
						num7 = 0;
						num2 = 17;
						continue;
						IL_0417:
						num8 = (float)(num4 / (double)num5);
						num2 = 27;
						continue;
						IL_04A8:
						num2 = 8;
						continue;
						IL_04F8:
						rates[num3] = -rates[num3];
						num10--;
						num2 = 53;
						continue;
						IL_0516:
						num10 = n - num;
						num9 = 0f;
						num2 = 34;
						continue;
						IL_0534:
						rates[num6] = -rates[num6];
						num10--;
						num2 = 28;
						continue;
						IL_0577:
						num2 = 30;
						continue;
						IL_05BD:
						num9 = num8;
						num6 = num3;
						num2 = 51;
						continue;
						IL_05D1:
						this.truncIdxs[num7] = num3;
						num7++;
						num6 = num3;
						num2 = 45;
						continue;
						IL_05EE:
						num3++;
						num2 = 20;
						continue;
						IL_0603:
						num3++;
						num2 = 14;
					}
				}
				return;
			}
		}

		// Token: 0x060065EE RID: 26094 RVA: 0x0051783C File Offset: 0x0051683C
		public override string ToString()
		{
			int num = 9;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return string.Concat(new object[]
			{
				base.ToString(),
				PdfNamedAction.b("趆ꦈ\ue58a\udb8c\ue38e\uf590잒\ue794\ue296\uf798\uf89aꂜ", num),
				this.nVldTrunc,
				PdfNamedAction.b("ꮆꦈ\ue58a\ud98c\ue08e\ue590잒\ue794\ue296\uf798\uf89aꂜ", num),
				this.nTotTrunc,
				PdfNamedAction.b("ꮆꦈ\ue58a\uf88c\ue28e뾐뎒잔\ud896킘뮚ﺜ\uf09e쒠얢쎤骦", num),
				this.nROIcoeff,
				PdfNamedAction.b("ꮆꦈ\ue58a\uf88c\ue28e뾐뎒잔\ud896킘뮚ﺜ\uf09e얠쪢쮤삦覨\udbaa첬\udcae슰횲운誶", num),
				this.nROIcp,
				PdfNamedAction.b("ꮆꦈ\uf88a\uef8c늎", num),
				this.sb.sbandIdx
			});
		}

		// Token: 0x04004C33 RID: 19507
		public SubbandAn sb;

		// Token: 0x04004C34 RID: 19508
		public int nTotTrunc;

		// Token: 0x04004C35 RID: 19509
		public int nVldTrunc;

		// Token: 0x04004C36 RID: 19510
		public int[] truncRates;

		// Token: 0x04004C37 RID: 19511
		private bool \u2593\u009C\u0099\u0097;

		// Token: 0x04004C38 RID: 19512
		private float \u25D8\u0083\u00A1\u0092;

		// Token: 0x04004C39 RID: 19513
		public double[] truncDists;

		// Token: 0x04004C3A RID: 19514
		public float[] truncSlopes;

		// Token: 0x04004C3B RID: 19515
		public int[] truncIdxs;

		// Token: 0x04004C3C RID: 19516
		public bool[] isTermPass;

		// Token: 0x04004C3D RID: 19517
		public int nROIcoeff;

		// Token: 0x04004C3E RID: 19518
		public int nROIcp;
	}
}
