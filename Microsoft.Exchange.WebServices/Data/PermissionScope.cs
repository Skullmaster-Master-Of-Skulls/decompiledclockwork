using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the scope of a user's permission on a folders.
	/// </summary>
	// Token: 0x02000227 RID: 551
	public enum PermissionScope
	{
		/// <summary>
		/// The user does not have the associated permission.
		/// </summary>
		// Token: 0x04000F02 RID: 3842
		None,
		/// <summary>
		/// The user has the associated permission on items that it owns.
		/// </summary>
		// Token: 0x04000F03 RID: 3843
		Owned,
		/// <summary>
		/// The user has the associated permission on all items.
		/// </summary>
		// Token: 0x04000F04 RID: 3844
		All
	}
}
