using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Microsoft.Owin.Infrastructure
{
	/// <summary>
	/// This handles cookies that are limited by per cookie length. It breaks down long cookies for responses, and reassembles them
	/// from requests.
	/// </summary>
	// Token: 0x0200000D RID: 13
	public class ChunkingCookieManager : ICookieManager
	{
		/// <summary>
		/// Creates a new instance of ChunkingCookieManager.
		/// </summary>
		// Token: 0x0600004D RID: 77 RVA: 0x0000275F File Offset: 0x0000095F
		public ChunkingCookieManager()
		{
			this.ChunkSize = new int?(4090);
			this.ThrowForPartialCookies = true;
		}

		/// <summary>
		/// The maximum size of cookie to send back to the client. If a cookie exceeds this size it will be broken down into multiple
		/// cookies. Set this value to null to disable this behavior. The default is 4090 characters, which is supported by all
		/// common browsers.
		///
		/// Note that browsers may also have limits on the total size of all cookies per domain, and on the number of cookies per domain.
		/// </summary>
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600004E RID: 78 RVA: 0x0000277E File Offset: 0x0000097E
		// (set) Token: 0x0600004F RID: 79 RVA: 0x00002786 File Offset: 0x00000986
		public int? ChunkSize { get; set; }

		/// <summary>
		/// Throw if not all chunks of a cookie are available on a request for re-assembly.
		/// </summary>
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000050 RID: 80 RVA: 0x0000278F File Offset: 0x0000098F
		// (set) Token: 0x06000051 RID: 81 RVA: 0x00002797 File Offset: 0x00000997
		public bool ThrowForPartialCookies { get; set; }

		// Token: 0x06000052 RID: 82 RVA: 0x000027A0 File Offset: 0x000009A0
		private static int ParseChunksCount(string value)
		{
			if (value != null && value.StartsWith("chunks:", StringComparison.Ordinal))
			{
				string text = value.Substring("chunks:".Length);
				int num;
				if (int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out num))
				{
					return num;
				}
			}
			return 0;
		}

		/// <summary>
		/// Get the reassembled cookie. Non chunked cookies are returned normally.
		/// Cookies with missing chunks just have their "chunks:XX" header returned.
		/// </summary>
		/// <param name="context"></param>
		/// <param name="key"></param>
		/// <returns>The reassembled cookie, if any, or null.</returns>
		// Token: 0x06000053 RID: 83 RVA: 0x000027E4 File Offset: 0x000009E4
		public string GetRequestCookie(IOwinContext context, string key)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			RequestCookieCollection cookies = context.Request.Cookies;
			string text = cookies[key];
			int num = ChunkingCookieManager.ParseChunksCount(text);
			if (num > 0)
			{
				bool flag = false;
				string[] array = new string[num];
				int i = 1;
				while (i <= num)
				{
					string text2 = cookies[key + "C" + i.ToString(CultureInfo.InvariantCulture)];
					if (text2 == null)
					{
						if (this.ThrowForPartialCookies)
						{
							int num2 = 0;
							for (int j = 0; j < i - 1; j++)
							{
								num2 += array[j].Length;
							}
							throw new FormatException(string.Format(CultureInfo.CurrentCulture, Resources.Exception_ImcompleteChunkedCookie, new object[]
							{
								i - 1,
								num,
								num2
							}));
						}
						return text;
					}
					else
					{
						if (ChunkingCookieManager.IsQuoted(text2))
						{
							flag = true;
							text2 = ChunkingCookieManager.RemoveQuotes(text2);
						}
						array[i - 1] = text2;
						i++;
					}
				}
				string text3 = string.Join(string.Empty, array);
				if (flag)
				{
					text3 = ChunkingCookieManager.Quote(text3);
				}
				return text3;
			}
			return text;
		}

		/// <summary>
		/// Appends a new response cookie to the Set-Cookie header. If the cookie is larger than the given size limit
		/// then it will be broken down into multiple cookies as follows:
		/// Set-Cookie: CookieName=chunks:3; path=/
		/// Set-Cookie: CookieNameC1=Segment1; path=/
		/// Set-Cookie: CookieNameC2=Segment2; path=/
		/// Set-Cookie: CookieNameC3=Segment3; path=/
		/// </summary>
		/// <param name="context"></param>
		/// <param name="key"></param>
		/// <param name="value"></param>
		/// <param name="options"></param>
		// Token: 0x06000054 RID: 84 RVA: 0x00002910 File Offset: 0x00000B10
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
			bool flag = !string.IsNullOrEmpty(options.Domain);
			bool flag2 = !string.IsNullOrEmpty(options.Path);
			bool flag3 = options.Expires != null;
			string text = Uri.EscapeDataString(key);
			string text2 = text + "=";
			string text3 = string.Concat(new string[]
			{
				(!flag) ? null : "; domain=",
				(!flag) ? null : options.Domain,
				(!flag2) ? null : "; path=",
				(!flag2) ? null : options.Path,
				(!flag3) ? null : "; expires=",
				(!flag3) ? null : (options.Expires.Value.ToString("ddd, dd-MMM-yyyy HH:mm:ss ", CultureInfo.InvariantCulture) + "GMT"),
				(!options.Secure) ? null : "; secure",
				(!options.HttpOnly) ? null : "; HttpOnly"
			});
			value = value ?? string.Empty;
			bool flag4 = false;
			if (ChunkingCookieManager.IsQuoted(value))
			{
				flag4 = true;
				value = ChunkingCookieManager.RemoveQuotes(value);
			}
			string text4 = Uri.EscapeDataString(value);
			IHeaderDictionary headers = context.Response.Headers;
			if (this.ChunkSize == null || this.ChunkSize.Value > text2.Length + text4.Length + text3.Length + (flag4 ? 2 : 0))
			{
				string text5 = text2 + (flag4 ? ChunkingCookieManager.Quote(text4) : text4) + text3;
				headers.AppendValues("Set-Cookie", new string[] { text5 });
				return;
			}
			if (this.ChunkSize.Value < text2.Length + text3.Length + (flag4 ? 2 : 0) + 10)
			{
				throw new InvalidOperationException(Resources.Exception_CookieLimitTooSmall);
			}
			int num = this.ChunkSize.Value - text2.Length - text3.Length - (flag4 ? 2 : 0) - 3;
			int num2 = (int)Math.Ceiling((double)text4.Length * 1.0 / (double)num);
			headers.AppendValues("Set-Cookie", new string[] { text2 + "chunks:" + num2.ToString(CultureInfo.InvariantCulture) + text3 });
			string[] array = new string[num2];
			int num3 = 0;
			for (int i = 1; i <= num2; i++)
			{
				int num4 = text4.Length - num3;
				int num5 = Math.Min(num, num4);
				string text6 = text4.Substring(num3, num5);
				num3 += num5;
				array[i - 1] = string.Concat(new string[]
				{
					text,
					"C",
					i.ToString(CultureInfo.InvariantCulture),
					"=",
					flag4 ? "\"" : string.Empty,
					text6,
					flag4 ? "\"" : string.Empty,
					text3
				});
			}
			headers.AppendValues("Set-Cookie", array);
		}

		/// <summary>
		/// Deletes the cookie with the given key by setting an expired state. If a matching chunked cookie exists on
		/// the request, delete each chunk.
		/// </summary>
		/// <param name="context"></param>
		/// <param name="key"></param>
		/// <param name="options"></param>
		// Token: 0x06000055 RID: 85 RVA: 0x00002D54 File Offset: 0x00000F54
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
			string text = Uri.EscapeDataString(key);
			List<string> keys = new List<string>();
			keys.Add(text + "=");
			string text2 = context.Request.Cookies[key];
			int num = ChunkingCookieManager.ParseChunksCount(text2);
			if (num > 0)
			{
				for (int i = 1; i <= num + 1; i++)
				{
					string text3 = text + "C" + i.ToString(CultureInfo.InvariantCulture);
					keys.Add(text3 + "=");
				}
			}
			bool flag = !string.IsNullOrEmpty(options.Domain);
			bool flag2 = !string.IsNullOrEmpty(options.Path);
			Func<string, bool> predicate = (string value) => keys.Any<string>((string k) => value.StartsWith(k, StringComparison.OrdinalIgnoreCase));
			Func<string, bool> rejectPredicate;
			if (flag)
			{
				rejectPredicate = (string value) => predicate(value) && value.IndexOf("domain=" + options.Domain, StringComparison.OrdinalIgnoreCase) != -1;
			}
			else if (flag2)
			{
				rejectPredicate = (string value) => predicate(value) && value.IndexOf("path=" + options.Path, StringComparison.OrdinalIgnoreCase) != -1;
			}
			else
			{
				rejectPredicate = (string value) => predicate(value);
			}
			IHeaderDictionary headers = context.Response.Headers;
			IList<string> values = headers.GetValues("Set-Cookie");
			if (values != null)
			{
				headers.SetValues("Set-Cookie", values.Where<string>((string value) => !rejectPredicate(value)).ToArray<string>());
			}
			this.AppendResponseCookie(context, key, string.Empty, new CookieOptions
			{
				Path = options.Path,
				Domain = options.Domain,
				Expires = new DateTime?(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc))
			});
			for (int j = 1; j <= num; j++)
			{
				this.AppendResponseCookie(context, key + "C" + j.ToString(CultureInfo.InvariantCulture), string.Empty, new CookieOptions
				{
					Path = options.Path,
					Domain = options.Domain,
					Expires = new DateTime?(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc))
				});
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002FE6 File Offset: 0x000011E6
		private static bool IsQuoted(string value)
		{
			return value.Length >= 2 && value[0] == '"' && value[value.Length - 1] == '"';
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003010 File Offset: 0x00001210
		private static string RemoveQuotes(string value)
		{
			return value.Substring(1, value.Length - 2);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003021 File Offset: 0x00001221
		private static string Quote(string value)
		{
			return '"' + value + '"';
		}
	}
}
