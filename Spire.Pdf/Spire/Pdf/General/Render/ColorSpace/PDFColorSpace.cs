using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Function;

namespace Spire.Pdf.General.Render.ColorSpace
{
	// Token: 0x02000E84 RID: 3716
	public class PDFColorSpace
	{
		// Token: 0x06006D80 RID: 28032 RVA: 0x0058F35C File Offset: 0x0058E35C
		protected internal PDFColorSpace()
		{
		}

		// Token: 0x06006D81 RID: 28033 RVA: 0x0058F370 File Offset: 0x0058E370
		protected internal PDFColorSpace(ColorSpaceType cs_0)
		{
			this.ᜃ = cs_0;
		}

		// Token: 0x06006D82 RID: 28034 RVA: 0x0058F38C File Offset: 0x0058E38C
		public static PDFColorSpace GetColorSpace(string name)
		{
			int num = 12;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!(name == PdfNamedAction.b("캉\ue98b\uf88d憐\uf191\uf193톕\uea97ﮙ\ue59b", num)))
					{
						num2 = 7;
						continue;
					}
					goto IL_00FA;
				case 1:
					num2 = 3;
					continue;
				case 3:
					if (!(name == PdfNamedAction.b("캉\ue98b\uf88d憐\uf191\uf193햕햗쎙힛", num)))
					{
						num2 = 10;
						continue;
					}
					goto IL_00C6;
				case 4:
					num2 = 8;
					continue;
				case 5:
					if (!(name == PdfNamedAction.b("\uda89\ued8b揄\ue48f\uf791\ue693\uf895", num)))
					{
						num2 = 4;
						continue;
					}
					goto IL_0100;
				case 6:
					if (!(name == PdfNamedAction.b("캉\ue98b\uf88d憐\uf191\uf193쒕\udf97\ud899", num)))
					{
						num2 = 1;
						continue;
					}
					goto IL_0057;
				case 7:
					num2 = 6;
					continue;
				case 8:
					goto IL_0065;
				case 9:
					num2 = 0;
					continue;
				case 10:
					num2 = 5;
					continue;
				}
				if (name == null)
				{
					goto IL_0164;
				}
				num2 = 9;
			}
			IL_0057:
			return PDFColorSpace.ᜀ;
			IL_0065:
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0057;
			default:
				if (false)
				{
				}
				goto IL_0164;
			}
			IL_00C6:
			return PDFColorSpace.ᜁ;
			IL_00FA:
			return PDFColorSpace.ᜂ;
			IL_0100:
			return null;
			IL_0164:
			throw new ArgumentException(PdfNamedAction.b("\udf89\ue28b\ue58dﺏ\ufd91\ue393\uf895뢗\ud999\uf39b\uf29d쾟킡蒣\uf5a5\ud8a7쮩쾫쮭邯\udcb1햳\udbb5\uddb7肹鲻", num) + name);
		}

		// Token: 0x06006D83 RID: 28035 RVA: 0x0058F518 File Offset: 0x0058E518
		internal static PDFColorSpace ᜀ(spr\u23E2 A_0, spr\u1C3E A_1)
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				string text;
				PDFColorSpace pdfcolorSpace;
				spr\u2077 spr_u;
				for (;;)
				{
					spr\u23E2 spr_u23E = null;
					int num2 = 60;
					for (;;)
					{
						int num3;
						spr\u23E2 spr_u23E2;
						spr\u2077 spr_u2;
						PDFColorSpace pdfcolorSpace2;
						int num4;
						switch (num2)
						{
						case 0:
							goto IL_0327;
						case 1:
							if (text.Equals(PdfNamedAction.b("\udf8e\uf090\ue792\ue194\uf296\ueb98\uf59a", num)))
							{
								num2 = 50;
								continue;
							}
							goto IL_087C;
						case 2:
							if (text.Equals(PdfNamedAction.b("첎\udc90쪒\ude94", num)))
							{
								num2 = 19;
								continue;
							}
							num2 = 29;
							continue;
						case 3:
							num2 = 2;
							continue;
						case 4:
							goto IL_06BB;
						case 5:
							spr_u23E = A_1.ᜈ(PdfNamedAction.b("첎ﺐﾒ杖\ue596쪘\ueb9aﲜﲞ쒠", num));
							num2 = 17;
							continue;
						case 6:
							if (!text.Equals(PdfNamedAction.b("\udc8e\uf490\ue392\uf494\ue596\uf898\uef9a\uf49c\uf09e쾠", num)))
							{
								num2 = 12;
								continue;
							}
							goto IL_01C6;
						case 7:
							if (text.Equals(PdfNamedAction.b("첎\uf090ﾒ튔\ue596\uf898\ue29a", num)))
							{
								num2 = 33;
								continue;
							}
							num2 = 23;
							continue;
						case 8:
							goto IL_0712;
						case 9:
							goto IL_07A8;
						case 10:
							if (!text.Equals(PdfNamedAction.b("쮎\uf490\ue592ﲔ\uf496ﲘ\ud89a킜욞\ueaa0", num)))
							{
								num2 = 3;
								continue;
							}
							goto IL_06F2;
						case 11:
							goto IL_07E5;
						case 12:
							num2 = 14;
							continue;
						case 13:
							num2 = 24;
							continue;
						case 14:
							if (text.Equals(PdfNamedAction.b("쮎\uf490\ue592ﲔ\uf496ﲘ햚", num)))
							{
								num2 = 25;
								continue;
							}
							num2 = 35;
							continue;
						case 15:
							num2 = 53;
							continue;
						case 16:
							switch (num3)
							{
							case 1:
								goto IL_06DE;
							case 2:
								return pdfcolorSpace;
							case 3:
								goto IL_0656;
							case 4:
								goto IL_0529;
							default:
								num2 = 26;
								continue;
							}
							break;
						case 17:
							goto IL_05EF;
						case 18:
							goto IL_0863;
						case 19:
							goto IL_0490;
						case 20:
							if (A_0 is spr\u2017)
							{
								num2 = 42;
								continue;
							}
							goto IL_06BB;
						case 21:
							num2 = 55;
							continue;
						case 22:
							num2 = 8;
							continue;
						case 23:
							if (text.Equals(PdfNamedAction.b("첎\uf090ﾒ잔킖\udb98", num)))
							{
								num2 = 45;
								continue;
							}
							num2 = 39;
							continue;
						case 24:
							if (text.Equals(PdfNamedAction.b("좎", num)))
							{
								num2 = 41;
								continue;
							}
							num2 = 56;
							continue;
						case 25:
							goto IL_01C6;
						case 26:
							num2 = 0;
							continue;
						case 27:
							if (text.Equals(PdfNamedAction.b("욎튐킒힔\uf696\uea98ﺚ列", num)))
							{
								num2 = 21;
								continue;
							}
							num2 = 6;
							continue;
						case 28:
							goto IL_01F9;
						case 29:
							if (text.Equals(PdfNamedAction.b("\udf8e\uf090\ue792\ue194\uf296\ueb98\uf59a", num)))
							{
								num2 = 9;
								continue;
							}
							num2 = 48;
							continue;
						case 30:
							spr_u23E2 = (spr_u.ᜂ(1) as spr\u1736).ᜅ();
							goto IL_057C;
						case 31:
							num2 = 38;
							continue;
						case 32:
							if (spr_u.ᜈ() == 1)
							{
								num2 = 22;
								continue;
							}
							goto IL_0820;
						case 33:
							goto IL_0295;
						case 34:
							if (!text.Equals(PdfNamedAction.b("쮎\uf490\ue592ﲔ\uf496ﲘ\udc9a\uef9cﺞ\ud8a0", num)))
							{
								num2 = 13;
								continue;
							}
							goto IL_08FB;
						case 35:
							if (!text.Equals(PdfNamedAction.b("욎ﾐ\uf792\uf094\uef96ﲘﾚ", num)))
							{
								num2 = 15;
								continue;
							}
							goto IL_032C;
						case 36:
							A_0 = spr\u1AFE.ᜁ(spr_u23E, text);
							num2 = 4;
							continue;
						case 37:
							goto IL_06D9;
						case 38:
							if (text.Equals(PdfNamedAction.b("\udd8e횐톒", num)))
							{
								num2 = 18;
								continue;
							}
							num2 = 10;
							continue;
						case 39:
							if (text.Equals(PdfNamedAction.b("쎎\uf090\uf192", num)))
							{
								num2 = 58;
								continue;
							}
							num2 = 27;
							continue;
						case 40:
							spr_u23E2 = spr_u.ᜂ(1);
							goto IL_057C;
						case 41:
							goto IL_03FE;
						case 42:
							text = (A_0 as spr\u2017).ᜅ();
							num2 = 34;
							continue;
						case 43:
							spr_u2 = A_0 as spr\u2077;
							goto IL_0251;
						case 44:
							spr_u2 = (A_0 as spr\u1736).ᜅ() as spr\u2077;
							goto IL_0251;
						case 45:
							pdfcolorSpace = new CalRGBColor(spr_u.ᜂ(1));
							num2 = 46;
							continue;
						case 46:
							goto IL_0683;
						case 47:
							if (A_0 == null)
							{
								num2 = 37;
								continue;
							}
							pdfcolorSpace = null;
							num2 = 52;
							continue;
						case 48:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0295;
							default:
								if (false)
								{
								}
								if (spr_u23E != null)
								{
									num2 = 36;
									continue;
								}
								goto IL_06BB;
							}
							break;
						case 49:
							goto IL_032C;
						case 50:
							num2 = 32;
							continue;
						case 51:
							goto IL_0395;
						case 52:
							if (!(A_0 is spr\u1736))
							{
								num2 = 61;
								continue;
							}
							num2 = 44;
							continue;
						case 53:
							if (text.Equals(PdfNamedAction.b("욎", num)))
							{
								num2 = 49;
								continue;
							}
							num2 = 1;
							continue;
						case 54:
							num2 = 40;
							continue;
						case 55:
							if (!(spr_u.ᜂ(1) is spr\u1736))
							{
								num2 = 54;
								continue;
							}
							num2 = 30;
							continue;
						case 56:
							if (!text.Equals(PdfNamedAction.b("쮎\uf490\ue592ﲔ\uf496ﲘ즚\uda9c\udd9e", num)))
							{
								num2 = 31;
								continue;
							}
							goto IL_01B2;
						case 57:
							pdfcolorSpace = new IndexedColor(pdfcolorSpace2, num4, (spr_u.ᜂ(3) is spr\u1736) ? ((spr_u.ᜂ(3) as spr\u1736).ᜅ() as sprᩏ) : (spr_u.ᜂ(3) as sprᩏ));
							num2 = 11;
							continue;
						case 58:
							pdfcolorSpace = new LabColor(spr_u.ᜂ(1));
							num2 = 51;
							continue;
						case 59:
							goto IL_0314;
						case 60:
							if (A_1 != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_05EF;
						case 61:
							num2 = 43;
							continue;
						}
						break;
						IL_01C6:
						PDFColorSpace pdfcolorSpace3 = PDFColorSpace.ᜀ(spr_u.ᜂ(2), A_1);
						PDFFunction pdffunction = PDFFunction.ᜀ(spr_u.ᜂ(3));
						pdfcolorSpace = new AlternateColorSpace(pdfcolorSpace3, pdffunction);
						num2 = 28;
						continue;
						IL_0251:
						spr_u = spr_u2;
						text = (spr_u.ᜂ(0) as spr\u2017).ᜅ();
						num2 = 7;
						continue;
						IL_0295:
						pdfcolorSpace = new CalGrayColor(spr_u.ᜂ(1));
						num2 = 59;
						continue;
						IL_032C:
						if (true)
						{
						}
						pdfcolorSpace2 = PDFColorSpace.ᜀ(spr_u.ᜂ(1), A_1);
						num4 = (spr_u.ᜂ(2) as spr\u22BC).ᜀ();
						num2 = 57;
						continue;
						IL_057C:
						spr\u23E2 spr_u23E3 = spr_u23E2;
						int num5 = ((spr_u23E3 as spr\u1C3E).ᜈ(PdfNamedAction.b("솎", num)) as spr\u22BC).ᜀ();
						num3 = num5;
						num2 = 16;
						continue;
						IL_05EF:
						num2 = 20;
						continue;
						IL_06BB:
						num2 = 47;
					}
				}
				IL_01B2:
				return PDFColorSpace.GetColorSpace(PdfNamedAction.b("쮎\uf490\ue592ﲔ\uf496ﲘ즚\uda9c\udd9e", num));
				IL_01F9:
				IL_0314:
				IL_0327:
				IL_0395:
				return pdfcolorSpace;
				IL_03FE:
				goto IL_08FB;
				IL_0490:
				goto IL_06F2;
				IL_0529:
				return PDFColorSpace.GetColorSpace(PdfNamedAction.b("쮎\uf490\ue592ﲔ\uf496ﲘ\ud89a킜욞\ueaa0", num));
				IL_0656:
				return PDFColorSpace.GetColorSpace(PdfNamedAction.b("쮎\uf490\ue592ﲔ\uf496ﲘ즚\uda9c\udd9e", num));
				IL_0683:
				return pdfcolorSpace;
				IL_06D9:
				return null;
				IL_06DE:
				return PDFColorSpace.GetColorSpace(PdfNamedAction.b("쮎\uf490\ue592ﲔ\uf496ﲘ\udc9a\uef9cﺞ\ud8a0", num));
				IL_06F2:
				return PDFColorSpace.GetColorSpace(PdfNamedAction.b("쮎\uf490\ue592ﲔ\uf496ﲘ\ud89a킜욞\ueaa0", num));
				IL_0712:
				return PDFColorSpace.GetColorSpace(PdfNamedAction.b("\udf8e\uf090\ue792\ue194\uf296\ueb98\uf59a", num));
				IL_07A8:
				return PDFColorSpace.GetColorSpace(PdfNamedAction.b("\udf8e\uf090\ue792\ue194\uf296\ueb98\uf59a", num));
				IL_07E5:
				return pdfcolorSpace;
				IL_0820:
				return PDFColorSpace.ᜀ(spr_u.ᜂ(1), A_1);
				IL_0863:
				goto IL_01B2;
				IL_087C:
				throw new Exception(string.Concat(new object[]
				{
					PdfNamedAction.b("\uda8eﾐ\uf892ﮔ\uf896\uee98\uf59a붜ﲞ캠쾢쪤햦覨\ud8aa\uddac캮튰횲辴鞶", num),
					text,
					PdfNamedAction.b("꾎\ue690朗\ue194ﾖ릘", num),
					spr_u.ᜂ(1)
				}));
				IL_08FB:
				return PDFColorSpace.GetColorSpace(PdfNamedAction.b("쮎\uf490\ue592ﲔ\uf496ﲘ\udc9a\uef9cﺞ\ud8a0", num));
			}
			}
		}

		// Token: 0x06006D84 RID: 28036 RVA: 0x0058FE38 File Offset: 0x0058EE38
		public virtual float[] ToRGB(float[] colorElement)
		{
			switch (0)
			{
			default:
			{
				float num;
				float num2;
				float num3;
				for (;;)
				{
					num = 0f;
					num2 = 0f;
					num3 = 0f;
					ColorSpaceType colorSpace = this.ColorSpace;
					int num4 = 4;
					for (;;)
					{
						switch (num4)
						{
						case 0:
							goto IL_00E9;
						case 1:
							goto IL_007B;
						case 2:
							goto IL_009F;
						case 3:
							num4 = 5;
							continue;
						case 4:
							switch (colorSpace)
							{
							case ColorSpaceType.Gray:
								num2 = (num = (num3 = colorElement[0]));
								num4 = 1;
								continue;
							case ColorSpaceType.RGB:
								num = colorElement[0];
								num2 = colorElement[1];
								num3 = colorElement[2];
								num4 = 2;
								continue;
							default:
								num4 = 3;
								continue;
							}
							break;
						case 5:
							for (;;)
							{
								num2 = (num = (num3 = 0f));
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									goto IL_00CF;
								}
							}
							IL_00CF:
							if (true)
							{
							}
							if (false)
							{
							}
							num4 = 0;
							continue;
						}
						break;
					}
				}
				IL_007B:
				IL_009F:
				IL_00E9:
				return new float[] { num3, num2, num };
			}
			}
		}

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x06006D85 RID: 28037 RVA: 0x0058FF4C File Offset: 0x0058EF4C
		public virtual int NumComponents
		{
			get
			{
				int num;
				for (;;)
				{
					num = 0;
					ColorSpaceType colorSpace = this.ColorSpace;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_004F;
						case 1:
							for (;;)
							{
								switch (colorSpace)
								{
								case ColorSpaceType.Gray:
									goto IL_0045;
								case ColorSpaceType.RGB:
									num = 3;
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										continue;
									default:
										goto IL_0069;
									}
									break;
								}
								break;
							}
							num2 = 4;
							continue;
							IL_0045:
							num = 1;
							num2 = 0;
							continue;
							IL_0069:
							if (false)
							{
							}
							num2 = 2;
							continue;
						case 2:
							goto IL_0077;
						case 3:
							return num;
						case 4:
							num2 = 3;
							continue;
						}
						break;
					}
				}
				IL_004F:
				return num;
				IL_0077:
				if (true)
				{
				}
				return num;
			}
		}

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06006D86 RID: 28038 RVA: 0x0058FFF4 File Offset: 0x0058EFF4
		public virtual ColorSpaceType ColorSpace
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
				return this.ᜃ;
			}
		}

		// Token: 0x06006D87 RID: 28039 RVA: 0x00590038 File Offset: 0x0058F038
		static PDFColorSpace()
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
			PDFColorSpace.ᜀ = new PDFColorSpace(ColorSpaceType.RGB);
			PDFColorSpace.ᜁ = new CMYKColorSpace();
			PDFColorSpace.ᜂ = new PDFColorSpace(ColorSpaceType.Gray);
		}

		// Token: 0x04005AEA RID: 23274
		public const string COLORSPACE_GRAY = "DeviceGray";

		// Token: 0x04005AEB RID: 23275
		public const string COLORSPACE_RGB = "DeviceRGB";

		// Token: 0x04005AEC RID: 23276
		private byte \u25D8\u008C\u009F\u008D;

		// Token: 0x04005AED RID: 23277
		private bool \u2460\u008B\u009B\u00A9;

		// Token: 0x04005AEE RID: 23278
		private int[] \u25D9\u009A\u00A4\u00A9;

		// Token: 0x04005AEF RID: 23279
		public const string COLORSPACE_CMYK = "DeviceCMYK";

		// Token: 0x04005AF0 RID: 23280
		public const string COLORSPACE_PATTERN = "Pattern";

		// Token: 0x04005AF1 RID: 23281
		private static PDFColorSpace ᜀ;

		// Token: 0x04005AF2 RID: 23282
		private static PDFColorSpace ᜁ;

		// Token: 0x04005AF3 RID: 23283
		private static PDFColorSpace ᜂ;

		// Token: 0x04005AF4 RID: 23284
		internal ColorSpaceType ᜃ;
	}
}
