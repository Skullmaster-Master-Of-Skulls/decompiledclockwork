using System;
using System.Drawing;
using System.Web.UI;

namespace Telerik.Web.UI.HtmlChart.PlotArea.SeriesItemsCollection
{
	/// <summary>
	/// The collection, which stores category series items.
	/// </summary>
	// Token: 0x0200050C RID: 1292
	[ParseChildren(typeof(CategorySeriesItem))]
	public class CategorySeriesItemCollection : StronglyTypedStateManagedCollection<CategorySeriesItem>
	{
		/// <summary>
		/// Adds a category series item.
		/// </summary>
		/// <param name="item">The category series item.</param>
		// Token: 0x06002E48 RID: 11848 RVA: 0x0009809A File Offset: 0x0009629A
		public new void Add(CategorySeriesItem item)
		{
			base.Add(item);
			this.SetDirtyObject(item);
		}

		/// <summary>
		/// Adds a category series item, specified by its Y value.
		/// </summary>
		/// <param name="y">The Y value of the item.</param>
		// Token: 0x06002E49 RID: 11849 RVA: 0x000980AC File Offset: 0x000962AC
		public void Add(decimal? y)
		{
			CategorySeriesItem categorySeriesItem = new CategorySeriesItem(y);
			base.Add(categorySeriesItem);
		}

		/// <summary>
		/// Adds a category series item, specified by its Y value and background color.
		/// </summary>
		/// <param name="y">The Y value of the item.</param>
		/// <param name="backgroundColor">The background color of the item.</param>
		// Token: 0x06002E4A RID: 11850 RVA: 0x000980C8 File Offset: 0x000962C8
		public void Add(decimal? y, Color backgroundColor)
		{
			CategorySeriesItem categorySeriesItem = new CategorySeriesItem(y, backgroundColor);
			base.Add(categorySeriesItem);
		}

		// Token: 0x06002E4B RID: 11851 RVA: 0x000980E4 File Offset: 0x000962E4
		protected override void SetDirtyObject(object o)
		{
			if (o is CategorySeriesItem)
			{
				((StateManager)o).SetDirty();
			}
		}
	}
}
