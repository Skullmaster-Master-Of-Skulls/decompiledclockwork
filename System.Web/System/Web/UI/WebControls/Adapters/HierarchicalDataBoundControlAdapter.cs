using System;

namespace System.Web.UI.WebControls.Adapters
{
	/// <summary>Customizes the behavior of a <see cref="T:System.Web.UI.WebControls.HierarchicalDataBoundControl" /> object with which this control adapter is associated, for specific browser requests.</summary>
	// Token: 0x020005BF RID: 1471
	public class HierarchicalDataBoundControlAdapter : WebControlAdapter
	{
		/// <summary>Retrieves a strongly typed reference to the <see cref="T:System.Web.UI.WebControls.HierarchicalDataBoundControl" /> control associated with this <see cref="T:System.Web.UI.WebControls.Adapters.HierarchicalDataBoundControlAdapter" /> object.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.HierarchicalDataBoundControl" /> associated with the current instance of <see cref="T:System.Web.UI.WebControls.Adapters.HierarchicalDataBoundControlAdapter" />.</returns>
		// Token: 0x170015FE RID: 5630
		// (get) Token: 0x06004A98 RID: 19096 RVA: 0x000F7C95 File Offset: 0x000F5E95
		protected new HierarchicalDataBoundControl Control
		{
			get
			{
				return (HierarchicalDataBoundControl)base.Control;
			}
		}

		/// <summary>Binds the data in the data source of the associated hierarchical data-bound control to the adapter.</summary>
		// Token: 0x06004A99 RID: 19097 RVA: 0x000F7CA2 File Offset: 0x000F5EA2
		protected internal virtual void PerformDataBinding()
		{
			this.Control.PerformDataBinding();
		}
	}
}
