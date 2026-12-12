using System;
using System.ComponentModel;
using System.Design;
using System.Text;
using System.Web.Compilation;
using System.Web.Routing;

namespace System.Web.UI.Design
{
	/// <summary>Represents a design-time editor sheet for the properties of a <see langword="RouteUrl" /> expression in the UI of a designer host at design time.</summary>
	// Token: 0x02000066 RID: 102
	public class RouteUrlExpressionEditorSheet : ExpressionEditorSheet
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.RouteUrlExpressionEditorSheet" /> class.</summary>
		/// <param name="expression">A <see langword="RouteUrl" /> expression, used to initialize the expression editor sheet.</param>
		/// <param name="serviceProvider">A service provider implementation supplied by the designer host, used to obtain additional design-time services.</param>
		// Token: 0x06000303 RID: 771 RVA: 0x0001043C File Offset: 0x0000E63C
		public RouteUrlExpressionEditorSheet(string expression, IServiceProvider serviceProvider)
			: base(serviceProvider)
		{
			if (!string.IsNullOrEmpty(expression))
			{
				string text = null;
				RouteValueDictionary routeValueDictionary = new RouteValueDictionary();
				if (RouteUrlExpressionBuilder.TryParseRouteExpression(expression, routeValueDictionary, out text))
				{
					this.RouteName = text;
					StringBuilder stringBuilder = new StringBuilder();
					foreach (string text2 in routeValueDictionary.Keys)
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append(",");
						}
						stringBuilder.Append(text2).Append("=").Append(routeValueDictionary[text2]);
					}
					this.RouteValues = stringBuilder.ToString();
				}
			}
		}

		/// <summary>Gets or sets the name of the route that a URL is to be generated for.</summary>
		/// <returns>The name of the route that a URL is to be generated for.</returns>
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000304 RID: 772 RVA: 0x000104FC File Offset: 0x0000E6FC
		// (set) Token: 0x06000305 RID: 773 RVA: 0x00010512 File Offset: 0x0000E712
		[DefaultValue("")]
		[SRDescription("RouteUrlExpressionEditorSheet_RouteName")]
		public string RouteName
		{
			get
			{
				if (this._routeName == null)
				{
					return string.Empty;
				}
				return this._routeName;
			}
			set
			{
				this._routeName = value;
			}
		}

		/// <summary>Gets or sets the URL parameter names and values that are to be used to generate a URL from a route.</summary>
		/// <returns>The URL parameter names and values that are to be used to generate a URL from a route.</returns>
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000306 RID: 774 RVA: 0x0001051B File Offset: 0x0000E71B
		// (set) Token: 0x06000307 RID: 775 RVA: 0x00010531 File Offset: 0x0000E731
		[DefaultValue("")]
		[SRDescription("RouteUrlExpressionEditorSheet_RouteValues")]
		public string RouteValues
		{
			get
			{
				if (this._routeValues == null)
				{
					return string.Empty;
				}
				return this._routeValues;
			}
			set
			{
				this._routeValues = value;
			}
		}

		/// <summary>Gets a value that indicates whether the <see langword="RouteUrl" /> expression string is valid.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see langword="RouteUrl" /> expression string is valid; otherwise <see langword="false" />.</returns>
		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000308 RID: 776 RVA: 0x0001053C File Offset: 0x0000E73C
		public override bool IsValid
		{
			get
			{
				string text = null;
				RouteValueDictionary routeValueDictionary = new RouteValueDictionary();
				return RouteUrlExpressionBuilder.TryParseRouteExpression(this.GetExpression(), routeValueDictionary, out text);
			}
		}

		/// <summary>Returns a <see langword="RouteUrl" /> expression that is formed by the expression editor sheet property values.</summary>
		/// <returns>The <see langword="RouteUrl" /> expression string for the current settings in the sheet.</returns>
		// Token: 0x06000309 RID: 777 RVA: 0x00010560 File Offset: 0x0000E760
		public override string GetExpression()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(this.RouteName))
			{
				stringBuilder.Append("RouteName=").Append(this.RouteName);
			}
			if (!string.IsNullOrEmpty(this.RouteValues))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(this.RouteValues);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000166 RID: 358
		private string _routeName;

		// Token: 0x04000167 RID: 359
		private string _routeValues;
	}
}
