using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Owin.Builder
{
	// Token: 0x0200015B RID: 347
	internal class NotFound
	{
		// Token: 0x060009B5 RID: 2485 RVA: 0x0001FB10 File Offset: 0x0001DD10
		private static Task CreateCompletedTask()
		{
			TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
			taskCompletionSource.SetResult(null);
			return taskCompletionSource.Task;
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x0001FB34 File Offset: 0x0001DD34
		public Task Invoke(IDictionary<string, object> env)
		{
			env["owin.ResponseStatusCode"] = 404;
			return NotFound.Completed;
		}

		// Token: 0x0400030E RID: 782
		private static readonly Task Completed = NotFound.CreateCompletedTask();
	}
}
