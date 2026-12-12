using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.UI
{
	// Token: 0x02000239 RID: 569
	internal interface IPageAsyncTask
	{
		// Token: 0x06001AB7 RID: 6839
		Task ExecuteAsync(object sender, EventArgs e, CancellationToken cancellationToken);
	}
}
