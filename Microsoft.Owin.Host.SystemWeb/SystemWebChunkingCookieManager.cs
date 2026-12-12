using System;
using System.Globalization;
using System.Web;
using Microsoft.Owin.Infrastructure;

namespace Microsoft.Owin.Host.SystemWeb
{
	/// <summary>
	/// This handles cookies that are limited by per cookie length. It breaks down long cookies for responses, and reassembles them
	/// from requests. The cookies are stored in the System.Web object model rather than directly in the headers.
	/// </summary>
	// Token: 0x0200000D RID: 13
	public class SystemWebChunkingCookieManager : ICookieManager
	{
		/// <summary>
		/// This handles cookies that are limited by per cookie length. It breaks down long cookies for responses, and reassembles them
		/// from requests. The cookies are stored in the System.Web object model rather than directly in the headers.
		/// </summary>
		// Token: 0x06000081 RID: 129 RVA: 0x000040DE File Offset: 0x000022DE
		public SystemWebChunkingCookieManager()
		{
			this.ChunkSize = new int?(4090);
			this.ThrowForPartialCookies = true;
			this.Fallback = new ChunkingCookieManager();
		}

		/// <summary>
		/// A fallback manager used if HttpContextBase can't be located.
		/// </summary>
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00004108 File Offset: 0x00002308
		// (set) Token: 0x06000083 RID: 131 RVA: 0x00004110 File Offset: 0x00002310
		public ICookieManager Fallback { get; set; }

		/// <summary>
		/// The maximum size of cookie to send back to the client. If a cookie exceeds this size it will be broken down into multiple
		/// cookies. Set this value to null to disable this behavior. The default is 4090 characters, which is supported by all
		/// common browsers.
		///
		/// Note that browsers may also have limits on the total size of all cookies per domain, and on the number of cookies per domain.
		/// </summary>
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00004119 File Offset: 0x00002319
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00004121 File Offset: 0x00002321
		public int? ChunkSize { get; set; }

		/// <summary>
		/// Throw if not all chunks of a cookie are available on a request for re-assembly.
		/// </summary>
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000086 RID: 134 RVA: 0x0000412A File Offset: 0x0000232A
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00004132 File Offset: 0x00002332
		public bool ThrowForPartialCookies { get; set; }

		// Token: 0x06000088 RID: 136 RVA: 0x0000413C File Offset: 0x0000233C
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
		// Token: 0x06000089 RID: 137 RVA: 0x00004180 File Offset: 0x00002380
		public string GetRequestCookie(IOwinContext context, string key)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			HttpContextBase httpContextBase = context.Get<HttpContextBase>(typeof(HttpContextBase).FullName);
			if (httpContextBase == null)
			{
				return this.Fallback.GetRequestCookie(context, key);
			}
			HttpCookieCollection cookies = httpContextBase.Request.Cookies;
			string text = Uri.EscapeDataString(key);
			HttpCookie httpCookie = cookies[text];
			if (httpCookie == null)
			{
				return null;
			}
			string value = httpCookie.Value;
			int num = SystemWebChunkingCookieManager.ParseChunksCount(value);
			if (num > 0)
			{
				bool flag = false;
				string[] array = new string[num];
				int i = 1;
				while (i <= num)
				{
					httpCookie = cookies[text + "C" + i.ToString(CultureInfo.InvariantCulture)];
					if (httpCookie == null)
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
						return Uri.UnescapeDataString(value);
					}
					else
					{
						string text2 = httpCookie.Value;
						if (SystemWebChunkingCookieManager.IsQuoted(text2))
						{
							flag = true;
							text2 = SystemWebChunkingCookieManager.RemoveQuotes(text2);
						}
						array[i - 1] = text2;
						i++;
					}
				}
				string text3 = string.Join(string.Empty, array);
				if (flag)
				{
					text3 = SystemWebChunkingCookieManager.Quote(text3);
				}
				return Uri.UnescapeDataString(text3);
			}
			return Uri.UnescapeDataString(value);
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
		// Token: 0x0600008A RID: 138 RVA: 0x00004308 File Offset: 0x00002508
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
			HttpContextBase httpContextBase = context.Get<HttpContextBase>(typeof(HttpContextBase).FullName);
			if (httpContextBase == null)
			{
				this.Fallback.AppendResponseCookie(context, key, value, options);
				return;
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
			if (SystemWebChunkingCookieManager.IsQuoted(value))
			{
				flag4 = true;
				value = SystemWebChunkingCookieManager.RemoveQuotes(value);
			}
			string text4 = Uri.EscapeDataString(value);
			if (this.ChunkSize == null || this.ChunkSize.Value > text2.Length + text4.Length + text3.Length + (flag4 ? 2 : 0))
			{
				HttpCookie httpCookie = new HttpCookie(text, text4);
				SystemWebChunkingCookieManager.SetOptions(httpCookie, options, flag, flag2, flag3);
				httpContextBase.Response.AppendCookie(httpCookie);
				return;
			}
			if (this.ChunkSize.Value < text2.Length + text3.Length + (flag4 ? 2 : 0) + 10)
			{
				throw new InvalidOperationException(Resources.Exception_CookieLimitTooSmall);
			}
			int num = this.ChunkSize.Value - text2.Length - text3.Length - (flag4 ? 2 : 0) - 3;
			int num2 = (int)Math.Ceiling((double)text4.Length * 1.0 / (double)num);
			HttpCookie httpCookie2 = new HttpCookie(text, "chunks:" + num2.ToString(CultureInfo.InvariantCulture));
			SystemWebChunkingCookieManager.SetOptions(httpCookie2, options, flag, flag2, flag3);
			httpContextBase.Response.AppendCookie(httpCookie2);
			int num3 = 0;
			for (int i = 1; i <= num2; i++)
			{
				int num4 = text4.Length - num3;
				int num5 = Math.Min(num, num4);
				string text5 = text4.Substring(num3, num5);
				num3 += num5;
				httpCookie2 = new HttpCookie(text + "C" + i.ToString(CultureInfo.InvariantCulture), flag4 ? SystemWebChunkingCookieManager.Quote(text5) : text5);
				SystemWebChunkingCookieManager.SetOptions(httpCookie2, options, flag, flag2, flag3);
				httpContextBase.Response.AppendCookie(httpCookie2);
			}
		}

