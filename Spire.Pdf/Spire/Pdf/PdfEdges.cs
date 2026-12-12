using System;

namespace Spire.Pdf
{
	// Token: 0x02000DF1 RID: 3569
	public class PdfEdges
	{
		/// <summary>
		/// Gets or sets the left.
		/// </summary>
		/// <value>The left.</value>
		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x060069D2 RID: 27090 RVA: 0x0055D4D8 File Offset: 0x0055C4D8
		// (set) Token: 0x060069D3 RID: 27091 RVA: 0x0055D51C File Offset: 0x0055C51C
		public int Left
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
		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x060069D4 RID: 27092 RVA: 0x0055D560 File Offset: 0x0055C560
		// (set) Token: 0x060069D5 RID: 27093 RVA: 0x0055D5A4 File Offset: 0x0055C5A4
		public int Right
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
		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x060069D6 RID: 27094 RVA: 0x0055D5E8 File Offset: 0x0055C5E8
		// (set) Token: 0x060069D7 RID: 27095 RVA: 0x0055D62C File Offset: 0x0055C62C
		public int Top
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
		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x060069D8 RID: 27096 RVA: 0x0055D670 File Offset: 0x0055C670
		// (set) Token: 0x060069D9 RID: 27097 RVA: 0x0055D6B4 File Offset: 0x0055C6B4
		public int Bottom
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
		// Token: 0x170008E8 RID: 2280
		// (set) Token: 0x060069DA RID: 27098 RVA: 0x0055D6F8 File Offset: 0x0055C6F8
		public int All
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

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x060069DB RID: 27099 RVA: 0x0055D758 File Offset: 0x0055C758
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
						goto IL_0051;
					case 1:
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
					case 3:
						goto IL_0096;
					}
					if (this.ᜀ == this.ᜁ)
					{
						num = 0;
						continue;
					}
					return false;
					IL_0051:
					num = 1;
				}
				IL_0096:
				return this.ᜀ == this.ᜃ;
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x060069DC RID: 27100 RVA: 0x0055D800 File Offset: 0x0055C800
		public PdfEdges()
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="left">The left.</param>
		/// <param name="right">The right.</param>
		/// <param name="top">The top.</param>
		/// <param name="bottom">The bottom.</param>
		// Token: 0x060069DD RID: 27101 RVA: 0x0055D814 File Offset: 0x0055C814
		public PdfEdges(int left, int right, int top, int bottom)
		{
			this.ᜀ = left;
			this.ᜁ = right;
			this.ᜂ = top;
			this.ᜃ = bottom;
		}

		// Token: 0x04005426 RID: 21542
		private int ᜀ;

		// Token: 0x04005427 RID: 21543
		private byte[] \u2593\u0086ª\u0092;

		// Token: 0x04005428 RID: 21544
		private int ᜁ;

		// Token: 0x04005429 RID: 21545
		private int ᜂ;

		// Token: 0x0400542A RID: 21546
		private int ᜃ;
	}
}
