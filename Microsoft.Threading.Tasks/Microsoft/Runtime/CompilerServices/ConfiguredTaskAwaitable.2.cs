using System;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Microsoft.Runtime.CompilerServices
{
	/// <summary>Provides an awaitable object that allows for configured awaits on <see cref="T:System.Threading.Tasks.Task`1" />.</summary>
	/// <remarks>This type is intended for compiler use only.</remarks>
	// Token: 0x0200000A RID: 10
	public struct ConfiguredTaskAwaitable<TResult>
	{
		/// <summary>Initializes the <see cref="T:Microsoft.Runtime.CompilerServices.ConfiguredTaskAwaitable`1" />.</summary>
		/// <param name="task">The awaitable <see cref="T:System.Threading.Tasks.Task`1" />.</param>
		/// <param name="continueOnCapturedContext">
		/// true to attempt to marshal the continuation back to the original context captured; otherwise, false.
		/// </param>
		// Token: 0x06000021 RID: 33 RVA: 0x000024AE File Offset: 0x000006AE
		internal ConfiguredTaskAwaitable(Task<TResult> task, bool continueOnCapturedContext)
		{
			this.m_configuredTaskAwaiter = new ConfiguredTaskAwaitable<TResult>.ConfiguredTaskAwaiter(task, continueOnCapturedContext);
		}

		/// <summary>Gets an awaiter for this awaitable.</summary>
		/// <returns>The awaiter.</returns>
		// Token: 0x06000022 RID: 34 RVA: 0x000024BD File Offset: 0x000006BD
		public ConfiguredTaskAwaitable<TResult>.ConfiguredTaskAwaiter GetAwaiter()
		{
			return this.m_configuredTaskAwaiter;
		}

		/// <summary>The underlying awaitable on whose logic this awaitable relies.</summary>
		// Token: 0x0400000B RID: 11
		private readonly ConfiguredTaskAwaitable<TResult>.ConfiguredTaskAwaiter m_configuredTaskAwaiter;

		/// <summary>Provides an awaiter for a <see cref="T:Microsoft.Runtime.CompilerServices.ConfiguredTaskAwaitable`1" />.</summary>
		/// <remarks>This type is intended for compiler use only.</remarks>
		// Token: 0x0200000B RID: 11
		public struct ConfiguredTaskAwaiter : ICriticalNotifyCompletion, INotifyCompletion
		{
			/// <summary>Initializes the <see cref="T:Microsoft.Runtime.CompilerServices.ConfiguredTaskAwaitable`1.ConfiguredTaskAwaiter" />.</summary>
			/// <param name="task">The awaitable <see cref="T:System.Threading.Tasks.Task`1" />.</param>
			/// <param name="continueOnCapturedContext">
			/// true to attempt to marshal the continuation back to the original context captured; otherwise, false.
			/// </param>
			// Token: 0x06000023 RID: 35 RVA: 0x000024C5 File Offset: 0x000006C5
			internal ConfiguredTaskAwaiter(Task<TResult> task, bool continueOnCapturedContext)
			{
				Contract.Assert(task != null, null);
				this.m_task = task;
				this.m_continueOnCapturedContext = continueOnCapturedContext;
			}

			/// <summary>Gets whether the task being awaited is completed.</summary>
			/// <remarks>This property is intended for compiler user rather than use directly in code.</remarks>
			/// <exception cref="T:System.NullReferenceException">The awaiter was not properly initialized.</exception>
			// Token: 0x17000002 RID: 2
			// (get) Token: 0x06000024 RID: 36 RVA: 0x000024E2 File Offset: 0x000006E2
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
			// Token: 0x06000025 RID: 37 RVA: 0x000024EF File Offset: 0x000006EF
			public void OnCompleted(Action continuation)
			{
				TaskAwaiter.OnCompletedInternal(this.m_task, continuation, this.m_continueOnCapturedContext);
			}

			/// <summary>Schedules the continuation onto the <see cref="T:System.Threading.Tasks.Task" /> associated with this <see cref="T:Microsoft.Runtime.CompilerServices.TaskAwaiter" />.</summary>
			/// <param name="continuation">The action to invoke when the await operation completes.</param>
			/// <exception cref="T:System.ArgumentNullException">The <paramref name="continuation" /> argument is null (Nothing in Visual Basic).</exception>
			/// <exception cref="T:System.InvalidOperationException">The awaiter was not properly initialized.</exception>
			/// <remarks>This method is intended for compiler user rather than use directly in code.</remarks>
			// Token: 0x06000026 RID: 38 RVA: 0x00002503 File Offset: 0x00000703
			public void UnsafeOnCompleted(Action continuation)
			{
				TaskAwaiter.OnCompletedInternal(this.m_task, continuation, this.m_continueOnCapturedContext);
			}

			/// <summary>Ends the await on the completed <see cref="T:System.Threading.Tasks.Task`1" />.</summary>
			/// <returns>The result of the completed <see cref="T:System.Threading.Tasks.Task`1" />.</returns>
			/// <exception cref="T:System.NullReferenceException">The awaiter was not properly initialized.</exception>
			/// <exception cref="T:System.InvalidOperationException">The task was not yet completed.</exception>
			/// <exception cref="T:System.Threading.Tasks.TaskCanceledException">The task was canceled.</exception>
			/// <exception cref="T:System.Exception">The task completed in a Faulted state.</exception>
			// Token: 0x06000027 RID: 39 RVA: 0x00002517 File Offset: 0x00000717
			public TResult GetResult()
			{
				TaskAwaiter.ValidateEnd(this.m_task);
				return this.m_task.Result;
			}

			/// <summary>The task being awaited.</summary>
			// Token: 0x0400000C RID: 12
			private readonly Task<TResult> m_task;

			/// <summary>Whether to attempt marshaling back to the original context.</summary>
			// Token: 0x0400000D RID: 13
			private readonly bool m_continueOnCapturedContext;
		}
	}
}
