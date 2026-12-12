using System;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Hangfire.Annotations;
using Hangfire.Common;

namespace Hangfire
{
	/// <summary>
	/// Provides static methods for creating <i>fire-and-forget</i>, <i>delayed</i>
	/// jobs and <i>continuations</i> as well as re-queue and delete existing
	/// background jobs.
	/// </summary>
	///
	/// <remarks>
	/// <para>This class is a wrapper for the <see cref="T:Hangfire.IBackgroundJobClient" /> 
	/// interface and its default implementation, <see cref="T:Hangfire.BackgroundJobClient" />
	/// class, that was created for the most simple scenarios. Please consider 
	/// using the types above in real world applications.</para>
	/// <para>This class also contains undocumented constructor and instance 
	/// members. They are hidden to not to confuse new users. You can freely 
	/// use them in low-level API.</para>
	/// </remarks>
	///
	/// <seealso cref="T:Hangfire.IBackgroundJobClient" />
	/// <seealso cref="T:Hangfire.BackgroundJobClient" />
	///
	/// <threadsafety static="true" instance="false" />
	// Token: 0x02000036 RID: 54
	public class BackgroundJob
	{
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x00006610 File Offset: 0x00004810
		// (set) Token: 0x060001A5 RID: 421 RVA: 0x00006664 File Offset: 0x00004864
		internal static Func<IBackgroundJobClient> ClientFactory
		{
			get
			{
				object clientFactoryLock = BackgroundJob.ClientFactoryLock;
				Func<IBackgroundJobClient> func;
				lock (clientFactoryLock)
				{
					func = BackgroundJob._clientFactory ?? BackgroundJob.DefaultFactory;
				}
				return func;
			}
			set
			{
				object clientFactoryLock = BackgroundJob.ClientFactoryLock;
				lock (clientFactoryLock)
				{
					BackgroundJob._clientFactory = value;
				}
			}
		}

		/// <summary>
		/// Creates a new fire-and-forget job based on a given method call expression.
		/// </summary>
		/// <param name="methodCall">Method call expression that will be marshalled to a server.</param>
		/// <returns>Unique identifier of a background job.</returns>
		///
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="methodCall" /> is <see langword="null" />.
		/// </exception>
		///
		/// <seealso cref="T:Hangfire.States.EnqueuedState" />
		/// <seealso cref="O:Hangfire.IBackgroundJobClient.Enqueue" />
		// Token: 0x060001A6 RID: 422 RVA: 0x000066AC File Offset: 0x000048AC
		public static string Enqueue([NotNull] [InstantHandle] Expression<Action> methodCall)
		{
			return BackgroundJob.ClientFactory().Enqueue(methodCall);
		}

		/// <summary>
		/// Creates a new fire-and-forget job based on a given method call expression.
		/// </summary>
		/// <param name="methodCall">Method call expression that will be marshalled to a server.</param>
		/// <returns>Unique identifier of a background job.</returns>
		///
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="methodCall" /> is <see langword="null" />.
		/// </exception>
		///
		/// <seealso cref="T:Hangfire.States.EnqueuedState" />
		/// <seealso cref="O:Hangfire.IBackgroundJobClient.Enqueue" />
		// Token: 0x060001A7 RID: 423 RVA: 0x000066C0 File Offset: 0x000048C0
		public static string Enqueue([NotNull] [InstantHandle] Expression<Func<Task>> methodCall)
		{
			return BackgroundJob.ClientFactory().Enqueue(methodCall);
		}

		/// <summary>
		/// Creates a new fire-and-forget job based on a given method call expression.
		/// </summary>
		/// <param name="methodCall">Method call expression that will be marshalled to a server.</param>
		/// <returns>Unique identifier of a background job.</returns>
		///
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="methodCall" /> is <see langword="null" />.
		/// </exception>
		///
		/// <seealso cref="T:Hangfire.States.EnqueuedState" />
		/// <seealso cref="O:Hangfire.IBackgroundJobClient.Enqueue" />
		// Token: 0x060001A8 RID: 424 RVA: 0x000066D4 File Offset: 0x000048D4
		public static string Enqueue<T>([NotNull] [InstantHandle] Expression<Action<T>> methodCall)
		{
			return BackgroundJob.ClientFactory().Enqueue<T>(methodCall);
		}

