using System;
using System.Web.Mvc.Properties;
using System.Web.Routing;

namespace System.Web.Mvc
{
	/// <summary>Represents a result that performs a redirection by using the specified route values dictionary.</summary>
	// Token: 0x020001E1 RID: 481
	public class RedirectToRouteResult : ActionResult
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.RedirectToRouteResult" /> class by using the specified route values.</summary>
		/// <param name="routeValues">The route values.</param>
		// Token: 0x06000E72 RID: 3698 RVA: 0x00026219 File Offset: 0x00024419
		public RedirectToRouteResult(RouteValueDictionary routeValues)
			: this(null, routeValues)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.RedirectToRouteResult" /> class by using the specified route name and route values.</summary>
		/// <param name="routeName">The name of the route.</param>
		/// <param name="routeValues">The route values.</param>
		// Token: 0x06000E73 RID: 3699 RVA: 0x00026223 File Offset: 0x00024423
		public RedirectToRouteResult(string routeName, RouteValueDictionary routeValues)
			: this(routeName, routeValues, false)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.RedirectToRouteResult" /> class by using the specified route name, route values, and permanent-redirection flag.</summary>
		/// <param name="routeName">The name of the route.</param>
		/// <param name="routeValues">The route values.</param>
		/// <param name="permanent">A value that indicates whether the redirection should be permanent.</param>
		// Token: 0x06000E74 RID: 3700 RVA: 0x0002622E File Offset: 0x0002442E
		public RedirectToRouteResult(string routeName, RouteValueDictionary routeValues, bool permanent)
		{
			this.Permanent = permanent;
			this.RouteName = routeName ?? string.Empty;
			this.RouteValues = routeValues ?? new RouteValueDictionary();
		}

		/// <summary>Gets a value that indicates whether the redirection should be permanent.</summary>
		/// <returns>true if the redirection should be permanent; otherwise, false.</returns>
		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000E75 RID: 3701 RVA: 0x0002625D File Offset: 0x0002445D
		// (set) Token: 0x06000E76 RID: 3702 RVA: 0x00026265 File Offset: 0x00024465
		public bool Permanent { get; private set; }

		/// <summary>Gets or sets the name of the route.</summary>
		/// <returns>The name of the route.</returns>
		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000E77 RID: 3703 RVA: 0x0002626E File Offset: 0x0002446E
		// (set) Token: 0x06000E78 RID: 3704 RVA: 0x00026276 File Offset: 0x00024476
		public string RouteName { get; private set; }

		/// <summary>Gets or sets the route values.</summary>
		/// <returns>The route values.</returns>
		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000E79 RID: 3705 RVA: 0x0002627F File Offset: 0x0002447F
		// (set) Token: 0x06000E7A RID: 3706 RVA: 0x00026287 File Offset: 0x00024487
		public RouteValueDictionary RouteValues { get; private set; }

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000E7B RID: 3707 RVA: 0x00026290 File Offset: 0x00024490
		// (set) Token: 0x06000E7C RID: 3708 RVA: 0x000262AB File Offset: 0x000244AB
		internal RouteCollection Routes
		{
			get
			{
				if (this._routes == null)
				{
					this._routes = RouteTable.Routes;
				}
				return this._routes;
			}
			set
			{
				this._routes = value;
			}
		}

		/// <summary>Enables processing of the result of an action method by a custom type that inherits from the <see cref="T:System.Web.Mvc.ActionResult" /> class.</summary>
		/// <param name="context">The context within which the result is executed.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="context" /> parameter is null.</exception>
		// Token: 0x06000E7D RID: 3709 RVA: 0x000262B4 File Offset: 0x000244B4
		public override void ExecuteResult(ControllerContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (context.IsChildAction)
			{
				throw new InvalidOperationException(MvcResources.RedirectAction_CannotRedirectInChildAction);
			}
			string text = UrlHelper.GenerateUrl(this.RouteName, null, null, this.RouteValues, this.Routes, context.RequestContext, false);
			if (string.IsNullOrEmpty(text))
			{
				throw new InvalidOperationException(MvcResources.Common_NoRouteMatched);
			}
			context.Controller.TempData.Keep();
			if (this.Permanent)
			{
				context.HttpContext.Response.RedirectPermanent(text, false);
				return;
			}
			context.HttpContext.Response.Redirect(text, false);
		}

		// Token: 0x040003CC RID: 972
		private RouteCollection _routes;
	}
}
