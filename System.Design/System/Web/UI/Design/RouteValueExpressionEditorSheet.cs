using System;
using System.ComponentModel;
using System.Design;

namespace System.Web.UI.Design
{
	/// <summary>Represents a design-time editor sheet for the properties of a <see langword="RouteValue" /> expression in the UI of a designer host at design time.</summary>
	// Token: 0x02000068 RID: 104
	public class RouteValueExpressionEditorSheet : ExpressionEditorSheet
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.RouteValueExpressionEditorSheet" /> class.</summary>
		/// <param name="expression">A <see langword="RouteValue" /> expression, used to initialize the expression editor sheet.</param>
		/// <param name="serviceProvider">A service provider implementation supplied by the designer host, used to obtain additional design-time services</param>
		// Token: 0x0600030D RID: 781 RVA: 0x000105E2 File Offset: 0x0000E7E2
		public RouteValueExpressionEditorSheet(string expression, IServiceProvider serviceProvider)
			: base(serviceProvider)
		{
			if (!string.IsNullOrEmpty(expression))
			{
				this.RouteValue = expression;
			}
		}

		/// <summary>Gets or sets the name of the URL parameter to be evaluated by the <see langword="RouteValue" /> expression.</summary>
		/// <returns>The name of the URL parameter to be evaluated by the <see langword="RouteValue" /> expression.</returns>
		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600030E RID: 782 RVA: 0x000105FA File Offset: 0x0000E7FA
		// (set) Token: 0x0600030F RID: 783 RVA: 0x00010610 File Offset: 0x0000E810
		[DefaultValue("")]
		[SRDescription("RouteValueExpressionEditorSheet_RouteValue")]
		public string RouteValue
		{
			get
			{
				if (this._routeValue == null)
				{
					return string.Empty;
				}
				return this._routeValue;
			}
			set
			{
				this._routeValue = value;
			}
		}

		/// <summary>Gets a value that indicates whether the <see langword="RouteValue" /> expression string is valid.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see langword="RouteValue" /> expression string is valid; otherwise <see langword="false" />.</returns>
		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000310 RID: 784 RVA: 0x00010619 File Offset: 0x0000E819
		public override bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.RouteValue);
			}
		}

		/// <summary>Returns a <see langword="RouteValue" /> expression that is formed by the expression editor sheet property values.</summary>
		/// <returns>The <see langword="RouteValue" /> expression string for the current settings in the sheet.</returns>
		// Token: 0x06000311 RID: 785 RVA: 0x00010629 File Offset: 0x0000E829
		public override string GetExpression()
		{
			return this.RouteValue;
		}

		// Token: 0x04000168 RID: 360
		private string _routeValue;
	}
}
