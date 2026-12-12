using System;

namespace Spire.Pdf.Grid
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x02000179 RID: 377
	public class PdfGridStyle : PdfGridStyleBase
	{
		/// <summary>
		/// Gets or sets the cell spacing.
		/// </summary>
		/// <value>The cell spacing.</value>
		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000AD3 RID: 2771 RVA: 0x000BD0B4 File Offset: 0x000BC0B4
		// (set) Token: 0x06000AD4 RID: 2772 RVA: 0x000BD0F8 File Offset: 0x000BC0F8
		public float CellSpacing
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
		/// Gets or sets the cell padding.
		/// </summary>
		/// <value>The cell padding.</value>
		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x000BD13C File Offset: 0x000BC13C
		// (set) Token: 0x06000AD6 RID: 2774 RVA: 0x000BD1C0 File Offset: 0x000BC1C0
		public PdfPaddings CellPadding
		{
			get
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						this.ᜁ = new PdfPaddings();
						if (true)
						{
						}
						num = 2;
						continue;
					case 2:
						goto IL_006F;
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
						if (this.ᜁ != null)
						{
							goto IL_0071;
						}
						num = 1;
						break;
					}
				}
				IL_006F:
				IL_0071:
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
		/// Gets or sets the border overlap style.
		/// </summary>
		/// <value>The border overlap style.</value>
		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000AD7 RID: 2775 RVA: 0x000BD204 File Offset: 0x000BC204
		// (set) Token: 0x06000AD8 RID: 2776 RVA: 0x000BD248 File Offset: 0x000BC248
		public PdfBorderOverlapStyle BorderOverlapStyle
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
		/// Gets or sets a value indicating whether to allow horizontal overflow.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if [allow horizontal overflow]; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000AD9 RID: 2777 RVA: 0x000BD28C File Offset: 0x000BC28C
		// (set) Token: 0x06000ADA RID: 2778 RVA: 0x000BD2D0 File Offset: 0x000BC2D0
		public bool AllowHorizontalOverflow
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
		/// Gets or sets the type of the horizontal overflow.
		/// </summary>
		/// <value>The type of the horizontal overflow.</value>
		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000ADB RID: 2779 RVA: 0x000BD314 File Offset: 0x000BC314
		// (set) Token: 0x06000ADC RID: 2780 RVA: 0x000BD358 File Offset: 0x000BC358
		public PdfHorizontalOverflowType HorizontalOverflowType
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
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06000ADD RID: 2781 RVA: 0x000BD39C File Offset: 0x000BC39C
		public PdfGridStyle()
		{
			this.ᜂ = PdfBorderOverlapStyle.Overlap;
			this.ᜃ = false;
			this.ᜄ = PdfHorizontalOverflowType.LastPage;
		}

		// Token: 0x04000B25 RID: 2853
		private float ᜀ;

		// Token: 0x04000B26 RID: 2854
		private long[] \u2609\u0085\u00B0\u0083;

		// Token: 0x04000B27 RID: 2855
		private string \u2593\u009D\u008D\u0080;

		// Token: 0x04000B28 RID: 2856
		private PdfPaddings ᜁ;

		// Token: 0x04000B29 RID: 2857
		private PdfBorderOverlapStyle ᜂ;

		// Token: 0x04000B2A RID: 2858
		private bool ᜃ;

		// Token: 0x04000B2B RID: 2859
		private byte[] \u2460\u008C\u0097\u009E;

		// Token: 0x04000B2C RID: 2860
		private PdfHorizontalOverflowType ᜄ;
	}
}
