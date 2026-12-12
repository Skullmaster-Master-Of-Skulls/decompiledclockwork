using System;

namespace NLog.Time
{
	/// <summary>
	/// Fast local time source that is updated once per tick (15.6 milliseconds).
	/// </summary>
	// Token: 0x0200018D RID: 397
	[TimeSource("FastLocal")]
	public class FastLocalTimeSource : CachedTimeSource
	{
		/// <summary>
		/// Gets uncached local time directly from DateTime.Now.
		/// </summary>
		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000E9A RID: 3738 RVA: 0x00023A2F File Offset: 0x00021C2F
		protected override DateTime FreshTime
		{
			get
			{
				return DateTime.Now;
			}
		}

		/// <summary>
		///  Converts the specified system time to the same form as the time value originated from this time source.
		/// </summary>
		/// <param name="systemTime">The system originated time value to convert.</param>
		/// <returns>
		///  The value of <paramref name="systemTime" /> converted to local time.
		/// </returns>
		// Token: 0x06000E9B RID: 3739 RVA: 0x00023A36 File Offset: 0x00021C36
		public override DateTime FromSystemTime(DateTime systemTime)
		{
			return systemTime.ToLocalTime();
		}
	}
}
