using System;

namespace Telerik.Web.UI.Gantt
{
	/// <summary>
	/// This class represents collection of <see cref="T:Telerik.Web.UI.GanttBoundColumn" />.
	/// </summary>
	// Token: 0x020002EF RID: 751
	public class ColumnCollection : BaseCollection<GanttBoundColumn>
	{
		// Token: 0x060019E7 RID: 6631 RVA: 0x00054DAC File Offset: 0x00052FAC
		public ColumnCollection()
		{
		}

		// Token: 0x060019E8 RID: 6632 RVA: 0x00054DB4 File Offset: 0x00052FB4
		public ColumnCollection(IGantt owner)
			: base(owner)
		{
		}
	}
}
