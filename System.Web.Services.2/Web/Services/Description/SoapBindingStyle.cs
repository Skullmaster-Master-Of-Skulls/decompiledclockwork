using System;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Specifies the type of action that occurs in the XML Web service at the level of the class hierarchy to which this enumeration is applied.</summary>
	// Token: 0x02000089 RID: 137
	public enum SoapBindingStyle
	{
		/// <summary>The default type of action for the current hierarchical level of the Web Services Description Language (WSDL) file.</summary>
		// Token: 0x04000401 RID: 1025
		[XmlIgnore]
		Default,
		/// <summary>The message being transmitted is document-oriented.</summary>
		// Token: 0x04000402 RID: 1026
		[XmlEnum("document")]
		Document,
		/// <summary>The message being transmitted contains the parameters to call a procedure or the return values from that procedure. RPC is an acronym for "remote procedure call." </summary>
		// Token: 0x04000403 RID: 1027
		[XmlEnum("rpc")]
		Rpc
	}
}
