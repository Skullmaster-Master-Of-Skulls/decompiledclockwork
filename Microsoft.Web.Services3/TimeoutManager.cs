using System;
using System.Collections;
using System.Threading;
using System.Timers;
using Microsoft.Web.Services3.Collections;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000054 RID: 84
	internal abstract class TimeoutManager
	{
		// Token: 0x0600030A RID: 778 RVA: 0x0000BEC7 File Offset: 0x0000AEC7
		protected TimeoutManager()
			: this(new TimeSpan(0, 0, 15))
		{
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0000BED8 File Offset: 0x0000AED8
		protected TimeoutManager(TimeSpan timerPeriod)
		{
			this._lists = new DoubleLinkList[13];
			for (int i = 0; i < this._lists.Length; i++)
			{
				this._lists[i] = new DoubleLinkList();
			}
			this._timer = new global::System.Timers.Timer(timerPeriod.TotalMilliseconds);
			this._timer.AutoReset = false;
			this._timer.Enabled = false;
			this._timer.Elapsed += this.TimerElapsed;
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000BF64 File Offset: 0x0000AF64
		protected void AddEntry(TimeoutEntry entry)
		{
			if (entry == null)
			{
				throw new ArgumentNullException("entry");
			}
			this.BareAddEntry(entry);
			this.EnableTimer();
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0000BF84 File Offset: 0x0000AF84
		private void BareAddEntry(TimeoutEntry entry)
		{
			int num = this._currentList++;
			if (num >= this._lists.Length)
			{
				num = 0;
				this._currentList = 0;
			}
			DoubleLinkList doubleLinkList = this._lists[num];
			lock (doubleLinkList)
			{
				doubleLinkList.InsertTail(entry);
				entry.List = doubleLinkList;
				Interlocked.Increment(ref this._count);
			}
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0000BFFC File Offset: 0x0000AFFC
		private void BareRemoveEntry(TimeoutEntry entry)
		{
			if (entry != null && entry.List != null)
			{
				lock (entry.List)
				{
					entry.Remove();
					entry.List = null;
					Interlocked.Decrement(ref this._count);
				}
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0000C054 File Offset: 0x0000B054
		private void EnableTimer()
		{
			lock (this._lock)
			{
				if (Interlocked.CompareExchange(ref this._count, 0, 0) == 0)
				{
					this._timer.Enabled = false;
				}
				else if (!this._timer.Enabled)
				{
					this._timer.Enabled = true;
				}
			}
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0000C0C0 File Offset: 0x0000B0C0
		protected void RemoveEntry(TimeoutEntry entry)
		{
			if (entry == null)
			{
				throw new ArgumentNullException("entry");
			}
			this.BareRemoveEntry(entry);
			this.EnableTimer();
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0000C0E0 File Offset: 0x0000B0E0
		private void TimerElapsed(object sender, ElapsedEventArgs e)
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < this._lists.Length; i++)
			{
				lock (this._lists[i])
				{
					DoubleLinkListEnumerator enumerator = this._lists[i].GetEnumerator();
					while (enumerator.MoveNext())
					{
						arrayList.Add(enumerator.GetDoubleLink());
					}
				}
			}
			int count = arrayList.Count;
			DateTime now = DateTime.Now;
			for (int j = 0; j < count; j++)
			{
				if (((TimeoutEntry)arrayList[j]).Timeout(now))
				{
					this.BareRemoveEntry((TimeoutEntry)arrayList[j]);
				}
			}
			this.EnableTimer();
		}

		// Token: 0x040003D6 RID: 982
		private DoubleLinkList[] _lists;

		// Token: 0x040003D7 RID: 983
		private int _currentList;

		// Token: 0x040003D8 RID: 984
		private int _count;

		// Token: 0x040003D9 RID: 985
		private global::System.Timers.Timer _timer;

		// Token: 0x040003DA RID: 986
		private readonly object _lock = new object();
	}
}
