using System;
using System.Linq.Expressions;

namespace Telerik.Web.Data
{
	/// <summary>
	/// Represents a filtering abstraction that knows how to create predicate filtering expression.
	/// </summary>
	// Token: 0x02001B91 RID: 7057
	public interface IFilterDescriptor
	{
		/// <summary>
		/// Creates a predicate filter expression used for collection filtering.
		/// </summary>
		/// <param name="instance">The instance expression, which will be used for filtering.</param>
		/// <returns>A predicate filter expression.</returns>
		// Token: 0x06011174 RID: 70004
		Expression CreateFilterExpression(Expression instance);
	}
}
