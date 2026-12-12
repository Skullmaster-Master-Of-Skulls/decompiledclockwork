using System;

namespace Telerik.Web.UI.Gantt
{
	/// <summary>
	/// This class represents collection of <see cref="T:Telerik.Web.UI.Gantt.IResource" />
	/// </summary>
	// Token: 0x020002F2 RID: 754
	public class ResourceCollection : BaseCollection<IResource>
	{
		// Token: 0x060019EE RID: 6638 RVA: 0x00054E13 File Offset: 0x00053013
		public ResourceCollection()
		{
		}

		// Token: 0x060019EF RID: 6639 RVA: 0x00054E1B File Offset: 0x0005301B
		public ResourceCollection(IGantt owner)
			: base(owner)
		{
		}
	}
}
