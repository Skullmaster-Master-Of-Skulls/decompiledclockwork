using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web.Routing;

namespace System.Web.Mvc.Routing
{
	/// <summary>Builds <see cref="T:System.Web.Routing.Route" /> instances based on route information.</summary>
	// Token: 0x0200009C RID: 156
	[Obsolete("Obsolete, do not use. To create custom Routes with attribute routing, use System.Web.Mvc.Routing.RouteFactoryAttribute")]
	public class RouteBuilder
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.Routing.RouteBuilder" /> class using the default inline constraint resolver.</summary>
		// Token: 0x06000461 RID: 1121 RVA: 0x0000CD38 File Offset: 0x0000AF38
		public RouteBuilder()
			: this(new DefaultInlineConstraintResolver())
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.Routing.RouteBuilder" /> class.</summary>
		/// <param name="constraintResolver">The <see cref="T:System.Web.Mvc.Routing.IInlineConstraintResolver" /> to use for resolving inline constraints.</param>
		// Token: 0x06000462 RID: 1122 RVA: 0x0000CD45 File Offset: 0x0000AF45
		public RouteBuilder(IInlineConstraintResolver constraintResolver)
		{
			if (constraintResolver == null)
			{
				throw Error.ArgumentNull("constraintResolver");
			}
			this.ConstraintResolver = constraintResolver;
		}

		/// <summary>Gets the resolver for resolving inline constraints.</summary>
		/// <returns>The resolver for resolving inline constraints.</returns>
		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x0000CD62 File Offset: 0x0000AF62
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x0000CD6A File Offset: 0x0000AF6A
		public IInlineConstraintResolver ConstraintResolver { get; private set; }

		/// <summary>Builds an <see cref="T:System.Web.Routing.Route" /> for a particular action.</summary>
		/// <returns>The generated route.</returns>
		/// <param name="routeTemplate">The tokenized route template for the route.</param>
		/// <param name="controllerDescriptor">The controller the route attribute has been applied on.</param>
		// Token: 0x06000465 RID: 1125 RVA: 0x0000CD74 File Offset: 0x0000AF74
		public Route BuildDirectRoute(string routeTemplate, ControllerDescriptor controllerDescriptor)
		{
			if (routeTemplate == null)
			{
				throw Error.ArgumentNull("routeTemplate");
			}
			if (controllerDescriptor == null)
			{
				throw Error.ArgumentNull("controllerDescriptor");
			}
			string controllerName = controllerDescriptor.ControllerName;
			RouteAreaAttribute areaFrom = controllerDescriptor.GetAreaFrom();
			string areaName = controllerDescriptor.GetAreaName(areaFrom);
			RouteValueDictionary routeValueDictionary = new RouteValueDictionary { { "controller", controllerName } };
			Type controllerType = controllerDescriptor.ControllerType;
			RouteValueDictionary routeValueDictionary2 = new RouteValueDictionary();
			if (areaName != null)
			{
				routeValueDictionary2.Add("area", areaName);
				routeValueDictionary2.Add("UseNamespaceFallback", false);
				if (controllerType != null)
				{
					routeValueDictionary2.Add("Namespaces", new string[] { controllerType.Namespace });
				}
			}
			RouteValueDictionary routeValueDictionary3 = new RouteValueDictionary();
			string text = InlineRouteTemplateParser.ParseRouteTemplate(routeTemplate, routeValueDictionary, routeValueDictionary3, this.ConstraintResolver);
			return new Route(text, new MvcRouteHandler())
			{
				Defaults = routeValueDictionary,
				Constraints = routeValueDictionary3,
				DataTokens = routeValueDictionary2
			};
		}

		/// <summary>Builds an <see cref="T:System.Web.Routing.Route" /> for a particular action.</summary>
		/// <returns>The generated <see cref="T:System.Web.Routing.Route" />.</returns>
		/// <param name="routeTemplate">The tokenized route template for the route.</param>
		/// <param name="allowedMethods">The HTTP methods supported by the route. A null value specify that all possible methods are supported.</param>
		/// <param name="controllerName">The name of the associated controller.</param>
		/// <param name="actionName">The name of the associated action.</param>
		/// <param name="targetMethod">The method that the route attribute has been applied on.</param>
		// Token: 0x06000466 RID: 1126 RVA: 0x0000CE6C File Offset: 0x0000B06C
		public Route BuildDirectRoute(string routeTemplate, IEnumerable<string> allowedMethods, string controllerName, string actionName, MethodInfo targetMethod, string areaName)
		{
			if (routeTemplate == null)
			{
				throw Error.ArgumentNull("routeTemplate");
			}
			if (controllerName == null)
			{
				throw Error.ArgumentNull("controllerName");
			}
			if (actionName == null)
			{
				throw Error.ArgumentNull("actionName");
			}
			RouteValueDictionary routeValueDictionary = new RouteValueDictionary
			{
				{ "controller", controllerName },
				{ "action", actionName }
			};
			RouteValueDictionary routeValueDictionary2 = new RouteValueDictionary();
			if (allowedMethods != null)
			{
				string[] array = allowedMethods.ToArray<string>();
				if (array.Length > 0)
				{
					routeValueDictionary2.Add("httpMethod", new HttpMethodConstraint(array));
				}
			}
			RouteValueDictionary routeValueDictionary3 = new RouteValueDictionary();
			if (areaName != null)
			{
				routeValueDictionary3.Add("area", areaName);
				routeValueDictionary3.Add("UseNamespaceFallback", false);
				if (targetMethod.DeclaringType != null)
				{
					routeValueDictionary3.Add("Namespaces", new string[] { targetMethod.DeclaringType.Namespace });
				}
			}
			string text = InlineRouteTemplateParser.ParseRouteTemplate(routeTemplate, routeValueDictionary, routeValueDictionary2, this.ConstraintResolver);
			return this.BuildDirectRoute(routeValueDictionary, routeValueDictionary2, routeValueDictionary3, text, targetMethod);
		}

		/// <summary>Builds an <see cref="T:System.Web.Routing.Route" />.</summary>
		/// <returns>The generated <see cref="T:System.Web.Routing.Route" />.</returns>
		/// <param name="defaults">The route defaults.</param>
		/// <param name="constraints">The route constraints.</param>
		/// <param name="routeTemplate">The detokenized route template.</param>
		/// <param name="targetMethod">The method that the route attribute has been applied on.</param>
		// Token: 0x06000467 RID: 1127 RVA: 0x0000CF6C File Offset: 0x0000B16C
		public virtual Route BuildDirectRoute(RouteValueDictionary defaults, RouteValueDictionary constraints, RouteValueDictionary dataTokens, string routeTemplate, MethodInfo targetMethod)
		{
			return new Route(routeTemplate, new MvcRouteHandler())
			{
				Defaults = defaults,
				Constraints = constraints,
				DataTokens = dataTokens
			};
		}
	}
}
