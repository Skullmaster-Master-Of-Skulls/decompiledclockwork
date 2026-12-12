using System;
using System.Collections.Generic;
using Hangfire.Annotations;
using Hangfire.Common;
using Hangfire.Storage;
using Newtonsoft.Json;

namespace Hangfire.States
{
	/// <summary>
	/// Defines the <i>intermediate</i> state of a background job when it is waiting
	/// for a parent background job to be finished before it is moved to the
	/// <see cref="T:Hangfire.States.EnqueuedState" /> by the <see cref="T:Hangfire.ContinuationsSupportAttribute" />
	/// filter.
	/// </summary>
	///
	/// <remarks>
	/// <para>Background job in <see cref="T:Hangfire.States.AwaitingState" /> is referred as a
	/// <b>continuation</b> of a background job with <see cref="P:Hangfire.States.AwaitingState.ParentId" />.</para>
	/// </remarks>
	///
	/// <threadsafety static="true" instance="false" />
	// Token: 0x02000058 RID: 88
	public class AwaitingState : IState
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.States.AwaitingState" /> class with
		/// the specified parent background job id and with an instance of the 
		/// <see cref="T:Hangfire.States.EnqueuedState" /> class as a next state.
		/// </summary>
		/// <param name="parentId">The identifier of a background job to wait for.</param>
		// Token: 0x06000306 RID: 774 RVA: 0x00007B7C File Offset: 0x00005D7C
		public AwaitingState([NotNull] string parentId)
			: this(parentId, new EnqueuedState())
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.States.AwaitingState" /> class with
		/// the specified parent job id and next state.
		/// </summary>
		/// <param name="parentId">The identifier of a background job to wait for.</param>
		/// <param name="nextState">The next state for the continuation.</param>
		// Token: 0x06000307 RID: 775 RVA: 0x00007B8C File Offset: 0x00005D8C
		public AwaitingState([NotNull] string parentId, [NotNull] IState nextState)
			: this(parentId, nextState, JobContinuationOptions.OnAnyFinishedState)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.States.AwaitingState" /> class with
		/// the given <i>options</i> along with other parameters.
		/// </summary>
		/// <param name="parentId">The identifier of a background job to wait for.</param>
		/// <param name="nextState">The next state for the continuation.</param>
		/// <param name="options">Options to configure a continuation.</param>
		// Token: 0x06000308 RID: 776 RVA: 0x00007B98 File Offset: 0x00005D98
		public AwaitingState([NotNull] string parentId, [NotNull] IState nextState, JobContinuationOptions options)
			: this(parentId, nextState, options, AwaitingState.DefaultExpiration)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.States.AwaitingState" /> class with
		/// the specified <i>expiration time</i> along with other parameters.
		/// </summary>
		/// <param name="parentId">The identifier of a background job to wait for.</param>
		/// <param name="nextState">The next state for the continuation.</param>
		/// <param name="options">Options to configure the continuation.</param>
		/// <param name="expiration">The expiration time for the continuation.</param>
		// Token: 0x06000309 RID: 777 RVA: 0x00007BA8 File Offset: 0x00005DA8
		[JsonConstructor]
		public AwaitingState([NotNull] string parentId, [NotNull] IState nextState, JobContinuationOptions options, TimeSpan expiration)
		{
			if (parentId == null)
			{
				throw new ArgumentNullException("parentId");
			}
			if (nextState == null)
			{
				throw new ArgumentNullException("nextState");
			}
			this.ParentId = parentId;
			this.NextState = nextState;
			this.Options = options;
			this.Expiration = expiration;
		}

		/// <summary>
		/// Gets the identifier of a parent background job.
		/// </summary>
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600030A RID: 778 RVA: 0x00007C00 File Offset: 0x00005E00
		[NotNull]
		public string ParentId { get; }

		/// <summary>
		/// Gets the next state, to which a background job will be moved.
		/// </summary>
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600030B RID: 779 RVA: 0x00007C08 File Offset: 0x00005E08
		[NotNull]
		public IState NextState { get; }

		/// <summary>
		/// Gets the continuation options associated with the current state.
		/// </summary>
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600030C RID: 780 RVA: 0x00007C10 File Offset: 0x00005E10
		public JobContinuationOptions Options { get; }

		/// <summary>
		/// Gets the expiration time of a background job continuation.
		/// </summary>
		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600030D RID: 781 RVA: 0x00007C18 File Offset: 0x00005E18
		public TimeSpan Expiration { get; }

		/// <inheritdoc />
		/// <remarks>
		/// Always equals to <see cref="F:Hangfire.States.AwaitingState.StateName" /> for the <see cref="T:Hangfire.States.AwaitingState" />.
		/// Please see the remarks section of the <see cref="P:Hangfire.States.IState.Name">IState.Name</see>
		/// article for the details.
		/// </remarks>
		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600030E RID: 782 RVA: 0x00007C20 File Offset: 0x00005E20
		public string Name
		{
			get
			{
				return AwaitingState.StateName;
			}
		}

