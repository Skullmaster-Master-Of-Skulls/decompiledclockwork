using System;
using System.IO;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000D8 RID: 216
	internal class ClosableStream : DelegatedStream
	{
		// Token: 0x060006F0 RID: 1776 RVA: 0x0001E755 File Offset: 0x0001D755
		public ClosableStream(Stream stream, EventHandler onClose)
			: base(stream)
		{
			this.onClose = onClose;
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x0001E765 File Offset: 0x0001D765
		public override void Close()
		{
			if (this.onClose != null)
			{
				this.onClose(this, new EventArgs());
			}
		}

		// Token: 0x04000571 RID: 1393
		private EventHandler onClose;
	}
}
