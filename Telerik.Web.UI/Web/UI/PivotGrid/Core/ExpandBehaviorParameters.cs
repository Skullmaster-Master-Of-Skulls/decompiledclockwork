using System;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// Specify parameters for <see cref="T:Telerik.Web.UI.PivotGrid.Core.GroupsExpandBehavior" />.
	/// </summary>
	// Token: 0x020006E8 RID: 1768
	public class ExpandBehaviorParameters
	{
		/// <summary>
		/// Gets the <see cref="T:Telerik.Web.UI.PivotGrid.Core.IGroup" /> specified as parameter.
		/// </summary>
		// Token: 0x1700148B RID: 5259
		// (get) Token: 0x06003EFC RID: 16124 RVA: 0x000C8838 File Offset: 0x000C6A38
		// (set) Token: 0x06003EFD RID: 16125 RVA: 0x000C8840 File Offset: 0x000C6A40
		public IGroup Item { get; internal set; }
	}
}
