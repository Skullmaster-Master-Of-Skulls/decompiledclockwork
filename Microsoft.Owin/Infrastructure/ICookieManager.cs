using System;

namespace Microsoft.Owin.Infrastructure
{
	/// <summary>
	/// An abstraction for reading request cookies and writing response cookies.
	/// </summary>
	// Token: 0x0200000B RID: 11
	public interface ICookieManager
	{
		/// <summary>
		/// Read a cookie with the given name from the request.
		/// </summary>
		/// <param name="context"></param>
		/// <param name="key"></param>
		/// <returns></returns>
		// Token: 0x06000046 RID: 70
		string GetRequestCookie(IOwinContext context, string key);

		/// <summary>
		/// Append a cookie to the response.
		/// </summary>
		/// <param name="context"></param>
		/// <param name="key"></param>
		/// <param name="value"></param>
		/// <param name="options"></param>
		// Token: 0x06000047 RID: 71
		void AppendResponseCookie(IOwinContext context, string key, string value, CookieOptions options);

		/// <summary>
		/// Append a delete cookie to the response.
		/// </summary>
		/// <param name="context"></param>
		/// <param name="key"></param>
		/// <param name="options"></param>
		// Token: 0x06000048 RID: 72
		void DeleteCookie(IOwinContext context, string key, CookieOptions options);
	}
}
