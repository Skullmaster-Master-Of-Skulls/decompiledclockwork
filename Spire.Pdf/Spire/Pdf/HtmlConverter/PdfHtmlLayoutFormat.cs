using System;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.HtmlConverter
{
	// Token: 0x02000F3B RID: 3899
	public class PdfHtmlLayoutFormat
	{
		/// <summary>
		/// Gets or sets layout type of the element.
		/// </summary>
		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x06007435 RID: 29749 RVA: 0x005DEB38 File Offset: 0x005DDB38
		// (set) Token: 0x06007436 RID: 29750 RVA: 0x005DEB7C File Offset: 0x005DDB7C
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
		/// If html view is larger than pdf page, zooms out it to fit pdf page.
		/// But if html view is smaller than, will not zoom in it.
		/// </summary>
		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x06007437 RID: 29751 RVA: 0x005DEBC0 File Offset: 0x005DDBC0
		// (set) Token: 0x06007438 RID: 29752 RVA: 0x005DEC04 File Offset: 0x005DDC04
		public Clip FitToPage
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
		/// If html view is larger than page, resize pdf page to fit html view.
		/// But if html view is smaller than, will not resize pdf page.
		/// </summary>
		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x06007439 RID: 29753 RVA: 0x005DEC48 File Offset: 0x005DDC48
		// (set) Token: 0x0600743A RID: 29754 RVA: 0x005DEC8C File Offset: 0x005DDC8C
		public Clip FitToHtml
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
		/// If html view is smaller than page, trim pdf page to fit html view.
		/// </summary>
		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x0600743B RID: 29755 RVA: 0x005DECD0 File Offset: 0x005DDCD0
		// (set) Token: 0x0600743C RID: 29756 RVA: 0x005DED14 File Offset: 0x005DDD14
		public Clip TrimPage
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
		/// The maximum time in milliseconds to wait the completion of loading html.
		/// Default is 30000.
		/// </summary>
		// Token: 0x17000C2C RID: 3116
		// (get) Token: 0x0600743D RID: 29757 RVA: 0x005DED58 File Offset: 0x005DDD58
		// (set) Token: 0x0600743E RID: 29758 RVA: 0x005DED9C File Offset: 0x005DDD9C
		public int LoadHtmlTimeout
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
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜄ = value;
			}
		}

		// Token: 0x04005F79 RID: 24441
		private bool \u2609\u0085\u008F\u0082;

		// Token: 0x04005F7A RID: 24442
		private string \u25D8\u00A5\u0098\u0082;

		// Token: 0x04005F7B RID: 24443
		private PdfLayoutType ᜀ = PdfLayoutType.OnePage;

		// Token: 0x04005F7C RID: 24444
		private Clip ᜁ;

		// Token: 0x04005F7D RID: 24445
		private Clip ᜂ;

		// Token: 0x04005F7E RID: 24446
		private Clip ᜃ;

		// Token: 0x04005F7F RID: 24447
		private string \u25D8\u00AE\u009A\u008F;

		// Token: 0x04005F80 RID: 24448
		private int ᜄ = 30000;
	}
}
