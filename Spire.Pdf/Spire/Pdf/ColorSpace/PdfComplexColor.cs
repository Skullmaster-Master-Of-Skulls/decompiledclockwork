using System;

namespace Spire.Pdf.ColorSpace
{
	/// <summary>
	/// Represents the extended color, based on a complex colorspace. 
	/// </summary>
	// Token: 0x02000E10 RID: 3600
	public abstract class PdfComplexColor
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="colorspace">The colorspace.</param>
		// Token: 0x06006B0B RID: 27403 RVA: 0x0056B8AC File Offset: 0x0056A8AC
		public PdfComplexColor(PdfColorSpaces colorspace)
		{
			this.m_colorspace = colorspace;
		}

		/// <summary>
		/// Gets the Colorspace
		/// </summary>
		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x06006B0C RID: 27404 RVA: 0x0056B8C8 File Offset: 0x0056A8C8
		public PdfColorSpaces ColorSpace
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
				return this.m_colorspace;
			}
		}

		// Token: 0x04005502 RID: 21762
		private long \u2460\u00A5\u00AB\u00AD;

		// Token: 0x04005503 RID: 21763
		protected PdfColorSpaces m_colorspace;
	}
}
