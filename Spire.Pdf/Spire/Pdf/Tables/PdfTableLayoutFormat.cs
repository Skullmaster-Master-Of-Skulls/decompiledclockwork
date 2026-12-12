using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Tables
{
	/// <summary>
	/// Represents the parameters for Light Table layout.
	/// </summary>  
	// Token: 0x020000F7 RID: 247
	public class PdfTableLayoutFormat : PdfTextLayout
	{
		/// <summary>
		/// Gets or sets the start column index.
		/// </summary>
		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000815 RID: 2069 RVA: 0x000A8784 File Offset: 0x000A7784
		// (set) Token: 0x06000816 RID: 2070 RVA: 0x000A87C8 File Offset: 0x000A77C8
		public int StartColumnIndex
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
		/// Gets or sets the end column index.
		/// </summary>
		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000817 RID: 2071 RVA: 0x000A880C File Offset: 0x000A780C
		// (set) Token: 0x06000818 RID: 2072 RVA: 0x000A8850 File Offset: 0x000A7850
		public int EndColumnIndex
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
				int num = 15;
				while (value < 0)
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
						throw new ArgumentOutOfRangeException(PdfNamedAction.b("좌\ue18e\uf590킒杖ﮖ\uec98\uf69a\uf39c횞쾠잢삤\udfa6", num));
					}
				}
				this.ᜁ = value;
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06000819 RID: 2073 RVA: 0x000A88B8 File Offset: 0x000A78B8
		public PdfTableLayoutFormat()
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="baseFormat">The base format.</param>
		// Token: 0x0600081A RID: 2074 RVA: 0x000A88CC File Offset: 0x000A78CC
		public PdfTableLayoutFormat(PdfTextLayout baseFormat)
			: base(baseFormat)
		{
		}

		// Token: 0x040007ED RID: 2029
		private byte \u25D8\u0095\u00AF\u008A;

		// Token: 0x040007EE RID: 2030
		private byte[] \u25D9\u0082\u0098\u009F;

		// Token: 0x040007EF RID: 2031
		private string \u25D9\u0080\u00AC\u00A5;

		// Token: 0x040007F0 RID: 2032
		private bool[] \u25D9\u0087\u00A3\u00A4;

		// Token: 0x040007F1 RID: 2033
		private byte[] \u2593\u0090\u0087\u00A4;

		// Token: 0x040007F2 RID: 2034
		private float \u2609\u00A6\u0089\u007F;

		// Token: 0x040007F3 RID: 2035
		private int ᜀ;

		// Token: 0x040007F4 RID: 2036
		private int ᜁ;
	}
}
