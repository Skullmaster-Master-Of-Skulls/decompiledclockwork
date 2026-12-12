using System;
using System.Threading;

namespace System.Web.Util
{
	// Token: 0x02000216 RID: 534
	internal class ReadWriteObjectLock
	{
		// Token: 0x060019D2 RID: 6610 RVA: 0x000030B5 File Offset: 0x000012B5
		internal ReadWriteObjectLock()
		{
		}

		// Token: 0x060019D3 RID: 6611 RVA: 0x000509C4 File Offset: 0x0004EBC4
		internal virtual void AcquireRead()
		{
			lock (this)
			{
				while (this._lock == -1)
				{
					try
					{
						Monitor.Wait(this);
					}
					catch (ThreadInterruptedException)
					{
					}
				}
				this._lock++;
			}
		}

		// Token: 0x060019D4 RID: 6612 RVA: 0x00050A2C File Offset: 0x0004EC2C
		internal virtual void ReleaseRead()
		{
			lock (this)
			{
				this._lock--;
				if (this._lock == 0)
				{
					Monitor.PulseAll(this);
				}
			}
		}

		// Token: 0x060019D5 RID: 6613 RVA: 0x00050A80 File Offset: 0x0004EC80
		internal virtual void AcquireWrite()
		{
			lock (this)
			{
				while (this._lock != 0)
				{
					try
					{
						Monitor.Wait(this);
					}
					catch (ThreadInterruptedException)
					{
					}
				}
				this._lock = -1;
			}
		}

		// Token: 0x060019D6 RID: 6614 RVA: 0x00050AE0 File Offset: 0x0004ECE0
		internal virtual void ReleaseWrite()
		{
			lock (this)
			{
				this._lock = 0;
				Monitor.PulseAll(this);
			}
		}

		// Token: 0x040017EB RID: 6123
		private int _lock;
	}
}
