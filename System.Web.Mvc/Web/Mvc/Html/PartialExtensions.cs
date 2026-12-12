using System;
using System.Globalization;
using System.IO;

namespace System.Web.Mvc.Html
{
	/// <summary>Represents the functionality to render a partial view as an HTML-encoded string.</summary>
	// Token: 0x02000157 RID: 343
	public static class PartialExtensions
	{
		/// <summary>Renders the specified partial view as an HTML-encoded string.</summary>
		/// <returns>The partial view that is rendered as an HTML-encoded string.</returns>
		/// <param name="htmlHelper">The HTML helper instance that this method extends.</param>
		/// <param name="partialViewName">The name of the partial view to render.</param>
		// Token: 0x060008CC RID: 2252 RVA: 0x00018362 File Offset: 0x00016562
		public static MvcHtmlString Partial(this HtmlHelper htmlHelper, string partialViewName)
		{
			return htmlHelper.Partial(partialViewName, null, htmlHelper.ViewData);
		}

		/// <summary>Renders the specified partial view as an HTML-encoded string.</summary>
		/// <returns>The partial view that is rendered as an HTML-encoded string.</returns>
		/// <param name="htmlHelper">The HTML helper instance that this method extends.</param>
		/// <param name="partialViewName">The name of the partial view to render.</param>
		/// <param name="viewData">The view data dictionary for the partial view.</param>
		// Token: 0x060008CD RID: 2253 RVA: 0x00018372 File Offset: 0x00016572
		public static MvcHtmlString Partial(this HtmlHelper htmlHelper, string partialViewName, ViewDataDictionary viewData)
		{
			return htmlHelper.Partial(partialViewName, null, viewData);
		}

		/// <summary>Renders the specified partial view as an HTML-encoded string.</summary>
		/// <returns>The partial view that is rendered as an HTML-encoded string.</returns>
		/// <param name="htmlHelper">The HTML helper instance that this method extends.</param>
		/// <param name="partialViewName">The name of the partial view to render.</param>
		/// <param name="model">The model for the partial view.</param>
		// Token: 0x060008CE RID: 2254 RVA: 0x0001837D File Offset: 0x0001657D
		public static MvcHtmlString Partial(this HtmlHelper htmlHelper, string partialViewName, object model)
		{
			return htmlHelper.Partial(partialViewName, model, htmlHelper.ViewData);
		}

		/// <summary>Renders the specified partial view as an HTML-encoded string.</summary>
		/// <returns>The partial view that is rendered as an HTML-encoded string.</returns>
		/// <param name="htmlHelper">The HTML helper instance that this method extends.</param>
		/// <param name="partialViewName">The name of the partial view.</param>
		/// <param name="model">The model for the partial view.</param>
		/// <param name="viewData">The view data dictionary for the partial view.</param>
		// Token: 0x060008CF RID: 2255 RVA: 0x00018390 File Offset: 0x00016590
		public static MvcHtmlString Partial(this HtmlHelper htmlHelper, string partialViewName, object model, ViewDataDictionary viewData)
		{
			MvcHtmlString mvcHtmlString;
			using (StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture))
			{
				htmlHelper.RenderPartialInternal(partialViewName, viewData, model, stringWriter, ViewEngines.Engines);
				mvcHtmlString = MvcHtmlString.Create(stringWriter.ToString());
			}
			return mvcHtmlString;
		}
	}
}
