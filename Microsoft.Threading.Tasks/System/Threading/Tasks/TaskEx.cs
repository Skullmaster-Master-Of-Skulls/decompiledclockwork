using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using Microsoft.Runtime.CompilerServices;

namespace System.Threading.Tasks
{
	/// <summary>Provides methods for creating and manipulating tasks.</summary>
	// Token: 0x02000010 RID: 16
	public static class TaskEx
	{
		/// <summary>Creates a task that runs the specified action.</summary>
		/// <param name="action">The action to execute asynchronously.</param>
		/// <returns>A task that represents the completion of the action.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="action" /> argument is null.</exception>
		// Token: 0x06000040 RID: 64 RVA: 0x00002983 File Offset: 0x00000B83
		public static Task Run(Action action)
		{
			return TaskEx.Run(action, CancellationToken.None);
		}

		/// <summary>Creates a task that runs the specified action.</summary>
		/// <param name="action">The action to execute.</param>
		/// <param name="cancellationToken">The CancellationToken to use to request cancellation of this task.</param>
		/// <returns>A task that represents the completion of the action.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="action" /> argument is null.</exception>
		// Token: 0x06000041 RID: 65 RVA: 0x00002990 File Offset: 0x00000B90
		public static Task Run(Action action, CancellationToken cancellationToken)
		{
			return Task.Factory.StartNew(action, cancellationToken, TaskCreationOptions.None, TaskScheduler.Default);
		}

		/// <summary>Creates a task that runs the specified function.</summary>
		/// <param name="function">The function to execute asynchronously.</param>
		/// <returns>A task that represents the completion of the action.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="function" /> argument is null.</exception>
		// Token: 0x06000042 RID: 66 RVA: 0x000029A4 File Offset: 0x00000BA4
		public static Task<TResult> Run<TResult>(Func<TResult> function)
		{
			return TaskEx.Run<TResult>(function, CancellationToken.None);
		}

		/// <summary>Creates a task that runs the specified function.</summary>
		/// <param name="function">The action to execute.</param>
		/// <param name="cancellationToken">The CancellationToken to use to cancel the task.</param>
		/// <returns>A task that represents the completion of the action.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="function" /> argument is null.</exception>
		// Token: 0x06000043 RID: 67 RVA: 0x000029B1 File Offset: 0x00000BB1
		public static Task<TResult> Run<TResult>(Func<TResult> function, CancellationToken cancellationToken)
		{
			return Task.Factory.StartNew<TResult>(function, cancellationToken, TaskCreationOptions.None, TaskScheduler.Default);
		}

		/// <summary>Creates a task that runs the specified function.</summary>
		/// <param name="function">The action to execute asynchronously.</param>
		/// <returns>A task that represents the completion of the action.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="function" /> argument is null.</exception>
		// Token: 0x06000044 RID: 68 RVA: 0x000029C5 File Offset: 0x00000BC5
		public static Task Run(Func<Task> function)
		{
			return TaskEx.Run(function, CancellationToken.None);
		}

		/// <summary>Creates a task that runs the specified function.</summary>
		/// <param name="function">The function to execute.</param>
		/// <param name="cancellationToken">The CancellationToken to use to request cancellation of this task.</param>
		/// <returns>A task that represents the completion of the function.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="function" /> argument is null.</exception>
		// Token: 0x06000045 RID: 69 RVA: 0x000029D2 File Offset: 0x00000BD2
		public static Task Run(Func<Task> function, CancellationToken cancellationToken)
		{
			return TaskEx.Run<Task>(function, cancellationToken).Unwrap();
		}

		/// <summary>Creates a task that runs the specified function.</summary>
		/// <param name="function">The function to execute asynchronously.</param>
		/// <returns>A task that represents the completion of the action.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="function" /> argument is null.</exception>
		// Token: 0x06000046 RID: 70 RVA: 0x000029E0 File Offset: 0x00000BE0
		public static Task<TResult> Run<TResult>(Func<Task<TResult>> function)
		{
			return TaskEx.Run<TResult>(function, CancellationToken.None);
		}

