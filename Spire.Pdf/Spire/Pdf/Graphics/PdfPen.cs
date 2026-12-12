using System;
using Spire.Pdf.Actions;
using Spire.Pdf.ColorSpace;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// A class defining settings for drawing operations.
	/// </summary>
	// Token: 0x02000F11 RID: 3857
	public class PdfPen : ICloneable
	{
		// Token: 0x17000BED RID: 3053
		// (get) Token: 0x060072E0 RID: 29408 RVA: 0x005D21F0 File Offset: 0x005D11F0
		// (set) Token: 0x060072E1 RID: 29409 RVA: 0x005D2234 File Offset: 0x005D1234
		internal PdfComplexColor Colorspaces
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
				return this.ᜊ;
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
				this.ᜊ = value;
			}
		}

		/// <summary>
		/// Gets or sets the brush, which specifies the pen behaviour.
		/// </summary>
		/// <remarks>If the brush is set, the color values are ignored,
		/// except for PdfSolidBrush.</remarks>
		// Token: 0x17000BEE RID: 3054
		// (get) Token: 0x060072E2 RID: 29410 RVA: 0x005D2278 File Offset: 0x005D1278
		// (set) Token: 0x060072E3 RID: 29411 RVA: 0x005D234C File Offset: 0x005D134C
		public PdfBrush Brush
		{
			get
			{
				int num = 2;
				for (;;)
				{
					PdfBrush pdfBrush;
					PdfBrush pdfBrush2;
					switch (num)
					{
					case 0:
						if (this.ᜇ != null)
						{
							if (true)
							{
							}
							num = 4;
							continue;
						}
						goto IL_00BE;
					case 1:
						goto IL_0074;
					case 3:
						pdfBrush = null;
						goto IL_0076;
					case 4:
						for (;;)
						{
							this.ᜀ(pdfBrush2);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_0066;
							}
						}
						IL_0066:
						if (false)
						{
						}
						num = 1;
						continue;
					case 5:
						pdfBrush = this.ᜇ.Clone();
						goto IL_0076;
					case 6:
						num = 3;
						continue;
					}
					if (this.ᜇ == null)
					{
						num = 6;
						continue;
					}
					num = 5;
					continue;
					IL_0076:
					pdfBrush2 = pdfBrush;
					num = 0;
				}
				IL_0074:
				IL_00BE:
				return this.ᜇ;
			}
			set
			{
				int num = 19;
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
						break;
					}
					if (true)
					{
					}
					throw new ArgumentNullException(PdfNamedAction.b("펐\ue192\ue094\ue496\uf198", num));
				}
				this.ᜀ(PdfNamedAction.b("펐\ue192\ue094\ue496\uf198", num));
				this.ᜂ(value);
			}
		}

		/// <summary>
		/// Gets or sets the color of the pen.
		/// </summary>
		// Token: 0x17000BEF RID: 3055
		// (get) Token: 0x060072E4 RID: 29412 RVA: 0x005D23C4 File Offset: 0x005D13C4
		// (set) Token: 0x060072E5 RID: 29413 RVA: 0x005D2408 File Offset: 0x005D1408
		public PdfRGBColor Color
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
				int num = 7;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ(PdfNamedAction.b("욄\ue886\ue588\ue48aﾌ", num));
				this.ᜀ = value;
			}
		}

		/// <summary>
		/// Gets or sets the dash offset of the pen.
		/// </summary>
		// Token: 0x17000BF0 RID: 3056
		// (get) Token: 0x060072E6 RID: 29414 RVA: 0x005D2468 File Offset: 0x005D1468
		// (set) Token: 0x060072E7 RID: 29415 RVA: 0x005D24AC File Offset: 0x005D14AC
		public float DashOffset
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
				int num = 6;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ(PdfNamedAction.b("삃\ue785ﮇ\ue289쎋\ue88d\uf68f\ue191\uf193\ue295", num));
				this.ᜁ = value;
			}
		}

		/// <summary>
		/// Gets or sets the dash pattern of the pen.
		/// </summary>
		// Token: 0x17000BF1 RID: 3057
		// (get) Token: 0x060072E8 RID: 29416 RVA: 0x005D250C File Offset: 0x005D150C
		// (set) Token: 0x060072E9 RID: 29417 RVA: 0x005D2550 File Offset: 0x005D1550
		public float[] DashPattern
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
				return this.ᜂ;
			}
			set
			{
				int num = 12;
				if (this.DashStyle == PdfDashStyle.Solid)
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
					if (true)
					{
					}
					throw new ArgumentException(PdfNamedAction.b("\ude89\ue48b\ue78d\ue38f늑ﮓ\ue695ﶗ\ue899ﶛ\uea9d즟춡쪣蚥솧\ud9a9貫삭\udfaf욱钳ힵ풷횹펻즽ꖿꛁ\ueac3\ue6c5鯇꿉룋\ueecd鏏ꟑꟓꋕ럗럙ﳛ뫝臟釡賣웥鯧黩闫苭闯틱胳駵\ud8f7駹铻鿽滿攁愃★簇戉椋⸍怏猑怓戕紗栙爛〝", num));
				}
				this.ᜀ(PdfNamedAction.b("캉\ued8bﶍ\uf88f슑\uf593\ue295\uec97ﾙ\uee9b\uf09d", num));
				this.ᜂ = value;
			}
		}

		/// <summary>
		/// Gets or sets the dash style of the pen.
		/// </summary>
		// Token: 0x17000BF2 RID: 3058
		// (get) Token: 0x060072EA RID: 29418 RVA: 0x005D25D0 File Offset: 0x005D15D0
		// (set) Token: 0x060072EB RID: 29419 RVA: 0x005D2614 File Offset: 0x005D1614
		public PdfDashStyle DashStyle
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
				return this.ᜃ;
			}
			set
			{
				int num = 8;
				for (;;)
				{
					this.ᜀ(PdfNamedAction.b("슅\ue987黎\ue48b\udd8d\ue48f\ueb91\uf893\uf395", num));
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.ᜃ != value)
							{
								num2 = 5;
								continue;
							}
							return;
						case 1:
							goto IL_00C5;
						case 2:
							goto IL_00A7;
						case 3:
						{
							PdfDashStyle pdfDashStyle;
							switch (pdfDashStyle)
							{
							case PdfDashStyle.Solid:
								goto IL_00A7;
							case PdfDashStyle.Dash:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									goto IL_013C;
								}
								break;
							case PdfDashStyle.Dot:
								goto IL_007B;
							case PdfDashStyle.DashDot:
								goto IL_005B;
							case PdfDashStyle.DashDotDot:
								goto IL_010E;
							case PdfDashStyle.Custom:
								return;
							}
							num2 = 4;
							continue;
						}
						case 4:
							num2 = 2;
							continue;
						case 5:
						{
							this.ᜃ = value;
							PdfDashStyle pdfDashStyle = this.ᜃ;
							num2 = 3;
							continue;
						}
						}
						break;
						IL_00A7:
						this.ᜃ = PdfDashStyle.Solid;
						this.ᜂ = new float[0];
						num2 = 1;
					}
				}
				IL_005B:
				if (true)
				{
				}
				this.ᜂ = new float[] { 3f, 1f, 1f, 1f };
				return;
				IL_007B:
				this.ᜂ = new float[] { 1f, 1f };
				return;
				IL_00C5:
				return;
				IL_010E:
				this.ᜂ = new float[] { 3f, 1f, 1f, 1f, 1f, 1f };
				return;
				IL_013C:
				if (false)
				{
				}
				this.ᜂ = new float[] { 3f, 1f };
			}
		}

		/// <summary>
		/// Gets or sets the line cap of the pen.
		/// </summary>
		// Token: 0x17000BF3 RID: 3059
		// (get) Token: 0x060072EC RID: 29420 RVA: 0x005D278C File Offset: 0x005D178C
		// (set) Token: 0x060072ED RID: 29421 RVA: 0x005D27D0 File Offset: 0x005D17D0
		public PdfLineCap LineCap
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
				int num = 15;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ(PdfNamedAction.b("소\ue68eﾐ\uf692횔\uf696\ue998", num));
				this.ᜄ = value;
			}
		}

		/// <summary>
		/// Gets or sets the line join style of the pen.
		/// </summary>
		/// <value>The line join.</value>
		// Token: 0x17000BF4 RID: 3060
		// (get) Token: 0x060072EE RID: 29422 RVA: 0x005D2830 File Offset: 0x005D1830
		// (set) Token: 0x060072EF RID: 29423 RVA: 0x005D2874 File Offset: 0x005D1874
		public PdfLineJoin LineJoin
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
				this.ᜀ(PdfNamedAction.b("㍾\ue880\ued82\ue084춆\ue688\ue28a\ue38c", num));
				this.ᜅ = value;
			}
		}

		/// <summary>
		/// Gets or sets the width of the pen.
		/// </summary>
		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x060072F0 RID: 29424 RVA: 0x005D28D4 File Offset: 0x005D18D4
		// (set) Token: 0x060072F1 RID: 29425 RVA: 0x005D2918 File Offset: 0x005D1918
		public float Width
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
				return this.ᜆ;
			}
			set
			{
				int num = 4;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ(PdfNamedAction.b("햁\ued83\ue285ﲇ\ue289", num));
				this.ᜆ = value;
			}
		}

		/// <summary>
		/// Gets or sets the miter limit.
		/// </summary>
		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x060072F2 RID: 29426 RVA: 0x005D2978 File Offset: 0x005D1978
		// (set) Token: 0x060072F3 RID: 29427 RVA: 0x005D29BC File Offset: 0x005D19BC
		public float MiterLimit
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
				return this.ᜈ;
			}
			set
			{
				int num = 3;
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.ᜀ(PdfNamedAction.b("첀\uea82\uf184\ue286ﮈ잊\ue48c\ue28e\uf890\ue792", num));
				this.ᜈ = value;
			}
		}

		// Token: 0x060072F4 RID: 29428 RVA: 0x005D2A1C File Offset: 0x005D1A1C
		private PdfPen()
		{
			this.ᜀ = PdfRGBColor.Empty;
			this.ᜂ = new float[0];
			this.ᜆ = 1f;
			base..ctor();
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="color">The color.</param>
		// Token: 0x060072F5 RID: 29429 RVA: 0x005D2A54 File Offset: 0x005D1A54
		public PdfPen(PdfRGBColor color)
		{
			this.ᜀ = PdfRGBColor.Empty;
			this.ᜂ = new float[0];
			this.ᜆ = 1f;
			base..ctor();
			this.Color = color;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="color">Color of the pen.</param>
		/// <param name="width">Width of the pen's line.</param>
		// Token: 0x060072F6 RID: 29430 RVA: 0x005D2A90 File Offset: 0x005D1A90
		public PdfPen(PdfRGBColor color, float width)
			: this(color)
		{
			this.Width = width;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="brush">The brush.</param>
		// Token: 0x060072F7 RID: 29431 RVA: 0x005D2AAC File Offset: 0x005D1AAC
		public PdfPen(PdfBrush brush)
		{
			int num = 9;
			this.ᜀ = PdfRGBColor.Empty;
			this.ᜂ = new float[0];
			this.ᜆ = 1f;
			base..ctor();
			if (brush == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue586ﮈﺊﺌ\ue78e", num));
			}
			this.ᜂ(brush);
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="brush">The brush.</param>
		/// <param name="width">Width of the pen's line.</param>
		// Token: 0x060072F8 RID: 29432 RVA: 0x005D2B0C File Offset: 0x005D1B0C
		public PdfPen(PdfBrush brush, float width)
			: this(brush)
		{
			this.Width = width;
		}

		// Token: 0x060072F9 RID: 29433 RVA: 0x005D2B28 File Offset: 0x005D1B28
		internal PdfPen(PdfRGBColor A_0, bool A_1)
			: this(A_0)
		{
			this.ᜋ = A_1;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="color"></param>
		// Token: 0x060072FA RID: 29434 RVA: 0x005D2B44 File Offset: 0x005D1B44
		public PdfPen(PdfComplexColor color)
		{
			int num = 1;
			this.ᜀ = PdfRGBColor.Empty;
			this.ᜂ = new float[0];
			this.ᜆ = 1f;
			base..ctor();
			PdfColorSpaces colorSpace = color.ColorSpace;
			this.ᜊ = color;
			PdfColorSpaces colorSpace2 = color.ColorSpace;
			this.ᜊ = color;
			if (color is PdfCalRGBColor)
			{
				PdfCalRGBColor pdfCalRGBColor = color as PdfCalRGBColor;
				this.ᜀ = new PdfRGBColor((byte)pdfCalRGBColor.Red, (byte)pdfCalRGBColor.Green, (byte)pdfCalRGBColor.Blue);
				return;
			}
			if (color is PdfCalGrayColor)
			{
				PdfCalGrayColor pdfCalGrayColor = color as PdfCalGrayColor;
				this.ᜀ = new PdfRGBColor((float)((byte)pdfCalGrayColor.Gray));
				this.ᜀ.Gray = Convert.ToSingle(pdfCalGrayColor.Gray);
				return;
			}
			if (color is PdfLabColor)
			{
				PdfLabColor pdfLabColor = color as PdfLabColor;
				this.ᜀ = new PdfRGBColor((byte)pdfLabColor.L, (byte)pdfLabColor.A, (byte)pdfLabColor.B);
				return;
			}
			if (color is PdfICCColor)
			{
				PdfICCColor pdfICCColor = color as PdfICCColor;
				if (pdfICCColor.ColorSpaces.AlternateColorSpace is PdfCalGrayColorSpace)
				{
					this.ᜀ = new PdfRGBColor((float)((byte)pdfICCColor.ColorComponents[0]));
					this.ᜀ.Gray = Convert.ToSingle(pdfICCColor.ColorComponents[0]);
					return;
				}
				if (pdfICCColor.ColorSpaces.AlternateColorSpace is PdfCalRGBColorSpace)
				{
					this.ᜀ = new PdfRGBColor((byte)pdfICCColor.ColorComponents[0], (byte)pdfICCColor.ColorComponents[1], (byte)pdfICCColor.ColorComponents[2]);
					return;
				}
				if (pdfICCColor.ColorSpaces.AlternateColorSpace is PdfLabColorSpace)
				{
					this.ᜀ = new PdfRGBColor((byte)pdfICCColor.ColorComponents[0], (byte)pdfICCColor.ColorComponents[1], (byte)pdfICCColor.ColorComponents[2]);
					return;
				}
				if (!(pdfICCColor.ColorSpaces.AlternateColorSpace is PdfDeviceColorSpace))
				{
					this.ᜀ = new PdfRGBColor((byte)pdfICCColor.ColorComponents[0], (byte)pdfICCColor.ColorComponents[1], (byte)pdfICCColor.ColorComponents[2]);
					return;
				}
				PdfDeviceColorSpace pdfDeviceColorSpace = pdfICCColor.ColorSpaces.AlternateColorSpace as PdfDeviceColorSpace;
				string text = pdfDeviceColorSpace.DeviceColorSpaceType.ToString();
				if (text == PdfNamedAction.b("\u2d7e욀솂", num))
				{
					this.ᜀ = new PdfRGBColor((byte)pdfICCColor.ColorComponents[0], (byte)pdfICCColor.ColorComponents[1], (byte)pdfICCColor.ColorComponents[2]);
					return;
				}
				if (text == PdfNamedAction.b("㡾\uf380\ue282ﲄ풆\uea88\uea8a\ue18c\uea8e", num))
				{
					this.ᜀ = new PdfRGBColor((float)((byte)pdfICCColor.ColorComponents[0]));
					this.ᜀ.Gray = Convert.ToSingle(pdfICCColor.ColorComponents[0]);
					return;
				}
				if (text == PdfNamedAction.b("㱾첀\uda82캄", num))
				{
					this.ᜀ = new PdfRGBColor((float)pdfICCColor.ColorComponents[0], (float)pdfICCColor.ColorComponents[1], (float)pdfICCColor.ColorComponents[2], (float)pdfICCColor.ColorComponents[3]);
					return;
				}
			}
			else
			{
				if (color is PdfSeparationColor)
				{
					PdfSeparationColor pdfSeparationColor = color as PdfSeparationColor;
					this.ᜀ.Gray = (float)pdfSeparationColor.Tint;
					return;
				}
				if (color is PdfKnownColor)
				{
					PdfKnownColor pdfKnownColor = color as PdfKnownColor;
					this.ᜀ.G = (byte)pdfKnownColor.SelectColorIndex;
				}
			}
		}

		/// <summary>
		/// Creates a new object that is a copy of the current instance.
		/// </summary>
		/// <returns>
		/// A new object that is a copy of this instance.
		/// </returns>
		// Token: 0x060072FB RID: 29435 RVA: 0x005D2EC8 File Offset: 0x005D1EC8
		object ICloneable.Clone()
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
			return this.Clone();
		}

		/// <summary>
		/// Clones this instance.
		/// </summary>
		/// <returns>A new pen with the same properties.</returns>
		// Token: 0x060072FC RID: 29436 RVA: 0x005D2F0C File Offset: 0x005D1F0C
		public PdfPen Clone()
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
			return base.MemberwiseClone() as PdfPen;
		}

		// Token: 0x060072FD RID: 29437 RVA: 0x005D2F54 File Offset: 0x005D1F54
		private void ᜂ(PdfBrush A_0)
		{
			PdfSolidBrush pdfSolidBrush;
			for (;;)
			{
				if (true)
				{
				}
				pdfSolidBrush = A_0 as PdfSolidBrush;
				if (pdfSolidBrush != null)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					break;
				}
				goto IL_0047;
			}
			if (false)
			{
			}
			this.Color = pdfSolidBrush.Color;
			return;
			IL_0047:
			this.ᜇ = A_0.Clone();
			this.ᜁ(this.ᜇ);
		}

		// Token: 0x060072FE RID: 29438 RVA: 0x005D2FC0 File Offset: 0x005D1FC0
		private void ᜁ(PdfBrush A_0)
		{
			int num = 4;
			PdfTilingBrush pdfTilingBrush;
			PdfGradientBrush pdfGradientBrush;
			for (;;)
			{
				pdfTilingBrush = A_0 as PdfTilingBrush;
				pdfGradientBrush = A_0 as PdfGradientBrush;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00DF;
					case 1:
						goto IL_0080;
					case 2:
						if (pdfGradientBrush != null)
						{
							num2 = 0;
							continue;
						}
						num2 = 4;
						continue;
					case 3:
						goto IL_0066;
					case 4:
						if (!(A_0 is PdfSolidBrush))
						{
							num2 = 1;
							continue;
						}
						return;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							if (pdfTilingBrush != null)
							{
								num2 = 3;
								continue;
							}
							num2 = 2;
							continue;
						}
						break;
					}
					break;
				}
			}
			IL_0066:
			pdfTilingBrush.Stroking = true;
			return;
			IL_0080:
			if (true)
			{
			}
			throw new ArgumentException(PdfNamedAction.b("힁\uea83\uf585ﶇ憎ﲋ\ue18d\ue28f\ue691\uf193\uf295뢗\uf899\uee9b\ueb9d펟쪡誣", num), PdfNamedAction.b("\ue081\uf683\uf385ﮇ\ue289", num));
			IL_00DF:
			pdfGradientBrush.Stroking = true;
		}

		// Token: 0x060072FF RID: 29439 RVA: 0x005D30B0 File Offset: 0x005D20B0
		private void ᜀ(PdfBrush A_0)
		{
			int num = 11;
			PdfTilingBrush pdfTilingBrush;
			PdfGradientBrush pdfGradientBrush;
			for (;;)
			{
				for (;;)
				{
					pdfTilingBrush = this.ᜇ as PdfTilingBrush;
					pdfGradientBrush = this.ᜇ as PdfGradientBrush;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0072;
						case 1:
							goto IL_0092;
						case 2:
							if (pdfTilingBrush == null)
							{
								num2 = 3;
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
								num2 = 0;
								continue;
							}
							break;
						case 3:
							if (pdfGradientBrush != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_009C;
						}
						break;
					}
				}
			}
			IL_0072:
			pdfTilingBrush.Stroking = false;
			return;
			IL_0092:
			pdfGradientBrush.Stroking = false;
			return;
			IL_009C:
			if (true)
			{
			}
			throw new ArgumentException(PdfNamedAction.b("\udc88\ue58aﺌ搜\ue190\ue392杖\ue596\ued98ﺚ列뾞쎠톢키풦솨薪", num), PdfNamedAction.b("\ueb88力\uf88cﲎ戀", num));
		}

		// Token: 0x06007300 RID: 29440 RVA: 0x005D3184 File Offset: 0x005D2184
		internal bool ᜀ(PdfPen A_0, sprℂ A_1, PdfCanvas.ᜀ A_2, bool A_3, PdfColorSpace A_4, spr᱄ A_5)
		{
			switch (0)
			{
			default:
			{
				bool flag;
				for (;;)
				{
					flag = false;
					int num = 35;
					for (;;)
					{
						PdfBrush pdfBrush2;
						PdfBrush pdfBrush;
						PdfGradientBrush pdfGradientBrush;
						float miterLimit;
						PdfBrush pdfBrush3;
						switch (num)
						{
						case 0:
							if (this.Width != A_0.Width)
							{
								num = 40;
								continue;
							}
							goto IL_0320;
						case 1:
							if (this.ᜉ != A_4)
							{
								num = 18;
								continue;
							}
							return flag;
						case 2:
							num = 16;
							continue;
						case 3:
							if (this.Colorspaces == null)
							{
								num = 28;
								continue;
							}
							A_1.ᜀ(this.Color, A_4, true, true);
							flag = true;
							num = 47;
							continue;
						case 4:
							return flag;
						case 5:
							if (A_0 == null)
							{
								num = 29;
								continue;
							}
							num = 49;
							continue;
						case 6:
							pdfBrush = pdfBrush2.Clone();
							this.ᜁ(pdfBrush);
							pdfGradientBrush = pdfBrush as PdfGradientBrush;
							num = 37;
							continue;
						case 7:
							return flag;
						case 8:
							if (!A_3)
							{
								num = 43;
								continue;
							}
							goto IL_0341;
						case 9:
							goto IL_0341;
						case 10:
						{
							spr᱄ spr᱄;
							if (spr᱄ == null)
							{
								goto IL_0377;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_019A;
							default:
								if (false)
								{
								}
								num = 45;
								continue;
							}
							break;
						}
						case 11:
							if (this.LineJoin != A_0.LineJoin)
							{
								num = 19;
								continue;
							}
							goto IL_0243;
						case 12:
							if (this.LineCap != A_0.LineCap)
							{
								num = 9;
								continue;
							}
							goto IL_0487;
						case 13:
							A_1.ᜇ(miterLimit);
							flag = true;
							num = 46;
							continue;
						case 14:
							if (!A_3)
							{
								num = 23;
								continue;
							}
							goto IL_03D7;
						case 15:
							if (pdfBrush2 != null)
							{
								num = 6;
								continue;
							}
							num = 3;
							continue;
						case 16:
							if (this.MiterLimit != A_0.MiterLimit)
							{
								num = 41;
								continue;
							}
							goto IL_04AB;
						case 17:
							if (!(this.Color != A_0.Color))
							{
								num = 25;
								continue;
							}
							goto IL_03D7;
						case 18:
							goto IL_03D7;
						case 19:
							goto IL_014F;
						case 20:
							pdfBrush3 = null;
							goto IL_0267;
						case 21:
							goto IL_04CF;
						case 22:
							if (!A_3)
							{
								num = 36;
								continue;
							}
							goto IL_014F;
						case 23:
							num = 17;
							continue;
						case 24:
							num = 1;
							continue;
						case 25:
							num = 30;
							continue;
						case 26:
							goto IL_0377;
						case 27:
							if (!A_3)
							{
								num = 2;
								continue;
							}
							goto IL_0391;
						case 28:
							A_1.ᜁ(this.Color, A_4, true);
							flag = true;
							num = 7;
							continue;
						case 29:
							num = 20;
							continue;
						case 30:
							if (this.Brush == A_0.Brush)
							{
								num = 24;
								continue;
							}
							goto IL_03D7;
						case 31:
							if (miterLimit > 0f)
							{
								num = 13;
								continue;
							}
							goto IL_04AB;
						case 32:
							if (true)
							{
							}
							if (!A_3)
							{
								num = 38;
								continue;
							}
							goto IL_0180;
						case 33:
							goto IL_0487;
						case 34:
							goto IL_019A;
						case 35:
							if (A_0 == null)
							{
								num = 42;
								continue;
							}
							goto IL_04CF;
						case 36:
							num = 11;
							continue;
						case 37:
							if (pdfGradientBrush != null)
							{
								num = 44;
								continue;
							}
							goto IL_0464;
						case 38:
							num = 0;
							continue;
						case 39:
							goto IL_0464;
						case 40:
							goto IL_0180;
						case 41:
							goto IL_0391;
						case 42:
							A_3 = true;
							flag = true;
							num = 21;
							continue;
						case 43:
							num = 12;
							continue;
						case 44:
						{
							spr᱄ spr᱄ = pdfGradientBrush.Matrix;
							num = 10;
							continue;
						}
						case 45:
						{
							spr᱄ spr᱄;
							A_5.ᜀ(spr᱄);
							num = 26;
							continue;
						}
						case 46:
							goto IL_04AB;
						case 47:
							return flag;
						case 48:
							goto IL_0243;
						case 49:
							pdfBrush3 = A_0.Brush;
							goto IL_0267;
						}
						break;
						IL_014F:
						A_1.ᜀ(this.LineJoin);
						flag = true;
						num = 48;
						continue;
						IL_0180:
						A_1.ᜅ(this.Width);
						flag = true;
						num = 34;
						continue;
						IL_0243:
						num = 8;
						continue;
						IL_0267:
						PdfBrush pdfBrush4 = pdfBrush3;
						flag |= pdfBrush.MonitorChanges(pdfBrush4, A_1, A_2, A_3, A_4);
						num = 4;
						continue;
						IL_0320:
						num = 22;
						continue;
						IL_019A:
						goto IL_0320;
						IL_0341:
						A_1.ᜀ(this.LineCap);
						flag = true;
						num = 33;
						continue;
						IL_0377:
						pdfGradientBrush.Matrix = A_5;
						num = 39;
						continue;
						IL_0391:
						miterLimit = this.MiterLimit;
						num = 31;
						continue;
						IL_03D7:
						pdfBrush2 = this.ᜇ;
						num = 15;
						continue;
						IL_0464:
						num = 5;
						continue;
						IL_0487:
						num = 27;
						continue;
						IL_04AB:
						num = 14;
						continue;
						IL_04CF:
						flag = this.ᜀ(A_0, A_3, A_1);
						num = 32;
					}
				}
				return flag;
			}
			}
		}

		// Token: 0x06007301 RID: 29441 RVA: 0x005D371C File Offset: 0x005D271C
		internal bool ᜀ(PdfPen A_0, sprℂ A_1, PdfCanvas.ᜀ A_2, bool A_3, PdfColorSpace A_4, spr᱄ A_5, bool A_6)
		{
			switch (0)
			{
			default:
			{
				bool flag;
				for (;;)
				{
					flag = false;
					int num = 8;
					for (;;)
					{
						PdfBrush pdfBrush2;
						PdfBrush pdfBrush;
						PdfGradientBrush pdfGradientBrush;
						float miterLimit;
						PdfBrush pdfBrush3;
						switch (num)
						{
						case 0:
							num = 48;
							continue;
						case 1:
							if (!A_3)
							{
								num = 26;
								continue;
							}
							goto IL_0476;
						case 2:
							A_1.ᜀ(this.Color, A_4, true, true, true, true);
							flag = true;
							num = 45;
							continue;
						case 3:
							goto IL_0202;
						case 4:
							pdfBrush = pdfBrush2.Clone();
							this.ᜁ(pdfBrush);
							pdfGradientBrush = pdfBrush as PdfGradientBrush;
							num = 43;
							continue;
						case 5:
							num = 9;
							continue;
						case 6:
							if (this.Colorspaces is PdfKnownColor)
							{
								num = 2;
								continue;
							}
							A_1.ᜀ(this.Color, A_4, true, true, true);
							flag = true;
							num = 50;
							continue;
						case 7:
							goto IL_035F;
						case 8:
							if (A_0 == null)
							{
								num = 44;
								continue;
							}
							goto IL_05AA;
						case 9:
							if (this.Width != A_0.Width)
							{
								num = 40;
								continue;
							}
							goto IL_035F;
						case 10:
							if (this.Colorspaces == null)
							{
								num = 25;
								continue;
							}
							num = 6;
							continue;
						case 11:
							goto IL_02B7;
						case 12:
							A_1.ᜇ(miterLimit);
							flag = true;
							num = 34;
							continue;
						case 13:
							num = 16;
							continue;
						case 14:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_040D;
							default:
								if (false)
								{
								}
								num = 52;
								continue;
							}
							break;
						case 15:
							goto IL_0383;
						case 16:
							if (this.Brush == A_0.Brush)
							{
								num = 36;
								continue;
							}
							goto IL_0383;
						case 17:
							if (this.ᜉ != A_4)
							{
								num = 15;
								continue;
							}
							return flag;
						case 18:
							goto IL_0266;
						case 19:
							goto IL_0309;
						case 20:
							if (A_0 == null)
							{
								num = 0;
								continue;
							}
							num = 23;
							continue;
						case 21:
							if (miterLimit > 0f)
							{
								num = 12;
								continue;
							}
							goto IL_0455;
						case 22:
							goto IL_0476;
						case 23:
							pdfBrush3 = A_0.Brush;
							goto IL_02E5;
						case 24:
							if (!A_3)
							{
								num = 37;
								continue;
							}
							goto IL_0202;
						case 25:
							A_1.ᜁ(this.Color, A_4, true);
							flag = true;
							num = 46;
							continue;
						case 26:
							num = 51;
							continue;
						case 27:
							goto IL_05AA;
						case 28:
							if (!A_3)
							{
								num = 14;
								continue;
							}
							goto IL_0383;
						case 29:
							return flag;
						case 30:
							num = 49;
							continue;
						case 31:
							if (this.LineJoin != A_0.LineJoin)
							{
								num = 3;
								continue;
							}
							goto IL_0266;
						case 32:
						{
							spr᱄ spr᱄ = pdfGradientBrush.Matrix;
							num = 39;
							continue;
						}
						case 33:
							if (pdfBrush2 != null)
							{
								num = 4;
								continue;
							}
							num = 10;
							continue;
						case 34:
							goto IL_0455;
						case 35:
							goto IL_052F;
						case 36:
							num = 17;
							continue;
						case 37:
							num = 31;
							continue;
						case 38:
							if (!A_3)
							{
								num = 30;
								continue;
							}
							goto IL_052F;
						case 39:
						{
							spr᱄ spr᱄;
							if (spr᱄ != null)
							{
								num = 47;
								continue;
							}
							goto IL_040D;
						}
						case 40:
							goto IL_03EE;
						case 41:
							if (!A_3)
							{
								num = 5;
								continue;
							}
							goto IL_03EE;
						case 42:
							goto IL_040D;
						case 43:
							if (pdfGradientBrush != null)
							{
								num = 32;
								continue;
							}
							goto IL_0309;
						case 44:
							A_3 = true;
							flag = true;
							num = 27;
							continue;
						case 45:
							return flag;
						case 46:
							return flag;
						case 47:
						{
							spr᱄ spr᱄;
							A_5.ᜀ(spr᱄);
							num = 42;
							continue;
						}
						case 48:
							if (true)
							{
							}
							pdfBrush3 = null;
							goto IL_02E5;
						case 49:
							if (this.LineCap != A_0.LineCap)
							{
								num = 35;
								continue;
							}
							goto IL_02B7;
						case 50:
							return flag;
						case 51:
							if (this.MiterLimit != A_0.MiterLimit)
							{
								num = 22;
								continue;
							}
							goto IL_0455;
						case 52:
							if (!(this.Color != A_0.Color))
							{
								num = 13;
								continue;
							}
							goto IL_0383;
						}
						break;
						IL_0202:
						A_1.ᜀ(this.LineJoin);
						flag = true;
						num = 18;
						continue;
						IL_0266:
						num = 38;
						continue;
						IL_02B7:
						num = 1;
						continue;
						IL_02E5:
						PdfBrush pdfBrush4 = pdfBrush3;
						flag |= pdfBrush.MonitorChanges(pdfBrush4, A_1, A_2, A_3, A_4);
						num = 29;
						continue;
						IL_0309:
						num = 20;
						continue;
						IL_035F:
						num = 24;
						continue;
						IL_0383:
						pdfBrush2 = this.ᜇ;
						num = 33;
						continue;
						IL_03EE:
						A_1.ᜅ(this.Width);
						flag = true;
						num = 7;
						continue;
						IL_040D:
						pdfGradientBrush.Matrix = A_5;
						num = 19;
						continue;
						IL_0455:
						num = 28;
						continue;
						IL_0476:
						miterLimit = this.MiterLimit;
						num = 21;
						continue;
						IL_052F:
						A_1.ᜀ(this.LineCap);
						flag = true;
						num = 11;
						continue;
						IL_05AA:
						flag = this.ᜀ(A_0, A_3, A_1);
						num = 41;
					}
				}
				return flag;
			}
			}
		}

		// Token: 0x06007302 RID: 29442 RVA: 0x005D3D04 File Offset: 0x005D2D04
		internal float[] ᜁ()
		{
			float[] array;
			for (;;)
			{
				for (;;)
				{
					array = this.DashPattern.Clone() as float[];
					int num = 0;
					int num2 = 0;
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
								if (false)
								{
								}
								goto IL_0051;
							}
							break;
						case 1:
							goto IL_0071;
						case 2:
							if (num >= array.Length)
							{
								num2 = 1;
								continue;
							}
							array[num] *= this.Width;
							num++;
							num2 = 3;
							continue;
						case 3:
							goto IL_0051;
						}
						break;
						IL_0051:
						num2 = 2;
					}
				}
			}
			IL_0071:
			if (true)
			{
			}
			return array;
		}

		// Token: 0x06007303 RID: 29443 RVA: 0x005D3DB8 File Offset: 0x005D2DB8
		private bool ᜀ(PdfPen A_0, bool A_1, sprℂ A_2)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					A_1 |= (this.DashOffset != A_0.DashOffset) | (this.DashPattern != A_0.DashPattern) | (this.DashStyle != A_0.DashStyle) | (this.Width != A_0.Width);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0107;
					default:
						if (false)
						{
						}
						num = 5;
						continue;
					}
					break;
				case 2:
					goto IL_0043;
				case 3:
					if (A_1)
					{
						num = 6;
						continue;
					}
					return A_1;
				case 4:
					return A_1;
				case 5:
					if (true)
					{
					}
					goto IL_0043;
				case 6:
				{
					float width = this.Width;
					float[] array = this.ᜁ();
					A_2.ᜀ(array, this.DashOffset * width);
					goto IL_0107;
				}
				}
				if (A_0 != null)
				{
					num = 0;
					continue;
				}
				A_1 = true;
				num = 2;
				continue;
				IL_0043:
				num = 3;
				continue;
				IL_0107:
				num = 4;
			}
			return A_1;
		}

		// Token: 0x06007304 RID: 29444 RVA: 0x005D3EDC File Offset: 0x005D2EDC
		private void ᜀ(string A_0)
		{
			int num = 19;
			while (this.ᜋ)
			{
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
					throw new ArgumentException(PdfNamedAction.b("얐ﮒ\uf094랖\uf098\uf69a\uf09c\uea9e햠슢잤쮦첨讪슬춮\udbb0횲횴쎶馸\ud8ba\udcbc톾\ue1c0귂\uaac4돆\ue9c8꧊\ua8cc\uefce닐믒듔맖뻘뻚맜", num), A_0);
				}
			}
		}

		// Token: 0x04005E5F RID: 24159
		private PdfRGBColor ᜀ;

		// Token: 0x04005E60 RID: 24160
		private float ᜁ;

		// Token: 0x04005E61 RID: 24161
		private float[] ᜂ;

		// Token: 0x04005E62 RID: 24162
		private PdfDashStyle ᜃ;

		// Token: 0x04005E63 RID: 24163
		private int \u2609\u0089\u0086\u008E;

		// Token: 0x04005E64 RID: 24164
		private PdfLineCap ᜄ;

		// Token: 0x04005E65 RID: 24165
		private int[] \u25D8\u009C\u009B\u0096;

		// Token: 0x04005E66 RID: 24166
		private PdfLineJoin ᜅ;

		// Token: 0x04005E67 RID: 24167
		private float ᜆ;

		// Token: 0x04005E68 RID: 24168
		private PdfBrush ᜇ;

		// Token: 0x04005E69 RID: 24169
		private float ᜈ;

		// Token: 0x04005E6A RID: 24170
		private PdfColorSpace ᜉ;

		// Token: 0x04005E6B RID: 24171
		private PdfComplexColor ᜊ;

		// Token: 0x04005E6C RID: 24172
		private bool ᜋ;
	}
}
