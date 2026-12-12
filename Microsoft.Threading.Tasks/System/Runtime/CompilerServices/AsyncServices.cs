using System;
using System.Threading;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000007 RID: 7
	internal static class AsyncServices
	{
		/// <summary>Throws the exception on the ThreadPool.</summary>
		/// <param name="exception">The exception to propagate.</param>
		/// <param name="targetContext">The target context on which to propagate the exception.  Null to use the ThreadPool.</param>
		// Token: 0x06000016 RID: 22 RVA: 0x000023A4 File Offset: 0x000005A4
		internal static void ThrowAsync(Exception exception, SynchronizationContext targetContext)
		{
			if (targetContext != null)
			{
				try
				{
					targetContext.Post(delegate(object state)
					{
						throw AsyncServices.PrepareExceptionForRethrow((Exception)state);
					}, exception);
					return;
				}
				catch (Exception ex)
				{
					exception = new AggregateException(new Exception[] { exception, ex });
				}
			}
			ThreadPool.QueueUserWorkItem(delegate(object state)
			{
				throw AsyncServices.PrepareExceptionForRethrow((Exception)state);
			}, exception);
		}

		/// <summary>Copies the exception's stack trace so its stack trace isn't overwritten.</summary>
		/// <param name="exc">The exception to prepare.</param>
		// Token: 0x06000017 RID: 23 RVA: 0x00002428 File Offset: 0x00000628
		internal static Exception PrepareExceptionForRethrow(Exception exc)
		{
			return exc;
		}
	}
}
