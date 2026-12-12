using System;
using System.Xml;

namespace System.Web.Services.Protocols
{
	/// <summary>Defines the SOAP fault codes that appear in a SOAP message when an error occurs while communicating with XML Web services using the SOAP version 1.2 protocol.</summary>
	// Token: 0x02000104 RID: 260
	public sealed class Soap12FaultCodes
	{
		// Token: 0x060008EE RID: 2286 RVA: 0x000020FD File Offset: 0x000002FD
		private Soap12FaultCodes()
		{
		}

		/// <summary>Represents the SOAP version 1.2 <see langword="Receiver" /> fault code indicating an error occurred during the processing of a client call on the server due to a problem with the recipient.</summary>
		// Token: 0x04000575 RID: 1397
		public static readonly XmlQualifiedName ReceiverFaultCode = new XmlQualifiedName("Receiver", "http://www.w3.org/2003/05/soap-envelope");

		/// <summary>Represents the SOAP version 1.2 <see langword="Sender" /> fault code indicating a client call was not formatted correctly or did not contain the appropriate information.</summary>
		// Token: 0x04000576 RID: 1398
		public static readonly XmlQualifiedName SenderFaultCode = new XmlQualifiedName("Sender", "http://www.w3.org/2003/05/soap-envelope");

		/// <summary>Represents the SOAP version 1.2 <see langword="VersionMismatch" /> fault code indicating the XML Web service expected SOAP messages conforming to the SOAP 1.2 specification, yet received one conforming to SOAP 1.1.</summary>
		// Token: 0x04000577 RID: 1399
		public static readonly XmlQualifiedName VersionMismatchFaultCode = new XmlQualifiedName("VersionMismatch", "http://www.w3.org/2003/05/soap-envelope");

		/// <summary>Represents the SOAP version 1.2 <see langword="MustUnderstand" /> fault code indicating a SOAP header marked with the <see langword="MustUnderstand" /> attribute was not processed.</summary>
		// Token: 0x04000578 RID: 1400
		public static readonly XmlQualifiedName MustUnderstandFaultCode = new XmlQualifiedName("MustUnderstand", "http://www.w3.org/2003/05/soap-envelope");

		/// <summary>Represents the SOAP version 1.2 <see langword="DataEncodingUnknown" /> fault code indicating the SOAP message is encoded in an unrecognized format.</summary>
		// Token: 0x04000579 RID: 1401
		public static readonly XmlQualifiedName DataEncodingUnknownFaultCode = new XmlQualifiedName("DataEncodingUnknown", "http://www.w3.org/2003/05/soap-envelope");

		/// <summary>Represents the SOAP version 1.2 <see langword="rpc:ProcedureNotPresent" /> fault subcode indicating the XML Web service does not support the requested XML Web service method.</summary>
		// Token: 0x0400057A RID: 1402
		public static readonly XmlQualifiedName RpcProcedureNotPresentFaultCode = new XmlQualifiedName("ProcedureNotPresent", "http://www.w3.org/2003/05/soap-rpc");

		/// <summary>Represents the SOAP version 1.2 <see langword="rpc:BadArguments" /> fault subcode indicating that arguments sent to the XML Web service method were incorrect or could not be parsed.</summary>
		// Token: 0x0400057B RID: 1403
		public static readonly XmlQualifiedName RpcBadArgumentsFaultCode = new XmlQualifiedName("BadArguments", "http://www.w3.org/2003/05/soap-rpc");

		/// <summary>Represents the fault code for missing ID in SOAP encoding data.</summary>
		// Token: 0x0400057C RID: 1404
		public static readonly XmlQualifiedName EncodingMissingIdFaultCode = new XmlQualifiedName("MissingID", "http://www.w3.org/2003/05/soap-encoding");

		/// <summary>Represents the SOAP version 1.2 <see langword="enc:UntypedValue" /> fault subcode indicating that the SOAP message was RPC-encoded and the type name property of an encoded graph node was not specified.</summary>
		// Token: 0x0400057D RID: 1405
		public static readonly XmlQualifiedName EncodingUntypedValueFaultCode = new XmlQualifiedName("UntypedValue", "http://www.w3.org/2003/05/soap-encoding");

		// Token: 0x0400057E RID: 1406
		internal static readonly XmlQualifiedName UnsupportedMediaTypeFaultCode = new XmlQualifiedName("UnsupportedMediaType", "http://microsoft.com/soap/");

		// Token: 0x0400057F RID: 1407
		internal static readonly XmlQualifiedName MethodNotAllowed = new XmlQualifiedName("MethodNotAllowed", "http://microsoft.com/soap/");
	}
}
