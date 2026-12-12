using System;
using System.Web.Services.Protocols;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x020001AC RID: 428
	[Serializable]
	public class TrustFormatException : WseSoapHeaderException
	{
		// Token: 0x06000DB8 RID: 3512 RVA: 0x0003E615 File Offset: 0x0003D615
		public TrustFormatException(string message)
			: base(message, SoapException.ClientFaultCode)
		{
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x0003E623 File Offset: 0x0003D623
		public TrustFormatException(string message, Exception ex)
			: base(message, SoapException.ClientFaultCode, ex)
		{
		}
	}
}
