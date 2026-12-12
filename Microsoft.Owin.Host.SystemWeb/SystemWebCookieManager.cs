using System;
using System.Web;
using Microsoft.Owin.Infrastructure;

namespace Microsoft.Owin.Host.SystemWeb
{
	/// <summary>
	/// An implementation of ICookieManager that uses the System.Web.HttpContextBase object model.
	/// </summary>
	// Token: 0x02000035 RID: 53
	public class SystemWebCookieManager : ICookieManager
	{
		/// <summary>
		/// Creates a new instance of SystemWebCookieManager.
		/// </summary>
		// Token: 0x06000244 RID: 580 RVA: 0x0000C5B0 File Offset: 0x0000A7B0
		public SystemWebCookieManager()
		{
			this.Fallback = new CookieManager();
		}

		/// <summary>
		/// A fallback manager used if HttpContextBase can't be located.
		/// </summary>
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000245 RID: 581 RVA: 0x0000C5C3 File Offset: 0x0000A7C3
		// (set) Token: 0x06000246 RID: 582 RVA: 0x0000C5CB File Offset: 0x0000A7CB
		public ICookieManager Fallback { get; set; }

		/// <summary>
		/// Reads the requested cookie from System.Web.HttpContextBase.Request.Cookies.
		/// </summary>
		/// <param name="context"></param>
		/// <param name="key"></param>
		/// <returns></returns>
		// Token: 0x06000247 RID: 583 RVA: 0x0000C5D4 File Offset: 0x0000A7D4
		public string GetRequestCookie(IOwinContext context, string key)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			HttpContextBase httpContextBase = context.Get<HttpContextBase>(typeof(HttpContextBase).FullName);
			if (httpContextBase == null)
			{
				return this.Fallback.GetRequestCookie(context, key);
			}
			string text = Uri.EscapeDataString(key);
			HttpCookie httpCookie = httpContextBase.Request.Cookies[text];
			if (httpCookie == null)
			{
				return null;
			}
			return Uri.UnescapeDataString(httpCookie.Value);
		}

		/// <summary>
		/// Appends the requested cookie to System.Web.HttpContextBase.Response.Cookies.
		/// </summary>
		/// <param name="context"></param>
		/// <param name="key"></param>
		/// <param name="value"></param>
		/// <param name="options"></param>
		// Token: 0x06000248 RID: 584 RVA: 0x0000C640 File Offset: 0x0000A840
		public void AppendResponseCookie(IOwinContext context, string key, string value, CookieOptions options)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			HttpContextBase httpContextBase = context.Get<HttpContextBase>(typeof(HttpContextBase).FullName);
			if (httpContextBase == null)
			{
				this.Fallback.AppendResponseCookie(context, key, value, options);
				return;
			}
			bool flag = !string.IsNullOrEmpty(options.Domain);
			bool flag2 = !string.IsNullOrEmpty(options.Path);
			bool flag3 = options.Expires != null;
			string text = Uri.EscapeDataString(key);
			HttpCookie httpCookie = new HttpCookie(text, Uri.EscapeDataString(value));
			if (flag)
			{
				httpCookie.Domain = options.Domain;
			}
			if (flag2)
			{
				httpCookie.Path = options.Path;
			}
			if (flag3)
			{
				httpCookie.Expires = options.Expires.Value;
			}
			if (options.Secure)
			{
				httpCookie.Secure = true;
			}
			if (options.HttpOnly)
			{
				httpCookie.HttpOnly = true;
			}
			httpContextBase.Response.AppendCookie(httpCookie);
		}

		/// <summary>
		/// Deletes the requested cookie by appending an expired cookie to System.Web.HttpContextBase.Response.Cookies.
		/// </summary>
		/// <param name="context"></param>
		/// <param name="key"></param>
		/// <param name="options"></param>
		// Token: 0x06000249 RID: 585 RVA: 0x0000C748 File Offset: 0x0000A948
		public void DeleteCookie(IOwinContext context, string key, CookieOptions options)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			this.AppendResponseCookie(context, key, string.Empty, new CookieOptions
			{
				Path = options.Path,
				Domain = options.Domain,
				Expires = new DateTime?(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc))
			});
		}
	}
}
