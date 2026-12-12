using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies the type of the <see cref="T:Telerik.Web.UI.ClientOperation`1" />.
	/// </summary>
	// Token: 0x020019DD RID: 6621
	public enum ClientOperationType
	{
		/// <summary>
		/// An item has been inserted in the control.
		/// </summary>
		// Token: 0x04004886 RID: 18566
		Insert,
		/// <summary>
		/// An item has been removed from the control.
		/// </summary>
		// Token: 0x04004887 RID: 18567
		Remove,
		/// <summary>
		/// A property of the item has been changed.
		/// </summary>
		// Token: 0x04004888 RID: 18568
		Update,
		/// <summary>
		/// All children of the control or the item have been removed.
		/// </summary>
		// Token: 0x04004889 RID: 18569
		Clear,
		/// <summary>
		/// An item has changed its position
		/// </summary>
		// Token: 0x0400488A RID: 18570
		Reorder
	}
}
