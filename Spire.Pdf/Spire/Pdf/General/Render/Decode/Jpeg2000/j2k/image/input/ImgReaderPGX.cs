using System;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.io;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image.input
{
	// Token: 0x02000F5E RID: 3934
	public class ImgReaderPGX : ImgReader, EndianType
	{
		// Token: 0x060074D3 RID: 29907 RVA: 0x005E7A78 File Offset: 0x005E6A78
		public ImgReaderPGX(FileInfo in_Renamed)
		{
			int num = 4;
			base..ctor();
			if (File.Exists(in_Renamed.FullName))
			{
				goto IL_02E9;
			}
			bool flag = Directory.Exists(in_Renamed.FullName);
			IL_0288:
			if (!flag)
			{
				throw new ArgumentException(PdfNamedAction.b("튁쎃\ude85ꢇ\uec89\ue58b\ue28d\uf58f늑", num) + in_Renamed.Name + PdfNamedAction.b("ꊁ\ue083\ue985\ued87黎겋\ue08dﾏ\ue691뒓\uf395\ue097\uf399\uef9b\uea9d", num));
			}
			this.ᜁ = spr\u238D.ᜅ.ᜀ(in_Renamed, PdfNamedAction.b("\uf081", num));
			string text;
			try
			{
				StreamReader streamReader = new StreamReader(this.ᜁ);
				text = streamReader.ReadLine();
				goto IL_027D;
			}
			catch (IOException)
			{
				throw new IOException(in_Renamed.Name + PdfNamedAction.b("ꊁ\ued83\uf585ꢇ\ue489\ue38b揄낏\uf391뒓욕\udf97슙벛\uf89d즟캡솣", num));
			}
			goto IL_02E9;
			IL_027D:
			if (text == null)
			{
				throw new IOException(in_Renamed.Name + PdfNamedAction.b("ꊁ\ued83\uf585ꢇ\ueb89\ue28b꺍\uf58fﾑ\ue493\ue295\ue197몙瀞\uf79d첟잡", num));
			}
			this.ᜀ = text.Length + 1;
			spr\u238D.ᜁ ᜁ = new spr\u238D.ᜁ(text);
			try
			{
				int num2 = ᜁ.ᜁ();
				if (!ᜁ.ᜄ().Equals(PdfNamedAction.b("튁쎃", num)))
				{
					throw new IOException(in_Renamed.Name + PdfNamedAction.b("ꊁ\ued83\uf585ꢇ\ue489\ue38b揄낏\uf391뒓욕\udf97슙벛\uf89d즟캡솣", num));
				}
				string text2 = ᜁ.ᜄ();
				if (text2.Equals(PdfNamedAction.b("캁즃", num)))
				{
					this.ᜅ = 1;
				}
				else
				{
					if (!text2.Equals(PdfNamedAction.b("쾁좃", num)))
					{
						throw new IOException(in_Renamed.Name + PdfNamedAction.b("ꊁ\ued83\uf585ꢇ\ue489\ue38b揄낏\uf391뒓욕\udf97슙벛\uf89d즟캡솣", num));
					}
					this.ᜅ = 0;
				}
				if (num2 == 6)
				{
					text2 = ᜁ.ᜄ();
					if (text2.Equals(PdfNamedAction.b("\ua981", num)))
					{
						this.ᜃ = false;
					}
					else
					{
						if (text2.Equals(PdfNamedAction.b("꾁", num)))
						{
							goto IL_013F;
						}
						throw new IOException(in_Renamed.Name + PdfNamedAction.b("ꊁ\ued83\uf585ꢇ\ue489\ue38b揄낏\uf391뒓욕\udf97슙벛\uf89d즟캡솣", num));
					}
				}
				try
				{
					IL_00B1:
					this.ᜂ = int.Parse(ᜁ.ᜄ());
					if (this.ᜂ <= 0 || this.ᜂ > 31)
					{
						throw new IOException(in_Renamed.Name + PdfNamedAction.b("ꊁ\ued83\uf585ꢇ\ue489\ue38b揄낏\uf391뒓\ue095聯\uf699\uf59b瞧肟\uf2a1\ue3a3ﺥ袧첩얫슭햯", num));
					}
					this.w = int.Parse(ᜁ.ᜄ());
					this.h = int.Parse(ᜁ.ᜄ());
					goto IL_0253;
				}
				catch (FormatException)
				{
					throw new IOException(in_Renamed.Name + PdfNamedAction.b("ꊁ\ued83\uf585ꢇ\ue489\ue38b揄낏\uf391뒓욕\udf97슙벛\uf89d즟캡솣", num));
				}
				goto IL_013F;
				IL_0253:
				goto IL_029F;
				IL_013F:
				this.ᜃ = true;
				goto IL_00B1;
			}
			catch (ArgumentOutOfRangeException)
			{
				throw new IOException(in_Renamed.Name + PdfNamedAction.b("ꊁ\ued83\uf585ꢇ\ue489\ue38b揄낏\uf391뒓욕\udf97슙벛\uf89d즟캡솣", num));
			}
			IL_0275:
			this.ᜄ = 2;
			return;
			IL_029F:
			this.nc = 1;
			if (this.ᜂ <= 8)
			{
				this.ᜄ = 1;
				return;
			}
			if (this.ᜂ <= 16)
			{
				goto IL_0275;
			}
			this.ᜄ = 4;
			return;
			IL_02E9:
			flag = true;
			goto IL_0288;
		}

		// Token: 0x060074D4 RID: 29908 RVA: 0x005E7DFC File Offset: 0x005E6DFC
		public ImgReaderPGX(string inName)
			: this(new FileInfo(inName))
		{
		}

		// Token: 0x060074D5 RID: 29909 RVA: 0x005E7E18 File Offset: 0x005E6E18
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
			this.ᜁ.Close();
			this.ᜁ = null;
			this.ᜆ = null;
		}

		// Token: 0x060074D6 RID: 29910 RVA: 0x005E7E6C File Offset: 0x005E6E6C
		public override int getNomRangeBits(int c)
		{
			if (c != 0)
			{
				for (;;)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_002D;
					}
				}
				IL_002D:
				if (false)
				{
				}
				throw new ArgumentException();
			}
			return this.ᜂ;
		}

		// Token: 0x060074D7 RID: 29911 RVA: 0x005E7EB8 File Offset: 0x005E6EB8
		public override int getFixedPoint(int c)
		{
			if (c != 0)
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0025;
					}
				}
				IL_0025:
				if (false)
				{
				}
				if (true)
				{
				}
				throw new ArgumentException();
			}
			return 0;
		}

		// Token: 0x060074D8 RID: 29912 RVA: 0x005E7F00 File Offset: 0x005E6F00
		public override DataBlk getInternCompData(DataBlk blk, int c)
		{
			int num = 7;
			switch (0)
			{
			default:
				for (;;)
				{
					int num2 = 1 << this.ᜂ - 1;
					int num3 = 6;
					for (;;)
					{
						int[] array;
						switch (num3)
						{
						case 0:
							goto IL_1231;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01DD;
							default:
								if (false)
								{
								}
								num3 = 15;
								continue;
							}
							break;
						case 2:
							if (array != null)
							{
								num3 = 7;
								continue;
							}
							goto IL_11A4;
						case 3:
							if (this.ᜆ != null)
							{
								num3 = 13;
								continue;
							}
							goto IL_0150;
						case 4:
							goto IL_11A4;
						case 5:
							if (blk.DataType != 3)
							{
								num3 = 1;
								continue;
							}
							goto IL_01D0;
						case 6:
							if (c != 0)
							{
								num3 = 18;
								continue;
							}
							num3 = 5;
							continue;
						case 7:
							num3 = 14;
							continue;
						case 8:
							goto IL_01D0;
						case 9:
							goto IL_0150;
						case 10:
							goto IL_0235;
						case 11:
							goto IL_1231;
						case 12:
							if (true)
							{
							}
							goto IL_00A2;
						case 13:
							num3 = 16;
							continue;
						case 14:
							if (array.Length < blk.w * blk.h * this.ᜄ)
							{
								num3 = 4;
								continue;
							}
							goto IL_00A2;
						case 15:
							if (this.ᜇ == null)
							{
								num3 = 17;
								continue;
							}
							this.ᜇ.ulx = blk.ulx;
							this.ᜇ.uly = blk.uly;
							this.ᜇ.w = blk.w;
							this.ᜇ.h = blk.h;
							num3 = 11;
							continue;
						case 16:
							if (this.ᜆ.Length < this.ᜄ * blk.w)
							{
								num3 = 9;
								continue;
							}
							goto IL_0235;
						case 17:
							this.ᜇ = new DataBlkInt(blk.ulx, blk.uly, blk.w, blk.h);
							num3 = 0;
							continue;
						case 18:
							goto IL_009D;
						}
						break;
						IL_00A2:
						int num4 = 32 - this.ᜂ;
						num3 = 3;
						continue;
						IL_0150:
						this.ᜆ = new byte[this.ᜄ * blk.w];
						num3 = 10;
						continue;
						IL_01DD:
						num3 = 2;
						continue;
						IL_01D0:
						array = (int[])blk.Data;
						goto IL_01DD;
						IL_11A4:
						array = new int[blk.w * blk.h];
						blk.Data = array;
						num3 = 12;
						continue;
						try
						{
							IL_0235:
							for (;;)
							{
								int num5 = this.ᜄ;
								num3 = 42;
								for (;;)
								{
									int num9;
									switch (num3)
									{
									case 0:
										num3 = 16;
										continue;
									case 1:
										goto IL_0DE9;
									case 2:
									{
										int num6;
										if (num6 < 0)
										{
											num3 = 30;
											continue;
										}
										int num7;
										array[num7] = ((int)(this.ᜆ[num6--] & byte.MaxValue) | ((int)(this.ᜆ[num6--] & byte.MaxValue) << 8)) << num4 >> num4;
										num7--;
										num3 = 33;
										continue;
									}
									case 3:
										goto IL_1185;
									case 4:
										goto IL_0D9C;
									case 5:
										goto IL_102D;
									case 6:
									{
										int num8;
										switch (num8)
										{
										case 0:
										{
											int num7 = (num9 - blk.uly) * blk.w + blk.w - 1;
											int num6 = (blk.w << 1) - 1;
											num3 = 14;
											continue;
										}
										case 1:
										{
											int num7 = (num9 - blk.uly) * blk.w + blk.w - 1;
											int num6 = (blk.w << 1) - 1;
											num3 = 1;
											continue;
										}
										default:
											num3 = 94;
											continue;
										}
										break;
									}
									case 7:
										if (this.ᜃ)
										{
											num3 = 67;
											continue;
										}
										num9 = blk.uly;
										num3 = 9;
										continue;
									case 8:
									{
										int num10;
										if (num9 >= num10)
										{
											num3 = 90;
											continue;
										}
										this.ᜁ.Seek((long)(this.ᜀ + num9 * this.w + blk.ulx), SeekOrigin.Begin);
										this.ᜁ.Read(this.ᜆ, 0, blk.w);
										int num7 = (num9 - blk.uly) * blk.w + blk.w - 1;
										int num6 = blk.w - 1;
										num3 = 25;
										continue;
									}
									case 9:
										goto IL_0A6F;
									case 10:
										goto IL_0AAB;
									case 11:
									{
										int num6;
										if (num6 < 0)
										{
											num3 = 38;
											continue;
										}
										int num7;
										array[num7] = (this.ᜆ[num6--] & byte.MaxValue) << num4 >> num4;
										num7--;
										num3 = 43;
										continue;
									}
									case 12:
										goto IL_0978;
									case 13:
									{
										int num11;
										switch (num11)
										{
										case 0:
										{
											int num7 = (num9 - blk.uly) * blk.w + blk.w - 1;
											int num6 = (blk.w << 1) - 1;
											num3 = 58;
											continue;
										}
										case 1:
										{
											int num7 = (num9 - blk.uly) * blk.w + blk.w - 1;
											int num6 = (blk.w << 1) - 1;
											num3 = 91;
											continue;
										}
										default:
											num3 = 31;
											continue;
										}
										break;
									}
									case 14:
										goto IL_0FF5;
									case 15:
										goto IL_0DCC;
									case 16:
										goto IL_0AAB;
									case 17:
										goto IL_0FF5;
									case 18:
										goto IL_0F05;
									case 19:
										num3 = 10;
										continue;
									case 20:
										num3 = 15;
										continue;
									case 21:
										goto IL_0E0D;
									case 22:
										goto IL_102D;
									case 23:
										goto IL_1150;
									case 24:
									{
										int num6;
										if (num6 < 0)
										{
											num3 = 76;
											continue;
										}
										int num7;
										array[num7] = spr\u238D.ᜀ(((int)(this.ᜆ[num6--] & byte.MaxValue) | ((int)(this.ᜆ[num6--] & byte.MaxValue) << 8) | ((int)(this.ᜆ[num6--] & byte.MaxValue) << 16) | ((int)(this.ᜆ[num6--] & byte.MaxValue) << 24)) << num4, num4) - num2;
										num7--;
										num3 = 18;
										continue;
									}
									case 25:
										goto IL_0884;
									case 26:
										num3 = 51;
										continue;
									case 27:
									{
										int num10;
										if (num9 >= num10)
										{
											num3 = 44;
											continue;
										}
										this.ᜁ.Seek((long)(this.ᜀ + 2 * (num9 * this.w + blk.ulx)), SeekOrigin.Begin);
										this.ᜁ.Read(this.ᜆ, 0, blk.w << 1);
										int num8 = this.ᜅ;
										num3 = 6;
										continue;
									}
									case 28:
									{
										int num12;
										switch (num12)
										{
										case 0:
										{
											int num7 = (num9 - blk.uly) * blk.w + blk.w - 1;
											int num6 = (blk.w << 2) - 1;
											num3 = 39;
											continue;
										}
										case 1:
										{
											int num7 = (num9 - blk.uly) * blk.w + blk.w - 1;
											int num6 = (blk.w << 2) - 1;
											num3 = 55;
											continue;
										}
										default:
											num3 = 35;
											continue;
										}
										break;
									}
									case 29:
										goto IL_0611;
									case 30:
										num3 = 65;
										continue;
									case 31:
										num3 = 72;
										continue;
									case 32:
										num3 = 74;
										continue;
									case 33:
										goto IL_10F4;
									case 34:
										num9 = blk.uly;
										num3 = 4;
										continue;
									case 35:
										num3 = 29;
										continue;
									case 36:
										num3 = 3;
										continue;
									case 37:
										goto IL_08A8;
									case 38:
										num9++;
										num3 = 68;
										continue;
									case 39:
										goto IL_0F05;
									case 40:
									{
										int num6;
										if (num6 < 0)
										{
											num3 = 0;
											continue;
										}
										int num7;
										array[num7] = (((int)(this.ᜆ[num6--] & byte.MaxValue) << 24) | ((int)(this.ᜆ[num6--] & byte.MaxValue) << 16) | ((int)(this.ᜆ[num6--] & byte.MaxValue) << 8) | (int)(this.ᜆ[num6--] & byte.MaxValue)) << num4 >> num4;
										num7--;
										num3 = 77;
										continue;
									}
									case 41:
									{
										int num13;
										switch (num13)
										{
										case 0:
										{
											int num7 = (num9 - blk.uly) * blk.w + blk.w - 1;
											int num6 = (blk.w << 2) - 1;
											num3 = 21;
											continue;
										}
										case 1:
										{
											int num7 = (num9 - blk.uly) * blk.w + blk.w - 1;
											int num6 = (blk.w << 2) - 1;
											num3 = 45;
											continue;
										}
										default:
											num3 = 48;
											continue;
										}
										break;
									}
									case 42:
										switch (num5)
										{
										case 1:
										{
											int num10 = blk.uly + blk.h;
											num3 = 69;
											continue;
										}
										case 2:
										{
											int num10 = blk.uly + blk.h;
											num3 = 7;
											continue;
										}
										case 3:
											goto IL_1118;
										case 4:
										{
											int num10 = blk.uly + blk.h;
											num3 = 75;
											continue;
										}
										default:
											num3 = 20;
											continue;
										}
										break;
									case 43:
										goto IL_0884;
									case 44:
										num3 = 78;
										continue;
									case 45:
										goto IL_112C;
									case 46:
										goto IL_0C0E;
									case 47:
									{
										int num10;
										if (num9 >= num10)
										{
											num3 = 79;
											continue;
										}
										this.ᜁ.Seek((long)(this.ᜀ + 4 * (num9 * this.w + blk.ulx)), SeekOrigin.Begin);
										this.ᜁ.Read(this.ᜆ, 0, blk.w << 2);
										int num12 = this.ᜅ;
										num3 = 28;
										continue;
									}
									case 48:
										num3 = 64;
										continue;
									case 49:
										num3 = 57;
										continue;
									case 50:
										goto IL_0B9D;
									case 51:
										goto IL_1185;
									case 52:
										goto IL_0DE9;
									case 53:
										num3 = 99;
										continue;
									case 54:
										goto IL_0A6F;
									case 55:
										goto IL_0978;
									case 56:
										goto IL_040F;
									case 57:
										goto IL_1185;
									case 58:
										goto IL_10F4;
									case 59:
									{
										int num10;
										if (num9 >= num10)
										{
											num3 = 36;
											continue;
										}
										this.ᜁ.Seek((long)(this.ᜀ + num9 * this.w + blk.ulx), SeekOrigin.Begin);
										this.ᜁ.Read(this.ᜆ, 0, blk.w);
										int num7 = (num9 - blk.uly) * blk.w + blk.w - 1;
										int num6 = blk.w - 1;
										num3 = 56;
										continue;
									}
									case 60:
										goto IL_1150;
									case 61:
										goto IL_0EDB;
									case 62:
										num3 = 61;
										continue;
									case 63:
									{
										int num6;
										if (num6 < 0)
										{
											num3 = 19;
											continue;
										}
										int num7;
										array[num7] = ((int)(this.ᜆ[num6--] & byte.MaxValue) | ((int)(this.ᜆ[num6--] & byte.MaxValue) << 8) | ((int)(this.ᜆ[num6--] & byte.MaxValue) << 16) | ((int)(this.ᜆ[num6--] & byte.MaxValue) << 24)) << num4 >> num4;
										num7--;
										num3 = 97;
										continue;
									}
									case 64:
										goto IL_08D8;
									case 65:
										goto IL_0EDB;
									case 66:
									{
										int num10;
										if (num9 >= num10)
										{
											num3 = 49;
											continue;
										}
										this.ᜁ.Seek((long)(this.ᜀ + 2 * (num9 * this.w + blk.ulx)), SeekOrigin.Begin);
										this.ᜁ.Read(this.ᜆ, 0, blk.w << 1);
										int num11 = this.ᜅ;
										num3 = 13;
										continue;
									}
									case 67:
										num9 = blk.uly;
										num3 = 84;
										continue;
									case 68:
										goto IL_0D9C;
									case 69:
										if (this.ᜃ)
										{
											num3 = 34;
											continue;
										}
										num9 = blk.uly;
										num3 = 37;
										continue;
									case 70:
									{
										int num10;
										if (num9 >= num10)
										{
											num3 = 26;
											continue;
										}
										this.ᜁ.Seek((long)(this.ᜀ + 4 * (num9 * this.w + blk.ulx)), SeekOrigin.Begin);
										this.ᜁ.Read(this.ᜆ, 0, blk.w << 2);
										int num13 = this.ᜅ;
										num3 = 41;
										continue;
									}
									case 71:
										num9 = blk.uly;
										num3 = 22;
										continue;
									case 72:
										goto IL_0678;
									case 73:
										goto IL_0EF0;
									case 74:
										goto IL_0B9D;
									case 75:
										if (this.ᜃ)
										{
											num3 = 71;
											continue;
										}
										num9 = blk.uly;
										num3 = 60;
										continue;
									case 76:
										num3 = 50;
										continue;
									case 77:
										goto IL_112C;
									case 78:
										goto IL_1185;
									case 79:
										num3 = 81;
										continue;
									case 80:
									{
										int num6;
										if (num6 < 0)
										{
											num3 = 62;
											continue;
										}
										int num7;
										array[num7] = (((int)(this.ᜆ[num6--] & byte.MaxValue) << 8) | (int)(this.ᜆ[num6--] & byte.MaxValue)) << num4 >> num4;
										num7--;
										num3 = 93;
										continue;
									}
									case 81:
										goto IL_1185;
									case 82:
									{
										int num6;
										if (num6 < 0)
										{
											num3 = 53;
											continue;
										}
										int num7;
										array[num7] = spr\u238D.ᜀ((((int)(this.ᜆ[num6--] & byte.MaxValue) << 8) | (int)(this.ᜆ[num6--] & byte.MaxValue)) << num4, num4) - num2;
										num7--;
										num3 = 52;
										continue;
									}
									case 83:
										goto IL_1191;
									case 84:
										goto IL_071E;
									case 85:
									{
										int num6;
										if (num6 < 0)
										{
											num3 = 88;
											continue;
										}
										int num7;
										array[num7] = spr\u238D.ᜀ(((int)(this.ᜆ[num6--] & byte.MaxValue) | ((int)(this.ᜆ[num6--] & byte.MaxValue) << 8)) << num4, num4) - num2;
										num7--;
										num3 = 17;
										continue;
									}
									case 86:
										goto IL_040F;
									case 87:
										goto IL_071E;
									case 88:
										num3 = 73;
										continue;
									case 89:
									{
										int num6;
										if (num6 < 0)
										{
											num3 = 32;
											continue;
										}
										int num7;
										array[num7] = spr\u238D.ᜀ((((int)(this.ᜆ[num6--] & byte.MaxValue) << 24) | ((int)(this.ᜆ[num6--] & byte.MaxValue) << 16) | ((int)(this.ᜆ[num6--] & byte.MaxValue) << 8) | (int)(this.ᜆ[num6--] & byte.MaxValue)) << num4, num4) - num2;
										num7--;
										num3 = 12;
										continue;
									}
									case 90:
										num3 = 95;
										continue;
									case 91:
										goto IL_0616;
									case 92:
										num9++;
										num3 = 98;
										continue;
									case 93:
										goto IL_0616;
									case 94:
										num3 = 46;
										continue;
									case 95:
										goto IL_1185;
									case 96:
									{
										int num6;
										if (num6 < 0)
										{
											num3 = 92;
											continue;
										}
										int num7;
										array[num7] = spr\u238D.ᜀ((int)(this.ᜆ[num6--] & byte.MaxValue) << num4, num4) - num2;
										num7--;
										num3 = 86;
										continue;
									}
									case 97:
										goto IL_0E0D;
									case 98:
										goto IL_08A8;
									case 99:
										goto IL_0EF0;
									}
									break;
									IL_040F:
									num3 = 96;
									continue;
									IL_0616:
									num3 = 80;
									continue;
									IL_071E:
									num3 = 66;
									continue;
									IL_0884:
									num3 = 11;
									continue;
									IL_08A8:
									num3 = 59;
									continue;
									IL_0978:
									num3 = 89;
									continue;
									IL_0A6F:
									num3 = 27;
									continue;
									IL_0AAB:
									num9++;
									num3 = 5;
									continue;
									IL_0B9D:
									num9++;
									num3 = 23;
									continue;
									IL_0D9C:
									num3 = 8;
									continue;
									IL_0DE9:
									num3 = 82;
									continue;
									IL_0E0D:
									num3 = 63;
									continue;
									IL_0EDB:
									num9++;
									num3 = 87;
									continue;
									IL_0EF0:
									num9++;
									num3 = 54;
									continue;
									IL_0F05:
									num3 = 24;
									continue;
									IL_0FF5:
									num3 = 85;
									continue;
									IL_102D:
									num3 = 70;
									continue;
									IL_10F4:
									num3 = 2;
									continue;
									IL_112C:
									num3 = 40;
									continue;
									IL_1150:
									num3 = 47;
									continue;
									IL_1185:
									num3 = 83;
								}
							}
							IL_0611:
							throw new ApplicationException(PdfNamedAction.b("첄\ue986ﶈ\uee8aﾌ\ue18e\uf090ﾒ떔\udd96페ꦚ궜꾞醠莢잤튦캨", num));
							IL_0678:
							throw new ApplicationException(PdfNamedAction.b("첄\ue986ﶈ\uee8aﾌ\ue18e\uf090ﾒ떔\udd96페ꦚ궜꾞醠莢잤튦캨", num));
							IL_08D8:
							throw new ApplicationException(PdfNamedAction.b("첄\ue986ﶈ\uee8aﾌ\ue18e\uf090ﾒ떔\udd96페ꦚ궜꾞醠莢잤튦캨", num));
							IL_0C0E:
							throw new ApplicationException(PdfNamedAction.b("첄\ue986ﶈ\uee8aﾌ\ue18e\uf090ﾒ떔\udd96페ꦚ궜꾞醠莢잤튦캨", num));
							IL_0DCC:
							IL_1118:
							throw new IOException(PdfNamedAction.b("햄삆톈ꮊﺌ搜\ue190\ue392杖\ue596\ued98\ue89a붜\uf09e쾠쾢\udca4螦쮨슪\ud9ac芮햰횲어쎶톸鮺\udfbc\udabe뗀듂ꃄꋆꟈ\uebcaﳌ\uefce냐뷒뇔\uf7d6\uead8\ueada", num));
							IL_1191:
							goto IL_124A;
						}
						catch (IOException ex)
						{
							JJ2KExceptionHandler.handleException(ex);
							goto IL_124A;
						}
						goto IL_11A4;
						IL_1231:
						blk = this.ᜇ;
						num3 = 8;
					}
				}
				IL_009D:
				throw new ArgumentException();
				IL_124A:
				blk.progressive = false;
				blk.offset = 0;
				blk.scanw = blk.w;
				return blk;
			}
		}

		// Token: 0x060074D9 RID: 29913 RVA: 0x005E9190 File Offset: 0x005E8190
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

		// Token: 0x060074DA RID: 29914 RVA: 0x005E91D4 File Offset: 0x005E81D4
		public override bool isOrigSigned(int c)
		{
			while (c != 0)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				if (false)
				{
				}
				throw new ArgumentException();
			}
			return this.ᜃ;
		}

		// Token: 0x060074DB RID: 29915 RVA: 0x005E9220 File Offset: 0x005E8220
		public override string ToString()
		{
			int num = 5;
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
				PdfNamedAction.b("쪂\ue884\ue086\udb88\uee8a\uec8c\ueb8e\uf490\ue192얔킖솘ꆚ붜좞\ud9a0\ueba2薤骦覨", num),
				this.w,
				PdfNamedAction.b("ﮂ", num),
				this.h,
				PdfNamedAction.b("꾂ꖄ쒆\ue688\ue68aﶌ\ue08eﾐ\uf692ﮔ\ue396릘Ꚛ붜꾞趠莢\ue7a4캦\udda8蚪즬쪮솰잲\uddb4鞶蒸鮺", num),
				this.ᜂ,
				PdfNamedAction.b("꾂ꖄ\uf486\ue088\uec8a\ue38c\uea8e\uf590뎒ꢔ랖", num),
				this.ᜃ,
				PdfNamedAction.b("覂킄\ue986\ued88\uee8aﾌ\ue38e\ue890朗ﮔ\uf096릘즚ﲜ\uf19e얠첢좤\ue6a6쪨좪좬\udcae슰者華趶뎸", num),
				this.ᜁ.ToString()
			});
		}

		// Token: 0x0400605A RID: 24666
		private int ᜀ;

		// Token: 0x0400605B RID: 24667
		private FileStream ᜁ;

		// Token: 0x0400605C RID: 24668
		private int ᜂ;

		// Token: 0x0400605D RID: 24669
		private bool ᜃ;

		// Token: 0x0400605E RID: 24670
		private int ᜄ;

		// Token: 0x0400605F RID: 24671
		private string[] \u2609\u00A3\u0085\u00B0;

		// Token: 0x04006060 RID: 24672
		private int ᜅ;

		// Token: 0x04006061 RID: 24673
		private byte[] ᜆ;

		// Token: 0x04006062 RID: 24674
		private DataBlkInt ᜇ;
	}
}
