using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Util
{
	// Token: 0x020001D0 RID: 464
	internal sealed class CountdownTask
	{
		// Token: 0x06001771 RID: 6001 RVA: 0x00049785 File Offset: 0x00047985
		public CountdownTask(int initialCount)
		{
			this.AddCount(initialCount);
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06001772 RID: 6002 RVA: 0x0004979F File Offset: 0x0004799F
		public int CurrentCount
		{
			get
			{
				return this._pendingCount;
			}
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06001773 RID: 6003 RVA: 0x000497A7 File Offset: 0x000479A7
		public Task Task
		{
			get
			{
				return this._tcs.Task;
			}
		}

		// Token: 0x06001774 RID: 6004 RVA: 0x000497B4 File Offset: 0x000479B4
		private void AddCount(int delta)
		{
			if (Interlocked.Add(ref this._pendingCount, delta) == 0)
			{
				bool flag = this._tcs.TrySetResult(null);
			}
		}

		// Token: 0x06001775 RID: 6005 RVA: 0x000497DE File Offset: 0x000479DE
		public void MarkOperationCompleted()
		{
			this.AddCount(-1);
		}

		// Token: 0x06001776 RID: 6006 RVA: 0x000497E7 File Offset: 0x000479E7
		public void MarkOperationPending()
		{
			this.AddCount(1);
		}

		// Token: 0x04001712 RID: 5906
		private int _pendingCount;

		// Token: 0x04001713 RID: 5907
		private readonly TaskCompletionSource<object> _tcs = new TaskCompletionSource<object>();
	}
}