		/// <summary>
		/// Deletes the cookie with the given key by setting an expired state. If a matching chunked cookie exists on
		/// the request, delete each chunk.
		/// </summary>
		/// <param name="context"></param>
		/// <param name="key"></param>
		/// <param name="options"></param>
		// Token: 0x0600008B RID: 139 RVA: 0x00004634 File Offset: 0x00002834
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
			HttpContextBase httpContextBase = context.Get<HttpContextBase>(typeof(HttpContextBase).FullName);
			if (httpContextBase == null)
			{
				this.Fallback.DeleteCookie(context, key, options);
				return;
			}
			string text = Uri.EscapeDataString(key);
			HttpCookieCollection cookies = httpContextBase.Request.Cookies;
			HttpCookie httpCookie = cookies[text];
			string text2 = ((httpCookie == null) ? null : httpCookie.Value);
			int num = SystemWebChunkingCookieManager.ParseChunksCount(text2);
			this.AppendResponseCookie(context, key, string.Empty, new CookieOptions
			{
				Path = options.Path,
				Domain = options.Domain,
				Expires = new DateTime?(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc))
			});
			for (int i = 1; i <= num; i++)
			{
				this.AppendResponseCookie(context, key + "C" + i.ToString(CultureInfo.InvariantCulture), string.Empty, new CookieOptions
				{
					Path = options.Path,
					Domain = options.Domain,
					Expires = new DateTime?(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc))
				});
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00004778 File Offset: 0x00002978
		private static void SetOptions(HttpCookie cookie, CookieOptions options, bool domainHasValue, bool pathHasValue, bool expiresHasValue)
		{
			if (domainHasValue)
			{
				cookie.Domain = options.Domain;
			}
			if (pathHasValue)
			{
				cookie.Path = options.Path;
			}
			if (expiresHasValue)
			{
				cookie.Expires = options.Expires.Value;
			}
			if (options.Secure)
			{
				cookie.Secure = true;
			}
			if (options.HttpOnly)
			{
				cookie.HttpOnly = true;
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000047D9 File Offset: 0x000029D9
		private static bool IsQuoted(string value)
		{
			return value.Length >= 2 && value[0] == '"' && value[value.Length - 1] == '"';
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00004803 File Offset: 0x00002A03
		private static string RemoveQuotes(string value)
		{
			return value.Substring(1, value.Length - 2);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00004814 File Offset: 0x00002A14
		private static string Quote(string value)
		{
			return '"' + value + '"';
		}
	}
}
