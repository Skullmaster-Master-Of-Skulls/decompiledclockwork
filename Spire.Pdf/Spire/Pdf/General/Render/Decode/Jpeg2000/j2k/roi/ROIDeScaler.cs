using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.decoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.quantization.dequantizer;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.roi
{
	// Token: 0x02000E5B RID: 3675
	public class ROIDeScaler : MultiResImgDataAdapter, CBlkQuantDataSrcDec
	{
		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x06006D23 RID: 27939 RVA: 0x0058A7E4 File Offset: 0x005897E4
		public virtual int CbULX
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
				return this.ᜂ.CbULX;
			}
		}

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x06006D24 RID: 27940 RVA: 0x0058A82C File Offset: 0x0058982C
		public virtual int CbULY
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
				return this.ᜂ.CbULY;
			}
		}

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x06006D25 RID: 27941 RVA: 0x0058A874 File Offset: 0x00589874
		public static string[][] ParameterInfo
		{
			get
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
				return ROIDeScaler.ᜁ;
			}
		}

		// Token: 0x06006D26 RID: 27942 RVA: 0x0058A8B4 File Offset: 0x005898B4
		public ROIDeScaler(CBlkQuantDataSrcDec src, MaxShiftSpec mss)
			: base(src)
		{
			this.ᜂ = src;
			this.ᜀ = mss;
		}

		// Token: 0x06006D27 RID: 27943 RVA: 0x0058A8D8 File Offset: 0x005898D8
		public override SubbandSyn getSynSubbandTree(int t, int c)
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
			return this.ᜂ.getSynSubbandTree(t, c);
		}

		// Token: 0x06006D28 RID: 27944 RVA: 0x0058A920 File Offset: 0x00589920
		public virtual DataBlk getCodeBlock(int c, int m, int n, SubbandSyn sb, DataBlk cblk)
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

		// Token: 0x06006D29 RID: 27945 RVA: 0x0058A968 File Offset: 0x00589968
		public virtual DataBlk getInternCodeBlock(int c, int m, int n, SubbandSyn sb, DataBlk cblk)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return cblk;
					default:
					{
						if (false)
						{
						}
						cblk = this.ᜂ.getInternCodeBlock(c, m, n, sb, cblk);
						bool flag = false;
						int num = 20;
						for (;;)
						{
							int num2;
							int num7;
							switch (num)
							{
							case 0:
								if (!flag)
								{
									num = 2;
									continue;
								}
								return cblk;
							case 1:
							{
								int num3;
								num2 -= num3;
								int num4;
								num4--;
								num = 4;
								continue;
							}
							case 2:
								if (true)
								{
								}
								num = 8;
								continue;
							case 3:
								goto IL_0129;
							case 4:
								goto IL_01AE;
							case 5:
							{
								int[] array;
								int num5;
								int num6;
								array[num2] = (num5 & ~num6) | (1 << 30 - sb.magbits);
								num = 7;
								continue;
							}
							case 6:
							{
								int num4;
								if (num4 <= 0)
								{
									num = 12;
									continue;
								}
								int w;
								num7 = w;
								num = 19;
								continue;
							}
							case 7:
								goto IL_0217;
							case 8:
							{
								if (cblk == null)
								{
									num = 15;
									continue;
								}
								int[] array = (int[])cblk.Data;
								int ulx = cblk.ulx;
								int uly = cblk.uly;
								int w = cblk.w;
								int h = cblk.h;
								int num8 = (int)this.ᜀ.getTileCompVal(this.TileIdx, c);
								int num9 = (1 << sb.magbits) - 1 << 31 - sb.magbits;
								int num6 = ~num9 & int.MaxValue;
								int num3 = cblk.scanw - w;
								num2 = cblk.offset + cblk.scanw * (h - 1) + w - 1;
								int num4 = h;
								num = 16;
								continue;
							}
							case 9:
								goto IL_0179;
							case 10:
							{
								int num5;
								int num6;
								if ((num5 & num6) != 0)
								{
									num = 5;
									continue;
								}
								goto IL_0217;
							}
							case 11:
								if (this.ᜀ.getTileCompVal(this.TileIdx, c) == null)
								{
									num = 9;
									continue;
								}
								goto IL_0129;
							case 12:
								return cblk;
							case 13:
								goto IL_0217;
							case 14:
							{
								int num5;
								int num9;
								if ((num5 & num9) == 0)
								{
									num = 22;
									continue;
								}
								num = 10;
								continue;
							}
							case 15:
								return cblk;
							case 16:
								goto IL_01AE;
							case 17:
								num = 11;
								continue;
							case 18:
								goto IL_0155;
							case 19:
								goto IL_0155;
							case 20:
								if (this.ᜀ != null)
								{
									num = 17;
									continue;
								}
								goto IL_0179;
							case 21:
							{
								if (num7 <= 0)
								{
									num = 1;
									continue;
								}
								int[] array;
								int num5 = array[num2];
								num = 14;
								continue;
							}
							case 22:
							{
								int[] array;
								int num5;
								int num8;
								array[num2] = (num5 & int.MinValue) | (num5 << num8);
								num = 13;
								continue;
							}
							}
							break;
							IL_0129:
							num = 0;
							continue;
							IL_0155:
							num = 21;
							continue;
							IL_0179:
							flag = true;
							num = 3;
							continue;
							IL_01AE:
							num = 6;
							continue;
							IL_0217:
							num7--;
							num2--;
							num = 18;
						}
						break;
					}
					}
				}
				return cblk;
			}
		}

		// Token: 0x06006D2A RID: 27946 RVA: 0x0058ACB8 File Offset: 0x00589CB8
		public static ROIDeScaler createInstance(CBlkQuantDataSrcDec src, ParameterList pl, DecoderSpecs decSpec)
		{
			int num = 19;
			for (;;)
			{
				IL_003D:
				if (true)
				{
				}
				pl.checkList('R', ParameterList.toNameArray(ROIDeScaler.ᜁ));
				string parameter = pl.getParameter(PdfNamedAction.b("쎐ﶒ杖좖\ueb98\uf49a\uf49c", num));
				int num2 = 3;
				for (;;)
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
						switch (num2)
						{
						case 0:
							num2 = 2;
							continue;
						case 1:
							goto IL_00B1;
						case 2:
							goto IL_009E;
						case 3:
							if (parameter == null)
							{
								num2 = 0;
								continue;
							}
							goto IL_008B;
						}
						goto IL_003D;
					}
					IL_009E:
					if (decSpec.rois != null)
					{
						goto IL_00B3;
					}
					num2 = 1;
				}
			}
			IL_008B:
			return new ROIDeScaler(src, null);
			IL_00B1:
			goto IL_008B;
			IL_00B3:
			return new ROIDeScaler(src, decSpec.rois);
		}

		// Token: 0x06006D2B RID: 27947 RVA: 0x0058AD84 File Offset: 0x00589D84
		// Note: this type is marked as 'beforefieldinit'.
		static ROIDeScaler()
		{
			int num = 14;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			string[][] array = new string[1][];
			string[][] array2 = array;
			int num2 = 0;
			string[] array3 = new string[4];
			array3[0] = PdfNamedAction.b("\ude8b\ue08dﾏ춑\ue693秊\uf197", num);
			array3[2] = PdfNamedAction.b("\ud88b\ue68d憐\ue191뒓\uf795\uea97ﶙ\ue99b\uf39d얟첡킣蚥얧쮩잫쮭쎯銱잳쎵쪷\udfb9鲻쪽\ua8bfꏁ냃\ue6c5볇ꋉ꧋\ueecd뻏뷑\uf4d3蓕韗鏙ﳛ뫝藟쿡韣藥觧蛩藫胭韯틱鷳藵\ud8f7諹駻賽替洁瘃欅洇渉∋⸍吏眑眓礕甗標減笝匟儡䴣䤥䘧\u0a29䔫崭\u102f嘱嬳堵崷ᨹ倻圽⬿❁摃㉅⁇⽉㹋⭍灏㭑❓癕㙗㕙籛ౝ⽟⭡䑣ཥ٧䩩ᡫ٭ᕯ剱ᵳ᭵\u1977ᵹ\u197b", num);
			array2[num2] = array3;
			ROIDeScaler.ᜁ = array;
		}

		// Token: 0x040057B0 RID: 22448
		private byte \u25D9\u00AC\u008Bª;

		// Token: 0x040057B1 RID: 22449
		private byte[] \u2609\u00AF\u00A5\u007F;

		// Token: 0x040057B2 RID: 22450
		public const char OPT_PREFIX = 'R';

		// Token: 0x040057B3 RID: 22451
		private string[] \u25D9\u00A3\u0090\u0089;

		// Token: 0x040057B4 RID: 22452
		private byte[] \u2460\u0085\u00AF\u007F;

		// Token: 0x040057B5 RID: 22453
		private MaxShiftSpec ᜀ;

		// Token: 0x040057B6 RID: 22454
		private string \u25D9\u0084\u008F\u00A1;

		// Token: 0x040057B7 RID: 22455
		private int \u2593\u00A2\u0092\u0083;

		// Token: 0x040057B8 RID: 22456
		private static readonly string[][] ᜁ;

		// Token: 0x040057B9 RID: 22457
		private CBlkQuantDataSrcDec ᜂ;
	}
}
