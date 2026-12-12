using System;
using Hangfire.Annotations;
using Hangfire.Batches;
using Hangfire.Batches.States;
using Hangfire.Common;

namespace Hangfire
{
	// Token: 0x02000009 RID: 9
	internal static class GlobalBatchFilters
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002EDE File Offset: 0x000010DE
		// (set) Token: 0x06000030 RID: 48 RVA: 0x00002EEA File Offset: 0x000010EA
		[NotNull]
		public static IJobFilterProvider JobFilters
		{
			get
			{
				GlobalBatchFilters.EnsureInitialized();
				return GlobalBatchFilters._jobFilters;
			}
			private set
			{
				GlobalBatchFilters._jobFilters = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002EF2 File Offset: 0x000010F2
		// (set) Token: 0x06000032 RID: 50 RVA: 0x00002EFE File Offset: 0x000010FE
		[NotNull]
		public static BatchFilterCollection BatchFilters
		{
			get
			{
				GlobalBatchFilters.EnsureInitialized();
				return GlobalBatchFilters._batchFilters;
			}
			private set
			{
				GlobalBatchFilters._batchFilters = value;
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002F08 File Offset: 0x00001108
		public static void Initialize([NotNull] IJobFilterProvider filterProvider)
		{
			if (filterProvider == null)
			{
				throw new ArgumentNullException("filterProvider");
			}
			GlobalBatchFilters.JobFilters = filterProvider;
			GlobalBatchFilters.BatchFilters = new BatchFilterCollection();
			GlobalBatchFilters._initialized = true;
			GlobalBatchFilters.BatchFilters.Add(new BatchContinuationsSupportAttribute());
			GlobalBatchFilters.BatchFilters.Add(new BatchContinuationsForJobSupportAttribute());
			GlobalBatchFilters.BatchFilters.Add(new BatchStartedState.Filter());
			GlobalBatchFilters.BatchFilters.Add(new BatchCompletedState.Filter());
			GlobalBatchFilters.BatchFilters.Add(new BatchSucceededState.Filter());
			GlobalBatchFilters.BatchFilters.Add(new BatchAwaitingState.Filter());
			GlobalBatchFilters.BatchFilters.Add(new BatchAwaitingJobState.Filter());
			GlobalBatchFilters.BatchFilters.Add(new BatchDeletedState.Filter());
			GlobalBatchFilters.BatchFilters.Add(new BatchJobSupportAttribute.BatchFilter());
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002FC0 File Offset: 0x000011C0
		private static void EnsureInitialized()
		{
			if (!GlobalBatchFilters._initialized)
			{
				throw new InvalidOperationException("Batches are not initialized. Please use the `GlobalConfiguration.Configuration.UseBatches` method first.");
			}
		}

		// Token: 0x04000013 RID: 19
		private static BatchFilterCollection _batchFilters;

		// Token: 0x04000014 RID: 20
		private static IJobFilterProvider _jobFilters;

		// Token: 0x04000015 RID: 21
		private static bool _initialized;
	}
}
