using System;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web.Compilation;
using System.Web.Security;
using System.Web.UI;

namespace System.Web.Routing
{
	/// <summary>Provides properties and methods for defining how a URL maps to a physical file.</summary>
	// Token: 0x02000156 RID: 342
	public class PageRouteHandler : IRouteHandler
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Routing.PageRouteHandler" /> class. </summary>
		/// <param name="virtualPath">The virtual path of the physical file for this <see cref="P:System.Web.Routing.RouteData.Route" /> object. The file must be located in the current application. Therefore, the path must begin with a tilde (~).</param>
		/// <exception cref="T:System.ArgumentException">The <paramref name="virtualPath" /> parameter is <see langword="null" /> or is an empty string or does not start with "~/".</exception>
		// Token: 0x060013A7 RID: 5031 RVA: 0x00038CB7 File Offset: 0x00036EB7
		public PageRouteHandler(string virtualPath)
			: this(virtualPath, true)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Routing.PageRouteHandler" /> class. </summary>
		/// <param name="virtualPath">The virtual path of the physical file of this <see cref="P:System.Web.Routing.RouteData.Route" /> object. The file must be located in the current application. Therefore, the path must begin with a tilde (~).</param>
		/// <param name="checkPhysicalUrlAccess">If this property is set to <see langword="false" />, authorization rules will be applied to the request URL and not to the URL of the physical page. If this property is set to <see langword="true" />, authorization rules will be applied to both the request URL and to the URL of the physical page.</param>
		/// <exception cref="T:System.ArgumentException">The <paramref name="virtualPath" /> parameter is <see langword="null" /> or is an empty string or does not start with "~/".</exception>
		// Token: 0x060013A8 RID: 5032 RVA: 0x00038CC4 File Offset: 0x00036EC4
		public PageRouteHandler(string virtualPath, bool checkPhysicalUrlAccess)
		{
			if (string.IsNullOrEmpty(virtualPath) || !virtualPath.StartsWith("~/", StringComparison.OrdinalIgnoreCase))
			{
				throw new ArgumentException(SR.GetString("PageRouteHandler_InvalidVirtualPath"), "virtualPath");
			}
			this.VirtualPath = virtualPath;
			this.CheckPhysicalUrlAccess = checkPhysicalUrlAccess;
			this._useRouteVirtualPath = this.VirtualPath.Contains("{");
		}

		/// <summary>Gets the virtual path of the Web page that is associated with this route.</summary>
		/// <returns>The URL of the Web page, before substitutions have been applied for any replacement parameters.</returns>
		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x060013A9 RID: 5033 RVA: 0x00038D26 File Offset: 0x00036F26
		// (set) Token: 0x060013AA RID: 5034 RVA: 0x00038D2E File Offset: 0x00036F2E
		public string VirtualPath { get; private set; }

		/// <summary>Gets a value that determines whether authorization rules are applied to the physical file's URL.</summary>
		/// <returns>
		///     <see langword="true" /> if authorization is checked for the URL of the physical file that is associated with the route; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x060013AB RID: 5035 RVA: 0x00038D37 File Offset: 0x00036F37
		// (set) Token: 0x060013AC RID: 5036 RVA: 0x00038D3F File Offset: 0x00036F3F
		public bool CheckPhysicalUrlAccess { get; private set; }

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x060013AD RID: 5037 RVA: 0x00038D48 File Offset: 0x00036F48
		private Route RouteVirtualPath
		{
			get
			{
				if (this._routeVirtualPath == null)
				{
					this._routeVirtualPath = new Route(this.VirtualPath.Substring(2), this);
				}
				return this._routeVirtualPath;
			}
		}

		// Token: 0x060013AE RID: 5038 RVA: 0x00038D70 File Offset: 0x00036F70
		private bool CheckUrlAccess(string virtualPath, RequestContext requestContext)
		{
			IPrincipal principal = requestContext.HttpContext.User;
			if (principal == null)
			{
				principal = new GenericPrincipal(new GenericIdentity(string.Empty, string.Empty), new string[0]);
			}
			return this.CheckUrlAccessWithAssert(virtualPath, requestContext, principal);
		}

		// Token: 0x060013AF RID: 5039 RVA: 0x00038DB0 File Offset: 0x00036FB0
		[SecurityPermission(SecurityAction.Assert, Unrestricted = true)]
		private bool CheckUrlAccessWithAssert(string virtualPath, RequestContext requestContext, IPrincipal user)
		{
			return UrlAuthorizationModule.CheckUrlAccessForPrincipal(virtualPath, user, requestContext.HttpContext.Request.HttpMethod);
		}

		/// <summary>Returns the object that processes the request.</summary>
		/// <param name="requestContext">An object that encapsulates information about the request.</param>
		/// <returns>The object that processes the request.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="requestContext" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060013B0 RID: 5040 RVA: 0x00038DCC File Offset: 0x00036FCC
		public virtual IHttpHandler GetHttpHandler(RequestContext requestContext)
		{
			if (requestContext == null)
			{
				throw new ArgumentNullException("requestContext");
			}
			string text = this.GetSubstitutedVirtualPath(requestContext);
			int num = text.IndexOf('?');
			if (num != -1)
			{
				text = text.Substring(0, num);
			}
			if (this.CheckPhysicalUrlAccess && !this.CheckUrlAccess(text, requestContext))
			{
				return new UrlAuthFailureHandler();
			}
			return BuildManager.CreateInstanceFromVirtualPath(text, typeof(Page)) as Page;
		}

		/// <summary>Returns the virtual path of the physical file for the route after substitutions have been applied to any replacement parameters.</summary>
		/// <param name="requestContext">An object that encapsulates information about the request.</param>
		/// <returns>The URL of the physical file that was generated from a route.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="requestContext" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060013B1 RID: 5041 RVA: 0x00038E34 File Offset: 0x00037034
		public string GetSubstitutedVirtualPath(RequestContext requestContext)
		{
			if (requestContext == null)
			{
				throw new ArgumentNullException("requestContext");
			}
			if (!this._useRouteVirtualPath)
			{
				return this.VirtualPath;
			}
			VirtualPathData virtualPath = this.RouteVirtualPath.GetVirtualPath(requestContext, requestContext.RouteData.Values);
			if (virtualPath == null)
			{
				return this.VirtualPath;
			}
			return "~/" + virtualPath.VirtualPath;
		}

		// Token: 0x040014E9 RID: 5353
		private bool _useRouteVirtualPath;

		// Token: 0x040014EA RID: 5354
		private Route _routeVirtualPath;
	}
}
