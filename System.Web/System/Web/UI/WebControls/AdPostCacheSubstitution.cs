using System;
using System.Globalization;
using System.IO;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000372 RID: 882
	internal class AdPostCacheSubstitution
	{
		// Token: 0x0600289A RID: 10394 RVA: 0x000030B5 File Offset: 0x000012B5
		private AdPostCacheSubstitution()
		{
		}

		// Token: 0x0600289B RID: 10395 RVA: 0x00082F9C File Offset: 0x0008119C
		internal AdPostCacheSubstitution(AdRotator adRotator)
		{
			this._adRotatorHelper = new AdRotator();
			this._adRotatorHelper.CopyFrom(adRotator);
			this._adRotatorHelper.IsPostCacheAdHelper = true;
			this._adRotatorHelper.Page = new Page();
		}

		// Token: 0x0600289C RID: 10396 RVA: 0x00082FD8 File Offset: 0x000811D8
		internal void RegisterPostCacheCallBack(HttpContext context, Page page, HtmlTextWriter writer)
		{
			HttpResponseSubstitutionCallback httpResponseSubstitutionCallback = new HttpResponseSubstitutionCallback(this.Render);
			context.Response.WriteSubstitution(httpResponseSubstitutionCallback);
		}

		// Token: 0x0600289D RID: 10397 RVA: 0x00083000 File Offset: 0x00081200
		internal string Render(HttpContext context)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
			HtmlTextWriter htmlTextWriter = this._adRotatorHelper.Page.CreateHtmlTextWriter(stringWriter);
			this._adRotatorHelper.RenderControl(htmlTextWriter);
			return stringWriter.ToString();
		}

		// Token: 0x04001E0A RID: 7690
		private AdRotator _adRotatorHelper;
	}
}
