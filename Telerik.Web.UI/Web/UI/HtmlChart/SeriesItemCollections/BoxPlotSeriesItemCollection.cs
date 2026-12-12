using System;
using System.Web.UI;

namespace Telerik.Web.UI.HtmlChart.SeriesItemCollections
{
	/// <summary>
	/// Creates a collection which consists of items for a BoxPlot chart.
	/// </summary>
	// Token: 0x020004F4 RID: 1268
	[ParseChildren(typeof(BoxPlotSeriesItem))]
	public class BoxPlotSeriesItemCollection : StronglyTypedStateManagedCollection<BoxPlotSeriesItem>
	{
		/// <summary>
		/// Adds a box plot series item.
		/// </summary>
		/// <param name="item">The box plot series item.</param>
		// Token: 0x06002D3A RID: 11578 RVA: 0x000949B2 File Offset: 0x00092BB2
		public new void Add(BoxPlotSeriesItem item)
		{
			base.Add(item);
			this.SetDirtyObject(item);
		}

		// Token: 0x06002D3B RID: 11579 RVA: 0x000949C2 File Offset: 0x00092BC2
		protected override void SetDirtyObject(object obj)
		{
			if (obj is BoxPlotSeriesItem)
			{
				((StateManager)obj).SetDirty();
			}
		}
	}
}
