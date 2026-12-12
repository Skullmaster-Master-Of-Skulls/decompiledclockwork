using System;
using System.CodeDom;
using System.Web.Routing;
using System.Web.UI;

namespace System.Web.Compilation
{
	/// <summary>Creates a URL that corresponds to specified URL parameter values.</summary>
	// Token: 0x0200085D RID: 2141
	[ExpressionPrefix("Routes")]
	[ExpressionEditor("System.Web.UI.Design.RouteUrlExpressionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class RouteUrlExpressionBuilder : ExpressionBuilder
	{
		/// <summary>Gets a value that indicates whether an expression can be evaluated in a page that is not compiled.</summary>
		/// <returns>Always <see langword="true" />.</returns>
		// Token: 0x17001C72 RID: 7282
		// (get) Token: 0x06006544 RID: 25924 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool SupportsEvaluate
		{
			get
			{
				return true;
			}
		}

		/// <summary>Returns a code expression that is used to perform the property assignment in the generated page class.</summary>
		/// <param name="entry">The property that the expression is bound to.</param>
		/// <param name="parsedData">The object that represents parsed data as returned by <see cref="M:System.Web.Compilation.RouteUrlExpressionBuilder.TryParseRouteExpression(System.String,System.Web.Routing.RouteValueDictionary,System.String@)" />.</param>
		/// <param name="context">Properties for the control or page.</param>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> instance that is used in the property assignment.</returns>
		// Token: 0x06006545 RID: 25925 RVA: 0x00164519 File Offset: 0x00162719
		public override CodeExpression GetCodeExpression(BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context)
		{
			return new CodeMethodInvokeExpression(new CodeTypeReferenceExpression(base.GetType()), "GetRouteUrl", new CodeExpression[]
			{
				new CodeThisReferenceExpression(),
				new CodePrimitiveExpression(entry.Expression.Trim())
			});
		}

		/// <summary>Creates a URL that corresponds to specified URL parameter values and to a route URL format.</summary>
		/// <param name="target">Not used in this implementation.</param>
		/// <param name="entry">The property that the expression is bound to.</param>
		/// <param name="parsedData">Not used in this implementation.</param>
		/// <param name="context">Properties for the control or page.</param>
		/// <returns>The URL that corresponds to the specified URL parameter values and to the selected route. The route is selected by matching route URL patterns to the specified list of parameters. In case more than one route matches a specified list of parameters, a route name can also be specified to indicate which route to select.</returns>
		// Token: 0x06006546 RID: 25926 RVA: 0x00164551 File Offset: 0x00162751
		public override object EvaluateExpression(object target, BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context)
		{
			return RouteUrlExpressionBuilder.GetRouteUrl(context.TemplateControl, entry.Expression.Trim());
		}

		/// <summary>Parses an expression into a collection of route keys and values, and optionally into a route name.</summary>
		/// <param name="expression">The expression as specified in markup.</param>
		/// <param name="routeValues">The collection of route keys and their associated values.</param>
		/// <param name="routeName">When this method returns, contains a string that represents the name of the route, if <paramref name="expression" /> contains a route key named RouteName. This parameter is passed uninitialized.</param>
		/// <returns>
		///     <see langword="true" /> if parsing was successful; otherwise, <see langword="false" />.</returns>
		// Token: 0x06006547 RID: 25927 RVA: 0x0016456C File Offset: 0x0016276C
		public static bool TryParseRouteExpression(string expression, RouteValueDictionary routeValues, out string routeName)
		{
			routeName = null;
			if (string.IsNullOrEmpty(expression))
			{
				return false;
			}
			string[] array = expression.Split(new char[] { ',' });
			foreach (string text in array)
			{
				string[] array3 = text.Split(new char[] { '=' });
				if (array3.Length != 2)
				{
					return false;
				}
				string text2 = array3[0].Trim();
				string text3 = array3[1].Trim();
				if (string.IsNullOrEmpty(text2))
				{
					return false;
				}
				if (text2.Equals("RouteName", StringComparison.OrdinalIgnoreCase))
				{
					routeName = text3;
				}
				else
				{
					routeValues[text2] = text3;
				}
			}
			return true;
		}

		/// <summary>Creates a URL that corresponds to specified route keys for a route URL format.</summary>
		/// <param name="control">The control that the expression is bound to.</param>
		/// <param name="expression">The expression as specified in markup.</param>
		/// <returns>The URL that corresponds to the route URL format of the current <see cref="T:System.Web.Routing.Route" /> object.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="control" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The method was unable to parse the expression that was specified in markup. For more information, see <see cref="M:System.Web.Compilation.RouteUrlExpressionBuilder.TryParseRouteExpression(System.String,System.Web.Routing.RouteValueDictionary,System.String@)" />.</exception>
		// Token: 0x06006548 RID: 25928 RVA: 0x0016460C File Offset: 0x0016280C
		public static string GetRouteUrl(Control control, string expression)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			string text = null;
			RouteValueDictionary routeValueDictionary = new RouteValueDictionary();
			if (RouteUrlExpressionBuilder.TryParseRouteExpression(expression, routeValueDictionary, out text))
			{
				return control.GetRouteUrl(text, routeValueDictionary);
			}
			throw new InvalidOperationException(SR.GetString("RouteUrlExpression_InvalidExpression"));
		}
	}
}
