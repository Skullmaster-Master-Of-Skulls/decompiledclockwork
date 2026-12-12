using System;
using System.Xml;

namespace Microsoft.Web.Services3.Addressing
{
	// Token: 0x0200000F RID: 15
	[Serializable]
	public class AddressingFault : WseSoapHeaderException
	{
		// Token: 0x06000076 RID: 118 RVA: 0x00003D76 File Offset: 0x00002D76
		public AddressingFault(string message, XmlQualifiedName code)
			: base(message, code)
		{
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003D80 File Offset: 0x00002D80
		public AddressingFault(string message, XmlQualifiedName code, Exception ex)
			: base(message, code, ex)
		{
		}

		// Token: 0x0400030B RID: 779
		public static readonly XmlQualifiedName ActionNotSupportedCode = new XmlQualifiedName("ActionNotSupported", "http://schemas.xmlsoap.org/ws/2004/08/addressing");

		// Token: 0x0400030C RID: 780
		public static readonly string ActionNotSupportedMessage = "Action Not Supported";

		// Token: 0x0400030D RID: 781
		public static readonly XmlQualifiedName DestinationUnreachableCode = new XmlQualifiedName("DestinationUnreachable", "http://schemas.xmlsoap.org/ws/2004/08/addressing");

		// Token: 0x0400030E RID: 782
		public static readonly string DestinationUnreachableMessage = "Destination Unreachable";

		// Token: 0x0400030F RID: 783
		public static readonly XmlQualifiedName EndpointUnavailableCode = new XmlQualifiedName("EndpointUnavailable", "http://schemas.xmlsoap.org/ws/2004/08/addressing");

		// Token: 0x04000310 RID: 784
		public static readonly string EndpointUnavailableMessage = "Endpoint Unavailable";

		// Token: 0x04000311 RID: 785
		public static readonly XmlQualifiedName HeaderRequiredCode = new XmlQualifiedName("MessageInformationHeaderRequired", "http://schemas.xmlsoap.org/ws/2004/08/addressing");

		// Token: 0x04000312 RID: 786
		public static readonly string HeaderRequiredMessage = "Message Information Header Required";

		// Token: 0x04000313 RID: 787
		public static readonly XmlQualifiedName InvalidHeaderCode = new XmlQualifiedName("InvalidMessageInformationHeader", "http://schemas.xmlsoap.org/ws/2004/08/addressing");

		// Token: 0x04000314 RID: 788
		public static readonly string InvalidHeaderMessage = "Invalid Message Information Header";
	}
}
