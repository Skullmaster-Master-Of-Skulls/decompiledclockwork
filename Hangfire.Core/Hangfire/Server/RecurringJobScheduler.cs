using System;
using System.Collections.Generic;
using System.Linq;
using Hangfire.Annotations;
using Hangfire.Client;
using Hangfire.Common;
using Hangfire.Logging;
using Hangfire.States;
using Hangfire.Storage;
using NCrontab;

namespace Hangfire.Server
{
	/// <summary>
	/// Represents a background process responsible for <i>enqueueing recurring 
	/// jobs</i>.
	/// </summary>
	///
	/// <remarks>
	/// <para>This background process polls the <i>recurring job schedule</i>
	/// for recurring jobs ready to be enqueued. Interval between scheduler
	/// polls is hard-coded to <b>1 minute</b> as a compromise between
	/// frequency and additional stress on job storage.</para>
	///
	/// <note type="tip">
	/// Use custom background processes if you need to schedule recurring jobs
	/// with frequency less than one minute. Please see the 
	/// <see cref="T:Hangfire.Server.IBackgroundProcess" /> interface for details.
	/// </note>
	///
	/// <para>Recurring job schedule is based on Set and Hash data structures
	/// of a job storage, so you can use this background process as an example 
	/// of a custom extension.</para>
	///
	/// <para>Multiple instances of this background process can be used in
	/// separate threads/processes without additional configuration (distributed
	/// locks are used). However, this only adds support for fail-over, and does 
	/// not increase the performance.</para>
	///
	/// <note type="important">
	/// If you are using <b>custom filter providers</b>, you need to pass a 
	/// custom <see cref="T:Hangfire.Client.IBackgroundJobFactory" /> instance to make this 
	/// process respect your filters when enqueueing background jobs.
	/// </note>
	/// </remarks>
	///
	/// <threadsafety static="true" instance="true" />
	///
	/// <seealso cref="T:Hangfire.RecurringJobManager" />
	// Token: 0x0200007C RID: 124
	public class RecurringJobScheduler : IBackgroundProcess, IServerProcess
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.Server.RecurringJobScheduler" />
		/// class with default background job factory.
		/// </summary>
		// Token: 0x060003E4 RID: 996 RVA: 0x00009B10 File Offset: 0x00007D10
		public RecurringJobScheduler()
			: this(new BackgroundJobFactory())
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.Server.RecurringJobScheduler" />
		/// class with custom background job factory.
		/// </summary>
		/// <param name="factory">Factory that will be used to create background jobs.</param>
		///
		/// <exception cref="T:System.ArgumentNullException"><paramref name="factory" /> is null.</exception>
		// Token: 0x060003E5 RID: 997 RVA: 0x00009B20 File Offset: 0x00007D20
		public RecurringJobScheduler([NotNull] IBackgroundJobFactory factory)
			: this(factory, ScheduleInstant.Factory, new EveryMinuteThrottler())
		{
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00009B34 File Offset: 0x00007D34
		internal RecurringJobScheduler([NotNull] IBackgroundJobFactory factory, [NotNull] Func<CrontabSchedule, TimeZoneInfo, IScheduleInstant> instantFactory, [NotNull] IThrottler throttler)
		{
			if (factory == null)
			{
				throw new ArgumentNullException("factory");
			}
			if (instantFactory == null)
			{
				throw new ArgumentNullException("instantFactory");
			}
			if (throttler == null)
			{
				throw new ArgumentNullException("throttler");
			}
			this._factory = factory;
			this._instantFactory = instantFactory;
			this._throttler = throttler;
		}

		/// <inheritdoc />
		// Token: 0x060003E7 RID: 999 RVA: 0x00009B94 File Offset: 0x00007D94
		public void Execute(BackgroundProcessContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			this._throttler.Throttle(context.CancellationToken);
			this.UseConnectionDistributedLock(context.Storage, delegate(IStorageConnection connection)
			{
				foreach (string text in connection.GetAllItemsFromSet("recurring-jobs"))
				{
					Dictionary<string, string> allEntriesFromHash = connection.GetAllEntriesFromHash(string.Format("recurring-job:{0}", text));
					if (allEntriesFromHash != null)
					{
						try
						{
							this.TryScheduleJob(context.Storage, connection, text, allEntriesFromHash);
						}
						catch (JobLoadException ex)
						{
							RecurringJobScheduler.Logger.WarnException(string.Format("Recurring job '{0}' can not be scheduled due to job load exception.", text), ex);
						}
					}
				}
			});
			this._throttler.Delay(context.CancellationToken);
		}

		/// <inheritdoc />
		// Token: 0x060003E8 RID: 1000 RVA: 0x00009C18 File Offset: 0x00007E18
		public override string ToString()
		{
			return base.GetType().Name;
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00009C28 File Offset: 0x00007E28
		private void TryScheduleJob(JobStorage storage, IStorageConnection connection, string recurringJobId, IReadOnlyDictionary<string, string> recurringJob)
		{
			Job job = JobHelper.FromJson<InvocationData>(recurringJob["Job"]).Deserialize();
			CrontabSchedule crontabSchedule = CrontabSchedule.Parse(recurringJob["Cron"]);
			try
			{
				TimeZoneInfo timeZoneInfo = (recurringJob.ContainsKey("TimeZoneId") ? TimeZoneInfo.FindSystemTimeZoneById(recurringJob["TimeZoneId"]) : TimeZoneInfo.Utc);
				IScheduleInstant scheduleInstant = this._instantFactory(crontabSchedule, timeZoneInfo);
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				DateTime lastInstant = RecurringJobScheduler.GetLastInstant(recurringJob, scheduleInstant);
				if (scheduleInstant.GetNextInstants(lastInstant).Any<DateTime>())
				{
					EnqueuedState enqueuedState = new EnqueuedState
					{
						Reason = "Triggered by recurring job scheduler"
					};
					if (recurringJob.ContainsKey("Queue") && !string.IsNullOrEmpty(recurringJob["Queue"]))
					{
						enqueuedState.Queue = recurringJob["Queue"];
					}
					CreateContext createContext = new CreateContext(storage, connection, job, enqueuedState);
					createContext.Parameters["RecurringJobId"] = recurringJobId;
					BackgroundJob backgroundJob = this._factory.Create(createContext);
					string text = ((backgroundJob != null) ? backgroundJob.Id : null);
					if (string.IsNullOrEmpty(text))
					{
						RecurringJobScheduler.Logger.Debug(string.Format("Recurring job '{0}' execution at '{1}' has been canceled.", recurringJobId, scheduleInstant.NowInstant));
					}
					dictionary.Add("LastExecution", JobHelper.SerializeDateTime(scheduleInstant.NowInstant));
					dictionary.Add("LastJobId", text ?? string.Empty);
				}
				if (!recurringJob.ContainsKey("CreatedAt"))
				{
					dictionary.Add("CreatedAt", JobHelper.SerializeDateTime(scheduleInstant.NowInstant));
				}
				dictionary.Add("NextExecution", (scheduleInstant.NextInstant != null) ? JobHelper.SerializeDateTime(scheduleInstant.NextInstant.Value) : null);
				connection.SetRangeInHash(string.Format("recurring-job:{0}", recurringJobId), dictionary);
			}
			catch (TimeZoneNotFoundException ex)
			{
				RecurringJobScheduler.Logger.ErrorException(string.Format("Recurring job '{0}' was not triggered: {1}.", recurringJobId, ex.Message), ex);
			}
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00009E60 File Offset: 0x00008060
		private void UseConnectionDistributedLock(JobStorage storage, Action<IStorageConnection> action)
		{
			string resource = "recurring-jobs:lock";
			try
			{
				using (IStorageConnection connection = storage.GetConnection())
				{
					using (connection.AcquireDistributedLock(resource, RecurringJobScheduler.LockTimeout))
					{
						action(connection);
					}
				}
			}
			catch (DistributedLockTimeoutException ex) when (ex.Resource == resource)
			{
				RecurringJobScheduler.Logger.Log(LogLevel.Debug, () => string.Format("An exception was thrown during acquiring distributed lock the {0} resource within {1} seconds. The recurring jobs have not been handled this time.", resource, RecurringJobScheduler.LockTimeout.TotalSeconds), ex);
			}
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00009F38 File Offset: 0x00008138
		private static DateTime GetLastInstant(IReadOnlyDictionary<string, string> recurringJob, IScheduleInstant instant)
		{
			DateTime dateTime;
			if (recurringJob.ContainsKey("LastExecution"))
			{
				dateTime = JobHelper.DeserializeDateTime(recurringJob["LastExecution"]);
			}
			else if (recurringJob.ContainsKey("CreatedAt"))
			{
				dateTime = JobHelper.DeserializeDateTime(recurringJob["CreatedAt"]);
			}
			else if (recurringJob.ContainsKey("NextExecution"))
			{
				dateTime = JobHelper.DeserializeDateTime(recurringJob["NextExecution"]).AddSeconds(-1.0);
			}
			else
			{
				dateTime = instant.NowInstant.AddSeconds(-1.0);
			}
			return dateTime;
		}

		// Token: 0x04000125 RID: 293
		private static readonly TimeSpan LockTimeout = TimeSpan.FromMinutes(1.0);

		// Token: 0x04000126 RID: 294
		private static readonly ILog Logger = LogProvider.For<RecurringJobScheduler>();

		// Token: 0x04000127 RID: 295
		private readonly IBackgroundJobFactory _factory;

		// Token: 0x04000128 RID: 296
		private readonly Func<CrontabSchedule, TimeZoneInfo, IScheduleInstant> _instantFactory;

		// Token: 0x04000129 RID: 297
		private readonly IThrottler _throttler;
	}
}
