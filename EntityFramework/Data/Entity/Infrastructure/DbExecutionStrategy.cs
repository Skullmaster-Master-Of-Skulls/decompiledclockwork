using System;
using System.Collections.Generic;
using System.Data.Entity.Core;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;

namespace System.Data.Entity.Infrastructure
{
	/// <summary>
	/// Provides the base implementation of the retry mechanism for unreliable operations and transient conditions that uses
	/// exponentially increasing delays between retries.
	/// </summary>
	/// <remarks>
	/// A new instance will be created each time an operation is executed.
	/// The following formula is used to calculate the delay after <c>retryCount</c> number of attempts:
	/// <code>min(random(1, 1.1) * (2 ^ retryCount - 1), maxDelay)</code>
	/// The <c>retryCount</c> starts at 0.
	/// The random factor distributes uniformly the retry attempts from multiple simultaneous operations failing simultaneously.
	/// </remarks>
	// Token: 0x02000287 RID: 647
	public abstract class DbExecutionStrategy : IDbExecutionStrategy
	{
		/// <summary>
		/// Creates a new instance of <see cref="T:System.Data.Entity.Infrastructure.DbExecutionStrategy" />.
		/// </summary>
		/// <remarks>
		/// The default retry limit is 5, which means that the total amount of time spent between retries is 26 seconds plus the random factor.
		/// </remarks>
		// Token: 0x060016B1 RID: 5809 RVA: 0x0006EE9D File Offset: 0x0006D09D
		protected DbExecutionStrategy()
			: this(5, DbExecutionStrategy.DefaultMaxDelay)
		{
		}

		/// <summary>
		/// Creates a new instance of <see cref="T:System.Data.Entity.Infrastructure.DbExecutionStrategy" /> with the specified limits for number of retries and the delay between retries.
		/// </summary>
		/// <param name="maxRetryCount"> The maximum number of retry attempts. </param>
		/// <param name="maxDelay"> The maximum delay in milliseconds between retries. </param>
		// Token: 0x060016B2 RID: 5810 RVA: 0x0006EEAC File Offset: 0x0006D0AC
		protected DbExecutionStrategy(int maxRetryCount, TimeSpan maxDelay)
		{
			if (maxRetryCount < 0)
			{
				throw new ArgumentOutOfRangeException("maxRetryCount");
			}
			if (maxDelay.TotalMilliseconds < 0.0)
			{
				throw new ArgumentOutOfRangeException("maxDelay");
			}
			this._maxRetryCount = maxRetryCount;
			this._maxDelay = maxDelay;
		}

		/// <summary>
		/// Returns <c>true</c> to indicate that <see cref="T:System.Data.Entity.Infrastructure.DbExecutionStrategy" /> might retry the execution after a failure.
		/// </summary>
		// Token: 0x17000293 RID: 659
		// (get) Token: 0x060016B3 RID: 5811 RVA: 0x0006EF0F File Offset: 0x0006D10F
		public bool RetriesOnFailure
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Repetitively executes the specified operation while it satisfies the current retry policy.
		/// </summary>
		/// <param name="operation">A delegate representing an executable operation that doesn't return any results.</param>
		/// <exception cref="T:System.Data.Entity.Infrastructure.RetryLimitExceededException">if the retry delay strategy determines the operation shouldn't be retried anymore</exception>
		/// <exception cref="T:System.InvalidOperationException">if an existing transaction is detected and the execution strategy doesn't support it</exception>
		/// <exception cref="T:System.InvalidOperationException">if this instance was already used to execute an operation</exception>
		// Token: 0x060016B4 RID: 5812 RVA: 0x0006EF28 File Offset: 0x0006D128
		public void Execute(Action operation)
		{
			Check.NotNull<Action>(operation, "operation");
			this.Execute<object>(delegate
			{
				operation();
				return null;
			});
		}

		/// <summary>
		/// Repetitively executes the specified operation while it satisfies the current retry policy.
		/// </summary>
		/// <typeparam name="TResult">The type of result expected from the executable operation.</typeparam>
		/// <param name="operation">
		/// A delegate representing an executable operation that returns the result of type <typeparamref name="TResult" />.
		/// </param>
		/// <returns>The result from the operation.</returns>
		/// <exception cref="T:System.Data.Entity.Infrastructure.RetryLimitExceededException">if the retry delay strategy determines the operation shouldn't be retried anymore</exception>
		/// <exception cref="T:System.InvalidOperationException">if an existing transaction is detected and the execution strategy doesn't support it</exception>
		/// <exception cref="T:System.InvalidOperationException">if this instance was already used to execute an operation</exception>
		// Token: 0x060016B5 RID: 5813 RVA: 0x0006EF68 File Offset: 0x0006D168
		public TResult Execute<TResult>(Func<TResult> operation)
		{
			Check.NotNull<Func<TResult>>(operation, "operation");
			this.EnsurePreexecutionState();
			TimeSpan? nextDelay;
			for (;;)
			{
				try
				{
					return operation();
				}
				catch (Exception ex)
				{
					if (!DbExecutionStrategy.UnwrapAndHandleException<bool>(ex, new Func<Exception, bool>(this.ShouldRetryOn)))
					{
						throw;
					}
					nextDelay = this.GetNextDelay(ex);
					if (nextDelay == null)
					{
						throw new RetryLimitExceededException(Strings.ExecutionStrategy_RetryLimitExceeded(this._maxRetryCount, base.GetType().Name), ex);
					}
				}
				if (nextDelay < TimeSpan.Zero)
				{
					break;
				}
				Thread.Sleep(nextDelay.Value);
			}
			throw new InvalidOperationException(Strings.ExecutionStrategy_NegativeDelay(nextDelay));
		}

