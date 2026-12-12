using System;

namespace System.Web.Configuration
{
	// Token: 0x020006EA RID: 1770
	internal class HandlerFactoryWrapper : IHttpHandlerFactory
	{
		// Token: 0x06005516 RID: 21782 RVA: 0x001295E6 File Offset: 0x001277E6
		internal HandlerFactoryWrapper(IHttpHandler handler, Type handlerType)
		{
			this._handler = handler;
			this._handlerType = handlerType;
		}

		// Token: 0x06005517 RID: 21783 RVA: 0x001295FC File Offset: 0x001277FC
		public IHttpHandler GetHandler(HttpContext context, string requestType, string url, string pathTranslated)
		{
			if (this._handler == null)
			{
				this._handler = (IHttpHandler)HttpRuntime.CreateNonPublicInstanceByWebObjectActivator(this._handlerType);
			}
			return this._handler;
		}

		// Token: 0x06005518 RID: 21784 RVA: 0x00129622 File Offset: 0x00127822
		public void ReleaseHandler(IHttpHandler handler)
		{
			if (this._handler != null && !this._handler.IsReusable)
			{
				this._handler = null;
			}
		}

		// Token: 0x04002C91 RID: 11409
		private IHttpHandler _handler;

		// Token: 0x04002C92 RID: 11410
		private Type _handlerType;
	}
}
