using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The event arguments passed when <see cref="T:Telerik.Web.UI.RadPivotGrid" /> reorders field.
	/// </summary>
	// Token: 0x02000C37 RID: 3127
	public class PivotGridFieldReorderEventArgs : PivotGridCommandEventArgs
	{
		// Token: 0x0600766F RID: 30319 RVA: 0x001B7E61 File Offset: 0x001B6061
		public PivotGridFieldReorderEventArgs(PivotGridItem item, object commandSource, object argument)
			: base(item, commandSource, "FieldReorder", argument)
		{
		}

		// Token: 0x17002680 RID: 9856
		// (get) Token: 0x06007670 RID: 30320 RVA: 0x001B7E71 File Offset: 0x001B6071
		protected virtual RadPivotGrid OwnerPivotGrid
		{
			get
			{
				return this.Item.OwnerPivotGrid;
			}
		}

		/// <summary>
		/// Fires the command stored in <see cref="P:System.Web.UI.WebControls.CommandEventArgs.CommandName" />
		/// property.
		/// </summary>
		/// <param name="source">The source control which triggers the event.</param>
		// Token: 0x06007671 RID: 30321 RVA: 0x001B7E80 File Offset: 0x001B6080
		public override void ExecuteCommand(object source)
		{
			this.OwnerPivotGrid.FireFieldReorder(this);
			if (this.Canceled)
			{
				return;
			}
			string[] array = base.CommandArgument.ToString().Split(new char[] { ';' });
			string text = array[0];
			string text2 = array[1];
			int num;
			if (!int.TryParse(text2, out num))
			{
				return;
			}
			string text3 = array[2];
			int num2;
			if (!int.TryParse(text3, out num2))
			{
				return;
			}
			PivotGridFieldZoneType pivotGridFieldZoneType = (PivotGridFieldZoneType)num;
			if (this.OwnerPivotGrid.TryReorderField(text, pivotGridFieldZoneType, num2))
			{
				PivotGridRebindReason pivotGridRebindReason = PivotGridRebindReason.PostBackEvent;
				this.OwnerPivotGrid.ResetPivotModel();
				this.OwnerPivotGrid.ObtainDataSource(pivotGridRebindReason, false);
				this.OwnerPivotGrid.DataBind();
			}
		}
	}
}
