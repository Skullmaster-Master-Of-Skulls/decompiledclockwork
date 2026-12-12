using System;

namespace Telerik.Web.UI
{
	// Token: 0x0200045E RID: 1118
	public class DropDownNodeBinding
	{
		/// <summary>
		/// Gets or Sets the ExapndMode of a particular level of the embedded tree hierarchy.
		/// </summary>
		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x06002867 RID: 10343 RVA: 0x00083136 File Offset: 0x00081336
		// (set) Token: 0x06002868 RID: 10344 RVA: 0x0008313E File Offset: 0x0008133E
		public DropDownTreeNodeExpandMode ExpandMode { get; set; }

		/// <summary>
		/// Gets or Sets the nodes level for which the ExpandMode will be applied.
		/// </summary>
		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x06002869 RID: 10345 RVA: 0x00083147 File Offset: 0x00081347
		// (set) Token: 0x0600286A RID: 10346 RVA: 0x0008314F File Offset: 0x0008134F
		public int Depth { get; set; }
	}
}
