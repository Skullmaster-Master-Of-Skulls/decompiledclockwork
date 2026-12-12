using System;
using System.Drawing;

namespace Spire.Pdf.Tables
{
	/// <summary>
	/// Represents arguments of EndRowLayoutEvent.
	/// </summary>
	// Token: 0x02000101 RID: 257
	public class EndRowLayoutEventArgs : EventArgs
	{
		/// <summary>
		/// Gets the index of the row.
		/// </summary>
		// Token: 0x1700027D RID: 637
		// (get) Token: 0x0600084E RID: 2126 RVA: 0x000A8F2C File Offset: 0x000A7F2C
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
		/// Gets a value indicating whether the row was drawn completely
		/// (nothing should be printed on the next page).
		/// </summary>
		// Token: 0x1700027E RID: 638
		// (get) Token: 0x0600084F RID: 2127 RVA: 0x000A8F70 File Offset: 0x000A7F70
		public bool LayoutCompleted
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
		/// Gets or sets a value indicating whether this row should be the last one printed.
		/// </summary>
		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000850 RID: 2128 RVA: 0x000A8FB4 File Offset: 0x000A7FB4
		// (set) Token: 0x06000851 RID: 2129 RVA: 0x000A8FF8 File Offset: 0x000A7FF8
		public bool Cancel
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
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜂ = value;
			}
		}

		/// <summary>
		/// Gets or sets the row bounds.
		/// </summary>
		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000852 RID: 2130 RVA: 0x000A903C File Offset: 0x000A803C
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
				return this.ᜃ;
			}
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x000A9080 File Offset: 0x000A8080
		internal EndRowLayoutEventArgs(int A_0, bool A_1, RectangleF A_2)
		{
			this.ᜀ = A_0;
			this.ᜁ = A_1;
			this.ᜃ = A_2;
		}

		// Token: 0x04000806 RID: 2054
		private bool \u2460\u00AF\u009D\u00A9;

		// Token: 0x04000807 RID: 2055
		private int ᜀ;

		// Token: 0x04000808 RID: 2056
		private long \u25D8\u008D\u00A4\u00A9;

		// Token: 0x04000809 RID: 2057
		private float[] \u2593\u00AB\u0084\u008E;

		// Token: 0x0400080A RID: 2058
		private float[] \u2460\u0097\u00A1\u0098;

		// Token: 0x0400080B RID: 2059
		private bool ᜁ;

		// Token: 0x0400080C RID: 2060
		private bool ᜂ;

		// Token: 0x0400080D RID: 2061
		private RectangleF ᜃ;
	}
}
