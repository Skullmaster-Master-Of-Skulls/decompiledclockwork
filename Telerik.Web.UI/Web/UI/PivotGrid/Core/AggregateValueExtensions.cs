using System;
using System.Collections.Generic;
using Telerik.Web.UI.PivotGrid.Core.Aggregates;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// Extension methods for the <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateValue" /> class.
	/// </summary>
	// Token: 0x02000675 RID: 1653
	public static class AggregateValueExtensions
	{
		/// <summary>
		/// Tries to convert the given aggregate value to specified type.
		/// </summary>
		/// <typeparam name="T">The type to convert to.</typeparam>
		/// <param name="aggregateValue">The aggregate value to convert.</param>
		/// <param name="value">When this method returns, contains the value associated, if conversion is possible;
		/// otherwise, the default value for the type of the value parameter. This parameter is passed uninitialized.</param>
		/// <returns>True if conversion succeeded, otherwise false.</returns>
		// Token: 0x06003C69 RID: 15465 RVA: 0x000C3BE0 File Offset: 0x000C1DE0
		public static bool TryConvertValue<T>(this AggregateValue aggregateValue, out T value)
		{
			IConvertibleAggregateValue<T> convertibleAggregateValue = aggregateValue as IConvertibleAggregateValue<T>;
			if (convertibleAggregateValue != null)
			{
				return convertibleAggregateValue.TryConvertValue(out value);
			}
			value = default(T);
			return false;
		}

		/// <summary>
		/// Convert the given aggregate value to specified type.
		/// </summary>
		/// <typeparam name="T">The type to convert to.</typeparam>
		/// <param name="aggregateValue">The aggregate value to convert.</param>
		/// <returns>The value associated, if conversion is possible;
		/// otherwise, the default value for the type of the value parameter.</returns>
		// Token: 0x06003C6A RID: 15466 RVA: 0x000C3C08 File Offset: 0x000C1E08
		public static T ConvertOrDefault<T>(this AggregateValue aggregateValue)
		{
			T t;
			aggregateValue.TryConvertValue<T>(out t);
			return t;
		}

		/// <summary>
		/// Check if any of the <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateValue" />s contains error.
		/// </summary>
		/// <param name="aggregateValues"></param>
		/// <returns></returns>
		// Token: 0x06003C6B RID: 15467 RVA: 0x000C3C20 File Offset: 0x000C1E20
		public static bool ContainsError(this IEnumerable<AggregateValue> aggregateValues)
		{
			foreach (AggregateValue aggregateValue in aggregateValues)
			{
				if (aggregateValue.IsError())
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Check if the value of the <see cref="T:Telerik.Web.UI.PivotGrid.Core.AggregateValue" /> is error.
		/// </summary>
		/// <param name="aggregateValue">The aggregate value to check.</param>
		/// <returns>True if the actual value is <see cref="T:Telerik.Web.UI.PivotGrid.Core.Aggregates.AggregateError" />, otherwise false.</returns>
		// Token: 0x06003C6C RID: 15468 RVA: 0x000C3C70 File Offset: 0x000C1E70
		public static bool IsError(this AggregateValue aggregateValue)
		{
			return aggregateValue != null && aggregateValue.GetValue() is AggregateError;
		}
	}
}
