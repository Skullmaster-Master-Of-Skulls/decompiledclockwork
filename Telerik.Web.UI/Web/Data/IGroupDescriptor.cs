using System;
using System.ComponentModel;
using System.Linq.Expressions;

namespace Telerik.Web.Data
{
	/// <summary>
	/// Represents a grouping abstraction that knows how to 
	/// create group key and group sort expressions.
	/// </summary>
	// Token: 0x02001BA1 RID: 7073
	public interface IGroupDescriptor : INotifyPropertyChanged
	{
		/// <summary>
		/// Creates a group expression that returns 
		/// the grouping key for each item in a collection.
		/// </summary>
		/// <param name="itemExpression">
		/// Expression representing an item in a collection.
		/// </param>
		/// <returns>
		/// Expression that creates group key for the given item.
		/// </returns>
		// Token: 0x060111DD RID: 70109
		Expression CreateGroupKeyExpression(Expression itemExpression);

		/// <summary>
		/// Creates the group order by expression that sorts 
		/// the groups created from this descriptor.
		/// </summary>
		/// <param name="groupingExpression">
		/// The grouping expression, which represents the grouped items 
		/// created from the <see cref="M:Telerik.Web.Data.IGroupDescriptor.CreateGroupKeyExpression(System.Linq.Expressions.Expression)" />.
		/// </param>
		/// <returns>
		/// Expression that represents the sort criteria for each group.
		/// </returns>
		// Token: 0x060111DE RID: 70110
		Expression CreateGroupSortExpression(Expression groupingExpression);

		/// <summary>
		/// Gets the sort direction for this descriptor. If the value is <see langword="null" />
		/// no sorting will be applied.
		/// </summary>
		/// <value>The sort direction. The default value is <see langword="null" />.</value>
		// Token: 0x17005390 RID: 21392
		// (get) Token: 0x060111DF RID: 70111
		ListSortDirection? SortDirection { get; }
	}
}
