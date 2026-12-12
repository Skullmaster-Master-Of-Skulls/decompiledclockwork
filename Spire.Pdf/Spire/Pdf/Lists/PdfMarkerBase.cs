using System;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Lists
{
	/// <summary>
	/// Represents base class for markers.
	/// </summary>
	// Token: 0x02000112 RID: 274
	public abstract class PdfMarkerBase
	{
		/// <summary>
		/// Gets or sets marker font.
		/// </summary>		
		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060008FA RID: 2298 RVA: 0x000AD460 File Offset: 0x000AC460
		// (set) Token: 0x060008FB RID: 2299 RVA: 0x000AD4A4 File Offset: 0x000AC4A4
		public PdfFontBase Font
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
		/// Gets or sets marker brush.
		/// </summary>
		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x000AD4E8 File Offset: 0x000AC4E8
		// (set) Token: 0x060008FD RID: 2301 RVA: 0x000AD52C File Offset: 0x000AC52C
		public PdfBrush Brush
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
		/// Gets or sets marker pen.
		/// </summary>
		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x060008FE RID: 2302 RVA: 0x000AD570 File Offset: 0x000AC570
		// (set) Token: 0x060008FF RID: 2303 RVA: 0x000AD5B4 File Offset: 0x000AC5B4
		public PdfPen Pen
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
		/// Gets or sets the format.
		/// </summary>
		/// <value>The format.</value>
		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000900 RID: 2304 RVA: 0x000AD5F8 File Offset: 0x000AC5F8
		// (set) Token: 0x06000901 RID: 2305 RVA: 0x000AD63C File Offset: 0x000AC63C
		public PdfStringFormat StringFormat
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
		/// Gets or sets a value indicating whether the marker is
		/// situated at the left of the list or at the right of the list.
		/// </summary>
		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000902 RID: 2306 RVA: 0x000AD680 File Offset: 0x000AC680
		// (set) Token: 0x06000903 RID: 2307 RVA: 0x000AD6C4 File Offset: 0x000AC6C4
		public PdfListMarkerAlignment Alignment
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

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000904 RID: 2308 RVA: 0x000AD708 File Offset: 0x000AC708
		internal bool RightToLeft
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
				return this.ᜄ == PdfListMarkerAlignment.Right;
			}
		}

		// Token: 0x0400086C RID: 2156
		private PdfFontBase ᜀ;

		// Token: 0x0400086D RID: 2157
		private PdfBrush ᜁ;

		// Token: 0x0400086E RID: 2158
		private float \u25D9\u0091\u0091\u00A3;

		// Token: 0x0400086F RID: 2159
		private PdfPen ᜂ;

		// Token: 0x04000870 RID: 2160
		private PdfStringFormat ᜃ;

		// Token: 0x04000871 RID: 2161
		private PdfListMarkerAlignment ᜄ;
	}
}
