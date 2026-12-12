using System;
using System.IO;

namespace System.Net
{
	// Token: 0x020001A7 RID: 423
	internal sealed class SyncMemoryStream : MemoryStream, IRequestLifetimeTracker
	{
		// Token: 0x0600109B RID: 4251 RVA: 0x0005980C File Offset: 0x00057A0C
		internal SyncMemoryStream(byte[] bytes)
			: base(bytes, false)
		{
			this.m_ReadTimeout = (this.m_WriteTimeout = -1);
		}

		// Token: 0x0600109C RID: 4252 RVA: 0x00059834 File Offset: 0x00057A34
		internal SyncMemoryStream(int initialCapacity)
			: base(initialCapacity)
		{
			this.m_ReadTimeout = (this.m_WriteTimeout = -1);
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x00059858 File Offset: 0x00057A58
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			int num = this.Read(buffer, offset, count);
			return new LazyAsyncResult(null, state, callback, num);
		}

		// Token: 0x0600109E RID: 4254 RVA: 0x00059880 File Offset: 0x00057A80
		public override int EndRead(IAsyncResult asyncResult)
		{
			LazyAsyncResult lazyAsyncResult = (LazyAsyncResult)asyncResult;
			return (int)lazyAsyncResult.InternalWaitForCompletion();
		}

		// Token: 0x0600109F RID: 4255 RVA: 0x0005989F File Offset: 0x00057A9F
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			this.Write(buffer, offset, count);
			return new LazyAsyncResult(null, state, callback, null);
		}

		// Token: 0x060010A0 RID: 4256 RVA: 0x000598B8 File Offset: 0x00057AB8
		public override void EndWrite(IAsyncResult asyncResult)
		{
			LazyAsyncResult lazyAsyncResult = (LazyAsyncResult)asyncResult;
			lazyAsyncResult.InternalWaitForCompletion();
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x060010A1 RID: 4257 RVA: 0x000598D3 File Offset: 0x00057AD3
		public override bool CanTimeout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x060010A2 RID: 4258 RVA: 0x000598D6 File Offset: 0x00057AD6
		// (set) Token: 0x060010A3 RID: 4259 RVA: 0x000598DE File Offset: 0x00057ADE
		public override int ReadTimeout
		{
			get
			{
				return this.m_ReadTimeout;
			}
			set
			{
				this.m_ReadTimeout = value;
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x060010A4 RID: 4260 RVA: 0x000598E7 File Offset: 0x00057AE7
		// (set) Token: 0x060010A5 RID: 4261 RVA: 0x000598EF File Offset: 0x00057AEF
		public override int WriteTimeout
		{
			get
			{
				return this.m_WriteTimeout;
			}
			set
			{
				this.m_WriteTimeout = value;
			}
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x000598F8 File Offset: 0x00057AF8
		public void TrackRequestLifetime(long requestStartTimestamp)
		{
			this.m_RequestLifetimeSetter = new RequestLifetimeSetter(requestStartTimestamp);
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x00059906 File Offset: 0x00057B06
		protected override void Dispose(bool disposing)
		{
			if (this.m_Disposed)
			{
				return;
			}
			this.m_Disposed = true;
			if (disposing)
			{
				RequestLifetimeSetter.Report(this.m_RequestLifetimeSetter);
			}
			base.Dispose(disposing);
		}

		// Token: 0x0400138D RID: 5005
		private int m_ReadTimeout;

		// Token: 0x0400138E RID: 5006
		private int m_WriteTimeout;

		// Token: 0x0400138F RID: 5007
		private RequestLifetimeSetter m_RequestLifetimeSetter;

		// Token: 0x04001390 RID: 5008
		private bool m_Disposed;
	}
}
