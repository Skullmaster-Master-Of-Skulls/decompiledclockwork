using System;
using System.Linq.Expressions;

namespace System.Web.Mvc.Html
{
	/// <summary>Gets the HTML ID and name attributes of the <see cref="T:System.Web.Mvc.HtmlHelper" /> string.</summary>
	// Token: 0x0200008C RID: 140
	public static class NameExtensions
	{
		/// <summary>Gets the ID of the <see cref="T:System.Web.Mvc.HtmlHelper" /> string.</summary>
		/// <returns>The HTML ID attribute value for the object that is represented by the expression.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		/// <param name="name">An expression that identifies the object that contains the ID.</param>
		// Token: 0x06000407 RID: 1031 RVA: 0x0000C031 File Offset: 0x0000A231
		public static MvcHtmlString Id(this HtmlHelper html, string name)
		{
			return MvcHtmlString.Create(html.AttributeEncode(html.ViewData.TemplateInfo.GetFullHtmlFieldId(name)));
		}

		/// <summary> Gets the ID of the <see cref="T:System.Web.Mvc.HtmlHelper`1" /> string</summary>
		/// <returns>The HTML ID attribute value for the object that is represented by the expression.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		/// <param name="expression">An expression that identifies the object that contains the ID.</param>
		/// <typeparam name="TModel">The type of the model.</typeparam>
		/// <typeparam name="TProperty">The type of the property.</typeparam>
		// Token: 0x06000408 RID: 1032 RVA: 0x0000C04F File Offset: 0x0000A24F
		public static MvcHtmlString IdFor<TModel, TProperty>(this HtmlHelper<TModel> html, Expression<Func<TModel, TProperty>> expression)
		{
			return html.Id(ExpressionHelper.GetExpressionText(expression));
		}

		/// <summary>Gets the ID of the <see cref="T:System.Web.Mvc.HtmlHelper" /> string.</summary>
		/// <returns>The HTML ID attribute value for the object that is represented by the expression.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		// Token: 0x06000409 RID: 1033 RVA: 0x0000C05D File Offset: 0x0000A25D
		public static MvcHtmlString IdForModel(this HtmlHelper html)
		{
			return html.Id(string.Empty);
		}

		/// <summary>Gets the full HTML field name for the object that is represented by the expression.</summary>
		/// <returns>The full HTML field name for the object that is represented by the expression.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		/// <param name="name">An expression that identifies the object that contains the name.</param>
		// Token: 0x0600040A RID: 1034 RVA: 0x0000C06A File Offset: 0x0000A26A
		public static MvcHtmlString Name(this HtmlHelper html, string name)
		{
			return MvcHtmlString.Create(html.AttributeEncode(html.ViewData.TemplateInfo.GetFullHtmlFieldName(name)));
		}

		/// <summary>Gets the full HTML field name for the object that is represented by the expression.</summary>
		/// <returns>The full HTML field name for the object that is represented by the expression.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		/// <param name="expression">An expression that identifies the object that contains the name.</param>
		/// <typeparam name="TModel">The type of the model.</typeparam>
		/// <typeparam name="TProperty">The type of the property.</typeparam>
		// Token: 0x0600040B RID: 1035 RVA: 0x0000C088 File Offset: 0x0000A288
		public static MvcHtmlString NameFor<TModel, TProperty>(this HtmlHelper<TModel> html, Expression<Func<TModel, TProperty>> expression)
		{
			return html.Name(ExpressionHelper.GetExpressionText(expression));
		}

		/// <summary>Gets the full HTML field name for the object that is represented by the expression.</summary>
		/// <returns>The full HTML field name for the object that is represented by the expression.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		// Token: 0x0600040C RID: 1036 RVA: 0x0000C096 File Offset: 0x0000A296
		public static MvcHtmlString NameForModel(this HtmlHelper html)
		{
			return html.Name(string.Empty);
		}
	}
}
