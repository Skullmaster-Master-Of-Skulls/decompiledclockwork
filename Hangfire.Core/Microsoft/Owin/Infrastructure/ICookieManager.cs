using System;

namespace Microsoft.Owin.Infrastructure
{
	// Token: 0x02000142 RID: 322
	internal interface ICookieManager
	{
		// Token: 0x06000896 RID: 2198
		string GetRequestCookie(IOwinContext context, string key);

		// Token: 0x06000897 RID: 2199
		void AppendResponseCookie(IOwinContext context, string key, string value, CookieOptions options);

		// Token: 0x06000898 RID: 2200
		void DeleteCookie(IOwinContext context, string key, CookieOptions options);
	}
}
