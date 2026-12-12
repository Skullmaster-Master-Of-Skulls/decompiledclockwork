using System;
using System.CodeDom;
using System.ComponentModel;
using System.Web.UI;

namespace System.Web.Compilation
{
	/// <summary>Retrieves the value that corresponds to a specified URL parameter in a routed page. </summary>
	// Token: 0x0200085E RID: 2142
	[ExpressionPrefix("Routes")]
	[ExpressionEditor("System.Web.UI.Design.RouteValueExpressionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class RouteValueExpressionBuilder : ExpressionBuilder
	{
		/// <summary>Gets a value that indicates whether an expression can be evaluated in a page that is not compiled.</summary>
		/// <returns>Always <see langword="true" />.</returns>
		// Token: 0x17001C73 RID: 7283
		// (get) Token: 0x0600654A RID: 25930 RVA: 0x000097B7 File Offset: 0x000079B7
		public override bool SupportsEvaluate
		{
			get
			{
				return true;
			}
		}

		/// <summary>Returns a code expression that is used to perform the property assignment in the generated page class.</summary>
		/// <param name="entry">The property that the expression is bound to.</param>
		/// <param name="parsedData">The object that represents parsed data, as returned by <see cref="M:System.Web.Compilation.ExpressionBuilder.ParseExpression(System.String,System.Type,System.Web.Compilation.ExpressionBuilderContext)" />.</param>
		/// <param name="context">Properties for the control or page.</param>
		/// <returns>An expression.</returns>
		// Token: 0x0600654B RID: 25931 RVA: 0x00164654 File Offset: 0x00162854
		public override CodeExpression GetCodeExpression(BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context)
		{
			return new CodeMethodInvokeExpression(new CodeTypeReferenceExpression(base.GetType()), "GetRouteValue", new CodeExpression[]
			{
				new CodePropertyReferenceExpression(new CodeThisReferenceExpression(), "Page"),
				new CodePrimitiveExpression(entry.Expression.Trim()),
				new CodeTypeOfExpression(new CodeTypeReference(entry.ControlType)),
				new CodePrimitiveExpression(entry.Name)
			});
		}

		/// <summary>Retrieves the value that corresponds to a specified route key.</summary>
		/// <param name="target">The control that the expression is bound to.</param>
		/// <param name="entry">The property that the expression is bound to.</param>
		/// <param name="parsedData">(This parameter is not used in this implementation.)</param>
		/// <param name="context">Properties for the control or page.</param>
		/// <returns>The value that corresponds to the URL parameter that is specified for the current page. The method returns <see langword="null" /> if <paramref name="target" /> is <see langword="null" /> or if it does not derive from <see cref="T:System.Web.UI.Control" />.</returns>
		// Token: 0x0600654C RID: 25932 RVA: 0x001646C4 File Offset: 0x001628C4
		public override object EvaluateExpression(object target, BoundPropertyEntry entry, object parsedData, ExpressionBuilderContext context)
		{
			if (!(target is Control))
			{
				return null;
			}
			return RouteValueExpressionBuilder.GetRouteValue(context.TemplateControl.Page, entry.Expression.Trim(), entry.ControlType, entry.Name);
		}

		// Token: 0x0600654D RID: 25933 RVA: 0x00164708 File Offset: 0x00162908
		internal static object ConvertRouteValue(object value, Type controlType, string propertyName)
		{
			if (controlType != null && !string.IsNullOrEmpty(propertyName))
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(controlType)[propertyName];
				if (propertyDescriptor != null && propertyDescriptor.PropertyType != typeof(string))
				{
					TypeConverter converter = propertyDescriptor.Converter;
					if (converter.CanConvertFrom(typeof(string)))
					{
						return converter.ConvertFrom(value);
					}
				}
			}
			return value;
		}

		/// <summary>Retrieves the value that corresponds to the specified URL parameter.</summary>
		/// <param name="page">The current page.</param>
		/// <param name="key">The URL parameter.</param>
		/// <param name="controlType">The type of the control that the expression is bound to.</param>
		/// <param name="propertyName">The name of the property that is being set by the expression.</param>
		/// <returns>The value that corresponds to the specified URL parameter for the current page. If <paramref name="page" /> is <see langword="null" />, if the <see cref="P:System.Web.UI.Page.RouteData" /> property of <paramref name="page" /> is <see langword="null" />, or if <paramref name="key" /> is empty or <see langword="null" />, the method returns <see langword="null" />.</returns>
		// Token: 0x0600654E RID: 25934 RVA: 0x0016476F File Offset: 0x0016296F
		public static object GetRouteValue(Page page, string key, Type controlType, string propertyName)
		{
			if (page == null || string.IsNullOrEmpty(key) || page.RouteData == null)
			{
				return null;
			}
			return RouteValueExpressionBuilder.ConvertRouteValue(page.RouteData.Values[key], controlType, propertyName);
		}
	}
}
