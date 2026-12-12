using System;

namespace System.Web.Mvc
{
	/// <summary>Encapsulates the information that is required for using an <see cref="T:System.Web.Mvc.AuthorizeAttribute" /> attribute.</summary>
	// Token: 0x02000127 RID: 295
	public class AuthorizationContext : ControllerContext
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.AuthorizationContext" /> class.</summary>
		// Token: 0x060007BE RID: 1982 RVA: 0x00014EC1 File Offset: 0x000130C1
		public AuthorizationContext()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.AuthorizationContext" /> class using the specified controller context.</summary>
		/// <param name="controllerContext">The context within which the result is executed. The context information includes the controller, HTTP content, request context, and route data.</param>
		// Token: 0x060007BF RID: 1983 RVA: 0x00014EC9 File Offset: 0x000130C9
		[Obsolete("The recommended alternative is the constructor AuthorizationContext(ControllerContext controllerContext, ActionDescriptor actionDescriptor).")]
		public AuthorizationContext(ControllerContext controllerContext)
			: base(controllerContext)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.AuthorizationContext" /> class using the specified controller context and action descriptor.</summary>
		/// <param name="controllerContext">The context in which the result is executed. The context information includes the controller, HTTP content, request context, and route data.</param>
		/// <param name="actionDescriptor">An object that provides information about an action method, such as its name, controller, parameters, attributes, and filters.</param>
		// Token: 0x060007C0 RID: 1984 RVA: 0x00014ED2 File Offset: 0x000130D2
		public AuthorizationContext(ControllerContext controllerContext, ActionDescriptor actionDescriptor)
			: base(controllerContext)
		{
			if (actionDescriptor == null)
			{
				throw new ArgumentNullException("actionDescriptor");
			}
			this.ActionDescriptor = actionDescriptor;
		}

		/// <summary>Provides information about the action method that is marked by the <see cref="T:System.Web.Mvc.AuthorizeAttribute" /> attribute, such as its name, controller, parameters, attributes, and filters.</summary>
		/// <returns>The action descriptor for the action method that is marked by the <see cref="T:System.Web.Mvc.AuthorizeAttribute" /> attribute.</returns>
		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060007C1 RID: 1985 RVA: 0x00014EF0 File Offset: 0x000130F0
		// (set) Token: 0x060007C2 RID: 1986 RVA: 0x00014EF8 File Offset: 0x000130F8
		public virtual ActionDescriptor ActionDescriptor { get; set; }

		/// <summary>Gets or sets the result that is returned by an action method.</summary>
		/// <returns>The result that is returned by an action method.</returns>
		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060007C3 RID: 1987 RVA: 0x00014F01 File Offset: 0x00013101
		// (set) Token: 0x060007C4 RID: 1988 RVA: 0x00014F09 File Offset: 0x00013109
		public ActionResult Result { get; set; }
	}
}
