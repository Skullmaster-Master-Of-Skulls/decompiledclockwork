using System;
using System.Drawing;
using System.Web.UI;

namespace Telerik.Web.UI.HtmlChart.PlotArea.Series.SeriesItemCollections
{
	/// <summary>
	/// The collection, which stores candlestick series items.
	/// </summary>
	// Token: 0x0200050B RID: 1291
	[ParseChildren(typeof(CandlestickSeriesItem))]
	public class CandlestickSeriesItemCollection : StronglyTypedStateManagedCollection<CandlestickSeriesItem>
	{
		/// <summary>
		/// Adds a candlestick series item.
		/// </summary>
		/// <param name="item">The candlestick series item.</param>
		// Token: 0x06002E42 RID: 11842 RVA: 0x00098006 File Offset: 0x00096206
		public new void Add(CandlestickSeriesItem item)
		{
			base.Add(item);
			this.SetDirtyObject(item);
		}

		/// <summary>
		/// Adds a candlestick series item, specified by its open, close, high and close values.
		/// </summary>
		/// <param name="open">The open value of the item.</param>
		/// <param name="close">The close value of the item.</param>
		/// <param name="high">The high value of the item.</param>
		/// <param name="low">The low value of the item.</param>
		// Token: 0x06002E43 RID: 11843 RVA: 0x00098018 File Offset: 0x00096218
		public void Add(decimal? open, decimal? close, decimal? high, decimal? low)
		{
			CandlestickSeriesItem candlestickSeriesItem = new CandlestickSeriesItem(open, close, high, low);
			base.Add(candlestickSeriesItem);
		}

		/// <summary>
		/// Adds a candlestick series item, specified by its open, close, high and close values and down color.
		/// </summary>
		/// <param name="open">The open value of the item.</param>
		/// <param name="close">The close value of the item.</param>
		/// <param name="high">The high value of the item.</param>
		/// <param name="low">The low value of the item.</param>
		/// <param name="backgroundColor">The background color of the item.</param>
		// Token: 0x06002E44 RID: 11844 RVA: 0x00098038 File Offset: 0x00096238
		public void Add(decimal? open, decimal? close, decimal? high, decimal? low, Color backgroundColor)
		{
			CandlestickSeriesItem candlestickSeriesItem = new CandlestickSeriesItem(open, close, high, low, backgroundColor);
			base.Add(candlestickSeriesItem);
		}

		/// <summary>
		/// Adds a candlestick series item, specified by its open, close, high and close values and down color.
		/// </summary>
		/// <param name="open">The open value of the item.</param>
		/// <param name="close">The close value of the item.</param>
		/// <param name="high">The high value of the item.</param>
		/// <param name="low">The low value of the item.</param>
		/// <param name="downColor">The color of the item when the close value is lower than the open value.</param>
		// Token: 0x06002E45 RID: 11845 RVA: 0x0009805C File Offset: 0x0009625C
		public void Add(Color downColor, decimal? open, decimal? close, decimal? high, decimal? low)
		{
			CandlestickSeriesItem candlestickSeriesItem = new CandlestickSeriesItem(downColor, open, close, high, low);
			base.Add(candlestickSeriesItem);
		}

		// Token: 0x06002E46 RID: 11846 RVA: 0x0009807D File Offset: 0x0009627D
		protected override void SetDirtyObject(object o)
		{
			if (o is CandlestickSeriesItem)
			{
				((StateManager)o).SetDirty();
			}
		}
	}
}
