using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Owin.Infrastructure
{
	// Token: 0x02000027 RID: 39
	internal static class OwinHelpers
	{
		// Token: 0x06000103 RID: 259 RVA: 0x00004308 File Offset: 0x00002508
		internal static IDictionary<string, string> GetCookies(IOwinRequest request)
		{
			IDictionary<string, string> dictionary = request.Get<IDictionary<string, string>>("Microsoft.Owin.Cookies#dictionary");
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
				request.Set<IDictionary<string, string>>("Microsoft.Owin.Cookies#dictionary", dictionary);
			}
			string header = OwinHelpers.GetHeader(request.Headers, "Cookie");
			if (request.Get<string>("Microsoft.Owin.Cookies#text") != header)
			{
				dictionary.Clear();
				OwinHelpers.ParseDelimited(header, OwinHelpers.SemicolonAndComma, OwinHelpers.AddCookieCallback, dictionary);
				request.Set<string>("Microsoft.Owin.Cookies#text", header);
			}
			return dictionary;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00004388 File Offset: 0x00002588
		internal static void ParseDelimited(string text, char[] delimiters, Action<string, string, object> callback, object state)
		{
			int length = text.Length;
			int num = text.IndexOf('=');
			if (num == -1)
			{
				num = length;
			}
			int num2;
			for (int i = 0; i < length; i = num2 + 1)
			{
				num2 = text.IndexOfAny(delimiters, i);
				if (num2 == -1)
				{
					num2 = length;
				}
				if (num < num2)
				{
					while (i != num && char.IsWhiteSpace(text[i]))
					{
						i++;
					}
					string text2 = text.Substring(i, num - i);
					string text3 = text.Substring(num + 1, num2 - num - 1);
					callback(Uri.UnescapeDataString(text2.Replace('+', ' ')), Uri.UnescapeDataString(text3.Replace('+', ' ')), state);
					num = text.IndexOf('=', num2);
					if (num == -1)
					{
						num = length;
					}
				}
			}
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000443C File Offset: 0x0000263C
		public static string GetHeader(IDictionary<string, string[]> headers, string key)
		{
			string[] headerUnmodified = OwinHelpers.GetHeaderUnmodified(headers, key);
			if (headerUnmodified != null)
			{
				return string.Join(",", headerUnmodified);
			}
			return null;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00004464 File Offset: 0x00002664
		public static IEnumerable<string> GetHeaderSplit(IDictionary<string, string[]> headers, string key)
		{
			string[] headerUnmodified = OwinHelpers.GetHeaderUnmodified(headers, key);
			if (headerUnmodified != null)
			{
				return OwinHelpers.GetHeaderSplitImplementation(headerUnmodified);
			}
			return null;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00004640 File Offset: 0x00002840
		private static IEnumerable<string> GetHeaderSplitImplementation(string[] values)
		{
			foreach (HeaderSegment segment in new HeaderSegmentCollection(values))
			{
				HeaderSegment headerSegment = segment;
				if (headerSegment.Data.HasValue)
				{
					HeaderSegment headerSegment2 = segment;
					yield return OwinHelpers.DeQuote(headerSegment2.Data.Value);
				}
			}
			yield break;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00004660 File Offset: 0x00002860
		public static string[] GetHeaderUnmodified(IDictionary<string, string[]> headers, string key)
		{
			if (headers == null)
			{
				throw new ArgumentNullException("headers");
			}
			string[] array;
			if (!headers.TryGetValue(key, out array))
			{
				return null;
			}
			return array;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000468C File Offset: 0x0000288C
		public static void SetHeader(IDictionary<string, string[]> headers, string key, string value)
		{
			if (headers == null)
			{
				throw new ArgumentNullException("headers");
			}
			if (string.IsNullOrWhiteSpace(key))
			{
				throw new ArgumentNullException("key");
			}
			if (string.IsNullOrWhiteSpace(value))
			{
				headers.Remove(key);
				return;
			}
			headers[key] = new string[] { value };
		}

		// Token: 0x0600010A RID: 266 RVA: 0x000046E8 File Offset: 0x000028E8
		public static void SetHeaderJoined(IDictionary<string, string[]> headers, string key, params string[] values)
		{
			if (headers == null)
			{
				throw new ArgumentNullException("headers");
			}
			if (string.IsNullOrWhiteSpace(key))
			{
				throw new ArgumentNullException("key");
			}
			if (values == null || values.Length == 0)
			{
				headers.Remove(key);
				return;
			}
			string[] array = new string[1];
			array[0] = string.Join(",", values.Select<string, string>((string value) => OwinHelpers.QuoteIfNeeded(value)));
			headers[key] = array;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00004768 File Offset: 0x00002968
		private static string QuoteIfNeeded(string value)
		{
			if (!string.IsNullOrWhiteSpace(value) && value.Contains(',') && (value[0] != '"' || value[value.Length - 1] != '"'))
			{
				value = '"' + value + '"';
			}
			return value;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x000047BC File Offset: 0x000029BC
		private static string DeQuote(string value)
		{
			if (!string.IsNullOrWhiteSpace(value) && value.Length > 1 && value[0] == '"' && value[value.Length - 1] == '"')
			{
				value = value.Substring(1, value.Length - 2);
			}
			return value;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00004809 File Offset: 0x00002A09
		public static void SetHeaderUnmodified(IDictionary<string, string[]> headers, string key, params string[] values)
		{
			if (headers == null)
			{
				throw new ArgumentNullException("headers");
			}
			if (string.IsNullOrWhiteSpace(key))
			{
				throw new ArgumentNullException("key");
			}
			if (values == null || values.Length == 0)
			{
				headers.Remove(key);
				return;
			}
			headers[key] = values;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00004845 File Offset: 0x00002A45
		public static void SetHeaderUnmodified(IDictionary<string, string[]> headers, string key, IEnumerable<string> values)
		{
			if (headers == null)
			{
				throw new ArgumentNullException("headers");
			}
			headers[key] = values.ToArray<string>();
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00004864 File Offset: 0x00002A64
		public static void AppendHeader(IDictionary<string, string[]> headers, string key, string values)
		{
			if (string.IsNullOrWhiteSpace(values))
			{
				return;
			}
			string header = OwinHelpers.GetHeader(headers, key);
			if (header == null)
			{
				OwinHelpers.SetHeader(headers, key, values);
				return;
			}
			headers[key] = new string[] { header + "," + values };
		}

		// Token: 0x06000110 RID: 272 RVA: 0x000048B4 File Offset: 0x00002AB4
		public static void AppendHeaderJoined(IDictionary<string, string[]> headers, string key, params string[] values)
		{
			if (values == null || values.Length == 0)
			{
				return;
			}
			string header = OwinHelpers.GetHeader(headers, key);
			if (header == null)
			{
				OwinHelpers.SetHeaderJoined(headers, key, values);
				return;
			}
			string[] array = new string[1];
			array[0] = header + "," + string.Join(",", values.Select<string, string>((string value) => OwinHelpers.QuoteIfNeeded(value)));
			headers[key] = array;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00004928 File Offset: 0x00002B28
		public static void AppendHeaderUnmodified(IDictionary<string, string[]> headers, string key, params string[] values)
		{
			if (values == null || values.Length == 0)
			{
				return;
			}
			string[] headerUnmodified = OwinHelpers.GetHeaderUnmodified(headers, key);
			if (headerUnmodified == null)
			{
				OwinHelpers.SetHeaderUnmodified(headers, key, values);
				return;
			}
			OwinHelpers.SetHeaderUnmodified(headers, key, headerUnmodified.Concat<string>(values));
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00004960 File Offset: 0x00002B60
		internal static IDictionary<string, string[]> GetQuery(IOwinRequest request)
		{
			IDictionary<string, string[]> dictionary = request.Get<IDictionary<string, string[]>>("Microsoft.Owin.Query#dictionary");
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
				request.Set<IDictionary<string, string[]>>("Microsoft.Owin.Query#dictionary", dictionary);
			}
			string value = request.QueryString.Value;
			if (request.Get<string>("Microsoft.Owin.Query#text") != value)
			{
				dictionary.Clear();
				Dictionary<string, List<string>> dictionary2 = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
				OwinHelpers.ParseDelimited(value, OwinHelpers.AmpersandAndSemicolon, OwinHelpers.AppendItemCallback, dictionary2);
				foreach (KeyValuePair<string, List<string>> keyValuePair in dictionary2)
				{
					dictionary.Add(keyValuePair.Key, keyValuePair.Value.ToArray());
				}
				request.Set<string>("Microsoft.Owin.Query#text", value);
			}
			return dictionary;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00004A3C File Offset: 0x00002C3C
		internal static IFormCollection GetForm(string text)
		{
			IDictionary<string, string[]> dictionary = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
			Dictionary<string, List<string>> dictionary2 = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
			OwinHelpers.ParseDelimited(text, new char[] { '&' }, OwinHelpers.AppendItemCallback, dictionary2);
			foreach (KeyValuePair<string, List<string>> keyValuePair in dictionary2)
			{
				dictionary.Add(keyValuePair.Key, keyValuePair.Value.ToArray());
			}
			return new FormCollection(dictionary);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00004AD4 File Offset: 0x00002CD4
		internal static string GetJoinedValue(IDictionary<string, string[]> store, string key)
		{
			string[] unmodifiedValues = OwinHelpers.GetUnmodifiedValues(store, key);
			if (unmodifiedValues != null)
			{
				return string.Join(",", unmodifiedValues);
			}
			return null;
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00004AFC File Offset: 0x00002CFC
		internal static string[] GetUnmodifiedValues(IDictionary<string, string[]> store, string key)
		{
			if (store == null)
			{
				throw new ArgumentNullException("store");
			}
			string[] array;
			if (!store.TryGetValue(key, out array))
			{
				return null;
			}
			return array;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00004B28 File Offset: 0x00002D28
		internal static string GetHost(IOwinRequest request)
		{
			IHeaderDictionary headers = request.Headers;
			string header = OwinHelpers.GetHeader(headers, "Host");
			if (!string.IsNullOrWhiteSpace(header))
			{
				return header;
			}
			string text = request.LocalIpAddress ?? "localhost";
			string text2 = request.Get<string>("server.LocalPort");
			if (!string.IsNullOrWhiteSpace(text2))
			{
				return text + ":" + text2;
			}
			return text;
		}

		// Token: 0x04000078 RID: 120
		private static readonly Action<string, string, object> AddCookieCallback = delegate(string name, string value, object state)
		{
			IDictionary<string, string> dictionary = (IDictionary<string, string>)state;
			if (!dictionary.ContainsKey(name))
			{
				dictionary.Add(name, value);
			}
		};

		// Token: 0x04000079 RID: 121
		private static readonly char[] SemicolonAndComma = new char[] { ';', ',' };

		// Token: 0x0400007A RID: 122
		private static readonly Action<string, string, object> AppendItemCallback = delegate(string name, string value, object state)
		{
			IDictionary<string, List<string>> dictionary2 = (IDictionary<string, List<string>>)state;
			List<string> list;
			if (!dictionary2.TryGetValue(name, out list))
			{
				dictionary2.Add(name, new List<string>(1) { value });
				return;
			}
			list.Add(value);
		};

		// Token: 0x0400007B RID: 123
		private static readonly char[] AmpersandAndSemicolon = new char[] { '&', ';' };
	}
}
