using System;
using System.Design;
using System.Web.Compilation;
using System.Web.Routing;

namespace System.Web.UI.Design
{
	/// <summary>Provides properties and methods for composing a <see langword="RouteURL" /> expression at design time.</summary>
	// Token: 0x02000065 RID: 101
	public class RouteUrlExpressionEditor : ExpressionEditor
	{
		/// <summary>Evaluates a <see langword="RouteUrl" /> expression and provides the design-time value.</summary>
		/// <param name="expression">A <see langword="RouteUrl" /> expression to evaluate. The expression does not include the <see langword="RouteUrl" /> expression prefix.</param>
		/// <param name="parseTimeData">An object that contains additional parsing information for evaluating the expression.</param>
		/// <param name="propertyType">The type of the control property.</param>
		/// <param name="serviceProvider">A service provider implementation supplied by the designer host that is used to obtain additional design-time services.</param>
		/// <returns>The URL for the specified route and route parameter values if the expression evaluation succeeded; otherwise, <see langword="null" />.</returns>
		// Token: 0x06000300 RID: 768 RVA: 0x000103FC File Offset: 0x0000E5FC
		public override object EvaluateExpression(string expression, object parseTimeData, Type propertyType, IServiceProvider serviceProvider)
		{
			string text = null;
			RouteValueDictionary routeValueDictionary = new RouteValueDictionary();
			if (RouteUrlExpressionBuilder.TryParseRouteExpression(expression, routeValueDictionary, out text))
			{
				return "RouteUrl: " + expression;
			}
			return SR.GetString("RouteUrlExpressionEditor_InvalidExpression");
		}

		/// <summary>Returns an expression editor sheet for a <see langword="RouteUrl" /> expression.</summary>
		/// <param name="expression">The expression string that is used to initialize the expression editor sheet. The expression does not include the <see langword="RouteUrl" /> expression prefix.</param>
		/// <param name="serviceProvider">A service provider implementation supplied by the designer host that is used to obtain additional design-time services.</param>
		/// <returns>A <see cref="T:System.Web.UI.Design.RouteUrlExpressionEditorSheet" /> instance that defines the <see langword="RouteUrl" /> expression properties.</returns>
		// Token: 0x06000301 RID: 769 RVA: 0x00010432 File Offset: 0x0000E632
		public override ExpressionEditorSheet GetExpressionEditorSheet(string expression, IServiceProvider serviceProvider)
		{
			return new RouteUrlExpressionEditorSheet(expression, serviceProvider);
		}
	}
}
