using System;
using System.Threading;
using Microsoft.Owin.Host.SystemWeb.Infrastructure;

namespace Microsoft.Owin.Host.SystemWeb.IntegratedPipeline
{
	// Token: 0x02000021 RID: 33
	internal class StageAsyncResult : IAsyncResult
	{
		// Token: 0x060000DB RID: 219 RVA: 0x00005787 File Offset: 0x00003987
		public StageAsyncResult(AsyncCallback callback, object extradata, Action completing)
		{
			this._managedThreadId = Thread.CurrentThread.ManagedThreadId;
			this._callback = callback;
			this.AsyncState = extradata;
			this._completing = completing;
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000DC RID: 220 RVA: 0x000057B6 File Offset: 0x000039B6
		public WaitHandle AsyncWaitHandle
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000DD RID: 221 RVA: 0x000057BD File Offset: 0x000039BD
		// (set) Token: 0x060000DE RID: 222 RVA: 0x000057C5 File Offset: 0x000039C5
		public bool IsCompleted { get; private set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000DF RID: 223 RVA: 0x000057CE File Offset: 0x000039CE
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x000057D6 File Offset: 0x000039D6
		public object AsyncState { get; private set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x000057DF File Offset: 0x000039DF
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x000057E7 File Offset: 0x000039E7
		public bool CompletedSynchronously { get; private set; }

		// Token: 0x060000E3 RID: 227 RVA: 0x000057F0 File Offset: 0x000039F0
		public void InitialThreadReturning()
		{
			this._managedThreadId = int.MinValue;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x000057FF File Offset: 0x000039FF
		public void Fail(ErrorState error)
		{
			this._error = error;
			this.TryComplete();
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00005810 File Offset: 0x00003A10
		public void TryComplete()
		{
			if (Interlocked.Increment(ref this._completions) != 1)
			{
				return;
			}
			if (this._managedThreadId == Thread.CurrentThread.ManagedThreadId)
			{
				this.CompletedSynchronously = true;
			}
			this.IsCompleted = true;
			this._completing();
			if (this._callback != null)
			{
				this._callback(this);
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00005870 File Offset: 0x00003A70
		public static void End(IAsyncResult ar)
		{
			StageAsyncResult stageAsyncResult = (StageAsyncResult)ar;
			if (!stageAsyncResult.IsCompleted)
			{
				throw new NotImplementedException();
			}
			if (stageAsyncResult._error != null)
			{
				stageAsyncResult._error.Rethrow();
			}
		}

		// Token: 0x04000066 RID: 102
		private readonly AsyncCallback _callback;

		// Token: 0x04000067 RID: 103
		private readonly Action _completing;

		// Token: 0x04000068 RID: 104
		private volatile int _managedThreadId;

		// Token: 0x04000069 RID: 105
		private int _completions;

		// Token: 0x0400006A RID: 106
		private ErrorState _error;
	}
}