		/// <summary>Creates a task that runs the specified function.</summary>
		/// <param name="function">The action to execute.</param>
		/// <param name="cancellationToken">The CancellationToken to use to cancel the task.</param>
		/// <returns>A task that represents the completion of the action.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="function" /> argument is null.</exception>
		// Token: 0x06000047 RID: 71 RVA: 0x000029ED File Offset: 0x00000BED
		public static Task<TResult> Run<TResult>(Func<Task<TResult>> function, CancellationToken cancellationToken)
		{
			return TaskEx.Run<Task<TResult>>(function, cancellationToken).Unwrap<TResult>();
		}

		/// <summary>Starts a Task that will complete after the specified due time.</summary>
		/// <param name="dueTime">The delay in milliseconds before the returned task completes.</param>
		/// <returns>The timed Task.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		/// The <paramref name="dueTime" /> argument must be non-negative or -1 and less than or equal to Int32.MaxValue.
		/// </exception>
		// Token: 0x06000048 RID: 72 RVA: 0x000029FB File Offset: 0x00000BFB
		public static Task Delay(int dueTime)
		{
			return TaskEx.Delay(dueTime, CancellationToken.None);
		}

		/// <summary>Starts a Task that will complete after the specified due time.</summary>
		/// <param name="dueTime">The delay before the returned task completes.</param>
		/// <returns>The timed Task.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		/// The <paramref name="dueTime" /> argument must be non-negative or -1 and less than or equal to Int32.MaxValue.
		/// </exception>
		// Token: 0x06000049 RID: 73 RVA: 0x00002A08 File Offset: 0x00000C08
		public static Task Delay(TimeSpan dueTime)
		{
			return TaskEx.Delay(dueTime, CancellationToken.None);
		}

		/// <summary>Starts a Task that will complete after the specified due time.</summary>
		/// <param name="dueTime">The delay before the returned task completes.</param>
		/// <param name="cancellationToken">A CancellationToken that may be used to cancel the task before the due time occurs.</param>
		/// <returns>The timed Task.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		/// The <paramref name="dueTime" /> argument must be non-negative or -1 and less than or equal to Int32.MaxValue.
		/// </exception>
		// Token: 0x0600004A RID: 74 RVA: 0x00002A18 File Offset: 0x00000C18
		public static Task Delay(TimeSpan dueTime, CancellationToken cancellationToken)
		{
			long num = (long)dueTime.TotalMilliseconds;
			if (num < -1L || num > 2147483647L)
			{
				throw new ArgumentOutOfRangeException("dueTime", "The timeout must be non-negative or -1, and it must be less than or equal to Int32.MaxValue.");
			}
			Contract.EndContractBlock();
			return TaskEx.Delay((int)num, cancellationToken);
		}

		/// <summary>Starts a Task that will complete after the specified due time.</summary>
		/// <param name="dueTime">The delay in milliseconds before the returned task completes.</param>
		/// <param name="cancellationToken">A CancellationToken that may be used to cancel the task before the due time occurs.</param>
		/// <returns>The timed Task.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		/// The <paramref name="dueTime" /> argument must be non-negative or -1 and less than or equal to Int32.MaxValue.
		/// </exception>
		// Token: 0x0600004B RID: 75 RVA: 0x00002AB8 File Offset: 0x00000CB8
		public static Task Delay(int dueTime, CancellationToken cancellationToken)
		{
			if (dueTime < -1)
			{
				throw new ArgumentOutOfRangeException("dueTime", "The timeout must be non-negative or -1, and it must be less than or equal to Int32.MaxValue.");
			}
			Contract.EndContractBlock();
			if (cancellationToken.IsCancellationRequested)
			{
				return new Task(delegate
				{
				}, cancellationToken);
			}
			if (dueTime == 0)
			{
				return TaskEx.s_preCompletedTask;
			}
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			CancellationTokenRegistration ctr = default(CancellationTokenRegistration);
			Timer timer = null;
			timer = new Timer(delegate(object state)
			{
				ctr.Dispose();
				timer.Dispose();
				tcs.TrySetResult(true);
				TimerManager.Remove(timer);
			}, null, -1, -1);
			TimerManager.Add(timer);
			if (cancellationToken.CanBeCanceled)
			{
				ctr = cancellationToken.Register(delegate
				{
					timer.Dispose();
					tcs.TrySetCanceled();
					TimerManager.Remove(timer);
				});
			}
			timer.Change(dueTime, -1);
			return tcs.Task;
		}

