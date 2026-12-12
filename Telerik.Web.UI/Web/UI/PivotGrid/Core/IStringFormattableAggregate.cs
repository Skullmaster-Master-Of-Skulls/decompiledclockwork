using System;
using Telerik.Web.UI.PivotGrid.Core.Aggregates;

namespace Telerik.Web.UI.PivotGrid.Core
{
	// Token: 0x02000683 RID: 1667
	internal interface IStringFormattableAggregate
	{
		/// <summary>
		/// Gets or sets a general string format to use for this <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateDescriptionBase" /> <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateValue" />.
		/// This format will be used if the <see cref="T:Telerik.Web.UI.PivotGrid.Core.Aggregates.AggregateFunction" /> or <see cref="T:Telerik.Web.UI.PivotGrid.Core.Totals.TotalFormat" /> does not alter the meaning of the original data.
		/// </summary>
		// Token: 0x170013F8 RID: 5112
		// (get) Token: 0x06003CBC RID: 15548
		// (set) Token: 0x06003CBD RID: 15549
		string StringFormat { get; set; }

		/// <summary>
		/// Gets or sets a <see cref="P:Telerik.Web.UI.PivotGrid.Core.IStringFormattableAggregate.StringFormatSelector" /> that would provide a proper StringFormat for
		/// <see cref="T:Telerik.Web.UI.PivotGrid.Core.Aggregates.AggregateFunction" /> or <see cref="T:Telerik.Web.UI.PivotGrid.Core.Totals.TotalFormat" /> that alter the meaning of the original data.
		/// <see cref="P:Telerik.Web.UI.PivotGrid.Core.IStringFormattableAggregate.StringFormat" />.
		/// </summary>
		// Token: 0x170013F9 RID: 5113
		// (get) Token: 0x06003CBE RID: 15550
		// (set) Token: 0x06003CBF RID: 15551
		StringFormatSelector StringFormatSelector { get; set; }
	}
}
