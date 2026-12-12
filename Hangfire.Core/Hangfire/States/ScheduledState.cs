using System;
using System.Collections.Generic;
using Hangfire.Common;
using Hangfire.Storage;
using Newtonsoft.Json;

namespace Hangfire.States
{
	/// <summary>
	/// Defines the <i>intermediate</i> state of a background job when it is placed 
	/// on a schedule to be moved to the <see cref="T:Hangfire.States.EnqueuedState" /> in the future 
	/// by <see cref="T:Hangfire.Server.DelayedJobScheduler" /> background process.
	/// </summary>
	///
	/// <remarks>
	/// <para>Background job in <see cref="T:Hangfire.States.ScheduledState" /> is referred as
	/// <b>delayed job</b>.</para>
	/// </remarks>
	///
	/// <example>
	/// The following example demonstrates the creation of a background job that will
	/// be processed after two hours. Please see <see cref="O:Hangfire.BackgroundJob.Schedule">BackgroundJob.Schedule</see>
	/// and <see cref="O:Hangfire.BackgroundJobClientExtensions.Schedule">BackgroundJobClientExtensions.Schedule</see>
	/// method overloads for simpler API.
	///
	/// <code lang="cs" source="..\Samples\States.cs" region="ScheduledState" />
	/// </example>
	///
	/// <seealso cref="O:Hangfire.BackgroundJob.Schedule">BackgroundJob.Schedule Overload</seealso>
	/// <seealso cref="O:Hangfire.BackgroundJobClientExtensions.Schedule">BackgroundJobClientExtensions.Schedule Overload</seealso>
	/// <seealso cref="T:Hangfire.Server.DelayedJobScheduler" />
	/// <seealso cref="T:Hangfire.States.EnqueuedState" />
	///
	/// <threadsafety static="true" instance="false" />
	// Token: 0x02000067 RID: 103
	public class ScheduledState : IState
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.States.ScheduledState" /> class
		/// with the specified <i>time interval</i> after which a job should be moved to
		/// the <see cref="T:Hangfire.States.EnqueuedState" />.
		/// </summary>
		/// <param name="enqueueIn">The time interval after which a job will be
		/// moved to the <see cref="T:Hangfire.States.EnqueuedState" />.</param>
		// Token: 0x06000362 RID: 866 RVA: 0x0000856C File Offset: 0x0000676C
		public ScheduledState(TimeSpan enqueueIn)
			: this(DateTime.UtcNow.Add(enqueueIn))
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.States.ScheduledState" />
		/// class with the specified <i>date/time in UTC format</i> when a job should 
		/// be moved to the <see cref="T:Hangfire.States.EnqueuedState" />.
		/// </summary>
		/// <param name="enqueueAt">The date/time when a job will be moved to the 
		/// <see cref="T:Hangfire.States.EnqueuedState" />.</param>
		// Token: 0x06000363 RID: 867 RVA: 0x00008594 File Offset: 0x00006794
		[JsonConstructor]
		public ScheduledState(DateTime enqueueAt)
		{
			this.EnqueueAt = enqueueAt;
			this.ScheduledAt = DateTime.UtcNow;
		}

		/// <summary>
		/// Gets a date/time when a background job should be <i>enqueued</i>.
		/// </summary>
		/// <value>Any date/time in <see cref="F:System.DateTimeKind.Utc" /> format.</value>
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000364 RID: 868 RVA: 0x000085B0 File Offset: 0x000067B0
		public DateTime EnqueueAt { get; }

		/// <summary>
		/// Gets a date/time when the current state instance was created.
		/// </summary>
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000365 RID: 869 RVA: 0x000085B8 File Offset: 0x000067B8
		public DateTime ScheduledAt { get; }

		/// <inheritdoc />
		/// <remarks>
		/// Always equals to <see cref="F:Hangfire.States.ScheduledState.StateName" /> for the <see cref="T:Hangfire.States.ScheduledState" />.
		/// Please see the remarks section of the <see cref="P:Hangfire.States.IState.Name">IState.Name</see>
		/// article for the details.
		/// </remarks>
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000366 RID: 870 RVA: 0x000085C0 File Offset: 0x000067C0
		public string Name
		{
			get
			{
				return ScheduledState.StateName;
			}
		}

		/// <inheritdoc />
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000367 RID: 871 RVA: 0x000085C8 File Offset: 0x000067C8
		// (set) Token: 0x06000368 RID: 872 RVA: 0x000085D0 File Offset: 0x000067D0
		public string Reason { get; set; }

