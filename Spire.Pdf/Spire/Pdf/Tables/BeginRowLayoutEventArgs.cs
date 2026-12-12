using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Tables
{
	/// <summary>
	/// Represents StartRowLayout Event arguments.
	/// </summary>
	// Token: 0x02000100 RID: 256
	public class BeginRowLayoutEventArgs : EventArgs
	{
		/// <summary>
		/// Gets the index of the row.
		/// </summary>
		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000840 RID: 2112 RVA: 0x000A8B40 File Offset: 0x000A7B40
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
		/// Gets or sets the cell style.
		/// </summary>
		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000841 RID: 2113 RVA: 0x000A8B84 File Offset: 0x000A7B84
		// (set) Token: 0x06000842 RID: 2114 RVA: 0x000A8BC8 File Offset: 0x000A7BC8
		public PdfCellStyle CellStyle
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
				int num = 18;
				if (value == null)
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
						if (true)
						{
						}
						throw new ArgumentNullException(PdfNamedAction.b("펏\uf791\uf893歹쮗\uee99\ue59b\uf29d얟", num));
					}
				}
				this.ᜁ = value;
			}
		}

		/// <summary>
		/// Gets or sets the span map.
		/// </summary>
		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000843 RID: 2115 RVA: 0x000A8C2C File Offset: 0x000A7C2C
		// (set) Token: 0x06000844 RID: 2116 RVA: 0x000A8C70 File Offset: 0x000A7C70
		public int[] ColumnSpanMap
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
		/// Gets or sets a value indicating whether table drawing should stop.
		/// </summary>
		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000845 RID: 2117 RVA: 0x000A8CB4 File Offset: 0x000A7CB4
		// (set) Token: 0x06000846 RID: 2118 RVA: 0x000A8CF8 File Offset: 0x000A7CF8
		public bool Cancel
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
		/// Gets or sets a value indicating whether this row should be ignored.
		/// </summary>
		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000847 RID: 2119 RVA: 0x000A8D3C File Offset: 0x000A7D3C
		// (set) Token: 0x06000848 RID: 2120 RVA: 0x000A8D80 File Offset: 0x000A7D80
		public bool Skip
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
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜄ = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether column string format should be ignored.
		/// </summary>
		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000849 RID: 2121 RVA: 0x000A8DC4 File Offset: 0x000A7DC4
		// (set) Token: 0x0600084A RID: 2122 RVA: 0x000A8E08 File Offset: 0x000A7E08
		public bool IgnoreColumnFormat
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
				return this.ᜅ;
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
				this.ᜅ = value;
			}
		}

		/// <summary>
		/// Sets the minimal height of the row.
		/// </summary>
		// Token: 0x1700027C RID: 636
		// (get) Token: 0x0600084B RID: 2123 RVA: 0x000A8E4C File Offset: 0x000A7E4C
		// (set) Token: 0x0600084C RID: 2124 RVA: 0x000A8E90 File Offset: 0x000A7E90
		public float MinimalHeight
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
				int num = 9;
				if (value < 0f)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0063;
					}
					if (false)
					{
					}
					throw new ArgumentOutOfRangeException(PdfNamedAction.b("쪆\ue088\ue58a\ue48c\ue28e\uf090ﾒ\udd94\uf296\uf098ﲚ\uf59c\ueb9e", num), PdfNamedAction.b("펆\ue188\uee8a권年\uf090ﾒ\ue094\uf296릘\uf89aﲜ\uf19e膠춢쪤펦覨즪좬辮\uddb0횲운쒶馸쾺햼\udabe꿀\ue3c2뿄ꋆ믈\ua4ca\ue3cc", num));
				}
				IL_0063:
				this.ᜆ = value;
			}
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x000A8F08 File Offset: 0x000A7F08
		internal BeginRowLayoutEventArgs(int A_0, PdfCellStyle A_1)
		{
			this.ᜀ = A_0;
			this.ᜁ = A_1;
		}

		// Token: 0x040007FA RID: 2042
		private long \u2609\u009D\u008B\u0083;

		// Token: 0x040007FB RID: 2043
		private float[] \u25D9\u0084\u0093\u0094;

		// Token: 0x040007FC RID: 2044
		private float \u25D9\u008C\u0099\u0094;

		// Token: 0x040007FD RID: 2045
		private float \u2460\u00A0\u00AF\u00A6;

		// Token: 0x040007FE RID: 2046
		private int ᜀ;

		// Token: 0x040007FF RID: 2047
		private PdfCellStyle ᜁ;

		// Token: 0x04000800 RID: 2048
		private int[] ᜂ;

		// Token: 0x04000801 RID: 2049
		private float \u25D8\u0081\u00A7\u0085;

		// Token: 0x04000802 RID: 2050
		private bool ᜃ;

		// Token: 0x04000803 RID: 2051
		private bool ᜄ;

		// Token: 0x04000804 RID: 2052
		private bool ᜅ;

		// Token: 0x04000805 RID: 2053
		private float ᜆ;
	}
}
