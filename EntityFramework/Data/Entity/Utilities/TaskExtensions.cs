using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.Data.Entity.Utilities
{
	/// <summary>
	/// Contains extension methods for the <see cref="T:System.Threading.Tasks.Task" /> class.
	/// </summary>
	// Token: 0x020006EB RID: 1771
	public static class TaskExtensions
	{
		/// <summary>
		/// Configures an awaiter used to await this <see cref="T:System.Threading.Tasks.Task`1" /> to avoid
		/// marshalling the continuation
		/// back to the original context, but preserve the current culture and UI culture.
		/// </summary>
		/// <typeparam name="T">
		/// The type of the result produced by the associated <see cref="T:System.Threading.Tasks.Task`1" />.
		/// </typeparam>
		/// <param name="task">The task to be awaited on.</param>
		/// <returns>An object used to await this task.</returns>
		// Token: 0x06004719 RID: 18201 RVA: 0x00150A6C File Offset: 0x0014EC6C
		public static TaskExtensions.CultureAwaiter<T> WithCurrentCulture<T>(this Task<T> task)
		{
			return new TaskExtensions.CultureAwaiter<T>(task);
		}

		/// <summary>
		/// Configures an awaiter used to await this <see cref="T:System.Threading.Tasks.Task" /> to avoid
		/// marshalling the continuation
		/// back to the original context, but preserve the current culture and UI culture.
		/// </summary>
		/// <param name="task">The task to be awaited on.</param>
		/// <returns>An object used to await this task.</returns>
		// Token: 0x0600471A RID: 18202 RVA: 0x00150A74 File Offset: 0x0014EC74
		public static TaskExtensions.CultureAwaiter WithCurrentCulture(this Task task)
		{
			return new TaskExtensions.CultureAwaiter(task);
		}

		/// <summary>
		/// Provides an awaitable object that allows for awaits on <see cref="T:System.Threading.Tasks.Task`1" /> that
		/// preserve the culture.
		/// </summary>
		/// <typeparam name="T">
		/// The type of the result produced by the associated <see cref="T:System.Threading.Tasks.Task`1" />.
		/// </typeparam>
		/// <remarks>This type is intended for compiler use only.</remarks>
		// Token: 0x020006EC RID: 1772
		[SuppressMessage("Microsoft.Design", "CA1034:NestedTypesShouldNotBeVisible")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Awaiter")]
		[SuppressMessage("Microsoft.Performance", "CA1815:OverrideEqualsAndOperatorEqualsOnValueTypes")]
		public struct CultureAwaiter<T> : ICriticalNotifyCompletion, INotifyCompletion
		{
			/// <summary>
			/// Constructs a new instance of the <see cref="T:System.Data.Entity.Utilities.TaskExtensions.CultureAwaiter`1" /> class.
			/// </summary>
			/// <param name="task">The task to be awaited on.</param>
			// Token: 0x0600471B RID: 18203 RVA: 0x00150A7C File Offset: 0x0014EC7C
			public CultureAwaiter(Task<T> task)
			{
				this._task = task;
			}

			/// <summary>Gets an awaiter used to await this <see cref="T:System.Threading.Tasks.Task`1" />.</summary>
			/// <returns>An awaiter instance.</returns>
			/// <remarks>This method is intended for compiler user rather than use directly in code.</remarks>
			// Token: 0x0600471C RID: 18204 RVA: 0x00150A85 File Offset: 0x0014EC85
			[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
			[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Awaiter")]
			public TaskExtensions.CultureAwaiter<T> GetAwaiter()
			{
				return this;
			}

			/// <summary>
			/// Gets whether this <see cref="T:System.Threading.Tasks.Task">Task</see> has completed.
			/// </summary>
			/// <remarks>
			/// <see cref="P:System.Data.Entity.Utilities.TaskExtensions.CultureAwaiter`1.IsCompleted" /> will return true when the Task is in one of the three
			/// final states: <see cref="F:System.Threading.Tasks.TaskStatus.RanToCompletion">RanToCompletion</see>,
			/// <see cref="F:System.Threading.Tasks.TaskStatus.Faulted">Faulted</see>, or
			/// <see cref="F:System.Threading.Tasks.TaskStatus.Canceled">Canceled</see>.
			/// </remarks>
			// Token: 0x17000A99 RID: 2713
			// (get) Token: 0x0600471D RID: 18205 RVA: 0x00150A8D File Offset: 0x0014EC8D
			public bool IsCompleted
			{
				get
				{
					return this._task.IsCompleted;
				}
			}

			/// <summary>Ends the await on the completed <see cref="T:System.Threading.Tasks.Task`1" />.</summary>
			/// <returns>The result of the completed <see cref="T:System.Threading.Tasks.Task`1" />.</returns>
			/// <exception cref="T:System.NullReferenceException">The awaiter was not properly initialized.</exception>
			/// <exception cref="T:System.Threading.Tasks.TaskCanceledException">The task was canceled.</exception>
			/// <exception cref="T:System.Exception">The task completed in a Faulted state.</exception>
			// Token: 0x0600471E RID: 18206 RVA: 0x00150A9C File Offset: 0x0014EC9C
			[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
			public T GetResult()
			{
				return this._task.GetAwaiter().GetResult();
			}

			/// <summary>This method is not implemented and should not be called.</summary>
			/// <param name="continuation">The action to invoke when the await operation completes.</param>
			// Token: 0x0600471F RID: 18207 RVA: 0x00150ABC File Offset: 0x0014ECBC
			public void OnCompleted(Action continuation)
			{
				throw new NotImplementedException();
			}

			/// <summary>
			/// Schedules the continuation onto the <see cref="T:System.Threading.Tasks.Task`1" /> associated with this
			/// <see cref="T:System.Runtime.CompilerServices.TaskAwaiter`1" />.
			/// </summary>
			/// <param name="continuation">The action to invoke when the await operation completes.</param>
			/// <exception cref="T:System.ArgumentNullException">
			/// The <paramref name="continuation" /> argument is null
			/// (Nothing in Visual Basic).
			/// </exception>
			/// <exception cref="T:System.InvalidOperationException">The awaiter was not properly initialized.</exception>
			/// <remarks>This method is intended for compiler user rather than use directly in code.</remarks>
			// Token: 0x06004720 RID: 18208 RVA: 0x00150B44 File Offset: 0x0014ED44
			public void UnsafeOnCompleted(Action continuation)
			{
				CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
				CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
				this._task.ConfigureAwait(false).GetAwaiter().UnsafeOnCompleted(delegate
				{
					CultureInfo currentCulture2 = Thread.CurrentThread.CurrentCulture;
					CultureInfo currentUICulture2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentCulture = currentCulture;
					Thread.CurrentThread.CurrentUICulture = currentUICulture;
					try
					{
						continuation();
					}
					finally
					{
						Thread.CurrentThread.CurrentCulture = currentCulture2;
						Thread.CurrentThread.CurrentUICulture = currentUICulture2;
					}
				});
			}

			// Token: 0x04001A18 RID: 6680
			private readonly Task<T> _task;
		}

		/// <summary>
		/// Provides an awaitable object that allows for awaits on <see cref="T:System.Threading.Tasks.Task" /> that
		/// preserve the culture.
		/// </summary>
		/// <remarks>This type is intended for compiler use only.</remarks>
		// Token: 0x020006ED RID: 1773
		[SuppressMessage("Microsoft.Performance", "CA1815:OverrideEqualsAndOperatorEqualsOnValueTypes")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Awaiter")]
		[SuppressMessage("Microsoft.Design", "CA1034:NestedTypesShouldNotBeVisible")]
		public struct CultureAwaiter : ICriticalNotifyCompletion, INotifyCompletion
		{
			/// <summary>
			/// Constructs a new instance of the <see cref="T:System.Data.Entity.Utilities.TaskExtensions.CultureAwaiter" /> class.
			/// </summary>
			/// <param name="task">The task to be awaited on.</param>
			// Token: 0x06004721 RID: 18209 RVA: 0x00150BA6 File Offset: 0x0014EDA6
			public CultureAwaiter(Task task)
			{
				this._task = task;
			}

			/// <summary>Gets an awaiter used to await this <see cref="T:System.Threading.Tasks.Task" />.</summary>
			/// <returns>An awaiter instance.</returns>
			/// <remarks>This method is intended for compiler user rather than use directly in code.</remarks>
			// Token: 0x06004722 RID: 18210 RVA: 0x00150BAF File Offset: 0x0014EDAF
			[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Awaiter")]
			[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
			public TaskExtensions.CultureAwaiter GetAwaiter()
			{
				return this;
			}

			/// <summary>
			/// Gets whether this <see cref="T:System.Threading.Tasks.Task">Task</see> has completed.
			/// </summary>
			/// <remarks>
			/// <see cref="P:System.Data.Entity.Utilities.TaskExtensions.CultureAwaiter.IsCompleted" /> will return true when the Task is in one of the three
			/// final states: <see cref="F:System.Threading.Tasks.TaskStatus.RanToCompletion">RanToCompletion</see>,
			/// <see cref="F:System.Threading.Tasks.TaskStatus.Faulted">Faulted</see>, or
			/// <see cref="F:System.Threading.Tasks.TaskStatus.Canceled">Canceled</see>.
			/// </remarks>
			// Token: 0x17000A9A RID: 2714
			// (get) Token: 0x06004723 RID: 18211 RVA: 0x00150BB7 File Offset: 0x0014EDB7
			public bool IsCompleted
			{
				get
				{
					return this._task.IsCompleted;
				}
			}

			/// <summary>Ends the await on the completed <see cref="T:System.Threading.Tasks.Task" />.</summary>
			/// <exception cref="T:System.NullReferenceException">The awaiter was not properly initialized.</exception>
			/// <exception cref="T:System.Threading.Tasks.TaskCanceledException">The task was canceled.</exception>
			/// <exception cref="T:System.Exception">The task completed in a Faulted state.</exception>
			// Token: 0x06004724 RID: 18212 RVA: 0x00150BC4 File Offset: 0x0014EDC4
			public void GetResult()
			{
				this._task.GetAwaiter().GetResult();
			}

			/// <summary>This method is not implemented and should not be called.</summary>
			/// <param name="continuation">The action to invoke when the await operation completes.</param>
			// Token: 0x06004725 RID: 18213 RVA: 0x00150BE4 File Offset: 0x0014EDE4
			public void OnCompleted(Action continuation)
			{
				throw new NotImplementedException();
			}

			/// <summary>
			/// Schedules the continuation onto the <see cref="T:System.Threading.Tasks.Task" /> associated with this
			/// <see cref="T:System.Runtime.CompilerServices.TaskAwaiter" />.
			/// </summary>
			/// <param name="continuation">The action to invoke when the await operation completes.</param>
			/// <exception cref="T:System.ArgumentNullException">
			/// The <paramref name="continuation" /> argument is null
			/// (Nothing in Visual Basic).
			/// </exception>
			/// <exception cref="T:System.InvalidOperationException">The awaiter was not properly initialized.</exception>
			/// <remarks>This method is intended for compiler user rather than use directly in code.</remarks>
			// Token: 0x06004726 RID: 18214 RVA: 0x00150C6C File Offset: 0x0014EE6C
			public void UnsafeOnCompleted(Action continuation)
			{
				CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
				CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
				this._task.ConfigureAwait(false).GetAwaiter().UnsafeOnCompleted(delegate
				{
					CultureInfo currentCulture2 = Thread.CurrentThread.CurrentCulture;
					CultureInfo currentUICulture2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentCulture = currentCulture;
					Thread.CurrentThread.CurrentUICulture = currentUICulture;
					try
					{
						continuation();
					}
					finally
					{
						Thread.CurrentThread.CurrentCulture = currentCulture2;
						Thread.CurrentThread.CurrentUICulture = currentUICulture2;
					}
				});
			}

			// Token: 0x04001A19 RID: 6681
			private readonly Task _task;
		}
	}
}
