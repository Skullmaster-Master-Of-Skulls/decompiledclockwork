using System;
using System.Threading;

namespace System.Net
{
	// Token: 0x02000222 RID: 546
	internal class AsyncProtocolRequest
	{
		// Token: 0x06001404 RID: 5124 RVA: 0x0006A59E File Offset: 0x0006879E
		public AsyncProtocolRequest(LazyAsyncResult userAsyncResult)
		{
			this.UserAsyncResult = userAsyncResult;
		}

		// Token: 0x06001405 RID: 5125 RVA: 0x0006A5AD File Offset: 0x000687AD
		public void SetNextRequest(byte[] buffer, int offset, int count, AsyncProtocolCallback callback)
		{
			if (this._CompletionStatus != 0)
			{
				throw new InternalException();
			}
			this.Buffer = buffer;
			this.Offset = offset;
			this.Count = count;
			this._Callback = callback;
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06001406 RID: 5126 RVA: 0x0006A5DA File Offset: 0x000687DA
		internal object AsyncObject
		{
			get
			{
				return this.UserAsyncResult.AsyncObject;
			}
		}

		// Token: 0x06001407 RID: 5127 RVA: 0x0006A5E8 File Offset: 0x000687E8
		internal void CompleteRequest(int result)
		{
			this.Result = result;
			int num = Interlocked.Exchange(ref this._CompletionStatus, 1);
			if (num == 1)
			{
				throw new InternalException();
			}
			if (num == 2)
			{
				this._CompletionStatus = 0;
				this._Callback(this);
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06001408 RID: 5128 RVA: 0x0006A62C File Offset: 0x0006882C
		public bool MustCompleteSynchronously
		{
			get
			{
				int num = Interlocked.Exchange(ref this._CompletionStatus, 2);
				if (num == 2)
				{
					throw new InternalException();
				}
				if (num == 1)
				{
					this._CompletionStatus = 0;
					return true;
				}
				return false;
			}
		}

		// Token: 0x06001409 RID: 5129 RVA: 0x0006A65E File Offset: 0x0006885E
		internal void CompleteWithError(Exception e)
		{
			this.UserAsyncResult.InvokeCallback(e);
		}

		// Token: 0x0600140A RID: 5130 RVA: 0x0006A66C File Offset: 0x0006886C
		internal void CompleteUser()
		{
			this.UserAsyncResult.InvokeCallback();
		}

		// Token: 0x0600140B RID: 5131 RVA: 0x0006A679 File Offset: 0x00068879
		internal void CompleteUser(object userResult)
		{
			this.UserAsyncResult.InvokeCallback(userResult);
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x0600140C RID: 5132 RVA: 0x0006A687 File Offset: 0x00068887
		internal bool IsUserCompleted
		{
			get
			{
				return this.UserAsyncResult.InternalPeekCompleted;
			}
		}

		// Token: 0x040015F8 RID: 5624
		private AsyncProtocolCallback _Callback;

		// Token: 0x040015F9 RID: 5625
		private int _CompletionStatus;

		// Token: 0x040015FA RID: 5626
		private const int StatusNotStarted = 0;

		// Token: 0x040015FB RID: 5627
		private const int StatusCompleted = 1;

		// Token: 0x040015FC RID: 5628
		private const int StatusCheckedOnSyncCompletion = 2;

		// Token: 0x040015FD RID: 5629
		public LazyAsyncResult UserAsyncResult;

		// Token: 0x040015FE RID: 5630
		public int Result;

		// Token: 0x040015FF RID: 5631
		public object AsyncState;

		// Token: 0x04001600 RID: 5632
		public byte[] Buffer;

		// Token: 0x04001601 RID: 5633
		public int Offset;

		// Token: 0x04001602 RID: 5634
		public int Count;
	}
}
