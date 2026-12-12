using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Complex properties that implement that interface are owned by an instance
	/// of EwsObject. For this reason, they also cannot be shared.
	/// </summary>
	// Token: 0x02000037 RID: 55
	internal interface IOwnedProperty
	{
		/// <summary>
		/// Gets or sets the owner.
		/// </summary>
		/// <value>The owner.</value>
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000285 RID: 645
		// (set) Token: 0x06000286 RID: 646
		ServiceObject Owner { get; set; }
	}
}
