using System;
using System.Runtime.Serialization;
using Telerik.Web.UI.PivotGrid.Core.Aggregates;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// Base class for generic <see cref="T:Telerik.Web.UI.PivotGrid.Core.Aggregates.AggregateFunctions" /> that preserve the meaning of the underlying data.
	/// It provides a basic functionality to select default string formats.
	/// </summary>
	// Token: 0x02000C4B RID: 3147
	[DataContract]
	public abstract class NumericFormatAggregateFunction : AggregateFunction
	{
		/// <inheritdoc />
		// Token: 0x06007701 RID: 30465 RVA: 0x001B9F6C File Offset: 0x001B816C
		public override string GetStringFormat(Type dataType, string format)
		{
			if (format == null)
			{
				switch (PrecisionHelpers.GetPrecision(dataType))
				{
				case Precision.Int64:
					return "G";
				case Precision.Decimal:
					return "0.00";
				case Precision.Double:
					return "0.00";
				}
				return format;
			}
			return format;
		}
	}
}
