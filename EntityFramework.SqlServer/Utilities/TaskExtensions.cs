using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.Data.Entity.SqlServer.Utilities
{
	/// <summary>
	/// Contains extension methods for the <see cref="T:System.Threading.Tasks.Task" /> class.
	/// </summary>
	// Token: 0x02000002 RID: 2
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
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000002D0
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
		// Token: 0x06000002 RID: 2 RVA: 0x000020D8 File Offset: 0x000002D8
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
		// Token: 0x02000003 RID: 3
		[SuppressMessage("Microsoft.Design", "CA1034:NestedTypesShouldNotBeVisible")]
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Awaiter")]
		[SuppressMessage("Microsoft.Performance", "CA1815:OverrideEqualsAndOperatorEqualsOnValueTypes")]
		public struct CultureAwaiter<T> : ICriticalNotifyCompletion, INotifyCompletion
		{
			/// <summary>
			/// Constructs a new instance of the <see cref="T:System.Data.Entity.SqlServer.Utilities.TaskExtensions.CultureAwaiter`1" /> class.
			/// </summary>
			/// <param name="task">The task to be awaited on.</param>
			// Token: 0x06000003 RID: 3 RVA: 0x000020E0 File Offset: 0x000002E0
			public CultureAwaiter(Task<T> task)
			{
				this._task = task;
			}

			/// <summary>Gets an awaiter used to await this <see cref="T:System.Threading.Tasks.Task`1" />.</summary>
			/// <returns>An awaiter instance.</returns>
			/// <remarks>This method is intended for compiler user rather than use directly in code.</remarks>
			// Token: 0x06000004 RID: 4 RVA: 0x000020E9 File Offset: 0x000002E9
			[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Awaiter")]
			[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
			public TaskExtensions.CultureAwaiter<T> GetAwaiter()
			{
				return this;
			}

			/// <summary>
			/// Gets whether this <see cref="T:System.Threading.Tasks.Task">Task</see> has completed.
			/// </summary>
			/// <remarks>
			/// <see cref="P:System.Data.Entity.SqlServer.Utilities.TaskExtensions.CultureAwaiter`1.IsCompleted" /> will return true when the Task is in one of the three
			/// final states: <see cref="F:System.Threading.Tasks.TaskStatus.RanToCompletion">RanToCompletion</see>,
			/// <see cref="F:System.Threading.Tasks.TaskStatus.Faulted">Faulted</see>, or
			/// <see cref="F:System.Threading.Tasks.TaskStatus.Canceled">Canceled</see>.
			/// </remarks>
			// Token: 0x17000001 RID: 1
			// (get) Token: 0x06000005 RID: 5 RVA: 0x000020F1 File Offset: 0x000002F1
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
			// Token: 0x06000006 RID: 6 RVA: 0x00002100 File Offset: 0x00000300
			[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
			public T GetResult()
			{
				return this._task.GetAwaiter().GetResult();
			}

			/// <summary>This method is not implemented and should not be called.</summary>
			/// <param name="continuation">The action to invoke when the await operation completes.</param>
			// Token: 0x06000007 RID: 7 RVA: 0x00002120 File Offset: 0x00000320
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
			// Token: 0x06000008 RID: 8 RVA: 0x000021A8 File Offset: 0x000003A8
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

			// Token: 0x04000001 RID: 1
			private readonly Task<T> _task;
		}

		/// <summary>
		/// Provides an awaitable object that allows for awaits on <see cref="T:System.Threading.Tasks.Task" /> that
		/// preserve the culture.
		/// </summary>
		/// <remarks>This type is intended for compiler use only.</remarks>
		// Token: 0x02000004 RID: 4
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Awaiter")]
		[SuppressMessage("Microsoft.Performance", "CA1815:OverrideEqualsAndOperatorEqualsOnValueTypes")]
		[SuppressMessage("Microsoft.Design", "CA1034:NestedTypesShouldNotBeVisible")]
		public struct CultureAwaiter : ICriticalNotifyCompletion, INotifyCompletion
		{
			/// <summary>
			/// Constructs a new instance of the <see cref="T:System.Data.Entity.SqlServer.Utilities.TaskExtensions.CultureAwaiter" /> class.
			/// </summary>
			/// <param name="task">The task to be awaited on.</param>
			// Token: 0x06000009 RID: 9 RVA: 0x0000220A File Offset: 0x0000040A
			public CultureAwaiter(Task task)
			{
				this._task = task;
			}

			/// <summary>Gets an awaiter used to await this <see cref="T:System.Threading.Tasks.Task" />.</summary>
			/// <returns>An awaiter instance.</returns>
			/// <remarks>This method is intended for compiler user rather than use directly in code.</remarks>
			// Token: 0x0600000A RID: 10 RVA: 0x00002213 File Offset: 0x00000413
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
			/// <see cref="P:System.Data.Entity.SqlServer.Utilities.TaskExtensions.CultureAwaiter.IsCompleted" /> will return true when the Task is in one of the three
			/// final states: <see cref="F:System.Threading.Tasks.TaskStatus.RanToCompletion">RanToCompletion</see>,
			/// <see cref="F:System.Threading.Tasks.TaskStatus.Faulted">Faulted</see>, or
			/// <see cref="F:System.Threading.Tasks.TaskStatus.Canceled">Canceled</see>.
			/// </remarks>
			// Token: 0x17000002 RID: 2
			// (get) Token: 0x0600000B RID: 11 RVA: 0x0000221B File Offset: 0x0000041B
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
			// Token: 0x0600000C RID: 12 RVA: 0x00002228 File Offset: 0x00000428
			public void GetResult()
			{
				this._task.GetAwaiter().GetResult();
			}

			/// <summary>This method is not implemented and should not be called.</summary>
			/// <param name="continuation">The action to invoke when the await operation completes.</param>
			// Token: 0x0600000D RID: 13 RVA: 0x00002248 File Offset: 0x00000448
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
			// Token: 0x0600000E RID: 14 RVA: 0x000022D0 File Offset: 0x000004D0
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

			// Token: 0x04000002 RID: 2
			private readonly Task _task;
		}
	}
}
