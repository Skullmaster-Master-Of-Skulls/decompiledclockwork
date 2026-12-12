using System;
using System.Threading.Tasks;

namespace Microsoft.Owin.Host.SystemWeb
{
	// Token: 0x02000038 RID: 56
	internal static class Utils
	{
		// Token: 0x06000251 RID: 593 RVA: 0x0000C8D0 File Offset: 0x0000AAD0
		private static Task CreateCompletedTask()
		{
			TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
			taskCompletionSource.TrySetResult(null);
			return taskCompletionSource.Task;
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000C8F4 File Offset: 0x0000AAF4
		private static Task CreateCancelledTask()
		{
			TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
			taskCompletionSource.TrySetCanceled();
			return taskCompletionSource.Task;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000C914 File Offset: 0x0000AB14
		internal static Task CreateFaultedTask(Exception ex)
		{
			TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
			taskCompletionSource.TrySetException(ex);
			return taskCompletionSource.Task;
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000C938 File Offset: 0x0000AB38
		internal static string NormalizePath(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return path ?? string.Empty;
			}
			if (path.Length == 1)
			{
				if (path[0] != '/')
				{
					return '/' + path;
				}
				return string.Empty;
			}
			else
			{
				if (path[0] != '/')
				{
					return '/' + path;
				}
				return path;
			}
		}

		// Token: 0x040000E5 RID: 229
		internal static Task CompletedTask = Utils.CreateCompletedTask();

		// Token: 0x040000E6 RID: 230
		internal static Task CancelledTask = Utils.CreateCancelledTask();
	}
}
