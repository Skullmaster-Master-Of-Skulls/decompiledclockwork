using System;

namespace System.Web.Services.Description
{
	/// <summary>Specifies the type of transmission an endpoint of the XML Web service can support.</summary>
	// Token: 0x02000068 RID: 104
	public enum OperationFlow
	{
		/// <summary>Indicates that the endpoint of the XML Web service receives no transmissions.</summary>
		// Token: 0x040002EA RID: 746
		None,
		/// <summary>Indicates that the endpoint of the XML Web service receives a message.</summary>
		// Token: 0x040002EB RID: 747
		OneWay,
		/// <summary>Indicates that the endpoint of the XML Web service sends a message.</summary>
		// Token: 0x040002EC RID: 748
		Notification,
		/// <summary>Indicates that the endpoint of the XML Web service receives a message, then sends a correlated message.</summary>
		// Token: 0x040002ED RID: 749
		RequestResponse,
		/// <summary>Indicates that the endpoint of the XML Web service sends a message, then receives a correlated message.</summary>
		// Token: 0x040002EE RID: 750
		SolicitResponse
	}
}
