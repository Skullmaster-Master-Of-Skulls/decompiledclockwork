using System;
using System.IO;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image.input
{
	// Token: 0x02000F5D RID: 3933
	public class ImgReaderPGM : ImgReader
	{
		// Token: 0x060074C4 RID: 29892 RVA: 0x005E6E24 File Offset: 0x005E5E24
		public ImgReaderPGM(FileInfo file)
		{
			int num = 13;
			this..ctor(spr\u238D.ᜅ.ᜀ(file, PdfNamedAction.b("力", num)));
		}

		// Token: 0x060074C5 RID: 29893 RVA: 0x005E6E54 File Offset: 0x005E5E54
		public ImgReaderPGM(string fname)
		{
			int num = 0;
			this..ctor(spr\u238D.ᜅ.ᜀ(fname, PdfNamedAction.b("౽", num)));
		}

		// Token: 0x060074C6 RID: 29894 RVA: 0x005E6E84 File Offset: 0x005E5E84
		public ImgReaderPGM(FileStream in_Renamed)
		{
			this.ᜀ = in_Renamed;
			this.ᜂ();
			this.ᜁ();
			this.w = this.ᜀ();
			this.ᜁ();
			this.h = this.ᜀ();
			this.ᜁ();
			this.ᜀ();
			this.nc = 1;
			this.ᜂ = 8;
		}

		// Token: 0x060074C7 RID: 29895 RVA: 0x005E6EE4 File Offset: 0x005E5EE4
		public override void close()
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
			this.ᜀ.Close();
			this.ᜀ = null;
		}

		// Token: 0x060074C8 RID: 29896 RVA: 0x005E6F34 File Offset: 0x005E5F34
		public override int getNomRangeBits(int c)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				if (c == 0)
				{
					return this.ᜂ;
				}
				break;
			}
			throw new ArgumentException();
		}

		// Token: 0x060074C9 RID: 29897 RVA: 0x005E6F80 File Offset: 0x005E5F80
		public override int getFixedPoint(int c)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (c == 0)
				{
					return 0;
				}
				break;
			}
			if (true)
			{
			}
			throw new ArgumentException();
		}

		// Token: 0x060074CA RID: 29898 RVA: 0x005E6FC8 File Offset: 0x005E5FC8
		public override DataBlk getInternCompData(DataBlk blk, int c)
		{
			switch (0)
			{
			default:
			{
				int num = 15;
				for (;;)
				{
					int[] array;
					switch (num)
					{
					case 0:
						goto IL_0097;
					case 1:
						num = 17;
						continue;
					case 2:
						if (this.ᜃ != null)
						{
							num = 13;
							continue;
						}
						goto IL_0116;
					case 3:
						goto IL_01F4;
					case 4:
						goto IL_018F;
					case 5:
						this.ᜄ = new DataBlkInt(blk.ulx, blk.uly, blk.w, blk.h);
						num = 12;
						continue;
					case 6:
						if (this.ᜄ == null)
						{
							num = 5;
							continue;
						}
						this.ᜄ.ulx = blk.ulx;
						this.ᜄ.uly = blk.uly;
						this.ᜄ.w = blk.w;
						this.ᜄ.h = blk.h;
						num = 8;
						continue;
					case 7:
						goto IL_0116;
					case 8:
						goto IL_03DC;
					case 9:
						if (true)
						{
						}
						goto IL_009C;
					case 10:
						if (blk.DataType != 3)
						{
							num = 11;
							continue;
						}
						goto IL_018F;
					case 11:
						num = 6;
						continue;
					case 12:
						goto IL_03DC;
					case 13:
						num = 16;
						continue;
					case 14:
						goto IL_034F;
					case 15:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_019C;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 16:
						if (this.ᜃ.Length < blk.w)
						{
							num = 7;
							continue;
						}
						goto IL_01F4;
					case 17:
						if (array.Length < blk.w * blk.h)
						{
							num = 14;
							continue;
						}
						goto IL_009C;
					case 18:
						if (array != null)
						{
							num = 1;
							continue;
						}
						goto IL_034F;
					}
					if (c != 0)
					{
						num = 0;
						continue;
					}
					num = 10;
					continue;
					IL_009C:
					num = 2;
					continue;
					IL_0116:
					this.ᜃ = new byte[blk.w];
					num = 3;
					continue;
					IL_019C:
					num = 18;
					continue;
					IL_018F:
					array = (int[])blk.Data;
					goto IL_019C;
					IL_034F:
					array = new int[blk.w * blk.h];
					blk.Data = array;
					num = 9;
					continue;
					try
					{
						IL_01F4:
						for (;;)
						{
							int num2 = blk.uly + blk.h;
							int num3 = blk.uly;
							num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
									num3++;
									num = 8;
									continue;
								case 1:
									goto IL_033C;
								case 2:
									num = 1;
									continue;
								case 3:
									goto IL_02DF;
								case 4:
									goto IL_0312;
								case 5:
								{
									int num4;
									if (num4 < 0)
									{
										num = 0;
										continue;
									}
									int num5;
									array[num5] = (int)(this.ᜃ[num4] & byte.MaxValue) - ImgReaderPGM.DC_OFFSET;
									num4--;
									num5--;
									num = 7;
									continue;
								}
								case 6:
								{
									if (num3 >= num2)
									{
										num = 2;
										continue;
									}
									this.ᜀ.Seek((long)(this.ᜁ + num3 * this.w + blk.ulx), SeekOrigin.Begin);
									this.ᜀ.Read(this.ᜃ, 0, blk.w);
									int num5 = (num3 - blk.uly) * blk.w + blk.w - 1;
									int num4 = blk.w - 1;
									num = 4;
									continue;
								}
								case 7:
									goto IL_0312;
								case 8:
									goto IL_02DF;
								}
								break;
								IL_02DF:
								num = 6;
								continue;
								IL_0312:
								num = 5;
							}
						}
						IL_033C:
						goto IL_03F5;
					}
					catch (IOException ex)
					{
						JJ2KExceptionHandler.handleException(ex);
						goto IL_03F5;
					}
					goto IL_034F;
					IL_03DC:
					blk = this.ᜄ;
					num = 4;
				}
				IL_0097:
				throw new ArgumentException();
				IL_03F5:
				blk.progressive = false;
				blk.offset = 0;
				blk.scanw = blk.w;
				return blk;
			}
			}
		}

		// Token: 0x060074CB RID: 29899 RVA: 0x005E7404 File Offset: 0x005E6404
		public override DataBlk getCompData(DataBlk blk, int c)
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
			return this.getInternCompData(blk, c);
		}

		// Token: 0x060074CC RID: 29900 RVA: 0x005E7448 File Offset: 0x005E6448
		private byte ᜃ()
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
			this.ᜁ++;
			return (byte)this.ᜀ.ReadByte();
		}

		// Token: 0x060074CD RID: 29901 RVA: 0x005E74A0 File Offset: 0x005E64A0
		private void ᜂ()
		{
			int num = 6;
			for (;;)
			{
				IL_0009:
				switch (0)
				{
				default:
					for (;;)
					{
						byte[] array = new byte[] { 80, 53 };
						int num2 = 0;
						int num3 = 5;
						for (;;)
						{
							switch (num3)
							{
							case 0:
							{
								byte b;
								if (b == 50)
								{
									num3 = 8;
									continue;
								}
								goto IL_0068;
							}
							case 1:
								goto IL_00C0;
							case 2:
							{
								byte b;
								if (b != array[num2])
								{
									num3 = 7;
									continue;
								}
								num2++;
								num3 = 1;
								continue;
							}
							case 3:
								if (num2 >= 2)
								{
									num3 = 4;
									continue;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0009;
								default:
								{
									if (false)
									{
									}
									byte b = this.ᜃ();
									num3 = 2;
									continue;
								}
								}
								break;
							case 4:
								return;
							case 5:
								goto IL_00C0;
							case 6:
								num3 = 0;
								continue;
							case 7:
								if (true)
								{
								}
								num3 = 9;
								continue;
							case 8:
								goto IL_0156;
							case 9:
								if (num2 == 1)
								{
									num3 = 6;
									continue;
								}
								goto IL_0068;
							}
							break;
							IL_00C0:
							num3 = 3;
						}
					}
					break;
				}
			}
			IL_0068:
			throw new ArgumentException(PdfNamedAction.b("쪃\ue985ﲇꪉ\ued8b꺍\ue28f\uf391\ue393뮕좗\udd99톛뺝욟쮡좣쎥", num));
			IL_0156:
			throw new ArgumentException(PdfNamedAction.b("캃첅몇몉벋뺍낏\uf691ﮓ\uf395\ueb97몙\uf29b\uf19d풟芡힣펥\ud8a7\udaa9쎫\udcad쒯銱햳억\udbb7펹햻鎽邿藁觃\ue6c5껇ꏉꃋꯍꏏﳑ\uf4d3菕ꯗ뿙ﳛﻝ鋟菡鏣쯥룧귩ꇫ컭雯鯱飳鏵\ud8f7鏹鋻跽瓿朁攃戅☇⨉", num));
		}

		// Token: 0x060074CE RID: 29902 RVA: 0x005E7608 File Offset: 0x005E6608
		private void ᜁ()
		{
			for (;;)
			{
				int num;
				bool flag;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0156:
					num = 6;
					break;
				default:
					if (false)
					{
					}
					flag = false;
					num = 7;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 15;
						continue;
					case 1:
						flag = true;
						num = 8;
						continue;
					case 2:
						goto IL_0136;
					case 3:
					{
						byte b;
						if (b != 10)
						{
							num = 10;
							continue;
						}
						goto IL_011D;
					}
					case 4:
						goto IL_01BD;
					case 5:
						num = 20;
						continue;
					case 6:
						num = 13;
						continue;
					case 7:
						goto IL_011D;
					case 8:
						goto IL_011D;
					case 9:
						num = 11;
						continue;
					case 10:
						num = 16;
						continue;
					case 11:
						goto IL_01BD;
					case 12:
						num = 14;
						continue;
					case 13:
						goto IL_011D;
					case 14:
					{
						byte b;
						if (b != 32)
						{
							num = 1;
							continue;
						}
						goto IL_011D;
					}
					case 15:
					{
						byte b;
						if (b != 13)
						{
							num = 12;
							continue;
						}
						goto IL_011D;
					}
					case 16:
					{
						byte b;
						if (b == 13)
						{
							goto IL_0156;
						}
						b = this.ᜃ();
						num = 4;
						continue;
					}
					case 17:
					{
						if (flag)
						{
							num = 2;
							continue;
						}
						byte b = this.ᜃ();
						num = 18;
						continue;
					}
					case 18:
					{
						byte b;
						if (b == 35)
						{
							num = 9;
							continue;
						}
						num = 19;
						continue;
					}
					case 19:
					{
						byte b;
						if (b != 9)
						{
							num = 5;
							continue;
						}
						goto IL_011D;
					}
					case 20:
					{
						byte b;
						if (b != 10)
						{
							num = 0;
							continue;
						}
						goto IL_011D;
					}
					}
					break;
					IL_011D:
					num = 17;
					continue;
					IL_01BD:
					num = 3;
				}
			}
			IL_0136:
			if (true)
			{
			}
			this.ᜁ--;
			this.ᜀ.Seek((long)this.ᜁ, SeekOrigin.Begin);
		}

		// Token: 0x060074CF RID: 29903 RVA: 0x005E7824 File Offset: 0x005E6824
		private int ᜀ()
		{
			int num;
			for (;;)
			{
				num = 0;
				byte b = this.ᜃ();
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (b != 10)
						{
							num2 = 3;
							continue;
						}
						return num;
					case 1:
						goto IL_00C9;
					case 2:
						num2 = 8;
						continue;
					case 3:
						num2 = 5;
						continue;
					case 4:
						if (b == 32)
						{
							return num;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0071;
						default:
							if (false)
							{
							}
							num2 = 6;
							continue;
						}
						break;
					case 5:
						if (true)
						{
						}
						if (b != 9)
						{
							num2 = 2;
							continue;
						}
						return num;
					case 6:
						goto IL_0071;
					case 7:
						return num;
					case 8:
						if (b == 13)
						{
							num2 = 7;
							continue;
						}
						num = num * 10 + (int)b - 48;
						b = this.ᜃ();
						num2 = 9;
						continue;
					case 9:
						goto IL_00C9;
					}
					break;
					IL_0071:
					num2 = 0;
					continue;
					IL_00C9:
					num2 = 4;
				}
			}
			return num;
		}

		// Token: 0x060074D0 RID: 29904 RVA: 0x005E7938 File Offset: 0x005E6938
		public override bool isOrigSigned(int c)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (c == 0)
				{
					return false;
				}
				break;
			}
			if (true)
			{
			}
			throw new ArgumentException();
		}

		// Token: 0x060074D1 RID: 29905 RVA: 0x005E7980 File Offset: 0x005E6980
		public override string ToString()
		{
			int num = 14;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return string.Concat(new object[]
			{
				PdfNamedAction.b("얋\ue38d\uf78f삑\uf193\uf795ﲗﾙ\uee9b캝\ue79f\uefa1麣蚥ﾧ튩\ue4ab躭趯銱", num),
				this.w,
				PdfNamedAction.b("\uf48b", num),
				this.h,
				PdfNamedAction.b("ꂋ꺍펏\ufd91煉\ue695\uf797\uf499鍊\uf09d풟芡馣蚥颧ꂩ嶺삭풯ힱ욳\udab5솷펹튻\ud9bd\ue0bf郁ꗃ\ua8c5곇ꗉꇋ迍돏뇑뇓ꗕꯗ鏙鏛\ue4dd\ueadf", num),
				this.ᜀ.ToString()
			});
		}

		// Token: 0x060074D2 RID: 29906 RVA: 0x005E7A30 File Offset: 0x005E6A30
		// Note: this type is marked as 'beforefieldinit'.
		static ImgReaderPGM()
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
			ImgReaderPGM.DC_OFFSET = 128;
		}

		// Token: 0x04006053 RID: 24659
		public static int DC_OFFSET;

		// Token: 0x04006054 RID: 24660
		private bool[] \u2460ª\u0080\u0085;

		// Token: 0x04006055 RID: 24661
		private FileStream ᜀ;

		// Token: 0x04006056 RID: 24662
		private int ᜁ;

		// Token: 0x04006057 RID: 24663
		private int ᜂ;

		// Token: 0x04006058 RID: 24664
		private byte[] ᜃ;

		// Token: 0x04006059 RID: 24665
		private DataBlkInt ᜄ;
	}
}
