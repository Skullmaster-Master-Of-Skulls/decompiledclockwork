using System;

namespace Hangfire.Common
{
	/// <summary>
	/// Provides a registration point for filters.
	/// </summary>
	// Token: 0x020000F0 RID: 240
	public static class JobFilterProviders
	{
		// Token: 0x06000665 RID: 1637 RVA: 0x00016118 File Offset: 0x00014318
		static JobFilterProviders()
		{
			JobFilterProviders.Providers.Add(GlobalJobFilters.Filters);
			JobFilterProviders.Providers.Add(new JobFilterAttributeFilterProvider());
		}

		/// <summary>
		/// Provides a registration point for filters.
		/// </summary>
		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x00016144 File Offset: 0x00014344
		public static JobFilterProviderCollection Providers { get; } = new JobFilterProviderCollection();
	}
}