		/// <summary>
		/// Creates a new fire-and-forget job based on a given method call expression.
		/// </summary>
		/// <param name="methodCall">Method call expression that will be marshalled to a server.</param>
		/// <returns>Unique identifier of a background job.</returns>
		///
		/// <exception cref="T:System.ArgumentNullException">
		/// <paramref name="methodCall" /> is <see langword="null" />.
		/// </exception>
		///
		/// <seealso cref="T:Hangfire.States.EnqueuedState" />
		/// <seealso cref="O:Hangfire.IBackgroundJobClient.Enqueue" />
		// Token: 0x060001A9 RID: 425 RVA: 0x000066E8 File Offset: 0x000048E8
		public static string Enqueue<T>([NotNull] [InstantHandle] Expression<Func<T, Task>> methodCall)
		{
			return BackgroundJob.ClientFactory().Enqueue<T>(methodCall);
		}

		/// <summary>
		/// Creates a new background job based on a specified method
		/// call expression and schedules it to be enqueued after a given delay.
		/// </summary>
		///
		/// <param name="methodCall">Instance method call expression that will be marshalled to the Server.</param>
		/// <param name="delay">Delay, after which the job will be enqueued.</param>
		/// <returns>Unique identifier of the created job.</returns>
		// Token: 0x060001AA RID: 426 RVA: 0x000066FC File Offset: 0x000048FC
		public static string Schedule([NotNull] [InstantHandle] Expression<Action> methodCall, TimeSpan delay)
		{
			return BackgroundJob.ClientFactory().Schedule(methodCall, delay);
		}

		/// <summary>
		/// Creates a new background job based on a specified method
		/// call expression and schedules it to be enqueued after a given delay.
		/// </summary>
		///
		/// <param name="methodCall">Instance method call expression that will be marshalled to the Server.</param>
		/// <param name="delay">Delay, after which the job will be enqueued.</param>
		/// <returns>Unique identifier of the created job.</returns>
		// Token: 0x060001AB RID: 427 RVA: 0x00006710 File Offset: 0x00004910
		public static string Schedule([NotNull] [InstantHandle] Expression<Func<Task>> methodCall, TimeSpan delay)
		{
			return BackgroundJob.ClientFactory().Schedule(methodCall, delay);
		}

		/// <summary>
		/// Creates a new background job based on a specified method call expression
		/// and schedules it to be enqueued at the given moment of time.
		/// </summary>
		///
		/// <param name="methodCall">Method call expression that will be marshalled to the Server.</param>
		/// <param name="enqueueAt">The moment of time at which the job will be enqueued.</param>
		/// <returns>Unique identifier of a created job.</returns>
		// Token: 0x060001AC RID: 428 RVA: 0x00006724 File Offset: 0x00004924
		public static string Schedule([NotNull] [InstantHandle] Expression<Action> methodCall, DateTimeOffset enqueueAt)
		{
			return BackgroundJob.ClientFactory().Schedule(methodCall, enqueueAt);
		}

		/// <summary>
		/// Creates a new background job based on a specified method call expression
		/// and schedules it to be enqueued at the given moment of time.
		/// </summary>
		///
		/// <param name="methodCall">Method call expression that will be marshalled to the Server.</param>
		/// <param name="enqueueAt">The moment of time at which the job will be enqueued.</param>
		/// <returns>Unique identifier of a created job.</returns>
		// Token: 0x060001AD RID: 429 RVA: 0x00006738 File Offset: 0x00004938
		public static string Schedule([NotNull] [InstantHandle] Expression<Func<Task>> methodCall, DateTimeOffset enqueueAt)
		{
			return BackgroundJob.ClientFactory().Schedule(methodCall, enqueueAt);
		}

