using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Color;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Lut;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc
{
	// Token: 0x02000D8C RID: 3468
	public class ICCProfiler : ColorSpaceMapper
	{
		// Token: 0x060067DE RID: 26590 RVA: 0x0054389C File Offset: 0x0054289C
		public new static BlkImgDataSrc createInstance(BlkImgDataSrc src, ColorSpace csMap)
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
			return new ICCProfiler(src, csMap);
		}

		// Token: 0x060067DF RID: 26591 RVA: 0x005438E0 File Offset: 0x005428E0
		protected internal ICCProfiler(BlkImgDataSrc src, ColorSpace csMap)
			: base(src, csMap)
		{
			this.ᜀ();
			this.ᜉ = this.ᜀ(csMap);
			if (this.ncomps == 1)
			{
				this.ᜈ = new MonochromeTransformTosRGB(this.ᜉ, this.maxValueArray[0], this.shiftValueArray[0]);
				return;
			}
			this.ᜈ = new MatrixBasedTransformTosRGB(this.ᜉ, this.maxValueArray, this.shiftValueArray);
		}

		// Token: 0x060067E0 RID: 26592 RVA: 0x00543954 File Offset: 0x00542954
		private void ᜀ()
		{
			for (;;)
			{
				this.ᜆ = new DataBlkInt[this.ncomps];
				this.ᜇ = new DataBlkFloat[this.ncomps];
				int num = 0;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
				{
					if (true)
					{
					}
					if (false)
					{
					}
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (num >= this.ncomps)
							{
								num2 = 2;
								continue;
							}
							this.ᜆ[num] = new DataBlkInt();
							this.ᜇ[num] = new DataBlkFloat();
							num++;
							num2 = 1;
							continue;
						case 1:
							goto IL_0074;
						case 2:
							return;
						case 3:
							goto IL_0074;
						}
						break;
						IL_0074:
						num2 = 0;
					}
					break;
				}
				}
			}
		}

		// Token: 0x060067E1 RID: 26593 RVA: 0x00543A20 File Offset: 0x00542A20
		private RestrictedICCProfile ᜀ(ColorSpace A_0)
		{
			int num = 16;
			for (;;)
			{
				int ncomps = this.ncomps;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch (ncomps)
						{
						case 1:
							this.ᜅ = ICCMonochromeInputProfile.createInstance(A_0);
							this.ᜄ = this.ᜅ.parse();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_005A;
							default:
								if (false)
								{
								}
								num2 = 3;
								continue;
							}
							break;
						case 2:
							goto IL_0099;
						case 3:
							this.ᜅ = ICCMatrixBasedInputProfile.createInstance(A_0);
							this.ᜄ = this.ᜅ.parse();
							if (true)
							{
							}
							num2 = 4;
							continue;
						default:
							num2 = 2;
							continue;
						}
						break;
					case 1:
						goto IL_0127;
					case 2:
						num2 = 5;
						continue;
					case 3:
						if (this.ᜄ.Type != 0)
						{
							num2 = 1;
							continue;
						}
						goto IL_017A;
					case 4:
						if (this.ᜄ.Type != 1)
						{
							num2 = 6;
							continue;
						}
						goto IL_017A;
					case 5:
						goto IL_0097;
					case 6:
						goto IL_0175;
					}
					break;
				}
			}
			IL_005A:
			throw new ArgumentException(PdfNamedAction.b("轢\ue28f\ufd91望\uf195뢗펙\udf9b\udd9d\uf09f킡쮣삥솧용즫躭쒯쮱쒳펵颷\udcb9펻첽\ue0bfꯁ꧃Ʂ꿇꿉", num));
			IL_0097:
			IL_0099:
			throw new ArgumentException(PdfNamedAction.b("\ue78dﲏﺑ\uf193\uf195聯\uf699벛\uf09d햟쾡욣쎥\udaa7誩쎫좭邯톱\udbb3\udbb5좷햹튻\udbbd꺿뛁럃\ue6c5\ue0c7", num) + this.ncomps + PdfNamedAction.b("Ɥ낏ﮑ望뚕\uf197\uf799ﶛ劣얟", num));
			IL_0127:
			throw new ArgumentException(PdfNamedAction.b("轢\ue28f\ufd91望\uf195뢗펙\udf9b\udd9d\uf09f킡쮣삥솧용즫躭쒯쮱쒳펵颷\udcb9펻첽\ue0bfꯁ꧃Ʂ꿇꿉", num));
			IL_0175:
			goto IL_005A;
			IL_017A:
			return this.ᜄ;
		}

		// Token: 0x060067E2 RID: 26594 RVA: 0x00543BB0 File Offset: 0x00542BB0
		public override DataBlk getCompData(DataBlk outblk, int c)
		{
			int num = 14;
			DataBlk dataBlk;
			try
			{
				switch (0)
				{
				default:
				{
					int num2 = 20;
					for (;;)
					{
						int num3;
						int dataType;
						int num13;
						switch (num2)
						{
						case 0:
							goto IL_05CA;
						case 1:
							goto IL_0581;
						case 2:
						{
							string text = PdfNamedAction.b("얋춍펏슑\ue693秊ﺗ\uf399\uf09bﮝ튟颡蒣쾥쮧즩貫\udead슯\uddb1튳\udfb5풷\udfb9鲻\ue1bd꺿귁냃駅\ue8c7ꯉ볋뻍볏믑뇓닕\uf8d7껙돛ﻝ", num) + this.ncomps + PdfNamedAction.b("겋\ued8dﾏﾑ\ue493秊\uf697ﾙ\uf29b\uea9d肟쮡즣장쾧쾩", num);
							FacilityManager.getMsgLogger().printmsg(2, text);
							dataBlk = this.src.getCompData(outblk, c);
							num2 = 44;
							continue;
						}
						case 3:
							goto IL_0370;
						case 4:
							num2 = 0;
							continue;
						case 5:
						{
							if (num3 >= this.ncomps)
							{
								num2 = 9;
								continue;
							}
							int fixedPoint = this.src.getFixedPoint(num3);
							int num4 = this.shiftValueArray[num3];
							int num5 = this.maxValueArray[num3];
							int num6 = -1;
							int num7 = -1;
							int num8 = dataType;
							num2 = 6;
							continue;
						}
						case 6:
						{
							int num8;
							switch (num8)
							{
							case 0:
							case 1:
							case 2:
								goto IL_05B6;
							case 3:
							{
								ColorSpaceMapper.copyGeometry(this.workInt[num3], outblk);
								ColorSpaceMapper.copyGeometry(this.ᜆ[num3], outblk);
								ColorSpaceMapper.copyGeometry(this.inInt[num3], outblk);
								ColorSpaceMapper.InternalBuffer = outblk;
								this.workDataInt[num3] = (int[])this.workInt[num3].Data;
								this.inInt[num3] = (DataBlkInt)this.src.getInternCompData(this.inInt[num3], num3);
								this.dataInt[num3] = this.inInt[num3].DataInt;
								int num9 = 0;
								num2 = 34;
								continue;
							}
							case 4:
							{
								ColorSpaceMapper.copyGeometry(this.workFloat[num3], outblk);
								ColorSpaceMapper.copyGeometry(this.ᜇ[num3], outblk);
								ColorSpaceMapper.copyGeometry(this.inFloat[num3], outblk);
								ColorSpaceMapper.InternalBuffer = outblk;
								this.workDataFloat[num3] = (float[])this.workFloat[num3].Data;
								this.inFloat[num3] = (DataBlkFloat)this.src.getInternCompData(this.inFloat[num3], num3);
								this.dataFloat[num3] = this.inFloat[num3].DataFloat;
								int num10 = 0;
								num2 = 1;
								continue;
							}
							default:
								num2 = 14;
								continue;
							}
							break;
						}
						case 7:
							goto IL_05CA;
						case 8:
							((MonochromeTransformTosRGB)this.ᜈ).apply(this.workFloat[c], this.ᜇ[c]);
							num2 = 13;
							continue;
						case 9:
						{
							int num11 = dataType;
							num2 = 36;
							continue;
						}
						case 10:
							goto IL_0797;
						case 11:
						{
							int num10;
							num10++;
							num2 = 31;
							continue;
						}
						case 12:
							if (this.ncomps == 1)
							{
								num2 = 8;
								continue;
							}
							((MatrixBasedTransformTosRGB)this.ᜈ).apply(this.workFloat, this.ᜇ);
							num2 = 10;
							continue;
						case 13:
							goto IL_0797;
						case 14:
							num2 = 28;
							continue;
						case 15:
							num2 = 41;
							continue;
						case 16:
						{
							int num10;
							if (num10 >= outblk.h)
							{
								num2 = 24;
								continue;
							}
							int num12 = this.inFloat[num3].offset + num10 * this.inFloat[num3].scanw;
							num13 = num12 + this.inFloat[num3].w;
							int num14 = outblk.offset + num10 * outblk.scanw;
							int w = outblk.w;
							int num6 = num14;
							int num7 = num12;
							num2 = 17;
							continue;
						}
						case 17:
							goto IL_054A;
						case 18:
							goto IL_05DE;
						case 19:
						{
							int num7;
							if (num7 >= num13)
							{
								num2 = 40;
								continue;
							}
							int fixedPoint;
							int num4;
							int num15 = (this.dataInt[num3][num7] >> fixedPoint) + num4;
							num2 = 23;
							continue;
						}
						case 21:
							((MonochromeTransformTosRGB)this.ᜈ).apply(this.workInt[c], this.ᜆ[c]);
							num2 = 33;
							continue;
						case 22:
							goto IL_07DF;
						case 23:
						{
							int num5;
							int num6;
							int num15;
							this.workDataInt[num3][num6] = ((num15 < 0) ? 0 : ((num15 > num5) ? num5 : num15));
							int num7;
							num7++;
							num6++;
							num2 = 3;
							continue;
						}
						case 24:
							num2 = 7;
							continue;
						case 25:
							goto IL_0649;
						case 26:
							goto IL_07DF;
						case 27:
							goto IL_03A4;
						case 28:
							goto IL_020B;
						case 29:
						{
							int num7;
							if (num7 >= num13)
							{
								num2 = 11;
								continue;
							}
							int fixedPoint;
							int num4;
							float num16 = this.dataFloat[num3][num7] / (float)(1 << fixedPoint) + (float)num4;
							num2 = 35;
							continue;
						}
						case 30:
							goto IL_06C9;
						case 31:
							goto IL_0581;
						case 32:
						{
							int num9;
							if (num9 >= outblk.h)
							{
								num2 = 4;
								continue;
							}
							int num12 = this.inInt[num3].offset + num9 * this.inInt[num3].scanw;
							num13 = num12 + this.inInt[num3].w;
							int num14 = outblk.offset + num9 * outblk.scanw;
							int w2 = outblk.w;
							int num6 = num14;
							int num7 = num12;
							num2 = 38;
							continue;
						}
						case 33:
							goto IL_06C9;
						case 34:
							goto IL_03A4;
						case 35:
						{
							int num5;
							int num6;
							float num16;
							this.workDataFloat[num3][num6] = ((num16 < 0f) ? 0f : ((num16 > (float)num5) ? ((float)num5) : num16));
							int num7;
							num7++;
							num6++;
							num2 = 43;
							continue;
						}
						case 36:
						{
							int num11;
							switch (num11)
							{
							case 0:
							case 1:
							case 2:
								goto IL_07CB;
							case 3:
								num2 = 45;
								continue;
							case 4:
								num2 = 12;
								continue;
							default:
								num2 = 42;
								continue;
							}
							break;
						}
						case 37:
							goto IL_05DE;
						case 38:
							goto IL_0370;
						case 39:
							goto IL_07FE;
						case 40:
						{
							int num9;
							num9++;
							num2 = 27;
							continue;
						}
						case 41:
							if (this.ncomps != 3)
							{
								num2 = 2;
								continue;
							}
							goto IL_017A;
						case 42:
							num2 = 25;
							continue;
						case 43:
							goto IL_054A;
						case 44:
							goto IL_0175;
						case 45:
							if (this.ncomps == 1)
							{
								num2 = 21;
								continue;
							}
							((MatrixBasedTransformTosRGB)this.ᜈ).apply(this.workInt, this.ᜆ);
							num2 = 30;
							continue;
						}
						if (this.ncomps != 1)
						{
							num2 = 15;
							continue;
						}
						IL_017A:
						dataType = outblk.DataType;
						num13 = -1;
						num3 = 0;
						num2 = 18;
						continue;
						IL_0370:
						num2 = 19;
						continue;
						IL_03A4:
						num2 = 32;
						continue;
						IL_054A:
						num2 = 29;
						continue;
						IL_0581:
						num2 = 16;
						continue;
						IL_05CA:
						num3++;
						num2 = 37;
						continue;
						IL_06C9:
						outblk.progressive = this.inInt[c].progressive;
						outblk.Data = this.ᜆ[c].Data;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_05CA;
						default:
							if (false)
							{
							}
							num2 = 26;
							continue;
						}
						IL_05DE:
						num2 = 5;
						continue;
						IL_0797:
						outblk.progressive = this.inFloat[c].progressive;
						outblk.Data = this.ᜇ[c].Data;
						num2 = 22;
						continue;
						IL_07DF:
						outblk.offset = 0;
						outblk.scanw = outblk.w;
						num2 = 39;
					}
					IL_0175:
					goto IL_091C;
					IL_020B:
					IL_05B6:
					throw new ArgumentException(PdfNamedAction.b("얋\ue08d\ue68f\uf391\uf893ﾕﲗ몙\uef9b\uf19d햟킡잣쎥袧캩춫\udaad톯킱\ud8b3\ud9b5\udbb7톹鲻쪽릿닁ꇃ", num));
					IL_0649:
					IL_07CB:
					throw new ArgumentException(PdfNamedAction.b("\ue58b\ue08d\ue68f\uf391\uf893ﾕﲗ몙\uef9b\uf19d햟킡잣쎥袧캩춫\udaad톯킱\ud8b3\ud9b5\udbb7톹鲻쪽릿닁ꇃ", num));
					IL_07FE:
					break;
				}
				}
			}
			catch (MatrixBasedTransformException ex)
			{
				FacilityManager.getMsgLogger().printmsg(3, PdfNamedAction.b("\ue18b\uef8d\ue48f\ue091ﶓ\uee95뢗\uee99\uee9bﾝ캟톡슣즥\udaa7잩貫\udead슯\uddb1횳\udab5\uddb7ힹ蚻뒽", num) + ex.Message);
				if (this.pl.getParameter(PdfNamedAction.b("\ue88b\ueb8d\uf28f\ue791\uf393", num)).Equals(PdfNamedAction.b("\ue38b\ue08d", num)))
				{
					spr\u238D.ᜀ(ex, Console.Error);
				}
				else
				{
					FacilityManager.getMsgLogger().printmsg(3, PdfNamedAction.b("\ud98bﶍ\uf58f늑뎓뮕ﲗﾙﺛ\ueb9d잟薡蒣즥\ud8a7\udea9얫솭\udeaf銱튳\ud9b5쪷骹톻톽늿ꟁ\ue4c3ꋅ귇뻉귋ꟍ볏ꇑ", num));
				}
				dataBlk = null;
				goto IL_091C;
			}
			catch (MonochromeTransformException ex2)
			{
				FacilityManager.getMsgLogger().printmsg(3, PdfNamedAction.b("\ue18b\ue18dﺏ\ufd91\uf793ﺕ\uea97\uf599\uf19bﮝ肟횡횣장욧\ud9a9쪫솭슯\udfb1钳욵쪷햹\udebb튽ꖿ꿁ﻃ쳅", num) + ex2.Message);
				if (this.pl.getParameter(PdfNamedAction.b("\ue88b\ueb8d\uf28f\ue791\uf393", num)).Equals(PdfNamedAction.b("\ue38b\ue08d", num)))
				{
					spr\u238D.ᜀ(ex2, Console.Error);
				}
				else
				{
					FacilityManager.getMsgLogger().printmsg(3, PdfNamedAction.b("\ud98bﶍ\uf58f늑뎓뮕ﲗﾙﺛ\ueb9d잟薡蒣즥\ud8a7\udea9얫솭\udeaf銱튳\ud9b5쪷骹톻톽늿ꟁ\ue4c3ꋅ귇뻉귋ꟍ볏ꇑ", num));
				}
				dataBlk = null;
				goto IL_091C;
			}
			return outblk;
			IL_091C:
			if (true)
			{
			}
			return dataBlk;
		}

		// Token: 0x060067E3 RID: 26595 RVA: 0x00544518 File Offset: 0x00543518
		public override DataBlk getInternCompData(DataBlk out_Renamed, int c)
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
			return this.getCompData(out_Renamed, c);
		}

		// Token: 0x060067E4 RID: 26596 RVA: 0x0054455C File Offset: 0x0054355C
		public override string ToString()
		{
			int num = 2;
			StringBuilder stringBuilder;
			StringBuilder stringBuilder2;
			for (;;)
			{
				stringBuilder = new StringBuilder(PdfNamedAction.b("\udb7f쮁잃얅\ud887\uf889\ue38b\ue88d憐ﺑ\uf193\ue495ꊗ", num));
				stringBuilder2 = new StringBuilder();
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						stringBuilder2.Append(ICCProfiler.eol).Append(ColorSpace.indent(PdfNamedAction.b("ꁿꊁ", num), this.ᜈ.ToString()));
						num2 = 3;
						continue;
					case 1:
						goto IL_0121;
					case 2:
						stringBuilder2.Append(ICCProfiler.eol).Append(ColorSpace.indent(PdfNamedAction.b("ꁿꊁ", num), this.ᜅ.ToString()));
						num2 = 1;
						continue;
					case 3:
						goto IL_00C5;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0121;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							if (this.ᜅ != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_00C7;
						}
						break;
					case 5:
						if (this.ᜈ != null)
						{
							num2 = 0;
							continue;
						}
						goto IL_0123;
					}
					break;
					IL_00C7:
					num2 = 5;
					continue;
					IL_0121:
					goto IL_00C7;
				}
			}
			IL_00C5:
			IL_0123:
			stringBuilder.Append(ColorSpace.indent(PdfNamedAction.b("ꁿꊁ", num), stringBuilder2));
			return stringBuilder.Append(PdfNamedAction.b("\udd7f", num)).ToString();
		}

		// Token: 0x060067E5 RID: 26597 RVA: 0x005446C0 File Offset: 0x005436C0
		static ICCProfiler()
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
			ICCProfiler.eol = Environment.NewLine;
			ICCProfiler.ᜀ = RestrictedICCProfile.GRAY;
			ICCProfiler.ᜁ = RestrictedICCProfile.RED;
			ICCProfiler.ᜂ = RestrictedICCProfile.GREEN;
			ICCProfiler.ᜃ = RestrictedICCProfile.BLUE;
		}

		// Token: 0x04004F46 RID: 20294
		public new const char OPT_PREFIX = 'I';

		// Token: 0x04004F47 RID: 20295
		protected internal new static readonly string eol;

		// Token: 0x04004F48 RID: 20296
		private static readonly int ᜀ;

		// Token: 0x04004F49 RID: 20297
		private static readonly int ᜁ;

		// Token: 0x04004F4A RID: 20298
		private static readonly int ᜂ;

		// Token: 0x04004F4B RID: 20299
		private static readonly int ᜃ;

		// Token: 0x04004F4C RID: 20300
		private string \u25D9\u0089\u00AD\u009E;

		// Token: 0x04004F4D RID: 20301
		internal RestrictedICCProfile ᜄ;

		// Token: 0x04004F4E RID: 20302
		private long[] \u25D8\u0090\u00A4\u0080;

		// Token: 0x04004F4F RID: 20303
		internal ICCProfile ᜅ;

		// Token: 0x04004F50 RID: 20304
		private DataBlkInt[] ᜆ;

		// Token: 0x04004F51 RID: 20305
		private DataBlkFloat[] ᜇ;

		// Token: 0x04004F52 RID: 20306
		private byte \u2593\u0085\u00AD\u008E;

		// Token: 0x04004F53 RID: 20307
		private object ᜈ;

		// Token: 0x04004F54 RID: 20308
		private RestrictedICCProfile ᜉ;
	}
}
