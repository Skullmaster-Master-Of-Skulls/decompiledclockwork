using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.Owin.Infrastructure
{
	/// <summary>
	/// Response generation utilities.
	/// </summary>
	// Token: 0x02000033 RID: 51
	public static class WebUtilities
	{
		/// <summary>
		/// Append the given query to the uri.
		/// </summary>
		/// <param name="uri">The base uri.</param>
		/// <param name="queryString">The query string to append, if any.</param>
		/// <returns>The combine result.</returns>
		// Token: 0x06000177 RID: 375 RVA: 0x00005CA0 File Offset: 0x00003EA0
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

		/// <summary>
		/// Append the given query key and value to the uri.
		/// </summary>
		/// <param name="uri">The base uri.</param>
		/// <param name="name">The name of the query key.</param>
		/// <param name="value">The query value.</param>
		/// <returns>The combine result.</returns>
		// Token: 0x06000178 RID: 376 RVA: 0x00005CEC File Offset: 0x00003EEC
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

		/// <summary>
		/// Append the given query keys and values to the uri.
		/// </summary>
		/// <param name="uri">The base uri.</param>
		/// <param name="queryString">A collection of name value query pairs to append.</param>
		/// <returns>The combine result.</returns>
		// Token: 0x06000179 RID: 377 RVA: 0x00005D70 File Offset: 0x00003F70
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
