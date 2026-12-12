using System;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// Provides method that specify the expand/collapse state of item.
	/// </summary>
	/// <typeparam name="T">The type of item.</typeparam>
	// Token: 0x020006E9 RID: 1769
	public interface IItemExpandBehavior<T>
	{
		/// <summary>
		/// Gets if item is expanded.
		/// </summary>
		/// <param name="parameter">The item which expanded state will be queried.</param>
		/// <returns>True if item is expanded, otherwise false.</returns>
		// Token: 0x06003EFF RID: 16127
		bool IsExpanded(T parameter);
	}
}
