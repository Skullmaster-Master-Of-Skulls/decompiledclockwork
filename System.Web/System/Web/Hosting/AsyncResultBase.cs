using System;
using System.Runtime.ExceptionServices;
using System.Threading;

namespace System.Web.Hosting
{
	// Token: 0x020007A7 RID: 1959
	internal abstract class AsyncResultBase : IAsyncResult
	{
		// Token: 0x06005D02 RID: 23810 RVA: 0x001429D8 File Offset: 0x00140BD8
		protected AsyncResultBase(AsyncCallback cb, object state)
		{
			this._callback = cb;
			this._asyncState = state;
			this._mre = new ManualResetEventSlim();
		}

		// Token: 0x06005D03 RID: 23811
		internal abstract void Complete(int bytesCompleted, int hresult, IntPtr pAsyncCompletionContext, bool synchronous);

		// Token: 0x06005D04 RID: 23812 RVA: 0x001429FC File Offset: 0x00140BFC
		protected void Complete(int hresult, bool synchronous)
		{
			if (Volatile.Read<Thread>(ref this._threadWhichStartedOperation) == Thread.CurrentThread)
			{
				synchronous = true;
			}
			this._hresult = hresult;
			this._completed = true;
			this._completedSynchronously = synchronous;
			this._mre.Set();
			if (this._callback != null)
			{
				this._callback(this);
			}
		}

		// Token: 0x06005D05 RID: 23813 RVA: 0x00142A58 File Offset: 0x00140C58
		internal void MarkCallToBeginMethodStarted()
		{
			Thread thread = Interlocked.CompareExchange<Thread>(ref this._threadWhichStartedOperation, Thread.CurrentThread, null);
		}

		// Token: 0x06005D06 RID: 23814 RVA: 0x00142A78 File Offset: 0x00140C78
		internal void MarkCallToBeginMethodCompleted()
		{
			Thread thread = Interlocked.Exchange<Thread>(ref this._threadWhichStartedOperation, null);
		}

		// Token: 0x06005D07 RID: 23815 RVA: 0x00142A94 File Offset: 0x00140C94
		internal void ReleaseWaitHandleWhenSignaled()
		{
			try
			{
				this._mre.Wait();
			}
			finally
			{
				this._mre.Dispose();
			}
		}

		// Token: 0x06005D08 RID: 23816 RVA: 0x00142ACC File Offset: 0x00140CCC
		internal void SetError(Exception error)
		{
			this._error = ExceptionDispatchInfo.Capture(error);
		}

		// Token: 0x17001B19 RID: 6937
		// (get) Token: 0x06005D09 RID: 23817 RVA: 0x00142ADC File Offset: 0x00140CDC
		// (set) Token: 0x06005D0A RID: 23818 RVA: 0x00142AE6 File Offset: 0x00140CE6
		internal int HResult
		{
			get
			{
				return this._hresult;
			}
			set
			{
				this._hresult = value;
			}
		}

		// Token: 0x17001B1A RID: 6938
		// (get) Token: 0x06005D0B RID: 23819 RVA: 0x00142AF1 File Offset: 0x00140CF1
		internal ExceptionDispatchInfo Error
		{
			get
			{
				return this._error;
			}
		}

		// Token: 0x17001B1B RID: 6939
		// (get) Token: 0x06005D0C RID: 23820 RVA: 0x00142AFB File Offset: 0x00140CFB
		public bool IsCompleted
		{
			get
			{
				return this._completed;
			}
		}

		// Token: 0x17001B1C RID: 6940
		// (get) Token: 0x06005D0D RID: 23821 RVA: 0x00142B05 File Offset: 0x00140D05
		public bool CompletedSynchronously
		{
			get
			{
				return this._completedSynchronously;
			}
		}

		// Token: 0x17001B1D RID: 6941
		// (get) Token: 0x06005D0E RID: 23822 RVA: 0x00142B0F File Offset: 0x00140D0F
		public object AsyncState
		{
			get
			{
				return this._asyncState;
			}
		}

		// Token: 0x17001B1E RID: 6942
		// (get) Token: 0x06005D0F RID: 23823 RVA: 0x00142B17 File Offset: 0x00140D17
		public WaitHandle AsyncWaitHandle
		{
			get
			{
				return this._mre.WaitHandle;
			}
		}

		// Token: 0x040030EC RID: 12524
		private ManualResetEventSlim _mre;

		// Token: 0x040030ED RID: 12525
		private AsyncCallback _callback;

		// Token: 0x040030EE RID: 12526
		private object _asyncState;

		// Token: 0x040030EF RID: 12527
		private volatile bool _completed;

		// Token: 0x040030F0 RID: 12528
		private volatile bool _completedSynchronously;

		// Token: 0x040030F1 RID: 12529
		private volatile int _hresult;

		// Token: 0x040030F2 RID: 12530
		private Thread _threadWhichStartedOperation;

		// Token: 0x040030F3 RID: 12531
		private volatile ExceptionDispatchInfo _error;
	}
}
