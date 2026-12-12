using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.ColorSpace
{
	/// <summary>
	/// Representing a CalRGB colorspace. 
	/// </summary>
	// Token: 0x02000E15 RID: 3605
	public class PdfCalRGBColorSpace : PdfColorSpaces, sprℓ
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006B24 RID: 27428 RVA: 0x0056C290 File Offset: 0x0056B290
		public PdfCalRGBColorSpace()
		{
			this.ᜁ();
		}

		/// <summary>
		/// Gets or sets the black point. 
		/// </summary>
		/// <value>An array of three numbers [XB YB ZB] specifying the tristimulus value, in the CIE 1931 XYZ space, of the diffuse black point. </value>
		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x06006B25 RID: 27429 RVA: 0x0056C2C0 File Offset: 0x0056B2C0
		// (set) Token: 0x06006B26 RID: 27430 RVA: 0x0056C304 File Offset: 0x0056B304
		public double[] BlackPoint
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
				int num = 11;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 3;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0096;
						}
						break;
					case 3:
						if (value.Length != 3)
						{
							num2 = 1;
							continue;
						}
						goto IL_009E;
					}
					IL_0033:
					if (value != null)
					{
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					goto IL_009E;
					goto IL_0033;
				}
				IL_0096:
				if (false)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("쮈\ue78a\uec8c\uec8e敖쎒杖ﺖ\uf798\uef9a", num), PdfNamedAction.b("쮈\ue78a\uec8c\uec8e敖쎒杖ﺖ\uf798\uef9a붜ﺞ펠톢쒤\udea6覨얪좬쪮햰鎲\ud8b4\ud8b6쮸\udeba鶼쮾\ua9c0ꋂꯄ\ue7c6靖\uebca믌껎뷐ꛒ냔ꓖ\uf7d8", num));
				IL_009E:
				this.ᜁ = value;
				this.ᜁ();
			}
		}

		/// <summary>
		/// Gets or sets the gamma. 
		/// </summary>
		/// <value>An array of three numbers [GR GG GB] specifying the gamma for the red, green, and blue components of the color space. </value>
		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x06006B27 RID: 27431 RVA: 0x0056C3BC File Offset: 0x0056B3BC
		// (set) Token: 0x06006B28 RID: 27432 RVA: 0x0056C400 File Offset: 0x0056B400
		public double[] Gamma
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
				return this.ᜂ;
			}
			set
			{
				int num = 2;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_008E;
						}
						break;
					case 1:
						if (value.Length != 3)
						{
							num2 = 0;
							continue;
						}
						goto IL_009E;
					case 3:
						num2 = 1;
						continue;
					}
					IL_0033:
					if (value != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_009E;
					goto IL_0033;
				}
				IL_008E:
				if (true)
				{
				}
				if (false)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("읿\ue381\ue983\ueb85\ue987", num), PdfNamedAction.b("읿\ue381\ue983\ueb85\ue987ꪉ\ued8bﲍ\ue28f\uf391\ued93뚕\uf697ﾙ鍊瞧肟쾡쮣풥춧誩\ud8ab욭톯\udcb1钳薵颷첹\uddbb튽떿ꟁ럃\ue8c5", num));
				IL_009E:
				this.ᜂ = value;
				this.ᜁ();
			}
		}

		/// <summary>
		/// Gets or sets the colorspace transformation matrix. 
		/// </summary>
		/// <value>An array of nine numbers [XA YA ZA XB YB ZB XC YC ZC] specifying the linear interpretation of the decoded A, B, and C components of the color space with respect to the final XYZ representation.</value>
		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x06006B29 RID: 27433 RVA: 0x0056C4B8 File Offset: 0x0056B4B8
		// (set) Token: 0x06006B2A RID: 27434 RVA: 0x0056C4FC File Offset: 0x0056B4FC
		public double[] Matrix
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
				int num = 2;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						num2 = 3;
						continue;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0097;
						}
						break;
					case 3:
						if (value.Length != 9)
						{
							num2 = 2;
							continue;
						}
						goto IL_009F;
					}
					IL_0033:
					if (value != null)
					{
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					goto IL_009F;
					goto IL_0033;
				}
				IL_0097:
				if (false)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("쵿\ue381\uf083\uf485\ue187\uf289", num), PdfNamedAction.b("쵿\ue381\uf083\uf485\ue187\uf289겋\uef8d\ue28f\ue091\uf593\uef95뢗\uf499鍊ﮝ쒟芡즣즥\udaa7쾩貫\udaad\ud8af펱\udab3隵膷骹쪻\udfbd겿럁ꇃ뗅\ue6c7", num));
				IL_009F:
				this.ᜃ = value;
				this.ᜁ();
			}
		}

		/// <summary>
		/// Gets or sets the white point.
		/// </summary>
		/// <value>An array of three numbers [XW YW ZW] specifying the tristimulus value, in the CIE 1931 XYZ space, of the diffuse white point.</value>
		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x06006B2B RID: 27435 RVA: 0x0056C5B8 File Offset: 0x0056B5B8
		// (set) Token: 0x06006B2C RID: 27436 RVA: 0x0056C5FC File Offset: 0x0056B5FC
		public double[] WhitePoint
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
			set
			{
				int num = 12;
				int num2 = 1;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A1;
					}
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_009F;
					case 2:
						if (value.Length != 3)
						{
							num2 = 0;
							continue;
						}
						goto IL_00C3;
					case 3:
						goto IL_005A;
					}
					if (value == null)
					{
						num2 = 3;
					}
					else
					{
						num2 = 2;
					}
				}
				IL_005A:
				goto IL_00A1;
				IL_009F:
				if (true)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\udd89\ue48b\ue78d\ue48f\uf791쒓秊\uf197\uf499\ue89b", num), PdfNamedAction.b("\udd89\ue48b\ue78d\ue48f\uf791쒓秊\uf197\uf499\ue89b뺝솟킡횣장톧誩슫쮭햯횱钳\udbb5ힷ좹\ud9bb麽뒿\uaac1ꗃ\ua8c5\ue8c7柳\ueccb룍뇏뻑ꇓ돕ꯗ\uf4d9", num));
				IL_00A1:
				throw new ArgumentNullException(PdfNamedAction.b("\udd89\ue48b\ue78d\ue48f\uf791쒓秊\uf197\uf499\ue89b", num), PdfNamedAction.b("\udd89\ue48b\ue78d\ue48f\uf791쒓秊\uf197\uf499\ue89b뺝솟킡횣장톧誩쾫쾭\udeaf\udcb1\udbb3습颷\ud8b9\ud9bb麽꺿럁\ua8c3\uaac5\ue6c7", num));
				IL_00C3:
				this.ᜀ = value;
				this.ᜁ();
			}
		}

		// Token: 0x06006B2D RID: 27437 RVA: 0x0056C6DC File Offset: 0x0056B6DC
		private void ᜁ()
		{
			lock (PdfColorSpaces.s_syncObject)
			{
				for (;;)
				{
					IL_002A:
					int num;
					spr\u24C6 spr_u24C;
					spr\u23E2 spr_u23E;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0070:
						num = 4;
						break;
					default:
						if (false)
						{
						}
						spr_u24C = PdfNewDocument.Cache.ᜃ(this);
						spr_u23E = null;
						num = 1;
						break;
					}
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00A5;
						case 1:
							if (spr_u24C == null)
							{
								num = 3;
								continue;
							}
							spr_u23E = spr_u24C.ᜀ();
							num = 2;
							continue;
						case 2:
							if (true)
							{
							}
							goto IL_0093;
						case 3:
							goto IL_0067;
						case 4:
							goto IL_0093;
						}
						goto IL_002A;
						IL_0093:
						((spr\u24C6)this).ᜀ(spr_u23E);
						num = 0;
					}
					IL_0067:
					spr_u23E = this.ᜀ();
					goto IL_0070;
				}
				IL_00A5:;
			}
		}

		// Token: 0x06006B2E RID: 27438 RVA: 0x0056C7B4 File Offset: 0x0056B7B4
		private new spr\u2077 ᜀ()
		{
			int num = 0;
			spr\u2077 spr_u;
			for (;;)
			{
				if (true)
				{
				}
				spr_u = new spr\u2077();
				int num2 = 6;
				for (;;)
				{
					spr\u1C3E spr_u1C3E;
					switch (num2)
					{
					case 0:
						if (this.ᜁ != null)
						{
							num2 = 11;
							continue;
						}
						goto IL_0086;
					case 1:
						spr_u1C3E.ᜁ(PdfNamedAction.b("㥽\ue17f\uef81\ue983\ue785", num), new spr\u2077(this.ᜂ));
						num2 = 9;
						continue;
					case 2:
						goto IL_0091;
					case 3:
						return spr_u;
					case 4:
						goto IL_0086;
					case 5:
						if (this.ᜂ != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_01B7;
					case 6:
						if (spr_u == null)
						{
							return spr_u;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0091;
						default:
							if (false)
							{
							}
							num2 = 8;
							continue;
						}
						break;
					case 7:
						spr_u1C3E.ᜁ(PdfNamedAction.b("㍽\ue17f\uf681\uf683\uef85\uf087", num), new spr\u2077(this.ᜃ));
						num2 = 10;
						continue;
					case 8:
					{
						spr\u2017 spr_u2 = new spr\u2017(PdfNamedAction.b("㵽\ue17f\uee81횃솅쪇", num));
						spr_u.ᜃ(spr_u2);
						spr_u1C3E = new spr\u1C3E();
						spr_u1C3E.ᜁ(PdfNamedAction.b("⥽\ue87f\ueb81\uf083\ue385\ud887\ue589\ue58b\ue08d\ue48f", num), new spr\u2077(this.ᜀ));
						num2 = 5;
						continue;
					}
					case 9:
						goto IL_01B7;
					case 10:
						goto IL_0104;
					case 11:
						spr_u1C3E.ᜁ(PdfNamedAction.b("㱽\uec7f\ue381\ue783\ued85\ud887\ue589\ue58b\ue08d\ue48f", num), new spr\u2077(this.ᜁ));
						num2 = 4;
						continue;
					}
					break;
					IL_0086:
					num2 = 2;
					continue;
					IL_0091:
					if (this.ᜃ != null)
					{
						num2 = 7;
						continue;
					}
					IL_0104:
					spr_u.ᜃ(spr_u1C3E);
					num2 = 3;
					continue;
					IL_01B7:
					num2 = 0;
				}
			}
			return spr_u;
		}

		// Token: 0x0400551F RID: 21791
		private string \u2460\u0092\u0097\u009F;

		// Token: 0x04005520 RID: 21792
		private new double[] ᜀ = new double[] { 0.9505, 1.0, 1.089 };

		// Token: 0x04005521 RID: 21793
		private double[] ᜁ;

		// Token: 0x04005522 RID: 21794
		private double[] ᜂ;

		// Token: 0x04005523 RID: 21795
		private string[] \u25D8\u00AF\u0093\u0081;

		// Token: 0x04005524 RID: 21796
		private double[] ᜃ;
	}
}
