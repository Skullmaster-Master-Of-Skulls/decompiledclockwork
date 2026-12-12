using System;
using System.Collections.Generic;
using System.Threading;

namespace Microsoft.Owin.Host.SystemWeb.CallHeaders
{
	// Token: 0x02000009 RID: 9
	internal class SendingHeadersEvent
	{
		// Token: 0x0600004B RID: 75 RVA: 0x00003898 File Offset: 0x00001A98
		internal void Register(Action<object> callback, object state)
		{
			if (this._callbacks == null)
			{
				throw new InvalidOperationException(Resources.Exception_CannotRegisterAfterHeadersSent);
			}
			this._callbacks.Add(new Tuple<Action<object>, object>(callback, state));
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000038C0 File Offset: 0x00001AC0
		internal void Fire()
		{
			IList<Tuple<Action<object>, object>> list = Interlocked.Exchange<IList<Tuple<Action<object>, object>>>(ref this._callbacks, null);
			if (list == null)
			{
				return;
			}
			int count = list.Count;
			for (int num = 0; num != count; num++)
			{
				Tuple<Action<object>, object> tuple = list[count - num - 1];
				tuple.Item1(tuple.Item2);
			}
		}

		// Token: 0x04000015 RID: 21
		private IList<Tuple<Action<object>, object>> _callbacks = new List<Tuple<Action<object>, object>>();
	}
}
