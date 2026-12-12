using System;
using System.Text;

namespace Microsoft.Web.Services3.Utilities
{
	// Token: 0x02000287 RID: 647
	internal sealed class SoapEncodingHelper
	{
		// Token: 0x060012C6 RID: 4806 RVA: 0x0005300C File Offset: 0x0005200C
		public static Encoding GetEncoding(string contentType)
		{
			string charset = ContentType.GetCharset(contentType);
			Encoding encoding = null;
			try
			{
				if (charset != null && charset.Length > 0)
				{
					encoding = Encoding.GetEncoding(charset);
				}
			}
			catch
			{
			}
			return encoding;
		}
	}
}