		/// <summary>Creates a Task that will complete only when all of the provided collection of Tasks has completed.</summary>
		/// <param name="tasks">The Tasks to monitor for completion.</param>
		/// <returns>A Task that represents the completion of all of the provided tasks.</returns>
		/// <remarks>
		/// If any of the provided Tasks faults, the returned Task will also fault, and its Exception will contain information
		/// about all of the faulted tasks.  If no Tasks fault but one or more Tasks is canceled, the returned
		/// Task will also be canceled.
		/// </remarks>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="tasks" /> argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="tasks" /> argument contains a null reference.</exception>
		// Token: 0x0600004C RID: 76 RVA: 0x00002B9F File Offset: 0x00000D9F
		public static Task WhenAll(params Task[] tasks)
		{
			return TaskEx.WhenAll((IEnumerable<Task>)tasks);
		}

		/// <summary>Creates a Task that will complete only when all of the provided collection of Tasks has completed.</summary>
		/// <param name="tasks">The Tasks to monitor for completion.</param>
		/// <returns>A Task that represents the completion of all of the provided tasks.</returns>
		/// <remarks>
		/// If any of the provided Tasks faults, the returned Task will also fault, and its Exception will contain information
		/// about all of the faulted tasks.  If no Tasks fault but one or more Tasks is canceled, the returned
		/// Task will also be canceled.
		/// </remarks>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="tasks" /> argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="tasks" /> argument contains a null reference.</exception>
		// Token: 0x0600004D RID: 77 RVA: 0x00002BAC File Offset: 0x00000DAC
		public static Task<TResult[]> WhenAll<TResult>(params Task<TResult>[] tasks)
		{
			return TaskEx.WhenAll<TResult>((IEnumerable<Task<TResult>>)tasks);
		}

		/// <summary>Creates a Task that will complete only when all of the provided collection of Tasks has completed.</summary>
		/// <param name="tasks">The Tasks to monitor for completion.</param>
		/// <returns>A Task that represents the completion of all of the provided tasks.</returns>
		/// <remarks>
		/// If any of the provided Tasks faults, the returned Task will also fault, and its Exception will contain information
		/// about all of the faulted tasks.  If no Tasks fault but one or more Tasks is canceled, the returned
		/// Task will also be canceled.
		/// </remarks>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="tasks" /> argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="tasks" /> argument contains a null reference.</exception>
		// Token: 0x0600004E RID: 78 RVA: 0x00002BC3 File Offset: 0x00000DC3
		public static Task WhenAll(IEnumerable<Task> tasks)
		{
			return TaskEx.WhenAllCore<object>(tasks, delegate(Task[] completedTasks, TaskCompletionSource<object> tcs)
			{
				tcs.TrySetResult(null);
			});
		}

		/// <summary>Creates a Task that will complete only when all of the provided collection of Tasks has completed.</summary>
		/// <param name="tasks">The Tasks to monitor for completion.</param>
		/// <returns>A Task that represents the completion of all of the provided tasks.</returns>
		/// <remarks>
		/// If any of the provided Tasks faults, the returned Task will also fault, and its Exception will contain information
		/// about all of the faulted tasks.  If no Tasks fault but one or more Tasks is canceled, the returned
		/// Task will also be canceled.
		/// </remarks>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="tasks" /> argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="tasks" /> argument contains a null reference.</exception>
		// Token: 0x0600004F RID: 79 RVA: 0x00002C15 File Offset: 0x00000E15
		public static Task<TResult[]> WhenAll<TResult>(IEnumerable<Task<TResult>> tasks)
		{
			return TaskEx.WhenAllCore<TResult[]>(Enumerable.Cast<Task>(tasks), delegate(Task[] completedTasks, TaskCompletionSource<TResult[]> tcs)
			{
				tcs.TrySetResult(Enumerable.ToArray<TResult>(Enumerable.Select<Task, TResult>(completedTasks, (Task t) => ((Task<TResult>)t).Result)));
			});
		}

