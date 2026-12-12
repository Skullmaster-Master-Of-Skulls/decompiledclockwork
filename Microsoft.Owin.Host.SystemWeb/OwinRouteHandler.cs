using System;
using System.Threading;
using System.Web;
using System.Web.Routing;
using Owin;

namespace Microsoft.Owin.Host.SystemWeb
{
	/// <summary>
	/// Processes a route through an OWIN pipeline.
	/// </summary>
	// Token: 0x02000030 RID: 48
	public class OwinRouteHandler : IRouteHandler
	{
		/// <summary>
		/// Initialize an OwinRouteHandler
		/// </summary>
		/// <param name="startup">The method to initialize the pipeline that processes requests for the route.</param>
		// Token: 0x0600020E RID: 526 RVA: 0x0000BE28 File Offset: 0x0000A028
		public OwinRouteHandler(Action<IAppBuilder> startup)
		{
			OwinRouteHandler.<>c__DisplayClass2 CS$<>8__locals1 = new OwinRouteHandler.<>c__DisplayClass2();
			CS$<>8__locals1.startup = startup;
			base..ctor();
			this._pathBase = Utils.NormalizePath(HttpRuntime.AppDomainAppVirtualPath);
			OwinAppContext app = null;
			bool initialized = false;
			object syncLock = new object();
			this._appAccessor = () => LazyInitializer.EnsureInitialized<OwinAppContext>(ref app, ref initialized, ref syncLock, () => OwinBuilder.Build(CS$<>8__locals1.startup));
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000BE90 File Offset: 0x0000A090
		internal OwinRouteHandler(string pathBase, string path, Func<OwinAppContext> appAccessor)
		{
			this._pathBase = pathBase;
			this._path = path;
			this._appAccessor = appAccessor;
		}

		/// <summary>
		/// Provides the object that processes the request.
		/// </summary>
		/// <returns>
		/// An object that processes the request.
		/// </returns>
		/// <param name="requestContext">An object that encapsulates information about the request.</param>
		// Token: 0x06000210 RID: 528 RVA: 0x0000BEAD File Offset: 0x0000A0AD
		public IHttpHandler GetHttpHandler(RequestContext requestContext)
		{
			return ((IRouteHandler)this).GetHttpHandler(requestContext);
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000BEB6 File Offset: 0x0000A0B6
		IHttpHandler IRouteHandler.GetHttpHandler(RequestContext requestContext)
		{
			return new OwinHttpHandler(this._pathBase, this._appAccessor, requestContext, this._path);
		}

		// Token: 0x040000D7 RID: 215
		private readonly string _pathBase;

		// Token: 0x040000D8 RID: 216
		private readonly string _path;

		// Token: 0x040000D9 RID: 217
		private readonly Func<OwinAppContext> _appAccessor;
	}
}
