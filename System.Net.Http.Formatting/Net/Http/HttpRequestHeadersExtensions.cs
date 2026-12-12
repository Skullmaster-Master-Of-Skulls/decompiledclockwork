using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net.Http.Headers;
using System.Web.Http;

namespace System.Net.Http
{
	/// <summary>Provides extension methods for the <see cref="T:System.Net.Http.Headers.HttpRequestHeaders" /> class.</summary>
	// Token: 0x0200002D RID: 45
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class HttpRequestHeadersExtensions
	{
		/// <summary>Gets any cookie headers present in the request.</summary>
		/// <returns>A collection of <see cref="T:System.Net.Http.Headers.CookieHeaderValue" /> instances.</returns>
		/// <param name="headers">The request headers.</param>
		// Token: 0x06000156 RID: 342 RVA: 0x00006550 File Offset: 0x00004750
		public static Collection<CookieHeaderValue> GetCookies(this HttpRequestHeaders headers)
		{
			if (headers == null)
			{
				throw Error.ArgumentNull("headers");
			}
			Collection<CookieHeaderValue> collection = new Collection<CookieHeaderValue>();
			IEnumerable<string> enumerable;
			if (headers.TryGetValues("Cookie", out enumerable))
			{
				foreach (string text in enumerable)
				{
					CookieHeaderValue cookieHeaderValue;
					if (CookieHeaderValue.TryParse(text, out cookieHeaderValue))
					{
						collection.Add(cookieHeaderValue);
					}
				}
			}
			return collection;
		}

		/// <summary>Gets any cookie headers present in the request that contain a cookie state whose name that matches the specified value.</summary>
		/// <returns>A collection of <see cref="T:System.Net.Http.Headers.CookieHeaderValue" /> instances.</returns>
		/// <param name="headers">The request headers.</param>
		/// <param name="name">The cookie state name to match.</param>
		// Token: 0x06000157 RID: 343 RVA: 0x00006604 File Offset: 0x00004804
		public static Collection<CookieHeaderValue> GetCookies(this HttpRequestHeaders headers, string name)
		{
			if (name == null)
			{
				throw Error.ArgumentNull("name");
			}
			IEnumerable<CookieHeaderValue> cookies = headers.GetCookies();
			CookieHeaderValue[] array = cookies.Where<CookieHeaderValue>((CookieHeaderValue header) => header.Cookies.Any<CookieState>((CookieState state) => string.Equals(state.Name, name, StringComparison.OrdinalIgnoreCase))).ToArray<CookieHeaderValue>();
			return new Collection<CookieHeaderValue>(array);
		}

		// Token: 0x04000065 RID: 101
		private const string Cookie = "Cookie";
	}
}
