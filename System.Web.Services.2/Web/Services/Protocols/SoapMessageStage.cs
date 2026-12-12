using System;

namespace System.Web.Services.Protocols
{
	/// <summary>Specifies the processing stage of a SOAP message.</summary>
	// Token: 0x0200010E RID: 270
	public enum SoapMessageStage
	{
		/// <summary>The stage just prior to a <see cref="T:System.Web.Services.Protocols.SoapMessage" /> being serialized.</summary>
		// Token: 0x040005A1 RID: 1441
		BeforeSerialize = 1,
		/// <summary>The stage just after a <see cref="T:System.Web.Services.Protocols.SoapMessage" /> is serialized, but before the SOAP message is sent over the wire.</summary>
		// Token: 0x040005A2 RID: 1442
		AfterSerialize,
		/// <summary>The stage just before a <see cref="T:System.Web.Services.Protocols.SoapMessage" /> is deserialized from the SOAP message sent across the network into an object.</summary>
		// Token: 0x040005A3 RID: 1443
		BeforeDeserialize = 4,
		/// <summary>The stage just after a <see cref="T:System.Web.Services.Protocols.SoapMessage" /> is deserialized from a SOAP message into an object.</summary>
		// Token: 0x040005A4 RID: 1444
		AfterDeserialize = 8
	}
}
