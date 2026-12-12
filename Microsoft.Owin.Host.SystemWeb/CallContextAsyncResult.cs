using System;
using System.Threading;
using Microsoft.Owin.Host.SystemWeb.Infrastructure;

namespace Microsoft.Owin.Host.SystemWeb
{
	// Token: 0x0200002A RID: 42
	internal class CallContextAsyncResult : IAsyncResult
	{
		// Token: 0x060001C6 RID: 454 RVA: 0x0000B36D File Offset: 0x0000956D
		internal CallContextAsyncResult(IDisposable cleanup, AsyncCallback callback, object extraData)
		{
			this._cleanup = cleanup;
			this._callback = callback ?? CallContextAsyncResult.NoopAsyncCallback;
			this.AsyncState = extraData;
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x0000B393 File Offset: 0x00009593
		public bool IsCompleted
		{
			get
			{
				return this._isCompleted;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x0000B39D File Offset: 0x0000959D
		public WaitHandle AsyncWaitHandle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x0000B3A0 File Offset: 0x000095A0
		// (set) Token: 0x060001CA RID: 458 RVA: 0x0000B3A8 File Offset: 0x000095A8
		public object AsyncState { get; private set; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001CB RID: 459 RVA: 0x0000B3B1 File Offset: 0x000095B1
		// (set) Token: 0x060001CC RID: 460 RVA: 0x0000B3B9 File Offset: 0x000095B9
		public bool CompletedSynchronously { get; private set; }

		// Token: 0x060001CD RID: 461 RVA: 0x0000B3C4 File Offset: 0x000095C4
		public void Complete(bool completedSynchronously, ErrorState errorState)
		{
			this._errorState = errorState;
			this.CompletedSynchronously = completedSynchronously;
			this._isCompleted = true;
			try
			{
				Interlocked.Exchange<AsyncCallback>(ref this._callback, CallContextAsyncResult.SecondAsyncCallback)(this);
			}
			catch (Exception ex)
			{
				CallContextAsyncResult.Trace.WriteError(Resources.Trace_OwinCallContextCallbackException, ex);
			}
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000B424 File Offset: 0x00009624
		public static void End(IAsyncResult result)
		{
			CallContextAsyncResult callContextAsyncResult = result as CallContextAsyncResult;
			if (callContextAsyncResult == null)
			{
				throw new ArgumentException(string.Empty, "result");
			}
			if (callContextAsyncResult._cleanup != null)
			{
				callContextAsyncResult._cleanup.Dispose();
			}
			if (callContextAsyncResult._errorState != null)
			{
				callContextAsyncResult._errorState.Rethrow();
			}
			if (!callContextAsyncResult.IsCompleted)
			{
				throw new ArgumentException(string.Empty, "result");
			}
		}

		// Token: 0x040000BE RID: 190
		private const string TraceName = "Microsoft.Owin.Host.SystemWeb.CallContextAsyncResult";

		// Token: 0x040000BF RID: 191
		private static readonly AsyncCallback NoopAsyncCallback = delegate(IAsyncResult ar)
		{
		};

		// Token: 0x040000C0 RID: 192
		private static readonly AsyncCallback SecondAsyncCallback = delegate(IAsyncResult ar)
		{
		};

		// Token: 0x040000C1 RID: 193
		private static readonly ITrace Trace = TraceFactory.Create("Microsoft.Owin.Host.SystemWeb.CallContextAsyncResult");

		// Token: 0x040000C2 RID: 194
		private readonly IDisposable _cleanup;

		// Token: 0x040000C3 RID: 195
		private AsyncCallback _callback;

		// Token: 0x040000C4 RID: 196
		private volatile bool _isCompleted;

		// Token: 0x040000C5 RID: 197
		private ErrorState _errorState;
	}
}
