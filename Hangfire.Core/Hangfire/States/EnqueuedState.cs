using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Hangfire.Annotations;
using Hangfire.Common;
using Hangfire.Storage;

namespace Hangfire.States
{
	/// <summary>
	/// Defines the <i>intermediate</i> state of a background job when it is placed 
	/// on a message queue to be processed by the <see cref="T:Hangfire.Server.Worker" /> 
	/// background process <i>as soon as possible</i>.
	/// </summary>
	/// <remarks>
	/// <para>Background job in <see cref="T:Hangfire.States.EnqueuedState" /> is referred as
	/// <b>fire-and-forget job</b>.</para>
	/// <para>Background job identifier is placed on a queue with the given name. When
	/// a queue name wasn't specified, the <see cref="F:Hangfire.States.EnqueuedState.DefaultQueue" /> name will
	/// be used. Message queue implementation depends on a current <see cref="T:Hangfire.JobStorage" />
	/// instance.</para>
	/// </remarks> 
	/// <example>
	/// The following example demonstrates the creation of a background job in
	/// <see cref="T:Hangfire.States.EnqueuedState" />. Please see 
	/// <see cref="O:Hangfire.BackgroundJob.Enqueue">BackgroundJob.Enqueue</see>
	/// and <see cref="O:Hangfire.BackgroundJobClientExtensions.Enqueue">BackgroundJobClientExtensions.Enqueue</see>
	/// method overloads for simpler API.
	///
	/// <code lang="cs" source="..\Samples\States.cs" region="EnqueuedState #1" />
	/// <code lang="vb" source="..\VBSamples\States.vb" region="EnqueuedState #1" />
	///
	/// The code below implements the retry action for a failed background job.
	///
	/// <code lang="cs" source="..\Samples\States.cs" region="EnqueuedState #2" />
	/// <code lang="vb" source="..\VBSamples\States.vb" region="EnqueuedState #2" />
	///
	/// </example>
	///
	/// <seealso cref="O:Hangfire.BackgroundJob.Enqueue">BackgroundJob.Enqueue Overload</seealso>
	/// <seealso cref="O:Hangfire.BackgroundJobClientExtensions.Enqueue">BackgroundJobClientExtensions.Enqueue Overload</seealso>
	/// <seealso cref="O:Hangfire.BackgroundJobClientExtensions.Create">BackgroundJobClientExtensions.Create Overload</seealso>
	/// <seealso cref="M:Hangfire.IBackgroundJobClient.Create(Hangfire.Common.Job,Hangfire.States.IState)" />
	/// <seealso cref="M:Hangfire.IBackgroundJobClient.ChangeState(System.String,Hangfire.States.IState,System.String)" />
	/// <seealso cref="T:Hangfire.Server.Worker" />
	///
	/// <threadsafety static="true" instance="false" />
	// Token: 0x02000062 RID: 98
	public class EnqueuedState : IState
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.States.EnqueuedState" /> class 
		/// with the <see cref="F:Hangfire.States.EnqueuedState.DefaultQueue">default</see> queue name.
		/// </summary>
		// Token: 0x06000338 RID: 824 RVA: 0x000082B8 File Offset: 0x000064B8
		public EnqueuedState()
			: this("default")
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Hangfire.States.EnqueuedState" /> class
		/// with the specified queue name.
		/// </summary>
		/// <param name="queue">The queue name to which a background job identifier will be added.</param>
		///
		/// <seealso cref="P:Hangfire.States.EnqueuedState.Queue" />
		///
		/// <exception cref="T:System.ArgumentNullException">
		/// The <paramref name="queue" /> argument is <see langword="null" />,  empty or consist only of 
		/// white-space characters.
		/// </exception>
		/// <exception cref="T:System.ArgumentException">
		/// The <paramref name="queue" /> argument is not a valid queue name.
		/// </exception>
		// Token: 0x06000339 RID: 825 RVA: 0x000082C8 File Offset: 0x000064C8
		public EnqueuedState([NotNull] string queue)
		{
			EnqueuedState.ValidateQueueName("queue", queue);
			this._queue = queue;
			this.EnqueuedAt = DateTime.UtcNow;
		}

		/// <summary>
		/// Gets or sets a queue name to which a background job identifier
		/// will be added.
		/// </summary>
		/// <value>A queue name that consist only of lowercase letters, digits and
		/// underscores.</value>
		/// <remarks>
		/// <para>Queue name must consist only of lowercase letters, digits and
		/// underscores, other characters aren't permitted. Some examples:</para>
		/// <list type="bullet">
		///     <item><c>"critical"</c> (good)</item>
		///     <item><c>"worker_1"</c> (good)</item>
		///     <item><c>"documents queue"</c> (bad, whitespace)</item>
		///     <item><c>"MyQueue"</c> (bad, capital letters)</item>
		/// </list>
		/// </remarks>
		///
		/// <exception cref="T:System.ArgumentNullException">
		/// The value specified for a set operation is <see langword="null" />, 
		/// empty or consist only of white-space characters.
		/// </exception>
		/// <exception cref="T:System.ArgumentException">
		/// The value specified for a set operation is not a valid queue name.
		/// </exception>
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600033A RID: 826 RVA: 0x000082F0 File Offset: 0x000064F0
		// (set) Token: 0x0600033B RID: 827 RVA: 0x000082F8 File Offset: 0x000064F8
		[NotNull]
		public string Queue
		{
			get
			{
				return this._queue;
			}
			set
			{
				EnqueuedState.ValidateQueueName("value", value);
				this._queue = value;
			}
		}

