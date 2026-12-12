using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Functions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.ColorSpace
{
	/// <summary>
	/// Represents a separation colorspace
	/// </summary>
	// Token: 0x02000E1A RID: 3610
	public class PdfSeparationColorSpace : PdfColorSpaces, sprℓ
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006B48 RID: 27464 RVA: 0x0056D680 File Offset: 0x0056C680
		public PdfSeparationColorSpace()
		{
			int num = 19;
			this.ᜂ = new sprᩏ();
			this.ᜃ = new PdfDeviceColorSpace(PdfColorSpace.CMYK);
			base..ctor();
			this.ᜂ.ᜀ(true);
			this.ᜂ.ᜁ(PdfNamedAction.b("힐朗璉\ue396ﲘ\ue99a", num), new spr\u2017(PdfNamedAction.b("힐ﾒ\uf494\ue396ﲘ\udf9a\uf89cﲞ캠잢삤", num)));
			this.ᜂ.ᜁ(new sprỨ(this.ᜀ));
			this.ᜁ();
		}

		/// <summary>
		/// Gets or sets the alternate color spaces.
		/// </summary>
		/// <value>The alternate color space to be used when the destination device does not support separation colorspace.</value>
		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x06006B49 RID: 27465 RVA: 0x0056D708 File Offset: 0x0056C708
		// (set) Token: 0x06006B4A RID: 27466 RVA: 0x0056D74C File Offset: 0x0056C74C
		public PdfColorSpaces AlternateColorSpaces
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
			set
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
				this.ᜃ = value;
				this.ᜁ();
			}
		}

		/// <summary>
		/// Gets or sets the colorant represented by this separation colorspace. 
		/// </summary>
		/// <value>The name of the colorant.</value>
		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x06006B4B RID: 27467 RVA: 0x0056D794 File Offset: 0x0056C794
		// (set) Token: 0x06006B4C RID: 27468 RVA: 0x0056D7D8 File Offset: 0x0056C7D8
		public string Colorant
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
			set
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
				this.ᜀ = value;
				this.ᜁ();
			}
		}

		/// <summary>
		/// Gets or sets the tint transform function for the this colorspace. 
		/// </summary>
		/// <value>Tint transform function for the colorspace.</value>
		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x06006B4D RID: 27469 RVA: 0x0056D820 File Offset: 0x0056C820
		// (set) Token: 0x06006B4E RID: 27470 RVA: 0x0056D864 File Offset: 0x0056C864
		public PdfFunction TintTransform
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
			set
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
				this.ᜁ = value;
				this.ᜁ();
			}
		}

		/// <summary>
		/// Get the profile data.
		/// </summary>
		/// <returns>The profile data</returns>
		// Token: 0x06006B4F RID: 27471 RVA: 0x0056D8AC File Offset: 0x0056C8AC
		public byte[] GetProfileData()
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
			return new byte[0];
		}

		// Token: 0x06006B50 RID: 27472 RVA: 0x0056D8F0 File Offset: 0x0056C8F0
		protected void Save()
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
			byte[] profileData = this.GetProfileData();
			this.ᜂ.ᜋ();
			this.ᜂ.ᜆ().Write(profileData, 0, profileData.Length);
		}

		// Token: 0x06006B51 RID: 27473 RVA: 0x0056D954 File Offset: 0x0056C954
		private void ᜁ()
		{
			lock (PdfColorSpaces.s_syncObject)
			{
				for (;;)
				{
					spr\u24C6 spr_u24C = PdfNewDocument.Cache.ᜃ(this);
					spr\u23E2 spr_u23E = null;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (spr_u24C != null)
							{
								spr_u23E = spr_u24C.ᜀ();
								num = 1;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00A5;
							default:
								if (false)
								{
								}
								num = 3;
								continue;
							}
							break;
						case 1:
							if (true)
							{
							}
							goto IL_0093;
						case 2:
							goto IL_0093;
						case 3:
							spr_u23E = this.ᜀ();
							num = 2;
							continue;
						case 4:
							goto IL_00A5;
						}
						break;
						IL_0093:
						((spr\u24C6)this).ᜀ(spr_u23E);
						num = 4;
					}
				}
				IL_00A5:;
			}
		}

		// Token: 0x06006B52 RID: 27474 RVA: 0x0056DA2C File Offset: 0x0056CA2C
		private new spr\u2077 ᜀ()
		{
			int num = 14;
			switch (0)
			{
			default:
			{
				spr\u2077 spr_u;
				for (;;)
				{
					spr_u = new spr\u2077();
					int num2 = 13;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.ᜃ is PdfDeviceColorSpace)
							{
								num2 = 62;
								continue;
							}
							goto IL_0A51;
						case 1:
							goto IL_0A51;
						case 2:
						{
							string text;
							if (text == PdfNamedAction.b("\ude8b즍튏", num))
							{
								num2 = 3;
								continue;
							}
							num2 = 51;
							continue;
						}
						case 3:
						{
							spr\u2017 spr_u2 = new spr\u2017(PdfNamedAction.b("좋\ueb8d\ue68fﮑ\uf793\uf395쪗\udd99\ude9b", num));
							spr_u.ᜃ(spr_u2);
							num2 = 35;
							continue;
						}
						case 4:
						{
							PdfExponentialInterpolationFunction pdfExponentialInterpolationFunction = this.ᜁ as PdfExponentialInterpolationFunction;
							pdfExponentialInterpolationFunction.Dictionary.ᜁ(PdfNamedAction.b("쪋ﮍﺏ\uf191\ue093ﾕ\uf797\uf499좛\ue79d킟잡", num), new spr\u22BC(2));
							pdfExponentialInterpolationFunction.Dictionary.ᜁ(PdfNamedAction.b("쾋뺍", num), new spr\u2077(pdfExponentialInterpolationFunction.C0));
							num2 = 47;
							continue;
						}
						case 5:
						{
							string text2;
							if (text2 == PdfNamedAction.b("\ude8b즍튏", num))
							{
								if (true)
								{
								}
								num2 = 22;
								continue;
							}
							goto IL_0AA6;
						}
						case 6:
						{
							PdfExponentialInterpolationFunction pdfExponentialInterpolationFunction2;
							pdfExponentialInterpolationFunction2.Dictionary.ᜁ(PdfNamedAction.b("슋", num), new spr\u22BC(1));
							spr\u1736 spr_u3 = new spr\u1736(pdfExponentialInterpolationFunction2);
							spr_u.ᜃ(spr_u3);
							num2 = 8;
							continue;
						}
						case 7:
						{
							string text2;
							if (text2 == PdfNamedAction.b("쮋ﲍ\uf18f\ueb91잓\uf595聯\uf699鍊", num))
							{
								num2 = 49;
								continue;
							}
							return spr_u;
						}
						case 8:
							goto IL_0200;
						case 9:
							goto IL_0A51;
						case 10:
						{
							PdfExponentialInterpolationFunction pdfExponentialInterpolationFunction3;
							if (pdfExponentialInterpolationFunction3.C1.Length == 3)
							{
								num2 = 56;
								continue;
							}
							goto IL_0973;
						}
						case 11:
							goto IL_0ADD;
						case 12:
						{
							PdfExponentialInterpolationFunction pdfExponentialInterpolationFunction4;
							pdfExponentialInterpolationFunction4.Dictionary.ᜁ(PdfNamedAction.b("슋", num), new spr\u22BC(1));
							spr\u1736 spr_u4 = new spr\u1736(pdfExponentialInterpolationFunction4);
							spr_u.ᜃ(spr_u4);
							num2 = 46;
							continue;
						}
						case 13:
							if (spr_u != null)
							{
								num2 = 34;
								continue;
							}
							return spr_u;
						case 14:
						{
							PdfExponentialInterpolationFunction pdfExponentialInterpolationFunction5;
							pdfExponentialInterpolationFunction5.Dictionary.ᜁ(PdfNamedAction.b("슋", num), new spr\u22BC(1));
							spr\u1736 spr_u5 = new spr\u1736(pdfExponentialInterpolationFunction5);
							spr_u.ᜃ(spr_u5);
							num2 = 66;
							continue;
						}
						case 15:
						{
							PdfExponentialInterpolationFunction pdfExponentialInterpolationFunction;
							pdfExponentialInterpolationFunction.Dictionary.ᜁ(PdfNamedAction.b("슋", num), new spr\u22BC(1));
							spr\u1736 spr_u6 = new spr\u1736(pdfExponentialInterpolationFunction);
							spr_u.ᜃ(spr_u6);
							num2 = 16;
							continue;
						}
						case 16:
							goto IL_04AD;
						case 17:
							goto IL_0A51;
						case 18:
							goto IL_0A51;
						case 19:
							if (this.ᜃ is PdfCalGrayColorSpace)
							{
								num2 = 61;
								continue;
							}
							num2 = 57;
							continue;
						case 20:
						{
							spr\u2017 spr_u7 = new spr\u2017(this.ᜀ);
							spr_u.ᜃ(spr_u7);
							num2 = 11;
							continue;
						}
						case 21:
						{
							spr\u2017 spr_u8 = new spr\u2017(PdfNamedAction.b("좋\ueb8d\ue68fﮑ\uf793\uf395\udf97\ue899ﶛ\ue79d", num));
							spr_u.ᜃ(spr_u8);
							num2 = 18;
							continue;
						}
						case 22:
						{
							PdfExponentialInterpolationFunction pdfExponentialInterpolationFunction3 = this.ᜁ as PdfExponentialInterpolationFunction;
							pdfExponentialInterpolationFunction3.Dictionary.ᜁ(PdfNamedAction.b("쪋ﮍﺏ\uf191\ue093ﾕ\uf797\uf499좛\ue79d킟잡", num), new spr\u22BC(2));
							pdfExponentialInterpolationFunction3.Dictionary.ᜁ(PdfNamedAction.b("좋\ue18dﶏ\uf391ﶓ\uf895", num), new spr\u2077(new double[] { 0.0, 1.0 }));
							pdfExponentialInterpolationFunction3.Dictionary.ᜁ(PdfNamedAction.b("\ude8b\uef8dﺏ\uf591\uf193", num), new spr\u2077(new double[] { 0.0, 1.0, 0.0, 1.0, 0.0, 1.0 }));
							spr\u1C3E spr_u1C3E = pdfExponentialInterpolationFunction3.Dictionary;
							string text3 = PdfNamedAction.b("쾋뺍", num);
							double[] array = new double[3];
							spr_u1C3E.ᜁ(text3, new spr\u2077(array));
							num2 = 10;
							continue;
						}
						case 23:
						{
							PdfExponentialInterpolationFunction pdfExponentialInterpolationFunction;
							pdfExponentialInterpolationFunction.Dictionary.ᜁ(PdfNamedAction.b("쾋뾍", num), new spr\u2077(pdfExponentialInterpolationFunction.C1));
							num2 = 15;
							continue;
						}
						case 24:
						{
							PdfExponentialInterpolationFunction pdfExponentialInterpolationFunction5 = this.ᜁ as PdfExponentialInterpolationFunction;
							pdfExponentialInterpolationFunction5.Dictionary.ᜁ(PdfNamedAction.b("쪋ﮍﺏ\uf191\ue093ﾕ\uf797\uf499좛\ue79d킟잡", num), new spr\u22BC(2));
							pdfExponentialInterpolationFunction5.Dictionary.ᜁ(PdfNamedAction.b("좋\ue18dﶏ\uf391ﶓ\uf895", num), new spr\u2077(new double[] { 0.0, 1.0 }));
							pdfExponentialInterpolationFunction5.Dictionary.ᜁ(PdfNamedAction.b("\ude8b\uef8dﺏ\uf591\uf193", num), new spr\u2077(new double[] { 0.0, 100.0, 0.0, 100.0, 0.0, 100.0 }));
							spr\u1C3E spr_u1C3E2 = pdfExponentialInterpolationFunction5.Dictionary;
							string text4 = PdfNamedAction.b("쾋뺍", num);
							double[] array2 = new double[3];
							spr_u1C3E2.ᜁ(text4, new spr\u2077(array2));
							num2 = 54;
							continue;
						}
						case 25:
						{
							PdfExponentialInterpolationFunction pdfExponentialInterpolationFunction4;
							if (pdfExponentialInterpolationFunction4.C1.Length == 1)
							{
								num2 = 26;
								continue;
							}
							goto IL_0A4B;
						}
						case 26:
						{
							PdfExponentialInterpolationFunction pdfExponentialInterpolationFunction4;
							pdfExponentialInterpolationFunction4.Dictionary.ᜁ(PdfNamedAction.b("쾋뾍", num), new spr\u2077(pdfExponentialInterpolationFunction4.C1));
							num2 = 12;
							continue;
						}
						case 27:
							return spr_u;
						case 28:
						{
							PdfExponentialInterpolationFunction pdfExponentialInterpolationFunction6;
							pdfExponentialInterpolationFunction6.Dictionary.ᜁ(PdfNamedAction.b("쾋뾍", num), new spr\u2077(pdfExponentialInterpolationFunction6.C1));
							num2 = 41;
							continue;
						}
						case 29:
						{
							PdfExponentialInterpolationFunction pdfExponentialInterpolationFunction2;
							if (pdfExponentialInterpolationFunction2.C1.Length == 3)
							{
								num2 = 44;
								continue;
							}
							goto IL_090C;
						}
						case 30:
							num2 = 19;
							continue;
						case 31:
							goto IL_068D;
						case 32:
							if (this.ᜃ is PdfLabColorSpace)
							{
								num2 = 24;
								continue;
							}
							num2 = 39;
							continue;
						case 33:
							if (this.ᜃ is PdfCalGrayColorSpace)
							{
								num2 = 64;
								continue;
							}
							num2 = 42;
							continue;
						case 34:
						{
							spr\u2017 spr_u9 = new spr\u2017(PdfNamedAction.b("\udf8b\ueb8d\ue08f\uf391\ue693\uf795\uec97\uf399\uf39b\uf09d", num));
							spr_u.ᜃ(spr_u9);
							num2 = 40;
							continue;
						}
						case 35:
							goto IL_0A51;
						case 36:
							goto IL_0ADD;
						case 37:
						{
							PdfExponentialInterpolationFunction pdfExponentialInterpolationFunction5;
							pdfExponentialInterpolationFunction5.Dictionary.ᜁ(PdfNamedAction.b("쾋뾍", num), new spr\u2077(pdfExponentialInterpolationFunction5.C1));
							num2 = 14;
							continue;
						}
						case 38:
						{
							if (this.ᜁ != null)
							{
								num2 = 58;
								continue;
							}
							float[] array3 = new float[] { 0f, 1f };
							float[] array4 = new float[] { 0f, 1f, 0f, 1f, 0f, 1f, 0f, 1f };
							this.ᜂ.ᜁ(PdfNamedAction.b("쪋ﮍﺏ\uf191\ue093ﾕ\uf797\uf499좛\ue79d킟잡", num), new spr\u22BC(4));
							this.ᜂ.ᜁ(PdfNamedAction.b("좋\ue18dﶏ\uf391ﶓ\uf895", num), new spr\u2077(array3));
							this.ᜂ.ᜁ(PdfNamedAction.b("\ude8b\uef8dﺏ\uf591\uf193", num), new spr\u2077(array4));
							num2 = 27;
							continue;
						}
						case 39:
							if (this.ᜃ is PdfDeviceColorSpace)
							{
								num2 = 63;
								continue;
							}
							return spr_u;
						case 40:
						{
							if (this.ᜀ != null)
							{
								num2 = 20;
								continue;
							}
							spr\u2017 spr_u10 = new spr\u2017(PdfNamedAction.b("춋\ue28dﲏ", num));
							spr_u.ᜃ(spr_u10);
							num2 = 36;
							continue;
						}
						case 41:
						{
							PdfExponentialInterpolationFunction pdfExponentialInterpolationFunction6;
							pdfExponentialInterpolationFunction6.Dictionary.ᜁ(PdfNamedAction.b("슋", num), new spr\u22BC(1));
							spr\u1736 spr_u11 = new spr\u1736(pdfExponentialInterpolationFunction6);
							spr_u.ᜃ(spr_u11);
							num2 = 45;
							continue;
						}
						case 42:
							if (this.ᜃ is PdfCalRGBColorSpace)
							{
								num2 = 55;
								continue;
							}
							num2 = 32;
							continue;
						case 43:
						{
							string text;
							if (text == PdfNamedAction.b("쮋ﲍ\uf18f\ueb91잓\uf595聯\uf699鍊", num))
							{
								num2 = 21;
								continue;
							}
							goto IL_0A51;
						}
						case 44:
						{
							PdfExponentialInterpolationFunction pdfExponentialInterpolationFunction2;
							pdfExponentialInterpolationFunction2.Dictionary.ᜁ(PdfNamedAction.b("쾋뾍", num), new spr\u2077(pdfExponentialInterpolationFunction2.C1));
							num2 = 6;
							continue;
						}
						case 45:
							goto IL_09B6;
						case 46:
							goto IL_04EF;
						case 47:
						{
							PdfExponentialInterpolationFunction pdfExponentialInterpolationFunction;
							if (pdfExponentialInterpolationFunction.C1.Length == 4)
							{
								num2 = 23;
								continue;
							}
							goto IL_0D02;
						}
						case 48:
						{
							new spr\u2017(PdfNamedAction.b("삋\uef8d\uf28f", num));
							spr\u1736 spr_u12 = new spr\u1736(this.ᜃ);
							spr_u.ᜃ(spr_u12);
							num2 = 68;
							continue;
						}
						case 49:
						{
							PdfExponentialInterpolationFunction pdfExponentialInterpolationFunction4 = this.ᜁ as PdfExponentialInterpolationFunction;
							pdfExponentialInterpolationFunction4.Dictionary.ᜁ(PdfNamedAction.b("쪋ﮍﺏ\uf191\ue093ﾕ\uf797\uf499좛\ue79d킟잡", num), new spr\u22BC(2));
							pdfExponentialInterpolationFunction4.Dictionary.ᜁ(PdfNamedAction.b("좋\ue18dﶏ\uf391ﶓ\uf895", num), new spr\u2077(new double[] { 0.0, 1.0 }));
							pdfExponentialInterpolationFunction4.Dictionary.ᜁ(PdfNamedAction.b("\ude8b\uef8dﺏ\uf591\uf193", num), new spr\u2077(new double[] { 0.0, 1.0 }));
							spr\u1C3E spr_u1C3E3 = pdfExponentialInterpolationFunction4.Dictionary;
							string text5 = PdfNamedAction.b("쾋뺍", num);
							double[] array5 = new double[1];
							spr_u1C3E3.ᜁ(text5, new spr\u2077(array5));
							num2 = 25;
							continue;
						}
						case 50:
						{
							PdfExponentialInterpolationFunction pdfExponentialInterpolationFunction6;
							if (pdfExponentialInterpolationFunction6.C1.Length == 1)
							{
								num2 = 28;
								continue;
							}
							goto IL_096D;
						}
						case 51:
						{
							string text;
							if (text == PdfNamedAction.b("쾋쎍즏\ud991", num))
							{
								num2 = 65;
								continue;
							}
							num2 = 43;
							continue;
						}
						case 52:
							if (this.ᜃ is PdfLabColorSpace)
							{
								num2 = 48;
								continue;
							}
							num2 = 0;
							continue;
						case 53:
							goto IL_0A51;
						case 54:
						{
							PdfExponentialInterpolationFunction pdfExponentialInterpolationFunction5;
							if (pdfExponentialInterpolationFunction5.C1.Length == 3)
							{
								num2 = 37;
								continue;
							}
							goto IL_07AD;
						}
						case 55:
						{
							PdfExponentialInterpolationFunction pdfExponentialInterpolationFunction2 = this.ᜁ as PdfExponentialInterpolationFunction;
							pdfExponentialInterpolationFunction2.Dictionary.ᜁ(PdfNamedAction.b("쪋ﮍﺏ\uf191\ue093ﾕ\uf797\uf499좛\ue79d킟잡", num), new spr\u22BC(2));
							pdfExponentialInterpolationFunction2.Dictionary.ᜁ(PdfNamedAction.b("좋\ue18dﶏ\uf391ﶓ\uf895", num), new spr\u2077(new double[] { 0.0, 1.0 }));
							pdfExponentialInterpolationFunction2.Dictionary.ᜁ(PdfNamedAction.b("\ude8b\uef8dﺏ\uf591\uf193", num), new spr\u2077(new double[] { 0.0, 1.0, 0.0, 1.0, 0.0, 1.0 }));
							spr\u1C3E spr_u1C3E4 = pdfExponentialInterpolationFunction2.Dictionary;
							string text6 = PdfNamedAction.b("쾋뺍", num);
							double[] array6 = new double[3];
							spr_u1C3E4.ᜁ(text6, new spr\u2077(array6));
							num2 = 29;
							continue;
						}
						case 56:
						{
							PdfExponentialInterpolationFunction pdfExponentialInterpolationFunction3;
							pdfExponentialInterpolationFunction3.Dictionary.ᜁ(PdfNamedAction.b("쾋뾍", num), new spr\u2077(pdfExponentialInterpolationFunction3.C1));
							num2 = 60;
							continue;
						}
						case 57:
							if (!(this.ᜃ is PdfCalRGBColorSpace))
							{
								num2 = 52;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0AA6;
							default:
								if (false)
								{
								}
								num2 = 69;
								continue;
							}
							break;
						case 58:
							num2 = 33;
							continue;
						case 59:
						{
							string text2;
							if (text2 == PdfNamedAction.b("쾋쎍즏\ud991", num))
							{
								num2 = 4;
								continue;
							}
							num2 = 7;
							continue;
						}
						case 60:
						{
							PdfExponentialInterpolationFunction pdfExponentialInterpolationFunction3;
							pdfExponentialInterpolationFunction3.Dictionary.ᜁ(PdfNamedAction.b("슋", num), new spr\u22BC(1));
							spr\u1736 spr_u13 = new spr\u1736(pdfExponentialInterpolationFunction3);
							spr_u.ᜃ(spr_u13);
							num2 = 31;
							continue;
						}
						case 61:
						{
							new spr\u2017(PdfNamedAction.b("쾋\uef8dﲏ햑\ue693\uf795\ue197", num));
							spr\u1736 spr_u14 = new spr\u1736(this.ᜃ);
							spr_u.ᜃ(spr_u14);
							num2 = 9;
							continue;
						}
						case 62:
						{
							PdfDeviceColorSpace pdfDeviceColorSpace = this.ᜃ as PdfDeviceColorSpace;
							string text = pdfDeviceColorSpace.DeviceColorSpaceType.ToString();
							num2 = 2;
							continue;
						}
						case 63:
						{
							PdfDeviceColorSpace pdfDeviceColorSpace2 = this.ᜃ as PdfDeviceColorSpace;
							string text2 = pdfDeviceColorSpace2.DeviceColorSpaceType.ToString();
							num2 = 5;
							continue;
						}
						case 64:
						{
							PdfExponentialInterpolationFunction pdfExponentialInterpolationFunction6 = this.ᜁ as PdfExponentialInterpolationFunction;
							pdfExponentialInterpolationFunction6.Dictionary.ᜁ(PdfNamedAction.b("쪋ﮍﺏ\uf191\ue093ﾕ\uf797\uf499좛\ue79d킟잡", num), new spr\u22BC(2));
							pdfExponentialInterpolationFunction6.Dictionary.ᜁ(PdfNamedAction.b("좋\ue18dﶏ\uf391ﶓ\uf895", num), new spr\u2077(new double[] { 0.0, 1.0 }));
							pdfExponentialInterpolationFunction6.Dictionary.ᜁ(PdfNamedAction.b("\ude8b\uef8dﺏ\uf591\uf193", num), new spr\u2077(new double[] { 0.0, 1.0 }));
							spr\u1C3E spr_u1C3E5 = pdfExponentialInterpolationFunction6.Dictionary;
							string text7 = PdfNamedAction.b("쾋뺍", num);
							double[] array7 = new double[1];
							spr_u1C3E5.ᜁ(text7, new spr\u2077(array7));
							num2 = 50;
							continue;
						}
						case 65:
						{
							spr\u2017 spr_u15 = new spr\u2017(PdfNamedAction.b("좋\ueb8d\ue68fﮑ\uf793\uf395\udb97힙얛햝", num));
							spr_u.ᜃ(spr_u15);
							num2 = 53;
							continue;
						}
						case 66:
							return spr_u;
						case 67:
						{
							if (this.ᜃ != null)
							{
								num2 = 30;
								continue;
							}
							spr\u2017 spr_u16 = new spr\u2017(PdfNamedAction.b("좋\ueb8d\ue68fﮑ\uf793\uf395\udb97힙얛햝", num));
							spr_u.ᜃ(spr_u16);
							num2 = 1;
							continue;
						}
						case 68:
							goto IL_0A51;
						case 69:
						{
							new spr\u2017(PdfNamedAction.b("쾋\uef8dﲏ삑펓풕", num));
							spr\u1736 spr_u17 = new spr\u1736(this.ᜃ);
							spr_u.ᜃ(spr_u17);
							num2 = 17;
							continue;
						}
						}
						break;
						IL_0A51:
						num2 = 38;
						continue;
						IL_0AA6:
						num2 = 59;
						continue;
						IL_0ADD:
						num2 = 67;
					}
				}
				IL_0200:
				IL_04AD:
				IL_04EF:
				IL_068D:
				return spr_u;
				IL_07AD:
				throw new ArgumentOutOfRangeException();
				IL_090C:
				throw new ArgumentOutOfRangeException();
				IL_096D:
				throw new ArgumentOutOfRangeException();
				IL_0973:
				throw new ArgumentOutOfRangeException();
				IL_09B6:
				return spr_u;
				IL_0A4B:
				throw new ArgumentOutOfRangeException();
				IL_0D02:
				throw new ArgumentOutOfRangeException();
			}
			}
		}

		// Token: 0x06006B53 RID: 27475 RVA: 0x0056E9AC File Offset: 0x0056D9AC
		private new void ᜀ(object A_0, spr\u2353 A_1)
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
			this.Save();
		}

		// Token: 0x0400553F RID: 21823
		private new string ᜀ;

		// Token: 0x04005540 RID: 21824
		private PdfFunction ᜁ;

		// Token: 0x04005541 RID: 21825
		private sprᩏ ᜂ;

		// Token: 0x04005542 RID: 21826
		private bool[] \u2593\u008D\u00AB\u0083;

		// Token: 0x04005543 RID: 21827
		private PdfColorSpaces ᜃ;
	}
}
