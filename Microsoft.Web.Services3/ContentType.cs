using System;
using System.Text;

namespace Microsoft.Web.Services3
{
	// Token: 0x0200002A RID: 42
	internal class ContentType
	{
		// Token: 0x06000176 RID: 374 RVA: 0x00007014 File Offset: 0x00006014
		internal static string GetBase(string contentType)
		{
			int num = contentType.IndexOf(';');
			if (num >= 0)
			{
				return contentType.Substring(0, num);
			}
			return contentType;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00007038 File Offset: 0x00006038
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

		// Token: 0x06000178 RID: 376 RVA: 0x00007063 File Offset: 0x00006063
		internal static string GetCharset(string contentType)
		{
			return ContentType.GetParameter(contentType, "charset");
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00007070 File Offset: 0x00006070
		internal static string GetAction(string contentType)
		{
			return ContentType.GetParameter(contentType, "action");
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00007088 File Offset: 0x00006088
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

		// Token: 0x0600017B RID: 379 RVA: 0x0000710A File Offset: 0x0000610A
		internal static bool MatchesBase(string contentType, string baseContentType)
		{
			return string.Compare(ContentType.GetBase(contentType), baseContentType, StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000711C File Offset: 0x0000611C
		internal static bool IsApplication(string contentType)
		{
			return string.Compare(ContentType.GetMediaType(contentType), "application", StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00007134 File Offset: 0x00006134
		internal static bool IsSoap(string contentType)
		{
			string @base = ContentType.GetBase(contentType);
			return string.Compare(@base, "text/xml", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(@base, "application/soap+xml", StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00007168 File Offset: 0x00006168
		internal static bool IsXml(string contentType)
		{
			string @base = ContentType.GetBase(contentType);
			return string.Compare(@base, "text/xml", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(@base, "application/xml", StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000719C File Offset: 0x0000619C
		internal static bool IsHtml(string contentType)
		{
			string @base = ContentType.GetBase(contentType);
			return string.Compare(@base, "text/html", StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x000071BF File Offset: 0x000061BF
		internal static string Compose(string contentType, Encoding encoding)
		{
			return ContentType.Compose(contentType, encoding, null);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x000071CC File Offset: 0x000061CC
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
				if (action.StartsWith("\"", StringComparison.Ordinal))
				{
					stringBuilder.Append("; action=");
				}
				else
				{
					stringBuilder.Append("; action=\"");
				}
				stringBuilder.Append(action);
				if (!action.EndsWith("\"", StringComparison.Ordinal))
				{
					stringBuilder.Append("\"");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000354 RID: 852
		internal const string TextBase = "text";

		// Token: 0x04000355 RID: 853
		internal const string TextXml = "text/xml";

		// Token: 0x04000356 RID: 854
		internal const string TextPlain = "text/plain";

		// Token: 0x04000357 RID: 855
		internal const string TextHtml = "text/html";

		// Token: 0x04000358 RID: 856
		internal const string ApplicationBase = "application";

		// Token: 0x04000359 RID: 857
		internal const string ApplicationXml = "application/xml";

		// Token: 0x0400035A RID: 858
		internal const string ApplicationSoap = "application/soap+xml";

		// Token: 0x0400035B RID: 859
		internal const string ContentEncoding = "Content-Encoding";
	}
}
