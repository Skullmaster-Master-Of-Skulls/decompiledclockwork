using System;
using System.Collections.Generic;
using Hangfire.Storage.Monitoring;

namespace Hangfire.Storage
{
	// Token: 0x0200003F RID: 63
	public interface IMonitoringApi
	{
		// Token: 0x060001E2 RID: 482
		IList<QueueWithTopEnqueuedJobsDto> Queues();

		// Token: 0x060001E3 RID: 483
		IList<ServerDto> Servers();

		// Token: 0x060001E4 RID: 484
		JobDetailsDto JobDetails(string jobId);

		// Token: 0x060001E5 RID: 485
		StatisticsDto GetStatistics();

		// Token: 0x060001E6 RID: 486
		JobList<EnqueuedJobDto> EnqueuedJobs(string queue, int from, int perPage);

		// Token: 0x060001E7 RID: 487
		JobList<FetchedJobDto> FetchedJobs(string queue, int from, int perPage);

		// Token: 0x060001E8 RID: 488
		JobList<ProcessingJobDto> ProcessingJobs(int from, int count);

		// Token: 0x060001E9 RID: 489
		JobList<ScheduledJobDto> ScheduledJobs(int from, int count);

		// Token: 0x060001EA RID: 490
		JobList<SucceededJobDto> SucceededJobs(int from, int count);

		// Token: 0x060001EB RID: 491
		JobList<FailedJobDto> FailedJobs(int from, int count);

		// Token: 0x060001EC RID: 492
		JobList<DeletedJobDto> DeletedJobs(int from, int count);

		// Token: 0x060001ED RID: 493
		long ScheduledCount();

		// Token: 0x060001EE RID: 494
		long EnqueuedCount(string queue);

		// Token: 0x060001EF RID: 495
		long FetchedCount(string queue);

		// Token: 0x060001F0 RID: 496
		long FailedCount();

		// Token: 0x060001F1 RID: 497
		long ProcessingCount();

		// Token: 0x060001F2 RID: 498
		long SucceededListCount();

		// Token: 0x060001F3 RID: 499
		long DeletedListCount();

		// Token: 0x060001F4 RID: 500
		IDictionary<DateTime, long> SucceededByDatesCount();

		// Token: 0x060001F5 RID: 501
		IDictionary<DateTime, long> FailedByDatesCount();

		// Token: 0x060001F6 RID: 502
		IDictionary<DateTime, long> HourlySucceededJobs();

		// Token: 0x060001F7 RID: 503
		IDictionary<DateTime, long> HourlyFailedJobs();
	}
}
