using System;
using System.Diagnostics.Contracts;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Runtime.CompilerServices;

/// <summary>
///     Provides extension methods for threading-related types.
/// </summary>
// Token: 0x02000002 RID: 2
public static class AwaitExtensions
{
	/// <summary>Cancels the <see cref="T:System.Threading.CancellationTokenSource" /> after the specified duration.</summary>
	/// <param name="source">The CancellationTokenSource.</param>
	/// <param name="dueTime">The due time in milliseconds for the source to be canceled.</param>
	// Token: 0x06000001 RID: 1 RVA: 0x0000211C File Offset: 0x0000031C
	public static void CancelAfter(this CancellationTokenSource source, int dueTime)
	{
		if (source == null)
		{
			throw new NullReferenceException();
		}
		if (dueTime < -1)
		{
			throw new ArgumentOutOfRangeException("dueTime");
		}
		Contract.EndContractBlock();
		Timer timer = null;
		timer = new Timer(delegate(object state)
		{
			timer.Dispose();
			TimerManager.Remove(timer);
			try
			{
				source.Cancel();
			}
			catch (ObjectDisposedException)
			{
			}
		}, null, -1, -1);
		TimerManager.Add(timer);
		timer.Change(dueTime, -1);
	}

	/// <summary>Cancels the <see cref="T:System.Threading.CancellationTokenSource" /> after the specified duration.</summary>
	/// <param name="source">The CancellationTokenSource.</param>
	/// <param name="dueTime">The due time for the source to be canceled.</param>
	// Token: 0x06000002 RID: 2 RVA: 0x00002194 File Offset: 0x00000394
	public static void CancelAfter(this CancellationTokenSource source, TimeSpan dueTime)
	{
		long num = (long)dueTime.TotalMilliseconds;
		if (num < -1L || num > 2147483647L)
		{
			throw new ArgumentOutOfRangeException("dueTime");
		}
		source.CancelAfter((int)num);
	}

	/// <summary>Gets an awaiter used to await this <see cref="T:System.Threading.Tasks.Task" />.</summary>
	/// <param name="task">The task to await.</param>
	/// <returns>An awaiter instance.</returns>
	// Token: 0x06000003 RID: 3 RVA: 0x000021CB File Offset: 0x000003CB
	public static TaskAwaiter GetAwaiter(this Task task)
	{
		if (task == null)
		{
			throw new ArgumentNullException("task");
		}
		return new TaskAwaiter(task);
	}

	/// <summary>Gets an awaiter used to await this <see cref="T:System.Threading.Tasks.Task" />.</summary>
	/// <typeparam name="TResult">Specifies the type of data returned by the task.</typeparam>
	/// <param name="task">The task to await.</param>
	/// <returns>An awaiter instance.</returns>
	// Token: 0x06000004 RID: 4 RVA: 0x000021E1 File Offset: 0x000003E1
	public static TaskAwaiter<TResult> GetAwaiter<TResult>(this Task<TResult> task)
	{
		if (task == null)
		{
			throw new ArgumentNullException("task");
		}
		return new TaskAwaiter<TResult>(task);
	}

	/// <summary>Creates and configures an awaitable object for awaiting the specified task.</summary>
	/// <param name="task">The task to be awaited.</param>
	/// <param name="continueOnCapturedContext">
	/// true to automatic marshag back to the original call site's current SynchronizationContext
	/// or TaskScheduler; otherwise, false.
	/// </param>
	/// <returns>The instance to be awaited.</returns>
	// Token: 0x06000005 RID: 5 RVA: 0x000021F7 File Offset: 0x000003F7
	public static ConfiguredTaskAwaitable ConfigureAwait(this Task task, bool continueOnCapturedContext)
	{
		if (task == null)
		{
			throw new ArgumentNullException("task");
		}
		return new ConfiguredTaskAwaitable(task, continueOnCapturedContext);
	}

	/// <summary>Creates and configures an awaitable object for awaiting the specified task.</summary>
	/// <param name="task">The task to be awaited.</param>
	/// <param name="continueOnCapturedContext">
	/// true to automatic marshag back to the original call site's current SynchronizationContext
	/// or TaskScheduler; otherwise, false.
	/// </param>
	/// <returns>The instance to be awaited.</returns>
	// Token: 0x06000006 RID: 6 RVA: 0x0000220E File Offset: 0x0000040E
	public static ConfiguredTaskAwaitable<TResult> ConfigureAwait<TResult>(this Task<TResult> task, bool continueOnCapturedContext)
	{
		if (task == null)
		{
			throw new ArgumentNullException("task");
		}
		return new ConfiguredTaskAwaitable<TResult>(task, continueOnCapturedContext);
	}
}
