using System;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Contains information about layout`s element .
	/// </summary>
	// Token: 0x02000F2E RID: 3886
	public class EndTextPageLayoutEventArgs : EndPageLayoutEventArgs
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="result">The result.</param>
		// Token: 0x060073BB RID: 29627 RVA: 0x005D9AE4 File Offset: 0x005D8AE4
		public EndTextPageLayoutEventArgs(PdfTextLayoutResult result)
			: base(result)
		{
		}

		/// <summary>
		/// Gets a result of the lay outing on the page.
		/// </summary>
		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x060073BC RID: 29628 RVA: 0x005D9AF8 File Offset: 0x005D8AF8
		public new PdfTextLayoutResult Result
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
				return base.Result as PdfTextLayoutResult;
			}
		}
	}
}
