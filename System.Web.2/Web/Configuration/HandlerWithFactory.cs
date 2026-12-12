using System;

namespace System.Web.Configuration
{
	// Token: 0x020001EA RID: 490
	internal class HandlerWithFactory
	{
		// Token: 0x06001B0E RID: 6926 RVA: 0x0007D1C6 File Offset: 0x0007C1C6
		internal HandlerWithFactory(IHttpHandler handler, IHttpHandlerFactory factory)
		{
			this._handler = handler;
			this._factory = factory;
		}

		// Token: 0x06001B0F RID: 6927 RVA: 0x0007D1DC File Offset: 0x0007C1DC
		internal void Recycle()
		{
			this._factory.ReleaseHandler(this._handler);
		}

		// Token: 0x04001817 RID: 6167
		private IHttpHandler _handler;

		// Token: 0x04001818 RID: 6168
		private IHttpHandlerFactory _factory;
	}
}
