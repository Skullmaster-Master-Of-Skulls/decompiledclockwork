using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Data for event before lay outing of the page.
	/// </summary>
	// Token: 0x020000F2 RID: 242
	public class BeginPageLayoutEventArgs : PdfCancelEventArgs
	{
		/// <summary>
		/// Gets or sets value that indicates the lay outing bounds on the page.
		/// </summary>
		// Token: 0x1700026A RID: 618
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x000A84C0 File Offset: 0x000A74C0
		// (set) Token: 0x0600080B RID: 2059 RVA: 0x000A8504 File Offset: 0x000A7504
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
		/// Gets the page where the lay outing should start.
		/// </summary>
		// Token: 0x1700026B RID: 619
		// (get) Token: 0x0600080C RID: 2060 RVA: 0x000A8548 File Offset: 0x000A7548
		public PdfPageBase Page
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
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="bounds">The bounds.</param>
		/// <param name="page">The page.</param>
		// Token: 0x0600080D RID: 2061 RVA: 0x000A858C File Offset: 0x000A758C
		public BeginPageLayoutEventArgs(RectangleF bounds, PdfPageBase page)
		{
			int num = 2;
			base..ctor();
			if (page == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf07f\ue381\ue383\ue385", num));
			}
			this.ᜀ = bounds;
			this.ᜁ = page;
		}

		// Token: 0x040007D8 RID: 2008
		private byte \u25D9\u008E\u009B\u0087;

		// Token: 0x040007D9 RID: 2009
		private RectangleF ᜀ;

		// Token: 0x040007DA RID: 2010
		private float[] \u25D8\u0091ª\u00AC;

		// Token: 0x040007DB RID: 2011
		private bool[] \u2460\u0098\u00AF\u0088;

		// Token: 0x040007DC RID: 2012
		private PdfPageBase ᜁ;
	}
}
