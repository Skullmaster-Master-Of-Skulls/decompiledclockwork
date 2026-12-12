using System;

namespace System.Web.Hosting
{
	/// <summary>An observer that implements ASP.NET's default reaction to <see cref="T:System.Web.Hosting.LowPhysicalMemoryInfo" /> events raised by the application's memory monitor.</summary>
	// Token: 0x0200078A RID: 1930
	public class LowPhysicalMemoryObserver : IObserver<LowPhysicalMemoryInfo>
	{
		/// <summary>Notifies the observer that the provider has finished sending push-based notifications.</summary>
		// Token: 0x06005C6A RID: 23658 RVA: 0x00006164 File Offset: 0x00004364
		public void OnCompleted()
		{
		}

		/// <summary>Notifies the observer that an exception has been raised.</summary>
		/// <param name="error">The exception.</param>
		// Token: 0x06005C6B RID: 23659 RVA: 0x00006164 File Offset: 0x00004364
		public void OnError(Exception error)
		{
		}

		/// <summary>Provides the observer with new data.</summary>
		/// <param name="lowMemoryInfo" />
		// Token: 0x06005C6C RID: 23660 RVA: 0x0013FB0C File Offset: 0x0013DD0C
		public void OnNext(LowPhysicalMemoryInfo lowMemoryInfo)
		{
			int num = 0;
			int num2 = GC.CollectionCount(2);
			DateTime utcNow = DateTime.UtcNow;
			if (num2 != this._lastTrimGen2Count)
			{
				long ticks = utcNow.Subtract(this._lastTrimTime).Ticks;
				if (ticks > 0L)
				{
					num = Math.Min(50, (int)((long)this._lastTrimPercent * (long)((ulong)(-1294967296)) / ticks));
					num = Math.Max(10, num);
				}
				HostingEnvironment.TrimCache(num);
				this._lastTrimGen2Count = num2;
				this._lastTrimTime = utcNow;
				this._lastTrimPercent = num;
			}
		}

		// Token: 0x040030B1 RID: 12465
		private const int MIN_TOTAL_MEMORY_TRIM_PERCENT = 10;

		// Token: 0x040030B2 RID: 12466
		private const long TARGET_TOTAL_MEMORY_TRIM_INTERVAL_TICKS = 3000000000L;

		// Token: 0x040030B3 RID: 12467
		private int _lastTrimPercent = 10;

		// Token: 0x040030B4 RID: 12468
		private int _lastTrimGen2Count = -1;

		// Token: 0x040030B5 RID: 12469
		private DateTime _lastTrimTime = DateTime.MinValue;
	}
}
