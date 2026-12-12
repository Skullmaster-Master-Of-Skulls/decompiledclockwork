using System;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace System.Web.Routing
{
	/// <summary>Serves as base class for classes that enable you to customize how ASP.NET routing processes a request.</summary>
	// Token: 0x02000153 RID: 339
	[TypeForwardedFrom("System.Web.Routing, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public abstract class UrlRoutingHandler : IHttpHandler
	{
		/// <summary>Gets a value that indicates whether another request can use the <see cref="T:System.Web.Routing.UrlRoutingHandler" /> instance.</summary>
		/// <returns>Always <see langword="false" />.</returns>
		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x0600138D RID: 5005 RVA: 0x00007722 File Offset: 0x00005922
		protected virtual bool IsReusable
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets or sets the collection of defined routes for the ASP.NET application.</summary>
		/// <returns>An object that contains the routes.</returns>
		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x0600138E RID: 5006 RVA: 0x000389F3 File Offset: 0x00036BF3
		// (set) Token: 0x0600138F RID: 5007 RVA: 0x00038A0E File Offset: 0x00036C0E
		public RouteCollection RouteCollection
		{
			get
			{
				if (this._routeCollection == null)
				{
					this._routeCollection = RouteTable.Routes;
				}
				return this._routeCollection;
			}
			set
			{
				this._routeCollection = value;
			}
		}

		/// <summary>Processes an HTTP request that matches a route.</summary>
		/// <param name="httpContext">An object that provides references to the intrinsic server objects (for example, <see cref="P:System.Web.HttpContext.Request" />, <see cref="P:System.Web.HttpContext.Response" />, <see cref="P:System.Web.HttpContext.Session" />, and <see cref="P:System.Web.HttpContext.Server" />).</param>
		/// <exception cref="T:System.Web.HttpException">The request does not match any route.</exception>
		/// <exception cref="T:System.InvalidOperationException">No handler is defined for the route.</exception>
		// Token: 0x06001390 RID: 5008 RVA: 0x00038A17 File Offset: 0x00036C17
		protected virtual void ProcessRequest(HttpContext httpContext)
		{
			this.ProcessRequest(new HttpContextWrapper(httpContext));
		}

		/// <summary>Processes an HTTP request that matches a route.</summary>
		/// <param name="httpContext">An object that provides references to the intrinsic server objects (for example, <see cref="P:System.Web.HttpContext.Request" />, <see cref="P:System.Web.HttpContext.Response" />, <see cref="P:System.Web.HttpContext.Session" />, and <see cref="P:System.Web.HttpContext.Server" />).</param>
		/// <exception cref="T:System.Web.HttpException">The request does not match any route.</exception>
		/// <exception cref="T:System.InvalidOperationException">No handler is defined for the route.</exception>
		// Token: 0x06001391 RID: 5009 RVA: 0x00038A28 File Offset: 0x00036C28
		protected virtual void ProcessRequest(HttpContextBase httpContext)
		{
			RouteData routeData = this.RouteCollection.GetRouteData(httpContext);
			if (routeData == null)
			{
				throw new HttpException(404, SR.GetString("UrlRoutingHandler_NoRouteMatches"));
			}
			IRouteHandler routeHandler = routeData.RouteHandler;
			if (routeHandler == null)
			{
				throw new InvalidOperationException(SR.GetString("UrlRoutingModule_NoRouteHandler"));
			}
			RequestContext requestContext = new RequestContext(httpContext, routeData);
			IHttpHandler httpHandler = routeHandler.GetHttpHandler(requestContext);
			if (httpHandler == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SR.GetString("UrlRoutingModule_NoHttpHandler"), new object[] { routeHandler.GetType() }));
			}
			this.VerifyAndProcessRequest(httpHandler, httpContext);
		}

		/// <summary>When overridden in a derived class, validates the HTTP handler and performs the steps that are required to process the request.</summary>
		/// <param name="httpHandler">The object that is used to process an HTTP request.</param>
		/// <param name="httpContext">An object that provides references to the intrinsic server objects (for example, <see cref="P:System.Web.HttpContext.Request" />, <see cref="P:System.Web.HttpContext.Response" />, <see cref="P:System.Web.HttpContext.Session" />, and <see cref="P:System.Web.HttpContext.Server" />).</param>
		// Token: 0x06001392 RID: 5010
		protected abstract void VerifyAndProcessRequest(IHttpHandler httpHandler, HttpContextBase httpContext);

		/// <summary>Gets a value that indicates whether another request can use the <see cref="T:System.Web.Routing.UrlRoutingHandler" /> instance.</summary>
		/// <returns>Always <see langword="false" />.</returns>
		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06001393 RID: 5011 RVA: 0x00038AB8 File Offset: 0x00036CB8
		bool IHttpHandler.IsReusable
		{
			get
			{
				return this.IsReusable;
			}
		}

		/// <summary>Processes an HTTP request that matches a route.</summary>
		/// <param name="context">An object that provides references to the intrinsic server objects (for example, <see cref="P:System.Web.HttpContext.Request" />, <see cref="P:System.Web.HttpContext.Response" />, <see cref="P:System.Web.HttpContext.Session" />, and <see cref="P:System.Web.HttpContext.Server" />).</param>
		// Token: 0x06001394 RID: 5012 RVA: 0x00038AC0 File Offset: 0x00036CC0
		void IHttpHandler.ProcessRequest(HttpContext context)
		{
			this.ProcessRequest(context);
		}

		// Token: 0x040014E0 RID: 5344
		private RouteCollection _routeCollection;
	}
}
