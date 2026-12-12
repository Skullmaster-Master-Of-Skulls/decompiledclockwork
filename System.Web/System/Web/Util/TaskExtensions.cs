using System;
using System.Threading.Tasks;

namespace System.Web.Util
{
	// Token: 0x020001CF RID: 463
	internal static class TaskExtensions
	{
		// Token: 0x0600176F RID: 5999 RVA: 0x0004975C File Offset: 0x0004795C
		public static void ThrowIfFaulted(this Task task)
		{
			task.GetAwaiter().GetResult();
		}

		// Token: 0x06001770 RID: 6000 RVA: 0x00049777 File Offset: 0x00047977
		public static WithinCancellableCallbackTaskAwaitable WithinCancellableCallback(this Task task, HttpContext context)
		{
			return new WithinCancellableCallbackTaskAwaitable(context, task.GetAwaiter());
		}
	}
}
