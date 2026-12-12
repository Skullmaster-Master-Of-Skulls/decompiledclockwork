using System;

namespace System.Web.UI.Design
{
	/// <summary>Provides properties and methods for composing a <see langword="RouteValue" /> expression at design time.</summary>
	// Token: 0x02000067 RID: 103
	public class RouteValueExpressionEditor : ExpressionEditor
	{
		/// <summary>Evaluates a <see langword="RouteValue" /> expression and provides the design-time value.</summary>
		/// <param name="expression">A <see langword="RouteValue" /> expression to evaluate. The expression does not include the <see langword="RouteValue" /> expression prefix.</param>
		/// <param name="parseTimeData">An object that contains additional parsing information that is used to evaluate the expression.</param>
		/// <param name="propertyType">The type of the control property.</param>
		/// <param name="serviceProvider">A service provider implementation that is supplied by the designer host and that is used to obtain additional design-time services.</param>
		/// <returns>The value of the specified URL parameter if the expression evaluation succeeded; otherwise, <see langword="null" />.</returns>
		// Token: 0x0600030A RID: 778 RVA: 0x000105CC File Offset: 0x0000E7CC
		public override object EvaluateExpression(string expression, object parseTimeData, Type propertyType, IServiceProvider serviceProvider)
		{
			return "RouteValue: " + expression;
		}

		/// <summary>Returns an expression editor sheet for a <see langword="RouteValue" /> expression.</summary>
		/// <param name="expression">The expression string that is used to initialize the expression editor sheet. The expression does not include the <see langword="RouteValue" /> expression prefix.</param>
		/// <param name="serviceProvider">A service provider implementation that is supplied by the designer host and that is used to obtain additional design-time services.</param>
		/// <returns>A <see cref="T:System.Web.UI.Design.RouteValueExpressionEditorSheet" /> instance that defines the <see langword="RouteValue" /> expression properties.</returns>
		// Token: 0x0600030B RID: 779 RVA: 0x000105D9 File Offset: 0x0000E7D9
		public override ExpressionEditorSheet GetExpressionEditorSheet(string expression, IServiceProvider serviceProvider)
		{
			return new RouteValueExpressionEditorSheet(expression, serviceProvider);
		}
	}
}
