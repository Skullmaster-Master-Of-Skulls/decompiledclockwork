using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Microsoft.Runtime.CompilerServices
{
	/// <summary>Provides an awaitable context for switching into a target environment.</summary>
	/// <remarks>This type is intended for compiler use only.</remarks>
	// Token: 0x0200000E RID: 14
	public struct YieldAwaitable
	{
		/// <summary>Gets an awaiter for this <see cref="T:Microsoft.Runtime.CompilerServices.YieldAwaitable" />.</summary>
		/// <returns>An awaiter for this awaitable.</returns>
		/// <remarks>This method is intended for compiler user rather than use directly in code.</remarks>
		// Token: 0x0600003A RID: 58 RVA: 0x00002918 File Offset: 0x00000B18
		public YieldAwaitable.YieldAwaiter GetAwaiter()
		{
			return default(YieldAwaitable.YieldAwaiter);
		}

		/// <summary>Provides an awaiter that switches into a target environment.</summary>
		/// <remarks>This type is intended for compiler use only.</remarks>
		// Token: 0x0200000F RID: 15
		public struct YieldAwaiter : ICriticalNotifyCompletion, INotifyCompletion
		{
			/// <summary>Gets whether a yield is not required.</summary>
			/// <remarks>This property is intended for compiler user rather than use directly in code.</remarks>
			// Token: 0x17000006 RID: 6
			// (get) Token: 0x0600003B RID: 59 RVA: 0x0000292E File Offset: 0x00000B2E
			public bool IsCompleted
			{
				get
				{
					return false;
				}
			}

			/// <summary>Posts the <paramref name="continuation" /> back to the current context.</summary>
			/// <param name="continuation">The action to invoke asynchronously.</param>
			/// <exception cref="T:System.InvalidOperationException">The awaiter was not properly initialized.</exception>
			// Token: 0x0600003C RID: 60 RVA: 0x00002934 File Offset: 0x00000B34
			public void OnCompleted(Action continuation)
			{
				YieldAwaitable.YieldAwaiter.s_completed.GetAwaiter().OnCompleted(continuation);
			}

			/// <summary>Posts the <paramref name="continuation" /> back to the current context.</summary>
			/// <param name="continuation">The action to invoke asynchronously.</param>
			/// <exception cref="T:System.InvalidOperationException">The awaiter was not properly initialized.</exception>
			// Token: 0x0600003D RID: 61 RVA: 0x00002954 File Offset: 0x00000B54
			public void UnsafeOnCompleted(Action continuation)
			{
				YieldAwaitable.YieldAwaiter.s_completed.GetAwaiter().UnsafeOnCompleted(continuation);
			}

			/// <summary>Ends the await operation.</summary>
			// Token: 0x0600003E RID: 62 RVA: 0x00002974 File Offset: 0x00000B74
			public void GetResult()
			{
			}

			/// <summary>A completed task.</summary>
			// Token: 0x04000013 RID: 19
			private static readonly Task s_completed = TaskEx.FromResult<int>(0);
		}
	}
}
