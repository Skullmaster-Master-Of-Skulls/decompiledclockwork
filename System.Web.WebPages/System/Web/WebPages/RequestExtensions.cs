using System;

namespace System.Web.WebPages
{
	/// <summary>Defines extension methods for the <see cref="T:System.Web.HttpRequestBase" /> class.</summary>
	// Token: 0x02000063 RID: 99
	public static class RequestExtensions
	{
		/// <summary>Determines whether the specified URL references the local computer.</summary>
		/// <returns>true if the specified URL references the local computer; otherwise, false.</returns>
		/// <param name="request">The HTTP request object.</param>
		/// <param name="url">The URL to test.</param>
		// Token: 0x06000273 RID: 627 RVA: 0x00009AFC File Offset: 0x00007CFC
		public static bool IsUrlLocalToHost(this HttpRequestBase request, string url)
		{
			return !url.IsEmpty() && ((url[0] == '/' && (url.Length == 1 || (url[1] != '/' && url[1] != '\\'))) || (url.Length > 1 && url[0] == '~' && url[1] == '/'));
		}
	}
}
