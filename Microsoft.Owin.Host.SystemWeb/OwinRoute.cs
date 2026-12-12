using System;
using System.Web;
using System.Web.Routing;

namespace Microsoft.Owin.Host.SystemWeb
{
	// Token: 0x0200002F RID: 47
	internal sealed class OwinRoute : RouteBase
	{
		// Token: 0x0600020B RID: 523 RVA: 0x0000BD22 File Offset: 0x00009F22
		internal OwinRoute(string pathBase, Func<OwinAppContext> appAccessor)
		{
			this._pathBase = Utils.NormalizePath(HttpRuntime.AppDomainAppVirtualPath) + Utils.NormalizePath(pathBase);
			this._appAccessor = appAccessor;
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0000BD4C File Offset: 0x00009F4C
		public override RouteData GetRouteData(HttpContextBase httpContext)
		{
			if (httpContext == null)
			{
				throw new ArgumentNullException("httpContext");
			}
			string text = httpContext.Request.CurrentExecutionFilePath + httpContext.Request.PathInfo;
			int length = text.Length;
			int length2 = this._pathBase.Length;
			if (length < length2)
			{
				return null;
			}
			if (length > length2 && text[length2] != '/')
			{
				return null;
			}
			if (!text.StartsWith(this._pathBase, StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}
			return new RouteData(this, new OwinRouteHandler(this._pathBase, text.Substring(length2), this._appAccessor));
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000BDDC File Offset: 0x00009FDC
		public override VirtualPathData GetVirtualPath(RequestContext requestContext, RouteValueDictionary values)
		{
			return null;
		}

		// Token: 0x040000D5 RID: 213
		private readonly string _pathBase;

		// Token: 0x040000D6 RID: 214
		private readonly Func<OwinAppContext> _appAccessor;
	}
}
