using System;
using Hangfire.Common;
using Hangfire.Logging;
using Hangfire.States;

namespace Hangfire
{
	/// <summary>
	/// Represents a job filter that <i>automatically deletes a background job</i>,
	/// when a certain amount of time elapsed since its creation. Deletion
	/// is taking place when a <see cref="T:Hangfire.Server.Worker" /> attempts
	/// to move a job to the <see cref="T:Hangfire.States.ProcessingState" /> state.
	/// </summary>
	// Token: 0x02000028 RID: 40
	public sealed class LatencyTimeoutAttribute : JobFilterAttribute, IElectStateFilter
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.LatencyTimeoutAttribute" />
		/// class with the given timeout value.
		/// </summary>
		/// <param name="timeoutInSeconds">Non-negative timeout value in seconds 
		/// that will be used to determine whether to delete a job.</param>
		///
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="timeoutInSeconds" /> has a negative value.
		/// </exception>
		// Token: 0x0600012A RID: 298 RVA: 0x000053D0 File Offset: 0x000035D0
		public LatencyTimeoutAttribute(int timeoutInSeconds)
		{
			if (timeoutInSeconds < 0)
			{
				throw new ArgumentOutOfRangeException("timeoutInSeconds", "Timeout value must be equal or greater than zero.");
			}
			this._timeoutInSeconds = timeoutInSeconds;
			this.LogLevel = LogLevel.Debug;
		}

		/// <summary>
		/// Gets or sets a level for log message that will be produced, when a
		/// background job was deleted due to exceeded timeout.
		/// </summary>
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00005400 File Offset: 0x00003600
		// (set) Token: 0x0600012C RID: 300 RVA: 0x00005408 File Offset: 0x00003608
		public LogLevel LogLevel { get; set; }

		/// <inheritdoc />
		// Token: 0x0600012D RID: 301 RVA: 0x00005414 File Offset: 0x00003614
		public void OnStateElection(ElectStateContext context)
		{
			if (!(context.CandidateState is ProcessingState))
			{
				return;
			}
			if ((DateTime.UtcNow - context.BackgroundJob.CreatedAt).TotalSeconds > (double)this._timeoutInSeconds)
			{
				context.CandidateState = new DeletedState
				{
					Reason = string.Format("Background job has exceeded latency timeout of {0} second(s)", this._timeoutInSeconds)
				};
				LatencyTimeoutAttribute.Logger.Log(this.LogLevel, () => string.Format("Background job '{0}' has exceeded latency timeout of {1} second(s) and will be deleted", context.BackgroundJob.Id, this._timeoutInSeconds), null);
			}
		}

		// Token: 0x0400005D RID: 93
		private static readonly ILog Logger = LogProvider.For<LatencyTimeoutAttribute>();

		// Token: 0x0400005E RID: 94
		private readonly int _timeoutInSeconds;
	}
}
