using System;

namespace Hangfire.Server
{
	/// <summary>
	/// Defines methods that are required for a server filter.
	/// </summary>
	// Token: 0x0200008E RID: 142
	public interface IServerFilter
	{
		/// <summary>
		/// Called before the performance of the job.
		/// </summary>
		/// <param name="filterContext">The filter context.</param>
		// Token: 0x06000438 RID: 1080
		void OnPerforming(PerformingContext filterContext);

		/// <summary>
		/// Called after the performance of the job.
		/// </summary>
		/// <param name="filterContext">The filter context.</param>
		// Token: 0x06000439 RID: 1081
		void OnPerformed(PerformedContext filterContext);
	}
}