		/// <inheritdoc />
		/// <remarks>
		/// Always returns <see langword="false" /> for the <see cref="T:Hangfire.States.ScheduledState" />.
		/// Please refer to the <see cref="P:Hangfire.States.IState.IsFinal">IState.IsFinal</see> documentation
		/// for the details.
		/// </remarks>
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000369 RID: 873 RVA: 0x000085DC File Offset: 0x000067DC
		public bool IsFinal
		{
			get
			{
				return false;
			}
		}

		/// <inheritdoc />
		/// <remarks>
		/// Always returns <see langword="false" /> for the <see cref="T:Hangfire.States.ScheduledState" />.
		/// Please see the description of this property in the
		/// <see cref="P:Hangfire.States.IState.IgnoreJobLoadException">IState.IgnoreJobLoadException</see>
		/// article.
		/// </remarks>
		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600036A RID: 874 RVA: 0x000085E0 File Offset: 0x000067E0
		public bool IgnoreJobLoadException
		{
			get
			{
				return false;
			}
		}

		/// <inheritdoc />
		/// <remarks>
		/// <para>Returning dictionary contains the following keys. You can obtain 
		/// the state data by using the <see cref="M:Hangfire.Storage.IStorageConnection.GetStateData(System.String)" />
		/// method.</para>
		/// <list type="table">
		///     <listheader>
		///         <term>Key</term>
		///         <term>Type</term>
		///         <term>Deserialize Method</term>
		///         <description>Notes</description>
		///     </listheader>
		///     <item>
		///         <term><c>EnqueueAt</c></term>
		///         <term><see cref="T:System.DateTime" /></term>
		///         <term><see cref="M:Hangfire.Common.JobHelper.DeserializeDateTime(System.String)" /></term>
		///         <description>Please see the <see cref="P:Hangfire.States.ScheduledState.EnqueueAt" /> property.</description>
		///     </item>
		///     <item>
		///         <term><c>ScheduledAt</c></term>
		///         <term><see cref="T:System.DateTime" /></term>
		///         <term><see cref="M:Hangfire.Common.JobHelper.DeserializeDateTime(System.String)" /></term>
		///         <description>Please see the <see cref="P:Hangfire.States.ScheduledState.ScheduledAt" /> property.</description>
		///     </item>
		/// </list>
		/// </remarks>
		// Token: 0x0600036B RID: 875 RVA: 0x000085E4 File Offset: 0x000067E4
		public Dictionary<string, string> SerializeData()
		{
			return new Dictionary<string, string>
			{
				{
					"EnqueueAt",
					JobHelper.SerializeDateTime(this.EnqueueAt)
				},
				{
					"ScheduledAt",
					JobHelper.SerializeDateTime(this.ScheduledAt)
				}
			};
		}

		/// <summary>
		/// Represents the name of the <i>Scheduled</i> state. This field is read-only.
		/// </summary>
		/// <remarks>
		/// The value of this field is <c>"Scheduled"</c>.
		/// </remarks>
		// Token: 0x040000F0 RID: 240
		public static readonly string StateName = "Scheduled";

		// Token: 0x0200019F RID: 415
		internal class Handler : IStateHandler
		{
			// Token: 0x06000B7D RID: 2941 RVA: 0x0002348C File Offset: 0x0002168C
			public void Apply(ApplyStateContext context, IWriteOnlyTransaction transaction)
			{
				ScheduledState scheduledState = context.NewState as ScheduledState;
				if (scheduledState == null)
				{
					throw new InvalidOperationException(string.Format("`{0}` state handler can be registered only for the Scheduled state.", typeof(ScheduledState.Handler).FullName));
				}
				long num = JobHelper.ToTimestamp(scheduledState.EnqueueAt);
				transaction.AddToSet("schedule", context.BackgroundJob.Id, (double)num);
			}

			// Token: 0x06000B7E RID: 2942 RVA: 0x000234F0 File Offset: 0x000216F0
			public void Unapply(ApplyStateContext context, IWriteOnlyTransaction transaction)
			{
				transaction.RemoveFromSet("schedule", context.BackgroundJob.Id);
			}

			// Token: 0x1700033D RID: 829
			// (get) Token: 0x06000B7F RID: 2943 RVA: 0x00023508 File Offset: 0x00021708
			public string StateName
			{
				get
				{
					return ScheduledState.StateName;
				}
			}
		}
	}
}
