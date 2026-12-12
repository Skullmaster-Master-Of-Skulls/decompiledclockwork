using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Microsoft.Owin.Infrastructure
{
	// Token: 0x02000143 RID: 323
	internal class ChunkingCookieManager : ICookieManager
	{
		// Token: 0x06000899 RID: 2201 RVA: 0x0001CDC8 File Offset: 0x0001AFC8
		public ChunkingCookieManager()
		{
			this.ChunkSize = new int?(4090);
			this.ThrowForPartialCookies = true;
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x0600089A RID: 2202 RVA: 0x0001CDE8 File Offset: 0x0001AFE8
		// (set) Token: 0x0600089B RID: 2203 RVA: 0x0001CDF0 File Offset: 0x0001AFF0
		public int? ChunkSize { get; set; }

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x0600089C RID: 2204 RVA: 0x0001CDFC File Offset: 0x0001AFFC
		// (set) Token: 0x0600089D RID: 2205 RVA: 0x0001CE04 File Offset: 0x0001B004
		public bool ThrowForPartialCookies { get; set; }

		// Token: 0x0600089E RID: 2206 RVA: 0x0001CE10 File Offset: 0x0001B010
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

		// Token: 0x0600089F RID: 2207 RVA: 0x0001CE60 File Offset: 0x0001B060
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

		// Token: 0x060008A0 RID: 2208 RVA: 0x0001CFAC File Offset: 0x0001B1AC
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

		// Token: 0x060008A1 RID: 2209 RVA: 0x0001D3A0 File Offset: 0x0001B5A0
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

		// Token: 0x060008A2 RID: 2210 RVA: 0x0001D660 File Offset: 0x0001B860
		private static bool IsQuoted(string value)
		{
			return value.Length >= 2 && value[0] == '"' && value[value.Length - 1] == '"';
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x0001D690 File Offset: 0x0001B890
		private static string RemoveQuotes(string value)
		{
			return value.Substring(1, value.Length - 2);
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x0001D6A4 File Offset: 0x0001B8A4
		private static string Quote(string value)
		{
			return '"' + value + '"';
		}
	}
}
