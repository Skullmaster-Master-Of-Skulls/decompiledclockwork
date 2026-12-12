using System;

namespace System.Web.Configuration
{
	// Token: 0x020006EC RID: 1772
	internal class HandlerWithFactory
	{
		// Token: 0x0600551C RID: 21788 RVA: 0x00129683 File Offset: 0x00127883
		internal HandlerWithFactory(IHttpHandler handler, IHttpHandlerFactory factory)
		{
			this._handler = handler;
			this._factory = factory;
		}

		// Token: 0x0600551D RID: 21789 RVA: 0x00129699 File Offset: 0x00127899
		internal void Recycle()
		{
			this._factory.ReleaseHandler(this._handler);
		}

		// Token: 0x04002C96 RID: 11414
		private IHttpHandler _handler;

		// Token: 0x04002C97 RID: 11415
		private IHttpHandlerFactory _factory;
	}
}
