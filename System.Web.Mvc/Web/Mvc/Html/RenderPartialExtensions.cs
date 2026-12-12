using System;

namespace System.Web.Mvc.Html
{
	/// <summary>Provides support for rendering a partial view.</summary>
	// Token: 0x020001BA RID: 442
	public static class RenderPartialExtensions
	{
		/// <summary>Renders the specified partial view by using the specified HTML helper.</summary>
		/// <param name="htmlHelper">The HTML helper.</param>
		/// <param name="partialViewName">The name of the partial view</param>
		// Token: 0x06000CBA RID: 3258 RVA: 0x000218FB File Offset: 0x0001FAFB
		public static void RenderPartial(this HtmlHelper htmlHelper, string partialViewName)
		{
			htmlHelper.RenderPartialInternal(partialViewName, htmlHelper.ViewData, null, htmlHelper.ViewContext.Writer, ViewEngines.Engines);
		}

		/// <summary>Renders the specified partial view, replacing its ViewData property with the specified <see cref="T:System.Web.Mvc.ViewDataDictionary" /> object.</summary>
		/// <param name="htmlHelper">The HTML helper.</param>
		/// <param name="partialViewName">The name of the partial view.</param>
		/// <param name="viewData">The view data.</param>
		// Token: 0x06000CBB RID: 3259 RVA: 0x0002191B File Offset: 0x0001FB1B
		public static void RenderPartial(this HtmlHelper htmlHelper, string partialViewName, ViewDataDictionary viewData)
		{
			htmlHelper.RenderPartialInternal(partialViewName, viewData, null, htmlHelper.ViewContext.Writer, ViewEngines.Engines);
		}

		/// <summary>Renders the specified partial view, passing it a copy of the current <see cref="T:System.Web.Mvc.ViewDataDictionary" /> object, but with the Model property set to the specified model.</summary>
		/// <param name="htmlHelper">The HTML helper.</param>
		/// <param name="partialViewName">The name of the partial view.</param>
		/// <param name="model">The model.</param>
		// Token: 0x06000CBC RID: 3260 RVA: 0x00021936 File Offset: 0x0001FB36
		public static void RenderPartial(this HtmlHelper htmlHelper, string partialViewName, object model)
		{
			htmlHelper.RenderPartialInternal(partialViewName, htmlHelper.ViewData, model, htmlHelper.ViewContext.Writer, ViewEngines.Engines);
		}

		/// <summary>Renders the specified partial view, replacing the partial view's ViewData property with the specified <see cref="T:System.Web.Mvc.ViewDataDictionary" /> object and setting the Model property of the view data to the specified model.</summary>
		/// <param name="htmlHelper">The HTML helper.</param>
		/// <param name="partialViewName">The name of the partial view.</param>
		/// <param name="model">The model for the partial view.</param>
		/// <param name="viewData">The view data for the partial view.</param>
		// Token: 0x06000CBD RID: 3261 RVA: 0x00021956 File Offset: 0x0001FB56
		public static void RenderPartial(this HtmlHelper htmlHelper, string partialViewName, object model, ViewDataDictionary viewData)
		{
			htmlHelper.RenderPartialInternal(partialViewName, viewData, model, htmlHelper.ViewContext.Writer, ViewEngines.Engines);
		}
	}
}
