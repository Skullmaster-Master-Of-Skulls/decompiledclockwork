using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Enumerates the actions EDM can apply on deletes.
	/// </summary>
	// Token: 0x020001C0 RID: 448
	public enum EdmOnDeleteAction
	{
		/// <summary>
		/// Take no action on delete.
		/// </summary>
		// Token: 0x040004FE RID: 1278
		None,
		/// <summary>
		/// On delete also delete items on the other end of the association.
		/// </summary>
		// Token: 0x040004FF RID: 1279
		Cascade
	}
}
