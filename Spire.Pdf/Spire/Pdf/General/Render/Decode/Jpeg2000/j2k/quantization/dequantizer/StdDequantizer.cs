using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.decoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.quantization.dequantizer
{
	// Token: 0x02000E24 RID: 3620
	public class StdDequantizer : Dequantizer
	{
		// Token: 0x06006B8B RID: 27531 RVA: 0x005704D4 File Offset: 0x0056F4D4
		public StdDequantizer(CBlkQuantDataSrcDec src, int[] utrb, DecoderSpecs decSpec)
		{
			int num = 0;
			base..ctor(src, utrb, decSpec);
			if (utrb.Length != src.NumComps)
			{
				throw new ArgumentException(PdfNamedAction.b("㝽\uee7f\uf481\ue583\uea85\ue187\uee89겋ﲍ\uf28f늑\uf593\ue495ﾗ\uef99\uf19bﮝ캟횡", num));
			}
			this.ᜁ = decSpec.qsss;
			this.ᜀ = decSpec.qts;
			this.ᜂ = decSpec.gbs;
		}

		// Token: 0x06006B8C RID: 27532 RVA: 0x00570538 File Offset: 0x0056F538
		public override int getFixedPoint(int c)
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
			return 0;
		}

		// Token: 0x06006B8D RID: 27533 RVA: 0x00570574 File Offset: 0x0056F574
		public override DataBlk getCodeBlock(int c, int m, int n, SubbandSyn sb, DataBlk cblk)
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
			return this.getInternCodeBlock(c, m, n, sb, cblk);
		}

		// Token: 0x06006B8E RID: 27534 RVA: 0x005705BC File Offset: 0x0056F5BC
		public override DataBlk getInternCodeBlock(int c, int m, int n, SubbandSyn sb, DataBlk cblk)
		{
			int num = 17;
			switch (0)
			{
			default:
				for (;;)
				{
					bool flag = this.ᜀ.isReversible(this.tIdx, c);
					bool flag2 = this.ᜀ.isDerived(this.tIdx, c);
					StdDequantizerParams stdDequantizerParams = (StdDequantizerParams)this.ᜁ.getTileCompVal(this.tIdx, c);
					int num2 = (int)this.ᜂ.getTileCompVal(this.tIdx, c);
					this.ᜄ = cblk.DataType;
					int num3 = 44;
					for (;;)
					{
						int magbits;
						int num4;
						int[] array;
						int[] array2;
						float num9;
						int num10;
						float[] array3;
						int num11;
						switch (num3)
						{
						case 0:
						{
							num4 = 31 - magbits;
							int num5 = array.Length - 1;
							num3 = 29;
							continue;
						}
						case 1:
							goto IL_035A;
						case 2:
							goto IL_017C;
						case 3:
						{
							int num5;
							int num6;
							if (num5 < num6)
							{
								num3 = 37;
								continue;
							}
							int num8;
							int num7 = array2[num8];
							num3 = 21;
							continue;
						}
						case 4:
							if (flag2)
							{
								num3 = 14;
								continue;
							}
							num9 = stdDequantizerParams.nStep[sb.resLvl][sb.sbandIdx] * (float)(1L << this.rb[c] + sb.anGainExp);
							num3 = 25;
							continue;
						case 5:
							num3 = 11;
							continue;
						case 6:
							return cblk;
						case 7:
						{
							int num5;
							if (num5 < 0)
							{
								num3 = 24;
								continue;
							}
							int num7 = array[num5];
							num3 = 12;
							continue;
						}
						case 8:
							goto IL_06BC;
						case 9:
							if (cblk == null)
							{
								num3 = 32;
								continue;
							}
							goto IL_028F;
						case 10:
							return cblk;
						case 11:
							if (this.ᜄ != 3)
							{
								num3 = 2;
								continue;
							}
							goto IL_0192;
						case 12:
						{
							int num5;
							int num7;
							array[num5] = ((num7 >= 0) ? (num7 >> num4) : (-((num7 & int.MaxValue) >> num4)));
							num5--;
							num3 = 31;
							continue;
						}
						case 13:
							num3 = 6;
							continue;
						case 14:
						{
							int resLvl = this.src.getSynSubbandTree(this.TileIdx, c).resLvl;
							num9 = stdDequantizerParams.nStep[0][0] * (float)(1L << this.rb[c] + sb.anGainExp + resLvl - sb.level);
							num3 = 28;
							continue;
						}
						case 15:
							goto IL_067A;
						case 16:
							switch (num10)
							{
							case 3:
							{
								int num5 = array.Length - 1;
								num3 = 35;
								continue;
							}
							case 4:
							{
								int w = cblk.w;
								int h = cblk.h;
								int num5 = w * h - 1;
								int num8 = this.ᜃ.offset + (h - 1) * this.ᜃ.scanw + w - 1;
								int num6 = w * (h - 1);
								if (true)
								{
								}
								num3 = 36;
								continue;
							}
							default:
								num3 = 42;
								continue;
							}
							break;
						case 17:
							goto IL_05AC;
						case 18:
							goto IL_028F;
						case 19:
						{
							int num5;
							if (num5 < 0)
							{
								num3 = 13;
								continue;
							}
							int num7 = array[num5];
							num3 = 27;
							continue;
						}
						case 20:
							goto IL_0387;
						case 21:
						{
							int num5;
							int num7;
							array3[num5] = (float)((num7 >= 0) ? num7 : (-(float)(num7 & int.MaxValue))) * num9;
							int num8;
							num8--;
							num5--;
							num3 = 15;
							continue;
						}
						case 22:
							return cblk;
						case 23:
							goto IL_0387;
						case 24:
							num3 = 22;
							continue;
						case 25:
							goto IL_0500;
						case 26:
							return cblk;
						case 27:
						{
							int num5;
							int num7;
							array[num5] = (int)((float)((num7 >= 0) ? num7 : (-(float)(num7 & int.MaxValue))) * num9);
							num5--;
							num3 = 17;
							continue;
						}
						case 28:
							goto IL_0500;
						case 29:
							goto IL_041D;
						case 30:
							if (array3 != null)
							{
								num3 = 43;
								continue;
							}
							goto IL_035A;
						case 31:
							goto IL_041D;
						case 32:
							cblk = new DataBlkFloat();
							num3 = 18;
							continue;
						case 33:
							goto IL_0387;
						case 34:
						{
							int num5;
							if (num5 < 0)
							{
								num3 = 10;
								continue;
							}
							goto IL_067A;
						}
						case 35:
							goto IL_05AC;
						case 36:
							goto IL_06BC;
						case 37:
						{
							int num8;
							int w;
							num8 -= this.ᜃ.scanw - w;
							int num6;
							num6 -= w;
							num3 = 8;
							continue;
						}
						case 38:
							if (flag)
							{
								num3 = 0;
								continue;
							}
							num3 = 4;
							continue;
						case 39:
							if (array3.Length < cblk.w * cblk.h)
							{
								num3 = 1;
								continue;
							}
							goto IL_0387;
						case 40:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return cblk;
							default:
								if (false)
								{
								}
								switch (num11)
								{
								case 3:
									cblk = this.src.getCodeBlock(c, m, n, sb, cblk);
									array = (int[])cblk.Data;
									num3 = 33;
									continue;
								case 4:
									this.ᜃ = (DataBlkInt)this.src.getInternCodeBlock(c, m, n, sb, this.ᜃ);
									array2 = this.ᜃ.DataInt;
									num3 = 9;
									continue;
								default:
									num3 = 41;
									continue;
								}
								break;
							}
							break;
						case 41:
							num3 = 23;
							continue;
						case 42:
							num3 = 26;
							continue;
						case 43:
							num3 = 39;
							continue;
						case 44:
							if (flag)
							{
								num3 = 5;
								continue;
							}
							goto IL_0192;
						}
						break;
						IL_0192:
						array = null;
						array3 = null;
						array2 = null;
						num11 = this.ᜄ;
						num3 = 40;
						continue;
						IL_028F:
						cblk.ulx = this.ᜃ.ulx;
						cblk.uly = this.ᜃ.uly;
						cblk.w = this.ᜃ.w;
						cblk.h = this.ᜃ.h;
						cblk.offset = 0;
						cblk.scanw = cblk.w;
						cblk.progressive = this.ᜃ.progressive;
						array3 = (float[])cblk.Data;
						num3 = 30;
						continue;
						IL_035A:
						array3 = new float[cblk.w * cblk.h];
						cblk.Data = array3;
						num3 = 20;
						continue;
						IL_0387:
						magbits = sb.magbits;
						num3 = 38;
						continue;
						IL_041D:
						num3 = 7;
						continue;
						IL_0500:
						num4 = 31 - magbits;
						num9 /= (float)(1 << num4);
						num10 = this.ᜄ;
						num3 = 16;
						continue;
						IL_05AC:
						num3 = 19;
						continue;
						IL_067A:
						num3 = 3;
						continue;
						IL_06BC:
						num3 = 34;
					}
				}
				IL_017C:
				throw new ArgumentException(PdfNamedAction.b("\udd8e\uf490\ue592\uf094\ue596\uea98\uf29aﾜ\uf39e쒠莢풤튦좨얪\ud9ac욮쮰튲솴\udeb6횸햺캼龾곀뛂뛄돆\ue9c8뻊뻌\uaace\uf1d0뫒믔ꏖ律뿚볜ꯞ胠", num));
			}
		}

		// Token: 0x0400558A RID: 21898
		private QuantTypeSpec ᜀ;

		// Token: 0x0400558B RID: 21899
		private bool[] \u2460\u009B\u00A5\u009A;

		// Token: 0x0400558C RID: 21900
		private QuantStepSizeSpec ᜁ;

		// Token: 0x0400558D RID: 21901
		private GuardBitsSpec ᜂ;

		// Token: 0x0400558E RID: 21902
		private DataBlkInt ᜃ;

		// Token: 0x0400558F RID: 21903
		private bool \u25D9\u009B\u00A5\u00A7;

		// Token: 0x04005590 RID: 21904
		private int ᜄ;
	}
}
