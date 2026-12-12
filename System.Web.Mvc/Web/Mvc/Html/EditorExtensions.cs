using System;
using System.Linq.Expressions;
using System.Web.UI.WebControls;

namespace System.Web.Mvc.Html
{
	/// <summary>Represents support for the HTML input element in an application.</summary>
	// Token: 0x0200015E RID: 350
	public static class EditorExtensions
	{
		/// <summary>Returns an HTML input element for each property in the object that is represented by the expression.</summary>
		/// <returns>An HTML input element for each property in the object that is represented by the expression.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		/// <param name="expression">An expression that identifies the object that contains the properties to display.</param>
		// Token: 0x0600091A RID: 2330 RVA: 0x000196F0 File Offset: 0x000178F0
		public static MvcHtmlString Editor(this HtmlHelper html, string expression)
		{
			return TemplateHelpers.Template(html, expression, null, null, DataBoundControlMode.Edit, null);
		}

		/// <summary>Returns an HTML input element for each property in the object that is represented by the expression, using additional view data.</summary>
		/// <returns>An HTML input element for each property in the object that is represented by the expression.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		/// <param name="expression">An expression that identifies the object that contains the properties to display.</param>
		/// <param name="additionalViewData">An anonymous object that can contain additional view data that will be merged into the <see cref="T:System.Web.Mvc.ViewDataDictionary`1" /> instance that is created for the template.</param>
		// Token: 0x0600091B RID: 2331 RVA: 0x000196FD File Offset: 0x000178FD
		public static MvcHtmlString Editor(this HtmlHelper html, string expression, object additionalViewData)
		{
			return TemplateHelpers.Template(html, expression, null, null, DataBoundControlMode.Edit, additionalViewData);
		}

		/// <summary>Returns an HTML input element for each property in the object that is represented by the expression, using the specified template.</summary>
		/// <returns>An HTML input element for each property in the object that is represented by the expression.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		/// <param name="expression">An expression that identifies the object that contains the properties to display.</param>
		/// <param name="templateName">The name of the template to use to render the object.</param>
		// Token: 0x0600091C RID: 2332 RVA: 0x0001970A File Offset: 0x0001790A
		public static MvcHtmlString Editor(this HtmlHelper html, string expression, string templateName)
		{
			return TemplateHelpers.Template(html, expression, templateName, null, DataBoundControlMode.Edit, null);
		}

		/// <summary>Returns an HTML input element for each property in the object that is represented by the expression, using the specified template and additional view data.</summary>
		/// <returns>An HTML input element for each property in the object that is represented by the expression.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		/// <param name="expression">An expression that identifies the object that contains the properties to display.</param>
		/// <param name="templateName">The name of the template to use to render the object.</param>
		/// <param name="additionalViewData">An anonymous object that can contain additional view data that will be merged into the <see cref="T:System.Web.Mvc.ViewDataDictionary`1" /> instance that is created for the template.</param>
		// Token: 0x0600091D RID: 2333 RVA: 0x00019717 File Offset: 0x00017917
		public static MvcHtmlString Editor(this HtmlHelper html, string expression, string templateName, object additionalViewData)
		{
			return TemplateHelpers.Template(html, expression, templateName, null, DataBoundControlMode.Edit, additionalViewData);
		}

		/// <summary>Returns an HTML input element for each property in the object that is represented by the expression, using the specified template and HTML field name.</summary>
		/// <returns>An HTML input element for each property in the object that is represented by the expression.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		/// <param name="expression">An expression that identifies the object that contains the properties to display.</param>
		/// <param name="templateName">The name of the template to use to render the object.</param>
		/// <param name="htmlFieldName">A string that is used to disambiguate the names of HTML input elements that are rendered for properties that have the same name.</param>
		// Token: 0x0600091E RID: 2334 RVA: 0x00019724 File Offset: 0x00017924
		public static MvcHtmlString Editor(this HtmlHelper html, string expression, string templateName, string htmlFieldName)
		{
			return TemplateHelpers.Template(html, expression, templateName, htmlFieldName, DataBoundControlMode.Edit, null);
		}

