using System;
using System.Runtime.InteropServices;

namespace Spire.Pdf.HtmlConverter.Natives
{
	// Token: 0x02000DCD RID: 3533
	[ComVisible(true)]
	public struct DOCHOSTUIINFO
	{
		// Token: 0x04005313 RID: 21267
		[MarshalAs(UnmanagedType.U4)]
		public uint cbSize;

		// Token: 0x04005314 RID: 21268
		private byte[] \u2609\u0081\u0083\u00A2;

		// Token: 0x04005315 RID: 21269
		private bool \u2460\u0092\u00A8\u0084;

		// Token: 0x04005316 RID: 21270
		[MarshalAs(UnmanagedType.U4)]
		public uint dwFlags;

		// Token: 0x04005317 RID: 21271
		[MarshalAs(UnmanagedType.U4)]
		public uint dwDoubleClick;

		// Token: 0x04005318 RID: 21272
		private long[] \u2593\u0080\u00AE\u0089;

		// Token: 0x04005319 RID: 21273
		[MarshalAs(UnmanagedType.LPWStr)]
		public string pchHostCss;

		// Token: 0x0400531A RID: 21274
		[MarshalAs(UnmanagedType.LPWStr)]
		public string pchHostNS;
	}
}
