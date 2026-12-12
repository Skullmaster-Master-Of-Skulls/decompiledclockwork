using System;
using Telerik.Web.UI.HtmlChart;
using Telerik.Web.UI.HtmlChart.JavaScriptConverters;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The vertical variation of the bullet series.
	/// </summary>
	// Token: 0x020003CB RID: 971
	public class VerticalBulletSeries : BulletSeries, IJsConvertable
	{
		// Token: 0x060023B5 RID: 9141 RVA: 0x00077031 File Offset: 0x00075231
		public VerticalBulletSeries()
		{
			this.sType = SeriesType.VerticalBullet;
		}
	}
}