		/// <summary>
		/// Creates a new background job based on a specified instance method
		/// call expression and schedules it to be enqueued after a given delay.
		/// </summary>
		///
		/// <typeparam name="T">Type whose method will be invoked during job processing.</typeparam>
		/// <param name="methodCall">Instance method call expression that will be marshalled to the Server.</param>
		/// <param name="delay">Delay, after which the job will be enqueued.</param>
		/// <returns>Unique identifier of the created job.</returns>
		// Token: 0x060001AE RID: 430 RVA: 0x0000674C File Offset: 0x0000494C
		public static string Schedule<T>([NotNull] [InstantHandle] Expression<Action<T>> methodCall, TimeSpan delay)
		{
			return BackgroundJob.ClientFactory().Schedule<T>(methodCall, delay);
		}

		/// <summary>
		/// Creates a new background job based on a specified instance method
		/// call expression and schedules it to be enqueued after a given delay.
		/// </summary>
		///
		/// <typeparam name="T">Type whose method will be invoked during job processing.</typeparam>
		/// <param name="methodCall">Instance method call expression that will be marshalled to the Server.</param>
		/// <param name="delay">Delay, after which the job will be enqueued.</param>
		/// <returns>Unique identifier of the created job.</returns>
		// Token: 0x060001AF RID: 431 RVA: 0x00006760 File Offset: 0x00004960
		public static string Schedule<T>([NotNull] [InstantHandle] Expression<Func<T, Task>> methodCall, TimeSpan delay)
		{
			return BackgroundJob.ClientFactory().Schedule<T>(methodCall, delay);
		}

		/// <summary>
		/// Creates a new background job based on a specified method call expression
		/// and schedules it to be enqueued at the given moment of time.
		/// </summary>
		///
		/// <typeparam name="T">The type whose method will be invoked during the job processing.</typeparam>
		/// <param name="methodCall">Method call expression that will be marshalled to the Server.</param>
		/// <param name="enqueueAt">The moment of time at which the job will be enqueued.</param>
		/// <returns>Unique identifier of a created job.</returns>
		// Token: 0x060001B0 RID: 432 RVA: 0x00006774 File Offset: 0x00004974
		public static string Schedule<T>([NotNull] [InstantHandle] Expression<Action<T>> methodCall, DateTimeOffset enqueueAt)
		{
			return BackgroundJob.ClientFactory().Schedule<T>(methodCall, enqueueAt);
		}

		/// <summary>
		/// Creates a new background job based on a specified method call expression
		/// and schedules it to be enqueued at the given moment of time.
		/// </summary>
		///
		/// <typeparam name="T">The type whose method will be invoked during the job processing.</typeparam>
		/// <param name="methodCall">Method call expression that will be marshalled to the Server.</param>
		/// <param name="enqueueAt">The moment of time at which the job will be enqueued.</param>
		/// <returns>Unique identifier of a created job.</returns>
		// Token: 0x060001B1 RID: 433 RVA: 0x00006788 File Offset: 0x00004988
		public static string Schedule<T>([NotNull] [InstantHandle] Expression<Func<T, Task>> methodCall, DateTimeOffset enqueueAt)
		{
			return BackgroundJob.ClientFactory().Schedule<T>(methodCall, enqueueAt);
		}

		/// <summary>
		/// Changes state of a job with the specified <paramref name="jobId" />
		/// to the <see cref="T:Hangfire.States.DeletedState" />. 
		/// <seealso cref="M:Hangfire.BackgroundJobClientExtensions.Delete(Hangfire.IBackgroundJobClient,System.String)" />
		/// </summary>
		///
		/// <param name="jobId">An identifier, that will be used to find a job.</param>
		/// <returns>True on a successfull state transition, false otherwise.</returns>
		// Token: 0x060001B2 RID: 434 RVA: 0x0000679C File Offset: 0x0000499C
		public static bool Delete([NotNull] string jobId)
		{
			return BackgroundJob.ClientFactory().Delete(jobId);
		}

