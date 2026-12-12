using System;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents the color mask for bitmaps.
	/// </summary>
	// Token: 0x02000F2B RID: 3883
	public class PdfColorMask : PdfMask
	{
		/// <summary>
		/// Gets or sets the start color.
		/// </summary>
		/// <value>The start color.</value>
		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x06007386 RID: 29574 RVA: 0x005D871C File Offset: 0x005D771C
		// (set) Token: 0x06007387 RID: 29575 RVA: 0x005D8760 File Offset: 0x005D7760
		public PdfRGBColor StartColor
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
		/// Gets or sets the end color.
		/// </summary>
		/// <value>The end color.</value>
		// Token: 0x17000C0F RID: 3087
		// (get) Token: 0x06007388 RID: 29576 RVA: 0x005D87A4 File Offset: 0x005D77A4
		// (set) Token: 0x06007389 RID: 29577 RVA: 0x005D87E8 File Offset: 0x005D77E8
		public PdfRGBColor EndColor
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
		/// Creates new PdfColorMask object.
		/// </summary>
		/// <param name="startColor">The start color.</param>
		/// <param name="endColor">The end color.</param>
		// Token: 0x0600738A RID: 29578 RVA: 0x005D882C File Offset: 0x005D782C
		public PdfColorMask(PdfRGBColor startColor, PdfRGBColor endColor)
		{
			this.ᜁ = endColor;
			this.ᜀ = startColor;
		}

		// Token: 0x04005F0D RID: 24333
		private long \u25D9\u0086\u0080\u009D;

		// Token: 0x04005F0E RID: 24334
		private byte[] \u2609\u0090\u00AE\u00A3;

		// Token: 0x04005F0F RID: 24335
		private bool[] \u25D9\u007F\u0091\u0097;

		// Token: 0x04005F10 RID: 24336
		private PdfRGBColor ᜀ;

		// Token: 0x04005F11 RID: 24337
		private bool \u25D9\u009C\u00A1\u0080;

		// Token: 0x04005F12 RID: 24338
		private PdfRGBColor ᜁ;
	}
}
