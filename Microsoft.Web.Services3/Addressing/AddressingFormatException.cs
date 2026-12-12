using System;
using System.Web.Services.Protocols;

namespace Microsoft.Web.Services3.Addressing
{
	// Token: 0x02000010 RID: 16
	[Serializable]
	public class AddressingFormatException : SoapHeaderException
	{
		// Token: 0x06000079 RID: 121 RVA: 0x00003E2F File Offset: 0x00002E2F
		public AddressingFormatException(string message)
			: base(message, SoapException.ClientFaultCode)
		{
		}

		// Token: 0x04000315 RID: 789
		public static readonly string MissingActionElement = SR.GetString("WSE202");

		// Token: 0x04000316 RID: 790
		public static readonly string MissingToElement = SR.GetString("WSE201");

		// Token: 0x04000317 RID: 791
		public static readonly string MissingMessageIDElement = SR.GetString("WSE203");

		// Token: 0x04000318 RID: 792
		public static readonly string InvalidReferenceProperties = SR.GetString("WSE206");

		// Token: 0x04000319 RID: 793
		public static readonly string InvalidReferenceParameters = SR.GetString("WSE207");
	}
}
