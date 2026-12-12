using System;
using System.Web;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This Class defines the RadUploadProgressHandler that inherits IHttpHandler.
	/// </summary>
	// Token: 0x02001B80 RID: 7040
	public class RadUploadProgressHandler : IHttpHandler
	{
		/// <summary>
		/// Enables processing of HTTP Web requests by a custom HttpHandler that
		/// implements the <see cref="T:System.Web.IHttpHandler" /> interface.
		/// </summary>
		/// <param name="context">An <see cref="T:System.Web.HttpContext" /> object that provides
		/// references to the intrinsic server objects (for example, Request, Response, Session,
		/// and Server) used to service HTTP requests.</param>
		// Token: 0x060110F8 RID: 69880 RVA: 0x003C33DC File Offset: 0x003C15DC
		public void ProcessRequest(HttpContext context)
		{
			HttpResponse response = context.Response;
			try
			{
				bool flag;
				if (bool.TryParse(context.Request.QueryString["AsyncProgress"], out flag))
				{
					response.ContentType = "application/json";
					RadProgressContext.Current.Serialize(response.Output, true);
				}
				else
				{
					response.ContentType = "text/plain";
					RadProgressContext.Current.Serialize(response.Output);
				}
			}
			catch (Exception)
			{
				response.Write("Internal server error");
			}
		}

		/// <summary>
		/// Gets a value indicating whether another request can use the <see cref="T:System.Web.IHttpHandler" />
		/// instance.
		/// </summary>
		/// <returns>true if the <see cref="T:System.Web.IHttpHandler" /> instance is reusable;
		/// otherwise, false.</returns>
		/// <value></value>
		// Token: 0x17005360 RID: 21344
		// (get) Token: 0x060110F9 RID: 69881 RVA: 0x003C3468 File Offset: 0x003C1668
		public bool IsReusable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04004C66 RID: 19558
		public const string DefaultUrl = "~/Telerik.RadUploadProgressHandler.ashx";
	}
}
