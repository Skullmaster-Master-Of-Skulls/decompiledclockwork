using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Microsoft.Owin
{
	/// <summary>
	/// A wrapper for the response Set-Cookie header
	/// </summary>
	// Token: 0x02000034 RID: 52
	public class ResponseCookieCollection
	{
		/// <summary>
		/// Create a new wrapper
		/// </summary>
		/// <param name="headers"></param>
		// Token: 0x0600017A RID: 378 RVA: 0x00005E34 File Offset: 0x00004034
		public ResponseCookieCollection(IHeaderDictionary headers)
		{
			if (headers == null)
			{
				throw new ArgumentNullException("headers");
			}
			this.Headers = headers;
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600017B RID: 379 RVA: 0x00005E51 File Offset: 0x00004051
		// (set) Token: 0x0600017C RID: 380 RVA: 0x00005E59 File Offset: 0x00004059
		private IHeaderDictionary Headers { get; set; }

		/// <summary>
		/// Add a new cookie and value
		/// </summary>
		/// <param name="key"></param>
		/// <param name="value"></param>
		// Token: 0x0600017D RID: 381 RVA: 0x00005E64 File Offset: 0x00004064
		public void Append(string key, string value)
		{
			this.Headers.AppendValues("Set-Cookie", new string[] { Uri.EscapeDataString(key) + "=" + Uri.EscapeDataString(value) + "; path=/" });
		}

		/// <summary>
		/// Add a new cookie
		/// </summary>
		/// <param name="key"></param>
		/// <param name="value"></param>
		/// <param name="options"></param>
		// Token: 0x0600017E RID: 382 RVA: 0x00005EA8 File Offset: 0x000040A8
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

		/// <summary>
		/// Sets an expired cookie
		/// </summary>
		/// <param name="key"></param>
		// Token: 0x0600017F RID: 383 RVA: 0x00006028 File Offset: 0x00004228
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

		/// <summary>
		/// Sets an expired cookie
		/// </summary>
		/// <param name="key"></param>
		/// <param name="options"></param>
		// Token: 0x06000180 RID: 384 RVA: 0x0000618C File Offset: 0x0000438C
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