		/// <summary>
		/// Repetitively executes the specified asynchronous operation while it satisfies the current retry policy.
		/// </summary>
		/// <param name="operation">A function that returns a started task.</param>
		/// <param name="cancellationToken">
		/// A cancellation token used to cancel the retry operation, but not operations that are already in flight
		/// or that already completed successfully.
		/// </param>
		/// <returns>
		/// A task that will run to completion if the original task completes successfully (either the
		/// first time or after retrying transient failures). If the task fails with a non-transient error or
		/// the retry limit is reached, the returned task will become faulted and the exception must be observed.
		/// </returns>
		/// <exception cref="T:System.Data.Entity.Infrastructure.RetryLimitExceededException">if the retry delay strategy determines the operation shouldn't be retried anymore</exception>
		/// <exception cref="T:System.InvalidOperationException">if an existing transaction is detected and the execution strategy doesn't support it</exception>
		/// <exception cref="T:System.InvalidOperationException">if this instance was already used to execute an operation</exception>
		// Token: 0x060016B6 RID: 5814 RVA: 0x0006F16C File Offset: 0x0006D36C
		public Task ExecuteAsync(Func<Task> operation, CancellationToken cancellationToken)
		{
			Check.NotNull<Func<Task>>(operation, "operation");
			this.EnsurePreexecutionState();
			cancellationToken.ThrowIfCancellationRequested();
			return this.ProtectedExecuteAsync<bool>(async delegate
			{
				await operation().WithCurrentCulture();
				return true;
			}, cancellationToken);
		}

		/// <summary>
		/// Repeatedly executes the specified asynchronous operation while it satisfies the current retry policy.
		/// </summary>
		/// <typeparam name="TResult">
		/// The result type of the <see cref="T:System.Threading.Tasks.Task`1" /> returned by <paramref name="operation" />.
		/// </typeparam>
		/// <param name="operation">
		/// A function that returns a started task of type <typeparamref name="TResult" />.
		/// </param>
		/// <param name="cancellationToken">
		/// A cancellation token used to cancel the retry operation, but not operations that are already in flight
		/// or that already completed successfully.
		/// </param>
		/// <returns>
		/// A task that will run to completion if the original task completes successfully (either the
		/// first time or after retrying transient failures). If the task fails with a non-transient error or
		/// the retry limit is reached, the returned task will become faulted and the exception must be observed.
		/// </returns>
		/// <exception cref="T:System.Data.Entity.Infrastructure.RetryLimitExceededException">if the retry delay strategy determines the operation shouldn't be retried anymore</exception>
		/// <exception cref="T:System.InvalidOperationException">if an existing transaction is detected and the execution strategy doesn't support it</exception>
		/// <exception cref="T:System.InvalidOperationException">if this instance was already used to execute an operation</exception>
		// Token: 0x060016B7 RID: 5815 RVA: 0x0006F1B7 File Offset: 0x0006D3B7
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		public Task<TResult> ExecuteAsync<TResult>(Func<Task<TResult>> operation, CancellationToken cancellationToken)
		{
			Check.NotNull<Func<Task<TResult>>>(operation, "operation");
			this.EnsurePreexecutionState();
			cancellationToken.ThrowIfCancellationRequested();
			return this.ProtectedExecuteAsync<TResult>(operation, cancellationToken);
		}

		// Token: 0x060016B8 RID: 5816 RVA: 0x0006F428 File Offset: 0x0006D628
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
		private async Task<TResult> ProtectedExecuteAsync<TResult>(Func<Task<TResult>> operation, CancellationToken cancellationToken)
		{
			TimeSpan? delay;
			for (;;)
			{
				try
				{
					return await operation().WithCurrentCulture<TResult>();
				}
				catch (Exception ex)
				{
					if (!DbExecutionStrategy.UnwrapAndHandleException<bool>(ex, new Func<Exception, bool>(this.ShouldRetryOn)))
					{
						throw;
					}
					delay = this.GetNextDelay(ex);
					if (delay == null)
					{
						throw new RetryLimitExceededException(Strings.ExecutionStrategy_RetryLimitExceeded(this._maxRetryCount, base.GetType().Name), ex);
					}
				}
				if (delay < TimeSpan.Zero)
				{
					break;
				}
				await Task.Delay(delay.Value, cancellationToken).WithCurrentCulture();
			}
			throw new InvalidOperationException(Strings.ExecutionStrategy_NegativeDelay(delay));
		}

