using System;

namespace Telerik.Web.UI.Gantt
{
	/// <summary>
	/// This class represents collection of <see cref="T:Telerik.Web.UI.Gantt.IDependency" />
	/// </summary>
	// Token: 0x020002EE RID: 750
	public class AssignmentCollection : BaseCollection<IAssignment>
	{
		// Token: 0x060019E5 RID: 6629 RVA: 0x00054D9B File Offset: 0x00052F9B
		public AssignmentCollection()
		{
		}

		// Token: 0x060019E6 RID: 6630 RVA: 0x00054DA3 File Offset: 0x00052FA3
		public AssignmentCollection(IGantt owner)
			: base(owner)
		{
		}
	}
}
