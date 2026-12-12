using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.Owin.Infrastructure
{
	// Token: 0x0200015F RID: 351
	internal static class WebUtilities
	{
		// Token: 0x060009BC RID: 2492 RVA: 0x0001FB94 File Offset: 0x0001DD94
		public static string AddQueryString(string uri, string queryString)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (string.IsNullOrEmpty(queryString))
			{
				return uri;
			}
			return uri + ((uri.IndexOf('?') != -1) ? "&" : "?") + queryString;
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x0001FBF0 File Offset: 0x0001DDF0
		public static string AddQueryString(string uri, string name, string value)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			bool flag = uri.IndexOf('?') != -1;
			return string.Concat(new string[]
			{
				uri,
				flag ? "&" : "?",
				Uri.EscapeDataString(name),
				"=",
				Uri.EscapeDataString(value)
			});
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x0001FC98 File Offset: 0x0001DE98
		public static string AddQueryString(string uri, IDictionary<string, string> queryString)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (queryString == null)
			{
				throw new ArgumentNullException("queryString");
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(uri);
			bool flag = uri.IndexOf('?') != -1;
			foreach (KeyValuePair<string, string> keyValuePair in queryString)
			{
				stringBuilder.Append(flag ? '&' : '?');
				stringBuilder.Append(Uri.EscapeDataString(keyValuePair.Key));
				stringBuilder.Append('=');
				stringBuilder.Append(Uri.EscapeDataString(keyValuePair.Value));
				flag = true;
			}
			return stringBuilder.ToString();
		}
	}
}
