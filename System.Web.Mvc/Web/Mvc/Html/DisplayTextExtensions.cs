using System;
using System.Linq.Expressions;

namespace System.Web.Mvc.Html
{
	/// <summary>Provides a way to render object values as HTML.</summary>
	// Token: 0x0200011C RID: 284
	public static class DisplayTextExtensions
	{
		/// <summary>Returns HTML markup for each property in the object that is represented by the specified expression.</summary>
		/// <returns>The HTML markup for each property in the object that is represented by the expression.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		/// <param name="name">An expression that identifies the object that contains the properties to display.</param>
		// Token: 0x06000771 RID: 1905 RVA: 0x0001445F File Offset: 0x0001265F
		public static MvcHtmlString DisplayText(this HtmlHelper html, string name)
		{
			return DisplayTextExtensions.DisplayTextHelper(html, ModelMetadata.FromStringExpression(name, html.ViewContext.ViewData));
		}

		/// <summary>Returns HTML markup for each property in the object that is represented by the specified expression.</summary>
		/// <returns>The HTML markup for each property.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		/// <param name="expression">An expression that identifies the object that contains the properties to display.</param>
		/// <typeparam name="TModel">The type of the model.</typeparam>
		/// <typeparam name="TResult">The type of the result.</typeparam>
		// Token: 0x06000772 RID: 1906 RVA: 0x00014478 File Offset: 0x00012678
		public static MvcHtmlString DisplayTextFor<TModel, TResult>(this HtmlHelper<TModel> html, Expression<Func<TModel, TResult>> expression)
		{
			return DisplayTextExtensions.DisplayTextHelper(html, ModelMetadata.FromLambdaExpression<TModel, TResult>(expression, html.ViewData));
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x0001448C File Offset: 0x0001268C
		private static MvcHtmlString DisplayTextHelper(HtmlHelper html, ModelMetadata metadata)
		{
			string text = metadata.SimpleDisplayText;
			if (metadata.HtmlEncode)
			{
				text = html.Encode(text);
			}
			return MvcHtmlString.Create(text);
		}
	}
}
