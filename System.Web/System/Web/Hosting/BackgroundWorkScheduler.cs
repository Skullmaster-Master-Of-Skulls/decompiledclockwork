using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x02000783 RID: 1923
	internal sealed class BackgroundWorkScheduler : IRegisteredObject
	{
		// Token: 0x06005C3C RID: 23612 RVA: 0x0013F1AE File Offset: 0x0013D3AE
		internal BackgroundWorkScheduler(Action<BackgroundWorkScheduler> unregisterCallback, Action<AppDomain, Exception> logCallback, Action workItemCompleteCallback = null)
		{
			this._unregisterCallback = unregisterCallback;
			this._logCallback = logCallback;
			this._workItemCompleteCallback = workItemCompleteCallback;
		}

		// Token: 0x06005C3D RID: 23613 RVA: 0x0013F1D7 File Offset: 0x0013D3D7
		private void FinalShutdown()
		{
			this._unregisterCallback(this);
		}

		// Token: 0x06005C3E RID: 23614 RVA: 0x0013F1E8 File Offset: 0x0013D3E8
		private async void RunWorkItemImpl(Func<CancellationToken, Task> workItem)
		{
			Task returnedTask = null;
			try
			{
				returnedTask = workItem(this._cancellationTokenHelper.Token);
				await returnedTask.ConfigureAwait(false);
			}
			catch (Exception ex)
			{
				if (returnedTask == null || !returnedTask.IsCanceled)
				{
					OperationCanceledException ex2 = ex as OperationCanceledException;
					if (ex2 == null || !(ex2.CancellationToken == this._cancellationTokenHelper.Token))
					{
						this._logCallback(AppDomain.CurrentDomain, ex);
					}
				}
			}
			finally
			{
				this.WorkItemComplete();
			}
		}

		// Token: 0x06005C3F RID: 23615 RVA: 0x0013F227 File Offset: 0x0013D427
		public void ScheduleWorkItem(Func<CancellationToken, Task> workItem)
		{
			if (this._cancellationTokenHelper.IsCancellationRequested)
			{
				return;
			}
			ThreadPool.UnsafeQueueUserWorkItem(delegate(object state)
			{
				lock (this)
				{
					if (this._cancellationTokenHelper.IsCancellationRequested)
					{
						return;
					}
					this._numExecutingWorkItems++;
				}
				this.RunWorkItemImpl((Func<CancellationToken, Task>)state);
			}, workItem);
		}

		// Token: 0x06005C40 RID: 23616 RVA: 0x0013F24C File Offset: 0x0013D44C
		public void Stop(bool immediate)
		{
			int numExecutingWorkItems;
			lock (this)
			{
				this._cancellationTokenHelper.Cancel();
				numExecutingWorkItems = this._numExecutingWorkItems;
			}
			if (numExecutingWorkItems == 0)
			{
				this.FinalShutdown();
			}
		}

		// Token: 0x06005C41 RID: 23617 RVA: 0x0013F29C File Offset: 0x0013D49C
		private void WorkItemComplete()
		{
			int num2;
			bool isCancellationRequested;
			lock (this)
			{
				int num = this._numExecutingWorkItems - 1;
				this._numExecutingWorkItems = num;
				num2 = num;
				isCancellationRequested = this._cancellationTokenHelper.IsCancellationRequested;
			}
			if (this._workItemCompleteCallback != null)
			{
				this._workItemCompleteCallback();
			}
			if (num2 == 0 && isCancellationRequested)
			{
				this.FinalShutdown();
			}
		}

		// Token: 0x04003088 RID: 12424
		private readonly CancellationTokenHelper _cancellationTokenHelper = new CancellationTokenHelper(false);

		// Token: 0x04003089 RID: 12425
		private int _numExecutingWorkItems;

		// Token: 0x0400308A RID: 12426
		private readonly Action<BackgroundWorkScheduler> _unregisterCallback;

		// Token: 0x0400308B RID: 12427
		private readonly Action<AppDomain, Exception> _logCallback;

		// Token: 0x0400308C RID: 12428
		private readonly Action _workItemCompleteCallback;
	}
}
