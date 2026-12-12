using System;
using System.Web.Services.Protocols;
using System.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000195 RID: 405
	[Serializable]
	public class SecureConversationFault : WseSoapHeaderException
	{
		// Token: 0x06000CB8 RID: 3256 RVA: 0x000388B3 File Offset: 0x000378B3
		public SecureConversationFault(string message)
			: base(message, SoapException.ClientFaultCode)
		{
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x000388C1 File Offset: 0x000378C1
		public SecureConversationFault(string message, XmlQualifiedName code)
			: base(message, code)
		{
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x000388CB File Offset: 0x000378CB
		public SecureConversationFault(string message, XmlQualifiedName code, Exception ex)
			: base(message, code, ex)
		{
		}

		// Token: 0x040007C4 RID: 1988
		public const string BadContextTokenMessage = "The requested context elements are insufficient or unsupported";

		// Token: 0x040007C5 RID: 1989
		public const string UnknownDerivationSourceMessage = "The specified source for the derivation is unknown";

		// Token: 0x040007C6 RID: 1990
		public static readonly XmlQualifiedName BadContextTokenCode = new XmlQualifiedName("BadContextToken", "http://schemas.xmlsoap.org/ws/2005/02/sc");

		// Token: 0x040007C7 RID: 1991
		public static readonly XmlQualifiedName UnknownDerivationSourceCode = new XmlQualifiedName("UnknownDerivationSource", "http://schemas.xmlsoap.org/ws/2005/02/sc");
	}
}
