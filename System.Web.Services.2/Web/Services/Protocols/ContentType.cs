using System;
using System.Text;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000F3 RID: 243
	internal class ContentType
	{
		// Token: 0x0600081C RID: 2076 RVA: 0x000020FD File Offset: 0x000002FD
		private ContentType()
		{
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x0003C204 File Offset: 0x0003A404
		internal static string GetBase(string contentType)
		{
			int num = contentType.IndexOf(';');
			if (num >= 0)
			{
				return contentType.Substring(0, num);
			}
			return contentType;
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x0003C228 File Offset: 0x0003A428
		internal static string GetMediaType(string contentType)
		{
			string @base = ContentType.GetBase(contentType);
			int num = @base.IndexOf('/');
			if (num >= 0)
			{
				return @base.Substring(0, num);
			}
			return @base;
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x0003C253 File Offset: 0x0003A453
		internal static string GetCharset(string contentType)
		{
			return ContentType.GetParameter(contentType, "charset");
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x0003C260 File Offset: 0x0003A460
		internal static string GetAction(string contentType)
		{
			return ContentType.GetParameter(contentType, "action");
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x0003C270 File Offset: 0x0003A470
		private static string GetParameter(string contentType, string paramName)
		{
			string[] array = contentType.Split(new char[] { ';' });
			for (int i = 1; i < array.Length; i++)
			{
				string text = array[i].TrimStart(null);
				if (string.Compare(text, 0, paramName, 0, paramName.Length, StringComparison.OrdinalIgnoreCase) == 0)
				{
					int num = text.IndexOf('=', paramName.Length);
					if (num >= 0)
					{
						return text.Substring(num + 1).Trim(new char[] { ' ', '\'', '"', '\t' });
					}
				}
			}
			return null;
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x0003C2ED File Offset: 0x0003A4ED
		internal static bool MatchesBase(string contentType, string baseContentType)
		{
			return string.Compare(ContentType.GetBase(contentType), baseContentType, StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x0003C2FF File Offset: 0x0003A4FF
		internal static bool IsApplication(string contentType)
		{
			return string.Compare(ContentType.GetMediaType(contentType), "application", StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x0003C318 File Offset: 0x0003A518
		internal static bool IsSoap(string contentType)
		{
			string @base = ContentType.GetBase(contentType);
			return string.Compare(@base, "text/xml", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(@base, "application/soap+xml", StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x0003C34C File Offset: 0x0003A54C
		internal static bool IsXml(string contentType)
		{
			string @base = ContentType.GetBase(contentType);
			return string.Compare(@base, "text/xml", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(@base, "application/xml", StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x0003C380 File Offset: 0x0003A580
		internal static bool IsHtml(string contentType)
		{
			string @base = ContentType.GetBase(contentType);
			return string.Compare(@base, "text/html", StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x0003C3A3 File Offset: 0x0003A5A3
		internal static string Compose(string contentType, Encoding encoding)
		{
			return ContentType.Compose(contentType, encoding, null);
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x0003C3B0 File Offset: 0x0003A5B0
		internal static string Compose(string contentType, Encoding encoding, string action)
		{
			if (encoding == null && action == null)
			{
				return contentType;
			}
			StringBuilder stringBuilder = new StringBuilder(contentType);
			if (encoding != null)
			{
				stringBuilder.Append("; charset=");
				stringBuilder.Append(encoding.WebName);
			}
			if (action != null)
			{
				stringBuilder.Append("; action=\"");
				stringBuilder.Append(action);
				stringBuilder.Append("\"");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400052D RID: 1325
		internal const string TextBase = "text";

		// Token: 0x0400052E RID: 1326
		internal const string TextXml = "text/xml";

		// Token: 0x0400052F RID: 1327
		internal const string TextPlain = "text/plain";

		// Token: 0x04000530 RID: 1328
		internal const string TextHtml = "text/html";

		// Token: 0x04000531 RID: 1329
		internal const string ApplicationBase = "application";

		// Token: 0x04000532 RID: 1330
		internal const string ApplicationXml = "application/xml";

		// Token: 0x04000533 RID: 1331
		internal const string ApplicationSoap = "application/soap+xml";

		// Token: 0x04000534 RID: 1332
		internal const string ApplicationOctetStream = "application/octet-stream";

		// Token: 0x04000535 RID: 1333
		internal const string ContentEncoding = "Content-Encoding";
	}
}
