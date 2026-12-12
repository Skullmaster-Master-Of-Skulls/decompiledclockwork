using System;
using System.Threading;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000028 RID: 40
	public class WaitHandleAsyncResult : AsyncResult
	{
		// Token: 0x06000171 RID: 369 RVA: 0x00006F22 File Offset: 0x00005F22
		public WaitHandleAsyncResult(WaitHandle waitHandle, AsyncCallback callback, object state)
			: base(callback, state)
		{
			if (waitHandle == null)
			{
				throw new ArgumentNullException("waitHandle");
			}
			this._waitHandle = waitHandle;
			this.StartWait(this._waitHandle);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00006F58 File Offset: 0x00005F58
		protected virtual void OnSignalled(object state, bool timedOut)
		{
			lock (this._lock)
			{
				this._registeredWaitHandle.Unregister(null);
			}
			if (timedOut)
			{
				base.Complete(false, new TimeoutException());
				return;
			}
			base.Complete(false);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00006FB0 File Offset: 0x00005FB0
		protected virtual void StartWait(WaitHandle waitHandle)
		{
			lock (this._lock)
			{
				this._registeredWaitHandle = ThreadPool.RegisterWaitForSingleObject(waitHandle, new WaitOrTimerCallback(this.OnSignalled), null, -1, true);
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00007000 File Offset: 0x00006000
		protected WaitHandle WaitHandle
		{
			get
			{
				return this._waitHandle;
			}
		}

		// Token: 0x04000351 RID: 849
		private RegisteredWaitHandle _registeredWaitHandle;

		// Token: 0x04000352 RID: 850
		private object _lock = new object();

		// Token: 0x04000353 RID: 851
		private WaitHandle _waitHandle;
	}
}