		/// <summary>Returns an HTML input element for each property in the object that is represented by the expression, using the specified template, HTML field name, and additional view data.</summary>
		/// <returns>An HTML input element for each property in the object that is represented by the expression.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		/// <param name="expression">An expression that identifies the object that contains the properties to display.</param>
		/// <param name="templateName">The name of the template to use to render the object.</param>
		/// <param name="htmlFieldName">A string that is used to disambiguate the names of HTML input elements that are rendered for properties that have the same name.</param>
		/// <param name="additionalViewData">An anonymous object that can contain additional view data that will be merged into the <see cref="T:System.Web.Mvc.ViewDataDictionary`1" /> instance that is created for the template.</param>
		// Token: 0x0600091F RID: 2335 RVA: 0x00019731 File Offset: 0x00017931
		public static MvcHtmlString Editor(this HtmlHelper html, string expression, string templateName, string htmlFieldName, object additionalViewData)
		{
			return TemplateHelpers.Template(html, expression, templateName, htmlFieldName, DataBoundControlMode.Edit, additionalViewData);
		}

		/// <summary>Returns an HTML input element for each property in the object that is represented by the <see cref="T:System.Linq.Expressions.Expression" /> expression.</summary>
		/// <returns>An HTML input element for each property in the object that is represented by the expression.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		/// <param name="expression">An expression that identifies the object that contains the properties to display.</param>
		/// <typeparam name="TModel">The type of the model.</typeparam>
		/// <typeparam name="TValue">The type of the value.</typeparam>
		// Token: 0x06000920 RID: 2336 RVA: 0x0001973F File Offset: 0x0001793F
		public static MvcHtmlString EditorFor<TModel, TValue>(this HtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression)
		{
			return html.TemplateFor<TModel, TValue>(expression, null, null, DataBoundControlMode.Edit, null);
		}

		/// <summary>Returns an HTML input element for each property in the object that is represented by the expression, using additional view data.</summary>
		/// <returns>An HTML input element for each property in the object that is represented by the expression.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		/// <param name="expression">An expression that identifies the object that contains the properties to display.</param>
		/// <param name="additionalViewData">An anonymous object that can contain additional view data that will be merged into the <see cref="T:System.Web.Mvc.ViewDataDictionary`1" /> instance that is created for the template.</param>
		/// <typeparam name="TModel">The type of the model.</typeparam>
		/// <typeparam name="TValue">The type of the value.</typeparam>
		// Token: 0x06000921 RID: 2337 RVA: 0x0001974C File Offset: 0x0001794C
		public static MvcHtmlString EditorFor<TModel, TValue>(this HtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression, object additionalViewData)
		{
			return html.TemplateFor<TModel, TValue>(expression, null, null, DataBoundControlMode.Edit, additionalViewData);
		}

		/// <summary>Returns an HTML input element for each property in the object that is represented by the <see cref="T:System.Linq.Expressions.Expression" /> expression, using the specified template.</summary>
		/// <returns>An HTML input element for each property in the object that is represented by the expression.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		/// <param name="expression">An expression that identifies the object that contains the properties to display.</param>
		/// <param name="templateName">The name of the template to use to render the object.</param>
		/// <typeparam name="TModel">The type of the model.</typeparam>
		/// <typeparam name="TValue">The type of the value.</typeparam>
		// Token: 0x06000922 RID: 2338 RVA: 0x00019759 File Offset: 0x00017959
		public static MvcHtmlString EditorFor<TModel, TValue>(this HtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression, string templateName)
		{
			return html.TemplateFor<TModel, TValue>(expression, templateName, null, DataBoundControlMode.Edit, null);
		}

