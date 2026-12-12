using System;

namespace NLog.Time
{
	/// <summary>
	/// Current local time retrieved directly from DateTime.Now.
	/// </summary>
	// Token: 0x0200018A RID: 394
	[TimeSource("AccurateLocal")]
	public class AccurateLocalTimeSource : TimeSource
	{
		/// <summary>
		/// Gets current local time directly from DateTime.Now.
		/// </summary>
		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000E91 RID: 3729 RVA: 0x000239AB File Offset: 0x00021BAB
		public override DateTime Time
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
		// Token: 0x06000E92 RID: 3730 RVA: 0x000239B2 File Offset: 0x00021BB2
		public override DateTime FromSystemTime(DateTime systemTime)
		{
			return systemTime.ToLocalTime();
		}
	}
}
