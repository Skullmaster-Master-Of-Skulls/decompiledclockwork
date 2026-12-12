using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using Hangfire.Annotations;
using Hangfire.Logging;
using Hangfire.States;
using Hangfire.Storage;

namespace Hangfire.Server
{
	/// <summary>
	/// Represents a background process responsible for <i>processing 
	/// fire-and-forget jobs</i>.
	/// </summary>
	///
	/// <remarks>
	/// <para>This is the heart of background processing in Hangfire</para>
	/// </remarks>
	///
	/// <threadsafety static="true" instance="true" />
	///
	/// <seealso cref="T:Hangfire.States.EnqueuedState" />
	// Token: 0x0200008D RID: 141
	public class Worker : IBackgroundProcess, IServerProcess
	{
		// Token: 0x06000430 RID: 1072 RVA: 0x0000AA28 File Offset: 0x00008C28
		public Worker()
			: this(new string[] { "default" })
		{
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0000AA40 File Offset: 0x00008C40
		public Worker([NotNull] params string[] queues)
			: this(queues, new BackgroundJobPerformer(), new BackgroundJobStateChanger())
		{
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0000AA54 File Offset: 0x00008C54
		public Worker([NotNull] IEnumerable<string> queues, [NotNull] IBackgroundJobPerformer performer, [NotNull] IBackgroundJobStateChanger stateChanger)
		{
			if (queues == null)
			{
				throw new ArgumentNullException("queues");
			}
			if (performer == null)
			{
				throw new ArgumentNullException("performer");
			}
			if (stateChanger == null)
			{
				throw new ArgumentNullException("stateChanger");
			}
			this._queues = queues.ToArray<string>();
			this._performer = performer;
			this._stateChanger = stateChanger;
			this._workerId = Guid.NewGuid().ToString();
		}

		/// <inheritdoc />
		// Token: 0x06000433 RID: 1075 RVA: 0x0000AAD4 File Offset: 0x00008CD4
		public void Execute(BackgroundProcessContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			using (IStorageConnection connection = context.Storage.GetConnection())
			{
				using (IFetchedJob fetchedJob = connection.FetchNextJob(this._queues, context.CancellationToken))
				{
					context.CancellationToken.ThrowIfCancellationRequested();
					try
					{
						using (CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(Worker.JobInitializationWaitTimeout))
						{
							using (CancellationTokenSource cancellationTokenSource2 = CancellationTokenSource.CreateLinkedTokenSource(context.CancellationToken, cancellationTokenSource.Token))
							{
								ProcessingState processingState = new ProcessingState(context.ServerId, this._workerId);
								IState state = this._stateChanger.ChangeState(new StateChangeContext(context.Storage, connection, fetchedJob.JobId, processingState, new string[]
								{
									EnqueuedState.StateName,
									ProcessingState.StateName
								}, cancellationTokenSource2.Token));
								if (state == null || !state.Name.Equals(ProcessingState.StateName, StringComparison.OrdinalIgnoreCase))
								{
									context.CancellationToken.ThrowIfCancellationRequested();
									fetchedJob.RemoveFromQueue();
									return;
								}
							}
						}
						IState state2 = this.PerformJob(context, connection, fetchedJob.JobId);
						if (state2 != null)
						{
							this._stateChanger.ChangeState(new StateChangeContext(context.Storage, connection, fetchedJob.JobId, state2, new string[] { ProcessingState.StateName }));
						}
						fetchedJob.RemoveFromQueue();
					}
					catch (Exception ex)
					{
						if (context.IsShutdownRequested)
						{
							Worker.Logger.Info(string.Format("Shutdown request requested while processing background job '{0}'. It will be re-queued.", fetchedJob.JobId));
						}
						else
						{
							Worker.Logger.DebugException("An exception occurred while processing a job. It will be re-queued.", ex);
						}
						Worker.Requeue(fetchedJob);
						throw;
					}
				}
			}
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0000AD18 File Offset: 0x00008F18
		private static void Requeue(IFetchedJob fetchedJob)
		{
			try
			{
				fetchedJob.Requeue();
			}
			catch (Exception ex)
			{
				Worker.Logger.WarnException(string.Format("Failed to immediately re-queue the background job '{0}'. Next invocation may be delayed, if invisibility timeout is used", fetchedJob.JobId), ex);
			}
		}

		/// <inheritdoc />
		// Token: 0x06000435 RID: 1077 RVA: 0x0000AD64 File Offset: 0x00008F64
		public override string ToString()
		{
			return string.Format("{0} #{1}", base.GetType().Name, this._workerId.Substring(0, 8));
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0000AD98 File Offset: 0x00008F98
		private IState PerformJob(BackgroundProcessContext context, IStorageConnection connection, string jobId)
		{
			IState state;
			try
			{
				JobData jobData = connection.GetJobData(jobId);
				if (jobData == null)
				{
					state = null;
				}
				else
				{
					jobData.EnsureLoaded();
					BackgroundJob backgroundJob = new BackgroundJob(jobId, jobData.Job, jobData.CreatedAt);
					ServerJobCancellationToken serverJobCancellationToken = new ServerJobCancellationToken(connection, jobId, context.ServerId, this._workerId, context.CancellationToken);
					PerformContext performContext = new PerformContext(connection, backgroundJob, serverJobCancellationToken);
					double totalMilliseconds = (DateTime.UtcNow - jobData.CreatedAt).TotalMilliseconds;
					Stopwatch stopwatch = Stopwatch.StartNew();
					object obj = this._performer.Perform(performContext);
					stopwatch.Stop();
					state = new SucceededState(obj, (long)totalMilliseconds, stopwatch.ElapsedMilliseconds);
				}
			}
			catch (JobAbortedException)
			{
				state = null;
			}
			catch (JobPerformanceException ex)
			{
				state = new FailedState(ex.InnerException)
				{
					Reason = ex.Message
				};
			}
			catch (Exception ex2)
			{
				if (ex2 is OperationCanceledException && context.IsShutdownRequested)
				{
					throw;
				}
				state = new FailedState(ex2)
				{
					Reason = "An exception occurred during processing of a background job."
				};
			}
			return state;
		}

		// Token: 0x04000150 RID: 336
		private static readonly TimeSpan JobInitializationWaitTimeout = TimeSpan.FromMinutes(1.0);

		// Token: 0x04000151 RID: 337
		private static readonly ILog Logger = LogProvider.For<Worker>();

		// Token: 0x04000152 RID: 338
		private readonly string _workerId;

		// Token: 0x04000153 RID: 339
		private readonly string[] _queues;

		// Token: 0x04000154 RID: 340
		private readonly IBackgroundJobPerformer _performer;

		// Token: 0x04000155 RID: 341
		private readonly IBackgroundJobStateChanger _stateChanger;
	}
}
