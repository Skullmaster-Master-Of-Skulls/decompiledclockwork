using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Controllers;
using System.Web.Http.Properties;

namespace System.Web.Http.Routing
{
	/// <summary>Represents a context that supports creating a direct route.</summary>
	// Token: 0x0200000E RID: 14
	public class DirectRouteFactoryContext
	{
		/// <summary>Initializes a new instance of the<see cref="T:System.Web.Http.Routing.DirectRouteFactoryContext" /> class.</summary>
		/// <param name="prefix">The route prefix, if any, defined by the controller.</param>
		/// <param name="actions">The action descriptors to which to create a route.</param>
		/// <param name="inlineConstraintResolver">The inline constraint resolver.</param>
		/// <param name="targetIsAction">A value indicating whether the route is configured at the action or controller level.</param>
		// Token: 0x06000071 RID: 113 RVA: 0x00003404 File Offset: 0x00001604
		public DirectRouteFactoryContext(string prefix, IReadOnlyCollection<HttpActionDescriptor> actions, IInlineConstraintResolver inlineConstraintResolver, bool targetIsAction)
		{
			if (actions == null)
			{
				throw new ArgumentNullException("actions");
			}
			if (inlineConstraintResolver == null)
			{
				throw new ArgumentNullException("inlineConstraintResolver");
			}
			this._prefix = prefix;
			this._actions = actions;
			this._inlineConstraintResolver = inlineConstraintResolver;
			HttpActionDescriptor httpActionDescriptor = actions.FirstOrDefault<HttpActionDescriptor>();
			if (httpActionDescriptor != null)
			{
				this._actionName = httpActionDescriptor.ActionName;
			}
			this._targetIsAction = targetIsAction;
		}

		/// <summary>Gets the route prefix, if any, defined by the controller.</summary>
		/// <returns>The route prefix, if any, defined by the controller.</returns>
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00003466 File Offset: 0x00001666
		public string Prefix
		{
			get
			{
				return this._prefix;
			}
		}

		/// <summary>Gets the action descriptors to which to create a route.</summary>
		/// <returns>The action descriptors to which to create a route.</returns>
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000073 RID: 115 RVA: 0x0000346E File Offset: 0x0000166E
		public IReadOnlyCollection<HttpActionDescriptor> Actions
		{
			get
			{
				return this._actions;
			}
		}

		/// <summary>Gets the inline constraint resolver.</summary>
		/// <returns>The inline constraint resolver.</returns>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00003476 File Offset: 0x00001676
		public IInlineConstraintResolver InlineConstraintResolver
		{
			get
			{
				return this._inlineConstraintResolver;
			}
		}

		/// <summary>Gets a value indicating whether the route is configured at the action or controller level.</summary>
		/// <returns>true when the route is configured at the action level; otherwise false (if the route is configured at the controller level).</returns>
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000075 RID: 117 RVA: 0x0000347E File Offset: 0x0000167E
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
		// Token: 0x06000076 RID: 118 RVA: 0x00003486 File Offset: 0x00001686
		public IDirectRouteBuilder CreateBuilder(string template)
		{
			return this.CreateBuilderInternal(template);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000348F File Offset: 0x0000168F
		internal virtual IDirectRouteBuilder CreateBuilderInternal(string template)
		{
			return this.CreateBuilder(template, this._inlineConstraintResolver);
		}

		/// <summary>Creates a route builder that can build a route matching this context.</summary>
		/// <returns>A route builder that can build a route matching this context.</returns>
		/// <param name="template">The route template.</param>
		/// <param name="constraintResolver">The inline constraint resolver to use, if any; otherwise, null.</param>
		// Token: 0x06000078 RID: 120 RVA: 0x000034A0 File Offset: 0x000016A0
		public IDirectRouteBuilder CreateBuilder(string template, IInlineConstraintResolver constraintResolver)
		{
			DirectRouteBuilder directRouteBuilder = new DirectRouteBuilder(this._actions, this._targetIsAction);
			string text = DirectRouteFactoryContext.BuildRouteTemplate(this._prefix, template);
			this.ValidateTemplate(text);
			if (constraintResolver != null)
			{
				HttpRouteValueDictionary httpRouteValueDictionary = new HttpRouteValueDictionary();
				HttpRouteValueDictionary httpRouteValueDictionary2 = new HttpRouteValueDictionary();
				string text2 = InlineRouteTemplateParser.ParseRouteTemplate(text, httpRouteValueDictionary, httpRouteValueDictionary2, constraintResolver);
				HttpParsedRoute httpParsedRoute = RouteParser.Parse(text2);
				decimal num = RoutePrecedence.Compute(httpParsedRoute, httpRouteValueDictionary2);
				directRouteBuilder.Defaults = httpRouteValueDictionary;
				directRouteBuilder.Constraints = httpRouteValueDictionary2;
				directRouteBuilder.Template = text2;
				directRouteBuilder.Precedence = num;
				directRouteBuilder.ParsedRoute = httpParsedRoute;
			}
			else
			{
				directRouteBuilder.Template = text;
			}
			return directRouteBuilder;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00003530 File Offset: 0x00001730
		private static string BuildRouteTemplate(string routePrefix, string routeTemplate)
		{
			if (string.IsNullOrEmpty(routeTemplate))
			{
				return routePrefix ?? string.Empty;
			}
			if (routeTemplate.StartsWith("~/", StringComparison.Ordinal))
			{
				return routeTemplate.Substring(2);
			}
			if (string.IsNullOrEmpty(routePrefix))
			{
				return routeTemplate;
			}
			return routePrefix + '/' + routeTemplate;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003580 File Offset: 0x00001780
		private void ValidateTemplate(string template)
		{
			if (template != null && template.StartsWith("/", StringComparison.Ordinal))
			{
				string text = Error.Format(SRResources.AttributeRoutes_InvalidTemplate, new object[] { template, this._actionName });
				throw new InvalidOperationException(text);
			}
		}

		// Token: 0x04000019 RID: 25
		private readonly string _actionName;

		// Token: 0x0400001A RID: 26
		private readonly string _prefix;

		// Token: 0x0400001B RID: 27
		private readonly IReadOnlyCollection<HttpActionDescriptor> _actions;

		// Token: 0x0400001C RID: 28
		private readonly IInlineConstraintResolver _inlineConstraintResolver;

		// Token: 0x0400001D RID: 29
		private readonly bool _targetIsAction;
	}
}
