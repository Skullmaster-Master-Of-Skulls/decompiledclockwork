using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Enumeration for the different kinds of reader and writer behaviors
	/// supported in the OData library.
	/// </summary>
	// Token: 0x020001F0 RID: 496
	internal enum ODataBehaviorKind
	{
		/// <summary>The default behavior of the OData library.</summary>
		// Token: 0x04000552 RID: 1362
		Default,
		/// <summary>The behavior of the WCF Data Services server.</summary>
		// Token: 0x04000553 RID: 1363
		WcfDataServicesServer,
		/// <summary>The behavior of the WCF Data Services client.</summary>
		// Token: 0x04000554 RID: 1364
		WcfDataServicesClient
	}
}
