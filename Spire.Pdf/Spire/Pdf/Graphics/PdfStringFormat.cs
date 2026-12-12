using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents the text layout information.
	/// </summary>
	// Token: 0x02000F2C RID: 3884
	public sealed class PdfStringFormat : ICloneable
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x0600738B RID: 29579 RVA: 0x005D8850 File Offset: 0x005D7850
		public PdfStringFormat()
		{
			this.ᜋ = true;
			this.ᜎ = PdfWordWrapType.Word;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="alignment">The alignment.</param>
		// Token: 0x0600738C RID: 29580 RVA: 0x005D887C File Offset: 0x005D787C
		public PdfStringFormat(PdfTextAlignment alignment)
			: this()
		{
			this.ᜀ = alignment;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="columnFormat">The column format.</param>
		// Token: 0x0600738D RID: 29581 RVA: 0x005D8898 File Offset: 0x005D7898
		public PdfStringFormat(string columnFormat)
			: this()
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="alignment">The alignment.</param>
		/// <param name="lineAlignment">The vertical alignment.</param>
		// Token: 0x0600738E RID: 29582 RVA: 0x005D88AC File Offset: 0x005D78AC
		public PdfStringFormat(PdfTextAlignment alignment, PdfVerticalAlignment lineAlignment)
			: this(alignment)
		{
			this.ᜁ = lineAlignment;
		}

		/// <summary>
		/// Gets or sets the text alignment.
		/// </summary>
		// Token: 0x17000C10 RID: 3088
		// (get) Token: 0x0600738F RID: 29583 RVA: 0x005D88C8 File Offset: 0x005D78C8
		// (set) Token: 0x06007390 RID: 29584 RVA: 0x005D890C File Offset: 0x005D790C
		public PdfTextAlignment Alignment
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
		/// Gets or sets the vertical text alignment.
		/// </summary>
		// Token: 0x17000C11 RID: 3089
		// (get) Token: 0x06007391 RID: 29585 RVA: 0x005D8950 File Offset: 0x005D7950
		// (set) Token: 0x06007392 RID: 29586 RVA: 0x005D8994 File Offset: 0x005D7994
		public PdfVerticalAlignment LineAlignment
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
				return this.ᜁ;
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
				this.ᜁ = value;
			}
		}

		/// <summary>
		/// Gets or sets the value that indicates text direction mode.
		/// </summary>
		/// <remarks>Note, that this property doesn't change any alignment of the text. 
		///  property should be set manually to align the text. This property just enables or disables
		/// support of right to left approach. 
		/// If the value is False, the text won't be checked for right to left symbols occurrence.</remarks>
		// Token: 0x17000C12 RID: 3090
		// (get) Token: 0x06007393 RID: 29587 RVA: 0x005D89D8 File Offset: 0x005D79D8
		// (set) Token: 0x06007394 RID: 29588 RVA: 0x005D8A1C File Offset: 0x005D7A1C
		public bool RightToLeft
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜂ = value;
			}
		}

		/// <summary>
		/// Gets or sets value that indicates a size among the characters in the text.
		/// When the glyph for each character in the string is rendered, this value is
		/// added to the the glyphs displacement.
		/// </summary>
		/// <remarks>
		/// Default value is 0.</remarks>
		// Token: 0x17000C13 RID: 3091
		// (get) Token: 0x06007395 RID: 29589 RVA: 0x005D8A60 File Offset: 0x005D7A60
		// (set) Token: 0x06007396 RID: 29590 RVA: 0x005D8AA4 File Offset: 0x005D7AA4
		public float CharacterSpacing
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
			}
		}

		/// <summary>
		/// Gets or sets value that indicates a size among the words in the text.
		/// Word spacing works the same way as character spacing but applies only to the
		/// space character, code 32.
		/// </summary>
		/// <remarks>Default value is 0.</remarks>
		// Token: 0x17000C14 RID: 3092
		// (get) Token: 0x06007397 RID: 29591 RVA: 0x005D8AE8 File Offset: 0x005D7AE8
		// (set) Token: 0x06007398 RID: 29592 RVA: 0x005D8B2C File Offset: 0x005D7B2C
		public float WordSpacing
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
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜄ = value;
			}
		}

		/// <summary>
		/// Gets or sets value that indicates the vertical distance between the baselines of adjacent lines of text.
		/// </summary>
		/// <remarks>Default value is 0.</remarks>
		// Token: 0x17000C15 RID: 3093
		// (get) Token: 0x06007399 RID: 29593 RVA: 0x005D8B70 File Offset: 0x005D7B70
		// (set) Token: 0x0600739A RID: 29594 RVA: 0x005D8BB4 File Offset: 0x005D7BB4
		public float LineSpacing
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
		/// Gets or sets a value indicating whether the text
		/// should be a part of the clipping path.
		/// </summary>
		// Token: 0x17000C16 RID: 3094
		// (get) Token: 0x0600739B RID: 29595 RVA: 0x005D8BF8 File Offset: 0x005D7BF8
		// (set) Token: 0x0600739C RID: 29596 RVA: 0x005D8C3C File Offset: 0x005D7C3C
		public bool ClipPath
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜆ = value;
			}
		}

		/// <summary>
		/// Gets or sets value indicating whether the text is in subscript or superscript mode.
		/// </summary>
		// Token: 0x17000C17 RID: 3095
		// (get) Token: 0x0600739D RID: 29597 RVA: 0x005D8C80 File Offset: 0x005D7C80
		// (set) Token: 0x0600739E RID: 29598 RVA: 0x005D8CC4 File Offset: 0x005D7CC4
		public PdfSubSuperScript SubSuperScript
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
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.ᜇ = value;
			}
		}

		/// <summary>
		/// Gets or sets the indent of the first line in the paragraph.
		/// </summary>
		// Token: 0x17000C18 RID: 3096
		// (get) Token: 0x0600739F RID: 29599 RVA: 0x005D8D08 File Offset: 0x005D7D08
		// (set) Token: 0x060073A0 RID: 29600 RVA: 0x005D8D4C File Offset: 0x005D7D4C
		public float ParagraphIndent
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
				this.FirstLineIndent = value;
			}
		}

		/// <summary>
		/// Only entire lines are laid out in the formatting rectangle.
		/// By default layout continues until the end of the text, 
		/// or until no more lines are visible as a result of clipping, whichever comes first. 
		/// Note that the default settings allow the last line to be partially obscured by a formatting rectangle that is not a whole multiple of the line height.
		/// To ensure that only whole lines are seen, specify this value and be careful to provide a formatting rectangle at least as tall as the height of one line.
		/// </summary>
		/// <value><c>true</c> if [line limit]; otherwise, <c>false</c>.</value>
		// Token: 0x17000C19 RID: 3097
		// (get) Token: 0x060073A1 RID: 29601 RVA: 0x005D8D98 File Offset: 0x005D7D98
		// (set) Token: 0x060073A2 RID: 29602 RVA: 0x005D8DDC File Offset: 0x005D7DDC
		public bool LineLimit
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
				return this.ᜋ;
			}
			set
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
				this.ᜋ = value;
			}
		}

		/// <summary>
		/// Includes the trailing space at the end of each line.
		/// By default the boundary rectangle returned by the MeasureString method of PdfFont excludes the space at the end of each line.
		/// Set this flag to include that space in measurement.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if [measure trailing spaces]; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000C1A RID: 3098
		// (get) Token: 0x060073A3 RID: 29603 RVA: 0x005D8E20 File Offset: 0x005D7E20
		// (set) Token: 0x060073A4 RID: 29604 RVA: 0x005D8E64 File Offset: 0x005D7E64
		public bool MeasureTrailingSpaces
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
				return this.ᜌ;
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
				this.ᜌ = value;
			}
		}

		/// <summary>
		/// Overhanging parts of glyphs, 
		/// and unwrapped text reaching outside the formatting rectangle are allowed to show. 
		/// By default all text and glyph parts reaching outside the formatting rectangle are clipped.
		/// </summary>
		/// <value><c>true</c> if [no clip]; otherwise, <c>false</c>.</value>
		// Token: 0x17000C1B RID: 3099
		// (get) Token: 0x060073A5 RID: 29605 RVA: 0x005D8EA8 File Offset: 0x005D7EA8
		// (set) Token: 0x060073A6 RID: 29606 RVA: 0x005D8EEC File Offset: 0x005D7EEC
		public bool NoClip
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
				return this.ᜍ;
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
				this.ᜍ = value;
			}
		}

		/// <summary>
		/// Gets or sets value indicating type of the text wrapping.
		/// </summary>
		// Token: 0x17000C1C RID: 3100
		// (get) Token: 0x060073A7 RID: 29607 RVA: 0x005D8F30 File Offset: 0x005D7F30
		// (set) Token: 0x060073A8 RID: 29608 RVA: 0x005D8F74 File Offset: 0x005D7F74
		public PdfWordWrapType WordWrap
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
				return this.ᜎ;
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
				this.ᜎ = value;
			}
		}

		// Token: 0x17000C1D RID: 3101
		// (get) Token: 0x060073A9 RID: 29609 RVA: 0x005D8FB8 File Offset: 0x005D7FB8
		// (set) Token: 0x060073AA RID: 29610 RVA: 0x005D8FFC File Offset: 0x005D7FFC
		internal float HorizontalScalingFactor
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
				return this.ᜈ;
			}
			set
			{
				int num = 19;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (value <= 0f)
					{
						if (true)
						{
						}
						throw new ArgumentOutOfRangeException(PdfNamedAction.b("얐ﮒ\uf094랖\uea98\uf89aﲜ\uf39e좠춢스螦쾨쪪캬\udbae\udeb0솲閴풶\ud8b8햺鶼톾껀럂\ue5c4ꗆ곈\uebcaꇌ\uaaceꋐꃒ\uf5d4룖뿘ﯚ룜껞铠苢觤쟦鷨蓪췬问铰臲髴\ud9f6", num), PdfNamedAction.b("슐\uf092\uf494ﮖ\uf098\uf59a煮\ud99e삠삢톤좦\udba8", num));
					}
					break;
				}
				this.ᜈ = value;
			}
		}

		// Token: 0x17000C1E RID: 3102
		// (get) Token: 0x060073AB RID: 29611 RVA: 0x005D9074 File Offset: 0x005D8074
		// (set) Token: 0x060073AC RID: 29612 RVA: 0x005D90B8 File Offset: 0x005D80B8
		internal float FirstLineIndent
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
				return this.ᜉ;
			}
			set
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
				this.ᜉ = value;
			}
		}

		/// <summary>
		/// Clones the object.
		/// </summary>
		/// <returns>The new created object.</returns>
		// Token: 0x060073AD RID: 29613 RVA: 0x005D90FC File Offset: 0x005D80FC
		public object Clone()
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
			return (PdfStringFormat)base.MemberwiseClone();
		}

		// Token: 0x04005F13 RID: 24339
		private PdfTextAlignment ᜀ;

		// Token: 0x04005F14 RID: 24340
		private int[] \u2460\u0096\u00A1\u0088;

		// Token: 0x04005F15 RID: 24341
		private PdfVerticalAlignment ᜁ;

		// Token: 0x04005F16 RID: 24342
		private bool ᜂ;

		// Token: 0x04005F17 RID: 24343
		private float ᜃ;

		// Token: 0x04005F18 RID: 24344
		private float ᜄ;

		// Token: 0x04005F19 RID: 24345
		private float ᜅ;

		// Token: 0x04005F1A RID: 24346
		private bool ᜆ;

		// Token: 0x04005F1B RID: 24347
		private PdfSubSuperScript ᜇ;

		// Token: 0x04005F1C RID: 24348
		private long[] \u25D8\u00A4\u00A5ª;

		// Token: 0x04005F1D RID: 24349
		private float ᜈ = 100f;

		// Token: 0x04005F1E RID: 24350
		private float ᜉ;

		// Token: 0x04005F1F RID: 24351
		private float ᜊ;

		// Token: 0x04005F20 RID: 24352
		private long[] \u25D9\u00AF\u0096\u00AD;

		// Token: 0x04005F21 RID: 24353
		private bool ᜋ;

		// Token: 0x04005F22 RID: 24354
		private bool ᜌ;

		// Token: 0x04005F23 RID: 24355
		private bool[] \u25D9\u00A1\u0098\u0095;

		// Token: 0x04005F24 RID: 24356
		private bool ᜍ;

		// Token: 0x04005F25 RID: 24357
		private PdfWordWrapType ᜎ;
	}
}
