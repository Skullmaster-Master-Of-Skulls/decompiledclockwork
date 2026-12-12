using System;
using System.Collections.Generic;

namespace Telerik.Charting
{
	/// <summary>
	/// Common interface for a rendering container objects
	/// </summary>
	// Token: 0x020016E0 RID: 5856
	public interface IContainer
	{
		/// <summary>
		/// List, that is represent the render order for taken up elements
		/// </summary>
		// Token: 0x1700455A RID: 17754
		// (get) Token: 0x0600E313 RID: 58131
		List<IOrdering> OrderList { get; }

		/// <summary>
		/// Get a next free order position
		/// </summary>
		// Token: 0x1700455B RID: 17755
		// (get) Token: 0x0600E314 RID: 58132
		int NextPosition { get; }

		/// <summary>
		/// Get elements order position
		/// </summary>
		/// <param name="element">Element</param>
		// Token: 0x0600E315 RID: 58133
		int GetOrder(IOrdering element);

		/// <summary>
		/// Add element at the end of list
		/// </summary>
		/// <param name="element">Element</param>
		// Token: 0x0600E316 RID: 58134
		void Add(IOrdering element);

		/// <summary>
		/// Insert element at specific position in list
		/// </summary>
		/// <param name="order">Element</param>
		/// <param name="element">Position index</param>
		// Token: 0x0600E317 RID: 58135
		void Insert(int order, IOrdering element);

		/// <summary>
		/// Remove  element from list
		/// </summary>
		/// <param name="element">Element for removing</param>
		// Token: 0x0600E318 RID: 58136
		void Remove(IOrdering element);

		/// <summary>
		/// Remove  element from list by it's index
		/// </summary>
		/// <param name="index">Elements index for remove</param>
		// Token: 0x0600E319 RID: 58137
		void RemoveAt(int index);

		/// <summary>
		/// Re index order list
		/// </summary>
		// Token: 0x0600E31A RID: 58138
		void ReIndex();
	}
}
