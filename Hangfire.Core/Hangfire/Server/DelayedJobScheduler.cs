using System;
using Hangfire.Annotations;
using Hangfire.Common;
using Hangfire.Logging;
using Hangfire.States;
using Hangfire.Storage;

namespace Hangfire.Server
{
	/// <summary>
	/// Represents a background process responsible for <i>enqueueing delayed
	/// jobs</i>.
	/// </summary>
	///
	/// <remarks>
	/// <para>This background process polls the <i>delayed job schedule</i> for 
	/// delayed jobs that are ready to be enqueued. To prevent a stress load
	/// on a job storage, the configurable delay is used between scheduler 
	/// runs. Delay is used only when there are no more background jobs to be
	/// enqueued.</para>
	///
	/// <para>When a background job is ready to be enqueued, it is simply
	/// moved from <see cref="T:Hangfire.States.ScheduledState" /> to the <see cref="T:Hangfire.States.EnqueuedState" />
	/// by using <see cref="T:Hangfire.States.IBackgroundJobStateChanger" />.</para>
	///
	/// <para>Delayed job schedule is based on a Set data structure of a job
	/// storage, so you can use this background process as an example of a
	/// custom extension.</para>
	///
	/// <para>Multiple instances of this background process can be used in
	/// separate threads/processes without additional configuration (distributed
	/// locks are used). However, this only adds support for fail-over, and does 
	/// not increase the performance.</para>
	///
	/// <note type="important">
	/// If you are using <b>custom filter providers</b>, you need to pass a custom
	/// <see cref="T:Hangfire.States.IBackgroundJobStateChanger" /> instance to make this process
	/// respect your filters when enqueueing background jobs.
	/// </note>
	/// </remarks>
	///
	/// <threadsafety static="true" instance="true" />
	///
	/// <seealso cref="T:Hangfire.States.ScheduledState" />
	// Token: 0x02000080 RID: 128
	public class DelayedJobScheduler : IBackgroundProcess, IServerProcess
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.Server.DelayedJobScheduler" />
		/// class with the <see cref="F:Hangfire.Server.DelayedJobScheduler.DefaultPollingDelay" /> value as a
		/// delay between runs.
		/// </summary>
		// Token: 0x060003FA RID: 1018 RVA: 0x0000A3CC File Offset: 0x000085CC
		public DelayedJobScheduler()
			: this(DelayedJobScheduler.DefaultPollingDelay)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.Server.DelayedJobScheduler" />
		/// class with a specified polling interval.
		/// </summary>
		/// <param name="pollingDelay">Delay between scheduler runs.</param>
		// Token: 0x060003FB RID: 1019 RVA: 0x0000A3DC File Offset: 0x000085DC
		public DelayedJobScheduler(TimeSpan pollingDelay)
			: this(pollingDelay, new BackgroundJobStateChanger())
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.Server.DelayedJobScheduler" />
		/// class with a specified polling interval and given state changer.
		/// </summary>
		/// <param name="pollingDelay">Delay between scheduler runs.</param>
		/// <param name="stateChanger">State changer to use for background jobs.</param>
		///
		/// <exception cref="T:System.ArgumentNullException"><paramref name="stateChanger" /> is null.</exception>
		// Token: 0x060003FC RID: 1020 RVA: 0x0000A3EC File Offset: 0x000085EC
		public DelayedJobScheduler(TimeSpan pollingDelay, [NotNull] IBackgroundJobStateChanger stateChanger)
		{
			if (stateChanger == null)
			{
				throw new ArgumentNullException("stateChanger");
			}
			this._stateChanger = stateChanger;
			this._pollingDelay = pollingDelay;
		}

		/// <inheritdoc />
		// Token: 0x060003FD RID: 1021 RVA: 0x0000A414 File Offset: 0x00008614
		public void Execute(BackgroundProcessContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			int num = 0;
			while (this.EnqueueNextScheduledJob(context))
			{
				num++;
				if (context.IsShutdownRequested)
				{
					break;
				}
			}
			if (num != 0)
			{
				DelayedJobScheduler.Logger.Info(string.Format("{0} scheduled job(s) enqueued.", num));
			}
			context.Wait(this._pollingDelay);
		}

		/// <inheritdoc />
		// Token: 0x060003FE RID: 1022 RVA: 0x0000A484 File Offset: 0x00008684
		public override string ToString()
		{
			return base.GetType().Name;
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0000A494 File Offset: 0x00008694
		private bool EnqueueNextScheduledJob(BackgroundProcessContext context)
		{
			return this.UseConnectionDistributedLock<bool>(context.Storage, delegate(IStorageConnection connection)
			{
				long num = JobHelper.ToTimestamp(DateTime.UtcNow);
				string firstByLowestScoreFromSet = connection.GetFirstByLowestScoreFromSet("schedule", 0.0, (double)num);
				if (firstByLowestScoreFromSet == null)
				{
					return false;
				}
				if (this._stateChanger.ChangeState(new StateChangeContext(context.Storage, connection, firstByLowestScoreFromSet, new EnqueuedState
				{
					Reason = string.Format("Triggered by {0}", this.ToString())
				}, new string[] { ScheduledState.StateName })) == null)
				{
					using (IWriteOnlyTransaction writeOnlyTransaction = connection.CreateWriteTransaction())
					{
						writeOnlyTransaction.RemoveFromSet("schedule", firstByLowestScoreFromSet);
						writeOnlyTransaction.Commit();
					}
				}
				return true;
			});
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0000A4D8 File Offset: 0x000086D8
		private T UseConnectionDistributedLock<T>(JobStorage storage, Func<IStorageConnection, T> action)
		{
			string text = "locks:schedulepoller";
			T t;
			try
			{
				using (IStorageConnection connection = storage.GetConnection())
				{
					using (connection.AcquireDistributedLock(text, DelayedJobScheduler.DefaultLockTimeout))
					{
						t = action(connection);
					}
				}
			}
			catch (DistributedLockTimeoutException ex) when (ex.Resource == text)
			{
				DelayedJobScheduler.Logger.DebugException(string.Format("An exception was thrown during acquiring distributed lock on the {0} resource within {1} seconds. The scheduled jobs have not been handled this time.\nIt will be retried in {2} seconds", text, DelayedJobScheduler.DefaultLockTimeout.TotalSeconds, this._pollingDelay.TotalSeconds), ex);
				t = default(T);
			}
			return t;
		}

		/// <summary>
		/// Represents a default polling interval for delayed job scheduler. 
		/// This field is read-only.
		/// </summary>
		/// <remarks>
		/// The value of this field is <c>TimeSpan.FromSeconds(15)</c>.
		/// </remarks>
		// Token: 0x04000135 RID: 309
		public static readonly TimeSpan DefaultPollingDelay = TimeSpan.FromSeconds(15.0);

		// Token: 0x04000136 RID: 310
		private static readonly ILog Logger = LogProvider.For<DelayedJobScheduler>();

		// Token: 0x04000137 RID: 311
		private static readonly TimeSpan DefaultLockTimeout = TimeSpan.FromMinutes(1.0);

		// Token: 0x04000138 RID: 312
		private readonly IBackgroundJobStateChanger _stateChanger;

		// Token: 0x04000139 RID: 313
		private readonly TimeSpan _pollingDelay;
	}
}
