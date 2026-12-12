using System;

namespace System.Web.Util
{
	// Token: 0x02000754 RID: 1876
	internal class CalliEventHandlerDelegateProxy
	{
		// Token: 0x06005AFA RID: 23290 RVA: 0x0016F26E File Offset: 0x0016E26E
		internal CalliEventHandlerDelegateProxy(object target, IntPtr functionPointer, bool argless)
		{
			this._argless = argless;
			this._target = target;
			this._functionPointer = functionPointer;
		}

		// Token: 0x06005AFB RID: 23291 RVA: 0x0016F28B File Offset: 0x0016E28B
		internal void Callback(object sender, EventArgs e)
		{
			if (this._argless)
			{
				CalliHelper.ArglessFunctionCaller(this._functionPointer, this._target);
				return;
			}
			CalliHelper.EventArgFunctionCaller(this._functionPointer, this._target, sender, e);
		}

		// Token: 0x170017A1 RID: 6049
		// (get) Token: 0x06005AFC RID: 23292 RVA: 0x0016F2BA File Offset: 0x0016E2BA
		internal EventHandler Handler
		{
			get
			{
				return new EventHandler(this.Callback);
			}
		}

		// Token: 0x040030FE RID: 12542
		private IntPtr _functionPointer;

		// Token: 0x040030FF RID: 12543
		private object _target;

		// Token: 0x04003100 RID: 12544
		private bool _argless;
	}
}
