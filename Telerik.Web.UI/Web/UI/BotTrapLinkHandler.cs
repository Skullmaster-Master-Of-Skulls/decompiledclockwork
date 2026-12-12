using System;
using System.Web;
using System.Web.Caching;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Bot trap stream HttpModule. Adds Bot Guids to the cache.
	/// <remarks>
	/// You *MUST* enable this HttpHandler in your web.config, like so:
	///     &lt;httpHandlers&gt;
	///         &lt;add verb="GET" path="BotHandler.axd" type="Telerik.Web.UI.BotTrapLinkHandler, Telerik.Web.UI" /&gt;
	///     &lt;/httpHandlers&gt;
	/// </remarks>
	/// </summary>
	// Token: 0x020016C3 RID: 5827
	internal class BotTrapLinkHandler : IHttpHandler
	{
		/// <summary>
		/// Gets a value indicating whether another request can use the <see cref="T:System.Web.IHttpHandler"></see> instance.
		/// </summary>
		/// <value></value>
		/// <returns>true if the <see cref="T:System.Web.IHttpHandler"></see> instance is reusable; otherwise, false.</returns>
		// Token: 0x170044EF RID: 17647
		// (get) Token: 0x0600E0E7 RID: 57575 RVA: 0x0031F8DB File Offset: 0x0031DADB
		public bool IsReusable
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// Enables processing of HTTP Web requests by a custom HttpHandler that implements the <see cref="T:System.Web.IHttpHandler"></see> interface.
		/// </summary>
		/// <param name="context">An <see cref="T:System.Web.HttpContext"></see> object that provides references to the intrinsic server objects (for example, Request, Response, Session, and Server) used to service HTTP requests.</param>
		// Token: 0x0600E0E8 RID: 57576 RVA: 0x0031F8E0 File Offset: 0x0031DAE0
		public void ProcessRequest(HttpContext context)
		{
			HttpApplication applicationInstance = context.ApplicationInstance;
			string text = applicationInstance.Request.QueryString["guid"];
			if (!string.IsNullOrEmpty(text))
			{
				HttpRuntime.Cache.Add(text, "BotGuid", null, DateTime.Now.AddMinutes(5.0), Cache.NoSlidingExpiration, CacheItemPriority.Normal, null);
			}
			applicationInstance.Response.StatusCode = 200;
			context.ApplicationInstance.CompleteRequest();
		}
	}
}
