using System;
using System.Threading;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000026 RID: 38
	public abstract class AsyncResult : IAsyncResult
	{
		// Token: 0x06000165 RID: 357 RVA: 0x00006D0F File Offset: 0x00005D0F
		protected AsyncResult()
			: this(null, null)
		{
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00006D19 File Offset: 0x00005D19
		protected AsyncResult(object state)
			: this(null, state)
		{
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00006D23 File Offset: 0x00005D23
		protected AsyncResult(AsyncCallback callback, object state)
		{
			this._callback = callback;
			this._state = state;
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000168 RID: 360 RVA: 0x00006D39 File Offset: 0x00005D39
		public object AsyncState
		{
			get
			{
				return this._state;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000169 RID: 361 RVA: 0x00006D44 File Offset: 0x00005D44
		public virtual WaitHandle AsyncWaitHandle
		{
			get
			{
				if (this._event == null)
				{
					bool completed = this._completed;
					lock (this)
					{
						if (this._event == null)
						{
							this._event = new ManualResetEvent(this._completed);
						}
					}
					if (!completed && this._completed)
					{
						this._event.Set();
					}
				}
				return this._event;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600016A RID: 362 RVA: 0x00006DB8 File Offset: 0x00005DB8
		public bool CompletedSynchronously
		{
			get
			{
				return this._completedSync;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00006DC0 File Offset: 0x00005DC0
		public bool IsCompleted
		{
			get
			{
				return this._completed;
			}
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00006DC8 File Offset: 0x00005DC8
		protected void Complete(bool completedSynchronously)
		{
			this.Complete(completedSynchronously, null);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00006DD4 File Offset: 0x00005DD4
		protected void Complete(bool completedSynchronously, Exception exception)
		{
			this._completed = true;
			this._completedSync = completedSynchronously;
			this._exception = exception;
			if (this._event != null)
			{
				this._event.Set();
			}
			try
			{
				if (this._callback != null)
				{
					this._callback(this);
				}
			}
			catch (ThreadAbortException)
			{
			}
			catch (Exception ex)
			{
				ex = new Exception(SR.GetString("WSE104"), ex);
				ThreadPool.QueueUserWorkItem(new WaitCallback(this.RaiseUnhandledException), ex);
			}
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00006E68 File Offset: 0x00005E68
		public static void End(IAsyncResult result)
		{
			if (result == null)
			{
				throw new ArgumentNullException("result");
			}
			AsyncResult asyncResult = result as AsyncResult;
			if (asyncResult == null)
			{
				throw new ArgumentException(SR.GetString("WSE103"), "result");
			}
			if (asyncResult._endCalled)
			{
				throw new InvalidOperationException(SR.GetString("WSE102"));
			}
			asyncResult._endCalled = true;
			if (!asyncResult._completed)
			{
				asyncResult.AsyncWaitHandle.WaitOne();
			}
			if (asyncResult._event != null)
			{
				((IDisposable)asyncResult._event).Dispose();
			}
			if (asyncResult._exception != null)
			{
				throw new AsynchronousOperationException(asyncResult._exception);
			}
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00006EFC File Offset: 0x00005EFC
		private void RaiseUnhandledException(object o)
		{
			Exception ex = (Exception)o;
			throw ex;
		}

		// Token: 0x0400034A RID: 842
		private AsyncCallback _callback;

		// Token: 0x0400034B RID: 843
		private bool _completed;

		// Token: 0x0400034C RID: 844
		private bool _completedSync;

		// Token: 0x0400034D RID: 845
		private bool _endCalled;

		// Token: 0x0400034E RID: 846
		private Exception _exception;

		// Token: 0x0400034F RID: 847
		private ManualResetEvent _event;

		// Token: 0x04000350 RID: 848
		private object _state;
	}
}
