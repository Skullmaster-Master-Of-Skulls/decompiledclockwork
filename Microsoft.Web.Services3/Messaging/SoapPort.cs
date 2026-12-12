using System;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000A9 RID: 169
	public abstract class SoapPort
	{
		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x0001509D File Offset: 0x0001409D
		// (set) Token: 0x06000531 RID: 1329 RVA: 0x000150A5 File Offset: 0x000140A5
		public virtual Pipeline Pipeline
		{
			get
			{
				return this._pipeline;
			}
			set
			{
				this._pipeline = value;
			}
		}

		// Token: 0x06000532 RID: 1330
		protected abstract bool FilterMessage(SoapEnvelope envelope);

		// Token: 0x040004B9 RID: 1209
		private Pipeline _pipeline;
	}
}
