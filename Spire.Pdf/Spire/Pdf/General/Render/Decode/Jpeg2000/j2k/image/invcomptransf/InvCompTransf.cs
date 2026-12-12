using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.decoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image.invcomptransf
{
	// Token: 0x02000D4A RID: 3402
	public class InvCompTransf : ImgDataAdapter, BlkImgDataSrc
	{
		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x060066B5 RID: 26293 RVA: 0x0052EB4C File Offset: 0x0052DB4C
		public static string[][] ParameterInfo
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
				return InvCompTransf.ᜀ;
			}
		}

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x060066B6 RID: 26294 RVA: 0x0052EB8C File Offset: 0x0052DB8C
		public virtual bool Reversible
		{
			get
			{
				int num = 18;
				for (;;)
				{
					int num2 = this.ᜄ;
					int num3 = 1;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_0078;
						case 1:
							if (true)
							{
							}
							switch (num2)
							{
							case 0:
							case 1:
								return true;
							case 2:
								goto IL_0050;
							default:
								num3 = 2;
								continue;
							}
							break;
						case 2:
							num3 = 0;
							continue;
						}
						break;
					}
				}
				IL_0050:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0084:
					throw new ArgumentException(PdfNamedAction.b("\ude8f\ufd91望뚕튗쪙\ud99b\ud99d肟邡钣隥颧誩\udcab쾭슯욱钳ﾵ颷\ud9b9펻펽낿귁\uaac3ꏅꛇ뻉\ueccb뫍ꋏ돑뫓ꗕ뻗뗙껛돝臟雡跣觥蛧", num));
				default:
					if (false)
					{
					}
					return false;
				}
				return true;
				IL_0078:
				goto IL_0084;
			}
		}

		// Token: 0x060066B7 RID: 26295 RVA: 0x0052EC30 File Offset: 0x0052DC30
		public InvCompTransf(BlkImgDataSrc imgSrc, DecoderSpecs decSpec, int[] utdepth, ParameterList pl)
		{
			int num = 14;
			this.ᜅ = new int[3][];
			this.ᜉ = new DataBlkInt();
			base..ctor(imgSrc);
			this.ᜂ = decSpec.cts;
			this.ᜃ = decSpec.wfs;
			this.ᜁ = imgSrc;
			this.ᜊ = utdepth;
			this.ᜋ = !pl.getBooleanParameter(PdfNamedAction.b("\uef8b\ue18dﶏ\ue291쮓\ue295\uea97ﮙ\uf29b\ued9d욟", num));
		}

		// Token: 0x060066B8 RID: 26296 RVA: 0x0052ECA8 File Offset: 0x0052DCA8
		public override string ToString()
		{
			int num = 1;
			for (;;)
			{
				IL_001D:
				int num2 = this.ᜄ;
				for (;;)
				{
					int num3 = 1;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_009F;
						case 1:
							switch (num2)
							{
							case 0:
								goto IL_00A1;
							case 1:
								goto IL_0061;
							case 2:
								goto IL_0052;
							default:
								num3 = 2;
								continue;
							}
							break;
						case 2:
							if (true)
							{
							}
							num3 = 0;
							continue;
						}
						goto IL_001D;
					}
					IL_0061:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0077;
					}
				}
			}
			IL_0052:
			return PdfNamedAction.b("㙾\uef80\uf582\ue084\uf586愈\uee8a권욎튐잒", num);
			IL_0077:
			if (false)
			{
			}
			return PdfNamedAction.b("㙾\uef80\uf582\ue084\uf586愈\uee8a권\udd8e튐잒", num);
			IL_009F:
			throw new ArgumentException(PdfNamedAction.b("ㅾ\uee80\ued82ꖄ춆\ud988캊쪌꾎ꎐꎒꖔꞖ릘\ueb9aﲜ\ued9e햠莢\ueca4螦쪨쒪사\udfae\udeb0\uddb2킴\ud9b6춸鮺즼춾ꃀ귂뛄ꇆꛈ맊ꃌ껎ꗐ뫒뫔맖", num));
			IL_00A1:
			return PdfNamedAction.b("ㅾ\uee80ꎂ\ue684\ue886\ue488ﮊ\ue28c\ue18e\uf490ﶒ\ue194랖\ued98\ue99aﲜ\uf19e튠얢쪤햦쒨쪪\ud9ac욮\udeb0\uddb2", num);
		}

		// Token: 0x060066B9 RID: 26297 RVA: 0x0052ED78 File Offset: 0x0052DD78
		public virtual int getFixedPoint(int c)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return this.ᜁ.getFixedPoint(c);
		}

		// Token: 0x060066BA RID: 26298 RVA: 0x0052EDC0 File Offset: 0x0052DDC0
		public static int[] calcMixedBitDepths(int[] utdepth, int ttype, int[] tdepth)
		{
			int num = 7;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0288;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0317;
					default:
						if (false)
						{
						}
						num = 10;
						continue;
					}
					break;
				case 2:
					goto IL_00FB;
				case 3:
					Array.Copy(utdepth, 3, tdepth, 3, utdepth.Length - 3);
					num = 12;
					continue;
				case 4:
					if (tdepth == null)
					{
						num = 9;
						continue;
					}
					goto IL_0315;
				case 5:
					if (utdepth.Length > 3)
					{
						num = 3;
						continue;
					}
					goto IL_008E;
				case 6:
					num = 0;
					continue;
				case 8:
					goto IL_0117;
				case 9:
					tdepth = new int[utdepth.Length];
					num = 15;
					continue;
				case 10:
					if (ttype != 0)
					{
						num = 14;
						continue;
					}
					goto IL_011C;
				case 11:
					if (true)
					{
					}
					if (utdepth.Length > 3)
					{
						num = 17;
						continue;
					}
					goto IL_0186;
				case 12:
					goto IL_008E;
				case 13:
					goto IL_0186;
				case 14:
					goto IL_0310;
				case 15:
					goto IL_0315;
				case 16:
					goto IL_0278;
				case 17:
					Array.Copy(utdepth, 3, tdepth, 3, utdepth.Length - 3);
					num = 13;
					continue;
				case 18:
					switch (ttype)
					{
					case 0:
						Array.Copy(utdepth, 0, tdepth, 0, utdepth.Length);
						num = 8;
						continue;
					case 1:
						num = 5;
						continue;
					case 2:
						num = 11;
						continue;
					default:
						num = 6;
						continue;
					}
					break;
				}
				if (utdepth.Length < 3)
				{
					num = 1;
					continue;
				}
				goto IL_011C;
				IL_008E:
				tdepth[0] = MathUtil.log2((1 << utdepth[0]) + (2 << utdepth[1]) + (1 << utdepth[2]) - 1) - 2 + 1;
				tdepth[1] = MathUtil.log2((1 << utdepth[2]) + (1 << utdepth[1]) - 1) + 1;
				tdepth[2] = MathUtil.log2((1 << utdepth[0]) + (1 << utdepth[1]) - 1) + 1;
				num = 2;
				continue;
				IL_011C:
				num = 4;
				continue;
				IL_0186:
				tdepth[0] = MathUtil.log2((int)Math.Floor((double)(1 << utdepth[0]) * 0.299072 + (double)(1 << utdepth[1]) * 0.586914 + (double)(1 << utdepth[2]) * 0.114014) - 1) + 1;
				tdepth[1] = MathUtil.log2((int)Math.Floor((double)(1 << utdepth[0]) * 0.168701 + (double)(1 << utdepth[1]) * 0.331299 + (double)(1 << utdepth[2]) * 0.5) - 1) + 1;
				tdepth[2] = MathUtil.log2((int)Math.Floor((double)(1 << utdepth[0]) * 0.5 + (double)(1 << utdepth[1]) * 0.418701 + (double)(1 << utdepth[2]) * 0.081299) - 1) + 1;
				num = 16;
				continue;
				IL_0317:
				num = 18;
				continue;
				IL_0315:
				goto IL_0317;
			}
			IL_00FB:
			IL_0117:
			IL_0278:
			IL_0288:
			return tdepth;
			IL_0310:
			throw new ArgumentException();
		}

		// Token: 0x060066BB RID: 26299 RVA: 0x0052F114 File Offset: 0x0052E114
		public override int getNomRangeBits(int c)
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
			return this.ᜊ[c];
		}

		// Token: 0x060066BC RID: 26300 RVA: 0x0052F158 File Offset: 0x0052E158
		public virtual DataBlk getCompData(DataBlk blk, int c)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜄ != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0048;
				case 2:
					num = 0;
					continue;
				case 3:
					goto IL_006E;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num = 5;
						continue;
					}
					break;
				case 5:
					if (this.ᜋ)
					{
						num = 3;
						continue;
					}
					goto IL_00A6;
				}
				if (c >= 3)
				{
					break;
				}
				if (true)
				{
				}
				num = 2;
			}
			IL_0048:
			return this.ᜁ.getCompData(blk, c);
			IL_006E:
			goto IL_0048;
			IL_00A6:
			return this.getInternCompData(blk, c);
		}

		// Token: 0x060066BD RID: 26301 RVA: 0x0052F214 File Offset: 0x0052E214
		public virtual DataBlk getInternCompData(DataBlk blk, int c)
		{
			int num = 2;
			int num2;
			int num3;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_008D:
				num2 = this.ᜄ;
				num3 = 3;
				break;
			default:
				if (false)
				{
				}
				num3 = 1;
				break;
			}
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_006C;
				case 2:
					num3 = 0;
					continue;
				case 3:
					switch (num2)
					{
					case 0:
						goto IL_00C5;
					case 1:
						goto IL_005B;
					case 2:
						goto IL_0084;
					default:
						num3 = 2;
						continue;
					}
					break;
				case 4:
					goto IL_0059;
				}
				if (!this.ᜋ)
				{
					goto IL_008D;
				}
				num3 = 4;
			}
			IL_0059:
			if (true)
			{
			}
			return this.ᜁ.getInternCompData(blk, c);
			IL_005B:
			return this.ᜁ(blk, c);
			IL_006C:
			throw new ArgumentException(PdfNamedAction.b("칿\ued81\uea83ꚅ슇\uda89즋즍낏ꂑ꒓ꚕꢗ몙\uec9bﾝ튟횡蒣\uefa5袧즩쎫쎭삯\uddb1\udab3펵횷캹鲻쪽늿ꏁ\uaac3뗅껇ꗉ뻋ꏍ뇏ꛑ뷓맕뛗", num));
			IL_0084:
			return this.ᜀ(blk, c);
			IL_00C5:
			return this.ᜁ.getInternCompData(blk, c);
		}

		// Token: 0x060066BE RID: 26302 RVA: 0x0052F308 File Offset: 0x0052E308
		private DataBlk ᜁ(DataBlk A_0, int A_1)
		{
			switch (0)
			{
			default:
			{
				int num = 47;
				for (;;)
				{
					int w;
					int h;
					int[] array;
					int[] array2;
					int[] array3;
					switch (num)
					{
					case 0:
						goto IL_07B5;
					case 1:
						goto IL_03D8;
					case 2:
						if (A_1 < 3)
						{
							num = 19;
							continue;
						}
						goto IL_08BB;
					case 3:
						if (this.ᜉ.uly + this.ᜉ.h < A_0.uly + A_0.h)
						{
							num = 36;
							continue;
						}
						num = 30;
						continue;
					case 4:
						goto IL_074F;
					case 5:
						if (this.ᜇ != null)
						{
							num = 13;
							continue;
						}
						goto IL_03BF;
					case 6:
						if (this.ᜉ.uly <= A_0.uly)
						{
							num = 26;
							continue;
						}
						goto IL_0234;
					case 7:
						goto IL_02AE;
					case 8:
						if (this.ᜉ.ulx + this.ᜉ.w >= A_0.ulx + A_0.w)
						{
							num = 33;
							continue;
						}
						goto IL_0234;
					case 9:
						if (this.ᜆ.DataType != 3)
						{
							num = 15;
							continue;
						}
						goto IL_0375;
					case 10:
						num = 31;
						continue;
					case 11:
						goto IL_0375;
					case 12:
						num = 27;
						continue;
					case 13:
						num = 17;
						continue;
					case 14:
						if (this.ᜈ != null)
						{
							num = 10;
							continue;
						}
						goto IL_0422;
					case 15:
						goto IL_035C;
					case 16:
						num = 6;
						continue;
					case 17:
						if (this.ᜇ.DataType != 3)
						{
							num = 25;
							continue;
						}
						goto IL_03D8;
					case 18:
						goto IL_074F;
					case 19:
						A_0.Data = this.ᜅ[A_1];
						A_0.progressive = this.ᜉ.progressive;
						A_0.offset = (A_0.uly - this.ᜉ.uly) * this.ᜉ.w + A_0.ulx - this.ᜉ.ulx;
						A_0.scanw = this.ᜉ.w;
						this.ᜅ[A_1] = null;
						num = 21;
						continue;
					case 20:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_028F;
						default:
						{
							if (false)
							{
							}
							A_0.progressive = this.ᜆ.progressive || this.ᜇ.progressive || this.ᜈ.progressive;
							A_0.offset = 0;
							A_0.scanw = w;
							this.ᜉ.progressive = A_0.progressive;
							this.ᜉ.ulx = A_0.ulx;
							this.ᜉ.uly = A_0.uly;
							this.ᜉ.w = A_0.w;
							this.ᜉ.h = A_0.h;
							int num2 = w * h - 1;
							int num3 = this.ᜆ.offset + (h - 1) * this.ᜆ.scanw + w - 1;
							int num4 = this.ᜇ.offset + (h - 1) * this.ᜇ.scanw + w - 1;
							int num5 = this.ᜈ.offset + (h - 1) * this.ᜈ.scanw + w - 1;
							int num6 = h - 1;
							num = 0;
							continue;
						}
						}
						break;
					case 21:
						goto IL_08B9;
					case 22:
						goto IL_07B5;
					case 23:
						this.ᜅ[A_1] = null;
						num = 41;
						continue;
					case 24:
					{
						int num2;
						int num7;
						if (num2 <= num7)
						{
							num = 34;
							continue;
						}
						int num3;
						int num4;
						int num5;
						this.ᜅ[1][num2] = array[num3] - (array2[num4] + array3[num5] >> 2);
						this.ᜅ[0][num2] = array3[num5] + this.ᜅ[1][num2];
						this.ᜅ[2][num2] = array2[num4] + this.ᜅ[1][num2];
						num2--;
						num3--;
						num4--;
						num5--;
						num = 4;
						continue;
					}
					case 25:
						goto IL_03BF;
					case 26:
						num = 8;
						continue;
					case 27:
						goto IL_028F;
					case 28:
						num = 40;
						continue;
					case 29:
						goto IL_043B;
					case 30:
						if (A_1 >= 0)
						{
							num = 44;
							continue;
						}
						goto IL_08BB;
					case 31:
						if (this.ᜈ.DataType != 3)
						{
							num = 37;
							continue;
						}
						goto IL_043B;
					case 32:
						if (this.ᜅ[A_1] != null)
						{
							num = 12;
							continue;
						}
						goto IL_02AE;
					case 33:
						num = 3;
						continue;
					case 34:
					{
						int num3;
						num3 -= this.ᜆ.scanw - w;
						int num4;
						num4 -= this.ᜇ.scanw - w;
						int num5;
						num5 -= this.ᜈ.scanw - w;
						int num6;
						num6--;
						num = 22;
						continue;
					}
					case 35:
						num = 48;
						continue;
					case 36:
						goto IL_0234;
					case 37:
						goto IL_0422;
					case 38:
						if (this.ᜆ != null)
						{
							num = 45;
							continue;
						}
						goto IL_035C;
					case 39:
					{
						int num6;
						if (num6 < 0)
						{
							num = 23;
							continue;
						}
						int num2;
						int num7 = num2 - w;
						num = 18;
						continue;
					}
					case 40:
						if (A_1 < this.NumComps)
						{
							num = 46;
							continue;
						}
						goto IL_012A;
					case 41:
						goto IL_07F6;
					case 42:
						goto IL_02DC;
					case 43:
						if (this.ᜅ[A_1] != null)
						{
							num = 35;
							continue;
						}
						goto IL_0234;
					case 44:
						num = 2;
						continue;
					case 45:
						num = 9;
						continue;
					case 46:
						goto IL_011A;
					case 48:
						if (this.ᜉ.ulx <= A_0.ulx)
						{
							num = 16;
							continue;
						}
						goto IL_0234;
					}
					if (A_1 >= 3)
					{
						num = 28;
						continue;
					}
					IL_012A:
					num = 43;
					continue;
					IL_0234:
					if (true)
					{
					}
					w = A_0.w;
					h = A_0.h;
					this.ᜅ[A_1] = (int[])A_0.Data;
					num = 32;
					continue;
					IL_028F:
					if (this.ᜅ[A_1].Length != h * w)
					{
						num = 7;
						continue;
					}
					goto IL_02DC;
					IL_02AE:
					this.ᜅ[A_1] = new int[h * w];
					A_0.Data = this.ᜅ[A_1];
					num = 42;
					continue;
					IL_02DC:
					this.ᜅ[(A_1 + 1) % 3] = new int[this.ᜅ[A_1].Length];
					this.ᜅ[(A_1 + 2) % 3] = new int[this.ᜅ[A_1].Length];
					num = 38;
					continue;
					IL_035C:
					this.ᜆ = new DataBlkInt();
					num = 11;
					continue;
					IL_0375:
					num = 5;
					continue;
					IL_03BF:
					this.ᜇ = new DataBlkInt();
					num = 1;
					continue;
					IL_03D8:
					num = 14;
					continue;
					IL_0422:
					this.ᜈ = new DataBlkInt();
					num = 29;
					continue;
					IL_043B:
					this.ᜆ.w = (this.ᜇ.w = (this.ᜈ.w = A_0.w));
					this.ᜆ.h = (this.ᜇ.h = (this.ᜈ.h = A_0.h));
					this.ᜆ.ulx = (this.ᜇ.ulx = (this.ᜈ.ulx = A_0.ulx));
					this.ᜆ.uly = (this.ᜇ.uly = (this.ᜈ.uly = A_0.uly));
					this.ᜆ = (DataBlkInt)this.ᜁ.getInternCompData(this.ᜆ, 0);
					array = (int[])this.ᜆ.Data;
					this.ᜇ = (DataBlkInt)this.ᜁ.getInternCompData(this.ᜇ, 1);
					array2 = (int[])this.ᜇ.Data;
					this.ᜈ = (DataBlkInt)this.ᜁ.getInternCompData(this.ᜈ, 2);
					array3 = (int[])this.ᜈ.Data;
					num = 20;
					continue;
					IL_074F:
					num = 24;
					continue;
					IL_07B5:
					num = 39;
				}
				IL_011A:
				return this.ᜁ.getInternCompData(A_0, A_1);
				IL_07F6:
				IL_08B9:
				return A_0;
				IL_08BB:
				throw new ArgumentException();
			}
			}
		}

		// Token: 0x060066BF RID: 26303 RVA: 0x0052FBD8 File Offset: 0x0052EBD8
		private DataBlk ᜀ(DataBlk A_0, int A_1)
		{
			switch (0)
			{
			default:
			{
				int num = 20;
				for (;;)
				{
					int w;
					int h;
					int w2;
					int h2;
					int num3;
					int num4;
					int num5;
					int num6;
					float[] array2;
					float[] array3;
					float[] array4;
					int num8;
					float[] array5;
					int num10;
					DataBlkFloat dataBlkFloat;
					int num11;
					switch (num)
					{
					case 0:
						goto IL_04E6;
					case 1:
						goto IL_0524;
					case 2:
						goto IL_028F;
					case 3:
						if (this.ᜈ.DataType != 4)
						{
							num = 12;
							continue;
						}
						goto IL_016B;
					case 4:
						if (this.ᜉ.uly + this.ᜉ.h < A_0.uly + A_0.h)
						{
							num = 45;
							continue;
						}
						num = 16;
						continue;
					case 5:
					{
						w = A_0.w;
						h = A_0.h;
						int[] array = (int[])A_0.Data;
						num = 7;
						continue;
					}
					case 6:
						return A_0;
					case 7:
					{
						int[] array;
						if (array == null)
						{
							num = 22;
							continue;
						}
						goto IL_08BB;
					}
					case 8:
						if (this.ᜇ.DataType != 4)
						{
							num = 13;
							continue;
						}
						goto IL_028F;
					case 9:
						if (this.ᜆ != null)
						{
							num = 53;
							continue;
						}
						goto IL_0524;
					case 10:
					{
						A_0.progressive = this.ᜆ.progressive || this.ᜇ.progressive || this.ᜈ.progressive;
						A_0.offset = 0;
						A_0.scanw = w2;
						this.ᜉ.progressive = A_0.progressive;
						this.ᜉ.ulx = A_0.ulx;
						this.ᜉ.uly = A_0.uly;
						this.ᜉ.w = A_0.w;
						this.ᜉ.h = A_0.h;
						int num2 = w2 * h2 - 1;
						num3 = this.ᜆ.offset + (h2 - 1) * this.ᜆ.scanw + w2 - 1;
						num4 = this.ᜈ.offset + (h2 - 1) * this.ᜈ.scanw + w2 - 1;
						num5 = this.ᜇ.offset + (h2 - 1) * this.ᜇ.scanw + w2 - 1;
						num6 = h2 - 1;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0B2B;
						default:
							if (false)
							{
							}
							num = 23;
							continue;
						}
						break;
					}
					case 11:
					{
						if (num6 < 0)
						{
							num = 39;
							continue;
						}
						int num2;
						int num7 = num2 - w2;
						num = 51;
						continue;
					}
					case 12:
						goto IL_0540;
					case 13:
						goto IL_0508;
					case 14:
						A_0.Data = this.ᜅ[A_1];
						A_0.progressive = this.ᜉ.progressive;
						A_0.offset = (A_0.uly - this.ᜉ.uly) * this.ᜉ.w + A_0.ulx - this.ᜉ.ulx;
						A_0.scanw = this.ᜉ.w;
						this.ᜅ[A_1] = null;
						num = 6;
						continue;
					case 15:
						num = 4;
						continue;
					case 16:
						if (A_1 >= 0)
						{
							num = 55;
							continue;
						}
						goto IL_082A;
					case 17:
						if (A_1 < this.NumComps)
						{
							num = 5;
							continue;
						}
						goto IL_07C0;
					case 18:
						goto IL_0A23;
					case 19:
						num = 34;
						continue;
					case 21:
						num = 37;
						continue;
					case 22:
					{
						int[] array = new int[h * w];
						A_0.Data = array;
						num = 47;
						continue;
					}
					case 23:
						goto IL_04E6;
					case 24:
					{
						int num2;
						int num7;
						if (num2 <= num7)
						{
							num = 50;
							continue;
						}
						this.ᜅ[0][num2] = (int)(array2[num3] + 1.402f * array3[num5] + 0.5f);
						this.ᜅ[1][num2] = (int)(array2[num3] - 0.34413f * array4[num4] - 0.71414f * array3[num5] + 0.5f);
						this.ᜅ[2][num2] = (int)(array2[num3] + 1.772f * array4[num4] + 0.5f);
						num2--;
						num3--;
						num4--;
						num5--;
						num = 49;
						continue;
					}
					case 25:
						if (true)
						{
						}
						goto IL_012F;
					case 26:
						goto IL_045B;
					case 27:
						goto IL_016B;
					case 28:
						if (this.ᜆ.DataType != 4)
						{
							num = 1;
							continue;
						}
						goto IL_05D3;
					case 29:
					{
						int num9;
						if (num8 <= num9)
						{
							num = 32;
							continue;
						}
						int[] array;
						array[num8] = (int)array5[num10];
						num8--;
						num10--;
						num = 25;
						continue;
					}
					case 30:
						goto IL_09C5;
					case 31:
						goto IL_012F;
					case 32:
						num10 -= dataBlkFloat.scanw - w;
						num11--;
						num = 56;
						continue;
					case 33:
						if (this.ᜅ[A_1] != null)
						{
							num = 42;
							continue;
						}
						goto IL_0830;
					case 34:
						if (this.ᜉ.ulx + this.ᜉ.w >= A_0.ulx + A_0.w)
						{
							num = 15;
							continue;
						}
						goto IL_0830;
					case 35:
						if (this.ᜅ[A_1] != null)
						{
							num = 21;
							continue;
						}
						goto IL_0A23;
					case 36:
						if (this.ᜇ != null)
						{
							num = 40;
							continue;
						}
						goto IL_0508;
					case 37:
						if (this.ᜅ[A_1].Length != w2 * h2)
						{
							num = 18;
							continue;
						}
						goto IL_09C5;
					case 38:
						if (this.ᜉ.ulx <= A_0.ulx)
						{
							num = 52;
							continue;
						}
						goto IL_0830;
					case 39:
						this.ᜅ[A_1] = null;
						num = 48;
						continue;
					case 40:
						num = 8;
						continue;
					case 41:
						num = 17;
						continue;
					case 42:
						num = 38;
						continue;
					case 43:
						if (A_1 <= 3)
						{
							num = 14;
							continue;
						}
						goto IL_082A;
					case 44:
						num = 3;
						continue;
					case 45:
						goto IL_0830;
					case 46:
						if (this.ᜉ.uly <= A_0.uly)
						{
							num = 19;
							continue;
						}
						goto IL_0830;
					case 47:
						goto IL_08BB;
					case 48:
						goto IL_0581;
					case 49:
						goto IL_0B0A;
					case 50:
						goto IL_0B2B;
					case 51:
						goto IL_0B0A;
					case 52:
						num = 46;
						continue;
					case 53:
						num = 28;
						continue;
					case 54:
						goto IL_05AF;
					case 55:
						num = 43;
						continue;
					case 56:
						goto IL_05AF;
					case 57:
					{
						if (num11 < 0)
						{
							num = 58;
							continue;
						}
						int num9 = num8 - w;
						num = 31;
						continue;
					}
					case 58:
						A_0.progressive = dataBlkFloat.progressive;
						A_0.offset = 0;
						A_0.scanw = w;
						num = 26;
						continue;
					case 59:
						goto IL_05D3;
					case 60:
						if (this.ᜈ != null)
						{
							num = 44;
							continue;
						}
						goto IL_0540;
					}
					if (A_1 >= 3)
					{
						num = 41;
						continue;
					}
					goto IL_07C0;
					IL_012F:
					num = 29;
					continue;
					IL_016B:
					num = 36;
					continue;
					IL_028F:
					this.ᜆ.w = (this.ᜈ.w = (this.ᜇ.w = A_0.w));
					this.ᜆ.h = (this.ᜈ.h = (this.ᜇ.h = A_0.h));
					this.ᜆ.ulx = (this.ᜈ.ulx = (this.ᜇ.ulx = A_0.ulx));
					this.ᜆ.uly = (this.ᜈ.uly = (this.ᜇ.uly = A_0.uly));
					this.ᜆ = (DataBlkFloat)this.ᜁ.getInternCompData(this.ᜆ, 0);
					array2 = (float[])this.ᜆ.Data;
					this.ᜈ = (DataBlkFloat)this.ᜁ.getInternCompData(this.ᜈ, 1);
					array4 = (float[])this.ᜈ.Data;
					this.ᜇ = (DataBlkFloat)this.ᜁ.getInternCompData(this.ᜇ, 2);
					array3 = (float[])this.ᜇ.Data;
					num = 10;
					continue;
					IL_04E6:
					num = 11;
					continue;
					IL_0508:
					this.ᜇ = new DataBlkFloat();
					num = 2;
					continue;
					IL_0524:
					this.ᜆ = new DataBlkFloat();
					num = 59;
					continue;
					IL_0540:
					this.ᜈ = new DataBlkFloat();
					num = 27;
					continue;
					IL_05AF:
					num = 57;
					continue;
					IL_05D3:
					num = 60;
					continue;
					IL_07C0:
					num = 33;
					continue;
					IL_0830:
					w2 = A_0.w;
					h2 = A_0.h;
					this.ᜅ[A_1] = (int[])A_0.Data;
					num = 35;
					continue;
					IL_08BB:
					dataBlkFloat = new DataBlkFloat(A_0.ulx, A_0.uly, w, h);
					this.ᜁ.getInternCompData(dataBlkFloat, A_1);
					array5 = (float[])dataBlkFloat.Data;
					num8 = w * h - 1;
					num10 = dataBlkFloat.offset + (h - 1) * dataBlkFloat.scanw + w - 1;
					num11 = h - 1;
					num = 54;
					continue;
					IL_09C5:
					this.ᜅ[(A_1 + 1) % 3] = new int[this.ᜅ[A_1].Length];
					this.ᜅ[(A_1 + 2) % 3] = new int[this.ᜅ[A_1].Length];
					num = 9;
					continue;
					IL_0A23:
					this.ᜅ[A_1] = new int[h2 * w2];
					A_0.Data = this.ᜅ[A_1];
					num = 30;
					continue;
					IL_0B0A:
					num = 24;
					continue;
					IL_0B2B:
					num3 -= this.ᜆ.scanw - w2;
					num4 -= this.ᜈ.scanw - w2;
					num5 -= this.ᜇ.scanw - w2;
					num6--;
					num = 0;
				}
				IL_045B:
				IL_0581:
				return A_0;
				IL_082A:
				throw new ArgumentException();
			}
			}
		}

		// Token: 0x060066C0 RID: 26304 RVA: 0x00530718 File Offset: 0x0052F718
		public override void setTile(int x, int y)
		{
			int num = 3;
			for (;;)
			{
				if (true)
				{
				}
				this.ᜁ.setTile(x, y);
				this.tIdx = this.TileIdx;
				int num2 = 14;
				for (;;)
				{
					int num3;
					int num4;
					int num5;
					int num6;
					switch (num2)
					{
					case 0:
						num3 = 3;
						goto IL_0178;
					case 1:
						if (num4 == 3)
						{
							num2 = 3;
							continue;
						}
						num2 = 11;
						continue;
					case 2:
						goto IL_0195;
					case 3:
						goto IL_0132;
					case 4:
						num3 = this.ᜁ.NumComps;
						goto IL_0178;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0195;
						default:
							goto IL_00C0;
						}
						break;
					case 6:
						num4 += (this.ᜃ.isReversible(this.tIdx, num5) ? 1 : 0);
						num5++;
						num2 = 15;
						continue;
					case 7:
						this.ᜄ = 2;
						num2 = 9;
						continue;
					case 8:
						num2 = 4;
						continue;
					case 9:
						return;
					case 10:
						num2 = 1;
						continue;
					case 11:
						if (num4 == 0)
						{
							num2 = 7;
							continue;
						}
						goto IL_01F2;
					case 12:
						if (num5 >= num6)
						{
							num2 = 10;
							continue;
						}
						num2 = 6;
						continue;
					case 13:
						goto IL_015C;
					case 14:
						if ((int)this.ᜂ.getTileDef(this.tIdx) == 0)
						{
							num2 = 5;
							continue;
						}
						num2 = 2;
						continue;
					case 15:
						goto IL_015C;
					}
					break;
					IL_0195:
					if (this.ᜁ.NumComps <= 3)
					{
						num2 = 8;
						continue;
					}
					num2 = 0;
					continue;
					IL_015C:
					num2 = 12;
					continue;
					IL_0178:
					num6 = num3;
					num4 = 0;
					num5 = 0;
					num2 = 13;
				}
			}
			IL_00C0:
			if (false)
			{
			}
			this.ᜄ = 0;
			return;
			IL_0132:
			this.ᜄ = 1;
			return;
			IL_01F2:
			throw new ArgumentException(PdfNamedAction.b("횀\ue282\uf384\ue286\ue588\uee8a歷꾎\ue590\ue192\uf494練\uea98ﶚ\uf29c\ued9e철슢톤캦욨얪趬캮\udfb0ힲ閴풶횸횺춼킾꿀ꛂꯄ돆\ue9c8뿊뿌껎뿐ꃒ돔룖ꯘ뛚볜ꯞ裠賢诤쟦蟨蓪駬쿮鋰鳲鷴鋶诸黺鏼课℀樂欄✆紈戊愌樎", num) + this.tIdx);
		}

		// Token: 0x060066C1 RID: 26305 RVA: 0x0053093C File Offset: 0x0052F93C
		public override void nextTile()
		{
			int num = 4;
			for (;;)
			{
				this.ᜁ.nextTile();
				this.tIdx = this.TileIdx;
				int num2 = 15;
				for (;;)
				{
					int num3;
					int num4;
					int num5;
					int num6;
					switch (num2)
					{
					case 0:
						goto IL_0130;
					case 1:
						this.ᜄ = 2;
						num2 = 2;
						continue;
					case 2:
						return;
					case 3:
						if (num3 >= num4)
						{
							num2 = 6;
							continue;
						}
						num2 = 4;
						continue;
					case 4:
						num5 += (this.ᜃ.isReversible(this.tIdx, num3) ? 1 : 0);
						num3++;
						num2 = 7;
						continue;
					case 5:
						goto IL_015A;
					case 6:
						num2 = 10;
						continue;
					case 7:
						goto IL_015A;
					case 8:
						if (true)
						{
						}
						if (num5 == 0)
						{
							num2 = 1;
							continue;
						}
						goto IL_01F0;
					case 9:
						goto IL_0193;
					case 10:
						if (num5 == 3)
						{
							num2 = 0;
							continue;
						}
						num2 = 8;
						continue;
					case 11:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0193;
						default:
							goto IL_00B6;
						}
						break;
					case 12:
						num6 = 3;
						goto IL_0176;
					case 13:
						num2 = 14;
						continue;
					case 14:
						num6 = this.ᜁ.NumComps;
						goto IL_0176;
					case 15:
						if ((int)this.ᜂ.getTileDef(this.tIdx) == 0)
						{
							num2 = 11;
							continue;
						}
						num2 = 9;
						continue;
					}
					break;
					IL_0193:
					if (this.ᜁ.NumComps <= 3)
					{
						num2 = 13;
						continue;
					}
					num2 = 12;
					continue;
					IL_015A:
					num2 = 3;
					continue;
					IL_0176:
					num4 = num6;
					num5 = 0;
					num3 = 0;
					num2 = 5;
				}
			}
			IL_00B6:
			if (false)
			{
			}
			this.ᜄ = 0;
			return;
			IL_0130:
			this.ᜄ = 1;
			return;
			IL_01F0:
			throw new ArgumentException(PdfNamedAction.b("햁\ue583\uf085\ued87\ue689\ue98b揄낏\ue691\ue693\uf795\uf697\ue999瀞\uf19d튟쾡얣튥솧얩슫躭톯\udcb1킳隵\udbb7햹톻캽꾿곁ꇃ\ua8c5볇\ueac9룋볍뇏병ꟓ냕럗꣙뇛뿝铟诡诣裥죧蓩菫髭탯釱鯳黵鷷裹駻都瓿∁洃栅⠇縉攋戍甏", num) + this.tIdx);
		}

		// Token: 0x060066C2 RID: 26306 RVA: 0x00530B5C File Offset: 0x0052FB5C
		// Note: this type is marked as 'beforefieldinit'.
		static InvCompTransf()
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
		}

		// Token: 0x04004DE2 RID: 19938
		public const int NONE = 0;

		// Token: 0x04004DE3 RID: 19939
		public const char OPT_PREFIX = 'M';

		// Token: 0x04004DE4 RID: 19940
		public const int INV_RCT = 1;

		// Token: 0x04004DE5 RID: 19941
		public const int INV_ICT = 2;

		// Token: 0x04004DE6 RID: 19942
		private static readonly string[][] ᜀ;

		// Token: 0x04004DE7 RID: 19943
		private BlkImgDataSrc ᜁ;

		// Token: 0x04004DE8 RID: 19944
		private CompTransfSpec ᜂ;

		// Token: 0x04004DE9 RID: 19945
		private SynWTFilterSpec ᜃ;

		// Token: 0x04004DEA RID: 19946
		private int ᜄ;

		// Token: 0x04004DEB RID: 19947
		private int[] \u25D9\u00AC\u0086\u00A9;

		// Token: 0x04004DEC RID: 19948
		private int[] \u2460\u00AB\u0096\u0090;

		// Token: 0x04004DED RID: 19949
		private byte[] \u2460\u009A\u00AF\u00A2;

		// Token: 0x04004DEE RID: 19950
		private int[][] ᜅ;

		// Token: 0x04004DEF RID: 19951
		private DataBlk ᜆ;

		// Token: 0x04004DF0 RID: 19952
		private DataBlk ᜇ;

		// Token: 0x04004DF1 RID: 19953
		private DataBlk ᜈ;

		// Token: 0x04004DF2 RID: 19954
		private DataBlkInt ᜉ;

		// Token: 0x04004DF3 RID: 19955
		private int[] ᜊ;

		// Token: 0x04004DF4 RID: 19956
		private byte[] \u25D8\u0083\u008B\u0081;

		// Token: 0x04004DF5 RID: 19957
		private bool ᜋ;
	}
}
