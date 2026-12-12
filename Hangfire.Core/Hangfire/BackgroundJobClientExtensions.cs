using System;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Hangfire.Annotations;
using Hangfire.Common;
using Hangfire.States;

namespace Hangfire
{
	/// <summary>
	/// Provides extension methods for the <see cref="T:Hangfire.IBackgroundJobClient" />
	/// interface to simplify the creation of fire-and-forget jobs, delayed 
	/// jobs, continuations and other background jobs in well-known states.
	/// Also allows to re-queue and delete existing background jobs.
	/// </summary>
	// Token: 0x0200002C RID: 44
	public static class BackgroundJobClientExtensions
	{
		/// <summary>
		/// Creates a background job based on a specified lambda expression 
		/// and places it into its actual queue. 
		/// Please, see the <see cref="T:Hangfire.QueueAttribute" /> to learn how to 
		/// place the job on a non-default queue.
		/// </summary>
		///
		/// <param name="client">A job client instance.</param>
		/// <param name="methodCall">Static method call expression that will be marshalled to the Server.</param>
		/// <returns>Unique identifier of the created job.</returns>
		// Token: 0x0600014E RID: 334 RVA: 0x00005B70 File Offset: 0x00003D70
		public static string Enqueue([NotNull] this IBackgroundJobClient client, [NotNull] [InstantHandle] Expression<Action> methodCall)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.Create(methodCall, new EnqueuedState());
		}

