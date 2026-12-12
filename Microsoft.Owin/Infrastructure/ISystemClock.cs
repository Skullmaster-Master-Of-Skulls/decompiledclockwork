using System;

namespace Microsoft.Owin.Infrastructure
{
	/// <summary>
	/// Abstracts the system clock to facilitate testing.
	/// </summary>
	// Token: 0x02000031 RID: 49
	public interface ISystemClock
	{
		/// <summary>
		/// Retrieves the current system time in UTC.
		/// </summary>
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000174 RID: 372
		DateTimeOffset UtcNow { get; }
	}
}
