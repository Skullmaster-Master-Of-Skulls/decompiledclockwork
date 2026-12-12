using System;
using System.Collections.Generic;
using Hangfire.Annotations;
using Hangfire.Client;
using Hangfire.Common;
using Hangfire.States;
using Hangfire.Storage;
using NCrontab;

namespace Hangfire
{
	/// <summary>
	/// Represents a recurring job manager that allows to create, update
	/// or delete recurring jobs.
	/// </summary>
	// Token: 0x0200002A RID: 42
	public class RecurringJobManager : IRecurringJobManager
	{
		// Token: 0x06000143 RID: 323 RVA: 0x000057CC File Offset: 0x000039CC
		public RecurringJobManager()
			: this(JobStorage.Current)
		{
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000057DC File Offset: 0x000039DC
		public RecurringJobManager([NotNull] JobStorage storage)
			: this(storage, new BackgroundJobFactory())
		{
		}

		// Token: 0x06000145 RID: 325 RVA: 0x000057EC File Offset: 0x000039EC
		public RecurringJobManager([NotNull] JobStorage storage, [NotNull] IBackgroundJobFactory factory)
		{
			if (storage == null)
			{
				throw new ArgumentNullException("storage");
			}
			if (factory == null)
			{
				throw new ArgumentNullException("factory");
			}
			this._storage = storage;
			this._factory = factory;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00005824 File Offset: 0x00003A24
		public void AddOrUpdate(string recurringJobId, Job job, string cronExpression, RecurringJobOptions options)
		{
			if (recurringJobId == null)
			{
				throw new ArgumentNullException("recurringJobId");
			}
			if (job == null)
			{
				throw new ArgumentNullException("job");
			}
			if (cronExpression == null)
			{
				throw new ArgumentNullException("cronExpression");
			}
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			RecurringJobManager.ValidateCronExpression(cronExpression);
			using (IStorageConnection connection = this._storage.GetConnection())
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				InvocationData invocationData = InvocationData.Serialize(job);
				dictionary["Job"] = JobHelper.ToJson(invocationData);
				dictionary["Cron"] = cronExpression;
				dictionary["TimeZoneId"] = options.TimeZone.Id;
				dictionary["Queue"] = options.QueueName;
				if (connection.GetAllEntriesFromHash(string.Format("recurring-job:{0}", recurringJobId)) == null)
				{
					dictionary["CreatedAt"] = JobHelper.SerializeDateTime(DateTime.UtcNow);
				}
				using (IWriteOnlyTransaction writeOnlyTransaction = connection.CreateWriteTransaction())
				{
					writeOnlyTransaction.SetRangeInHash(string.Format("recurring-job:{0}", recurringJobId), dictionary);
					writeOnlyTransaction.AddToSet("recurring-jobs", recurringJobId);
					writeOnlyTransaction.Commit();
				}
			}
		}

		// Token: 0x06000147 RID: 327 RVA: 0x0000596C File Offset: 0x00003B6C
		public void Trigger(string recurringJobId)
		{
			if (recurringJobId == null)
			{
				throw new ArgumentNullException("recurringJobId");
			}
			using (IStorageConnection connection = this._storage.GetConnection())
			{
				Dictionary<string, string> allEntriesFromHash = connection.GetAllEntriesFromHash(string.Format("recurring-job:{0}", recurringJobId));
				if (allEntriesFromHash != null)
				{
					Job job = JobHelper.FromJson<InvocationData>(allEntriesFromHash["Job"]).Deserialize();
					EnqueuedState enqueuedState = new EnqueuedState
					{
						Reason = "Triggered using recurring job manager"
					};
					if (allEntriesFromHash.ContainsKey("Queue"))
					{
						enqueuedState.Queue = allEntriesFromHash["Queue"];
					}
					CreateContext createContext = new CreateContext(this._storage, connection, job, enqueuedState);
					createContext.Parameters["RecurringJobId"] = recurringJobId;
					this._factory.Create(createContext);
				}
			}
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00005A50 File Offset: 0x00003C50
		public void RemoveIfExists(string recurringJobId)
		{
			if (recurringJobId == null)
			{
				throw new ArgumentNullException("recurringJobId");
			}
			using (IStorageConnection connection = this._storage.GetConnection())
			{
				using (IWriteOnlyTransaction writeOnlyTransaction = connection.CreateWriteTransaction())
				{
					writeOnlyTransaction.RemoveHash(string.Format("recurring-job:{0}", recurringJobId));
					writeOnlyTransaction.RemoveFromSet("recurring-jobs", recurringJobId);
					writeOnlyTransaction.Commit();
				}
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00005AE0 File Offset: 0x00003CE0
		private static void ValidateCronExpression(string cronExpression)
		{
			try
			{
				CrontabSchedule.Parse(cronExpression).GetNextOccurrence(DateTime.UtcNow);
			}
			catch (Exception ex)
			{
				throw new ArgumentException("CRON expression is invalid. Please see the inner exception for details.", "cronExpression", ex);
			}
		}

		// Token: 0x04000061 RID: 97
		private readonly JobStorage _storage;

		// Token: 0x04000062 RID: 98
		private readonly IBackgroundJobFactory _factory;
	}
}
