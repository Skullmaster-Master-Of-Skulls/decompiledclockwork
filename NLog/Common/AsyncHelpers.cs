using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using NLog.Internal;

namespace NLog.Common
{
	/// <summary>
	/// Helpers for asynchronous operations.
	/// </summary>
	// Token: 0x02000023 RID: 35
	public static class AsyncHelpers
	{
		/// <summary>
		/// Iterates over all items in the given collection and runs the specified action
		/// in sequence (each action executes only after the preceding one has completed without an error).
		/// </summary>
		/// <typeparam name="T">Type of each item.</typeparam>
		/// <param name="items">The items to iterate.</param>
		/// <param name="asyncContinuation">The asynchronous continuation to invoke once all items
		/// have been iterated.</param>
		/// <param name="action">The action to invoke for each item.</param>
		// Token: 0x06000054 RID: 84 RVA: 0x00002440 File Offset: 0x00000640
		public static void ForEachItemSequentially<T>(IEnumerable<T> items, AsyncContinuation asyncContinuation, AsynchronousAction<T> action)
		{
			action = AsyncHelpers.ExceptionGuard<T>(action);
			AsyncContinuation invokeNext = null;
			IEnumerator<T> enumerator = items.GetEnumerator();
			invokeNext = delegate(Exception ex)
			{
				if (ex != null)
				{
					asyncContinuation(ex);
					return;
				}
				if (!enumerator.MoveNext())
				{
					asyncContinuation(null);
					return;
				}
				action(enumerator.Current, AsyncHelpers.PreventMultipleCalls(invokeNext));
			};
			invokeNext(null);
		}

		/// <summary>
		/// Repeats the specified asynchronous action multiple times and invokes asynchronous continuation at the end.
		/// </summary>
		/// <param name="repeatCount">The repeat count.</param>
		/// <param name="asyncContinuation">The asynchronous continuation to invoke at the end.</param>
		/// <param name="action">The action to invoke.</param>
		// Token: 0x06000055 RID: 85 RVA: 0x00002500 File Offset: 0x00000700
		public static void Repeat(int repeatCount, AsyncContinuation asyncContinuation, AsynchronousAction action)
		{
			action = AsyncHelpers.ExceptionGuard(action);
			AsyncContinuation invokeNext = null;
			int remaining = repeatCount;
			invokeNext = delegate(Exception ex)
			{
				if (ex != null)
				{
					asyncContinuation(ex);
					return;
				}
				if (remaining-- <= 0)
				{
					asyncContinuation(null);
					return;
				}
				action(AsyncHelpers.PreventMultipleCalls(invokeNext));
			};
			invokeNext(null);
		}

		/// <summary>
		/// Modifies the continuation by pre-pending given action to execute just before it.
		/// </summary>
		/// <param name="asyncContinuation">The async continuation.</param>
		/// <param name="action">The action to pre-pend.</param>
		/// <returns>Continuation which will execute the given action before forwarding to the actual continuation.</returns>
		// Token: 0x06000056 RID: 86 RVA: 0x00002590 File Offset: 0x00000790
		public static AsyncContinuation PrecededBy(AsyncContinuation asyncContinuation, AsynchronousAction action)
		{
			action = AsyncHelpers.ExceptionGuard(action);
			return delegate(Exception ex)
			{
				if (ex != null)
				{
					asyncContinuation(ex);
					return;
				}
				action(AsyncHelpers.PreventMultipleCalls(asyncContinuation));
			};
		}

		/// <summary>
		/// Attaches a timeout to a continuation which will invoke the continuation when the specified
		/// timeout has elapsed.
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		/// <param name="timeout">The timeout.</param>
		/// <returns>Wrapped continuation.</returns>
		// Token: 0x06000057 RID: 87 RVA: 0x000025D0 File Offset: 0x000007D0
		public static AsyncContinuation WithTimeout(AsyncContinuation asyncContinuation, TimeSpan timeout)
		{
			return new AsyncContinuation(new TimeoutContinuation(asyncContinuation, timeout).Function);
		}

