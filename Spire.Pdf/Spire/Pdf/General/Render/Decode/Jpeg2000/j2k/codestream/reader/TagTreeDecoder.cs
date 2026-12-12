using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream.reader
{
	// Token: 0x02000026 RID: 38
	public class TagTreeDecoder
	{
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600010E RID: 270 RVA: 0x0004D010 File Offset: 0x0004C010
		public virtual int Width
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
				return this.w;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600010F RID: 271 RVA: 0x0004D054 File Offset: 0x0004C054
		public virtual int Height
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
				return this.h;
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0004D098 File Offset: 0x0004C098
		public TagTreeDecoder(int h, int w)
		{
			if (w >= 0)
			{
				if (h >= 0)
				{
					this.w = w;
					this.h = h;
					if (w != 0)
					{
						if (h != 0)
						{
							this.lvls = 1;
							while (h != 1 || w != 1)
							{
								w = w + 1 >> 1;
								h = h + 1 >> 1;
								this.lvls++;
							}
							goto IL_00C4;
						}
					}
					this.lvls = 0;
					IL_00C4:
					this.treeV = new int[this.lvls][];
					this.treeS = new int[this.lvls][];
					w = this.w;
					h = this.h;
					for (int i = 0; i < this.lvls; i++)
					{
						this.treeV[i] = new int[h * w];
						ArrayUtil.intArraySet(this.treeV[i], int.MaxValue);
						this.treeS[i] = new int[h * w];
						w = w + 1 >> 1;
						h = h + 1 >> 1;
					}
					return;
				}
			}
			throw new ArgumentException();
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0004D1B0 File Offset: 0x0004C1B0
		public virtual int update(int m, int n, int t, PktHeaderBitReader in_Renamed)
		{
			switch (0)
			{
			default:
			{
				int num = 20;
				for (;;)
				{
					int num3;
					int num2;
					int num4;
					int num5;
					int num6;
					int num7;
					switch (num)
					{
					case 0:
						num = 12;
						continue;
					case 1:
						goto IL_01F3;
					case 2:
						goto IL_01F3;
					case 3:
						num2 = num3;
						goto IL_0250;
					case 4:
						goto IL_017B;
					case 5:
						num2 = num4;
						goto IL_0250;
					case 6:
						goto IL_00A5;
					case 7:
						num4 = num5;
						num = 23;
						continue;
					case 8:
						num = 13;
						continue;
					case 9:
						if (n < this.w)
						{
							num = 17;
							continue;
						}
						goto IL_02CA;
					case 10:
						num4++;
						num = 22;
						continue;
					case 11:
						if (num3 >= num4)
						{
							num = 0;
							continue;
						}
						num4 = t;
						num = 16;
						continue;
					case 12:
						if (in_Renamed.ᜀ() == 0)
						{
							num = 10;
							continue;
						}
						num3 = num4++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0155;
						default:
							if (false)
							{
							}
							num = 6;
							continue;
						}
						break;
					case 13:
						if (num4 >= num3)
						{
							num = 15;
							continue;
						}
						num = 5;
						continue;
					case 14:
						num = 9;
						continue;
					case 15:
						num = 3;
						continue;
					case 16:
						goto IL_0180;
					case 17:
						if (true)
						{
						}
						goto IL_0155;
					case 18:
						if (t < 0)
						{
							num = 4;
							continue;
						}
						num6 = this.lvls - 1;
						num5 = this.treeS[num6][0];
						num7 = (m >> num6) * (this.w + (1 << num6) - 1 >> num6) + (n >> num6);
						num = 2;
						continue;
					case 19:
						goto IL_0180;
					case 21:
						if (num6 > 0)
						{
							num = 8;
							continue;
						}
						return num3;
					case 22:
						goto IL_00A5;
					case 23:
						goto IL_00A5;
					case 24:
						if (num4 < num5)
						{
							num = 7;
							continue;
						}
						goto IL_00A5;
					case 25:
						if (t <= num4)
						{
							num = 19;
							continue;
						}
						num = 11;
						continue;
					}
					if (m < this.h)
					{
						num = 14;
						continue;
					}
					break;
					IL_00A5:
					num = 25;
					continue;
					IL_0155:
					num = 18;
					continue;
					IL_0180:
					this.treeS[num6][num7] = num4;
					this.treeV[num6][num7] = num3;
					num = 21;
					continue;
					IL_01F3:
					num4 = this.treeS[num6][num7];
					num3 = this.treeV[num6][num7];
					num = 24;
					continue;
					IL_0250:
					num5 = num2;
					num6--;
					num7 = (m >> num6) * (this.w + (1 << num6) - 1 >> num6) + (n >> num6);
					num = 1;
				}
				IL_017B:
				IL_02CA:
				throw new ArgumentException();
			}
			}
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0004D4DC File Offset: 0x0004C4DC
		public virtual int getValue(int m, int n)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0080;
				case 1:
					num = 2;
					continue;
				case 2:
					if (n >= this.w)
					{
						goto IL_0070;
					}
					goto IL_0082;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0070:
					if (true)
					{
					}
					num = 0;
					break;
				default:
					if (false)
					{
					}
					if (m >= this.h)
					{
						goto IL_0059;
					}
					num = 1;
					break;
				}
			}
			IL_0059:
			throw new ArgumentException();
			IL_0080:
			goto IL_0059;
			IL_0082:
			return this.treeV[0][m * this.w + n];
		}

		// Token: 0x04000149 RID: 329
		private bool \u2460\u00AF\u0099\u008A;

		// Token: 0x0400014A RID: 330
		protected internal int w;

		// Token: 0x0400014B RID: 331
		protected internal int h;

		// Token: 0x0400014C RID: 332
		protected internal int lvls;

		// Token: 0x0400014D RID: 333
		protected internal int[][] treeV;

		// Token: 0x0400014E RID: 334
		protected internal int[][] treeS;
	}
}
