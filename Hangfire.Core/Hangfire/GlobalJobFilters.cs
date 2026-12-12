using System;
using Hangfire.Common;

namespace Hangfire
{
	/// <summary>
	/// Represents the global filter collection.
	/// </summary>
	// Token: 0x02000032 RID: 50
	public static class GlobalJobFilters
	{
		// Token: 0x06000190 RID: 400 RVA: 0x00006310 File Offset: 0x00004510
		static GlobalJobFilters()
		{
			GlobalJobFilters.Filters.Add(new CaptureCultureAttribute());
			GlobalJobFilters.Filters.Add(new AutomaticRetryAttribute());
			GlobalJobFilters.Filters.Add(new StatisticsHistoryAttribute());
			GlobalJobFilters.Filters.Add(new ContinuationsSupportAttribute());
		}

		/// <summary>
		/// Gets the global filter collection.
		/// </summary>
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00006368 File Offset: 0x00004568
		public static JobFilterCollection Filters { get; } = new JobFilterCollection();
	}
}
