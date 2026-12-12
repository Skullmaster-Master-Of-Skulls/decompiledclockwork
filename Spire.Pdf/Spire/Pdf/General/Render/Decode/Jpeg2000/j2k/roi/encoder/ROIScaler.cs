using System;
using System.Collections;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.encoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image.input;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.quantization.quantizer;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.roi.encoder
{
	// Token: 0x02000198 RID: 408
	public class ROIScaler : ImgDataAdapter, CBlkQuantDataSrcEnc
	{
		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000B83 RID: 2947 RVA: 0x000C5A84 File Offset: 0x000C4A84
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
				return this.ᜇ.CbULX;
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000B84 RID: 2948 RVA: 0x000C5ACC File Offset: 0x000C4ACC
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
				return this.ᜇ.CbULY;
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000B85 RID: 2949 RVA: 0x000C5B14 File Offset: 0x000C4B14
		public virtual ROIMaskGenerator ROIMaskGenerator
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
				return this.ᜅ;
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000B86 RID: 2950 RVA: 0x000C5B58 File Offset: 0x000C4B58
		public virtual bool BlockAligned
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
				return this.ᜃ;
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000B87 RID: 2951 RVA: 0x000C5B9C File Offset: 0x000C4B9C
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
				return ROIScaler.ᜀ;
			}
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x000C5BDC File Offset: 0x000C4BDC
		public ROIScaler(Quantizer src, ROIMaskGenerator mg, bool roi, int sLev, bool uba, EncoderSpecs encSpec)
			: base(src)
		{
			this.ᜇ = src;
			this.ᜂ = roi;
			this.ᜄ = sLev;
			if (roi)
			{
				this.ᜅ = mg;
				this.ᜆ = new DataBlkInt();
				this.ᜀ(encSpec);
				this.ᜃ = uba;
			}
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x000C5C30 File Offset: 0x000C4C30
		public virtual bool isReversible(int t, int c)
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
			return this.ᜇ.isReversible(t, c);
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x000C5C78 File Offset: 0x000C4C78
		public virtual SubbandAn getAnSubbandTree(int t, int c)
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
			return this.ᜇ.getAnSubbandTree(t, c);
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x000C5CC0 File Offset: 0x000C4CC0
		public static ROIScaler createInstance(Quantizer src, ParameterList pl, EncoderSpecs encSpec)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				ROIMaskGenerator roimaskGenerator;
				int intParameter;
				bool booleanParameter;
				for (;;)
				{
					ArrayList arrayList = ArrayList.Synchronized(new ArrayList(10));
					roimaskGenerator = null;
					pl.checkList('R', ParameterList.toNameArray(ROIScaler.ᜀ));
					string parameter = pl.getParameter(PdfNamedAction.b("\uda87\uf889\ue38b\ue78d", num));
					int num2 = 5;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							ROI[] array;
							int num3 = array.Length - 1;
							num2 = 1;
							continue;
						}
						case 1:
							goto IL_01C9;
						case 2:
							goto IL_00B2;
						case 3:
						{
							int num3;
							if (num3 < 0)
							{
								num2 = 11;
								continue;
							}
							num2 = 9;
							continue;
						}
						case 4:
						{
							bool flag;
							if (flag)
							{
								num2 = 0;
								continue;
							}
							goto IL_00B2;
						}
						case 5:
						{
							if (parameter == null)
							{
								num2 = 12;
								continue;
							}
							intParameter = pl.getIntParameter(PdfNamedAction.b("\uda87黎\uf88b\uef8d\ue28f\ue691쮓歹ﶗ\uec99鍊\uf29d", num));
							booleanParameter = pl.getBooleanParameter(PdfNamedAction.b("\uda87\ueb89\ue08b\ue78d\uf78fﲑ", num));
							bool flag = !pl.getBooleanParameter(PdfNamedAction.b("\uda87\ue489\ue38b톍\ue28f\uf791\uf793\ue295", num));
							ROIScaler.parseROIs(parameter, src.NumComps, arrayList);
							ROI[] array = new ROI[arrayList.Count];
							arrayList.CopyTo(array);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00DC;
							default:
								if (false)
								{
								}
								num2 = 4;
								continue;
							}
							break;
						}
						case 6:
						{
							bool flag;
							if (flag)
							{
								num2 = 7;
								continue;
							}
							ROI[] array;
							roimaskGenerator = new ArbROIMaskGenerator(array, src.NumComps, src);
							num2 = 14;
							continue;
						}
						case 7:
						{
							ROI[] array;
							roimaskGenerator = new RectROIMaskGenerator(array, src.NumComps);
							num2 = 13;
							continue;
						}
						case 8:
						{
							bool flag = false;
							num2 = 2;
							continue;
						}
						case 9:
						{
							ROI[] array;
							int num3;
							if (!array[num3].rect)
							{
								num2 = 8;
								continue;
							}
							num3--;
							goto IL_00DC;
						}
						case 10:
							goto IL_01C9;
						case 11:
							goto IL_00B2;
						case 12:
							goto IL_00AD;
						case 13:
							goto IL_01B8;
						case 14:
							goto IL_020E;
						}
						break;
						IL_00B2:
						num2 = 6;
						continue;
						IL_00DC:
						num2 = 10;
						continue;
						IL_01C9:
						if (true)
						{
						}
						num2 = 3;
					}
				}
				IL_00AD:
				return new ROIScaler(src, null, false, -1, false, encSpec);
				IL_01B8:
				IL_020E:
				return new ROIScaler(src, roimaskGenerator, true, intParameter, booleanParameter, encSpec);
			}
			}
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x000C5F40 File Offset: 0x000C4F40
		protected internal static ArrayList parseROIs(string roiopt, int nc, ArrayList roiVector)
		{
			int num = 10;
			switch (0)
			{
			default:
				for (;;)
				{
					int num2 = 0;
					bool[] array = null;
					spr\u238D.ᜁ ᜁ = new spr\u238D.ᜁ(roiopt);
					int num3 = 48;
					for (;;)
					{
						int num4;
						int num6;
						ROI roi;
						ImgReaderPGM imgReaderPGM;
						int num10;
						int num11;
						switch (num3)
						{
						case 0:
							num3 = 36;
							continue;
						case 1:
							goto IL_06F4;
						case 2:
							num4 = 0;
							num3 = 29;
							continue;
						case 3:
							goto IL_06F4;
						case 4:
							goto IL_06F4;
						case 5:
						{
							if (array != null)
							{
								if (true)
								{
								}
								num3 = 2;
								continue;
							}
							int num5 = 0;
							num3 = 16;
							continue;
						}
						case 6:
							if (num6 >= nc)
							{
								num3 = 18;
								continue;
							}
							num3 = 26;
							continue;
						case 7:
						{
							int num7;
							int num8;
							int num9;
							roi = new ROI(num6, num7, num8, num9);
							roiVector.Add(roi);
							num3 = 20;
							continue;
						}
						case 8:
							goto IL_06CC;
						case 9:
							return roiVector;
						case 10:
						{
							string text;
							array = ModuleSpec.parseIdx(text, nc);
							num3 = 4;
							continue;
						}
						case 11:
						{
							char c;
							if (c == 'c')
							{
								num3 = 10;
								continue;
							}
							goto IL_021B;
						}
						case 12:
							goto IL_01CE;
						case 13:
							goto IL_06F4;
						case 14:
						{
							char c;
							switch (c)
							{
							case 'A':
								num2++;
								imgReaderPGM = null;
								num3 = 41;
								continue;
							case 'B':
								goto IL_021B;
							case 'C':
								num2++;
								num3 = 17;
								continue;
							default:
								num3 = 33;
								continue;
							}
							break;
						}
						case 15:
							if (num10 >= nc)
							{
								num3 = 37;
								continue;
							}
							goto IL_01A5;
						case 16:
							goto IL_043B;
						case 17:
							try
							{
								string text = ᜁ.ᜄ();
								int num7 = int.Parse(text);
								text = ᜁ.ᜄ();
								int num8 = int.Parse(text);
								text = ᜁ.ᜄ();
								int num9 = int.Parse(text);
								goto IL_0523;
							}
							catch (FormatException)
							{
								string text;
								throw new ArgumentException(PdfNamedAction.b("쪇\ueb89\ue88b꺍\ue08f\uf391\ue693\uf795\uf597ﾙ\ue89bﮝ튟芡슣즥\udaa7誩讫莭\ue2af삱\udbb3\udfb5颷惡鮻麽꾿닁냃꿅Ꟈ\ua4c9\ueccb\uf4cd\uf0cf", num) + text);
							}
							catch (ArgumentOutOfRangeException)
							{
								throw new ArgumentException(PdfNamedAction.b("\udf87\uf889\ue38b\ue08d\uf78f늑望\ue395\uf597\uf899鍊\uec9d肟춡슣蚥\ud8a7쮩\udeab쾭\uddafힱ삳펵쪷즹鲻\ud8bd꾿냁\ue4c3\ue1c5\ue5c7飉뻋ꇍ맏\uf2d1韓\uf1d5\uf8d7뗙곛ꫝ觟跡諣죥", num));
							}
							goto IL_0363;
							IL_0523:
							num3 = 30;
							continue;
						case 18:
							num3 = 24;
							continue;
						case 19:
						{
							char c;
							if (c != 'R')
							{
								num3 = 56;
								continue;
							}
							num2++;
							num3 = 42;
							continue;
						}
						case 20:
							goto IL_0460;
						case 21:
							goto IL_01F3;
						case 22:
							roi = new ROI(num11, imgReaderPGM);
							roiVector.Add(roi);
							num3 = 23;
							continue;
						case 23:
							goto IL_062A;
						case 24:
							goto IL_06F4;
						case 25:
							goto IL_0547;
						case 26:
							if (array[num6])
							{
								num3 = 7;
								continue;
							}
							goto IL_0460;
						case 27:
							if (num11 >= nc)
							{
								num3 = 8;
								continue;
							}
							num3 = 50;
							continue;
						case 28:
							num6 = 0;
							num3 = 12;
							continue;
						case 29:
							goto IL_0416;
						case 30:
						{
							if (array != null)
							{
								num3 = 28;
								continue;
							}
							int num12 = 0;
							num3 = 47;
							continue;
						}
						case 31:
							if (array[num4])
							{
								num3 = 55;
								continue;
							}
							goto IL_01F3;
						case 32:
						{
							int num5;
							if (num5 >= nc)
							{
								num3 = 0;
								continue;
							}
							int num13;
							int num14;
							int num15;
							int num16;
							roi = new ROI(num5, num13, num14, num15, num16);
							roiVector.Add(roi);
							num5++;
							num3 = 45;
							continue;
						}
						case 33:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_06CC;
							}
							if (false)
							{
							}
							num3 = 19;
							continue;
						case 34:
							num3 = 3;
							continue;
						case 35:
							goto IL_0363;
						case 36:
							goto IL_06F4;
						case 37:
							num3 = 1;
							continue;
						case 38:
							goto IL_06F4;
						case 39:
							goto IL_0416;
						case 40:
							goto IL_0547;
						case 41:
							try
							{
								string text2 = ᜁ.ᜄ();
								goto IL_06D1;
							}
							catch (ArgumentOutOfRangeException)
							{
								throw new ArgumentException(PdfNamedAction.b("\udf87\uf889\ue38b\ue08d\uf78f늑望\ue395\uf597\uf899鍊\uec9d肟춡슣蚥\ud8a7쮩\udeab쾭\uddafힱ삳펵쪷즹鲻\ud8bd꾿냁\ue4c3\ue1c5\ue5c7飉뻋ꇍ맏\uf2d1闓\uf1d5\uf8d7뗙곛ꫝ觟跡諣죥", num));
							}
							goto IL_01A5;
							try
							{
								IL_06D1:
								string text2;
								imgReaderPGM = new ImgReaderPGM(text2);
								goto IL_04FF;
							}
							catch (IOException)
							{
								throw new ApplicationException(PdfNamedAction.b("쮇\ueb89\ue28b\ue08dﾏ\ue691뒓\ue495ﶗﮙ\uf89b뺝\uf09f\ue5a1\ue9a3蚥캧쎩삫쮭邯얱\uddb3습킷骹\ueebb\uf1bd覿", num));
							}
							goto IL_06F4;
							IL_04FF:
							num3 = 43;
							continue;
						case 42:
							try
							{
								string text = ᜁ.ᜄ();
								int num13 = int.Parse(text);
								text = ᜁ.ᜄ();
								int num14 = int.Parse(text);
								text = ᜁ.ᜄ();
								int num15 = int.Parse(text);
								text = ᜁ.ᜄ();
								int num16 = int.Parse(text);
								goto IL_0298;
							}
							catch (FormatException)
							{
								string text;
								throw new ArgumentException(PdfNamedAction.b("쪇\ueb89\ue88b꺍\ue08f\uf391\ue693\uf795\uf597ﾙ\ue89bﮝ튟芡슣즥\udaa7誩讫莭\ue2af삱\udbb3\udfb5颷\ue8b9鮻麽꾿닁냃꿅Ꟈ\ua4c9\ueccb\uf4cd\uf0cf", num) + text);
							}
							catch (ArgumentOutOfRangeException)
							{
								throw new ArgumentException(PdfNamedAction.b("\udf87\uf889\ue38b\ue08d\uf78f늑望\ue395\uf597\uf899鍊\uec9d肟춡슣蚥\ud8a7쮩\udeab쾭\uddafힱ삳펵쪷즹鲻\ud8bd꾿냁\ue4c3\ue6c5ꃇ\uedc9\ue1cb鳍ꋏ뷑뷓\uf6d5諗\ufdd9ﳛ뇝郟雡跣觥蛧쓩", num));
							}
							goto IL_05E5;
							IL_0298:
							num3 = 5;
							continue;
						case 43:
							if (array != null)
							{
								num3 = 51;
								continue;
							}
							num10 = 0;
							num3 = 40;
							continue;
						case 44:
							num3 = 13;
							continue;
						case 45:
							goto IL_043B;
						case 46:
							goto IL_01CE;
						case 47:
							goto IL_0363;
						case 48:
							goto IL_06F4;
						case 49:
						{
							if (!ᜁ.ᜃ())
							{
								num3 = 9;
								continue;
							}
							string text = ᜁ.ᜄ();
							char c = text[0];
							num3 = 14;
							continue;
						}
						case 50:
							if (array[num11])
							{
								num3 = 22;
								continue;
							}
							goto IL_062A;
						case 51:
							num11 = 0;
							num3 = 52;
							continue;
						case 52:
							goto IL_06AC;
						case 53:
							goto IL_06AC;
						case 54:
							if (num4 >= nc)
							{
								num3 = 34;
								continue;
							}
							num3 = 31;
							continue;
						case 55:
						{
							int num13;
							int num14;
							int num15;
							int num16;
							roi = new ROI(num4, num13, num14, num15, num16);
							roiVector.Add(roi);
							num3 = 21;
							continue;
						}
						case 56:
							goto IL_05E5;
						case 57:
						{
							int num12;
							if (num12 >= nc)
							{
								num3 = 44;
								continue;
							}
							int num7;
							int num8;
							int num9;
							roi = new ROI(num12, num7, num8, num9);
							roiVector.Add(roi);
							num12++;
							num3 = 35;
							continue;
						}
						}
						break;
						IL_01A5:
						roi = new ROI(num10, imgReaderPGM);
						roiVector.Add(roi);
						num10++;
						num3 = 25;
						continue;
						IL_01CE:
						num3 = 6;
						continue;
						IL_01F3:
						num4++;
						num3 = 39;
						continue;
						IL_0363:
						num3 = 57;
						continue;
						IL_0416:
						num3 = 54;
						continue;
						IL_043B:
						num3 = 32;
						continue;
						IL_0460:
						num6++;
						num3 = 46;
						continue;
						IL_0547:
						num3 = 15;
						continue;
						IL_05E5:
						num3 = 11;
						continue;
						IL_062A:
						num11++;
						num3 = 53;
						continue;
						IL_06AC:
						num3 = 27;
						continue;
						IL_06CC:
						num3 = 38;
						continue;
						IL_06F4:
						num3 = 49;
					}
				}
				IL_021B:
				throw new ApplicationException(PdfNamedAction.b("쪇\ueb89\ue88b꺍\ue08f\uf391\ue693\uf795\uf597ﾙ\ue89bﮝ튟톡蒣삥잧\ud8a9貫ﲭﾯﮱ钳\ud8b5쪷骹", num) + roiVector.Count);
			}
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x000C671C File Offset: 0x000C571C
		public virtual CBlkWTData getNextCodeBlock(int c, CBlkWTData cblk)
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
			return this.getNextInternCodeBlock(c, cblk);
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x000C6760 File Offset: 0x000C5760
		public virtual CBlkWTData getNextInternCodeBlock(int c, CBlkWTData cblk)
		{
			switch (0)
			{
			default:
			{
				int num2;
				int num3;
				int w;
				int h;
				for (;;)
				{
					DataBlkInt dataBlkInt = this.ᜆ;
					int num = int.MaxValue;
					num2 = 0;
					num3 = 0;
					cblk = this.ᜇ.getNextCodeBlock(c, cblk);
					int num4 = 19;
					for (;;)
					{
						int[] array;
						int num6;
						int num8;
						int num9;
						int ulx;
						int uly;
						bool roimask;
						switch (num4)
						{
						case 0:
						{
							int num5;
							num5++;
							num4 = 3;
							continue;
						}
						case 1:
							goto IL_0569;
						case 2:
							if (array[num6] != 0)
							{
								num4 = 0;
								continue;
							}
							goto IL_015D;
						case 3:
							goto IL_015D;
						case 4:
						{
							int num7;
							if (num7 <= 0)
							{
								num4 = 21;
								continue;
							}
							num8 = w - 1;
							num4 = 38;
							continue;
						}
						case 5:
							goto IL_0204;
						case 6:
							goto IL_024C;
						case 7:
							if (array != null)
							{
								num4 = 34;
								continue;
							}
							goto IL_01BD;
						case 8:
							goto IL_04A2;
						case 9:
							goto IL_0204;
						case 10:
							goto IL_02F9;
						case 11:
						{
							int num10;
							num9 -= num10;
							int num7;
							num7--;
							num4 = 29;
							continue;
						}
						case 12:
							num4 = 39;
							continue;
						case 13:
							if (num9 < 0)
							{
								num4 = 25;
								continue;
							}
							array[num9] = 0;
							num9--;
							num4 = 17;
							continue;
						case 14:
						{
							if (array[num6] != 0)
							{
								num4 = 22;
								continue;
							}
							int[] array2;
							int num11;
							array2[num9] = (int.MinValue & num11) | ((num11 & int.MaxValue) >> num2);
							num4 = 43;
							continue;
						}
						case 15:
							cblk.wmseScaling *= (float)(1 << (num2 << 1));
							cblk.nROIcoeff = w * h;
							num4 = 35;
							continue;
						case 16:
						{
							int num7;
							if (num7 <= 0)
							{
								num4 = 42;
								continue;
							}
							num8 = w;
							num4 = 5;
							continue;
						}
						case 17:
							goto IL_0368;
						case 18:
						{
							int num10 = cblk.scanw - w;
							num6 = h * w - 1;
							num9 = cblk.offset + cblk.scanw * (h - 1) + w - 1;
							int num5 = 0;
							int num7 = h;
							num4 = 8;
							continue;
						}
						case 19:
							if (this.ᜂ)
							{
								num4 = 37;
								continue;
							}
							return cblk;
						case 20:
							goto IL_0363;
						case 21:
							num4 = 40;
							continue;
						case 22:
						{
							int[] array2;
							int num11;
							array2[num9] = (int.MinValue & num11) | (num11 & num);
							num3++;
							num4 = 31;
							continue;
						}
						case 23:
						{
							if (cblk == null)
							{
								num4 = 20;
								continue;
							}
							int[] array2 = (int[])cblk.Data;
							SubbandAn sb = cblk.sb;
							ulx = cblk.ulx;
							uly = cblk.uly;
							w = cblk.w;
							h = cblk.h;
							bool flag = sb.resLvl <= this.ᜄ;
							array = dataBlkInt.DataInt;
							num4 = 7;
							continue;
						}
						case 24:
							if (this.ᜃ)
							{
								num4 = 18;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_011D;
							default:
							{
								if (false)
								{
								}
								num = (1 << cblk.magbits) - 1 << 31 - cblk.magbits;
								int num10 = cblk.scanw - w;
								num6 = h * w - 1;
								num9 = cblk.offset + cblk.scanw * (h - 1) + w - 1;
								int num7 = h;
								num4 = 10;
								continue;
							}
							}
							break;
						case 25:
							goto IL_024C;
						case 26:
						{
							if (num8 <= 0)
							{
								num4 = 28;
								continue;
							}
							int[] array2;
							int num11 = array2[num9];
							num4 = 14;
							continue;
						}
						case 27:
							goto IL_04F1;
						case 28:
						{
							int num10;
							num9 -= num10;
							int num7;
							num7--;
							num4 = 32;
							continue;
						}
						case 29:
							goto IL_04A2;
						case 30:
							if (num8 < 0)
							{
								num4 = 11;
								continue;
							}
							num4 = 2;
							continue;
						case 31:
							goto IL_03AB;
						case 32:
							goto IL_02F9;
						case 33:
							goto IL_0368;
						case 34:
							num4 = 41;
							continue;
						case 35:
							goto IL_0158;
						case 36:
						{
							bool flag;
							if (flag)
							{
								num4 = 27;
								continue;
							}
							num4 = 24;
							continue;
						}
						case 37:
							goto IL_011D;
						case 38:
							goto IL_0228;
						case 39:
						{
							bool flag;
							if (!flag)
							{
								num4 = 1;
								continue;
							}
							goto IL_04C6;
						}
						case 40:
						{
							int num5;
							if (num5 != 0)
							{
								num4 = 15;
								continue;
							}
							return cblk;
						}
						case 41:
							if (w * h > array.Length)
							{
								num4 = 45;
								continue;
							}
							num9 = w * h - 1;
							num4 = 33;
							continue;
						case 42:
							goto IL_0318;
						case 43:
							goto IL_03AB;
						case 44:
							if (!roimask)
							{
								num4 = 12;
								continue;
							}
							goto IL_04C6;
						case 45:
							goto IL_01BD;
						case 46:
							goto IL_0228;
						}
						break;
						IL_011D:
						if (true)
						{
						}
						num4 = 23;
						continue;
						IL_015D:
						num8--;
						num9--;
						num6--;
						num4 = 46;
						continue;
						IL_01BD:
						array = new int[w * h];
						dataBlkInt.DataInt = array;
						num4 = 6;
						continue;
						IL_0204:
						num4 = 26;
						continue;
						IL_0228:
						num4 = 30;
						continue;
						IL_024C:
						dataBlkInt.ulx = ulx;
						dataBlkInt.uly = uly;
						dataBlkInt.w = w;
						dataBlkInt.h = h;
						SubbandAn anSubbandTree = this.ᜇ.getAnSubbandTree(this.tIdx, c);
						num2 = this.ᜁ[this.tIdx][c];
						roimask = this.ᜅ.getROIMask(dataBlkInt, anSubbandTree, num2, c);
						num4 = 44;
						continue;
						IL_02F9:
						num4 = 16;
						continue;
						IL_0368:
						num4 = 13;
						continue;
						IL_03AB:
						num8--;
						num9--;
						num6--;
						num4 = 9;
						continue;
						IL_04A2:
						num4 = 4;
						continue;
						IL_04C6:
						cblk.nROIbp = cblk.magbits;
						num4 = 36;
					}
				}
				IL_0158:
				return cblk;
				IL_0318:
				cblk.magbits += num2;
				cblk.nROIcoeff = num3;
				return cblk;
				IL_0363:
				return cblk;
				IL_04F1:
				cblk.wmseScaling *= (float)(1 << (num2 << 1));
				cblk.nROIcoeff = w * h;
				return cblk;
				IL_0569:
				cblk.nROIbp = 0;
				return cblk;
			}
			}
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x000C6E10 File Offset: 0x000C5E10
		public virtual bool useRoi()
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
			return this.ᜂ;
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x000C6E54 File Offset: 0x000C5E54
		public override void setTile(int x, int y)
		{
			for (;;)
			{
				base.setTile(x, y);
				if (true)
				{
				}
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						if (this.ᜂ)
						{
							goto IL_003E;
						}
						return;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003E;
						default:
							if (false)
							{
							}
							this.ᜅ.tileChanged();
							num = 0;
							continue;
						}
						break;
					}
					break;
					IL_003E:
					num = 2;
				}
			}
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x000C6EDC File Offset: 0x000C5EDC
		public override void nextTile()
		{
			for (;;)
			{
				base.nextTile();
				if (true)
				{
				}
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003C;
						default:
							if (false)
							{
							}
							this.ᜅ.tileChanged();
							num = 0;
							continue;
						}
						break;
					case 2:
						if (this.ᜂ)
						{
							goto IL_003C;
						}
						return;
					}
					break;
					IL_003C:
					num = 1;
				}
			}
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x000C6F60 File Offset: 0x000C5F60
		private void ᜀ(EncoderSpecs A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					MaxShiftSpec rois = A_0.rois;
					int numTiles = this.ᜇ.getNumTiles();
					int numComps = this.ᜇ.NumComps;
					this.ᜁ = new int[numTiles][];
					int num = 0;
					int num2 = 9;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
							goto IL_00A5;
						case 1:
							this.ᜇ.nextTile();
							num2 = 7;
							continue;
						case 2:
							this.ᜇ.setTile(0, 0);
							num3 = 0;
							num2 = 5;
							continue;
						case 3:
							goto IL_0185;
						case 4:
							goto IL_0168;
						case 5:
							goto IL_0168;
						case 6:
						{
							if (num3 >= numTiles)
							{
								goto IL_0179;
							}
							int num4 = numComps - 1;
							num2 = 0;
							continue;
						}
						case 7:
							goto IL_00E9;
						case 8:
							goto IL_00C7;
						case 9:
							goto IL_00C7;
						case 10:
							if (num3 < numTiles - 1)
							{
								num2 = 1;
								continue;
							}
							goto IL_00E9;
						case 11:
							goto IL_00A5;
						case 12:
							if (num >= numTiles)
							{
								num2 = 2;
								continue;
							}
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0179;
							default:
								if (false)
								{
								}
								this.ᜁ[num] = new int[numComps];
								num++;
								num2 = 8;
								continue;
							}
							break;
						case 13:
							num2 = 10;
							continue;
						case 14:
						{
							int num4;
							if (num4 < 0)
							{
								num2 = 13;
								continue;
							}
							int maxMagBits = this.ᜇ.getMaxMagBits(num4);
							this.ᜁ[num3][num4] = maxMagBits;
							rois.setTileCompVal(num3, num4, maxMagBits);
							num4--;
							num2 = 11;
							continue;
						}
						}
						break;
						IL_00A5:
						num2 = 14;
						continue;
						IL_00C7:
						num2 = 12;
						continue;
						IL_00E9:
						num3++;
						num2 = 4;
						continue;
						IL_0168:
						num2 = 6;
						continue;
						IL_0179:
						num2 = 3;
					}
				}
				IL_0185:
				this.ᜇ.setTile(0, 0);
				return;
			}
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x000C7184 File Offset: 0x000C6184
		// Note: this type is marked as 'beforefieldinit'.
		static ROIScaler()
		{
			int num = 8;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			string[][] array = new string[4][];
			string[][] array2 = array;
			int num2 = 0;
			string[] array3 = new string[4];
			array3[0] = PdfNamedAction.b("풅慎\ue589\ue58b", num);
			array3[1] = PdfNamedAction.b("\udd85뒇\ue989\ue38b\ue38d\ue08f\ufd91望\uf395\uf697\uee99벛\uf79d쒟\udaa1骣ﮥ袧\uf8a9貫銭\udcafힱ튳습蚷骹肻쪽꾿닁遲\ue6c5\uf4c7뷉ꗋ\uaacd\ua4cf뫑\uead3\uf6d5\ue4d7닙맛럝蟟諡郣\ud8e5죧藩黫컭\uabef컱音駵闷諹鏻都旿氁瀃★愇渉琋」䴏㈑圓㘕␗礙礛瀝吟倡䄣إ䬧䔩䀫嬭崯就ਲ਼ᘵз夹夻倽㐿ぁ⅃晅㩇╉㭋灍灏湑♓㝕㱗㍙⥛ⵝ幟䉡\u0b63ᑥ䡧ㅩ偫൭Ὧάѳ\u1975ᙷόቻ\u0a7dꁿ\ueb81\ue083ﺅ뚇힉겋쾍낏꺑\uf293ﾕ\uf497ﾙ\uf29bﾝ춟잡骣", num);
			array3[2] = PdfNamedAction.b("햅\uf887\uef89\uef8b\ue78d\uf68fﮑ\uf193\ue595뢗좙펛힝펟芡힣캥즧\udaa9즫躭톯\udcb1킳隵풷햹\udfbb\udfbd뒿ꯁꯃ\ua8c5\ue6c7\ueac9飋ꛍ뗏\uf2d1ꟓ뻕맗\uaad9맛ﻝ菟菡諣웥諧迩쳫语駯蛱鳳鏵諷\udaf9軻鯽揿瘁攃栅漇缉怋漍戏㈑㌓䐕㼗㘙㰛焝刟ȡ䜣伥娧䤩夫䈭儯䀱ᐳᄵ笷ᴹ᰻儽㈿扁╃㑅⩇⍉㡋㱍ㅏ⁑ⵓ癕罗᭙筛灝䁟❡գեg䩩ɫ୭ݯ剱\u1b73ᕵ᭷\u0f79\u0e7b౽\ue57f\uec81\ue783\ue385ꢇ\ue589\uea8b꺍\uf18fﲑ뒓놕쪗붙낛뺝솟芡莣\ue5a5辧誩쎫\udcad邯펱\udab3隵龷\ufbb9鮻麽\ua9bf뇁\ue4c3Ʂ\ue8c7\ua4c9꧋맍\uf0cf胑鯓鿕\uf6d7龎髛뇝鋟싡蟣迥髧觩駫苭釯胱퓳韵雷黹\udcfb賽旿愁瀃朅昇洉礋戍焏怑㐓䐕圗匙漛㈝\u001f䌡䠣䨥\u0827尩䴫䈭䔯圱䜳ᘵ夷䠹夻ḽ✿⭁㉃⍅♇橉ⵋ㵍灏♑㱓㍕ㅗ⡙籛⹝य़\u1a61ţ\u0a65䡧ᱩ൫ɭկ\u1771ݳ噵\u0a77όၻώ\uf47f\ueb81\uf283\ue385ꢇﺉ\ue38b꺍\ue48f晴\uf193뚕ﮗﮙ\uf29b\ue89d솟톡蒣즥\udaa7쎩쮫잭\udeaf鲱钳\uf7b5쪷\ud8b9햻쪽늿ꏁ뛃뿅\ue8c7막\ua4cb꿍ꃏ럑ꟓ\uf6d5뗗꿙꿛ꫝ샟胡臣웥臧蓩迫苭藯雱釳鋵\ud8f7鏹鋻\udefd懿∁吃䄅䔇⨉樋服簏眑㐓愕瀗缙減笝\u001f䰡䬣䠥\u0827ᨩఫ堭儯帱䄳匵䬷ᨹ弻儽㈿ぁ⅃㕅㡇╉≋⩍灏♑㭓癕\u0a57ᕙᕛ繝\u035fൡţe\u0e67\u0369ཫݭᕯᱱsյ噷婹⡻ᙽ\ue57fꊁ풃솅얇ꪉ\uea8b\ue78dﲏ\uf791뒓ﮕ\ued97\ue999\ue89b뺝좟쎡튣쎥袧\udea9쒫쮭邯솱\uddb3첵\uddb7骹\uddbb춽\ue0bf뛁곃ꏅ\ue8c7ꏉꇋ꿍럏럑䀘\uf6d5賗닙맛ﻝ菟跡解雥蟧蓩觫胭蓯틱鷳鋵胷\udaf9迻軽旿愁洃怅愇漉缋⸍朏稑紓甕瀗㨙缛焝䴟刡䬣䠥䴧䐩堫崭\u102f儱嬳堵䰷嬹唻倽怿㙁ⱃ⍅桇ᡉ\u034bݍ繏牑S㹕㵗穙㽛ㅝൟቡ\u0b63ࡥ൧ѩᡫ乭\u196fᱱ\u1073፵w婹ᕻൽꁿ\uf181\uf483\ue385\ueb87\ue389\uea8b\ue78d\uf58f\uf691뒓\uf795\ueb97몙\uf89bﮝ펟송횣쾥쪧쾩좫躭튯쮱钳욵ힷ펹튻쪽뎿\ue2c1\uf7c3\ue6c5꧇\ua4c9\ua8cb\ueecd\ue4cf\uf2d1뷓룕\uf8d7껙듛믝샟藡臣裥跧飩跫苭탯釱鯳鯵闷鿹鋻諽\u20ff洁樃★簇按怋欍㴏焑笓笕栗甙爛笝丟嘡У伥䰧利ȫอ礯吱ᐳ䈵倷匹伻ḽ⼿㉁ぃ⽅❇⑉汋❍⍏牑⅓╕㵗㹙灛繝ᑟ\u0a61ţ䙥୧թ\u086b୭\u036fٱٳ፵\u1977\u1779屻\u177d\uf37fꊁ\ue883\ue785\uf187\uef89ﺋ꺍\ue08f\ue091ﮓ\uf195\uea97ﾙ\uef9b\ued9d즟풡솣蚥쪧펩貫쪭햯풱햳쎵풷캹鲻쮽꺿껁ꇃ뗅믇\ueac9ꗋ뫍\uf0cf믑ꟓ\uf6d5럗곙맛곝鋟诡胣若跧蓩쳫賭觯틱胳黵鷷\udaf9\udbfb뿽烿瘁紃瘅洇ⴉⰋ愍怏昑紓礕瘗㐙", num);
			array2[num2] = array3;
			array[1] = new string[]
			{
				PdfNamedAction.b("풅\ue987\ue689\ue58b\ue98dﺏ", num),
				PdfNamedAction.b("\udd85\ue787\ue489\uf08b\ue18d\uf68f\uf491즓", num),
				PdfNamedAction.b("쒅\uf187ꪉﾋﺍ\uf58f\uf191ﶓ\uf095\ue197\uf399\uf29b劣肟횡첣쾥\udba7誩춫\udcad\ud7af잱\ud9b3펵횷캹邻麽뒿\uaac1ꇃ\ue6c5髇藉藋\ueecd뷏돑ꟓ뷕\uf8d7귙뗛닝賟싡蛣菥죧蛩藫菭駯蛱釳鋵\ud8f7軹鏻\udefd揿洁爃挅稇按戋植』紑稓稕愗㨙礛瀝吟䬡嘣䌥\u0827䤩䌫䨭唯ἱ嘳娵圷夹圻䴽渿扁၃⹅ⵇ橉ṋō᥏牑㝓㥕㱗㍙㉛㥝䁟šգࡥ䡧ṩѫ୭ṯ剱ᙳ፵塷\u0a79\u197b౽\ue67f\ued81\uf683\ueb85\ued87\uee89겋轢憐\ue691ﲓ秊\ued97\uee99벛ﾝ캟\udba1蒣장쮧\udea9\ud9ab쾭\udcaf銱잳햵\ud9b7횹햻킽ꞿ\ue2c1ꯃꃅ\ue8c7뻉\ua4cbꯍ\uf0cf뇑믓돕뻗볙뗛뷝觟蟡諣鋥鯧쫩軫鯭蓯틱雳迵\ud8f7鏹鋻跽瓿朁攃戅⠇礉漋漍簏笑稓焕㠗渙琛笝\u001f䘡䴣唥尧䔩師娭夯崱娳ᘵ崷䤹䠻圽ⴿ⍁ぃ⍅㭇摉", num),
				PdfNamedAction.b("\ue985\uee87\uec89", num)
			};
			array[2] = new string[]
			{
				PdfNamedAction.b("풅ﮇﺉ\ued8bﲍ\ue48f춑\uf893\uf395\uee97ﾙ\uf09b", num),
				PdfNamedAction.b("명\ue487\uef89懲\ueb8dﲏ겑", num),
				PdfNamedAction.b("튅\ue087\ue389ﾋ꺍\uf18f\ue091\uf393\ue395\uf597ﾙ\uf29b\uea9d肟쒡쮣풥쮧쾩\udfab躭쒯\udab1톳隵풷햹쮻\udbbd뎿뛁\ue4c3鉶\ua4c7꿉뫋ꯍ볏\uecd1\uf4d3ꓕ뷗꧙돛닝闟雡跣觥蛧쫩胫语蛯韱飳藵\ud8f7軹鏻\udefd拿朁栃椅昇洉Ⰻ稍缏㈑怓縕紗㨙丛儝椟డУ搥儧\u0a29䠫䄭夯就匳ᘵ䰷刹唻䴽氿扁ⵃ㉅桇⍉㽋湍⁏㵑❓╕ㅗ㡙せ㭝䁟ᙡ\u0b63䙥१ᱩ\u036bݭᑯ剱\u1b73ᡵᑷ\u0379屻\u197d\ue57f\uf681\uf083\uef85\ue687\ued89겋\ue78dﺏ\uf491ﮓ\ue495\uf597ﮙ\ue89b\uf79d쾟첡蒣삥잧\ud8a9貫\udaad\ud8afힱ钳\ue4b5\uf7b7\uf3b9鲻\udfbd뒿\ue2c1ꗃ\ua8c5\ue8c7꿉귋볍볏ꯑ\uf4d3ꗕ곗믙믛믝샟跡苣웥鳧飩跫胭華鿱鷳藵请鏹鏻都\u2eff㸁栃挅縇漉怋」』⼑㐓☕㠗眙礛缝丟儡У別䀧伩ఫ䈭弯䔱儳䔵䰷ᨹ主嬽㌿ⵁ⡃㍅㱇⍉⍋⁍灏㹑ㅓ⁕㵗㙙籛㱝՟\u0e61\u0b63ࡥཧᥩ䱫\u1a6dὯ剱sṵᵷ婹\u2e7bㅽ쥿꺁ꒃ랅ꢇ\ue789\ue98b\uef8dﺏ\ue191뒓\ue295\uf097ﾙ벛\uea9d힟춡蒣쪥잧\udda9즫\uddad쒯銱톳습\udbb7钹鲻隽\uedbf\uf3c1\ue4c3ꋅ귇ꯉ꿋뫍맏ꓑ뗓ꋕ뷗꧙ﳛꫝ裟蟡쓣觥飧黩藫臭黯\udbf1", num),
				PdfNamedAction.b("ꮅ릇", num)
			};
			array[3] = new string[]
			{
				PdfNamedAction.b("풅\ue687\ue589펋ﲍ\uf58f\uf191\ue093", num),
				PdfNamedAction.b("\udd85\ue787\ue489\uf08b\ue18d\uf68f\uf491즓", num),
				PdfNamedAction.b("튅\ue087\ue389ﾋ꺍\uf18f\ue091\uf393\ue395\uf597ﾙ\uf29b\uea9d肟쾡얣춥춧\ud9a9貫\uddad얯삱톳隵첷특\uddbb쪽\ue0bf뛁곃ꏅ\ue8c7飉菋蟍\uf0cf뿑뗓ꗕ돗龎믛믝軟蟡難蟥鳧菩菫胭탯鯱蟳훵雷闹裻\udefd擿洁樃挅⠇缉缋服縏甑㐓戕瀗缙㰛砝䄟儡倣إ稧攩攫อ崯匱䜳崵ᠷ崹夻倽┿ぁ╃㉅ⅇ╉≋湍㙏㵑♓癕⩗㽙㽛⩝şౡ\u0363፥ѧ୩ṫ乭≯㵱㵳յ塷ࡹ\u197b\u197d\ue17f\uf081\ue083\uea85\ued87黎ﾋ꺍ﾏ\uf491뒓\ue195\uf097ﾙ\ue89b\uf69d얟킡蒣튥삧쾩貫\uddad삯ힱힳ\udfb5\udeb7펹\ud9bb\udabd\ue0bf郁诃迅믇\ueac9귋볍뗏\uf2d1ꛓ돕믗껙뷛냝蟟韡裣蟥髧쫩菫鳭탯鳱鯳苵", num),
				PdfNamedAction.b("\ue985\uee87\uec89", num)
			};
			ROIScaler.ᜀ = array;
		}

		// Token: 0x04000BE2 RID: 3042
		public const char OPT_PREFIX = 'R';

		// Token: 0x04000BE3 RID: 3043
		private static readonly string[][] ᜀ;

		// Token: 0x04000BE4 RID: 3044
		private int \u25D8\u0084\u00B0\u0081;

		// Token: 0x04000BE5 RID: 3045
		private int[][] ᜁ;

		// Token: 0x04000BE6 RID: 3046
		private bool ᜂ;

		// Token: 0x04000BE7 RID: 3047
		private bool ᜃ;

		// Token: 0x04000BE8 RID: 3048
		private int ᜄ;

		// Token: 0x04000BE9 RID: 3049
		private ROIMaskGenerator ᜅ;

		// Token: 0x04000BEA RID: 3050
		private DataBlkInt ᜆ;

		// Token: 0x04000BEB RID: 3051
		private Quantizer ᜇ;
	}
}
