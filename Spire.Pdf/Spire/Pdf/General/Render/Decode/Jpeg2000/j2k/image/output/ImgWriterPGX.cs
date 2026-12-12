using System;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image.output
{
	// Token: 0x02000F59 RID: 3929
	public class ImgWriterPGX : ImgWriter
	{
		// Token: 0x06007486 RID: 29830 RVA: 0x005E32B0 File Offset: 0x005E22B0
		public ImgWriterPGX(FileInfo out_Renamed, BlkImgDataSrc imgSrc, int c, bool isSigned)
		{
			int num = 17;
			this.ᜇ = new DataBlkInt();
			base..ctor();
			this.ᜉ = c;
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
				throw new IOException(PdfNamedAction.b("첎ﺐ\ue692璉\uf396릘\uf59a\uf29c\ueb9e膠톢삤풦첨\udfaa趬즮\ud8b0\udfb2킴", num));
			}
			this.ᜅ = spr\u238D.ᜅ.ᜀ(out_Renamed, PdfNamedAction.b("ﶎ\ue690", num));
			this.ᜃ = isSigned;
			this.src = imgSrc;
			this.w = this.src.ImgWidth;
			this.h = this.src.ImgHeight;
			this.ᜈ = imgSrc.getFixedPoint(c);
			this.ᜄ = this.src.getNomRangeBits(this.ᜉ);
			if (this.ᜄ <= 0 || this.ᜄ > 31)
			{
				throw new IOException(PdfNamedAction.b("\udf8e횐쮒떔\ue496\uec98\ueb9a\ued9c\uf09e펠힢횤螦욨얪솬횮醰톲\udcb4쎶钸\udfba\ud8bc쾾뗀ꯂ\ue5c4ꗆ곈뿊뫌\uaace듐뷒\uf5d4\ue6d6律뫚돜믞쇠탢퓤", num));
			}
			if (this.ᜄ <= 8)
			{
				this.ᜊ = 1;
			}
			else if (this.ᜄ <= 16)
			{
				this.ᜊ = 2;
			}
			else
			{
				this.ᜊ = 4;
			}
			string text = string.Concat(new object[]
			{
				PdfNamedAction.b("\udf8e횐뎒\ud894\udb96릘", num),
				this.ᜃ ? PdfNamedAction.b("ꊎ놐", num) : PdfNamedAction.b("\ua48e놐", num),
				this.ᜄ,
				PdfNamedAction.b("꾎", num),
				this.w,
				PdfNamedAction.b("꾎", num),
				this.h,
				PdfNamedAction.b("薎", num)
			});
			byte[] bytes = Encoding.ASCII.GetBytes(text);
			for (int i = 0; i < bytes.Length; i++)
			{
				this.ᜅ.WriteByte(bytes[i]);
			}
			this.ᜆ = bytes.Length;
			this.ᜀ = (this.ᜃ ? ((1 << this.src.getNomRangeBits(c) - 1) - 1) : ((1 << this.src.getNomRangeBits(c)) - 1));
			this.ᜁ = (this.ᜃ ? (-1 * (1 << this.src.getNomRangeBits(c) - 1)) : 0);
			this.ᜂ = (this.ᜃ ? 0 : (1 << this.src.getNomRangeBits(c) - 1));
		}

		// Token: 0x06007487 RID: 29831 RVA: 0x005E35A4 File Offset: 0x005E25A4
		public ImgWriterPGX(string fname, BlkImgDataSrc imgSrc, int c, bool isSigned)
			: this(new FileInfo(fname), imgSrc, c, isSigned)
		{
		}

		// Token: 0x06007488 RID: 29832 RVA: 0x005E35C4 File Offset: 0x005E25C4
		public override void close()
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					this.ᜅ.Seek(this.ᜅ.Length, SeekOrigin.Begin);
					int num2 = this.ᜆ + this.w * this.h * this.ᜊ - (int)this.ᜅ.Length;
					num = 3;
					continue;
				}
				case 1:
					goto IL_00A6;
				case 2:
					goto IL_008C;
				case 3:
					goto IL_008C;
				case 5:
				{
					int num2;
					if (num2 <= 0)
					{
						num = 1;
						continue;
					}
					this.ᜅ.WriteByte(0);
					num2--;
					num = 2;
					continue;
				}
				}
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
					if (this.ᜅ.Length == (long)(this.w * this.h * this.ᜊ + this.ᜆ))
					{
						goto IL_0116;
					}
					break;
				}
				num = 0;
				continue;
				IL_008C:
				num = 5;
			}
			IL_00A6:
			IL_0116:
			this.ᜅ.Close();
			this.src = null;
			this.ᜅ = null;
			this.ᜇ = null;
		}

		// Token: 0x06007489 RID: 29833 RVA: 0x005E3708 File Offset: 0x005E2708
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
			this.ᜋ = null;
		}

		// Token: 0x0600748A RID: 29834 RVA: 0x005E374C File Offset: 0x005E274C
		public override void write(int ulx, int uly, int w, int h)
		{
			int num = 2;
			switch (0)
			{
			default:
				for (;;)
				{
					int num2 = this.ᜈ;
					this.ᜇ.ulx = ulx;
					this.ᜇ.uly = uly;
					this.ᜇ.w = w;
					this.ᜇ.h = h;
					int num3 = this.src.getCompULX(this.ᜉ) - (int)Math.Ceiling((double)this.src.ImgULX / (double)this.src.getCompSubsX(this.ᜉ));
					int num4 = this.src.getCompULY(this.ᜉ) - (int)Math.Ceiling((double)this.src.ImgULY / (double)this.src.getCompSubsY(this.ᜉ));
					int num5 = 29;
					for (;;)
					{
						int num6;
						int num7;
						int num8;
						int num9;
						int num10;
						int num11;
						int num12;
						int num13;
						int num14;
						switch (num5)
						{
						case 0:
							num5 = 15;
							continue;
						case 1:
							if (num6 >= this.ᜁ)
							{
								num5 = 71;
								continue;
							}
							num5 = 3;
							continue;
						case 2:
							num5 = 62;
							continue;
						case 3:
							num7 = this.ᜁ;
							goto IL_0845;
						case 4:
							this.ᜇ.data_array = null;
							num5 = 66;
							continue;
						case 5:
							num8 = this.ᜁ;
							goto IL_0A2B;
						case 6:
							num9 = this.ᜀ;
							goto IL_0B9A;
						case 7:
							if (num10 < 0)
							{
								num5 = 80;
								continue;
							}
							num6 = spr\u238D.ᜀ(this.ᜇ.data_array[num11], num2) + this.ᜂ;
							num5 = 9;
							continue;
						case 8:
							goto IL_057A;
						case 9:
							this.ᜋ[num10--] = (byte)((num6 < this.ᜁ) ? this.ᜁ : ((num6 > this.ᜀ) ? this.ᜀ : num6));
							num11--;
							num5 = 8;
							continue;
						case 10:
							if (num10 < 0)
							{
								num5 = 33;
								continue;
							}
							num6 = this.ᜇ.data_array[num11] + this.ᜂ;
							num5 = 14;
							continue;
						case 11:
							goto IL_0742;
						case 12:
							goto IL_0365;
						case 13:
							num7 = num6;
							goto IL_0845;
						case 14:
							if (num6 >= this.ᜁ)
							{
								num5 = 56;
								continue;
							}
							num5 = 5;
							continue;
						case 15:
							goto IL_059B;
						case 16:
							num9 = this.ᜁ;
							goto IL_0B9A;
						case 17:
							switch (num12)
							{
							case 1:
								num13 = 0;
								num5 = 67;
								continue;
							case 2:
								num13 = 0;
								num5 = 74;
								continue;
							case 3:
								goto IL_0C69;
							case 4:
								num13 = 0;
								num5 = 70;
								continue;
							default:
								num5 = 57;
								continue;
							}
							break;
						case 18:
							goto IL_0A97;
						case 19:
							goto IL_0BFE;
						case 20:
							return;
						case 21:
							goto IL_0C46;
						case 22:
							if (num6 <= this.ᜀ)
							{
								num5 = 63;
								continue;
							}
							num5 = 85;
							continue;
						case 23:
							goto IL_0C1F;
						case 24:
							goto IL_03AC;
						case 25:
							return;
						case 26:
							num11 = this.ᜇ.offset + num13 * this.ᜇ.scanw + w - 1;
							num10 = (w << 1) - 1;
							num5 = 11;
							continue;
						case 27:
							this.ᜋ[num10--] = (byte)((num6 < this.ᜁ) ? this.ᜁ : ((num6 > this.ᜀ) ? this.ᜀ : num6));
							num11--;
							num5 = 35;
							continue;
						case 28:
							if (num2 == 0)
							{
								num5 = 50;
								continue;
							}
							num11 = this.ᜇ.offset + num13 * this.ᜇ.scanw + w - 1;
							num10 = w - 1;
							num5 = 44;
							continue;
						case 29:
							if (this.ᜇ.data_array != null)
							{
								num5 = 51;
								continue;
							}
							goto IL_02AD;
						case 30:
							goto IL_08BA;
						case 31:
							goto IL_0742;
						case 32:
							if (num6 <= this.ᜀ)
							{
								num5 = 83;
								continue;
							}
							num5 = 34;
							continue;
						case 33:
							num5 = 23;
							continue;
						case 34:
							num14 = this.ᜀ;
							goto IL_070A;
						case 35:
							goto IL_04A8;
						case 36:
							goto IL_0C1F;
						case 37:
							if (num13 >= h)
							{
								num5 = 20;
								continue;
							}
							this.ᜅ.Seek((long)(this.ᜆ + 4 * (this.w * (uly + num4 + num13) + ulx + num3)), SeekOrigin.Begin);
							num5 = 76;
							continue;
						case 38:
							if (num6 >= this.ᜁ)
							{
								num5 = 55;
								continue;
							}
							num5 = 16;
							continue;
						case 39:
							num9 = num6;
							goto IL_0B9A;
						case 40:
							if (num10 < 0)
							{
								num5 = 0;
								continue;
							}
							num6 = this.ᜇ.data_array[num11] + this.ᜂ;
							num5 = 27;
							continue;
						case 41:
							num5 = 39;
							continue;
						case 42:
							goto IL_087D;
						case 43:
							num5 = 32;
							continue;
						case 44:
							goto IL_057A;
						case 45:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								if (num10 < 0)
								{
									num5 = 30;
									continue;
								}
								num6 = spr\u238D.ᜀ(this.ᜇ.data_array[num11], num2) + this.ᜂ;
								break;
							}
							num5 = 1;
							continue;
						case 46:
							num7 = this.ᜀ;
							goto IL_0845;
						case 47:
							num14 = num6;
							goto IL_070A;
						case 48:
							if (!this.ᜇ.progressive)
							{
								num5 = 72;
								continue;
							}
							goto IL_02AD;
						case 49:
							goto IL_0A97;
						case 50:
							num11 = this.ᜇ.offset + num13 * this.ᜇ.scanw + w - 1;
							num10 = w - 1;
							num5 = 69;
							continue;
						case 51:
							num5 = 68;
							continue;
						case 52:
							num8 = num6;
							goto IL_0A2B;
						case 53:
							return;
						case 54:
							goto IL_05C0;
						case 55:
							num5 = 59;
							continue;
						case 56:
							num5 = 22;
							continue;
						case 57:
							num5 = 24;
							continue;
						case 58:
							num5 = 13;
							continue;
						case 59:
							if (num6 <= this.ᜀ)
							{
								num5 = 41;
								continue;
							}
							num5 = 6;
							continue;
						case 60:
							if (num10 < 0)
							{
								num5 = 36;
								continue;
							}
							num6 = spr\u238D.ᜀ(this.ᜇ.data_array[num11], num2) + this.ᜂ;
							num5 = 38;
							continue;
						case 61:
							if (num13 >= h)
							{
								num5 = 25;
								continue;
							}
							this.ᜅ.Seek((long)(this.ᜆ + 2 * (this.w * (uly + num4 + num13) + ulx + num3)), SeekOrigin.Begin);
							num5 = 84;
							continue;
						case 62:
							goto IL_08BA;
						case 63:
							num5 = 52;
							continue;
						case 64:
							if (this.ᜋ != null)
							{
								num5 = 78;
								continue;
							}
							goto IL_0344;
						case 65:
							goto IL_08E1;
						case 66:
							goto IL_02AD;
						case 67:
							goto IL_05C0;
						case 68:
							if (this.ᜇ.data_array.Length < w * h)
							{
								num5 = 4;
								continue;
							}
							goto IL_02AD;
						case 69:
							goto IL_04A8;
						case 70:
							goto IL_0C46;
						case 71:
							num5 = 73;
							continue;
						case 72:
							num5 = 64;
							continue;
						case 73:
							if (num6 <= this.ᜀ)
							{
								num5 = 58;
								continue;
							}
							num5 = 46;
							continue;
						case 74:
							goto IL_08E1;
						case 75:
							goto IL_087D;
						case 76:
							if (num2 == 0)
							{
								num5 = 77;
								continue;
							}
							num11 = this.ᜇ.offset + num13 * this.ᜇ.scanw + w - 1;
							num10 = (w << 2) - 1;
							num5 = 82;
							continue;
						case 77:
							num11 = this.ᜇ.offset + num13 * this.ᜇ.scanw + w - 1;
							num10 = (w << 2) - 1;
							num5 = 49;
							continue;
						case 78:
							num5 = 88;
							continue;
						case 79:
							goto IL_0344;
						case 80:
							goto IL_059B;
						case 81:
							num14 = this.ᜁ;
							goto IL_070A;
						case 82:
							goto IL_0BFE;
						case 83:
							num5 = 47;
							continue;
						case 84:
							if (num2 == 0)
							{
								num5 = 26;
								continue;
							}
							num11 = this.ᜇ.offset + num13 * this.ᜇ.scanw + w - 1;
							num10 = (w << 1) - 1;
							num5 = 75;
							continue;
						case 85:
							num8 = this.ᜀ;
							goto IL_0A2B;
						case 86:
							if (num13 >= h)
							{
								num5 = 53;
								continue;
							}
							this.ᜅ.Seek((long)(this.ᜆ + this.w * (uly + num4 + num13) + ulx + num3), SeekOrigin.Begin);
							num5 = 28;
							continue;
						case 87:
							if (num6 >= this.ᜁ)
							{
								num5 = 43;
								continue;
							}
							num5 = 81;
							continue;
						case 88:
							if (this.ᜋ.Length < this.ᜊ * w)
							{
								num5 = 79;
								continue;
							}
							goto IL_0365;
						case 89:
							if (num10 < 0)
							{
								num5 = 2;
								continue;
							}
							num6 = this.ᜇ.data_array[num11] + this.ᜂ;
							num5 = 87;
							continue;
						}
						break;
						IL_02AD:
						this.ᜇ = (DataBlkInt)this.src.getInternCompData(this.ᜇ, this.ᜉ);
						num5 = 48;
						continue;
						IL_0344:
						this.ᜋ = new byte[this.ᜊ * w];
						num5 = 12;
						continue;
						IL_0365:
						num12 = this.ᜊ;
						num5 = 17;
						continue;
						IL_04A8:
						num5 = 40;
						continue;
						IL_057A:
						num5 = 7;
						continue;
						IL_059B:
						this.ᜅ.Write(this.ᜋ, 0, w);
						num13++;
						num5 = 54;
						continue;
						IL_05C0:
						num5 = 86;
						continue;
						IL_070A:
						num6 = num14;
						this.ᜋ[num10--] = (byte)num6;
						this.ᜋ[num10--] = (byte)spr\u238D.ᜀ(num6, 8);
						num11--;
						num5 = 31;
						continue;
						IL_0742:
						num5 = 89;
						continue;
						IL_0845:
						num6 = num7;
						this.ᜋ[num10--] = (byte)num6;
						this.ᜋ[num10--] = (byte)spr\u238D.ᜀ(num6, 8);
						num11--;
						num5 = 42;
						continue;
						IL_087D:
						num5 = 45;
						continue;
						IL_08BA:
						this.ᜅ.Write(this.ᜋ, 0, w << 1);
						num13++;
						num5 = 65;
						continue;
						IL_08E1:
						num5 = 61;
						continue;
						IL_0A2B:
						num6 = num8;
						this.ᜋ[num10--] = (byte)num6;
						this.ᜋ[num10--] = (byte)spr\u238D.ᜀ(num6, 8);
						this.ᜋ[num10--] = (byte)spr\u238D.ᜀ(num6, 16);
						this.ᜋ[num10--] = (byte)spr\u238D.ᜀ(num6, 24);
						num11--;
						if (true)
						{
						}
						num5 = 18;
						continue;
						IL_0A97:
						num5 = 10;
						continue;
						IL_0B9A:
						num6 = num9;
						this.ᜋ[num10--] = (byte)num6;
						this.ᜋ[num10--] = (byte)spr\u238D.ᜀ(num6, 8);
						this.ᜋ[num10--] = (byte)spr\u238D.ᜀ(num6, 16);
						this.ᜋ[num10--] = (byte)spr\u238D.ᜀ(num6, 24);
						num11--;
						num5 = 19;
						continue;
						IL_0BFE:
						num5 = 60;
						continue;
						IL_0C1F:
						this.ᜅ.Write(this.ᜋ, 0, w << 2);
						num13++;
						num5 = 21;
						continue;
						IL_0C46:
						num5 = 37;
					}
				}
				IL_03AC:
				IL_0C69:
				throw new IOException(PdfNamedAction.b("큿얁\udc83ꚅﮇﾉﲋﺍﾏ\ue091\ue093\ue595뢗\uf599\uf29b\uf29d\ud99f芡욣쾥\udca7螩좫쮭삯욱\udcb3隵\udab7\udfb9좻즽ꖿꟁ\uaac3\ue6c5劉\ueac9귋ꃍ듏\uf2d1\ue7d3\ue7d5", num));
			}
		}

		// Token: 0x0600748B RID: 29835 RVA: 0x005E43D8 File Offset: 0x005E33D8
		public override void write()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int tileIdx = this.src.TileIdx;
					int tileCompWidth = this.src.getTileCompWidth(tileIdx, this.ᜉ);
					int tileCompHeight = this.src.getTileCompHeight(tileIdx, this.ᜉ);
					int num = 0;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							this.write(0, num, tileCompWidth, (tileCompHeight - num < 64) ? (tileCompHeight - num) : 64);
							num += 64;
							num2 = 3;
							continue;
						case 1:
							return;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00E2;
							}
							if (false)
							{
							}
							goto IL_00CA;
						case 3:
							goto IL_00CA;
						case 4:
							if (true)
							{
							}
							if (num >= tileCompHeight)
							{
								goto IL_00E2;
							}
							num2 = 0;
							continue;
						}
						break;
						IL_00CA:
						num2 = 4;
						continue;
						IL_00E2:
						num2 = 1;
					}
				}
				return;
			}
		}

		// Token: 0x0600748C RID: 29836 RVA: 0x005E44D8 File Offset: 0x005E34D8
		public override string ToString()
		{
			int num = 1;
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
				PdfNamedAction.b("㙾\uec80\ue482튄\uf586\ue088ﾊ\ue88cﶎ손풒추궖릘첚\ue59c힞膠麢薤", num),
				this.w,
				PdfNamedAction.b("ݾ", num),
				this.h,
				PdfNamedAction.b("卾ꆀ삂\uea84\uea86麗\ue48a\ue38c\uea8eﾐ\ue792떔ꪖ릘", num),
				this.ᜉ,
				PdfNamedAction.b("卾ꆀ솂\uec84\uf386ꒈ\uef8a\ue88cﾎ\ue590ﮒ떔ꪖ릘", num),
				this.ᜄ,
				PdfNamedAction.b("卾ꆀ\uf082\uec84\ue086\ue788\uee8a\ue98c꾎겐뎒", num),
				this.ᜃ,
				PdfNamedAction.b("畾풀\ued82\ue184\ue286ﮈ\ue78a\uf48c\ue68eﾐ\uf492떔얖\uf898\uf59a列\uf09e철\ue2a2욤쒦첨\ud8aa\udeac\ue9ae\ud8b0\udfb2킴趶뎸", num),
				this.ᜅ.ToString()
			});
		}

		// Token: 0x04006022 RID: 24610
		internal int ᜀ;

		// Token: 0x04006023 RID: 24611
		internal int ᜁ;

		// Token: 0x04006024 RID: 24612
		private bool \u25D8\u00A0\u0090\u007F;

		// Token: 0x04006025 RID: 24613
		internal int ᜂ;

		// Token: 0x04006026 RID: 24614
		private byte \u25D8\u009F\u00AD\u0087;

		// Token: 0x04006027 RID: 24615
		internal bool ᜃ;

		// Token: 0x04006028 RID: 24616
		private int ᜄ;

		// Token: 0x04006029 RID: 24617
		private FileStream ᜅ;

		// Token: 0x0400602A RID: 24618
		private int ᜆ;

		// Token: 0x0400602B RID: 24619
		private float \u2460\u0084\u0084\u0085;

		// Token: 0x0400602C RID: 24620
		private DataBlkInt ᜇ;

		// Token: 0x0400602D RID: 24621
		private int ᜈ;

		// Token: 0x0400602E RID: 24622
		private int ᜉ;

		// Token: 0x0400602F RID: 24623
		private bool \u25D8\u009F\u0096\u0093;

		// Token: 0x04006030 RID: 24624
		private int ᜊ;

		// Token: 0x04006031 RID: 24625
		private byte[] \u2593\u0081\u009D\u0089;

		// Token: 0x04006032 RID: 24626
		private byte[] ᜋ;
	}
}
