using System;

namespace Microsoft.Owin.Infrastructure
{
	/// <summary>
	/// Provides access to the normal system clock.
	/// </summary>
	// Token: 0x02000032 RID: 50
	public class SystemClock : ISystemClock
	{
		/// <summary>
		/// Retrieves the current system time in UTC.
		/// </summary>
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000175 RID: 373 RVA: 0x00005C74 File Offset: 0x00003E74
		public DateTimeOffset UtcNow
		{
			get
			{
				DateTimeOffset utcNow = DateTimeOffset.UtcNow;
				return utcNow.AddMilliseconds((double)(-(double)utcNow.Millisecond));
			}
		}
	}
}
