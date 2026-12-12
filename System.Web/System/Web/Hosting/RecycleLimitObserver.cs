using System;

namespace System.Web.Hosting
{
	/// <summary>An observer that implements ASP.NET's default reaction to <see cref="T:System.Web.Hosting.RecycleLimitInfo" /> events raised by the application's recycle limit monitor.</summary>
	// Token: 0x02000788 RID: 1928
	public class RecycleLimitObserver : IObserver<RecycleLimitInfo>
	{
		/// <summary>Has no effect in the <see cref="T:System.Web.Hosting.RecycleLimitObserver" /> class.</summary>
		// Token: 0x06005C5C RID: 23644 RVA: 0x00006164 File Offset: 0x00004364
		public void OnCompleted()
		{
		}

		/// <summary>Has no effect in the <see cref="T:System.Web.Hosting.RecycleLimitObserver" /> class.</summary>
		/// <param name="error" />
		// Token: 0x06005C5D RID: 23645 RVA: 0x00006164 File Offset: 0x00004364
		public void OnError(Exception error)
		{
		}

		/// <summary>Provides the observer with new data.</summary>
		/// <param name="recycleLimitInfo">The recycle limit information.</param>
		// Token: 0x06005C5E RID: 23646 RVA: 0x0013F750 File Offset: 0x0013D950
		public void OnNext(RecycleLimitInfo recycleLimitInfo)
		{
			if (recycleLimitInfo.TrimFrequency == RecycleLimitNotificationFrequency.High)
			{
				this._lastTrimPercent = Math.Min(50, this._lastTrimPercent + 10);
			}
			else if (this._lastTrimPercent > 10 && recycleLimitInfo.TrimFrequency == RecycleLimitNotificationFrequency.Low)
			{
				this._lastTrimPercent = Math.Max(10, this._lastTrimPercent - 10);
			}
			long num = HostingEnvironment.TrimCache(this._lastTrimPercent);
			recycleLimitInfo.RequestGC = num > 0L;
		}

		// Token: 0x040030AA RID: 12458
		private int _lastTrimPercent = 10;
	}
}
