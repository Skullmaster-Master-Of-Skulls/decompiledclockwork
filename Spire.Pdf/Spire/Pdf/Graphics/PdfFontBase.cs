using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents the font.
	/// </summary>
	// Token: 0x02000EE0 RID: 3808
	public abstract class PdfFontBase : sprℓ, spr\u24C6
	{
		// Token: 0x06006FD4 RID: 28628 RVA: 0x005ADED0 File Offset: 0x005ACED0
		protected PdfFontBase(float size)
		{
			this.ᜁ = size;
		}

		// Token: 0x06006FD5 RID: 28629 RVA: 0x005ADEEC File Offset: 0x005ACEEC
		protected PdfFontBase(float size, PdfFontStyle style)
			: this(size)
		{
			this.SetStyle(style);
		}

		/// <summary>
		/// Gets the name.
		/// </summary>
		/// <value>The name.</value>
		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x06006FD6 RID: 28630 RVA: 0x005ADF08 File Offset: 0x005ACF08
		public string Name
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
				return this.Metrics.ᜂ;
			}
		}

		/// <summary>
		/// Gets the size.
		/// </summary>
		/// <value>The size.</value>
		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x06006FD7 RID: 28631 RVA: 0x005ADF50 File Offset: 0x005ACF50
		public float Size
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
		}

		/// <summary>
		/// Gets the height of the font in points.
		/// </summary>
		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x06006FD8 RID: 28632 RVA: 0x005ADF94 File Offset: 0x005ACF94
		public float Height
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
				return this.Metrics.ᜂ(null);
			}
		}

		/// <summary>
		/// Gets the style information for this font.
		/// </summary>
		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x06006FD9 RID: 28633 RVA: 0x005ADFDC File Offset: 0x005ACFDC
		public PdfFontStyle Style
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

		/// <summary>
		/// Gets a value indicating whether this  is bold.
		/// </summary>
		/// <value><c>true</c> if bold; otherwise, <c>false</c>.</value>
		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x06006FDA RID: 28634 RVA: 0x005AE020 File Offset: 0x005AD020
		public bool Bold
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
				return (this.Style & PdfFontStyle.Bold) > PdfFontStyle.Regular;
			}
		}

		/// <summary>
		/// Gets a value indicating whether this  is italic.
		/// </summary>
		/// <value><c>true</c> if italic; otherwise, <c>false</c>.</value>
		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x06006FDB RID: 28635 RVA: 0x005AE068 File Offset: 0x005AD068
		public bool Italic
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
				return (this.Style & PdfFontStyle.Italic) > PdfFontStyle.Regular;
			}
		}

		/// <summary>
		/// Gets a value indicating whether this  is strikeout.
		/// </summary>
		/// <value><c>true</c> if strikeout; otherwise, <c>false</c>.</value>
		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x06006FDC RID: 28636 RVA: 0x005AE0B0 File Offset: 0x005AD0B0
		public bool Strikeout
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
				return (this.Style & PdfFontStyle.Strikeout) > PdfFontStyle.Regular;
			}
		}

		/// <summary>
		/// Gets a value indicating whether this  is underline.
		/// </summary>
		/// <value><c>true</c> if underline; otherwise, <c>false</c>.</value>
		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x06006FDD RID: 28637 RVA: 0x005AE0F8 File Offset: 0x005AD0F8
		public bool Underline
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
				return (this.Style & PdfFontStyle.Underline) > PdfFontStyle.Regular;
			}
		}

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x06006FDE RID: 28638 RVA: 0x005AE140 File Offset: 0x005AD140
		// (set) Token: 0x06006FDF RID: 28639 RVA: 0x005AE184 File Offset: 0x005AD184
		internal sprᦂ Metrics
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
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜃ = value;
			}
		}

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x06006FE0 RID: 28640 RVA: 0x005AE1C8 File Offset: 0x005AD1C8
		// (set) Token: 0x06006FE1 RID: 28641 RVA: 0x005AE20C File Offset: 0x005AD20C
		internal string InternalFontName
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
				return this.ᜅ;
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
				this.ᜅ = value;
			}
		}

		/// <summary>
		/// Measures a string by using this font.
		/// </summary>
		/// <param name="text">Text to be measured.</param>
		/// <returns>Size of the text.</returns>
		// Token: 0x06006FE2 RID: 28642 RVA: 0x005AE250 File Offset: 0x005AD250
		public SizeF MeasureString(string text)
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
			return this.MeasureString(text, null);
		}

		/// <summary>
		/// Measures a string by using this font.
		/// </summary>
		/// <param name="text">Text to be measured.</param>
		/// <param name="format">PdfStringFormat that represents formatting information, such as line spacing, for the string.</param>
		/// <returns>Size of the text.</returns>
		// Token: 0x06006FE3 RID: 28643 RVA: 0x005AE294 File Offset: 0x005AD294
		public SizeF MeasureString(string text, PdfStringFormat format)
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
			int num = 0;
			int num2 = 0;
			return this.MeasureString(text, format, out num, out num2);
		}

		/// <summary>
		/// Measures a string by using this font.
		/// </summary>
		/// <param name="text">Text to be measured.</param>
		/// <param name="format">PdfStringFormat that represents formatting information, such as line spacing, for the string.</param>
		/// <param name="charactersFitted">Number of characters in the string.</param>
		/// <param name="linesFilled">Number of text lines in the string.</param>
		/// <returns>Size of the text.</returns>
		// Token: 0x06006FE4 RID: 28644 RVA: 0x005AE2E0 File Offset: 0x005AD2E0
		public SizeF MeasureString(string text, PdfStringFormat format, out int charactersFitted, out int linesFilled)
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
			return this.MeasureString(text, 0f, format, out charactersFitted, out linesFilled);
		}

		/// <summary>
		/// Measures a string by using this font.
		/// </summary>
		/// <param name="text">Text to be measured.</param>
		/// <param name="width">Maximum width of the string in points.</param>
		/// <returns>Size of the text.</returns>
		// Token: 0x06006FE5 RID: 28645 RVA: 0x005AE32C File Offset: 0x005AD32C
		public SizeF MeasureString(string text, float width)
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
			return this.MeasureString(text, width, null);
		}

		/// <summary>
		/// Measures a string by using this font.
		/// </summary>
		/// <param name="text">Text to be measured.</param>
		/// <param name="width">Maximum width of the string in points.</param>
		/// <param name="format">PdfStringFormat that represents formatting information, such as line spacing, for the string.</param>
		/// <returns>Size of the text.</returns>
		// Token: 0x06006FE6 RID: 28646 RVA: 0x005AE370 File Offset: 0x005AD370
		public SizeF MeasureString(string text, float width, PdfStringFormat format)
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
			int num = 0;
			int num2 = 0;
			return this.MeasureString(text, width, format, out num, out num2);
		}

		/// <summary>
		/// Measures a string by using this font.
		/// </summary>
		/// <param name="text">Text to be measured.</param>
		/// <param name="width">Maximum width of the string in points.</param>
		/// <param name="format">PdfStringFormat that represents formatting information, such as line spacing, for the string.</param>
		/// <param name="charactersFitted">Number of characters in the string.</param>
		/// <param name="linesFilled">Number of text lines in the string.</param>
		/// <returns>Size of the text.</returns>
		// Token: 0x06006FE7 RID: 28647 RVA: 0x005AE3BC File Offset: 0x005AD3BC
		public SizeF MeasureString(string text, float width, PdfStringFormat format, out int charactersFitted, out int linesFilled)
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
			SizeF sizeF = new SizeF(width, 0f);
			return this.MeasureString(text, sizeF, format, out charactersFitted, out linesFilled);
		}

		/// <summary>
		/// Measures a string by using this font.
		/// </summary>
		/// <param name="text">Text to be measured.</param>
		/// <param name="layoutArea">SizeF structure that specifies the maximum layout area for the text in points.</param>
		/// <returns>Size of the text.</returns>
		// Token: 0x06006FE8 RID: 28648 RVA: 0x005AE414 File Offset: 0x005AD414
		public SizeF MeasureString(string text, SizeF layoutArea)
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
			return this.MeasureString(text, layoutArea, null);
		}

		/// <summary>
		/// Measures a string by using this font.
		/// </summary>
		/// <param name="text">Text to be measured.</param>
		/// <param name="layoutArea">SizeF structure that specifies the maximum layout area for the text in points.</param>
		/// <param name="format">PdfStringFormat that represents formatting information, such as line spacing, for the string.</param>
		/// <returns>Size of the text.</returns>
		// Token: 0x06006FE9 RID: 28649 RVA: 0x005AE458 File Offset: 0x005AD458
		public SizeF MeasureString(string text, SizeF layoutArea, PdfStringFormat format)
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
			int num = 0;
			int num2 = 0;
			return this.MeasureString(text, layoutArea, format, out num, out num2);
		}

		/// <summary>
		/// Measures a string by using this font.
		/// </summary>
		/// <param name="text">Text to be measured.</param>
		/// <param name="layoutArea">SizeF structure that specifies the maximum layout area for the text in points.</param>
		/// <param name="format">PdfStringFormat that represents formatting information, such as line spacing, for the string.</param>
		/// <param name="charactersFitted">Number of characters in the string.</param>
		/// <param name="linesFilled">Number of text lines in the string.</param>
		/// <returns>Size of the text.</returns>
		// Token: 0x06006FEA RID: 28650 RVA: 0x005AE4A4 File Offset: 0x005AD4A4
		public SizeF MeasureString(string text, SizeF layoutArea, PdfStringFormat format, out int charactersFitted, out int linesFilled)
		{
			int num = 13;
			int num2 = 1;
			PdfStringLayoutResult pdfStringLayoutResult;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					charactersFitted = ((pdfStringLayoutResult.Remainder == null) ? text.Length : (text.Length - pdfStringLayoutResult.Remainder.Length));
					if (true)
					{
					}
					num2 = 2;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_00BF;
					}
					break;
				case 3:
					goto IL_003E;
				}
				if (text == null)
				{
					num2 = 3;
				}
				else
				{
					PdfStringLayouter pdfStringLayouter = new PdfStringLayouter();
					pdfStringLayoutResult = pdfStringLayouter.Layout(text, this, format, layoutArea);
					num2 = 0;
				}
			}
			IL_003E:
			throw new ArgumentNullException(PdfNamedAction.b("ﾊ\ue88c\uf78e\ue590", num));
			IL_00BF:
			if (false)
			{
			}
			linesFilled = (pdfStringLayoutResult.Empty ? 0 : pdfStringLayoutResult.Lines.Length);
			return pdfStringLayoutResult.ActualSize;
		}

		/// <summary>
		/// Gets Pdf primitive representing the font.
		/// </summary>
		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x06006FEB RID: 28651 RVA: 0x005AE598 File Offset: 0x005AD598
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
				return this.ᜄ;
			}
		}

		// Token: 0x06006FEC RID: 28652 RVA: 0x005AE5DC File Offset: 0x005AD5DC
		bool spr\u24C6.EqualsTo(spr\u24C6 obj)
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
			return this.EqualsToFont(obj as PdfFontBase);
		}

		// Token: 0x06006FED RID: 28653 RVA: 0x005AE628 File Offset: 0x005AD628
		spr\u23E2 spr\u24C6.GetInternals()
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
			return this.ᜄ;
		}

		// Token: 0x06006FEE RID: 28654 RVA: 0x005AE66C File Offset: 0x005AD66C
		void spr\u24C6.SetInternals(spr\u23E2 internals)
		{
			int num = 17;
			while (internals == null)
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
					throw new ArgumentNullException(PdfNamedAction.b("\ue68eﾐ\ue792\uf094\ue596\uf798漢\uf19c\uec9e", num));
				}
			}
			if (true)
			{
			}
			this.ᜄ = internals;
		}

		// Token: 0x06006FEF RID: 28655
		protected abstract bool EqualsToFont(PdfFontBase font);

		// Token: 0x06006FF0 RID: 28656
		protected internal abstract float GetCharWidth(char charCode, PdfStringFormat format);

		// Token: 0x06006FF1 RID: 28657
		protected internal abstract float GetLineWidth(string line, PdfStringFormat format);

		// Token: 0x06006FF2 RID: 28658 RVA: 0x005AE6D0 File Offset: 0x005AD6D0
		protected void SetStyle(PdfFontStyle style)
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
			this.ᜂ = style;
		}

		// Token: 0x06006FF3 RID: 28659 RVA: 0x005AE714 File Offset: 0x005AD714
		protected float ApplyFormatSettings(string line, PdfStringFormat format, float width)
		{
			int num = 18;
			int num2 = 5;
			for (;;)
			{
				float num3;
				switch (num2)
				{
				case 0:
					return num3;
				case 1:
					if (width > 0f)
					{
						num2 = 9;
						continue;
					}
					return num3;
				case 2:
					if (format != null)
					{
						num2 = 3;
						continue;
					}
					return num3;
				case 3:
					num2 = 1;
					continue;
				case 4:
					if (format.WordSpacing != 0f)
					{
						num2 = 7;
						continue;
					}
					return num3;
				case 6:
					if (true)
					{
					}
					goto IL_011D;
				case 7:
				{
					char[] array = spr\u1D58.ᜄ;
					int num4 = spr\u1D58.ᜀ(line, array);
					num3 += (float)num4 * format.WordSpacing;
					num2 = 0;
					continue;
				}
				case 8:
					goto IL_0054;
				case 9:
					num2 = 10;
					continue;
				case 10:
					if (format.CharacterSpacing != 0f)
					{
						num2 = 11;
						continue;
					}
					goto IL_011D;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004C;
					default:
						if (false)
						{
						}
						num3 += (float)(line.Length - 1) * format.CharacterSpacing;
						num2 = 6;
						continue;
					}
					break;
				}
				goto IL_0049;
				IL_004C:
				num2 = 8;
				continue;
				IL_0049:
				if (line == null)
				{
					goto IL_004C;
				}
				num3 = width;
				num2 = 2;
				continue;
				IL_011D:
				num2 = 4;
			}
			IL_0054:
			throw new ArgumentNullException(PdfNamedAction.b("ﲏﮑ望\uf395", num));
		}

		// Token: 0x06006FF4 RID: 28660 RVA: 0x005AE894 File Offset: 0x005AD894
		// Note: this type is marked as 'beforefieldinit'.
		static PdfFontBase()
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
			PdfFontBase.s_syncObject = new object();
		}

		// Token: 0x04005D19 RID: 23833
		internal const float ᜀ = 0.001f;

		// Token: 0x04005D1A RID: 23834
		protected static object s_syncObject;

		// Token: 0x04005D1B RID: 23835
		private float ᜁ;

		// Token: 0x04005D1C RID: 23836
		private bool[] \u2593\u00A5\u0098\u00A4;

		// Token: 0x04005D1D RID: 23837
		private PdfFontStyle ᜂ;

		// Token: 0x04005D1E RID: 23838
		private sprᦂ ᜃ;

		// Token: 0x04005D1F RID: 23839
		private spr\u23E2 ᜄ;

		// Token: 0x04005D20 RID: 23840
		private string ᜅ;
	}
}
