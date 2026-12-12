using System;
using System.IO;
using System.Threading;

namespace System.Net
{
	// Token: 0x02000226 RID: 550
	internal class ClosableStream : DelegatedStream
	{
		// Token: 0x06001432 RID: 5170 RVA: 0x0006B487 File Offset: 0x00069687
		internal ClosableStream(Stream stream, EventHandler onClose)
			: base(stream)
		{
			this.onClose = onClose;
		}

		// Token: 0x06001433 RID: 5171 RVA: 0x0006B497 File Offset: 0x00069697
		public override void Close()
		{
			if (Interlocked.Increment(ref this.closed) == 1 && this.onClose != null)
			{
				this.onClose(this, new EventArgs());
			}
		}

		// Token: 0x0400160F RID: 5647
		private EventHandler onClose;

		// Token: 0x04001610 RID: 5648
		private int closed;
	}
}