		/// <inheritdoc />
		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600030F RID: 783 RVA: 0x00007C28 File Offset: 0x00005E28
		// (set) Token: 0x06000310 RID: 784 RVA: 0x00007C30 File Offset: 0x00005E30
		public string Reason { get; set; }

		/// <inheritdoc />
		/// <remarks>
		/// Always returns <see langword="false" /> for the <see cref="T:Hangfire.States.AwaitingState" />.
		/// Please refer to the <see cref="P:Hangfire.States.IState.IsFinal">IState.IsFinal</see> documentation
		/// for the details.
		/// </remarks>
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000311 RID: 785 RVA: 0x00007C3C File Offset: 0x00005E3C
		public bool IsFinal
		{
			get
			{
				return false;
			}
		}

		/// <inheritdoc />
		/// <remarks>
		/// Always returns <see langword="false" /> for the <see cref="T:Hangfire.States.AwaitingState" />.
		/// Please see the description of this property in the
		/// <see cref="P:Hangfire.States.IState.IgnoreJobLoadException">IState.IgnoreJobLoadException</see>
		/// article.
		/// </remarks>
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000312 RID: 786 RVA: 0x00007C40 File Offset: 0x00005E40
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
		///         <term><c>ParentId</c></term>
		///         <term><see cref="T:System.String" /></term>
		///         <term><i>Not required</i></term>
		///         <description>Please see the <see cref="P:Hangfire.States.AwaitingState.ParentId" /> property.</description>
		///     </item>
		///     <item>
		///         <term><c>NextState</c></term>
		///         <term><see cref="T:Hangfire.States.IState" /></term>
		///         <term>
		///             <see cref="M:Newtonsoft.Json.JsonConvert.DeserializeObject(System.String,Newtonsoft.Json.JsonSerializerSettings)" /> with 
		///             <see cref="F:Newtonsoft.Json.TypeNameHandling.Objects" />
		///         </term>
		///         <description>Please see the <see cref="P:Hangfire.States.AwaitingState.NextState" /> property.</description>
		///     </item>
		///     <item>
		///         <term><c>Options</c></term>
		///         <term><see cref="T:Hangfire.JobContinuationOptions" /></term>
		///         <term>
		///             <see cref="M:System.Enum.Parse(System.Type,System.String)" /> with <see cref="T:Hangfire.JobContinuationOptions" />
		///         </term>
		///         <description>Please see the <see cref="P:Hangfire.States.AwaitingState.Options" /> property.</description>
		///     </item>
		/// </list>
		/// </remarks>
		// Token: 0x06000313 RID: 787 RVA: 0x00007C44 File Offset: 0x00005E44
		public Dictionary<string, string> SerializeData()
		{
			return new Dictionary<string, string>
			{
				{ "ParentId", this.ParentId },
				{
					"NextState",
					JsonConvert.SerializeObject(this.NextState, Formatting.None, new JsonSerializerSettings
					{
						TypeNameHandling = TypeNameHandling.Objects
					})
				},
				{
					"Options",
					this.Options.ToString("G")
				},
				{
					"Expiration",
					this.Expiration.ToString()
				}
			};
		}

		// Token: 0x040000CE RID: 206
		private static readonly TimeSpan DefaultExpiration = TimeSpan.FromDays(365.0);

		/// <summary>
		/// Represents the name of the <i>Awaiting</i> state. This field is read-only.
		/// </summary>
		/// <remarks>
		/// The value of this field is <c>"Awaiting"</c>.
		/// </remarks>
		// Token: 0x040000CF RID: 207
		public static readonly string StateName = "Awaiting";

		// Token: 0x0200019C RID: 412
		internal class Handler : IStateHandler
		{
			// Token: 0x06000B71 RID: 2929 RVA: 0x00023390 File Offset: 0x00021590
			public void Apply(ApplyStateContext context, IWriteOnlyTransaction transaction)
			{
				transaction.AddToSet("awaiting", context.BackgroundJob.Id, (double)JobHelper.ToTimestamp(DateTime.UtcNow));
			}

			// Token: 0x06000B72 RID: 2930 RVA: 0x000233C4 File Offset: 0x000215C4
			public void Unapply(ApplyStateContext context, IWriteOnlyTransaction transaction)
			{
				transaction.RemoveFromSet("awaiting", context.BackgroundJob.Id);
			}

			// Token: 0x1700033A RID: 826
			// (get) Token: 0x06000B73 RID: 2931 RVA: 0x000233DC File Offset: 0x000215DC
			public string StateName
			{
				get
				{
					return AwaitingState.StateName;
				}
			}
		}
	}
}
