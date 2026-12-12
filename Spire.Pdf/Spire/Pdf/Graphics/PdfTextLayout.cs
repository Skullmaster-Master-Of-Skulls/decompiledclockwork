using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	// Token: 0x020000F8 RID: 248
	public class PdfTextLayout
	{
		// Token: 0x17000272 RID: 626
		// (get) Token: 0x0600081B RID: 2075 RVA: 0x000A88E0 File Offset: 0x000A78E0
		// (set) Token: 0x0600081C RID: 2076 RVA: 0x000A8924 File Offset: 0x000A7924
		public PdfLayoutType Layout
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

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x0600081D RID: 2077 RVA: 0x000A8968 File Offset: 0x000A7968
		// (set) Token: 0x0600081E RID: 2078 RVA: 0x000A89AC File Offset: 0x000A79AC
		public PdfLayoutBreakType Break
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
				this.ᜃ = value;
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x0600081F RID: 2079 RVA: 0x000A89F0 File Offset: 0x000A79F0
		// (set) Token: 0x06000820 RID: 2080 RVA: 0x000A8A34 File Offset: 0x000A7A34
		public RectangleF PaginateBounds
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
				this.ᜀ = true;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000821 RID: 2081 RVA: 0x000A8A80 File Offset: 0x000A7A80
		internal bool UsePaginateBounds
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

		// Token: 0x06000822 RID: 2082 RVA: 0x000A8AC4 File Offset: 0x000A7AC4
		public PdfTextLayout()
		{
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x000A8AD8 File Offset: 0x000A7AD8
		public PdfTextLayout(PdfTextLayout baseFormat)
		{
			int num = 4;
			this..ctor();
			if (baseFormat == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue081\ue583\uf585\ued87첉\ue38bﲍﶏ\uf391\ue093", num));
			}
			this.Break = baseFormat.Break;
			this.Layout = baseFormat.Layout;
			this.PaginateBounds = baseFormat.PaginateBounds;
			this.ᜀ = baseFormat.UsePaginateBounds;
		}

		// Token: 0x040007F5 RID: 2037
		private bool ᜀ;

		// Token: 0x040007F6 RID: 2038
		private RectangleF ᜁ;

		// Token: 0x040007F7 RID: 2039
		private PdfLayoutType ᜂ;

		// Token: 0x040007F8 RID: 2040
		private int[] \u2593\u00A7\u008D\u0099;

		// Token: 0x040007F9 RID: 2041
		private PdfLayoutBreakType ᜃ;
	}
}
