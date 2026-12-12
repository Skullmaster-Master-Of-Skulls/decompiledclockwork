using System;
using System.Collections;
using System.Threading;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000B7 RID: 183
	public sealed class SoapMessageQueue : IDisposable
	{
		// Token: 0x060005DA RID: 1498 RVA: 0x00018420 File Offset: 0x00017420
		~SoapMessageQueue()
		{
			if (!this._disposed)
			{
				this.Dispose(false);
			}
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x00018458 File Offset: 0x00017458
		public IAsyncResult BeginDequeue(AsyncCallback callback, object state)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("SoapMessageQueue");
			}
			IAsyncResult asyncResult;
			lock (this._syncRoot)
			{
				asyncResult = new WaitHandleAsyncResult(this._waitHandle, callback, state);
			}
			return asyncResult;
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x000184B0 File Offset: 0x000174B0
		public int Count
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("SoapMessageQueue");
				}
				return Interlocked.CompareExchange(ref this._count, 0, 0);
			}
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x000184D4 File Offset: 0x000174D4
		public object Dequeue()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("SoapMessageQueue");
			}
			object obj;
			lock (this._syncRoot)
			{
				obj = this.DequeueInternal();
			}
			return obj;
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00018524 File Offset: 0x00017524
		private object DequeueInternal()
		{
			object obj = this._queue.Dequeue();
			if (Interlocked.Decrement(ref this._count) != 0)
			{
				this._waitHandle.Set();
			}
			return obj;
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00018557 File Offset: 0x00017557
		public void Dispose()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("SoapMessageQueue");
			}
			this.Dispose(true);
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00018574 File Offset: 0x00017574
		private void Dispose(bool disposing)
		{
			lock (this._syncRoot)
			{
				this._disposed = true;
				this._queue.Clear();
				this._waitHandle.Close();
				if (disposing)
				{
					GC.SuppressFinalize(this);
				}
			}
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x000185D0 File Offset: 0x000175D0
		public object EndDequeue(IAsyncResult ar)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("SoapMessageQueue");
			}
			if (ar == null)
			{
				throw new ArgumentNullException("ar");
			}
			object obj;
			lock (this._syncRoot)
			{
				AsyncResult.End(ar);
				obj = this.DequeueInternal();
			}
			return obj;
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x00018634 File Offset: 0x00017634
		public void Enqueue(object obj)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("SoapMessageQueue");
			}
			lock (this._syncRoot)
			{
				this._queue.Enqueue(obj);
				if (Interlocked.Increment(ref this._count) == 1)
				{
					this._waitHandle.Set();
				}
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x000186A0 File Offset: 0x000176A0
		public object SyncRoot
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("SoapMessageQueue");
				}
				return this._syncRoot;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x000186BB File Offset: 0x000176BB
		public WaitHandle WaitHandle
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("SoapMessageQueue");
				}
				return this._waitHandle;
			}
		}

		// Token: 0x040004F2 RID: 1266
		private int _count;

		// Token: 0x040004F3 RID: 1267
		private bool _disposed;

		// Token: 0x040004F4 RID: 1268
		private Queue _queue = new Queue();

		// Token: 0x040004F5 RID: 1269
		private object _syncRoot = new object();

		// Token: 0x040004F6 RID: 1270
		private AutoResetEvent _waitHandle = new AutoResetEvent(false);
	}
}
