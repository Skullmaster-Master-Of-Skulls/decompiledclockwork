using System;
using System.Text;

namespace System.Web.Util
{
	// Token: 0x020001D6 RID: 470
	internal static class UriUtil
	{
		// Token: 0x06001785 RID: 6021 RVA: 0x00049979 File Offset: 0x00047B79
		internal static Uri BuildUri(string scheme, string serverName, string port, string path, string queryString)
		{
			return UriUtil.BuildUriImpl(scheme, serverName, port, path, queryString, AppSettings.UseLegacyRequestUrlGeneration);
		}

		// Token: 0x06001786 RID: 6022 RVA: 0x0004998C File Offset: 0x00047B8C
		internal static Uri BuildUriImpl(string scheme, string serverName, string port, string path, string queryString, bool useLegacyRequestUrlGeneration)
		{
			if (!useLegacyRequestUrlGeneration)
			{
				if (path != null)
				{
					path = UriUtil.EscapeForPath(path);
				}
				if (queryString != null)
				{
					string text = queryString.Replace("#", "%23");
					queryString = text;
				}
			}
			if (port != null)
			{
				port = ":" + port;
			}
			string text2 = string.Concat(new string[] { scheme, "://", serverName, port, path, queryString });
			return new Uri(text2);
		}

		// Token: 0x06001787 RID: 6023 RVA: 0x00049A00 File Offset: 0x00047C00
		private static string EscapeForPath(string unescaped)
		{
			if (string.IsNullOrEmpty(unescaped) || UriUtil.ContainsOnlyPathSafeCharacters(unescaped))
			{
				return unescaped;
			}
			string text = Uri.EscapeDataString(unescaped);
			if (string.Equals(text, unescaped, StringComparison.Ordinal))
			{
				return unescaped;
			}
			StringBuilder stringBuilder = new StringBuilder(text);
			stringBuilder.Replace("%21", "!");
			stringBuilder.Replace("%24", "$");
			stringBuilder.Replace("%26", "&");
			stringBuilder.Replace("%27", "'");
			stringBuilder.Replace("%28", "(");
			stringBuilder.Replace("%29", ")");
			stringBuilder.Replace("%2A", "*");
			stringBuilder.Replace("%2B", "+");
			stringBuilder.Replace("%2C", ",");
			stringBuilder.Replace("%2F", "/");
			stringBuilder.Replace("%3A", ":");
			stringBuilder.Replace("%3B", ";");
			stringBuilder.Replace("%3D", "=");
			stringBuilder.Replace("%40", "@");
			return stringBuilder.ToString();
		}

		// Token: 0x06001788 RID: 6024 RVA: 0x00049B30 File Offset: 0x00047D30
		private static bool ContainsOnlyPathSafeCharacters(string input)
		{
			foreach (char c in input)
			{
				if (('a' > c || c > 'z') && ('A' > c || c > 'Z') && ('0' > c || c > '9'))
				{
					if (c <= '@')
					{
						switch (c)
						{
						case '!':
						case '$':
						case '&':
						case '\'':
						case '(':
						case ')':
						case '*':
						case '+':
						case ',':
						case '-':
						case '.':
						case '/':
						case ':':
						case ';':
						case '=':
							goto IL_00CE;
						case '"':
						case '#':
						case '%':
						case '0':
						case '1':
						case '2':
						case '3':
						case '4':
						case '5':
						case '6':
						case '7':
						case '8':
						case '9':
						case '<':
							break;
						default:
							if (c == '@')
							{
								goto IL_00CE;
							}
							break;
						}
					}
					else if (c == '_' || c == '~')
					{
						goto IL_00CE;
					}
					return false;
				}
				IL_00CE:;
			}
			return true;
		}

		// Token: 0x06001789 RID: 6025 RVA: 0x00049C1C File Offset: 0x00047E1C
		internal static void ExtractQueryAndFragment(string input, out string path, out string queryAndFragment)
		{
			int num = input.IndexOfAny(UriUtil._queryFragmentSeparators);
			if (num != -1)
			{
				path = input.Substring(0, num);
				queryAndFragment = input.Substring(num);
				return;
			}
			path = input;
			queryAndFragment = null;
		}

		// Token: 0x0600178A RID: 6026 RVA: 0x00049C54 File Offset: 0x00047E54
		internal static bool IsSafeScheme(string url)
		{
			return url.IndexOf(":", StringComparison.Ordinal) == -1 || url.StartsWith("http:", StringComparison.OrdinalIgnoreCase) || url.StartsWith("https:", StringComparison.OrdinalIgnoreCase) || url.StartsWith("ftp:", StringComparison.OrdinalIgnoreCase) || url.StartsWith("file:", StringComparison.OrdinalIgnoreCase) || url.StartsWith("news:", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600178B RID: 6027 RVA: 0x00049CB8 File Offset: 0x00047EB8
		internal static bool TrySplitUriForPathEncode(string input, out string schemeAndAuthority, out string path, out string queryAndFragment, bool checkScheme)
		{
			string text;
			UriUtil.ExtractQueryAndFragment(input, out text, out queryAndFragment);
			bool flag = !checkScheme || UriUtil.IsSafeScheme(text);
			Uri uri;
			if (flag && Uri.TryCreate(text, UriKind.Absolute, out uri))
			{
				string authority = uri.Authority;
				if (!string.IsNullOrEmpty(authority))
				{
					int num = text.IndexOf(authority, StringComparison.OrdinalIgnoreCase);
					if (num != -1)
					{
						int num2 = num + authority.Length;
						schemeAndAuthority = text.Substring(0, num2);
						path = text.Substring(num2);
						return true;
					}
				}
			}
			schemeAndAuthority = null;
			path = null;
			queryAndFragment = null;
			return false;
		}

		// Token: 0x04001719 RID: 5913
		private static readonly char[] _queryFragmentSeparators = new char[] { '?', '#' };
	}
}
