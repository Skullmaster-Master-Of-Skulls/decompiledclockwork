using System;
using System.ComponentModel;

namespace Telerik.Web.UI
{
	/// <summary>
	/// For internal use only.
	/// </summary>
	/// <exclude />
	/// <excludetoc />
	// Token: 0x020007D9 RID: 2009
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal class RadRotatorClientState
	{
		/// <summary>
		/// Gets or sets the current item index, which should be persisted across postbacks.
		/// </summary>
		// Token: 0x1700169F RID: 5791
		// (get) Token: 0x06004616 RID: 17942 RVA: 0x000DC3A0 File Offset: 0x000DA5A0
		// (set) Token: 0x06004617 RID: 17943 RVA: 0x000DC3A8 File Offset: 0x000DA5A8
		public int CurrentItemIndex { get; set; }
	}
}
