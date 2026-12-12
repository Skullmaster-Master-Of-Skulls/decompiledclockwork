using System;
using System.Web.Services.Protocols;
using System.Xml;

namespace Microsoft.Web.Services3
{
	// Token: 0x0200000E RID: 14
	public class WseSoapHeaderException : SoapHeaderException
	{
		// Token: 0x06000073 RID: 115 RVA: 0x00003CF6 File Offset: 0x00002CF6
		public WseSoapHeaderException(string message, XmlQualifiedName code)
			: base(message, code, WseSoapHeaderException.GetActor())
		{
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003D05 File Offset: 0x00002D05
		public WseSoapHeaderException(string message, XmlQualifiedName code, Exception innerException)
			: base(message, code, WseSoapHeaderException.GetActor(), innerException)
		{
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00003D18 File Offset: 0x00002D18
		private static string GetActor()
		{
			Uri uri = null;
			if (SoapContext.Current != null)
			{
				uri = SoapContext.Current.Actor;
			}
			else if (RequestSoapContext.Current != null)
			{
				uri = RequestSoapContext.Current.Actor;
			}
			else if (ResponseSoapContext.Current != null)
			{
				uri = ResponseSoapContext.Current.Actor;
			}
			if (uri != null)
			{
				return uri.ToString();
			}
			return string.Empty;
		}
	}
}
