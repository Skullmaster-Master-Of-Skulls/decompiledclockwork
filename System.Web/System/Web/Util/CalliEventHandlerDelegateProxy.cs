using System;

namespace System.Web.Util
{
	// Token: 0x020001E8 RID: 488
	internal class CalliEventHandlerDelegateProxy
	{
		// Token: 0x060017FC RID: 6140 RVA: 0x0004B67E File Offset: 0x0004987E
		internal CalliEventHandlerDelegateProxy(object target, IntPtr functionPointer, bool argless)
		{
			this._argless = argless;
			this._target = target;
			this._functionPointer = functionPointer;
		}

		// Token: 0x060017FD RID: 6141 RVA: 0x0004B69C File Offset: 0x0004989C
		internal void Callback(object sender, EventArgs e)
		{
			if (this._argless)
			{
				CalliEventHandlerDelegateProxy.ParameterlessDelegate parameterlessDelegate = FastDelegateCreator<CalliEventHandlerDelegateProxy.ParameterlessDelegate>.BindTo(this._target, this._functionPointer);
				parameterlessDelegate();
				return;
			}
			CalliEventHandlerDelegateProxy.ParameterfulDelegate parameterfulDelegate = FastDelegateCreator<CalliEventHandlerDelegateProxy.ParameterfulDelegate>.BindTo(this._target, this._functionPointer);
			parameterfulDelegate(sender, e);
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x060017FE RID: 6142 RVA: 0x0004B6E4 File Offset: 0x000498E4
		internal EventHandler Handler
		{
			get
			{
				return new EventHandler(this.Callback);
			}
		}

		// Token: 0x04001765 RID: 5989
		private IntPtr _functionPointer;

		// Token: 0x04001766 RID: 5990
		private object _target;

		// Token: 0x04001767 RID: 5991
		private bool _argless;

		// Token: 0x02000944 RID: 2372
		// (Invoke) Token: 0x06006973 RID: 26995
		private delegate void ParameterlessDelegate();

		// Token: 0x02000945 RID: 2373
		// (Invoke) Token: 0x06006977 RID: 26999
		private delegate void ParameterfulDelegate(object sender, EventArgs e);
	}
}
