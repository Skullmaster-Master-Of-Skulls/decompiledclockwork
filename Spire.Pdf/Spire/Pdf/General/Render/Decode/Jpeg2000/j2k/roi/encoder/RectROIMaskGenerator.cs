using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.roi.encoder
{
	// Token: 0x02000196 RID: 406
	public class RectROIMaskGenerator : ROIMaskGenerator
	{
		// Token: 0x06000B7A RID: 2938 RVA: 0x000C2ED0 File Offset: 0x000C1ED0
		public RectROIMaskGenerator(ROI[] ROIs, int nrc)
			: base(ROIs, nrc)
		{
			int num = ROIs.Length;
			this.ᜄ = new int[nrc];
			this.ᜅ = new SubbandRectROIMask[nrc];
			for (int i = num - 1; i >= 0; i--)
			{
				this.ᜄ[ROIs[i].comp]++;
			}
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x000C2F34 File Offset: 0x000C1F34
		public override bool getROIMask(DataBlkInt db, Subband sb, int magbits, int c)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num = db.ulx;
					int num2 = db.uly;
					int w = db.w;
					int h = db.h;
					int[] dataInt = db.DataInt;
					int num3 = 0;
					int num4 = 0;
					int num5 = 0;
					int num6 = 0;
					int num7 = 27;
					for (;;)
					{
						int num8;
						int num10;
						int num11;
						int num12;
						int[] ulxs;
						int num13;
						switch (num7)
						{
						case 0:
							goto IL_036E;
						case 1:
							if (num4 < 0)
							{
								num7 = 14;
								continue;
							}
							num7 = 39;
							continue;
						case 2:
							goto IL_04A3;
						case 3:
							num4 = h;
							num7 = 38;
							continue;
						case 4:
							num3 = 0;
							num7 = 8;
							continue;
						case 5:
							if (num3 >= w)
							{
								num7 = 26;
								continue;
							}
							goto IL_036E;
						case 6:
							goto IL_020F;
						case 7:
							if (true)
							{
							}
							num8--;
							num7 = 32;
							continue;
						case 8:
							goto IL_036E;
						case 9:
							goto IL_0159;
						case 10:
							goto IL_0159;
						case 11:
						{
							int num9;
							if (num9 < 0)
							{
								num7 = 31;
								continue;
							}
							dataInt[num10] = magbits;
							num9--;
							num10--;
							num7 = 9;
							continue;
						}
						case 12:
						{
							if (num11 < 0)
							{
								num7 = 7;
								continue;
							}
							int num9 = num12;
							num7 = 10;
							continue;
						}
						case 13:
							goto IL_03BF;
						case 14:
							num4 = 0;
							num7 = 21;
							continue;
						case 15:
							num5 = w - 1;
							num7 = 30;
							continue;
						case 16:
							if (num6 >= h)
							{
								num7 = 40;
								continue;
							}
							goto IL_03BF;
						case 17:
							if (num3 < 0)
							{
								num7 = 4;
								continue;
							}
							num7 = 5;
							continue;
						case 18:
							if (num8 < 0)
							{
								num7 = 23;
								continue;
							}
							num3 = ulxs[num8] - num;
							num7 = 17;
							continue;
						case 19:
							goto IL_02C0;
						case 20:
							if (num6 < 0)
							{
								num7 = 25;
								continue;
							}
							num7 = 16;
							continue;
						case 21:
							goto IL_0404;
						case 22:
							return false;
						case 23:
							return true;
						case 24:
							if (num5 >= w)
							{
								num7 = 15;
								continue;
							}
							goto IL_04A3;
						case 25:
							num6 = -1;
							num7 = 37;
							continue;
						case 26:
							num3 = w;
							num7 = 0;
							continue;
						case 27:
							if (!this.tileMaskMade[c])
							{
								num7 = 36;
								continue;
							}
							goto IL_047E;
						case 28:
							goto IL_047E;
						case 29:
							goto IL_048A;
						case 30:
							goto IL_04A3;
						case 31:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_048A;
							default:
								if (false)
								{
								}
								num10 -= num13;
								num11--;
								num7 = 6;
								continue;
							}
							break;
						case 32:
							goto IL_02C0;
						case 33:
							if (num5 < 0)
							{
								num7 = 34;
								continue;
							}
							num7 = 24;
							continue;
						case 34:
							num5 = -1;
							num7 = 2;
							continue;
						case 35:
							goto IL_020F;
						case 36:
							this.makeMask(sb, magbits, c);
							this.tileMaskMade[c] = true;
							num7 = 28;
							continue;
						case 37:
							goto IL_03BF;
						case 38:
							goto IL_0404;
						case 39:
							if (num4 >= h)
							{
								num7 = 3;
								continue;
							}
							goto IL_0404;
						case 40:
							num6 = h - 1;
							num7 = 13;
							continue;
						}
						break;
						IL_0159:
						num7 = 11;
						continue;
						IL_048A:
						if (!this.roiInTile)
						{
							num7 = 22;
							continue;
						}
						SubbandRectROIMask subbandRectROIMask = (SubbandRectROIMask)this.ᜅ[c].getSubbandRectROIMask(num, num2);
						ulxs = subbandRectROIMask.ulxs;
						int[] ulys = subbandRectROIMask.ulys;
						int[] lrxs = subbandRectROIMask.lrxs;
						int[] lrys = subbandRectROIMask.lrys;
						int num14 = ulxs.Length - 1;
						num -= subbandRectROIMask.ulx;
						num2 -= subbandRectROIMask.uly;
						num8 = num14;
						num7 = 19;
						continue;
						IL_020F:
						num7 = 12;
						continue;
						IL_02C0:
						num7 = 18;
						continue;
						IL_036E:
						num4 = ulys[num8] - num2;
						num7 = 1;
						continue;
						IL_03BF:
						num10 = w * num6 + num5;
						num12 = num5 - num3;
						num13 = w - num12 - 1;
						int num15 = num6 - num4;
						num11 = num15;
						num7 = 35;
						continue;
						IL_0404:
						num5 = lrxs[num8] - num;
						num7 = 33;
						continue;
						IL_047E:
						num7 = 29;
						continue;
						IL_04A3:
						num6 = lrys[num8] - num2;
						num7 = 20;
					}
				}
				return true;
			}
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x000C3434 File Offset: 0x000C2434
		public override string ToString()
		{
			int num = 8;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return PdfNamedAction.b("삅\ue987黎\uf88b꺍\ue28f\uf791\uf793\ue295聯\uf499ﮛ\ueb9d첟쎡횣蚥盛\ue5a9\ue5ab躭\uddaf펱잳\uddb5颷\uddb9\ud9bb킽ꖿ냁ꗃ닅Ꟈ룉", num);
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x000C3488 File Offset: 0x000C2488
		public override void makeMask(Subband sb, int magbits, int n)
		{
			switch (0)
			{
			default:
			{
				int num;
				for (;;)
				{
					IL_00CC:
					num = this.ᜄ[n];
					int ulcx = sb.ulcx;
					int ulcy = sb.ulcy;
					int w = sb.w;
					int h = sb.h;
					ROI[] roi_array = this.roi_array;
					this.ᜀ = new int[num];
					this.ᜁ = new int[num];
					this.ᜂ = new int[num];
					this.ᜃ = new int[num];
					num = 0;
					int num2 = roi_array.Length - 1;
					int num3 = 30;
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
							int num4;
							int num5;
							int num6;
							int num7;
							int num8;
							int num9;
							int num10;
							int num11;
							switch (num3)
							{
							case 0:
								if (num4 >= 0)
								{
									num3 = 24;
									continue;
								}
								num3 = 8;
								continue;
							case 1:
								if (num == 0)
								{
									num3 = 31;
									continue;
								}
								this.roiInTile = true;
								num3 = 6;
								continue;
							case 2:
								num4 -= ulcx;
								num5 -= ulcx;
								num6 -= ulcy;
								num7 -= ulcy;
								num3 = 0;
								continue;
							case 3:
								num3 = 21;
								continue;
							case 4:
								if (num2 < 0)
								{
									num3 = 29;
									continue;
								}
								num3 = 5;
								continue;
							case 5:
								if (roi_array[num2].comp == n)
								{
									num3 = 20;
									continue;
								}
								goto IL_03AF;
							case 6:
								goto IL_02BB;
							case 7:
								if (num4 <= ulcx + w - 1)
								{
									num3 = 16;
									continue;
								}
								goto IL_03AF;
							case 8:
								num8 = 0;
								goto IL_0286;
							case 9:
								num9 = h - 1;
								goto IL_031C;
							case 10:
								num3 = 19;
								continue;
							case 11:
								goto IL_017E;
							case 12:
								if (num5 <= w - 1)
								{
									num3 = 27;
									continue;
								}
								num3 = 26;
								continue;
							case 13:
								num9 = num7;
								goto IL_031C;
							case 14:
								num8 = num4;
								goto IL_0286;
							case 15:
								goto IL_0147;
							case 16:
								num3 = 33;
								continue;
							case 17:
								num10 = num5;
								goto IL_02D2;
							case 18:
								num3 = 32;
								continue;
							case 19:
								if (num7 >= ulcy)
								{
									num3 = 2;
									continue;
								}
								goto IL_03AF;
							case 20:
								num4 = roi_array[num2].ulx;
								num6 = roi_array[num2].uly;
								num5 = roi_array[num2].w + num4 - 1;
								num7 = roi_array[num2].h + num6 - 1;
								num3 = 7;
								continue;
							case 21:
								num11 = num6;
								goto IL_022B;
							case 22:
								num3 = 13;
								continue;
							case 23:
								num11 = 0;
								goto IL_022B;
							case 24:
								num3 = 14;
								continue;
							case 25:
								if (num6 >= 0)
								{
									num3 = 3;
									continue;
								}
								num3 = 23;
								continue;
							case 26:
								num10 = w - 1;
								goto IL_02D2;
							case 27:
								num3 = 17;
								continue;
							case 28:
								if (num7 <= h - 1)
								{
									num3 = 22;
									continue;
								}
								num3 = 9;
								continue;
							case 29:
								num3 = 1;
								continue;
							case 30:
								goto IL_0147;
							case 31:
								this.roiInTile = false;
								num3 = 11;
								continue;
							case 32:
								if (num5 >= ulcx)
								{
									goto IL_0266;
								}
								goto IL_03AF;
							case 33:
								if (num6 <= ulcy + h - 1)
								{
									num3 = 18;
									continue;
								}
								goto IL_03AF;
							case 34:
								goto IL_03AF;
							}
							goto IL_00CC;
							IL_0147:
							num3 = 4;
							continue;
							IL_022B:
							num6 = num11;
							num3 = 12;
							continue;
							IL_0286:
							num4 = num8;
							num3 = 25;
							continue;
							IL_02D2:
							num5 = num10;
							num3 = 28;
							continue;
							IL_031C:
							num7 = num9;
							this.ᜀ[num] = num4;
							this.ᜁ[num] = num6;
							this.ᜂ[num] = num5;
							this.ᜃ[num] = num7;
							num++;
							num3 = 34;
							continue;
							IL_03AF:
							if (true)
							{
							}
							num2--;
							num3 = 15;
							continue;
						}
						}
						IL_0266:
						num3 = 10;
					}
				}
				IL_017E:
				IL_02BB:
				this.ᜅ[n] = new SubbandRectROIMask(sb, this.ᜀ, this.ᜁ, this.ᜂ, this.ᜃ, num);
				return;
			}
			}
		}

		// Token: 0x04000BD0 RID: 3024
		private int[] ᜀ;

		// Token: 0x04000BD1 RID: 3025
		private int[] ᜁ;

		// Token: 0x04000BD2 RID: 3026
		private int[] ᜂ;

		// Token: 0x04000BD3 RID: 3027
		private int[] ᜃ;

		// Token: 0x04000BD4 RID: 3028
		private string \u2593ª\u008A\u0093;

		// Token: 0x04000BD5 RID: 3029
		private long \u25D9\u00AE\u0082\u009E;

		// Token: 0x04000BD6 RID: 3030
		private int[] ᜄ;

		// Token: 0x04000BD7 RID: 3031
		private SubbandRectROIMask[] ᜅ;
	}
}
