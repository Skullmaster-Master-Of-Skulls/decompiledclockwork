using System;
using System.IO;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image.input
{
	// Token: 0x02000F5C RID: 3932
	public class ImgReaderPPM : ImgReader
	{
		// Token: 0x060074B5 RID: 29877 RVA: 0x005E5A84 File Offset: 0x005E4A84
		public ImgReaderPPM(FileInfo file)
		{
			int num = 17;
			this..ctor(spr\u238D.ᜅ.ᜀ(file, PdfNamedAction.b("ﶎ", num)));
		}

		// Token: 0x060074B6 RID: 29878 RVA: 0x005E5AB4 File Offset: 0x005E4AB4
		public ImgReaderPPM(string fname)
		{
			int num = 16;
			this..ctor(spr\u238D.ᜅ.ᜀ(fname, PdfNamedAction.b("ﲍ", num)));
		}

		// Token: 0x060074B7 RID: 29879 RVA: 0x005E5AE4 File Offset: 0x005E4AE4
		private ImgReaderPPM(FileStream A_0)
		{
			this.ᜃ = new int[3][];
			this.ᜄ = new DataBlkInt();
			base..ctor();
			this.ᜀ = A_0;
			this.ᜂ();
			this.ᜁ();
			this.w = this.ᜀ();
			this.ᜁ();
			this.h = this.ᜀ();
			this.ᜁ();
			this.ᜀ();
			this.nc = 3;
			this.ᜂ = 8;
		}

		// Token: 0x060074B8 RID: 29880 RVA: 0x005E5B5C File Offset: 0x005E4B5C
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
			this.ᜃ[0] = null;
			this.ᜃ[1] = null;
			this.ᜃ[2] = null;
			this.ᜅ = null;
		}

		// Token: 0x060074B9 RID: 29881 RVA: 0x005E5BCC File Offset: 0x005E4BCC
		public override int getNomRangeBits(int c)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (c > 2)
						{
							num = 3;
							continue;
						}
						goto IL_0078;
					}
					break;
				case 3:
					goto IL_0076;
				}
				if (c < 0)
				{
					break;
				}
				if (true)
				{
				}
				num = 0;
			}
			IL_0040:
			throw new ArgumentException();
			IL_0076:
			goto IL_0040;
			IL_0078:
			return this.ᜂ;
		}

		// Token: 0x060074BA RID: 29882 RVA: 0x005E5C58 File Offset: 0x005E4C58
		public override int getFixedPoint(int c)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (c > 2)
						{
							if (true)
							{
							}
							num = 2;
							continue;
						}
						return 0;
					}
					break;
				case 1:
					num = 0;
					continue;
				case 2:
					goto IL_0076;
				}
				if (c < 0)
				{
					break;
				}
				num = 1;
			}
			IL_0038:
			throw new ArgumentException();
			IL_0076:
			goto IL_0038;
		}

		// Token: 0x060074BB RID: 29883 RVA: 0x005E5CE0 File Offset: 0x005E4CE0
		public override DataBlk getInternCompData(DataBlk blk, int c)
		{
			switch (0)
			{
			default:
			{
				int num = 38;
				for (;;)
				{
					int num2;
					int[] array;
					int[] array2;
					int[] array3;
					switch (num)
					{
					case 0:
						goto IL_05AA;
					case 1:
						goto IL_0821;
					case 2:
						num = 19;
						continue;
					case 3:
						if (this.ᜅ.Length < 3 * blk.w)
						{
							num = 0;
							continue;
						}
						goto IL_01A4;
					case 4:
						if (this.ᜃ[c].Length < blk.w * blk.h)
						{
							num = 34;
							continue;
						}
						goto IL_0234;
					case 5:
						if (this.ᜃ[c] != null)
						{
							num = 41;
							continue;
						}
						goto IL_07A5;
					case 6:
						if (this.ᜄ.uly + this.ᜄ.h < blk.uly + blk.h)
						{
							num = 25;
							continue;
						}
						goto IL_045C;
					case 7:
						num = 17;
						continue;
					case 8:
						goto IL_01A4;
					case 9:
						if (this.ᜃ[num2].Length < blk.w * blk.h)
						{
							num = 11;
							continue;
						}
						goto IL_05CE;
					case 10:
						num = 30;
						continue;
					case 11:
						goto IL_00EB;
					case 12:
						if (blk.DataType != 3)
						{
							num = 10;
							continue;
						}
						goto IL_0272;
					case 13:
						goto IL_0823;
					case 14:
						goto IL_0528;
					case 15:
						goto IL_04BE;
					case 16:
						if (this.ᜃ[c] != null)
						{
							num = 37;
							continue;
						}
						goto IL_0641;
					case 17:
						if (c > 2)
						{
							num = 14;
							continue;
						}
						num = 12;
						continue;
					case 18:
						num = 6;
						continue;
					case 19:
						if (this.ᜄ.uly <= blk.uly)
						{
							num = 39;
							continue;
						}
						goto IL_0641;
					case 20:
						num = 9;
						continue;
					case 21:
						if (this.ᜃ[num2] != null)
						{
							num = 31;
							continue;
						}
						goto IL_06AE;
					case 22:
						goto IL_0272;
					case 23:
						if (this.ᜄ.ulx + this.ᜄ.w >= blk.ulx + blk.w)
						{
							num = 18;
							continue;
						}
						goto IL_0641;
					case 24:
						try
						{
							for (;;)
							{
								int num3 = blk.uly + blk.h;
								num2 = blk.uly;
								num = 8;
								for (;;)
								{
									switch (num)
									{
									case 0:
									{
										int num4;
										if (num4 < 0)
										{
											num = 6;
											continue;
										}
										int num5;
										array[num5] = (int)(this.ᜅ[num4--] & byte.MaxValue) - ImgReaderPPM.DC_OFFSET;
										array2[num5] = (int)(this.ᜅ[num4--] & byte.MaxValue) - ImgReaderPPM.DC_OFFSET;
										array3[num5] = (int)(this.ᜅ[num4--] & byte.MaxValue) - ImgReaderPPM.DC_OFFSET;
										num5--;
										num = 2;
										continue;
									}
									case 1:
										goto IL_02EC;
									case 2:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_038C;
										default:
											if (false)
											{
											}
											goto IL_02EC;
										}
										break;
									case 3:
										goto IL_038C;
									case 4:
										goto IL_0449;
									case 5:
									{
										if (num2 >= num3)
										{
											num = 7;
											continue;
										}
										this.ᜀ.Seek((long)(this.ᜁ + num2 * 3 * this.w + 3 * blk.ulx), SeekOrigin.Begin);
										this.ᜀ.Read(this.ᜅ, 0, 3 * blk.w);
										int num5 = (num2 - blk.uly) * blk.w + blk.w - 1;
										int num4 = 3 * blk.w - 1;
										num = 1;
										continue;
									}
									case 6:
										num2++;
										num = 3;
										continue;
									case 7:
										num = 4;
										continue;
									case 8:
										goto IL_038C;
									}
									break;
									IL_02EC:
									num = 0;
									continue;
									IL_038C:
									num = 5;
								}
							}
							IL_0449:
							goto IL_07D6;
						}
						catch (IOException ex)
						{
							JJ2KExceptionHandler.handleException(ex);
							goto IL_07D6;
						}
						goto IL_045C;
						IL_07D6:
						this.ᜃ[0] = array3;
						this.ᜃ[1] = array2;
						this.ᜃ[2] = array;
						blk.Data = this.ᜃ[c];
						blk.offset = 0;
						blk.scanw = blk.w;
						num = 1;
						continue;
					case 25:
						goto IL_0641;
					case 26:
						goto IL_05CE;
					case 27:
						if (this.ᜅ != null)
						{
							num = 28;
							continue;
						}
						goto IL_05AA;
					case 28:
						num = 3;
						continue;
					case 29:
						goto IL_052D;
					case 30:
						if (this.ᜆ == null)
						{
							num = 40;
							continue;
						}
						this.ᜆ.ulx = blk.ulx;
						this.ᜆ.uly = blk.uly;
						this.ᜆ.w = blk.w;
						this.ᜆ.h = blk.h;
						num = 33;
						continue;
					case 31:
						num = 42;
						continue;
					case 32:
						if (this.ᜄ.ulx <= blk.ulx)
						{
							num = 2;
							continue;
						}
						goto IL_0641;
					case 33:
						goto IL_052D;
					case 34:
						goto IL_07A5;
					case 35:
						goto IL_06AE;
					case 36:
						if (this.ᜃ[num2] != null)
						{
							num = 20;
							continue;
						}
						goto IL_00EB;
					case 37:
						num = 32;
						continue;
					case 39:
						num = 23;
						continue;
					case 40:
						this.ᜆ = new DataBlkInt(blk.ulx, blk.uly, blk.w, blk.h);
						num = 29;
						continue;
					case 41:
						if (true)
						{
						}
						num = 4;
						continue;
					case 42:
						if (this.ᜃ[num2].Length < blk.w * blk.h)
						{
							num = 35;
							continue;
						}
						goto IL_0823;
					case 43:
						goto IL_0234;
					}
					if (c >= 0)
					{
						num = 7;
						continue;
					}
					goto IL_07D0;
					IL_00EB:
					this.ᜃ[num2] = new int[blk.w * blk.h];
					num = 26;
					continue;
					IL_01A4:
					array3 = this.ᜃ[0];
					array2 = this.ᜃ[1];
					array = this.ᜃ[2];
					num = 24;
					continue;
					IL_0234:
					blk.Data = this.ᜃ[c];
					num2 = (c + 1) % 3;
					num = 21;
					continue;
					IL_0272:
					num = 16;
					continue;
					IL_045C:
					blk.Data = this.ᜃ[c];
					blk.offset = (blk.ulx - this.ᜄ.ulx) * this.ᜄ.w + blk.ulx - this.ᜄ.ulx;
					blk.scanw = this.ᜄ.scanw;
					num = 15;
					continue;
					IL_052D:
					blk = this.ᜆ;
					num = 22;
					continue;
					IL_05AA:
					this.ᜅ = new byte[3 * blk.w];
					num = 8;
					continue;
					IL_05CE:
					this.ᜄ.ulx = blk.ulx;
					this.ᜄ.uly = blk.uly;
					this.ᜄ.w = blk.w;
					this.ᜄ.h = blk.h;
					num = 27;
					continue;
					IL_0641:
					num = 5;
					continue;
					IL_06AE:
					this.ᜃ[num2] = new int[blk.w * blk.h];
					num = 13;
					continue;
					IL_07A5:
					this.ᜃ[c] = new int[blk.w * blk.h];
					num = 43;
					continue;
					IL_0823:
					num2 = (c + 2) % 3;
					num = 36;
				}
				IL_04BE:
				goto IL_0853;
				IL_0528:
				IL_07D0:
				throw new ArgumentException();
				IL_0821:
				IL_0853:
				blk.progressive = false;
				return blk;
			}
			}
		}

		// Token: 0x060074BC RID: 29884 RVA: 0x005E6564 File Offset: 0x005E5564
		public override DataBlk getCompData(DataBlk blk, int c)
		{
			switch (0)
			{
			default:
			{
				int num = 13;
				int[] array;
				for (;;)
				{
					int w;
					int num2;
					int h;
					switch (num)
					{
					case 0:
						if (blk.scanw == w)
						{
							num = 14;
							continue;
						}
						goto IL_0073;
					case 1:
						if (num2 < 0)
						{
							num = 12;
							continue;
						}
						Array.Copy((Array)blk.Data, blk.offset + num2 * blk.scanw, array, num2 * w, w);
						num2--;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_015A;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 2:
						goto IL_01C2;
					case 3:
						goto IL_015A;
					case 4:
						goto IL_01E4;
					case 5:
						array = new int[w * h];
						num = 4;
						continue;
					case 6:
						goto IL_00A9;
					case 7:
						if (array == null)
						{
							num = 5;
							continue;
						}
						goto IL_01E4;
					case 8:
						goto IL_01C0;
					case 9:
						goto IL_01C2;
					case 10:
						if (blk.offset == 0)
						{
							num = 11;
							continue;
						}
						goto IL_0073;
					case 11:
						num = 0;
						continue;
					case 12:
						goto IL_01E2;
					case 14:
						Array.Copy((Array)blk.Data, 0, array, 0, w * h);
						if (true)
						{
						}
						num = 8;
						continue;
					}
					if (blk.DataType != 3)
					{
						num = 3;
						continue;
					}
					goto IL_00A9;
					IL_0073:
					num2 = h - 1;
					num = 9;
					continue;
					IL_00A9:
					array = (int[])blk.Data;
					int ulx = blk.ulx;
					int uly = blk.uly;
					w = blk.w;
					h = blk.h;
					blk.Data = null;
					this.getInternCompData(blk, c);
					num = 7;
					continue;
					IL_015A:
					DataBlkInt dataBlkInt = new DataBlkInt(blk.ulx, blk.uly, blk.w, blk.h);
					blk = dataBlkInt;
					num = 6;
					continue;
					IL_01C2:
					num = 1;
					continue;
					IL_01E4:
					num = 10;
				}
				IL_01C0:
				IL_01E2:
				blk.Data = array;
				blk.offset = 0;
				blk.scanw = blk.w;
				return blk;
			}
			}
		}

		// Token: 0x060074BD RID: 29885 RVA: 0x005E67B0 File Offset: 0x005E57B0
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

		// Token: 0x060074BE RID: 29886 RVA: 0x005E6808 File Offset: 0x005E5808
		private void ᜂ()
		{
			int num = 1;
			switch (0)
			{
			default:
				for (;;)
				{
					byte[] array = new byte[] { 80, 54 };
					int num2 = 0;
					int num3 = 2;
					for (;;)
					{
						switch (num3)
						{
						case 0:
						{
							byte b;
							if (b != 51)
							{
								goto IL_0072;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0105;
							default:
								if (false)
								{
								}
								num3 = 5;
								continue;
							}
							break;
						}
						case 1:
						{
							byte b;
							if (b != array[num2])
							{
								num3 = 8;
								continue;
							}
							goto IL_0105;
						}
						case 2:
							goto IL_00C0;
						case 3:
							num3 = 0;
							continue;
						case 4:
							return;
						case 5:
							goto IL_0153;
						case 6:
							if (num2 == 1)
							{
								num3 = 3;
								continue;
							}
							goto IL_0072;
						case 7:
						{
							if (num2 >= 2)
							{
								num3 = 4;
								continue;
							}
							byte b = this.ᜃ();
							num3 = 1;
							continue;
						}
						case 8:
							if (true)
							{
							}
							num3 = 6;
							continue;
						case 9:
							goto IL_00C0;
						}
						break;
						IL_00C0:
						num3 = 7;
						continue;
						IL_0105:
						num2++;
						num3 = 9;
					}
				}
				IL_0072:
				throw new ArgumentException(PdfNamedAction.b("ㅾ\uee80\uf782ꖄ\ue686ꦈ力\uec8c\uf88e벐쎒얔\uda96릘ﶚ\uf49c\uf39e쒠", num));
				IL_0153:
				throw new ArgumentException(PdfNamedAction.b("㕾쮀놂떄랆릈ꮊ\ue98c\ue08e\uf490\ue092떔練\uf698\uef9a붜\uec9e풠펢햤좦\udba8\udfaa趬캮슰킲\udcb4\udeb6钸\uebba\uedbc\uf2be\ue1c0ꗂ계ꯆ곈룊\ue3cc\uefce蓐ꃒ냔\uf7d6律\ua9da볜\ua8de쳠돢뗤ꫦ짨跪蓬菮铰폲鳴駶諸迺飼黾攀ⴂ┄", num));
			}
		}

		// Token: 0x060074BF RID: 29887 RVA: 0x005E6970 File Offset: 0x005E5970
		private void ᜁ()
		{
			for (;;)
			{
				bool flag = false;
				int num = 20;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						byte b;
						if (b == 9)
						{
							goto IL_0127;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num = 13;
							continue;
						}
						break;
					}
					case 1:
						num = 4;
						continue;
					case 2:
					{
						byte b;
						if (b != 10)
						{
							num = 1;
							continue;
						}
						goto IL_0127;
					}
					case 3:
					{
						if (flag)
						{
							num = 17;
							continue;
						}
						byte b = this.ᜃ();
						num = 11;
						continue;
					}
					case 4:
					{
						byte b;
						if (b != 13)
						{
							num = 15;
							continue;
						}
						goto IL_0127;
					}
					case 5:
						goto IL_0127;
					case 6:
						num = 18;
						continue;
					case 7:
					{
						byte b;
						if (b != 32)
						{
							num = 12;
							continue;
						}
						goto IL_0127;
					}
					case 8:
						goto IL_01C7;
					case 9:
						num = 19;
						continue;
					case 10:
						num = 14;
						continue;
					case 11:
					{
						byte b;
						if (b == 35)
						{
							num = 9;
							continue;
						}
						num = 0;
						continue;
					}
					case 12:
						flag = true;
						num = 5;
						continue;
					case 13:
						num = 2;
						continue;
					case 14:
						goto IL_0127;
					case 15:
						num = 7;
						continue;
					case 16:
					{
						byte b;
						if (b != 10)
						{
							num = 6;
							continue;
						}
						goto IL_0127;
					}
					case 17:
						goto IL_0140;
					case 18:
					{
						byte b;
						if (b == 13)
						{
							num = 10;
							continue;
						}
						b = this.ᜃ();
						num = 8;
						continue;
					}
					case 19:
						goto IL_01C7;
					case 20:
						goto IL_0127;
					}
					break;
					IL_0127:
					num = 3;
					continue;
					IL_01C7:
					num = 16;
				}
			}
			IL_0140:
			if (true)
			{
			}
			this.ᜁ--;
			this.ᜀ.Seek((long)this.ᜁ, SeekOrigin.Begin);
		}

		// Token: 0x060074C0 RID: 29888 RVA: 0x005E6B8C File Offset: 0x005E5B8C
		private int ᜀ()
		{
			int num;
			for (;;)
			{
				num = 0;
				byte b = this.ᜃ();
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00E1;
					case 1:
						if (b != 10)
						{
							num2 = 2;
							continue;
						}
						return num;
					case 2:
						num2 = 9;
						continue;
					case 3:
						goto IL_00E1;
					case 4:
						return num;
					case 5:
						if (b != 32)
						{
							num2 = 6;
							continue;
						}
						return num;
					case 6:
						num2 = 1;
						continue;
					case 7:
						num2 = 8;
						continue;
					case 8:
						if (b == 13)
						{
							num2 = 4;
							continue;
						}
						num = num * 10 + (int)b - 48;
						b = this.ᜃ();
						num2 = 0;
						continue;
					case 9:
						if (true)
						{
						}
						if (b == 9)
						{
							return num;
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
							num2 = 7;
							continue;
						}
						break;
					}
					break;
					IL_00E1:
					num2 = 5;
				}
			}
			return num;
		}

		// Token: 0x060074C1 RID: 29889 RVA: 0x005E6CA4 File Offset: 0x005E5CA4
		public override bool isOrigSigned(int c)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 1:
					goto IL_0076;
				case 2:
					if (true)
					{
					}
					if (c > 2)
					{
						num = 1;
						continue;
					}
					return false;
				}
				if (c < 0)
				{
					break;
				}
				num = 0;
			}
			IL_0054:
			throw new ArgumentException();
			IL_0076:
			goto IL_0054;
		}

		// Token: 0x060074C2 RID: 29890 RVA: 0x005E6D2C File Offset: 0x005E5D2C
		public override string ToString()
		{
			int num = 6;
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
				PdfNamedAction.b("춃\ueb85\uef87\ud889\ue98b\uef8d\uf48f\uf791\ue693욕좗힙ꚛ뺝\uf79f\udaa1\ueca3蚥閧誩", num),
				this.w,
				PdfNamedAction.b("ﲃ", num),
				this.h,
				PdfNamedAction.b("ꢃꚅ쮇\ue589\ue18bﺍﾏﲑ\uf193\uf895\uec97몙ꆛ뺝邟躡閣誥骧ꂩ嶺삭풯ힱ욳\udab5솷펹튻\ud9bd\ue0bf郁ꗃ\ua8c5곇ꗉꇋ迍돏뇑뇓ꗕꯗ鳙뗛닝藟\ud8e1\ueee3", num),
				this.ᜀ.ToString()
			});
		}

		// Token: 0x060074C3 RID: 29891 RVA: 0x005E6DDC File Offset: 0x005E5DDC
		// Note: this type is marked as 'beforefieldinit'.
		static ImgReaderPPM()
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
			ImgReaderPPM.DC_OFFSET = 128;
		}

		// Token: 0x04006045 RID: 24645
		public static int DC_OFFSET;

		// Token: 0x04006046 RID: 24646
		private byte[] \u2609\u008E\u00A0\u0090;

		// Token: 0x04006047 RID: 24647
		private float \u25D9\u0094\u0096\u0081;

		// Token: 0x04006048 RID: 24648
		private FileStream ᜀ;

		// Token: 0x04006049 RID: 24649
		private int ᜁ;

		// Token: 0x0400604A RID: 24650
		private int ᜂ;

		// Token: 0x0400604B RID: 24651
		private int[][] ᜃ;

		// Token: 0x0400604C RID: 24652
		private DataBlkInt ᜄ;

		// Token: 0x0400604D RID: 24653
		private string \u2609\u00A2\u00A2\u00AB;

		// Token: 0x0400604E RID: 24654
		private float[] \u2593\u00AC\u008E\u009D;

		// Token: 0x0400604F RID: 24655
		private byte[] ᜅ;

		// Token: 0x04006050 RID: 24656
		private int[] \u25D8\u0088\u0083\u009B;

		// Token: 0x04006051 RID: 24657
		private int[] \u25D9\u0093\u008A\u0086;

		// Token: 0x04006052 RID: 24658
		private DataBlkInt ᜆ;
	}
}
