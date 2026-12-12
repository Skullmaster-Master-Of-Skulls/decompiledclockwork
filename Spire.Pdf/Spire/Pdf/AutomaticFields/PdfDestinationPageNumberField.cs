using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.AutomaticFields
{
	/// <summary>
	/// Represents class which displays destination page's number.
	/// </summary>
	// Token: 0x02000EBF RID: 3775
	public class PdfDestinationPageNumberField : PdfPageNumberField
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006E72 RID: 28274 RVA: 0x0059717C File Offset: 0x0059617C
		public PdfDestinationPageNumberField()
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		// Token: 0x06006E73 RID: 28275 RVA: 0x00597190 File Offset: 0x00596190
		public PdfDestinationPageNumberField(PdfFontBase font)
			: base(font)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="brush">The brush.</param>
		// Token: 0x06006E74 RID: 28276 RVA: 0x005971A4 File Offset: 0x005961A4
		public PdfDestinationPageNumberField(PdfFontBase font, PdfBrush brush)
			: base(font, brush)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">A  object that specifies the font attributes (the family name, the size, and the style of the font) to use. </param>
		/// <param name="bounds">Specifies the location and size of the field.</param>
		// Token: 0x06006E75 RID: 28277 RVA: 0x005971BC File Offset: 0x005961BC
		public PdfDestinationPageNumberField(PdfFontBase font, RectangleF bounds)
			: base(font, bounds)
		{
		}

		/// <summary>
		/// Get and sets the PdfLoadedPage
		/// </summary>
		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x06006E76 RID: 28278 RVA: 0x005971D4 File Offset: 0x005961D4
		// (set) Token: 0x06006E77 RID: 28279 RVA: 0x00597218 File Offset: 0x00596218
		public PdfPageWidget PageWidget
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
				int num = 10;
				while (value != null)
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
						this.ᜁ = value;
						return;
					}
				}
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\ud887\ueb89\ueb8b\ueb8d", num));
			}
		}

		/// <summary>
		/// Gets or sets the page.
		/// </summary>
		/// <value>The page.</value>
		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x06006E78 RID: 28280 RVA: 0x0059727C File Offset: 0x0059627C
		// (set) Token: 0x06006E79 RID: 28281 RVA: 0x005972C0 File Offset: 0x005962C0
		public PdfNewPage Page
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
				return this.ᜀ;
			}
			set
			{
				int num = 4;
				while (value != null)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						this.ᜀ = value;
						return;
					}
				}
				throw new ArgumentNullException(PdfNamedAction.b("튁\ue583\ue185\ued87", num));
			}
		}

		// Token: 0x06006E7A RID: 28282 RVA: 0x00597324 File Offset: 0x00596324
		protected internal override string GetValue(PdfCanvas graphics)
		{
			while (this.ᜁ == null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					return base.InternalGetValue(this.ᜀ);
				}
			}
			return base.InternalLoadedGetValue(this.ᜁ);
		}

		// Token: 0x04005BE5 RID: 23525
		private byte \u25D8\u009F\u00A1\u008A;

		// Token: 0x04005BE6 RID: 23526
		private byte[] \u25D8\u009A\u0085\u0082;

		// Token: 0x04005BE7 RID: 23527
		private new PdfNewPage ᜀ;

		// Token: 0x04005BE8 RID: 23528
		private int[] \u2593\u0089\u009D\u009B;

		// Token: 0x04005BE9 RID: 23529
		private new PdfPageWidget ᜁ;
	}
}
