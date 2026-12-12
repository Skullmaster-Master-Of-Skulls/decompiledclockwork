using System;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.ColorSpace
{
	/// <summary>
	/// Represents a device colorspace.
	/// </summary>
	// Token: 0x02000E1D RID: 3613
	public class PdfDeviceColorSpace : PdfColorSpaces
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="colorspace">The colorspace.</param>
		// Token: 0x06006B63 RID: 27491 RVA: 0x0056F280 File Offset: 0x0056E280
		public PdfDeviceColorSpace(PdfColorSpace colorspace)
		{
			this.ᜀ = colorspace;
		}

		/// <summary>
		/// Gets or sets the DeviceColorSpaceType
		/// </summary>
		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x06006B64 RID: 27492 RVA: 0x0056F29C File Offset: 0x0056E29C
		// (set) Token: 0x06006B65 RID: 27493 RVA: 0x0056F2E0 File Offset: 0x0056E2E0
		public PdfColorSpace DeviceColorSpaceType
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

		// Token: 0x04005554 RID: 21844
		private long \u2460\u0085\u0097\u0087;

		// Token: 0x04005555 RID: 21845
		private byte \u2609\u00A7\u0097\u0097;

		// Token: 0x04005556 RID: 21846
		private bool \u25D8\u00AB\u00A2\u009D;

		// Token: 0x04005557 RID: 21847
		private bool[] \u25D9\u00A6\u009A\u00AD;

		// Token: 0x04005558 RID: 21848
		private bool[] \u25D8\u00A8\u0097\u00A4;

		// Token: 0x04005559 RID: 21849
		private int[] \u2593\u008A\u00AD\u00A8;

		// Token: 0x0400555A RID: 21850
		private new PdfColorSpace ᜀ;
	}
}