		/// <summary>Returns an HTML input element for each property in the object that is represented by the expression, using the specified template and additional view data.</summary>
		/// <returns>An HTML input element for each property in the object that is represented by the expression.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		/// <param name="expression">An expression that identifies the object that contains the properties to display.</param>
		/// <param name="templateName">The name of the template to use to render the object.</param>
		/// <param name="additionalViewData">An anonymous object that can contain additional view data that will be merged into the <see cref="T:System.Web.Mvc.ViewDataDictionary`1" /> instance that is created for the template.</param>
		/// <typeparam name="TModel">The type of the model.</typeparam>
		/// <typeparam name="TValue">The type of the value.</typeparam>
		// Token: 0x06000923 RID: 2339 RVA: 0x00019766 File Offset: 0x00017966
		public static MvcHtmlString EditorFor<TModel, TValue>(this HtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression, string templateName, object additionalViewData)
		{
			return html.TemplateFor<TModel, TValue>(expression, templateName, null, DataBoundControlMode.Edit, additionalViewData);
		}

		/// <summary>Returns an HTML input element for each property in the object that is represented by the <see cref="T:System.Linq.Expressions.Expression" /> expression, using the specified template and HTML field name.</summary>
		/// <returns>An HTML input element for each property in the object that is represented by the expression.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		/// <param name="expression">An expression that identifies the object that contains the properties to display.</param>
		/// <param name="templateName">The name of the template to use to render the object.</param>
		/// <param name="htmlFieldName">A string that is used to disambiguate the names of HTML input elements that are rendered for properties that have the same name.</param>
		/// <typeparam name="TModel">The type of the model.</typeparam>
		/// <typeparam name="TValue">The type of the value.</typeparam>
		// Token: 0x06000924 RID: 2340 RVA: 0x00019773 File Offset: 0x00017973
		public static MvcHtmlString EditorFor<TModel, TValue>(this HtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression, string templateName, string htmlFieldName)
		{
			return html.TemplateFor<TModel, TValue>(expression, templateName, htmlFieldName, DataBoundControlMode.Edit, null);
		}

		/// <summary>Returns an HTML input element for each property in the object that is represented by the expression, using the specified template, HTML field name, and additional view data.</summary>
		/// <returns>An HTML input element for each property in the object that is represented by the expression.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		/// <param name="expression">An expression that identifies the object that contains the properties to display.</param>
		/// <param name="templateName">The name of the template to use to render the object.</param>
		/// <param name="htmlFieldName">A string that is used to disambiguate the names of HTML input elements that are rendered for properties that have the same name.</param>
		/// <param name="additionalViewData">An anonymous object that can contain additional view data that will be merged into the <see cref="T:System.Web.Mvc.ViewDataDictionary`1" /> instance that is created for the template.</param>
		/// <typeparam name="TModel">The type of the model.</typeparam>
		/// <typeparam name="TValue">The type of the value.</typeparam>
		// Token: 0x06000925 RID: 2341 RVA: 0x00019780 File Offset: 0x00017980
		public static MvcHtmlString EditorFor<TModel, TValue>(this HtmlHelper<TModel> html, Expression<Func<TModel, TValue>> expression, string templateName, string htmlFieldName, object additionalViewData)
		{
			return html.TemplateFor<TModel, TValue>(expression, templateName, htmlFieldName, DataBoundControlMode.Edit, additionalViewData);
		}

		/// <summary>Returns an HTML input element for each property in the model.</summary>
		/// <returns>An HTML input element for each property in the model.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		// Token: 0x06000926 RID: 2342 RVA: 0x0001978E File Offset: 0x0001798E
		public static MvcHtmlString EditorForModel(this HtmlHelper html)
		{
			return MvcHtmlString.Create(TemplateHelpers.TemplateHelper(html, html.ViewData.ModelMetadata, string.Empty, null, DataBoundControlMode.Edit, null));
		}

