using System;
using System.Collections;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream
{
	// Token: 0x02000EC2 RID: 3778
	public class HeaderInfo : FilterTypes, ICloneable
	{
		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x06006E7B RID: 28283 RVA: 0x00597384 File Offset: 0x00596384
		public virtual HeaderInfo.SIZ NewSIZ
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
				return new HeaderInfo.SIZ(this);
			}
		}

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x06006E7C RID: 28284 RVA: 0x005973C8 File Offset: 0x005963C8
		public virtual HeaderInfo.SOT NewSOT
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
				return new HeaderInfo.SOT(this);
			}
		}

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x06006E7D RID: 28285 RVA: 0x0059740C File Offset: 0x0059640C
		public virtual HeaderInfo.COD NewCOD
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
				return new HeaderInfo.COD(this);
			}
		}

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x06006E7E RID: 28286 RVA: 0x00597450 File Offset: 0x00596450
		public virtual HeaderInfo.COC NewCOC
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
				return new HeaderInfo.COC(this);
			}
		}

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x06006E7F RID: 28287 RVA: 0x00597494 File Offset: 0x00596494
		public virtual HeaderInfo.RGN NewRGN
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
				return new HeaderInfo.RGN(this);
			}
		}

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x06006E80 RID: 28288 RVA: 0x005974D8 File Offset: 0x005964D8
		public virtual HeaderInfo.QCD NewQCD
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
				return new HeaderInfo.QCD(this);
			}
		}

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x06006E81 RID: 28289 RVA: 0x0059751C File Offset: 0x0059651C
		public virtual HeaderInfo.QCC NewQCC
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
				return new HeaderInfo.QCC(this);
			}
		}

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x06006E82 RID: 28290 RVA: 0x00597560 File Offset: 0x00596560
		public virtual HeaderInfo.POC NewPOC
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
				return new HeaderInfo.POC(this);
			}
		}

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x06006E83 RID: 28291 RVA: 0x005975A4 File Offset: 0x005965A4
		public virtual HeaderInfo.CRG NewCRG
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
				return new HeaderInfo.CRG(this);
			}
		}

		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x06006E84 RID: 28292 RVA: 0x005975E8 File Offset: 0x005965E8
		public virtual HeaderInfo.COM NewCOM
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
				this.ᜀ++;
				return new HeaderInfo.COM(this);
			}
		}

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x06006E85 RID: 28293 RVA: 0x00597638 File Offset: 0x00596638
		public virtual int NumCOM
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.ᜀ;
			}
		}

		// Token: 0x06006E86 RID: 28294 RVA: 0x0059767C File Offset: 0x0059667C
		public virtual string toStringMainHeader()
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					IL_00C3:
					int csiz = this.sizValue.csiz;
					text = string.Concat(this.sizValue);
					for (;;)
					{
						IL_00DB:
						int num2 = 37;
						for (;;)
						{
							int num3;
							int num4;
							int num5;
							int num6;
							switch (num2)
							{
							case 0:
								goto IL_0327;
							case 1:
								num2 = 11;
								continue;
							case 2:
								goto IL_0576;
							case 3:
								if (num3 >= csiz)
								{
									num2 = 25;
									continue;
								}
								num2 = 17;
								continue;
							case 4:
								text += (HeaderInfo.POC)this.pocValue[PdfNamedAction.b("\u137d\ue17f\ueb81\uea83", num)];
								num2 = 16;
								continue;
							case 5:
								if (num4 >= csiz)
								{
									num2 = 1;
									continue;
								}
								num2 = 30;
								continue;
							case 6:
								text += (HeaderInfo.COD)this.codValue[PdfNamedAction.b("\u137d\ue17f\ueb81\uea83", num)];
								num2 = 2;
								continue;
							case 7:
								if (num5 >= this.ᜀ)
								{
									num2 = 18;
									continue;
								}
								num2 = 23;
								continue;
							case 8:
								goto IL_0417;
							case 9:
								if (this.qccValue[PdfNamedAction.b("\u137d\ue17f\ueb81\uea83\ud985\ueb87", num) + num6] != null)
								{
									num2 = 19;
									continue;
								}
								goto IL_046A;
							case 10:
								goto IL_03C5;
							case 11:
								if (this.qcdValue[PdfNamedAction.b("\u137d\ue17f\ueb81\uea83", num)] != null)
								{
									num2 = 38;
									continue;
								}
								goto IL_0417;
							case 12:
								goto IL_055F;
							case 13:
								goto IL_01BC;
							case 14:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00DB;
								default:
									if (false)
									{
									}
									text += (HeaderInfo.COC)this.cocValue[PdfNamedAction.b("\u137d\ue17f\ueb81\uea83\ud985\ueb87", num) + num4];
									num2 = 10;
									continue;
								}
								break;
							case 15:
								goto IL_047C;
							case 16:
								goto IL_0445;
							case 17:
								if (this.rgnValue[PdfNamedAction.b("\u137d\ue17f\ueb81\uea83\ud985\ueb87", num) + num3] != null)
								{
									num2 = 32;
									continue;
								}
								goto IL_04A0;
							case 18:
								return text;
							case 19:
								text += (HeaderInfo.QCC)this.qccValue[PdfNamedAction.b("\u137d\ue17f\ueb81\uea83\ud985\ueb87", num) + num6];
								num2 = 27;
								continue;
							case 20:
								if (this.pocValue[PdfNamedAction.b("\u137d\ue17f\ueb81\uea83", num)] != null)
								{
									num2 = 4;
									continue;
								}
								goto IL_0445;
							case 21:
								if (num6 >= csiz)
								{
									num2 = 26;
									continue;
								}
								num2 = 9;
								continue;
							case 22:
								goto IL_04A0;
							case 23:
								if (this.comValue[PdfNamedAction.b("\u137d\ue17f\ueb81\uea83\ud985", num) + num5] != null)
								{
									num2 = 29;
									continue;
								}
								goto IL_055F;
							case 24:
								goto IL_05CB;
							case 25:
								num2 = 20;
								continue;
							case 26:
								num3 = 0;
								num2 = 39;
								continue;
							case 27:
								goto IL_046A;
							case 28:
								text += this.crgValue;
								num2 = 13;
								continue;
							case 29:
								text += (HeaderInfo.COM)this.comValue[PdfNamedAction.b("\u137d\ue17f\ueb81\uea83\ud985", num) + num5];
								num2 = 12;
								continue;
							case 30:
								if (this.cocValue[PdfNamedAction.b("\u137d\ue17f\ueb81\uea83\ud985\ueb87", num) + num4] != null)
								{
									num2 = 14;
									continue;
								}
								goto IL_03C5;
							case 31:
								goto IL_0198;
							case 32:
								text += (HeaderInfo.RGN)this.rgnValue[PdfNamedAction.b("\u137d\ue17f\ueb81\uea83\ud985\ueb87", num) + num3];
								num2 = 22;
								continue;
							case 33:
								goto IL_0327;
							case 34:
								goto IL_047C;
							case 35:
								if (this.crgValue != null)
								{
									num2 = 28;
									continue;
								}
								goto IL_01BC;
							case 36:
								goto IL_0198;
							case 37:
								if (this.codValue[PdfNamedAction.b("\u137d\ue17f\ueb81\uea83", num)] != null)
								{
									num2 = 6;
									continue;
								}
								goto IL_0576;
							case 38:
								text += (HeaderInfo.QCD)this.qcdValue[PdfNamedAction.b("\u137d\ue17f\ueb81\uea83", num)];
								num2 = 8;
								continue;
							case 39:
								if (true)
								{
								}
								goto IL_05CB;
							}
							goto IL_00C3;
							IL_0198:
							num2 = 5;
							continue;
							IL_01BC:
							num5 = 0;
							num2 = 33;
							continue;
							IL_0327:
							num2 = 7;
							continue;
							IL_03C5:
							num4++;
							num2 = 36;
							continue;
							IL_0417:
							num6 = 0;
							num2 = 34;
							continue;
							IL_0445:
							num2 = 35;
							continue;
							IL_046A:
							num6++;
							num2 = 15;
							continue;
							IL_047C:
							num2 = 21;
							continue;
							IL_04A0:
							num3++;
							num2 = 24;
							continue;
							IL_055F:
							num5++;
							num2 = 0;
							continue;
							IL_0576:
							num4 = 0;
							num2 = 31;
							continue;
							IL_05CB:
							num2 = 3;
						}
					}
				}
				return text;
			}
			}
		}

		// Token: 0x06006E87 RID: 28295 RVA: 0x00597C7C File Offset: 0x00596C7C
		public virtual string toStringTileHeader(int t, int ntp)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					int csiz = this.sizValue.csiz;
					text = "";
					int num2 = 0;
					int num3 = 20;
					for (;;)
					{
						int num4;
						int num5;
						int num6;
						switch (num3)
						{
						case 0:
							num3 = 21;
							continue;
						case 1:
							return text;
						case 2:
							goto IL_0343;
						case 3:
							goto IL_016C;
						case 4:
							if (this.rgnValue[string.Concat(new object[]
							{
								PdfNamedAction.b("ﺉ", num),
								t,
								PdfNamedAction.b("행\uef8b", num),
								num4
							})] != null)
							{
								num3 = 6;
								continue;
							}
							goto IL_016C;
						case 5:
							goto IL_02DD;
						case 6:
							text += (HeaderInfo.RGN)this.rgnValue[string.Concat(new object[]
							{
								PdfNamedAction.b("ﺉ", num),
								t,
								PdfNamedAction.b("행\uef8b", num),
								num4
							})];
							num3 = 3;
							continue;
						case 7:
							if (num4 >= csiz)
							{
								num3 = 33;
								continue;
							}
							num3 = 4;
							continue;
						case 8:
							goto IL_0159;
						case 9:
							num3 = 31;
							continue;
						case 10:
							goto IL_02DD;
						case 11:
							text += (HeaderInfo.COD)this.codValue[PdfNamedAction.b("ﺉ", num) + t];
							num3 = 8;
							continue;
						case 12:
							if (this.cocValue[string.Concat(new object[]
							{
								PdfNamedAction.b("ﺉ", num),
								t,
								PdfNamedAction.b("행\uef8b", num),
								num5
							})] == null)
							{
								goto IL_04EA;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0592;
							default:
								if (false)
								{
								}
								num3 = 32;
								continue;
							}
							break;
						case 13:
						{
							if (num2 >= ntp)
							{
								num3 = 0;
								continue;
							}
							object obj = text;
							text = string.Concat(new object[]
							{
								obj,
								PdfNamedAction.b("\ude89\ue58b\ue28d\uf58f뾑\ue493\uf795\uea97\uee99벛", num),
								num2,
								PdfNamedAction.b("ꚉ겋揄憐ﺑ\uf193뚕", num),
								t,
								PdfNamedAction.b("낉蚋", num)
							});
							text += (HeaderInfo.SOT)this.sotValue[string.Concat(new object[]
							{
								PdfNamedAction.b("ﺉ", num),
								t,
								PdfNamedAction.b("행\uf88bﺍ", num),
								num2
							})];
							num2++;
							num3 = 15;
							continue;
						}
						case 14:
							goto IL_0343;
						case 15:
							goto IL_0684;
						case 16:
							text += (HeaderInfo.QCC)this.qccValue[string.Concat(new object[]
							{
								PdfNamedAction.b("ﺉ", num),
								t,
								PdfNamedAction.b("행\uef8b", num),
								num6
							})];
							num3 = 17;
							continue;
						case 17:
							goto IL_056F;
						case 18:
							if (this.qccValue[string.Concat(new object[]
							{
								PdfNamedAction.b("ﺉ", num),
								t,
								PdfNamedAction.b("행\uef8b", num),
								num6
							})] != null)
							{
								num3 = 16;
								continue;
							}
							goto IL_056F;
						case 19:
							goto IL_04EA;
						case 20:
							goto IL_0684;
						case 21:
							if (this.codValue[PdfNamedAction.b("ﺉ", num) + t] != null)
							{
								num3 = 11;
								continue;
							}
							goto IL_0159;
						case 22:
							goto IL_0239;
						case 23:
							if (true)
							{
							}
							if (num6 >= csiz)
							{
								num3 = 26;
								continue;
							}
							num3 = 18;
							continue;
						case 24:
							text += (HeaderInfo.QCD)this.qcdValue[PdfNamedAction.b("ﺉ", num) + t];
							num3 = 22;
							continue;
						case 25:
							goto IL_01C6;
						case 26:
							num4 = 0;
							num3 = 10;
							continue;
						case 27:
							if (this.pocValue[PdfNamedAction.b("ﺉ", num) + t] != null)
							{
								num3 = 29;
								continue;
							}
							return text;
						case 28:
							if (num5 >= csiz)
							{
								num3 = 9;
								continue;
							}
							num3 = 12;
							continue;
						case 29:
							text += (HeaderInfo.POC)this.pocValue[PdfNamedAction.b("ﺉ", num) + t];
							num3 = 1;
							continue;
						case 30:
							goto IL_01C6;
						case 31:
							goto IL_0592;
						case 32:
							text += (HeaderInfo.COC)this.cocValue[string.Concat(new object[]
							{
								PdfNamedAction.b("ﺉ", num),
								t,
								PdfNamedAction.b("행\uef8b", num),
								num5
							})];
							num3 = 19;
							continue;
						case 33:
							num3 = 27;
							continue;
						}
						break;
						IL_0159:
						num5 = 0;
						num3 = 14;
						continue;
						IL_016C:
						num4++;
						num3 = 5;
						continue;
						IL_01C6:
						num3 = 23;
						continue;
						IL_0239:
						num6 = 0;
						num3 = 25;
						continue;
						IL_0592:
						if (this.qcdValue[PdfNamedAction.b("ﺉ", num) + t] != null)
						{
							num3 = 24;
							continue;
						}
						goto IL_0239;
						IL_02DD:
						num3 = 7;
						continue;
						IL_0343:
						num3 = 28;
						continue;
						IL_04EA:
						num5++;
						num3 = 2;
						continue;
						IL_056F:
						num6++;
						num3 = 30;
						continue;
						IL_0684:
						num3 = 13;
					}
				}
				return text;
			}
			}
		}

		// Token: 0x06006E88 RID: 28296 RVA: 0x005983A8 File Offset: 0x005973A8
		public virtual string toStringThNoSOT(int t, int ntp)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					int csiz = this.sizValue.csiz;
					text = "";
					int num2 = 29;
					for (;;)
					{
						int num3;
						int num4;
						int num5;
						switch (num2)
						{
						case 0:
							text += (HeaderInfo.QCC)this.qccValue[string.Concat(new object[]
							{
								PdfNamedAction.b("\uf580", num),
								t,
								PdfNamedAction.b("\ude80\ue082", num),
								num3
							})];
							num2 = 26;
							continue;
						case 1:
							goto IL_03A7;
						case 2:
							if (true)
							{
							}
							num4 = 0;
							num2 = 4;
							continue;
						case 3:
							goto IL_0581;
						case 4:
							goto IL_03BC;
						case 5:
							goto IL_03BC;
						case 6:
							goto IL_04A1;
						case 7:
							num2 = 18;
							continue;
						case 8:
							text += (HeaderInfo.COC)this.cocValue[string.Concat(new object[]
							{
								PdfNamedAction.b("\uf580", num),
								t,
								PdfNamedAction.b("\ude80\ue082", num),
								num5
							})];
							num2 = 1;
							continue;
						case 9:
							text += (HeaderInfo.POC)this.pocValue[PdfNamedAction.b("\uf580", num) + t];
							num2 = 21;
							continue;
						case 10:
							if (this.qccValue[string.Concat(new object[]
							{
								PdfNamedAction.b("\uf580", num),
								t,
								PdfNamedAction.b("\ude80\ue082", num),
								num3
							})] != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_05EB;
						case 11:
							num2 = 20;
							continue;
						case 12:
							goto IL_04A1;
						case 13:
							if (num3 >= csiz)
							{
								num2 = 2;
								continue;
							}
							num2 = 10;
							continue;
						case 14:
							if (this.rgnValue[string.Concat(new object[]
							{
								PdfNamedAction.b("\uf580", num),
								t,
								PdfNamedAction.b("\ude80\ue082", num),
								num4
							})] != null)
							{
								num2 = 15;
								continue;
							}
							goto IL_0246;
						case 15:
							text += (HeaderInfo.RGN)this.rgnValue[string.Concat(new object[]
							{
								PdfNamedAction.b("\uf580", num),
								t,
								PdfNamedAction.b("\ude80\ue082", num),
								num4
							})];
							num2 = 24;
							continue;
						case 16:
							goto IL_04EB;
						case 17:
							if (this.cocValue[string.Concat(new object[]
							{
								PdfNamedAction.b("\uf580", num),
								t,
								PdfNamedAction.b("\ude80\ue082", num),
								num5
							})] != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_03A7;
						case 18:
							if (this.qcdValue[PdfNamedAction.b("\uf580", num) + t] != null)
							{
								num2 = 23;
								continue;
							}
							goto IL_04FE;
						case 19:
							goto IL_0581;
						case 20:
							if (this.pocValue[PdfNamedAction.b("\uf580", num) + t] != null)
							{
								num2 = 9;
								continue;
							}
							return text;
						case 21:
							return text;
						case 22:
							if (num5 >= csiz)
							{
								num2 = 7;
								continue;
							}
							num2 = 17;
							continue;
						case 23:
							text += (HeaderInfo.QCD)this.qcdValue[PdfNamedAction.b("\uf580", num) + t];
							num2 = 27;
							continue;
						case 24:
							goto IL_0246;
						case 25:
							text += (HeaderInfo.COD)this.codValue[PdfNamedAction.b("\uf580", num) + t];
							num2 = 16;
							continue;
						case 26:
							goto IL_05EB;
						case 27:
							goto IL_04FE;
						case 28:
							if (num4 >= csiz)
							{
								num2 = 11;
								continue;
							}
							num2 = 14;
							continue;
						case 29:
							if (this.codValue[PdfNamedAction.b("\uf580", num) + t] != null)
							{
								num2 = 25;
								continue;
							}
							goto IL_04EB;
						}
						break;
						IL_0246:
						num4++;
						num2 = 5;
						continue;
						IL_03A7:
						num5++;
						num2 = 6;
						continue;
						IL_03BC:
						num2 = 28;
						continue;
						IL_04A1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03BC;
						default:
							if (false)
							{
							}
							num2 = 22;
							continue;
						}
						IL_04EB:
						num5 = 0;
						num2 = 12;
						continue;
						IL_04FE:
						num3 = 0;
						num2 = 3;
						continue;
						IL_0581:
						num2 = 13;
						continue;
						IL_05EB:
						num3++;
						num2 = 19;
					}
				}
				return text;
			}
			}
		}

		// Token: 0x06006E89 RID: 28297 RVA: 0x005989B4 File Offset: 0x005979B4
		public virtual HeaderInfo getCopy(int nt)
		{
			int num = 14;
			switch (0)
			{
			default:
			{
				HeaderInfo headerInfo;
				for (;;)
				{
					IL_004C:
					headerInfo = null;
					int num2 = 4;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
							return headerInfo;
						case 1:
							goto IL_0180;
						case 2:
						{
							HeaderInfo.COD cod = (HeaderInfo.COD)this.codValue[PdfNamedAction.b("\uf88b", num) + num3];
							headerInfo.codValue[PdfNamedAction.b("\uf88b", num) + num3] = cod.Copy;
							num2 = 9;
							continue;
						}
						case 3:
							if (this.codValue[PdfNamedAction.b("\ue18b\uef8d憐ﲑ", num)] != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_00C8;
						case 4:
							try
							{
								headerInfo = (HeaderInfo)this.Clone();
								goto IL_01F0;
							}
							catch (Exception)
							{
								throw new ApplicationException(PdfNamedAction.b("쾋\uef8dﺏﲑﮓ\ue295뢗蓮\uf09b\uf19d캟잡蒣\ueea5춧쮩좫쮭슯ﮱ\udab3킵ힷ骹햻킽뎿뛁ꗃ\ua8c5ꯇ꿉", num));
							}
							goto IL_0116;
							IL_01F0:
							headerInfo.sizValue = this.sizValue.Copy;
							num2 = 3;
							continue;
						case 5:
						{
							HeaderInfo.COD cod2 = (HeaderInfo.COD)this.codValue[PdfNamedAction.b("\ue18b\uef8d憐ﲑ", num)];
							headerInfo.codValue[PdfNamedAction.b("\ue18b\uef8d憐ﲑ", num)] = cod2.Copy;
							num2 = 6;
							continue;
						}
						case 6:
							goto IL_00C8;
						case 7:
							if (num3 >= nt)
							{
								num2 = 0;
								continue;
							}
							goto IL_0116;
						case 8:
							if (this.codValue[PdfNamedAction.b("\uf88b", num) + num3] != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_00DB;
						case 9:
							goto IL_00DB;
						case 10:
							goto IL_0180;
						}
						break;
						IL_00C8:
						num3 = 0;
						num2 = 10;
						continue;
						IL_00DB:
						num3++;
						num2 = 1;
						continue;
						IL_0116:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_004C;
						default:
							if (false)
							{
							}
							num2 = 8;
							continue;
						}
						IL_0180:
						num2 = 7;
					}
				}
				return headerInfo;
			}
			}
		}

		// Token: 0x06006E8A RID: 28298 RVA: 0x00598C10 File Offset: 0x00597C10
		public virtual object Clone()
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
			return null;
		}

		// Token: 0x04005BF1 RID: 23537
		public HeaderInfo.SIZ sizValue;

		// Token: 0x04005BF2 RID: 23538
		public Hashtable sotValue = Hashtable.Synchronized(new Hashtable());

		// Token: 0x04005BF3 RID: 23539
		public Hashtable codValue = Hashtable.Synchronized(new Hashtable());

		// Token: 0x04005BF4 RID: 23540
		public Hashtable cocValue = Hashtable.Synchronized(new Hashtable());

		// Token: 0x04005BF5 RID: 23541
		public Hashtable rgnValue = Hashtable.Synchronized(new Hashtable());

		// Token: 0x04005BF6 RID: 23542
		public Hashtable qcdValue = Hashtable.Synchronized(new Hashtable());

		// Token: 0x04005BF7 RID: 23543
		public Hashtable qccValue = Hashtable.Synchronized(new Hashtable());

		// Token: 0x04005BF8 RID: 23544
		public Hashtable pocValue = Hashtable.Synchronized(new Hashtable());

		// Token: 0x04005BF9 RID: 23545
		public HeaderInfo.CRG crgValue;

		// Token: 0x04005BFA RID: 23546
		public Hashtable comValue = Hashtable.Synchronized(new Hashtable());

		// Token: 0x04005BFB RID: 23547
		private int ᜀ;

		// Token: 0x02000EC3 RID: 3779
		public class SIZ : ICloneable
		{
			// Token: 0x06006E8C RID: 28300 RVA: 0x00598CE0 File Offset: 0x00597CE0
			public SIZ(HeaderInfo enclosingInstance)
			{
				this.ᜀ(enclosingInstance);
			}

			// Token: 0x06006E8D RID: 28301 RVA: 0x00598D10 File Offset: 0x00597D10
			private void ᜀ(HeaderInfo A_0)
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
				this.ᜀ = A_0;
			}

			// Token: 0x17000A2A RID: 2602
			// (get) Token: 0x06006E8E RID: 28302 RVA: 0x00598D54 File Offset: 0x00597D54
			public virtual int MaxCompWidth
			{
				get
				{
					for (;;)
					{
						IL_0000:
						int num = 4;
						for (;;)
						{
							int num2;
							switch (num)
							{
							case 0:
								if (this.ᜁ[num2] > this.ᜂ)
								{
									num = 10;
									continue;
								}
								goto IL_00DD;
							case 1:
								goto IL_019D;
							case 2:
							{
								int num3;
								if (num3 >= this.csiz)
								{
									num = 8;
									continue;
								}
								if (true)
								{
								}
								this.ᜁ[num3] = (int)(Math.Ceiling((double)this.xsiz / (double)this.xrsiz[num3]) - Math.Ceiling((double)this.x0siz / (double)this.xrsiz[num3]));
								num3++;
								num = 7;
								continue;
							}
							case 3:
								if (this.ᜂ != -1)
								{
									goto IL_01CB;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0000;
								default:
									if (false)
									{
									}
									num = 9;
									continue;
								}
								break;
							case 5:
								goto IL_013C;
							case 6:
								goto IL_013C;
							case 7:
								goto IL_019D;
							case 8:
								goto IL_015D;
							case 9:
								num2 = 0;
								num = 6;
								continue;
							case 10:
								this.ᜂ = this.ᜁ[num2];
								num = 14;
								continue;
							case 11:
								goto IL_015B;
							case 12:
							{
								this.ᜁ = new int[this.csiz];
								int num3 = 0;
								num = 1;
								continue;
							}
							case 13:
								if (num2 >= this.csiz)
								{
									num = 11;
									continue;
								}
								num = 0;
								continue;
							case 14:
								goto IL_00DD;
							}
							if (this.ᜁ == null)
							{
								num = 12;
								continue;
							}
							goto IL_015D;
							IL_00DD:
							num2++;
							num = 5;
							continue;
							IL_013C:
							num = 13;
							continue;
							IL_015D:
							num = 3;
							continue;
							IL_019D:
							num = 2;
						}
					}
					IL_015B:
					IL_01CB:
					return this.ᜂ;
				}
			}

			// Token: 0x17000A2B RID: 2603
			// (get) Token: 0x06006E8F RID: 28303 RVA: 0x00598F34 File Offset: 0x00597F34
			public virtual int MaxCompHeight
			{
				get
				{
					int num = 9;
					for (;;)
					{
						IL_000A:
						int i;
						switch (num)
						{
						case 0:
							goto IL_0171;
						case 1:
						{
							int num2;
							if (num2 >= this.csiz)
							{
								num = 0;
								continue;
							}
							this.ᜃ[num2] = (int)(Math.Ceiling((double)this.ysiz / (double)this.yrsiz[num2]) - Math.Ceiling((double)this.y0siz / (double)this.yrsiz[num2]));
							num2++;
							num = 10;
							continue;
						}
						case 2:
							goto IL_019D;
						case 3:
							if (this.ᜃ[i] != this.ᜄ)
							{
								num = 14;
								continue;
							}
							goto IL_00D5;
						case 4:
							goto IL_00D5;
						case 5:
							goto IL_0150;
						case 6:
							goto IL_016F;
						case 7:
							goto IL_0150;
						case 8:
						{
							this.ᜃ = new int[this.csiz];
							int num2 = 0;
							num = 2;
							continue;
						}
						case 10:
							goto IL_019D;
						case 11:
							if (true)
							{
							}
							if (this.ᜄ == -1)
							{
								num = 12;
								continue;
							}
							goto IL_01CB;
						case 12:
							i = 0;
							num = 7;
							continue;
						case 13:
							while (i < this.csiz)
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
									num = 3;
									goto IL_000A;
								}
							}
							num = 6;
							continue;
						case 14:
							this.ᜄ = this.ᜃ[i];
							num = 4;
							continue;
						}
						if (this.ᜃ == null)
						{
							num = 8;
							continue;
						}
						goto IL_0171;
						IL_00D5:
						i++;
						num = 5;
						continue;
						IL_0150:
						num = 13;
						continue;
						IL_0171:
						num = 11;
						continue;
						IL_019D:
						num = 1;
					}
					IL_016F:
					IL_01CB:
					return this.ᜄ;
				}
			}

			// Token: 0x17000A2C RID: 2604
			// (get) Token: 0x06006E90 RID: 28304 RVA: 0x00599114 File Offset: 0x00598114
			public virtual int NumTiles
			{
				get
				{
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0055;
						case 1:
							goto IL_00A9;
						}
						if (this.ᜅ != -1)
						{
							break;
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
						IL_0055:
						this.ᜅ = (this.xsiz - this.xt0siz + this.xtsiz - 1) / this.xtsiz * ((this.ysiz - this.yt0siz + this.ytsiz - 1) / this.ytsiz);
						if (true)
						{
						}
						num = 1;
					}
					IL_00A9:
					return this.ᜅ;
				}
			}

			// Token: 0x17000A2D RID: 2605
			// (get) Token: 0x06006E91 RID: 28305 RVA: 0x005991D4 File Offset: 0x005981D4
			public virtual HeaderInfo.SIZ Copy
			{
				get
				{
					int num = 8;
					HeaderInfo.SIZ siz;
					for (;;)
					{
						siz = null;
						try
						{
							siz = (HeaderInfo.SIZ)this.Clone();
						}
						catch (Exception)
						{
							throw new ApplicationException(PdfNamedAction.b("얅\ue987\ue489\ue28b\ue18d\ue48f늑\uf793歹\uf797\uf499鍊뺝\uf39f\ueba1ﺣ蚥얧쮩\udeab얭햯삱钳억\uddb7\uddb9톻\udbbd꺿뛁", num));
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						break;
					}
					if (true)
					{
					}
					if (false)
					{
					}
					return siz;
				}
			}

			// Token: 0x17000A2E RID: 2606
			// (get) Token: 0x06006E92 RID: 28306 RVA: 0x00599250 File Offset: 0x00598250
			public HeaderInfo Enclosing_Instance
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
					return this.ᜀ;
				}
			}

			// Token: 0x06006E93 RID: 28307 RVA: 0x00599294 File Offset: 0x00598294
			public virtual int getCompImgWidth(int c)
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						if (true)
						{
						}
						this.ᜁ = new int[this.csiz];
						int num2 = 0;
						num = 2;
						continue;
					}
					case 1:
						goto IL_0045;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0045;
						default:
							if (false)
							{
							}
							goto IL_0045;
						}
						break;
					case 4:
						goto IL_0068;
					case 5:
					{
						int num2;
						if (num2 >= this.csiz)
						{
							num = 4;
							continue;
						}
						this.ᜁ[num2] = (int)(Math.Ceiling((double)this.xsiz / (double)this.xrsiz[num2]) - Math.Ceiling((double)this.x0siz / (double)this.xrsiz[num2]));
						num2++;
						num = 1;
						continue;
					}
					}
					if (this.ᜁ == null)
					{
						num = 0;
						continue;
					}
					break;
					IL_0045:
					num = 5;
				}
				IL_0068:
				return this.ᜁ[c];
			}

			// Token: 0x06006E94 RID: 28308 RVA: 0x0059939C File Offset: 0x0059839C
			public virtual int getCompImgHeight(int c)
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003D;
						default:
							if (false)
							{
							}
							goto IL_003D;
						}
						break;
					case 1:
						if (true)
						{
						}
						goto IL_003D;
					case 3:
					{
						this.ᜃ = new int[this.csiz];
						int num2 = 0;
						num = 0;
						continue;
					}
					case 4:
						goto IL_0056;
					case 5:
					{
						int num2;
						if (num2 >= this.csiz)
						{
							num = 4;
							continue;
						}
						this.ᜃ[num2] = (int)(Math.Ceiling((double)this.ysiz / (double)this.yrsiz[num2]) - Math.Ceiling((double)this.y0siz / (double)this.yrsiz[num2]));
						num2++;
						num = 1;
						continue;
					}
					}
					if (this.ᜃ == null)
					{
						num = 3;
						continue;
					}
					break;
					IL_003D:
					num = 5;
				}
				IL_0056:
				return this.ᜃ[c];
			}

			// Token: 0x06006E95 RID: 28309 RVA: 0x005994A4 File Offset: 0x005984A4
			public virtual bool isOrigSigned(int c)
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0045;
						default:
							if (false)
							{
							}
							goto IL_0045;
						}
						break;
					case 1:
						goto IL_0068;
					case 2:
					{
						this.ᜆ = new bool[this.csiz];
						int num2 = 0;
						num = 0;
						continue;
					}
					case 3:
						goto IL_0045;
					case 5:
					{
						int num2;
						if (num2 >= this.csiz)
						{
							num = 1;
							continue;
						}
						this.ᜆ[num2] = spr\u238D.ᜀ(this.ssiz[num2], 7) == 1;
						num2++;
						num = 3;
						continue;
					}
					}
					if (this.ᜆ == null)
					{
						if (true)
						{
						}
						num = 2;
						continue;
					}
					break;
					IL_0045:
					num = 5;
				}
				IL_0068:
				return this.ᜆ[c];
			}

			// Token: 0x06006E96 RID: 28310 RVA: 0x0059958C File Offset: 0x0059858C
			public virtual int getOrigBitDepth(int c)
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0056;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003D;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							goto IL_003D;
						}
						break;
					case 2:
					{
						int num2;
						if (num2 >= this.csiz)
						{
							num = 0;
							continue;
						}
						this.ᜇ[num2] = (this.ssiz[num2] & 127) + 1;
						num2++;
						num = 3;
						continue;
					}
					case 3:
						goto IL_003D;
					case 5:
					{
						this.ᜇ = new int[this.csiz];
						int num2 = 0;
						num = 1;
						continue;
					}
					}
					if (this.ᜇ == null)
					{
						num = 5;
						continue;
					}
					break;
					IL_003D:
					num = 2;
				}
				IL_0056:
				return this.ᜇ[c];
			}

			// Token: 0x06006E97 RID: 28311 RVA: 0x00599670 File Offset: 0x00598670
			public override string ToString()
			{
				int num = 10;
				switch (0)
				{
				default:
				{
					string text;
					for (;;)
					{
						text = PdfNamedAction.b("芇ꪉꆋꎍ붏늑잓\udf95슗몙뒛", num) + this.lsiz + PdfNamedAction.b("ꢇ\ue889\uf58b揄\uf58f\ue191붓뚕떗랙놛钝", num);
						object obj = text;
						text = string.Concat(new object[]
						{
							obj,
							PdfNamedAction.b("ꢇ즉\ued8bﺍ\uf18f\uf091ﶓ歹\uf197\uee99\uf59bﮝ펟芡麣蚥", num),
							this.rsiz,
							PdfNamedAction.b("芇", num)
						});
						object obj2 = text;
						text = string.Concat(new object[]
						{
							obj2,
							PdfNamedAction.b("ꢇ쎉\ue18b\uef8d\uf78f\uf791뒓\uf295\uf197\uf799늛뺝肟芡麣蚥", num),
							this.xsiz - this.x0siz,
							PdfNamedAction.b("\uf087", num),
							this.ysiz - this.y0siz,
							PdfNamedAction.b("ꒇꪉꒋ\ue18d\uf68f\uf491ꦓ", num),
							this.x0siz,
							PdfNamedAction.b("ꒇ", num),
							this.y0siz,
							PdfNamedAction.b("ꆇ肉", num)
						});
						object obj3 = text;
						text = string.Concat(new object[]
						{
							obj3,
							PdfNamedAction.b("ꢇ\ude89\ue58b\ue28d\uf58f늑\uf093ﾕ\uf597뒙벛뺝肟芡麣蚥", num),
							this.xtsiz,
							PdfNamedAction.b("\uf087", num),
							this.ytsiz,
							PdfNamedAction.b("ꒇꪉꒋ\ue18d\uf68f\uf491ꦓ", num),
							this.xt0siz,
							PdfNamedAction.b("ꒇ", num),
							this.yt0siz,
							PdfNamedAction.b("ꆇ肉", num)
						});
						object obj4 = text;
						text = string.Concat(new object[]
						{
							obj4,
							PdfNamedAction.b("ꢇ즉\ue38b\ue38d\ue08f\ufd91望\uf395\uf697\uee99뒛\ued9d覟芡麣蚥", num),
							this.csiz,
							PdfNamedAction.b("芇", num)
						});
						text += PdfNamedAction.b("ꢇ얉ﺋ\ue78d\uf78f벑뒓\uf295ﶗ\uea99\ue89b\uf69d肟芡麣蚥", num);
						int num2 = 0;
						int num3 = 4;
						for (;;)
						{
							if (true)
							{
							}
							switch (num3)
							{
							case 0:
								goto IL_032E;
							case 1:
							{
								text += PdfNamedAction.b("芇", num);
								text += PdfNamedAction.b("ꢇ얉ﺋ\ue78d\uf78f벑뒓\ue595\uf197ﶙ\uf29bﮝ쒟芡麣蚥", num);
								int num4 = 0;
								num3 = 8;
								continue;
							}
							case 2:
								goto IL_0354;
							case 3:
								goto IL_0354;
							case 4:
								goto IL_032E;
							case 5:
								if (num2 >= this.csiz)
								{
									num3 = 1;
									continue;
								}
								text = text + this.getOrigBitDepth(num2) + PdfNamedAction.b("ꢇ", num);
								num2++;
								num3 = 0;
								continue;
							case 6:
								goto IL_02EC;
							case 7:
								goto IL_037F;
							case 8:
								goto IL_02EC;
							case 9:
							{
								text += PdfNamedAction.b("芇", num);
								text += PdfNamedAction.b("ꢇ\ud989曆\uec8d\ue38f벑뒓\uf095聯蓮\ue89b\uf19d튟芡麣蚥", num);
								int num5 = 0;
								num3 = 2;
								continue;
							}
							case 10:
							{
								int num4;
								if (num4 >= this.csiz)
								{
									num3 = 9;
									continue;
								}
								text = text + this.isOrigSigned(num4) + PdfNamedAction.b("ꢇ", num);
								num4++;
								num3 = 6;
								continue;
							}
							case 11:
							{
								int num5;
								if (num5 >= this.csiz)
								{
									num3 = 7;
									continue;
								}
								object obj5 = text;
								text = string.Concat(new object[]
								{
									obj5,
									this.xrsiz[num5],
									PdfNamedAction.b("ꒇ", num),
									this.yrsiz[num5],
									PdfNamedAction.b("ꢇ", num)
								});
								num5++;
								num3 = 3;
								continue;
							}
							}
							break;
							IL_02EC:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_04A1;
							default:
								if (false)
								{
								}
								num3 = 10;
								continue;
							}
							IL_032E:
							num3 = 5;
							continue;
							IL_0354:
							num3 = 11;
						}
					}
					IL_037F:
					IL_04A1:
					return text + PdfNamedAction.b("芇", num);
				}
				}
			}

			// Token: 0x06006E98 RID: 28312 RVA: 0x00599B34 File Offset: 0x00598B34
			public virtual object Clone()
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
				return null;
			}

			// Token: 0x04005BFC RID: 23548
			private bool \u25D9\u0093\u00A7\u00A7;

			// Token: 0x04005BFD RID: 23549
			private HeaderInfo ᜀ;

			// Token: 0x04005BFE RID: 23550
			public int lsiz;

			// Token: 0x04005BFF RID: 23551
			public int rsiz;

			// Token: 0x04005C00 RID: 23552
			public int xsiz;

			// Token: 0x04005C01 RID: 23553
			public int ysiz;

			// Token: 0x04005C02 RID: 23554
			public int x0siz;

			// Token: 0x04005C03 RID: 23555
			public int y0siz;

			// Token: 0x04005C04 RID: 23556
			public int xtsiz;

			// Token: 0x04005C05 RID: 23557
			public int ytsiz;

			// Token: 0x04005C06 RID: 23558
			public int xt0siz;

			// Token: 0x04005C07 RID: 23559
			private string \u2609\u008A\u00A0\u008B;

			// Token: 0x04005C08 RID: 23560
			public int yt0siz;

			// Token: 0x04005C09 RID: 23561
			public int csiz;

			// Token: 0x04005C0A RID: 23562
			public int[] ssiz;

			// Token: 0x04005C0B RID: 23563
			public int[] xrsiz;

			// Token: 0x04005C0C RID: 23564
			public int[] yrsiz;

			// Token: 0x04005C0D RID: 23565
			private int[] ᜁ;

			// Token: 0x04005C0E RID: 23566
			private int ᜂ = -1;

			// Token: 0x04005C0F RID: 23567
			private int[] ᜃ;

			// Token: 0x04005C10 RID: 23568
			private int ᜄ = -1;

			// Token: 0x04005C11 RID: 23569
			private int ᜅ = -1;

			// Token: 0x04005C12 RID: 23570
			private bool[] ᜆ;

			// Token: 0x04005C13 RID: 23571
			private int[] ᜇ;
		}

		// Token: 0x02000EC4 RID: 3780
		public class SOT
		{
			// Token: 0x06006E99 RID: 28313 RVA: 0x00599B70 File Offset: 0x00598B70
			public SOT(HeaderInfo enclosingInstance)
			{
				this.ᜀ(enclosingInstance);
			}

			// Token: 0x06006E9A RID: 28314 RVA: 0x00599B8C File Offset: 0x00598B8C
			private void ᜀ(HeaderInfo A_0)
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
				this.ᜀ = A_0;
			}

			// Token: 0x17000A2F RID: 2607
			// (get) Token: 0x06006E9B RID: 28315 RVA: 0x00599BD0 File Offset: 0x00598BD0
			public HeaderInfo Enclosing_Instance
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
					return this.ᜀ;
				}
			}

			// Token: 0x06006E9C RID: 28316 RVA: 0x00599C14 File Offset: 0x00598C14
			public override string ToString()
			{
				int num = 6;
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				string text = PdfNamedAction.b("躃ꚅꖇ\ua789ꆋ꺍쎏\udd91삓뚕낗", num) + this.lsot + PdfNamedAction.b("ꒃ\ue485\uf187ﺉ\ue98bﶍ릏늑릓뮕떗邙", num);
				object obj = text;
				text = string.Concat(new object[]
				{
					obj,
					PdfNamedAction.b("킃\uef85\ue487\uef89겋\ue78dﺏ\uf691\uf193\uee95뢗몙벛뺝肟芡蒣蚥袧邩貫", num),
					this.isot,
					PdfNamedAction.b("躃", num)
				});
				object obj2 = text;
				text = string.Concat(new object[]
				{
					obj2,
					PdfNamedAction.b("킃\uef85\ue487\uef89ꆋﺍ\uf18f\ue091\ue093뚕\uf497ﾙ\uf29b劣풟쪡蒣蚥袧邩貫", num),
					this.psot,
					PdfNamedAction.b("ꒃ\ue485\uf187ﺉ\ue98bﶍ骏", num)
				});
				object obj3 = text;
				text = string.Concat(new object[]
				{
					obj3,
					PdfNamedAction.b("킃\uef85\ue487\uef89ꆋﺍ\uf18f\ue091\ue093뚕\uf197\uf499\uf89bﮝ\ud89f芡蒣蚥袧邩貫", num),
					this.tpsot,
					PdfNamedAction.b("躃", num)
				});
				object obj4 = text;
				text = string.Concat(new object[]
				{
					obj4,
					PdfNamedAction.b("쪃\uf385\ue587ꒉ겋\ue18d\uf68f늑\ue093ﾕ\uf497ﾙ놛\uee9d솟킡킣향袧邩貫", num),
					this.tnsot,
					PdfNamedAction.b("躃", num)
				});
				return text + PdfNamedAction.b("躃", num);
			}

			// Token: 0x04005C14 RID: 23572
			private bool \u2609\u0097\u0092\u0091;

			// Token: 0x04005C15 RID: 23573
			private float[] \u25D8\u0083\u00AD\u00AB;

			// Token: 0x04005C16 RID: 23574
			private HeaderInfo ᜀ;

			// Token: 0x04005C17 RID: 23575
			private byte \u25D8ª\u0086\u008D;

			// Token: 0x04005C18 RID: 23576
			public int lsot;

			// Token: 0x04005C19 RID: 23577
			public int isot;

			// Token: 0x04005C1A RID: 23578
			public int psot;

			// Token: 0x04005C1B RID: 23579
			public int tpsot;

			// Token: 0x04005C1C RID: 23580
			public int tnsot;
		}

		// Token: 0x02000EC5 RID: 3781
		public class COD : ICloneable
		{
			// Token: 0x06006E9D RID: 28317 RVA: 0x00599DC4 File Offset: 0x00598DC4
			public COD(HeaderInfo enclosingInstance)
			{
				this.ᜀ(enclosingInstance);
			}

			// Token: 0x06006E9E RID: 28318 RVA: 0x00599DEC File Offset: 0x00598DEC
			private void ᜀ(HeaderInfo A_0)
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
				this.ᜀ = A_0;
			}

			// Token: 0x17000A30 RID: 2608
			// (get) Token: 0x06006E9F RID: 28319 RVA: 0x00599E30 File Offset: 0x00598E30
			public virtual HeaderInfo.COD Copy
			{
				get
				{
					int num = 18;
					HeaderInfo.COD cod;
					for (;;)
					{
						cod = null;
						try
						{
							cod = (HeaderInfo.COD)this.Clone();
						}
						catch (Exception)
						{
							throw new ApplicationException(PdfNamedAction.b("펏\uf391望\uf895\uf797\uee99벛ﶝ첟춡쪣쎥袧囹\ue5ab\uf4ad邯\udfb1햳쒵펷\udfb9캻麽뎿ꟁꏃꯅ귇\ua4c9룋", num));
						}
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_004E;
						}
					}
					IL_004E:
					if (false)
					{
					}
					return cod;
				}
			}

			// Token: 0x17000A31 RID: 2609
			// (get) Token: 0x06006EA0 RID: 28320 RVA: 0x00599EAC File Offset: 0x00598EAC
			public HeaderInfo Enclosing_Instance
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
					return this.ᜀ;
				}
			}

			// Token: 0x06006EA1 RID: 28321 RVA: 0x00599EF0 File Offset: 0x00598EF0
			public override string ToString()
			{
				int num = 9;
				switch (0)
				{
				default:
				{
					string text;
					for (;;)
					{
						text = PdfNamedAction.b("趆ꦈꚊꂌꊎ놐킒\uda94펖릘뎚", num) + this.lcod + PdfNamedAction.b("Ꞇ\ueb88\uf28a歷\uea8e\ue290몒떔몖뒘뚚鞜", num);
						text += PdfNamedAction.b("Ꞇ쪈\ue48a\ue98c\ue68eﾐ\uf492떔\ue496\ued98\ue29a\uf19c爵膠莢薤鶦覨", num);
						int num2 = 54;
						for (;;)
						{
							int num3;
							int num4;
							int num5;
							int num7;
							int num8;
							int num9;
							switch (num2)
							{
							case 0:
								goto IL_039F;
							case 1:
								goto IL_0492;
							case 2:
								switch (num3)
								{
								case 0:
									text += PdfNamedAction.b("Ꞇ\ud988力\ue28c\ue88e\ue390\uf692\ue694\ue496래뮚\ue99c\ue69e토욢薤鶦覨\ue7aa\uf4ac\uf0ae\ue3b0\uf6b2\ue6b4\ue8b6視\uf4ba\uf0bc\uefbe黀鏂諄铆雈鯊鿌胎雐\ud9d2", num);
									num2 = 28;
									continue;
								case 1:
									text += PdfNamedAction.b("Ꞇ\ud988力\ue28c\ue88e\ue390\uf692\ue694\ue496래뮚\ue99c\ue69e토욢薤鶦覨寧\ue8acﲮ\ueeb0ﾲ\uecb4\ue8b6視\uf4ba\uf0bc\uefbe黀鏂諄铆雈鯊鿌胎雐\ud9d2", num);
									num2 = 23;
									continue;
								case 2:
									text += PdfNamedAction.b("Ꞇ\ud988力\ue28c\ue88e\ue390\uf692\ue694\ue496래뮚\ue99c\ue69e토욢薤鶦覨寧\ue8acﲮ\ueeb0\ue3b2華\ue4b6\ue6b8\uf8ba\uf2bc\uf2be釀鳂规黆雈鯊鿌胎雐\ud9d2", num);
									num2 = 17;
									continue;
								case 3:
									text += PdfNamedAction.b("Ꞇ\ud988力\ue28c\ue88e\ue390\uf692\ue694\ue496래뮚\ue99c\ue69e토욢薤鶦覨ﮪ\ue2acﲮ\ueeb0\uf0b2華襁\ue9b8\ue4ba\uefbc諭鋀鳂规黆雈鯊鿌胎雐\ud9d2", num);
									num2 = 36;
									continue;
								case 4:
									text += PdfNamedAction.b("Ꞇ\ud988力\ue28c\ue88e\ue390\uf692\ue694\ue496래뮚\ue99c\ue69e토욢薤鶦覨\ue8aa\ue2ac\ue2ae\ue1b0\uecb2\ue5b4\uf8b6\ueab8\ue4ba\uefbc諭鋀鳂规黆雈鯊鿌胎雐\ud9d2", num);
									num2 = 44;
									continue;
								default:
									num2 = 57;
									continue;
								}
								break;
							case 3:
								if (num4 != 0)
								{
									num2 = 5;
									continue;
								}
								goto IL_092C;
							case 4:
								if (this.spcod_cs == 0)
								{
									num2 = 20;
									continue;
								}
								num2 = 21;
								continue;
							case 5:
								goto IL_068D;
							case 6:
								text += PdfNamedAction.b("펆\uec88力\ue08c\ue68eﾐ\uf292\ue194\uf296릘", num);
								num2 = 8;
								continue;
							case 7:
								num2 = 3;
								continue;
							case 8:
								goto IL_0416;
							case 9:
								goto IL_01D7;
							case 10:
								goto IL_092C;
							case 11:
								if ((this.spcod_cs & 8) != 0)
								{
									num2 = 26;
									continue;
								}
								goto IL_072E;
							case 12:
								num2 = 39;
								continue;
							case 13:
								text += PdfNamedAction.b("힆ﮈ\uee8a\ue98c\ue68e\uf290\ue792떔", num);
								num2 = 38;
								continue;
							case 14:
								if ((this.spcod_cs & 4) != 0)
								{
									num2 = 6;
									continue;
								}
								goto IL_0416;
							case 15:
								goto IL_02FE;
							case 16:
								if (num5 == 0)
								{
									num2 = 7;
									continue;
								}
								goto IL_068D;
							case 17:
								goto IL_01D7;
							case 18:
								goto IL_097E;
							case 19:
							{
								text += PdfNamedAction.b("Ꞇ\ud988力\ue88c\uec8e\uf890ﶒ\uf694\ue396\uea98뮚붜뾞膠莢薤鶦覨", num);
								int num6 = 0;
								num2 = 1;
								continue;
							}
							case 20:
								text += PdfNamedAction.b("쎆\uec88\ued8a\uec8c搜\ufd90\ue792", num);
								num2 = 35;
								continue;
							case 21:
								if ((this.spcod_cs & 1) != 0)
								{
									num2 = 46;
									continue;
								}
								goto IL_07A9;
							case 22:
								if ((this.scod & 8) == 0)
								{
									num2 = 42;
									continue;
								}
								num2 = 34;
								continue;
							case 23:
								goto IL_01D7;
							case 24:
								goto IL_0492;
							case 25:
							{
								int num6;
								if (num6 >= this.spcod_ps.Length)
								{
									num2 = 59;
									continue;
								}
								object obj = text;
								text = string.Concat(new object[]
								{
									obj,
									1 << (this.spcod_ps[num6] & 15),
									PdfNamedAction.b("ﾆ", num),
									1 << ((this.spcod_ps[num6] & 240) >> 4),
									PdfNamedAction.b("Ꞇ", num)
								});
								num6++;
								num2 = 24;
								continue;
							}
							case 26:
								text += PdfNamedAction.b("톆\uec88力歷킎\uf290\uf292\ue094\ue496\uf898\uf79a붜", num);
								num2 = 52;
								continue;
							case 27:
								num2 = 33;
								continue;
							case 28:
								goto IL_01D7;
							case 29:
								if ((this.scod & 4) != 0)
								{
									num2 = 32;
									continue;
								}
								goto IL_0704;
							case 30:
								goto IL_0856;
							case 31:
								num7 = 0;
								goto IL_0440;
							case 32:
								text += PdfNamedAction.b("슆\ud988쎊권", num);
								num2 = 55;
								continue;
							case 33:
								num8 = 0;
								goto IL_066F;
							case 34:
								num7 = 1;
								goto IL_0440;
							case 35:
								goto IL_02FE;
							case 36:
								goto IL_01D7;
							case 37:
								text += PdfNamedAction.b("풆\uec88\uec8a튌ﲎ\ue890ﺒ\uf794랖", num);
								num2 = 15;
								continue;
							case 38:
								goto IL_05EF;
							case 39:
								goto IL_039F;
							case 40:
								if ((this.spcod_cs & 32) != 0)
								{
									num2 = 37;
									continue;
								}
								goto IL_02FE;
							case 41:
								if ((this.scod & 2) != 0)
								{
									num2 = 58;
									continue;
								}
								goto IL_02D4;
							case 42:
								num2 = 31;
								continue;
							case 43:
								goto IL_04E7;
							case 44:
								goto IL_01D7;
							case 45:
								if (true)
								{
								}
								if ((this.spcod_cs & 2) != 0)
								{
									num2 = 56;
									continue;
								}
								goto IL_097E;
							case 46:
								text += PdfNamedAction.b("얆\uf088ﮊ\uec8cﲎ\ue290뎒", num);
								num2 = 60;
								continue;
							case 47:
								text += PdfNamedAction.b("힆ﮈ\uee8a\uee8c\ue68eﾐ\ue792\ue694랖", num);
								num2 = 30;
								continue;
							case 48:
								switch (num9)
								{
								case 0:
									text += PdfNamedAction.b("Ꞇ쾈\ue28a\ue18cﮎ\uf490\ue192떔랖릘뮚붜뾞膠莢薤鶦覨銪肬颮醰\udab2잴얶\udcb8춺\ud8bc춾닀ꫂꟄꯆ곈쇊", num);
									num2 = 0;
									continue;
								case 1:
									text += PdfNamedAction.b("Ꞇ쾈\ue28a\ue18cﮎ\uf490\ue192떔랖릘뮚붜뾞膠莢薤鶦覨麪肬鲮醰솲킴솶\udcb8즺캼횾ꏀ꿂ꃄ췆", num);
									num2 = 62;
									continue;
								default:
									num2 = 12;
									continue;
								}
								break;
							case 49:
								if ((this.scod & 1) != 0)
								{
									num2 = 47;
									continue;
								}
								goto IL_0856;
							case 50:
								goto IL_092C;
							case 51:
								if (this.spcod_ps != null)
								{
									num2 = 19;
									continue;
								}
								goto IL_0A77;
							case 52:
								goto IL_072E;
							case 53:
								goto IL_02D4;
							case 54:
								if (this.scod == 0)
								{
									num2 = 43;
									continue;
								}
								num2 = 49;
								continue;
							case 55:
								goto IL_0704;
							case 56:
								text += PdfNamedAction.b("햆\uec88\uf88a\ue88cﮎ놐", num);
								num2 = 18;
								continue;
							case 57:
								num2 = 9;
								continue;
							case 58:
								text += PdfNamedAction.b("풆욈\udb8a권", num);
								num2 = 53;
								continue;
							case 59:
								goto IL_0A77;
							case 60:
								goto IL_07A9;
							case 61:
								if ((this.scod & 16) == 0)
								{
									num2 = 27;
									continue;
								}
								num2 = 63;
								continue;
							case 62:
								goto IL_039F;
							case 63:
								num8 = 1;
								goto IL_066F;
							case 64:
								if ((this.spcod_cs & 16) != 0)
								{
									num2 = 13;
									continue;
								}
								goto IL_05EF;
							}
							break;
							IL_01D7:
							object obj2 = text;
							text = string.Concat(new object[]
							{
								obj2,
								PdfNamedAction.b("Ꞇ있ﺊ\ue08cꆎ놐ﲒ\uf394랖\uf598漢\ue49c爵펠킢薤鶦覨", num),
								this.sgcod_nl,
								PdfNamedAction.b("趆", num)
							});
							object obj3 = text;
							text = string.Concat(new object[]
							{
								obj3,
								PdfNamedAction.b("Ꞇ쪈\ue98a\ue18c\ue48e놐\uf792ﲔ殺ﲘ\uf59a\uee9c\uf69e캠춢薤鶦覨", num),
								1 << this.spcod_cw + 2,
								PdfNamedAction.b("ﾆ", num),
								1 << this.spcod_ch + 2,
								PdfNamedAction.b("趆", num)
							});
							num9 = this.spcod_t[0];
							num2 = 48;
							continue;
							IL_02D4:
							num2 = 29;
							continue;
							IL_02FE:
							text += PdfNamedAction.b("趆", num);
							object obj4 = text;
							text = string.Concat(new object[]
							{
								obj4,
								PdfNamedAction.b("Ꞇ있ﺊ\ue08cꆎ놐ﲒ\uf394랖\uf598ﺚ\ueb9c爵춠킢薤鶦覨", num),
								this.spcod_ndl,
								PdfNamedAction.b("趆", num)
							});
							num3 = this.sgcod_po;
							num2 = 2;
							continue;
							IL_039F:
							object obj5 = text;
							text = string.Concat(new object[]
							{
								obj5,
								PdfNamedAction.b("Ꞇ쒈ﺊ\ue18cﮎ\uf890뎒\uf694\uf896\uf498\ueb9a붜\ueb9e펠趢薤鶦覨", num),
								this.sgcod_mct == 1,
								PdfNamedAction.b("趆", num)
							});
							num2 = 51;
							continue;
							IL_0416:
							num2 = 11;
							continue;
							IL_0440:
							num5 = num7;
							num2 = 61;
							continue;
							IL_0492:
							num2 = 25;
							continue;
							IL_04E7:
							text += PdfNamedAction.b("쎆\uec88\ued8a\uec8c搜\ufd90\ue792", num);
							num2 = 50;
							continue;
							IL_0A77:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_04E7;
							default:
								goto IL_0A8D;
							}
							IL_05EF:
							num2 = 40;
							continue;
							IL_066F:
							num4 = num8;
							num2 = 16;
							continue;
							IL_068D:
							text += PdfNamedAction.b("쒆\ue688\uef8a\ue88cꊎ\uf390ﾒ杖\uf496\uf298\ue89a붜\uf09e잠얢횤슦\udda8", num);
							object obj6 = text;
							text = string.Concat(new object[]
							{
								obj6,
								PdfNamedAction.b("趆ꦈ좊\uef8c\ue38e敖뎒\ue594\uf696\ueb98\uef9a\uf49c\ueb9e좠첢쮤螦鎨讪", num),
								num5,
								PdfNamedAction.b("ꮆ", num),
								num4
							});
							num2 = 10;
							continue;
							IL_0704:
							num2 = 22;
							continue;
							IL_072E:
							num2 = 64;
							continue;
							IL_07A9:
							num2 = 45;
							continue;
							IL_0856:
							num2 = 41;
							continue;
							IL_092C:
							text += PdfNamedAction.b("趆", num);
							text += PdfNamedAction.b("Ꞇ쪈\ue98a\ue18c\ue48e놐\ue092\ue194\uee96\uf598ﺚ붜뾞膠莢薤鶦覨", num);
							num2 = 4;
							continue;
							IL_097E:
							num2 = 14;
						}
					}
					IL_0A8D:
					if (false)
					{
					}
					return text + PdfNamedAction.b("趆", num);
				}
				}
			}

			// Token: 0x06006EA2 RID: 28322 RVA: 0x0059A9A8 File Offset: 0x005999A8
			public virtual object Clone()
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
				return null;
			}

			// Token: 0x04005C1D RID: 23581
			private int \u2609\u0086\u00AE\u00AB;

			// Token: 0x04005C1E RID: 23582
			private HeaderInfo ᜀ;

			// Token: 0x04005C1F RID: 23583
			public int lcod;

			// Token: 0x04005C20 RID: 23584
			private bool \u2593\u008B\u0082\u008A;

			// Token: 0x04005C21 RID: 23585
			public int scod;

			// Token: 0x04005C22 RID: 23586
			private long \u25D9\u00AC\u0081\u00A0;

			// Token: 0x04005C23 RID: 23587
			public int sgcod_po;

			// Token: 0x04005C24 RID: 23588
			private long[] \u2460\u0088\u00A7\u0089;

			// Token: 0x04005C25 RID: 23589
			public int sgcod_nl;

			// Token: 0x04005C26 RID: 23590
			public int sgcod_mct;

			// Token: 0x04005C27 RID: 23591
			public int spcod_ndl;

			// Token: 0x04005C28 RID: 23592
			public int spcod_cw;

			// Token: 0x04005C29 RID: 23593
			private float \u2593\u00A1\u00A2\u0092;

			// Token: 0x04005C2A RID: 23594
			public int spcod_ch;

			// Token: 0x04005C2B RID: 23595
			private float \u2460\u0097\u00AF\u009C;

			// Token: 0x04005C2C RID: 23596
			public int spcod_cs;

			// Token: 0x04005C2D RID: 23597
			public int[] spcod_t = new int[1];

			// Token: 0x04005C2E RID: 23598
			public int[] spcod_ps;
		}

		// Token: 0x02000EC6 RID: 3782
		public class COC
		{
			// Token: 0x06006EA3 RID: 28323 RVA: 0x0059A9E4 File Offset: 0x005999E4
			public COC(HeaderInfo enclosingInstance)
			{
				this.ᜀ(enclosingInstance);
			}

			// Token: 0x06006EA4 RID: 28324 RVA: 0x0059AA0C File Offset: 0x00599A0C
			private void ᜀ(HeaderInfo A_0)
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
				this.ᜀ = A_0;
			}

			// Token: 0x17000A32 RID: 2610
			// (get) Token: 0x06006EA5 RID: 28325 RVA: 0x0059AA50 File Offset: 0x00599A50
			public HeaderInfo Enclosing_Instance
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
					return this.ᜀ;
				}
			}

			// Token: 0x06006EA6 RID: 28326 RVA: 0x0059AA94 File Offset: 0x00599A94
			public override string ToString()
			{
				int num = 0;
				switch (0)
				{
				default:
				{
					string text;
					for (;;)
					{
						text = PdfNamedAction.b("瑽ꁿ꾁\ua983ꮅꢇ즉쎋춍낏몑", num) + this.lcoc + PdfNamedAction.b("幽\ue27fﮁ\uf083\ue385ﮇꎉ겋ꎍ붏뾑麓", num);
						object obj = text;
						text = string.Concat(new object[]
						{
							obj,
							PdfNamedAction.b("幽썿\ued81\ue983\uf685\ue787\ue489\ue98b\ue08d\ue48f늑뒓뚕뢗몙벛꒝肟", num),
							this.ccoc,
							PdfNamedAction.b("瑽", num)
						});
						text += PdfNamedAction.b("幽썿\ued81\ue083\uef85\ue687\ued89겋ﶍ\ue48f\ueb91\uf893\uf395뢗몙벛꒝肟", num);
						int num2 = 21;
						for (;;)
						{
							int num4;
							switch (num2)
							{
							case 0:
								text += PdfNamedAction.b("\u2e7d\uf27f\ue781\ue083\uef85\ueb87ﺉ겋", num);
								num2 = 36;
								continue;
							case 1:
								goto IL_02B3;
							case 2:
							{
								text += PdfNamedAction.b("幽큿\uf081\ue183\ue585\ue187\ue489\uef8b揄\ue38f늑뒓뚕뢗몙벛꒝肟", num);
								int num3 = 0;
								num2 = 10;
								continue;
							}
							case 3:
								goto IL_05CC;
							case 4:
								if ((this.spcoc_cs & 4) != 0)
								{
									num2 = 27;
									continue;
								}
								goto IL_02B3;
							case 5:
								num2 = 42;
								continue;
							case 6:
								if ((this.scoc & 2) != 0)
								{
									num2 = 39;
									continue;
								}
								goto IL_01E9;
							case 7:
								goto IL_032F;
							case 8:
								switch (num4)
								{
								case 0:
									text += PdfNamedAction.b("幽왿\ueb81\ue883\uf285\ued87\uf889겋꺍낏늑뒓뚕뢗몙벛꒝肟鮡覣醥袧쎩\udeab\udcad햯쒱톳쒵쮷펹\udebb튽ꖿ죁", num);
									num2 = 7;
									continue;
								case 1:
									text += PdfNamedAction.b("幽왿\ueb81\ue883\uf285\ued87\uf889겋꺍낏늑뒓뚕뢗몙벛꒝肟鞡覣閥袧\ud8a9즫\ud8ad햯삱잳\udfb5\udab7횹\ud9bb뒽", num);
									num2 = 38;
									continue;
								default:
									num2 = 5;
									continue;
								}
								break;
							case 9:
								text += PdfNamedAction.b("\u2d7d\ue57f\ue581\udb83\uf585\uf187\ue789\uee8b꺍", num);
								num2 = 34;
								continue;
							case 10:
								goto IL_0357;
							case 11:
								goto IL_0357;
							case 12:
								text += PdfNamedAction.b("㭽큿쪁ꒃ", num);
								num2 = 41;
								continue;
							case 13:
								goto IL_037D;
							case 14:
								if (true)
								{
								}
								goto IL_0239;
							case 15:
								text += PdfNamedAction.b("㩽\ue57f\ue481\ue583\uf385\ue487ﺉ", num);
								num2 = 29;
								continue;
							case 16:
								if ((this.spcoc_cs & 1) != 0)
								{
									num2 = 18;
									continue;
								}
								goto IL_0382;
							case 17:
								if ((this.spcoc_cs & 16) != 0)
								{
									num2 = 0;
									continue;
								}
								goto IL_0260;
							case 18:
								text += PdfNamedAction.b("㱽勵\uf281\ue583\uf585ﮇꪉ", num);
								num2 = 43;
								continue;
							case 19:
								if ((this.spcoc_cs & 32) != 0)
								{
									num2 = 9;
									continue;
								}
								goto IL_046E;
							case 20:
								goto IL_046E;
							case 21:
								if (this.scoc == 0)
								{
									num2 = 15;
									continue;
								}
								num2 = 24;
								continue;
							case 22:
								if (this.spcoc_cs == 0)
								{
									num2 = 23;
									continue;
								}
								num2 = 16;
								continue;
							case 23:
								text += PdfNamedAction.b("㩽\ue57f\ue481\ue583\uf385\ue487ﺉ", num);
								num2 = 20;
								continue;
							case 24:
								if ((this.scoc & 1) != 0)
								{
									num2 = 25;
									continue;
								}
								goto IL_0239;
							case 25:
								text += PdfNamedAction.b("\u2e7d\uf27f\ue781\ue783\uef85\ue687ﺉﾋ꺍", num);
								num2 = 14;
								continue;
							case 26:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_025B;
								default:
									if (false)
									{
									}
									text += PdfNamedAction.b("⡽\ue57f\uf081\uf083\ud985\ueb87\ueb89曆ﶍ\uf18fﺑ뒓", num);
									num2 = 3;
									continue;
								}
								break;
							case 27:
								text += PdfNamedAction.b("⩽\ue57f\uf081\ue983\uef85\ue687\ueb89\uf88b\ueb8d낏", num);
								num2 = 1;
								continue;
							case 28:
								text += PdfNamedAction.b("ⱽ\ue57f\uf181\ue183\uf285ꢇ", num);
								num2 = 33;
								continue;
							case 29:
								goto IL_02DD;
							case 30:
								goto IL_01E9;
							case 31:
								if (this.spcoc_ps != null)
								{
									num2 = 2;
									continue;
								}
								goto IL_078C;
							case 32:
							{
								int num3;
								if (num3 >= this.spcoc_ps.Length)
								{
									num2 = 13;
									continue;
								}
								object obj2 = text;
								text = string.Concat(new object[]
								{
									obj2,
									1 << (this.spcoc_ps[num3] & 15),
									PdfNamedAction.b("ٽ", num),
									1 << ((this.spcoc_ps[num3] & 240) >> 4),
									PdfNamedAction.b("幽", num)
								});
								num3++;
								num2 = 11;
								continue;
							}
							case 33:
								goto IL_0666;
							case 34:
								goto IL_046E;
							case 35:
								if ((this.scoc & 4) != 0)
								{
									num2 = 12;
									continue;
								}
								goto IL_02DD;
							case 36:
								goto IL_0260;
							case 37:
								if ((this.spcoc_cs & 8) != 0)
								{
									num2 = 26;
									continue;
								}
								goto IL_05CC;
							case 38:
								goto IL_032F;
							case 39:
								goto IL_025B;
							case 40:
								if ((this.spcoc_cs & 2) != 0)
								{
									num2 = 28;
									continue;
								}
								goto IL_0666;
							case 41:
								goto IL_02DD;
							case 42:
								goto IL_032F;
							case 43:
								goto IL_0382;
							}
							break;
							IL_01E9:
							num2 = 35;
							continue;
							IL_0239:
							num2 = 6;
							continue;
							IL_025B:
							text += PdfNamedAction.b("\u2d7d콿튁ꒃ", num);
							num2 = 30;
							continue;
							IL_0260:
							num2 = 19;
							continue;
							IL_02B3:
							num2 = 37;
							continue;
							IL_02DD:
							text += PdfNamedAction.b("瑽", num);
							text += PdfNamedAction.b("幽썿\ue081\ue883\ued85ꢇ黎\uf88b\uf78dﲏ\uf791뒓뚕뢗몙벛꒝肟", num);
							num2 = 22;
							continue;
							IL_032F:
							num2 = 31;
							continue;
							IL_0357:
							num2 = 32;
							continue;
							IL_0382:
							num2 = 40;
							continue;
							IL_046E:
							text += PdfNamedAction.b("瑽", num);
							object obj3 = text;
							text = string.Concat(new object[]
							{
								obj3,
								PdfNamedAction.b("幽칿\uf781\ue983ꢅꢇ\ue589\uea8b꺍ﲏ\uf791\ue293\uf395\uf497\ue999벛꒝肟", num),
								this.spcoc_ndl,
								PdfNamedAction.b("瑽", num)
							});
							object obj4 = text;
							text = string.Concat(new object[]
							{
								obj4,
								PdfNamedAction.b("幽썿\ue081\ue883\ued85ꢇ\uee89\ue58b\ue38d\uf58fﲑ\ue793ﾕ\uf797\uf499벛꒝肟", num),
								1 << this.spcoc_cw + 2,
								PdfNamedAction.b("ٽ", num),
								1 << this.spcoc_ch + 2,
								PdfNamedAction.b("瑽", num)
							});
							num4 = this.spcoc_t[0];
							num2 = 8;
							continue;
							IL_05CC:
							num2 = 17;
							continue;
							IL_0666:
							num2 = 4;
						}
					}
					IL_037D:
					IL_078C:
					return text + PdfNamedAction.b("瑽", num);
				}
				}
			}

			// Token: 0x04005C2F RID: 23599
			private string \u25D8\u008E\u0083\u0094;

			// Token: 0x04005C30 RID: 23600
			private HeaderInfo ᜀ;

			// Token: 0x04005C31 RID: 23601
			public int lcoc;

			// Token: 0x04005C32 RID: 23602
			private int[] \u2609\u00A0\u00A6\u008D;

			// Token: 0x04005C33 RID: 23603
			public int ccoc;

			// Token: 0x04005C34 RID: 23604
			private byte[] \u25D8\u008B\u00A4\u00A2;

			// Token: 0x04005C35 RID: 23605
			private bool[] \u2460\u008E\u00AF\u00A5;

			// Token: 0x04005C36 RID: 23606
			public int scoc;

			// Token: 0x04005C37 RID: 23607
			public int spcoc_ndl;

			// Token: 0x04005C38 RID: 23608
			public int spcoc_cw;

			// Token: 0x04005C39 RID: 23609
			public int spcoc_ch;

			// Token: 0x04005C3A RID: 23610
			public int spcoc_cs;

			// Token: 0x04005C3B RID: 23611
			private float[] \u25D8\u008E\u009A\u00A5;

			// Token: 0x04005C3C RID: 23612
			public int[] spcoc_t = new int[1];

			// Token: 0x04005C3D RID: 23613
			public int[] spcoc_ps;
		}

		// Token: 0x02000EC7 RID: 3783
		public class RGN
		{
			// Token: 0x06006EA7 RID: 28327 RVA: 0x0059B244 File Offset: 0x0059A244
			public RGN(HeaderInfo enclosingInstance)
			{
				this.ᜀ(enclosingInstance);
			}

			// Token: 0x06006EA8 RID: 28328 RVA: 0x0059B260 File Offset: 0x0059A260
			private void ᜀ(HeaderInfo A_0)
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
				this.ᜀ = A_0;
			}

			// Token: 0x17000A33 RID: 2611
			// (get) Token: 0x06006EA9 RID: 28329 RVA: 0x0059B2A4 File Offset: 0x0059A2A4
			public HeaderInfo Enclosing_Instance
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
					return this.ᜀ;
				}
			}

			// Token: 0x06006EAA RID: 28330 RVA: 0x0059B2E8 File Offset: 0x0059A2E8
			public override string ToString()
			{
				int num = 12;
				switch (0)
				{
				default:
				{
					string text;
					for (;;)
					{
						text = PdfNamedAction.b("肉겋ꎍ붏뾑뒓쒕\udf97풙벛뚝", num) + this.lrgn + PdfNamedAction.b("ꪉ\uee8b\uf78d\ue48f\uf791\ue793뾕뢗랙놛뎝ꪟ", num);
						object obj = text;
						text = string.Concat(new object[]
						{
							obj,
							PdfNamedAction.b("ꪉ쾋\ue18dﶏ\ue291ﮓ\uf895ﶗ\uf499\ue89b뺝骟芡", num),
							this.crgn,
							PdfNamedAction.b("肉", num)
						});
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								if (true)
								{
								}
								text += PdfNamedAction.b("ꪉ\ude8b속\ud98f늑\ue793\ue295\ue197\uf699鍊뺝骟芡\ueda3쮥\ud8a7용얫춭\ud9af욱뺳", num);
								num2 = 1;
								continue;
							case 1:
								goto IL_0135;
							case 2:
								if (this.srgn == 0)
								{
									num2 = 0;
									continue;
								}
								text += PdfNamedAction.b("ꪉ\ude8b속\ud98f늑\ue793\ue295\ue197\uf699鍊뺝骟芡\uf1a3좥\udba7\udfa9\udcab\udead\udfaf삱삳펵\udcb7낹", num);
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0137;
								default:
									if (false)
									{
									}
									num2 = 3;
									continue;
								}
								break;
							case 3:
								goto IL_010A;
							}
							break;
						}
					}
					IL_010A:
					IL_0135:
					IL_0137:
					object obj2 = text;
					text = string.Concat(new object[]
					{
						obj2,
						PdfNamedAction.b("ꪉ\ude8b속\ud98f늑\ue793ﺕ\uf197ﲙ\ue89b뺝骟芡", num),
						this.sprgn,
						PdfNamedAction.b("肉", num)
					});
					return text + PdfNamedAction.b("肉", num);
				}
				}
			}

			// Token: 0x04005C3E RID: 23614
			private float \u2460\u00AB\u0080\u008F;

			// Token: 0x04005C3F RID: 23615
			private long[] \u25D8\u00A8\u00A1\u00AC;

			// Token: 0x04005C40 RID: 23616
			private byte \u2593\u0099\u00A0\u008B;

			// Token: 0x04005C41 RID: 23617
			private bool[] \u25D8\u009A\u009F\u00A7;

			// Token: 0x04005C42 RID: 23618
			private HeaderInfo ᜀ;

			// Token: 0x04005C43 RID: 23619
			private long[] \u25D9\u0085\u009D\u0085;

			// Token: 0x04005C44 RID: 23620
			public int lrgn;

			// Token: 0x04005C45 RID: 23621
			public int crgn;

			// Token: 0x04005C46 RID: 23622
			public int srgn;

			// Token: 0x04005C47 RID: 23623
			public int sprgn;
		}

		// Token: 0x02000EC8 RID: 3784
		public class QCD
		{
			// Token: 0x06006EAB RID: 28331 RVA: 0x0059B48C File Offset: 0x0059A48C
			public QCD(HeaderInfo enclosingInstance)
			{
				this.ᜀ(enclosingInstance);
			}

			// Token: 0x06006EAC RID: 28332 RVA: 0x0059B4B4 File Offset: 0x0059A4B4
			private void ᜀ(HeaderInfo A_0)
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
				this.ᜀ = A_0;
			}

			// Token: 0x17000A34 RID: 2612
			// (get) Token: 0x06006EAD RID: 28333 RVA: 0x0059B4F8 File Offset: 0x0059A4F8
			public virtual int QuantType
			{
				get
				{
					for (;;)
					{
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								this.ᜁ = this.sqcd & -225;
								num = 1;
								continue;
							case 1:
								goto IL_0051;
							}
							if (true)
							{
							}
							if (this.ᜁ != -1)
							{
								goto IL_006F;
							}
							num = 0;
						}
						IL_0051:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0067;
						}
					}
					IL_0067:
					if (false)
					{
					}
					IL_006F:
					return this.ᜁ;
				}
			}

			// Token: 0x17000A35 RID: 2613
			// (get) Token: 0x06006EAE RID: 28334 RVA: 0x0059B584 File Offset: 0x0059A584
			public virtual int NumGuardBits
			{
				get
				{
					for (;;)
					{
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0047;
							case 1:
								this.ᜂ = (this.sqcd >> 5) & 7;
								num = 0;
								continue;
							}
							if (this.ᜂ != -1)
							{
								goto IL_006D;
							}
							num = 1;
						}
						IL_0047:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_005D;
						}
					}
					IL_005D:
					if (true)
					{
					}
					if (false)
					{
					}
					IL_006D:
					return this.ᜂ;
				}
			}

			// Token: 0x17000A36 RID: 2614
			// (get) Token: 0x06006EAF RID: 28335 RVA: 0x0059B610 File Offset: 0x0059A610
			public HeaderInfo Enclosing_Instance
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
					return this.ᜀ;
				}
			}

			// Token: 0x06006EB0 RID: 28336 RVA: 0x0059B654 File Offset: 0x0059A654
			public override string ToString()
			{
				int num = 14;
				switch (0)
				{
				default:
				{
					string text;
					for (;;)
					{
						text = PdfNamedAction.b("蚋꺍붏뾑릓뚕즗\ud999\ud89b뺝袟", num) + this.lqcd + PdfNamedAction.b("겋\uec8d\ue98f\ue691\uf193\ue595놗몙놛뎝趟ꢡ", num);
						text += PdfNamedAction.b("겋\udf8d\ue58f\uf391望\ue295뚗몙\ue89b\ue79d킟잡蒣蚥袧誩隫躭", num);
						int quantType = this.QuantType;
						int num2 = 16;
						for (;;)
						{
							int num7;
							int num8;
							switch (num2)
							{
							case 0:
							{
								int num3;
								if (num3 != 0)
								{
									num2 = 27;
									continue;
								}
								goto IL_074C;
							}
							case 1:
								goto IL_0760;
							case 2:
							{
								int num4 = (this.spqcd[0][0] >> 11) & 31;
								double num5 = (double)((-1f - (float)(this.spqcd[0][0] & 2047) / 2048f) / (float)(-1 << num4));
								object obj = text;
								text = string.Concat(new object[]
								{
									obj,
									PdfNamedAction.b("薋ﲍ궏ꊑ뒓겕뢗", num),
									num4,
									PdfNamedAction.b("겋ꆍ낏", num),
									num5,
									PdfNamedAction.b("蚋", num)
								});
								num2 = 43;
								continue;
							}
							case 3:
								goto IL_022D;
							case 4:
								goto IL_074C;
							case 5:
							{
								int num6;
								if (num6 == 0)
								{
									num2 = 17;
									continue;
								}
								goto IL_0705;
							}
							case 6:
							{
								int num6;
								int num4 = (this.spqcd[num6][num7] >> 11) & 31;
								double num5 = (double)((-1f - (float)(this.spqcd[num6][num7] & 2047) / 2048f) / (float)(-1 << num4));
								object obj2 = text;
								text = string.Concat(new object[]
								{
									obj2,
									PdfNamedAction.b("薋ﲍ궏", num),
									num6,
									PdfNamedAction.b("ꂋﶍ궏", num),
									num7,
									PdfNamedAction.b("겋뒍낏", num),
									num4,
									PdfNamedAction.b("겋ꆍ낏", num),
									num5,
									PdfNamedAction.b("蚋", num)
								});
								num2 = 40;
								continue;
							}
							case 7:
								goto IL_030D;
							case 8:
								if (num8 == 0)
								{
									num2 = 15;
									continue;
								}
								goto IL_060A;
							case 9:
							{
								int num3;
								if (num3 >= this.spqcd.Length)
								{
									num2 = 25;
									continue;
								}
								num8 = 0;
								num2 = 24;
								continue;
							}
							case 10:
							{
								int num6;
								if (num6 != 0)
								{
									num2 = 12;
									continue;
								}
								goto IL_0285;
							}
							case 11:
								if (num7 > 0)
								{
									num2 = 6;
									continue;
								}
								goto IL_0285;
							case 12:
								num2 = 11;
								continue;
							case 13:
								goto IL_022D;
							case 14:
							{
								int num6;
								num6++;
								num2 = 44;
								continue;
							}
							case 15:
							{
								int num9 = (this.spqcd[0][0] >> 3) & 31;
								object obj3 = text;
								text = string.Concat(new object[]
								{
									obj3,
									PdfNamedAction.b("薋ﲍ궏ꊑ뒓겕뢗", num),
									num9,
									PdfNamedAction.b("蚋", num)
								});
								num2 = 4;
								continue;
							}
							case 16:
								if (quantType == 0)
								{
									num2 = 38;
									continue;
								}
								num2 = 45;
								continue;
							case 17:
								goto IL_078E;
							case 18:
								goto IL_017D;
							case 19:
							{
								int num3;
								int num9 = (this.spqcd[num3][num8] >> 3) & 31;
								object obj4 = text;
								text = string.Concat(new object[]
								{
									obj4,
									PdfNamedAction.b("薋ﲍ궏", num),
									num3,
									PdfNamedAction.b("ꂋﶍ궏", num),
									num8,
									PdfNamedAction.b("겋뒍낏", num),
									num9,
									PdfNamedAction.b("蚋", num)
								});
								num2 = 33;
								continue;
							}
							case 20:
							{
								int num3;
								if (num3 == 0)
								{
									num2 = 37;
									continue;
								}
								goto IL_060A;
							}
							case 21:
								goto IL_017D;
							case 22:
								goto IL_030D;
							case 23:
								if (num8 > 0)
								{
									num2 = 19;
									continue;
								}
								goto IL_074C;
							case 24:
								goto IL_0760;
							case 25:
								num2 = 29;
								continue;
							case 26:
							{
								int num6;
								if (num7 >= this.spqcd[num6].Length)
								{
									num2 = 14;
									continue;
								}
								num2 = 5;
								continue;
							}
							case 27:
								num2 = 23;
								continue;
							case 28:
								text += PdfNamedAction.b("\udf8b\ued8d\uf18fﺑ\uf593\ue495뢗ﺙ鍊\uec9d즟풡솣슥ꊧ", num);
								num2 = 47;
								continue;
							case 29:
								goto IL_07E2;
							case 30:
								goto IL_0299;
							case 31:
								text += PdfNamedAction.b("\udf8b\ued8d\uf18fﺑ\uf593\ue495뢗ﾙ\ue49b\uee9d쾟힡쪣슥춧캩ꚫ", num);
								num2 = 7;
								continue;
							case 32:
								if (quantType == 2)
								{
									num2 = 31;
									continue;
								}
								goto IL_030D;
							case 33:
								goto IL_074C;
							case 34:
							{
								int num3;
								num3++;
								num2 = 21;
								continue;
							}
							case 35:
								goto IL_02C0;
							case 36:
							{
								text += PdfNamedAction.b("겋쮍\ue88f\ue291ﮓ\uf895ﶗ\uf499\ue89b\ued9d肟芡蒣鲥ꊧ", num);
								int num3 = 0;
								num2 = 18;
								continue;
							}
							case 37:
								num2 = 8;
								continue;
							case 38:
								text += PdfNamedAction.b("슋\ue18d낏\ue391\ue193\uf795\uf697\uee99\uf59b\ue49d솟횡춣즥욧誩ꚫ", num);
								num2 = 22;
								continue;
							case 39:
							{
								if (quantType == 0)
								{
									num2 = 36;
									continue;
								}
								text += PdfNamedAction.b("겋쮍\ue88f\ue291뒓릕뢗힙ﶛ\uf09d풟쮡힣향즧誩隫躭몯", num);
								int num6 = 0;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_078E;
								default:
									if (true)
									{
									}
									if (false)
									{
									}
									num2 = 30;
									continue;
								}
								break;
							}
							case 40:
								goto IL_0285;
							case 41:
							{
								int num6;
								if (num6 >= this.spqcd.Length)
								{
									num2 = 35;
									continue;
								}
								num7 = 0;
								num2 = 3;
								continue;
							}
							case 42:
								if (num7 == 0)
								{
									num2 = 2;
									continue;
								}
								goto IL_0705;
							case 43:
								goto IL_0285;
							case 44:
								goto IL_0299;
							case 45:
								if (quantType == 1)
								{
									num2 = 28;
									continue;
								}
								num2 = 32;
								continue;
							case 46:
							{
								int num3;
								if (num8 >= this.spqcd[num3].Length)
								{
									num2 = 34;
									continue;
								}
								num2 = 20;
								continue;
							}
							case 47:
								goto IL_030D;
							}
							break;
							IL_017D:
							num2 = 9;
							continue;
							IL_022D:
							num2 = 26;
							continue;
							IL_0285:
							num7++;
							num2 = 13;
							continue;
							IL_0299:
							num2 = 41;
							continue;
							IL_030D:
							object obj5 = text;
							text = string.Concat(new object[]
							{
								obj5,
								PdfNamedAction.b("겋즍\ue58f\uf391\ue693\uf295뢗\uf899\uf59b\uea9d펟芡蒣蚥袧誩隫躭", num),
								this.NumGuardBits,
								PdfNamedAction.b("蚋", num)
							});
							num2 = 39;
							continue;
							IL_060A:
							num2 = 0;
							continue;
							IL_0705:
							num2 = 10;
							continue;
							IL_074C:
							num8++;
							num2 = 1;
							continue;
							IL_0760:
							num2 = 46;
							continue;
							IL_078E:
							num2 = 42;
						}
					}
					IL_02C0:
					IL_07E2:
					return text + PdfNamedAction.b("蚋", num);
				}
				}
			}

			// Token: 0x04005C48 RID: 23624
			private HeaderInfo ᜀ;

			// Token: 0x04005C49 RID: 23625
			public int lqcd;

			// Token: 0x04005C4A RID: 23626
			public int sqcd;

			// Token: 0x04005C4B RID: 23627
			public int[][] spqcd;

			// Token: 0x04005C4C RID: 23628
			private int ᜁ = -1;

			// Token: 0x04005C4D RID: 23629
			private bool[] \u25D8\u00A5\u00A0\u0085;

			// Token: 0x04005C4E RID: 23630
			private int ᜂ = -1;
		}

		// Token: 0x02000EC9 RID: 3785
		public class QCC
		{
			// Token: 0x06006EB1 RID: 28337 RVA: 0x0059BE78 File Offset: 0x0059AE78
			public QCC(HeaderInfo enclosingInstance)
			{
				this.ᜀ(enclosingInstance);
			}

			// Token: 0x06006EB2 RID: 28338 RVA: 0x0059BEA0 File Offset: 0x0059AEA0
			private void ᜀ(HeaderInfo A_0)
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
				this.ᜀ = A_0;
			}

			// Token: 0x17000A37 RID: 2615
			// (get) Token: 0x06006EB3 RID: 28339 RVA: 0x0059BEE4 File Offset: 0x0059AEE4
			public virtual int QuantType
			{
				get
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						if (false)
						{
						}
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (true)
								{
								}
								break;
							case 1:
								this.ᜁ = this.sqcc & -225;
								num = 2;
								continue;
							case 2:
								goto IL_0077;
							}
							if (this.ᜁ != -1)
							{
								break;
							}
							num = 1;
						}
						break;
					}
					}
					IL_0077:
					return this.ᜁ;
				}
			}

			// Token: 0x17000A38 RID: 2616
			// (get) Token: 0x06006EB4 RID: 28340 RVA: 0x0059BF70 File Offset: 0x0059AF70
			public virtual int NumGuardBits
			{
				get
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						if (false)
						{
						}
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 1:
								goto IL_0075;
							case 2:
								this.ᜂ = (this.sqcc >> 5) & 7;
								if (true)
								{
								}
								num = 1;
								continue;
							}
							if (this.ᜂ != -1)
							{
								break;
							}
							num = 2;
						}
						break;
					}
					}
					IL_0075:
					return this.ᜂ;
				}
			}

			// Token: 0x17000A39 RID: 2617
			// (get) Token: 0x06006EB5 RID: 28341 RVA: 0x0059BFFC File Offset: 0x0059AFFC
			public HeaderInfo Enclosing_Instance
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
					return this.ᜀ;
				}
			}

			// Token: 0x06006EB6 RID: 28342 RVA: 0x0059C040 File Offset: 0x0059B040
			public override string ToString()
			{
				int num = 16;
				switch (0)
				{
				default:
				{
					string text;
					for (;;)
					{
						text = PdfNamedAction.b("蒍낏뾑릓뮕뢗쮙\udf9b\udd9d肟誡", num) + this.lqcc + PdfNamedAction.b("꺍\uf28f\ueb91\ue093\uf395\ueb97뎙벛뎝趟辡꺣", num);
						object obj = text;
						text = string.Concat(new object[]
						{
							obj,
							PdfNamedAction.b("꺍펏\ufd91煉\ue695\uf797\uf499鍊\uf09d풟芡蒣蚥袧誩貫钭邯", num),
							this.cqcc,
							PdfNamedAction.b("蒍", num)
						});
						text += PdfNamedAction.b("꺍솏\ue791\uf593\uf895\uec97뒙벛\uea9d\ud99f튡솣蚥袧誩貫钭邯", num);
						int quantType = this.QuantType;
						int num2 = 11;
						for (;;)
						{
							int num5;
							int num6;
							switch (num2)
							{
							case 0:
								goto IL_028B;
							case 1:
								goto IL_02E3;
							case 2:
								goto IL_036B;
							case 3:
								num2 = 23;
								continue;
							case 4:
								goto IL_01BF;
							case 5:
							{
								int num3;
								if (num3 != 0)
								{
									num2 = 46;
									continue;
								}
								goto IL_02E3;
							}
							case 6:
								goto IL_02E3;
							case 7:
								if (quantType == 1)
								{
									num2 = 21;
									continue;
								}
								num2 = 8;
								continue;
							case 8:
								if (quantType == 2)
								{
									num2 = 43;
									continue;
								}
								goto IL_036B;
							case 9:
								goto IL_031E;
							case 10:
							{
								int num4;
								if (num4 >= this.spqcc.Length)
								{
									num2 = 24;
									continue;
								}
								num5 = 0;
								num2 = 20;
								continue;
							}
							case 11:
								goto IL_0184;
							case 12:
								goto IL_07AC;
							case 13:
								if (num6 > 0)
								{
									num2 = 35;
									continue;
								}
								goto IL_02E3;
							case 14:
								goto IL_036B;
							case 15:
							{
								int num4;
								if (num4 != 0)
								{
									num2 = 30;
									continue;
								}
								goto IL_0798;
							}
							case 16:
							{
								int num3;
								if (num3 == 0)
								{
									num2 = 3;
									continue;
								}
								goto IL_0751;
							}
							case 17:
								goto IL_036B;
							case 18:
							{
								if (quantType == 0)
								{
									num2 = 27;
									continue;
								}
								if (true)
								{
								}
								text += PdfNamedAction.b("꺍햏\uea91\ue493뚕랗몙톛ﾝ캟횡춣향\udba7쮩貫钭邯뢱", num);
								int num3 = 0;
								num2 = 25;
								continue;
							}
							case 19:
								if (num5 > 0)
								{
									num2 = 26;
									continue;
								}
								goto IL_0798;
							case 20:
								goto IL_07AC;
							case 21:
								text += PdfNamedAction.b("\udd8d\uf38f\uf391\uf893\uf795\uea97몙\uf89bﮝ튟쮡튣쎥첧ꂩ", num);
								num2 = 2;
								continue;
							case 22:
							{
								int num4;
								num4++;
								num2 = 39;
								continue;
							}
							case 23:
								if (num6 == 0)
								{
									num2 = 34;
									continue;
								}
								goto IL_0751;
							case 24:
								num2 = 33;
								continue;
							case 25:
								goto IL_02F7;
							case 26:
							{
								int num4;
								int num7 = (this.spqcc[num4][num5] >> 3) & 31;
								object obj2 = text;
								text = string.Concat(new object[]
								{
									obj2,
									PdfNamedAction.b("融\ue28f꾑", num),
									num4,
									PdfNamedAction.b("ꊍ\ue38f꾑", num),
									num5,
									PdfNamedAction.b("꺍ꪏ늑", num),
									num7,
									PdfNamedAction.b("蒍", num)
								});
								num2 = 41;
								continue;
							}
							case 27:
							{
								text += PdfNamedAction.b("꺍햏\uea91\ue493秊\uf697ﾙ\uf29b\uea9d펟芡蒣蚥銧ꂩ", num);
								int num4 = 0;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0184;
								default:
									if (false)
									{
									}
									num2 = 4;
									continue;
								}
								break;
							}
							case 28:
								text += PdfNamedAction.b("삍ﾏ늑\ue593\ue395聯\uf499\ue89b\uf79d\uda9f쎡킣쾥잧쒩貫꒭", num);
								num2 = 17;
								continue;
							case 29:
							{
								int num7 = (this.spqcc[0][0] >> 3) & 31;
								object obj3 = text;
								text = string.Concat(new object[]
								{
									obj3,
									PdfNamedAction.b("融\ue28f꾑꒓뚕ꊗ몙", num),
									num7,
									PdfNamedAction.b("蒍", num)
								});
								num2 = 44;
								continue;
							}
							case 30:
								num2 = 19;
								continue;
							case 31:
								num2 = 47;
								continue;
							case 32:
							{
								int num4;
								if (num4 == 0)
								{
									num2 = 31;
									continue;
								}
								goto IL_0672;
							}
							case 33:
								goto IL_082E;
							case 34:
							{
								int num8 = (this.spqcc[0][0] >> 11) & 31;
								double num9 = (double)((-1f - (float)(this.spqcc[0][0] & 2047) / 2048f) / (float)(-1 << num8));
								object obj4 = text;
								text = string.Concat(new object[]
								{
									obj4,
									PdfNamedAction.b("融\ue28f꾑꒓뚕ꊗ몙", num),
									num8,
									PdfNamedAction.b("꺍뾏늑", num),
									num9,
									PdfNamedAction.b("蒍", num)
								});
								num2 = 6;
								continue;
							}
							case 35:
							{
								int num3;
								int num8 = (this.spqcc[num3][num6] >> 11) & 31;
								double num9 = (double)((-1f - (float)(this.spqcc[num3][num6] & 2047) / 2048f) / (float)(-1 << num8));
								object obj5 = text;
								text = string.Concat(new object[]
								{
									obj5,
									PdfNamedAction.b("融\ue28f꾑", num),
									num3,
									PdfNamedAction.b("ꊍ\ue38f꾑", num),
									num6,
									PdfNamedAction.b("꺍ꪏ늑", num),
									num8,
									PdfNamedAction.b("꺍뾏늑", num),
									num9,
									PdfNamedAction.b("蒍", num)
								});
								num2 = 1;
								continue;
							}
							case 36:
							{
								int num4;
								if (num5 >= this.spqcc[num4].Length)
								{
									num2 = 22;
									continue;
								}
								num2 = 32;
								continue;
							}
							case 37:
								goto IL_028B;
							case 38:
								goto IL_02F7;
							case 39:
								goto IL_01BF;
							case 40:
							{
								int num3;
								if (num6 >= this.spqcc[num3].Length)
								{
									num2 = 45;
									continue;
								}
								num2 = 16;
								continue;
							}
							case 41:
								goto IL_0798;
							case 42:
							{
								int num3;
								if (num3 >= this.spqcc.Length)
								{
									num2 = 9;
									continue;
								}
								num6 = 0;
								num2 = 37;
								continue;
							}
							case 43:
								text += PdfNamedAction.b("\udd8d\uf38f\uf391\uf893\uf795\uea97몙鍊\ue69d킟춡톣좥첧쾩좫꒭", num);
								num2 = 14;
								continue;
							case 44:
								goto IL_0798;
							case 45:
							{
								int num3;
								num3++;
								num2 = 38;
								continue;
							}
							case 46:
								num2 = 13;
								continue;
							case 47:
								if (num5 == 0)
								{
									num2 = 29;
									continue;
								}
								goto IL_0672;
							}
							break;
							IL_0184:
							if (quantType == 0)
							{
								num2 = 28;
								continue;
							}
							num2 = 7;
							continue;
							IL_01BF:
							num2 = 10;
							continue;
							IL_028B:
							num2 = 40;
							continue;
							IL_02E3:
							num6++;
							num2 = 0;
							continue;
							IL_02F7:
							num2 = 42;
							continue;
							IL_036B:
							object obj6 = text;
							text = string.Concat(new object[]
							{
								obj6,
								PdfNamedAction.b("꺍힏\ue791\uf593\ue495ﲗ몙ﺛ\uf79d풟톡蒣蚥袧誩貫钭邯", num),
								this.NumGuardBits,
								PdfNamedAction.b("蒍", num)
							});
							num2 = 18;
							continue;
							IL_0672:
							num2 = 15;
							continue;
							IL_0751:
							num2 = 5;
							continue;
							IL_0798:
							num5++;
							num2 = 12;
							continue;
							IL_07AC:
							num2 = 36;
						}
					}
					IL_031E:
					IL_082E:
					return text + PdfNamedAction.b("蒍", num);
				}
				}
			}

			// Token: 0x04005C4F RID: 23631
			private string \u2593\u008E\u00AF\u008A;

			// Token: 0x04005C50 RID: 23632
			private HeaderInfo ᜀ;

			// Token: 0x04005C51 RID: 23633
			public int lqcc;

			// Token: 0x04005C52 RID: 23634
			public int cqcc;

			// Token: 0x04005C53 RID: 23635
			public int sqcc;

			// Token: 0x04005C54 RID: 23636
			private byte[] \u25D8\u0095\u0090\u0091;

			// Token: 0x04005C55 RID: 23637
			public int[][] spqcc;

			// Token: 0x04005C56 RID: 23638
			private int ᜁ = -1;

			// Token: 0x04005C57 RID: 23639
			private long \u25D9\u00AC\u0081\u00A8;

			// Token: 0x04005C58 RID: 23640
			private byte \u2609\u0086\u00A0\u0094;

			// Token: 0x04005C59 RID: 23641
			private int ᜂ = -1;
		}

		// Token: 0x02000ECA RID: 3786
		public class POC
		{
			// Token: 0x06006EB7 RID: 28343 RVA: 0x0059C8B0 File Offset: 0x0059B8B0
			public POC(HeaderInfo enclosingInstance)
			{
				this.ᜀ(enclosingInstance);
			}

			// Token: 0x06006EB8 RID: 28344 RVA: 0x0059C8CC File Offset: 0x0059B8CC
			private void ᜀ(HeaderInfo A_0)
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
				this.ᜀ = A_0;
			}

			// Token: 0x17000A3A RID: 2618
			// (get) Token: 0x06006EB9 RID: 28345 RVA: 0x0059C910 File Offset: 0x0059B910
			public HeaderInfo Enclosing_Instance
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
					return this.ᜀ;
				}
			}

			// Token: 0x06006EBA RID: 28346 RVA: 0x0059C954 File Offset: 0x0059B954
			public override string ToString()
			{
				int num = 14;
				switch (0)
				{
				default:
				{
					string text;
					for (;;)
					{
						text = PdfNamedAction.b("蚋꺍붏뾑릓뚕좗햙\udf9b뺝袟", num) + this.lpoc + PdfNamedAction.b("겋\uec8d\ue98f\ue691\uf193\ue595놗몙놛뎝趟ꢡ", num);
						text += PdfNamedAction.b("겋춍\uf88f\uf591쮓ﾕﲗ\ue299벛첝\uf39f튡쮣얥袧\ue9a9ﾫ\udead\udfaf톱钳蝹\ue1b7ﾹ첻톽ꎿ\ue2c1雃菅룇ꗉ꿋\ueecd鏏韑ꓓ맕믗龎賛껝迟臡\ueee3", num);
						int num2 = 0;
						int num3 = 0;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								goto IL_024E;
							case 1:
								goto IL_00F9;
							case 2:
								goto IL_0274;
							case 3:
								goto IL_00F9;
							case 4:
								num3 = 3;
								continue;
							case 5:
								goto IL_00F9;
							case 6:
								if (true)
								{
								}
								goto IL_00F9;
							case 7:
								goto IL_0109;
							case 8:
							{
								int num4;
								switch (num4)
								{
								case 0:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0109;
									default:
										if (false)
										{
										}
										text += PdfNamedAction.b("겋꺍\udc8f쮑쮓쒕\udd97즙쎛\udd9d\uef9f\uefa1\uf4a3殮\uf8a7\ue5a9ﾫ\uf1ad\ue0af\ue0b1\ufbb3\uf1b5늷", num);
										num3 = 5;
										continue;
									}
									break;
								case 1:
									text += PdfNamedAction.b("겋꺍슏힑잓즕풗쎙쎛\udd9d\uef9f\uefa1\uf4a3殮\uf8a7\ue5a9ﾫ\uf1ad\ue0af\ue0b1\ufbb3\uf1b5늷", num);
									num3 = 6;
									continue;
								case 2:
									text += PdfNamedAction.b("겋꺍슏힑잓즕좗햙쾛솝\ue39f\ueda1\ue9a3\uf6a5\uf7a7\ue6a9\uf5ab\uf1ad\ue0af\ue0b1\ufbb3\uf1b5늷", num);
									num3 = 1;
									continue;
								case 3:
									text += PdfNamedAction.b("겋꺍삏\udd91잓즕\udb97햙톛캝ﾟ\uf0a1\ue1a3\uf5a5\uf7a7\ue6a9\uf5ab\uf1ad\ue0af\ue0b1\ufbb3\uf1b5늷", num);
									num3 = 9;
									continue;
								case 4:
									text += PdfNamedAction.b("겋꺍펏\udd91\ud993욕잗쪙펛춝ﾟ\uf0a1\ue1a3\uf5a5\uf7a7\ue6a9\uf5ab\uf1ad\ue0af\ue0b1\ufbb3\uf1b5늷", num);
									num3 = 11;
									continue;
								default:
									num3 = 4;
									continue;
								}
								break;
							}
							case 9:
								goto IL_00F9;
							case 10:
							{
								if (num2 >= this.rspoc.Length)
								{
									num3 = 2;
									continue;
								}
								object obj = text;
								text = string.Concat(new object[]
								{
									obj,
									PdfNamedAction.b("겋꺍낏", num),
									num2,
									PdfNamedAction.b("겋꺍낏늑뒓뚕", num),
									this.rspoc[num2],
									PdfNamedAction.b("겋꺍낏늑뒓", num),
									this.cspoc[num2],
									PdfNamedAction.b("겋꺍낏늑뒓", num),
									this.lyepoc[num2],
									PdfNamedAction.b("겋꺍낏늑뒓뚕", num),
									this.repoc[num2],
									PdfNamedAction.b("겋꺍낏늑뒓", num),
									this.cepoc[num2]
								});
								int num4 = this.ppoc[num2];
								num3 = 8;
								continue;
							}
							case 11:
								goto IL_00F9;
							}
							break;
							IL_00F9:
							num2++;
							num3 = 7;
							continue;
							IL_024E:
							num3 = 10;
							continue;
							IL_0109:
							goto IL_024E;
						}
					}
					IL_0274:
					return text + PdfNamedAction.b("蚋", num);
				}
				}
			}

			// Token: 0x04005C5A RID: 23642
			private float \u25D8\u0087\u00AB\u0086;

			// Token: 0x04005C5B RID: 23643
			private HeaderInfo ᜀ;

			// Token: 0x04005C5C RID: 23644
			public int lpoc;

			// Token: 0x04005C5D RID: 23645
			public int[] rspoc;

			// Token: 0x04005C5E RID: 23646
			private float[] \u2609\u009C\u00A5\u00A8;

			// Token: 0x04005C5F RID: 23647
			public int[] cspoc;

			// Token: 0x04005C60 RID: 23648
			public int[] lyepoc;

			// Token: 0x04005C61 RID: 23649
			public int[] repoc;

			// Token: 0x04005C62 RID: 23650
			public int[] cepoc;

			// Token: 0x04005C63 RID: 23651
			private bool \u2460\u007F\u0092\u00A4;

			// Token: 0x04005C64 RID: 23652
			private string[] \u2609\u00AF\u0090\u009D;

			// Token: 0x04005C65 RID: 23653
			public int[] ppoc;
		}

		// Token: 0x02000ECB RID: 3787
		public class CRG
		{
			// Token: 0x06006EBB RID: 28347 RVA: 0x0059CC68 File Offset: 0x0059BC68
			public CRG(HeaderInfo enclosingInstance)
			{
				this.ᜀ(enclosingInstance);
			}

			// Token: 0x06006EBC RID: 28348 RVA: 0x0059CC84 File Offset: 0x0059BC84
			private void ᜀ(HeaderInfo A_0)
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
				this.ᜀ = A_0;
			}

			// Token: 0x17000A3B RID: 2619
			// (get) Token: 0x06006EBD RID: 28349 RVA: 0x0059CCC8 File Offset: 0x0059BCC8
			public HeaderInfo Enclosing_Instance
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
					return this.ᜀ;
				}
			}

			// Token: 0x06006EBE RID: 28350 RVA: 0x0059CD0C File Offset: 0x0059BD0C
			public override string ToString()
			{
				int num = 6;
				switch (0)
				{
				default:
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
						break;
					}
					string text;
					for (;;)
					{
						text = PdfNamedAction.b("躃ꚅꖇ\ua789ꆋ꺍펏삑펓뚕낗", num) + this.lcrg + PdfNamedAction.b("ꒃ\ue485\uf187ﺉ\ue98bﶍ릏늑릓뮕떗邙", num);
						int num2 = 0;
						int num3 = 2;
						for (;;)
						{
							switch (num3)
							{
							case 0:
							{
								if (num2 >= this.xcrg.Length)
								{
									num3 = 1;
									continue;
								}
								if (true)
								{
								}
								object obj = text;
								text = string.Concat(new object[]
								{
									obj,
									PdfNamedAction.b("ꒃ얅\ue787\ue789ﲋ\ue18dﺏ\uf791望\ue295뢗", num),
									num2,
									PdfNamedAction.b("ꒃ\ue985\uee87\uec89ﾋ\ueb8d\ue48f늑꺓뚕", num),
									this.xcrg[num2],
									PdfNamedAction.b("ꢃ", num),
									this.ycrg[num2],
									PdfNamedAction.b("躃", num)
								});
								num2++;
								num3 = 3;
								continue;
							}
							case 1:
								goto IL_00AD;
							case 2:
								goto IL_0086;
							case 3:
								goto IL_0086;
							}
							break;
							IL_0086:
							num3 = 0;
						}
					}
					IL_00AD:
					return text + PdfNamedAction.b("躃", num);
				}
				}
			}

			// Token: 0x04005C66 RID: 23654
			private HeaderInfo ᜀ;

			// Token: 0x04005C67 RID: 23655
			private float[] \u2609\u0093\u008F\u008A;

			// Token: 0x04005C68 RID: 23656
			private byte[] \u2609\u0082\u0097\u008C;

			// Token: 0x04005C69 RID: 23657
			private string \u2460\u009B\u0094\u0093;

			// Token: 0x04005C6A RID: 23658
			public int lcrg;

			// Token: 0x04005C6B RID: 23659
			private float \u2460\u0099\u0092\u0088;

			// Token: 0x04005C6C RID: 23660
			public int[] xcrg;

			// Token: 0x04005C6D RID: 23661
			public int[] ycrg;
		}

		// Token: 0x02000ECC RID: 3788
		public class COM
		{
			// Token: 0x06006EBF RID: 28351 RVA: 0x0059CE80 File Offset: 0x0059BE80
			public COM(HeaderInfo enclosingInstance)
			{
				this.ᜀ(enclosingInstance);
			}

			// Token: 0x06006EC0 RID: 28352 RVA: 0x0059CE9C File Offset: 0x0059BE9C
			private void ᜀ(HeaderInfo A_0)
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
				this.ᜀ = A_0;
			}

			// Token: 0x17000A3C RID: 2620
			// (get) Token: 0x06006EC1 RID: 28353 RVA: 0x0059CEE0 File Offset: 0x0059BEE0
			public HeaderInfo Enclosing_Instance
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
					return this.ᜀ;
				}
			}

			// Token: 0x06006EC2 RID: 28354 RVA: 0x0059CF24 File Offset: 0x0059BF24
			public override string ToString()
			{
				int num = 19;
				string text;
				for (;;)
				{
					IL_0049:
					text = PdfNamedAction.b("鮐뎒뢔몖뒘뮚\ude9c킞\ueca0莢趤", num) + this.lcom + PdfNamedAction.b("놐\uf192\uec94\ue396ﲘ\ue89a뒜뾞負躢袤궦", num);
					int num2 = 5;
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
								text += PdfNamedAction.b("놐솒\uf094\uf096\uf098\ue89a\ue99c\ued9e삠힢첤좦잨讪鞬辮\uf6b0횲\udbb4튶쮸\udaba톼龾듀냂ꃄ\ue7c6\ue1c8꧊\ua4ccꇎ냐ꇒ곔\uf7d6꿘뫚뇜꫞蓠郢쳤\uede6", num);
								num2 = 6;
								continue;
							case 1:
								goto IL_00E9;
							case 2:
								if (this.rcom == 1)
								{
									num2 = 3;
									continue;
								}
								text += PdfNamedAction.b("놐솒\uf094\uf096\uf098\ue89a\ue99c\ued9e삠힢첤좦잨讪鞬辮\ue4b0\uddb2\udeb4\ud9b6횸첺펼떾", num);
								num2 = 4;
								continue;
							case 3:
								text += PdfNamedAction.b("놐솒\uf094\uf096\uf098\ue89a\ue99c\ued9e삠힢첤좦잨讪鞬辮\uf6b0횲\udbb4튶쮸\udaba톼龾듀냂ꃄ\ue7c6\ue1c8苊黌\uefce\ue9d0\uebd2\ue0d4\ueed6\uf4d8\ueada\ue8dc\ue5de탠\udae2\udce4\udee6짨쏪ꇬ軮藰髲鯴\udef6\ud9f8跺鳼鏾琀昂瘄⸆\u0308", num);
								text = text + PdfNamedAction.b("놐잒\uf094\uef96\ued98뮚붜뾞膠莢薤螦覨讪鞬辮", num) + Encoding.ASCII.GetString(this.ccom) + PdfNamedAction.b("鮐", num);
								num2 = 1;
								continue;
							case 4:
								goto IL_0160;
							case 5:
								if (this.rcom == 0)
								{
									num2 = 0;
									continue;
								}
								goto IL_00F5;
							case 6:
								goto IL_0136;
							}
							goto IL_0049;
						}
						IL_00F5:
						num2 = 2;
					}
				}
				IL_00E9:
				goto IL_0162;
				IL_0136:
				if (true)
				{
				}
				IL_0160:
				IL_0162:
				return text + PdfNamedAction.b("鮐", num);
			}

			// Token: 0x04005C6E RID: 23662
			private byte \u2460\u0086\u009D\u0083;

			// Token: 0x04005C6F RID: 23663
			private HeaderInfo ᜀ;

			// Token: 0x04005C70 RID: 23664
			private long[] \u2460\u00A3\u0083\u008C;

			// Token: 0x04005C71 RID: 23665
			public int lcom;

			// Token: 0x04005C72 RID: 23666
			private bool \u2460\u008D\u00AC\u0093;

			// Token: 0x04005C73 RID: 23667
			public int rcom;

			// Token: 0x04005C74 RID: 23668
			public byte[] ccom;
		}
	}
}
