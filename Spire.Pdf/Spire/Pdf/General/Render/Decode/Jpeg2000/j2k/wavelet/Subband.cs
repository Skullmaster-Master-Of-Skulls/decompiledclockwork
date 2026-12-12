using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet
{
	// Token: 0x02000D19 RID: 3353
	public abstract class Subband
	{
		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06006583 RID: 25987
		public abstract Subband Parent { get; }

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06006584 RID: 25988
		public abstract Subband LL { get; }

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06006585 RID: 25989
		public abstract Subband HL { get; }

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x06006586 RID: 25990
		public abstract Subband LH { get; }

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x06006587 RID: 25991
		public abstract Subband HH { get; }

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x06006588 RID: 25992 RVA: 0x0050C958 File Offset: 0x0050B958
		public virtual Subband NextResLevel
		{
			get
			{
				int num = 5;
				for (;;)
				{
					Subband subband;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						switch (num)
						{
						case 0:
							if (subband == null)
							{
								num = 7;
								continue;
							}
							num = 9;
							continue;
						case 1:
							goto IL_00C2;
						case 2:
							if (!subband.isNode)
							{
								num = 4;
								continue;
							}
							subband = subband.LL;
							num = 1;
							continue;
						case 3:
							goto IL_00C2;
						case 4:
							return subband;
						case 6:
							if (true)
							{
							}
							subband = subband.HL;
							num = 3;
							continue;
						case 7:
							goto IL_011D;
						case 8:
							goto IL_0068;
						case 9:
							if (subband.resLvl != this.resLvl)
							{
								num = 6;
								continue;
							}
							goto IL_00FA;
						case 10:
							goto IL_00B6;
						}
						if (this.level == 0)
						{
							num = 8;
							continue;
						}
						subband = this;
						num = 10;
						continue;
						IL_00C2:
						num = 2;
						continue;
					}
					IL_00FA:
					subband = subband.Parent;
					num = 0;
					continue;
					IL_00B6:
					goto IL_00FA;
				}
				IL_0068:
				return null;
				IL_011D:
				return null;
			}
		}

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06006589 RID: 25993
		public abstract WaveletFilter HorWFilter { get; }

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x0600658A RID: 25994
		public abstract WaveletFilter VerWFilter { get; }

		// Token: 0x0600658B RID: 25995
		protected internal abstract Subband split(WaveletFilter hfilter, WaveletFilter vfilter);

		// Token: 0x0600658C RID: 25996 RVA: 0x0050CA88 File Offset: 0x0050BA88
		protected internal virtual void initChilds()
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
			Subband ll = this.LL;
			Subband hl = this.HL;
			Subband lh = this.LH;
			Subband hh = this.HH;
			ll.level = this.level + 1;
			ll.ulcx = this.ulcx + 1 >> 1;
			ll.ulcy = this.ulcy + 1 >> 1;
			ll.ulx = this.ulx;
			ll.uly = this.uly;
			ll.w = (this.ulcx + this.w + 1 >> 1) - ll.ulcx;
			ll.h = (this.ulcy + this.h + 1 >> 1) - ll.ulcy;
			ll.resLvl = ((this.orientation == 0) ? (this.resLvl - 1) : this.resLvl);
			ll.anGainExp = this.anGainExp;
			ll.sbandIdx = this.sbandIdx << 2;
			hl.orientation = 1;
			hl.level = ll.level;
			hl.ulcx = this.ulcx >> 1;
			hl.ulcy = ll.ulcy;
			hl.ulx = this.ulx + ll.w;
			hl.uly = this.uly;
			hl.w = (this.ulcx + this.w >> 1) - hl.ulcx;
			hl.h = ll.h;
			hl.resLvl = this.resLvl;
			hl.anGainExp = this.anGainExp + 1;
			hl.sbandIdx = (this.sbandIdx << 2) + 1;
			lh.orientation = 2;
			lh.level = ll.level;
			lh.ulcx = ll.ulcx;
			lh.ulcy = this.ulcy >> 1;
			lh.ulx = this.ulx;
			lh.uly = this.uly + ll.h;
			lh.w = ll.w;
			lh.h = (this.ulcy + this.h >> 1) - lh.ulcy;
			lh.resLvl = this.resLvl;
			lh.anGainExp = this.anGainExp + 1;
			lh.sbandIdx = (this.sbandIdx << 2) + 2;
			hh.orientation = 3;
			hh.level = ll.level;
			hh.ulcx = hl.ulcx;
			hh.ulcy = lh.ulcy;
			hh.ulx = hl.ulx;
			hh.uly = lh.uly;
			hh.w = hl.w;
			hh.h = lh.h;
			hh.resLvl = this.resLvl;
			hh.anGainExp = this.anGainExp + 2;
			hh.sbandIdx = (this.sbandIdx << 2) + 3;
		}

		// Token: 0x0600658D RID: 25997 RVA: 0x0050CD60 File Offset: 0x0050BD60
		public Subband()
		{
		}

		// Token: 0x0600658E RID: 25998 RVA: 0x0050CD74 File Offset: 0x0050BD74
		public Subband(int w, int h, int ulcx, int ulcy, int lvls, WaveletFilter[] hfilters, WaveletFilter[] vfilters)
		{
			this.w = w;
			this.h = h;
			this.ulcx = ulcx;
			this.ulcy = ulcy;
			this.resLvl = lvls;
			Subband subband = this;
			for (int i = 0; i < lvls; i++)
			{
				int num = ((subband.resLvl <= hfilters.Length) ? (subband.resLvl - 1) : (hfilters.Length - 1));
				int num2 = ((subband.resLvl <= vfilters.Length) ? (subband.resLvl - 1) : (vfilters.Length - 1));
				subband = subband.split(hfilters[num], vfilters[num2]);
			}
		}

		// Token: 0x0600658F RID: 25999 RVA: 0x0050CE10 File Offset: 0x0050BE10
		public virtual Subband nextSubband()
		{
			int num = 17;
			int num2 = 14;
			Subband subband;
			for (;;)
			{
				int num4;
				switch (num2)
				{
				case 0:
					goto IL_00D2;
				case 1:
					goto IL_0208;
				case 2:
					goto IL_010F;
				case 3:
				{
					int num3;
					switch (num3)
					{
					case 0:
						subband = subband.Parent;
						num2 = 19;
						continue;
					case 1:
						subband = subband.Parent.LH;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0122;
						default:
							if (false)
							{
							}
							num2 = 17;
							continue;
						}
						break;
					case 2:
						subband = subband.Parent.HH;
						num2 = 24;
						continue;
					default:
						num2 = 8;
						continue;
					}
					break;
				}
				case 4:
					if (subband.resLvl != this.resLvl)
					{
						num2 = 1;
						continue;
					}
					subband = subband.HL;
					num2 = 2;
					continue;
				case 5:
					if (true)
					{
					}
					switch (num4)
					{
					case 0:
						subband = this.Parent;
						num2 = 10;
						continue;
					case 1:
						goto IL_01B9;
					case 2:
						goto IL_017B;
					case 3:
						subband = this;
						num2 = 16;
						continue;
					default:
						num2 = 9;
						continue;
					}
					break;
				case 6:
					if (!subband.isNode)
					{
						goto IL_0122;
					}
					subband = subband.LL;
					num2 = 18;
					continue;
				case 7:
					if (subband.orientation != 3)
					{
						num2 = 13;
						continue;
					}
					subband = subband.Parent;
					num2 = 12;
					continue;
				case 8:
					num2 = 11;
					continue;
				case 9:
					num2 = 23;
					continue;
				case 10:
					if (subband != null)
					{
						num2 = 15;
						continue;
					}
					goto IL_0163;
				case 11:
					goto IL_00A9;
				case 12:
					goto IL_0295;
				case 13:
				{
					int num3 = subband.orientation;
					num2 = 3;
					continue;
				}
				case 15:
					num2 = 20;
					continue;
				case 16:
					goto IL_0295;
				case 17:
					goto IL_010F;
				case 18:
					goto IL_010F;
				case 19:
					if (subband != null)
					{
						num2 = 25;
						continue;
					}
					goto IL_009C;
				case 20:
					if (subband.resLvl != this.resLvl)
					{
						num2 = 0;
						continue;
					}
					goto IL_018D;
				case 21:
					return subband;
				case 22:
					goto IL_0097;
				case 23:
					goto IL_00F6;
				case 24:
					goto IL_010F;
				case 25:
					num2 = 4;
					continue;
				}
				if (this.isNode)
				{
					num2 = 22;
					continue;
				}
				num4 = this.orientation;
				num2 = 5;
				continue;
				IL_010F:
				num2 = 6;
				continue;
				IL_0122:
				num2 = 21;
				continue;
				IL_0295:
				num2 = 7;
			}
			IL_0097:
			throw new ArgumentException();
			IL_009C:
			return null;
			IL_00A9:
			throw new ApplicationException(PdfNamedAction.b("횎ﺐ\ue692떔ﾖ\uf898\ued9a\uf89c뾞잠첢키즦춨讪첬辮펰욲튴鞶킸햺鶼\uf5be诀\uf1c2\uf5c4\uf7c6杻", num));
			IL_00D2:
			goto IL_0163;
			IL_00F6:
			throw new ApplicationException(PdfNamedAction.b("횎ﺐ\ue692떔ﾖ\uf898\ued9a\uf89c뾞잠첢키즦춨讪첬辮펰욲튴鞶킸햺鶼\uf5be诀\uf1c2\uf5c4\uf7c6杻", num));
			IL_0163:
			return null;
			IL_017B:
			return this.Parent.HH;
			IL_018D:
			return subband.HL;
			IL_01B9:
			return this.Parent.LH;
			IL_0208:
			goto IL_009C;
		}

		// Token: 0x06006590 RID: 26000 RVA: 0x0050D130 File Offset: 0x0050C130
		public virtual Subband getSubbandByIdx(int rl, int sbi)
		{
			int num = 19;
			Subband subband;
			for (;;)
			{
				subband = this;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 2;
						continue;
					case 1:
						if (rl <= subband.resLvl)
						{
							num2 = 9;
							continue;
						}
						goto IL_00FF;
					case 2:
						if (sbi == subband.sbandIdx)
						{
							num2 = 10;
							continue;
						}
						goto IL_01A6;
					case 3:
						num2 = 12;
						continue;
					case 4:
						goto IL_008E;
					case 5:
						goto IL_00B2;
					case 6:
						goto IL_020A;
					case 7:
						if (subband.resLvl >= rl)
						{
							num2 = 3;
							continue;
						}
						subband = subband.Parent;
						num2 = 17;
						continue;
					case 8:
						goto IL_00B2;
					case 9:
						num2 = 19;
						continue;
					case 10:
						return subband;
					case 11:
						num2 = 4;
						continue;
					case 12:
						switch (sbi)
						{
						case 0:
							return subband;
						case 1:
							goto IL_016C;
						case 2:
							goto IL_012A;
						case 3:
							goto IL_0238;
						default:
							num2 = 16;
							continue;
						}
						break;
					case 13:
						if (subband.resLvl <= rl)
						{
							num2 = 11;
							continue;
						}
						subband = subband.LL;
						num2 = 5;
						continue;
					case 14:
						subband = subband.Parent;
						num2 = 8;
						continue;
					case 15:
						if (rl == subband.resLvl)
						{
							num2 = 0;
							continue;
						}
						goto IL_01A6;
					case 16:
						goto IL_01A1;
					case 17:
						goto IL_008E;
					case 18:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01F0;
						default:
							if (false)
							{
							}
							if (subband.sbandIdx != 0)
							{
								num2 = 14;
								continue;
							}
							goto IL_00B2;
						}
						break;
					case 19:
						goto IL_01F0;
					}
					break;
					IL_008E:
					num2 = 7;
					continue;
					IL_00B2:
					num2 = 13;
					continue;
					IL_01F0:
					if (rl < 0)
					{
						if (true)
						{
						}
						num2 = 6;
						continue;
					}
					num2 = 15;
					continue;
					IL_01A6:
					num2 = 18;
				}
			}
			return subband;
			IL_00FF:
			throw new ArgumentException(PdfNamedAction.b("쎐\uf692\ue694\uf896\uf598\uee9a\ue99c\uf69e캠춢薤쮦첨\uddaa좬쎮醰\udab2\udbb4펶\udcb8쎺鶼킾듀럂\ue5c4\ua8c6꿈\uebca뿌껎뿐듒냔", num));
			IL_012A:
			return subband.LH;
			IL_016C:
			return subband.HL;
			IL_01A1:
			return subband;
			IL_020A:
			goto IL_00FF;
			IL_0238:
			return subband.HH;
		}

		// Token: 0x06006591 RID: 26001 RVA: 0x0050D37C File Offset: 0x0050C37C
		public virtual Subband getSubband(int x, int y)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_019E;
					default:
						if (false)
						{
						}
						num = 18;
						continue;
					}
					break;
				case 2:
					num = 12;
					continue;
				case 3:
					num = 19;
					continue;
				case 4:
				{
					Subband hh;
					if (x < hh.ulx)
					{
						num = 3;
						continue;
					}
					num = 13;
					continue;
				}
				case 5:
				{
					Subband subband;
					if (!subband.isNode)
					{
						num = 8;
						continue;
					}
					Subband hh = subband.HH;
					num = 4;
					continue;
				}
				case 6:
				{
					Subband subband = subband.LL;
					num = 10;
					continue;
				}
				case 7:
				{
					Subband subband = subband.HL;
					num = 20;
					continue;
				}
				case 8:
				{
					Subband subband;
					return subband;
				}
				case 9:
					num = 17;
					continue;
				case 10:
					goto IL_014D;
				case 11:
					goto IL_014D;
				case 12:
				{
					if (y >= this.uly + this.h)
					{
						num = 15;
						continue;
					}
					Subband subband = this;
					num = 16;
					continue;
				}
				case 13:
				{
					Subband hh;
					if (y < hh.uly)
					{
						num = 7;
						continue;
					}
					Subband subband = subband.HH;
					num = 11;
					continue;
				}
				case 14:
					goto IL_014D;
				case 15:
					goto IL_00F8;
				case 16:
					goto IL_014D;
				case 17:
					if (y >= this.uly)
					{
						num = 0;
						continue;
					}
					goto IL_019E;
				case 18:
					if (x < this.ulx + this.w)
					{
						num = 2;
						continue;
					}
					goto IL_019E;
				case 19:
				{
					Subband hh;
					if (y < hh.uly)
					{
						num = 6;
						continue;
					}
					Subband subband = subband.LH;
					num = 14;
					continue;
				}
				case 20:
					goto IL_014D;
				}
				if (x >= this.ulx)
				{
					num = 9;
					continue;
				}
				break;
				IL_014D:
				num = 5;
			}
			IL_00F8:
			IL_019E:
			if (true)
			{
			}
			throw new ArgumentException();
		}

		// Token: 0x06006592 RID: 26002 RVA: 0x0050D5B4 File Offset: 0x0050C5B4
		public override string ToString()
		{
			int num = 7;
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
				PdfNamedAction.b("\uf284몆", num),
				this.w,
				PdfNamedAction.b("ꦄ\uef86뒈", num),
				this.h,
				PdfNamedAction.b("ꦄ\uf286\ue588\uf38a낌", num),
				this.ulx,
				PdfNamedAction.b("ꦄ\uf286\ue588\uf28a낌", num),
				this.uly,
				PdfNamedAction.b("ꦄ\uf286\ue588\ue88a\uf58c늎", num),
				this.ulcx,
				PdfNamedAction.b("ꦄ\uf286\ue588\ue88a\uf48c늎", num),
				this.ulcy,
				PdfNamedAction.b("ꦄ\uee86\ued88\uf38a낌", num),
				this.sbandIdx,
				PdfNamedAction.b("ꦄ\ue886ﮈ\ue28a\ue88c\ue18e\ue590꺒", num),
				this.orientation,
				PdfNamedAction.b("ꦄ\ue986\ue688\uef8a\ue88c늎", num),
				this.isNode,
				PdfNamedAction.b("ꦄ\ueb86\uec88ﶊ\ue88c\ue38e겐", num),
				this.level,
				PdfNamedAction.b("ꦄ\uf586\uec88\uf88a소年\ufd90꺒", num),
				this.resLvl,
				PdfNamedAction.b("ꦄ\ue986\ue688\ue68a캌춎\ufd90\uf892슔ꪖ", num),
				this.nomCBlkW,
				PdfNamedAction.b("ꦄ\ue986\ue688\ue68a캌춎\ufd90\uf892\udd94ꪖ", num),
				this.nomCBlkH,
				PdfNamedAction.b("ꦄ\ue986ﲈ\ue68a캌\ued8e겐", num),
				this.numCb
			});
		}

		// Token: 0x04004B88 RID: 19336
		public const int WT_ORIENT_LL = 0;

		// Token: 0x04004B89 RID: 19337
		public const int WT_ORIENT_HL = 1;

		// Token: 0x04004B8A RID: 19338
		public const int WT_ORIENT_LH = 2;

		// Token: 0x04004B8B RID: 19339
		public const int WT_ORIENT_HH = 3;

		// Token: 0x04004B8C RID: 19340
		public bool isNode;

		// Token: 0x04004B8D RID: 19341
		public int orientation;

		// Token: 0x04004B8E RID: 19342
		public int level;

		// Token: 0x04004B8F RID: 19343
		public int resLvl;

		// Token: 0x04004B90 RID: 19344
		private int \u2460\u008F\u0099\u0094;

		// Token: 0x04004B91 RID: 19345
		public Coord numCb;

		// Token: 0x04004B92 RID: 19346
		public int anGainExp;

		// Token: 0x04004B93 RID: 19347
		private long[] \u2460\u009F\u0092\u009B;

		// Token: 0x04004B94 RID: 19348
		public int sbandIdx;

		// Token: 0x04004B95 RID: 19349
		public int ulcx;

		// Token: 0x04004B96 RID: 19350
		public int ulcy;

		// Token: 0x04004B97 RID: 19351
		private string[] \u25D8\u00AF\u00AB\u0093;

		// Token: 0x04004B98 RID: 19352
		public int ulx;

		// Token: 0x04004B99 RID: 19353
		public int uly;

		// Token: 0x04004B9A RID: 19354
		public int w;

		// Token: 0x04004B9B RID: 19355
		public int h;

		// Token: 0x04004B9C RID: 19356
		public int nomCBlkW;

		// Token: 0x04004B9D RID: 19357
		public int nomCBlkH;
	}
}
