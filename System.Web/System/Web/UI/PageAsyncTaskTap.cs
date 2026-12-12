using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.UI
{
	// Token: 0x02000237 RID: 567
	internal sealed class PageAsyncTaskTap : IPageAsyncTask
	{
		// Token: 0x06001AB3 RID: 6835 RVA: 0x00053B8C File Offset: 0x00051D8C
		public PageAsyncTaskTap(Func<CancellationToken, Task> handler)
		{
			this._handler = handler;
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x00053B9B File Offset: 0x00051D9B
		public Task ExecuteAsync(object sender, EventArgs e, CancellationToken cancellationToken)
		{
			return this._handler(cancellationToken);
		}

		// Token: 0x0400184F RID: 6223
		private readonly Func<CancellationToken, Task> _handler;
	}
}
