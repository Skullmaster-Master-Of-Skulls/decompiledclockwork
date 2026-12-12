using System;
using System.Collections;

namespace System.Web.UI.WebControls.Adapters
{
	/// <summary>Customizes the behavior of a <see cref="T:System.Web.UI.WebControls.DataBoundControl" /> object with which the adapter is associated for specific browser requests.</summary>
	// Token: 0x020005BD RID: 1469
	public class DataBoundControlAdapter : WebControlAdapter
	{
		/// <summary>Retrieves a strongly-typed reference to the <see cref="T:System.Web.UI.WebControls.DataBoundControl" /> object associated with this control adapter.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.DataBoundControl" /> to which this <see cref="T:System.Web.UI.WebControls.Adapters.DataBoundControlAdapter" /> is attached.</returns>
		// Token: 0x170015FD RID: 5629
		// (get) Token: 0x06004A93 RID: 19091 RVA: 0x000F7C56 File Offset: 0x000F5E56
		protected new DataBoundControl Control
		{
			get
			{
				return (DataBoundControl)base.Control;
			}
		}

		/// <summary>Binds the data in the data source of the associated <see cref="T:System.Web.UI.WebControls.DataBoundControl" /> object to the control adapter.</summary>
		/// <param name="data">An <see cref="T:System.Collections.IEnumerable" /> of <see cref="T:System.Object" /> to be bound to the derived <see cref="T:System.Web.UI.WebControls.DataBoundControl" />.</param>
		// Token: 0x06004A94 RID: 19092 RVA: 0x000F7C63 File Offset: 0x000F5E63
		protected internal virtual void PerformDataBinding(IEnumerable data)
		{
			this.Control.PerformDataBinding(data);
		}
	}
}