		/// <summary>Returns an HTML input element for each property in the model, using additional view data.</summary>
		/// <returns>An HTML input element for each property in the model.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		/// <param name="additionalViewData">An anonymous object that can contain additional view data that will be merged into the <see cref="T:System.Web.Mvc.ViewDataDictionary`1" /> instance that is created for the template.</param>
		// Token: 0x06000927 RID: 2343 RVA: 0x000197AE File Offset: 0x000179AE
		public static MvcHtmlString EditorForModel(this HtmlHelper html, object additionalViewData)
		{
			return MvcHtmlString.Create(TemplateHelpers.TemplateHelper(html, html.ViewData.ModelMetadata, string.Empty, null, DataBoundControlMode.Edit, additionalViewData));
		}

		/// <summary>Returns an HTML input element for each property in the model, using the specified template.</summary>
		/// <returns>An HTML input element for each property in the model and in the specified template.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		/// <param name="templateName">The name of the template to use to render the object.</param>
		// Token: 0x06000928 RID: 2344 RVA: 0x000197CE File Offset: 0x000179CE
		public static MvcHtmlString EditorForModel(this HtmlHelper html, string templateName)
		{
			return MvcHtmlString.Create(TemplateHelpers.TemplateHelper(html, html.ViewData.ModelMetadata, string.Empty, templateName, DataBoundControlMode.Edit, null));
		}

		/// <summary>Returns an HTML input element for each property in the model, using the specified template and additional view data.</summary>
		/// <returns>An HTML input element for each property in the model.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		/// <param name="templateName">The name of the template to use to render the object.</param>
		/// <param name="additionalViewData">An anonymous object that can contain additional view data that will be merged into the <see cref="T:System.Web.Mvc.ViewDataDictionary`1" /> instance that is created for the template.</param>
		// Token: 0x06000929 RID: 2345 RVA: 0x000197EE File Offset: 0x000179EE
		public static MvcHtmlString EditorForModel(this HtmlHelper html, string templateName, object additionalViewData)
		{
			return MvcHtmlString.Create(TemplateHelpers.TemplateHelper(html, html.ViewData.ModelMetadata, string.Empty, templateName, DataBoundControlMode.Edit, additionalViewData));
		}

		/// <summary>Returns an HTML input element for each property in the model, using the specified template name and HTML field name.</summary>
		/// <returns>An HTML input element for each property in the model and in the named template.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		/// <param name="templateName">The name of the template to use to render the object.</param>
		/// <param name="htmlFieldName">A string that is used to disambiguate the names of HTML input elements that are rendered for properties that have the same name.</param>
		// Token: 0x0600092A RID: 2346 RVA: 0x0001980E File Offset: 0x00017A0E
		public static MvcHtmlString EditorForModel(this HtmlHelper html, string templateName, string htmlFieldName)
		{
			return MvcHtmlString.Create(TemplateHelpers.TemplateHelper(html, html.ViewData.ModelMetadata, htmlFieldName, templateName, DataBoundControlMode.Edit, null));
		}

		/// <summary>Returns an HTML input element for each property in the model, using the template name, HTML field name, and additional view data.</summary>
		/// <returns>An HTML input element for each property in the model.</returns>
		/// <param name="html">The HTML helper instance that this method extends.</param>
		/// <param name="templateName">The name of the template to use to render the object.</param>
		/// <param name="htmlFieldName">A string that is used to disambiguate the names of HTML input elements that are rendered for properties that have the same name.</param>
		/// <param name="additionalViewData">An anonymous object that can contain additional view data that will be merged into the <see cref="T:System.Web.Mvc.ViewDataDictionary`1" /> instance that is created for the template.</param>
		// Token: 0x0600092B RID: 2347 RVA: 0x0001982A File Offset: 0x00017A2A
		public static MvcHtmlString EditorForModel(this HtmlHelper html, string templateName, string htmlFieldName, object additionalViewData)
		{
			return MvcHtmlString.Create(TemplateHelpers.TemplateHelper(html, html.ViewData.ModelMetadata, htmlFieldName, templateName, DataBoundControlMode.Edit, additionalViewData));
		}
	}
}
