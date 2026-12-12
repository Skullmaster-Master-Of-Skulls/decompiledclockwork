using System;
using System.Web.Services.Protocols;

namespace Microsoft.Web.Services3
{
	// Token: 0x0200004A RID: 74
	[Serializable]
	public class SoapFormatException : WseSoapHeaderException
	{
		// Token: 0x060002BA RID: 698 RVA: 0x0000AF08 File Offset: 0x00009F08
		public SoapFormatException()
			: base(SR.GetString("WSE003"), SoapException.ClientFaultCode)
		{
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000AF1F File Offset: 0x00009F1F
		public SoapFormatException(string message)
			: base(message, SoapException.ClientFaultCode)
		{
		}
	}
}
