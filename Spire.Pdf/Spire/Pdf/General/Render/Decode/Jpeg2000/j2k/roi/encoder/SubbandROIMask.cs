using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.roi.encoder
{
	// Token: 0x02000199 RID: 409
	public abstract class SubbandROIMask
	{
		// Token: 0x06000B94 RID: 2964 RVA: 0x000C7308 File Offset: 0x000C6308
		public SubbandROIMask(int ulx, int uly, int w, int h)
		{
			this.ulx = ulx;
			this.uly = uly;
			this.w = w;
			this.h = h;
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x000C7338 File Offset: 0x000C6338
		public virtual SubbandROIMask getSubbandRectROIMask(int x, int y)
		{
			int num = 14;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_014B;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_012A;
					default:
					{
						if (false)
						{
						}
						SubbandROIMask subbandROIMask = subbandROIMask.ll;
						num = 13;
						continue;
					}
					}
					break;
				case 2:
					num = 6;
					continue;
				case 3:
					goto IL_00F6;
				case 4:
					goto IL_014B;
				case 5:
				{
					SubbandROIMask subbandROIMask;
					return subbandROIMask;
				}
				case 6:
					if (x < this.ulx + this.w)
					{
						goto IL_012A;
					}
					goto IL_01A6;
				case 7:
				{
					SubbandROIMask subbandROIMask2;
					if (y < subbandROIMask2.uly)
					{
						num = 17;
						continue;
					}
					SubbandROIMask subbandROIMask = subbandROIMask.hh;
					num = 0;
					continue;
				}
				case 8:
					num = 10;
					continue;
				case 9:
					num = 18;
					continue;
				case 10:
				{
					SubbandROIMask subbandROIMask2;
					if (y < subbandROIMask2.uly)
					{
						num = 1;
						continue;
					}
					SubbandROIMask subbandROIMask = subbandROIMask.lh;
					num = 15;
					continue;
				}
				case 11:
					num = 16;
					continue;
				case 12:
				{
					SubbandROIMask subbandROIMask2;
					if (x < subbandROIMask2.ulx)
					{
						num = 8;
						continue;
					}
					num = 7;
					continue;
				}
				case 13:
					goto IL_014B;
				case 15:
					goto IL_014B;
				case 16:
					if (y >= this.uly)
					{
						num = 2;
						continue;
					}
					goto IL_01A6;
				case 17:
				{
					SubbandROIMask subbandROIMask = subbandROIMask.hl;
					num = 20;
					continue;
				}
				case 18:
				{
					if (true)
					{
					}
					if (y >= this.uly + this.h)
					{
						num = 3;
						continue;
					}
					SubbandROIMask subbandROIMask = this;
					num = 4;
					continue;
				}
				case 19:
				{
					SubbandROIMask subbandROIMask;
					if (!subbandROIMask.isNode)
					{
						num = 5;
						continue;
					}
					SubbandROIMask subbandROIMask2 = subbandROIMask.hh;
					num = 12;
					continue;
				}
				case 20:
					goto IL_014B;
				}
				if (x >= this.ulx)
				{
					num = 11;
					continue;
				}
				break;
				IL_012A:
				num = 9;
				continue;
				IL_014B:
				num = 19;
			}
			IL_00F6:
			IL_01A6:
			throw new ArgumentException();
		}

		// Token: 0x04000BEC RID: 3052
		protected internal SubbandROIMask ll;

		// Token: 0x04000BED RID: 3053
		protected internal SubbandROIMask lh;

		// Token: 0x04000BEE RID: 3054
		protected internal SubbandROIMask hl;

		// Token: 0x04000BEF RID: 3055
		protected internal SubbandROIMask hh;

		// Token: 0x04000BF0 RID: 3056
		private bool \u2609\u00A4\u00AD\u009A;

		// Token: 0x04000BF1 RID: 3057
		protected internal bool isNode;

		// Token: 0x04000BF2 RID: 3058
		public int ulx;

		// Token: 0x04000BF3 RID: 3059
		public int uly;

		// Token: 0x04000BF4 RID: 3060
		public int w;

		// Token: 0x04000BF5 RID: 3061
		public int h;
	}
}
