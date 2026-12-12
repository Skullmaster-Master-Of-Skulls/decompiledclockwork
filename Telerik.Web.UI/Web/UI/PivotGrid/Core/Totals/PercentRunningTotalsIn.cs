using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using Telerik.Web.UI.PivotGrid.Core.Aggregates;

namespace Telerik.Web.UI.PivotGrid.Core.Totals
{
	/// <summary>
	/// A <see cref="T:Telerik.Web.UI.PivotGrid.Core.Totals.SiblingTotalsFormat" /> that computes running totals and then computes the percent of these running totals from the grand total.
	/// <example>For example if you group by <see cref="T:System.DateTime" /> and use <see cref="T:Telerik.Web.UI.PivotGrid.Core.Totals.RunningTotalsIn" /> to on that groups the results will show how the values sum up in time. The values will show the percent of the so accumulated values from the grand total.</example>
	/// </summary>
	// Token: 0x02000C72 RID: 3186
	[DataContract]
	public sealed class PercentRunningTotalsIn : SiblingTotalsFormat
	{
		/// <inheritdoc />
		// Token: 0x060077D7 RID: 30679 RVA: 0x001BB6A6 File Offset: 0x001B98A6
		public override string GetStringFormat(Type dataType, string stringFormat)
		{
			return "0.00%";
		}

		/// <inheritdoc />
		// Token: 0x060077D8 RID: 30680 RVA: 0x001BB6B0 File Offset: 0x001B98B0
		internal override void FormatTotals(IReadOnlyList<TotalValue> valueFormatters, IAggregateResultProvider results)
		{
			double num = 0.0;
			foreach (TotalValue totalValue in valueFormatters)
			{
				AggregateValue value = totalValue.Value;
				if (value != null)
				{
					num += Convert.ToDouble(value.GetValue(), CultureInfo.InvariantCulture);
				}
			}
			double num2 = 0.0;
			foreach (TotalValue totalValue2 in valueFormatters)
			{
				AggregateValue value2 = totalValue2.Value;
				if (value2 != null)
				{
					num2 += Convert.ToDouble(value2.GetValue(), CultureInfo.InvariantCulture);
				}
				totalValue2.FormattedValue = new ConstantValueAggregate(num2 / num);
			}
		}

		/// <inheritdoc />
		// Token: 0x060077D9 RID: 30681 RVA: 0x001BB794 File Offset: 0x001B9994
		protected override Cloneable CreateInstanceCore()
		{
			return new PercentRunningTotalsIn();
		}
	}
}
