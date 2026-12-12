using System;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Microsoft.Runtime.CompilerServices
{
	/// <summary>Provides an awaitable object that allows for configured awaits on <see cref="T:System.Threading.Tasks.Task" />.</summary>
	/// <remarks>This type is intended for compiler use only.</remarks>
	// Token: 0x02000008 RID: 8
	public struct ConfiguredTaskAwaitable
	{
		/// <summary>Initializes the <see cref="T:Microsoft.Runtime.CompilerServices.ConfiguredTaskAwaitable" />.</summary>
		/// <param name="task">The awaitable <see cref="T:System.Threading.Tasks.Task" />.</param>
		/// <param name="continueOnCapturedContext">
		/// true to attempt to marshal the continuation back to the original context captured; otherwise, false.
		/// </param>
		// Token: 0x0600001A RID: 26 RVA: 0x0000242B File Offset: 0x0000062B
		internal ConfiguredTaskAwaitable(Task task, bool continueOnCapturedContext)
		{
			Contract.Assert(task != null, null);
			this.m_configuredTaskAwaiter = new ConfiguredTaskAwaitable.ConfiguredTaskAwaiter(task, continueOnCapturedContext);
		}

		/// <summary>Gets an awaiter for this awaitable.</summary>
		/// <returns>The awaiter.</returns>
		// Token: 0x0600001B RID: 27 RVA: 0x00002447 File Offset: 0x00000647
		public ConfiguredTaskAwaitable.ConfiguredTaskAwaiter GetAwaiter()
		{
			return this.m_configuredTaskAwaiter;
		}

		/// <summary>The task being awaited.</summary>
		// Token: 0x04000008 RID: 8
		private readonly ConfiguredTaskAwaitable.ConfiguredTaskAwaiter m_configuredTaskAwaiter;

		/// <summary>Provides an awaiter for a <see cref="T:Microsoft.Runtime.CompilerServices.ConfiguredTaskAwaitable" />.</summary>
		/// <remarks>This type is intended for compiler use only.</remarks>
		// Token: 0x02000009 RID: 9
		public struct ConfiguredTaskAwaiter : ICriticalNotifyCompletion, INotifyCompletion
		{
			/// <summary>Initializes the <see cref="T:Microsoft.Runtime.CompilerServices.ConfiguredTaskAwaitable.ConfiguredTaskAwaiter" />.</summary>
			/// <param name="task">The <see cref="T:System.Threading.Tasks.Task" /> to await.</param>
			/// <param name="continueOnCapturedContext">
			/// true to attempt to marshal the continuation back to the original context captured
			/// when BeginAwait is called; otherwise, false.
			/// </param>
			// Token: 0x0600001C RID: 28 RVA: 0x0000244F File Offset: 0x0000064F
			internal ConfiguredTaskAwaiter(Task task, bool continueOnCapturedContext)
			{
				Contract.Assert(task != null, null);
				this.m_task = task;
				this.m_continueOnCapturedContext = continueOnCapturedContext;
			}

			/// <summary>Gets whether the task being awaited is completed.</summary>
			/// <remarks>This property is intended for compiler user rather than use directly in code.</remarks>
			/// <exception cref="T:System.NullReferenceException">The awaiter was not properly initialized.</exception>
			// Token: 0x17000001 RID: 1
			// (get) Token: 0x0600001D RID: 29 RVA: 0x0000246C File Offset: 0x0000066C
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
			// Token: 0x0600001E RID: 30 RVA: 0x00002479 File Offset: 0x00000679
			public void OnCompleted(Action continuation)
			{
				TaskAwaiter.OnCompletedInternal(this.m_task, continuation, this.m_continueOnCapturedContext);
			}

			/// <summary>Schedules the continuation onto the <see cref="T:System.Threading.Tasks.Task" /> associated with this <see cref="T:Microsoft.Runtime.CompilerServices.TaskAwaiter" />.</summary>
			/// <param name="continuation">The action to invoke when the await operation completes.</param>
			/// <exception cref="T:System.ArgumentNullException">The <paramref name="continuation" /> argument is null (Nothing in Visual Basic).</exception>
			/// <exception cref="T:System.InvalidOperationException">The awaiter was not properly initialized.</exception>
			/// <remarks>This method is intended for compiler user rather than use directly in code.</remarks>
			// Token: 0x0600001F RID: 31 RVA: 0x0000248D File Offset: 0x0000068D
			public void UnsafeOnCompleted(Action continuation)
			{
				TaskAwaiter.OnCompletedInternal(this.m_task, continuation, this.m_continueOnCapturedContext);
			}

			/// <summary>Ends the await on the completed <see cref="T:System.Threading.Tasks.Task" />.</summary>
			/// <returns>The result of the completed <see cref="T:System.Threading.Tasks.Task`1" />.</returns>
			/// <exception cref="T:System.NullReferenceException">The awaiter was not properly initialized.</exception>
			/// <exception cref="T:System.InvalidOperationException">The task was not yet completed.</exception>
			/// <exception cref="T:System.Threading.Tasks.TaskCanceledException">The task was canceled.</exception>
			/// <exception cref="T:System.Exception">The task completed in a Faulted state.</exception>
			// Token: 0x06000020 RID: 32 RVA: 0x000024A1 File Offset: 0x000006A1
			public void GetResult()
			{
				TaskAwaiter.ValidateEnd(this.m_task);
			}

			/// <summary>The task being awaited.</summary>
			// Token: 0x04000009 RID: 9
			private readonly Task m_task;

			/// <summary>Whether to attempt marshaling back to the original context.</summary>
			// Token: 0x0400000A RID: 10
			private readonly bool m_continueOnCapturedContext;
		}
	}
}
