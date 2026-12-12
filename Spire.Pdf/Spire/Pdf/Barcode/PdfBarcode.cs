using System;
using System.Drawing;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Barcode
{
	/// <summary>
	/// Represents a base class for all barcode types.
	/// </summary>
	// Token: 0x02000D75 RID: 3445
	public class PdfBarcode
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x0600670E RID: 26382 RVA: 0x00533400 File Offset: 0x00532400
		public PdfBarcode()
		{
			this.ᜀ();
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="text">Set the barcode text.</param>
		// Token: 0x0600670F RID: 26383 RVA: 0x00533430 File Offset: 0x00532430
		public PdfBarcode(string text)
			: this()
		{
			this.Text = text;
		}

		/// <summary>
		/// Gets or sets the back color of the barcode.
		/// </summary>
		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06006710 RID: 26384 RVA: 0x0053344C File Offset: 0x0053244C
		// (set) Token: 0x06006711 RID: 26385 RVA: 0x00533490 File Offset: 0x00532490
		public PdfRGBColor BackColor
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
		/// Gets or sets the bar color of the barcode.
		/// </summary>
		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06006712 RID: 26386 RVA: 0x005334D4 File Offset: 0x005324D4
		// (set) Token: 0x06006713 RID: 26387 RVA: 0x00533518 File Offset: 0x00532518
		public PdfRGBColor BarColor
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
		/// Gets or sets the text color of the barcode text.
		/// </summary>
		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06006714 RID: 26388 RVA: 0x0053355C File Offset: 0x0053255C
		// (set) Token: 0x06006715 RID: 26389 RVA: 0x005335A0 File Offset: 0x005325A0
		public PdfRGBColor TextColor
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
		/// Gets or sets the narrow bar width.
		/// </summary>
		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06006716 RID: 26390 RVA: 0x005335E4 File Offset: 0x005325E4
		// (set) Token: 0x06006717 RID: 26391 RVA: 0x00533628 File Offset: 0x00532628
		public float NarrowBarWidth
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
		/// Gets or Sets the barcode text.
		/// </summary>
		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06006718 RID: 26392 RVA: 0x0053366C File Offset: 0x0053266C
		// (set) Token: 0x06006719 RID: 26393 RVA: 0x005336B0 File Offset: 0x005326B0
		public string Text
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
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜆ = value;
			}
		}

		/// <summary>
		/// Gets or sets the location to render barcode in the PDF Document.
		/// </summary>
		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x0600671A RID: 26394 RVA: 0x005336F4 File Offset: 0x005326F4
		// (set) Token: 0x0600671B RID: 26395 RVA: 0x00533738 File Offset: 0x00532738
		public PointF Location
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
		/// Gets or sets the empty area which is to be allocated around the barcode.
		/// </summary>
		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x0600671C RID: 26396 RVA: 0x0053377C File Offset: 0x0053277C
		// (set) Token: 0x0600671D RID: 26397 RVA: 0x005337C0 File Offset: 0x005327C0
		public PdfBarcodeQuietZones QuietZone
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
			}
		}

		/// <summary>
		/// Gets or sets the bar height.
		/// </summary>
		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x0600671E RID: 26398 RVA: 0x00533804 File Offset: 0x00532804
		// (set) Token: 0x0600671F RID: 26399 RVA: 0x00533848 File Offset: 0x00532848
		public float BarHeight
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
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.ᜊ = value;
			}
		}

		/// <summary>
		/// Gets the size of the barcode.
		/// </summary>
		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06006720 RID: 26400 RVA: 0x0053388C File Offset: 0x0053288C
		public SizeF Size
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
				return this.GetSize();
			}
		}

		/// <summary>
		/// Gets or sets the rectangular area occupied by the barcode.
		/// </summary>
		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x06006721 RID: 26401 RVA: 0x005338D0 File Offset: 0x005328D0
		// (set) Token: 0x06006722 RID: 26402 RVA: 0x00533914 File Offset: 0x00532914
		public RectangleF Bounds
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
				return this.m_bounds;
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
				this.m_bounds = value;
			}
		}

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x06006723 RID: 26403 RVA: 0x00533958 File Offset: 0x00532958
		// (set) Token: 0x06006724 RID: 26404 RVA: 0x0053399C File Offset: 0x0053299C
		internal string ExtendedText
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
				return this.ᜋ;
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
				this.ᜋ = value;
			}
		}

		// Token: 0x06006725 RID: 26405 RVA: 0x005339E0 File Offset: 0x005329E0
		protected internal virtual bool Validate(string data)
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
			return true;
		}

		// Token: 0x06006726 RID: 26406 RVA: 0x00533A1C File Offset: 0x00532A1C
		protected internal virtual SizeF GetSize()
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
			return new SizeF(0f, 0f);
		}

		// Token: 0x06006727 RID: 26407 RVA: 0x00533A68 File Offset: 0x00532A68
		private void ᜀ()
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
			this.ᜁ = new PdfRGBColor(Color.Black);
			this.ᜀ = new PdfRGBColor(Color.White);
			this.ᜂ = new PdfRGBColor(Color.Black);
			this.ᜃ = 0.864f;
			this.ᜄ = 2.592f;
			this.ᜇ = new PdfBarcodeQuietZones
			{
				All = 0f
			};
			this.ᜊ = 80f;
		}

		// Token: 0x04004EF1 RID: 20209
		protected internal RectangleF m_bounds;

		// Token: 0x04004EF2 RID: 20210
		private PdfRGBColor ᜀ;

		// Token: 0x04004EF3 RID: 20211
		private PdfRGBColor ᜁ;

		// Token: 0x04004EF4 RID: 20212
		private PdfRGBColor ᜂ;

		// Token: 0x04004EF5 RID: 20213
		private long \u25D8\u0095\u008B\u009A;

		// Token: 0x04004EF6 RID: 20214
		private float ᜃ;

		// Token: 0x04004EF7 RID: 20215
		private float ᜄ;

		// Token: 0x04004EF8 RID: 20216
		private PointF ᜅ;

		// Token: 0x04004EF9 RID: 20217
		private string ᜆ = string.Empty;

		// Token: 0x04004EFA RID: 20218
		private PdfBarcodeQuietZones ᜇ;

		// Token: 0x04004EFB RID: 20219
		private float ᜈ;

		// Token: 0x04004EFC RID: 20220
		private float ᜉ;

		// Token: 0x04004EFD RID: 20221
		private float ᜊ;

		// Token: 0x04004EFE RID: 20222
		private int[] \u25D8\u0094\u009F\u00A8;

		// Token: 0x04004EFF RID: 20223
		private string ᜋ = string.Empty;
	}
}
