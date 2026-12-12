using System;
using System.ComponentModel;
using System.Data;
using System.Web.Routing;

namespace System.Web.UI.WebControls
{
	/// <summary>Binds the value of a URL segment to a parameter object.</summary>
	// Token: 0x020004BD RID: 1213
	[DefaultProperty("RouteKey")]
	public class RouteParameter : Parameter
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.RouteParameter" /> class. </summary>
		// Token: 0x06003C85 RID: 15493 RVA: 0x00090A88 File Offset: 0x0008EC88
		public RouteParameter()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.RouteParameter" /> class by using the specified name for the parameter and the specified key for route data. </summary>
		/// <param name="name">The name of the parameter instance.</param>
		/// <param name="routeKey">The name of the route segment that contains the value for the parameter.</param>
		// Token: 0x06003C86 RID: 15494 RVA: 0x000C41A5 File Offset: 0x000C23A5
		public RouteParameter(string name, string routeKey)
			: base(name)
		{
			this.RouteKey = routeKey;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.RouteParameter" /> class by using the specified name and database type for the parameter, and by using the specified key for the route data. </summary>
		/// <param name="name">The name of the parameter instance.</param>
		/// <param name="dbType">The database type of the parameter instance.</param>
		/// <param name="routeKey">The name of the route segment that contains the value for the parameter.</param>
		// Token: 0x06003C87 RID: 15495 RVA: 0x000C41B5 File Offset: 0x000C23B5
		public RouteParameter(string name, DbType dbType, string routeKey)
			: base(name, dbType)
		{
			this.RouteKey = routeKey;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.RouteParameter" /> class by using the specified name and type for the parameter, and by using the specified key for the route data. </summary>
		/// <param name="name">The name of the parameter instance.</param>
		/// <param name="type">The type that the parameter represents.</param>
		/// <param name="routeKey">The name of the route segment that contains the value for the parameter.</param>
		// Token: 0x06003C88 RID: 15496 RVA: 0x000C41C6 File Offset: 0x000C23C6
		public RouteParameter(string name, TypeCode type, string routeKey)
			: base(name, type)
		{
			this.RouteKey = routeKey;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.RouteParameter" /> class by using the values of the specified instance. </summary>
		/// <param name="original">An object from which the current instance is initialized.</param>
		// Token: 0x06003C89 RID: 15497 RVA: 0x000C41D7 File Offset: 0x000C23D7
		protected RouteParameter(RouteParameter original)
			: base(original)
		{
			this.RouteKey = original.RouteKey;
		}

		/// <summary>Gets or sets the name of the route segment from which to retrieve the value for the route parameter.</summary>
		/// <returns>The name of the route segment that contains the value for the parameter.</returns>
		// Token: 0x170011AF RID: 4527
		// (get) Token: 0x06003C8A RID: 15498 RVA: 0x000C41EC File Offset: 0x000C23EC
		// (set) Token: 0x06003C8B RID: 15499 RVA: 0x000C4219 File Offset: 0x000C2419
		[DefaultValue("")]
		[WebCategory("Parameter")]
		[WebSysDescription("RouteParameter_RouteKey")]
		public string RouteKey
		{
			get
			{
				object obj = base.ViewState["RouteKey"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				if (this.RouteKey != value)
				{
					base.ViewState["RouteKey"] = value;
					base.OnParameterChanged();
				}
			}
		}

		/// <summary>Returns a duplicate of the current <see cref="T:System.Web.UI.WebControls.RouteParameter" /> instance.</summary>
		/// <returns>An object that is a duplicate of the current one.</returns>
		// Token: 0x06003C8C RID: 15500 RVA: 0x000C4240 File Offset: 0x000C2440
		protected override Parameter Clone()
		{
			return new RouteParameter(this);
		}

		/// <summary>Evaluates the request URL and returns the value of the parameter.</summary>
		/// <param name="context">The current <see cref="T:System.Web.HttpContext" /> instance of the request.</param>
		/// <param name="control">The control that the parameter is bound to.</param>
		/// <returns>The current value of the parameter.</returns>
		// Token: 0x06003C8D RID: 15501 RVA: 0x000C4248 File Offset: 0x000C2448
		protected internal override object Evaluate(HttpContext context, Control control)
		{
			if (context == null || context.Request == null || control == null)
			{
				return null;
			}
			RouteData routeData = control.Page.RouteData;
			if (routeData == null)
			{
				return null;
			}
			return routeData.Values[this.RouteKey];
		}
	}
}