		/// <summary>
		/// Gets a date/time when the current state instance was created.
		/// </summary>
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600033C RID: 828 RVA: 0x0000830C File Offset: 0x0000650C
		public DateTime EnqueuedAt { get; }

		/// <inheritdoc />
		/// <remarks>
		/// Always equals to <see cref="F:Hangfire.States.EnqueuedState.StateName" /> for the <see cref="T:Hangfire.States.EnqueuedState" />.
		/// Please see the remarks section of the <see cref="P:Hangfire.States.IState.Name">IState.Name</see>
		/// article for the details.
		/// </remarks>
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600033D RID: 829 RVA: 0x00008314 File Offset: 0x00006514
		public string Name
		{
			get
			{
				return EnqueuedState.StateName;
			}
		}

		/// <inheritdoc />
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600033E RID: 830 RVA: 0x0000831C File Offset: 0x0000651C
		// (set) Token: 0x0600033F RID: 831 RVA: 0x00008324 File Offset: 0x00006524
		public string Reason { get; set; }

		/// <inheritdoc />
		/// <remarks>
		/// Always returns <see langword="false" /> for the <see cref="T:Hangfire.States.EnqueuedState" />.
		/// Please refer to the <see cref="P:Hangfire.States.IState.IsFinal">IState.IsFinal</see> documentation
		/// for the details.
		/// </remarks>
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000340 RID: 832 RVA: 0x00008330 File Offset: 0x00006530
		public bool IsFinal
		{
			get
			{
				return false;
			}
		}

		/// <inheritdoc />
		/// <remarks>
		/// Always returns <see langword="false" /> for the <see cref="T:Hangfire.States.EnqueuedState" />.
		/// Please see the description of this property in the
		/// <see cref="P:Hangfire.States.IState.IgnoreJobLoadException">IState.IgnoreJobLoadException</see>
		/// article.
		/// </remarks>
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000341 RID: 833 RVA: 0x00008334 File Offset: 0x00006534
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
		///         <term><c>EnqueuedAt</c></term>
		///         <term><see cref="T:System.DateTime" /></term>
		///         <term><see cref="M:Hangfire.Common.JobHelper.DeserializeDateTime(System.String)" /></term>
		///         <description>Please see the <see cref="P:Hangfire.States.EnqueuedState.EnqueuedAt" /> property.</description>
		///     </item>
		///     <item>
		///         <term><c>Queue</c></term>
		///         <term><see cref="T:System.String" /></term>
		///         <term><i>Not required</i></term>
		///         <description>Please see the <see cref="P:Hangfire.States.EnqueuedState.Queue" /> property.</description>
		///     </item>
		/// </list>
		/// </remarks>
		// Token: 0x06000342 RID: 834 RVA: 0x00008338 File Offset: 0x00006538
		public Dictionary<string, string> SerializeData()
		{
			return new Dictionary<string, string>
			{
				{
					"EnqueuedAt",
					JobHelper.SerializeDateTime(this.EnqueuedAt)
				},
				{ "Queue", this.Queue }
			};
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00008378 File Offset: 0x00006578
		internal static void ValidateQueueName([InvokerParameterName] string parameterName, string value)
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new ArgumentNullException(parameterName);
			}
			if (!Regex.IsMatch(value, "^[a-z0-9_]+$"))
			{
				throw new ArgumentException(string.Format("The queue name must consist of lowercase letters, digits and underscore characters only. Given: '{0}'.", value), parameterName);
			}
		}

		/// <summary>
		/// Represents the default queue name. This field is constant.
		/// </summary>
		/// <remarks>
		/// The value of this field is <c>"default"</c>.
		/// </remarks>
		// Token: 0x040000E2 RID: 226
		public const string DefaultQueue = "default";

		/// <summary>
		/// Represents the name of the <i>Enqueued</i> state. This field is read-only.
		/// </summary>
		/// <remarks>
		/// The value of this field is <c>"Enqueued"</c>.
		/// </remarks>
		// Token: 0x040000E3 RID: 227
		public static readonly string StateName = "Enqueued";

		// Token: 0x040000E4 RID: 228
		private string _queue;

		// Token: 0x0200019E RID: 414
		internal class Handler : IStateHandler
		{
			// Token: 0x06000B79 RID: 2937 RVA: 0x0002341C File Offset: 0x0002161C
			public void Apply(ApplyStateContext context, IWriteOnlyTransaction transaction)
			{
				EnqueuedState enqueuedState = context.NewState as EnqueuedState;
				if (enqueuedState == null)
				{
					throw new InvalidOperationException(string.Format("`{0}` state handler can be registered only for the Enqueued state.", typeof(EnqueuedState.Handler).FullName));
				}
				transaction.AddToQueue(enqueuedState.Queue, context.BackgroundJob.Id);
			}

			// Token: 0x06000B7A RID: 2938 RVA: 0x00023478 File Offset: 0x00021678
			public void Unapply(ApplyStateContext context, IWriteOnlyTransaction transaction)
			{
			}

			// Token: 0x1700033C RID: 828
			// (get) Token: 0x06000B7B RID: 2939 RVA: 0x0002347C File Offset: 0x0002167C
			public string StateName
			{
				get
				{
					return EnqueuedState.StateName;
				}
			}
		}
	}
}
