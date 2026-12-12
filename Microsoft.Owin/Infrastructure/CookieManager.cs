using System;

namespace Microsoft.Owin.Infrastructure
{
	/// <summary>
	/// An implementation of ICookieManager that writes directly to IOwinContext.Response.Cookies.
	/// </summary>
	// Token: 0x0200000C RID: 12
	public class CookieManager : ICookieManager
	{
		/// <summary>
		/// Read a cookie with the given name from the request.
		/// </summary>
		/// <param name="context"></param>
		/// <param name="key"></param>
		/// <returns></returns>
		// Token: 0x06000049 RID: 73 RVA: 0x000026C4 File Offset: 0x000008C4
		public string GetRequestCookie(IOwinContext context, string key)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			RequestCookieCollection cookies = context.Request.Cookies;
			return cookies[key];
		}

		/// <summary>
		/// Appends a new response cookie to the Set-Cookie header.
		/// </summary>
		/// <param name="context"></param>
		/// <param name="key"></param>
		/// <param name="value"></param>
		/// <param name="options"></param>
		// Token: 0x0600004A RID: 74 RVA: 0x000026F4 File Offset: 0x000008F4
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
			context.Response.Cookies.Append(key, value, options);
		}

		/// <summary>
		/// Deletes the cookie with the given key by appending an expired cookie.
		/// </summary>
		/// <param name="context"></param>
		/// <param name="key"></param>
		/// <param name="options"></param>
		// Token: 0x0600004B RID: 75 RVA: 0x00002727 File Offset: 0x00000927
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
			context.Response.Cookies.Delete(key, options);
		}
	}
}
