using System;

namespace Spire.Pdf
{
	/// <summary>
	/// Represents DrawPageInBooklet Event arguments.
	/// </summary>
	// Token: 0x02000E0F RID: 3599
	public class DrawPageInBookletEventArgs : EventArgs
	{
		/// <summary>
		/// Gets the page of the source file.
		/// </summary>
		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x06006B06 RID: 27398 RVA: 0x0056B76C File Offset: 0x0056A76C
		public PdfPageBase PageInSource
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
		/// Gets the index of the source page, basing on 0.
		/// </summary>
		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x06006B07 RID: 27399 RVA: 0x0056B7B0 File Offset: 0x0056A7B0
		public int PageNumberInSource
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
		}

		/// <summary>
		/// Gets the page of the booklet.
		/// </summary>
		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x06006B08 RID: 27400 RVA: 0x0056B7F4 File Offset: 0x0056A7F4
		public PdfPageBase PageInBooklet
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
				return this.ᜂ;
			}
		}

		/// <summary>
		/// Gets the index of the booklet page, basing on 0.
		/// </summary>
		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x06006B09 RID: 27401 RVA: 0x0056B838 File Offset: 0x0056A838
		public int PageNumberInBooklet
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
		}

		// Token: 0x06006B0A RID: 27402 RVA: 0x0056B87C File Offset: 0x0056A87C
		internal DrawPageInBookletEventArgs(PdfPageBase A_0, int A_1, PdfPageBase A_2, int A_3)
		{
			this.ᜀ = A_0;
			this.ᜁ = A_1;
			this.ᜂ = A_2;
			this.ᜃ = A_3;
		}

		// Token: 0x040054FD RID: 21757
		private byte \u25D8\u0081\u0086\u00A0;

		// Token: 0x040054FE RID: 21758
		private PdfPageBase ᜀ;

		// Token: 0x040054FF RID: 21759
		private int ᜁ;

		// Token: 0x04005500 RID: 21760
		private PdfPageBase ᜂ;

		// Token: 0x04005501 RID: 21761
		private int ᜃ;
	}
}