		/// <summary>
		/// Changes state of a job with the specified <paramref name="jobId" />
		/// to the <see cref="T:Hangfire.States.DeletedState" />. State change is only performed
		/// if current job state is equal to the <paramref name="fromState" /> value.
		/// <seealso cref="M:Hangfire.BackgroundJobClientExtensions.Delete(Hangfire.IBackgroundJobClient,System.String,System.String)" />
		/// </summary>
		///
		/// <param name="jobId">Identifier of job, whose state is being changed.</param>
		/// <param name="fromState">Current state assertion, or null if unneeded.</param>
		/// <returns>True, if state change succeeded, otherwise false.</returns>
		// Token: 0x060001B3 RID: 435 RVA: 0x000067B0 File Offset: 0x000049B0
		public static bool Delete([NotNull] string jobId, [CanBeNull] string fromState)
		{
			return BackgroundJob.ClientFactory().Delete(jobId, fromState);
		}

		/// <summary>
		/// Changes state of a job with the specified <paramref name="jobId" />
		/// to the <see cref="T:Hangfire.States.EnqueuedState" />.
		/// </summary>
		///
		/// <param name="jobId">Identifier of job, whose state is being changed.</param>
		/// <returns>True, if state change succeeded, otherwise false.</returns>
		// Token: 0x060001B4 RID: 436 RVA: 0x000067C4 File Offset: 0x000049C4
		public static bool Requeue([NotNull] string jobId)
		{
			return BackgroundJob.ClientFactory().Requeue(jobId);
		}

		/// <summary>
		/// Changes state of a job with the specified <paramref name="jobId" />
		/// to the <see cref="T:Hangfire.States.EnqueuedState" />. If <paramref name="fromState" /> value 
		/// is not null, state change will be performed only if the current state name 
		/// of a job equal to the given value.
		/// </summary>
		///
		/// <param name="jobId">Identifier of job, whose state is being changed.</param>
		/// <param name="fromState">Current state assertion, or null if unneeded.</param>
		/// <returns>True, if state change succeeded, otherwise false.</returns>
		// Token: 0x060001B5 RID: 437 RVA: 0x000067D8 File Offset: 0x000049D8
		public static bool Requeue([NotNull] string jobId, [CanBeNull] string fromState)
		{
			return BackgroundJob.ClientFactory().Requeue(jobId, fromState);
		}

		/// <summary>
		/// Creates a new background job that will wait for a successful completion 
		/// of another background job to be enqueued.
		/// </summary>
		/// <param name="parentId">Identifier of a background job to wait completion for.</param>
		/// <param name="methodCall">Method call expression that will be marshalled to a server.</param>
		/// <returns>Unique identifier of a created job.</returns>
		// Token: 0x060001B6 RID: 438 RVA: 0x000067EC File Offset: 0x000049EC
		public static string ContinueWith([NotNull] string parentId, [NotNull] [InstantHandle] Expression<Action> methodCall)
		{
			return BackgroundJob.ClientFactory().ContinueWith(parentId, methodCall);
		}

		/// <summary>
		/// Creates a new background job that will wait for a successful completion 
		/// of another background job to be enqueued.
		/// </summary>
		/// <param name="parentId">Identifier of a background job to wait completion for.</param>
		/// <param name="methodCall">Method call expression that will be marshalled to a server.</param>
		/// <returns>Unique identifier of a created job.</returns>
		// Token: 0x060001B7 RID: 439 RVA: 0x00006800 File Offset: 0x00004A00
		public static string ContinueWith<T>([NotNull] string parentId, [NotNull] [InstantHandle] Expression<Action<T>> methodCall)
		{
			return BackgroundJob.ClientFactory().ContinueWith<T>(parentId, methodCall);
		}

		/// <summary>
		/// Creates a new background job that will wait for another background job to be enqueued.
		/// </summary>
		/// <param name="parentId">Identifier of a background job to wait completion for.</param>
		/// <param name="methodCall">Method call expression that will be marshalled to a server.</param>
		/// <param name="options">Continuation options.</param>
		/// <returns>Unique identifier of a created job.</returns>
		// Token: 0x060001B8 RID: 440 RVA: 0x00006814 File Offset: 0x00004A14
		public static string ContinueWith([NotNull] string parentId, [NotNull] [InstantHandle] Expression<Action> methodCall, JobContinuationOptions options)
		{
			return BackgroundJob.ClientFactory().ContinueWith(parentId, methodCall, options);
		}