		/// <summary>Creates a Task that will complete only when all of the provided collection of Tasks has completed.</summary>
		/// <param name="tasks">The Tasks to monitor for completion.</param>
		/// <param name="setResultAction">
		/// A callback invoked when all of the tasks complete successfully in the RanToCompletion state.
		/// This callback is responsible for storing the results into the TaskCompletionSource.
		/// </param>
		/// <returns>A Task that represents the completion of all of the provided tasks.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="tasks" /> argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="tasks" /> argument contains a null reference.</exception>
		// Token: 0x06000050 RID: 80 RVA: 0x00002CC0 File Offset: 0x00000EC0
		private static Task<TResult> WhenAllCore<TResult>(IEnumerable<Task> tasks, Action<Task[], TaskCompletionSource<TResult>> setResultAction)
		{
			if (tasks == null)
			{
				throw new ArgumentNullException("tasks");
			}
			Contract.EndContractBlock();
			Contract.Assert(setResultAction != null, null);
			TaskCompletionSource<TResult> tcs = new TaskCompletionSource<TResult>();
			Task[] array = (tasks as Task[]) ?? Enumerable.ToArray<Task>(tasks);
			if (array.Length == 0)
			{
				setResultAction.Invoke(array, tcs);
			}
			else
			{
				Task.Factory.ContinueWhenAll(array, delegate(Task[] completedTasks)
				{
					List<Exception> list = null;
					bool flag = false;
					foreach (Task task in completedTasks)
					{
						if (task.IsFaulted)
						{
							TaskEx.AddPotentiallyUnwrappedExceptions(ref list, task.Exception);
						}
						else if (task.IsCanceled)
						{
							flag = true;
						}
					}
					if (list != null && list.Count > 0)
					{
						tcs.TrySetException(list);
						return;
					}
					if (flag)
					{
						tcs.TrySetCanceled();
						return;
					}
					setResultAction.Invoke(completedTasks, tcs);
				}, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
			}
			return tcs.Task;
		}

		/// <summary>Creates a Task that will complete when any of the tasks in the provided collection completes.</summary>
		/// <param name="tasks">The Tasks to be monitored.</param>
		/// <returns>
		/// A Task that represents the completion of any of the provided Tasks.  The completed Task is this Task's result.
		/// </returns>
		/// <remarks>Any Tasks that fault will need to have their exceptions observed elsewhere.</remarks>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="tasks" /> argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="tasks" /> argument contains a null reference.</exception>
		// Token: 0x06000051 RID: 81 RVA: 0x00002D6D File Offset: 0x00000F6D
		public static Task<Task> WhenAny(params Task[] tasks)
		{
			return TaskEx.WhenAny((IEnumerable<Task>)tasks);
		}

		/// <summary>Creates a Task that will complete when any of the tasks in the provided collection completes.</summary>
		/// <param name="tasks">The Tasks to be monitored.</param>
		/// <returns>
		/// A Task that represents the completion of any of the provided Tasks.  The completed Task is this Task's result.
		/// </returns>
		/// <remarks>Any Tasks that fault will need to have their exceptions observed elsewhere.</remarks>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="tasks" /> argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="tasks" /> argument contains a null reference.</exception>
		// Token: 0x06000052 RID: 82 RVA: 0x00002D90 File Offset: 0x00000F90
		public static Task<Task> WhenAny(IEnumerable<Task> tasks)
		{
			if (tasks == null)
			{
				throw new ArgumentNullException("tasks");
			}
			Contract.EndContractBlock();
			TaskCompletionSource<Task> tcs = new TaskCompletionSource<Task>();
			Task.Factory.ContinueWhenAny<bool>((tasks as Task[]) ?? Enumerable.ToArray<Task>(tasks), (Task completed) => tcs.TrySetResult(completed), CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
			return tcs.Task;
		}

		/// <summary>Creates a Task that will complete when any of the tasks in the provided collection completes.</summary>
		/// <param name="tasks">The Tasks to be monitored.</param>
		/// <returns>
		/// A Task that represents the completion of any of the provided Tasks.  The completed Task is this Task's result.
		/// </returns>
		/// <remarks>Any Tasks that fault will need to have their exceptions observed elsewhere.</remarks>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="tasks" /> argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="tasks" /> argument contains a null reference.</exception>
		// Token: 0x06000053 RID: 83 RVA: 0x00002E02 File Offset: 0x00001002
		public static Task<Task<TResult>> WhenAny<TResult>(params Task<TResult>[] tasks)
		{
			return TaskEx.WhenAny<TResult>((IEnumerable<Task<TResult>>)tasks);
		}

		/// <summary>Creates a Task that will complete when any of the tasks in the provided collection completes.</summary>
		/// <param name="tasks">The Tasks to be monitored.</param>
		/// <returns>
		/// A Task that represents the completion of any of the provided Tasks.  The completed Task is this Task's result.
		/// </returns>
		/// <remarks>Any Tasks that fault will need to have their exceptions observed elsewhere.</remarks>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="tasks" /> argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="tasks" /> argument contains a null reference.</exception>
		// Token: 0x06000054 RID: 84 RVA: 0x00002E28 File Offset: 0x00001028
		public static Task<Task<TResult>> WhenAny<TResult>(IEnumerable<Task<TResult>> tasks)
		{
			if (tasks == null)
			{
				throw new ArgumentNullException("tasks");
			}
			Contract.EndContractBlock();
			TaskCompletionSource<Task<TResult>> tcs = new TaskCompletionSource<Task<TResult>>();
			Task.Factory.ContinueWhenAny<TResult, bool>((tasks as Task<TResult>[]) ?? Enumerable.ToArray<Task<TResult>>(tasks), (Task<TResult> completed) => tcs.TrySetResult(completed), CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
			return tcs.Task;
		}

		/// <summary>Creates an already completed <see cref="T:System.Threading.Tasks.Task`1" /> from the specified result.</summary>
		/// <param name="result">The result from which to create the completed task.</param>
		/// <returns>The completed task.</returns>
		// Token: 0x06000055 RID: 85 RVA: 0x00002E9C File Offset: 0x0000109C
		public static Task<TResult> FromResult<TResult>(TResult result)
		{
			TaskCompletionSource<TResult> taskCompletionSource = new TaskCompletionSource<TResult>(result);
			taskCompletionSource.TrySetResult(result);
			return taskCompletionSource.Task;
		}

		/// <summary>Creates an awaitable that asynchronously yields back to the current context when awaited.</summary>
		/// <returns>
		/// A context that, when awaited, will asynchronously transition back into the current context.
		/// If SynchronizationContext.Current is non-null, that is treated as the current context.
		/// Otherwise, TaskScheduler.Current is treated as the current context.
		/// </returns>
		// Token: 0x06000056 RID: 86 RVA: 0x00002EC4 File Offset: 0x000010C4
		public static YieldAwaitable Yield()
		{
			return default(YieldAwaitable);
		}

		/// <summary>Adds the target exception to the list, initializing the list if it's null.</summary>
		/// <param name="targetList">The list to which to add the exception and initialize if the list is null.</param>
		/// <param name="exception">The exception to add, and unwrap if it's an aggregate.</param>
		// Token: 0x06000057 RID: 87 RVA: 0x00002EDC File Offset: 0x000010DC
		private static void AddPotentiallyUnwrappedExceptions(ref List<Exception> targetList, Exception exception)
		{
			AggregateException ex = exception as AggregateException;
			Contract.Assert(exception != null, null);
			Contract.Assert(ex == null || ex.InnerExceptions.Count > 0, null);
			if (targetList == null)
			{
				targetList = new List<Exception>();
			}
			if (ex != null)
			{
				targetList.Add((ex.InnerExceptions.Count == 1) ? exception.InnerException : exception);
				return;
			}
			targetList.Add(exception);
		}

		// Token: 0x04000014 RID: 20
		private const string ArgumentOutOfRange_TimeoutNonNegativeOrMinusOne = "The timeout must be non-negative or -1, and it must be less than or equal to Int32.MaxValue.";

		/// <summary>An already completed task.</summary>
		// Token: 0x04000015 RID: 21
		private static Task s_preCompletedTask = TaskEx.FromResult<bool>(false);
	}
}
