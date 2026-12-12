using System;
using System.Text;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000F2 RID: 242
	internal class UrlEncoder
	{
		// Token: 0x06000813 RID: 2067 RVA: 0x000020FD File Offset: 0x000002FD
		private UrlEncoder()
		{
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x0003BFEA File Offset: 0x0003A1EA
		internal static string EscapeString(string s, Encoding e)
		{
			return UrlEncoder.EscapeStringInternal(s, (e == null) ? new ASCIIEncoding() : e, false);
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x0003BFFE File Offset: 0x0003A1FE
		internal static string UrlEscapeString(string s, Encoding e)
		{
			return UrlEncoder.EscapeStringInternal(s, (e == null) ? new ASCIIEncoding() : e, true);
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x0003C014 File Offset: 0x0003A214
		private static string EscapeStringInternal(string s, Encoding e, bool escapeUriStuff)
		{
			if (s == null)
			{
				return null;
			}
			byte[] bytes = e.GetBytes(s);
			StringBuilder stringBuilder = new StringBuilder(bytes.Length);
			foreach (byte b in bytes)
			{
				char c = (char)b;
				if (b > 127 || b < 32 || c == '%' || (escapeUriStuff && !UrlEncoder.IsSafe(c)))
				{
					UrlEncoder.HexEscape8(stringBuilder, c);
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x0003C084 File Offset: 0x0003A284
		internal static string UrlEscapeStringUnicode(string s)
		{
			int length = s.Length;
			StringBuilder stringBuilder = new StringBuilder(length);
			for (int i = 0; i < length; i++)
			{
				char c = s[i];
				if (UrlEncoder.IsSafe(c))
				{
					stringBuilder.Append(c);
				}
				else if (c == ' ')
				{
					stringBuilder.Append('+');
				}
				else if ((c & 'ﾀ') == '\0')
				{
					UrlEncoder.HexEscape8(stringBuilder, c);
				}
				else
				{
					UrlEncoder.HexEscape16(stringBuilder, c);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x0003C0F4 File Offset: 0x0003A2F4
		private static void HexEscape8(StringBuilder sb, char c)
		{
			sb.Append('%');
			sb.Append(UrlEncoder.HexUpperChars[(int)((c >> 4) & '\u000f')]);
			sb.Append(UrlEncoder.HexUpperChars[(int)(c & '\u000f')]);
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x0003C124 File Offset: 0x0003A324
		private static void HexEscape16(StringBuilder sb, char c)
		{
			sb.Append("%u");
			sb.Append(UrlEncoder.HexUpperChars[(int)((c >> 12) & '\u000f')]);
			sb.Append(UrlEncoder.HexUpperChars[(int)((c >> 8) & '\u000f')]);
			sb.Append(UrlEncoder.HexUpperChars[(int)((c >> 4) & '\u000f')]);
			sb.Append(UrlEncoder.HexUpperChars[(int)(c & '\u000f')]);
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x0003C188 File Offset: 0x0003A388
		private static bool IsSafe(char ch)
		{
			if ((ch >= 'a' && ch <= 'z') || (ch >= 'A' && ch <= 'Z') || (ch >= '0' && ch <= '9'))
			{
				return true;
			}
			if (ch != '!')
			{
				switch (ch)
				{
				case '\'':
				case '(':
				case ')':
				case '*':
				case '-':
				case '.':
					return true;
				case '+':
				case ',':
					break;
				default:
					if (ch == '_')
					{
						return true;
					}
					break;
				}
				return false;
			}
			return true;
		}

		// Token: 0x0400052B RID: 1323
		private const int Max16BitUtf8SequenceLength = 4;

		// Token: 0x0400052C RID: 1324
		internal static readonly char[] HexUpperChars = new char[]
		{
			'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
			'A', 'B', 'C', 'D', 'E', 'F'
		};
	}
}
