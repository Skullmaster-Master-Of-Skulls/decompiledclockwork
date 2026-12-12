using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies the location of the InsertItemTemplate template when it is
	/// rendered as part of the <see cref="T:Telerik.Web.UI.RadDataForm" /> control. 
	/// </summary>
	// Token: 0x0200020D RID: 525
	public enum RadDataFormInsertItemPosition
	{
		/// <summary>
		/// The Insert item template will not be rendered at all.
		/// </summary>
		// Token: 0x0400056F RID: 1391
		None,
		/// <summary>
		/// The Insert item template will be rendered at the beginnigng of the control
		/// above the next regular item.
		/// </summary>
		// Token: 0x04000570 RID: 1392
		FirstItem,
		/// <summary>
		/// The Insert item template will be rendered at the end of the control
		/// and it will be be low the previous regular item.
		/// </summary>
		// Token: 0x04000571 RID: 1393
		LastItem,
		/// <summary>
		/// The Insert item template will be the only item rendered in the control.
		/// </summary>
		// Token: 0x04000572 RID: 1394
		Single
	}
}
