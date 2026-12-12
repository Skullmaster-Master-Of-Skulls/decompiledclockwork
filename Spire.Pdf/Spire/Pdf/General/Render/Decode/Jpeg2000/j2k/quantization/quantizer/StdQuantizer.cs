using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.encoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.quantization.quantizer
{
	// Token: 0x0200003B RID: 59
	public class StdQuantizer : Quantizer
	{
		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000205 RID: 517 RVA: 0x0006ACB4 File Offset: 0x00069CB4
		public virtual QuantTypeSpec QuantTypeSpec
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
				return this.ᜁ;
			}
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0006ACF8 File Offset: 0x00069CF8
		public StdQuantizer(CBlkWTDataSrc src, EncoderSpecs encSpec)
			: base(src)
		{
			this.ᜁ = encSpec.qts;
			this.ᜂ = encSpec.qsss;
			this.ᜃ = encSpec.gbs;
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0006AD30 File Offset: 0x00069D30
		public override int getNumGuardBits(int t, int c)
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
			return (int)this.ᜃ.getTileCompVal(t, c);
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0006AD80 File Offset: 0x00069D80
		public override bool isReversible(int t, int c)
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
			return this.ᜁ.isReversible(t, c);
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0006ADC8 File Offset: 0x00069DC8
		public override bool isDerived(int t, int c)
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
			return this.ᜁ.isDerived(t, c);
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0006AE10 File Offset: 0x00069E10
		public override CBlkWTData getNextCodeBlock(int c, CBlkWTData cblk)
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
			return this.getNextInternCodeBlock(c, cblk);
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0006AE54 File Offset: 0x00069E54
		public override CBlkWTData getNextInternCodeBlock(int c, CBlkWTData cblk)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					float[] array = null;
					int num = (int)this.ᜃ.getTileCompVal(this.tIdx, c);
					bool flag = this.src.getDataType(this.tIdx, c) == 3;
					int num2 = 14;
					for (;;)
					{
						int[] array2;
						SubbandAn sb;
						int num5;
						int w;
						int h;
						CBlkWTDataFloat cblkWTDataFloat;
						float num7;
						float num10;
						switch (num2)
						{
						case 0:
							goto IL_05EF;
						case 1:
							if (array2 != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_0252;
						case 2:
							goto IL_012F;
						case 3:
							num2 = 36;
							continue;
						case 4:
						{
							int num3;
							int num4;
							array2[num3] = ((num4 < 0) ? (int.MinValue | -num4) : num4);
							num3--;
							num2 = 24;
							continue;
						}
						case 5:
							return cblk;
						case 6:
						{
							cblk.magbits = num - 1 + this.src.getNomRangeBits(c) + sb.anGainExp;
							num5 = 31 - cblk.magbits;
							cblk.convertFactor = (double)(1 << num5);
							int num3 = w * h - 1;
							num2 = 21;
							continue;
						}
						case 7:
						{
							int num3;
							if (num3 < 0)
							{
								num2 = 3;
								continue;
							}
							int num4 = array2[num3] << num5;
							num2 = 4;
							continue;
						}
						case 8:
							num2 = 9;
							continue;
						case 9:
							if (array2.Length < cblkWTDataFloat.w * cblkWTDataFloat.h)
							{
								num2 = 32;
								continue;
							}
							goto IL_0286;
						case 10:
							cblk = new CBlkWTDataInt();
							num2 = 2;
							continue;
						case 11:
							if (cblkWTDataFloat == null)
							{
								num2 = 22;
								continue;
							}
							this.ᜄ = cblkWTDataFloat;
							array = (float[])cblkWTDataFloat.Data;
							array2 = (int[])cblk.Data;
							num2 = 1;
							continue;
						case 12:
						{
							float num6;
							cblk.magbits = num - 1 + sb.level - (int)Math.Floor(Math.Log((double)num6) / StdQuantizer.ᜀ);
							num7 = num6 / (float)(1 << sb.level);
							num2 = 38;
							continue;
						}
						case 13:
							goto IL_06C2;
						case 14:
							if (cblk == null)
							{
								num2 = 10;
								continue;
							}
							goto IL_012F;
						case 15:
							if (true)
							{
							}
							goto IL_0286;
						case 16:
							cblk = this.src.getNextCodeBlock(c, cblk);
							num2 = 26;
							continue;
						case 17:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0701;
							default:
							{
								if (false)
								{
								}
								int num3;
								int num4;
								array2[num3] = ((num4 < 0) ? (int.MinValue | -num4) : num4);
								int num8;
								num8--;
								num3--;
								num2 = 13;
								continue;
							}
							}
							break;
						case 18:
							goto IL_017F;
						case 19:
							goto IL_04F4;
						case 20:
							num2 = 5;
							continue;
						case 21:
							goto IL_03DE;
						case 22:
							goto IL_01D2;
						case 23:
						{
							if (flag)
							{
								num2 = 40;
								continue;
							}
							int num3 = w * h - 1;
							int num8 = cblkWTDataFloat.offset + (h - 1) * cblkWTDataFloat.scanw + w - 1;
							int num9 = w * (h - 1);
							num2 = 41;
							continue;
						}
						case 24:
							goto IL_03DE;
						case 25:
						{
							int num3;
							int num9;
							if (num3 < num9)
							{
								num2 = 37;
								continue;
							}
							int num8;
							int num4 = (int)(array[num8] * num10);
							num2 = 17;
							continue;
						}
						case 26:
							if (cblk == null)
							{
								num2 = 18;
								continue;
							}
							array2 = (int[])cblk.Data;
							num2 = 28;
							continue;
						case 27:
						{
							int num3;
							if (num3 < 0)
							{
								num2 = 20;
								continue;
							}
							int num4 = (int)((float)array2[num3] * num10);
							num2 = 43;
							continue;
						}
						case 28:
							goto IL_030F;
						case 29:
							goto IL_05EF;
						case 30:
						{
							int num3;
							if (num3 < 0)
							{
								num2 = 39;
								continue;
							}
							goto IL_06C2;
						}
						case 31:
							goto IL_030F;
						case 32:
							goto IL_0252;
						case 33:
							if (flag)
							{
								num2 = 16;
								continue;
							}
							cblkWTDataFloat = (CBlkWTDataFloat)this.src.getNextInternCodeBlock(c, cblkWTDataFloat);
							num2 = 11;
							continue;
						case 34:
						{
							if (this.isDerived(this.tIdx, c))
							{
								num2 = 12;
								continue;
							}
							float num6;
							cblk.magbits = num - 1 - (int)Math.Floor(Math.Log((double)(num6 / (sb.l2Norm * (float)(1 << sb.anGainExp)))) / StdQuantizer.ᜀ);
							num7 = num6 / (sb.l2Norm * (float)(1 << sb.anGainExp));
							num2 = 19;
							continue;
						}
						case 35:
						{
							if (this.isReversible(this.tIdx, c))
							{
								num2 = 6;
								continue;
							}
							float num6 = (float)this.ᜂ.getTileCompVal(this.tIdx, c);
							num2 = 34;
							continue;
						}
						case 36:
							return cblk;
						case 37:
						{
							int num8;
							num8 -= cblkWTDataFloat.scanw - w;
							int num9;
							num9 -= w;
							num2 = 42;
							continue;
						}
						case 38:
							goto IL_04F4;
						case 39:
							return cblk;
						case 40:
						{
							int num3 = w * h - 1;
							num2 = 29;
							continue;
						}
						case 41:
							goto IL_0703;
						case 42:
							goto IL_0701;
						case 43:
						{
							int num3;
							int num4;
							array2[num3] = ((num4 < 0) ? (int.MinValue | -num4) : num4);
							num3--;
							num2 = 0;
							continue;
						}
						}
						break;
						IL_012F:
						cblkWTDataFloat = this.ᜄ;
						num2 = 33;
						continue;
						IL_0252:
						array2 = new int[cblkWTDataFloat.w * cblkWTDataFloat.h];
						cblk.Data = array2;
						num2 = 15;
						continue;
						IL_0286:
						cblk.m = cblkWTDataFloat.m;
						cblk.n = cblkWTDataFloat.n;
						cblk.sb = cblkWTDataFloat.sb;
						cblk.ulx = cblkWTDataFloat.ulx;
						cblk.uly = cblkWTDataFloat.uly;
						cblk.w = cblkWTDataFloat.w;
						cblk.h = cblkWTDataFloat.h;
						cblk.wmseScaling = cblkWTDataFloat.wmseScaling;
						cblk.offset = 0;
						cblk.scanw = cblk.w;
						num2 = 31;
						continue;
						IL_030F:
						w = cblk.w;
						h = cblk.h;
						sb = cblk.sb;
						num2 = 35;
						continue;
						IL_03DE:
						num2 = 7;
						continue;
						IL_04F4:
						num5 = 31 - cblk.magbits;
						num7 = StdQuantizer.ᜀ(StdQuantizer.convertToExpMantissa(num7));
						num10 = 1f / ((float)(1L << this.src.getNomRangeBits(c) + sb.anGainExp) * num7);
						num10 *= (float)(1 << num5 - this.src.getFixedPoint(c));
						cblk.convertFactor = (double)num10;
						cblk.stepSize = (double)((float)(1L << this.src.getNomRangeBits(c) + sb.anGainExp) * num7);
						num2 = 23;
						continue;
						IL_05EF:
						num2 = 27;
						continue;
						IL_06C2:
						num2 = 25;
						continue;
						IL_0703:
						num2 = 30;
						continue;
						IL_0701:
						goto IL_0703;
					}
				}
				IL_017F:
				return null;
				IL_01D2:
				this.ᜄ.Data = null;
				return null;
			}
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0006B584 File Offset: 0x0006A584
		protected internal override void calcSbParams(SubbandAn sb, int c)
		{
			int num = 3;
			float num2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (!sb.isNode)
					{
						num = 1;
						continue;
					}
					goto IL_0182;
				case 1:
					num = 6;
					continue;
				case 2:
					goto IL_017D;
				case 4:
					if (this.isDerived(this.tIdx, c))
					{
						num = 7;
						continue;
					}
					goto IL_0108;
				case 5:
					return;
				case 6:
					if (this.isReversible(this.tIdx, c))
					{
						num = 2;
						continue;
					}
					goto IL_0071;
				case 7:
					goto IL_00AF;
				}
				if (sb.stepWMSE <= 0f)
				{
					num = 0;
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
					if (true)
					{
					}
					num = 5;
					continue;
				}
				IL_0071:
				num2 = (float)this.ᜂ.getTileCompVal(this.tIdx, c);
				num = 4;
			}
			return;
			IL_00AF:
			sb.stepWMSE = num2 * num2 * (float)Math.Pow(2.0, (double)(sb.anGainExp - sb.level << 1)) * sb.l2Norm * sb.l2Norm;
			return;
			IL_0108:
			sb.stepWMSE = num2 * num2;
			return;
			IL_017D:
			sb.stepWMSE = (float)Math.Pow(2.0, (double)(-(double)(this.src.getNomRangeBits(c) << 1))) * sb.l2Norm * sb.l2Norm;
			return;
			IL_0182:
			this.calcSbParams((SubbandAn)sb.LL, c);
			this.calcSbParams((SubbandAn)sb.HL, c);
			this.calcSbParams((SubbandAn)sb.LH, c);
			this.calcSbParams((SubbandAn)sb.HH, c);
			sb.stepWMSE = 1f;
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0006B768 File Offset: 0x0006A768
		public static int convertToExpMantissa(float step)
		{
			int num = (int)Math.Ceiling(-Math.Log((double)step) / StdQuantizer.ᜀ);
			if (num <= StdQuantizer.QSTEP_MAX_EXPONENT)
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
					return (num << 11) | (int)((-step * (float)(-1 << num) - 1f) * 2048f + 0.5f);
				}
			}
			return StdQuantizer.QSTEP_MAX_EXPONENT << 11;
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0006B7F0 File Offset: 0x0006A7F0
		private static float ᜀ(int A_0)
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
			return (-1f - (float)(A_0 & StdQuantizer.QSTEP_MAX_MANTISSA) / 2048f) / (float)(-1 << ((A_0 >> 11) & StdQuantizer.QSTEP_MAX_EXPONENT));
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0006B850 File Offset: 0x0006A850
		public override int getMaxMagBits(int c)
		{
			Subband anSubbandTree;
			for (;;)
			{
				IL_0034:
				anSubbandTree = this.getAnSubbandTree(this.tIdx, c);
				int num = 2;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A6;
					default:
						if (false)
						{
						}
						switch (num)
						{
						case 0:
							goto IL_00A6;
						case 1:
							if (this.isDerived(this.tIdx, c))
							{
								if (true)
								{
								}
								num = 0;
								continue;
							}
							goto IL_00B1;
						case 2:
							if (this.isReversible(this.tIdx, c))
							{
								num = 3;
								continue;
							}
							num = 1;
							continue;
						case 3:
							goto IL_0061;
						}
						goto IL_0034;
					}
				}
			}
			IL_0061:
			return this.ᜀ(anSubbandTree, c);
			IL_00A6:
			return this.ᜁ(anSubbandTree, this.tIdx, c);
			IL_00B1:
			return this.ᜀ(anSubbandTree, this.tIdx, c);
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0006B91C File Offset: 0x0006A91C
		private int ᜀ(Subband A_0, int A_1)
		{
			int num2;
			for (;;)
			{
				if (true)
				{
				}
				int num = 0;
				num2 = (int)this.ᜃ.getTileCompVal(this.tIdx, A_1);
				int num3 = 8;
				for (;;)
				{
					int num4;
					switch (num3)
					{
					case 0:
						num = num4;
						num3 = 2;
						continue;
					case 1:
						goto IL_00AE;
					case 2:
						return num;
					case 3:
						if (num4 > num)
						{
							num3 = 4;
							continue;
						}
						goto IL_00AE;
					case 4:
						num = num4;
						goto IL_0163;
					case 5:
						num = num4;
						num3 = 7;
						continue;
					case 6:
						goto IL_0097;
					case 7:
						goto IL_0137;
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0163;
						default:
							if (false)
							{
							}
							if (!A_0.isNode)
							{
								num3 = 6;
								continue;
							}
							num = this.ᜀ(A_0.LL, A_1);
							num4 = this.ᜀ(A_0.LH, A_1);
							num3 = 3;
							continue;
						}
						break;
					case 9:
						if (num4 > num)
						{
							num3 = 5;
							continue;
						}
						goto IL_0137;
					case 10:
						if (num4 > num)
						{
							num3 = 0;
							continue;
						}
						return num;
					}
					break;
					IL_00AE:
					num4 = this.ᜀ(A_0.HL, A_1);
					num3 = 9;
					continue;
					IL_0137:
					num4 = this.ᜀ(A_0.HH, A_1);
					num3 = 10;
					continue;
					IL_0163:
					num3 = 1;
				}
			}
			IL_0097:
			return num2 - 1 + this.src.getNomRangeBits(A_1) + A_0.anGainExp;
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0006BAA0 File Offset: 0x0006AAA0
		private int ᜁ(Subband A_0, int A_1, int A_2)
		{
			switch (0)
			{
			default:
			{
				int num2;
				for (;;)
				{
					int num = 0;
					num2 = (int)this.ᜃ.getTileCompVal(A_1, A_2);
					int num3 = 10;
					for (;;)
					{
						int num4;
						switch (num3)
						{
						case 0:
							return num;
						case 1:
							num = num4;
							num3 = 0;
							continue;
						case 2:
							if (num4 > num)
							{
								num3 = 8;
								continue;
							}
							goto IL_0167;
						case 3:
							num = num4;
							num3 = 9;
							continue;
						case 4:
							goto IL_008E;
						case 5:
							if (num4 > num)
							{
								num3 = 3;
								continue;
							}
							goto IL_00AE;
						case 6:
							goto IL_0167;
						case 7:
							if (num4 > num)
							{
								num3 = 1;
								continue;
							}
							return num;
						case 8:
							if (true)
							{
							}
							num = num4;
							num3 = 6;
							continue;
						case 9:
							goto IL_00AE;
						case 10:
							if (A_0.isNode)
							{
								num = this.ᜁ(A_0.LL, A_1, A_2);
								num4 = this.ᜁ(A_0.LH, A_1, A_2);
								num3 = 5;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return num;
							default:
								if (false)
								{
								}
								num3 = 4;
								continue;
							}
							break;
						}
						break;
						IL_00AE:
						num4 = this.ᜁ(A_0.HL, A_1, A_2);
						num3 = 2;
						continue;
						IL_0167:
						num4 = this.ᜁ(A_0.HH, A_1, A_2);
						num3 = 7;
					}
				}
				IL_008E:
				float num5 = (float)this.ᜂ.getTileCompVal(A_1, A_2);
				return num2 - 1 + A_0.level - (int)Math.Floor(Math.Log((double)num5) / StdQuantizer.ᜀ);
			}
			}
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0006BC58 File Offset: 0x0006AC58
		private int ᜀ(Subband A_0, int A_1, int A_2)
		{
			switch (0)
			{
			default:
			{
				int num2;
				for (;;)
				{
					int num = 0;
					num2 = (int)this.ᜃ.getTileCompVal(A_1, A_2);
					int num3 = 6;
					for (;;)
					{
						int num4;
						switch (num3)
						{
						case 0:
							goto IL_0182;
						case 1:
							return num;
						case 2:
							if (num4 > num)
							{
								num3 = 7;
								continue;
							}
							return num;
						case 3:
							num = num4;
							num3 = 4;
							continue;
						case 4:
							goto IL_00B1;
						case 5:
							if (num4 > num)
							{
								num3 = 10;
								continue;
							}
							goto IL_0182;
						case 6:
							if (A_0.isNode)
							{
								num = this.ᜀ(A_0.LL, A_1, A_2);
								num4 = this.ᜀ(A_0.LH, A_1, A_2);
								num3 = 9;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return num;
							default:
								if (false)
								{
								}
								if (true)
								{
								}
								num3 = 8;
								continue;
							}
							break;
						case 7:
							num = num4;
							num3 = 1;
							continue;
						case 8:
							goto IL_0099;
						case 9:
							if (num4 > num)
							{
								num3 = 3;
								continue;
							}
							goto IL_00B1;
						case 10:
							num = num4;
							num3 = 0;
							continue;
						}
						break;
						IL_00B1:
						num4 = this.ᜀ(A_0.HL, A_1, A_2);
						num3 = 5;
						continue;
						IL_0182:
						num4 = this.ᜀ(A_0.HH, A_1, A_2);
						num3 = 2;
					}
				}
				IL_0099:
				float num5 = (float)this.ᜂ.getTileCompVal(A_1, A_2);
				return num2 - 1 - (int)Math.Floor(Math.Log((double)(num5 / (((SubbandAn)A_0).l2Norm * (float)(1 << A_0.anGainExp)))) / StdQuantizer.ᜀ);
			}
			}
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0006BE2C File Offset: 0x0006AE2C
		// Note: this type is marked as 'beforefieldinit'.
		static StdQuantizer()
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
			StdQuantizer.QSTEP_MAX_MANTISSA = 2047;
			StdQuantizer.QSTEP_MAX_EXPONENT = 31;
			StdQuantizer.ᜀ = Math.Log(2.0);
		}

		// Token: 0x04000244 RID: 580
		public const int QSTEP_MANTISSA_BITS = 11;

		// Token: 0x04000245 RID: 581
		public const int QSTEP_EXPONENT_BITS = 5;

		// Token: 0x04000246 RID: 582
		private bool \u2609\u0082\u0091\u0094;

		// Token: 0x04000247 RID: 583
		public static readonly int QSTEP_MAX_MANTISSA;

		// Token: 0x04000248 RID: 584
		public static readonly int QSTEP_MAX_EXPONENT;

		// Token: 0x04000249 RID: 585
		private bool[] \u25D8\u0082\u009F\u0084;

		// Token: 0x0400024A RID: 586
		private byte \u25D8\u0082\u00A2\u00AC;

		// Token: 0x0400024B RID: 587
		private static double ᜀ;

		// Token: 0x0400024C RID: 588
		private QuantTypeSpec ᜁ;

		// Token: 0x0400024D RID: 589
		private int \u25D9\u009A\u00A8\u008F;

		// Token: 0x0400024E RID: 590
		private QuantStepSizeSpec ᜂ;

		// Token: 0x0400024F RID: 591
		private GuardBitsSpec ᜃ;

		// Token: 0x04000250 RID: 592
		private int \u25D8\u00A1\u0085\u009B;

		// Token: 0x04000251 RID: 593
		private CBlkWTDataFloat ᜄ;
	}
}
