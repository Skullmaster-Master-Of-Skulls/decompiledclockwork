using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines a user's read access permission on items in a non-calendar folder.
	/// </summary>
	// Token: 0x0200020B RID: 523
	public enum FolderPermissionReadAccess
	{
		/// <summary>
		/// The user has no read access on the items in the folder.
		/// </summary>
		// Token: 0x04000E32 RID: 3634
		None,
		/// <summary>
		/// The user can read the start and end date and time of appointments. (Can only be applied to Calendar folders).
		/// </summary>
		// Token: 0x04000E33 RID: 3635
		TimeOnly,
		/// <summary>
		/// The user can read the start and end date and time, subject and location of appointments. (Can only be applied to Calendar folders).
		/// </summary>
		// Token: 0x04000E34 RID: 3636
		TimeAndSubjectAndLocation,
		/// <summary>
		/// The user has access to the full details of items.
		/// </summary>
		// Token: 0x04000E35 RID: 3637
		FullDetails
	}
}
