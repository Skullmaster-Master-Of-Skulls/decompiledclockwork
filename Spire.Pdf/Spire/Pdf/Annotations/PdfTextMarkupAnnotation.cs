using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the text markup annotation.
	/// </summary>
	// Token: 0x020000ED RID: 237
	public class PdfTextMarkupAnnotation : PdfAnnotation
	{
		/// <summary>
		/// Gets or sets TextMarkupAnnotationType .
		/// </summary>
		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060007E6 RID: 2022 RVA: 0x000A74BC File Offset: 0x000A64BC
		// (set) Token: 0x060007E7 RID: 2023 RVA: 0x000A7500 File Offset: 0x000A6500
		public PdfTextMarkupAnnotationType TextMarkupAnnotationType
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ = value;
			}
		}

		/// <summary>
		/// Gets or sets text markup color.
		/// </summary>
		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060007E8 RID: 2024 RVA: 0x000A7544 File Offset: 0x000A6544
		// (set) Token: 0x060007E9 RID: 2025 RVA: 0x000A7588 File Offset: 0x000A6588
		public PdfRGBColor TextMarkupColor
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
				this.ᜃ = value;
			}
		}

		/// <summary>
		/// Initializes new instance of  class.
		/// </summary>
		// Token: 0x060007EA RID: 2026 RVA: 0x000A75CC File Offset: 0x000A65CC
		public PdfTextMarkupAnnotation()
		{
		}

		/// <summary>
		/// Initializes new instance of  class.
		/// </summary>
		/// <param name="markupTitle">The markup annotation title.</param>
		/// <param name="text">The string specifies the text of the annotation.</param>
		/// <param name="markupText">The string specifies the markup text of the annotation.</param>
		/// <param name="point">The location of the markup text annotation.</param>
		/// <param name="pdfFont">The  specifies the text appearance of the markup text annotation.</param>
		// Token: 0x060007EB RID: 2027 RVA: 0x000A75EC File Offset: 0x000A65EC
		public PdfTextMarkupAnnotation(string markupTitle, string text, string markupText, PointF point, PdfFontBase pdfFont)
		{
			base.Text = text;
			this.ᜄ = markupTitle;
			this.ᜇ = pdfFont;
			this.ᜅ = this.ᜇ.MeasureString(markupText);
			this.ᜆ = point;
			this.ᜆ.X = this.ᜆ.X + 25f;
			this.ᜆ.Y = 800f - this.ᜆ.Y;
			this.Initialize();
		}

		/// <summary>
		/// Initializes new instance of  class.
		/// </summary>
		/// <param name="rectangle">The bounds of the annotation.</param>
		// Token: 0x060007EC RID: 2028 RVA: 0x000A7674 File Offset: 0x000A6674
		public PdfTextMarkupAnnotation(RectangleF rectangle)
			: base(rectangle)
		{
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x000A7694 File Offset: 0x000A6694
		protected override void Initialize()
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
			base.Initialize();
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x000A76D8 File Offset: 0x000A66D8
		protected override void Save()
		{
			int num = 4;
			switch (0)
			{
			default:
			{
				spr\u2077 spr_u;
				for (;;)
				{
					IL_0050:
					base.Save();
					spr_u = new spr\u2077();
					PdfRGBColor textMarkupColor = this.TextMarkupColor;
					int num2 = 2;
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
							if (true)
							{
							}
							switch (num2)
							{
							case 0:
							{
								float num3 = (float)this.TextMarkupColor.R / 255f;
								float num4 = (float)this.TextMarkupColor.G / 255f;
								float num5 = (float)this.TextMarkupColor.B / 255f;
								spr_u.ᜀ(0, new spr\u22BC(num3));
								spr_u.ᜀ(1, new spr\u22BC(num4));
								spr_u.ᜀ(2, new spr\u22BC(num5));
								num2 = 1;
								continue;
							}
							case 1:
								goto IL_0117;
							case 2:
								goto IL_0077;
							}
							goto IL_0050;
						}
						IL_0077:
						if (textMarkupColor.IsEmpty)
						{
							goto IL_008B;
						}
						num2 = 0;
					}
				}
				IL_008B:
				throw new Exception(PdfNamedAction.b("횁\ue183ﺅﲇ잉\ued8bﲍﮏ\ue791\ue493햕\uf797\uf699\uf39b\uec9d肟쮡힣蚥욧얩\ud8ab躭\udeaf잱\ud8b3\udab5", num));
				IL_0117:
				base.Dictionary.ᜁ(PdfNamedAction.b("톁\uf183\ue485ﲇ\uf389ﲋ\ueb8d", num), new spr\u2017(this.ᜀ));
				base.Dictionary.ᜁ(PdfNamedAction.b("펁\uf183\ue785\uec87\uda89\ue38b\ue78dﺏ\ue691\ue793", num), this.ᜂ);
				base.Dictionary.ᜁ(PdfNamedAction.b("솁", num), spr_u);
				base.Dictionary.ᜂ(PdfNamedAction.b("횁", num), this.ᜄ);
				base.Dictionary.ᜀ(PdfNamedAction.b("솁얃", num), 0.5f);
				return;
			}
			}
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x000A78A0 File Offset: 0x000A68A0
		internal void ᜀ(SizeF A_0)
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
			float[] array = new float[8];
			float x = base.Location.X;
			float y = base.Location.Y;
			float width = A_0.Width;
			float height = A_0.Height;
			array[0] = x;
			array[1] = height - y;
			array[2] = x + this.ᜅ.Width;
			array[3] = height - y;
			array[4] = x;
			array[5] = array[1] - this.ᜅ.Height;
			array[6] = x + this.ᜅ.Width;
			array[7] = array[5];
			this.ᜂ = new spr\u2077(array);
		}

		// Token: 0x040007AE RID: 1966
		private new PdfTextMarkupAnnotationType ᜀ;

		// Token: 0x040007AF RID: 1967
		private long[] \u2593\u0086\u009B\u0088;

		// Token: 0x040007B0 RID: 1968
		private long \u25D8\u0090\u009E\u0092;

		// Token: 0x040007B1 RID: 1969
		private int \u25D9\u0082\u008A\u00A3;

		// Token: 0x040007B2 RID: 1970
		private new int[] ᜁ = new int[8];

		// Token: 0x040007B3 RID: 1971
		private spr\u2077 ᜂ;

		// Token: 0x040007B4 RID: 1972
		private PdfRGBColor ᜃ;

		// Token: 0x040007B5 RID: 1973
		private string ᜄ;

		// Token: 0x040007B6 RID: 1974
		private SizeF ᜅ;

		// Token: 0x040007B7 RID: 1975
		private PointF ᜆ;

		// Token: 0x040007B8 RID: 1976
		private PdfFontBase ᜇ;
	}
}
