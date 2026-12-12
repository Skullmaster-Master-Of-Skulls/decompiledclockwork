using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.UI
{
	// Token: 0x0200023A RID: 570
	internal sealed class PageAsyncTaskManager
	{
		// Token: 0x06001AB8 RID: 6840 RVA: 0x00053C1B File Offset: 0x00051E1B
		public void EnqueueTask(IPageAsyncTask task)
		{
			if (this._executeTasksAsyncHasCompleted)
			{
				throw new InvalidOperationException(SR.GetString("PageAsyncManager_CannotEnqueue"));
			}
			this._registeredTasks.Enqueue(task);
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x00053C44 File Offset: 0x00051E44
		public async Task ExecuteTasksAsync(object sender, EventArgs e, CancellationToken cancellationToken, AspNetSynchronizationContextBase syncContext, IRequestCompletedNotifier requestCompletedNotifier)
		{
			try
			{
				while (this._registeredTasks.Count > 0)
				{
					cancellationToken.ThrowIfCancellationRequested();
					if (requestCompletedNotifier.IsRequestCompleted)
					{
						break;
					}
					IPageAsyncTask pageAsyncTask = this._registeredTasks.Dequeue();
					using (syncContext.AllowVoidAsyncOperationsBlock())
					{
						await pageAsyncTask.ExecuteAsync(sender, e, cancellationToken);
					}
					IDisposable disposable = null;
				}
			}
			finally
			{
				this._executeTasksAsyncHasCompleted = true;
			}
		}

		// Token: 0x04001853 RID: 6227
		private bool _executeTasksAsyncHasCompleted;

		// Token: 0x04001854 RID: 6228
		private readonly Queue<IPageAsyncTask> _registeredTasks = new Queue<IPageAsyncTask>();
	}
}
