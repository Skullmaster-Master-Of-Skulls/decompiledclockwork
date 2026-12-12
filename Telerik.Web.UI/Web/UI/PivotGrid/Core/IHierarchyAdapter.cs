using System;
using System.Collections.Generic;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// Describes a hierarchy.
	/// </summary>
	// Token: 0x02000D48 RID: 3400
	public interface IHierarchyAdapter
	{
		/// <summary>
		/// Get an enumeration with the child items of the provided <paramref name="item" />.
		/// </summary>
		/// <param name="item">The item children are requested for.</param>
		/// <returns>The children of the <paramref name="item" />.</returns>
		// Token: 0x06007E8D RID: 32397
		IEnumerable<object> GetItems(object item);

		/// <summary>
		/// Gets a child of <paramref name="item" /> at the <paramref name="index" />.
		/// </summary>
		/// <param name="item">The item child is requested for.</param>
		/// <param name="index">The index of the requested child.</param>
		/// <returns>The child of <paramref name="item" /> at <paramref name="index" />.</returns>
		// Token: 0x06007E8E RID: 32398
		object GetItemAt(object item, int index);
	}
}
