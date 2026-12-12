using System;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image.output
{
	// Token: 0x02000F58 RID: 3928
	public class ImgWriterPGM : ImgWriter
	{
		// Token: 0x0600747E RID: 29822 RVA: 0x005E2694 File Offset: 0x005E1694
		public ImgWriterPGM(FileInfo out_Renamed, BlkImgDataSrc imgSrc, int c)
		{
			int num = 8;
			this.ᜄ = new DataBlkInt();
			base..ctor();
			if (c >= 0)
			{
				if (c < imgSrc.NumComps)
				{
					if (imgSrc.getNomRangeBits(c) > 8)
					{
						FacilityManager.getMsgLogger().println(string.Concat(new object[]
						{
							PdfNamedAction.b("톅\ue987\uf889\ue28b\ue78dﺏ\uf591꺓뚕\udb97\uf599\uf19b\uee9d쾟첡솣좥\udca7誩", num),
							c,
							PdfNamedAction.b("ꚅ\ue087\ueb89ﾋ꺍ﺏ\ufd91煉ﾕ\uf697ﮙ\uf09b뺝슟쮡킣슥춧\udaa9\ud8ab욭邯", num),
							imgSrc.getNomRangeBits(c),
							PdfNamedAction.b("ꢅꢇ\uda89\ue58b\uf68d\uf58fﺑ뒓\ue095聯\uf699\ue99bﮝ펟芡펣쾥쒧용貫청햯銱킳\ud9b5쾷풹醻춽\ua8bfꯁꋃ닅귇껉\ueccb뫍뿏\uf2d1닓뿕곗龎뻛럝铟蛡臣雥鳧苩쳫臭雯틱쳳훵黷闹軻\udefd僿䔁䤃★渇按怋欍", num)
						}), 8, 8);
					}
					bool flag = File.Exists(out_Renamed.FullName) || Directory.Exists(out_Renamed.FullName);
					bool flag2;
					if (File.Exists(out_Renamed.FullName))
					{
						File.Delete(out_Renamed.FullName);
						flag2 = true;
					}
					else if (Directory.Exists(out_Renamed.FullName))
					{
						Directory.Delete(out_Renamed.FullName);
						flag2 = true;
					}
					else
					{
						flag2 = false;
					}
					if (flag && !flag2)
					{
						throw new IOException(PdfNamedAction.b("얅\ue787ﾉ\ue08b\uea8d낏ﲑﮓ\ue295뢗\ue899鍊\ued9d얟횡蒣삥솧용즫", num));
					}
					this.ᜁ = spr\u238D.ᜅ.ᜀ(out_Renamed, PdfNamedAction.b("\uf485ﾇ", num));
					this.src = imgSrc;
					this.ᜂ = c;
					this.w = imgSrc.ImgWidth;
					this.h = imgSrc.ImgHeight;
					this.ᜃ = imgSrc.getFixedPoint(c);
					this.ᜀ = 1 << imgSrc.getNomRangeBits(c) - 1;
					this.ᜀ();
					return;
				}
			}
			throw new ArgumentException(PdfNamedAction.b("쾅\ue687ﲉ\ued8b\ue28d憐\uf691뒓\uf895\ued97\uf799ﺛﮝ튟芡쮣삥袧즩쎫쎭삯\uddb1\udab3펵횷캹쾻", num));
		}

		// Token: 0x0600747F RID: 29823 RVA: 0x005E2860 File Offset: 0x005E1860
		public ImgWriterPGM(string fname, BlkImgDataSrc imgSrc, int c)
			: this(new FileInfo(fname), imgSrc, c)
		{
		}

		// Token: 0x06007480 RID: 29824 RVA: 0x005E287C File Offset: 0x005E187C
		public override void close()
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_005F;
				case 1:
				{
					int num2;
					if (num2 <= 0)
					{
						num = 4;
						continue;
					}
					this.ᜁ.WriteByte(0);
					num2--;
					num = 0;
					continue;
				}
				case 3:
				{
					if (true)
					{
					}
					this.ᜁ.Seek(this.ᜁ.Length, SeekOrigin.Begin);
					int num2 = this.ᜅ + this.w * this.h - (int)this.ᜁ.Length;
					goto IL_00D6;
				}
				case 4:
					goto IL_00E6;
				case 5:
					goto IL_005F;
				}
				if (this.ᜁ.Length != (long)(this.w * this.h + this.ᜅ))
				{
					num = 3;
					continue;
				}
				goto IL_00E6;
				IL_005F:
				num = 1;
				continue;
				IL_00D6:
				num = 5;
				continue;
				IL_00E6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00D6;
				default:
					goto IL_00FC;
				}
			}
			IL_00FC:
			if (false)
			{
			}
			this.ᜁ.Close();
			this.src = null;
			this.ᜁ = null;
			this.ᜄ = null;
		}

		// Token: 0x06007481 RID: 29825 RVA: 0x005E29AC File Offset: 0x005E19AC
		public override void flush()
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
			this.ᜆ = null;
		}

		// Token: 0x06007482 RID: 29826 RVA: 0x005E29F0 File Offset: 0x005E19F0
		public override void write(int ulx, int uly, int w, int h)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num = this.ᜃ;
					this.ᜄ.ulx = ulx;
					this.ᜄ.uly = uly;
					this.ᜄ.w = w;
					this.ᜄ.h = h;
					int num2 = this.src.getCompULX(this.ᜂ) - (int)Math.Ceiling((double)this.src.ImgULX / (double)this.src.getCompSubsX(this.ᜂ));
					int num3 = this.src.getCompULY(this.ᜂ) - (int)Math.Ceiling((double)this.src.ImgULY / (double)this.src.getCompSubsY(this.ᜂ));
					int num4 = 28;
					for (;;)
					{
						int num10;
						switch (num4)
						{
						case 0:
							goto IL_02C5;
						case 1:
							goto IL_04B7;
						case 2:
						{
							int num5;
							if (num5 < 0)
							{
								num4 = 3;
								continue;
							}
							int num7;
							int num6 = (this.ᜄ.data_array[num7] >> num) + this.ᜀ;
							num4 = 10;
							continue;
						}
						case 3:
							goto IL_04B7;
						case 4:
						{
							int num8 = (1 << this.src.getNomRangeBits(this.ᜂ)) - 1;
							int num9 = this.src.getNomRangeBits(this.ᜂ) - 8;
							num4 = 17;
							continue;
						}
						case 5:
							if (this.ᜆ.Length < w)
							{
								num4 = 19;
								continue;
							}
							goto IL_02C5;
						case 6:
							num4 = 1;
							continue;
						case 7:
							goto IL_0264;
						case 8:
							if (this.ᜆ != null)
							{
								num4 = 30;
								continue;
							}
							goto IL_02AB;
						case 9:
							goto IL_0499;
						case 10:
						{
							int num5;
							int num6;
							int num8;
							int num9;
							this.ᜆ[num5] = (byte)(((num6 < 0) ? 0 : ((num6 > num8) ? num8 : num6)) >> (num9 & 31));
							num5--;
							int num7;
							num7--;
							if (true)
							{
							}
							num4 = 25;
							continue;
						}
						case 11:
						{
							int num7 = this.ᜄ.offset + num10 * this.ᜄ.scanw + w - 1;
							int num5 = w - 1;
							num4 = 18;
							continue;
						}
						case 12:
							goto IL_04DA;
						case 13:
							if (this.ᜄ.data_array.Length < w * h)
							{
								num4 = 14;
								continue;
							}
							goto IL_01BC;
						case 14:
							this.ᜄ.data_array = null;
							num4 = 16;
							continue;
						case 15:
							goto IL_03CC;
						case 16:
							goto IL_01BC;
						case 17:
						{
							int num9;
							if (num9 < 0)
							{
								num4 = 27;
								continue;
							}
							goto IL_0264;
						}
						case 18:
							goto IL_03CC;
						case 19:
							goto IL_02AB;
						case 20:
							num4 = 13;
							continue;
						case 21:
							return;
						case 22:
							if (num != 0)
							{
								int num7 = this.ᜄ.offset + num10 * this.ᜄ.scanw + w - 1;
								int num5 = w - 1;
								num4 = 9;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_04DA;
							default:
								if (false)
								{
								}
								num4 = 11;
								continue;
							}
							break;
						case 23:
						{
							int num5;
							int num6;
							int num8;
							int num9;
							this.ᜆ[num5] = (byte)(((num6 < 0) ? 0 : ((num6 > num8) ? num8 : num6)) >> (num9 & 31));
							num5--;
							int num7;
							num7--;
							num4 = 15;
							continue;
						}
						case 24:
							if (!this.ᜄ.progressive)
							{
								num4 = 4;
								continue;
							}
							goto IL_01BC;
						case 25:
							goto IL_0499;
						case 26:
							goto IL_04DC;
						case 27:
						{
							int num9 = 0;
							num4 = 7;
							continue;
						}
						case 28:
							if (this.ᜄ.data_array != null)
							{
								num4 = 20;
								continue;
							}
							goto IL_01BC;
						case 29:
						{
							int num5;
							if (num5 < 0)
							{
								num4 = 6;
								continue;
							}
							int num7;
							int num6 = this.ᜄ.data_array[num7] + this.ᜀ;
							num4 = 23;
							continue;
						}
						case 30:
							num4 = 5;
							continue;
						case 31:
							if (num10 >= h)
							{
								num4 = 21;
								continue;
							}
							this.ᜁ.Seek((long)(this.ᜅ + this.w * (uly + num3 + num10) + ulx + num2), SeekOrigin.Begin);
							num4 = 22;
							continue;
						}
						break;
						IL_01BC:
						this.ᜄ = (DataBlkInt)this.src.getInternCompData(this.ᜄ, this.ᜂ);
						num4 = 24;
						continue;
						IL_0264:
						num4 = 8;
						continue;
						IL_02AB:
						this.ᜆ = new byte[w];
						num4 = 0;
						continue;
						IL_02C5:
						num10 = 0;
						num4 = 26;
						continue;
						IL_03CC:
						num4 = 29;
						continue;
						IL_0499:
						num4 = 2;
						continue;
						IL_04B7:
						this.ᜁ.Write(this.ᜆ, 0, w);
						num10++;
						num4 = 12;
						continue;
						IL_04DC:
						num4 = 31;
						continue;
						IL_04DA:
						goto IL_04DC;
					}
				}
				return;
			}
		}

		// Token: 0x06007483 RID: 29827 RVA: 0x005E2EFC File Offset: 0x005E1EFC
		public override void write()
		{
			for (;;)
			{
				switch (0)
				{
				default:
					for (;;)
					{
						int tileIdx = this.src.TileIdx;
						int tileCompWidth = this.src.getTileCompWidth(tileIdx, this.ᜂ);
						int tileCompHeight = this.src.getTileCompHeight(tileIdx, this.ᜂ);
						int num = 0;
						int num2 = 3;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_00A1;
							case 1:
								this.write(0, num, tileCompWidth, (tileCompHeight - num < 64) ? (tileCompHeight - num) : 64);
								num += 64;
								num2 = 0;
								continue;
							case 2:
								goto IL_00C7;
							case 3:
								goto IL_00A1;
							case 4:
								if (num >= tileCompHeight)
								{
									num2 = 2;
									continue;
								}
								num2 = 1;
								continue;
							}
							break;
							IL_00A1:
							num2 = 4;
						}
					}
					IL_00C7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_00DD;
					}
					break;
				}
			}
			IL_00DD:
			if (true)
			{
			}
			if (false)
			{
			}
		}

		// Token: 0x06007484 RID: 29828 RVA: 0x005E2FF8 File Offset: 0x005E1FF8
		private void ᜀ()
		{
			for (;;)
			{
				this.ᜁ.WriteByte(80);
				this.ᜁ.WriteByte(53);
				this.ᜁ.WriteByte(10);
				this.ᜅ = 3;
				string text = Convert.ToString(this.w);
				byte[] array = Encoding.ASCII.GetBytes(text);
				int num = 0;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0119;
					case 1:
						goto IL_015C;
					case 2:
						goto IL_015E;
					case 3:
						if (num >= array.Length)
						{
							num2 = 4;
							continue;
						}
						goto IL_00EC;
					case 4:
						this.ᜁ.WriteByte(32);
						this.ᜅ++;
						text = Convert.ToString(this.h);
						array = Encoding.ASCII.GetBytes(text);
						num = 0;
						num2 = 0;
						continue;
					case 5:
						goto IL_015E;
					case 6:
						if (num < array.Length)
						{
							this.ᜁ.WriteByte(array[num]);
							this.ᜅ++;
							num++;
							num2 = 7;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00EC;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 7:
						goto IL_0119;
					}
					break;
					IL_00EC:
					this.ᜁ.WriteByte(array[num]);
					this.ᜅ++;
					num++;
					num2 = 5;
					continue;
					IL_0119:
					num2 = 6;
					continue;
					IL_015E:
					num2 = 3;
				}
			}
			IL_015C:
			this.ᜁ.WriteByte(10);
			this.ᜁ.WriteByte(50);
			this.ᜁ.WriteByte(53);
			this.ᜁ.WriteByte(53);
			this.ᜁ.WriteByte(10);
			this.ᜅ += 5;
		}

		// Token: 0x06007485 RID: 29829 RVA: 0x005E31E0 File Offset: 0x005E21E0
		public override string ToString()
		{
			int num = 0;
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
				PdfNamedAction.b("㝽\ued7f\ue581펃\uf485\ue187ﺉ\ue98bﲍ삏햑\ud993겕뢗춙\ue49b횝肟龡蒣", num),
				this.w,
				PdfNamedAction.b("ٽ", num),
				this.h,
				PdfNamedAction.b("剽ꁿ솁\ueb83\ueb85\uf887\ue589\ue28b\ueb8dﺏ\ue691ꦓ", num),
				this.ᜂ,
				PdfNamedAction.b("瑽핿\uec81\ue083\ue385慎\ue689\uf58b\ue78dﺏ\uf591뒓쒕聯\uf499\uf89b\uf19d춟\ue3a1잣얥춧\ud9a9\udfab\ue8ad\ud9af\udeb1톳貵늷", num),
				this.ᜁ.ToString()
			});
		}

		// Token: 0x04006015 RID: 24597
		private int \u2609\u00A2\u0097\u00AC;

		// Token: 0x04006016 RID: 24598
		private byte[] \u2460\u0081\u00A0\u00A6;

		// Token: 0x04006017 RID: 24599
		private int[] \u2460\u0086\u00A4\u00AC;

		// Token: 0x04006018 RID: 24600
		private byte \u2609\u00A9\u007F\u0091;

		// Token: 0x04006019 RID: 24601
		private byte \u2593\u008D\u008B\u0093;

		// Token: 0x0400601A RID: 24602
		private int ᜀ;

		// Token: 0x0400601B RID: 24603
		private FileStream ᜁ;

		// Token: 0x0400601C RID: 24604
		private string \u25D8\u00AE\u00A2\u00A1;

		// Token: 0x0400601D RID: 24605
		private int ᜂ;

		// Token: 0x0400601E RID: 24606
		private int ᜃ;

		// Token: 0x0400601F RID: 24607
		private DataBlkInt ᜄ;

		// Token: 0x04006020 RID: 24608
		private int ᜅ;

		// Token: 0x04006021 RID: 24609
		private byte[] ᜆ;
	}
}
