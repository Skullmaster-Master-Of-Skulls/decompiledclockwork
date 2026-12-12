using System;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Grid
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x0200017B RID: 379
	public class PdfGridCellStyle : PdfGridRowStyle
	{
		/// <summary>
		/// Gets the string format.
		/// </summary>
		/// <value>The string format.</value>
		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000ADF RID: 2783 RVA: 0x000BD3D8 File Offset: 0x000BC3D8
		// (set) Token: 0x06000AE0 RID: 2784 RVA: 0x000BD460 File Offset: 0x000BC460
		public PdfStringFormat StringFormat
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0070;
					case 1:
						this.ᜂ = this.ᜀ();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					if (true)
					{
					}
					if (this.ᜂ != null)
					{
						break;
					}
					num = 1;
				}
				IL_0070:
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
		/// Gets or sets the border.
		/// </summary>
		/// <value>The border.</value>
		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000AE1 RID: 2785 RVA: 0x000BD4A4 File Offset: 0x000BC4A4
		// (set) Token: 0x06000AE2 RID: 2786 RVA: 0x000BD4E8 File Offset: 0x000BC4E8
		public PdfBorders Borders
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
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜀ = value;
			}
		}

		/// <summary>
		/// Gets or sets the background image.
		/// </summary>
		/// <value>The background image.</value>
		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000AE3 RID: 2787 RVA: 0x000BD52C File Offset: 0x000BC52C
		// (set) Token: 0x06000AE4 RID: 2788 RVA: 0x000BD570 File Offset: 0x000BC570
		public PdfImage BackgroundImage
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

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000AE5 RID: 2789 RVA: 0x000BD5B4 File Offset: 0x000BC5B4
		// (set) Token: 0x06000AE6 RID: 2790 RVA: 0x000BD638 File Offset: 0x000BC638
		internal PdfEdges Edges
		{
			get
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_006F;
					case 2:
						this.ᜁ = new PdfEdges();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					}
					if (true)
					{
					}
					if (this.ᜁ != null)
					{
						break;
					}
					num = 2;
				}
				IL_006F:
				return this.ᜁ;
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
				this.ᜁ = value;
			}
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x000BD69C File Offset: 0x000BC69C
		private PdfStringFormat ᜀ()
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
			return new PdfStringFormat
			{
				Alignment = PdfTextAlignment.Left,
				LineAlignment = PdfVerticalAlignment.Middle
			};
		}

		// Token: 0x04000B2D RID: 2861
		private string \u2593\u0081\u00A2ª;

		// Token: 0x04000B2E RID: 2862
		private int \u25D8\u0095\u0081\u00A2;

		// Token: 0x04000B2F RID: 2863
		private float \u2593\u0090\u008E\u008B;

		// Token: 0x04000B30 RID: 2864
		private PdfBorders ᜀ = PdfBorders.Default;

		// Token: 0x04000B31 RID: 2865
		private PdfEdges ᜁ;

		// Token: 0x04000B32 RID: 2866
		private PdfStringFormat ᜂ;

		// Token: 0x04000B33 RID: 2867
		private PdfImage ᜃ;
	}
}
