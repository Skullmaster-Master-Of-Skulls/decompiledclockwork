using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Functions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Implements gradient brush capabilities.
	/// </summary>
	// Token: 0x02000EE9 RID: 3817
	public abstract class PdfGradientBrush : PdfBrush, sprℓ
	{
		// Token: 0x0600706D RID: 28781 RVA: 0x005B1F4C File Offset: 0x005B0F4C
		internal PdfGradientBrush(spr\u1C3E A_0)
		{
			int num = 12;
			base..ctor();
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("黎\ue48b\uef8d\uf48fﮑ望\uf195", num));
			}
			this.ᜂ = new spr\u1C3E();
			this.ᜂ.ᜀ(PdfNamedAction.b("\ude89\uf58bﺍ\uf58f", num), new spr\u2017(PdfNamedAction.b("\uda89\ued8b揄\ue48f\uf791\ue693\uf895", num)));
			this.ᜂ.ᜀ(PdfNamedAction.b("\uda89\ued8b揄\ue48f\uf791\ue693\uf895첗\ue399\uec9bﮝ", num), new spr\u22BC(2));
			this.Shading = A_0;
			this.ColorSpace = PdfColorSpace.RGB;
		}

		/// <summary>
		/// Gets or sets the background color of the brush.
		/// </summary>
		/// <remarks>This value is optional. If null is assigned to it,
		/// the associated entry is removed from the appropriate dictionary.</remarks>
		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x0600706E RID: 28782 RVA: 0x005B1FE8 File Offset: 0x005B0FE8
		// (set) Token: 0x0600706F RID: 28783 RVA: 0x005B202C File Offset: 0x005B102C
		public PdfRGBColor Background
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
				int num = 5;
				spr\u1C3E spr_u1C3E;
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
					this.ᜀ = value;
					spr_u1C3E = this.Shading;
					if (!(value == PdfRGBColor.Empty))
					{
						spr_u1C3E.ᜀ(PdfNamedAction.b("솂\ue484\ue486\ue288\uec8aﾌ\ue08e\ue490ﶒ\uf194", num), value.ᜀ(this.ColorSpace));
						return;
					}
					break;
				}
				spr_u1C3E.ᜇ(PdfNamedAction.b("솂\ue484\ue486\ue288\uec8aﾌ\ue08e\ue490ﶒ\uf194", num));
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether use anti aliasing algorithm.
		/// </summary>
		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x06007070 RID: 28784 RVA: 0x005B20C4 File Offset: 0x005B10C4
		// (set) Token: 0x06007071 RID: 28785 RVA: 0x005B2130 File Offset: 0x005B1130
		public bool AntiAlias
		{
			get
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
				spr\u1C3E spr_u1C3E = this.Shading;
				spr\u1DD5 spr_u1DD = spr_u1C3E.ᜈ(PdfNamedAction.b("얃\ue885ﲇ\ue389춋\ue28d憐\uf391\ue793", num)) as spr\u1DD5;
				return spr_u1DD.ᜃ();
			}
			set
			{
				int num = 0;
				spr\u1C3E spr_u1C3E;
				spr\u1DD5 spr_u1DD;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					spr_u1C3E = this.Shading;
					spr_u1DD = spr_u1C3E.ᜈ(PdfNamedAction.b("㽽\uee7f\uf681\ued83입\ue487\ue389\ued8bﶍ", num)) as spr\u1DD5;
					if (spr_u1DD != null)
					{
						spr_u1DD.ᜂ(value);
						return;
					}
					break;
				}
				if (true)
				{
				}
				spr_u1DD = new spr\u1DD5(value);
				spr_u1C3E.ᜀ(PdfNamedAction.b("㽽\uee7f\uf681\ued83입\ue487\ue389\ued8bﶍ", num), spr_u1DD);
			}
		}

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x06007072 RID: 28786 RVA: 0x005B21C0 File Offset: 0x005B11C0
		// (set) Token: 0x06007073 RID: 28787 RVA: 0x005B2204 File Offset: 0x005B1204
		internal PdfFunction Function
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
				return this.ᜇ;
			}
			set
			{
				int num = 13;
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
					this.ᜇ = value;
					if (value == null)
					{
						this.Shading.ᜇ(PdfNamedAction.b("춊\uf88c\ue18e\uf290\ue792ﲔ\uf896\uf798", num));
						return;
					}
					break;
				}
				this.Shading.ᜀ(PdfNamedAction.b("춊\uf88c\ue18e\uf290\ue792ﲔ\uf896\uf798", num), new spr\u1736(this.ᜇ));
			}
		}

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x06007074 RID: 28788 RVA: 0x005B2294 File Offset: 0x005B1294
		// (set) Token: 0x06007075 RID: 28789 RVA: 0x005B22FC File Offset: 0x005B12FC
		internal spr\u2077 BBox
		{
			get
			{
				int num = 0;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				spr\u1C3E spr_u1C3E = this.Shading;
				return spr_u1C3E.ᜈ(PdfNamedAction.b("㱽쉿\ued81ﲃ", num)) as spr\u2077;
			}
			set
			{
				int num = 19;
				spr\u1C3E spr_u1C3E;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					spr_u1C3E = this.Shading;
					if (value != null)
					{
						spr_u1C3E.ᜀ(PdfNamedAction.b("펐톒杖\uef96", num), value);
						return;
					}
					if (true)
					{
					}
					break;
				}
				spr_u1C3E.ᜇ(PdfNamedAction.b("펐톒杖\uef96", num));
			}
		}

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x06007076 RID: 28790 RVA: 0x005B2378 File Offset: 0x005B1378
		// (set) Token: 0x06007077 RID: 28791 RVA: 0x005B23BC File Offset: 0x005B13BC
		internal PdfColorSpace ColorSpace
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
				return this.ᜆ;
			}
			set
			{
				int num = 7;
				spr\u2017 spr_u;
				string text;
				for (;;)
				{
					spr\u23E2 spr_u23E = this.Shading.ᜈ(PdfNamedAction.b("욄\ue886\ue588\ue48aﾌ\udc8e\ue190\uf292\uf694\uf296", num));
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00D9;
						case 1:
							if (value == this.ᜆ)
							{
								num2 = 2;
								continue;
							}
							goto IL_0122;
						case 2:
							num2 = 8;
							continue;
						case 3:
							spr_u = spr_u23E as spr\u2017;
							num2 = 6;
							continue;
						case 4:
							if (spr_u23E != null)
							{
								num2 = 3;
								continue;
							}
							this.Shading.ᜀ(PdfNamedAction.b("욄\ue886\ue588\ue48aﾌ\udc8e\ue190\uf292\uf694\uf296", num), new spr\u2017(text));
							goto IL_0115;
						case 5:
							goto IL_0122;
						case 6:
							if (spr\u2017.ᜀ(spr_u, null))
							{
								num2 = 0;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0115;
							default:
								goto IL_008D;
							}
							break;
						case 7:
							return;
						case 8:
							if (spr_u23E == null)
							{
								num2 = 5;
								continue;
							}
							return;
						}
						break;
						IL_0115:
						num2 = 7;
						continue;
						IL_0122:
						this.ᜆ = value;
						text = PdfGradientBrush.ᜀ(value);
						if (true)
						{
						}
						num2 = 4;
					}
				}
				IL_008D:
				if (false)
				{
				}
				this.Shading.ᜀ(PdfNamedAction.b("욄\ue886\ue588\ue48aﾌ\udc8e\ue190\uf292\uf694\uf296", num), new spr\u2017(text));
				return;
				IL_00D9:
				spr_u.ᜃ(text);
			}
		}

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x06007078 RID: 28792 RVA: 0x005B2528 File Offset: 0x005B1528
		// (set) Token: 0x06007079 RID: 28793 RVA: 0x005B256C File Offset: 0x005B156C
		internal bool Stroking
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
			}
		}

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x0600707A RID: 28794 RVA: 0x005B25B0 File Offset: 0x005B15B0
		internal spr\u1C3E PatternDictionary
		{
			get
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_006F;
					case 2:
						this.ᜂ = new spr\u1C3E();
						num = 1;
						continue;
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
						if (false)
						{
						}
						if (this.ᜂ != null)
						{
							goto IL_0071;
						}
						num = 2;
						break;
					}
				}
				IL_006F:
				IL_0071:
				return this.ᜂ;
			}
		}

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x0600707B RID: 28795 RVA: 0x005B2634 File Offset: 0x005B1634
		// (set) Token: 0x0600707C RID: 28796 RVA: 0x005B2678 File Offset: 0x005B1678
		internal spr\u1C3E Shading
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
				int num = 6;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.ᜃ = value;
						this.PatternDictionary.ᜀ(PdfNamedAction.b("힃\uee85\ue987\uee89\ue58b\ue08d\uf78f", num), new spr\u1736(this.ᜃ));
						goto IL_0093;
					case 1:
						if (value != this.ᜃ)
						{
							num2 = 0;
							continue;
						}
						return;
					case 3:
						return;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0093;
						default:
							goto IL_004E;
						}
						break;
					}
					if (value == null)
					{
						num2 = 4;
						continue;
					}
					num2 = 1;
					continue;
					IL_0093:
					num2 = 3;
				}
				IL_004E:
				if (true)
				{
				}
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("힃\uee85\ue987\uee89\ue58b\ue08d\uf78f", num));
			}
		}

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x0600707D RID: 28797 RVA: 0x005B275C File Offset: 0x005B175C
		// (set) Token: 0x0600707E RID: 28798 RVA: 0x005B27A0 File Offset: 0x005B17A0
		internal spr᱄ Matrix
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
				return this.ᜄ;
			}
			set
			{
				int num = 1;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						this.ᜄ = value.ᜀ();
						spr\u2077 spr_u = new spr\u2077(this.ᜄ.ᜄ().Elements);
						this.ᜂ.ᜀ(PdfNamedAction.b("㉾\ue080\uf782\uf784\uee86\uf188", num), spr_u);
						goto IL_0092;
					}
					case 1:
						if (value != this.ᜄ)
						{
							if (true)
							{
							}
							num2 = 0;
							continue;
						}
						return;
					case 2:
						return;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0092;
						default:
							goto IL_004E;
						}
						break;
					}
					if (value == null)
					{
						num2 = 4;
						continue;
					}
					num2 = 1;
					continue;
					IL_0092:
					num2 = 2;
				}
				IL_004E:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("㉾\ue080\uf782\uf784\uee86\uf188", num));
			}
		}

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x0600707F RID: 28799 RVA: 0x005B2894 File Offset: 0x005B1894
		// (set) Token: 0x06007080 RID: 28800 RVA: 0x005B28D8 File Offset: 0x005B18D8
		internal sprẲ ExternalState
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
				return this.ᜅ;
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
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0081;
						default:
							goto IL_004E;
						}
						break;
					case 1:
						goto IL_0093;
					case 3:
						if (value != this.ᜅ)
						{
							num2 = 4;
							continue;
						}
						goto IL_00CA;
					case 4:
						this.ᜅ = value;
						this.ᜂ.ᜀ(PdfNamedAction.b("첈\uf38a歷좎슐\ue792\uf494\ue396ﲘ", num), ((sprℓ)this.ᜅ).ᜀ());
						goto IL_0081;
					}
					if (value == null)
					{
						num2 = 0;
						continue;
					}
					num2 = 3;
					continue;
					IL_0081:
					num2 = 1;
				}
				IL_004E:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("첈\uf38a歷\uea8e\ue390ﶒ\uf494ﮖ쪘\uef9aﲜ\ueb9e쒠", num));
				IL_0093:
				IL_00CA:
				if (true)
				{
				}
			}
		}

		// Token: 0x06007081 RID: 28801 RVA: 0x005B29B8 File Offset: 0x005B19B8
		internal override bool MonitorChanges(PdfBrush brush, sprℂ streamWriter, PdfCanvas.ᜀ getResources, bool saveChanges, PdfColorSpace currentColorSpace)
		{
			int num = 2;
			bool flag;
			for (;;)
			{
				if (true)
				{
				}
				flag = false;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.ColorSpace = currentColorSpace;
						this.ResetFunction();
						num2 = 1;
						continue;
					case 1:
						IL_00C5:
						goto IL_004C;
					case 2:
						if (brush != this)
						{
							num2 = 5;
							continue;
						}
						return flag;
					case 3:
						if (this.ColorSpace != currentColorSpace)
						{
							num2 = 0;
							continue;
						}
						goto IL_004C;
					case 4:
						return flag;
					case 5:
						num2 = 3;
						continue;
					}
					break;
					IL_004C:
					streamWriter.ᜃ(PdfNamedAction.b("큿\ue381\uf083\uf285\ued87\uf889\ue28b", num), this.ᜁ);
					spr\u2017 spr_u = getResources().ᜀ(this);
					streamWriter.ᜀ(null, spr_u, this.ᜁ);
					flag = true;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C5;
					default:
						if (false)
						{
						}
						num2 = 4;
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x06007082 RID: 28802 RVA: 0x005B2ABC File Offset: 0x005B1ABC
		internal override bool MonitorChanges(PdfBrush brush, sprℂ streamWriter, PdfCanvas.ᜀ getResources, bool saveChanges, PdfColorSpace currentColorSpace, bool check)
		{
			int num = 10;
			bool flag;
			for (;;)
			{
				flag = false;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						IL_00C8:
						goto IL_0047;
					case 1:
						if (true)
						{
						}
						this.ColorSpace = currentColorSpace;
						this.ResetFunction();
						num2 = 0;
						continue;
					case 2:
						return flag;
					case 3:
						num2 = 5;
						continue;
					case 4:
						if (brush != this)
						{
							num2 = 3;
							continue;
						}
						return flag;
					case 5:
						if (this.ColorSpace != currentColorSpace)
						{
							num2 = 1;
							continue;
						}
						goto IL_0047;
					}
					break;
					IL_0047:
					streamWriter.ᜃ(PdfNamedAction.b("\ud887\ueb89\uf88b揄\uf58f\ue091望", num), this.ᜁ);
					spr\u2017 spr_u = getResources().ᜀ(this);
					streamWriter.ᜀ(null, spr_u, this.ᜁ);
					flag = true;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C8;
					default:
						if (false)
						{
						}
						num2 = 2;
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x06007083 RID: 28803 RVA: 0x005B2BC8 File Offset: 0x005B1BC8
		internal override bool MonitorChanges(PdfBrush brush, sprℂ streamWriter, PdfCanvas.ᜀ getResources, bool saveChanges, PdfColorSpace currentColorSpace, bool check, bool iccbased)
		{
			int num = 16;
			bool flag;
			for (;;)
			{
				flag = false;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.ColorSpace = currentColorSpace;
						this.ResetFunction();
						num2 = 3;
						continue;
					case 1:
						if (brush != this)
						{
							num2 = 5;
							continue;
						}
						return flag;
					case 2:
						if (true)
						{
						}
						if (this.ColorSpace != currentColorSpace)
						{
							num2 = 0;
							continue;
						}
						goto IL_0044;
					case 3:
						IL_00BD:
						goto IL_0044;
					case 4:
						return flag;
					case 5:
						num2 = 2;
						continue;
					}
					break;
					IL_0044:
					streamWriter.ᜃ(PdfNamedAction.b("\ude8d\uf18f\ue691\ue093\uf395\uea97\uf499", num), this.ᜁ);
					spr\u2017 spr_u = getResources().ᜀ(this);
					streamWriter.ᜀ(null, spr_u, this.ᜁ);
					flag = true;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BD;
					default:
						if (false)
						{
						}
						num2 = 4;
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x06007084 RID: 28804 RVA: 0x005B2CCC File Offset: 0x005B1CCC
		internal override bool MonitorChanges(PdfBrush brush, sprℂ streamWriter, PdfCanvas.ᜀ getResources, bool saveChanges, PdfColorSpace currentColorSpace, bool check, bool iccbased, bool indexed)
		{
			int num = 0;
			bool flag;
			for (;;)
			{
				flag = false;
				int num2 = 1;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						this.ColorSpace = currentColorSpace;
						this.ResetFunction();
						num2 = 2;
						continue;
					case 1:
						if (brush != this)
						{
							num2 = 3;
							continue;
						}
						return flag;
					case 2:
						IL_00C5:
						goto IL_004C;
					case 3:
						num2 = 4;
						continue;
					case 4:
						if (this.ColorSpace != currentColorSpace)
						{
							num2 = 0;
							continue;
						}
						goto IL_004C;
					case 5:
						return flag;
					}
					break;
					IL_004C:
					streamWriter.ᜃ(PdfNamedAction.b("\u2e7d\ue17f\uf681\uf083\ue385慎\ue489", num), this.ᜁ);
					spr\u2017 spr_u = getResources().ᜀ(this);
					streamWriter.ᜀ(null, spr_u, this.ᜁ);
					flag = true;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C5;
					default:
						if (false)
						{
						}
						num2 = 5;
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x06007085 RID: 28805 RVA: 0x005B2DD0 File Offset: 0x005B1DD0
		internal override void ResetChanges(sprℂ streamWriter)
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
		}

		// Token: 0x06007086 RID: 28806 RVA: 0x005B2E0C File Offset: 0x005B1E0C
		internal static string ᜀ(PdfColorSpace A_0)
		{
			int num = 13;
			string text;
			for (;;)
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0101;
					case 1:
						switch (A_0)
						{
						case PdfColorSpace.RGB:
							text = PdfNamedAction.b("쾊\ue88c年\uf890\uf092\uf094얖\ude98\ud99a", num);
							num2 = 0;
							continue;
						case PdfColorSpace.CMYK:
							text = PdfNamedAction.b("쾊\ue88c年\uf890\uf092\uf094풖풘슚횜", num);
							num2 = 3;
							continue;
						case PdfColorSpace.GrayScale:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0103;
							default:
								if (false)
								{
								}
								text = PdfNamedAction.b("쾊\ue88c年\uf890\uf092\uf094킖\ueb98漢\ue49c", num);
								num2 = 2;
								continue;
							}
							break;
						default:
							num2 = 4;
							continue;
						}
						break;
					case 2:
						goto IL_008F;
					case 3:
						goto IL_00AB;
					case 4:
						num2 = 5;
						continue;
					case 5:
						goto IL_00B8;
					}
					break;
				}
			}
			IL_008F:
			IL_00AB:
			goto IL_0103;
			IL_00B8:
			throw new ArgumentException(PdfNamedAction.b("\ude8a\ue38cﲎ\ue490\ue392\ue594\uf896\ueb98\uef9a\uf89cﮞ膠삢쪤쮦욨\udeaa\udfac辮슰쎲풴풶\udcb8膺鶼", num) + A_0, PdfNamedAction.b("\ue88a\ue28c\ue38eﺐ\ue192요\ue796\uf898\uf89a\uf89c", num));
			IL_0101:
			IL_0103:
			if (true)
			{
			}
			return text;
		}

		// Token: 0x06007087 RID: 28807 RVA: 0x005B2F28 File Offset: 0x005B1F28
		internal void ᜁ(spr\u1C3E A_0)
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
			this.ᜂ = A_0;
		}

		// Token: 0x06007088 RID: 28808
		internal abstract void ResetFunction();

		// Token: 0x06007089 RID: 28809 RVA: 0x005B2F6C File Offset: 0x005B1F6C
		protected void CloneAntiAliasingValue(PdfGradientBrush brush)
		{
			int num = 11;
			int num2 = 1;
			for (;;)
			{
				spr\u1DD5 spr_u1DD;
				switch (num2)
				{
				case 0:
					if (spr_u1DD != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_00CA;
				case 2:
					goto IL_00CA;
				case 3:
					goto IL_0040;
				case 4:
					brush.Shading.ᜀ(PdfNamedAction.b("좈\ue58a歷\ue68e킐ﾒﲔ\uf696\uea98", num), new spr\u1DD5(spr_u1DD.ᜃ()));
					num2 = 2;
					continue;
				}
				if (brush == null)
				{
					if (true)
					{
					}
					num2 = 3;
					continue;
				}
				IL_007A:
				spr\u1C3E spr_u1C3E = this.Shading;
				spr_u1DD = spr_u1C3E.ᜈ(PdfNamedAction.b("좈\ue58a歷\ue68e킐ﾒﲔ\uf696\uea98", num)) as spr\u1DD5;
				num2 = 0;
				continue;
				IL_00CA:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007A;
				default:
					goto IL_00E0;
				}
			}
			IL_0040:
			throw new ArgumentNullException(PdfNamedAction.b("\ueb88力\uf88cﲎ戀", num));
			IL_00E0:
			if (false)
			{
			}
		}

		// Token: 0x0600708A RID: 28810 RVA: 0x005B3060 File Offset: 0x005B2060
		protected void CloneBackgroundValue(PdfGradientBrush brush)
		{
			for (;;)
			{
				IL_0014:
				PdfRGBColor background = this.Background;
				for (;;)
				{
					IL_001B:
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (!background.IsEmpty)
							{
								num = 2;
								continue;
							}
							return;
						case 1:
							return;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_001B;
							default:
								if (false)
								{
								}
								if (true)
								{
								}
								brush.Background = background;
								num = 1;
								continue;
							}
							break;
						}
						goto IL_0014;
					}
				}
			}
		}

		/// <summary>
		/// Gets the wrapped element.
		/// </summary>
		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x0600708B RID: 28811 RVA: 0x005B30E4 File Offset: 0x005B20E4
		spr\u23E2 sprℓ.Element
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
		}

		// Token: 0x04005D57 RID: 23895
		private string \u2593\u00A0\u0095\u0094;

		// Token: 0x04005D58 RID: 23896
		private bool[] \u2609\u008E\u00AD\u0092;

		// Token: 0x04005D59 RID: 23897
		private PdfRGBColor ᜀ;

		// Token: 0x04005D5A RID: 23898
		private bool ᜁ;

		// Token: 0x04005D5B RID: 23899
		private spr\u1C3E ᜂ;

		// Token: 0x04005D5C RID: 23900
		private float[] \u2593\u0085\u0087\u00AD;

		// Token: 0x04005D5D RID: 23901
		private spr\u1C3E ᜃ;

		// Token: 0x04005D5E RID: 23902
		private spr᱄ ᜄ;

		// Token: 0x04005D5F RID: 23903
		private sprẲ ᜅ;

		// Token: 0x04005D60 RID: 23904
		private PdfColorSpace ᜆ;

		// Token: 0x04005D61 RID: 23905
		private PdfFunction ᜇ;
	}
}
