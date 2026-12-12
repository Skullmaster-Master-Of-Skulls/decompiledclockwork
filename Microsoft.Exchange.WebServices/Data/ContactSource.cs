using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the source of a contact or group.
	/// </summary>
	// Token: 0x020001F3 RID: 499
	public enum ContactSource
	{
		/// <summary>
		/// The contact or group is stored in the Global Address List
		/// </summary>
		// Token: 0x04000D78 RID: 3448
		ActiveDirectory,
		/// <summary>
		/// The contact or group is stored in Exchange.
		/// </summary>
		// Token: 0x04000D79 RID: 3449
		Store
	}
}
