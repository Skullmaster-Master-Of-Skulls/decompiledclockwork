using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Contains information about layout`s element .
	/// </summary>
	// Token: 0x020000F4 RID: 244
	public class EndPageLayoutEventArgs : PdfCancelEventArgs
	{
		/// <summary>
		/// Gets a result of the lay outing on the page.
		/// </summary>
		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x000A867C File Offset: 0x000A767C
		public PdfLayoutResult Result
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
		/// Gets or sets a value indicating the next page where the element should be layout if the process is not finished or stopped.
		/// </summary>
		/// <remarks>The default value is null. In this case the element will be layout on the next page.</remarks>
		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x000A86C0 File Offset: 0x000A76C0
		// (set) Token: 0x06000813 RID: 2067 RVA: 0x000A8704 File Offset: 0x000A7704
		public PdfNewPage NextPage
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
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="result">The result.</param>
		// Token: 0x06000814 RID: 2068 RVA: 0x000A8748 File Offset: 0x000A7748
		public EndPageLayoutEventArgs(PdfLayoutResult result)
		{
			int num = 6;
			base..ctor();
			if (result == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf683\ue385ﮇﾉ\ue08b揄", num));
			}
			this.ᜀ = result;
		}

		// Token: 0x040007E2 RID: 2018
		private float \u2609\u0087\u008C\u00B0;

		// Token: 0x040007E3 RID: 2019
		private string \u2460\u0091\u00AE\u00A2;

		// Token: 0x040007E4 RID: 2020
		private PdfLayoutResult ᜀ;

		// Token: 0x040007E5 RID: 2021
		private bool \u25D8\u00ABª\u00AB;

		// Token: 0x040007E6 RID: 2022
		private PdfNewPage ᜁ;
	}
}
