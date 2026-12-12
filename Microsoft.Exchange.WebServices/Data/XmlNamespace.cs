using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the namespaces as used by the EwsXmlReader, EwsServiceXmlReader, and EwsServiceXmlWriter classes.
	/// </summary>
	// Token: 0x02000252 RID: 594
	internal enum XmlNamespace
	{
		/// <summary>
		/// The namespace is not specified.
		/// </summary>
		// Token: 0x040012A4 RID: 4772
		NotSpecified,
		/// <summary>
		/// The EWS Messages namespace.
		/// </summary>
		// Token: 0x040012A5 RID: 4773
		Messages,
		/// <summary>
		/// The EWS Types namespace.
		/// </summary>
		// Token: 0x040012A6 RID: 4774
		Types,
		/// <summary>
		/// The EWS Errors namespace.
		/// </summary>
		// Token: 0x040012A7 RID: 4775
		Errors,
		/// <summary>
		/// The SOAP 1.1 namespace.
		/// </summary>
		// Token: 0x040012A8 RID: 4776
		Soap,
		/// <summary>
		/// The SOAP 1.2 namespace.
		/// </summary>
		// Token: 0x040012A9 RID: 4777
		Soap12,
		/// <summary>
		/// XmlSchema-Instance namespace.
		/// </summary>
		// Token: 0x040012AA RID: 4778
		XmlSchemaInstance,
		/// <summary>
		/// The Passport SOAP services SOAP fault namespace.
		/// </summary>
		// Token: 0x040012AB RID: 4779
		PassportSoapFault,
		/// <summary>
		/// The WS-Trust February 2005 namespace.
		/// </summary>
		// Token: 0x040012AC RID: 4780
		WSTrustFebruary2005,
		/// <summary>
		/// The WS Addressing 1.0 namespace.
		/// </summary>
		// Token: 0x040012AD RID: 4781
		WSAddressing,
		/// <summary>
		/// The Autodiscover SOAP service namespace.
		/// </summary>
		// Token: 0x040012AE RID: 4782
		Autodiscover
	}
}
