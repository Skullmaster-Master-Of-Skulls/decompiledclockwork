using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines permission levels for calendar folders.
	/// </summary>
	// Token: 0x0200020A RID: 522
	public enum FolderPermissionLevel
	{
		/// <summary>
		/// No permission is granted.
		/// </summary>
		// Token: 0x04000E25 RID: 3621
		None,
		/// <summary>
		/// The Owner level.
		/// </summary>
		// Token: 0x04000E26 RID: 3622
		Owner,
		/// <summary>
		/// The Publishing Editor level.
		/// </summary>
		// Token: 0x04000E27 RID: 3623
		PublishingEditor,
		/// <summary>
		/// The Editor level.
		/// </summary>
		// Token: 0x04000E28 RID: 3624
		Editor,
		/// <summary>
		/// The Pusnlishing Author level.
		/// </summary>
		// Token: 0x04000E29 RID: 3625
		PublishingAuthor,
		/// <summary>
		/// The Author level.
		/// </summary>
		// Token: 0x04000E2A RID: 3626
		Author,
		/// <summary>
		/// The Non-editing Author level.
		/// </summary>
		// Token: 0x04000E2B RID: 3627
		NoneditingAuthor,
		/// <summary>
		/// The Reviewer level.
		/// </summary>
		// Token: 0x04000E2C RID: 3628
		Reviewer,
		/// <summary>
		/// The Contributor level.
		/// </summary>
		// Token: 0x04000E2D RID: 3629
		Contributor,
		/// <summary>
		/// The Free/busy Time Only level. (Can only be applied to Calendar folders).
		/// </summary>
		// Token: 0x04000E2E RID: 3630
		FreeBusyTimeOnly,
		/// <summary>
		/// The Free/busy Time, Subject and Location level. (Can only be applied to Calendar folders).
		/// </summary>
		// Token: 0x04000E2F RID: 3631
		FreeBusyTimeAndSubjectAndLocation,
		/// <summary>
		/// The Custom level.
		/// </summary>
		// Token: 0x04000E30 RID: 3632
		Custom
	}
}
