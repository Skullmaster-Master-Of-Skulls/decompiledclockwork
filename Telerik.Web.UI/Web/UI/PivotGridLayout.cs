using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// RadPivotGrid Layout type
	/// See the <a href="http://docs.telerik.com/devtools/aspnet-ajax/controls/pivotgrid/layouts/overview">Layouts</a> topic for more information
	/// </summary>
	// Token: 0x02000DF8 RID: 3576
	public enum PivotGridLayout
	{
		/// <summary>
		/// Use to see all data in a traditional table format and to easily copy cells to another worksheet. Tabular is the default value of the RowTableLayout property.
		/// </summary>
		// Token: 0x040024FC RID: 9468
		Tabular,
		/// <summary>
		/// Use to outline the data in the classic PivotTable style:
		/// </summary>
		// Token: 0x040024FD RID: 9469
		Outline,
		/// <summary>
		/// Use this layout to keep related data from spreading horizontally off the screen and to help minimize scrolling. 
		/// Beginning fields on the side are contained in one column and are indented to show the nested column relationship.
		/// </summary>
		// Token: 0x040024FE RID: 9470
		Compact
	}
}
