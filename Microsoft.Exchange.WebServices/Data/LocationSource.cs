using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Source of resolution.
	/// </summary>
	// Token: 0x02000217 RID: 535
	public enum LocationSource
	{
		/// <summary>Unresolved</summary>
		// Token: 0x04000E8F RID: 3727
		None,
		/// <summary>Resolved by external location services (such as Bing, Google, etc)</summary>
		// Token: 0x04000E90 RID: 3728
		LocationServices,
		/// <summary>Resolved by external phonebook services (such as Bing, Google, etc)</summary>
		// Token: 0x04000E91 RID: 3729
		PhonebookServices,
		/// <summary>Revolved by a GPS enabled device (such as cellphone)</summary>
		// Token: 0x04000E92 RID: 3730
		Device,
		/// <summary>Sourced from a contact card</summary>
		// Token: 0x04000E93 RID: 3731
		Contact,
		/// <summary>Sourced from a resource (such as a conference room)</summary>
		// Token: 0x04000E94 RID: 3732
		Resource
	}
}
