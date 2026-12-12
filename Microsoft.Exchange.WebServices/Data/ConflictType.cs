using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines the conflict types that can be returned in meeting time suggestions.
	/// </summary>
	// Token: 0x020001F0 RID: 496
	public enum ConflictType
	{
		/// <summary>
		/// There is a conflict with an indicidual attendee.
		/// </summary>
		// Token: 0x04000D69 RID: 3433
		IndividualAttendeeConflict,
		/// <summary>
		/// There is a conflict with at least one member of a group.
		/// </summary>
		// Token: 0x04000D6A RID: 3434
		GroupConflict,
		/// <summary>
		/// There is a conflict with at least one member of a group, but the group was too big for detailed information to be returned.
		/// </summary>
		// Token: 0x04000D6B RID: 3435
		GroupTooBigConflict,
		/// <summary>
		/// There is a conflict with an unresolvable attendee or an attendee that is not a user, group, or contact.
		/// </summary>
		// Token: 0x04000D6C RID: 3436
		UnknownAttendeeConflict
	}
}
