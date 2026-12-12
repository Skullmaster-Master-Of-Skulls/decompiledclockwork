using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream.reader
{
	// Token: 0x02000027 RID: 39
	public class CBlkInfo
	{
		// Token: 0x06000113 RID: 275 RVA: 0x0004D580 File Offset: 0x0004C580
		public CBlkInfo(int ulx, int uly, int w, int h, int nl)
		{
			this.ulx = ulx;
			this.uly = uly;
			this.w = w;
			this.h = h;
			this.off = new int[nl];
			this.len = new int[nl];
			this.ntp = new int[nl];
			this.segLen = new int[nl][];
			this.pktIdx = new int[nl];
			for (int i = nl - 1; i >= 0; i--)
			{
				this.pktIdx[i] = -1;
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0004D610 File Offset: 0x0004C610
		public virtual void addNTP(int l, int newtp)
		{
			for (;;)
			{
				this.ntp[l] = newtp;
				this.ctp = 0;
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						goto IL_003C;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0092;
						default:
							if (false)
							{
							}
							if (num > l)
							{
								num2 = 3;
								continue;
							}
							this.ctp += this.ntp[num];
							num++;
							num2 = 2;
							continue;
						}
						break;
					case 2:
						goto IL_0092;
					case 3:
						return;
					}
					break;
					IL_003C:
					num2 = 1;
					continue;
					IL_0092:
					goto IL_003C;
				}
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0004D6BC File Offset: 0x0004C6BC
		public override string ToString()
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = string.Concat(new object[]
					{
						PdfNamedAction.b("궄\uf286\ue588\uf38aꆌ搜\ufd90\uea92릔\ue096떘\uf39a뒜ꊞ膠订", num),
						this.ulx,
						PdfNamedAction.b("ꦄ", num),
						this.uly,
						PdfNamedAction.b("ꦄ", num),
						this.w,
						PdfNamedAction.b("ꦄ", num),
						this.h
					});
					object obj = text;
					text = string.Concat(new object[]
					{
						obj,
						PdfNamedAction.b("겄Ꞇ", num),
						this.msbSkipped,
						PdfNamedAction.b("ꖄ쪆\uda88즊권\ued8e\uf890\ue792붔\ue496나뮚\uee9c\uf49e좠펢햤슦춨ꆪ", num)
					});
					int num2 = 5;
					for (;;)
					{
						int num3;
						int num4;
						switch (num2)
						{
						case 0:
							num3 = 0;
							num2 = 1;
							continue;
						case 1:
							goto IL_031B;
						case 2:
							if (this.segLen != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_02B4;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_018A;
							default:
								if (false)
								{
								}
								goto IL_02EE;
							}
							break;
						case 4:
							goto IL_031B;
						case 5:
							if (this.len != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_03AE;
						case 6:
							num2 = 14;
							continue;
						case 7:
							if (true)
							{
							}
							goto IL_02EE;
						case 8:
							if (num4 >= this.segLen[num3].Length)
							{
								num2 = 10;
								continue;
							}
							goto IL_018A;
						case 9:
							goto IL_0341;
						case 10:
							text += PdfNamedAction.b("\uf884", num);
							num2 = 12;
							continue;
						case 11:
						{
							if (num3 >= this.len.Length)
							{
								num2 = 9;
								continue;
							}
							object obj2 = text;
							text = string.Concat(new object[]
							{
								obj2,
								PdfNamedAction.b("貄\ueb86뎈", num),
								num3,
								PdfNamedAction.b("ꦄꞆ愈ﾊ\uec8cﶎ\ue590ꦒ", num),
								this.off[num3],
								PdfNamedAction.b("ꦄꞆ\ue588\uee8a\ue38c떎", num),
								this.len[num3],
								PdfNamedAction.b("ꦄꞆ\ue788ﾊﶌ떎", num),
								this.ntp[num3],
								PdfNamedAction.b("ꦄꞆ麗\ue08a歷욎\uf590\ueb92ꢔ", num),
								this.pktIdx[num3]
							});
							num2 = 2;
							continue;
						}
						case 12:
							goto IL_02B4;
						case 13:
							text += PdfNamedAction.b("ꖄﲆꦈ", num);
							num4 = 0;
							num2 = 3;
							continue;
						case 14:
							if (this.segLen[num3] != null)
							{
								num2 = 13;
								continue;
							}
							goto IL_02B4;
						}
						break;
						IL_018A:
						text = text + this.segLen[num3][num4] + PdfNamedAction.b("ꖄ", num);
						num4++;
						num2 = 7;
						continue;
						IL_02B4:
						text += PdfNamedAction.b("辄", num);
						num3++;
						num2 = 4;
						continue;
						IL_02EE:
						num2 = 8;
						continue;
						IL_031B:
						num2 = 11;
					}
				}
				IL_0341:
				IL_03AE:
				return text + PdfNamedAction.b("貄\ue486ﶈﮊ낌", num) + this.ctp;
			}
			}
		}

		// Token: 0x0400014F RID: 335
		private long \u25D9\u009B\u009B\u00A9;

		// Token: 0x04000150 RID: 336
		private string \u25D9\u0092\u00AD\u0091;

		// Token: 0x04000151 RID: 337
		public int ulx;

		// Token: 0x04000152 RID: 338
		public int uly;

		// Token: 0x04000153 RID: 339
		public int w;

		// Token: 0x04000154 RID: 340
		public int h;

		// Token: 0x04000155 RID: 341
		public int msbSkipped;

		// Token: 0x04000156 RID: 342
		private string[] \u2460\u008B\u009A\u0086;

		// Token: 0x04000157 RID: 343
		public int[] len;

		// Token: 0x04000158 RID: 344
		private byte[] \u2460\u00A5\u0091\u00A8;

		// Token: 0x04000159 RID: 345
		public int[] off;

		// Token: 0x0400015A RID: 346
		public int[] ntp;

		// Token: 0x0400015B RID: 347
		public int ctp;

		// Token: 0x0400015C RID: 348
		public int[][] segLen;

		// Token: 0x0400015D RID: 349
		public int[] pktIdx;
	}
}
