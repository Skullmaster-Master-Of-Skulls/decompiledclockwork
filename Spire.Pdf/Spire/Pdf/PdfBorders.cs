using System;
using Spire.Pdf.Graphics;

namespace Spire.Pdf
{
	// Token: 0x02000DF0 RID: 3568
	public class PdfBorders
	{
		/// <summary>
		/// Gets or sets the left.
		/// </summary>
		/// <value>The left.</value>
		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x060069C6 RID: 27078 RVA: 0x0055D124 File Offset: 0x0055C124
		// (set) Token: 0x060069C7 RID: 27079 RVA: 0x0055D168 File Offset: 0x0055C168
		public PdfPen Left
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
		/// Gets or sets the right.
		/// </summary>
		/// <value>The right.</value>
		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x060069C8 RID: 27080 RVA: 0x0055D1AC File Offset: 0x0055C1AC
		// (set) Token: 0x060069C9 RID: 27081 RVA: 0x0055D1F0 File Offset: 0x0055C1F0
		public PdfPen Right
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
		/// Gets or sets the top.
		/// </summary>
		/// <value>The top.</value>
		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x060069CA RID: 27082 RVA: 0x0055D234 File Offset: 0x0055C234
		// (set) Token: 0x060069CB RID: 27083 RVA: 0x0055D278 File Offset: 0x0055C278
		public PdfPen Top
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
		/// Gets or sets the bottom.
		/// </summary>
		/// <value>The bottom.</value>
		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x060069CC RID: 27084 RVA: 0x0055D2BC File Offset: 0x0055C2BC
		// (set) Token: 0x060069CD RID: 27085 RVA: 0x0055D300 File Offset: 0x0055C300
		public PdfPen Bottom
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
		/// Sets all.
		/// </summary>
		/// <value>All.</value>
		// Token: 0x170008E1 RID: 2273
		// (set) Token: 0x060069CE RID: 27086 RVA: 0x0055D344 File Offset: 0x0055C344
		public PdfPen All
		{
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
				this.ᜂ = value;
				this.ᜁ = value;
				this.ᜀ = value;
			}
		}

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x060069CF RID: 27087 RVA: 0x0055D3A4 File Offset: 0x0055C3A4
		internal bool IsAll
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜀ != this.ᜂ)
						{
							return false;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0051;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num = 3;
							continue;
						}
						break;
					case 1:
						goto IL_0051;
					case 3:
						goto IL_0096;
					}
					if (this.ᜀ == this.ᜁ)
					{
						num = 1;
						continue;
					}
					return false;
					IL_0051:
					num = 0;
				}
				IL_0096:
				return this.ᜀ == this.ᜃ;
			}
		}

		/// <summary>
		/// Gets the default.
		/// </summary>
		/// <value>The default.</value>
		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x060069D0 RID: 27088 RVA: 0x0055D44C File Offset: 0x0055C44C
		public static PdfBorders Default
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
				return new PdfBorders();
			}
		}

		// Token: 0x060069D1 RID: 27089 RVA: 0x0055D48C File Offset: 0x0055C48C
		public PdfBorders()
		{
			this.ᜀ = (this.ᜁ = (this.ᜂ = (this.ᜃ = new PdfPen(new PdfRGBColor(0, 0, 0))
			{
				DashStyle = PdfDashStyle.Solid
			})));
		}

		// Token: 0x04005420 RID: 21536
		private int \u25D9\u0084\u0099\u008E;

		// Token: 0x04005421 RID: 21537
		private PdfPen ᜀ;

		// Token: 0x04005422 RID: 21538
		private PdfPen ᜁ;

		// Token: 0x04005423 RID: 21539
		private PdfPen ᜂ;

		// Token: 0x04005424 RID: 21540
		private float[] \u2609\u0099\u0088\u0083;

		// Token: 0x04005425 RID: 21541
		private PdfPen ᜃ;
	}
}
