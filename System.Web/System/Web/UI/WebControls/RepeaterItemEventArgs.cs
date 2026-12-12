using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.Repeater.ItemCreated" /> and <see cref="E:System.Web.UI.WebControls.Repeater.ItemDataBound" /> events of a <see cref="T:System.Web.UI.WebControls.Repeater" />.</summary>
	// Token: 0x020004B6 RID: 1206
	public class RepeaterItemEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.RepeaterItemEventArgs" /> class.</summary>
		/// <param name="item">The <see cref="T:System.Web.UI.WebControls.RepeaterItem" /> associated with the event. The <see cref="P:System.Web.UI.WebControls.RepeaterItemEventArgs.Item" /> property is set to this value. </param>
		// Token: 0x06003C53 RID: 15443 RVA: 0x000C360D File Offset: 0x000C180D
		public RepeaterItemEventArgs(RepeaterItem item)
		{
			this.item = item;
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.RepeaterItem" /> associated with the event.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.RepeaterItem" /> associated with the event.</returns>
		// Token: 0x170011A1 RID: 4513
		// (get) Token: 0x06003C54 RID: 15444 RVA: 0x000C361C File Offset: 0x000C181C
		public RepeaterItem Item
		{
			get
			{
				return this.item;
			}
		}

		// Token: 0x04002374 RID: 9076
		private RepeaterItem item;
	}
}
