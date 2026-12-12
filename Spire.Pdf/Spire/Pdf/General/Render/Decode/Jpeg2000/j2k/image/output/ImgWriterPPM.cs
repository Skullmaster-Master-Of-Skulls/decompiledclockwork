using System;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image.output
{
	// Token: 0x02000F5A RID: 3930
	public class ImgWriterPPM : ImgWriter
	{
		// Token: 0x0600748D RID: 29837 RVA: 0x005E45E8 File Offset: 0x005E35E8
		public ImgWriterPPM(FileInfo out_Renamed, BlkImgDataSrc imgSrc, int n1, int n2, int n3)
		{
			int num = 9;
			this.ᜀ = new int[3];
			this.ᜂ = new int[3];
			this.ᜃ = new int[3];
			this.ᜄ = new DataBlkInt();
			base..ctor();
			if (n1 >= 0 && n1 < imgSrc.NumComps && n2 >= 0 && n2 < imgSrc.NumComps && n3 >= 0 && n3 < imgSrc.NumComps && imgSrc.getNomRangeBits(n1) <= 8 && imgSrc.getNomRangeBits(n2) <= 8)
			{
				if (imgSrc.getNomRangeBits(n3) <= 8)
				{
					this.w = imgSrc.getCompImgWidth(n1);
					this.h = imgSrc.getCompImgHeight(n1);
					if (this.w == imgSrc.getCompImgWidth(n2) && this.w == imgSrc.getCompImgWidth(n3) && this.h == imgSrc.getCompImgHeight(n2))
					{
						if (this.h == imgSrc.getCompImgHeight(n3))
						{
							this.w = imgSrc.ImgWidth;
							this.h = imgSrc.ImgHeight;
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
								throw new IOException(PdfNamedAction.b("쒆\ue688ﺊ\ue18c\ueb8e놐ﶒ杖\ue396릘\ue99a\uf89c\uec9e쒠힢薤솦삨잪좬", num));
							}
							this.ᜁ = spr\u238D.ᜅ.ᜀ(out_Renamed, PdfNamedAction.b("\uf586ﺈ", num));
							this.src = imgSrc;
							this.ᜂ[0] = n1;
							this.ᜂ[1] = n2;
							this.ᜂ[2] = n3;
							this.ᜃ[0] = imgSrc.getFixedPoint(n1);
							this.ᜃ[1] = imgSrc.getFixedPoint(n2);
							this.ᜃ[2] = imgSrc.getFixedPoint(n3);
							this.ᜀ[0] = 1 << imgSrc.getNomRangeBits(n1) - 1;
							this.ᜀ[1] = 1 << imgSrc.getNomRangeBits(n2) - 1;
							this.ᜀ[2] = 1 << imgSrc.getNomRangeBits(n3) - 1;
							this.ᜀ();
							return;
						}
					}
					throw new ArgumentException(PdfNamedAction.b("욆\ue588\ue78a권\uec8eﺐﺒ\ue594\uf896\uf798ﺚ\uf39c\ueb9e튠莢좤튦\udaa8\udfaa趬잮킰얲킴鞶춸펺\ud8bc龾닀ꋂ\ua8c4ꋆ\ue9c8꿊\ua4ccꋎ듐뷒ꛔ뻖뛘뗚껜\uffde胠跢臤쟦蟨蓪췬鳮蓰釲蛴零铸诺釼雾漀搂", num));
				}
			}
			throw new ArgumentException(PdfNamedAction.b("캆\ue788ﶊ\uec8c\ue38e\uf890\uf792떔\uf496\uf698\uf69a\ued9c\uf09e쾠욢쮤펦覨슪쎬쮮풰쮲킴쒶", num));
		}

		// Token: 0x0600748E RID: 29838 RVA: 0x005E48B8 File Offset: 0x005E38B8
		public ImgWriterPPM(string fname, BlkImgDataSrc imgSrc, int n1, int n2, int n3)
			: this(new FileInfo(fname), imgSrc, n1, n2, n3)
		{
		}

		// Token: 0x0600748F RID: 29839 RVA: 0x005E48D8 File Offset: 0x005E38D8
		public override void close()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_009E;
				case 2:
					goto IL_0061;
				case 3:
				{
					int num2;
					if (num2 > 0)
					{
						this.ᜁ.WriteByte(0);
						num2--;
						num = 2;
						continue;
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
						num = 0;
						continue;
					}
					break;
				}
				case 4:
				{
					if (true)
					{
					}
					this.ᜁ.Seek(this.ᜁ.Length, SeekOrigin.Begin);
					int num2 = 3 * this.w * this.h + this.ᜅ - (int)this.ᜁ.Length;
					num = 5;
					continue;
				}
				case 5:
					goto IL_0061;
				}
				if (this.ᜁ.Length != (long)(3 * this.w * this.h + this.ᜅ))
				{
					num = 4;
					continue;
				}
				break;
				IL_0061:
				num = 3;
			}
			IL_009E:
			this.ᜁ.Close();
			this.src = null;
			this.ᜁ = null;
			this.ᜄ = null;
		}

		// Token: 0x06007490 RID: 29840 RVA: 0x005E4A10 File Offset: 0x005E3A10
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

		// Token: 0x06007491 RID: 29841 RVA: 0x005E4A54 File Offset: 0x005E3A54
		public override void write(int ulx, int uly, int w, int h)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num = this.src.getCompULX(this.ᜂ[0]) - (int)Math.Ceiling((double)this.src.ImgULX / (double)this.src.getCompSubsX(this.ᜂ[0]));
					int num2 = this.src.getCompULY(this.ᜂ[0]) - (int)Math.Ceiling((double)this.src.ImgULY / (double)this.src.getCompSubsY(this.ᜂ[0]));
					int num3 = 1;
					for (;;)
					{
						int num5;
						int num8;
						switch (num3)
						{
						case 0:
							goto IL_0377;
						case 1:
							if (this.ᜄ.data_array != null)
							{
								num3 = 13;
								continue;
							}
							goto IL_0191;
						case 2:
							goto IL_0480;
						case 3:
							goto IL_04F1;
						case 4:
							num3 = 20;
							continue;
						case 5:
							goto IL_0191;
						case 6:
						{
							int num4 = this.ᜃ[num5];
							num3 = 9;
							continue;
						}
						case 7:
							goto IL_0377;
						case 8:
							if (this.ᜆ != null)
							{
								num3 = 4;
								continue;
							}
							goto IL_01DA;
						case 9:
						{
							int num4;
							if (num4 == 0)
							{
								num3 = 16;
								continue;
							}
							int num6 = this.ᜄ.offset + w - 1;
							int num7 = 3 * w - 1 + num5 - 2;
							num3 = 15;
							continue;
						}
						case 10:
							if (true)
							{
							}
							goto IL_0452;
						case 11:
							goto IL_042C;
						case 12:
							goto IL_0452;
						case 13:
							num3 = 23;
							continue;
						case 14:
							this.ᜄ.data_array = null;
							num3 = 5;
							continue;
						case 15:
							goto IL_042C;
						case 16:
						{
							int num6 = this.ᜄ.offset + w - 1;
							int num7 = 3 * w - 1 + num5 - 2;
							num3 = 0;
							continue;
						}
						case 17:
							if (num8 >= h)
							{
								num3 = 30;
								continue;
							}
							num5 = 0;
							num3 = 26;
							continue;
						case 18:
							this.ᜁ.Seek((long)(this.ᜅ + 3 * (this.w * (uly + num2 + num8) + ulx + num)), SeekOrigin.Begin);
							this.ᜁ.Write(this.ᜆ, 0, 3 * w);
							num8++;
							num3 = 3;
							continue;
						case 19:
						{
							if (num5 >= 3)
							{
								num3 = 18;
								continue;
							}
							int num9 = (1 << this.src.getNomRangeBits(this.ᜂ[num5])) - 1;
							int num10 = this.ᜀ[num5];
							this.ᜄ.ulx = ulx;
							this.ᜄ.uly = uly + num8;
							this.ᜄ.w = w;
							this.ᜄ.h = 1;
							num3 = 27;
							continue;
						}
						case 20:
							if (this.ᜆ.Length < 3 * w)
							{
								num3 = 24;
								continue;
							}
							goto IL_01F6;
						case 21:
							goto IL_01F6;
						case 22:
						{
							int num7;
							if (num7 < 0)
							{
								num3 = 10;
								continue;
							}
							int num4;
							int num6;
							int num10;
							int num11 = spr\u238D.ᜀ(this.ᜄ.data_array[num6], num4) + num10;
							num3 = 32;
							continue;
						}
						case 23:
							if (this.ᜄ.data_array.Length < w)
							{
								num3 = 14;
								continue;
							}
							goto IL_0191;
						case 24:
							goto IL_01DA;
						case 25:
							goto IL_04F1;
						case 26:
							goto IL_0480;
						case 27:
							goto IL_0282;
						case 28:
						{
							int num7;
							if (num7 < 0)
							{
								num3 = 29;
								continue;
							}
							int num6;
							int num10;
							int num11 = this.ᜄ.data_array[num6] + num10;
							num3 = 31;
							continue;
						}
						case 29:
							num3 = 12;
							continue;
						case 30:
							return;
						case 31:
						{
							int num7;
							int num9;
							int num11;
							this.ᜆ[num7] = (byte)((num11 < 0) ? 0 : ((num11 > num9) ? num9 : num11));
							num7 -= 3;
							int num6;
							num6--;
							num3 = 7;
							continue;
						}
						case 32:
						{
							int num7;
							int num9;
							int num11;
							this.ᜆ[num7] = (byte)((num11 < 0) ? 0 : ((num11 > num9) ? num9 : num11));
							num7 -= 3;
							int num6;
							num6--;
							num3 = 11;
							continue;
						}
						case 33:
							if (!this.ᜄ.progressive)
							{
								num3 = 6;
								continue;
							}
							goto IL_0282;
						}
						break;
						IL_0191:
						num3 = 8;
						continue;
						IL_01DA:
						this.ᜆ = new byte[3 * w];
						num3 = 21;
						continue;
						IL_01F6:
						num8 = 0;
						num3 = 25;
						continue;
						IL_0282:
						this.ᜄ = (DataBlkInt)this.src.getInternCompData(this.ᜄ, this.ᜂ[num5]);
						num3 = 33;
						continue;
						IL_0377:
						num3 = 28;
						continue;
						IL_042C:
						num3 = 22;
						continue;
						IL_0452:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_04F1:
							num3 = 17;
							continue;
						default:
							if (false)
							{
							}
							num5++;
							num3 = 2;
							continue;
						}
						IL_0480:
						num3 = 19;
					}
				}
				return;
			}
		}

		// Token: 0x06007492 RID: 29842 RVA: 0x005E4F74 File Offset: 0x005E3F74
		public override void write()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int tileIdx = this.src.TileIdx;
					int tileCompWidth = this.src.getTileCompWidth(tileIdx, 0);
					int tileCompHeight = this.src.getTileCompHeight(tileIdx, 0);
					int num = 0;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0097;
						case 1:
							this.write(0, num, tileCompWidth, (tileCompHeight - num < 64) ? (tileCompHeight - num) : 64);
							num += 64;
							num2 = 4;
							continue;
						case 2:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00B1;
							default:
								goto IL_00DD;
							}
							break;
						case 3:
							if (num >= tileCompHeight)
							{
								goto IL_00B1;
							}
							num2 = 1;
							continue;
						case 4:
							goto IL_0097;
						}
						break;
						IL_0097:
						num2 = 3;
						continue;
						IL_00B1:
						num2 = 2;
					}
				}
				IL_00DD:
				if (false)
				{
				}
				return;
			}
		}

		// Token: 0x06007493 RID: 29843 RVA: 0x005E5064 File Offset: 0x005E4064
		private void ᜀ()
		{
			for (;;)
			{
				this.ᜁ.Seek(0L, SeekOrigin.Begin);
				this.ᜁ.WriteByte(80);
				this.ᜁ.WriteByte(54);
				this.ᜁ.WriteByte(10);
				this.ᜅ = 3;
				string text = Convert.ToString(this.w);
				byte[] array = Encoding.ASCII.GetBytes(text);
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_017D;
					case 1:
						this.ᜁ.WriteByte(32);
						this.ᜅ++;
						text = Convert.ToString(this.h);
						array = Encoding.ASCII.GetBytes(text);
						num = 0;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_011B;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case 2:
						goto IL_011B;
					case 3:
						goto IL_014A;
					case 4:
						goto IL_017D;
					case 5:
						if (num >= array.Length)
						{
							num2 = 1;
							continue;
						}
						this.ᜁ.WriteByte(array[num]);
						this.ᜅ++;
						num++;
						num2 = 4;
						continue;
					case 6:
						goto IL_017B;
					case 7:
						if (num >= array.Length)
						{
							num2 = 6;
							continue;
						}
						this.ᜁ.WriteByte(array[num]);
						this.ᜅ++;
						num++;
						num2 = 3;
						continue;
					}
					break;
					IL_014A:
					if (true)
					{
					}
					num2 = 7;
					continue;
					IL_011B:
					goto IL_014A;
					IL_017D:
					num2 = 5;
				}
			}
			IL_017B:
			this.ᜁ.WriteByte(10);
			this.ᜁ.WriteByte(50);
			this.ᜁ.WriteByte(53);
			this.ᜁ.WriteByte(53);
			this.ᜁ.WriteByte(10);
			this.ᜅ += 5;
		}

		// Token: 0x06007494 RID: 29844 RVA: 0x005E5260 File Offset: 0x005E4260
		public override string ToString()
		{
			int num = 15;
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
				PdfNamedAction.b("쒌\ue28e\uf690쒒\ue794ﺖ\ued98ﺚ\uef9c쾞\uf1a0\ueea2龤螦ﺨ펪\ue5ac辮貰鎲", num),
				this.w,
				PdfNamedAction.b("\uf58c", num),
				this.h,
				PdfNamedAction.b("ꆌ꾎튐ﲒ\uf894\ue796\uf698\uf59a\uf89c\uf19e햠킢薤骦覨", num),
				this.ᜂ[0],
				PdfNamedAction.b("ꆌ", num),
				this.ᜂ[1],
				PdfNamedAction.b("ꆌ", num),
				this.ᜂ[2],
				PdfNamedAction.b("螌\uda8eﾐ\uf792\uf094\ue596\uf598\ue29a\uf49c\uf19e욠莢\uf7a4욦잨쾪슬슮\uf0b0킲횴튶쪸좺\ufbbc횾귀ꛂￄ췆", num),
				this.ᜁ.ToString()
			});
		}

		// Token: 0x04006033 RID: 24627
		private int[] ᜀ;

		// Token: 0x04006034 RID: 24628
		private FileStream ᜁ;

		// Token: 0x04006035 RID: 24629
		private int[] ᜂ;

		// Token: 0x04006036 RID: 24630
		private int[] ᜃ;

		// Token: 0x04006037 RID: 24631
		private DataBlkInt ᜄ;

		// Token: 0x04006038 RID: 24632
		private int ᜅ;

		// Token: 0x04006039 RID: 24633
		private bool \u2460ª\u00A3\u008D;

		// Token: 0x0400603A RID: 24634
		private string[] \u25D8\u00A2\u00A3\u0096;

		// Token: 0x0400603B RID: 24635
		private byte \u2593\u0098\u0089\u0094;

		// Token: 0x0400603C RID: 24636
		private bool[] \u25D9\u0092\u008E\u009C;

		// Token: 0x0400603D RID: 24637
		private byte \u2609\u00AC\u009D\u0099;

		// Token: 0x0400603E RID: 24638
		private string[] \u2609\u00A5\u0083\u009A;

		// Token: 0x0400603F RID: 24639
		private byte[] ᜆ;
	}
}
