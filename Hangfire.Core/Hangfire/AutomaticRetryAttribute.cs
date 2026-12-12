using System;
using Hangfire.Common;
using Hangfire.Logging;
using Hangfire.States;
using Hangfire.Storage;

namespace Hangfire
{
	/// <summary>
	/// Represents a job filter that performs <i>automatic retries</i> for 
	/// background jobs whose processing was failed due to an exception, with 
	/// a limited number of attempts.
	/// </summary>
	///
	/// <remarks>
	/// <para>Filter is added to the global <see cref="P:Hangfire.GlobalJobFilters.Filters" /> 
	/// collection by default. Intervals between attempts are based on increasing 
	/// exponential back-off multiplier in seconds.</para>
	///
	/// <para>This filter works in a <i>state election</i> phase by changing the
	/// candidate state from <see cref="T:Hangfire.States.FailedState" /> to the <see cref="T:Hangfire.States.ScheduledState" />
	/// when another retry should be attempted, or other state based on the value
	/// of the <see cref="P:Hangfire.AutomaticRetryAttribute.OnAttemptsExceeded" /> property when attempts exceeded.
	/// </para>
	/// </remarks>
	///
	/// <example>
	/// <h3>Disabling Automatic Retries</h3>
	/// <para>The following example shows how to disable automatic retries for
	/// a specific job method by applying an attribute to a method.</para>
	///
	/// <note>Even if you disable <see cref="T:Hangfire.AutomaticRetryAttribute" /> filter, 
	/// your background jobs can still be executed several times, due to re-queue 
	/// on shutdown and other compensation logic that guarantees the <i>at least
	/// once</i> processing.</note>
	///
	/// <code lang="cs" source="..\Samples\AutomaticRetry.cs" region="Disable Retries" />
	///
	/// <h3>Overriding Defaults</h3>
	/// <para>The following example shows how to override the default number of
	/// retry attempts for all of the background jobs by modifying the global
	/// <see cref="P:Hangfire.GlobalJobFilters.Filters" /> collection.</para>
	///
	/// <code lang="cs" source="..\Samples\AutomaticRetry.cs" region="Override Default" />
	///
	/// <h3>Specifying Attempts Exceeded Action</h3>
	/// <para>The following example shows how to ignore a background job when
	/// number of retry attempts exceed using the <see cref="P:Hangfire.AutomaticRetryAttribute.OnAttemptsExceeded" />
	/// property.</para>
	///
	/// <note type="tip">Choose <see cref="F:Hangfire.AttemptsExceededAction.Delete" /> action 
	/// when you aren't interested in processing background job that failed several
	/// times.</note>
	///
	/// <code lang="cs" source="..\Samples\AutomaticRetry.cs" region="Attempts Exceeded" />
	/// </example>
	///
	/// <threadsafety static="true" instance="true" />
	// Token: 0x02000014 RID: 20
	public sealed class AutomaticRetryAttribute : JobFilterAttribute, IElectStateFilter, IApplyStateFilter
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.AutomaticRetryAttribute" />
		/// class with <see cref="F:Hangfire.AutomaticRetryAttribute.DefaultRetryAttempts" /> number.
		/// </summary>
		// Token: 0x06000093 RID: 147 RVA: 0x000039C0 File Offset: 0x00001BC0
		public AutomaticRetryAttribute()
		{
			this.Attempts = AutomaticRetryAttribute.DefaultRetryAttempts;
			this.LogEvents = true;
			this.OnAttemptsExceeded = AttemptsExceededAction.Fail;
			base.Order = 20;
		}

