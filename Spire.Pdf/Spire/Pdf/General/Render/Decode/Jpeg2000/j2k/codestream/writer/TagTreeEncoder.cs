using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream.writer
{
	// Token: 0x02000019 RID: 25
	public class TagTreeEncoder
	{
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00044EB8 File Offset: 0x00043EB8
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

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00044EFC File Offset: 0x00043EFC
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

		// Token: 0x17000020 RID: 32
		// (set) Token: 0x0600006D RID: 109 RVA: 0x00044F40 File Offset: 0x00043F40
		public virtual int[] Values
		{
			set
			{
				int num = 11;
				for (;;)
				{
					int num2;
					int num3;
					switch (num)
					{
					case 0:
						goto IL_00A3;
					case 1:
						num = 3;
						continue;
					case 2:
						goto IL_00D4;
					case 3:
						if (value[num2] < num3)
						{
							if (true)
							{
							}
							num = 8;
							continue;
						}
						goto IL_00F6;
					case 4:
						goto IL_00D4;
					case 5:
						goto IL_00EE;
					case 6:
						goto IL_005A;
					case 7:
						if (this.treeV[0][num2] >= num3)
						{
							num = 1;
							continue;
						}
						goto IL_0065;
					case 8:
						goto IL_0065;
					case 9:
						if (this.treeV[0][num2] == value[num2])
						{
							goto IL_00F6;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E3;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					case 10:
						if (num2 < 0)
						{
							goto IL_00E3;
						}
						num = 7;
						continue;
					}
					if (this.lvls == 0)
					{
						num = 6;
						continue;
					}
					num3 = this.treeS[this.lvls - 1][0];
					num2 = this.w * this.h - 1;
					num = 4;
					continue;
					IL_0065:
					num = 9;
					continue;
					IL_00D4:
					num = 10;
					continue;
					IL_00E3:
					num = 5;
					continue;
					IL_00F6:
					this.treeV[0][num2] = value[num2];
					num2--;
					num = 2;
				}
				IL_005A:
				throw new ArgumentException();
				IL_00A3:
				throw new ArgumentException();
				IL_00EE:
				this.ᜀ();
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000450B8 File Offset: 0x000440B8
		public TagTreeEncoder(int h, int w)
		{
			if (w >= 0)
			{
				if (h >= 0)
				{
					this.ᜀ(w, h);
					for (int i = this.treeV.Length - 1; i >= 0; i--)
					{
						ArrayUtil.intArraySet(this.treeV[i], int.MaxValue);
					}
					return;
				}
			}
			throw new ArgumentException();
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00045110 File Offset: 0x00044110
		public TagTreeEncoder(int h, int w, int[] val)
		{
			if (w >= 0 && h >= 0)
			{
				if (val.Length >= w * h)
				{
					this.ᜀ(w, h);
					for (int i = w * h - 1; i >= 0; i--)
					{
						this.treeV[0][i] = val[i];
					}
					this.ᜀ();
					return;
				}
			}
			throw new ArgumentException();
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00045170 File Offset: 0x00044170
		private void ᜀ(int A_0, int A_1)
		{
			for (;;)
			{
				this.w = A_0;
				this.h = A_1;
				int num = 14;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
						num = 13;
						continue;
					case 1:
						num = 2;
						continue;
					case 2:
						if (A_1 == 0)
						{
							num = 4;
							continue;
						}
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E1;
						default:
							if (false)
							{
							}
							this.lvls = 1;
							num = 10;
							continue;
						}
						break;
					case 3:
						if (A_1 == 1)
						{
							num = 0;
							continue;
						}
						goto IL_017E;
					case 4:
						goto IL_00CD;
					case 5:
						goto IL_015A;
					case 6:
						goto IL_006A;
					case 7:
						goto IL_015A;
					case 8:
						goto IL_006A;
					case 9:
						if (num2 >= this.lvls)
						{
							num = 11;
							continue;
						}
						goto IL_00E1;
					case 10:
						goto IL_00AE;
					case 11:
						return;
					case 12:
						goto IL_00AE;
					case 13:
						if (A_0 == 1)
						{
							num = 8;
							continue;
						}
						goto IL_017E;
					case 14:
						if (A_0 != 0)
						{
							num = 1;
							continue;
						}
						goto IL_00CD;
					}
					break;
					IL_006A:
					this.treeV = new int[this.lvls][];
					this.treeS = new int[this.lvls][];
					A_0 = this.w;
					A_1 = this.h;
					num2 = 0;
					num = 5;
					continue;
					IL_00AE:
					num = 3;
					continue;
					IL_00CD:
					this.lvls = 0;
					num = 6;
					continue;
					IL_00E1:
					this.treeV[num2] = new int[A_1 * A_0];
					this.treeS[num2] = new int[A_1 * A_0];
					A_0 = A_0 + 1 >> 1;
					A_1 = A_1 + 1 >> 1;
					num2++;
					num = 7;
					continue;
					IL_015A:
					num = 9;
					continue;
					IL_017E:
					A_0 = A_0 + 1 >> 1;
					A_1 = A_1 + 1 >> 1;
					this.lvls++;
					num = 12;
				}
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x0004536C File Offset: 0x0004436C
		private void ᜀ()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num = 0;
					int num2 = 11;
					for (;;)
					{
						int num5;
						int num8;
						int num9;
						int num10;
						int num11;
						switch (num2)
						{
						case 0:
						{
							int num3;
							if (num3 < 0)
							{
								num2 = 32;
								continue;
							}
							int num6;
							int num4 = num5 * num6 + num3;
							num2 = 22;
							continue;
						}
						case 1:
							goto IL_032D;
						case 2:
							num2 = 18;
							continue;
						case 3:
							num2 = 33;
							continue;
						case 4:
						{
							int num7;
							if (num7 % 2 != 0)
							{
								num2 = 7;
								continue;
							}
							goto IL_0491;
						}
						case 5:
							goto IL_040B;
						case 6:
						{
							int num3;
							int num6;
							int num4;
							this.treeV[num + 1][(num5 >> 1) * (num6 + 1 >> 1) + (num3 >> 1)] = ((this.treeV[num][num4] < this.treeV[num][num4 + num6]) ? this.treeV[num][num4] : this.treeV[num][num4 + num6]);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01B6;
							default:
								if (false)
								{
								}
								num2 = 8;
								continue;
							}
							break;
						}
						case 7:
						{
							if (true)
							{
							}
							int num7;
							num5 = num7 >> 1 << 1;
							int num6;
							int num3 = (num6 >> 1 << 1) - 2;
							num2 = 30;
							continue;
						}
						case 8:
							goto IL_031B;
						case 9:
							return;
						case 10:
						{
							int num6;
							int num3 = num6 >> 1 << 1;
							this.treeV[num + 1][(num5 >> 1) * (num6 + 1 >> 1) + (num3 >> 1)] = this.treeV[num][num5 * num6 + num3];
							num2 = 21;
							continue;
						}
						case 11:
							goto IL_04A5;
						case 12:
							num2 = 4;
							continue;
						case 13:
						{
							int num6;
							if (num6 % 2 != 0)
							{
								num2 = 34;
								continue;
							}
							goto IL_031B;
						}
						case 14:
						{
							int num4;
							num8 = this.treeV[num][num4];
							goto IL_018A;
						}
						case 15:
							num2 = 13;
							continue;
						case 16:
						{
							int num3;
							int num6;
							this.treeV[num + 1][(num5 >> 1) * (num6 + 1 >> 1) + (num3 >> 1)] = ((num9 < num10) ? num9 : num10);
							num3 -= 2;
							num2 = 19;
							continue;
						}
						case 17:
						{
							int num6;
							int num4;
							if (this.treeV[num][num4 + num6] >= this.treeV[num][num4 + num6 + 1])
							{
								goto IL_01B6;
							}
							num2 = 25;
							continue;
						}
						case 18:
						{
							int num4;
							num8 = this.treeV[num][num4 + 1];
							goto IL_018A;
						}
						case 19:
							goto IL_0245;
						case 20:
							goto IL_04A5;
						case 21:
							goto IL_0491;
						case 22:
						{
							int num3;
							int num6;
							int num4;
							this.treeV[num + 1][(num5 >> 1) * (num6 + 1 >> 1) + (num3 >> 1)] = ((this.treeV[num][num4] < this.treeV[num][num4 + 1]) ? this.treeV[num][num4] : this.treeV[num][num4 + 1]);
							num3 -= 2;
							num2 = 5;
							continue;
						}
						case 23:
							goto IL_0245;
						case 24:
						{
							int num4;
							if (this.treeV[num][num4] >= this.treeV[num][num4 + 1])
							{
								num2 = 2;
								continue;
							}
							num2 = 14;
							continue;
						}
						case 25:
						{
							int num6;
							int num4;
							num11 = this.treeV[num][num4 + num6];
							goto IL_01FC;
						}
						case 26:
							goto IL_032D;
						case 27:
						{
							int num6;
							if (num6 % 2 != 0)
							{
								num2 = 10;
								continue;
							}
							goto IL_0491;
						}
						case 28:
						{
							if (num >= this.lvls - 1)
							{
								num2 = 9;
								continue;
							}
							int num6 = this.w + (1 << num) - 1 >> num;
							int num7 = this.h + (1 << num) - 1 >> num;
							num5 = (num7 >> 1 << 1) - 2;
							num2 = 26;
							continue;
						}
						case 29:
						{
							if (num5 < 0)
							{
								num2 = 12;
								continue;
							}
							int num6;
							int num3 = (num6 >> 1 << 1) - 2;
							num2 = 23;
							continue;
						}
						case 30:
							goto IL_040B;
						case 31:
						{
							int num3;
							if (num3 < 0)
							{
								num2 = 15;
								continue;
							}
							int num6;
							int num4 = num5 * num6 + num3;
							num2 = 24;
							continue;
						}
						case 32:
							num2 = 27;
							continue;
						case 33:
						{
							int num6;
							int num4;
							num11 = this.treeV[num][num4 + num6 + 1];
							goto IL_01FC;
						}
						case 34:
						{
							int num6;
							int num3 = num6 >> 1 << 1;
							int num4 = num5 * num6 + num3;
							num2 = 6;
							continue;
						}
						}
						break;
						IL_018A:
						num9 = num8;
						num2 = 17;
						continue;
						IL_01B6:
						num2 = 3;
						continue;
						IL_01FC:
						num10 = num11;
						num2 = 16;
						continue;
						IL_0245:
						num2 = 31;
						continue;
						IL_031B:
						num5 -= 2;
						num2 = 1;
						continue;
						IL_032D:
						num2 = 29;
						continue;
						IL_040B:
						num2 = 0;
						continue;
						IL_0491:
						num++;
						num2 = 20;
						continue;
						IL_04A5:
						num2 = 28;
					}
				}
				return;
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00045848 File Offset: 0x00044848
		public virtual void setValue(int m, int n, int v)
		{
			int num = 12;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_013D;
				case 1:
					num = 6;
					continue;
				case 2:
				{
					if (this.treeV[0][m * this.w + n] < this.treeS[this.lvls - 1][0])
					{
						num = 10;
						continue;
					}
					this.treeV[0][m * this.w + n] = v;
					int num2 = 1;
					num = 0;
					continue;
				}
				case 3:
					if (true)
					{
					}
					if (n < this.w)
					{
						num = 1;
						continue;
					}
					goto IL_00B0;
				case 4:
					goto IL_013D;
				case 5:
				{
					int num2;
					int num3;
					if (v < this.treeV[num2][num3])
					{
						num = 7;
						continue;
					}
					return;
				}
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F1;
					default:
						if (false)
						{
						}
						if (v >= this.treeS[this.lvls - 1][0])
						{
							num = 9;
							continue;
						}
						goto IL_00B0;
					}
					break;
				case 7:
				{
					int num2;
					int num3;
					this.treeV[num2][num3] = v;
					num2++;
					goto IL_00F1;
				}
				case 8:
					if (n >= 0)
					{
						num = 15;
						continue;
					}
					goto IL_00B0;
				case 9:
					num = 2;
					continue;
				case 10:
					goto IL_01A0;
				case 11:
				{
					int num2;
					if (num2 >= this.lvls)
					{
						num = 13;
						continue;
					}
					int num3 = (m >> num2) * (this.w + (1 << num2) - 1 >> num2) + (n >> num2);
					num = 5;
					continue;
				}
				case 13:
					goto IL_015F;
				case 14:
					num = 8;
					continue;
				case 15:
					num = 3;
					continue;
				}
				if (this.lvls != 0)
				{
					num = 14;
					continue;
				}
				break;
				IL_00F1:
				num = 4;
				continue;
				IL_013D:
				num = 11;
			}
			IL_00B0:
			throw new ArgumentException();
			IL_015F:
			return;
			IL_01A0:
			goto IL_00B0;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00045A54 File Offset: 0x00044A54
		public virtual void encode(int m, int n, int t, BitOutputBuffer out_Renamed)
		{
			switch (0)
			{
			default:
			{
				int num = 21;
				for (;;)
				{
					int num3;
					int num4;
					int num2;
					int num5;
					int num6;
					switch (num)
					{
					case 0:
						num = 5;
						continue;
					case 1:
						goto IL_01A0;
					case 2:
						num2 = this.treeV[num3][num4];
						goto IL_0229;
					case 3:
						goto IL_02C1;
					case 4:
						if (this.treeV[num3][num4] > num5)
						{
							num = 23;
							continue;
						}
						num = 26;
						continue;
					case 5:
						if (n < this.w)
						{
							num = 17;
							continue;
						}
						goto IL_028F;
					case 6:
						num = 11;
						continue;
					case 7:
						goto IL_00A9;
					case 8:
						goto IL_0147;
					case 9:
						if (true)
						{
						}
						if (t < 0)
						{
							num = 8;
							continue;
						}
						num3 = this.lvls - 1;
						num6 = this.treeS[num3][0];
						num = 1;
						continue;
					case 10:
						out_Renamed.writeBit(1);
						num = 12;
						continue;
					case 11:
						if (num5 >= this.treeV[num3][num4])
						{
							num = 14;
							continue;
						}
						num = 24;
						continue;
					case 12:
						goto IL_014C;
					case 13:
						if (num5 < num6)
						{
							num = 19;
							continue;
						}
						goto IL_00A9;
					case 14:
						num = 2;
						continue;
					case 15:
						if (t <= num5)
						{
							num = 3;
							continue;
						}
						num = 4;
						continue;
					case 16:
						goto IL_01A0;
					case 17:
						num = 9;
						continue;
					case 18:
						goto IL_00A9;
					case 19:
						num5 = num6;
						num = 7;
						continue;
					case 20:
						goto IL_014C;
					case 22:
						goto IL_02C1;
					case 23:
						out_Renamed.writeBit(0);
						num = 20;
						continue;
					case 24:
						num2 = num5;
						goto IL_0229;
					case 25:
						if (num3 > 0)
						{
							num = 6;
							continue;
						}
						return;
					case 26:
						if (this.treeV[num3][num4] == num5)
						{
							num = 10;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num5 = t;
							num = 22;
							continue;
						}
						break;
					}
					if (m < this.h)
					{
						num = 0;
						continue;
					}
					break;
					IL_00A9:
					num = 15;
					continue;
					IL_014C:
					num5++;
					num = 18;
					continue;
					IL_01A0:
					num4 = (m >> num3) * (this.w + (1 << num3) - 1 >> num3) + (n >> num3);
					num5 = this.treeS[num3][num4];
					num = 13;
					continue;
					IL_0229:
					num6 = num2;
					num3--;
					num = 16;
					continue;
					IL_02C1:
					this.treeS[num3][num4] = num5;
					num = 25;
				}
				IL_0147:
				IL_028F:
				throw new ArgumentException();
			}
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00045D7C File Offset: 0x00044D7C
		public virtual void save()
		{
			int num = 3;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0139;
					default:
						if (false)
						{
						}
						goto IL_018F;
					}
					break;
				case 1:
					goto IL_012E;
				case 2:
					goto IL_0139;
				case 4:
					goto IL_00B0;
				case 5:
					this.treeVbak = new int[this.lvls][];
					this.treeSbak = new int[this.lvls][];
					num2 = this.lvls - 1;
					num = 9;
					continue;
				case 6:
					if (num2 < 0)
					{
						num = 0;
						continue;
					}
					this.treeVbak[num2] = new int[this.treeV[num2].Length];
					this.treeSbak[num2] = new int[this.treeV[num2].Length];
					num2--;
					num = 4;
					continue;
				case 7:
					goto IL_012E;
				case 8:
					goto IL_014B;
				case 9:
					if (true)
					{
					}
					goto IL_00B0;
				}
				if (this.treeVbak == null)
				{
					num = 5;
					continue;
				}
				goto IL_018F;
				IL_0139:
				if (num2 < 0)
				{
					num = 8;
					continue;
				}
				Array.Copy(this.treeV[num2], 0, this.treeVbak[num2], 0, this.treeV[num2].Length);
				Array.Copy(this.treeS[num2], 0, this.treeSbak[num2], 0, this.treeS[num2].Length);
				num2--;
				num = 1;
				continue;
				IL_00B0:
				num = 6;
				continue;
				IL_012E:
				num = 2;
				continue;
				IL_018F:
				num2 = this.treeV.Length - 1;
				num = 7;
			}
			IL_014B:
			this.saved = true;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00045F38 File Offset: 0x00044F38
		public virtual void restore()
		{
			int num = 5;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					goto IL_00BB;
				case 1:
					if (num2 < 0)
					{
						num = 2;
						continue;
					}
					Array.Copy(this.treeVbak[num2], 0, this.treeV[num2], 0, this.treeV[num2].Length);
					Array.Copy(this.treeSbak[num2], 0, this.treeS[num2], 0, this.treeS[num2].Length);
					num2--;
					num = 0;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_00EB;
					}
					break;
				case 3:
					goto IL_00BB;
				case 4:
					goto IL_004A;
				}
				IL_0032:
				if (!this.saved)
				{
					if (true)
					{
					}
					num = 4;
					continue;
				}
				num2 = this.lvls - 1;
				num = 3;
				continue;
				goto IL_0032;
				IL_00BB:
				num = 1;
			}
			IL_004A:
			throw new ArgumentException();
			IL_00EB:
			if (false)
			{
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00046038 File Offset: 0x00045038
		public virtual void reset()
		{
			for (;;)
			{
				IL_0000:
				for (;;)
				{
					int num = this.lvls - 1;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0000;
							}
							if (false)
							{
							}
							if (num < 0)
							{
								num2 = 1;
								continue;
							}
							if (true)
							{
							}
							ArrayUtil.intArraySet(this.treeV[num], int.MaxValue);
							ArrayUtil.intArraySet(this.treeS[num], 0);
							num--;
							num2 = 2;
							continue;
						case 1:
							goto IL_0065;
						case 2:
							goto IL_002B;
						case 3:
							goto IL_002B;
						}
						break;
						IL_002B:
						num2 = 0;
					}
				}
			}
			IL_0065:
			this.saved = false;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000460EC File Offset: 0x000450EC
		public virtual void reset(int[] val)
		{
			for (;;)
			{
				int num = this.w * this.h - 1;
				int num2 = 2;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_00C9;
					case 1:
						goto IL_00E8;
					case 2:
						goto IL_00E8;
					case 3:
						if (num < 0)
						{
							num2 = 7;
							continue;
						}
						this.treeV[0][num] = val[num];
						num--;
						num2 = 1;
						continue;
					case 4:
						if (num < 0)
						{
							num2 = 5;
							continue;
						}
						ArrayUtil.intArraySet(this.treeS[num], 0);
						num--;
						num2 = 6;
						continue;
					case 5:
						goto IL_00E6;
					case 6:
						goto IL_00C9;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C9;
						default:
							if (false)
							{
							}
							this.ᜀ();
							num = this.lvls - 1;
							num2 = 0;
							continue;
						}
						break;
					}
					break;
					IL_00C9:
					num2 = 4;
					continue;
					IL_00E8:
					num2 = 3;
				}
			}
			IL_00E6:
			this.saved = false;
		}

		// Token: 0x040000E1 RID: 225
		private long \u25D8\u009D\u0086ª;

		// Token: 0x040000E2 RID: 226
		protected internal int w;

		// Token: 0x040000E3 RID: 227
		protected internal int h;

		// Token: 0x040000E4 RID: 228
		private int[] \u2609\u0087\u007F\u0081;

		// Token: 0x040000E5 RID: 229
		protected internal int lvls;

		// Token: 0x040000E6 RID: 230
		protected internal int[][] treeV;

		// Token: 0x040000E7 RID: 231
		protected internal int[][] treeS;

		// Token: 0x040000E8 RID: 232
		protected internal int[][] treeVbak;

		// Token: 0x040000E9 RID: 233
		private byte \u2609\u0094\u009E\u00A2;

		// Token: 0x040000EA RID: 234
		private bool[] \u25D9\u009B\u0094\u0088;

		// Token: 0x040000EB RID: 235
		protected internal int[][] treeSbak;

		// Token: 0x040000EC RID: 236
		private float[] \u2609\u009B\u0090\u008D;

		// Token: 0x040000ED RID: 237
		protected internal bool saved;
	}
}
