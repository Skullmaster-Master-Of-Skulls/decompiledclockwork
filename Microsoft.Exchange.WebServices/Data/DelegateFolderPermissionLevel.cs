using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines a delegate user's permission level on a specific folder.
	/// </summary>
	// Token: 0x020001FD RID: 509
	public enum DelegateFolderPermissionLevel
	{
		/// <summary>
		/// The delegate has no permission.
		/// </summary>
		// Token: 0x04000DB6 RID: 3510
		None,
		/// <summary>
		/// The delegate has Editor permissions.
		/// </summary>
		// Token: 0x04000DB7 RID: 3511
		Editor,
		/// <summary>
		/// The delegate has Reviewer permissions.
		/// </summary>
		// Token: 0x04000DB8 RID: 3512
		Reviewer,
		/// <summary>
		/// The delegate has Author permissions.
		/// </summary>
		// Token: 0x04000DB9 RID: 3513
		Author,
		/// <summary>
		/// The delegate has custom permissions.
		/// </summary>
		// Token: 0x04000DBA RID: 3514
		Custom
	}
}
