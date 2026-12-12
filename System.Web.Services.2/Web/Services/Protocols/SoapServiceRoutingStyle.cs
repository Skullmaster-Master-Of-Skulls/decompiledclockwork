using System;

namespace System.Web.Services.Protocols
{
	/// <summary>Specifies how a SOAP message is routed to the Web server hosting the XML Web service.</summary>
	// Token: 0x0200011D RID: 285
	public enum SoapServiceRoutingStyle
	{
		/// <summary>The SOAP message is routed based on the <see langword="SOAPAction" /> HTTP header.</summary>
		// Token: 0x040005E8 RID: 1512
		SoapAction,
		/// <summary>The SOAP Message is routed based on the first child element following the <see langword="&lt;Body&gt;" /> XML element of the SOAP message.</summary>
		// Token: 0x040005E9 RID: 1513
		RequestElement
	}
}
