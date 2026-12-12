using System;
using System.Web.Services.Protocols;

namespace Microsoft.Web.Services3.Security.Utility
{
	// Token: 0x02000265 RID: 613
	[Serializable]
	public class TimestampFormatException : WseSoapHeaderException
	{
		// Token: 0x060011C3 RID: 4547 RVA: 0x0004E30F File Offset: 0x0004D30F
		public TimestampFormatException(string message)
			: base(message, SoapException.ClientFaultCode)
		{
		}

		// Token: 0x060011C4 RID: 4548 RVA: 0x0004E31D File Offset: 0x0004D31D
		public TimestampFormatException(string message, Exception ex)
			: base(message, SoapException.ClientFaultCode, ex)
		{
		}

		// Token: 0x04000AB0 RID: 2736
		public static readonly string BadCreatedElement = SR.GetString("WSE061");

		// Token: 0x04000AB1 RID: 2737
		public static readonly string BadExpiresElement = SR.GetString("WSE062");
	}
}