		/// <summary>
		/// Gets or sets the maximum number of automatic retry attempts.
		/// </summary>
		/// <value>Any non-negative number.</value>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value in a set operation is less than zero.</exception>
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00003A04 File Offset: 0x00001C04
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00003A4C File Offset: 0x00001C4C
		public int Attempts
		{
			get
			{
				object lockObject = this._lockObject;
				int attempts;
				lock (lockObject)
				{
					attempts = this._attempts;
				}
				return attempts;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value", "Attempts value must be equal or greater than zero.");
				}
				object lockObject = this._lockObject;
				lock (lockObject)
				{
					this._attempts = value;
				}
			}
		}

		/// <summary>
		/// Gets or sets a candidate state for a background job that 
		/// will be chosen when number of retry attempts exceeded.
		/// </summary>
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00003AAC File Offset: 0x00001CAC
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00003AF4 File Offset: 0x00001CF4
		public AttemptsExceededAction OnAttemptsExceeded
		{
			get
			{
				object lockObject = this._lockObject;
				AttemptsExceededAction onAttemptsExceeded;
				lock (lockObject)
				{
					onAttemptsExceeded = this._onAttemptsExceeded;
				}
				return onAttemptsExceeded;
			}
			set
			{
				object lockObject = this._lockObject;
				lock (lockObject)
				{
					this._onAttemptsExceeded = value;
				}
			}
		}

		/// <summary>
		/// Gets or sets whether to produce log messages on retry attempts.
		/// </summary>
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00003B3C File Offset: 0x00001D3C
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00003B84 File Offset: 0x00001D84
		public bool LogEvents
		{
			get
			{
				object lockObject = this._lockObject;
				bool logEvents;
				lock (lockObject)
				{
					logEvents = this._logEvents;
				}
				return logEvents;
			}
			set
			{
				object lockObject = this._lockObject;
				lock (lockObject)
				{
					this._logEvents = value;
				}
			}
		}

		/// <inheritdoc />
		// Token: 0x0600009A RID: 154 RVA: 0x00003BCC File Offset: 0x00001DCC
		public void OnStateElection(ElectStateContext context)
		{
			FailedState failedState = context.CandidateState as FailedState;
			if (failedState == null)
			{
				return;
			}
			int num = context.GetJobParameter<int>("RetryCount") + 1;
			if (num <= this.Attempts)
			{
				this.ScheduleAgainLater(context, num, failedState);
				return;
			}
			if (num > this.Attempts && this.OnAttemptsExceeded == AttemptsExceededAction.Delete)
			{
				this.TransitionToDeleted(context, failedState);
				return;
			}
			if (this.LogEvents)
			{
				AutomaticRetryAttribute.Logger.ErrorException(string.Format("Failed to process the job '{0}': an exception occurred.", context.BackgroundJob.Id), failedState.Exception);
			}
		}

		/// <inheritdoc />
		// Token: 0x0600009B RID: 155 RVA: 0x00003C68 File Offset: 0x00001E68
		public void OnStateApplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
		{
			if (context.NewState is ScheduledState && context.NewState.Reason != null && context.NewState.Reason.StartsWith("Retry attempt"))
			{
				transaction.AddToSet("retries", context.BackgroundJob.Id);
			}
		}

		/// <inheritdoc />
		// Token: 0x0600009C RID: 156 RVA: 0x00003CCC File Offset: 0x00001ECC
		public void OnStateUnapplied(ApplyStateContext context, IWriteOnlyTransaction transaction)
		{
			if (context.OldStateName == ScheduledState.StateName)
			{
				transaction.RemoveFromSet("retries", context.BackgroundJob.Id);
			}
		}

		/// <summary>
		/// Schedules the job to run again later. See <see cref="M:Hangfire.AutomaticRetryAttribute.SecondsToDelay(System.Int64)" />.
		/// </summary>
		/// <param name="context">The state context.</param>
		/// <param name="retryAttempt">The count of retry attempts made so far.</param>
		/// <param name="failedState">Object which contains details about the current failed state.</param>
		// Token: 0x0600009D RID: 157 RVA: 0x00003D08 File Offset: 0x00001F08
		private void ScheduleAgainLater(ElectStateContext context, int retryAttempt, FailedState failedState)
		{
			context.SetJobParameter<int>("RetryCount", retryAttempt);
			TimeSpan timeSpan = TimeSpan.FromSeconds((double)AutomaticRetryAttribute.SecondsToDelay((long)retryAttempt));
			string text = ((failedState.Exception.Message.Length > 50) ? (failedState.Exception.Message.Substring(0, 49) + "…") : failedState.Exception.Message);
			context.CandidateState = new ScheduledState(timeSpan)
			{
				Reason = string.Format("Retry attempt {0} of {1}: {2}", retryAttempt, this.Attempts, text)
			};
			if (this.LogEvents)
			{
				AutomaticRetryAttribute.Logger.WarnException(string.Format("Failed to process the job '{0}': an exception occurred. Retry attempt {1} of {2} will be performed in {3}.", new object[]
				{
					context.BackgroundJob.Id,
					retryAttempt,
					this.Attempts,
					timeSpan
				}), failedState.Exception);
			}
		}

		/// <summary>
		/// Transition the candidate state to the deleted state.
		/// </summary>
		/// <param name="context">The state context.</param>
		/// <param name="failedState">Object which contains details about the current failed state.</param>
		// Token: 0x0600009E RID: 158 RVA: 0x00003E00 File Offset: 0x00002000
		private void TransitionToDeleted(ElectStateContext context, FailedState failedState)
		{
			context.CandidateState = new DeletedState
			{
				Reason = ((this.Attempts > 0) ? "Exceeded the maximum number of retry attempts." : "Retries were disabled for this job.")
			};
			if (this.LogEvents)
			{
				AutomaticRetryAttribute.Logger.WarnException(string.Format("Failed to process the job '{0}': an exception occured. Job was automatically deleted because the retry attempt count exceeded {1}.", context.BackgroundJob.Id, this.Attempts), failedState.Exception);
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00003E78 File Offset: 0x00002078
		private static int SecondsToDelay(long retryCount)
		{
			Random random = new Random();
			return (int)Math.Round(Math.Pow((double)(retryCount - 1L), 4.0) + 15.0 + (double)((long)random.Next(30) * retryCount));
		}

		/// <summary>
		/// Represents the default number of retry attempts. This field is read-only.
		/// </summary>
		/// <remarks>
		/// The value of this field is <c>10</c>.
		/// </remarks>
		// Token: 0x04000032 RID: 50
		public static readonly int DefaultRetryAttempts = 10;

		// Token: 0x04000033 RID: 51
		private static readonly ILog Logger = LogProvider.For<AutomaticRetryAttribute>();

		// Token: 0x04000034 RID: 52
		private readonly object _lockObject = new object();

		// Token: 0x04000035 RID: 53
		private int _attempts;

		// Token: 0x04000036 RID: 54
		private AttemptsExceededAction _onAttemptsExceeded;

		// Token: 0x04000037 RID: 55
		private bool _logEvents;
	}
}
