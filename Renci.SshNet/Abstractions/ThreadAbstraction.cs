using System;
using System.Threading;

namespace Renci.SshNet.Abstractions
{
	// Token: 0x0200011A RID: 282
	internal static class ThreadAbstraction
	{
		/// <summary>
		/// Suspends the current thread for the specified number of milliseconds.
		/// </summary>
		/// <param name="millisecondsTimeout">The number of milliseconds for which the thread is suspended.</param>
		// Token: 0x06000C20 RID: 3104 RVA: 0x000275B7 File Offset: 0x000257B7
		public static void Sleep(int millisecondsTimeout)
		{
			Thread.Sleep(millisecondsTimeout);
		}

		/// <summary>
		/// Executes the specified action in a separate thread.
		/// </summary>
		/// <param name="action">The action to execute.</param>
		// Token: 0x06000C21 RID: 3105 RVA: 0x000275BF File Offset: 0x000257BF
		public static void ExecuteThread(Action action)
		{
			if (action == null)
			{
				throw new ArgumentNullException("action");
			}
			ThreadPool.QueueUserWorkItem(delegate(object o)
			{
				action();
			});
		}
	}
}
