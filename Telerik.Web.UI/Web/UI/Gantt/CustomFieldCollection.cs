using System;

namespace Telerik.Web.UI.Gantt
{
	/// <summary>
	/// This class represents collection of <see cref="T:Telerik.Web.UI.GanttCustomField" />.
	/// </summary>
	// Token: 0x020002F0 RID: 752
	public class CustomFieldCollection : BaseCollection<GanttCustomField>
	{
		// Token: 0x060019E9 RID: 6633 RVA: 0x00054DBD File Offset: 0x00052FBD
		public CustomFieldCollection()
		{
		}

		// Token: 0x060019EA RID: 6634 RVA: 0x00054DC5 File Offset: 0x00052FC5
		public CustomFieldCollection(IGantt owner)
			: base(owner)
		{
		}
	}
}
