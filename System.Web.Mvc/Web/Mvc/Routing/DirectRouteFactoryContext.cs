using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.Mvc.Properties;
using System.Web.Routing;

namespace System.Web.Mvc.Routing
{
	/// <summary>Represents a context that supports creating a direct route.</summary>
	// Token: 0x02000009 RID: 9
	public class DirectRouteFactoryContext
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.Routing.DirectRouteFactoryContext" /> class.</summary>
		/// <param name="areaPrefix">The route prefix, if any, defined by the area.</param>
		/// <param name="controllerPrefix">The route prefix, if any, defined by the controller.</param>
		/// <param name="actions">The action descriptors to which to create a route.</param>
		/// <param name="inlineConstraintResolver">The inline constraint resolver.</param>
		/// <param name="targetIsAction">A value indicating whether the route is configured at the action or controller level.</param>
		// Token: 0x06000049 RID: 73 RVA: 0x00002CF0 File Offset: 0x00000EF0
		public DirectRouteFactoryContext(string areaPrefix, string controllerPrefix, IReadOnlyCollection<ActionDescriptor> actions, IInlineConstraintResolver inlineConstraintResolver, bool targetIsAction)
		{
			if (actions == null)
			{
				throw new ArgumentNullException("actions");
			}
			if (inlineConstraintResolver == null)
			{
				throw new ArgumentNullException("inlineConstraintResolver");
			}
			this._areaPrefix = areaPrefix;
			this._controllerPrefix = controllerPrefix;
			this._actions = actions;
			this._inlineConstraintResolver = inlineConstraintResolver;
			ActionDescriptor actionDescriptor = actions.FirstOrDefault<ActionDescriptor>();
			if (actionDescriptor != null)
			{
				this._actionName = actionDescriptor.ActionName;
				ControllerDescriptor controllerDescriptor = actionDescriptor.ControllerDescriptor;
				if (controllerDescriptor != null)
				{
					this._controllerName = controllerDescriptor.ControllerName;
				}
			}
			this._targetIsAction = targetIsAction;
		}

		/// <summary>Gets the route prefix, if any, defined by the area.</summary>
		/// <returns>The route prefix, if any, defined by the area.</returns>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00002D71 File Offset: 0x00000F71
		public string AreaPrefix
		{
			get
			{
				return this._areaPrefix;
			}
		}

		/// <summary>Gets the route prefix, if any, defined by the controller.</summary>
		/// <returns>The route prefix, if any, defined by the controller.</returns>
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00002D79 File Offset: 0x00000F79
		public string ControllerPrefix
		{
			get
			{
				return this._controllerPrefix;
			}
		}

		/// <summary>Gets the action descriptors to which to create a route.</summary>
		/// <returns>The action descriptors to which to create a route.</returns>
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00002D81 File Offset: 0x00000F81
		public IReadOnlyCollection<ActionDescriptor> Actions
		{
			get
			{
				return this._actions;
			}
		}

		/// <summary>Gets the inline constraint resolver.</summary>
		/// <returns>The inline constraint resolver.</returns>
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00002D89 File Offset: 0x00000F89
		public IInlineConstraintResolver InlineConstraintResolver
		{
			get
			{
				return this._inlineConstraintResolver;
			}
		}

		/// <summary>Gets a value indicating whether the route is configured at the action or controller level.</summary>
		/// <returns>true when the route is configured at the action level; otherwise false if the route is configured at the controller level.</returns>
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00002D91 File Offset: 0x00000F91
		public bool TargetIsAction
		{
			get
			{
				return this._targetIsAction;
			}
		}

		/// <summary>Creates a route builder that can build a route matching this context.</summary>
		/// <returns>A route builder that can build a route matching this context.</returns>
		/// <param name="template">The route template.</param>
		// Token: 0x0600004F RID: 79 RVA: 0x00002D99 File Offset: 0x00000F99
		public IDirectRouteBuilder CreateBuilder(string template)
		{
			return this.CreateBuilderInternal(template);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002DA2 File Offset: 0x00000FA2
		internal virtual IDirectRouteBuilder CreateBuilderInternal(string template)
		{
			return this.CreateBuilder(template, this._inlineConstraintResolver);
		}

		/// <summary>Creates a route builder that can build a route matching this context.</summary>
		/// <returns>A route builder that can build a route matching this context.</returns>
		/// <param name="template">The route template.</param>
		/// <param name="constraintResolver">The inline constraint resolver to use, if any; otherwise, null.</param>
		// Token: 0x06000051 RID: 81 RVA: 0x00002DB4 File Offset: 0x00000FB4
		public IDirectRouteBuilder CreateBuilder(string template, IInlineConstraintResolver constraintResolver)
		{
			DirectRouteBuilder directRouteBuilder = new DirectRouteBuilder(this._actions, this._targetIsAction);
			string text = DirectRouteFactoryContext.BuildRouteTemplate(this._areaPrefix, this._controllerPrefix, template ?? string.Empty);
			this.ValidateTemplate(text);
			if (constraintResolver != null)
			{
				RouteValueDictionary routeValueDictionary = new RouteValueDictionary();
				RouteValueDictionary routeValueDictionary2 = new RouteValueDictionary();
				string text2 = InlineRouteTemplateParser.ParseRouteTemplate(text, routeValueDictionary, routeValueDictionary2, constraintResolver);
				ParsedRoute parsedRoute = RouteParser.Parse(text2);
				decimal num = RoutePrecedence.Compute(parsedRoute, routeValueDictionary2);
				directRouteBuilder.Defaults = routeValueDictionary;
				directRouteBuilder.Constraints = routeValueDictionary2;
				directRouteBuilder.Template = text2;
				directRouteBuilder.Precedence = num;
				directRouteBuilder.ParsedRoute = parsedRoute;
			}
			else
			{
				directRouteBuilder.Template = text;
			}
			return directRouteBuilder;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002E54 File Offset: 0x00001054
		internal static string BuildRouteTemplate(string areaPrefix, string prefix, string template)
		{
			if (template != null && template.StartsWith("~/", StringComparison.Ordinal))
			{
				return template.Substring(2);
			}
			if (prefix == null && areaPrefix == null)
			{
				return template;
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (areaPrefix != null)
			{
				stringBuilder.Append(areaPrefix);
			}
			if (!string.IsNullOrEmpty(prefix))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append('/');
				}
				stringBuilder.Append(prefix);
			}
			if (!string.IsNullOrEmpty(template))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append('/');
				}
				stringBuilder.Append(template);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002EE0 File Offset: 0x000010E0
		private void ValidateTemplate(string template)
		{
			if (template != null && template.StartsWith("/", StringComparison.Ordinal))
			{
				string text = Error.Format(MvcResources.RouteTemplate_CannotStart_WithForwardSlash, new object[] { template, this._actionName, this._controllerName });
				throw new InvalidOperationException(text);
			}
		}

		// Token: 0x04000010 RID: 16
		private readonly string _actionName;

		// Token: 0x04000011 RID: 17
		private readonly string _controllerName;

		// Token: 0x04000012 RID: 18
		private readonly string _areaPrefix;

		// Token: 0x04000013 RID: 19
		private readonly string _controllerPrefix;

		// Token: 0x04000014 RID: 20
		private readonly IReadOnlyCollection<ActionDescriptor> _actions;

		// Token: 0x04000015 RID: 21
		private readonly IInlineConstraintResolver _inlineConstraintResolver;

		// Token: 0x04000016 RID: 22
		private readonly bool _targetIsAction;
	}
}
