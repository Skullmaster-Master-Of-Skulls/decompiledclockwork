using System;
using System.Threading;

namespace System.Web.Util
{
	// Token: 0x020001E0 RID: 480
	internal sealed class DisposableAction : IDisposable
	{
		// Token: 0x060017AA RID: 6058 RVA: 0x0004A1F2 File Offset: 0x000483F2
		public DisposableAction(Action disposeAction)
		{
			this._disposeAction = disposeAction;
		}

		// Token: 0x060017AB RID: 6059 RVA: 0x0004A204 File Offset: 0x00048404
		public void Dispose()
		{
			Action action = Interlocked.Exchange<Action>(ref this._disposeAction, null);
			if (action != null)
			{
				action();
			}
		}

		// Token: 0x04001724 RID: 5924
		public static readonly DisposableAction Empty = new DisposableAction(null);

		// Token: 0x04001725 RID: 5925
		private Action _disposeAction;
	}
}
