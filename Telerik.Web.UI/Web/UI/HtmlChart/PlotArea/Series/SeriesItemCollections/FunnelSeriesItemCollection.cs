using System;
using System.Drawing;
using System.Web.UI;

namespace Telerik.Web.UI.HtmlChart.PlotArea.Series.SeriesItemCollections
{
	// Token: 0x0200050D RID: 1293
	[ParseChildren(typeof(FunnelSeriesItem))]
	public class FunnelSeriesItemCollection : StronglyTypedStateManagedCollection<FunnelSeriesItem>
	{
		/// <summary>
		/// Adds a category series item.
		/// </summary>
		/// <param name="item">The category series item.</param>
		// Token: 0x06002E4D RID: 11853 RVA: 0x00098101 File Offset: 0x00096301
		public new void Add(FunnelSeriesItem item)
		{
			base.Add(item);
			this.SetDirtyObject(item);
		}

		/// <summary>
		/// Adds a funnel series item, specified by its Y value.
		/// </summary>
		/// <param name="y">The Y value of the item.</param>
		// Token: 0x06002E4E RID: 11854 RVA: 0x00098114 File Offset: 0x00096314
		public void Add(decimal? y)
		{
			FunnelSeriesItem funnelSeriesItem = new FunnelSeriesItem(y);
			base.Add(funnelSeriesItem);
		}

		/// <summary>
		/// Adds a funnel series item, specified by its Y value and background color.
		/// </summary>
		/// <param name="y">The Y value of the item.</param>
		/// <param name="backgroundColor">The background color of the item.</param>
		// Token: 0x06002E4F RID: 11855 RVA: 0x00098130 File Offset: 0x00096330
		public void Add(decimal? y, Color backgroundColor)
		{
			FunnelSeriesItem funnelSeriesItem = new FunnelSeriesItem(y, backgroundColor);
			base.Add(funnelSeriesItem);
		}

		// Token: 0x06002E50 RID: 11856 RVA: 0x0009814C File Offset: 0x0009634C
		protected override void SetDirtyObject(object o)
		{
			if (o is FunnelSeriesItem)
			{
				((StateManager)o).SetDirty();
			}
		}
	}
}
