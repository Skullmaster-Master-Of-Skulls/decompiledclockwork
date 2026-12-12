using System;
using System.Collections.Generic;
using Hangfire.Annotations;
using Hangfire.Common;

namespace Hangfire.Storage
{
	// Token: 0x02000048 RID: 72
	public static class StorageConnectionExtensions
	{
		// Token: 0x06000280 RID: 640 RVA: 0x00007364 File Offset: 0x00005564
		public static IDisposable AcquireDistributedJobLock([NotNull] this IStorageConnection connection, [NotNull] string jobId, TimeSpan timeout)
		{
			if (connection == null)
			{
				throw new ArgumentNullException("connection");
			}
			if (jobId == null)
			{
				throw new ArgumentNullException("jobId");
			}
			return connection.AcquireDistributedLock(string.Format("job:{0}:state-lock", jobId), timeout);
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000739C File Offset: 0x0000559C
		public static long GetRecurringJobCount([NotNull] this JobStorageConnection connection)
		{
			if (connection == null)
			{
				throw new ArgumentNullException("connection");
			}
			return connection.GetSetCount("recurring-jobs");
		}

		// Token: 0x06000282 RID: 642 RVA: 0x000073BC File Offset: 0x000055BC
		public static List<RecurringJobDto> GetRecurringJobs([NotNull] this JobStorageConnection connection, int startingFrom, int endingAt)
		{
			if (connection == null)
			{
				throw new ArgumentNullException("connection");
			}
			List<string> rangeFromSet = connection.GetRangeFromSet("recurring-jobs", startingFrom, endingAt);
			return StorageConnectionExtensions.GetRecurringJobDtos(connection, rangeFromSet);
		}

		// Token: 0x06000283 RID: 643 RVA: 0x000073F4 File Offset: 0x000055F4
		public static List<RecurringJobDto> GetRecurringJobs([NotNull] this IStorageConnection connection)
		{
			if (connection == null)
			{
				throw new ArgumentNullException("connection");
			}
			HashSet<string> allItemsFromSet = connection.GetAllItemsFromSet("recurring-jobs");
			return StorageConnectionExtensions.GetRecurringJobDtos(connection, allItemsFromSet);
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000742C File Offset: 0x0000562C
		private static List<RecurringJobDto> GetRecurringJobDtos(IStorageConnection connection, IEnumerable<string> ids)
		{
			List<RecurringJobDto> list = new List<RecurringJobDto>();
			foreach (string text in ids)
			{
				Dictionary<string, string> allEntriesFromHash = connection.GetAllEntriesFromHash(string.Format("recurring-job:{0}", text));
				if (allEntriesFromHash == null)
				{
					list.Add(new RecurringJobDto
					{
						Id = text,
						Removed = true
					});
				}
				else
				{
					RecurringJobDto recurringJobDto = new RecurringJobDto
					{
						Id = text,
						Cron = allEntriesFromHash["Cron"]
					};
					try
					{
						InvocationData invocationData = JobHelper.FromJson<InvocationData>(allEntriesFromHash["Job"]);
						recurringJobDto.Job = invocationData.Deserialize();
					}
					catch (JobLoadException ex)
					{
						recurringJobDto.LoadException = ex;
					}
					if (allEntriesFromHash.ContainsKey("NextExecution"))
					{
						recurringJobDto.NextExecution = new DateTime?(JobHelper.DeserializeDateTime(allEntriesFromHash["NextExecution"]));
					}
					if (allEntriesFromHash.ContainsKey("LastJobId") && !string.IsNullOrWhiteSpace(allEntriesFromHash["LastJobId"]))
					{
						recurringJobDto.LastJobId = allEntriesFromHash["LastJobId"];
						StateData stateData = connection.GetStateData(recurringJobDto.LastJobId);
						if (stateData != null)
						{
							recurringJobDto.LastJobState = stateData.Name;
						}
					}
					if (allEntriesFromHash.ContainsKey("Queue"))
					{
						recurringJobDto.Queue = allEntriesFromHash["Queue"];
					}
					if (allEntriesFromHash.ContainsKey("LastExecution"))
					{
						recurringJobDto.LastExecution = new DateTime?(JobHelper.DeserializeDateTime(allEntriesFromHash["LastExecution"]));
					}
					if (allEntriesFromHash.ContainsKey("TimeZoneId"))
					{
						recurringJobDto.TimeZoneId = allEntriesFromHash["TimeZoneId"];
					}
					if (allEntriesFromHash.ContainsKey("CreatedAt"))
					{
						recurringJobDto.CreatedAt = new DateTime?(JobHelper.DeserializeDateTime(allEntriesFromHash["CreatedAt"]));
					}
					list.Add(recurringJobDto);
				}
			}
			return list;
		}
	}
}