		/// <summary>
		/// Iterates over all items in the given collection and runs the specified action
		/// in parallel (each action executes on a thread from thread pool).
		/// </summary>
		/// <typeparam name="T">Type of each item.</typeparam>
		/// <param name="values">The items to iterate.</param>
		/// <param name="asyncContinuation">The asynchronous continuation to invoke once all items
		/// have been iterated.</param>
		/// <param name="action">The action to invoke for each item.</param>
		// Token: 0x06000058 RID: 88 RVA: 0x000026C0 File Offset: 0x000008C0
		public static void ForEachItemInParallel<T>(IEnumerable<T> values, AsyncContinuation asyncContinuation, AsynchronousAction<T> action)
		{
			action = AsyncHelpers.ExceptionGuard<T>(action);
			List<T> list = new List<T>(values);
			int remaining = list.Count;
			List<Exception> exceptions = new List<Exception>();
			InternalLogger.Trace("ForEachItemInParallel() {0} items", new object[] { list.Count });
			if (remaining == 0)
			{
				asyncContinuation(null);
				return;
			}
			AsyncContinuation continuation = delegate(Exception ex)
			{
				InternalLogger.Trace("Continuation invoked: {0}", new object[] { ex });
				if (ex != null)
				{
					lock (exceptions)
					{
						exceptions.Add(ex);
					}
				}
				int num = Interlocked.Decrement(ref remaining);
				InternalLogger.Trace("Parallel task completed. {0} items remaining", new object[] { num });
				if (num == 0)
				{
					asyncContinuation(AsyncHelpers.GetCombinedException(exceptions));
				}
			};
			foreach (T t in list)
			{
				T itemCopy = t;
				ThreadPool.QueueUserWorkItem(delegate(object s)
				{
					action(itemCopy, AsyncHelpers.PreventMultipleCalls(continuation));
				});
			}
		}

		/// <summary>
		/// Runs the specified asynchronous action synchronously (blocks until the continuation has
		/// been invoked).
		/// </summary>
		/// <param name="action">The action.</param>
		/// <remarks>
		/// Using this method is not recommended because it will block the calling thread.
		/// </remarks>
		// Token: 0x06000059 RID: 89 RVA: 0x000027DC File Offset: 0x000009DC
		public static void RunSynchronously(AsynchronousAction action)
		{
			ManualResetEvent ev = new ManualResetEvent(false);
			Exception lastException = null;
			action(AsyncHelpers.PreventMultipleCalls(delegate(Exception ex)
			{
				lastException = ex;
				ev.Set();
			}));
			ev.WaitOne();
			if (lastException != null)
			{
				throw new NLogRuntimeException("Asynchronous exception has occurred.", lastException);
			}
		}

		/// <summary>
		/// Wraps the continuation with a guard which will only make sure that the continuation function
		/// is invoked only once.
		/// </summary>
		/// <param name="asyncContinuation">The asynchronous continuation.</param>
		/// <returns>Wrapped asynchronous continuation.</returns>
		// Token: 0x0600005A RID: 90 RVA: 0x0000283E File Offset: 0x00000A3E
		public static AsyncContinuation PreventMultipleCalls(AsyncContinuation asyncContinuation)
		{
			if (asyncContinuation.Target is SingleCallContinuation)
			{
				return asyncContinuation;
			}
			return new AsyncContinuation(new SingleCallContinuation(asyncContinuation).Function);
		}

		/// <summary>
		/// Gets the combined exception from all exceptions in the list.
		/// </summary>
		/// <param name="exceptions">The exceptions.</param>
		/// <returns>Combined exception or null if no exception was thrown.</returns>
		// Token: 0x0600005B RID: 91 RVA: 0x00002860 File Offset: 0x00000A60
		public static Exception GetCombinedException(IList<Exception> exceptions)
		{
			if (exceptions.Count == 0)
			{
				return null;
			}
			if (exceptions.Count == 1)
			{
				return exceptions[0];
			}
			StringBuilder stringBuilder = new StringBuilder();
			string text = string.Empty;
			string newLine = EnvironmentHelper.NewLine;
			foreach (Exception ex in exceptions)
			{
				stringBuilder.Append(text);
				stringBuilder.Append(ex.ToString());
				stringBuilder.Append(newLine);
				text = newLine;
			}
			return new NLogRuntimeException("Got multiple exceptions:\r\n" + stringBuilder);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x0000294C File Offset: 0x00000B4C
		private static AsynchronousAction ExceptionGuard(AsynchronousAction action)
		{
			return delegate(AsyncContinuation cont)
			{
				try
				{
					action(cont);
				}
				catch (Exception ex)
				{
					if (ex.MustBeRethrown())
					{
						throw;
					}
					cont(ex);
				}
			};
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000029BC File Offset: 0x00000BBC
		private static AsynchronousAction<T> ExceptionGuard<T>(AsynchronousAction<T> action)
		{
			return delegate(T argument, AsyncContinuation cont)
			{
				try
				{
					action(argument, cont);
				}
				catch (Exception ex)
				{
					if (ex.MustBeRethrown())
					{
						throw;
					}
					cont(ex);
				}
			};
		}
	}
}
