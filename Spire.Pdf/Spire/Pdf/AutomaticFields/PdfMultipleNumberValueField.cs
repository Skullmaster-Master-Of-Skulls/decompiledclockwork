using System;
using System.Drawing;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.AutomaticFields
{
	/// <summary>
	/// Represents automatic field which has the same value within the 
	/// </summary>
	// Token: 0x02000EB5 RID: 3765
	public abstract class PdfMultipleNumberValueField : PdfMultipleValueField
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006E31 RID: 28209 RVA: 0x00595504 File Offset: 0x00594504
		public PdfMultipleNumberValueField()
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		// Token: 0x06006E32 RID: 28210 RVA: 0x00595520 File Offset: 0x00594520
		public PdfMultipleNumberValueField(PdfFontBase font)
			: base(font)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="brush">The brush.</param>
		// Token: 0x06006E33 RID: 28211 RVA: 0x0059553C File Offset: 0x0059453C
		public PdfMultipleNumberValueField(PdfFontBase font, PdfBrush brush)
			: base(font, brush)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="bounds">The bounds.</param>
		// Token: 0x06006E34 RID: 28212 RVA: 0x00595558 File Offset: 0x00594558
		public PdfMultipleNumberValueField(PdfFontBase font, RectangleF bounds)
			: base(font, bounds)
		{
		}

		/// <summary>
		/// Gets or sets the number style.
		/// </summary>
		/// <value>The number style.</value>
		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x06006E35 RID: 28213 RVA: 0x00595574 File Offset: 0x00594574
		// (set) Token: 0x06006E36 RID: 28214 RVA: 0x005955B8 File Offset: 0x005945B8
		public PdfNumberStyle NumberStyle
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

		// Token: 0x04005BCC RID: 23500
		private long \u25D9\u00AD\u0082\u00A3;

		// Token: 0x04005BCD RID: 23501
		private byte[] \u25D8\u00B0\u0092\u0099;

		// Token: 0x04005BCE RID: 23502
		private bool \u2460\u009F\u00AC\u009E;

		// Token: 0x04005BCF RID: 23503
		private byte[] \u2609\u0095\u008A\u0090;

		// Token: 0x04005BD0 RID: 23504
		private byte \u25D8\u009F\u0082\u009B;

		// Token: 0x04005BD1 RID: 23505
		private string \u2593\u0081\u0085\u00A9;

		// Token: 0x04005BD2 RID: 23506
		private new PdfNumberStyle ᜀ = PdfNumberStyle.Numeric;
	}
}
