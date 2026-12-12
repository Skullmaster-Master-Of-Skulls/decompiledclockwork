using System;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x0200009D RID: 157
	internal class MessageOptimizationState
	{
		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060004DE RID: 1246 RVA: 0x00013AEA File Offset: 0x00012AEA
		// (set) Token: 0x060004DF RID: 1247 RVA: 0x00013AF2 File Offset: 0x00012AF2
		public bool ShouldOptimize
		{
			get
			{
				return this._shouldOptimize;
			}
			set
			{
				this._shouldOptimize = value;
			}
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00013AFB File Offset: 0x00012AFB
		public MessageOptimizationState(bool shouldOptimize)
		{
			this._shouldOptimize = shouldOptimize;
		}

		// Token: 0x040004A0 RID: 1184
		private bool _shouldOptimize;
	}
}