		// Token: 0x060016B9 RID: 5817 RVA: 0x0006F47E File Offset: 0x0006D67E
		private void EnsurePreexecutionState()
		{
			if (Transaction.Current != null)
			{
				throw new InvalidOperationException(Strings.ExecutionStrategy_ExistingTransaction(base.GetType().Name));
			}
			this._exceptionsEncountered.Clear();
		}

		/// <summary>
		/// Determines whether the operation should be retried and the delay before the next attempt.
		/// </summary>
		/// <param name="lastException">The exception thrown during the last execution attempt.</param>
		/// <returns>
		/// Returns the delay indicating how long to wait for before the next execution attempt if the operation should be retried;
		/// <c>null</c> otherwise
		/// </returns>
		// Token: 0x060016BA RID: 5818 RVA: 0x0006F4B0 File Offset: 0x0006D6B0
		protected internal virtual TimeSpan? GetNextDelay(Exception lastException)
		{
			this._exceptionsEncountered.Add(lastException);
			int num = this._exceptionsEncountered.Count - 1;
			if (num < this._maxRetryCount)
			{
				double num2 = (Math.Pow(2.0, (double)num) - 1.0) * (1.0 + this._random.NextDouble() * 0.10000000000000009);
				double num3 = Math.Min(DbExecutionStrategy.DefaultCoefficient.TotalMilliseconds * num2, this._maxDelay.TotalMilliseconds);
				return new TimeSpan?(TimeSpan.FromMilliseconds(num3));
			}
			return null;
		}

		/// <summary>
		/// Recursively gets InnerException from <paramref name="exception" /> as long as it's an
		/// <see cref="T:System.Data.Entity.Core.EntityException" />, <see cref="T:System.Data.Entity.Infrastructure.DbUpdateException" /> or <see cref="T:System.Data.Entity.Core.UpdateException" />
		/// and passes it to <paramref name="exceptionHandler" />
		/// </summary>
		/// <typeparam name="T">The type of the unwrapped exception.</typeparam>
		/// <param name="exception"> The exception to be unwrapped. </param>
		/// <param name="exceptionHandler"> A delegate that will be called with the unwrapped exception. </param>
		/// <returns>
		/// The result from <paramref name="exceptionHandler" />.
		/// </returns>
		// Token: 0x060016BB RID: 5819 RVA: 0x0006F558 File Offset: 0x0006D758
		public static T UnwrapAndHandleException<T>(Exception exception, Func<Exception, T> exceptionHandler)
		{
			EntityException ex = exception as EntityException;
			if (ex != null)
			{
				return DbExecutionStrategy.UnwrapAndHandleException<T>(ex.InnerException, exceptionHandler);
			}
			DbUpdateException ex2 = exception as DbUpdateException;
			if (ex2 != null)
			{
				return DbExecutionStrategy.UnwrapAndHandleException<T>(ex2.InnerException, exceptionHandler);
			}
			UpdateException ex3 = exception as UpdateException;
			if (ex3 != null)
			{
				return DbExecutionStrategy.UnwrapAndHandleException<T>(ex3.InnerException, exceptionHandler);
			}
			return exceptionHandler(exception);
		}

		/// <summary>
		/// Determines whether the specified exception represents a transient failure that can be compensated by a retry.
		/// </summary>
		/// <param name="exception">The exception object to be verified.</param>
		/// <returns>
		/// <c>true</c> if the specified exception is considered as transient, otherwise <c>false</c>.
		/// </returns>
		// Token: 0x060016BC RID: 5820
		protected internal abstract bool ShouldRetryOn(Exception exception);

		// Token: 0x04000810 RID: 2064
		private const int DefaultMaxRetryCount = 5;

		// Token: 0x04000811 RID: 2065
		private const double DefaultRandomFactor = 1.1;

		// Token: 0x04000812 RID: 2066
		private const double DefaultExponentialBase = 2.0;

		// Token: 0x04000813 RID: 2067
		private readonly List<Exception> _exceptionsEncountered = new List<Exception>();

		// Token: 0x04000814 RID: 2068
		private readonly Random _random = new Random();

		// Token: 0x04000815 RID: 2069
		private readonly int _maxRetryCount;

		// Token: 0x04000816 RID: 2070
		private readonly TimeSpan _maxDelay;

		// Token: 0x04000817 RID: 2071
		private static readonly TimeSpan DefaultCoefficient = TimeSpan.FromSeconds(1.0);

		// Token: 0x04000818 RID: 2072
		private static readonly TimeSpan DefaultMaxDelay = TimeSpan.FromSeconds(30.0);
	}
}
