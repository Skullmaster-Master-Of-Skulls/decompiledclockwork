using System;
using System.Drawing;
using Spire.Pdf.Fields;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents base class for field's group items.
	/// </summary>
	// Token: 0x0200006F RID: 111
	public class PdfFieldWidgetItem
	{
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000312 RID: 786 RVA: 0x0007AB4C File Offset: 0x00079B4C
		protected PdfStyledFieldWidget FieldWidget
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
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000313 RID: 787 RVA: 0x0007AB90 File Offset: 0x00079B90
		internal PdfStyledFieldWidget Parent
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
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000314 RID: 788 RVA: 0x0007ABD4 File Offset: 0x00079BD4
		internal spr\u202B CrossTable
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
				return this.Parent.CrossTable;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000315 RID: 789 RVA: 0x0007AC1C File Offset: 0x00079C1C
		internal spr\u1C3E Dictionary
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
		/// Gets or sets the bounds.
		/// </summary>
		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000316 RID: 790 RVA: 0x0007AC60 File Offset: 0x00079C60
		// (set) Token: 0x06000317 RID: 791 RVA: 0x0007ACD4 File Offset: 0x00079CD4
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
				int defaultIndex = this.ᜀ.DefaultIndex;
				this.ᜀ.DefaultIndex = this.ᜁ;
				RectangleF bounds = this.ᜀ.Bounds;
				this.ᜀ.DefaultIndex = defaultIndex;
				return bounds;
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
				int defaultIndex = this.ᜀ.DefaultIndex;
				this.ᜀ.DefaultIndex = this.ᜁ;
				this.ᜀ.Bounds = value;
				this.ᜀ.DefaultIndex = defaultIndex;
			}
		}

		/// <summary>
		/// Gets or sets the location.
		/// </summary>
		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000318 RID: 792 RVA: 0x0007AD44 File Offset: 0x00079D44
		// (set) Token: 0x06000319 RID: 793 RVA: 0x0007AD90 File Offset: 0x00079D90
		public PointF Location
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
				return this.Bounds.Location;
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
				this.Bounds = new RectangleF(value, this.Bounds.Size);
			}
		}

		/// <summary>
		/// Gets or sets the size.
		/// </summary>
		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600031A RID: 794 RVA: 0x0007ADE8 File Offset: 0x00079DE8
		// (set) Token: 0x0600031B RID: 795 RVA: 0x0007AE34 File Offset: 0x00079E34
		public SizeF Size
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
				return this.Bounds.Size;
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
				this.Bounds = new RectangleF(this.Bounds.Location, value);
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600031C RID: 796 RVA: 0x0007AE8C File Offset: 0x00079E8C
		internal PdfPen BorderPen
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
				int defaultIndex = this.ᜀ.DefaultIndex;
				this.ᜀ.DefaultIndex = this.ᜁ;
				PdfPen pdfPen = this.ᜀ.BorderPen;
				this.ᜀ.DefaultIndex = defaultIndex;
				return pdfPen;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600031D RID: 797 RVA: 0x0007AF00 File Offset: 0x00079F00
		internal PdfBorderStyle BorderStyle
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
				int defaultIndex = this.ᜀ.DefaultIndex;
				this.ᜀ.DefaultIndex = this.ᜁ;
				PdfBorderStyle borderStyle = this.ᜀ.BorderStyle;
				this.ᜀ.DefaultIndex = defaultIndex;
				return borderStyle;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600031E RID: 798 RVA: 0x0007AF74 File Offset: 0x00079F74
		internal float[] DashPatern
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
				int defaultIndex = this.ᜀ.DefaultIndex;
				this.ᜀ.DefaultIndex = this.ᜁ;
				float[] array = this.ᜀ.DashPatern;
				this.ᜀ.DefaultIndex = defaultIndex;
				return array;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600031F RID: 799 RVA: 0x0007AFE8 File Offset: 0x00079FE8
		internal float BorderWidth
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
				int defaultIndex = this.ᜀ.DefaultIndex;
				this.ᜀ.DefaultIndex = this.ᜁ;
				float borderWidth = this.ᜀ.BorderWidth;
				this.ᜀ.DefaultIndex = defaultIndex;
				return borderWidth;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000320 RID: 800 RVA: 0x0007B05C File Offset: 0x0007A05C
		internal PdfStringFormat StringFormat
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
				int defaultIndex = this.ᜀ.DefaultIndex;
				this.ᜀ.DefaultIndex = this.ᜁ;
				PdfStringFormat pdfStringFormat = this.ᜀ.StringFormat;
				this.ᜀ.DefaultIndex = defaultIndex;
				return pdfStringFormat;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000321 RID: 801 RVA: 0x0007B0D0 File Offset: 0x0007A0D0
		internal PdfBrush BackBrush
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
				int defaultIndex = this.ᜀ.DefaultIndex;
				this.ᜀ.DefaultIndex = this.ᜁ;
				PdfBrush pdfBrush = this.ᜀ.BackBrush;
				this.ᜀ.DefaultIndex = defaultIndex;
				return pdfBrush;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000322 RID: 802 RVA: 0x0007B144 File Offset: 0x0007A144
		internal PdfBrush ForeBrush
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
				int defaultIndex = this.ᜀ.DefaultIndex;
				this.ᜀ.DefaultIndex = this.ᜁ;
				PdfBrush pdfBrush = this.ᜀ.ForeBrush;
				this.ᜀ.DefaultIndex = defaultIndex;
				return pdfBrush;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000323 RID: 803 RVA: 0x0007B1B8 File Offset: 0x0007A1B8
		internal PdfBrush ShadowBrush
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
				int defaultIndex = this.ᜀ.DefaultIndex;
				this.ᜀ.DefaultIndex = this.ᜁ;
				PdfBrush pdfBrush = this.ᜀ.ShadowBrush;
				this.ᜀ.DefaultIndex = defaultIndex;
				return pdfBrush;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000324 RID: 804 RVA: 0x0007B22C File Offset: 0x0007A22C
		internal PdfFontBase Font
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
				int defaultIndex = this.ᜀ.DefaultIndex;
				this.ᜀ.DefaultIndex = this.ᜁ;
				PdfFontBase font = this.ᜀ.Font;
				this.ᜀ.DefaultIndex = defaultIndex;
				return font;
			}
		}

		/// <summary>
		/// Gets the page.
		/// </summary>
		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000325 RID: 805 RVA: 0x0007B2A0 File Offset: 0x0007A2A0
		public PdfPageBase Page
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
				int defaultIndex = this.ᜀ.DefaultIndex;
				this.ᜀ.DefaultIndex = this.ᜁ;
				PdfPageBase page = this.ᜀ.Page;
				this.ᜀ.DefaultIndex = defaultIndex;
				return page;
			}
		}

		// Token: 0x06000326 RID: 806 RVA: 0x0007B314 File Offset: 0x0007A314
		internal PdfFieldWidgetItem(PdfStyledFieldWidget A_0, int A_1, spr\u1C3E A_2)
		{
			this.ᜀ = A_0;
			this.ᜁ = A_1;
			this.ᜂ = A_2;
		}

		// Token: 0x040004C6 RID: 1222
		private PdfStyledFieldWidget ᜀ;

		// Token: 0x040004C7 RID: 1223
		private byte[] \u2460\u009D\u009F\u007F;

		// Token: 0x040004C8 RID: 1224
		private string \u25D9\u00AD\u008F\u008B;

		// Token: 0x040004C9 RID: 1225
		private float \u2609\u008A\u0088\u0098;

		// Token: 0x040004CA RID: 1226
		private int ᜁ;

		// Token: 0x040004CB RID: 1227
		private spr\u1C3E ᜂ;
	}
}
