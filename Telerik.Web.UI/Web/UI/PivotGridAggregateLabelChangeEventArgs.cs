using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The arguments passed when <see cref="T:Telerik.Web.UI.RadPivotGrid" />
	/// fires AggregateChange event.
	/// </summary>
	// Token: 0x02000C31 RID: 3121
	public class PivotGridAggregateLabelChangeEventArgs : PivotGridCommandEventArgs
	{
		// Token: 0x0600765F RID: 30303 RVA: 0x001B7894 File Offset: 0x001B5A94
		public PivotGridAggregateLabelChangeEventArgs(PivotGridItem item, object commandSource, object argument)
			: base(item, commandSource, "AggregateChange", argument)
		{
		}

		/// <summary>
		/// Gets the owner pivot grid.
		/// </summary>
		/// <value>The owner pivot grid.</value>
		// Token: 0x1700267B RID: 9851
		// (get) Token: 0x06007660 RID: 30304 RVA: 0x001B78A4 File Offset: 0x001B5AA4
		protected virtual RadPivotGrid OwnerPivotGrid
		{
			get
			{
				return this.Item.OwnerPivotGrid;
			}
		}

		/// <summary>
		/// Fires the command stored in <see cref="P:System.Web.UI.WebControls.CommandEventArgs.CommandName" />
		/// property
		/// </summary>
		/// <param name="source">The source control which triggers the event</param>
		// Token: 0x06007661 RID: 30305 RVA: 0x001B78B4 File Offset: 0x001B5AB4
		public override void ExecuteCommand(object source)
		{
			this.OwnerPivotGrid.FireAggregateLabelChange(this);
			if (this.Canceled)
			{
				return;
			}
			string[] array = base.CommandArgument.ToString().Split(new char[] { ';' });
			string text = array[0];
			int num;
			if (!int.TryParse(text, out num))
			{
				return;
			}
			string text2 = array[1];
			int num2;
			if (!int.TryParse(text2, out num2))
			{
				return;
			}
			this.OwnerPivotGrid.AggregatesPosition = (PivotGridAxis)num;
			this.OwnerPivotGrid.AggregatesLevel = num2;
			PivotGridRebindReason pivotGridRebindReason = PivotGridRebindReason.PostBackEvent;
			this.OwnerPivotGrid.ResetPivotModel();
			this.OwnerPivotGrid.ObtainDataSource(pivotGridRebindReason, false);
			this.OwnerPivotGrid.DataBind();
		}
	}
}