		/// <summary>
		/// Creates a background job based on a specified lambda expression 
		/// and places it into its actual queue. 
		/// Please, see the <see cref="T:Hangfire.QueueAttribute" /> to learn how to 
		/// place the job on a non-default queue.
		/// </summary>
		///
		/// <param name="client">A job client instance.</param>
		/// <param name="methodCall">Static method call expression that will be marshalled to the Server.</param>
		/// <returns>Unique identifier of the created job.</returns>
		// Token: 0x0600014F RID: 335 RVA: 0x00005B90 File Offset: 0x00003D90
		public static string Enqueue([NotNull] this IBackgroundJobClient client, [NotNull] [InstantHandle] Expression<Func<Task>> methodCall)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.Create(methodCall, new EnqueuedState());
		}

		/// <summary>
		/// Creates a background job based on a specified lambda expression 
		/// and places it into its actual queue. 
		/// Please, see the <see cref="T:Hangfire.QueueAttribute" /> to learn how to 
		/// place the job on a non-default queue.
		/// </summary>
		///
		/// <typeparam name="T">Type whose method will be invoked during job processing.</typeparam>
		/// <param name="client">A job client instance.</param>
		/// <param name="methodCall">Instance method call expression that will be marshalled to the Server.</param>
		/// <returns>Unique identifier of the created job.</returns>
		// Token: 0x06000150 RID: 336 RVA: 0x00005BB0 File Offset: 0x00003DB0
		public static string Enqueue<T>([NotNull] this IBackgroundJobClient client, [NotNull] [InstantHandle] Expression<Action<T>> methodCall)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.Create<T>(methodCall, new EnqueuedState());
		}

		/// <summary>
		/// Creates a background job based on a specified lambda expression 
		/// and places it into its actual queue. 
		/// Please, see the <see cref="T:Hangfire.QueueAttribute" /> to learn how to 
		/// place the job on a non-default queue.
		/// </summary>
		///
		/// <typeparam name="T">Type whose method will be invoked during job processing.</typeparam>
		/// <param name="client">A job client instance.</param>
		/// <param name="methodCall">Instance method call expression that will be marshalled to the Server.</param>
		/// <returns>Unique identifier of the created job.</returns>
		// Token: 0x06000151 RID: 337 RVA: 0x00005BD0 File Offset: 0x00003DD0
		public static string Enqueue<T>([NotNull] this IBackgroundJobClient client, [NotNull] [InstantHandle] Expression<Func<T, Task>> methodCall)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.Create<T>(methodCall, new EnqueuedState());
		}

		/// <summary>
		/// Creates a new background job based on a specified lambda expression 
		/// and schedules it to be enqueued after a given delay.
		/// </summary>
		/// <param name="client">A job client instance.</param>
		/// <param name="methodCall">Instance method call expression that will be marshalled to the Server.</param>
		/// <param name="delay">Delay, after which the job will be enqueued.</param>
		/// <returns>Unique identifier of the created job.</returns>
		// Token: 0x06000152 RID: 338 RVA: 0x00005BF0 File Offset: 0x00003DF0
		public static string Schedule([NotNull] this IBackgroundJobClient client, [NotNull] [InstantHandle] Expression<Action> methodCall, TimeSpan delay)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.Create(methodCall, new ScheduledState(delay));
		}

		/// <summary>
		/// Creates a new background job based on a specified lambda expression 
		/// and schedules it to be enqueued after a given delay.
		/// </summary>
		/// <param name="client">A job client instance.</param>
		/// <param name="methodCall">Instance method call expression that will be marshalled to the Server.</param>
		/// <param name="delay">Delay, after which the job will be enqueued.</param>
		/// <returns>Unique identifier of the created job.</returns>
		// Token: 0x06000153 RID: 339 RVA: 0x00005C10 File Offset: 0x00003E10
		public static string Schedule([NotNull] this IBackgroundJobClient client, [NotNull] [InstantHandle] Expression<Func<Task>> methodCall, TimeSpan delay)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.Create(methodCall, new ScheduledState(delay));
		}

		/// <summary>
		/// Creates a new background job based on a specified lambda expression
		/// and schedules it to be enqueued at the specified moment of time.
		/// </summary>
		/// <param name="client">A job client instance.</param>
		/// <param name="methodCall">Method call expression that will be marshalled to the Server.</param>
		/// <param name="enqueueAt">Moment of time at which the job will be enqueued.</param>
		/// <returns>Unique identifier or a created job.</returns>
		// Token: 0x06000154 RID: 340 RVA: 0x00005C30 File Offset: 0x00003E30
		public static string Schedule([NotNull] this IBackgroundJobClient client, [NotNull] [InstantHandle] Expression<Action> methodCall, DateTimeOffset enqueueAt)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.Create(methodCall, new ScheduledState(enqueueAt.UtcDateTime));
		}

		/// <summary>
		/// Creates a new background job based on a specified lambda expression
		/// and schedules it to be enqueued at the specified moment of time.
		/// </summary>
		/// <param name="client">A job client instance.</param>
		/// <param name="methodCall">Method call expression that will be marshalled to the Server.</param>
		/// <param name="enqueueAt">Moment of time at which the job will be enqueued.</param>
		/// <returns>Unique identifier or a created job.</returns>
		// Token: 0x06000155 RID: 341 RVA: 0x00005C58 File Offset: 0x00003E58
		public static string Schedule([NotNull] this IBackgroundJobClient client, [NotNull] [InstantHandle] Expression<Func<Task>> methodCall, DateTimeOffset enqueueAt)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.Create(methodCall, new ScheduledState(enqueueAt.UtcDateTime));
		}

		/// <summary>
		/// Creates a new background job based on a specified instance method
		/// call expression and schedules it to be enqueued after a given delay.
		/// </summary>
		///
		/// <typeparam name="T">Type whose method will be invoked during job processing.</typeparam>
		/// <param name="client">A job client instance.</param>
		/// <param name="methodCall">Instance method call expression that will be marshalled to the Server.</param>
		/// <param name="delay">Delay, after which the job will be enqueued.</param>
		/// <returns>Unique identifier of the created job.</returns>
		// Token: 0x06000156 RID: 342 RVA: 0x00005C80 File Offset: 0x00003E80
		public static string Schedule<T>([NotNull] this IBackgroundJobClient client, [NotNull] [InstantHandle] Expression<Action<T>> methodCall, TimeSpan delay)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.Create<T>(methodCall, new ScheduledState(delay));
		}

		/// <summary>
		/// Creates a new background job based on a specified instance method
		/// call expression and schedules it to be enqueued after a given delay.
		/// </summary>
		///
		/// <typeparam name="T">Type whose method will be invoked during job processing.</typeparam>
		/// <param name="client">A job client instance.</param>
		/// <param name="methodCall">Instance method call expression that will be marshalled to the Server.</param>
		/// <param name="delay">Delay, after which the job will be enqueued.</param>
		/// <returns>Unique identifier of the created job.</returns>
		// Token: 0x06000157 RID: 343 RVA: 0x00005CA0 File Offset: 0x00003EA0
		public static string Schedule<T>([NotNull] this IBackgroundJobClient client, [NotNull] [InstantHandle] Expression<Func<T, Task>> methodCall, TimeSpan delay)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.Create<T>(methodCall, new ScheduledState(delay));
		}

		/// <summary>
		/// Creates a new background job based on a specified lambda expression and schedules
		/// it to be enqueued at the specified moment.
		/// </summary>
		/// <typeparam name="T">Type whose method will be invoked during job processing.</typeparam>
		/// <param name="client">A job client instance.</param>
		/// <param name="methodCall">Method call expression that will be marshalled to the Server.</param>
		/// <param name="enqueueAt">Moment at which the job will be enqueued.</param>
		/// <returns>Unique identifier of a created job.</returns>
		// Token: 0x06000158 RID: 344 RVA: 0x00005CC0 File Offset: 0x00003EC0
		public static string Schedule<T>([NotNull] this IBackgroundJobClient client, [NotNull] [InstantHandle] Expression<Action<T>> methodCall, DateTimeOffset enqueueAt)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.Create<T>(methodCall, new ScheduledState(enqueueAt.UtcDateTime));
		}

		/// <summary>
		/// Creates a new background job based on a specified lambda expression and schedules
		/// it to be enqueued at the specified moment.
		/// </summary>
		/// <typeparam name="T">Type whose method will be invoked during job processing.</typeparam>
		/// <param name="client">A job client instance.</param>
		/// <param name="methodCall">Method call expression that will be marshalled to the Server.</param>
		/// <param name="enqueueAt">Moment at which the job will be enqueued.</param>
		/// <returns>Unique identifier of a created job.</returns>
		// Token: 0x06000159 RID: 345 RVA: 0x00005CE8 File Offset: 0x00003EE8
		public static string Schedule<T>([NotNull] this IBackgroundJobClient client, [NotNull] [InstantHandle] Expression<Func<T, Task>> methodCall, DateTimeOffset enqueueAt)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.Create<T>(methodCall, new ScheduledState(enqueueAt.UtcDateTime));
		}

		/// <summary>
		/// Creates a new background job based on a specified lambda expression in a given state.
		/// </summary>
		/// <param name="client">A job client instance.</param>
		/// <param name="methodCall">Static method call expression that will be marshalled to the Server.</param>
		/// <param name="state">Initial state of a job.</param>
		/// <returns>Unique identifier of the created job.</returns>
		// Token: 0x0600015A RID: 346 RVA: 0x00005D10 File Offset: 0x00003F10
		public static string Create([NotNull] this IBackgroundJobClient client, [NotNull] [InstantHandle] Expression<Action> methodCall, [NotNull] IState state)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.Create(Job.FromExpression(methodCall), state);
		}

		/// <summary>
		/// Creates a new background job based on a specified lambda expression in a given state.
		/// </summary>
		/// <param name="client">A job client instance.</param>
		/// <param name="methodCall">Static method call expression that will be marshalled to the Server.</param>
		/// <param name="state">Initial state of a job.</param>
		/// <returns>Unique identifier of the created job.</returns>
		// Token: 0x0600015B RID: 347 RVA: 0x00005D30 File Offset: 0x00003F30
		public static string Create([NotNull] this IBackgroundJobClient client, [NotNull] [InstantHandle] Expression<Func<Task>> methodCall, [NotNull] IState state)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.Create(Job.FromExpression(methodCall), state);
		}

		/// <summary>
		/// Creates a new background job based on a specified instance method in a given state.
		/// </summary> 
		/// <typeparam name="T">Type whose method will be invoked during job processing.</typeparam>
		/// <param name="client">A job client instance.</param>
		/// <param name="methodCall">Instance method call expression that will be marshalled to the Server.</param>
		/// <param name="state">Initial state of a job.</param>
		/// <returns>Unique identifier of the created job.</returns>
		// Token: 0x0600015C RID: 348 RVA: 0x00005D50 File Offset: 0x00003F50
		public static string Create<T>([NotNull] this IBackgroundJobClient client, [NotNull] [InstantHandle] Expression<Action<T>> methodCall, [NotNull] IState state)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.Create(Job.FromExpression<T>(methodCall), state);
		}

		/// <summary>
		/// Creates a new background job based on a specified instance method in a given state.
		/// </summary>
		///
		/// <typeparam name="T">Type whose method will be invoked during job processing.</typeparam>
		/// <param name="client">A job client instance.</param>
		/// <param name="methodCall">Instance method call expression that will be marshalled to the Server.</param>
		/// <param name="state">Initial state of a job.</param>
		/// <returns>Unique identifier of the created job.</returns>
		// Token: 0x0600015D RID: 349 RVA: 0x00005D70 File Offset: 0x00003F70
		public static string Create<T>([NotNull] this IBackgroundJobClient client, [NotNull] [InstantHandle] Expression<Func<T, Task>> methodCall, [NotNull] IState state)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.Create(Job.FromExpression<T>(methodCall), state);
		}

		/// <summary>
		/// Changes state of a job with the given <paramref name="jobId" /> to
		/// the specified one. 
		/// </summary>
		///
		/// <param name="client">An instance of <see cref="T:Hangfire.IBackgroundJobClient" /> implementation.</param>
		/// <param name="jobId">A job, whose state is being changed.</param>
		/// <param name="state">New state for a job.</param>
		/// <returns>True, if state change succeeded, otherwise false.</returns>
		// Token: 0x0600015E RID: 350 RVA: 0x00005D90 File Offset: 0x00003F90
		public static bool ChangeState([NotNull] this IBackgroundJobClient client, [NotNull] string jobId, [NotNull] IState state)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			return client.ChangeState(jobId, state, null);
		}

		/// <summary>
		/// Changes state of a job with the specified <paramref name="jobId" />
		/// to the <see cref="T:Hangfire.States.DeletedState" />.
		/// </summary>
		///
		/// <remarks>
		/// The job is not actually being deleted, this method changes only
		/// its state.
		///
		/// This operation does not provides guarantee that the job will not be 
		/// performed. If you deleting a job that is performing right now, it 
		/// will be performed anyway, despite of this call.
		///
		/// The method returns result of a state transition. It can be false
		/// if a job was expired, its method does not exist or there was an
		/// exception during the state change process.
		/// </remarks>
		///
		/// <param name="client">An instance of <see cref="T:Hangfire.IBackgroundJobClient" /> implementation.</param>
		/// <param name="jobId">Identifier of job, whose state is being changed.</param>
		/// <returns>True, if state change succeeded, otherwise false.</returns>
		// Token: 0x0600015F RID: 351 RVA: 0x00005DAC File Offset: 0x00003FAC
		public static bool Delete([NotNull] this IBackgroundJobClient client, [NotNull] string jobId)
		{
			return client.Delete(jobId, null);
		}

		/// <summary>
		/// Changes state of a job with the specified <paramref name="jobId" />
		/// to the <see cref="T:Hangfire.States.DeletedState" />. If <paramref name="fromState" /> value 
		/// is not null, state change will be performed only if the current state name 
		/// of a job equal to the given value.
		/// </summary>
		///
		/// <remarks>
		/// The job is not actually being deleted, this method changes only
		/// its state.
		///
		/// This operation does not provides guarantee that the job will not be 
		/// performed. If you deleting a job that is performing right now, it 
		/// will be performed anyway, despite of this call.
		///
		/// The method returns result of a state transition. It can be false
		/// if a job was expired, its method does not exist or there was an
		/// exception during the state change process.
		/// </remarks>
		///
		/// <param name="client">An instance of <see cref="T:Hangfire.IBackgroundJobClient" /> implementation.</param>
		/// <param name="jobId">Identifier of job, whose state is being changed.</param>
		/// <param name="fromState">Current state assertion, or null if unneeded.</param>
		/// <returns>True, if state change succeeded, otherwise false.</returns>
		// Token: 0x06000160 RID: 352 RVA: 0x00005DB8 File Offset: 0x00003FB8
		public static bool Delete([NotNull] this IBackgroundJobClient client, [NotNull] string jobId, [CanBeNull] string fromState)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			DeletedState deletedState = new DeletedState();
			return client.ChangeState(jobId, deletedState, fromState);
		}

		/// <summary>
		/// Changes state of a job with the specified <paramref name="jobId" />
		/// to the <see cref="T:Hangfire.States.EnqueuedState" />.
		/// </summary>
		///
		/// <param name="client">An instance of <see cref="T:Hangfire.IBackgroundJobClient" /> implementation.</param>
		/// <param name="jobId">Identifier of job, whose state is being changed.</param>
		/// <returns>True, if state change succeeded, otherwise false.</returns>
		// Token: 0x06000161 RID: 353 RVA: 0x00005DEC File Offset: 0x00003FEC
		public static bool Requeue([NotNull] this IBackgroundJobClient client, [NotNull] string jobId)
		{
			return client.Requeue(jobId, null);
		}

		/// <summary>
		/// Changes state of a job with the specified <paramref name="jobId" />
		/// to the <see cref="T:Hangfire.States.EnqueuedState" />. If <paramref name="fromState" /> value 
		/// is not null, state change will be performed only if the current state name 
		/// of a job equal to the given value.
		/// </summary>
		///
		/// <param name="client">An instance of <see cref="T:Hangfire.IBackgroundJobClient" /> implementation.</param>
		/// <param name="jobId">Identifier of job, whose state is being changed.</param>
		/// <param name="fromState">Current state assertion, or null if unneeded.</param>
		/// <returns>True, if state change succeeded, otherwise false.</returns>
		// Token: 0x06000162 RID: 354 RVA: 0x00005DF8 File Offset: 0x00003FF8
		public static bool Requeue([NotNull] this IBackgroundJobClient client, [NotNull] string jobId, [CanBeNull] string fromState)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			EnqueuedState enqueuedState = new EnqueuedState();
			return client.ChangeState(jobId, enqueuedState, fromState);
		}

		/// <summary>
		/// Creates a new background job that will wait for a successful completion 
		/// of another background job to be triggered in the <see cref="T:Hangfire.States.EnqueuedState" />.
		/// </summary>
		/// <param name="client">A job client instance.</param>
		/// <param name="parentId">Identifier of a background job to wait completion for.</param>
		/// <param name="methodCall">Method call expression that will be marshalled to a server.</param>
		/// <returns>Unique identifier of a created job.</returns>
		// Token: 0x06000163 RID: 355 RVA: 0x00005E2C File Offset: 0x0000402C
		public static string ContinueWith([NotNull] this IBackgroundJobClient client, [NotNull] string parentId, [NotNull] [InstantHandle] Expression<Action> methodCall)
		{
			return client.ContinueWith(parentId, methodCall, new EnqueuedState());
		}

		/// <summary>
		/// Creates a new background job that will wait for a successful completion 
		/// of another background job to be triggered in the <see cref="T:Hangfire.States.EnqueuedState" />.
		/// </summary>
		/// <param name="client">A job client instance.</param>
		/// <param name="parentId">Identifier of a background job to wait completion for.</param>
		/// <param name="methodCall">Method call expression that will be marshalled to a server.</param>
		/// <returns>Unique identifier of a created job.</returns>
		// Token: 0x06000164 RID: 356 RVA: 0x00005E3C File Offset: 0x0000403C
		public static string ContinueWith<T>([NotNull] this IBackgroundJobClient client, [NotNull] string parentId, [NotNull] [InstantHandle] Expression<Action<T>> methodCall)
		{
			return client.ContinueWith<T>(parentId, methodCall, new EnqueuedState());
		}

		/// <summary>
		/// Creates a new background job that will wait for a successful completion 
		/// of another background job to be triggered.
		/// </summary>
		/// <param name="client">A job client instance.</param>
		/// <param name="parentId">Identifier of a background job to wait completion for.</param>
		/// <param name="methodCall">Method call expression that will be marshalled to a server.</param>
		/// <param name="nextState">Next state for a job, when continuation is triggered. 
		/// If null, then <see cref="T:Hangfire.States.EnqueuedState" /> is used.</param>
		/// <returns>Unique identifier of a created job.</returns>
		// Token: 0x06000165 RID: 357 RVA: 0x00005E4C File Offset: 0x0000404C
		public static string ContinueWith([NotNull] this IBackgroundJobClient client, [NotNull] string parentId, [NotNull] [InstantHandle] Expression<Action> methodCall, [NotNull] IState nextState)
		{
			return client.ContinueWith(parentId, methodCall, nextState, JobContinuationOptions.OnlyOnSucceededState);
		}

		/// <summary>
		/// Creates a new background job that will wait for a successful completion
		/// of another background job to be triggered.
		/// </summary>
		/// <param name="client">A job client instance.</param>
		/// <param name="parentId">Identifier of a background job to wait completion for.</param>
		/// <param name="methodCall">Method call expression that will be marshalled to a server.</param>
		/// <param name="nextState">Next state for a job, when continuation is triggered. 
		/// If null, then <see cref="T:Hangfire.States.EnqueuedState" /> is used.</param>
		/// <returns>Unique identifier of a created job.</returns>
		// Token: 0x06000166 RID: 358 RVA: 0x00005E58 File Offset: 0x00004058
		public static string ContinueWith<T>([NotNull] this IBackgroundJobClient client, [NotNull] string parentId, [NotNull] [InstantHandle] Expression<Action<T>> methodCall, [NotNull] IState nextState)
		{
			return client.ContinueWith<T>(parentId, methodCall, nextState, JobContinuationOptions.OnlyOnSucceededState);
		}

		/// <summary>
		/// Creates a new background job that will wait for another background job to be triggered
		/// in the <see cref="T:Hangfire.States.EnqueuedState" />.
		/// </summary>
		/// <param name="client">A job client instance.</param>
		/// <param name="parentId">Identifier of a background job to wait completion for.</param>
		/// <param name="methodCall">Method call expression that will be marshalled to a server.</param>
		/// <param name="options">Continuation options.</param>
		/// <returns>Unique identifier of a created job.</returns>
		// Token: 0x06000167 RID: 359 RVA: 0x00005E64 File Offset: 0x00004064
		public static string ContinueWith([NotNull] this IBackgroundJobClient client, [NotNull] string parentId, [NotNull] [InstantHandle] Expression<Action> methodCall, JobContinuationOptions options)
		{
			return client.ContinueWith(parentId, methodCall, new EnqueuedState(), options);
		}

		/// <summary>
		/// Creates a new background job that will wait for another background job to be triggered
		/// in the <see cref="T:Hangfire.States.EnqueuedState" />.
		/// </summary>
		/// <param name="client">A job client instance.</param>
		/// <param name="parentId">Identifier of a background job to wait completion for.</param>
		/// <param name="methodCall">Method call expression that will be marshalled to a server.</param> 
		/// <param name="options">Continuation options.</param>
		/// <returns>Unique identifier of a created job.</returns>
		// Token: 0x06000168 RID: 360 RVA: 0x00005E74 File Offset: 0x00004074
		public static string ContinueWith<T>([NotNull] this IBackgroundJobClient client, [NotNull] string parentId, [NotNull] [InstantHandle] Expression<Action<T>> methodCall, JobContinuationOptions options)
		{
			return client.ContinueWith<T>(parentId, methodCall, new EnqueuedState(), options);
		}

		/// <summary>
		/// Creates a new background job that will wait for another background job to be triggered.
		/// </summary>
		/// <param name="client">A job client instance.</param>
		/// <param name="parentId">Identifier of a background job to wait completion for.</param>
		/// <param name="methodCall">Method call expression that will be marshalled to a server.</param>
		/// <param name="nextState">Next state for a job, when continuation is triggered.</param>
		/// <param name="options">Continuation options.</param>
		/// <returns>Unique identifier of a created job.</returns>
		// Token: 0x06000169 RID: 361 RVA: 0x00005E84 File Offset: 0x00004084
		public static string ContinueWith([NotNull] this IBackgroundJobClient client, [NotNull] string parentId, [InstantHandle] Expression<Action> methodCall, [NotNull] IState nextState, JobContinuationOptions options)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			AwaitingState awaitingState = new AwaitingState(parentId, nextState, options);
			return client.Create(Job.FromExpression(methodCall), awaitingState);
		}

		/// <summary>
		/// Creates a new background job that will wait for another background job to be triggered.
		/// </summary>
		/// <param name="client">A job client instance.</param>
		/// <param name="parentId">Identifier of a background job to wait completion for.</param>
		/// <param name="methodCall">Method call expression that will be marshalled to a server.</param>
		/// <param name="nextState">Next state for a job, when continuation is triggered. 
		/// If null, then <see cref="T:Hangfire.States.EnqueuedState" /> is used.</param>
		/// <param name="options">Continuation options. By default, 
		/// <see cref="F:Hangfire.JobContinuationOptions.OnlyOnSucceededState" /> is used.</param>
		/// <returns>Unique identifier of a created job.</returns>
		// Token: 0x0600016A RID: 362 RVA: 0x00005EC0 File Offset: 0x000040C0
		public static string ContinueWith([NotNull] this IBackgroundJobClient client, [NotNull] string parentId, [InstantHandle] Expression<Func<Task>> methodCall, [CanBeNull] IState nextState = null, JobContinuationOptions options = JobContinuationOptions.OnlyOnSucceededState)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			AwaitingState awaitingState = new AwaitingState(parentId, nextState ?? new EnqueuedState(), options);
			return client.Create(Job.FromExpression(methodCall), awaitingState);
		}

		/// <summary>
		/// Creates a new background job that will wait for another background job to be triggered.
		/// </summary>
		/// <param name="client">A job client instance.</param>
		/// <param name="parentId">Identifier of a background job to wait completion for.</param>
		/// <param name="methodCall">Method call expression that will be marshalled to a server.</param>
		/// <param name="nextState">Next state for a job, when continuation is triggered.</param>
		/// <param name="options">Continuation options.</param>
		/// <returns>Unique identifier of a created job.</returns>
		// Token: 0x0600016B RID: 363 RVA: 0x00005F08 File Offset: 0x00004108
		public static string ContinueWith<T>([NotNull] this IBackgroundJobClient client, [NotNull] string parentId, [NotNull] [InstantHandle] Expression<Action<T>> methodCall, [NotNull] IState nextState, JobContinuationOptions options)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			AwaitingState awaitingState = new AwaitingState(parentId, nextState, options);
			return client.Create(Job.FromExpression<T>(methodCall), awaitingState);
		}

		/// <summary>
		/// Creates a new background job that will wait for another background job to be triggered.
		/// </summary>
		/// <param name="client">A job client instance.</param>
		/// <param name="parentId">Identifier of a background job to wait completion for.</param>
		/// <param name="methodCall">Method call expression that will be marshalled to a server.</param>
		/// <param name="nextState">Next state for a job, when continuation is triggered. 
		/// If null, then <see cref="T:Hangfire.States.EnqueuedState" /> is used.</param>
		/// <param name="options">Continuation options. By default, 
		/// <see cref="F:Hangfire.JobContinuationOptions.OnlyOnSucceededState" /> is used.</param>
		/// <returns>Unique identifier of a created job.</returns>
		// Token: 0x0600016C RID: 364 RVA: 0x00005F44 File Offset: 0x00004144
		public static string ContinueWith<T>([NotNull] this IBackgroundJobClient client, [NotNull] string parentId, [NotNull] [InstantHandle] Expression<Func<T, Task>> methodCall, [CanBeNull] IState nextState = null, JobContinuationOptions options = JobContinuationOptions.OnlyOnSucceededState)
		{
			if (client == null)
			{
				throw new ArgumentNullException("client");
			}
			AwaitingState awaitingState = new AwaitingState(parentId, nextState ?? new EnqueuedState(), options);
			return client.Create(Job.FromExpression<T>(methodCall), awaitingState);
		}
	}
}
