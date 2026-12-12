using System;

namespace Telerik.Web.UI.PivotGrid.Core.Aggregates
{
	/// <summary>
	/// Supports conversion of <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateValue" /> to given <typeparamref name="T" />.
	/// </summary>
	/// <typeparam name="T">The type to convert to.</typeparam>
	// Token: 0x0200068B RID: 1675
	public interface IConvertibleAggregateValue<T>
	{
		/// <summary>
		/// Attempts to convert <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateValue" /> to given <typeparamref name="T" />.
		/// </summary>
		/// <param name="value">When this method returns, contains the value associated, if conversion is possible;
		/// otherwise, the default value for the type of the value parameter. This parameter is passed uninitialized.</param>
		/// <returns>True if conversion succeeded, otherwise false.</returns>
		// Token: 0x06003CE3 RID: 15587
		bool TryConvertValue(out T value);
	}
}
