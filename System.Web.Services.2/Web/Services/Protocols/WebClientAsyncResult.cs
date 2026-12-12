using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Security.Permissions;
using System.Threading;
using System.Web.Services.Diagnostics;

namespace System.Web.Services.Protocols
{
	/// <summary>Provides an implementation of <see cref="T:System.IAsyncResult" /> for use by XML Web service proxies to implement the standard asynchronous method pattern.</summary>
	// Token: 0x020000C7 RID: 199
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class WebClientAsyncResult : IAsyncResult
	{
		// Token: 0x06000705 RID: 1797 RVA: 0x00037071 File Offset: 0x00035271
		internal WebClientAsyncResult(WebClientProtocol clientProtocol, object internalAsyncState, WebRequest request, AsyncCallback userCallback, object userAsyncState)
		{
			this.ClientProtocol = clientProtocol;
			this.InternalAsyncState = internalAsyncState;
			this.userAsyncState = userAsyncState;
			this.userCallback = userCallback;
			this.Request = request;
			this.completedSynchronously = true;
		}

		/// <summary>Gets the object provided in the last parameter to the <see langword="Begin" /> method asynchronous call.</summary>
		/// <returns>The <see cref="T:System.Object" /> provided in the last parameter to the <see langword="Begin" /> method call.</returns>
		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000706 RID: 1798 RVA: 0x000370A5 File Offset: 0x000352A5
		public object AsyncState
		{
			get
			{
				return this.userAsyncState;
			}
		}

		/// <summary>Gets a <see cref="T:System.Threading.WaitHandle" /> that is used to wait for an asynchronous operation to complete.</summary>
		/// <returns>A <see cref="T:System.Threading.WaitHandle" /> that is used to wait for an asynchronous operation to complete.</returns>
		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000707 RID: 1799 RVA: 0x000370B0 File Offset: 0x000352B0
		public WaitHandle AsyncWaitHandle
		{
			get
			{
				bool flag = this.isCompleted;
				if (this.manualResetEvent == null)
				{
					lock (this)
					{
						if (this.manualResetEvent == null)
						{
							this.manualResetEvent = new ManualResetEvent(flag);
						}
					}
				}
				if (!flag && this.isCompleted)
				{
					this.manualResetEvent.Set();
				}
				return this.manualResetEvent;
			}
		}

		/// <summary>Gets a value indicating whether the Begin call completed synchronously.</summary>
		/// <returns>
		///     <see langword="true" /> if the Begin call completed synchronously; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x00037130 File Offset: 0x00035330
		public bool CompletedSynchronously
		{
			get
			{
				return this.completedSynchronously;
			}
		}

		/// <summary>Gets a value indicating whether the asynchronous XML Web service request has completed.</summary>
		/// <returns>
		///     <see langword="true" /> if the asynchronous XML Web service request has completed; otherwise, <see langword="false" />.</returns>
		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000709 RID: 1801 RVA: 0x00037138 File Offset: 0x00035338
		public bool IsCompleted
		{
			get
			{
				return this.isCompleted;
			}
		}

		/// <summary>Cancels an asynchronous XML Web service request.</summary>
		// Token: 0x0600070A RID: 1802 RVA: 0x00037140 File Offset: 0x00035340
		public void Abort()
		{
			WebRequest request = this.Request;
			if (request != null)
			{
				request.Abort();
			}
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x00037160 File Offset: 0x00035360
		internal void Complete()
		{
			try
			{
				if (this.ResponseStream != null)
				{
					this.ResponseStream.Close();
					this.ResponseStream = null;
				}
				if (this.ResponseBufferedStream != null)
				{
					this.ResponseBufferedStream.Position = 0L;
				}
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				if (this.Exception == null)
				{
					this.Exception = ex;
				}
				if (Tracing.On)
				{
					Tracing.ExceptionCatch(TraceEventType.Error, this, "Complete", ex);
				}
			}
			this.isCompleted = true;
			try
			{
				if (this.manualResetEvent != null)
				{
					this.manualResetEvent.Set();
				}
			}
			catch (Exception ex2)
			{
				if (ex2 is ThreadAbortException || ex2 is StackOverflowException || ex2 is OutOfMemoryException)
				{
					throw;
				}
				if (this.Exception == null)
				{
					this.Exception = ex2;
				}
				if (Tracing.On)
				{
					Tracing.ExceptionCatch(TraceEventType.Error, this, "Complete", ex2);
				}
			}
			if (this.userCallback != null)
			{
				this.userCallback(this);
			}
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x00037274 File Offset: 0x00035474
		internal void Complete(Exception e)
		{
			this.Exception = e;
			this.Complete();
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x00037283 File Offset: 0x00035483
		internal WebResponse WaitForResponse()
		{
			if (!this.isCompleted)
			{
				this.AsyncWaitHandle.WaitOne();
			}
			if (this.Exception != null)
			{
				throw this.Exception;
			}
			return this.Response;
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x000372AE File Offset: 0x000354AE
		internal void CombineCompletedSynchronously(bool innerCompletedSynchronously)
		{
			this.completedSynchronously = this.completedSynchronously && innerCompletedSynchronously;
		}

		// Token: 0x040004C0 RID: 1216
		private object userAsyncState;

		// Token: 0x040004C1 RID: 1217
		private bool completedSynchronously;

		// Token: 0x040004C2 RID: 1218
		private bool isCompleted;

		// Token: 0x040004C3 RID: 1219
		private volatile ManualResetEvent manualResetEvent;

		// Token: 0x040004C4 RID: 1220
		private AsyncCallback userCallback;

		// Token: 0x040004C5 RID: 1221
		internal WebClientProtocol ClientProtocol;

		// Token: 0x040004C6 RID: 1222
		internal object InternalAsyncState;

		// Token: 0x040004C7 RID: 1223
		internal Exception Exception;

		// Token: 0x040004C8 RID: 1224
		internal WebResponse Response;

		// Token: 0x040004C9 RID: 1225
		internal WebRequest Request;

		// Token: 0x040004CA RID: 1226
		internal Stream ResponseStream;

		// Token: 0x040004CB RID: 1227
		internal Stream ResponseBufferedStream;

		// Token: 0x040004CC RID: 1228
		internal byte[] Buffer;

		// Token: 0x040004CD RID: 1229
		internal bool EndSendCalled;
	}
}
