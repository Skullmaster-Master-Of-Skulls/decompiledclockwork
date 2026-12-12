using System;

namespace Telerik.Web.UI.Gantt
{
	/// <summary>
	/// This class represents collection of <see cref="T:Telerik.Web.UI.Gantt.IDependency" />
	/// </summary>
	// Token: 0x0200049D RID: 1181
	public class DependencyCollection : BaseCollection<IDependency>
	{
		// Token: 0x060029ED RID: 10733 RVA: 0x000872E4 File Offset: 0x000854E4
		public DependencyCollection()
		{
		}

		// Token: 0x060029EE RID: 10734 RVA: 0x000872EC File Offset: 0x000854EC
		public DependencyCollection(IGantt owner)
			: base(owner)
		{
		}
	}
}
