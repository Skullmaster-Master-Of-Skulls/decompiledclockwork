using System;
using System.Xml;

namespace Microsoft.Web.Services3.Security.Utility
{
	// Token: 0x02000264 RID: 612
	[Serializable]
	internal class TimestampFault : WseSoapHeaderException
	{
		// Token: 0x060011C0 RID: 4544 RVA: 0x0004E2E4 File Offset: 0x0004D2E4
		public TimestampFault(string message, XmlQualifiedName code)
			: base(message, code)
		{
		}

		// Token: 0x060011C1 RID: 4545 RVA: 0x0004E2EE File Offset: 0x0004D2EE
		public TimestampFault(string message, XmlQualifiedName code, Exception ex)
			: base(message, code, ex)
		{
		}

		// Token: 0x04000AAE RID: 2734
		public const string MessageExpiredMessage = "Message Expired";

		// Token: 0x04000AAF RID: 2735
		public static readonly XmlQualifiedName MessageExpiredCode = new XmlQualifiedName("MessageExpired", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
	}
}
