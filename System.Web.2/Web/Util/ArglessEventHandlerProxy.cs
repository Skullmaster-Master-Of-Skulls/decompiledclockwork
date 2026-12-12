using System;
using System.Reflection;

namespace System.Web.Util
{
	// Token: 0x02000752 RID: 1874
	internal class ArglessEventHandlerProxy
	{
		// Token: 0x06005AF3 RID: 23283 RVA: 0x0016F230 File Offset: 0x0016E230
		internal ArglessEventHandlerProxy(object target, MethodInfo arglessMethod)
		{
			this._target = target;
			this._arglessMethod = arglessMethod;
		}

		// Token: 0x06005AF4 RID: 23284 RVA: 0x0016F246 File Offset: 0x0016E246
		internal void Callback(object sender, EventArgs e)
		{
			this._arglessMethod.Invoke(this._target, new object[0]);
		}

		// Token: 0x170017A0 RID: 6048
		// (get) Token: 0x06005AF5 RID: 23285 RVA: 0x0016F260 File Offset: 0x0016E260
		internal EventHandler Handler
		{
			get
			{
				return new EventHandler(this.Callback);
			}
		}

		// Token: 0x040030FC RID: 12540
		private object _target;

		// Token: 0x040030FD RID: 12541
		private MethodInfo _arglessMethod;
	}
}
