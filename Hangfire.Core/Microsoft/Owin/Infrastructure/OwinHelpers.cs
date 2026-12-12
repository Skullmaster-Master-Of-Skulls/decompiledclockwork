using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Owin.Infrastructure
{
	// Token: 0x02000154 RID: 340
	internal static class OwinHelpers
	{
		// Token: 0x06000948 RID: 2376 RVA: 0x0001E130 File Offset: 0x0001C330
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

		// Token: 0x06000949 RID: 2377 RVA: 0x0001E1B8 File Offset: 0x0001C3B8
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

		// Token: 0x0600094A RID: 2378 RVA: 0x0001E284 File Offset: 0x0001C484
		public static string GetHeader(IDictionary<string, string[]> headers, string key)
		{
			string[] headerUnmodified = OwinHelpers.GetHeaderUnmodified(headers, key);
			if (headerUnmodified != null)
			{
				return string.Join(",", headerUnmodified);
			}
			return null;
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x0001E2B0 File Offset: 0x0001C4B0
		public static IEnumerable<string> GetHeaderSplit(IDictionary<string, string[]> headers, string key)
		{
			string[] headerUnmodified = OwinHelpers.GetHeaderUnmodified(headers, key);
			if (headerUnmodified != null)
			{
				return OwinHelpers.GetHeaderSplitImplementation(headerUnmodified);
			}
			return null;
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0001E2D8 File Offset: 0x0001C4D8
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

		// Token: 0x0600094D RID: 2381 RVA: 0x0001E2FC File Offset: 0x0001C4FC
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

		// Token: 0x0600094E RID: 2382 RVA: 0x0001E330 File Offset: 0x0001C530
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

		// Token: 0x0600094F RID: 2383 RVA: 0x0001E394 File Offset: 0x0001C594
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

		// Token: 0x06000950 RID: 2384 RVA: 0x0001E428 File Offset: 0x0001C628
		private static string QuoteIfNeeded(string value)
		{
			if (!string.IsNullOrWhiteSpace(value) && value.Contains(',') && (value[0] != '"' || value[value.Length - 1] != '"'))
			{
				value = '"' + value + '"';
			}
			return value;
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x0001E48C File Offset: 0x0001C68C
		private static string DeQuote(string value)
		{
			if (!string.IsNullOrWhiteSpace(value) && value.Length > 1 && value[0] == '"' && value[value.Length - 1] == '"')
			{
				value = value.Substring(1, value.Length - 2);
			}
			return value;
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x0001E4EC File Offset: 0x0001C6EC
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

		// Token: 0x06000953 RID: 2387 RVA: 0x0001E544 File Offset: 0x0001C744
		public static void SetHeaderUnmodified(IDictionary<string, string[]> headers, string key, IEnumerable<string> values)
		{
			if (headers == null)
			{
				throw new ArgumentNullException("headers");
			}
			headers[key] = values.ToArray<string>();
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x0001E564 File Offset: 0x0001C764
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

		// Token: 0x06000955 RID: 2389 RVA: 0x0001E5BC File Offset: 0x0001C7BC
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

		// Token: 0x06000956 RID: 2390 RVA: 0x0001E640 File Offset: 0x0001C840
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

		// Token: 0x06000957 RID: 2391 RVA: 0x0001E688 File Offset: 0x0001C888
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

		// Token: 0x06000958 RID: 2392 RVA: 0x0001E770 File Offset: 0x0001C970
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

		// Token: 0x06000959 RID: 2393 RVA: 0x0001E80C File Offset: 0x0001CA0C
		internal static string GetJoinedValue(IDictionary<string, string[]> store, string key)
		{
			string[] unmodifiedValues = OwinHelpers.GetUnmodifiedValues(store, key);
			if (unmodifiedValues != null)
			{
				return string.Join(",", unmodifiedValues);
			}
			return null;
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x0001E838 File Offset: 0x0001CA38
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

		// Token: 0x0600095B RID: 2395 RVA: 0x0001E86C File Offset: 0x0001CA6C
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

		// Token: 0x040002ED RID: 749
		private static readonly Action<string, string, object> AddCookieCallback = delegate(string name, string value, object state)
		{
			IDictionary<string, string> dictionary = (IDictionary<string, string>)state;
			if (!dictionary.ContainsKey(name))
			{
				dictionary.Add(name, value);
			}
		};

		// Token: 0x040002EE RID: 750
		private static readonly char[] SemicolonAndComma = new char[] { ';', ',' };

		// Token: 0x040002EF RID: 751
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

		// Token: 0x040002F0 RID: 752
		private static readonly char[] AmpersandAndSemicolon = new char[] { '&', ';' };
	}
}
