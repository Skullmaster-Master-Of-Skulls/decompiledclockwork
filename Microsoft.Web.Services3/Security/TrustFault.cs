using System;
using System.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x020001AB RID: 427
	[Serializable]
	public class TrustFault : WseSoapHeaderException
	{
		// Token: 0x06000DB5 RID: 3509 RVA: 0x0003E5A2 File Offset: 0x0003D5A2
		public TrustFault(string message, XmlQualifiedName code)
			: base(message, code)
		{
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x0003E5AC File Offset: 0x0003D5AC
		public TrustFault(string message, XmlQualifiedName code, Exception ex)
			: base(message, code, ex)
		{
		}

		// Token: 0x0400081D RID: 2077
		public const string BadRequestMessage = "The specified RequestSecurityToken is not understood";

		// Token: 0x0400081E RID: 2078
		public const string InvalidRequestMessage = "The request is invalid or malformed";

		// Token: 0x0400081F RID: 2079
		public const string FailedAuthenticationMessage = "Authentication failed";

		// Token: 0x04000820 RID: 2080
		public const string RequestFailedMessage = "The specified request failed";

		// Token: 0x04000821 RID: 2081
		public static readonly XmlQualifiedName BadRequestCode = new XmlQualifiedName("BadRequest", "http://schemas.xmlsoap.org/ws/2005/02/trust");

		// Token: 0x04000822 RID: 2082
		public static readonly XmlQualifiedName InvalidRequestCode = new XmlQualifiedName("InvalidRequest", "http://schemas.xmlsoap.org/ws/2005/02/trust");

		// Token: 0x04000823 RID: 2083
		public static readonly XmlQualifiedName FailedAuthenticationCode = new XmlQualifiedName("FailedAuthentication", "http://schemas.xmlsoap.org/ws/2005/02/trust");

		// Token: 0x04000824 RID: 2084
		public static readonly XmlQualifiedName RequestFailedCode = new XmlQualifiedName("RequestFailed", "http://schemas.xmlsoap.org/ws/2005/02/trust");
	}
}
