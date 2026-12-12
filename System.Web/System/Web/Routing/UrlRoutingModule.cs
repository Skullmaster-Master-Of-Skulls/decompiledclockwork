using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Web.Security;

namespace System.Web.Routing
{
	/// <summary>Matches a URL request to a defined route.</summary>
	// Token: 0x02000154 RID: 340
	[TypeForwardedFrom("System.Web.Routing, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	public class UrlRoutingModule : IHttpModule
	{
		/// <summary>Gets or sets the collection of defined routes for the ASP.NET application.</summary>
		/// <returns>An object that contains the routes.</returns>
		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06001396 RID: 5014 RVA: 0x00038AC9 File Offset: 0x00036CC9
		// (set) Token: 0x06001397 RID: 5015 RVA: 0x00038AE4 File Offset: 0x00036CE4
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

		/// <summary>Disposes of the resources (other than memory) that are used by the module.</summary>
		// Token: 0x06001398 RID: 5016 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void Dispose()
		{
		}

		/// <summary>Initializes a module and prepares it to handle requests.</summary>
		/// <param name="application">An object that provides access to the methods, properties, and events common to all application objects in an ASP.NET application.</param>
		// Token: 0x06001399 RID: 5017 RVA: 0x00038AF0 File Offset: 0x00036CF0
		protected virtual void Init(HttpApplication application)
		{
			if (application.Context.Items[UrlRoutingModule._contextKey] != null)
			{
				return;
			}
			application.Context.Items[UrlRoutingModule._contextKey] = UrlRoutingModule._contextKey;
			application.PostResolveRequestCache += this.OnApplicationPostResolveRequestCache;
		}

		// Token: 0x0600139A RID: 5018 RVA: 0x00038B44 File Offset: 0x00036D44
		private void OnApplicationPostResolveRequestCache(object sender, EventArgs e)
		{
			HttpApplication httpApplication = (HttpApplication)sender;
			HttpContextBase httpContextBase = new HttpContextWrapper(httpApplication.Context);
			this.PostResolveRequestCache(httpContextBase);
		}

		/// <summary>Assigns the HTTP handler for the current request to the context.</summary>
		/// <param name="context">Encapsulates all HTTP-specific information about an individual HTTP request.</param>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.Routing.RouteData.RouteHandler" /> property for the route is <see langword="null" />.</exception>
		// Token: 0x0600139B RID: 5019 RVA: 0x00006164 File Offset: 0x00004364
		[Obsolete("This method is obsolete. Override the Init method to use the PostMapRequestHandler event.")]
		public virtual void PostMapRequestHandler(HttpContextBase context)
		{
		}

		/// <summary>Matches the HTTP request to a route, retrieves the handler for that route, and sets the handler as the HTTP handler for the current request.</summary>
		/// <param name="context">Encapsulates all HTTP-specific information about an individual HTTP request.</param>
		// Token: 0x0600139C RID: 5020 RVA: 0x00038B6C File Offset: 0x00036D6C
		public virtual void PostResolveRequestCache(HttpContextBase context)
		{
			RouteData routeData = this.RouteCollection.GetRouteData(context);
			if (routeData == null)
			{
				return;
			}
			IRouteHandler routeHandler = routeData.RouteHandler;
			if (routeHandler == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, SR.GetString("UrlRoutingModule_NoRouteHandler"), new object[0]));
			}
			if (routeHandler is StopRoutingHandler)
			{
				return;
			}
			RequestContext requestContext = new RequestContext(context, routeData);
			context.Request.RequestContext = requestContext;
			IHttpHandler httpHandler = routeHandler.GetHttpHandler(requestContext);
			if (httpHandler == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SR.GetString("UrlRoutingModule_NoHttpHandler"), new object[] { routeHandler.GetType() }));
			}
			if (!(httpHandler is UrlAuthFailureHandler))
			{
				context.RemapHandler(httpHandler);
				return;
			}
			if (FormsAuthenticationModule.FormsAuthRequired)
			{
				UrlAuthorizationModule.ReportUrlAuthorizationFailure(HttpContext.Current, this);
				return;
			}
			throw new HttpException(401, SR.GetString("Assess_Denied_Description3"));
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.IHttpModule.Dispose" />.</summary>
		// Token: 0x0600139D RID: 5021 RVA: 0x00038C3C File Offset: 0x00036E3C
		void IHttpModule.Dispose()
		{
			this.Dispose();
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.Routing.UrlRoutingModule.System#Web#IHttpModule#Init(System.Web.HttpApplication)" />.</summary>
		/// <param name="application">An object that provides access to the methods, properties, and events that are common to all application objects in an ASP.NET application.</param>
		// Token: 0x0600139E RID: 5022 RVA: 0x00038C44 File Offset: 0x00036E44
		void IHttpModule.Init(HttpApplication application)
		{
			this.Init(application);
		}

		// Token: 0x040014E1 RID: 5345
		private static readonly object _contextKey = new object();

		// Token: 0x040014E2 RID: 5346
		private static readonly object _requestDataKey = new object();

		// Token: 0x040014E3 RID: 5347
		private RouteCollection _routeCollection;
	}
}
