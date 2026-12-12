using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Tables
{
	/// <summary>
	/// The base class for cell layout arguments.
	/// </summary>
	// Token: 0x02000102 RID: 258
	public abstract class CellLayoutEventArgs : EventArgs
	{
		/// <summary>
		/// Gets the index of the row.
		/// </summary>
		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000854 RID: 2132 RVA: 0x000A90A8 File Offset: 0x000A80A8
		public int RowIndex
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

		/// <summary>
		/// Gets the index of the cell.
		/// </summary>
		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000855 RID: 2133 RVA: 0x000A90EC File Offset: 0x000A80EC
		public int CellIndex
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
		/// Gets the value.
		/// </summary>
		/// <remarks>The value might be null or an empty string,
		/// which means that either no text were acquired or all
		/// text was on the previous page.</remarks>
		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000856 RID: 2134 RVA: 0x000A9130 File Offset: 0x000A8130
		public string Value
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
		/// Gets the bounds of the cell.
		/// </summary>
		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000857 RID: 2135 RVA: 0x000A9174 File Offset: 0x000A8174
		public RectangleF Bounds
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
				return this.ᜃ;
			}
		}

		/// <summary>
		/// Gets the graphics, on which the cell should be drawn.
		/// </summary>
		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000858 RID: 2136 RVA: 0x000A91B8 File Offset: 0x000A81B8
		public PdfCanvas Graphics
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
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x000A91FC File Offset: 0x000A81FC
		internal CellLayoutEventArgs(PdfCanvas A_0, int A_1, int A_2, RectangleF A_3, string A_4)
		{
			int num = 8;
			base..ctor();
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue185慎\ueb89ﲋ\ue68d憐\uf191\ue793", num));
			}
			this.ᜀ = A_1;
			this.ᜁ = A_2;
			this.ᜂ = A_4;
			this.ᜃ = A_3;
			this.ᜄ = A_0;
		}

		// Token: 0x0400080E RID: 2062
		private float \u2593\u00A8\u00AC\u0094;

		// Token: 0x0400080F RID: 2063
		private int ᜀ;

		// Token: 0x04000810 RID: 2064
		private float \u25D8\u00A9\u0082\u008F;

		// Token: 0x04000811 RID: 2065
		private int ᜁ;

		// Token: 0x04000812 RID: 2066
		private string ᜂ;

		// Token: 0x04000813 RID: 2067
		private RectangleF ᜃ;

		// Token: 0x04000814 RID: 2068
		private PdfCanvas ᜄ;
	}
}
