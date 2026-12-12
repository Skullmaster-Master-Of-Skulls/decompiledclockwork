using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Owin.Builder
{
	/// <summary>
	/// Simple object used by AppBuilder as seed OWIN callable if the
	/// builder.Properties["builder.DefaultApp"] is not set
	/// </summary>
	// Token: 0x0200002E RID: 46
	internal class NotFound
	{
		// Token: 0x06000170 RID: 368 RVA: 0x00005C24 File Offset: 0x00003E24
		private static Task CreateCompletedTask()
		{
			TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
			taskCompletionSource.SetResult(null);
			return taskCompletionSource.Task;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00005C44 File Offset: 0x00003E44
		public Task Invoke(IDictionary<string, object> env)
		{
			env["owin.ResponseStatusCode"] = 404;
			return NotFound.Completed;
		}

		// Token: 0x04000099 RID: 153
		private static readonly Task Completed = NotFound.CreateCompletedTask();
	}
}