		/// <summary>
		/// Creates a new background job that will wait for another background job to be enqueued.
		/// </summary>
		/// <param name="parentId">Identifier of a background job to wait completion for.</param>
		/// <param name="methodCall">Method call expression that will be marshalled to a server.</param>
		/// <param name="options">Continuation options. By default, 
		/// <see cref="F:Hangfire.JobContinuationOptions.OnlyOnSucceededState" /> is used.</param>
		/// <returns>Unique identifier of a created job.</returns>
		// Token: 0x060001B9 RID: 441 RVA: 0x00006828 File Offset: 0x00004A28
		public static string ContinueWith([NotNull] string parentId, [NotNull] [InstantHandle] Expression<Func<Task>> methodCall, JobContinuationOptions options = JobContinuationOptions.OnlyOnSucceededState)
		{
			return BackgroundJob.ClientFactory().ContinueWith(parentId, methodCall, null, options);
		}

		/// <summary>
		/// Creates a new background job that will wait for another background job to be enqueued.
		/// </summary>
		/// <param name="parentId">Identifier of a background job to wait completion for.</param>
		/// <param name="methodCall">Method call expression that will be marshalled to a server.</param>
		/// <param name="options">Continuation options.</param>
		/// <returns>Unique identifier of a created job.</returns>
		// Token: 0x060001BA RID: 442 RVA: 0x00006840 File Offset: 0x00004A40
		public static string ContinueWith<T>([NotNull] string parentId, [NotNull] [InstantHandle] Expression<Action<T>> methodCall, JobContinuationOptions options)
		{
			return BackgroundJob.ClientFactory().ContinueWith<T>(parentId, methodCall, options);
		}

		/// <summary>
		/// Creates a new background job that will wait for another background job to be enqueued.
		/// </summary>
		/// <param name="parentId">Identifier of a background job to wait completion for.</param>
		/// <param name="methodCall">Method call expression that will be marshalled to a server.</param>
		/// <param name="options">Continuation options. By default, 
		/// <see cref="F:Hangfire.JobContinuationOptions.OnlyOnSucceededState" /> is used.</param>
		/// <returns>Unique identifier of a created job.</returns>
		// Token: 0x060001BB RID: 443 RVA: 0x00006854 File Offset: 0x00004A54
		public static string ContinueWith<T>([NotNull] string parentId, [NotNull] [InstantHandle] Expression<Func<T, Task>> methodCall, JobContinuationOptions options = JobContinuationOptions.OnlyOnSucceededState)
		{
			return BackgroundJob.ClientFactory().ContinueWith<T>(parentId, methodCall, null, options);
		}

		/// <exclude />
		// Token: 0x060001BC RID: 444 RVA: 0x0000686C File Offset: 0x00004A6C
		public BackgroundJob([NotNull] string id, [CanBeNull] Job job, DateTime createdAt)
		{
			if (id == null)
			{
				throw new ArgumentNullException("id");
			}
			this.Id = id;
			this.Job = job;
			this.CreatedAt = createdAt;
		}

		/// <exclude />
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001BD RID: 445 RVA: 0x0000689C File Offset: 0x00004A9C
		[NotNull]
		public string Id { get; }

		/// <exclude />
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001BE RID: 446 RVA: 0x000068A4 File Offset: 0x00004AA4
		[CanBeNull]
		public Job Job { get; }

		/// <exclude />
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001BF RID: 447 RVA: 0x000068AC File Offset: 0x00004AAC
		public DateTime CreatedAt { get; }

		// Token: 0x04000071 RID: 113
		private static readonly Lazy<IBackgroundJobClient> CachedClient = new Lazy<IBackgroundJobClient>(() => new BackgroundJobClient());

		// Token: 0x04000072 RID: 114
		private static readonly Func<IBackgroundJobClient> DefaultFactory = () => BackgroundJob.CachedClient.Value;

		// Token: 0x04000073 RID: 115
		private static Func<IBackgroundJobClient> _clientFactory;

		// Token: 0x04000074 RID: 116
		private static readonly object ClientFactoryLock = new object();
	}
}
