using System;
using System.ComponentModel;

namespace System.Threading.Tasks
{
	// Token: 0x02000002 RID: 2
	internal class TaskServices
	{
		/// <summary>Returns a canceled task.</summary>
		/// <param name="cancellationToken">The cancellation token.</param>
		/// <returns>The canceled task.</returns>
		// Token: 0x06000001 RID: 1 RVA: 0x000020D2 File Offset: 0x000002D2
		public static Task FromCancellation(CancellationToken cancellationToken)
		{
			if (!cancellationToken.IsCancellationRequested)
			{
				throw new ArgumentOutOfRangeException("cancellationToken");
			}
			return new Task(delegate
			{
			}, cancellationToken);
		}

		/// <summary>Returns a canceled task.</summary>
		/// <typeparam name="TResult">Specifies the type of the result.</typeparam>
		/// <param name="cancellationToken">The cancellation token.</param>
		/// <returns>The canceled task.</returns>
		// Token: 0x06000002 RID: 2 RVA: 0x00002122 File Offset: 0x00000322
		public static Task<TResult> FromCancellation<TResult>(CancellationToken cancellationToken)
		{
			if (!cancellationToken.IsCancellationRequested)
			{
				throw new ArgumentOutOfRangeException("cancellationToken");
			}
			return new Task<TResult>(() => default(TResult), cancellationToken);
		}

		/// <summary>
		/// Completes the Task if the user state matches the TaskCompletionSource.
		/// </summary>
		/// <typeparam name="T">Specifies the type of data returned by the Task.</typeparam>
		/// <param name="tcs">The TaskCompletionSource.</param>
		/// <param name="e">The completion event arguments.</param>
		/// <param name="requireMatch">Whether we require the tcs to match the e.UserState.</param>
		/// <param name="getResult">A function that gets the result with which to complete the task.</param>
		/// <param name="unregisterHandler">An action used to unregister work when the operaiton completes.</param>
		// Token: 0x06000003 RID: 3 RVA: 0x0000214C File Offset: 0x0000034C
		public static void HandleEapCompletion<T>(TaskCompletionSource<T> tcs, bool requireMatch, AsyncCompletedEventArgs e, Func<T> getResult, Action unregisterHandler)
		{
			if (requireMatch)
			{
				if (e.UserState != tcs)
				{
					return;
				}
			}
			try
			{
				unregisterHandler.Invoke();
			}
			finally
			{
				if (e.Cancelled)
				{
					tcs.TrySetCanceled();
				}
				else if (e.Error != null)
				{
					tcs.TrySetException(e.Error);
				}
				else
				{
					tcs.TrySetResult(getResult.Invoke());
				}
			}
		}
	}
}
