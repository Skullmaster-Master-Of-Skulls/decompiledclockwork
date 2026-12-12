using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Tables
{
	/// <summary>
	/// Represents a single column of the table.
	/// </summary>
	// Token: 0x0200010D RID: 269
	public class PdfColumn
	{
		/// <summary>
		/// Gets or sets the string format.
		/// </summary>
		/// <value>The string format.</value>
		// Token: 0x170002AE RID: 686
		// (get) Token: 0x060008E5 RID: 2277 RVA: 0x000AD034 File Offset: 0x000AC034
		// (set) Token: 0x060008E6 RID: 2278 RVA: 0x000AD078 File Offset: 0x000AC078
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
		/// Gets or sets the width of the column.
		/// </summary>
		// Token: 0x170002AF RID: 687
		// (get) Token: 0x060008E7 RID: 2279 RVA: 0x000AD0BC File Offset: 0x000AC0BC
		// (set) Token: 0x060008E8 RID: 2280 RVA: 0x000AD100 File Offset: 0x000AC100
		public float Width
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
				int num = 2;
				if (value >= 0f)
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
						this.ᜁ = value;
						return;
					}
				}
				throw new ArgumentException(PdfNamedAction.b("푿\uea81\ue183ꚅﾇ\ue389\ue88b揄\uf88f늑煉\ue395\ueb97\uee99벛ﲝ얟芡얣蚥\ud8a7얩\udfab잭쒯\udbb1슳펵颷풹즻펽ꊿꟁ뛃\ue8c5", num), PdfNamedAction.b("흿\ueb81\ue083\uf285\ue087", num));
			}
		}

		/// <summary>
		/// Gets or sets the column name.
		/// </summary>
		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x060008E9 RID: 2281 RVA: 0x000AD178 File Offset: 0x000AC178
		// (set) Token: 0x060008EA RID: 2282 RVA: 0x000AD1BC File Offset: 0x000AC1BC
		public string ColumnName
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
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x060008EB RID: 2283 RVA: 0x000AD200 File Offset: 0x000AC200
		public PdfColumn()
		{
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x000AD214 File Offset: 0x000AC214
		internal PdfColumn(float A_0)
			: this()
		{
			this.Width = A_0;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="columnName">Name of the column.</param>
		// Token: 0x060008ED RID: 2285 RVA: 0x000AD230 File Offset: 0x000AC230
		public PdfColumn(string columnName)
		{
			this.ᜃ = columnName;
			this.ᜁ = 10f;
		}

		// Token: 0x04000860 RID: 2144
		private bool \u25D9\u008F\u0096\u00A2;

		// Token: 0x04000861 RID: 2145
		private const float ᜀ = 10f;

		// Token: 0x04000862 RID: 2146
		private float ᜁ;

		// Token: 0x04000863 RID: 2147
		private PdfStringFormat ᜂ;

		// Token: 0x04000864 RID: 2148
		private string ᜃ;
	}
}
