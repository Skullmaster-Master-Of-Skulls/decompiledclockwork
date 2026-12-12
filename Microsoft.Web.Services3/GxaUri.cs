using System;

namespace Microsoft.Web.Services3
{
	// Token: 0x0200002C RID: 44
	internal class GxaUri
	{
		// Token: 0x06000188 RID: 392 RVA: 0x00007339 File Offset: 0x00006339
		private GxaUri()
		{
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00007344 File Offset: 0x00006344
		internal static bool PrefixEquals(Uri fullUri, Uri prefix)
		{
			return prefix.Scheme == fullUri.Scheme && prefix.Host == fullUri.Host && prefix.Port == fullUri.Port && GxaUri.Append(fullUri, prefix).StartsWith(GxaUri.Append(prefix, fullUri), StringComparison.Ordinal);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000739B File Offset: 0x0000639B
		internal static bool IsAbsoluteUri(Uri uri)
		{
			return uri.Fragment.Length == 0 && uri.AbsoluteUri.Length != 0;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x000073BD File Offset: 0x000063BD
		internal static Uri RemoveQuery(Uri uri)
		{
			if (uri.Query.Length != 0)
			{
				return new Uri(uri.ToString().Replace(uri.Query, string.Empty));
			}
			return uri;
		}

		// Token: 0x0600018C RID: 396 RVA: 0x000073E9 File Offset: 0x000063E9
		private static bool HasNoQuery(Uri uri)
		{
			return uri.Query.Length == 0;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x000073FC File Offset: 0x000063FC
		private static string Append(Uri uri1, Uri uri2)
		{
			if (!GxaUri.HasNoQuery(uri1))
			{
				return uri1.AbsolutePath + uri1.Query;
			}
			if (!GxaUri.HasNoQuery(uri2))
			{
				return uri1.AbsolutePath;
			}
			if (!uri1.AbsolutePath.EndsWith("/", StringComparison.Ordinal))
			{
				return uri1.AbsolutePath + '/';
			}
			return uri1.AbsolutePath;
		}
	}
}
