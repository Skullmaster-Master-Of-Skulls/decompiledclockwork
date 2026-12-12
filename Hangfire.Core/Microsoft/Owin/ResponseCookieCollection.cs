using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Microsoft.Owin
{
	// Token: 0x02000160 RID: 352
	internal class ResponseCookieCollection
	{
		// Token: 0x060009BF RID: 2495 RVA: 0x0001FD70 File Offset: 0x0001DF70
		public ResponseCookieCollection(IHeaderDictionary headers)
		{
			if (headers == null)
			{
				throw new ArgumentNullException("headers");
			}
			this.Headers = headers;
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x0001FD90 File Offset: 0x0001DF90
		// (set) Token: 0x060009C1 RID: 2497 RVA: 0x0001FD98 File Offset: 0x0001DF98
		private IHeaderDictionary Headers { get; set; }

		// Token: 0x060009C2 RID: 2498 RVA: 0x0001FDA4 File Offset: 0x0001DFA4
		public void Append(string key, string value)
		{
			this.Headers.AppendValues("Set-Cookie", new string[] { Uri.EscapeDataString(key) + "=" + Uri.EscapeDataString(value) + "; path=/" });
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x0001FDF0 File Offset: 0x0001DFF0
		public void Append(string key, string value, CookieOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			bool flag = !string.IsNullOrEmpty(options.Domain);
			bool flag2 = !string.IsNullOrEmpty(options.Path);
			bool flag3 = options.Expires != null;
			string text = string.Concat(new string[]
			{
				Uri.EscapeDataString(key),
				"=",
				Uri.EscapeDataString(value ?? string.Empty),
				(!flag) ? null : "; domain=",
				(!flag) ? null : options.Domain,
				(!flag2) ? null : "; path=",
				(!flag2) ? null : options.Path,
				(!flag3) ? null : "; expires=",
				(!flag3) ? null : (options.Expires.Value.ToString("ddd, dd-MMM-yyyy HH:mm:ss ", CultureInfo.InvariantCulture) + "GMT"),
				(!options.Secure) ? null : "; secure",
				(!options.HttpOnly) ? null : "; HttpOnly"
			});
			this.Headers.AppendValues("Set-Cookie", new string[] { text });
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x0001FF84 File Offset: 0x0001E184
		public void Delete(string key)
		{
			Func<string, bool> predicate = (string value) => value.StartsWith(key + "=", StringComparison.OrdinalIgnoreCase);
			string[] array = new string[] { Uri.EscapeDataString(key) + "=; expires=Thu, 01-Jan-1970 00:00:00 GMT" };
			IList<string> values = this.Headers.GetValues("Set-Cookie");
			if (values == null || values.Count == 0)
			{
				this.Headers.SetValues("Set-Cookie", array);
				return;
			}
			this.Headers.SetValues("Set-Cookie", values.Where<string>((string value) => !predicate(value)).Concat<string>(array).ToArray<string>());
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x00020048 File Offset: 0x0001E248
		public void Delete(string key, CookieOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			bool flag = !string.IsNullOrEmpty(options.Domain);
			bool flag2 = !string.IsNullOrEmpty(options.Path);
			Func<string, bool> rejectPredicate;
			if (flag)
			{
				rejectPredicate = (string value) => value.StartsWith(key + "=", StringComparison.OrdinalIgnoreCase) && value.IndexOf("domain=" + options.Domain, StringComparison.OrdinalIgnoreCase) != -1;
			}
			else if (flag2)
			{
				rejectPredicate = (string value) => value.StartsWith(key + "=", StringComparison.OrdinalIgnoreCase) && value.IndexOf("path=" + options.Path, StringComparison.OrdinalIgnoreCase) != -1;
			}
			else
			{
				rejectPredicate = (string value) => value.StartsWith(key + "=", StringComparison.OrdinalIgnoreCase);
			}
			IList<string> values = this.Headers.GetValues("Set-Cookie");
			if (values != null)
			{
				this.Headers.SetValues("Set-Cookie", values.Where<string>((string value) => !rejectPredicate(value)).ToArray<string>());
			}
			this.Append(key, string.Empty, new CookieOptions
			{
				Path = options.Path,
				Domain = options.Domain,
				Expires = new DateTime?(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc))
			});
		}
	}
}
