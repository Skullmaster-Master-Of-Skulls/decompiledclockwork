using System;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Microsoft.Runtime.CompilerServices
{
	/// <summary>Provides an awaiter for awaiting a <see cref="T:System.Threading.Tasks.Task`1" />.</summary>
	/// <remarks>This type is intended for compiler use only.</remarks>
	// Token: 0x0200000D RID: 13
	public struct TaskAwaiter<TResult> : ICriticalNotifyCompletion, INotifyCompletion
	{
		/// <summary>Initializes the <see cref="T:Microsoft.Runtime.CompilerServices.TaskAwaiter`1" />.</summary>
		/// <param name="task">The <see cref="T:System.Threading.Tasks.Task`1" /> to be awaited.</param>
		// Token: 0x06000035 RID: 53 RVA: 0x000028BD File Offset: 0x00000ABD
		internal TaskAwaiter(Task<TResult> task)
		{
			Contract.Assert(task != null, null);
			this.m_task = task;
		}

		/// <summary>Gets whether the task being awaited is completed.</summary>
		/// <remarks>This property is intended for compiler user rather than use directly in code.</remarks>
		/// <exception cref="T:System.NullReferenceException">The awaiter was not properly initialized.</exception>
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000036 RID: 54 RVA: 0x000028D3 File Offset: 0x00000AD3
		public bool IsCompleted
		{
			get
			{
				return this.m_task.IsCompleted;
			}
		}

		/// <summary>Schedules the continuation onto the <see cref="T:System.Threading.Tasks.Task" /> associated with this <see cref="T:Microsoft.Runtime.CompilerServices.TaskAwaiter" />.</summary>
		/// <param name="continuation">The action to invoke when the await operation completes.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="continuation" /> argument is null (Nothing in Visual Basic).</exception>
		/// <exception cref="T:System.NullReferenceException">The awaiter was not properly initialized.</exception>
		/// <remarks>This method is intended for compiler user rather than use directly in code.</remarks>
		// Token: 0x06000037 RID: 55 RVA: 0x000028E0 File Offset: 0x00000AE0
		public void OnCompleted(Action continuation)
		{
			TaskAwaiter.OnCompletedInternal(this.m_task, continuation, true);
		}

		/// <summary>Schedules the continuation onto the <see cref="T:System.Threading.Tasks.Task" /> associated with this <see cref="T:Microsoft.Runtime.CompilerServices.TaskAwaiter" />.</summary>
		/// <param name="continuation">The action to invoke when the await operation completes.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="continuation" /> argument is null (Nothing in Visual Basic).</exception>
		/// <exception cref="T:System.InvalidOperationException">The awaiter was not properly initialized.</exception>
		/// <remarks>This method is intended for compiler user rather than use directly in code.</remarks>
		// Token: 0x06000038 RID: 56 RVA: 0x000028EF File Offset: 0x00000AEF
		public void UnsafeOnCompleted(Action continuation)
		{
			TaskAwaiter.OnCompletedInternal(this.m_task, continuation, true);
		}

		/// <summary>Ends the await on the completed <see cref="T:System.Threading.Tasks.Task`1" />.</summary>
		/// <returns>The result of the completed <see cref="T:System.Threading.Tasks.Task`1" />.</returns>
		/// <exception cref="T:System.NullReferenceException">The awaiter was not properly initialized.</exception>
		/// <exception cref="T:System.InvalidOperationException">The task was not yet completed.</exception>
		/// <exception cref="T:System.Threading.Tasks.TaskCanceledException">The task was canceled.</exception>
		/// <exception cref="T:System.Exception">The task completed in a Faulted state.</exception>
		// Token: 0x06000039 RID: 57 RVA: 0x000028FE File Offset: 0x00000AFE
		public TResult GetResult()
		{
			TaskAwaiter.ValidateEnd(this.m_task);
			return this.m_task.Result;
		}

		/// <summary>The task being awaited.</summary>
		// Token: 0x04000012 RID: 18
		private readonly Task<TResult> m_task;
	}
}
