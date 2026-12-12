using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represent radial gradient brush.
	/// </summary>
	// Token: 0x02000EEA RID: 3818
	public class PdfRadialGradientBrush : PdfGradientBrush
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="centreStart">The start centre.</param>
		/// <param name="radiusStart">The start radius.</param>
		/// <param name="centreEnd">The end centre.</param>
		/// <param name="radiusEnd">The end radius.</param>
		/// <param name="colorStart">The start color.</param>
		/// <param name="colorEnd">The end color.</param>
		// Token: 0x0600708C RID: 28812 RVA: 0x005B3128 File Offset: 0x005B2128
		public PdfRadialGradientBrush(PointF centreStart, float radiusStart, PointF centreEnd, float radiusEnd, PdfRGBColor colorStart, PdfRGBColor colorEnd)
		{
			int num = 3;
			this..ctor(colorStart, colorEnd);
			if (radiusStart < 0f)
			{
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf380\ue282\ue184\uee86ﲈ\uf88a\ude8cﮎ\uf090\ue192\ue194", num), PdfNamedAction.b("햀\ueb82\ue084Ꞇﮈ\uea8a\ue98c\ue68e\ue490\ue092떔\uf496\uf898\uf59a붜\uf19e캠힢薤얦첨讪솬쪮슰삲閴쎶톸\udeba펼龾므ꛂ럄\ua8c6\ue7c8", num));
			}
			if (radiusEnd < 0f)
			{
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf380\ue282\ue184\uee86ﲈ\uf88a좌\ue18e\uf590", num), PdfNamedAction.b("햀\ueb82\ue084Ꞇﮈ\uea8a\ue98c\ue68e\ue490\ue092떔\uf496\uf898\uf59a붜\uf19e캠힢薤얦첨讪솬쪮슰삲閴쎶톸\udeba펼龾므ꛂ럄\ua8c6\ue7c8", num));
			}
			this.ᜂ = centreEnd;
			this.ᜀ = centreStart;
			this.ᜁ = radiusStart;
			this.ᜃ = radiusEnd;
			this.ᜀ(this.ᜀ, this.ᜂ, this.ᜁ, this.ᜃ);
		}

		// Token: 0x0600708D RID: 28813 RVA: 0x005B31DC File Offset: 0x005B21DC
		private PdfRadialGradientBrush(PdfRGBColor A_0, PdfRGBColor A_1)
			: base(new spr\u1C3E())
		{
			this.ᜄ = new PdfRGBColor[] { A_0, A_1 };
			this.ᜅ = new PdfColorBlend(2);
			this.ᜅ.Positions = new float[] { 0f, 1f };
			this.ᜅ.Colors = this.ᜄ;
			this.ᜀ();
		}

		/// <summary>
		/// Gets or sets a PdfBlend that specifies positions
		/// and factors that define a custom falloff for the gradient.
		/// </summary>
		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x0600708E RID: 28814 RVA: 0x005B325C File Offset: 0x005B225C
		// (set) Token: 0x0600708F RID: 28815 RVA: 0x005B32A0 File Offset: 0x005B22A0
		public PdfBlend Blend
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
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_003C;
					case 1:
						goto IL_0090;
					case 2:
						if (this.ᜄ == null)
						{
							num2 = 1;
							continue;
						}
						goto IL_00A6;
					}
					if (value == null)
					{
						if (true)
						{
						}
						num2 = 0;
					}
					else
					{
						num2 = 2;
					}
				}
				IL_003C:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00A6:
					this.ᜆ = value;
					this.ᜅ = this.ᜆ.ᜀ(this.ᜄ, base.ColorSpace);
					this.ResetFunction();
					return;
				default:
					if (false)
					{
					}
					throw new ArgumentNullException(PdfNamedAction.b("임\ueb86\uec88\ue58a\ue98c", num));
				}
				IL_0090:
				throw new NotSupportedException(PdfNamedAction.b("톄\uef86\uec88力\ue88c꾎\uf890\ue092떔練\uf698뮚\uee9c\ueb9e삠톢톤캦잨첪趬캮\udfb0ힲ閴튶ힸ\udfba풼톾ꛀ\ue3c2ꛄ\ua8c6ꗈ\ua4ca료뷎ꋐ\uf3d2ꛔꟖ볘룚드맞裠蛢臤짦", num));
			}
		}

		/// <summary>
		/// Gets or sets a ColorBlend that defines a multicolor linear gradient.
		/// </summary>
		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x06007090 RID: 28816 RVA: 0x005B3380 File Offset: 0x005B2380
		// (set) Token: 0x06007091 RID: 28817 RVA: 0x005B33C4 File Offset: 0x005B23C4
		public PdfColorBlend InterpolationColors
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
			set
			{
				int num = 1;
				if (value == null)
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
						if (true)
						{
						}
						throw new ArgumentNullException(PdfNamedAction.b("㙾\uef80\uf782\ue084\uf586麗\ue48a\ue18c\uee8e\ue590朗杖練\uda98\uf49a\uf19c\uf09e펠킢", num));
					}
				}
				this.ᜆ = null;
				this.ᜄ = null;
				this.ᜅ = value;
				this.ResetFunction();
			}
		}

		/// <summary>
		/// Gets or sets the starting and ending colors of the gradient.
		/// </summary>
		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x06007092 RID: 28818 RVA: 0x005B343C File Offset: 0x005B243C
		// (set) Token: 0x06007093 RID: 28819 RVA: 0x005B3480 File Offset: 0x005B2480
		public PdfRGBColor[] LinearColors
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
				return this.ᜄ;
			}
			set
			{
				int num = 4;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_0059;
					case 2:
						goto IL_0130;
					case 3:
						goto IL_0059;
					case 4:
						goto IL_01D7;
					case 5:
						if (value.Length < 2)
						{
							num2 = 11;
							continue;
						}
						num2 = 7;
						continue;
					case 6:
						this.ᜄ = new PdfRGBColor[]
						{
							value[0],
							value[1]
						};
						if (true)
						{
						}
						num2 = 1;
						continue;
					case 7:
						if (this.ᜄ == null)
						{
							num2 = 6;
							continue;
						}
						this.ᜄ[0] = value[0];
						this.ᜄ[1] = value[1];
						num2 = 3;
						continue;
					case 8:
						if (this.ᜆ == null)
						{
							num2 = 10;
							continue;
						}
						for (;;)
						{
							this.ᜅ = this.ᜆ.ᜀ(this.ᜄ, base.ColorSpace);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_01C6;
							}
						}
						IL_01C6:
						if (false)
						{
						}
						num2 = 4;
						continue;
					case 9:
						goto IL_0054;
					case 10:
						this.ᜅ = new PdfColorBlend(2);
						this.ᜅ.Colors = this.ᜄ;
						this.ᜅ.Positions = new float[] { 0f, 1f };
						num2 = 2;
						continue;
					case 11:
						goto IL_00E8;
					}
					if (value == null)
					{
						num2 = 9;
						continue;
					}
					num2 = 5;
					continue;
					IL_0059:
					num2 = 8;
				}
				IL_0054:
				throw new ArgumentNullException(PdfNamedAction.b("캁\ued83\ue885\ued87\ueb89ﺋ춍ﾏﺑﮓ\ue495\ueb97", num));
				IL_00E8:
				throw new ArgumentException(PdfNamedAction.b("횁\uec83\ue385ꢇ\ueb89ﺋﲍ\uf18f\ueb91뒓ﾕ\ueb97몙\ue89b\uf19d쾟芡힣쮥즧용삫", num), PdfNamedAction.b("캁\ued83\ue885\ued87\ueb89ﺋ춍ﾏﺑﮓ\ue495\ueb97", num));
				IL_0130:
				IL_01D7:
				this.ResetFunction();
			}
		}

		/// <summary>
		/// Gets or sets the rectangle.
		/// </summary>
		/// <value>The rectangle.</value>
		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x06007094 RID: 28820 RVA: 0x005B36C0 File Offset: 0x005B26C0
		// (set) Token: 0x06007095 RID: 28821 RVA: 0x005B3704 File Offset: 0x005B2704
		public RectangleF Rectangle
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜇ = value;
				base.BBox = spr\u2077.ᜀ(value);
			}
		}

		/// <summary>
		/// Gets or sets the value indicating whether the gradient
		/// should extend starting and ending points.
		/// </summary>
		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x06007096 RID: 28822 RVA: 0x005B3754 File Offset: 0x005B2754
		// (set) Token: 0x06007097 RID: 28823 RVA: 0x005B3890 File Offset: 0x005B2890
		public PdfExtend Extend
		{
			get
			{
				int num = 0;
				switch (0)
				{
				default:
				{
					PdfExtend pdfExtend;
					for (;;)
					{
						pdfExtend = PdfExtend.None;
						spr\u2077 spr_u = base.Shading.ᜈ(PdfNamedAction.b("㭽\uf87f\uf681\ue183\ue885\uec87", num)) as spr\u2077;
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								spr\u1DD5 spr_u1DD;
								if (spr_u1DD.ᜃ())
								{
									num2 = 3;
									continue;
								}
								goto IL_0083;
							}
							case 1:
							{
								spr\u1DD5 spr_u1DD = spr_u.ᜂ(0) as spr\u1DD5;
								spr\u1DD5 spr_u1DD2 = spr_u.ᜂ(1) as spr\u1DD5;
								num2 = 0;
								continue;
							}
							case 2:
								if (spr_u != null)
								{
									if (true)
									{
									}
									num2 = 1;
									continue;
								}
								return pdfExtend;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0113;
								default:
									if (false)
									{
									}
									pdfExtend |= PdfExtend.Start;
									num2 = 4;
									continue;
								}
								break;
							case 4:
								goto IL_0083;
							case 5:
								return pdfExtend;
							case 6:
								pdfExtend |= PdfExtend.End;
								goto IL_0113;
							case 7:
							{
								spr\u1DD5 spr_u1DD2;
								if (spr_u1DD2.ᜃ())
								{
									num2 = 6;
									continue;
								}
								return pdfExtend;
							}
							}
							break;
							IL_0083:
							num2 = 7;
							continue;
							IL_0113:
							num2 = 5;
						}
					}
					return pdfExtend;
				}
				}
			}
			set
			{
				int num = 13;
				spr\u1DD5 spr_u1DD;
				spr\u1DD5 spr_u1DD2;
				for (;;)
				{
					spr\u2077 spr_u = base.Shading.ᜈ(PdfNamedAction.b("캊\uf58cﮎ\uf490ﶒ\uf194", num)) as spr\u2077;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0096;
						case 1:
							goto IL_00F1;
						case 2:
							goto IL_006F;
						case 3:
							if (spr_u != null)
							{
								spr_u1DD = spr_u.ᜂ(0) as spr\u1DD5;
								spr_u1DD2 = spr_u.ᜂ(1) as spr\u1DD5;
								num2 = 0;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_006F;
							default:
								if (false)
								{
								}
								num2 = 2;
								continue;
							}
							break;
						}
						break;
						IL_006F:
						if (true)
						{
						}
						spr_u1DD = new spr\u1DD5(false);
						spr_u1DD2 = new spr\u1DD5(false);
						spr_u = new spr\u2077();
						spr_u.ᜃ(spr_u1DD);
						spr_u.ᜃ(spr_u1DD2);
						base.Shading.ᜀ(PdfNamedAction.b("캊\uf58cﮎ\uf490ﶒ\uf194", num), spr_u);
						num2 = 1;
					}
				}
				IL_0096:
				IL_00F1:
				spr_u1DD.ᜂ((value & PdfExtend.Start) > PdfExtend.None);
				spr_u1DD2.ᜂ((value & PdfExtend.End) > PdfExtend.None);
			}
		}

		// Token: 0x06007098 RID: 28824 RVA: 0x005B39A8 File Offset: 0x005B29A8
		private void ᜀ(PointF A_0, PointF A_1, float A_2, float A_3)
		{
			int num = 1;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			spr\u2077 spr_u = new spr\u2077();
			spr_u.ᜃ(new spr\u22BC(A_0.X));
			spr_u.ᜃ(new spr\u22BC(PdfCanvas.ᜀ(A_0.Y)));
			spr_u.ᜃ(new spr\u22BC(A_2));
			spr_u.ᜃ(new spr\u22BC(A_1.X));
			spr_u.ᜃ(new spr\u22BC(PdfCanvas.ᜀ(A_1.Y)));
			spr_u.ᜃ(new spr\u22BC(A_3));
			base.Shading.ᜀ(PdfNamedAction.b("㱾\uee80\uec82\uf784\ue386愈", num), spr_u);
		}

		// Token: 0x06007099 RID: 28825 RVA: 0x005B3A78 File Offset: 0x005B2A78
		private void ᜀ()
		{
			int num = 3;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			base.ColorSpace = base.ColorSpace;
			base.Function = this.ᜅ.ᜂ(base.ColorSpace);
			base.Shading.ᜀ(PdfNamedAction.b("튀\ueb82\ue484\ue386\ue088\ue58a\uea8c\udb8e\ue890\ue392\uf094", num), new spr\u22BC(3));
		}

		/// <summary>
		/// Creates a new copy of a brush.
		/// </summary>
		/// <returns>A new instance of the Brush class.</returns>
		// Token: 0x0600709A RID: 28826 RVA: 0x005B3B00 File Offset: 0x005B2B00
		public override PdfBrush Clone()
		{
			PdfRadialGradientBrush pdfRadialGradientBrush;
			for (;;)
			{
				pdfRadialGradientBrush = base.MemberwiseClone() as PdfRadialGradientBrush;
				pdfRadialGradientBrush.ᜁ(new spr\u1C3E(base.PatternDictionary));
				pdfRadialGradientBrush.Shading = new spr\u1C3E();
				pdfRadialGradientBrush.ᜀ();
				pdfRadialGradientBrush.ᜀ(this.ᜀ, this.ᜂ, this.ᜁ, this.ᜃ);
				int num = 9;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_019E;
						default:
							goto IL_0148;
						}
						break;
					case 1:
						goto IL_019E;
					case 2:
						pdfRadialGradientBrush.InterpolationColors = this.InterpolationColors.ᜀ();
						num = 0;
						continue;
					case 3:
						pdfRadialGradientBrush.Blend = this.Blend.ᜀ();
						num = 11;
						continue;
					case 4:
						if (this.ᜄ != null)
						{
							num = 1;
							continue;
						}
						goto IL_00D0;
					case 5:
						pdfRadialGradientBrush.Matrix = base.Matrix.ᜀ();
						num = 8;
						continue;
					case 6:
						if (this.Blend != null)
						{
							num = 3;
							continue;
						}
						num = 7;
						continue;
					case 7:
						if (this.InterpolationColors != null)
						{
							num = 2;
							continue;
						}
						goto IL_01C4;
					case 8:
						goto IL_00F3;
					case 9:
						if (base.Matrix != null)
						{
							num = 5;
							continue;
						}
						goto IL_00F3;
					case 10:
						goto IL_00D0;
					case 11:
						goto IL_00C3;
					}
					break;
					IL_00D0:
					num = 6;
					continue;
					IL_00F3:
					num = 4;
					continue;
					IL_019E:
					pdfRadialGradientBrush.ᜄ = this.ᜄ.Clone() as PdfRGBColor[];
					num = 10;
				}
			}
			IL_00C3:
			if (true)
			{
			}
			goto IL_01C4;
			IL_0148:
			if (false)
			{
			}
			IL_01C4:
			pdfRadialGradientBrush.Extend = this.Extend;
			base.CloneBackgroundValue(pdfRadialGradientBrush);
			base.CloneAntiAliasingValue(pdfRadialGradientBrush);
			return pdfRadialGradientBrush;
		}

		// Token: 0x0600709B RID: 28827 RVA: 0x005B3CEC File Offset: 0x005B2CEC
		internal override void ResetFunction()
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
			base.Function = this.ᜅ.ᜂ(base.ColorSpace);
		}

		// Token: 0x04005D62 RID: 23906
		private new PointF ᜀ;

		// Token: 0x04005D63 RID: 23907
		private float[] \u2460\u0089\u0090\u00AD;

		// Token: 0x04005D64 RID: 23908
		private string \u2460\u0092\u0084\u00A9;

		// Token: 0x04005D65 RID: 23909
		private new float ᜁ;

		// Token: 0x04005D66 RID: 23910
		private PointF ᜂ;

		// Token: 0x04005D67 RID: 23911
		private float[] \u25D8\u009C\u00AB\u0090;

		// Token: 0x04005D68 RID: 23912
		private float ᜃ;

		// Token: 0x04005D69 RID: 23913
		private PdfRGBColor[] ᜄ;

		// Token: 0x04005D6A RID: 23914
		private PdfColorBlend ᜅ;

		// Token: 0x04005D6B RID: 23915
		private PdfBlend ᜆ;

		// Token: 0x04005D6C RID: 23916
		private byte \u25D8\u0095\u0086\u0099;

		// Token: 0x04005D6D RID: 23917
		private RectangleF ᜇ;
	}
}
