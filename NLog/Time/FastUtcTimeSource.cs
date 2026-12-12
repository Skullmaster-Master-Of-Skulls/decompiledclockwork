using System;

namespace NLog.Time
{
	/// <summary>
	/// Fast UTC time source that is updated once per tick (15.6 milliseconds).
	/// </summary>
	// Token: 0x0200018E RID: 398
	[TimeSource("FastUTC")]
	public class FastUtcTimeSource : CachedTimeSource
	{
		/// <summary>
		/// Gets uncached UTC time directly from DateTime.UtcNow.
		/// </summary>
		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000E9D RID: 3741 RVA: 0x00023A47 File Offset: 0x00021C47
		protected override DateTime FreshTime
		{
			get
			{
				return DateTime.UtcNow;
			}
		}

		/// <summary>
		///  Converts the specified system time to the same form as the time value originated from this time source.
		/// </summary>
		/// <param name="systemTime">The system originated time value to convert.</param>
		/// <returns>
		///  The value of <paramref name="systemTime" /> converted to UTC time.
		/// </returns>
		// Token: 0x06000E9E RID: 3742 RVA: 0x00023A4E File Offset: 0x00021C4E
		public override DateTime FromSystemTime(DateTime systemTime)
		{
			return systemTime.ToUniversalTime();
		}
	}
}
