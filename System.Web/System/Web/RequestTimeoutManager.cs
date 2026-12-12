using System;
using System.Collections;
using System.Threading;
using System.Web.Util;

namespace System.Web
{
	// Token: 0x020000F0 RID: 240
	internal class RequestTimeoutManager
	{
		// Token: 0x06000E73 RID: 3699 RVA: 0x0002941C File Offset: 0x0002761C
		internal RequestTimeoutManager()
		{
			this._requestCount = 0;
			this._lists = new DoubleLinkList[13];
			for (int i = 0; i < this._lists.Length; i++)
			{
				this._lists[i] = new DoubleLinkList();
			}
			this._currentList = 0;
			this._inProgressLock = 0;
			this._timer = new Timer(new TimerCallback(this.TimerCompletionCallback), null, this._timerPeriod, this._timerPeriod);
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x000294A4 File Offset: 0x000276A4
		internal void Stop()
		{
			if (this._timer != null)
			{
				((IDisposable)this._timer).Dispose();
				this._timer = null;
			}
			while (this._inProgressLock != 0)
			{
				Thread.Sleep(100);
			}
			if (this._requestCount > 0)
			{
				this.CancelTimedOutRequests(DateTime.UtcNow.AddYears(1));
			}
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x000294F9 File Offset: 0x000276F9
		private void TimerCompletionCallback(object state)
		{
			if (this._requestCount > 0)
			{
				this.CancelTimedOutRequests(DateTime.UtcNow);
			}
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x00029510 File Offset: 0x00027710
		private void CancelTimedOutRequests(DateTime now)
		{
			if (Interlocked.CompareExchange(ref this._inProgressLock, 1, 0) != 0)
			{
				return;
			}
			ArrayList arrayList = new ArrayList(this._requestCount);
			for (int i = 0; i < this._lists.Length; i++)
			{
				DoubleLinkList doubleLinkList = this._lists[i];
				lock (doubleLinkList)
				{
					DoubleLinkListEnumerator enumerator = this._lists[i].GetEnumerator();
					while (enumerator.MoveNext())
					{
						arrayList.Add(enumerator.GetDoubleLink());
					}
				}
			}
			int count = arrayList.Count;
			for (int j = 0; j < count; j++)
			{
				((RequestTimeoutManager.RequestTimeoutEntry)arrayList[j]).TimeoutIfNeeded(now);
			}
			Interlocked.Exchange(ref this._inProgressLock, 0);
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x000295E0 File Offset: 0x000277E0
		internal void Add(HttpContext context)
		{
			if (context.TimeoutLink != null)
			{
				((RequestTimeoutManager.RequestTimeoutEntry)context.TimeoutLink).IncrementCount();
				return;
			}
			RequestTimeoutManager.RequestTimeoutEntry requestTimeoutEntry = new RequestTimeoutManager.RequestTimeoutEntry(context);
			int currentList = this._currentList;
			this._currentList = currentList + 1;
			int num = currentList;
			if (num >= this._lists.Length)
			{
				num = 0;
				this._currentList = 0;
			}
			requestTimeoutEntry.AddToList(this._lists[num]);
			Interlocked.Increment(ref this._requestCount);
			context.TimeoutLink = requestTimeoutEntry;
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x00029654 File Offset: 0x00027854
		internal void Remove(HttpContext context)
		{
			RequestTimeoutManager.RequestTimeoutEntry requestTimeoutEntry = (RequestTimeoutManager.RequestTimeoutEntry)context.TimeoutLink;
			if (requestTimeoutEntry != null)
			{
				if (requestTimeoutEntry.DecrementCount() != 0)
				{
					return;
				}
				requestTimeoutEntry.RemoveFromList();
				Interlocked.Decrement(ref this._requestCount);
			}
			context.TimeoutLink = null;
		}

		// Token: 0x0400059B RID: 1435
		private int _requestCount;

		// Token: 0x0400059C RID: 1436
		private DoubleLinkList[] _lists;

		// Token: 0x0400059D RID: 1437
		private int _currentList;

		// Token: 0x0400059E RID: 1438
		private int _inProgressLock;

		// Token: 0x0400059F RID: 1439
		private readonly TimeSpan _timerPeriod = new TimeSpan(0, 0, 15);

		// Token: 0x040005A0 RID: 1440
		private Timer _timer;

		// Token: 0x020008E9 RID: 2281
		private class RequestTimeoutEntry : DoubleLink
		{
			// Token: 0x06006856 RID: 26710 RVA: 0x00173992 File Offset: 0x00171B92
			internal RequestTimeoutEntry(HttpContext context)
			{
				this._context = context;
				this._count = 1;
			}

			// Token: 0x06006857 RID: 26711 RVA: 0x001739A8 File Offset: 0x00171BA8
			internal void AddToList(DoubleLinkList list)
			{
				lock (list)
				{
					list.InsertTail(this);
					this._list = list;
				}
			}

			// Token: 0x06006858 RID: 26712 RVA: 0x001739EC File Offset: 0x00171BEC
			internal void RemoveFromList()
			{
				if (this._list != null)
				{
					DoubleLinkList list = this._list;
					lock (list)
					{
						base.Remove();
						this._list = null;
					}
				}
			}

			// Token: 0x06006859 RID: 26713 RVA: 0x00173A3C File Offset: 0x00171C3C
			internal void TimeoutIfNeeded(DateTime now)
			{
				Thread thread = this._context.MustTimeout(now);
				if (thread != null)
				{
					this.RemoveFromList();
					thread.Abort(new HttpApplication.CancelModuleException(true));
				}
			}

			// Token: 0x0600685A RID: 26714 RVA: 0x00173A6B File Offset: 0x00171C6B
			internal void IncrementCount()
			{
				Interlocked.Increment(ref this._count);
			}

			// Token: 0x0600685B RID: 26715 RVA: 0x00173A79 File Offset: 0x00171C79
			internal int DecrementCount()
			{
				return Interlocked.Decrement(ref this._count);
			}

			// Token: 0x04003652 RID: 13906
			private HttpContext _context;

			// Token: 0x04003653 RID: 13907
			private DoubleLinkList _list;

			// Token: 0x04003654 RID: 13908
			private int _count;
		}
	}
}
