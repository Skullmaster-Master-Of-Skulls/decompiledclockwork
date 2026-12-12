using System;
using System.Web.Services.Protocols;

namespace Microsoft.Web.Services3.Messaging.Framing
{
	// Token: 0x0200008D RID: 141
	[Serializable]
	public class FramingFormatException : WseSoapHeaderException
	{
		// Token: 0x0600046B RID: 1131 RVA: 0x000121C7 File Offset: 0x000111C7
		public FramingFormatException(string message)
			: base(message, SoapException.ClientFaultCode)
		{
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x000121D5 File Offset: 0x000111D5
		public FramingFormatException(string message, Exception ex)
			: base(message, SoapException.ClientFaultCode, ex)
		{
		}
	}
}
