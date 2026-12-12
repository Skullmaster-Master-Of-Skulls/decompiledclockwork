using System;

namespace System.Web.Services.Protocols
{
	/// <summary>Specifies whether the recipient of the <see cref="T:System.Web.Services.Protocols.SoapHeader" /> is the XML Web service, the XML Web service client, or both.</summary>
	// Token: 0x0200010A RID: 266
	[Flags]
	public enum SoapHeaderDirection
	{
		/// <summary>Specifies the <see cref="T:System.Web.Services.Protocols.SoapHeader" /> is sent to the XML Web service.</summary>
		// Token: 0x04000594 RID: 1428
		In = 1,
		/// <summary>Specifies the <see cref="T:System.Web.Services.Protocols.SoapHeader" /> is sent to the XML Web service client.</summary>
		// Token: 0x04000595 RID: 1429
		Out = 2,
		/// <summary>Specifies the <see cref="T:System.Web.Services.Protocols.SoapHeader" /> is sent to both the XML Web service and the XML Web service client.</summary>
		// Token: 0x04000596 RID: 1430
		InOut = 3,
		/// <summary>Specifies the <see cref="T:System.Web.Services.Protocols.SoapHeader" /> is sent to the XML Web service client when an exception is thrown by the XML Web service method.</summary>
		// Token: 0x04000597 RID: 1431
		Fault = 4
	}
}
