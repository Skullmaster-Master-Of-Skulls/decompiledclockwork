using System;
using System.Threading;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000A3 RID: 163
	public abstract class SoapChannel
	{
		// Token: 0x06000506 RID: 1286 RVA: 0x000145D8 File Offset: 0x000135D8
		protected SoapChannel()
		{
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x000145E0 File Offset: 0x000135E0
		protected SoapChannel(SoapChannelCapabilities capabilities)
		{
			this._capabilities = capabilities;
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x000145EF File Offset: 0x000135EF
		public SoapChannelCapabilities Capabilities
		{
			get
			{
				return this._capabilities;
			}
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x000145F7 File Offset: 0x000135F7
		public virtual void Close()
		{
			if (Interlocked.CompareExchange(ref this._closed, 1, 0) == 1)
			{
				return;
			}
			this.OnClosed();
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600050A RID: 1290 RVA: 0x00014610 File Offset: 0x00013610
		// (remove) Token: 0x0600050B RID: 1291 RVA: 0x00014629 File Offset: 0x00013629
		public event EventHandler Closed;

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x00014642 File Offset: 0x00013642
		public virtual bool IsClosed
		{
			get
			{
				return Interlocked.CompareExchange(ref this._closed, 0, 0) == 1;
			}
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00014654 File Offset: 0x00013654
		protected void OnClosed()
		{
			if (this.Closed != null)
			{
				this.Closed(this, EventArgs.Empty);
				this.Closed = null;
			}
		}

		// Token: 0x040004AD RID: 1197
		private SoapChannelCapabilities _capabilities;

		// Token: 0x040004AE RID: 1198
		private int _closed;
	}
}
