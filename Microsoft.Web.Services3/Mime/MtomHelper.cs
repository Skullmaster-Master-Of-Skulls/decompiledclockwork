using System;
using System.Globalization;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000ED RID: 237
	internal class MtomHelper
	{
		// Token: 0x06000779 RID: 1913 RVA: 0x00020A2C File Offset: 0x0001FA2C
		public static string GetContentIdForPart(int partNo)
		{
			return string.Format(CultureInfo.InvariantCulture, "<{0}.{1}@example.org>", new object[]
			{
				partNo.ToString(CultureInfo.InvariantCulture),
				DateTime.Now.Ticks.ToString(CultureInfo.InvariantCulture)
			});
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x00020A7C File Offset: 0x0001FA7C
		public static string GetContentId(string cid)
		{
			string text = cid;
			if (cid.StartsWith("<", StringComparison.Ordinal))
			{
				if (!cid.EndsWith(">", StringComparison.Ordinal))
				{
					throw new XopDocumentException(SR.GetString("WSE1609", new object[] { cid }));
				}
				text = string.Format(CultureInfo.InvariantCulture, "cid:{0}", new object[] { cid.Substring(1, cid.Length - 2) });
			}
			return text;
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x00020AF0 File Offset: 0x0001FAF0
		public static string GetContentIdFromInclude(string cid)
		{
			string text = cid;
			if (cid != null && cid.StartsWith("cid:", StringComparison.Ordinal))
			{
				text = string.Format(CultureInfo.InvariantCulture, "<{0}>", new object[] { cid.Substring(4, cid.Length - 4) });
			}
			return text;
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x00020B3C File Offset: 0x0001FB3C
		public static string CreateBoundary()
		{
			return "--MIMEBoundary" + DateTime.Now.Ticks.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x00020B70 File Offset: 0x0001FB70
		public static string CreateMtomContentType(string boundary, string startId, string startInfo)
		{
			if (startInfo.Contains("\""))
			{
				startInfo = startInfo.Replace("\"", "\\\"");
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}; {1}=\"{2}\"; {3}={4}; {5}=\"{6}\"; {7}=\"{8}\"", new object[] { "multipart/related", "type", "application/xop+xml", "boundary", boundary, "start", startId, "start-info", startInfo });
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x00020BF4 File Offset: 0x0001FBF4
		public static bool IsXopContentType(string contentType)
		{
			ContentTypeParser contentTypeParser = new ContentTypeParser(contentType);
			return MtomHelper.IsXopContentType(contentTypeParser);
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x00020C10 File Offset: 0x0001FC10
		public static bool IsXopContentType(ContentTypeParser ctp)
		{
			return ctp.Base == "multipart/related" && ctp.Parameters.ContainsKey("type") && ctp.Parameters["type"] == "application/xop+xml";
		}

		// Token: 0x040005E6 RID: 1510
		public const string DefaultBoundaryPrefix = "--MIMEBoundary";

		// Token: 0x040005E7 RID: 1511
		public static string BaseMtomContentType = "multipart/related; type=application/xop+xml";
	}
}
